using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // Shoulder point and centre of the pack on the painted 192 x 208 sheet.
        // Dressed walkers face right here. The enclosing group mirrors the
        // whole figure afterwards, including the buckle and both strap ends.
        struct PackPin108
        {
            internal double x,y,sx,sy,scale,roll;
            internal bool rear,side;
            internal PackPin108(double x,double y,double sx,double sy,double scale,double roll,bool side=false)
            {
                this.x=x;this.y=y;this.sx=sx;this.sy=sy;
                this.scale=scale;this.roll=roll;this.side=side;rear=false;
            }
        }
        static readonly byte[,] packPins108={
            // sitting, travelling, leaning, holding a snack, reaching
            {142,151,118,132, 62,133,88,123, 145,153,123,136, 144,157,122,143, 144,155,121,141},
            {142,150,115,133, 65,133,91,125, 145,163,125,151, 142,154,118,141, 141,154,118,141},
            {141,161,116,142, 61,142,88,139, 148,164,131,147, 143,165,123,151, 143,165,121,149},
            {137,152,113,136, 65,139,90,130, 140,157,121,140, 140,159,117,147, 140,160,121,147},
            {140,151,117,134, 70,141,97,134, 143,161,125,144, 138,156,116,144, 140,154,120,142},
            {140,163,117,145, 65,149,93,144, 143,165,126,150, 139,167,116,155, 140,165,118,150},
            {142,159,120,145, 61,147,86,138, 144,162,127,148, 144,164,125,152, 144,161,128,145},
            {147,161,127,144, 67,144,95,139, 150,165,136,149, 144,166,125,150, 145,168,123,153}
        };
        static PackPin108 PackJoint108(Frame f,ClassicFit a,int theme)
        {
            if(a.sleep || a.tucked)return new PackPin108();
            if(a.cut>0){
                int i=a.cut-1,j=a.pose*4;
                double size=a.side?(a.cut==3?.77:.81):a.pose==4?.75:a.pose==3?.77:.82;
                var p=new PackPin108(packPins108[i,j],packPins108[i,j+1],
                        packPins108[i,j+2],packPins108[i,j+3],size,a.side?-8:6,a.side);
                // The lab's sample tubes, the winter mantle and the sleeve
                // beside the notebook already fill the inside of this space.
                if(!a.side && (a.cut==1 || a.cut==2 || a.cut==8))p.scale*=.94;
                if(a.pose==3)p.sx+=7;
                if(a.side){
                    // Pin to the load-bearing fold above the hind leg. In
                    // particular the blue train and the starry cape extend
                    // over the tail, well behind the usable part of the back.
                    switch(theme){
                        case 5: return new PackPin108(74.5,140,100,135,.81,-5,true);
                        case 13:return new PackPin108(74,141,99,136,.79,-6,true);
                        case 15:return new PackPin108(74,140,101,134,.80,-5,true);
                        case 6: return new PackPin108(73.5,146,98,143,.79,-4,true);
                        case 24:return new PackPin108(73,145,97,142,.78,-5,true);
                        case 8: return new PackPin108(74,143,100,139,.80,-6,true);
                        case 25:return new PackPin108(74,142,101,140,.79,-4,true);
                        case 28:return new PackPin108(74.5,143,99,139,.80,-5,true);
                    }
                    // Keep the diploma, tablet and near cuff in front.
                    p.x+=a.cut==2?2:a.cut==3?6:a.cut==7?5:4;
                    p.y-=a.cut==2 || a.cut==4?2:1;
                    if(a.cut==3){p.sx=86;p.sy=132;}
                }
                return p;
            }
            // In the uncostumed sheets the stance, shoulder and direction
            // are painted independently in every cel. In particular, a turn
            // is not the mirror of a frontal sitting pose.
            int r=f.Row,c=f.Column;
            var front=new PackPin108(139,151,114,131,.84,7);
            switch(r){
                case 1:case 2:
                    double y=a.hy+73;
                    return r==1?new PackPin108(66,y,108,y+4,.83,-10,true):
                                new PackPin108(126,y,84,y+4,.83,10,true);
                case 3:case 42:case 49:case 83:case 86:
                    return new PackPin108(144,155,120,139,.77,6);
                case 4:
                    if(c==1)return new PackPin108(138,155,116,138,.81,6);
                    if(c==3)return new PackPin108(137,127,113,109,.79,8);
                    if(c==2)return new PackPin108(138,113,113,96,.79,10);
                    break;
                case 14:case 18:case 37:case 73:case 75:case 93:case 97:
                    return new PackPin108(143,153,119,136,.78,7);
                case 16:case 48:case 51:case 52:case 56:case 80:
                    if(c>=(r==16 || r==52?1:r==56?2:3))return new PackPin108();
                    break;
                case 23:
                    return new PackPin108(c>=2?57:44,152,c>=2?84:67,133,.74,-6);
                case 22:
                    if(c>=2)return new PackPin108();
                    break;
                case 24:
                    return new PackPin108(60,119,(c==1 || c==2 || c==4)?70:82,107,.69,-6);
                case 32:case 33:case 41:case 44:case 46:case 50:case 92:case 94:
                    return new PackPin108(146,151,124,137,.76,5);
                case 35:
                    if(c==5)return new PackPin108(130,127,110,108,.72,4);
                    break;
                case 36:
                    if(c>=3 && c<5)return new PackPin108();
                    if(c==5)return new PackPin108(131,101,112,86,.69,4);
                    break;
                case 39:
                    if(c<=2)return new PackPin108();
                    break;
                case 43:case 45:case 59:case 60:case 61:case 96:
                    // Quilt, cardboard box, aquarium and curled poses hide
                    // the shoulder. Never pin a pack on top of the prop.
                    return new PackPin108();
                case 47:
                    if(c==0 || c==5)return new PackPin108(119,137,97,127,.79,8,true);
                    var rear=new PackPin108(97,c==3?116:131,77,c==3?91:108,1.01,0);
                    rear.rear=true;return rear;
                case 64:
                    if(c==3)return new PackPin108(129,148,115,129,.69,-12);
                    break;
                case 68:
                    if(c>=3 && c<=4)return new PackPin108(137,140,115,120,.77,5);
                    break;
                case 71:
                    double top=c==0?128:c==1?119:c==2?107:c==3?124:c==4?113:120;
                    return new PackPin108(79,top+5,97,top-1,.68,-8,true);
                case 78:
                    if(c==3)return new PackPin108(127,143,108,138,.73,8,true);
                    if(c>=4)return new PackPin108(66,139,94,137,.8,-10,true);
                    break;
                case 84:
                    if(c>=3)return new PackPin108(139,140,121,145,.71,3);
                    break;
                case 85:
                    return new PackPin108(60,119,c>=4?68:79,103,.69,-6);
                case 87:
                    return new PackPin108(76,a.hy+73,105,a.hy+67,.81,-8,true);
                case 88:
                    if(c==0)return new PackPin108(103,140,79,132,.8,8,true);
                    if(c==5)return new PackPin108(82,142,107,133,.8,-8,true);
                    break;
                case 90:
                    if(c<=2)return new PackPin108();
                    return front;
                case 98:
                    if(c==0)return new PackPin108(77,141,106,144,.78,-10,true);
                    if(c==1)return new PackPin108(72,142,96,141,.78,-9,true);
                    if(c==2)return new PackPin108(130,151,110,139,.76,4);
                    if(c>=4)return new PackPin108(139,153,113,140,.81,7);
                    break;
            }
            return front;
        }

        static Pen PackPen108(string colour,double width)
        {
            var p=new Pen(PlayArt.Ink(colour),width){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            p.Freeze();return p;
        }
        static readonly Pen packStitch108=PackPen108("#FFF2B1",.68),
            leather108=PackPen108("#643824",3.15),loam108=PackPen108("#D98B4D",1.89),
            webbing108=PackPen108("#1E4A3B",4.3),canvas108=PackPen108("#7ABD96",2.66);
        static readonly Brush packBuckle108=PlayArt.Ink("#FFDA85");
        static readonly Brush packShade108=PackShadow108();
        static Brush PackShadow108()
        {
            var b=new RadialGradientBrush(Color.FromArgb(117,28,19,48),Color.FromArgb(0,28,19,48));
            b.Freeze();return b;
        }
        static void Strap108(DrawingContext d,Point anchor,Point end,bool leather)
        {
            var line=new StreamGeometry();
            using(var c=line.Open()){
                c.BeginFigure(anchor,false,false);
                // A taut harness and a softer loop have different slack.
                // Only the sewn end follows the pack. The buckle never slides.
                double slack=Desktop.Clamp((end-anchor).Length/25,.3,1.1)*(leather?2.35:1.06);
                c.QuadraticBezierTo(new Point((anchor.X+end.X)*.5,(anchor.Y+end.Y)*.5+slack),end,true,false);
            }
            line.Freeze();
            d.DrawGeometry(null,leather?leather108:webbing108,line);
            d.DrawGeometry(null,leather?loam108:canvas108,line);
            d.DrawGeometry(null,packStitch108,line);
            d.DrawEllipse(packBuckle108,leather?leather108:webbing108,anchor,1.07,1.07);
            d.DrawEllipse(packBuckle108,null,anchor,1.54,1.54);
        }
        static Point PackLoop111(bool leather,double side,double w,double h)
        {
            return leather?new Point(0,-.465*h):new Point(-side*w*.23,-.31*h);
        }
        static TouchShape110 PackShape110(Frame f,ClassicFit a,int bag,int wear,int theme,out PackPin108 p)
        {
            p=PackJoint108(f,a,theme);
            if(p.scale<=0 || (bag==0 && (wear&144)==0))return new TouchShape110();
            bool leather=(wear&16)!=0;
            double side=p.x>p.sx?1:-1;
            double range=a.side && a.cut>0?(FourPaws103(a.cut)?2.1:2.9):3.5;
            double fit=bag==2?-range:bag==3?range:0;
            double x=p.x+(p.rear?0:side*fit),y=p.y,angle=p.roll;
            double w=(leather?34:43)*p.scale*(p.side?.92:1);
            double h=(leather?41:44)*p.scale;
            if(a.side && a.cut>0){
                // Rotate around the actual handle or webbing attachment,
                // rather than letting its endpoint orbit the centre of mass.
                // Solving for the centre keeps both strap ends connected.
                angle+=leather?a.bagAngle+a.handle111:.76*a.bagAngle;
                double r=p.roll*Math.PI/180,t=angle*Math.PI/180;
                double dc=Math.Cos(r)-Math.Cos(t),ds=Math.Sin(r)-Math.Sin(t);
                Point loop=PackLoop111(leather,side,w,h);
                x+=dc*loop.X-ds*loop.Y+a.slide111*(leather?1:.63);
                y+=dc*loop.Y+ds*loop.X+(leather?1.45+a.leatherUp111:.81*a.bagUp);
            }else{
                double motion=leather?1.03:.67;
                angle+=motion*a.bagAngle;
                x+=.24*motion*a.bagAngle;
                y+=(leather?2.3:0)+motion*a.bagUp;
            }
            return new TouchShape110(x,y,w*.5,h*.5,angle);
        }
        static void ShoulderClip111(DrawingContext d,double x,double y,double side,double width,double cover)
        {
            // The nearer edge of the torso sweeps over the buckle first,
            // then the pack. Never slide a bag across the face or chest.
            double reach=width*.64;
            double edge=x+side*(-34+(34+reach)*cover);
            d.PushClip(new EllipseGeometry(new Point(edge+side*74,y),74,68));
        }
        void DrawPack108(DrawingContext d,Frame f,ClassicFit a,int bag,int wear,int theme)
        {
            PackPin108 p;
            var shape=PackShape110(f,a,bag,wear,theme,out p);
            if(shape.Rx<=0 || a.cover111>=1)return;
            double x=shape.X,y=shape.Y,w=shape.Rx*2,h=shape.Ry*2,angle=shape.Roll;
            double side=p.x>p.sx?1:-1;
            bool leather=(wear&16)!=0;
            double rad=angle*Math.PI/180,cos=Math.Cos(rad),sin=Math.Sin(rad);
            if(a.cover111>0){
                // Foreshorten the turning bag and tuck it inward, so the
                // exposed strip never appears to be fixed to the tail.
                x-=side*(a.side?5:14)*a.cover111;
                w*=1-.44*a.cover111;
                ShoulderClip111(d,x,y,side,w,a.cover111);
            }
            if(p.rear){
                Strap108(d,new Point(p.sx,p.sy),new Point(x-w*.27,y-5),leather);
                Strap108(d,new Point(194-p.sx,p.sy),new Point(x+w*.27,y-5),leather);
            }else {
                Point loop=PackLoop111(leather,side,w,h);
                Strap108(d,new Point(p.sx,p.sy),new Point(x+cos*loop.X-sin*loop.Y,y+sin*loop.X+cos*loop.Y),leather);
            }
            d.DrawEllipse(packShade108,null,new Point(x-.9*side,y+(leather?6:3)),w*.62,h*(leather?.40:.54));
            Pin(d,leather?4:7,x,y,w,h,angle);
            if(a.cover111>0)d.Pop();
        }
    }
}
