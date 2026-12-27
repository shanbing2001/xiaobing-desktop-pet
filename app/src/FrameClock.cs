using System;

namespace Xiaobing
{
    // Use the presentation timeline for deciding which frame to draw. The
    // simulation itself still uses the stopwatch so gameplay keeps real time.
    internal sealed class FrameClock
    {
        double previous, due, period, candidate;
        int quality = -1, votes;
        internal double Interval { get { return period; } }
        internal void Reset()
        {
            previous=due=period=candidate=0;
            quality=-1; votes=0;
        }

        void Sample(double gap)
        {
            // A missed refresh should not immediately halve the estimate. A
            // sustained change, e.g. dragging to another monitor, should.
            if(gap < 3.0 || gap > 46.0) { votes=0; return; }
            if(period==0) { period=gap; return; }
            if(Math.Abs(gap-period) <= period*.20) {
                period += .12*(gap-period);
                votes=0;
                return;
            }
            if(votes==0 || Math.Abs(gap-candidate)>candidate*.14) {
                candidate=gap; votes=1;
            } else {
                candidate += (gap-candidate)/++votes;
                if(votes>=4) { period=candidate; votes=0; }
            }
        }

        internal bool Ready(double stamp,int mode)
        {
            if(double.IsInfinity(stamp) || double.IsNaN(stamp))return false;
            double gap=stamp-previous;
            if(quality>=0 && gap==0)return false;  // repeated WPF layout pass
            if(quality<0 || gap<0 || gap>180) {
                Reset();
                due=stamp;
            } else {
                Sample(gap);
                if(mode!=quality)due=stamp;
            }
            previous=stamp;
            quality=mode;
            double span=Desktop.LimitPeriod102(mode,period);
            if(stamp+.28<due)return false;
            // Retain fractional time across frames without issuing a burst
            // after a stall or when the display switches refresh rates.
            due = (stamp-due >= span ? stamp : due) + span;
            return true;
        }
    }
}
