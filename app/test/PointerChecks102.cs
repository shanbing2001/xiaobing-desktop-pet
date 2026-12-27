using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class PointerChecks102
    {
        static RenderTargetBitmap Render(FrameworkElement view,int w,int h)
        {
            view.Measure(new Size(w,h));view.Arrange(new Rect(0,0,w,h));view.UpdateLayout();
            var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
            bmp.Render(view);return bmp;
        }
        static int Coverage(FrameworkElement view)
        {
            var bmp=Render(view,236,254);
            var data=new int[236*254];bmp.CopyPixels(data,236*4,0);
            return data.Count(x=>x!=0);
        }
        static void CheckHit(Sprites art,Action<bool,string> test)
        {
            var idle=new Frame(0,0);
            Func<int,int,Spot102> at=(x,y)=>TouchMap102.At(idle,idle,0,x,y);
            test(at(90,64)==Spot102.Forehead && at(91,103)==Spot102.Nose &&
                at(91,119)==Spot102.Chin,"native forehead, nose, chin");
            test(at(47,34)==Spot102.EarTipL && at(128,39)==Spot102.EarTipR &&
                at(48,53)==Spot102.EarBaseL && at(129,52)==Spot102.EarBaseR,"tip/root, left/right");
            test(at(57,103)==Spot102.CheekL && at(126,105)==Spot102.CheekR,"native cheeks");
            test(at(85,189)==Spot102.Front && at(52,186)==Spot102.Hind &&
                at(95,168)==Spot102.Belly,"paw and belly separation");
            test(at(92,145)==Spot102.Scarf && at(54,142)==Spot102.Back &&
                at(148,151)==Spot102.Tail,"scarf, back, tail");
            for(int i=1;i<=28;i++){
                foreach(var shown in new[]{idle,new Frame(1,3),new Frame(2,3),new Frame(11,2),new Frame(3,2),new Frame(65,2)}){
                    var pose=art.FitPose102(shown,i,6);
                    var fit=TouchMap102.Fit(pose);
                    double x=shown.Row==2?Sprites.W-fit.x:fit.x;
                    test(TouchMap102.At(shown,pose,i,x,fit.y+14)==Spot102.Nose,"native nose "+i+"/"+shown);
                    test(TouchMap102.At(shown,pose,i,x,fit.y-14)==Spot102.Forehead,"native head "+i+"/"+shown);
                }
            }
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            CheckHit(art,test);
            var d=new Diary();d.Visit(new DateTime(2026,12,25));d.EnsureCare();d.EnsureLife();
            var b=new Companion(d,delegate{});b.LocalTime(new DateTime(2026,12,25,14,0,0),0);
            var p=b.Pointer102;
            Action<int,int,long> found=(actual,expected,t)=>{
                test(actual==expected,"trigger "+expected);
                b.NativeEgg(actual,t);
                test(p.Visible(t)==expected && (b.S100.NativeEggs&(1<<expected))!=0,"record "+expected);
            };
            int id=-1;
            for(int i=0;i<7;i++)p.Watch(-9,96,Spot102.Front,1100+i*100,false,out id);
            found(id,0,1700);
            p.Start(Spot102.Forehead,4000);
            for(int i=0;i<4;i++)id=p.Travel(i%2==0?-22:22,0,4050+i*90,0);
            found(id,1,4330);p.Update(4450,true,false,false);
            test(p.Fluff>.1 && p.Fast,"fast head rub");p.Release(4510,0,false,false,false);
            p.Start(Spot102.Chin,7000);
            test(p.Hold(9500,0,false)<0,"chin threshold");found(p.Hold(9620,0,false),2,9620);
            test(b.Asleep && !b.InBed,"fingertip pillow");p.Release(9710,0,false,false,false);
            b.Tick(9780,64,33);test(b.Asleep,"button release does not wake pillow");
            b.Play(Move.Wake,11200);
            for(int i=0;i<4;i++){
                p.Start(i%2==0?Spot102.EarTipL:Spot102.EarBaseR,13000+i*350);
                id=p.Ears()?3:-1;p.Release(13040+i*350,0,false,false,false);
            }
            found(id,3,14100);p.Update(14200,true,false,false);
            test(p.EarLeft!=p.EarRight,"individual ear pulse");
            for(int i=0;i<3;i++){
                long t=17000+i*640;
                if(i>0)test(p.RepeatPull(t) && TouchMap102.Action(Spot102.PullAgain)!=Move.Wave,"tug does not double-click");
                p.Start(i==0?Spot102.Scarf:Spot102.PullAgain,t);p.Travel(7,3,t+50,0);id=p.Release(t+200,0,false,false,false);
            }
            found(id,4,18500);
            var layer=new PointerArt102();
            test(!layer.Steps(true,true,520,298,.76,21000),"plant before printing");
            found(layer.Steps(true,true,498,298,.76,21150)?5:-1,5,21150);
            test(Coverage(layer)>0,"snow prints drawn");
            layer.Steps(true,false,498,298,.76,22200);
            test(Coverage(layer)==0,"snow prints expire");
            p.Start(Spot102.Belly,24700);
            found(p.Release(24760,4,false,false,false),6,24760);
            p.Update(25600,true,false,false);test(p.Roll>130 && p.Roll<230,"roll has a middle");
            b.D8.Theme=19;b.Play(Move.Jump,28000);b.Play(Move.Jump,29100);
            test(p.Visible(29100)==7 && (d.Snow.NativeEggs&128)!=0,"continuous graduation jumps");
            p.Update(29530,true,false,false);test(p.HatLift>.92,"hat apex");
            p.Start(Spot102.Nose,31400);p.Travel(-7,0,31450,1);
            found(p.Travel(6,0,31570,1),8,31570);p.Release(31600,1,false,false,false);
            test(b.Action==Move.Sneeze,"lab sneeze");
            test(p.Work(true,35000)<0,"keyboard latency");found(p.Work(true,38300),9,38300);
            test(p.Work(true,38500)<0,"keyboard cooldown");
            p.Start(Spot102.Front,41000);p.Lead(220,55,41400);
            test(p.Run>.3 && p.Run<=1,"long lead speeds up");
            found(p.Release(46500,0,true,false,false),10,46500);
            p.Start(Spot102.Nose,51000);
            test(p.Release(51110,0,false,false,b.Late102)<0,"daytime nose tap");
            b.LocalTime(new DateTime(2026,12,25,23,15,0),51130);
            p.Start(Spot102.Nose,51200);found(p.Release(51340,0,false,false,b.Late102),11,51340);
            test(d.Snow.NativeEggs==4095 && d.Snow.Discoveries==0,"separate native collector");
            var copy=new Storage(Path.Combine(output,"touch-"+Guid.NewGuid().ToString("N")));
            copy.Save(d);var read=copy.Open(new DateTime(2026,12,25,23,15,0));
            test(!copy.Error && read.Snow.NativeEggs==4095,"native eggs save and restore");
            b.ChangeBond(true,true);b.NativeEgg(0,56000);
            test(b.S100.NativeEggs==0,"paused memory and reset");
            p.Start(Spot102.Forehead,58000);
            for(int i=0;i<18;i++){p.Travel(i*.8,1,58000+i*78,0);p.Update(58000+i*78,true,false,false);}
            test(p.Close>.85 && p.Fluff<.1,"slow stroke softens");
            p.Release(59500,0,false,false,false);
            for(int i=0;i<15;i++)p.Update(59600+i*78,true,false,false);
            test(p.Close<.02,"eyes reopen smoothly");
            p.Start(Spot102.Chin,62000);p.Travel(32,4,62500,0);
            test(p.Hold(66000,0,false)<0,"moving pointer cannot be a pillow");
            p.Release(66100,0,false,false,false);p.ResetHover();
            p.Watch(127,-24,Spot102.None,67000,false,out id);p.Update(67000,true,false,false);
            p.Watch(112,-24,Spot102.None,67075,false,out id);p.Update(67075,true,false,false);
            test(p.LookX>.5 && Math.Abs(p.Lean)<.55,"eyes lead head");
            p.Watch(-116,-20,Spot102.None,67125,false,out id);p.Update(67125,true,false,false);
            p.Update(67225,true,false,false);
            test(p.EarLeft>0 && p.EarRight>0,"sweep raises ears");
            p.Update(67300,false,false,false);
            test(p.Lean==0 && p.Shift==0 && p.LookX==0 && p.EarLeft==0,"reduced motion clears feedback");
            Move nose=Move.Idle;
            for(int i=0;i<5;i++)nose=p.Watch(2,14,Spot102.Nose,69000+i*100,false,out id);
            test(nose==Move.Sniff,"pose-relative nose dwell");
            p.BeginEffect(6,71000);p.Start(Spot102.Chin,71200);
            test(p.Visible(71200)<0,"new touch interrupts earlier effect");
            var effect=new PointerArt102();
            for(int j=0;j<12;j++){
                if(j==5)continue;
                effect.Present102(j,Pointer102.Duration[j]/2,.76);
                test(Coverage(effect)>0,"visible accent "+j);
                effect.Present102(-1,0,.76);test(Coverage(effect)==0,"accent clears "+j);
            }
            var host=new Desktop();
            var win=new LinkWindow(host,art,host.Buddy,new Rect(0,0,1440,900),false,new Point());
            win.Page(13);
            test(win.Body.Children.OfType<Button>().Count(x=>x.Name.StartsWith("NativeEgg"))==12,"native collection page");
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(Render(win.Root,742,552)));
            using(var file=File.Create(Path.Combine(output,"NativeEggs102.png")))png.Save(file);
            win.NativePage102=false;win.Page(13);
            test(win.Body.Children.OfType<Button>().Count(x=>x.Content is StackPanel)==15,"snow collection page");
            win.Close();host.Close();
            Console.WriteLine("10.2 pointer: 28 outfits x 6 poses, gestures, 12 discoveries, pause/save, visual cleanup and both collection pages passed");
        }
    }
}
