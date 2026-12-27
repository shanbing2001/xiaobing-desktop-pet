using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
namespace Xiaobing
{
    internal static class ResonanceChecks
    {
        static void Snap(FrameworkElement r,string output,string name)
        {
            r.Measure(new Size(r.Width,r.Height));r.Arrange(new Rect(0,0,r.Width,r.Height));r.UpdateLayout();
            var b=new RenderTargetBitmap((int)r.Width,(int)r.Height,96,96,PixelFormats.Pbgra32);b.Render(r);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(b));
            using(var f=File.Create(Path.Combine(output,name+".png")))png.Save(f);
        }
        static void Legacy9(Sprites art,string output,Action<bool,string> test)
        {
            var loc=Path.Combine(output,"legacy9-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(loc);
            var previous=Path.Combine(output,"..","baseline","previous802.json");
            if(File.Exists(previous))File.Copy(previous,Path.Combine(loc,"陪伴.json"));
            var io=new Storage(loc);var d=io.Open(DateTime.Today);
            var b=new Companion(d,()=>io.Save(d));
            test(d.Dawn.ClassicArt && !d.Dawn.CalmRig,"enabled by default");
            int points=d.Points,days=d.Days,scale=d.Dawn.ScalePercent,items=d.Seven.Toys;
            int theme=d.Dawn.Theme,style=d.Dawn.Style,wear=d.Wear;
            int pageCount=d.Pages.Count;
            d.Dawn.ClassicArt=true;d.Dawn.CalmRig=true;b.Save();
            var restored=io.Open(DateTime.Today);
            test(restored.Dawn.ClassicArt && restored.Dawn.CalmRig && restored.Points==points &&
                restored.Days==days && restored.Dawn.ScalePercent==scale && restored.Seven.Toys==items &&
                restored.Dawn.Theme==theme && restored.Dawn.Style==style && restored.Wear==wear &&
                restored.Pages.Count==pageCount && restored.Follow==d.Follow,"9.0 migration & settings");
            b.D8.ClassicArt=false;b.D8.Theme=6;b.D8.Style=320;
            b.PhotoFrame=new Frame(3,2);b.Snapshot();
            var image=art.DayLook(b.Book.Page);
            b.Outfit8(2,4);
            test(image.IsFrozen && image==art.DayLook(b.Book.Page) && !b.Book.Page.PortraitRig &&
                b.Book.Page.PortraitTheme==6 && b.Book.Page.PortraitStyle==320,"pinned classic portrait");
            Console.WriteLine("9.0 settings, wardrobe, portrait, diary and migration OK. Used 8.0.2 copy: "+File.Exists(previous));
        }
        static void Test8(Sprites art,string output,Action<bool,string> test)
        {
            var loc=Path.Combine(output,"dawn-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(loc);
            var previous=Path.Combine(output,"..","baseline","latest75.json");
            if(File.Exists(previous))File.Copy(previous,Path.Combine(loc,"陪伴.json"));
            var io=new Storage(loc);var d=io.Open(DateTime.Today);
            int points=d.Points,sz=d.SizeIndex,toys=d.Seven.Toys;
            var b=new Companion(d,()=>io.Save(d));b.LocalTime(DateTime.Today.AddHours(15),0);
            test(d.Dawn.Effects==0 && d.Dawn.Theme==0 && d.Dawn.Details && d.Dawn.Type,"8 defaults");
            var words=new System.Collections.Generic.HashSet<string>();
            for(int z=0;z<13;z++)for(int j=0;j<48;j++)words.Add(Companion.Compose(z,j));
            test(words.Count>=600,"response pool");
            for(int i=0;i<8;i++){b.StartEgg(i,1200+i*200);test((d.Dawn.Eggs&(1<<i))!=0,"egg marked");}
            b.Play(Move.Aqua,4200);b.StartHand(90,78,4600);b.PetDown(4600);b.HandDelta(33,0,4800);
            test(b.Tick(5020,null,null).Row==82,"lean with hand");b.Release(5030);b.Tick(6500,null,null);test(b.Action==Move.Aqua,"resume aquarium");
            b.StartHand(92,78,8000);b.PetDown(8000);b.HandDelta(2,80,8600);test(b.Tick(8700,null,null).Row==84,"back stretch");b.Release(8800);
            b.StartHand(92,170,10000);b.HoldBody(Move.Belly,900,10900);b.StillBody(Move.Belly,1510,11510);test(b.Action==Move.Kicks,"belly tickles");
            for(int i=1;i<=8;i++){b.Outfit8(i,i*33);foreach(int r in new[]{0,1,2,9,10,11,12,75,61}){var f=new Frame(r,0);test(b.Costumed(f).Row==98+i && art.DawnLook(f,b,false)!=null,"costume");}}
            for(int i=0;i<4;i++)using(var stream=typeof(Sprites).Assembly.GetManifestResourceStream("cue"+i+".wav"))test(stream!=null && stream.Length>1000,"sound");
            test(!LinkWindow.AcceptUri("http://example.org") && LinkWindow.AcceptUri("http://localhost:8181/test"),"chat endpoint scope");
            foreach(int r in new[]{19,20,21,37,57})test(b.Costumed(new Frame(r,0)).Row==106 && b.Costumed(new Frame(r,0)).Column!=3,"no swapped outfit or false berry");
            test(Panel.Percent(d,sz)==Panel.Presets[sz],"legacy size");
            d.Dawn.ScalePercent=89;
            int count=d.Page.Outfits;
            b.Outfit8(8,264);test(d.Page.Outfits==count,"unchanged suit");
            b.Outfit8(0,0);test(d.Page.Outfits==count+1 && d.Wear==0 && b.Worn<0,"single classic reset");
            b.Outfit(2);b.Outfit8(7,0);
            test(d.Wear==0 && b.Worn<0 && d.Dawn.Theme==7,"no legacy collision");
            for(int outfit=1;outfit<=8;outfit++)for(int activity=0;activity<18;activity++)
                foreach(int ms in new[]{0,200,1400,4100,5199,5200,9000}){
                    var frame=DawnScene.TownFrame(outfit,activity,ms);
                    test(frame.Row==98+outfit && art.Ensemble(frame,1023)!=null,"suit continuity");
                }
            d.Dawn.Notes="测试便签";b.Save();var newer=new Storage(loc).Open(DateTime.Today);
            test(Panel.Percent(newer,newer.SizeIndex)==89 && newer.Dawn.Theme==7,"custom size and outfit save");
            test(newer.Dawn.Notes=="测试便签" && newer.Seven.Toys==toys && newer.SizeIndex==sz && newer.Points==points+4 && !io.Error && newer.House.SamePlan(d.House),"8 progress roundtrip");
            Console.WriteLine("8.0 prior save, 8 secrets, costume actions, gesture, "+words.Count+" dialogue combinations and audio passed");
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            Test8(art,output,test);
            DressChecks.Run(art,output,test);
            Legacy9(art,output,test);
            string old=Path.Combine(output,"..","baseline","latest70.json");
            string dir=Path.Combine(output,"res-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);string file=Path.Combine(dir,"陪伴.json");
            if(File.Exists(old))File.Copy(old,file);
            var store=new Storage(dir);var d=store.Open(DateTime.Today);
            var oldHome=d.House.Copy();int points=d.Points,size=d.SizeIndex,suit=d.Seven.Suit,wear=d.Wear,days=d.Pages.Count;
            var pet=new Companion(d,()=>store.Save(d));pet.LocalTime(DateTime.Today.AddHours(14),0);
            test(!store.Error && !store.ReadOnly && d.Link.Quality==1 && d.Link.Key==0 && d.Link.Soft && !d.Link.Meetings,"7.0 read and 7.5 defaults");
            d.Link.Name="小伙伴";pet.Save();var newer=new Storage(dir).Open(DateTime.Today);
            test(newer.Points==points && newer.SizeIndex==size && newer.Page.Day==d.Page.Day && newer.Pages.Count==days && newer.House.SamePlan(oldHome) && newer.Seven.Suit==suit && newer.Wear==wear && newer.Link.Name=="小伙伴","round trip 7.0 copy");
            string extra=Path.Combine(dir,"export.json");string invalid=Path.Combine(dir,"invalid.json");File.WriteAllText(invalid,"{}");
            int n=store.Backups().Length;
            test(store.ExportDiary(extra,d) && !store.ExportDiary(extra,d) && !store.ImportCopy(invalid) && store.ImportCopy(extra) && store.Backups().Length==n+1,"safe import export");
            test(Companion.Touch(92,118)==Move.Chin && Companion.Touch(84,188)==Move.Hold && Companion.Touch(108,166)==Move.Belly,"mini touch boundaries");
            double v=0,remaining=260;
            double d1=Desktop.PawDistance(remaining,16,ref v),d2=Desktop.PawDistance(remaining-d1,16,ref v);
            test(d2>d1 && d2<16*.39,"gentle takeoff");
            for(int j=0;j<160;j++){double step=Desktop.PawDistance(remaining,16,ref v);test(step>=0 && step<=Math.Min(16*.39,remaining),"bounded follow");remaining-=step;}
            test(remaining<.2,"settles at cursor");
            test(Companion.Touch(90,100)==Move.Sniff,"nose zone");
            pet.Play(Move.Carry,1000);test(pet.Line(1010)!="","carry feedback");pet.Release(1300);test(pet.Line(1301)!="","landing feedback");
            test(Desktop.IsMeeting("ms-teams.exe") && Desktop.IsMeeting("wemeetapp") && !Desktop.IsMeeting("MyTeams.exe") && !Desktop.IsMeeting(null),"meeting process exact");
            test(Desktop.RenderDelay(2,true,false,false,false)<Desktop.RenderDelay(1,true,false,false,false) && Desktop.RenderDelay(0,true,false,false,false)>30,"refresh settings");
            d.Talk=true;d.Seven.Motion=true;d.Points=200;d.Celebrated=d.Level;
            long t=11000;
            foreach(Move m in new[]{Move.Chin,Move.Squeeze,Move.Sniff,Move.Belly,Move.Tail,Move.Hold,Move.Rub,Move.Wave,Move.EarLeft,Move.EarRight,Move.Jump,Move.Cuddle})
            {
                t+=14000;pet.Play(m,t);pet.AnswerTap(m,t);string first=pet.Line(t);
                t+=14500;pet.Play(m,t);pet.AnswerTap(m,t);
                test(first!="" && pet.Line(t)!="" && first!=pet.Line(t),"non-repeating "+m);
            }
            t+=5000;pet.PetDown(t);pet.Stroke(120,t+340);pet.Stroke(120,t+370);pet.Tick(t+410,null,null);
            test(pet.Line(t+411).Contains("慢一点"),"speed response");
            test(pet.Tick(t+2050,null,null).Row==79 && pet.Tick(t+4400,null,null).Row==22,"holding to lap to belly");
            pet.Release(t+4500);t+=6000;
            var sequences=new[]{new[]{Move.Wake,Move.Yawn,Move.Stretch,Move.Scarf},new[]{Move.Aqua,Move.Think,Move.Peek},new[]{Move.Fetch,Move.Pounce,Move.Bundle},new[]{Move.Berry,Move.Tongue,Move.Groom,Move.Wag}};
            foreach(var list in sequences)
            {
                pet.Play(list[0],t);
                for(int i=1;i<list.Length;i++){t+=Animation.Get(list[i-1]).Duration+1;pet.Tick(t,null,null);test(pet.Action==list[i],"sequence "+list[i]);}
                t+=6000;
            }
            pet.Play(Move.Fetch,t);pet.Play(Move.Sleep,t+20);pet.Tick(t+3000,null,null);
            test(pet.Asleep,"new action cancels queue");
            var view=new PetView();view.SetScale(.56);
            for(int i=0;i<16;i++)
            {
                Move action=(Move)((int)Move.Chin+i);
                var frame=Animation.At(action,620);test(frame.Row==65+i && art[frame]!=null,"new row "+i);
                view.Prepare(frame,true,-1,t+=25);view.Draw(art[frame],"小伙伴，呼噜……别停嘛  +2");view.Animate(action,t,620);
            }
            test(!view.InTransition,"no overlay frame in action switches");
            view.Prepare(new Frame(0,1),true,-1,t+200);
            test(!view.InTransition,"blend cleaned");
        }
        static void Hit(LinkWindow hub,string label)
        {
            var b=hub.Body.Children.OfType<Button>().Single(x=>x.Name==label || x.Content as string==label);
            if(!b.IsEnabled)throw new Exception("Disabled "+label);
            b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        static void ClothesAndTown(Desktop d,LinkWindow hub,string output,Action<bool,string> test)
        {
            var fox=d.Buddy;int dress=fox.D8.Theme,style=fox.D8.Style;
            hub.Page(4);Hit(hub,"轻装混搭");Hit(hub,"换个姿势");
            Snap(hub.Root,output,"Lightwear");Hit(hub,"去小镇看看");Hit(hub,"穿上");
            test(fox.D8.Theme==0 && fox.D8.Style!=0,"lightweight style applies");
            Hit(hub,"去试衣间");Hit(hub,"恢复经典");
            Hit(hub,"Suit7");
            Snap(hub.Root,output,"Trial");
            Hit(hub,"去小镇看看");
            var children=hub.Body.Children;
            var town=children.OfType<DawnScene>().Single();
            test(town.ThemeId==7 && fox.D8.Theme==dress && fox.D8.Style==style,"trial independent of desktop");
            var roam=children.OfType<CheckBox>().Single();roam.IsChecked=true;roam.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Hit(hub,"星空营地");Hit(hub,"烤棉花糖");town=children.OfType<DawnScene>().Single();town.SampleAt(1280);
            test(town.ThemeId==7 && children.OfType<CheckBox>().Single().IsChecked==true,"trial survives scene switch");
            Snap(hub.Root,output,"Travel");town.Snap();
            Hit(hub,"取消");test(fox.D8.Theme==dress && children.OfType<DawnScene>().Single().ThemeId==dress,"trial canceled");
            Hit(hub,"去试衣间");Hit(hub,"Suit7");Hit(hub,"去小镇看看");Hit(hub,"穿上");
            test(fox.D8.Theme==7 && children.OfType<CheckBox>().Single().IsChecked==true,"town wear and roam");
            Hit(hub,"看流星");Snap(hub.Root,output,"Camp");
            Hit(hub,"去试衣间");Snap(hub.Root,output,"Dressed8");
            Hit(hub,"去小镇看看");
            foreach(int i in Enumerable.Range(0,6)){
                Hit(hub,LinkWindow.zones8[i]);
                var tasks=children.OfType<Button>().Where(b=>Canvas.GetLeft(b)==551 && Canvas.GetTop(b)<172).Select(b=>b.Content as string).ToList();
                test(tasks.Count==3,"town controls");
                for(int n=0;n<3;n++){
                    Hit(hub,tasks[n]);town=children.OfType<DawnScene>().Single();
                    town.SampleAt(1300);Snap(hub.Root,output,"Town"+i+"-"+n);
                    test(town.Acting && town.ThemeId==7,"town task");
                }
            }
            for(int i=0;i<6;i++){hub.Page(4);hub.Page(5);}
            test(fox.D8.Theme==7,"stable tabs");fox.Outfit8(dress,style);
            Console.WriteLine("8.0.1 slider, trial/cancel, 8 costumes x 18 actions, all 6 scenes, panorama and roam passed");
        }
        internal static void Live(Desktop d,string output,Action<bool,string> test)
        {
            d.OpenMenu();d.Controls.Find<Button>("Link").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var hub=d.Extra as LinkWindow;test(hub!=null,"link from panel");
            for(int i=11;i<16;i++){hub.Page(i);Snap(hub.Root,output,"SnowPage"+i);}
            for(int i=0;i<4;i++)test(hub.Card100(i,"纪念日","2026-12-25").PixelHeight==1020,"memory card "+i);
            hub.Page(8);
            var show=hub.Body.Children.OfType<CheckBox>().Single(k=>k.Content as string=="空闲时表演服装专属动作");
            test(show.IsChecked==true,"idle outfit default");
            show.IsChecked=false;show.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            test(d.Buddy.D8.PauseOutfits105,"pause only outfit shows");
            show.IsChecked=true;show.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            test(!d.Buddy.D8.PauseOutfits105,"restore outfit shows");
            for(int i=0;i<10;i++){hub.Page(i);Snap(hub.Root,output,"Link"+i);}
            Hit(hub,"下一个");Hit(hub,"暂停");Hit(hub,"继续");Hit(hub,"返回试衣间");
            test(hub.Body.Children.OfType<Button>().Count(b=>b.Name.StartsWith("Suit"))==28,"full classic wardrobe");
            for(int i=0;i<6;i++){hub.TestScene(i);Snap(hub.Root,output,"Place"+i);}
            ClothesAndTown(d,hub,output,test);
            hub.Page(3);
            Spirit95Checks.Live(d,hub,output,test);
            d.OpenExtra(9);var wheel=d.Extra as LinkWindow;Snap(wheel.Root,output,"Wheel");wheel.Close();
            d.LinkChoice(10);test(d.Buddy.Action==Move.Cuddle,"hug button");
            var p=new System.Drawing.Point(150,130);
            Action<Point> pressSurface=xy=>{ d.SurfacePress(xy.X,xy.Y,1,p);d.Lift(); };
            pressSurface(new Point(91,103));test(d.Buddy.Action==Move.Sniff,"nose click");
            pressSurface(new Point(91,118));test(d.Buddy.Action==Move.Chin,"chin click");
            pressSurface(new Point(57,102));test(d.Buddy.Action==Move.Squeeze,"cheek click");
            pressSurface(new Point(83,188));test(d.Buddy.Action==Move.Hold && !d.LeadingPaw,"paw tap release");
            d.OpenExtra(4);test(d.Extra is StudyWindow,"timers from menu");d.Extra.Close();
            var cfg=d.Buddy.Book.Link;
            int prior=cfg.Quality;cfg.Quality=2;
            pressSurface(new Point(91,118));test(d.Buddy.Action==Move.Chin && d.LiveSync,"active smooth mode");
            cfg.Quality=0;
            pressSurface(new Point(91,118));test(!d.LiveSync,"economy mode detaches from rendering");
            cfg.Quality=prior;
        }
    }
}
