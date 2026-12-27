using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // Atlas coordinates, not action names. A sequence can include a
        // neutral stance, one raised paw and a two-paw hold in that order.
        // Only these cells contain painted copies of the resting forelegs.
        static int HindCentre(Frame f)
        {
            int c=f.Column;
            switch(f.Row){
                case 12:return c<5?90:0;
                case 17:return c>=2?94:0;
                case 18:return c==0?0:c>=4?89:94;
                case 19:return c==0?91:93;
                case 21:return 92;
                case 23:return c==4?92:0;
                case 33:return c==5?94:95;
                case 37:return c==0?0:c==3?98:93;
                case 40:return c<3?92:0;
                case 41:return c==4?92:94;
                case 46:return c>=2 && c<=4?95:91;
                case 54:return c<5?93:0;
                case 59:return 92;
                case 68:return c==0?90:0;
                case 69:return 92;
                case 70:return c==1?97:93;
                case 74:return 93;
                case 91:return c==0 || c==3?94:0;
                case 93:return c==0?0:c==4?95:93;
                case 94:return c==0?0:95;
                default:return 0;
            }
        }

        // Follow the lower contour of the item in the foreground. The
        // returned scanline is the last protected pixel in this column.
        static int ChestEdge(Frame f,int x,int centre)
        {
            int c=f.Column,dx=Math.Abs(x-centre);
            switch(f.Row){
                case 18:if(c==1)return Math.Max(163,175-dx*2/3);break;
                case 23:return Math.Max(163,168+(x-94)*3/5);
                case 33:return c==5?Math.Max(163,168-dx/3):Math.Max(167,181-dx*2/5);
                case 41:
                    if(c==4)return Math.Max(172,185-dx*2/5);
                    if(c==5)return Math.Max(161,173+(x-97)/5);
                    break;
                case 46:
                    if(c==3 || c==4)return x<95?179:Math.Max(156,179-(x-95)*2);
                    if(c==2)return Math.Max(157,177-Math.Abs(x-82)/2);
                    return dx<24?179:173;
                case 59:return Math.Max(171,178-Math.Max(0,dx-13)/2);
                case 70:return Math.Max(166,181-Math.Abs(x-(c==1?100:93))*2);
                case 94:if(c<=2)return dx<26?182:176;break;
            }
            return Math.Max(155,164-dx/2);
        }

        // When one paw turns the page or writes, release its old grip on
        // the same side of the book. Continue the cover along its sloping
        // edge and expose the white flank behind the vacated grip.
        static void ReleaseBook(Frame f,byte[] pixels,byte[] legs)
        {
            bool right=f.Column==2;
            int sign=right?1:-1,top=right?149:f.Column==3?150:152;
            for(int y=top;y<181;y++)for(int d=18;d<=45;d++){
                int x=95+sign*d,k=(y*W+x)*4;
                int w=Math.Min(24,Math.Min(Math.Min(d-17,46-d)*7,Math.Min(y-top+1,181-y)*7));
                if(d>37)w=Math.Min(w,Math.Max(0,42-d)*5);
                if(w==0)continue;
                double edge=right?33.6-.06*(y-148):36.5-.065*(y-150);
                double baseY=(right?181.5:182.5)-.436*d;
                double cover=Math.Max(0,Math.Min(1,.5+.75*Math.Min(edge-d,baseY-y)));
                int spine=((y+(d-17)*2/5)*W+95+sign*17)*4;
                int fur=((162+(y-top)/2)*W+91+Math.Min(28,d-6))*4;
                for(int n=0;n<3;n++){
                    double tone=legs[fur+n]-Math.Max(0,18-3*Math.Abs(y-baseY))-Math.Max(0,12-2*Math.Abs(d-edge));
                    double colour=cover*pixels[spine+n]+(1-cover)*tone;
                    pixels[k+n]=(byte)((pixels[k+n]*(24-w)+colour*w+12)/24);
                }
            }
        }

        BitmapSource SeatedPaws(Frame f,BitmapSource original,int centre)
        {
            // The fox already has a clean seated hind pair in the face-wash
            // sequence. It lives in the always resident sheet. Copy only
            // the fur inside the hips and the ground contact, once per cell.
            var pixels=(byte[])ReadFabric(original).Clone();
            var legs=ReadFabric(this[new Frame(6,3)]);
            if(f.Row==33 && f.Column>=2 && f.Column<=4)ReleaseBook(f,pixels,legs);
            for(int x=centre-46;x<=centre+43;x++){
                int dx=Math.Abs(x-centre);
                int top=ChestEdge(f,x,centre);
                for(int y=top+1;y<=202;y++){
                    int side=Math.Min(x<centre?46:43,29+Math.Max(0,y-168))-dx;
                    int w=Math.Min(24,Math.Min((y-top)*3,side*(y>=182?5:3)));
                    if(w<=0)continue;
                    int k=(y*W+x)*4,q=(y*W+x-centre+91)*4;
                    // Keep the scarf, pendant and narrow props that extend
                    // down into the fur, including the watering-can spout.
                    int b=pixels[k],g=pixels[k+1],r=pixels[k+2];
                    if(y<182 && (b-r>38 || r-b>26 || g-r>23 || g-b>18))continue;
                    if(f.Row==46 && x<80 && r-b>26)continue;
                    // Outside the toe, the left hip has uninterrupted fur.
                    // Use that edge on both sides so no second tail is copied.
                    if(x>centre+26){
                        int mirror=Math.Min(12,Math.Min((dx-26)*2,Math.Max(0,y-175)));
                        if(mirror>0){
                            int left=(y*W+91-dx)*4;
                            for(int n=0;n<4;n++)
                                legs[q+n]=(byte)(((12-mirror)*legs[q+n]+mirror*legs[left+n]+6)/12);
                        }
                        if(dx>30 && y>=182 && b-r>42)continue;
                    }
                    if(dx>=31 && y>=193 && pixels[k+3]<legs[q+3])legs[q+3]=pixels[k+3];
                    int a=(24-w)*pixels[k+3],p=w*legs[q+3],sum=a+p;
                    if(sum>0)for(int n=0;n<3;n++)
                        pixels[k+n]=(byte)((pixels[k+n]*a+legs[q+n]*p+sum/2)/sum);
                    pixels[k+3]=(byte)((sum+12)/24);
                }
            }
            var result=BitmapSource.Create(W,H,96,96,PixelFormats.Bgra32,null,pixels,W*4);
            result.Freeze();
            return result;
        }
    }
}
