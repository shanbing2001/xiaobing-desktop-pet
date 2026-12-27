using System;
using System.Globalization;
using System.Windows;

namespace Xiaobing
{
    public sealed class Soul95
    {
        public int[] Traits=new int[6], Clothes=new int[29], Rooms=new int[12], Food=new int[4];
        public int EggMask,Milestone,PhotoWear,PhotoSet,PhotoStyle,PhotoTheme;
        public bool Seeded;
        public string Holiday="",Panda="",PhotoDate="";
        static int[] Fixed(int[] source,int n)
        {
            var a=new int[n];
            if(source!=null)for(int i=0;i<Math.Min(n,source.Length);i++)a[i]=Math.Max(0,Math.Min(99999,source[i]));
            return a;
        }
        internal void Normalize()
        {
            Traits=Fixed(Traits,6);Clothes=Fixed(Clothes,29);Rooms=Fixed(Rooms,12);Food=Fixed(Food,4);
            EggMask&=1023;
            if(Array.IndexOf(Companion.Goals95,Milestone)<0)Milestone=0;
            if(PhotoDate==null || PhotoDate.Length>10)PhotoDate="";
        }
        internal static int Best(int[] scores)
        {
            int j=-1;
            for(int i=0;i<scores.Length;i++)if(scores[i]>0 && (j<0 || scores[i]>scores[j]))j=i;
            return j;
        }
        internal static void Count(int[] a,int i){if(i>=0 && i<a.Length && a[i]<99999)a[i]++;}
        internal void Seed(Diary diary)
        {
            if(Seeded || diary.Bond.Paused)return;
            Seeded=true;
            foreach(var p in diary.Pages){
                Traits[0]+=p.Head+p.Cuddles+p.Embraces;
                Traits[1]+=p.Naps;
                Traits[2]+=p.Wins+p.Trips;
                Traits[3]+=p.Meals;
                Traits[4]+=p.Tail+p.Ears+p.VisitsAtHome;
                Traits[5]+=p.Focus+p.Reads+p.Codes;
                Food[0]+=p.Berry;Food[1]+=p.Milk;Food[2]+=p.Fish;Food[3]+=p.Cream;
            }
            Normalize();
        }
        internal Soul95 WithoutPreferences()
        {
            var copy=(Soul95)MemberwiseClone();
            copy.Seeded=true;copy.Traits=new int[6];copy.Clothes=new int[29];copy.Rooms=new int[12];copy.Food=new int[4];
            return copy;
        }
    }
    public sealed partial class Diary
    {
        Soul95 spirit95;
        public Soul95 Spirit95 {
            get{return spirit95??(spirit95=new Soul95());}
            set{spirit95=value??new Soul95();spirit95.Normalize();}
        }
    }
    internal sealed partial class Companion
    {
        internal static readonly int[] Goals95={150,300,520,1000,2026,5200,10000};
        internal static readonly string[] Traits95={"黏人","安静","活泼","贪吃","好奇","爱学习"};
        internal static readonly string[] Eggs95={"抱住鼠标","喷嚏与捂脸","耳尖节拍","迷你研究报告","晚安小枕头","流星雨","靠着你睡","圣诞礼物","新春作揖","纪念拥抱"};
        internal static readonly string[] Clues95={"多摸几次头顶","轻点同一个小鼻尖","左、右、左……","穿实验服去读书","夜里换上熊猫睡衣","星空下多坐一会儿","指针在身边静静等","圣诞节见","除夕傍晚见","亲密度的特别数字"};
        internal Soul95 S95 {get{return Book.Spirit95;}}
        internal bool ClearTraits95()
        {
            var old=S95;Book.Spirit95=old.WithoutPreferences();Save();
            if(SaveProblem){Book.Spirit95=old;return false;}
            return true;
        }
        internal void Visit95(int zone)
        {
            if(Book.Bond.Paused || zone<0 || zone>11)return;
            Soul95.Count(S95.Rooms,zone);Soul95.Count(S95.Traits,new[]{3,5,1,4,2,1,5,5,4,2,4,1}[zone]);Save();
        }
        long warm95=-1,watch95=-1;
        internal double Warm95(long t){return Math.Max(0,Math.Min(1,(warm95-t)/5500.0));}
        internal double Guard95(long t){return Math.Max(0,Math.Min(1,(watch95-t)/1350.0));}
        void Remember95(Move move,long t)
        {
            int id=-1,k=-1;
            switch(move){
                case Move.Rub:case Move.Cuddle:case Move.Chin:case Move.Embrace:case Move.Hold:case Move.Squeeze:id=0;break;
                case Move.HugTail:case Move.Sleep:id=1;break;
                case Move.Wave:case Move.Jump:case Move.Belly:id=2;break;
                case Move.Berry:k=0;break;case Move.Milk:k=1;break;case Move.Fish:k=2;break;case Move.Cream:k=3;break;
                case Move.Tail:case Move.EarLeft:case Move.EarRight:id=4;break;
                case Move.Read:case Move.Code:id=5;break;
            }
            if(k>=0){id=3;Feed100(k,t);}
            if(id==0 || id==2 || id==3)warm95=t+23000;
            if(Book.Bond.Paused || id<0)return;
            Soul95.Count(S95.Traits,id);Soul95.Count(S95.Food,k);
        }
        bool dressed95;
        internal void Wear95(int theme)
        {
            if(!Book.Bond.Paused && theme!=0)Soul95.Count(S95.Clothes,theme);
            dressed95=theme==9 || theme==10;
        }
        internal void Egg95(int i)
        {
            if(i<0 || i>=10 || Book.Bond.Paused || (S95.EggMask&(1<<i))!=0)return;
            S95.EggMask|=1<<i;Moment("发现了「"+Eggs95[i]+"」");Save();
        }
        internal void Straighten95(long t){if(D8.Details && Book.Seven.Motion)Series(t,Move.Scarf);}
        internal int Event95=-1;
        internal long EventStart95,EventEnd95;
        internal int Show95(long t){return t>=EventStart95 && t<EventEnd95?Event95:-1;}
        void Start95(int i,long t,int duration,Move move,string line)
        {
            if(Stroking){Stroking=false;followup=false;}
            savedAction=Move.Idle;
            Begin(move,t);Contact(t);
            Event95=i;EventStart95=t;EventEnd95=t+duration;
            if(Book.Link.Echo)Say(line,t,duration,false);
            if(i>=0 && i<10)Egg95(i);
        }
        int head95,nose95,ears95;
        long lastTap95=-16000;
        Move prev95;
        internal int EarSign95;
        internal void Touch95(Move m,long t)
        {
            if(!D8.Details || !Book.Seven.Motion)return;
            long gap=t-lastTap95;
            bool ear=m==Move.EarLeft || m==Move.EarRight;
            head95=m!=Move.Rub?0:gap<4200 && prev95==m?head95+1:1;
            nose95=m!=Move.Sniff?0:gap<1800 && prev95==m?nose95+1:1;
            ears95=!ear?0:gap<2300 && prev95!=m && (prev95==Move.EarLeft || prev95==Move.EarRight)?ears95+1:1;
            lastTap95=t;prev95=m;
            if(head95==10){head95=0;Start95(0,t,2600,Move.Cuddle,"抓到你的手啦，再抱一下！");}
            if(nose95==3){nose95=0;if(D8.Theme==24){SnowMagic(7,t);return;}Start95(1,t,2650,Move.Sneeze,"阿嚏！唔……不许笑。");Series(t,Move.Cover);}
            else if(nose95==2 && Book.Link.Echo)Say("鼻子要被你戳扁啦",t,1650,false);
            if(ears95==4){ears95=0;EarSign95=m==Move.EarLeft?-1:1;Start95(2,t,2100,Move.Wiggle,"左一下，右一下，跟上啦！");}
        }
        internal static bool Eve95(DateTime now)
        {
            if(now.Hour<17 || now.Month>2)return false;
            var cal=new ChineseLunisolarCalendar();
            if(now<cal.MinSupportedDateTime || now>=cal.MaxSupportedDateTime.Date)return false;
            DateTime next=now.Date.AddDays(1);
            return cal.GetMonth(next)==1 && cal.GetDayOfMonth(next)==1;
        }
        long invite95=75000;
        internal bool Occasion95(long t)
        {
            if(!calendar || Busy || Working || Book.MutedInvites || !LifeEnabled || FocusEnd!=0 ||
                !D8.Voluntary || OnTrip || !Book.Seven.Motion || t<until || t<EventEnd95 || t<4600)return false;
            if(!Book.Bond.Paused){
                if(D8.Seasonal && S95.Holiday!=today && (localNow.Month==12 && localNow.Day==25 || Eve95(localNow))){
                    S95.Holiday=today;
                    if(localNow.Month==12){Start95(7,t,3650,Move.Present,"嘘，圣诞礼物藏在这里！");PresentIndex=0;}
                    else Start95(8,t,4200,Move.Cheer,"给你拜年啦，岁岁平安！");
                    Save();return true;
                }
                if(Night && D8.Theme==4 && S95.Panda!=nightKey){
                    S95.Panda=nightKey;
                    Start95(4,t,4000,Move.Teddy,"枕头分你一半，一起睡吧。");Save();return true;
                }
                int mark=0;
                foreach(int k in Goals95)if(Book.Points>=k)mark=k;
                if(mark>S95.Milestone){
                    S95.Milestone=mark;S95.PhotoDate=today;
                    var look=PhotoLook.Of(this);
                    S95.PhotoStyle=look.Style;S95.PhotoTheme=look.Theme;S95.PhotoWear=look.Wear;S95.PhotoSet=look.Season;
                    Start95(9,t,3250,Move.Cuddle,mark+" 点啦，合照收好啦！");
                    Save();return true;
                }
            }
            if(dressed95 && (D8.Theme==9 || D8.Theme==10)){
                dressed95=false;Begin(Move.Read,t);if(Book.Link.Echo)Say("今天研究什么？我来记笔记！",t,3250,false);return true;
            }
            return false;
        }
        internal bool Invite95(long t)
        {
            if(!LifeEnabled || Working || !D8.Voluntary || Book.MutedInvites || !Book.Seven.Motion || t<EventEnd95 || t<until)return false;
            if(t<invite95 || t-lastContact<19500 || Book.Bond.Paused || !Book.Come || Night || t-lastMouse<2700)return false;
            invite95=t+Math.Max(112000,217000-900*Math.Min(105,S95.Traits[0]))+whim.Next(54000);
            int fav=Soul95.Best(S95.Clothes);
            var options=new System.Collections.Generic.List<int>();
            if(S95.Traits[0]>=6)options.Add(0);
            if(S95.Food[0]>=3 && Soul95.Best(S95.Food)==0)options.Add(1);
            if(S95.Rooms[5]>=3)options.Add(2);
            if(fav>0 && S95.Clothes[fav]>=3)options.Add(3);
            if(options.Count==0)return false;
            int pick=options[whim.Next(options.Count)];
            Begin(new[]{Move.Nuzzle,Move.Munch,Move.Wish,Move.Scarf}[pick],t);
            if(Book.Link.Echo)Say(pick==0?"把脑袋借你摸摸？":pick==1?"好想再吃一颗草莓呀。":pick==2?"今晚再去营地看星星吧！":"喜欢那套"+Wardrobe8[fav]+"！",t,2900,false);
            return true;
        }
        Point restPoint95;
        long beside95=-1,restCooldown95;
        internal bool SleepingBeside95;
        internal double RestSide95;
        internal void Near95(double x,double y,long t)
        {
            var here=new Point(x,y);
            double radius=here.X*here.X+here.Y*here.Y;
            if(!LifeEnabled || !AutoNap || !Book.Come || !D8.Voluntary || Book.MutedInvites || !Book.Seven.Motion ||
              t<restCooldown95 || radius<47*47 || radius>172*172 || (here-restPoint95).LengthSquared>64){
                restPoint95=here;beside95=-1;return;
            }
            if(beside95<0){beside95=t;return;}
            if(t-beside95<18000 || t<until || Action!=Move.Idle || t-lastContact<3500)return;
            RestSide95=Desktop.Clamp(x/70,-1,1);restCooldown95=t+100000;beside95=-1;
            Start95(6,t,3000,Move.Sleep,"靠着你，眯一小会儿……");
            SleepingBeside95=true;lightSleep=true;Book.Page.Record(Move.Sleep,Book.Wear,false,false,this);BondEvent("nap");Save();
        }
        internal void ForgetNear95(){beside95=-1;}
    }
}
