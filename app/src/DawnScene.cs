using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal sealed class DawnScene:FrameworkElement
    {
        readonly Sprites art;
        readonly Companion fox;
        readonly Gaze gaze=new Gaze();
        readonly BitmapSource landscape;
        readonly int zone;
        int task=-1;
        int trial=-1,accessories,trialWear108;
        internal int ThemeId {get{return trial<0?fox.D8.Theme:trial;}}
        int AccessoryId {get{return trial<0?fox.D8.Style:accessories;}}
        internal void TryOn(int theme,int style,int wear=0){trial=theme;accessories=style;trialWear108=wear;InvalidateVisual();}
        long Duration95{get{return task==9?16000:task==7 || task==8?8500:task==6?6800:5200;}}
        bool atlasSeen;
        int lap;
        bool perform105,painted105;
        readonly Random occasions105=new Random();
        Point last105=new Point(270,293),from105;
        double resume105;
        Sprites.TownLap105 lap105;
        internal bool TryAtlas100(long elapsed)
        {
            if(atlasSeen || zone!=6 || elapsed<8000 || Acting && task!=9 || !Town95.IsScientist(ThemeId))return false;
            atlasSeen=true;Act(8,Move.Present);fox.Egg100(8);return true;
        }
        internal void StartRoute100()
        {
            if(Acting)return;
            if(painted105 && lap==0)lap++;
            lap++;
            perform105=zone!=1 && ThemeId>0 && fox.AllowDress105 && occasions105.Next(3)==0;
            Act(9,Move.Idle);
        }
        internal void StopRoute100(){if(task==9)Act(-1,Move.Idle);}
        internal bool Acting {get{return task!=-1 && SceneTime-start<Duration95;}}
        internal bool Wishing {get{return zone==5 && (task==2 || task==7) && Acting;}}
        bool meteorShown,reportShown;
        internal bool TryReport()
        {
            if(reportShown || zone!=1 || !Town95.IsScientist(ThemeId))return false;
            reportShown=true;Act(6,Move.Read);fox.Egg95(3);return true;
        }
        internal bool TryMeteor(long elapsed)
        {
            if(meteorShown || zone!=5 || elapsed<12000 || Acting && task!=9)return false;
            meteorShown=true;Act(7,Move.Wish);fox.Egg95(5);return true;
        }
        Point? focus;
        Point wish;
        long wishedAt=-1;
        internal bool MakeWish(Point p)
        {
            if(!Wishing)return false;
            wish=new Point(Desktop.Clamp(p.X,25,515),Desktop.Clamp(p.Y,28,300));
            wishedAt=SceneTime;InvalidateVisual();return true;
        }
        internal void LookToward(Point? p)
        {
            focus=p;
            if(!p.HasValue)gaze.Reset();
            InvalidateVisual();
        }
#if VERIFY
        // Legacy compatibility check for the first eight original atlas rows.
        internal static Frame TownFrame(int suit,int action,long ms)
        {
            int pose=0;
            if(ms>=0 && ms<5200 && action>=0)
            {
                switch(action){
                    case 2:pose=3;break;
                    case 5:case 10:case 12:case 14:case 15:case 27:case 30:case 32:pose=1;break;
                    case 6:case 7:case 8:case 18:case 24:case 25:case 28:pose=2;break;
                    case 20:case 31:pose=4;break;
                    case 23:case 29:case 34:pose=ms>720?5:2;break;
                    case 1:case 9:case 16:pose=(ms%2400>=1350)?2:0;break;
                }
            }
            return suit>0 && suit<=8?new Frame(98+suit,pose):new Frame(0,ms%3100<135?2:1);
        }
#endif
        long start;
        Move move;
        static readonly Rect full=new Rect(0,0,540,330);
        static readonly Brush shade=new SolidColorBrush(Color.FromArgb(75,16,29,67));
        internal DawnScene(Sprites a,Companion pet,int i)
        {
            art=a;fox=pet;zone=i;landscape=i<6?a.Place8(zone):TownProps.Scene100(i);Width=540;Height=330;
            RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);
            Clip=new RectangleGeometry(full,18,18);start=Sprites.SampleTime;
        }
        internal void Act(int i,Move m)
        {
            from105=last105;
            double distance=(from105-new Point(270,293)).Length;
            resume105=painted105 && i!=9 && distance>2?.185+.0055*distance:0;
            move=m;task=i;start=SceneTime;wishedAt=-1;InvalidateVisual();
        }
        long SceneTime
        {
            get{
#if VERIFY
                if(fixedTime.HasValue)return fixedTime.Value;
#endif
                return Sprites.SampleTime;
            }
        }
