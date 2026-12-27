using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Linq;
using Pair=System.Collections.Generic.KeyValuePair<string,string>;
namespace Xiaobing {
    internal sealed partial class LinkWindow {
        IceChat iceChat;
        internal static bool AcceptUri(string address){return LlmTransport.Normalize(address)!=null;}
        void Chat(){
            if(iceChat==null)iceChat=new IceChat(this);
            iceChat.Attach();
        }
        internal void SelectAIChat(){
            if(Root.Width<700)return;
            if(active!=7||iceChat==null)Page(7);
            if(iceChat!=null)iceChat.Switch(true);
        }
        sealed partial class IceChat:IDisposable {
            readonly LinkWindow window;
            readonly Canvas body;
            readonly Canvas main=new Canvas{Width=694,Height=388};
            readonly Canvas form=new Canvas{Width=694,Height=388};
            readonly IceSession session;
            IceThread thread;
            IceHistory context {get{return thread.Context;}}
            readonly StackPanel rows=new StackPanel();
            readonly ScrollViewer feed;
            readonly Button latest;
            readonly TextBox input;
            readonly CheckBox multi,motion;
            readonly ComboBox depth;
            readonly TextBlock quickNote,mood;
            readonly Button local,ai,edit,newChat,go,pickModel,memoryBtn,stats,review;
            readonly Button[] fast=new Button[4];
            readonly Image avatar;
            Grid previewPanel;
            bool online,closed,configuring,attached,memoryVisible,restoring;
            string initialError,lastNote;bool lastError;
            LlmSettings config;
            CancellationTokenSource running;
            readonly DispatcherTimer frames=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromMilliseconds(72)};
            readonly Stopwatch clock=new Stopwatch();
            string gesture;
            bool Busy {get{return running!=null;}}
            void Note(string line, bool error=false){
                if(closed)return;
                lastNote=line;lastError=error;
                if(!attached)return;
                window.hint.Foreground=Ink(error?"#A04246":"#486889");
                window.hint.Text=line;window.hint.ToolTip=line;
            }
            static Button ActionBtn(Canvas c,string label,string id,int x,int y,int w,int h,Action act,string bg="#E4EFFB",string fg=dark){
                var b=Btn(c,label,x,y,w,h,act,bg,fg);b.Name=id;return b;
            }
            internal IceChat(LinkWindow owner) {
                window=owner;body=owner.Body;
                form.Visibility=Visibility.Collapsed;
                session=owner.host.Ice;session.Load();initialError=session.Warning;
                SetCurrent();
                online=session.WasOnline&&config!=null;
                local=ActionBtn(main,"本地","ChatLocal",0,0,66,38,()=>Switch(false));
                ai=ActionBtn(main,"AI 对话","ChatOnline",71,0,81,38,()=>Switch(true));
                pickModel=ActionBtn(main,"切换模型","Models",160,0,192,38,Models,"#E9F0FE",navy);
                memoryBtn=ActionBtn(main,"记忆簿","Memory",361,0,102,38,()=>Remember(""),"#EDE8FB","#624389");
                newChat=ActionBtn(main,"清空对话","ChatClear",471,0,101,38,Clear);
                edit=ActionBtn(main,"连接设置","ChatSetup",580,0,114,38,Settings,"#D9F3EE",teal);
                Card(main,0,47,694,218,"#ECF4FB");
                avatar=At(main,owner.Pic(97,4,92),9,94);
                mood=At(main,Text("小冰",12,teal,true),4,199);mood.Width=100;mood.TextAlignment=TextAlignment.Center;
                frames.Tick+=delegate{
                    if(!attached||clock.ElapsedMilliseconds>=4500||!window.IsVisible){Still();return;}
                    try{avatar.Source=IceMotion.Portrait(window.art,gesture,clock.ElapsedMilliseconds);}catch{Still();}
                };
                feed=At(main,new ScrollViewer{Name="ChatFeed",Width=581,Height=204,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                    HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Padding=new Thickness(1,2,6,3)},106,54);
                feed.Content=rows;
                latest=ActionBtn(main,"回到最新","ChatLatest",9,224,90,32,()=>feed.ScrollToEnd(),"#D1E8F7",navy);
                latest.Visibility=Visibility.Collapsed;
                feed.ScrollChanged+=delegate{
                    latest.Visibility=ReadingEarlier?Visibility.Visible:Visibility.Collapsed;
                };
                var quick=new[]{"我有点累","陪我写论文","抱一下","一起玩"};
                for(int i=0;i<4;i++){
                    int k=i;
                    fast[i]=ActionBtn(main,quick[i],"ChatQuick"+i,i*103,271,96,36,()=>QuickLocal(quick[k]));
                }
                multi=At(main,new CheckBox{Name="ChatMulti",Content="连续对话",FontSize=13},3,280);
                multi.Click+=delegate {
                    thread.Continuous=multi.IsChecked==true;context.Reset();Indicators();
                    Note(thread.Continuous?"从现在开始，仅携带当前模型下成功的对话。可选 4、12 或 24 轮。":"已清除历史上下文。记忆簿授权由你单独控制。");
                };
                depth=At(main,new ComboBox{Name="ChatDepth",Width=88,Height=30,Padding=new Thickness(5,3,2,3),ItemsSource=new[]{"4 轮","12 轮","24 轮"}},98,274);
                depth.SelectionChanged+=delegate{
                    if(restoring||thread==null||depth.SelectedIndex<0)return;
                    context.Limit=new[]{4,12,24}[depth.SelectedIndex];context.Trim();Indicators();
                    Note("最多附上最近 "+context.Limit+" 轮，共 "+context.Budget+" 字符。超过时优先保留最近的问答。");
                };
                motion=At(main,new CheckBox{Name="ChatMotion",Content="动作联动",IsChecked=session.Animate,FontSize=13},199,280);
                motion.Click+=delegate{session.Animate=motion.IsChecked==true;if(!session.Animate)Still();Note(session.Animate?"回复完成时，小冰会根据内容表演。专注、睡眠和免打扰时暂停。":"已暂停 AI 动作联动。");};
                stats=ActionBtn(main,"Token 用量","Usage",294,271,170,36,UsageDetail,"#E9F4FF",navy);
                review=ActionBtn(main,"发送预览","Review",470,271,100,36,Inspect,"#E9F4FF",navy);
                quickNote=At(main,Text("",12,sub),578,281);
                input=At(main,new TextBox{Name="ChatInput",Width=548,Height=64,Padding=new Thickness(9,5,9,5),FontSize=14,
                    BorderBrush=Ink("#B4CDDE"),VerticalContentAlignment=VerticalAlignment.Center,MaxLength=12000,AcceptsReturn=true,
                    TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,IsUndoEnabled=false},0,319);
                System.Windows.Automation.AutomationProperties.SetName(input,"和小冰说话");
                var placeholder=At(main,Text("和小冰说句话，或输入「记住：…」添加记忆",13,"#607E99"),12,342);placeholder.IsHitTestVisible=false;
                input.TextChanged+=delegate{placeholder.Visibility=input.Text.Length==0?Visibility.Visible:Visibility.Collapsed;};
                input.PreviewKeyDown+=delegate(object o,KeyEventArgs e){
                    if(e.Key!=Key.Enter||Busy)return;
                    var mods=Keyboard.Modifiers;
                    if((online&&mods==ModifierKeys.Control)||(!online&&mods==ModifierKeys.None)){
                        e.Handled=true;Send(false);
                    }
                };
                go=ActionBtn(main,"本地回复","ChatSend",558,319,136,64,()=>{if(Busy)Cancel();else Send(false);},navy,"#FFFFFF");go.FontSize=15;
                BuildSettings();Restore();Refresh();
            }
            bool ReadingEarlier {get{return feed.ScrollableHeight-feed.VerticalOffset>36;}}

