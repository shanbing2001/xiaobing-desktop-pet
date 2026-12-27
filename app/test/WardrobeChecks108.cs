using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class WardrobeChecks108
    {
        static void Capture(FrameworkElement root,string dir,string name){
            root.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
            root.Arrange(new Rect(root.DesiredSize));root.UpdateLayout();
            var pic=new RenderTargetBitmap((int)Math.Ceiling(root.ActualWidth*2),(int)Math.Ceiling(root.ActualHeight*2),192,192,PixelFormats.Pbgra32);
            pic.Render(root);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(pic));
            using(var file=File.Create(Path.Combine(dir,name+".png")))png.Save(file);
        }
        internal static void Run(Sprites art,string output,Action<bool,string> check){
            var dir=Path.Combine(output,"mix-"+Guid.NewGuid().ToString("N"));
            var store=new Storage(dir);var book=store.Open(DateTime.Today);
            var b=new Companion(book,()=>store.Save(book));
            b.LocalTime(DateTime.Now,0);
            b.Outfit8(3,64);b.Toggle108(7);
            check(b.D8.Theme==3 && b.D8.Style==0,"remove original expedition pack below unlock");
            b.Toggle108(7);check(book.Wear==0,"keep unlock gate");
            book.Points=176;b.Outfit8(3,2+8+32+192+512);
            var panel=new Panel(b,art,()=>1200,2,delegate{},delegate{},delegate{});
            Action<Button> press=btn=>{
                check(btn.IsEnabled,"enabled "+btn.Name);
                btn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            };
            press(panel.Find<Button>("ClosetPage"));
            var grid=panel.Find<UniformGrid>("Hangers");
            Action<int> pin=k=>press((Button)grid.Children[k]);
            pin(4);pin(5);pin(2);
            check(b.D8.Theme==3 && b.D8.Style==8+192+512 && book.Wear==52,"pin priority and gown kept");
            press(panel.Find<Button>("Pose108_1"));
            var left=panel.Find<Image>("Model").Source;
            press(panel.Find<Button>("Pose108_2"));
            check(left!=null && panel.Find<Image>("Model").Source!=left,"two walk directions");
            Capture(panel.Root,output,"Closet108");
            pin(7);check(book.Wear==164 && b.D8.Theme==3,"single expedition pack");
            pin(7);check(book.Wear==36 && (b.D8.Style&192)==0,"remove also clears position");
            pin(4);press(panel.Find<Button>("Pose108_0"));
            var w=new LinkWindow(new Desktop(),art,b,new Rect(0,0,1440,900),false,new Point());
            Action<string> hit=name=>press(w.Body.Children.OfType<Button>().Single(x=>x.Name==name || x.Content as string==name));
            w.Page(4);hit("Suit1");
            var choices=w.Body.Children.OfType<ComboBox>().ToArray();
            check(choices[3].SelectedIndex==4 && choices[2].SelectedIndex==4,"mixed fitting room");
            choices[3].SelectedIndex=5;choices[0].SelectedIndex=7;
            hit("存到 1");hit("StarLook");
            int code=Accessory108.Code(1,8+128+512,84);
            check(book.Wear==52 && b.D8.Theme==3 && b.D8.Sets[0]==code && b.D8.Favorites102[0]==code,"trial without changing pet");
            Capture(w.Root,output,"Fitting108");
            hit("取消试穿");hit("试穿 1");hit("CompareLooks");hit("向左");hit("暂停");
            var timeline=w.Body.Children.OfType<Slider>().Single();
            for(int j=0;j<30;j++){
                check(timeline.Maximum==29 && timeline.Value==j,"fine step "+j);
                hit("下一帧");
            }
            check(timeline.Value==0,"seamless loop");
            hit("穿上");hit("返回试衣间");
            var photo=PhotoLook.Of(b);check(photo.Wear==84 && photo.Theme==1 && photo.Style==648,"portrait with pins");
            var again=new Storage(dir).Open(DateTime.Today);
            check(!store.Error && again.Dawn.Sets[0]==code && again.Dawn.Favorites102[0]==code && again.Dawn.Recent102[0]==code &&
                again.Wear==84 && again.Dawn.Theme==1 && again.Dawn.Style==648,"save round trip");
            hit("收藏与最近");hit("TryLook0");
            panel.Refresh();press(panel.Find<Button>("Clear108"));
            check(book.Wear==0 && b.D8.Theme==1 && b.D8.Style==0,"only remove ornaments");
            press(panel.Find<Button>("Plain"));check(book.Wear==0 && b.D8.Theme==0,"classic reset");
            for(int i=0;i<29*1024;i++)check(Accessory108.Valid(i) && Accessory108.Code(Accessory108.Theme(i),Accessory108.Style(i),Accessory108.Wear(i))==i,"legacy look code");
            foreach(int val in new[]{999999,-1,29*1024,1<<24,Accessory108.Code(1,0,144)})check(!Accessory108.Valid(val),"invalid option "+val);
            w.Close();
        }
        internal static void Walk(Sprites art,Action<bool,string> check){
            var data=new int[192*208];int frames=0;
            for(int s=1;s<=28;s++)foreach(Move m in new[]{Move.Right,Move.Left})
                for(int j=0;j<64;j++){
                    var p=Ink102.Pose(m,j/4,s,j%4);
                    long previous=-1;
                    foreach(int bag in new[]{16,128}){
                        var image=(BitmapSource)art.Resolve102(p,s,512+(j%3+1)*64,bag|4|32,0,false,false);
                        image.CopyPixels(data,768,0);
                        long hash=0;int edge=0;
                        for(int y=0,i=0;y<208;y++)for(int x=0;x<192;x++,i++){
                            if((x==0 || y==0 || x==191 || y==207) && ((uint)data[i]>>24)>127)edge++;
                            if(y>90 && y<175)hash+=data[i];
                        }
                        string id=s+"/"+m+"/"+j+"/"+bag;
                        check(edge==0,"trim crosses boundary "+id+" "+edge);
                        check(hash!=previous,"pack swap "+id);
                        previous=hash;frames++;
                    }
                }
            Console.WriteLine("Mixed packs: "+frames+" rendered walk frames");
        }
    }
}
