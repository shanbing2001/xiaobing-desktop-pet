#if VERIFY
using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class SavePageChecks
    {
        static void Snapshot(FrameworkElement root,string dest,int scale)
        {
            root.Measure(new Size(root.Width, root.Height));
            root.Arrange(new Rect(0,0,root.Width,root.Height));
            root.UpdateLayout();
            var img=new RenderTargetBitmap((int)Math.Ceiling(root.Width*scale*.01),(int)Math.Ceiling(root.Height*scale*.01),
                96*scale*.01,96*scale*.01,PixelFormats.Pbgra32);
            img.Render(root);
            var png=new PngBitmapEncoder();
            png.Frames.Add(BitmapFrame.Create(img));
            using(var output=File.Create(dest))png.Save(output);
        }

        static string Label(LinkWindow page,string name)
        {
            return page.Body.Children.OfType<TextBlock>().Single(t=>t.Name==name).Text;
        }

        static Button Find(LinkWindow page,string text)
        {
            return page.Body.Children.OfType<Button>().Single(b=>b.Content as string==text);
        }

        internal static void Run(string output,Action<bool,string> test)
        {
            string root=Path.Combine(output,"store-status-"+Guid.NewGuid().ToString("N"));
            var store=new Storage(root);
            var desktop=new Desktop(store);
            desktop.Buddy.Book.Points=168;
            desktop.Buddy.Save();
            var area=new Rect(0,0,1280,720);
            var sprites=new Sprites();
            var page=new LinkWindow(desktop,sprites,desktop.Buddy,area,false,new Point());
            page.Page(2);
            test(Label(page,"SaveStatus")=="陪伴记录" && Label(page,"SaveStamp").Contains("今天"),"fresh save page");
            test(File.Exists(Path.Combine(root,"陪伴.json")) && !File.Exists(Path.Combine(root,"陪伴.json.tmp")),"save completed before status");
            test(page.VerifyExport("打开存档目录")==root,"locate own installation diary");
            int count=store.Backups().Length;
            page.VerifyExport("立即备份");
            test(store.Backups().Length==count+1 && Label(page,"LatestBackup").Contains("手动"),"manual backup reflected immediately");
            foreach(int scale in new[]{100,125,150,200}) {
                Snapshot(page.Root,Path.Combine(output,"SavePage"+scale+".png"),scale);
                var bounds=page.Body.Children.OfType<Button>().Select(button=>new Rect(Canvas.GetLeft(button),Canvas.GetTop(button),button.ActualWidth,button.ActualHeight)).ToList();
                test(bounds.Count==7 && bounds.All(r=>r.X>=0 && r.Y>=0 && r.Right<=page.Body.Width && r.Bottom<=page.Body.Height),"all save controls on canvas "+scale);
                for(int i=0;i<bounds.Count;i++)for(int j=i+1;j<bounds.Count;j++)
                    test(!bounds[i].IntersectsWith(bounds[j]),"no overlapping save controls");
            }
            page.Page(0);page.Page(2);
            test(page.Body.Children.OfType<TextBlock>().Count(t=>t.Name=="SaveStatus")==1,"save refresh has no duplicate controls");
            Find(page,"查看与恢复").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            test(page.Next==35,"backup navigation, does not restore automatically");
            test(desktop.Buddy.Book.Points==168,"backup navigation preserves points");
            desktop.Close();

            var lockedDir=Path.Combine(output,"store-protected-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(lockedDir);
            string main=Path.Combine(lockedDir,"陪伴.json");
            File.WriteAllText(main,"invalid");
            var damaged=new Storage(lockedDir);
            var frozen=new Desktop(damaged);
            var protect=new LinkWindow(frozen,sprites,frozen.Buddy,area,false,new Point());
            protect.Page(2);
            test(Label(protect,"SaveStatus")=="进度保护中","read-only notice shown");
            test(!Label(protect,"LatestBackup").Contains("先保存"),"no impossible manual backup hint in protected mode");
            test(!Find(protect,"立即备份").IsEnabled && !Find(protect,"导出 JSON").IsEnabled,"cannot back up invalid primary");
            test(Find(protect,"查看与恢复").IsEnabled,"recovery remains available");
            Snapshot(protect.Root,Path.Combine(output,"SaveProtected.png"),100);
            protect.Close();frozen.Close();
            test(File.ReadAllText(main)=="invalid","unchanged invalid primary");
        }
    }
}
#endif
