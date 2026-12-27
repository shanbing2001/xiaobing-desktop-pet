using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
namespace Xiaobing {
    internal sealed class ReleaseInfo {
        internal const string Repo="shanbing2001/xiaobing-desktop-pet";
        internal const string Feed="https://github.com/"+Repo+"/releases/";
        internal const string Latest=Feed+"latest";
        internal const string ManifestName="channel.xbu";
        internal const string ManifestUrl=Latest+"/download/"+ManifestName;
        internal const string DeltaName="patch.xbd";
        internal const string AppEntry="小冰桌宠/小冰桌宠.exe";
        internal const string GuideEntry="小冰桌宠/使用说明.html";
        internal const string Format="XB-FEED-2";
        internal const int Limit=134217728;
        internal string Version,Notes,Hash,BaseHash,DeltaHash,ZipHash;
        internal long Size,DeltaSize,ZipSize;
        internal bool Patch=false;
        internal long Bytes {get{return Patch?DeltaSize:ZipSize;}}
        internal string ZipName {get{return "Xiaobing-"+Version+"-Windows.zip";}}
        internal string PackageName {get{return Patch?DeltaName:ZipName;}}
        internal string Tag {get{return "v"+Version;}}
        internal byte[] Signed;
        static readonly Encoding Strict=new UTF8Encoding(false,true);
        internal static InvalidOperationException Error(string message){return new InvalidOperationException(message);}
        internal static void Require(bool ok){if(!ok)throw Error("更新文件校验未通过，已停止更新。请联系发布者检查文件。");}
        internal static Version Number(string s){
            Version v;
            if(!System.Version.TryParse(s,out v)||v.Build<0||v.Revision>=0||v.ToString()!=s||v.Major>65534||v.Minor>65534||v.Build>65534)
                throw Error("发布版本格式应为三段数字，例如 10.5.2。");
            return v;
        }
        internal static string AppVersion(string path){
            var file=FileVersionInfo.GetVersionInfo(path);
            var a=AssemblyName.GetAssemblyName(path);
            if(file.ProductName!="小冰桌宠"||file.FileDescription!="小冰桌宠"||a.Version.Revision!=0||
                !String.Equals(a.Name,"Xiaobing",StringComparison.OrdinalIgnoreCase)||
                a.Version.ToString()!=file.FileVersion||new FileInfo(path).Length<1024*1024||new FileInfo(path).Length>Limit)
                throw Error("请选取小冰桌宠的正式主程序，不能使用安装器或更新助手。");
            return a.Version.ToString(3);
        }
        internal static string Digest(Stream stream){
            stream.Position=0;
            using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");
        }
        internal static string HashFile(string path){using(var f=File.OpenRead(path))return Digest(f);}
        internal static void Match(string file,long size,string hash){
            using(var f=File.OpenRead(file))Require(f.Length==size && Digest(f)==hash);
        }
        static bool IsHash(string s){return s!=null && Regex.IsMatch(s,@"\A[0-9A-F]{64}\z");}
        internal static byte[] Encode(ReleaseInfo r){
            return Strict.GetBytes(String.Join("\n",new[]{ Format,Repo,r.Version,
                Convert.ToBase64String(Strict.GetBytes(r.Notes)),r.Size.ToString(CultureInfo.InvariantCulture),r.Hash,
                r.BaseHash??"",r.DeltaSize.ToString(CultureInfo.InvariantCulture),r.DeltaHash??"",
                r.ZipSize.ToString(CultureInfo.InvariantCulture),r.ZipHash??"" }));
        }
        static long Length(string text){
            long n;
            if(!long.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out n)||n<0||n>Limit)throw Error("更新文件大小无效。");
            return n;
        }
        internal static RSACryptoServiceProvider Verifier(){
            var rsa=new RSACryptoServiceProvider(new CspParameters(24){Flags=CspProviderFlags.CreateEphemeralKey});
            rsa.PersistKeyInCsp=false;
            rsa.ImportCspBlob(Convert.FromBase64String(UpdateKey.Pin));
            return rsa;
        }
        internal static ReleaseInfo Read(byte[] raw){
            // A fixed-length RSA signature followed by the exact UTF-8 payload.
            using(var rsa=Verifier()){
                int n=rsa.KeySize/8;
                Require(raw!=null && raw.Length>n && raw.Length<=8192);
                var sig=new byte[n];var data=new byte[raw.Length-n];
                Buffer.BlockCopy(raw,0,sig,0,n);Buffer.BlockCopy(raw,n,data,0,data.Length);
                if(!rsa.VerifyData(data,"SHA256",sig))throw Error("无法确认更新来源，已停止。请使用发布者提供的原始更新文件。");
                string[] p=Strict.GetString(data).Split('\n');
                Require(p.Length==11 && p[0]==Format && p[1]==Repo);
                Number(p[2]);
                var r=new ReleaseInfo{Version=p[2],Notes=Strict.GetString(Convert.FromBase64String(p[3])),
                    Size=Length(p[4]),Hash=p[5],BaseHash=p[6],DeltaSize=Length(p[7]),DeltaHash=p[8],
                    ZipSize=Length(p[9]),ZipHash=p[10],Signed=raw};
                Require(r.Size>=1024*1024 && IsHash(r.Hash) && r.Notes.Length<=300 && r.Notes.IndexOf('\0')<0);
                Require(r.DeltaSize==0 ? r.DeltaHash==""&&r.BaseHash=="" :
                    r.DeltaSize<r.ZipSize && IsHash(r.DeltaHash)&&IsHash(r.BaseHash)&&r.BaseHash!=r.Hash);
                Require(r.ZipSize>0 && IsHash(r.ZipHash));
                return r;
            }
        }
        internal string Asset(string name){
            Require(name==ZipName||name==DeltaName||name==ManifestName);
            return Feed+"download/"+Tag+"/"+name;
        }
    }
}
