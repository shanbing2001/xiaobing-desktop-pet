using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // The walking sheet has five upright cuts and three four-pawed ones.
        // These seams enclose the immobile part of the coat, hand and tail.
        // No stationary toes survive below the opening.
        static Geometry Seam103(string contour)
        {
            var shape=Geometry.Parse("M0,0 V205 "+contour+" L192,205 V0 Z");
            shape.Freeze();return shape;
        }
        static readonly Geometry[] hems103={
            null,
            Seam103("H43 V166 C56,170 59,164 65,161.8 Q78,177 107,181 Q114,178 119,161 Q130,168 134,162 Q139,180 154,180 H178"),
            Seam103("H45 V173 Q58,175 63,161 Q90,172 107,174 L113,167 Q126,167 136,171 L143,161 H178"),
            Seam103("H49 V179 Q57,177.8 64,174 Q89,184.5 99,184 L120,176 126,179 130,175 143,189 H180"),
            // The panda's painted hind cuff starts at x+y=225 near the root.
            // Keep the feathered blue edge on the fur side of that diagonal
            // before either the dyed cuff or the walking leg can show through.
            Seam103("H40 V171 C49,174 55,170.5 61.8,163 Q64,175 77,178 Q87,181 94,177 Q113,162 128,174 Q139,183 155,181 H178"),
            Seam103("H47 V172 Q65,173 70,167.5 L73,168 Q86,177 98,177 Q115,177 128,161 Q137,155 145,164 L150,173 160,174 H183"),
            Seam103("H42 V164 Q56,165.5 60,163 L65,165 Q89,174 114,165 Q130,176 137,166 Q142,158 146,159 L151,168 157,168 H181"),
            Seam103("H57 V181 Q63,181 67,172 Q71,166 76,165 Q87,170 101,171 Q115,178 125,174 Q132,167 133,157 L138,154 145,150 H180"),
            Seam103("H47 V186 Q63,187 82,174 Q97,180 112,178 Q130,175 139,163 Q144,158 147,163 L150,168 154,164 H181")
        };
        internal static bool FourPaws103(int cut){return cut==5 || cut==6 || cut==8;}
        // The same length drives the contact trajectory and the desktop clock.
        internal static double Cycle103(int cut){return FourPaws103(cut)?52:cut==7?64:72;}
        // Biped contact lasts half a cycle. During that half the sole
        // travels backwards at exactly the speed of the scene. On recovery
        // the ankle follows a cubic Hermite arc whose two endpoint velocities
        // match that contact speed. There is no speed jump at toe-off or wrap.
        static readonly double[] clearance108={0,10.3,9.6,7.7,8.4,0,0,7.1};
        static readonly double[] roll108={0,1,.92,.81,.74,0,0,.53};
        static void Biped108(int cut,int phase,int between,out double dx,out double raise,out double roll,out double flex)
        {
            double beat=(phase&15)+between*.25;
            double q=(beat-8)*.125;
            double stride=Cycle103(cut);
            dx=stride*(.25-beat/16);
            if(q<=0){
                raise=roll=0;
                // Bend briefly while the other foot unloads. The paw remains
                // planted. The soft knee settles before the body passes it.
                flex=1.6*Ramp102(beat/1.25)*(1-Ramp102((beat-1.25)/2.6));
                return;
            }
            dx+=stride*q*q*(3-2*q);
            double s=Math.Sin(Math.PI*q),c=Math.Cos(Math.PI*q);
            double arc=s*s*(1+.56*c*c);
            raise=clearance108[cut]*arc*(1+.16*c);
            // First lift the heel, then swing the toe slightly up before it
            // comes to rest. Both angles and their slopes vanish at contact.
            roll=roll108[cut]*arc*(2.6+21*c)*(Math.PI/180);
            flex=raise*(cut==7?.28:cut==3?.32:.46)*(1-.19*c);
        }
        // Fur is taken from the upright foot in the magic cloak cel. Boots
        // and panda cuffs use the actual suit's own pixels including custom dye.
        // Samples are native, premultiplied colours with antialiased edges.
        int[] fur103;
        readonly int[] stepPixels103=new int[144*60];
        static int Shade103(int colour,double light,double opacity)
        {
            uint u=(uint)colour;
            double amount=light*opacity;
            return (int)((uint)((u>>24)*opacity+.5)<<24) |
               ((int)(((u>>16)&255)*amount+.5)<<16) |
               ((int)(((u>>8)&255)*amount+.5)<<8) | (int)((u&255)*amount+.5);
        }
        static int Over103(int back,int front)
        {
            uint k=256-((uint)front>>24);
            if(k>=256)return back;
            if(k<=1)return front;
            const uint mask=0xff00ff;
            var b=(uint)back;
            return unchecked(front+(int)((((b&mask)*k>>8)&mask)|(((b>>8&mask)*k)&0xff00ff00)));
        }
        static int[] Cloth103(BitmapSource picture)
        {
            if(picture.Format!=PixelFormats.Pbgra32)picture=new FormatConvertedBitmap(picture,PixelFormats.Pbgra32,null,0);
            var a=new int[W*H];picture.CopyPixels(a,W*4,0);return a;
        }
        // Draw a leg in camera space. The hip stays under the coat. A bent
        // knee follows the ankle on recovery while the toes roll as one unit.
        // Back legs are drawn first so the feet can *pass* one another.
        void PrintLeg103(int[] swatch,int cut,int phase,double hip,double rest,bool near,bool hind,int between,int fold,int theme=0)
        {
            bool quad=FourPaws103(cut),boot=cut==7,cuff=cut==4;
            int t=phase&15;
            double theta,flex,floor,ankle,width,raise=0;
            if(quad){
                Limb111 paw=Place111(theme,cut,t,between,near,hind,fold);
                hip=paw.hip;ankle=paw.ankle;floor=paw.sole;
                theta=paw.angle;flex=paw.bend;width=paw.width;
            }else{
                double dx;
                Biped108(cut,t,between,out dx,out raise,out theta,out flex);
                if(fold>0){
                    // Recover the swing paw first, then narrow the planted stance.
                    double f=fold/8.0;
                    dx+=((dx>=0?9.2:-9.2)-dx)*f;
                    raise*=1-f;theta*=1-f;flex=flex*(1-f)+f*.95;
                }
                floor=(near?199:197)-raise;
                ankle=rest+dx;
                width=(cuff?.96:boot?1:cut==3?1.05:1.18)*(near?1:.93);
            }
            double sn=Math.Sin(theta),cs=Math.Cos(theta);
            double top=quad?155:boot?153:cut==3?162:158,rigid=boot?19:10;
            double pass=quad?0:Ramp102(raise/10);
            double shade=near?1:quad?.79:.84-.075*pass;
            double crossing=quad?0:Math.Sin((t+between*.25)*(Math.PI/8));
            if(!quad && !near)shade*=1-.062*crossing*crossing;
            for(int y=151;y<=202;y++){
                // Keep the sole and ankle trim rigid through the toe roll.
                // The knee absorbs travel above the cuff, not through the shoe.
                double joint=Ramp102((floor-y-rigid)/(floor-top-rigid));
                if(quad){
                    // Rotate only the wrist and toes. A rolling paw must not
                    // pull the shoulder sideways out of its painted cuff.
                    double turn=theta*(1-Ramp102((floor-y-10)/11));
                    sn=Math.Sin(turn);cs=Math.Cos(turn);
                }
                double center=ankle+(hip-ankle)*joint+flex*4*joint*(1-joint);
                double light=shade*(1-.17*Ramp102((184-y)/12.0));
                for(int x=Math.Max(24,(int)center-23);x<=Math.Min(167,center+24);x++){
                    double rx=x-center,ry=y-floor+8;
                    double u=(cs*rx+sn*ry)/width,v=cs*ry-sn*rx-8;
                    if(v>1.5)continue;
                    double bx,by,lo,hi;
                    if(boot){
                        // The planted boot, with the blue seam and sole.
                        by=Math.Max(169,197.25+v);
                        bx=78+u+Math.Max(0,186-by)*.43;
                        lo=-14.4+1.9*Ramp102((-v-16)/10);
                        hi=15.7-2.6*Ramp102((-v-11)/12);
                    }else if(cuff){
                        by=Math.Max(171,199+v);
                        bx=119+u-Math.Max(0,192-by)*.38;
                        lo=-14.5-1.5*Ramp102((v+16)/8);
                        hi=14.4-2.6*Ramp102((-v-16)/11)+3.2*Ramp102((16+v)/7);
                    }else{
                        by=Math.Max(173,199+v);
                        bx=104+u;
                        lo=-8.05+1.85*Ramp102((v+9)/8);
                        hi=10.35+Ramp102((v+13)/6)*4.15;
                    }
                    double coverage=Ramp102((u-lo+1.2)/2.4)*Ramp102((hi-u+1.2)/2.4);
                    // The boot swatch has a translucent fringe below its sole.
                    // Taper that last texel in shoe space so the far boot does
                    // not paint into the near foot's ground-contact line.
                    if((boot || quad) && v>0)coverage*=Ramp102(1-v);
                    if(coverage==0)continue;
                    int raw=Texel(swatch,bx,by);
                    int j=(y-148)*144+x-24;
                    stepPixels103[j]=Over103(stepPixels103[j],Shade103(raw,light,coverage));
                }
            }
        }
        // Curved lining behind the hem. It fills the small wedge exposed
        // when a foot leaves the pose it was painted in. Mix in the moving
        // thigh near the bottom edge instead of leaving a hard cut line.
        static readonly int[,] lining103={
            {0,0,1,1},{99,156,32,23},{101,155,30,25},{95,160,27,22},
            // Keep the pyjama lining under the last button as the leading
            // knee recedes, without covering the tail root on the left.
            {100,157,39,26},{105,153,38,24},{103,151,40,29},{104,149,32,28},{105,150,39,29}};
        void Seat103(int[] swatch,int cut,int phase,int between,int fold)
        {
            int cx=lining103[cut,0],cy=lining103[cut,1],w=lining103[cut,2],h=lining103[cut,3];
            bool quad=FourPaws103(cut);
            // As weight moves from the hips to the shoulders the lining
            // follows through by a fraction of a pixel. Keep the painted
            // seam intact, and let the shaded inner edge settle last.
            double lean=quad?Math.Cos((phase+.25*between-1.0)*(Math.PI/4))*(1-.125*fold)*(cut==8?.76:1.08):0;
            for(int y=150;y<=cy+h;y++)for(int x=cx-w;x<=cx+w;x++){
                double rx=(x-cx)/(double)w,ry=(y-cy+lean*rx)/h,r=rx*rx+ry*ry;
                if(r>1)continue;
                int j=(y-148)*144+x-24;
                double fade=Ramp102((1-r)*8),inner=Ramp102((ry-.32)*1.74);
                double sx=104+rx*7;
                int colour=cut==4?Texel(swatch,71+rx*8,166+6*ry):
                    cut==7?Texel(swatch,86+rx*9,169+ry*5):Texel(swatch,sx,175+10*ry);
                if(quad){
                    // Preserve the warmer shadow behind the near shoulder.
                    int fur=Texel(swatch,119+4*rx,167+8*ry);
                    colour=Tone102(colour,fur,.44+.3*ry);
                }
                // Soft reflected light under the coat with a contact shadow
                // on the receding thigh; retain the texture of the advancing leg.
                double light=.89+.095*rx+.08*ry-.22*r-.13*Ramp102((.76-ry)*3);
                // Both layer orders have the same coverage. Cross the knee
                // over the lining by mixing the two composites: fading the
                // lining first exposed the desktop through the leg's fringe.
                int shade=Shade103(colour,light,fade);
                int leg=stepPixels103[j];
                stepPixels103[j]=Tone102(Over103(leg,shade),Over103(shade,leg),inner);
            }
        }
        // One small reusable lower-body tile per phase. Mirroring, jewellery
        // and expressions never force new copies of these layers.
        void Footfall103(DrawingContext dc,BitmapSource painted,int cut,int theme,int phase,bool coral,int between,int fold=0)
        {
            int material=cut==4||cut==7?theme:0;
            int gait=FourPaws103(cut)?theme:material;
            long key=((long)fold<<42)|(uint)(0x38000000|(gait<<12)|(cut<<7)|(coral&&material!=0?64:0)|(phase&15)|(between<<4));
            ImageSource step;
            if(!looks.TryGetValue(key,out step)){
                if(material==0 && fur103==null)fur103=Cloth103(this[new Frame(104,1)]);
                int[] swatch=material==0?fur103:Cloth103(painted);
                Array.Clear(stepPixels103,0,stepPixels103.Length);
                if(FourPaws103(cut)){
                    // Far legs pass behind the near pair. Both pairs share
                    // one clock, including during starts, stops and turns.
                    for(int side=0;side<2;side++){
                        PrintLeg103(swatch,cut,phase,0,0,side==1,true,between,fold,theme);
                        PrintLeg103(swatch,cut,phase,0,0,side==1,false,between,fold,theme);
                    }
                }else{
                    double mid=cut==3?95:cut==4?95:cut==7?106:cut==2?102:105;
                    PrintLeg103(swatch,cut,phase+8,mid+3,mid+2,false,false,between,fold);
                    PrintLeg103(swatch,cut,phase,mid-4,mid+2,true,false,between,fold);
                }
                Seat103(swatch,cut,phase,between,fold);
                var pic=BitmapSource.Create(144,60,96,96,PixelFormats.Pbgra32,null,stepPixels103,144*4);
                pic.Freeze();step=KeepClassic(key,pic);
            }
            dc.DrawImage(step,new Rect(24,148,144,60));dc.PushClip(hems103[cut]);
        }
    }
}
