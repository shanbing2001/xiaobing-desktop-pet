using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;

namespace Xiaobing
{
    // Store daily counts, never names, paths, clipboard text or conversations.
    // The optional memory layer owns the list, so clearing it is atomic even
    // when an unsuccessful save rolls the previous BondState back into place.
    public sealed partial class BondState
    {
        public List<MailDay> Letters {get;set;}
        [OnDeserialized]
        void CheckMailbox(StreamingContext context)
        {
            // A legacy save with paused memory has no trustworthy cutoff.
            if(Paused && Letters==null)Letters=new List<MailDay>();
            if(Letters!=null)Letters.RemoveAll(row=>row==null || row.Day.Year<2 || row.Day.Year>9998 || !row.Any);
        }
    }
    public sealed class MailDay
    {
        public string Date;
        public int Pats, Food, Play, Focus, Desk, Hugs, Garden, Cheers, Timers, HighFive, Talks, Visits;
        public long FocusMinutes;
        internal long FocusTotal {get{return FocusClock106.Total(Focus,FocusMinutes);}}
        internal static MailDay Read(DayPage p)
        {
            return new MailDay {Date=p.Date,Pats=p.Touches,Food=p.Meals,Play=p.Wins,
                Focus=p.Focus,FocusMinutes=p.FocusTotal,Desk=p.Codes+p.Reads,Hugs=p.Embraces+p.Hearts+p.Cuddles,Talks=p.Talks,Visits=p.VisitsAtHome,
                Garden=p.Flowers+p.GardenBlooms,Cheers=p.Cheers,Timers=p.Timers,HighFive=p.Wave};
        }
        internal bool Any {get{return Pats+Food+Play+Focus+Desk+Hugs+Garden+Cheers+Timers+HighFive+Talks+Visits>0;}}
        internal void Add(MailDay row,MailDay prev)
        {
            Pats+=Math.Max(0,row.Pats-prev.Pats);Food+=Math.Max(0,row.Food-prev.Food);
            Play+=Math.Max(0,row.Play-prev.Play);
            // Count only sessions since the last sync. Paused memory must not be backfilled.
            if(row.Focus>prev.Focus){
                FocusMinutes=FocusTotal+Math.Max(0L,row.FocusTotal-prev.FocusTotal);
                Focus+=row.Focus-prev.Focus;
            }
            Desk+=Math.Max(0,row.Desk-prev.Desk);Hugs+=Math.Max(0,row.Hugs-prev.Hugs);
            Garden+=Math.Max(0,row.Garden-prev.Garden);Cheers+=Math.Max(0,row.Cheers-prev.Cheers);
            Timers+=Math.Max(0,row.Timers-prev.Timers);HighFive+=Math.Max(0,row.HighFive-prev.HighFive);
            Talks+=Math.Max(0,row.Talks-prev.Talks);Visits+=Math.Max(0,row.Visits-prev.Visits);
        }
        internal DateTime Day
        {
            get
            {
                DateTime result;
                DateTime.TryParseExact(Date,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out result);
                return result;
            }
        }
        internal static List<MailDay> Recent(BondState b)
        {
            if(b.Paused || b.Letters==null)return new List<MailDay>();
            return b.Letters.Where(r=>r!=null && r.Any && r.Day.Year>=2 && r.Day.Year<=9998).OrderByDescending(r=>r.Date,StringComparer.Ordinal).ToList();
        }
        internal string Note()
        {
            var lines=new List<string>();
            if(Focus>0)lines.Add("陪你走完了 "+Focus+" 轮专注。钟响的时候，我才舍得伸个懒腰。");
            if(Desk>0)lines.Add("和你在书桌前坐了 "+Desk+" 回。我把尾巴收得小小的，给你腾个位置。");
            if(Timers>0)lines.Add("我帮你守了 "+Timers+" 次计时。等结果的空当，记得也给自己倒杯水。");
            if(Cheers>0)lines.Add("给你撒了 "+Cheers+" 回彩带。藏一小片在信里，拆开它，再庆祝一次吧。");
            if(Play>0)lines.Add("我们在院子里玩了 "+Play+" 局。跑回来的路上，我的影子也追着你。");
            if(Garden>0)lines.Add("我们等的花开了。压一片花瓣在纸里，明年再看，还能记得它的颜色吗？");
            if(Food>0)lines.Add("你给了我 "+Food+" 份点心。信角沾了一点碎屑，是我偷吃的时候掉的。");
            if(Pats>0)lines.Add("你摸了我 "+Pats+" 次。"+new[]{
                "耳尖一直暖到现在，连字都写得有点歪。",
                "下次你伸手时，我会把脑袋再低一点，好让你够得着。",
                "你猜怎么着？我刚试着用爪子摸了摸自己，还是你的手更暖。",
                "我刚理顺的毛又翘起来了。先留着，看你下次会不会发现。"}[(Day.Day+Pats)%4]);
            if(Hugs>0)lines.Add("悄悄数了数，我们有 "+Hugs+" 次亲近的瞬间。把尾巴绕个圈，再送你一个暖乎乎的抱抱。");
            if(HighFive>0)lines.Add("我的爪爪和你碰了 "+HighFive+" 回。明天见面，换我先伸手。");
            if(Talks>0)lines.Add("我们聊了 "+Talks+" 句。悄悄话留在那一刻就好，这里只画两只竖起来听的耳朵。");
            if(Visits>0)lines.Add("你来小屋看了我 "+Visits+" 回。等你下次推开门，窗边的好位置还是你的。");
            if(lines.Count==0)return "";
            int first=(Day.Day+Day.Month)%lines.Count;
            if(lines.Count==1)return lines[0]+(Day.Day%2==0?"\n\n明天见面，也让我先跟你打招呼。":"\n\n写到这里，我要在落款旁边按个爪印了。");
            return lines[first]+"\n\n"+lines[(first+1)%lines.Count];
        }
        internal List<string> Facts()
        {
            var lines=new List<string>();
            if(Focus>0)lines.Add("专注 "+FocusTotal+" 分钟");
            if(Desk>0)lines.Add("书桌作伴 "+Desk+" 次");
            if(Pats>0)lines.Add("摸摸 "+Pats+" 次");
            if(Food>0)lines.Add("点心 "+Food+" 份");
            if(Play>0)lines.Add("游戏 "+Play+" 局");
            if(Hugs>0)lines.Add("亲近 "+Hugs+" 次");
            if(Cheers>0)lines.Add("庆祝 "+Cheers+" 次");
            if(Timers>0)lines.Add("计时 "+Timers+" 次");
            if(HighFive>0)lines.Add("碰爪 "+HighFive+" 次");
            if(Garden>0)lines.Add("花开 "+Garden+" 次");
            if(Talks>0)lines.Add("聊天 "+Talks+" 句");
            if(Visits>0)lines.Add("逛小屋 "+Visits+" 次");
            return lines;
        }
        internal string Summary(){return string.Join("  ·  ",Facts());}
    }
    internal sealed class MailPeriod
    {
        internal DateTime Start;
        internal bool Month;
        internal int Days;
        internal readonly MailDay Total=new MailDay();
        internal readonly List<MailDay> Notes=new List<MailDay>();
        internal string Label
        {
            get {return Month?Start.ToString("yyyy 年 M 月"):Start.ToString("yyyy.MM.dd")+" – "+Start.AddDays(6).ToString("MM.dd");}
        }
        internal static List<MailPeriod> Group(List<MailDay> dates,bool month)
        {
            var periods=new List<MailPeriod>();
            foreach(var row in dates)
            {
                DateTime d=row.Day;
                DateTime key=month?new DateTime(d.Year,d.Month,1):d.AddDays(-((int)d.DayOfWeek+6)%7);
                if(periods.Count==0 || periods.Last().Start!=key)periods.Add(new MailPeriod{Start=key,Month=month});
                var p=periods.Last();
                p.Total.Add(row,new MailDay());p.Days++;p.Notes.Add(row);
            }
            return periods;
        }
        internal string Caption()
        {
            if(Total.Focus+Total.Desk>0)return "你写下一行，我就往你身边挪一点。";
            if(Total.Garden>0)return "花开的时候，连窗台也亮了一点。";
            if(Total.Play>0)return "院子里多了两行跑来跑去的脚印。";
            if(Total.Food>0)return "最甜的一口，想偷偷留给你。";
            if(Total.Cheers>0)return "那些小小的胜利，我都替你数着。";
            if(Total.Timers>0)return "和你一起等，时间也长出了小尾巴。";
            return "又攒了一些想起就会摇尾巴的瞬间。";
        }
    }
    internal sealed class MailStory
    {
        internal string Title,Text,Gate;
        internal bool Open {get{return Text!=null;}}
        internal static List<MailStory> Chapters(Diary d)
        {
            var stories=new List<MailStory>();
            if(d.Bond.Paused)return stories;
            string[] titles={"窗边的小住客","一根翘起的毛","给你的那一半","两串脚印","守着灯的小狐狸","往返的礼物","窗台上的春天","多一把椅子","第一张纪念邮票"};
            string[] text={
                "那天我刚把鼻尖探出桌角，正巧看见你。想了好久该怎么打招呼，结果尾巴先替我挥了挥。于是，我决定住在这里。",
                "你伸手过来的时候，我还是忍不住缩了一下。等你松开，我才发现自己悄悄朝你的指尖挪了好几步。那一小撮卷毛，后来一直没梳平。",
                "第一次收到点心，我认真地把它分成两半。一半是给你的。另一半呢？嗯……我想不起来了，嘴角怎么有一点甜？",
                "第一次玩到终点，我转头去看草地。小小的是我的爪印，长长的是跑动的影子。下一局，也要一起出发。",
                "我在桌角点了一盏想象中的小灯。你专心时它就稳稳地亮着。我没有去碰它，连尾巴尖都轻轻放下了。",
                "送出第一件纪念品以后，我老是去看那个空空的口袋。后来才知道，那是刚好多出来的地方，可以装下新的冒险。",
                "花瓣一点点展开，我趴在窗边，眨一下眼就怕错过。最想告诉你的是，原来每天等一等，真的能等到春天。",
                "第一次带你走进小屋，我忙着挪桌子、铺垫子。最后还是觉得，最要紧的事应该是再搬一把椅子，挨着我。",
                "我把第一份纪念礼物捧在爪子上，绕着桌角走了一圈。那大概是世界上最短的一趟邮路。"};
            for(int i=0;i<titles.Length;i++)
            {
                string stamp=d.Bond.First[i];
                stories.Add(new MailStory{Title=titles[i],Text=String.IsNullOrEmpty(stamp)?null:text[i],Gate=String.IsNullOrEmpty(stamp)?BondState.Moments[i]:stamp});
            }
            int[] thresholds={5,15,66,100,300,1000};
            string[] names={"留给你的空位","同一条小路","换季的围巾","不必说出口","极光下的约定","最后一页是空的"};
            string[] pieces={
                "我把垫子往旁边挪了挪。你看，这里刚好还能坐下一个人。如果今天想歇一会儿，就选这个位置吧。",
                "小狐狸常走的路，最初只有一排浅浅的爪印。多走几次，草就向两边倒下去。现在呀，闭上眼我也认得回你身边的路。",
                "我有一条很长的围巾，春天缝进花瓣，秋天夹进一片枫叶。冬天只要一拉，就能把我们两个裹在一起。",
                "我练习过很多次怎么问你今天过得好不好。等你坐下来，却只想轻轻靠近你。有时，听两个人安安静静的呼吸就够了。",
                "要是今晚窗外有极光，我想把最亮的那一角剪下来，做成你书里的书签。读到累了，就从这里接着做一个彩色的梦。",
                "我给纪念册的每一页都编了号码。编到末尾，忽然舍不得写下最后一个。那一页留白吧，明天我们还要写新的故事。"};
            for(int i=0;i<names.Length;i++)stories.Add(new MailStory{Title=names[i],Gate="亲密度 "+thresholds[i],Text=d.Points>=thresholds[i]?pieces[i]:null});
            return stories;
        }
    }
    internal sealed partial class Companion
    {
        MailDay mailLast;
        BondState mailOwner;
        internal void SyncMail()
        {
            var b=Book.Bond;
            if(b.Paused && b.Letters==null)b.Letters=new List<MailDay>();
            if(b.Paused || !b.Ready || Book.Pages.Count==0){mailLast=null;letterPending=false;return;}
            if(mailOwner!=b){mailOwner=b;mailLast=null;}
            // Legacy import occurs at most once and only with the first-meeting
            // marker. A cleared 7.0 memory deliberately has no such marker.
            if(b.Letters==null)
            {
                b.Letters=new List<MailDay>();
                if(!string.IsNullOrEmpty(b.First[0]))
                    foreach(var p in Book.Pages)
                    {
                        var row=MailDay.Read(p);
                        if(row.Any)b.Letters.Add(row);
                    }
            }
            MailDay now=MailDay.Read(Book.Page);
            if(mailLast!=null)
            {
                if(mailLast.Date!=now.Date)mailLast=new MailDay();
                var row=b.Letters.LastOrDefault();
                if(row==null || row.Date!=now.Date)row=new MailDay{Date=now.Date};
                row.Add(now,mailLast);
                if(row.Any && row!=b.Letters.LastOrDefault())b.Letters.Add(row);
            }
            mailLast=now;
        }
        internal string MailReunion(long elapsed)
        {
            if(Book.Bond.Paused || Book.MutedInvites || !LifeEnabled || elapsed<8*3600000 || Book.Bond.Letters==null)return "";
            var last=Book.Bond.Letters.LastOrDefault();
            if(last==null || !last.Any)return "";
            if(elapsed>=7L*86400000)
            {
                BondWelcome=Move.Embrace;
                return last.Hugs>0?"好久不见，再抱一次吧":"留了好多话，先抱抱你";
            }
            BondWelcome=elapsed>=86400000?Move.Wag:Move.Stretch;
            if(last.Focus+last.Desk>0)return "又见面啦，书桌给你留着";
            if(last.Play>0)return "回来啦！院子里再跑一圈？";
            if(last.Food>0)return "你来啦，还记得那口甜";
            if(last.Cheers>0)return "欢迎回来，星星还在这儿";
            return "你回来啦，耳朵也竖起来了";
        }
    }
}
