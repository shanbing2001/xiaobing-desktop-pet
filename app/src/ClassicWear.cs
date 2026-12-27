using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // The eight original painted outfits each supply six complete silhouettes.
        // Keep one opaque character layer. Trims never contain a second fox.
        static readonly byte[] pattern={0,1,2,3,4,5,6,7,8,1,1,4,4,5,4,5,7,1,2,3,4,4,4,4,6,8,1,1,8};
        readonly ClassicFit[,] classicFits=new ClassicFit[99,8];
        byte[] threadSamples;
        byte[] ReadFabric(BitmapSource b)
        {
            if(b.Format!=PixelFormats.Bgra32)b=new FormatConvertedBitmap(b,PixelFormats.Bgra32,null,0);
            if(threadSamples==null)threadSamples=new byte[W*H*4];
            b.CopyPixels(threadSamples,W*4,0);return threadSamples;
        }
        internal static int ClassicCut(int theme){return theme>=0 && theme<pattern.Length?pattern[theme]:0;}
        internal static bool ClassicHat(int theme)
        {return theme==0 || theme==2 || theme==10 || theme==13 || theme==17 || theme==18 || theme==26;}
        internal ImageSource ClassicLook(Frame f,int theme,int style,int wear=0,int season=0,
                                        bool bed=false,bool moon=false,long clock=-1)
        {
            bool left=f.Row==2;
            if(clock>=0 && theme==0 && wear==0 && season==0 && (left || f.Row==1))
                return ClassicCompose(Animation.At(Move.Stride,clock),0,style,0,0,bed,moon,left);
            return ClassicCompose(f,theme,style,wear,season,bed,moon,false);
        }
        ImageSource KeepClassic(long key,ImageSource image)
        {
            if(lookOrder.Count>=LookLimit)looks.Remove(lookOrder.Dequeue());
            looks.Add(key,image);lookOrder.Enqueue(key);return image;
        }
        ImageSource ClassicCompose(Frame f,int theme,int style,int wear,int season,bool bed,bool moon,bool reverse,
                                   int phase=-1,int capStep=0,int between=0,int feature=-1,int stance=0,bool insideCarton=false)
        {
            if(theme<0 || theme>=pattern.Length)theme=0;
            if(f.Row>=99 && theme==0)theme=f.Row-98;
            if(season<0 || season>6)season=0;
            style&=1023;wear&=255;
            if(theme!=0 || style!=0)season=0;
            if(season!=0)wear=0;
            if(f.Row==0 && season!=0)f=new Frame(63,season-1);
            if(f.Row==63 && season!=0 && !bed && !reverse)return this[f];
            style=Accessory108.Clean(style,wear);
            if(theme==0 && style==0 && wear==0 && season==0 && !bed && !reverse)return this[f];
            // Cache keys above the older artwork ranges, with distinct namespaces
            // for the old wardrobe and seasonal pins. Source action stays in key.
            int variant=season!=0?30:theme;
            int code=season!=0?season:style;
            int key=0x20000000+(variant<<23)+((f.Row*8+f.Column)<<13)+code+(bed?moon?2048:1024:0)+(reverse?4096:0);
            if(phase>=0){
                // The sign bit selects phase-aware keys. Bed and moon use
                // two bits, variant five, style ten, frame ten and phase four.
                key=int.MinValue|(bed?(moon?2:1)<<29:0)|(variant<<24)|(code<<14)|((f.Row*8+f.Column)<<4)|phase;
                // Rows 112..120 are reserved for the three desktop
                // inbetweens per walking frame. Keep the 16 studio keys intact.
                if(between>0 && NativeTrack.Walking(f)){
                    int row=112+(f.Row==1?0:f.Row==2?3:6)+between-1;
                    key=(key&~(127<<7))|(row<<7);
                }
                // The signature routine and the tongue use alternate
                // drawings on the same timing grid, separate from the atlas.
                if(feature>=0){
                    int row=121+feature/16;
                    key=(key&~16383)|(row<<7)|((between&3)<<4)|(feature&15);
                }
                // Only two painted graduation suits can toss the hat. Their
                // dedicated range is disjoint from studio/diary and bed keys.
                if(capStep!=0 && feature<0)key=0x40000000|((theme==19?1:0)<<28)|(code<<18)|((f.Row*8+f.Column)<<8)|(phase<<4)|capStep;
            }
            // The old pins are independent of the fitted suit, even during
            // a sub-frame or a cap toss. Keep the namespaces for swatches intact.
            long composite=(long)(uint)key | ((long)wear<<32) | ((long)(between&3)<<40) | ((long)stance<<42);
            if(insideCarton)composite|=1L<<56;
            ImageSource known;if(looks.TryGetValue(composite,out known))return known;
            var posed=phase<0?Companion.SuitFrame(f,theme):FitPose102(f,theme,phase);
            if(theme!=0 && (f.Row==2 || f.Row==88 && f.Column<2))reverse=!reverse;
            var box=new Rect(0,0,W,H);
            var g=new DrawingGroup{ClipGeometry=new RectangleGeometry(box)};
            using(var d=g.Open())
            {
                d.DrawRectangle(Brushes.Transparent,null,box);
                if(bed){
                    d.DrawImage(moon?Moon:Basket,moon?new Rect(1,117,190,84):new Rect(1,107,190,98));
                    d.PushTransform(new TranslateTransform(29,17));d.PushTransform(new ScaleTransform(.7,.7));
                }
                if(reverse)d.PushTransform(new MatrixTransform(-1,0,0,1,W,0));
                bool boxGame=theme!=0 && f.Row==45 && !insideCarton;
                if(boxGame){
                    d.PushClip(new RectangleGeometry(new Rect(4,0,184,140)));
                    d.PushTransform(new TranslateTransform(0,BoxOffset104(f,phase+.25*between)));
                }
                int neck=(style>>2)&3,pendant=style>>8;
                bool coral=neck==1 || (wear&8)!=0;
                ClassicFit fit;
                if(theme==0 && (style!=0 || wear!=0)){
                    fit=classicFits[f.Row,f.Column];
                    if(fit==null){
                        fit=new ClassicFit(f);fit.Refine(ReadFabric(this[f]),f);
                        classicFits[f.Row,f.Column]=fit;
                    }
                }else fit=new ClassicFit(posed);
                double beat=feature>=0 && feature<48?(feature+.25*between)/3.0:phase+.25*between;
                if(phase>=0){
                    fit=fit.Motion102(f,beat,capStep);
                    if(theme>0){fit.Style104(theme,f,beat);fit.Saddle111(theme,f,beat,stance);}
                }
                var painted=ClassicFabric(posed,fit,theme,coral);
                if(fit.pose==4)painted=RaisedPaws103((BitmapSource)painted,fit,theme,coral);
                bool walking=theme!=0 && fit.pose==1 && (NativeTrack.Walking(f) ||
                    f.Row==78 || f.Row==88 || f.Row==98 || f.Row==71 || f.Row==36 || f.Row==68);
                int step=walking?(
                    NativeTrack.Walking(f)?(phase>=0?phase:(f.Row==87?f.Column*16/6:f.Column*2)):
                    f.Row==71?f.Column*16/Counts[71]:(f.Row==36 || f.Row==68)?Math.Max(0,phase):0):0;
                int offset=NativeTrack.Walking(f)?between:0;
                int fold=0;
                if(walking && stance>0){
                    step=((stance-1)&63)>>2;offset=(stance-1)&3;fold=(stance-1)>>6;
                }
                if(walking){
                    if(fit.cut==7){
                        var standing=new Frame(98+fit.cut,0);
                        var glove=ClassicFabric(standing,new ClassicFit(standing),theme,coral);
                        fit.StrideSleeve105(d,(BitmapSource)glove,theme,step+.25*offset,fold);
                    }
                    Footfall103(d,(BitmapSource)painted,fit.cut,theme,step,coral,offset,fold);
                }
                if(phase>=0 && theme!=0)fit.Paint102(d,painted,box,style,
                    Undercoat102((BitmapSource)painted,theme,fit,coral),capStep>0?this[new Frame(0,0)]:null);
                else d.DrawImage(painted,box);
                if(walking)d.Pop();
                if(theme>8)ClassicEmbroidery.Paint(d,theme,fit,style|((wear&144)!=0?64:0)|((wear&99)!=0?1:0));
                if(season!=0 && f.Row!=63)
                {
                    d.PushTransform(new MatrixTransform(PinPose(f,season-1)));
                    d.DrawImage(Trim(season-1),new Rect(-40,-40,80,60));d.Pop();
                }
                if(style!=0 || wear!=0)ClassicTrim(d,posed,fit,style,wear,neck,pendant,theme);
                if(feature>=0 && feature<48)DressedProps.Signature104(d,theme,fit,feature+.25*between);
                if(feature>=48)DressedProps.Tongue104(d,fit,feature-48);
                if(walking && fit.cut!=7)fit.StrideSleeve105(d,(BitmapSource)painted,theme,step+.25*offset,fold);
                if(phase>=0 && theme!=0)fit.Sleeves102(d,painted,box);
                if(boxGame){d.Pop();d.Pop();}
                if(reverse)d.Pop();
                if(theme!=0 && f.Row<99 && !insideCarton)DressedProps.Paint(d,f,this,theme,fit,phase);
                if(bed){d.Pop();d.Pop();}
            }
            g.Freeze();var image=new DrawingImage(g);image.Freeze();
            // FitPose walking drawings are sampled at native resolution before
            // the live expression pass. Keep those pixels in the bounded lookup
            // instead of holding a full drape tile plus the entire vector tree.
            // Do not flatten zoomable diagrams or the legacy wardrobe drawings.
            if(phase>=0 && theme>0 && !bed && NativeTrack.Walking(f)){
                Read102(image);
                var walking=BitmapSource.Create(W,H,96,96,PixelFormats.Pbgra32,null,source102,W*4);
                walking.Freeze();
                input102=walking;
                return KeepClassic(composite,walking);
            }
            return KeepClassic(composite,image);
        }
        // Measured in native 192 x 208 artwork coordinates. Each row records
        // the eye bridge, tilt, visible pendant and crown for one outfit.
        internal sealed partial class ClassicFit
        {
            internal readonly int cut,pose;
            internal double x,y,angle,cx,cy,hx,hy,scale=1,span=18;
            internal bool hideEyes,hideCap,hideNeck,sleep,side,profile,back,foundPendant;
            static readonly int[,] pins={
                {87,90,-9,90,145,81,48, 125,83,-17,131,139,106,46, 95,91,-19,104,146,79,51, 89,89,-18,94,145,76,49, 93,82,-10,97,137,82,43, 77,146,-26,35,182,61,104},
                {86,91,-9,88,143,81,49, 128,83,-18,137,135,113,45, 91,116,-20,101,159,79,72, 88,88,-14,92,143,78,49, 90,87,-15,94,143,85,46, 73,139,-32,110,166,58,95},
                {89,103,-10,92,155,80,62, 124,98,-17,130,149,104,64, 107,111,-24,115,159,91,66, 89,101,-14,96,157,76,64, 89,98,-16,97,150,81,58, 80,151,-23,61,189,63,108},
                {87,96,-7,90,149,83,51, 127,91,-12,134,145,113,46, 94,98,-24,102,149,80,49, 90,94,-9,94,148,81,49, 96,92,-2,96,146,95,49, 81,153,-21,40,189,67,104},
                {93,96,-9,95,138,89,43, 142,95,-14,143,139,118,45, 96,108,-22,103,146,83,52, 95,98,-13,98,140,84,49, 95,90,-13,99,133,87,39, 88,145,-28,45,180,71,95},
                {93,105,-8,94,159,87,62, 135,101,-15,132,158,112,62, 98,107,-13,107,162,85,65, 90,104,-6,90,160,81,59, 93,102,-6,94,158,87,63, 72,161,-19,43,187,62,116},
                {93,92,-10,96,150,89,49, 129,88,-12,132,145,107,46, 102,101,-22,110,155,86,56, 92,94,-8,101,149,78,51, 98,86,-12,105,143,88,45, 82,153,-25,45,188,69,112},
                {102,98,-6,103,152,97,54, 127,95,-12,136,153,107,50, 104,102,-20,118,153,90,54, 90,98,-11,97,153,84,54, 99,95,-14,102,152,93,51, 81,151,-26,46,183,66,111}
            };
            internal ClassicFit(Frame f)
            {
                int r=f.Row,c=f.Column;
                if(r>=99)
                {
                    cut=r-98;pose=c;int a=cut-1,j=c*7;
                    x=pins[a,j];y=pins[a,j+1];angle=pins[a,j+2];cx=pins[a,j+3];cy=pins[a,j+4];
                    hx=pins[a,j+5];hy=pins[a,j+6];
                    side=c==1;sleep=c==5;hideNeck=sleep || c==3;
                    span=side?14:cut==8?16:17;
                    scale=sleep?.83:side?.87:1;
                    return;
                }
                Anchor(f,out x,out y,out angle,out scale);
                var row=crowns[r];int k=row.Length==3?0:3*c;
                hx=row[k]*2;hy=row[k+1]*2;
                bool left=r==2;
                side=left || r==1 || r==87 || (r==78 && c>=4) || (r==98 && c<2);
                profile=r==87 || r==9 && c==4 || r==10 && c==4;
                back=r==47 && c>=3;
                sleep=r==13 && c>=3 || r==16 && c>=3 || (r==60 || r==61 || r==90) && c>=2 ||
                      r==51 && c>=4 || r==48 && c>=3 || r==80 && c>=3;
                if(r==1 || r==2){x=left?45:147;y=hy+33;angle=left?14:-14;hx=left?72:120;hy-=11;}
                if(r==87){x=155;y=hy+42;hx=128;hy+=8;angle=0;}
                span=side?14:18;
                if(r==0){x=90;y=c==1?84:88;angle=-10;hy=47;}
                if(r==12){x=90;y=87;}
                if(r==13 && c>=3){x=87;y=141;angle=-14;}
                hideEyes=back || sleep || r==32 || r==63 || r==15 && c>=2 || r==22 && c>=2 ||
                    r==93 && c>=2 || r==59 && c>=3 ||
                    r==36 && c>=3 || r==45 && c>=2 && c<=3 || r==85 && c>=3;
                hideCap=r==34 || r==39 || r==58 || r==63 || r==31 && c>=3 || r==36 && c>=3;
                hideNeck=back || sleep || r==22 || r==23 || r==32 || r==33 || r==41 || r==17 ||
                         r==18 || r==19 || r==21 || r==28 || r==29 || r==30 || r==50 || r==74 ||
                         r==43 || r==45 || r==52 || r==56 || r==63 || r==96 && c>=3;
                cx=x+3;cy=Math.Min(179,y+54*scale);
                if(r==0 || r==9 || r==10){cx=93;cy=144;}
                if(r==1 || r==2){cx=left?48:144;cy=hy+96;}
                if(r==87){cx=158;cy=hy+91;}
            }
            internal void Pendant(byte[] bytes)
            {
                // Sapphire centre, when present. Ignore blue tail highlights and
                // the iris by limiting the search to the expected neck area.
                int x0=Math.Max(2,(int)cx-30),x1=Math.Min(W-2,(int)cx+30),
                    y0=Math.Max(95,(int)cy-28),y1=Math.Min(H-3,(int)cy+29);
                int sumX=0,sumY=0,count=0;
                for(int row=y0;row<=y1;row++)
                for(int col=x0;col<=x1;col++)
                {
                    int i=(row*W+col)*4;
                    if(bytes[i+3]>224 && bytes[i]>219 && bytes[i+1]>104 && bytes[i]-bytes[i+1]>56 && bytes[i+2]<43){
                        sumX+=col;sumY+=row;count++;
                    }
                }
                if(count>=7){cx=(double)sumX/count+.5;cy=(double)sumY/count-4;foundPendant=true;}
                else hideNeck=true;
            }
            // Extract two separate dark eye contours on the original motion
            // sheets. Exclude the mouth, scarf and nose from the eye centres.
            // Only computed once for each frame with an accessory.
            internal void Refine(byte[] data,Frame f)
            {
                Pendant(data);
                if(hideEyes || profile || f.Row==1 || f.Row==2 || f.Row==9 || f.Row==10 || f.Row==0)return;
                var eyes=new System.Collections.Generic.List<Rect>();
                int lo=Math.Max(3,(int)x-44),hi=Math.Min(W-4,(int)x+44),
                    top=Math.Max(3,(int)y-41),bottom=Math.Min(H-4,(int)y+26);
                int[] queue=new int[(hi-lo+1)*(bottom-top+1)];
                for(int row=top;row<=bottom;row++)
                for(int col=lo;col<=hi;col++){
                    int origin=row*W+col;
                    if(!Dark(data,origin))continue;
                    queue[0]=origin;data[origin*4+3]=0;
                    int n=1,x0=col,x1=col,y1=row;
                    for(int i=0;i<n;i++){
                        int yy=queue[i]/W,xx=queue[i]%W;
                        x0=Math.Min(x0,xx);x1=Math.Max(x1,xx);y1=Math.Max(y1,yy);
                        for(int a=Math.Max(top,yy-1);a<=Math.Min(bottom,yy+1);a++)
                        for(int b=Math.Max(lo,xx-1);b<=Math.Min(hi,xx+1);b++){
                            int q=a*W+b;if(!Dark(data,q))continue;
                            data[q*4+3]=0;queue[n++]=q;
                        }
                    }
                    if(n>=17 && x1-x0>=9 && x1-x0<=33 && y1-row<=23)
                        eyes.Add(new Rect(x0,row,x1-x0+1,y1-row+1));
                }
                double best=60;
                Point left=new Point(),right=new Point();
                foreach(var u in eyes)foreach(var v in eyes)
                {
                    var one=new Point(u.Left+u.Width*.5,u.Top+u.Height*.5);
                    var two=new Point(v.Left+v.Width*.5,v.Top+v.Height*.5);
                    double dx=two.X-one.X,dy=two.Y-one.Y;
                    if(dx<20 || dx>49 || Math.Abs(dy)>24)continue;
                    double score=Math.Abs(dx-36)*1.1+Math.Abs(dy+5)*.56+Math.Abs(u.Width-v.Width)+
                        Math.Abs(u.Height-v.Height)*.6+Math.Abs((one.X+two.X)*.5-x)*.8+Math.Abs((one.Y+two.Y)*.5-y)*.44;
                    if(score<best){best=score;left=one;right=two;}
                }
                if(best==60)return;
                x=(left.X+right.X)*.5;y=(left.Y+right.Y)*.5+1.1;
                angle=Math.Atan2(right.Y-left.Y,right.X-left.X)*180/Math.PI;
                span=Math.Min(21,Math.Max(14,(right-left).Length*.49))/(side?1:scale);
            }
            static bool Dark(byte[] data,int p)
            {int i=p<<2;return data[i+3]>225 && data[i+2]<90 && data[i+1]<88 && data[i]<138 && (data[i]<69 || data[i]-data[i+2]<38);}
        }
    }
}
