using System;

namespace Xiaobing
{
    // Carry an outgoing gesture's velocity through a short neutral interval
    // without holding the next picture, its eyes, a click or a planted toe.
    internal sealed class FollowThrough110
    {
        Ink102 last;
        double earL,earR,tail,tilt,breath,tuft;
        long previous=-2000,start=-2000;
        internal bool Active(long t){return t-start<190;}
        internal void Follow(ref Ink102 p,long now,bool enabled){
            if(!enabled || now-previous>300 || now<previous){
                start=-2000;
            }else if(last.move!=p.move || last.walk!=p.walk){
                start=now;
                earL=Desktop.Clamp(last.earL-p.earL,-.62,.62);
                earR=Desktop.Clamp(last.earR-p.earR,-.62,.62);
                tail=Desktop.Clamp(last.tail-p.tail,-4.5,4.5);
                tilt=Desktop.Clamp(last.tilt-p.tilt,-1.35,1.35);
                breath=Desktop.Clamp(last.breath-p.breath,-.46,.46);
                tuft=Desktop.Clamp(last.tuft-p.tuft,-.7,.7);
            }
            if(Active(now)){
                double age=now-start;
                double follow=1-OutfitScore104.Smooth(age/190);
                double lead=1-OutfitScore104.Smooth(age/132);
                p.earL+=earL*lead;p.earR+=earR*lead;
                p.tail+=tail*follow;p.tuft+=tuft*follow;
                p.breath+=breath*lead;
                if(!p.walk && p.move!=Move.Jump && p.move!=Move.Land)p.tilt+=tilt*lead;
            }
            previous=enabled?now:-2000;
            last=p;
        }
    }

    internal static class Between110
    {
        static double Smooth(double q){return OutfitScore104.Smooth(q);}
        static double Mix(double a,double b,double u){return a+(b-a)*u;}
        static double Weight(double a,double b,double time){return Smooth((time-a)/(b-a));}

