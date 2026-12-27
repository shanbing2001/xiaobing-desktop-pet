using System;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        readonly FoxExpression110 Expression110=new FoxExpression110();
    }

    // These channels run on the existing render clock. They never request a
    // wake-up, choose an action or store anything in the pet's diary.
    internal sealed class FoxExpression110
    {
        double smile,side,echo,rest,glance;
        static double Follow(double x,double y,double dt,double ms){
            return x+(y-x)*(1-Math.Exp(-dt/ms));
        }
        internal void Live(ref Ink102 p,Manner102 mood,long now,double dt,bool asleep,bool quiet){
            double target=mood==Manner102.Excited?1:mood==Manner102.Happy?.77:
                mood==Manner102.Close?.66:mood==Manner102.Shy?.32:mood==Manner102.Sleepy?-.33:.08;
            bool front=!asleep && p.key.Row==0 && !p.walk;
            bool listening=front && !quiet && mood!=Manner102.Sleepy;
            // Let the eyes lead a small ear turn. Preserve the pointer's full
            // authority and let the tail end lag behind a change in direction.
            double breeze=Math.Sin(now*.0027);
            double near=Math.Max(Math.Abs(p.eyeX),Math.Abs(p.eyeY));
            double want=listening && near<.22?Math.Max(0,1-near/.22):0;
            double look=(now%9710)/1000.0;
            double glanceTarget=look>1.53 && look<2.49?-.50:look>6.46 && look<7.12?.45:0;
            glance=Follow(glance,want*glanceTarget,dt,glanceTarget==0?225:83);
            smile=Follow(smile,asleep?0:quiet?.12:target,dt,221);
            rest=Follow(rest,asleep?1:0,dt,410);
            if(front){
                p.eyeX=Desktop.Clamp(p.eyeX+glance*want,-1,1);
                p.eyeY=Desktop.Clamp(p.eyeY+Math.Abs(glance)*want*(mood==Manner102.Curious?-.55:.26),-1,1);
                p.smile110=smile*(.87+.13*breeze);
                p.ruff110=.65*p.breath+.28*smile+.2*breeze;
            }
            side=Follow(side,listening?p.eyeX:0,dt,154);
            if(front){
                p.earR-=.28*side;p.earL+=.28*side;
            }
            echo=Follow(echo,p.tail,dt,122);
            if(front)p.tip110=Desktop.Clamp((echo-p.tail)*.52,-1.34,1.34);
            if(asleep){
                // A brief twitch once in a while, inside a long, quiet breath.
                double s=((now+3170)%25300)/920.0;
                double dream=s<1?Math.Sin(Math.PI*s)*Math.Sin(3*Math.PI*s):0;
                p.doze110=rest*1.38*Math.Sin(now*Math.PI/3070-.62);
                p.tip110=rest*(2.1*dream-.66*Math.Sin(now*Math.PI/3070-1.09));
                p.earL+=rest*.36*dream;
                p.eyeX=p.eyeY=0;
            }
        }
    }

    internal sealed partial class Sprites
    {
        internal sealed partial class ClassicFit
        {
            internal static int SeatedLens110(int cut,int i){return lenses[cut-1,i];}
        }
        // Nose and smile centres of the eight seated drawings. Retain the
        // painted lip line and its shadow, never stamp a second mouth on it.
        static readonly byte[,] muzzle110={
            {95,104},{92,106},{89,105},{94,118},{89,111},
            {96,112},{96,118},{97,110},{104,115}
        };
        // Index the old idle sheet in drawing space, before breathing. The
        // second drawing lifts its nose by eight pixels, the shut eyes by three.
        static readonly double[] restY110={0,3.72,.72,2.78,.66,0};
        static readonly double[] restX110={0,-.75,0,0,.4,0};
        static readonly double[] noseY110={104,96,103,101,103,104};

        // Match the original lens centres. Restrict iris motion and blinks
        // to the lens interior so the bridge and wire never blink with them.
        static double Glass110(double x,double y,int cut,int c,bool round){
            double ex,ey;
            if(cut==0){
                int sign=x<90?-1:1;
                ex=90+17.73*sign;ey=(c==1?84:88)-3.13*sign;
            }else{
                int k=2*x<ClassicFit.SeatedLens110(cut,0)+ClassicFit.SeatedLens110(cut,2)?0:2;
                ex=ClassicFit.SeatedLens110(cut,k);ey=ClassicFit.SeatedLens110(cut,k+1);
            }
            double u=x-ex+.5,v=y-ey+.5;
            double inset=u*u*(round?.00487:.00463)+v*v*(round?.00559:.00659);
            return Ramp102((1.015-inset)*6.3);
        }
        // If a sample hits a frame, eyelash, or the nose, blend back to fur
        // picked beside the bridge. This avoids a vertical dark stripe.
        static int LidFur110(int value,int fallback){
            int g=(value>>8)&255;
            return g>202?value:Tone102(fallback,value,(g-149)/53.0);
        }
    }
}
