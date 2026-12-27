using System;

namespace Xiaobing
{
    internal static class FrameClockChecks
    {
        // Compare with the 10.5.2 callback cadence, driven by integer time
        // sampled when the UI thread enters the callback.
        sealed class Previous
        {
            long last=-1;
            double stamp, estimate, due;
            internal bool Ready(double present,long callback,int mode) {
                double span=present-stamp;stamp=present;
                if(span>=4 && span<=45){
                    if(estimate==0)estimate=span;
                    else if(span<estimate*1.4)estimate+=.14*(span-estimate);
                }
                double target=Desktop.LimitPeriod102(mode,estimate);
                if(callback+1.05<due || callback==last)return false;
                due=Math.Max(callback+target*.55,Math.Min(callback+target,due+target));
                last=callback;
                return true;
            }
        }
        internal static void Run(Action<bool,string> test)
        {
            foreach(int mode in new[]{1,2,3})foreach(int hz in new[]{30,50,60,75,90,120,144,165,240}){
                var clock=new FrameClock();
                int count=0, longest=0, previous=0;
                double expected=Desktop.LimitPeriod102(mode,1000.0/hz);
                for(int n=0;n<10*hz;n++){
                    double stamp=Math.Round(n*10000000.0/hz)/10000.0;
                    if(clock.Ready(stamp,mode)){
                        longest=Math.Max(longest,n-previous);
                        previous=n;count++;
                    }
                    if(clock.Ready(stamp,mode))throw new Exception("Duplicate composition timestamp");
                }
                test(Math.Abs(count-10000/expected)<2.05,"10s frame budget "+hz+" Hz mode "+mode+" = "+count);
                test(longest<=Math.Ceiling(expected*hz/1000-.00001)+1,"even spacing "+hz);
            }
            foreach(int hz in new[]{60,120})foreach(int jitter in new[]{0,2,4,6}){
                int mode=hz==60?2:3;
                var clock=new FrameClock();var old=new Previous();
                int prior=0,current=0;
                // Same synthetic compositor sequence, bounded callback latency.
                for(int i=0;i<hz*10;i++){
                    double stamp=i*1000.0/hz;
                    long enter=(long)Math.Floor(stamp+(i%7==0?jitter:i%3==1?jitter/2:0));
                    if(clock.Ready(stamp,mode))current++;
                    if(old.Ready(stamp,enter,mode))prior++;
                }
                Console.WriteLine("Simulated "+hz+" Hz, 10 s, 0-"+jitter+" ms callback jitter. 10.5.2="+prior+", 10.5.3="+current+" selected frames out of "+hz*10);
                test(current==hz*10 && current>=prior,"presentation clock independent of callback jitter");
            }
            var changing=new FrameClock();
            double now=0;
            foreach(double hz in new[]{144d,60d,120d,90d,60d}){
                for(int n=0;n<16;n++){now+=1000/hz;changing.Ready(now,2);}
                test(Math.Abs(changing.Interval-1000/hz)<.01,"switch monitor "+hz);
            }
            changing.Ready(now+=1000.0/30,2);
            test(Math.Abs(changing.Interval-1000.0/60)<.01,"one missed refresh does not change estimate");
            test(changing.Ready(now+=1000,2) && !changing.Ready(now+=1,2),"no catch-up after stall");
            test(changing.Ready(0,3) && !changing.Ready(0,3),"compositor timeline reset");
            changing.Reset();
            test(changing.Ready(0,1) && !changing.Ready(Double.NaN,1),"reconnect to composition");
        }
    }
}
