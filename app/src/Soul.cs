using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace Xiaobing
{
    public sealed class SoulState
    {
        public bool AutoWork=true, SafeMouse=true, Home=true, Motion=true, Rest=true;
        public int Suit, Sleep, Party, Toys, Games;
        public long Deadline;
        // Missing in old saves. A historical in-flight timer was always 25 minutes.
        public int FocusMinutes=FocusClock106.Default, ActiveFocusMinutes;
        public long PausedFocusMs;

        public int[] ToyCount=new int[5];
        internal void Check()
        {
            if(Suit<0 || Suit>7)Suit=0;
            if(Sleep<0 || Sleep>4)Sleep=0;
            if(Deadline<0 || Deadline>DateTime.MaxValue.Ticks)Deadline=0;
            FocusClock106.Normalize(this);
            if(ToyCount==null || ToyCount.Length!=5)ToyCount=new int[5];
        }
    }
    public sealed partial class Diary
    {
        SoulState seven;
        public SoulState Seven {get{return seven??(seven=new SoulState());}set{seven=value;}}
    }
    internal sealed partial class Companion
    {
        internal static readonly string[] Suits={"春樱披肩","水手小帽","秋日格纹","初雪毛帽","新春锦衣","圣诞精灵"};
        internal static readonly string[] SleepNames={"轮换","抱尾巴","侧卧","抱月亮","盖小被"};
        internal static readonly string[] PlayNames={"毛线球","蝴蝶","逗狐棒","弹力球","星星"};
        int temporaryWork,nap,breaks;
        long lastToy=-1;
        internal int DeskNow {get{return Book.WorkMode==0?temporaryWork:Book.WorkMode;}}
        internal void AutoDesk(int mode,long t)
        {
            if(mode==temporaryWork)return;
            temporaryWork=mode;
            if(Book.WorkMode!=0)return;
            if(mode!=0)
            {
                studyBreak=t+2700000;
                if(Asleep && lightSleep)Begin(Move.Idle,t);
            }
            else Contact(t);
        }
        internal static int ForProgram(string app,bool enabled,int rule)
        {
            if(rule==5 || rule==6)return rule-4;
            if(!enabled || rule!=0 || string.IsNullOrWhiteSpace(app))return 0;
            switch(CareOptions.Clean(app).ToLowerInvariant())
            {
                case "code": case "code - insiders": case "cursor":case "pycharm64": case "idea64":
                case "devenv":case "webstorm64":case "clion64":case "rider64":case "rstudio":
                case "androidstudio":case "studio64":case "matlab":return 1;
                case "zotero":case "acrobat":case "acrord32":case "foxitpdfreader":case "sumatrapdf":
                case "okular":case "mendeley reference manager":case "pdfxedit":case "endnote":return 2;
            }
            return 0;
        }
        internal int Worn
        {
            get
            {
                int k=Book.Seven.Suit;
                if(k!=7)return k-1;
                int md=localNow.Month*100+localNow.Day;
                return md>=1223 && md<=1226?5:md>=101&&md<=103?4:Season;
            }
        }
        internal void ToyPlayed(int index)
        {
            if(index<0 || index>=5 || (lastToy>=0 && lastLifeTick>=lastToy && lastLifeTick-lastToy<3000))return;
            lastToy=lastLifeTick;
            var s=Book.Seven;s.Toys|=1<<index;
            s.ToyCount[index]=Math.Min(99999,s.ToyCount[index]+1);
            BondEvent("play");Remember(1,"一起玩了"+PlayNames[index]);Save();
        }
        internal bool AtHome(long t)
        {
            return Book.Seven.Home && LifeEnabled && InBed && lightSleep && t-since>=20000 && !Working;
        }
        internal void PickNap()
        {
            int choice=Book.Seven.Sleep;
            nap=choice==0?1+(Book.Page.Naps%4):choice;
        }
        Frame SleepPose(long dt)
        {
            int choice=Book.Seven.Sleep==0 ? nap : Book.Seven.Sleep;
            if(choice==1)return Animation.At(Move.HugTail,dt+(lightSleep?2650:0));
            Move m=choice==2?Move.Doze:choice==3?Move.Plush:Move.Quilt;
            if(!lightSleep && dt<Animation.Get(m).Duration)return Animation.At(m,dt);
            int row=Animation.Get(m).Row;
            return new Frame(row,dt%6200<2100?4:5);
        }
        internal void PreviewNap(int style,long t)
        {
            Book.Seven.Sleep=Math.Max(0,Math.Min(4,style));
            Book.PJs=false;Play(Move.Sleep,t);
        }
        bool Celebrate(long t)
        {
            int mark=Book.Days>=365?365:Book.Days>=100?100:0;
            if(mark<=Book.Seven.Party || Book.MutedInvites || Working)return false;
            Book.Seven.Party=mark;
            Begin(Move.Cheer,t);Next(Move.Fireworks,t);
            Moment("我们一起走过了 "+mark+" 天");Save();
            Say(mark==365?"一周年啦，抱抱你！":"一百天啦，谢谢有你",t,5300,false);
            return true;
        }
        internal void SetSuit(int index)
        {
            if(index<0 || index>7)return;
            D8.Theme=D8.Style=0;Book.Seven.Suit=index;Save();
        }
        internal void DizzyAfterLanding(long t){Next(Move.Dizzy,t);}
        internal bool Swaying;
    }

    internal sealed partial class PetView
    {
        readonly TranslateTransform breath=new TranslateTransform();
        readonly Image den=new Image{IsHitTestVisible=false,VerticalAlignment=VerticalAlignment.Bottom,
            HorizontalAlignment=HorizontalAlignment.Center,Visibility=Visibility.Collapsed};
        Border sign;
        internal void ShowSign(bool visible)
        {
            if(!visible){if(sign!=null)sign.Visibility=Visibility.Collapsed;return;}
            if(sign==null)
            {
                sign=new Border{CornerRadius=new CornerRadius(7),Padding=new Thickness(7,3,7,4),IsHitTestVisible=false,
                    HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Bottom,
                    Background=new SolidColorBrush(Color.FromRgb(255,232,170)),BorderThickness=new Thickness(2),BorderBrush=Brushes.White,
                    Child=new TextBlock{Text="时间到啦",FontWeight=FontWeights.Bold,FontSize=12,Foreground=new SolidColorBrush(Color.FromRgb(120,64,40))}};
                Children.Add(sign);
            }
            sign.Margin=new Thickness(0,0,0,Fox.Height*.14);sign.Visibility=Visibility.Visible;
        }
        internal bool AnimateIdle=true;
        void Breathe(Move m,long t,long age)
        {
            bool asleep=m==Move.Sleep || m==Move.HugTail;
            double n=!AnimateIdle || (!asleep && m!=Move.Idle)?0:-Scale*(asleep?1.3:1.02)*(1-Math.Cos(2*Math.PI*t/(asleep?6200.0:3950.0)));
            n=Math.Round(n*4)/4.0;
            if(breath.Y!=n)breath.Y=n;
        }
        internal void HomeScene(bool active,Sprites art)
        {
            if(!active){if(den.Visibility!=Visibility.Collapsed)den.Visibility=Visibility.Collapsed;return;}
            if(den.Source==null)
            {
                var group=new DrawingGroup();
                using(var c=group.Open())
                {
                    var arch=Geometry.Parse("M5,190 L5,100 A91,91 0 0 1 187,100 L187,190 Q188,203 171,203 L20,203 Q5,203 5,190 Z");
                    c.PushClip(arch);
                    c.DrawImage(art.Interior.Room,new Rect(-60,0,320,205));
                    c.DrawRectangle(new SolidColorBrush(Color.FromArgb(100,8,32,72)),null,new Rect(0,0,192,208));
                    c.Pop();
                    c.DrawGeometry(null,new Pen(new SolidColorBrush(Color.FromRgb(251,219,167)),5),arch);
                    c.DrawEllipse(Brushes.LightGoldenrodYellow,null,new Point(96,26),6,6);
                }
                group.Freeze();var picture=new DrawingImage(group);picture.Freeze();den.Source=picture;Children.Insert(0,den);
            }
            den.Width=Fox.Width;den.Height=Fox.Height;den.Visibility=Visibility.Visible;den.Opacity=Fox.Opacity;
        }
    }

    internal sealed partial class Desktop
    {
        [DllImport("wtsapi32.dll")] static extern bool WTSRegisterSessionNotification(IntPtr hwnd,int flags);
        [DllImport("wtsapi32.dll")] static extern bool WTSUnRegisterSessionNotification(IntPtr hwnd);
        bool sessionRegistered=false,screenLocked;
        int candidate,desk;
        long proposed,lastPointerAt,calmAt,trimAt;
        System.Drawing.Point priorPointer;
        double travel;
        internal void SessionRest(bool hide)
        {
            if(closing || retired)return;
            screenLocked=hide;
            if(hide)
            {
                if(bodyDown || buddy.Stroking)LetGo();
                SetAway(true);timer.Stop();travel=0;
            }
            else
            {
                PollView(Now,DateTime.UtcNow);timer.Start();
            }
        }
        internal void MatchWork(string item,long t)
        {
            if(item==null)return;
            int mode=Companion.ForProgram(item,buddy.Book.Seven.AutoWork,gate.Mode);
            if(candidate!=mode){candidate=mode;proposed=t;}
            if(t<proposed+1450 || desk==candidate)return;
            desk=candidate;buddy.AutoDesk(mode,t);
            if(mode!=0 && !bodyDown && !buddy.Stroking)ReturnToRest();
        }
        void WatchPointer(System.Drawing.Point p,long t)
        {
            if(!buddy.Book.Seven.SafeMouse || bodyDown || buddy.Stroking || buddy.Busy || t-lastPointerAt>420)travel=0;
            else
            {
                travel*=Math.Exp(-Math.Max(0,t-lastPointerAt)/860.0);
                travel+=Math.Min(160,(Math.Abs(priorPointer.X-p.X)+Math.Abs(priorPointer.Y-p.Y))/dpiX);
                if(travel>1260)calmAt=t+3900;
            }
            lastPointerAt=t;priorPointer=p;
        }
        internal bool LowKey(long t){return buddy.Book.Seven.SafeMouse && t<calmAt;}
        void RefreshScale()
        {
            var source=PresentationSource.FromVisual(this);
            if(source==null || closing || retired)return;
            var m=source.CompositionTarget.TransformToDevice;
            if(m.M11>0 && m.M22>0){dpiX=m.M11;dpiY=m.M22;}
            CommitScale();if(!dragging && !bodyDown)DisplaysChanged();
        }
    }
}
