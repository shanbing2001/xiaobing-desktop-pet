using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // Hinge, centre of the loose fabric, radii and angular travel.
        // The short jacket ends before the laptop. The diploma stays fixed.
        static readonly double[,] drape104={
            {0,0,0,0,1,1,0},
            {100,124,74,140,25,21,.50},
            {92,135,78,145,20,19,.13},
            {97,150,62,162,38,25,.50},
            {101,130,85,152,28,22,.50},
            {120,141,96,156,37,21,.56},
            {106,141,72,150,38,29,.80},
            {113,138,94,151,21,19,.32},
            {111,139,56,170,49,30,.59}
        };
        int[] cloth104,shifted104;
        BitmapSource source104;

        // Displace only the loose part of the painted cloth. Displacement
        // and its slope both reach zero at the attached edge. A single
        // inverse sample avoids the gap and repeated edge of a rotated cutout.
        ImageSource DrapedSide104(BitmapSource painted,ClassicFit fit)
        {
            int cut=fit.cut;
            if(cut==0 || (Math.Abs(fit.scarf)<=.05 && Math.Abs(fit.tassel111)<=.05))return painted;
            if(source104!=painted){
                source104=painted;
                cloth104=Cloth103(painted);
                if(shifted104==null)shifted104=new int[W*H];
                Array.Copy(cloth104,shifted104,cloth104.Length);
            }
            double cx=drape104[cut,2],cy=drape104[cut,3];
            double w=drape104[cut,4],h=drape104[cut,5];
            double radians=fit.scarf*drape104[cut,6]*Math.PI/180;
            double sn=Math.Sin(radians),cs=Math.Cos(radians)-1;
            for(int y=(int)(cy-h);y<=cy+h;y++){
                double ny=(y-cy)/h,dy=y-drape104[cut,1];
                for(int x=(int)(cx-w);x<=cx+w;x++){
                    double nx=(x-cx)/w,dx=x-drape104[cut,0];
                    double weight=Ramp102((1-nx*nx-ny*ny)*1.25);
                    if(weight==0)continue;
                    double u=x+weight*(cs*dx+sn*dy),v=y+weight*(cs*dy-sn*dx);
                    int texel=Texel(cloth104,u,v);
                    // Both long capes overlap the painted hind leg. Follow
                    // the original lower edge when the free tip swings up.
                    if((cut==6 || cut==8) && u>53 && u<83){
                        double seam=cut==6?164+.36*(u-62):183-.47*(u-61);
                        double trim=Ramp102((u-53)/7)*Ramp102((83-u)/9);
                        texel=Shade103(texel,1,1-trim*Ramp102((v-seam+1.4)/2.8));
                    }
                    shifted104[y*W+x]=texel;
                }
            }
            if(cut==3){
                // Sample from the same unmodified painting every time. The
                // top knot stays on the mortarboard. Ease out on both sides
                // of the hanging fringe before reaching the inner ear.
                double slope=fit.tassel111*(Math.PI/180);
                for(int y=65;y<105;y++){
                    double x0=61+.043*(y-65);
                    double travel=(y-65)*slope*Ramp102((105-y)/8.0);
                    for(int x=46;x<80;x++){
                        double w0=Ramp102((16-Math.Abs(x-x0))/7.0);
                        shifted104[y*W+x]=Texel(cloth104,x+travel*w0,y);
                    }
                }
            }
            var image=BitmapSource.Create(W,H,96,96,PixelFormats.Pbgra32,null,shifted104,W*4);
            image.Freeze();return image;
        }
    }
}
