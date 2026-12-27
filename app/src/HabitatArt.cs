using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    // Sized in the same 320 x 320 local system as the original furniture.
    internal static class HabitatArt
    {
        static Brush Ink(string c){var b=(Brush)new BrushConverter().ConvertFromString(c);b.Freeze();return b;}
        static Brush Wash(string c,string d)
        {
            var b=new LinearGradientBrush(((SolidColorBrush)Ink(c)).Color,((SolidColorBrush)Ink(d)).Color,90);b.Freeze();return b;
        }
        static readonly Brush edge=Ink("#89502F"),wood=Wash("#F6BB75","#B56939"),dark=Wash("#7B422B","#A96037"),
            gold=Wash("#FFF4A8","#EB963D"),rim=Wash("#FFE29A","#C07A3C"),cream=Wash("#FFFDF0","#FAD6A3"),
            glass=Wash("#B5F3F1","#267C91"),mint=Wash("#A4D9B4","#367968"),sea=Wash("#7BB6AF","#185966"),
           leaf=Wash("#B5D663","#3E8B49"),pink=Wash("#FFF7EB","#EE88AC"),red=Wash("#FFAB83","#C62B39"),
            violet=Wash("#E0CAFE","#8759CA"),shine=Ink("#82FFFFFF"),fish=Wash("#FFDD68","#F27627"),bubbles=Ink("#C9ECFFFF");
        static readonly Pen line=new Pen(edge,3),aqua=new Pen(sea,3),trim=new Pen(shine,3),water=new Pen(bubbles,2);
        static readonly Geometry tail=Geometry.Parse("M-13,1 Q-21,-10 -30,-11 L-27,0 -30,11 Q-20,9 -13,1Z");
        static readonly Geometry berry=Geometry.Parse("M-30,0 C-46,-30 -9,-30 0,-21 C18,-35 40,-20 30,0 Q0,64 -30,0Z");
        static readonly Geometry handle=Geometry.Parse("M0,0 C10,-42 58,-42 68,0");
        static HabitatArt(){line.Freeze();aqua.Freeze();trim.Freeze();water.Freeze();tail.Freeze();berry.Freeze();handle.Freeze();}
        static void Box(DrawingContext dc,Brush b,Pen p,double x,double y,double w,double h,double corner)
        {dc.DrawRoundedRectangle(b,p,new Rect(x,y,w,h),corner,corner);}
        static void Dot(DrawingContext dc,Brush b,double x,double y,double rx,double ry)
        {dc.DrawEllipse(b,null,new Point(x,y),rx,ry);}
        static void Flower(DrawingContext dc,double x,double y,Brush petals,double z)
        {
            dc.PushTransform(new TranslateTransform(x,y));dc.PushTransform(new ScaleTransform(z,z));
            for(int i=0;i<5;i++)
            {
                dc.PushTransform(new RotateTransform(i*72));Dot(dc,petals,0,-14,12,15);dc.Pop();
            }
            Dot(dc,gold,0,0,8,8);Dot(dc,cream,-3,-3,3,3);dc.Pop();dc.Pop();
        }
        static void Leaves(DrawingContext dc,double x,double y,double z,int angle)
        {
            dc.PushTransform(new RotateTransform(angle,x,y));
            Dot(dc,leaf,x,y,30*z,12*z);
            dc.DrawLine(trim,new Point(x-23*z,y),new Point(x+21*z,y));dc.Pop();
        }
        static void Sapling(DrawingContext dc,int kind,int stage)
        {
            var mid=new Point(160,204);
            for(int i=-1;i<=1;i++)
            {
                double a=160+i*(kind==1?91:72),b=38+Math.Abs(i)*36+(4-stage)*46;
                var pen=new Pen(kind==1?dark:mint,kind==1?11:6);
                dc.DrawLine(pen,mid,new Point(a,b));Leaves(dc,a-18,b+30,.8,34);Leaves(dc,a+22,b+21,.9,-22);
                if(stage<3)continue;
                if(kind==1)
                {
                    if(stage==3){Dot(dc,pink,a,b,12,15);continue;}
                    Flower(dc,a-28,b+14,pink,1);Flower(dc,a+28,b+4,pink,.91);Flower(dc,a,b,pink,1.25);
                    Flower(dc,a+5,b+34,pink,.84);
                }
                else if(kind==2)
                {
                    for(int j=0;j<3;j++)
                    {
                        var c=new Point(a+(j-1)*24,b+8+(j%2)*18);
                        dc.DrawLine(pen,mid,c);
                        for(int k=0;k<9;k++)Dot(dc,stage==4 || k<3?violet:leaf,c.X+(k%2==0?-4:4),c.Y-15+k*7,8,9);
                    }
                }
                else if(stage==3)Flower(dc,a,b,cream,.93);
                else
                {
                    dc.PushTransform(new TranslateTransform(a,b+27));
                    dc.DrawGeometry(red,new Pen(Ink("#AD4848"),2),berry);
                    Leaves(dc,-10,-20,.48,-15);Leaves(dc,10,-20,.48,18);
                    for(int j=-1;j<=1;j++)for(int k=0;k<2;k++)Dot(dc,cream,j*(15-k*4),-5+15*k,2.2,3.3);
                    dc.Pop();
                }
            }
            Leaves(dc,124,166,1.3,22);Leaves(dc,197,161,1.4,-23);
        }
        static void Grain(DrawingContext dc,double x,double y,double w,double h,int seed)
        {
            var clip=new RectangleGeometry(new Rect(x,y,w,h),5,5);
            dc.PushClip(clip);
            var random=new Random(seed);
            var light=new Pen(Ink("#45FFEEAD"),1.1);
            var deep=new Pen(Ink("#33804320"),1.05);
            for(int i=0;i<h*3;i++)
            {
                double left=x+w*random.NextDouble()-18,level=y+h*random.NextDouble();
                dc.DrawLine(i%4==0?light:deep,new Point(left,level),new Point(left+random.NextDouble()*56,level+random.NextDouble()*2));
            }
            dc.Pop();
        }
        static void Cabinet(DrawingContext dc)
        {
            for(int i=0;i<2;i++)Box(dc,dark,line,31+229*i,270,30,43,9);
            Box(dc,wood,line,20,200,280,89,10);
            for(int j=0;j<2;j++)
            {
                Box(dc,rim,line,29+j*135,218,126,60,6);
                Box(dc,wood,null,35+j*135,224,115,49,5);
                Grain(dc,35+j*135,224,115,49,2026+j);
                Dot(dc,Ink("#703C1C10"),133+54*j,252,10,10);
                dc.DrawEllipse(gold,line,new Point(133+54*j,247),8,9);
                Dot(dc,cream,131+54*j,244,3.5,3);
                Flower(dc,j==0?81:237,247,cream,.49);
            }
            Box(dc,rim,line,8,188,304,27,8);
            Grain(dc,8,188,304,27,305);
            Box(dc,cream,null,11,190,298,6,3);
            Box(dc,Ink("#3B592F1D"),null,21,197,278,8,4);
        }
        static void Tank(DrawingContext dc)
        {
            Cabinet(dc);
            Box(dc,glass,aqua,22,22,276,173,17);
            var shafts=Geometry.Parse("M73,30 L110,30 53,171 34,171 Z M125,30 L171,30 99,171 82,171 Z M241,30 L264,30 206,171 169,171 Z");
            dc.DrawGeometry(Wash("#55FFFFFF","#04FFFFFF"),null,shafts);
            for(int i=0;i<13;i++)
            {
                double x=48+(i%2==0?i*4:215-i*4);
                dc.PushTransform(new RotateTransform(i%3*16-15,x,144));Dot(dc,i%2==0?mint:sea,x,144,7,24+i%4*7);dc.Pop();
            }
            for(int i=0;i<11;i++)
            {
                int dx=i%2==0?34+i*6:276-i*6;
                Leaves(dc,dx,152-i*3,.48,i%3==0?38:-31);
            }
            for(int i=0;i<27;i++)
                Dot(dc,i%3==0?rim:i%3==1?cream:mint,35+(i*31)%247,171+(i*15)%12,12,7);
            Box(dc,shine,null,39,42,8,90,4);Box(dc,shine,null,270,46,14,55,7);
            Box(dc,sea,aqua,16,13,288,22,7);Box(dc,mint,null,22,16,278,6,2);
            Box(dc,sea,aqua,18,180,284,14,6);
        }
        static void Oven(DrawingContext dc)
        {
            Cabinet(dc);
            Box(dc,mint,aqua,33,30,244,161,24);
            Box(dc,cream,line,41,37,228,144,18);
            Box(dc,sea,aqua,55,67,145,98,16);Box(dc,dark,line,62,74,131,84,12);
            Box(dc,Wash("#4F302D","#AF633E"),null,68,79,118,71,9);
            var inner=new RadialGradientBrush(Color.FromArgb(220,252,188,81),Color.FromArgb(0,255,181,74));
            Dot(dc,inner,127,112,62,35);
            Box(dc,Ink("#FDE8AC"),null,81,86,93,3,2);
            for(int j=0;j<3;j++)
            {
                double x=93+j*35;
                Dot(dc,gold,x,122,17,20);
                for(int k=-1;k<=1;k++)Dot(dc,edge,x+k*7,120+k%2*7,3.3,4);
            }
            Box(dc,rim,null,70,138,112,7,2);
            Box(dc,wood,line,56,46,141,13,6);
            dc.DrawLine(trim,new Point(76,103),new Point(109,81));
            for(int i=0;i<2;i++)
            {
                Point p=new Point(235,78+58*i);
                dc.DrawEllipse(gold,line,p,21,23);
                dc.DrawLine(line,p,p+new Vector(7,-15));
                Dot(dc,cream,p.X-9,p.Y-8,5,4);
            }
            Box(dc,pink,null,101,15,108,20,10);
            for(int i=0;i<4;i++)Flower(dc,119+24*i,22,cream,.31);
            Box(dc,dark,line,207,153,93,32,8);
            dc.PushTransform(new TranslateTransform(219,154));dc.DrawGeometry(null,line,handle);dc.Pop();
            for(int k=0;k<4;k++)Dot(dc,k%2==1?red:fish,224+20*k,151,11,12);
            Leaves(dc,248,141,.68,7);
        }
        internal static void Swim(DrawingContext dc,Rect r,double t)
        {
            dc.PushTransform(new TranslateTransform(r.X,r.Y));dc.PushTransform(new ScaleTransform(r.Width/320,r.Height/320));
            for(int i=0;i<3;i++)
            {
                double phase=t*(.62-i*.09)+2.1*i;
                double x=160+92*Math.Sin(phase),y=65+i*34+11*Math.Sin(.95*t+3*i);
                dc.PushTransform(new TranslateTransform(x,y));
                dc.PushTransform(new ScaleTransform(Math.Cos(phase)<0?-1:1,1));
                var b=i==0?fish:i==1?cream:red;
                dc.DrawGeometry(b,null,tail);Dot(dc,b,0,0,21,13);Dot(dc,shine,1,-4,12,4);
                Dot(dc,edge,10,-2,4,4);Dot(dc,Brushes.White,11,-3,1.4,1.4);
                Dot(dc,gold,-7,7,8,5);dc.Pop();dc.Pop();
            }
            for(int i=0;i<11;i++)
            {
                double y=151-(t*24+31*i)%106;
                double x=(i%2==0?71:226)+6*Math.Sin(t+2*i)+i;
                dc.DrawEllipse(null,water,new Point(x,y),2+i%4,3+i%4);
            }
            dc.Pop();dc.Pop();
        }
        internal static BitmapSource Make(int index,BitmapSource basePot)
        {
            var drawing=new DrawingVisual();
            using(var dc=drawing.RenderOpen())
            {
                if(index==17)Tank(dc);
                else if(index==18)Oven(dc);
                else
                {
                    dc.DrawImage(basePot,new Rect(0,0,320,320));
                    Sapling(dc,(index-19)/3+1,(index-19)%3+2);
                }
            }
            var bmp=new RenderTargetBitmap(320,320,96,96,PixelFormats.Pbgra32);bmp.Render(drawing);bmp.Freeze();return bmp;
        }
    }
}