            // Quick replies are independent local actions. A draft can include
            // a selection or line breaks and must never be sent in their place.
            void QuickLocal(string phrase)
            {
                if(online||Busy||closed||!attached||memoryVisible||configuring||previewPanel!=null)return;
                ReplyLocally(phrase);
                Note(input.Text.Length==0?"已在本地回复。":"已在本地回复。输入框里的草稿已保留。");
            }
            void ReplyLocally(string phrase)
            {
                Bubble(phrase,true);
                Bubble(window.host.Answer8(phrase),false);
                avatar.Source=window.art[Animation.At(window.fox.Action,800)];
            }
            void SetCurrent(){
                config=session.Active==null?null:session.Active.Settings;
                remembered=session.Active!=null&&session.Active.IncludeKey;
            }
            internal void Attach(){
                attached=true;body.Children.Add(main);body.Children.Add(form);
                window.hint.Width=682;window.hint.TextTrimming=TextTrimming.CharacterEllipsis;
                Note(lastNote,lastError);feed.ScrollToEnd();
            }
            internal void Detach(){
                if(!attached)return;
                attached=false;Still();
                ClosePreview();
                if(memoryVisible){CloseMemory();memoryVisible=false;main.Visibility=Visibility.Visible;}
                if(!Busy)Capture();
                window.hint.Width=double.NaN;window.hint.TextTrimming=TextTrimming.None;window.hint.Foreground=Ink("#54738E");
            }
            void Still(){frames.Stop();clock.Reset();mood.Text="小冰";avatar.Source=window.art[new Frame(97,4)];}
            void Animate(string question,string raw){
                if(!session.Animate||!attached||closed||!window.IsVisible)return;
                try{
                    var action=IceMotion.Play(window.host,question,raw);
                    if(string.IsNullOrEmpty(action))return;
                    gesture=action;mood.Text=action;clock.Restart();
                    avatar.Source=IceMotion.Portrait(window.art,action,0);frames.Start();
                }catch{Still();}
            }
            void Capture(){
                if(thread==null)return;
                thread.Messages.Clear();thread.Draft=input.Text;
                foreach(Border b in rows.Children.OfType<Border>()){
                    thread.Messages.Add(new Pair(b.HorizontalAlignment==HorizontalAlignment.Right?"user":"assistant",((TextBlock)b.Child).Text));
                }
            }
            void Restore(){
                thread=online?session.Active.Thread:session.Local;
                restoring=true;
                input.Text=thread.Draft;input.CaretIndex=input.Text.Length;
                multi.IsChecked=thread.Continuous;depth.SelectedIndex=context.Limit==4?0:context.Limit==12?1:2;
                rows.Children.Clear();
                foreach(var part in thread.Messages)Bubble(part.Value,part.Key=="user");
                if(rows.Children.Count==0)Welcome();
                restoring=false;
            }
            void Welcome(){
                Bubble(online?"消息只在你点击「发给 AI」或按 Ctrl + Enter 后发送。点「发送预览」可查看会附上的历史和记忆。":"我在呢。今天过得怎么样？",false);
            }
            internal void Switch(bool target){
                if(closed||Busy||configuring||memoryVisible||previewPanel!=null)return;
                if(target && (config==null || !ValidKey(config))){ Settings(); if(config!=null)ValidKey(config); return; }
                if(online!=target||thread!=(target?session.Active.Thread:session.Local)){
                    Capture();Still();online=target;session.WasOnline=online;Restore();
                }
                Refresh();input.Focus();
            }
            void Indicators(){
                if(closed)return;
                bool activeAI=online&&config!=null;
                memoryBtn.Content=MemoryEnabled()?"记忆簿 · 开":"记忆簿";
                memoryBtn.ToolTip="已保存 "+MemoryCount()+" 条。只有你确认保存并允许使用的记忆才能随消息发出。";
                pickModel.Content=config==null?"选择模型  ▾":(config.Model.Length>18?config.Model.Substring(0,17)+"…":config.Model)+"  ▾";
                pickModel.ToolTip=config==null?"连接一个模型":session.Active.Label+"   ·   "+(config.Stream?"流式":"标准");
                if(activeAI){
                    stats.Content=thread.Requests==0?"Token 用量":thread.Requests>thread.Missing?thread.Total+" tokens"+(thread.Missing>0?" *":""):"Token 未报告";
                    stats.ToolTip=UsageText();
                    review.Content=thread.Continuous?"预览 "+context.Count+" 轮":"发送预览";
                    review.ToolTip="预览发送内容，包括当前消息、历史和本次匹配的记忆。";
                    depth.IsEnabled=thread.Continuous&&!Busy;
                }
            }
            void Refresh(){
                if(closed)return;
                local.Background=Ink(online?"#E4EFFB":navy);local.Foreground=Ink(online?dark:"#FFFFFF");
                ai.Background=Ink(online?teal:"#E4EFFB");ai.Foreground=Ink(online?"#FFFFFF":dark);
                foreach(var b in fast)b.Visibility=online?Visibility.Collapsed:Visibility.Visible;
                foreach(var e in new UIElement[]{multi,motion,depth,review,stats})e.Visibility=online?Visibility.Visible:Visibility.Collapsed;
                quickNote.Text=online?"Ctrl + Enter 发送":"Enter 发送";
                Canvas.SetLeft(quickNote,online?583:614);
                if(online)Note("正在使用 "+new Uri(config.Endpoint).Authority+"  ·  "+(MemoryEnabled()?"已允许附带相关记忆":"未开启长期记忆发送")+"  ·  服务可能收费");
                else Note("本地回复不联网。右键自己的消息可收藏到记忆簿。");
                Buttons();feed.ScrollToEnd();
            }
            void Buttons(){
                bool unlocked=!Busy;
                local.IsEnabled=ai.IsEnabled=edit.IsEnabled=newChat.IsEnabled=multi.IsEnabled=unlocked;
                pickModel.IsEnabled=memoryBtn.IsEnabled=review.IsEnabled=motion.IsEnabled=stats.IsEnabled=unlocked;
                input.IsReadOnly=!unlocked;
                go.Content=Busy?"停止生成":online?"发给 AI":"本地回复";
                go.Background=Ink(Busy?"#A24452":online?teal:navy);
                foreach(var b in fast)b.IsEnabled=unlocked;
                foreach(UIElement e in form.Children)e.IsEnabled=unlocked;
                probeBtn.IsEnabled=true;probeBtn.Content=Busy?"停止测试":"测试连接";
                Indicators();
            }
            TextBlock Bubble(string text,bool mine){
                var message=Text(text,14,mine?"#FFFFFF":dark);
                message.MaxWidth=443;message.TextWrapping=TextWrapping.Wrap;message.LineHeight=22;
                var cell=new Border{Child=message,Background=Ink(mine?"#245D89":"#FFFFFF"),
                    Margin=new Thickness(0,3,0,5),Padding=new Thickness(13,8,13,8),CornerRadius=new CornerRadius(12),
                    HorizontalAlignment=mine?HorizontalAlignment.Right:HorizontalAlignment.Left};
                var menu=new ContextMenu();
                var copy=new MenuItem{Header="复制这条消息"};
                copy.Click+=delegate{try{Clipboard.SetText(message.Text);Note("已复制这一条消息。");}catch(Exception){Note("剪贴板正忙，请重试。",true);}};
                menu.Items.Add(copy);
                if(mine){
                    var pin=new MenuItem{Header="记住这件事…"};pin.Click+=delegate{Remember(message.Text);};menu.Items.Add(pin);
                }
                cell.ContextMenu=menu;
                rows.Children.Add(cell);
                if(rows.Children.Count>52)rows.Children.RemoveAt(0);
                if(!restoring)feed.ScrollToEnd();return message;
            }
            void Clear(){
                if(Busy)return;
                thread.Clear();rows.Children.Clear();input.Clear();Still();
                if(!online)window.fox.topic8=0;
                Welcome();Indicators();Note("当前聊天已清空。记忆簿与用量统计保留。");
            }
            void Cancel(){
                if(running!=null){running.Cancel();Note("已请求停止，不会自动重发。");}
            }
            void Remember(string suggestion){
                if(Busy||closed||configuring||memoryVisible)return;
                Still();memoryVisible=true;main.Visibility=Visibility.Collapsed;
                try{OpenMemory(suggestion);}catch{ReturnFromMemory();Note("无法打开记忆簿。请检查本机设置目录。",true);}
            }
            internal void ReturnFromMemory(){
                memoryVisible=false;main.Visibility=Visibility.Visible;Refresh();
            }
            static string Command(string text){
                foreach(var prefix in new[]{"记住：","请记住：","帮我记住：","记住:","请记住:","帮我记住:"})
                    if(text.StartsWith(prefix,StringComparison.Ordinal))return text.Substring(prefix.Length).Trim();
                return null;
            }
            void Models(){
                if(Busy)return;
                if(session.Slots.Count==0){Settings();return;}
                var menu=new ContextMenu{PlacementTarget=pickModel,Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom};
                foreach(var slot in session.Slots){
                    var item=new MenuItem{Header=slot.Label+(slot.Persisted?"":"  ·  临时"),IsChecked=slot==session.Active,ToolTip=slot.Settings.Endpoint};
                    item.Click+=delegate{SelectProfile(slot);};menu.Items.Add(item);
                }
                menu.Items.Add(new Separator());
                var add=new MenuItem{Header="添加或更改模型…"};add.Click+=delegate{Settings();};menu.Items.Add(add);
                var remove=new MenuItem{Header="移除当前模型…"};remove.Click+=delegate{RemoveProfile();};menu.Items.Add(remove);
                menu.IsOpen=true;
            }
            void SelectProfile(IceProfile next){
                if(Busy||next==null)return;
                Capture();session.Active=next;SetCurrent();online=ValidKey(config);session.WasOnline=online;
                Still();Restore();Refresh();
                if(!online){Settings();ValidKey(config);}
            }
            void RemoveProfile(){
                if(Busy||session.Active==null)return;
                var slot=session.Active;
#if !VERIFY
                if(MessageBox.Show(window,"移除此模型的连接、已保存的密钥和本次聊天？记忆簿会保留。\n\n"+slot.Label,
                    "移除模型",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
#endif
                try{if(slot.Persisted)session.Warning=IceProfiles.Remove(slot.Settings);}
                catch{Note("无法修改已保存的模型。请检查本机设置目录。",true);return;}
                Capture();session.Slots.Remove(slot);session.Active=session.Slots.FirstOrDefault();SetCurrent();
                if(online){online=false;session.WasOnline=false;Restore();}
                Refresh();Note(session.Warning??"已移除这个模型。",session.Warning!=null);
            }
            string UsageText(){
                return "本次运行 · 当前模型\n"+(thread.LastUsage.Length==0?"暂未收到用量":thread.LastUsage)+"\n已报告总量   "+thread.Total+" tokens    ·    未报告总量 "+thread.Missing+" 次\n\n所有模型已报告 "+session.Usage+" tokens（含测试）\n仅统计服务商返回的用量，未报告、失败及停止的请求可能仍会计费。";
            }
            void UsageDetail(){ShowText("Token 用量",UsageText());}
            void Inspect(){
                if(Busy||!online)return;
                string prompt=input.Text.Trim();
                if(prompt.Length==0){Note("先写一条消息，再点这里查看本次会附上的历史和记忆。");return;}
                if(Command(prompt)!=null){Note("这是本地记忆指令。只会打开记忆簿，不会发给模型。");return;}
                string notes;
                try{notes=MemoryPrompt(prompt);}catch{Note("无法读取记忆，暂时不能预览。请检查记忆簿。",true);return;}
                var preview=context.Make(prompt,thread.Continuous,false,notes,session.Animate);
                var sb=new System.Text.StringBuilder();
                sb.AppendLine(session.Active.Label).AppendLine().AppendLine("角色说明与本次相关记忆").AppendLine(preview[0].Value);
                for(int i=1;i<preview.Count;i++)sb.AppendLine().AppendLine(i==preview.Count-1?"本次输入":preview[i].Key=="assistant"?"历史 · 小冰":"历史 · 我").AppendLine(preview[i].Value);
                ShowText("发送预览 · 尚未发送",sb.ToString());
            }
            void ClosePreview(){
                if(previewPanel==null)return;
                body.Children.Remove(previewPanel);previewPanel=null;main.Visibility=Visibility.Visible;
            }
            void ShowText(string title,string details){
                if(previewPanel!=null||Busy||memoryVisible||configuring)return;
                main.Visibility=Visibility.Collapsed;
                var overlay=previewPanel=new Grid{Width=694,Height=388,Background=Ink("#F3F8FF")};
                var label=Text(title,17,navy,true);label.Margin=new Thickness(14,11,12,0);label.VerticalAlignment=VerticalAlignment.Top;
                var content=Text(details,14);content.TextWrapping=TextWrapping.Wrap;content.LineHeight=24;
                var scroll=new ScrollViewer{Content=content,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Margin=new Thickness(15,53,12,12)};
                var close=new Button{Content="返回聊天",Width=104,Height=36,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(0,5,8,0)};
                close.Click+=delegate{ClosePreview();input.Focus();};overlay.Children.Add(label);overlay.Children.Add(scroll);overlay.Children.Add(close);body.Children.Add(overlay);close.Focus();
            }
        }
#if VERIFY
        internal static Func<LlmSettings,IList<Pair>,Action<string>,CancellationToken,Task<string>> TestSend;
        internal static bool TestConfirm;
        internal static LlmUsage TestUsage;
#endif
    }
}
