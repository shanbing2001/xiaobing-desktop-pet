using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed partial class LinkWindow
    {
        sealed class BloomAir : FrameworkElement
        {
            readonly BloomRound game;
            readonly bool motion;
            static readonly Brush White=Ink("#FFFFFF"),Glint=Ink("#E7FFFFFF"),Shade=Ink("#33435779"),
                Deep=Ink("#294B70"),Cyan=Ink("#91EBF5"),Poppy=Ink("#E45867"),Honey=Ink("#FFD368"),
                Ring=Ink("#4C96D8"),Night=Ink("#334658"),Spike=Ink("#A43643"),Frost=Ink("#D2F1FF"),Track=Ink("#A7E8FAFF");
            static readonly Brush[] Dust={Ink("#EDD96184"),Ink("#DCFFFFFF"),Ink("#EFFFF4AD"),Ink("#EAFFAB52")};
            static readonly Pen Rim=new Pen(Ink("#C6FFFFFF"),2),Needle=new Pen(Deep,1.8),DarkLine=new Pen(Ink("#697795AB"),1.5);
            static readonly RadialGradientBrush Pearl=new RadialGradientBrush(Colors.White,Color.FromRgb(142,197,238)){
                GradientOrigin=new Point(.28,.25),Center=new Point(.35,.3),RadiusX=.7,RadiusY=.72};
            static readonly Geometry Diamond=Geometry.Parse("M 0,-8 Q 1,-1 6,0 Q 1,1 0,8 Q -1,1 -6,0 Q -1,-1 0,-8 Z");
            static readonly Geometry Pointed=Geometry.Parse("M -6,3 L 0,-29 L 6,3 Z");
            static readonly Geometry Leaf=Geometry.Parse("M -7,2 Q -4,-6 6,-3 Q 4,6 -7,2 Z");
            static readonly Geometry Flag=Geometry.Parse("M 0,0 Q 13,-4 26,1 Q 34,4 42,1 L 34,13 L 42,23 Q 32,26 22,22 Q 10,19 0,23 Z");
            internal BloomAir(BloomRound round,bool enabled)
            {
                game=round;motion=enabled;IsHitTestVisible=false;
                Width=694;Height=273;
            }
            static void Oval(DrawingContext d,Brush fill,double x,double y,double w,double h)
            {d.DrawEllipse(fill,null,new Point(x,y),w,h);}
            static void Dot(DrawingContext d,Brush fill,double x,double y,double size){Oval(d,fill,x,y,size,size);}
            static void Deco(DrawingContext d,Geometry shape,Brush color,double x,double y,double angle,double size)
            {
                var transform=Matrix.Identity;
                transform.Scale(size,size);transform.Rotate(angle);transform.Translate(x,y);
                d.PushTransform(new MatrixTransform(transform));
                d.DrawGeometry(color,null,shape);d.Pop();
            }
            protected override void OnRender(DrawingContext d)
            {
                double t=motion?game.Clock*.001:0;
                int k=game.Kind;
                for(int i=0;i<19;i++){
                    double x=(i*131.7+21*Math.Cos(t*.63+i)+32)%694;
                    double y=(i*71.1+t*(13+i%4*8))%292-9;
                    if(k==1)Dot(d,Dust[1],x,y,1.2+i%3*.65);
                    else Deco(d,k==2?Diamond:Leaf,Dust[k],x,y,t*36+i*31,.5+i%4*.12);
                }
                if(k==1)Ice(d,t);
                else if(k==3)Compass(d,t);
                double px=k==3?133:k==1?73:106,py=k==1?215:241;
                Oval(d,Shade,px,py,k==1?46:62,8);
                if(game.Solved){
                    double age=(game.Clock-game.PoseAt)*.001;
                    for(int i=0;i<10;i++){
                        double angle=i*Math.PI/5+t*.22;
                        double radius=80+Math.Sin(t*4+i)*6;
                        double x=px+Math.Cos(angle)*radius,y=py-80+Math.Sin(angle)*77;
                        Deco(d,Diamond,i%2==0?White:Honey,x,y,10+age*27,.85+.25*Math.Cos(t*4+i));
                    }
                }
            }
            void Ice(DrawingContext d,double t)
            {
                double cx=game.Target,cy=214,ball=game.Puck;
                d.DrawRoundedRectangle(Track,Rim,new Rect(120,170,562,85),37,37);
                for(int j=0;j<22;j++)
                {
                    double x=BloomRound.Start+j*22;
                    d.DrawLine(DarkLine,new Point(x,238),new Point(x,j%5==0?249:243));
                }
                Oval(d,Ring,cx,cy,50,32);Oval(d,White,cx,cy,38,24);
                Oval(d,Poppy,cx,cy,26,16.5);Oval(d,White,cx,cy,11,7);
                // The flag sits above the actual centre of the foreshortened target.
                d.DrawLine(Needle,new Point(cx,98),new Point(cx,171));
                Dot(d,Honey,cx,96,5);
                d.PushTransform(new TranslateTransform(cx,104));
                d.DrawGeometry(Poppy,null,Flag);
                Deco(d,Diamond,White,16,10,0,.88);d.Pop();
                if(game.Sliding)
                {
                    for(int i=1;i<10;i++)
                    {
                        double x=ball-i*9;
                        if(x>BloomRound.Start)Dot(d,i%3==0?White:Cyan,x,211+Math.Cos(i*6.7+t*16)*6,5-i*.4);
                    }
                }
                Oval(d,Shade,ball,cy,22,5);
                d.DrawEllipse(Pearl,Rim,new Point(ball,cy-19),20,20);
                d.PushTransform(new RotateTransform((ball-BloomRound.Start)*2.82,ball,cy-19));
                Dot(d,White,ball-8,cy-27,4);
                Dot(d,Frost,ball+11,cy-15,2.7);
                Dot(d,Glint,ball+3,cy-9,2.3);
                d.Pop();
            }
            void Compass(DrawingContext d,double t)
            {
                const double x=220,y=112;
                Dot(d,Shade,x,y+3,39);Dot(d,Night,x,y,39);Dot(d,Honey,x,y,36);
                Dot(d,White,x,y,33);
                for(int i=0;i<8;i++)
                {
                    double a=i*Math.PI/4;
                    Dot(d,i==0?Poppy:Deep,x+Math.Cos(a)*29,y+Math.Sin(a)*29,i%2==0?2.1:1.35);
                }
                double angle=game.Last<0||game.Solved?Math.Sin(t*1.4)*36:
                    Math.Atan2(game.Answer/4-game.Last/4,game.Answer%4-game.Last%4)*180/Math.PI+90;
                Deco(d,Pointed,Ring,x,y,angle+180,.88);
                Deco(d,Pointed,Spike,x,y,angle,.88);
                Dot(d,Deep,x,y,6);Dot(d,Honey,x,y,3);
            }
        }
    }
}
