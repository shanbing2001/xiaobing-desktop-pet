using System;
using System.Globalization;

namespace Xiaobing
{
    public sealed class LifeState
    {
        public bool Enabled=true, Chase=true, Bedtime=true;
        public int Pace=1, Feeling, Pending;
        public long Interaction;
    }
    public sealed partial class Diary
    {
        public LifeState Life {get;set;}
        internal bool NewLife;
        internal void EnsureLife()
        {
            if(Life==null){Life=new LifeState();NewLife=true;}
            if(Life.Feeling<0 || Life.Feeling>3)Life.Feeling=0;
            if(Life.Pace<0 || Life.Pace>2)Life.Pace=1;
            if(Life.Pending!=LastKeepsake+1)Life.Pending=0;
            if(Life.Interaction<0 || Life.Interaction>DateTime.MaxValue.Ticks)Life.Interaction=0;
        }
    }
    internal sealed partial class Companion
    {
        internal static readonly string[] Hours={"清晨","上午","午间","午后","傍晚","夜里"};
        internal static readonly int[] Starts={6,9,11,14,18,22};
        internal static readonly string[] Plans={"伸伸懒腰，梳一梳毛","翻几页书，看看窗外","捧个小饭团，打个盹","玩藏猫猫，追一追光标","抱抱小熊，点亮星灯","揉揉眼睛，抱着尾巴睡"};
        internal static readonly string[] SceneNames={"梳梳毛","包礼物","揉眼睛","藏猫猫","点星灯","吃饭团"};
        internal static readonly string[] SceneLines={"卷毛乖乖，别翘起来啦","蝴蝶结系好啦","唔，眼皮有点沉了","你怎么一下就找到我啦","给你留一盏小星星","最后一口，分给你"};
        static readonly string[] Moods={"安心","开心","好奇","想贴贴","困困的","专心"};
        static readonly string[] Thoughts={"在你旁边发会儿呆，真好。","今天的好心情，分你一半。","咦，窗外刚才有什么飞过去了？","可以再摸摸我的小卷毛吗？","把尾巴卷起来，就像个小枕头。","你忙你的，我陪着你。"};
        internal static readonly Move[] Scenes={Move.BrushFur,Move.Parcel,Move.Drowsy,Move.PeekTail,Move.Lantern,Move.Rice};
        static readonly Move[][] TimeMoves={
            new[]{Move.BrushFur,Move.Stretch,Move.Watch,Move.BrushFur,Move.Groom},
            new[]{Move.Read,Move.Watch,Move.BrushFur,Move.Read,Move.PeekTail},
            new[]{Move.Rice,Move.Cozy,Move.Teddy,Move.Rice,Move.Water},
            new[]{Move.PeekTail,Move.Watch,Move.HideBox,Move.PeekTail,Move.Teddy},
            new[]{Move.Lantern,Move.Cozy,Move.Read,Move.Teddy,Move.Lantern},
            new[]{Move.Lantern,Move.Teddy,Move.Cozy,Move.Drowsy,Move.Lantern}
        };
        static readonly Move[] MoodMoves={Move.Read,Move.Wag,Move.Watch,Move.Teddy,Move.Drowsy,Move.Think};
        Move lastScene=Move.Idle,priorScene=Move.Idle;
        long nextScene=76000, nextNote, lastLifeTick;
        internal void ResetPace(){nextScene=lastLifeTick+(Book.Life.Pace==0?215000:Book.Life.Pace==2?43000:76000);}
        bool FreshFeeling {get {long age=localNow.Ticks-Book.Life.Interaction;return age>=0 && age<TimeSpan.TicksPerMinute*15 && Book.Life.Feeling>0;}}
        internal bool LifeEnabled {get{return Book.Life.Enabled;}}
        internal int LifePeriod
        {
            get {for(int i=Starts.Length-1;i>=0;i--)if(hour>=Starts[i])return i;return 5;}
        }
        internal int LifeMood
        {
            get
            {
                if(Working || FocusEnd!=0)return 5;
                if(Asleep || Action==Move.Drowsy || Action==Move.Yawn)return 4;
                if(Stroking || Action==Move.Nuzzle || Action==Move.Embrace)return 3;
                if(OnTrip || Running || Action==Move.PeekTail || Action==Move.Watch)return 2;
                if(Action==Move.Parcel || Action==Move.Rice || Action==Move.Wag || Action==Move.Cheer)return 1;
                if(FreshFeeling)return Book.Life.Feeling;
                if(Night)return 4;
                return LifePeriod==3 && Personality.Character=="好奇宝宝"?2:0;
            }
        }
        internal string LifeFeeling {get{return Moods[LifeMood];}}
        internal string Thought {get{return Thoughts[LifeMood];}}
        internal string LifeActivity
        {
            get
            {
                if(Working)return DeskNow==1?"在陪你写代码":"在陪你读论文";
                if(FocusEnd!=0)return "在陪你专心";
                if(Asleep)return InBed?"在窝里做梦":"在睡觉";
                if(OnTrip || Running)return "在散步";
                if(routine110!=null)return routine110.line;
                switch(Action)
                {
                    case Move.BrushFur: return "在梳小卷毛";
                    case Move.Parcel: return "在系蝴蝶结";
                    case Move.Drowsy: return "在揉眼睛";
                    case Move.PeekTail: case Move.HideBox: return "在跟你玩藏猫猫";
                    case Move.Lantern: return "在点星灯";
                    case Move.Rice: return "在吃饭团";
                    case Move.Stretch: return "在伸懒腰";
                    case Move.Read: return "在读绘本";
                    case Move.Watch: return "在看窗外";
                    case Move.Teddy: return "在抱小熊";
                    case Move.Cozy: return "在暖爪子";
                    case Move.Water: return "在喝水";
                    case Move.Wag: return "在摇尾巴";
                    case Move.Groom: return "在洗脸";
                    case Move.Milk: case Move.Cream: case Move.Fish: case Move.Berry: return "在吃你给的点心";
                    case Move.Rub: return "在享受摸摸";
                }
                if(Book.Computer)return "在敲键盘";
                if(Book.Starlight)return "在收集星光";
                return Night?"在陪你看星星":"在陪着你";
            }
        }
        internal void Moment(string line){Book.Page.AddMoment(localNow.ToString("HH:mm",CultureInfo.InvariantCulture),line);}
        void Remember(int feeling,string phrase)
        {
            Book.Life.Feeling=feeling;Book.Life.Interaction=localNow.Ticks;
            Moment(phrase);
            int gift=Book.TryKeepsake();
            if(gift>=0)
            {
                Book.Life.Pending=gift+1;BondEvent("gift");
                Moment("给你留了一份"+Diary.KeepsakeNames[gift]);
            }
        }
        internal void RoomPat(){BondEvent("pat");Remember(3,"在小屋里被你摸了摸");Save();}
        internal void NoteFurniture(int item)
        {
            BondEvent("explore");
            Remember(item==4 ? 3 : item==0 || item==5 || item==12 ? 2 : 1,"一起去了小屋 · "+Furnishings.Names[item]);
        }
        void RememberTouch(Move move)
        {
            BondTouch(move==Move.Chin?Move.Rub:move==Move.Squeeze?Move.Cheek:move);
            if(move==Move.Hold||move==Move.Cuddle)BondEvent("pat");
            switch(move)
            {
                case Move.Chin:case Move.Squeeze:case Move.Hold:case Move.Cuddle:case Move.Rub:case Move.EarLeft:case Move.EarRight:case Move.Cheek:case Move.Belly:
                    Remember(3,"被你摸了摸，忍不住想贴贴");break;
                case Move.Tail:Remember(2,"尾巴尖被你发现啦");break;
                case Move.Berry:case Move.Milk:case Move.Fish:case Move.Cream:
                    Remember(1,"吃到了你送的小点心");break;
            }
        }
        internal void PerformScene(int index,long t)
        {
            if(index<0 || index>=Scenes.Length)return;
            Contact(t);Begin(Scenes[index],t);ContinueLife(Action,t);Say(SceneLines[index],t,Animation.Get(Action).Duration,false);
        }
        // Keep all spontaneous acts out of Play. They cannot simulate a tap, earn
        // points, alter a garden or interrupt a timer, and they do not delay sleep.
        bool Daily(long t,long quiet)
        {
            if(!calendar || !LifeEnabled || Book.MutedInvites || Working || FocusEnd!=0 ||
                Busy || OnTrip || t<until || t-lastContact<6400 ||
                (AutoNap && quiet>=(Night?45000:SleepAfter)-18000)) return false;
            if(Book.Life.Pending>0 && Book.LastKeepsake>=0 && quiet>=900)
            {
                Begin(Move.Parcel,t);
                Say("送你一份"+Diary.KeepsakeNames[Book.LastKeepsake],t,4700,false);
                Book.Life.Pending=0;Save();nextScene=Math.Max(nextScene,t+45000);
                return true;
            }
            if(t<nextScene || quiet<9500 || BlockDress105 || !Free110(t))return false;
            if(Blinking102(t) || t>=nextFlick && t-nextFlick<Animation.Get(Move.Wiggle).Duration)return false;
            if(TryDress105(t,quiet))return true;
            var routine=Book.Link.Sequences && D8.Details?PickRoutine110(t):null;
            var pool=TimeMoves[LifePeriod];
            Move choice=routine==null?Move.Idle:routine.moves[0];
            for(int n=0;choice==Move.Idle && n<12;n++)
            {
                int roll=whim.Next(10);
                var pick=roll<6 || Night ? pool[whim.Next(pool.Length)] : roll<9 ? MoodMoves[LifeMood] :
                    BondCharacter=="活泼" || Personality.Character=="活泼玩伴"?Move.PeekTail:BondCharacter=="黏人" || Personality.Character=="黏人小狐狸"?Move.Teddy:
                    Personality.Character=="安静书友"?Move.Read:Move.Watch;
                if(pick==lastScene || pick==priorScene)continue;
                choice=pick;break;
            }
            if(choice==Move.Idle)foreach(Move alt in pool)if(alt!=lastScene && alt!=priorScene){choice=alt;break;}
            int pace=Book.Life.Pace;
            nextScene=t+(pace==0?whim.Next(215,331):pace==2?whim.Next(43,81):whim.Next(93,161))*1000L;
            if(choice==Move.Idle)return false;
            priorScene=lastScene;lastScene=choice;
            if(routine!=null)StartRoutine110(routine,t);
            else Begin(choice,t);
            nextIdle=t+26000;
            if(routine==null && Book.Link.Echo && !Night && whim.Next(4)==0)
            {
                string thought=BondThought;
                if(!String.IsNullOrWhiteSpace(thought) && thought.Length<=16)Say(thought,t,3700,false);
            }
            if(routine==null && Book.Link.Sequences && whim.Next(3)!=0)
            {
                if(choice==Move.Stretch)Next(Move.BrushFur,t);
                else if(choice==Move.Rice)Next(Move.Water,t);
                else if(choice==Move.PeekTail)Next(Move.Wag,t);
                else if(choice==Move.Lantern)Next(Night?Move.Drowsy:Move.Teddy,t);
                else if(choice==Move.Read)Next(Move.Stretch,t);
            }
            if(!Book.Bond.Paused && t>=nextNote)
            {
                nextNote=t+900000;
                Moment(Hours[LifePeriod]+"，我"+LifeActivity);Save();
            }
            return true;
        }
        Frame? SettleIn(long quiet)
        {
            if(!calendar || !Book.Life.Bedtime || !AutoNap || Working || FocusEnd!=0 || Book.MutedInvites)return null;
            long left=(Night?45000:SleepAfter)-quiet;
            int yawn=Animation.Get(Move.Drowsy).Duration;
            int lantern=Night?Animation.Get(Move.Lantern).Duration:0;
            if(left<=0 || left>yawn+lantern)return null;
            return left>yawn ? Animation.At(Move.Lantern,yawn+lantern-left) : Animation.At(Move.Drowsy,yawn-left);
        }
    }
}
