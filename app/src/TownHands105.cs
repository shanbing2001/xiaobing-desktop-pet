using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // Seated front has resting forelegs. Replace only the lap with the
        // existing raised pose's two seated hind legs before articulating the
        // sleeves. Keep the original face, hat, eyewear, scarf and tail.
        static readonly int[] lapTop105={0,157,148,157,147,150,155,145,158};
        internal sealed class TownLap105
        {
            internal int theme,style,wear;
            internal ImageSource lap,coat;
            internal ClassicFit hands;
        }
        internal TownLap105 TownLap(int theme,int style,int wear=0)
        {
            int cut=ClassicCut(theme);
            var posed=new Frame(98+cut,4);
            var hands=new ClassicFit(posed);
            bool red=((style>>2)&3)==1 || (wear&8)!=0;
            var source=(BitmapSource)ClassicFabric(posed,hands,theme,red);
            var coat=RaisedPaws103(source,hands,theme,red);
            var rest=ClassicLook(new Frame(0,0),theme,style,wear);
            Read102(rest);
            var pixels=(int[])source102.Clone();
            Read102(Undercoat102(coat,theme,hands,red));
            int top=lapTop105[cut];
            for(int y=top;y<H;y++)for(int x=0;x<W;x++){
                int k=y*W+x,dx=Math.Abs(x-94);
                double blend=(y-top-Desktop.Clamp((dx-27)*.19,0,8))/18.0;
                double width=cut==3 || cut==1 || (cut==7 && x>90)?1:Desktop.Clamp((61-dx)*.1,0,1);
                pixels[k]=Tone102(pixels[k],source102[k],Desktop.Clamp(blend,0,1)*width);
            }
            var bottom=BitmapSource.Create(W,H,96,96,PixelFormats.Pbgra32,null,pixels,W*4);
            bottom.Freeze();
            return new TownLap105{theme=theme,style=style,wear=wear,lap=bottom,coat=coat,hands=hands};
        }
        internal ImageSource TownLook(TownLap105 lap,Ink102 pose)
        {
            return Paint102(lap.lap,pose,new Frame(98+lap.hands.cut,0),lap.theme,lap.style,lap.wear,false);
        }
        internal sealed partial class ClassicFit
        {
            // Match the visible pad to its sleeve pivot, even for a deep graduation cuff.
            internal Point Grip106(bool left,double angle,double lift){
                var seam=cuffs102[cut];int i=left?0:2;
                double x=left?seam.lx:seam.rx,y=left?seam.ly:seam.ry;
                var p=new RotateTransform(left?-angle:angle,x,y).Transform(new Point(pads103[cut,i],pads103[cut,i+1]));
                p.Y+=(cut==3?8:cut==7?3:2)-lift*(cut==3?.48:1);
                return new Point(p.X*160/192-80,p.Y*173/208-173);
            }
            internal void Hold105(DrawingContext d,ImageSource coat,double l,double r,double lift)
            {
                // A deep academic cuff starts below the chin even when lifting a cup.
                d.PushTransform(new TranslateTransform(0,(cut==3?8:cut==7?3:2)-lift*(cut==3?.48:1)));
                PaintSleeves102(d,coat,bounds102,-l,r);
                d.Pop();
            }
        }
    }
    internal static class TownHands105
    {
        internal static bool Carry(int id)
        {
            switch(id){
                case 11:case 14:case 15:case 16:case 18:case 19:case 20:case 21:case 22:case 24:case 28:case 33:case 36:case 48:
                case 41:case 42:case 43:case 44:case 45:case 47:case 49:case 53:
                case 54:case 57:case 58:return true;
                default:return false;
            }
        }
        internal static void Draw(DrawingContext d,Sprites.TownLap105 body,int id,double u,double fade,double amp,ref Point grip)
        {
            // Native coordinates, drawn on the very same tilted stage plane.
            if(id==11 || id==48){
                double arc=6*amp*Math.Sin((id==11?2.8:2.3)*u);
                body.hands.Hold105(d,body.coat,12+arc,12-arc,0);
                return;
            }
            if(id==14){
                double q=u%1.32;
                double wind=amp*Town95.Smooth((q-.26)/.28);
                double toss=amp*Town95.Smooth((q-.52)/.18);
                double relax=Town95.Smooth((1.19-q)/.43);
                double angle=106+(16*wind-73*toss)*relax;
                body.hands.Hold105(d,body.coat,112-15*wind*relax,angle,4*toss*relax);
                grip=body.hands.Grip106(false,angle,4*toss*relax);return;
            }
            if(id==15){
                double tug=amp*(Town95.Smooth((u-.65)/1.28)-Town95.Smooth((u-2.27)/.75));
                double reach=amp*Town95.Smooth(u/.54)*Town95.Smooth((3.59-u)/.72);
                double angle=107-53*reach-28*tug;
                body.hands.Hold105(d,body.coat,angle,105+13*tug,3*tug);
                grip=body.hands.Grip106(true,angle,3*tug);
                return;
            }
            if(id==16){
                double roll=amp*Math.Sin(2.8*u);
                body.hands.Hold105(d,body.coat,108,82+6*roll,roll);
                grip=body.hands.Grip106(false,82+6*roll,roll);
                return;
            }
            bool terminal=id==43 || id==44;
            bool laptop=body.hands.cut==2 && terminal;
            bool wide=id==20 || id==21 || id==22 || id==36 || id==41 || id==42 || id==58;
            bool knead=id==19;
            double press=Math.Sin((terminal?14:6)*u)*amp;
            double lean=Math.Sin(3.4*u)*amp;
            double hold=laptop?124:terminal?95:wide?100:knead?129:119;
            double l=hold,r=hold;
            double lift=0,x=94,y=163,scale=wide?.85:.88;
            if(knead || terminal){
                l+=9*press;r-=9*press;
                lift=2.2*amp*Math.Cos((terminal?28:12)*u);
            }
            if(id==22){r+=9+12*Math.Sin(u*7.4)*amp;}
            if(id==21){r+=11*Math.Sin(u*2.85)*amp;}
            if(id==24){r-=29;lift=3+3*lean;}
            if(id==33 || id==45 || id==18 || id==28){
                double sip=(1-Math.Cos(2.7*u))*.5*amp;
                lift=9*sip;l+=7*sip;r+=7*sip;
            }
            if(id==54)lift=7*Town95.Smooth((u-1.15)/.36)*Town95.Smooth((3-u)/.55);
            if(id==49 || id==57 || id==47){lift=3*lean;x+=lean*4;}
            if(knead){y=161;lift-=body.hands.cut==1?6:1.5;}
            if(terminal)lift-=5;
            if(body.hands.cut==1 && wide)lift-=6;
            if(body.hands.cut==3)y+=3;
            if(body.hands.cut==2 && !terminal && !knead)y-=2;
            if(terminal && !laptop)y+=5;
            if(id==24 || id==28)y-=5;
            double lower=1-fade;
            l+=10*lower;r+=10*lower;
            bool under=wide || knead || terminal;
            if(!under)body.hands.Hold105(d,body.coat,l,r,lift);
            // The laptop in both hoodie designs is already in the original
            // artwork. Animate key taps there, without drawing a second one.
            if(laptop)TownProps.Type105(d,u,fade);
            else{
                d.PushTransform(new TranslateTransform(x,y-lift+11*lower));
                d.PushTransform(new ScaleTransform(scale,scale));
                DawnScene.SceneProp(d,id,u,fade);
                d.Pop();d.Pop();
            }
            if(under)body.hands.Hold105(d,body.coat,l,r,lift);
        }
    }
    internal static partial class TownProps
    {
        internal static void Type105(DrawingContext d,double u,double fade)
        {
            d.PushOpacity(fade);
            for(int i=0;i<5;i++){
                double tap=1.9*Math.Max(0,Math.Cos(14*u-i));
                Box(d,i==(int)(u*8)%5?snow:mint,null,79+6*i,175-tap,4,2.4,1);
            }
            d.Pop();
        }
    }
}
