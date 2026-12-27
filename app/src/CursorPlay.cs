using System;
using System.Windows;
using System.Windows.Input;
using Forms=System.Windows.Forms;

namespace Xiaobing
{
    // One near-horizontal sweep, in sprite units. No pointer history or hooks.
    internal sealed class CursorPass
    {
        long next, last, start, crossed;
        int direction;
        double high, y0;
        bool through;

        internal void Reset()
        {
            direction=0; through=false; crossed=-1;
        }

        internal bool Sample(double x,double y,long t)
        {
            if(t<next || Math.Abs(x)>400 || Math.Abs(y)>84) { Reset();return false; }
            if(t-last>210 || t<last) Reset();
            last=t;
            if(direction==0)
            {
                if(Math.Abs(x)<100 || Math.Abs(x)>300) return false;
                direction=-Math.Sign(x); high=-Math.Abs(x); y0=y; start=t; crossed=-1;
                return false;
            }
            double progress=x*direction;
            if(progress<high-22 || Math.Abs(y-y0)>54)
            {
                // A reversal could be the start of a heart or back-and-forth pounce.
                Reset(); next=t+1300; return false;
            }
            high=Math.Max(high,progress);
            if(crossed<0)
            {
                if(progress<=-100) { start=t; y0=y; }
                if(t-start>390) {Reset();return false;}
                if(Math.Abs(progress)<=68) through=true;
                if(through && progress>=160 && t-start>=55) crossed=t;
                return false;
            }
            if(t-crossed<600) return false;
            Reset(); next=t+120000;
            return true;
        }
    }

    // Coordinates are fox-relative. Only a start, a stop and timestamps are
    // retained. A rapid reversal belongs to the existing pounce/heart gestures.
    internal sealed class PlayGestures
    {
        long last=-1,after,paceAt=-1,arrived=-1,top=-1,fastAt=-1;
        Point pace,stop,crown,fast;
        internal void Reset(){last=paceAt=arrived=top=fastAt=-1;}
        internal void Delay(long t){Reset();after=t+32000;}
        Move Done(Move m,long t){Delay(t);return m;}
        internal Move Sample(double x,double y,long t)
        {
            if(t<after)return Move.Idle;
            if(t-last>210 || t<last)Reset();
            last=t;
            Point p=new Point(x,y);
            if(Math.Abs(x)<=43 && y>=-90 && y<=-34)
            {
                if(top<0 || (p-crown).Length>9){top=t;crown=p;}
                if(t-top>=1050)return Done(Move.Beg,t);
            }
            else top=-1;

            double radius=Math.Sqrt(x*x+y*y);
            if(radius>=180 && radius<=500){fast=p;fastAt=t;arrived=-1;}
            if(fastAt>=0 && t-fastAt>165)fastAt=-1;
            if(arrived>=0)
            {
                if((p-stop).Length>12)arrived=-1;
                else if(t-arrived>=310)return Done(Move.Startle,t);
            }
            if(fastAt>=0 && t>fastAt && radius<86 && radius>31 && top<0 &&
                (p-fast).Length/(t-fastAt)>1.35)
            {
                stop=p;arrived=t;fastAt=-1;
            }

            if(Math.Abs(y)>75 || Math.Abs(x)>350 || Math.Abs(x)<76){paceAt=-1;return Move.Idle;}
            if(paceAt<0 || Math.Sign(x)!=Math.Sign(pace.X) || Math.Abs(y-pace.Y)>45 ||
                Math.Abs(x)<Math.Abs(pace.X)-12 || t-paceAt>1650)
            {pace=p;paceAt=t;return Move.Idle;}
            double progress=Math.Abs(x)-Math.Abs(pace.X);
            // A fast swipe followed by a pause must not be read as slow motion.
            if(progress>32 && progress>(t-paceAt)*.48){pace=p;paceAt=t;return Move.Idle;}
            if(progress>=94 && Math.Abs(x)>=183 && t-paceAt>=440)
                return Done(x<0?Move.Left:Move.Right,t);
            return Move.Idle;
        }
    }

