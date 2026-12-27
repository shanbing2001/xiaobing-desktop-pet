using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // These four raised-paw cells still show the two resting forepaws
        // on the floor. Take just the seated hind legs from the same atlas.
        // The paths follow the inside of each hem. In the graduation coat
        // the diploma and its ribbon stay in front of the left knee.
        readonly BitmapSource[,] raised103=new BitmapSource[pattern.Length,2];
        BitmapSource RaisedPaws103(BitmapSource painted,ClassicFit fit,int theme,bool coral)
        {
            if(fit.pose!=4)return painted;
            int dx;
            string opening;
            bool cloak;
            switch(fit.cut)
            {
                case 1:
                    cloak=true;dx=-2;
                    opening="M55,186 Q69,182 82,169 Q95,166 111,170 L134,186 V203 H55 Z";
                    break;
                case 3:
                    cloak=true;dx=1;
                    opening="M64,197 L74,186 L76,186 77,190 90,184 88,179 91,180 96,184 107,172 Q114,185 121,193 L128,193 V203 H64 Z";
                    break;
                case 6:
                    cloak=false;dx=-4;
                    opening="M56,181 Q61,171 69,168 L84,161 Q93,171 102,162 Q123,166 128,179 L128,203 H56 Z";
                    break;
                case 8:
                    cloak=true;dx=4;
                    opening="M58,193 Q68,184 69,176 L81,180 87,166 Q101,161 122,167 L127,176 133,192 V203 H58 Z";
                    break;
                default:return painted;
            }
            int variant=coral?1:0;
            var cached=raised103[theme,variant];
            if(cached!=null)return cached;
            // Both donors have neutral white fur. Their original colouring
            // stays independent of the selected dye and accessory settings.
            var legs=this[cloak?new Frame(106,3):new Frame(103,4)];
            var pixels=(byte[])ReadFabric(painted).Clone();
            var donor=ReadFabric(legs);
            var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen())
                dc.DrawGeometry(Brushes.White,null,Geometry.Parse(opening));
            var mask=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
            mask.Render(visual);
            var area=new int[W*H];mask.CopyPixels(area,W*4,0);
            const int full=9*255;
            for(int y=158;y<205;y++)for(int x=52;x<=135;x++){
                // Feather the join inside the coat. At the ground replace
                // alpha too, leaving no footprint from the old silhouette.
                int p=y*W+x;
                int w=0;
                for(int yy=p-W;yy<=p+W;yy+=W)
                    for(int xx=yy-1;xx<=yy+1;xx++)w+=area[xx]&255;
                if(w==0)continue;
                int k=p*4,q=(p-dx)*4;
                // At the wide left opening of the lab coat, mirror the
                // clean right leg to avoid picking up a strip of cape.
                if(fit.cut==1){
                    int edge=x<95?193-x:x-dx;
                    q=(y*W+edge-Math.Max(0,(edge-119)/3))*4;
                }
                int a=(full-w)*pixels[k+3],b=w*donor[q+3],sum=a+b;
                if(sum>0)for(int n=0;n<3;n++)
                    pixels[k+n]=(byte)((pixels[k+n]*a+donor[q+n]*b+sum/2)/sum);
                pixels[k+3]=(byte)((sum+full/2)/full);
            }
            var result=BitmapSource.Create(W,H,96,96,PixelFormats.Bgra32,null,pixels,W*4);
            result.Freeze();return raised103[theme,variant]=result;
        }
    }
}
