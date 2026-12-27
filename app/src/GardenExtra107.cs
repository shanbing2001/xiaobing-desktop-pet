using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Xiaobing
{
    // Extra games use the same clock, pause rules and single award gate as
    // the four original challenges. Step receives at most 1/60 of a second.
    internal abstract class GardenExtra107
    {
        protected readonly GardenRun G;
        protected readonly Random R;
        protected GardenExtra107(GardenRun game,Random random){G=game;R=random;}
        protected void Hit(string message){G.Add107(message);}
        protected void Miss(string message){G.Miss107(message);}
        protected void Say(string message,double seconds){G.Notice107(message,seconds);}
        internal abstract void Draw(DrawingContext d,Sprites art,Companion fox,bool calm);
        internal abstract void Click(double x,double y);
        internal abstract void Step(double dt);
        internal abstract void Key(Key key);
        internal virtual void Hover(double x,double y){}
    }
}
