using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class Town95Checks
    {
        static BitmapSource Shot(DawnScene scene,int elapsed)
        {
            // Keep the joint integrator on a deterministic clock, independent of time spent in the PNG encoder.
            scene.RigTime95=13000+elapsed;scene.SampleAt(elapsed);scene.Measure(new Size(540,330));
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
                Label(d,"小冰的小镇日记",26,15,31,ink,true);
                Label(d,"小冰  9.5    /    灵韵相伴版",922,28,17,teal,true);
                for(int i=0;i<6;i++){
                    int x=24+564*(i%2),y=74+386*(i/2);
                    d.DrawRoundedRectangle(Brushes.White,null,new Rect(x-5,y-5,550,376),22,22);
                    d.DrawImage(cards[i],new Rect(x,y,540,330));
                    Label(d,LinkWindow.zones8[i],x+11,y+337,17,ink,true);
                    string line=Town95.Choices[i].Split('|')[choices[i]]+"    ·    "+Town95.Say[i*3+choices[i]];
                    Label(d,line,x+106,y+339,15,teal,false);
                }
            }
            var final=new RenderTargetBitmap(1152,1240,96,96,PixelFormats.Pbgra32);final.Render(book);
            Export(final,output,"Town95Board");
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            var pet=new Companion();
            pet.LocalTime(DateTime.Today.AddHours(14),0);
            var masks=new[]{11,9,14,13,12,16};var choices=new[]{1,1,0,1,2,0};
            var cards=new BitmapSource[6];
            for(int i=0;i<18;i++){
                int z=i/3,j=i%3;
                test(Town95.Index(z,j)==i && Town95.Index(z,j+3)==i+18,"new and original task "+i);
                test(Town95.Part(new Point(90+j*180,128))==j,"panorama click "+i);
                var s=new DawnScene(art,pet,z);s.TryOn(masks[z],0);
                var before=Shot(s,0);
                s.Act(j+3,Town95.Moves[i]);s.LookToward(new Point(147,80));
                var during=Shot(s,j==1?2030:3050);
                test(s.Acting && s.ThemeId==masks[z] && pet.D8.Theme==0,"try-on continuity "+i);
                test(Difference(before,during,new Int32Rect(0,0,540,330))>60,"visible town action "+i);
                if(j==choices[z])cards[z]=during;
                s.SampleAt(5201);test(!s.Acting,"town task ends "+i);
            }
            Board(cards,choices,output);
            var study=new DawnScene(art,pet,1);
            test(!study.TryReport() && !study.TryMeteor(12500),"outside egg conditions");
            study.TryOn(10,0);var empty=Shot(study,0);
            test(study.TryReport() && !study.TryReport() && (pet.S95.EggMask&8)!=0,"single research report");
            var report=Shot(study,2650);
            test(Difference(report,empty,new Int32Rect(247,238,45,32))>450,"report visible on upper body");
            Export(report,output,"Town95Report");
            var camp=new DawnScene(art,pet,5);camp.TryOn(16,0);
            var sky=Shot(camp,0);
            test(!camp.TryMeteor(11999) && !camp.MakeWish(new Point()),"wait for shooting stars");
            camp.Act(5,Move.Watch);
            test(!camp.TryMeteor(12000),"respect ongoing activity");
            camp.SampleAt(5201);
            test(camp.TryMeteor(12000) && camp.Wishing && (pet.S95.EggMask&32)!=0,"camp meteor shower");
            test(camp.MakeWish(new Point(197,78)),"wish accepted");
            var stars=Shot(camp,3530);
            test(Difference(stars,sky,new Int32Rect(0,0,540,110))>320,"visible meteor trails");
            Export(stars,output,"Town95Wish");
            camp.SampleAt(8501);
            test(!camp.Wishing && !camp.TryMeteor(40000) && !camp.MakeWish(new Point()),"one shower per camp visit");
            Console.WriteLine("9.5 town: 18 new actions, trial outfits, study report, 12 s meteor delay, click-to-wish OK");
        }
    }
}
