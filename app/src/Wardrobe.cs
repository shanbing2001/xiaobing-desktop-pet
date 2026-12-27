using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        BitmapSource[] clothes;
        BitmapSource basket;
        internal static readonly string[] ClothesNames={"莓果蝴蝶结","星星贝雷帽","圆框眼镜","珊瑚红围巾","焦糖小包","流星发夹","樱花发饰","探险背包"};
        internal BitmapSource Basket
        {
            get{return basket??(basket=Regions("Nest.png",new Int32Rect(39,185,1438,739))[0]);}
        }
        internal BitmapSource[] Clothes
        {
            get
            {
                if(clothes==null)
                {
                    var parts=Regions("Wardrobe.png",
                        new Int32Rect(21,241,331,255),new Int32Rect(371,216,372,255),
                        new Int32Rect(764,273,375,168),new Int32Rect(1141,196,339,339),
                        new Int32Rect(1524,183,274,330),new Int32Rect(1842,258,309,194));
                    Array.Resize(ref parts,8);
                    parts[6]=Toys[2];parts[7]=Toys[3];clothes=parts;
                }
                return clothes;
            }
        }
        const int LookLimit=160;
        readonly Dictionary<long,ImageSource> looks=new Dictionary<long,ImageSource>(LookLimit);
        readonly Queue<long> lookOrder=new Queue<long>(LookLimit);

        internal static int ToggleItem(int current,int i)
        {
            int bit=1<<i;
            if((current&bit)!=0) return current&~bit;
            if((bit&99)!=0) current &= ~99;
            if((bit&144)!=0) current &= ~144;
            return current|bit;
        }
        static readonly int[] X={87,95,107,115,116,108,102,96,88,74,66,58,55,57,63,71};
        static readonly int[] Y={70,70,73,77,86,100,109,116,118,116,110,101,92,83,74,72};
        static readonly int[] Tilt={-4,-6,-8,-9,-5,2,2,1,0,-3,-4,-5,-4,-2,1,1};
        static readonly int[] Span={70,69,65,58,51,60,65,68,69,68,63,58,48,57,62,68};
        void Pin(DrawingContext dc,int i,double cx,double cy,double width,double height,double degrees)
        {
            dc.PushTransform(new RotateTransform(degrees,cx,cy));
            dc.DrawImage(Clothes[i],new Rect(cx-width/2,cy-height/2,width,height));
            dc.Pop();
        }
        internal ImageSource Style(Frame f,int wear,bool bed,bool moon=false)
        {
            return ClassicCompose(f,0,0,wear,0,bed,moon,false);
        }
    }
}