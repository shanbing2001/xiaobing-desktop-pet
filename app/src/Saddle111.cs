using System;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        internal sealed partial class ClassicFit
        {
            internal double slide111,handle111,leatherUp111,tassel111,cover111;

            // The explorer's built-in satchel is part of the embroidery,
            // with its own shoulder seam. Cover the strap and flap together.
            internal void CoverCompass111(System.Windows.Media.DrawingContext d)
            {
                int j=pose*4;
                ShoulderClip111(d,strap[cut-1,j],strap[cut-1,j+1],side?-1:1,28,cover111);
            }

            // Everything is measured relative to the shoulder in the painted
            // cel. Body motion is applied later, once, to pet and gear together.
            // Keep this a function of the pose, so a slider scrub, a cache hit
            // and the desktop player all land on the same strap endpoints.
            internal void Saddle111(int theme,Frame f,double beat,int stance)
            {
                if(cut==0 || sleep || tucked)return;
                bool rise=f.Row==78,turn=f.Row==88,brake=f.Row==98;
                bool route=rise || turn || brake;
                double strength=OutfitScore104.Swing(theme);
                if(!side || !(NativeTrack.Walking(f) || route)){
                    if(route){
                        // After the paws plant, let the loose fittings finish
                        // settling on the front-facing drawing.
                        // Face-on during a pivot, the pack is behind the
                        // torso. Rise and brake have a visible, seated end.
                        cover111=turn?1:OutfitScore104.Smooth(rise?(beat-4.5)/3.25:(11.75-beat)/3.75);
                        double t=turn?(beat-5)/5:rise?beat/8:(beat-8)/6;
                        double v=Math.Sin(Math.PI*Desktop.Clamp(t,0,1));
                        double arc=(rise?-1:1)*v*v*(turn?Math.Cos(Math.PI*t):1);
                        bagAngle=1.8*arc;bagUp=.42*Math.Abs(arc);
                        handle111=arc;drop=3.7*arc;tilt=.48*arc;scarf=1.4*arc;
                    }
                    return;
                }

                // During departure/arrival the limb track carries a captured
                // 1/64 stride plus a fold from 0 (walking) to 8 (planted).
                // Never restart the load cycle on the first braking frame.
                double q=stance>0?((stance-1)&63)*(Math.PI/32):route?0:beat*(Math.PI/8);
                double fold=stance>0?Math.Min(8,(stance-1)>>6)/8.0:0;
                if(route && stance==0){
                    double t=Desktop.Clamp(beat/15,0,1);
                    fold=turn?Math.Min(1,Math.Min(t,1-t)/.37):rise?Math.Min(1,(1-t)/.5):Math.Min(1,t/.36);
                }
                if(route)cover111=fold;
                double drive=1-OutfitScore104.Smooth(fold);
                bool departing=rise || (turn && f.Column>=4);
                double wave=Math.Sin(Math.PI*fold);
                double push=(departing?1:-1)*wave*wave;
                if(turn)push*=.82;

                // Four feet load rear, front, far rear, far front at beats
                // 0, 4, 8, 12. The back sinks about .6 beats after contact.
                // On two feet each footfall loads the whole torso together.
                bool four=FourPaws103(cut);
                double hip=2*q-(four?.6*Math.PI/4:.51);
                double shoulder=four?hip-Math.PI:hip;
                double gain=drive*(.51+.49*strength);
                double lag=cut==8?.64:cut==6?.54:cut==5?.34:cut==7?.63:.44;
                double rock=Math.Sin(q-lag),press=Math.Cos(hip-lag);
                double swing=Math.Sin(hip-lag-.34);
                // The broad harness is held against the back. A light bag
                // swings on its handle, with a later crest and longer arc.
                bagAngle=gain*(1.85*rock+1.36*swing)+3.85*push;
                bagUp=gain*(.64*press+.19*rock)+.58*wave*wave;
                slide111=gain*(.42*swing-.26*rock)-.52*push;
                handle111=gain*(1.42*Math.Sin(q-lag-.52)+1.04*Math.Sin(hip-lag-.92))+1.7*push;
                leatherUp111=gain*(.88*Math.Cos(hip-lag-.52)+.31*Math.Sin(q-lag-.2))+.74*wave*wave;

                // Follow the neck with the clasp, the loose hem with the hip.
                // The soft ends trail behind the rigid cap and the buckle.
                double mantle=cut==8?.80:cut==6?.84:1;
                scarf=mantle*(2.1*drive+gain*(2.85*Math.Sin(hip-lag-.74)+1.26*rock)+2.8*push);
                drop=gain*(4.7*Math.Sin(shoulder-lag-.64)+3.2*Math.Sin(q-lag-.81))+6.6*push;
                tilt=gain*(.68*Math.Sin(shoulder-.52)+.44*rock)+.92*push;
                if(cut==3)tassel111=gain*(3.3*Math.Sin(q-1.29)+2.38*Math.Sin(shoulder-1.04))+4.65*push;
            }
        }
    }
}
