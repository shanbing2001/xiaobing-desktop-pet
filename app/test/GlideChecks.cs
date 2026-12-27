using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class GlideChecks
    {
        static void Click(Button b){b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        static GlideRoute Plan(GlideKind kind,Rect pet,GlideScreen screen,double reach,Rect neighbor,bool alt=false)
        {
            return GlideRoute.Plan(kind,pet,screen,1,reach,new Rect(-1010,240,660,395),neighbor,alt);
        }

        internal static void Physics(Action<bool,string> test)
        {
            var opt=new GlideOptions();
            test(opt.Rail && opt.Peep && opt.Avoid && !opt.Climb && !opt.Gravity && !opt.Travel && !opt.Perch,"gentle defaults");
            var work=new Rect(-1400,-190,1400,900);
            var screen=new GlideScreen(new Rect(-1400,-190,1400,938),work);
            var pet=new Rect(-415,440,236,254);
            var other=new Rect(0,15,1260,635);
            test(opt.Limit(pet,work)==new Rect(-735,120,735,590),"local range clipped against work area");
            var box=new DataContractJsonSerializer(typeof(Diary));
            using(var s=new MemoryStream(System.Text.Encoding.UTF8.GetBytes("{\"Version\":6,\"Points\":85}")))
            {
                var legacy=(Diary)box.ReadObject(s);
                test(legacy.Points==85 && legacy.Glide.Range==1 && !legacy.Glide.Gravity && !legacy.Glide.Travel,"legacy diary");
                legacy.Glide.Range=2;legacy.Glide.Gravity=true;legacy.Glide.Rail=false;
                using(var copy=new MemoryStream())
                {
                    box.WriteObject(copy,legacy);copy.Position=0;
                    var saved=(Diary)box.ReadObject(copy);
                    test(saved.Glide.Reach==640 && saved.Glide.Gravity && !saved.Glide.Rail && saved.Points==85,"glide save round trip");
                }
            }
            foreach(GlideKind kind in Enum.GetValues(typeof(GlideKind)))
            {
                var r=Plan(kind,pet,screen,1200,other);
                test(r!=null && r.Duration>200 && r.Duration<23000,"plan "+kind);
                var last=pet.Location;
                bool visited=false,shifted=false;
                for(int t=0;t<=r.Duration;t+=13)
                {
                    var sample=r.Sample(t);
                    var bounds=new Rect(sample.Position,pet.Size);
                    double overlap=Rect.Intersect(work,bounds).Width;
                    if(kind==GlideKind.Travel)
                    {
                        var a=Rect.Intersect(work,bounds);var b=Rect.Intersect(other,bounds);
                        double total=(a.IsEmpty?0:a.Width*a.Height)+(b.IsEmpty?0:b.Width*b.Height);
                        test(total>=pet.Width*pet.Height-.01,"safe staggered crossing");
                    }
                    else test(overlap>=pet.Width-.01 && bounds.Top>=work.Top-.01 && bounds.Bottom<=work.Bottom+.01,"in bounds "+kind);
                    test((sample.Position-last).Length<28,"continuous "+kind);
                    if((sample.Position-r.Target).Length<.1)visited=true;
                    if(Math.Abs(sample.Offset)>90)shifted=true;
                    last=sample.Position;
                }
                test(visited && (kind!=GlideKind.Peep || shifted),"reached target "+kind);
                test(r.Sample(r.Duration+700).Position==pet.Location && r.Sample(r.Duration+700).Offset==0,"restore after a frame skip "+kind);
                var here=r.Sample(r.Duration/2);
                r.Retreat(r.Duration/2);
                test(r.Sample(0).Position==here.Position && r.Sample(r.Duration).Position==pet.Location,"smooth cancellation "+kind);
            }
            var drop=GlideRoute.Drop(new Rect(-915,38,236,254),work,1,false);
            var floor=work.Bottom-254;
            long contact=(long)Math.Round(Math.Sqrt(2*(floor-38)/2100)*1000);
            test(drop.Settle && drop.Sample(contact).Position.Y>floor-1 && drop.Sample(contact*5/4).Position.Y<floor-18 &&
                drop.Sample(drop.Duration).Position.Y==floor,"ballistic fall, rebound and settle");
            test(GlideRoute.Drop(new Rect(-915,floor,236,254),work,1,false)==null,"already on floor");
            var rail=Plan(GlideKind.Rail,pet,screen,120,other);
            test(Math.Abs(rail.Target.X-pet.X)<=120 && rail.Target.Y==floor,"limited taskbar walk");
            test(Plan(GlideKind.Peep,pet,screen,120,other)==null && Plan(GlideKind.Travel,pet,screen,320,other)==null,"respect automatic bounds");
            test(!rail.Clear(Rect.Empty,new Point(rail.Target.X+118,rail.Target.Y+123)) &&
                !rail.Clear(new Rect(rail.Target.X+35,rail.Target.Y+80,24,90),new Point(200,200)) &&
                rail.Clear(Rect.Empty,new Point(200,200)),"avoid mouse and active frame");
            test(GlideRoute.Plan(GlideKind.Perch,pet,screen,1,640,new Rect(-750,-30,500,500),other,false)==null,"no ledge headroom");
            test(Plan(GlideKind.Perch,pet,screen,640,other).Target.Y==240-pet.Height,"feet on the ledge");
            test(Plan(GlideKind.Travel,pet,screen,1200,new Rect(125,0,800,800))==null &&
                Plan(GlideKind.Travel,pet,screen,1200,new Rect(0,550,800,800))==null,"reject gap and narrow seam");
            test(Plan(GlideKind.Travel,pet,screen,1200,new Rect(-890,710,800,800)).Target.Y>=710,"vertical bridge");
            test(new GlideScreen(new Rect(-1438,-190,1438,900),work).RailSide==2 &&
                new GlideScreen(new Rect(-1400,-228,1400,938),work).RailSide==1,"side and upper taskbars");
        }

        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            Physics(test);
            var fox=new Companion();
            var picker=new GlideWindow(art,fox,new Rect(-1280,0,1280,770));
            int w=(int)picker.Width,h=(int)picker.Height;
            picker.Root.Measure(new Size(w,h));picker.Root.Arrange(new Rect(0,0,w,h));picker.Root.UpdateLayout();
            var bitmap=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
            bitmap.Render(picker.Root);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using(var file=File.Create(Path.Combine(output,"Glide.png")))encoder.Save(file);
            test(picker.Selected==-1 && picker.Left<0,"desktop walk panel");
            for(int i=0;i<7;i++)
            {
                var before=fox.Book.Glide.Enabled(i);
                Click(picker.Switches[i]);test(before!=fox.Book.Glide.Enabled(i),"independent control "+i);
                Click(picker.Switches[i]);
            }
            for(int i=0;i<4;i++){Click(picker.Limits[i]);test(fox.Book.Glide.Range==i,"range switch "+i);}
            Click(picker.Choices[5]);test(picker.Selected==5 && !fox.Book.Glide.Gravity,"gravity demo is non-destructive");
            var small=new GlideWindow(art,fox,new Rect(0,0,490,385));
            test(small.Width<=474.01 && small.Height<=369.01,"compact layout");small.Close();
            Console.WriteLine("Desktop routes, gravity, safe two-screen geometry, legacy settings and controls OK");
        }

        internal static void Live(Desktop host,Action<bool,string> test)
        {
            var buddy=host.Buddy;
            buddy.Play(Move.Idle,0);
            var home=new Point(host.Left,host.Top);
            double x=buddy.Book.AnchorX,y=buddy.Book.AnchorY;
            host.StartGlide(1);
            test(host.Gliding && buddy.OnTrip,"edge preview starts");
            host.SetPassing(true);
            test(!host.Gliding && !buddy.OnTrip && new Point(host.Left,host.Top)==home,"pass-through stops a preview");
            host.StartGlide(0);test(!host.Gliding,"preview respects pass-through");
            host.SetPassing(false);buddy.Play(Move.Idle,0);
            host.StartGlide(0);test(host.Gliding,"taskbar preview");
            host.HideFor(1);test(host.Away && !host.Gliding && !buddy.OnTrip,"hide cancels movement");host.Reveal();
            buddy.Play(Move.Idle,0);host.OpenMenu();host.StartGlide(1);
            test(!host.Gliding && host.Controls!=null,"picker and menu excluded");
            Click(host.Controls.Find<Button>("Dismiss"));
            test(buddy.Book.AnchorX==x && buddy.Book.AnchorY==y && !buddy.Book.Glide.Gravity,"preview preserves position");
        }
    }
}
