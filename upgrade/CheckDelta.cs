using System;
using System.IO;
using System.Threading;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
class CheckDelta {
    static int n;
    static string previewBase;
    static readonly Type shipped=Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Upgrade.exe")).GetType("Upgrade",true);
    const BindingFlags Hidden=BindingFlags.NonPublic|BindingFlags.Static;
    static bool SameFile(string a,string b){
        using(var x=File.OpenRead(a))
        using(var y=File.OpenRead(b)){
            if(x.Length!=y.Length)return false;
            byte[] left=new byte[81920],right=new byte[81920];
            int size;
            while((size=x.Read(left,0,left.Length))>0){
                int done=0;
                while(done<size){
                    int read=y.Read(right,done,size-done);
                    if(read==0)return false;
                    done+=read;
                }
                for(int i=0;i<size;i++)if(left[i]!=right[i])return false;
            }
            return true;
        }
    }
    static bool SameFile(string a,byte[] y){
        using(var f=File.OpenRead(a))return SameFile(f,y);
    }
    static bool SameFile(FileStream f,byte[] expected){
        if(f.Length!=expected.Length)return false;
        byte[] bytes=new byte[81920];
        int offset=0,read;
        f.Position=0;
        while((read=f.Read(bytes,0,bytes.Length))>0){
            for(int i=0;i<read;i++)if(expected[offset+i]!=bytes[i])return false;
            offset+=read;
        }
        return offset==expected.Length;
    }
    static void Check(bool ok,string msg){if(!ok)throw new Exception(msg);n++;}
    static void Rejected(Action x){
        bool bad=false;try{x();}catch(InvalidOperationException){bad=true;}
        Check(bad,"failure expected");
    }
    static void Test(string dir,string name,string old,byte[] current,int expected){
        Directory.CreateDirectory(dir);
        string pet=Path.Combine(dir,name),book=Path.Combine(dir,"小冰的记忆"),cfg=Path.Combine(dir,"本机设置");
        Directory.CreateDirectory(book);Directory.CreateDirectory(cfg);
        book=Path.Combine(book,"陪伴.json");cfg=Path.Combine(cfg,"AI模型.dat");
        File.WriteAllText(book,"test-only");File.WriteAllText(cfg,"mock configuration");
        File.Copy(old,pet);
        Check(Upgrade.VersionOf(pet)==expected,"detect original "+expected);
        // Check the actual release resources without attempting to replace an
        // installed application. Exercise the mutation path only with DELTA_TEST.
        var identify=shipped.GetMethod("VersionOf",Hidden);
        Check((int)identify.Invoke(null,new object[]{pet})==expected,"release detects original");
        using(var source=File.OpenRead(pet))
        using(var decoded=new FileStream(Path.Combine(dir,"verified.bin"),FileMode.CreateNew,FileAccess.ReadWrite,
                                          FileShare.None,81920,FileOptions.DeleteOnClose)){
            shipped.GetMethod("Render",Hidden).Invoke(null,new object[]{expected,source,decoded});
            Check(SameFile(decoded,current),"release payload reconstructs the exact target");
        }
        Rejected(()=>Upgrade.Apply(pet,expected==10503?10502:10503));
        Upgrade.WrongSource=true;
        try { Rejected(()=>Upgrade.Apply(pet)); } finally { Upgrade.WrongSource=false; }
        Check(SameFile(pet,old) && Directory.GetFiles(dir,"*.tmp").Length==0,"reject stale consent / wrong embedded delta");
        using(var running=new Mutex(false,Upgrade.Guard))Rejected(()=>Upgrade.Apply(pet));
        File.SetAttributes(pet,FileAttributes.ReadOnly);
        try { Rejected(()=>Upgrade.Apply(pet)); } finally { File.SetAttributes(pet,FileAttributes.Normal); }
        using(var busy=File.Open(pet,FileMode.Open,FileAccess.Read,FileShare.None))Rejected(()=>Upgrade.Apply(pet));
        Upgrade.BadPayload=true;
        try { Rejected(()=>Upgrade.Apply(pet)); } finally { Upgrade.BadPayload=false; }
        Check(SameFile(pet,old)&&Directory.GetFiles(dir,"*.tmp").Length==0,"failed update preserves original");
        Check(Directory.GetDirectories(dir,"*升级前备份-*").Length==0,"no incomplete backup on rejected payload");
        Upgrade.Apply(pet,expected);
        Check(Upgrade.IsCurrent(pet) && (int)identify.Invoke(null,new object[]{pet})==10602,"new version");
        Check(SameFile(pet,current),"byte-exact reconstruction");
        Upgrade.Apply(pet);
        string backup=Directory.GetDirectories(dir,"10.6.2升级前备份-*").Single();
        Check(SameFile(Path.Combine(backup,name),old),"exact backup");
        Check(File.ReadAllText(book)=="test-only"&&File.ReadAllText(cfg)=="mock configuration","user files unchanged");
        Check(Directory.GetFiles(dir,"*.exe").Length==1&&Directory.GetFiles(dir,"*.tmp").Length==0,"single exe");
        Console.WriteLine("PASS "+Upgrade.Release(expected)+" -> 10.6.2 "+name+" retained name, shipped reconstruction, byte-for-byte match, backup, data, settings, locked, busy, read-only, corrupted and repeated patch");
    }
    static void Await(Func<bool> ready, Func<string> describe) {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(20) };
        var clock = System.Diagnostics.Stopwatch.StartNew();
        timer.Tick += delegate {
            if (ready() || clock.ElapsedMilliseconds >= 30000) frame.Continue = false;
        };
        timer.Start();
        try { Dispatcher.PushFrame(frame); }
        finally { timer.Stop(); }
        Check(ready(), "wizard timed out: " + describe());
    }
    static void NoWindow(UpdateUI.Wizard w) {
        Check(!w.IsVisible && new WindowInteropHelper(w).Handle==IntPtr.Zero &&
            PresentationSource.FromVisual(w.Surface)==null,"an off-screen preview acquired a native window");
    }
    static Point ButtonCentre(FrameworkElement surface, Button button, Size size, string label, bool enabled=true) {
        // A visual without a PresentationSource always reports IsVisible=false.
        Check(button.Visibility==Visibility.Visible && button.IsEnabled==enabled && button.IsHitTestVisible,
            label + " incorrect enabled/hidden state");
        var bounds = button.TransformToAncestor(surface).TransformBounds(new Rect(button.RenderSize));
        Check(bounds.Width > 0 && bounds.Height > 0 && bounds.Left >= -0.5 && bounds.Top >= -0.5 &&
            bounds.Right <= size.Width + 0.5 && bounds.Bottom <= size.Height + 0.5,
            label + " outside viewport: " + bounds + " / " + size);
        var centre = new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2);
        var result = VisualTreeHelper.HitTest(surface,centre);
        var hit = result==null ? null : result.VisualHit;
        Check(hit != null && (hit == button || button.IsAncestorOf(hit)), label + " obscured at " + centre);
        return centre;
    }
    static void Readable(RenderTargetBitmap image, UpdateUI.Wizard w, double scale, string name) {
        int width=image.PixelWidth,height=image.PixelHeight;
        byte[] pixels=new byte[width*height*4];
        image.CopyPixels(pixels,width*4,0);
        int light=0,dark=0,button=0,status=0;
        var region=w.status.TransformToAncestor(w.Surface).TransformBounds(new Rect(w.status.RenderSize));
        Check(!String.IsNullOrWhiteSpace(w.status.Text) && w.status.Visibility==Visibility.Visible &&
            region.Width>100 && region.Height>=15 && region.Top*scale+15*scale<height,name+" status not laid out");
        for(int y=0;y<height;y++)for(int x=0;x<width;x++){
            int i=4*(width*y+x);
            byte b=pixels[i],g=pixels[i+1],r=pixels[i+2],a=pixels[i+3];
            if(a<245)continue;
            if(r>220 && g>225 && b>230)light++;
            if(b>130 && b>r+50 && g>60)button++;
            if(r<130 && g<160 && b<190) {
                dark++;
                if(y>=region.Top*scale && y<region.Bottom*scale && x>=region.Left*scale && x<region.Right*scale)status++;
            }
        }
        Check(light>width*height/2 && dark>=200*scale && button>=500*scale && status>=50*scale,
            name+" blank or unreadable, light="+light+" ink="+dark+" blue="+button+" status ink="+status);
    }
    // Layout is in DIPs. Only the output bitmap is scaled, independent of the test machine's monitor.
    static void Capture(UpdateUI.Wizard w, int stage, int width, int height, int percent, string suffix) {
        var surface = w.Surface;
        var size = new Size(width, height);
        string name = previewBase + stage + suffix;
        NoWindow(w);
        surface.Width = width;
        surface.Height = height;
        surface.Measure(size);
        surface.Arrange(new Rect(size));
        // Let WPF deliver SizeChanged and apply compact layout before taking the screenshot.
        surface.UpdateLayout();
        Await(() => Math.Abs(surface.ActualWidth-width)<1 && Math.Abs(surface.ActualHeight-height)<1,
            () => name + " layout " + surface.RenderSize);
        surface.Measure(size);
        surface.Arrange(new Rect(size));
        surface.UpdateLayout();
        Check(w.file.ViewportWidth>0 && w.file.ExtentWidth-w.file.ViewportWidth-w.file.HorizontalOffset < 2,
            name + " filename clipped");
        var centre = ButtonCentre(surface, w.action, size, name + " action", stage>=0);
        if (stage <= 0) {
            ButtonCentre(surface, w.browse, size, name + " browse");
            ButtonCentre(surface, w.cancel, size, name + " cancel");
        }
        double scale = percent / 100.0;
        var image = new RenderTargetBitmap((int)Math.Round(width * scale), (int)Math.Round(height * scale),
            96 * scale, 96 * scale, PixelFormats.Pbgra32);
        image.Render(surface);
        NoWindow(w);
        Readable(image,w,scale,name);
        byte[] pixel = new byte[4];
        image.CopyPixels(new Int32Rect((int)(centre.X * scale), (int)(centre.Y * scale), 1, 1), pixel, 4, 0);
        Check(pixel[3] != 0, name + " action did not render");
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using (var file = File.Create(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name + ".png"))) encoder.Save(file);
        Console.WriteLine("PASS " + name + " " + image.PixelWidth + "x" + image.PixelHeight + " @ " + percent + "%");
    }
    static void Previews(UpdateUI.Wizard w, int stage) {
        w.Surface.UpdateLayout();
        double oldWidth = w.Surface.Width, oldHeight = w.Surface.Height;
        try {
            Capture(w, stage, 608, 394, 100, "");
            Capture(w, stage, 608, 394, 125, "-125");
            Capture(w, stage, 608, 394, 150, "-150");
            Capture(w, stage, 602, 392, 200, "-200");
            Capture(w, stage, 480, 300, 200, "-200-small");
        } finally {
            w.Surface.Width = oldWidth;
            w.Surface.Height = oldHeight;
            w.Surface.UpdateLayout();
        }
    }
    static void TestWizard(string root, string old, byte[] current, string name, string release) {
        previewBase = "Preview-" + release + "-";
        string dir = Path.Combine(root, "测试副本-" + release);
        string candidate = Path.Combine(dir, name);
        Directory.CreateDirectory(dir);
        File.Copy(old, candidate);
        Check(UpdateUI.Wizard.ExistingInstall("\""+candidate+"\"")==candidate,"exact path recognition");
        Check(UpdateUI.Wizard.ExistingInstall("\""+candidate+"\" --home")==null,"do not parse login commands with arguments");
        Check(UpdateUI.Wizard.ExistingInstall("\""+Path.Combine(root,"unrelated.exe")+"\"")==null,"ignore unrelated programs");
        var w=new UpdateUI.Wizard();
        w.SourceInitialized+=delegate{throw new Exception("tests must never create a Wizard HWND");};
        NoWindow(w);
        Check(w.Title.Contains("10.6.2"),"wizard release title");
        Check(!w.AllowsTransparency && w.Opacity==1 && w.Background==Brushes.White &&
            w.file.Text.Contains("正在查找") && w.status.Text.Contains("确认升级前") && !w.action.IsEnabled,
            "opaque, readable initial view before discovery");
        bool closed = false;
        w.Closed += delegate { closed = true; };
        try {
            Capture(w,-1,566,329,100,"-startup");
            w.FirstView(w,EventArgs.Empty);
            Await(()=>w.file.Text.Contains("尚未选择"),()=>w.file.Text);
            Check(w.status.Text.Contains(Upgrade.Supported) && !w.action.IsEnabled && w.browse.IsEnabled,
                "manual selection ready after asynchronous search");
            NoWindow(w);
            w.SelectFile(Path.Combine(root, "unrelated.exe"));
            Await(() => w.browse.IsEnabled && !w.action.IsEnabled, () => "unrelated EXE refused");
            Check(w.status.Text.Contains("只支持") && w.status.Text.Contains("10.5.0") && w.status.Text.Contains("10.6.1"), "invalid EXE hint");
            w.SelectFile(Path.Combine(root, "standard", "小冰桌宠.exe"));
            Await(() => w.browse.IsEnabled && !w.action.IsEnabled, () => "already joined");
            Check(w.status.Text.Contains("本次没有修改"), "current app not patched again");
            w.SelectFile(candidate);
            for (int step = 0; step < 2; step++) {
                string expected = step == 0 ? "确认升级" : "完成";
                Await(() => w.action.IsEnabled && Object.Equals(w.action.Content, expected),
                    () => expected + " / " + w.status.Text);
                Check(w.file.Text == candidate && !String.IsNullOrWhiteSpace(w.status.Text), "wizard path and status");
                if (step == 0) {
                    Check(SameFile(candidate, old), "no update before consent");
                    Check(w.status.Text.Contains(release) && w.status.Text.Contains("10.6.2") &&
                        w.status.Text.Contains("检查更新"), "correct baseline and update instructions");
                } else {
                    Check(w.status.Text.Contains("GitHub") && w.status.Text.Contains("确认后才安装") &&
                          w.status.Text.Contains("10.6.2升级前备份"), "approval and backup notice");
                }
                Previews(w, step);
                NoWindow(w);
                Check(w.action.IsEnabled && w.action.Visibility==Visibility.Visible,"wizard invoke " + expected);
                w.action.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,w.action));
            }
            Await(() => closed, () => "finish did not close the wizard");
            NoWindow(w);
            Check(SameFile(candidate, current), "wizard produced full release");
            string backup = Directory.GetDirectories(dir, "10.6.2升级前备份-*").Single();
            Check(SameFile(Path.Combine(backup, Path.GetFileName(candidate)), old), "wizard retained exact original");
        } finally {
            if (!closed) w.Close();
        }
    }
    static void CheckFixture(string dir,string root){
        string full=Path.GetFullPath(dir);
        if((full!=root && !full.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)) ||
           (File.GetAttributes(full)&FileAttributes.ReparsePoint)!=0)
            throw new IOException("Unexpected path in temporary test directory");
        foreach(string child in Directory.GetFileSystemEntries(full)){
            var flags=File.GetAttributes(child);
            if((flags&FileAttributes.ReparsePoint)!=0)throw new IOException("Linked file in temporary test directory");
            if((flags&FileAttributes.Directory)!=0)CheckFixture(child,root);
        }
    }
    [STAThread] static int Main(string[] a){
        string parent=Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory).TrimEnd(Path.DirectorySeparatorChar);
        string name="case-"+Guid.NewGuid().ToString("N");
        string root=Path.GetFullPath(Path.Combine(parent,name));
        bool created=false;
        try{
            Check(a.Length==7,"six baselines and a target required");
            Check(Path.GetDirectoryName(root)==parent && Path.GetFileName(root)==name && !Directory.Exists(root),"new isolated fixture");
            Check(shipped.Assembly.GetName().Version.ToString()=="10.6.2.0","shipped wizard version");
            Check(Upgrade.NewLabel=="10.6.2" && Upgrade.NewVersion==10602,"embedded target version");
            Directory.CreateDirectory(root);
            created=true;
            // Keep one independent reference for both paths, even during a concurrent application build.
            byte[] target=File.ReadAllBytes(a[6]);
            using (var hash=new System.Security.Cryptography.SHA256Cng()) {
                Check(BitConverter.ToString(hash.ComputeHash(target)).Replace("-","")==Upgrade.NewHash,
                    "target changed before checks began: regenerate the patches");
            }
            Test(Path.Combine(root,"standard"),"小冰桌宠.exe",a[0],target,10500);
            Test(Path.Combine(root,"旧路径"),"小冰桌宠10.2.3.exe",a[1],target,10501);
            Test(Path.Combine(root,"online"),"Xiaobing.exe",a[2],target,10502);
            Test(Path.Combine(root,"current"),"小冰桌宠.exe",a[3],target,10503);
            Test(Path.Combine(root,"focus"),"小冰桌宠.exe",a[4],target,10600);
            Test(Path.Combine(root,"public"),"小冰桌宠.exe",a[5],target,10601);
            var bogus=Path.Combine(root,"unrelated.exe");File.WriteAllText(bogus,"wrong file");
            Rejected(()=>Upgrade.Apply(bogus));Check(File.ReadAllText(bogus)=="wrong file","other app");
            var altered=Path.Combine(root,"altered.exe"); File.Copy(a[0],altered);
            using(var bad=File.OpenWrite(altered)){bad.WriteByte(0);}
            Rejected(()=>Upgrade.Apply(altered));
            Rejected(()=>Upgrade.Apply(Path.Combine(root,"none.exe")));
            UpdateUI.ConfigureRendering();
            Check(RenderOptions.ProcessRenderMode==RenderMode.SoftwareOnly,"wizard software rendering");
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(app.Dispatcher));
            try {
                TestWizard(root,a[0],target,"小冰桌宠10.2.3.exe","10.5.0");
                TestWizard(root,a[1],target,"小冰桌宠.exe","10.5.1");
                TestWizard(root,a[2],target,"小冰桌宠.exe","10.5.2");
                TestWizard(root,a[3],target,"小冰桌宠.exe","10.5.3");
                TestWizard(root,a[4],target,"小冰桌宠.exe","10.6.0");
                TestWizard(root,a[5],target,"小冰桌宠.exe","10.6.1");
            } finally { app.Shutdown(); }
            Console.WriteLine("PASS all wizard views rendered off-screen, no wizard HWND, software rendering, readable text and non-black pixels");
            Console.WriteLine("PASS "+n+" isolated six-baseline upgrade checks");return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally{
            // Nothing outside the new test folder is eligible for cleanup.
            // Keep the PNG evidence alongside the program for inspection.
            if(created && Directory.Exists(root) && Path.GetDirectoryName(root)==parent && Path.GetFileName(root)==name){
                CheckFixture(root,root);
                Directory.Delete(root,true);
            }
        }
    }
}
