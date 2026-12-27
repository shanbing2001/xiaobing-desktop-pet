using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows;
namespace Xiaobing {
    internal static class Worker {
        internal static string Install(string original,string stage,string oldHash,string guard,Action<string,string> launch){
            string root=Path.GetDirectoryName(original);
            string id=new DirectoryInfo(stage).Name;
            ReleaseInfo.Require(Path.GetFullPath(stage)==UpdateFiles.Stage(root,id));
            string next=Path.Combine(stage,"next.bin"),backup=null;
            bool fresh=false,replaced=false;
            try{
                using(var gate=new Mutex(false,guard,out fresh)){
                    if(!fresh)throw ReleaseInfo.Error("小冰已重新打开，本次更新已取消。请从托盘再次检查更新。");
                    var info=UpdateFiles.CheckStage(original,stage,oldHash);
                    if((File.GetAttributes(original)&FileAttributes.ReadOnly)!=0)throw ReleaseInfo.Error("小冰主程序为只读，未替换文件。");
                    string archive=Path.Combine(root,"升级前备份-"+ReleaseInfo.AppVersion(original)+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+id.Substring(7,5));
                    if(Directory.Exists(archive)||File.Exists(archive))throw new IOException();
                    Directory.CreateDirectory(archive);
                    UpdateFiles.SafeDir(archive);
                    backup=Path.Combine(archive,Path.GetFileName(original));
                    // Keep a verified copy even when the filesystem does not support Replace.
                    File.Copy(original,backup,false);UpdateFiles.Regular(backup);
                    ReleaseInfo.Require(ReleaseInfo.HashFile(backup)==oldHash);
                    UpdateFiles.Regular(next);UpdateFiles.Regular(original);
                    ReleaseInfo.Require(ReleaseInfo.HashFile(original)==oldHash);
                    File.Replace(next,original,null);
                    replaced=true;
                    UpdateFiles.Regular(original);ReleaseInfo.Match(original,info.Size,info.Hash);
                }
                launch(original,id);
                return backup;
            }catch{
                if(replaced && backup!=null){
                    bool took;
                    using(var gate=new Mutex(false,guard,out took)){
                        if(took){
                            UpdateFiles.Regular(backup);
                            ReleaseInfo.Require(ReleaseInfo.HashFile(backup)==oldHash);
                            string rollback=Path.Combine(stage,"next.bin");
                            File.Copy(backup,rollback,false);
                            ReleaseInfo.Require(ReleaseInfo.HashFile(rollback)==oldHash);
                            File.Replace(rollback,original,null);
                            ReleaseInfo.Require(ReleaseInfo.HashFile(original)==oldHash);
                        }
                    }
                }
                throw;
            }
        }
        static void Launch(string program,string id){
            using(var proc=Process.Start(new ProcessStartInfo(program,"--xb-finished="+id){
                UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(program)})){
                if(proc==null)throw new IOException();
                // A slow startup is fine. Only an immediate abnormal exit indicates failure.
                if(proc.WaitForExit(3500)&&proc.ExitCode!=0)throw new IOException();
            }
        }
        [STAThread] static int Main(string[] args){
            if(args.Length!=3 || !UpdateFiles.ValidName(args[1]))return 2;
            string stage=new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory).FullName.TrimEnd('\\');
            var dir=new DirectoryInfo(stage);
            if(!UpdateFiles.StageId(dir.Name)||dir.Parent==null)return 2;
            string original=Path.Combine(dir.Parent.FullName,args[1]);
            bool exited=false;
            try{
                using(var parent=Process.GetProcessById(int.Parse(args[0])))
                using(var ack=EventWaitHandle.OpenExisting(UpdateFiles.Signal(dir.Name))){
                    ReleaseInfo.Require(String.Equals(parent.MainModule.FileName,original,StringComparison.OrdinalIgnoreCase));
                    ack.Set();
                    if(!parent.WaitForExit(45000))return 3;
                    exited=true;
                }
                Install(original,stage,args[2],UpdateFiles.Guard,Launch);
                return 0;
            }catch{
                if(exited){
                    bool old=false;
                    try{old=ReleaseInfo.HashFile(original)==args[2];}catch{}
                    MessageBox.Show(old?"未能完成本次更新，原版本仍可使用。请检查安装目录权限和剩余空间，再从原快捷方式打开小冰。":
                        "更新没有完成。请检查安装目录内的「升级前备份」文件夹，勿删除存档。","小冰更新",MessageBoxButton.OK,MessageBoxImage.Warning);
                }
                return 1;
            }
        }
    }
}
