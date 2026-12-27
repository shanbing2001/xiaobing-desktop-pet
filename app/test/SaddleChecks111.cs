using System;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        internal TouchShape110 CheckPack111(int theme,Frame f,double beat,int stance,
                                           int slot,int wear,out Point buckle)
        {
            var posed=FitPose102(f,theme,(int)beat);
            var fit=new ClassicFit(posed).Motion102(f,beat,0);
            fit.Style104(theme,f,beat);
            fit.Saddle111(theme,f,beat,stance);
            PackPin108 pin;
            var shape=PackShape110(posed,fit,slot,wear,theme,out pin);
            buckle=new Point(pin.sx,pin.sy);
            return shape;
        }
    }

    internal static class SaddleChecks111
    {
        static bool Same(TouchShape110 a,TouchShape110 b)
        {
            return Math.Abs(a.X-b.X)+Math.Abs(a.Y-b.Y)+Math.Abs(a.Roll-b.Roll)<1e-6;
        }
        internal static void Run(Sprites art,Action<bool,string> check)
        {
            int samples=0,feet=0,joins=0;
            var bare=new int[192*208];
            var dressed=new int[192*208];
            var right=new Frame(1,0);
            var stop=new Frame(98,0);
            var start=new Frame(78,5);
            var turn=new Frame(88,0);
            for(int theme=1;theme<=28;theme++){
                int cut=Sprites.ClassicCut(theme);
                bool four=Sprites.FourPaws103(cut);
                foreach(int slot in new[]{1,2,3}){
                    double canvas=0;
                    foreach(int wear in new[]{128,16}){
                        Point shoulder,anchor;
                        var last=art.CheckPack111(theme,right,15.75,0,slot,wear,out shoulder);
                        var rest=art.CheckPack111(theme,start,8,Between110.Stance(0,8),slot,wear,out anchor);
                        string id=theme+"/"+slot+"/"+wear;
                        double lo=last.Roll,hi=lo;
                        for(int n=0;n<64;n++){
                            var now=art.CheckPack111(theme,right,n*.25,0,slot,wear,out anchor);
                            check(anchor==shoulder && now.Rx>0,"fixed shoulder "+id);
                            check(Math.Abs(last.X-now.X)<.54 && Math.Abs(last.Y-now.Y)<.38 &&
                                  Math.Abs(last.Roll-now.Roll)<1.1,"strap continuity "+id);
                            if(four){
                                double angle=now.Roll*Math.PI/180;
                                double bottom=now.Y+now.Ry*Math.Cos(angle)+now.Rx*Math.Abs(Math.Sin(angle));
                                check(now.X>68 && now.X<81 && bottom<167 && anchor.X-now.X>15,"cape clearance "+id);
                            }
                            if(slot==1){
                                int hold=Between110.Stance(n,0);
                                var braking=art.CheckPack111(theme,stop,0,hold,slot,wear,out anchor);
                                var turning=art.CheckPack111(theme,turn,0,hold,slot,wear,out anchor);
                                var parked=art.CheckPack111(theme,stop,6,Between110.Stance(n,8),slot,wear,out anchor);
                                check(Same(now,braking) && Same(now,turning) && Same(rest,parked),"captured stance "+id);
                                joins++;
                            }
                            lo=Math.Min(lo,now.Roll);hi=Math.Max(hi,now.Roll);
                            last=now;samples++;
                        }
                        if(wear==128)canvas=hi-lo;
                        else check(canvas>2.5 && hi-lo>canvas*1.5,"separate bag weights "+id);
                    }
                }
                if(!four)continue;
                foreach(Move m in new[]{Move.Left,Move.Right}){
                    for(int n=0;n<64;n+=8){
                        var p=Ink102.Pose(m,n/4,theme,n%4);
                        ((BitmapSource)art.Resolve102(p,theme,0,0,0,false,false)).CopyPixels(bare,768,0);
                        foreach(int wear in new[]{128,16}){
                            ((BitmapSource)art.Resolve102(p,theme,0,wear,0,false,false)).CopyPixels(dressed,768,0);
                            int changes=0,paw=0;
                            for(int i=192*115;i<bare.Length;i++)if(bare[i]!=dressed[i]){
                                changes++;
                                if(i>=192*184)paw++;
                            }
                            check(changes>140 && paw==0,"pack visible, toes unchanged "+theme+"/"+m+"/"+n);
                            feet++;
                        }
                    }
                }
            }
            Console.WriteLine("Saddle: "+samples+" anchor samples, "+joins+" joins, "+feet+" rendered paw comparisons");
        }
    }
}

