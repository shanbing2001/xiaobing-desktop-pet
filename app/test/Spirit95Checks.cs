using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;

namespace Xiaobing
{
    internal static class Spirit95Checks
    {
        static Companion At(DateTime day)
        {
            var d=new Diary{PresentedDay=1,Points=0,Celebrated=0};
            d.Visit(day);
            var pet=new Companion(d,delegate{});pet.LocalTime(day,0);
            return pet;
        }
        static void Save(BitmapSource b,string file)
        {
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(b));
            using(var output=File.Create(file))png.Save(output);
        }
        static void Poses(Sprites art,string output,Action<bool,string> test)
        {
            var visual=new DrawingVisual();
            var moves=new[]{Move.Idle,Move.Squeeze,Move.Chin,Move.Hold,Move.Belly,Move.Carry,Move.Sleep,Move.Cuddle,Move.Sneeze,Move.Wiggle,Move.Teddy,Move.Present,Move.Cheer,Move.Cuddle,Move.Startle,Move.Berry};
            int[] themes={0,10,13,16,11,14,4,6,9,0,4,15,0,13,12,10};
            using(var dc=visual.RenderOpen()){
                dc.DrawRectangle(PlayArt.Ink("#DCEFFF"),null,new Rect(0,0,4*200,4*218));
                for(int i=0;i<moves.Length;i++){
                    int ms=i==14?286:i==6?2100:i==8?1390:861;
                    var img=art.ClassicLook(Animation.At(moves[i],ms),themes[i],0,0,i==12?5:0);
                    test(img!=null && (img is BitmapSource?((BitmapSource)img).PixelWidth==192 && ((BitmapSource)img).PixelHeight==208:img.Width==192 && img.Height==208),"9.5 gestures and holiday rendering "+i);
                    double x=200*(i%4),y=218*(i/4);
                    dc.DrawRoundedRectangle(Brushes.White,null,new Rect(x+3,y+3,194,212),18,18);
                    dc.DrawImage(img,new Rect(x+4,y+5,192,208));
                }
            }
            var sheet=new RenderTargetBitmap(800,872,96,96,PixelFormats.Pbgra32);
            sheet.Render(visual);Save(sheet,Path.Combine(output,"Details95.png"));
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            string path=Path.Combine(output,"..","baseline","previous90.json");
            if(File.Exists(path)){
                string trial=Path.Combine(output,"trial95-"+Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(trial);File.Copy(path,Path.Combine(trial,"陪伴.json"));
                var io=new Storage(trial);var d=io.Open(DateTime.Today);
                test(!io.Error && !io.UsingBackup && !io.ReadOnly && d.Pages.Count>0,"9.0 load in sandbox");
                var app=new Companion(d,()=>io.Save(d));
                app.Save();var v=io.Open(DateTime.Today);
                test(v.Points==d.Points && v.Through==d.Through && v.Dawn.ScalePercent==d.Dawn.ScalePercent &&
                    v.Dawn.Theme==d.Dawn.Theme && v.Dawn.Style==d.Dawn.Style && v.Wear==d.Wear && v.Seven.Suit==d.Seven.Suit &&
                    v.KeepDuringFullscreen==d.KeepDuringFullscreen && v.House.SamePlan(d.House) && v.Page.Head==d.Page.Head &&
                    v.Dawn.ClassicArt==d.Dawn.ClassicArt && v.Pages.Count==d.Pages.Count && !io.Error,"9.0 full save roundtrip");
                app.Outfit8(16,1023);d.Dawn.Sets[2]=16*1024+1023;d.Link.Quality=3;app.Save();
                v=io.Open(DateTime.Today);
                test(v.Dawn.Theme==16 && v.Dawn.Sets[2]==17407 && v.Dawn.ClassicArt && v.Link.Quality==3 && v.Dawn.Style==1023,"9.5 saved look");
                test(v.Spirit95.Clothes[16]==1 && v.Spirit95.Seeded,"saved preference counts");
                test(app.ClearTraits95() && d.Wear==0 && d.Pages.Count==v.Pages.Count && d.Points==v.Points && d.Dawn.Theme==16,"reset preferences only");
                var repeat=new Companion(io.Open(DateTime.Today),delegate{});
                test(repeat.S95.Traits.Sum()==0 && repeat.S95.Clothes.Sum()==0,"reset survives reload");
                Console.WriteLine("9.5 migration on isolated 9.0 save, 16th wardrobe and preference reset passed");
            }
            DateTime day=new DateTime(2026,5,24,15,0,0);
            var b=At(day);
            for(int i=0;i<10;i++)b.Touch95(Move.Rub,220*i);
            test(b.Show95(2200)==0 && b.Action==Move.Cuddle && b.Show95(4750)<0,"ten head pats then release");
            for(int i=0;i<3;i++)b.Touch95(Move.Sniff,6000+260*i);
            test(b.Show95(6650)==1 && b.Action==Move.Sneeze,"triple nose");
            b.Tick(7700,null,null);test(b.Action==Move.Cover && !b.Book.Found(1),"sneeze then cover without triggering the ear secret");
            for(int i=0;i<4;i++)b.Touch95((i&1)==0?Move.EarLeft:Move.EarRight,10000+i*370);
            test(b.Show95(11400)==2 && b.EarSign95==1,"alternating ears");
            var idle=At(day);
            for(int i=0;i<21;i++)idle.Near95(-110,10,1000+1000*i);
            test(idle.Asleep && idle.SleepingBeside95 && idle.RestSide95<0 && !idle.InBed && (idle.S95.EggMask&64)>0,"sleep by cursor");
            idle.Play(Move.Wake,22500);test(!idle.SleepingBeside95,"separate when awake");
            idle.Play(Move.Startle,25000);test(idle.Guard95(26400)>.9 && idle.Guard95(29000)<.25,"post-startle easing");
            idle.Play(Move.Berry,30000);idle.Play(Move.Left,32400);test(idle.Warm95(41000)>.9 && idle.Warm95(54000)==0,"affect carries across actions");
            var evening=At(day.AddHours(8));evening.Outfit8(4,0);
            test(evening.Occasion95(5400) && evening.Show95(5700)==4 && !evening.Occasion95(13000),"night visit once");
            var christmas=At(new DateTime(2026,12,25,13,0,0));
            test(christmas.Occasion95(5400) && christmas.Show95(5500)==7 && christmas.PresentIndex==0,"Christmas gift");
            var eve=At(new DateTime(2027,2,5,20,0,0));
            test(!Companion.Eve95(new DateTime(2027,2,5,11,0,0)) && eve.Occasion95(5400) && eve.Show95(5500)==8 && eve.Book.Seven.Suit==0,"lunar eve outfit independent of wardrobe");
            var mark=At(day);mark.Book.Points=150;mark.Outfit8(10,0);mark.Snapshot();
            test(mark.Occasion95(6000) && mark.Show95(6200)==9 && mark.S95.PhotoTheme==10 && mark.Book.Page.Photo,"milestone keeps pinned portrait");
            mark.Outfit8(15,1023);test(mark.S95.PhotoTheme==10 && mark.S95.PhotoStyle==0 && mark.S95.Milestone==150,"saved look independent");
            mark.ChangeBond(true,false);int total=mark.S95.Traits.Sum(),flags=mark.S95.EggMask;
            mark.Play(Move.Rub,10000);mark.Visit95(3);mark.Wear95(11);mark.Egg95(4);
            test(mark.S95.Traits.Sum()==total && mark.S95.Rooms[3]==0 && flags==mark.S95.EggMask && mark.S95.Clothes[11]==0,"pause respected");
            test(Desktop.RenderDelay(3,true,false,true,false)==8 && Desktop.RenderDelay(2,true,false,true,false)==16 &&
                Desktop.RenderDelay(1,true,false,true,false)==24 && Desktop.RenderDelay(0,true,false,true,false)==42,"four cadence targets");
            test(art.ClassicLook(new Frame(0,0),9,1)!=art.ClassicLook(new Frame(0,0),0,0,1),"no cache collision");
            var nap=new Frame(13,4);
            var awake=art.ClassicLook(nap,11,16);
            var asleep=art.ClassicLook(nap,11,16,0,0,true);
            for(int i=0;i<96;i++){
                bool bed=i>=8 && i<56;
                test(art.ClassicLook(nap,11,16,0,0,bed)==(bed?asleep:awake) && asleep!=awake,"bed frame identity");
            }
            var drop=At(day);drop.PickUp(400);drop.Release(1200);drop.Straighten95(1200);
            drop.Tick(1570,null,null);test(drop.Action==Move.Scarf,"calm landing tidies clothing");
            Poses(art,output,test);
            Console.WriteLine("9.5 affect, pause, four cadences, gestures, calendar, keepsake and local memory passed");
        }
        internal static void Live(Desktop d,LinkWindow hub,string output,Action<bool,string> test)
        {
            hub.Page(10);
            var r=hub.Root;r.Measure(new Size(r.Width,r.Height));r.Arrange(new Rect(0,0,r.Width,r.Height));r.UpdateLayout();
            var b=new RenderTargetBitmap((int)r.Width,(int)r.Height,96,96,PixelFormats.Pbgra32);b.Render(r);
            Save(b,Path.Combine(output,"Link10.png"));
            test(hub.Body.Children.OfType<Button>().Any(z=>(string)z.Content=="重置偏好"),"personality panel");
            var st=d.Buddy.S95;
            st.PhotoDate="2026-12-26";st.PhotoTheme=10;st.Milestone=150;
            Save(hub.Keepsake95(),Path.Combine(output,"Milestone95.png"));
            hub.Close();
            var pt=new System.Drawing.Point(215,112);
            for(int i=0;i<3;i++){
                var p=new Point(91,103);d.SurfacePress(p.X,p.Y,i+1,pt);d.Lift();
            }
            test(d.Buddy.Action==Move.Sneeze,"triple click nose never turns into a jump");
            for(int i=0;i<10;i++){var p=new Point(90,73);d.SurfacePress(p.X,p.Y,i+1,pt);d.Lift();}
            test(d.Buddy.Action==Move.Cuddle,"rapid head pats through live hit map");
        }
    }
}
