using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Xiaobing
{
    // In the local coordinates of a 192 x 208 cel. Position channels are in
    // pixels; expressive channels have neutral value zero. A single cel always
    // owns the outline, so the old costume can never bleed through an edge.
    internal struct Ink102
    {
        internal Frame key;
        // Keep the captured stance independent from the upper body clock.
        internal int stance110;
        internal double fold110,look110,hip111,shoulder111;
        internal Move move;
        internal int phase,between103,special104;
        // Zero denotes an original static asset. The sampled pose stores
        // 1 + elapsed fraction, keeping frame zero distinct from old callers.
        internal double sample106,spineY106,spineX106,hinge106;
        internal double headX,headY,tilt,tail,breath,earL,earR,eyeX,eyeY,lid,tuft,reach,
                        arc,fore,back,lift,heel,body,jewel,hat;
        internal double smile110,ruff110,tip110,doze110;
        internal bool walk,left;
        static readonly double[] gaitY={0,-1,-3,-5,-6,-5,-3,-1,0,-1,-3,-5,-6,-5,-3,-1};
        static readonly double[] arcY={0,1,3,5,5,1,-7,-15,-23,-29,-32,-30,-25,-17,-9,0,3,2,1,0};
        // Interstitial toe positions for each running cel, relative to that
        // cel's paw. These offsets are only applied below the scarf, reflected
        // for left travel. The two pairs are out of phase while airborne.
        static readonly double[] foreX={0,8,-2,4,0,-11,5,-3,0,6,-3,5,0,-8,4,-4};
        static readonly double[] rearX={0,-11,6,-3,0,13,-6,0,0,-10,6,-4,0,10,-6,0};
        static readonly double[] foreY={0,-3,1,-5,0,9,-5,1,0,-3,1,-6,0,8,-4,1};
        static readonly double[] rearY={0,-2,0,-6,0,8,-4,0,0,-1,0,-5,0,7,-4,0};
        static readonly double[] cheek={0,1,2,4,6,7,6,4,2,-1,-4,-6,-6,-4,-2,0,1,0};
        static readonly double[] sleepy={0,1,1,2,2,0,-2,-2,0,3,6,10,15,20,26,31,36,39,41,42};
        static readonly double[] wave={0,-7,16,8,2,7,0,-3,-5,2,6,-1,-4,10,-5,0};
        static readonly double[] stretch={0,1,2,2,0,-4,9,4,1,-1,-3,-4,-4,-3,-2,-2,1,-8,-4,-1,-3,-1,0,0};
        static double Smooth(double x){x=Desktop.Clamp(x,0,1);return x*x*(3-2*x);}
        internal static Ink102 Pose(Move m,int i,int suit,int between=0)
        {
            int count=NativeTrack.Count(m);
            int sub=m==Move.Dress && suit!=0 && i<count-1?between&3:0;
            double s=(i+sub*.25)/Math.Max(1,count-1),q=s*Math.PI,w=q*2;
            var p=new Ink102{key=NativeTrack.Key(m,i),move=m,phase=NativeTrack.Phase(m,i)};
            p.between103=sub;
            bool dressed=suit!=0;
            p.breath=Math.Sin(q);p.tail=1.8*Math.Sin(w-.3)*p.breath;
            p.jewel=Math.Sin(w)*1.1;
            switch(m)
            {
                case Move.Idle:
                    // Counter the five-pixel change of height already painted in cel 1.
                    p.breath=(1-Math.Cos(i*Math.PI/8))*.5;
                    p.headY=-4.3*p.breath+(!dressed && p.key.Column==1?4:0);
                    p.tail=3*Math.Sin(i*Math.PI/8-.38);
                    p.lid=i==10?1:(i==9 || i==11)?.54:0;
                    p.earL=i==3?.32:i==4?.67:i==5?.19:0;
                    double cycle=i*Math.PI/8;
                    p.smile110=.62*p.breath;p.ruff110=.68*p.breath;
                    p.tip110=.72*(Math.Sin(cycle-1.1)-Math.Sin(cycle-.38));
                    break;
                case Move.Left:case Move.Right:case Move.Stride:
                    p.walk=true;p.left=m==Move.Left;
                    p.body=gaitY[i]*.3;
                    p.between103=dressed?(between&3):0;
                    double qstep=i+.25*p.between103;
                    if(dressed){
                        double bounce=.5-.5*Math.Cos((qstep-.78)*Math.PI/4);
                        p.body=.48-3.08*bounce;
                        p.breath=.6*bounce;
                        p.headY=.45*Math.Sin((qstep-.64)*Math.PI/4);
                    }
                    p.tail=Math.Sin((qstep-2)*Math.PI/8)*5;
                    p.jewel=2*Math.Sin((qstep-1)*Math.PI/4);
                    p.tilt=.9*Math.Sin((qstep-1)*Math.PI/4);
                    if(!dressed && m!=Move.Stride){
                        // Actual takeoff, flight and contact heights of the running sheet.
                        int c=p.key.Column%4;
                        p.headY=(c==2?4:c==1?1:c==3?-1:0)+p.body;
                        if(c==2)p.body+=7;
                        p.fore=foreX[i];p.back=rearX[i];
                        p.lift=-foreY[i];p.heel=-rearY[i];
                    }
                    break;
                case Move.Jump:
                    double y=arcY[i];
                    p.arc=y;
                    // Painted apex is already 36 px above the baseline.
                    p.body=dressed?0:(i<6 || i>=15?0:y+(p.key.Column==2?36:p.key.Column==3?16:0));
                    p.headY=(i<6 || i>=15?y*1.35:0)-(p.key.Column==1 && !dressed?10:0);
                    p.tail=5*Math.Sin(2*w-.4)*Math.Sin(q)+1.8*s*s;
                    p.earL=p.earR=i<6?i*.1:i>13?.65*Math.Sin((i-13)*Math.PI/6):0;
                    p.jewel=-3*Math.Sin(w);break;
                case Move.Land:
                    p.headY=6*Math.Sin(q)*Math.Cos(2.6*q);
                    p.body=i<3?9+i*3:0;p.tail=5*Math.Sin(w);break;
                case Move.Wave:
                    p.headX=-2.4*Math.Sin(q);
                    p.tilt=-1.9*Math.Sin(w);p.reach=wave[i];p.tail=3*Math.Sin(w*2);
                    p.earR=.34*Math.Max(0,Math.Sin(2*w));break;
                case Move.Stretch:
                    p.reach=stretch[i];p.headY=-5.8*Math.Sin(q)*Math.Sin(q)+2*Math.Sin(2*w);
                    p.tilt=1.4*Math.Sin(w);p.tail=-4*Math.Sin(q)-1.1*s;break;
                case Move.Rub:case Move.Nuzzle:
                    p.headX=cheek[i];p.tilt=cheek[i]*.71;
                    p.headY=2.3*Math.Sin(2*w);p.earL=.62*Math.Max(0,Math.Sin(w));
                    p.earR=.65*Math.Max(0,-Math.Sin(w));p.tail=4*Math.Sin(w-.5)+1.35*s;
                    p.lid=Smooth(s*5);break;
                case Move.Sleep:case Move.Wake:
                    double down=m==Move.Sleep?sleepy[i]:42*(1-Smooth(s*1.55));
                    int col=p.key.Row==13?p.key.Column:-1;
                    double painted=col>=3?42:col==2?16:0;
                    p.headY=down-painted;
                    p.tilt=down*-.078+(m==Move.Wake?Math.Sin(5*w)*Math.Sin(q)*2:0);
                    p.tail=-4*Math.Sin(q);p.breath=.7*Math.Sin(w);
                    p.doze110=-1.24*Math.Sin(q);p.tip110=-1.23*Math.Sin(q)*Math.Sin(w-.56);
                    p.lid=m==Move.Wake?1-Smooth((s-.53)*3):Smooth(s*3);
                    if(m==Move.Wake){p.tuft=Math.Sin(5*w)*Math.Sin(q);p.earR=.5*Math.Sin(3*q);}
                    break;
                case Move.Rise:
                    p.headY=4*Math.Sin(w);p.tilt=3*Math.Sin(q);break;
                case Move.Carry:
                    p.headY=-3*Math.Sin(q);p.reach=4*Math.Sin(w);break;
                case Move.Paw:case Move.Offer:case Move.Cuddle:case Move.Embrace:case Move.Hold:
                    p.reach=-6*Math.Sin(q);p.headY=2*Math.Sin(w);break;
                case Move.Chin:case Move.Lean:case Move.Cheek:case Move.Squeeze:
                    p.headX=4*Math.Sin(w);p.tilt=2.5*Math.Sin(w);
                    p.headY=(m==Move.Chin?-4:2)*Math.Sin(q);break;
                default:
                    p.headY=-1.4*Math.Sin(q);break;
            }
            if(dressed)OutfitScore104.Score(ref p,suit,i,count);
            else if(m==Move.Dress)p.key=new Frame(76,i/8);
            return p;
        }
    }

    internal sealed partial class Sprites
    {
        const int InkLimit=80;
        readonly Dictionary<long,ImageSource> strip102=new Dictionary<long,ImageSource>();
        readonly Queue<long> order102=new Queue<long>();
        readonly int[] source102=new int[W*H],output102=new int[W*H];
        ImageSource input102;
        RenderTargetBitmap plate102;
        DrawingVisual canvas102;
        WriteableBitmap display102;
        internal ImageSource Display102(Ink102 p,int theme,int style,int wear,int season,bool bed,bool moon)
        {
            return Resolve102(p,theme,style,wear,season,bed,moon,true);
        }
        int pending102;
        static readonly Rect bounds102=new Rect(0,0,W,H);
        internal int InkCount102{get{return strip102.Count;}}
        long previewAccess110;
        internal void TrimRest110(long now){
            if(now-idleAccess1053>=45000)idleLayers1053=null;
            if(now-previewAccess110<45000)return;
            while(order102.Count>12)strip102.Remove(order102.Dequeue());
            if(now-lastTravel110>45000)
                while(lookOrder.Count>48)looks.Remove(lookOrder.Dequeue());
        }
        long lastTravel110;
        internal void Trim102()
        {
            strip102.Clear();order102.Clear();looks.Clear();lookOrder.Clear();input102=null;plate102=null;canvas102=null;pending102++;
            idleLayers1053=null;
            source104=null;cloth104=null;shifted104=null;threadSamples=null;fur103=null;
        }
        // Split work into idle dispatches. A change of outfit invalidates all
        // pending work. Loading optional rooms, music or keepsakes is unnecessary.
        internal void Warm102(int theme,int style,int wear=0)
        {
            int version=++pending102,at=0;
            Move[] moves={Move.Idle,Move.Right,Move.Left,Move.Wave,Move.Rub,Move.Jump,Move.Sleep,Move.Wake,Move.Stretch};
            var dispatcher=Dispatcher.CurrentDispatcher;
            Action step=null;
            step=delegate{
                if(version!=pending102 || dispatcher.HasShutdownStarted)return;
                Move m=moves[at++];
                if(theme!=0 || m==Move.Idle || m==Move.Wave || m==Move.Right || m==Move.Left || pictures[Animation.Get(m).Row,0]!=null)
                    NativeSample(m,m==Move.Wave?2:m==Move.Stretch?6:0,theme,style,wear,0);
                if(at<moves.Length)dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,step);
            };
            dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,step);
        }
        internal ImageSource NativePreview(Move m,int index,int theme,int style,int wear=0)
        {
            index=Math.Min(NativeTrack.Count(m)-1,Math.Max(index,0));
            var image=NativeSample(m,index,theme,style,wear,0);
            if(theme==0 || m!=Move.Jump && m!=Move.Land)return image;
            // In the desktop window the same displacement is applied by PetView.
            double y=m==Move.Jump?Ink102.Pose(m,index,theme).arc:-9*Math.Sin(Math.PI*index/9);

            var group=new DrawingGroup{ClipGeometry=new RectangleGeometry(bounds102)};
            using(var d=group.Open()){
                d.DrawRectangle(Brushes.Transparent,null,bounds102);
                d.PushTransform(new ScaleTransform(.96,.93,96,200));
                d.DrawImage(image,new Rect(0,y*JumpPreviewFactor102,W,H));d.Pop();
            }
            group.Freeze();var pic=new DrawingImage(group);pic.Freeze();return pic;
        }
        internal ImageSource NativeSample(Move move,int index,int theme,int style,int wear,int season)
        {
            previewAccess110=SampleTime;
            long key=((((((long)theme*1024+(style&1023))*256+(wear&255))*8+season)*128+(int)move)*64)+index;
            ImageSource pic;
            if(strip102.TryGetValue(key,out pic))return pic;
            var pose=Ink102.Pose(move,index,theme);
            pic=Resolve102(pose,theme,style,wear,season,false,false);
            if(order102.Count>=InkLimit)strip102.Remove(order102.Dequeue());
            order102.Enqueue(key);strip102.Add(key,pic);return pic;
        }
        internal ImageSource Resolve102(Ink102 p,int theme,int style,int wear,int season,bool bed,bool moon,bool live=false)
        {
            Frame f=p.key;
            if(p.walk || p.move==Move.Dress)lastTravel110=SampleTime;
            var posed=theme==0?f:FitPose102(f,theme,p.phase);
            if(p.fold110>0)Rest110(ref p,posed,theme);
            else if(theme!=0 && (p.move==Move.Sleep || p.move==Move.Wake)){
                int c=f.Row==13?f.Column:-1;
                p.headY+= (c>=3?42:c==2?16:0)-(posed.Column==5?42:posed.Column==2?7:0);
            }
            int feature=theme==0?-1:p.move==Move.Dress && f.Row==99?p.special104:
                p.move==Move.Tongue && f.Row==7?48+p.special104:-1;
            if(theme!=0)Settle104(ref p,posed);
            ImageSource cel=f.Row==45 && p.move==Move.HideBox && p.sample106>0 ?
                InCarton106(p,theme,style,wear,season):
                FittedLook(f,theme,style,wear,season,false,false,p.phase,p.hat,p.between103,feature,p.stance110);
            if(theme==0 && style==0 && wear==0 && season==0 && (f.Row==3 || f.Row==14))
                cel=PlainReach102(cel,f,p.phase,p.sample106);
            if(f.Row<99 || feature>=0)cel=Paint102(cel,p,posed,theme,style,wear,live);
            if(!bed)return cel;
            var group=new DrawingGroup{ClipGeometry=new RectangleGeometry(bounds102)};
            using(var d=group.Open()){
                d.DrawRectangle(Brushes.Transparent,null,bounds102);
                d.DrawImage(moon?Moon:Basket,moon?new Rect(1,117,190,84):new Rect(1,107,190,98));
                d.DrawImage(cel,new Rect(29,17,.7*W,.7*H));
            }
            if(live)return new DrawingImage(group);
            group.Freeze();var pic=new DrawingImage(group);pic.Freeze();return pic;
        }
        // The live idle clock visits 16 clothing poses. Cache the underlying
        // layers, never the expression or final picture. A weak identity check
        // accounts for every variant (including a switch of outfit mid-blink)
        // without retaining the drawing tree after it leaves the wardrobe.
        sealed class IdleLayer1053
        {
            internal readonly WeakReference Source=new WeakReference(null);
            internal readonly int[] Pixels=new int[W*H];
        }
        IdleLayer1053[] idleLayers1053;
        long idleAccess1053;
