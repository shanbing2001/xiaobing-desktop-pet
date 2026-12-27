using System;
using System.Windows;
using System.Windows.Media;
namespace Xiaobing
{
    internal static partial class DressedProps
    {
        static readonly Brush ice104=PlayArt.Ink("#70DFFF"),lavender104=PlayArt.Ink("#C4A4F4"),
            brown104=PlayArt.Ink("#815045"),leaf104=PlayArt.Ink("#53996B"),cream104=PlayArt.Ink("#FFE9B2");
        static readonly Pen pin104=Stroke(white,1.3),rim104=Stroke(blue,1.25),mint104=Stroke(mint,1.9),
            petal104=Stroke(PlayArt.Ink("#C77391"),1),spark104=Stroke(cream104,1.6);
        static readonly Geometry glint104=Path("M0,-8 Q1,-1 6,0 Q1,1 0,8 Q-1,1 -6,0 Q-1,-1 0,-8Z"),
            petalShape104=Path("M0,6 Q-8,-4 -3,-6 L0,-4 Q6,-9 5,-3 Q5,2 0,6Z"),
            leafShape104=Path("M-9,3 Q-5,-9 10,-3 Q5,8 -9,3Z");
        static void Put104(DrawingContext d,double x,double y,double angle,double scale=1){
            d.PushTransform(new TranslateTransform(x,y));
            d.PushTransform(new RotateTransform(angle));d.PushTransform(new ScaleTransform(scale,scale));
        }
        static void End104(DrawingContext d){d.Pop();d.Pop();d.Pop();}
        static void Shine104(DrawingContext d,double x,double y,double size,Brush b,double angle=0){
            Put104(d,x,y,angle,size);d.DrawGeometry(b,pin104,glint104);End104(d);
        }
        static void Crystal104(DrawingContext d,double x,double y,double size,double angle){
            Put104(d,x,y,angle,size);
            for(int k=0;k<6;k++){
                d.PushTransform(new RotateTransform(k*60));
                Line(d,rim104,0,0,0,-13);Line(d,light,0,0,0,-11);
                Line(d,light,-3,-9,0,-6);Line(d,light,3,-9,0,-6);d.Pop();
            }
            Dot(d,ice104,0,0,3,pin104);End104(d);
        }
        static void Leaf104(DrawingContext d,double x,double y,double angle,Brush color){
            Put104(d,x,y,angle);d.DrawGeometry(color,Stroke(leaf104,1),leafShape104);
            Line(d,pin104,-8,3,5,-2);End104(d);
        }
        static void Bubble104(DrawingContext d,double x,double y,double r,Brush b){
            Dot(d,b,x,y,r,pin104);Dot(d,white,x-r*.29,y-r*.35,r*.25);
        }
        static void Keys104(DrawingContext d,double x,double y,double w){
            for(int j=0;j<5;j++)Box(d,j==((int)w)%5?white:mint,null,x+j*6,y-1.8*Math.Max(0,Math.Cos(j-w)),4,2.5,1);
        }
        // The palm centre follows the mobile sleeve. The effect is drawn
        // behind that sleeve so a held object never erases its paw pads.
        internal static void Signature104(DrawingContext d,int t,Sprites.ClassicFit fit,double index)
        {
            double s=index/47.0,k=OutfitScore104.Show(s);
            if(k<=.001)return;
            d.PushOpacity(k);
            double q=s*2*Math.PI,x=Math.Sin(q),y=Math.Cos(q),z=Math.Sin(2*q),b=Math.Cos(3*q);
            Point L=fit.pose==4?fit.Palm104(true):new Point(41,143);
            Point R=fit.pose==4?fit.Palm104(false):new Point(148,140);
            switch(t){
                case 1:
                    Put104(d,L.X-4,L.Y-16,-23+26*Math.Sin(3*q));
                    Box(d,frost,rim104,-5,-11,10,23,4);
                    Box(d,blue,null,-3,-1+1.5*b,6,10-1.5*b,2);
                    Box(d,mint,rim104,-7,-13,14,5,1);
                    Dot(d,white,1,3,1);End104(d);
                    for(int j=0;j<3;j++){
                        double f=(s*2+j/3.0)%1;
                        Bubble104(d,Math.Max(7,L.X-10+4*Math.Sin(7*f)),L.Y-31-21*f,1.3+2.1*(1-f),ice104);
                    }break;
                case 2:
                    Keys104(d,74,177,s*20);
                    Put104(d,155,118+3*b,0);
                    Box(d,navy,pin104,-15,-11,30,20,5);
                    Line(d,mint104,-9,-5,-4,-1);Line(d,mint104,-4,-1,-9,3);
                    if(z>-.5)Line(d,light,1,3,8,3);End104(d);break;
                case 3:
                    for(int j=0;j<3;j++)Shine104(d,36+12*j,65+10*j+6*x,.63+.21*Math.Sin(q*2+j),gold);
                    Shine104(d,64+8*z,154+11*z,.89,gold);break;
                case 4:
                    Put104(d,45,159,11+7*z);
                    Line(d,Stroke(leaf104,4),-2,32,2,-23);
                    for(int j=0;j<3;j++){
                        Line(d,Stroke(cream104,2),-3,j*17-16,4,j*17-16);
                        Leaf104(d,j%2==0?-6:7,j*17-22,j%2==0?36:-28,mint);
                    }End104(d);break;
                case 5:
                    Icon(d,5,28+9*Math.Cos(2*q),80+13*Math.Sin(2*q),28,35*z);
                    for(int j=0;j<3;j++)Dot(d,white,25+9*Math.Cos(2*q-j*.36),80+13*Math.Sin(2*q-j*.36),2-.4*j);break;
                case 6:
                    Put104(d,Math.Min(165,R.X+6*x),R.Y-27+5*z,-33+22*x);
                    var moonShape=Geometry.Combine(new EllipseGeometry(new Point(0,0),10,10),
                        new EllipseGeometry(new Point(4,-3),9,9),GeometryCombineMode.Exclude,null);
                    d.DrawGeometry(gold,spark104,moonShape);End104(d);
                    Shine104(d,159+8*y,66+17*x,.78,cream);break;
                case 7:
                    for(int j=0;j<3;j++)Bubble104(d,20+6*j+4*z,145+16*j+7*Math.Cos(2*q+j),3+j,ice104);
                    for(int j=-1;j<=1;j++)Line(d,spark104,96+13*j,197,96+13*j,195-6*(b+1)*.5);break;
                case 8:Crystal104(d,L.X,L.Y-26+4*z,1.1,48*x);Shine104(d,160,105-9*x,.87,ice104);break;
                case 9:
                    for(int j=0;j<3;j++){
                        double u=q*2+j*2.094;
                        Bubble104(d,25+10*Math.Cos(u),75+12*Math.Sin(u),j==0?8:4,j==0?mint:sky);
                    }break;
                case 10:
                    for(int j=0;j<7;j++){
                        double a=7*Math.Sin(q*2+j*.84),h=52+j*8;
                        Line(d,pin104,162-a,h,162+a,h);Dot(d,mint,162-a,h,2.8);Dot(d,blue,162+a,h,2.8);
                    }break;
                case 11:
                    for(int j=0;j<3;j++)Shine104(d,36-5*j,117-12*j+6*b,.72-.1*j,pink,j*11);break;
                case 12:
                    for(int j=-1;j<=1;j+=2){
                        double h=194+3*z*j;
                        for(int a=0;a<3;a++)Dot(d,cream104,96+j*(45+6*a),h-3*Math.Cos(a+b),2.4-a*.48);
                    }break;
                case 13:
                    for(int j=0;j<6;j++){
                        double f=(s+j*.227)%1;
                        Put104(d,(j%2==0?31:158)+9*Math.Cos(f*7+j),52+126*f,510*f,.77+.11*(j%3));
                        d.DrawGeometry(pink,petal104,petalShape104);End104(d);
                    }break;
                case 14:Heart(d,95+2*x,160+4*b,-6*x,.77+.14*z);break;
                case 15:
                    Put104(d,91,164,3*z);
                    d.DrawEllipse(null,Stroke(cream,4),new Point(13,-2),8,7);
                    Box(d,cream,Stroke(brown104,1.5),-15,-12,30,21,9);
                    d.DrawEllipse(brown104,null,new Point(0,-11),14,6);
                    Heart(d,0,-11,3*x,.24+.035*z);
                    for(int j=0;j<2;j++)Line(d,pin104,-6+j*11,-20,-7+j*11+3*z,-27-3*b);End104(d);break;
                case 16:
                    Put104(d,158+9*x,86+19*y,-20+24*z);Dot(d,lavender104,0,0,9,pin104);
                    d.DrawEllipse(null,Stroke(cream104,2.4),new Point(0,0),15,4);End104(d);
                    Shine104(d,30+7*z,89-14*x,.75,cream);break;
                case 17:
                    Put104(d,154,108,5*x);Box(d,navy,pin104,-21,-15,43,30,5);
                    for(int j=0;j<16;j++){
                        double h=2+15*Math.Pow(Math.Abs(Math.Cos(q*2-j*.28)),8);
                        Line(d,mint104,-16+j*2.1,9,-16+j*2.1,9-h);
                    }End104(d);break;
                case 18:
                    Put104(d,151+3*z,118+4*b,3*x);
                    Box(d,navy,pin104,-14,-13,28,26,5);
                    for(int j=0;j<4;j++)Box(d,ice104,null,-8+j*4,-5-(j+1)%3*2,3,10,1);
                    Box(d,ice104,null,-9,-2,17,9,2);
                    Line(d,mint104,-8,4,-12,-2);End104(d);Keys104(d,75,177,s*16);break;
                case 19:
                    for(int j=0;j<6;j++){
                        double f=(s+.163*j)%1;
                        Put104(d,(j%2==0?33:152)+9*Math.Sin(6*f+j),44+122*f,450*f);
                        Box(d,j%3==0?ice104:gold,null,-1.6,-4,3.2,8,1);End104(d);
                    }break;
                case 20:Icon(d,4,29,119+11*b,22,36*x);Heart(d,160,103+8*b,12,.42);break;
                case 21:Leaf104(d,150+19*x,146+19*y,98*z,honey);Leaf104(d,149+13*z,113+10*b,-90*x,berry);break;
                case 22:Icon(d,7,92+17*z,162-7*Math.Abs(z),38,18*z);break;
                case 23:
                    Bubble104(d,95+72*x,24+79*x*x,7,gold);
                    double trail=Math.Sin(q-.2);
                    Shine104(d,95+72*trail,24+79*trail*trail,.55,cream);
                    break;
                case 24:
                    for(int j=0;j<4;j++)Crystal104(d,(j%2==0?28:162)+5*Math.Cos(q+j),70+(j/2)*58+9*z,.49+.14*Math.Sin(j+2*q),120*x+j*21);
                    break;
                case 25:
                    Put104(d,Math.Min(168,R.X+12),R.Y-21,12+11*x);
                    Line(d,Stroke(brown104,4),0,19,0,-21);
                    d.DrawGeometry(berry,spark104,Path("M0,-22 L-21,-19 -14,-12 -21,-6 0,-8Z"));
                    Shine104(d,-7,-15,.51,gold);End104(d);break;
                case 26:
                    Put104(d,151,106,-24+82*z);
                    Dot(d,cream104,0,0,14,edge);Dot(d,white,0,0,11,rim104);
                    d.DrawGeometry(berry,null,Path("M-3,0 L0,-11 3,0Z"));d.DrawGeometry(navy,null,Path("M-3,0 L0,11 3,0Z"));Dot(d,gold,0,0,2.7);End104(d);break;
                case 27:
                    Put104(d,91+7*z,177-13*Math.Abs(b),4*x);
                    d.DrawEllipse(cream104,line,new Point(),18+3*b,11-2*b);
                    for(int j=-1;j<=1;j++)Line(d,pin104,j*7-2,-5,j*7+1,2);End104(d);break;
                case 28:
                    for(int j=0;j<3;j++){
                        var path=new StreamGeometry();
                        using(var ctx=path.Open()){
                            ctx.BeginFigure(new Point(18,94+j*5+5*x),false,false);
                            ctx.BezierTo(new Point(44,24+9*x),new Point(139,2+14*y),new Point(172,70+5*j+8*z),true,false);
                        }
                        d.DrawGeometry(null,Stroke(j==0?mint:j==1?lavender104:ice104,2.2),path);
                    }
                    Shine104(d,164,54+12*z,1,cream);break;
            }
            d.Pop();
        }
        // Little tongue centred just below the muzzle on the eight front views.
        static readonly int[,] muzzle104={{0,0},{91,110},{91,111},{94,122},{92,114},{97,115},{96,124},{97,111},{106,117}};
        internal static void Tongue104(DrawingContext d,Sprites.ClassicFit fit,int i){
            double s=Math.Sin(i*Math.PI/5);
            if(s<.05)return;
            Put104(d,muzzle104[fit.cut,0],muzzle104[fit.cut,1],fit.angle,.6+.4*s);
            d.DrawEllipse(pink,petal104,new Point(0,2*s),3.2,1.1+2.2*s);
            Line(d,Stroke(berry,.7),0,0,0,2*s);End104(d);
        }
    }
}
