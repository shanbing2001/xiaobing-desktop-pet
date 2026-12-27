using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // Six painted bases are retained as the source of the face, coat and
        // paws. The movement score controls their local layers independently.
        internal enum DressAction102
        {
            Rest, Step, Leap, Land, Settle, Sleep, Rise, Turn,
            Pet, Cheek, Paw, Hug, Eat, Nuzzle, Carry, Stretch
        }
        internal static DressAction102 DressActionFor102(Frame f)
        {
            int c=f.Column;
            switch(f.Row)
            {
                case 1:case 2:case 71:case 87:return DressAction102.Step;
                case 4:return c<3?DressAction102.Leap:DressAction102.Land;
                case 13:case 16:case 43:case 48:case 51:case 96:
                    return c>=3?DressAction102.Sleep:DressAction102.Settle;
                case 39:case 60:case 61:return DressAction102.Sleep;
                case 78:case 90:case 98:return DressAction102.Rise;
                case 9:case 10:case 23:case 47:case 88:return DressAction102.Turn;
                case 11:case 25:case 26:case 49:case 65:case 84:return DressAction102.Pet;
                case 15:case 22:case 66:case 82:case 85:return DressAction102.Cheek;
                case 3:case 42:case 67:case 73:case 76:case 86:return DressAction102.Paw;
                case 18:case 37:case 44:case 75:case 97:return DressAction102.Hug;
                case 12:case 19:case 20:case 21:case 40:case 57:return DressAction102.Eat;
                case 6:case 81:case 83:case 93:return DressAction102.Nuzzle;
                case 24:return DressAction102.Carry;
                case 14:case 79:return DressAction102.Stretch;
                default:return DressAction102.Rest;
            }
        }
        internal Frame FitPose102(Frame f,int theme,int phase)
        {
            return FittedFrame106(f,theme,phase);
        }
        internal static Frame FittedFrame106(Frame f,int theme,int phase)
        {
            int cut=ClassicCut(theme);
            if(cut==0 || f.Row>=99)return Companion.SuitFrame(f,theme);
            int c=f.Column,pose;
            // A gesture starts and finishes facing forward. Closing the eyes
            // happens on contact, and the raised-paws painting is only used
            // for the reaching portion of a stretch, wave or cuddle.
            switch(f.Row)
            {
                case 1:case 2:case 87:pose=1;break;
                case 3:pose=c==0 || c==3?0:4;break;
                case 11:case 65:case 66:case 83:case 84:
                    pose=c==0 && (phase<3 || phase>=13)?0:2;break;
                case 13:pose=c>=3?5:c==0?0:2;break;
                case 16:case 34:case 43:case 48:case 51:case 96:
                    pose=c>=3?5:c>=1?2:0;break;
                case 90:pose=c<3?5:c<5?2:0;break;
                case 14:pose=c==0 || c==5?0:c==1||c==4?2:4;break;
                case 75:case 93:pose=c==0?0:c==1?2:4;break;
                case 78:pose=c<2?2:c==2?0:1;break;
                case 88:pose=c<2 || c>=4?1:0;break;
                default:return Companion.SuitFrame(f,theme);
            }
            return new Frame(98+cut,pose);
        }
        internal ImageSource FittedLook(Frame f,int theme,int style,int wear,int season,
            bool bed,bool moon,int phase,double hatLift,int between=0,int feature=-1,int stance=0)
        {
            int flight=!bed && (theme==3 || theme==19) && hatLift>0?
                (int)Math.Round(15*Math.Min(1,hatLift)):0;
            return ClassicCompose(f,theme,style,wear,season,bed,moon,false,Math.Max(0,Math.Min(15,phase)),flight,between,feature,stance);
        }

        internal sealed partial class ClassicFit
        {
            internal double bagUp,bagAngle,scarf,tilt,drop;
            internal bool tucked,active;
            double leftPaw,rightPaw,cap;

            internal ClassicFit Motion102(Frame f,double phase,int flight)
            {
                // The classic anchor is also used by the diary. Never move it.
                var a=cut==0?(ClassicFit)MemberwiseClone():this;
                a.active=true;
                a.tucked=sleep;
                if(sleep){
                    // No glasses against the pillow or tassels inside the
                    // basket. A sewn-on hood remains part of the painting.
                    a.hideEyes=a.hideCap=a.hideNeck=true;
                    return a;
                }
                double u=phase/15.0,t=phase*(Math.PI/8);
                double reach=Math.Sin(u*Math.PI),breathe=Math.Sin(t-.5);
                double sin=Math.Sin(t),lag=Math.Sin(t-.86);
                double pulse=reach*reach,lean=0,heave=0;
                switch(DressActionFor102(f))
                {
                    case DressAction102.Step:
                        // The hem follows at half a step's delay. The weight
                        // on the bag settles twice per full stride.
                        lean=-1.7+1.85*lag;heave=1.62*Math.Sin(2*t-1.2);
                        a.scarf=2.4+3.36*Math.Sin(t*2-.88)+1.36*lag;break;
                    case DressAction102.Leap:
                        lean=-1.3*sin;heave=2.6*Math.Cos(t-.4);
                        a.leftPaw=7+9*reach;a.rightPaw=-9-8*reach;break;
                    case DressAction102.Land:
                        double settle=Math.Sin((1-u)*Math.PI*3);
                        lean=1.2*settle;heave=2.8*settle;
                        a.leftPaw=-3*settle;a.rightPaw=3*settle;break;
                    case DressAction102.Settle:
                        lean=1.13*reach;heave=.6*reach;break;
                    case DressAction102.Rise:
                        lean=-1.52*lag;heave=-1.82*reach;break;
                    case DressAction102.Turn:
                        lean=2.4*lag;heave=.76*reach;break;
                    case DressAction102.Pet:
                        lean=-1.07*lag;heave=.67*pulse;break;
                    case DressAction102.Cheek:
                        lean=1.8*sin;heave=.8*lag;break;
                    case DressAction102.Paw:
                        lean=-1.2*lag;heave=1.2*sin;
                        a.leftPaw=(f.Row==3?10+10*Math.Sin(t*2-1.2):16*reach);
                        a.rightPaw=f.Row==73?-a.leftPaw:-1.7+3*lag;
                        if(f.Row==3 && pose==4){
                            // Fold both cuffs down on entry and release, with
                            // a shorter arc for sleeves touching a hat or tablet.
                            double entry=phase<=2?1:phase<4?(4-phase)*.5:0;
                            double exit=phase>11?(phase-11)*.5:0;
                            double fold=Math.Min(1,entry+exit);
                            double reachDown=(cut==3?24:cut==6 || cut==8?24:19)*fold;
                            a.leftPaw=a.leftPaw*(1-fold)-reachDown;
                            a.rightPaw=a.rightPaw*(1-fold)+reachDown*.86;
                            a.leftPaw+=4*Math.Sin(2*t-1.6)*(1-fold);
                        }
                        break;
                    case DressAction102.Hug:
                        lean=1.5*sin;heave=-.71*pulse;
                        a.leftPaw=-9*pulse;a.rightPaw=10*pulse;break;
                    case DressAction102.Eat:
                        lean=.7*lag;heave=1.21*Math.Sin(t*2-.4);break;
                    case DressAction102.Nuzzle:
                        lean=1.51*lag;heave=-1.36*reach;
                        a.leftPaw=8*reach;a.rightPaw=-3*reach;break;
                    case DressAction102.Carry:
                        lean=2.4*lag;heave=2.12+.68*sin;
                        a.leftPaw=-9+2*sin;a.rightPaw=10+2*lag;break;
                    case DressAction102.Stretch:
                        lean=1.4*sin;heave=-1.6*pulse;
                        a.leftPaw=17*reach;a.rightPaw=-18*pulse;break;
                    default:
                        lean=.27*breathe;heave=.33*sin;break;
                }
                if(f.Row==76){
                    a.scarf=5*reach*Math.Sin(t*2-.3);
                    lean=2*lag;
                }
                a.leftPaw*=.75;a.rightPaw*=.75;
                if(cut==2 || cut==5 || cut==7){
                    a.leftPaw=Math.Max(-1.6,a.leftPaw);
                    a.rightPaw=Math.Min(1.6,a.rightPaw);
                }
                a.cap=flight/15.0;
                a.bagUp=heave;a.bagAngle=2*lean;
                a.tilt=lean*.56;
                a.drop=lean*3.4+heave*.56;
                return a;
            }

            internal void HatTransform102(DrawingContext d)
            {
                // A portion of the flight also moves sideways. Keep both
                // top corners and the tip of the tassel inside the tile.
                d.PushTransform(new TranslateTransform(-12*cap,-31*cap));
                d.PushTransform(new RotateTransform(7*cap,hx,hy));
            }
            internal static void PopHat102(DrawingContext d){d.Pop();d.Pop();}

            internal void Paint102(DrawingContext d,ImageSource art,Rect rect,int style,ImageSource lining,ImageSource ear)
            {
                if(cap>0)d.PushClip(uncapped102[pose]);
                d.DrawImage(lining,rect);
                if(cap>0){
                    d.Pop();
                    UncoverEar102(d,ear,rect);
                    HatTransform102(d);
                    d.PushClip(caps102[pose]);d.DrawImage(art,rect);d.Pop();
                    PopHat102(d);
                }
                if(!hideNeck && cut!=5 && (style&0x30C)==0 && Math.Abs(drop)>.28){
                    // The painted clasp stays fixed. Only the disk underneath
                    // pivots, as does its replacement in the accessories menu.
                    double radius=side?8.45:9.2;
                    d.PushTransform(new RotateTransform(drop*.65,cx,cy-radius));
                    d.PushClip(new EllipseGeometry(new Point(cx,cy),radius,radius));
                    d.DrawImage(art,rect);d.Pop();d.Pop();
                }
            }
            internal void Sleeves102(DrawingContext d,ImageSource art,Rect rect)
            {
                if(pose==4)PaintSleeves102(d,art,rect,leftPaw,rightPaw);
            }
        }
    }
}
