using System;

namespace Xiaobing
{
    // Two independent clocks. Durations use monotonic milliseconds, routines use local calendar time.
    internal sealed partial class Companion
    {
        internal const long SleepAfter = 180000, FocusLength = FocusClock106.Default * 60000L;
        internal readonly Gaze Eyes = new Gaze();
        internal readonly Diary Book;
        readonly System.Action changed;
        internal Move Action { get; private set; }
        internal bool Follow { get { return Book.Follow; } set { Book.Follow=value; } }
        internal bool AutoNap { get { return Book.AutoNap; } set { Book.AutoNap=value; } }
        internal bool Talk { get { return Book.Talk; } set { Book.Talk=value; } }
        internal bool Stroking { get; private set; }
        internal bool Asleep { get { return Action==Move.Sleep || Action==Move.HugTail; } }
        internal bool Running { get { return Action==Move.Left || Action==Move.Right || Action==Move.Carry; } }
        internal bool NeedsCursor { get { return Follow && !Running && !Busy && !Stroking && (!Asleep || lightSleep); } }
        internal long FocusEnd { get; private set; }
        internal bool Night { get { return hour>=22 || hour<6; } }
        internal bool Morning { get { return hour>=6 && hour<11; } }
        internal static readonly string[] Seasons={"春日","盛夏","金秋","冬日"};
        internal static readonly string[] Activities={"追花瓣","吃西瓜冰","接枫叶","堆雪人"};
        static readonly string[] SeasonalLines={"花瓣落在鼻尖啦","西瓜冰，分你一口","这片枫叶送给你","给雪人也围条围巾"};
        int month=DateTime.Today.Month,interlude;
        string unlock;
        internal int Season {get {return Book.SeasonChoice==0 ? ((month+9)%12)/3 : Book.SeasonChoice-1;}}
        internal Move SeasonMove {get {return (Move)((int)Move.Spring+Season);}}
        internal void ChooseSeason(int choice)
        {
            if(choice<0 || choice>4 || Book.SeasonChoice==choice) return;
            Book.SeasonChoice=choice; Save();
        }
        internal void BedStyle(bool moon)
        {
            if(moon && Book.Points<Diary.Gates[4]) return;
            Book.MoonBed=moon; Save();
        }
        internal int CompleteGame(GameKind kind,long t)
        {
            int old=Book.Points;
            Book.Page.Finish(kind);Book.Seven.Games|=1<<(int)kind;BondEvent("play");
            Book.Points=Math.Min(99999,old+6);
            Book.Page.Portrait(new Frame(27+Season,5),Book.Wear,false,false,false,this);
            Feel("开心",t,25000); Contact(t); Remember(1,"一起玩完了一局小游戏");Save();
            return Book.Points-old;
        }
        internal bool Busy;
        internal bool OnTrip;
        internal int PresentIndex { get; private set; }
        internal bool SaveProblem;
        bool lightSleep, seen, important, calendar, peeked;
        long lastContact, lastMouse=-10000, since, nextIdle=37000, until;
        long feelingUntil, nextWalk=48000, lastPet=-25000, lastRub=-5000, lastBerry=-5000;
        double lastX, lastY;
        int rubs, hour=13;
        readonly Random whim=new Random();
        static readonly Move[] smallMoves={Move.Think,Move.Peek,Move.Groom,Move.Scratch,Move.Sneeze,Move.Tongue,Move.GazeAway};
        long glanceUntil, lastGlance=-5000, nextCuddle=99000;
        int glance, lastSmall=-1;
        internal Frame PhotoFrame=new Frame(0,0);
        internal bool PhotoBed;
        internal bool InBed { get { return Asleep && Book.Nest && !SleepingBeside95; } }
        internal bool Dream(long t) { return Talk && Asleep && t-since>=7000 && (t-since-7000)%21000<3000; }
        internal void Snapshot()
        {
            Book.Page.Portrait(PhotoFrame,Book.Wear,PhotoBed,true,Book.MoonBed,this); Save();
        }
        internal void Outfit(int value)
        {
            if(((value&64)!=0 && Book.Points<Diary.Gates[2]) || ((value&128)!=0 && Book.Points<Diary.Gates[3])) return;
            if(Book.Wear==value && Book.Seven.Suit==0 && D8.Theme==0 && D8.Style==0) return;
            RecordLook102(value==0?0:-1,0);
            D8.Theme=D8.Style=0;
            Book.Seven.Suit=0;Book.Wear=value; Book.Page.Outfits++;
            Book.Page.Portrait(new Frame(0,0),value,false,false,false,this);
            Save();
        }
        internal void HighFive(long t)
        {
            BondEvent("pat");Book.Page.Wave++; Play(Move.Wave,t);Remember(1,"和你击了个掌");
            Book.Page.Portrait(new Frame(3,2),Book.Wear,false,false,false,this); Save();
        }
        internal bool WantsCuddle(long t)
        {
            return Book.Come && Follow && calendar && !Working && !Book.MutedInvites && Personality.Character!="安静书友" && !Night && !Busy && !OnTrip && Action==Move.Idle &&
                FocusEnd==0 && t>=nextCuddle && t-lastContact>=(LifeEnabled && FreshFeeling && Book.Life.Feeling==3?38000:Personality.Pats>=5?51000:82000) && t-lastMouse>=2800 &&
                t>=until && (!AutoNap || t-Math.Max(lastContact,lastMouse)<SleepAfter-15000);
        }
        internal void RescheduleCuddle(long t) { nextCuddle=t+(Personality.Pats>=5 ? 126000 : 165000); }
        internal static Move Touch(double x,double y)
        {
            if(y<62 && (x<69 || x>109)) return x<69 ? Move.EarLeft : Move.EarRight;
            if(y>=111 && x>=138) return Move.Tail;
            if(y>=93 && y<113 && x>=78 && x<=104)return Move.Sniff;
            if(y>=113 && y<=130 && x>=69 && x<=114)return Move.Chin;
            if(y>=180 && x>=42 && x<138 || y>=161 && y<180 && (x>=42 && x<69 || x>121 && x<138)) return Move.Hold;
            if(y>=153 && y<190 && x>=69 && x<=121) return Move.Belly;
            if(y>=92 && y<122 && (x<72 || x>104)) return Move.Cheek;
            return OnHead(x,y) ? Move.Rub : Move.Wave;
        }
        string words="", mood="开心", today="", nightKey="";
        internal Companion() : this(new Diary(),delegate{}) { Book.Visit(DateTime.Today); }
        internal Companion(Diary book, System.Action save)
        {
            Book=book; changed=save;S95.Seed(book); Personality=new Habits(book); PresentIndex=-1;ResetPace();
        }
        internal void Save() { Personality=new Habits(Book);SyncMail();changed(); }
        internal void LocalTime(DateTime local,long t)
        {
            calendar=true; lastLifeTick=t; localNow=local; hour=local.Hour; month=local.Month;
            string stamp=Diary.Stamp(local);
            if(stamp!=today)
            {
                today=stamp;
                if(Book.Visit(local)) Save();
            }
            if(BondTime(t))Save();
            nightKey=hour<6 ? Diary.Stamp(local.Date.AddDays(-1)) : today;
            if(lightSleep && !Busy)
            {
                if(Night && Action==Move.Sleep) { Begin(Move.HugTail,t); lightSleep=true; }
                else if(!Night && Action==Move.HugTail) Play(Move.Wake,t);
            }
        }
        internal string Mood(long t)
        {
            if(Asleep) return "睡着啦";
            if(D8.Details && Action>=Move.Expect)return Feelings[Emotion(t)];
            if(Working)return DeskNow==1?"写代码":"读论文";
            if(OnTrip || Running) return "好奇";
            if(FocusEnd!=0) return "专注";
            if(Stroking) return "舒服";
            if(t<feelingUntil) return mood;
            if(calendar && FreshFeeling)return LifeFeeling;
            if(Night) return "困困";
            if(t-lastContact>68000) return "想你";
            if(Eyes.Current>=0 && t-lastMouse<2000) return "好奇";
            return "安心";
        }
        void Feel(string name,long t,int ms) { mood=name; feelingUntil=t+ms; }
        internal static bool OnHead(double x,double y) { return y<=128 && x>=16 && x<=162; }
        internal string Line(long t) { return (Talk || important) && t<until ? words : ""; }
        internal void Say(string line,long t,int length,bool always)
        {
            words=line; until=t+length; important=always; PresentIndex=-1;
        }
        internal void Contact(long t)
        {
            lastContact=t; nextIdle=t+36000; nextWalk=t+48000; peeked=false;
        }
        internal void Tracking(bool value,long t)
        {
            Follow=value; gestures.Reset(); Eyes.Reset(); seen=false; lastMouse=t-10000; Contact(t);
        }
        void Begin(Move move,long t)
        {
            if(routine110!=null)CancelRoutine110();
            if(move!=Move.Idle){queuedAt=0;chain=null;}
            if(move==Move.Sleep || move==Move.HugTail)PickNap();
            if(move==Move.Startle)watch95=t+4300;
            if(move!=Move.Sleep && move!=Move.HugTail)SleepingBeside95=false;
            if(move==Move.Sneeze && D8.Theme==24 && D8.Details && Visible100(t)!=8){SnowMagic(7,t);return;}
            Changing105(move,t);
            Action=move; since=t; Stroking=false; lightSleep=false; Eyes.Reset();
        }
        string Earn(int gain,long t)
        {
            if(t-(gain==2 ? lastRub : lastBerry)<900) return "";
            if(gain==2) lastRub=t; else lastBerry=t;
            int before=Book.Unlocked,old=Book.Points;
            Book.Points=Math.Min(99999,Book.Points+gain);
            if(before>=2 && Book.Unlocked>before) unlock=Diary.UnlockNames[before];
            return old==Book.Points ? "" : "  +" + (Book.Points-old);
        }
        internal void Gift(int index,long t)
        {
            if(index<0 || index>Book.Latest) return;
            Play(Move.Present,t);
            Say("送你一份" + Diary.Names[index],t,4500,false);
            PresentIndex=index;
            if(Book.PresentedDay<Diary.DaysForGift[index])
            {
                Book.PresentedDay=Diary.DaysForGift[index]; BondEvent("present");Save();
            }
        }
        internal void Play(Move move,long t)
        {
            if(move!=Move.Idle && move!=Move.Cover)EventEnd95=t;
            if(move==Move.Shy && Book.Level<1 || move==Move.Love && Book.Level<2 || move==Move.Wish && Book.Points<Diary.Gates[5]) return;
            if(move==Move.Sleep && Night) move=Move.HugTail;
            if(move==Move.Pounce || move==Move.Sniff)gestures.Reset();
            if(move==Move.Idle)CancelSequence();
            Contact(t); Begin(move,t);
            if(Night && !Book.Page.NightSeen && (move==Move.Rub || move==Move.Berry || move==Move.Think || move==Move.Read || move==Move.Code))
            {Book.Page.NightSeen=true;Save();}
            Remember95(move,t);
            bool written=Book.Page.Record(move,Book.Wear,InBed,Book.MoonBed,this);
            switch(move)
            {
                case Move.Rub:
                    bool flustered=t-lastPet<=10000;
                    lastPet=t;
                    string[] phrases={"再摸摸耳朵嘛","好舒服呀","蹭蹭你的手"};
                    string pet=flustered ? "耳朵都要红啦" : phrases[rubs++%phrases.Length];
                    Feel(flustered ? "害羞" : "开心",t,16000);
                    Say(pet+Earn(2,t),t,1750,false); break;
                case Move.EarLeft: case Move.EarRight:
                    Feel("好痒",t,9000); Say("耳朵会动哦"+Earn(2,t),t,1400,false); break;
                case Move.Cheek:
                    Feel("害羞",t,15000); Say("脸颊热乎乎的"+Earn(2,t),t,1600,false); break;
                case Move.Tail:
                    Feel("好奇",t,13000); Say("抓到我的尾巴啦",t,1950,false); break;
                case Move.Belly:
                    Feel("舒服",t,15000); Say("肚皮也想晒太阳",t,2150,false); break;
                case Move.Milk: case Move.Fish: case Move.Cream: case Move.Berry:
                    Feel("开心",t,21000);Say(SnackLine(move)+Earn(3,t),t,move==Move.Berry?2150:2370,false);break;
                case Move.Carry:
                    if(Book.Link.Echo)Say(Pick(move,"咦，去哪儿呀？","尾巴也要一起带走哦","离地啦，抓稳围巾！","今天坐你的顺风车"),t,2200,false);else until=0;break;
                case Move.Land:
                    if(Book.Link.Echo)Say(Swaying?"星星怎么转起来啦":Pick(move,"站稳啦！","这里看得更清楚","落地，抖抖毛","好啦，就坐这儿吧"),t,2100,false);else until=0;break;
                case Move.Wave: Feel("开心",t,10000); Say("击个掌！",t,1250,false); break;
                case Move.Jump: Feel("开心",t,18000); Say("接住我！",t,1100,false); break;
                case Move.Ask: Feel("期待",t,12000); Say("想靠你近一点",t,1800,false); break;
                case Move.Sleep: Say("睡一会儿，点我就醒",t,2380,false); break;
                case Move.HugTail: Say("抱紧尾巴，晚安呀",t,2350,false); break;
                case Move.Wake: Feel("迷糊",t,4800); Say("我醒啦",t,1450,false); break;
                case Move.Stretch: Feel("精神啦",t,14500); Say(Morning ? "早安！一起伸个懒腰" : "伸个懒腰，松松肩",t,2480,false); break;
                case Move.Shy: Feel("害羞",t,18000); Say("我悄悄看你一眼",t,2480,false); break;
                case Move.Love: Feel("幸福",t,24500); Say("这颗心心送给你",t,2500,false); break;
                case Move.Spring: case Move.Summer: case Move.Autumn: case Move.Winter:
                    Feel("开心",t,14000); Say(SeasonalLines[(int)move-(int)Move.Spring],t,2850,false); break;
                case Move.Wish: Feel("幸福",t,22000); Say("许个愿吧，我替你保密",t,2980,false); break;
                case Move.Water: Say("喝口水，顺便歇歇眼睛",t,4200,false);break;
                case Move.Cheer: Feel("开心",t,20000); Say("完成啦，给你撒彩带！",t,3050,false);break;
                case Move.Comfort: case Move.Embrace: Feel("幸福",t,22000); Say("抱一抱，我在呢",t,2500,false);break;
                case Move.Invite: Say("点我，一起玩抛球吧",t,3100,false);break;
                case Move.NightLight: Say("小枕头给你，早点歇呀",t,4050,false);break;
                case Move.Present: Feel("开心",t,16000); until=0; break;
                default: until=0; break;
            }
            if(move==Move.Chin || move==Move.Squeeze)ContinueLife(move,t);
            if(written){if(Asleep)BondEvent("nap");else RememberTouch(move);Save();}
            AfterTouch(move,t);
            if(move!=Move.Chin && move!=Move.Squeeze)ContinueLife(move,t);
            EasterHook(move,t);
            if(move==Move.Jump)Jump102(t);
            if(Since100==t && Visible100(t)>0 && Book.Link.Echo)Say(Lines100[Visible100(t)-1],t,2900,false);
        }

