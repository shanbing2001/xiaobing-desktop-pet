using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Xiaobing
{
    // A private USER station has no display device. Its windows retain
    // WS_VISIBLE, but GetWindow... visibility queries correctly see no screen.
    internal static class StationChecks106 {
        [StructLayout(LayoutKind.Sequential)] struct State {public int inherit,reserved;public uint flags;}
        [DllImport("user32")]static extern IntPtr GetProcessWindowStation();
        [DllImport("user32",EntryPoint="GetUserObjectInformationW")]
        static extern bool GetFlags(IntPtr s,int index,out State state,int size,out int needed);
        [DllImport("user32",EntryPoint="GetWindowLongW")]static extern int Style(IntPtr hwnd,int index);
        internal static bool Private {
            get{
                State state;int needed;
                if(!GetFlags(GetProcessWindowStation(),1,out state,Marshal.SizeOf(typeof(State)),out needed))
                    throw new InvalidOperationException("Cannot determine the window station");
                return (state.flags&1)==0;
            }
        }
        internal static bool Visible(IntPtr hwnd){
            return hwnd!=IntPtr.Zero && (Style(hwnd,-16)&0x10000000)!=0 &&
                (Private || ScreenCover.IsWindowVisible(hwnd));
        }
        internal static void Fullscreen(Form w,Screen screen,Action<bool,string> test){
            var r=screen.Bounds;
            var centre=new System.Drawing.Point(r.Left+r.Width/2,r.Top+r.Height/2);
            var observed=ScreenCover.Examine(w.Handle,centre,0);
            if(!Private){
                test(observed==Coverage.Full,"native fullscreen HWND");
                return;
            }
            test(Visible(w.Handle) && w.Visible,"isolated HWND carries WS_VISIBLE");
            test(!ScreenCover.IsWindowVisible(w.Handle) && observed==Coverage.Clear,"non-interactive HWND ignored on input desktop");
            var client=w.RectangleToScreen(w.ClientRectangle);
            test(ScreenCover.Classify(r,screen.WorkingArea,client,false,false)==Coverage.Full,"fullscreen native client rectangle");
            Console.WriteLine("Isolated desktop: WS_VISIBLE, native fullscreen bounds and invisible station exclusion verified.");
        }
    }
}
