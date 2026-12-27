// Local maintainer program. It is never embedded in the application or release.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace Xiaobing {
    internal static class ChannelPack {
        static void Expect(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        static void CheckImage(string exe){
            UpdateFiles.Regular(exe);
            var image=Assembly.ReflectionOnlyLoad(File.ReadAllBytes(exe));
            var pin=CustomAttributeData.GetCustomAttributes(image).Single(a=>a.AttributeType==typeof(AssemblyMetadataAttribute)
                && (string)a.ConstructorArguments[0].Value=="XiaobingChannel");
            Expect((string)pin.ConstructorArguments[1].Value==UpdateKey.Pin,"Incorrect publisher identity.");
            var release=image.GetType("Xiaobing.ReleaseInfo",true);
            foreach(var name in new[]{"Repo","Format","ManifestName","DeltaName","Feed"}){
                const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Static;
                Expect((string)release.GetField(name,flags).GetRawConstantValue()==
                       (string)typeof(ReleaseInfo).GetField(name,flags).GetRawConstantValue(),"Application and publisher differ: "+name);
            }
        }
        static byte[] Sign(ReleaseInfo info,string file) {
            UpdateFiles.Regular(file);
            using(var rsa=new RSACryptoServiceProvider(new CspParameters(24){Flags=CspProviderFlags.CreateEphemeralKey})) {
                rsa.PersistKeyInCsp=false;
                try {
                    var key=ProtectedData.Unprotect(File.ReadAllBytes(file),null,DataProtectionScope.CurrentUser);
                    try {rsa.ImportCspBlob(key);} finally {Array.Clear(key,0,key.Length);}
                }catch(CryptographicException) {
                    throw new InvalidOperationException("原签名身份未能解锁。请使用原 Windows 账户。没有创建或替换密钥。");
                }
                Expect(Convert.ToBase64String(rsa.ExportCspBlob(false))==UpdateKey.Pin,"Key and application do not match.");
                var payload=ReleaseInfo.Encode(info);
                byte[] signed=rsa.SignData(payload,"SHA256").Concat(payload).ToArray();
                Expect(ReleaseInfo.Read(signed).Hash==info.Hash,"Self-check of the manifest failed.");
                return signed;
            }
        }
        static void Fresh(string folder,IEnumerable<string> expected){
            UpdateFiles.SafeDir(folder);
            var files=new HashSet<string>(expected,StringComparer.Ordinal);
            foreach(string p in Directory.GetFileSystemEntries(folder)){
                Expect(files.Remove(Path.GetFileName(p)),"Unexpected file in the public set. Check the folder before releasing.");
                UpdateFiles.Regular(p);
            }
            Expect(files.Count==0,"A public asset is missing.");
        }
        static string[] Names(ReleaseInfo r) {
            return new[]{r.ZipName,"Xiaobing-"+r.Version+"-Upgrade.exe","Xiaobing-"+r.Version+"-Guide.html"};
        }
        static string Trial(string folder){return Path.Combine(folder,"verify-"+Guid.NewGuid().ToString("N")+".bin");}
        static void TestZip(string folder, ReleaseInfo r) {
            var zip=Path.Combine(folder,r.ZipName);var temp=Trial(folder);
            try {
                UpdatePackage.Unpack(zip,temp,r,CancellationToken.None);
                Expect(ReleaseInfo.AppVersion(temp)==r.Version,"ZIP executable version mismatch.");
                using(var file=File.OpenRead(zip))
                using(var archive=new ZipArchive(file,ZipArchiveMode.Read))
                using(var stream=archive.GetEntry(ReleaseInfo.GuideEntry).Open())
                using(var data=new MemoryStream()){
                    stream.CopyTo(data);
                    Expect(ReleaseInfo.Digest(data)==ReleaseInfo.HashFile(Path.Combine(folder,Names(r)[2])),"Guide differs from ZIP.");
                }
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
        static void TestPatch(string folder,string previous,ReleaseInfo r) {
            string temp=Trial(folder);
            try {
                PatchData.Expand(previous,Path.Combine(folder,ReleaseInfo.DeltaName),temp,r);
                ReleaseInfo.Match(temp,r.Size,r.Hash);
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
        static IEnumerable<string> AllFiles(ReleaseInfo r) {
            foreach(string n in Names(r))yield return n;
            yield return ReleaseInfo.ManifestName;
            if(r.DeltaSize!=0)yield return ReleaseInfo.DeltaName;
        }
        static string Digests(string folder,ReleaseInfo r) {
            return String.Concat(AllFiles(r).Select(n=>ReleaseInfo.HashFile(Path.Combine(folder,n)).ToLowerInvariant()+"  "+n+"\n"));
        }
        static void Build(string folder,string exe,string previous,string notes,string identity) {
            var v=ReleaseInfo.AppVersion(exe);
            CheckImage(exe);
            Expect(notes.Length>0&&notes.Length<=300&&notes.IndexOf('\0')<0,"Invalid release notes.");
            var r=new ReleaseInfo{Version=v,Notes=notes,Size=new FileInfo(exe).Length,Hash=ReleaseInfo.HashFile(exe)};
            Expect(new DirectoryInfo(folder).Name==r.Tag,"The release directory must match the binary version.");
            Fresh(folder,Names(r));
            string zip=Path.Combine(folder,r.ZipName);
            string offline=Path.Combine(folder,Names(r)[1]);
            var wizard=Assembly.ReflectionOnlyLoad(File.ReadAllBytes(offline));
            Expect(wizard.GetName().Version.ToString(3)==r.Version && (string)wizard.GetType("Upgrade",true)
                .GetField("NewHash",BindingFlags.Static|BindingFlags.NonPublic).GetRawConstantValue()==r.Hash,
                "Offline updater target mismatch.");
            r.ZipHash=ReleaseInfo.HashFile(zip);r.ZipSize=new FileInfo(zip).Length;
            TestZip(folder,r);
            if(previous!="-"){
                UpdateFiles.Regular(previous);
                Expect(ReleaseInfo.Number(ReleaseInfo.AppVersion(previous))<ReleaseInfo.Number(v),"Use an older original as the base.");
                string delta=Path.Combine(folder,ReleaseInfo.DeltaName);
                Diff.Create(previous,exe,delta);
                long size=new FileInfo(delta).Length;
                if(size<r.ZipSize){
                    r.BaseHash=ReleaseInfo.HashFile(previous);r.DeltaHash=ReleaseInfo.HashFile(delta);r.DeltaSize=size;
                    TestPatch(folder,previous,r);
                }else File.Delete(delta);
            }
            var data=Sign(r,identity);
            using(var stream=new FileStream(Path.Combine(folder,ReleaseInfo.ManifestName),FileMode.CreateNew,FileAccess.Write,FileShare.None))
                stream.Write(data,0,data.Length);
            var text=Digests(folder,r);
            using(var stream=new FileStream(Path.Combine(folder,"SHA256SUMS.txt"),FileMode.CreateNew,FileAccess.Write,FileShare.None))
            using(var writer=new StreamWriter(stream,new UTF8Encoding(false)))writer.Write(text);
        }
        static void Verify(string folder,string exe,string previous) {
            UpdateFiles.SafeDir(folder);
            string channel=Path.Combine(folder,ReleaseInfo.ManifestName);
            UpdateFiles.Regular(channel);
            Expect(new FileInfo(channel).Length<=8192,"Manifest too large.");
            var r=ReleaseInfo.Read(File.ReadAllBytes(channel));
            Fresh(folder,AllFiles(r).Concat(new[]{"SHA256SUMS.txt"}));
            Expect(r.Tag==new DirectoryInfo(folder).Name && ReleaseInfo.AppVersion(exe)==r.Version,"Tag mismatch.");
            ReleaseInfo.Match(exe,r.Size,r.Hash);
            TestZip(folder,r);
            if(r.DeltaSize>0)TestPatch(folder,previous,r);
            Expect(File.ReadAllText(Path.Combine(folder,"SHA256SUMS.txt"))==Digests(folder,r),"Release digests differ.");
            Console.WriteLine("PASS "+ReleaseInfo.Repo+" "+r.Tag+" signed channel, ZIP, guide, delta, SHA-256 and public file list.");
            Console.WriteLine("Full ZIP "+r.ZipSize+" bytes, delta "+r.DeltaSize+" bytes. Target SHA-256 "+r.Hash);
        }
        static int Main(string[] args) {
            try {
                if(args.Length==6&&args[0]=="pack")Build(args[1],args[2],args[3],args[4],args[5]);
                else if(args.Length!=4||args[0]!="verify")return 2;
                Verify(args[1],args[2],args[3]);
                return 0;
            }catch(Exception e){Console.Error.WriteLine(e.GetType().Name+": "+e.Message);return 1;}
        }
    }
}
