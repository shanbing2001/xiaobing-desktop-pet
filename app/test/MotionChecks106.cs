using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static partial class MotionChecks106
    {
        const int W=Sprites.W,H=Sprites.H;
        static readonly Move[] moves=(Move[])Enum.GetValues(typeof(Move));
        static readonly Rect box=new Rect(0,0,W,H);

        internal static void Timelines(Action<bool,string> test){
            test(Motion106.Count==30 && moves.Length==119,"action inventory");
            int total=0;
            foreach(Move m in moves){
                int d=Animation.Get(m).Duration;
                test(Motion106.Index(m,-1)==0 && Motion106.Index(m,d)==29,"clip bounds");
                double previous=-1;
                for(int i=0;i<30;i++){
                    double t=Motion106.At(m,i);
                    test(t>previous && t<d && Motion106.Index(m,t)==i,"time/step round trip");
                    test(i==0 || Motion106.Index(m,t-.0001)==i-1,"precise boundary");
                    previous=t;
                    foreach(int theme in new[]{0,1,5,8,19,28}){
                        var p=Motion106.Sample(m,t,theme);
                        test(p.move==m && p.key.Row>=0 && p.key.Row<Sprites.Counts.Length &&
                             p.key.Column>=0 && p.key.Column<Sprites.Counts[p.key.Row],"atlas cell");
                        test(p.phase>=0 && p.phase<16 && p.between103>=0 && p.between103<=3,"costume beat");
                        test(p.sample106>=1 && p.sample106<=2 && Math.Abs(p.tail)<50 && Math.Abs(p.tilt)<28 &&
                             Math.Abs(p.headY)<65 && Math.Abs(p.headX)<32 && Math.Abs(p.body)<45,"finite motion");
                    }
                    total++;
                }
            }
            foreach(int story in Trail111.Stories){
                int count=Motion106.StoryCount(story);
                double previous=-1;
                for(int i=0;i<count;i++){
                    double ms=Motion106.StoryAt(story,i);
                    test(ms>previous && ms<Trail111.Length(story) && Motion106.StoryIndex(story,ms)==i,"story frame round trip");
                    previous=ms;
                }
                test(Motion106.StoryIndex(story,Trail111.Length(story))==count-1,"final segment");
            }
            var transfer=new GestureBridge106();
            var a=Motion106.Sample(Move.Think,900,0);
            var b=Motion106.Sample(Move.Ask,0,0);
            transfer.Align(ref a,0,0,true);
            transfer.Align(ref b,0,16,true);
            test(transfer.Active(16) && !transfer.Active(220),"transfer duration");
            var hold=Motion106.Sample(Move.Ask,220,0);
            double x=hold.headX,y=hold.headY;
            transfer.Align(ref hold,0,236,true);
            test(hold.headX==x && hold.headY==y,"settle to original motion");
            transfer.Align(ref a,0,255,true);
            transfer.Align(ref b,0,273,false);
            test(!transfer.Active(273),"pointer override");
            var jump=Motion106.Sample(Move.Jump,300,0);
            var copy=jump;
            transfer.Align(ref jump,0,280,true);
            test(jump.arc==copy.arc && jump.body==copy.body && !transfer.Active(280),"no interpolator on ballistic arc");
            Console.WriteLine("Motion 10.6: {0} unique time positions on {1} clips + {2} stories",total,moves.Length,Trail111.Stories.Length);
        }

        sealed class Raster
        {
            readonly RenderTargetBitmap surface=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
            readonly DrawingVisual content=new DrawingVisual();
            internal void Pixels(ImageSource source,int[] dest){
                var bitmap=source as BitmapSource;
                if(bitmap!=null && bitmap.Format==PixelFormats.Pbgra32)bitmap.CopyPixels(dest,4*W,0);
                else {
                    surface.Clear();
                    using(var dc=content.RenderOpen())dc.DrawImage(source,box);
                    surface.Render(content);surface.CopyPixels(dest,4*W,0);
                }
            }
        }
        static ImageSource Render(Sprites art,Move m,int i,int suit,bool baseline){
            double t=Motion106.At(m,i);
            if(!baseline)return art.Preview106(Motion106.Sample(m,t,suit),suit,0,0);
            // The original 10.5.3 Compare page used these three code paths.
            if(suit>0 && (m==Move.Left || m==Move.Right || m==Move.Stride)){
                int k=(int)(t*64/Animation.Get(m).Duration);
                return art.Resolve102(Ink102.Pose(m,k/4,suit,k%4),suit,0,0,0,false,false);
            }
            if(Between110.Preview(m))return art.Resolve102(Between110.Sample(m,t,suit),suit,0,0,0,false,false);
            return art.NativePreview(m,NativeTrack.Index(m,(long)t),suit,0);
        }
        internal static void Images(string output,Action<bool,string> test,string mode){
            string dir=Path.Combine(output,"motion106");Directory.CreateDirectory(dir);
            if(mode=="sheets" || mode=="show"){Sheets(dir,test,mode=="show");return;}
            bool all=mode=="all",compare=mode=="compare";
            int[] data=new int[W*H],old=new int[W*H];
            var raster=new Raster();
            var watch=Stopwatch.StartNew();
            int cases=0,errors=0,repeated=0,distinct=0;
            string filename=Path.Combine(dir,mode+".csv");
            using(var csv=new StreamWriter(filename,false)){
                csv.WriteLine("Variant,Theme,Move,Count,Unique,EqualPairs,PeakLuma,PeakFrame,MaxCentroid,MinPixels,MaxEdge,MeanLuma");
                for(int theme=0;theme<=(all?28:compare?0:1);theme++){
                    var art=new Sprites();
                    foreach(Move move in moves)for(int r=compare?0:1;r<=1;r++){
                        bool baseline=r==0;
                        int same=0,min=W*H,edge=0,peakAt=0;
                        double lastX=0,lastY=0,maximum=0,peak=0,average=0;
                        var seen=new HashSet<ulong>();
                        for(int i=0;i<30;i++){
                            var pic=Render(art,move,i,theme,baseline);
                            test(pic.Width==W && pic.Height==H && pic.IsFrozen,"immutable full-size frame");
                            raster.Pixels(pic,data);
                            ulong hash=14695981039346656037ul;
                            int solid=0,border=0;
                            long sx=0,sy=0,area=0,delta=0;
                            for(int y=0,k=0;y<H;y++)for(int x=0;x<W;x++,k++){
                                uint val=(uint)data[k],prev=(uint)old[k];
                                hash=unchecked((hash^val)*1099511628211ul);
                                int alpha=(int)(val>>24);
                                if(alpha>80){
                                    solid++;sx+=x*alpha;sy+=y*alpha;area+=alpha;
                                    if(y==0 || y==H-1 || x==0 || x==W-1)border++;
                                }
                                int lum=(int)(((val&255)+2*((val>>8)&255)+((val>>16)&255))>>2);
                                int oldLum=(int)(((prev&255)+2*((prev>>8)&255)+((prev>>16)&255))>>2);
                                delta+=Math.Abs(lum-oldLum)+Math.Abs(alpha-(int)(prev>>24));
                            }
                            min=Math.Min(solid,min);edge=Math.Max(edge,border);
                            seen.Add(hash);
                            double cx=sx/(double)Math.Max(1,area),cy=sy/(double)Math.Max(1,area);
                            if(i>0){
                                double change=delta/(double)(W*H*2);
                                average+=change/29;
                                if(peak<change){peak=change;peakAt=i;}
                                if(delta==0)same++;
                                maximum=Math.Max(maximum,Math.Sqrt((cx-lastX)*(cx-lastX)+(cy-lastY)*(cy-lastY)));
                            }
                            lastX=cx;lastY=cy;
                            var swap=data;data=old;old=swap;cases++;
                        }
                        csv.WriteLine(String.Format(CultureInfo.InvariantCulture,"{0},{1},{2},30,{3},{4},{5:F3},{6},{7:F3},{8},{9},{10:F3}",
                            baseline?"10.5.3":"10.6.2",theme,move,seen.Count,same,peak,peakAt,maximum,min,edge,average));
                        if(!baseline){
                            repeated+=same;distinct+=seen.Count;
                            if(same>0 || seen.Count!=30 || min<1500 || edge>12){
                                if(errors<36)Console.WriteLine("Review: theme={0} {1}, distinct={2}, repeats={3}, min={4}, border={5}",theme,move,seen.Count,same,min,edge);
                                errors++;
                            }
                        }
                    }
                    csv.Flush();
                    Console.WriteLine("Theme {0}: {1} images tested, {2} distinct in their clips, {3} consecutive exact repeats, {4} reviews, {5:F1}s",
                        theme,cases,distinct,repeated,errors,watch.Elapsed.TotalSeconds);
                    art.Trim102();
                }
            }
            test(errors==0,"motion image audit; see "+filename);
        }
    }
}
