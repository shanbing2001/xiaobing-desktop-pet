using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // Dye follows the luminance of the original knit, with no second
        // fabric outline across the face or paws. Every texture is immutable.
        static readonly int[] wool={0x294886,0x294886,0x294886,0x294886,0x294886,0xDA7287,0x53337F,0x294886,0x294886,
            0x0E978F,0x1563B9,0x8569BA,0x399969,0xBA548A,0xA96837,0x8A5731,0x513784,
            0x337C65,0x503798,0x194EAB,0xDB7191,0xD96224,0x192F58,0x168577,0x1A80B7,0x6B3362,0x826226,0x9F3C27,0x24799C};
        static readonly int[] knit={0,0,0,0,0,0,0,0,0,
            0x167D92,0x24437C,0xB95080,0xBD7221,0xDA6892,0x297D79,0x24614D,0x8049C5,
            0x226A78,0x543DA6,0x184B87,0xBB4E81,0x235759,0xBE3E33,0xAF322A,0x1273BA,0x802753,0x266548,0xC85028,0x28569D};
        static int Thread(int color,int shift,double tone)
        {
            int v=(color>>shift)&255;
            if(tone<1)return (int)(tone*v+.5);
            return (int)(v+(255-v)*Math.Min(1,(tone-1)*.46)+.5);
        }
        static void DyePixel(byte[] a,int p,int rgb,double tone,double strength)
        {
            for(int k=0;k<3;k++){
                int from=a[p+k];a[p+k]=(byte)(from+(Thread(rgb,k*8,tone)-from)*strength+.5);
            }
        }
        static double DyeOval(double x,double y,double w,double h)
        {
            double q=1-x*x/(w*w)-y*y/(h*h);
            return Math.Min(1,Math.Max(0,q*4));
        }
        // The red neck option replaces the woven collar and its hanging
        // end. Nearby white fur, paws, headphones and props share many
        // shadow colours, so colour alone cannot select the fabric.
        static double NeckDye(ClassicFit a,int x,int y)
        {
            if(a.sleep){
                if(a.cut==2)return DyeOval(x-109,y-157,30,32);
                return Math.Max(DyeOval(x-41,y-185,28,19),DyeOval(x-97,y-175,28,19));
            }
            double dx=x-a.cx,dy=y-a.cy;
            if(a.cut==5)return DyeOval(dx,dy+9,39,11);
            if(a.cut==8)return Math.Max(DyeOval(dx,dy+16,25,16),DyeOval(dx+22,dy+1,19,22));
            if(a.cut==6 || a.cut==3)return DyeOval(dx,dy+14,41,15);
            if(a.cut==2)return DyeOval(dx+.5,dy+10,48,19);
            if(a.cut==7){
                double band=DyeOval(dx+2,dy+15,34,13);
                if(a.pose==3)return band;
                return Math.Max(band,DyeOval(dx+28,dy,19,24));
            }
            double neck=DyeOval(dx+6,dy+15,45,18);
            double end=DyeOval(dx+40,dy-6,28,26);
            return Math.Max(neck,end);
        }
        ImageSource ClassicFabric(Frame pose,ClassicFit fit,int theme,bool coral)
        {
            if(theme<9 && !coral)return this[pose];
            int key=0x31000000+(theme<<11)+(pose.Row*8+pose.Column)+(coral?1024:0);
            ImageSource cached;
            if(looks.TryGetValue(key,out cached))return cached;
            var raw=ReadFabric(this[pose]);
            int cut=fit.cut,cloth=wool[theme],neck=coral?0xC93547:knit[theme],col=fit.pose;
            double tilt=Math.Tan(fit.angle*Math.PI/180);
            var mark=ClassicEmbroidery.hoods[cut==4?col:0];
            double capTilt=mark.angle*Math.PI/180,ca=Math.Cos(capTilt),sa=Math.Sin(capTilt);
            for(int y=0,p=0;y<H;y++)
            for(int x=0;x<W;x++,p+=4)
            {
                if(raw[p+3]<4)continue;
                int b=raw[p],g=raw[p+1],r=raw[p+2],lum=(r+g*2+b)>>2;
                double dy=y-fit.y-(x-fit.x)*tilt;
                bool low=fit.sleep?dy>23 || x>fit.x+39 && y>fit.y-29:dy>19;
                if(fit.side && x<fit.x-35 && y>fit.y+18)low=true;
                bool cold=b>r+12 && b>g+5 && g<136 && lum<132 && (r>4 || g<83) &&
                    (cut==0?y<192:g-r<44 || b-g>g-r);
                bool jewel=(cut!=0?!fit.sleep:fit.foundPendant) && Math.Abs(x-fit.cx)<9 && Math.Abs(y-fit.cy)<10;
                if(cut==0){
                    if(cold && (low || y>fit.y+22 || fit.sleep && y>fit.y+14) && !jewel &&
                        y>69 && (!fit.side || (pose.Row==2?x<W-32:x>32)) &&
                        ((pose.Row!=33 && pose.Row!=41) || x<56 || y<118 || x>=56 && y<128 && fit.foundPendant))
                        DyePixel(raw,p,neck,.24+lum*.012,Math.Min(1,(b-r-12)*.09));
                    continue;
                }
                if(coral && !jewel)
                {
                    double dye=NeckDye(fit,x,y);
                    double ink=cut==5?(r-g-19)*.045:Math.Min((b-r-12)*.075,(b-g-6)*.11);
                    if(ink>0 && dye>0 && (cold || cut==5 || cut==6 && b-r>36 && lum<157)){
                        DyePixel(raw,p,neck,cut==5?.16+lum*.006:.16+lum*.013,Math.Min(1,ink)*dye);
                        continue;
                    }
                }
                if(theme<9)continue;
                if(theme>=9 && cut==4)
                {
                    double xx=((x+.5-mark.x)*ca+(y+.5-mark.y)*sa)/mark.width;
                    double yy=-(x+.5-mark.x)*sa+(y+.5-mark.y)*ca;
                    double u=Math.Abs(xx);
                    // Remove both painted ears, including the outer one in
                    // profile. Feather the rim inside the new sewn shell.
                    double rim=-5+.0113*u*u;
                    if(u>50)rim=23.25+Math.Min(16,(u-50)*1.3);
                    if(u<78 && yy<rim+1 && (col!=5 || xx<54 || y<107)){
                        raw[p+3]=(byte)(raw[p+3]*Math.Max(0,(yy-rim+1)*.5));continue;
                    }
                    bool hood=u<60 && yy<16+.009*u*u;
                    bool coat=col==5 ? x>=119 && y>=103 || y>173-.53*(x-98) : low;
                    if(hood || coat && lum<144 && b-r<45 && g>r-28 && b>r-23)
                    {
                        double depth=Math.Min(1,Math.Max(0,(144-lum)/33.0));
                        double edge=hood?Math.Min(1,(16+.009*u*u-yy)/7):1;
                        if(depth>0){
                            DyePixel(raw,p,cloth,.19+lum*.011,depth*edge);
                        }else if(hood){
                            double amount=theme==22?.63:theme==20?.16:.44;
                            DyePixel(raw,p,cloth,.19+lum*.0037,amount*edge);
                        }
                        continue;
                    }
                }
                if(theme>=9 && cut==5 && r>g+16 && r>b+7 && lum>50 && (dy< -18 || low || Math.Abs(x-fit.x)>37) &&
                   !(col==3 && (Math.Abs(x-fit.x)<24 || y>169 && x>=66 && x<=133)) &&
                   !(col==4 && (Math.Abs(x-fit.x)>25 && y>=109 && y<140 || x>126 && x<156 && y>=104 && y<111))){
                    DyePixel(raw,p,cloth,.13+lum*.0062,Math.Min(1,(r-g-15)*.037));continue;
                }
                if(theme>=9 && cut==3 && lum<113 && (y<fit.y-32 || low) && b>r-16 && Math.Abs(r-g)<24){
                    DyePixel(raw,p,cloth,.2+lum*.015,Math.Min(1,(113-lum)*.045));continue;
                }
                if(cut==8 && (theme==25 || theme==28) && col<5 &&
                    y<fit.hy-9 && Math.Abs(x-fit.hx)<23){
                    // The replacement diadem sits on the painted metal band.
                    // Keep the ears outside the old crystal's silhouette.
                    raw[p+3]=0;continue;
                }
                if(theme>=9 && cut==8 && ((low && Math.Abs(x-fit.cx)>17 && Math.Abs(x-fit.cx)<45) || y<fit.hy+2) && b>r+23 && g>r+11 && b>g+18){
                    DyePixel(raw,p,cloth,.11+lum*.009,.90);continue;
                }
                if(theme>=9 && cut==1 && y<fit.y-24 && b>r+34 && g>r+19 && x>fit.hx-39 && x<fit.hx+39)
                {
                    DyePixel(raw,p,cloth,.2+lum*.007,.73);continue;
                }
                if(theme>=9 && cut==6 && (dy< -14 || low || Math.Abs(x-fit.x)>42) && b>g+15 && b>r+12 && g<134){
                    DyePixel(raw,p,cloth,.11+lum*.012,.94);continue;
                }
                if(cold && (low || fit.sleep && y>fit.y+15) && !jewel){
                    int tone=cut==2 && Math.Abs(x-fit.cx)>16?cloth:knit[theme];
                    double limit=cut==7?1:cut==2?DyeOval(x-fit.cx+3,y-fit.cy,58,42):NeckDye(fit,x,y);
                    DyePixel(raw,p,tone,.16+lum*.013,limit*Math.Min(1,(b-r-12)*.09));
                }
            }
            var pic=BitmapSource.Create(W,H,96,96,PixelFormats.Bgra32,null,raw,W*4);
            pic.Freeze();return KeepClassic(key,pic);
        }
    }
}
