#if VERIFY
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Pair=System.Collections.Generic.KeyValuePair<string,string>;
namespace Xiaobing {
    internal static class IceChatTests {
        static T Field<T>(LinkWindow win,string id) where T:FrameworkElement{
            return win.Body.Children.OfType<Canvas>().SelectMany(c=>c.Children.OfType<T>()).Single(e=>e.Name==id);
        }
        static void Hit(LinkWindow win,string id){
            var b=Field<Button>(win,id);
            if(!b.IsEnabled) throw new Exception("Disabled "+id);
            b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        static void Tick(){
            Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle,new Action(()=>{}));
        }
        static void Snap(FrameworkElement r,string output,string name){
            r.Measure(new Size(r.Width,r.Height));r.Arrange(new Rect(0,0,r.Width,r.Height));r.UpdateLayout();Tick();r.UpdateLayout();
            var b=new RenderTargetBitmap((int)r.Width,(int)r.Height,96,96,PixelFormats.Pbgra32);b.Render(r);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(b));
            using(var f=File.Create(Path.Combine(output,name+".png")))png.Save(f);
        }
        internal static void Run(string output,Action<bool,string> test){
            var h=new IceHistory{Limit=4};
            for(int i=0;i<8;i++)h.Add("u"+i,"a"+i);
            var turns=h.Make("new",true,false);
            test(h.Count==4&&turns[1].Value=="u4"&&turns[8].Value=="a7"&&turns.Last().Value=="new","rolling context");
            test(h.Make("test",false,false).Count==2&&h.Make("test",true,true).Count==1,"bounded single and probe");
            h.Add("more",new string('x',4096)+"结尾");
            test(h.Count==1&&h.Shortened&&h.Make("new",true,false)[2].Value.EndsWith("结尾"),"large reply clipped");
            h=new IceHistory();
            for(int i=0;i<33;i++)h.Add("u"+i,"a"+i);
            test(h.Count==12&&h.Budget==16000,"12 turns default");h.Limit=24;
            for(int i=33;i<49;i++)h.Add("u"+i,"a"+i);
            test(h.Count==24&&h.Budget==32000&&h.Make("new",true,false)[1].Value=="u25","24 turns");
            h.Add(new string('q',14000),new string('a',30000));
            test(h.Count==1&&h.Make("u",true,false).Skip(1).Take(2).Sum(x=>x.Value.Length)<=32000,"budget enforced");
            string root=Path.Combine(output,"AI-ui-"+Guid.NewGuid().ToString("N").Substring(0,8));
            Directory.CreateDirectory(root);
            if(Directory.Exists(Path.Combine(output,"本机设置")))throw new Exception("Use an isolated output folder");
            var desk=new Desktop(new Storage(Path.Combine(root,"小冰的记忆")));
            var w=new LinkWindow(desk,new Sprites(),desk.Buddy,new Rect(0,0,1366,768),false,new Point());
            int calls=0;IList<Pair> sent=null;string received=null;
            LinkWindow.TestSend=(s,q,f,t)=>{calls++;sent=q;received=s.Key;return Task.FromResult(q.Last().Value.Contains("五分钟")?"好呀，五分钟里就做这一件。我坐在旁边，尾巴也不乱晃。":"把最急的那件挑出来吧，其他的先放一放。");};
            w.Page(7);
            var msg=Field<TextBox>(w,"ChatInput");
            Hit(w,"ChatQuick1");test(calls==0&&msg.Text=="","local-only quick");
            msg.Text="不要发送的本地草稿";
            msg.Select(1,3);
            Hit(w,"ChatQuick2");
            test(calls==0 && msg.Text=="不要发送的本地草稿" && msg.SelectionStart==1 && msg.SelectionLength==3,
                "quick local interaction leaves draft and selection untouched");
            Hit(w,"ChatOnline");test(calls==0&&w.Body.Children[1].Visibility==Visibility.Visible,"safe setup");
            Snap(w.Root,output,"AiSetup");
            var endpoint=Field<TextBox>(w,"Endpoint");
            var password=Field<PasswordBox>(w,"ApiKey");var preset=Field<ComboBox>(w,"Provider");
            test(password.Password==""&&Field<CheckBox>(w,"Remember").IsChecked==false,"credentials off at start");
            password.Password="dummy-credential";preset.SelectedIndex=1;test(password.Password.Length==0,"provider switch resets key");
            password.Password="dummy-credential";endpoint.Text="https://example.invalid/v1";test(password.Password.Length==0,"URL switch resets key");
            preset.SelectedIndex=2;Hit(w,"Use");test(w.Body.Children[1].Visibility==Visibility.Visible,"reject placeholder host");
            preset.SelectedIndex=3;test(endpoint.Text.StartsWith("http://127.0.0.1:11434/"),"localhost preset");
            LinkWindow.TestConfirm=false;Hit(w,"Probe");test(calls==0,"cancel connection test");
            LinkWindow.TestConfirm=true;Hit(w,"Probe");test(calls==1&&sent.Count==1&&sent[0].Value.Contains("OK"),"explicit test no draft");
            Hit(w,"Use");test(msg.Text==""&&Field<Button>(w,"ChatSend").Content.ToString()=="发给 AI","no mode draft spill");
            test(!Directory.Exists(Path.Combine(output,"本机设置")),"session mode does not write");
            LinkWindow.TestUsage=new LlmUsage{Prompt=128,Completion=28,Total=156};
            msg.Text="我准备开始写第一章了。";Hit(w,"ChatSend");
            test(calls==2&&received==""&&sent.Count==2&&sent[1].Value.Contains("第一章"),"single turn");
            var multi=Field<CheckBox>(w,"ChatMulti");multi.IsChecked=true;multi.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            msg.Text="我今天任务有点多。";Hit(w,"ChatSend");test(sent.Count==2,"context starts only on opt-in");
            msg.Text="可以先陪我五分钟吗？";Hit(w,"ChatSend");Tick();
            test(sent.Count==4&&sent[1].Value.Contains("任务")&&sent[2].Key=="assistant","prior round in next request");
            Snap(w.Root,output,"AiChat");
            test(desk.Ice.Usage==468&&desk.Ice.Active.Thread.Total==468,"provider reported tokens");
            msg.Text="仅预览";Hit(w,"Review");
            test(w.Body.Children.OfType<Grid>().Any()&&msg.Parent is Canvas&&((Canvas)msg.Parent).Visibility==Visibility.Collapsed,"overlay hides input");
            int before=calls;Hit(w,"ChatSend");test(calls==before,"no hidden sending");w.Page(0);w.Page(7);
            test(w.Body.Children.Count==2&&msg.Text=="仅预览"&&((Canvas)msg.Parent).Visibility==Visibility.Visible,"preview dismissed on leave");
            Hit(w,"ChatSetup");var model=Field<TextBox>(w,"Model");string first=model.Text;
            model.Text="other-fixture";Hit(w,"Use");
            test(msg.Text==""&&!multi.IsChecked.Value&&desk.Ice.Active.Thread.Total==0,"clean model view");
            LinkWindow.TestUsage=new LlmUsage{Prompt=0,Completion=0,Total=0};
            msg.Text="独立对话";Hit(w,"ChatSend");
            test(sent.Count==2&&Field<Button>(w,"Usage").Content.ToString()=="0 tokens","zero usage and isolated history");
            LinkWindow.TestUsage=null;
            Hit(w,"ChatSetup");model.Text=first;Hit(w,"Use");
            test(msg.Text=="仅预览"&&multi.IsChecked.Value&&desk.Ice.Active.Thread.Context.Count==2,"previous model restored");
            before=calls;msg.Text="记住：我喜欢蓝围巾";Hit(w,"ChatSend");
            test(calls==before&&w.Body.Children.OfType<Canvas>().Any(c=>c.Name=="IceMemory"),"pin requires local review");
            Snap(w.Root,output,"AiMemory");w.Page(0);w.Page(7);
            test(!Directory.Exists(Path.Combine(output,"本机设置")),"unconfirmed memory not saved");
            Hit(w,"ChatLocal");test(msg.Text=="不要发送的本地草稿","separate local draft");
            Hit(w,"ChatOnline");test(msg.Text=="","AI draft isolated");
            Hit(w,"ChatClear");
            var streaming=new TaskCompletionSource<string>();
            Action<string> deliver=null;
            LinkWindow.TestSend=(s,q,f,t)=>{calls++;deliver=f;return streaming.Task;};
            msg.Text="给我讲一个长故事";Hit(w,"ChatSend");
            for(int i=1;i<=120;i++)deliver("故事的开头 "+i);
            Tick();
            var feed=Field<ScrollViewer>(w,"ChatFeed");
            var row=(TextBlock)((StackPanel)feed.Content).Children.OfType<Border>().Last().Child;
            test(row.Text=="故事的开头 120","newest of queued stream snapshots visible");
            var longText=string.Join("\n",Enumerable.Range(1,22).Select(n=>"第 "+n+" 行　小冰在雪地上留下一串小脚印。"));
            deliver(longText);Tick();
            Snap(w.Root,output,"AiLongText");
            feed.ScrollToTop();Tick();
            Snap(w.Root,output,"AiReading");
            test(feed.ScrollableHeight>100 && feed.VerticalOffset<1 && Field<Button>(w,"ChatLatest").Visibility==Visibility.Visible,"return-to-latest visible when reading");
            deliver(longText+"\n小冰看向窗外。");Tick();
            streaming.SetResult(longText+"\n落雪停了。");Tick();
            Snap(w.Root,output,"AiReading");
            test(feed.VerticalOffset<1 && row.Text.EndsWith("落雪停了。"),"preserve scroll when long reply finishes");
            Hit(w,"ChatLatest");Tick();Snap(w.Root,output,"AiLatest");
            test(feed.ScrollableHeight-feed.VerticalOffset<2 && Field<Button>(w,"ChatLatest").Visibility==Visibility.Collapsed,"return to end");
            deliver("late");Tick();test(row.Text.EndsWith("落雪停了。"),"late stream discarded");
            LinkWindow.TestSend=(s,q,f,t)=>{calls++;sent=q;return Task.FromResult("正常");};
            Hit(w,"ChatClear");msg.Text="清空之后";Hit(w,"ChatSend");test(sent.Count==2,"reset context");
            var pending=new TaskCompletionSource<string>();CancellationToken ct=CancellationToken.None;
            LinkWindow.TestSend=(s,q,f,t)=>{ct=t;calls++;f("正在回复");return pending.Task;};
            msg.Text="请停一下";Hit(w,"ChatSend");Tick();
            test(msg.IsReadOnly&&!Field<Button>(w,"ChatSetup").IsEnabled&&Field<Button>(w,"ChatSend").Content.ToString()=="停止生成","single in-flight");
            Hit(w,"ChatSend");test(ct.IsCancellationRequested,"cancel signaled");
            pending.SetResult("unwanted late reply");Tick();
            test(!msg.IsReadOnly&&msg.Text=="请停一下","stopped draft recovered");
            int prior=calls;
            LinkWindow.TestSend=(s,q,f,t)=>{calls++;throw new LlmException("模拟限流（429）");};
            Hit(w,"ChatSend");test(calls==prior+1&&msg.Text=="请停一下","failure no resend");
            LinkWindow.TestSend=(s,q,f,t)=>{calls++;sent=q;return Task.FromResult("正常");};
            Hit(w,"ChatSend");test(sent.Count==4&&sent[1].Value=="清空之后","canceled and failed excluded");
            var unfinished=new TaskCompletionSource<string>();
            LinkWindow.TestSend=(s,q,f,t)=>{ct=t;return unfinished.Task;};
            msg.Text="切换页面";Hit(w,"ChatSend");w.Page(0);test(!ct.IsCancellationRequested,"navigation keeps request");
            unfinished.SetResult("切页期间的回复");Tick();test(w.Body.Children.OfType<Button>().Any(b=>b.Content as string=="抱一抱"),"late results cannot alter another page");
            w.Page(7);test(!msg.IsReadOnly&&desk.Ice.Active.Thread.Context.Count==3,"success retained after navigation");
            unfinished=new TaskCompletionSource<string>();msg.Text="待恢复的草稿";Hit(w,"ChatSend");w.Close();
            test(ct.IsCancellationRequested,"window close cancels request");unfinished.SetResult("late");Tick();
            var back=new LinkWindow(desk,new Sprites(),desk.Buddy,new Rect(0,0,1366,768),false,new Point());
            back.Page(7);test(Field<TextBox>(back,"ChatInput").Text=="待恢复的草稿","reopen after close");
            test(desk.Ice.Active.Thread.Messages.Any(p=>p.Value=="切页期间的回复")&&!desk.Ice.Active.Thread.Messages.Any(p=>p.Value=="late"),"transcript resume");
            back.Close();desk.Close();
            LinkWindow.TestSend=null;LinkWindow.TestConfirm=false;
            foreach(string p in Directory.GetFiles(root,"*.json",SearchOption.AllDirectories)){
                string data=File.ReadAllText(p);
                test(!data.Contains("dummy-credential")&&!data.Contains("不要发送")&&!data.Contains("切换页面"),"no private transcripts");
            }
        }
    }
}
#endif
