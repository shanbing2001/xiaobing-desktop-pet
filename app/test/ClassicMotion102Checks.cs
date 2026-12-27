using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal static class ClassicMotion102Checks
    {
        // Exactly one source action per fitted response, independent of
        // the much larger suite exercising the final desktop raster.
        static readonly Frame[] poses={
            new Frame(0,0),new Frame(1,3),new Frame(4,2),new Frame(4,3),
            new Frame(13,2),new Frame(13,4),new Frame(78,1),new Frame(88,1),
            new Frame(11,3),new Frame(15,2),new Frame(42,4),new Frame(75,3),
            new Frame(12,3),new Frame(93,3),new Frame(24,2),new Frame(14,3)};
        static int Pixels(ImageSource image,out int edge,out int top)
        {
            var v=new DrawingVisual();using(var d=v.RenderOpen())d.DrawImage(image,new Rect(0,0,192,208));
            var b=new RenderTargetBitmap(192,208,96,96,PixelFormats.Pbgra32);b.Render(v);
            var a=new int[192*208];b.CopyPixels(a,192*4,0);
            int sig=41;edge=0;top=208;
            for(int i=0;i<a.Length;i++)
            {
                unchecked{sig=31*sig+a[i];}
                if(((uint)a[i]>>24)<60)continue;
                int y=i/192,x=i%192;
                if(y==0 || x==0 || x==191 || y==207)edge++;
                top=Math.Min(top,y);
            }
            return sig;
        }
        internal static void Run(Sprites art,Action<bool,string> check)
        {
            int edge,top,total=0,most=0;
            for(int t=1;t<=28;t++)
            {
                for(int i=0;i<poses.Length;i++)
                {
                    Frame f=poses[i];
                    check((int)Sprites.DressActionFor102(f)==i,"dressed action "+i);
                    foreach(int style in new[]{0,1023})
                    {
                        var a=art.FittedLook(f,t,style,0,0,false,false,7,0);
                        check(a.IsFrozen && a.Width==192 && a.Height==208,"fitted size "+t+"/"+i);
                        check(a==art.FittedLook(f,t,style,0,0,false,false,7,0),"fitted cache "+t+"/"+i);
                        int h=Pixels(a,out edge,out top);
                        most=Math.Max(most,edge);
                        check(edge<5 && top<126,"fitted edge "+t+"/"+i+" "+edge+" top="+top);
                        if(i==1 || i==10){
                            var b=art.FittedLook(f,t,style,0,0,false,false,2,0);
                            check(Pixels(b,out edge,out top)!=h,"sleeve/hem movement "+t+"/"+i);
                        }
                        total++;
                    }
                }
                var sleep=poses[5];
                check(Pixels(art.FittedLook(sleep,t,0,0,0,false,false,7,0),out edge,out top)==
                    Pixels(art.FittedLook(sleep,t,1009,0,0,false,false,7,0),out edge,out top),
                    "tucked accessories "+t);
            }
            foreach(int theme in new[]{3,19}){
                foreach(var f in new[]{poses[0],poses[1],poses[2],poses[4]}){
                    int y;
                    var baseArt=art.FittedLook(f,theme,0,0,0,false,false,7,0);
                    int h=Pixels(baseArt,out edge,out y);
                    var lifted=art.FittedLook(f,theme,0,0,0,false,false,7,1);
                    check(Pixels(lifted,out edge,out top)!=h && edge==0 && top<=y-21,
                        "mortarboard flight "+theme+"/"+f+" top="+top+" base="+y+" edge="+edge);
                    var returned=art.FittedLook(f,theme,0,0,0,false,false,7,0);
                    check(Pixels(returned,out edge,out top)==h,"mortarboard return "+theme+"/"+f);
                }
            }
            Console.WriteLine("Fitted: "+total+" looks (28 x 16 x 2), max edge pixels="+most+", sleeping trims and cap return OK");
        }
    }
}
