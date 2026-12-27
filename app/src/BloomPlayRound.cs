using System;
using System.Linq;

namespace Xiaobing
{
    // Stateless with respect to the pet. Only the parent owns progress and rewards.
    internal sealed class BloomRound
    {
        internal static readonly string[] GiftNames={
            "水晶雪花","草莓软糖","极光瓶","月牙铃铛","星空徽章","小王冠",
            "绒线球","紫蝶玩偶","樱花手环","探险背包","小花丛","枫叶书签"
        };
        static readonly string[] Wishes={
            "想把冬天留下来，最好是六个尖尖的那种。",
            "有点馋啦！想拆一颗粉红色的水果糖。",
            "我想把北边夜空里的彩色光带装进小瓶子。",
            "走路时想听见叮铃声，上面还要有小月牙。",
            "想把一小片夜空别在胸前，五个角刚刚好。",
            "今天轮到我当小王子啦，头上还缺点什么？",
            "想和你在草地上玩接球，选一个圆滚滚的吧。",
            "想约有紫色翅膀的小伙伴一起逛花园。",
            "能不能把一朵粉色的春天，戴在我手腕上？",
            "明天要出发探险，我该用什么装点心呢？",
            "帮我找个躲猫猫的地方，有绿叶和白色小花。",
            "想夹在书里，记住秋天那一抹橙红。"
        };
        static readonly string[] Thanks={
            "好凉！这朵雪花可以陪我过夏天了。","草莓味的！掰一小半，留给你。","瓶子里有一条小小的银河。",
            "听，走一步就响一下！","一抬头是星星，低头也是。","从现在起，你就是我的皇家玩伴。",
            "我先去捡球，下一回换你！","紫色的小翅膀，快停在我鼻尖上。","手腕一动，春天也跟着晃。",
            "背包里还留了位置，装你的点心。","找到了！你可别偷看我躲在哪儿。","下次翻到这里，又是秋天啦。"
        };
        static readonly Move[] Celebrate={
            Move.Winter,Move.Berry,Move.Wish,Move.Wiggle,Move.StarForm,Move.Shy,
            Move.Fetch,Move.Flutter,Move.FlowerGift,Move.Parcel,Move.Peek,Move.Read
        };
        internal readonly int Kind;
        readonly Random random;
        readonly int[] targets;
        internal int Round {get;private set;}
        internal int Score {get{return Round+(Solved?1:0);}}
        internal bool Solved {get;private set;}
        internal bool Complete {get{return Score==3;}}
        internal bool Ended {get;private set;}
        internal int Misses {get;private set;}
        internal string Message {get;private set;}
        internal string Guidance {get;private set;}
        internal int Answer {get;private set;}
        internal readonly int[] Options=new int[3];
        internal readonly bool[] Tried=new bool[12];
        internal int Last {get;private set;}
        internal bool Helped {get;private set;}
        internal int[] Beats {get;private set;}
        internal int Entered {get;private set;}
        internal int LastBeat {get;private set;}
        internal int PulseAt {get;private set;}
        internal int Clock {get;private set;}
        internal int PoseAt {get;private set;}
        internal Move Pose {get;private set;}
        internal int DemoTime {get;private set;}
        internal bool Showing {get{return DemoTime>=0;}}
        internal const int Lead=420, Period=730;
        internal int Flash {get{
            if(Showing){
                int n=DemoTime-Lead;
                return n>=0 && n/Period<Beats.Length && n%Period<535 ? Beats[n/Period] : -1;
            }
            return Clock-PulseAt<250?LastBeat:-1;
        }}
        internal double Target {get;private set;}
        internal double Power=53;
        internal double Puck {get;private set;}
        internal const double Start=149, Range=480, Radius=50;
        internal bool Sliding {get{return slideAge>=0;}}
        internal double Ideal {get{return 100*Math.Sqrt((Target-Start)/Range);}}
        int slideAge,slideDuration;
        double stop;
        internal string Direction {get;private set;}
        internal int Distance {get;private set;}
        internal int Prize {get {return Round==0?2:Round==1?4:5;}}
        internal BloomRound(int kind,int seed)
        {
            if(kind<0||kind>3)throw new ArgumentOutOfRangeException("kind");
            Kind=kind;random=new Random(seed);
            targets=Enumerable.Range(0,kind==1?3:12).OrderBy(n=>random.Next()).Take(3).ToArray();
            SetUp();
        }
        void Act(Move move){PoseAt=Clock;Pose=move;}
        void SetUp()
        {
            Solved=false;Helped=false;Misses=0;Last=-1;Entered=0;PulseAt=-1000;LastBeat=-1;
            Direction="";Distance=-1;Array.Clear(Tried,0,Tried.Length);slideAge=DemoTime=-1;
            switch(Kind){
                case 0:
                    int gift=targets[Round];
                    Answer=random.Next(3);
                    var others=Enumerable.Range(0,12).Where(n=>n!=gift).OrderBy(n=>random.Next()).Take(2).ToArray();
                    int j=0;
                    for(int i=0;i<3;i++)Options[i]=i==Answer?gift:others[j++];
                    Message=Wishes[gift]; Guidance="读读小冰的心愿，送给它一件合适的礼物。";
                    Act(Move.Ask);break;
                case 1:
                    // Constant friction: stopping distance scales with launch speed squared.
                    Target=Start+new[]{142,272,397}[targets[Round]]+random.Next(-15,16);
                    Puck=Start;Power=42;
                    Message="把雪球推到彩色靶圈里，停在外圈内就算成功。";
                    Guidance="拖动滑块调整推力，再点「推出雪球」。";
                    Act(Move.Wave);break;
                case 2:
                    Beats=new int[Round+2];
                    Beats[0]=random.Next(3);
                    for(int i=1;i<Beats.Length;i++)Beats[i]=(Beats[i-1]+1+random.Next(2))%3;
                    ShowPattern();break;
                case 3:
                    Answer=targets[Round];
                    Message="宝物藏在哪一片叶子下？先翻开一片试试。";
                    Guidance="依据箭头从上次翻过的位置出发，越近越暖。";
                    Act(Move.Sniff);break;
            }
        }
        internal void Next()
        {
            if(!Solved||Complete||Ended)return;
            Round++;SetUp();
        }
        internal bool Leave(bool record)
        {
            if(Ended || (record && !Complete))return false;
            Ended=true;return true;
        }
        void Success(string message,Move motion)
        {
            Solved=true;Message=message;Act(motion);
            Guidance=Complete?"三轮完成！点「完成并记录」后才会记下这次练习。":"这一轮完成了。准备好再继续，慢慢来。";
        }
        internal void Assist()
        {
            if(Ended||Solved||Sliding||Showing)return;
            Helped=true;
            switch(Kind){
                case 0:Guidance="小冰偷偷看向了「"+GiftNames[Options[Answer]]+"」。";break;
                case 1:Guidance="瞄准 "+Math.Round(Ideal)+"% 左右的推力，试试这次能滑多远。";break;
                case 2:Guidance="下一拍是 "+(Beats[Entered]+1)+" 号，按顺序来就好。";break;
                case 3:Guidance="留意第 "+(Answer/4+1)+" 排，第 "+(Answer%4+1)+" 片叶子。";break;
            }
            Act(Move.Peek);
        }
        internal void Choose(int index)
        {
            if(Ended||Solved||Showing||Kind==1||index<0||index>=(Kind==3?12:3)||Tried[index])return;
            Last=index;Helped=false;
            if(Kind==2){Tap(index);return;}
            Tried[index]=true;
            if(index==Answer)
            {
                if(Kind==0)Success(Thanks[Options[index]],Celebrate[Options[index]]);
                else Success("找到啦！这次挖到了"+GiftNames[Prize]+"。",Move.Present);
                return;
            }
            Misses++;Act(Kind==3?Move.Sniff:Move.Think);
            if(Kind==0){
                Guidance=Misses==1?"这件留着下次玩，看看还有哪一件更合适？":"只剩一件啦，把它送给小冰吧。";
                return;
            }
            int dx=Answer%4-index%4,dy=Answer/4-index/4;
            Distance=Math.Abs(dx)+Math.Abs(dy);Direction=Bearing(index);
            string thermal=Distance<=1?"烫爪啦！":Distance<=2?"很暖和！":"有点凉。";
            Message=thermal+"从刚才的叶子往"+(dx<0?"左":dx>0?"右":"")+(dy<0?"上":dy>0?"下":"")+"找。";
            Guidance="到宝物还差 "+Distance+" 步，横着、竖着每格各算一步。";
        }
        internal string Bearing(int index)
        {
            int dx=Math.Sign(Answer%4-index%4),dy=Math.Sign(Answer/4-index/4);
            return new[]{"↖","↑","↗","←","★","→","↙","↓","↘"}[(dy+1)*3+dx+1];
        }
        internal void Push(int value)
        {
            if(Kind!=1||Sliding||Ended||Solved)return;
            Power=Math.Max(0,Math.Min(100,value));stop=Start+Range*Power*Power/10000;
            slideAge=0;slideDuration=360+(int)(Power*9);
            Puck=Start;Message="嘘……听，雪球一路沙沙响。";Act(Move.Pounce);
        }
        void Settle()
        {
            Puck=stop;slideAge=-1;
            double delta=Puck-Target;
            if(Math.Abs(delta)<=Radius)
                Success(Math.Abs(delta)<13?"正中靶心！小冰想给你一个大大的击掌。":"停在圈里了！小冰的尾巴摇得飞快。",Move.Applaud);
            else{
                Misses++;Act(Move.Startle);
                Message=delta<0?"差一点，再多加些力气！":"滑过头啦，这次轻一点。";
                Guidance="试一试 "+Math.Round(Ideal)+"% 的推力，失误不扣分。";
            }
        }
        internal void ShowPattern()
        {
            if(Kind!=2||Solved||Ended)return;
            DemoTime=0;Entered=0;LastBeat=-1;Helped=false;
            Message="先看小冰的 "+Beats.Length+" 拍示范，亮起的顺序要记住哦。";
            Guidance="看完再拍。想再看一遍，随时点「重播」。";Act(Move.Invite);
        }
        void Tap(int index)
        {
            if(index!=Beats[Entered])
            {
                Misses++;Act(Move.Ask);LastBeat=-1;Helped=true;
                Message="这一拍有点调皮，再试一次就好。";
                Guidance="已经拍对的都保留，接着点 "+(Beats[Entered]+1)+" 号。";
                return;
            }
            Entered++;PulseAt=Clock;LastBeat=index;Act(Move.Paw);
            if(Entered==Beats.Length)Success("啪，啪！这次我们的节拍完全一样。",Move.Applaud);
            else {Message="拍对了！还差 "+(Beats.Length-Entered)+" 拍。";Guidance="慢慢拍，不限时间。";}
        }
        internal bool Tick(int milliseconds)
        {
            if(Ended)return false;
            Clock+=milliseconds;
            if(Sliding){
                slideAge+=milliseconds;
                double t=Math.Min(1,slideAge/(double)slideDuration);
                Puck=Start+(stop-Start)*(2*t-t*t);
                if(t>=1){Settle();return true;}
            }
            if(Showing){
                int before=Flash;DemoTime+=milliseconds;
                if(DemoTime>=Lead+Beats.Length*Period){
                    DemoTime=-1;Message="轮到你啦！按刚才的顺序拍 "+Beats.Length+" 下。";
                    Guidance="点击爪垫，或按数字键 1、2、3。";Act(Move.Beg);return true;
                }
                if(before!=Flash){if(Flash>=0)Act(Move.Paw);return true;}
            }
            return Kind==2 && Clock-PulseAt>=250 && Clock-PulseAt-milliseconds<250;
        }
    }
}
