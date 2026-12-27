using System;
using System.Windows;
using System.Windows.Media;
using System.Globalization;

namespace Xiaobing
{
    internal static partial class TownProps
    {
        static readonly Pen coffeeEdge=Stroke(Paint(0x853B36),1.7),handle=Stroke(Paint(0xFFCE78),4.5),
            bookmark=Stroke(Paint(0xE26C6E),4),jot=Stroke(Paint(0x365898),1.7);
        static readonly Geometry curlPage=Shape("M0,-34 Q14,-51 33,-48 L35,-14 Q19,-10 0,-2 Z");
        static void Steam(DrawingContext d,double x,double y,double u)
        {
            for(int k=-1;k<=1;k++){
                double p=(3+u*1.1+.33*k)%1;
                d.PushOpacity(.75*(1-p));
                double xx=x+7*k+2*Math.Cos(7*p),yy=y-17*p;
                Line(d,milk,xx,yy,xx-1,yy-3);Line(d,milk,xx-1,yy-3,xx+1,yy-6);d.Pop();
            }
        }
        static void Cookie(DrawingContext d,double x,double y,double radius)
        {
            Dot(d,caramel,x,y+1.8,radius,coffeeEdge);Dot(d,biscuit,x,y,radius,print);
            d.DrawEllipse(chocolate,null,new Point(x,y+.24*radius),.4*radius,.32*radius);
            for(int j=-1;j<=1;j++)Dot(d,chocolate,x+.43*radius*j,y-(j==0?.53:.28)*radius,.17*radius);
            Dot(d,cream,x-.54*radius,y+.31*radius,.13*radius);
        }
        static void Evidence(DrawingContext d)
        {
            Box(d,darkblue,edge,-37,-22,74,53,6);Box(d,snow,null,-33,-19,66,47,3);
            Box(d,sky,rim,-11,-26,22,8,3);
            for(int i=0;i<4;i++){
                Box(d,i%2==0?sea:blue,null,-15+i*8,17-4*i,5,6+4*i,1.5);
                Dot(d,i%2==0?rose:gold,-12.5+i*8,14-4*i,1.5);
            }
            Line(d,thread,-22,24,22,24);
            Line(d,thread,-12,14,-4,10);Line(d,thread,-4,10,4,6);Line(d,thread,4,6,12,2);
            var text=new FormattedText("研究报告",CultureInfo.CurrentUICulture,FlowDirection.LeftToRight,
                new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal),10,ink,1.0);
            d.DrawText(text,new Point(-text.Width*.5,-16));
        }
        static DrawingGroup report;
        static void PageTurn(DrawingContext d,double u,bool note,Point hand)
        {
            d.PushTransform(new TranslateTransform(0,26));
            d.PushTransform(new TranslateTransform(0,3));d.DrawGeometry(note?leaf:darkblue,edge,pages);d.Pop();
            d.DrawGeometry(milkfoam,wood,pages);Line(d,print,0,-34,0,-2);
            for(int j=0;j<4;j++)Line(d,print,-31,-34+6*j,-5,-31+6*j);
            if(note){
                int n=Math.Min(4,(int)(u/.85));
                for(int j=0;j<Math.Min(4,n+1);j++){
                    double k=Town95.Smooth((u-.85*j)/.77);
                    Line(d,jot,5,-30+j*5.5,5+26*k,-30+j*5.5-3*k);
                }
                double x=hand.X-8,y=hand.Y-18+Math.Sin(u*23);
                Line(d,tip,x,y,x+4,y-6);Line(d,handle,x+4,y-6,x+24,y-29);Dot(d,rose,x+24,y-29,3);
                if(u>3.4)Spark(d,26,-21,.84);
            }else{
                Line(d,bookmark,-12,-18,-12,0);
                Spark(d,20,-21,1.18);
                double p=Town95.Smooth((u%2.2-.18)/1.48);
                d.PushTransform(new ScaleTransform(Math.Cos(p*Math.PI),1));
                d.DrawGeometry(cream,print,curlPage);
                for(int j=0;j<5;j++)Line(d,print,5,-34+5*j,29,-42+5*j);
                d.Pop();
            }
            d.Pop();
        }
        internal static void Held(DrawingContext d,int id,double u,double fade,Point l,Point r)
        {
            if(id>=40){Held100(d,id,u,fade,l,r);return;}
            double y=Desktop.Clamp((l.Y+r.Y)*.5,-16,15);
            double x=Desktop.Clamp((l.X+r.X)*.5,-16,16);
            d.PushOpacity(fade);
            switch(id){
                case 18:
                    d.PushTransform(new TranslateTransform(x,y+10));
                    Box(d,rose,edge,-19,-12,38,23,7);
                    d.DrawEllipse(cream,coffeeEdge,new Point(0,-13),19,5);
                    d.PushTransform(new TranslateTransform(0,-14));d.DrawGeometry(milkfoam,print,creamSwirl);d.Pop();
                    Box(d,cream,null,-6,-7,12,14,4);Dot(d,rose,0,0,3.2);
                    d.Pop();break;
                case 19:
                    double p=Town95.Smooth((Math.Max(l.Y,r.Y)+2)/6);
                    Box(d,caramel,wood,-45,13,90,14,6);Box(d,linen,print,-45,10,90,14,6);
                    d.DrawEllipse(biscuit,print,new Point(0,7+p*3),29+4*p,13-3*p);
                    d.DrawEllipse(cream,null,new Point(-5,3+p*3),16,4);
                    for(int n=0;n<8;n++)Dot(d,milkfoam,Math.Cos(n*2.1)*38,17+3*Math.Sin(n*2.4),1.2);
                    break;
                case 20:
                    d.PushTransform(new TranslateTransform(0,9-8*Town95.Smooth(u-.62)));
                    Box(d,darkblue,edge,-40,-11,80,35,7);Box(d,ice,rim,-36,-8,72,28,5);
                    for(int i=-1;i<=1;i++)Cookie(d,i*21,6,8.9);
                    Steam(d,0,-9,u);d.Pop();break;
                case 21:case 22:
                    PageTurn(d,u,id==22,r);break;
                case 24:
                    Line(d,golden,r.X,r.Y,r.X+4,-17);Dot(d,null,r.X+7,-26,10,rim);
                    Dot(d,null,r.X+7,-26,8,stitch);break;
                case 26:
                    d.DrawGeometry(mint,edge,towel);
                    Line(d,milk,-34,-17,26,15);Line(d,milk,34,-17,-33,24);
                    Box(d,leaf,null,-35,17,69,7,3);Line(d,stitch,-32,20,31,20);
                    Daisy(d,1,1,.8,milkfoam);break;
                case 28:
                    Line(d,glue,-17,20,-8,-26);
                    d.DrawEllipse(leaf,null,new Point(-6,-4),8,4);
                    Daisy(d,-8,-30+Math.Sin(u*7)*2,1.3,pink);break;
                case 33:
                    d.PushTransform(new TranslateTransform(x,y+2));
                    Dot(d,null,19,-1,9,handle);Box(d,rose,edge,-20,-17,40,34,9);
                    d.DrawEllipse(chocolate,wood,new Point(0,-16),20,6.4);
                    Box(d,cream,null,-10,-22,8,8,3);Box(d,milkfoam,null,1,-19,9,7,3);
                    Spark(d,0,1,.83);Steam(d,0,-22,u);d.Pop();break;
                case 36:
                    if(report==null){
                        report=new DrawingGroup();
                        using(var g=report.Open())Evidence(g);
                        report.Freeze();
                    }
                    d.PushTransform(new TranslateTransform(0,7-6*Town95.Smooth(u)));
                    d.DrawDrawing(report);d.Pop();break;
            }
            d.Pop();
        }
        static void NewSnowman(DrawingContext d,double x,double y,double u)
        {
            d.PushTransform(new TranslateTransform(x,y));
            d.DrawEllipse(cool,null,new Point(0,0),47,8);
            double p=Town95.Smooth(u/.96),q=Town95.Smooth((u-.83)/.81),h=Town95.Smooth((u-1.77)/1.1);
            if(p>0){
                d.PushTransform(new ScaleTransform(p,p));
                Dot(d,ice,0,-29,30,rim);Dot(d,snow,-3,-33,25);
                Dot(d,blue,0,-33,3);Dot(d,blue,0,-20,3);d.Pop();
            }
            if(q>0){
                d.PushTransform(new TranslateTransform(0,-51));d.PushTransform(new ScaleTransform(q,q));
                Line(d,twig,-22,19,-40,1);Line(d,twig,22,19,41,1);
                Dot(d,snow,0,-18,23,rim);Box(d,rose,edge,-24,-4,48,9,4);Box(d,rose,edge,9,0,11,19,4);
                Dot(d,ink,-10,-19,2.6);Dot(d,ink,7,-19,2.6);Dot(d,pink,-15,-13,3.5);Dot(d,pink,12,-13,3.5);
                Line(d,handle,-3,-13,-12,-11);d.Pop();d.Pop();
            }
            if(h>0){
                d.PushOpacity(Math.Min(1,4*h));d.PushTransform(new TranslateTransform(-72*(1-h),-48*Math.Sin(h*Math.PI)+54*(1-h)));
                d.PushTransform(new RotateTransform(29*(1-h),0,-84));
                Box(d,darkblue,edge,-17,-101,34,20,9);Box(d,sky,edge,-23,-90,46,8,4);Dot(d,snow,0,-103,6,rim);
                d.Pop();d.Pop();d.Pop();
            }
            if(h>=1)Spark(d,31,-92,.9+.22*Math.Sin(6*u));
            d.Pop();
        }
        internal static void Foreground(DrawingContext d,int id,double u,double fade,double x,double floor)
        {
            d.PushOpacity(fade);
            switch(id){
                case 20:
                    d.PushTransform(new TranslateTransform(x+107,floor));
                    d.DrawEllipse(soft,null,new Point(0,1),54,8);
                    Box(d,coral,edge,-41,-62,82,62,12);Box(d,cream,edge,-36,-57,72,17,6);
                    Dot(d,sea,-24,-49,5);Dot(d,gold,-10,-49,4);Dot(d,leaf,24,-49,4);
                    Box(d,u<1.3?caramel:ink,edge,-35,-34,70,29,4);
                    if(u<1.3){Cookie(d,-12,-17,7);Cookie(d,12,-17,7);}else Spark(d,-36,-65,1+.3*Math.Sin(u*8));
                    Line(d,milk,-21,-33,21,-33);d.Pop();break;
                case 23:
                    d.PushTransform(new TranslateTransform(x-6,floor-10));
                    d.DrawEllipse(soft,null,new Point(0,0),68,8);
                    Box(d,darkblue,edge,-49,-3,98,15,3);Box(d,milkfoam,print,-43,0,91,9,2);
                    Line(d,print,-37,5,42,5);
                    d.PushTransform(new ScaleTransform(1.35,.68));
                    Books(d,0,u);d.Pop();d.Pop();break;
                case 29:Meadow(d,x,floor+2,u,true);break;
                case 31:NewSnowman(d,x+108,floor,u);break;
                case 34:
                    d.PushTransform(new TranslateTransform(x,floor+7-24*Town95.Smooth(u/1.28)));
                    d.DrawGeometry(darkblue,edge,bag);
                    for(int j=-2;j<=2;j++){Line(d,thread,j*20-5,2,j*20+4,21);Spark(d,j*20,6,.6);}
                    Line(d,golden,0,-9,0,27);Dot(d,cream,0,-5,4);d.Pop();break;
                case 36:Spark(d,x+59,floor-68,.91+.26*Math.Sin(6*u));break;
            }
            d.Pop();
        }
    }
}
