using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal static class StudioChecks111
    {
        static void Snapshot(FrameworkElement root,string output){
            root.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
            root.Arrange(new Rect(root.DesiredSize));root.UpdateLayout();
            var pic=new RenderTargetBitmap(1484,1104,192,192,PixelFormats.Pbgra32);
            pic.Render(root);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(pic));
            using(var file=File.Create(Path.Combine(output,"Studio111.png")))encoder.Save(file);
        }
        internal static void Run(Sprites art,string output,Action<bool,string> check){
            StudioPlaybackChecks106.Timing(check);
            int pairs=0;
            foreach(int suit in new[]{5,6,8,13,15,24,25,28}){
                int cut=Sprites.ClassicCut(suit);
                for(int c=2;c<=3;c++){
                    var turn=new Frame(88,c);
                    check(art.AccessorySpot110(turn,art.FitPose102(turn,suit,8),suit,0,16,143,155,8)==Spot102.None,"hidden bag does not react");
                }
                var gait=new Gait102();
                gait.Advance(1,0,0,1,100,true,true,cut);
                gait.Advance(1,6.5,0,1,180,true,true,cut);
                gait.Advance(-1,6.5,0,1,200,true,true,cut);
                check(gait.LastStep110==44,"reverse front and rear stations");
                for(int frame=0;frame<64;frame++){
                    var right=Ink102.Pose(Move.Right,frame/4,suit,frame%4);
                    var left=Ink102.Pose(Move.Left,frame/4,suit,frame%4);
                    var stop=Between110.Sample(Move.Brake,0,suit,frame);
                    check(right.hip111*right.shoulder111<=0 && right.hip111==left.hip111 &&
                        right.headX==-left.headX && right.tilt==-left.tilt,"paired shoulder transfer");
                    check(stop.hip111==right.hip111 && stop.shoulder111==right.shoulder111 &&
                        stop.tail==right.tail && stop.body==right.body,"enter brake on exact support");
                    var pose=art.FitPose102(right.key,suit,right.phase);
                    for(int leg=0;leg<4;leg++){
                        var point=Sprites.Foot111(suit,frame/4,frame%4,leg<2,(leg&1)!=0);
                        var goal=(leg&1)==0?Spot102.Front:Spot102.Hind;
                        check(TouchMap102.At(right.key,pose,suit,point.X,point.Y,frame/4,frame%4)==goal &&
                              TouchMap102.At(left.key,pose,suit,191-point.X,point.Y,frame/4,frame%4)==goal,"touch actual pad");
                        pairs++;
                    }
                }
            }
            foreach(var code in Trail111.Stories){
                double pos;bool reverse;int len=Trail111.Length(code);
                var end=Trail111.Sample(code,len-1,8,out pos,out reverse);
                check(end.move==Move.Idle && !reverse && (code!=Trail111.Walk || pos==0),"return to rest");
                for(int t=0;t<len;t+=20){
                    var p=Trail111.Sample(code,t,8,out pos,out reverse);
                    check(pos>=0 && pos<=Trail111.Distance && (!reverse || p.key.Row==98),"supported frame");
                }
            }
            string folder=Path.Combine(output,"compare-"+Guid.NewGuid().ToString("N"));
            var store=new Storage(folder);var book=store.Open(DateTime.Today);
            var b=new Companion(book,()=>store.Save(book));b.LocalTime(DateTime.Now,0);
            book.Points=176;b.Outfit8(0,0);
            check(b.OutfitPace111==book.Life.Pace && !b.D8.PauseOutfits105,"defaults");
            var w=new LinkWindow(new Desktop(),art,b,new Rect(0,0,1440,900),false,new Point());
            Action<string> hit=name=>w.Body.Children.OfType<Button>().Single(z=>z.Name==name || z.Content as string==name)
                .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Func<string,ComboBox> drop=name=>w.Body.Children.OfType<ComboBox>().Single(z=>z.Name==name);
            w.Page(4);hit("Studio111");
            check(drop("Suit111A").Items.Count==29 && drop("Suit111A").Text=="经典小冰" &&
                drop("Pack111A").SelectedIndex==0 && drop("Pack111B").SelectedIndex==4 &&
                drop("Clip111").Items.Count==123,"all studio choices, original look retained");
            var bar=w.Body.Children.OfType<Slider>().Single();
            check(drop("Clip111").Text=="挥爪" && bar.Maximum==29 && bar.Value==0,"opens on frame one");
            bar.Value=11;
            Snapshot(w.Root,output);
            StudioPlaybackChecks106.Panel(w,output,check);
            drop("Clip111").SelectedIndex=0;
            double t0=Motion106.StoryIndex(Trail111.Walk,Animation.Get(Move.Rise).Duration+688);
            bar.Value=t0;
            hit("下一帧");check(bar.Value==t0+1,"seek both by one story frame");hit("上一帧");
            hit("Star111");drop("Group111").SelectedIndex=2;
            check(drop("Clip111").Items.Count==1 && bar.Value==t0,"hold comparison while starring");
            drop("Group111").SelectedIndex=0;
            var search=w.Body.Children.OfType<TextBox>().Single();
            search.Text="找不到";check(drop("Clip111").Items.Count==0 && !bar.IsEnabled &&
                !drop("Speed111").IsEnabled,"empty search disables playback");
            hit("Clear111");check(search.Text=="" && bar.IsEnabled && bar.Value==t0,"clear resumes same timeline");
            search.Text="转身";check(drop("Clip111").Items.Count==1,"pose search");search.Text="";
            for(int j=0;j<123;j++){
                drop("Clip111").SelectedIndex=j;bar.Value=bar.Maximum*.45;
                int count=j<Trail111.Stories.Length?Motion106.StoryCount(Trail111.Stories[j]):Motion106.Count;
                check(bar.Value==Math.Round(bar.Value) && bar.Maximum==count-1,"exact sample range on selection "+j);
                check(w.Body.Children.OfType<Image>().Count(z=>z.Name.StartsWith("Model111") && z.Source!=null)==2,
                    "two previews on selection "+j);
            }
            drop("Pace111").SelectedIndex=3;
            check(b.OutfitPace111==2,"active pace");
            drop("Suit111B").SelectedIndex=7;
            drop("Pack111B").SelectedIndex=5;
            hit("Try111B");
            check(book.Wear==0 && b.D8.Theme==0 && b.D8.Style==0 && w.Body.Children.OfType<ComboBox>().ElementAt(3).SelectedIndex==5,"trial only");
            hit("取消试穿");hit("CompareLooks");hit("Studio111");hit("返回试衣间");
            var copy=new Storage(folder).Open(DateTime.Today);
            check(!store.Error && copy.Dawn.ActionStars111.SequenceEqual(new[]{Trail111.Walk}) &&
                 copy.Dawn.Theme==0 && copy.Dawn.OutfitTempo111==3,"settings survive reopening without a costume change");
            w.Close();
            Console.WriteLine("Studio: 123 choices, four continuous scenes, "+pairs+" mirrored pad pairs, preview and save OK.");
        }
    }
}
