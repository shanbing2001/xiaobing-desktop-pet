using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ActionTest=System.Action<bool,string>;

namespace Xiaobing
{
    internal static class CareChecks
    {
        internal static void Run(string output,ActionTest test)
        {
            var prefs=new CareOptions();
            int m;
            test(CareOptions.ParseClock("7:05",out m) && m==425 && CareOptions.Clock(m)=="07:05","morning");
            test(CareOptions.ParseClock("23：59",out m) && m==1439,"fullwidth colon");
            test(!CareOptions.ParseClock("24:10",out m) && !CareOptions.ParseClock("25",out m),"bad time");
            var friday=new DateTime(2026,12,25);
            prefs.Schedule=true;prefs.Weekdays=true;
            for(int dayIndex=0;dayIndex<7;dayIndex++)
            for(int minute=0;minute<1440;minute++)
            {
                var now=friday.AddDays(dayIndex).AddMinutes(minute);
                bool weekday=(minute<420?now.AddDays(-1):now).DayOfWeek!=DayOfWeek.Saturday &&
                             (minute<420?now.AddDays(-1):now).DayOfWeek!=DayOfWeek.Sunday;
                test((prefs.QuietStart(now)!=DateTime.MinValue)==(weekday && (minute<420 || minute>=1350)),"weekly minute");
            }
            prefs.Start=540;prefs.End=600;prefs.Weekdays=false;
            test(prefs.QuietStart(friday.AddHours(9))!=DateTime.MinValue && prefs.QuietStart(friday.AddHours(10))==DateTime.MinValue,"scheduled boundaries");
            test(prefs.SetRule("  Code.EXE ",1) && prefs.RuleFor("coDE")==1,"name match");
            test(!prefs.SetRule("*.EXE",1) && !prefs.SetRule(@"C:\Windows\app.exe",1),"filename only");
            test(prefs.SetRule("code",3) && prefs.Apps.Count==1,"duplicate rule updated");
            var gate=new CareGate();var quiet=new QuietTime();
            gate.Sample(prefs,friday.AddHours(9),"code");
            test(gate.Hide(quiet) && gate.Mode==3,"DND suppress");
            gate.Resume();gate.Sample(prefs,friday.AddHours(9.5),"CODE");
            test(!gate.Hide(quiet) && gate.Mode==0,"override for one period");
            gate.Sample(prefs,friday.AddDays(1).AddHours(9),"another");
            test(gate.Hide(quiet),"next day still enabled");
            quiet.Observe(Coverage.Full,true,0,DateTime.UtcNow);
            prefs.SetRule("Editor",2);
            gate.Sample(prefs,friday,"editor");test(!gate.Hide(quiet),"force visible wins over automatic");
            quiet.Snooze(15,DateTime.UtcNow);test(gate.Hide(quiet),"snooze wins over force visible");
            prefs.Schedule=false;
            test(prefs.Target(0,false,false,false)<.6 && prefs.Target(1.5,false,false,false)==1 &&
                 prefs.Target(0,true,false,false)==1 && prefs.Target(3,false,true,false)==.42,"distance and priority");
            test(Desktop.Cadence(false,true,false,false)>Desktop.Cadence(false,false,false,false) &&
                 Desktop.Cadence(false,false,false,false)>Desktop.Cadence(true,false,true,false),"adaptive rate");
            string previous=Path.Combine(output,"..","baseline","latest61.json");
            string folder=Path.Combine(output,"care-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
            if(File.Exists(previous))File.Copy(previous,Path.Combine(folder,"陪伴.json"));
            var storage=new Storage(folder);
            var d=storage.Open(DateTime.Today);
            test(!storage.Error && d.Care.Fade && !d.Care.Locked && d.Care.Apps.Count==0 && !d.Care.Schedule && d.Care.Strength==100,"existing 6.1 options default");
            var plan=d.House.Copy();int points=d.Points;
            test(storage.Backups().Length==1,"daily on 6.1 open");
            d.Care=prefs;d.Care.Strength=75;d.Care.Locked=true;d.Care.Shortcut=2;
            storage.Save(d);
            var fresh=new Storage(folder).Open(DateTime.Today);
            test(fresh.Care.Strength==75 && fresh.Care.Locked && fresh.Care.Shortcut==2 &&
                fresh.Points==points && fresh.House.SamePlan(plan) && fresh.House.Stage==plan.Stage &&
                fresh.Care.RuleFor("Code")==3 && fresh.Care.RuleFor("Editor")==2,"preference roundtrip");
            Console.WriteLine("6.1 -> 6.2 checked. {0} points, plant {1}/4, daily, schedule, rules, fade and options.",points,plan.Stage);
        }
        static void Click(Button button){button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        static void Shot(CareWindow panel,string output,string file)
        {
            var r=panel.Root;
            r.Measure(new Size(662,540));r.Arrange(new Rect(0,0,662,540));r.UpdateLayout();
            var bmp=new RenderTargetBitmap(662,540,96,96,PixelFormats.Pbgra32);bmp.Render(r);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bmp));
            using(var stream=File.Create(Path.Combine(output,file+".png")))encoder.Save(stream);
        }
        internal static void Live(Desktop pet,string output,ActionTest test)
        {
            pet.OpenMenu();Click(pet.Controls.Find<Button>("Care"));
            var ui=pet.Settings;test(ui!=null && pet.Controls==null,"settings from menu");
            Shot(ui,output,"Care");test(!pet.Options.Locked,"default lock");
            ui.F<Slider>("Amount").Value=75;
            ui.F<CheckBox>("Lock").IsChecked=true;
            ui.Page(1);
            foreach(string name in new[]{"Code.exe","ExampleGame.exe"})
            {
                ui.F<TextBox>("AppName").Text=name;
                ui.F<ComboBox>("Rule").SelectedIndex=name=="Code.exe"?2:0;
                Click(ui.Btn("Add"));
            }
            test(ui.Draft.Apps.Count==2 && pet.Options.Apps.Count==0,"transactional rules");Shot(ui,output,"CareRules");
            ui.Page(2);ui.F<CheckBox>("Schedule").IsChecked=true;
            ui.F<TextBox>("From").Text="29:99";Click(ui.Btn("Save"));
            test(pet.Settings!=null && !pet.Options.Schedule,"reject invalid interval");
            ui.F<TextBox>("From").Text="22:30";
            test(!ui.F<TextBlock>("Notice").Text.Contains("请用"),"clear invalid time after fix");Shot(ui,output,"CareHours");
            ui.F<CheckBox>("Schedule").IsChecked=false;
            Click(ui.Btn("Save"));
            test(pet.Options.Locked && pet.Options.Strength==75 && pet.Settings==null,"save");
            var pos=new Point(pet.Left,pet.Top);int picks=pet.Buddy.Book.Page.Picks;
            pet.Press(90,146,1,new System.Drawing.Point(100,200));
            pet.Slide(new System.Drawing.Point(120,234));pet.Lift();pet.StartWalk(false);pet.CallFox();
            test(!pet.Out && !pet.Visiting && pet.Buddy.Book.Page.Picks==picks && pos==new Point(pet.Left,pet.Top),"lock position");
            pet.Press(90,74,1,new System.Drawing.Point(100,200));test(pet.Buddy.Stroking,"head rub with lock");pet.Lift();
            pet.SetLock(false);
            DateTime utc=DateTime.UtcNow;
            pet.TestApp="Code";pet.PollView(4500,utc);test(pet.Passing,"app pass");
            pet.TestApp="Other";pet.PollView(4750,utc);test(!pet.Passing,"app clear");
            pet.TestApp="examplegame";pet.PollView(5020,utc);test(pet.Away,"app hide");
            pet.TrayClick();pet.PollView(5270,utc);test(!pet.Away,"tray bypass");
            pet.TestApp="Other";pet.PollView(5480,utc);
            pet.Options.SetRule("code",0);pet.Options.SetRule("ExampleGame",0);
            pet.TestKey=true;pet.ForceKeyTest();test(pet.Passing,"temporary key engaged");
            pet.TestKey=false;pet.ForceKeyTest();test(!pet.Passing,"temporary key released");
            pet.SetPassing(true);pet.TestKey=true;pet.ForceKeyTest();pet.TestKey=false;pet.ForceKeyTest();
            test(pet.Passing,"hold does not cancel persistent pass");pet.SetPassing(false);
            var local=DateTime.Today.AddHours(21);
            pet.Options.Schedule=true;pet.Options.Start=1260;pet.Options.End=30;
            pet.PollView(5550,local.ToUniversalTime());test(pet.Away,"host respects local schedule");
            pet.TrayClick();pet.PollView(5850,local.AddHours(1).ToUniversalTime());test(!pet.Away,"manual override once");
            pet.Options.Schedule=false;pet.Buddy.Save();
            pet.OpenSettings();ui=pet.Settings;ui.Page(3);Click(ui.Btn("Backup"));
            test(ui.F<ListBox>("Copies").Items.Count>=2,"manual backup in UI");Shot(ui,output,"CareArchive");
            pet.SetLock(true);Click(ui.Btn("Restore"));
            test(pet.Locked && ui.Root.IsEnabled && Object.Equals(ui.Btn("Restore").Content,"确认恢复"),
                "first click requests confirmation and does not restore");
            if(!StationChecks106.Private)test(!pet.IsActive,"restore keeps the settings window active");
            Click(ui.Btn("Restore"));test(!ui.Root.IsEnabled,"restore requested");
            Console.WriteLine("6.2 UI, lock, key hold/release, rules, DND and confirmed backup restore OK");
        }
    }
}
