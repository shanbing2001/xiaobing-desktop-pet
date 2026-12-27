using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal sealed partial class Companion
    {
        internal static readonly string[] Wardrobe8={"经典小冰","科研助手","程序员","毕业纪念","熊猫睡衣","草莓甜心","星月魔法师","太空旅行家","冰雪王子",
            "免疫学小博士","IMMUGATE 研究员","猫咪连帽睡衣","小恐龙睡衣","樱花和服","毛绒小熊","咖啡店店员","银河守护者",
            "生物信息学家","AI 工程师","硕士毕业礼服","软萌兔兔","赤狐伙伴","南极企鹅",
            "东方小神龙","冰雪大魔法师","皇家小骑士","森林探险家","面包小师傅","极光小王子"};
        internal Frame Costumed(Frame f)
        {
            return SuitFrame(f,D8.Theme);
        }
        internal static Frame SuitFrame(Frame f,int suit)
        {
            suit=Sprites.ClassicCut(suit);if(suit==0)return f;
            int c=f.Column,pose=0;
            // Keep the pose choice separate from the original action, timing and props.
            if(f.Row>=99)pose=c;
            else switch(f.Row)
            {
                case 1:case 2:case 71:case 87:pose=1;break;
                case 3:pose=c==0?0:4;break;
                case 4:pose=c==1?2:c==2||c==3?4:0;break;
                case 6:case 14:case 67:case 73:case 86:case 93:pose=c==0?0:4;break;
                case 11:case 65:case 66:case 79:case 82:case 83:case 84:pose=2;break;
                case 12:pose=3;break;
                case 13:case 16:case 43:case 96:pose=c>=3?5:2;break;
                case 15:case 22:case 26:case 49:case 85:pose=c==0?0:2;break;
                case 18:case 75:case 97:pose=4;break;
                case 19:case 20:case 21:case 57:pose=c>=2 && c<=4?2:0;break;
                case 23:case 25:pose=c>=4?2:0;break;
                case 24:pose=4;break;
                case 34:case 48:case 51:pose=c>=3?5:0;break;
                case 35:pose=c>=3?4:0;break;
                case 36:pose=c>=3?1:0;break;
                case 37:pose=c>=3?4:2;break;
                case 39:pose=c<3?5:0;break;
                case 40:pose=c>=3?2:0;break;
                case 42:pose=c>=3?4:0;break;
                case 44:case 47:case 55:pose=c>=3?2:0;break;
                case 45:pose=c==5?4:0;break;
                case 60:case 61:pose=5;break;
                case 68:case 78:case 88:case 98:pose=c<3?1:0;break;
                case 90:pose=c<3?5:0;break;
                case 91:pose=c==4?2:0;break;
            }
            return new Frame(98+suit,pose);
        }
        internal void Outfit8(int theme,int style)
        {
            if(theme<0 || theme>=Wardrobe8.Length || style<0 || style>1023)return;
            if(D8.Theme==theme && D8.Style==style && Book.Seven.Suit==0 && Book.Wear==0)return;
            if(theme==0 && style==0){Outfit(0);return;}
            RecordLook102(theme,style);
            D8.Theme=theme;D8.Style=style;
            Book.Wear=0;Book.Seven.Suit=0;Book.Page.Outfits++;Wear95(theme);Save();
        }
    }
    internal sealed partial class Sprites
    {
        readonly WeakReference[] places=new WeakReference[6];
        internal BitmapSource Place8(int zone)
        {
            var image=places[zone]==null?null:places[zone].Target as BitmapSource;
            if(image==null){image=Decode("room"+zone+".png");places[zone]=new WeakReference(image);}
            return image;
        }
        internal ImageSource DawnLook(Frame f,Companion b,bool bed,long clock=-1)
        {
            return ClassicLook(f,b.D8.Theme,b.D8.Style,b.Book.Wear,b.Worn+1,bed,b.Book.MoonBed,
                               b.D8.Details && b.Book.Seven.Motion?clock:-1);
        }
        static SolidColorBrush Dye(string c){return (SolidColorBrush)new BrushConverter().ConvertFromString(c);}
        internal ImageSource Ensemble(Frame f,int style,bool reverse=false,bool bed=false,bool moon=false)
        {
            return ClassicCompose(f,0,style,0,0,bed,moon,reverse);
        }
    }
    internal sealed partial class PetView
    {
        long easeAt;
        double lookV,trailing;
        internal void Secondary(Frame f,double dir,long t,bool smooth)
        {

            double dt=Math.Min(42,Math.Max(1,t-easeAt))*.001;easeAt=t;
            if(!smooth){trailing=lookV=0;return;}
            lookV+=((dir-trailing)*100-18*lookV)*dt;
            trailing+=lookV*dt;
        }
    }
}
