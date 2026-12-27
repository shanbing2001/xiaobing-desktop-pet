using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.Win32.SafeHandles;

static partial class Upgrade {
#if DELTA_TEST
    internal const string Guard=@"Local\Xiaobing.Patch.IsolatedJoin.1060";
    internal static bool BadPayload,WrongSource;
#else
    const string Guard=@"Local\Xiaobing.Fox.352A5E51.1";
#endif
    // make.py emits a verified descriptor per exact executable. Neither the
    // version resource nor the filename alone authorises a replacement.
    sealed class Baseline {
        internal readonly int Version,Size;
        internal readonly string Label,Hash,Payload;
        internal Baseline(int version,string label,int size,string hash,string payload){
            Version=version;Label=label;Size=size;Hash=hash;Payload=payload;
        }
    }
    internal const string BackupPrefix=NewLabel+"升级前备份-";
    internal static string Supported {
        get{return String.Join("、",Array.ConvertAll(Originals,s=>s.Label));}
    }
    static Baseline Source(int version) {
        foreach(var original in Originals)if(original.Version==version)return original;
        throw Warn("无法识别所选版本，请重新选择原安装目录中的小冰主程序。");
    }
    internal static string Release(int version){
        return version==NewVersion?NewLabel:Source(version).Label;
    }
    [StructLayout(LayoutKind.Sequential)] struct Info {
        public uint attributes,created1,created2,access1,access2,written1,written2,volume,sizeHi,sizeLo,links,fileHi,fileLo;
    }
    [DllImport("kernel32.dll",SetLastError=true)]
    static extern bool GetFileInformationByHandle(SafeFileHandle handle,out Info info);
    static InvalidOperationException Warn(string text){return new InvalidOperationException(text);}
    static string Validate(string path){
        if(string.IsNullOrWhiteSpace(path)||!Path.IsPathRooted(path))throw Warn("请先选择已安装的小冰主程序。");
        path=Path.GetFullPath(path);
        if(path.StartsWith(@"\\")||path.IndexOf(':',2)>=0||!path.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)
           ||new DriveInfo(Path.GetPathRoot(path)).DriveType==DriveType.Network)
            throw Warn("请选择本机磁盘上的小冰主程序。");
        if(path.Length>213)throw Warn("文件路径过长，请改用完整安装包。");
        if(!File.Exists(path))throw Warn("找不到这个文件，请重新选择小冰主程序。");
        for(var d=new FileInfo(path).Directory;d!=null;d=d.Parent)
            if(!d.Exists||(d.Attributes&FileAttributes.ReparsePoint)!=0)
                throw Warn("请选择原始安装位置，不能使用链接目录。");
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw Warn("请选择实际主程序，不能通过链接更新。");
        return path;
    }
    static string Digest(FileStream f){
        Info info;
        if(!GetFileInformationByHandle(f.SafeFileHandle,out info)||info.links!=1||
            (info.attributes&(uint)FileAttributes.ReparsePoint)!=0)throw Warn("请使用原始小冰主程序，无法更新链接文件。");
        using(var sha=new SHA256Cng()){
            f.Position=0;
            return BitConverter.ToString(sha.ComputeHash(f)).Replace("-","");
        }
    }
    static int Identify(FileStream f){
        long size=f.Length;
        if(size==NewSize || Array.Exists(Originals,s=>s.Size==size)){
            string hash=Digest(f);
            if(size==NewSize && hash==NewHash)return NewVersion;
            foreach(var original in Originals)
                if(original.Size==size && original.Hash==hash)return original.Version;
        }
        throw Warn("只支持原版小冰 "+Supported+"。请选择已安装的主程序，其他版本请用完整安装包。");
    }
    internal static int VersionOf(string fullPath){
        try{using(var f=File.OpenRead(Validate(fullPath)))return Identify(f);}
        catch(InvalidOperationException){throw;}
        catch{throw Warn("无法读取所选主程序，请确认小冰已退出且文件可以访问。");}
    }
    internal static bool IsCurrent(string fullPath){return VersionOf(fullPath)==NewVersion;}
    static void Render(int version,FileStream before,FileStream output){
        string payload=Source(version).Payload;
#if DELTA_TEST
        if(WrongSource)payload=version==10500?"From10501.gz":"From10500.gz";
#endif
        using(var raw=Assembly.GetExecutingAssembly().GetManifestResourceStream(payload))
        using(var unpack=new GZipStream(raw,CompressionMode.Decompress))
        using(var r=new BinaryReader(unpack)){
            if(r.ReadInt32()!=NewVersion||r.ReadInt32()!=version)throw new InvalidDataException();
            int parts=r.ReadInt32();
            if(parts<=0||parts>4096)throw new InvalidDataException();
            byte[] buf=new byte[81920];
            for(int j=0;j<parts;j++){
                int at=r.ReadInt32(),n=r.ReadInt32();
                if(at< -1||n<1||n>NewSize-output.Position||at>=0&&n>before.Length-at)throw new InvalidDataException();
                if(at>=0)before.Position=at;
                Stream s=at<0?(Stream)unpack:before;
                while(n>0){
                    int count=s.Read(buf,0,Math.Min(buf.Length,n));
                    if(count==0)throw new EndOfStreamException();
                    output.Write(buf,0,count);n-=count;
                }
            }
            if(unpack.ReadByte()!=-1||output.Position!=NewSize)throw new InvalidDataException();
#if DELTA_TEST
            if(BadPayload)output.WriteByte(0);
#endif
            output.Flush(true);
            if(Digest(output)!=NewHash)throw Warn("新版主程序校验失败，旧程序保持不变。请重新获取更新包。");
        }
    }
    internal static void Apply(string fullPath,int expected=0){
        string stage=null;
        bool ours=false,swapped=false;
        try{
            string path=Validate(fullPath);
            bool fresh;
            using(var running=new Mutex(false,Guard,out fresh)){
                if(!fresh)throw Warn("请先右键时钟旁的小冰图标，选择「退出小冰」，再更新。");
                string dir=Path.GetDirectoryName(path);
                string backupDir=Path.Combine(dir,BackupPrefix+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6));
                string backup=Path.Combine(backupDir,Path.GetFileName(path));
                if(backup.Length>=258)throw Warn("备份路径过长，请改用完整安装包。");
                if((File.GetAttributes(path)&FileAttributes.ReadOnly)!=0)throw Warn("主程序为只读，暂时无法更新。");
                string originalHash;
                using(var old=File.OpenRead(path)){
                    int version=Identify(old);
                    if(version==NewVersion)return;
                    if(expected!=0 && version!=expected)throw Warn("主程序已发生变化，请重新选择文件。");
                    originalHash=Source(version).Hash;
                    stage=Path.Combine(dir,".xb-"+Guid.NewGuid().ToString("N")+".tmp");
                    using(var write=new FileStream(stage,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)){
                        ours=true;Render(version,old,write);
                    }
                    if(Directory.Exists(backupDir))throw Warn("备份目录已存在，请重试。");
                    Directory.CreateDirectory(backupDir);
                    if((File.GetAttributes(backupDir)&FileAttributes.ReparsePoint)!=0)throw Warn("备份目录不可用。");
                    using(var copy=new FileStream(backup,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)){
                        old.Position=0;old.CopyTo(copy);copy.Flush(true);
                        if(Digest(copy)!=originalHash)throw Warn("备份校验失败，主程序没有替换。");
                    }
                }
                using(var prior=File.OpenRead(Validate(path)))
                using(var next=File.OpenRead(ValidateStage(stage))){
                    if(Digest(prior)!=originalHash||Digest(next)!=NewHash)throw Warn("更新期间文件发生变化，已停止。");
                }
                File.Replace(stage,path,null);
                swapped=true;
                if(!IsCurrent(path))throw Warn("操作后版本有变化，请检查原目录内的升级前备份。");
            }
        }catch(InvalidOperationException){throw;}
        catch(Exception){throw Warn(swapped?"请检查新程序是否可读，旧版备份已保留在原目录。":"无法完成更新。请退出小冰，确认目录可写且至少有 150 MB 可用空间，或使用完整安装包。");}
        finally{
            if(ours&&!swapped)try{if(File.Exists(stage)&&(File.GetAttributes(stage)&FileAttributes.ReparsePoint)==0)File.Delete(stage);}catch{}
        }
    }
    static string ValidateStage(string name){
        if((File.GetAttributes(name)&FileAttributes.ReparsePoint)!=0)throw Warn("新版文件不可用，已停止。");
        return name;
    }
}