        internal void PetDown(long t) { strokeStage=0; strokePace=0; Play(Move.Rub,t); Stroking=true; }
        internal void Release(long t)
        {
            FinishHand(t);
            if(Stroking)
            {
                Stroking=false;
                if(calendar && Book.Seven.Motion && t-since>=1650 && t-since<4300){Begin(Move.Lap,t);since=t-1150;}
                else if(t-since>=4300){Begin(Move.Belly,t);since=t-1430;}
                else since=t-(t-since)%Animation.Get(Move.Rub).Duration;
                Contact(t);
            }
            if(Action==Move.Carry) Play(Move.Land,t);
            else if(Running) Play(Move.Idle,t);
        }
        internal void PickUp(long t)
        {
            if(Action!=Move.Carry) Play(Move.Carry,t);
            Contact(t);
        }
        internal void Run(bool toLeft,long t)
        {
            Move m=toLeft ? Move.Left : Move.Right;
            if(Action!=m) Play(m,t);
            Contact(t);
        }
        internal bool WantsWalk(long t)
        {
            return calendar && Book.Explore && !Working && Personality.Character!="安静书友" && !Night && !Busy && !OnTrip && FocusEnd==0 &&
                Action==Move.Idle && t>=nextWalk && t-lastMouse>2700 && t>=until &&
                (!AutoNap || t-Math.Max(lastContact,lastMouse)<SleepAfter-8000);
        }
        internal void Trip(bool start,long t)
        {
            OnTrip=start; Eyes.Reset(); until=0;
            nextWalk=t+110000;
            Begin(Move.Idle,t);
            if(!start) { Feel("开心",t,7500); nextIdle=t+21000; }
        }

