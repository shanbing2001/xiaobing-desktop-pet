#if VERIFY
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Xiaobing {
    internal static class IceMotionTests {
        static int count;
        static void Check(bool pass,string label){
            if(!pass)throw new InvalidOperationException("AI motion: "+label);
            count++;
        }
        static void Expect(string q,string a,string action){
            string got=IceMotion.Choose(q,a);
            Check(got==action,q+" / "+a+" expected "+action+" got "+got);
        }
        static void Pump(){
            Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle,new Action(delegate{}));
        }
        static void ResponseTests(Desktop desk){
            var chat=(LinkWindow)desk.Extra;
            chat.SelectAIChat();
            var panel=chat.Body.Children.OfType<Canvas>().First();
            var box=panel.Children.OfType<TextBox>().Single(x=>x.Name=="ChatInput");
            var go=panel.Children.OfType<Button>().Single(x=>x.Name=="ChatSend");
            var flow=(StackPanel)panel.Children.OfType<ScrollViewer>().Single().Content;
            Func<string> last=()=>((TextBlock)flow.Children.OfType<Border>().Last().Child).Text;
            Action click=()=>go.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var previous=LinkWindow.TestSend;
            try{
                bool requested=false;
                var pending=new TaskCompletionSource<string>();
                LinkWindow.TestSend=(s,turns,partial,token)=>{
                    requested=turns[0].Value.Contains(IceMotion.Instruction);
                    partial("[动");partial("[动作:庆祝]恭喜");return pending.Task;
                };
                box.Text="面试通过了";click();Pump();
                Check(requested && last()=="恭喜" && desk.Buddy.Action!=Move.Cheer,"stream stripped, waiting for success");
                pending.SetResult("[动作:庆祝]恭喜啦！");Pump();
                Check(last()=="恭喜啦！" && desk.Buddy.Action==Move.Cheer &&
                    panel.Children.OfType<TextBlock>().Any(x=>x.Text=="庆祝"),"successful chat animates pet and portrait");
                LinkWindow.TestSend=(s,turns,partial,token)=>{partial("[动作:小睡]打盹");throw new LlmException("offline");};
                box.Text="打个盹";click();Pump();
                Check(desk.Buddy.Action!=Move.Doze && box.Text=="打个盹","no failed response motion");
                pending=new TaskCompletionSource<string>();
                LinkWindow.TestSend=(s,turns,partial,token)=>pending.Task;
                box.Text="读书";click();click();pending.SetResult("[动作:读书]好。");Pump();
                Check(desk.Buddy.Action!=Move.Read && box.Text=="读书","cancelled response ignored");
                desk.Ice.Animate=false;
                LinkWindow.TestSend=(s,turns,partial,token)=>{
                    requested=turns[0].Value.Contains(IceMotion.Instruction);
                    return Task.FromResult("[动作:招手]你好。");
                };
                box.Text="你好";click();Pump();
                Check(!requested && desk.Buddy.Action!=Move.Wave && last()=="你好。","disabled motion suppresses trigger and instruction");
            }finally{LinkWindow.TestSend=previous;desk.Ice.Animate=true;}
        }
        internal static void Run(){
            count=0;
            string prefix="[动作:抱抱]";
            for(int i=1;i<=prefix.Length;i++)
                Check(IceMotion.Clean(prefix.Substring(0,i),true)=="","stream directive "+i);
            Check(IceMotion.Clean("  【动作：思考】\n想想",false)=="想想","wide brackets");
            Check(IceMotion.Clean("[动作:未知]回答",false)=="回答","hide unsupported");
            Check(IceMotion.Clean("回答[动作:挥手]",true)=="回答","no suffix");
            Check(IceMotion.Clean("[引用](link) 和 [1]",false)=="[引用](link) 和 [1]","markdown");
            Check(IceMotion.Clean("[动作:抱抱]回复[动作:思考]结尾",false)=="回复结尾","strip duplicate directives");
            Check(IceMotion.Clean("[动作:指令",false)=="","unclosed directive");
            Check(IceMotion.Clean("开始 [动",true)=="开始 ","suffix split");
            Check(IceMotion.Clean(null,false)=="","no text");
            Expect("你好","[动作:执行]已完成。","");
            Expect("你好","[动作:抱抱][动作:写代码]已完成。","");
            Expect("你好","[动作:抱抱]","");
            Expect("","[动作:抱抱]你好。","");
            Expect("别动哦","[动作:抱抱]在这里。","");
            Expect("不要抱抱","[动作:抱抱]我在这里。","");
            Expect("不要拥抱我","[动作:抱抱]我在这里。","");
            Expect("先别给我抱抱","[动作:抱抱]好的。","");
            Expect("请不要睡觉","[动作:晚安]我在这里。","");
            Expect("我不想睡","[动作:小睡]好的。","");
            Expect("小冰不要做任何动作","[动作:招手]愿意。","");
            Expect("其实我不太开心","[动作:庆祝]我懂。","安慰");
            Expect("请不要写代码","好呀，代码先放一边。","");
            Expect("我今天不开心","明天再试一次。","安慰");
            Expect("我面试没过","[动作:庆祝]你很棒。","安慰");
            Expect("我面试失败了","[动作:抱抱]先抱抱你。","抱抱");
            Expect("我面试通过了","好耶！","庆祝");
            Expect("面试拿到 offer 了！","我也替你开心。","庆祝");
            Expect("你能陪我写代码吗","当然。","写代码");
            Expect("陪我看论文","开始吧。","读书");
            Expect("晚安","慢慢睡。","晚安");
            Expect("眯一会儿","好。","小睡");
            Expect("这件事怎么办","来分析一下。","思考");
            Expect("还记得昨天吗","我想想。","回忆");
            Expect("你真可爱","谢谢。","害羞");
            Expect("你好","早上好。","招手");
            Expect("我很开心","我也一样。","开心");
            Expect("辛苦了","[动作:送花]给你。","送花");
            Expect("陪我聊聊","给你一个抱抱。","抱抱");
            Expect("这是什么","普通回答。","");
            Expect("不要想了","我不想思考。","");
            Expect("先别抱我，挥挥手吧","挥手。","招手");

            string[] labels={"安慰","抱抱","写代码","读书","晚安","小睡","庆祝","鼓掌","思考","回忆","开心","害羞","招手","比心","伸懒腰","喝水","送花"};
            var art=new Sprites();
            var diary=new Diary();diary.Visit(DateTime.Today);
            int writes=0;
            var buddy=new Companion(diary,()=>writes++);
            buddy.Busy=true;
            buddy.D8.Theme=17;buddy.D8.Style=12;
            int points=diary.Points, talks=diary.Page.Talks, dresses=diary.Page.Outfits;
            long time=10000;
            foreach(string label in labels){
                Move move=IceMotion.ClipFor(label);
                Check(move!=Move.Idle && move!=Move.Sleep && move!=Move.HugTail,"safe move "+label);
                Expect("请回应","[动作:"+label+"]好。",label);
                Check(buddy.PreviewIceMotion(label,time) && buddy.Action==move && !buddy.Asleep,"preview "+label);
                var duration=Animation.Get(move).Duration;
                Check(buddy.Tick(time+duration/2,null,null).Row==Animation.Get(move).Row,"busy renders "+label);
                var start=IceMotion.Portrait(art,label,0);
                var middle=IceMotion.Portrait(art,label,duration/2);
                Check(start!=null && middle!=null && start!=middle,"animated portrait "+label);
                Check(IceMotion.Portrait(art,label,duration)==IceMotion.Portrait(art,"",0),"portrait at rest "+label);
                buddy.Tick(time+duration+1,null,null);
                Check(buddy.Action==Move.Idle && buddy.Busy,"finite "+label);
                time+=duration+300;
            }
            Check(writes==0 && diary.Points==points && diary.Page.Talks==talks && diary.Page.Outfits==dresses &&
                  buddy.D8.Theme==17 && buddy.D8.Style==12 && !buddy.Asleep && !buddy.Working,"no score, records, sleep, dress or writes");
            Check(!buddy.PreviewIceMotion("修改设置",time),"unknown action");
            diary.Seven.Motion=false;Check(!buddy.PreviewIceMotion("抱抱",time),"motion off");diary.Seven.Motion=true;
            diary.Snow.QuietMind=true;Check(!buddy.PreviewIceMotion("抱抱",time),"quiet mode");diary.Snow.QuietMind=false;
            diary.MutedInvites=true;Check(!buddy.PreviewIceMotion("抱抱",time),"muted");diary.MutedInvites=false;
            diary.WorkMode=1;Check(!buddy.PreviewIceMotion("抱抱",time),"working");diary.WorkMode=0;
            buddy.OnTrip=true;Check(!buddy.PreviewIceMotion("抱抱",time),"trip");buddy.OnTrip=false;
            buddy.Focus(time);Check(!buddy.PreviewIceMotion("抱抱",time),"focus");
            var sleeper=new Companion();sleeper.Play(Move.Sleep,time);
            Check(!sleeper.PreviewIceMotion("招手",time) && sleeper.Asleep,"never wake");
            Check(IceMotion.Play(null,"你好","[动作:抱抱]好。")=="","missing host");

            string folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"motion-"+Guid.NewGuid().ToString("N"));
            var desk=new Desktop(new Storage(folder)){Opacity=0,ShowInTaskbar=false,ShowActivated=false};
            try{
                desk.Ice.Loaded=true;
                desk.Ice.Apply(new LlmSettings{Endpoint="http://127.0.0.1:11434/v1/chat/completions",Model="fixture"},false,false,false);
                desk.Show();desk.UpdateLayout();
                Check(IceMotion.Play(desk,"你好","[动作:招手]你好。")=="","no active panel");
                desk.OpenExtra(107);desk.Extra.UpdateLayout();
                desk.Ice.Animate=false;
                Check(IceMotion.Play(desk,"你好","[动作:招手]你好。")=="","motion control disabled");
                desk.Ice.Animate=true;
                Check(desk.Buddy.Busy && IceMotion.Play(desk,"抱抱","[动作:抱抱]给你。")=="抱抱" &&
                    desk.Buddy.Action==Move.Cuddle && desk.Buddy.Busy,"visible action through Busy");
                ResponseTests(desk);
                desk.HideFor(15);
                Check(IceMotion.Play(desk,"抱抱","[动作:招手]你好。")=="","away");
                desk.Reveal();desk.Extra.Close();
                Check(IceMotion.Play(desk,"抱抱","[动作:招手]你好。")=="","closed panel");
            }finally{desk.Close();}
            Console.WriteLine("PASS IceMotion: {0} checks, {1} finite clips",count,labels.Length);
        }
    }
}
#endif
