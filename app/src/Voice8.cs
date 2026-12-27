using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using System.Media;
using System.IO;
namespace Xiaobing
{
    internal sealed partial class Companion
    {
        static readonly Move[] zones={Move.Rub,Move.EarLeft,Move.EarRight,Move.Squeeze,Move.Chin,Move.Hold,Move.Tail,Move.Belly,Move.Cuddle,Move.Jump,Move.Sniff,Move.Wave,Move.Wake};
        // Six short afterthoughts for each set of eight place-specific lines.
        static readonly string[] phrases={
            "脑袋借你|往左一点|头顶软吧|这边也摸摸|毛毛翘啦|我低头啦|再来一下|你手好暖",
            "左耳动啦|左边好痒|听见你啦|左耳在听|耳尖发烫|这边抖啦|左耳竖好|左边收到",
            "右耳也要|这边好痒|右边收到|右耳在听|耳朵一抖|右耳好软|这边暖暖|右耳竖好",
            "被捏扁啦|脸红了呀|软糯糯吧|小脸给你|变团子啦|左脸也要|脸颊热热|脸藏好啦",
            "再仰高点|就是这里|呼噜呼噜|下巴给你|好舒服呀|眼睛眯啦|挠到啦|仰头等你",
            "握住啦|爪爪借你|肉垫暖吧|爪尖碰到|拉钩啦|小手给你|牵好哦|一起走呀",
            "尾巴藏好|蓬蓬的吧|尾尖好痒|被发现啦|尾巴一卷|抓到我啦|毛毛炸啦|藏不住啦",
            "翻个面儿|肚皮暖暖|痒得打滚|软绵绵吧|露肚皮啦|四脚朝天|投降啦|肚子圆圆",
            "抱紧一点|接住你啦|脸贴脸呀|围巾分你|靠近一点|怀里好暖|抱一下呀|蹭到你啦",
            "蹦起来啦|接住我呀|跳得高吧|快看我飞|轻轻落地|再高一点|跳给你看|起飞啦",
            "鼻尖凉吧|啵，碰到啦|闻到你啦|鼻子痒痒|要打喷嚏|凑近闻闻|好香呀|你靠近啦",
            "击掌成功|碰个拳呀|和你击掌|爪爪碰拳|举爪报到|小冰在呢|收到啦|抬爪等你",
            "我睡醒啦|刚梦见你|再眯一秒|眼睛睁啦|揉揉眼睛|做了个梦|耳朵先醒|伸个懒腰"};
        static readonly string[] tails={
            "再摸一下嘛|刚刚好|好想靠着你|我都困了|毛毛别弄乱呀|换我蹭你",
            "悄悄告诉我|再挠要躲啦|我在听呢|轻一点嘛|换另一边吧|有小秘密吗",
            "还想听你说|收到了哦|我没有偷听|说给我吧|另一边也要|不许笑我",
            "只许捏一下|不许偷笑|我害羞啦|像不像年糕|另一边呢|让你再捏一次",
            "别停嘛|再来一会儿|想睡一觉|眼睛睁不开啦|下次还要|记住这里哦",
            "出发吧|别松手呀|带我去哪儿|跟着你走|说好了哦|慢慢来呀",
            "轻点摸呀|碰一下就跑|换我抓你|我先躲一躲|像云朵吗|一碰就摇",
            "你轻点呀|不许挠痒|好想打滚|晒会儿太阳|摸摸就好|里面有草莓",
            "再待一会儿|我在呢|今天辛苦啦|暖和一点吗|分你一半暖|让肩膀歇歇",
            "看见了吗|给你加油|稳稳当当|再来一次吗|小心接我|轮到你啦",
            "是草莓吗|你也闻闻|鼻尖贴贴|你笑了吧|像小雪花|是熟悉的味道",
            "一起加油|今天也很棒|碰个好运|下一步做啥|有我陪着|小事一桩",
            "天亮了吗|你也在呀|几点啦|尾巴还在睡|跟你一起醒|围巾呢"};
        readonly int[] priorPhrase=new int[13];
        readonly int[] familiarSession=new int[13];
        internal static string Compose(int i,int k){return phrases[i].Split('|')[k%8]+"，"+tails[i].Split('|')[k/8];}
        internal long Time8{get{return lastLifeTick;}}
        string Reply8(Move action,string original,long t)
        {
            int i=Array.IndexOf(zones,action);
            if(i<0 || !D8.Details)return original;
            int n=++familiarSession[i];
            if(!Book.Bond.Paused){D8.Familiar[i]=Math.Min(99999,D8.Familiar[i]+1);if(n%4==0)Save();}
            headRun=i==0?taps:0;
            if(headRun>=2 && headRun<=5)return new[]{"嘿嘿，好舒服呀","再往左边一点点","这样下去要睡着啦","呼噜呼噜……"}[headRun-2];
            if(i==12 && Night)return "唔……我小声一点";
            if(i==8 && Working)return "写累了吧，靠我一会儿";
            if(!Book.Bond.Paused && D8.Familiar[i]==12)return "这个动作，一下就认出你啦";
            int k=(whim.Next(47)+priorPhrase[i]+1)%48;priorPhrase[i]=k;
            return n==1 && i!=0 ? original : Compose(i,k);
        }
        internal void EndWalk(long t)
        {
            Begin(Move.Brake,t);
            if(D8.Voluntary && LifeEnabled && t>afterAt && whim.Next(2)==0)Series(t,Move.Wind,Move.Scarf);
        }
    }
    internal sealed partial class Desktop
    {
        [DllImport("shell32.dll")]static extern int SHQueryUserNotificationState(out int state);
        bool Presenting()
        {
#if VERIFY
            return false;
#else
            int state;return SHQueryUserNotificationState(out state)==0 && state==4;
#endif
        }
        static Coverage PresentationCover(){return Coverage.Full;}
    }
    internal sealed partial class PetView
    {
        internal Action QuickReply;
        string bubbleMessage="";
        long bubbleAt,shownAt,soundAt;
        Move heard=Move.Idle;
        int tint=-1;
        bool typing;
        DispatcherTimer clicks;
        void BubbleClick(int count)
        {
            if(clicks==null)
            {
                clicks=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(System.Windows.Forms.SystemInformation.DoubleClickTime)};
                clicks.Tick+=delegate{clicks.Stop();if(IsVisible && QuickReply!=null)QuickReply();};
            }
            clicks.Stop();
            if(count>1){if(OpenChat!=null)OpenChat();}
            else clicks.Start();
        }
        void StartText(string s)
        {
            bubbleMessage=s;bubbleAt=shownAt;
            label.Text=s;RevealText();
        }
        void RevealText()
        {
            if(!typing || bubbleMessage.Length==0){if(label.Text!=bubbleMessage)label.Text=bubbleMessage;return;}
            int n=Math.Min(bubbleMessage.Length,Math.Max(1,1+(int)((shownAt-bubbleAt)/44)));
            if(n<bubbleMessage.Length && char.IsHighSurrogate(bubbleMessage[n-1]))n++;
            if(label.Text.Length==n)return;
            label.Text=n==bubbleMessage.Length?bubbleMessage:bubbleMessage.Substring(0,n);
        }
        static readonly string[] shades={"#1A5D7B","#864E70","#385584","#754977","#224E64","#4D507E","#246962","#634F83","#584785","#2C686C","#564766"};
        readonly SoundPlayer[] cues=new SoundPlayer[4];
        internal void Silence(){if(clicks!=null)clicks.Stop();foreach(var snd in cues)if(snd!=null){snd.Stop();break;}}
        internal void Cue(int index)
        {
#if !VERIFY
            try{
                if(cues[index]==null){
                    var stream=typeof(PetView).Assembly.GetManifestResourceStream("cue"+index+".wav");
                    if(stream==null)return;
                    cues[index]=new SoundPlayer(stream);
                }
                cues[index].Play();
            }catch(Exception){}
#endif
        }
        internal void Express(Companion b,string line,long t,double left,Rect area,Frame pose)
        {
            shownAt=t;typing=b.D8.Type && b.Age(t)<5000 && line.IndexOf("计时")<0 && !line.Contains("到啦");
            if(line==bubbleMessage)RevealText();
            if(line!="")
            {
                int i=b.Emotion(t);
                if(i!=tint){tint=i;tip.Background=(Brush)new BrushConverter().ConvertFromString(shades[i]);}
                double edge=Desktop.Clamp(left+Width/2,area.Left+116,area.Right-116);
                var shift=edge-(left+Width/2);
                if(Math.Abs(shift)>0.1 && tip.ActualWidth>0)shift=Desktop.Clamp(shift,-(Width-tip.ActualWidth)/2,(Width-tip.ActualWidth)/2);
                if(Math.Abs(shift-tip.Margin.Left*.5)>.2)tip.Margin=new Thickness(shift*2,7,0,0);
            }
            var a=b.Action;
            bool walking=pose.Row==1 || pose.Row==2 || pose.Row==87;
            if(heard!=a || walking && t>soundAt)
            {
                heard=a;int which=b.Stroking || a==Move.Chin || a==Move.Cuddle?0:a==Move.Left||a==Move.Right||walking?1:
                    a==Move.Berry || a==Move.Milk || a==Move.Cream || a==Move.Fish?2:a==Move.Yawn || a==Move.Drowsy?3:-1;
                if(which>=0 && t>soundAt && (b.D8.Effects&(1<<which))!=0 && b.FocusEnd==0 && !b.Working)
                {soundAt=t+2250;Cue(which);}
            }
        }
    }
}
