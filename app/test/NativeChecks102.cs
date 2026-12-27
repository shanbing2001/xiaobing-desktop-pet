using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;
namespace Xiaobing {
    internal static class NativeChecks102 {
        static readonly Move[] major={Move.Idle,Move.Left,Move.Right,Move.Rub,Move.Jump,Move.Wave,Move.Stretch,Move.Sleep,Move.Wake};
        static readonly int[] count={16,16,16,18,20,16,24,20,18};
        static readonly int[] pixels=new int[192*208];
        static RenderTargetBitmap stage;
        static int[] Read(ImageSource image)
        {
            var raster=image as BitmapSource;
            if(raster==null){
                var visual=new DrawingVisual();
                using(var dc=visual.RenderOpen())dc.DrawImage(image,new Rect(0,0,192,208));
                if(stage==null)stage=new RenderTargetBitmap(192,208,96,96,PixelFormats.Pbgra32);else stage.Clear();stage.Render(visual);raster=stage;
            }
            raster.CopyPixels(pixels,192*4,0);return pixels;
        }
        internal static void Sheet(Sprites art,string folder,int outfit,Move m){
            int n=NativeTrack.Count(m),cols=8,rows=(n+cols-1)/cols;
            var visual=new DrawingVisual();
            using(var d=visual.RenderOpen()){
                d.DrawRectangle(PlayArt.Ink("#DFEAF4"),null,new Rect(0,0,192*cols,208*rows));
                for(int i=0;i<n;i++){
                    var image=art.NativePreview(m,i,outfit,0);
                    d.DrawImage(image,new Rect((i%cols)*192,i/cols*208,192,208));
                }
            }
            var bitmap=new RenderTargetBitmap(192*cols,208*rows,96,96,PixelFormats.Pbgra32);bitmap.Render(visual);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));
            using(var f=File.Create(Path.Combine(folder,"t"+outfit+"-"+m+".png")))png.Save(f);
        }
        internal static void Run(Sprites art,string dir,Action<bool,string> check)
        {
            string folder=Path.Combine(dir,"actions");Directory.CreateDirectory(folder);
            foreach(var m in (Move[])Enum.GetValues(typeof(Move))){
                for(int i=0;i<NativeTrack.Count(m);i++){
                    long t=NativeTrack.Time(m,i);
                    check(NativeTrack.Index(m,t)==i && t<Animation.Get(m).Duration,"exposure "+m+"/"+i);
                    Frame f=NativeTrack.Key(m,i);
                    check(f.Column>=0 && f.Column<Sprites.Counts[f.Row],"valid key "+m);
                }
            }
            foreach(int suit in new[]{0,1,4,6,19})foreach(var m in major)Sheet(art,folder,suit,m);
            int draws=0,maxBorder=0,minUnique=100;double jumpMax=0;string cause="",edgeWhere="";
            var timer=System.Diagnostics.Stopwatch.StartNew();
            for(int suit=0;suit<=28;suit++)foreach(var m in major){
                double oldX=0,oldY=0;
                var signatures=new HashSet<int>();
                int frames=NativeTrack.Count(m);check(count[Array.IndexOf(major,m)]==frames,"count "+m);
                for(int i=0;i<frames;i++){
                    var v=art.NativePreview(m,i,suit,0);
                    check(v.IsFrozen && v.Width==192 && v.Height==208,"single full cel "+m);
                    var a=Read(v);
                    long sx=0,sy=0;int fill=0,edge=0,sig=17;
                    for(int k=0;k<a.Length;k++){
                        int x=k%192,y=k/192;
                        unchecked{sig=sig*31+a[k];}
                        if((uint)a[k]>>24<80)continue;
                        if(x==0 || y==0 || x==191 || y==207)edge++;
                        fill++;sx+=x;sy+=y;
                    }
                    if(edge>maxBorder){maxBorder=edge;edgeWhere=suit+"/"+m+"/"+i;}
                    check(fill>6000 && edge<5,"coverage "+suit+"/"+m+"/"+i+" ink="+fill+" edge="+edge);
                    double mx=(double)sx/fill,my=(double)sy/fill;
                    double jump=Math.Sqrt((mx-oldX)*(mx-oldX)+(my-oldY)*(my-oldY));
                    if(i>0 && jump>jumpMax){jumpMax=jump;cause=suit+"/"+m+"/"+i;}
                    if(i>0)check(jump<25,"centre change "+suit+"/"+m+"/"+i+" "+jump);
                    oldX=mx;oldY=my;signatures.Add(sig);draws++;
                }
                if(signatures.Count!=frames)Console.WriteLine("repeats {0}/{1} = {2}/{3}",suit,m,signatures.Count,frames);
                check(signatures.Count==frames,"unique exposures "+suit+"/"+m+" "+signatures.Count);
                minUnique=Math.Min(minUnique,signatures.Count);
            }
            Console.WriteLine("Native: "+draws+" exposures, "+timer.ElapsedMilliseconds+" ms, min unique="+minUnique+" max centre step="+jumpMax.ToString("0.00")+" at "+cause+" border max="+maxBorder+" at "+edgeWhere);
            check(art.InkCount102<=80,"bounded raster cache");
            art.Trim102();check(art.InkCount102==0,"raster release");
        }
    }
}
