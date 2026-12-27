using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class PairsChecks107
    {
        static void Pick(GardenRun g,int i,bool keyboard){
            Point p=GardenPairs107.Center(i);
            if(!keyboard){g.Hover(p.X,p.Y);g.Click(p.X,p.Y);return;}
            var board=(GardenPairs107)g.Extra;
            for(int j=0;j<3 && board.Cursor/4!=i/4;j++)g.Key(Key.Down);
            for(int j=0;j<4 && board.Cursor%4!=i%4;j++)g.Key(Key.Right);
            g.Key(Key.Space);
        }
        static void Render(Sprites art,GardenExtra107 game,string dir,int suit,string mark,bool calm){
            var fox=new Companion();fox.D8.Theme=suit;
            var v=new DrawingVisual();
            using(var dc=v.RenderOpen())game.Draw(dc,art,fox,calm);
            var b=new RenderTargetBitmap(672,378,96,96,PixelFormats.Pbgra32);b.Render(v);
            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));
            using(var f=File.Create(Path.Combine(dir,"Pairs107-"+mark+".png")))enc.Save(f);
        }
        internal static void Run(Sprites art,string dir,Action<bool,string> test){
            for(int seed=0;seed<96;seed++){
                var g=new GardenRun(GameKind.Pairs,seed);
                var b=(GardenPairs107)g.Extra;
                int[] a=new int[6],c=new int[6];
                for(int i=0;i<12;i++){
                    int id=b.Card(i);
                    if(a[id]==0)a[id]=i+1;else c[id]=i+1;
                }
                for(int k=0;k<6;k++)test(a[k]>0 && c[k]>a[k],"exactly six pairs");
                g.Key(Key.H);test(!b.Peek,"peek blocked before start");
                g.Start();
                g.Key(Key.Left);g.Key(Key.Up);test(b.Cursor==11,"cursor wraps");
                g.Key(Key.Down);g.Key(Key.Right);test(b.Cursor==0,"cursor wraps forward");
                g.Click(210,25);g.Click(-10,0);
                if(seed==0)Render(art,b,dir,0,"start",false);
                Pick(g,a[0]-1,true);Pick(g,a[0]-1,false);
                g.Step(.30);test(g.Score==0 && !b.Locked,"same card cannot self-pair");
                if(seed%2==0)g.Key(Key.H);else g.Click(107,338);
                g.Step(.36);test(b.Peek,"one peek");
                if(seed==0)Render(art,b,dir,27,"peek",false);
                g.Paused=true;
                g.Step(3);g.Key(Key.Space);
                test(b.Peek && g.Score==0,"peek paused");
                g.Start();Pick(g,c[0]-1,true);g.Step(2);
                g.Key(Key.H);test(!b.Peek && g.Score==0 && !b.Locked,"peek consumed, click during peek ignored");
                Pick(g,c[1]-1,false);g.Step(.32);
                Pick(g,c[0]-1,false);g.Step(.33);
                test(b.Locked && g.Misses==1 && g.Score==0,"failed pair locks input and counts once");
                if(seed==0)Render(art,b,dir,19,"miss",true);
                g.Step(.5);test(!b.Locked,"cards hidden again");
                for(int k=0;k<6;k++){
                    Pick(g,a[k]-1,seed%2==1);
                    Pick(g,c[k]-1,seed%2==1);
                    g.Step(.16);test(g.Score==k,"no score until reveal");
                    g.Paused=true;g.Step(5);g.Key(Key.H);test(g.Score==k,"no points while paused");
                    g.Start();g.Step(.31);
                    test(g.Score==k+1 && g.Misses==1,"one point per pair");
                    if(k==2 && seed==0)Render(art,b,dir,27,"half",false);
                    Pick(g,a[k]-1,false);Pick(g,c[k]-1,true);g.Step(.4);
                    test(g.Score==k+1 && !b.Locked,"matched cards do not award twice");
                }
                test(g.Won && g.Score==6 && g.Misses==1,"all six pairs");
            }
            Console.WriteLine("Dessert pairs: 96 shuffles, mouse + keyboard, peek, misses, pause, matches and win OK");
        }
    }
}
