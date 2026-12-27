using System;
using System.IO;
using System.Runtime.Serialization.Json;

namespace Xiaobing
{
    // Uses only newly generated diaries in a private test directory.
    internal static class Save1053Checks
    {
        static readonly DateTime Day=new DateTime(2026,12,25);
        static string FileName(string root){return Path.Combine(root,"陪伴.json");}
        static string Scenario(string output,string name)
        {
            var root=Path.Combine(output,name);
            var io=new Storage(root);
            var book=io.Open(Day);
            book.Points=50;
            book.Dawn.Notes="第一版";
            io.Save(book);
            book.Points=100;
            book.Dawn.Notes="新便签";
            book.Page.BloomWishes=3;
            io.Save(book);
            if(io.Error)throw new IOException("Cannot prepare "+name);
            return root;
        }
        static void Put(string file,Diary book)
        {
            using(var stream=File.Create(file))new DataContractJsonSerializer(typeof(Diary)).WriteObject(stream,book);
            File.SetLastWriteTimeUtc(file,DateTime.UtcNow.AddMinutes(2));
        }
        static void Locked(string root,Action<bool,string> test)
        {
            string file=FileName(root);
            string before=File.ReadAllText(file);
            var io=new Storage(root);
            Diary fallback;
            using(File.Open(file,FileMode.Open,FileAccess.Read,FileShare.None))
            {
                fallback=io.Open(Day);
                test(io.ReadOnly && io.Error && fallback.Points==50,"inaccessible main cannot be replaced by fallback");
                test(!File.Exists(file+".tmp") && !io.BackupNow(fallback),"no writes using locked fallback");
            }
            fallback.Points+=2;
            io.Save(fallback);
            test(File.ReadAllText(file)==before,"no late write after transient lock");
            var current=io.Open(Day);
            test(!io.ReadOnly && !io.Error && current.Points==100 && current.Dawn.Notes=="新便签","reopened after lock");
            current.Points++;
            io.Save(current);
            test(new Storage(root).Open(Day).Points==101,"writes resume after recovery");
            current.Points=124;
            using(File.Open(file,FileMode.Open,FileAccess.Read,FileShare.None))
            {
                io.Save(current);
                test(io.Error && File.Exists(file+".tmp"),"a mid-session lock cannot block durable staging");
                for(int i=0;i<8;i++){current.Points++;io.Save(current);}
                test(Directory.GetFiles(root,"*.raw",SearchOption.AllDirectories).Length==0 &&
                    Directory.GetFiles(root,"*.writing").Length==0,"repeated locks do not accumulate recovery files");
                string staged=File.ReadAllText(file+".tmp");
                using(File.Open(file+".tmp",FileMode.Open,FileAccess.Read,FileShare.Read))
                {
                    current.Points++;io.Save(current);
                    test(io.Error,"a failed replacement surfaces an error");
                }
                test(File.ReadAllText(file+".tmp")==staged && Directory.GetFiles(root,"*.writing").Length==0,
                    "a failed replacement keeps the last durable pending transaction");
            }
            test(new Storage(root).Open(Day).Points==132 && !File.Exists(file+".tmp"),"pending change survives lock and restart");
        }
        static void Pending(string root,Action<bool,string> test)
        {
            string file=FileName(root);
            string temp=file+".tmp";
            string original=File.ReadAllText(file);
            var io=new Storage(root);
            var draft=io.Open(Day);
            draft.Points=20;
            Put(temp,draft);
            test(new Storage(root).Open(Day).Points==100 && File.ReadAllText(file)==original,"later clock cannot lower points");
            draft.Points=120;
            draft.Page.BloomWishes=0;
            Put(temp,draft);
            test(io.Open(Day).Points==100 && io.Open(Day).Page.BloomWishes==3,"daily progress cannot roll back");
            draft.Page.BloomWishes=3;
            Put(temp,draft);
            File.SetLastWriteTimeUtc(temp,File.GetLastWriteTimeUtc(file).AddMinutes(-1));
            test(new Storage(root).Open(Day).Points==100,"stale partial transaction rejected");
            File.SetLastWriteTimeUtc(temp,File.GetLastWriteTimeUtc(file));
            var recovered=io.Open(Day);
            test(recovered.Points==120 && !File.Exists(temp) && File.ReadAllText(file+".bak")==original,
                "same timestamp with more progress recovers transaction");
            Put(temp,recovered);
            test(new Storage(root).Open(Day).Points==120 && !File.Exists(temp),"newer identical transaction still promoted");
            draft.Points=130;
            Put(temp,draft);
            using(File.Open(file,FileMode.Open,FileAccess.Read,FileShare.Read))
            {
                var visible=io.Open(Day);
                test(io.Error && io.ReadOnly && visible.Points==130,"locked swap shows newest complete progress read-only");
                io.Save(visible);
                test(File.Exists(temp),"blocked promotion retained until restart");
            }
            test(io.Open(Day).Points==130 && !io.ReadOnly && !File.Exists(temp),"deferred commit retried");
            draft.Visit(Day.AddDays(2));
            draft.Points=152;
            draft.Pages.RemoveAt(0);
            Put(temp,draft);
            test(io.Open(Day).Points==130,"a draft cannot replace earlier journal pages");
            File.WriteAllText(temp,"{");
            test(io.Open(Day).Points==130,"malformed transaction ignored");
        }
        static void Backup(string root,Action<bool,string> test)
        {
            string file=FileName(root);
            string temp=file+".tmp";
            string backup=File.ReadAllText(file+".bak");
            var other=new Diary();
            other.Visit(Day.AddDays(-2));other.Visit(Day);
            other.Points=300;
            Put(temp,other);
            File.WriteAllText(file,"corrupt");
            var io=new Storage(root);
            var book=io.Open(Day);
            test(!io.Error && book.Points==50 && book.Met==Diary.Stamp(Day),"validate draft lineage against backup");
            test(File.ReadAllText(file+".bak")==backup && !File.Exists(temp),"known-good backup preserved");
            bool corrupt=false,otherPreserved=false;
            foreach(string raw in Directory.GetFiles(Path.Combine(root,"存档备份"),"*.raw"))
            {
                string value=File.ReadAllText(raw);
                if(value=="corrupt")corrupt=true;
                if(value.Contains(Diary.Stamp(Day.AddDays(-2))))otherPreserved=true;
            }
            test(corrupt && otherPreserved,"original bytes of damaged file and foreign draft retained");
            var different=io.Open(Day);
            different.Points=20;Put(temp,different);
            File.Delete(file);
            test(io.Open(Day).Points==50,"missing primary uses known backup before regressed draft");
            var crash=io.Open(Day);
            crash.Points=89;Put(temp,crash);
            File.WriteAllText(file,"bad primary");
            test(io.Open(Day).Points==89 && !File.Exists(temp) && File.ReadAllText(file+".bak")==backup,
                "valid progress recovers even if main is damaged");
        }
        static void Restore(string root,Action<bool,string> test)
        {
            string file=FileName(root);
            var io=new Storage(root);
            string daily=io.Backups()[0];
            var book=io.Open(Day);
            book.Points=500;
            Put(file+".tmp",book);
            string pending=File.ReadAllText(file+".tmp");
            using(File.Open(file,FileMode.Open,FileAccess.Read,FileShare.Read))
                test(!io.Restore(daily,Day),"cannot commit restore over a locked primary");
            test(File.ReadAllText(file+".tmp")==pending,"failed restore keeps previous transaction recoverable");
            test(io.Restore(daily,Day),"restore while future-dated transaction exists");
            var read=io.Open(Day);
            test(read.Points==0 && !File.Exists(file+".tmp"),"restore is not undone by abandoned transaction");
            io.Save(book);
            test(new Storage(root).Open(Day).Points==0,"late host still cannot overwrite restore");
        }
        static void Invalid(string root,Action<bool,string> test)
        {
            string file=FileName(root);
            var io=new Storage(root);
            var book=io.Open(Day);
            book.Version=7;Put(file,book);
            var data=File.ReadAllText(file);
            var display=io.Open(Day);
            io.Save(display);
            test(io.ReadOnly && io.Error && File.ReadAllText(file)==data,"newer save version cannot be silently downgraded");
            book.Version=6;
            book.Page.Date="2026-12-06";Put(file,book);
            test(io.Open(Day).Points==50 && !io.Error,"wrong dates trigger backup recovery");
            book.Page.Date=book.Through;
            book.Visit(Day.AddDays(1));
            book.Page.Date=book.Pages[0].Date;book.Page.Day=book.Pages[0].Day;
            io.Save(book);
            test(io.Error && new Storage(root).Open(Day).Points==50,"invalid in-memory pages cannot damage the primary");
        }
        static void Migration(string root,Action<bool,string> test)
        {
            Directory.CreateDirectory(root);
            string file=FileName(root);
            string version2="{\"Version\":2,\"Met\":\"2025-01-05\",\"Through\":\"2025-01-05\",\"PresentedDay\":1,"+
                "\"Celebrated\":2,\"Points\":30,\"Explore\":true,\"SizeIndex\":0,\"Talk\":true,\"Follow\":true}";
            File.WriteAllText(file,version2);
            var io=new Storage(root);
            var old=io.Open(Day);
            test(old.Migrated && old.Pages.Count==1 && old.Page.Day==old.Days && old.Points==30 &&
                !io.Error && File.ReadAllText(file+".bak")==version2,"v2 receives a first page without invented history");
            test(!io.Open(Day).Migrated && !io.Error,"upgraded book reopens as v6");
            for(int v=3;v<=6;v++)
            {
                var diary=new Diary{Version=v,Points=41};
                diary.Visit(Day.AddDays(-7));diary.Page.Head=5;diary.Visit(Day);
                Put(file,diary);
                var loaded=io.Open(Day);
                test(loaded.Version==6 && !io.Error && loaded.Points==41 && loaded.Pages.Count==2 &&
                    loaded.Pages[0].Head==5 && loaded.Page.Day==8,"legacy sparse diary v"+v);
            }
        }
        static void BlockedArchive(string root,Action<bool,string> test)
        {
            Directory.CreateDirectory(root);
            string file=FileName(root);
            File.WriteAllText(Path.Combine(root,"存档备份"),"not a directory");
            var io=new Storage(root);var book=io.Open(Day);
            book.Points=77;
            File.WriteAllText(file+".tmp","partial");
            io.Save(book);
            test(!io.Error && io.BackupFailed && io.Open(Day).Points==77,"blocked archive does not prevent replacing bad draft");
            var rescued=Directory.GetFiles(root,"*.raw");
            test(rescued.Length==1 && File.ReadAllText(rescued[0])=="partial","stale draft preserved outside unavailable archive");
        }
        static void Duplicate(string root,Action<bool,string> test)
        {
            var io=new Storage(root);
            var book=io.Open(Day);
            string file=FileName(root),bak=file+".bak";
            io.Save(book);
            test(File.ReadAllText(file)==File.ReadAllText(bak),"refresh fallback from unchanged progress once");
            DateTime marker=DateTime.UtcNow.AddHours(-4);
            File.SetLastWriteTimeUtc(file,marker);
            File.SetLastWriteTimeUtc(bak,marker);
            DateTime prior=File.GetLastWriteTimeUtc(file),oldBak=File.GetLastWriteTimeUtc(bak);
            for(int i=0;i<30;i++)io.Save(book);
            test(!io.Error && File.GetLastWriteTimeUtc(file)==prior && File.GetLastWriteTimeUtc(bak)==oldBak,
                "30 duplicate saves make no writes to either file");
            book.Dawn.Notes="只改便签";
            book.Page.BloomWishes=7;
            io.Save(book);
            var roundtrip=io.Open(Day);
            test(roundtrip.Dawn.Notes=="只改便签" && roundtrip.Page.BloomWishes==7 && roundtrip.Points==100,
                 "preferences and daily changes survive without a point change");
            io.Save(roundtrip);
            File.WriteAllText(bak,"bad backup");
            io.Save(roundtrip);
            test(File.ReadAllText(bak)==File.ReadAllText(file),"unchanged book still repairs bad backup");
            File.Delete(file);
            io.Save(roundtrip);
            test(File.Exists(file) && io.Open(Day).Dawn.Notes=="只改便签","unchanged book still repairs deleted primary");
            roundtrip.Dawn.Notes="换个便签";
            io.Save(roundtrip);
            test(!io.Error && io.Open(Day).Dawn.Notes=="换个便签","same byte length is not evidence of identical settings");
        }
        internal static void Run(string output,Action<bool,string> test)
        {
            string root=Path.Combine(output,"save1053-"+Guid.NewGuid().ToString("N"));
            Locked(Scenario(root,"locked"),test);
            Pending(Scenario(root,"pending"),test);
            Backup(Scenario(root,"backup"),test);
            Restore(Scenario(root,"restore"),test);
            Invalid(Scenario(root,"format"),test);
            Duplicate(Scenario(root,"identical"),test);
            Migration(Path.Combine(root,"migration"),test);
            BlockedArchive(Path.Combine(root,"blocked"),test);
            Console.WriteLine("Save 10.5.3: locks, interrupted transactions, diary continuity, backups, restore and duplicate writes passed.");
        }
    }
}
