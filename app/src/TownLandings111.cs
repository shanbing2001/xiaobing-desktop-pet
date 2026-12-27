using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    internal static partial class TownProps
    {
        const double drawScale111=160.0/192;
        static readonly Geometry petal111=Shape("M-5,0 Q-3,-5 1,-3 Q4,-3 5,-1 L3,0 L5,1 Q-1,5 -5,0Z");
        static readonly Pen petalEdge111=Stroke(Paint(0xffddd6),.72),grass111=Stroke(Paint(0xb0c879),.9);
        static readonly Brush drift111=Paint(0xde6583),meadow111=Paint(0x6da776);

        // The footprints are stage points at impact, never offsets attached
        // to a moving actor. Use the art's quarter-cycle contact order for
        // all eight four-paw outfits and the half-cycle for the other cuts.
        internal static Point Pad111(TownStep105 m,int suit,int n,out double age)
        {
            int cut=Sprites.ClassicCut(suit),dir=m.Bearing111;
            bool four=Sprites.FourPaws103(cut);
            double cycle=Sprites.Cycle103(cut),distance=n*cycle*drawScale111/(four?4:2);
            int frame=n*(four?4:8)&15;
            bool near=frame<8,hind=frame%8==0;
            double s=Math.Max(.045,TownStep105.Time111(distance/m.Length111));
            age=(m.Progress111-s)*m.Duration111;
            int fold=TownStep105.Gather111(s);
            Point toe;
            if(four)toe=Sprites.Foot111(suit,frame,0,near,hind,fold);
            else{
                double baseX=cut==3 || cut==4?95:cut==7?106:cut==2?102:105;
                double step=cycle*.25+(9.2-cycle*.25)*fold/8;
                toe=new Point(baseX+2+step+3,near?194:192);
            }
            double origin=m.X-m.Distance*dir;
            return new Point(origin+dir*(distance+(toe.X-96)*drawScale111),
                (toe.Y-194)*173/208+(near?1:-1));
        }
        internal static bool Grounded111(int id,double at,double phase,double scale)
        {
            if(id!=10 && id!=55)return true;
            double h=id==55?24*Math.Pow(Math.Sin(4.6*at),2):
                at<.65?0:11*Math.Pow(Math.Max(0,Math.Sin((at-.65)*3)),2);
            return h*scale*Town95.Smooth(Math.Min(at/.36,(phase-at)/.60))<2;
        }
        internal static void Landings111(DrawingContext d,int zone,int id,int suit,int weather,bool quiet,
            TownStep105 step,double u,double phase,double floor,double fade)
        {
            if(suit==0 || step.Length111<2 || floor<282)return;
            bool four=Sprites.FourPaws103(Sprites.ClassicCut(suit));
            if((id==30 || id==51) && !four)return; // original pairs of impressions / spray
            bool trail=id==30,chase=TownStep105.Pursuit(id);
            double scale=quiet?.43:1;
            int legs=trail?2:chase?3:1;
            d.PushOpacity(chase?fade:Town95.Smooth((1-step.Progress111)/.18));
            for(int i=0;i<legs;i++){
                var m=trail?TownStep105.TrailLeg111(u,scale,i):
                    chase?TownStep105.ChaseLeg111(id,u,phase,scale,i):step;
                if(m.Progress111<=.045 || !trail && (m.Progress111-1)*m.Duration111>.72)continue;
                double stride=Sprites.Cycle103(Sprites.ClassicCut(suit))*drawScale111/(four?4:2);
                for(int n=(int)(m.Distance/stride);n>=0;n--){
                    double age;
                    Point pad=Pad111(m,suit,n,out age);
                    if(age<0 || m.Progress111-age/m.Duration111>=.955)continue;
                    if(!trail && age>.72)break;
                    if(!Grounded111(id,u-age,phase,scale))continue;
                    int dir=m.Bearing111;
                    double x=pad.X,y=floor+pad.Y;
                    if(trail){
                        // Separate the outward and return tracks by half a
                        // paw. Preserve the impressions until the clip fades.
                        Footprint(d,x,y+dir*4,dir*83,Town95.Smooth(age/.1));
                    }
                    if(age>.72 || quiet)continue;
                    double p=age/.72;
                    d.PushOpacity(Town95.Smooth((1-p)*1.7)*Town95.Smooth(age/.06));
                    Impact111(d,x,y,dir,p,n,zone,id,weather);
                    d.Pop();
                }
            }
            d.Pop();
        }
        static void Impact111(DrawingContext d,double x,double y,int dir,double p,int n,int zone,int id,int weather)
        {
            double arc=4*p*(1-p),dx=dir*(4+17*p);
            if(zone==4){
                for(int i=0;i<3;i++)
                    Dot(d,i==1?ice:snow,x-dx*(1+i*.29),y-(9+5*i)*arc,(2.4-i*.38)*(1-.6*p));
                return;
            }
            if(zone==2 || id==51 || (zone==3 || zone==8 || zone==9) && weather==2){
                double size=id==51?1:.53;
                d.DrawEllipse(null,starline,new Point(x,y+1),3+33*p*size,1+5*p*size);
                for(int i=0;i<(id==51?5:2);i++){
                    double xx=x-dx*(1+.39*i),yy=y-(17+8*(i%3))*arc*size;
                    Dot(d,i%2==0?ice:sky,xx,yy,(2.9-.24*i)*(1-.55*p)*size,stitch);
                }
            }
            if(zone==8 || zone==3){
                if((n&1)!=0)return;
                d.PushTransform(new TranslateTransform(x-dx*1.5,y-arc*(n%4==0?19:26)));
                d.PushTransform(new RotateTransform(37*n+218*dir*p));
                d.DrawGeometry(zone==8?drift111:meadow111,zone==8?petalEdge111:grass111,petal111);
                d.Pop();d.Pop();
            }else if(zone==9 && id!=51 && weather!=2){
                Footprint(d,x,y,dir*84,.48,true);
            }else if(zone==5 || zone==11){
                d.DrawEllipse(zone==11?moonlight111:sunlight111,null,new Point(x,y),20,6);
                if(n%2==0)Spark(d,x-dx*1.32,y-arc*(zone==11?23:12),.46*arc);
            }else if(zone==6 || zone==7){
                d.DrawEllipse(lightning111,null,new Point(x,y),15,5);
                d.DrawEllipse(null,zone==6?thread:starline,new Point(x,y),4+19*p,1+4*p);
            }else if(zone==0 || zone==1 || zone==10){
                d.PushOpacity(.68);
                d.DrawEllipse(sunlight111,null,new Point(x,y),18,4);
                d.Pop();
            }
        }
    }
}
