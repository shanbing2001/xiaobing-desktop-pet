using System;
using System.Collections.Generic;
using System.Windows;

namespace Xiaobing
{
    internal enum HomeItem { Window, Shelf, Fire, Bed, Bear, Box, Pot, Rug, Lamp, Portrait, Desk, Tea, Scope, Tank, Oven }
    internal static class Furnishings
    {
        internal const int N=13,All=15,W=864,H=486;
        internal static readonly string[] Names={"观景窗","小书架","壁炉","软绵床","小熊","纸箱","花盆","星星毯","蘑菇灯","相框","书桌","茶几","望远镜","水族箱","甜品台"};
        internal static readonly int[] Need={0,0,30,0,0,0,0,0,42,15,54,66,100,0,0};
        internal static readonly int[] OriginX={431,104,731,139,277,742,568,430,213,259,401,514,642};
        internal static readonly int[] OriginY={239,333,331,453,420,455,359,454,339,168,345,428,452};
        internal static readonly int[] Width={238,157,205,208,78,137,91,312,79,82,162,128,97,191,198};
        internal static readonly int[] Height={195,180,188,117,86,97,122,124,174,87,125,95,130,151,166};
        internal static readonly string[] Tips={"趴在窗边看风景","取下一本书读起来","暖暖爪子，蜷起尾巴","钻进被窝睡一觉","抱抱小熊","躲起来再探头","每天浇一次水","在地毯上打滚","切换白天和夜晚","为家里拍张照片","陪你写一会儿代码","坐下来喝口水","抬头找找星星","看看小金鱼，数一数泡泡","一起烤点心，每天可收一份"};
        internal static bool Wall(int i){return i==0 || i==9;}
        internal static bool Low(int i){return i==7;}
        internal static int MinX(int i){return Width[i]/2+7;}
        internal static int MinY(int i){return Wall(i)?Height[i]+18:i==7?375:320;}
        internal static int MaxY(int i){return Wall(i)?271:478;}
        internal static Point Limit(int i,double x,double y)
        {
            return new Point(Math.Round(Desktop.Clamp(x,MinX(i),W-MinX(i))),Math.Round(Desktop.Clamp(y,MinY(i),MaxY(i))));
        }
    }
    public sealed partial class HouseState
    {
        public int[] X=(int[])Furnishings.OriginX.Clone(), Y=(int[])Furnishings.OriginY.Clone();
        public int Hidden=(1<<10)|(1<<11)|(1<<12);
        public int Stage, Blooms, Light, Weather;
        public string Watered="",BloomDay="";
        public bool Quiet;
        internal static readonly string[] Growth={"小种子","发芽了","长新叶","小花苞","向日葵盛开"};
        internal static readonly string[] Skies={"随季","晴天","细雨","飘雪","阴天","流转"};
        internal static readonly string[] Lamps={"自动","白天","夜晚"};
        internal bool Night(bool late) {return Light==2 || Light==0 && late;}
        internal int Sky(int season)
        {
            if(Weather!=5)return Weather!=0?Weather:season==3?3:season==0?2:1;
            var now=DateTime.Now;
            int phase=(now.DayOfYear+now.Hour+season)%6;
            return phase==1 || phase==4?4:phase==2?season==3?3:2:1;
        }
        internal bool Visible(int i,int points)
        {return i>=0 && i<Furnishings.All && !Packed(i) && points>=Furnishings.Need[i];}
        internal Rect Bounds(int i)
        {
            return Box(i);
        }
        internal HouseState Copy()
        {
            var o=(HouseState)MemberwiseClone();
            o.X=(int[])X.Clone();o.Y=(int[])Y.Clone();o.Poses=Poses.Copy();return o;
        }
        internal bool Valid()
        {
            if(X==null || Y==null || X.Length!=Furnishings.N || Y.Length!=Furnishings.N ||
               (Hidden>>Furnishings.N)!=0 || Stage<0 || Stage>4 || Blooms<0 || Light<0 ||
               Light>2 || Weather<0 || Weather>5 || Poses==null || !Poses.Valid() || Watered==null || BloomDay==null)return false;
            for(int i=0;i<X.Length;i++)
                if(Furnishings.Limit(i,X[i],Y[i])!=new Point(X[i],Y[i]))return false;
            return true;
        }
        internal bool SamePlan(HouseState b)
        {
            if(Hidden!=b.Hidden || !Poses.Same(b.Poses))return false;
            for(int i=0;i<X.Length;i++)if(X[i]!=b.X[i] || Y[i]!=b.Y[i])return false;
            return true;
        }
        internal void ApplyPlan(HouseState b)
        {
            X=(int[])b.X.Clone();Y=(int[])b.Y.Clone();Hidden=b.Hidden;Poses=b.Poses.Copy();
        }
        internal bool CanWater(string stamp) { return Stage<4 && string.CompareOrdinal(Watered,stamp)<0; }
        internal int Water(Diary d)
        {
            if(!Visible(6,d.Points) || !CanWater(d.Through))return -1;
            Watered=d.Through;d.Page.Sprinkles++;Stage++;
            if(Stage==4){Blooms++;BloomDay=d.Through;d.Page.Flowers++;}
            int before=d.Points;d.Points=Math.Min(99999,before+2);return d.Points-before;
        }
        internal bool Sow()
        {
            if(Stage!=4)return false;
            Stage=0;return true;
        }
        internal List<int> Order(int points)
        {
            List<int> order=new List<int>();
            for(int i=0;i<Furnishings.All;i++)if(Visible(i,points))order.Add(i);
            order.Sort(delegate(int a,int b)
            {
                int ka=Furnishings.Wall(a)?0:Furnishings.Low(a)?1:Py(a);
                int kb=Furnishings.Wall(b)?0:Furnishings.Low(b)?1:Py(b);
                return ka==kb?a.CompareTo(b):ka.CompareTo(kb);
            });
            return order;
        }
    }

