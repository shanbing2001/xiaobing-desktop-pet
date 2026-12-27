using System;
using System.Windows;
using System.Windows.Media;
using K=System.Windows.Input.Key;

namespace Xiaobing
{
    // A fixed camera follows a single fox. Both the approaching cloud and its
    // collectible use the same horizontal position, independent of frame rate.
    internal sealed class GardenJump107 : GardenExtra107
    {
        internal const double RunnerX=138, Ground=299, JumpLength=.92;
        const double Apex=124;
        sealed class Gate
        {
            internal double x,phase,y,burst=-1,hitX,squash;
            internal bool settled,cleared;
        }
        readonly Gate[] gates={new Gate(),new Gate(),new Gate()};
        double distance,air=-1,buffer,land=-5,stride,speed=219;
        internal double Rise {get{return air<0 ? 0 : Height(air);}}
        internal double Scroll {get{return distance;}}
        internal bool InAir {get{return air>=0;}}
        internal double SecondsToCloud {
            get {
                double result=20;
                foreach(var c in gates)if(!c.settled)result=Math.Min(result,(c.x-RunnerX)/speed);
                return result;
            }
        }
        static double Height(double t){
            double a=Desktop.Clamp(t/JumpLength,0,1);return Apex*4*a*(1-a);
        }
        internal GardenJump107(GardenRun g,Random random):base(g,random){
            double end=566;
            foreach(var c in gates){
                Place(c,end);end+=Gap();
            }
        }
        // Minimum spacing always leaves time for a complete jump and recovery.
        double Gap(){return 481+101*R.NextDouble();}
        void Place(Gate c,double x){
            c.x=x;c.y=139+R.Next(-8,9);c.phase=R.NextDouble()*Math.PI*2;
            c.settled=c.cleared=false;c.burst=-1;c.squash=0;
        }
        internal override void Key(K key){
            if(key==K.Space || key==K.Up)Jump();
        }
        internal override void Click(double x,double y){Jump();}
        void Jump(){
            // Buffer a late tap before landing, but don't jump again from a
            // repeated press in midair. This also works on a touch screen.
            if(air<0)air=0;
            else if(air>JumpLength-.105)buffer=.12;
        }
        internal override void Step(double dt){
            speed=Math.Min(219+G.Score*14,speed+dt*32);
            double travel=speed*dt;
            distance+=travel;
            if(air>=0){
                air+=dt;
                if(air>=JumpLength){
                    air=buffer>0?air-JumpLength:-1;
                    buffer=0;land=G.Time;
                }
            }
            buffer=Math.Max(0,buffer-dt);
            // Keep the pair of legs extended in flight. They resume the next
            // planted stride on touchdown rather than pedalling through the air.
            stride+=dt*(2.15+.31*(speed-219)/70)*(1-.93*Ease(Rise/80));
            double end=0;
            foreach(var c in gates){
                c.x-=travel;end=Math.Max(end,c.x);
                if(c.settled)continue;
                double dx=c.x-RunnerX;
                c.squash=Math.Max(c.squash,Ease((90-dx)/60)*(1-Ease(Rise/55)));
                if(dx<40 && dx>=-33 && Rise>=64+(141-c.y)*.48){
                    c.cleared=c.settled=true;c.burst=G.Time;c.hitX=c.x;
                    Hit(G.Chain>0?"一口气接到 "+(G.Chain+1)+" 颗星！":"摘到星星啦！");
                }else if(dx< -33){
                    c.settled=true;c.burst=G.Time;
                    Miss("看到「起跳」就点一下");
                }
            }
            foreach(var c in gates)if(c.x< -94){end+=Gap();Place(c,end);}
        }

