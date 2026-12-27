using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal static partial class Motion106
    {
        // The measurements in ClassicFit are eye-line markers. In a large
        // change of stance the upper spine must travel with the eye line while
        // the hindquarters keep the animal grounded. A bounded trace on each
        // side of a drawing change keeps the contact pose on the original beat.
        static bool Support106(ref Ink102 p,Move m,Sprites.ClassicFit a,Sprites.ClassicFit b,double gap,double width)
        {
            switch(m){
                case Move.Drowsy:case Move.Doze:case Move.Pajamas:case Move.Cozy:
                case Move.Bundle:case Move.Plush:case Move.Belly:case Move.Dizzy:
                case Move.Beg:case Move.HugTail:case Move.Watch:case Move.PeekTail:
                    break;
                default:return false;
            }
            double y=b.y-a.y,x=b.x-a.x;
            if(Math.Abs(y)<10 && Math.Abs(x)<15)return false;
            double span=Math.Min(520,width*.5);
            double s=Desktop.Clamp(1-gap/span,0,1);
            double u=.5*Smooth(s);
            p.spineY106=Desktop.Clamp(y,-39,47)*u*(m==Move.Watch?1.10:.92);
            p.spineX106=Desktop.Clamp(x,-22,22)*u*(m==Move.Dizzy?.79:.55);
            p.hinge106=Desktop.Clamp(a.y+7,87,151);
            p.tilt+=Desktop.Clamp(b.angle-a.angle,-16,16)*u*.65;
            return true;
        }

        static void Spring106(ref Ink102 p,double ms,int theme)
        {
            // A pounce changes from a coiled low silhouette to a full reach.
            // Treat the leap already painted into column 5 as a local offset.
            // Start lifting the shoulders before the rear feet actually leave.
            double leave=NativeTrack.Time(Move.Pounce,12);
            double touch=NativeTrack.Time(Move.Pounce,14);
            double u=Desktop.Clamp((ms-leave+82)/(touch-leave+164),0,1);
            double height=4*u*(1-u);
            double recoil=Desktop.Clamp((ms-touch-93)/193,0,1);
            p.hinge106=126;
            if(theme==0){
                bool airborne=p.key.Column==5;
                p.body=(airborne?27.3:0)-26.8*height;
                p.spineY106=airborne?1.55*(1-height):-1.4*height+3.2*Math.Sin(Pi*recoil);
                p.spineX106=airborne?-.8:p.key.Column==4?3.1:-2.3;
                if(!airborne){
                    double load=Math.Pow(Math.Sin(Pi*Desktop.Clamp(ms/leave,0,1)*3),2);
                    p.spineY106-=1.9*load;
                }
            }else{
                p.body=-13.8*height;
                p.spineY106=2.35*Math.Sin(Pi*recoil)+1.3*Math.Sin(2*Pi*u);
                p.tilt-=1.4*height;
            }
            p.tail-=Math.Sin(2*Pi*u)*4.1;
        }
        static void Turn106(ref Ink102 p,Move m,double ms,int suit){
            if(suit!=0){
                // Project a shorter turn at the passing position. The planted
                // foot and the direction of the gaze continue to lead the turn.
                double ratio=Sprites.ClassicCut(suit)==8?.25:.42;
                p.look110*=ratio;
                return;
            }
            int c=p.key.Column;
            int n=NativeTrack.Count(m);
            int i=NativeTrack.Index(m,(long)ms);
            bool front=m==Move.Pivot?c<5:m==Move.Rise?c<4:c>=2;
            int k=i,dir=front==(m!=Move.Brake)?1:-1;
            while(k>=0 && k<n){
                int which=NativeTrack.Key(m,k).Column;
                if((m==Move.Pivot?which<5:m==Move.Rise?which<4:which>=2)!=front)break;
                k+=dir;
            }
            if(k<0 || k>=n)return;
            double gap=Math.Abs(ms-NativeTrack.Time(m,dir>0?k:k+1));
            if(gap>145)return;
            p.hinge106=107;
            p.spineX106=(front?1:-1)*6.4*(1-Smooth(gap/145));
        }
    }

    internal sealed partial class Sprites
    {
        // The carton, opening and paws are separate layers. The face travels
        // below the paper rim instead of translating the painted box with it.
        static double Peek106(double t,double a,double b)
        {return OutfitScore104.Smooth((t-a)/(b-a));}
        static readonly Geometry lip106=CartonMask106("M 4,0 H188 V105 Q185,119 146,127 L136,138 H55 L44,127 Q17,124 4,106 Z");
        static Geometry CartonMask106(string path){var g=Geometry.Parse(path);g.Freeze();return g;}
        internal ImageSource InCarton106(Ink102 pose,int suit,int style,int wear,int season){
            double t=pose.sample106-1;
            double depth=82*Peek106(t,.035,.246)-52*Peek106(t,.319,.497)
                +49*Peek106(t,.509,.644)-79*Peek106(t,.646,.858);
            bool spring=t>.652 && t<.913;
            var f=suit==0?new Frame(45,spring?5:0):new Frame(45,spring?5:1);
            var animal=ClassicCompose(f,suit,style,wear,season,false,false,false,pose.phase,0,pose.between103,-1,0,true);
            var board=new DrawingGroup{ClipGeometry=new RectangleGeometry(bounds102)};
            using(var d=board.Open()){
                d.DrawRectangle(Brushes.Transparent,null,bounds102);
                d.PushClip(lip106);
                d.DrawImage(animal,new Rect(0,depth,W,H));
                d.Pop();
                DressedProps.Paint(d,new Frame(45,2),this);
                if(suit==0 && depth<9){
                    // Bring the original paws over the front edge at the start
                    // and as the fox peeks out at the end of the movement.
                    double cover=1-Peek106(depth,0,9);
                    d.PushTransform(new ScaleTransform(1,cover,96,132));
                    d.PushClip(spring?cartonHello106:cartonHands106);
                    d.DrawImage(animal,new Rect(0,0,W,H));
                    d.Pop();d.Pop();
                }
            }
            board.Freeze();var image=new DrawingImage(board);image.Freeze();return image;
        }
        static readonly Geometry cartonHands106=CartonMask106("M64,120 H94 V142 H64 Z M108,120 H139 V142 H108 Z");
        static readonly Geometry cartonHello106=CartonMask106("M53,111 H144 L141,134 H108 L80,148 57,132 Z");
    }
}
