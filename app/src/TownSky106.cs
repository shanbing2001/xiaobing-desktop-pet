using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // Time and geometry are in scene space. The same layers are included
    // in a panorama, without a second dispatcher, timer or persistent state.
    internal static partial class TownCamp106
    {
        static double S(double a){return Town95.Smooth(a);}
        static double Pulse(double u,double a,double b){return S((u-a)/(b-a));}
        static double Span(double q){return S(q*6)*S((1-q)*4);}
        static Color ColorOf(uint c){return Color.FromArgb((byte)(c>>24),(byte)(c>>16),(byte)(c>>8),(byte)c);}
        static Brush Solid(uint c){
            var b=new SolidColorBrush(ColorOf(c));b.Freeze();return b;
        }
        static Pen PenOf(uint c,double w){
            var p=new Pen(Solid(c),w){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            p.Freeze();return p;
        }
        static Brush Silk(uint a,uint b,uint c,double angle){
            var g=new LinearGradientBrush(ColorOf(a),ColorOf(c),angle);
            g.GradientStops.Add(new GradientStop(ColorOf(b),.53));g.Freeze();return g;
        }
        static Brush Glow(uint a,uint b){
            var g=new RadialGradientBrush(ColorOf(a),ColorOf(b&0x00ffffff));
            g.GradientStops.Add(new GradientStop(ColorOf(b),.32));g.Freeze();return g;
        }
        static Geometry G(string s){var g=Geometry.Parse(s);g.Freeze();return g;}
        static void Line(DrawingContext d,Pen p,double x,double y,double xx,double yy){
            d.DrawLine(p,new Point(x,y),new Point(xx,yy));
        }
        static void O(DrawingContext d,Brush b,double x,double y,double w,double h){
            d.DrawEllipse(b,null,new Point(x,y),w,h);
        }
        static readonly Brush snow=Solid(0xFFFFFCF1),honey=Solid(0xFFFFDB8C),
            mist=Solid(0xFFD5EEFF),lemon=Solid(0xFFFFF3BF),
            glowGold=Glow(0xFFFFF7B7,0xA3FF9628),glowIce=Glow(0xFFD5FCFF,0x84339BFF),
            glowRose=Glow(0xFFF6E2FF,0x83FF83D0),
            upper=Silk(0xC6080F37,0x79091743,0x000D1A46,90),
            sunset=Glow(0x5A8B79ED,0x345142BF),reflection=Glow(0x967ADEFF,0x4C768CDA);
        static readonly Pen goldThread=PenOf(0x99FFDB90,1.03),paleLine=PenOf(0xAAAAE7FF,.9),
            faint=PenOf(0x6BD8F1FF,.7);
        static readonly Geometry twinkle=G("M0,-1 Q.035,-.1 .72,0 Q.05,.055 0,1 Q-.065,.075 -.72,0 Q-.07,-.075 0,-1Z"),
            streak=G("M0,-1 Q.41,-.37 1,0 Q.38,.48 0,1 Q-.027,0 0,-1Z"),
            streamer=G("M0,0 Q.05,-1 .23,-.68 Q.59,-.11 1,0 Q.58,.19 .2,.7 Q.026,1 0,0Z");
        static Brush Trail(uint a,uint b){
            var g=new LinearGradientBrush(ColorOf(a),ColorOf(b&0xffffff),0);
            g.GradientStops.Add(new GradientStop(ColorOf(b),.35));g.Freeze();return g;
        }
        static readonly Brush[] tails={Trail(0xFFFFFFFF,0xCEFBB368),Trail(0xFFFFFFFF,0xB596DAFF),
            Trail(0xFFFFFFFF,0xD9FFADCE)};
        static readonly Brush[] plumes={Trail(0xABFFE3A3,0x42FFA143),Trail(0xA1B3EFFF,0x4C5583FF),
            Trail(0xACFFD7F4,0x49DF6BF3)};
        static void Star(DrawingContext d,double x,double y,double r,int tone){
            if(r<.05)return;
            O(d,tone==0?glowGold:tone==1?glowIce:glowRose,x,y,r*2.8,r*2.8);
            d.PushTransform(new TranslateTransform(x,y));
            d.PushTransform(new ScaleTransform(r,r));
            d.DrawGeometry(snow,null,twinkle);d.Pop();d.Pop();
        }
        // Large, short, distant and grazing tracks. Each star fades before
        // the ridge, instead of wrapping from the far edge into the trees.
        static readonly double[,] tracks={
            {0.02,1.18,402,5,198,78,1.08,1},{.34,.85,268,8,121,51,.52,0},
            {.91,1.09,480,9,159,64,.79,2},{1.51,1.63,427,-4,244,87,1.35,0},
            {1.72,.97,327,7,133,49,.61,1},{2.19,.89,491,4,130,46,.54,1},
            {2.51,1.21,280,13,126,59,.82,2},{2.84,1.49,457,3,196,74,1.19,1},
            {3.12,1.24,350,2,154,61,.83,0},{3.81,1.11,406,5,147,59,.62,2},
            {4.18,1.46,377,-4,226,84,1.02,0},{4.61,.96,446,7,151,54,.68,1},
            {5.0,1.2,294,6,142,53,.66,1},{5.48,1.37,470,5,211,75,1.2,0},
            {5.84,1.08,348,-6,159,63,.85,2},{6.21,.98,265,6,139,61,.55,1},
            {6.58,1.45,413,-3,208,74,1.14,1},{7.1,1.01,476,5,125,50,.58,0}};
        // Weight the gaze by the brightness of each visible trail, with a
        // small lead so that the eyes follow the falling star through a pass.
        internal static double Look(double u){
            double sum=0,weight=.29;
            for(int i=0;i<tracks.GetLength(0);i++){
                double q=(u+.08-tracks[i,0])/tracks[i,1];
                if(q<=0 || q>=1)continue;
                double p=q*(.81+.19*q);
                double w=Span(q)*tracks[i,6]*tracks[i,6];
                weight+=w;sum+=(tracks[i,2]-tracks[i,4]*p-270)*w;
            }
            return Desktop.Clamp(sum/(weight*129),-.9,.9);
        }
        static void Shower(DrawingContext d,double u,bool calm){
            for(int i=0;i<tracks.GetLength(0);i++){
                double q=(u-tracks[i,0])/tracks[i,1];
                double r=tracks[i,6];
                if(q<=0 || q>=1 || calm && r<.85)continue;
                double p=q*(.81+.19*q),vx=tracks[i,4],vy=tracks[i,5];
                double x=tracks[i,2]-vx*p,y=tracks[i,3]+vy*p;
                double brightness=Span(q)*(calm?.62:1);
                double len=(.37+.07*r)*Math.Sqrt(vx*vx+vy*vy)*S(q*3.4);
                int color=(int)tracks[i,7];
                d.PushOpacity(brightness);
                d.PushTransform(new TranslateTransform(x,y));
                d.PushTransform(new RotateTransform(-180*Math.Atan2(vy,vx)/Math.PI));
                d.PushTransform(new ScaleTransform(len,r));
                d.PushOpacity(.35);
                d.PushTransform(new ScaleTransform(1,6.3));d.DrawGeometry(plumes[color],null,streamer);d.Pop();d.Pop();
                d.PushTransform(new ScaleTransform(1,2.3));d.DrawGeometry(plumes[color],null,streamer);d.Pop();
                d.DrawGeometry(tails[color],null,streak);
                d.Pop();
                if(!calm)for(int j=0;j<10;j++){
                    double w=(j*.313+q*1.6)%1;
                    d.PushOpacity((1-w)*.84);
                    double yy=4.1*w*Math.Sin(j*1.71+i);
                    O(d,color==0?lemon:mist,w*len*.78,yy,.89*(1-w*.65),.65*(1-w*.5));d.Pop();
                }
                d.Pop();d.Pop();
                Star(d,x,y,(4.72+1.23*Math.Sin(q*8))*r,color);
                O(d,snow,x,y,1.38*r,1.38*r);
                if(x>207 && x<351 && r>=.85){
                    O(d,reflection,x,129,28*r,5);
                    for(int j=0;j<3;j++){
                        double shift=Math.Sin(8*q+2*j)*3;
                        Line(d,j==1?goldThread:faint,x-5+shift,126+j*3,x+5+shift,126+j*3);
                    }
                }
                d.Pop();
            }
        }
        // A little fox in the stars for the stargazing button.
        static readonly Point[] atlas={
            new Point(210,22),new Point(246,44),new Point(271,40),new Point(298,44),new Point(332,22),
            new Point(323,66),new Point(304,85),new Point(271,95),new Point(239,85),new Point(218,66),new Point(210,22),
            new Point(247,65),new Point(297,65),new Point(271,80)};
        static void Chart(DrawingContext d,double u,bool calm){
            O(d,sunset,271,64,122,77);
            for(int j=0;j<atlas.Length;j++){
                double k=Pulse(u,.16+j*.20,.48+j*.20);if(k<=0)break;
                Point p=atlas[j];
                if(j>0 && j<=10){
                    Point a=atlas[j-1],end=a+(p-a)*k;d.DrawLine(paleLine,a,end);
                    if(k<1)Star(d,end.X,end.Y,2.7,0);
                }
                if(j!=10)Star(d,p.X,p.Y,k*((j>10?5.1:3.7)+(calm?0:.65*Math.Sin(4*u+j))),j>10?0:1);
            }
        }
        internal static void Wish(DrawingContext d,Point at,double age,double fade,bool calm){
            if(age<0 || fade<=0)return;
            double t=S(age/1.38),tx=Desktop.Clamp(271+(at.X-270)*.28,206,343);
            double x=at.X+(tx-at.X)*t+Math.Sin(Math.PI*t)*(calm?0:at.X>265?-26:26);
            double y=at.Y+(42-at.Y)*t-18*Math.Sin(Math.PI*t);
            d.PushOpacity(fade);
            if(age<.66){
                double r=S(age/.66);d.PushOpacity(1-r);
                d.DrawEllipse(null,paleLine,at,3+r*24,3+r*24);d.Pop();
            }
            for(int i=1;i<=11;i++){
                double q=S((age-i*.036)/1.38),k=Math.Sin(Math.PI*q);
                double px=at.X+(tx-at.X)*q+k*(calm?0:at.X>265?-26:26);
                double py=at.Y+(42-at.Y)*q-18*k;
                double rr=(1-i*.075)*k;
                O(d,glowGold,px,py,6*rr,6*rr);O(d,snow,px,py,1.8*rr,1.8*rr);
            }
            Star(d,x,y,6.1+4*Math.Sin(Math.PI*t)+.65*Math.Sin(age*4),0);
            if(!calm && age>1.18 && age<2.6){
                double k=(age-1.18)/1.42;d.PushOpacity(Span(k));
                for(int j=0;j<11;j++){
                    double a=j*2*Math.PI/11,w=8+32*(1-(1-k)*(1-k))*(.93+.16*Math.Sin(j*7));
                    Star(d,tx+w*Math.Cos(a),42+.72*w*Math.Sin(a),2.3*(1-k)+.65,j%3);
                }
                d.Pop();
            }
            d.Pop();
        }
    }
}
