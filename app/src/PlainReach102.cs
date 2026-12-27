using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // These are the actual paw contours on Fox.png row 3 and Friends.png
        // row 0. A neighbouring cel supplies only the patch of scarf and fur
        // that the paw used to hide. All other pixels stay in their own cel.
        sealed class ReachCut102
        {
            internal readonly Geometry near,far;
            internal readonly Point palm,other;
            internal readonly byte[] mask;
            static Geometry Trace(string path)
            {
                var g=Geometry.Parse(path);g.Freeze();return g;
            }
            internal ReachCut102(int x,int y,string a,int u=0,int v=0,string b=null)
            {
                palm=new Point(x,y);other=new Point(u,v);
                near=Trace(a);if(b!=null)far=Trace(b);
                var visual=new DrawingVisual();
                using(var dc=visual.RenderOpen()){
                    var allowance=new Pen(Brushes.White,4);
                    dc.DrawGeometry(Brushes.White,allowance,near);
                    if(far!=null)dc.DrawGeometry(Brushes.White,allowance,far);
                }
                var raster=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
                raster.Render(visual);
                var pixels=new int[W*H];raster.CopyPixels(pixels,W*4,0);
                mask=new byte[W*H];
                for(int i=0;i<mask.Length;i++)mask[i]=(byte)((uint)pixels[i]>>24);
            }
        }
        static class ReachPatterns102
        {
            internal static readonly ReachCut102[] wave={
                null,
                new ReachCut102(111,141,
                    "M104,134 Q108,127 110.5,109 C112,95.5 132,96.5 133.4,109 Q131,125 116,145 Q108,148 104,134Z"),
                new ReachCut102(114,137,
                    "M107,130 Q113,117 128,99 C136,89 149,92.5 149,104 Q149,112 142,118 Q130,129 119,141 Q111,145 107,130Z")
            };
            internal static readonly ReachCut102[] stretch={
                null,
                new ReachCut102(72,150,
                    "M64,147 Q64,137 79,129 C91,121 101,134 89,147 L78,157 Q65,163 64,147Z",116,150,
                    "M95,136 C96,123 113,124 122,136 C132,149 118,166 108,155 Q96,147 95,136Z"),
                new ReachCut102(72,136,
                    "M65,139 C57,131 43,111 36,100 C29,89 38,76 51,81 Q57,83 61,96 L74,118 Q87,137 78,142 Q73,145 65,139Z",116,136,
                    "M108,133 Q115,125 123,103 L128,86 C132,72 151,75 151,90 Q150,100 140,116 L124,141 Q110,151 108,133Z"),
                new ReachCut102(73,135,
                    "M64,138 Q48,121 29,104 C19,96 28,79 41,84 Q61,101 75,115 Q84,128 86,133 Q82,145 64,138Z",116,134,
                    "M110,133 Q122,118 143,87 C151,75 167,82 165,95 Q164,99 158,104 Q137,121 124,141 Q113,145 110,133Z"),
                new ReachCut102(69,144,
                    "M57,139 L58,119 C62,105 82,108 82,121 L80,144 Q78,151 68,151 Q58,150 57,139Z",121,141,
                    "M112,143 L111,118 C116,99 136,102 134,121 L132,138 Q129,148 120,147 L112,143Z")
            };
            // The palm leaves the chest in an arc. Its speed slows near
            // either extreme and accelerates crossing the centre.
            internal static readonly double[] waveAngle={0,83,40,10,-2,-9,2,5,17,-2,-11,1,4,32,84,0};
        }
        BitmapSource ReachBacking102(int row,int col,BitmapSource source,ReachCut102 cut,bool smooth)
        {
            int key=0x34000000+(row<<4)+col;
            if(smooth)key+=0x00800000;
            ImageSource known;
            if(looks.TryGetValue(key,out known))return (BitmapSource)known;
            var data=new byte[W*H*4];Buffer.BlockCopy(ReadFabric(source),0,data,0,data.Length);
            var behind=ReadFabric(this[new Frame(row,0)]);
            for(int i=0;i<cut.mask.Length;i++){
                int k=i*4,m=cut.mask[i];
                int x=i%W,y=i/W;
                if(row==3){
                    if(y>=95 && y<126 && x>=102 && x<153){
                        int fade=Math.Min(Math.Min(x-102,153-x),Math.Min(y-95,126-y));
                        m=Math.Max(m,Math.Min(255,fade*52));
                    }
                    if(y<133)m=Math.Min(255,m*2);
                    if(x<106 && y>126)m=m*Math.Max(0,x-101)/5;
                    // The lifted wrist can uncover another few pixels at the
                    // joint. Keep the shaded elbow under the feathered end.
                    int fold=smooth?123:127;
                    if(y>fold)m=m*Math.Max(0,fold+10-y)/10;
                }else if(col==1 || col==4){
                    // The knot and lower cuff remain in their original cel.
                    int distance=Math.Abs(x-95);
                    if(col==1 && !smooth && distance<12)continue;
                    if(y>127)m=m*Math.Max(0,141-y)/14;
                    if(col==1 && smooth && distance<18 && y>122 && y<167){
                        // With moving wrists the old tips would show on top of
                        // the scarf. Uncover the centre of its blue ribbon too,
                        // carrying the clasp and pendant together as one patch.
                        int feather=Math.Min(18-distance,Math.Min(y-122,167-y));
                        m=Math.Max(m,Math.Min(255,feather*54));
                    }
                }else{
                    if(x>60 && x<123 && y<106)continue;
                    if(y>114)m=m*Math.Max(0,130-y)/16;
                    if(y<126 && x>66 && x<120)continue;
                    if(smooth && y<133 && (x<58 || x>132) && behind[k+3]<90)
                        m=Math.Max(m,cut.mask[i]);
                }
                if(m==0)continue;
                int bg=row==3?k+4*(W+2):k;
                int a=behind[bg+3]*m,b=data[k+3]*(255-m),sum=a+b;
                if(sum!=0)for(int j=0;j<3;j++)data[k+j]=(byte)((behind[bg+j]*a+data[k+j]*b+sum/2)/sum);
                data[k+3]=(byte)((sum+127)/255);
            }
            var result=BitmapSource.Create(W,H,96,96,PixelFormats.Bgra32,null,data,W*4);
            result.Freeze();return (BitmapSource)KeepClassic(key,result);
        }
        static void PaintReach102(DrawingContext d,ImageSource cel,Rect area,Geometry clip,Point at,double rotation,double up)
        {
            d.PushTransform(new TranslateTransform(0,up));
            d.PushTransform(new RotateTransform(rotation,at.X,at.Y));
            var feather=new LinearGradientBrush(Colors.White,Colors.Transparent,90);
            feather.GradientStops.Add(new GradientStop(Colors.White,.84));
            d.PushOpacityMask(feather);
            d.PushClip(clip);d.DrawImage(cel,area);
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
        // A stroke is attached to ONE painted forearm. Its keys are the local
        // fraction of the stroke, degrees about the painted joint and vertical
        // displacement in source pixels. The next drawing owns its own origin.
        sealed class ReachStroke106
        {
            readonly double start,span;
            readonly double[] keys;
            internal ReachStroke106(Move move,int first,int next,params double[] keys){
                double length=Animation.Get(move).Duration;
                start=NativeTrack.Time(move,first)/length;
                span=NativeTrack.Time(move,next)/length-start;
                this.keys=keys;
            }
            double Slope(int k,int axis){
                int a=k==0?k:k-3,b=k+3>=keys.Length?k:k+3;
                double l=keys[k+axis]-keys[a+axis],r=keys[b+axis]-keys[k+axis];
                if(a==k)return r/(keys[b]-keys[k]);
                if(b==k)return l/(keys[k]-keys[a]);
                if(l*r<=0)return 0;
                l/=keys[k]-keys[a];r/=keys[b]-keys[k];
                return 2*l*r/(l+r);
            }
            double At(int k,int axis,double u,double width){
                double a=keys[k+axis],b=keys[k+3+axis],v=1-u;
                return a+(b-a)*u*u*(3-2*u)+u*v*width*(v*Slope(k,axis)-u*Slope(k+3,axis));
            }
            internal void Sample(double t,out double angle,out double dy,out double follow){
                double q=Math.Min(1,Math.Max(0,(t-start)/span));
                int k=0;
                while(k+6<keys.Length && q>keys[k+3])k+=3;
                double width=keys[k+3]-keys[k],u=(q-keys[k])/width;
                angle=At(k,1,u,width);dy=At(k,2,u,width);
                follow=Math.Sin(q*Math.PI*2)*Math.Sin(q*Math.PI);
            }
        }
        static class ReachStrokes106
        {
            // The folded and extended cels have different widths and real
            // wrist lengths. Match their tip positions at the handoff without
            // averaging their shoulder marks or blending two paws.
            static readonly ReachStroke106 lift=new ReachStroke106(Move.Wave,1,5,
                0,142,-6.5, .105,126,-4.5, .27,84,1, .50,25,-1.25, .74,-5,-3.25, 1,9.5,-7.35);
            static readonly ReachStroke106 out1=new ReachStroke106(Move.Wave,5,8,
                0,-16.7,7.25, .54,9,1.1, 1,-15.8,7.15);
            static readonly ReachStroke106 back=new ReachStroke106(Move.Wave,8,10,
                0,11.5,-7.35, .50,-8,-2.65, 1,9.5,-7.35);
            static readonly ReachStroke106 out2=new ReachStroke106(Move.Wave,10,13,
                0,-16.7,7.25, .42,8,1.2, .705,-8,2.45, 1,-3.7,9.55);
            static readonly ReachStroke106 lower=new ReachStroke106(Move.Wave,13,15,
                0,29.4,-8.05, .24,43,-5.4, .48,73,.1, .82,133,2.1, 1,151,1.7);

            // Gather in front of the scarf, lift past the cheeks, open out
            // over the yawn, then lower with a small rebound in the wrists.
            static readonly ReachStroke106 gather=new ReachStroke106(Move.Stretch,3,5,
                0,4,2.3, .34,8,1.5, 1,-8,-2.7);
            static readonly ReachStroke106 cheeks=new ReachStroke106(Move.Stretch,5,6,
                0,10,2.3, .49,2,-.7, 1,-8,-2.8);
            static readonly ReachStroke106 extend=new ReachStroke106(Move.Stretch,6,9,
                0,1.8,3.6, .57,.6,-1.8, 1,-2.3,-.7);
            static readonly ReachStroke106 open=new ReachStroke106(Move.Stretch,9,15,
                0,10.5,.42, .32,0,-2.9, .61,-4.8,-1.8, .79,-3,.6, 1,10,.27);
            static readonly ReachStroke106 fold=new ReachStroke106(Move.Stretch,15,17,
                0,-2.3,-.35, .5,-1,1, 1,1.9,3.7);
            static readonly ReachStroke106 rest=new ReachStroke106(Move.Stretch,17,20,
                0,-8,-2.8, .43,7,.9, .64,4,.35, 1,10,2.8);
            internal static ReachStroke106 Get(bool waving,int col,int phase){
                if(waving){
                    if(col==2)return phase<10?out1:out2;
                    return phase<8?lift:phase<13?back:lower;
                }
                if(col==1)return gather;
                if(col==2)return phase<10?extend:fold;
                if(col==3)return open;
                return phase<11?cheeks:rest;
            }
        }
        internal ImageSource PlainReach102(ImageSource source,Frame f,int phase,double sample106=0)
        {
            if(f.Row!=3 && f.Row!=14)return source;
            int col=f.Column;
            phase=Math.Max(0,Math.Min(15,phase));
            bool waving=f.Row==3;
            if(waving && (phase==1 || phase==14))col=1;
            if(col<1 || col>(waving?2:4))return source;
            // Separate from legacy phase, costume and stance keys. The shared
            // LookLimit bounds the FIFO. Derive the pose from its stamp too,
            // so visiting a neighbouring time first cannot alter a replay.
            bool smooth=sample106>=1 && sample106<=2;
            const int ticks=1800;
            int stamp=smooth?(int)Math.Round((sample106-1)*ticks):0;
            long key=smooth?(1L<<57)|((long)f.Row<<19)|((long)col<<15)|((long)phase<<11)|(uint)stamp:
                0x35000000+(f.Row<<9)+(f.Column<<4)+phase;
            ImageSource cached;
            if(looks.TryGetValue(key,out cached))return cached;
            var cut=waving?ReachPatterns102.wave[col]:ReachPatterns102.stretch[col];
            var original=this[new Frame(f.Row,col)];
            var backing=ReachBacking102(f.Row,col,original,cut,smooth);
            double angle=0,up=0,follow=0;
            if(smooth)ReachStrokes106.Get(waving,col,phase).Sample(stamp/(double)ticks,out angle,out up,out follow);
            else if(waving)angle=ReachPatterns102.waveAngle[phase];
            else switch(col){
                case 1:angle=phase<=2?2:-5;up=phase<=2?.2:-1.5;break;
                case 2:angle=phase<5?-4:phase>=10?-3:-1;up=phase<5?1.4:phase>=10?1:0;break;
                case 3:angle=phase<7?5:phase==7?1:phase==8?-2:-4;up=phase<7?-.4:0;break;
                case 4:angle=phase<12?-5:2;up=phase<12?-1.6:.5;break;
            }
            var area=new Rect(0,0,W,H);
            var group=new DrawingGroup{ClipGeometry=new RectangleGeometry(area)};
            using(var d=group.Open()){
                d.DrawRectangle(Brushes.Transparent,null,area);
                d.DrawImage(backing,area);
                PaintReach102(d,original,area,cut.near,cut.palm,angle,up);
                if(cut.far!=null){
                    // The outer paw in the yawn drawing is a little longer.
                    double offset=smooth && col==3?Ramp102(angle/10):0;
                    PaintReach102(d,original,area,cut.far,cut.other,-angle+.86*follow-4.65*offset,up+.48*follow+3.35*offset);
                }
            }
            group.Freeze();var image=new DrawingImage(group);image.Freeze();
            return KeepClassic(key,image);
        }
    }
}
