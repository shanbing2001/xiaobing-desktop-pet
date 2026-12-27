using System;
using System.Windows;

namespace Xiaobing
{
    internal sealed class HouseVisit
    {
        internal static readonly Move[] Actions={Move.Watch,Move.Read,Move.Cozy,Move.Quilt,Move.Teddy,Move.HideBox,
            Move.Can,Move.Belly,Move.Paw,Move.Camera,Move.Code,Move.Water,Move.Wish,Move.Aqua,Move.Bake};
        static readonly string[] Phrases={"窗外是什么声音呀？","读到哪一页啦？","爪子暖洋洋的","给我留一角小被子","小熊，借我抱一下",
            "嘘，别告诉别人！","慢慢喝，慢慢长","这块毯子好软！","咔哒，换个光线","准备好，笑一笑","哒哒哒，陪你敲代码",
            "你一杯，我一杯","看到一颗流星啦！","看，小金鱼来找我啦。","等烤箱叮一声，点心就好啦。"};
        internal readonly Companion Buddy;
        internal Diary D {get{return Buddy.Book;}}
        internal HouseState Home {get{return D.House;}}
        internal int Target=-1;
        internal Move Motion=Move.Idle;
        internal Point Here=new Point(431,411);
        Point from,dest;
        internal bool Walking,Manual,Mirror;
        internal double Time,Age;
        double since,duration,next;
        double Pause {get {return !Buddy.LifeEnabled || D.Life.Pace==1?24:D.Life.Pace==0?55:15;}}
        bool watered;
        HabitatState Garden {get{return D.Habitat;}}
        internal bool PhotoDue;
        bool photographed;
        internal string Note="点一下家具，小冰就会走过去。也可以点地板叫它过来。";
        internal Frame Pose {get;private set;}
        int lastRandom=-1;
        // Only keep room history for the current visit. Choosing a scene must never write a diary entry.
        int recent=-1,previous=-1;
        bool freePlay,leaving;
        readonly bool[] alternate=new bool[Furnishings.All];
        readonly Random random=new Random();
        internal HouseVisit(Companion buddy){Buddy=buddy;Garden.Bind(Home);next=Pause-3;Pose=new Frame(0,0);}
        internal bool Standing(int i){return !Walking && Target==i;}
        internal bool BusyWater {get{return Target==6 && Manual && !watered;}}
        static readonly string[] Scenes={"窗边看景","翻翻小书","壁炉取暖","钻进被窝","抱抱小熊","纸箱探险","","毯上打滚","","","陪你敲代码","喝口水","仰望天空","陪金鱼玩","烤小点心"};
        internal string State
        {
            get
            {
                if(leaving && !Walking)return recent==3?"伸个懒腰":recent==5?"探探脑袋":"摇摇尾巴";
                if(Target<0)return Motion==Move.Parcel?"给你的点心":"小冰在家";
                if(Walking)return "出发啦";
                return freePlay && Scenes[Target]!=""?Scenes[Target]:"小冰和"+Furnishings.Names[Target];
            }
        }
        // Use the same item order as Furnishings. The plant, lamp and camera require an explicit click.
        static readonly int[][] Routines={
            new[]{9,3,2,1,2,3,0,5,0,0,2,6,1},
            new[]{4,7,1,1,2,3,0,3,0,0,8,4,1},
            new[]{3,3,2,8,4,2,0,6,0,0,1,7,1},
            new[]{4,4,2,1,3,7,0,7,0,0,4,5,2},
            new[]{4,5,7,3,6,2,0,4,0,0,2,4,7},
            new[]{3,5,6,10,7,1,0,2,0,0,1,2,8}
        };
        // A second scene can pick up where the previous one left off, after the normal idle break.
        static bool Continues(int last,int item)
        {
            return last==1 && item==11 || last==4 && item==3 || last==0 && item==2 ||
                   last==10 && item==7 || last==5 && item==4;
        }
        internal static int Interest(int item,int period,int mood,string character,int last)
        {
            int weight=item==13?(mood==2?14:8):item==14?(period==2 || period==3?14:6):Routines[period][item];
            if(weight==0 || item==last)return 0;
            if(Continues(last,item))weight+=6;
            if(character=="好奇宝宝" && (item==0 || item==12) ||
               character=="活泼玩伴" && (item==5 || item==7) ||
               character=="安静书友" && (item==1 || item==10) ||
               character=="黏人小狐狸" && (item==2 || item==4))weight+=4;
            if(mood==0 && (item==1 || item==11) || mood==1 && (item==5 || item==7) ||
               mood==2 && (item==0 || item==12) || mood==3 && (item==4 || item==2) ||
               mood==4 && (item==3 || item==4) || mood==5 && (item==10 || item==1))weight+=6;
            if((period==5 || mood==4) && (item==5 || item==7 || item==10))return 1;
            return weight;
        }
        int Choose()
        {
            var choices=Home.Order(D.Points);
            if(!Buddy.LifeEnabled)
            {
                choices.RemoveAll(k=>k==8 || k==9 || k==6 || k==lastRandom);
                return choices.Count==0 ? -1 : choices[random.Next(choices.Count)];
            }
            int period=Buddy.LifePeriod,mood=Buddy.LifeMood;
            string character=Buddy.Personality.Character;
            choices.RemoveAll(k=>k==recent || k==6 || k==8 || k==9);
            if(choices.Count>1)choices.Remove(previous);
            int total=0,pick=-1;
            foreach(int k in choices)
            {
                int w=Interest(k,period,mood,character,recent);
                if(w<=0)continue;
                total+=w;
                if(random.Next(total)<w)pick=k;
            }
            return pick;
        }
        string SceneNote(int item)
        {
            bool second=alternate[item];
            alternate[item]=!second;
            if(Continues(recent,item))
            {
                if(item==11)return "故事读完啦，喝口水润润嗓子。";
                if(item==3)return "小熊也困啦，一起钻进被窝。";
                if(item==2)return "鼻尖贴了好久的玻璃，烤一烤。";
                if(item==7)return "敲了半天键盘，伸个大懒腰！";
                if(item==4)return "小熊，刚才你找到我了吗？";
            }
            switch((HomeItem)item)
            {
                case HomeItem.Window:
                    if(Home.Sky(Buddy.Season)==2)return second?"小雨滴在玻璃上赛跑呢。":"听，雨点在敲窗。";
                    if(Home.Sky(Buddy.Season)==4)return "窗外的云团正在排队呢。";
                    if(Home.Sky(Buddy.Season)==3)return second?"树枝上多了一层糖霜。":"这片雪花，像我的小爪印。";
                    if(Home.Night(Buddy.Night))return second?"玻璃上还有一只小狐狸。":"今晚的星星离我好近。";
                    return second?"那朵云好像一条大尾巴。":"让阳光把耳朵也晒暖。";
                case HomeItem.Shelf:return second?"这一页有我喜欢的插画。":"翻到上次夹着书签的地方啦。";
                case HomeItem.Fire:return second?"爪垫也烤得暖呼呼的。":"听，木柴噼啪响了一声。";
                case HomeItem.Bed:return Buddy.LifePeriod==2?"午睡一小会儿……":second?"梦里见，小熊。":"尾巴也要盖好被子。";
                case HomeItem.Bear:return second?"我有个秘密，悄悄讲给小熊听。":"抱紧一点，心里就暖了。";
                case HomeItem.Box:return second?"耳朵露出来了吗？":"这座纸箱城堡归我啦！";
                case HomeItem.Rug:return second?"滚一圈，尾巴沾了好多小星星。":"这颗星星刚好给我当枕头。";
                case HomeItem.Desk:return second?"轻轻敲，别吵到你。":"我负责看好回车键。";
                case HomeItem.Tea:return second?"杯沿沾了一滴水，舔掉。":"咕嘟，咕嘟。";
                case HomeItem.Scope:return Home.Night(Buddy.Night)?(second?"找到最亮的那一颗了！":"把愿望藏在星光里。"):"看看远处的树梢上有什么。";
                case HomeItem.Tank:return second?"这条金鱼吐了三个小泡泡。":"我趴在这儿，小鱼也跟着游过来了。";
                case HomeItem.Oven:return second?"烤箱还热着呢。":"我在练习烤小饼干。你来点点甜品台吧。";
                default:return Note;
            }
        }
        internal Point Spot(int i,HouseState h)
        {
            var box=h.Bounds(i);double x=box.X+box.Width*.5,y=box.Bottom;
            switch(i)
            {
                case 0:y=338;break;
                case 1:x+=x<432?65:-65;y+=54;break;
                case 2:x+=x<432?98:-98;y+=66;break;
                case 3:
                    Point p=h.Spin(i).Transform(new Point(x-11*box.Width/208,y-31*box.Height/117));x=p.X;y=p.Y;break;
                case 4:break;
                case 5:y+=2;break;
                case 6:x+=x<702 ? 84:-84;y-=29;break;
                case 7:y-=25;break;
                case 8:x+=x<432?70:-70;y+=44;break;
                case 9:y=348;break;
                case 10:y+=64;x+=x>432?-58:58;break;
                case 13:case 14:x+=x>432?-box.Width*.57:box.Width*.57;y+=60;break;
                case 11:case 12:x+=x>432?-83:83;y+=18;break;
            }
            return new Point(Desktop.Clamp(x,78,786),Desktop.Clamp(y,310,470));
        }
        internal void Idle()
        {
            freePlay=leaving=false;
            Target=-1;Manual=Walking=Mirror=photographed=PhotoDue=false;Motion=Move.Idle;
            since=Time;Age=0;next=Time+Pause;Pose=Animation.At(Move.Idle,0);
        }
        internal void Stroll(Point to)
        {
            Idle();Note="好呀，我去那边看看。";
            Route(new Point(Desktop.Clamp(to.X,78,786),Desktop.Clamp(to.Y,328,467)));
        }
        internal void Pet()
        {
            Idle();Motion=Move.Wag;Note="摸摸我的耳朵吧。";Pose=Animation.At(Motion,0);
        }
        internal bool Go(int i,bool manual)
        {
            if(!Home.Visible(i,D.Points))return false;
            Idle();Target=i;Manual=manual;watered=false;
            freePlay=!manual && Buddy.LifeEnabled;
            Note="小冰正往"+Furnishings.Names[i]+"走去…";
            Route(Spot(i,Home));return true;
        }
        void Route(Point p)
        {
            from=Here;dest=p;
            duration=Math.Max(.15,(dest-from).Length/242);
            if((dest-from).Length<7){Here=dest;Arrive();return;}
            Walking=true;
        }
        void Arrive()
        {
            Walking=false;since=Time;Age=0;Here=dest;
            if(leaving)
            {
                Motion=recent==3?Move.Stretch:recent==5?Move.Peek:Move.Wag;
                Pose=Animation.At(Motion,0);return;
            }
            if(Target<0){Pet();return;}
            int i=Target;
            Motion=Actions[i];Note=Phrases[i];
            if(i==0)
            {
                string[] skyLines={"","阳光把我的毛晒得暖乎乎的","听，雨点在敲窗。","你猜有几片雪落在树上？","一朵云，两朵云，三朵云……"};
                int sky=Home.Sky(Buddy.Season);Note=sky==1&&Home.Night(Buddy.Night)?"星星把小屋照亮了。":skyLines[sky];
            }
            if(i==6)
            {
                Mirror=Here.X<Home.X[6];
                if(!Manual || !Garden.CanWater(D))
                {
                    Motion=Home.PlantStage==4?Move.Wag:Move.Sniff;watered=true;Mirror=false;
                    Note=Home.PlantStage==4?Garden.Growth(Home)+"啦，留它多陪我们几天吧！":Manual?"今天喝够啦，明天再浇吧。":"今天又长大一点了吗？";
                }
            }
            if(i==2)Mirror=Here.X<Home.X[2];
            if(freePlay)Note=SceneNote(i);
            previous=recent;recent=i;
            if(i==8 && Manual)
            {
                Home.Light=Home.Night(Buddy.Night)?1:2;
                Note=Home.Light==2?"开盏小灯，今晚一起看星星。":"拉开窗帘，天亮啦。";
            }
            if(Manual && i!=6)
            {
                D.Page.VisitsAtHome++;
                D.Page.Portrait(Animation.At(Motion,Animation.Get(Motion).Duration*2/3),D.Wear,false,false,false,Buddy);
                Buddy.NoteFurniture(i);
                Buddy.Save();
            }
            Pose=Animation.At(Motion,0);
        }
        void Water()
        {
            watered=true;
            int old=D.Unlocked;
            int gain=Garden.Water(D);
            if(gain<0){Note="今天已经照顾过它啦。";return;}
            D.Page.VisitsAtHome++;
            D.Page.Portrait(new Frame(46,3),D.Wear,false,false,false,Buddy);
            if(Home.PlantStage==4){D.World.PackFlower(Garden.Plant);Buddy.BondEvent("bloom");}
            Buddy.NoteFurniture(6);
            Buddy.Save();
            Note=Garden.Growth(Home)+"！  亲密度 +"+gain;
            if(Home.PlantStage==4)Note+="   ·   回桌面时送你一朵花。";
            if(D.Unlocked>old)Note+="   ·   解锁"+Diary.UnlockNames[old];
            for(int i=0;i<Furnishings.N;i++)if(D.Points-gain<Furnishings.Need[i] && D.Points>=Furnishings.Need[i])
                Note+="   ·   家具解锁「"+Furnishings.Names[i]+"」";
        }
        internal void Advance(double delta)
        {
            if(delta<=0)return;
            bool hold=Home.Quiet || Buddy.FocusEnd!=0 || Buddy.Working || (D.Care!=null && D.Care.Locked);
            if((freePlay || leaving) && (hold || !Buddy.LifeEnabled || (Target>=0 && !Home.Visible(Target,D.Points))))
            {
                Idle();Note="我在这里歇一会儿。";
            }
            Time+=delta;Age=Time-since;
            if(Walking)
            {
                double f=Math.Min(1,Age/duration);
                double v=f<.10 ? f*f/.18 : f>.90 ? 1-(1-f)*(1-f)/.18 : (f-.05)/.9;
                Here=from+(dest-from)*v;
                Pose=Animation.At(dest.X>=from.X?Move.Right:Move.Left,(long)(Age*975));
                if(f>=1)Arrive();return;
            }
            if(BusyWater && Age>=2.18)Water();
            if(Standing(9) && Manual && !photographed && Age>=.95){PhotoDue=true;photographed=true;}
            if(Motion!=Move.Idle)
            {
                long ms=(long)(Age*1000);
                if(ms>=Animation.Get(Motion).Duration)
                {
                    if(Motion==Move.Quilt && Age<14) {Pose=new Frame(43,4+(int)(Age%2));return;}
                    if(Motion==Move.Cozy && Age<10){Pose=new Frame(48,5);return;}
                    if(Motion==Move.Teddy && Age<7){Pose=new Frame(44,5);return;}
                    if(Motion==Move.Bake && Manual)
                    {
                        if(Garden.Offer(D))
                        {
                            Idle();Motion=Move.Parcel;Pose=Animation.At(Motion,0);
                            D.World.PackTreat(Garden.LastRecipe);
                            Note="刚出炉的"+HabitatState.Recipes[Garden.LastRecipe]+"，我会带到桌面给你！累计收到 "+Garden.Treats+" 份。";
                            Buddy.BondEvent("cake");Buddy.Save();return;
                        }
                        Note="今天的点心已经送过啦，明天换个新口味。";
                    }
                    bool leave=Target==3 || Target==5 || Target==4;
                    bool stepOut=leave && freePlay;
                    if(stepOut)Note=Target==3?"睡醒了，伸伸爪子。":Target==5?"探出头来，没藏住呀。":"小熊，待会儿见。";
                    Idle();
                    leaving=stepOut;
                    if(leave) Route(new Point(Desktop.Clamp(Here.X+(Here.X<432?145:-145),78,786),Math.Min(465,Here.Y+24)));
                }
                else Pose=Animation.At(Motion,ms);
                return;
            }
            Pose=Animation.At(Move.Idle,(long)(Age*1000));
            if(Time<next || hold)return;
            lastRandom=Choose();
            if(lastRandom>=0)Go(lastRandom,false);
            else next=Time+Pause;
        }
    }
}
