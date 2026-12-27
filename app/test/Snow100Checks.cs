using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class Snow100Checks
    {
        static Companion At(DateTime date,int days=1){
            var d=new Diary{PresentedDay=1,Points=139,Celebrated=2};
            d.Visit(date.AddDays(1-days));d.Visit(date);d.EnsureLife();d.EnsureCare();
            var c=new Companion(d,delegate{});c.LocalTime(date,0);return c;
        }
        internal static void Run(Sprites art,string output,Action<bool,string> check){
            var date=new DateTime(2026,8,23,13,16,0);
            string original=Path.GetFullPath(Path.Combine(output,@"..\baseline\original\陪伴.json"));
            if(File.Exists(original)){
                string temp=Path.Combine(output,"legacy-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
                File.Copy(original,Path.Combine(temp,"陪伴.json"));
                var store=new Storage(temp);var old=store.Open(DateTime.Now);
                check(!store.Error && !store.UsingBackup && old.Spirit95.Rooms.Length==12 && old.Spirit95.Clothes.Length==29,"actual 9.5 copy");
                old.Dawn.ClassicArt=false;old.Snow.Light=false;var b100=new Companion(old,()=>store.Save(old));
                b100.LocalTime(DateTime.Now,0);b100.Think100(2000);store.Save(old);
                var reload=store.Open(DateTime.Now);
                check(!store.Error && reload.Points==old.Points && reload.Dawn.Theme==old.Dawn.Theme && reload.Dawn.ClassicArt &&
                    reload.Dawn.ScalePercent==old.Dawn.ScalePercent && reload.Link.Quality==old.Link.Quality &&
                    reload.Pages.Count==old.Pages.Count && reload.Snow.Stage==b100.Level100,"copy roundtrip");
                Console.WriteLine("Prior save isolated clone to 10.2.3 saved, reopened and compared");
            }
            var c=At(date);var s=c.S100;
            check(c.Level100==2 && !s.Light && !s.SkipWelcome,"snow defaults");
            for(int i=0;i<8;i++){c.Book.Points=Companion.Levels100[i];check(c.Level100==i,"levels "+i);}
            c.Book.Points=139;
            for(int j=0;j<20;j++)c.Tap100(Move.Rub,1,j*210);
            check(c.Visible100(4100)==1 && s.FirstHead=="2026-08-23","snow pancake");
            for(int j=0;j<4;j++)c.Tap100(Move.Squeeze,j%2==0?-1:1,7700+j*260);
            check(c.Visible100(8600)==2,"puffer");
            c.D8.Theme=20;c.Play(Move.Berry,12000);check(c.Visible100(12001)==7,"bunny");
            c.Play(Move.Berry,14000);c.Play(Move.Berry,16000);check(c.Visible100(16010)==6,"three favorite snacks");
            c.D8.Theme=24;c.Play(Move.Sneeze,19000);check(c.Visible100(19010)==8,"snowman");
            var a=At(date,30);
            a.Think100(15000);check(a.Visible100(15001)==12,"7 day letter");
            a.Play(Move.Idle,26000);a.Think100(50000);check(a.Visible100(50002)==13,"month");
            var g=At(date);g.S100.Graduation="2026-08-23";g.Think100(15000);
            check(g.Visible100(15010)==15 && g.S100.GraduatePhoto=="2026-08-23" && g.D8.Theme==0,"graduate photo and outfit");
            var b=At(date);b.Book.Birthday=823;b.Think100(15000);
            check(b.Visible100(15020)==14 && b.Book.LastCake=="2026-08-23","birthday");
            var late=At(date.AddHours(10));late.Desk(1,10);late.Think100(5000);late.Think100(1510000);
            check(late.Visible100(1510001)==11,"night shift");
            var data=g.Needs100(20000);
            check(data.Length==9 && data.All(x=>x>=0 && x<=100),"nine levels");
            c.Visit95(11);c.Wear95(28);check(c.S95.Rooms[11]==1 && c.S95.Clothes[28]==1,"new preferences");
            for(int j=0;j<15;j++)c.Egg100(j);
            check(c.S100.Discoveries==32767,"new register");
            c.S100.SkipWelcome=true;c.S100.Graduation="2027-06-18";
            c.ChangeBond(true,true);c.Egg100(1);
            check(c.S100.Discoveries==0 && c.S100.SkipWelcome && c.S100.Graduation=="2027-06-18" && c.S95.Rooms[11]==0,"pause/forget");
            string dir=Path.Combine(output,"signals");Directory.CreateDirectory(dir);
            string txt=Path.Combine(dir,"status.txt");
            File.WriteAllText(txt,"训练中|test");check(Desktop.ReadSignal100(txt,Desktop.Lab100)==2,"lab");
            File.WriteAllText(txt,"飘雪");check(Desktop.ReadSignal100(txt,Desktop.Weather100)==3,"snow");
            File.WriteAllText(txt,"junk");check(Desktop.ReadSignal100(txt,Desktop.Lab100)<0,"unknown");
            File.WriteAllText(txt,new string('x',900));check(Desktop.ReadSignal100(txt,Desktop.Lab100)<0,"bounded read");
            var sample=new DrawingVisual();
            using(var draw=sample.RenderOpen()){
                draw.DrawRectangle(Brushes.AliceBlue,null,new Rect(0,0,960,624));
                for(int i=0;i<15;i++){
                    var fox=art.ClassicLook(new Frame(i==9?16:0,4),i==14?19:i==6?20:i==7?24:0,0);
                    var image=new ClassicEffects().Paint(fox,new Touch100{Show=i+1,EventAge=1090},1300,true);
                    draw.DrawImage(image,new Rect(192*(i%5),208*(i/5),192,208));
                    check(image.Width==192,"egg image "+i);
                }
            }
            var bm=new RenderTargetBitmap(960,624,96,96,PixelFormats.Pbgra32);bm.Render(sample);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bm));
            using(var outp=File.Create(Path.Combine(output,"Eggs100.png")))png.Save(outp);
            var sizes=new DrawingVisual();
            using(var d=sizes.RenderOpen()){
                for(int row=0;row<4;row++){
                    double zoom=row%2==0?.76:.56;
                    for(int col=0;col<6;col++){
                        int suit=new[]{0,17,18,19,20,28}[col];
                        var src=art.ClassicLook(new Frame(0,0),suit,0);
                        double x=col*165,y=row*175;
                        d.DrawRectangle(row<2?Brushes.AliceBlue:PlayArt.Ink("#1C3454"),null,new Rect(x,y,165,175));
                        d.DrawImage(src,new Rect(x+82.5-96*zoom,y+87.5-104*zoom,192*zoom,208*zoom));
                    }
                }
            }
            var small=new RenderTargetBitmap(990,700,96,96,PixelFormats.Pbgra32);small.Render(sizes);
            var mini=new PngBitmapEncoder();mini.Frames.Add(BitmapFrame.Create(small));
            using(var outp=File.Create(Path.Combine(output,"Small100.png")))mini.Save(outp);
            var fx=new ClassicEffects();
            for(int i=0;i<=4800;i+=16){
                var img=fx.Paint(art[Animation.At(Move.Wave,i)],new Touch100{Opening=true,Intro=i},i,true);
                check(img.Width==192 && img.Height==208,"intro bounds");
            }
            for(int i=0;i<360;i++){
                var effect=new Touch100{Toy=1+i%10,TargetX=75,TargetY=109,Lab=i%9,Weather=i%6};
                var source=art.ClassicLook(new Frame(0,0),i%29,25);
                check(fx.Paint(source,effect,6000+i*17,true).Width==192,"effect bounds");
                check(fx.Paint(source,new Touch100(),6001+i*17,true)==source,"clean effect handoff");
            }
            Console.WriteLine("10.0 gestures, local status/weather, dates, eight levels, animations and pause passed");
        }
    }
}
