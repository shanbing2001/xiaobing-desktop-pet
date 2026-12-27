using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // A clip keeps its authored duration and impact times. The 30 positions are
    // reproducible poses for inspecting the same performance that runs live.
    // Never advance the clock per paint: a 120 Hz monitor can show its substeps.
    internal static partial class Motion106
    {
        internal const int Count=30;
        static int Bound(int i){return Math.Max(0,Math.Min(Count-1,i));}
        internal static double At(Move m,int i){return Animation.Get(m).Duration*Bound(i)/(double)Count;}
        internal static int Index(Move m,double ms){return Slot(ms,Animation.Get(m).Duration);}
        static int Slot(double ms,int length){
            if(!(ms>0))return 0;
            return ms>=length?Count-1:Bound((int)(ms*Count/length+1e-9));
        }

        // A story carries complete segments, even the short holds at the end.
        // Segment boundaries and step times are shared by the scrubber and player.
        internal static int StoryCount(int id){return Trail111.Parts(id).Length*Count;}
        internal static double StoryAt(int id,int index){
            int[] lengths=Trail111.Parts(id);
            index=Math.Max(0,Math.Min(lengths.Length*Count-1,index));
            int part=index/Count,total=0;
            for(int i=0;i<part;i++)total+=lengths[i];
            return total+lengths[part]*(index%Count)/(double)Count;
        }
        internal static int StoryIndex(int id,double ms){
            int[] lengths=Trail111.Parts(id); int k=0;
            while(k+1<lengths.Length && ms>=lengths[k])ms-=lengths[k++];
            return k*Count+Slot(ms,lengths[k]);
        }

        const double Pi=Math.PI;
        static double Smooth(double t){return OutfitScore104.Smooth(t);}
        static double Mix(double x,double y,double u){return x+(y-x)*u;}
        static double Cat(double before,double first,double last,double after,double u){
            // Continuous velocity at the centre of a support cycle.
            double v0=(last-before)*.5,v1=(after-first)*.5;
            return first+(v0+u*(3*(last-first)-2*v0-v1+u*(2*(first-last)+v0+v1)))*u;
        }

        internal static Ink102 Step(Move m,double turns,int suit){
            turns-=Math.Floor(turns);
            double beat=16*turns;
            int i=Math.Min(15,(int)beat),sub=Math.Min(3,(int)((beat-i)*4));
            var p=Ink102.Pose(m,i,suit,sub);
            p.sample106=1+turns;
            if(suit>0){
                // Interpolate the torso using each suit's calibrated score.
                // The feet keep the exact 64-phase contact and anchor solution.
                double part=beat*4-Math.Floor(beat*4);
                if(part>0){
                    int next=(4*i+sub+1)&63;
                    var other=Ink102.Pose(m,next>>2,suit,next&3);
                    p.headX=Mix(p.headX,other.headX,part);p.headY=Mix(p.headY,other.headY,part);
                    p.tail=Mix(p.tail,other.tail,part);p.jewel=Mix(p.jewel,other.jewel,part);
                    p.tilt=Mix(p.tilt,other.tilt,part);p.breath=Mix(p.breath,other.breath,part);
                    p.hip111=Mix(p.hip111,other.hip111,part);
                    p.shoulder111=Mix(p.shoulder111,other.shoulder111,part);
                    p.body=Mix(p.body,other.body,part);
                }
                return p;
            }else{
                var a=Ink102.Pose(m,(i+15)&15,0);
                var b=Ink102.Pose(m,(i+1)&15,0);
                var c=Ink102.Pose(m,(i+2)&15,0);
                double u=beat-i;
                double y=-.90+.90*Math.Cos(beat*Pi/4);
                int column=p.key.Column%4;
                // Artwork at full extension has higher shoulders. Compensate
                // the painted offset, then move the two paw pairs independently.
                p.body=y+(m!=Move.Stride && column==2?7:0);
                p.headY=m==Move.Stride?y*.75:y+(column==2?4:column==1?1:column==3?-1:0);
                p.breath=.35-.35*Math.Cos(beat*Pi/4);
                if(m!=Move.Stride){
                    if(b.key.Column==p.key.Column){
                        p.fore=Cat(p.fore,p.fore,b.fore,b.fore,u);
                        p.back=Cat(p.back,p.back,b.back,b.back,u);
                        p.lift=Cat(p.lift,p.lift,b.lift,b.lift,u);
                        p.heel=Cat(p.heel,p.heel,b.heel,b.heel,u);
                    }else{
                        // The forefoot reverses in the air. Do not interpolate
                        // screen offsets across two different leg drawings.
                        double pass=u*(1-u);
                        p.fore+=(p.fore-a.fore)*pass*.62;
                        p.back+=(p.back-a.back)*pass*.62;
                        p.lift+=(p.lift-a.lift)*pass*.46;
                        p.heel+=(p.heel-a.heel)*pass*.46;
                    }
                }else p.tuft=Cat(a.breath,p.breath,b.breath,c.breath,u)*.20;
            }
            p.tail=Math.Sin((beat-2)*Pi/8)*5;
            p.jewel=2*Math.Sin((beat-1)*Pi/4);
            p.tilt=.9*Math.Sin((beat-1)*Pi/4);
            return p;
        }

        static void Flight(ref Ink102 p,double t,int suit){
            if(p.move==Move.Jump){
                // Prepare with bent knees, leave the floor, then absorb the
                // landing. Both costume and original share one ballistic arc.
                double v=Desktop.Clamp((t-.224)/.527,0,1);
                double arc=-32.0*4*v*(1-v);
                double crouch=t<.224?5.2*Math.Pow(Math.Sin(Pi*t/.224),2):0;
                double d=Desktop.Clamp((t-.751)/.249,0,1);
                double impact=5.3*Math.Sin(2*Pi*d)*(1-d);
                p.arc=arc;
                p.body=suit>0?0:arc+(p.key.Column==2?36:p.key.Column==3?16:0);
                p.headY=crouch+impact+1.05*Math.Sin(v*2*Pi)-(p.key.Column==1 && suit==0?10:0);
                p.tail=(5.1*Math.Sin(4*Pi*t-.4)+2.2*t)*Math.Sin(t*Pi)+1.2*t;
                p.earL+=.31*Math.Sin(4*Pi*t)*Math.Sin(Pi*t);
                p.earR+=.31*Math.Sin(4*Pi*t-.36)*Math.Sin(Pi*t);
                p.jewel=-2.9*Math.Sin(2*Pi*t);
            } else {
                double arrive=Desktop.Clamp(t/.295,0,1);
                double v=Desktop.Clamp((t-.295)/.705,0,1);
                p.arc=-8.2*(1-arrive*arrive);
                p.body=suit==0?p.arc+(p.key.Column==3?16:0):0;
                p.headY=3.1*arrive*(1-arrive)+6.9*Math.Sin(2.35*Pi*v)*(1-v);
                p.tail=4.8*Math.Sin(2*Pi*t+.34)*(1-.55*t);
                p.earL=.58*Math.Sin(Pi*t)*Math.Sin(2.8*Pi*t);
                p.earR=.58*Math.Sin(Pi*t)*Math.Sin(2.8*Pi*t-.38);
                p.breath=Math.Sin(Pi*t);
            }
        }

        static void Relax(ref Ink102 p,double t,int suit){
            double wave=2*Pi*t;
            if(p.move==Move.Idle) {
                double breathe=.5-.5*Math.Cos(wave);
                p.headY=-4.3*breathe+(suit==0 && p.key.Column==1?4:0);
                p.breath=breathe;
                p.tail=3*Math.Sin(wave-.38);
                p.tip110=.72*(Math.Sin(wave-1.1)-Math.Sin(wave-.38));
                p.ruff110=.68*breathe;
                p.smile110=.62*breathe;
            } else if(p.move==Move.Dress && suit==0){
                p.headY=-2.7*Math.Pow(Math.Sin(Pi*t),2)+.85*Math.Sin(3*wave);
                p.tilt+=1.6*Math.Sin(2*wave)*Math.Sin(Pi*t);
                p.tail+=2.26*Math.Sin(wave-.51);
                p.jewel=1.3*Math.Sin(wave);
            } else if(p.move==Move.Sleep || p.move==Move.Wake){
                p.breath+=.35*Math.Sin(wave-.2);
                p.tail+=.80*Math.Cos(wave-.24);
            }
        }

        // Move the eye line toward the next painted pose before the drawing
        // changes. Each side uses its own attachment coordinates. Feet, prop
        // silhouettes and all opacity values still belong to just one cel.
        static void Neck(ref Ink102 p,Move m,double ms,int suit,int length){
            if(m==Move.Idle || m==Move.Sleep || m==Move.Wake || m==Move.Dress ||
               m==Move.Pivot || m==Move.Rise || m==Move.Brake || m==Move.Jump || m==Move.Land ||
               m==Move.HideBox || m==Move.Pounce)return;
            int i=NativeTrack.Index(m,(long)ms);
            int n=NativeTrack.Count(m);
            var f=p.key;
            int left=i,right=i;
            while(left>0 && NativeTrack.Key(m,left-1).Column==f.Column)left--;
            while(right+1<n && NativeTrack.Key(m,right+1).Column==f.Column)right++;
            double start=NativeTrack.Time(m,left),end=right+1==n?length:NativeTrack.Time(m,right+1);
            bool incoming=ms-start<end-ms;
            int j=incoming?left-1:right+1;
            if(j<0 || j>=n)return;
            double span=Math.Min(135,(end-start)*.49);
            double gap=incoming?ms-start:end-ms;
            if(gap>=Math.Min(520,(end-start)*.5) || span<=0)return;
            Frame next=NativeTrack.Key(m,j);
            if(suit>0){
                f=Sprites.FittedFrame106(f,suit,p.phase);
                next=Sprites.FittedFrame106(next,suit,NativeTrack.Phase(m,j));
                if(f.Column==next.Column)return;
            }
            var a=TouchMap102.Fit(f);
            var b=TouchMap102.Fit(next);
            if(suit==0 && Support106(ref p,m,a,b,gap,end-start))return;
            if(gap>=span)return;
            if(a.side || b.side || a.back || b.back)return;
            double w=.5*(1-Smooth(gap/span));
            double limit=a.sleep || b.sleep?9:14;
            p.headX+=Desktop.Clamp(b.x-a.x,-limit,limit)*w*.9;
            p.headY+=Desktop.Clamp(b.y-a.y,-limit,limit)*w*.88;
            p.tilt+=Desktop.Clamp(b.angle-a.angle,-10,10)*w*.64;
        }

        internal static Ink102 Sample(Move m,double ms,int theme,int previous=0,bool reverse=true){
            int length=Animation.Get(m).Duration;
            ms=!(ms>0)?0:Math.Min(ms,length-.0001);
            double t=ms/length;
            if(m==Move.Left || m==Move.Right || m==Move.Stride)return Step(m,t,theme);
            var p=Between110.Sample(m,ms,theme,previous,reverse);
            p.sample106=1+t;
            if(m==Move.Jump || m==Move.Land)Flight(ref p,t,theme);
            else {
                Relax(ref p,t,theme);
                Neck(ref p,m,ms,theme,length);
                if(m==Move.Pounce)Spring106(ref p,ms,theme);
                if(m==Move.Pivot || m==Move.Rise || m==Move.Brake)Turn106(ref p,m,ms,theme);
                Gesture106.Accent(ref p,m,t,theme);
            }
            return p;
        }
    }

    internal sealed partial class Sprites
    {
        internal ImageSource Preview106(Ink102 p,int theme,int style,int wear,int season=0){
            var image=Resolve102(p,theme,style,wear,season,false,false);
            if(theme==0 || p.move!=Move.Jump && p.move!=Move.Land)return image;
            var group=new DrawingGroup{ClipGeometry=new RectangleGeometry(bounds102)};
            using(var d=group.Open()){
                d.DrawRectangle(Brushes.Transparent,null,bounds102);
                d.PushTransform(new ScaleTransform(.96,.93,96,200));
                d.DrawImage(image,new Rect(0,p.arc*JumpPreviewFactor102,W,H));
                d.Pop();
            }
            group.Freeze();
            var pic=new DrawingImage(group);pic.Freeze();return pic;
        }
    }
}
