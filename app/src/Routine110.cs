using System;

namespace Xiaobing
{
    // The desktop reuses a small, immutable deck. A routine is a visual
    // performance, never a simulated pet, meal, gift, study session or egg.
    internal sealed class Routine110
    {
        [Flags] internal enum When { Dawn=1, Morning=2, Noon=4, Afternoon=8, Evening=16, Night=32,
            Day=Dawn|Morning|Noon|Afternoon|Evening, Late=Evening|Night, Any=Day|Night }
        internal enum Interest { Any, Lab, Code, Gown, Snug, Kitchen, Stars, Flowers, Play, Royal, Trek, Canvas, Caramel }
        static readonly Interest[] clothes={
            Interest.Any,Interest.Lab,Interest.Code,Interest.Gown,Interest.Snug,Interest.Kitchen,Interest.Stars,
            Interest.Stars,Interest.Royal,Interest.Lab,Interest.Lab,Interest.Snug,Interest.Play,Interest.Flowers,
            Interest.Snug,Interest.Kitchen,Interest.Stars,Interest.Lab,Interest.Code,Interest.Gown,Interest.Play,
            Interest.Play,Interest.Snug,Interest.Play,Interest.Stars,Interest.Royal,Interest.Trek,Interest.Kitchen,Interest.Royal
        };
        internal static Interest Outfit(int theme){
            return theme>0 && theme<clothes.Length?clothes[theme]:Interest.Any;
        }
        internal static Interest Bag(int wear,int style){
            if((wear&16)!=0)return Interest.Caramel;
            return (wear&128)!=0 || (style&192)!=0?Interest.Canvas:Interest.Any;
        }
        internal readonly string line;
        internal readonly When period;
        internal readonly Manner102 mood;
        internal readonly Interest interest;
        internal readonly Move[] moves;
        internal readonly int duration;
        Routine110(string text,When time,Manner102 feel,Interest tag,params Move[] parts){
            line=text;period=time;mood=feel;interest=tag;moves=parts;
            foreach(var part in moves)duration+=Animation.Get(part).Duration;
        }
        internal static readonly Routine110[] Stories={
            new Routine110("在伸懒腰，梳小卷毛",When.Dawn,Manner102.Safe,Interest.Any,Move.Stretch,Move.BrushFur,Move.Scarf),
            new Routine110("在洗脸，理围巾",When.Dawn|When.Morning,Manner102.Happy,Interest.Any,Move.Groom,Move.Scarf,Move.Wag),
            new Routine110("在翻书，想故事的结尾",When.Morning|When.Afternoon,Manner102.Curious,Interest.Any,Move.Read,Move.Think,Move.GazeAway),
            new Routine110("在浇花，闻闻花香",When.Dawn|When.Morning,Manner102.Curious,Interest.Any,Move.Can,Move.Sniff,Move.Wag),
            new Routine110("在吃饭团，喝口水",When.Noon,Manner102.Happy,Interest.Any,Move.Sniff,Move.Rice,Move.Water),
            new Routine110("在梳毛，抱着小熊歇脚",When.Noon|When.Evening,Manner102.Close,Interest.Any,Move.BrushFur,Move.Teddy),
            new Routine110("在玩纸箱捉迷藏",When.Afternoon,Manner102.Excited,Interest.Any,Move.HideBox,Move.Peek,Move.Wag),
            new Routine110("在窗边找蝴蝶",When.Morning|When.Afternoon,Manner102.Curious,Interest.Any,Move.GazeAway,Move.Flutter,Move.Peek),
            new Routine110("在点灯，翻旧相册",When.Evening,Manner102.Safe,Interest.Any,Move.Lantern,Move.Album),
            new Routine110("在给小熊讲故事",When.Late,Manner102.Close,Interest.Any,Move.Read,Move.Teddy),
            new Routine110("在裹毯子，揉眼睛",When.Night,Manner102.Sleepy,Interest.Any,Move.Bundle,Move.Drowsy),
            new Routine110("在点一盏晚安灯",When.Night,Manner102.Safe,Interest.Any,Move.Lantern,Move.Yawn),
            new Routine110("在打哈欠，暖爪子",When.Any,Manner102.Sleepy,Interest.Any,Move.Yawn,Move.Cozy),
            new Routine110("在放松肩膀，梳梳毛",When.Any,Manner102.Safe,Interest.Any,Move.Stretch,Move.Groom),
            new Routine110("在抱小熊，蹭蹭它",When.Any,Manner102.Close,Interest.Any,Move.Teddy,Move.Nuzzle),
            new Routine110("在整理围巾，悄悄张望",When.Any,Manner102.Shy,Interest.Any,Move.Scarf,Move.Peek),
            new Routine110("在追自己的尾巴",When.Day,Manner102.Excited,Interest.Any,Move.Peek,Move.PeekTail,Move.Wag),
            new Routine110("在包一份小礼物",When.Day,Manner102.Happy,Interest.Any,Move.Think,Move.Parcel,Move.Applaud),
            new Routine110("在读资料，琢磨新发现",When.Day,Manner102.Curious,Interest.Lab,Move.Read,Move.Think,Move.Applaud),
            new Routine110("在敲代码，停下来想一想",When.Day,Manner102.Curious,Interest.Code,Move.Code,Move.Think,Move.Stretch),
            new Routine110("在整理围巾，拍毕业照",When.Day,Manner102.Happy,Interest.Gown,Move.Scarf,Move.Camera,Move.Album),
            new Routine110("在揉眼睛，抱紧小熊",When.Any,Manner102.Sleepy,Interest.Snug,Move.Drowsy,Move.Teddy),
            new Routine110("在烤点心，分一块给你",When.Day,Manner102.Happy,Interest.Kitchen,Move.Bake,Move.Sniff,Move.Share),
            new Routine110("在仰头看星星，点亮星灯",When.Late,Manner102.Safe,Interest.Stars,Move.GazeAway,Move.Lantern),
            new Routine110("在给花浇水，挑一朵送你",When.Day,Manner102.Close,Interest.Flowers,Move.Can,Move.FlowerGift),
            new Routine110("在探头找球，准备接住它",When.Day,Manner102.Excited,Interest.Play,Move.Peek,Move.Fetch,Move.Wag),
            new Routine110("在整理围巾，巡视窗外",When.Day,Manner102.Safe,Interest.Royal,Move.Scarf,Move.Watch),
            new Routine110("在看风景，寄明信片",When.Day,Manner102.Curious,Interest.Trek,Move.GazeAway,Move.Camera,Move.Postcard),
            new Routine110("在找风景，拍旅行照",When.Day,Manner102.Curious,Interest.Canvas,Move.Watch,Move.Camera),
            new Routine110("在包点心，留一份给你",When.Day,Manner102.Close,Interest.Caramel,Move.Parcel,Move.Share,Move.Wag)
        };
        internal static Routine110 Choose(Random random,When period,Manner102 mood,int theme,int style,int wear,
            Move recent,Move previous,Move ending,bool justFed){
            Interest outfit=Outfit(theme), bag=Bag(wear,style);
            Routine110 pick=null;
            int total=0;
            foreach(var r in Stories){
                if((r.period & period)==0 || (r.interest!=Interest.Any && r.interest!=outfit && r.interest!=bag))continue;
                if(mood==Manner102.Sleepy && r.mood!=Manner102.Sleepy && r.mood!=Manner102.Safe && r.mood!=Manner102.Close)continue;
                if(justFed && (r.moves[0]==Move.Sniff || r.interest==Interest.Kitchen || r.interest==Interest.Caramel))continue;
                Move start=r.moves[0];
                if(start==recent || start==previous || start==ending)continue;
                // One weighted draw per eligible story, at most once per
                // ordinary Daily slot. Quiet pets get no extra timer.
                int weight=r.period==When.Any?1:r.period==When.Day?2:6;
                if(r.mood==mood)weight+=8;
                if(r.interest!=Interest.Any)weight+=22;
                total+=weight;
                if(random.Next(total)<weight)pick=r;
            }
            return pick;
        }
    }

