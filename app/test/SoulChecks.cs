using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class SoulChecks
    {
        static void Click(Button b){b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        static void Snap(SoulWindow hub,string output,string name)
        {
            var r=hub.Root;r.Measure(new Size(742,552));r.Arrange(new Rect(0,0,742,552));r.UpdateLayout();
            var b=new RenderTargetBitmap(742,552,96,96,PixelFormats.Pbgra32);b.Render(r);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(b));
            using(var f=File.Create(Path.Combine(output,name+".png")))png.Save(f);
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            string old=Path.Combine(output,"..","baseline","latest65.json");
            string dir=Path.Combine(output,"soul-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);string path=Path.Combine(dir,"陪伴.json");
            if(File.Exists(old))File.Copy(old,path);
            var io=new Storage(dir);
            var d=io.Open(DateTime.Today);
            var prior=d.House.Copy();int points=d.Points,pageCount=d.Pages.Count,wear=d.Wear;
            var c=new Companion(d,()=>io.Save(d));
            var local=DateTime.Today.AddHours(13);
            c.LocalTime(local,0);c.Save();
            test(!io.Error && d.House.SamePlan(prior) && d.Points==points && d.Wear==wear && d.Pages.Count==pageCount,"7.0 load actual copy");
            var hub=new SoulWindow(art,c,new Rect(0,0,1200,800));
            Snap(hub,output,"Soul");
            hub.Page(1);Snap(hub,output,"Seasons7");
            for(int i=0;i<6;i++)
            {
                Click((Button)hub.F<System.Windows.Controls.Panel>("Clothes").Children[i]);
                test(c.Worn==i && d.Wear==wear && c.SpiritPose(0).Row==63,"suit "+i);
            }
            Click(hub.F<Button>("Original"));test(c.Worn==-1,"classic");Click(hub.F<Button>("Seasonal"));
            test(c.Worn>=0 && c.Worn<6,"seasonal");
            hub.Page(2);Snap(hub,output,"Weeks");string card=Path.Combine(output,"Week-"+Guid.NewGuid().ToString("N")+".png");
            hub.SaveCard(card);test(new FileInfo(card).Length>12000,"export weekly card");
            File.Copy(card,Path.Combine(output,"MemoryCard.png"),true);
            hub.Page(3);Snap(hub,output,"Smart");
            hub.Close();
            int[] rows={16,60,61,43};
            for(int k=1;k<=4;k++)
            {
                c.PreviewNap(k,0);
                test(c.Asleep && c.SpiritPose(11111).Row==rows[k-1],"nap "+k);
                c.Play(Move.Wake,13000);
            }
            var cold=new Sprites();var frozen=cold[new Frame(62,2)];cold.TrimSheets(Sprites.SampleTime+151000);
            test(!cold.SheetReady(55) && cold.SheetReady(0) && frozen.IsFrozen && cold[new Frame(62,2)]!=null,"release optional sheet and reuse");
            var sample=new Diary();sample.Visit(new DateTime(2026,12,28));sample.Page.Head=4;
            sample.Visit(new DateTime(2027,1,1));sample.Page.Wave=6;sample.Page.Berry=10;
            sample.Visit(new DateTime(2027,1,4));sample.Page.Berry=20;
            var week=new Week(sample,new DateTime(2026,12,28));
            test(week.Pats==4 && week.Count==2 && week.Snacks==10 && week.Days[0].Head==4,"correct Monday boundary");
            var auto=new Companion();auto.LocalTime(local,0);auto.Book.PresentedDay=1;
            auto.Tick(180000,null,null);test(auto.Asleep && !auto.AtHome(191000) && auto.AtHome(202000),"automatic return");
            auto.Book.Seven.Home=false;test(!auto.AtHome(204000),"home switch");
            var clinic=new Kinetics();
            for(int i=0;i<6;i++)clinic.Shake((i%2==0?1:-1)*52,24,i*96);
            test(clinic.Dizzy,"shake");clinic.Drop(0,750);test(!clinic.Dizzy && clinic.Advance(800,Move.Land,120)<-27,"high landing");
            test(Companion.ForProgram("Code.exe",true,0)==1 && Companion.ForProgram("Zotero",true,0)==2 &&
                Companion.ForProgram("Code",false,0)==0 && Companion.ForProgram("Code",true,1)==0 &&
                Companion.ForProgram("unknown",false,6)==2 && Companion.ForProgram("Chrome",true,0)==0,"app modes");
            var utc=DateTime.UtcNow;
            d.Seven.Deadline=utc.AddMinutes(5).Ticks;io.Save(d);
            var session=new Storage(dir);var newer=session.Open(local);
            var restored=new Companion(newer,()=>session.Save(newer));restored.RestoreClock(utc,100);
            test(restored.FocusEnd==300100 && newer.Points==points,"recover timer");restored.CloseClock(100);
            var paused=new Storage(dir).Open(local).Seven;
            test(paused.Deadline==0 && paused.PausedFocusMs==300000 && paused.ActiveFocusMinutes==25,"normal exit pauses legacy timer");
            File.Copy(path,path+".tmp");File.SetLastWriteTimeUtc(path+".tmp",DateTime.UtcNow.AddSeconds(1));
            test(new Storage(dir).Open(local).Points==points && !File.Exists(path+".tmp"),"recover validated transaction");
            File.WriteAllText(path+".tmp","invalid");File.SetLastWriteTimeUtc(path+".tmp",DateTime.UtcNow.AddSeconds(2));
            test(new Storage(dir).Open(local).Points==points,"ignore partial transaction");
            foreach(int day in new[]{100,365})
            {
                var dd=new Diary();dd.Visit(local.AddDays(1-day));dd.Visit(local);dd.PresentedDay=day;dd.Eggs=48;
                var pet=new Companion(dd,delegate{});pet.LocalTime(local,0);pet.Tick(3600,null,null);
                test(dd.Seven.Party==day && pet.Action==Move.Cheer && dd.Page.Moments().Contains(day.ToString()),"celebration "+day);
            }
            Console.WriteLine("7.0 suit and nap choices, album and weekly export, startup/crash/clock, milestone tests OK");
        }
        internal static void Live(Desktop desktop,Action<bool,string> test)
        {
            desktop.OpenMenu();Click(desktop.Controls.Find<Button>("Soul"));
            var hub=desktop.Extra as SoulWindow;
            test(hub!=null && hub.IsVisible && desktop.Controls==null && desktop.Buddy.Busy,"hub from menu");
            desktop.SessionRest(true);test(desktop.Away && !hub.IsVisible,"lock hides");desktop.SessionRest(false);
            test(!desktop.Away && hub.IsVisible,"unlock restores");
            Click(hub.F<Button>("Bond"));test(desktop.Extra is BondWindow,"to memory");desktop.Extra.Close();
            desktop.OpenExtra(0);Click(((SoulWindow)desktop.Extra).F<Button>("Toys"));
            test(desktop.Extra is PlayWindow,"to toy box");desktop.Extra.Close();
            desktop.OpenExtra(0);hub=(SoulWindow)desktop.Extra;
            Click((Button)hub.F<System.Windows.Controls.Panel>("Theatre").Children[2]);
            test(desktop.Extra==null && desktop.Buddy.Action==Move.Bake,"theatre works");
            Console.WriteLine("7.0 live hub, simulated session event, nested navigation and theatre OK");
        }
    }
}
