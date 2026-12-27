using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Globalization;
using System.Collections.Generic;

namespace Xiaobing
{
    // A portable, local save. Calendar days (not launches or a daily streak) unlock gifts.
    public sealed partial class Diary
    {
        public int Version = 6;
        // A missing property in all 6.0 and earlier saves enables auto hide.
        public bool KeepDuringFullscreen {get;set;}
        public HouseState House {get;set;}
        public Diary(){House=new HouseState();Care=new CareOptions();Life=new LifeState();}
        public int Birthday, Eggs, WorkMode;
        public bool PJs, Aurora, Starlight, Computer, MutedInvites, Reminder;
        public string LastCake="", LastFire="", LastStory="";
        public long AlarmUtc;
        public int SeasonChoice;
        public bool MoonBed;
        internal static readonly int[] Gates={5,15,30,42,54,66,100,150,200,300,500,1000};
        internal static readonly string[] UnlockNames={"害羞偷看","抱心心","樱花发饰","探险背包","月牙睡篮","抱星许愿","主动拥抱","迷你电脑","云朵睡衣","极光小屋","星光形态","永恒纪念册"};
        internal static readonly string[] Ranks={"心有灵犀","默契搭档","温暖依靠","灵魂伙伴","永远的好朋友","此生相伴"};
        internal int Unlocked { get { int i=0; while(i<Gates.Length && Points>=Gates[i]) i++; return i; } }
        public bool Nest=true, Dodge=true, Come=true;
        public int Wear;
        public List<DayPage> Pages=new List<DayPage>();
        internal DayPage Page { get { return Pages[Pages.Count-1]; } }
        internal bool Migrated;
        public string Met, Through, LastMorning = "", LastNight = "";
        public int Points, PresentedDay, Celebrated, SizeIndex = 2;
        public bool Follow = true, AutoNap = true, Talk = true, Explore = true;
        public bool HasPosition;
        public double AnchorX, AnchorY;

        internal static readonly int[] DaysForGift = {1,3,7,30,100,365};
        internal static readonly string[] Names = { "初遇雪花","草莓糖","极光瓶","月光铃","星河徽章","冰雪小皇冠" };
        internal static readonly string[] Notes = {
            "把我们见面的第一片雪，留在这里。",
            "今天的这颗草莓糖，换我请你吃。",
            "把一周的好天气，装进一小瓶极光。",
            "叮铃，陪你走过三十个日夜啦。",
            "一百天的光，刚好点亮一颗星。",
            "绕太阳一圈啦，这顶小皇冠送给你。"
        };
        internal static string Stamp(DateTime day) { return day.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture); }
        static DateTime Parse(string stamp)
        {
            return DateTime.ParseExact(stamp,"yyyy-MM-dd",CultureInfo.InvariantCulture);
        }
        internal int Days { get { return (Parse(Through)-Parse(Met)).Days+1; } }
        internal int Level { get { return Points >= 15 ? 2 : Points >= 5 ? 1 : 0; } }
        internal string Title { get { return Unlocked>6 ? Ranks[Unlocked-7] : Points>=66 ? "四季挚友" : Level==2 ? "小知己" : Level==1 ? "好朋友" : "初相识"; } }
        internal int Latest
        {
            get { int n=Days; for(int i=DaysForGift.Length-1;i>0;i--) if(n>=DaysForGift[i]) return i; return 0; }
        }
        internal bool Visit(DateTime day)
        {
            string stamp=Stamp(day);
            if (Met==null) Met=stamp;
            bool updated=string.CompareOrdinal(Through,stamp)<0;
            if(updated) Through=stamp;
            if(Pages.Count==0 || string.CompareOrdinal(Page.Date,Through)<0)
            {
                Pages.Add(new DayPage { Date=Through, Day=Days, Wear=Wear });
                return true;
            }
            return updated;
        }
        internal void Upgrade()
        {
            if(Version==2)
            {
                Version=3; Wear=0; Nest=Dodge=Come=true; Pages=new List<DayPage>();
            }
            if(Version==3) { Version=4; SeasonChoice=0; MoonBed=false; }
            if(Version==4) { Version=5; Migrated=true; LastCake=LastFire=LastStory=""; }
            if(Version==5) { Version=6; Migrated=true; House=new HouseState(); }
            EnsureCare();EnsureLife();Seven.Check();
            BloomProgress.Normalize(this);
        }
        internal void Check()
        {
            // Parse the two calendar bounds once, even for multi-year diaries.
            DateTime first=Parse(Met);
            int days=(Parse(Through)-first).Days+1;
            if(Version!=6 || House==null || !House.Valid() || WorkMode<0 || WorkMode>2 || AlarmUtc<0 || AlarmUtc>DateTime.MaxValue.Ticks ||
               (Birthday!=0 && !ValidBirthday(Birthday)) || days<1 || SizeIndex<0 || SizeIndex>3 || Points<0 || PresentedDay<0 ||
               Pages==null || Wear<0 || Wear>255 || SeasonChoice<0 || SeasonChoice>4 ||
               Celebrated<0 || Celebrated>Level || PresentedDay>days ||
               !(Math.Abs(AnchorX)<1000000) || !(Math.Abs(AnchorY)<1000000))
                throw new InvalidDataException("无法识别的陪伴记录");
            int previous=0;
            foreach(var p in Pages)
            {
                if(p==null || p.Day<=previous || p.Day>days || p.Date!=Stamp(first.AddDays(p.Day-1)) ||
                   p.Row<0 || p.Row>=Sprites.Counts.Length
                    || p.Column<0 || p.Column>=Sprites.Counts[p.Row])
                    throw new InvalidDataException("日记页数据不完整");
                previous=p.Day;
            }
            // Legacy migrations (notably v2) receive their first page in Visit.
            if(Pages.Count==0 ? !Migrated : Page.Date!=Through)
                throw new InvalidDataException("陪伴记录与最新日记日期不一致");
        }
    }

    internal sealed partial class Storage
    {
        readonly string path;
        Diary activeDiary;
        bool restored;
        readonly DataContractJsonSerializer codec = new DataContractJsonSerializer(typeof(Diary));
        internal bool ReadOnly, UsingBackup;
        internal bool Error { get; private set; }
        internal Storage(string directory) { path=Path.Combine(directory,"陪伴.json"); }

        internal Diary Open(DateTime day)
        {
            ReadOnly=UsingBackup=Error=false;
            lastWritten=waitingForCommit=null;
            var value=Recover()??new Diary();
            activeDiary=value;
            if(value.Visit(day) || UsingBackup || value.Migrated) Save(value);
            else DailyBackup(value);
            return value;
        }
        internal void Save(Diary value)
        {
            // One Storage instance can briefly serve two desktop hosts while
            // the app swaps windows. Reject callbacks from the outgoing host.
            if(ReadOnly || (restored && !object.ReferenceEquals(activeDiary,value)))return;
            try
            {
                value.Check();
                SaveVerified(value);
                UsingBackup=false; Error=false;
                DailyBackup(value);
            }
            catch(Exception) { Error=true; }
        }
    }
}
