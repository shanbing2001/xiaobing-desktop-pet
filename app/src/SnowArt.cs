using System;
using System.Windows;
using System.Windows.Media;
namespace Xiaobing
{
    internal static class Trinket100
    {
        static readonly Brush milk=Brushes.AliceBlue,ink=PlayArt.Ink("#284F74"),aqua=PlayArt.Ink("#65DBDF"),
            blue=PlayArt.Ink("#537FDE"),honey=PlayArt.Ink("#FFC766"),rose=PlayArt.Ink("#F36D90"),toast=PlayArt.Ink("#BC8659"),
            mint=PlayArt.Ink("#4CBA8C"),lilac=PlayArt.Ink("#B8A2F3"),glass=PlayArt.Ink("#6DA4E8FF");
        static readonly Pen line=new Pen(ink,1.35),white=new Pen(Brushes.White,1.45),cord=new Pen(rose,1.6);
        static readonly Geometry feather=Geometry.Parse("M0,12 Q-18,-3 -6,-18 Q6,-14 3,-6 L0,-8 L4,-3 Q6,6 0,12Z");
        static readonly Geometry triangle=Geometry.Parse("M-13,9 L0,-16 L13,9 Z");
        static readonly Geometry star=Geometry.Parse("M0,-8 Q1,-1 7,0 Q1,1 0,8 Q-1,1 -7,0 Q-1,-1 0,-8Z");
        static void Dot(DrawingContext d,Brush b,double x,double y,double r,double h=0,bool edge=true){
            d.DrawEllipse(b,edge?line:null,new Point(x,y),r,h>0?h:r);
        }
        static void Box(DrawingContext d,Brush b,double x,double y,double w,double h){
            d.DrawRoundedRectangle(b,line,new Rect(x,y,w,h),3,3);
        }
        static void L(DrawingContext d,double x,double y,double a,double b,Pen p=null){d.DrawLine(p??line,new Point(x,y),new Point(a,b));}
        internal static void Draw(DrawingContext d,int i,double x,double y,long t,double scale=1){
            double pulse=Math.Sin(t*.014);
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(scale,scale));
            switch(i){
                case 1:
                    d.PushTransform(new RotateTransform(-19+6*pulse));Box(d,honey,-16,-8,32,7);
                    for(int j=0;j<7;j++)Box(d,milk,-14+4*j,-1,3,10);Dot(d,rose,-11,-4,2,2,false);d.Pop();break;
                case 2:
                    d.PushTransform(new RotateTransform(32*pulse));L(d,0,9,11,24);d.DrawGeometry(lilac,line,feather);L(d,0,11,-5,-14,white);Dot(d,honey,1,12,4);d.Pop();break;
                case 3:
                    L(d,6,5,21,11,cord);L(d,21,11,28,8,cord);d.PushTransform(new RotateTransform(t*.18));Dot(d,rose,0,0,13);
                    for(int j=-1;j<=1;j++){L(d,-10,6*j-3,10,6*j+3,white);L(d,6*j-3,10,6*j+3,-10,white);}d.Pop();break;
                case 4:
                    for(int j=0;j<4;j++){double z=((t+j*516)%2150)/2150.0;
                        d.PushOpacity(1-z*z);double q=Math.Sin(z*6+j)*15;Dot(d,glass,q,-z*64,9-j);Dot(d,milk,q-3,2-z*64,2,2,false);d.Pop();}
                    Dot(d,null,0,0,9);L(d,0,9,0,22);Box(d,aqua,-4,14,8,12);break;
                case 5:Dot(d,PlayArt.Ink("#58FF8276"),0,0,9+pulse,9+pulse,false);Dot(d,Brushes.Red,0,0,4,4,false);Dot(d,milk,-1,-1,1.5,1.5,false);break;
                case 6:
                    L(d,-11,-17,13,23);
                    for(int j=-1;j<=1;j++){Dot(d,rose,j*6,j*10,7,7);Dot(d,mint,j*6-1,j*10-6,5,2);Dot(d,milk,j*6-2,j*10-1,1,1,false);}break;
                case 7:
                    Dot(d,toast,0,6,11);Dot(d,honey,0,7,6,7,false);
                    foreach(int k in new[]{-1,1}){Dot(d,toast,9*k,-14,5);Dot(d,toast,k*9,14,5);}
                    Dot(d,toast,0,-6,13,11);Dot(d,ink,-5,-8,1.6);Dot(d,ink,5,-8,1.6);Dot(d,milk,0,-3,5,3,false);Dot(d,ink,0,-4,1.4);break;
                case 8:d.PushTransform(new RotateTransform(14*pulse));Dot(d,blue,0,0,18,7);Dot(d,aqua,0,-3,17,5);Dot(d,honey,0,-4,8,2,false);d.Pop();break;
                case 9:Dot(d,milk,0,0,12);Dot(d,glass,3,4,7,5,false);Dot(d,Brushes.White,-4,-4,4,3,false);break;
                case 10:
                    foreach(int k in new[]{1,-1}){double u=k*(.68+.33*pulse);Dot(d,lilac,10*u,-5,Math.Abs(9*u),9);Dot(d,rose,7*u,6,Math.Abs(6*u),6);L(d,0,0,k*6,-12);}
                    Dot(d,ink,0,0,2,7);break;
                case 11:Box(d,blue,-30,-19,60,38);Box(d,lilac,-27,-16,54,32);d.DrawGeometry(honey,null,star);break;
                case 12:Box(d,milk,-23,-15,46,30);L(d,-22,-14,0,3);L(d,22,-14,0,3);Dot(d,rose,0,3,5);break;
                case 13:Box(d,honey,-26,-16,52,32);Box(d,milk,-24,-17,22,30);Box(d,milk,2,-17,22,30);Dot(d,mint,-12,-7,5);L(d,6,-8,20,-8);L(d,6,-4,18,-4);break;
                case 14:Box(d,blue,-29,12,58,6);Dot(d,ink,-19,19,4);Dot(d,ink,19,19,4);
                    Box(d,rose,-23,-9,46,21);Box(d,milk,-24,-10,48,9);Box(d,honey,-3,-22,6,12);Dot(d,honey,0,-26,3,5);break;
                case 15:Box(d,blue,-20,-10,40,24);Box(d,ink,-9,-15,18,6);Dot(d,ink,0,2,10);Dot(d,aqua,0,2,7);Dot(d,milk,-2,-1,3,3,false);break;
                case 16:d.DrawGeometry(honey,line,triangle);Dot(d,rose,0,-16,4);Dot(d,blue,-3,1,2);Dot(d,blue,6,5,2);break;
                case 17:
                    L(d,-14,11,-29,0);L(d,-29,0,-33,-7);L(d,-29,0,-35,-1);
                    L(d,14,11,29,0);L(d,29,0,33,-7);L(d,29,0,35,-1);
                    var frost=new RadialGradientBrush(Colors.White,Color.FromRgb(181,220,249)){GradientOrigin=new Point(.32,.28),RadiusX=.73,RadiusY=.76};
                    Dot(d,frost,0,11,22);Dot(d,frost,0,-18,17);Dot(d,ink,-7,-20,2.6);Dot(d,ink,7,-20,2.6);
                    Dot(d,milk,-7.5,-21,1,1,false);Dot(d,milk,6.5,-21,1,1,false);
                    Dot(d,rose,-11,-15,3,1.2,false);Dot(d,rose,11,-15,3,1.2,false);Dot(d,honey,0,-16,4,2);
                    for(int k=-1;k<=1;k++)Dot(d,ink,k*3,-10-k*k,1,1,false);
                    Box(d,blue,-19,-6,38,7);Dot(d,blue,0,7,2);Dot(d,blue,0,16,2);break;
                case 18:Box(d,ink,-25,-10,50,25);Box(d,glass,-22,-7,44,19);L(d,-17,6,-6,0);L(d,-6,0,1,4);L(d,1,4,14,-4);Box(d,blue,-28,12,56,4);break;
                case 19:d.PushTransform(new RotateTransform(33));Box(d,glass,-4,-10,8,31);Dot(d,glass,0,-10,9);Box(d,milk,-4,-19,8,11);Dot(d,ink,0,16,2);d.Pop();break;
                case 20:Dot(d,null,-11,0,10);Dot(d,null,11,0,10);L(d,-1,0,1,0);break;
                case 21:d.DrawGeometry(honey,null,star);break;
                case 22:Box(d,milk,-23,-16,46,32);for(int j=0;j<11;j++)Dot(d,j%2==0?blue:rose,-17+j*3,Math.Sin(j*1.7)*8,2,2,false);break;
            }
            d.Pop();d.Pop();
        }
    }
}
