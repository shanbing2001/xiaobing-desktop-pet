using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Linq;
namespace Xiaobing
{
    internal static class ClassicChecks
    {
        static RenderTargetBitmap Render(FrameworkElement v,int scale=1){
            v.Measure(new Size(v.Width,v.Height));v.Arrange(new Rect(0,0,v.Width,v.Height));v.UpdateLayout();
            var bmp=new RenderTargetBitmap((int)v.Width*scale,(int)v.Height*scale,96*scale,96*scale,PixelFormats.Pbgra32);bmp.Render(v);
            return bmp;
        }
        static void Save(FrameworkElement v,string file){
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(Render(v,2)));
            using(var fs=File.Create(file))png.Save(fs);
        }
        static int[] Pixels(FrameworkElement v){
            var b=Render(v);var p=new int[b.PixelWidth*b.PixelHeight];b.CopyPixels(p,b.PixelWidth*4,0);return p;
        }
        static void Click(Button b){b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        internal static void Run(Sprites art,string output,Action<bool,string> check)
        {
            check(typeof(Desktop).Assembly.GetType("Xiaobing.FoxRig")==null,"classic build contains no FoxRig");
            var b=new Companion();b.Book.Points=147;b.D8.ScalePercent=76;
            var panel=new Panel(b,art,()=>0,1,delegate{},delegate{},delegate{});
            string[] pages={"Actions","Garden","Home","Closet","Album","Story","Preferences"};
            for(int i=0;i<pages.Length;i++){
                panel.SelectPage(i);
                Save(panel.Root,Path.Combine(output,"Classic"+pages[i]+".png"));
                var content=panel.Find<StackPanel>(pages[i]);
                check(content.Visibility==Visibility.Visible && content.ActualWidth>=330 && content.ActualHeight<=400,
                    "menu fit "+pages[i]+" "+content.ActualWidth+"x"+content.ActualHeight);
                foreach(var item in pages) check((panel.Find<StackPanel>(item).Visibility==Visibility.Visible)==(item==pages[i]), "page visibility "+item);
            }
            int which=-1;
            panel.ShowMore=i=>which=i;
            foreach(var item in new[]{"Fit:104","Town:105","Toys:112","PreferenceLink:101","Files:102","Sounds:108"}){
                var args=item.Split(':');Click(panel.Find<Button>(args[0]));check(which==Int32.Parse(args[1]),"jump "+item);
            }
            var view=new PetView();
            foreach(double z in new[]{.4,.76,1,1.8}){
                view.SetScale(z);
                foreach(double alpha in new[]{.5,1.0}){
                    view.Fox.Opacity=alpha;
                    var fresh=new PetView();fresh.SetScale(z);fresh.Fox.Opacity=alpha;
                    var plain=art.ClassicLook(new Frame(0,0),0,0);
                    fresh.Draw(plain,"");var target=Pixels(fresh);
                    for(int j=1;j<=28;j++){
                        var from=Animation.At(Move.Berry,j*52);
                        view.Prepare(from,true,-1,100*j);view.Draw(art.ClassicLook(from,j,j*35),"");
                        view.Prepare(new Frame(0,0),true,-1,100*j+1);view.Draw(plain,"");
                        check(!view.InTransition && view.Children.OfType<Image>().Count(p=>p.Source!=null)==1,"one active image "+j);
                        check(Pixels(view).SequenceEqual(target),"no residual pixels after switch "+z+"/"+alpha+"/"+j);
                    }
                }
            }
            Console.WriteLine("Classic desktop: 224 swaps match clean frame pixel-for-pixel at 4 scales x 2 opacities");
            var moves=(Move[])Enum.GetValues(typeof(Move));
            for(int i=0;i<29;i++){
                b.Outfit8(i,i*23);
                if(i>0){
                    foreach(var p in new[]{new Frame(0,0),new Frame(1,2),new Frame(2,2),new Frame(11,3)}){
                        var fit=new Sprites.ClassicFit(Companion.SuitFrame(p,i));
                        double x=p.Row==2?Sprites.W-fit.x:fit.x;
                        check(Desktop.ClassicZone(p,i,x,fit.y+14)==Move.Sniff,"dressed nose "+i+"/"+p);
                        check(Desktop.ClassicZone(p,i,x,fit.y-15)==Move.Rub,"dressed head "+i+"/"+p);
                    }
                }
                foreach(var move in moves)for(int j=0;j<5;j++){
                    long t=Animation.Get(move).Duration*j/5;
                    var frame=Animation.At(move,t);
                    var pic=art.DawnLook(frame,b,false,t);
                    var raster=pic as BitmapSource;
                    bool sizeOK=raster!=null?raster.PixelWidth==192 && raster.PixelHeight==208:pic.Width==192 && pic.Height==208;
                    if(!sizeOK)Console.WriteLine("bad bounds {0} x {1} for {2}",pic.Width,pic.Height,pic.GetType());
                    check(b.D8.ClassicArt && pic.IsFrozen && sizeOK,"frame "+i+"/"+frame);
                }
            }
            Console.WriteLine("Classic outfit coverage: "+moves.Length+" moves x 5 points x 29 outfits");
            ClassicSceneChecks.Run(art,output,check);
        }
        internal static void Live(Desktop d,Action<bool,string> check){
            d.OpenMenu();Click(d.Controls.Find<Button>("Guide"));
            var g=d.Extra as ClassicWelcome;
            check(g!=null && g.IsLoaded && d.Controls==null,"guide opens from menu");
            g.WelcomeSkip.IsChecked=true;Click(g.WelcomeButtons[3]);
            check(d.Buddy.D8.GuideSeen && d.Extra==null,"guide preference saved");
            d.OpenMenu();Click(d.Controls.Find<Button>("ClosetPage"));Click(d.Controls.Find<Button>("Fit"));
            var w=d.Extra as LinkWindow;
            check(w!=null && w.Body.Children.OfType<Button>().Any(btn=>btn.Name=="Suit28"),"fitting room");
            int outfit=d.Buddy.D8.Theme;Click(w.Body.Children.OfType<Button>().Single(btn=>btn.Name=="Suit25"));
            check(d.Buddy.D8.Theme==outfit,"try on without modifying desktop");w.Close();
            d.OpenMenu();Click(d.Controls.Find<Button>("PrefsPage"));Click(d.Controls.Find<Button>("Files"));
            check(d.Extra is LinkWindow,"backup entry");d.Extra.Close();
        }
    }
}
