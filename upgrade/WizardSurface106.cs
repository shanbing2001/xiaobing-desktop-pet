using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Even a software-composited WPF window can be blank to GDI clients asking
// for a WM_PRINTCLIENT preview. Paint the same measured surface into their
// device context. No screen capture, desktop coordinates or saved image.
internal sealed class WizardSurface106
{
    [StructLayout(LayoutKind.Sequential)]
    struct Box {public int left,top,right,bottom;}
    [StructLayout(LayoutKind.Sequential)]
    struct Dib {
        public int size,width,height;
        public short planes,depth;
        public int compression,bytes,xppm,yppm,colors,important;
    }
    [DllImport("user32")]static extern bool GetClientRect(IntPtr hwnd,out Box b);
    [DllImport("gdi32")]static extern int StretchDIBits(IntPtr dc,int dx,int dy,int dw,int dh,
        int sx,int sy,int sw,int sh,byte[] bits,ref Dib info,int mode,int operation);

    readonly FrameworkElement view;
    bool drawing;
    WizardSurface106(FrameworkElement surface){view=surface;}

    internal static void Install(Window host,FrameworkElement surface)
    {
        host.SourceInitialized+=delegate {
            HwndSource source=PresentationSource.FromVisual(host) as HwndSource;
            if(source==null)return;
            var target=source.CompositionTarget;
            if(target!=null)target.BackgroundColor=Colors.White;
            var handler=new WizardSurface106(surface);
            HwndSourceHook hook=handler.Print;
            source.AddHook(hook);
            host.Closed+=delegate{if(!source.IsDisposed)source.RemoveHook(hook);};
        };
    }

    IntPtr Print(IntPtr hwnd,int msg,IntPtr dc,IntPtr request,ref bool handled)
    {
        const int WM_PRINT=0x0317, WM_PRINTCLIENT=0x0318;
        const long PRF_NONCLIENT=2, PRF_CLIENT=4;
        long flags=request.ToInt64();
        // Delegate full non-client printing (frame, caption, system buttons)
        // to Windows. DefWindowProc requests the client separately.
        if(msg!=WM_PRINTCLIENT && !(msg==WM_PRINT && (flags&PRF_CLIENT)!=0 && (flags&PRF_NONCLIENT)==0))
            return IntPtr.Zero;
        if(drawing || dc==IntPtr.Zero || !view.IsLoaded || view.ActualWidth<1 || view.ActualHeight<1)
            return IntPtr.Zero;
        Box area;
        if(!GetClientRect(hwnd,out area))return IntPtr.Zero;
        int w=area.right,h=area.bottom;
        if(w<=0 || h<=0 || (long)w*h>16777216)return IntPtr.Zero;
        drawing=true;
        try{
            double dpiX=96.0*w/view.ActualWidth,dpiY=96.0*h/view.ActualHeight;
            var surface=new RenderTargetBitmap(w,h,dpiX,dpiY,PixelFormats.Pbgra32);
            surface.Render(view);
            var pixels=new byte[w*h*4];
            surface.CopyPixels(pixels,w*4,0);
            var header=new Dib{size=Marshal.SizeOf(typeof(Dib)),width=w,height=-h,planes=1,
                depth=32,bytes=pixels.Length};
            int rows=StretchDIBits(dc,0,0,w,h,0,0,w,h,pixels,ref header,0,0x00CC0020);
            if(rows>0)handled=true;
        }
        catch(InvalidOperationException){ /* Windows will supply the default preview. */ }
        catch(ArgumentException){ /* A resize may invalidate the old device context. */ }
        finally{drawing=false;}
        return IntPtr.Zero;
    }
}
