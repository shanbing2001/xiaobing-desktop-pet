using System;
using System.Windows;

namespace Xiaobing
{
    internal static class CursorChecks
    {
        static bool Sweep(CursorPass pass,long t,int direction,Action<bool,string> test)
        {
            test(!pass.Sample(-177*direction,12,t),"cursor arms");
            test(!pass.Sample(-45*direction,0,t+70),"cursor crosses face");
            test(!pass.Sample(179*direction,-9,t+150),"cursor waits before chasing");
            for(int i=1;i<6;i++) test(!pass.Sample(190*direction,6,t+150+i*100),"cursor waits for reversal");
            return pass.Sample(190*direction,6,t+750);
        }

        internal static void Run(string output,Action<bool,string> test)
        {
            foreach(int direction in new[]{1,-1})
            {
                var pass=new CursorPass();
                test(Sweep(pass,0,direction,test),"single quick sweep");
                pass.Reset();
                test(!Sweep(pass,119900,direction,test),"cooldown survives interruption");
                test(Sweep(pass,120750,direction,test),"new sweep after two minutes");
            }

            foreach(string reason in new[]{"reverse","jump","height","pause","slow","reset","offscreen"})
            {
                var p=new CursorPass();
                p.Sample(-174,0,0);
                if(reason!="jump")p.Sample(-20,reason=="height"?70:0,90);
                int t=175;
                if(reason=="slow")
                {
                    p.Sample(30,0,190);p.Sample(80,0,285);p.Sample(110,0,355); t=440;
                }
                p.Sample(180,0,t);
                if(reason=="reset")p.Reset();
                if(reason=="reverse")p.Sample(60,0,t+40);
                if(reason=="offscreen")p.Sample(460,0,t+50);
                if(reason=="pause")t+=360;
                for(int i=1;i<=10;i++) test(!p.Sample(185,0,t+100*i),"cursor suppressed "+reason);
            }

            Rect area=new Rect(-1920,-90,1920,1080);
            foreach(double scale in new[]{.6,1,1.5})
            foreach(int direction in new[]{-1,1})
            {
                var v=new Visit();
                Rect window=new Rect(-1000,332,Math.Max(236,192*scale),46+208*scale);
                Point center=new Point(window.X+window.Width/2,window.Y+46+100*scale);
                Point cursor=center+new Vector(direction*184*scale,0);
                test(v.BeginPlay(window,area,cursor,scale,0),"begin short pursuit");
                test(v.Playful && v.Avoid && !v.Nuzzled && v.Active,"no cuddle reward");
                for(int t=0;t<=1300;t+=20)
                {
                    v.Advance(cursor,t);
                    double dx=(v.Position.X-window.X)*direction;
                    test(dx>=0 && dx<88*scale && area.Contains(new Rect(v.Position,window.Size)),"stay in bounds");
                    test(Math.Abs(v.Position.X+window.Width/2-cursor.X)>=123*scale,"leave cursor free");
                    if(t==500)test(dx>=26*scale && v.Position==v.Destination,"pause for paw");
                }
                test(!v.Active && !v.Nuzzled && v.Position==window.Location,"return exactly home");
                test(v.BeginPlay(window,area,cursor,scale,2400),"replay");
                v.Advance(center,2740);
                test(!v.Active && v.Position==window.Location,"clear path if pointer returns");
                test(!v.BeginPlay(window,area,center,scale,3000),"no room");
                test(!v.BeginPlay(window,area,new Point(12,23),scale,3000),"no cross-screen pursuit");
                test(v.Begin(false,window,area,cursor,scale,4200) && !v.Playful && !v.Avoid,"normal visit after pursuit");
                v.Advance(cursor,4500+v.Leg);
                test(v.Nuzzled,"normal nuzzle still works");
            }
        }
    }
}
