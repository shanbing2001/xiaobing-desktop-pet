using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class ClassicWelcomeChecks
    {
        static void Click(Button b){b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,b));}
        static int[] Render(ClassicWelcome w,string output,string name)
        {
            var root=w.WelcomeSheet;
            var size=new Size(root.Width,root.Height);
            root.Measure(size);root.Arrange(new Rect(size));root.UpdateLayout();
            int width=(int)size.Width,height=(int)size.Height;
            var image=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
            image.Render(root);
            if(name!=null){
                var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(image));
                using(var file=File.Create(Path.Combine(output,name+".png")))enc.Save(file);
            }
            int[] pixels=new int[width*height];image.CopyPixels(pixels,width*4,0);return pixels;
        }
        static int Delta(int[] a,int[] b)
        {
            int count=0;
            for(int y=125;y<345;y++)for(int x=33;x<242;x++){
                int p=y*702+x;
                if(a[p]!=b[p])count++;
            }
            return count;
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            var diary=new Diary();diary.Visit(new DateTime(2026,12,26));
            int writes=0,requests=0,page=-1,preferences=0;
            bool skip=false;
            var buddy=new Companion(diary,()=>writes++);
            buddy.LocalTime(new DateTime(2026,12,26,14,25,0),0);
            diary.Dawn.ClassicArt=true;diary.Seven.Motion=true;
            int start=writes,points=diary.Points;
            Action<int> nav=n=>{page=n;requests++;};
            Action<bool> store=value=>{skip=value;preferences++;};
            var guide=new ClassicWelcome(art,buddy,nav,store);
            test(guide.WelcomeSkip.IsChecked==true,"guide starts with no repeat selected");
            var still=Render(guide,output,"ClassicWelcome");
            test(still[0]==0 && (still[45*702+44]>>24&255)==255,"guide corners rounded and body drawn");
            test(guide.WelcomeButtons.Length==5,"three actions and two exits");
            Click(guide.WelcomeButtons[0]);
            guide.SampleWelcome(Move.Rub,315);
            test(Delta(still,Render(guide,output,"ClassicWelcomePat"))>600,"pat gesture response");
            guide.SampleWelcome(Move.Tail,430);
            test(Delta(still,Render(guide,output,null))>600,"tail gesture response");
            guide.SampleWelcome(Move.Tail,Animation.Get(Move.Tail).Duration+1);
            test(Delta(still,Render(guide,output,null))<8,"gesture settles to original look");
            test(writes==start && diary.Points==points && preferences==0 && requests==0,"demo has no side effects");
            Click(guide.WelcomeButtons[3]);
            test(preferences==1 && requests==0 && skip,"finish only reports checkbox");
            diary.Dawn.Theme=5;diary.Seven.Motion=false;
            var dressed=new ClassicWelcome(art,buddy,nav,store,false);
            test(dressed.WelcomeSkip.IsChecked==false,"manual tour respects saved state");
            var suit=Render(dressed,output,"ClassicWelcomeOutfit");
            test(Delta(still,suit)>1800,"guide follows current outfit");
            dressed.SampleWelcome(Move.Rub,80);var a=Render(dressed,output,null);
            dressed.SampleWelcome(Move.Rub,820);
            test(Delta(a,Render(dressed,output,null))<8,"reduced motion has a static response");
            Click(dressed.WelcomeButtons[1]);
            test(requests==1 && page==7 && !skip && preferences==2,"open fitting room once");
            var menu=new ClassicWelcome(art,buddy,nav,store,false);
            menu.WelcomeSkip.IsChecked=true;Click(menu.WelcomeButtons[2]);
            test(requests==2 && page==0 && skip && preferences==3,"open new menu once");
            var cancelled=new ClassicWelcome(art,buddy,nav,store);
            cancelled.WelcomeSkip.IsChecked=false;
            Click(cancelled.WelcomeButtons[4]);
            test(requests==2 && !skip && preferences==4,"close button leaves menu closed");
            test(writes==start && diary.Points==points && diary.Dawn.Theme==5 && diary.Dawn.ClassicArt,"guide never saves or changes costume");
        }
#if WELCOME_ONLY
        [STAThread] static void Main(){
            int passed=0,failed=0;
            Run(new Sprites(),AppDomain.CurrentDomain.BaseDirectory,(ok,what)=>{
                if(ok)passed++;else {failed++;Console.WriteLine("Failed: "+what);}
            });
            Console.WriteLine("Classic welcome: "+passed+" passed, "+failed+" failed.");
            if(failed!=0)Environment.ExitCode=1;
        }
#endif
    }
}
