using System;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class StudyChecks
    {
        static void Click(Button b){b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        static Diary Clone(Diary d)
        {
            var codec=new DataContractJsonSerializer(typeof(Diary));
            using(var stream=new MemoryStream())
            {
                codec.WriteObject(stream,d);stream.Position=0;
                var saved=(Diary)codec.ReadObject(stream);saved.Upgrade();saved.Check();return saved;
            }
        }
        static void Shot(StudyWindow w,string output,string file)
        {
            var root=w.Root;
            var size=new Size(root.Width,root.Height);
            root.Measure(size);root.Arrange(new Rect(size));root.UpdateLayout();
            var image=new RenderTargetBitmap((int)size.Width,(int)size.Height,96,96,PixelFormats.Pbgra32);
            image.Render(root);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));
            using(var stream=File.Create(Path.Combine(output,file+".png")))encoder.Save(stream);
        }
        static void Signal(Companion buddy,string dir,DateTime utc,Action<bool,string> test)
        {
            var input=buddy.Signal;
            string name=Path.GetFullPath(Path.Combine(dir,"study-"+Guid.NewGuid().ToString("N")+".txt"));
            test(!input.Active && !input.Enable(@"\\server\share\job.txt") && !input.Enable(@"C:\NUL.txt") &&
                !input.Enable(name+".exe"),"local lab opt-in, reject devices, network paths and other types");
            try
            {
                File.WriteAllText(name,"DONE",new UTF8Encoding(false));
                test(!input.Active && input.Enable(name),"opt-in to existing text signal");
                input.Poll(0);input.Poll(2000);
                test(input.Pending==0,"ignore signal before attachment");
                File.WriteAllText(name,"arbitrary text");File.SetLastWriteTimeUtc(name,utc.AddHours(1));
                input.Poll(4000);input.Poll(6000);
                test(input.Pending==0,"ignore unknown content");
                File.WriteAllText(name,new string('x',65));File.SetLastWriteTimeUtc(name,utc.AddHours(2));
                input.Poll(8000);input.Poll(10000);
                test(input.Pending==0,"ignore oversized content");
                File.WriteAllText(name,"DONE\r\n",Encoding.UTF8);File.SetLastWriteTimeUtc(name,utc.AddHours(3));
                buddy.StudyTick(12000,utc,true);buddy.StudyTick(14000,utc,true);
                test(input.Pending==1 && buddy.Line(14000)=="","lab stays quiet while hidden");
                buddy.StudyTick(16000,utc,false);
                test(input.Pending==0 && buddy.Line(16000).Contains("实验完成") && buddy.Action==Move.Applaud,"lab resume once");
                buddy.StudyTick(30000,utc,false);
                test(input.Pending==0 && buddy.Line(30000)=="","do not repeat stale file");
                File.WriteAllText(name,"FAILED");File.SetLastWriteTimeUtc(name,utc.AddHours(4));
                buddy.StudyTick(32000,utc,false);buddy.StudyTick(34000,utc,false);
                test(buddy.Line(34000).Contains("检查日志") && buddy.Action==Move.Paw,"lab failure notification");
                var copy=new Companion(Clone(buddy.Book),delegate{});
                test(!copy.Signal.Active && copy.Signal.FileName==null,"do not persist opt-in");
                input.Disable();test(!input.Active && input.FileName==null && input.Pending==0,"detach forgets path");
            }
            finally{if(File.Exists(name))File.Delete(name);}
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            var day=new DateTime(2026,12,21,13,0,0,DateTimeKind.Local);
            var utc=day.ToUniversalTime();
            var legacy=new Diary();legacy.Visit(day);
            legacy.Page.Head=5;legacy.Bond.Start(legacy);legacy.Bond.Paused=true;
            var legacyPet=new Companion(Clone(legacy),delegate{});
            legacyPet.LocalTime(day,0);legacyPet.ChangeBond(false,false);legacyPet.Save();
            test(MailDay.Recent(legacyPet.Book.Bond).Count==0,"no legacy import while memory disabled");
            var d=new Diary{Points=102,Celebrated=2,PresentedDay=1};
            d.Visit(day.AddDays(-24));d.Page.Head=4;d.Page.Berry=1;
            d.Visit(day.AddDays(-1));d.Page.ThrowsWon=3;
            d.Visit(day);d.Page.Focus=2;d.Page.Codes=1;d.Page.Milk=2;
            var b=new Companion(d,delegate{});
            b.LocalTime(day,0);
            test(d.Study.Items.Count==0 && d.Study.Stars==0 && d.Bond.Letters.Count==3,"legacy diary import");
            var recent=MailDay.Recent(d.Bond);
            var weeks=MailPeriod.Group(recent,false);var months=MailPeriod.Group(recent,true);
            test(weeks.Count==3 && months.Count==2 && weeks[0].Start==day.Date &&
                months[0].Days==2 && months[0].Total.Focus==2 && months[0].Total.Play==3,"Monday and calendar-month groups");
            test(recent[0].Note().Length>0 && !recent[0].Note().Contains("任务") && MailStory.Chapters(d).Any(c=>!c.Open) &&
                MailStory.Chapters(d).Count(c=>c.Open)>=7,"letters and gated chapters");
            test(!b.AddStudy("   ",10,utc) && !b.AddStudy("坏时长",1441,utc),"reject malformed entries");
            b.AddStudy("整理图注",0,utc);
            var task=d.Study.Items[0];
            test(b.FinishStudy(task) && !b.FinishStudy(task) && d.Study.Stars==1 &&
                d.Page.Cheers==1 && !MailDay.Recent(d.Bond)[0].Note().Contains(task.Name),"one star per task; no title in memory");
            b.StudyTick(100,utc,true);test(b.Line(100)=="","no celebration while hidden");
            b.StudyTick(1200,utc,false);test(b.Action==Move.Applaud && b.Line(1200).Contains("颗星"),"applaud on return");
            b.AddStudy("第一次复测",3,utc);b.AddStudy("第二组实验",5,utc);
            test(!b.FinishStudy(d.Study.Items[0]) && d.Study.Items[1].TimeLeft(utc)=="00:03:00","timer not a task");
            b.StudyTick(400000,utc.AddMinutes(7),true);
            test(d.Page.Timers==2 && d.Study.Items.Count(i=>i.Pending)==2 && b.Line(400000)=="","multiple timers held while away");
            var saved=Clone(d);var resumed=new Companion(saved,delegate{});resumed.LocalTime(day,0);
            resumed.StudyTick(410000,utc.AddMinutes(8),false);
            test(resumed.Line(410000).Contains("2 个") && !saved.Study.Items.Any(i=>i.Pending),"collapse and resume timers after restart");
            resumed.StudyTick(430000,utc.AddMinutes(9),false);
            test(resumed.Line(430000)=="" && saved.Page.Timers==2 && saved.Study.Stars==1,"no duplicate timer rewards");
            resumed.PostMail();resumed.StudyTick(431000,utc.AddMinutes(9),false);
            test(resumed.Action==Move.Postcard && resumed.Line(431000).Length>0,"deliver letter");
            var old=MailDay.Recent(saved.Bond)[0].Pats;
            resumed.ChangeBond(true,false);saved.Page.Head+=19;resumed.Save();
            test(MailDay.Recent(saved.Bond).Count==0 && resumed.MailReunion(86400000)=="","pause mailbox");
            resumed.ChangeBond(false,false);saved.Page.Head++;resumed.Save();
            test(MailDay.Recent(saved.Bond)[0].Pats==old+1,"paused interactions are not backfilled");
            resumed.ChangeBond(true,true);resumed.ChangeBond(false,false);
            test(MailDay.Recent(saved.Bond).Count==0 && saved.Study.Stars==1 && saved.Page.Head==20,"clear memory preserves ledger, stars and diary");
            saved.Page.Head++;resumed.Save();
            test(MailDay.Recent(saved.Bond).Count==1 && MailDay.Recent(saved.Bond)[0].Pats==1,"fresh-only letters");
            var signalFox=new Companion();
            Signal(signalFox,output,utc,test);
            var w=new StudyWindow(art,b,new Rect(0,0,1300,850),0);
            w.NameBox.Text="整理实验笔记";Click(w.AddTask);
            w.NameBox.Text="检查训练指标";w.MinuteBox.Text="45";Click(w.AddClock);
            test(d.Study.Items[0].Timer && d.Study.Items[1].Name=="整理实验笔记","create task and timer via UI");
            Shot(w,output,"StudyDesk");
            w.Page(1);Shot(w,output,"StudyLetter");
            w.OpenCollection(true);Shot(w,output,"StudyStories");
            w.Page(2);Shot(w,output,"StudyWeek");
            w.OpenCollection(true);Shot(w,output,"StudyMonth");
            using(var file=File.Create(Path.Combine(output,"StudyPostcard.png")))w.SaveCard(file);
            using(var file=File.OpenRead(Path.Combine(output,"StudyPostcard.png")))
            {
                var frame=BitmapFrame.Create(file,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
                test(frame.PixelWidth==1323 && frame.PixelHeight==1083,"export high resolution postcard");
            }
            w.Page(3);Shot(w,output,"StudyLab");w.Close();
            var tiny=new StudyWindow(art,resumed,new Rect(0,0,480,520),1);
            test(tiny.Width<=480 && tiny.Height<=520,"small display scaling");tiny.Close();
            Console.WriteLine("7.5 Study & mail: task rewards, parallel timers, local signal opt-in, quiet delivery, stories, pause, calendar and PNG verified");
        }
    }
}
