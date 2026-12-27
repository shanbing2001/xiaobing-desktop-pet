using System;
using System.Collections.Generic;
using System.Windows;

namespace Xiaobing
{
    public sealed partial class Diary
    {
        GlideOptions glide;
        public GlideOptions Glide
        {
            get {return glide??(glide=new GlideOptions());}
            set {glide=value??new GlideOptions();glide.Normalize();}
        }
    }

    public sealed class GlideOptions
    {
        public bool Rail=true, Peep=true, Climb, Perch, Travel, Gravity, Avoid=true;
        public int Range=1;
        internal void Normalize(){if(Range<0 || Range>3)Range=1;}
        internal double Reach {get{return Range==0?120:Range==2?640:Range==3?Double.PositiveInfinity:320;}}
        internal bool Enabled(int index)
        {
            switch(index)
            {
                case 0:return Rail;
                case 1:return Peep;
                case 2:return Climb;
                case 3:return Perch;
                case 4:return Travel;
                case 5:return Gravity;
                case 6:return Avoid;
                default:return false;
            }
        }
        internal void Toggle(int index)
        {
            switch(index)
            {
                case 0:Rail=!Rail;break;
                case 1:Peep=!Peep;break;
                case 2:Climb=!Climb;break;
                case 3:Perch=!Perch;break;
                case 4:Travel=!Travel;break;
                case 5:Gravity=!Gravity;break;
                case 6:Avoid=!Avoid;break;
            }
        }
        internal Rect Limit(Rect fox,Rect work)
        {
            if(Range==3)return work;
            fox.Inflate(Reach,Reach);fox.Intersect(work);
            return fox;
        }
    }

    internal enum GlideKind { Rail, Peep, Climb, Perch, Travel, Bounce }

    // Desktop coordinates are WPF DIPs throughout. Travel is allowed only
    // through a shared strip wide enough for the whole pet, never a gap.
    internal struct GlideScreen
    {
        internal readonly Rect Bounds,Work;
        internal GlideScreen(Rect bounds,Rect work){Bounds=bounds;Work=work;}
        internal int RailSide
        {
            get
            {
                double l=Work.Left-Bounds.Left,r=Bounds.Right-Work.Right;
                double t=Work.Top-Bounds.Top,b=Bounds.Bottom-Work.Bottom;
                double gap=Math.Max(Math.Max(l,r),Math.Max(t,b));
                if(gap<=1 || gap==b)return 0;
                return gap==t?1:gap==l?2:3;
            }
        }
        internal bool Bridge(Rect other,Rect fox,double reach,out Point entry,out Point goal)
        {
            entry=goal=fox.Location;
            if(other.Width<fox.Width || other.Height<fox.Height)return false;
            bool right=Math.Abs(Work.Right-other.Left)<.01,left=Math.Abs(Work.Left-other.Right)<.01;
            bool below=Math.Abs(Work.Bottom-other.Top)<.01,above=Math.Abs(Work.Top-other.Bottom)<.01;
            if(!right && !left && !below && !above)return false;
            double low=left||right?Math.Max(Work.Top,other.Top):Math.Max(Work.Left,other.Left);
            double high=left||right?Math.Min(Work.Bottom,other.Bottom)-fox.Height:Math.Min(Work.Right,other.Right)-fox.Width;
            if(high<low)return false;
            if(left || right)
            {
                entry.Y=goal.Y=Desktop.Clamp(fox.Y,low,high);
                double edge=right?other.Left:other.Right-fox.Width;
                double extra=Math.Min(126,Math.Min(other.Width-fox.Width,reach-Math.Abs(edge-fox.X)));
                if(extra<0)return false;
                goal.X=edge+(right?extra:-extra);
            }
            else
            {
                entry.X=goal.X=Desktop.Clamp(fox.X,low,high);
                double edge=below?other.Top:other.Bottom-fox.Height;
                double extra=Math.Min(94,Math.Min(other.Height-fox.Height,reach-Math.Abs(edge-fox.Y)));
                if(extra<0)return false;
                goal.Y=edge+(below?extra:-extra);
            }
            return Math.Abs(goal.X-fox.X)<=reach && Math.Abs(goal.Y-fox.Y)<=reach;
        }
    }

