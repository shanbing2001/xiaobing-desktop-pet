using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using Forms=System.Windows.Forms;

namespace Xiaobing
{
    // Only a single 64-DIP surface exists on the desktop. It never takes key
    // focus and captures the pointer only during an explicit left-button drag.
    internal sealed class PlayItem : Window
    {
        readonly Image icon;
        readonly RotateTransform tilt=new RotateTransform();
        readonly ScaleTransform stretch=new ScaleTransform();
        internal PlayItem(int index)
        {
            Title="小冰 · "+PlayArt.Names[index];
            WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;Topmost=true;
            ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;ShowActivated=false;
            WindowStartupLocation=WindowStartupLocation.Manual;
            Width=Height=PlayBody.Radius*2;
            var turns=new TransformGroup();turns.Children.Add(stretch);turns.Children.Add(tilt);
            icon=new Image{Source=PlayArt.Get(index),Width=56,Height=56,Stretch=Stretch.Uniform,
                RenderTransform=turns,RenderTransformOrigin=new Point(.5,.5),Cursor=Cursors.Hand};
            AutomationPropertiesName(icon,PlayArt.Names[index]);
            var layer=new Grid();
            layer.Children.Add(new System.Windows.Shapes.Ellipse{Width=50,Height=50,Fill=PlayArt.Ink("#01000000"),Cursor=Cursors.Hand});
            layer.Children.Add(icon);Content=layer;
            SourceInitialized+=delegate
            {
                var source=(HwndSource)PresentationSource.FromVisual(this);
                source.AddHook(NoActivation);
            };
#if VERIFY
            Opacity=0;
#endif
        }
        static void AutomationPropertiesName(Image target,string name)
        {
            System.Windows.Automation.AutomationProperties.SetName(target,name);
        }
        static IntPtr NoActivation(IntPtr hwnd,int msg,IntPtr w,IntPtr l,ref bool handled)
        {
            if(msg==0x21){handled=true;return (IntPtr)3;}
            return IntPtr.Zero;
        }
        internal void Place(PlayBody obj)
        {
            double x=obj.Position.X-PlayBody.Radius,y=obj.Position.Y-PlayBody.Radius;
            if(Left!=x)Left=x;if(Top!=y)Top=y;
            if(tilt.Angle!=obj.Spin)tilt.Angle=obj.Spin;
            if(stretch.ScaleX!=obj.ScaleX)stretch.ScaleX=obj.ScaleX;
            if(stretch.ScaleY!=obj.ScaleY)stretch.ScaleY=obj.ScaleY;
            if(icon.Opacity!=obj.Glow)icon.Opacity=obj.Glow;
        }
    }

    internal sealed partial class Desktop
    {
        PlayItem item;
        PlayBody token;
        readonly Gaze watching=new Gaze();
        long playingSince,mealSince=-1,playScreenCheck;
        bool playNoted;
        internal bool Playing {get{return token!=null;}}
        internal void StartPlay(int index)
        {
            if(index<0 || index>=PlayArt.Names.Length || retired || closing || Away)return;
            StopPlay();
            if(Passing){buddy.Say("先关闭鼠标穿透再来玩吧",Now,3000,true);return;}
            if(buddy.FocusEnd!=0 && index<5){buddy.Say("等专注结束，我们再玩",Now,2600,true);return;}
            if(view.Fox.IsMouseCaptured || buddy.Stroking || bodyDown)return;
            ReturnToRest();
            var area=NearPet();if(area.Width<150 || area.Height<150)return;
            var center=new Point(Left+Width*.5-7*view.Scale,Top+PetView.TopSpace+114*view.Scale);
            long t=Now;
            var obj=new PlayBody(index,area,center,view.Scale,t);
            token=obj;playNoted=false;mealSince=-1;playingSince=t;playScreenCheck=t+1000;
            watching.Reset();cursorPass.Reset();hoverSince=-1;
            var host=new PlayItem(index){Owner=this};
            item=host;
            host.PreviewMouseRightButtonDown+=delegate(object sender,MouseButtonEventArgs args)
            {args.Handled=true;if(item==host)StopPlay();};
            host.PreviewMouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs args)
            {
                args.Handled=true;
                if(host!=item || Passing || Away || !host.CaptureMouse())return;
                obj.Grab(CursorLocation(),Now);
                activeThrough=Math.Max(activeThrough,Now+600);
            };
            host.PreviewMouseMove+=delegate
            {
                if(item!=host || !obj.Held || !host.IsMouseCaptured)return;
                obj.Pull(CursorLocation(),Now);host.Place(obj);
            };
            host.PreviewMouseLeftButtonUp+=delegate(object sender,MouseButtonEventArgs args)
            {
                args.Handled=true;
                if(item==host && obj.Held)DropPlay(Now);
            };
            host.LostMouseCapture+=delegate
            {
                if(host==item && obj.Held && !host.IsMouseCaptured)StopPlay();
            };
            host.Closed+=delegate {if(item==host){item=null;token=null;}};
            buddy.Play(Move.Idle,t);
            buddy.Say(obj.Food?"拖到嘴边，松开就好啦":"拖着玩，右键收起来",t,3700,false);
            view.SetGift(null);host.Place(obj);host.Show();
        }

