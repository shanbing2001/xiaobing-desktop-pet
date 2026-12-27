using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace Xiaobing
{
    // A transient accent on a separate, mouse-transparent layer.
    internal sealed class TouchGlow:FrameworkElement
    {
        long start=-2000;
        Point origin;
        double life=1;
        static readonly Geometry heart=Geometry.Parse("M0 4 C -14 -5 -3 -10 0 -5 C 4 -10 13 -5 0 4 Z");
        static readonly Pen rim=new Pen(Brushes.White,1.45);
        static readonly Pen halo=new Pen(new SolidColorBrush(Color.FromArgb(210,113,218,255)),2.8);
        static readonly Brush rose=new SolidColorBrush(Color.FromRgb(255,126,156));
        internal void Begin(Point p,long t){origin=p;start=t;Advance(t);}
        internal bool VisibleAt(long t){return t-start<625;}
        internal void Advance(long t)
        {
            var k=Math.Min(1,Math.Max(0,t-start)/620.0);
            if(life!=k){life=k;InvalidateVisual();}
        }
        protected override void OnRender(DrawingContext dc)
        {
            if(life>=1)return;
            double a=1-life,h=1-a*a, r=3+h*18;
            dc.PushOpacity(Math.Min(1,a*1.6));
            dc.DrawEllipse(null,halo,origin,r,r);
            dc.DrawEllipse(null,rim,origin,r,r);
            dc.PushTransform(new TranslateTransform(origin.X+11*h,origin.Y-4-h*32));
            dc.PushTransform(new ScaleTransform(.62+.5*h,.62+.5*h));
            dc.DrawGeometry(rose,rim,heart);
            dc.Pop();dc.Pop();dc.Pop();
        }
    }
    internal sealed partial class PetView
    {
        readonly TouchGlow trace=new TouchGlow{IsHitTestVisible=false,ClipToBounds=true};
        readonly RotateTransform lean=new RotateTransform();
        readonly TranslateTransform drift=new TranslateTransform();
        long prepared;
        internal bool InTransition{get{return trace.VisibleAt(prepared);}}
        internal void Pulse(double x,double y,long t)
        {
            trace.Begin(new Point((Width-Fox.Width)/2+x*Fox.Width/Sprites.W,TopSpace+y*Fox.Height/Sprites.H),t);
        }
        void AddLayers(TransformGroup group)
        {
            group.Children.Add(lean);group.Children.Add(drift);group.Children.Add(response);group.Children.Add(hop);
            group.Children.Add(touchLean);group.Children.Add(touchShift);
        }
        internal void Prepare(Frame shown,bool smooth,int target,long t)
        {
            double elapsed=Math.Max(0,Math.Min(120,t-prepared));prepared=t;
            trace.Advance(t);
            bool look=shown.Row==9 || shown.Row==10 || shown.Row==25;
            double k=smooth ? 1-Math.Exp(-elapsed/125.0) : 1;
            double angle=target*Math.PI/8;
            double dir=look && target>=0 && smooth?Math.Sin(angle):0;
            double pitch=look && target>=0 && smooth?Math.Cos(angle):0;
            Secondary(shown,dir,t,smooth);
            lean.Angle=Ease(lean.Angle,dir*1.7+trailing*1.4,k);
            drift.X=Ease(drift.X,Scale*trailing*3.1,k);
            drift.Y=Ease(drift.Y,-Scale*pitch*1.35,k);
        }
        static double Ease(double a,double b,double k){return Math.Abs(b-a)<.012?b:a+(b-a)*k;}
        void Exchange(ImageSource frame)
        {
            // Swap the single composited frame. Retracing transparent edges over
            // an earlier drawing produces a second collar and a ghost silhouette.
            Fox.Source=frame;
        }
    }
    internal sealed partial class Desktop
    {
        bool sync;
#if VERIFY
        internal bool LiveSync{get{return sync;}}
#endif
        long lastRender;
        readonly FrameClock frameClock = new FrameClock();
        internal static double LimitPeriod102(int mode,double screen)
        {
            double cap=mode==3?1000.0/120:mode==2?1000.0/60:1000.0/55;
            if(screen<4 || screen>45)return cap;
            // At 90/144 Hz prefer exact vsync divisors where possible.
            double near=Math.Round(cap/screen);
            if(near>=1 && near*screen>=cap*.975 && near*screen<=cap*1.15)return near*screen;
            return Math.Max(cap,screen);
        }
        void FrameSync(bool on)
        {
            if(sync==on)return;
            sync=on;
            if(on){frameClock.Reset();CompositionTarget.Rendering+=Synced;}
            else CompositionTarget.Rendering-=Synced;
        }
        void Synced(object sender,EventArgs args)
        {
            if(Away || !IsVisible || retired || closing){FrameSync(false);return;}
            long t=Now;
            int mode=buddy.Book.Link.Quality;
            // Quantized millisecond intervals otherwise undershoot at 90/144 Hz.
            var frame=args as RenderingEventArgs;
            double stamp=frame!=null?frame.RenderingTime.TotalMilliseconds:t;
            if(!frameClock.Ready(stamp,mode) || t==lastRender)return;
            Step();
        }
        internal static int RenderDelay(int mode,bool motion,bool sleep,bool active,bool panel)
        {
            if(motion || active && !panel)return mode==0?42:mode==3?8:mode==2?16:24;
            if(panel)return 110;
            return mode==0?(sleep?190:125):mode>=2?(sleep?145:55):(sleep?130:78);
        }
    }
}
