#if VERIFY
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
namespace Xiaobing {
    internal static class BloomBookTests {
        static void Shot(FrameworkElement v,string folder,string name){
            v.Measure(new Size(v.Width,v.Height));v.Arrange(new Rect(0,0,v.Width,v.Height));v.UpdateLayout();
            Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle,new Action(()=>{}));v.UpdateLayout();
            var bmp=new RenderTargetBitmap((int)v.Width,(int)v.Height,96,96,PixelFormats.Pbgra32);bmp.Render(v);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
            using(var f=File.Create(Path.Combine(folder,name+".png")))png.Save(f);
        }
        static Button Find(FrameworkElement c,string id){
            if(c.Name==id)return (Button)c;
            foreach(var e in LogicalTreeHelper.GetChildren(c).OfType<FrameworkElement>()){
                var found=Find(e,id);if(found!=null)return found;
            }
            return null;
        }
        static void Hit(Button b){if(b==null||!b.IsEnabled)throw new Exception("Missing button");b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        internal static void Run(string output,Action<bool,string> test){
            var root=Path.Combine(output,"Bloom-"+Guid.NewGuid().ToString("N").Substring(0,10));
            Directory.CreateDirectory(root);
            var store=new Storage(root);
            var d=new Desktop(store);
            var art=new Sprites();var fox=d.Buddy;var book=fox.Book;var p=book.Page;
            int orig=book.Points;
            int chosen=-1;
            var panel=new Panel(fox,art,()=>1300,2,delegate{},i=>{},delegate{});
            panel.ShowMore=n=>chosen=n;panel.Refresh();
            Shot(panel.Root,output,"BloomMenu");
            Hit(panel.Find<Button>("Bloom"));test(chosen==116,"shortcut");
            panel.SelectPage(4);chosen=-1;Hit(panel.Find<Button>("BloomBook"));test(chosen==116,"album shortcut");
            var w=new LinkWindow(d,art,fox,new Rect(0,0,1400,900),false,new Point());
            Action<string> press=id=>Hit(Find(w.Root,"Bloom"+id));
            press("Book");test(w.InBloom,"book page");Shot(w.Root,output,"BloomZero");
            press("Move1");press("Pin");test(book.BloomFavorite==1,"no locked pin");
            for(int k=0;k<4;k++){
                press("Skill"+k);press("Play");Shot(w.Root,output,"BloomGame"+k);
                press("Quit");test(BloomProgress.Wins(p,k)==0&&Find(w.Root,"BloomPlay")!=null,"exit without credit");
            }
            press("Skill0");press("Play");var prev=Find(w.Root,"BloomNext");w.Page(1);Hit(prev);
            test(BloomProgress.Wins(p,0)==0&&!w.InBloom,"stale game");
            w.Page(16);press("Play");
            for(int round=0;round<3;round++){
                for(int i=0;i<3;i++){
                    var a=Find(w.Root,"BloomPick"+i);
                    if(a!=null&&a.IsEnabled)Hit(a);
                    if(Find(w.Root,"BloomNext").Visibility==Visibility.Visible)break;
                }
                var next=Find(w.Root,"BloomNext");test(next.Visibility==Visibility.Visible,"round completed");Hit(next);
                if(round==2)Hit(next);
            }
            test(BloomProgress.Wins(p,0)==1&&BloomProgress.Today(p,0)==6,"one reward only");
            press("Tab1");var claim=Find(w.Root,"BloomWish0");Hit(claim);Hit(claim);
            test(p.BloomWishes==1&&BloomProgress.Today(p,0)==10,"claim once");
            p.Berry=1;p.Outfits=4;p.Wave=8;p.Reads=3;p.Talks=3;
            BloomProgress.Complete(p,2);BloomProgress.Complete(p,3);
            press("Tab1");Shot(w.Root,output,"BloomWishes");press("Tab0");
            press("Skill0");press("Move1");press("Pin");test(book.BloomFavorite==2,"learned move pinned");
            press("Tab2");press("Badge0");test(book.BloomBadge==1&&BloomProgress.Worn(book)=="暖手炉","badge earned");
            press("Badge1");test(book.BloomBadge==1,"locked badge refused");Shot(w.Root,output,"BloomBadges");
            press("Tab3");Shot(w.Root,output,"BloomLetters");
            press("Tab0");Shot(w.Root,output,"BloomSkills");
            test(book.Points==orig&&!fox.SaveProblem&&p.Text().Contains("心意礼盒"),"diary integration");
            w.Page(0);test(w.Body.Children.OfType<Button>().Any(b=>b.Content as string=="抱一抱"),"return to interaction");
            w.Close();d.Close();
            var saved=new Storage(root).Open(DateTime.Today);
            test(saved.BloomBadge==1&&saved.BloomFavorite==2&&saved.Page.BloomWishes==1&&BloomProgress.Wins(saved.Page,0)==1,"reopen saved");
        }
    }
}
#endif
