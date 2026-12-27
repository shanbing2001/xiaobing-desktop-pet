using System;
namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // Bridge sitting and sleeping with the closed-eye drawing. The head
        // comes down first, then the chest, while the grounded toes stay put.
        static void Settle104(ref Ink102 ink,Frame pose){
            if(ink.move==Move.Wake || ink.move==Move.Sleep)return;
            int r=ink.key.Row;
            if(r!=16 && r!=34 && r!=43 && r!=48 && r!=51 && r!=90 && r!=96)return;
            int n=NativeTrack.Count(ink.move);
            if(Animation.Get(ink.move).Row!=r)return;
            int cut=0;
            while(cut<n && NativeTrack.Key(ink.move,cut).Column<3)cut++;
            if(cut<=0 || cut>=n)return;
            double p=ink.phase+.25*ink.between103-NativeTrack.Phase(ink.move,cut);
            double direction=r==90?-1:1;
            double u=direction*(p+.5);
            if(pose.Column==5)ink.headY-=16*OutfitScore104.Smooth((3.5-u)/3);
            else ink.headY+=18*OutfitScore104.Smooth((u+4)/3.5);
            ink.tail*=.6;
        }
        static double BoxOffset104(Frame f,double phase){
            if(phase<0)return new[]{0,30,95,76,40,0}[f.Column];
            double u=phase;
            if(u<=4)return 94*OutfitScore104.Smooth(u/4);
            if(u<=8)return 94-62*OutfitScore104.Smooth((u-4)/4);
            if(u<=10)return 32+50*OutfitScore104.Smooth((u-8)/2);
            return 82-82*OutfitScore104.Smooth((u-10)/4);
        }
    }
}