    internal sealed partial class Visit
    {
        internal bool Playful;
        internal int PawPhase110;
        internal Vector ChaseLook110;
        Vector eyes110;
        internal bool BeginPlay(Rect window,Rect area,Point mouse,double scale,long t,bool slow=false)
        {
            if(Active || !area.Contains(window) || !area.Contains(mouse) || scale<=0) return false;
            double delta=mouse.X-window.X-window.Width/2;
            double distance=Math.Min(87*scale,Math.Abs(delta)-124*scale);
            if(distance<26*scale) return false;
            double x=Desktop.Clamp(window.X+Math.Sign(delta)*distance,area.Left,area.Right-window.Width);
            if(Math.Abs(x-window.X)<26*scale) return false;

            Home=Position=window.Location;
            Destination=new Point(x,Home.Y);
            // Stop immediately if the pointer comes back into the swept area.
            Reserved=new Rect(Math.Min(x,Home.X)+window.Width/2-108*scale,window.Top,
                Math.Abs(x-Home.X)+216*scale,window.Height);
            eyes110=new Vector(window.Width*.5,PetView.TopSpace+94*scale);
            Leg=slow?690:360; start=t; Nuzzled=false;
            Active=Playful=Avoid=true;
            Advance(mouse,t);
            return Active;
        }

        void AdvancePlay(Point mouse,long age)
        {
            const int paw=540;
            ChaseLook110=new Vector();PawPhase110=0;
            if(Reserved.Contains(mouse) || age>=Leg*2+paw)
            {
                Position=Home; Active=false; return;
            }
            bool back=age>=Leg+paw;
            long phase=back ? age-Leg-paw : age;
            double f=Ease(phase/(double)Leg);
            Position=Home+(Destination-Home)*(back ? 1-f : f);
            // Keep the cursor clear. A short visit has time for one reach,
            // contact and release, not the beginning of a repeated wave.
            if(!back && age>=Leg){
                double u=(age-Leg)/(double)paw;
                PawPhase110=(int)Math.Round(15*u);
                int c=u<.16 || u>=.84?3:u<.36 || u>=.64?4:5;
                Pose=new Frame(42,c);
            }else Pose=Animation.At((Destination.X<Home.X)!=back ? Move.Left : Move.Right,phase);
            if(!back){
                double weight=Ease(age/145.0)*Ease((Leg+paw-age)/174.0);
                double dx=mouse.X-Position.X-eyes110.X;
                double dy=mouse.Y-Position.Y-eyes110.Y;
                double span=Math.Max(56,Math.Sqrt(dx*dx+dy*dy));
                ChaseLook110=new Vector(dx,dy)*(.89*weight/span);
            }
        }
    }

    internal sealed partial class Desktop
    {
        readonly CursorPass cursorPass=new CursorPass();
        readonly PlayGestures social=new PlayGestures();

        internal bool TryCursorPlay(long t,bool allowed)
        {
            if(!allowed || Away || Locked || Passing || bodyDown || trip.Active || visit.Active ||
                t<visitAfter || view.Fox.IsMouseCaptured || !buddy.NeedsCursor || buddy.OnTrip ||
                buddy.Working || buddy.Night || buddy.FocusEnd!=0 || buddy.Action!=Move.Idle ||
                !buddy.Book.Explore || !buddy.Book.Come || buddy.Book.MutedInvites ||
                buddy.Personality.Character=="安静书友" || buddy.Line(t).Length!=0 ||
                Keyboard.Modifiers!=ModifierKeys.None || Forms.Control.MouseButtons!=Forms.MouseButtons.None)
            {
                cursorPass.Reset();social.Reset();return false;
            }
            // Reuse the screen sample from Adapt in this same frame.
            Point mouse=new Point(lastSample.X/dpiX,lastSample.Y/dpiY);
            double x=(mouse.X-Left-Width/2)/view.Scale;
            double y=(mouse.Y-Top-PetView.TopSpace)/view.Scale-100;
            bool fast=cursorPass.Sample(x,y,t);
            var response=fast?Move.Idle:social.Sample(x,y,t);
            if(response==Move.Beg || response==Move.Startle)
            {
                cursorPass.Reset();hoverSince=-1;
                buddy.Play(response,t);
                buddy.Say(response==Move.Beg?"这里，想要摸摸！":"咦，是你呀",t,1850,false);
                return true;
            }
            bool slow=response==Move.Right || response==Move.Left;
            if((!fast && !slow) || view.Fox.IsMouseOver ||
                !visit.BeginPlay(new Rect(Left,Top,Width,Height),NearPet(),mouse,view.Scale,t,slow))return false;
            social.Delay(t);cursorPass.Reset();
            visitSaved=false; hoverSince=-1; buddy.Contact(t);
            return true;
        }
    }
}
