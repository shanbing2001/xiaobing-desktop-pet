using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class LifeReel
    {
        const int W=1056,H=816;
        static readonly Move[] motions={Move.Glass,Move.Mimic,Move.Draw,Move.PlushHeart,Move.Dress,Move.Night};
        static readonly string[] labels={"贴贴屏幕","学你点鼠标","画一张像","送你爱心","科研助手","睡前晚安"};
        static readonly string[] sky={"#51AACB","#DF8B87","#9284C7","#4AAE9E","#35549A","#ED9A5E"};
        static readonly string[] haze={"#C5F3FF","#FFE4D1","#EACFF4","#C7F7E7","#ADBBEC","#FFF1BF"};
        static readonly Typeface type=new Typeface(new FontFamily("Microsoft YaHei UI"),
            FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
        static readonly Geometry arch=Geometry.Parse(
            "M -153,291 L -153,130 C -153,49 -85,0 0,0 C 85,0 153,49 153,130 L 153,291 Q 153,318 126,318 L -126,318 Q -153,318 -153,291 Z");
        static readonly Geometry ridge=Geometry.Parse(
            "M -156,176 Q -104,167 -22,211 Q 72,226 156,162 L 156,325 -156,325 Z");
        static readonly Geometry snow=Geometry.Parse(
            "M -156,210 Q -95,188 -35,213 C 35,235 118,190 156,199 L 156,325 -156,325 Z");
        static readonly Geometry star=Geometry.Parse(
            "M 0,-1 C .1,-.25 .24,-.11 .78,0 C .24,.1 .1,.25 0,1 C -.1,.25 -.24,.1 -.78,0 C -.24,-.1 -.1,-.25 0,-1 Z");
        static readonly Geometry fir=Geometry.Parse(
            "M 0,-69 L 13,-43 7,-45 20,-24 12,-26 26,-5 Q 0,4 -26,-5 L -12,-26 -20,-24 -7,-45 -13,-43 Z");
        static readonly Brush ice=Ink("#F7FDFF"),gold=Ink("#FFDF98"),navy=Ink("#1B3656");
        static readonly Brush glint=Ink("#E6FFFFFF"),mist=Ink("#70FFFFFF");

        static Color Tint(string value){return (Color)ColorConverter.ConvertFromString(value);}
        static Brush Ink(string value)
        {
            var b=new SolidColorBrush(Tint(value));b.Freeze();return b;
        }
        static Brush Wash(string top,string bottom)
        {
            var b=new LinearGradientBrush(Tint(top),Tint(bottom),new Point(.5,0),new Point(.5,1));
            b.Freeze();return b;
        }
        static void Glow(DrawingContext dc,double x,double y,double w,double h,string from,string to)
        {
            dc.DrawEllipse(new RadialGradientBrush(Tint(from),Tint(to)),null,new Point(x,y),w,h);
        }
        static void Shape(DrawingContext dc,Geometry shape,Brush fill,double x,double y,double size)
        {
            dc.PushTransform(new TranslateTransform(x,y));
            dc.PushTransform(new ScaleTransform(size,size));
            dc.DrawGeometry(fill,null,shape);
            dc.Pop();dc.Pop();
        }
        static void Caption(DrawingContext dc,string value,double x,double y,int size,Brush brush,bool title)
        {
            var text=new FormattedText(value,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,type,size,brush,1.0);
            if(title)text.SetForegroundBrush(gold,value.IndexOf("8.0",StringComparison.Ordinal),3);
            dc.DrawText(text,new Point(Math.Round(x-text.Width/2),Math.Round(y-text.Height/2)));
        }
        static int X(int i){return 195+333*(i%3);}
        static int Y(int i){return 112+346*(i/3);}

        static void Scene(DrawingContext dc,int i)
        {
            dc.PushTransform(new TranslateTransform(X(i),Y(i)));
            dc.PushTransform(new TranslateTransform(0,7));
            dc.DrawGeometry(Ink("#450A1538"),null,arch);
            dc.Pop();
            dc.PushClip(arch);
            dc.DrawRectangle(Wash(sky[i],haze[i]),null,new Rect(-154,0,308,320));
            Glow(dc,0,143,174,170,"#98FFFFFF","#00FFFFFF");
            dc.DrawGeometry(mist,null,ridge);
            Shape(dc,fir,mist,-148,200,1.15);
            Shape(dc,fir,mist,-119,211,.72);
            Shape(dc,fir,mist,144,200,1.44);
            Shape(dc,fir,mist,119,202,.81);
            dc.DrawGeometry(Wash("#E7F7FD","#FFFFFF"),null,snow);
            Glow(dc,0,239,108,15,"#66194075","#00194075");
            Caption(dc,labels[i],0,280,28,navy,false);
            for(int sign=-1;sign<=1;sign+=2)
            {
                var accent=Ink(sky[i]);
                Shape(dc,star,accent,sign*89,281,6);
                dc.DrawLine(new Pen(accent,1),new Point(sign*101,281),new Point(sign*120,281));
            }
            dc.Pop();
            dc.DrawGeometry(null,new Pen(Ink("#C1F4FBFF"),2.5),arch);
            dc.Pop();
        }

        static BitmapSource Backdrop()
        {
            var plate=new DrawingVisual();
            using(var dc=plate.RenderOpen())
            {
                dc.DrawRectangle(Wash("#112345","#2E5885"),null,new Rect(0,0,W,H));
                Glow(dc,W/2,120,570,540,"#604887BC","#004887BC");
                var random=new Random(65);
                for(int i=0;i<270;i++)
                {
                    double x=random.NextDouble()*W,y=random.NextDouble()*H;
                    if(y<94 && Math.Abs(x-W/2)<245)continue;
                    double radius=.65+random.NextDouble()*1.1;
                    dc.DrawEllipse(mist,null,new Point(x,y),radius,radius);
                }
                Caption(dc,"小冰  8.0   朝夕相伴版",W/2,54,43,ice,true);
                var chain=new Pen(Ink("#808DD6F4"),1.5);
                foreach(int s in new[]{-1,1})
                {
                    var p=new Point(W/2+235*s,57);
                    foreach(Point q in new[]{new Point(W/2+305*s,61),new Point(W/2+353*s,36),
                        new Point(W/2+419*s,64),new Point(W/2+470*s,42)})
                    {
                        dc.DrawLine(chain,p,q);
                        dc.DrawEllipse(glint,null,q,3,3);
                        p=q;
                    }
                    Glow(dc,W/2+235*s,57,28,28,"#55FFDF98","#00FFDF98");
                }
                for(int i=0;i<6;i++)Scene(dc,i);
            }
            return Raster(plate);
        }
        static BitmapSource Raster(Visual visual)
        {
            var bitmap=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
            bitmap.Render(visual); bitmap.Freeze();return bitmap;
        }
        static void Flurry(DrawingContext dc,int i,double phase)
        {
            int cx=X(i),top=Y(i);
            for(int j=0;j<9;j++)
            {
                double p=(phase+(17*i+43*j)/100.0)%1;
                double side=(j%2==0?-1:1);
                double x=cx+side*(83+((i+7*j)%5)*9)+4*Math.Cos(p*2*Math.PI);
                double y=top+57+138*p;
                double r=2.4*Math.Sin(Math.PI*p);
                dc.DrawEllipse(glint,null,new Point(x,y),r,r);
            }
            double pulse=Math.Sin(phase*4*Math.PI+i);
            Shape(dc,star,glint,cx-111,top+99,10+3*pulse);
            Shape(dc,star,i==4?gold:ice,cx+98,top+68,11-3*pulse);
            Shape(dc,star,glint,cx+117,top+86,4+2*pulse);
        }

        internal static void Render(Sprites art,string output)
        {
            string folder=Path.Combine(output,"life");
            Directory.CreateDirectory(folder);
            var background=Backdrop();
            // Sample the same 0..100% of each clip without repeating the loop seam.
            for(int n=0;n<60;n++)
            {
                var frame=new DrawingVisual();
                RenderOptions.SetBitmapScalingMode(frame,BitmapScalingMode.HighQuality);
                using(var dc=frame.RenderOpen())
                {
                    double phase=n/60.0;
                    dc.DrawImage(background,new Rect(0,0,W,H));
                    foreach(int s in new[]{-1,1})
                    {
                        Shape(dc,star,gold,W/2+235*s,57,15+s*2*Math.Cos(phase*4*Math.PI));
                        Shape(dc,star,ice,W/2+353*s,36,8-s*2*Math.Sin(phase*4*Math.PI));
                    }
                    for(int i=0;i<motions.Length;i++)
                    {
                        Flurry(dc,i,phase);
                        Move m=motions[i];
                        long t=(long)(Animation.Get(m).Duration*phase);
                        dc.DrawImage(art[Animation.At(m,t)],new Rect(X(i)-108,Y(i)+14,216,234));
                    }
                }
                var png=new PngBitmapEncoder();
                png.Frames.Add(BitmapFrame.Create(Raster(frame)));
                using(var f=File.Create(Path.Combine(folder,"d"+n.ToString("000",CultureInfo.InvariantCulture)+".png"))) png.Save(f);
            }
        }
    }
}
