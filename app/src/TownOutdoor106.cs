using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // All animation is a function of the scene clock. Sampling a postcard, skipping
    // frames or interrupting a route never leaves particles in the next activity.
    internal static class TownOutdoor106
    {
        const double Turn = 2 * Math.PI;
        static readonly Dictionary<int,Brush> fills = new Dictionary<int,Brush>();
        static readonly Dictionary<long,Pen> lines = new Dictionary<long,Pen>();
        static readonly Dictionary<string,Geometry> shapes = new Dictionary<string,Geometry>();
        static Color RGB(int c) { return Color.FromRgb((byte)(c>>16),(byte)(c>>8),(byte)c); }
        static Brush Ink(int c)
        {
            Brush b;
            if(!fills.TryGetValue(c,out b)){
                b=new SolidColorBrush(RGB(c)); b.Freeze(); fills.Add(c,b);
            }
            return b;
        }
        static Pen Line(int c,double w)
        {
            long k=((long)c<<12)+(int)(100*w);
            Pen p;
            if(!lines.TryGetValue(k,out p)){
                p=new Pen(Ink(c),w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
                p.Freeze(); lines.Add(k,p);
            }
            return p;
        }
        // Only fixed path literals and palette entries enter the caches.
        static void Shape(DrawingContext d,Brush b,Pen p,string path)
        {
            Geometry g;
            if(!shapes.TryGetValue(path,out g)){
                g=Geometry.Parse(path); g.Freeze(); shapes.Add(path,g);
            }
            d.DrawGeometry(b,p,g);
        }
        static Brush Graded(int a,int b,int c,bool ball=false)
        {
            GradientBrush g;
            if(ball)g=new RadialGradientBrush{GradientOrigin=new Point(.29,.18),RadiusX=.61,RadiusY=.62};
            else g=new LinearGradientBrush{StartPoint=new Point(.5,0),EndPoint=new Point(.5,1)};
            g.GradientStops.Add(new GradientStop(RGB(a),0));
            g.GradientStops.Add(new GradientStop(RGB(b),.63));
            g.GradientStops.Add(new GradientStop(RGB(c),1));
            g.Freeze(); return g;
        }
        static Brush Soft(int c,byte opacity)
        {
            Color a=RGB(c);a.A=opacity;
            Color b=a;b.A=0;
            var g=new RadialGradientBrush(a,b);
            g.Freeze(); return g;
        }
        static readonly Brush gold=Soft(0xffe887,202),shade=Soft(0x365246,144),iceShadow=Soft(0x416596,148);
        static readonly Brush ice=Graded(0xffffff,0xe2f6ff,0x9ec8eb,true),knit=Graded(0x99ecff,0x4397d3,0x3468ab);
        static readonly Brush rose=Graded(0xffefd4,0xffadad,0xf76b88),toast=Graded(0xffdc8b,0xe99e49,0xad5a37);
        static readonly Brush grass=Graded(0xc2ed66,0x75bd55,0x4f994c),grassGlow=Soft(0x92cf49,210);
        static readonly Brush lemon=Graded(0xfffbab,0xffcb49,0xf47a38),azure=Graded(0xd6fff2,0x58e9ed,0x4184db);
        static readonly Brush blueGlow=Soft(0x9cffff,200);
        static void Oval(DrawingContext d,Brush fill,double x,double y,double rx,double ry,Pen edge=null)
        {d.DrawEllipse(fill,edge,new Point(x,y),rx,ry);}
        static void Put(DrawingContext d,double x,double y,double angle=0,double sx=1,double sy=1)
        {
            var m=Matrix.Identity; m.Scale(sx,sy); m.Rotate(angle); m.Translate(x,y);
            d.PushTransform(new MatrixTransform(m));
        }
        static double S(double v){return Town95.Smooth(v);}
        static void Star(DrawingContext d,double x,double y,double size,Brush glow)
        {
            if(size<.55)return;
            Oval(d,glow,x,y,size*3,size*3);
            Put(d,x,y,0,size,size);
            Shape(d,Brushes.White,null,"M0,-1.3 Q.08,-.09 1,0 Q.08,.09 0,1.3 Q-.08,.09 -1,0 Q-.08,-.09 0,-1.3 Z");d.Pop();
        }
        static void Blossom(DrawingContext d,double x,double y,double z,double angle,bool blush)
        {
            Put(d,x,y,angle,z,z);
            Shape(d,blush?rose:Brushes.FloralWhite,Line(blush?0xe37976:0xeab768,.6),
                "M-2,-2 C-6,-10 6,-10 2,-2 C10,-6 10,5 3,1 C8,8 -3,10 0,3 C-2,10 -9,5 -3,1 C-10,3 -9,-7 -2,-2 Z");
            Oval(d,Ink(0xffbb38),0,0,2.6,2.6);Oval(d,Ink(0xffef8b),-.6,-.7,1.45,1.25);d.Pop();
        }
        static void Picnic(DrawingContext d,double x,double y,double u)
        {
            Oval(d,shade,x+6,y+3,182,37);
            Put(d,x,y);
            const string rug="M-109,-22 Q-105,-26 -96,-26 L107,-26 Q118,-26 123,-21 L161,18 Q166,25 154,25 L-141,25 Q-156,25 -148,17 Z";
            Shape(d,Ink(0xfff6dd),Line(0xd46855,1.8),rug);
            d.PushClip(shapes[rug]);
            d.PushOpacity(.48);
            for(int i=-6;i<=6;i++)d.DrawLine(Line(0xf76755,10),new Point(18*i,-31),new Point(27*i,30));
            d.Pop();
            d.PushOpacity(.42);
            for(int i=0;i<5;i++)d.DrawRectangle(Ink(0xf84c4c),null,new Rect(-154,-23+i*11,318,5.5));
            d.Pop();d.Pop();
            Shape(d,null,Line(0xfffae4,1.5),"M-142,20 L155,20 M-140,17 L-103,-20 M118,-20 L154,17");
            for(int i=0;i<30;i++){
                double tx=-138+i*10;
                d.DrawLine(Line(i%2==0?0xe9705d:0xfff6df,2),new Point(tx,25),new Point(tx+1.7*Math.Sin(u*3+i*.63),28));
            }
            d.Pop();
        }
        static void Basket(DrawingContext d,double x,double y,double u)
        {
            Put(d,x+102,y+6);
            Oval(d,shade,0,0,46,10);
            const string arc="M-25,-26 C-25,-81 21,-81 24,-26";
            Shape(d,null,Line(0x985330,6),arc);Shape(d,null,Line(0xf8bf63,3.4),arc);
            Oval(d,Ink(0x9f5134),0,-28,34,7,Line(0xffda78,2));
            Put(d,13,-48,26);
            Shape(d,toast,Line(0xae6435,1.4),"M-9,21 L-8,-10 C-7,-26 9,-25 9,-10 L9,21 Z");
            Shape(d,null,Line(0xffedb3,3),"M-6,-11 L0,-7 M-7,-3 L-.5,1 M-8,5 L-1,9");d.Pop();
            for(int i=0;i<3;i++){
                double cx=-21+12*i,cy=i==1?-45:-38;
                Oval(d,Ink(0xe94e42),cx,cy,8.5,9,Line(0xb8413a,1));
                Oval(d,Ink(0xffad7c),cx-3,cy-3,2,2);
                Oval(d,Ink(0x70a639),cx+1,cy-8,5,2.5);
            }
            Shape(d,toast,Line(0x985330,2),"M-33,-27 Q-32,-12 -25,-3 Q0,3 25,-3 Q32,-12 33,-27 Z");
            Shape(d,null,Line(0xad6335,2.2),"M-28,-11 Q0,-6 28,-11 M-31,-18 Q0,-13 31,-18");
            for(int k=-2;k<=2;k++)d.DrawLine(Line(0xffd078,2.7),new Point(k*12,-24),new Point(k*10,-5));
            Shape(d,Ink(0xfff2d5),Line(0xbf633e,1.4),"M-34,-31 Q0,-27 34,-31 L33,-24 Q28,-15 22,-23 Q14,-16 8,-23 Q0,-16 -8,-23 Q-14,-16 -22,-23 Q-28,-15 -33,-24 Z");
            Shape(d,null,Line(0xf58c6b,2),"M-32,-28 Q0,-24 32,-28");
            Blossom(d,-19,-24,1.12,8*Math.Sin(u*3),true);
            d.Pop();
        }
        static void Lawn(DrawingContext d,double x,double y,double u,bool front)
        {
            if(!front)Oval(d,grassGlow,x,y-2,177,37);
            int count=front?27:34;
            for(int k=0;k<count;k++){
                double px=x-132+k*264.0/(count-1),q=(px-x)/132;
                double py=y+(front?14:-15)*(1-q*q)+Math.Sin(k*11)*4;
                double h=.52+(k*71%13)*.044;
                if(front && Math.Abs(q)<.42)h*=.48;
                double bend=8*Math.Sin(3*u+.022*px)+4*Math.Sin(k*41);
                Put(d,px,py,bend,h,h);
                Shape(d,k%3==0?Ink(0x6cac41):grass,null,"M-5,0 Q-9,-11 -13,-12 Q-3,-9 -2,-4 Q-4,-17 1,-20 L2,-6 Q6,-15 13,-16 Q8,-12 6,0 Q0,3 -5,0Z");
                if(k%4==1 && Math.Abs(q)>.35){
                    Shape(d,null,Line(0x638e48,1.4),"M0,0 Q-4,-10 3,-22");
                    Blossom(d,3,-21,1.08,bend*1.4,k%3==0);
                }
                d.Pop();
            }
        }
        static void Drift(DrawingContext d,int id,double t,bool calm)
        {
            d.PushOpacity(.82);
            for(int k=0;k<(calm?5:13);k++){
                double v=t*(.16+.017*(k%4))+k*.618;
                double p=v-Math.Floor(v);
                double x=37+(k*157)%416+44*p+12*Math.Sin(k+4*t),y=270-152*p+11*Math.Sin(4*p+k);
                if(id==11){x+=21*Math.Sin(2.8*t-3*p); y=60+237*p;}
                double s=Math.Sin(p*Math.PI);
                if(id==11 || k%3==0){
                    Put(d,x,y,100*Math.Sin(2*t+k)+42,s*(.6+.34*Math.Cos(t*4+k)),s);
                    Shape(d,k%2==0?rose:grass,null,"M-7,0 Q1,-8 7,0 Q-2,6 -7,0 Z");
                    Shape(d,null,Line(0xfff4c4,.75),"M-6,0 Q1,-2 3,0");d.Pop();
                }else Star(d,x,y,s*3.7,gold);
            }
            d.Pop();
        }
        static Point Flight(int id,double u,double phase,double scale)
        {
            double q=Turn*u/phase;
            double x=TownStep105.Chase(id,u+phase*.076,phase,scale).X;
            x+=(32+28*scale)*Math.Cos(q)+11*scale*Math.Sin(3*q);
            double y=95+scale*(34*Math.Sin(2*q+.5)-11*Math.Cos(5*q));
            return new Point(x,y);
        }
        static void Butterfly(DrawingContext d,int id,double u,double phase,bool calm)
        {
            bool blue=id==27;
            Brush glow=blue?blueGlow:gold;
            double scale=calm?.43:1;
            for(int k=1;k<=(calm?4:10);k++){
                double t=u-k*.052;
                if(t<0)break;
                var p=Flight(id,t,phase,scale);
                double z=(1-k*.09)*2;
                Oval(d,glow,p.X,p.Y+k*1.8,z*3,z*3);
                Oval(d,Ink(0xfffbe1),p.X,p.Y+k*1.8,z,z);
            }
            var a=Flight(id,u,phase,scale);
            double q=Turn*u/phase;
            Oval(d,glow,a.X,a.Y,43,37);
            Put(d,a.X,a.Y,28*Math.Cos(q)+8*Math.Sin(3*q));
            double width=.66+.34*Math.Cos(u*(calm?8:23));
            Pen rim=Line(blue?0x284b81:0x954632,1.7);
            for(int i=-1;i<=1;i+=2){
                Put(d,0,0,0,i*width,1);
                Shape(d,blue?azure:lemon,rim,"M1,2 Q20,-5 14,8 C11,15 4,13 1,4 Z");
                Shape(d,blue?azure:lemon,rim,"M.5,1 C0,-11 17,-23 20,-14 C23,-5 15,4 1,3 Z");
                Shape(d,null,Line(blue?0x4491bf:0xe58336,1),"M2,2 Q7,-7 18,-13 M3,2 Q12,-3 18,-4 M4,4 L10,10");
                Oval(d,Brushes.White,15,-12,2.5,2.9);Oval(d,Brushes.White,16,-7,1.4,1.4);
                Shape(d,null,Line(0x654233,1.5),"M0,-3 Q1,-10 6,-10");d.Pop();
            }
            Oval(d,Ink(0x553850),0,1,2.3,7);d.Pop();
        }
        static void Fragrance(DrawingContext d,double x,double y,double t)
        {
            for(int j=0;j<4;j++){
                double q=(t*.53+j*.25)%1;
                double r=Math.Sin(Math.PI*q);
                double px=x-22-79*q+12*Math.Sin(9*q),py=y-66-82*q+12*Math.Sin(6*q);
                d.PushOpacity(r*.9);
                if(j%2==0)Blossom(d,px,py,.9*r,180*q,true);
                else Star(d,px,py,5*r,gold);
                d.Pop();
            }
        }
        static void SwingPetals(DrawingContext d,double x,double y,double t,bool calm)
        {
            for(int k=0;k<(calm?3:6);k++){
                double a=t*1.94+k*2.4;
                double s=.82+.18*Math.Sin(2*a);
                double px=x+(k%2==0?1:-1)*(85+18*Math.Cos(a));
                double py=y-59+44*Math.Sin(a*.78);
                Put(d,px,py,65*Math.Cos(a),s,1.1-.45*Math.Sin(a));
                Shape(d,k%2==0?rose:Ink(0xffefaf),Line(0xe39673,.6),"M-7,0 Q-2,-6 6,-2 L5,0 7,1 Q1,7 -7,0 Z");
                d.Pop();
            }
        }
        static void Snow(DrawingContext d,double x,double y,double r)
        {
            if(r<.1)return;
            Oval(d,ice,x,y,r,r,r>6?Line(0x709fc5,1.4):null);
            if(r>5)Oval(d,Brushes.White,x-r*.38,y-r*.51,r*.25,r*.15);
        }
        // Snow emitted at each past contact keeps its original direction when
        // the rider reverses. Reconstruct the same motion as DawnScene / Town95.
        static Point Track(bool pair,double t,double phase,double scale)
        {
            double a=scale*S(Math.Min(t/.36,(phase-t)/.60));
            return pair?new Point(270+a*137*Math.Sin((t-2.6)*.97),289-a*(45-7*t))
                       :new Point(270+a*135*Math.Sin(1.8*t),289-a*(9+9*Math.Cos(3.6*t)));
        }
        static void Powder(DrawingContext d,bool pair,double u,double phase,bool calm)
        {
            double scale=calm?.43:1;
            Point last=Track(pair,u,phase,scale);
            int n=calm?7:16;
            for(int i=1;i<=n;i++){
                double t=u-i*.05;
                if(t<0)break;
                Point p=Track(pair,t,phase,scale);
                double q=1-i*.95/n;
                d.PushOpacity(.78*q);
                d.DrawLine(Line(0x71a1d5,7),last,p);
                var lip=new Vector(0,3.4);
                d.DrawLine(Line(0xffffff,3.6),last+lip,p+lip);
                d.Pop(); last=p;
            }
            for(int j=0;j<(calm?6:22);j++){
                double age=(u+j*.137)% .51;
                if(age>u)continue;
                double t=u-age;
                Point p=Track(pair,t,phase,scale);
                double v=(p.X-Track(pair,t-.02,phase,scale).X)/.02;
                double speed=Math.Min(1,Math.Abs(v)/126);
                if(speed<.06)continue;
                double f=age/.51;
                double x=p.X-Math.Sign(v)*(59+speed*f*(18+(j*23%38)));
                double y=p.Y-4*f*(1-f)*speed*(9+j*13%33)+(j%3-1)*2;
                d.PushOpacity((.24+.76*speed)*(1-f*f));
                Snow(d,x,y,2.3+j%6);
                if(j%5==2)Star(d,x+3,y-9,4,blueGlow);
                d.Pop();
            }
        }
        static void Board(DrawingContext d,bool pair,double x,double y,double angle)
        {
            Oval(d,iceShadow,x,y+4,99,12);
            Put(d,x,y,angle);
            if(pair){
                for(int i=0;i<2;i++){
                    Put(d,i==0?6:-6,i==0?-6:1);
                    Shape(d,i==0?knit:rose,Line(0x425580,1.8),"M-81,-8 Q-72,-2 -63,-2 L62,-2 Q72,-2 80,-9 C86,-13 92,-9 88,-4 Q82,6 65,6 L-64,6 Q-83,6 -87,-4 Q-89,-10 -81,-8 Z");
                    Shape(d,null,Line(0xfffce4,1.8),"M-76,0 Q-70,2 -64,2 H62 Q77,2 82,-4");
                    Shape(d,null,Line(0xffc03d,3),"M-57,0 L-54,4 M-50,0 L-47,4 M54,0 L51,4 M60,0 L57,4");
                    d.Pop();
                }
            }else{
                Shape(d,knit,Line(0x354f83,2),"M-73,-9 Q-65,-5 -53,-5 L49,-5 Q64,-5 73,-9 C87,-13 89,0 77,5 Q70,10 55,10 L-52,10 Q-76,10 -82,1 Q-90,-12 -73,-9 Z");
                Shape(d,Ink(0x80f7ed),null,"M-80,-6 L-62,-2 -54,7 -63,7 Z M81,-5 L67,6 53,8 65,-2 Z M-51,-2 L-45,-2 -37,8 -43,8 Z M43,8 L49,-2 54,-2 49,8 Z");
                Shape(d,null,Line(0xfffcda,1.7),"M-75,3 Q-68,7 -56,7 L60,7 Q70,7 76,2");
                Star(d,62,1,4,gold);Star(d,-62,1,4,gold);
            }
            d.Pop();
        }
        static void Puff(DrawingContext d,double x,double y,double q,bool calm)
        {
            if(q<=0 || q>=1)return;
            double s=calm?.5:1;
            d.PushOpacity(1-q*q);
            Oval(d,blueGlow,x,y-6,56*q,13);
            for(int j=0;j<(calm?6:15);j++){
                double a=Math.Cos(2.4*j);
                double f=Math.Min(1,q*(1.0+j%4*.19));
                double px=x+a*(13+q*s*(36+j*17%43)),py=y-s*(18+j*23%54)*4*f*(1-f);
                Snow(d,px,py,(2+j%5)*(1-.65*q));
            }
            d.Pop();
        }
        static void Throw(DrawingContext d,double x,double y,double u,bool calm,Point grip)
        {
            for(int i=0;i<3;i++){
                double q=(u-.68-i*1.32)/.90;
                double tx=x+173+i*10,ty=y+(i%2)*6;
                if(q<0){
                    double take=S((q+.46)/.46);
                    double sx=x-88+(i==1?-14:i==2?13:0);
                    double sy=y-(i==0?29:9);
                    Oval(d,iceShadow,sx,y,22*(1-take),6*(1-take));
                    Snow(d,sx+(grip.X-sx)*take,sy+(grip.Y-sy)*take-44*take*(1-take),12);
                }
                else if(q<1){
                    double lift=calm?59:108;
                    double travel=tx-x-32;
                    double px=x+32+travel*q,py=ty-11-34*(1-q)-4*lift*q*(1-q);
                    double hand=1-S(q/.26);
                    px+=(grip.X-x-32)*hand;py+=(grip.Y-ty+45)*hand;
                    Oval(d,iceShadow,px,ty,21-27*q*(1-q),6);
                    for(int j=1;j<=6;j++){
                        double t=q-j*.026;
                        if(t<.24)break;
                        double sy=ty-11-34*(1-t)-4*lift*t*(1-t);
                        Snow(d,x+32+travel*t,sy+Math.Sin(13*j)*6,4-j*.54);
                    }
                    Snow(d,px,py,12);
                }
                else{
                    Oval(d,iceShadow,tx,ty,35,7);
                    Oval(d,ice,tx,ty-3,20,6);
                    Puff(d,tx,ty-3,(q-1)*1.64,calm);
                }
            }
        }
        static void Prints(DrawingContext d,double u,double y,bool calm)
        {
            int count=calm?3:7;
            for(int leg=0;leg<2;leg++)for(int k=0;k<count;k++){
                double at=.36+2.6*leg+k*1.62/(count-1);
                if(at>=u)return;
                double x=TownStep105.Trail(at,calm?.43:1).X;
                double cy=y-8+leg*16+(k%2==0?-4:4);
                d.PushOpacity(.85*S((u-at)/.16));
                Put(d,x,cy,leg==1?77:-77,.84,1);
                for(int j=-1;j<3;j++){
                    double dx=j==-1?0:5*(j-1),dy=j==-1?2:j==1?-6:-4;
                    double r=j==-1?5.8:2.45;
                    Oval(d,Brushes.White,dx,dy+1,r+.9,r*.75+.8);
                    Oval(d,Ink(0x6594bd),dx,dy,r,r*.75);
                    Oval(d,Ink(0xa4cce7),dx,dy+.62,r*.86,r*.58);
                }
                d.Pop();d.Pop();
            }
        }
        static void Snowman(DrawingContext d,double x,double y,double u,bool calm)
        {
            double roll=S((u-.06)/1.12),s=calm?.44:1;
            double dx=x+111+89*s*(1-roll),r=16+15*roll;
            Oval(d,iceShadow,dx,y,54,10);
            Snow(d,dx,y-r+3,r);
            if(roll<1){
                d.PushOpacity(1-S((roll-.8)/.2));
                Put(d,dx,y-r+3,-285*s*roll,r/30,r/30);
                Shape(d,null,Line(0xa6d5ee,2.2),"M-8,-16 Q-22,-10 -18,4 M17,1 Q18,11 9,17");
                Oval(d,Ink(0x9dc8e1),-14,10,2,1.4);
                d.Pop();d.Pop();
            }
            if(u<.93)return;
            double h=S((u-.93)/.69);
            double headX=dx-46*s*(1-h),headY=y-72-33*s*4*h*(1-h)+39*(1-h);
            d.PushOpacity(S((u-.93)/.2));
            Snow(d,headX,headY,24);
            d.Pop();
            double join=S((u-1.47)/.4);
            if(join<=0)return;
            d.PushOpacity(join);
            Put(d,dx,y);
            Shape(d,null,Line(0x986044,3.7),"M-24,-37 L-41,-49 -42,-57 M-41,-49 L-47,-51 M25,-37 L40,-51 47,-53 M40,-51 L40,-59");
            for(int j=0;j<2;j++)Oval(d,Ink(0x3c5377),-3,-34+12*j,3.3,3.3);
            Put(d,13,-52,-7+9*s*Math.Sin(3*u));
            Shape(d,rose,Line(0xa04443,1.4),"M-4,0 Q1,20 12,29 L24,23 Q12,17 8,-1 Z");
            Shape(d,null,Line(0xfff0b0,3),"M10,23 L18,19");d.Pop();
            Shape(d,rose,Line(0xa8424c,1.6),"M-25,-60 Q-5,-55 23,-61 Q31,-56 25,-49 Q1,-41 -23,-48 Q-30,-51 -25,-60 Z");
            for(int j=0;j<2;j++){
                Oval(d,Ink(0x364c6e),-13+18*j,-73,2.65,3.1);
                Oval(d,Ink(0xffb0ae),-18+31*j,-67,4.3,2.7);
            }
            Shape(d,toast,Line(0xc16a3c,1.3),"M-5,-72 L-21,-68 -5,-65 Q-1,-67 -5,-72 Z");
            Shape(d,null,Line(0x455d7e,1.5),"M-5,-63 Q0,-60 5,-64");d.Pop();d.Pop();
            Puff(d,dx,y-8,(u-1.48)/.58,calm);
            double q=S((u-1.84)/.94);
            if(q<=0)return;
            double bounce=Math.Max(0,1-(u-2.78)/.41);
            double lift=u<2.78?0:8*s*Math.Abs(Math.Sin((u-2.78)*9))*bounce;
            d.PushOpacity(S(q*4));
            Put(d,dx-s*72*(1-q),y-85+41*(1-q)-45*s*4*q*(1-q)-lift,7+45*s*(1-q));
            Shape(d,knit,Line(0x315988,1.7),"M-23,0 Q-23,-22 0,-23 Q21,-22 23,0 Z");
            Shape(d,null,Line(0xbcfafa,2),"M-18,-10 L-10,-7 -5,-11 1,-7 7,-11 12,-7 18,-10");
            d.DrawRoundedRectangle(ice,Line(0x537da9,1.4),new Rect(-26,-4,52,10),4,4);
            Snow(d,-1,-24,7);d.Pop();d.Pop();
            if(u>2.78)for(int i=0;i<4;i++)Star(d,dx+(i%2==0?1:-1)*(31+i*6),y-62-15*i,6*S((u-2.78)/.3)*(.6+.4*Math.Sin(4*u+2*i)),gold);
        }
        internal static void Back(DrawingContext d,int zone,int id,double u,double phase,double fade,double x,double y,bool calm,int suit)
        {
            if((zone!=3 && zone!=4) || id<0 || fade<=0)return;
            d.PushOpacity(fade);
            double t=calm?.43*u:u;
            if(zone==3){
                Drift(d,id,t,calm);
                if(id==9)Picnic(d,x,y-8,t);
                if(id==11)Oval(d,shade,x,293,76,11);
                if(id==29)Lawn(d,x,y-8,t,false);
            }else if(id==12 || id==32){
                bool pair=id==12;
                Powder(d,pair,u,phase,calm);
                double angle=(pair?5*Math.Cos((u-2.6)*.97):6*Math.Cos(1.8*u))*fade*(calm?.43:1);
                Board(d,pair,x,y-4,angle);
            }else if(id==30 && !Sprites.FourPaws103(Sprites.ClassicCut(suit)))Prints(d,u,y-7,calm);
            d.Pop();
        }
        internal static void Front(DrawingContext d,int zone,int id,double u,double phase,double fade,double x,double y,bool calm,Point grip)
        {
            if((zone!=3 && zone!=4) || id<0 || fade<=0)return;
            double t=calm?.43*u:u;
            d.PushOpacity(fade);
            switch(id){
                case 9:Basket(d,x,y-8,t);break;
                case 10:case 27:Butterfly(d,id,u,phase,calm);break;
                case 11:SwingPetals(d,x,y,t,calm);break;
                case 28:Fragrance(d,x,y,t);break;
                case 29:Lawn(d,x,y-8,t,true);break;
                case 14:Throw(d,x,y-8,u,calm,grip);break;
                case 31:Snowman(d,x,y-8,u,calm);break;
            }
            d.Pop();
        }
    }
}
