using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed partial class PetView
    {
        PointerArt102 spark102,prints102;
        readonly RotateTransform roll102=new RotateTransform();
        readonly TranslateTransform hand102=new TranslateTransform();
        readonly ScaleTransform tuck102=new ScaleTransform();
        internal bool Tracks102(bool snow,bool stride,double x,double y,long now)
        {
            if(prints102==null){
                if(!snow || !stride)return false;
                prints102=new PointerArt102();Children.Insert(0,prints102);
            }
            return prints102.Steps(snow,stride,x,y,Scale,now);
        }
        internal void ApplyPointer102(Pointer102 p,long t,int id,bool enabled)
        {
            if(spark102==null){
                spark102=new PointerArt102();Children.Insert(Children.Count-1,spark102);
                var group=(TransformGroup)Fox.RenderTransform;
                group.Children.Add(tuck102);group.Children.Add(roll102);group.Children.Add(hand102);
            }
            double roll=enabled?p.Roll:0;
            double q=Math.Sin(Math.PI*roll/360.0);
            tuck102.CenterY=roll102.CenterY=(.54-.29)*Fox.Height;
            tuck102.ScaleX=tuck102.ScaleY=1-.14*q;
            hand102.X=(enabled?p.Shift:0)*Scale;
            hand102.Y=(enabled?p.Lift:0)*Scale;
            roll102.Angle=enabled?roll+p.Lean:0;
            if(enabled && id<0 && p.Showing110(t))spark102.Pin110(p.Accent110,p.AccentOrigin110,t-p.AccentAt110,Scale);
            else spark102.Present102(id,p.Age(t),Scale);
        }
    }

    // A bounded, mouse-transparent layer. Paw prints are kept in screen DIP
    // coordinates so each mark stays put as the window moves sideways.
    internal sealed partial class PointerArt102:FrameworkElement
    {
        readonly Point[] prints=new Point[9];
        readonly long[] dates=new long[9];
        Point last,origin;
        int cursor,id=-1;
        bool started;
        long time,lastAt=-2000;
        double zoom=1;
        static readonly Brush blue=PlayArt.Ink("#C97ACCFB"),sky=PlayArt.Ink("#DFB4EEFF"),mint=PlayArt.Ink("#68E1CA"),
            coral=PlayArt.Ink("#FF819D"),plum=PlayArt.Ink("#A379C2"),berry=PlayArt.Ink("#DC537C"),navy=PlayArt.Ink("#244E73"),
            ice=PlayArt.Ink("#BBDDFFFF"),gold=PlayArt.Ink("#FFCB65");
        static readonly Pen light=new Pen(Brushes.White,1.4),ink=new Pen(navy,1.5),halo=new Pen(blue,2.2),
            rosy=new Pen(berry,1.4);
        static readonly Geometry heart=Geometry.Parse("M0,10 C-22,-6 -8,-16 0,-6 C8,-16 22,-6 0,10 Z");
        static readonly Geometry star=Geometry.Parse("M0,-7 Q1,-1 6,0 Q1,1 0,7 Q-1,1 -6,0 Q-1,-1 0,-7Z");
        static readonly Geometry vial=Geometry.Parse("M-6,-11 V8 A6,6 0 0 0 6,8 V-11 Z");
        static readonly Geometry sample=Geometry.Parse("M-4,0 Q0,2 4,0 V8 A4,4 0 0 1 -4,8Z");
        static readonly Geometry zed=Geometry.Parse("M-6,-6 H6 L-6,6 H6");
        internal PointerArt102(){IsHitTestVisible=false;ClipToBounds=true;}
        internal bool Steps(bool snow,bool stride,double x,double y,double scale,long now)
        {
            bool any=lastAt>=0 && time-lastAt<960;
            time=now;zoom=scale;origin=new Point(x,y);
            if(!snow || started && Math.Abs(last.Y-y)>scale*54){
                if(any)InvalidateVisual();
                started=false;lastAt=-2000;cursor=0;last=origin;return false;
            }
            if(!stride)started=false;
            if(stride && !started){last=origin;started=true;}
            bool step=stride && Math.Abs(x-last.X)>=22*scale;
            if(step){
                double sign=Math.Sign(x-last.X);
                int j=cursor%prints.Length;
                dates[j]=lastAt=now;
                prints[j]=new Point(x-sign*42*scale,y+scale*((cursor&1)==0?192:199));
                last=origin;cursor++;
            }
            if(any || step || time-lastAt<960)InvalidateVisual();
            return step;
        }
        internal void Present102(int eventId,long age,double scale)
        {
            if(eventId==5)eventId=-1;
            if(eventId<0 && id<0)return;
            time=age;zoom=scale;id=eventId;InvalidateVisual();
        }
        static void At(DrawingContext d,double x,double y,double size,double angle)
        {
            d.PushTransform(new TranslateTransform(x,y));
            d.PushTransform(new RotateTransform(angle));
            d.PushTransform(new ScaleTransform(size,size));
        }
        static void Done(DrawingContext d){d.Pop();d.Pop();d.Pop();}
        static void Paw(DrawingContext d,double x,double y,double sz,double degrees,Brush b)
        {
            At(d,x,y,sz,degrees);
            d.DrawEllipse(b,light,new Point(0,2),4.5,3.8);
            for(int i=-1;i<=1;i++)d.DrawEllipse(b,light,new Point(i*4,-4+Math.Abs(i)*1.4),1.6,2.2);
            Done(d);
        }
        static void Heart(DrawingContext d,double x,double y,double s)
        {
            At(d,x,y,s,-14);d.DrawGeometry(coral,rosy,heart);
            d.DrawEllipse(Brushes.White,null,new Point(-5,-5),2,1.3);Done(d);
        }
        static void Star(DrawingContext d,double x,double y,double s,double angle)
        {
            At(d,x,y,s,angle);d.DrawGeometry(gold,light,star);Done(d);
        }
        static void Bubbles(DrawingContext d,long t)
        {
            double u=t*.008;
            At(d,146,164,1.1,19+5*Math.Sin(u));
            d.DrawGeometry(ice,ink,vial);d.DrawGeometry(mint,null,sample);
            d.DrawRoundedRectangle(sky,ink,new Rect(-8,-15,16,4),1.6,1.6);Done(d);
            for(int i=0;i<7;i++){
                double p=(t-270-i*83)/890.0;
                if(p<=0 || p>=1)continue;
                var pos=new Point(151+7*Math.Sin(6*p+i)+15*p,146-p*82);
                double r=2+(i%3)*1.6+2*p;
                d.PushOpacity(Math.Sin(p*Math.PI));
                d.DrawEllipse(ice,halo,pos,r,r);
                d.DrawEllipse(Brushes.White,null,new Point(pos.X-r*.32,pos.Y-r*.37),1.3,1.3);
                d.Pop();
            }
        }
        static void Keyboard(DrawingContext d,long t)
        {
            double a=Tap(t-275),b=Tap(t-730);
            d.DrawRoundedRectangle(navy,light,new Rect(51,171,86,24),5,5);
            for(int row=0;row<2;row++)for(int k=0;k<8;k++){
                double press=row==1 && k==1?a:row==1 && k==6?b:0;
                d.DrawRoundedRectangle(press>.4?gold:sky,null,new Rect(56+9.7*k,175+8*row+press*2,7.9,5.7),1.6,1.6);
            }
            for(int i=0;i<2;i++){
                double q=i==0?a:b;
                double x=i==0?72:116;
                d.DrawEllipse(Brushes.White,ink,new Point(x,167+q*10),10,7.7);
                for(int j=-1;j<=1;j++)d.DrawEllipse(ice,null,new Point(x+j*5,170+q*10),2.2,2.9);
                if(q>.24)Star(d,x+(i==0?-17:17),158-q*3,q,14);
            }
        }
        static double Tap(long t){return Math.Sin(Math.PI*Desktop.Clamp(t/320.0,0,1));}
        protected override void OnRender(DrawingContext d)
        {
            d.PushTransform(new TranslateTransform(ActualWidth*.5,PetView.TopSpace));
            d.PushTransform(new ScaleTransform(zoom,zoom));
            if(id<0){
                for(int k=0;k<Math.Min(cursor,prints.Length);k++){
                    double age=(time-dates[k])/960.0;
                    if(age<0 || age>=1)continue;
                    d.PushOpacity(1-age*age);
                    Paw(d,(prints[k].X-origin.X)/zoom,(prints[k].Y-origin.Y)/zoom,1.10,(k%2==0?16:-16),blue);
                    d.Pop();
                }
                d.Pop();d.Pop();return;
            }
            d.PushTransform(new TranslateTransform(-96,0));
            if(id==12){
                Ornament110(d);
                d.Pop();d.Pop();d.Pop();return;
            }
            double p=Desktop.Clamp(time/(double)Pointer102.Duration[id],0,1);
            d.PushOpacity(Math.Min(1,Math.Min(p*10,(1-p)*4)));
            switch(id){
                case 0:
                    Paw(d,141,167-27*p,1.55,17,coral);
                    Star(d,154,143-25*p,.7,0);break;
                case 1:
                    for(int i=0;i<10;i++){
                        double a=i*.6283+p*.46;
                        double x=93+Math.Cos(a)*(61+25*p),y=109+Math.Sin(a)*(70+23*p);
                        At(d,x,y,.64+.39*Math.Sin(i+p*4),i*32+p*90);
                        d.DrawEllipse(Brushes.White,halo,new Point(0,0),5,3);
                        d.DrawEllipse(sky,null,new Point(3,0),3.5,1.8);Done(d);
                    }break;
                case 2:
                    for(int i=0;i<3;i++){
                        double z=(p*1.4+i*.333)%1;
                        At(d,122+z*29,112-z*76,.5+.72*z,-11);
                        d.PushOpacity(Math.Sin(z*Math.PI));
                        d.DrawGeometry(null,halo,zed);d.Pop();Done(d);
                    }break;
                case 3:{
                    bool right=((time/228)&1)!=0;
                    Star(d,right?155:31,42,1.34,20);
                    Star(d,right?168:18,58,.57,4);
                }break;
                case 4:
                    Star(d,61+68*p,147+5*Math.Sin(p*6),1.24,90*p);
                    Star(d,62+62*p,137+5*Math.Cos(p*6),.53,20);break;
                case 6:
                    for(int j=0;j<4;j++){
                        double a=j*Math.PI*.5+6.28*p;
                        Star(d,96+81*Math.Cos(a),106+86*Math.Sin(a),.8,28*p);
                    }break;
                case 7:
                    Star(d,47-13*p,38-24*Math.Sin(Math.PI*p),1,70*p);
                    Star(d,142+19*p,40-21*Math.Sin(Math.PI*p),.7,100*p);break;
                case 8:Bubbles(d,time);break;
                case 9:Keyboard(d,time);break;
                case 10:Paw(d,50-6*p,137-28*p,1.28,-26,plum);Heart(d,31,123-30*p,.55);break;
                case 11:Heart(d,110+43*p,109-57*p,.45+.65*p);Heart(d,118+46*p,116-34*p,.37);break;
            }
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
    }
}
