using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        internal sealed partial class ClassicFit
        {
            // Centres on the original 192 x 208 cels. The side view has
            // a foreshortened far lens. The rub and berry cels place the
            // frames over the eyelids, independently of the scarf tilt.
            static readonly byte[,] lenses={
                {67,92,106,85, 111,86,139,78, 74,97,115,82, 68,93,109,81, 76,83,109,77},
                {66,93,103,86, 116,85,142,77, 73,123,112,107, 67,91,107,83, 72,91,107,81},
                {70,106,107,98, 111,101,136,93, 87,119,125,105, 69,103,107,95, 72,101,105,92},
                {68,97,105,93, 113,93,143,87, 77,105,116,89, 71,96,107,91, 79,91,114,91},
                {74,98,113,91, 127,98,156,90, 76,116,119,102, 76,102,113,93, 76,93,113,85},
                {74,105,109,101, 121,104,149,97, 80,113,114,99, 69,104,110,102, 76,103,108,100},
                {72,95,113,89, 113,91,143,83, 81,109,123,93, 72,97,112,88, 78,89,115,80},
                {82,99,120,96, 112,98,142,92, 86,105,124,95, 72,102,114,95, 81,96,117,91}
            };
            internal void LensFit(out double px,out double py,out double roll,out double half)
            {
                int r=cut-1,j=4*pose;
                double x1=lenses[r,j],y1=lenses[r,j+1],x2=lenses[r,j+2],y2=lenses[r,j+3];
                px=(x1+x2)*.5;py=(y1+y2)*.5;
                roll=Math.Atan2(y2-y1,x2-x1)*180/Math.PI;
                half=Math.Sqrt((x2-x1)*(x2-x1)+(y2-y1)*(y2-y1))*.5;
            }

            // Bag centre and strap seam for each coat, in source space.
            // The walking artwork faces right. Its reflection is applied
            // to the entire clothed silhouette by ClassicCompose.
            static readonly byte[,] strap={
                {138,151,114,132,  73,136,91,123, 141,153,121,135, 141,157,120,142, 141,153,121,139},
                {134,149,111,132,  78,134,97,123, 140,165,121,146, 137,154,117,143, 136,152,116,138},
                {136,160,115,141,  71,144,91,134, 145,163,131,144, 139,166,121,153, 140,167,121,149},
                {131,153,112,137,  77,141,95,127, 135,157,120,140, 135,160,117,147, 138,162,119,145},
                {136,153,116,137,  83,144,99,132, 140,159,123,143, 135,157,118,143, 137,154,120,140},
                {136,165,115,144,  72,155,91,146, 138,166,124,151, 132,169,115,155, 134,165,117,148},
                {138,159,118,144,  69,144,86,133, 141,162,127,147, 142,163,124,151, 142,160,126,142},
                {144,163,127,143,  74,147,95,134, 150,164,136,145, 141,166,125,150, 144,169,123,152}
            };
            internal void BagFit(DrawingContext d,int choice,out double bx,out double by,out double size)
            {
                int r=cut-1,j=4*pose,dir=side?-1:1;
                double sx=strap[r,j+2],sy=strap[r,j+3],bias=choice==2?-3:choice==3?3:0;
                bx=strap[r,j]+dir*bias+.26*bagAngle;
                by=strap[r,j+1]+bagUp;
                size=side?.75:pose==4 || cut==1 || cut==7?.79:.83;
                ClassicEmbroidery.Shoulder(d,sx,sy,bx,by,dir,choice==0);
            }
        }
    }
    internal static partial class ClassicEmbroidery
    {
        internal static void Shoulder(DrawingContext d,double sx,double sy,double bx,double by,int side,bool leather)
        {
            var loop=new StreamGeometry();
            using(var g=loop.Open()){
                g.BeginFigure(new Point(sx,sy),false,false);
                g.QuadraticBezierTo(new Point(bx-6*side,sy+.7),new Point(bx,by),true,true);
            }
            loop.Freeze();
            d.DrawGeometry(null,P(leather?0x613B24:0x2E553B,4.1),loop);
            d.DrawGeometry(null,P(leather?0xCC8B45:0x7CB37E,2.45),loop);
            Dot(d,sx,sy,2.25,2.25,gold,0x7F5322);
        }
    }
}