        // Only interpolate motion parameters, never composite neighbouring
        // paintings. Keep nonuniform key times (in particular impact and blink).
        internal static bool Preview(Move move){
            return move==Move.Rise || move==Move.Pivot || move==Move.Brake ||
                move==Move.Sleep || move==Move.Wake || move==Move.Wave || move==Move.Nuzzle ||
                move==Move.Stretch || move==Move.Rub || move==Move.Carry || move==Move.Paw ||
                move==Move.Hold || move==Move.Cuddle || move==Move.EarLeft || move==Move.EarRight;
        }
        internal static Ink102 Sample(Move m,double ms,int suit,int previous=0,bool reverse=true)
        {
            int length=Animation.Get(m).Duration;
            ms=Desktop.Clamp(ms,0,length-.0001);
            int i=NativeTrack.Index(m,(long)ms);
            int count=NativeTrack.Count(m);
            int j=Math.Min(count-1,i+1);
            long begin=NativeTrack.Time(m,i),end=i==j?length:NativeTrack.Time(m,j);
            double part=(ms-begin)/Math.Max(1,end-begin);
            int sub=(int)Desktop.Clamp(part*4,0,3);
            if(m==Move.Dress)return Ink102.Pose(m,i,suit,sub);
            if(m==Move.Left || m==Move.Right || m==Move.Stride){
                int n=(int)(64*ms/length);
                return Ink102.Pose(m,n/4,suit,n&3);
            }
            var a=Ink102.Pose(m,i,suit);
            bool rest=m==Move.Wake || m==Move.Sleep;
            if(j!=i){
                var b=Ink102.Pose(m,j,suit);
                // A small linear term keeps velocity through the passing
                // positions, the soft part eases into extremes.
                double u=part*.68+Smooth(part)*.32;
                a.headX=Mix(a.headX,b.headX,u);
                a.tilt=Mix(a.tilt,b.tilt,u);
                a.tail=Mix(a.tail,b.tail,u);
                a.breath=Mix(a.breath,b.breath,u);
                a.tuft=Mix(a.tuft,b.tuft,u);
                a.doze110=Mix(a.doze110,b.doze110,u);a.tip110=Mix(a.tip110,b.tip110,u);
                a.earL=Mix(a.earL,b.earL,u);a.earR=Mix(a.earR,b.earR,u);
                a.eyeX=Mix(a.eyeX,b.eyeX,u);a.eyeY=Mix(a.eyeY,b.eyeY,u);
                a.lid=Mix(a.lid,b.lid,Smooth(part));
                a.arc=Mix(a.arc,b.arc,u);a.jewel=Mix(a.jewel,b.jewel,u);
                a.hat=Mix(a.hat,b.hat,u);
                // Reach, takeoff and landing compensate for displacements
                // already baked into the key painting. Stay on its own side
                // of the silhouette boundary when that correction jumps.
                bool same=a.key.Row==b.key.Row && a.key.Column==b.key.Column;
                if(same || Math.Abs(a.reach-b.reach)<7)a.reach=Mix(a.reach,b.reach,u);
                if(same || Math.Abs(a.body-b.body)<6)a.body=Mix(a.body,b.body,u);
                if(same || Math.Abs(a.headY-b.headY)<7)a.headY=Mix(a.headY,b.headY,u);
                if(suit!=0 && b.phase>a.phase && m!=Move.Tongue){
                    double beat=Mix(a.phase,b.phase,part);
                    a.phase=(int)beat;a.between103=(int)(beat*4)&3;
                }
            }
            double t=ms/length;
            if(rest){
                // Change the painting only once the eyes are halfway to
                // the pillow. Reverse the path for waking before stretching.
                bool wake=m==Move.Wake;
                int span=wake?5:15;
                double midpoint=NativeTrack.Time(m,span)/(double)length;
                double q=wake?1-t:t,mid=wake?1-midpoint:midpoint;
                double down=.5*(Weight(mid-(wake?.31:.48),mid,q)+Weight(mid,mid+(wake?.26:.235),q));
                a.fold110=down+1;
                a.headY=0;
                a.lid=wake?1-Weight(.46,.82,t):Weight(.04,.35,t);
                a.tilt-=1.1*Math.Sin(down*Math.PI);
                a.breath+=.26*Math.Sin(down*Math.PI);
            }
            if(m==Move.Rise || m==Move.Pivot || m==Move.Brake)
                Route(ref a,m,suit,t,previous,reverse);
            return a;
        }
        internal static int Stance(int n,int fold){
            return 1+(n&63)+64*Math.Min(8,Math.Max(fold,0));
        }
        internal static void Route(ref Ink102 p,Move m,int suit,double t,int previous,bool reverse){
            int c=p.key.Column;
            bool turn=m==Move.Pivot,launch=m==Move.Rise;
            // Direction here is in the unmirrored cel. The final transform
            // for a left-facing rise or brake rotates its entire costume.
            double dir=turn && reverse?-1:1;
            bool front=turn?c==2 || c==3:launch?c<3:c>=3;
            double bob=turn?Math.Sin(Math.PI*t):Math.Sin(2*Math.PI*t);
            double load=launch?Weight(.01,.20,t)*(1-Weight(.20,.61,t)):
                turn?Math.Sin(Math.PI*t):Weight(0,.20,t)*(1-Weight(.2,.69,t));
            p.headY=(launch?4.9:3.2)*load-(launch?1.35:1)*Math.Sin(Math.PI*t);
            p.breath=.55*load;
            p.tilt=(turn?-dir:1)*(1.6*bob+1.15*load);
            p.eyeX=turn?-dir*Weight(.02,.21,t)*(1-Weight(.72,.97,t)):launch?.75*Math.Sin(Math.PI*t):-.55*load;
            p.tail+=(turn?-dir:1)*(turn?4.5:3.5)*Math.Sin(2*Math.PI*t)*Math.Sin(Math.PI*t);
            p.earL+=.43*load;p.earR+=.38*load;
            p.jewel=(turn?dir:1)*1.7*bob;
            if(suit==0)return;
            if(turn){
                double side=c<2?-1:1;
                if(front){
                    double w=Weight(.31,.69,t);
                    p.look110=dir*(1-2*w)*11.5;
                }else p.look110=-side*13*Weight(.04,.37,Math.Min(t,1-t));
            }else if(launch){
                p.look110=front?11*Weight(.22,.50,t):-13*(1-Weight(.50,.88,t));
            }else{
                p.look110=front?12*(1-Weight(.34,.72,t)):-12*Weight(.04,.34,t);
            }
            if(!front){
                bool outwards=launch || turn && t>=.5;
                double pull=turn?Weight(.0,.37,Math.Min(t,1-t)):launch?1-Weight(.48,.98,t):Weight(0,.36,t);
                p.stance110=Stance(outwards?0:previous,(int)Math.Round(8*pull));
                if(Sprites.FourPaws103(Sprites.ClassicCut(suit)))QuadMotion111.Settle(ref p,suit,pull);
            }
        }
    }
    internal sealed partial class Sprites
    {
        // Measure against the actual eye line on each outfit. Rotation,
        // ears and breathing remain independent of the vertical movement.
        static void Rest110(ref Ink102 p,Frame pose,int theme){
            double down=p.fold110-1;
            if(theme>0){
                int row=pose.Row;
                var upright=TouchMap102.Fit(new Frame(row,0));
                var asleep=TouchMap102.Fit(new Frame(row,5));
                var here=TouchMap102.Fit(pose);
                double delta=upright.y+(asleep.y-upright.y)*down-here.y;
                // As the spine folds, leave space below the muzzle for the
                // painted bib, pendant and bag rather than flattening them.
                p.headY+=Desktop.Clamp(delta*.86,-22,20);
                p.look110=Desktop.Clamp(upright.x+(asleep.x-upright.x)*down-here.x,-11,11);
            }else{
                int c=p.key.Row==13?p.key.Column:0;
                double depth=c>=3?42:c==2?16:0;
                p.headY+=Desktop.Clamp(42*down-depth,-19,18);
            }
        }
    }
}
