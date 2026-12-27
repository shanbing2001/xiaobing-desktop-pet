using System;
using System.Globalization;

namespace Xiaobing
{
    internal enum FocusMode106 { Ready, Running, Paused }

    internal static class FocusClock106
    {
        internal const int Default=45, Legacy=25, Maximum=180;
        internal static readonly int[] Presets={15,25,45,60,90};
        internal static bool Valid(int n){return n>=1 && n<=Maximum;}
        internal static int Preference(int n){return Valid(n)?n:Default;}
        internal static bool Parse(string text,out int minutes)
        {
            minutes=0;
            if(string.IsNullOrWhiteSpace(text))return false;
            string s=text.Trim();
            if(s.Length>3)return false;
            foreach(char c in s)
            {
                int n=c>='０' && c<='９'?c-'０':c-'0';
                if(n<0 || n>9)return false;
                minutes=minutes*10+n;
            }
            return Valid(minutes);
        }
        internal static string Format(long ms)
        {
            long seconds=(Math.Max(0L,ms)+999)/1000;
            return (seconds/60).ToString("00",CultureInfo.InvariantCulture)+":"+
                   (seconds%60).ToString("00",CultureInfo.InvariantCulture);
        }
        internal static long Total(int rounds,long minutes)
        {
            if(rounds<=0)return 0;
            return minutes>=rounds && minutes<=rounds*(long)Maximum?minutes:rounds*(long)Legacy;
        }
        internal static void Normalize(SoulState s)
        {
            s.FocusMinutes=Preference(s.FocusMinutes);
            if(s.Deadline>0)
            {
                if(!Valid(s.ActiveFocusMinutes))s.ActiveFocusMinutes=Legacy;
                s.PausedFocusMs=0;
            }
            else if(!Valid(s.ActiveFocusMinutes) || s.PausedFocusMs<=0 ||
                    s.PausedFocusMs>s.ActiveFocusMinutes*60000L)
            {
                s.ActiveFocusMinutes=0;
                s.PausedFocusMs=0;
            }
        }
    }

    internal sealed partial class Companion
    {
        internal int CompletedFocusMinutes {get;private set;}
        internal FocusMode106 FocusMode
        {
            get {return FocusEnd!=0?FocusMode106.Running:
                Book.Seven.PausedFocusMs>0?FocusMode106.Paused:FocusMode106.Ready;}
        }
        internal int PreferredFocusMinutes {get{return FocusClock106.Preference(Book.Seven.FocusMinutes);}}
        internal int SessionFocusMinutes
        {
            get {return FocusClock106.Valid(Book.Seven.ActiveFocusMinutes)?
                Book.Seven.ActiveFocusMinutes:FocusClock106.Legacy;}
        }
        internal long FocusLeft(long t)
        {
            return FocusEnd!=0?Math.Max(0,FocusEnd-t):Book.Seven.PausedFocusMs;
        }
        internal string Remaining(long t){return FocusClock106.Format(FocusLeft(t));}
        internal bool ChooseFocusMinutes(int minutes)
        {
            if(!FocusClock106.Valid(minutes))return false;
            if(Book.Seven.FocusMinutes!=minutes){Book.Seven.FocusMinutes=minutes;Save();}
            return true;
        }
        // Explicit state checks prevent a stale "pause"/"end" click starting a new round.
        internal bool BeginFocus(long t,int minutes)
        {
            if(FocusMode!=FocusMode106.Ready || !FocusClock106.Valid(minutes))return false;
            Book.Seven.FocusMinutes=Book.Seven.ActiveFocusMinutes=minutes;
            RunFocus(t,minutes*60000L,"陪你专注 "+minutes+" 分钟");
            return true;
        }
        void RunFocus(long t,long remaining,string message)
        {
            FocusEnd=t+remaining;
            Book.Seven.PausedFocusMs=0;
            Book.Seven.Deadline=DateTime.UtcNow.AddMilliseconds(remaining).Ticks;
            Save();
            Play(Move.Think,t);
            Say(message,t,2400,true);
        }
        internal bool ChangeFocus(long t,FocusMode106 expected,int minutes)
        {
            if(FocusMode!=expected)return false;
            if(expected==FocusMode106.Ready)return BeginFocus(t,minutes);
            if(expected==FocusMode106.Paused)
            {
                RunFocus(t,Book.Seven.PausedFocusMs,"继续专注，我在这里陪你");
                return true;
            }
            PauseFocus(t,false);return true;
        }
        void PauseFocus(long t,bool quiet)
        {
            if(FocusEnd==0)return;
            if(t>=FocusEnd){CompleteFocus(t,quiet);return;}
            Book.Seven.PausedFocusMs=FocusEnd-t;
            Book.Seven.Deadline=0;
            FocusEnd=0;
            Save();
            if(!quiet){Contact(t);Say("专注已暂停，想继续就叫我",t,2600,true);}
        }
        void ResetFocus()
        {
            FocusEnd=Book.Seven.Deadline=Book.Seven.PausedFocusMs=0;
            Book.Seven.ActiveFocusMinutes=0;
        }
        internal void StopFocus(long t)
        {
            if(FocusMode==FocusMode106.Ready)return;
            if(FocusEnd>0 && t>=FocusEnd){CompleteFocus(t);return;}
            ResetFocus();Save();
            Play(Move.Wave,t);
            Say("本轮已结束，歇一会儿吧",t,2400,true);
        }
        internal void Focus(long t)
        {
            if(FocusMode==FocusMode106.Running) StopFocus(t);
            else ChangeFocus(t,FocusMode,PreferredFocusMinutes);
        }
        internal void RestoreClock(DateTime utc,long t)
        {
            if(FocusEnd!=0)return;
            var state=Book.Seven;
            state.Check();
            if(state.Deadline==0)return;
            // Crash recovery uses UTC only at startup. Once running, elapsed
            // time comes from the same monotonic clock as every desktop frame.
            long remain=(state.Deadline-utc.Ticks)/TimeSpan.TicksPerMillisecond;
            long total=SessionFocusMinutes*60000L;
            if(remain<=-86400000 || remain>total+30000){ResetFocus();Save();return;}
            FocusEnd=t+Math.Max(1,Math.Min(total,remain));
        }
        internal void CloseClock(long t){PauseFocus(t,true);}
        internal bool CompleteFocus(long t,bool quiet=false)
        {
            if(FocusEnd==0 || t<FocusEnd || !quiet && (Running || Stroking || OnTrip))return false;
            CompletedFocusMinutes=SessionFocusMinutes;
            ResetFocus();
            var page=Book.Page;
            page.FocusMinutes=page.FocusTotal+CompletedFocusMinutes;
            page.Focus++;
            D8.RecordFocus(Book.Through);
            if(!Book.Bond.Paused)Soul95.Count(S95.Traits,5);
            BondEvent("study"); Save();
            if(quiet){queuedAt=0;return true;}
            Play(Move.Jump,t);
            Say(CompletedFocusMinutes+" 分钟到啦，喝水歇一歇",t,10000,true); Next(Move.Water,t);
            return true;
        }
    }
}
