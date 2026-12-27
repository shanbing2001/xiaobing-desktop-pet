using System;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class WalkingChecks105
    {
        // Positions estimated independently from the moving cuffs at the
        // two extremes of a step. X is in right-facing drawing coordinates.
        static readonly int[,] hands={
            {0,0,0,0,0}, {81,163,7,151,163}, {83,156,0,158,152},
            {93,164,0,151,174}, {85,168,6,153,169}, {130,187,0,0,0},
            {124,187,0,0,0}, {116,164,4,155,160}, {127,187,0,0,0}
        };
        static int Fur(int[] rgba,int x,int y,int w,int h)
        {
            int count=0;
            for(int j=y-h;j<=y+h;j++)for(int i=x-w;i<=x+w;i++){
                uint c=(uint)rgba[j*192+i];
                int r=(int)(c>>16)&255,g=(int)(c>>8)&255,b=(int)(c&255);
                if((c>>24)>200 && r>=158 && g>=150 && b>=156 &&
                    Math.Abs(r-b)<47 && Math.Abs(r-g)<30)count++;
            }
            return count;
        }
        internal static void Run(Sprites art,string dir,Action<bool,string> check)
        {
            int total=0,arms=0,shortCapes=0;
            int[] data=new int[192*208];
            for(int suit=1;suit<=28;suit++){
                int cut=Sprites.ClassicCut(suit);
                foreach(Move m in new[]{Move.Right,Move.Left,Move.Stride}){
                    bool left=m==Move.Left,run=m==Move.Stride;
                    for(int t=0;t<64;t+=run?4:1){
                        var p=Ink102.Pose(m,t/4,suit,t%4);
                        var f=art.FitPose102(p.key,suit,p.phase);
                        var image=(BitmapSource)art.Resolve102(p,suit,run?1023:0,0,0,false,false);
                        image.CopyPixels(data,192*4,0);
                        double swing=Math.Cos(t*Math.PI/32-.18);
                        int near=hands[cut,0]-(int)Math.Round(hands[cut,2]*swing);
                        int x=left?191-near:near,y=hands[cut,1];
                        string id=suit+" "+m+" "+t;
                        check(TouchMap102.At(p.key,f,suit,x,y,p.phase)==Spot102.Front,"near palm "+id);
                        if(Sprites.FourPaws103(cut)){
                            // Feet pass one another twice per cycle. Do not
                            // demand two disjoint silhouettes while crossing.
                            int toe=Fur(data,x,y,19,7);
                            check(toe>110,"forefoot coverage "+id+" "+toe);
                            shortCapes++;
                        }else{
                            int far=hands[cut,3]+(int)Math.Round((cut==1?5:3)*swing);
                            int u=left?191-far:far,v=hands[cut,4]-1-(int)Math.Round(2.4*swing);
                            check(TouchMap102.At(p.key,f,suit,u,v,p.phase)==Spot102.Front,"far palm "+id);
                            int a=Fur(data,x,y,7,7),b=Fur(data,u,v,7,7);
                            check(a>=60 && b>=60,"visible cuffs "+id+" "+a+" / "+b);
                            arms++;
                        }
                        total++;
                    }
                }
            }
            check(arms==20*144 && shortCapes==8*144,"upright and four-footed costumes");
            Console.WriteLine("Walking sleeves: "+arms+" paired palms, "+shortCapes+
                " four-footed samples. "+total+" rendered gait and touch checks.");
        }
    }
}
