using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal static partial class BloomShow
    {
        const double Turn=2*Math.PI;
        static double Wave(double t){return Math.Sin(t*Turn);}
        static double Frac(double t){return t-Math.Floor(t);}
        static double Arc(double t){return 4*t*(1-t);}
        static double Ease(double a,double b,double t){
            double k=Math.Max(0,Math.Min(1,(t-a)/(b-a)));return k*k*(3-2*k);
        }
        static Color Tint(int rgb){return Color.FromRgb((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb);}
        static Brush Ink(int rgb){var b=new SolidColorBrush(Tint(rgb));b.Freeze();return b;}
        static Brush Fade(int c1,int c2,double angle=90){var b=new LinearGradientBrush(Tint(c1),Tint(c2),angle);b.Freeze();return b;}
        static Brush Shine(int rgb){
            Color start=Tint(rgb),end=start;end.A=0;
            var b=new RadialGradientBrush(start,end);b.Freeze();return b;
        }
        static Pen Stroke(Brush b,double w){
            var p=new Pen(b,w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
            p.Freeze();return p;
        }
        static Geometry Path(string data){var g=Geometry.Parse(data);g.Freeze();return g;}
        static readonly Brush white=Brushes.White,cream=Ink(0xfff9de),gold=Ink(0xffc34e),red=Ink(0xf06479),
            pink=Ink(0xff9ab2),teal=Ink(0x36c7be),mint=Ink(0x96fbdc),blue=Ink(0x4f9ceb),violet=Ink(0xaa83f9),
            midnight=Ink(0x334477),amber=Ink(0xb15c3b),dusk=Ink(0x705684),
            honey=Fade(0xfff594,0xff9b34),peach=Fade(0xffbeb8,0xf54e78),pool=Fade(0x81fcf2,0x21acd2),
            iris=Fade(0xe1c6ff,0x8560ee),silver=Fade(0xffffff,0xbddcf4),
            warmHalo=Shine(0xffeb70);
        static readonly Brush[] skies={Fade(0xffccb9,0xfff4de),Fade(0xffdf8a,0xfff5da),
            Fade(0xb8bbfb,0xf3edff),Fade(0x26607e,0x99decf)};
        static readonly Brush[] specks={red,gold,teal,white,violet,pink};
        static readonly Pen edge=Stroke(amber,1.8),thread=Stroke(white,1.8),dark=Stroke(midnight,2),hair=Stroke(white,1.1),
            line=Stroke(dusk,1.6),stitch=Stroke(cream,1.5),glint=Stroke(white,2.7),
            rose=Stroke(red,1.5),sky=Stroke(blue,1.5),brass=Stroke(gold,3.5);
        static readonly Geometry star=Path("M0,-10 L3,-3 10,-3 5,2 6,9 0,5 -6,9 -5,2 -10,-3 -3,-3 Z"),
            glimmer=Path("M0,-11 Q1,-1 8,0 Q1,1 0,11 Q-1,1 -8,0 Q-1,-1 0,-11 Z"),
            heart=Path("M0,10 C-22,-4 -6,-14 0,-6 C6,-14 22,-4 0,10 Z"),
            hill=Path("M0,137 Q34,116 81,131 T161,132 Q187,125 204,127 L204,159 0,159 Z");
        static void At(DrawingContext d,double x,double y,double degrees=0,double scale=1){
            double a=degrees*Math.PI/180,cs=Math.Cos(a)*scale,sn=Math.Sin(a)*scale;
            d.PushTransform(new MatrixTransform(cs,sn,-sn,cs,x,y));
        }
        static void Oval(DrawingContext d,Brush b,double x,double y,double rx,double ry,Pen p=null){
            d.DrawEllipse(b,p,new Point(x,y),rx,ry);
        }
        static void Dot(DrawingContext d,Brush b,double x,double y,double r,Pen p=null){Oval(d,b,x,y,r,r,p);}
        static void Box(DrawingContext d,Brush b,double x,double y,double w,double h,double r,Pen p=null){
            d.DrawRoundedRectangle(b,p,new Rect(x,y,w,h),r,r);
        }
        static void Segment(DrawingContext d,Pen p,double x,double y,double a,double b){d.DrawLine(p,new Point(x,y),new Point(a,b));}
        static void Emblem(DrawingContext d,Geometry g,Brush b,double x,double y,double s,double angle=0,Pen p=null){
            At(d,x,y,angle,s);d.DrawGeometry(b,p,g);d.Pop();
        }
        static void Spark(DrawingContext d,Brush b,double x,double y,double s){Emblem(d,glimmer,b,x,y,s);}
        static void Stage(DrawingContext d,int id,double u,Move move,int stamp){
            int group=id/3;
            d.DrawRectangle(skies[group],null,stage);
            d.PushOpacity(.28);
            Dot(d,white,104,94,75);d.DrawGeometry(white,null,hill);
            d.Pop();
            for(int i=0;i<18;i++){
                double x=10+(i*79+id*17)%184,y=13+(i*i*11+i*43+id*9)%116;
                double beat=Wave(i*.23+u*2);
                d.PushOpacity(.52+.35*beat);
                if(i%3==0)Spark(d,white,x,y,.5+.16*beat);
                else Dot(d,white,x,y,1+i%3);
                d.Pop();
            }
            for(int side=0;side<2;side++){
                At(d,side==0?22:182,side==0?54:94);
                for(int j=0;j<3;j++){
                    double y=(j-1)*35+Wave(u*2+side*.5+j*.21)*4,x=5*Wave(j*.4+u);
                    d.PushOpacity(.38+.15*Wave(u*2+j*.35));
                    if(group==0)Emblem(d,heart,j==1?white:pink,x,y,j==1?.72:.48,20*Wave(u+j*.3));
                    else if(group==1)Emblem(d,star,j==1?white:gold,x,y,j==1?.82:.56,360*u);
                    else if(group==2)Dot(d,null,x,y,j==1?8:5,thread);
                    else Spark(d,j==1?cream:white,x,y,j==1?.89:.48);
                    d.Pop();
                }
                d.Pop();
            }
            double flight=move==Move.Jump?Math.Max(0,Wave(stamp*.5/Animation.Get(move).Duration)):0;
            d.PushOpacity(.16-.08*flight);Oval(d,midnight,102,143,42-13*flight,5.1);d.Pop();
        }
        // Stage ornaments are preview-only. The following layers use the pet's
        // own coordinate system on both surfaces, so props follow the same cues.
        static void Draw(DrawingContext d,int id,int age,ImageSource fox,bool preview){
            var score=For(id);
            double u=age/(double)score.length;
            int part=score.Beat(age);
            double beat=(age-score.starts[part])/(double)Animation.Get(score.steps[part]).Duration;
            double progress=(part+beat)/score.steps.Length;
            if(id==1)Wrap(d,u,false);
            if(id==4)Fireworks(d,progress);
            if(id==5)Rainbow(d,progress,false);
            if(id==11)Stars(d,u);
            d.DrawImage(fox,foxBox);
            if(!preview)d.PushOpacity(1-Ease(.94,1,u));
            switch(id){
                case 0:Lantern(d,progress);break;
                case 1:Wrap(d,u,true);break;
                case 2:Letter(d,progress);break;
                case 3:Candy(d,progress);break;
                case 4:Applause(d,progress);break;
                case 5:Rainbow(d,progress,true);break;
                case 6:Ball(d,progress);break;
                case 7:Spinner(d,progress);break;
                case 8:Rings(d,u);break;
                case 9:Fireflies(d,u);break;
                case 10:Flask(d,progress);break;
                case 11:Telescope(d,u);break;
            }
            if(!preview)d.Pop();
        }
    }
}
