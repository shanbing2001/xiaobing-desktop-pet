using System;
namespace Xiaobing
{
    internal sealed partial class Companion
    {
        internal int topic8,round8;
        internal string Say8(string message,long t)
        {
            var msg=message.Trim();
            Move act=Move.Wave;string answer;
            if(msg.Contains("晚安")||msg.Contains("睡觉")){topic8=1;act=Move.Night;answer="枕头摆好啦，明天见。";}
            else if(msg.Contains("抱") || msg.Contains("累") || msg.Contains("难过") || msg.Contains("不开心"))
            {topic8=2;act=Move.Cuddle;answer=Pick(act,"先抱一会儿，你慢慢说。","围巾分你一半，我在听。","辛苦啦，要一起歇一下吗？");}
            else if(msg.Contains("代码")||msg.Contains("实验")||msg.Contains("论文")||msg.Contains("学习"))
            {topic8=3;act=Move.Read;answer="先挑一件最小的事，我们一起做。";}
            else if(msg.Contains("玩")||msg.Contains("开心")){topic8=4;act=Move.Offer;answer="给你一只爪爪，一起去散步？";}
            else if(msg.Contains("想你")||msg.Contains("喜欢")){topic8=5;act=Move.PlushHeart;answer="这颗心心，一直给你留着呢。";}
            else if(msg.Contains("好呀")||msg.Contains("继续")||msg.Contains("嗯")||msg.Contains("然后"))
            {answer=new[]{"那就靠近一点吧。","轻轻闭上眼睛吧。","不着急，我陪你坐一会儿。","先写第一行，写完叫我。","我把毛线球带上！","再给你一个抱抱。"}[topic8];act=topic8==4?Move.Fetch:topic8==3?Move.Code:Move.Cuddle;}
            else {answer=Pick(Move.Think,"嗯，我在听呢。","要不要和我说说今天的事？","我把耳朵竖起来了。","我听着呢，慢慢说。","给你留了一个软垫。");act=Move.Think;}
            round8++;Contact(t);Begin(act,t);Say(answer,t,3800,false);Book.Page.Talks++;Save();return answer;
        }
    }
    internal sealed partial class Desktop{internal string Answer8(string input){return buddy.Say8(input,Now);}}
}
