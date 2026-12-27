using System;
using System.Windows;
using Pixel=System.Drawing.Point;
using Forms=System.Windows.Forms;

namespace Xiaobing
{
    internal static class Interaction1053Checks
    {
        internal static void Run(Action<bool,string> check)
        {
            int egg;
            foreach(int frame in new[]{8,16,32,64}){
                var p=new Pointer102();
                bool early=false,found=false;
                for(int t=0;t<=600;t+=frame)
                    early|=p.Watch(-18+t*.06,95,Spot102.Front,t,false,out egg)!=Move.Idle;
                for(int t=600+frame;t<1400;t+=frame)
                    found|=p.Watch(18+Math.Sin(.04*t),95,Spot102.Front,t,false,out egg)==Move.Paw && egg==0;
                check(!early && found,"paw requires a dwell, tolerates tremor "+frame);

                p=new Pointer102();
                for(int t=0;t<4400;t+=frame){
                    p.Watch(35+t*.025,0,Spot102.None,t,true,out egg);
                    p.Update(t,true,false,false);
                }
                check(p.LookX>.96,"subpixel sweep continues to engage gaze "+frame);
                for(int t=4400;t<8800;t+=frame){
                    p.Watch(145,0,Spot102.None,t,true,out egg);
                    p.Update(t,true,false,false);
                }
                check(Math.Abs(p.LookX)<.01,"stopped cursor releases gaze "+frame);

                double speed=0,travel=0;
                for(int t=0;t<320;t+=frame)
                    travel+=Desktop.PawDistance(1000-travel,frame,ref speed);
                double expected=.39*(320-95*(1-Math.Exp(-320/95.0)));
                check(Math.Abs(travel-expected)<.00001,"cadence-independent paw acceleration "+frame);
                if(frame==16)Console.WriteLine("Paw displacement at 320 ms: "+travel.ToString("F3")+" DIP");
            }
            var moving=new Pointer102();bool sniffed=false;
            for(int t=0;t<=420;t+=20)
                sniffed|=moving.Watch(t%40==0?6:-6,14,Spot102.Nose,t,false,out egg,new Point(92,103))==Move.Sniff;
            check(sniffed,"breathing and head motion do not break a real dwell");
            var quiet=new Pointer102();bool repeated=false;
            for(int t=0;t<=900;t+=20)
                repeated|=quiet.Watch(0,95,Spot102.Front,t,t>=320 && t<=480,out egg)!=Move.Idle;
            check(!repeated,"a muted interval discards the prior dwell");
            var g=new Gestures();
            bool falseSniff=false;
            for(int t=0;t<600;t+=20)falseSniff|=g.Capture(-9+t*.04,8,t)==Move.Sniff;
            check(!falseSniff && g.Capture(14,8,2400)==Move.Idle && g.Capture(14,8,2840)==Move.Sniff,
                "legacy sniff ignores pass and gap but accepts a stable hand");
            var scarf=new Pointer102();
            int result=-1;
            foreach(long stamp in new long[]{100,3520,4070,4670}){
                if(stamp==3520){scarf.Start(Spot102.Chest,2900);scarf.Release(2950,0,false,false,false);}
                scarf.Start(Spot102.Scarf,stamp);scarf.Travel(7,0,stamp+100,0);
                result=scarf.Release(stamp+160,0,false,false,false);
            }
            check(result==4,"a new three-tug sequence gets its full window");
            Desktop.CheckPointer1053(check);
            Console.WriteLine("Pointer: dwell, tracking, drag, release, scarf, paw and capture checks passed");
        }
    }

