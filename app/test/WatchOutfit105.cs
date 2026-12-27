using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Threading;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        // End-to-end smoke test, real timer, disposable diary and hidden host.
        // No injection of a gesture, move, frame index or performance start.
        internal static void WatchOutfit105(Application app,Action<bool,string> check){
            var host=new Desktop{Opacity=0,ShowActivated=false};
            var b=host.Buddy;
            b.Book.Seven.AutoWork=false;
            b.Book.Link.Quality=2;b.Book.Follow=false;
            b.Outfit8(2,0);
            int points=b.Book.Points;
            var shown=new HashSet<int>();
            var poll=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(14)};
            long start=-1,stop=-1;
            poll.Tick+=delegate{
                if(b.Action==Move.Dress && host.useInk102 && host.ink.move==Move.Dress){
                    if(start<0)start=host.Now;
                    shown.Add(host.ink.special104*4+host.ink.between103);
                }else if(start>0 && b.Action==Move.Idle)stop=host.Now;
                if(stop>0 || host.Now>39000){
                    poll.Stop();host.Close();app.Shutdown();
                }
            };
            poll.Start();app.Run(host);
            Console.WriteLine("Live desktop auto performance. Start "+start+" ms, end "+stop+" ms, observed "+shown.Count+" samples.");
            check(start>=11000 && stop>start && shown.Count>=30,"auto performance on desktop");
            check(b.Book.Points==points && b.D8.Theme==2,"points and clothing");
        }
    }
}
