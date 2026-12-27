using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class LifeChecks
    {
        static Companion At(int hour)
        {
            var d=new Diary{PresentedDay=1};
            var now=new DateTime(2026,12,14,hour,0,0);
            d.Visit(now);d.LastMorning=d.LastNight=d.Through;
            var f=new Companion(d,delegate{});f.LocalTime(now,0);return f;
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            var earlier=Path.Combine(output,"..","baseline","latest62.json");
            string folder=Path.Combine(output,"life-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
            if(File.Exists(earlier))File.Copy(earlier,Path.Combine(folder,"陪伴.json"));
            var io=new Storage(folder);var d=io.Open(DateTime.Today);
            test(!io.Error && d.Life!=null && d.Life.Pace==1 && d.Life.Enabled && d.Life.Chase && d.Life.Bedtime && d.KeepsakeMask==0,"6.2 opens");
            var home=d.House.Copy();int points=d.Points,pages=d.Pages.Count,wear=d.Wear;
            d.Life.Chase=false;d.Life.Pace=2;io.Save(d);
            var copy=new Storage(folder).Open(DateTime.Today);
            test(copy.Points==points && copy.Pages.Count==pages && copy.Wear==wear && copy.House.SamePlan(home) &&
                copy.House.Stage==home.Stage && copy.Life.Pace==2 && !copy.Life.Chase,"life options round trip, house preserved");
            for(int h=0;h<24;h++)
                test(At(h).LifePeriod==(h<6?5:h<9?0:h<11?1:h<14?2:h<18?3:h<22?4:5),"period "+h);
            for(int k=0;k<6;k++)
            {
                var pet=At(12);
                pet.PerformScene(k,10);
                test(pet.Tick(80,null,null).Row==49+k && pet.Book.Points==0 && pet.Book.KeepsakeMask==0,"preview no award");
                for(int j=0;j<6;j++)test(art[new Frame(49+k,j)]!=null,"animation cell");
            }
            var x=At(9);test(x.LifeMood==0,"calm");
            x.Play(Move.Rub,1000);test(x.LifeMood==3 && x.Book.Life.Pending>0 && x.Book.Points==2 && x.Book.Page.Moments().Contains("给你留"),"first touch");
            x.Tick(4000,null,null);test(x.Action==Move.Idle,"gift waits");
            x.Tick(8100,null,null);test(x.Action==Move.Parcel && x.Book.Life.Pending==0 && x.Line(8100).Contains("冬雪结晶"),"gift arrives");
            x.Tick(16000,null,null);test(x.Action==Move.Idle && x.LifeMood==3,"returns to affection");
            x.Play(Move.Milk,17000);test(x.LifeMood==1,"happy");
            x.Play(Move.Tail,20000);test(x.LifeMood==2,"curious");
            x.LocalTime(new DateTime(2026,12,14,9,16,0),980000);test(x.LifeMood==0,"positive feeling settles");
            x.Focus(981000);test(x.LifeMood==5,"focus first");
            var n=At(23);test(n.LifeMood==4,"night mood");
            test(n.Tick(35100,null,null).Row==53 && n.Tick(41000,null,null).Row==51 && !n.Asleep,"ritual");
            n.Tick(45000,null,null);test(n.InBed,"return to nest");
            n.Tick(45900,100,90);test(n.Action==Move.Wake,"wake on movement");
            n=At(23);n.Book.Life.Bedtime=false;test(n.Tick(35100,null,null).Row!=53,"independent ritual switch");
            n=At(23);n.Tick(36000,null,null);test(n.Tick(38000,250,300).Row!=51,"cancel bedtime");
            var auto=At(12);auto.AutoNap=false;auto.Tick(80000,null,null);
            test(auto.Book.Page.Moments().Length>0 && auto.Book.Points==0 && auto.Book.KeepsakeMask==0 && auto.Book.Page.Meals==0,"autonomous no reward");
            for(int i=0;i<5;i++)
            {
                var b=At(12);
                if(i==0)b.Busy=true;
                if(i==1)b.Book.MutedInvites=true;
                if(i==2)b.Book.Life.Enabled=false;
                if(i==3)b.Focus(0);
                if(i==4)b.Desk(2,0);
                b.Tick(81000,null,null);test(b.Book.Page.Moments().Length==0,"suppress autonomous "+i);
            }
            var quiet=At(12);quiet.AutoNap=false;quiet.Book.Life.Pace=0;quiet.ResetPace();
            quiet.Tick(82000,null,null);test(quiet.Book.Page.Moments()=="","low frequency");
            var energetic=At(12);energetic.Book.Life.Pace=2;energetic.ResetPace();
            energetic.Tick(44000,null,null);test(energetic.Book.Page.Moments()!="","high frequency");
            var room=At(12);room.RoomPat();test(room.Book.LastKeepsake>=0 && room.Book.Points==0 && room.LifeMood==3,"pat at home");
            Console.WriteLine("6.5 migration, six scenes, time, moods and suppression OK: {0} points, {1} pages, plant {2}",points,pages,home.Stage);
        }
        static void Shot(LifeWindow panel,string output,string file)
        {
            var r=panel.Root;
            r.Measure(new Size(674,555));r.Arrange(new Rect(0,0,674,555));r.UpdateLayout();
            var bmp=new RenderTargetBitmap(674,555,96,96,PixelFormats.Pbgra32);bmp.Render(r);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bmp));
            using(var stream=File.Create(Path.Combine(output,file+".png")))encoder.Save(stream);
        }
        static void Click(Button b){b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        internal static void Live(Desktop host,string output,Action<bool,string> test)
        {
            host.OpenMenu();Click(host.Controls.Find<Button>("Life"));
            var ui=host.Journal;test(ui!=null && host.Controls==null && host.Buddy.Busy,"menu journal");
            host.OpenSettings();test(host.Settings==null,"one panel");
            host.HideFor(5);test(!ui.IsVisible && host.Away,"hide journal");
            host.Reveal();test(ui.IsVisible && !host.Away,"restore journal");
            Shot(ui,output,"LifePage");Click(ui.F<Button>("Tab1"));Shot(ui,output,"LifeBox");
            Click(ui.F<Button>("Tab2"));Shot(ui,output,"LifeTime");
            ui.F<ComboBox>("Pace").SelectedIndex=2;test(host.Buddy.Book.Life.Pace==2,"save setting");
            ui.F<ComboBox>("Pace").SelectedIndex=1;
            Click(ui.F<Button>("Tab0"));
            int before=host.Buddy.Book.Points;
            Click((Button)ui.F<System.Windows.Controls.Panel>("Clips").Children[0]);
            test(host.Journal==null && host.Buddy.Action==Move.BrushFur && host.Buddy.Book.Points==before,"replay from journal");
            Console.WriteLine("6.5 journal WPF, hide/return, controls and replay OK");
        }
    }
}
