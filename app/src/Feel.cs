using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed class Spark : FrameworkElement
    {
        static readonly Brush[] inks={Brushes.Gold,Brushes.Coral,Brushes.DeepSkyBlue,Brushes.Aquamarine,Brushes.HotPink,Brushes.Plum};
        Move move;
        double seconds;
        internal void Animate(Move action,long age)
        {
            if(action!=Move.Cheer && action!=Move.Fireworks && action!=Move.Cake && action!=Move.StarForm && action!=Move.Camera)
                action=Move.Idle;
            if(action==Move.Idle && move==Move.Idle)return;
            move=action;seconds=Math.Max(0,age)/1000.0;InvalidateVisual();
        }
        protected override void OnRender(DrawingContext dc)
        {
            if(move==Move.Idle)return;
            double w=ActualWidth,h=ActualHeight;
            if(move==Move.Camera)
            {
                double f=Math.Abs(seconds-.96);
                if(f<.14) {dc.PushOpacity(.45*(1-f/.14));dc.DrawEllipse(Brushes.White,null,new Point(w*.51,h*.59),w*.12,h*.12);dc.Pop();}
                return;
            }
            for(int i=0;i<38;i++)
            {
                double a=2*Math.PI*(i*.618),u;
                Brush ink=inks[i%inks.Length];
                if(move==Move.Cheer || move==Move.Cake)
                {
                    u=seconds-.38-.013*(i%12);
                    if(u<0 || u>1.94)continue;
                    double x=w*(.5+Math.Sin(a)*u*.44+.038*Math.Sin(5*u+a));
                    double y=h*(.45+(.08*(i%5)-1.23)*u+1.04*u*u);
                    if(y>h || y<0 || x<1 || x>w-1)continue;
                    dc.PushTransform(new RotateTransform(250*u+i*137,x,y));
                    dc.DrawRoundedRectangle(ink,null,new Rect(x,y,2.8+1.6*Math.Cos(9*u+a),6),1,1);dc.Pop();
                }
                else if(move==Move.Fireworks)
                {
                    u=(seconds+.52*(i%3))%1.57;
                    double centerX=w*((i%3)==0?.18:(i%3)==1?.83:.49);
                    double centerY=h*((i%3)==2?.18:.39);
                    double dist=(1-Math.Exp(-3.5*u))*.19*Math.Min(w,h);
                    Point p=new Point(centerX+dist*Math.Cos(a),centerY+dist*Math.Sin(a)+24*u*u);
                    dc.PushOpacity(1-u/1.57);
                    dc.DrawLine(new Pen(ink,2.1),new Point(p.X-7*Math.Cos(a),p.Y-7*Math.Sin(a)),p);
                    dc.DrawEllipse(Brushes.White,null,p,1.25,1.25);dc.Pop();
                }
                else if(i<10)
                {
                    u=(seconds*.69+i*.13)%1;
                    Point p=new Point(w*(.5+.36*Math.Sin(a)),h*(.91-.78*u));
                    double c=Math.Sin(Math.PI*u)*3.6;
                    dc.DrawEllipse(Brushes.Gold,null,p,c/3,c);
                    dc.DrawEllipse(Brushes.White,null,p,c,c/3);
                }
            }
        }
    }
    internal sealed class Kinetics
    {
        double tilt,speed,impulse,impact=14;
        long tug,changed;
        int sign,reversals;
        double travelX,fall;
        internal bool Dizzy {get{return reversals>=3;}}
        internal void Shake(double dx,double dy,long now)
        {
            if(now-tug>550 || now-changed>1800)
            {reversals=sign=0;travelX=fall=0;changed=now;}
            if(Math.Sign(dx)!=0 && Math.Sign(dx)!=Math.Sign(travelX))travelX=0;
            travelX+=dx;fall=Desktop.Clamp(fall+dy,-500,500);tug=now;
            if(Math.Abs(travelX)<29)return;
            if(sign!=0 && Math.Sign(travelX)!=sign)reversals++;
            sign=Math.Sign(travelX);travelX=0;
        }
        internal void Drop(double top,double floor)
        {
            impact=Desktop.Clamp(8+.058*Math.Max(0,floor-top)+.05*Math.Abs(fall),8,34);
            reversals=sign=0;travelX=fall=0;
        }
        long last;
        internal double Angle {get{return tilt;}}
        internal void Pull(double dx){impulse=Desktop.Clamp(impulse-dx*.42,-16,16);}
        internal double Advance(long t,Move action,long age)
        {
            double dt=Math.Min(.055,Math.Max(.001,(t-last)/1000.0));last=t;
            if(action!=Move.Carry && action!=Move.Land) {tilt=speed=impulse=0;return 0;}
            speed+=dt*(148*(impulse-tilt)-16*speed);
            tilt=Desktop.Clamp(tilt+speed*dt,-15,15);
            impulse*=Math.Exp(-dt*10);
            if(action==Move.Land)
            {
                double s=Math.Min(1,Math.Max(0,age/340.0));
                double u=s<.72?s/.72:(s-.72)/.28;
                return -4*u*(1-u)*impact*(s<.72?1:.17);
            }
            return -Math.Abs(tilt)*.21;
        }
    }
}
