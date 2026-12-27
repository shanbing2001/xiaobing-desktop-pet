using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal static partial class BloomShow
    {
        static readonly Geometry handle=Path("M-8,-13 C-9,-31 9,-31 8,-13"),
            folded=Path("M-7,-12 Q-13,0 -7,12 M7,-12 Q13,0 7,12"),
            wing=Path("M0,0 Q-8,-15 -19,-12 Q-23,-10 -15,-4 Q-22,-4 -13,2 Q-18,6 0,7 Z"),
            flap=Path("M-18,-9 L-2,3 Q0,5 2,3 L18,-9"),seams=Path("M-18,10 L-5,0 M18,10 L5,0");
        static readonly Pen salmon=Stroke(red,8),yarn=Stroke(pink,5);
        static void Lantern(DrawingContext d,double u){
            double lift=Ease(.26,.84,u);
            double x=142+lift*17+6*Wave(u*2),y=150-96*lift+3*Wave(u*4);
            for(int i=0;i<9;i++){
                double p=Frac(u*3+i*.37);
                Spark(d,i%2==0?cream:gold,x+(14+11*p)*Wave(i*.25+p*.43),y-42*p+6,.15+.36*Arc(p));
            }
            At(d,x,y,11*Wave(2*u));
            Dot(d,warmHalo,0,0,42);
            Segment(d,edge,0,12,0,21);Dot(d,red,0,20,3);
            Segment(d,rose,0,22,0,27);Segment(d,rose,0,22,-2,27);Segment(d,rose,0,22,2,27);
            d.DrawGeometry(null,edge,handle);
            Oval(d,honey,0,0,15,16,edge);d.DrawGeometry(null,stitch,folded);
            Box(d,peach,-10,-15,20,5,2,edge);Box(d,peach,-10,10,20,5,2,edge);
            Emblem(d,heart,cream,0,.5,.62+.1*Wave(u*6));d.Pop();
        }
        static void Wrap(DrawingContext d,double u,bool top){
            double k=Ease(.05,.5,u),s=Wave(u*2);
            At(d,94,141-10*k+3*s,10*Wave(u));
            var loop=new StreamGeometry();
            using(var g=loop.Open()){
                double width=84-14*k;
                g.BeginFigure(new Point(-width,0),false,false);
                double bow=top?32-8*k:-37;
                g.BezierTo(new Point(-width,bow-12*s),new Point(width,bow+12*s),new Point(width,0),true,true);
            }
            loop.Freeze();d.DrawGeometry(null,salmon,loop);d.DrawGeometry(null,yarn,loop);
            if(top){
                double center=24-6*k;
                Emblem(d,heart,peach,0,center,1.04+.12*Wave(u*4),0,stitch);
                Dot(d,white,-4,center-4,1.9);
                for(int j=-2;j<=2;j++)if(j!=0)Dot(d,cream,19*j,center-1.16*j*j+s*j*1.9,1.6);
            }
            d.Pop();
            if(!top)return;
            for(int i=0;i<6;i++){
                double p=Frac(i*.173+u*1.6),x=(i%2==0?22:166)+8*Wave(.87*p+i*.35);
                d.PushOpacity(1-Ease(.72,1,p));
                Emblem(d,heart,i%3==0?pink:peach,x,138-120*p,.22+.55*Arc(p),18*Wave(i+p),stitch);
                d.Pop();
            }
        }
        static Point LetterPath(double u){
            double cross=Ease(.32,.79,u);
            return new Point(31+128*cross,124-90*Ease(.06,.39,u)+39*Ease(.67,.95,u)+4*Wave(u*4));
        }
        static void Letter(DrawingContext d,double u){
            for(int i=1;i<=9;i++){
                Point q=LetterPath(Math.Max(0,u-.022*i));Spark(d,i%2==0?cream:gold,q.X,q.Y,.57-.05*i);
            }
            Point a=LetterPath(u);
            At(d,a.X,a.Y,-10+18*Wave(2*u),.76+.24*Wave(.5*u));
            for(int i=-1;i<=1;i+=2){
                d.PushTransform(new ScaleTransform(i,1));
                Emblem(d,wing,white,-15,-5,1,24*Wave(8*u),sky);d.Pop();
            }
            Box(d,cream,-19,-11,38,23,3,edge);d.DrawGeometry(null,rose,seams);d.DrawGeometry(white,edge,flap);
            Emblem(d,heart,peach,0,3,.64);d.Pop();
        }
        static readonly Geometry twists=Path("M-7,0 L-18,-7 -16,-1 -19,5 -9,4 Z M7,0 L18,-7 16,-1 19,5 9,4 Z"),
            stripes=Path("M-8,-4 Q-3,-3 -4,8 M-2,-9 Q5,-3 3,9 M4,-8 Q9,-3 9,4"),
            trail=Path("M6,153 C54,13 138,13 188,153");
        static readonly Pen[] bands={Stroke(red,7),Stroke(gold,7),Stroke(mint,7),Stroke(blue,7),Stroke(violet,7)};
        static void Candy(DrawingContext d,double u){
            for(int i=0;i<4;i++){
                double t=Frac(u*3+i*.37),height=i<2?124:62;
                double x=(i%2==0?25:167)+(i<2?6:13)*Wave(t+i*.25);
                At(d,x,182-height*Arc(t),i%2==0?300*t:-300*t,i<2?1.08:.69);
                d.DrawGeometry(i<2?pink:mint,line,twists);
                Dot(d,i%2==0?peach:pool,0,0,10,line);d.DrawGeometry(null,glint,stripes);d.Pop();
            }
            for(int i=0;i<12;i++){
                double k=Frac(u*2+i*.61);
                At(d,(i%2==0?18:166)+Wave(i*.71+k*.5)*12,20+166*k,480*k);
                Box(d,specks[i%6],-2,-4,4,8,1);d.Pop();
            }
        }
        static void Fireworks(DrawingContext d,double u){
            for(int n=0;n<3;n++){
                double t=Frac(3*u+n*.29+.22);
                double x=n==0?30:n==1?158:95,y=n==2?28:n==1?54:43;
                if(t<.18){
                    double y0=y+88*(1-t/.18);
                    Segment(d,glint,x,y0,x,y0+23);Dot(d,warmHalo,x,y0,16);Dot(d,white,x,y0,3.6);
                    continue;
                }
                t=(t-.18)/.82;
                d.PushOpacity(1-Ease(.55,1,t));
                At(d,x,y+13*t*t);
                Dot(d,warmHalo,0,0,40-32*t);
                Emblem(d,star,cream,0,0,1.2-.98*t,105*t);
                double reach=4+(n==2?30:42)*Math.Sqrt(t);
                for(int i=0;i<12;i++){
                    At(d,0,0,30*i+n*9);
                    double r=i%2==0?reach:reach*.72;
                    Segment(d,i%2==0?brass:glint,r*.63,0,r,0);
                    Dot(d,specks[(n*2+i%2)%6],r+3,0,3.4-1.9*t);d.Pop();
                }
                d.Pop();d.Pop();
            }
        }
        static void Applause(DrawingContext d,double u){
            for(int i=0;i<8;i++){
                double t=Frac(u*3+.1*(i%4));
                double x=96+(i<4?-1:1)*(24+56*t);
                Emblem(d,star,specks[i%6],x,132-Arc(t)*(21+7*(i%4))+26*t,.21+.39*Arc(t),235*t);
            }
        }
        static void Rainbow(DrawingContext d,double u,bool top){
            double k=Ease(.1,.68,u);
            if(!top){
                At(d,0,25-52*k+6*Wave(2*u));
                for(int i=0;i<5;i++){
                    d.DrawGeometry(null,bands[i],trail);At(d,0,5.6);
                }
                for(int i=0;i<6;i++)d.Pop();
                return;
            }
            for(int i=0;i<9;i++){
                double t=Frac(4*u+i*.37);
                double x=i%2==0?2+35*t:165+19*t;
                double y=85+11*(i%7)+4*Wave(u*2);
                Segment(d,i%3==0?brass:glint,x,y,x+12*Arc(t),y-1.2);
            }
            for(int i=0;i<6;i++){
                double t=Frac(u*3+.161*i);
                double x=(i%2==0?80:116)+(i%2==0?-1:1)*58*t;
                d.PushOpacity(1-t);Dot(d,white,x,192-20*t,3+8*t);d.Pop();
            }
            Emblem(d,star,honey,17+157*k,119-98*Arc(k),1.16,375*u,thread);
        }
    }
}
