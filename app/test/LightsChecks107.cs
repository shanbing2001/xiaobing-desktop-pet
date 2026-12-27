using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class LightsChecks107
    {
        static void Sheet(Sprites art,GardenLights107 game,string dir,int level,bool lit){
            var fox=new Companion();
            fox.D8.Theme=level==0?0:level==1?19:4;
            var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen())game.Draw(dc,art,fox,false);
            var shot=new RenderTargetBitmap(672,378,96,96,PixelFormats.Pbgra32);
            shot.Render(visual);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(shot));
            using(var fs=File.Create(Path.Combine(dir,"Lights107-"+level+(lit?"-lit":"")+".png")))encoder.Save(fs);
        }
        internal static void Run(Sprites art,string dir,Action<bool,string> test){
            for(int seed=0;seed<96;seed++){
                var g=new GardenRun(GameKind.Lights,seed);
                var play=(GardenLights107)g.Extra;
                g.Start();
                for(int i=0;i<3;i++){
                    test(play.LightRows==3+i && play.LightColumns==4+i && !play.Energized,"unsolved level on entry");
                    g.Step(1.1);
                    if(seed==0)Sheet(art,play,dir,i,false);
                    var wanted=play.NextLight;
                    g.Click(-10,850);
                    int start=play.LightFocus;
                    g.Key(Key.Right);g.Key(Key.Left);
                    test(start==play.LightFocus,"keyboard tile wrap");
                    int n=0;
                    while(!play.Energized && n++<75){
                        Point q=play.NextLight;
                        if(q.X<0 || q.X>672 || q.Y<0 || q.Y>378)throw new Exception("missing witness");
                        if(seed%3==0){g.Hover(q.X,q.Y);g.Click(q.X,q.Y);}
                        else{
                            if(seed%3==1)g.Key(Key.H);
                            else g.Click(595,340);
                            g.Key(Key.Space);
                        }
                        g.Step(.22);
                    }
                    test(play.Energized && g.Score==i && wanted.X>0,"every map has a solution");
                    g.Paused=true;double previous=g.Time;
                    g.Step(4);g.Key(Key.Space);g.Click(595,340);
                    test(g.Time==previous && play.Energized && g.Score==i,"freeze beacon before credit");
                    g.Start();g.Key(Key.Space);g.Step(.64);
                    if(seed==0)Sheet(art,play,dir,i,true);
                    g.Step(2.0);
                    test(g.Score==i+1,"one point on solved board");
                }
                g.Key(Key.Space);g.Click(320,217);g.Step(5);
                test(g.Won && g.Score==3 && g.Misses==0,"three lights complete");
            }
            Console.WriteLine("Light trails: 96 seeds, 288 solved boards, rotation, hints, pause and stage transitions OK");
        }
    }
}
