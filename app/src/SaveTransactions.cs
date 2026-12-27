using System;
using System.IO;

namespace Xiaobing
{
    internal sealed partial class Storage
    {
        const int MaxSaveBytes = 16 * 1024 * 1024;
        byte[] lastWritten,waitingForCommit;
        int lastSize;
        enum ReadState { Missing, Unavailable, Damaged, Valid }

        // An I/O failure, a linked file or a future version must never be
        // mistaken for proof that the user's progress needs replacing.
        Diary ReadCandidate(string file, out ReadState state,MemoryStream expected=null)
        {
            state=ReadState.Unavailable;
            byte[] data;
            try
            {
                if(!Regular(file))return null;
                using(var stream=File.OpenRead(file))
                {
                    if(stream.Length>MaxSaveBytes)return null;
                    data=new byte[stream.Length];
                    int offset=0;
                    while(offset<data.Length)
                    {
                        int n=stream.Read(data,offset,data.Length-offset);
                        if(n==0)return null;
                        offset+=n;
                    }
                }
            }
            catch(FileNotFoundException){state=ReadState.Missing;return null;}
            catch(DirectoryNotFoundException){state=ReadState.Missing;return null;}
            catch(Exception){return null;}

            // Decode only after the read completed. A short or failed read
            // is not evidence that a file is safe to replace with a backup.
            state=ReadState.Damaged;
            if(data.Length<4)return null;
            if(expected!=null)
            {
                if(expected.Length!=data.Length)return null;
                var written=expected.GetBuffer();
                for(int i=0;i<data.Length;i++)if(written[i]!=data[i])return null;
            }
            try
            {
                Diary d;
                using(var input=new MemoryStream(data,false))d=(Diary)codec.ReadObject(input);
                if(d==null)return null;
                if(d.Version>6){state=ReadState.Unavailable;return null;}
                d.Upgrade();
                d.Check();
                state=ReadState.Valid;
                return d;
            }
            catch(Exception){return null;}
        }
        static bool Continues(Diary prior,Diary draft)
        {
            if(prior.Met!=draft.Met || string.CompareOrdinal(draft.Through,prior.Through)<0 ||
               draft.Points<prior.Points || draft.Pages.Count<prior.Pages.Count)return false;
            // These are cumulative journal entries. Optional memories and
            // settings can be explicitly cleared by the user and may decrease.
            for(int i=0;i<prior.Pages.Count;i++)
            {
                var a=prior.Pages[i];var b=draft.Pages[i];
                if(a.Day!=b.Day || a.Date!=b.Date || a.Touches>b.Touches || a.Meals>b.Meals ||
                   a.Wins>b.Wins || a.Focus>b.Focus || a.FocusTotal>b.FocusTotal ||
                   (b.BloomWishes&a.BloomWishes)!=a.BloomWishes)return false;
                for(int j=0;j<4;j++)if(BloomProgress.Wins(a,j)>BloomProgress.Wins(b,j))return false;
            }
            return true;
        }
        Diary Recover()
        {
            ReadState primary,backup=ReadState.Missing,pending;
            var current=ReadCandidate(path,out primary);
            if(current==null)
            {
                current=ReadCandidate(path+".bak",out backup);
                UsingBackup=current!=null;
            }
            string temp=path+".tmp";
            var draft=ReadCandidate(temp,out pending);
            if(primary==ReadState.Unavailable || backup==ReadState.Unavailable || pending==ReadState.Unavailable)
            {
                ReadOnly=Error=true;
                return current??draft;
            }
            if(draft!=null && draft.Pages.Count!=0 && (current==null || Continues(current,draft)))
            {
                try
                {
                    DateTime previous=File.GetLastWriteTimeUtc(UsingBackup?path+".bak":path);
                    DateTime saved=File.GetLastWriteTimeUtc(temp);
                    if(current==null || saved>previous || (saved==previous &&
                       (draft.Points>current.Points || draft.Pages.Count>current.Pages.Count)))
                    {
                        Commit(temp,primary==ReadState.Damaged);
                        UsingBackup=false;
                        return draft;
                    }
                }
                catch(Exception)
                {
                    // A newer, complete transaction may be waiting for a file
                    // lock to clear. Keep it intact for the next startup.
                    Error=ReadOnly=true;
                    return draft;
                }
            }
            if(current==null && (primary!=ReadState.Missing || backup!=ReadState.Missing || pending!=ReadState.Missing))
                ReadOnly=Error=true;
            return current;
        }

