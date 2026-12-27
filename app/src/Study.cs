using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Xiaobing
{
    // No filenames or incoming text in the save. Only deliberately entered
    // titles and their UTC deadlines survive a restart.
    public sealed class StudyEntry
    {
        public string Name;
        public long Due;
        public bool Done, Pending;
        internal bool Timer { get { return Due>0; } }
        internal string TimeLeft(DateTime utc)
        {
            if(!Timer)return Done?"已完成":"待办";
            if(Done || Due<=utc.Ticks)return "时间到";
            long n=(Due-utc.Ticks+TimeSpan.TicksPerSecond-1)/TimeSpan.TicksPerSecond;
            return (n/3600).ToString("00")+":"+(n/60%60).ToString("00")+":"+(n%60).ToString("00");
        }
    }
    public sealed class StudyState
    {
        internal const int Limit=48;
        public List<StudyEntry> Items=new List<StudyEntry>();
        public int Stars;
        internal static string Clean(string raw)
        {
            var s=new StringBuilder();
            if(raw!=null)foreach(char c in raw)
            {
                if(s.Length>=36)break;
                if(!char.IsControl(c) && CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.Format)s.Append(c);
            }
            if(s.Length>0 && char.IsHighSurrogate(s[s.Length-1]))s.Length--;
            return s.ToString().Trim();
        }
        internal void Check()
        {
            if(Items==null)Items=new List<StudyEntry>();
            Items.RemoveAll(item=>item==null || item.Due<0 || item.Due>DateTime.MaxValue.Ticks || Clean(item.Name).Length==0);
            foreach(var item in Items)
            {
                item.Name=Clean(item.Name);
                if(!item.Timer || !item.Done)item.Pending=false;
            }
            Stars=Math.Max(0,Math.Min(Stars,999999));
        }
    }
    public sealed partial class Diary
    {
        StudyState study;
        public StudyState Study
        {
            get {return study??(study=new StudyState());}
            set {study=value??new StudyState();study.Check();}
        }
    }
    // One user-selected existing ordinary local .txt per session. Ignore the
    // existing contents and wait for a stable write. Parse a tiny closed set of
    // signals only. No launch, evaluation, directory scan, network or log access.
    internal sealed class StudySignal
    {
        internal string FileName {get;private set;}
        internal string Status {get;private set;}
        internal bool Active {get{return FileName!=null;}}
        internal int Received {get;private set;}
        internal int Pending;
        long observed,candidate,checkAt;
        int candidateSize;
        static bool Local(string s)
        {
            if(String.IsNullOrWhiteSpace(s) || s.Length<7 || s.Length>=260 ||
               !Char.IsLetter(s[0]) || s[1]!=':' || s[2]!='\\' || s.IndexOf(':',2)>=0 ||
               !s.EndsWith(".txt",StringComparison.OrdinalIgnoreCase) ||
               !String.Equals(Path.GetFullPath(s),s,StringComparison.OrdinalIgnoreCase))return false;
            var drive=new DriveInfo(s.Substring(0,3));
            if(drive.DriveType!=DriveType.Fixed)return false;
            string name=Path.GetFileName(s).Split('.')[0].TrimEnd().ToUpperInvariant();
            if(name=="NUL" || name=="AUX" || name=="CON" || name=="PRN" ||
               (name.Length==4 && (name.StartsWith("COM") || name.StartsWith("LPT"))))return false;
            int pos=2;
            while((pos=s.IndexOf('\\',pos+1))>=0)
                if((File.GetAttributes(s.Substring(0,pos))&FileAttributes.ReparsePoint)!=0)return false;
            return (File.GetAttributes(s)&(FileAttributes.ReparsePoint|FileAttributes.Directory|FileAttributes.Offline|FileAttributes.Device))==0;
        }
        internal bool Enable(string path)
        {
            Disable();
            try
            {
                if(!Local(path))return false;
                var file=new FileInfo(path);
                if(!file.Exists || file.Length>64)return false;
                observed=file.LastWriteTimeUtc.Ticks;FileName=path;
                Status="已启用，等下一次写入";return true;
            }
            catch(Exception){return false;}
        }
        internal void Disable()
        {
            FileName=null;Status="未启用";Pending=Received=0;checkAt=observed=candidate=0;
        }
        internal void Poll(long t)
        {
            if(!Active || t<checkAt)return;
            checkAt=t+2000;
            try
            {
                if(!Local(FileName)){Disable();Status="文件位置已变更，已停用";return;}
                var f=new FileInfo(FileName);
                long stamp=f.LastWriteTimeUtc.Ticks;
                if(stamp==observed)return;
                if(f.Length>64){Status="写入超过 64 字节，已忽略";observed=stamp;return;}
                if(candidate!=stamp || candidateSize!=f.Length)
                {candidate=stamp;candidateSize=(int)f.Length;Status="正在确认写入";return;}
                var bytes=new byte[65];
                int size;
                using(var stream=new FileStream(FileName,FileMode.Open,FileAccess.Read,FileShare.Read))
                {
                    size=stream.Read(bytes,0,bytes.Length);
                    if(size!=candidateSize || size!=stream.Length)return;
                }
                string state=Encoding.UTF8.GetString(bytes,0,size).TrimStart('\uFEFF').Trim();
                observed=stamp;candidate=0;
                if(state!="DONE" && state!="FAILED"){Status="未识别信号，等待下次写入";return;}
                Received=Pending=state=="DONE"?1:2;
                Status=state=="DONE"?"已收到完成通知":"实验未成功，请检查日志";
            }
            catch(IOException){Status="等待文件可读";}
            catch(Exception){Disable();Status="文件无法访问，已停用";}
        }
    }

    internal sealed partial class Companion
    {
        internal readonly StudySignal Signal=new StudySignal();
        bool cheerPending,letterPending;
        internal bool AddStudy(string name,int minutes,DateTime utc)
        {
            var state=Book.Study;
            string cleaned=StudyState.Clean(name);
            if(cleaned.Length==0 || state.Items.Count>=StudyState.Limit || minutes<0 || minutes>1440)return false;
            state.Items.Insert(0,new StudyEntry{Name=cleaned,Due=minutes==0?0:utc.AddMinutes(minutes).Ticks});
            Save();return true;
        }
        internal bool FinishStudy(StudyEntry item)
        {
            var state=Book.Study;
            if(item==null || !state.Items.Contains(item) || item.Done || item.Timer)return false;
            item.Done=true;
            state.Stars=Math.Min(999999,state.Stars+1);
            Book.Page.Cheers++;
            cheerPending=true;Save();return true;
        }
        internal bool RemoveStudy(StudyEntry item)
        {
            if(!Book.Study.Items.Remove(item))return false;
            Save();return true;
        }
        internal void PostMail(){if(!Book.Bond.Paused)letterPending=true;}
        internal void StudyTick(long t,DateTime utc,bool away)
        {
            bool changedTimers=false;
            int count=0;
            StudyEntry next=null;
            foreach(var row in Book.Study.Items)
            {
                if(row.Timer && !row.Done && row.Due<=utc.Ticks)
                {
                    row.Done=row.Pending=true;changedTimers=true;
                    Book.Page.Timers++;
                }
                if(row.Pending){next=row;count++;}
            }
            Signal.Poll(t);
            if(Book.Bond.Paused)letterPending=false;
            bool ready=!away && !Busy && !Stroking && !Running && !OnTrip && t>=until &&
                !(Book.AlarmUtc!=0 && Book.AlarmUtc<=utc.Ticks) && !(FocusEnd!=0 && FocusEnd<=t);
            if(ready && next!=null)
            {
                var title=new StringInfo(next.Name);
                string label=title.SubstringByTextElements(0,Math.Min(8,title.LengthInTextElements));
                foreach(var row in Book.Study.Items)row.Pending=false;
                if(!Asleep)Begin(Move.Paw,t);
                Say(count>1?count+" 个计时到啦，看小书桌":"「"+label+"」时间到啦",t,12500,true);
                changedTimers=true;
            }
            else if(ready && Signal.Pending!=0)
            {
                bool ok=Signal.Pending==1;
                if(!Asleep)Begin(ok?Move.Applaud:Move.Paw,t);
                Say(ok?"实验完成啦，给你鼓鼓掌":"实验未成功，请检查日志",t,12500,true);
                Signal.Pending=0;
            }
            else if(ready && cheerPending)
            {
                Begin(Move.Applaud,t);Contact(t);Feel("开心",t,15000);
                Say("完成啦！送你第 "+Book.Study.Stars+" 颗星",t,3800,true);cheerPending=false;
            }
            else if(ready && letterPending && !Asleep && !Working && FocusEnd==0)
            {
                Begin(Move.Postcard,t);Contact(t);Say("这封信，给最熟悉的你",t,3600,false);letterPending=false;
            }
            if(changedTimers)Save();
        }
    }
}
