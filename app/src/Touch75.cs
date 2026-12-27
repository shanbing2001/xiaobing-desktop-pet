using System;
using System.Collections.Generic;
using System.Windows;
using Forms=System.Windows.Forms;
using Draw=System.Drawing;
namespace Xiaobing
{
    public sealed class LinkOptions
    {
        public int Quality=1, Key;
        public bool Meetings, NightSoft=true, Echo=true, Sequences=true, Soft=true;
        public string Name="";
        internal void Validate()
        {
            if(Quality<0 || Quality>3)Quality=1;
            if(Key<0 || Key>4)Key=0;
            Name=CleanName(Name);
        }
        internal static string CleanName(string raw)
        {
            var s="";
            foreach(char c in (raw??"").Trim())if(s.Length<6 && !char.IsControl(c) && !char.IsSurrogate(c))s+=c;
            return s.Trim();
        }
    }
    public sealed partial class Diary
    {
        LinkOptions link;
        public LinkOptions Link{get{return link??(link=new LinkOptions());}set{link=value;if(value!=null)value.Validate();}}
    }
    internal sealed partial class Companion
    {
        readonly Dictionary<Move,int> lastWords=new Dictionary<Move,int>();
        long touched=-10000,nextFlick=9300,strokeSample;
        int taps,strokeStage;
        Move latest;
        double strokePace;
        Queue<Move> chain;
        internal bool RespondingToTouch(long t){return Stroking || t-touched<2600;}
        string Pick(Move action,params string[] choices)
        {
            int last, k=whim.Next(choices.Length);
            if(lastWords.TryGetValue(action,out last) && k==last)k=(k+1)%choices.Length;
            lastWords[action]=k;return choices[k];
        }
        string SnackLine(Move m)
        {
            if(!Book.Link.Echo)return "";
            int kind=m==Move.Milk?1:m==Move.Fish?2:m==Move.Cream?3:0;
            if(!Book.Bond.Paused && kind==0 && S95.Food[0]>=3 && Soul95.Best(S95.Food)==0 && S95.Food[0]%3==0)return "草莓！你还记得我最爱这一口。";
            if(Personality.Favorite==kind && whim.Next(5)==0)
                return Pick(m,"你记得我最爱这一口","一闻就知道是我喜欢的");
            if(m==Move.Milk)return Pick(m,"我有奶胡子啦","咕嘟咕嘟……暖到爪尖了","鼻尖沾了一小滴","还剩一口，慢慢喝");
            if(m==Move.Fish)return Pick(m,"小鱼饼脆脆的","先咬尾巴，再咬脑袋","咔嚓！听见了吗？","爪爪上还有小饼屑");
            if(m==Move.Cream)return Pick(m,"哇，好冰呀！","舌尖变成小冰棍啦","再舔一口就好","快吃快吃，要化啦");
            return Pick(m,"草莓好甜！","分你一半好不好？","嘴角还有一点点","最大那颗留给你","甜到耳朵尖啦");
        }
        internal void AnswerTap(Move m,long t)
        {
            if(Action==Move.Cover)return;
            taps=t-touched<4400 && latest==m?taps+1:1;touched=t;latest=m;
            string line=null;
            string gain=words!=null && t<until && words.EndsWith("  +2")?"  +2":"";
            switch(m)
            {
                case Move.Rub:
                    line=taps>=3?Pick(m,"毛毛都往一边倒啦","好啦，换我蹭蹭你","还要摸吗？我低头啦"):
                        Pick(m,"嗯？是你呀","头顶给你留着呢","手心好暖呀","刚好想蹭蹭你","再往耳朵边一点点","嘿，摸到一朵云");break;
                case Move.EarLeft:line=Pick(m,"这只耳朵听见啦","痒痒痒，往左躲","咦，谁在挠我呀","左耳收到小秘密");break;
                case Move.EarRight:line=Pick(m,"右耳也在听呢","耳尖都抖了一下","嘘，听见你笑啦","再挠就藏起来啦");break;
                case Move.Sniff:line=Pick(m,"啵，鼻尖碰到了","鼻子有点凉吧？","闻闻，是你呀","再戳就要打喷嚏啦","咦，手上有草莓香");break;
                case Move.Squeeze:line=Pick(m,"脸颊软不软？","哎呀，变成小团子了","给你捏一下，就一下","藏在爪爪后面啦","你看，我会眨眼");break;
                case Move.Chin:line=Pick(m,"对对，就这里","呼噜……别停嘛","下巴也给你挠挠","仰高一点，够得着吗","眼睛要眯上啦");break;
                case Move.Hold:line=Pick(m,"爪爪给你，牵好哦","肉垫是暖的哦","牵着我去散步吧","拉钩，今天也陪你","握住啦，不许挠痒");break;
                case Move.Tail:line=Pick(m,"哎？尾巴出卖我了","尾巴尖借你当小扫帚","抓到了！换我躲","轻点呀，尾巴怕痒","蓬松度满分吧？");break;
                case Move.Belly:line=Pick(m,"肚皮晒晒太阳","痒得要打滚啦","软乎乎的，轻点摸","肚子里有颗小草莓","翻个面，接着摸");break;
                case Move.Wave:line=Pick(m,"啪！击掌成功","围巾有点歪，帮帮我","小冰在，怎么啦？","收到你的招呼啦","碰个拳，给你加油");break;
                case Move.Jump:line=Pick(m,"一、二，起飞！","接住这团小雪球","我跳得够高吗？","蹦一下，送你好运","嘿，落在你手心里");break;
                case Move.Wake:line=Night?Pick(m,"唔……留个位置给你","小声点，月亮睡啦","我醒着呢，陪你一会儿"):Pick(m,"睡醒啦，伸个懒腰","嗯？刚梦见你呢","再眯……咦，是你","早呀，我的围巾呢？");break;
                case Move.Cuddle:line=Pick(m,"靠近一点，抱住啦","今天辛苦啦，抱一下","围巾分你一半","再抱一小会儿嘛","给你一个毛茸茸的抱抱");break;
            }
            if(line==null)return;
            line=Reply8(m,line,t);
            if(Book.Link.Echo && Book.Link.Name!="" && line.Length<=10 && (taps==1 || taps%4==0))line=Book.Link.Name+"，"+line;
            Say(Book.Link.Echo?line+gain:gain.Trim(),t,Book.Link.Echo?2450:900,false);
        }
        internal void Stroke(double distance,long t)
        {
            long dt=t-strokeSample;
            if(dt>=0)strokePace=strokePace*Math.Exp(-dt/180.0)+Math.Min(distance,90)*5.55;
            strokeSample=t;
        }
        void StrokeTalk(long t)
        {
            long dt=t-since;
            bool rapid=strokePace>560 && t-strokeSample<245;
            if(!Book.Link.Echo || important && t<until)return;
            if(strokeStage<3 && dt>=4300){strokeStage=3;Say(Pick(Move.Belly,"好啦，肚皮也给你","翻过来，换这一面","四脚朝天，投降啦"),t,2600,false);}
            else if(strokeStage<2 && rapid && dt>350 && dt<4200){strokeStage=2;Say("慢一点呀，毛都飞啦",t,1900,false);}
            else if(strokeStage==0 && dt>=1540){strokeStage=1;Say(Pick(Move.Lap,"把脑袋搁你手心里","想就这样眯一会儿","嗯……手别拿开哦"),t,2350,false);}
        }
        void Series(long t,params Move[] moves)
        {
            if(!calendar || !Book.Link.Sequences || !Book.Seven.Motion || moves.Length==0)return;
            chain=new Queue<Move>(moves);Next(chain.Dequeue(),t);
        }
        internal void RestPaw(long t)
        {
            Begin(Move.Hold,t);since=t-810;Contact(t);
        }
        internal void CancelSequence(){queuedAt=0;chain=null;}
        void AdvanceLink(Move m,long t)
        {
            var rest=chain;Begin(m,t);
            if(rest!=null && rest.Count>0){chain=rest;Next(chain.Dequeue(),t);}
        }
        void ContinueLife(Move m,long t)
        {
            if(Action!=m)return;
            switch(m)
            {
                case Move.Chin:case Move.Squeeze:
                    Feel(m==Move.Chin?"舒服":"害羞",t,14000);Say(Earn(2,t),t,2100,false);break;
                case Move.Cuddle:Feel("幸福",t,22500);if(Book.Level>=2 && whim.Next(3)==0)Series(t,Move.Love);break;
                case Move.Sniff:if(whim.Next(3)==0)Series(t,Move.Sneeze);break;
                case Move.Tail:Series(t,Book.Level>0?Move.Shy:Move.PeekTail);break;
                case Move.Wake:Series(t,Move.Yawn,Move.Stretch,Move.Scarf);break;
                case Move.Berry:case Move.Milk:case Move.Fish:case Move.Cream:
                    if(queuedAt==0 || queued!=Move.Full)Series(t,Move.Tongue,Move.Groom,Move.Wag);break;
                case Move.Aqua:Series(t,Move.Think,Move.Peek);break;
                case Move.Fetch:Series(t,Move.Pounce,Move.Bundle);break;
                case Move.Lantern:Series(t,Move.Bundle);break;
                case Move.Jump:Series(t,Move.Wag);break;
                case Move.Wave:if(whim.Next(4)==0)Series(t,Move.Scarf);break;
            }
        }

