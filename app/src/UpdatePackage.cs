using System;
using System.IO;
using System.IO.Compression;
using System.Threading;

namespace Xiaobing {
    // The installer and the website share one ZIP. Only write the known executable
    // to an exclusive stage file. No archive path becomes a filesystem path.
    internal static class UpdatePackage {
        internal static void Unpack(string archivePath, string next, ReleaseInfo info, CancellationToken token) {
            token.ThrowIfCancellationRequested();
            UpdateFiles.Regular(archivePath);
            using(var input=File.OpenRead(archivePath)) {
                ReleaseInfo.Require(input.Length==info.ZipSize && ReleaseInfo.Digest(input)==info.ZipHash);
                input.Position=0;
                using(var zip=new ZipArchive(input,ZipArchiveMode.Read)) {
                    var exe=zip.GetEntry(ReleaseInfo.AppEntry);
                    var guide=zip.GetEntry(ReleaseInfo.GuideEntry);
                    ReleaseInfo.Require(zip.Entries.Count==2 && exe!=null && guide!=null &&
                        exe.Length==info.Size && guide.Length>0 && guide.Length<=8388608);
                    using(var stream=exe.Open())
                    using(var output=new FileStream(next,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)) {
                        byte[] buffer=new byte[81920];
                        while(true) {
                            token.ThrowIfCancellationRequested();
                            int count=stream.Read(buffer,0,buffer.Length);
                            if(count==0)break;
                            ReleaseInfo.Require(count<=info.Size-output.Position);
                            output.Write(buffer,0,count);
                        }
                        output.Flush(true);
                        ReleaseInfo.Require(output.Length==info.Size && ReleaseInfo.Digest(output)==info.Hash);
                    }
                }
            }
        }
    }
}
