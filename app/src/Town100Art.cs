using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Globalization;
namespace Xiaobing
{
    internal static partial class TownProps
    {
        // Cached, resolution-independent scenery. Each entry can be reclaimed after leaving the room.
        static readonly WeakReference[] gallery100=new WeakReference[6];
        internal static BitmapSource Scene100(int zone)
        {
            int i=zone-6;
            var b=gallery100[i]==null?null:gallery100[i].Target as BitmapSource;
            if(b!=null)return b;
            var view=new DrawingVisual();
            using(var d=view.RenderOpen()){
                if(zone<=7)Studio100(d,zone==6);
                if(zone==8)Sakura100(d);
                if(zone==9)Beach100(d);
                if(zone==10)Train100(d);
                if(zone==11)Dream100(d);
            }
            var frame=new RenderTargetBitmap(1080,660,192,192,PixelFormats.Pbgra32);
            frame.Render(view);frame.Freeze();gallery100[i]=new WeakReference(frame);return frame;
        }
        static LinearGradientBrush G100(uint a,uint b,double degrees=90)
        {
            var br=new LinearGradientBrush(((SolidColorBrush)Paint(a)).Color,((SolidColorBrush)Paint(b)).Color,degrees);
            br.Freeze();return br;
        }
        static void P100(DrawingContext d,Brush b,string path){d.DrawGeometry(b,null,Shape(path));}
        static void R100(DrawingContext d,Brush b,double x,double y,double w,double h,double radius=0){Box(d,b,null,x,y,w,h,radius);}
        static void T100(DrawingContext d,string text,double x,double y,double size,Brush b)
        {
            var face=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
            var label=new FormattedText(text,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,face,size,b,1.0);
            d.DrawText(label,new Point(x,y));
        }
        static readonly Brush sunset100=Shadow(0xFFD9A0),neon100=Shadow(0xB0FDFF),plum100=Paint(0x553A64),
            pewter100=Paint(0x416E84),indigo100=Paint(0x202D57),cloud100=G100(0xFFFEEE,0xF0C5E6),
            gold100=G100(0xFFF7AB,0xFFAE3E),tide100=G100(0x3BA6CA,0xB9FFEC),
            coral100=G100(0xFF9B8F,0xF05C6B),dark100=Paint(0x273959),bark100=Paint(0x714442);
        static readonly Pen sun100=Stroke(Paint(0xFFF6C1),2.7),thin100=Stroke(Paint(0x265B74),1.4),
            wire100=Stroke(Paint(0x683953),3.2),goldLine100=Stroke(Paint(0xFFCA6B),2.7);
        static void Pine100(DrawingContext d,double x,double y,double s,Brush b)
        {
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(s,s));
            d.DrawGeometry(b,null,pine100);d.Pop();d.Pop();
        }
        static readonly Geometry pine100=Shape("M-2,0 L-2,-10 -22,-8 -12,-22 -19,-20 -10,-35 -15,-34 -6,-48 -10,-48 0,-72 10,-48 6,-48 15,-34 10,-35 19,-20 12,-22 22,-8 2,-10 2,0Z");
        static void Sky100(DrawingContext d,int theme)
        {
            bool dark=theme==7;
            R100(d,dark?G100(0x182357,0xBC77A2):G100(0x65B7E7,0xFFEDD6),0,0,540,192);
            var orb=new Point(374,64);
            d.DrawEllipse(sunset100,null,orb,104,104);Dot(d,cream,orb.X,orb.Y,dark?17:26);
            if(dark)Dot(d,Paint(0x59467B),orb.X-5,orb.Y-5,14);
            else{
                for(int i=0;i<6;i++){
                    double x=(i*199)%537,y=27+(i*23)%84;
                    d.PushOpacity(.65);
                    d.DrawEllipse(snow,null,new Point(x,y),47,4);d.DrawEllipse(snow,null,new Point(x-8,y-5),24,7);Dot(d,snow,x-13,y-9,10);d.Pop();
                }
            }
            if(theme>=8){
                P100(d,G100(0x989CC8,0xEEC1D6),"M0,104 L54,79 83,95 150,45 239,121 298,99 364,126 450,65 540,124 540,186 0,186Z");
                P100(d,ice,"M108,76 L150,45 194,83 158,65 154,73 143,62 131,75 132,67Z");
                P100(d,G100(0x688FAE,0xA0C4C6),"M0,89 Q71,96 150,124 Q218,131 272,110 T439,111 L540,95 540,181 0,181Z");
                if(theme==10)for(int i=0;i<30;i++)Pine100(d,i*20,171,.41+.37*Math.Pow(Math.Sin(i*31),2),Paint(i%2==0?0x356D72u:0x498C81u));
            }else{
                var random=new Random(193);
                for(int layer=0;layer<2;layer++){
                    for(int x=0;x<540;){
                        int w=random.Next(15,39),t=random.Next(67,143)+layer*22;
                        Brush face=dark?Paint(layer==0?0x504975u:0x2D345Du):Paint(layer==0?0x91BBCEu:0x70A4BFu);
                        R100(d,face,x,t,w,180-t);R100(d,face,x+4,t-6,w*.35,6);
                        for(int a=x+4;a<x+w-4;a+=7)for(int y=t+6;y<163;y+=9)if(random.Next(5)>1)R100(d,dark?gold:ice,a,y,3,4);
                        x+=w+random.Next(4);
                    }
                }
            }
        }
        static void DeskPlant100(DrawingContext d,double x,double y,double s)
        {
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(s,s));
            for(int j=-3;j<=3;j++){
                d.PushTransform(new RotateTransform(j*19,0,-18));
                d.DrawEllipse(j%2==0?leaf:mint,null,new Point(0,-34),5,22-2*Math.Abs(j));Line(d,glue,0,-19,0,-37);d.Pop();
            }
            Box(d,G100(0xFFFFFF,0xBCCEE2),rim,-14,-20,28,21,6);Line(d,thread,-9,-14,9,-14);
            d.Pop();d.Pop();
        }
        static void DeskMonitor100(DrawingContext d,double x,double y,double w,double h,bool lab)
        {
            d.PushTransform(new TranslateTransform(x,y));
            Box(d,pewter100,edge,w*.43,h-1,w*.14,12,2);Box(d,ice,edge,w*.28,h+9,w*.44,5,2);
            Box(d,dark100,edge,0,0,w,h,7);Box(d,lab?G100(0x0E5873,0x173C67):G100(0x152845,0x283363),thin100,4,4,w-8,h-10,3);
            for(int i=0;i<3;i++)Dot(d,i==0?rose:i==1?gold:mint,10+i*6,11,1.65);
            if(lab){
                Dots100(d,11,16,w-26,h-25,false);
            }else{
                for(int j=0;j<9;j++){
                    double l=12+(j%4)*6;
                    R100(d,j%2==0?pink:lilac,l,20+j*6,13,2.7,1);R100(d,sky,l+16,20+j*6,12+j%3*4,2.7,1);
                    R100(d,j%3==0?gold:mint,l+42,20+j*6,w*.11+(j*11)%21,2.7,1);
                }
            }
            d.Pop();
        }
        static void Studio100(DrawingContext d,bool lab)
        {
            R100(d,lab?ice:indigo100,0,0,540,330);
            Sky100(d,lab?6:7);
            Brush trim=lab?G100(0xE7FBFF,0x8AB4CE,0):G100(0x564875,0x242647,0);
            for(int j=0;j<=5;j++){
                R100(d,trim,j*108-5,0,12,170);
                if(j<5){d.PushOpacity(.16);d.PushTransform(new TranslateTransform(108*j,0));P100(d,snow,"M37,0 L78,0 11,108 9,50Z");d.Pop();d.Pop();}
            }
            R100(d,trim,0,0,540,19);R100(d,trim,0,165,540,53);
            R100(d,lab?G100(0x8AB8CD,0xDDEAF1):G100(0x252650,0x7E5370),0,213,540,117);
            d.PushOpacity(.46);
            for(int j=-7;j<=7;j++)Line(d,lab?stitch:thread,270+j*44,213,270+j*76,330);
            for(int j=0;j<6;j++)Line(d,lab?stitch:thread,0,218+4*j*j,540,218+4*j*j);
            d.Pop();
            for(int i=0;i<2;i++){
                double x=i*418-5;
                Box(d,trim,edge,x,178,130,64,7);
                for(int j=0;j<3;j++){
                    Box(d,lab?ice:indigo100,thin100,x+5,183+j*19,120,18,3);R100(d,lab?pewter100:pink,x+48,188+j*19,30,3,1);
                }
            }
            Box(d,lab?G100(0xF7FFFF,0x77B4D0):G100(0xFFBA89,0xA76562),edge,-7,166,554,15,6);
            R100(d,lab?ice:rose,0,178,540,2);
            DeskMonitor100(d,lab?374:28,72,136,80,lab);
            DeskPlant100(d,lab?342:190,165,1.05);
            if(lab){
                Microscope100(d,80,163,.9);
                for(int j=0;j<5;j++){
                    double x=139+15*j;
                    Box(d,ice,edge,x,129,10,36,5);Box(d,j%2==0?sky:rose,null,x+2,141+j*2,6,21-2*j,3);
                    Box(d,pewter100,null,x-1,127,12,4,1);
                }
                R100(d,dark100,132,149,87,6,2);
                T100(d,"IMMUGATE",224,47,14,ink);
                R100(d,sea,224,68,88,2);
            }else{
                DeskMonitor100(d,353,72,136,80,false);
                for(int k=0;k<6;k++)R100(d,k%2==0?lilac:rose,36,150+k*2,78,1);
                Box(d,indigo100,edge,496,99,40,67,4);
                for(int k=0;k<2;k++){Dot(d,null,516,116+29*k,12,starline);Dot(d,lilac,516,116+29*k,7);}
                T100(d,"<   AI   />",236,47,15,mint);
            }
            for(int i=0;i<2;i++){
                int x=48+i*442;
                Line(d,thin100,x,0,x,43);Box(d,lab?pewter100:indigo100,edge,x-23,38,46,17,9);R100(d,cream,x-21,51,42,5,2);
                d.DrawEllipse(lab?neon100:sunset100,null,new Point(x,66),60,43);
            }
            d.DrawEllipse(lab?neon100:sunset100,null,new Point(266,273),196,47);
        }
        static void Sakura100(DrawingContext d)
        {
            Sky100(d,8);
            R100(d,G100(0x6C9FB6,0xB0EDE1),0,147,540,100);
            for(int j=0;j<41;j++)R100(d,ice,j*79%520,151+j*19%84,j%17+2,1.1);
            P100(d,Paint(0xAC4749),"M23,176 Q151,64 300,173 L298,187 Q154,86 22,190Z");
            for(int j=0;j<=12;j++){
                double x=23+23*j,y=168-53*Math.Sin(j*Math.PI/12);
                R100(d,coral,x,y-17,5,22);Dot(d,gold,x+2.5,y-18,3);
                if(j!=12)Line(d,wire100,x,y-15,x+23,153-53*Math.Sin((j+1)*Math.PI/12));
            }
            P100(d,G100(0x649987,0xDBDB99),"M0,206 Q132,173 252,215 Q359,183 540,174 L540,330 0,330Z");
            P100(d,G100(0xF8E2B8,0xEDB693),"M179,215 Q259,236 427,330 L95,330 Q244,271 163,216Z");
            for(int n=0;n<2;n++){
                d.PushTransform(new MatrixTransform(n==0?1:-1,0,0,1,n==0?0:540,0));
                P100(d,G100(0x583847,0xBD7164,0),"M0,272 Q79,225 50,122 L-4,82 Q38,96 53,111 Q46,48 76,-5 L93,-5 Q58,63 73,85 Q102,51 203,28 Q111,70 82,111 Q103,231 146,259 Q96,239 54,256Z");
                var rnd=new Random(40+n);
                for(int i=0;i<202;i++){
                    double x=rnd.Next(280),y=rnd.Next(93)-x*.21;
                    double r=rnd.Next(9,25);Dot(d,y<22?Paint(0xFFE0EA):y>48?Paint(0xDF7096):Paint(0xFFA8BE),x,y,r);
                }
                for(int j=0;j<71;j++){
                    double x=rnd.Next(271),y=rnd.Next(100)-x*.23;
                    Daisy(d,x,y,rnd.Next(2,8)*.1,j%2==0?milkfoam:pink);
                }
                for(int j=0;j<38;j++)Daisy(d,rnd.Next(132),rnd.Next(234,330),.27+.35*rnd.NextDouble(),j%2==0?milkfoam:pink);
                d.Pop();
            }
            for(int i=0;i<74;i++)d.DrawEllipse(i%2==0?milkfoam:rose,null,new Point(i*73%536,224+i*59%105),3,1.5);
        }
        static void Beach100(DrawingContext d)
        {
            R100(d,G100(0x41B5EB,0xFFFCD9),0,0,540,164);
            d.DrawEllipse(sunset100,null,new Point(380,70),110,110);Dot(d,cream,380,70,29);
            for(int i=0;i<5;i++)d.DrawEllipse(milkfoam,null,new Point(i*131,59+21*Math.Sin(i*4)),65,5);
            R100(d,tide100,0,139,540,140);
            for(int i=0;i<64;i++)R100(d,ice,i*31%525,142+i*19%100,4+i%22,1.7,1);
            P100(d,sea,"M293,140 Q319,112 339,127 Q363,89 390,119 Q413,95 459,141Z");
            P100(d,cream,"M131,157 L153,108 153,157Z M159,158 L159,120 174,158Z");
            P100(d,coral,"M123,159 L178,159 168,169 136,169Z");Line(d,thin100,156,106,156,161);
            P100(d,snow,"M0,199 Q77,172 168,214 T350,230 Q453,220 540,240 L540,330 0,330Z");
            P100(d,G100(0xF8D69D,0xFFE9C4),"M0,207 Q77,180 168,222 T350,235 Q453,225 540,246 L540,330 0,330Z");
            for(int i=0;i<136;i++)d.DrawEllipse(i%2==0?milkfoam:linen,null,new Point(i*141%538,250+i*31%80),1.9,1.4);
            P100(d,G100(0xAD7152,0xE2AB78,0),"M24,279 Q71,122 48,64 L60,62 Q92,147 41,285Z");
            for(int j=-3;j<=3;j++){
                d.PushTransform(new RotateTransform(j*36,51,68));
                P100(d,j%2==0?leaf:sea,"M51,68 Q127,3 183,51 L144,51 149,44 131,52 111,55 117,48 92,61Z");d.Pop();
            }
            Dot(d,bark100,52,77,11);Dot(d,caramel,70,71,10);
            Line(d,wire100,462,123,441,279);
            P100(d,coral100,"M359,160 Q471,69 553,181 Q521,172 504,181 Q469,164 439,171 Q398,150 359,160Z");
            P100(d,milkfoam,"M397,161 Q433,112 467,119 Q448,125 440,171Z M467,119 Q495,127 504,181 L474,171Z");
            Dot(d,cream,464,115,6);
            for(int i=0;i<3;i++){R100(d,i==1?rose:milkfoam,387+45*i,272,46,29,3);}
            for(int j=0;j<8;j++)Spark(d,63+j*57,159+27*Math.Sin(j*.7),.4);
        }
        static void Train100(DrawingContext d)
        {
            Sky100(d,10);
            R100(d,G100(0xB47253,0x734154),0,166,540,166);
            R100(d,G100(0xD49D6A,0x864D4C),0,0,540,32);
            for(int j=0;j<3;j++){
                double x=10+j*177;
                Box(d,null,Stroke(bark100,17),x,30,165,141,28);
                Box(d,null,Stroke(biscuit,3),x,30,165,141,28);
                R100(d,bark100,x,59,168,6);R100(d,linen,x,60,168,1);
                P100(d,coral100,"M"+(int)x+",31 h42 q-5,68 -24,92 l7,43 h-25Z");
                R100(d,gold,x-2,110,27,7,2);
            }
            R100(d,bark100,0,167,540,19,3);R100(d,biscuit,0,169,540,4);
            for(int i=0;i<16;i++)Line(d,print,i*35,186,i*35,332);
            for(int j=0;j<2;j++){
                d.PushTransform(new MatrixTransform(j==0?1:-1,0,0,1,j==0?0:540,0));
                Box(d,bark100,wire100,-18,140,164,149,18);
                for(int i=0;i<5;i++)Box(d,G100(0x48AFA6,0x20526B,0),thin100,-9+i*29,145,33,99,13);
                Box(d,G100(0x6ABAAA,0x296879),edge,-22,223,183,43,13);
                Box(d,bark100,wire100,134,218,36,75,8);
                R100(d,biscuit,131,217,40,9,4);Dot(d,gold,151,237,5);
                d.Pop();
            }
            Box(d,indigo100,goldLine100,227,4,86,21,6);T100(d,"FOREST   10",238,6,11,milkfoam);
        }
        static void Dream100(DrawingContext d)
        {
            R100(d,G100(0x212664,0xC684CC),0,0,540,330);
            var rand=new Random(73);
            for(int i=0;i<180;i++){
                double x=rand.Next(540),y=rand.Next(240);
                if(i%12==0)Spark(d,x,y,.54);else Dot(d,i%3==0?gold:snow,x,y,.45+rand.NextDouble());
            }
            d.DrawEllipse(sunset100,null,new Point(410,70),113,113);Dot(d,gold100,410,73,46);Dot(d,Paint(0x63498D),393,60,39);
            for(int i=0;i<4;i++){
                int x=24+i*70;double y=68+29*Math.Cos(i*2.6);
                Line(d,print,x,0,x,y);Bright100(d,x,y,10);
            }
            for(int i=0;i<3;i++){
                for(int j=0;j<15;j++){
                    double y=195+55*i+34*Math.Sin(j*.39+.71)+rand.Next(24);
                    d.DrawEllipse(i==0?lilac:i==1?cloud100:ice,null,new Point(44*j,y),55,28+rand.Next(22));
                }
            }
            d.DrawEllipse(cloud100,null,new Point(260,292),171,27);
            d.DrawEllipse(milkfoam,null,new Point(260,278),156,25);
        }
    }
}
