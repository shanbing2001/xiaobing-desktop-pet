using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // Lens centres in the 16 original gaze cels. The outer eye narrows
        // noticeably at the two profiles. Use a single lens on true side cels.
        static readonly int[,] gaze108={
            {69,72,106,70},{79,75,114,70},{94,79,125,71},{101,81,128,74},
            {106,87,130,83},{97,103,124,96},{88,113,120,107},{83,119,114,115},
            {72,119,103,118},{64,117,95,115},{56,114,86,112},{44,106,71,104},
            {36,99,61,96},{40,90,67,85},{47,78,74,75},{52,76,87,74}};
        // First and second eye, pendant ring, and crown in the landing strip.
        static readonly int[,] brake108={
            {159,118,159,118,159,159,131,88},{123,121,148,116,138,158,116,91},
            {83,120,111,112,105,157,85,86},{71,105,96,96,99,138,73,75},
            {70,112,101,106,89,150,80,79},{70,114,102,108,89,149,80,78}};
        static Brush Gradient108(string high,string mid,string low){
            var b=new LinearGradientBrush((Color)ColorConverter.ConvertFromString(high),
                (Color)ColorConverter.ConvertFromString(low),80);
            b.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(mid),.57));
            b.Freeze();return b;
        }
        static Pen Line108(Brush b,double width){
            var p=new Pen(b,width){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
            p.Freeze();return p;
        }
        static readonly Brush[] metal108={
            Gradient108("#4B3532","#8E6850","#4F322C"),Gradient108("#703A27","#B7734D","#63352B"),
            Gradient108("#17518F","#469CC4","#183669"),Gradient108("#92602D","#F5C863","#A66828")};
        static readonly Brush glass108=Gradient108("#30A6E5FF","#05F8FFFF","#138CCBFD");
        static readonly Pen flash108=Line108(PlayArt.Ink("#D5FFFFFF"),1.08),
            cast108=Line108(PlayArt.Ink("#38121F44"),2.3),
            hinge108=Line108(PlayArt.Ink("#D5FFE8A2"),1.1);
        static LensPair110 Lenses110(Frame f,ClassicFit a,bool classic){
            double x=a.x,y=a.y,roll=a.angle,span=a.span*(a.cut==0 && !a.side?a.scale:1);
            int r=f.Row,c=f.Column;
            bool gaze=r==9 || r==10;
            bool single=r==87 || r==98 && c==0 || r==88 && (c==0 || c==5);
            bool narrow=a.side || gaze && (c>0 && c<7) || r==47 || r==71 || r==98 && c<=3 || r==88 && (c==1 || c==4);
            int view=r==2 || r==10 || r==88 && c<=1?-1:1;
            if(a.cut!=0)a.LensFit(out x,out y,out roll,out span);
            if(gaze){
                int i=(r-9)*8+c;
                double dx=gaze108[i,2]-gaze108[i,0],dy=gaze108[i,3]-gaze108[i,1];
                span=.5*Math.Sqrt(dx*dx+dy*dy);roll=Math.Atan2(dy,dx)*180/Math.PI;
                x=gaze108[i,0]+dx*.5;y=gaze108[i,1]+dy*.5;
            }
            if(single){
                x=r==88?(c==0?44:143):r==98?158:c==3?153:154;
                y=r==88?86:r==98?119:c==3?101:97;
                roll=0;
            }
            if(r==98 && !single){
                double dx=brake108[c,2]-brake108[c,0],dy=brake108[c,3]-brake108[c,1];
                x=brake108[c,0]+dx*.5;y=brake108[c,1]+dy*.5;
                span=Math.Sqrt(dx*dx+dy*dy)*.5;roll=Math.Atan2(dy,dx)*180/Math.PI;
            }
            if(r==47){x=c==0?108:109;y=85;span=13;roll=-25;}
            if(r==88 && !single){
                x=c==1?64:c==2?78:c==3?86:97;
                y=c==1?87:c==2?85:c==3?87:86;
                roll=c==1?-8:c==2?-9:c==3?-3:2;span=c==2 || c==3?18:16;
            }
            if(r==1 || r==2){span=13.5;roll=view*-14;}
            if(r==71){x=112;y=c==0?71:72;span=13;roll=-21;}
            double gap=classic?1.55:1.88;
            double near=Math.Min(classic?15.5:15.9,span-gap);
            double far=narrow?Math.Max(6,near-(gaze && c==4?3.9:gaze || r==1 || r==2?2.7:1.85)):near;
            near=Math.Max(7,near);far=Math.Max(6,far);
            return new LensPair110{X=x,Y=y,Roll=roll,Span=span,Near=near,Far=far,View=view,
                Single=single,Narrow=narrow,Gaze=gaze,Classic=classic};
        }
        struct LensPair110{
            internal double X,Y,Roll,Span,Near,Far;
            internal int View;
            internal bool Single,Narrow,Gaze,Classic;
            internal TouchShape110 Lens(Frame f,ClassicFit a,int i){
                int r=f.Row,c=f.Column;
                bool narrow=Narrow,single=Single,classic=Classic,gaze=Gaze;
                int view=View;double span=Span,near=Near,far=Far;
                bool inner=narrow && i==view;
                double xx=single?0:i*span;
                double w=single?10.3:inner?far:near;
                double h=single?11.7:narrow?(inner?10.5:11.9):Math.Min(13.45,w+.8);
                if(a.cut==0 && !single && !gaze)h=Math.Min(h,Math.Max(9.4,a.scale*13.25));
                if(gaze && (r==9 && c>4 || r==10 && c<4))h=9.9;
                if(classic && !narrow)h=Math.Min(14.6,w*.95);
                return new TouchShape110(xx,0,w,h,0);
            }
        }
        static void Frames108(DrawingContext d,Frame f,ClassicFit a,int spec,bool classic){
            var layout=Lenses110(f,a,classic);
            int kind=classic?0:spec,view=layout.View;
            bool narrow=layout.Narrow,single=layout.Single;
            double span=layout.Span,near=layout.Near,far=layout.Far;
            Pen rim=Line108(metal108[kind],a.cut==7?1.32:classic?1.64:1.88);
            d.PushTransform(new TranslateTransform(layout.X,layout.Y));d.PushTransform(new RotateTransform(layout.Roll));
            for(int i=-1;i<=1;i+=2){
                var lens=layout.Lens(f,a,i);
                bool inner=narrow && i==view;
                double xx=lens.X,w=lens.Rx,h=lens.Ry;
                if(single || !inner){
                    int side=single?-view:i;
                    double len=single?17:narrow?10:5.75;
                    d.DrawLine(rim,new Point(xx+side*(w-.5),-2),new Point(xx+side*(w+len),-4.3));
                    d.DrawLine(hinge108,new Point(xx+side*w,-2.1),new Point(xx+side*(w+2),-2.6));
                }
                d.DrawEllipse(null,cast108,new Point(xx,.86),w,h);
                d.DrawEllipse(glass108,rim,new Point(xx,0),w,h);
                d.DrawLine(flash108,new Point(xx-.65*w,-.49*h),new Point(xx-.40*w,-.74*h));
                if(single)break;
            }
            if(!single){
                double l=span-(view==1?near:far),rr=span-(view==1?far:near);
                d.DrawLine(rim,new Point(-l-.35,-1.4),new Point(0,-2.7));
                d.DrawLine(rim,new Point(0,-2.7),new Point(rr+.35,-1.4));
            }
            d.Pop();d.Pop();
        }
        static TouchShape110 CrownShape110(Frame f,ClassicFit a,int theme,int hat,int wear,out int item,out bool pin){
            pin=false;item=(wear&2)!=0?1:(wear&1)!=0?0:(wear&64)!=0?6:(wear&32)!=0?5:-1;
            if(item<0 && hat==0)return new TouchShape110();
            bool bare=ClassicHat(theme),cap=item==1 || item<0;
            double scale=a.scale,roll=a.angle*.68+a.tilt;
            double x=a.hx,y=a.hy;
            int r=f.Row,c=f.Column;
            bool profile=r==87 || r==98 && c==0 || r==88 && (c==0 || c==5);
            bool small=!bare;
            if(a.cut==0){
                if(r==88){
                    x=c==0?58:c==1?57:c==2?75:c==3?85:c==4?87:113;
                    y=46;scale=profile?.77:.93;
                }
                if(r==47){x=c==0 || c==5?82:89;y=c==3?31:51;}
                if(r==98){x=brake108[c,6];y=brake108[c,7];scale=.83;}
                if(r==87){x=127;y=c==3?61:55;}
                if(r==1 || r==2){x=r==1?128:64;y+=3;}
            }
            if(!cap || small){
                // On hats, hoods and visors the extra is a lapel-sized pin
                // anchored at the side seam. Never stack two full crowns.
                int side=small?-1:item==5?1:-1;
                if(theme==18 || theme==26 || theme==10 || theme==17)side=1;
                if(theme==13)side=-1;
                if(a.side || profile || r==9 || r==10 || r==88)side=(r==2 || r==10 || r==88 && c<=1)?1:-1;
                double shift=(small?34:29)*scale;
                if(a.cut==3){shift=27*scale;y+=7;}
                if(a.cut==4)y+=5;
                if(a.cut==6)y+=3;
                if(a.cut==7){shift=38*scale;y+=2;}
                if(a.cut==8)y+=3;
                if(a.cut==1 && (theme==1 || theme==9 || theme==27))y+=2;
                if(a.side)shift-=5;
                // Keep the satellite, coffee bean and stitched animal eyes visible.
                if(theme==16){side=1;shift=a.side?21:32;y+=3;}
                if(theme==15){side=1;shift=a.side?17:26;y+=2;}
                if(a.cut==4 && theme!=4)shift+=5;
                x+=shift*side;
                y+=Math.Sin(roll*Math.PI/180)*shift*side;
                roll+=side*8;
                if(r==9 || r==10)y=Math.Min(y,(r==9?gaze108[c,1]:gaze108[8+c,1])-24);
                if(a.cut!=0)y=Math.Min(y,a.y-25);
                double w=(item==1?37:item==0?40:38)*scale;
                if(!cap && small)w*=.80;
                if(a.cut==3 || a.cut==6)w*=.84;
                double h=w*(item==6?.87:item==5?.63:item==1?.68:.76);
                x=Desktop.Clamp(x,7+.59*w,185-.59*w);y=Desktop.Clamp(y,5+h*.66,199-h*.64);
                pin=true;return new TouchShape110(x,y,w*.5,h*.5,roll);
            }else{
                double w=(item==1?65:70)*scale,h=w*.70;
                double cy=y-(item==1?8:7)*scale;
                if(a.cut==1)cy-=6;
                if(a.cut==5)cy-=4;
                x=Desktop.Clamp(x,5+.56*w,187-.56*w);
                double rad=roll*Math.PI/180;
                double limit=Math.Abs(.5*h*Math.Cos(rad))+Math.Abs(.5*w*Math.Sin(rad));
                cy=Math.Max(limit+(a.cut>0?7:3),cy);
                return new TouchShape110(x,cy,w*.5,h*.5,roll);
            }
        }
        void Crown108(DrawingContext d,Frame f,ClassicFit a,int theme,int hat,int wear){
            int item;bool pin;
            var cap=CrownShape110(f,a,theme,hat,wear,out item,out pin);
            if(cap.Rx<=0)return;
            double w=cap.Rx*2,h=cap.Ry*2;
            At108(d,cap.X,cap.Y,cap.Roll);
            if(item>=0)Pin(d,item,0,0,w,h,pin?0:-5);
            else d.DrawImage(Trim(hat),new Rect(-w*.5,-h*(pin?.41:.50),w,h));
            d.Pop();d.Pop();
        }
        static void At108(DrawingContext d,double x,double y,double roll){
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new RotateTransform(roll));
        }
    }
}
