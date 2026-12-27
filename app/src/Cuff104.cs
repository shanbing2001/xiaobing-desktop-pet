using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        internal sealed partial class ClassicFit
        {
            sealed class Pair104
            {
                internal BitmapSource left,right;
                internal Rect boxL,boxR;
            }
            // The atlas may be dropped by the wardrobe cache. Neither the
            // clipped sleeve nor the two small masks hold on to the atlas.
            static readonly System.Runtime.CompilerServices.ConditionalWeakTable<BitmapSource,Pair104>
                arms104=new System.Runtime.CompilerServices.ConditionalWeakTable<BitmapSource,Pair104>();
            static Pair104 Forearms104(BitmapSource art,Sleeve sleeve)
            {
                Pair104 arms;
                if(arms104.TryGetValue(art,out arms))return arms;
                arms=new Pair104();
                BitmapSource rgb=art;
                if(art.Format!=PixelFormats.Bgra32)rgb=new FormatConvertedBitmap(art,PixelFormats.Bgra32,null,0);
                arms.left=Cut104(rgb,sleeve.left,out arms.boxL);
                arms.right=Cut104(rgb,sleeve.right,out arms.boxR);
                arms104.Add(art,arms);return arms;
            }
            static BitmapSource Cut104(BitmapSource art,Geometry path,out Rect box)
            {
                var bounds=path.Bounds;
                int x=(int)bounds.Left-2,y=(int)bounds.Top-2;
                int w=(int)Math.Ceiling(bounds.Right)-x+2,h=(int)Math.Ceiling(bounds.Bottom)-y+2;
                box=new Rect(x,y,w,h);
                var visual=new DrawingVisual();
                using(var dc=visual.RenderOpen()){
                    dc.PushTransform(new TranslateTransform(-x,-y));
                    dc.DrawGeometry(Brushes.White,null,path);
                    dc.Pop();
                }
                var mask=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
                mask.Render(visual);
                var bits=new int[w*h];mask.CopyPixels(bits,w*4,0);
                var data=new byte[w*h*4];
                art.CopyPixels(new Int32Rect(x,y,w,h),data,w*4,0);
                // Taper coverage over one pixel along the join.
                const int maximum=5*255*255;
                for(int k=0;k<bits.Length;k++){
                    int i=k*4+3;
                    if(data[i]==0)continue;
                    int a=bits[k]&255;
                    if(a==0){data[i]=0;continue;}
                    int edge=(bits[k-1]&255)+(bits[k+1]&255)+(bits[k+w]&255)+(bits[k-w]&255);
                    data[i]=(byte)((data[i]*a*(edge+255)+maximum/2)/maximum);
                }
                var layer=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,data,w*4);
                layer.Freeze();return layer;
            }
            static readonly int[] neighbours104={-W-1,-W,-W+1,-1,1,W-1,W,W+1};

            // Only the narrow area under a moving sleeve is revealed. Extend
            // nearby cloth, cheek and tail colours into it in successive rings
            // from the fixed art. Alpha follows the traced body silhouette.
            static void ShoulderLining104(byte[] pixels,Sleeve sleeve)
            {
                if(sleeve.cover==null){
                    sleeve.cover=Cover102(sleeve.left,sleeve.right);
                    var visual=new DrawingVisual();
                    using(var dc=visual.RenderOpen())dc.DrawGeometry(Brushes.White,null,sleeve.shoulders);
                    var mask=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
                    mask.Render(visual);
                    var bits=new int[W*H];mask.CopyPixels(bits,W*4,0);
                    sleeve.fill=new byte[bits.Length];
                    for(int p=0;p<bits.Length;p++){
                        sleeve.fill[p]=(byte)(bits[p]&255);
                        if(sleeve.fill[p]!=0 && sleeve.cover[p]!=0)sleeve.fillCount++;
                    }
                }
                byte[] cover=sleeve.cover,fill=sleeve.fill;
                var queue=new int[sleeve.fillCount];
                var opacity=new byte[W*H];
                int end=0;
                for(int p=0;p<cover.Length;p++)if(cover[p]!=0){
                    opacity[p]=pixels[p*4+3];pixels[p*4+3]=0;
                    if(fill[p]==0)continue;
                    foreach(int step in neighbours104){
                        int q=p+step;
                        if(cover[q]==0 && pixels[q*4+3]>170){
                            queue[end++]=p;pixels[p*4+3]=1;break;
                        }
                    }
                }
                for(int i=0;i<end;i++){
                    int p=queue[i],j=p*4,r=0,g=0,b=0,n=0;
                    foreach(int step in neighbours104){
                        int q=p+step,k=q*4;
                        if(pixels[k+3]>170){
                            b+=pixels[k];g+=pixels[k+1];r+=pixels[k+2];n++;
                        }else if(cover[q]!=0 && fill[q]!=0 && pixels[k+3]==0){
                            queue[end++]=q;pixels[k+3]=1;
                        }
                    }
                    if(n==0)continue;
                    pixels[j]=(byte)((b+n/2)/n);
                    pixels[j+1]=(byte)((g+n/2)/n);
                    pixels[j+2]=(byte)((r+n/2)/n);
                    pixels[j+3]=255;
                }
                // Relax ring boundaries to prevent streaks appearing when
                // the paw reaches the top or the bottom of the arc.
                for(int pass=0;pass<4;pass++)for(int i=0;i<end;i++){
                    int p=queue[pass%2==0?i:end-1-i],j=p*4;
                    int r=0,g=0,b=0,n=0;
                    foreach(int step in neighbours104){
                        int k=(p+step)*4;
                        if(pixels[k+3]<171)continue;
                        b+=pixels[k];g+=pixels[k+1];r+=pixels[k+2];n++;
                    }
                    if(n==0)continue;
                    pixels[j]=(byte)((b+n/2)/n);
                    pixels[j+1]=(byte)((g+n/2)/n);
                    pixels[j+2]=(byte)((r+n/2)/n);
                }
                for(int i=0;i<end;i++){
                    int p=queue[i];pixels[p*4+3]=Math.Min(fill[p],opacity[p]);
                }
            }
        }
    }
}
