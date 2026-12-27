using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using PanelBase=System.Windows.Controls.Panel;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        internal LifeWindow Journal {get;private set;}
        internal void OpenLife()
        {
            if(closing || retired)return;
            if(Extra!=null){Extra.Activate();return;}
            StopPlay();
            if(Journal!=null){Journal.Activate();return;}
            if(Settings!=null){Settings.Activate();return;}
            if(House!=null){House.Activate();return;}
            if(Court!=null){Court.Activate();return;}
            if(Studio!=null){Studio.Activate();return;}
            DismissMenu();ReturnToRest();buddy.Busy=true;
            Journal=new LifeWindow(art,buddy,NearPet()){Owner=this};
            Journal.Closed+=delegate
            {
                int action=Journal.Selected;
                Journal=null;buddy.Busy=Away;buddy.Contact(Now);
                if(!closing && !retired && !Away && action>=0)buddy.PerformScene(action,Now);
            };
            Journal.Show();
#if !VERIFY
            Journal.Activate();
#endif
        }
    }

    internal sealed class LifeWindow : Window
    {
        internal readonly FrameworkElement Root=Sprites.MakePanel("Life.xaml");
        readonly Companion fox;
        readonly Sprites art;
        readonly DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Background);
        readonly System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew();
        readonly Image[] thumbs=new Image[6];
        internal int Selected=-1;
        int active,period=-1,selectedToken=-1;
        string lastText;
        Diary Book {get{return fox.Book;}}
        static Brush Ink(string c){var v=(Brush)new BrushConverter().ConvertFromString(c);v.Freeze();return v;}
        internal T F<T>(string name) where T:FrameworkElement {return (T)Root.FindName(name);}
        TextBlock Label(string name){return F<TextBlock>(name);}
        static readonly string[] shades={"#E6F3FF","#FCEBE9","#EFEAFD","#E4F4EC","#FFF1DA","#E9EFFD"};
        static readonly string[] tokens={
            "M32,4 L40,22 60,25 45,40 49,60 32,50 15,60 19,40 4,25 24,22Z M32,4 L32,33 4,25 M32,33 L49,60",
            "M32,17 C17,-9 3,16 16,26 C-9,24 8,57 22,44 C9,68 53,68 42,44 C62,58 70,21 48,26 C61,10 35,-5 32,17 M25,32 A7,7 0 1 1 39,32 A7,7 0 1 1 25,32",
            "M5,58 L42,20 M13,50 C11,22 18,14 57,5 C55,36 45,51 13,50 Z M27,36 L26,22 M27,36 L43,37",
            "M32,3 L32,61 M7,17 L57,47 M7,47 L57,17 M24,9 L32,16 40,9 M24,55 L32,48 40,55 M8,26 L18,24 16,12 M56,26 L46,24 48,12 M8,38 L18,40 16,52 M56,38 L46,40 48,52",
            "M32,3 C29,12 12,26 12,40 A20,20 0 1 0 52,40 C52,26 35,11 32,3 Z M21,40 Q22,45 27,48",
            "M17,23 L3,15 7,32 3,49 17,41 M47,23 L61,15 57,32 61,49 47,41 M14,32 A18,18 0 1 1 50,32 A18,18 0 1 1 14,32 M24,17 L17,37 M41,18 L29,49 M50,32 L43,46"};
        internal LifeWindow(Sprites sprites,Companion buddy,Rect area)
        {
            fox=buddy;art=sprites;
            Title="小冰的生活手帐 · 10.6.2 灵动原生版";Topmost=true;ShowInTaskbar=false;
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
            WindowStartupLocation=WindowStartupLocation.Manual;AllowsTransparency=true;Background=Brushes.Transparent;
            double scale=Math.Min(1,Math.Min((area.Width-16)/674,(area.Height-16)/555));
            Width=674*scale;Height=555*scale;
            Left=area.Left+(area.Width-Width)/2;Top=area.Top+(area.Height-Height)/2;
            Content=scale==1?(object)Root:new Viewbox{Child=Root,Stretch=Stretch.Uniform};
#if VERIFY
            Opacity=0;ShowActivated=false;
#endif
            F<Grid>("Handle").MouseLeftButtonDown+=delegate(object s,MouseButtonEventArgs e)
            {if(!e.Handled && Mouse.LeftButton==MouseButtonState.Pressed)DragMove();};
            PreviewKeyDown+=delegate(object s,KeyEventArgs e){if(e.Key==Key.Escape){e.Handled=true;Close();}};
            F<Button>("Exit").Click+=delegate {Close();};
            for(int i=0;i<3;i++){int k=i;F<Button>("Tab"+k).Click+=delegate {Page(k);};}
            int[] order={0,5,3,1,4,2};
            foreach(int index in order)
            {
                int k=index;
                var button=new Button{Background=Ink(shades[k]),ToolTip=Companion.SceneLines[k]};
                var content=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};
                thumbs[k]=new Image{Height=78,Width=76,Source=art[new Frame(49+k,3)]};
                content.Children.Add(thumbs[k]);
                content.Children.Add(new TextBlock{Text=Companion.SceneNames[k],HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,3,0,2)});
                button.Content=content;button.Click+=delegate {Selected=k;Close();};
                F<PanelBase>("Clips").Children.Add(button);
            }
            var life=Book.Life;
            F<CheckBox>("Auto").IsChecked=life.Enabled;
            F<CheckBox>("Chase").IsChecked=life.Chase;
            F<CheckBox>("Bed").IsChecked=life.Bedtime;
            foreach(string id in new[]{"Auto","Chase","Bed"})F<CheckBox>(id).Click+=delegate {Change();};
            var pace=F<ComboBox>("Pace");
            pace.ItemsSource=new[]{"安静","自然","活泼"};pace.SelectedIndex=life.Pace;pace.SelectionChanged+=delegate {Change();};
            selectedToken=Book.LastKeepsake;
            timer.Interval=TimeSpan.FromMilliseconds(180);timer.Tick+=delegate {RenderPage();};
            IsVisibleChanged+=delegate {if(IsVisible)timer.Start();else timer.Stop();};
            Closed+=delegate {timer.Stop();};
            Page(0);
        }
        void Change()
        {
            var life=Book.Life;
            life.Enabled=F<CheckBox>("Auto").IsChecked==true;
            life.Chase=F<CheckBox>("Chase").IsChecked==true;
            life.Bedtime=F<CheckBox>("Bed").IsChecked==true;
            life.Pace=Math.Max(0,F<ComboBox>("Pace").SelectedIndex);
            fox.ResetPace();fox.Save();Page(2);
        }
        internal void Page(int index)
        {
            active=index;
            string[] tabs={"Daily","Box","Routine"};
            for(int i=0;i<3;i++)
            {
                var tab=F<Button>("Tab"+i);
                tab.Background=Ink(index==i?"#265782":"#EBF2FA");
                tab.Foreground=index==i?Brushes.White:Ink("#385676");
                F<Grid>(tabs[i]).Visibility=index==i?Visibility.Visible:Visibility.Collapsed;
            }
            timer.Interval=TimeSpan.FromMilliseconds(active==0?180:720);
            Label("Hint").Text=active==0?"点动作只演示一次，亲密度和收藏不会变。":active==1?
                "第一次摸头或喂食就有礼物，之后每跨过 10 点亲密度可再领一件，每天最多一件。":
                fox.SaveProblem?"保存失败，请检查存档文件夹":"更改自动保存。专注、工作或隐藏时，新的日常动作会暂停。";
            if(active==2)
            {
                F<CheckBox>("Chase").IsEnabled=F<ComboBox>("Pace").IsEnabled=fox.LifeEnabled;
                Label("Help").Text=Book.MutedInvites?"已关闭主动邀请，日常和睡前仪式也会暂停。可在陪伴手记里重新打开。":
                    !fox.LifeEnabled?"自主日常已关闭。原有的待机动作及探索、自动打盹等设置仍然保留。":
                    !Book.AutoNap?"自动打盹已关闭，开启后才能看到睡前仪式。":
                    "白天用鼠标从小冰身边快速横向划过，停在另一侧。需要开启跟随、探索和主动靠近，并解除位置锁定。";
            }
            lastText=null;RenderPage();
        }
        void RefreshBox()
        {
            var grid=F<PanelBase>("Tokens");grid.Children.Clear();
            int count=0;
            string[] inks={"#C68935","#CC6372","#B66A45","#327EBC","#148E99","#D2645A"};
            string[] fills={"#FFE29C","#FFD3DC","#FFB87D","#D9F6FF","#A1ECE6","#FFBDB0"};
            for(int i=0;i<6;i++)
            {
                int k=i;
                bool has=(Book.KeepsakeMask&(1<<i))!=0;
                if(has)count++;
                var tile=new Button{Background=Ink(has?shades[i]:"#F0F4F8"),BorderBrush=i==selectedToken?Ink(inks[i]):Brushes.Transparent};
                var line=new StackPanel{Orientation=Orientation.Horizontal};
                line.Children.Add(new System.Windows.Shapes.Path{Width=42,Height=42,Stretch=Stretch.Uniform,Data=Geometry.Parse(tokens[i]),
                    StrokeLineJoin=PenLineJoin.Round,StrokeThickness=i==3?3:1.8,Stroke=Ink(has?inks[i]:"#97ADBF"),
                    Fill=i==3?Brushes.Transparent:Ink(has?fills[i]:"#E1EAF1")});
                var words=new StackPanel{Margin=new Thickness(14,0,0,0),VerticalAlignment=VerticalAlignment.Center};
                words.Children.Add(new TextBlock{Text=Diary.KeepsakeNames[i]});
                words.Children.Add(new TextBlock{Text=has?"已收藏":"还在准备",Foreground=Ink(has?"#166F65":"#62788D"),FontWeight=FontWeights.Normal,FontSize=11,Margin=new Thickness(0,4,0,0)});
                line.Children.Add(words);tile.Content=line;
                tile.Click+=delegate {selectedToken=k;RefreshBox();};
                grid.Children.Add(tile);
            }
            Label("Count").Text="我的收藏   "+count+" / 6";
            Label("Next").Text=count==0?"摸摸小冰，收下第一份礼物":count==6?"六份小心意，都在这里啦":
                (Book.Keepsakes.ClaimedDate==Book.Through?"今天已收到   ·   ":"")+"下一份需要 "+((Book.Keepsakes.ClaimedTier+1)*10)+" 点亲密度";
            Label("Note").Text=selectedToken<0?"我会把遇见的好东西，悄悄留一份给你。":
                (Book.KeepsakeMask&(1<<selectedToken))!=0?Diary.KeepsakeNotes[selectedToken]:"等收到「"+Diary.KeepsakeNames[selectedToken]+"」就能看到小冰的留言啦。";
        }
        void RefreshTimes()
        {
            var grid=F<PanelBase>("Times");grid.Children.Clear();
            for(int i=0;i<6;i++)
            {
                bool now=i==period;
                var text=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
                text.Children.Add(new TextBlock{Text=Companion.Starts[i].ToString("00")+":00   "+Companion.Hours[i]+(now?"   ·   现在":""),Foreground=Ink(now?"#12675E":"#294A6B"),FontWeight=FontWeights.SemiBold});
                text.Children.Add(new TextBlock{Text=Companion.Plans[i],Margin=new Thickness(0,4,0,0),FontSize=12,Foreground=Ink("#425E72")});
                grid.Children.Add(new Border{Child=text,Margin=new Thickness(3),Padding=new Thickness(13,0,0,0),CornerRadius=new CornerRadius(12),
                    Background=Ink(now?"#D7F5EA":"#EEF3FA"),BorderBrush=now?Ink("#57B5A1"):Brushes.Transparent,BorderThickness=new Thickness(1)});
            }
        }
        void RenderPage()
        {
            long t=clock.ElapsedMilliseconds;
            if(active==0)for(int i=0;i<6;i++)
            {
                var clip=Animation.Get(Companion.Scenes[i]);
                thumbs[i].Source=art[clip.At((t+i*770+1020)%clip.Duration)];
            }
            string text=Book.Through+fox.LifeFeeling+fox.LifeActivity+fox.LifePeriod+Book.Points+Book.KeepsakeMask+Book.Page.Moments();
            if(lastText==text)return;
            lastText=text;
            period=fox.LifePeriod;
            F<Image>("Landscape").Source=period==5?art.Aurora:art.Grounds[fox.Season];
            F<Image>("Face").Source=art[new[]{new Frame(49,1),new Frame(54,4),new Frame(52,3),new Frame(44,3),new Frame(51,1),new Frame(33,1)}[fox.LifeMood]];
            Label("Mood").Text=fox.LifeFeeling;Label("Clock").Text=Companion.Hours[period]+"   /   相伴第 "+Book.Days+" 天   /   亲密度 "+Book.Points;
            Label("Phrase").Text=fox.Thought;Label("Activity").Text="小冰"+fox.LifeActivity+"     ·     "+fox.Personality.Character;
            Label("Date").Text=Book.Through;
            var moments=F<PanelBase>("Moments");moments.Children.Clear();
            var notes=Book.Page.Moments().Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries);
            if(notes.Length==0)notes=new[]{"摸摸我的头，写下今天的第一件小事吧。"};
            for(int i=notes.Length-1;i>=Math.Max(0,notes.Length-6);i--)
                moments.Children.Add(new TextBlock{Text=notes[i],FontSize=12,Foreground=Ink("#2F526D"),
                    ToolTip=notes[i],VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis});
            if(active==1)RefreshBox();
            if(active==2)RefreshTimes();
        }
    }
}
