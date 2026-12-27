using System;
using System.Collections.Generic;

namespace Xiaobing
{
    // Exposure times belong to the action, not to the display's frame counter.
    // Each sample names a painted view. NativeInk supplies the intermediate
    // movement inside that view without compositing neighbouring silhouettes.
    internal static class NativeTrack
    {
        sealed class Strip
        {
            internal int[] time, column;
            internal Strip(Move move,int[] order,int[] at)
            {
                column=order;time=new int[order.Length];
                int length=Animation.Get(move).Duration;
                for(int i=0;i<order.Length;i++)
                    time[i]=at==null?length*i/order.Length:at[i]*length/1000;
            }
        }
        static readonly Dictionary<Move,Strip> tracks=new Dictionary<Move,Strip>();
        static void Add(Move m,int[] order,int[] at=null){tracks.Add(m,new Strip(m,order,at));}
        static NativeTrack()
        {
            Add(Move.Idle,new[]{0,0,0,0,1,1,1,1,1,2,3,4,5,5,5,5},
                          new[]{0,72,145,216,290,368,448,528,600,700,720,746,768,818,883,950});
            int[] walk={0,0,1,1,2,2,3,3,4,4,5,5,6,6,7,7};
            Add(Move.Left,walk);Add(Move.Right,walk);
            Add(Move.Stride,new[]{0,0,1,1,1,2,2,3,3,3,4,4,4,5,5,5});
            int[] caress={0,0,1,1,1,2,2,2,3,3,3,3,4,4,4,5,5,5};
            Add(Move.Rub,caress);Add(Move.Nuzzle,caress);
            Add(Move.Jump,new[]{0,0,1,1,1,1,2,2,2,2,2,2,3,3,3,4,4,4,4,4},
                    new[]{0,55,110,160,204,248,293,339,388,441,497,550,604,652,700,748,792,840,897,948});
            Add(Move.Land,new[]{3,3,3,4,4,4,4,4,4,4});
            Add(Move.Wave,new[]{0,0,1,1,1,2,2,2,1,1,2,2,2,1,3,3},
                    new[]{0,61,115,165,212,267,337,393,454,512,583,652,718,802,870,935});
            Add(Move.Stretch,new[]{0,0,0,1,1,4,2,2,2,3,3,3,3,3,3,2,2,4,4,4,5,5,5,5});
            Add(Move.Sleep,new[]{0,0,0,0,1,1,1,1,1,1,2,2,2,2,2,3,3,3,3,4});
            Add(Move.Wake,new[]{3,3,3,3,2,2,2,2,2,0,0,0,0,0,0,0,0,0},
                    new[]{0,61,117,174,225,283,336,392,449,505,562,620,676,731,785,840,898,950});
            Add(Move.Rise,new[]{0,0,1,1,1,2,2,2,3,3,4,4,4,5,5,5});
            Add(Move.Pivot,new[]{0,0,1,1,1,2,2,3,3,3,4,4,4,5,5,5});
            int[] catwalk=new int[48];
            for(int j=0;j<catwalk.Length;j++)catwalk[j]=j/8;
            Add(Move.Dress,catwalk);
            foreach(Move m in Enum.GetValues(typeof(Move))){
                if(tracks.ContainsKey(m))continue;
                Clip clip=Animation.Get(m);
                int[] frames=new int[clip.Columns.Length*2];
                Strip strip=new Strip(m,frames,null);
                for(int i=0,j=0;i<clip.Columns.Length;i++){
                    int start=i==0?0:clip.Ends[i-1];
                    strip.time[j]=start;strip.time[j+1]=(start+clip.Ends[i])/2;
                    frames[j++]=clip.Columns[i];frames[j++]=clip.Columns[i];
                }
                tracks.Add(m,strip);
            }
        }
        internal static int Count(Move m){return tracks[m].time.Length;}
        internal static long Time(Move m,int index){return tracks[m].time[index];}
        internal static int Index(Move m,long age)
        {
            int[] a=tracks[m].time;
            if(age<=0)return 0;
            int lo=0,hi=a.Length;
            while(lo+1<hi){int middle=(lo+hi)/2;if(a[middle]<=age)lo=middle;else hi=middle;}
            return lo;
        }
        internal static int Phase(Move m,int index){return Math.Min(15,index*16/Count(m));}
        internal static Frame Key(Move m,int index)
        {
            // A waking fox opens its eyes and shakes its ruff before settling.
            if(m==Move.Wake && index>=13)return new Frame(0,index==13?4:index<16?1:5);
            if(m==Move.Wave && index==15)return new Frame(0,0);
            return new Frame(Animation.Get(m).Row,tracks[m].column[index]);
        }
        internal static bool Walking(Frame f){return f.Row==1 || f.Row==2 || f.Row==87;}
        internal static bool Full(Move m)
        {
            return m==Move.Idle || m==Move.Wave || m==Move.Stretch || m==Move.Rub || m==Move.Nuzzle ||
                m==Move.Jump || m==Move.Land || m==Move.Sleep || m==Move.Wake || m==Move.Left ||
                m==Move.Right || m==Move.Stride || m==Move.Pivot || m==Move.Rise || m==Move.Brake;
        }
    }
}
