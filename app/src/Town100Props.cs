using System;
using System.Windows;
using System.Windows.Media;
namespace Xiaobing
{
    internal static partial class TownProps
    {
        static readonly Geometry sparkle100=Shape("M0,-1 L.29,-.36 .96,-.29 .49,.14 .57,.83 0,.52 -.57,.83 -.49,.14 -.96,-.29 -.29,-.36 Z"),
            lip100=Shape("M-25,0 Q-12,-20 2,-15 Q24,-17 25,-1 L23,7 Q13,19 0,18 Q-19,17 -25,0Z"),
            petal100=Shape("M0,6 Q-11,-1 -3,-6 L0,-4 3,-6 Q9,-1 0,6Z"),
            crescent100=Shape("M9,-29 C-25,-33 -35,3 -14,22 Q7,38 27,12 Q7,19 -1,4 Q-10,-15 9,-29Z");
        static readonly Pen stage100=Stroke(Paint(0x254365),6),arc100=Stroke(Paint(0x72B4CE),10);
        internal static void Bright100(DrawingContext d,double x,double y,double size)
        {
            d.PushTransform(new TranslateTransform(x,y));
            d.DrawEllipse(sunset100,null,new Point(),size*2.3,size*2.3);
            d.PushTransform(new ScaleTransform(size,size));d.DrawGeometry(gold100,null,sparkle100);d.Pop();d.Pop();
        }
        static void Microscope100(DrawingContext d,double x,double y,double s)
        {
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(s,s));
            d.DrawEllipse(soft,null,new Point(0,0),51,9);
            d.DrawEllipse(null,arc100,new Point(-7,-37),25,35);
            Box(d,ice,edge,-31,-9,73,11,5);Box(d,pewter100,edge,-15,-18,35,10,3);
            Box(d,dark100,edge,-18,-36,59,5,3);R100(d,sky,3,-39,24,3);
            d.PushTransform(new RotateTransform(19,11,-64));
            Box(d,pewter100,edge,10,-94,12,49,3);Box(d,ice,edge,5,-85,22,30,6);R100(d,sea,6,-64,20,5);
            Box(d,indigo100,edge,4,-97,24,7,3);Box(d,blue,edge,1,-57,28,7,3);d.Pop();
            Dot(d,ice,-19,-63,12,edge);Dot(d,blue,-19,-63,8);Dot(d,snow,-21,-65,2.4);
            Dot(d,indigo100,-28,-31,6);Dot(d,sky,-28,-31,3);d.Pop();d.Pop();
        }
        static void Dots100(DrawingContext d,double x,double y,double w,double h,bool secret)
        {
            Brush[] tones={mint,sky,gold,pink,lilac};
            if(!secret){
                for(int k=0;k<5;k++){
                    double cx=x+w*(.17+.16*k),cy=y+h*(.52+.19*Math.Sin(k*2.71));
                    for(int j=0;j<22;j++){
                        double n=j*2.39;
                        Dot(d,tones[k],cx+w*.032*Math.Sqrt(j)*Math.Cos(n),cy+h*.051*Math.Sqrt(j)*Math.Sin(n),Math.Max(.84,w*.012));
                    }
                }
            }else{
                for(int j=0;j<=38;j++)for(int k=0;k<=24;k++){
                    double ox=(j-19)/18.0,oy=(k-14)/11.0,r=Math.Abs(ox);
                    bool ear=r>.32 && r<.91 && oy<-.22 && oy>2*Math.Abs(r-.78)-1.24;
                    bool face=ox*ox+Math.Pow(oy*1.15,2)<.76;
                    if(!ear && !face)continue;
                    if(r>.24 && r<.43 && Math.Abs(oy)<.16 || r<.13 && oy>.22 && oy<.44)continue;
                    Dot(d,ear?pink:oy>.48?sky:r<.3?mint:milkfoam,x+w*j/38.0,y+h*k/24.0,w*.0095);
                }
            }
        }
        static DrawingGroup secret100,panel100,monitor100;
        static DrawingGroup Diagram100(bool surprise)
        {
            if((surprise?secret100:panel100)!=null)return surprise?secret100:panel100;
            var g=new DrawingGroup();
            using(var d=g.Open()){
                Box(d,indigo100,starline,-79,-56,158,112,14);
                T100(d,surprise?"神秘图谱   ·   雪狐座":"IMMUGATE   /   细胞图谱",-61,-50,10,milkfoam);
                R100(d,pewter100,-63,-32,126,1);
                Dots100(d,-56,-27,112,67,surprise);
                for(int j=0;j<4;j++){Dot(d,j%2==0?mint:lilac,-55+j*31,45,2);R100(d,sky,-50+j*31,44,18,2);}
            }
            g.Freeze();if(surprise)secret100=g;else panel100=g;return g;
        }
        internal static void Ambient100(DrawingContext d,int zone,double u,bool calm)
        {
            if(calm)u*=.45;
            switch(zone){
                case 6:case 7:
                    for(int i=0;i<4;i++){
                        d.PushOpacity(.45+.42*Math.Sin(u*4+i*1.4));
                        Dot(d,i%2==1?mint:cream,zone==6?396+i*21:52+i*20,144,1.8);d.Pop();
                    }
                    break;
                case 8:
                    for(int i=0;i<(calm?9:17);i++){
                        double y=(u*(19+5*(i%3))+i*97)%358-14;
                        double x=i*47%520+Math.Cos(u*1.35+i)*21+12*Math.Sin(u*.82+y*.013);
                        Petal106(d,x,y,.68+.16*(i%3),43*u+i*91,i%3==0?pink:blush106);
                    }
                    break;
                case 9:Coast106(d,u);break;
                case 10:Passing106(d,u,calm);break;
                case 11:
                    for(int i=0;i<11;i++)Spark(d,i*97%520,43+i*83%123,.4+.21*Math.Sin(u*2+i));
                    break;
            }
        }
        internal static void Chair100(DrawingContext d,double x,double y,double alpha)
        {
            d.PushOpacity(alpha);d.PushTransform(new TranslateTransform(x,y));
            for(int j=-1;j<=1;j+=2){Line(d,stage100,j*55,-27,j*61,0);Line(d,wood,j*57,-27,j*63,0);}
            Box(d,caramel,wood,-66,-99,132,75,19);Box(d,sea,wood,-62,-95,124,69,16);
            Box(d,leaf,edge,-73,-31,146,15,7);Line(d,stitch,-65,-22,65,-22);d.Pop();d.Pop();
        }
        internal static void Swing100(DrawingContext d,double x,double y,double fade)
        {
            d.PushOpacity(fade);
            for(int i=-1;i<=1;i+=2){
                // Ropes pass behind the outstretched paws. The upper
                // segment bears the swing; the lower segment goes to the seat.
                double grip=x+i*45+(x-270)*.055;
                Line(d,wire100,270+i*47,0,grip,y-57);
                Line(d,wire100,grip,y-57,x+i*68,y);
                Line(d,stitch,271+i*47,0,grip+1,y-57);
                Line(d,stitch,grip+1,y-57,x+1+i*68,y);
                for(int j=0;j<3;j++)Daisy(d,x+i*68,y-9-j*15,.61,j%2==0?cream:pink);
            }
            Box(d,caramel,wood,x-78,y-3,156,11,4);Line(d,stitch,x-75,y,x+75,y);d.Pop();
        }
        static void Terminal100(DrawingContext d)
        {
            if(monitor100==null){
                var g=new DrawingGroup();
                using(var c=g.Open()){
                    Box(c,pewter100,edge,-39,-28,78,39,5);Box(c,dark100,null,-35,-25,70,33,4);
                    T100(c,"</>",-13,-24,16,mint);Box(c,ice,edge,-45,9,90,9,3);
                    for(int j=-3;j<=3;j++)R100(c,blue,10*j-3,11,6,3,1);
                }
                g.Freeze();monitor100=g;
            }
            d.DrawDrawing(monitor100);
        }
        internal static void Held100(DrawingContext d,int id,double u,double fade,Point l,Point r)
        {
            d.PushOpacity(fade);
            switch(id){
                case 41:case 58:
                    d.PushTransform(new ScaleTransform(.45,.45));d.DrawDrawing(Diagram100(id==58));d.Pop();break;
                case 42:
                    Held(d,36,u,1,l,r);break;
                case 43:case 44:
                    Terminal100(d);Box(d,sky,null,-30,0,Math.Min(59,11*u+2),3,1);break;
                case 45:
                    Latte106(d,u,l,r);break;
                case 47:
                    d.DrawEllipse(null,wood,new Point(0,-5),21,20);Box(d,biscuit,wood,-25,-7,50,22,8);
                    for(int k=-2;k<=2;k++){
                        double p=Town95.Smooth((u-.97-.61*(k+2))/.39);
                        if(p>0)Daisy(d,10*k,-7-6*p+Math.Cos(k+u)*2,.88*p,k%2==0?pink:cream);
                    }
                    break;
                case 49:
                    d.DrawGeometry(pink,wood,lip100);
                    for(int j=-2;j<=2;j++)Line(d,stitch,0,15,j*9,-9+Math.Abs(j)*3);
                    Dot(d,snow,0,4,5,print);break;
                case 53:
                    Box(d,cream,wood,-30,-16,60,28,3);R100(d,rose,-29,-15,58,6,2);
                    for(int i=-4;i<=3;i++)R100(d,ink,i*4,-5,1+i%2*.6,12);
                    double stamp=Town95.Smooth((u-.83)/.29);
                    Dot(d,gold,19,-1,6,print);
                    d.PushOpacity(stamp);
                    d.PushTransform(new RotateTransform(-12,19,-1));Dot(d,sea,19,-1,6.4);
                    Line(d,milk,16,-1,18,1);Line(d,milk,18,1,22,-4);d.Pop();d.Pop();break;
                case 54:
                    Box(d,ink,edge,-25,-18,50,30,6);Box(d,ice,edge,-11,-24,22,8,3);
                    Dot(d,blue,0,-3,13,milk);Dot(d,dark100,0,-3,9);Dot(d,snow,4,-6,3);
                    double flash=Town95.Smooth(1-Math.Abs(u-2.05)/.22);
                    if(flash>0){
                        d.PushOpacity(flash*.78);
                        d.DrawEllipse(neon100,null,new Point(0,-3),31,30);
                        Spark(d,0,-3,1.49);d.Pop();
                    }
                    break;
                case 57:
                    d.DrawEllipse(sunset100,null,new Point(),58,58);d.DrawGeometry(gold100,stitch,crescent100);
                    Bright100(d,13,-10,8);break;
            }
            d.Pop();
        }
        // At full lean the near edge of the eyepiece lines up with the
        // outside corner of the left eye. Taller hoods need a shorter stand.
        static readonly double[] scopeScale105={.96,.92,.91,.79,.87,.86,.80,.88,.86};
        static readonly double[] scopeOffset105={74,79,80,71,77,73,68,74,64};
        internal static void Front100(DrawingContext d,int id,double u,double fade,double x,double y,int cut,double scale)
        {
            if((id!=40 && id!=55) || fade<=0)return;
            d.PushOpacity(fade);
            if(id==55)CloudWalk106(d,u,x,y,scale<1);
            else Microscope100(d,x-scopeOffset105[cut]+11*(1-scale),y,scopeScale105[cut]+.08*(1-scale));
            d.Pop();
        }
    }
}