    internal struct GlideSample
    {
        internal Point Position;
        internal double Offset;
        internal Frame Pose;
    }

    // All legs are sampled against the monotonic clock. Even at reduced
    // cadence, the final frame and horizontal/vertical bounds are exact.
    internal sealed class GlideRoute
    {
        sealed class Leg
        {
            internal Point A,B;
            internal double StartOffset,EndOffset;
            internal Move Pose;
            internal int Start,Duration;
            internal double FallTime;
        }
        readonly List<Leg> legs=new List<Leg>();
        readonly Rect fox;
        readonly double scale;
        Point at;
        double offset;
        internal readonly GlideKind Kind;
        internal Point Home {get{return fox.Location;}}
        internal Point Target {get;private set;}
        internal int Duration {get;private set;}
        internal bool Settle,Returning;
        internal bool StartsLeft102
        {
            get{
                foreach(var leg in legs)
                    if(leg.B.X!=leg.A.X)return leg.B.X<leg.A.X;
                return false;
            }
        }

        GlideRoute(GlideKind kind,Rect window,double zoom)
        {
            fox=window;scale=zoom;Kind=kind;at=Target=Home;
        }
        void Add(Point end,Move m,int duration,double nextOffset=0,double fallTime=0)
        {
            legs.Add(new Leg{A=at,B=end,Pose=m,Duration=duration,Start=Duration,
                StartOffset=offset,EndOffset=nextOffset,FallTime=fallTime});
            at=end;offset=nextOffset;Duration+=duration;
        }
        void Wait(Move m,int ms){Add(at,m,ms,offset);}
        void Go(Point next,bool fast=false)
        {
            Vector v=next-at;
            if(v.Length<.01)return;
            Move pose=Math.Abs(v.Y)>Math.Abs(v.X)*1.3?Move.Jump:v.X<0?Move.Left:Move.Right;
            double speed=pose==Move.Jump?520:fast?350:174;
            // Long trips use a brisker gait without clipping across a large monitor.
            speed=Math.Max(speed*(.72+.28*scale),Math.Min(710,v.Length/2.65));
            Add(next,pose,(int)Math.Max(260,1000*v.Length/speed));
        }
        void Fall(Point floor,double gravity)
        {
            double flight=Math.Sqrt(2*Math.Max(0,floor.Y-at.Y)/gravity)*1000;
            if(flight>0)Add(floor,Move.Land,(int)Math.Ceiling(flight*1.625),0,flight);
            Wait(Move.Land,295);
        }
        internal static GlideRoute Drop(Rect fox,Rect area,double scale,bool demo)
        {
            if(!Fits(fox,area))return null;
            var route=new GlideRoute(GlideKind.Bounce,fox,scale){Settle=!demo};
            Point target=new Point(fox.X,area.Bottom-fox.Height);
            if(demo)
            {
                // Even when already on the floor a preview includes a short toss.
                Point top=new Point(fox.X,Math.Max(area.Top,fox.Y-116*scale));
                if(top.Y<fox.Y)route.Add(top,Move.Jump,350);
            }
            if(target.Y-route.at.Y<5)return null;
            route.Target=target;
            route.Fall(target,2100);
            if(demo){route.Wait(Move.Idle,460);route.Go(route.Home);}
            return route;
        }
        static bool Fits(Rect fox,Rect work)
        {
            if(work.Width<fox.Width || work.Height<fox.Height)return false;
            // The HWND's pixel rounding can shift fractional DIPs by half a pixel.
            work.Inflate(1,1);
            return work.Contains(fox);
        }
        internal static GlideRoute Plan(GlideKind kind,Rect fox,GlideScreen screen,double scale,
            double reach,Rect ledge,Rect neighbor,bool alternate)
        {
            Rect work=screen.Work;
            if(!Fits(fox,work))return null;
            if(kind==GlideKind.Bounce)return Drop(fox,work,scale,true);
            var r=new GlideRoute(kind,fox,scale);
            Point home=fox.Location,entry=home,target=home;
            double xMax=work.Right-fox.Width,yMax=work.Bottom-fox.Height;
            int dir=(fox.X-work.Left<=xMax-fox.X)!=alternate?-1:1;
            r.Wait(Move.Rise,Animation.Get(Move.Rise).Duration);
            if(kind==GlideKind.Rail)
            {
                int side=screen.RailSide;
                bool across=side<2;
                if(across)entry.Y=side==0?yMax:work.Top;
                else entry.X=side==2?work.Left:xMax;
                double p=across?home.X:home.Y,lo=across?work.Left:work.Top,hi=across?xMax:yMax;
                bool positive=(hi-p>=p-lo)!=alternate;
                double step=Math.Min(reach,Math.Min(205*scale,positive?hi-p:p-lo));
                if(step<34)return null;
                target=entry;
                if(across)target.X+=positive?step:-step;else target.Y+=positive?step:-step;
                r.Go(entry);r.Go(target);r.Wait(Move.Slow,880);r.Go(entry);
            }
            else if(kind==GlideKind.Peep || kind==GlideKind.Climb)
            {
                entry.X=dir<0?work.Left:xMax;
                double inset=(fox.Width-Sprites.W*scale)*.5;
                if(kind==GlideKind.Peep)
                {
                    target=entry;r.Go(entry);
                    // Slide the sprite inside its own clipped window. Even on
                    // adjoining monitors the hidden portion never leaks across.
                    r.Add(entry,Move.Peep,430,dir*(inset+97*scale));
                    r.Add(entry,Move.Peep,380,dir*(inset+48*scale));
                    r.Wait(Move.Peep,1250);
                    r.Add(entry,Move.Peep,450);
                }
                else
                {
                    double rise=Math.Min(reach,Math.Min(164*scale,yMax-work.Top));
                    if(rise<38)return null;
                    entry.Y=Math.Min(yMax,Math.Max(home.Y,work.Top+rise));
                    target=new Point(entry.X,entry.Y-rise);r.Go(entry);
                    double grip=dir*(inset+16*scale);
                    r.Add(entry,Move.Climb,285,grip);
                    r.Add(target,Move.Climb,1340,grip);
                    r.Wait(Move.Peep,580);
                    r.Fall(entry,455);r.Add(entry,Move.Idle,230);
                }
            }
            else if(kind==GlideKind.Perch)
            {
                // The transparent margins of the fox window may be broader
                // than the ledge. Keep the body and paws on the visible span.
                double margin=80*scale;
                if(ledge.IsEmpty || ledge.Height<82 || ledge.Top<work.Top+fox.Height ||
                    ledge.Top>work.Bottom-24)return null;
                double lo=Math.Max(work.Left,ledge.Left+margin-fox.Width*.5);
                double hi=Math.Min(xMax,ledge.Right-margin-fox.Width*.5);
                if(hi<lo)return null;
                target=new Point(alternate?(home.X<(lo+hi)*.5?hi:lo):Desktop.Clamp(home.X,lo,hi),ledge.Top-fox.Height);
                r.Go(target,true);r.Wait(Move.Idle,850);r.Wait(Move.Slow,1850);r.Wait(Move.Idle,950);
                if(home.Y>target.Y+55 && Math.Abs(home.X-target.X)<120)r.Fall(home,1900);
            }
            else if(kind==GlideKind.Travel)
            {
                if(!screen.Bridge(neighbor,fox,reach,out entry,out target))return null;
                r.Go(entry);r.Go(target,true);r.Wait(Move.Wave,Animation.Get(Move.Wave).Duration);
                r.Go(entry,true);
            }
            else return null;
            if(Math.Abs(target.X-home.X)>reach || Math.Abs(target.Y-home.Y)>reach)return null;
            r.Target=target;r.Go(home,true);
            return r;
        }