#if VERIFY
        internal int IdleLayers1053 {
            get {
                int count=0;
                if(idleLayers1053!=null)foreach(var v in idleLayers1053)if(v!=null)count++;
                return count;
            }
        }
#endif
        void Read102(ImageSource image,int idlePhase=-1)
        {
            if(input102==image)return;
            var raster=image as BitmapSource;
            IdleLayer1053 slot=null;
            if(raster==null){
                if(idlePhase>=0 && idlePhase<16 && image.IsFrozen){
                    idleAccess1053=SampleTime;
                    if(idleLayers1053==null)idleLayers1053=new IdleLayer1053[16];
                    slot=idleLayers1053[idlePhase];
                    if(slot==null)idleLayers1053[idlePhase]=slot=new IdleLayer1053();
                    else if(ReferenceEquals(slot.Source.Target,image)){
                        Array.Copy(slot.Pixels,source102,source102.Length);
                        input102=image;
                        return;
                    }
                }
                if(plate102==null){
                    plate102=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
                    canvas102=new DrawingVisual();
                }else plate102.Clear();
                using(var dc=canvas102.RenderOpen())dc.DrawImage(image,bounds102);
                plate102.Render(canvas102);raster=plate102;
            }else if(raster.Format!=PixelFormats.Pbgra32)raster=new FormatConvertedBitmap(raster,PixelFormats.Pbgra32,null,0);
            raster.CopyPixels(source102,W*4,0);
            if(slot!=null){
                Array.Copy(source102,slot.Pixels,source102.Length);
                slot.Source.Target=image;
            }
            input102=image;
        }
        // Fixed point, pre-multiplied sampling. No colour from fully transparent
        // texels, no repeated filtering of a previously displayed frame.
        static int Texel(int[] a,double x,double y)
        {
            if(x<0 || y<0 || x>=W-1 || y>=H-1)return 0;
            int u=(int)x,v=(int)y,j=v*W+u;
            int tx=(int)((x-u)*256),ty=(int)((y-v)*256);
            if((tx|ty)==0)return a[j];
            uint c=(uint)a[j],d=(uint)a[j+1],e=(uint)a[j+W],f=(uint)a[j+W+1];
            if((c|d|e|f)==0)return 0;
            const uint rb=0x00ff00ff;
            uint b=(uint)tx,h=(uint)ty;
            uint l=(((c&rb)*(256-b)+(d&rb)*b)>>8)&rb;
            uint r=(((e&rb)*(256-b)+(f&rb)*b)>>8)&rb;
            uint m=((((c>>8)&rb)*(256-b)+((d>>8)&rb)*b)>>8)&rb;
            uint n=((((e>>8)&rb)*(256-b)+((f>>8)&rb)*b)>>8)&rb;
            return (int)((((l*(256-h)+r*h)>>8)&rb)|((m*(256-h)+n*h)&0xff00ff00));
        }
        static double Ramp102(double n)
        {return n<=0?0:n>=1?1:n*n*(3-2*n);}
        // Independent eyelid apertures measured on the seated painted outfits.
        // Use the fur immediately above and below the lashes for the eyelid.
        static readonly int[,] eyelids102={
            {66,92,106,85},{65,93,104,85},{69,106,107,98},{66,96,106,92},
            {70,98,113,91},{73,105,110,101},{70,95,113,89},{81,99,121,96}};
        static int Tone102(int a,int b,double t)
        {
            uint u=(uint)(Ramp102(t)*256);
            const uint rb=0x00ff00ff;
            uint one=(uint)a,two=(uint)b;
            return (int)(((((one&rb)*(256-u)+(two&rb)*u)>>8)&rb)|
                (((one>>8&rb)*(256-u)+(two>>8&rb)*u)&0xff00ff00));
        }
        static int Blink102(int[] input,double x,double y,int cut,double close,bool glasses)
        {
            int index=cut-1;
            int side=2*x<eyelids102[index,0]+eyelids102[index,2]?0:2;
            double eye=eyelids102[index,side],height=eyelids102[index,side+1];
            double a=x-eye,b=y-height+.13*a,r=side==0?16.1:13.3;
            double dist=Math.Abs(a);
            int raw=Texel(input,x,y);
            if(dist>=r+1 || Math.Abs(b)>=13)return raw;
            double arc=.025*a*a-1.6,top=arc-(1-close)*9.8,below=arc+(1-close)*10.4;
            // The rim occupies the normal fur samples under the lenses.
            // Shade a soft lid there instead of dragging the frame across it.
            int high=unchecked((int)0xffe6e2eb),low=unchecked((int)0xfff5e7e8);
            if(!glasses){
                high=LidFur110(Texel(input,x,height-11.2-.13*a),high);
                low=LidFur110(Texel(input,x,height+10.3-.13*a),low);
            }else{
                high=Tone102(high,unchecked((int)0xffd1d1dd),dist*.047);
                low=Tone102(low,unchecked((int)0xfff3f3fa),.66);
            }
            int fur=Tone102(high,low,.44+b*.036);
            double coverage=Ramp102((r+.7-dist)/2.4)*Ramp102((12.9-Math.Abs(b))/2.7);
            double outside=Math.Max(top-b,b-below);
            int painted=Tone102(raw,fur,(outside+1.05)/1.75);
            double line=Ramp102((1.98-Math.Abs(b-top))/1.4)*Ramp102((r-1.8-dist)/4.3);
            return Tone102(raw,Tone102(painted,unchecked((int)0xff312235),line),coverage);
        }
        // One scratch row for the continuous motion pass. These curves vary
        // across columns but not down a column. Compute them once per pose.
        // Keeping them local to Sprites also isolates concurrent previews.
        sealed class InkRows1053
        {
            internal readonly double[] X=new double[W],Y=new double[W],
                Shoulder=new double[W],Sleeve=new double[W],Arm=new double[W],
                ToeX=new double[W],ToeY=new double[W],Tail=new double[W],Tip=new double[W],
                Nap=new double[W],Ruff=new double[W],Puff=new double[W],Jewel=new double[W],
                Keys=new double[W],EarX=new double[W],EarY=new double[W],
                Tuft=new double[W],Reach=new double[W],Fold=new double[W];
        }
        readonly InkRows1053 bands1053=new InkRows1053();
        ImageSource Paint102(ImageSource image,Ink102 p,Frame pose,int suit,int style,int wear,bool live)
        {
            bool dressed=suit!=0;
            int cut=ClassicCut(suit);
            bool feet=dressed && p.walk && pose.Column==1;
            int r=p.key.Row,c=p.key.Column;
            bool spine=pose.Column==1 && FourPaws103(cut) && (feet || p.stance110>0);
            if(spine){
                // A full pack steadies the chest and shifts the muzzle forward.
                double load=(wear&16)!=0?.55:(wear&128)!=0 || (style&192)!=0?1:0;
                double lean=p.stance110==0?1:1-((p.stance110-1)>>6)*.125;
                p.shoulder111=p.shoulder111*(1-.18*load)+.6*load*lean;
                p.hip111=p.hip111*(1-.10*load)+.35*load*lean;
                p.headX+=(p.left || r==88 && c<2?-1:1)*load*.88*lean;
                p.headY*=1-.13*load;p.tilt*=1-.14*load;
            }
            bool profile=p.walk || dressed && pose.Column==1;
            if(dressed && r==88 && c<2)p.left=true;
            bool asleep=dressed?pose.Column==5:(r==13 && c>=3 || r==16 && c>=3 || r==60 || r==61 || r==43 && c>2);
            bool facing=dressed?pose.Column==0:r==0;
            double sign=p.left?-1:1;
            double hx=90,hy=88;
            if(dressed){
                var fit=TouchMap102.Fit(pose);
                hx=p.left?W-fit.x:fit.x;hy=fit.y;
            }else if(asleep){hx=82;hy=141;}
            else if(p.walk){hx=p.left?45:147;hy=98;}
            bool glasses=(style&48)!=0 || (wear&4)!=0;
            bool blink=dressed && facing && p.lid>.05;
            bool eyes=facing && (blink || p.eyeX!=0 || p.eyeY!=0) && (dressed || c<2 || c==5);
            bool idle=facing && r==0 && c<6;
            bool classicIdle=idle && !dressed;
            double mouthX=idle?muzzle110[cut,0]:0,mouthY=idle?(dressed?muzzle110[cut,1]:noseY110[c]):0;
            if(classicIdle)mouthX-=restX110[c];
            double elevation=classicIdle?restY110[c]:0;
            double smile=idle?p.smile110:0;
            double soft=idle?p.ruff110*(cut==7?.32:cut==4 || cut==5 || cut==6?.56:1):0;
            bool plume=(idle || asleep) && p.tip110!=0;
            bool twitch=!p.walk && (!dressed || cut!=6 && cut!=7 && cut!=3);
            double room=(style&3)!=0 || (wear&99)!=0?3.4:cut==2 || cut==4 || cut==5?3.95:6;
            double eL=twitch?p.earL*room:0,eR=twitch?p.earR*room:0;
            double headY=p.fold110>0?Desktop.Clamp(p.headY,-28,28):Desktop.Clamp(p.headY,-18,21),tilt=p.tilt*.01745329;
            bool run=!dressed && (r==1 || r==2);
            double sleeve=feet && !FourPaws103(cut)?WristPulse105(p.phase+.25*p.between103,suit):0;
            double swing=sleeve*(cut==1?.22:cut==7?-.16:cut==2?.075:cut==3?.135:.16);
            // A short independent key press on each side of the laptop.
            double keyL=0,keyR=0;
            if(cut==2 && facing && (p.move==Move.Dress || p.move==Move.Code)){
                double u=p.move==Move.Dress?(p.special104+.25*p.between103)/47.0:p.phase/15.0;
                double tap=Math.Sin(u*Math.PI*(p.move==Move.Dress?16:6));
                double amp=OutfitScore104.Show(u)*3.7;
                keyL=amp*Math.Max(0,tap);keyR=amp*Math.Max(0,-tap);
            }
            // Blink and tween exposures vary independently. Leave the recurring
            // breathing pose in its slot while these short overlays pass.
            Read102(image,live && idle && c<2 && p.move==Move.Idle && p.between103==0 && p.hat==0?p.phase:-1);
            int[] src=source102,dst=output102;
            var bands=bands1053;
            double[] xs=bands.X,ys=bands.Y;
            bool twoHands=p.move==Move.Stretch || p.move==Move.Cuddle || p.move==Move.Embrace;
            bool reaching=!dressed && r!=3 && r!=14 && p.reach!=0;
            bool typing=keyL>0 || keyR>0,ears=eL!=0 || eR!=0;
            bool fold=p.fold110>0 && dressed && !asleep;
            bool carton=r==45 && p.move==Move.HideBox && p.sample106>=1;
            double sway=profile?-sign:1,puffSign=feet || spine?sign:1;
            for(int x=0;x<W;x++){
                double a=p.left?W-1-x:x;
                if(spine)bands.Shoulder[x]=p.hip111+(p.shoulder111-p.hip111)*Ramp102((a-72)/54);
                if(swing!=0){
                    bands.Sleeve[x]=cut==7?Ramp102((a-90)/18)*Ramp102((134-a)/12):Ramp102((a-(cut==3?127:125))/18);
                    bands.Arm[x]=(a-(cut==7?117:137))*swing;
                }
                if(run){
                    double front=Ramp102((a-78)/35.0);
                    bands.ToeX[x]=p.back+(p.fore-p.back)*front;
                    bands.ToeY[x]=p.heel+(p.lift-p.heel)*front;
                }
                bands.Tail[x]=profile?1-Ramp102((a-39)/43):Ramp102((x-123)/32.0);
                if(plume)bands.Tip[x]=Ramp102((x-(asleep?122:142))/27.0);
                if(asleep)bands.Nap[x]=Ramp102((x-78)/46.0);
                if(soft!=0)bands.Ruff[x]=Ramp102((Math.Abs(x-hx)-27)/21.0);
                double chestX=feet || spine?a:x;
                bands.Puff[x]=Ramp102((55-Math.Abs(chestX-94))/27.0);
                bands.Jewel[x]=(chestX-94)*.026*p.breath+p.jewel;
                if(typing)bands.Keys[x]=x<90?keyL*Ramp102((16-Math.Abs(x-54))/9.0):keyR*Ramp102((16-Math.Abs(x-121))/9.0);
                if(ears){
                    double l=Ramp102((hx-x-13)/18)*eL,rr=Ramp102((x-hx-13)/18)*eR;
                    bands.EarX[x]=rr-l;bands.EarY[x]=l+rr;
                }
                if(p.tuft!=0)bands.Tuft[x]=p.tuft*Ramp102((Math.Abs(x-hx)-31)/23.0);
                if(reaching)bands.Reach[x]=Ramp102(((twoHands?Math.Abs(x-hx):x-hx)-11)/19);
                if(fold)bands.Fold[x]=Ramp102((Math.Abs(x-hx)-18)/33);
            }
            for(int y=0,j=0;y<H;y++){
                double head=1-Ramp102((y-hy-21-headY)/Math.Max(28,154-hy));
                if(asleep)head=1-Ramp102((y-155)/44.0);
                if(p.fold110>0){
                    // Keep the eye line aligned while the lower chest compresses
                    // toward stationary paws. The profile never overlays a ghost.
                    double anchor=hy+headY+1;
                    head=1-Ramp102((y-anchor)/Math.Max(28,195-anchor));
                }
                double body=feet || spine?p.body*(1-Ramp102((y-157)/32.0)):p.body,yd=y-body;
                double support=spine?1-Ramp102((y-149)/34.0):0;
                double line=Ramp102((y-103)/39.0)*(1-Ramp102((y-158)/30.0));
                double chest=Ramp102((y-128)/25.0)*(1-Ramp102((y-159)/30.0));
                double ear=1-Ramp102((y-hy+40)/25.0);
                double tail=Ramp102((y-(profile?65:90))/31.0)*(1-Ramp102((y-165)/34.0));
                double xBase=(p.headX+p.look110)*head-tilt*(y-hy)*head;
                if(p.look110!=0)xBase+=p.look110*.32*chest*(1-head);
                double yBase=headY*head;
                if(p.hinge106!=0){
                    // The shoulder pivot moves with the skull. Distribute
                    // the remaining compression between the ribs and ankles.
                    // The paw contact line at 198 never slides as the head dips.
                    double anchor=p.hinge106+p.spineY106;
                    double v=Desktop.Clamp((y-anchor)/(198-anchor),0,1);
                    double weight=1-(.76+.24*v*(3-2*v))*v;
                    xBase+=p.spineX106*weight;yBase+=p.spineY106*weight;
                }
                if(carton){
                    double open=1-Ramp102((y-106)/25.0);
                    xBase*=open;yBase*=open;
                    tail=chest=0;
                }
                if(classicIdle){
                    double align=1-Ramp102((y-101)/73.0);
                    xBase+=restX110[c]*align;yBase+=elevation*align;
                }
                bool lip=smile!=0 && Math.Abs(y-mouthY)<18;
                bool gaze=eyes && Math.Abs(y-hy)<35;
                double ruff=soft==0?0:soft*Ramp102((y-hy+9)/19)*(1-Ramp102((y-hy-23)/19));
                double tip=plume?p.tip110*Ramp102((y-(asleep?121:97))/28)*(1-Ramp102((y-(asleep?174:142))/24)):0;
                double nap=asleep && p.doze110!=0?p.doze110*Ramp102((y-88)/37.0)*(1-Ramp102((y-143)/45.0)):0;
                // Test each active channel once per scanline. In particular, an
                // idle frame does not dispatch 39,936 sleeve or paw checks.
                double slope=tilt*head;
                if(carton)slope*=1-Ramp102((y-106)/25.0);
                for(int x=0;x<W;x++){xs[x]=xBase;ys[x]=yBase+slope*(x-hx);}
                if(support!=0)
                    for(int x=0;x<W;x++)ys[x]+=support*bands.Shoulder[x];
                if(swing!=0 && line!=0){
                    double arm=sign*(y-133)*swing;
                    for(int x=0;x<W;x++){
                        double part=bands.Sleeve[x]*line;
                        xs[x]+=arm*part;ys[x]-=bands.Arm[x]*part;
                    }
                }
                if(run && yd>146){
                    double toe=Ramp102((yd-146)/31);
                    for(int x=0;x<W;x++){
                        xs[x]+=sign*toe*bands.ToeX[x];ys[x]-=toe*bands.ToeY[x];
                    }
                }
                if(tail!=0 && p.tail!=0){
                    for(int x=0;x<W;x++){
                        double weight=tail*bands.Tail[x];
                        ys[x]+=weight*p.tail;xs[x]-=weight*sway*p.tail*.19;
                    }
                }
                if(tip!=0)
                    for(int x=0;x<W;x++){
                        double tuft=bands.Tip[x]*tip;
                        xs[x]-=tuft*.53;ys[x]+=tuft;
                    }
                if(nap!=0)
                    for(int x=0;x<W;x++)ys[x]-=nap*bands.Nap[x];
                if(ruff!=0)
                    for(int x=0;x<W;x++){
                        double lift=bands.Ruff[x]*ruff;
                        xs[x]+=x<hx?-lift:lift;ys[x]-=lift*.48;
                    }
                if(chest!=0 && !asleep)
                    for(int x=0;x<W;x++){
                        double puff=chest*bands.Puff[x];
                        ys[x]-=puff*p.breath*2.1;xs[x]+=puffSign*puff*bands.Jewel[x];
                    }
                if(typing && y>143 && y<185){
                    double s=Ramp102((y-143)/18.0)*Ramp102((185-y)/10.0);
                    for(int x=0;x<W;x++)ys[x]-=s*bands.Keys[x];
                }
                if(ear!=0 && ears)
                    for(int x=0;x<W;x++){
                        xs[x]+=ear*bands.EarX[x]*.66;ys[x]+=ear*bands.EarY[x];
                    }
                if(p.tuft!=0 && head!=0)
                    for(int x=0;x<W;x++)xs[x]+=bands.Tuft[x]*head*3;
                if(reaching && y>107 && y<180){
                    double reach1=Ramp102((y-107)/19.0),reach2=1-Ramp102((y-145)/35.0);
                    for(int x=0;x<W;x++){
                        double k=bands.Reach[x]*reach1*reach2*.29;
                        ys[x]+=k*p.reach;xs[x]-=k*p.reach*(x<hx?-.29:.29);
                    }
                }
                for(int x=0;x<W;x++,j++){
                    double dx=xs[x],dy=ys[x];
                    if(lip && Math.Abs(x-mouthX)<20){
                        double u=x-dx-mouthX,v=yd-dy-mouthY+.18*u;
                        double t=Ramp102((14-Math.Abs(u))/5.5)*Ramp102((6.8-Math.Abs(v))/4.8)*smile;
                        dx+=t*u*.112;
                        dy+=t*(.32-1.92*Ramp102((Math.Abs(u)-1.7)/7.25));
                    }
                    if(gaze && Math.Abs(x-hx)<48){
                        double rawX=x-dx,rawY=yd-dy;
                        int k=rawX<hx?0:2;
                        double xx=rawX-(dressed?eyelids102[cut-1,k]:k==0?71:108);
                        double yy=rawY-(dressed?eyelids102[cut-1,k+1]:(k==0?92:83)-(c==1?8:0));
                        double shape=Ramp102((12-Math.Abs(xx))/5.5)*Ramp102((9-Math.Abs(yy))/5.0);
                        double glass=glasses?Glass110(rawX,rawY,cut,c,(wear&4)!=0):1;
                        shape*=glass*(1-Math.Min(1,p.lid));
                        dx+=p.eyeX*1.84*shape;dy+=p.eyeY*1.44*shape;
                        if(blink && glass>0){
                            int shut=Blink102(src,x-dx,yd-dy,cut,Math.Min(p.lid,1),glasses);
                            dst[j]=glass==1?shut:Tone102(Texel(src,x-dx,yd-dy),shut,glass);continue;
                        }
                    }
                    // Reserve the translucent edge of tall hats, toe tips and tail tufts.
                    if(fold && y>105){
                        double outer=bands.Fold[x];
                        dy-=headY*head*.58*outer*Ramp102((y-105)/37.0);
                    }
                    if(p.look110!=0){
                        if(x<29 && dx>0)dx*=Ramp102(x/29.0);
                        if(x>162 && dx<0)dx*=Ramp102((191-x)/29.0);
                    }
                    if(x<21 && dx<0)dx*=Ramp102((x-1)/20.0);
                    if(x>170 && dx>0)dx*=Ramp102((190-x)/20.0);
                    if(y<25 && dy+body<0)dy=(dy+body)*Ramp102((y-1)/24.0)-body;
                    if(y>201 && dy+body>0)dy=(dy+body)*Ramp102((206-y)/5.0)-body;
                    dst[j]=Texel(src,x-dx,yd-dy);
                }
            }
            if(live){
                if(display102==null)display102=new WriteableBitmap(W,H,96,96,PixelFormats.Pbgra32,null);
                display102.WritePixels(new Int32Rect(0,0,W,H),dst,W*4,0);return display102;
            }
            var image102=BitmapSource.Create(W,H,96,96,PixelFormats.Pbgra32,null,dst,W*4);
            image102.Freeze();return image102;
        }
    }
}
