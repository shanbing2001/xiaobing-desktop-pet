using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
namespace Xiaobing {
    // Indexed anchors reuse the unchanged images and audio even when the PE layout shifts.
    internal static class Diff {
        struct Piece {
            internal int Old,New,Count;
            internal Piece(int previous,int current,int count){Old=previous;New=current;Count=count;}
        }
        static ulong Anchor(byte[] a,int p){return BitConverter.ToUInt64(a,p);}
        static List<Piece> Plan(byte[] a,byte[] b){
            var map=new Dictionary<ulong,int>();
            for(int i=0;i+8<=a.Length;i+=8192)map[Anchor(a,i)]=i;
            var pieces=new List<Piece>();
            int start=0;
            for(int i=0;i+8<=b.Length;){
                int at;
                if(!map.TryGetValue(Anchor(b,i),out at)){i++;continue;}
                int n=8;
                while(at+n<a.Length&&i+n<b.Length&&a[at+n]==b[i+n])n++;
                if(n<128){i+=n;continue;}
                int back=0;
                while(i-back>start&&at>back&&a[at-back-1]==b[i-back-1])back++;
                if(i-back>start)pieces.Add(new Piece(-1,start,i-back-start));
                pieces.Add(new Piece(at-back,i-back,n+back));
                start=i=i+n;
                if(pieces.Count>=64000)break;
            }
            if(start<b.Length)pieces.Add(new Piece(-1,start,b.Length-start));
            return pieces;
        }
        internal static void Create(string original,string updated,string patch){
            byte[] before=File.ReadAllBytes(original),after=File.ReadAllBytes(updated);
            var plan=Plan(before,after);
            using(var f=new FileStream(patch,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            using(var z=new GZipStream(f,CompressionLevel.Optimal))
            using(var w=new BinaryWriter(z)){
                w.Write(PatchData.Magic);w.Write(plan.Count);
                foreach(var piece in plan){
                    w.Write(piece.Old);w.Write(piece.Count);
                    if(piece.Old<0)w.Write(after,piece.New,piece.Count);
                }
            }
        }
    }
}