    // The working layout is a private copy. Only the Save command applies the
    // three layout fields, never overwriting calendar or timer changes.
    internal sealed class Decorator
    {
        internal HouseState Draft;
        readonly Diary book;
        readonly Stack<HouseState> back=new Stack<HouseState>();
        internal int Selected=-1;
        internal bool CanUndo {get{return back.Count>0;}}
        internal bool Dirty {get{return !Draft.SamePlan(book.House);}}
        internal Decorator(Diary b){book=b;b.Habitat.Bind(b.House);Draft=b.House.Copy();}
        internal bool Select(int i)
        {
            if(i<0 || i>=Furnishings.All || book.Points<Furnishings.Need[i])return false;
            Selected=i;return true;
        }
        internal void Move(double x,double y)
        {
            int i=Selected;if(i<0)return;
            var pt=Furnishings.Limit(i,x,y);
            Draft.Place(i,pt);
        }
        internal void Record(HouseState previous)
        {
            if(!Draft.SamePlan(previous))back.Push(previous);
        }
        internal void Toggle()
        {
            if(Selected<0)return;
            var prev=Draft.Copy();Draft.Toggle(Selected); Record(prev);
        }
        internal void Adjust(int scale,int turn)
        {
            int i=Selected;
            if(i<0 || !Draft.Visible(i,book.Points))return;
            var prev=Draft.Copy();
            Draft.Poses.Scale[i]=(int)Desktop.Clamp(Draft.Poses.Scale[i]+scale,-3,3);
            Draft.Poses.Turn[i]=(int)Desktop.Clamp(Draft.Poses.Turn[i]+turn,-3,3);
            Record(prev);
        }
        internal void Default()
        {
            var prev=Draft.Copy();Draft.ApplyPlan(new HouseState());Selected=-1;Record(prev);
        }
        internal void Undo()
        {
            if(!CanUndo)return;
            Draft=back.Pop();Selected=-1;
        }
        internal bool Commit()
        {
            if(!Dirty || !Draft.Valid())return false;
            book.House.ApplyPlan(Draft);book.Habitat.Current=book.House.Poses;book.Page.Renovations++;return true;
        }
    }
}
