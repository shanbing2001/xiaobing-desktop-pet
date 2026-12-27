using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal static partial class TownCamp106
    {
        static readonly Brush shadow=Glow(0xD5141023,0x7A171733),
            groundLight=Glow(0xD8FFB541,0x70FF9127),dark=Solid(0xFF172538),sand=Solid(0xFFE69A54),
            roof=Silk(0xFF20506B,0xFF317A87,0xFF123849,51),
            walls=Silk(0xFF54A79F,0xFF225D69,0xFF133955,68),
            flap=Silk(0xFF80C6B8,0xFF509890,0xFF154053,24),
            cave=Silk(0xFF431E38,0xFFCF6333,0xFFFFCE6F,90),
            satin=Silk(0xFFFCC172,0xFFCC6348,0xFF843944,84),
            brass=Silk(0xFFFFDA7A,0xFFD17736,0xFF803523,90),
            mat=Silk(0xFFE28255,0xFFFFCC7C,0xFFB15144,14),
            wood=Solid(0xFF65302D),
            foldLight=Silk(0x0475EDDA,0x4A83E9D3,0x06163849,24),
            foldShade=Silk(0x0010334B,0x8005253A,0x20051C35,27),
            lampWash=Glow(0x66FFBF65,0x46E0893D);
        static readonly Geometry pennant=G("M0,0 Q11,4 22,-2 L17,5 L21,11 Q8,15 0,10 Z"),
            crease=G("M0,0 Q-26,70 -64,115 Q-28,73 11,0Z"),
            band=G("M-122,86 L-58,101 L-64,115 L-129,98Z");
        static readonly Pen hem=PenOf(0xFF112336,2.5),rim=PenOf(0xFFF8B15F,2.2),
            thread=PenOf(0xAAFFF1B0,1.15),twine=PenOf(0xCC844432,2.8),
            join=PenOf(0xBB194250,1.4),metal=PenOf(0xFF674139,1.65);
        static readonly Geometry canvasWall=G("M-68,-7 L0,0 Q-33,46 -64,115 L-129,98 Q-103,46 -68,-7Z"),
            canvasFront=G("M0,0 Q29,58 63,115 Q-1,119 -64,115 Q-40,56 0,0Z"),
            ridge=G("M-68,-7 L0,0 Q-33,46 -64,115 L-129,98"),
            door=G("M0,26 Q24,80 43,113 L-44,113 Q-21,61 0,26Z"),
            fold=G("M0,26 Q7,84 47,94 L43,103 L31,100 Q8,78 0,26Z"),
            piping=G("M-43,113 Q-21,61 0,26 Q24,80 43,113"),
            wave=G("M-81,18 Q-51,38 -11,17"),
            moon=G("M-68,40 C-98,50 -75,87 -52,63 Q-73,65 -68,40Z"),
            blanket=G("M-34,100 Q-30,92 -13,93 L27,97 L37,111 L-41,111Z");
        static void Box(DrawingContext d,Brush b,Pen edge,double x,double y,double w,double h,double r){
            d.DrawRoundedRectangle(b,edge,new Rect(x,y,w,h),r,r);
        }
        static void Lantern(DrawingContext d,double x,double y,double on,double sway){
            d.PushTransform(new TranslateTransform(x,y));
            d.PushTransform(new RotateTransform(sway));
            d.DrawEllipse(null,metal,new Point(0,6),5,6);
            Box(d,dark,hem,-7,10,14,20,3);
            Box(d,brass,metal,-7,7,14,4,2);
            Box(d,brass,metal,-9,27,18,5,2);
            Box(d,sand,null,-5.7,11,11.4,15,3);
            d.PushOpacity(on);
            O(d,glowGold,0,18,45,45);O(d,lemon,0,18,5.5,7.6);
            O(d,snow,0,19,2.8,5.5);d.Pop();
            Line(d,metal,-6,12,5,26);Line(d,metal,6,12,-5,26);d.Pop();
        }
        static void Stake(DrawingContext d,double x,double y,double lift,double tx,double ty,double pull){
            Line(d,hem,x,y,x-3,y-9);Line(d,rim,x-3,y-8,x-5,y-7);
            if(lift<=0 || pull<=0)return;
            double endX=tx+(x-tx)*pull,endY=ty+(y-5-ty)*pull;
            var g=new StreamGeometry();
            using(var c=g.Open()){
                c.BeginFigure(new Point(tx,ty),false,false);
                c.QuadraticBezierTo(new Point((tx+endX)*.5,(ty+endY)*.5+3+14*(1-pull)),new Point(endX,endY),true,true);
            }
            g.Freeze();d.DrawGeometry(null,twine,g);d.DrawGeometry(null,thread,g);
        }
        // Unroll the mat towards the left. Two hinged frames rise in sequence.
        // The fabric follows the ridge and settles before the door is tied.
        static void Tent(DrawingContext d,double u,bool calm){
            double spread=Pulse(u,.02,.87),rear=Pulse(u,.57,1.56),raise=Pulse(u,.92,1.99);
            double skin=Pulse(u,1.53,2.59),pull=Pulse(u,2.34,3.13),open=Pulse(u,2.6,3.43);
            double warm=Pulse(u,3.15,3.87);
            if(spread<.001)return;
            O(d,shadow,211-95*spread,265,112*spread,23);
            double roll=210-192*spread;
            d.PushTransform(new TranslateTransform(roll,246));
            d.PushTransform(new ScaleTransform(spread,1));
            d.DrawGeometry(mat,metal,groundsheet);
            for(int j=0;j<3;j++)Line(d,thread,44+j*6,22+j,165+j*6,22+j);
            d.Pop();d.Pop();
            d.PushOpacity(1-rear);Line(d,twine,roll,245,roll+60,264);
            Line(d,rim,roll,242,roll+60,261);d.DrawEllipse(sand,metal,new Point(roll+60,263),4,5);d.Pop();
            if(rear<=0)return;
            double frontY=267-115*raise,backY=247-102*rear;
            d.PushOpacity(S(rear*8));
            for(int j=0;j<2;j++){
                double x=j==0?82:147,y=j==0?backY:frontY;
                if(j>0 && raise==0)continue;
                for(int sign=-1;sign<=1;sign+=2){
                    double bx=x+sign*63,by=j==0?249:267;
                    Line(d,hem,x-4*sign,y-5,bx,by);Line(d,rim,x-4*sign,y-5,bx,by);
                }
            }
            if(raise>0){Line(d,hem,82,backY,147,frontY);Line(d,thread,82,backY,147,frontY);}
            Stake(d,7,253,rear,80,backY,Pulse(u,1.31,1.86));
            d.Pop();
            if(skin<=0)return;
            d.PushTransform(new TranslateTransform(147,152));
            d.PushOpacity(S(skin*3));
            d.PushTransform(new ScaleTransform(1,.81+.19*raise));
            d.PushClip(new RectangleGeometry(new Rect(-142,-20,220,13+127*skin)));
            d.DrawGeometry(roof,hem,canvasWall);
            d.PushClip(canvasWall);
            for(int j=0;j<5;j++){
                d.PushTransform(new TranslateTransform(-65+j*13,-4));
                d.DrawGeometry((j&1)==0?foldLight:foldShade,null,crease);d.Pop();
            }
            d.DrawGeometry(foldShade,null,band);
            for(int j=0;j<10;j++){
                double ax=-123+6*j,ay=92+1.55*j;
                Line(d,join,ax,ay,ax+2,ay+.5);
            }
            d.Pop();
            for(int j=1;j<=3;j++){
                int t=j*16;
                Line(d,join,-67+t,-6+t*.1,-127+t,98+t*.261);
                Line(d,faint,-66+t,-6+t*.1,-126+t,98+t*.261);
            }
            d.DrawGeometry(walls,hem,canvasFront);
            d.PushClip(canvasFront);
            d.DrawGeometry(foldShade,null,crease);
            d.PushTransform(new ScaleTransform(-1,1));d.DrawGeometry(foldShade,null,crease);d.Pop();
            d.PushOpacity(warm);O(d,lampWash,0,95,65,89);d.Pop();d.Pop();
            d.DrawGeometry(null,rim,ridge);
            Line(d,rim,0,0,63,115);
            d.DrawGeometry(honey,null,moon);
            Star(d, -56,48,4.4,0);Star(d,-83,77,2.9,0);
            d.DrawGeometry(null,thread,piping);
            if(open>.001){
                d.PushTransform(new ScaleTransform(open,1));d.PushClip(door);
                d.DrawGeometry(dark,null,door);
                d.PushOpacity(.2+.8*warm);d.DrawGeometry(cave,null,door);
                O(d,glowGold,0,81,40,55);
                Box(d,lemon,metal,-28,83,35,17,7);
                Box(d,honey,null,14,87,21,13,6);
                d.DrawGeometry(satin,metal,blanket);
                for(int i=0;i<6;i++)Line(d,thread,-26+10*i,98,-22+10*i,110);
                d.Pop();d.Pop();d.Pop();
                for(int i=-1;i<=1;i+=2){
                    d.PushTransform(new ScaleTransform(open*i,1));
                    d.DrawGeometry(flap,join,fold);Line(d,rim,32,91,29,98);d.Pop();
                }
            }
            if(open<.005)Line(d,thread,0,26,0,113);
            d.DrawGeometry(null,join,wave);
            for(int j=0;j<=6;j++){
                double v=j/6.0,x=-81+70*v,y=19+39*v*(1-v);
                Line(d,metal,x,y,x,y+3);
                O(d,sand,x,y+4,1.85,2.2);
                double lit=Pulse(u,3.19+j*.122,3.4+j*.122);
                if(lit>0){d.PushOpacity(lit);
                    O(d,j%3==2?glowRose:glowGold,x,y+4,12,12);O(d,lemon,x,y+4,2,2.5);d.Pop();}
            }
            d.Pop();d.Pop();d.Pop();d.Pop();
            Stake(d,62,275,raise,146,153,pull);
            Stake(d,224,271,raise,147,152,Pulse(u,3.15,3.26));
            if(pull>0){
                d.PushOpacity(pull);
                Line(d,hem,147,153,147,131);Line(d,rim,147,152,147,132);O(d,lemon,147,131,2.4,2.4);
                d.PushTransform(new TranslateTransform(148,133));
                d.PushTransform(new SkewTransform(0,calm?0:5*Math.Sin(5*u)));
                d.DrawGeometry(satin,metal,pennant);Star(d,7,6,3.4,0);
                d.Pop();d.Pop();d.Pop();
                d.PushOpacity(pull);
                O(d,shadow,63,277,22,4);
                Line(d,hem,65,277,65,221);Line(d,hem,65,223,49,223);Line(d,rim,65,224,49,224);
                d.PushOpacity(warm);O(d,groundLight,146,268,70,19);O(d,groundLight,48,262,32,12);d.Pop();
                Lantern(d,49,223,warm,calm?0:Math.Sin(10*u)*(1.8+10*(1-warm)));d.Pop();
            }
        }
        static readonly Geometry groundsheet=G("M0,0 L129,0 L192,20 L61,23 Z");
    }
}
