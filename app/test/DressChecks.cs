using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class DressChecks
    {
        static readonly Frame[] actions={
            new Frame(0,0),new Frame(3,2),new Frame(11,3),new Frame(1,5),
            new Frame(12,2),new Frame(19,3),new Frame(97,4),new Frame(13,4)
        };
        static readonly string[] captions={"静坐","击掌","摸头","迈步","草莓","牛奶","送心","晚安"};
        static void Print(DrawingContext d,string title,int x,int y,int size,Brush color)
        {
            var s=new FormattedText(title,System.Globalization.CultureInfo.CurrentUICulture,FlowDirection.LeftToRight,
                new Typeface("Microsoft YaHei UI"),size,color,1.0);
            d.DrawText(s,new Point(x-s.Width/2,y));
        }
        static void Board(Sprites art,Companion buddy,string dir,bool mixed)
        {
            int width=1040,height=mixed?700:1020;
            var visual=new DrawingVisual();
            using(var d=visual.RenderOpen())
            {
                d.DrawRectangle(PlayArt.Ink("#F4F8FF"),null,new Rect(0,0,width,height));
                if(!mixed){
                    Print(d,"小冰  8.0.2    ·    穿着新衣陪你玩",520,22,25,PlayArt.Ink("#14375B"));
                    for(int col=0;col<8;col++)Print(d,captions[col],72+col*128,77,17,PlayArt.Ink("#24587A"));
                }
                for(int row=0;row<(mixed?5:8);row++){
                    buddy.D8.Theme=mixed?new[]{0,0,2,5,7}[row]:row+1;
                    buddy.D8.Style=mixed?new[]{0,630,290,36,520}[row]:0;
                    buddy.Book.Wear=mixed && row==0?22:0;
                    for(int col=0;col<8;col++){
                        double x=8+128*col,y=(mixed?6:108)+row*(mixed?137:113);
                        d.DrawRoundedRectangle((col+row)%2==1?PlayArt.Ink("#E7F2FA"):Brushes.White,null,new Rect(x+3,y+2,122,mixed?132:110),12,12);
                        var f=actions[col];
                        d.DrawImage(art.DawnLook(f,buddy,false,320),new Rect(x+(mixed?4:12),y+1,mixed?120:104,mixed?130:112));
                    }
                }
            }
            var target=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);target.Render(visual);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(target));
            using(var file=File.Create(Path.Combine(dir,mixed?"Layered.png":"Costumes.png")))encoder.Save(file);
        }
        static byte[] TownPixels(Sprites art,Companion pet,int z,int sky)
        {
            pet.Book.House.Weather=sky;
            var scene=new DawnScene(art,pet,z);
            scene.FixedTime(13700);
            scene.Measure(new Size(540,330));scene.Arrange(new Rect(0,0,540,330));scene.UpdateLayout();
            var pic=new RenderTargetBitmap(540,330,96,96,PixelFormats.Pbgra32);pic.Render(scene);
            var data=new byte[540*330*4];pic.CopyPixels(data,540*4,0);return data;
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            var fox=new Companion();fox.LocalTime(DateTime.Today.AddHours(14),0);
            for(int z=3;z<6;z++){
                byte[] sunny=TownPixels(art,fox,z,1);
                test(sunny.Any(a=>a!=0) && sunny.SequenceEqual(TownPixels(art,fox,z,3)) &&
                     sunny.SequenceEqual(TownPixels(art,fox,z,2)),"clean outdoor panorama "+z);
            }
            int checkedFrames=0;
            for(int row=0;row<Sprites.Counts.Length;row++)
            for(int col=0;col<Sprites.Counts[row];col++){
                var f=new Frame(row,col);
                if(row<99){
                    test(art.Style(f,2,false)!=art[f] && art.Ensemble(f,32)!=art[f],"accessories persist "+f);
                }
                for(int suit=1;suit<=8;suit++){
                    fox.D8.Theme=suit;fox.D8.Style=suit*89;
                    Frame mapped=fox.Costumed(f);
                    var im=art.DawnLook(f,fox,false);
                    test(mapped.Row==98+suit && mapped.Column>=0 && mapped.Column<6 &&
                         im!=null && im.IsFrozen && im==art.DawnLook(f,fox,false),"retained "+f);
                    checkedFrames++;
                }
            }
            test(art.OutfitCount<=160,"bounded action cache");
            fox.D8.ClassicArt=true;
            fox.D8.Theme=7;fox.D8.Style=512;
            fox.PhotoFrame=new Frame(3,1);fox.Snapshot();
            fox.Outfit8(3,9);
            test(fox.Book.Page.PortraitTheme==7 && fox.Book.Page.PortraitStyle==512 &&
               art.DayLook(fox.Book.Page)==art.DressedAction(fox.PhotoFrame,7,512,false,false),"pinned style unchanged");
            var view=new PetView();view.SetScale(.54);
            view.SuitMotion(fox,new Frame(25,0),500);view.SuitMotion(fox,new Frame(4,2),690);
            Board(art,fox,output,false);Board(art,fox,output,true);
            Console.WriteLine("8.0.2: "+checkedFrames+" suit frames; outfit layers, diary, and pixel comparison across 3 outdoor rooms OK");
        }
    }
}
