using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class HabitatChecks
    {
        static void Click(HouseWindow w,string key){w.Btn(key).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        static void Shot(HouseWindow w,string output,string name)
        {
            w.Refresh();
            w.F<Border>("Toast").Visibility=Visibility.Collapsed;
            w.Root.Measure(new Size(896,672));w.Root.Arrange(new Rect(0,0,896,672));w.Root.UpdateLayout();
            var bmp=new RenderTargetBitmap(896,672,96,96,PixelFormats.Pbgra32);bmp.Render(w.Root);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bmp));
            using(var fs=File.Create(Path.Combine(output,name+".png")))encoder.Save(fs);
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            string folder=Path.Combine(output,"habitat-"+Guid.NewGuid().ToString("N"));
            var store=new Storage(folder);
            var now=DateTime.Today.AddHours(16);
            var d=store.Open(now);d.Points=55;d.Celebrated=2;d.PresentedDay=1;
            var b=new Companion(d,()=>store.Save(d));b.LocalTime(now,1);
            var home=d.House;home.X[4]=272;home.Stage=1;home.Watered=d.Through;
            var before=home.Copy();
            var w=new HouseWindow(art,b,new Rect(0,0,1240,810));
            var g=d.Habitat;
            test(home.SamePlan(before) && home.Stage==1 && !g.CanWater(d) && home.X.Length==13,"original sunflower and room retained");
            Click(w,"Room1");
            test(g.Active==1 && home.Visible(13,55) && !home.Visible(14,55),"aquarium layout");
            test(w.Board.Pick(new Point(706,262))==13,"aquarium alpha");
            w.Tap(new Point(706,262));w.Tick(4);w.Tick(2.2);
            test(w.V.Motion==Move.Aqua && w.V.Standing(13),"watch goldfish");
            Shot(w,output,"HabitatFish");
            Click(w,"Edit");w.Choose(13);Click(w,"Shrink");Click(w,"TurnLeft");
            test(w.Board.Plan.Angle(13)==-5 && w.Board.Plan.Poses.Scale[13]==1,"tank resize and turn");
            Shot(w,output,"HabitatEdit");
            Click(w,"Undo");Click(w,"Commit");
            test(home.Poses.Scale[13]==1 && home.Angle(13)==0,"independent undo");
            Click(w,"Edit");w.Choose(13);Click(w,"TurnLeft");Click(w,"StoreItem");Click(w,"Cancel");
            test(home.Visible(13,55) && home.Angle(13)==0,"cancel preview");
            Click(w,"Room2");test(home.Visible(14,55),"kitchen layout");
            w.Tap(new Point(152,277));w.Tick(4);w.Tick(2.3);
            test(w.V.Motion==Move.Bake && g.Treats==0,"baking with no early grant");
            Shot(w,output,"HabitatBake");
            w.Tick(8);test(w.V.Motion==Move.Parcel && g.Treats==1 && !g.Offer(d),"daily pastry");
            Click(w,"Room0");test(home.SamePlan(before) && home.Stage==1 && home.Watered==d.Through,"original house intact");
            Click(w,"Garden");Shot(w,output,"HabitatPlants");w.SelectPlant(3);
            Click(w,"Water");w.Tick(4);w.Tick(2.3);
            test(g.Pot.Stage==1 && !g.CanWater(d) && home.Stage==1 && d.Points==57,"separate watering");
            for(int day=0;day<4;day++)
            {
                d.Visit(now.AddDays(day));
                for(int i=1;i<=3;i++)
                {
                    g.Plant=i;
                    if(i!=3 || day!=0)test(g.Water(d)==2,"each pot once per day");
                    test(g.Water(d)==-1 && g.Pot.Stage==day+1,"no repeat watering");
                }
            }
            test(g.TotalBlooms(home)==3 && home.Stage==1 && !g.CanWater(d),"all new species bloom");
            home.Weather=4;test(home.Sky(0)==4,"cloudy");
            home.Weather=5;test(home.Sky(3)>=1 && home.Sky(3)<=4,"rolling weather");
            b.Save();
            var again=new Storage(folder).Open(now.AddDays(3));
            again.Habitat.Bind(again.House);
            test(again.Habitat.TotalBlooms(again.House)==3 && again.Habitat.Treats==1 && again.House.SamePlan(before),"ecology roundtrip");
            again.Habitat.Enter(again,1);
            test(again.House.Poses.Scale[13]==1 && again.House.X.Length==13 && again.House.Stage==1,"stored layouts");
            for(int i=0;i<15;i++)
            {
                var edit=new Decorator(new Diary{Points=150});
                edit.Select(i);
                if(!edit.Draft.Visible(i,150))edit.Toggle();
                foreach(int boundary in new[]{-500,1200})
                {
                    edit.Move(boundary,boundary);edit.Adjust(3,boundary);
                    var box=edit.Draft.Spin(i).TransformBounds(edit.Draft.Bounds(i));
                    test(edit.Draft.Valid() && new Rect(0,0,864,486).Contains(box),"transformed furniture kept in room");
                }
            }
            w.Close();Console.WriteLine("7.0 habitat, four plants, 3 layouts, aquarium, daily bakery and bounds OK");
        }
    }
}