    internal sealed partial class Desktop
    {
        // Synthetic input only. The WPF host is never shown and VERIFY writes
        // its diary in the isolated test directory. No cursor is repositioned.
        void StartTestHand1053(Spot102 spot,Pixel at,long time)
        {
            BeginTouch(90,140,at,time);buddy.StartHand(90,140,time);
            press=at;tap=TouchMap102.Action(spot);bodyDown=true;gestureBlocked=false;
            grabX=at.X/dpiX-Left;grabY=at.Y/dpiY-Top;
            buddy.Pointer102.Start(spot,time);buddy.Pointer102.Look110=buddy.LookCode110;
        }
        internal static void CheckPointer1053(Action<bool,string> check)
        {
            var d=new Desktop{Opacity=0,Left=500,Top=180};
            try{
                d.buddy.Book.Dawn.Details=d.buddy.Book.Seven.Motion=true;
                var p=d.buddy.Pointer102;
                d.StartTestHand1053(Spot102.Front,new Pixel(600,280),0);
                Rect area=new Rect(0,0,500+d.Width,900);
                for(int i=20;i<70;i++)d.LeadTo1053(new Pixel(790,280),area,i*20);
                check(d.Left==500 && !d.buddy.Running && !d.LeadingPaw && p.Run==0,
                    "blocked paw does not run in place");
                for(int i=70;i<83;i++)d.LeadTo1053(new Pixel(790,430),area,i*20);
                check(d.Left==500 && d.Top>180 && d.LeadingPaw && d.buddy.Running,
                    "can walk parallel to a blocked edge");
                for(int i=83;i<200;i++)d.LeadTo1053(new Pixel(790,430),area,i*20);
                check(Math.Abs(d.Top-330)<=2 && !d.buddy.Running && p.Run==0 && d.lastStep102.LengthSquared==0,
                    "settled feet discard velocity");
                d.CancelPointer1053();
                check(!d.HasPointer1053 && !p.Down && d.coastAt102<0,"cancelled lead has no momentum");
                d.Left=-1200;d.Top=-300;
                d.StartTestHand1053(Spot102.Front,new Pixel(-1100,-200),0);
                var negativeArea=new Rect(-1200,-300,1200,900);
                for(int t=400;t<850;t+=16)d.LeadTo1053(new Pixel(-1190,-295),negativeArea,t);
                check(d.Left==-1200 && d.Top==-300 && !d.buddy.Running && !d.LeadingPaw,
                    "left and top limits on a negative-coordinate screen");
                d.CancelPointer1053();

                var v=new Vector(.4,0);var far=new Vector(200,0);
                check(ReleaseTravel1053(v,far,12,1).Length==18 && ReleaseTravel1053(v,far,12,.4).Length<=7.201,
                    "moving release has bounded follow-through");
                check(ReleaseTravel1053(v,new Vector(4,0),12,1).Length==4 &&
                    ReleaseTravel1053(v,-far,12,1).Length==0 && ReleaseTravel1053(v,far,90,1).Length==0 &&
                    ReleaseTravel1053(v,far,70,1).Length<ReleaseTravel1053(v,far,40,1).Length,
                    "stop at the hand, reject reversal and stale motion");
                foreach(double dpi in new[]{1,1.25,1.5,2}){
                    d.dpiX=d.dpiY=dpi;
                    foreach(int pct in new[]{40,76,100,180}){
                        d.buddy.D8.ScalePercent=pct;d.SizeToFox();
                        d.Left=-900;d.Top=-120;
                        Pixel at=new Pixel((int)(-800*dpi),(int)(-20*dpi));
                        d.StartTestHand1053(Spot102.Caramel,at,d.Now);
                        int jitter=(int)(3*dpi);
                        Pixel end=new Pixel(at.X+jitter,at.Y-jitter);
                        d.TrackPointer1053(end);
                        check(!d.dragging && p.TapPin110(p.DownAt+140,d.buddy.LookCode110),"DPI-safe pin "+dpi+" "+pct);
                        d.CancelPointer1053();
                        d.StartTestHand1053(Spot102.Scarf,at,d.Now);
                        d.TrackPointer1053(new Pixel(at.X+2,at.Y+2));
                        check(!d.ScarfTug1053 && !d.dragging,"scarf tolerates click jitter "+dpi+" "+pct);
                        d.CancelPointer1053();
                    }
                }
                d.dpiX=d.dpiY=1;
                d.buddy.D8.ScalePercent=100;d.SizeToFox();
                var screen=Forms.Screen.PrimaryScreen.WorkingArea;
                d.Left=screen.X+40;d.Top=screen.Y+40;
                var start=new Pixel(screen.X+145,screen.Y+175);
                var finish=new Pixel(start.X+35,start.Y+25);
                int picks=d.buddy.Book.Page.Picks,belly=d.buddy.Book.Page.Belly;
                d.buddy.D8.Theme=4;
                d.StartTestHand1053(Spot102.Belly,start,d.Now);
                d.CancelPointer1053();d.FinishPointer1053(start);
                check(d.buddy.Book.Page.Belly==belly && !d.HasPointer1053 && !p.Down && (d.buddy.S100.NativeEggs&(1<<6))==0,
                    "losing capture does not trigger a panda roll");
                d.buddy.D8.Theme=0;
                d.StartTestHand1053(Spot102.Belly,start,d.Now);
                d.FinishPointer1053(finish);d.CancelPointer1053();d.FinishPointer1053(finish);
                check(!d.HasPointer1053 && d.buddy.Action==Move.Land && d.buddy.Book.Page.Picks==picks+1 &&
                    d.buddy.Book.Page.Belly==belly,"coalesced release is one drag, never a tap");
                d.Options.Locked=true;
                d.StartTestHand1053(Spot102.Belly,start,d.Now);
                d.FinishPointer1053(finish);
                check(d.buddy.Book.Page.Belly==belly && d.buddy.Book.Page.Picks==picks+1,"locked drag is not a tap");
                d.Options.Locked=false;
                d.dpiX=d.dpiY=1.5;
                d.StartTestHand1053(Spot102.Caramel,start,d.Now);
                d.TrackPointer1053(new Pixel(start.X+10,start.Y));
                check(d.dragging,"6.67 sprite pixels no longer fall between tap and drag");
                d.CancelPointer1053();
                d.dpiX=d.dpiY=1;
                d.buddy.Book.Wear=16;d.buddy.D8.ScalePercent=40;d.SizeToFox();
                d.StartTestHand1053(Spot102.Caramel,start,d.Now);
                d.FinishPointer1053(new Pixel(start.X+3,start.Y+3));
                check(d.buddy.Action==Move.Offer,"small caramel bag still responds after tremor");
                d.buddy.Book.Wear=0;d.buddy.D8.ScalePercent=100;d.SizeToFox();
                d.StartTestHand1053(Spot102.Scarf,start,d.Now-730);
                Pixel endTug=new Pixel(start.X+7,start.Y+1);
                d.TrackPointer1053(endTug);d.Step();
                check(d.ScarfTug1053 && !d.buddy.BodyHandled,"no cuddle during a scarf pull");
                d.FinishPointer1053(endTug);
                check(d.buddy.Action==Move.Scarf && !p.Down,"scarf tug on release");
                d.StartTestHand1053(Spot102.Chest,start,d.Now-730);d.Step();
                check(d.buddy.BodyHandled && d.buddy.Action==Move.Cuddle,"chest hold still hugs");
                d.FinishPointer1053(start);
            }finally{d.Close();}
        }
    }
}
