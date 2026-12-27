using System;
using System.Windows;
using System.Windows.Controls;

namespace Xiaobing
{
    internal sealed partial class LinkWindow
    {
        internal bool NativePage102=true;
        void EggTabs102()
        {
            Btn(Body,"灵动彩蛋   ·   12",0,44,167,32,()=>{NativePage102=true;Page(13);},
                NativePage102?teal:"#E2F1F6",NativePage102?"#FFFFFF":navy);
            Btn(Body,"雪灵彩蛋   ·   15",174,44,167,32,()=>{NativePage102=false;Page(13);},
                !NativePage102?teal:"#E2F1F6",!NativePage102?"#FFFFFF":navy);
            At(Body,Text(fox.Book.Bond.Paused?"专属记忆已暂停，本次发现不会记录。":
                fox.TouchEnabled102?"试试不同的手势和衣服。":"开启动作和细节后可以发现灵动彩蛋。",12,sub),359,51);
        }
        void NativeCards102()
        {
            int count=0;
            for(int j=0;j<12;j++){
                int id=j;
                bool done=(fox.S100.NativeEggs&(1<<id))!=0;
                if(done)count++;
                var stack=new StackPanel();
                stack.Children.Add(Text((id+1).ToString("00")+"    "+(done?Companion.Eggs102[id]:"尚未发现"),14,done?teal:navy,true));
                var clue=Text(Companion.Clues102[id],12,sub);clue.Margin=new Thickness(0,4,0,0);
                stack.Children.Add(clue);
                Btn(Body,stack,j%3*232,86+j/3*76,223,68,()=>{
                    hint.Text=(done?Companion.Eggs102[id]:"再试一试")+"    ·    "+Tips102[id];
                },done?"#D8F4E8":"#EAF3FD",navy).Name="NativeEgg"+id;
            }
            hint.Text="灵动彩蛋    "+count+" / 12    ·    点击卡片查看触发方法。以前发现的彩蛋仍在雪灵彩蛋、心情彩蛋和灵韵手记。";
        }
        static readonly string[] Tips102={
            "开启鼠标跟随，等小冰空闲后，把指针停在前爪附近约 0.6 秒。",
            "按住额头，快速左右来回抚摸，至少换三次方向。",
            "按住下巴约 2.6 秒，尽量保持不动。",
            "交替点击左耳和右耳，连续四下。",
            "在 4 秒内轻拉围巾三次，每次只挪一点就松手。",
            "穿上冰雪王子、冰雪大魔法师或极光小王子，散步或牵手走。",
            "穿上熊猫睡衣，点一下肚皮。",
            "穿上毕业纪念或硕士毕业礼服，在 3 秒内跳两次。",
            "穿上科研助手服，按住鼻尖轻轻来回揉。",
            "穿上程序员服，进入编程或论文陪伴，回到桌面等几秒。",
            "长按前爪，带着小冰走满 5 秒再松开。",
            "在晚上 11 点到次日清晨 5 点之间，轻点一下鼻尖。"};
    }
}
