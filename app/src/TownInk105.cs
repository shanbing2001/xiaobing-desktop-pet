using System;
namespace Xiaobing
{
    internal static class TownInk105
    {
        internal static Ink102 Sample(Move act,int id,TownStep105 step,Frame f,long t,double u,double phase,
            double a,double gx,double gy,int suit,bool busy,bool details)
        {
            if(step.Direction!=0)return step.Stride(suit);
            double part=Desktop.Clamp(u/phase,0,1);
            if(act==Move.Dress && suit>0 && details){
                int n=Math.Min(188,(int)(part*192));
                return Ink102.Pose(act,n/4,suit,n&3);
            }
            if(id==23 || id==34){
                if(u<1.35)return Motion106.Sample(Move.Sleep,u/1.35*Animation.Get(Move.Sleep).Duration,suit);
                if(phase-u<.78)return Motion106.Sample(Move.Wake,(.78-phase+u)/.78*Animation.Get(Move.Wake).Duration,suit);
                var nap=Ink102.Pose(Move.Sleep,NativeTrack.Count(Move.Sleep)-1,suit);
                nap.headY+=1.75*Math.Sin(3*u);nap.tail=1.2*Math.Sin(3*u-.4);
                return nap;
            }
            if(id<0 && (act==Move.Wave || act==Move.Stretch || act==Move.Yawn))
                return Motion106.Sample(act,part*Animation.Get(act).Duration,suit);
            bool look=f.Row==9 || f.Row==10;
            bool stride=TownStep105.Pursuit(id);
            bool hands=TownHands105.Carry(id);
            bool neutral=stride || id==5 || id==11 || id==12 || id==14 || id==32 || id==40 ||
                id==48 || id==50 || id==52 || id==15 || id==16 || id==17 || id==35 || id==37 || id==31 && u<=2.78;
            if(neutral || (hands && suit>0) || (busy && a<.015))f=new Frame(0,0);
            if(look || !busy || !details){
                if(!details)return new Ink102{key=f};
                if(look)return new Ink102{key=f,eyeX=gx,eyeY=gy,tilt=gx*1.25};
                return Motion106.Sample(Move.Idle,t%Animation.Idle.Duration,suit);
            }
            double beat=2*Math.PI*part;
            var p=new Ink102{key=f,move=act,phase=Math.Min(15,(int)(part*16))};
            double nod=0,turn=0,lean=0;
            switch(id){
                case 19:nod=3-2.5*Math.Cos(u*12);turn=2*Math.Sin(u*6);gy=.9;break;
                case 21:case 22:case 42:case 36:
                    gx=.83*Math.Sin(u*(id==22?7.4:2.85));gy=.93;turn=4*gx;nod=4+1.6*Math.Sin(u*6);break;
                case 40:turn=-7;nod=5+1.5*Math.Sin(5*u);lean=-4;break;
                case 43:case 44:
                    gx=.69*Math.Cos(u*4);gy=.86;turn=2*gx;nod=3+1.65*Math.Cos(14*u);break;
                case 33:case 45:case 18:case 28:nod=3-3*Math.Cos(2.7*u);gy=.85;break;
                case 15:
                    double roof=Town95.Smooth((u-.57)/1.55)-Town95.Smooth((u-2.45)/.8);
                    gx=-.92;gy=.85-1.45*roof-.44*Town95.Smooth((u-3.55)/.66);
                    turn=-5;nod=gy*4;lean=-2.4+roof*2.3;break;
                case 16:gx=.88;gy=.59;turn=3.9;nod=2.4+1.5*Math.Cos(2.8*u);break;
                case 14:turn=4.6*gx;nod=3.8*gy;lean=gx*2;break;
                case 50:case 31:case 5:turn=4;gy=.65;gx=.82;nod=3-2.7*Math.Cos(6*u);break;
                case 11:case 48:turn=3.4*Math.Sin(u*2.4);gy=-.35;nod=2.3*Math.Cos(u*4.8);break;
                case 52:turn=6*gx;lean=4*gx;nod=-3;break;
                case 17:case 37:
                    gx=TownCamp106.Look(u);turn=5.25*gx;gy=-.95;nod=-4.9;lean=1.9*gx;break;
                case 35:case 57:nod=-4;gy=-.91;lean=2.5*Math.Sin(u*2);break;
                case 12:case 32:gx=Math.Cos((u-2.6)*.97);turn=4*gx;nod=2+2*Math.Cos(4*u);break;
                case 25:turn=3*Math.Sin(18*u);p.tuft=.8*a*Math.Cos(u*18);break;
                case 54:nod=2-3*Town95.Smooth((u-1.15)/.4);gy=.31;break;
                default:turn=2.9*gx;nod=2.1*Math.Cos(2*beat);lean=2*Math.Sin(2*beat);break;
            }
            p.headY=a*nod;p.headX=a*turn;p.tilt=lean*a;
            p.breath=.6*Math.Cos(beat*2)*a;p.earR=.4*a*Math.Sin(beat*3);
            p.tail=4*a*Math.Sin(beat*2-.7);p.eyeX=gx*a;p.eyeY=gy*a;
            p.lid=a*Math.Max(0,1-Math.Abs(u-2.93)/.14);
            return p;
        }
    }
}
