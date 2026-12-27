using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using Forms=System.Windows.Forms;

namespace Xiaobing
{
    // Observes only the existing foreground frame. No enumeration, captions,
    // client pixels, window hooks, focus changes or writes to foreign HWNDs.
    internal static class GlideLedge
    {
        [StructLayout(LayoutKind.Sequential)]
        struct Bounds {internal int Left,Top,Right,Bottom;}
        [DllImport("user32.dll")]static extern bool IsIconic(IntPtr hwnd);
        [DllImport("user32.dll")]static extern bool IsZoomed(IntPtr hwnd);
        [DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr hwnd,out Bounds bounds);
        [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int Style(IntPtr hwnd,int field);
        [DllImport("dwmapi.dll")]static extern int DwmGetWindowAttribute(IntPtr hwnd,int attr,out Bounds bounds,int size);
        internal static Rect Read(IntPtr hwnd,double dx,double dy)
        {
            if(hwnd==IntPtr.Zero || ScreenCover.OwnWindow(hwnd) || !ScreenCover.IsWindowVisible(hwnd) ||
                IsIconic(hwnd) || IsZoomed(hwnd) || (Style(hwnd,-16)&0x40C00000)!=0x00C00000 ||
                (Style(hwnd,-20)&0x08000080)!=0)return Rect.Empty;
            Bounds raw,visible;
            if(!GetWindowRect(hwnd,out raw))return Rect.Empty;
            // DWM omits invisible resize borders. Prefer the virtualized rect
            // on mixed-DPI displays if the coordinate spaces visibly disagree.
            if(DwmGetWindowAttribute(hwnd,9,out visible,16)==0 &&
                Math.Abs(visible.Top-raw.Top)<=24 && Math.Abs(visible.Left-raw.Left)<=24 &&
                Math.Abs(visible.Right-raw.Right)<=24 && Math.Abs(visible.Bottom-raw.Bottom)<=24)raw=visible;
            if(raw.Right<=raw.Left || raw.Bottom<=raw.Top)return Rect.Empty;
            return new Rect(raw.Left/dx,raw.Top/dy,(raw.Right-raw.Left)/dx,(raw.Bottom-raw.Top)/dy);
        }
    }

    internal sealed partial class PetView
    {
        TranslateTransform edgeOffset;
        internal void EdgeOffset(double amount)
        {
            if(edgeOffset==null)
            {
                if(Math.Abs(amount)<.001)return;
                var transforms=Fox.RenderTransform as TransformGroup;
                if(transforms==null || transforms.IsFrozen)return;
                edgeOffset=new TranslateTransform();transforms.Children.Add(edgeOffset);
            }
            if(edgeOffset.X!=amount)edgeOffset.X=amount;
        }
    }

    internal sealed partial class Desktop
    {
        GlideRoute glidePath;
        int glideNextKind,glideDemo=-1;
        bool glideManual,glideDrop;
        IntPtr glideWindow,perchWindow;
        Rect glideFrame;
        Point glidePointer;
        long glideStart,glideCheck,glideNext=47000,glidePendingUntil,perchTime;
        internal bool Gliding {get{return glidePath!=null;}}

