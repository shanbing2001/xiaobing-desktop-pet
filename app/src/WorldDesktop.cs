using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Xiaobing
{
    // Small, independent hit surfaces. No transparent desktop-sized window.
    internal sealed class NestPiece : Window
    {
        static readonly string[] names={"小门 · 回家","小床 · 睡觉或叫醒","星星毯 · 打滚","玩具篮 · 叼毛线球"};
        internal static readonly Size[] Sizes={new Size(77,90),new Size(124,72),new Size(124,53),new Size(91,67)};
        internal NestPiece(int index,ImageSource source)
        {
            Title="小冰的"+names[index];
            WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;Topmost=true;
            ShowActivated=false;ShowInTaskbar=false;ResizeMode=ResizeMode.NoResize;
            WindowStartupLocation=WindowStartupLocation.Manual;
            Width=Sizes[index].Width;Height=Sizes[index].Height;
            Cursor=Cursors.Hand;
            var image=new Image{Source=source,Stretch=Stretch.Fill,ToolTip=names[index]+"\n拖动摆放   ·   右键收起整个小窝"};
            RenderOptions.SetBitmapScalingMode(image,BitmapScalingMode.HighQuality);
            System.Windows.Automation.AutomationProperties.SetName(image,Title);
            Content=image;
            SourceInitialized+=delegate {((HwndSource)PresentationSource.FromVisual(this)).AddHook(NoActivation);};
#if VERIFY
            Opacity=0;
#endif
        }
        static IntPtr NoActivation(IntPtr hwnd,int msg,IntPtr w,IntPtr l,ref bool handled)
        {
            if(msg==0x0021){handled=true;return (IntPtr)3;}
            return IntPtr.Zero;
        }
        internal static DrawingImage Door(RoomArt art)
        {
            var arch=Geometry.Parse("M9,169 L9,75 A66,66 0 1 1 141,75 L141,169 Z");
            var group=new DrawingGroup();
            using(var d=group.Open())
            {
                d.PushClip(arch);
                d.DrawImage(art.Room,new Rect(-18,6,251,167));
                d.DrawRectangle(PlayArt.Ink("#79342956"),null,new Rect(0,0,150,170));
                d.DrawImage(art.Icon(3,null),new Rect(29,94,91,53));
                d.DrawGeometry(PlayArt.Ink("#CD7844"),new Pen(PlayArt.Ink("#693D32"),4),
                    Geometry.Parse("M6,7 L50,28 50,151 6,174Z"));
                d.DrawEllipse(Brushes.Gold,new Pen(Brushes.SaddleBrown,2),new Point(39,99),6,7);
                d.Pop();
                d.DrawGeometry(null,new Pen(PlayArt.Ink("#693D32"),16),arch);
                d.DrawGeometry(null,new Pen(PlayArt.Ink("#F2BC7F"),10),arch);
                d.DrawRoundedRectangle(PlayArt.Ink("#EAB16A"),new Pen(PlayArt.Ink("#774130"),3),new Rect(0,164,150,13),5,5);
                d.DrawImage(PlayArt.Get(4),new Rect(48,-2,54,54));
            }
            var icon=new DrawingImage(group);icon.Freeze();return icon;
        }
        internal static DrawingImage Toys(Sprites art)
        {
            var group=new DrawingGroup();
            using(var d=group.Open())
            {
                d.DrawImage(art.Basket,new Rect(0,35,120,66));
                d.DrawImage(PlayArt.Get(0),new Rect(11,2,72,72));
                d.DrawImage(PlayArt.Get(3),new Rect(58,16,53,53));
                d.PushClip(new RectangleGeometry(new Rect(0,66,120,38)));
                d.DrawImage(art.Basket,new Rect(0,35,120,66));d.Pop();
            }
            var icon=new DrawingImage(group);icon.Freeze();return icon;
        }
    }

    internal sealed partial class Desktop
    {
        NestPiece[] pieces;
        WorldState World {get{return buddy.Book.World;}}
        Rect nestArea;
        long checkNest,worldDue,bringAt;
        Image doorImage;
        bool throughDoor;
        internal bool NestVisible {get{return World.ShowNest;}}
        internal void ToggleNest()
        {
            World.ShowNest=!World.ShowNest;
            buddy.Save();
            if(!World.ShowNest)PutAwayPieces();
            else if(!Away && !Passing)SetUpNest(Now);
        }
        void PutAwayPieces()
        {
            if(pieces==null)return;
            var items=pieces;pieces=null;
            foreach(var w in items)if(w!=null)w.Close();
        }
        internal void CloseNest()
        {
            PutAwayPieces();bringAt=0;
            if(doorImage!=null)
            {
                throughDoor=false;
                view.Children.Remove(doorImage);doorImage=null;
                view.Fox.ClearValue(FrameworkElement.LayoutTransformProperty);
            }
        }
        void SetUpNest(long t)
        {
            if(pieces!=null && t<checkNest)return;
            checkNest=t+1250;
            Rect area=NearPet();
            if(pieces!=null && area==nestArea)return;
            PutAwayPieces();nestArea=area;
            bool putLeft=Left-area.Left>area.Right-Left-Width;
            double origin=Clamp(putLeft?Left-247:Left+Width+9,area.Left,area.Right-237);
            double floor=Clamp(Top+Height-5,area.Top+163,area.Bottom);
            var home=art.Interior;
            ImageSource[] pics={NestPiece.Door(home),home.Icon(3,buddy.Book.House),home.Icon(7,buddy.Book.House),NestPiece.Toys(art)};
            Point[] anchors={new Point(origin+13,floor-159),new Point(origin+102,floor-137),
                new Point(origin+101,floor-55),new Point(origin+4,floor-67)};
            pieces=new NestPiece[4];
            for(int i=0;i<4;i++)
            {
                int key=i;
                var start=World.Position(i,area,NestPiece.Sizes[i],anchors[i]);
                var w=new NestPiece(i,pics[i]){Owner=this,Left=start.X,Top=start.Y};
                pieces[i]=w;WirePiece(w,key,area);w.Show();
            }
        }
        void WirePiece(NestPiece piece,int i,Rect area)
        {
            Point pressed=new Point(),origin=new Point();
            bool moved=false;
            piece.PreviewMouseRightButtonDown+=delegate(object sender,MouseButtonEventArgs e)
            {
                e.Handled=true;
                if(pieces!=null && pieces[i]==piece)ToggleNest();
            };
            piece.PreviewMouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e)
            {
                e.Handled=true;
                if(!piece.CaptureMouse())return;
                moved=false;pressed=CursorLocation();origin=new Point(piece.Left,piece.Top);
            };
            piece.PreviewMouseMove+=delegate
            {
                if(!piece.IsMouseCaptured || Locked || Passing || Away)return;
                var diff=CursorLocation()-pressed;
                if(!moved && diff.Length<5)return;
                moved=true;
                piece.Left=Clamp(origin.X+diff.X,area.Left,area.Right-piece.Width);
                piece.Top=Clamp(origin.Y+diff.Y,area.Top,area.Bottom-piece.Height);
            };
            piece.PreviewMouseLeftButtonUp+=delegate(object sender,MouseButtonEventArgs e)
            {
                e.Handled=true;
                if(!piece.IsMouseCaptured)return;
                piece.ReleaseMouseCapture();
                if(pieces==null || Away || Passing || pieces[i]!=piece)return;
                if(moved)
                {
                    World.Place(i,area,NestPiece.Sizes[i],new Point(piece.Left,piece.Top));buddy.Save();
                }
                else if((pressed-CursorLocation()).Length<6)UsePiece(i);
            };
        }
        void UsePiece(int i)
        {
            if(House!=null || Away || Passing || closing || retired)return;
            if(i==0){OpenHouse();return;}
            DismissMenu();StopPlay();ReturnToRest();
            long t=Now;
            if(buddy.FocusEnd!=0){buddy.Say("专注结束后再玩吧",t,2600,true);return;}
            if(i==1)buddy.Play(buddy.Asleep?Move.Wake:Move.Sleep,t);
            if(i==2)
            {
                buddy.Play(Move.Belly,t);buddy.Say("滚一圈，尾巴全是星星！",t,2450,false);
            }
            if(i==3)FetchBall(t);
        }
        void FetchBall(long t)
        {
            buddy.Play(Move.Fetch,t);buddy.Say("毛线球来啦，接住！",t,2250,false);
            bringAt=t+Animation.Get(Move.Fetch).Duration;
        }
        // The entrance uses its own short layout animation. Leave the pose,
        // pointer transform, saved coordinates and desktop scale untouched.
        void Door(bool enter)
        {
            if(throughDoor==enter)return;
            throughDoor=enter;
            if(enter && doorImage==null)
            {
                doorImage=new Image{Source=NestPiece.Door(art.Interior),Opacity=0,Width=view.Fox.Width*.78,Height=view.Fox.Height*.89,
                    VerticalAlignment=VerticalAlignment.Bottom,HorizontalAlignment=HorizontalAlignment.Center,IsHitTestVisible=false};
                view.Children.Insert(0,doorImage);
                view.Fox.LayoutTransform=new ScaleTransform(1,1);
            }
            var scale=view.Fox.LayoutTransform as ScaleTransform;
            if(doorImage==null || scale==null)return;
            var motion=new DoubleAnimation(enter?.19:1,new Duration(TimeSpan.FromMilliseconds(480)))
                {EasingFunction=new CubicEase{EasingMode=EasingMode.EaseInOut}};
            var glow=new DoubleAnimation(enter?1:0,new Duration(TimeSpan.FromMilliseconds(470)));
            if(!enter)glow.Completed+=delegate {if(!throughDoor && doorImage!=null)
            {
                view.Children.Remove(doorImage);doorImage=null;
                view.Fox.ClearValue(FrameworkElement.LayoutTransformProperty);
            }};
            doorImage.BeginAnimation(UIElement.OpacityProperty,glow);
            scale.BeginAnimation(ScaleTransform.ScaleXProperty,motion);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty,motion);
        }
        internal void LeaveWorld(HouseWindow exited)
        {
            if(closing || retired)return;
            Door(false);worldDue=Now+520;
            if(World.First!=0 && buddy.Asleep)buddy.Play(Move.Wake,Now);
        }
        internal void WorldTick(long t)
        {
            if(Away || closing || retired || Passing){CloseNest();return;}
            Door(House!=null);
            if(NestVisible && (pieces!=null || !buddy.Busy))SetUpNest(t);
            if(pieces!=null)
            {
                bool visible=NestVisible && House==null && Extra==null && Studio==null && Court==null && Journal==null && Settings==null && menu==null;
                foreach(var piece in pieces)if(piece.IsVisible!=visible){if(visible)piece.Show();else piece.Hide();}
            }
            if(bringAt>0)
            {
                if(House!=null || Playing || buddy.FocusEnd!=0 || buddy.Action!=Move.Fetch && buddy.Action!=Move.Idle)
                    bringAt=0;
                else if(t>=bringAt && !buddy.Busy && !buddy.RespondingToTouch(t))
                {
                    bringAt=0;StartPlay(0);
                }
                return;
            }
            int parcel=World.First;
            if(parcel==0 || t<worldDue || buddy.Busy || buddy.FocusEnd!=0 || buddy.Action!=Move.Idle ||
                Playing || visit.Active || trip.Active || buddy.Stroking || buddy.RespondingToTouch(t) || buddy.Line(t)!="")return;
            if(parcel==WorldState.Ball)FetchBall(t);
            else
            {
                bool pastry=parcel==WorldState.Cake;
                var move=pastry?Move.Share:Move.FlowerGift;
                buddy.Play(move,t);
                buddy.Say(pastry?"留给你的"+HabitatState.Recipes[World.Recipe]+"！":
                    World.Flower==3?"草莓熟啦，送你一朵花":"我们的"+HabitatState.Varieties[World.Flower]+"开啦！",t,3200,false);
                worldDue=t+Math.Max(3500,Animation.Get(move).Duration+250);
            }
            World.Parcels&=~parcel;buddy.Save();
        }
#if VERIFY
        internal int VisiblePieces {get{return pieces!=null && pieces[0].IsVisible?pieces.Length:0;}}
        internal void TestPiece(int i){UsePiece(i);}
        internal long WorldClock {get{return Now;}}
#endif
    }
}
