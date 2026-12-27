#if VERIFY
using System;
using System.IO;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Forms=System.Windows.Forms;

namespace Xiaobing
{
    internal static class Focus106Checks
    {
        static void Click(Button button){button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        static void Layout(FrameworkElement root)
        {
            root.Measure(new Size(root.Width,root.Height));
            root.Arrange(new Rect(0,0,root.Width,root.Height));
            root.UpdateLayout();
        }
        static void Snap(FrameworkElement root,string folder,string name,int scale)
        {
            Layout(root);
            double s=scale*.01;
            var bitmap=new RenderTargetBitmap((int)Math.Ceiling(root.Width*s),(int)Math.Ceiling(root.Height*s),
                96*s,96*s,PixelFormats.Pbgra32);
            bitmap.Render(root);
            var png=new PngBitmapEncoder();
            png.Frames.Add(BitmapFrame.Create(bitmap));
            using(var fs=File.Create(Path.Combine(folder,"Focus"+name+scale+".png")))png.Save(fs);
        }
        static void Inside(FrameworkElement root,FrameworkElement element,Action<bool,string> test)
        {
            Rect bounds=element.TransformToAncestor(root).TransformBounds(new Rect(0,0,element.ActualWidth,element.ActualHeight));
            test(bounds.Left>=-1 && bounds.Top>=-1 && bounds.Right<=root.ActualWidth+1 &&
                bounds.Bottom<=root.ActualHeight+1 && bounds.Width>0 && bounds.Height>0,
                element.Name+" within parent "+bounds+" vs "+root.RenderSize);
        }
        static void Logic(string folder,Action<bool,string> test)
        {
            var unused=new Companion();
            test(unused.PreferredFocusMinutes==45 && unused.FocusMode==FocusMode106.Ready,"default 45");
            int value;
            foreach(string invalid in new[]{null,""," ","-5","0","181","0450","10.0","1e2","45.5","30 分钟","+4","1a","\t0\n"})
                test(!FocusClock106.Parse(invalid,out value),"invalid minutes "+invalid);
            test(FocusClock106.Parse(" １２３ ",out value) && value==123,"Chinese full-width input");
            foreach(int invalid in new[]{0,-1,181,int.MaxValue})
                test(!unused.BeginFocus(0,invalid) && !unused.ChooseFocusMinutes(invalid) && unused.FocusEnd==0 &&
                    unused.PreferredFocusMinutes==45,"invalid value leaves clock alone");
            var date=new DateTime(2026,12,28,13,0,0);
            foreach(int n in new[]{1,15,25,45,60,73,90,124,180})
            {
                var pet=new Companion();
                long start=110,stop=start+n*60000L;
                var utc=DateTime.UtcNow;
                pet.SetAlarm(13,utc);
                long alarm=pet.Book.AlarmUtc;
                test(pet.BeginFocus(start,n) && pet.FocusEnd==stop && pet.SessionFocusMinutes==n &&
                    pet.PreferredFocusMinutes==n && pet.Line(start).Contains(n.ToString()),"start "+n);
                test(!pet.BeginFocus(start+200,9) && pet.FocusEnd==stop,"cannot replace active session");
                test(pet.Remaining(start)==n.ToString("00")+":00" && pet.Remaining(stop-1)=="00:01","display "+n);
                test(!pet.CompleteFocus(stop-1),"not early "+n);
                test(pet.ChangeFocus(start+22401,FocusMode106.Running,0) && pet.FocusMode==FocusMode106.Paused &&
                    pet.Book.Seven.Deadline==0 && pet.FocusLeft(stop*2)==n*60000L-22401,"freeze exact remainder");
                test(!pet.CompleteFocus(stop*2,true) && pet.Book.Page.Focus==0,"paused has no credit");
                test(pet.ChangeFocus(stop*2,FocusMode106.Paused,0) && pet.FocusEnd==stop*2+n*60000L-22401,"resume exact remainder");
                test(pet.CompleteFocus(pet.FocusEnd) && pet.CompletedFocusMinutes==n &&
                    pet.Book.Page.Focus==1 && pet.Book.Page.FocusTotal==n && pet.Book.AlarmUtc==alarm,"actual minutes and independent alarm");
                test(!pet.CompleteFocus(stop*4) && pet.Book.Page.Focus==1 && pet.Book.Seven.Deadline==0 &&
                    !pet.ChangeFocus(stop*4,FocusMode106.Running,0),"no duplicates or stale click "+n);
                pet.Focus(stop*4);pet.StopFocus(stop*4+12);
                test(pet.FocusMode==FocusMode106.Ready && pet.Book.Page.FocusTotal==n,"early stop earns nothing");
            }
            string sample=Path.Combine(folder,"focus106-"+Guid.NewGuid().ToString("N"));
            var store=new Storage(sample);
            var data=store.Open(date);
            data.Page.Focus=2;
            data.Seven.FocusMinutes=0;
            var utcNow=DateTime.UtcNow;
            data.Seven.Deadline=utcNow.AddMinutes(5).Ticks;
            store.Save(data);
            string file=Path.Combine(sample,"陪伴.json");
            string legacy=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(file),
                "\"(FocusMinutes|ActiveFocusMinutes|PausedFocusMs)\":-?[0-9]+,","");
            test(!legacy.Contains("FocusMinutes")&&!legacy.Contains("PausedFocusMs"),"old save has no duration fields");
            File.WriteAllText(file,legacy);
            var recovered=store.Open(date);
            var buddy=new Companion(recovered,()=>store.Save(recovered));
            buddy.LocalTime(date,0);buddy.RestoreClock(utcNow,200);
            test(buddy.PreferredFocusMinutes==45 && buddy.SessionFocusMinutes==25 &&
                buddy.Remaining(200)=="05:00" && recovered.Page.FocusTotal==50,"legacy clock preserves duration and history");
            test(buddy.CompleteFocus(300200,true) && recovered.Page.FocusTotal==75 && recovered.Page.Focus==3,"legacy completion");
            buddy.Focus(310000);
            test(buddy.SessionFocusMinutes==45 && buddy.Remaining(310000)=="45:00","next session uses 45");
            buddy.CloseClock(340045);
            test(!store.Error && recovered.Seven.Deadline==0 && recovered.Seven.PausedFocusMs==2669955,"exit freezes exact duration");
            var next=store.Open(date);
            var restart=new Companion(next,()=>store.Save(next));
            restart.LocalTime(date,0);restart.RestoreClock(utcNow.AddHours(2),400);
            test(restart.FocusMode==FocusMode106.Paused && restart.Remaining(800)=="44:30","paused state survives reboot");
            restart.Focus(1234);
            test(restart.FocusEnd==1234+2669955 && restart.CompleteFocus(restart.FocusEnd,true),"paused round resumed and completed");
            test(next.Page.FocusTotal==120 && next.Page.Focus==4 && next.Page.Text().Contains("120 分钟"),"diary merges 25 and 45 minute rounds");
            var summary=new Week(next,date);
            test(summary.Focus==4 && summary.FocusMinutes==120 && summary.Title.Contains("120 分钟"),"weekly keepsake uses actual minutes");
            var recent=MailDay.Recent(next.Bond);
            test(recent.Count==1 && recent[0].FocusTotal==120 && recent[0].Facts().Contains("专注 120 分钟"),"letter exact historical time");
            var mail=new MailDay{Date=next.Through,Focus=2};
            mail.Add(new MailDay{Focus=4,FocusMinutes=121},new MailDay{Focus=3,FocusMinutes=76});
            test(mail.FocusTotal==95 && mail.Focus==3,"paused mail excludes missed sessions");
            recent.Add(new MailDay{Date=Diary.Stamp(date.AddDays(1)),Focus=1,FocusMinutes=17});
            test(MailPeriod.Group(recent,false).Single().Total.FocusTotal==137 &&
                MailPeriod.Group(recent,true).Single().Total.FocusTotal==137,"actual weekly and monthly totals");
            restart.BeginFocus(4000000,73);
            var loaded=store.Open(date);
            var crash=new Companion(loaded,()=>store.Save(loaded));
            var until=new DateTime(loaded.Seven.Deadline,DateTimeKind.Utc);
            crash.RestoreClock(until.AddMinutes(-62),100);
            test(crash.FocusEnd==3720100 && crash.SessionFocusMinutes==73,"long session crash recovery");
            crash.StopFocus(200);
            var final=store.Open(date);test(final.Seven.FocusMinutes==73 && final.Seven.ActiveFocusMinutes==0 &&
                final.Page.FocusTotal==120,"remember choice separately from canceled session");
            var bad=new Companion();
            bad.Book.Seven.FocusMinutes=-7;bad.Book.Seven.Deadline=utcNow.AddHours(12).Ticks;
            bad.RestoreClock(utcNow,0);
            test(bad.FocusEnd==0 && bad.Book.Seven.Deadline==0 && bad.PreferredFocusMinutes==45,"corrupt future deadline rejected");
            bad.Book.Seven.ActiveFocusMinutes=3;bad.Book.Seven.PausedFocusMs=181000;
            bad.RestoreClock(utcNow,0);test(bad.FocusMode==FocusMode106.Ready,"corrupt pause rejected");
            bad.Book.Seven.Deadline=utcNow.AddDays(-2).Ticks;bad.RestoreClock(utcNow,0);
            test(!bad.CompleteFocus(120000,true) && bad.Book.Page.Focus==0,"stale prior deadline rejected");
            var crossing=new Diary();crossing.Visit(date);
            var late=new Companion(crossing,delegate{});
            late.LocalTime(date,0);late.BeginFocus(0,65);
            late.LocalTime(date.AddDays(1),3900000);
            late.CloseClock(3900000);
            test(crossing.Pages.Count==2 && crossing.Pages[0].Focus==0 && crossing.Page.FocusTotal==65 &&
                crossing.Seven.Deadline==0 && crossing.Seven.PausedFocusMs==0,"midnight completion belongs to finishing date, even on exit");
            late.BeginFocus(4000000,15);
            late.ChangeFocus(4010000,FocusMode106.Running,0);late.StopFocus(7000000);
            test(crossing.Page.FocusTotal==65 && late.FocusMode==FocusMode106.Ready,"canceled pause leaves previous totals intact");
            late.BeginFocus(7000000,45);
            late.ChangeFocus(7000000+2700000,FocusMode106.Running,0);
            test(crossing.Page.FocusTotal==110 && late.FocusMode==FocusMode106.Ready,"pause on deadline credits exactly once");
        }
        static void Editor(Sprites art,string folder,Action<bool,string> test)
        {
            var buddy=new Companion();long time=0;int dismiss=0;
            var menu=new Panel(buddy,art,()=>time,2,()=>dismiss++,delegate{},delegate{});
            var root=menu.Root;
            var options=menu.Find<Button>("FocusOptions");var quick=menu.Find<Button>("Focus");
            Snap(root,folder,"Menu",100);
            test(menu.Find<TextBlock>("Timer").Text.Contains("45"),"quick menu shows default");
            Click(options);
            var input=menu.Find<TextBox>("FocusInput");
            var start=menu.Find<Button>("FocusStart");
            var choices=menu.Find<UniformGrid>("FocusPresets");
            foreach(int scale in new[]{100,125,150,200})
            {
                Snap(root,folder,"Picker",scale);
                Inside(root,start,test);Inside(root,input,test);Inside(root,choices,test);
            }
            foreach(Button preset in choices.Children)
            {
                Click(preset);test(input.Text==preset.Content.ToString() && start.IsEnabled,"preset "+preset.Content);
            }
            input.Text="181";Click(start);test(!start.IsEnabled && buddy.FocusEnd==0 && dismiss==0,"invalid input rejected");
            input.Text="42";Click(menu.Find<Button>("FocusMore"));test(input.Text=="43","plus one minute");
            Click(menu.Find<Button>("FocusLess"));Click(menu.Find<Button>("FocusSave"));
            test(buddy.PreferredFocusMinutes==42 && buddy.FocusEnd==0 && menu.Find<TextBlock>("Timer").Text.Contains("42"),"remember without starting");
            Click(options);input.Text="61";Click(menu.Find<Button>("FocusBack"));
            test(buddy.PreferredFocusMinutes==42,"back discards draft");
            Click(options);input.Text="180";Click(start);
            test(dismiss==1 && buddy.FocusEnd==10800000 && buddy.PreferredFocusMinutes==180,"start custom 180");
            menu.Refresh();time=1111;menu.Refresh();
            Snap(root,folder,"Active",100);
            test(menu.Find<TextBlock>("TimerAction").Text=="暂停","quick pause affordance");
            Click(quick);menu.Refresh();
            test(buddy.FocusMode==FocusMode106.Paused && menu.Find<TextBlock>("TimerAction").Text=="继续","quick resume affordance");
            Click(quick);menu.Refresh();Click(options);menu.Refresh();
            test(buddy.FocusMode==FocusMode106.Ready && buddy.Book.Page.Focus==0,"end without reward");
            Click(options);Click((Button)choices.Children[2]);Click(start);menu.Refresh();
            time+=45*60000;buddy.CompleteFocus(time,true);Click(quick);
            test(buddy.FocusMode==FocusMode106.Ready,"expired quick action cannot restart");
        }
        static void Views(Sprites art,string folder,Action<bool,string> test)
        {
            var desktop=new Desktop(new Storage(Path.Combine(folder,"lab106-"+Guid.NewGuid().ToString("N"))));
            var buddy=desktop.Buddy;
            var area=new Rect(0,0,1280,720);
            var lab=new LinkWindow(desktop,art,buddy,area,false,new Point());
            lab.Page(6);
            var bar=lab.Body.Children.OfType<FocusBar106>().Single();
            var input=(TextBox)bar.Children.OfType<Border>().Single().Child;
            var start=bar.Children.OfType<Button>().Single(b=>b.Name=="Start106");
            foreach(int scale in new[]{100,125,150,200}){
                Snap(lab.Root,folder,"Research",scale);Inside(lab.Root,input,test);Inside(lab.Root,start,test);
            }
            input.Text="abc";test(!start.IsEnabled,"research rejects malformed duration");
            input.Text="77";Click(start);test(buddy.SessionFocusMinutes==77 && start.Content.ToString()=="暂停","research starts");
            Click(start);test(buddy.FocusMode==FocusMode106.Paused,"research pauses");
            lab.Close();
            var desk=new StudioWindow(art,buddy,()=>desktop.FocusNow106,area,1);
            var shared=(FocusBar106)desk.F<Border>("FocusHost106").Child;
            var go=shared.Children.OfType<Button>().Single(b=>b.Name=="Start106");
            var stop=shared.Children.OfType<Button>().Single(b=>b.Name=="Stop106");
            test(go.Content.ToString()=="继续" && desk.F<TextBox>("Minutes").Text=="30","studio independent 30 min alarm");
            Click(go);test(buddy.FocusMode==FocusMode106.Running && buddy.SessionFocusMinutes==77,"cross-view resume");
            Click(desk.Btn("Hour"));Click(desk.Btn("Alarm"));
            test(buddy.Book.AlarmUtc!=0 && buddy.FocusEnd>0,"two concurrent timers");
            Snap(desk.Root,folder,"DeskRunning",100);
            Click(stop);test(buddy.FocusEnd==0 && buddy.Book.AlarmUtc!=0,"end focus keeps experiment");
            foreach(int scale in new[]{100,125,150,200}){
                Snap(desk.Root,folder,"Desk",scale);Inside(desk.Root,go,test);
                Inside(desk.Root,desk.F<CheckBox>("Quiet"),test);
            }
            var choose=shared.Children.OfType<UniformGrid>().Single();
            Click((Button)choose.Children[2]);Click(go);test(buddy.SessionFocusMinutes==45,"return to default");
            Click(stop);desk.Close();
            desktop.Close();
        }
        static void Tray(string folder,Action<bool,string> test)
        {
            var host=new Desktop(new Storage(Path.Combine(folder,"tray106-"+Guid.NewGuid().ToString("N"))));
            var type=typeof(Desktop);const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
            var menu=new Forms.ContextMenuStrip();
            type.GetField("trayMenu",flags).SetValue(host,menu);
            type.GetMethod("AddFocusTray106",flags).Invoke(host,null);
            var item=(Forms.ToolStripMenuItem)menu.Items["Focus106"];
            Action open=()=>typeof(Forms.ContextMenuStrip).GetMethod("OnOpening",flags)
                .Invoke(menu,new object[]{new CancelEventArgs()});
            Action<Forms.ToolStripItem> click=button=>{
                button.PerformClick();
                Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Background,new Action(delegate{}));
            };
            open();test(item.Enabled && item.DropDownItems[0].Text.Contains("45"),"tray default");
            click(((Forms.ToolStripMenuItem)item.DropDownItems[2]).DropDownItems[3]);
            test(host.Buddy.SessionFocusMinutes==60 && host.Buddy.FocusMode==FocusMode106.Running,"tray direct preset");
            open();click(item.DropDownItems[0]);test(host.Buddy.FocusMode==FocusMode106.Paused,"tray pause");
            open();click(item.DropDownItems[0]);test(host.Buddy.FocusMode==FocusMode106.Running,"tray resume");
            open();click(item.DropDownItems[1]);test(host.Buddy.FocusMode==FocusMode106.Ready && host.Buddy.Book.Page.Focus==0,"tray stop");
            host.Close();
        }
        internal static void Run(string output,Action<bool,string> test)
        {
            Logic(output,test);
            var art=new Sprites();
            Editor(art,output,test);
            Views(art,output,test);
            Tray(output,test);
            Console.WriteLine("Focus 10.6: default, custom, legacy, recovery, elapsed totals, pause and UI checks passed");
        }
    }
}
#endif
