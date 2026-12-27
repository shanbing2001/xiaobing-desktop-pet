using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;
namespace Xiaobing {
    static class SignatureChecks104{
        internal static void Run(Sprites art,string dir,Action<bool,string> test){
            var names=new HashSet<string>();
            test(NativeTrack.Count(Move.Dress)==48,"signature positions");
            test(Ink102.Pose(Move.Dress,24,0).key.Row==76,"classic dress adjusts scarf");
            for(int page=0;page<4;page++){
                var visual=new DrawingVisual();
                using(var dc=visual.RenderOpen()){
                    dc.DrawRectangle(PlayArt.Ink("#E7F0F7"),null,new Rect(0,0,192*7,208*6));
                    for(int j=0;j<7;j++){
                        int t=page*7+j+1;
                        test(names.Add(OutfitScore104.Names[t]),"unique name "+t);
                        int[] phases={8,16,24,32,38,43};
                        for(int i=0;i<6;i++){
                            var image=art.NativePreview(Move.Dress,phases[i],t,0);
                            dc.DrawImage(image,new Rect(j*192,i*208,192,208));
                        }
                        foreach(int i in new[]{0,6,12,18,23,28,34,40,47}){
                            var p=Ink102.Pose(Move.Dress,i,t);
                            test(p.key.Row==99 && p.key.Column!=3 && p.key.Column!=5,"no berry or sleep "+t);
                            test(art.NativePreview(Move.Dress,i,t,1023).IsFrozen,"dress with trims "+t);
                        }
                        var tongue=Ink102.Pose(Move.Tongue,2,t);
                        test(art.FitPose102(tongue.key,t,tongue.phase).Column==0,"tongue instead of berry "+t);
                    }
                }
                CostumeAudit104.Png(visual,192*7,208*6,Path.Combine(dir,"Performer"+page+".png"));
            }
            test(names.Count==28,"all signatures");
            Console.WriteLine("28 live outfit routines, dedicated 48-frame clips and accessory fit passed");
        }
    }
}
