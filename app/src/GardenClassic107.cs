using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed partial class LawnView
    {
        static readonly Brush navy107=PlayArt.Ink("#DA183B57"),mint107=PlayArt.Ink("#FF68F9C1"),
            green107=PlayArt.Ink("#FF0C705F"),sun107=PlayArt.Ink("#FFFFCD68"),
            shadow107=PlayArt.Ink("#660F2558"),pink107=PlayArt.Ink("#FFFECCF1"),
            glow107=Glint107(255,211,105),aqua107=Glint107(97,231,255),plum107=Glint107(238,142,255);
        static readonly Pen border107=new Pen(navy107,4.5),goal107=new Pen(mint107,3),thin107=new Pen(Brushes.White,1.4),
            edge107=new Pen(navy107,1.8);
        static readonly Typeface face107=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
        static Brush Glint107(byte r,byte g,byte b){
            var result=new RadialGradientBrush(Color.FromArgb(205,r,g,b),Color.FromArgb(0,r,g,b));result.Freeze();return result;
        }
        static void Dot107(DrawingContext d,Brush b,double x,double y,double r){d.DrawEllipse(b,null,new Point(x,y),r,r);}
        static void Foot107(DrawingContext d,Brush b,double x,double y,double scale){
            d.PushTransform(new TranslateTransform(x,y));
            d.PushTransform(new ScaleTransform(scale,scale));
            d.DrawEllipse(b,null,new Point(0,3),6.7,4.6);
            Dot107(d,b,-7,-2,2.5);Dot107(d,b,-2.7,-6,2.5);
            Dot107(d,b,2.7,-6,2.5);Dot107(d,b,7,-2,2.5);d.Pop();d.Pop();
        }
        static void Bush107(DrawingContext d,GardenRun g,int i,double x,bool calm){
            bool focus=i==g.Hovered && !g.Shown;
            double cy=338-(focus?3:0);
            d.DrawEllipse(focus?green107:navy107,thin107,new Point(x,cy),15,15);
            var caption=new FormattedText((i+1).ToString(),System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,face107,15,Brushes.White,1.0);
            d.DrawText(caption,new Point(x-caption.Width*.5,cy-caption.Height*.5));
            if(i!=g.Hole || g.Shown || calm)return;
            double rise=g.EarHeight/59;
            if(rise>.52){
                d.PushOpacity(Town95.Smooth((rise-.52)/.48));
                for(int j=0;j<3;j++){
                    double px=x+(j==1?-59:44+j*8),py=195-25*rise+8*j+3*Math.Sin(j+g.Time*7);
                    Dot107(d,glow107,px,py,12);Dot107(d,Brushes.White,px,py,2.4);
                }
                d.Pop();
            }
        }
        static void Aim107(DrawingContext d,GardenRun g,bool calm){
            if(g.Busy)return;
            if(g.Shooting){
                if(calm)return;
                double f=g.FlightTime/GardenRun.Flight;
                for(int i=1;i<13;i++){
                    double q=f-i*.022;if(q<=0)break;
                    Point p=GardenRun.Arc(g.landing,q);
                    double r=1-i/13.0;
                    Dot107(d,glow107,p.X,p.Y,r*21);Dot107(d,sun107,p.X,p.Y,r*5);
                }
                return;
            }
            bool match=g.Aligned;
            for(int i=1;i<=19;i++){
                double q=(i+(calm?0:(g.Time*2.4)%1))/20;
                var p=GardenRun.Arc(g.Aim,q);
                Dot107(d,shadow107,p.X,p.Y+1,3.7);Dot107(d,match?mint107:Brushes.White,p.X,p.Y,2.75);
            }
            d.DrawEllipse(match?green107:halo,match?goal107:rim,new Point(g.Aim,217),13,13);
            // Keep the forecast visible even if the target is right behind the fox.
            double y=354;
            d.DrawRoundedRectangle(navy107,null,new Rect(52,y-5,568,10),5,5);
            double left=Math.Max(55,g.Forecast-78),right=Math.Min(617,g.Forecast+78);
            d.DrawRoundedRectangle(match?mint107:sun107,null,new Rect(left,y-3,right-left,6),3,3);
            d.DrawEllipse(match?green107:navy107,thin107,new Point(g.Forecast,y),15,15);
            Foot107(d,match?mint107:sun107,g.Forecast,y,.95);
            d.DrawLine(border107,new Point(g.Aim,331),new Point(g.Aim,340));
            d.DrawLine(match?goal107:rim,new Point(g.Aim,331),new Point(g.Aim,340));
            if(match) d.DrawEllipse(null,goal107,new Point(g.Forecast,y),18,18);
        }
        static void Snow107(DrawingContext d,GardenRun g,bool calm){
            double x=g.TargetX,y=g.TargetY;
            bool ready=Math.Abs(g.X-x)<=53;
            double h=6+(calm?0:1.3*Math.Sin(g.Time*4));
            d.DrawEllipse(aqua107,null,new Point(x,315),76,23);
            d.DrawEllipse(shadow107,ready?goal107:rim,new Point(x,315),46,h);
            if(y<200){
                double dest=g.SnowMark;
                d.DrawEllipse(navy107,thin107,new Point(dest,345),13,13);
                Foot107(d,Brushes.White,dest,345,.8);
            }
            if(!calm)for(int j=0;j<9;j++){
                double q=(g.Time*1.6+.287*j)%1;
                double px=x+(12+18*q)*Math.Sin(4.44*j+q*3),py=y-16-54*q;
                Dot107(d,aqua107,px,py,10*(1-q));Dot107(d,Brushes.White,px,py,2*(1-q));
            }
            Dot107(d,aqua107,x,y,53);
        }
        void Fly107(DrawingContext d,GardenRun g,bool calm){
            double x=g.TargetX,y=g.TargetY;
            if(!g.ButterflyPresent){
                double f=(g.FlightTime-.48)/.48;
                if(!calm && f<1)for(int i=0;i<11;i++){
                    double a=2*Math.PI*i/11,r=21+52*f;
                    Dot107(d,i%2==0?pink107:sun107,x+r*Math.Cos(a),y+r*Math.Sin(a),3.9*(1-f));
                }
                return;
            }
            if(!calm)for(int i=1;i<14;i++){
                Point p=g.RecentFly(.035*i);
                double r=1-i/14.0,py=p.Y+7*Math.Sin(g.Time*8+i*1.25);
                Dot107(d,plum107,p.X,py,12*r);Dot107(d,Brushes.White,p.X,py,2.9*r);
            }
            bool found=g.KeyboardAim?Math.Abs(g.Aim-x)<=47:
                g.FlyX>=0 && (g.FlyX-x)*(g.FlyX-x)+(g.FlyY-y)*(g.FlyY-y)<=47*47;
            Dot107(d,plum107,x,y,51);
            if(g.KeyboardAim && !g.Reaching){
                for(int i=0;i<22;i++)Dot107(d,found?mint107:Brushes.White,g.Aim,54+7.7*i,1.9);
            }
            d.DrawEllipse(halo,found&&!g.Reaching?goal107:thin107,new Point(x,y),found?40:35,found?40:35);
            Draw(d,art.Toys[1],x,y,59+(calm?0:11*Math.Cos(g.Time*15)),49,g.Rotation);
        }
    }
}
