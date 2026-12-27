using System;
using System.Windows;

namespace Xiaobing
{
    // A short two-dimensional walk. The fox stops just beside the pointer, or
    // sidesteps and keeps the original location clear until the pointer leaves.
    internal sealed partial class Visit
    {
        internal Point Home, Destination, Position;
        internal Frame Pose;
        internal bool Active, Avoid, Nuzzled;
        internal int Leg;
        internal Rect Reserved;
        long start, clearAt=-1, returnAt=-1;
        static double Ease(double u)
        {
            u=Math.Max(0,Math.Min(1,u)); return u*u*(3-2*u);
        }
        internal bool Begin(bool avoid,Rect window,Rect area,Point mouse,double scale,long t)
        {
            if(!area.Contains(mouse)) return false;
            Home=Position=window.Location;
            Avoid=avoid; Nuzzled=Playful=false; start=t; clearAt=returnAt=-1;
            double cx=Home.X+window.Width/2, cy=Home.Y+PetView.TopSpace+scale*100;
            Reserved=new Rect(cx-93*scale-9,cy-104*scale-9,186*scale+18,208*scale+18);
            double side;
            if(avoid)
                side=(cx-area.Left>area.Right-cx) ? -1.0 : 1.0;
            else if(mouse.X<area.Left+window.Width/2+100*scale) side=1;
            else if(mouse.X>area.Right-window.Width/2-100*scale) side=-1;
            else side=mouse.X<cx ? 1 : -1;
            double dx=avoid ? cx+side*(199*scale+12) : mouse.X+side*(77*scale+8);
            double y=avoid ? Home.Y : mouse.Y-PetView.TopSpace-85*scale;
            Destination=new Point(Desktop.Clamp(dx-window.Width/2,area.Left,area.Right-window.Width),
                Desktop.Clamp(y,area.Top,area.Bottom-window.Height));
            double length=(Destination-Home).Length;
            if(avoid && length<120*scale)
            {
                Destination=new Point(Home.X,Home.Y>area.Top+(area.Height-window.Height)/2 ? area.Top : area.Bottom-window.Height);
                length=(Destination-Home).Length;
                if(length<120*scale) return false;
            }
            if(!avoid && length<15) Destination=Home;
            Leg=avoid ? 310 : (int)Desktop.Clamp(length/(0.48+scale*0.28),410,2300);
            Active=true; Advance(mouse,t); return true;
        }
        internal void Advance(Point mouse,long t)
        {
            if(!Active) return;
            long age=t-start;
            if(Playful) { AdvancePlay(mouse,age); return; }
            if(age>=Leg && returnAt<0)
            {
                if(Avoid)
                {
                    if(Reserved.Contains(mouse)) clearAt=-1;
                    else if(clearAt<0) clearAt=t;
                    if(clearAt>=0 && t-clearAt>=1150) returnAt=t;
                }
                else
                {
                    Nuzzled=true;
                    if(age>=Leg+Animation.Get(Move.Nuzzle).Duration) returnAt=t;
                }
            }
            if(returnAt>=0 && Avoid && Reserved.Contains(mouse))
            {
                // Do not walk back over a control the user still needs.
                returnAt=-1; clearAt=-1;
            }
            bool returning=returnAt>=0;
            if(returning && t-returnAt>=Leg)
            {
                Position=Home; Active=false; return;
            }
            double f=returning ? 1-Ease((t-returnAt)/(double)Leg) : Ease(age/(double)Leg);
            Position=Home+(Destination-Home)*f;
            if(age<Leg || returning)
                Pose=Animation.At((Destination.X<Home.X) != returning ? Move.Left : Move.Right,age);
            else Pose=Avoid ? Animation.At(Move.Idle,age-Leg) : Animation.At(Move.Nuzzle,age-Leg);
        }
    }
}
