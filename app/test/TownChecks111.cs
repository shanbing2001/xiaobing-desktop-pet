using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class TownChecks111
    {
        static BitmapSource Draw(DawnScene scene,int ms)
        {
            scene.SampleAt(ms);
            scene.Measure(new Size(540,330));scene.Arrange(new Rect(0,0,540,330));scene.UpdateLayout();
            var pic=new RenderTargetBitmap(540,330,96,96,PixelFormats.Pbgra32);
            pic.Render(scene);pic.Freeze();return pic;
        }
        static bool Match(BitmapSource a,BitmapSource b)
        {
            int w=a.PixelWidth,h=a.PixelHeight;
            var aa=new int[w*h];var bb=new int[w*h];a.CopyPixels(aa,4*w,0);b.CopyPixels(bb,4*w,0);
            for(int i=0;i<aa.Length;i++)if(aa[i]!=bb[i])return false;
            return true;
        }
        internal static void Run(Sprites art,Action<bool,string> check)
        {
            int count=0;
            for(int i=0;i<=100;i++){
                double t=i*.01;
                check(Math.Abs(TownStep105.Time111(TownStep105.Travel(t))-t)<1e-7,"town acceleration inverse "+i);
            }
            for(int suit=1;suit<=28;suit++){
                if(!Sprites.FourPaws103(Sprites.ClassicCut(suit)))continue;
                count++;
                foreach(int sign in new[]{-1,1}){
                    var a=TownStep105.Leg(270,270+sign*134,.69,2.22);
                    var b=TownStep105.Leg(270,270+sign*134,.91,2.22);
                    for(int n=1;n<=7;n++){
                        double age1,age2;
                        var from=TownProps.Pad111(a,suit,n,out age1);
                        var later=TownProps.Pad111(b,suit,n,out age2);
                        var foot=Sprites.Foot111(suit,n*4%16,0,n%4<2,n%2==0);
                        double expected=270+sign*(n*13+foot.X-96)*160/192;
                        check(Math.Abs(from.X-expected)<.001 && (later-from).Length<.001 &&
                            Math.Abs(age2-age1-.22*2.22)<.001,"anchored town print "+suit+" / "+n);
                    }
                    var start=TownStep105.Leg(270,270+sign*134,.05).Stride(suit);
                    var stop=TownStep105.Leg(270,270+sign*134,.95).Stride(suit);
                    check(start.stance110>512 && stop.stance110>512 && a.Stride(suit).stance110==0,
                        "town gathers paws on approach and departure "+suit);
                }
            }
            check(count==8,"town knows the eight four-paw outfits");
            check(!TownProps.Grounded111(55,.36,5.2,1) && !TownProps.Grounded111(10,1.16,5.2,1)
                && TownProps.Grounded111(55,.68,5.2,1),"town has no marks in midair");
            var pet=new Companion();pet.LocalTime(DateTime.Today.AddHours(14),0);
            int[] suits={5,6,8,13,15,24,25,28};
            for(int zone=0;zone<12;zone++){
                var scene=new DawnScene(art,pet,zone);
                scene.FixedTime(25100);scene.TryOn(suits[zone%8],64,zone%2==0?16:128);
                pet.Book.House.Weather=2;pet.D8.CalmRig=false;
                scene.StartRoute100();
                var rain=Draw(scene,1170);
                Draw(scene,1538);
                check(Match(rain,Draw(scene,1170)),"town replay independent of frame order "+zone);
                pet.Book.House.Weather=3;
                if(zone!=5 && zone!=11)
                    check(!Match(rain,Draw(scene,1170)),"town follows window weather "+zone);
                pet.D8.CalmRig=true;
                Draw(scene,1430);
                check(scene.Acting && pet.D8.Theme==0 && pet.Book.Wear==0,"town trial stays local "+zone);
            }
            Console.WriteLine("Town 111: eight four-paw themes, fixed landing points, takeoff and braking, twelve weather / replay checks");
        }
    }
}
