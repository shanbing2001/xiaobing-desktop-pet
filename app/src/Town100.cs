using System;
using System.Windows;
using System.Windows.Media;
namespace Xiaobing
{
    internal static class Town100
    {
        internal static readonly string[] Choices={"观察显微镜|细胞图谱|写研究报告","敲代码|调试程序|喝咖啡","追花瓣|收集花朵|荡秋千","捡贝壳|堆沙堡|踩浪花","看窗外|检票|旅行拍照","踩云朵|追星星|抱月亮"};
        internal static readonly Move[] Clips={Move.Sniff,Move.Present,Move.Read,Move.Code,Move.Code,Move.Milk,Move.Right,Move.Present,Move.Hold,Move.Present,Move.Read,Move.Right,Move.Watch,Move.Present,Move.Camera,Move.Right,Move.Right,Move.Present};
        internal static readonly string[] Lines={
            "悄悄转动旋钮，圆圆的细胞变清楚了。","一个小点，一颗小星星。","今天的观察，已经画在报告里了。",
            "哒哒哒，爪子也能敲键盘！","找到啦，原来漏了个小括号。","让我闻一闻这杯咖啡。",
            "差一点点，接住下一片！","把春天装满小篮子。","荡得高一点，就能碰到花枝啦。",
            "耳朵贴过来，听听海的声音。","再插上一面小旗子。","凉凉的浪花追上我的脚趾啦！",
            "山和树都在往后跑。","咔嗒，一张开往森林深处的车票。","笑一笑，把沿途的山色一起拍下来吧。",
            "云朵像松软的棉花糖。","等一下，小星星！","嘘，月亮也要睡觉啦。"};
        internal static readonly string[] Routes={
            "小冰来做点心了，先揉面，再烤一盘饼干。","小冰从门口走进来，准备挑一本书慢慢读。","洗个泡泡澡，甩甩水，再裹上小浴巾。","小冰发现了一只蝴蝶，跟过去看看吧。","去山脚留一排小脚印，再给雪人戴上帽子。","小冰捧着热可可，等第一颗星星亮起来。",
            "小冰走进实验室，观察细胞，画下今天的图谱。","小冰来到工作台，先写几行代码，再检查一遍。","穿过花树，拾起几片花瓣，坐上秋千。","小冰沿沙滩捡贝壳，准备堆一座小城堡。","检过车票，找个靠窗的位子看风景。","小冰准备沿着云朵，走到月亮身边。"};
        static readonly int[,] trips={{19,20},{21,23},{25,26},{27,29},{30,31},{33,35},{40,41},{43,44},{47,48},{49,50},{53,52},{55,57}};
        static readonly Move[] legacy={Move.Cream,Move.Code,Move.Present,Move.Read,Move.Read,Move.Sleep,Move.Sniff,Move.Wiggle,Move.Teddy,Move.Right,Move.Sniff,Move.Belly,Move.Right,Move.Winter,Move.Scarf,Move.Milk,Move.Sleep,Move.Watch};
        // Route clips have independent clocks. Start the return pose at the
        // end of each clip rather than cutting from the middle of its loop.
        internal static Move Route(DrawingContext d,int zone,int lap,bool calm,bool dress,
            ref TownStep105 step,ref int id,ref double u,ref double phase)
        {
            if(u<2.4)step=TownStep105.Enter(lap,u,calm,zone==1);
            if(zone==1){
                double chair=Town95.Smooth((u-1.18)/.45)*Town95.Smooth((15.1-u)/.55);
                TownProps.Chair100(d,270,283,chair);
                double sit=Town95.Smooth((u-1.76)/.5)*Town95.Smooth((14.9-u)/.52);
                step.Y-=sit*27;
                if(u<1.75)return Move.Idle;
                if(u<2.4){
                    u-=1.75;phase=.65;
                    step.Y-=(calm?6:21)*Math.Pow(Math.Sin(Math.PI*u/phase),2);
                    return Move.Idle;
                }
                if(u<3.55){u-=2.4;phase=1.15;return Move.Wave;}
                if(u<6.45){id=21;u-=3.55;phase=2.9;}
                else if(u<9.3){id=22;u-=6.45;phase=2.85;}
                else if(u<10.6){u-=9.3;phase=1.3;return Move.Yawn;}
                else if(u<14.2){id=23;u-=10.6;phase=3.6;}
                else{
                    u-=14.2;phase=1.8;
                    step.Y-=(calm?4:13)*Math.Pow(Math.Sin(Math.PI*Desktop.Clamp((u-.16)/.58,0,1)),2);
                    return Move.Stretch;
                }
            }else{
                if(u<2.4)return Move.Idle;
                double end=dress?12.64:13.6;
                if(u>=end){u-=end;phase=16-end;return dress?Move.Dress:Move.Stretch;}
                int second=u>=8?1:0;
                id=trips[zone,second];u-=second==0?2.4:8;phase=second==0?5.6:end-8;
                if(lap%2==0 && id>=40 && second==1){
                    // Offer the missing third activity, even in rooms where
                    // the last button is already on the first itinerary.
                    int first=40+(zone-6)*3;
                    id=first+3-(trips[zone,0]-first)-(trips[zone,1]-first);
                }
            }
            return id>=40?Clips[id-40]:legacy[id-18];
        }
        internal static void Motion(DrawingContext d,int id,double u,double a,double fade,ref double x,ref double y,
            ref double tilt,ref double rise,ref double gx,ref double gy)
        {
            double t=u*2.3;
            switch(id){
                case 40:gx=-1;gy=.3;tilt=-5*a;break;
                case 41:case 42:case 43:case 44:case 58:gy=.48;break;
                case 46:case 51:case 55:case 56:
                    gy=id==51?.7:-.79;
                    if(id==55)rise=a*24*Math.Pow(Math.Sin(2*t),2);
                    break;
                case 48:
                    double sway=a*94*Math.Sin(t);
                    x+=sway;y-=a*14+255-Math.Sqrt(255*255-sway*sway);tilt=6*a*Math.Sin(t);
                    TownProps.Swing100(d,x,y-7,fade);break;
                case 50:gx=.85;tilt=4*a;break;
                case 52:gx=.7*Math.Cos(t*.65);gy=-.56;break;
                case 54:tilt=4*a;break;
                case 57:tilt=-6*a;break;
            }
        }
    }
}
