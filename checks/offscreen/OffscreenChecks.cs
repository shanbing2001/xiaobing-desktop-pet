using System;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using Microsoft.Win32.SafeHandles;
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

// Dedicated regression harness. No arbitrary executable path, process arguments,
// desktop name or environment are accepted. A noninteractive station is mandatory.
internal static class OffscreenChecks
{
    static readonly string Here=Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
    static readonly string Work=Path.GetFullPath(Path.Combine(Here,@"..\.."));
    static readonly string Host=Path.Combine(Here,"OffscreenChecks.exe");
    static readonly string Core=Path.Combine(Work,@"app\bin\Check.exe");
    static readonly string Wizard=Path.Combine(Here,"WizardProof106.exe");
    const string DesktopPrefix="XB_Checks_";
    const int ProbeExit=73;
    const uint WSF_VISIBLE=1, UOI_FLAGS=1, UOI_NAME=2;
    // The private station is not WinSta0. Neither the desktop rights nor this
    // program include permission or a function for switching the input desktop.
    const uint StationRights=0x0002|0x0008;
    const uint DesktopRights=0x0001|0x0002|0x0004|0x0040|0x0080;
    const uint Suspended=4, NoConsole=0x08000000, ExtendedStartup=0x00080000;
    const int HandleList=0x20002;
    const uint StdHandles=0x00000100, KillOnClose=0x2000;
    const uint WaitForever=0xffffffff, DuplicateSameAccess=2;

