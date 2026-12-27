using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal static partial class TownProps
    {
        // Glass openings only. Keep particles off the room, the fox and
        // holiday lights, including when the panorama is rendered to a card.
        static readonly Rect[] panes111={
            new Rect(190,42,145,77),new Rect(187,40,172,85),new Rect(196,54,151,65),
            Rect.Empty,Rect.Empty,Rect.Empty,new Rect(124,27,81,81),new Rect(229,76,80,64),
            Rect.Empty,Rect.Empty,new Rect(227,69,112,80)};
        static readonly Brush sunlight111=Shadow(0xffdeb0),moonlight111=Shadow(0xa3cfff),
            rainlight111=Shadow(0x82cddd),haze111=Shadow(0xc7ced9),lightning111=Shadow(0xaff8ff);
        static readonly Pen drizzle111=Stroke(Paint(0xd2f7ff),1.2),wet111=Stroke(Paint(0xc3eaff),1.05);
        internal static void Air111(DrawingContext d,int zone,int skyKind,bool night,bool quiet,double clock)
        {
            // Firelight and the sky in the dream always retain their own light.
            double t=quiet?0:clock;
            bool dark=night || zone==5 || zone==7 || zone==11;
            bool rain=skyKind==2,snowfall=skyKind==3;
            Brush glow=zone==5?sunlight111:dark?moonlight111:skyKind==4?haze111:
                rain?rainlight111:snowfall?lightning111:sunlight111;
            double cx=zone==5?393:zone==7?76:zone==11?381:269;
            double drift=zone==5?5:zone==10?55:18;
            double pulse=zone==5?.09*Math.Sin(t*6.3)+.04*Math.Cos(t*8.2):.055*Math.Sin(t*.84+zone);
            d.PushOpacity((zone==5?.5:.34)+pulse);
            d.DrawEllipse(glow,null,new Point(cx+drift*Math.Sin(t*(zone==10?1.6:.48)),zone==5?238:260),
                zone==5?116:240,zone==5?65:46);
            d.Pop();
            if(!rain && !snowfall || zone==5 || zone==11)return;
            Rect pane=zone<panes111.Length?panes111[zone]:Rect.Empty;
            if(!pane.IsEmpty){
                Drops111(d,pane,rain,t);
                if(zone==10){
                    pane.Offset(-177,0);pane.Height=58;Drops111(d,pane,rain,t);
                    pane.Offset(354,0);Drops111(d,pane,rain,t);
                }
                return;
            }
            if(!rain || zone==4 || quiet)return;
            // Ripples on the ground at the edge of the stage. There is no
            // precipitation layer in front of the landscape or the actor.
            for(int i=0;i<5;i++){
                double a=Wrap106(t*.72+i*.376);
                d.PushOpacity(.55*4*a*(1-a));
                double x=zone==9?132+i*56:i%2==0?121+i*13:368+i*7;
                d.DrawEllipse(null,wet111,new Point(x,263+i*13),2+12*a,1+2*a);
                d.Pop();
            }
        }
        static void Drops111(DrawingContext d,Rect pane,bool rain,double t)
        {
            for(int k=0;k<12;k++){
                double f=Wrap106(k*.623+t*(rain?.6:.23)*(1+.13*(k%4)));
                double x=pane.X+8+(pane.Width-16)*Wrap106(.34+k*.382)
                    +(rain?-3*f:5*Math.Sin(8*f+k));
                double y=pane.Y+f*(pane.Height-6);
                d.PushOpacity(.79*Math.Sin(f*Math.PI));
                if(rain){
                    Line(d,drizzle111,x+1,y,x,y+4);
                    Dot(d,snow,x,y+4,.92);
                }else Dot(d,snow,x,y,1.1+.36*(k%3));
                d.Pop();
            }
        }
    }
}
