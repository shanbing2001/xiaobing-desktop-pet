using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    public sealed partial class DawnState
    {
        public bool ClassicArt { get { return true; } set { /* Accept historical art flags when loading. */ } }
        public bool CalmRig,GuideSeen;
    }
    internal struct PhotoLook
    {
        internal int Theme,Style,Wear,Season;
        internal PhotoLook(int n,int style,int wear=0,int season=0){
            Theme=n<0 || n>28?0:n;Style=style&1023;
            Wear=season==0?wear&255:0;
            Season=Theme==0 && Style==0 && season>0 && season<=6?season:0;
        }
        internal static PhotoLook Of(Companion b){return new PhotoLook(b.D8.Theme,b.D8.Style,b.Book.Wear,b.Worn+1);}
    }

    internal struct Touch100
    {
        internal double Pull,Fluff,Cross,Yank,Scratch,Pad,Reach,TargetX,TargetY;
        internal int Show,Toy,Weather,Lab;
        internal long EventAge,Intro;
        internal bool Opening;
        internal int Pace;
    }
}
