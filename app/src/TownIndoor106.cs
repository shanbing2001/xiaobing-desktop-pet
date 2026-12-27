using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // All coordinates are measured from the actor's floor mark. The back layer
    // carries light, water and large particles, the front stays clear of the eyes.
    internal static class TownIndoor106
    {
        static Color C(uint c) { return Color.FromRgb((byte)(c>>16),(byte)(c>>8),(byte)c); }
        static Brush Ink(uint c,double a=1) {
            var b=new SolidColorBrush(C(c)){Opacity=a}; b.Freeze();return b;
        }
        static Brush Shade(uint top,uint middle,uint bottom,bool across=false) {
            var b=new LinearGradientBrush(C(top),C(bottom),across?0:90);
            b.GradientStops.Add(new GradientStop(C(middle),.48)); b.Freeze();return b;
        }
        static Brush Glow(uint c) {
            var a=C(c);a.A=0;var b=new RadialGradientBrush(C(c),a);b.Freeze();return b;
        }
        static Pen Edge(Brush b,double w) {
            var pen=new Pen(b,w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
            pen.Freeze();return pen;
        }
        static Geometry G(string path) {var g=Geometry.Parse(path);g.Freeze();return g;}
        static readonly Brush
            white=Brushes.White,ivory=Ink(0xfff8db),honey=Ink(0xf4ac4d),mint=Ink(0x6bc4bf),
            shadow=Ink(0x643844,.22),rose=Ink(0xff8187),foam=Ink(0xf5ffff,.96),
            glass=Ink(0xfaffff,.68),aqua=Ink(0x80d6df,.7),goldLight=Glow(0xffdf85),
            rosyLight=Glow(0xffb89f),blueLight=Glow(0xc4ffff),sun=Ink(0xffed9d),
            pearl=Shade(0xffffff,0xfff7e4,0xdfb7a2),teal=Shade(0xe9ffff,0x9addd9,0x599baa),
            caramel=Shade(0xfff598,0xffb746,0xd66945),pink=Shade(0xffeddf,0xffa19b,0xd66479),
            berry=Shade(0xff9887,0xea4554,0xaf3953),cream=Shade(0xf7dda9,0xfff9dc,0xf4c291,true);
        static readonly Pen
            brown=Edge(Ink(0x855247),1.45),umber=Edge(Ink(0x814638),1),
            soft=Edge(glass,1.8),fine=Edge(white,1.15),blue=Edge(Ink(0x467d94),1.45),
            yellow=Edge(honey,1.25),green=Edge(Ink(0x44948a),1.4),rim=Edge(foam,1.5);
        static void Dot(DrawingContext d,Brush b,double x,double y,double r,double h=-1,Pen line=null) {
            d.DrawEllipse(b,line,new Point(x,y),r,h<0?r:h);
        }
        static void Box(DrawingContext d,Brush b,Pen p,double x,double y,double w,double h,double r) {
            d.DrawRoundedRectangle(b,p,new Rect(x,y,w,h),r,r);
        }
        static void Line(DrawingContext d,Pen p,double x,double y,double xx,double yy) {
            d.DrawLine(p,new Point(x,y),new Point(xx,yy));
        }
        static void Here(DrawingContext d,double x,double y) {d.PushTransform(new TranslateTransform(x,y));}
        static double Loop(double u) {return u-Math.Floor(u);}
        static double Pulse(double t) {return Math.Sin(t*Math.PI);}
        static double Ease(double a) {return Town95.Smooth(a);}
        static readonly Geometry
            glint=G("M0 -1 Q.1 -.09 .78 0 Q.1 .08 0 1 Q-.1 .09 -.78 0 Q-.1 -.08 0 -1 Z"),
            heart=G("M0 1 C-.45 .66 -1 .24 -1 -.32 C-1 -.85 -.42 -1.13 0 -.56 C.4 -1.13 1 -.85 1 -.32 Q1 .34 0 1Z"),
            curl=G("M0 0 C-9 -10 12 -15 4 -25 C1 -30 -4 -33 0 -41");
        static void Mark(DrawingContext d,Geometry g,Brush b,double x,double y,double scale) {
            if(scale<.02)return;
            Here(d,x,y);d.PushTransform(new ScaleTransform(scale,scale));d.DrawGeometry(b,null,g);d.Pop();d.Pop();
        }
        static void Spark(DrawingContext d,double x,double y,double size) {
            if(size<.1)return;
            Dot(d,goldLight,x,y,size*1.7);Mark(d,glint,white,x,y,size);
        }
        static void Wisps(DrawingContext d,double x,double y,double t,bool calm,bool love) {
            for(int i=0;i<(calm?1:3);i++) {
                double q=Loop(t*.46+i*.333),dx=x+10*(i-1)+5*Math.Sin(4*q+i);
                d.PushOpacity(.86*Pulse(q));Here(d,dx,y-q*31);
                d.PushTransform(new ScaleTransform(i==1?-1:1,.28+.8*q));
                d.DrawGeometry(null,soft,curl);d.Pop();
                if(i==1&&love)Mark(d,heart,rose,2,-15-43*q,6*Pulse(q));
                d.Pop();d.Pop();
            }
        }
        static void Wishes(DrawingContext d,double x,double y,double u,bool calm,bool love) {
            for(int i=0;i<(calm?1:4);i++) {
                double q=Loop(u*.54+i*.25),s=Pulse(q);
                double dx=x+Math.Sign(x)*(q*32+9*Math.Sin(i*3+q*6)),dy=y-q*(47+i*11);
                if(love && i%2==0) Mark(d,heart,rose,dx,dy,7*s);
                else Spark(d,dx,dy,(i%2==0?9:6)*s);
            }
        }
        static readonly Geometry string106=G("M0,0 Q67.5,25 135,0 Q202.5,25 270,0 Q337.5,25 405,0 Q472.5,25 540,0");
        internal static void Lights(DrawingContext d){
            d.DrawGeometry(null,umber,string106);
            for(int i=0;i<24;i++){
                double x=(i+.5)*22.5,u=(x%135)/135,y=50*u*(1-u);
                d.DrawLine(umber,new Point(x,y),new Point(x,y+3));
                Dot(d,i%3==0?rosyLight:goldLight,x,y+5,10,10);
                Dot(d,i%3==0?pink:cream,x,y+5,2.5,3.3,umber);
                Dot(d,white,x-.5,y+4.2,1);
            }
        }
        internal static void Back(DrawingContext d,int zone,int id,double u,double phase,double fade,double x,double y,bool calm,int suit) {
            if(zone<0||zone>2||fade<=0||id<0)return;
            Here(d,x,y);d.PushOpacity(fade);
            if(id==6) {
                Dot(d,shadow,0,-1,116,13);
                Dot(d,pearl,0,-32,106,21,blue);
                Dot(d,teal,0,-33,100,16,green);
                Suds(d,u,calm,true);
            } else if(id==7) Dry(d,u,calm);
            else if(id==25) Drops(d,u,calm);
            else if(id==26 || id==1 || id==18 || id==23) {
                Dot(d,id==26?rosyLight:goldLight,0,-72,142,123);
            } else if(id==20)Dot(d,goldLight,107,-40,87,80);
            else if(id==21 || id==22 || id==36)Dot(d,goldLight,0,-40,137,91);
            d.Pop();d.Pop();
        }
        internal static void Front(DrawingContext d,int zone,int id,double u,double phase,double fade,double x,double y,bool calm,int suit) {
            if(zone<0||zone>2||fade<=0||id<0)return;
            Here(d,x,y);d.PushOpacity(fade);
            switch(id) {
                case 0:
                    Ingredients(d,true);
                    Wishes(d,63,-33,u,calm,false);break;
                case 1:
                    Ingredients(d,false);
                    Wisps(d,-71,-45,u,calm,true);break;
                case 2:Pudding(d,u,calm);break;
                case 18:Wishes(d,-67,-54,u*2.7/(Math.PI*2*.54),calm,true);break;
                case 19:Flour(d,u,calm);break;
                case 20:Oven(d,u,calm);break;
                case 5:Stack(d,u,phase,calm);break;
                case 21:case 22:case 36:Writing(d,id,u,calm);break;
                case 23:Nap(d,u,calm);break;
                case 6:Tub(d,u,calm);break;
                case 8:Comb(d,u,calm);break;
                case 24:Blow(d,u,calm);break;
                case 26:
                    Wisps(d,82,-57,u,calm,true);Wisps(d,-88,-48,u+.7,calm,false);
                    break;
            }
            d.Pop();d.Pop();
        }

        // Kitchen
        static readonly Geometry
            sack=G("M-15 -47 Q-23 -53 -15 -55 L-7 -53 Q-2 -57 3 -54 L15 -55 Q19 -52 13 -47 L10 -39 C18 -34 25 -5 17 -4 Q1 0 -18 -4 C-26 -7 -15 -35 -10 -39Z"),
            redCap=G("M-24 -40 Q-25 -46 0 -47 Q26 -46 24 -39 Q24 -35 19 -35 Q14 -36 13 -29 Q9 -22 6 -33 Q5 -36 -5 -34 Q-11 -34 -12 -30 Q-17 -24 -19 -35 Q-24 -35 -24 -40 Z"),
            custard=G("M-31 -14 L-24 -40 Q-2 -51 24 -40 L31 -14 C31 -4 -31 -4 -31 -14Z"),
            fruit=G("M0 10 C-18 -5 -7 -11 0 -8 C9 -11 15 -3 0 10Z"),
            leaf=G("M-10 -7 Q-6 -11 -2 -9 L-3 -14 Q0 -13 2 -10 L9 -10 Q7 -6 4 -7 L5 -3 L0 -6 L-4 -4 L-4 -7Z");
        static void Berry(DrawingContext d,double x,double y,double angle) {
            Here(d,x,y);d.PushTransform(new RotateTransform(angle));
            d.DrawGeometry(berry,umber,fruit);d.DrawGeometry(mint,green,leaf);
            Dot(d,ivory,-4,-2,1.4,2);Dot(d,sun,4,-2,1);Dot(d,sun,1,3,1);
            d.Pop();d.Pop();
        }
        static void Ingredients(DrawingContext d,bool bake) {
            Here(d,bake?-109:104,-5);
            Dot(d,shadow,2,-2,42,7);
            if(bake) {
                d.DrawGeometry(cream,brown,sack);Box(d,rose,umber,-13,-42,26,5,2);
                Dot(d,ivory,0,-23,12,12,yellow);
                Line(d,yellow,0,-15,0,-31);
                for(int i=0;i<3;i++)for(int m=-1;m<=1;m+=2)Line(d,yellow,0,-19-i*4,4*m,-22-i*4);
                Dot(d,pearl,17,-12,8,11,umber);Berry(d,29,-8,44);
            } else {
                Box(d,caramel,brown,-16,-36,32,34,9);
                Dot(d,ivory,0,-18,10,9,umber);Mark(d,heart,honey,0,-17,6);
                Box(d,cream,umber,-14,-42,28,10,3);Line(d,soft,-12,-25,-12,-17);
                d.PushTransform(new RotateTransform(25,26,-20));
                Box(d,cream,umber,24,-51,4,45,2);
                for(int i=0;i<4;i++)Box(d,caramel,umber,18,-20+i*4,16,5,2);
                d.Pop();
            }
            d.Pop();
        }
        static void Pudding(DrawingContext d,double u,bool calm) {
            double q=Ease((u-.33)/.84),j=Math.Max(0,u-1.17);
            double squash=(calm?.02:.105)*Math.Sin(18*j)*Math.Exp(-3*j);
            Here(d,108,-3);
            Dot(d,shadow,0,0,49,7);Dot(d,pearl,0,-8,46,10,brown);
            Dot(d,ivory,0,-9,40,7,yellow);Dot(d,shadow,0,-10,33,6);
            d.PushTransform(new ScaleTransform(1+squash,1-squash,0,-10));
            d.DrawGeometry(pink,brown,custard);
            Line(d,soft,-20,-31,-23,-18);Line(d,soft,20,-26,22,-18);
            d.DrawGeometry(berry,umber,redCap);Dot(d,rose,-1,-41,19,3);
            Dot(d,pearl,0,-47,13,5,umber);Dot(d,pearl,-2,-51,9,5);
            Berry(d,calm?2:2+27*(1-q),-58-(calm?0:27*(1-q)+15*Pulse(q)),12+25*(1-q));
            d.Pop();Spark(d,26,-51,7*(.55+.45*Math.Sin(4*u)));
            if(!calm && j<.7)Spark(d,-27,-58,11*Pulse(j/.7));
            d.Pop();
        }
        static void Flour(DrawingContext d,double u,bool calm) {
            for(int m=-1;m<=1;m+=2)for(int i=0;i<(calm?3:10);i++){
                double q=Loop(u*6/(2*Math.PI)-(i*13%17)*.021+m*.08);
                double x=m*(36+q*(20+i*3)),y=-31+22*q-(5+(i*13)%24)*Pulse(q);
                d.PushOpacity(.92*Pulse(q));Dot(d,white,x,y,i%3+1.15);d.Pop();
                Dot(d,ivory,m*(45+i*4),-6-(i*i*7)%11,.9+i%3*.55,1);
            }
        }
        static void Oven(DrawingContext d,double u,bool calm) {
            double ready=Ease((u-1.05)/.4);
            d.PushOpacity(.5-.34*ready);Dot(d,goldLight,107,-27,41,18);d.Pop();
            if(ready<=0)return;
            d.PushOpacity(ready);Wisps(d,115,-69,u,calm,false);
            double p=Loop((u-1.05)*.78);
            if(!calm)for(int i=0;i<3;i++){
                double k=Pulse(p),x=150+i*7+6*p;
                Line(d,yellow,x,-74+i*6,x+(4+i*2)*k,-74+i*6-(11-4*i)*k);
            }
            d.Pop();
        }

        // Study
        static readonly Brush[] binding={teal,pink,caramel,Shade(0xc1bbff,0x958bbc,0x79658b)};
        static readonly Geometry zed=G("M-5 -6 L5 -6 -5 6 5 6"),
            tick=G("M-7 0 L-2 5 8 -6"),
            ribbon=G("M0 0 L8 0 8 14 4 10 0 14Z"),
            plane=G("M-15 -4 L16 -9 -2 10 -5 3Z"),
            fold=G("M-5 3 L16 -9 1 7Z");
        static readonly Pen sleepPen=Edge(foam,3),good=Edge(Ink(0x43967f),3);
        static void Stack(DrawingContext d,double u,double phase,bool calm) {
            Here(d,-110,-5);Dot(d,shadow,0,0,48,7);
            double beat=Math.Max(.35,Math.Min(1,(phase-.54)/4));
            for(int i=0;i<4;i++) {
                double q=i==0?1:(u/beat-i+.9);
                if(q<0)break;
                double a=Ease(q/.83);
                d.PushOpacity(Ease(q*3.7));
                Here(d,(i%2==0?-2:3)-(calm?0:36*(1-a)),-9-i*15-(calm?0:47*(1-a)-2*Math.Sin(Math.Min(1,Math.Max(0,q-.83)*5)*Math.PI)));
                d.PushTransform(new RotateTransform((i%2==0?1:-1)*(calm?0:13*(1-a))));
                Box(d,binding[i],brown,-37,-8,74,16,4);
                Box(d,cream,umber,-27,-5,64,10,2);Line(d,yellow,-24,2,31,2);
                Line(d,soft,-33,-4,-33,3);
                if(i==3||i==1) {
                    Here(d,i==1?21:7,-2);d.DrawGeometry(i==1?berry:mint,umber,ribbon);d.Pop();
                }
                d.Pop();d.Pop();d.Pop();
                if(!calm && q>=.83 && q<1.25)Spark(d,-43,-15-i*15,7*Pulse((q-.83)/.42));
            }
            d.Pop();
        }
        static void Writing(DrawingContext d,int id,double u,bool calm) {
            if(id==36){
                double q=Ease((u-.64)/.46);
                if(q<=0)return;
                Here(d,-93,-85);d.PushTransform(new ScaleTransform(q,q));
                Dot(d,goldLight,0,0,36);Dot(d,ivory,0,0,15,15,green);d.DrawGeometry(null,good,tick);
                d.Pop();d.Pop();Wishes(d,-108,-89,u,calm,false);
            }else if(id==21) {
                // Starlight follows the printed stars as the page turns.
                double q=(u%2.2-.18)/2.02;
                for(int i=0;i<(calm?2:6);i++) {
                    double a=q-.066*i;
                    if(a<=0 || a>=.63)continue;
                    a/=.63;
                    double x=-41-76*a,y=-47-64*a-13*Math.Sin(2*Math.PI*a)+i*3;
                    Spark(d,x,y,Pulse(a)*(i%2==0?10:6));
                }
            }else {
                double p=Loop((u-.65)/2.55);
                if(u<.65)return;
                d.PushOpacity(Pulse(p));
                double x=63+(calm?16:91)*p,y=-53-67*p-10*Pulse(p);
                if(!calm)for(int i=1;i<8;i++)Dot(d,foam,x-7*i,y+6+2*i+5*Math.Sin(i*.94+p*4),1.45);
                Here(d,x,y);d.PushTransform(new RotateTransform(4-11*Pulse(p)));
                d.DrawGeometry(ivory,brown,plane);d.DrawGeometry(mint,green,fold);
                d.Pop();d.Pop();d.Pop();
            }
        }
        static void Nap(DrawingContext d,double u,bool calm) {
            if(u<.84)return;
            d.PushOpacity(Ease((u-.84)*1.6));
            for(int i=0;i<(calm?1:3);i++) {
                double q=Loop((u-.84)*.36+i/3.0);
                d.PushOpacity(Pulse(q));
                Here(d,69+26*q+4*Math.Sin(q*9),-87-58*q);
                d.PushTransform(new RotateTransform(-9+18*q));
                d.PushTransform(new ScaleTransform(.65+q,.65+q));
                Dot(d,goldLight,0,0,16);d.DrawGeometry(null,sleepPen,zed);
                d.Pop();d.Pop();d.Pop();d.Pop();
            }
            d.Pop();
        }

        // Bath
        static readonly Brush
            enamel=Shade(0xfffdf6,0xf1fcff,0x88cbd1),duck=Shade(0xfff6a0,0xffda52,0xf39050),
            film=Shade(0xfad4f5,0xc2ffff,0x90d4ff),feather=Ink(0xffffff,.41);
        static readonly Geometry
            basin=G("M-103 -32 Q-99 2 -48 2 L48 2 Q99 2 103 -32 Q2 -19 -103 -32Z"),
            lip=G("M-106 -34 Q-97 -17 0 -17 Q101 -17 106 -34 Q105 -42 98 -38 C76 -22 -79 -23 -98 -38 Q-105 -42 -106 -34Z"),
            highlight=G("M-8 -3 Q-7 -7 -3 -8"),
            shimmer=G("M4 8 Q7 7 8 4"),
            drop=G("M0 -7 C-1 -5 -5 -1 -4 2 Q-3 6 0 6 Q4 6 4 2 C5 -1 1 -5 0 -7Z");
        static readonly Pen ring=Edge(film,1.65);
        static void Bubble(DrawingContext d,double x,double y,double radius,double t) {
            if(radius<1)return;
            Here(d,x,y);d.PushTransform(new ScaleTransform(radius*.1,radius*.1));
            Dot(d,feather,0,0,10,10,ring);
            d.DrawGeometry(null,soft,highlight);d.DrawGeometry(null,rim,shimmer);
            Dot(d,white,0,-7,1.1);
            if(radius>12)Spark(d,7,-7,2+2*Math.Cos(t*5));
            d.Pop();d.Pop();
        }
        static void Suds(DrawingContext d,double u,bool calm,bool back) {
            for(int i=0;i<(back?8:16);i++){
                double x=(back?80:93)*(2*i/(back?7.0:15)-1);
                double y=(back?-42:-28)-8*x*x/8800+(calm?0:1.45*Math.Sin(i+u*3));
                Dot(d,foam,x,y,6+(i*7)%5);
                Dot(d,white,x-3,y-4,2);
            }
            if(!back)return;
            for(int i=0;i<(calm?3:9);i++){
                double q=Loop(u*(calm?.17:.27)+i*.618),
                    x=(i%2==0?-1:1)*(73+(i*31)%67+9*Math.Sin(6*q+i));
                d.PushOpacity(Ease(q*8)*Ease((1-q)*5));
                Bubble(d,x,-41-129*q,5+(i*7)%12,u+i);d.Pop();
            }
        }
        static void Tub(DrawingContext d,double u,bool calm) {
            for(int m=-1;m<=1;m+=2)Box(d,caramel,umber,m*67-9,-8,18,14,5);
            d.DrawGeometry(enamel,blue,basin);
            Suds(d,u,calm,false);
            d.DrawGeometry(enamel,blue,lip);
            Here(d,-78,-47+(calm?0:2*Math.Sin(u*3)));
            d.PushTransform(new RotateTransform((calm?1:5)*Math.Sin(3.5*u)));
            Dot(d,duck,0,0,16,9,umber);Dot(d,duck,8,-10,10,10,umber);
            Dot(d,honey,18,-8,5,2.6,umber);Dot(d,brown.Brush,11,-12,1.6);
            Dot(d,rose,6,-8,2.7,1.45);Dot(d,sun,-4,-1,8,5,yellow);
            d.Pop();d.Pop();
            Bubble(d,87,-43,9,u);Bubble(d,66,-37,6,u*1.4);
        }
        static void Blow(DrawingContext d,double u,bool calm) {
            // Pinch off at the wand, drift, then break into a ring of tiny drops.
            int count=calm?2:5;
            for(int i=0;i<count;i++) {
                double p=Loop(u*.37+i/(double)count),q=Ease(p/.9);
                double x=28+54*Ease(p/.42)+(42+i*6)*q,y=-76-95*q+7*Math.Sin(8*p+i)*q;
                double r=(i==0?21:7+(i*5)%8)*Ease(p/.2);
                d.PushOpacity(Ease((1-p)*9));
                if(p<.88||calm){
                    Bubble(d,x,y,r,u);
                    if(i==0)Bubble(d,x+r*.26,y+r*.24,r*.39,u);
                }else {
                    double k=(p-.88)/.12;
                    for(int a=0;a<8;a++) {
                        double alpha=a*Math.PI/4,dist=r+k*13;
                        Dot(d,foam,x+dist*Math.Cos(alpha),y+dist*Math.Sin(alpha)+6*k*k,2-k);
                    }
                }
                d.Pop();
            }
        }
        static void Drops(DrawingContext d,double u,bool calm) {
            for(int i=0;i<(calm?8:22);i++){
                double q=Loop(u*(calm?.72:1.43)+i*.382);
                int m=i%2==0?-1:1;
                double dist=57+(i*23)%61,arc=45+(i*17)%57;
                double dx=54+dist*q,dy=-69-i%5*8-arc*q+(arc+64+i%5*8)*q*q;
                d.PushOpacity(Ease((1-q)*5)*Ease(q*8));Here(d,dx*m,dy);
                double slope=(2*q*(arc+64+i%5*8)-arc)/dist;
                d.PushTransform(new RotateTransform(m*(Math.Atan(slope)*180/Math.PI-90)));
                double r=.57+.14*(i%4);
                d.PushTransform(new ScaleTransform(r,r));d.DrawGeometry(aqua,fine,drop);Dot(d,white,-1,2,1);
                if(!calm && i%3==0)Dot(d,glass,0,-10,1.2,2.2);
                d.Pop();d.Pop();d.Pop();d.Pop();
                if(i<6 && q<.55) {
                    d.PushOpacity(Pulse(q/.55));Dot(d,null,m*(54+dist),-5,5+27*q,2+3*q,soft);d.Pop();
                }
            }
        }
        static readonly Geometry
            dryer=G("M-16 -19 Q2 -21 21 -10 L37 -10 37 10 21 10 Q6 20 -16 19 C-41 19 -41 -19 -16 -19Z"),
            wind=G("M0 0 C15 -8 23 6 39 1 C49 -2 44 -12 39 -8"),
            locks=G("M0 0 Q15 6 30 -3 Q37 -9 33 -15");
        static void Dry(DrawingContext d,double u,bool calm) {
            Here(d,-127,-87);
            d.PushTransform(new RotateTransform(-9+(calm?2:8)*Math.Sin(3*u)));
            Box(d,pink,brown,-12,12,15,43,6);Box(d,ivory,umber,-4,24,5,10,2);
            d.DrawGeometry(pink,brown,dryer);Box(d,pearl,brown,26,-11,11,22,3);
            Dot(d,cream,-16,0,16,16,brown);
            d.PushTransform(new RotateTransform(u*(calm?29:160),-16,0));
            for(int i=0;i<4;i++){
                d.PushTransform(new RotateTransform(90*i,-16,0));Dot(d,rose,-18,-7,3.5,5);d.Pop();
            }
            Dot(d,ivory,-16,0,3.5,3.5,umber);d.Pop();
            for(int i=0;i<3;i++){
                double q=Loop(u*(calm?.58:1.6)+i*.34);
                d.PushOpacity(Pulse(q));Here(d,38+14*q,(i-1)*13);
                d.PushTransform(new ScaleTransform(.58+.3*q,.7));
                d.DrawGeometry(null,soft,wind);d.Pop();d.Pop();d.Pop();
            }
            d.Pop();d.Pop();
        }
        static void Comb(DrawingContext d,double u,bool calm) {
            double q=Loop(u*(calm?.58:.93)),t=Ease(q/.65)-Ease((q-.65)/.35);
            double x=67-15*t+(q>.65?13*Pulse((q-.65)/.35):0),y=-68+41*t;
            Here(d,x,y);d.PushTransform(new RotateTransform(19-41*t));
            for(int i=0;i<7;i++)Box(d,cream,umber,i*5-19,-2,3,14,1.5);
            Box(d,pink,brown,-22,-9,42,10,4);
            Box(d,pink,brown,17,-8,25,8,4);Mark(d,heart,white,10,-4,3);
            d.Pop();d.Pop();
            if(!calm && t>.3) {
                d.PushOpacity(Pulse((t-.3)/.7));Here(d,66,y-5);
                d.DrawGeometry(null,soft,locks);d.Pop();d.Pop();
            }
            Spark(d,80,-57,8*Pulse(q));
        }
    }
}

