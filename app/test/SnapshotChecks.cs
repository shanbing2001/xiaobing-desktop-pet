using System;
using System.IO;
using System.Collections.Generic;

namespace Xiaobing
{
    internal static class SnapshotChecks
    {
        static string Match(string[] files,string suffix)
        {
            foreach(string f in files)if(f.EndsWith(suffix,StringComparison.Ordinal))return f;
            return "";
        }
        static int Count(string[] files,string suffix)
        {
            int count=0;
            foreach(string f in files)if(f.EndsWith(suffix,StringComparison.Ordinal))count++;
            return count;
        }
        internal static void Run(string output,Action<bool,string> test)
        {
            string root=Path.Combine(output,"snapshots-"+Guid.NewGuid().ToString("N"));
            string main=Path.Combine(root,"陪伴.json"),folder=Path.Combine(root,"存档备份");
            var io=new Storage(root);
            var day=DateTime.Today.AddDays(-25);
            var d=io.Open(day);
            test(!io.Error && !io.BackupFailed && io.Backups().Length==1,"daily on initial save");
            string initial=io.Backups()[0];
            d.Points=53;d.House.Stage=1;d.House.Watered=d.Through;io.Save(d);
            d=new Storage(root).Open(day);
            test(io.Backups().Length==1 && io.Backups()[0]==initial && d.Points==53,"daily not overwritten on same day");
            test(io.BackupNow(d),"manual snapshot");
            string first=Match(io.Backups(),"_手动.json");
            test(first!="" && File.Exists(Path.Combine(folder,first)),"manual in private folder");
            string ignored=Path.Combine(folder,"个人记录.json");
            File.WriteAllText(ignored,"untouched");
            string album=Path.Combine(root,"家园相册");Directory.CreateDirectory(album);
            string photo=Path.Combine(album,"小冰-测试.png");File.WriteAllText(photo,"untouched");
            for(int k=1;k<=25;k++)
            {
                d.Visit(day.AddDays(k));d.Points++;io.Save(d);
            }
            var names=io.Backups();
            test(!io.Error && !io.BackupFailed && Count(names,"_每日.json")==14 && names.Length==15,"14 daily archives");
            test(!File.Exists(Path.Combine(folder,initial)) && File.Exists(ignored) && File.Exists(Path.Combine(folder,first)),"retention scoped");
            for(int i=1;i<names.Length;i++)test(string.CompareOrdinal(names[i-1],names[i])>0,"newest first");
            string old=File.ReadAllText(main);
            test(!io.Restore("..\\陪伴.json",DateTime.Now) && io.BackupFailed && File.ReadAllText(main)==old,"path rejected");
            test(!io.Restore("个人记录.json",DateTime.Now) && File.ReadAllText(main)==old,"foreign file ignored");
            string broken=Path.Combine(folder,"2021-12-03_03-00-00-007_每日.json");
            File.WriteAllText(broken,"{\"Version\":6,");
            test(!io.Restore(Path.GetFileName(broken),DateTime.Now) && io.BackupFailed && File.ReadAllText(main)==old,"damaged snapshot rejected");
            test(!io.BackupNow(new Diary()) && File.ReadAllText(main)==old,"empty manual snapshot rejected");
            d.House.Stage=4;io.Save(d);old=File.ReadAllText(main);
            test(io.Restore(first,DateTime.Now) && !io.BackupFailed,"restore selected manual");
            test(File.ReadAllText(main+".bak")==old,"undo file preserved");
            string justRestored=File.ReadAllText(main);
            io.Save(d);
            test(File.ReadAllText(main)==justRestored,"late callback before re-open cannot overwrite restored save");
            string safe=Match(io.Backups(),"_恢复前.json");
            test(safe!="","pre-restore safety backup exists");
            var read=io.Open(DateTime.Today);
            io.Save(d);
            test(File.ReadAllText(main)==justRestored,"outgoing host cannot overwrite new active diary");
            test(read.Points==53 && read.House.Stage==1 && read.Through==Diary.Stamp(DateTime.Now),"restore includes plant and today");
            read.Points=54;io.Save(read);
            test(new Storage(root).Open(DateTime.Today).Points==54,"restored host may save as normal");
            test(io.Restore(safe,DateTime.Now),"undo restore");
            read=new Storage(root).Open(DateTime.Today);
            test(read.Points==78 && read.House.Stage==4,"undo restores previous progress");
            for(int i=0;i<6;i++)test(io.Restore(first,DateTime.Now),"repeat restore");
            test(Count(io.Backups(),"_恢复前.json")==5 && File.Exists(Path.Combine(folder,first)),"safety retention");
            test(File.ReadAllText(photo)=="untouched" && File.ReadAllText(ignored)=="untouched","unrelated files preserved");
            File.WriteAllText(main,"bad save");File.WriteAllText(main+".bak","bad fallback");
            var repair=new Storage(root);
            var empty=repair.Open(DateTime.Today);
            test(repair.ReadOnly && !repair.BackupNow(empty),"do not archive fallback defaults");
            test(repair.Restore(first,DateTime.Now) && !repair.ReadOnly && !repair.Error,"recover both corrupt files");
            var raw=Directory.GetFiles(folder,"*.raw");
            test(raw.Length==1 && File.ReadAllText(raw[0])=="bad save" && File.ReadAllText(main+".bak")=="bad fallback","damaged originals retained");
            test(new Storage(root).Open(DateTime.Today).Points==53,"recover active progress");
            test(Directory.GetFiles(folder,"*.tmp").Length==0 && Directory.GetFiles(root,"*.restore").Length==0,"no staging files");
            string blocked=Path.Combine(output,"blocked-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(blocked);File.WriteAllText(Path.Combine(blocked,"存档备份"),"not a directory");
            var noFolder=new Storage(blocked);var live=noFolder.Open(DateTime.Today);
            live.Points=92;noFolder.Save(live);
            test(noFolder.BackupFailed && !noFolder.Error && new Storage(blocked).Open(DateTime.Today).Points==92,"archive failure independent of primary save");
            Console.WriteLine("Daily, manual and undo snapshots, recovery, retention and invalid files passed.");
        }
    }
}
