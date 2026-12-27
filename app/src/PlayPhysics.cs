using System;
using System.Windows;

namespace Xiaobing
{
    // Coordinates, radii and velocities are all in logical DIPs per second.
    // The pet collider uses the scaled fox artwork, not the speech bubble.
    internal sealed class PlayBody
    {
        internal const double Radius=32;
        internal readonly int Kind;
        internal bool Food {get{return Kind>=5;}}
        internal bool Orb {get{return Kind==0 || Kind==3;}}
        internal bool Flying {get{return Kind==1 || Kind==4;}}
        internal bool Active {get;private set;}
        internal bool Held {get;private set;}
        internal bool InMouth {get{return Food && Held && OverMouth(Position);}}
        internal Point Position {get;private set;}
        internal Point Mouth {get;private set;}
        internal Vector Speed {get;private set;}
        internal Rect Area {get;private set;}
        internal double Spin,ScaleX=1,ScaleY=1,Glow=1;
        internal long LastTouch {get;private set;}
        internal int Bounces {get;private set;}
        internal double Ground {get{return Area.Bottom-Radius;}}
        internal Point Home {get;private set;}
        int side;
        double scale,phase,squash;
        Point last,original;
        Vector offset;
        bool moved,touched;
        long clock,sample,after;
        internal PlayBody(int kind,Rect work,Point mouth,double zoom,long now)
        {
            Kind=kind;Area=work;Mouth=mouth;scale=zoom;
            side=mouth.X-work.Left>work.Right-mouth.X ? -1 : 1;
            Home=Position=Fit(new Point(mouth.X+side*(98*zoom+42),mouth.Y+(Food?8:Orb?59*zoom:-28)));
            LastTouch=clock=now;
        }
        Point Fit(Point p)
        {
            return new Point(Desktop.Clamp(p.X,Area.Left+Radius,Area.Right-Radius),Desktop.Clamp(p.Y,Area.Top+Radius,Ground));
        }
        internal bool OverMouth(Point p)
        {
            double dx=(p.X-Mouth.X)/Math.Max(24,39*scale),dy=(p.Y-Mouth.Y)/Math.Max(21,33*scale);
            return dx*dx+dy*dy<=1;
        }
        internal bool Expired(long t){return !Held && t-LastTouch>=45000;}
        internal void Grab(Point cursor,long t)
        {
            Held=true;Active=false;touched=false;moved=false;
            last=original=Position;offset=Position-cursor;Speed=new Vector();
            LastTouch=clock=sample=t;phase=0;
        }
        internal void Pull(Point cursor,long t)
        {
            if(!Held)return;
            Position=Fit(cursor+offset);
            if((Position-original).Length>5)moved=true;
            LastTouch=t;
            if((Position-last).Length<.25 || t-sample<7)return;
            double dt=Math.Max(7,t-sample)/1000.0;
            Vector instantaneous=(Position-last)/dt;
            double mix=Math.Min(1,dt*32);
            Vector v=Speed*(1-mix)+instantaneous*mix;
            if(v.Length>1650)v*=1650/v.Length;
            Speed=v;
            Spin=Desktop.Clamp(v.X*.027,-27,27);
            sample=t;last=Position;
        }
        internal bool Release(Point cursor,long t)
        {
            if(!Held)return false;
            Pull(cursor,t);
            bool meal=InMouth && moved;
            Held=false;clock=LastTouch=t;Active=true;phase=0;
            if(t-sample>95)Speed=new Vector();
            if(Food)Speed=new Vector();
            else if(!moved)
            {
                // A click is an accessible short throw aimed at the paws.
                Point dest=new Point(Mouth.X+side*20*scale,Mouth.Y+36*scale);
                const double dt=.52;
                Vector kick=(dest-Position)/dt;
                if(Orb)kick.Y-=Gravity*dt/2;
                // Counter the wand's return spring on a click. A drag keeps the
                // measured hand speed, even for a very soft flick.
                if(Kind==2)kick*=5.1;
                Speed=kick;
            }
            return meal;
        }
        double Gravity {get{return Kind==3?1350:1130;}}
        void Bounce(double dt)
        {
            var v=Speed;Point p=Position;
            v.Y+=Gravity*dt;
            p+=v*dt;
            double spring=Kind==3?.78:.36;
            if(p.X<=Area.Left+Radius && v.X<0 || p.X>=Area.Right-Radius && v.X>0)v.X=-v.X*spring;
            if(p.Y<=Area.Top+Radius && v.Y<0)v.Y=-v.Y*spring;
            if(p.Y>=Ground)
            {
                if(v.Y>42)
                {
                    Bounces++;squash=Math.Min(.18,v.Y*.00020);
                    v.Y=-v.Y*spring;
                    v.X*=Kind==3?.91:.7;
                }
                else
                {
                    v.Y=0;
                    v.X*=Math.Exp(-dt*(Kind==3?1.8:3.7));
                    if(Math.Abs(v.X)<3){v.X=0;Active=false;}
                }
            }
            Spin=(Spin+v.X*dt*2.3)%360;
            Position=Fit(p);Speed=v;
        }
        void Float(double dt)
        {
            Point goal=Home;
            double k=Food?62:Kind==2?43:11;
            if(Flying)
            {
                bool moth=Kind==1;
                double u=phase*(moth?2.22:1.6);
                goal.X=Mouth.X+side*(Math.Cos(u)*(moth?104:83)*scale+(moth?63:51)*scale);
                goal.Y=Mouth.Y+(moth?44:51)*scale*Math.Sin(2*u)-19*scale;
                goal=Fit(goal);
            }
            var v=Speed+(goal-Position)*(k*dt);
            v*=Math.Exp(-dt*(Flying?3:Food?14:5));
            Point p=Fit(Position+v*dt);
            if(p.X==Position.X)v.X=0;
            if(p.Y==Position.Y)v.Y=0;
            Position=p;Speed=v;
            if(!Flying && (Home-p).Length<.65 && v.Length<4){Position=Home;Speed=new Vector();Active=false;}
        }
        bool Bat(long t)
        {
            // Entering the ellipse is one collision. Holding still never farms hits.
            var target=new Point(Mouth.X,Mouth.Y+scale*31);
            var d=Position-target;
            double x=d.X/(49*scale+17),y=d.Y/(55*scale+14);
            if(x*x+y*y>1.3){touched=false;return false;}
            if(touched || t<after || x*x+y*y>1)return false;
            touched=true;after=t+1500;
            if(!Held)
            {
                var impulse=new Vector(side*(Kind==0?155:250),Orb?-305:-128);
                Speed=impulse;Active=true;
            }
            return true;
        }
        internal bool Advance(long t)
        {
            if(t<=clock)return false;
            double step=Math.Min(.13,(t-clock)*.001);clock=t;
            bool hit=false;
            if(Held){if(!Food && moved)hit=Bat(t);}
            else while(step>0)
            {
                double dt=Math.Min(1.0/120,step);step-=dt;phase+=dt;
                squash*=Math.Exp(-dt*16);
                if(!Active)continue;
                if(Orb)Bounce(dt);else Float(dt);
                if(!Food && Bat(t))hit=true;
            }
            ScaleX=1+squash;ScaleY=1-squash;
            if(Kind==1)
            {
                ScaleX=.81+.19*Math.Cos(t*.023);
                if(!Held)Spin=Desktop.Clamp(Speed.X*.05,-26,26);
            }
            if(Kind==4){Glow=.85+.15*Math.Sin(t*.006);if(!Held)Spin=12*Math.Sin(t*.003);}
            if(Kind==2 && !Held)Spin=Desktop.Clamp(Speed.X*.12,-39,39);
            if(Food){if(!Held)Spin=0;if(InMouth){ScaleX=ScaleY=.77;Glow=.89;}else Glow=1;}
            return hit;
        }
    }
}