        internal Rect GlideArea()
        {
            return buddy.Book.Glide.Limit(new Rect(Left,Top,Width,Height),NearPet());
        }
        internal void RememberPerch()
        {
            // The foreground changes to our own window while the picker is open.
            // Keep only the handle until the demo, then validate the frame again.
            IntPtr hwnd=ScreenCover.GetForegroundWindow();
            if(hwnd==IntPtr.Zero || ScreenCover.OwnWindow(hwnd))return;
            perchWindow=hwnd;perchTime=Now;
        }
        IntPtr PerchHandle(long t)
        {
            IntPtr hwnd=ScreenCover.GetForegroundWindow();
            if((hwnd==IntPtr.Zero || ScreenCover.OwnWindow(hwnd)) && t-perchTime<=120000)return perchWindow;
            return hwnd;
        }
        bool GlideBlocked()
        {
            return closing || retired || screenLocked || Away || !IsVisible || Locked || Passing || Playing ||
                trip.Active || visit.Active || bodyDown || dragging || LeadingPaw || buddy.Stroking ||
                view.Fox.IsMouseCaptured || buddy.Busy || menu!=null || Extra!=null || Journal!=null ||
                Settings!=null || Studio!=null || Court!=null || House!=null || buddy.FocusEnd!=0 || buddy.Asleep;
        }
        internal void DropGlide()
        {
            // LetGo can still be unwinding a mouse capture. Re-evaluate all
            // interaction and visibility gates on the next desktop tick.
            if(buddy.Book.Glide.Gravity && !dragging && !bodyDown && !LeadingPaw && !buddy.Swaying &&
                buddy.Action==Move.Land && !Passing && !Away && !Locked)glideDrop=true;
        }
        internal void StartGlide(int index)
        {
            if(index<0 || index>5 || Gliding || closing || retired || screenLocked || Away)return;
            if(Locked || Passing || buddy.FocusEnd!=0 || buddy.Asleep)
            {
                buddy.Say(Locked?"先解锁位置，再一起散步吧":Passing?"先关掉鼠标穿透吧":
                    buddy.Asleep?"先轻点一下叫醒我吧":"等专注结束，我们再散步",Now,3000,true);
                return;
            }
            if(GlideBlocked() || buddy.OnTrip)return;
            long t=Now;
            // Let a current action or important reminder finish gracefully.
            if(buddy.Action!=Move.Idle || buddy.Line(t).Length!=0)
            {
                glideDemo=index;glidePendingUntil=t+6500;
                return;
            }
            TryGlide((GlideKind)index,t,true);
        }
        bool TryGlide(GlideKind kind,long t,bool manual)
        {
            var current=Forms.Screen.FromPoint(CenterPixel);
            var b=current.Bounds;
            var screen=new GlideScreen(new Rect(b.X/dpiX,b.Y/dpiY,b.Width/dpiX,b.Height/dpiY),WorkArea(current));
            var window=new Rect(Left,Top,Width,Height);
            var opt=buddy.Book.Glide;
            var pointer=CursorLocation();
            bool avoid=opt.Avoid && !manual;
            IntPtr handle=kind==GlideKind.Perch?PerchHandle(t):ScreenCover.GetForegroundWindow();
            Rect front=avoid || kind==GlideKind.Perch?GlideLedge.Read(handle,dpiX,dpiY):Rect.Empty;
            double reach=manual?Double.PositiveInfinity:opt.Reach;
            GlideRoute path=null;
            if(kind==GlideKind.Travel)
            {
                double nearest=Double.PositiveInfinity;
                foreach(var neighbor in Forms.Screen.AllScreens)
                {
                    if(neighbor.DeviceName==current.DeviceName)continue;
                    Rect area=WorkArea(neighbor);
                    var option=GlideRoute.Plan(kind,window,screen,view.Scale,reach,front,area,false);
                    if(option==null || (option.Target-option.Home).Length>=nearest || (avoid && !option.Clear(front,pointer)))continue;
                    var center=new System.Drawing.Point(neighbor.Bounds.Left+neighbor.Bounds.Width/2,neighbor.Bounds.Top+neighbor.Bounds.Height/2);
                    if(Automatic && displays.Read(center)==Coverage.Full)continue;
                    path=option;nearest=(path.Target-path.Home).Length;
                }
            }
            else for(int attempt=0;attempt<2;attempt++)
            {
                var option=GlideRoute.Plan(kind,window,screen,view.Scale,reach,front,Rect.Empty,attempt>0);
                if(option==null || (avoid && !option.Clear(front,pointer)))continue;
                path=option;break;
            }
            if(path==null)
            {
                if(manual)buddy.Say(kind==GlideKind.Travel?"需要两块相接的空闲屏幕":
                    kind==GlideKind.Perch?"把普通窗口往下挪，给我留点空吧":"这里有点挤，换个地方试试",t,3600,true);
                return false;
            }
            glideFrame=front;glideWindow=handle;
            StartRoute(path,t,manual);return true;
        }

