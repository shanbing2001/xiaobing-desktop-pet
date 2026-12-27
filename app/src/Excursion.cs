using System;
using System.Windows;

namespace Xiaobing
{
    // A bounded round trip on the current display. Position is derived from elapsed
    // time, so missing a frame cannot accumulate drift or move the resting place.
    internal sealed class Excursion
    {
        internal bool Active { get; private set; }
        internal bool Chase { get; private set; }
        internal double X, Home, SnowX, SnowY, Angle;
        internal int Duration;
        internal bool SnowVisible;
        internal Frame Pose;
        internal long Started;
        double distance, scale;
        internal bool OutboundLeft {get{return distance<0;}}
        int outward, stop, rise;
        internal long JumpAge102;
        internal double Turn110(long t){
            return Desktop.Clamp((t-Started-rise-outward)/(double)Math.Max(1,stop),0,1);
        }

        internal bool Start(double home,double width,Rect screen,double zoom,bool chase,long t,bool transition=false,double pace=1)
        {
            double left=Math.Max(0,home-screen.Left);
            double right=Math.Max(0,screen.Right-width-home);
            double length=Math.Min((chase ? 222 : 155)*zoom,Math.Max(left,right));
            if(length<30) return false;
            distance=left>=right ? -length : length;
            X=Home=home;
            Started=t; Chase=chase; scale=zoom;
            outward=Math.Max(730,(int)(length*1000/((chase ? 132*scale : 87*scale)*Desktop.Clamp(pace,.75,1.25))));
            stop=chase ? Animation.Get(Move.Jump).Duration+280 : 920;
            rise=transition?Animation.Get(Move.Rise).Duration:0;
            Duration=2*outward+stop+rise;
            Active=true;
            Update(t); return true;
        }
        internal void Cancel() { Active=false; SnowVisible=false; }
        static double Ease(double v)
        {
            // Ramp velocity only at the ends, keeping a steady gait in the middle.
            return v<0.1 ? 5*v*v/0.9 : v>0.9 ? 1-5*(1-v)*(1-v)/0.9 : (v-0.05)/0.9;
        }
        internal void Update(long t,bool dressedTurn=false)
        {
            if(!Active) return;
            int dir=distance<0 ? -1 : 1;
            long dt=Math.Max(0,t-Started);
            if(dt>=Duration) { X=Home; Cancel(); return; }
            if(dt<rise){Pose=Animation.At(Move.Rise,dt);SnowVisible=false;return;}
            dt-=rise;
            long after=dt-outward;
            if(after<0)
            {
                X=Home+distance*Ease(dt/(double)outward);
                Pose=Animation.At(dir<0 ? Move.Left : Move.Right,Chase ? dt : dt*3/4);
            }
            else if(after<stop)
            {
                X=Home+distance;
                if(Chase && after>=280){JumpAge102=after-280;Pose=Animation.At(Move.Jump,JumpAge102);}
                else if(!Chase && rise>0 && (dressedTurn || after>=185 && after<785)){
                    // The painted look frames are frontal. Keep the incoming
                    // and outgoing profiles through the whole dressed turn.
                    int turn=dressedTurn?(int)(after*6/stop):(int)((after-185)/100);
                    Pose=new Frame(88,dir<0?turn:5-turn);
                }
                else Pose=Frame.Look(Chase ? 0 : (after<500 ? (dir<0 ? 13 : 3) : 0));
            }
            else
            {
                X=Home+distance*(1-Ease((after-stop)/(double)outward));
                Pose=Animation.At(dir<0 ? Move.Right : Move.Left,after-stop);
            }
            SnowVisible=Chase && after<555;
            if(SnowVisible)
            {
                double f=dt/(double)(outward+555);
                SnowX=dir*scale*(68*(1-f)+15*Math.Sin(3*Math.PI*f));
                SnowY=1+(PetView.TopSpace-20)*f+15*scale*f*f+4*Math.Sin(f*5*Math.PI);
                Angle=300*f;
            }
        }
    }
}
