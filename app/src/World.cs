using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Xiaobing
{
    // All extension state is optional. No new entries or indices in the three
    // saved furniture layouts. Keep only one pending delivery of each kind.
    public sealed class WorldState
    {
        public bool ShowNest;
        public int Visitors,Parcels,Recipe,Flower;
        public int[] Placement=new int[8];
        public int Placed;
        internal const int Cake=1,Bloom=2,Ball=4;
        internal void PackFlower(int kind){Parcels|=Bloom;Flower=kind;}
        internal void PackTreat(int recipe){Parcels|=Cake;Recipe=recipe;}
        internal int First
        {
            get {return (Parcels&Cake)!=0?Cake:(Parcels&Bloom)!=0?Bloom:Parcels&Ball;}
        }
        internal void Validate()
        {
            if(Placement==null || Placement.Length!=8){Placement=new int[8];Placed=0;}
            Placed&=15;Visitors&=7;Parcels&=7;
            if(Recipe<0 || Recipe>=4)Recipe=0;
            if(Flower<0 || Flower>=4)Flower=0;
        }
        internal bool Meet(int i)
        {
            int before=Visitors;
            Visitors|=1<<i;
            return before!=Visitors;
        }
        internal int Friends {get{return (Visitors&1)+((Visitors>>1)&1)+((Visitors>>2)&1);}}
        internal Point Position(int i,Rect area,Size item,Point fallback)
        {
            double dx=Math.Max(0,area.Width-item.Width),dy=Math.Max(0,area.Height-item.Height);
            if((Placed&(1<<i))!=0)fallback=new Point(area.Left+Placement[2*i]*dx/10000,area.Top+Placement[2*i+1]*dy/10000);
            return new Point(Desktop.Clamp(fallback.X,area.Left,area.Left+dx),Desktop.Clamp(fallback.Y,area.Top,area.Top+dy));
        }
        internal void Place(int i,Rect area,Size item,Point pt)
        {
            Placement[2*i]=(int)Math.Round(Desktop.Clamp((pt.X-area.Left)/Math.Max(1,area.Width-item.Width),0,1)*10000);
            Placement[2*i+1]=(int)Math.Round(Desktop.Clamp((pt.Y-area.Top)/Math.Max(1,area.Height-item.Height),0,1)*10000);
            Placed|=1<<i;
        }
    }
    public sealed partial class Diary
    {
        WorldState world;
        public WorldState World
        {
            get{return world??(world=new WorldState());}
            set{world=value;if(value!=null)value.Validate();}
        }
    }

    internal sealed partial class HouseWindow
    {
        WorldView landscape;
        internal bool Exploring {get{return landscape!=null;}}
        static readonly string[] locations={"阳台花园","卧室","观星台"};
        static readonly string[] guests={"小蓝鸟","小白兔","月光蝶"};
        static readonly string[] introductions={
            "四盆花都在晒太阳。点花盆查看长势，或请小蓝鸟来唱歌。",
            "小熊帮你留了半边床。点小床盖被子，再点一次伸个懒腰。",
            "点夜空或望远镜，等一场流星雨。愿望可以只说给自己听。"};
        static readonly string[] encounters={
            "啾，啾啾！它说早安，还是在夸我们的花呀？",
            "小白兔也想听睡前故事。你看，它把耳朵竖起来啦。",
            "月光蝶落在了星星旁边。嘘，别惊动它。"};
        string worldNote;
        void SetupWorld()
        {
            Bind("Explore",()=>Explore(0));
            for(int i=0;i<3;i++){int place=i;Bind("Zone"+place,()=>Explore(place));}
            Bind("ReturnRoom",BackInside);Bind("CallGuest",InviteGuest);
            Bind("SceneAction",SceneAction);Bind("WorldSnap",Snapshot);
            Bind("BringBall",delegate
            {
                if(!Exploring)return;
                if(V.Buddy.FocusEnd!=0){Toast("等专注结束，我们再去桌面玩球吧。");return;}
                D.World.Parcels|=WorldState.Ball;
                V.Buddy.Save();Close();
            });
        }
        void Explore(int zone)
        {
            if(V.BusyWater || EditMode!=null || greenhouse || album)return;
            V.Idle();confirmUntil=-1;ShowPart("Toast",false);
            var host=F<Grid>("Terrace");host.Children.Clear();
            landscape=new WorldView(art,V,zone);
            landscape.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e)
            {
                e.Handled=true;
                var pt=e.GetPosition(landscape);
                if(landscape.GuestHit(pt)){InviteGuest();return;}
                if(landscape.FoxHit(pt) && !(zone==1 && landscape.Tucked))
                {
                    landscape.Play(Move.Wag);
                    worldNote=zone==0?"我给你闻闻耳朵上沾的花香。":zone==1?"给你留了一个暖乎乎的枕头。":"你也看到那颗亮亮的星星了吗？";
                    WorldLabels();return;
                }
                if(zone==0)
                {
                    int n=landscape.PotHit(pt);
                    if(n>=0)
                    {
                        var stem=n==0?null:Garden.Plants[n-1];
                        int stage=n==0?Home.Stage:stem.Stage;
                        worldNote=HabitatState.Varieties[n]+"  ·  "+stage+" / 4   "+(stage==4?"长成啦！开花时我会送一朵花到桌面。":"在小屋里点「换盆」就能给它浇水。");
                        landscape.Play(stage==4?Move.Wag:Move.Sniff);WorldLabels();return;
                    }
                }
                SceneAction();
            };
            host.Children.Add(landscape);worldNote=introductions[zone];Refresh();
        }
        void BackInside()
        {
            F<Grid>("Terrace").Children.Clear();landscape=null;
            ShowPart("Toast",false);V.Idle();Refresh();
        }
        void InviteGuest()
        {
            if(!Exploring)return;
            int i=landscape.Zone;
            landscape.Invite();worldNote=encounters[i];
            if(D.World.Meet(i))
            {
                D.Page.AddMoment(DateTime.Now.ToString("HH:mm",System.Globalization.CultureInfo.InvariantCulture),
                    "在"+locations[i]+"第一次遇见"+guests[i]);
                V.Buddy.Save();
            }
            WorldLabels();Schedule();
        }
        void SceneAction()
        {
            if(!Exploring)return;
            if(landscape.Zone==0)
            {
                landscape.Play(Move.Sniff);
                int blooms=Garden.TotalBlooms(Home);
                worldNote=blooms>0?"风把花香吹过来啦。我们一起收获了 "+blooms+" 次。":"有一点泥土的甜味。等第一朵花开了，我会带到桌面送给你。";
            }
            else if(landscape.Zone==1)
            {
                landscape.Play(landscape.Tucked?Move.Stretch:Move.Quilt);
                worldNote=landscape.Tucked?"尾巴也塞进被子里啦。小熊，明早记得叫醒我。":"伸伸爪子，再陪你坐一会儿。";
            }
            else
            {
                landscape.Play(Move.Wish);
                worldNote="从左到右数，一颗、两颗……第三颗就留给你许愿啦。";
            }
            WorldLabels();Schedule();
        }
        void WorldLabels()
        {
            int place=landscape.Zone;
            for(int i=0;i<3;i++)
            {
                var tab=Btn("Zone"+i);tab.Background=i==place?dark:ordinary;
                tab.Foreground=i==place?Brushes.White:dark;
            }
            Btn("CallGuest").Content=landscape.Visiting?"逗逗"+guests[place]:"请"+guests[place]+"来";
            Btn("SceneAction").Content=place==0?"闻闻花香":place==1?(landscape.Tucked?"伸懒腰":"盖被子"):"许个愿";
            Label("WorldTitle").Text=locations[place]+"    ·    认识的朋友 "+D.World.Friends+" / 3";
            Label("WorldNote").Text=V.Buddy.SaveProblem?"暂时无法保存，检查一下「小冰的记忆」文件夹吧。":worldNote;
        }
    }
}
