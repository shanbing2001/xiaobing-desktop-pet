using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal static class TownChecks105
    {
        static BitmapSource Capture(DawnScene scene,int t)
        {
            scene.SampleAt(t);
            scene.Measure(new Size(540,330));scene.Arrange(new Rect(0,0,540,330));scene.UpdateLayout();
            var pic=new RenderTargetBitmap(540,330,96,96,PixelFormats.Pbgra32);
            pic.Render(scene);pic.Freeze();return pic;
        }
        static void Caption(DrawingContext dc,string value,double x,double y,double size,Brush color)
        {
            var face=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
            dc.DrawText(new FormattedText(value,System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,face,size,color,1.0),new Point(x,y));
        }
        static void Board(BitmapSource[] cards,string output)
        {
            var canvas=new DrawingVisual();
            using(var dc=canvas.RenderOpen()){
                dc.DrawRectangle(PlayArt.Ink("#ECF4FA"),null,new Rect(0,0,1424,1428));
                var ink=PlayArt.Ink("#1A3957");var teal=PlayArt.Ink("#227F7B");
                Caption(dc,"小冰的小镇日记",31,20,32,ink);
                Caption(dc,"十二站  /  小冰的日常",1161,32,18,teal);
                string[] captions={"揉面团","做笔记","吹泡泡","追蝴蝶","戴雪帽","热可可","观察显微镜","调试程序","荡秋千","踩浪花","旅行拍照","抱月亮"};
                for(int i=0;i<12;i++){
                    int x=32+462*(i%3),y=90+332*(i/3);
                    dc.DrawRoundedRectangle(Brushes.White,null,new Rect(x-8,y-8,452,313),14,14);
                    dc.DrawImage(cards[i],new Rect(x,y,436,266));
                    Caption(dc,LinkWindow.zones8[i],x+5,y+272,16,ink);
                    Caption(dc,captions[i],x+330,y+273,15,teal);
                }
            }
            var pic=new RenderTargetBitmap(1424,1428,96,96,PixelFormats.Pbgra32);
            pic.Render(canvas);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(pic));
            using(var f=File.Create(Path.Combine(output,"Town105.png")))encoder.Save(f);
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            for(int suit=1;suit<=28;suit++){
                int cut=Sprites.ClassicCut(suit);
                double length=Sprites.Cycle103(cut)*160/192;
                for(int i=0;i<64;i++){
                    var step=TownStep105.Home;step.Distance=i*length/64;step.Direction=1;
                    var a=step.Stride(suit);step.Direction=-1;var b=step.Stride(suit);
                    test(a.phase==i/4 && a.between103==(i&3) && a.walk && !a.left && b.left &&
                         b.walk && a.phase==b.phase && b.between103==a.between103,"town distance "+suit+"."+i);
                }
            }
            foreach(int id in new[]{10,27,30,46,51,55,56}){
                var prev=TownStep105.Home;
                bool ok=true,left=false,right=false;
                for(int i=0;i<=5200;i+=10){
                    double u=i*.001;
                    var m=id==30?TownStep105.Trail(u,1):TownStep105.Chase(id,u,5.2,1);
                    left|=m.Direction<0;right|=m.Direction>0;
                    if(Math.Abs(m.X-prev.X)>1.25 || m.Direction*prev.Direction<0 ||
                       m.Direction*(m.X-prev.X)<-.01)ok=false;
                    prev=m;
                }
                test(ok && left && right && Math.Abs(prev.X-270)<.01,"town turn "+id);
            }
            var fox=new Companion();fox.LocalTime(DateTime.Today.AddHours(14),0);
            int[] suitIds={27,10,11,13,19,4,17,18,20,21,26,28};
            int[] slots={4,4,3,3,4,3,0,1,2,2,2,2};
            int[] ms={1750,2300,2570,1840,3040,1930,2350,3020,3230,1660,1710,2710};
            var cards=new BitmapSource[12];
            for(int i=0;i<12;i++){
                var scene=new DawnScene(art,fox,i);scene.FixedTime(25000);
                scene.TryOn(suitIds[i],0);scene.StartRoute100();Capture(scene,425);
                var mark=scene.Mark105;
                scene.Act(slots[i],i>=6?Town100.Clips[(i-6)*3+slots[i]]:Town95.Moves[i*3+slots[i]-3]);
                Capture(scene,0);test((scene.Mark105-mark).Length<.01,"no teleport on interrupt "+i);
                Capture(scene,200);test(scene.Mark105.X>=mark.X && scene.Mark105.X<=270,"continuous arrival "+i);
                var settled=new DawnScene(art,fox,i);settled.FixedTime(26000);
                settled.TryOn(suitIds[i],0);settled.Act(slots[i],i>=6?Town100.Clips[(i-6)*3+slots[i]]:Town95.Moves[i*3+slots[i]-3]);
                cards[i]=Capture(settled,ms[i]);
                test(settled.Acting && fox.D8.Theme==0,"town try-on "+i);
            }
            Board(cards,output);
            Console.WriteLine("Town 105: 28 outfits x 64 contacts both ways, 7 planted turns, 12 interruptible routes");
        }
    }
}
