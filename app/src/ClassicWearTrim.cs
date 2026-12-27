using System;
using System.Windows;
using System.Windows.Media;
namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        void ClassicTrim(DrawingContext d,Frame f,ClassicFit a,int style,int wear,int neck,int pendant,int theme)
        {
            int hat=style&3,spec=style>>4&3,bag=style>>6&3;
            if(a.sleep || a.tucked)return;
            if(!a.tucked && (bag!=0 || (wear&144)!=0))DrawPack108(d,f,a,bag,wear,theme);
            if((wear&8)!=0)neck=1;
            if((!a.hideNeck || f.Row==98) && f.Row!=47)
            {
                double cx=a.cx,cy=a.cy;
                // When the fox brakes, the eyes pass through the old pendant search
                // window. Use the painted pendant instead of the blue iris there.
                if(f.Row==98){cx=brake108[f.Column,4];cy=brake108[f.Column,5];}
                else if(a.cut==0 && cy-a.y<23){neck=0;pendant=0;}
                double factor=a.cut==0?(a.side?.78:1):a.side?.72:a.cut==2 || a.cut==3 || a.pose==4?.81:.91;
                if(neck>=2){
                    double w=53*factor,h=38*factor;
                    double knot=cy-(pendant!=0?neck==2?2:6:0);
                    double ribbon=a.cut>0 && a.side?.64:.46;
                    d.PushTransform(new RotateTransform(a.angle*.38+a.scarf*ribbon,cx,knot-3));
                    if(neck==2)d.DrawImage(Trim(4),new Rect(cx-w*.50,knot-h*.64,w,h));
                    else Pin(d,0,cx,knot,34*factor,25*factor,0);
                    d.Pop();
                }
                if(pendant!=0){
                    // The knot is sewn to the collar. The bell and the
                    // shorter charms hang at different distances below it.
                    double chain=a.cut>0 && a.side?(pendant==2?10:7):8;
                    d.PushTransform(new RotateTransform(a.drop,cx,cy-chain));
                    double low=a.cut==0?5:a.cut==2?1.3:4;
                    double scale=a.cut==0?(a.side?.87:1):a.cut==2?.8:a.side?.82:neck>=2?.89:1;
                    ClassicEmbroidery.Pendant(d,cx,cy+(neck>=2?low:0),pendant,scale);
                    d.Pop();
                }
            }
            if(!a.hideCap)Crown108(d,f,a,theme,hat,wear);
            bool show=f.Row==47?f.Column==0 || f.Column==5:!a.hideEyes;
            if(show && (spec!=0 || (wear&4)!=0))
                Frames108(d,f,a,spec,(wear&4)!=0);
        }
    }
}
