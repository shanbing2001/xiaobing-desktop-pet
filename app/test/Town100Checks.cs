using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class Town100Checks
    {
        static BitmapSource Shot(DawnScene scene,int elapsed)
        {
            // Keep the joint integrator on a deterministic clock, independent of time spent in the PNG encoder.
            scene.RigTime95=13000+elapsed*4L;scene.SampleAt(elapsed);scene.Measure(new Size(540,330));
            scene.Arrange(new Rect(0,0,540,330));scene.UpdateLayout();
            var frame=new RenderTargetBitmap(540,330,96,96,PixelFormats.Pbgra32);
            frame.Render(scene);frame.Freeze();return frame;
        }
        static void Export(BitmapSource b,string dir,string name)
        {
            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));
            using(var f=File.Create(Path.Combine(dir,name+".png")))enc.Save(f);
        }
        static int Difference(BitmapSource a,BitmapSource b,Int32Rect region)
        {
            int[] px=new int[region.Width*region.Height],py=new int[px.Length];
            a.CopyPixels(region,px,4*region.Width,0);b.CopyPixels(region,py,4*region.Width,0);
            int change=0;
            for(int i=0;i<px.Length;i++)if(px[i]!=py[i])change++;
            return change;
        }
        static void Label(DrawingContext d,string words,double x,double y,double size,Brush b,bool bold)
        {
            var face=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,
                bold?FontWeights.Bold:FontWeights.Normal,FontStretches.Normal);
            var text=new FormattedText(words,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,face,size,b,1.0);
            d.DrawText(text,new Point(x,y));
        }
        static void Board(BitmapSource[] cards,int[] choices,string output)
        {
            var book=new DrawingVisual();var ink=PlayArt.Ink("#183C65");var teal=PlayArt.Ink("#166D72");
            using(var d=book.RenderOpen()){
                d.DrawRectangle(new LinearGradientBrush(Color.FromRgb(229,243,255),Color.FromRgb(253,238,231),55),null,new Rect(0,0,1152,1240));
                Label(d,"小冰的六站旅行",26,15,31,ink,true);
                Label(d,"小冰  10.0    /    雪灵共生版",902,28,17,teal,true);
                for(int i=0;i<6;i++){
                    int x=24+564*(i%2),y=74+386*(i/2);
                    d.DrawRoundedRectangle(Brushes.White,null,new Rect(x-5,y-5,550,376),22,22);
                    d.DrawImage(cards[i],new Rect(x,y,540,330));
                    Label(d,LinkWindow.zones8[i+6],x+11,y+337,15,ink,true);
                    string line=Town100.Choices[i].Replace("|","   /   ");
                    Label(d,line,x+222,y+339,15,teal,false);
                }
            }
            var final=new RenderTargetBitmap(1152,1240,96,96,PixelFormats.Pbgra32);final.Render(book);
            Export(final,output,"Town100Board");
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            var pet=new Companion();pet.LocalTime(DateTime.Today.AddHours(14),0);
            var masks=new[]{17,18,20,21,26,28};var choices=new[]{0,0,2,1,1,2};
            var cards=new BitmapSource[6];
            for(int z=0;z<12;z++){
                var scene=new DawnScene(art,pet,z);
                scene.StartRoute100();test(scene.Acting,"started walk "+z);
                foreach(int n in new[]{420,1890,4430,7310,9650,12750,15200}){
                    var image=Shot(scene,n);
                    test(image.PixelWidth==540 && scene.Acting,"free scene pose "+z+" at "+n);
                }
                scene.StopRoute100();test(!scene.Acting,"route interrupt "+z);
                if(z<6)continue;
                int i=z-6;
                test(object.ReferenceEquals(TownProps.Scene100(z),TownProps.Scene100(z)),"reuses cached scene "+z);
                scene.TryOn(masks[i],0);var idle=Shot(scene,0);
                for(int j=0;j<3;j++){
                    scene.Act(j,Town100.Clips[i*3+j]);
                    var shot=Shot(scene,2590+j*330);
                    test(scene.Acting && scene.ThemeId==masks[i] && pet.D8.Theme==0,"independent outfit "+z+"."+j);
                    test(Difference(idle,shot,new Int32Rect(0,0,540,330))>70,"visible task "+z+"."+j);
                    if(j==choices[i])cards[i]=shot;
                    scene.SampleAt(5300);test(!scene.Acting,"stops "+z+"."+j);
                }
            }
            Board(cards,choices,output);
            var lab=new DawnScene(art,pet,6);
            test(!lab.TryAtlas100(9000),"research clothes required");
            lab.TryOn(17,0);test(!lab.TryAtlas100(7999),"minimum duration for atlas");
            lab.Act(0,Move.Sniff);test(!lab.TryAtlas100(8100),"active tasks take priority");
            lab.SampleAt(5400);test(lab.TryAtlas100(8100) && (pet.S100.Discoveries&256)!=0,"mysterious atlas");
            var atlas=Shot(lab,2640);Export(atlas,output,"Town100Atlas");
            lab.SampleAt(9000);test(!lab.TryAtlas100(24000),"single atlas per visit");
            Console.WriteLine("10.0 town: 12 free routes, 18 new interactions, 6 cached scenes, secret atlas OK");
        }
    }
}
