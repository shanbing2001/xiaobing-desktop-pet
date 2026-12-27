using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed partial class PointerArt102
    {
        Spot102 touched110;
        Point origin110;
        static readonly Brush brass110=PlayArt.Ink("#E59A3C"),ocean110=PlayArt.Ink("#247D74"),
            taffy110=PlayArt.Ink("#F88B72"),cream110=PlayArt.Ink("#FFF4CD");
        static readonly Geometry needle110=Geometry.Parse("M0,-8 L-3,1 L3,1Z"),
            ends110=Geometry.Parse("M-5,-1 L-13,-5 Q-15,-4 -13,-1 L-14,3 Q-14,5 -11,4 L-5,2 Z M5,-1 L13,-5 Q15,-4 13,-1 L14,3 Q14,5 11,4 L5,2 Z"),
            stripes110=Geometry.Parse("M-4,5 Q-5,-1 -1,-6 M1,6 Q0,0 4,-5");
        internal void Pin110(Spot102 what,Point at,long age,double size){
            touched110=what;origin110=at;
            Present102(12,age,size);
        }
        void Ornament110(DrawingContext d){
            double p=Desktop.Clamp(time/(double)Pointer102.AccentDuration110,0,1);
            if(p<=0 || p>=1)return;
            double fade=Math.Min(1,Math.Min(p*6,(1-p)*4));
            double s=p*p*(3-2*p),up=Math.Sin(Math.PI*s);
            double side=origin110.X<96?-1:1;
            d.PushOpacity(fade);
            if(touched110==Spot102.Expedition || touched110==Spot102.Caramel){
                bool candy=touched110==Spot102.Caramel;
                // The compass swings out beside the shoulder. The sweet
                // arcs from the clasp towards the palm being offered.
                double dest=candy?96+side*37:96+side*76;
                double x=Desktop.Clamp(origin110.X+(dest-origin110.X)*s+side*14*up,18,174);
                double y=Desktop.Clamp(origin110.Y+( (candy?149:102)-origin110.Y)*s-(candy?32:21)*up,20,188);
                At(d,x,y,(.58+.42*fade)*(1+.06*up),side*(candy?-23-35*up:14*Math.Cos(p*8)));
                if(candy){
                    d.DrawGeometry(gold,light,ends110);
                    d.DrawEllipse(taffy110,light,new Point(),7.3,6.4);
                    d.DrawGeometry(null,light,stripes110);
                }else{
                    d.DrawEllipse(brass110,light,new Point(0,-13),3.5,3.5);
                    d.DrawEllipse(gold,ink,new Point(),12,12);
                    d.DrawEllipse(cream110,null,new Point(),9.8,9.8);
                    d.PushTransform(new RotateTransform(27+84*Math.Sin(p*14)*Math.Exp(-p*4)));
                    d.DrawGeometry(berry,null,needle110);
                    d.PushTransform(new RotateTransform(180));d.DrawGeometry(ocean110,null,needle110);
                    d.Pop();d.Pop();
                    d.DrawEllipse(navy,null,new Point(),1.6,1.6);
                }
                Done(d);
                Star(d,x-side*12,y-12,.52+.22*up,s*92);
            }else{
                bool lens=touched110==Spot102.Lenses;
                double x=Desktop.Clamp(origin110.X+side*(4+s*12),11,181);
                double y=Desktop.Clamp(origin110.Y-(lens?6:9)-up*13,14,185);
                Star(d,x,y,(lens?.85:1.07)*(.82+.18*Math.Sin(p*12)),s*93);
                if(p>.19){
                    At(d,x-side*11,y-6,.56*up,0);
                    d.DrawGeometry(Brushes.White,null,star);Done(d);
                }
            }
            d.Pop();
        }
    }
}