        internal void Cuddle(long t){Play(Move.Cuddle,t);AnswerTap(Move.Cuddle,t);}
    }
    internal sealed partial class Desktop
    {
        long downAt,leadTick;
        double leadSpeed;
        bool leadingLeft,pawHint;
        internal static double PawDistance(double distance,double dt,ref double speed)
        {
            if(distance<=0){speed=0;return 0;}
            dt=Clamp(dt,0,66);
            // Integrate the easing velocity across this frame. Using just
            // its end value made a coarse timer accelerate more than 60 Hz.
            double goal=Math.Min(.39,distance/118.0),tau=goal>speed?95:58;
            double change=(goal-speed)*(1-Math.Exp(-dt/tau));
            speed+=change;
            return Math.Min(distance*(1-Math.Exp(-dt/71.0)),Math.Max(0,goal*dt-change*tau));
        }
        Draw.Point strokePos;
        internal bool LeadingPaw{get;private set;}
        void BeginTouch(double x,double y,Draw.Point at,long t)
        {
            strokePos=at;downAt=t;activeThrough=t+720;leadSpeed=0;pawHint=false;
            pendingCoast1053=new Vector();
            if(buddy.Book.Link.Soft)view.Pulse(x,y,t);
        }
        void Lead(long t)
        {
            if(!bodyDown || tap!=Move.Hold || pad100!=0 || Locked || Passing || t-downAt<320)return;
            var at=Forms.Cursor.Position;
            Shift95(at,t);
            if(!LeadingPaw && Math.Abs(offset95)<30 && Math.Abs(up95)<26)
            {
                if(!pawHint && t-downAt>=1100){pawHint=true;if(buddy.Book.Link.Echo)buddy.Say("握紧啦，带我走走吧",t,2300,false);}
                if(buddy.Action==Move.Idle)buddy.RestPaw(t);
                return;
            }
            LeadTo1053(at,WorkArea(Forms.Screen.FromPoint(at)),t);
        }
        void LeadTo1053(Draw.Point at,Rect area,long t)
        {
            // The cursor may be over the taskbar or further than the pet
            // can reach. Resolve this before choosing pose, heading and pace.
            Point target=PointerTarget1053(at,area);
            double dx=target.X-Left,dy=target.Y-Top;
            double length=Math.Sqrt(dx*dx+dy*dy);
            if(length<=(buddy.Running?2:Math.Max(4,4*view.Scale))){
                leadTick=t;leadSpeed=0;lastStep102=new Vector();stepAt102=-1000;
                buddy.Pointer102.RestLead1053();
                if(buddy.Running || buddy.Action==Move.Idle)buddy.RestPaw(t);
                return;
            }
            if(!LeadingPaw){LeadingPaw=true;leadTick=t;leadingLeft=dx<0;}
            var elapsed=Clamp(t-leadTick,0,66);leadTick=t;
            if(buddy.TouchEnabled102)buddy.Pointer102.Lead(length/view.Scale,(long)elapsed,t);
            bool wasRunning=buddy.Running;
            // At a reversal, release the old stride before accelerating
            // into the next one. A small dead zone keeps a vertical pull
            // from toggling the silhouette on successive mouse samples.
            if(Math.Abs(dx)>Math.Max(7,11*view.Scale) && (dx<0)!=leadingLeft){
                leadingLeft=dx<0;leadSpeed*=.16;
            }
            buddy.Run(leadingLeft,t);
            if(!wasRunning && buddy.Book.Link.Echo && !pawHint){pawHint=true;buddy.Say("慢慢走，别松手呀",t,1800,false);}
            double pace=buddy.TouchEnabled102?1+.62*buddy.Pointer102.Run:1;
            double k=PawDistance(length/pace,elapsed,ref leadSpeed)*pace/length;
            double fromLeft=Left,fromTop=Top;
            Fit(Left+k*dx,Top+k*dy,area);
            // At the work-area edge use actual movement, not unclamped
            // cursor travel, for release momentum.
            LeadStep102(Left-fromLeft,Top-fromTop,(long)elapsed,t);
        }
    }
}
