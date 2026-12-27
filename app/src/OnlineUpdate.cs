using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
namespace Xiaobing {
    internal static class OnlineUpdate {
        static string ProgramPath {get{return InstallLocation.Image;}}
        internal static ReleaseInfo Inspect(byte[] channel,string path) {
            return Select(ReleaseInfo.Read(channel),path);
        }
        static ReleaseInfo Select(ReleaseInfo info,string path) {
            if(ReleaseInfo.Number(info.Version)<=ReleaseInfo.Number(ReleaseInfo.AppVersion(path)))return null;
            info.Patch=info.DeltaSize>0 && ReleaseInfo.HashFile(path)==info.BaseHash;
            return info;
        }
        internal static ReleaseInfo Published(byte[] bytes,string tagVersion) {
            var info=ReleaseInfo.Read(bytes);
            if(info.Version!=tagVersion)
                throw ReleaseInfo.Error("GitHub 版本标签与签名清单不一致。请稍后重新检查，当前程序未改变。");
            return info;
        }
        internal static ReleaseInfo LatestRelease(CancellationToken token) {
            using(var output=new MemoryStream()) {
                string version=ReleaseTransport.Fetch(ReleaseInfo.ManifestUrl,output,8192,token,null);
                token.ThrowIfCancellationRequested();
                return Published(output.ToArray(),version);
            }
        }
        internal static ReleaseInfo Check(CancellationToken token) {
            var current=LatestRelease(token);
            string local=ReleaseInfo.AppVersion(ProgramPath);
            int compare=ReleaseInfo.Number(current.Version).CompareTo(ReleaseInfo.Number(local));
            if(compare<0)throw ReleaseInfo.Error("本机 "+local+" 高于 GitHub 最新正式版 "+current.Version+"，已保留本机版本。");
            if(compare==0 && current.Hash!=OwnHash.Value)
                throw ReleaseInfo.Error("本机版本号与 GitHub 相同，但文件校验值不同。请从发布页获取原版，不会自动覆盖。");
            return Select(current,ProgramPath);
        }
        internal static void Save(string path,byte[] bytes){
            using(var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                file.Write(bytes,0,bytes.Length);file.Flush(true);
            }
        }
        static byte[] Embedded(){
            using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Xiaobing.UpdateWorker"))
            using(var m=new MemoryStream()){stream.CopyTo(m);return m.ToArray();}
        }
        internal static string Prepare(ReleaseInfo info,CancellationToken token,Action<long,long> progress) {
            // Re-check at consent time. The release may have been superseded or withdrawn
            // between a tray notification and the user choosing to install it.
            var current=LatestRelease(token);
            if(!String.Equals(Convert.ToBase64String(info.Signed),Convert.ToBase64String(current.Signed),StringComparison.Ordinal))
                throw ReleaseInfo.Error("发布页已有变化，请重新检查更新后再确认。");
            return PrepareAt(info,ProgramPath,(url,stream,size)=>ReleaseTransport.Fetch(url,stream,size,token,progress),token);
        }
        internal static string PrepareAt(ReleaseInfo info,string program,Action<string,Stream,long> fetch,CancellationToken token) {
            token.ThrowIfCancellationRequested();
            string root=Path.GetDirectoryName(program);
            string stage=Path.Combine(root,UpdateFiles.StagePrefix+Guid.NewGuid().ToString("N"));
            bool owned=false;
            try{
                UpdateFiles.SafeDir(root);UpdateFiles.Regular(program);
                if(!UpdateFiles.ValidName(Path.GetFileName(program)))throw ReleaseInfo.Error("请保留原来的小冰主程序文件名再更新。");
                if((File.GetAttributes(program)&FileAttributes.ReadOnly)!=0||stage.Length>235)
                    throw ReleaseInfo.Error("主程序只读或安装路径过长，请检查后重试。");
                var r=Inspect(info.Signed,program);
                ReleaseInfo.Require(r!=null && r.Hash==info.Hash && r.Version==info.Version && (!info.Patch||r.Patch));
                // The user may explicitly opt into the complete ZIP after a network failure.
                r.Patch=info.Patch;
                token.ThrowIfCancellationRequested();
                if(new DriveInfo(Path.GetPathRoot(root)).AvailableFreeSpace<r.Size+new FileInfo(program).Length+r.Bytes+4194304)
                    throw ReleaseInfo.Error("安装盘空间不足，请至少预留 250 MB 后再试。");
                if(Directory.Exists(stage))throw new IOException();
                Directory.CreateDirectory(stage);owned=true;UpdateFiles.SafeDir(stage);
                Save(Path.Combine(stage,ReleaseInfo.ManifestName),r.Signed);
                string next=Path.Combine(stage,"next.bin");
                string dest=Path.Combine(stage,r.Patch?ReleaseInfo.DeltaName:"package.zip");
                using(var w=new FileStream(dest,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                    fetch(r.Asset(r.PackageName),w,r.Bytes);token.ThrowIfCancellationRequested();w.Flush(true);
                }
                if(r.Patch)PatchData.Expand(program,dest,next,r,token);
                else UpdatePackage.Unpack(dest,next,r,token);
                token.ThrowIfCancellationRequested();
                ReleaseInfo.Match(next,r.Size,r.Hash);
                ReleaseInfo.Require(ReleaseInfo.AppVersion(next)==r.Version);
                Save(Path.Combine(stage,"worker.exe"),Embedded());
                return stage;
            }catch(OperationCanceledException){if(owned)UpdateFiles.Erase(root,stage);throw;}
            catch(InvalidOperationException){if(owned)UpdateFiles.Erase(root,stage);throw;}
            catch{if(owned)UpdateFiles.Erase(root,stage);throw ReleaseInfo.Error("无法准备更新。请检查安装目录的写入权限、可用空间和网络。");}
        }
        internal static void Discard(string stage){UpdateFiles.Erase(Path.GetDirectoryName(ProgramPath),stage);}
        static readonly Lazy<string> OwnHash=new Lazy<string>(()=>ReleaseInfo.HashFile(ProgramPath));
        internal static void Start(string folder){
            string root=Path.GetDirectoryName(ProgramPath),name=Path.GetFileName(ProgramPath);
            string id=new DirectoryInfo(folder).Name;
            string stage=UpdateFiles.Stage(root,id);
            ReleaseInfo.Require(stage==folder&&UpdateFiles.ValidName(name));
            string worker=Path.Combine(stage,"worker.exe");
            UpdateFiles.Regular(worker);
            string hash=OwnHash.Value;
            using(var file=File.OpenRead(worker))
            using(var expected=new MemoryStream(Embedded()))
            using(var ack=new EventWaitHandle(false,EventResetMode.ManualReset,UpdateFiles.Signal(id))){
                ReleaseInfo.Require(ReleaseInfo.Digest(file)==ReleaseInfo.Digest(expected));
                string args=Process.GetCurrentProcess().Id+" \""+name+"\" "+hash;
                using(var proc=Process.Start(new ProcessStartInfo(worker,args){UseShellExecute=false,WorkingDirectory=stage})){
                    if(proc==null||!ack.WaitOne(6000))throw ReleaseInfo.Error("更新助手未能启动。请稍后再试。");
                }
            }
        }
        internal static void Finish(){
            string[] args=Environment.GetCommandLineArgs();const string prefix="--xb-finished=";
            if(args.Length!=2||!args[1].StartsWith(prefix,StringComparison.Ordinal))return;
            string id=args[1].Substring(prefix.Length);
            if(!UpdateFiles.StageId(id))return;
            Task.Run(delegate{
                string root=Path.GetDirectoryName(ProgramPath),folder=Path.Combine(root,id);
                try{
                    string stage=UpdateFiles.Stage(root,id);
                    var channel=Path.Combine(stage,"channel.xbu");
                    UpdateFiles.Regular(channel);
                    if(new FileInfo(channel).Length>8192||ReleaseInfo.Read(File.ReadAllBytes(channel)).Hash!=OwnHash.Value)return;
                    Thread.Sleep(4500);UpdateFiles.Erase(root,stage);
                }catch{}
            });
        }
    }
}