        // Only run ambient events when the user's current interaction has finished.
        bool Occasion(long t)
        {
            if(!calendar || Busy || OnTrip || FocusEnd!=0 || t<until || t<1250) return false;
            if(unlock!=null)
            {
                Say("解锁啦 · "+unlock,t,3650,false); unlock=null; return true;
            }
            if(Book.Celebrated<Book.Level)
            {
                int level=Book.Celebrated+1;
                Play(level==1 ? Move.Shy : Move.Love,t);
                Say(level==1 ? "解锁啦 · 害羞偷看" : "解锁啦 · 抱心心",t,3100,false);
                Book.Celebrated=level; Save(); return true;
            }
            if(Book.PresentedDay<Diary.DaysForGift[Book.Latest]) { Gift(Book.Latest,t); return true; }
            if(Occasion95(t))return true;
            if(CalendarSurprise(t) || Celebrate(t))return true;
            if(Morning && Book.LastMorning!=today)
            {
                Play(Move.Stretch,t); Book.LastMorning=today; Save(); return true;
            }
            if(Night && Book.LastNight!=nightKey)
            {
                Begin(Move.Yawn,t); Say("夜深了，慢慢来",t,2300,false);
                Book.LastNight=nightKey; Save(); return true;
            }
            return Mind(t) || Invite95(t);
        }

