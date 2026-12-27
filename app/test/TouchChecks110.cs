using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class TouchChecks110
    {
        static int Coverage(PointerArt102 layer){
            layer.Measure(new Size(236,254));layer.Arrange(new Rect(0,0,236,254));layer.UpdateLayout();
            var pic=new RenderTargetBitmap(236,254,96,96,PixelFormats.Pbgra32);
            pic.Render(layer);
            var rgba=new int[236*254];pic.CopyPixels(rgba,236*4,0);
            return rgba.Count(n=>n!=0);
        }
        internal static void Run(Sprites art,Action<bool,string> check){
            Frame idle=new Frame(0,0);
            int samples=0;
            for(int theme=0;theme<=28;theme++){
                foreach(var shown in new[]{idle,new Frame(1,1),new Frame(2,1),new Frame(3,2),new Frame(11,2)}){
                    var pose=art.FitPose102(shown,theme,6);
                    var a=TouchMap102.Fit(pose);
                    double cx=a.x,cy=a.y,span=a.span,roll=a.angle;
                    if(theme!=0)a.LensFit(out cx,out cy,out roll,out span);
                    bool left=theme!=0 && shown.Row==2;
                    if(left)cx=192-cx;
                    string id=theme+"/"+shown;
                    foreach(int sign in new[]{-1,1}){
                        var x=cx+sign*span*Math.Cos(roll*Math.PI/180);
                        var y=cy+(left?-sign:sign)*span*Math.Sin(roll*Math.PI/180);
                        check(art.AccessorySpot110(shown,pose,theme,0,4,x,y)==Spot102.Lenses,"lens "+id);
                    }
                    check(art.AccessorySpot110(shown,pose,theme,0,4,cx,cy+14)==Spot102.None,"nose clear "+id);
                    foreach(int wear in new[]{16,128})foreach(int style in new[]{0,128,192}){
                        double x=theme==0?(shown.Row==2?126:shown.Row==1?66:141):a.side?(left?128:64):a.pose==2?146:143;
                        double y=theme==0 && a.side?a.hy+73:a.side?141:a.pose==4?159:a.pose==2?161:155;
                        var expected=wear==128?Spot102.Expedition:Spot102.Caramel;
                        check(art.AccessorySpot110(shown,pose,theme,style,wear,x,y)==expected,"bag "+id+" "+wear+"/"+style);
                        check(art.AccessorySpot110(shown,pose,theme,style,wear,cx,cy)==Spot102.None,"bag clear of face "+id);
                        samples++;
                    }
                }
                Frame sleep=new Frame(13,4);
                check(art.AccessorySpot110(sleep,art.FitPose102(sleep,theme,12),theme,1023,149,140,156)==Spot102.None,"sleep "+theme);
            }
            foreach(int t in new[]{3,19}){
                check(art.AccessorySpot110(idle,art.FitPose102(idle,t,0),t,0,0,40,85)==Spot102.Tassel,"tassel "+t);
            }
            check(art.AccessorySpot110(idle,idle,0,0,2,81,38)==Spot102.Cap,"classic beret");
            check(art.AccessorySpot110(idle,idle,0,0,0,140,152)==Spot102.None,"bare tail");
            var diary=new Diary();diary.Visit(DateTime.Today);diary.EnsureCare();diary.EnsureLife();
            var b=new Companion(diary,delegate{});b.LocalTime(DateTime.Today.AddHours(14),0);
            var p=b.Pointer102;var layer=new PointerArt102();
            var kinds=new[]{Spot102.Expedition,Spot102.Caramel,Spot102.Lenses,Spot102.Cap,Spot102.Tassel};
            Move[] actions={Move.Expect,Move.Offer,Move.Lean,Move.EarLeft,Move.Wag};
            for(int i=0;i<kinds.Length;i++){
                long t=5000*i+100;
                b.D8.Theme=i==4?19:1;b.Book.Wear=new[]{128,16,4,2,0}[i];
                p.Start(kinds[i],t);p.Look110=b.LookCode110;p.AccentOrigin110=new Point(i<2?139:54,i<2?145:61);
                b.NoticePin110(t+117);
                check(b.Action==actions[i] && p.Showing110(t+250),"tap "+kinds[i]);
                p.Release(t+117,b.D8.Theme,false,false,false);p.Update(t+520,true,false,false);
                if(i==4)check(p.HatLift>.15,"graduation lift");
                layer.Pin110(kinds[i],p.AccentOrigin110,660,.76);
                check(Coverage(layer)>0,"accent "+kinds[i]);
                layer.Present102(-1,0,.76);
                check(Coverage(layer)==0 && !p.Showing110(t+2000),"accent end "+kinds[i]);
                p.Start(kinds[i],t+2050);p.Travel(8,0,t+2150,b.D8.Theme);b.NoticePin110(t+2175);
                check(!p.Showing110(t+2200),"pull suppresses accessory "+kinds[i]);
                p.Start(kinds[i],t+2650);b.NoticePin110(t+3400);
                check(!p.Showing110(t+3420),"hold suppresses accessory "+kinds[i]);
                p.Start(kinds[i],t+3750);b.D8.Style+=4;b.NoticePin110(t+3830);
                check(!p.Showing110(t+3930),"changed look "+kinds[i]);
                p.Release(t+3999,b.D8.Theme,false,false,false);
            }
            check(diary.Points==0 && diary.Snow.NativeEggs==0,"accessories do not grant points or consume eggs");
            int egg;
            p.Watch(-62,0,Spot102.None,27000,false,out egg);
            p.Watch(-38,0,Spot102.None,27056,false,out egg);p.Update(27056,true,false,false);
            p.Watch(-1,0,Spot102.None,27120,false,out egg);p.Update(27120,true,false,false);
            check(p.LookX>0 && p.LookX<.3,"bounded anticipation of a smooth sweep");
            foreach(bool slow in new[]{true,false})foreach(int sign in new[]{1,-1}){
                var chase=new Visit();
                var target=new Point(418+204*sign,340);
                check(chase.BeginPlay(new Rect(300,190,236,254),new Rect(0,0,1100,770),target,1,0,slow),"chase starts");
                int[] times={35,156,270,385,490};
                for(int i=0;i<times.Length;i++){
                    chase.Advance(target,chase.Leg+times[i]);
                    check(chase.Pose.Row==42 && chase.Pose.Column==5-Math.Abs(i-2),"single reach "+i);
                    check(chase.ChaseLook110.X*sign>0 && chase.ChaseLook110.Length<=.9,"chase gaze "+i);
                    if(i==2)check(chase.PawPhase110==8,"cuff peak");
                }
                chase.Advance(target,chase.Leg+540);
                check(chase.ChaseLook110.Length==0,"release before return");
                chase.Advance(target,2*chase.Leg+540);
                check(!chase.Active && chase.Position==chase.Home,"pursuit ends");
            }
            var host=new Desktop();host.Buddy.Book.Wear=16;
            var pt=new System.Drawing.Point(92,145);
            host.SurfacePress(139,153,1,pt);
            check(host.Buddy.Pointer102.Hit==Spot102.Caramel,"bag has priority over tail");
            host.Lift();
            check(host.Buddy.Action==Move.Offer,"bag release instead of high five");
            host.Close();
            Console.WriteLine("Accessory touch: "+samples+" bag positions, both lens centres, five accents, tap/hold/drag and look changes checked");
        }
    }
}
