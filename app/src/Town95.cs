using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal static class Town95
    {
        internal static readonly string[] Choices={
            "偷奶油|揉面团|烤饼干","翻一页|做笔记|趴书睡","吹泡泡|甩甩水|裹浴巾",
            "追蝴蝶|闻闻花|躺草坪","留脚印|戴雪帽|滑雪板","热可可|钻睡袋|望星星"
        };
        internal static readonly Move[] Moves={
            Move.Cream, Move.Bake, Move.Present, Move.Read, Move.Draw, Move.Sleep,
            Move.Sniff,Move.Wiggle,Move.Teddy,Move.Right,Move.Sniff,Move.Belly,
            Move.Right,Move.Winter,Move.Scarf,Move.Milk,Move.Quilt,Move.Watch
        };
        internal static readonly string[] Say={
            "就尝一小口……诶，鼻尖上也有？","左爪一下，右爪一下，面团变软啦。","叮！小爪饼干出炉，第一块给你。",
            "风把书页翻到了有星星的那一章。","把今天的灵感，写在这一页。","这本书软乎乎的……让小冰睡一小会儿。",
            "看！大泡泡里还有一颗小泡泡。","三、二、一，快躲开，小冰要甩水啦！","裹紧小浴巾，暖和多啦。",
            "它停在花丛里了，咱们轻轻过去。","这朵花闻起来，像早晨的第一缕阳光。","一起躺在草地上，看云朵慢慢走吧。",
            "一左一右，这排小脚印是我留的。","雪人堆好啦。再戴上帽子，就不会冷了。","弯弯膝盖，跟着雪坡一起转弯！",
            "两只爪爪捧着，等可可凉一点。","睡袋的拉链拉好啦，晚安。","嘘，星星好像在朝我们眨眼睛。"
        };
        internal static bool IsScientist(int theme){return theme==1 || theme==9 || theme==10 || theme==17;}
        internal static int Part(Point p){return p.X<180?0:p.X<360?1:2;}
        internal static int Index(int zone,int task){return task>=6?30+task:zone*3+task%3+(task<3?0:18);}
        internal static double Smooth(double v){v=Desktop.Clamp(v,0,1);return v*v*(3-2*v);}
        internal static void Pose(DrawingContext d,int id,long t,double u,double a,double fade,double scale,
            ref Frame f,ref double x,ref double y,ref double tilt,ref double rise,ref double gx,ref double gy)
        {

            d.PushOpacity(fade);
            switch(id){
                case 18:gx=.34;gy=.7;tilt=a*(5*Math.Sin(3*u)-4);break;
                case 19:f=Animation.At(Move.Code,t);tilt=3*a*Math.Sin(9*u);break;
                case 20:f=Animation.At(u<1.1?Move.Read:Move.Present,t);gy=.47;break;
                case 21:case 22:f=Animation.At(Move.Read,t);gy=.68;break;
                case 23:case 34:
                    f=u<1?Animation.At(Move.Yawn,t):new Frame(13,4);
                    tilt=-6*a*Smooth((u-.5)/.9);break;
                case 24:
                    gx=.37;gy=-.05;
                    break;
                case 25:
                    tilt=a*(9*Math.Sin(18*u)+4*Math.Sin(7*u));
                    break;
                case 26:tilt=a*4*Math.Sin(3.9*u);break;
                case 27:
                    gy=-.52;

                    break;
                case 28:gx=-.4;gy=.48;tilt=-5*a;break;
                case 29:

                    f=u<.85?Animation.At(Move.Stretch,t):Animation.At(Move.Belly,t-850);
                    break;
                case 31:
                    gx=.75;gy=.52;tilt=5*a;
                    if(u>2.78)f=Animation.At(Move.Wave,t-2780);break;
                case 32:
                    x+=a*135*Math.Sin(1.8*u);
                    y-=a*(9+9*Math.Cos(3.6*u));
                    tilt=a*6*Math.Cos(1.8*u);gx=Math.Cos(1.8*u);gy=.27;
                    break;
                case 33:tilt=-3*a;break;
                case 35:case 37:
                    gx=.54*Math.Cos(u*1.75);gy=-.91;tilt=3*Math.Sin(u*1.52)*a;
                    break;
                case 36:
                    if(u>1){f=Animation.At(Move.Present,t);gx=.25;gy=-.23;}
                    break;
            }
            d.Pop();
        }
    }
}
