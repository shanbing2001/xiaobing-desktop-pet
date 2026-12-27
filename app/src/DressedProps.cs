using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // Foreground objects use the source action's timeline, independent of the
    // six postures in each outfit. The composed image is cached by Sprites.
    internal static partial class DressedProps
    {
        static readonly Brush white=Brushes.White, cream=PlayArt.Ink("#FFF5D9"),
            pink=PlayArt.Ink("#FFAAB9"), berry=PlayArt.Ink("#D85066"),
            gold=PlayArt.Ink("#FFC752"), navy=PlayArt.Ink("#28496A"),
            mint=PlayArt.Ink("#68D2CB"), sky=PlayArt.Ink("#ADDCFF"),
            blue=PlayArt.Ink("#498CCD"), frost=PlayArt.Ink("#ECF7FF"),
            honey=PlayArt.Ink("#E1A053");
        static Pen Stroke(Brush b,double size)
        {
            var p=new Pen(b,size){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
            p.Freeze();return p;
        }
        static Geometry Path(string shape){var g=Geometry.Parse(shape);g.Freeze();return g;}
        static readonly Pen edge=Stroke(navy,1.6),rim=Stroke(blue,1.5),light=Stroke(white,2.3),
            line=Stroke(honey,1.5), band=Stroke(berry,4),text=Stroke(navy,1.2);
        static readonly Geometry heart=Path("M0,-8 C-13,-23 -29,-6 0,15 C29,-6 13,-23 0,-8Z"),
            pages=Path("M0,0 Q-14,-6 -36,-3 L-35,-35 Q-17,-38 0,-31 Q17,-38 35,-35 L36,-3 Q14,-6 0,0Z"),
            fox=Path("M-14,-3 L-14,-14 -6,-9 Q0,-11 6,-9 L14,-14 14,-3 Q19,9 0,11 Q-19,9 -14,-3Z");
        static void Dot(DrawingContext d,Brush paint,double x,double y,double r,Pen outline=null)
        { d.DrawEllipse(paint,outline,new Point(x,y),r,r); }
        static void Box(DrawingContext d,Brush paint,Pen p,double x,double y,double w,double h,double radius=4)
        { d.DrawRoundedRectangle(paint,p,new Rect(x,y,w,h),radius,radius); }
        static void Line(DrawingContext d,Pen p,double x,double y,double a,double b)
        { d.DrawLine(p,new Point(x,y),new Point(a,b)); }
        static void Icon(DrawingContext d,int id,double x,double y,double size,double angle=0)
        {
            d.PushTransform(new RotateTransform(angle,x,y));
            d.DrawImage(PlayArt.Get(id),new Rect(x-size*.5,y-size*.5,size,size));d.Pop();
        }
        static void Heart(DrawingContext d,double x,double y,double tilt,double size)
        {
            d.PushTransform(new TranslateTransform(x,y));
            d.PushTransform(new RotateTransform(tilt));
            d.PushTransform(new ScaleTransform(size,size));
            d.DrawGeometry(pink,Stroke(berry,1.6),heart);
            d.DrawEllipse(white,null,new Point(-8,-7),3.2,1.9);
            d.Pop();d.Pop();d.Pop();
        }
        static void Gift(DrawingContext d,double up)
        {
            d.PushTransform(new TranslateTransform(93,169-9*up));
            Box(d,mint,edge,-21,-12,42,29);
            Box(d,sky,edge,-24,-17,48,10,3);
            Line(d,band,0,-14,0,16);
            for(int i=-1;i<=1;i+=2)d.DrawEllipse(pink,band,new Point(7*i,-21),7,4.5);
            Dot(d,gold,0,-16,4);d.Pop();
        }
        static void Lamp(DrawingContext d,double up)
        {
            d.PushTransform(new TranslateTransform(34,163-4*up));
            var glow=new RadialGradientBrush(Color.FromArgb(195,255,218,100),Color.FromArgb(0,255,218,100));
            Dot(d,glow,0,0,32+up*2);
            Dot(d,null,0,-22,6,edge);
            Box(d,gold,edge,-13,-18,26,33,8);
            Box(d,cream,null,-8,-12,16,22,6);Dot(d,white,0,0,5);
            Box(d,blue,edge,-16,-20,32,6);Box(d,navy,edge,-16,12,32,6);d.Pop();
        }
        static void Book(DrawingContext d,double up)
        {
            d.PushTransform(new TranslateTransform(93,188-4*up));
            d.PushTransform(new TranslateTransform(0,4));d.DrawGeometry(blue,edge,pages);d.Pop();
            d.DrawGeometry(cream,edge,pages);
            Line(d,line,0,-31,0,0);
            for(int i=0;i<4;i++){
                double y=-29+6*i;
                Line(d,line,-29,y,-6,y+2);
                Line(d,line,6,y+2,i==3?18:29,y);
            }
            Box(d,berry,null,-15,-11,6,14,1);d.Pop();
        }
        static void Note(DrawingContext d,double up)
        {
            d.PushTransform(new TranslateTransform(93,166-6*up));
            Box(d,pink,edge,-28,-16,56,34);
            Line(d,edge,-26,-14,0,3);Line(d,edge,0,3,26,-14);
            Dot(d,berry,0,3,7);Dot(d,cream,0,3,3);d.Pop();
        }
        // The original illustrations already include these objects. Isolate the
        // prop itself with a contour and move it in front of the single outfit.
        static readonly Geometry teddy=Path("M79,158 C74,153 78,144 85,146 L89,148 Q97,144 108,147 C119,140 124,156 117,159 Q116,170 111,173 Q122,176 116,186 C122,200 106,201 101,197 H97 C85,204 76,195 82,186 Q74,177 86,171 Q80,166 79,158 Z");
        static readonly Geometry carton=Path("M29,149 L45,126 58,136 H137 L147,126 163,147 157,154 149,146 148,191 142,199 57,199 47,191 46,146 40,156Z");
        static readonly Geometry watering=Path("M57,145 L63,138 67,139 68,144 81,149 82,142 88,142 95,142 109,142 110,169 109,175 Q96,179 84,175 L82,158 67,148 61,152 57,151Z");
        static void Crop(DrawingContext d,Sprites art,int row,int column,Geometry shape)
        {
            d.PushClip(shape);d.DrawImage(art[new Frame(row,column)],new Rect(0,0,Sprites.W,Sprites.H));d.Pop();
        }
        internal static void Paint(DrawingContext d,Frame source,Sprites art=null,int theme=0,Sprites.ClassicFit fit=null,int phase=-1)
        {
            int r=source.Row,c=source.Column;
            double up=Math.Sin(Math.PI*c/5.0);
            double progress=phase<0?c/5.0:phase/15.0;
            double beat=progress*Math.PI*2;
            if(fit!=null && Extras104(d,r,c,fit,up,beat))return;
            switch(r){
                case 44:
                    if(art==null)break;
                    d.PushTransform(new TranslateTransform(5*up,-17*up));
                    d.PushTransform(new RotateTransform(18*up,99,170));Crop(d,art,44,0,teddy);d.Pop();d.Pop();
                    break;
                case 45:
                    if(art!=null)Crop(d,art,45,2,carton);
                    break;
                case 46:
                    if(art==null)break;
                    double angle=c<2 || c==5?0:c==2?-28:-59;
                    d.PushTransform(new RotateTransform(angle,96,159));
                    d.DrawEllipse(null,new Pen(PlayArt.Ink("#587457"),2.5),new Point(96,144),13,13);
                    Crop(d,art,46,0,watering);d.Pop();
                    break;
                case 3:
                    double wave=c==1?-1:c==2?1:0;
                    d.PushTransform(new TranslateTransform(22+wave*2,104-6*Math.Abs(wave)));
                    d.PushTransform(new RotateTransform(wave*12));
                    Line(d,Stroke(gold,4),-15,-5,-4,-1);Line(d,Stroke(gold,4),-10,-17,0,-9);
                    d.Pop();d.Pop();
                    break;
                case 17:case 50:case 80:Gift(d,up);break;
                case 18:case 97:
                    Heart(d,92,165-14*up,0,.75+up*.40);
                    Heart(d,150,80-6*c,15,.44+.12*up);break;
                case 19:case 20:case 21:
                    double mouth=fit==null?95:fit.x+4;
                    double near=fit==null?143:fit.y+(r==20?32:37);
                    Icon(d,r-13,108+(mouth-108)*up,165+(near-165)*up,51-1.1*c,r==19?-19*up:9*up);
                    break;
                case 27:case 70:
                    Line(d,Stroke(mint,4),88,177,64,148-up*14);
                    for(int i=0;i<5;i++){
                        double a=Math.PI*2*i/5;
                        Dot(d,pink,64+10*Math.Sin(a),148-up*14-10*Math.Cos(a),7.5);
                    }
                    Dot(d,gold,64,148-up*14,6,line);break;
                case 31:case 64:
                    Icon(d,4,150-9*up,60-19*up,43+9*up,c*12);
                    if(r==64)Icon(d,4,39,42+12*up,34,-c*15);break;
                case 32:
                    double y=145-2*(c%2);
                    Box(d,sky,edge,60,y,67,40,6);
                    Line(d,light,66,y+5,119,y+5);
                    Box(d,frost,edge,53,y+37,81,6,3);
                    Line(d,rim,82,y+19,87,y+15);Line(d,rim,82,y+19,87,y+23);
                    Line(d,rim,91,y+25,96,y+13);
                    Line(d,rim,100,y+15,105,y+19);Line(d,rim,105,y+19,100,y+23);
                    break;
                case 33:Book(d,up);break;
                case 34:case 53:case 96:Lamp(d,up);break;
                case 35:case 58:
                    if(r==35 && c>=3){Icon(d,4,35,85-6*up,41);Icon(d,4,150,61+10*up,35);break;}
                    Box(d,pink,edge,66,157,55,28);
                    Box(d,cream,line,64,154,59,13);
                    for(int j=0;j<3;j++)Dot(d,berry,77+j*16,154,5);
                    Line(d,rim,94,151,94,139);Dot(d,gold,94,136,3+up);
                    Box(d,sky,edge,59,182,69,6);break;
                case 36:case 68:
                    bool reaches=fit!=null && fit.side;
                    Icon(d,r==36?0:3,reaches?163-7*up:39+16*up,reaches?181-15*up:167-30*up,43,30*c);break;
                case 40:if(c<3)Icon(d,6,89,157-14*up,61,-10*c);break;
                case 41:
                    if(c>=4){Book(d,up);break;}
                    if(c>=2){Note(d,up);break;}
                    Box(d,blue,edge,75,141,21,10);
                    Box(d,navy,edge,68,147,51,32);
                    Dot(d,sky,95,163,13);Dot(d,blue,95,163,10);Dot(d,white,92,160,4);
                    Dot(d,c==1?gold:cream,111,153,c==1?6:2);break;
                case 42:if(c>=3)Icon(d,4,34,127-8*(c-3),30+3*(c-3));break;
                case 67:case 86:Heart(d,39-3*up,124-5*c,-19,.51+.18*up);break;
                case 69:case 91:Icon(d,5,84-16*up,163-12*up,49,-15+4*c);break;
                case 73:Icon(d,4,32,126-14*(c%2),31);Icon(d,4,155,113+14*(c%2),28);break;
                case 93:Heart(d,35,117-6*c,-16,.68*up+.24);Heart(d,155,139-5*c,17,.48*up+.28);break;
                case 74:Note(d,up);break;
                case 89:
                    d.PushTransform(new TranslateTransform(50+6*up,176-2*(c%2)));
                    Box(d,sky,edge,-15,-19,30,38,14);
                    Line(d,rim,-14,-3,14,-3);Line(d,rim,0,-19,0,-5);
                    Box(d,blue,null,-3,-15,6,10);
                    d.Pop();break;
                case 92:
                    d.PushTransform(new TranslateTransform(44+13*c,149-26*up));
                    d.PushTransform(new RotateTransform(8*c-21));
                    Box(d,gold,line,-20,-17,40,34,7);
                    Line(d,light,-13,-12,-13,11);Line(d,light,-9,-12,-9,11);
                    d.Pop();d.Pop();break;
                case 94:
                    d.PushTransform(new TranslateTransform(93,167-6*up));
                    Box(d,honey,edge,-25,-21,50,46);
                    Box(d,cream,null,-22,-19,44,40);
                    for(int j=-2;j<=2;j++)Line(d,edge,j*8,-23,j*8,-16);
                    d.DrawGeometry(null,rim,fox);
                    Dot(d,navy,-7,0,1.8);Dot(d,navy,7,0,1.8);Dot(d,berry,0,3,2.5);
                    if(c<4)Line(d,Stroke(gold,5),6*c,9,6*c+18,25);
                    d.Pop();break;
            }
        }
    }
}
