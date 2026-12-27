using System;

namespace Xiaobing
{
    // A single, bounded shoulder and neck transition. Keep the displacement
    // and velocity of the pose that actually reached the screen. No pictures,
    // queued gestures, timers or previous outfits are retained.
    internal sealed class GestureBridge106
    {
        bool ready;
        Move last;
        int suit;
        long stamp,start;
        double lastX,lastY,vx,vy,dx,dy,inX,inY,span,lastMark;

        internal void Reset(){ready=false;span=0;vx=vy=0;}
        internal bool Active(long now){return ready && now>=start && now-start<span;}

        static bool Anchored(Move m){
            return m==Move.Jump || m==Move.Land || m==Move.Rise || m==Move.Pivot ||
                   m==Move.Brake || m==Move.Carry || m==Move.Sleep || m==Move.Wake;
        }
        static double Cubic(double delta,double velocity,double t){
            // Hermite boundary conditions: the incoming velocity decays to
            // zero exactly when the next gesture becomes fully responsible.
            double remain=1-t;
            return remain*remain*((1+2*t)*delta+t*velocity);
        }
        internal void Align(ref Ink102 pose,int theme,long now,bool enabled){
            if(!enabled || pose.walk || Anchored(pose.move) || pose.key.Row==9 || pose.key.Row==10){
                Reset();return;
            }
            var painted=theme>0?Sprites.FittedFrame106(pose.key,theme,pose.phase):pose.key;
            var pin=TouchMap102.Fit(painted);
            if(pin.sleep || pin.side || pin.back){Reset();return;}
            double x=pin.x+pose.headX+pose.look110;
            double y=pin.y+pose.headY;
            long gap=now-stamp;
            if(!ready || gap<0 || gap>245 || theme!=suit)Reset();
            else if(last!=pose.move || pose.sample106>=1 && lastMark-pose.sample106>.65){
                start=now;
                span=pose.move==Move.Idle?185:Math.Min(165,Animation.Get(pose.move).Duration*.20);
                dx=Desktop.Clamp(lastX-x,-9,9);
                dy=Desktop.Clamp(lastY-y,-9,9);
                inX=Desktop.Clamp(vx*span,-5,5);
                inY=Desktop.Clamp(vy*span,-5,5);
            }
            if(Active(now)){
                double t=(now-start)/span;
                double a=Cubic(dx,inX,t),b=Cubic(dy,inY,t);
                x+=a;y+=b;pose.headX+=a;pose.headY+=b;
                // The ribs settle slightly behind the head on a change of task.
                pose.breath+=.14*Math.Sin(Math.PI*t)*Math.Min(1,(Math.Abs(dx)+Math.Abs(dy))/8);
            }
            if(ready && gap>0){
                double mix=1-Math.Exp(-gap/42.0);
                vx+=(Desktop.Clamp((x-lastX)/gap,-.070,.070)-vx)*mix;
                vy+=(Desktop.Clamp((y-lastY)/gap,-.070,.070)-vy)*mix;
            }
            stamp=now;last=pose.move;suit=theme;lastX=x;lastY=y;lastMark=pose.sample106;ready=true;
        }
    }
}
