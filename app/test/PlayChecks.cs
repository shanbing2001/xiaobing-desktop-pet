using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class PlayChecks
    {
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            var room=new Rect(-1500,-200,1380,940);var mouth=new Point(-499,616);
            double[] sizes={.4,.56,.93,1.0,1.26,1.8};
            foreach(double s in sizes)
            for(int i=0;i<9;i++)
            {
                var o=new PlayBody(i,room,mouth,s,0);
                test(!o.Held && room.Contains(o.Position) && !o.OverMouth(o.Position),"staging "+i);
                test(PlayArt.Get(i).IsFrozen && PlayArt.Get(i)==PlayArt.Get(i),"shared image "+i);
                o.Grab(o.Home,10);test(o.Held && !o.Expired(65000),"hold exemption");
                o.Pull(new Point(-2200,150),65);test(o.Position.X==room.Left+PlayBody.Radius,"left edge safe");
                o.Pull(new Point(-200,300),98);test(o.Speed.Length<=1651,"throw clamp");
                test(!o.Release(new Point(-190,305),121),"miss");
                test(!o.Expired(45120) && o.Expired(45121),"idle expiry");
                for(int tick=121;tick<6400;tick+=29)
                {
                    o.Advance(tick);
                    test(room.Contains(new Rect(o.Position.X-32,o.Position.Y-32,64,64)),"within display "+i);
                }
                if(o.Food)
                {
                    test((o.Position-o.Home).Length<1,"food returns to tray");
                    o.Grab(o.Position,6600);o.Pull(mouth,6700);
                    test(o.InMouth && o.Release(mouth,6800) && !o.Release(mouth,6801),"single food drop");
                }
                if(o.Orb)test(o.Bounces>=1,"orb bounces");
                if(i<5)
                {
                    var tap=new PlayBody(i,room,mouth,s,0);
                    tap.Grab(tap.Home,5);tap.Release(tap.Home,30);
                    int hits=0;
                    for(int t=31;t<4600;t+=21)if(tap.Advance(t))hits++;
                    test(hits>0 && hits<=4,"tap reaches fox "+i+" "+s);
                    o.Grab(o.Position,7000);
                    o.Pull(mouth,7100);
                    test(o.Advance(7100) && !o.Advance(9000),"only one touch while held");
                }
            }
            var g=new PlayGestures();
            for(int i=0;i<11;i++)test(g.Sample(5,-65,i*100)==Move.Idle,"wait overhead");
            test(g.Sample(6,-64,1100)==Move.Beg,"ask for pats");
            test(g.Sample(6,-64,2100)==Move.Idle,"no repeated begging");
            g=new PlayGestures();g.Sample(-230,55,0);g.Sample(-44,9,100);g.Sample(-43,12,210);
            test(g.Sample(-42,9,420)==Move.Startle,"startled then peek");
            g=new PlayGestures();g.Sample(-200,22,0);g.Sample(-61,5,110);g.Sample(80,20,170);
            test(g.Sample(240,12,310)==Move.Idle,"fast crossing reserved");
            foreach(double sign in new double[]{1,-1})
            {
                g=new PlayGestures();
                for(int i=0;i<10;i++)test(g.Sample(sign*(98+i*10),12,i*65)==Move.Idle,"slow approach");
                test(g.Sample(sign*198,14,650)==(sign<0?Move.Left:Move.Right),"slow follow");
            }
            var fox=new Companion();
            var w=new PlayWindow(art,fox,room);
            w.Root.Measure(new Size(632,470));w.Root.Arrange(new Rect(0,0,632,470));w.Root.UpdateLayout();
            var bmp=new RenderTargetBitmap(632,470,96,96,PixelFormats.Pbgra32);bmp.Render(w.Root);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bmp));
            using(var stream=File.Create(Path.Combine(output,"PlayBox.png")))encoder.Save(stream);
            test(w.Choices.Length==9 && w.Selected==-1 && w.Width==632,"picker");
            w.Choices[8].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            test(w.Selected==8,"select sundae");
            var compact=new PlayWindow(art,fox,new Rect(0,0,500,360));
            test(compact.Width<=485 && compact.Height<=345,"compact picker");compact.Close();
            Console.WriteLine("Five desktop toys, four food targets, containment, collisions and pointer reactions OK");
        }
        internal static void Live(Desktop pet,Action<bool,string> test)
        {
            int meals=pet.Buddy.Book.Page.Meals;
            pet.StartPlay(5);
            test(pet.Playing && pet.TestObject.Food,"desktop food");
            var food=pet.TestObject;var time=food.LastTouch;
            food.Grab(food.Position,time+1);pet.TestDrop(food.Home,time+75);
            test(pet.Playing && pet.Buddy.Book.Page.Meals==meals,"miss is free");
            food.Grab(food.Position,time+100);pet.TestDrop(food.Mouth,time+300);
            test(!pet.Playing && pet.Buddy.Action==Move.Berry && pet.Buddy.Book.Page.Meals==meals+1,"one meal");
            pet.StartPlay(6);pet.HideFor(2);
            test(!pet.Playing && pet.Away,"full concealment");pet.Reveal();
            pet.StartPlay(7);test(pet.Playing,"new food");pet.StopPlay();pet.StopPlay();
            test(!pet.Playing,"idempotent close");
        }
    }
}
