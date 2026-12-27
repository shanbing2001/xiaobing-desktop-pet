using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Globalization;
namespace Xiaobing {
    // Exhaustive, offscreen scan of the studio timeline. No user settings
    // are loaded. Set FOX_WEAR_SCAN to "1-28" or a smaller range.
    static class CostumeAudit104 {
        const int W=192,H=208;
        static int[] pixels=new int[W*H];
        static RenderTargetBitmap tmp;
        static int[] Read(ImageSource image){
            var raster=image as BitmapSource;
            if(raster==null){
                var v=new DrawingVisual();
                using(var d=v.RenderOpen()) d.DrawImage(image,new Rect(0,0,W,H));
                if(tmp==null)tmp=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
                else tmp.Clear();
                tmp.Render(v);raster=tmp;
            }
            raster.CopyPixels(pixels,W*4,0);return pixels;
        }
        static int[] seen=new int[W*H],stack=new int[W*H];static int serial;
        // Largest separate patch. Floating stars and deliberate effects
        // are retained in the log instead of treated as broken anatomy.
        static int Islands(int[] a){
            int first=0,next=0;
            serial++;
            for(int p=0;p<a.Length;p++){
                if(seen[p]==serial || (uint)a[p]>>24<83)continue;
                stack[0]=p;seen[p]=serial;int tail=1;
                for(int i=0;i<tail;i++){
                    int u=stack[i],x=u%W;
                    if(x>0)Push(a,u-1,ref tail);
                    if(x<W-1)Push(a,u+1,ref tail);
                    if(u>=W)Push(a,u-W,ref tail);
                    if(u<W*(H-1))Push(a,u+W,ref tail);
                }
                if(tail>first){next=first;first=tail;}else if(tail>next)next=tail;
            }
            return next;
        }
        static void Push(int[] a,int p,ref int tail){
            if(seen[p]!=serial && (uint)a[p]>>24>=83){seen[p]=serial;stack[tail++]=p;}
        }
        internal static void Png(DrawingVisual v,int w,int h,string path){
            var b=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);b.Render(v);
            var z=new PngBitmapEncoder();z.Frames.Add(BitmapFrame.Create(b));
            using(var file=File.Create(path))z.Save(file);
        }
        static void Atlas(Sprites art,int t,string path){
            var clips=new DrawingVisual();
            using(var d=clips.RenderOpen()){
                d.DrawRectangle(PlayArt.Ink("#E7F0F7"),null,new Rect(0,0,W*8,H*6));
                for(int i=0;i<48;i++){
                    var v=art.NativePreview(Move.Dress,i,t,0);
                    d.DrawImage(v,new Rect(i%8*W,i/8*H,W,H));
                }
            }
            Png(clips,W*8,H*6,path+".png");
        }
        static void WalkingAtlas(Sprites art,int t,string path){
            var clips=new DrawingVisual();
            using(var d=clips.RenderOpen()){
                d.DrawRectangle(PlayArt.Ink("#E7F0F7"),null,new Rect(0,0,W*8,H*8));
                for(int j=0;j<64;j++){
                    var pose=Ink102.Pose(Move.Right,j/4,t,j%4);
                    var v=art.Resolve102(pose,t,0,0,0,false,false);
                    d.DrawImage(v,new Rect(j%8*W,j/8*H,W,H));
                }
            }
            Png(clips,W*8,H*8,path+".png");
        }
        static void Check(Sprites art,int t,string output,int style){
            var sw=System.Diagnostics.Stopwatch.StartNew();
            var board=new DrawingVisual();
            int frames=0;
            var sb=new StringBuilder("theme,action,name,row,frames,unique,minArea,edgePixels,largestIsland,maxStep,stepAt,low,high,heelGroups,example\n");
            using(var d=board.RenderOpen()){
                d.DrawRectangle(PlayArt.Ink("#E7F0F7"),null,new Rect(0,0,W*12,H*10));
                foreach(Move m in Enum.GetValues(typeof(Move))){
                    int action=(int)m,n=NativeTrack.Count(m),min=W*H,border=0,patch=0,index=0,low=0,high=H,groups=0;
                    double step=0,px=0,py=0;
                    var hashes=new HashSet<uint>();
                    int example=n/2;
                    for(int i=0;i<n;i++){
                        var v=art.NativePreview(m,i,t,style);int[] a=Read(v);
                        int sx=0,sy=0,count=0,rim=0,bottom=0;
                        uint hash=2166136261;
                        for(int p=0;p<a.Length;p++){
                            unchecked{hash=(hash^(uint)a[p])*16777619;}
                            if((uint)a[p]>>24<85)continue;
                            int x=p%W,y=p/W;
                            if(x==0||x==W-1||y==0||y==H-1)rim++;
                            count++;sx+=x;sy+=y;bottom=y;
                        }
                        if(count==0)throw new Exception("Empty image "+t+"/"+m+"/"+i);
                        hashes.Add(hash);min=Math.Min(count,min);border=Math.Max(border,rim);
                        patch=Math.Max(patch,Islands(a));
                        high=Math.Min(high,bottom);low=Math.Max(low,bottom);
                        double x0=(double)sx/count,y0=(double)sy/count;
                        double change=Math.Sqrt((x0-px)*(x0-px)+(y0-py)*(y0-py));
                        if(i>0&&change>step){index=i;step=change;}
                        px=x0;py=y0;
                        int k=0,runs=0;
                        for(int x=15;x<177;x++){
                            if((uint)a[Math.Max(0,bottom-3)*W+x]>>24>=120){
                                if(++k==4)runs++;
                            }else k=0;
                        }
                        groups=Math.Max(groups,runs);
                        if(i==example)d.DrawImage(v,new Rect(action%12*W,action/12*H,W,H));
                        frames++;
                    }
                    sb.AppendLine(string.Join(",",t,action,m,Animation.Get(m).Row,n,hashes.Count,min,border,patch,step.ToString("0.00",CultureInfo.InvariantCulture),index,low,high,groups,example));
                }
            }
            string target=Path.Combine(output,"s"+t.ToString("00"));
            Png(board,W*12,H*10,target+".png");
            if(style==0){
                Atlas(art,t,Path.Combine(output,"play"+t.ToString("00")));
                WalkingAtlas(art,t,Path.Combine(output,"walk"+t.ToString("00")));
            }
            File.WriteAllText(target+".csv",sb.ToString(),Encoding.UTF8);
            Console.WriteLine("Outfit "+t+" : "+frames+" phases in "+sw.ElapsedMilliseconds+" ms");
        }
        internal static int Run(string range,string dir){
            var fields=range.Split('-');int style=fields.Length>2?int.Parse(fields[2]):0;
            string output=Path.Combine(dir,"scan"+style);Directory.CreateDirectory(output);
            var art=new Sprites();
            for(int t=int.Parse(fields[0]);t<=int.Parse(fields[1]);t++){Check(art,t,output,style);art.Trim102();}
            return 0;
        }
    }
}
