using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Xiaobing
{
    // The rod, line, lure and fish all derive their position from one clock.
    // Nibbles are visual cues. A catch is credited only after a successful reel.
    internal sealed class GardenFishing107:GardenExtra107
    {
        internal enum Phase { Ready, Cast, Wait, Bite, Reel, Escape }
        internal Phase State {get;private set;}
        double since,delay,spot=475,water=246;
        double Age {get{return G.Time-since;}}
        double Window {get{return 1.48-.13*G.Score;}}
        internal GardenFishing107(GardenRun g,Random random):base(g,random){}
        void Change(Phase p){State=p;since=G.Time;}
        void Lost(string message){Miss(message);Change(Phase.Escape);}
        internal override void Click(double x,double y){
            switch(State){
                case Phase.Ready:
                    spot=412+R.Next(142);water=230+R.Next(48);
                    delay=1.48+1.28*R.NextDouble();Change(Phase.Cast);break;
                case Phase.Wait:
                    if(Age<.15)return;
                    if(delay-Age<.08)Change(Phase.Reel);
                    else Lost("再等一等，看到金圈再提竿");break;
                case Phase.Bite:Change(Phase.Reel);break;
            }
        }
        internal override void Key(Key key){if(key==System.Windows.Input.Key.Space)Click(0,0);}
        static readonly string[] names={"橘子鱼","蓝月鱼","樱花鱼","薄荷鱼"};
        internal override void Step(double dt){
            switch(State){
                case Phase.Cast:if(Age>=.59)Change(Phase.Wait);break;
                case Phase.Wait:if(Age>=delay)Change(Phase.Bite);break;
                case Phase.Bite:if(Age>=Window)Lost("鱼儿溜走啦，再抛一次吧");break;
                case Phase.Reel:
                    if(Age>=1.11){string name=names[G.Score];Change(Phase.Ready);Hit("钓到了"+name+"！");}
                    break;
                case Phase.Escape:if(Age>=.81)Change(Phase.Ready);break;
            }
        }
        static Brush C(string s){return PlayArt.Ink("#"+s);}
        static Brush Fade(string a,string b,double angle=90){
            var f=new LinearGradientBrush(((SolidColorBrush)C(a)).Color,((SolidColorBrush)C(b)).Color,angle);
            f.Freeze();return f;
        }
        static Brush Halo(string center,string edge){
            var b=new RadialGradientBrush(((SolidColorBrush)C(center)).Color,((SolidColorBrush)C(edge)).Color);
            b.Freeze();return b;
        }
        static Geometry Geo(string s){var g=Geometry.Parse(s);g.Freeze();return g;}
        static Pen P(Brush b,double w){
            var p=new Pen(b,w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};p.Freeze();return p;
        }
        static readonly Brush sky=Fade("14234C","BB96B7"),lake=Fade("5998AD","0B3055"),
            light=C("FFF8D4"),edge=C("202547"),mist=C("90D2F9FF"),gold=C("FFD379"),apricot=C("FF9567"),
            haze=Halo("9FFFF0C6","00FFDF95"),ripple=Halo("8F9AFBF6","0020A9D7"),fire=Halo("FFFFD47C","00FFA244"),
            bank=C("24385B"),far=C("675B91"),wash=C("6F1D3250"),ink=C("E614284A"),
            jade=C("5BE6CF"),lilac=C("E7D8FF"),deck=Fade("BC7549","734045"),rail=Fade("E4A562","A35D3B"),
            top=Fade("FFCE85","EB8757"),silt=Fade("523552","243456"),milk=C("FFFFFF");
        static readonly Brush[] scales={Fade("FFD98B","F26245"),Fade("AFEFFF","4389E6"),
            Fade("FFD1DF","ED568D"),Fade("C2FFE2","17B4A9")};
        static readonly Pen thin=P(mist,1.25),dark=P(edge,2),branch=P(edge,6),shine=P(light,1.55),
            cable=P(C("E3E6FAFF"),1.2),wine=P(C("694055"),1.5),beam=P(gold,2.6),lit=P(jade,2.2),
            crest=P(C("63D5FFFF"),1.4),gilt=P(C("A3FFE49C"),1.8);
        static readonly Geometry hills=Geo("M0,123 L55,65 81,85 117,52 189,120 253,81 335,143 393,117 427,145 502,110 531,132 624,71 672,90 V188 H0Z"),
            ridge=Geo("M0,78 Q32,77 86,108 L168,119 292,170 376,199 0,199Z M672,92 Q636,91 590,132 Q561,123 516,152 L393,174 672,191Z"),
            waterline=Geo("M0,166 Q133,163 241,175 Q116,193 0,198 Z M672,160 Q552,154 429,175 Q508,186 672,192 Z"),
            pine=Geo("M0,-34 L-9,-18 L-5,-18 L-14,-6 L-8,-7 L-17,2 L17,2 L9,-7 L14,-6 L5,-18 L9,-18 Z"),
            fish=Geo("M-16,-1 Q-2,-17 14,-5 Q22,-1 16,5 Q-1,16 -16,2 L-25,9 Q-23,1 -25,-9 Z"),
            fin=Geo("M-9,-6 Q-12,-16 5,-11 L8,-6 M-8,2 Q-3,13 4,3Z"),
            moon=Geo("M0,-24 C-30,-19 -27,22 1,24 Q20,24 24,7 Q-5,15 0,-24Z"),
            dock=Geo("M-8,246 L209,246 248,280 -8,280Z"),
            side=Geo("M-8,280 L248,280 246,294 -8,302 Z"),
            star=Geo("M0,-5 Q.7,-.7 4,0 Q.7,.7 0,5 Q-.7,.7 -4,0 Q-.7,-.7 0,-5Z");
        static void Oval(DrawingContext d,Brush b,Pen p,double x,double y,double w,double h){d.DrawEllipse(b,p,new Point(x,y),w,h);}
        static void Line(DrawingContext d,Pen p,double x,double y,double u,double v){d.DrawLine(p,new Point(x,y),new Point(u,v));}
        static void Box(DrawingContext d,Brush b,Pen p,double x,double y,double w,double h,double radius){
            d.DrawRoundedRectangle(b,p,new Rect(x,y,w,h),radius,radius);
        }
        static readonly Typeface face=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
        static void Text(DrawingContext d,string s,Brush b,double x,double y,double size){
            var f=new FormattedText(s,System.Globalization.CultureInfo.CurrentCulture,FlowDirection.LeftToRight,face,size,b,1.0);
            d.DrawText(f,new Point(x-f.Width/2,y-f.Height/2));
        }
        static void At(DrawingContext d,double x,double y){d.PushTransform(new TranslateTransform(x,y));}
        static void Fish(DrawingContext d,double x,double y,double size,int id,double angle){
            At(d,x,y);d.PushTransform(new RotateTransform(angle));d.PushTransform(new ScaleTransform(size,size));
            d.DrawGeometry(scales[id],dark,fish);d.DrawGeometry(scales[id],wine,fin);
            Oval(d,light,null,11,-1,3.6,3.8);Oval(d,edge,null,12,-1,2,2);
            Line(d,shine,-9,-2,-7,1);Line(d,shine,-4,-4,-2,-2);
            d.Pop();d.Pop();d.Pop();
        }
        static ImageSource badge;
        internal static ImageSource Badge(){
            if(badge==null){
                var v=new DrawingGroup();
                using(var d=v.Open()){Fish(d,0,0,1,0,-18);}
                badge=new DrawingImage(v);badge.Freeze();
            }
            return badge;
        }
        static void Scene(DrawingContext d,double t,bool calm){
            Box(d,sky,null,0,0,672,176,0);
            for(int i=0;i<38;i++){
                double px=(19+i*619)%665,py=8+(i*137)%109;
                double w=.9+(calm?0:.5*Math.Sin(i*3+t*1.7));
                Oval(d,mist,null,px,py,w,w);
                if(i%6==1){At(d,px,py);d.DrawGeometry(light,null,star);d.Pop();}
            }
            Oval(d,haze,null,417,65,88,88);At(d,417,65);d.DrawGeometry(light,null,moon);d.Pop();
            d.DrawGeometry(far,null,hills);d.DrawGeometry(bank,null,ridge);
            Box(d,lake,null,0,174,672,204,0);d.DrawGeometry(wash,null,waterline);
            for(int i=0;i<19;i++){
                double px=i<9?i*24:670-(i-9)*17,py=164+5*Math.Sin(3*i);
                At(d,px,py);double scale=.55+.09*(i%6);d.PushTransform(new ScaleTransform(scale,scale));
                d.DrawGeometry(bank,null,pine);d.Pop();d.Pop();
            }
            for(int i=0;i<8;i++){
                double x=495+i*25,y=147-(i*3)%9;
                Box(d,edge,null,x,y,21,21,1);Line(d,branch,x-1,y+1,x+10,y-9);Line(d,branch,x+10,y-9,x+21,y+1);
                for(int j=0;j<3;j++)Box(d,(i+j)%4==0?bank:gold,null,x+3+j*6,y+6,3,5,1);
                Oval(d,fire,null,x+9,y+7,14,13);Oval(d,haze,null,x+9,182,4,12);
            }
            Oval(d,haze,null,417,182,96,49);
            double wv=calm?0:t;
            for(int i=0;i<46;i++){
                double x=(i*239)%680+6*Math.Sin(i*6+wv),y=181+(i*49)%180;
                Line(d,crest,x,y,x+8+i%14,y);
            }
            for(int i=0;i<12;i++){
                double x=415+Math.Sin(wv*1.2+i)*i*2,y=178+i*3.1,w=3+9*Math.Cos(i*5+wv);
                Line(d,gilt,x-w,y,x+w,y);
            }
            for(int i=0;i<3;i++){
                double x=17+i*92;Box(d,silt,dark,x,269,19,61,5);Oval(d,null,thin,x+9,329,17,3);
            }
            d.DrawGeometry(deck,dark,side);d.DrawGeometry(rail,dark,dock);
            for(int i=1;i<=7;i++){
                double ax=i*28;Line(d,wine,ax,247,ax+33,279);
                Line(d,gilt,ax+1,248,ax+34,279);
            }
            Line(d,beam,0,278,244,278);
            Box(d,deck,dark,18,170,16,116,4);Box(d,top,dark,14,168,24,10,4);
            Line(d,branch,25,183,67,183);Line(d,beam,59,183,59,193);
            Box(d,gold,dark,48,193,22,32,6);Box(d,edge,null,46,190,26,6,3);
            Box(d,edge,null,46,222,26,6,3);Oval(d,fire,null,59,208,53,53);Oval(d,light,null,59,209,6,11);
            Line(d,wine,49,196,69,222);Line(d,wine,69,196,49,222);
        }
        Sprites.TownLap105 lap;
        Point Hold(DrawingContext d,Sprites art,Companion fox,bool calm){
            double u=G.Time,amp=calm?.39:1;
            double reel=State==Phase.Reel?Math.Sin(Math.PI*Age/1.11):0;
            double launch=State==Phase.Cast?Math.Sin(Math.PI*Age/.59):0;
            double bite=State==Phase.Bite?Town95.Smooth(Age/.19):0;
            var turn=new RotateTransform((4*launch-8*reel+4*bite)*amp,147,267);
            d.PushTransform(turn);
            Point grip;
            if(fox.D8.Theme>0){
                if(lap==null || lap.theme!=fox.D8.Theme || lap.style!=fox.D8.Style || lap.wear!=fox.Book.Wear)
                    lap=art.TownLap(fox.D8.Theme,fox.D8.Style,fox.Book.Wear);
                double lift=amp*(5*reel+1.5*Math.Sin(2.7*u));
                double right=91-amp*(22*reel+12*launch-6*bite);
                Ink102 p=new Ink102{key=new Frame(0,0),eyeX=.8,eyeY=.43-.83*reel,headX=3*amp,headY=amp*(1+Math.Cos(u*3)-4*reel),
                    breath=amp*.64*Math.Sin(2.1*u),tail=amp*3*Math.Sin(2.4*u),lid=amp*Math.Max(0,1-Math.Abs(u%4.8-2.8)/.16)};
                d.PushTransform(new TranslateTransform(147,274));d.PushTransform(new ScaleTransform(.91,.91));
                d.DrawImage(art.TownLook(lap,p),new Rect(-80,-173,160,173));
                d.PushTransform(new TranslateTransform(-80,-173));
                d.PushTransform(new ScaleTransform(160.0/192,173.0/208));
                lap.hands.Hold105(d,lap.coat,111-10*reel,right,lift);
                d.Pop();d.Pop();d.Pop();d.Pop();
                var pad=lap.hands.Grip106(false,right,lift);
                grip=new Point(147+.91*pad.X,274+.91*pad.Y);
            }else{
                var pose=Frame.Look(4);
                d.DrawImage(art.DawnLook(pose,fox,false),new Rect(74,117,146,157));
                grip=new Point(157,258);
            }
            d.Pop();return turn.Transform(grip);
        }
        void DrawCatch(DrawingContext d,double t,bool calm,Point grip){
            bool caught=State==Phase.Reel;
            double reel=caught?Town95.Smooth(Age/.84):0;
            double cast=State==Phase.Cast?Desktop.Clamp(Age/.59,0,1):State==Phase.Ready?0:1;
            if(State==Phase.Escape)cast=1-Town95.Smooth(Age/.8);
            double tipX=300+20*cast-43*reel,tipY=109+29*cast-24*reel;
            if(State==Phase.Bite)tipY+=calm?6:9+3*Math.Sin(19*t);
            var rod=new StreamGeometry();
            using(var p=rod.Open()){
                p.BeginFigure(grip,false,false);p.QuadraticBezierTo(new Point(252,108-31*reel),new Point(tipX,tipY),true,false);
            }
            rod.Freeze();d.DrawGeometry(null,branch,rod);d.DrawGeometry(null,beam,rod);
            double spindleX=.81*grip.X+.18*252+.01*tipX,spindleY=.81*grip.Y+.18*(108-31*reel)+.01*tipY;
            Oval(d,rail,dark,spindleX,spindleY,7,7);Oval(d,light,null,spindleX,spindleY,3,3);
            double x=300+(spot-300)*cast,y=209+(water-209)*cast-326*cast*(1-cast);
            if(State==Phase.Wait || State==Phase.Bite){
                double age=State==Phase.Wait?Age:delay+Age;
                double q=(age*1.14)%1;
                double dip=State==Phase.Bite?13:4.5*Math.Pow(Math.Max(0,Math.Cos(10*(delay-age))),8);
                y+=dip+(calm?0:2*Math.Sin(t*5));
                Oval(d,ripple,null,x,water+7,74,23);
                d.PushOpacity(1-q);
                Oval(d,null,thin,x,water+7,10+51*q,3+10*q);d.Pop();
                Oval(d,null,thin,x,water+6,18,4);
                d.PushOpacity(.37);
                double approach=1-Town95.Smooth(age/delay);
                Fish(d,x+32+approach*87,water+17+approach*27,1.12,G.Score,174+5*Math.Sin(t*5));d.Pop();
            }
            if(caught){
                x+=(255-x)*reel;
                y+=(167-y)*reel-291*reel*(1-reel);
                if(Age<.46)for(int i=0;i<9;i++){
                    double a=Age/.46;
                    Oval(d,mist,null,spot+(i-4)*16*a,water-(98+14*i)*a*(1-a),2*(1-a),3.2*(1-a));
                }
            }
            if(State==Phase.Bite){
                double q=Age/Window;
                Oval(d,fire,null,x,y,62,62);Oval(d,null,beam,x,water,42,17);
                Box(d,ink,beam,x-57,water-70,114,39,15);Text(d,"现在提竿！",gold,x,water-54,15);
                Box(d,gold,null,x-42,water-42,84*(1-q),4,2);
            }
            Line(d,cable,tipX,tipY,x,y-16);
            Line(d,dark,x,y-20,x,y+11);Oval(d,apricot,dark,x,y-2,6.5,11);
            Oval(d,light,null,x,y+1,6,4);Line(d,beam,x,y-20,x,y-14);
            if(caught){
                Fish(d,x,y+30,1.47,Math.Min(3,G.Score),-74+(calm?0:12*Math.Sin(t*17)));
                Oval(d,haze,null,x,y+21,45,46);
            }
        }
        internal override void Draw(DrawingContext d,Sprites art,Companion fox,bool calm){
            double t=G.Time;
            Scene(d,t,calm);
            Oval(d,wash,null,147,267,59,8);
            Point grip=Hold(d,art,fox,calm);
            DrawCatch(d,t,calm,grip);
            Box(d,ink,null,17,15,177,41,17);
            for(int i=0;i<4;i++){
                double cx=44+41*i;
                if(i<G.Score)Fish(d,cx,36,.78,i,-12);
                else{At(d,cx,36);d.PushTransform(new ScaleTransform(.67,.67));d.DrawGeometry(null,thin,fish);d.Pop();d.Pop();}
            }
            string line=State==Phase.Ready?"点击水面或按空格抛竿":State==Phase.Cast?"鱼饵飞出去啦":State==Phase.Wait?
                "等浮标出现一圈金光":State==Phase.Bite?"点击或按空格提竿":State==Phase.Escape?"正在收线…":names[Math.Min(3,G.Score)]+" 上钩啦！";
            Box(d,ink,null,224,322,224,38,19);Text(d,line,State==Phase.Bite?gold:light,336,341,15);
        }
    }
}
