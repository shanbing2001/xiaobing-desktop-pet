using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal static partial class TownCamp106
    {
        static readonly Brush ember=Silk(0xFFFFEF75,0xFFFC8026,0xFFCC381A,68),
            quilt=Silk(0xFF97D4C8,0xFF347993,0xFF133559,94),cream=Silk(0xFFFFFCEE,0xFFFFEACB,0xFFF7BC86,74),
            toast=Silk(0xFFFFEEC5,0xFFE59744,0xFF934124,95),steam=Glow(0x60FFECB9,0x43FFE5C2),
            cabin=Glow(0x6CFFE998,0x4BFF961F);
        static readonly Pen log=PenOf(0xFF442128,9),bark=PenOf(0xFF995039,3),
            stick=PenOf(0xFFFFD392,2),stitch=PenOf(0xAEACEAD4,1.5),zip=PenOf(0xFF12314B,3);
        static readonly Geometry flame=G("M-1,0 Q-20,-2 -13,-24 Q-10,-13 -6,-15 Q-13,-29 0,-48 Q-1,-39 7,-31 Q14,-22 9,-15 Q15,-16 15,-25 Q24,-1 -1,0Z"),
            bag=G("M-66,-30 C-71,-53 -51,-52 -33,-46 Q-1,-37 28,-46 C51,-54 62,-44 60,-25 Q60,4 22,5 L-33,4 Q-62,4 -66,-30Z"),
            rollTop=G("M-65,-45 Q-54,-54 -30,-46 Q-8,-40 25,-47 Q50,-57 58,-46 L56,-36 Q34,-39 18,-33 Q-7,-26 -32,-34 Q-53,-40 -63,-34Z"),
            seam=G("M-59,-18 Q-13,-1 53,-22 M-47,-5 Q-4,6 38,-7"),
            steamLine=G("M0,0 C-12,-9 10,-14 0,-24");
        static void Sparks(DrawingContext d,double x,double y,double t,int n){
            for(int i=0;i<n;i++){
                double q=(i*.389+t*(.42+.05*(i%5)))%1;
                double px=x+14*Math.Sin(i*7.56)+q*9*Math.Sin(q*6+i*4),py=y-48*q-11*(i%3)*q;
                d.PushOpacity(Span(q));
                O(d,glowGold,px,py,3,3);O(d,honey,px,py,.75,1.3);
                d.Pop();
            }
        }
        static void Fire(DrawingContext d,double u,bool calm){
            d.PushTransform(new TranslateTransform(377,271));
            O(d,shadow,0,3,48,10);O(d,groundLight,0,-9,78,39);
            for(int j=-1;j<=1;j++){
                d.PushTransform(new RotateTransform(j*16));
                Line(d,log,-23,0,23,0);Line(d,bark,-23,-2,23,-2);
                d.DrawEllipse(sand,metal,new Point(j==-1?-23:23,0),3,4);
                d.Pop();
            }
            O(d,glowGold,0,-20,47,51);
            for(int j=-1;j<=1;j++){
                double swell=(calm?.033:.12)*Math.Sin(u*8+j*2);
                d.PushTransform(new TranslateTransform(j*10,-4));
                d.PushTransform(new RotateTransform(j*14+43*swell));
                d.PushTransform(new ScaleTransform(.81,1-Math.Abs(j)*.35+swell));
                d.DrawGeometry(ember,null,flame);
                d.PushTransform(new ScaleTransform(.63,.62));d.DrawGeometry(honey,null,flame);
                d.PushTransform(new ScaleTransform(.65,.72));d.DrawGeometry(lemon,null,flame);
                d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
            }
            if(!calm)Sparks(d,0,-18,u,11);
            d.Pop();
        }
        static void Roast(DrawingContext d,double u,Point grip,bool calm){
            double k=(calm?.36:1)*Math.Sin(u*2.8),ready=Pulse(u,1.05,4.11);
            double tx=372+6*k,ty=206-6*k-17*Pulse(u,3.65,4.42);
            double hx=grip.X,hy=grip.Y;
            Line(d,metal,hx,hy,tx+12,ty-5);Line(d,stick,hx,hy-.7,tx+12,ty-5.7);
            O(d,glowGold,tx,ty+9,21,15);
            d.PushTransform(new TranslateTransform(tx,ty));
            d.PushTransform(new RotateTransform(-26+6*k));
            Box(d,cream,metal,-13,-11,26,22,7);
            d.PushOpacity(ready);Box(d,toast,null,-12,-10,24,20,6);
            for(int i=0;i<8;i++)O(d,wood,-9+(i*5)%19,3+3*Math.Sin(i*4),.72,.5);
            d.Pop();O(d,snow,10,0,3,8);Line(d,thread,-8,-7,3,-7);
            d.Pop();
            if(ready>.58)Star(d,tx-17,ty-11,3.6*ready,0);
        }
        static void Bag(DrawingContext d,double x,double floor,double u,bool calm){
            double p=Pulse(u,.16,1.32)*(1-Pulse(u,4.22,4.92));
            if(p<.001)return;
            d.PushTransform(new TranslateTransform(x-3,floor+5));
            d.PushTransform(new ScaleTransform(1,.86*p*(1+.017*Math.Sin(u*3))));
            d.DrawGeometry(quilt,hem,bag);d.DrawGeometry(null,stitch,seam);
            d.DrawGeometry(cream,join,rollTop);
            double end=-2-30*Pulse(u,1.28,2.15);
            Line(d,zip,9,1,9,end);Line(d,thread,9,1,9,end);
            Box(d,honey,metal,6,end-1,6,8,2);
            Star(d,-29,-20,6,0);Star(d,-39,-24,2.2,0);
            d.Pop();d.Pop();
            for(int j=0;j<(calm?1:3);j++){
                double l=(u*.54+.333*j)%1;
                if(u<1.2)continue;
                d.PushOpacity(Span(l)*Pulse(u,1.2,1.8));
                double px=x+58+22*l,py=floor-110-48*l;
                d.PushTransform(new TranslateTransform(px,py));
                d.PushTransform(new RotateTransform(10-24*l));
                double w=3+3*l;Line(d,rim,-w,-w,w,-w);Line(d,rim,w,-w,-w,w);Line(d,rim,-w,w,w,w);
                d.Pop();d.Pop();d.Pop();
            }
        }
        internal static void Back(DrawingContext d,int id,double u,double t,double fade,double x,double y,bool calm){
            bool stars=id==17 || id==35 || id==37;
            d.PushOpacity(.56+(calm?0:.14*Math.Cos(t*6)));
            O(d,cabin,442,163,62,45);O(d,cabin,113,77,33,40);
            d.Pop();
            if(!calm)Sparks(d,441,161,t,8);
            if(stars){
                d.PushOpacity(fade);d.DrawRectangle(upper,null,new Rect(0,0,540,156));
                O(d,sunset,322,37,177,84);d.Pop();
            }
            for(int i=0;i<16;i++){
                double w=calm?.57:.5+.5*Math.Cos(t*(1.6+i*.067)+i*7.423);
                double px=133+(i*121)%303,py=6+(i*47)%55;
                if(stars && id==35 && px>197 && px<344)continue;
                Star(d,px,py,.51+w*w*1.59,i%2);
            }
            if(fade<=0)return;
            d.PushOpacity(fade);
            switch(id){
                case 15:Tent(d,u,calm);break;
                case 16:Fire(d,u,calm);break;
                case 17:case 37:Shower(d,u,calm);break;
                case 33:case 34:
                    O(d,cabin,x,y-43,128,85);
                    O(d,groundLight,x,y-9,98,17);
                    if(id==33)Lantern(d,x-84,y-42,1,0);
                    break;
                case 35:Chart(d,u,calm);break;
            }
            d.Pop();
        }
        internal static void Front(DrawingContext d,int id,double u,double fade,double x,double y,bool calm,Point grip){
            if(fade<=0 || id!=15 && id!=16 && id!=33 && id!=34)return;
            d.PushOpacity(fade);
            if(id==15 && u>.76 && u<3.35){
                double tie=Pulse(u,2.65,3.3);
                double tx=grip.X+(224-grip.X)*tie,ty=grip.Y+(266-grip.Y)*tie;
                double topY=267-115*Pulse(u,.92,1.99);
                d.PushOpacity(Pulse(u,.76,1.15)*(1-Pulse(u,3.2,3.35)));
                Line(d,twine,147,topY,tx,ty);Line(d,thread,147,topY,tx,ty);
                d.DrawEllipse(honey,metal,new Point(tx,ty),3.6,3.6);
                d.Pop();
            }
            if(id==16)Roast(d,u,grip,calm);
            if(id==34)Bag(d,x,y-8,u,calm);
            if(id==33 && !calm){
                for(int i=0;i<3;i++){
                    double q=(u*.62+i*.333)%1;
                    d.PushOpacity(.48*Span(q));
                    double px=x-9+7*i+3*Math.Sin(8*q+i),py=y-53-q*22;
                    O(d,steam,px,py-5,8,14);
                    d.PushTransform(new TranslateTransform(px,py));d.DrawGeometry(null,thread,steamLine);
                    d.Pop();d.Pop();
                }
            }
            d.Pop();
        }
    }
}