    internal sealed partial class Companion
    {
        Routine110 routine110;
        Move ending110;
        int part110,look110,season110;
        internal Routine110 RoutineNow110 {get{return routine110;}}

        bool Free110(long t){
            return calendar && LifeEnabled && !Book.MutedInvites && Book.Seven.Motion && D8.Voluntary &&
                !S100.QuietMind && !Working && FocusEnd==0 && !Busy && !OnTrip && !Stroking && !Asleep &&
                !Book.Computer && !Book.Starlight && !Pointer102.Down && Pointer102.Visible(t)<0 &&
                !RespondingToTouch(t) && t>=EventEnd95 && Visible100(t)==0 && queuedAt==0 && savedAction==Move.Idle;
        }
        Routine110 PickRoutine110(long t){
            Manner102 mood=Night?Manner102.Sleepy:Book.Bond.Paused?Manner102.Safe:Manner(t);
            if(mood!=Manner102.Sleepy && !Book.Bond.Paused && FreshFeeling){
                mood=LifeMood==3?Manner102.Close:LifeMood==2?Manner102.Curious:Manner102.Happy;
            }
            else if(mood==Manner102.Safe && !Book.Bond.Paused){
                if(BondCharacter=="活泼" || Personality.Character=="活泼玩伴")mood=Manner102.Excited;
                else if(BondCharacter=="黏人" || Personality.Character=="黏人小狐狸")mood=Manner102.Close;
                else if(LifeMood==2)mood=Manner102.Curious;
            }
            bool outfit=!D8.PauseOutfits105;
            var story=Routine110.Choose(whim,(Routine110.When)(1<<LifePeriod),mood,
                outfit?D8.Theme:0,outfit?D8.Style:0,outfit?Book.Wear:0,
                lastScene,priorScene,ending110,t-lastBerry<30000);
            long left=(Night?45000:SleepAfter)-(t-Math.Max(lastContact,lastMouse));
            return AutoNap && story!=null && left<=story.duration+RoutineBedMargin110+180?null:story;
        }
        void Part110(Routine110 routine,int index,long t){
            // Do not use Play or the touch continuation queue. In particular,
            // replaying the next clip cannot award a secret or reset a nap.
            routine110=null;
            Begin(routine.moves[index],t);
            routine110=routine;
            part110=index;
        }
        void StartRoutine110(Routine110 routine,long t){
            look110=Accessory108.Code(D8.Theme,D8.Style,Book.Wear);
            season110=Book.Seven.Suit;
            Part110(routine,0,t);
        }
        void CancelRoutine110(){
            // PauseForHand may have saved a reading or grooming pose just
            // before a tap. An interrupted routine never resumes mid-story.
            if(savedAction==Action){savedAction=Move.Idle;savedTail=null;hasNext=false;}
            routine110=null;
        }
        int RoutineBedMargin110 {
            get {return Book.Life.Bedtime?Animation.Get(Move.Drowsy).Duration+
                    (Night?Animation.Get(Move.Lantern).Duration:0)+320:350;}
        }
        void AdvanceRoutine110(long t){
            if(routine110==null)return;
            long quiet=t-Math.Max(lastContact,lastMouse);
            bool stop=!Free110(t) || !Book.Link.Sequences || !D8.Details ||
                D8.PauseOutfits105 && routine110.interest!=Routine110.Interest.Any ||
                look110!=Accessory108.Code(D8.Theme,D8.Style,Book.Wear) || season110!=Book.Seven.Suit ||
                (important && t<until) || t-lastContact<6400 ||
                (AutoNap && quiet>=(Night?45000:SleepAfter)-RoutineBedMargin110);
            long pastEnd=t-since-Animation.Get(Action).Duration;
            if(!stop && pastEnd<0)return;
            if(!stop && pastEnd<700 && !BlockDress105 && part110+1<routine110.moves.Length){
                Part110(routine110,part110+1,t);
                return;
            }
            ending110=Action;
            Begin(Move.Idle,t);
            if(stop)return;
            // A short breath at the end. A delayed frame never causes the
            // remaining clips to be fired in a burst after a system resume.
            restUntil105=Math.Max(restUntil105,t+1200);
            nextIdle=Math.Max(nextIdle,t+7000);
            nextFlick=Math.Max(nextFlick,t+2800);
            nextWalk=Math.Max(nextWalk,restUntil105);
            nextCuddle=Math.Max(nextCuddle,restUntil105);
        }
    }
}
