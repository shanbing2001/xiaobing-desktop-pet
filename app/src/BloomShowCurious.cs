using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal static partial class BloomShow
    {
        static readonly Geometry patch=Path("M-14,-8 Q-1,0 14,-8 A16,16 0 0 1 14,8 Q0,17 -14,8 A16,16 0 0 1 -14,-8 Z"),
            vane=Path("M0,0 Q-21,-7 -14,-25 L14,-25 Q11,-6 0,0 Z"),
            fold=Path("M0,0 Q-1,-15 -14,-25 Q-21,-7 0,0 Z"),
            glass=Path("M-6,-19 L-6,-6 -18,15 Q-21,22 -14,22 L14,22 Q21,22 18,15 L6,-6 6,-19 Z"),
            liquid=Path("M-9,4 Q-3,7 9,4 L16,16 Q18,20 13,20 L-13,20 Q-18,20 -16,16 Z"),
            reflection=Path("M-7,-2 Q-6,-7 -1,-7"),
            scope=Path("M-20,-6 L24,-12 24,12 -20,6 Z");
        static readonly Brush[] sails={peach,honey,pool,iris};
        static readonly Pen[] hoops={Stroke(honey,5),Stroke(pool,5),Stroke(iris,5)};
        static readonly Pen pole=Stroke(amber,5),leg=Stroke(midnight,5);
        static Point Toss(double phase){
            double x=96-64*Math.Cos(phase*Math.PI);
            return new Point(x,140-115*Arc(Frac(phase)));
        }
        static void Ball(DrawingContext d,double u){
            double t=3*u;
            for(int i=1;i<=8;i++){
                Point q=Toss(t-i*.038);
                Dot(d,i%2==0?white:gold,q.X,q.Y,4.1-.44*i);
            }
            Point a=Toss(t);
            At(d,a.X,a.Y,720*u);
            Dot(d,pool,0,0,16,dark);d.DrawGeometry(peach,thread,patch);
            Emblem(d,star,gold,0,3,.88,0,stitch);d.Pop();
            Dot(d,white,a.X-6,a.Y-10,2.9);
        }
        static void Spinner(DrawingContext d,double u){
            double k=Ease(.15,.49,u),y=87-25*k+4*Wave(u*3);
            Segment(d,pole,133,138,157,y);Segment(d,stitch,133,138,157,y);
            for(int i=0;i<6;i++){
                double t=Frac(u*2+.17*i);
                At(d,184-48*t,103-90*t+14*Wave(t+i*.38),270*t);
                Oval(d,specks[i],0,0,2,6);d.Pop();
            }
            At(d,157,y,36*u+1440*Ease(0,1,u));
            for(int i=0;i<4;i++){
                At(d,0,0,90*i);
                d.DrawGeometry(sails[i],thread,vane);
                d.PushOpacity(.34);d.DrawGeometry(midnight,null,fold);d.Pop();
                d.Pop();
            }
            Dot(d,honey,0,0,6,edge);Dot(d,white,-1,-1,2);d.Pop();
        }
        static Point Orbit(double t){
            return new Point(96-68*Math.Cos(Turn*t),97-70*Wave(t));
        }
        static void Rings(DrawingContext d,double u){
            for(int i=0;i<3;i++){
                double t=2*u+i/3.0;
                Point p=Orbit(t);
                for(int j=1;j<=4;j++){
                    Point a=Orbit(t-j*.019);Spark(d,j%2==0?cream:white,a.X,a.Y,.65-.11*j);
                }
                At(d,p.X,p.Y,t*360);
                double w=9+5*Wave(t+.15);
                Oval(d,null,0,0,w+2,16,hoops[i]);Oval(d,null,0,0,w+2,16,hair);
                Emblem(d,star,cream,0,-15,.74,0,edge);
                d.Pop();
            }
        }
        static Point Flight(double t,int i){
            double x=(i%2==0?29:160)+15*Wave(t*2+i*.27);
            double y=87+63*Wave(t+i*.22);
            return new Point(x,y);
        }
        static void Fireflies(DrawingContext d,double u){
            for(int i=0;i<5;i++){
                double t=u*(i>1?2:1);
                Point a=Flight(t,i);
                for(int j=1;j<6;j++){
                    Point q=Flight(t-j*.022,i);Dot(d,cream,q.X,q.Y,1.8-.23*j);
                }
                At(d,a.X,a.Y,18*Wave(t*2),i<2?1:.67);
                Dot(d,warmHalo,0,0,24+8*Wave(4*u+i*.2));
                for(int s=-1;s<=1;s+=2){
                    At(d,s*5,-5,s*(49+27*Wave(u*18+i*.2)));
                    Oval(d,silver,0,-2,4,8,hair);d.Pop();
                }
                Dot(d,honey,0,3,7,stitch);Dot(d,midnight,0,-3,5);
                Dot(d,cream,-2,-4,1);Dot(d,cream,2,-4,1);d.Pop();
            }
        }
        static void Flask(DrawingContext d,double u){
            double x=154+4*Wave(3*u),y=160+4*Wave(6*u);
            At(d,x,y,8*Wave(3*u));
            d.PushOpacity(.5);d.DrawGeometry(silver,null,glass);d.Pop();
            d.DrawGeometry(null,dark,glass);d.DrawGeometry(pool,null,liquid);
            Box(d,iris,-9,-22,18,5,2,dark);Dot(d,white,-7,15,2);Dot(d,white,2,10,3);
            d.Pop();
            for(int i=0;i<8;i++){
                double t=Frac(u*2+i*.137),xx=x+16*Wave(t+i*.2),yy=y-27-116*t;
                if(t>.64)xx-=Ease(.64,1,t)*119;
                At(d,xx,yy,0,(i%2==0?.89:1.29)*(.27+.76*Math.Sqrt(t)));
                if(t<.87){
                    d.PushOpacity(.54);Dot(d,i%2==0?iris:pool,0,0,10);d.Pop();
                    Dot(d,null,0,0,10,thread);d.DrawGeometry(null,glint,reflection);
                    Dot(d,white,4,5,1.4);
                } else {
                    for(int j=0;j<6;j++){
                        At(d,0,0,60*j);Dot(d,cream,12+46*(t-.87),0,12*(1-t));d.Pop();
                    }
                }
                d.Pop();
            }
        }
        static readonly int[] starX={12,32,68,91,134,165,182};
        static readonly int[] starY={77,41,16,35,9,31,63};
        static void Stars(DrawingContext d,double u){
            for(int i=0;i<7;i++){
                double x=starX[i],y=starY[i]+3*Wave(u*2+i*.19);
                double light=.37+.63*Ease(i*.112,i*.112+.10,u);
                d.PushOpacity(light);
                if(i>0)Segment(d,thread,starX[i-1],starY[i-1]+3*Wave(u*2+(i-1)*.19),x,y);
                Dot(d,warmHalo,x,y,13);Emblem(d,star,cream,x,y,.74+.15*Wave(u*4+i*.17),u*135);
                d.Pop();
            }
        }
        static void Telescope(DrawingContext d,double u){
            At(d,37,139);
            for(int i=-1;i<=1;i++){
                Segment(d,leg,0,0,i*21,i==0?43:48);Segment(d,stitch,0,0,i*21,i==0?43:48);
            }
            At(d,0,-8,-35-16*Wave(u*2));
            Box(d,gold,-30,-4,16,8,2,dark);d.DrawGeometry(iris,dark,scope);
            Box(d,honey,18,-13,7,26,2,dark);Box(d,honey,-19,-8,6,16,2,dark);
            Oval(d,pool,25,0,4,12,dark);Emblem(d,star,cream,4,0,.62);
            d.Pop();Dot(d,honey,0,0,6,dark);d.Pop();
            double k=Frac(2*u),x=177-161*k,y=13+52*k;
            At(d,x,y,-18);
            Segment(d,glint,0,0,29,0);Segment(d,stitch,10,5,18,5);
            Emblem(d,star,honey,0,0,1.04,370*u,stitch);d.Pop();
        }
    }
}