        internal Frame Tick(long t,double? px,double? py)
        {
            CheckDress105(t);
            if(!NeedsCursor || !px.HasValue || !py.HasValue || OnTrip || Working || FocusEnd>0)ForgetNear95();
            if(Stroking)StrokeTalk(t);
            CompleteFocus(t);
            if(routine110!=null)AdvanceRoutine110(t);
            if(Action!=Move.Idle && !Running && !Asleep && !Stroking && t-since>=Animation.Get(Action).Duration)
                Begin(Move.Idle,t);
            FollowUp(t);ResumeLife(t);
            if(NeedsCursor && px.HasValue && py.HasValue)
            {
                double x=px.Value,y=py.Value;
                BeforeTrack(x,y,t);
                if(!seen || Math.Abs(lastX-x)+Math.Abs(lastY-y)>2)
                {
                    lastX=x; lastY=y; lastMouse=t; seen=true;
                    if(lightSleep) Play(Move.Wake,t);
                }
                int before=Eyes.Current;
                Move cue=Action==Move.Idle && FocusEnd==0 && !Working ? gestures.Capture(x,y,t) : Move.Idle;
                if(cue==Move.Love){Surprise(0,t);if(D8.Details && y<12)SnowMagic(2,t);if(D8.Details)Series(t,Move.PlushHeart);return SpiritPose(t);}
                if(cue==Move.Pounce){Surprise(3,t);if(D8.Voluntary && calendar && t>=afterAt && !Book.MutedInvites)Series(t,Move.Mimic);return SpiritPose(t);}
                if(cue==Move.Sniff){Play(cue,t);return SpiritPose(t);}
                bool circle=Action==Move.Idle && t-lastMouse<3600 && Eyes.Sample(x,y,t);
                if(Action==Move.Idle && Eyes.Target>=0 && t-lastGlance>=390 &&
                    (before<0 || Math.Abs(Gaze.Delta(before,Eyes.Target))>=5))
                {
                    glance=Math.Abs(x)>Math.Abs(y) ? (x<0?0:1) : (y<0?2:3);
                    lastGlance=t; glanceUntil=t+114;
                }
                if(circle)
                {
                    Play(Move.Jump,t);
                    Say("转了一圈，抓到你啦！",t,1900,false);if(calendar && D8.Details)Series(t,Move.Pivot,Move.Dizzy);
                }
            }
            if(Action==Move.Idle && !Busy && !OnTrip && !Occasion(t))
            {
                long quiet=t-Math.Max(lastContact,lastMouse);
                Frame? bedtime=SettleIn(quiet);
                if(bedtime.HasValue && t>=until)return bedtime.Value;
                if(AutoNap && !Working && quiet>=(Night ? 45000 : SleepAfter) && FocusEnd==0)
                {
                    Begin(Night ? Move.HugTail : Move.Sleep,t); lightSleep=true;
                    BondEvent("nap");Book.Page.Record(Action,Book.Wear,InBed,Book.MoonBed,this);
                    if(Book.Life.Bedtime && !Book.MutedInvites)Moment(InBed?"回到小窝，睡着啦":"团成一团，睡着啦");
                    Save();
                }
                else if(t<restUntil105 && !Working && FocusEnd==0)return SpiritPose(t);
                else if(Daily(t,quiet))return SpiritPose(t);
                else if(IdleMoment(t))return SpiritPose(t);
                else if(TryDress105(t,quiet))return SpiritPose(t);
                else if(calendar && !Working && !Book.MutedInvites && !peeked && !Night && FocusEnd==0 && t-lastContact>68000 && t>=until)
                {
                    Begin(Move.Sneak,t); peeked=true; Feel("想你",t,15500);
                    Say("偷偷看看你在干嘛",t,2100,false); nextIdle=t+44000;
                }
                else if(Working) return SpiritPose(t);
                else if(Follow && t-lastMouse<3600 && Eyes.Current>=0)
                    return t<glanceUntil ? new Frame(25,glance) :
                        t<glanceUntil+55 && glance<2 ? new Frame(25,4+glance) : Frame.Look(Eyes.Current);
                else
                {
                    Eyes.Reset();
                    if(quiet>=12000 && t>=nextIdle && (!AutoNap || quiet<(Night?45000:SleepAfter)-15000))
                    {
                        int n=whim.Next(smallMoves.Length);
                        if(n==lastSmall) n=(n+1)%smallMoves.Length;
                        lastSmall=n;
                        Begin(FocusEnd!=0 ? Move.Think : calendar && !Night && interlude++%3==0 ? SeasonMove : smallMoves[n],t);
                        if(Action==Move.Sneeze) Say("阿嚏！",t,1400,false);
                        nextIdle=t+whim.Next(24000,46000);
                    }
                }
            }
            return SpiritPose(t);
        }
    }
}
