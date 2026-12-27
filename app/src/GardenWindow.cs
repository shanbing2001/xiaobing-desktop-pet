using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Xiaobing
{
    internal sealed partial class LawnView : FrameworkElement
    {
        readonly Sprites art;
        readonly Companion buddy;
        internal GardenRun Game;
        static readonly Brush shade=new SolidColorBrush(Color.FromArgb(66,39,66,96));
        static readonly Brush halo=new SolidColorBrush(Color.FromArgb(120,255,255,255));
        static readonly Pen rim=new Pen(Brushes.White,2);
        internal LawnView(Sprites art,Companion buddy)
        {
            this.art=art;this.buddy=buddy;
            Width=672;Height=378;Cursor=Cursors.Hand;
            RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);
        }
        static void Draw(DrawingContext dc,ImageSource img,double x,double y,double w,double h,double angle)
        {
            if(angle!=0) dc.PushTransform(new RotateTransform(angle,x,y));
            dc.DrawImage(img,new Rect(x-w*.5,y-h*.5,w,h));
            if(angle!=0) dc.Pop();
        }
        void Fox(DrawingContext dc,GardenRun g)
        {
            bool calm=buddy.D8.CalmRig || !buddy.Book.Seven.Motion;
            double lift=0;
            if(!calm && !g.Airborne){
                if(g.Kind==GameKind.Snow && g.Busy)
                    lift=17*Math.Sin(Math.PI*Desktop.Clamp(g.HitAge/.52,0,1));
                if(g.Kind==GameKind.Hide && g.Shown)
                    lift=21*Math.Sin(Math.PI*Desktop.Clamp(g.HitAge/.43,0,1));
            }
            double scale=1-.39*Town95.Smooth((GardenRun.Floor-g.Y+lift)/150);
            dc.DrawEllipse(shade,null,new Point(g.X,307),51*scale,8*scale);
            ImageSource actor;
            if(!calm && buddy.D8.Details && (g.Pose.Row==1 || g.Pose.Row==2)){
                var stride=TownStep105.Home;
                stride.Distance=g.WalkDistance*160/136;
                stride.Direction=g.Pose.Row==2?-1:1;
                actor=art.Resolve102(stride.Stride(buddy.D8.Theme),buddy.D8.Theme,buddy.D8.Style,
                    buddy.Book.Wear,buddy.Worn+1,false,false);
            }else actor=art.DawnLook(g.Pose,buddy,false);
            Draw(dc,actor,g.X,g.Y-64-lift,136,147,0);
            if(!calm && g.HitAge<.5)
            {
                double k=g.HitAge*2;
                for(int i=0;i<9;i++)
                {
                    double a=(i-4)*.47,d=52+k*57;
                    dc.DrawEllipse(i%2==0 ? Brushes.Gold : Brushes.White,null,
                        new Point(g.X+d*Math.Sin(a),g.Y-85-d*Math.Cos(a)),5-4*k,5-4*k);
                }
            }
        }
        protected override void OnRender(DrawingContext dc)
        {
            var g=Game; if(g==null) return;
            dc.DrawImage(buddy.Book.Aurora ? art.Aurora : art.Grounds[buddy.Season],new Rect(0,0,672,378));
            bool calm=buddy.D8.CalmRig || !buddy.Book.Seven.Motion;
            if(g.Extra!=null){g.Extra.Draw(dc,art,buddy,calm);return;}
            if(g.Kind==GameKind.Hide)
            {
                for(int i=0;i<3;i++)
                {
                    double cx=GardenRun.Bush(i);
                    dc.DrawEllipse(shade,null,new Point(cx,306),72,9);
                    if(!g.Shown && g.Hole==i && g.EarHeight>0)
                    {
                        dc.PushClip(new RectangleGeometry(new Rect(cx-66,110,132,98)));
                        var idle=new Frame(0,0);
                        ImageSource glimpse=art.DawnLook(idle,buddy,false);
                        Draw(dc,glimpse,cx,271-g.EarHeight,134,145,0);dc.Pop();
                    }
                    double shake=(g.Hole==i && !g.Shown && !calm) ? g.EarHeight*.07*Math.Sin(g.Time*10) : 0;
                    if(g.LastBush==i && !calm)shake+=6*Math.Sin((g.Time-g.LastMiss)*31)*(1-Town95.Smooth((g.Time-g.LastMiss)/.45));
                    if(i==g.Hovered && !g.Shown)dc.DrawEllipse(glow107,null,new Point(cx,235),111,105);
                    Draw(dc,art.Toys[4],cx,248,181,141,shake);
                    Bush107(dc,g,i,cx,calm);
                }
                if(g.Shown) Fox(dc,g);
                return;
            }
            if(g.Kind==GameKind.Ball)Aim107(dc,g,calm);
            if(g.Kind==GameKind.Snow && g.FlakePresent)Snow107(dc,g,calm);
            Fox(dc,g);
            if(g.Kind==GameKind.Ball && !g.Busy){
                if(!g.Shooting)dc.DrawEllipse(shade,null,new Point(336,342),22,5);
                Draw(dc,art.Toys[0],g.TargetX,g.TargetY,45,45,g.Rotation);
            }
            if(g.Kind==GameKind.Fly)Fly107(dc,g,calm);
            if(g.Kind==GameKind.Snow && g.FlakePresent){
                dc.DrawEllipse(halo,rim,new Point(g.TargetX,g.TargetY),25,25);
                Draw(dc,art.Gifts[0],g.TargetX,g.TargetY,44,48,g.Rotation);
            }
        }
    }

    internal sealed class GardenWindow : Window
    {
        internal readonly FrameworkElement Root=Sprites.MakePanel("Lawn.xaml");
        internal readonly LawnView Field;
        internal bool ChooseAnother { get; private set; }
        internal GardenRun Round {get {return Field.Game;}}
        readonly DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Background);
        readonly Stopwatch clock=new Stopwatch();
        readonly Func<long> now;
        readonly Companion buddy;
        readonly Sprites art;
        readonly GameKind kind;
        readonly TextBlock score,feedback;
        readonly Grid shade;
        readonly Border toast;
        bool left,right,slow;
        static readonly Brush achieved=PlayArt.Ink("#249790"),unlit=PlayArt.Ink("#D8E7F4");
        internal static ImageSource Emblem107(Sprites a,GameKind id){
            switch(id){
                case GameKind.Ball:return a.Toys[0];
                case GameKind.Hide:return a.Toys[4];
                case GameKind.Fly:return a.Toys[1];
                case GameKind.Snow:return a.Gifts[0];
                case GameKind.Pairs:return a.Gifts[1];
                case GameKind.Lights:return a.Gifts[2];
                case GameKind.Jump:return a.Gifts[4];
                default:return GardenFishing107.Badge();
            }
        }
        internal bool Slow107 {get{return slow;}}
        void Tempo107(bool value){
            slow=value;
            var b=Find<Button>("Tempo");b.Content=value?"舒缓速":"标准速";
            b.Background=value?PlayArt.Ink("#DEF4EC"):PlayArt.Ink("#EAF2FB");
            b.ToolTip=value?"切换为标准速度":"切换为舒缓速度，奖励相同";
        }
        void Progress107(GardenRun g){
            var rack=Find<System.Windows.Controls.Primitives.UniformGrid>("Progress");
            rack.Columns=g.Goal;rack.Children.Clear();
            for(int i=0;i<g.Goal;i++)
                rack.Children.Add(new Border{Width=8,Height=8,Margin=new Thickness(1.5,0,1.5,0),
                    CornerRadius=new CornerRadius(4),Background=i<g.Score?achieved:unlit});
            score.Text=g.Score+" / "+g.Goal;
        }
        int previous=-1;
        Frame cardPose;
        internal T Find<T>(string name) where T : FrameworkElement { return (T)Root.FindName(name); }
        internal GardenWindow(Sprites a,Companion b,Func<long> t,GameKind k,Rect bounds)
        {
            art=a;buddy=b;now=t;kind=k;
            Title="小冰的四季庭院 · "+GardenRun.Titles[(int)kind];
            WindowStyle=WindowStyle.None; ResizeMode=ResizeMode.NoResize;
            Background=Brushes.Transparent; AllowsTransparency=true; Topmost=true;
            WindowStartupLocation=WindowStartupLocation.Manual;
            double scale=Math.Min(1,Math.Min(bounds.Width/704,bounds.Height/506));
            Width=704*scale; Height=506*scale;
            Left=bounds.Left+(bounds.Width-Width)/2;Top=bounds.Top+(bounds.Height-Height)/2;
            Content=scale==1 ? (object)Root : new Viewbox {Child=Root,Stretch=Stretch.Uniform};
            Field=new LawnView(art,buddy);
            Find<Grid>("Stage").Children.Insert(0,Field);
            score=Find<TextBlock>("Score");feedback=Find<TextBlock>("Feedback");shade=Find<Grid>("Shade");toast=Find<Border>("Toast");
            Find<TextBlock>("Title").Text=GardenRun.Titles[(int)kind];
            Find<Image>("Emblem").Source=Emblem107(art,k);
            Tempo107(buddy.D8.CalmRig || !buddy.Book.Seven.Motion);
            Find<Button>("Tempo").Click+=delegate{Tempo107(!slow);if(Round.Started && !Round.Paused && !Round.Won)Field.Focus();};
            Find<TextBlock>("Help").Text=GardenRun.Help[(int)kind];
            Find<StackPanel>("Handle").MouseLeftButtonDown+=delegate {if(Mouse.LeftButton==MouseButtonState.Pressed) DragMove();};
            Find<Button>("Exit").Click+=delegate { Close(); };
            Find<Button>("Go").Click+=delegate { Play(); };
            Find<Button>("Choose").Click+=delegate {ChooseAnother=true;Close();};
            Find<Button>("Pause").Click+=delegate { Pause(); };
            Deactivated+=delegate {Pause();};
            Activated+=delegate {Field.InvalidateVisual();UpdateMascot();};
            Closed+=delegate { timer.Stop(); clock.Stop(); };
            Field.FocusVisualStyle=null;
            Field.MouseMove+=delegate(object sender,MouseEventArgs e) {
                Point p=e.GetPosition(Field);if(!left && !right)Round.Hover(p.X,p.Y);
            };
            Field.MouseLeave+=delegate{Round.Hover(-1,-1);};
            Field.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){
                Point p=e.GetPosition(Field);Round.Click(p.X,p.Y);Refresh();e.Handled=true;
            };
            PreviewKeyDown+=delegate(object sender,KeyEventArgs e){e.Handled=Press107(e.Key,e.IsRepeat);};
            PreviewKeyUp+=delegate(object sender,KeyEventArgs e){
                if(e.Key==Key.Left || e.Key==Key.Right)Release107(e.Key);
            };
            timer.Interval=TimeSpan.FromMilliseconds(16);
            timer.Tick+=delegate {
                double dt=Math.Min(.08,clock.Elapsed.TotalSeconds);clock.Restart();Tick107(dt);
            };
            Reset();
            Card("来和我玩"+GardenRun.Titles[(int)kind]+"吧",GardenRun.Help[(int)kind],"开始游戏",new Frame(3,2));
