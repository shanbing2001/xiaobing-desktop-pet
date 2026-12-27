using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class ClassicSceneChecks
    {
        static BitmapSource Render(FrameworkElement view)
        {
            var size=new Size(view.Width,view.Height);
            view.InvalidateVisual();view.Measure(size);view.Arrange(new Rect(size));view.UpdateLayout();
            var b=new RenderTargetBitmap((int)size.Width,(int)size.Height,96,96,PixelFormats.Pbgra32);
            b.Render(view);b.Freeze();return b;
        }
        static int Delta(BitmapSource a,BitmapSource b)
        {
            int[] x=new int[a.PixelWidth*a.PixelHeight],y=new int[x.Length];
            a.CopyPixels(x,a.PixelWidth*4,0);b.CopyPixels(y,b.PixelWidth*4,0);
            int n=0;for(int i=0;i<x.Length;i++)if(x[i]!=y[i])n++;
            return n;
        }
        static int Actors(Drawing drawing)
        {
            var image=drawing as ImageDrawing;
            if(image!=null)return image.Rect.Width==160 && image.Rect.Height==173?1:0;
            var group=drawing as DrawingGroup;
            int n=0;if(group!=null)foreach(var child in group.Children)n+=Actors(child);
            return n;
        }
        static void Board(BitmapSource[] frames,string output)
        {
            var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen()){
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(232,245,255)),null,new Rect(0,0,1134,1062));
                for(int i=0;i<6;i++){
                    var rect=new Rect(18+558*(i%2),18+348*(i/2),540,330);
                    dc.DrawRoundedRectangle(Brushes.White,new Pen(Brushes.White,7),rect,18,18);
                    dc.DrawImage(frames[i],rect);
                }
            }
            var bitmap=new RenderTargetBitmap(1134,1062,96,96,PixelFormats.Pbgra32);bitmap.Render(visual);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));
            using(var file=File.Create(Path.Combine(output,"ClassicScenes.png")))png.Save(file);
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            var fox=new Companion();fox.LocalTime(DateTime.Today.AddHours(14),0);
            fox.D8.ClassicArt=false; // Older saves can still contain this flag.
            var scene=new DawnScene(art,fox,1);
            scene.FixedTime(24000);scene.Act(1,Move.Draw);scene.SampleAt(70);
            scene.TryOn(1,0);var original=Render(scene);
            test(Actors(VisualTreeHelper.GetDrawing(scene))==1,"single character during outfit transition");
            scene.TryOn(28,204);var other=Render(scene);
            test(Delta(original,other)>500,"changed preview appears immediately");
            scene.TryOn(1,0);
            test(Delta(original,Render(scene))==0 && fox.D8.Theme==0,"trial round trip leaves no previous outfit");
            scene.TryOn(-1,0);fox.D8.Theme=1;
            test(Delta(original,Render(scene))==0,"preview and worn outfit match");
            fox.D8.Theme=0;scene.Act(-1,Move.Idle);
            var idle=Render(scene);scene.LookToward(new Point(45,148));
            test(Delta(idle,Render(scene))>250,"classic idle gaze follows the pointer");
            scene.LookToward(null);
            test(Delta(idle,Render(scene))==0,"gaze clears on leave");
            var card=new Image();var icons=new ClassicSceneIcons();
            var pose=new Frame(3,2);icons.Add(card,pose);
            for(int n=0;n<Companion.Wardrobe8.Length;n++){
                fox.D8.Theme=n;fox.D8.Style=n==0?0:264;
                icons.Refresh(art,fox);
                test(card.Source==art.DawnLook(pose,fox,false),"refresh menu outfit "+n);
                var photo=new DayPage();photo.Portrait(pose,0,false,true,false,fox);
                test(!photo.PortraitRig && art.DayLook(photo)==card.Source,"new classic diary portrait "+n);
                photo.PortraitRig=true;fox.D8.Theme=0;fox.D8.Style=0;
                test(art.DayLook(photo)==card.Source && photo.PortraitRig,"historical portrait retained "+n);
            }
            fox.Book.Points=30;
            var visit=new HouseVisit(fox);
            var room=new RoomView(art,visit);
            var oldWall=Render(room);
            fox.D8.Theme=28;
            fox.Book.Page.Portrait(new Frame(13,4),0,true,true,true,fox);
            fox.D8.Theme=0;
            test(Delta(oldWall,Render(room))>55,"wall frame updates after pinning an album picture");
            test(art.DayLook(fox.Book.Page)==art.ClassicLook(new Frame(13,4),28,0,0,0,true,true),
                "pinned portrait preserves bed and outfit");
            fox.Book.Page.Portrait(pose,0,false,true,false,fox);
            test(Delta(oldWall,Render(room))==0,"wall frame updates when replacing today's picture");
            foreach(var view in new FrameworkElement[]{new RoomView(art,visit),new WorldView(art,visit,0),
                new LawnView(art,fox){Game=new GardenRun(GameKind.Snow,12)}}){
                fox.D8.Theme=0;var before=Render(view);
                fox.D8.Theme=10;test(Delta(before,Render(view))>500,"refresh "+view.GetType().Name);
                fox.D8.Theme=0;test(Delta(before,Render(view))==0,"no stale outfit "+view.GetType().Name);
            }
            var photos=new BitmapSource[6];
            int[] themes={27,10,11,13,8,16,17,18,20,21,26,28};
            for(int i=0;i<12;i++){
                var s=new DawnScene(art,fox,i);s.FixedTime(24000);
                s.TryOn(themes[i],0);s.StartRoute100();
                s.SampleAt(i==1?7050:i==6 || i==8?10350:5140);
                var image=Render(s);
                test(s.Acting && Actors(VisualTreeHelper.GetDrawing(s))==1,"classic free route "+i);
                int k=Array.IndexOf(new[]{0,1,6,8,10,11},i);
                if(k>=0)photos[k]=image;
            }
            Board(photos,output);
            Console.WriteLine("Classic scenes: outfits, diary, gaze, garden, rooms and 12 routes.");
        }
    }
}
