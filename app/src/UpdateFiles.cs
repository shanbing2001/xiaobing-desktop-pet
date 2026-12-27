using Microsoft.Win32.SafeHandles;
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
namespace Xiaobing {
    internal static class UpdateFiles {
        internal const string Guard=@"Local\Xiaobing.Fox.352A5E51.1";
        internal const string StagePrefix=".xb-up-";
        internal static string Signal(string id){return @"Local\Xiaobing.Ready."+id;}
        [StructLayout(LayoutKind.Sequential)]
        struct Info {public uint attr,ct1,ct2,at1,at2,wt1,wt2,volume,hi,lo,links,id1,id2;}
        [DllImport("kernel32.dll",SetLastError=true)]
        static extern bool GetFileInformationByHandle(SafeFileHandle handle,out Info info);
        internal static void SafeDir(string folder){
            var d=new DirectoryInfo(folder);
            if(d.FullName.StartsWith(@"\\")||new DriveInfo(d.Root.FullName).DriveType==DriveType.Network)
                throw ReleaseInfo.Error("请在本机磁盘上的原安装目录更新。");
            for(;d!=null;d=d.Parent)ReleaseInfo.Require(d.Exists&&(d.Attributes&FileAttributes.ReparsePoint)==0);
        }
        internal static void Regular(string file){
            if((File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)throw ReleaseInfo.Error("更新不支持链接文件。");
            using(var f=File.OpenRead(file)){
                Info i;
                ReleaseInfo.Require(GetFileInformationByHandle(f.SafeFileHandle,out i)&&i.links==1&&(i.attr&0x400)==0);
            }
        }
        internal static bool StageId(string name){return Regex.IsMatch(name,@"\A\.xb-up-[a-f0-9]{32}\z");}
        internal static string Stage(string root,string name){
            ReleaseInfo.Require(StageId(name));
            string path=Path.Combine(root,name);SafeDir(path);return path;
        }
        internal static bool ValidName(string filename){
            return filename=="小冰桌宠.exe"||filename=="小冰桌宠10.2.3.exe"||
                String.Equals(filename,"Xiaobing.exe",StringComparison.OrdinalIgnoreCase);
        }
        internal static void Erase(string root,string folder){
            try{
                string stage=Stage(root,new DirectoryInfo(folder).Name);
                if(!String.Equals(new DirectoryInfo(stage).FullName,new DirectoryInfo(folder).FullName,StringComparison.OrdinalIgnoreCase))return;
                foreach(string name in new[]{ReleaseInfo.ManifestName,ReleaseInfo.DeltaName,"package.zip","next.bin","worker.exe"}){
                    string file=Path.Combine(stage,name);
                    if(File.Exists(file)){Regular(file);File.Delete(file);}
                }
                Directory.Delete(stage,false);
            }catch{}
        }
        internal static ReleaseInfo CheckStage(string path,string stage,string expected){
            SafeDir(stage);SafeDir(Path.GetDirectoryName(path));Regular(path);
            ReleaseInfo.Require(ValidName(Path.GetFileName(path))&&ReleaseInfo.HashFile(path)==expected);
            string channel=Path.Combine(stage,"channel.xbu"),next=Path.Combine(stage,"next.bin");
            Regular(channel);Regular(next);
            ReleaseInfo.Require(new FileInfo(channel).Length<=8192);
            var info=ReleaseInfo.Read(File.ReadAllBytes(channel));
            ReleaseInfo.Require(ReleaseInfo.Number(info.Version)>ReleaseInfo.Number(ReleaseInfo.AppVersion(path)));
            ReleaseInfo.Match(next,info.Size,info.Hash);
            ReleaseInfo.Require(ReleaseInfo.AppVersion(next)==info.Version);
            return info;
        }
    }
}
