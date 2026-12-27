using System;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Diagnostics;

namespace Xiaobing
{
    internal static class ContinuityChecks110
    {
        internal static void Run(Sprites art,Action<bool,string> check,bool extended){
            var follow=new FollowThrough110();
            var rest=new Ink102{move=Move.Idle,tail=3,earL=.32};
            follow.Follow(ref rest,20,true);
            var wave=new Ink102{move=Move.Wave,eyeX=.7,reach=8};
            follow.Follow(ref wave,51,true);
            check(wave.tail==3 && wave.earL==.32 && wave.reach==8 && wave.eyeX==.7,"follow-through excludes contact");
            wave=new Ink102{move=Move.Wave};follow.Follow(ref wave,147,true);
            check(wave.tail>0 && wave.tail<3 && wave.earL<.15,"ears settle first");
            wave=new Ink102{move=Move.Wave};follow.Follow(ref wave,251,true);
            check(wave.tail==0 && !follow.Active(251),"settled gesture");
            follow.Follow(ref rest,254,false);
            check(rest.tail==3 && !follow.Active(254),"interruption");
            var track=new Gait102();
            track.Advance(1,0,0,1,200,true,true,1);
            int n=track.Advance(1,9,0,1,260,true,true,1);
            check(n==2 && track.LastStep110==8,"capture the passing foot");
            n=track.Advance(-1,9,0,1,280,true,true,1);
            check(n==6 && track.LastStep110==24,"reverse across mid stance");
            track.Advance(0,9,0,1,311,true,true,1);
            var stop=Between110.Sample(Move.Brake,0,1,track.LastStep110);
            check(stop.stance110==25,"first brake exposure retains the last step");
            var prior=Between110.Sample(Move.Sleep,0,1);
            for(int i=1;i<Animation.Get(Move.Sleep).Duration;i++){
                var p=Between110.Sample(Move.Sleep,i,1);
                check(p.fold110>=prior.fold110 && p.fold110-prior.fold110<.01,"controlled lowering "+i);
                prior=p;
            }
            foreach(Move m in Enum.GetValues(typeof(Move))){
                for(int j=0;j<NativeTrack.Count(m);j++){
                    double start=NativeTrack.Time(m,j),end=j+1<NativeTrack.Count(m)?NativeTrack.Time(m,j+1):Animation.Get(m).Duration;
                    var v=Between110.Sample(m,(start+end)*.5,19);
                    check(v.key.Row>=0 && v.key.Column<Sprites.Counts[v.key.Row] && v.key.Column>=0 && v.phase>=0 && v.phase<=15 &&
                          v.between103>=0 && v.between103<=3 && !double.IsNaN(v.tilt),"between exposures "+m+"/"+j);
                }
            }
            int frames=0,maxEdge=0; var raw=new int[192*208];WriteableBitmap surface=null;
            var clock=Stopwatch.StartNew();
            int[] subjects=extended?new int[29]:new[]{0,1,2,4,5,6,7,8,19};
            if(extended)for(int i=0;i<29;i++)subjects[i]=i;
            var moves=new[]{Move.Rise,Move.Left,Move.Pivot,Move.Right,Move.Brake,Move.Sleep,Move.Wake};
            foreach(int suit in subjects)foreach(int pin in extended?new[]{16|4|1,128|2|4}:new[]{16|4})
                foreach(Move m in moves){
                    int count=extended?32:11;
                    for(int k=0;k<count;k++){
                        double t=k*(Animation.Get(m).Duration-1.0)/(count-1);
                        var v=Between110.Sample(m,t,suit,19);
                        var b=(WriteableBitmap)art.Display102(v,suit,extended?648:0,pin,0,false,false);
                        if(surface==null)surface=b;
                        check(surface==b,"one live canvas");
                        b.CopyPixels(raw,768,0);int edge=0,weight=0;
                        for(int j=0;j<208;j++){
                            if((uint)raw[j*192]>>24>98)edge++;
                            if((uint)raw[j*192+191]>>24>98)edge++;
                            for(int x=0;x<192;x+=4)if((uint)raw[j*192+x]>>24>128)weight++;
                        }
                        for(int x=0;x<192;x++){
                            if((uint)raw[x]>>24>98)edge++;
                            if((uint)raw[x+207*192]>>24>98)edge++;
                        }
                        maxEdge=Math.Max(maxEdge,edge);
                        check(weight>1190 && edge<5,"coverage / edge "+suit+" "+m+" "+k+" "+weight+" "+edge);
                        frames++;
                    }
                }
            Console.WriteLine("Posture continuity: "+frames+" rendered exposures, border max "+maxEdge+", one surface, "+clock.ElapsedMilliseconds+" ms");
            for(int quality=0;quality<=3;quality++){
                int fast=Desktop.RenderDelay(quality,true,false,false,false);
                check(Desktop.QuietCadence110(fast,quality,true,false,false,false,9,true,true)==fast,"animation response");
                check(Desktop.QuietCadence110(fast,quality,false,false,false,false,.9,true,true)==fast,"near response");
                check(Desktop.QuietCadence110(Desktop.RenderDelay(quality,false,false,false,false),quality,false,false,false,false,7,true,true)>fast,"remote cursor pacing");
                check(Desktop.QuietCadence110(140,quality,false,false,true,false,7,true,true)>=180,"quiet nap");
            }
            for(int i=0;i<120;i++)art.NativeSample(Move.Wave,i%16,i%28+1,0,i%2==0?16:128,0);
            check(art.InkCount102==80 && art.OutfitCount<=160,"bounded working caches");
            art.TrimRest110(Sprites.SampleTime+48000);
            check(art.InkCount102==12 && art.OutfitCount<=48,"idle cache contraction");
            art.Trim102();
            check(art.InkCount102==0 && art.OutfitCount==0,"hidden cache release");
            if(extended){
                // Accelerate repeated scene changes, hiding, return and 3 min idle sweeps.
                // Snapshot private and managed bytes after identical load blocks.
                var proc=Process.GetCurrentProcess();long first=0,last=0;
                for(int cycle=0;cycle<26;cycle++){
                    for(int i=0;i<155;i++){
                        int theme=(i+cycle)%28+1,bag=(i%2==0?16:128);
                        var p=Between110.Sample(moves[i%7],(i*37)%640,theme,(i+cycle)%64);
                        check(art.Display102(p,theme,648,bag,0,false,false)==surface,"surface reuse");
                        art.NativeSample(Move.Wave,i%16,theme,i%8,bag,0);
                        check(art.InkCount102<=80 && art.OutfitCount<=160,"no unbounded look growth");
                    }
                    art.TrimSheets(Sprites.SampleTime+181000);art.Trim102();
                    // Let WPF process its outstanding native resource releases
                    // as it would between frames in a real dispatcher loop.
                    var ui=System.Windows.Threading.Dispatcher.CurrentDispatcher;
                    ui.Invoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle,new Action(delegate{}));
                    GC.Collect();GC.WaitForPendingFinalizers();
                    ui.Invoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle,new Action(delegate{}));
                    GC.Collect();
                    proc.Refresh();last=GC.GetTotalMemory(false);
                    if(cycle==2)first=last;
                    Console.WriteLine("cycle "+(cycle+1)+" managed KB "+last/1024+" private KB "+proc.PrivateMemorySize64/1024+" idle caches "+art.InkCount102+"/"+art.OutfitCount);
                }
                check(last-first<12*1024*1024,"retained managed allocation growth after warm-up");
                proc.Dispose();
            }
        }
    }
}
