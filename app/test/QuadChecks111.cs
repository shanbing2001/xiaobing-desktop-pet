using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal static class QuadChecks111
    {
        static Point Pad(int suit,int t,int leg,int fold=0)
        {
            return Sprites.Foot111(suit,(t>>2)&15,t&3,leg<2,(leg&1)==0,fold);
        }
        // Check the rendered near-sole scanline separately from the model.
        // The distant feet do not reach this line, even on a passing stride.
        static double Contact(int[] pixels,double x)
        {
            double sum=0,mass=0;
            for(int i=(int)x-11;i<=(int)x+12;i++){
                uint a=(uint)pixels[198*192+i]>>24;
                sum+=a*i;mass+=a;
            }
            return mass<5*255?double.NaN:sum/mass;
        }
        internal static void Run(Sprites art,Action<bool,string> check)
        {
            var signatures=new HashSet<int>();
            int total=0,supports=0;
            double worst=0;
            var pixels=new int[192*208];
            foreach(int theme in new[]{5,6,8,13,15,24,25,28}){
                double step=Sprites.Cycle103(Sprites.ClassicCut(theme))/64;
                check(step==52.0/64,"four-foot stride "+theme);
                int signature=0;
                foreach(bool left in new[]{false,true}){
                    double[] error=new double[2];
                    for(int t=0;t<64;t++){
                        string id=theme+"/"+(left?"L":"R")+"/"+t;
                        var pose=Ink102.Pose(left?Move.Left:Move.Right,t>>2,theme,t&3);
                        var image=(BitmapSource)art.Resolve102(pose,theme,0,left?16:128,0,false,false);
                        image.CopyPixels(pixels,192*4,0);
                        int planted=0;
                        for(int leg=0;leg<4;leg++){
                            Point p=Pad(theme,t,leg),q=Pad(theme,t+1,leg);
                            double level=leg<2?194:leg==2?192:191;
                            double x=left?191-p.X:p.X;
                            int i=(int)Math.Round(p.Y)*192+(int)Math.Round(x);
                            check(((uint)pixels[i]>>24)>200,"visible paw "+id+"/"+leg);
                            check((q-p).Length<3.1 && p.Y<=level+.01,"continuous paw "+id+"/"+leg);
                            Point stop=Pad(theme,t,leg,8);
                            check((stop-Pad(theme,0,leg,8)).Length<.001,"fold endpoint "+id);
                            double rise=level-p.Y;
                            int age=(t-leg*16)&63;
                            if(age==0)check(Math.Abs(rise)<.001,"landing "+id);
                            if(age==50)check(rise>7.4,"paw clearance "+id);
                            if(!left)unchecked{signature=signature*31+(int)(rise*100);}
                            if(age>=33)continue;
                            planted|=1<<(leg&1);
                            check(Math.Abs(rise)<.001 && Math.Abs(p.X-Pad(theme,t-age,leg).X+step*age)<.001,"support "+id);
                            if(leg>=2)continue;
                            double bias=Contact(pixels,x)-x;
                            if(age==0)error[leg]=bias;
                            double drift=Math.Abs(bias-error[leg]);
                            worst=Math.Max(worst,drift);supports++;
                            check(drift<.65,"rendered slip "+id+"/"+leg+" "+drift);
                        }
                        check(planted==3,"front and rear support "+id);
                        total++;
                    }
                }
                check(signatures.Add(signature),"individual four-foot gait "+theme);
            }
            Console.WriteLine("Four-paw walk: "+total+" packed views, "+supports+
                " sole samples, maximum drift "+worst.ToString("0.00")+" px.");
        }
    }
}