        static double Ease(double u)
        {
            const double v=.21;
            return u<v?.5*u*u/(v*(1-v)):u>1-v?1-.5*(1-u)*(1-u)/(v*(1-v)):(u-.5*v)/(1-v);
        }
        static double BounceHeight(double time)
        {
            // Relative height above floor; speed after each impact is one
            // quarter the incoming speed. Three exact roots end in rest.
            if(time<=1)return 1-time*time;
            double dt=time-1;
            if(dt<=.5)return dt*(.5-dt);
            dt-=.5;
            return Math.Max(0,dt*(.125-dt));
        }
        internal GlideSample Sample(long elapsed)
        {
            elapsed=Math.Max(0,elapsed);
            foreach(var leg in legs)
            {
                long t=elapsed-leg.Start;
                if(t>=leg.Duration)continue;
                double u=t/(double)leg.Duration,f=Ease(u);
                long frameTime=t;
                var m=leg.Pose;
                Point p=leg.A+(leg.B-leg.A)*f;
                if(leg.FallTime>0)
                {
                    double phase=t/leg.FallTime;
                    p.Y=leg.B.Y-(leg.B.Y-leg.A.Y)*BounceHeight(phase);
                    if(phase<1)m=Move.Carry;
                    else frameTime=(long)(t-leg.FallTime);
                }
                else if(m==Move.Left || m==Move.Right)
                    frameTime=(long)(Math.Abs(p.X-leg.A.X)*Animation.Get(m).Duration/(105*scale));
                else if(m==Move.Jump)
                    frameTime=(long)(u*Animation.Get(m).Duration);
                return new GlideSample{Position=p,Pose=Animation.At(m,frameTime),
                    Offset=leg.StartOffset+(leg.EndOffset-leg.StartOffset)*f};
            }
            return new GlideSample{Position=at,Offset=offset,Pose=Animation.At(Move.Idle,0)};
        }