        string RescuePath()
        {
            string name="原始存档-"+Guid.NewGuid().ToString("N")+".raw";
            try
            {
                Directory.CreateDirectory(Folder);
                if(Regular(Folder))return Path.Combine(Folder,name);
            }
            catch(IOException){}
            catch(UnauthorizedAccessException){}
            // A blocked archive should not also block the primary save.
            return Path.Combine(Path.GetDirectoryName(path),name);
        }
        string PreservePending()
        {
            string temp=path+".tmp";
            if(!File.Exists(temp))return null;
            if(!Regular(temp))throw new IOException();
            string rescued=RescuePath();
            File.Move(temp,rescued);
            return rescued;
        }
        void Commit(string temp,bool rescue)
        {
            if(!File.Exists(path)){File.Move(temp,path);return;}
            if(!Regular(path) || (File.Exists(path+".bak") && !Regular(path+".bak")))throw new IOException();
            File.Replace(temp,path,rescue?RescuePath():path+".bak");
        }

        // Only suppress a write if both files already contain the exact
        // serialized diary. Keep the first duplicate that refreshes .bak.
        static bool Matches(string file,MemoryStream bytes)
        {
            return Matches(file,bytes.GetBuffer(),(int)bytes.Length);
        }
        static bool Matches(string file,byte[] expected,int length)
        {
            if(!File.Exists(file) || !Regular(file))return false;
            using(var input=File.OpenRead(file))
            {
                if(input.Length!=length)return false;
                byte[] buffer=new byte[Math.Min(8192,length)];
                int offset=0;
                while(offset<length)
                {
                    int n=input.Read(buffer,0,buffer.Length);
                    if(n==0)return false;
                    for(int i=0;i<n;i++)if(expected[offset+i]!=buffer[i])return false;
                    offset+=n;
                }
                return true;
            }
        }
        bool AlreadySaved(MemoryStream bytes)
        {
            if(UsingBackup)return false;
            // The previous serialization is only a fast negative test. A
            // matching cache can never authorize skipping the disk checks.
            if(lastWritten!=null)
            {
                if(lastSize!=bytes.Length)return false;
                var next=bytes.GetBuffer();
                for(int i=0;i<lastSize;i++)if(lastWritten[i]!=next[i])return false;
            }
            // Optional duplicate detection must not prevent staging the latest
            // transaction when another program temporarily locks the main file.
            try{return Matches(path,bytes) && Matches(path+".bak",bytes);}
            catch(IOException){return false;}
            catch(UnauthorizedAccessException){return false;}
        }
        void StageVerified(string temp,bool pending,MemoryStream bytes,Diary value)
        {
            bool write=!pending || !Matches(temp,bytes);
            // If a previous swap failed, keep that complete transaction until
            // the very next one has also been flushed and verified.
            string candidate=pending && write ? path+"."+Guid.NewGuid().ToString("N")+".writing" : temp;
            bool clean=false;
            try
            {
                if(write)
                {
                    using(var stream=new FileStream(candidate,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                    {
                        clean=candidate!=temp;
                        bytes.WriteTo(stream);
                        stream.Flush(true);
                    }
                }
                ReadState state;
                var verify=ReadCandidate(candidate,out state,bytes);
                if(verify==null || verify.Pages.Count!=value.Pages.Count || verify.Points!=value.Points ||
                   verify.Through!=value.Through)throw new InvalidDataException("保存校验失败");
                if(candidate!=temp)
                {
                    if(!Regular(temp))throw new IOException();
                    // Preserve foreign or damaged bytes once. Repeated retries
                    // under a lock must not produce unbounded recovery copies.
                    bool own=waitingForCommit!=null && Matches(temp,waitingForCommit,waitingForCommit.Length);
                    File.Replace(candidate,temp,own?null:RescuePath());
                    clean=false;
                }
            }
            finally {if(clean)ReleaseTemporary(candidate);}
        }
        void SaveVerified(Diary value)
        {
            string temp=path+".tmp";
            using(var bytes=new MemoryStream(8192))
            {
                codec.WriteObject(bytes,value);
                if(bytes.Length>MaxSaveBytes)throw new InvalidDataException("存档超出大小限制");
                bool pending=File.Exists(temp);
                if(!pending && AlreadySaved(bytes))return;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                StageVerified(temp,pending,bytes,value);
                try {Commit(temp,UsingBackup);}
                catch {waitingForCommit=bytes.ToArray();throw;}
                waitingForCommit=null;
                lastSize=(int)bytes.Length;
                lastWritten=bytes.Capacity<=65536 ? bytes.GetBuffer() : null;
            }
        }
    }
}
