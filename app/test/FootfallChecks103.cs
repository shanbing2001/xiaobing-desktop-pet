using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal static class FootfallChecks103
    {
        static int[] Read(ImageSource pic)
        {
            BitmapSource bm=pic as BitmapSource;
            if(bm==null){
                var v=new DrawingVisual();
                using(var d=v.RenderOpen())d.DrawImage(pic,new Rect(0,0,192,208));
                var dest=new RenderTargetBitmap(192,208,96,96,PixelFormats.Pbgra32);
                dest.Render(v);bm=dest;
            }
            if(bm.Format!=PixelFormats.Pbgra32)bm=new FormatConvertedBitmap(bm,PixelFormats.Pbgra32,null,0);
            int[] a=new int[192*208];bm.CopyPixels(a,192*4,0);return a;
        }
        static int Ground(int[] a){
            for(int y=204;y>170;y--)for(int x=20;x<172;x++)
                if(((uint)a[y*192+x]>>24)>128)return y;
            return -1;
        }
        static double Contact(int[] a,int y)
        {
            double xsum=0,amt=0;
            for(int x=23;x<169;x++){
                double alpha=(uint)a[y*192+x]>>24;
                xsum+=alpha*x;amt+=alpha;
            }
            return xsum/amt;
        }
        internal static void Run(Sprites art,string dir,Action<bool,string> check)
        {
            // Actual 64-step desktop samples, including cache retrieval in
            // both directions. A planted toe must counter the travelled distance.
            var sample=new DrawingVisual();
            double worst=0;int total=0;
            using(var draw=sample.RenderOpen()){
                draw.DrawRectangle(PlayArt.Ink("#DFEAF4"),null,new Rect(0,0,1536,1664));
                for(int suit=1;suit<=8;suit++){
                    double length=Sprites.Cycle103(suit);
                    foreach(int direction in new[]{-1,1}){
                        var clock=new Gait102();
                        var sigs=new System.Collections.Generic.HashSet<int>();
                        double start=0;
                        for(int j=0;j<64;j++){
                            int i=clock.Advance(direction,500+direction*length*j/64,0,1,j*22,true,true,suit);
                            int sub=clock.Between103;
                            check(i*4+sub==j,"contact clock "+suit+" / "+j);
                            var pose=Ink102.Pose(direction<0?Move.Left:Move.Right,i,suit,sub);
                            var image=art.Resolve102(pose,suit,0,0,0,false,false);
                            if(suit==1 && direction==1)draw.DrawImage(image,new Rect(j%8*192,j/8*208,192,208));
                            int[] a=Read(image);int y=Ground(a),h=1;
                            for(int k=186*192;k<201*192;k++)unchecked{h=h*31+a[k];}
                            sigs.Add(h);
                            check(y>=195 && y<=200,"ground line "+suit+" / "+j+" = "+y);
                            if(suit==1 && j<=32){
                                double x=Contact(a,198)+direction*length*j/64;
                                if(j==0)start=x;
                                double err=Math.Abs(x-start);worst=Math.Max(worst,err);
                                check(err<1.55,"planted lab paw slipped "+err+" at "+j);
                            }
                            total++;
                        }
                        check(sigs.Count==64,"distinct foot samples "+suit+" count="+sigs.Count);
                    }
                }
            }
            var bm=new RenderTargetBitmap(1536,1664,96,96,PixelFormats.Pbgra32);bm.Render(sample);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bm));
            using(var file=File.Create(Path.Combine(dir,"LabWalk103.png")))png.Save(file);
            // The donor sole is continuous across the former gap between
            // each side paw and centre paw. The diploma must remain unchanged.
            int corrected=0;
            for(int t=1;t<=28;t++){
                int cut=Sprites.ClassicCut(t);
                Frame raised=new Frame(3,1),look=art.FitPose102(raised,t,6);
                check(TouchMap102.At(raised,look,t,98,191,6)==Spot102.Hind,"raised hind paws "+t);
                if(cut==3){
                    check(TouchMap102.At(raised,look,t,143,125,6)==Spot102.Front,"graduation right palm");
                    check(TouchMap102.At(raised,look,t,41,134,2)==Spot102.Front,"lowered left palm");
                    check(TouchMap102.At(raised,look,t,150,161,6)==Spot102.Tail,"tail below palm");
                }
                foreach(int row in new[]{1,2}){
                    var walking=new Frame(row,3);
                    var step=art.FitPose102(walking,t,6);
                    check(TouchMap102.At(walking,step,t,row==1?79:113,190,6)==Spot102.Hind,"walking paw "+t);
                }
                if(cut!=1 && cut!=3 && cut!=6 && cut!=8)continue;
                var f=new Frame(3,1);
                int[] staticCel=Read(art.ClassicLook(f,t,0));
                int[] wave=Read(art.FittedLook(f,t,0,0,0,false,false,6,0));
                var donor=Read(art[cut==6?new Frame(103,4):new Frame(106,3)]);
                int offset=cut==6?-4:cut==1?-2:cut==8?4:1;
                foreach(int x in new[]{84,107}){
                    int u=cut==1 && x<95?193-x:x-offset;
                    for(int y=191;y<=196;y++){
                        int p=y*192+x;
                        int pixel=donor[y*192+u];
                        check((uint)pixel>>24>200 && staticCel[p]==pixel && wave[p]==pixel,"paired paws "+t+" / "+x+","+y);
                    }
                }
                if(cut==3){
                    var diploma=Read(art[new Frame(101,4)]);
                    foreach(int x in new[]{73,79,81}){
                        int p=181*192+x;
                        check(diploma[p]==wave[p],"diploma preserved "+t+" at "+x);
                    }
                }
                corrected++;
            }
            check(corrected==13,"all raised costumes");
            Console.WriteLine("Footfall: "+total+" desktop phases, maximum lab paw drift "+worst.ToString("0.00")+" px, "+corrected+" raised costumes");
        }
        internal static void Study(Sprites art,string dir)
        {
            var v=new DrawingVisual();
            using(var dc=v.RenderOpen()){
                dc.DrawRectangle(PlayArt.Ink("#DFEAF4"),null,new Rect(0,0,192*8,208*8));
                for(int cut=1;cut<=8;cut++)
                for(int i=0;i<8;i++)dc.DrawImage(art.NativePreview(Move.Right,i*2,cut==3?19:cut,0),new Rect(i*192,(cut-1)*208,192,208));
            }
            var bm=new RenderTargetBitmap(192*8,208*8,96,96,PixelFormats.Pbgra32);bm.Render(v);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bm));
            using(var file=File.Create(Path.Combine(dir,"Study103.png")))png.Save(file);
        }
    }
}
