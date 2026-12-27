using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Xiaobing
{
    internal sealed partial class Storage
    {
        const string FilenameFormat="yyyy-MM-dd_HH-mm-ss-fff";
        const int StampLength=23;
        const string Daily="每日", Manual="手动", Before="恢复前";
        string archivedDate;
        DateTime retryAfter;
        string archiveMessage="";
        internal bool BackupFailed {get; private set;}
        internal string BackupMessage {get{return archiveMessage;}}
        string Folder {get{return Path.Combine(Path.GetDirectoryName(path),"存档备份");}}

        bool Result(bool success,string message)
        {
            BackupFailed=!success;
            archiveMessage=message;
            return success;
        }
        static bool Regular(string file)
        {
            return (File.GetAttributes(file)&FileAttributes.ReparsePoint)==0;
        }
        static bool ManagedName(string name)
        {
            if(string.IsNullOrEmpty(name) || name.Length<=StampLength ||
                (name.Substring(StampLength)!="_"+Daily+".json" &&
                 name.Substring(StampLength)!="_"+Manual+".json" &&
                 name.Substring(StampLength)!="_"+Before+".json"))return false;
            DateTime when;
            return DateTime.TryParseExact(name.Substring(0,StampLength),FilenameFormat,
                CultureInfo.InvariantCulture,DateTimeStyles.None,out when);
        }
        // Names and paths are deliberately constrained to this save's archive.
        // Unrelated user files, photos and manually created snapshots are never pruned.
        List<string> Names()
        {
            var names=new List<string>();
            if(!Directory.Exists(Folder))return names;
            if(!Regular(Folder))throw new IOException();
            foreach(string file in Directory.EnumerateFiles(Folder,"*.json",SearchOption.TopDirectoryOnly))
            {
                var name=Path.GetFileName(file);
                if(ManagedName(name) && Regular(file))names.Add(name);
            }
            names.Sort(StringComparer.Ordinal);
            names.Reverse();
            return names;
        }
        internal string[] Backups()
        {
            try {return Names().ToArray();}
            catch(Exception){Result(false,"备份列表暂时无法读取，请检查文件夹权限。");return new string[0];}
        }
        Diary Validated(string source)
        {
            ReadState state;
            var d=ReadCandidate(source,out state);
            return d!=null && d.Pages.Count!=0 ? d : null;
        }
        void WriteVerified(string file,Diary d)
        {
            d.Check();
            using(var stream=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            {
                codec.WriteObject(stream,d);stream.Flush(true);
            }
            if(Validated(file)==null)throw new InvalidDataException();
        }
        static void ReleaseTemporary(string temp)
        {
            try {if(File.Exists(temp))File.Delete(temp);}catch(IOException){}catch(UnauthorizedAccessException){}
        }
        string NewFile(DateTime local,string label)
        {
            Directory.CreateDirectory(Folder);
            if(!Regular(Folder))throw new IOException();
            for(int i=0;i<1000;i++)
            {
                string name=local.AddMilliseconds(i).ToString(FilenameFormat,CultureInfo.InvariantCulture)+"_"+label+".json";
                string file=Path.Combine(Folder,name);
                if(!File.Exists(file))return file;
            }
            throw new IOException();
        }
        void Publish(Diary d,DateTime local,string label)
        {
            string target=NewFile(local,label);
            string temp=target+"."+Guid.NewGuid().ToString("N")+".tmp";
            try
            {
                WriteVerified(temp,d);
                File.Move(temp,target);
            }
            finally {ReleaseTemporary(temp);}
        }
        void Trim(string label,int count)
        {
            foreach(string name in Names())
            {
                if(!name.EndsWith("_"+label+".json",StringComparison.Ordinal))continue;
                if(--count<0)File.Delete(Path.Combine(Folder,name));
            }
        }
        void DailyBackup(Diary value)
        {
            if(ReadOnly || archivedDate==value.Through || DateTime.UtcNow<retryAfter)return;
            try
            {
                string stamp=value.Through;
                foreach(var name in Names())
                {
                    if(name.StartsWith(stamp+"_",StringComparison.Ordinal) &&
                       name.EndsWith("_"+Daily+".json",StringComparison.Ordinal) &&
                       Validated(Path.Combine(Folder,name))!=null)
                    {
                        archivedDate=stamp;Result(true,"今天的自动备份已保存。");return;
                    }
                }
                var when=DateTime.ParseExact(stamp,"yyyy-MM-dd",CultureInfo.InvariantCulture).Add(DateTime.Now.TimeOfDay);
                Publish(value,when,Daily);
                archivedDate=stamp;
                Result(true,"今天的自动备份已保存。");
                try {Trim(Daily,14);}catch(Exception){Result(false,"已备份，较早的自动备份暂未清理。");}
            }
            catch(Exception)
            {
                retryAfter=DateTime.UtcNow.AddMinutes(1);
                Result(false,"自动备份失败，请检查可用空间和文件夹权限。");
            }
        }
        internal bool BackupNow(Diary d)
        {
            if(restored && !object.ReferenceEquals(activeDiary,d))return Result(false,"请在恢复后的窗口创建备份。");
            if(ReadOnly)return Result(false,"存档处于只读保护，暂时无法创建备份。");
            try
            {
                Publish(d,DateTime.Now,Manual);
                return Result(true,"手动备份已保存。");
            }
            catch(Exception){return Result(false,"备份失败，请检查可用空间和文件夹权限。");}
        }
        internal bool Restore(string name,DateTime local)
        {
            string temp=path+"."+Guid.NewGuid().ToString("N")+".restore";
            try
            {
                if(!ManagedName(name) || !Names().Contains(name))
                    return Result(false,"找不到选中的备份，原存档未变动。");
                var selected=Validated(Path.Combine(Folder,name));
                if(selected==null)return Result(false,"备份内容不完整，原存档未变动。");
                selected.Visit(local);
                WriteVerified(temp,selected);
                ReadState state;
                var current=ReadCandidate(path,out state);
                if(state==ReadState.Unavailable)return Result(false,"原存档暂时无法读取，请检查文件占用和版本。");
                if(current!=null)Publish(current,local,Before);
                // Explicit restore supersedes pending work, even if the clock
                // moved backwards since the previous interrupted session.
                string pending=PreservePending();
                try {Commit(temp,state==ReadState.Damaged);}
                catch
                {
                    if(pending!=null && !File.Exists(path+".tmp"))File.Move(pending,path+".tmp");
                    throw;
                }
                activeDiary=null;
                restored=true;
                ReadOnly=Error=UsingBackup=false;
                archivedDate=null;
                Result(true,"已恢复备份，照片仍在原来的相册里。");
                try {Trim(Before,5);}catch(Exception){archiveMessage="已恢复，较早的安全备份暂未清理。";}
                return true;
            }
            catch(Exception){return Result(false,"无法完成恢复，请检查存档、剩余空间和文件夹权限。");}
            finally {ReleaseTemporary(temp);}
        }
    }
}
