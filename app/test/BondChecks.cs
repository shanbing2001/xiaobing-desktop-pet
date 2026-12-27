using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class BondChecks
    {
        static void Shot(BondWindow w,string output,string filename)
        {
            var root=w.Root;
            var size=new Size(root.Width,root.Height);
            root.Measure(size);root.Arrange(new Rect(size));root.UpdateLayout();
            var bitmap=new RenderTargetBitmap((int)size.Width,(int)size.Height,96,96,PixelFormats.Pbgra32);
            bitmap.Render(root);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using(var f=File.Create(Path.Combine(output,filename+".png")))encoder.Save(f);
        }
        static void Click(Button b){b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        static Diary Clone(Diary d)
        {
            var codec=new DataContractJsonSerializer(typeof(Diary));
            using(var stream=new MemoryStream())
            {
                codec.WriteObject(stream,d);stream.Position=0;
                var saved=(Diary)codec.ReadObject(stream);saved.Upgrade();saved.Check();
                return saved;
            }
        }
        static void Tick(Companion b,DateTime local,long t)
        {
            b.LocalTime(local,t);b.BondTime(t);
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            var day=new DateTime(2026,12,11,15,21,0);
            var d=new Diary{Points=55,Celebrated=2,PresentedDay=1};
            d.Visit(day);d.Page.Head=5;d.Page.Ears=2;d.Page.Berry=3;d.Page.Wave=1;
            string original=d.Page.Text();
            var b=new Companion(d,delegate{});
            Tick(b,day,0);
            test(d.Bond.Ready && d.Bond.First[0]==d.Met && d.Bond.First[1]==d.Met,"legacy milestone");
            test(b.BondHello(0)=="" && b.BondCharacter=="黏人" && d.Bond.Zone==0 && d.Bond.Favorite==0,"legacy preferences");
            test(d.Points==55 && d.Page.Text()==original && d.Bond.First[6]==null,"no false bloom or altered journal");
            int joy=d.Bond.Joy,energy=d.Bond.Energy,curiosity=d.Bond.Curiosity,attachment=d.Bond.Attachment;
            b.BondTouch(Move.EarRight);
            b.BondTouch(Move.Berry);
            b.BondEvent("play");
            test(d.Bond.Joy>joy && d.Bond.Fullness==85 && d.Bond.Energy<energy && d.Bond.Curiosity>curiosity &&
                d.Bond.Attachment>attachment && d.Bond.Touch[1]==3 && d.Bond.First[3]==d.Met,"six statuses react");
            b.BondEvent("study");b.BondEvent("study");b.BondEvent("explore");b.BondEvent("gift");
            test(d.Bond.First[5]==d.Met && d.Bond.Votes[3]==1 && d.Bond.Votes[9]==1 && d.Bond.Period(1)==-1,"one vote per day");
            Tick(b,day.AddHours(8),500);b.BondEvent("nap");
            test(d.Bond.Energy>energy && d.Bond.Votes[17]==1,"rest");
            Tick(b,day.AddDays(1),1000);b.BondEvent("study");b.BondTouch(Move.Rub);
            test(d.Bond.Period(1)==3 && d.Bond.Period(0)==3 && d.Bond.Schedule().Contains("午后"),"two day routine");
            b.BondEvent("bloom");
            test(d.Bond.First[6]==Diary.Stamp(day.AddDays(1)) && d.Pages[0].Text()==original,"first bloom");
            var copy=Clone(d);
            test(copy.Bond.Ready && copy.Bond.First[1]==d.Met && copy.Bond.Zone==0 && copy.Bond.Period(1)==3,"persist memories");
            var rejoin=new Companion(copy,delegate{});
            Tick(rejoin,day.AddDays(10),0);
            test(rejoin.BondHello(0).Length>0 && rejoin.BondWelcome==Move.Embrace && rejoin.BondHello(0)=="","long absence welcomed once");
            test(copy.Points==55 && copy.Bond.Attachment==d.Bond.Attachment && copy.Bond.Fullness==d.Bond.Fullness,"no penalties offline");
            rejoin.BondAway(100);
            Tick(rejoin,day.AddDays(10).AddHours(1),3600100);
            test(rejoin.BondHello(3600100)!="" && copy.Bond.Energy==d.Bond.Energy,"quiet gap no drift");
            rejoin.BondAway(3600200);test(rejoin.BondHello(3600900)=="","short absence quiet");
            rejoin.BondAway(3601200);copy.MutedInvites=true;test(rejoin.BondHello(12000000)=="","silence welcome");
            copy.MutedInvites=false;
            for(int k=0;k<32;k++)rejoin.BondEvent("play");
            test(rejoin.BondCharacter=="活泼" && copy.Bond.Joy==100 && copy.Bond.Curiosity==100 && copy.Bond.Energy>=38,"changing habits");
            var chat=new Conversation();
            test(chat.Reply("我的作息怎么样",b,1500).Contains("午后") && chat.Reply("我喜欢摸哪里",b,2000).Contains("脑袋"),"recall");
            test(chat.Reply("第一次开花",b,2600).Contains(d.Bond.First[6]) && chat.Reply("你吃饱了吗",b,3200).Contains("饱腹感"),"answer statuses");
            var panel=new BondWindow(art,b,new Rect(0,0,1540,880));
            Shot(panel,output,"Bond");
            Click(panel.Tabs[1]);test(panel.Active==1,"habits tab");Shot(panel,output,"BondHabits");
            Click(panel.Tabs[2]);test(panel.Active==2,"milestones tab");Shot(panel,output,"BondFirsts");
            Click(panel.Pause);int heads=d.Bond.Touch[0];int oldFull=d.Bond.Fullness;
            b.BondTouch(Move.Rub);b.BondTouch(Move.Milk);b.BondEvent("explore");
            test(d.Bond.Paused && d.Bond.Touch[0]==heads && d.Bond.Fullness==oldFull,"pause live events");
            Click(panel.Erase);test(d.Bond.First[0]!=null,"confirmation required");
            Click(panel.Erase);test(d.Bond.First[0]==null && d.Bond.Paused && d.Bond.Touch[0]==0 && d.Points==55 &&
                d.Pages[0].Text()==original,"clear confined to bond");
            Click(panel.Pause);panel.Close();
            var after=Clone(d);var v=new Companion(after,delegate{});
            Tick(v,day.AddDays(2),0);
            test(!after.Bond.Paused && after.Bond.Zone<0 && after.Bond.First[1]==null,"no legacy re-import");
            v.BondTouch(Move.Belly);
            test(after.Bond.Touch[3]==1 && after.Bond.First[1]==after.Through,"fresh interactions only");
            var small=new BondWindow(art,v,new Rect(0,0,420,445));
            test(small.Width<420 && small.Height<445,"compact display");small.Close();
            Console.WriteLine("7.0 Bond: migration, activity habits, status, milestones, reunion, clear and opt-out verified");
        }
    }
}
