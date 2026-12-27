using System;

namespace Xiaobing
{
    public sealed partial class DawnState
    {
        // Absent in previous diaries. An unchecked option only affects
        // spontaneous performances, never the wardrobe or the tray command.
        public bool PauseOutfits105;
        // Zero is the legacy setting, tied to the ordinary daily pace.
        public int OutfitTempo111;
    }
    internal sealed partial class Companion
    {
        int seenOutfit105=-1, pace105=-1;
        long dressDue105, restUntil105;
        bool first105, ambientDress105;
        internal bool BlockDress105;
        internal bool AllowDress105 {
            get {
                return !D8.PauseOutfits105 && TouchEnabled102 && D8.Voluntary && LifeEnabled &&
                    !Book.MutedInvites && !S100.QuietMind && !Asleep && !Working && FocusEnd==0;
            }
        }
        // Schedule once, on the monotonic clock. A fast screen must not
        // cause extra rolls. Idle animations never call Contact, Play or Save.
        internal int OutfitPace111 {get{return D8.OutfitTempo111>=1 && D8.OutfitTempo111<=3?D8.OutfitTempo111-1:Book.Life.Pace;}}
        void PlanDress105(long t,bool first)
        {
            first105=first;
            seenOutfit105=D8.Theme; pace105=OutfitPace111;
            if(seenOutfit105<=0){dressDue105=long.MaxValue;return;}
            int wait=first?whim.Next(11,21):pace105==0?whim.Next(150,241):
                     pace105==2?whim.Next(40,76):whim.Next(70,131);
            dressDue105=t+wait*1000L;
        }
        void CheckDress105(long t)
        {
            bool changed=seenOutfit105!=D8.Theme;
            if(Action==Move.Dress && (changed || !TouchEnabled102 || ambientDress105 && !AllowDress105))
                Begin(Move.Idle,t);
            if(changed || pace105!=OutfitPace111)PlanDress105(t,changed || first105);
        }
        void Changing105(Move move,long t)
        {
            if(Action==Move.Dress && move==Move.Idle){
                restUntil105=t+1350;
                nextIdle=Math.Max(nextIdle,t+8500);
                nextFlick=Math.Max(nextFlick,t+3800);
                nextWalk=Math.Max(nextWalk,restUntil105);
                nextCuddle=Math.Max(nextCuddle,restUntil105);
            }
            ambientDress105=false;
            // A requested replay also resets the random wait.
            if(move==Move.Dress)PlanDress105(t,false);
        }
        bool TryDress105(long t,long quiet)
        {
            if(t<dressDue105 || !calendar || D8.Theme<=0 || !AllowDress105 ||
                Busy || BlockDress105 || OnTrip || Stroking || Action!=Move.Idle || Pointer102.Down ||
                t<until || t<EventEnd95 || Visible100(t)!=0 || Pointer102.Visible(t)>=0 ||
                queuedAt!=0 || savedAction!=Move.Idle || Book.Computer || Book.Starlight ||
                t-lastContact<5000 || t-since<2200 || t<restUntil105 ||
                (AutoNap && quiet>=(Night?45000:SleepAfter)-12500))return false;
            // Wait for a blink, ear flick or an idle stretch to finish.
            // Mouse activity on the rest of the desktop doesn't starve a show.
            long age=t-since;
            if(Blinking102(t) || t>=nextFlick && t-nextFlick<Animation.Get(Move.Wiggle).Duration ||
               age%18700>=7350 && age%18700<11550 || age>14000 && age%14000<3560)return false;
            Begin(Move.Dress,t);
            ambientDress105=true;
            return true;
        }
    }
}
