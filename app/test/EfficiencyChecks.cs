using System;
using System.Windows;
using System.Windows.Controls;

namespace Xiaobing
{
    internal static class EfficiencyChecks
    {
        static void Press(HouseWindow house,string name)
        {
            house.Btn(name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        internal static void Run(Sprites art,Action<bool,string> test)
        {
            var cold=new Sprites();
            test(cold.SheetReady(0) && cold.SheetReady(10) && !cold.SheetReady(11) &&
                !cold.SheetReady(32) && !cold.SheetReady(43),"optional animation sheets deferred at startup");
            var pose=new Frame(44,1);
            var teddy=cold[pose];
            test(cold.SheetReady(43) && cold.SheetReady(48) && !cold.SheetReady(32) &&
                teddy.IsFrozen && teddy==cold[pose],"first access decodes only requested sheet");
            test(cold.Style(pose,255,false)!=teddy && cold.Style(pose,0,false)==teddy,"dressed and plain actions distinct");
            var look=new Frame(9,3);
            for(int i=1;i<=215;i++)cold.Style(look,i,false);
            test(cold.OutfitCount==160 && cold.Style(look,215,false)==cold.Style(look,215,false),"bounded dressing cache");
            var companion=new Companion();
            var house=new HouseWindow(art,companion,new Rect(0,0,1280,720));
            test(house.Cadence==90,"idle home cadence");
            Press(house,"Edit");test(house.Cadence==0,"static decoration is event-driven");
            Press(house,"Cancel");Press(house,"OpenAlbum");test(house.Cadence==0,"static album is event-driven");
            Press(house,"Return");Press(house,"Water");test(house.Cadence==33 && house.V.BusyWater,"watering normal cadence");
            companion.Book.Link.Quality=0;test(house.Cadence==50,"economy mode");
            companion.Book.Link.Quality=2;test(house.Cadence==20,"fluid mode");
            companion.Book.Link.Quality=1;
            house.Suspend(true);test(house.Cadence==0 && house.V.BusyWater,"suspension preserves action");
            house.Suspend(false);test(house.Cadence==33 && house.V.BusyWater,"resume interrupted action");
            for(int n=0;n<86;n++)house.Tick(.05);
            test(companion.Book.House.Stage==1 && companion.Book.Page.Sprinkles==1,"resumed water credited once");
            house.Close();
            Console.WriteLine("Optional art decoding, outfit cap, room cadence and pause/resume OK");
        }
    }
}
