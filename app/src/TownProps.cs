using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // Draw in the same coordinate space as the fox, including in panorama exports.
    internal static partial class TownProps
    {
        static Brush Paint(uint rgb)
        {
            var b=new SolidColorBrush(Color.FromRgb((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb));
            b.Freeze();return b;
        }
        static Pen Stroke(Brush b,double width)
        {
            var p=new Pen(b,width){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            p.Freeze();return p;
        }
        static Geometry Shape(string path){var g=Geometry.Parse(path);g.Freeze();return g;}
        static readonly Brush sky=Paint(0x8BDDE3),blue=Paint(0x3985B3),cream=Paint(0xFFF3D7),
            coral=Paint(0xEE665F),pink=Paint(0xFFB4A2),gold=Paint(0xFFD470),brown=Paint(0x9E584A),
            ink=Paint(0x294662),leaf=Paint(0x4AAA86),snow=Brushes.White,ice=Paint(0xDDF7FF);
        static readonly Pen edge=Stroke(ink,1.6),rim=Stroke(blue,1.5),milk=Stroke(snow,2.2),
            wood=Stroke(brown,2),golden=Stroke(gold,3.2),print=Stroke(Paint(0xBE9A7A),1.3);
        static readonly Geometry bowl=Shape("M-33,-31 Q-31,-5 -13,0 L13,0 Q31,-5 33,-31 Z"),
            star=Shape("M0,-7 Q1,-1 5,0 Q1,1 0,7 Q-1,1 -5,0 Q-1,-1 0,-7Z"),
            pages=Shape("M0,-2 Q-19,-10 -40,-7 L-35,-41 Q-12,-45 0,-34 Q13,-45 35,-41 L40,-7 Q19,-10 0,-2Z"),
            glove=Shape("M-34,-23 Q-43,-15 -29,-12 L-26,-1 Q-23,3 -19,0 L-20,-18Z"),
            tub=Shape("M-86,-17 Q-83,12 -54,13 L54,13 Q83,12 86,-17Z"),
            fire=Shape("M-19,-9 Q-32,-28 -16,-45 Q-16,-34 -11,-32 Q1,-48 -5,-58 Q12,-54 14,-32 L22,-42 Q30,-29 20,-12 Q7,0 -19,-9Z");

        static void Dot(DrawingContext d,Brush color,double x,double y,double r,Pen outline=null)
        { d.DrawEllipse(color,outline,new Point(x,y),r,r); }
        static void Box(DrawingContext d,Brush b,Pen p,double x,double y,double w,double h,double radius)
        { d.DrawRoundedRectangle(b,p,new Rect(x,y,w,h),radius,radius); }
        static void Line(DrawingContext d,Pen p,double x,double y,double xx,double yy)
        { d.DrawLine(p,new Point(x,y),new Point(xx,yy)); }
        static void Spark(DrawingContext d,double x,double y,double scale)
        {
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(scale,scale));
            d.DrawGeometry(cream,golden,star);d.Pop();d.Pop();
        }
        static void Berry(DrawingContext d,double x,double y)
        {
            Dot(d,coral,x,y,8,wood);
            d.DrawEllipse(leaf,null,new Point(x+1,y-8),6,2.8);
            for(int i=0;i<3;i++)Dot(d,cream,x-4+i*4,y-2+i%2*4,1.1);
        }
        static void Books(DrawingContext d,int task,double u)
        {
            if(task==2)
            {
                for(int i=0;i<4;i++)
                {
                    double x=-31+i%2*6,y=-11-i*12-(i==3?6*(1+Math.Sin(5*u)):0);
                    Box(d,i==0?blue:i==1?gold:i==2?coral:leaf,edge,x,y,61,12,3);
                    Box(d,cream,null,x+10,y+2,50,8,2);
                    Line(d,print,x+21,y+6,x+57,y+6);
                    Line(d,milk,x+5,y+3,x+5,y+8);
                }
                return;
            }
            d.PushTransform(new TranslateTransform(0,3));d.DrawGeometry(task==0?blue:coral,edge,pages);d.Pop();
            d.DrawGeometry(cream,wood,pages);Line(d,print,0,-33,0,-3);
            for(int i=0;i<4;i++)
            {
                double y=-34+i*5.5;
                Line(d,print,-29,y,-6,y+3);
                if(task==0 || i<2)Line(d,print,6,y+3,29,y);
            }
            if(task==0)Box(d,coral,null,-15,-14,7,18,1);
            else
            {
                double px=17+9*Math.Sin(u*4),py=-15+2*Math.Sin(u*13);
                Line(d,edge,px,py,px+4,py-6);
                Line(d,Stroke(gold,6),px+4,py-6,px+26,py-40);
                Dot(d,coral,px+26,py-40,3.6);
            }
        }
        static void Bath(DrawingContext d,int task,double u)
        {
            if(task==0)
            {
                d.DrawGeometry(sky,rim,tub);
                for(int i=0;i<14;i++)Dot(d,i%2==0?snow:ice,-79+i*12,-17+3*Math.Sin(i+4*u),8+i%3);
                Box(d,ice,rim,-90,-20,180,10,5);
                Line(d,milk,-69,-4,-38,-4);
                Dot(d,gold,68,-33,11,wood);Dot(d,gold,58,-43,8,wood);Dot(d,ink,56,-45,1.5);
                Box(d,coral,null,44,-43,9,4,2);
            }
            else if(task==1)
            {
                d.PushTransform(new TranslateTransform(-102,-64+6*Math.Sin(4*u)));
                d.DrawGeometry(coral,edge,glove);
                Box(d,coral,edge,-44,-47,43,31,15);Box(d,pink,edge,-11,-41,20,20,4);
                Dot(d,cream,-28,-32,10);Dot(d,coral,-28,-32,6);
                for(int i=0;i<3;i++){
                    double y=-40+i*9,x=15+6*Math.Sin(i+u*9);
                    Line(d,milk,x,y,x+22,y-i*4+3);
                }
                d.Pop();
            }
            else
            {
                d.PushTransform(new TranslateTransform(72+6*Math.Cos(5*u),-60+15*Math.Sin(5*u)));
                d.PushTransform(new RotateTransform(-37));
                for(int i=0;i<6;i++)Line(d,edge,-14+5*i,0,-14+5*i,13);
                Box(d,pink,edge,-20,-10,38,13,5);Box(d,coral,edge,17,-8,28,9,4);
                Dot(d,cream,38,-3,2);d.Pop();d.Pop();
            }
        }
        internal static void Draw(DrawingContext d,int zone,int task,double u,double x,double y0)
        {
            if(task<0 || task>2 || zone<0 || zone>5)return;
            int id=3*zone+task;
            if(id==2 || id==10 || id==11 || id==12 || id==17)return;
            double offset=zone==1?-91:zone==2?0:id==14?-97:94;
            d.PushTransform(new TranslateTransform(x+offset,y0-2));
            d.PushOpacity(Math.Min(1,Math.Max(0,Math.Min(u+.09,5.2-u)*6)));
            if(id!=7 && id!=8 && id!=15)
            {
                d.PushOpacity(.24);d.DrawEllipse(ink,null,new Point(0,2),zone==2?76:41,6);d.Pop();
            }
            switch(id)
            {
                case 0:
                    d.DrawGeometry(sky,edge,bowl);
                    d.DrawEllipse(cream,edge,new Point(0,-31),33,6);
                    d.PushTransform(new RotateTransform(18+18*Math.Sin(6*u),0,-30));
                    d.DrawEllipse(null,rim,new Point(0,-40),8,13);d.DrawEllipse(null,rim,new Point(0,-40),3,13);
                    Box(d,coral,edge,-4,-78,8,27,4);d.Pop();
                    d.DrawEllipse(cream,null,new Point(0,-29),28,3);Dot(d,snow,0,-14,7);Dot(d,coral,0,-14,4);
                    break;
                case 1:
                    d.DrawEllipse(ice,rim,new Point(0,-2),35,6);
                    d.DrawEllipse(sky,edge,new Point(25,-22),12,12);
                    d.DrawEllipse(cream,null,new Point(25,-22),7,7);
                    Box(d,sky,edge,-24,-42,47,39,9);d.DrawEllipse(snow,rim,new Point(-.5,-40),23,5);
                    Spark(d,0,-21,.8);
                    for(int i=0;i<3;i++){
                        double f=(u+i*.33)%1;d.PushOpacity(1-f);
                        Dot(d,snow,-11+i*11+3*Math.Cos(7*f+i),-49-29*f,3+f*2);d.Pop();
                    }
                    break;
                case 3:case 4:case 5:Books(d,task,u);break;
                case 6:case 7:case 8:Bath(d,task,u);break;
                case 9:
                    d.DrawEllipse(null,wood,new Point(0,-27),26,33);
                    Dot(d,gold,14,-34,11,wood);Berry(d,-12,-36);Berry(d,1,-32);
                    Box(d,gold,wood,-33,-31,66,31,8);
                    for(int i=-24;i<=24;i+=8)Line(d,print,i,-21,i,-4);
                    for(int i=-18;i<=-6;i+=6)Line(d,wood,-31,i,31,i);
                    Box(d,coral,wood,-36,-33,72,10,4);
                    for(int j=-28;j<=28;j+=14)Box(d,cream,null,j,-32,6,8,1);
                    break;
                case 13:
                    Dot(d,snow,0,-29,31,rim);Dot(d,snow,0,-72,23,rim);
                    Box(d,coral,edge,-25,-57,50,11,5);Box(d,coral,edge,8,-52,12,23,4);
                    Dot(d,ink,-10,-74,2.5);Dot(d,ink,8,-74,2.5);
                    Line(d,golden,0,-68,-12,-66);Dot(d,blue,0,-37,3);Dot(d,blue,0,-24,3);
                    Box(d,blue,edge,-17,-103,34,19,7);Box(d,sky,edge,-23,-92,46,8,4);
                    Dot(d,snow,0,-105,7,rim);Spark(d,29,-88,1+.3*Math.Sin(6*u));break;
                case 14:
                    Dot(d,snow,-14,-13,13,rim);Dot(d,snow,13,-13,13,rim);Dot(d,snow,0,-34,13,rim);break;
                case 15:
                    Box(d,gold,wood,-11,-39,22,37,5);Box(d,brown,wood,-14,-42,28,8,4);
                    Dot(d,cream,0,-19,7+Math.Sin(10*u));Box(d,brown,wood,-14,-5,28,7,3);break;
                case 16:
                    d.PushTransform(new ScaleTransform(1,.94+.09*Math.Sin(u*12)));
                    d.DrawGeometry(coral,null,fire);d.PushTransform(new ScaleTransform(.6,.74));
                    d.DrawGeometry(gold,null,fire);d.Pop();d.Pop();
                    Box(d,brown,edge,-30,-10,60,11,5);
                    Dot(d,cream,-23,-5,4);Dot(d,cream,23,-5,4);
                    for(int i=0;i<3;i++)Dot(d,gold,13*Math.Sin(i*3+u*4),-45-(i*19+u*45)%50,1.8);
                    break;
            }
            d.Pop();d.Pop();
        }
    }
}
