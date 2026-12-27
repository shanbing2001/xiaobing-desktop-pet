using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal static class TownFxChecks106
    {
        static readonly Move[] first={Move.Bake,Move.Milk,Move.Berry,Move.Read,Move.Draw,Move.BrushFur,Move.Kicks,Move.Wind,Move.Groom,Move.Rice,Move.Pounce,Move.Hold,Move.Stride,Move.Winter,Move.Paw,Move.Scarf,Move.Munch,Move.Wish};
        static DawnScene Start(Sprites a,Companion f,int z,int k,int suit){
            var s=new DawnScene(a,f,z);s.FixedTime(24000);s.TryOn(suit,0);
            int index=z%6*3+k%3;
            s.Act(k,z>=6?Town100.Clips[index]:k<3?first[index]:Town95.Moves[index]);return s;
        }
        static BitmapSource Draw(DawnScene s,int ms){
            s.RigTime95=ms;s.SampleAt(ms);
            s.Measure(new Size(540,330));s.Arrange(new Rect(0,0,540,330));s.UpdateLayout();
            var r=new RenderTargetBitmap(540,330,96,96,PixelFormats.Pbgra32);
            r.Render(s);r.Freeze();return r;
        }
        static int[] Bytes(BitmapSource b){
            int[] p=new int[540*330];b.CopyPixels(p,2160,0);return p;
        }
        static void Write(BitmapSource b,string path){
            BitmapEncoder e=path.EndsWith(".png")?(BitmapEncoder)new PngBitmapEncoder():new JpegBitmapEncoder{QualityLevel=90};
            e.Frames.Add(BitmapFrame.Create(b));using(var o=File.Create(path))e.Save(o);
        }
        static void Reel(Sprites a,Companion f,string dir,int k,int suit){
            var s=Start(a,f,5,k,suit);
            for(int sheet=0;sheet<5;sheet++){
                var v=new DrawingVisual();using(var dc=v.RenderOpen()){
                    dc.DrawRectangle(Brushes.Black,null,new Rect(0,0,2160,1320));
                    for(int i=0;i<16;i++){
                        int j=i+sheet*16,ms=j*65;
                        if(k==2 && j==22 && !s.MakeWish(new Point(420,84)))throw new Exception("wish");
                        if(k==2 && j>=22)s.FixedTime(24000+ms-22*65);
                        dc.DrawImage(Draw(s,ms),new Rect(i%4*540,i/4*330,540,330));
                    }
                }
                var b=new RenderTargetBitmap(2160,1320,96,96,PixelFormats.Pbgra32);
                b.Render(v);Write(b,Path.Combine(dir,"night"+k+"-"+sheet+".jpg"));
            }
        }
        internal static void Run(Sprites a,string root,string mode,Action<bool,string> test){
            var f=new Companion();f.LocalTime(DateTime.Today.AddHours(14),0);
            string dir=Path.Combine(root,"Fx106");Directory.CreateDirectory(dir);
            if(mode=="costumes"){
                int count=0;
                for(int quiet=0;quiet<=1;quiet++){
                    f.D8.CalmRig=quiet==1;
                    for(int suit=0;suit<=28;suit++)for(int k=0;k<=6;k++){
                        var s=k==6?Start(a,f,4,2,suit):Start(a,f,5,k,suit);
                        foreach(int t in new[]{100,665,1320,2050,2520,3260,4260,5110}){
                            var pic=Draw(s,t);
                            test(s.Acting && s.Mark105.X==270 && s.Mark105.Y==293,"camp stage");
                            if(k==6 && quiet==0 && (suit==19 || suit==0) && (t==665 || t==2050))
                                Write(pic,Path.Combine(dir,"toss-"+suit+"-"+t+".png"));
                            ++count;
                        }
                    }
                }
                Console.WriteLine("Camp and snow throw: "+count+" renders, stage placement and active clocks OK");return;
            }
            if(mode=="inspect"){
                foreach(int suit in new[]{0,3,4,17,27})for(int k=0;k<6;k++){
                    var s=Start(a,f,5,k,suit);
                    foreach(int t in new[]{600,1250,1840,2450,3170,4200})
                        Write(Draw(s,t),Path.Combine(dir,"fx"+suit+"-"+k+"-"+t+".png"));
                }
                return;
            }
            if(mode=="reel"){
                for(int k=0;k<6;k++)Reel(a,f,dir,k,new[]{4,27,4,19,11,13}[k]);
                return;
            }
            int[] looks={27,10,11,13,19,4,17,18,20,21,26,28};
            int n=0;
            for(int quiet=0;quiet<=1;quiet++){
                f.D8.CalmRig=quiet==1;
                for(int z=0;z<12;z++)for(int k=0;k<(z<6?6:3);k++){
                    var s=Start(a,f,z,k,quiet==0?looks[z]:0);
                    bool wish=z==5 && k==2;
                    test(s.Wishing==wish && s.MakeWish(new Point(318,84))==wish,"manual wish only during shooting stars");
                    if(wish)test((f.S95.EggMask&32)==0,"manual wish does not claim automatic egg");
                    var l=Bytes(Draw(s,710));var frame=Draw(s,z==5 && k==0?4230:2310);var r=Bytes(frame);
                    int diff=0;for(int i=0;i<l.Length;i++)if(l[i]!=r[i])diff++;
                    string tag=z+"-"+k+"-"+quiet;
                    test(diff>90 && s.Acting,"scene moves "+tag);
                    test(s.Mark105.X>0 && s.Mark105.X<540 && s.Mark105.Y>0 && s.Mark105.Y<=310,"stage bounds "+tag);
                    if(quiet==0)Write(frame,Path.Combine(dir,"town-"+z+"-"+k+".png"));
                    Draw(s,5199);Draw(s,5200);
                    test(!s.Acting && !s.Wishing && !s.MakeWish(new Point(300,10)),"effects expire "+tag);n++;
                }
            }
            Console.WriteLine("Town FX: "+n+" clips (54 x 2), manual wish gating, end times, movement and stage bounds OK");
        }
    }
}
