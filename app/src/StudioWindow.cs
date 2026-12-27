using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Xiaobing
{
    internal sealed class StudioWindow:Window
    {
        internal readonly FrameworkElement Root=Sprites.MakePanel("Studio.xaml");
        readonly Companion buddy;
        readonly Sprites art;
        readonly ClassicSceneIcons activityIcons=new ClassicSceneIcons();
        readonly Func<long> now;
        readonly FocusBar106 focusBar;
        readonly DispatcherTimer timer=new DispatcherTimer();
        readonly Conversation chat=new Conversation();
        readonly TextBox input;
        readonly Image portrait;
        readonly string[] tabs={"Chat","Desk","Prizes","Eggs"};
        readonly string[] hints={"离线情境对话 · 关窗清空原文，日记仅存次数","选择模式后可关窗 · 实验计时与专注相互独立","前 6 件奖励仍在右键菜单的「成长」里","相伴天数按日历累计，不需要连续上线。"};
        readonly string[] details={"随时抱一抱，主动靠近时也会抱抱你。","小冰自由活动时也能摆出迷你电脑。","打盹时换上云朵睡衣，睡醒会自动收好。","把庭院和四个游戏的背景换成极光小屋。","自由活动时穿上星光斗篷，和迷你电脑二选一。","翻看一路走来的故事、统计和纪念照。"};
        internal int Active {get;private set;}
        Diary D {get{return buddy.Book;}}
        string cache="";
        long sample;
        internal void Suspend(bool paused)
        {
            if(paused)timer.Stop();
            else{cache="";Refresh();timer.Start();}
        }
        internal T F<T>(string key) where T:FrameworkElement
        {
            var ctrl=Root.FindName(key) as T;
            if(ctrl==null)throw new InvalidOperationException(key);
            return ctrl;
        }
        internal Button Btn(string id){return F<Button>(id);}
        TextBlock Label(string id){return F<TextBlock>(id);}
        void Bind(string key,Action handler){Btn(key).Click+=delegate {handler();};}
        static Brush BrushOf(string col){return (Brush)new BrushConverter().ConvertFromString(col);}
        void Mark(string key,bool active)
        {
            var button=Btn(key);
            button.Background=BrushOf(active?"#1F5C80":"#EAF1FA");
            button.Foreground=active?Brushes.White:BrushOf("#214C73");
        }
        internal StudioWindow(Sprites a,Companion brain,Func<long> time,Rect work,int tab)
        {
            art=a;buddy=brain;now=time;Title="小冰的陪伴手记 · 10.6.2 灵动原生版";
            WindowStyle=WindowStyle.None; ResizeMode=ResizeMode.NoResize;Topmost=true;
            AllowsTransparency=true;Background=Brushes.Transparent;
            WindowStartupLocation=WindowStartupLocation.Manual;
            double z=Math.Min(1,Math.Min(work.Width/552,work.Height/548));
            Width=552*z;Height=548*z;Left=work.Left+(work.Width-Width)*.5;Top=work.Top+(work.Height-Height)*.5;
            Content=z==1?(object)Root:new Viewbox{Child=Root,Stretch=Stretch.Uniform};
            portrait=F<Image>("Portrait");input=F<TextBox>("Input");
            F<Image>("Sky").Source=art.Aurora;
            F<Grid>("Handle").MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e)
            {if(!e.Handled && Mouse.LeftButton==MouseButtonState.Pressed)DragMove();};
            Bind("Exit",Close);
            PreviewKeyDown+=delegate(object sender,KeyEventArgs e)
            {
                if(e.Key!=Key.Escape)return;
                e.Handled=true;
                if(F<Grid>("Paper").Visibility==Visibility.Visible)ClosePaper();else Close();
            };
            for(int i=0;i<4;i++)
            {
                int k=i;
                Bind("Tab"+i,()=>Page(k));
                Bind("Ask"+i,()=>Send(Btn("Ask"+k).Content.ToString()));
            }
            input.TextChanged+=delegate {Label("Placeholder").Visibility=input.Text.Length>0?Visibility.Hidden:Visibility.Visible;};
            input.KeyDown+=delegate(object sender,KeyEventArgs e)
            {
                if(e.Key==Key.Enter){e.Handled=true;Send(input.Text);}
            };
            Bind("Send",()=>Send(input.Text));
            Bind("AIChat",delegate {
                var host=Owner as Desktop;
                if(host!=null)host.OpenAiConversation();
            });
            Bind("Badge",()=>Page(1));
            var tasks=new[]{Move.Cheer,Move.Water,Move.NightLight};
            var workPics=new[]{new Frame(32,1),new Frame(33,4),new Frame(0,0)};
            var actPics=new[]{new Frame(35,4),new Frame(40,0),new Frame(34,1)};
            for(int i=0;i<3;i++)
            {
                int k=i;
                activityIcons.Add(F<Image>("DeskPic"+i),workPics[i]);
                activityIcons.Add(F<Image>("DoPic"+i),actPics[i]);
                Bind("Mode"+i,()=>{buddy.Desk((k+1)%3,now());cache="";Refresh();});
                Bind("Do"+i,()=>{buddy.Play(tasks[k],now());Refresh();});
            }
            var check=F<CheckBox>("Quiet");check.IsChecked=D.MutedInvites;
            check.Click+=delegate {D.MutedInvites=check.IsChecked==true;buddy.Save();};
            focusBar=new FocusBar106(buddy,now);
            F<Border>("FocusHost106").Child=focusBar;
            Bind("Short",()=>F<TextBox>("Minutes").Text="15");
            Bind("Hour",()=>F<TextBox>("Minutes").Text="60");
            Bind("Alarm",Arm);
            Bind("Stop",()=>{buddy.SetAlarm(0,DateTime.UtcNow);Label("AlarmNote").Text="计时已取消。";Refresh();});
            Label("AlarmNote").Text="设置 1 至 1440 分钟。到点提醒，请自行查看实验结果。";
            var award=new[]{new Frame(37,4),new Frame(32,5),new Frame(39,0),new Frame(31,4),new Frame(39,4),new Frame(41,5)};
            for(int i=0;i<6;i++)
            {
                int k=i;
                F<Image>("AwardPic"+i).Source=i==3 ? art.Aurora : art[award[i]];
                Bind("Award"+i,()=>Use(k));
                Btn("Award"+i).ToolTip=details[k];
                Btn("Award"+i).MouseEnter+=delegate{Label("Detail").Text=details[k];};
            }
            var icons=new[]{new Frame(18,4),new Frame(37,1),new Frame(40,4),new Frame(36,4),new Frame(41,1),new Frame(41,3),new Frame(35,2),new Frame(35,5)};
            for(int i=0;i<8;i++)
            {
                int k=i;activityIcons.Add(F<Image>("EggPic"+k),icons[k]);
                Bind("Egg"+k,()=>Reveal(k));
            }
            Bind("Back",ClosePaper);
            Bind("DateSave",Birthday);
            Bind("DateClear",()=>{buddy.SetBirthday(0);SetDate();});
            SetDate();
            Bubble(D.Reminder?"你让我守着的实验计时已经到啦，记得去看看。":D.Pages.Count>1 ? D.Recollection(false) :
                "我在呀！今天想和我聊聊，还是去书桌一起写代码、读论文？",false);
            Page(tab);
            timer.Interval=TimeSpan.FromMilliseconds(buddy.Book.Link.Quality==0?67:40);
            timer.Tick+=delegate {Refresh();};
            Loaded+=delegate {timer.Start();};
            Closed+=delegate {timer.Stop();input.Clear();F<StackPanel>("Rows").Children.Clear();};
#if VERIFY
            Opacity=0;ShowActivated=false;ShowInTaskbar=false;
#else
            Loaded+=delegate {if(ShowActivated && Active==0)input.Focus();};
#endif
        }
        internal void Page(int which)
        {
            Active=which;ClosePaper();
            for(int i=0;i<4;i++)
            {
                Mark("Tab"+i,i==which);
                F<FrameworkElement>(tabs[i]).Visibility=i==which ? Visibility.Visible : Visibility.Collapsed;
            }
            Label("Foot").Text=hints[which];
            if(which==2) Label("Detail").Text="点奖励查看用途，达到亲密度后即可使用。";
            cache="";Refresh();
#if !VERIFY
            if(which==0 && IsVisible)input.Focus();
#endif
        }
        void Arm()
        {
            if(D.Reminder){buddy.SetAlarm(0,DateTime.UtcNow);Label("AlarmNote").Text="提醒已确认。";Refresh();return;}
            int n;
            if(!int.TryParse(F<TextBox>("Minutes").Text,out n) || n<1 || n>1440)
            {Label("AlarmNote").Text="请输入 1 到 1440 之间的整数。";return;}
            buddy.SetAlarm(n,DateTime.UtcNow);
            Label("AlarmNote").Text="到点会提醒你。若中途退出小冰，会在下次启动时检查。";
            buddy.Say("好，我看着时间",now(),2100,false);Refresh();
        }
        void Birthday()
        {
            int m,d;
            if(!int.TryParse(F<TextBox>("Month").Text,out m)|| !int.TryParse(F<TextBox>("Day").Text,out d) ||
                m<1 || m>12 || d<1 || d>31 || !buddy.SetBirthday(100*m+d))
            {Label("BirthdayText").Text="请检查日期，例如 6 月 18 日。";return;}
            SetDate();var day=DateTime.Now;
            if(day.Month==m && day.Day==d && D.LastCake!=Diary.Stamp(day))
            {D.LastCake=Diary.Stamp(day);buddy.Surprise(6,now());}
            Refresh();
        }
        void SetDate()
        {
            F<TextBox>("Month").Text=D.Birthday==0?"":(D.Birthday/100).ToString();
            F<TextBox>("Day").Text=D.Birthday==0?"":(D.Birthday%100).ToString();
            Label("BirthdayText").Text=D.Birthday==0?"可选 · 只在本机记录生日月日。":"已记下 "+D.Birthday/100+" 月 "+D.Birthday%100+" 日，到时给你留一块蛋糕。";
        }
        void Use(int k)
        {
            Label("Detail").Text=details[k];
            if(D.Unlocked<=6+k)return;
            buddy.Reward(k+6,now());cache="";Refresh();
            if(k==5) OpenPaper(true);
        }
        void Reveal(int k)
        {
            Label("Clue").Text=Diary.Clues[k];
            if(!D.Found(k))return;
            // Replaying a discovery does not add fictitious diary events.
            if(k==0)buddy.HeartReplay(now());else buddy.Play(Companion.Surprises[k],now());
            if(k==5)OpenPaper(false);
            Refresh();
        }
        void OpenPaper(bool album)
        {
            Label("PaperTitle").Text=album?"永恒纪念册":"相伴满月 · 给你的信";
            Label("Letter").Text=album?D.Album():D.Letter();
            var gallery=F<WrapPanel>("Photos");gallery.Children.Clear();
            if(album)foreach(var p in D.Pages)
            {
                if(!p.Photo)continue;
                var item=new StackPanel {Width=103,Margin=new Thickness(4,12,4,0)};
                item.Children.Add(new Image{Width=92,Height=98,Source=art.DayLook(p)});
                item.Children.Add(new TextBlock{Text=p.Date,TextAlignment=TextAlignment.Center,FontSize=11});
                gallery.Children.Add(item);
            }
            F<Grid>("Paper").Visibility=Visibility.Visible;F<ScrollViewer>("ReadScroll").ScrollToTop();
        }
        void ClosePaper(){F<Grid>("Paper").Visibility=Visibility.Collapsed;}
        void Bubble(string value,bool mine)
        {
            var rows=F<StackPanel>("Rows");
            var line=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=mine?HorizontalAlignment.Right:HorizontalAlignment.Left,
                                    Margin=new Thickness(0,4,0,4)};
            if(!mine)
            {
                var pose=buddy.SpiritPose(now());
                ImageSource icon=art.DawnLook(pose,buddy,false);
                line.Children.Add(new Image{Source=icon,Width=44,Height=47,
                    Margin=new Thickness(0,0,6,0),VerticalAlignment=VerticalAlignment.Top});
            }
            line.Children.Add(new Border{Background=BrushOf(mine?"#226788":"#FFFFFF"),CornerRadius=new CornerRadius(12),Padding=new Thickness(13,9,13,10),
                Child=new TextBlock{Text=value,MaxWidth=341,TextWrapping=TextWrapping.Wrap,LineHeight=21,Foreground=mine?Brushes.White:BrushOf("#203F5A")}});
            rows.Children.Add(line);
            while(rows.Children.Count>40)rows.Children.RemoveAt(0);
            F<ScrollViewer>("History").ScrollToEnd();
        }
        internal void Send(string message)
        {
            if(string.IsNullOrWhiteSpace(message))return;
            Bubble(message.Trim(),true);
            input.Clear();Bubble(chat.Reply(message,buddy,now()),false);cache="";Refresh();
#if !VERIFY
            input.Focus();
#endif
        }
        internal void Refresh()
        {
            long t=now();
            var pose=buddy.SpiritPose(t);
            activityIcons.Refresh(art,buddy);
            var image=art.DawnLook(pose,buddy,buddy.InBed);
            if(portrait.Source!=image)portrait.Source=image;
            string alarm=buddy.AlarmText(DateTime.UtcNow);
            if(t<sample && cache!="" && Label("Time").Text==alarm)return;
            sample=t+420;
            if(Active==1)focusBar.Refresh();
            var h=buddy.Personality;
            Label("Time").Text=alarm;
            Btn("Badge").Content=D.Reminder?"计时已到 ›":D.AlarmUtc!=0 ? alarm+" ›" : Companion.DeskName(D.WorkMode)+" ›";
            string key=D.Points+"/"+D.WorkMode+"/"+D.Eggs+"/"+D.Through+"/"+h.Flavor+"/"+h.Character+"/"+D.AlarmUtc+"/"+D.Reminder+"/"+buddy.SaveProblem;
            if(cache==key)return;cache=key;
            Label("Nature").Text=h.Character+"   ·   "+h.Flavor;
            Label("Bond").Text="相伴第 "+D.Days+" 天    ·    "+D.Title+"    ·    亲密度 "+D.Points;
            Label("Foot").Text=buddy.SaveProblem?"未能保存，请检查小冰的记忆文件夹。":hints[Active];
            Btn("Stop").IsEnabled=D.AlarmUtc!=0;
            Btn("Alarm").Content=D.Reminder?"知道啦":D.AlarmUtc!=0?"重新计时":"开始计时";
            Label("DeskLine").Text=D.WorkMode==0?"选择陪伴模式，或点下方按钮和小冰一起歇一会儿。":
                "正在"+Companion.DeskName(D.WorkMode)+"，暂停自动探索和打盹。选「自由活动」结束。";
            for(int i=0;i<3;i++) Mark("Mode"+i,(i+1)%3==D.WorkMode);
            int u=D.Unlocked;
            Label("Next").Text=u==12?"全部奖励已解锁  ·  此生相伴":"再攒 "+(Diary.Gates[u]-D.Points)+" 点，解锁「"+Diary.UnlockNames[u]+"」";
            F<Border>("Progress").Width=496*(u==12 ? 1 : D.Points/(double)Diary.Gates[u]);
            bool[] on={false,D.Computer,D.PJs,D.Aurora,D.Starlight,false};
            for(int i=0;i<6;i++)
            {
                bool open=u>6+i;
                Label("AwardName"+i).Text=open ? (on[i]?"已开启 · 点此关闭":Diary.Ranks[i]+" · 可用") : Diary.Ranks[i]+" · "+Diary.Gates[6+i]+" 点";
                F<Image>("AwardPic"+i).Opacity=open?1:.57;
                Btn("Award"+i).BorderBrush=on[i]?BrushOf("#249180"):Brushes.Transparent;
            }
            int found=0;
            for(int i=0;i<8;i++)
            {
                bool ok=D.Found(i);if(ok)found++;
                Btn("Egg"+i).Background=BrushOf(ok?"#DEF3EC":"#EFF4FA");
                Label("EggText"+i).Text=(ok?"✓ ":"")+Diary.EggNames[i];F<Image>("EggPic"+i).Opacity=ok?1:.57;
            }
            Label("Found").Text="已点亮   "+found+" / 8";
        }
    }
}