        static double Ease(double a){return Town95.Smooth(a);}
        static Color C(uint rgb){return Color.FromArgb((byte)(rgb>>24),(byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb);}
        static Brush B(uint rgb){var b=new SolidColorBrush(C(rgb));b.Freeze();return b;}
        static Pen P(uint rgb,double w){
            var p=new Pen(B(rgb),w){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            p.Freeze();return p;
        }
        static Geometry Shape(string s){var geo=Geometry.Parse(s);geo.Freeze();return geo;}
        static Brush ColorRun(uint top,uint center,uint bottom){
            var b=new LinearGradientBrush(C(top),C(bottom),90);
            b.GradientStops.Add(new GradientStop(C(center),.53));b.Freeze();return b;
        }
        static Brush Aura(uint rgb){
            var b=new RadialGradientBrush(C(rgb),C(rgb&0xffffff));
            b.GradientStops.Add(new GradientStop(C((rgb&0xffffff)|0x65U<<24),.48));b.Freeze();return b;
        }
        static void Dot(DrawingContext d,Brush b,double x,double y,double w,double h){
            d.DrawEllipse(b,null,new Point(x,y),w,h);
        }
        static void Line(DrawingContext d,Pen p,double x,double y,double xx,double yy){
            d.DrawLine(p,new Point(x,y),new Point(xx,yy));
        }
        static void Box(DrawingContext d,Brush b,Pen edge,double x,double y,double w,double h,double r){
            d.DrawRoundedRectangle(b,edge,new Rect(x,y,w,h),r,r);
        }
        static void At(DrawingContext d,double x,double y,double scale){
            d.PushTransform(new MatrixTransform(scale,0,0,scale,x,y));
        }
        static readonly Brush sky=ColorRun(0xFF5888D7,0xFF81D6ED,0xFFFFEECD),
            snow=B(0xFFFFFBEA),white=B(0xFFFFFFFF),mist=B(0x64FFFFFF),
            glacier=ColorRun(0xFFC1D8F8,0xFF8FAEE5,0xFF80A0CF),
            plumes=ColorRun(0xFFFFFCED,0xFFEAF5FD,0xFFC1DCF4),
            blanket=ColorRun(0xFFFFFFFF,0xFFF7FCFE,0xFFD1E9FF),
            wind=ColorRun(0xFFCEE7FC,0xFFAFCBFA,0xFF87ABD9),
            dawn=Aura(0xFFFFF9B9),light=Aura(0xFFFFCF68),
            balloon=ColorRun(0xFFFFA876,0xFFF27472,0xFFBC4776),
            honey=B(0xFFFDCC72),gold=ColorRun(0xFFFFF79F,0xFFFFD65B,0xFFFFA124),
            ink=B(0xFF743C34),pink=B(0xFFF88E7F),starShade=B(0xFFDF6F23),
            purple=ColorRun(0xFFB1A5E2,0xFF827AC2,0xFF545394),
            dark=B(0xFF313768),shade=B(0x4B44669D),sparkle=B(0xFFFFF2B1),
            sleepy=B(0xFFC4B0DD),prompt=ColorRun(0xFF169489,0xFF087377,0xFF005771),
            bubble=B(0xD1294576);
        static readonly Pen bird=P(0xA24580B0,2.4),subtle=P(0x80FFFFFF,1.4),
            starEdge=P(0xFFE47A18,1.85),cloudEdge=P(0xFF3C437F,2.2),
            trim=P(0xFFFFFFFF,1.6),rope=P(0xFF8F5971,1.3),shine=P(0xFFFFFCE5,2.5),
            thin=P(0xFB6C536E,1.95),stripe=P(0x74A4BFE2,1.65),brow=P(0xFF343061,2.7);
        static readonly Geometry glint=Shape("M0,-1 Q.07,-.13 .75,0 Q.09,.08 0,1 Q-.06,.13 -.75,0 Q-.09,-.13 0,-1Z"),
            star=Shape("M-4,-23 Q0,-31 4,-23 L10,-13 Q11,-11 14,-11 L24,-9 Q32,-8 26,-1 L17,8 Q16,10 17,14 L19,23 Q20,30 13,26 L3,20 Q0,18 -3,20 L-13,26 Q-21,30 -19,23 L-17,13 Q-16,10 -18,8 L-26,-1 Q-32,-8 -24,-9 L-13,-11 Q-11,-11 -10,-13Z"),
            cloud=Shape("M-56,17 C-81,15 -77,-9 -53,-8 Q-49,-30 -29,-21 C-18,-54 24,-50 29,-21 Q52,-29 53,-8 C79,-11 83,15 58,16Z"),
            ranges=Shape("M0,82 L0,65 Q22,42 42,40 L77,7 Q86,-3 93,5 L128,40 L167,15 Q175,10 184,20 L231,58 L261,42 L296,66 L315,75 L342,51 L360,65 L360,82Z"),
            peak=Shape("M58,25 L77,7 Q86,-3 93,5 L116,28 L91,18 L82,29 L77,17Z"),
            fabric=Shape("M-9,25 C-18,13 -36,-4 -23,-22 C-13,-38 13,-38 23,-22 C36,-4 18,13 9,25Z"),
            sash=Shape("M-7,25 C-26,-9 -14,-33 0,-33 C14,-33 26,-9 7,25 L3,25 C8,-8 6,-29 0,-33 C-6,-29 -8,-8 -3,25Z"),
            storm=Shape("M-27,11 C-49,10 -48,-16 -30,-16 Q-26,-36 -10,-30 C-1,-48 28,-38 28,-18 C51,-20 49,12 31,11Z"),
            bolt=Shape("M-2,-2 L9,-2 L3,7 L11,7 L-4,24 L-2,13 L-10,13Z"),
            puff=Shape("M-55,0 C-64,-21 -40,-24 -32,-19 C-26,-51 16,-43 22,-20 Q48,-35 55,0 L55,38 L-55,38Z"),
            chevron=Shape("M-8,4 L0,-4 L8,4");
        static readonly FormattedText jumpText=new FormattedText("起跳",System.Globalization.CultureInfo.GetCultureInfo("zh-CN"),
            FlowDirection.LeftToRight,new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal),14,white,1);
        static void Twinkle(DrawingContext d,double x,double y,double size,Brush tone){
            if(size<.1)return;At(d,x,y,size);d.DrawGeometry(tone,null,glint);d.Pop();
        }
        static void Balloon(DrawingContext d,double x,double y,double size){
            At(d,x,y,size);
            Line(d,rope,-10,23,-6,35);Line(d,rope,10,23,6,35);
            d.DrawGeometry(balloon,rope,fabric);d.DrawGeometry(snow,null,sash);
            Box(d,honey,rope,-7,33,14,9,2);
            Box(d,honey,rope,-11,22,22,4,2);
            Dot(d,mist,-13,-21,4,6);d.Pop();
        }
        static double Cycle(double x,double w){return ((x%w)+w)%w;}
        static void Flock(DrawingContext d,double x,double y,double t,double size){
            At(d,x,y,size);
            double beat=-6+4*Math.Sin(t);
            for(int side=-1;side<=1;side+=2){
                Line(d,bird,0,0,side*6,beat);Line(d,bird,side*6,beat,side*12,beat+1);
            }
            d.Pop();
        }
        void Horizon(DrawingContext d,double u,bool calm){
            double drift=calm ? 0 : distance;
            d.DrawRectangle(sky,null,new Rect(0,0,672,378));
            Dot(d,dawn,563,79,140,140);Dot(d,snow,563,79,35,35);
            d.DrawEllipse(null,subtle,new Point(563,79),42,42);
            for(int j=0;j<7;j++){
                double x=Cycle(j*157+47-drift*.036,1099)-90;
                if(x>764)continue;
                d.PushOpacity(.56);
                At(d,x,85+Math.Sin(3.6*j)*38,.44+.13*(j%4));
                d.DrawGeometry(plumes,null,cloud);d.Pop();d.Pop();
            }
            for(int i=0;i<4;i++){
                At(d,i*360-((drift*.065)%360),155,1);
                d.DrawGeometry(glacier,null,ranges);d.DrawGeometry(snow,null,peak);d.Pop();
            }
            for(int i=0;i<11;i++){
                double x=Cycle(i*103+51-drift*.126,1133)-120;
                if(x>790)continue;
                At(d,x,236+Math.Sin(i*2.63)*10,1.48);
                d.DrawGeometry(plumes,null,puff);d.Pop();
            }
            double bx=Cycle(469-drift*.092,830)-50;
            Balloon(d,bx,81+5*Math.Sin(u*1.2),.89);
            Balloon(d,Cycle(bx+524,830)-50,119+4*Math.Sin(u),.51);
            for(int i=0;i<3;i++)Flock(d,Cycle(315-22*i-drift*.117,767)-35,70+i*8+(i%2)*10,u*4+i,.64+i*.09);
            d.DrawRectangle(wind,null,new Rect(0,271,672,107));
            for(int i=0;i<12;i++){
                double x=Cycle(i*93+45-drift*.37,1116)-109;
                if(x>780)continue;
                At(d,x,277+9*Math.Sin(4.12*i),1.11);
                d.DrawGeometry(blanket,null,puff);d.Pop();
            }
            d.DrawRectangle(blanket,null,new Rect(0,281,672,49));
            for(int j=0;j<16;j++){
                double x=Cycle(j*64-distance,1024)-60;
                if(x>733)continue;
                double y=329+Math.Cos(j*1.43)*7;
                Dot(d,blanket,x,y,47,23);
                Line(d,stripe,x-10,y-18,x+4,y-18);
                if(j%3==0)Line(d,subtle,x+8,y+26,x+24,y+26);
            }
            if(!calm)for(int i=0;i<12;i++){
                double w=Cycle(i*.31+u*.42,1);
                Twinkle(d,Cycle(i*119-distance*.46,741)-30,205+49*Math.Sin(i*4.52),3+2*Math.Sin(6.28*w),snow);
            }
        }
        static void Star(DrawingContext d,double x,double y,double t,bool calm){
            At(d,x,y,1);
            Dot(d,light,0,0,66,66);
            if(!calm){
                d.PushTransform(new RotateTransform(6*Math.Sin(t*3)));
                for(int i=0;i<5;i++){
                    double a=t*1.1+i*Math.PI*.4;
                    Twinkle(d,38*Math.Cos(a),38*Math.Sin(a),4.8+2.7*Math.Cos(4*a),i%2==0?white:sparkle);
                }
            }
            d.PushTransform(new TranslateTransform(0,3));d.DrawGeometry(starShade,starEdge,star);d.Pop();
            d.DrawGeometry(gold,starEdge,star);
            Line(d,shine,-21,-5,-10,-7);Line(d,shine,-9,-8,-3,-19);
            Dot(d,ink,-6,1,1.8,3.2);Dot(d,ink,6,1,1.8,3.2);
            Dot(d,pink,-10,5,3,1.6);Dot(d,pink,10,5,3,1.6);
            Line(d,thin,-2,5,0,6);Line(d,thin,0,6,2,5);
            if(!calm)d.Pop();
            d.Pop();
        }
        void Thunder(DrawingContext d,Gate c,double u,bool calm){
            // A cloud yields if the player reaches it on foot. Compress it
            // into the runway before the character and cloud can overlap.
            double k=c.settled?Ease((G.Time-c.burst)/.39):0;
            k=Math.Max(k,c.squash);
            double y=Ground-18+(calm?0:Math.Sin(u*5+c.phase)*2);
            Dot(d,shade,c.x,Ground,34-9*k,5);
            At(d,c.x,y,1);
            if(c.settled && !calm){
                for(int i=0;i<8;i++){
                    double a=i*.78;
                    Dot(d,c.cleared?white:sleepy,k*50*Math.Cos(a),k*28*Math.Sin(a)-9,
                        7*(1-k),6*(1-k));
                }
            }
            d.PushOpacity(1-.8*k);
            d.PushTransform(new ScaleTransform(1+k*.25,1-k*.65,0,12));
            d.DrawGeometry(purple,cloudEdge,storm);
            Line(d,subtle,-34,-14,-30,-14);
            Line(d,subtle,-24,-21,-20,-25);
            Dot(d,white,-12,-10,6,6);Dot(d,white,9,-10,6,6);
            Dot(d,dark,-14,-10,2.7,3.9);Dot(d,dark,7,-10,2.7,3.9);
            Line(d,brow,-18,-18,-7,-14);Line(d,brow,5,-14,15,-18);
            Line(d,brow,-6,-2,-2,-4);Line(d,brow,-2,-4,2,-2);
            Dot(d,sleepy,-22,-3,4,2.1);Dot(d,sleepy,20,-3,4,2.1);
            At(d,2,4,.72);d.DrawGeometry(honey,cloudEdge,bolt);d.Pop();
            d.Pop();d.Pop();d.Pop();
        }
        void GateView(DrawingContext d,Gate c,double u,bool calm){
            if(c.x< -84 || c.x>756)return;
            Thunder(d,c,u,calm);
            double y=c.y+(calm?0:4*Math.Sin(2.65*u+c.phase));
            if(!c.settled){
                if(!calm)for(int j=0;j<4;j++){
                    double h=Cycle(j*.25+u*.71,1);
                    Twinkle(d,c.x+44+38*h,y+7*Math.Cos(5*h+c.phase),3.7*(1-h),snow);
                }
                Star(d,c.x,y,u+c.phase,calm);
            }else if(c.cleared && !calm){
                double p=Desktop.Clamp((G.Time-c.burst)/.62,0,1);
                if(p>=1)return;
                // Gold flecks leave the pickup at the collection point.
                for(int j=0;j<10;j++){
                    double a=.628*j,rad=28+65*(1-(1-p)*(1-p));
                    Twinkle(d,c.hitX+rad*Math.Cos(a),
                        y+rad*Math.Sin(a)-p*35,10*(1-p),j%3==0?white:honey);
                }
            }else if(!c.cleared){
                double p=Ease((G.Time-c.burst)/.31);
                if(p<1){
                    d.PushOpacity(1-p);At(d,c.x,y-p*48,1-p*.6);d.DrawGeometry(gold,starEdge,star);d.Pop();d.Pop();
                }
            }
        }
        void Guide(DrawingContext d,bool calm){
            // This entire range is safe on every course, including the
            // fastest gate and highest star. No cue is required to score.
            double t=SecondsToCloud;
            if(t>.85 || t<.055 || InAir)return;
            double k=Ease((.85-t)/.12)*Ease((t-.055)/.11);
            double y=342+(calm?0:2*Math.Sin(19*G.Time));
            d.PushOpacity(k);At(d,RunnerX,y,1);
            Box(d,shade,null,-39,-13,78,34,17);
            Box(d,prompt,trim,-39,-17,78,34,17);
            At(d,-18,-3,1);d.DrawGeometry(null,shine,chevron);d.Pop();
            At(d,-18,3,1);d.DrawGeometry(null,shine,chevron);d.Pop();
            d.DrawText(jumpText,new Point(-3,-10));d.Pop();d.Pop();
        }
        void Character(DrawingContext d,Sprites art,Companion buddy,bool calm){
            int suit=buddy.D8.Theme;
            double raised=Rise/Apex;
            double impact=G.Time-land;
            double landWeight=impact>=0 && impact<.18?Math.Sin(impact*Math.PI/.18):0;
            double theta=calm || air<0?0:-11*Math.Sin(2*Math.PI*air/JumpLength);
            Dot(d,shade,RunnerX,Ground+1,44-17*raised,6-2*raised);
            if(!calm){
                if(impact>=0 && impact<.32)for(int j=-2;j<=2;j++){
                    double a=impact/.32;
                    Dot(d,white,RunnerX+j*(11+28*a),Ground-4-68*a*(1-a),11*(1-a),9*(1-a));
                }
                for(int i=0;i<7;i++){
                    double lag=.044*(i+1);
                    if(air<lag)continue;
                    double x=RunnerX-41-speed*lag*.68,y=Ground-28-Height(air-lag);
                    Twinkle(d,x,y,7-.82*i,i%2==0?sparkle:white);
                }
            }
            // Keep the costume's own sidelong walk on the takeoff arc.
            int cut=Sprites.ClassicCut(suit);
            double span=(suit==0?96:Sprites.Cycle103(cut))*160/192;
            var step=TownStep105.Home;
            step.Direction=1;step.Distance=span*(stride%1);
            var inkPose=step.Stride(suit);
            var img=art.Resolve102(inkPose,suit,buddy.D8.Style,buddy.Book.Wear,buddy.Worn+1,false,false);
            double y0=Ground-Rise+5+(calm?0:2*landWeight);
            d.PushTransform(new RotateTransform(theta,RunnerX,y0-60));
            d.DrawImage(img,new Rect(RunnerX-60,y0-130,120,130));d.Pop();
        }
        void Progress(DrawingContext d,bool calm){
            const double travel=.56;
            bool fly=!calm && !G.Won && G.Score>0 && G.HitAge<travel;
            Box(d,bubble,subtle,15,14,173,34,17);
            for(int i=0;i<6;i++){
                bool done=i<G.Score-(fly?1:0);
                double a=!calm && done && i==G.Score-1?Math.Max(0,1-Math.Abs(G.HitAge-travel)/.34):0;
                At(d,36+26*i,30,.334+.095*a);
                d.DrawGeometry(done?gold:mist,done?starEdge:trim,star);d.Pop();
            }
            if(!fly)return;
            foreach(var c in gates){
                if(!c.cleared || G.Time-c.burst>=travel)continue;
                double end=36+26*(G.Score-1);
                double fromY=c.y+4*Math.Sin(2.65*c.burst+c.phase);
                // Curve out past the ears first, then into the next slot.
                for(int j=5;j>=0;j--){
                    double p=(G.HitAge-j*.025)/travel;
                    if(p<0)continue;
                    double q=1-p;
                    double x=q*q*c.hitX+2*q*p*246+p*p*end;
                    double y=q*q*fromY+2*q*p*46+p*p*30;
                    if(j!=0){Twinkle(d,x,y,7-j*.82,snow);continue;}
                    Dot(d,light,x,y,30,30);
                    At(d,x,y,.68-.346*p);d.DrawGeometry(gold,starEdge,star);d.Pop();
                }
            }
        }
        internal override void Draw(DrawingContext d,Sprites art,Companion fox,bool calm){
            double u=calm?0:G.Time;
            Horizon(d,u,calm);
            foreach(var c in gates)GateView(d,c,u,calm);
            Character(d,art,fox,calm);
            Progress(d,calm);Guide(d,calm);
        }
    }
}