        void StartRoute(GlideRoute path,long t,bool manual)
        {
            glidePath=path;glideManual=manual;glideStart=t;glideCheck=t+180;
            glidePointer=CursorLocation();
            hoverSince=-1;cursorPass.Reset();social.Reset();view.SetGift(null);
            buddy.Trip(true,t);
            activeThrough=Math.Max(activeThrough,t+240);
        }
        internal void StopGlide()
        {
            glideDemo=-1;glideDrop=false;
            if(!Gliding)return;
            var path=glidePath;glidePath=null;
            view.EdgeOffset(0);
            if(Left!=path.Home.X)Left=path.Home.X;
            if(Top!=path.Home.Y)Top=path.Home.Y;
            EndRoute();
        }
        void EndRoute()
        {
            long t=Now;
            // Preserve messages raised mid-trip, including experiment alarms.
            buddy.OnTrip=false;buddy.Eyes.Reset();hoverSince=-1;visitAfter=t+2100;
            glideWindow=IntPtr.Zero;glideNext=t+155000;
        }
        bool StartAmbientRoute(long t)
        {
            if(t<glideNext || t<visitAfter || buddy.Book.MutedInvites || !buddy.WantsWalk(t) ||
                LowKey(t) || view.Fox.IsMouseOver || Forms.Control.MouseButtons!=Forms.MouseButtons.None)return false;
            glideNext=t+65000;
            var opt=buddy.Book.Glide;
            for(int n=0;n<5;n++)
            {
                int index=(glideNextKind+n)%5;
                if(!opt.Enabled(index) || !TryGlide((GlideKind)index,t,false))continue;
                glideNextKind=(index+1)%5;return true;
            }
            return false;
        }
        bool TurnBack(long t)
        {
            var path=glidePath;
            if(path.Returning || path.Settle)return false;
            if(!glideManual && (LowKey(t) || buddy.Working || buddy.Night || buddy.Book.MutedInvites ||
                !buddy.Book.Explore || !buddy.Book.Glide.Enabled((int)path.Kind)))return true;
            bool avoid=buddy.Book.Glide.Avoid;
            var ahead=path.Body(t-glideStart+190);
            if(avoid)
            {
                var mouse=CursorLocation();
                ahead.Inflate(21,14);
                if(ahead.Contains(mouse) && (!glideManual || (mouse-glidePointer).Length>12))return true;
            }
            if(t<glideCheck)return false;
            glideCheck=t+180;
            if(path.Kind==GlideKind.Perch)
            {
                IntPtr hwnd=PerchHandle(t);
                return hwnd!=glideWindow || GlideLedge.Read(hwnd,dpiX,dpiY)!=glideFrame;
            }
            if(avoid && !glideManual)
            {
                Rect front=GlideLedge.Read(ScreenCover.GetForegroundWindow(),dpiX,dpiY);
                if(!front.IsEmpty && front!=glideFrame && ahead.IntersectsWith(front))return true;
            }
            return false;
        }
        internal bool StepGlide(long t)
        {
            if(!Gliding && !glideDrop && glideDemo<0 && t<glideNext)return false;
            if(GlideBlocked() || (buddy.OnTrip && !Gliding))
            {
                StopGlide();return false;
            }
            if(glideDrop)
            {
                glideDrop=false;
                if(!Gliding && buddy.Book.Glide.Gravity && buddy.Action==Move.Land)
                {
                    var path=GlideRoute.Drop(new Rect(Left,Top,Width,Height),NearPet(),view.Scale,false);
                    if(path!=null)StartRoute(path,t,true);
                }
            }
            if(glideDemo>=0 && !Gliding)
            {
                if(t>glidePendingUntil){glideDemo=-1;return false;}
                if(buddy.Action!=Move.Idle || buddy.Line(t).Length!=0)return false;
                var kind=(GlideKind)glideDemo;glideDemo=-1;
                if(!TryGlide(kind,t,true))return false;
            }
            if(!Gliding && !StartAmbientRoute(t))return false;
            if(buddy.Action!=Move.Idle || buddy.Line(t).Length!=0)
            {
                StopGlide();return false;
            }
            if(TurnBack(t))
            {
                glidePath.Retreat(t-glideStart);glideStart=t;
            }
            long elapsed=t-glideStart;
            var sample=glidePath.Sample(elapsed);
            if(Left!=sample.Position.X)Left=sample.Position.X;
            if(Top!=sample.Position.Y)Top=sample.Position.Y;
            view.EdgeOffset(sample.Offset);
            if(elapsed>=glidePath.Duration)
            {
                bool settle=glidePath.Settle;
                glidePath=null;EndRoute();
                if(settle)SavePlace();
                return false;
            }
            RenderPose(sample.Pose,"",false);
            return true;
        }
    }
}
