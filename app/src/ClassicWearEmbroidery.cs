using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
namespace Xiaobing
{
    // Embroidered patches use the painted silhouettes as their coordinate
    // system. Geometry is cached, rather than parsing paths per video frame.
    internal static partial class ClassicEmbroidery
    {
        static readonly Dictionary<string,Geometry> shapes=new Dictionary<string,Geometry>();
        static readonly Dictionary<int,Brush> tints=new Dictionary<int,Brush>();
        static Color ColorOf(int n){return Color.FromRgb((byte)(n>>16),(byte)(n>>8),(byte)n);}
        static Brush B(int n)
        {
            Brush b;if(!tints.TryGetValue(n,out b)){
                b=new SolidColorBrush(ColorOf(n));b.Freeze();tints.Add(n,b);
            }
            return b;
        }
        static Brush Silk(int hi,int mid,int low)
        {
            var b=new LinearGradientBrush(ColorOf(hi),ColorOf(low),74);
            b.GradientStops.Add(new GradientStop(ColorOf(mid),.43));b.Freeze();return b;
        }
        static readonly Brush gold=Silk(0xFFFCD7,0xFFCF5B,0xB06427),ice=Silk(0xFFFFFF,0xEAF5FF,0x98B5D4),
            berry=Silk(0xFFC8BD,0xEE6566,0x912843),leaf=Silk(0xACEEC9,0x44BB86,0x177467),
            rose=Silk(0xFFF5F0,0xFFB5C4,0xC6608F),coffee=Silk(0xFECDA2,0x965637,0x612C1A),
            sky=Silk(0xA0FBFD,0x36B4E6,0x19509B),lavender=Silk(0xF1EAFF,0xCABCEA,0x9F7ED9),
            mint=Silk(0xA9E9DB,0x5AAB8E,0x236455),snow=B(0xFFFFFF);
        static Pen P(int rgb,double n=1){return new Pen(B(rgb),n){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};}
        static void Shape(DrawingContext d,string path,Brush color,int outline=-1,double w=1)
        {
            Geometry g;if(!shapes.TryGetValue(path,out g)){g=Geometry.Parse(path);g.Freeze();shapes.Add(path,g);}
            d.DrawGeometry(color,outline==-1?null:P(outline,w),g);
        }
        static void Dot(DrawingContext d,double x,double y,double w,double h,Brush b,int edge=-1)
        {d.DrawEllipse(b,edge==-1?null:P(edge),new Point(x,y),w,h);}
        static void At(DrawingContext d,double x,double y,double size=1,double angle=0){
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new RotateTransform(angle));
            d.PushTransform(new ScaleTransform(size,size));
        }
        static void End(DrawingContext d){d.Pop();d.Pop();d.Pop();}
        static void Star(DrawingContext d,double x,double y,double scale)
        {
            At(d,x,y,scale,-10);
            Shape(d,"M0,-11 L3,-4 11,-3 5,2 7,10 0,6 -7,10 -5,2 -11,-3 -3,-4Z",gold,0xAC6837);
            Shape(d,"M0,-10 L0,0 -10,-3 -3,-3Z",B(0xFFFBE1));End(d);
        }
        static void Flake(DrawingContext d,double s)
        {
            At(d,0,0,s);
            for(int i=0;i<6;i++){
                d.PushTransform(new RotateTransform(60*i));
                Shape(d,"M0,0 L0,-10 M-3,-8 L0,-5 3,-8",null,0xF4FEFF,1.65);d.Pop();
            }
            End(d);
        }
        internal static void Pendant(DrawingContext d,double x,double y,int k,double scale)
        {
            At(d,x,y,scale);
            Dot(d,0,-8,2.8,2.8,gold,0xAD5C25);
            if(k==1){Dot(d,0,0,9,9,sky,0xF4FEFF);Flake(d,.78);}
            if(k==2){
                Dot(d,0,0,9,9,gold,0xAD662B);Dot(d,-3,-4,2.1,1.8,snow);
                Shape(d,"M-8,1 Q0,4 8,1 M0,2 L0,8",null,0x794631,1.4);Dot(d,0,3,2,2,B(0x74412B));
            }
            if(k==3){Dot(d,0,0,8.6,8.6,B(0x6D4F8F),0xFFF1BE);Star(d,0,0,.91);}
            End(d);
        }
        internal static double Tilt(int c){return c==1?-8:c==2?-17:c==3?-5:c==4?3:c==5?-21:-4;}
        static void Flower(DrawingContext d,double x,double y,double s)
        {
            At(d,x,y,s,17);
            for(int i=0;i<5;i++){
                d.PushTransform(new RotateTransform(72*i));
                Shape(d,"M0,1 C-11,-5 -6,-16 0,-11 C6,-16 11,-5 0,1Z",rose,0xCA6080,.78);
                Shape(d,"M0,-1 L0,-7",null,0xFFFEEC,1);d.Pop();
            }
            Dot(d,0,0,3,3,gold);End(d);
        }
        static void Helix(DrawingContext d,double s)
        {
            At(d,0,0,s,19);
            Shape(d,"M-4,-10 C-4,-3 4,-4 4,0 C4,4 -4,3 -4,10",null,0xE0FEFF,2.1);
            Shape(d,"M4,-10 C4,-3 -4,-4 -4,0 C-4,4 4,3 4,10",null,0x82F4EE,2.1);
            Shape(d,"M-3,-8 L3,-8 M-3,0 L3,0 M-3,8 L3,8",null,0xF3D27A,1.3);End(d);
        }
        internal static void Paint(DrawingContext d,int theme,Sprites.ClassicFit a,int style)
        {
            bool cap=(style&3)==0;
            if(a.cut==4)Hood(d,a,theme);
            else if(!a.sleep){
                if(theme==19)a.HatTransform102(d);
                double hx=a.hx,hy=a.hy,size=a.side?.92:1;
                double roll=Tilt(a.pose)*.7+a.tilt;
                if(theme==19){
                    hx=a.pose==1?79:a.pose==2?68:60;
                    hy=a.pose==2?68:a.pose==1?57:54;
                    roll=Tilt(a.pose)*.7;
                }
                if(theme==24){hx=a.side?102:a.pose==2?79:a.pose==3?81:86;hy=a.pose==2?60:61;}
                if(theme==15 || theme==9)hy+=4;
                if(theme==26)hy+=3;
                if(theme==27)hy+=8;
                if(theme==28){hx+=a.pose==4?-2:2;hy+=1;}
                if(theme==13 && !cap){hx+=11;hy+=10;size*=.66;}
                At(d,hx,hy,size,roll);
                Crown(d,theme,cap);End(d);
                if(theme==19)Sprites.ClassicFit.PopHat102(d);
            }
            if(!a.sleep && theme==26 && (style&192)==0 && a.cover111<1)
            {
                if(a.cover111>0)a.CoverCompass111(d);
                double x,y,s;a.BagFit(d,0,out x,out y,out s);
                At(d,x,y,s,(a.side?-6:9)+a.bagAngle);
                Shape(d,"M-17,-7 Q-17,-20 1,-19 Q16,-18 17,-5 L16,16 Q-2,21 -17,16Z",coffee,0x7F481F);
                Shape(d,"M-17,-7 Q1,6 17,-7 L17,-11 Q0,-16 -17,-11Z",gold,0x754527);
                Dot(d,0,-5,3,3,gold,0x724B25);Shape(d,"M-12,4 L12,4 11,14 -11,14Z",coffee,0xFFDC9D);End(d);
                if(a.cover111>0)d.Pop();
            }
            if(a.hideNeck)return;
            At(d,a.cx,a.cy,a.side?.81:1,a.side?8:0);
            if(a.pose==0 || a.pose==2 || a.pose==4)Cloth(d,theme);
            if((style&0x30C)==0){
                d.PushTransform(new RotateTransform(a.drop,0,-8));
                double s=theme==18 && a.pose==2?.73:theme==25?.86:theme==18?.88:1;
                d.PushTransform(new ScaleTransform(s,s));Brooch(d,theme);d.Pop();d.Pop();
            }
            End(d);
        }
        static void Brooch(DrawingContext d,int t)
        {
            if(t==11 || t==14){Pendant(d,0,0,2,1.04);return;}
            if(t==13){Flower(d,0,0,1.03);return;}
            if(t==16){Pendant(d,0,0,3,1.1);return;}
            if(t==24 || t==28){Pendant(d,0,0,1,1.13);return;}
            if(t==9 || t==10 || t==17 || t==18){
                Dot(d,0,0,11,11,B(t==18?0x24244E:t==9?0x218885:0x144889),0xE9FEFF);
                if(t==9)Shape(d,"M-2,-7 L2,-7 2,-2 7,-2 7,2 2,2 2,7 -2,7 -2,2 -7,2 -7,-2 -2,-2Z",snow);
                else if(t==18){
                    Shape(d,"M-5,-5 H5 V5 H-5Z M-2,-2 H2 V2 H-2Z",B(0x73F9DF));
                    for(int i=0;i<4;i++){d.PushTransform(new RotateTransform(90*i));Shape(d,"M-2,-8 V-5 M2,-8 V-5",null,0x85FDF3,1.6);d.Pop();}
                }else Helix(d,.83);
            }
            if(t==15){Dot(d,0,0,10,10,coffee,0xFFEBB9);Shape(d,"M4,-9 C7,-1 -7,-2 -4,9",null,0xFFD599,1.6);}
            if(t==20){
                Shape(d,"M0,-4 Q-7,-11 -2,-13 Q2,-14 2,-5 Q5,-15 9,-10 Q9,-6 3,-4Z",leaf,0x3E8E67);
                Shape(d,"M-6,-6 Q2,-9 8,-2 Q6,4 -7,12 Q-11,11 -6,-6Z",Silk(0xFFD365,0xFC9726,0xDA4719),0xB3661E);
                Shape(d,"M-6,-2 L-2,0 M2,3 L5,3 M-7,5 L-4,6",null,0xB55324,1.1);
            }
            if(t==25){
                Shape(d,"M-14,-8 Q0,-8 0,-14 Q1,-8 14,-8 Q15,12 0,17 Q-15,12 -14,-8Z",ice,0x6E7286);
                Shape(d,"M-11,-5 Q-2,-5 0,-10 Q2,-5 11,-5 Q12,8 0,14 Q-12,8 -11,-5Z",berry,0xC88E4D);
                Star(d,0,0,.72);
            }
            if(t==26){
                Dot(d,0,0,10,10,gold,0x754B26);Dot(d,0,0,8,8,ice,0x754B26);
                Shape(d,"M-2,0 L5,-7 2,1Z",berry);Shape(d,"M-2,0 L-5,7 2,1Z",B(0x26434E));Dot(d,0,0,1.4,1.4,gold);
            }
        }
    }
}
