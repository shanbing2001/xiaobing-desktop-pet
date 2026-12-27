using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // Rebuild portraits only from the recorded look, including older saves.
        // Opening a diary or changing today's outfit must never rewrite the photo.
        internal ImageSource DayLook(DayPage p)
        {
            return ClassicLook(new Frame(p.Row,p.Column),p.PortraitTheme,p.PortraitStyle&1023,
                p.Wear&255,p.PortraitSeason,p.InBed,p.MoonBed);
        }
        internal ImageSource DressedAction(Frame source,int suit,int style,bool bed,bool moon)
        {
            return ClassicLook(source,suit,style,0,0,bed,moon);
        }

        // Centres of the eyes in the six dressed poses, measured in the source artwork.
        static readonly int[,] EyeX={
            {82,117,86,81,91,75},{81,117,87,85,90,76},{88,116,86,89,90,69},{87,114,86,88,90,72},
            {86,112,87,89,90,74},{90,120,91,91,91,77},{91,115,93,91,92,76},{86,113,87,89,89,74}};
        static readonly int[,] EyeY={
            {90,85,94,88,84,154},{92,87,103,89,89,147},{103,95,105,96,95,154},{96,94,102,95,91,153},
            {98,93,106,96,94,150},{102,97,111,102,100,160},{93,90,103,98,93,155},{99,90,105,99,95,155}};
        static void Anchor(Frame f,out double x,out double y,out double degrees,out double size)
        {
            int r=f.Row,c=f.Column;
            size=1;
            if(r>=99){
                x=EyeX[r-99,c];y=EyeY[r-99,c];
                degrees=c==1?-12:c==2?-19:c==5?-22:-7;
                if(c==1 || c==5)size=.79;
                return;
            }
            if(r==9 || r==10){
                int a=(r-9)*8+c;x=X[a];y=Y[a];degrees=Tilt[a];size=Span[a]/71.0;return;
            }
            var row=crowns[r];int j=row.Length==3?0:3*c;
            degrees=row[j+2];
            if(r==1 || r==2 || r==22 && c>0 || r==24 || r==47 || r==71 || r==87 || r==85 || r==98 && c<3)size=.73;
            x=2*row[j];y=2*row[j+1]+40*size;
            if(r==1 || r==87)x+=19;
            if(r==87)y+=7;
            if(r==2)x-=18;
            if(r==22 && c>1)x+=15;
            if(r==12){x=93;y=81;}
            if(r==13 && c>=3){x=77;y=137;}
            if(r==13 && c>=3 || r==16 && c>=3 || r==60 || r==61 || r==90 || r==96 && c>=3)size=.80;
        }
    }

    internal sealed partial class PetView
    {
        readonly RotateTransform response=new RotateTransform();
        readonly TranslateTransform hop=new TranslateTransform();
        long lastResponse;
        internal bool jumpTrack102;
        internal double jumpHeight102,jumpTilt102;
        internal void SuitMotion(Companion b,Frame f,long now,bool nativeWalk=false)
        {
            double dt=Desktop.Clamp(now-lastResponse,0,90);
            lastResponse=now;
            // Native contact and lift already belong to the native gait.
            // The repeated source columns run on a different clock.
            if(b.D8.Theme==0 || !b.Book.Seven.Motion || nativeWalk){
                response.Angle=hop.X=hop.Y=0;return;
            }
            double a,x,y;
            if(b.TouchEnabled102 && f.Row==88){
                // Trip turns can run backwards. Follow the painted pose,
                // independent of the age of the interrupted desktop action.
                a=f.Column==1?-2.1:f.Column==4?2.1:0;
                x=Math.Sin(a*Math.PI/180)*78;y=0;
            }else SuitOffset(f,Math.Max(0,b.Age(now)),now,b.Action==Move.Land,out a,out x,out y);
            if(b.TouchEnabled102 && f.Row==4 && b.Action!=Move.Land && jumpTrack102){
                a=jumpTilt102;y=jumpHeight102;
            }
            double k=b.Book.Link.Soft?1-Math.Exp(-dt/53.0):1;
            response.Angle=Ease(response.Angle,a,k);
            hop.X=Ease(hop.X,x*Scale,k);hop.Y=Ease(hop.Y,y*Scale,k);
        }
        internal static void SuitOffset(Frame f,double age,long now,bool landing,out double a,out double x,out double y)
        {
            a=x=y=0;
            double wave=Math.Sin(age*.009);
            int r=f.Row,c=f.Column;
            switch(r)
            {
                case 1:case 2:case 87:
                    // Legacy previews have only the original painted columns.
                    double step=c*(r==87?Math.PI/3:Math.PI/4);
                    a=(r==2?-1:1)*Math.Sin(step)*.68;y=-.58*Math.Pow(Math.Sin(step),2);break;
                case 3:a=-5+6*wave;y=-3*(1-Math.Cos(age*.012));break;
                case 4:
                    if(!landing){
                        double q=Desktop.Clamp((age-68)/446,0,1);
                        y=-32*4*q*(1-q);a=7*Math.Sin(Math.PI*q*2);
                    }break;
                case 9:case 10:
                    double gaze=((r-9)*8+c)*Math.PI/8;
                    a=3.2*Math.Sin(gaze);x=2.6*Math.Sin(gaze);y=-2*Math.Cos(gaze);break;
                case 11:case 65:case 79:case 83:case 84:
                    a=-4+wave*3;y=2*wave;break;
                case 15:case 66:a=5*wave;y=-3*Math.Abs(wave);break;
                case 22:case 85:a=8*Math.Sin(age*.015);y=-6*Math.Abs(wave);break;
                case 23:case 77:a=5*Math.Sin(age*.013);x=-4*Math.Sin(age*.013);break;
                case 25:a=c==0 || c==4?-8:c==1 || c==5?8:0;break;
                case 42:case 67:case 86:a=-5+wave*2;y=c<3?wave*3:-4;break;
                case 64:case 88:a=11*wave;x=-4*wave;break;
                case 75:case 93:case 97:a=3*wave;y=-4*(1-Math.Cos(age*.005));break;
                case 82:a=(c-2.5)*4;x=(c-2.5)*2.3;break;
                case 56:case 73:a=3*wave;y=-10*Math.Abs(wave);break;
                case 12:case 19:case 20:case 21:case 57:case 58:
                    a=2.2*Math.Sin(age*.012);y=2.6*Math.Sin(age*.015);break;
                case 32:case 33:case 89:case 92:case 94:a=-3+wave*2;break;
            }
            // Keep the paws grounded when the upper body leans into a gesture.
            if(r!=4 && r!=22 && r!=64 && r!=88) {
                a*=.74;
                x+=Math.Sin(a*Math.PI/180)*78;
            }
        }
    }
}
