using Microsoft.Win32.SafeHandles;
using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Xiaobing
{
    // Resolve the application image once, before opening any data files.
    // A moved parent workspace may be a junction. Never resolve a linked
    // executable, installation folder, profile, save, export or update stage.
    internal static class InstallLocation
    {
        internal static readonly string Image=PhysicalImage(Assembly.GetExecutingAssembly().Location);
        internal static readonly string Root=Path.GetDirectoryName(Image);

        [StructLayout(LayoutKind.Sequential)]
        struct Info {
            public uint flags,created1,created2,access1,access2,modified1,modified2,volume,high,low,links,indexHigh,indexLow;
        }
        [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
        static extern uint GetFinalPathNameByHandle(SafeFileHandle file,StringBuilder output,uint capacity,uint flags);
        [DllImport("kernel32.dll",SetLastError=true)]
        static extern bool GetFileInformationByHandle(SafeFileHandle file,out Info info);

        static bool FixedDrive(string path)
        {
            return !String.IsNullOrEmpty(path) && path.Length>3 && path[1]==':' && path[2]=='\\' &&
                path.IndexOf(':',2)<0 && new DriveInfo(path.Substring(0,3)).DriveType==DriveType.Fixed;
        }
        static bool Ordinary(FileSystemInfo item) {
            return item.Exists && (item.Attributes&(FileAttributes.ReparsePoint|FileAttributes.Device))==0;
        }
        static bool SameFile(FileStream a,FileStream b)
        {
            Info x,y;
            return GetFileInformationByHandle(a.SafeFileHandle,out x) && GetFileInformationByHandle(b.SafeFileHandle,out y) &&
                x.volume==y.volume && x.indexHigh==y.indexHigh && x.indexLow==y.indexLow &&
                x.links==1 && y.links==1 && (x.flags&0x400)==0 && (y.flags&0x400)==0;
        }

        internal static string PhysicalImage(string path)
        {
            // On any uncertainty, leave the path unchanged. Existing callers
            // still enforce their full, per-component access checks.
            try {
                if(!FixedDrive(path))return path;
                var file=new FileInfo(path);
                if(!Ordinary(file) || !Ordinary(file.Directory))return path;
                var ancestor=file.Directory.Parent;
                while(ancestor!=null && Ordinary(ancestor))ancestor=ancestor.Parent;
                if(ancestor==null)return path;
                using(var handle=File.OpenRead(path)) {
                    var buf=new StringBuilder(1024);
                    uint n=GetFinalPathNameByHandle(handle.SafeFileHandle,buf,(uint)buf.Capacity,0);
                    if(n<=4 || n>=buf.Capacity || !buf.ToString().StartsWith(@"\\?\",StringComparison.Ordinal))return path;
                    string final=buf.ToString().Substring(4);
                    if(!FixedDrive(final))return path;
                    var target=new FileInfo(final);
                    if(!String.Equals(file.Name,target.Name,StringComparison.OrdinalIgnoreCase) || !Ordinary(target))return path;
                    for(var dir=target.Directory;dir!=null;dir=dir.Parent)if(!Ordinary(dir))return path;
                    using(var physical=File.OpenRead(final))return SameFile(handle,physical)?final:path;
                }
            } catch(IOException) { }
              catch(UnauthorizedAccessException) { }
              catch(System.Security.SecurityException) { }
              catch(ArgumentException) { }
              catch(NotSupportedException) { }
              catch(EntryPointNotFoundException) { }
            return path;
        }
        internal static bool MatchesStartup(string command)
        {
            if(String.IsNullOrEmpty(command) || command.Length<6 || command[0]!='"' || command[command.Length-1]!='"')return false;
            string entry=command.Substring(1,command.Length-2);
            if(String.Equals(entry,Image,StringComparison.OrdinalIgnoreCase))return true;
            if(entry.IndexOf('"')>=0 || !entry.EndsWith("\\"+Path.GetFileName(Image),StringComparison.OrdinalIgnoreCase))return false;
            return String.Equals(PhysicalImage(entry),Image,StringComparison.OrdinalIgnoreCase);
        }
    }
}
