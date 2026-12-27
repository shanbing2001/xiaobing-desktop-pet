using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Globalization;
using System.Collections.Generic;
using DPoint = System.Drawing.Point;

namespace Xiaobing
{
    internal static class Checks
    {
        static int checkedCount;
        static readonly string Out = AppDomain.CurrentDomain.BaseDirectory;
        static void Test(bool ok, string what)
        {
            if (!ok) throw new Exception(what);
            checkedCount++;
        }
        static void Click(Panel panel, string which)
        {
            panel.Find<Button>(which).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        static void Logic()
        {
            var g = new Gaze();
            for (int i=0; i<16; i++)
            {
                double angle = i*Math.PI/8;
                g.Reset(); g.Sample(100*Math.Sin(angle), -100*Math.Cos(angle), i*100);
                Test(g.Current==i, "Sector " + i);
                Test(Frame.Look(i).Row==9+i/8 && Frame.Look(i).Column==i%8,"gaze frame");
            }
            g.Reset(); g.Sample(0,-100,0); g.Sample(21,-100,150);
            Test(g.Target==0,"angle hysteresis");
            g.Sample(0,0,270); Test(g.Current<0,"near eyes");
            Test(Gaze.Delta(15,0)==1 && Gaze.Delta(0,15)==-1,"wrap");
            for(int direction=-1;direction<=1;direction+=2)
            {
                var wheel = new Companion(); bool jumped=false;
                for(int k=0;k<=48;k++)
                {
                    double angle=direction*k*Math.PI/24;
                    wheel.Tick(k*53,110*Math.Sin(angle),-110*Math.Cos(angle));
                    if (wheel.Action==Move.Jump) jumped=true;
                }
                Test(jumped,"circle "+direction);
            }
            var buddy=new Companion();
            for(int k=0;k<80;k++)
            {
                buddy.Tick(k*100, Math.Sin(k*0.5)*200, -160);
                Test(buddy.Action!=Move.Jump,"partial swings do not count");
            }
            Test(Companion.OnHead(72,70) && !Companion.OnHead(96,158),"head placement");
            buddy.PetDown(9500);
            Test(buddy.Tick(10200,null,null).Row==11,"rub");
            Test(buddy.Tick(12000,null,null).Row==11,"continuous rub");
            buddy.Release(12020); buddy.Tick(14000,10,12);
            Test(!buddy.Stroking && buddy.Action==Move.Idle,"release rub");
            buddy.Play(Move.Berry,14300);
            for(int k=0;k<2010;k+=40)
                Test(buddy.Tick(14300+k,100,10).Row==12,"feed pose");
            buddy.Tick(16500,20,30); Test(buddy.Action==Move.Idle,"finished eating");
            buddy.Play(Move.Sleep,16600);
            Test(buddy.Tick(28000,400,220).Row==13 && !buddy.NeedsCursor,"manual sleep");
            buddy.Play(Move.Wake,28000); buddy.Tick(29000,400,220);
            Test(!buddy.Asleep,"manual wake");
            buddy.Run(true,30000); Test(buddy.Tick(31000,null,null).Row==2,"left"); 
            buddy.Run(false,32000); Test(buddy.Tick(32010,null,null).Row==1,"right");
            buddy.Release(32020); Test(!buddy.Running,"drag release");
            var sleepy = new Companion(); sleepy.Tick(0,10,-200);
            sleepy.Tick(179900,10,-200); sleepy.Tick(182500,10,-200);
            Test(sleepy.Asleep && sleepy.NeedsCursor,"auto nap");
            sleepy.Tick(185000,190,145); Test(sleepy.Action==Move.Wake,"auto wake");
            sleepy.AutoNap=false; sleepy.Tracking(false,186000);
            Test(!sleepy.NeedsCursor,"tracking off");
            sleepy.Tick(600000,240,35); Test(!sleepy.Asleep && sleepy.Eyes.Current<0,"no auto nap");
            var focus = new Companion(); focus.Focus(1500);
            Test(focus.Remaining(1500)=="45:00" && focus.Remaining(2500)=="44:59","focus timing");
            focus.Tick(Companion.FocusLength,42,44);
            Test(!focus.Asleep && focus.FocusEnd>0,"focus awake");
            focus.Talk=false; focus.Tick(Companion.FocusLength+1500,52,45);
            Test(focus.Action==Move.Jump && focus.FocusEnd==0 && focus.Line(Companion.FocusLength+1550).Contains("45"),"focus break");
            focus.Focus(1600000); focus.Focus(1600100);
            Test(focus.FocusEnd==0,"focus cancel");
            Test(Desktop.Clamp(900,0,600)==600 && Desktop.Clamp(-500,-400,-100)==-400,"clamp");
            Console.WriteLine("Motion, gestures, idle, focus and timers OK");
        }

        static void NewFeatures()
        {
            DateTime d = new DateTime(2026,12,26,12,0,0);
            string store=Path.Combine(Out,"diary-"+Guid.NewGuid().ToString("N"));
            Storage io=new Storage(store);
            Diary book=io.Open(d);
            Test(!io.Error && book.Days==1 && book.Latest==0 && book.Title=="初相识","first visit");
            Companion b=new Companion(book,()=>io.Save(book));
            b.LocalTime(d,0); b.Tick(1500,null,null);
            Test(b.PresentIndex==0 && b.Action==Move.Present && book.PresentedDay==1,"first gift");
            b.Tick(6600,null,null);
            Test(b.Action==Move.Idle && b.PresentIndex==0 && b.Line(6600)=="","gift shown once");
            b.PetDown(7000); b.Release(7100);
            Test(book.Points==2 && b.Mood(7200)=="开心","pat gains");
            b.PetDown(7300); b.Release(7400);
            Test(book.Points==2 && b.Mood(7500)=="害羞","rub debounce and mood");
            b.Play(Move.Berry,8900); Test(book.Points==5 && book.Level==1,"berry unlock");
            b.Tick(11100,null,null); Test(b.Action==Move.Shy && book.Celebrated==1,"first unlock");
            b.Play(Move.Love,12000); Test(b.Action!=Move.Love,"level protected");
            for(int i=0;i<5;i++){ b.Play(Move.Rub,15000+i*2000); }
            b.Tick(25000,null,null);
            Test(b.Action==Move.Love && book.Points==15 && book.Celebrated==2,"second unlock");
            book.Explore=false; book.SizeIndex=1; book.HasPosition=true; book.AnchorX=-330; book.AnchorY=212;
            b.Save();
            Diary reload=new Storage(store).Open(d.AddHours(4));
            Test(reload.Points==15 && reload.Celebrated==2 && reload.SizeIndex==1 && reload.AnchorX==-330 && !reload.Explore,"reload");
            Test(reload.Days==1 && reload.PresentedDay==1,"restart same day");
            Companion resumed=new Companion(reload,delegate{});
            resumed.LocalTime(d,0); resumed.Tick(5500,null,null);
            Test(resumed.Action==Move.Idle,"no duplicate on restart");
            resumed.LocalTime(d.AddDays(6),8000); resumed.Tick(8000,null,null);
            Test(reload.Days==7 && reload.Latest==2 && resumed.PresentIndex==2,"catch up");
            resumed.Gift(1,8100); Test(resumed.PresentIndex==1 && reload.PresentedDay==7,"previous gift replay");
            resumed.Gift(4,8200); Test(resumed.PresentIndex==1,"locked gift");
            reload.Visit(d); Test(reload.Days==7,"date rollback");
            for(int j=0;j<6;j++)
            {
                var test=new Diary(); test.Visit(d); test.Visit(d.AddDays(Diary.DaysForGift[j]-1));
                Test(test.Latest==j,"gift threshold "+j);
            }
            io.Save(book);
            File.WriteAllText(Path.Combine(store,"陪伴.json"),"broken");
            var recovered=io.Open(d);
            Test(!io.Error && recovered.Points==15 && recovered.AnchorX==-330,"load from backup");
            Test(new Storage(store).Open(d).Met==Diary.Stamp(d),"restored file readable");
            Companion routine=new Companion();
            routine.Book.PresentedDay=1;
            DateTime now=DateTime.Today.AddHours(8);
            routine.LocalTime(now,0); routine.Tick(1600,null,null);
            Test(routine.Action==Move.Stretch && routine.Book.LastMorning==Diary.Stamp(now),"morning stretch");
            routine.Tick(6200,null,null); Test(routine.Action==Move.Idle,"one stretch");
            routine.LocalTime(now.AddHours(14),7500); routine.Tick(7500,null,null);
            Test(routine.Night && routine.Action==Move.Yawn && !routine.WantsWalk(99000),"night begins");
            routine.Tick(54000,null,null);
            Test(routine.Asleep && routine.Action==Move.HugTail && routine.NeedsCursor,"night cuddle");
            routine.Tick(54100,120,100);
            Test(routine.Action==Move.Wake,"wake on movement");
            routine.Play(Move.Sleep,55000);
            routine.LocalTime(now.AddDays(1),56000); routine.Tick(58000,20,10);
            Test(routine.Asleep && !routine.NeedsCursor,"manual night not disturbed");
            routine.Play(Move.Wake,59000); routine.Tick(62000,null,null);
            Test(routine.Action==Move.Stretch,"morning after waking");
            var shy=new Companion(); shy.Book.PresentedDay=1;
            shy.LocalTime(DateTime.Today.AddHours(15),0);
            Test(shy.WantsWalk(49000),"auto exploration");
            shy.Tick(70000,null,null); Test(shy.Action==Move.Sneak && shy.Mood(70100)=="想你","peek");
            shy.Focus(71000); shy.Tick(124000,null,null); Test(!shy.WantsWalk(130000),"no wandering in focus");
            foreach(bool snow in new[]{false,true})
            foreach(double zoom in new[]{.40,.56,.76,.93,1.0,1.26,1.8})
            foreach(double left in new[]{-1890.0,-440.0})
            {
                var e=new Excursion(); double width=Math.Max(236,192*zoom);
                var rect=new Rect(-1920,-20,1920,1040);
                Test(e.Start(left,width,rect,zoom,snow,0),"trip start");
                bool sawSnow=false,leap=false;
                for(long t=0;t<e.Duration;t+=33)
                {
                    e.Update(t); sawSnow|=e.SnowVisible; leap|=e.Pose.Row==4;
                    Test(e.X>=rect.Left-0.01 && e.X<=rect.Right-width+0.01,"safe screen");
                }
                e.Update(e.Duration+1);
                Test(e.X==left && !e.Active && !e.SnowVisible && sawSnow==snow && leap==snow,"return");
            }
            Test(!new Excursion().Start(0,340,new Rect(0,0,346,640),1,false,0),"tiny screen");
            Console.WriteLine("Bond, replay, storage, mood, calendar, sleep and bounded exploration OK");
        }

        static void Deluxe(Sprites art)
        {
            var date=DateTime.Today;
            string tmp=Path.Combine(Out,"upgrade-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tmp);
            string file=Path.Combine(tmp,"陪伴.json");
            File.WriteAllText(file,"{\"Version\":2,\"Met\":\"2025-01-05\",\"Through\":\"2025-01-05\",\"PresentedDay\":1,\"Celebrated\":2,\"Points\":30,\"Explore\":true,\"SizeIndex\":0,\"Talk\":true,\"Follow\":true,\"AutoNap\":true,\"HasPosition\":true,\"AnchorX\":1400,\"AnchorY\":780}");
            string original=File.ReadAllText(file);
            var old=(Diary)new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(Diary)).ReadObject(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(original)));
            var storage=new Storage(tmp); Diary book=storage.Open(date);
            Test(!storage.Error && book.Version==6 && book.Migrated && book.Pages.Count==1,"migration");
            Test(book.Wear==0 && book.Nest && book.Come && book.Dodge,"new defaults");
            Test(book.Points==old.Points && book.SizeIndex==old.SizeIndex && book.Celebrated==old.Celebrated && book.Met==old.Met &&
                book.HasPosition==old.HasPosition && book.AnchorX==old.AnchorX && book.AnchorY==old.AnchorY &&
                book.Explore==old.Explore && book.Follow==old.Follow && book.AutoNap==old.AutoNap && book.Talk==old.Talk &&
                book.PresentedDay==old.PresentedDay && book.LastMorning==old.LastMorning && book.LastNight==old.LastNight,"kept old fields");
            Test(File.ReadAllText(file+".bak")==original && book.Page.Meals==0 && book.Page.Touches==0,"backup original, no invented history");
            Console.WriteLine("Migration saved. Bond {0}  size {1}  position {2} {3}",book.Points,book.SizeIndex,book.AnchorX,book.AnchorY);
            var buddy=new Companion(book,()=>storage.Save(book));
            buddy.LocalTime(date.AddHours(12),0);
            var example=new Panel(buddy,art,()=>0,book.SizeIndex,delegate{},delegate{},delegate{});
            foreach(string tab in new[]{"PlayPage","GardenPage","HomePage","ClosetPage","BookPage"})
            {
                Click(example,tab);
                Layout(example.Root);
                Write(example.Root,tab+".png",466,(int)Math.Ceiling(example.Root.ActualHeight),2);
            }
            Test(buddy.Tick(0,100,0).Row==25 && buddy.Tick(180,100,0).Row==9,"eyes first");
            Test(Companion.Touch(50,42)==Move.EarLeft && Companion.Touch(123,42)==Move.EarRight &&
                Companion.Touch(57,100)==Move.Cheek && Companion.Touch(154,151)==Move.Tail &&
                Companion.Touch(90,175)==Move.Belly && Companion.Touch(94,75)==Move.Rub,"touch zones");
            int bond=book.Points;
            int count=0;
            foreach(Move meal in new[]{Move.Berry,Move.Milk,Move.Fish,Move.Cream})
            {
                count++;
                buddy.Play(meal,count*3000);
                Test(book.Points==bond+count*3 && book.Page.Meals==count,"meal "+meal);
            }
            buddy.Play(Move.Sleep,16000);
            Test(buddy.InBed && buddy.Dream(23000) && !buddy.Dream(27000),"bed and dream");
            buddy.Play(Move.Wake,27000);
            buddy.Outfit(22); buddy.PhotoFrame=new Frame(0,0); buddy.Snapshot();
            Click(example,"ClosetPage");
            Layout(example.Root);
            Write(example.Root,"Dressed.png",466,(int)Math.Ceiling(example.Root.ActualHeight),2);
            foreach(int idx in new[]{0,1,2,3,4,5})
            {
                int mask=Sprites.ToggleItem(0,idx);
                Test(mask==(1<<idx),"wardrobe single item");
                Test(Sprites.ToggleItem(mask,idx)==0,"remove item");
            }
            buddy.Play(Move.Rub,28000); buddy.Play(Move.Belly,30000);
            var saved=new Storage(tmp).Open(date);
            Test(saved.Wear==22 && saved.Page.Photo && saved.Page.Row==0 && saved.Page.Meals==4 &&
                saved.Page.Text().Contains("牛奶") && saved.Page.Text().Contains("肚皮"),"portrait and stories survive reload");
            saved.Visit(date.AddDays(1)); Test(saved.Pages.Count==2 && saved.Page.Meals==0 && !saved.Page.Photo,"new journal page");
            Test(Sprites.ToggleItem(22,0)==21 && Sprites.ToggleItem(21,0)==20,"toggle head");
            foreach(double scale in new[]{.40,.56,.76,.93,1.0,1.26,1.8})
            foreach(bool avoid in new[]{false,true})
            foreach(double x in new[]{-1910.0,Math.Min(-310.0,-192*scale-1)})
            {
                var trip=new Visit();
                Rect area=new Rect(-1920,-10,1920,1080);
                Rect bounds=new Rect(x,540,Math.Max(236,192*scale),46+208*scale);
                Point near=new Point(x+bounds.Width/2,540+46+scale*92);
                Point cursor=avoid ? near : new Point(-850,167);
                Test(trip.Begin(avoid,bounds,area,cursor,scale,0),"start visit");
                for(long t=0;t<8000;t+=35)
                {
                    trip.Advance(t<4000 ? cursor : new Point(-970,30),t);
                    Test(area.Contains(new Rect(trip.Position,bounds.Size)),"clamped visit");
                    if(avoid && t>1000 && t<4000) Test(trip.Position==trip.Destination,"wait until clear");
                }
                Test(!trip.Active && trip.Position==bounds.Location && trip.Nuzzled!=avoid,"back from visit");
            }
            var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen())
            {
                dc.DrawRectangle(ColorOf("#263754"),null,new Rect(0,0,1152,832));
                int[] costumes={0,1,2,4,8,16,32,22};
                for(int n=0;n<24;n++)
                {
                    Frame f=n<8?new Frame(0,0):Frame.Look(n-8);
                    int mask=n<8?costumes[n]:22;
                    dc.DrawImage(art.Style(f,mask,false),new Rect(192*(n%6),208*(n/6),192,208));
                }
            }
            Write(visual,"Looks.png",1152,832,1);
            Console.WriteLine("Deluxe: data, day pages, wardrobe, food, touch, approach and dodge OK");
        }
        static void Photograph(Panel p,string tab,string label)
        {
            Click(p,tab); Layout(p.Root);
            Write(p.Root,label+".png",466,(int)Math.Ceiling(p.Root.ActualHeight),2);
        }
        static void Seasons(Sprites art)
        {
            string tmp=Path.Combine(Out,"four-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tmp);
            string file=Path.Combine(tmp,"陪伴.json");
            
            var codec=new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(Diary));
            
            {
                var v=new Diary{Version=3,Points=36,SizeIndex=0,PresentedDay=1,Celebrated=2,HasPosition=true,AnchorX=1302,AnchorY=761};
                v.Visit(DateTime.Today.AddDays(-1));v.Page.Head=2;
                v.Visit(DateTime.Today); v.Page.Trips=3;
                using(var fs=File.Create(file)) codec.WriteObject(fs,v);
            }
            string oldData=File.ReadAllText(file);
            Diary old;
            using(var fs=File.OpenRead(file)) old=(Diary)codec.ReadObject(fs);
            var storage=new Storage(tmp);
            var book=storage.Open(DateTime.Today);
            Test(!storage.Error && book.Version==6 && book.Migrated && old.Version==3 && book.Pages.Count>=old.Pages.Count,"3.0 upgrade");
            Test(book.SeasonChoice==0 && !book.MoonBed && book.Page.Wins==0,"defaults");
            foreach(var prop in typeof(Diary).GetFields())
            {
                if(prop.Name=="Version" || prop.Name=="Pages" || prop.Name=="Through") continue;
                Test(object.Equals(prop.GetValue(book),prop.GetValue(old)),"kept "+prop.Name);
            }
            for(int i=0;i<old.Pages.Count;i++)
            foreach(var prop in typeof(DayPage).GetFields())
                Test(object.Equals(prop.GetValue(old.Pages[i]),prop.GetValue(book.Pages[i])),"kept day "+i+" "+prop.Name);
            Test(File.ReadAllText(file+".bak")==oldData,"v3 backup identical");
            Console.WriteLine("Verified 3.0 -> 6.0 with {0} points, {1} diary pages",book.Points,old.Pages.Count);
            var buddy=new Companion(book,()=>storage.Save(book));
            buddy.LocalTime(DateTime.Now,0);
            var panel=new Panel(buddy,art,()=>30,book.SizeIndex,delegate{},delegate{},delegate{});
            foreach(string tab in new[]{"PlayPage","GardenPage","HomePage","ClosetPage","BookPage","LogPage"})
                Photograph(panel,tab,tab);
            var sim=new Companion();
            int[] s={3,3,0,0,0,1,1,1,2,2,2,3};
            for(int i=0;i<12;i++)
            {
                sim.LocalTime(new DateTime(2026,i+1,1,12,0,0),i*1000);
                Test(sim.Season==s[i] && Animation.At(sim.SeasonMove,0).Row==27+s[i],"auto season "+i);
            }
            sim.LocalTime(new DateTime(2027,1,1,12,0,0),15000);
            sim.Book.PresentedDay=Diary.DaysForGift[sim.Book.Latest];sim.Book.Eggs=48;
            sim.Tick(38500,null,null); Test(sim.Action==Move.Winter,"ambient season");
            sim.Play(Move.Wish,39700); Test(sim.Action!=Move.Wish,"wish held until 66");
            sim.Outfit(64);sim.Outfit(128);sim.BedStyle(true);
            Test(sim.Book.Wear==0 && !sim.Book.MoonBed,"gated rewards");
            for(int i=0;i<6;i++)
            {
                sim.Book.Points=Diary.Gates[i]-1;Test(sim.Book.Unlocked==i,"pre-unlock");
                sim.Book.Points++;Test(sim.Book.Unlocked==i+1,"unlock exact");
            }
            Test(Sprites.ToggleItem(1|4,6)==(64|4) && Sprites.ToggleItem(64|16,7)==(64|128),"exclusive slots");
            Click(panel,"GardenPage");
            for(int i=1;i<=4;i++)
            {
                Click(panel,"Month"+i); Click(panel,"Landscape");
                Test(buddy.Season==i-1 && buddy.Action==buddy.SeasonMove && new Storage(tmp).Open(DateTime.Today).SeasonChoice==i,"manual season "+i);
                int opened=-1; panel.StartGame=delegate(GameKind k){opened=(int)k;};
                Click(panel,"Play"+(i-1));Test(opened==i-1,"game button "+i);
            }
            Click(panel,"Month0");Test(book.SeasonChoice==0 && buddy.Season==s[DateTime.Now.Month-1],"restore automatic");
            book.Points=36;book.Celebrated=2;panel.Refresh();
            Click(panel,"BookPage");
            Test(panel.Find<Button>("Blossom").IsEnabled && !panel.Find<Button>("Bag").IsEnabled,"gates at 36");
            Click(panel,"Blossom");Test((book.Wear&64)!=0,"reward equip");
            buddy.PhotoFrame=new Frame(27,4);buddy.Snapshot();
            int won=0;
            foreach(GameKind kind in new[]{GameKind.Ball,GameKind.Hide,GameKind.Fly,GameKind.Snow})
            {
                buddy.ChooseSeason((int)kind+1);
                var window=new GardenWindow(art,buddy,()=>10000,kind,new Rect(0,0,1080,728));
                var game=window.Round;
                Layout(window.Root); Write(window.Root,"Ready"+kind+".png",704,506,1);
                Test(!game.Started && game.Credit(buddy,0)==0,"not started");
                window.Play();
                game.Step(.60);game.MoveTo(479);window.Refresh();
                Layout(window.Root); Write(window.Root,"Game"+kind+".png",704,506,2);
                window.Pause();double t=game.Time;game.Step(9.8);game.Click(game.X,240); Test(game.Time==t && game.Score==0,"paused physics");
                window.Play();
                int last=book.Points;
                switch(kind)
                {
                    case GameKind.Ball:game.Click(67,228);game.Step(1.3);break;
                    case GameKind.Hide:game.Click(GardenRun.Bush((game.Hole+1)%3),208);break;
                    case GameKind.Fly:game.Click(23,352);break;
                    case GameKind.Snow:game.MoveTo(game.TargetX>336 ? 64 : 609); game.Step(3.1);break;
                }
                Test(game.Misses>0 && game.Score==0 && game.Credit(buddy,0)==0 && book.Points==last,"a miss costs nothing "+kind);
                for(int i=0;i<550 && !game.Won;i++)
                {
                    switch(kind)
                    {
                        case GameKind.Ball:
                            game.Click(game.ProjectedX(game.Time+GardenRun.Flight),198);
                            game.Step(.34);Test(game.Shooting && game.TargetY<220,"ball arc");game.Step(.96);break;
                        case GameKind.Hide:
                            int past=game.Hole;
                            game.Click(GardenRun.Bush(game.Hole),235); Test(game.Shown,"pops up");
                            game.Step(1.12); Test(game.Won || game.Hole!=past,"hides again");break;
                        case GameKind.Fly:
                            game.Click(game.TargetX,game.TargetY);game.Step(.51);
                            Test(game.Reaching && !game.ButterflyPresent && game.Airborne,"mid air");game.Step(.56);break;
                        case GameKind.Snow:game.MoveTo(game.TargetX);game.Step(.04);break;
                    }
                    Test(game.X>=55 && game.X<=617 && game.Y>130 && game.Y<=308,"in frame");
                }
                Test(game.Won && game.Score==game.Goal,"play through "+kind);
                window.Refresh();window.Refresh();
                Test(game.Credited && game.Credit(buddy,0)==0 && book.Points==last+6 && book.Page.Wins==++won,"exactly one reward "+kind);
                if(won==1)
                {
                    Test(book.Unlocked==4 && book.Points==42,"one game backpack");
                    Layout(window.Root);Write(window.Root,"Win.png",704,506,1);
                    Click(panel,"BookPage");Click(panel,"Bag");
                    Test(book.Wear==(64|128),"backpack and flower");
                    Photograph(panel,"ClosetPage","NewOutfit");
                }
                if(won==3)
                {
                    Click(panel,"BookPage");Click(panel,"Moon");Test(book.MoonBed,"apply bed");
                    Photograph(panel,"HomePage","NewHome");
                }
                window.Play();Test(window.Round!=game && window.Round.Score==0 && window.Round.Started,"again");
                window.Close();
            }
            Test(book.Page.ThrowsWon==1 && book.Page.SnowsWon==1 && book.Page.FluttersWon==1 && book.Page.HidesWon==1 &&
                 book.Page.Text().Contains("追蝴蝶") && book.Page.Photo && book.Page.Row==27,"four journal counters + pinned portrait");
            buddy.Play(Move.Milk,23000);buddy.Play(Move.Cream,26000);
            Click(panel,"BookPage"); Click(panel,"Wish"); Test(book.Points==66 && buddy.Action==Move.Wish,"wish enabled and played");
            buddy.PhotoBed=true;buddy.PhotoFrame=new Frame(16,5);buddy.Snapshot();
            var read=new Storage(tmp).Open(DateTime.Today);
            Test(read.Version==6 && !read.Migrated && read.Page.Wins==4 && read.Points==66 && read.Wear==(64|128) && read.MoonBed &&
                 read.Page.MoonBed && read.Page.Photo && read.SeasonChoice==4,"4.0 persisted");
            read.Visit(DateTime.Today.AddDays(30));
            Test(read.Points==66 && read.Page.Wins==0 && read.Unlocked==6,"no decay or rollover");
            Console.WriteLine("Seasons, all four games from misses to success, pause, replay, gates and reload OK");
        }
        static void Art(Sprites art)
        {
            var seen = new HashSet<string>();
            for(int r=0;r<Sprites.Counts.Length;r++)
            for(int c=0;c<Sprites.Counts[r];c++)
            {
                Frame f = new Frame(r,c);
                var pic = new FormatConvertedBitmap(art[f],PixelFormats.Bgra32,null,0);
                byte[] px = new byte[192*208*4];
                pic.CopyPixels(px,192*4,0);
                int filled=0, edge=0;
                for (int i=3; i<px.Length; i+=4)
                {
                    if (px[i] < 40) continue;
                    int x = (i/4)%192, y=i/(4*192);
                    if (x==0 || x==191 || y==0 || y==207) edge++;
                    filled++;
                }
                Test(filled>2500 && edge==0,"visible unclipped pose "+f);
                seen.Add(f.ToString());
            }
            foreach(Move m in Enum.GetValues(typeof(Move)))
                for(int t=0; t<7000; t+=30)
                    Test(seen.Contains(Animation.At(m,t).ToString()),"frame "+m);
            Console.WriteLine("{0} embedded poses and clip sequences OK",seen.Count);
        }

