using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // A positive value is the near foot's forward reach. Give the
        // opposite wrist a small lag as the heel takes the load.
        internal static double WristPulse105(double beat,int theme)
        {
            int cut=ClassicCut(theme);
            double lag=cut==3?.25:cut==4?.21:cut==7?.28:.16;
            double u=Math.Cos(beat*Math.PI/8-lag);
            // Round off reversals at the ends of the arc. The interaction
            // mask and the sleeve itself share this exact trajectory.
            return u*(1.14-.14*u*u)*OutfitScore104.Swing(theme);
        }
        internal sealed partial class ClassicFit
        {
            // The lab coat, gown and pyjamas hide one arm under a scarf.
            // The spacesuit instead hides the far glove behind the helmet.
            // The laptop drawing already has two hands and the three short
            // capes have four separate contacts in Footfall103.
            sealed class Cuff105
            {
                internal readonly Geometry outline,opening;
                internal readonly double x,y,px,py,scale,rest,arc;
                internal readonly Point palm;
                internal Cuff105(double x,double y,double px,double py,double scale,double rest,double arc,
                    int u,int v,string contour,string gap)
                {
                    this.x=x;this.y=y;this.px=px;this.py=py;this.scale=scale;
                    this.rest=rest;this.arc=arc;palm=new Point(u,v);
                    outline=Piece(contour);if(gap!=null)opening=Piece(gap);
                }
                internal Matrix Placement(double pulse)
                {
                    var m=Matrix.Identity;
                    m.Translate(-x,-y);
                    m.Scale(-scale,scale);
                    m.Rotate(rest+arc*pulse);
                    m.Translate(px,py);
                    return m;
                }
            }
            static readonly Cuff105[] side105={
                null,
                new Cuff105(136,142,81,138,.92,-40,16,151,164,
                    "M134,146 Q138,143 140,135 Q144,132 147,136 L174,143 V179 H136 L133,169 Q132,158 134,146Z",
                    "M48,134 Q62,134 79,156 Q90,150 105,130 H116 V191 H42Z"),
                null,
                new Cuff105(136,152,77,158,.80,-110,3,151,174,
                    "M125,169 Q136,151 146,144 L168,160 V189 H137 L124,173Z",
                    "M50,146 H87 Q94,153 101,155 L119,167 V186 H50Z"),
                new Cuff105(141,150,85,148,.95,-34,17,153,169,
                    "M131,170 Q136,159 143,152 Q150,147 154,149 L168,156 V183 H145 L131,175Z",
                    "M55,149 Q76,144 96,168 L117,141 V193 H50Z"),
                null,null,
                new Cuff105(113,158,138,143,.78,-34,-16,108,190,
                    "M96,194 Q95,177 106,154 L110,148 Q118,144 122,158 Q125,167 119,186 Q122,196 116,198 Q105,202 98,197Z",null)
            };
            sealed class Strip105
            {
                internal Rect bounds;
                internal BitmapSource hand,shadow;
            }
            static readonly System.Runtime.CompilerServices.ConditionalWeakTable<BitmapSource,Strip105>
                wrists105=new System.Runtime.CompilerServices.ConditionalWeakTable<BitmapSource,Strip105>();
            static Strip105 Trim105(BitmapSource fabric,Cuff105 piece)
            {
                Strip105 strip;
                if(wrists105.TryGetValue(fabric,out strip))return strip;
                var rgb=fabric.Format==PixelFormats.Bgra32?fabric:
                    new FormatConvertedBitmap(fabric,PixelFormats.Bgra32,null,0);
                strip=new Strip105();
                strip.hand=Cut104(rgb,piece.outline,out strip.bounds);
                int w=strip.hand.PixelWidth,h=strip.hand.PixelHeight;
                int[] raw=new int[w*h],cast=new int[w*h];
                strip.hand.CopyPixels(raw,w*4,0);
                for(int y=1;y<h-1;y++)for(int x=1;x<w-1;x++){
                    int n=0,k=y*w+x;
                    for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)
                        n+=(int)((uint)raw[k+i*w+j]>>24);
                    cast[k]=(n/38)<<24|0x0015274C;
                }
                strip.shadow=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,cast,w*4);
                strip.shadow.Freeze();
                wrists105.Add(fabric,strip);return strip;
            }
            internal void StrideSleeve105(DrawingContext d,BitmapSource fabric,int theme,double beat,int fold=0)
            {
                if(cut>=side105.Length || side105[cut]==null)return;
                var piece=side105[cut];
                var strip=Trim105(fabric,piece);
                var t=new MatrixTransform(piece.Placement(WristPulse105(beat,theme)*(1-fold*.115)));
                if(piece.opening!=null)d.PushClip(piece.opening);
                if(cut!=7){
                    d.PushTransform(new TranslateTransform(1.2,1.3));
                    d.PushTransform(t);d.DrawImage(strip.shadow,strip.bounds);d.Pop();d.Pop();
                }
                d.PushTransform(t);
                d.DrawImage(strip.hand,strip.bounds);d.Pop();
                if(piece.opening!=null)d.Pop();
            }
            internal bool SidePad105(int theme,int phase,double x,double y)
            {
                if(cut==2)return x>71 && x<95 && y>=146 && y<167;
                if(cut==7 && x>105 && x<127 && y>=153 && y<174)return true;
                if(cut>=side105.Length || side105[cut]==null)return false;
                var piece=side105[cut];
                var p=piece.Placement(phase<0?0:WristPulse105(phase,theme)).Transform(piece.palm);
                return (x-p.X)*(x-p.X)+(y-p.Y)*(y-p.Y)<14*14;
            }
        }
    }
}