#if VERIFY
        internal Point Mark105 {get{return last105;}}
        long? fixedTime;
        internal long? RigTime95;
        internal void FixedTime(long now){fixedTime=now;start=now;InvalidateVisual();}
        internal void SampleAt(long ms){start=SceneTime-ms;InvalidateVisual();}
#endif
        // Where a scene supplies a moving prop, use empty-paw art. The original
        // reading, meal and photo frames already contain a book, mug or camera.
        static Frame ScenePose(int id,long t,double u,Frame original)
        {
            switch(id){
                case 18:case 19:case 20:case 21:case 22:case 26:case 33:case 36:
                case 41:case 42:case 43:case 44:case 45:case 47:case 49:case 50:
                case 53:case 54:case 57:case 58:
                    return Animation.At(Move.Sniff,t);
                case 31:
                    if(u<=2.78)return Animation.At(Move.Sniff,t);
                    break;
            }
            return original;
        }
        internal static void SceneProp(DrawingContext d,int id,double u,double fade)
        {
            var l=new Point(-16,1);var r=new Point(16,1);
            switch(id){
                case 19:l.Y=-2+6*Math.Sin(u*6);r.Y=-2-6*Math.Sin(u*6);break;
                case 22:r.X=13+26*Town95.Smooth((u%3.4)%.85/.77);r.Y=-12+((int)(u/.85)%4)*5.5;break;
                case 24:r.X=26;r.Y=-3+3*Math.Sin(4*u);break;
                case 33:case 45:l.Y=r.Y=2-8*Town95.Smooth(1-Math.Cos(2.7*u));break;
            }
            TownProps.Held(d,id,u,fade,l,r);
        }
        protected override void OnRender(DrawingContext d)
        {
            long now=SceneTime;
            long t=now-start;double u=t/1000.0;
            d.DrawImage(landscape,full);
            var home=fox.Book.House;int sky=home.Sky(fox.Season);
            bool night=home.Night(fox.Night);
            if(night || sky==4)d.DrawRectangle(shade,null,full);
            // Keep the panorama free of foreground precipitation, including snapshots.
            if(zone<5 && fox.D8.Seasonal && (DateTime.Now.Month==12 || DateTime.Now.Month<=2 || DateTime.Now.Month==10))
                TownIndoor106.Lights(d);
            bool busy=task!=-1 && t>=0 && t<Duration95;
            bool route=busy && task==9;
            int id=!busy || route?-1:task==8?58:zone>=6?40+(zone-6)*3+task%3:Town95.Index(zone,task);
            int suit=ThemeId,parts=AccessoryId;
            bool calm=fox.D8.CalmRig || !fox.Book.Seven.Motion;
            double scale=calm?.43:1;
            long ambient=now;
#if VERIFY
            ambient=RigTime95??now;
#endif
            if(zone>=6)TownProps.Ambient100(d,zone,ambient*.001,calm);
            // Outdoor stills keep their original palette. Ease the ambient
            // light and ground ripples in and out with the action.
            if(zone==3 || zone==4){
                if(busy){
                    d.PushOpacity(Town95.Smooth(Math.Min(t/320.0,(Duration95-t)/480.0)));
                    TownProps.Air111(d,zone,sky,night,calm,ambient*.001);d.Pop();
                }
            }else TownProps.Air111(d,zone,sky,night,calm,ambient*.001);
            var step=TownStep105.Home;
            double phase=Duration95*.001;
            Move act=busy?move:Move.Idle;
            // Interrupting a walk or swing returns the performer to the centre
            // along the stage rather than teleporting it to a newly clicked prop.
            bool returning=resume105>0 && u<resume105;
            if(returning){
                step=TownStep105.Resume(from105,u/resume105,resume105);
                id=-1;act=Move.Idle;phase=resume105;route=false;busy=true;
            }else if(route){
                act=Town100.Route(d,zone,lap,calm,perform105,ref step,ref id,ref u,ref phase);
                if(act==Move.Dress && (!fox.AllowDress105 || suit==0))act=Move.Idle;
            }else if(busy && resume105>0){
                u=(u-resume105)*phase/(phase-resume105);
            }
            t=(long)(Math.Max(0,u)*1000);
            double envelope=busy?Town95.Smooth(Math.Min(u/.36,(phase-u)/.60)):0;
            double amplitude=envelope*scale;
            // The old book, diary and snow buttons use the same scene-aware
            // handling as their newer counterparts, never a floating duplicate.
            if(id==3)id=21;
            if(id==4)id=22;
            if(id==13)id=31;
            if(TownStep105.Pursuit(id))step=id==30?TownStep105.Trail(u,scale):TownStep105.Chase(id,u,phase,scale);
            double x=step.X,y0=step.Y;
            double tilt=step.Lean*scale,rise=0;
            double gx=busy?step.Look:focus.HasValue?Desktop.Clamp((focus.Value.X-x)/152,-1,1):0;
            double gy=!busy && focus.HasValue?Desktop.Clamp((focus.Value.Y-190)/119,-1,1):0;
            Frame f=Animation.At(act,t);
            if(id>=0 && id<18){
                d.PushOpacity(envelope);
                if(id==11){
                    double dx=amplitude*Math.Sin(2.8*u)*71;
                    x+=dx;y0-=amplitude*16+255-Math.Sqrt(255*255-dx*dx);
                    TownProps.Swing100(d,x,y0-7,1);}
                if(id==12){
                    x=270+137*Math.Sin((u-2.6)*.97)*amplitude;y0=293-(45-7*u)*amplitude;
                    tilt=amplitude*5*Math.Cos((u-2.6)*.97);
                }
                if(id==14){
                    double throwTime=u%1.32;
                    double q=Desktop.Clamp((throwTime<.26 && u>1.3?throwTime+.64:throwTime-.68)/.9,0,1);
                    double watch=Town95.Smooth((4.66-u)/.39);
                    double gather=throwTime<.26 && u>1.3?0:1-Town95.Smooth((throwTime-.26)/.38);
                    gx=watch*(.18+.82*q-.93*gather);gy=.64-4.8*q*(1-q);
                }
                d.Pop();
            }
            if(id>=40)Town100.Motion(d,id,u,amplitude,envelope,ref x,ref y0,ref tilt,ref rise,ref gx,ref gy);
            else if(id>=18)Town95.Pose(d,id,t,u,amplitude,envelope,scale,ref f,ref x,ref y0,ref tilt,ref rise,ref gx,ref gy);
            f=ScenePose(id,t,u,f);
            if(!busy && focus.HasValue){
                gaze.Sample(focus.Value.X-x,focus.Value.Y-190,now);
                if(gaze.Current>=0){
                    f=Frame.Look(gaze.Current);
                    if(suit>0){tilt=gx*(calm?1.4:3.6);rise-=gy*(calm?1:2.4);}
                }
            }else gaze.Reset();
            if(id>=0 && id<18){
                if(id==11)tilt=amplitude*6*Math.Sin(2.8*u);
                else if(id==15)tilt=-amplitude*(2.4+2.3*Math.Cos(3.7*u));
                else if(id==16)tilt=amplitude*(1.1+.55*Math.Cos(2.8*u));
                else if(id==17)tilt=1.9*amplitude*Math.Sin(1.52*u);
                else if(id!=10 && id!=12)tilt=amplitude*(zone==1?-1:1)*(1+1.4*Math.Sin(4*u));
                if(id==10 && u>.65)rise+=amplitude*11*Math.Pow(Math.Max(0,Math.Sin((u-.65)*3)),2);
            }
            last105=new Point(x,y0-rise);painted105=true;
            int wear=trial>=0?trialWear108:fox.Book.Wear,season=trial>=0?0:fox.Worn+1;
            var ink=TownInk105.Sample(act,id,step,f,t,u,phase,amplitude,gx,gy,suit,busy,fox.TouchEnabled102);
            bool hold=suit>0 && TownHands105.Carry(id) && envelope>.035;
            ImageSource image;
            if(hold){
                if(lap105==null || lap105.theme!=suit || lap105.style!=parts || lap105.wear!=wear)lap105=art.TownLap(suit,parts,wear);
                image=art.TownLook(lap105,ink);
            }else if(fox.TouchEnabled102 || step.Direction!=0)
                image=art.Resolve102(ink,suit,parts,wear,season,false,false);
            else image=trial>=0?art.ClassicLook(ink.key,suit,parts,wear):art.DawnLook(ink.key,fox,false);
            double floor=y0-8;
            if(zone<3)TownIndoor106.Back(d,zone,id,u,phase,envelope,x,y0,calm,suit);
            else if(zone<5)TownOutdoor106.Back(d,zone,id,u,phase,envelope,x,y0,calm,suit);
            else if(zone==5){
                TownCamp106.Back(d,id,u,ambient*.001,envelope,x,y0,calm);
                if((id==17 || id==37) && wishedAt>=0)
                    TownCamp106.Wish(d,wish,(now-wishedAt)*.001,envelope,calm);
            }else TownNew106.Back(d,zone,id,u,phase,envelope,x,y0,calm,suit);
            TownProps.Ground(d,x,floor,Math.Max(0,rise),zone);
            if(id==51 || id==55)TownProps.Front100(d,id,u,envelope,x,floor,Sprites.ClassicCut(suit),scale);
            TownProps.Landings111(d,zone,id,suit,sky,calm,step,u,phase,floor,envelope);
            var tiltPlane=new RotateTransform(tilt,x,floor);
            var grip=new Point(id==15?-11:10,-16);
            d.PushTransform(tiltPlane);
            d.DrawImage(image,new Rect(x-80,y0-173-rise,160,173));
            if(hold){
                d.PushTransform(new TranslateTransform(x-80,y0-173-rise));
                d.PushTransform(new ScaleTransform(160.0/192,173.0/208));
                TownHands105.Draw(d,lap105,id,u,envelope,amplitude,ref grip);
                d.Pop();d.Pop();
            }else if((id>=18 && suit==0) || id==26){
                d.PushTransform(new TranslateTransform(x,y0-46-rise));d.PushTransform(new ScaleTransform(.83,.83));
                SceneProp(d,id,u,envelope);
                d.Pop();d.Pop();
            }
            d.Pop();
            if(id>=40){if(id!=51 && id!=55)TownProps.Front100(d,id,u,envelope,x,floor,Sprites.ClassicCut(suit),scale);}
            else if(id>=18 && id!=29 && id!=31 && id!=34)TownProps.Foreground(d,id,u,envelope,x,floor);
            grip=tiltPlane.Transform(new Point(x+grip.X,y0-rise+grip.Y));
            if(zone<3)TownIndoor106.Front(d,zone,id,u,phase,envelope,x,y0,calm,suit);
            else if(zone<5)TownOutdoor106.Front(d,zone,id,u,phase,envelope,x,y0,calm,grip);
            else if(zone==5)TownCamp106.Front(d,id,u,envelope,x,y0,calm,grip);
            else TownNew106.Front(d,zone,id,u,phase,envelope,x,y0,calm,suit);
        }
        internal void Snap()
        {
            string dir=Path.Combine(InstallLocation.Root,
#if VERIFY
                "TownTest"
#else
                "小冰的记忆","家园相册"
#endif
            );
            Directory.CreateDirectory(dir);InvalidateVisual();UpdateLayout();
            var b=new RenderTargetBitmap(1620,990,288,288,PixelFormats.Pbgra32);b.Render(this);
            var p=new PngBitmapEncoder();p.Frames.Add(BitmapFrame.Create(b));
            using(var file=new FileStream(Path.Combine(dir,"小冰-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")+"-"+Guid.NewGuid().ToString("N").Substring(0,6)+".png"),FileMode.CreateNew))p.Save(file);
            fox.Book.Page.HousePhotos++;fox.Save();
        }
    }
}

