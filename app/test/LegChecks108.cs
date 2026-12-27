using System;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal static class LegChecks108
    {
        // Measure the final rendered pixels after mirroring and fabric motion.
        // Row 198 belongs to the foreground sole. The far foot is two pixels
        // higher, and its fringe must not shift the apparent point of contact.
        internal static void Run(Sprites art,Action<bool,string> check){
            int[] rgba=new int[192*208];
            double worst=0;int frames=0,samples=0;
            for(int suit=1;suit<=28;suit++){
                int cut=Sprites.ClassicCut(suit);
                if(Sprites.FourPaws103(cut))continue;
                double span=Sprites.Cycle103(cut);
                foreach(int sign in new[]{1,-1}){
                    double planted=0;
                    for(int frame=0;frame<64;frame++){
                        var pose=Ink102.Pose(sign<0?Move.Left:Move.Right,frame/4,suit,frame&3);
                        var pic=(BitmapSource)art.Resolve102(pose,suit,0,0,0,false,false);
                        pic.CopyPixels(rgba,192*4,0);
                        double coverage=0;
                        for(int y=195;y<=199;y++)for(int x=24;x<168;x++)
                            coverage+=(uint)rgba[y*192+x]>>24;
                        check(coverage>2000,"continuous contact "+suit+"/"+sign+"/"+frame);
                        frames++;
                        if(frame>32)continue;
                        double alpha=0,moment=0;
                        for(int x=24;x<168;x++){
                            double w=(uint)rgba[198*192+x]>>24;
                            alpha+=w;moment+=w*x;
                        }
                        double world=moment/alpha+sign*span*frame/64;
                        if(frame==0)planted=world;
                        double drift=Math.Abs(world-planted);
                        check(alpha>3200 && drift<.20,"upright sole "+suit+"/"+sign+"/"+frame+" drift "+drift);
                        worst=Math.Max(worst,drift);
                        samples++;
                    }
                }
            }
            check(frames==2560 && samples==1320,"all 20 biped outfits in both directions");
            Console.WriteLine("Upright legs: "+frames+" frames, "+samples+" planted sole samples, maximum drift "+worst.ToString("0.000")+" px");
        }
    }
}