        static void Write(Visual visual, string filename, int w, int h, int scale)
        {
            var bitmap = new RenderTargetBitmap(w*scale,h*scale,96*scale,96*scale,PixelFormats.Pbgra32);
            bitmap.Render(visual);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (var file=File.Create(Path.Combine(Out,filename))) encoder.Save(file);
        }
        static void Layout(FrameworkElement element)
        {
            element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            element.Arrange(new Rect(element.DesiredSize)); element.UpdateLayout();
        }
        static Brush ColorOf(string text) { return (SolidColorBrush)new BrushConverter().ConvertFromString(text); }
        static void Screens(Sprites art)
        {
            var brain = new Companion();
            int zoom=0; bool wasClosed=false;
            var controls = new Panel(brain,art,()=>1300,2,()=>wasClosed=true,i=>zoom=i,delegate{});
            var surface=controls.Root;
            Layout(surface);
            Test(surface.DesiredSize.Width==466 && surface.DesiredSize.Height>485 && surface.DesiredSize.Height<600,
                "menu size " + surface.DesiredSize);
            Write(surface,"Menu.png",466,(int)Math.Ceiling(surface.ActualHeight),2);
            Click(controls,"HomePage");
            Layout(surface); Write(surface,"Home.png",466,(int)Math.Ceiling(surface.ActualHeight),2);
            Click(controls,"ClosetPage");
            var items=controls.Find<System.Windows.Controls.Primitives.UniformGrid>("Hangers");
            foreach(int k in new[]{1,2,4}) ((Button)items.Children[k]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Test(brain.Book.Wear==22,"dress");
            Layout(surface); Write(surface,"Closet.png",466,(int)Math.Ceiling(surface.ActualHeight),2);
            Click(controls,"LogPage"); Click(controls,"Take");
            Test(brain.Book.Page.Photo && brain.Book.Page.Wear==22,"snapshot");
            Layout(surface); Write(surface,"Log.png",466,(int)Math.Ceiling(surface.ActualHeight),2);
            Click(controls,"BookPage");
            Layout(surface); Write(surface,"Album.png",466,(int)Math.Ceiling(surface.ActualHeight),2);
            Test(controls.BookOpen && !controls.Find<Button>("Shy").IsEnabled && !controls.Find<Button>("Love").IsEnabled,"locked gestures");
            var shelf=controls.Find<System.Windows.Controls.Primitives.UniformGrid>("Gifts");
            Test(shelf.Children.Count==6 && shelf.Children[0].IsEnabled && !shelf.Children[1].IsEnabled,"initial collection");
            ((Button)shelf.Children[0]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Test(brain.PresentIndex==0 && brain.Action==Move.Present,"replay gift");
            brain.Book.Points=15; brain.Book.Visit(DateTime.Today.AddDays(364)); controls.Refresh();
            Layout(surface); Write(surface,"Full.png",466,(int)Math.Ceiling(surface.ActualHeight),2);
            Test(controls.Find<Button>("Love").IsEnabled && shelf.Children[5].IsEnabled,"all gifts and love");
            Click(controls,"Shy"); Test(brain.Action==Move.Shy,"shy clicked");
            Click(controls,"Love"); Test(brain.Action==Move.Love,"love clicked");
            Click(controls,"PlayPage");
            Click(controls,"LogPage");
            Click(controls,"Earlier"); Test(!controls.Find<Button>("Take").IsEnabled,"past protected");
            Click(controls,"Later"); Test(controls.Find<Button>("Take").IsEnabled,"today");
            Click(controls,"HomePage"); Click(controls,"Bed"); Test(brain.InBed,"bed click");
            Click(controls,"Bed"); Test(!brain.Asleep,"wake in bed");
            bool come=false; controls.ComeNow=delegate {come=true;};
            Click(controls,"ComeNow"); Test(come,"cuddle click");
            foreach(Move food in new[]{Move.Milk,Move.Fish,Move.Cream}) { Click(controls,food.ToString()); Test(brain.Action==food,"feed "+food); }
            Click(controls,"PlayPage");
            bool snow=false; controls.Trip=delegate(bool flake){ snow=flake; };
            Click(controls,"Chase"); Test(snow && wasClosed,"snow");
            Click(controls,"Walk"); Test(!snow,"stroll");
            Console.WriteLine("Menu {0} x {1}",surface.ActualWidth,surface.ActualHeight);
            Click(controls,"S3"); Test(zoom==3,"resize");
            var actions = new[] {Move.Rub,Move.Berry,Move.Jump,Move.Wave,Move.Ask,Move.Sleep};
            foreach(Move m in actions)
            {
                wasClosed=false;
                Click(controls,m.ToString()); Test(brain.Action==m && wasClosed,"button "+m);
            }
            controls.Refresh();
            Test(controls.Find<TextBlock>("SleepWord").Text=="叫醒它","wake label");
            Click(controls,"Sleep"); Test(brain.Action==Move.Wake,"button wake");
            Click(controls,"Focus"); Test(brain.FocusEnd>0,"button focus");
            foreach(string key in new[]{"Follow","Nap","Talk","Explore"})
            {
                var box=controls.Find<CheckBox>(key); box.IsChecked=false;
                box.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
            }
            Test(!brain.Follow && !brain.Talk && !brain.AutoNap && !brain.Book.Explore,"options");
            var view = new PetView(); view.Draw(art[new Frame(11,3)],"再摸摸耳朵嘛");
            Layout(view); Write(view,"Pet.png",236,254,2);
            Console.WriteLine("Menu, settings and rendering OK");
        }
        static Frame Repeat(Move move,long t)
        {
            return t<0 || t>=Animation.Get(move).Duration ? Animation.At(Move.Idle,Math.Max(0,t)) : Animation.At(move,t);
        }
        static void Preview(Sprites art)
        {
            Directory.CreateDirectory(Path.Combine(Out,"frames"));
            const int w=1116, h=272;
            string[] names={"编程陪伴","读论文","完成庆祝","扑向光标","抱枕晚安"};
            Move[] clips={Move.Code,Move.Read,Move.Cheer,Move.Pounce,Move.NightLight};
            var fx=new Spark{Width=202,Height=196};
            Brush bg=ColorOf("#0C203A"),light=ColorOf("#EBF6FF");
            Brush[] cards={ColorOf("#1B3E61"),ColorOf("#19485A"),ColorOf("#4E3652"),ColorOf("#1F435B"),ColorOf("#2D355B")};
            Typeface face = new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal, FontWeights.SemiBold,FontStretches.Normal);

            for (int i=0;i<66;i++)
            {
                var d=new DrawingVisual();
                long t = (long)Math.Round(i*1000.0/12);
                Frame[] frames=new Frame[5];
                for(int j=0;j<5;j++)
                {
                    Move m=clips[j];
                    long time=t*Animation.Get(m).Duration/(j==2||j==3 ? 2750:5500);
                    frames[j]=Animation.At(m,time);
                    if(j==2){fx.Animate(Move.Cheer,time%Animation.Get(m).Duration);Layout(fx);}
                }
                using(var c=d.RenderOpen())
                {
                    c.DrawRectangle(bg,null,new Rect(0,0,w,h));
                    for (int j=0;j<5;j++)
                    {
                        double cx=118+j*220;
                        c.DrawRoundedRectangle(cards[j],null,new Rect(cx-105,11,210,250),17,17);
                        c.DrawImage(art[frames[j]],new Rect(cx-94,20,188,203.667));
                        if(j==2)c.DrawRectangle(new VisualBrush(fx){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=new Rect(0,0,202,196)},null,new Rect(cx-101,18,202,196));
                        var title=new FormattedText(names[j],CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,face,16,light,1.0);
                        c.DrawText(title,new Point(Math.Round(cx-title.Width/2),226));
                    }
                }
                Write(d,"frames/f"+i.ToString("000")+".png",w,h,1);
            }
            Console.WriteLine("Preview rendered OK");
        }
        static void PlayReel(Sprites art)
        {
            var type=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
            var fields=new List<LawnView>();
            var labels=new List<FormattedText>();
            var box=ColorOf("#DFFBFDFF"); var outline=ColorOf("#234767"); var bg=ColorOf("#F5FAFE");
            for(int i=0;i<4;i++)
            {
                var brain=new Companion();
                brain.ChooseSeason(i+1);
                var round=new GardenRun((GameKind)i,352+i);
                round.Start();
                var v=new LawnView(art,brain) {Game=round}; fields.Add(v);
                labels.Add(new FormattedText(GardenRun.Titles[i],CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,type,15,outline,1));
            }
            for(int frame=0;frame<60;frame++)
            {
                var board=new DrawingVisual();
                using(var dc=board.RenderOpen())
                {
                    dc.DrawRectangle(bg,null,new Rect(0,0,828,478));
                    for(int i=0;i<4;i++)
                    {
                        var v=fields[i];var g=v.Game;
                        if(i==0)
                        {
                            double aim=g.ProjectedX(g.Time+.7);g.MoveTo(aim);
                            if(frame==9 || frame==30 || frame==51) g.Click(aim,220);
                        }
                        if(i==1 && (frame==12 || frame==33 || frame==54)) g.Click(g.X,255);
                        if(i==2 && (frame==14 || frame==31 || frame==50)) g.Click(g.TargetX,g.TargetY);
                        if(i==3) g.MoveTo(g.TargetX);
                        g.Step(1.0/12);v.InvalidateVisual();Layout(v);
                        int x=10+(i%2)*409,y=10+(i/2)*234;
                        dc.DrawRoundedRectangle(new VisualBrush(v),null,new Rect(x,y,399,224),13,13);
                        dc.DrawRoundedRectangle(box,null,new Rect(x+11,y+10,88,30),9,9);
                        dc.DrawText(labels[i],new Point(Math.Round(x+55-labels[i].Width/2),y+15));
                    }
                }
                Write(board,"frames/g"+frame.ToString("000")+".png",828,478,1);
            }
            Test(fields[0].Game.Score==3 && fields[1].Game.Score==3 && fields[2].Game.Score>=2 && fields[3].Game.Score>=2,"garden reel");
        }
        static void Push(StudioWindow win,string name)
        {
            win.Btn(name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        static void StudioShot(StudioWindow win,int tab,string label)
        {
            win.Page(tab); Layout(win.Root);
            Write(win.Root,label+".png",552,548,2);
        }
        static void Fifth(Sprites art)
        {
            string tmp=Path.Combine(Out,"five-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tmp);
            string file=Path.Combine(tmp,"陪伴.json");
            string previous=Path.Combine(Out,"..","baseline","latest4.json");
            var codec=new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(Diary));
            if(File.Exists(previous)) File.Copy(previous,file);
            else
            {
                var v=new Diary{Version=4,Points=42,SizeIndex=0,PresentedDay=1,Celebrated=2,HasPosition=true,AnchorX=1302,AnchorY=761,Wear=64};
                v.Visit(DateTime.Today.AddDays(-1));v.Page.Head=2;v.Page.SnowsWon=1;v.Page.Photo=true;
                v.Visit(DateTime.Today);v.Page.Trips=3;v.Page.Head=5;
                using(var fs=File.Create(file)) codec.WriteObject(fs,v);
            }
            string original=File.ReadAllText(file);
            Diary old;
            using(var fs=File.OpenRead(file)) old=(Diary)codec.ReadObject(fs);
            var io=new Storage(tmp);var d=io.Open(DateTime.Today);
            Test(old.Version==4 && d.Version==6 && d.Migrated && !io.Error && old.Pages.Count<=d.Pages.Count,"v4 -> v6");
            foreach(var prop in typeof(Diary).GetFields())
            {
                if(prop.Name=="Version" || prop.Name=="Pages" || prop.Name=="Through" || !original.Contains("\""+prop.Name+"\""))continue;
                Test(object.Equals(prop.GetValue(old),prop.GetValue(d)),"kept v4 "+prop.Name);
            }
            for(int i=0;i<old.Pages.Count;i++)
            foreach(var prop in typeof(DayPage).GetFields())
                Test(object.Equals(prop.GetValue(old.Pages[i]),prop.GetValue(d.Pages[i])),"old diary "+prop.Name);
            Test(File.ReadAllText(file+".bak")==original,"real v4 backup");
            Console.WriteLine("Verified 4.0 -> 6.0 with {0} points and {1} pages, preserving all properties",d.Points,d.Pages.Count);
            var b=new Companion(d,()=>io.Save(d)); long t=0;b.LocalTime(DateTime.Today.AddHours(15),t); // A scheduled night greeting is a separate scenario.
            var panel=new Panel(b,art,()=>t,d.SizeIndex,delegate{},delegate{},delegate{});
            foreach(string tab in new[]{"PlayPage","GardenPage","HomePage","ClosetPage","BookPage"})
                Photograph(panel,tab,tab);
            int to=-1; panel.ShowStudio=k=>to=k;Click(panel,"Studio");Test(to==2,"advanced rewards");
            Click(panel,"PlayPage");Click(panel,"Studio");Test(to==0,"chat entry");
            var w=new StudioWindow(art,b,()=>t,new Rect(0,0,1440,770),0);
            w.F<TextBox>("Input").Text="今天实验又失败了";Push(w,"Send");
            Test(w.F<TextBox>("Input").Text=="" && b.Action==Move.Comfort,"comfort response");
            t=435;StudioShot(w,0,"Chat");w.Send("好，理一理");Test(b.Action==Move.Read && d.Page.Talks==2,"context retained");
            t=920;
            w.Send("CHAT-PRIVATE-CANARY");Test(!File.ReadAllText(file).Contains("CHAT-PRIVATE-CANARY"),"no text persisted");
            w.Page(1);
            Push(w,"Mode0");Test(d.WorkMode==1 && b.Action==Move.Code && d.Page.Codes==1,"desk mode");
            t=17000;
            Test(b.Tick(t,119,100).Row==32 && !b.WantsWalk(60000) && !b.WantsCuddle(95000),"coding loop");
            Push(w,"Mode1");Test(d.WorkMode==2 && b.SpiritPose(99000).Row==33 && d.Page.Reads==1,"reading loop");
            Push(w,"Mode0");
            w.F<TextBox>("Minutes").Text="0";Push(w,"Alarm");Test(d.AlarmUtc==0,"zero rejected");
            w.F<TextBox>("Minutes").Text="1441";Push(w,"Alarm");Test(d.AlarmUtc==0,"out of range");
            Push(w,"Short");Push(w,"Alarm");Test(d.AlarmUtc>DateTime.UtcNow.Ticks,"timer live");
            t+=870;StudioShot(w,1,"Desk");
            var q=w.F<CheckBox>("Quiet");
            Test(q.TranslatePoint(new Point(0,q.ActualHeight),w.Root).Y<=509,"all desk settings fit");Push(w,"Stop");Test(d.AlarmUtc==0,"cancel");
            Push(w,"Mode2");Test(!b.Working,"free mode");
            Push(w,"Do0");Test(b.Action==Move.Cheer,"celebrate");
            Push(w,"Do1");Test(b.Action==Move.Water,"drink");
            Push(w,"Do2");Test(b.Action==Move.NightLight,"night");
            StudioShot(w,2,"Rewards");StudioShot(w,3,"Surprises");
            w.F<TextBox>("Month").Text="2";w.F<TextBox>("Day").Text="30";Push(w,"DateSave");Test(d.Birthday==0,"bad birthday");
            w.F<TextBox>("Day").Text="29";Push(w,"DateSave");Test(d.Birthday==229,"leap birthday");
            Push(w,"DateClear");Test(d.Birthday==0,"forget birthday");
            w.Close();Test(w.F<StackPanel>("Rows").Children.Count==0 && w.F<TextBox>("Input").Text=="","clear conversation");
            var utc=new DateTime(2026,12,31,18,0,0,DateTimeKind.Utc);
            b.SetAlarm(60,utc);b.Focus(t);
            Test(b.AlarmText(utc.AddSeconds(5))=="00:59:55" && b.FocusEnd!=0,"independent clocks");
            var rd=new Storage(tmp).Open(DateTime.Today);var bb=new Companion(rd,()=>io.Save(rd));
            bb.AlarmTick(utc.AddMinutes(59),10);Test(!rd.Reminder,"not early");
            bb.AlarmTick(utc.AddMinutes(60),20);bb.AlarmTick(utc.AddMinutes(61),60);
            Test(rd.Reminder && rd.Page.Timers==1 && rd.AlarmUtc==0 && bb.Line(70).Contains("计时"),"fires once after restart");
            Test(new Storage(tmp).Open(DateTime.Today).Reminder,"unread persists");
            bb.SetAlarm(0,utc);Test(!rd.Reminder,"acknowledge");
            var c=new Companion();
            for(int i=0;i<Diary.Gates.Length;i++)
            {
                c.Book.Points=Diary.Gates[i]-1;Test(c.Book.Unlocked==i,"threshold before "+i);
                if(i>=6)c.Reward(i,t);
                c.Book.Points++;Test(c.Book.Unlocked==i+1,"threshold exact "+i);
                if(i>=6){Test(c.Book.Title==Diary.Ranks[i-6],"rank");c.Reward(i,t);}
                if(i==6)Test(c.Action==Move.Embrace,"hug");
                if(i==7)Test(c.Book.Computer,"computer");
                if(i==8){c.Play(Move.Sleep,t);Test(c.SpiritPose(t+10000).Row==39 && c.SpiritPose(t+10000).Column==2,"pajamas");}
                if(i==9)Test(c.Book.Aurora,"lodge");
                if(i==10)Test(c.Book.Starlight&&!c.Book.Computer,"cape");
                if(i==11)Test(c.Book.Album().Contains(c.Book.Met),"album");
            }
            var card=new StudioWindow(art,c,()=>t,new Rect(0,0,460,490),2);
            Test(card.Width<=460.01 && card.Height<=490,"small screen");
            Push(card,"Award5");Test(card.F<Grid>("Paper").Visibility==Visibility.Visible,"open album");Push(card,"Back");card.Close();
            var book=new Diary{Points=66,Celebrated=2,PresentedDay=1};
            var when=new DateTime(2026,5,10,12,0,0);
            book.Visit(when);book.Page.SnowsWon=2;book.Page.Berry=3;book.Page.Head=2;book.Visit(when.AddDays(1));
            var pet=new Companion(book,delegate{});pet.LocalTime(when.AddDays(1),0);
            Test(pet.Personality.Favorite==0 && pet.Personality.Character=="活泼玩伴","snack and character");
            Test(book.Recollection(true).Contains("2 局接雪花") && book.Recollection(true).Contains("昨天"),"replay");
            Test(!new Diary{Pages=new List<DayPage>()}.Recollection(true).Contains("接雪花"),"no fictional game");
            var words=new Conversation();
            Test(words.Reply("你喜欢吃啥",pet,50).Contains("草莓"),"answers from preference");
            pet.Tick(25000,null,null);Test(pet.Line(25000).Contains("接雪花"),"voluntary memory");
            pet.Tick(110000,null,null);Test(pet.Inviting,"ball invitation");
            pet.Desk(1,120000);pet.Tick(3000000,null,null);Test(pet.Action==Move.Water,"study rest");
            book.Visit(when.AddDays(20));Test(!book.Recollection(true).Contains("接雪花"),"skipped days not yesterday");
            Console.WriteLine("Desk, conversation privacy, reminder persistence, recall and all 12 unlock thresholds OK");
        }
        static void TouchFive()
        {
            var b=new Companion();
            b.PetDown(0);Test(b.Tick(2950,null,null).Row==11 && b.Tick(5400,null,null).Row==22,"sustained rub");
            b.Release(5800);Test(!b.Stroking && b.Action==Move.Belly,"release belly");
            for(int i=0;i<3;i++) b.Play(Move.EarRight,6600+i*840);
            Test(b.Book.Found(1) && b.Action==Move.Cover,"ear surprise");
            for(int i=0;i<5;i++) b.Play(Move.Berry,10000+i*3000);
            b.Tick(24400,null,null);
            Test(b.Book.Found(2) && b.Action==Move.Full && b.Book.Page.Berry==5,"berry surprise");
            var nose=new Companion();nose.Tick(10,3,9);nose.Tick(470,2,8);Test(nose.Action==Move.Sniff,"nose");
            nose.Tick(2200,2,8);nose.Tick(6300,2,8);nose.Tick(6890,3,9);Test(nose.Action==Move.Idle,"one sniff until withdrawal");
            nose.Tick(7000,70,50);nose.Tick(7100,3,9);nose.Tick(7650,3,9);Test(nose.Action==Move.Sniff,"sniff rearmed");
            var p=new Companion();
            for(int i=0;i<8;i++)p.Tick(70*i,i%2==0?-92:92,11);
            Test(p.Book.Found(3) && p.Action==Move.Pounce,"pounce");
            var g=new Gestures();
            foreach(int dir in new[]{-1,1})
            {
                var heart=new Companion();
                for(int i=0;i<=56;i++)
                {
                    double t=dir*Math.PI*2*i/56;
                    double x=16*Math.Pow(Math.Sin(t),3)*5;
                    double y=-(13*Math.Cos(t)-5*Math.Cos(2*t)-2*Math.Cos(3*t)-Math.Cos(4*t))*5;
                    heart.Tick(i*33,x,y);
                }
                Test(heart.Book.Found(0) && heart.Action==Move.Love,"heart "+dir+" got "+heart.Action);
            }
            for(int i=0;i<120;i++)Test(g.Capture(100*Math.Cos(i/18.0*Math.PI),100*Math.Sin(i/18.0*Math.PI),i*27)!=Move.Love,"not a heart");
            var cal=new Diary{Points=20,Celebrated=2,PresentedDay=1};
            var day=new DateTime(2026,12,1,13,0,0);
            cal.Visit(day);
            var f=new Companion(cal,delegate{});
            f.LocalTime(day,0);f.SetBirthday(1201);f.Tick(1400,null,null);Test(f.Action==Move.Cake && cal.Found(6),"birthday");
            f.Tick(7600,null,null);Test(f.Action!=Move.Cake,"once birthday");
            f.LocalTime(day.AddDays(6),10000);cal.PresentedDay=7;f.Tick(10500,null,null);Test(f.Action==Move.Camera,"week camera");
            f.LocalTime(day.AddDays(29),20000);cal.PresentedDay=30;f.Tick(20500,null,null);Test(f.Action==Move.Letter && cal.Letter().Contains(cal.Met),"letter");
            f.LocalTime(day.AddDays(30).AddHours(8),30000);f.Tick(30500,null,null);Test(f.Action==Move.Fireworks,"NYE");
            f.LocalTime(new DateTime(2027,1,1,1,0,0),41000);f.Tick(41200,null,null);Test(f.Action!=Move.Fireworks,"NYE once");
            var swing=new Kinetics();swing.Pull(75);swing.Advance(70,Move.Carry,10);
            Test(swing.Angle<0 && swing.Advance(190,Move.Land,110)<0,"inertia");swing.Advance(500,Move.Idle,0);Test(swing.Angle==0,"settled");
            Console.WriteLine("Pet gestures, drag, long rub, all 8 surprises OK");
        }
        static void Hit(HouseWindow w,string name){w.Btn(name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        static void ShowRoom(HouseWindow w,string name)
        {
            w.Refresh();w.F<Border>("Toast").Visibility=Visibility.Collapsed;Layout(w.Root);Write(w.Root,name+".png",896,672,1);
        }
        static void Fetch(HouseVisit v,int item)
        {
            Test(v.Go(item,true),"go "+item);
            for(int j=0;j<250 && v.Walking;j++)v.Advance(.02);
            Test(v.Standing(item) && v.Here==v.Spot(item,v.Home),"arrive "+item);
        }
        static void Sixth(Sprites art)
        {
            string tmp=Path.Combine(Out,"six-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tmp);
            string file=Path.Combine(tmp,"陪伴.json");
            string previous=Path.Combine(Out,"..","baseline","latest5.json");
            var codec=new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(Diary));
            if(File.Exists(previous)) File.Copy(previous,file);
            else
            {
                var v=new Diary{Version=5,Points=44,SizeIndex=0,PresentedDay=1,Celebrated=2,HasPosition=true,AnchorX=1320,AnchorY=745,Wear=64};
                v.Visit(DateTime.Today.AddDays(-2));v.Page.Head=2;v.Page.SnowsWon=1;v.Page.Photo=true;
                v.Visit(DateTime.Today);v.Page.Codes=3;v.Page.Talks=5;
                using(var fs=File.Create(file)) codec.WriteObject(fs,v);
            }
            string original=File.ReadAllText(file);Diary old;
            using(var fs=File.OpenRead(file))old=(Diary)codec.ReadObject(fs);
            var io=new Storage(tmp);var d=io.Open(DateTime.Today);
            Test(old.Version==5 && d.Version==6 && d.Migrated && !io.Error && old.Pages.Count<=d.Pages.Count,"v5 -> v6");
            foreach(var prop in typeof(Diary).GetFields())
            {
                if(prop.Name=="Version" || prop.Name=="Pages" || prop.Name=="Through")continue;
                Test(object.Equals(prop.GetValue(old),prop.GetValue(d)),"kept v5 "+prop.Name);
            }
            for(int i=0;i<old.Pages.Count;i++)
            foreach(var prop in typeof(DayPage).GetFields())
                Test(object.Equals(prop.GetValue(old.Pages[i]),prop.GetValue(d.Pages[i])),"kept day "+i+" "+prop.Name);
            Test(File.ReadAllText(file+".bak")==original && d.House.Valid(),"v5 unchanged");
            Console.WriteLine("Verified 5.0 -> 6.0 with {0} points and {1} pages, all fields preserved",d.Points,d.Pages.Count);
            var real=new Companion(d,()=>io.Save(d));real.LocalTime(DateTime.Now,1);
            var controls=new Panel(real,art,()=>5,d.SizeIndex,delegate{},delegate{},delegate{});
            Photograph(controls,"PlayPage","PlayPage");
            int visits=0;controls.OpenHouse=()=>visits++;Click(controls,"EnterHouse");Test(visits==1,"open room");
            var work=new Rect(0,0,1536,850);
            var w=new HouseWindow(art,real,work);
            ShowRoom(w,"House");
            Test(w.Board.Pick(new Point(434,160))==0 && w.Board.Pick(new Point(568,345))==6,"window and plant alpha hit");
            Test(w.Board.Pick(new Point(568,250))!=6,"no invisible sprite targets");
            var h=d.House;
            Test(h.Order(44).Count==10 && h.Order(0).Count==7 && h.Order(42).Count==10,"furnishing thresholds");
            Test(!h.Visible(2,29) && h.Visible(2,30) && !h.Visible(8,41) && !h.Visible(9,14),"progress");
            Hit(w,"Edit");w.Choose(5);ShowRoom(w,"Edit");
            var box=new Point(745,435);Test(w.BeginDrag(box),"drag box");
            w.DragTo(new Point(70,382));w.EndDrag();var draft=w.Board.Plan;
            Test(draft.X[5]!=h.X[5] && w.EditMode.CanUndo && draft.Valid(),"draft");
            Hit(w,"Undo");Test(w.Board.Plan.SamePlan(h),"undo");
            w.Choose(6);Hit(w,"StoreItem");Test(!w.Board.Plan.Visible(6,d.Points),"hide");
            Hit(w,"Cancel");Test(h.Visible(6,d.Points) && !w.Board.Plan.CanWater("") && d.Page.Renovations==0,"no accidental commit");
            Hit(w,"Edit");w.Choose(5);w.EditMode.Move(753,444);Hit(w,"Commit");
            Test(h.X[5]==753 && d.Page.Renovations==1,"commit layout");
            Hit(w,"Edit");Hit(w,"Default");Test(w.Board.Plan.SamePlan(new HouseState()),"reset draft");
            Hit(w,"Undo");Hit(w,"Commit");Test(h.X[5]==753 && d.Page.Renovations==1,"undo reset");
            Hit(w,"Edit");w.Choose(6);Hit(w,"StoreItem");Hit(w,"Commit");
            Test(!h.Visible(6,d.Points) && h.Water(d)<0,"can't water hidden");
            Hit(w,"Water");Test(w.Board.Plan.Visible(6,d.Points) && w.EditMode.Selected==6,"rediscover hidden plant");Hit(w,"Commit");
            int start=d.Points;
            Hit(w,"Water");Test(w.V.BusyWater && !w.Btn("Edit").IsEnabled,"watering started");
            w.Tap(new Point(750,431));Test(w.V.BusyWater,"unsolicited tap protected");
            for(int k=0;k<35;k++)w.Tick(.1);
            Test(h.Stage==1 && d.Points==start+2 && d.Page.Sprinkles==1 && !w.V.BusyWater && !w.Btn("Water").IsEnabled,"progress daily");
            Test(h.Water(d)<0 && !h.Sow(),"repeat blocked");
            ShowRoom(w,"Watered");
            Hit(w,"OpenAlbum");Test(w.F<Image>("Print").Source==null,"empty album");Hit(w,"Return");Hit(w,"Snap");
            w.Tap(new Point(255,105));
            for(int k=0;k<70;k++)w.Tick(.1);
            Test(d.Page.HousePhotos==2 && Directory.GetFiles(w.GardenAlbum,"*.png").Length==2,"album snapshots");
            Hit(w,"OpenAlbum");Test(w.F<Image>("Print").Source!=null && w.Btn("Prev").IsEnabled,"load picture");
            Hit(w,"Prev");Test(w.Btn("Next").IsEnabled,"prev");Hit(w,"Next");ShowRoom(w,"Album");Hit(w,"Return");
            foreach(var image in Directory.GetFiles(w.GardenAlbum,"*.png"))
            using(var fs=File.OpenRead(image))
            {
                var pic=BitmapFrame.Create(fs,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
                Test(pic.PixelWidth==1728 && pic.PixelHeight==972,"2x room only");
            }
            Hit(w,"Quiet");Hit(w,"Light");Hit(w,"Light");Hit(w,"Weather");Hit(w,"Weather");
            Test(h.Quiet && h.Light==2 && h.Weather==2,"settings");
            var next=new Storage(tmp).Open(DateTime.Today);
            Test(next.Points==d.Points && next.House.SamePlan(h) && next.House.Stage==1 && next.House.Quiet && next.House.Light==2 && next.House.Weather==2 && !next.Migrated,"roundtrip");
            Test(d.Page.Text().Contains("家园相册") && d.Page.Text().Contains("浇了水") && d.Page.Text().Contains("布置"),"journal");
            for(int j=1;j<=3;j++)
            {
                d.Visit(DateTime.Today.AddDays(j*4));
                Test(h.Stage==j && h.Water(d)==2 && h.Water(d)==-1 && h.Stage==j+1,"skip days no loss");
            }
            Test(d.Points==start+8 && h.Stage==4 && h.Blooms==1 && h.BloomDay==d.Through && d.Page.Flowers==1 && d.Page.Text().Contains("开花"),"four days bloom");
            Fetch(w.V,3);w.V.Advance(3.6);ShowRoom(w,"Night");
            h.Light=1;h.Weather=1;Fetch(w.V,4);w.V.Advance(2.55);ShowRoom(w,"Bloom");
            Hit(w,"Water");Test(h.Stage==4,"requires second click");Hit(w,"Water");
            Test(h.Stage==0 && h.Blooms==1 && !h.CanWater(d.Through) && h.Water(d)<0,"replant");
            d.Visit(DateTime.Today.AddDays(13));Test(h.Water(d)==2,"water after replant");
            d.Visit(DateTime.Today);Test(h.Water(d)<0,"clock rewind");
            w.Close();

            var all=new Diary{Points=150};all.Visit(DateTime.Today);
            all.House.Hidden=0;
            var b=new Companion(all,delegate{});b.LocalTime(DateTime.Now,0);
            var v2=new HouseVisit(b);
            for(int i=0;i<Furnishings.N;i++)
            {
                var u=new Decorator(all);
                Test(u.Select(i),"unlocked");u.Move(-45,0);Test(u.Draft.Valid(),"min");
                u.Move(10000,999);Test(u.Draft.Valid(),"max");
                u.Toggle();Test(!u.Draft.Visible(i,150),"store");u.Undo();Test(u.Draft.Visible(i,150),"on stage");
                var wall=Furnishings.Wall(i);
                Test(u.Draft.Y[i]<=(wall?271:478),"layer bounds");
                Fetch(v2,i);Test(v2.Motion==HouseVisit.Actions[i],"action "+i);
                v2.Advance(.41);Test(art[v2.Pose]!=null,"room sprite");
            }
            var prototype=new HouseState();prototype.X[2]=10000;Test(!prototype.Valid(),"guard bounds");
            prototype=new HouseState{Stage=5};Test(!prototype.Valid(),"guard stage");
            var fresh=new Diary{Points=0};fresh.Visit(DateTime.Today);
            Test(!new Decorator(fresh).Select(10),"locked desk");
            var free=new Companion(fresh,delegate{});free.LocalTime(DateTime.Now,0);
            var auto=new HouseVisit(free);auto.Advance(27);
            Test(auto.Target>=0 && !auto.Manual,"self directed visit");
            for(int j=0;j<2100;j++)auto.Advance(.1);
            Test(fresh.Page.VisitsAtHome==0 && fresh.Points==0 && fresh.House.Stage==0 && fresh.Page.HousePhotos==0,"passive play no side effects");
            fresh.House.Quiet=true;auto.Idle();auto.Advance(100);Test(auto.Target==-1,"manual mode");
            fresh.House.Quiet=false;free.Focus(1);auto.Advance(100);Test(auto.Target==-1,"focus suppression");
            var compact=new HouseWindow(art,free,new Rect(0,0,806,500));
            Test(compact.Width<=806 && compact.Height<=500,"small screen");compact.Close();
            Console.WriteLine("Room OK: 13 actions, sunny/rain/snow, drag + undo + restore, progress, new plant, diary, 2x photo album");
        }
        static void HomeReel(Sprites art)
        {
            var book=new Diary{Points=44,SeasonChoice=4};book.Visit(DateTime.Today);
            var b=new Companion(book,delegate{});b.LocalTime(DateTime.Now,0);
            var v=new HouseVisit(b);
            var view=new RoomView(art,v);
            Directory.CreateDirectory(Path.Combine(Out,"frames"));
            int counter=0;
            foreach(int item in new[]{4,6,5,0,2,3})
            {
                book.House.Light=item==2 || item==3?2:1;
                book.House.Weather=item==4?1:item==6?2:3;
                book.House.Stage=item==4?1:item==6?2:4;
                v.Here=v.Spot(item,book.House);Fetch(v,item);
                double limit=item==3?5:item==6?3.95:item==5?5.32:item==4?5:6.2;
                for(int i=0;i<24;i++)
                {
                    if(i>0)v.Advance(limit/24);
                    var encoder=new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(view.Portrait(1)));
                    using(var stream=File.Create(Path.Combine(Out,"frames","h"+counter.ToString("000")+".png")))encoder.Save(stream);
                    counter++;
                }
            }
            Test(counter==144,"room reel");
        }
        static void VisibilityRules(Sprites art)
        {
            var screen=new System.Drawing.Rectangle(0,0,1920,1080);
            var work=new System.Drawing.Rectangle(0,0,1920,1032);
            var other=new System.Drawing.Rectangle(-2560,-80,2560,1440);
            var otherWork=new System.Drawing.Rectangle(-2560,-80,2560,1392);
            Test(ScreenCover.Classify(screen,work,screen,false,false)==Coverage.Full,"fullscreen on primary");
            Test(ScreenCover.Classify(screen,work,screen,false,true)==Coverage.Full,"borderless maximize to monitor");
            Test(ScreenCover.Classify(screen,work,work,true,true)==Coverage.Clear,"ordinary maximized");
            Test(ScreenCover.Classify(screen,screen,screen,true,true)==Coverage.Clear,"auto-hidden taskbar, normal frame");
            Test(ScreenCover.Classify(screen,screen,screen,false,true)==Coverage.Full,"auto-hidden taskbar, fullscreen");
            Test(ScreenCover.Classify(screen,work,other,false,false)==Coverage.Clear,"other display");
            Test(ScreenCover.Classify(other,otherWork,other,false,true)==Coverage.Full,"negative display coordinates");
            Test(ScreenCover.Classify(other,otherWork,screen,false,false)==Coverage.Clear,"negative display unoccupied");
            Test(ScreenCover.Classify(screen,work,new System.Drawing.Rectangle(-2560,-80,4480,1440),false,false)==Coverage.Full,"spanned monitor");
            Test(ScreenCover.Classify(screen,work,new System.Drawing.Rectangle(0,30,1920,1050),false,false)==Coverage.Clear,"top bar");
            Test(ScreenCover.Classify(screen,work,new System.Drawing.Rectangle(1,0,1919,1079),false,false)==Coverage.Full,"rounding");
            Test(ScreenCover.Classify(screen,work,System.Drawing.Rectangle.Empty,false,false)==Coverage.Clear,"empty rect");
            for(int k=0;k<65;k+=4)
            {
                var smaller=new System.Drawing.Rectangle(0,0,1920,1080-k);
                Test(ScreenCover.Classify(screen,work,smaller,false,false)==(k==0?Coverage.Full:Coverage.Clear),"edge "+k);
            }
            var q=new QuietTime();DateTime utc=new DateTime(2026,10,31,16,20,0,DateTimeKind.Utc);
            q.Observe(Coverage.Full,true,0,utc);Test(q.Hidden,"instant hide");
            q.Observe(Coverage.Transient,true,142,utc);q.Observe(Coverage.Clear,true,290,utc);
            q.Observe(Coverage.Clear,true,771,utc);Test(q.Hidden,"resist flicker");
            q.Observe(Coverage.Full,true,785,utc);q.Observe(Coverage.Clear,true,830,utc);
            q.Observe(Coverage.Clear,true,1431,utc);Test(!q.Hidden,"stable reveal");
            foreach(int minutes in new[]{15,30,60})
            {
                q.Snooze(minutes,utc);
                q.Observe(Coverage.Clear,true,2000,utc.AddMinutes(minutes).AddSeconds(-1));
                Test(q.Hidden && q.Snoozing && q.Status.Length>0,"snooze "+minutes);
                q.Observe(Coverage.Full,true,2010,utc.AddMinutes(minutes));
                Test(q.Hidden && !q.Snoozing,"manual timer expires behind full screen");
                q.Observe(Coverage.Clear,true,2020,utc.AddMinutes(minutes));
                q.Observe(Coverage.Clear,true,2800,utc.AddMinutes(minutes));
                Test(!q.Hidden,"manual completed");
                q.Snooze(minutes,utc);q.Observe(Coverage.Clear,false,3500,utc.AddMinutes(minutes));
                Test(!q.Hidden,"automatic off with snooze");
            }
            q.Snooze(0,utc);q.Observe(Coverage.Full,true,5000,utc.AddYears(2));
            q.Observe(Coverage.Clear,false,5200,utc.AddYears(2));
            Test(q.Hidden && q.Status.Contains("单击"),"permanent until manual");
            q.Reveal();Test(!q.Hidden && !q.Snoozing,"manual reveal");
            q.Observe(Coverage.Full,true,5300,utc);q.Reveal();q.Observe(Coverage.Full,true,5615,utc);
            Test(!q.Hidden && q.Bypass,"show this session");
            q.Observe(Coverage.Clear,true,6060,utc);q.Observe(Coverage.Clear,true,6750,utc);
            q.Observe(Coverage.Full,true,6800,utc);Test(q.Hidden && !q.Bypass,"show only for previous full screen");
            q.Observe(Coverage.Transient,true,7111,utc);q.Observe(Coverage.Transient,true,8000,utc);
            Test(q.Hidden,"short missing handles");q.Observe(Coverage.Transient,true,10000,utc);q.Observe(Coverage.Transient,true,11000,utc);
            Test(!q.Hidden,"stale window recovers");
            q.Observe(Coverage.Full,false,12000,utc);Test(!q.Hidden,"automatic off");

            string temp=Path.Combine(Out,"from60-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            string previous=Path.Combine(Out,"..","baseline","latest6.json");
            string file=Path.Combine(temp,"陪伴.json");
            if(File.Exists(previous))File.Copy(previous,file);
            else
            {
                var dummy=new Diary{Points=48,SizeIndex=0};
                dummy.Visit(DateTime.Today);dummy.House.Water(dummy);
                new Storage(temp).Save(dummy);
            }
            var io=new Storage(temp);string old=File.ReadAllText(file);
            var d=io.Open(DateTime.Today);
            Test(!io.Error && d.Version==6 && !d.KeepDuringFullscreen && d.House.Valid() && d.Pages.Count>0,"6.0 compatibility");
            var b=new Companion(d,()=>io.Save(d));
            b.LocalTime(DateTime.Now,0);
            var controls=new Panel(b,art,()=>0,d.SizeIndex,delegate{},delegate{},delegate{});
            bool snooze=false,automatic=true,pass=false;
            controls.Snooze=()=>snooze=true;
            controls.AutoHide=x=>{automatic=x;d.KeepDuringFullscreen=!x;io.Save(d);};
            controls.ClickThrough=x=>pass=x;
            Photograph(controls,"PlayPage","Quiet");
            Test(controls.Find<CheckBox>("AutoHide").IsChecked==true,"enabled by default");
            var auto=controls.Find<CheckBox>("AutoHide");
            auto.IsChecked=false;auto.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
            var through=controls.Find<CheckBox>("Pass");
            through.IsChecked=true;through.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
            Click(controls,"Snooze");
            var restored=new Storage(temp).Open(DateTime.Today);
            Test(!automatic && snooze && pass && restored.KeepDuringFullscreen,"preference persisted on disk");
            Test(restored.House.SamePlan(d.House) && restored.House.Stage==d.House.Stage && restored.House.Watered==d.House.Watered &&
                restored.Pages.Count==d.Pages.Count && restored.Points==d.Points && restored.SizeIndex==d.SizeIndex,"6.0 progress preserved");
            if(File.Exists(previous)) Test(File.ReadAllText(previous)==old,"read only sample");
            Console.WriteLine("6.0 compatibility: {0} points, plant {1}/4, {2} day(s). Visibility states, monitor geometry, panel and settings OK",d.Points,d.House.Stage,d.Pages.Count);
        }
        sealed class ProbeWindow:System.Windows.Forms.Form
        {
            protected override bool ShowWithoutActivation {get{return true;}}
        }
        static void NativeCoverage()
        {
            var screen=System.Windows.Forms.Screen.PrimaryScreen;
            var r=screen.Bounds;var center=new DPoint(r.Left+r.Width/2,r.Top+r.Height/2);
            using(var test=new ProbeWindow{Opacity=0,ShowInTaskbar=false,StartPosition=System.Windows.Forms.FormStartPosition.Manual,FormBorderStyle=System.Windows.Forms.FormBorderStyle.None})
            {
                test.Bounds=r;test.Show();test.Bounds=r;
                StationChecks106.Fullscreen(test,screen,Test);
                Test(ScreenCover.Examine(test.Handle,center,(uint)System.Diagnostics.Process.GetCurrentProcess().Id)==Coverage.Clear,"ignore own windows");
                test.Bounds=new System.Drawing.Rectangle(r.Left,r.Top,r.Width-100,r.Height);
                Test(ScreenCover.Examine(test.Handle,center,0)==Coverage.Clear,"partial HWND never hides");
                test.FormBorderStyle=System.Windows.Forms.FormBorderStyle.Sizable;
                test.Bounds=screen.WorkingArea;
                Test(ScreenCover.Examine(test.Handle,center,0)==Coverage.Clear,"ordinary work area");
                test.Hide();
                Test(ScreenCover.Examine(test.Handle,center,0)==Coverage.Clear,"hidden HWND ignored");
            }
            Console.WriteLine("Native screen probe passed on {0} x {1}",r.Width,r.Height);
        }
        static void WindowTests(Desktop desk)
        {
            DateTime utc=DateTime.UtcNow;
            var buddy=desk.Buddy;
            IntPtr hwnd=new System.Windows.Interop.WindowInteropHelper(desk).Handle;
            var center=new Point(desk.Left,desk.Top);
            Test(desk.TrayHasChoices && !desk.Away && StationChecks106.Visible(hwnd),"tray and visible host");
            var house=desk.House;
            Hit(house,"Edit");house.Choose(4);Hit(house,"StoreItem");
            var draft=house.EditMode;
            Test(draft.Dirty && !draft.Draft.Visible(4,buddy.Book.Points),"pending layout");
            desk.TestScreen=Coverage.Full;desk.PollView(10,utc);
            Test(desk.Away && !desk.IsVisible && !house.IsVisible && !StationChecks106.Visible(hwnd),"all windows hidden");
            desk.TestScreen=Coverage.Clear;
            desk.PollView(180,utc);Test(desk.Away,"debounced");
            desk.PollView(820,utc);
            Test(!desk.Away && desk.IsVisible && house.IsVisible && desk.House==house && house.EditMode==draft && draft.Dirty,"restore pending edits");
            Test(Math.Abs(desk.Left-center.X)<1 && Math.Abs(desk.Top-center.Y)<1,"original resting place");
            Hit(house,"Cancel");Hit(house,"Exit");Test(desk.House==null && buddy.Book.House.Visible(4,0),"normal after reveal");

            desk.OpenStudio(0);
            var entry=desk.Studio.F<TextBox>("Input");entry.Text="keep draft";
            desk.HideFor(15);Test(!desk.Studio.IsVisible,"chat hidden");
            desk.Reveal();Test(desk.Studio.IsVisible && entry.Text=="keep draft","chat input not lost");
            desk.Studio.Close();
            desk.OpenGame(GameKind.Hide);desk.Court.Play();desk.HideFor(0);
            Test(desk.Away && !desk.Court.IsVisible && desk.Court.Round.Paused,"game automatically paused");
            desk.Reveal();Test(desk.Court.IsVisible && desk.Court.Round.Paused,"user controls resume");
            desk.Court.Close();
            desk.OpenMenu();Click(desk.Controls,"Snooze");
            Test(desk.Away && desk.Controls==null && desk.Quiet.Snoozing,"one click snooze");
            desk.TestScreen=Coverage.Full;desk.PollView(1020,utc.AddMinutes(17));
            Test(desk.Away && !desk.Quiet.Snoozing,"snooze to auto");
            desk.SetAutomatic(false);
            Test(!desk.Away && desk.TrayHasChoices && buddy.Book.KeepDuringFullscreen,"manual override persisted");
            desk.SetAutomatic(true);
            Test(desk.Away && !buddy.Book.KeepDuringFullscreen,"reenable while fullscreen");
            desk.Reveal();Test(!desk.Away,"manual reveal");
            desk.TestScreen=Coverage.Clear;desk.PollView(1400,utc);desk.PollView(2130,utc);
            for(int k=0;k<6;k++)
            {
                desk.SetPassing(true);
                Test(desk.Passing && !desk.View.IsHitTestVisible && ScreenCover.PassesClicks(hwnd),"native pass through");
                desk.HideFor(30);desk.Reveal();
                Test(desk.Passing && desk.IsVisible && ScreenCover.PassesClicks(hwnd),"pass through after hide");
                desk.SetPassing(false);
                Test(!desk.Passing && desk.View.IsHitTestVisible && !ScreenCover.PassesClicks(hwnd) && desk.TrayHasChoices,"restore pointer");
            }
            int focus=buddy.Book.Page.Focus,alarms=buddy.Book.Page.Timers;
            buddy.Focus(1-Companion.FocusLength);buddy.SetAlarm(1,utc.AddMinutes(-2));
            desk.SetPassing(true);
            desk.HideFor(0);var activity=buddy.Action;
            desk.MaintainTimers(10,utc);desk.MaintainTimers(20,utc);
            Test(buddy.Action==activity,"no invisible reminder animation or duplicate followup");
            Test(desk.Away && buddy.Book.Reminder && buddy.FocusEnd==0 && buddy.Book.Page.Focus==focus+1 && buddy.Book.Page.Timers==alarms+1,"hidden clocks credited once");
            desk.TrayClick();
            Test(!desk.Away && !desk.Passing,"tray click restores both");
            Test(buddy.Line(50).Contains("专注") && buddy.Line(50).Contains("实验"),"combined wake notification");
            buddy.SetAlarm(0,utc);
            desk.StartWalk(false);Test(desk.Out,"walk before hide");
            desk.HideFor(60);Test(!desk.Out && !buddy.OnTrip && !desk.IsVisible,"interrupt trip");
            desk.Reveal();Test(desk.IsVisible && StationChecks106.Visible(hwnd),"available after trip");
            Console.WriteLine("Native hide, restore, pass-through, pending timers, pet, room, game and chat passed");
        }
        static void Live(Application app)
        {
            var desktop = new Desktop { Opacity = 0 };
            Exception failed = null; int passes=0;
            var beat = new DispatcherTimer { Interval=TimeSpan.FromMilliseconds(150) };
            beat.Tick += delegate
            {
                try
                {
                    var pt=new DPoint(440,400);
                    switch(++passes)
                    {
                        case 1:
                            Test(desktop.IsLoaded && desktop.View.Fox.Source!=null && !desktop.ShowInTaskbar && desktop.Topmost,"host");
                            desktop.Press(92,74,1,pt); Test(desktop.Buddy.Stroking,"press head");
                            desktop.Lift(); desktop.Press(95,178,1,pt);
                            desktop.Slide(new DPoint(400,392)); Test(desktop.Buddy.Action==Move.Carry,"left drag");
                            desktop.Slide(new DPoint(470,400)); Test(desktop.Buddy.Action==Move.Carry,"right drag");
                            desktop.Lift(); Test(!desktop.Buddy.Running && desktop.Buddy.Action==Move.Land,"up");
                            desktop.Press(95,178,1,pt); desktop.Lift(); Test(desktop.Buddy.Action==Move.Belly,"belly click");
                            desktop.Press(95,140,1,pt); desktop.Lift(); Test(desktop.Buddy.Action==Move.Wave,"body click");
                            desktop.Press(142,145,1,pt); desktop.Lift(); Test(desktop.Buddy.Action==Move.Tail,"tail click");
                            desktop.Press(43,45,1,pt); desktop.Lift(); Test(desktop.Buddy.Action==Move.EarLeft,"ear click");
                            desktop.Press(95,178,2,pt); desktop.Lift(); Test(desktop.Buddy.Action==Move.Jump,"double click");
                            desktop.OpenMenu(); break;
                        case 2:
                            Test(desktop.Controls!=null,"menu opened"); Click(desktop.Controls,"PrefsPage");desktop.Controls.Root.UpdateLayout(); Click(desktop.Controls,"S1");
                            Test(desktop.View.Scale==0.76,"size");
                            var slider=desktop.Controls.Find<Slider>("SizeSlide");
                            Test(slider.Value==76 && slider.ActualWidth>160,"size slider layout");
                            var row=desktop.Controls.Find<Button>("S0");
                            var pane=desktop.Controls.Find<StackPanel>("Preferences");
                            Test(row.TranslatePoint(new Point(0,row.ActualHeight),pane).Y<=396,"size presets visible");
                            double foot=desktop.Top+desktop.Height,center=desktop.Left+desktop.Width/2;
                            foreach(var perc in new[]{40,93,137,180,76}){
                                slider.Value=perc;
                                Test(desktop.View.Scale==perc/100d && desktop.Buddy.D8.ScalePercent==perc &&
                                  desktop.Controls.Find<TextBlock>("SizeValue").Text==perc+"%","size preview");
                            }
                            Test(Math.Abs(foot-desktop.Top-desktop.Height)<.9 && Math.Abs(center-desktop.Left-desktop.Width/2)<.9,"scale anchor");
                            slider.Value=93;
                            Click(desktop.Controls,"PlayPage");Click(desktop.Controls,"Berry"); break;
                        case 3:
                            Test(desktop.Buddy.Action==Move.Berry && desktop.Controls==null,"menu eat");
                            Test(desktop.Buddy.D8.ScalePercent==93 && desktop.Buddy.Book.SizeIndex==2,"custom size retained");
                            desktop.Zoom(1);
                            desktop.OpenMenu(); Click(desktop.Controls,"Sleep"); break;
                        case 4:
                            Test(desktop.Buddy.Asleep,"menu asleep");
                            desktop.Press(90,160,1,pt); desktop.Lift();
                            Test(desktop.Buddy.Action==Move.Wake,"tap wakes");
                            desktop.OpenMenu(); Click(desktop.Controls,"Chase");
                            Test(desktop.Out && desktop.Buddy.OnTrip,"trip begins"); break;
                        case 5:
                            desktop.OpenMenu(); Test(!desktop.Out,"menu interrupts walk");
                            Click(desktop.Controls,"BookPage"); Test(desktop.Controls.BookOpen,"real panel album");
                            Click(desktop.Controls,"GardenPage"); Click(desktop.Controls,"Play1"); break;
                        case 6:
                            Test(desktop.Court!=null && desktop.Court.IsLoaded && desktop.Controls==null,"game window");
                            desktop.Court.Find<Button>("Go").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));break;
                        case 7:
                            var w=desktop.Court;
                            Test(w.Round.Started && w.Round.Time>0 && desktop.Buddy.Busy,"timer active");
                            w.Pause(); Test(w.Round.Paused,"pause");
                            w.Play(); Test(!w.Round.Paused,"resume");
                            w.Find<Button>("Exit").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                            Test(desktop.Court==null,"return to desktop");
                            desktop.OpenMenu(); Click(desktop.Controls,"GardenPage"); Click(desktop.Controls,"Play2");
                            desktop.Court.Find<Button>("Choose").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                            Test(desktop.Court==null && desktop.Controls!=null &&
                                desktop.Controls.Find<StackPanel>("Garden").Visibility==Visibility.Visible,"return to garden");
                            Click(desktop.Controls,"Month1");
                            Click(desktop.Controls,"Landscape"); Test(desktop.Out && desktop.Buddy.OnTrip,"blossom trip");
                            desktop.OpenMenu(); Click(desktop.Controls,"GardenPage");Click(desktop.Controls,"Month4");
                            Click(desktop.Controls,"Landscape");Test(desktop.Buddy.Action==Move.Winter,"build snowman");
                            desktop.OpenMenu();Click(desktop.Controls,"Studio");break;
                        case 8:
                            Test(desktop.Studio!=null && desktop.Studio.IsLoaded && desktop.Controls==null,"studio is live");
                            desktop.Studio.Send("嗨");desktop.Studio.Page(1);desktop.Studio.Btn("Mode0").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                            Test(desktop.Buddy.Book.WorkMode==1,"live coding");
                            desktop.Studio.Btn("Exit").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                            Test(desktop.Studio==null && desktop.Buddy.Working,"study after close");
                            desktop.View.OpenChat();Test(desktop.Studio.Active==0,"bubble launches chat");
                            desktop.Studio.Close();desktop.OpenMenu();Click(desktop.Controls,"EnterHouse");break;
                        case 9:
                            Test(desktop.House!=null && desktop.House.IsLoaded && desktop.Buddy.Busy,"home opened from context menu");
                            Test(desktop.House.Board.ActualWidth==864,"room laid out");
                            Hit(desktop.House,"Edit");desktop.House.Choose(3);Hit(desktop.House,"StoreItem");Hit(desktop.House,"Cancel");
                            Test(desktop.Buddy.Book.House.Visible(3,0),"cancel restores");
                            WindowTests(desktop);
                            desktop.HideFor(15);break;
                        case 10:
                            Test(desktop.Away && !desktop.IsVisible,"stays hidden on dispatcher");
                            desktop.Reveal();break;
                        case 11:
                            Test(!desktop.Away && desktop.IsVisible && desktop.TrayHasChoices,"host returns on dispatcher");
                            SoulChecks.Live(desktop,Test);
                            PlayChecks.Live(desktop,Test);
                            ClassicChecks.Live(desktop,Test);
                            ResonanceChecks.Live(desktop,Out,Test);
                            GlideChecks.Live(desktop,Test);
                            WorldChecks.Live(desktop,Test);
                            LifeChecks.Live(desktop,Out,Test);
                            CareChecks.Live(desktop,Out,Test);break;
                        case 12:
                            var newest=(Desktop)app.MainWindow;
                            Test(newest!=desktop && newest.IsVisible && !desktop.IsVisible,"restored host alive");
                            Test(!newest.Options.Locked && newest.Options.Strength==75,"restored settings match snapshot");
                            newest.OpenMenu();Click(newest.Controls,"Quit"); beat.Stop(); break;
                    }
                }
                catch(Exception ex) { failed=ex; beat.Stop(); app.Shutdown(); }
            };
            desktop.Loaded += delegate { beat.Start(); };
            app.MainWindow=desktop; app.ShutdownMode=ShutdownMode.OnMainWindowClose;
            app.Run(desktop);
            if (failed!=null) throw failed;
            Test(passes==12,"close");
            Console.WriteLine("Invisible WPF host, press, drag, release, actions, menu and exit OK");
        }

        [STAThread]
        public static int Main()
        {
            try
            {
                var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                Test(AppDomain.CurrentDomain.SetupInformation.TargetFrameworkName==".NETFramework,Version=v4.8","WPF executable targets .NET Framework 4.8");
                bool legacyTls;
                Test(!AppContext.TryGetSwitch("Switch.System.Net.DontEnableSystemDefaultTlsVersions",out legacyTls)||!legacyTls,"OS TLS negotiation enabled");
                if(Environment.GetEnvironmentVariable("FOX_PAWS")!=null){PawChecks.Run(Out,Test);return 0;}
                if(Environment.GetEnvironmentVariable("FOX_FOCUS106")=="1")
                {
                    Focus106Checks.Run(Out,Test);
                    Console.WriteLine("PASS Focus - "+checkedCount+" assertions");
                    return 0;
                }
                string motionRun=Environment.GetEnvironmentVariable("FOX_MOTION106");
                if(!String.IsNullOrEmpty(motionRun)){
                    MotionChecks106.Timelines(Test);
                    Gesture106Checks.Run(Test);
                    if(motionRun!="fast")MotionChecks106.Images(Out,Test,motionRun);
                    Console.WriteLine("PASS motion 10.6 - "+checkedCount+" assertions");
                    return 0;
                }
                if (Environment.GetEnvironmentVariable("FOX_CURRENT") == "1")
                {
                    Focus106Checks.Run(Out,Test);
                    new Sprites().CheckSeated(Test);
                    MotionChecks106.Timelines(Test); Gesture106Checks.Run(Test); FrameClockChecks.Run(Test);
                    SavePageChecks.Run(Out,Test);
                    Save1053Checks.Run(Out,Test);
                    Interaction1053Checks.Run(Test);
                    Render1053Checks.Run(new Sprites(),Test);
                    Console.WriteLine("PASS 10.6.2 - "+checkedCount+" assertions");
                    return 0;
                }
                if (Environment.GetEnvironmentVariable("FOX_BLOOM_VERIFY") == "1")
                {
                    BloomBookTests.Run(Out,Test);
                    Console.WriteLine("PASS growth UI - "+checkedCount+" assertions");
                    return 0;
                }
                if (Environment.GetEnvironmentVariable("FOX_AI_VERIFY") == "1")
                {
                    LlmTransportTests.Run();
                    IceChatTests.Run(Out,Test);
                    Console.WriteLine("PASS AI window - "+checkedCount+" assertions");
                    return 0;
                }
                if (Environment.GetEnvironmentVariable("FOX_LOCAL_EXPORTS") == "1")
                {
                    LocalExportChecks.Run(Out, Test);
                    Console.WriteLine("PASS Local exports - "+checkedCount+" assertions");
                    return 0;
                }
                var trail111=Environment.GetEnvironmentVariable("FOX_TRAIL111");
                if(!String.IsNullOrEmpty(trail111)){
                    var a=new Sprites();
                    StudioChecks111.Run(a,Out,Test);
                    if(trail111!="studio"){
                        QuadChecks111.Run(a,Test);
                        SaddleChecks111.Run(a,Test);
                        TownChecks111.Run(a,Test);
                    }
                    Console.WriteLine("PASS Trail "+checkedCount);return 0;
                }
                var live110=Environment.GetEnvironmentVariable("FOX_LIVE110");
                if(!String.IsNullOrEmpty(live110)){
                    var a=new Sprites();
                    if(live110!="long"){
                        ExpressionChecks110.Run(a,Test);
                        RoutineChecks110.Run(a,Test);
                        TouchChecks110.Run(a,Test);
                    }
                    ContinuityChecks110.Run(a,Test,live110=="long");
                    Console.WriteLine("PASS Live "+checkedCount);return 0;
                }
                var clothing=Environment.GetEnvironmentVariable("FOX_WARDROBE108");
                if(!String.IsNullOrEmpty(clothing)){
                    var a=new Sprites();
                    WardrobeChecks108.Run(a,Out,Test);
                    if(clothing=="deep"){
                        LegChecks108.Run(a,Test);
                        WalkingChecks105.Run(a,Out,Test);
                        WardrobeChecks108.Walk(a,Test);
                    }
                    Console.WriteLine("PASS Clothing "+checkedCount);return 0;
                }
                var arcade=Environment.GetEnvironmentVariable("FOX_GARDEN107");
                if(!String.IsNullOrEmpty(arcade)){
                    var a=new Sprites();GardenChecks107.Run(a,Out,Test,arcade=="deep");
                    if(arcade=="deep")Seasons(a);Console.WriteLine("PASS Garden "+checkedCount);return 0;
                }
                var towns=Environment.GetEnvironmentVariable("FOX_TOWN_FX");
                if(!String.IsNullOrEmpty(towns)){TownFxChecks106.Run(new Sprites(),Out,towns,Test);return 0;}
                if(Environment.GetEnvironmentVariable("FOX_WATCH_OUTFIT")=="1"){
                    Desktop.WatchOutfit105(app,Test);return 0;
                }
                var style105=Environment.GetEnvironmentVariable("FOX_CHECK_PHASES");
                if(!String.IsNullOrEmpty(style105)){
                    OutfitIdleChecks105.Render(new Sprites(),int.Parse(style105),Test);return 0;
                }
                if(Environment.GetEnvironmentVariable("FOX_AUTO_DRESS")=="1"){
                    OutfitIdleChecks105.Run(new Sprites(),Out,Test);return 0;
                }
                if(Environment.GetEnvironmentVariable("FOX_PERFORM")=="1"){
                    SignatureChecks104.Run(new Sprites(),Out,Test);return 0;
                }
                string scan=Environment.GetEnvironmentVariable("FOX_WEAR_SCAN");
                if(!string.IsNullOrEmpty(scan))return CostumeAudit104.Run(scan,Out);
                if(Environment.GetEnvironmentVariable("FOX_CUFF_REPORT")=="1"){
                    string folder=Path.Combine(Out,"actions");Directory.CreateDirectory(folder);
                    NativeChecks102.Sheet(new Sprites(),folder,19,Move.Wave);return 0;
                }
                if(Environment.GetEnvironmentVariable("FOX_FEET_REPORT")=="1"){
                    FootfallChecks103.Study(new Sprites(),Out);
                    FootfallChecks103.Run(new Sprites(),Out,Test);return 0;
                }
                if(Environment.GetEnvironmentVariable("FOX_INK_REPORT")=="1"){
                    NativeChecks102.Run(new Sprites(),Out,Test);
                    Console.WriteLine("INK PASS - "+checkedCount+" assertions");
                    return 0;
                }
                if(Environment.GetEnvironmentVariable("FOX_CLASSIC_REPORT")=="1"){
                    ClassicChecks.Run(new Sprites(),Out,Test);
                    Console.WriteLine("CLASSIC PASS - "+checkedCount+" assertions");
                    return 0;
                }
                if(Environment.GetEnvironmentVariable("FOX_MENU_REPORT")=="1"){
                    var sample=new Sprites();
                    WorldChecks.Run(sample,Out,Test);EfficiencyChecks.Run(sample,Test);
                    VisibilityRules(sample);Art(sample);Deluxe(sample);Screens(sample);Seasons(sample);Fifth(sample);TouchFive();Sixth(sample);
                    Live(app);Console.WriteLine("MENU PASS - "+checkedCount+" assertions");
                    return 0;
                }
                Logic(); NewFeatures();NativeCoverage();
                Sprites sprites=new Sprites();
                Focus106Checks.Run(Out,Test);
                MotionChecks106.Timelines(Test); Gesture106Checks.Run(Test); FrameClockChecks.Run(Test);
                SavePageChecks.Run(Out,Test);
                FlowChecks102.Run(Test);
                StudioChecks111.Run(sprites,Out,Test);
                QuadChecks111.Run(sprites,Test);
                SaddleChecks111.Run(sprites,Test);
                TownChecks111.Run(sprites,Test);
                ExpressionChecks110.Run(sprites,Test);
                RoutineChecks110.Run(sprites,Test);
                TouchChecks110.Run(sprites,Test);
                ContinuityChecks110.Run(sprites,Test,false);
                OutfitIdleChecks105.Run(sprites,Out,Test);
                TailChecks105.Run(sprites,Test);
                WalkingChecks105.Run(sprites,Out,Test);
                WardrobeChecks108.Run(sprites,Out,Test);
                LegChecks108.Run(sprites,Test);
                TownChecks105.Run(sprites,Out,Test);
                TownFxChecks106.Run(sprites,Out,"check",Test);
                GardenChecks107.Run(sprites,Out,Test,true);
                SignatureChecks104.Run(sprites,Out,Test);
                FootfallChecks103.Study(sprites,Out);
                FootfallChecks103.Run(sprites,Out,Test);
                NativeChecks102.Run(sprites,Out,Test);
                ClassicMotion102Checks.Run(sprites,Test);
                Wardrobe102Checks.Run(sprites,Out,Test);
                PointerChecks102.Run(sprites,Out,Test);
                Interaction1053Checks.Run(Test);
                Render1053Checks.Run(sprites,Test);
                ClassicChecks.Run(sprites,Out,Test);
                ClassicWearChecks.Run(sprites,Out,Test);
                ClassicWelcomeChecks.Run(sprites,Out,Test);
                Spirit95Checks.Run(sprites,Out,Test);
                Town95Checks.Run(sprites,Out,Test);
                Snow100Checks.Run(sprites,Out,Test);
                Town100Checks.Run(sprites,Out,Test);
                ResonanceChecks.Run(sprites,Out,Test);
                StudyChecks.Run(sprites,Out,Test);
                GlideChecks.Run(sprites,Out,Test);
                WorldChecks.Run(sprites,Out,Test);
                SoulChecks.Run(sprites,Out,Test);
                BondChecks.Run(sprites,Out,Test);
                PlayChecks.Run(sprites,Out,Test);
                HabitatChecks.Run(sprites,Out,Test);
                DisplayChecks.Run(Out,Test);
                EfficiencyChecks.Run(sprites,Test);
                SnapshotChecks.Run(Out,Test);
                Save1053Checks.Run(Out,Test);
                CareChecks.Run(Out,Test);
                CursorChecks.Run(Out,Test);
                RoomLifeChecks.Run(sprites,Test);
                KeepsakeChecks.Run(Out,Test);
                LifeChecks.Run(sprites,Out,Test);
                LifeReel.Render(sprites,Out);
                VisibilityRules(sprites);Art(sprites); Deluxe(sprites); Screens(sprites); Seasons(sprites); Fifth(sprites);TouchFive(); Sixth(sprites);
                Live(app);
                Console.WriteLine("PASS - "+checkedCount+" assertions");
                return 0;
            }
            catch (Exception e) { Console.Error.WriteLine(e.ToString()); return 1; }
        }
    }
}
