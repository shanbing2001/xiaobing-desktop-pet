using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class WorldChecks
    {
        static void Click(HouseWindow w,string id){w.Btn(id).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
        static void Capture(FrameworkElement e,int width,int height,string output,string name)
        {
            e.Measure(new Size(width,height));e.Arrange(new Rect(0,0,width,height));e.UpdateLayout();
            var page=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
            page.Render(e);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(page));
            using(var file=File.Create(Path.Combine(output,name+".png")))encoder.Save(file);
        }
        static void NestPreview(Sprites art,Diary d,string output)
        {
            var board=new Canvas{Background=PlayArt.Ink("#E8F1EC")};
            var room=art.Interior;
            ImageSource[] icons={NestPiece.Door(room),room.Icon(3,d.House),room.Icon(7,d.House),NestPiece.Toys(art)};
            for(int i=0;i<4;i++)
            {
                var ico=new Image{Source=icons[i],Width=NestPiece.Sizes[i].Width*1.6,Height=NestPiece.Sizes[i].Height*1.6,Stretch=Stretch.Fill};
                Canvas.SetLeft(ico,i==0?54:i==3?38:207);Canvas.SetTop(ico,i==0?25:i==3?175:i==1?45:183);
                board.Children.Add(ico);
            }
            var fox=new Image{Source=art[Animation.At(Move.Fetch,1250)],Width=232,Height=249};
            Canvas.SetLeft(fox,412);Canvas.SetTop(fox,35);board.Children.Add(fox);
            Capture(board,675,305,output,"WorldNest");
        }
        static void Clothing(Sprites art,string output,Action<bool,string> test)
        {
            int count=0;
            for(int r=0;r<Sprites.Counts.Length;r++)
            for(int c=0;c<Sprites.Counts[r];c++)
            {
                var frame=new Frame(r,c);
                for(int style=0;style<6;style++)
                {
                    Matrix offset=Sprites.PinPose(frame,style);
                    var mark=offset.Transform(new Point());
                    if(mark.X<6 || mark.X>186 || mark.Y<2 || mark.Y>201 || offset.Determinant<=.15)
                        throw new Exception("invalid accessory anchor "+frame);
                    var dressed=art.Dressed(frame,0,false,false,style);
                    if(!dressed.IsFrozen || !Object.ReferenceEquals(dressed,art.Dressed(frame,0,false,false,style)))
                        throw new Exception("accessory not cached "+frame);
                    count++;
                }
            }
            test(count>2850 && art.OutfitCount<=160,"all poses use the bounded wardrobe cache");
            var old=new Frame(0,0);
            test(Object.ReferenceEquals(art.Style(old,4,false),art.Dressed(old,4,false,false,-1)),"legacy clothes unchanged");
            var grid=new System.Windows.Controls.Primitives.UniformGrid{Columns=6,Rows=4,Background=PlayArt.Ink("#DDECF5")};
            int[] row={1,11,22,57,69,73, 61,15,35,43,67,79, 70,68,71,60,65,80};
            int[] col={4, 2, 4, 4, 5, 4,  5, 0, 1, 5, 3, 4,  4, 3, 4, 4, 4, 5};
            for(int i=0;i<24;i++)
            {
                int s=i%6;
                var f=i<6?new Frame(63,s):new Frame(row[i-6],col[i-6]);
                var pic=art.Dressed(f,0,i==12 || i==23,i==12,s);
                if(i<6)test(Object.ReferenceEquals(pic,art[f]),"full seasonal costume remains intact");
                var image=new Image{Source=pic,Stretch=Stretch.Uniform};
                RenderOptions.SetBitmapScalingMode(image,BitmapScalingMode.HighQuality);
                grid.Children.Add(image);
            }
            Capture(grid,1152,832,output,"WorldWardrobe");
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            string dir=Path.Combine(output,"world-"+Guid.NewGuid().ToString("N"));
            var store=new Storage(dir);DateTime day=DateTime.Today.AddHours(14);
            var d=store.Open(day);d.Points=55;d.Celebrated=2;d.PresentedDay=1;
            var b=new Companion(d,()=>store.Save(d));b.LocalTime(day,1);
            var w=new HouseWindow(art,b,new Rect(0,0,1280,876));
            var old=d.House.Copy();
            test(!d.World.ShowNest && d.World.First==0,"legacy defaults are quiet");
            d.House.Stage=3;
            foreach(var plant in d.Habitat.Plants){plant.Stage=4;plant.Blooms=1;}
            Click(w,"Explore");
            string[] scenes={"WorldBalcony","WorldBedroom","WorldStars"};
            for(int i=0;i<3;i++)
            {
                Click(w,"Zone"+i);Click(w,"CallGuest");w.Tick(2);
                test(w.Exploring && d.World.Friends==i+1,"meet one guest in each scene");
                Click(w,"CallGuest");w.Tick(2);
                test(d.World.Friends==i+1,"no duplicate guest");
                Click(w,"SceneAction");w.Tick(i==1?3.4:1.25);
                Capture(w.Root,896,672,output,scenes[i]);
                if(i==1){test(w.Btn("SceneAction").Content.ToString()=="伸懒腰","quilt stays tucked");Click(w,"SceneAction");}
            }
            w.Suspend(true);test(w.Cadence==0,"full screen freezes terrace");w.Suspend(false);
            Click(w,"WorldSnap");test(d.Page.HousePhotos==1 && Directory.Exists(w.GardenAlbum),"new scenes use existing photo album");
            Click(w,"Room0");
            test(!w.Exploring && d.House.SamePlan(old) && d.Habitat.Active==0 && d.Points==55,"visit keeps original 13+2 layout");
            d.House.Stage=3;d.House.Watered="";Click(w,"Water");w.Tick(4);w.Tick(2.3);
            test(d.World.First==WorldState.Bloom && d.Points==57 && d.House.Stage==4,"water awards exactly one normal gain and one delivery");
            Click(w,"Room2");w.V.Go(14,true);w.Tick(4);w.Tick(9);
            test(d.World.First==WorldState.Cake && d.Habitat.Treats==1 && d.Points==57,"one baking delivery");
            Click(w,"Room0");
            var size=NestPiece.Sizes[2];var area=new Rect(-1600,20,1600,850);
            d.World.Place(2,area,size,new Point(-811,242));
            test((d.World.Position(2,area,size,new Point())-new Point(-811,242)).Length<.25,"rug placement on negative-origin screen");
            Click(w,"Explore");Click(w,"BringBall");
            var loaded=new Storage(dir).Open(day);
            loaded.Habitat.Bind(loaded.House);
            test(loaded.World.Visitors==7 && loaded.World.Parcels==7 && loaded.World.Placed==4 && !loaded.World.ShowNest &&
                loaded.Habitat.Active==0 && loaded.House.SamePlan(old) && loaded.House.Stage==4,"extension save and scene queue round trip");
            loaded.World.Parcels&=~WorldState.Cake;test(loaded.World.First==WorldState.Bloom,"bloom next");
            loaded.World.Parcels&=~WorldState.Bloom;test(loaded.World.First==WorldState.Ball,"toy after gifts");
            NestPreview(art,loaded,output);
            Clothing(art,output,test);
            Console.WriteLine("7.5 world scenes, 3 visitors, gifts, preserved layouts and portable nest placement OK");
        }
        internal static void Live(Desktop host,Action<bool,string> test)
        {
            var b=host.Buddy;var world=b.Book.World;
            int points=b.Book.Points;
            host.ToggleNest();test(host.NestVisible && host.VisiblePieces==4,"four independent nest windows");
            host.HideFor(1);test(host.VisiblePieces==0 && host.NestVisible,"hide while retaining preference");
            host.Reveal();host.WorldTick(host.WorldClock);
            test(host.VisiblePieces==4,"reveal nest");
            host.TestPiece(1);test(b.Asleep,"bed sends fox to sleep");
            host.TestPiece(1);test(!b.Asleep,"second bed tap wakes it");
            host.TestPiece(2);test(b.Action==Move.Belly,"roll on the rug");
            host.TestPiece(0);test(host.House!=null,"door enters house");
            host.WorldTick(host.WorldClock);
            Click(host.House,"Explore");Click(host.House,"BringBall");
            test(host.House==null && world.First==WorldState.Ball,"carry toy to desktop");
            long t=host.WorldClock+10000;
            b.Busy=false;b.Play(Move.Idle,t);host.WorldTick(t);
            test(b.Action==Move.Fetch && world.First==0,"fetch starts before the toy");
            host.WorldTick(t+Animation.Get(Move.Fetch).Duration+50);
            test(host.Playing && host.TestObject.Kind==0,"draggable yarn arrives");
            host.StopPlay();world.PackTreat(0);world.PackFlower(1);
            b.Play(Move.Idle,t);host.WorldTick(t+20000);
            test(b.Action==Move.Share && world.First==WorldState.Bloom,"pastry once");
            b.Play(Move.Idle,t);host.WorldTick(t+30000);
            test(b.Action==Move.FlowerGift && world.First==0 && b.Book.Points==points,"flower once, no extra progress");
            b.Play(Move.Idle,host.WorldClock);host.ToggleNest();
            test(!host.NestVisible && host.VisiblePieces==0,"nest closes");
        }
    }
}
