using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Threading;
namespace Xiaobing {
    internal static class PatchData {
        internal const int Magic=0x58425031;
        internal static void Expand(string original,string patch,string destination,ReleaseInfo info,CancellationToken token=default(CancellationToken)){
            using(var before=File.OpenRead(original))
            using(var delta=File.OpenRead(patch)){
                ReleaseInfo.Require(info.DeltaSize>0 && delta.Length==info.DeltaSize &&
                    ReleaseInfo.Digest(delta)==info.DeltaHash && ReleaseInfo.Digest(before)==info.BaseHash);
                delta.Position=0;
                using(var z=new GZipStream(delta,CompressionMode.Decompress))
                using(var r=new BinaryReader(z))
                using(var o=new FileStream(destination,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)){
                    ReleaseInfo.Require(r.ReadInt32()==Magic);
                    int parts=r.ReadInt32();ReleaseInfo.Require(parts>0 && parts<=65536);
                    var buf=new byte[81920];
                    for(int i=0;i<parts;i++){
                        int at=r.ReadInt32(),length=r.ReadInt32();
                        ReleaseInfo.Require(at>=-1&&length>0&&length<=info.Size-o.Position&&(at<0||length<=before.Length-at));
                        if(at>=0)before.Position=at;
                        Stream from=at<0?(Stream)z:before;
                        while(length>0){
                            token.ThrowIfCancellationRequested();
                            int count=from.Read(buf,0,Math.Min(length,buf.Length));
                            if(count==0)throw new EndOfStreamException();
                            o.Write(buf,0,count);length-=count;
                        }
                    }
                    o.Flush(true);
                    ReleaseInfo.Require(z.ReadByte()==-1 && o.Length==info.Size && ReleaseInfo.Digest(o)==info.Hash);
                }
            }
        }
    }
}
