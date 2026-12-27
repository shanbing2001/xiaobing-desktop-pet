using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class Wardrobe102Checks
    {
        static BitmapSource Capture(LinkWindow w,string output,string title)
        {
            var r=w.Root;
            r.Measure(new Size(r.Width,r.Height));r.Arrange(new Rect(0,0,r.Width,r.Height));r.UpdateLayout();
            var image=new RenderTargetBitmap((int)r.Width,(int)r.Height,96,96,PixelFormats.Pbgra32);
            image.Render(r);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));
            using(var s=File.Create(Path.Combine(output,title+".png")))png.Save(s);
            return image;
        }
        internal static void Run(Sprites art,string output,Action<bool,string> check)
        {
            var dir=Path.Combine(output,"wardrobe-"+Guid.NewGuid().ToString("N"));
            var storage=new Storage(dir);var diary=storage.Open(DateTime.Today);
            var b=new Companion(diary,()=>storage.Save(diary));
            var app=new Desktop();
            var w=new LinkWindow(app,art,b,new Rect(0,0,1440,900),false,new Point());
            Action<string> hit=name=>{
                var button=w.Body.Children.OfType<Button>().Single(q=>q.Name==name || (q.Content as string)==name);
                check(button.IsEnabled,"enabled: "+name);
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            };
            var dawn=b.D8;dawn.Sets[0]=1234;
            w.Page(4);hit("Suit6");
            var items=w.Body.Children.OfType<ComboBox>().ToArray();
            items[4].SelectedIndex=3;
            hit("StarLook");
            int code=6*1024+3*256;
            check(dawn.Favorites102.SequenceEqual(new[]{code}) && dawn.Recent102.Length==0 && dawn.Theme==0,
                  "favorite without changing actual outfit");
            Capture(w,output,"Fitting102");
            hit("CompareLooks");
            var frames=w.Body.Children.OfType<Slider>().Single();
            var speed=w.Body.Children.OfType<ComboBox>().Single(c=>c.Name=="Speed102");
            var action=w.Body.Children.OfType<ComboBox>().Single(c=>c.Name=="Action102");
            hit("Perform104");
            check(action.SelectedIndex==(int)Move.Dress && frames.Maximum==29 && dawn.Theme==0,"30 signature samples without wearing");
            hit("暂停");frames.Value=24;Capture(w,output,"Performance104");
            speed.SelectedIndex=0;
            check(speed.SelectedItem.ToString().StartsWith("0.25"),"quarter speed");
            hit("向右");hit("下一帧");check(frames.Value==1,"exposure step forward");
            hit("上一帧");hit("上一帧");check(frames.Value==frames.Maximum,"wrap to previous exposure");
            hit("继续");hit("暂停");hit("从头播放");hit("暂停");
            hit("下一个");hit("上一个");hit("背景   柔光   ›");
            frames.Value=6;Capture(w,output,"Compare102");
            hit("＋");hit("＋");hit("揉脸");hit("暂停");frames.Value=4;
            Capture(w,output,"Zoom102");
            hit("200%");hit("Background102");
            hit("Background102");
            var live=Capture(w,output,"DesktopPreview102");
            foreach(int x in new[]{42,258}){
                var pixel=new byte[4];
                live.CopyPixels(new Int32Rect(x,173,1,1),pixel,4,0);
                check(pixel[3]<=2,"transparent desktop opening: "+x);
            }
            for(int i=0;i<=28;i++){
                var fit=TouchMap102.Fit(art.FitPose102(new Frame(0,0),i,0));
                check(w.PreviewZone102(Move.Idle,0,i,fit.x,fit.y-14)==Move.Rub,"head: "+i);
                check(w.PreviewZone102(Move.Idle,0,i,fit.x-25,fit.y+14)==Move.Cheek,"cheek: "+i);
                check(w.PreviewZone102(Move.Idle,0,i,fit.x,fit.y+13)==Move.Sniff,"nose: "+i);
                check(w.PreviewZone102(Move.Idle,0,i,fit.cx,186)==Move.Paw,"front paw: "+i);
            }
            check(dawn.Theme==0 && dawn.Recent102.Length==0,"touch and preview isolated");
            foreach(Move m in Enum.GetValues(typeof(Move))){
                action.SelectedIndex=(int)m;
                const int total=30;
                check(frames.Maximum==total-1 && frames.Value==0,"timeline: "+m);
                frames.Value=frames.Maximum;
                check(frames.Value==frames.Maximum,"last: "+m);
            }
            hit("穿上");
            check(dawn.Recent102.SequenceEqual(new[]{code}),"record full outfit on wear");
            hit("恢复蓝围巾");
            check(dawn.Theme==0 && dawn.Style==0 && dawn.Recent102.SequenceEqual(new[]{0,code}),"restore scarf");
            hit("返回试衣间");
            check(w.Root.Children[0].Clip==null,"preview openings restored");
            hit("收藏与最近");hit("TryLook0");hit("穿上");
            check(dawn.Theme==6 && dawn.Style==768 && dawn.Recent102.SequenceEqual(new[]{code,0}),"reuse and deduplicate");
            var saved=new Storage(dir).Open(DateTime.Today);
            check(!storage.Error && saved.Dawn.Favorites102.SequenceEqual(new[]{code}) &&
                saved.Dawn.Recent102.SequenceEqual(new[]{code,0}) && saved.Dawn.Sets[0]==1234,"save persistence");
            // Create an older profile in an isolated directory with the two
            // optional properties omitted, as a 10.1 installation would.
            var prior=Path.Combine(dir,"legacy");Directory.CreateDirectory(prior);
            var json=new System.Web.Script.Serialization.JavaScriptSerializer();
            var profile=(System.Collections.Generic.Dictionary<string,object>)json.DeserializeObject(
                File.ReadAllText(Path.Combine(dir,"陪伴.json")));
            var older=(System.Collections.Generic.Dictionary<string,object>)profile["Dawn"];
            older.Remove("Favorites102");older.Remove("Recent102");
            File.WriteAllText(Path.Combine(prior,"陪伴.json"),json.Serialize(profile));
            var previous=new Storage(prior);var restored=previous.Open(DateTime.Today);
            check(!previous.Error && restored.Dawn.Theme==6 && restored.Dawn.Style==768 &&
                restored.Dawn.Favorites102.Length==0 && restored.Dawn.Recent102.Length==0,"10.1 inventory compatibility");
            var oldPet=new Companion(restored,()=>previous.Save(restored));
            oldPet.Outfit8(19,0);
            check(restored.Dawn.Recent102.SequenceEqual(new[]{19*1024,code}),"remember first existing look");
            for(int j=1;j<=12;j++)b.Outfit8(j,j);
            w.Page(4);hit("收藏与最近");hit("最近穿过  12");
            Capture(w,output,"Recent102");hit("下一页");hit("上一页");hit("StarShelf0");hit("我的收藏  2");
            hit("StarShelf0");check(dawn.Favorites102.SequenceEqual(new[]{code}),"remove star");
            var list=dawn.Recent102;b.Book.Bond.Paused=true;b.Outfit8(4,0);
            check(dawn.Recent102.SequenceEqual(list),"pause automatic wardrobe memory");
            dawn.Recent102=new[]{0,999999,-1,0,22};
            dawn.Favorites102=null;
            check(dawn.Recent102.SequenceEqual(new[]{0,22}) && dawn.Favorites102.Length==0,"bounds and empty fallback");
            w.Close();app.Close();
        }
#if LOOKS_ONLY
        [STAThread] public static int Main()
        {
            var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
            int n=0;
            try{
                Run(new Sprites(),AppDomain.CurrentDomain.BaseDirectory,(ok,msg)=>{
                    if(!ok)throw new Exception(msg);
                    n++;
                });
                Console.WriteLine("Wardrobe checks passed: "+n);return 0;
            }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
        }
#endif
    }
}
