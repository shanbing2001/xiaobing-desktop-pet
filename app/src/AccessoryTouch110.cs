using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // Draw and hit-test in the same unreflected 192 x 208 cel. The lenses
    // leave the nose bridge open; straps do not swallow a paw or scarf tug.
    internal struct TouchShape110
    {
        internal readonly double X,Y,Rx,Ry,Roll;
        internal TouchShape110(double x,double y,double rx,double ry,double roll)
        {X=x;Y=y;Rx=rx;Ry=ry;Roll=roll;}
        internal bool Contains(double x,double y,double pad=0){
            if(Rx<=0 || Ry<=0)return false;
            x-=X;y-=Y;
            if(Roll!=0){
                double a=Roll*Math.PI/180,c=Math.Cos(a),s=Math.Sin(a),u=x;
                x=c*u+s*y;y=c*y-s*u;
            }
            x/=Rx+pad;y/=Ry+pad;
            return x*x+y*y<=1;
        }
    }

    internal sealed partial class Sprites
    {
        internal sealed partial class ClassicFit
        {
            internal bool GraduationHit110(double x,double y){
                return cut==3 && !sleep && caps102[pose].FillContains(new Point(x,y));
            }
        }

        internal Spot102 AccessorySpot110(Frame shown,Frame pose,int theme,int style,int wear,double x,double y,double beat=-1,int stance=0){
            bool degree=theme==3 || theme==19;
            if((wear&247)==0 && (style&243)==0 && !degree)return Spot102.None;
            bool reverse=theme!=0 && (shown.Row==2 || shown.Row==88 && shown.Column<2);
            if(reverse)x=W-x;
            ClassicFit a=(pose.Row<99?classicFits[pose.Row,pose.Column]:null)??TouchMap102.Fit(pose);
            if(a.sleep || a.tucked)return Spot102.None;
            bool glasses=pose.Row==47?pose.Column==0 || pose.Column==5:!a.hideEyes;
            if(glasses && ((style&48)!=0 || (wear&4)!=0)){
                var pair=Lenses110(pose,a,(wear&4)!=0);
                double rad=pair.Roll*Math.PI/180,c=Math.Cos(rad),s=Math.Sin(rad);
                double dx=x-pair.X,dy=y-pair.Y;
                double u=dx*c+dy*s,v=dy*c-dx*s;
                if(pair.Lens(pose,a,-1).Contains(u,v,1) || !pair.Single && pair.Lens(pose,a,1).Contains(u,v,1))return Spot102.Lenses;
            }
            if(!a.hideCap && ((style&3)!=0 || (wear&99)!=0)){
                int item;bool pin;
                var hat=CrownShape110(pose,a,theme,style&3,wear,out item,out pin);
                if(hat.Contains(x,y,pin?1.5:0))return Spot102.Cap;
            }
            if(degree && a.GraduationHit110(x,y))return Spot102.Tassel;
            if((style&192)!=0 || (wear&144)!=0){
                if(theme!=0 && shown.Row==88 && (shown.Column==2 || shown.Column==3))return Spot102.None;
                if(theme!=0 && beat>=0 && y>92 && (NativeTrack.Walking(shown) || shown.Row==78 || shown.Row==88 || shown.Row==98)){
                    // The static fit is shared by every hit-test. Keep the live
                    // saddle transform on a separate copy for this frame.
                    a=new ClassicFit(pose).Motion102(shown,beat,0);
                    a.Style104(theme,shown,beat);a.Saddle111(theme,shown,beat,stance);
                }
                PackPin108 pin;
                var pack=PackShape110(pose,a,(style>>6)&3,wear,theme,out pin);
                if(a.cover111>0){
                    if(a.cover111>=1 || pack.Rx<=0)return Spot102.None;
                    double side=pin.x>pin.sx?1:-1;
                    double centre=pack.X-side*(a.side?5:14)*a.cover111;
                    double radius=pack.Rx*(1-.44*a.cover111);
                    double edge=centre+side*(-34+(34+radius*1.28)*a.cover111);
                    double u=(x-edge-side*74)/74,v=(y-pack.Y)/68;
                    if(u*u+v*v>1)return Spot102.None;
                    pack=new TouchShape110(centre,pack.Y,radius,pack.Ry,pack.Roll);
                }
                if(pack.Contains(x,y,1))return (wear&16)!=0?Spot102.Caramel:Spot102.Expedition;
            }
            return Spot102.None;
        }
    }

    internal sealed partial class Pointer102
    {
        // In a short, smooth sweep the eyes anticipate up to 11 local pixels
        // of cursor motion. A sudden path jump must never fling the head.
        Vector pace110;
        internal void Aim110(Vector aim){sourceX=aim.X;sourceY=aim.Y;}
        void Pursue110(Vector travel,long elapsed,double distance,bool swift){
            if(elapsed<1 || elapsed>150 || swift || distance>=300){pace110=new Vector();return;}
            var lead=travel*(31.0/Math.Max(8,elapsed));
            if(lead.LengthSquared>121)lead*=11/lead.Length;
            pace110+=(lead-pace110)*(1-Math.Exp(-elapsed/56.0));
        }
        internal Spot102 Accent110;
        internal Point AccentOrigin110;
        internal int Look110;
        internal long AccentAt110;
        internal const int AccentDuration110=1410;
        internal bool IsPin110{get{return Hit>=Spot102.Expedition && Hit<=Spot102.Tassel;}}
        internal bool TapPin110(long t,int look){
            return IsPin110 && Look110==look && t-DownAt>=0 && t-DownAt<=650 && reach<=6;
        }
        internal bool Showing110(long t){return Accent110!=Spot102.None && t>=AccentAt110 && t-AccentAt110<AccentDuration110;}
        void React110(long now,ref double gx,ref double gy,ref double tilt,ref double l,ref double r,ref double blink,ref double y){
            if(!Showing110(now))return;
            double q=(now-AccentAt110)/(double)AccentDuration110;
            double wave=Math.Sin(Math.PI*q),bump=Math.Sin(Math.PI*Unit(q*2.1));
            double dir=AccentOrigin110.X<96?-1:1;
            switch(Accent110){
                case Spot102.Lenses:
                    gy=-.32*bump;y=2.4*bump-1.75*wave;
                    blink=Unit(1-Math.Abs(q-.29)*9);tilt=-2*dir*wave;break;
                case Spot102.Cap:case Spot102.Tassel:
                    gx=dir*.6*wave;gy=-.85*wave;tilt=3.8*dir*Math.Sin(2*Math.PI*q)*wave;
                    if(dir<0)l=wave;else r=wave;
                    if(Accent110==Spot102.Tassel)HatLift=.33*bump*bump;
                    break;
                case Spot102.Expedition:case Spot102.Caramel:
                    gx=dir*bump;gy=.77*bump-.24*wave;tilt=3*dir*bump;
                    y=1.85*bump-1.38*wave;
                    l=.63*wave;r=.47*bump;break;
            }
        }
    }

    internal sealed partial class Companion
    {
        internal int LookCode110{get{return Accessory108.Code(D8.Theme,D8.Style,Book.Wear);}}
        internal void NoticePin110(long t){
            var p=Pointer102;
            if(!TouchEnabled102 || Asleep || Worn>=0 || !p.TapPin110(t,LookCode110))return;
            Contact(t);touched=t;
            string line;
            switch(p.Hit){
                case Spot102.Expedition:
                    Begin(Move.Expect,t);Series(t,Move.Peek);line="找到指南针啦，一起去探险？";break;
                case Spot102.Caramel:
                    Begin(Move.Offer,t);line="袋子里的最后一颗糖，留给你。";break;
                case Spot102.Lenses:
                    Begin(Move.Lean,t);line="推一推镜框，看清你啦。";break;
                case Spot102.Tassel:
                    Begin(Move.Wag,t);line="帽穗摇呀摇，毕业啦！";break;
                default:
                    Begin(p.AccentOrigin110.X<96?Move.EarLeft:Move.EarRight,t);
                    line="头上的小配饰也跟着动啦。";break;
            }
            p.Accent110=p.Hit;p.AccentAt110=t;
            if(Book.Link.Echo && (!important || t>=until))Say(line,t,2070,false);
        }
    }

    internal sealed partial class Desktop
    {
        void AccessoryTap110(long now){
            if(!Away && !retired && !closing && !Passing && !screenLocked)buddy.NoticePin110(now);
        }
    }
}
