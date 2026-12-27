using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed class WorldView : FrameworkElement
    {
        static readonly Rect stage=new Rect(0,0,864,486);
        static readonly Brush shade=new RadialGradientBrush(Color.FromArgb(133,50,32,52),Colors.Transparent);
        static readonly Brush warm=new RadialGradientBrush(Color.FromArgb(218,255,218,135),Color.FromArgb(0,255,188,88));
        static readonly Brush dusk=PlayArt.Ink("#65552168"),blue=PlayArt.Ink("#5A254475");
        static readonly Brush glint=PlayArt.Ink("#FFFFDB");
        static readonly Rect[] pots={new Rect(24,146,145,192),new Rect(122,211,130,179),new Rect(701,145,142,193),new Rect(596,206,133,186)};
        readonly Sprites art;
        readonly HouseVisit visit;
        readonly RoomArt items;
        readonly DrawingImage guest;
        readonly DrawingImage wing;
        readonly DrawingImage ears;
        readonly DrawingImage background;
        internal readonly int Zone;
        readonly Point perch;
        Point visitor;
        double now,age,since=-100,again=-100;
        Move motion;
        internal bool Fast {get{return now-since<2 || now-again<1.4 || motion!=Move.Idle && age<4.5;}}
        internal bool Tucked {get{return motion==Move.Quilt;}}
        internal bool Visiting {get{return since>=0;}}
        internal WorldView(Sprites art,HouseVisit v,int zone)
        {
            Width=864;Height=486;ClipToBounds=true;Cursor=Cursors.Hand;
            this.art=art;visit=v;items=art.Interior;Zone=zone;
            perch=zone==0?new Point(285,161):zone==1?new Point(614,361):new Point(544,178);
            RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);
            background=Layer(BackgroundScene);
            if(zone==0){guest=Layer(Bird);wing=Layer(Wing);}
            if(zone==1){guest=Layer(Rabbit);ears=Layer(Ears);}
            if((v.D.World.Visitors&(1<<zone))!=0 && !visit.Home.Quiet)since=0;
        }
        static DrawingImage Layer(Action<DrawingContext> paint)
        {
            var drawing=new DrawingGroup();
            using(var d=drawing.Open())paint(d);
            var image=new DrawingImage(drawing);image.Freeze();return image;
        }
        static void Figure(DrawingContext d,string data,string fill,string stroke,double width)
        {
            d.DrawGeometry(PlayArt.Ink(fill),new Pen(PlayArt.Ink(stroke),width){LineJoin=PenLineJoin.Round},Geometry.Parse(data));
        }
        static void Oval(DrawingContext d,string tint,double x,double y,double w,double h)
        {
            d.DrawEllipse(PlayArt.Ink(tint),null,new Point(x,y),w,h);
        }
        static void Bird(DrawingContext d)
        {
            d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,100,100));
            Figure(d,"M40,78 L38,87 32,88 M54,77 L55,87 62,88","#00FFFFFF","#A2512D",3);
            Figure(d,"M21,58 Q-1,46 6,57 L24,76 C41,90 79,83 81,55 C85,21 58,16 43,27 C28,35 29,49 21,58Z","#78C6EA","#375477",2.6);
            Figure(d,"M79,43 L93,51 78,55Z","#FFC45A","#A2512D",2);
            Oval(d,"#FFFAE6",54,65,21,15);
            Oval(d,"#243654",64,42,5,6);Oval(d,"#FFFFFF",66,40,1.6,1.6);
            Oval(d,"#FFB3A9",69,54,5,3);
            Oval(d,"#CAEFFF",48,33,6,3);
        }
        static void Wing(DrawingContext d)
        {
            d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,100,100));
            Figure(d,"M47,56 C31,44 18,60 15,67 Q35,78 50,65Z","#4695CE","#375477",2.1);
            Oval(d,"#B5E8FF",36,59,6,2);
        }
        static void Rabbit(DrawingContext d)
        {
            d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,100,100));
            Figure(d,"M79,69 C91,56 97,83 80,80Z","#FFF6E8","#765359",2);
            Figure(d,"M28,59 C27,39 81,35 82,75 Q84,90 65,90 L33,90 Q14,89 28,59Z","#FFECDD","#765359",2.6);
            Figure(d,"M20,69 C8,62 12,34 39,32 C65,29 73,58 62,68 Q42,84 20,69Z","#FFFDF5","#765359",2.6);
            Oval(d,"#533842",26,53,3.4,4.7);Oval(d,"#533842",48,53,3.4,4.7);
            Oval(d,"#FFFBE6",27,51,1,1.5);Oval(d,"#FFFBE6",49,51,1,1.5);
            Oval(d,"#F4ADA0",22,62,5,3);Oval(d,"#F4ADA0",53,62,5,3);
            Figure(d,"M34,60 Q37,58 40,60 L37,63Z","#D07083","#D07083",1);
            Oval(d,"#FFFCF3",36,82,8,6);Oval(d,"#FFFCF3",55,82,8,6);
        }
        static void Ears(DrawingContext d)
        {
            d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,100,100));
            Figure(d,"M29,40 C2,7 24,-7 37,35 L44,36 C50,-5 76,-4 55,45Z","#FFF9EC","#765359",2.5);
            Figure(d,"M31,34 Q16,3 34,34 M48,34 Q61,3 52,35","#F8B1A4","#F8B1A4",2);
        }
        void Piece(DrawingContext d,int item,double x,double y,double w,double h)
        {
            d.DrawEllipse(shade,null,new Point(x+w*.5,y+h-6),w*.62,17);
            d.DrawImage(items.Icon(item,visit.Home),new Rect(x,y,w,h));
        }
        void BackgroundScene(DrawingContext d)
        {
            d.PushClip(new RectangleGeometry(stage));
            if(Zone==1)
            {
                d.DrawImage(items.Room,stage);
                d.DrawImage(art.Aurora,new Rect(339,75,183,166));
                Piece(d,0,285,46,291,228);
                Piece(d,1,18,114,212,247);Piece(d,8,691,92,127,271);
                Piece(d,7,200,302,466,177);Piece(d,3,275,254,315,180);Piece(d,4,193,327,108,122);
                d.DrawRectangle(dusk,null,stage);d.DrawRectangle(blue,null,stage);
                d.DrawEllipse(warm,null,new Point(751,163),164,158);
                d.DrawEllipse(warm,null,new Point(379,364),278,137);
            }
            else if(Zone==0)
            {
                d.DrawImage(art.Grounds[visit.Buddy.Season],stage);
                d.PushClip(new RectangleGeometry(new Rect(0,291,864,195)));
                d.DrawImage(items.Room,new Rect(0,-75,864,561));d.Pop();
                var railing=new LinearGradientBrush(Color.FromRgb(255,230,187),Color.FromRgb(164,94,58),0);
                var rim=new Pen(PlayArt.Ink("#945A37"),1.8);
                for(int i=0;i<12;i++)
                {
                    double x=26+72*i;
                    d.DrawRoundedRectangle(railing,rim,new Rect(x,186,19,123),5,5);
                    d.DrawEllipse(shade,null,new Point(x+10,311),27,5);
                }
                d.DrawRoundedRectangle(new LinearGradientBrush(Color.FromRgb(255,220,162),Color.FromRgb(179,109,58),90),
                    rim,new Rect(-4,184,873,22),4,4);
                d.DrawRectangle(PlayArt.Ink("#99FFFAD4"),null,new Rect(0,186,864,4));
                Piece(d,7,276,319,315,130);
                for(int i=0;i<4;i++)
                {
                    Rect r=pots[i];
                    int growth=i==0?visit.Home.Stage:visit.D.Habitat.Plants[i-1].Stage;
                    d.DrawEllipse(shade,null,new Point(r.X+r.Width*.5,r.Bottom-7),r.Width*.6,18);
                    d.DrawImage(items.Bloom(i,growth),r);
                }
            }
            else
            {
                d.DrawImage(art.Aurora,stage);
                Piece(d,7,243,328,371,135);Piece(d,12,576,197,157,212);
                Piece(d,11,72,316,182,141);
                d.DrawRectangle(PlayArt.Ink("#3025367C"),null,new Rect(0,310,864,176));
                d.DrawEllipse(warm,null,new Point(166,328),100,81);
            }
            d.Pop();
        }
        internal bool FoxHit(Point p){return (p-new Point(430,325)).Length<83;}
        internal bool GuestHit(Point p){return since>=0 && (p-visitor).Length<56;}
        internal int PotHit(Point p)
        {
            for(int i=3;i>=0;i--)if(pots[i].Contains(p))return i;
            return -1;
        }
        internal void Invite()
        {
            if(Visiting)again=now;
            else since=now;
            Play(Zone==2?Move.Flutter:Move.Wave);
        }
        internal void Play(Move next)
        {
            motion=next;age=0;InvalidateVisual();
        }
        internal void Advance(double dt)
        {
            now+=dt;age+=dt;
            if(motion!=Move.Idle && !Tucked && age*1000>Animation.Get(motion).Duration)Play(Move.Idle);
            InvalidateVisual();
        }
        static void Star(DrawingContext d,Point p,double a)
        {
            d.DrawEllipse(warm,null,p,2.9*a,2.9*a);
            d.DrawEllipse(glint,null,p,.24*a,a);
            d.DrawEllipse(glint,null,p,a,.24*a);
        }
        void Visitor(DrawingContext d)
        {
            if(since<0)return;
            double t=now-since,u=Math.Max(0,1-t/1.8);
            Point p=perch;
            if(Zone==0){p.X-=321*u*u;p.Y-=106*u+8*u*Math.Sin(t*11);}
            if(Zone==1){p.X+=311*u*u;p.Y-=Math.Abs(Math.Sin(3*Math.PI*u))*58;}
            if(Zone==2){p.X+=374*u*u+94*Math.Sin(t*1.3);p.Y+=28*Math.Cos(t*3.6)-67*u;}
            double play=now-again;
            if(play<1.2)
            {
                // A second greeting starts from the visitor's current pose.
                double arc=Math.Sin(Math.PI*play/1.2);
                p.Y-=arc*arc*(Zone==0?46:25);p.X+=arc*arc*(Zone==1?-33:38);
            }
            visitor=p;
            double bounce=1+.021*Math.Sin(4*t);
            d.PushTransform(new TranslateTransform(p.X,p.Y));
            d.PushTransform(new ScaleTransform(1,bounce));
            if(Zone==2)
            {
                d.DrawEllipse(warm,null,new Point(),60,57);
                d.PushTransform(new ScaleTransform(.73+.25*Math.Sin(12*t),1));
                d.DrawImage(PlayArt.Get(1),new Rect(-39,-39,78,78));d.Pop();
            }
            else
            {
                double w=Zone==0?72:104;
                var rect=new Rect(-w/2,-w/2,w,w);
                if(Zone==1)
                {
                    d.DrawEllipse(shade,null,new Point(0,42),54,12);
                    d.PushTransform(new RotateTransform(5*Math.Sin(3*t),-9,-14));
                    d.DrawImage(ears,rect);d.Pop();
                }
                d.DrawImage(guest,rect);
                if(Zone==0)
                {
                    d.PushTransform(new RotateTransform((u>0 || play<1.2?40:6)*Math.Sin(t*(u>0 || play<1.2?21:6)),-6,6));
                    d.DrawImage(wing,rect);d.Pop();
                }
            }
            d.Pop();d.Pop();
        }
        void Paint(DrawingContext d)
        {
            d.DrawImage(background,stage);
            if(Zone==2)
            {
                for(int i=0;i<12;i++)Star(d,new Point(109+i*63,20+(i*109)%164),2.9+1.9*Math.Cos(now*2+i));
                if(motion==Move.Wish)for(int i=0;i<3;i++)
                {
                    double k=(age-.46*i)/1.8;if(k<=0 || k>=1)continue;
                    var p=new Point(258+i*125+261*k,16+146*k);
                    d.PushOpacity(Math.Sin(k*Math.PI));
                    d.DrawLine(new Pen(glint,1.8),p-new Vector(60,34),p);
                    Star(d,p,9);d.Pop();
                }
            }
            if(Zone==1)d.DrawEllipse(warm,null,new Point(750,163),89+Math.Sin(now)*6,83);
            var buddy=visit.Buddy;
            double w=192,h=208-(buddy.Book.Seven.Motion?1.75*(1-Math.Cos(now*1.75)):0);
            double bottom=Zone==1?392:425;
            d.DrawEllipse(shade,null,new Point(432,bottom-10),96,17);
            long ms=(long)(age*1000);
            Frame f=Tucked && ms>Animation.Get(Move.Quilt).Duration?new Frame(43,4+(int)(age*.5)%2):Animation.At(motion,ms);
            var actor=art.DawnLook(f,buddy,false);
            d.DrawImage(actor,new Rect(432-w*.5,bottom-h,w,h));
            Visitor(d);
        }
        protected override void OnRender(DrawingContext d){Paint(d);}
        internal BitmapSource Portrait()
        {
            var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen())Paint(dc);
            var bmp=new RenderTargetBitmap(1728,972,192,192,PixelFormats.Pbgra32);
            bmp.Render(visual);bmp.Freeze();return bmp;
        }
    }
}