#if VERIFY
            ShowInTaskbar=false; ShowActivated=false; Opacity=0;
#endif
        }
        internal bool Press107(Key key,bool repeat){
            if(key==Key.Escape){Close();return true;}
            bool enter=key==Key.Enter || key==Key.Space;
            if(enter && (Find<Button>("Choose").IsKeyboardFocused || Find<Button>("Exit").IsKeyboardFocused ||
                         Find<Button>("Tempo").IsKeyboardFocused || Find<Button>("Pause").IsKeyboardFocused))return false;
            bool card=shade.Visibility==Visibility.Visible;
            if(key==Key.P || key==Key.Enter || (key==Key.Space && card)){
                if(!repeat){if(card){if(key!=Key.P || Round.Paused)Play();}else Pause();}
                return true;
            }
            if(card)return false;
            bool arrow=key==Key.Left || key==Key.Right;
            if(arrow && (kind==GameKind.Snow || kind==GameKind.Ball || kind==GameKind.Fly)){
                if(key==Key.Left)left=true;else right=true;
                Round.KeyboardAim=true;return true;
            }
            if(key==Key.Space && (kind==GameKind.Snow || kind==GameKind.Hide)){
                if(!repeat)Pause();
                return true;
            }
            if(key==Key.Space || arrow || key==Key.Up || key==Key.Down || key==Key.H ||
                (key>=Key.D1 && key<=Key.D3) || (key>=Key.NumPad1 && key<=Key.NumPad3)){
                if(!repeat || (arrow || key==Key.Up || key==Key.Down) && (kind==GameKind.Pairs || kind==GameKind.Lights)){
                    Round.Key(key);Refresh();
                }
                return true;
            }
            return false;
        }
        internal void Release107(Key key){
            if(key==Key.Left)left=false;
            if(key==Key.Right)right=false;
            if(kind==GameKind.Snow && Round.KeyboardAim && !left && !right)Round.Stop107();
        }
        internal void Tick107(double dt){
            if(!Round.Started || Round.Paused || Round.Won)return;
            dt*=slow?.72:1;
            if(left!=right){
                int sign=right?1:-1;
                if(kind==GameKind.Snow)Round.MoveTo(Round.X+sign*48);
                else Round.MoveTo(Round.Aim+sign*dt*362);
            }
            Round.Step(dt);Refresh();
        }
        void Reset()
        {
            previous=-1;
            Field.Game=new GardenRun(kind,Environment.TickCount);
            Find<TextBlock>("Weather").Text=(int)kind>=4?
                new[]{"记忆配对","光路解谜","跳跃摘星","看漂提竿"}[(int)kind-4]:buddy.Book.Aurora?"极光小屋":Companion.Seasons[buddy.Season]+"庭院";
            Refresh();
        }
        void UpdateMascot()
        {
            Find<Image>("Mascot").Source=art.DawnLook(cardPose,buddy,false);
        }
        void Card(string title,string subtitle,string button,Frame pose)
        {
            clock.Stop();timer.Stop(); left=right=false;
            cardPose=pose;UpdateMascot();
            Find<TextBlock>("Headline").Text=title;
            Find<TextBlock>("Subtitle").Text=subtitle;
            Find<Button>("Go").Content=button;
            Find<Button>("Choose").Visibility=Visibility.Visible;
            Find<Button>("Choose").ToolTip=Round.Paused?"结束本局并回到庭院":"回到庭院选择游戏";
            var stats=Find<TextBlock>("Summary");
            stats.Text=Round.Started?("进度 "+Round.Score+" / "+Round.Goal+"   ·   "+
                ((int)Round.Time/60).ToString("00")+":"+((int)Round.Time%60).ToString("00")+
                (kind==GameKind.Lights?"   ·   星灯小径":"   ·   最佳连击 "+Round.BestChain)):
                kind==GameKind.Ball?"左右键瞄准，空格抛球":kind==GameKind.Fly?"左右键移动瞄准线，空格起跳":"按 P 暂停，失误不扣分";
            Find<Button>("Pause").Visibility=Visibility.Hidden;
            shade.Visibility=Visibility.Visible;toast.Visibility=Visibility.Collapsed;
        }
        internal void Play()
        {
            if(Round.Won) Reset();
            Round.Start();Field.Focusable=true;Field.Focus();
            shade.Visibility=Visibility.Collapsed;
            Find<Button>("Pause").Visibility=Visibility.Visible;
            Refresh(); clock.Restart(); timer.Start();
        }
        internal void Pause()
        {
            if(!Round.Started || Round.Paused || Round.Won) return;
            if(kind==GameKind.Snow && Round.KeyboardAim)Round.Stop107();
            Round.Paused=true;
            Card("在这儿等你呀","这一局的进度还在，准备好再继续。","继续游戏",new Frame(16,5));
        }
        internal void Refresh()
        {
            var g=Round;
            if(g.Score!=previous) {previous=g.Score; Progress107(g);}
            Field.InvalidateVisual();
            if(g.Won)
            {
                if(g.Credited) return;
                buddy.LocalTime(DateTime.Now,now());
                int before=buddy.Book.Unlocked;
                int gain=g.Credit(buddy,now());
                bool unlock=buddy.Book.Unlocked>before;
                string line="亲密度 +"+gain+"   ·   ";
                line+=unlock ? "解锁了「"+Diary.UnlockNames[before]+"」" : "今天已完成 "+buddy.Book.Page.Wins+" 局";
                if(buddy.SaveProblem) line="暂时没能保存，请检查存档文件夹。";
                Card(unlock ? "有新奖励啦！" : "我们做到了！",line,"再玩一局",new Frame(18,4));
                return;
            }
            string message=g.Message;
            if(g.Extra==null && g.Chain>=2 && g.HitAge<.68 && message.Length>0)message+="   "+g.Chain+" 连击";
            if(feedback.Text!=message)
            {
                feedback.Text=message;toast.Visibility=message.Length>0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}
