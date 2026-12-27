using System;
using System.Windows;
using System.Windows.Media;
namespace Xiaobing
{
    internal enum Manner102 { Happy,Shy,Curious,Close,Safe,Sleepy,Excited }
    internal sealed partial class Companion
    {
        internal Manner102 Manner(long t)
        {
            var b=Book.Bond;
            int mood=Emotion(t);
            if(Asleep || mood==5 || (!b.Paused && b.Energy<24))return Manner102.Sleepy;
            if(mood==1 || mood==8)return Manner102.Shy;
            if(mood==3 || Stroking)return Manner102.Close;
            if(Action==Move.Jump || Action==Move.Applaud || mood==6 ||
               (!b.Paused && b.Joy>=82 && b.Energy>=64 && (b.Kind==1 || Warm95(t)>.3)))return Manner102.Excited;
            if(mood==2 || (!b.Paused && b.Curiosity>78 && Eyes.Current>=0))return Manner102.Curious;
            if(mood==0 || mood==9)return Manner102.Happy;
            if(!b.Paused && b.Kind==0 && Book.Points>=100 && Eyes.Current>=0)return Manner102.Close;
            return Manner102.Safe;
        }
        internal double Pace102(long t)
        {
            if(!TouchEnabled102)return 1;
            Manner102 m=Manner(t);
            return m==Manner102.Sleepy?.83:m==Manner102.Happy?1.09:m==Manner102.Excited?1.19:
                m==Manner102.Shy?.91:m==Manner102.Curious?1.04:1;
        }
    }
    internal sealed class Gait102
    {
        double foot;
        double oldX,oldY;
        int lastDirection;
        long stamp;
        internal long Settled=-9000;
        internal double Effort;
        internal int LastStep110;
        internal long Reversed110=-10000;
        internal int Between103 {get{return (int)(foot*64)&3;}}
        internal double Cycle106 {get{return foot;}}
        internal int Advance(int direction,double x,double y,double scale,long time,bool travelling,bool dressed,int cut=0)
        {
            double dt=Desktop.Clamp(time-stamp,0,110);
            if(direction==0 || direction!=lastDirection || time-stamp>360){
                if(lastDirection!=0 && direction==0)Settled=time;
                bool pivot=cut>0 && lastDirection!=0 && direction==-lastDirection && time-stamp<=180;
                if(pivot)Reversed110=time;
                // An immediate reversal during a mouse lead keeps the same
                // support foot. Mirror its ground position about mid-stance.
                // On a four-foot silhouette the front and rear stations
                // also exchange sides. Include their quarter-cycle offset.
                foot=pivot?((Sprites.FourPaws103(cut)?1.8125:1.5)-foot)%1:0;
                if(time-stamp>360){Effort=0;LastStep110=0;}
            }else{
                double dx=x-oldX,dy=y-oldY;
                double distance=Math.Sqrt(dx*dx+dy*dy)/Math.Max(.4,scale);
                // During stance each exposure travels one sixteenth of
                // the calibrated stride. Cap rapid leaps between updates.
                double speed=distance/Math.Max(1,dt);
                double stride=cut>0?Sprites.Cycle103(cut):(dressed?36:62)+Math.Max(0,speed-.095)*262;
                double cycles=travelling?Math.Min(distance/stride,dt/260):dt/680;
                foot=(foot+cycles)%1;
                Effort+=(Desktop.Clamp(speed*5.5,0,1)-Effort)*(1-Math.Exp(-dt/96));
            }
            if(direction!=0)LastStep110=(int)(foot*64)&63;
            oldX=x;oldY=y;stamp=time;lastDirection=direction;
            return (int)(foot*16);
        }
    }
    internal sealed partial class Desktop
    {
        readonly FollowThrough110 follow110=new FollowThrough110();
        readonly GestureBridge106 bridge106=new GestureBridge106();
        readonly Gait102 gait102=new Gait102();
        readonly Random ambient102=new Random();
        long flick102=3300,still102=-6000,express102,last102=-5000,move102=-3000,tail102=-5000;
        double nod102,tailWave102,ear102,delayX102,delayY102,heart102,turn102;
        bool earRight102;
        int seenSuit102=-1,seenStyle102=-1,priorRow102=-1,priorColumn102=-1;
        Move lastMove102;
        Ink102 ink;
        bool useInk102;
        // The gesture sampler owns input. Only the drawing clock advances here.
        void Choose102(ref Frame f,Touch100 eventState,long now)
        {
            useInk102=buddy.TouchEnabled102 && (f.Row<99 || buddy.Action==Move.Dress && buddy.D8.Theme>0 && f.Row==99);
            int special=eventState.Show==15?19:eventState.Show==7?20:eventState.Show==8?24:0;
            int theme=special==0?buddy.D8.Theme:special;
            int composed=buddy.D8.Style | (buddy.Book.Wear<<10);
            bool change=seenSuit102!=theme || seenStyle102!=composed;
            if(change){
                seenSuit102=theme;seenStyle102=composed;
                priorRow102=-1;lastPhase102=0;
                if(useInk102)art.Warm102(theme,buddy.D8.Style,buddy.Book.Wear);
            }
            if(!useInk102){lastPhase102=0;bridge106.Reset();return;}
            var action=buddy.Action;
            long age=Math.Max(0,buddy.Age(now));
            if(eventState.Opening && f.Row==3){action=Move.Wave;age=eventState.Intro-1940;}
            else if(trip.Active && f.Row==4){action=Move.Jump;age=trip.JumpAge102;}
            else if(trip.Active && f.Row==78){action=Move.Rise;age=now-trip.Started;}
            bool moving=NativeTrack.Walking(f);
            bool travelling=LeadingPaw || visit.Active || trip.Active || Gliding || eventState.Opening || Playing;
            int dir=moving?(f.Row==2?-1:1):0;
            gait102.Advance(dir,Left,Top,view.Scale,now,travelling,theme!=0,Sprites.ClassicCut(theme));
            var sense=buddy.Pointer102;
            var mood=buddy.Manner(now);
            double dt=Clamp(now-last102,0,128);last102=now;
            if(moving){
                action=dir<0?Move.Left:f.Row==87?Move.Stride:Move.Right;
                ink=Motion106.Step(action,gait102.Cycle106,theme);
                if(theme>0 && now-gait102.Reversed110<215){
                    double turn=1-OutfitScore104.Smooth((now-gait102.Reversed110)/215.0);
                    ink.headX-=dir*2.7*turn;
                    ink.tail+=3.6*turn;ink.tilt-=dir*1.6*turn;
                }
                if(travelling)tail102=now;
            }else if(trip.Active && f.Row==88){
                action=Move.Pivot;
                double progress=trip.Turn110(now);
                ink=new Ink102{key=f,move=action,phase=(int)(15*progress),between103=(int)(60*progress)&3};
                Between110.Route(ref ink,action,theme,progress,gait102.LastStep110,trip.OutboundLeft);
            }else if(f.Row==0 && action==Move.Idle){
                double cycle=mood==Manner102.Sleepy?5750:mood==Manner102.Excited?2710:4100;
                heart102=(heart102+dt/cycle)%1;
                int i=(int)(heart102*16);
                ink=Motion106.Sample(Move.Idle,heart102*Animation.Idle.Duration,theme);
                // Random blinking is independent from the breathing period.
                int col=f.Column>=2 && f.Column<=4?f.Column:(i>=5 && i<=11?1:0);
                if(sense.Close>.4)col=sense.Close>.75?3:2;
                ink.key=new Frame(0,col);
                ink.lid=col==3?1:col==2 || col==4?.5:0;
                ink.earL=0;
                ink.breath=.5-.5*Math.Cos(heart102*Math.PI*2);
                ink.headY=-4.3*ink.breath+(theme==0 && col==1?4:0);
                if(mood==Manner102.Safe && !buddy.Busy && !buddy.Working && buddy.FocusEnd==0 &&
                   buddy.D8.Voluntary && buddy.LifeEnabled && !buddy.Book.MutedInvites &&
                   !buddy.S100.QuietMind && !buddy.OnTrip && age>13000 && age%26000>16200 && age%26000<19000){
                    double rest=(age%26000-16200)/2800.0;
                    ink.headY+=Math.Pow(Math.Sin(Math.PI*rest),2)*7;
                    if(rest>.28 && rest<.74){ink.key=new Frame(0,3);ink.lid=1;}
                }
            }else{
                // When the companion is in work mode its logical action is
                // Idle. Route the visible performance on the same clock as the
                // foreground action, keeping the task timer entirely separate.
                if(action==Move.Idle && !eventState.Opening && !buddy.Asleep){
                    if(f.Row==32)action=Move.Code;
                    else if(f.Row==33)action=Move.Read;
                    else if(f.Row==39 && f.Column>=3)action=Move.StarForm;
                    else if(f.Row==38){action=Move.Slow;age%=14000;}
                    else if(f.Row==62){action=Move.Flutter;age=Math.Max(0,age%18700-7350);}
                    if(action!=Move.Idle)age%=Animation.Get(action).Duration;
                }
                bool same=f.Row==Animation.Get(action).Row && !eventState.Opening;
                if(eventState.Opening && f.Row==3)same=true;
                if(buddy.Asleep && age<Animation.Settle.Duration && !buddy.Book.PJs && buddy.Book.Seven.Sleep==0){
                    action=Move.Sleep;same=true;
                }
                // Preserve the particular painted variations chosen by the older
                // activity, sleep and toy systems after the new entrance ends.
                int length=Animation.Get(action).Duration;
                // Tick and render are sampled separately. Avoid exposing
                // a raw atlas column if the last frame straddles the end.
                if(same && action==Move.Dress)age=Math.Min(age,length-1);
                bool follow=same && (NativeTrack.Full(action) || !buddy.Asleep) && age<length &&
                    !(buddy.Stroking && sense.Close>.68 && age>700);
                if(follow){
                    double u=age/(double)length;
                    if(action!=Move.Jump && action!=Move.Land)
                        u+=(buddy.Pace102(now)-1)*.33*Math.Sin(Math.PI*u);
                    ink=Motion106.Sample(action,u*length,theme,gait102.LastStep110,true);
                }else{
                    if(f.Row!=priorRow102 || f.Column!=priorColumn102)still102=now;
                    ink=new Ink102{key=f,move=action,phase=NativeTrack.Phase(action,NativeTrack.Index(action,age%length))};
                    if(same && action!=Move.Idle && age<length){
                        Ink102 secondary=Motion106.Sample(action,age,theme);
                        ink.reach=secondary.reach;ink.tilt=secondary.tilt;ink.headY=secondary.headY;
                        ink.headX=secondary.headX;ink.tail=secondary.tail;
                    }
                    if(f.Row==9 || f.Row==10){
                        // Brief eye lead, followed by a small settling turn.
                        double u=Clamp((now-still102)/188.0,0,1);
                        ink.tilt=1.2*Math.Sin(Math.PI*u)*sense.LookX;
                    }
                    if(buddy.Asleep){
                        double nap=now*Math.PI/3070;
                        ink.breath=.76*Math.Sin(nap);ink.headY=-Math.Sin(nap)*1.6;
                    }
                }
            }
            if(!moving && theme>0 && action==Move.Dress && ink.key.Row==99){
                // Breathe through both ends of a performance. Otherwise the
                // chest and tail snap to rest on the first and last frames.
                double s=(ink.special104+.25*ink.between103)/47.0;
                double blend=1-OutfitScore104.Smooth(Math.Min(s,1-s)/.14);
                heart102=(heart102+dt/4100.0)%1;
                double breath=.5-.5*Math.Cos(heart102*Math.PI*2);
                Ink102 rest=Ink102.Pose(Move.Idle,(int)(heart102*16),theme);
                ink.headY-=4.3*breath*blend;
                ink.headX+=rest.headX*blend;
                ink.tilt+=rest.tilt*blend;
                ink.breath+=(breath-ink.breath)*blend;
                ink.tail+=rest.tail*blend;
            }
            if(action!=lastMove102){
                move102=now;lastMove102=action;
            }
            if(!moving && now-move102<210 && buddy.Book.Link.Soft && !buddy.Asleep){
                double q=(now-move102)/210.0;
                ink.headY+=2.3*Math.Sin(Math.PI*q)*(1-q);
                if(action==Move.Carry)ink.headY-=4*Math.Sin(Math.PI*q);
            }
            // Smooth the post-run follow-through and use independent ear clocks.
            if(now>=flick102){
                earRight102=ambient102.Next(2)==0;express102=now;
                flick102=now+(buddy.Asleep?ambient102.Next(6500,16900):ambient102.Next(3100,9250));
            }
            if(express102>0 && now-express102<400){
                double q=(now-express102)/400.0;
                double pulse=(buddy.Asleep?.53:.93)*Math.Sin(Math.PI*q)*Math.Cos(2.4*Math.PI*q);
                if(earRight102)ink.earR+=pulse;else ink.earL+=pulse;
            }
            bool safe=buddy.Asleep || buddy.Working || buddy.FocusEnd>0 || buddy.Book.MutedInvites;
            double k=1-Math.Exp(-dt/179.0);
            double affection=buddy.Book.Bond.Paused?0:Math.Min(1,buddy.Book.Points/280.0);
            double desire=mood==Manner102.Curious?-.59:mood==Manner102.Shy?.6:0;
            ear102+=(desire-ear102)*k;
            nod102+=((mood==Manner102.Shy?3.8:mood==Manner102.Sleepy?1.5:mood==Manner102.Close?-2:0)-nod102)*k;
            double wave=mood==Manner102.Excited?5:mood==Manner102.Happy?3.3:mood==Manner102.Sleepy?.4:1.5;
            if(safe)wave*=.4;
            tailWave102+=((Math.Sin(now*(.0013+wave*.00052))*wave-wave*.36)-tailWave102)*k;
            double tilt=mood==Manner102.Curious?3.4:mood==Manner102.Close?2.2:1.2;
            turn102+=((safe?0:tilt*sense.LookX)-turn102)*k;
            if(now-tail102<780 && !moving){
                double s=(now-tail102)/780.0,power=gait102.Effort*(1-s)*(1-s);
                ink.tail+=power*Math.Sin(14*s)*8;ink.tuft+=power*Math.Sin(23*s);
            }
            if(!moving && !buddy.Asleep){
                ink.tilt+=turn102;
                ink.headY+=nod102;
                ink.earL+=ear102;ink.earR+=ear102;
                if(mood==Manner102.Close)ink.headX+=(2.1+affection)*sense.LookX;
                if(mood==Manner102.Shy && ink.key.Row==15)ink.tail-=4.2;
                if(mood==Manner102.Excited && action==Move.Idle && !safe)
                    ink.body-=3.5*Math.Pow(Math.Max(0,Math.Sin(now*.007)),4);
            }
            ink.tail+=tailWave102+7*sense.TailLag;
            ink.earL+=sense.EarLeft;ink.earR+=sense.EarRight;
            ink.tuft+=sense.Fluff*Math.Sin(now*.044)*1.65;
            ink.lid=Math.Max(ink.lid,sense.Close);
            ink.eyeX=Clamp(ink.eyeX+sense.LookX,-1,1);ink.eyeY=Clamp(ink.eyeY+sense.LookY,-1,1);
            ink.hat=Math.Max(ink.hat,sense.HatLift);
            Expression110.Live(ref ink,mood,now,dt,buddy.Asleep,safe);
            bool join=buddy.Book.Link.Soft && !change && !dragging && !sense.Down &&
                !eventState.Opening && !buddy.Stroking && !sense.Showing110(now);
            bridge106.Align(ref ink,theme,now,join);
            follow110.Follow(ref ink,now,join);
            // Follow the head, without delaying the paw, the eyes, or the
            // ballistic part of a leap. Limit the correction to a few pixels.
            double smooth=buddy.Book.Link.Soft && !moving && !safe && action!=Move.Jump?1-Math.Exp(-dt/49.0):1;
            delayX102+=(ink.headX-delayX102)*smooth;delayY102+=(ink.headY-delayY102)*smooth;
            ink.headX+=Clamp(delayX102-ink.headX,-2.3,2.3);
            ink.headY+=Clamp(delayY102-ink.headY,-2.1,2.1);
            if(visit.Active && visit.Playful && ink.key.Row==42 && ink.key.Column>=3)
                ink.phase=visit.PawPhase110;
            f=ink.key;lastPhase102=ink.phase;priorRow102=f.Row;priorColumn102=f.Column;
        }
        internal bool FineMotion102(long now)
        {
            return buddy.TouchEnabled102 && (buddy.Asleep && buddy.Age(now)<Animation.Settle.Duration ||
                bridge106.Active(now) || follow110.Active(now) || express102>0 && now-express102<410 || now-gait102.Settled<720 || buddy.Blinking102(now));
        }
    }
}
