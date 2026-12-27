using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        WeakReference<RoomArt> interior;
        BitmapSource teddy;
        // A keepsake can outlive the room. Copy just the teddy tile, so a
        // photo doesn't pin a whole sheet of furniture or load a background.
        internal BitmapSource Teddy
        {
            get
            {
                if(teddy!=null)return teddy;
                RoomArt active;
                BitmapSource tile=interior!=null && interior.TryGetTarget(out active) ?
                    active.Icon(4,null) : new FormatConvertedBitmap(
                        new CroppedBitmap(Decode("Furniture.png"),new Int32Rect(320,320,320,320)),
                        PixelFormats.Pbgra32,null,0);
                var pixels=new byte[320*320*4];tile.CopyPixels(pixels,1280,0);
                teddy=BitmapSource.Create(320,320,96,96,PixelFormats.Pbgra32,null,pixels,1280);
                teddy.Freeze();return teddy;
            }
        }
        internal RoomArt Interior
        {
            get
            {
                RoomArt active;
                if(interior!=null && interior.TryGetTarget(out active))return active;
                using(var bg=Resource("Room.png"))
                using(var items=Resource("Furniture.png")) active=new RoomArt(bg,items);
                // RoomView holds a strong reference only while its window is in use.
                interior=new WeakReference<RoomArt>(active);
                return active;
            }
        }
    }
    internal sealed class RoomArt
    {
        internal readonly BitmapSource Room;
        readonly BitmapSource[] tiles=new BitmapSource[28];
        readonly uint[][] masks=new uint[28][];
        static readonly int[] tile={2,0,1,4,5,6,12,10,7,11,3,9,8,17,18};
        internal RoomArt(System.IO.Stream bg,System.IO.Stream set)
        {
            Room=BitmapFrame.Create(bg,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);Room.Freeze();
            var png=BitmapFrame.Create(set,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
            var pixels=new byte[320*320*4];
            for(int n=0;n<tiles.Length;n++)
            {
                if(n<17)
                {
                    var region=new CroppedBitmap(png,new Int32Rect((n%4)*320,(n/4)*320,320,320));
                    tiles[n]=new FormatConvertedBitmap(region,PixelFormats.Pbgra32,null,0);tiles[n].Freeze();
                }
                else tiles[n]=HabitatArt.Make(n,tiles[12]);
                tiles[n].CopyPixels(pixels,320*4,0);
                // Hit testing only uses the alpha threshold, so retain one bit per pixel.
                uint[] bits=masks[n]=new uint[(320*320)/32];
                for(int j=0;j<320*320;j++)
                    if(pixels[j*4+3]>=32)bits[j>>5]|=1u<<(j&31);
            }
        }
        static int Pot(int kind,int size){return kind==0 || size<2?12+size:19+3*(kind-1)+size-2;}
        internal BitmapSource Bloom(int kind,int size){return tiles[Pot(kind,size)];}
        static int Tile(int i,HouseState h){return i==6?Pot(h.Species,h.PlantStage):tile[i];}
        internal BitmapSource Icon(int i,HouseState h){return tiles[Tile(i,h)];}
        internal bool Contains(int i,HouseState h,Point p)
        {
            var r=h.Bounds(i);
            if(h.Angle(i)!=0)p=h.Spin(i).Inverse.Transform(p);
            if(!r.Contains(p))return false;
            int x=(int)((p.X-r.X)*319/r.Width),y=(int)((p.Y-r.Y)*319/r.Height);
            int pIndex=y*320+x;
            return (masks[Tile(i,h)][pIndex>>5] & (1u<<(pIndex&31)))!=0;
        }
    }


    internal sealed class RoomView:FrameworkElement
    {
        readonly Sprites art;
        internal readonly HouseVisit Visit;
        internal Decorator Edit;
        internal HouseState Plan {get{return Edit==null?Visit.Home:Edit.Draft;}}
        internal int Hover=-1;
        internal bool Clean;
        readonly RoomArt assets;
        static readonly Geometry panes=Geometry.Parse("M110,46 L153,46 153,149 71,149 Z M167,46 L210,46 249,149 167,149 Z M71,163 L153,163 153,262 71,262 Z M167,163 L249,163 249,262 167,262 Z");
        static readonly Geometry tucked=Geometry.Parse("M-80,-120 L288,-120 288,31 202,31 C185,41 172,66 130,75 Q100,83 57,78 C27,76 21,62 0,43 L-80,43 Z");
        static readonly int[] twinkle={19,20,61,34,96,29,133,30,166,20,225,22,267,34,312,33,349,27,382,15,393,27,424,35,465,35,500,29,532,34,575,31,619,25,651,17,706,22,733,27,748,35,775,33,802,34,822,29,848,19};
        static readonly Rect frame=new Rect(0,0,864,486);
        static readonly RectangleGeometry roomClip=new RectangleGeometry(frame);
        static RoomView()
        {
            panes.Freeze();tucked.Freeze();roomClip.Freeze();
            select.Freeze();edge.Freeze();rain.Freeze();
        }
        static readonly Brush glow=Fade(255,191,88,180), pool=Fade(255,193,113,118), shade=Fade(79,40,21,135);
        static readonly Brush mist=Solid(174,198,213,126),fog=Solid(63,90,135,45),sunset=Solid(233,120,50,32);
        static readonly Brush dusk=Solid(22,31,72,133),cloud=Solid(46,92,117,86);
        static readonly Brush shine=Solid(255,247,200,217),drop=Solid(89,185,227,237);
        static readonly Pen select=new Pen(Solid(249,255,253,247),2.5), edge=new Pen(Solid(19,112,94,250),5);
        static readonly Pen rain=new Pen(Solid(243,250,255,207),2);
        static readonly Brush halo=Fade(255,246,188,145);
        static Brush Solid(byte r,byte g,byte b,byte a)
        {
            var brush=new SolidColorBrush(Color.FromArgb(a,r,g,b));brush.Freeze();return brush;
        }
        static Brush Fade(byte r,byte g,byte b,byte a)
        {
            var brush=new RadialGradientBrush(Color.FromArgb(a,r,g,b),Color.FromArgb(0,r,g,b));brush.Freeze();return brush;
        }
        internal RoomView(Sprites sprites,HouseVisit visit)
        {
            art=sprites;assets=sprites.Interior;Visit=visit;
            Width=864;Height=486;ClipToBounds=true;
            RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);
        }
        internal int Pick(Point p)
        {
            var h=Plan;var order=h.Order(Visit.D.Points);
            if(Edit!=null && Edit.Selected>=0 && h.Visible(Edit.Selected,Visit.D.Points) && assets.Contains(Edit.Selected,h,p))return Edit.Selected;
            for(int j=order.Count-1;j>=0;j--)
            {
                int i=order[j];
                if(Edit==null && Visit.Standing(i) && (i==5 || i==4))continue;
                if(assets.Contains(i,h,p))return i;
            }
            return -1;
        }
        internal bool OnPet(Point p)
        {
            var r=PetRect();double u=(p.X-r.X)/r.Width-.5,v=(p.Y-r.Y)/r.Height-.56;
            return Edit==null && u*u/.126+v*v/.201<=1;
        }
        void Landscape(DrawingContext dc,Rect r,bool night)
        {
            dc.PushTransform(new TranslateTransform(r.X,r.Y));dc.PushTransform(new ScaleTransform(r.Width/320,r.Height/320));
            dc.PushClip(panes);
            int season=Visit.Buddy.Season,sky=Plan.Sky(season);
            var outside=new Rect(-48,25,416,249);
            int landscape=sky==3?3:sky==2?0:season==3&&Plan.Weather==1?1:season;
            dc.DrawImage(night && sky!=2?art.Aurora:art.Grounds[landscape],outside);
            if(sky==2)dc.DrawRectangle(cloud,null,outside);
            if(sky==2 && night) dc.DrawRectangle(dusk,null,outside);
            double t=Visit.Time;
            if(sky==4)
            {
                dc.DrawRectangle(mist,null,outside);
                for(int j=0;j<7;j++)
                {
                    double cx=(j*77+t*(8+j%3))%470-80,cy=79+j%3*28;
                    dc.DrawEllipse(mist,null,new Point(cx,cy),76,18);
                    dc.DrawEllipse(mist,null,new Point(cx+7,cy-9),41,25);
                }
            }
            for(int n=0;(sky==2 || sky==3) && n<35;n++)
            {
                double y=25+(n*63.47+t*(sky==2?226:21+n%5*3))%254;
                double x=66+(n*53.7)%190+6*Math.Sin(n*1.3+t);
                if(sky==2) dc.DrawLine(rain,new Point(x,y),new Point(x-4,y+15));
                if(sky==3)dc.DrawEllipse(Brushes.White,null,new Point(x,y),1+(n%3)*.88,1+(n%3)*.88);
            }
            dc.Pop();dc.Pop();dc.Pop();
        }
        ImageSource FramedPhoto()
        {
            var pages=Visit.D.Pages;
            for(int n=pages.Count-1;n>=0;n--)
                if(pages[n].Photo)return art.DayLook(pages[n]);
            return art.DawnLook(new Frame(3,2),Visit.Buddy,false);
        }
        void Furniture(DrawingContext dc,int i,bool night)
        {
            HouseState h=Plan;var r=h.Bounds(i);
            if(Edit==null && Visit.Standing(i) && (i==4||i==5))return;
            if(!Furnishings.Wall(i))
                dc.DrawEllipse(shade,null,new Point(r.X+r.Width*.5,r.Bottom-5),r.Width*.62,i==7?21:12);
            if(h.Angle(i)!=0)dc.PushTransform(h.Spin(i));
            dc.DrawImage(assets.Icon(i,h),r);
            if(i==0) Landscape(dc,r,night);
            if(i==13)HabitatArt.Swim(dc,r,Visit.Time);
            if(i==9)
            {
                dc.DrawImage(FramedPhoto(),new Rect(r.X+.207*r.Width,r.Y+.172*r.Height,r.Width*.59,r.Height*.63));
            }
            if(h.Angle(i)!=0)dc.Pop();
        }
        Rect PetRect()
        {
            Point p=Visit.Here;
            double w=154+(p.Y-400)*.13;
            if(Visit.Standing(5))w=190;
            if(Visit.Standing(3))w=167*Plan.Bounds(3).Width/Furnishings.Width[3];
            if(Visit.Standing(0))w=162;
            double h=w*208/192.0;
            double bob=0;
            if(Visit.Buddy.Book.Seven.Motion){
                if(Visit.Walking)bob=5*Math.Pow(Math.Sin(Visit.Age*11),2);
                if(Visit.Motion==Move.Idle)h+=1.7*Math.Sin(Visit.Age*2.6);
                if(Visit.Standing(0))bob+=Visit.Pose.Column==3?4:0;
            }
            return new Rect(p.X-w/2,p.Y-h+5-bob,w,h);
        }
        void DrawPet(DrawingContext dc)
        {
            var buddy=Visit.Buddy;
            var actor=art.DawnLook(Visit.Pose,buddy,false);
            var h=Plan;var p=Visit.Here;var r=PetRect();
            if(Visit.Standing(3))
            {
                var bed=h.Bounds(3);
                var cover=tucked.Clone();
                var fitted=new TransformGroup();
                fitted.Children.Add(new ScaleTransform(bed.Width/208,bed.Height/117));
                fitted.Children.Add(new TranslateTransform(bed.X,bed.Y));
                fitted.Children.Add(h.Spin(3));cover.Transform=fitted;
                dc.PushClip(cover);
            }
            else dc.DrawEllipse(shade,null,new Point(p.X,p.Y-4),r.Width*.49,13);
            if(Visit.Mirror)dc.PushTransform(new ScaleTransform(-1,1,p.X,0));
            dc.DrawImage(actor,r);
            if(Visit.Mirror)dc.Pop();
            if(Visit.Standing(3))dc.Pop();
            if(Visit.Motion==Move.Can && Visit.Age>1.47 && Visit.Age<3.33)
            {
                double sign=Visit.Mirror?-1:1;
                double x0=p.X-24*sign;
                double y0=p.Y-(Visit.Pose.Column==4?14:26);
                if(buddy.D8.Theme>0){
                    // The dressed can's tilted spout sits at (66,181) in
                    // the native frame, including both downstrokes.
                    x0=p.X-30*r.Width/192*sign;
                    y0=r.Top+181*r.Height/208;
                }
                for(int j=0;j<7;j++)
                {
                    double f=(Visit.Age*1.72+j/7.0)%1;
                    var q=new Point(x0+(h.X[6]-x0+11*sign)*f,y0+(h.Y[6]-38-y0)*f-41*f*(1-f));
                    dc.DrawEllipse(drop,null,q,2.2,3.2);
                    dc.DrawEllipse(Brushes.White,null,new Point(q.X-1,q.Y-1),.85,1.25);
                }
            }
            if((Visit.Motion==Move.Quilt && Visit.Age>2.8) || (Visit.Motion==Move.Cozy && Visit.Age>3.55) || Visit.Motion==Move.Wish)
            {
                for(int k=0;k<3;k++)
                {
                    double f=(Visit.Age*.42+k/3.0)%1;
                    Star(dc,p.X+57+Math.Sin(f*5)*12,p.Y-111-60*f,4+2*f,Math.Sin(f*Math.PI));
                }
            }
        }
        void Star(DrawingContext dc,double x,double y,double a,double strength)
        {
            dc.PushOpacity(strength);
            dc.DrawEllipse(glow,null,new Point(x,y),a*2.4,a*2.4);
            dc.DrawEllipse(shine,null,new Point(x,y),a*.31,a);
            dc.DrawEllipse(shine,null,new Point(x,y),a,a*.3);dc.Pop();
        }
        void Lights(DrawingContext dc,bool night)
        {
            var h=Plan;int points=Visit.D.Points;double t=Visit.Time;
            if(night)
            {
                dc.DrawRectangle(dusk,null,frame);
                for(int j=0;j<twinkle.Length;j+=2)
                {
                    var light=new Point(twinkle[j],twinkle[j+1]);
                    double spread=21+5*Math.Sin(t*1.5+j*1.7);
                    dc.DrawEllipse(glow,null,light,spread,spread);
                    dc.DrawEllipse(shine,null,light,3.1,3.4);
                }
                Star(dc,189,40,8,.75+.23*Math.Cos(t));
                Star(dc,676,40,8,.75+.23*Math.Sin(t));
            }
            if(h.Sky(Visit.Buddy.Season)==4)dc.DrawRectangle(fog,null,frame);
            if(h.Light==0 && Visit.Buddy.LifePeriod==4)dc.DrawRectangle(sunset,null,frame);
            if(h.Visible(2,points))
            {
                double size=90+6*Math.Sin(6.73*t)+5*Math.Sin(11.1*t);
                var pt=Anchor(h,2,48);
                dc.DrawEllipse(pool,null,pt,size*1.85,size*1.65);
                dc.DrawEllipse(glow,null,pt,size*.62,size*.6);
                for(int j=0;j<6;j++)
                {
                    double f=(t*.56+j*.41)%1;
                    dc.PushOpacity(1-f);
                    dc.DrawEllipse(shine,null,new Point(pt.X-26+j*10+4*Math.Sin(t+j),pt.Y+12-45*f),1.4,2.3);
                    dc.Pop();
                }
            }
            if(h.Visible(8,points))
            {
                var pt=Anchor(h,8,129);
                dc.DrawEllipse(night?glow:halo,null,pt,night?160:70,night?157:67);
                dc.DrawEllipse(halo,null,pt,48,51);
            }
            if(h.Visible(0,points) && !night && h.Sky(Visit.Buddy.Season)==1)
                dc.DrawEllipse(halo,null,new Point(h.X[0],h.Y[0]-70),147,120);
            if(h.Visible(6,points) && h.PlantStage==4) Star(dc,h.X[6]+30,h.Y[6]-110,6,.56+.42*Math.Cos(t*2));
        }
        static Point Anchor(HouseState h,int i,double offset)
        {
            var r=h.Bounds(i);var pt=new Point(r.X+r.Width*.5,r.Bottom-r.Height*offset/Furnishings.Height[i]);
            return h.Angle(i)==0?pt:h.Spin(i).Transform(pt);
        }
        // The shell and furniture are still most of the time. Cache only
        // those layers at monitor scale. Exports render the original assets.
        BitmapSource shell,objects,inFront;
        ImageSource portraitAtRender;
        HouseState planAtRender;
        int posesAtRender,pointsAtRender,pixelWidth,potAtRender;
        BitmapSource Layer(double scale,bool background,bool foreground=false)
        {
            var visual=new DrawingVisual();
            RenderOptions.SetBitmapScalingMode(visual,BitmapScalingMode.HighQuality);
            using(var dc=visual.RenderOpen())
            {
                if(background) dc.DrawImage(assets.Room,frame);
                else
                {
                    bool afterTank=false;
                    foreach(int i in Plan.Order(Visit.D.Points))
                    {
                        if(i==13){afterTank=true;continue;}
                        if(i!=0 && foreground==afterTank)Furniture(dc,i,false);
                    }
                }
            }
            var bmp=new RenderTargetBitmap((int)Math.Round(864*scale),(int)Math.Round(486*scale),96*scale,96*scale,PixelFormats.Pbgra32);
            bmp.Render(visual);bmp.Freeze();return bmp;
        }
        void Backdrop(DrawingContext dc,bool night)
        {
            var h=Plan;
            var source=PresentationSource.FromVisual(this);
            double scale=source==null?1:Math.Min(2,source.CompositionTarget.TransformToDevice.M11);
            int width=(int)Math.Round(864*scale);
            if(shell==null || width!=pixelWidth)
            {
                shell=Layer(scale,true);pixelWidth=width;objects=null;
            }
            int pose=Visit.Standing(4)?4:Visit.Standing(5)?5:0;
            // The picture frame lives in the furniture bitmap. Refresh it when
            // a new portrait is pinned or the unpinned fallback changes outfits.
            var photo=h.Visible(9,Visit.D.Points)?FramedPhoto():null;
            if(objects==null || portraitAtRender!=photo || posesAtRender!=pose || pointsAtRender!=Visit.D.Points ||
                potAtRender!=h.Species*5+h.PlantStage || !h.SamePlan(planAtRender))
            {
                objects=Layer(scale,false);posesAtRender=pose;portraitAtRender=photo;
                inFront=h.Visible(13,Visit.D.Points)?Layer(scale,false,true):null;
                pointsAtRender=Visit.D.Points;planAtRender=h.Copy();potAtRender=h.Species*5+h.PlantStage;
            }
            dc.DrawImage(shell,frame);
            if(h.Visible(0,Visit.D.Points))Furniture(dc,0,night);
            dc.DrawImage(objects,frame);
            if(inFront!=null)
            {
                Furniture(dc,13,night);
                dc.DrawImage(inFront,frame);
            }
            if(h.Visible(Hover,Visit.D.Points))
            {
                var r=h.Bounds(Hover);
                dc.PushOpacity(.34);
                dc.DrawEllipse(halo,null,new Point(r.X+r.Width*.5,r.Y+r.Height*.61),r.Width*.64,r.Height*.65);
                dc.Pop();
            }
        }
        internal void Paint(DrawingContext dc)
        {
            dc.PushClip(roomClip);
            var h=Plan; bool night=h.Night(Visit.Buddy.Night);
            if(Edit==null && !Clean)Backdrop(dc,night);
            else
            {
                dc.DrawImage(assets.Room,frame);
                foreach(int i in h.Order(Visit.D.Points))Furniture(dc,i,night);
            }
            Lights(dc,night);
            if(Edit==null)DrawPet(dc);
            else
            {
                int item=Edit.Selected;
                if(h.Visible(item,Visit.D.Points))
                {
                    Rect r=h.Bounds(item);
                    if(h.Angle(item)!=0)dc.PushTransform(h.Spin(item));
                    if(item==6 && h.PlantStage<3){double cut=r.Height*(h.PlantStage==0?.52:h.PlantStage==1?.32:.20);r.Y+=cut;r.Height-=cut;}
                    r.Inflate(3,3);
                    dc.DrawRoundedRectangle(null,edge,r,12,12);
                    dc.DrawRoundedRectangle(null,select,r,12,12);
                    for(int j=0;j<4;j++)dc.DrawEllipse(Brushes.White,select,new Point(j%2==0?r.Left+7:r.Right-7,j<2?r.Top+6:r.Bottom-6),2.4,2.4);
                    if(h.Angle(item)!=0)dc.Pop();
                }
            }
            dc.Pop();
        }
        protected override void OnRender(DrawingContext dc){Paint(dc);}
        internal BitmapSource Portrait(double scale)
        {
            var visual=new DrawingVisual();
            RenderOptions.SetBitmapScalingMode(visual,BitmapScalingMode.HighQuality);
            Clean=true;
            try {using(var dc=visual.RenderOpen()){Paint(dc);}} finally {Clean=false;}
            var bmp=new RenderTargetBitmap((int)(864*scale),(int)(486*scale),96*scale,96*scale,PixelFormats.Pbgra32);
            bmp.Render(visual);bmp.Freeze();return bmp;
        }
    }
}
