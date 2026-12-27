using System;
using System.Collections.Generic;

namespace Xiaobing
{
    // One aggregate page per day that the program is open. The keepsake portrait
    // stores a pose, renderer and costume choices. No display pixels are read.
    public sealed class DayPage
    {
        public string Date;
        public int Day, Head, Ears, Cheeks, Belly, Tail, Wave, Picks, Naps, Trips, Cuddles, Focus, Outfits;
        public long FocusMinutes;
        internal long FocusTotal {get{return FocusClock106.Total(Focus,FocusMinutes);}}
        public int Berry, Milk, Fish, Cream;
        public int Row, Column, Wear;
        public int PortraitTheme,PortraitStyle,PortraitSeason;
        public bool PortraitRig; // Retain the historical field for save compatibility.
        public bool Photo, InBed;
        public int ThrowsWon, HidesWon, FluttersWon, SnowsWon;
        public int PairsWon, LightsWon, JumpsWon, FishWon;
        public bool MoonBed;
        public int Talks, Codes, Reads, Cheers, Drinks, Late, Timers, Embraces, Hearts;
        public bool NightSeen;
        public int VisitsAtHome, Sprinkles, HousePhotos, Renovations, Flowers;
        // Generated pet phrases only. Keep a short list, never chat text.
        public string LifeNotes;
        public int GardenBlooms {get;set;}
        public int[] BloomPlays;
        public int BloomWishes;
        internal string Moments() { return LifeNotes ?? ""; }
        internal void AddMoment(string clock,string phrase)
        {
            int minute;
            if(string.IsNullOrWhiteSpace(phrase) || !CareOptions.ParseClock(clock,out minute)) return;
            phrase=phrase.Replace('\r',' ').Replace('\n',' ').Trim();
            var notes=new List<string>(Moments().Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries));
            for(int i=notes.Count-1;i>=0;i--)
            {
                string line=notes[i];
                if(line.Length<7 || line.Substring(7)!=phrase) continue;
                int previous;
                if(CareOptions.ParseClock(line.Substring(0,5),out previous) && Math.Abs(minute-previous)<15) return;
            }
            notes.Add(CareOptions.Clock(minute)+"  "+phrase);
            if(notes.Count>6) notes.RemoveRange(0,notes.Count-6);
            LifeNotes=string.Join("\n",notes);
        }
        public string HomeStory()
        {
            var lines=new List<string>();
            if(VisitsAtHome>0) lines.Add("你陪我在小屋玩了 "+VisitsAtHome+" 次。");
            if(Sprinkles>0) lines.Add("今天一起给向日葵浇了水。");
            if(Flowers>0) lines.Add("窗边的向日葵开花啦！");
            if(Renovations>0) lines.Add("你给家里换了新布置。");
            if(HousePhotos>0) lines.Add("家园相册里多了 "+HousePhotos+" 张照片。");
            return string.Join("",lines);
        }
        internal int Wins { get { return ThrowsWon+HidesWon+FluttersWon+SnowsWon+PairsWon+LightsWon+JumpsWon+FishWon; } }
        internal void Finish(GameKind game)
        {
            switch(game)
            {
                case GameKind.Ball: ThrowsWon++; break;
                case GameKind.Hide: HidesWon++; break;
                case GameKind.Fly: FluttersWon++; break;
                case GameKind.Snow: SnowsWon++; break;
                case GameKind.Pairs: PairsWon++; break;
                case GameKind.Lights: LightsWon++; break;
                case GameKind.Jump: JumpsWon++; break;
                case GameKind.Fishing: FishWon++; break;
            }
        }
        internal int Meals { get { return Berry+Milk+Fish+Cream; } }
        internal int Touches { get { return Head+Ears+Cheeks+Belly+Tail; } }
        internal void Portrait(Frame f,int outfit,bool bed,bool pin,bool moon=false,Companion model=null)
        {
            if(Photo && !pin) return;
            Row=f.Row; Column=f.Column; Wear=outfit; InBed=bed; MoonBed=bed && moon;
            PortraitTheme=model==null?0:model.D8.Theme;
            PortraitStyle=model==null?0:model.D8.Style;
            PortraitSeason=model==null?0:model.Worn+1;
            PortraitRig=false;
            if(pin) Photo=true;
        }
        internal bool Record(Move action,int outfit,bool bed,bool moon=false,Companion model=null)
        {
            switch(action)
            {
                case Move.Chin:case Move.Rub: Head++; break;
                case Move.EarLeft: case Move.EarRight: Ears++; break;
                case Move.Squeeze:case Move.Cheek: Cheeks++; break;
                case Move.Tail: Tail++; break;
                case Move.Belly: Belly++; break;
                case Move.Carry: Picks++; break;
                case Move.Berry: Berry++; break;
                case Move.Milk: Milk++; break;
                case Move.Fish: Fish++; break;
                case Move.Cream: Cream++; break;
                case Move.Sleep: case Move.HugTail: Naps++; break;
                case Move.Hold:Wave++;break;
                case Move.Cuddle:case Move.Nuzzle: Cuddles++; break;
                default: return false;
            }
            bool food=action==Move.Berry||action==Move.Milk||action==Move.Fish||action==Move.Cream;
            Portrait(Animation.At(action,bed ? 2700 : food ? 365 : 650),outfit,bed,false,moon,model);
            return true;
        }
        static void Count(List<string> a,int n,string food,string measure)
        {
            if(n>0) a.Add(n+measure+food);
        }
        internal string Text()
        {
            var diary=new List<string>();
            diary.Add(Day==1 ? "第一天，给我们的日记按个小爪印。" :
                "今天是我陪你的第 "+Day+" 天。");
            if(!string.IsNullOrEmpty(LifeNotes)) diary.Add(Moments());
            if(HomeStory().Length>0)diary.Add(HomeStory());
            var growth=BloomProgress.Story(this);
            if(growth.Length!=0)diary.Add(growth);
            if(Wins>0)
            {
                var fun=new List<string>();
                Count(fun,ThrowsWon,"抛球接力","局"); Count(fun,HidesWon,"捉迷藏","局");
                Count(fun,FluttersWon,"追蝴蝶","局"); Count(fun,SnowsWon,"接雪花","局");
                Count(fun,PairsWon,GardenRun.Titles[4],"局"); Count(fun,LightsWon,GardenRun.Titles[5],"局");
                Count(fun,JumpsWon,GardenRun.Titles[6],"局"); Count(fun,FishWon,GardenRun.Titles[7],"局");
                diary.Add("我们在庭院玩了"+string.Join("、",fun)+"。下次还要一起玩呀。");
            }
            if(Head>0) diary.Add("你摸了我 "+Head+" 次脑袋。我的小卷毛还翘着吗？");
            if(Ears>0) diary.Add("耳朵被碰了 "+Ears+" 次，痒痒的！");
            if(Cheeks>0) diary.Add("你碰了碰我的脸，我都害羞了。");
            if(Belly>0) diary.Add("我翻过来给你摸了 "+Belly+" 次肚皮。");
            if(Tail>0) diary.Add("你逗了 "+Tail+" 次尾巴，我回头抓自己的尾尖。");
            if(Meals>0)
            {
                var food=new List<string>();
                Count(food,Berry,"草莓","颗"); Count(food,Milk,"牛奶","杯");
                Count(food,Fish,"小鱼饼","块"); Count(food,Cream,"冰淇淋","支");
                diary.Add("今天你给我准备了"+string.Join("、",food)+"。"+(Milk>0 ? "奶胡子擦干净了吗？" : Cream>0 ? "冰得我耳朵一抖！" : "谢谢你的点心。"));
            }
            if(Picks>0) diary.Add("你拎起我时，我的四只小爪子都悬空啦。");
            if(Wave>0) diary.Add("我们击了 "+Wave+" 次掌。");
            if(Trips>0) diary.Add("我在桌面上出门玩了 "+Trips+" 趟。");
            if(Cuddles>0) diary.Add("我还凑过去蹭了蹭你的鼠标。");
            if(Naps>0) diary.Add("今天我打了 "+Naps+" 次盹。");
            if(Outfits>0) diary.Add("在小衣橱里试了 "+Outfits+" 次搭配。");
            if(Focus>0) diary.Add("我们一起完成了 "+Focus+" 轮专注，一共 "+FocusTotal+" 分钟。");
            if(Photo) diary.Add("你还特意为我留了一张照片。");
            if(Codes+Reads>0)
            {
                var desk=new List<string>();
                Count(desk,Codes,"编程陪伴","次");Count(desk,Reads,"论文陪伴","次");
                diary.Add("今天我们有了"+string.Join("、",desk)+"。我也有认真做笔记哦。");
            }
            if(Timers>0) diary.Add("我帮你守了 "+Timers+" 次实验计时。");
            if(Cheers>0) diary.Add("今天为你撒了 "+Cheers+" 次彩带，想把这一刻装进小口袋。");
            if(Talks>0) diary.Add("今天聊了 "+Talks+" 句。悄悄话留在我们之间。");
            if(Hearts>0) diary.Add("你画给我的爱心，我也回了一颗。");
            if(Embraces>0) diary.Add("今天有 "+Embraces+" 个暖乎乎的拥抱。");
            if(Drinks>0) diary.Add("一起捧起杯子，歇了一小会儿。");
            if(Late>0) diary.Add("夜深了，我抱着枕头陪了你一会儿。");
            if(diary.Count==1) diary.Add("我在这里等你。今天的故事，我们慢慢写。");
            return string.Join("\n\n",diary);
        }
    }
}
