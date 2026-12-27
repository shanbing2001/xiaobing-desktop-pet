using System;
using System.Windows;

namespace Xiaobing
{
    internal sealed partial class Companion
    {
        internal const string Caption="小冰桌宠";
        internal static readonly Move[] Surprises={Move.Love,Move.Cover,Move.Full,Move.Pounce,Move.Camera,Move.Letter,Move.Cake,Move.Fireworks};
        readonly Gestures gestures=new Gestures();
        long earStart,blinkAt=4600;
        internal bool Blinking102(long t){return t>=blinkAt-120 && t<=blinkAt+420 && Action==Move.Idle && !Busy && !Working;}
        long nextInvite=104000,nextNudge=122000,earTime=-20000,studyBreak=2700000,feedAt=-100000;
        int earCount,fruitCount;
        long queuedAt,queuedUntil;
        Move queued;
        internal long Age(long t){return t-since;}
        internal bool Working {get{return DeskNow!=0;}}
        internal Habits Personality {get; private set;}
        internal bool Inviting {get {return Action==Move.Invite;}}
        DateTime localNow=DateTime.Now;
        internal static string DeskName(int kind){return kind==1?"编程陪伴":kind==2?"论文陪伴":"自由活动";}
        internal void Desk(int mode,long t)
        {
            if(mode<0 || mode>2) return;
            D8.Desk=0;
            if(Book.WorkMode!=mode)
            {
                Book.WorkMode=mode;
                if(mode!=0)BondEvent("study");
                if(mode==1)Book.Page.Codes++;
                if(mode==2)Book.Page.Reads++;
                if(Night && mode>0)Book.Page.NightSeen=true;
                studyBreak=t+2700000;
                Save();
            }
            Play(mode==1?Move.Code:mode==2?Move.Read:Move.Wave,t);
            Say(mode==0?"好呀，我去玩一会儿":mode==1?"戴好眼镜，开始敲代码":"我来帮你翻页",t,2400,false);
        }
        internal void SetAlarm(int minutes,DateTime utcNow)
        {
            if(minutes<0 || minutes>1440)return;
            Book.AlarmUtc=minutes==0?0:utcNow.AddMinutes(minutes).Ticks;
            Book.Reminder=false;Save();
        }
        internal string AlarmText(DateTime utcNow)
        {
            if(Book.Reminder) return "实验计时已到";
            if(Book.AlarmUtc==0)return "未开始";
            long n=Math.Max(0,(Book.AlarmUtc-utcNow.Ticks+9999999)/10000000);
            return (n/3600).ToString("00")+":"+(n/60%60).ToString("00")+":"+(n%60).ToString("00");
        }
        internal void AlarmTick(DateTime utcNow,long t,bool quiet=false)
        {
            if(Book.AlarmUtc==0 || Book.AlarmUtc>utcNow.Ticks)return;
            Book.AlarmUtc=0;Book.Reminder=true;Book.Page.Timers++;
            if(quiet){Save();return;}
            if(!Stroking && !Running && !OnTrip && !Asleep)Play(Move.Paw,t);
            Say("实验计时到啦，去看看吧",t,20000,true);Save();
        }
        internal bool SetBirthday(int date)
        {
            if(date!=0 && !Diary.ValidBirthday(date))return false;
            Book.Birthday=date;Save();return true;
        }
        internal void ReturnHug(long t)
        {
            Contact(t);Begin(Move.Cuddle,t);
            if(!Book.MutedInvites && Book.Link.Echo)Say(Pick(Move.Cuddle,"回来啦，抱一下","蹭到你的手啦","今天的抱抱送到啦"),t,2600,false);
            if(Book.Level>=2 && whim.Next(4)==0)Series(t,Move.Love);
        }
        internal void HeartReplay(long t)
        {
            if(!Book.Found(0))return;
            Contact(t);Begin(Move.Love,t);Say("送给你一颗心",t,2100,false);
        }
        internal void Surprise(int i,long t)
        {
            if(i<0 || i>=8)return;
            if((i==4 || i==5) && !Book.Found(i))return;
            Book.Eggs|=1<<i;
            if(i==0)Book.Page.Hearts++;
            Move m=Surprises[i];
            Contact(t);Begin(m,t);Feel("惊喜",t,18000);
            string[] lines={"我也送你一颗心！","耳朵要被摸热啦","肚子都圆了呀","扑到你啦！","第七天的合影，笑一个","有一封信，去彩蛋页读吧","生日快乐，许个愿吧！","新年快乐，陪你看烟花"};
            Say(lines[i],t,Math.Max(2600,Animation.Get(m).Duration),false);
            Book.Page.Portrait(Animation.At(m,Animation.Get(m).Duration-100),Book.Wear,false,false,false,this);Save();
        }
        internal void Reward(int i,long t)
        {
            if(i<6 || i>=Book.Unlocked)return;
            switch(i)
            {
                case 6: Play(Move.Embrace,t);break;
                case 7: Book.Computer=!Book.Computer;if(Book.Computer) Book.Starlight=false;Play(Book.Computer?Move.Code:Move.Wave,t);break;
                case 8: Book.PJs=!Book.PJs;Play(Book.PJs?Move.Pajamas:Move.Wave,t);break;
                case 9: Book.Aurora=!Book.Aurora;Play(Move.Wish,t);break;
                case 10:Book.Starlight=!Book.Starlight;if(Book.Starlight) Book.Computer=false;Play(Book.Starlight?Move.StarForm:Move.Wave,t);break;
                case 11:Play(Move.Album,t);break;
            }
            Save();
        }
        void Next(Move m,long t) {queued=m;queuedAt=t+Animation.Get(Action).Duration;queuedUntil=queuedAt+3500;}
        bool FollowUp(long t)
        {
            if(queuedAt==0 || t<queuedAt)return false;
            long planned=queuedAt;
            queuedAt=0;
            if(t>queuedUntil || Action!=Move.Idle || Busy || OnTrip)return false;
            if(chain!=null && (Book.Celebrated<Book.Level || unlock!=null)){chain=null;return false;}
            if(queued==Move.Full)Surprise(2,t);
            else if(queued==Move.Cover && Show95(t)==1){Begin(Move.Cover,t);if(Book.Link.Echo)Say("刚刚的喷嚏，你没听见吧？",t,1650,false);}
            else if(queued==Move.Cover)Surprise(1,t);
            else if(queued==Move.Embrace)Play(Move.Embrace,t);
            else if(chain!=null)
            {
                while(chain.Count>0 && t-planned>=Animation.Get(queued).Duration)
                {
                    planned+=Animation.Get(queued).Duration;queued=chain.Dequeue();
                }
                if(t-planned>=Animation.Get(queued).Duration){chain=null;return false;}
                AdvanceLink(queued,planned);FoundMove(Action,t);
                if(Action==Move.HugTail){lightSleep=true;Book.Page.Record(Action,Book.Wear,InBed,Book.MoonBed,this);Save();}
                if(Action==Move.Stretch && Morning && Book.LastMorning!=today)
                {Book.LastMorning=today;Save();if(!Book.MutedInvites)Say("早安！一起伸个懒腰",t,2400,false);}
            }
            else AdvanceLink(queued,t);
            return true;
        }
        void AfterTouch(Move move,long t)
        {
            if(move==Move.EarLeft || move==Move.EarRight)
            {
                if(t-earStart>12000)earCount=0;
                if(earCount==0)earStart=t;
                if(t-earTime>=220){earCount++;earTime=t;}
                if(earCount>=3){earCount=0;Surprise(1,t);}
            }
            if(move==Move.Berry)
            {
                if(t-feedAt>90000)fruitCount=0;
                if(t-feedAt>450){feedAt=t;fruitCount++;}
                if(fruitCount>=5){fruitCount=0;Next(Move.Full,t);}
                else if(Personality.Favorite==0) Next(Move.Wag,t);
            }
            if(move==Move.Fish||move==Move.Cream||move==Move.Milk)
            {
                fruitCount=0;
                if(Personality.Favorite==(move==Move.Fish?2:move==Move.Cream?3:1))Next(Move.Wag,t);
            }
            if(move==Move.Cheer || move==Move.Water || move==Move.NightLight || move==Move.Embrace || move==Move.Comfort)
            {
                if(move==Move.Cheer)Book.Page.Cheers++;
                if(move==Move.Water)Book.Page.Drinks++;
                if(move==Move.NightLight)Book.Page.Late++;
                if(move==Move.Embrace||move==Move.Comfort)Book.Page.Embraces++;
                Book.Page.Portrait(Animation.At(move,Animation.Get(move).Duration-100),Book.Wear,false,false,false,this);
                Save();
            }
        }
        bool CalendarSurprise(long t)
        {
            int md=localNow.Month*100+localNow.Day;
            if(md==Book.Birthday && Book.LastCake!=today)
            { Book.LastCake=today;BondEvent("cake");Surprise(6,t);if(D8.Details)SnowMagic(13,t);Next(Move.Fireworks,t);queuedUntil=queuedAt+700;return true; }
            if(md==1231 && hour>=20 || md==101 && hour<2)
            {
                string year=(localNow.Year+(md==1231?1:0)).ToString();
                if(Book.LastFire!=year) {Book.LastFire=year;Surprise(7,t);return true;}
            }
            if(Book.Days>=7 && (Book.Eggs&16)==0){Surprise(4,t);return true;}
            if(Book.Days>=30 && (Book.Eggs&32)==0){Surprise(5,t);return true;}
            return false;
        }
        bool Mind(long t)
        {
            if(Book.MutedInvites || t<until)return false;
            if(Working && Book.Seven.Rest && t>=studyBreak)
            {
                studyBreak=t+2700000;
                if((breaks++&1)==0)Play(Move.Water,t);
                else {Play(Move.Stretch,t);Say("松松肩膀，看看远处吧",t,4800,false);}
                return true;
            }
            if(Night && Personality.Nights>0 && t>=nextNudge)
            {
                nextNudge=t+1800000;Play(Move.NightLight,t);return true;
            }
            if(Working || Night)return false;
            if(Book.LastStory!=today && Book.Pages.Count>=2 && t>19000)
            {
                Book.LastStory=today;Save();
                string story=Book.Recollection(true);
                if(!story.StartsWith("昨天没有"))
                {
                    Begin(Move.Think,t);Say(story.Split('，','。')[0],t,4100,false);return true;
                }
            }
            if(t<nextInvite || t-lastContact<24000)return false;
            nextInvite=t+300000;
            if(Personality.Plays>=2 && Book.Explore)
            {Play(Move.Invite,t);return true;}
            if(Personality.Pats>=5 && Book.Come)
            {Play(Book.Points>=100?Move.Embrace:Move.Ask,t);return true;}
            return false;
        }
        internal Frame SpiritPose(long t)
        {
            long dt=t-since;
            if(Action==Move.Dress && D8.Theme>0){
                int index=NativeTrack.Index(Move.Dress,dt);
                return new Frame(99,OutfitScore104.Stance(D8.Theme,index/47.0));
            }
            if(Action==Move.Carry && Swaying)return new Frame(64,2+(int)(dt/300%2));
            if(Stroking)
            {
                var hand=StrokeFrame(t);if(hand.HasValue)return hand.Value;
                if(calendar && Book.Seven.Motion && dt>=1560 && dt<4300)return Animation.At(Move.Lap,Math.Min(2460,dt-1560));
                if(dt>=4300) return new Frame(22,dt<4550?1:dt<4800?2:dt<5050?3:4+(int)((dt-5050)/680%2));
                if(dt>2600) return new Frame(11,3+(int)((dt-2600)/460%2));
            }
            if(Asleep && Book.PJs)return dt<1550?Animation.At(Move.Pajamas,dt):new Frame(39,2);
            if(Asleep && calendar && (Book.Seven.Sleep!=0 || (Book.Life.Bedtime && !Book.MutedInvites && Book.Seven.Motion)))return SleepPose(dt);
            if(Asleep && lightSleep && calendar && Book.Life.Bedtime && !Book.MutedInvites)
                return Night?Animation.At(Move.HugTail,dt+2600):new Frame(51,dt%6300<950?4:5);
            if(Action==Move.Idle)
            {
                if(Working){if(D8.Desk==1 && DeskNow==1 && dt%11900<3100 && Book.Wear==0 && D8.Style==0 && Worn<0 && D8.Theme==0)return new Frame(99,(int)(dt%11900<2650?0:2));return Animation.At(DeskNow==1 ? Move.Code : Move.Read,dt);}
                if(Book.Computer)return Animation.At(Move.Code,dt);
                if(Book.Starlight)return Animation.At(Move.StarForm,dt);
                if(!Busy && Book.Seven.Motion && calendar && t>=nextFlick){if(t-nextFlick<Animation.Get(Move.Wiggle).Duration)return Animation.At(Move.Wiggle,t-nextFlick);nextFlick=t+whim.Next(11600,24800);}
                if(calendar && !Busy && Book.Seven.Motion && t>=blinkAt)
                {
                    long phase=t-blinkAt;
                    if(TouchEnabled102 && Manner(t)==Manner102.Sleepy)phase=phase*2/3;
                    if(phase<246)return new Frame(0,phase<68?2:phase<167?3:4);
                    blinkAt=t+whim.Next(2900,8300);
                }
                if(Worn>=0)return new Frame(63,Worn);
                if(!Busy && Book.Wear==0 && Book.Seven.Motion && dt%18700>=7350 && dt%18700<11550)
                    return Animation.At(Move.Flutter,dt%18700-7350);
                if(!Busy && Book.Wear==0 && dt%14000<3560 && dt>14000) return Animation.At(Move.Slow,dt%14000);
            }
            if(calendar && Action==Move.Idle && Book.Seven.Motion)return new Frame(0,dt%5580<2510?0:dt%5580<4340?1:5);
            return Animation.At(Action,dt);
        }
    }
}
