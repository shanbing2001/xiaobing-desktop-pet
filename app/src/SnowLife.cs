using System;
using System.Globalization;
namespace Xiaobing
{
    public sealed class SnowState
    {
        public bool Light,SkipWelcome,QuietMind;
        public int Discoveries,Nights,Weather,Stage,BestCards;
        public int NativeEggs;
        public string Graduation="",LabFile="",WeatherFile="",FirstHead="",SharedNight="",GraduatePhoto="",CakeDate="",NewBest="",Letter="",Album="",NightNote="";
        public string[] Marks=new string[8];
        public bool Imported;
        internal void Normalize()
        {
            Discoveries&=32767;NativeEggs&=4095;
            if(Stage<0 || Stage>7)Stage=0;
            if(Weather<0 || Weather>5)Weather=0;
            if(Marks==null || Marks.Length!=8)Marks=new string[8];
            if(!Valid(Graduation))Graduation="";
            if(LabFile==null || LabFile.Length>512)LabFile="";
            if(WeatherFile==null || WeatherFile.Length>512)WeatherFile="";
        }
        internal static bool Valid(string date){
            DateTime day;return DateTime.TryParseExact(date,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out day);
        }
        internal SnowState Forget(){
            return new SnowState{Light=Light,SkipWelcome=SkipWelcome,QuietMind=QuietMind,Weather=Weather,
                Graduation=Graduation,LabFile=LabFile,WeatherFile=WeatherFile,Imported=true};
        }
    }
    public sealed partial class Diary
    {
        SnowState snow;
        public SnowState Snow {get{return snow??(snow=new SnowState());}set{snow=value??new SnowState();snow.Normalize();}}
    }
    internal sealed partial class Companion
    {
        internal static readonly int[] Levels100={0,50,100,200,500,1000,2000,5200};
        internal static readonly string[] Stages100={"初次见面","熟悉伙伴","亲密朋友","心灵搭档","最信赖的人","灵魂伙伴","不可替代","永恒陪伴"};
        internal static readonly string[] Habits100={"抬头看你","主动挥爪","凑近蹭蹭","叼玩具来","依偎入睡","双爪拥抱","翻看回忆","共赏极光"};
        internal static readonly string[] Labels100={"精力","饱腹","好奇","安心","愉悦","陪伴","无聊","困意","注意力"};
        internal static readonly string[] Eggs100={"雪狐饼","气鼓鼓","爪心比心","小猎手","云朵毛球","最后一颗","兔兔开饭","喷嚏雪人","神秘细胞图谱","梦里牵手","抱枕劝睡","第七天的信","成长纪念册","生日小推车","硕士毕业照"};
        internal static readonly string[] Hints100={"连续轻摸头顶 20 次","左右交替揉脸 4 次","在头顶用鼠标画心","快速来回晃动羽毛棒","用梳子来回梳理一阵","连喂 3 份最爱的点心","穿兔兔睡衣吃点心","让大魔法师打喷嚏","穿研究服在实验室观察","睡着后把指针停在身边","深夜连续工作 25 分钟","相伴满 7 天","相伴满 30 天","在生日当天见面","设置毕业日期后等到当天"};
        static readonly string[] Lines100={"摊开啦，今天是软乎乎的雪狐饼。","两边都要捏嘛？","这个小心心，送给你。","嘘……看准了，扑！","蓬松到要飘起来了！","最后一颗，藏起来留给你。","咦，我是小兔子呀！","阿嚏！怎么变成雪人啦？","这颗小星星，会不会是一类新细胞？","梦里也要牵着你。","枕头给你，今天辛苦了。","有一封信，藏在我们的回忆里。","一起翻翻第一个月的照片吧。","生日快乐！我来替你推蛋糕。","毕业快乐！把这一刻留下来吧。"};
        internal SnowState S100{get{return Book.Snow;}}
        internal int Level100 {get{int i=0;while(i<7 && Book.Points>=Levels100[i+1])i++;return i;}}
        int event100=-1,rubs100,sides100,oldSide100,treats100;
        long press100=-9000,feed100=-20000,until100,work100=-1,next100=54000,check100,celebrate100;
        internal long Since100;
        internal int Visible100(long t){return t<until100?event100+1:0;}
        internal void Egg100(int id){
            if(id<0 || id>=15 || Book.Bond.Paused || (S100.Discoveries&(1<<id))!=0)return;
            S100.Discoveries|=1<<id;
            Moment("雪灵彩蛋 · "+Eggs100[id]);Save();
        }
        internal void SnowMagic(int id,long t,bool replay=false){
            if(id<0 || id>=15)return;
            event100=id;Since100=t;until100=t+(id>=10?5300:id==7?3900:2950);EventEnd95=t;
            if(!replay && !Book.Bond.Paused){
                if(id==11)S100.Letter=today;
                if(id==12)S100.Album=today;
                if(id==13)S100.CakeDate=today;
                if(id==14)S100.GraduatePhoto=today;
                Egg100(id);
            }
            if(id!=9 || !Asleep){
                Begin(new[]{Move.Idle,Move.Squeeze,Move.Love,Move.Expect,Move.Wiggle,Move.Stash,Move.Munch,Move.Sneeze,Move.Read,Move.Sleep,Move.Teddy,Move.Letter,Move.Album,Move.Cake,Move.Camera}[id],t);
                if(id==3)Series(t,Move.Pounce,Move.Wag);
                if(id==7)Series(t,Move.Cover,Move.Wiggle);
            }
            if(Book.Link.Echo && id!=9)Say(Lines100[id],t,(int)(until100-t),false);
        }
        internal void Tap100(Move m,double side,long t){
            if(!D8.Details || !Book.Seven.Motion)return;
            int direction=side<0?-1:1;
            bool recent=t-press100<4100;
            rubs100=m!=Move.Rub?0:recent?rubs100+1:1;
            sides100=m!=Move.Squeeze?0:recent && oldSide100!=direction?sides100+1:1;
            oldSide100=direction;press100=t;
            if(m==Move.Rub && String.IsNullOrEmpty(S100.FirstHead) && !Book.Bond.Paused){S100.FirstHead=today;Save();}
            if(rubs100>=20){rubs100=0;SnowMagic(0,t);}
            if(sides100>=4){sides100=0;SnowMagic(1,t);}
        }
        internal void Feed100(int kind,long t){
            if(!D8.Details || !Book.Seven.Motion)return;
            int favorite=Soul95.Best(S95.Food);
            if(favorite<0)favorite=0;
            treats100=kind!=favorite?0:t-feed100<16000?treats100+1:1;feed100=t;
            if(treats100>=3){treats100=0;SnowMagic(5,t);}
            else if(D8.Theme==20)SnowMagic(6,t);
        }
        internal int[] Needs100(long t){
            var b=Book.Bond;
            int still=(int)Math.Max(0,Math.Min(100,(t-lastContact)/5400));
            int close=(int)Math.Max(0,Math.Min(100,100-(t-lastMouse)/115));
            int safe=BondState.Clip(43+b.Attachment/3+b.Joy/4-(int)(Guard95(t)*35));
            int sleep=BondState.Clip(87-b.Energy+(Night?34:0)+still/5);
            int bored=BondState.Clip(still+b.Curiosity/4-b.Joy/7);
            int focus=BondState.Clip((Working || FocusEnd>0?77:15)+close/2+b.Curiosity/3-sleep/5);
            return new[]{b.Energy,b.Fullness,b.Curiosity,safe,b.Joy,b.Attachment,bored,sleep,focus};
        }
        internal string Recall100(){
            if(Book.Bond.Paused)return "等你回来，我一直在这里。";
            int fav=Soul95.Best(S95.Clothes);
            if(fav>0 && S95.Clothes[fav]>1)return "还记得那套"+Wardrobe8[fav]+"吗？";
            if(D8.FocusCount>0)return "我陪你专心过 "+D8.FocusCount+" 次啦。";
            if(S100.Nights>0)return "一起看过 "+S100.Nights+" 个夜晚啦。";
            return "我们已经相伴 "+Book.Days+" 天啦。";
        }
        internal void Think100(long t){
            if(t<check100)return;check100=t+950;
            var s=S100;
            bool recording=!Book.Bond.Paused;
            bool night=hour>=23 || hour<5;
            if(!night || !(Working || FocusEnd>0 || t-lastMouse<60000))work100=-1;
            else if(work100<0)work100=t;
            if(recording && calendar){
                bool save=false;
                if(!s.Imported){
                    s.Imported=true;
                    foreach(var day in Book.Pages)if(day.Head>0 && (String.IsNullOrEmpty(s.FirstHead) || String.CompareOrdinal(s.FirstHead,day.Date)>0))s.FirstHead=day.Date;
                    save=true;
                }
                if(String.IsNullOrEmpty(s.Marks[0])){s.Marks[0]=String.IsNullOrEmpty(Book.Bond.First[0])?Book.Met:Book.Bond.First[0];save=true;}
                if(s.Stage<Level100 || String.IsNullOrEmpty(s.Marks[Level100])){
                    s.Stage=Level100;s.Marks[s.Stage]=today;save=true;
                }
                if(night && nightKey!=s.SharedNight && t>=60000){s.Nights++;s.SharedNight=nightKey;save=true;}
                if(save)Save();
            }
            if(!calendar || Busy || OnTrip || !LifeEnabled || Book.MutedInvites || !D8.Voluntary || !Book.Seven.Motion ||
                Stroking || Asleep || t<until || t<EventEnd95 || t<until100 || t<8000)return;
            if(recording && work100>=0 && t-work100>=1500000 && s.NightNote!=nightKey){
                s.NightNote=nightKey;SnowMagic(10,t);Save();return;
            }
            if(Working || FocusEnd>0 || Action!=Move.Idle || queuedAt!=0)return;
            if(recording && t>=celebrate100){
                int which=s.Graduation==today && s.GraduatePhoto!=today?14:
                    Book.Birthday==localNow.Month*100+localNow.Day && s.CakeDate!=today?13:
                    Book.Days>=7 && (s.Discoveries&2048)==0?11:Book.Days>=30 && (s.Discoveries&4096)==0?12:-1;
                if(which>=0){celebrate100=t+26000;if(which==13 && Book.LastCake!=today){CalendarSurprise(t);}else SnowMagic(which,t);Save();return;}
            }
            if(s.QuietMind || !recording || t<next100 || t-lastContact<11000 || !Book.Come)return;
            var a=Needs100(t);next100=t+whim.Next(95000,164000);
            if(a[3]<58){Begin(Move.Peek,t);Series(t,Move.Groom,AutoNap?Move.HugTail:Move.Cozy);return;}
            if(a[7]>64 || a[0]<45){
                Begin(Move.Yawn,t);Series(t,Move.Stretch,AutoNap?Move.Sleep:Move.Cozy);return;
            }
            if(a[1]<47){Begin(Move.Sniff,t);Series(t,Move.Ask,Move.Munch,Move.Groom);return;}
            if(a[6]>47 && a[2]>38 && a[8]<65){
                Begin(Move.Watch,t);Series(t,Move.Think,Move.Sneak,Move.Pounce,Move.Fetch,Move.BrushFur,AutoNap?Move.Sleep:Move.Cozy);return;
            }
            int level=Level100;
            if(a[4]<45)level=Math.Min(level,5);
            if(a[5]<35 && a[8]>48)level=Math.Min(level,2);
            Begin(new[]{Move.Watch,Move.Wave,Move.Nuzzle,Move.Teddy,AutoNap?Move.HugTail:Move.Cozy,Move.Embrace,Move.Album,Move.Wish}[level],t);
            if(level==7)Series(t,Move.StarForm,Move.Fireworks);
            if(Book.Link.Echo && (level>=6 || whim.Next(4)==0))Say(Recall100(),t,3200,false);
        }
        internal double Ruffle100(long t){return Stroking && t-strokeSample<350?Math.Min(1,strokePace/510):0;}
    }
}