        void DropPlay(long t)
        {
            DropAt(CursorLocation(),t);
        }
#if VERIFY
        internal PlayBody TestObject {get{return token;}}
        internal void TestDrop(Point target,long t){DropAt(target,t);}
#endif
        void DropAt(Point target,long t)
        {
            var obj=token;
            if(obj==null || !obj.Held)return;
            if(Passing || Away || closing || retired){StopPlay();return;}
            bool eaten=obj.Release(target,t);
            if(item.IsMouseCaptured)item.ReleaseMouseCapture();
            if(eaten)
            {
                StopPlay();
                buddy.Play(PlayArt.Meals[obj.Kind-5],t);
                return;
            }
            if(obj.Food)buddy.Say("靠近我的小鼻子再松开哦",t,2300,false);
            else if(!playNoted){playNoted=true;buddy.ToyPlayed(obj.Kind);}
            activeThrough=Math.Max(activeThrough,t+700);
        }

        internal void StopPlay()
        {
            var surface=item;
            if(surface==null)return;
            item=null;token=null;watching.Reset();mealSince=-1;hoverSince=-1;
            visitAfter=Now+2000;
            if(surface.IsMouseCaptured)surface.ReleaseMouseCapture();
            surface.Close();
            if(!retired && !closing)buddy.Contact(Now);
        }

        internal bool StepPlay(long t)
        {
            var obj=token;if(obj==null)return false;
            if(Passing || Away || retired || closing || obj.Expired(t) || buddy.Busy || buddy.Stroking ||
                view.Fox.IsMouseCaptured || visit.Active || trip.Active || buddy.Asleep || bodyDown ||
                t>=playScreenCheck && obj.Area!=NearPet())
            {
                StopPlay();return false;
            }
            if(t>=playScreenCheck)playScreenCheck=t+1000;
            if(obj.Held && (Forms.Control.MouseButtons&Forms.MouseButtons.Left)==0)
            {
                DropPlay(t);if(token==null)return false;
            }
            if(obj.Held || obj.Active)activeThrough=Math.Max(activeThrough,t+200);
            bool hit=obj.Advance(t);
            item.Place(obj);
            // Keep real timers advancing, but suspend autonomous activities,
            // gesture recognition and avoidance during these explicit games.
            var idle=buddy.Action==Move.Idle;
            if(hit && idle)
            {
                if(!playNoted){playNoted=true;buddy.ToyPlayed(obj.Kind);}
                buddy.Play(obj.Kind==1?Move.Pounce:obj.Kind==4?Move.Jump:Move.Paw,t);
                if(t-playingSince>4000)buddy.Say(obj.Kind==4?"接住一颗小星星":"碰到啦！",t,1150,false);
            }
            Frame shown;
            buddy.Busy=true;
            try{shown=buddy.Tick(t,null,null);}
            finally{buddy.Busy=false;}
            if(!obj.InMouth)mealSince=-1;
            string line=buddy.Line(t);
            if(buddy.Action==Move.Idle)
            {
                if(obj.InMouth)
                {
                    if(mealSince<0)mealSince=t;
                    shown=t-mealSince<370?Animation.At(Move.Munch,t-mealSince):new Frame(Animation.Get(Move.Munch).Row,3);
                    if(buddy.Talk)line="啊呜，松开吧！";
                }
                else
                {
                    var distance=obj.Position-obj.Mouth;
                    watching.Sample(distance.X/view.Scale,distance.Y/view.Scale+20,t);
                    if(watching.Current>=0)shown=Frame.Look(watching.Current);
                }
            }
            RenderPose(shown,line,false);return true;
        }
    }
}
