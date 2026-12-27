using System;
using System.Collections.Generic;
using System.Windows;

namespace Xiaobing
{
    // Relative positions only, live for at most four seconds. Never serialized.
    internal sealed class Gestures
    {
        struct Dot { internal Point P;internal long T; }
        readonly List<Dot> trail=new List<Dot>();
        long next,still=-1,shook,wiggleStart;
        double extreme,baseY;
        int turns,dir;
        bool sniffed;
        Point noseAnchor;
        long noseSample=-1;
        internal void Reset(){ trail.Clear();still=-1;dir=turns=0; }
        internal Move Capture(double x,double y,long t)
        {
            if(Math.Abs(x-3)>25 || Math.Abs(y-8)>25)sniffed=false;
            if(t<next) return Move.Idle;
            if(Math.Abs(x)>310 || Math.Abs(y)>270) {Reset();return Move.Idle;}
            if((x-3)*(x-3)+(y-8)*(y-8)<18*18)
            {
                // This older sniff recognizer also runs when the fine touch
                // layer is off. A slow pass or a suspended frame is no hold.
                Point nose=new Point(x,y);
                if(still<0 || t<noseSample || t-noseSample>650 || (nose-noseAnchor).LengthSquared>64){
                    still=t;noseAnchor=nose;
                }
                noseSample=t;
                if(!sniffed && t-still>=430) {sniffed=true;return Done(Move.Sniff,t,5200);}
            }
            else still=-1;
            if(trail.Count==0 || t-shook>520 || Math.Abs(y-baseY)>72 || t-wiggleStart>1700)
            {
                dir=turns=0;extreme=x;baseY=y;wiggleStart=shook=t;
            }
            double d=x-extreme;
            if(dir==0 && Math.Abs(d)>=45){dir=Math.Sign(d);extreme=x;shook=t;}
            else if(d*dir>0){extreme=x;shook=t;}
            else if(dir!=0 && -d*dir>=54)
            {
                dir=-dir;turns++;extreme=x;shook=t;
                if(turns>=3 && Math.Abs(baseY)<128) return Done(Move.Pounce,t,3600);
            }
            if(trail.Count>0 && t-trail[trail.Count-1].T>700) trail.Clear();
            Point p=new Point(x,y);
            if(trail.Count>0 && (p-trail[trail.Count-1].P).Length<3) return Move.Idle;
            trail.Add(new Dot{P=p,T=t});
            while(trail.Count>152 || t-trail[0].T>4200) trail.RemoveAt(0);
            if(trail.Count>=10 && MatchesHeart()) return Done(Move.Love,t,4100);
            return Move.Idle;
        }
        Move Done(Move m,long t,int wait) {Reset(); next=t+wait;return m;}
        bool MatchesHeart()
        {
            int end=trail.Count-1;
            double l=trail[end].P.X,r=l,top=trail[end].P.Y,bottom=top;
            for(int i=end-1;i>=0;i--)
            {
                Point p=trail[i].P;
                l=Math.Min(l,p.X);r=Math.Max(r,p.X);top=Math.Min(top,p.Y);bottom=Math.Max(bottom,p.Y);
                double w=r-l,h=bottom-top;
                if(end-i<9 || w<64 || h<56 || w/h<.62 || w/h>2.05 || trail[end].T-trail[i].T<320)continue;
                if((p-trail[end].P).Length>Math.Max(18,w*.21))continue;
                bool a=false,b=false,c=false,d=false,e=false,f=false,g=false;
                for(int j=i;j<=end;j++)
                {
                    double x=(trail[j].P.X-l)/w, y=(trail[j].P.Y-top)/h;
                    if(x>.34 && x<.66 && y>.125 && y<.50)a=true;
                    if(x<.39 && y<.13)b=true;
                    if(x>.61 && y<.13)c=true;
                    if(x>.32 && x<.68 && y>.87)d=true;
                    if(x<.23 && y>.635 || x>.77 && y>.635)e=true;
                    if(x<.17 && y<.54)f=true;if(x>.83 && y<.54)g=true;
                }
                if(a&&b&&c&&d&&!e&&f&&g)return true;
            }
            return false;
        }
    }
}
