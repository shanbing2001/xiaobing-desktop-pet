using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class JumpChecks107
    {
        static int[] Render(GardenJump107 jump,Sprites art,Companion fox,bool calm,string file){
            var scene=new DrawingVisual();
            using(var d=scene.RenderOpen())jump.Draw(d,art,fox,calm);
            var image=new RenderTargetBitmap(672,378,96,96,PixelFormats.Pbgra32);
            image.Render(scene);
            if(file!=null){
                var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));
                using(var stream=File.Create(file))encoder.Save(stream);
            }
            var p=new int[672*378];image.CopyPixels(p,672*4,0);return p;
        }
        static int Delta(int[] first,int[] second){
            int count=0;
            for(int i=0;i<first.Length;i++)if(first[i]!=second[i])count++;
            return count;
        }
        static void Solve(GardenRun g,double dt,double lead,Action<bool,string> test){
            var jump=(GardenJump107)g.Extra;
            int presses=0;
            while(!g.Won && g.Time<40){
                if(!jump.InAir && jump.SecondsToCloud<lead){
                    switch(presses++%3){
                        case 0:g.Key(Key.Space);break;
                        case 1:g.Click(231,123);break;
                        case 2:g.Key(Key.Up);break;
                    }
                }
                g.Step(dt);
            }
            test(presses==6 && g.Score==6 && g.Won && g.Chain==6,"runner course solvable at "+dt+" s step, lead "+lead);
            double stop=g.Time;
            g.Click(32,44);g.Step(.58);g.Key(Key.Up);
            test(g.Score==6 && stop==g.Time && g.Won,"runner finished");
        }
        internal static void Run(Sprites art,string dir,Action<bool,string> test){
            var g=new GardenRun(GameKind.Jump,1739);
            var jump=(GardenJump107)g.Extra;
            g.Key(Key.Space);g.Click(222,222);g.Step(3);
            test(g.Time==0 && !jump.InAir && g.Score==0,"runner locked before start");
            g.Start();g.Step(2.2);
            test(g.Misses==1 && g.Score==0 && g.Message.Length>0,"runner miss without penalty");
            g.Key(Key.Left);test(!jump.InAir,"runner ignores unrelated key");
            g.Key(Key.Up);g.Step(.46);
            test(jump.Rise>123 && jump.InAir,"runner apex");
            g.Click(444,120);
            g.Paused=true;
            double saved=jump.Scroll;
            g.Step(3.8);g.Click(314,220);g.Key(Key.Space);
            test(jump.Rise>123 && jump.Scroll==saved,"runner pause");
            g.Start();g.Step(.5);test(!jump.InAir && jump.Rise==0,"runner ignores midair spam");
            g.Click(318,208);g.Step(.879);g.Key(Key.Space);g.Step(.075);
            test(jump.InAir && jump.Rise>0,"runner landing input buffer");
            // Input tolerance on slow machines and at either end of the guide.
            foreach(double dt in new[]{.08,1.0/30,.016,1.0/120}){
                foreach(double lead in new[]{.21,.45,.78}){
                    for(int i=0;i<9;i++){
                        var level=new GardenRun(GameKind.Jump,107+i);level.Start();
                        if(i%2==1)level.Step(2.35);
                        Solve(level,dt,lead,test);
                    }
                }
            }
            var scene=new GardenRun(GameKind.Jump,211);scene.Start();scene.Step(1.423);
            var runway=(GardenJump107)scene.Extra;
            var buddy=new Companion();buddy.LocalTime(DateTime.Today.AddHours(10),0);
            var idle=Render(runway,art,buddy,false,Path.Combine(dir,"JumpGuide107.png"));
            scene.Key(Key.Space);scene.Step(.31);
            var lift=Render(runway,art,buddy,false,null);
            test(Delta(idle,lift)>10000 && scene.Score==0,"runner airborne frame");
            buddy.D8.Theme=19;
            var changed=Render(runway,art,buddy,false,Path.Combine(dir,"JumpFlight107.png"));
            test(Delta(lift,changed)>1200,"runner live wardrobe");
            buddy.D8.Theme=0;
            test(Delta(lift,Render(runway,art,buddy,false,null))==0,"runner draw has no side effects");
            scene.Step(.14);
            test(scene.Score==1,"runner star credited");
            scene.Step(2.67);
            test(scene.Score==1 && scene.Misses==1 && scene.Chain==0,"runner miss preserves collected star");
            Console.WriteLine("Cloud run: 108 seeded full courses, jump arc, late input, miss, pause, costume and replay checks passed");
        }
    }
}
