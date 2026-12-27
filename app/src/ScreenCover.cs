using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Diagnostics;
using Draw=System.Drawing;

namespace Xiaobing
{
    internal enum Coverage { Clear, Full, Transient }

    // The foreground window and the surface of the pet's monitor are
    // sampled. No titles, pixels, keyboard events or process lists.
    internal static class ScreenCover
    {
        [StructLayout(LayoutKind.Sequential)]
        struct NativeRect
        {
            internal int Left,Top,Right,Bottom;
            internal Draw.Rectangle Box {get{return Draw.Rectangle.FromLTRB(Left,Top,Right,Bottom);}}
        }
        [StructLayout(LayoutKind.Sequential)]
        struct MonitorInfo
        {
            internal int Size;
            internal NativeRect Bounds,Work;
            internal uint Flags;
        }
        [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern IntPtr GetDesktopWindow();
        [DllImport("user32.dll")] static extern IntPtr GetShellWindow();
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
        [DllImport("user32.dll")] internal static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out NativeRect r);
        [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h,ref Draw.Point p);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,StringBuilder name,int n);
        [DllImport("user32.dll")] internal static extern IntPtr MonitorFromPoint(Draw.Point pt,uint mode);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool GetMonitorInfo(IntPtr mon,ref MonitorInfo info);
        [DllImport("user32.dll",EntryPoint="GetWindowLongW")] static extern int GetStyle(IntPtr h,int field);
        [DllImport("user32.dll",EntryPoint="SetWindowLongW")] static extern int PutStyle(IntPtr h,int field,int value);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
        static readonly uint self=(uint)Process.GetCurrentProcess().Id;
        const int Style=-16,Extended=-20,Caption=0x00C00000,Pass=0x20;
        internal static bool PassesClicks(IntPtr h){return (GetStyle(h,Extended)&Pass)!=0;}
        internal static bool SetPassage(IntPtr h,bool pass)
        {
            if(h==IntPtr.Zero)return false;
            int old=GetStyle(h,Extended);
            int desired=pass?old|Pass:old&~Pass;
            if(old!=desired)
            {
                PutStyle(h,Extended,desired);
                // Re-evaluate only the frame, without activation or z-order changes.
                SetWindowPos(h,IntPtr.Zero,0,0,0,0,0x0037);
            }
            return PassesClicks(h)==pass;
        }
        internal static Coverage Classify(Draw.Rectangle display,Draw.Rectangle work,
            Draw.Rectangle client,bool framed,bool maximized)
        {
            if(client.Width<=0 || client.Height<=0 || display.Width<=0 || display.Height<=0)return Coverage.Clear;
            // Using both client corners excludes invisible resize margins, title
            // bars and almost-full windows that still leave a strip of taskbar.
            if(client.Left>display.Left+1 || client.Top>display.Top+1 ||
               client.Right<display.Right-1 || client.Bottom<display.Bottom-1)return Coverage.Clear;
            if(maximized && framed && (work.Contains(client) ||
               client.Top<display.Top-2 || client.Left<display.Left-2))return Coverage.Clear;
            if(work!=display && work.Contains(client))return Coverage.Clear;
            return Coverage.Full;
        }
        internal static Coverage Read(Draw.Point center)
        {
            return Examine(GetForegroundWindow(),center,self);
        }
        internal static Coverage Examine(IntPtr window,Draw.Point center)
        {
            return Examine(window,center,self);
        }
        internal static bool OwnWindow(IntPtr window)
        {
            uint pid;
            return window!=IntPtr.Zero && GetWindowThreadProcessId(window,out pid)!=0 && pid==self;
        }
        internal static Draw.Rectangle DisplayBounds(IntPtr monitor)
        {
            var info=new MonitorInfo{Size=Marshal.SizeOf(typeof(MonitorInfo))};
            return monitor!=IntPtr.Zero && GetMonitorInfo(monitor,ref info) ? info.Bounds.Box : Draw.Rectangle.Empty;
        }
        internal static Coverage Examine(IntPtr h,Draw.Point center,uint excludedProcess)
        {
            if(h==IntPtr.Zero)return Coverage.Transient;
            if(h==GetDesktopWindow() || h==GetShellWindow() || IsIconic(h) || !IsWindowVisible(h))return Coverage.Clear;
            uint pid;
            if(GetWindowThreadProcessId(h,out pid)==0)return Coverage.Transient;
            if(pid==excludedProcess)return Coverage.Clear;
            var name=new StringBuilder(128);
            if(GetClassName(h,name,name.Capacity)==0)return Coverage.Transient;
            switch(name.ToString())
            {
                case "Progman":case "WorkerW":return Coverage.Clear;
                case "Shell_TrayWnd":case "Shell_SecondaryTrayWnd":case "#32768":
                case "MultitaskingViewFrame":case "TaskListThumbnailWnd":return Coverage.Transient;
            }
            var info=new MonitorInfo{Size=Marshal.SizeOf(typeof(MonitorInfo))};
            var mon=MonitorFromPoint(center,2);
            NativeRect local;
            if(mon==IntPtr.Zero || !GetMonitorInfo(mon,ref info) || !GetClientRect(h,out local))return Coverage.Transient;
            var a=new Draw.Point(local.Left,local.Top);var b=new Draw.Point(local.Right,local.Bottom);
            if(!ClientToScreen(h,ref a) || !ClientToScreen(h,ref b))return Coverage.Transient;
            var area=Draw.Rectangle.FromLTRB(Math.Min(a.X,b.X),Math.Min(a.Y,b.Y),Math.Max(a.X,b.X),Math.Max(a.Y,b.Y));
            return Classify(info.Bounds.Box,info.Work.Box,area,(GetStyle(h,Style)&Caption)==Caption,IsZoomed(h));
        }
    }

    // A video can still occupy this monitor while another monitor has
    // focus. Test the current top-level surface instead of caching a stale
    // fullscreen HWND. WindowFromPoint automatically skips minimized,
    // hidden and covered windows, without enumerating anything off screen.
    internal sealed class DisplayWatcher
    {
        [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr window,uint mode);
        [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Draw.Point pt);
        [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr window,uint flags);
        static IntPtr Surface(Draw.Rectangle display,int third)
        {
            var pt=new Draw.Point(display.Left+display.Width*third/6,display.Top+display.Height/2);
            IntPtr window=WindowFromPoint(pt);
            return window==IntPtr.Zero ? IntPtr.Zero : GetAncestor(window,2); // GA_ROOT
        }
        internal static Coverage Resolve(Coverage front,bool elsewhere,Coverage top)
        {
            if(front==Coverage.Full || !elsewhere)return front;
            return top==Coverage.Full ? Coverage.Full : front;
        }
        internal Coverage Read(Draw.Point center)
        {
            var foreground=ScreenCover.GetForegroundWindow();
            var front=ScreenCover.Examine(foreground,center);
            if(front==Coverage.Full || foreground==IntPtr.Zero)return front;
            var target=ScreenCover.MonitorFromPoint(center,2);
            if(target==IntPtr.Zero || target==MonitorFromWindow(foreground,2))return front;
            var display=ScreenCover.DisplayBounds(target);
            if(display.IsEmpty)return front;
            var top=Surface(display,3);
            // If the fox happens to be at the monitor centre, look beside
            // it. Never use the fox or one of its own windows as a video.
            if(ScreenCover.OwnWindow(top))top=Surface(display,1);
            if(ScreenCover.OwnWindow(top))top=Surface(display,5);
            return Resolve(front,true,ScreenCover.Examine(top,center));
        }
    }

    // Snoozing is a session choice. A second source of hiding cannot be
    // cancelled by the first source expiring. Delay only the reveal, so
    // transient state changes during Alt+Tab do not flash the fox on screen.
    internal sealed class QuietTime
    {
        internal bool Full {get;private set;}
        internal bool Bypass {get;private set;}
        internal DateTime Until {get;private set;}
        internal bool Snoozing {get{return Until!=DateTime.MinValue;}}
        internal bool Hidden {get{return Snoozing || (Full && !Bypass);}}
        long clearSince=-1,missingSince=-1;
        internal void Snooze(int minutes,DateTime utc)
        {
            Until=minutes<=0 ? DateTime.MaxValue : utc.AddMinutes(minutes);
            Bypass=false;
        }
        internal void Reveal()
        {
            Until=DateTime.MinValue;
            Bypass=Full;
        }
        internal void Observe(Coverage sample,bool enabled,long ms,DateTime utc)
        {
            if(Snoozing && utc>=Until)Until=DateTime.MinValue;
            if(!enabled)
            {
                Full=Bypass=false;missingSince=clearSince=-1;return;
            }
            if(sample==Coverage.Transient)
            {
                if(missingSince<0)missingSince=ms;
                if(ms-missingSince<2400){clearSince=-1;return;}
                sample=Coverage.Clear;
            }
            else missingSince=-1;
            if(sample==Coverage.Full){Full=true;clearSince=-1;return;}
            if(!Full)return;
            if(clearSince<0)clearSince=ms;
            if(ms-clearSince>=600){Full=Bypass=false;clearSince=-1;}
        }
        internal string Status
        {
            get
            {
                if(Snoozing)return Until==DateTime.MaxValue?"已隐藏，单击唤回":"已隐藏至 "+Until.ToLocalTime().ToString("HH:mm");
                return Hidden?"全屏中，退出全屏后恢复":"";
            }
        }
    }
}
