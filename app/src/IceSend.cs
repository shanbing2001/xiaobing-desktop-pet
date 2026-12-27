using System;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using Pair=System.Collections.Generic.KeyValuePair<string,string>;
namespace Xiaobing {
    internal sealed partial class LinkWindow {
        sealed partial class IceChat {
            TextBlock pending;
            string pendingQuestion;
            async void Send(bool probe){
                if(Busy||closed||memoryVisible||!attached||previewPanel!=null||configuring!=probe)return;
                var prompt=input.Text.Trim();
                if(!probe&&prompt.Length==0){Note("先写一句想说的话吧。");input.Focus();return;}
                if(!probe&&Command(prompt)!=null){
                    string text=Command(prompt);
                    if(text.Length>160){Note("每条记忆最多 160 字。请先精简一下，尚未保存或发送。",true);return;}
                    input.Clear();Remember(text);return;
                }
                if(!online&&!probe){
                    ReplyLocally(prompt);
                    input.Clear();Note("本地回复   ·   右键自己的消息可以加入记忆簿");return;
                }
                LlmSettings target=probe?ReadForm():config;
                if(target==null||!ValidKey(target))return;
                if(probe&&!ConfirmTest(target))return;
                string facts="";
                if(!probe)try{facts=MemoryPrompt(prompt);}catch{Note("无法读取记忆，本次未发送。请检查记忆簿。",true);return;}
                if(facts.Length>0&&!thread.MemoryApproved){
#if VERIFY
                    bool ok=TestConfirm;
#else
                    bool ok=MessageBox.Show(window,"本次运行中，允许将匹配的记忆附给这个模型吗？\n\n"+target.Model+"\n"+target.Endpoint+
                        "\n\n本次匹配内容如下\n"+facts+"\n\n选「否」会保留草稿，不发送消息。可在记忆簿关闭共享。","确认发送相关记忆",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;
#endif
                    if(!ok||closed||!attached){Note("未发送。可以在记忆簿中关闭共享。");return;}
                    thread.MemoryApproved=true;
                }
                var token=running=new CancellationTokenSource();
                var watch=Stopwatch.StartNew();bool multiOn=thread.Continuous;
                TextBlock tail=null;
                var messages=context.Make(prompt,multiOn,probe,facts,session.Animate);
                if(!probe){
                    Bubble(prompt,true);pending=tail=Bubble("正在等回复…",false);
                    pendingQuestion=prompt;input.Clear();
                }
                Buttons();
                Note(probe?"仅发送一条固定的连接测试消息…":"正在等待 "+target.Model+"，可以随时停止。");
                bool partialSeen=false;
                // The transport supplies cumulative snapshots. If the UI thread
                // stalls, keep just the most recent one until it catches up.
                string waiting=null;
                Action renderPiece=delegate{
                    string value=Interlocked.Exchange(ref waiting,null);
                    if(closed||running!=token||token.IsCancellationRequested||value==null)return;
                    bool follow=!ReadingEarlier;
                    partialSeen=true;tail.Text=value;if(follow)feed.ScrollToEnd();
                };
                Action<string> onPiece=delegate(string s){
                    if(probe||closed||string.IsNullOrWhiteSpace(s))return;
                    string cleaned=IceMotion.Clean(s,true);
                    if(string.IsNullOrWhiteSpace(cleaned))return;
                    if(Interlocked.Exchange(ref waiting,cleaned)==null)
                        window.Dispatcher.BeginInvoke(renderPiece);
                };
                try{
                    LlmUsage usage=null;
                    bool askUsage=probe?reportUsage.IsChecked==true:session.Active.Usage;
                    string raw=await DoSend(target,messages,onPiece,token.Token,u=>usage=u,askUsage);
                    if(closed||running!=token)return;
                    token.Token.ThrowIfCancellationRequested();
                    string answer=IceMotion.Clean(raw,false);
                    if(string.IsNullOrWhiteSpace(answer))throw new LlmException("模型没有返回可显示的文字，请稍后再试。");
                    string elapsed=(watch.ElapsedMilliseconds/1000.0).ToString("0.0")+" 秒";
                    if(usage!=null&&usage.Total>=0)session.Usage+=usage.Total;else session.Unknown++;
                    string amount=usage!=null&&usage.Total>=0?"   ·   "+usage.Total+" tokens":"   ·   用量未报告";
                    if(probe){
                        Note("连接成功   ·   "+elapsed+amount+"   ·   可选择「本次使用」或「保存并使用」。");
                    }else{
                        tail.Text=answer;
                        thread.AddUsage(usage,false);
                        if(multiOn)context.Add(prompt,answer);
                        Animate(prompt,raw);
                        Note("已回复   ·   "+elapsed+amount+(multiOn?"   ·   下次附带 "+context.Count+" 轮"+(context.Shortened?"（已精简）":""):"   ·   单轮")+(facts.Length>0?"   ·   已参考记忆":""));
                    }
                }catch(Exception ex){
                    if(closed||running!=token)return;
                    bool stop=token.IsCancellationRequested;
                    string reason=stop?"已停止，不会自动重发。":ex is LlmException?ex.Message:"未收到有效回复，请检查模型服务。";
                    if(!probe){
                        if(!partialSeen)tail.Text=stop?"已停止。":"没有收到回复，已保留输入。";
                        else tail.Text+="\n（回复中断，未加入上下文）";
                        input.Text=prompt;input.CaretIndex=input.Text.Length;
                    }
                    Note(reason,!stop);
                }finally{
                    if(!closed&&running==token){
                        running=null;pending=null;pendingQuestion=null;Buttons();
                        if(!probe){
                            if(!ReadingEarlier)feed.ScrollToEnd();
                            if(attached&&window.IsActive)input.Focus();
                        }
                    }
                    token.Dispose();
                }
            }
            Task<string> DoSend(LlmSettings target,IList<Pair> turns,Action<string> callback,CancellationToken token,Action<LlmUsage> usage,bool askUsage){
#if VERIFY
                if(TestSend!=null){usage(TestUsage);return TestSend(target,turns,callback,token);}
                throw new InvalidOperationException("Verification mode blocks real services.");
#else
                return LlmTransport.SendAsync(target.Endpoint,target.Model,target.Key,turns,target.Stream,callback,token,usage,askUsage);
#endif
            }
            public void Dispose(){
                closed=true;frames.Stop();
                if(running!=null){running.Cancel();running=null;}
                if(pending!=null){
                    pending.Text="已停止。已保留输入。";input.Text=pendingQuestion;
                }
                Capture();secret.Clear();CloseMemory();ClosePreview();rows.Children.Clear();
                window.hint.Width=double.NaN;window.hint.TextTrimming=TextTrimming.None;window.hint.Foreground=Ink("#54738E");
            }
        }
    }
}