        internal Rect Body(long elapsed)
        {
            var s=Sample(elapsed);
            return new Rect(s.Position.X+fox.Width*.5+s.Offset-82*scale,
                s.Position.Y+PetView.TopSpace+6*scale,164*scale,200*scale);
        }
        internal bool Clear(Rect front,Point pointer)
        {
            // Prefer another direction when this route would cross an
            // active window or pointer. The current resting place is exempt.
            bool inside=front.IntersectsWith(Body(0));
            for(int ms=0;ms<Duration;ms+=45)
            {
                Rect body=Body(ms);
                if(!inside && body.IntersectsWith(front))return false;
                if(!body.IntersectsWith(front))inside=false;
                body.Inflate(34,31);
                if(body.Contains(pointer))return false;
            }
            return true;
        }
        internal void Retreat(long elapsed)
        {
            if(Returning || Settle)return;
            var here=Sample(elapsed);
            Point crossing=Home;
            if(Kind==GlideKind.Travel)
            {
                // Reverse through the same safe strip, even when displays
                // are vertically staggered and a diagonal would leave it.
                foreach(var leg in legs)
                    if(leg.B==Target && leg.A!=leg.B){crossing=leg.A;break;}
            }
            Returning=true;legs.Clear();at=here.Position;offset=here.Offset;Duration=0;
            if(Math.Abs(offset)>.1)Add(at,Move.Peep,260);
            if(Kind==GlideKind.Travel && crossing!=Home &&
                (Math.Abs(at.X-crossing.X)<.01 || Math.Abs(at.Y-crossing.Y)<.01))Go(crossing,true);
            Go(Home,true);
        }
    }
}
