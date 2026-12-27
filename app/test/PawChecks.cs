using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing {
internal sealed partial class Sprites {
    internal BitmapSource RawPose(Frame f){
        if(pictures[f.Row,0]==null)EnsureSheet(f.Row);
        return pictures[f.Row,f.Column];
    }
    internal void CheckSeated(Action<bool,string> test){
        var raw=new Sprites();
        var legs=(byte[])ReadFabric(this[new Frame(6,3)]).Clone();
        int count=0;
        for(int row=0;row<Counts.Length;row++)for(int c=0;c<Counts[row];c++){
            var f=new Frame(row,c);
            int centre=HindCentre(f);
            var fixedPose=this[f];
            if(centre==0){
                test(fixedPose is CroppedBitmap,"unaffected atlas cell "+f);
                continue;
            }
            count++;
            test(fixedPose.IsFrozen && ReferenceEquals(fixedPose,this[f]),"cached stance "+f);
            var before=(byte[])ReadFabric(raw.RawPose(f)).Clone();
            var after=ReadFabric(fixedPose);
            bool kept=true,matched=true;
            int height=row==33 && c>=2 && c<=4?149:155;
            for(int i=0;i<height*W*4;i++)if(before[i]!=after[i])kept=false;
            if(height==149){
                int at=(161*W+(c==2?119:68))*4;
                test(before[at+2]>130 && after[at+2]<85,"lifted paw released book edge "+f);
            }
            for(int y=193;y<199;y++)for(int x=-24;x<=24;x++){
                int src=(y*W+91+x)*4,dst=(y*W+centre+x)*4;
                for(int k=0;k<4;k++)if(after[dst+k]!=legs[src+k] && (k==3 || legs[src+3]>0)){
                    if(matched)Console.WriteLine("Mismatch {0} x {1} y {2} k {3}: {4} expected {5}",f,x,y,k,after[dst+k],legs[src+k]);
                    matched=false;
                }
            }
            test(kept,"original upper pose "+f);
            test(matched,"clean hind pair "+f);
        }
        test(count==95,"seated correction inventory");
        var raised=new Frame(93,3);
        var cached=this[raised];
        TrimSheets(SampleTime+160000);
        var fresh=this[raised];
        test(!ReferenceEquals(cached,fresh) && fresh.IsFrozen && !(fresh is CroppedBitmap),"reloaded stance");
        Console.WriteLine("Paws: {0} corrected atlas cells, unmodified other stances, cache reload passed",count);
    }
}
static class PawChecks {
    static void Grid(string path,int w,int h,int nx,int ny,Func<int,ImageSource> frame){
        var v=new DrawingVisual();
        using(var d=v.RenderOpen()){
            for(int y=0;y<ny;y++){
                d.DrawRectangle(y%2==0?Brushes.AliceBlue:Brushes.White,null,new Rect(0,y*h,w*nx,h));
                for(int x=0;x<nx;x++){
                    var pic=frame(y*nx+x);if(pic!=null)d.DrawImage(pic,new Rect(x*w,y*h,w,h));
                }
            }
        }
        var rt=new RenderTargetBitmap(w*nx,h*ny,96,96,PixelFormats.Pbgra32);rt.Render(v);
        var e=new PngBitmapEncoder();e.Frames.Add(BitmapFrame.Create(rt));
        using(var s=File.Create(path))e.Save(s);
    }
    public static void Run(string root,Action<bool,string> test){
        var a=new Sprites();
        a.CheckSeated(test);
        var folder=Path.Combine(root,"after");Directory.CreateDirectory(folder);
        var raw=new Sprites();
        int[] samples={932,373,742,193,333,332,691,540,460,591};
        Grid(Path.Combine(folder,"book.png"),540,280,2,2,i=>
            new CroppedBitmap(a[new Frame(33,2+i)],new Int32Rect(42,116,108,56)));
        Grid(Path.Combine(folder,"comparison.png"),192,208,5,4,i=>{
            int n=samples[i/10*5+i%5];var f=new Frame(n/10,n%10);
            return i/5%2==0?raw.RawPose(f):a[f];
        });
    }
}}
