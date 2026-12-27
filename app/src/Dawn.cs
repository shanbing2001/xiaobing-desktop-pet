using System;
using System.Collections.Generic;
using System.Windows;
using System.Linq;
namespace Xiaobing
{
    public sealed partial class DawnState
    {
        public int ScalePercent;
        public int Eggs,Finds,Effects,Theme,Style,Desk,FocusCount,RestCount;
        public bool Details=true,Voluntary=true,Type=true,PresentHide=true,Seasonal=true;
        public string Notes="",Date="",LastRoom="";
        public int[] Sets=new int[4],Familiar=new int[15];
        public int TodayFocus,TodayRest;
        internal void Normalize()
        {
            if(Sets==null || Sets.Length!=4)Sets=new int[4];
            if(Familiar==null || Familiar.Length!=15)Familiar=new int[15];
            for(int i=0;i<4;i++)if(!Accessory108.Valid(Sets[i]))Sets[i]=0;
            if(Theme<0 || Theme>=Companion.Wardrobe8.Length)Theme=0;
            if(ScalePercent<40 || ScalePercent>180)ScalePercent=0;
            Style&=1023;Effects&=15;
            if(Desk<0||Desk>2)Desk=0;
            if(Notes==null)Notes="";
        }
        internal void Day(string date){if(date!=Date){TodayFocus=TodayRest=0;Date=date;}}
        internal void RecordFocus(string date){Day(date);FocusCount++;TodayFocus++;}
        internal void RecordRest(string date){Day(date);RestCount++;TodayRest++;}
    }
    public sealed partial class Diary
    {
        DawnState dawn;
        public DawnState Dawn{get{return dawn??(dawn=new DawnState());}set{dawn=value??new DawnState();dawn.Normalize();}}
    }
    internal sealed partial class Companion
    {
        internal DawnState D8{get{return Book.Dawn;}}
        internal static readonly string[] Secrets={"偷偷学你","假装睡觉","藏起草莓","擦擦屏幕","贴贴屏幕","画你的画像","围巾飞啦","晚安仪式"};
        internal static readonly string[] SecretHint={"鼠标在附近来回移动","打盹前悄悄睁眼","吃草莓时留一颗","空闲时帮你擦屏幕","在鼻尖附近停留","多陪小冰玩一会儿","散步回来遇见风","夜里准备睡觉"};
        static readonly string[] secretText={"你点这里，我也点这里","我才没偷偷看你呢","这一颗，留着待会儿吃","这块屏幕交给我啦","隔着屏幕贴一下","画好啦！猜猜这是谁","哎呀，围巾要飞走啦","被角掖好了，晚安呀"};
        long ambientAt=98000,readyAt=12000,nearSince=-1,nearPaw=-1,trackLast=-1,tailDue,afterAt,heartAt;
        long savedAge,holdStart;
        Move savedAction=Move.Idle;
        Queue<Move> savedTail;
        Move savedNext;
        bool hasNext;
        int berryTurn,headRun,lastEgg=-1;
        double prevX,prevY,handX,handY,fromX,fromY,petDistance,leanTo,lean,furthest;
        long handTime,leanTime;
        int rubZone;
        bool chest,followup;
        internal int Emotion(long t)
        {
            if(Asleep || Night && t-lastContact>30000 && Action==Move.Idle)return 5;
            if(Action==Move.Cuddle || Action==Move.Offer || Action==Move.Paw || Action==Move.Hold || Stroking)return 3;
            if(Action==Move.Shy || Action==Move.Squeeze || Action==Move.Cover)return 1;
            if(Action==Move.Dizzy || Action==Move.Sniff && taps==2 && latest==Move.Sniff)return 10;
            if(Action==Move.Fake || Action==Move.Stash || Action==Move.Mimic || Action==Move.Kicks)return 6;
            if(Action==Move.Jump || Action==Move.Wag || Action==Move.PlushHeart)return 0;
            if(Action==Move.Startle || Guard95(t)>.32)return 8;
            if(Action==Move.Applaud || Action==Move.Brake)return 9;
            if(Warm95(t)>.25)return 0;
            if(Action==Move.Expect || Eyes.Current>=0 && t-lastMouse<1400)return 2;
            if(t-lastContact>90000 && !Working)return 7;
            return 4;
        }
        internal static readonly string[] Feelings={"开心","害羞","好奇","撒娇","安心","困倦","调皮","想念","惊喜","得意","委屈"};
        internal string Nature
        {
            get
            {
                if(Book.Bond.Paused)return "随心自在";
                int hugs=D8.Familiar[0]+D8.Familiar[5]+D8.Familiar[8];
                if(D8.FocusCount*4>hugs+3)return "安静的小书友";
                if(hugs>=6 && hugs>D8.Familiar[6]+D8.Familiar[7])return "喜欢贴贴";
                if(D8.Familiar[6]+D8.Familiar[7]+D8.Familiar[9]>5)return "爱玩的小探险家";
                return BondCharacter;
            }
        }
        internal void Secret(int i,long t,bool demo)
        {
            if(i<0 || i>7)return;
            if(!demo && (!D8.Voluntary || t<afterAt || Working || FocusEnd>0 || Book.MutedInvites || !LifeEnabled || Busy || OnTrip))return;
            if(!demo && lastEgg==i && t<afterAt+65000)return;
            lastEgg=i;afterAt=t+46000;ambientAt=t+92000;
            Begin((Move)((int)Move.Mimic+i),t);
            if(i==2)Series(t,Move.PeekTail,Move.Munch);
            if(i==6)Series(t,Move.Scarf);
            if(i==7)Series(t,Move.HugTail);
            Say(secretText[i],t,2800,false);
            if(!Book.Bond.Paused && (D8.Eggs&(1<<i))==0)
            {D8.Eggs|=1<<i;Moment("发现了小冰的「"+Secrets[i]+"」");Save();}
        }
        internal void StartEgg(int i,long t)
        {
            if(i==7 && Book.Link.Sequences && Book.Seven.Motion)
            {Begin(Move.Lantern,t);Series(t,Move.Quilt,Move.Night,Move.HugTail);Say("关了灯也要记得说晚安",t,3100,false);
                if(!Book.Bond.Paused){D8.Eggs|=128;Save();}}
            else Secret(i,t,true);
        }
        internal void PauseForHand(long t)
        {
            if(Action==Move.Idle || Action==Move.Carry || Running || Asleep || Stroking || !D8.Details)return;
            switch(Action)
            {
                case Move.Read:case Move.Code:case Move.Scarf:case Move.Draw:case Move.Mimic:case Move.Clean:
                case Move.Aqua:case Move.Groom:case Move.Teddy:case Move.Bake:case Move.Fetch:case Move.Plush:
                case Move.BrushFur:case Move.Munch:case Move.Berry:case Move.Cream:case Move.Fish:case Move.Milk:
                    savedAction=Action;savedAge=Math.Max(0,t-since);holdStart=t;
                    savedTail=chain;hasNext=queuedAt>0;savedNext=queued;break;
            }
        }
        internal void ResumeLife(long t)
        {
            if(savedAction==Move.Idle)return;
            if(t-holdStart>12500 || Asleep || Running || Busy || OnTrip || FocusEnd>0 || important && t<until)
            {savedAction=Move.Idle;return;}
            if(Action!=Move.Idle || Stroking)return;
            var a=savedAction;savedAction=Move.Idle;
            Begin(a,t);since=t-Math.Min(savedAge,Math.Max(0,Animation.Get(a).Duration-460));
            if(hasNext){chain=savedTail;Next(savedNext,since);}
        }
        internal void StartHand(double x,double y,long t)
        {
            PauseForHand(t);handX=fromX=x;handY=fromY=y;petDistance=lean=leanTo=furthest=0;
            leanTime=handTime=t;rubZone=0;followup=false;chest=false;
        }
        internal void HandDelta(double dx,double dy,long t)
        {
            if(!D8.Details)return;
            handX+=dx;handY+=dy;
            petDistance+=Math.Sqrt(dx*dx+dy*dy);handTime=t;
            leanTo=Desktop.Clamp((handX-fromX)/34,-1,1);
            furthest=Math.Max(furthest,Math.Abs(handX-fromX));
            if(handY-fromY>57 && handY>124 && handY<226)rubZone=2;
            else if(handY<74 && (handX<65 || handX>113) && petDistance>22)rubZone=1;
            else if(Math.Abs(dx)>.5 && petDistance>14)rubZone=3;
        }
        internal Frame? StrokeFrame(long t)
        {
            if(!D8.Details || !Book.Seven.Motion)return null;
            long age=t-since;
            if(age>=4300 || t-handTime>800 || rubZone==0)return null;
            double k=1-Math.Exp(-Math.Max(0,t-leanTime)/79.0);leanTime=t;lean+=(leanTo-lean)*k;
            if(rubZone==1)return Animation.At(Move.Itch,age);
            if(rubZone==2)return Animation.At(Move.BackRub,Math.Min(age,1320));
            return new Frame(82,(int)Math.Round((lean+1)*2.5));
        }
        internal void FinishHand(long t)
        {
            if(!Stroking || !D8.Details || !Book.Seven.Motion)return;
            if(rubZone==2 && t-since<4300){Stroking=false;Begin(Move.BackRub,t);since=t-1050;Say("从头到尾都舒展开啦",t,1900,false);}
            else if(rubZone==1 && t-since<4300){Stroking=false;Begin(Move.Itch,t);Say("耳朵根也挠到了！",t,1700,false);}
            else if(t-since>=800 && t-since<4300 && (petDistance>=46 || headRun>=3) && Book.Link.Echo)
            {followup=true;tailDue=t+900;}
        }
        internal void HoldBody(Move tap,long age,long t)
        {
            if(!D8.Details || chest)return;
            if(tap==Move.Wave && age>=690){chest=true;Cuddle(t);}
            if(tap==Move.Belly && age>=460){chest=true;Play(Move.Belly,t);AnswerTap(Move.Belly,t);Series(t,Move.Kicks);}
        }
        internal bool BodyHandled{get{return chest;}}
        internal void StillBody(Move tap,long age,long t)
        {
            if(chest && tap==Move.Belly && age>1500 && Action==Move.Belly){Begin(Move.Kicks,t);if(Book.Link.Echo)Say("四只爪爪都投降啦",t,2100,false);}
            else if(chest && tap==Move.Belly && Action==Move.Idle)Begin(Move.Kicks,t);
        }
        internal void BeforeTrack(double x,double y,long t)
        {
            if(!calendar || !Book.Seven.Motion || !D8.Details || !Follow || Working || FocusEnd>0 || Busy || OnTrip || Book.MutedInvites || Asleep || Stroking)return;
            Near95(x,y,t);if(Asleep)return;
            double d=Math.Sqrt(x*x+y*y),last=Math.Sqrt(prevX*prevX+prevY*prevY);
            double speed=trackLast<0 || t-trackLast>230?0:(last-d)/Math.Max(12,t-trackLast);
            double vx=Math.Abs(x-prevX)/Math.Max(12,t-trackLast);
            trackLast=t;prevX=x;prevY=y;
            if(d>158 || d<12 || vx>.17 || Math.Abs(speed)>.23)nearSince=-1;
            else if(nearSince<0)nearSince=t;
            if(y<74 || y>114 || Math.Abs(x)>46 || vx>.25)nearPaw=-1;
            else if(nearPaw<0)nearPaw=t;
            if(t<readyAt || Action!=Move.Idle || t<until || t<EventEnd95)return;
            if(x>47 && x<116 && y>26 && y<105 && vx>1.22)
            {Begin(Move.Tail,t);readyAt=t+13700;Say("咻！尾巴收好啦",t,1660,false);}
            else if(nearPaw>=0 && t-nearPaw>=700)
            {Begin(Move.Offer,t);readyAt=t+15000;Say("手借我搭一下？",t,1900,false);}
            else if(d<99 && last>113 && speed>2.05)
            {Begin(Move.Startle,t);readyAt=t+15800;Say("呀！是你呀，吓我一跳",t,1850,false);}
            else if(nearSince>=0 && t-nearSince>=320 && y<=-36 && y>=-88 && Math.Abs(x)<41)
            {Begin(Move.Nuzzle,t);readyAt=t+13000;if(Book.Link.Echo)Say("蹭蹭你的手。",t,2000,false);}
            else if(nearSince>=0 && t-nearSince>=370 && t-nearSince<1700 && d<124 && d>37 && y<50 && Math.Abs(speed)<.22 && Math.Abs(x)<78)
            {Begin(Move.Expect,t);readyAt=t+11800;if(Book.Link.Echo)Say(S95.Traits[0]>8 || Nature=="喜欢贴贴"?"我低头啦，摸摸嘛":"是不是要摸摸我？",t,2060,false);}
        }
        bool IdleMoment(long t){LittleThings(t);return Action!=Move.Idle;}
        internal void LittleThings(long t)
        {
            if(!calendar || !D8.Voluntary || !LifeEnabled || !Book.Seven.Motion || Book.MutedInvites || Busy || Working || OnTrip || FocusEnd>0 || Action!=Move.Idle || t<until || t<afterAt)return;
            if(followup && t>=tailDue && t-tailDue<3900 && Book.Link.Echo)
            {followup=false;Begin(Move.Expect,t);Say("诶，怎么停下来了嘛？",t,2100,false);return;}
            long quiet=t-Math.Max(lastContact,lastMouse);
            if(AutoNap && Night && quiet>=35500 && quiet<39000 && Book.Life.Bedtime){Secret(7,t,false);return;}
            if(AutoNap && !Night && quiet>=154000 && quiet<161000){Secret(1,t,false);return;}
            if(t<ambientAt || quiet<18000 || Night || Nature=="安静的小书友")return;
            ambientAt=t+(Book.Life.Pace==0?315000:Book.Life.Pace==1?151000:86000);
            if(Nature=="喜欢贴贴" && whim.Next(3)==0){Begin(Move.Offer,t);Say("这只爪子给你牵",t,2000,false);return;}
            int i=new[]{3,5,0,4,6}[whim.Next(5)];
            Secret(i,t,false);
        }
        internal void EasterHook(Move m,long t)
        {
            if(!calendar || !D8.Voluntary || !Book.Seven.Motion || Working || Book.MutedInvites || FocusEnd>0 || t<afterAt || !LifeEnabled)return;
            if(m==Move.Berry && (++berryTurn%3)==0 && (queuedAt==0 || queued!=Move.Full)){Series(t,Move.Stash,Move.PeekTail,Move.Munch);}
            if(m==Move.Sniff && t>12000 && t>=heartAt){Series(t,Move.Glass);heartAt=t+67000;}
        }
        internal void FoundMove(Move m,long t)
        {
            if(m<Move.Mimic || m>Move.Night || Book.Bond.Paused)return;
            int i=m-Move.Mimic;
            afterAt=t+52000;
            if((D8.Eggs&(1<<i))==0){D8.Eggs|=1<<i;Save();}
        }
    }
}