    [StructLayout(LayoutKind.Sequential)]
    struct UserFlags {public int Inherit,Reserved;public uint Flags;}
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    struct StartupInfoEx
    {
        public int size;
        public string reserved,desktop,title;
        public uint x,y,width,height,columns,rows,attributes,flags;
        public short showWindow,reserved2Size;
        public IntPtr reserved2,input,output,error,attributeList;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct ChildInfo {public IntPtr process,thread;public uint pid,tid;}
    [StructLayout(LayoutKind.Sequential)]
    struct BasicLimits
    {
        public long perProcess,perJob;
        public uint limitFlags;
        public UIntPtr minWorkingSet,maxWorkingSet;
        public uint activeProcesses;
        public UIntPtr affinity;
        public uint priority,scheduling;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct JobLimits
    {
        public BasicLimits basic;
        public ulong readOps,writeOps,otherOps,readBytes,writeBytes,otherBytes;
        public UIntPtr processMemory,jobMemory,peakProcessMemory,peakJobMemory;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct FileInfoWin
    {
        public uint attributes,createdLow,createdHigh,accessLow,accessHigh,modifiedLow,modifiedHigh;
        public uint volume,sizeHigh,sizeLow,links,indexHigh,indexLow;
    }
    [DllImport("user32",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern IntPtr CreateWindowStation(string name,uint flags,uint desiredAccess,IntPtr security);
    [DllImport("user32",SetLastError=true)]static extern bool SetProcessWindowStation(IntPtr station);
    [DllImport("user32",SetLastError=true)]static extern IntPtr GetProcessWindowStation();
    [DllImport("user32",SetLastError=true)]static extern bool CloseWindowStation(IntPtr station);
    [DllImport("user32",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern IntPtr CreateDesktop(string name,IntPtr device,IntPtr devmode,uint flags,uint desiredAccess,IntPtr security);
    [DllImport("user32",SetLastError=true)]static extern bool CloseDesktop(IntPtr desktop);
    [DllImport("user32",SetLastError=true)]static extern IntPtr GetThreadDesktop(uint tid);
    [DllImport("user32",SetLastError=true)]static extern bool IsWindowVisible(IntPtr window);
    [DllImport("user32",SetLastError=true)]static extern int GetWindowLongW(IntPtr window,int index);
    [DllImport("user32",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern bool GetUserObjectInformation(IntPtr obj,uint index,StringBuilder text,uint size,out uint written);
    [DllImport("user32",EntryPoint="GetUserObjectInformationW",SetLastError=true)]
    static extern bool GetFlags(IntPtr obj,uint index,out UserFlags flags,uint size,out uint written);
    [DllImport("kernel32")]static extern uint GetCurrentThreadId();
    [DllImport("kernel32")]static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32",SetLastError=true)]static extern IntPtr GetStdHandle(int which);
    [DllImport("kernel32",SetLastError=true)]static extern uint GetFileType(IntPtr handle);
    [DllImport("kernel32",SetLastError=true)]static extern bool GetFileInformationByHandle(SafeFileHandle file,out FileInfoWin info);
    [DllImport("kernel32",SetLastError=true)]static extern bool CloseHandle(IntPtr value);
    [DllImport("kernel32",SetLastError=true)]
    static extern bool DuplicateHandle(IntPtr process,IntPtr handle,IntPtr target,out IntPtr copy,uint rights,bool inherit,uint options);
    [DllImport("kernel32",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern bool CreateProcess(string app,StringBuilder command,IntPtr psa,IntPtr tsa,bool inherit,uint flags,
        IntPtr environment,string directory,ref StartupInfoEx startup,out ChildInfo process);
    [DllImport("kernel32",SetLastError=true)]
    static extern bool InitializeProcThreadAttributeList(IntPtr list,int count,int flags,ref IntPtr size);
    [DllImport("kernel32",SetLastError=true)]
    static extern bool UpdateProcThreadAttribute(IntPtr list,uint flags,IntPtr attr,IntPtr value,IntPtr size,IntPtr previous,IntPtr returned);
    [DllImport("kernel32")]static extern void DeleteProcThreadAttributeList(IntPtr list);
    [DllImport("kernel32",SetLastError=true,CharSet=CharSet.Unicode)]static extern IntPtr CreateJobObject(IntPtr sa,string name);
    [DllImport("kernel32",SetLastError=true)]static extern bool SetInformationJobObject(IntPtr job,int type,ref JobLimits limits,uint size);
    [DllImport("kernel32",SetLastError=true)]static extern bool AssignProcessToJobObject(IntPtr job,IntPtr process);
    [DllImport("kernel32",SetLastError=true)]static extern uint ResumeThread(IntPtr thread);
    [DllImport("kernel32",SetLastError=true)]static extern bool TerminateProcess(IntPtr process,uint code);
    [DllImport("kernel32",SetLastError=true)]static extern uint WaitForSingleObject(IntPtr handle,uint time);
    [DllImport("kernel32",SetLastError=true)]static extern bool GetExitCodeProcess(IntPtr process,out uint code);

    static void Check(bool ok,string operation)
    {
        if(!ok)throw new Win32Exception(Marshal.GetLastWin32Error(),operation);
    }
    static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
    static string ObjectName(IntPtr obj)
    {
        uint length;
        var name=new StringBuilder(180);
        Check(GetUserObjectInformation(obj,UOI_NAME,name,(uint)(name.Capacity*2),out length),"GetUserObjectInformation(name)");
        return name.ToString();
    }
    static void CheckStation(IntPtr station,string name)
    {
        Check(station!=IntPtr.Zero,"GetProcessWindowStation");
        Require(!String.IsNullOrEmpty(name) && !name.Contains("\\") &&
            !String.Equals(name,"WinSta0",StringComparison.OrdinalIgnoreCase) &&
            String.Equals(ObjectName(station),name,StringComparison.OrdinalIgnoreCase),"Private station mismatch");
        uint length;UserFlags flags;
        Check(GetFlags(station,UOI_FLAGS,out flags,(uint)Marshal.SizeOf(typeof(UserFlags)),out length),"GetUserObjectInformation(flags)");
        Require((flags.Flags&WSF_VISIBLE)==0,"Interactive window station rejected");
    }
    static FileStream Pin(string path)
    {
        Require(path==Host||path==Core||path==Wizard,"Unapproved path");
        for(var d=new FileInfo(path).Directory;d!=null;d=d.Parent)
            Require(d.Exists && (d.Attributes&FileAttributes.ReparsePoint)==0,"Linked folder rejected");
        Require((File.GetAttributes(path)&FileAttributes.ReparsePoint)==0,"Linked program rejected");
        var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        try {
            FileInfoWin info;
            Check(GetFileInformationByHandle(file.SafeFileHandle,out info),"GetFileInformationByHandle");
            Require(info.links==1,"Hard-linked program rejected");
            if(path==Core||path==Wizard){
                var asm=Assembly.ReflectionOnlyLoadFrom(path);
                Require(asm.GetName().Name==Path.GetFileNameWithoutExtension(path) && asm.EntryPoint!=null &&
                    (path==Wizard||asm.EntryPoint.DeclaringType.FullName=="Xiaobing.Checks") &&
                    asm.EntryPoint.Name=="Main","Requires the project verification build");
            }
        } catch {file.Dispose();throw;}
        return file;
    }
    static IntPtr CopyPipe(int number)
    {
        var h=GetStdHandle(number);
        Require(h!=IntPtr.Zero && h!=new IntPtr(-1) && GetFileType(h)==3,"Only redirected pipe handles are accepted");
        return CopyHandle(h);
    }
    static IntPtr CopyHandle(IntPtr h)
    {
        IntPtr copy;
        Check(DuplicateHandle(GetCurrentProcess(),h,GetCurrentProcess(),out copy,0,true,DuplicateSameAccess),"DuplicateHandle");
        return copy;
    }
    static int RunChild(string key,string app,bool logProbe)
    {
        bool probe=app==Host;
        Require(probe||app==Core||app==Wizard,"Target is not approved");
        var command=new StringBuilder("\""+app+"\""+(probe?" --fixture "+key:""));
        string name=ObjectName(GetProcessWindowStation());
        CheckStation(GetProcessWindowStation(),name);
        var startup=new StartupInfoEx{size=Marshal.SizeOf(typeof(StartupInfoEx)),flags=StdHandles,desktop=name+"\\"+DesktopPrefix+key};
        var pi=new ChildInfo();
        IntPtr size=IntPtr.Zero,handles=IntPtr.Zero,job=IntPtr.Zero;
        bool initialized=false,resumed=false;
        try {
            startup.input=CopyPipe(-10);
            if(probe && !logProbe) {
                // The automatic probe is silent. Its fixed exit code attests the checks.
                startup.output=CopyPipe(-12);
                startup.error=CopyPipe(-12);
            }else{
                startup.output=CopyPipe(-11);
                startup.error=CopyPipe(-12);
            }
            InitializeProcThreadAttributeList(IntPtr.Zero,1,0,ref size);
            Require(size.ToInt64()>0,"Handle filtering unavailable");
            startup.attributeList=Marshal.AllocHGlobal(size);
            Check(InitializeProcThreadAttributeList(startup.attributeList,1,0,ref size),"InitializeProcThreadAttributeList");
            initialized=true;
            handles=Marshal.AllocHGlobal(IntPtr.Size*3);
            Marshal.Copy(new[]{startup.input,startup.output,startup.error},0,handles,3);
            Check(UpdateProcThreadAttribute(startup.attributeList,0,new IntPtr(HandleList),handles,
                new IntPtr(IntPtr.Size*3),IntPtr.Zero,IntPtr.Zero),"UpdateProcThreadAttribute(handle list)");
            job=CreateJobObject(IntPtr.Zero,null);
            Check(job!=IntPtr.Zero,"CreateJobObject");
            var limits=new JobLimits();limits.basic.limitFlags=KillOnClose;
            Check(SetInformationJobObject(job,9,ref limits,(uint)Marshal.SizeOf(typeof(JobLimits))),"SetInformationJobObject");
            Check(CreateProcess(app,command,IntPtr.Zero,IntPtr.Zero,true,NoConsole|Suspended|ExtendedStartup,
                IntPtr.Zero,probe?Here:Work,ref startup,out pi),"CreateProcess(private test desktop)");
            Check(AssignProcessToJobObject(job,pi.process),"AssignProcessToJobObject");
            Check(ResumeThread(pi.thread)==1,"ResumeThread");
            resumed=true;
            var wait=WaitForSingleObject(pi.process,probe?30000U:WaitForever);
            Require(wait==0,probe?"Private desktop probe did not complete":"Waiting for the suite failed");
            uint exit;
            Check(GetExitCodeProcess(pi.process,out exit),"GetExitCodeProcess");
            return unchecked((int)exit);
        }finally{
            if(!resumed && pi.process!=IntPtr.Zero)TerminateProcess(pi.process,125);
            if(job!=IntPtr.Zero)CloseHandle(job);
            if(pi.process!=IntPtr.Zero)CloseHandle(pi.process);
            if(pi.thread!=IntPtr.Zero)CloseHandle(pi.thread);
            if(initialized)DeleteProcThreadAttributeList(startup.attributeList);
            if(startup.attributeList!=IntPtr.Zero)Marshal.FreeHGlobal(startup.attributeList);
            if(handles!=IntPtr.Zero)Marshal.FreeHGlobal(handles);
            foreach(var h in new[]{startup.input,startup.output,startup.error})if(h!=IntPtr.Zero)CloseHandle(h);
        }
    }
    static int Isolate(string app)
    {
        bool selfTest=app==Host;
        string key=Guid.NewGuid().ToString("N");
        var original=GetProcessWindowStation();
        Check(original!=IntPtr.Zero,"GetProcessWindowStation");
        var station=CreateWindowStation(null,0,StationRights,IntPtr.Zero);
        Check(station!=IntPtr.Zero,"CreateWindowStation");
        IntPtr desk=IntPtr.Zero;
        bool assigned=false;
        try {
            string name=ObjectName(station);
            CheckStation(station,name);
            Check(SetProcessWindowStation(station),"SetProcessWindowStation");
            assigned=true;
            CheckStation(GetProcessWindowStation(),name);
            desk=CreateDesktop(DesktopPrefix+key,IntPtr.Zero,IntPtr.Zero,0,DesktopRights,IntPtr.Zero);
            Check(desk!=IntPtr.Zero,"CreateDesktop");
            Require(ObjectName(desk)==DesktopPrefix+key,"Private desktop name mismatch");
            Environment.SetEnvironmentVariable("XB_CHECK_PROBE_LOG",selfTest?"1":null);
            Environment.SetEnvironmentVariable("XB_CHECK_PROBE_STATION",name);
            int status=RunChild(key,Host,selfTest);
            Require(status==ProbeExit,"Private desktop fixture failed with "+status);
            if(selfTest)return 0;
            Environment.SetEnvironmentVariable("XB_CHECK_PROBE_STATION",null);
            CheckStation(GetProcessWindowStation(),name);
            Require(ObjectName(desk)==DesktopPrefix+key,"Desktop changed during self-test");
            foreach(DictionaryEntry pair in Environment.GetEnvironmentVariables())
                if(((string)pair.Key).StartsWith("FOX_",StringComparison.OrdinalIgnoreCase))
                    Environment.SetEnvironmentVariable((string)pair.Key,null);
            using(Pin(app))return RunChild(key,app,false);
        }finally{
            if(desk!=IntPtr.Zero)CloseDesktop(desk);
            if(assigned)SetProcessWindowStation(original);
            CloseWindowStation(station);
        }
    }
    // Kept separate so the launcher never initializes WPF before isolation.
    static int Fixture(string key)
    {
        Guid ignored;
        Require(Guid.TryParseExact(key,"N",out ignored),"Invalid test fixture token");
        CheckStation(GetProcessWindowStation(),Environment.GetEnvironmentVariable("XB_CHECK_PROBE_STATION"));
        var desktop=GetThreadDesktop(GetCurrentThreadId());
        Require(ObjectName(desktop)==DesktopPrefix+key,"Test thread attached to wrong desktop");
        Require(Environment.CurrentDirectory==Here,"Fixture working directory mismatch");
        bool log=Environment.GetEnvironmentVariable("XB_CHECK_PROBE_LOG")=="1";
        if(log)Console.WriteLine("PASS isolated window station, WSF_VISIBLE=0, private desktop and fixture working directory");
        ProbeWpf(log);
        if(log)Console.Error.WriteLine("PASS redirected fixture stderr");
        return ProbeExit;
    }
    static void ProbeWpf(bool log)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var area=SystemParameters.WorkArea;
        var screen=System.Windows.Forms.Screen.PrimaryScreen;
        Require(area.Width>0 && area.Height>0 && screen!=null && screen.WorkingArea.Width>0,"No usable virtual work area");
        var blank=new Border{Width=32,Height=32,Background=Brushes.White};
        var win=new Window {WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowActivated=false,
            Width=32,Height=32,Opacity=0,ShowInTaskbar=false,AllowsTransparency=true,Content=blank};
        try {
            win.Show();win.UpdateLayout();
            win.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle,new Action(delegate{}));
            var hwnd=new WindowInteropHelper(win).Handle;
            var style=GetWindowLongW(hwnd,-16);
            if(log)Console.WriteLine("Fixture WPF.Visible={0}, HWND={1}, WS_VISIBLE={2}, IsWindowVisible={3}",
                win.IsVisible,hwnd!=IntPtr.Zero,(style&0x10000000)!=0,IsWindowVisible(hwnd));
            Require(hwnd!=IntPtr.Zero && win.IsVisible && (style&0x10000000)!=0,"Fixture HWND unavailable");
            var sink=new RenderTargetBitmap(32,32,96,96,PixelFormats.Pbgra32);
            sink.Render(blank);
            var data=new byte[32*32*4];sink.CopyPixels(data,128,0);
            Require(data[3]!=0,"WPF offscreen pixels unavailable");
            win.Hide();
            Require(!IsWindowVisible(new WindowInteropHelper(win).Handle),"Fixture HWND hide failed");
            if(log)Console.WriteLine("PASS private HWND, WPF pixels, work area {0} x {1}",area.Width,area.Height);
        } finally {win.Close();app.Shutdown();}
    }
    [STAThread]
    public static int Main(string[] args)
    {
        try {
            Require(Assembly.GetExecutingAssembly().Location==Host,"Invalid tool location");
            if(args.Length==2 && args[0]=="--fixture")return Fixture(args[1]);
            Require(args.Length==1 && (args[0]=="--self-test" || args[0]=="--core" || args[0]=="--wizard"),
                "Only --self-test, --core or --wizard is accepted");
            using(Pin(Host))return Isolate(args[0]=="--self-test"?Host:args[0]=="--core"?Core:Wizard);
        } catch(Exception ex){
            var err=ex.GetBaseException();var system=err as Win32Exception;
            Console.Error.WriteLine("OffscreenChecks refused to continue: "+err.Message+
                (system==null?"":" [Win32 "+system.NativeErrorCode+"]"));
            return 125;
        }
    }
}
