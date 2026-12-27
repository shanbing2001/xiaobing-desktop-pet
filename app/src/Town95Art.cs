using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal static partial class TownProps
    {
        static readonly Brush caramel=Paint(0xD2814E),biscuit=Paint(0xFFCB82),milkfoam=Paint(0xFFF9ED),
            chocolate=Paint(0x81393C),rose=Paint(0xED6D8B),mint=Paint(0x8DE4C3),lilac=Paint(0x8A85D2),
            darkblue=Paint(0x305393),sea=Paint(0x238787),linen=Paint(0xFFDBAC);
        static readonly Pen stitch=Stroke(Paint(0xFFEFCE),1.1),thread=Stroke(Paint(0x3A80AB),1.1),
            glue=Stroke(Paint(0x458769),2),tip=Stroke(Paint(0x573C54),1.4),twig=Stroke(Paint(0x984E3A),3.2),
            starline=Stroke(Paint(0xB8E8FF),1.2);
        static readonly Brush soft=Shadow(0x251B31),cool=Shadow(0x203D72),wash=Shadow(0x1181B2);
        static readonly Geometry board=Shape("M-83,-8 Q-74,-4 -62,-4 L60,-4 Q72,-4 82,-9 Q86,-7 81,0 Q74,7 59,7 L-60,7 Q-79,7 -84,-3 Z"),
            towel=Shape("M-39,-24 Q2,-4 38,-24 Q49,-2 40,22 Q20,37 -35,31 Q-49,20 -39,-24Z"),
            bag=Shape("M-61,-21 Q0,-1 59,-21 Q68,16 46,25 Q2,35 -45,23 Q-63,16 -61,-21Z"),
            wing=Shape("M0,-3 C-11,-27 -27,-13 -12,-1 C-24,12 -4,17 0,3Z"),
            drizzle=Shape("M0,-6 Q6,4 0,5 Q-6,4 0,-6Z"),
            creamSwirl=Shape("M-15,0 C-21,-7 -7,-8 -8,-11 Q-10,-15 -4,-15 Q4,-14 1,-20 Q9,-18 8,-11 Q15,-10 13,-6 Q20,-1 10,3 Q0,5 -15,0Z");
        static RadialGradientBrush Shadow(uint rgb)
        {
            var b=new RadialGradientBrush(Color.FromArgb(128,(byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb),
                Color.FromArgb(0,(byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb));
            b.Freeze();return b;
        }
        internal static void Ground(DrawingContext d,double x,double floor,double h,int zone)
        {
            Brush tint=zone==4?cool:soft;
            d.PushOpacity(.87*Math.Max(.18,1-h/45));
            d.DrawEllipse(tint,null,new Point(x+7,floor+1),86,14);
            d.DrawEllipse(tint,null,new Point(x+6,floor-1),46,7);
            d.Pop();
        }
        internal static void Board(DrawingContext d,double x,double y,double tilt)
        {
            d.DrawEllipse(cool,null,new Point(x,y+8),93,11);
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new RotateTransform(tilt));
            d.DrawGeometry(rose,edge,board);
            Line(d,stitch,-67,2,64,2);
            for(int i=-1;i<=1;i+=2){Line(d,milk,i*46,-3,i*40,5);Line(d,milk,i*52,-3,i*46,5);Spark(d,i*65,1,.45);}
            d.Pop();d.Pop();
        }
        static readonly Brush snowPrint111=Paint(0x7595BC);
        internal static void Footprint(DrawingContext d,double x,double y,double turn,double opacity,bool sand=false)
        {
            d.PushOpacity(opacity*.85);
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(1,.71));
            d.PushTransform(new RotateTransform(turn));
            for(int j=1;j>=0;j--){
                d.PushTransform(new TranslateTransform(j,0));
                Brush shade=j==1?snow:sand?brown:snowPrint111;
                d.DrawEllipse(shade,null,new Point(0,2.6),4.1,3.5);
                Dot(d,shade,0,-3.6,1.8);Dot(d,shade,-4,-2.1,1.6);Dot(d,shade,4,-2.1,1.6);
                d.Pop();
            }
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
        internal static void Butterfly(DrawingContext d,double x,double y,double u)
        {
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new RotateTransform(20*Math.Sin(u*7.5)));
            for(int j=-1;j<=1;j+=2){
                d.PushTransform(new ScaleTransform(j*(.67+.32*Math.Cos(u*19)),1));
                d.DrawGeometry(gold,edge,wing);Dot(d,rose,-10,-7,5);Dot(d,milkfoam,-13,-10,2);Dot(d,coral,-8,5,4);Dot(d,snow,-4,4,1.5);
                Line(d,tip,0,-3,-5,-12);d.Pop();
            }
            d.DrawEllipse(ink,null,new Point(),2,6);d.Pop();d.Pop();
        }
        internal static void Bubbles(DrawingContext d,double x,double y,double u)
        {
            for(int j=0;j<10;j++){
                double p=((u*.33+j*.11)%1),r=5+8*(j%3)*.5+7*p;
                double xx=x+64*Math.Sin(p*2.1)+p*(j%2==0?41:-39),yy=y-157*p;
                d.PushOpacity(Math.Min(1,Math.Min(p*8,(1-p)*9)));
                d.PushOpacity(.26);Dot(d,j%2==0?ice:mint,xx,yy,r);d.Pop();
                Dot(d,null,xx,yy,r,starline);Dot(d,snow,xx-r*.42,yy-r*.51,r*.18);
                Dot(d,cream,xx+r*.45,yy+r*.56,r*.09);
                if(j%3==1)Dot(d,null,xx+1,yy-3,r*.45,stitch);
                d.Pop();
            }
        }
        internal static void Splash(DrawingContext d,double x,double y,double u)
        {
            for(int i=0;i<18;i++){
                double p=(u*1.65+.053*i)%1;int side=i%2==0?-1:1;
                d.PushOpacity(Math.Sin(p*Math.PI));
                d.PushTransform(new TranslateTransform(x+side*(31+p*(50+6*(i%7))),y-18-(60+15*(i%5))*p+114*p*p));
                d.PushTransform(new RotateTransform(-side*(53+p*65)));
                d.DrawGeometry(ice,rim,drizzle);Dot(d,snow,-1.4,1,.8);d.Pop();d.Pop();d.Pop();
            }
        }
        static void Daisy(DrawingContext d,double x,double y,double size,Brush tint)
        {
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(size,size));
            for(int i=0;i<6;i++){
                d.PushTransform(new RotateTransform(i*60));
                d.DrawEllipse(tint,null,new Point(0,-6),4.7,6);d.Pop();
            }
            Dot(d,gold,0,0,4);Dot(d,cream,-1,-1,1.4);d.Pop();d.Pop();
        }
        internal static void Meadow(DrawingContext d,double x,double y,double u,bool front)
        {
            if(!front){
                d.PushOpacity(.77);d.DrawEllipse(leaf,null,new Point(x,y),114,19);d.Pop();
            }
            for(int i=0;i<14;i++){
                double k=-104+i*16,l=front?12+3*Math.Sin(i*2):2;
                if(front && Math.Abs(k)<40)continue;
                double to=x+k+4*Math.Sin(i*.6+u*3),h=y+l-11-(i%4)*4;
                Line(d,glue,x+k,y+l,to,h);
                d.DrawEllipse(mint,null,new Point(x+k-3,y+l-5),6,2.5);
                if(i%3!=1)Daisy(d,to,h,.46+i%3*.1,i%2==0?pink:snow);
            }
        }
        static readonly Point[] stars95={new Point(218,51),new Point(243,40),new Point(272,45),
            new Point(302,38),new Point(324,66),new Point(361,56),new Point(366,29),new Point(302,38)};
        internal static void Constellation(DrawingContext d,double u)
        {
            for(int i=0;i<stars95.Length;i++){
                double p=Town95.Smooth(u*2.8-i);
                if(p<=0)break;
                if(i>0)d.DrawLine(starline,stars95[i-1],stars95[i-1]+p*(stars95[i]-stars95[i-1]));
                if(i<stars95.Length-1)Spark(d,stars95[i].X,stars95[i].Y,p*(.56+.14*Math.Sin(u*6-i)));
            }
        }
        internal static void MeteorRain(DrawingContext d,double u)
        {
            // These trails exist only for the wish sequence. The normal outdoor panorama stays clean.
            for(int i=0;i<22;i++){
                double age=u-.32*i;if(age<0 || age>1.52)continue;
                double p=age/1.52,xx=221+(i*131)%337-199*p,yy=4+i%5*9+81*p;
                d.PushOpacity(Math.Sin(p*Math.PI));
                for(int j=0;j<8;j++){
                    d.PushOpacity(1-j/8.0);Line(d,i%2==0?golden:starline,xx+j*10,yy-4*j,xx+j*10+10,yy-4*(j+1));d.Pop();
                }
                Spark(d,xx,yy,.84);d.Pop();
            }
        }
        internal static void WishPoint(DrawingContext d,Point p,double u)
        {
            double q=Town95.Smooth(u*.72),x=p.X+(274-p.X)*q,y=p.Y+(51-p.Y)*q;
            d.DrawEllipse(wash,null,new Point(x,y),27,27);
            Spark(d,x,y,1.6+.2*Math.Sin(4*u));
            if(q<1)for(int j=0;j<8;j++){
                double a=j*Math.PI*.25;
                Dot(d,gold,x+q*35*Math.Cos(a),y+q*35*Math.Sin(a),2*(1-q));
            }
        }
    }
}
