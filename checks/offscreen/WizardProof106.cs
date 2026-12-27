using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using GDI=System.Drawing;
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

internal static class WizardProof106 {
    [StructLayout(LayoutKind.Sequential)]struct Flags {public int inherit,reserved;public uint bits;}
    [DllImport("user32")]static extern IntPtr GetProcessWindowStation();
    [DllImport("user32",EntryPoint="GetUserObjectInformationW")]
    static extern bool StationFlags(IntPtr station,int id,out Flags flags,int size,out int needed);
    [DllImport("user32")]static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32",EntryPoint="GetWindowLongW")]static extern int Style(IntPtr hwnd,int index);
    [DllImport("user32")]static extern bool PrintWindow(IntPtr h,IntPtr dc,uint flags);
    [DllImport("user32",EntryPoint="SendMessageW")]static extern IntPtr RequestClient(IntPtr h,int what,IntPtr dc,IntPtr flags);
    [DllImport("user32")]static extern bool GetClientRect(IntPtr h,out GdiRect rect);
    [StructLayout(LayoutKind.Sequential)]struct GdiRect{public int left,top,right,bottom;}
    const string Expected="807D6085EC04A24734D819402181F642B41D716E0A6B33CD26320B898ECA70D2";
    static string Folder=Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
    static string Digest(string path){
        using(var sha=SHA256.Create())using(var fs=File.OpenRead(path))
            return BitConverter.ToString(sha.ComputeHash(fs)).Replace("-","");
    }
    static void Require(bool ok,string name){
        if(!ok)throw new InvalidOperationException(name);
        Console.WriteLine("PASS "+name);
    }
    static void Isolated(){
        Flags flags;int needed;
        Require(StationFlags(GetProcessWindowStation(),1,out flags,Marshal.SizeOf(typeof(Flags)),out needed) &&
            (flags.bits&1)==0,"non-interactive station, no input desktop access");
    }
    static T Read<T>(Window w,string name){
        return (T)w.GetType().GetField(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).GetValue(w);
    }
    static bool CaptureClient(IntPtr h,int mode,bool reference=false){
        GdiRect box;
        if(!GetClientRect(h,out box) || box.right<200 || box.bottom<110)return false;
        using(var image=new GDI.Bitmap(box.right,box.bottom)){
            using(var g=GDI.Graphics.FromImage(image)){
                var dc=g.GetHdc();
                try{
                    if(mode==0)RequestClient(h,0x318,dc,new IntPtr(4));
                    else if(!PrintWindow(h,dc,(uint)mode))return false;
                }finally{g.ReleaseHdc(dc);}
            }
            int light=0,ink=0,button=0;
            for(int y=0;y<image.Height;y+=2)for(int x=0;x<image.Width;x+=2){
                var c=image.GetPixel(x,y);if(c.R>219 && c.G>229 && c.B>235)light++;
                if(c.R<115 && c.G<138 && c.B>c.R+12)ink++;
                if(c.B>120 && c.B>c.R+65 && c.G>50)button++;
            }
            int q=image.Width*image.Height/4;
            Console.WriteLine("Native client route "+mode+", "+image.Width+" x "+image.Height+" bright="+light+", ink="+ink+", blues="+button);
            if(reference)return light>q*.58;
            if(light<q*.58 || ink<110 || button<125)return false;
            image.Save(Path.Combine(Folder,"WizardClient106-"+mode+".png"),System.Drawing.Imaging.ImageFormat.Png);
            return true;
        }
    }
    static void CaptureWpf(FrameworkElement root){
        int width=(int)Math.Ceiling(root.ActualWidth),height=(int)Math.Ceiling(root.ActualHeight);
        var snap=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
        snap.Render(root);
        int[] pixels=new int[width*height];snap.CopyPixels(pixels,width*4,0);
        int light=0,ink=0,blue=0,opaque=0;
        foreach(int c in pixels){
            int r=c>>16&255,g=c>>8&255,b=c&255;
            if(r>219 && g>229 && b>235)light++;
            if(r<115 && g<138 && b>r+12)ink++;
            if(b>120 && b>r+65 && g>50)blue++;
            if((c>>24&255)>250)opaque++;
        }
        Require(opaque>pixels.Length*.99 && light>pixels.Length*.58 && ink>240 && blue>250,
            "attached WPF surface is opaque with text, labels and a blue primary button");
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(snap));
        using(var file=File.Create(Path.Combine(Folder,"WizardWpf106.png")))enc.Save(file);
    }
    [STAThread] static int Main(){
        string candidate=Path.Combine(Folder,"小冰桌宠.exe");
        bool staged=false;
        try{
            Isolated();
            string work=Path.GetFullPath(Path.Combine(Folder,@"..\.."));
            string upgrade=Path.Combine(work,@"upgrade\Upgrade.exe");
            string original=Path.GetFullPath(Path.Combine(work,@"baselines\10.6.1.exe"));
            Require(Directory.GetCurrentDirectory()==work && !File.Exists(candidate) &&
                (File.GetAttributes(Folder)&FileAttributes.ReparsePoint)==0,"unique staging folder");
            Require(Digest(original)==Expected,"only the previous application build is used");
            File.Copy(original,candidate,false);staged=true;
            var app=Assembly.LoadFrom(upgrade);
            Require(app.GetName().Version.ToString()=="10.6.2.0" && app.EntryPoint.DeclaringType.Name=="UpdateUI",
                "production upgrade assistant entry point");
            Console.WriteLine("Production upgrade SHA256 "+Digest(upgrade));
            var clock=Stopwatch.StartNew();
            bool taking=false,verified=false;
            Exception failure=null;
            var tick=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromMilliseconds(100)};
            tick.Tick+=async delegate{
                if(taking)return;
                var current=Application.Current;
                var w=current==null?null:current.MainWindow;
                try{
                    if(clock.ElapsedMilliseconds>20000)throw new TimeoutException("Assistant failed to finish checking the fixture");
                    if(w==null || !w.IsLoaded || !w.IsVisible || clock.ElapsedMilliseconds<850)return;
                    var action=Read<Button>(w,"action");
                    if(!action.IsEnabled)return;
                    taking=true;
                    IntPtr handle=new WindowInteropHelper(w).Handle;
                    var source=HwndSource.FromHwnd(handle);
                    Console.WriteLine("Window visibility reported by isolated station = "+IsWindowVisible(handle));
                    Require(handle!=IntPtr.Zero && (Style(handle,-16)&0x10000000)!=0 && source!=null &&
                        source.CompositionTarget!=null && w.Opacity==1 && !w.AllowsTransparency,"non-transparent native window with WS_VISIBLE on isolated desktop");
                    Require(RenderOptions.ProcessRenderMode==RenderMode.SoftwareOnly && w.Title.Contains("离线升级助手"),
                        "software rendering active in production");
                    Require(Read<TextBox>(w,"file").Text==candidate && Read<TextBlock>(w,"status").Text.Contains("10.6.1") &&
                        action.IsVisible && action.Content.ToString()=="确认升级" &&
                        Read<Button>(w,"cancel").IsVisible && Read<Button>(w,"browse").IsEnabled,"ready with correct path and all three commands");
                    CaptureWpf(Read<FrameworkElement>(w,"Surface"));
                    HwndSourceHook hook=delegate(IntPtr hwnd,int msg,IntPtr dc,IntPtr flags,ref bool handled){
                        if(msg==0x317 || msg==0x318)Console.WriteLine("unhandled paint request "+msg.ToString("X")+" flags="+flags.ToInt64());
                        return IntPtr.Zero;
                    };
                    source.AddHook(hook);
                    bool native=await Task.Run(()=>CaptureClient(handle,0));
                    bool standard=await Task.Run(()=>CaptureClient(handle,1));
                    bool all=await Task.Run(()=>CaptureClient(handle,3));
                    Require(native,"WM_PRINTCLIENT produces a readable window");
                    Console.WriteLine(standard||all?"PASS native window client pixels (PrintWindow)":"Native PrintWindow capture unavailable on this station");
                    source.RemoveHook(hook);
                    if(!standard || !all)using(var control=new System.Windows.Forms.Form()){
                        control.Text="Isolated GDI reference";
                        control.ShowInTaskbar=false;
                        control.Width=360;control.Height=210;
                        control.BackColor=GDI.Color.White;
                        control.Show();control.Update();
                        var h=control.Handle;
                        bool normal=await Task.Run(()=>CaptureClient(h,1,true));
                        bool extended=await Task.Run(()=>CaptureClient(h,3,true));
                        Console.WriteLine("Reference solid white GDI window, PrintWindow normal="+normal+" full="+extended);
                        control.Close();
                    }
                    verified=true;
                }catch(Exception e){failure=e;}
                tick.Stop();
                if(w!=null)w.Close();else if(current!=null)current.Shutdown();
            };
            tick.Start();
            app.EntryPoint.Invoke(null,null);
            if(failure!=null)throw failure;
            Require(verified && Digest(candidate)==Expected,"closed without applying any change");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}
        finally{
            if(staged && File.Exists(candidate) && Digest(candidate)==Expected &&
               (File.GetAttributes(candidate)&FileAttributes.ReparsePoint)==0)File.Delete(candidate);
        }
    }
}
