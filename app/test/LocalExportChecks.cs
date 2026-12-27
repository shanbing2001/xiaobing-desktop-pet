#if VERIFY
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class StudyWindow
    {
        internal string VerifyMonthSave()
        {
            OpenCollection(true);
            Root.Measure(new Size(Root.Width, Root.Height));
            Root.Arrange(new Rect(0, 0, Root.Width, Root.Height));
            Root.UpdateLayout();
            reader.Children.OfType<Button>().Single(b => (string)b.Content == "保存为 PNG")
                .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            return status.ToolTip as string;
        }
    }

    internal sealed partial class LinkWindow
    {
        internal string VerifyExport(string part)
        {
            var button=Body.Children.OfType<Button>().Single(b=>(b.Content as string ?? "").StartsWith(part));
            if(!button.IsEnabled)throw new Exception("Disabled control: "+part);
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            return hint.ToolTip as string ?? hint.Text;
        }
    }

    internal static class LocalExportChecks
    {
        static bool ValidPng(string file, string dir, int width, int height)
        {
            if (Path.GetDirectoryName(file) != dir || !File.Exists(file)) return false;
            using (var stream = File.OpenRead(file))
            {
                var png = new PngBitmapDecoder(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                return png.Frames[0].PixelWidth == width && png.Frames[0].PixelHeight == height;
            }
        }

        internal static void Run(string output, Action<bool,string> test)
        {
            var root=Path.Combine(output,"本地导出 "+Guid.NewGuid().ToString("N").Substring(0,8));
            Directory.CreateDirectory(root);
            LocalExports.TestRoot=root;
            string dir=Path.Combine(root,LocalExports.Relative);
            string store=Path.Combine(root,"小冰的记忆");
            var storage=new Storage(store);
            var desktop=new Desktop(storage);
            var pet=desktop.Buddy;
            var area=new Rect(0,0,1366,768);
            var art=new Sprites();
            var panel=new LinkWindow(desktop,art,pet,area,false,new Point());
            panel.Page(2);
            test(!Directory.Exists(dir),"No pre-created export folder required");
            var first=panel.VerifyExport("导出 JSON");
            test(Path.GetDirectoryName(first)==dir && File.Exists(first),"Local JSON via button");
            var bytes=File.ReadAllBytes(first);
            var next=panel.VerifyExport("导出 JSON");
            test(first!=next && File.Exists(next) && bytes.SequenceEqual(File.ReadAllBytes(first)),"No JSON overwrite");
            test(storage.ImportCopy(first),"Verify JSON roundtrip");
            test(panel.VerifyExport("打开导出目录")==dir,"Open-folder control resolves correct path");

            pet.S95.Milestone=150;pet.S95.PhotoDate="2026-12-26";pet.S95.PhotoTheme=10;
            panel.Page(10);
            string portrait=panel.VerifyExport("保存 150");
            test(ValidPng(portrait,dir,720,860) && portrait.Contains("150点纪念照"),"Milestone export");
            string portrait2=panel.VerifyExport("保存 150");
            test(portrait2!=portrait && File.Exists(portrait) && ValidPng(portrait2,dir,720,860),"No photo overwrite");

            pet.S100.Letter="2026-12-20";pet.S100.Album="2026-12-21";
            pet.S100.GraduatePhoto="2026-12-22";pet.S100.NewBest="2026-12-23";
            panel.Page(14);
            foreach(string label in new[]{"第七天的信","成长纪念册","毕业照","实验纪念卡"})
            {
                string photo=panel.VerifyExport(label);
                test(ValidPng(photo,dir,860,1020) && photo.Contains(label),"Souvenir: "+label);
            }
            var diary=new Diary();diary.Visit(DateTime.Today);diary.Page.Head=3;
            var monthPet=new Companion(diary,delegate{});monthPet.LocalTime(DateTime.Now,0);
            var mail=new StudyWindow(art,monthPet,area,2);
            string month=mail.VerifyMonthSave();
            test(ValidPng(month,dir,1323,1083) && month.Contains("月度纪念卡"),"Month card");
            mail.Close();
            test(Directory.GetFiles(dir).Length==9,"Only expected files");

            byte[] sample=File.ReadAllBytes(month);
            var badName=LocalExports.Picture(@"..\..\C:\other/..:a?b*.",s=>s.Write(sample,0,sample.Length));
            test(ValidPng(badName,dir,1323,1083) && !Path.GetFileName(badName).Contains(".."),"No filename traversal");
            bool rejected=false;
            try{LocalExports.Picture("test",s=>{s.WriteByte(1);throw new IOException();});}
            catch(IOException){rejected=true;}
            test(rejected && Directory.GetFiles(dir).Length==10,"Failed output leaves no partial file");

            // Keep test samples and simulate the user moving the directory away.
            Directory.Move(dir,Path.Combine(store,"原导出样本"));
            panel.Page(2);
            test(File.Exists(panel.VerifyExport("导出 JSON")),"Recreate missing folder");
            Directory.Move(dir,Path.Combine(store,"新导出样本"));
            File.WriteAllText(dir,"do not replace");
            test(panel.VerifyExport("导出 JSON")==LocalExports.Failure && File.ReadAllText(dir)=="do not replace",
                "Occupied directory yields a visible warning and no fallback");
            panel.Close();desktop.Close();

            string session=Environment.GetEnvironmentVariable("FOX_LOCAL_LINK_TEST");
            if(!String.IsNullOrEmpty(session) && session.Length==12 && session.All(Uri.IsHexDigit))
            foreach(string linkCase in new[]{"memory","exports"})
            {
                var junction=Path.Combine(output,"export-junction-"+session,linkCase);
                test(Directory.Exists(junction),"Junction test setup "+linkCase);
                LocalExports.TestRoot=junction;
                bool stopped=false;
                try{LocalExports.Picture("test",s=>s.WriteByte(1));}
                catch(IOException){stopped=true;}
                test(stopped,"Reject directory links at "+linkCase);
            }
            LocalExports.TestRoot=null;
            Console.WriteLine("All four export controls, uniqueness, missing folder, blocked writes and failed writes checked.");
        }
    }
}
#endif
