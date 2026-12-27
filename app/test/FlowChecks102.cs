using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Xiaobing
{
    internal static class FlowChecks102
    {
        internal static void Run(Action<bool,string> check)
        {
            var sample=new Sprites();
            var wait=Stopwatch.StartNew();
            sample.StartWarm102();
            while(!sample.SheetReady(19) && wait.ElapsedMilliseconds<6000){
                var frame=new DispatcherFrame();
                Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(delegate{frame.Continue=false;}));
                Dispatcher.PushFrame(frame);
                System.Threading.Thread.Sleep(5);
            }
            check(sample.SheetReady(11) && sample.SheetReady(81) && sample.SheetReady(14) &&
                sample.SheetReady(25) && !sample.SheetReady(55),"freeze and transfer optional action sheets");
            wait.Stop();
            var gait=new Gait102();
            for(int i=0;i<64;i++)
                check(gait.Advance(1,100+i*2.25,0,1,i*34,true,true)==i%16,"foot contact with travel "+i);
            check(gait.Advance(-1,240,0,1,2300,true,true)==0,"turn starts with both paws down");
            check(gait.Advance(-1,240,0,1,2350,true,true)==0,"no sliding while waiting");
            gait.Advance(0,240,0,1,2400,false,true);check(gait.Settled==2400,"tail decay starts at rest");
            foreach(double hz in new[]{30.0,60,75,90,120,144,165,240}){
                double step=Desktop.LimitPeriod102(3,1000/hz);
                check(step>=1000/hz-.01 && step>=8.08,"vsync cap "+hz);
            }
            var b=new Companion();b.LocalTime(new DateTime(2026,6,21,14,0,0),0);
            b.Book.Points=180;b.Book.Bond.Energy=80;
            b.Play(Move.Shy,1000);check(b.Manner(1030)==Manner102.Shy,"bashful ears");
            b.Play(Move.Jump,3500);check(b.Manner(3610)==Manner102.Excited,"spring");
            b.Play(Move.Sleep,4400);check(b.Manner(4810)==Manner102.Sleepy,"sleep cadence");
            var original=Ink102.Pose(Move.Idle,0,0);
            var live=sample.Display102(original,0,0,0,0,false,false) as WriteableBitmap;
            int[] baseline=new int[192*208],after=new int[192*208];
            live.CopyPixels(baseline,192*4,0);
            int contacts=0;var timer=Stopwatch.StartNew();
            for(int suit=1;suit<=28;suit++){
                for(int i=0;i<16;i++){
                    var wave=Ink102.Pose(Move.Wave,i,suit);
                    var image=sample.Display102(wave,suit,1023,0,0,false,false);
                    check(image==live,"reuse the live surface");
                }
                sample.Display102(original,0,0,0,0,false,false);
                live.CopyPixels(after,192*4,0);
                check(after.SequenceEqual(baseline),"no retained dressed pixel on live surface "+suit);
                contacts++;
            }
            for(int n=0;n<3;n++)foreach(int suit in new[]{0,1,4,6,19}){
                var rest=Ink102.Pose(Move.Sleep,17,suit);
                ImageSource bed=sample.Display102(rest,suit,1023,0,0,true,n%2==0);
                check(bed.Width==192 && bed.Height==208 && !live.IsFrozen,"sleeping on mutable surface");
            }
            Console.WriteLine("10.2 flow: cold load "+wait.ElapsedMilliseconds+" ms, 448 live wrist poses + "+contacts+" pixel-exact resets in "+timer.ElapsedMilliseconds+" ms, 8 refresh rates, distance and reverse OK");
        }
    }
}
