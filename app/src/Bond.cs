using System;
using System.Globalization;

namespace Xiaobing
{
    // Local 7.0 memory. Fixed-size counters and first dates only. No chat,
    // raw input, executable names, or records of activity outside the pet.
    public sealed partial class BondState
    {
        public bool Ready, Paused;
        public int Joy=78, Fullness=70, Energy=84, Curiosity=65, Attachment=42;
        public long LastSeen;
        public int[] Touch=new int[5], Treats=new int[4], Temper=new int[4];
        // One vote per local day and period. A long session cannot dominate.
        public int[] Votes=new int[18], LastVote=new int[18];
        public string[] First=new string[9];
        internal static readonly string[] Zones={"脑袋","耳朵","脸颊","肚皮","尾巴"};
        internal static readonly string[] Kinds={"黏人","活泼","温柔","独立"};
        internal static readonly string[] Styles={"把脑袋靠近你，等一个摸摸。","每次看到玩具，尾巴就不听话。","你忙的时候，我就在旁边陪你。","我喜欢自己到处看看，再回来找你。"};
        internal static readonly string[] Moments={"第一次见面","第一次摸摸","第一份点心","第一次一起玩","第一次专心作伴","第一次送你纪念品","第一次看到花开","第一次一起逛小屋","第一次收到纪念礼物"};
        internal static readonly string[] Lines={"我在桌角给自己找到了一个家。","那天你碰了碰我，耳朵都暖了。","我把最后一口吃得特别慢。","玩累了，尾巴还在摇呢。","我们一起安安静静地坐了一会儿。","这件小心意，想一直留给你。","等了好几天，终于见到花了。","从那天起，屋子里有了两份脚印。","第一次把相伴的礼物交给你。"};
        internal static readonly string[] Labels={"亲密度","愉悦度","饱腹感","精力值","好奇心","依恋感"};
        internal static int Clip(int n){return Math.Max(0,Math.Min(100,n));}
        static int[] Counters(int[] source,int count)
        {
            if(source==null || source.Length!=count)return new int[count];
            for(int i=0;i<count;i++)source[i]=Math.Max(0,Math.Min(99999999,source[i]));
            return source;
        }
        internal void Normalize()
        {
            Touch=Counters(Touch,5);Treats=Counters(Treats,4);Temper=Counters(Temper,4);
            Votes=Counters(Votes,18);LastVote=Counters(LastVote,18);
            if(First==null || First.Length!=Moments.Length)First=new string[Moments.Length];
            for(int i=0;i<First.Length;i++)
            {
                DateTime date;
                if(!DateTime.TryParseExact(First[i],"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out date))First[i]=null;
            }
            if(LastSeen<0 || LastSeen>DateTime.MaxValue.Ticks)LastSeen=0;
            Joy=Clip(Joy);Fullness=Clip(Fullness);Energy=Clip(Energy);
            Curiosity=Clip(Curiosity);Attachment=Clip(Attachment);
        }
        internal void Mark(int i,string date)
        {
            if(string.IsNullOrEmpty(First[i]) && !string.IsNullOrEmpty(date))First[i]=date;
        }
        internal static int Top(int[] arr,int start,int count,int threshold)
        {
            int best=-1,max=threshold-1;
            for(int j=start;j<start+count;j++)
            {
                if(arr[j]>max){best=j-start;max=arr[j];}
                else if(arr[j]==max)best=-1;
            }
            return best;
        }
        internal int Zone {get{return Top(Touch,0,5,2);}}
        internal int Favorite {get{return Top(Treats,0,4,2);}}
        internal int Kind {get{return Top(Temper,0,4,3);}}
        internal int Period(int which){return Top(Votes,which*6,6,2);}
        internal void Vote(int which,int period,DateTime now)
        {
            int ix=which*6+period,stamp=now.Year*10000+now.Month*100+now.Day;
            if(LastVote[ix]>=stamp)return;
            LastVote[ix]=stamp;
            Votes[ix]=Math.Min(999999,Votes[ix]+1);
        }
        internal void Nudge(int trait,int amount)
        {
            if(Temper[trait]>=30)
                for(int i=0;i<4;i++)Temper[i]/=2;
            Temper[trait]+=amount;
        }
        internal void Start(Diary d)
        {
            if(Ready || Paused || string.IsNullOrEmpty(d.Met))return;
            Ready=true;
            Mark(0,d.Met);
            foreach(var p in d.Pages)
            {
                if(p.Touches>0)Mark(1,p.Date);
                if(p.Meals>0)Mark(2,p.Date);
                if(p.Wins>0)Mark(3,p.Date);
                if(p.Focus+p.Codes+p.Reads>0)Mark(4,p.Date);
                if(p.Moments().Contains("给你留了一份"))Mark(5,p.Date);
                if(p.Flowers>0)Mark(6,p.Date);
                if(p.VisitsAtHome>0)Mark(7,p.Date);
                Touch[0]+=p.Head;Touch[1]+=p.Ears;Touch[2]+=p.Cheeks;Touch[3]+=p.Belly;Touch[4]+=p.Tail;
                Treats[0]+=p.Berry;Treats[1]+=p.Milk;Treats[2]+=p.Fish;Treats[3]+=p.Cream;
                Temper[0]+=p.Touches;
                Temper[1]+=p.Wins*3;
                Temper[2]+=p.Meals+2*(p.Codes+p.Reads+p.Focus);
                Temper[3]+=p.VisitsAtHome;
            }
            if(d.KeepsakeMask!=0 && (d.KeepsakeMask&(d.KeepsakeMask-1))==0)Mark(5,d.Keepsakes.ClaimedDate);
            // A single-day save unambiguously places the first day gift.
            if(d.PresentedDay==1 && d.Days==1)Mark(8,d.Met);
            int max=12;foreach(int v in Temper)max=Math.Max(v,max);
            for(int i=0;i<4;i++)Temper[i]=(int)(12L*Temper[i]/max);
            Attachment=42+Math.Min(35,d.Points/4);
            Normalize();
        }
        internal string Habit(int i)
        {
            int p=Period(i);
            return p<0?"还在观察":Companion.Hours[p]+"  ·  "+Votes[i*6+p]+" 天";
        }
        internal string Schedule()
        {
            int interact=Period(0),study=Period(1),rest=Period(2);
            if(interact<0 && study<0 && rest<0)return "我还在慢慢认识你的作息。多在同一时段一起待几天，我就会记住啦。";
            return (interact<0?"":"你常在"+Companion.Hours[interact]+"来找我。")+
                   (study<0?"":"我们常在"+Companion.Hours[study]+"专心做事。")+
                   (rest<0?"":"我最常在"+Companion.Hours[rest]+"打盹。");
        }
        internal string TouchLine()
        {
            return Zone<0?"再多摸摸我，我就知道你常摸哪里啦。":"你最常摸我的"+Zones[Zone]+"，记住了 "+Touch[Zone]+" 次。";
        }
        internal string TasteLine()
        {
            return Favorite<0?"还没有最常吃的点心呢。":"你给我最多的是"+Habits.Snacks[Favorite]+"，已经有 "+Treats[Favorite]+" 份啦！";
        }
        internal string KindLine()
        {
            return Kind<0?"我还在长大呢。一起玩、读书、逛小屋，都会改变我的性格。":"最近的我有点"+Kinds[Kind]+"。"+Styles[Kind];
        }
    }

    public sealed partial class Diary
    {
        BondState bond;
        public BondState Bond
        {
            get {return bond??(bond=new BondState());}
            set {bond=value??new BondState();bond.Normalize();}
        }
    }

    internal sealed partial class Companion
    {
        long bondLast=-1,bondDuration,bondFlush,bondGap,bondHidden=-1;
        bool bondStarted;
        internal Move BondWelcome {get;private set;}
        internal string BondCharacter {get{return Book.Bond.Paused || Book.Bond.Kind<0 ? "" : BondState.Kinds[Book.Bond.Kind];}}
        internal string BondThought
        {
            get
            {
                var b=Book.Bond;
                if(b.Paused)return "";
                if(b.Energy<48)return "借你的桌角打个盹";
                if(b.Fullness<58 && b.Favorite>=0)return "有点想吃"+Habits.Snacks[b.Favorite]+"啦";
                if(b.Period(1)==LifePeriod)return "到我们常常专心的时候啦";
                if(b.Period(2)==LifePeriod && b.Energy<75)return "到小狐狸打盹的时间啦";
                if(b.Zone>=0 && b.Attachment>=60)return "再摸摸我的"+BondState.Zones[b.Zone]+"呀";
                if(b.Curiosity>=80)return "去小屋里探探险吧";
                if(b.Joy>=88)return "今天，尾巴停不下来啦";
                return b.Kind<0?"":new[]{"想靠你近一点","一起玩一会儿吧","我在这里陪你","我去看看窗外吧"}[b.Kind];
            }
        }
        // Called from the calendar tick. Aging is limited to live, visible time.
        // The first call captures offline duration before the new timestamp is set.
        internal bool BondTime(long t)
        {
            var b=Book.Bond;
            if(b.Paused || bondHidden>=0)return false;
            if(!bondStarted)
            {
                b.Start(Book);
                if(!b.Ready)return false;
                bondStarted=true;bondLast=t;
                bondGap=b.LastSeen==0?0:Math.Max(0,(localNow.Ticks-b.LastSeen)/TimeSpan.TicksPerMillisecond);
                b.LastSeen=localNow.Ticks;bondFlush=t+1800000;
                return true;
            }
            long dt=t-bondLast;
            bondLast=t;
            if(dt>0 && dt<=10000)bondDuration+=dt;
            if(bondDuration>=300000)
            {
                bondDuration-=300000;
                if(Working || FocusEnd>0){b.Mark(4,Book.Through);b.Vote(1,LifePeriod,localNow);}
                b.Energy=Asleep?Math.Min(100,b.Energy+6):Math.Max(44,b.Energy-(Working || FocusEnd!=0?2:1));
                if(!Asleep)b.Fullness=Math.Max(48,b.Fullness-1);
                b.Joy+=Math.Sign(76-b.Joy);
                b.Curiosity+=Math.Sign(65-b.Curiosity);
            }
            if(t<bondFlush)return false;
            b.LastSeen=localNow.Ticks;bondFlush=t+1800000;
            return true;
        }
        internal void BondAway(long t)
        {
            if(bondHidden<0)bondHidden=t;
        }
        internal string BondHello(long t)
        {
            long elapsed=bondHidden>=0?Math.Max(0,t-bondHidden):bondGap;
            bondHidden=-1;bondGap=0;bondLast=t;BondWelcome=Move.Wave;
            if(Book.Bond.Paused || Book.MutedInvites || !LifeEnabled || Working || FocusEnd!=0 || elapsed<2700000)return "";
            string mail=MailReunion(elapsed); if(mail.Length>0)return mail;
            if(elapsed>=7L*86400000)
            {BondWelcome=Move.Embrace;return "好久不见，先抱一抱"; }
            if(elapsed>=86400000)
            {BondWelcome=Move.Wag;return "你回来啦，尾巴停不下来了"; }
            if(elapsed>=8*3600000)
            {BondWelcome=Move.Stretch;return "睡了个好觉，又见面啦"; }
            int usual=Book.Bond.Period(0);
            if(usual>=0 && LifePeriod<usual && !Night && usual!=5)return "今天比平时来得早呀";
            return "回来啦，给你留了位置";
        }
        internal void BondTouch(Move move)
        {
            var b=Book.Bond;if(b.Paused)return;
            int point=move==Move.Rub?0:move==Move.EarLeft || move==Move.EarRight?1:move==Move.Cheek?2:move==Move.Belly?3:move==Move.Tail?4:-1;
            int food=move==Move.Berry?0:move==Move.Milk?1:move==Move.Fish?2:move==Move.Cream?3:-1;
            if(point>=0)
            {
                b.Touch[point]++;b.Mark(1,Book.Through);
                BondEvent("pat");
            }
            if(food>=0)
            {
                b.Treats[food]++;b.Mark(2,Book.Through);
                BondEvent("feed");
            }
        }
        internal void BondEvent(string activity)
        {
            var b=Book.Bond;
            if(b.Paused)return;
            string day=Book.Through;
            switch(activity)
            {
                case "pat": b.Joy+=5;b.Attachment+=2;b.Nudge(0,2);break;
                case "play": b.Joy+=8;b.Curiosity+=8;b.Energy-=4;b.Attachment++;b.Mark(3,day);b.Nudge(1,3);break;
                case "feed": b.Joy+=4;b.Fullness+=15;b.Energy+=3;b.Attachment++;b.Nudge(2,1);break;
                case "study": b.Joy+=2;b.Attachment++;b.Mark(4,day);b.Vote(1,LifePeriod,localNow);b.Nudge(2,3);break;
                case "explore": b.Curiosity+=6;b.Joy+=2;b.Nudge(3,2);b.Mark(7,day);break;
                case "nap": b.Energy+=12;b.Vote(2,LifePeriod,localNow);break;
                case "gift": b.Joy+=5;b.Attachment+=2;b.Mark(5,day);break;
                case "bloom": b.Joy+=6;b.Curiosity+=4;b.Mark(6,day);break;
                case "present": b.Mark(8,day);break;
                case "cake": b.Joy+=4;b.Attachment+=1;break;
                default:return;
            }
            if(activity!="nap" && activity!="gift" && activity!="bloom" && activity!="present" && activity!="cake")
                b.Vote(0,LifePeriod,localNow);
            b.Joy=BondState.Clip(b.Joy);b.Fullness=BondState.Clip(b.Fullness);b.Energy=Math.Max(38,BondState.Clip(b.Energy));
            b.Curiosity=BondState.Clip(b.Curiosity);b.Attachment=BondState.Clip(b.Attachment);
            if(bondHidden<0)b.LastSeen=localNow.Ticks;
        }
        // Clearing this optional layer must never clear the diary, old saves or
        // achievements. The Ready flag prevents importing that diary again.
        internal bool ChangeBond(bool pause,bool clear)
        {
            var oldSnow=S100;var old95=S95;var old=Book.Bond;long previous=old.LastSeen;
            var familiarity=D8.Familiar;int eggs=D8.Eggs;
            if(clear){Book.Snow=oldSnow.Forget();Book.Spirit95=new Soul95{Seeded=true};D8.Familiar=new int[15];D8.Eggs=0;}
            if(clear)Book.Bond=new BondState{Ready=true,Paused=true};
            else
            {
                if(old.Paused==pause)return true;
                old.Paused=pause;
                if(!pause)old.LastSeen=localNow.Ticks;
            }
            Save();
            if(SaveProblem)
            {
                if(!clear){old.Paused=!pause;old.LastSeen=previous;}
                Book.Snow=oldSnow;Book.Spirit95=old95;D8.Familiar=familiarity;D8.Eggs=eggs;Book.Bond=old;return false;
            }
            bondLast=-1;bondDuration=bondGap=0;bondStarted=false;
            return true;
        }
    }
}
