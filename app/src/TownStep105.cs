using System;
using System.Windows;

namespace Xiaobing
{
    // Town positions are in stage units. A walking cycle lives in the original
    // 192 pixel painting. Its phase depends only on distance from the last
    // planted turn, including when the scene clock is sampled out of order.
    internal struct TownStep105
    {
        internal double X,Y,Distance,Look,Lean;
        internal int Direction;
        internal int Bearing111;
        internal double Length111,Progress111,Duration111;
        // Invert the acceleration ramp so a landing can be reconstructed from
        // distance alone. This also works after skipping frames or scrubbing.
        internal static double Time111(double distance)
        {
            if(distance<.125)return Math.Sqrt(Math.Max(0,distance)*.32);
            if(distance>.875)return 1-Math.Sqrt(Math.Max(0,1-distance)*.32);
            return .1+.8*distance;
        }
        internal static int Gather111(double progress)
        {
            return (int)Math.Round(8*S((.15-Math.Min(progress,1-progress))/.105));
        }
        internal static double S(double x){return Town95.Smooth(x);}
        internal static TownStep105 Home {get{return new TownStep105{X=270,Y=293};}}
        internal static double Travel(double s)
        {
            // Accelerate for one fifth of the leg, coast, then brake.
            s=Desktop.Clamp(s,0,1);
            if(s<.2)return s*s/.32;
            if(s>.8)return 1-(1-s)*(1-s)/.32;
            return (s-.10)/.8;
        }
        internal static TownStep105 Leg(double from,double to,double s,double seconds=1)
        {
            double dx=to-from,p=Travel(s),sign=Math.Sign(dx);
            var m=Home;
            m.Bearing111=(int)sign;m.Length111=Math.Abs(dx);m.Progress111=s;m.Duration111=seconds;
            m.X=from+dx*p;m.Distance=Math.Abs(dx)*p;
            m.Look=sign*S((1-s)/.27);
            if(Math.Abs(dx)>2 && s>.045 && s<.955)m.Direction=(int)sign;
            m.Lean=sign*1.85*Math.Sin(2*Math.PI*Desktop.Clamp(s,0,1));
            return m;
        }
        internal Ink102 Stride(int suit)
        {
            int cut=Sprites.ClassicCut(suit);
            double span=(cut==0?96:Sprites.Cycle103(cut))*(160.0/192);
            int step=(int)Math.Floor(Distance*64/span+.5)&63;
            var pose=Motion106.Step(Direction<0?Move.Left:Move.Right,cut==0?Distance/span:step/64.0,suit);
            if(cut==0 || Duration111<=0)return pose;
            int fold=Gather111(Progress111);
            if(fold>0){
                // Both directions meet the front-facing hold on collected
                // feet. Turn the head inward before the profile changes.
                pose.stance110=Between110.Stance(step,fold);
                double a=fold/8.0;
                pose.look110=-Direction*10*a;
                if(Sprites.FourPaws103(cut)){
                    double w=1-a;
                    pose.hip111*=w;pose.shoulder111*=w;pose.headX*=w;pose.headY*=w;
                    pose.body*=w;pose.tail*=w;pose.tilt*=w;pose.jewel*=w;
                }
                pose.headY+=5.2*a*(1-a);
                pose.eyeX-=.55*a*Direction;
                pose.tail+=2.4*a*(Progress111<.5?1:-1);
            }
            return pose;
        }
        internal static TownStep105 Enter(int lap,double u,bool calm,bool study)
        {
            double range=(calm?.47:1)*(study?111:140);
            if(lap==1)return Leg(270-range,270,u/(study?1.72:2.17),study?1.72:2.17);
            int side=(lap&1)==0?1:-1;
            double d=270+side*range*.46;
            u=study?u*1.37:u;
            if(u<1.08)return Leg(270,d,u/1.08,study?1.08/1.37:1.08);
            return Leg(d,270,(u-1.23)/1.08,study?1.08/1.37:1.08);
        }
        internal static TownStep105 Chase(int id,double u,double duration,double scale)
        {
            return ChaseLeg111(id,u,duration,scale,u<duration*.25?0:u<duration*.74?1:2);
        }
        internal static TownStep105 ChaseLeg111(int id,double u,double duration,double scale,int leg)
        {
            // A short front-facing hold separates the two profile drawings.
            // The butterfly, surf and petals stay just ahead of the nose.
            double reach=(id==10?58:id==55?67:id==51?72:85)*scale;
            double s=u/duration;
            if(leg==0)return Leg(270,270+reach,(s-.025)/.215,duration*.215);
            if(leg==1)return Leg(270+reach,270-reach,(s-.27)/.46,duration*.46);
            return Leg(270-reach,270,(s-.76)/.215,duration*.215);
        }
        internal static TownStep105 Trail(double u,double scale)
        {
            return TrailLeg111(u,scale,u<2.5?0:1);
        }
        internal static TownStep105 TrailLeg111(double u,double scale,int leg)
        {
            double stop=270-134*scale;
            if(leg==0)return Leg(270,stop,(u-.12)/2.22,2.22);
            return Leg(stop,270,(u-2.72)/2.22,2.22);
        }
        internal static bool Pursuit(int id)
        {return id==10 || id==27 || id==30 || id==46 || id==51 || id==55 || id==56;}
        internal static TownStep105 Resume(Point start,double s,double seconds=1)
        {
            var m=Leg(start.X,270,s,seconds);
            m.Y+=(start.Y-293)*(1-S(s*1.6));return m;
        }
    }
}
