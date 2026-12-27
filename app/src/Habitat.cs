using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // Keep the first thirteen base positions in exactly the same schema as 6.5.
    // Furniture poses and two new workstations travel in a companion record.
    public sealed class RoomPoses
    {
        public int[] Scale=new int[15], Turn=new int[15];
        public int[] X={682,156}, Y={353,364};
        public int Packed=3;
        internal RoomPoses Copy()
        {
            return new RoomPoses{Scale=(int[])Scale.Clone(),Turn=(int[])Turn.Clone(),X=(int[])X.Clone(),Y=(int[])Y.Clone(),Packed=Packed};
        }
        internal bool Same(RoomPoses b)
        {
            if(Packed!=b.Packed)return false;
            for(int i=0;i<15;i++)if(Scale[i]!=b.Scale[i] || Turn[i]!=b.Turn[i])return false;
            for(int i=0;i<2;i++)if(X[i]!=b.X[i] || Y[i]!=b.Y[i])return false;
            return true;
        }
        internal bool Valid()
        {
            if(Scale==null || Turn==null || Scale.Length!=15 || Turn.Length!=15 || X==null || Y==null ||
               X.Length!=2 || Y.Length!=2 || Packed<0 || Packed>3)return false;
            for(int i=0;i<15;i++)if(Scale[i]<-3 || Scale[i]>3 || Math.Abs((double)Turn[i])>3)return false;
            for(int i=0;i<2;i++)if(Furnishings.Limit(i+13,X[i],Y[i])!=new Point(X[i],Y[i]))return false;
            return true;
        }
    }

    public sealed class HabitatSlot
    {
        public int[] X,Y;
        public int Hidden;
        public RoomPoses Poses;
        internal static HabitatSlot Remember(HouseState home)
        {
            return new HabitatSlot{X=(int[])home.X.Clone(),Y=(int[])home.Y.Clone(),Hidden=home.Hidden,Poses=home.Poses.Copy()};
        }
        internal HouseState Open()
        {
            var plan=new HouseState{X=X,Y=Y,Hidden=Hidden,Poses=Poses};
            return plan.Valid() ? plan : null;
        }
    }

    public sealed class Seedling
    {
        public int Stage,Blooms;
        public string Watered="",BloomDay="";
        internal bool CanWater(string day){return Stage<4 && string.CompareOrdinal(Watered,day)<0;}
    }

    public sealed class HabitatState
    {
        internal static readonly string[] Titles={"我的小屋","水族馆","烘焙屋"};
        internal static readonly string[] Varieties={"向日葵","樱花","薰衣草","草莓"};
        internal static readonly string[] Recipes={"蜂蜜松饼","樱花酥","薰衣草曲奇","草莓挞"};
        public RoomPoses Current=new RoomPoses();
        public HabitatSlot[] Rooms=new HabitatSlot[3];
        public Seedling[] Plants={new Seedling(),new Seedling(),new Seedling()};
        public int Active,Plant,Treats,LastRecipe;
        public string LastTreat="";
        internal Seedling Pot {get{return Plant==0?null:Plants[Plant-1];}}
        internal string Species {get{return Varieties[Plant];}}
        internal int TotalBlooms(HouseState h){return h.Blooms+Plants[0].Blooms+Plants[1].Blooms+Plants[2].Blooms;}
        internal void Bind(HouseState h)
        {
            if(Current==null || !Current.Valid())Current=new RoomPoses();
            if(Rooms==null || Rooms.Length!=3)Rooms=new HabitatSlot[3];
            if(Plants==null || Plants.Length!=3)Plants=new Seedling[3];
            for(int i=0;i<3;i++)
                if(Plants[i]==null || Plants[i].Stage<0 || Plants[i].Stage>4 || Plants[i].Blooms<0)Plants[i]=new Seedling();
            if(Active<0 || Active>2)Active=0;
            if(Plant<0 || Plant>3)Plant=0;
            if(LastRecipe<0 || LastRecipe>3)LastRecipe=0;
            h.Poses=Current;h.Garden=this;
        }
        internal int Stage(HouseState h){return Plant==0?h.Stage:Pot.Stage;}
        internal int Harvests(HouseState h){return Plant==0?h.Blooms:Pot.Blooms;}
        internal string Growth(HouseState h)
        {
            int step=Stage(h);
            if(Plant==0)return HouseState.Growth[step];
            if(Plant==3 && step>=3)return step==3?"开白花":"草莓成熟";
            return step<4?HouseState.Growth[step]:Species+"盛开";
        }
        internal bool CanWater(Diary d){return Plant==0?d.House.CanWater(d.Through):Pot.CanWater(d.Through);}
        internal bool Sow(HouseState h)
        {
            if(Plant==0)return h.Sow();
            if(Pot.Stage!=4)return false;
            Pot.Stage=0;return true;
        }
        internal int Water(Diary d)
        {
            if(Plant==0)return d.House.Water(d);
            if(!d.House.Visible(6,d.Points) || !CanWater(d))return -1;
            var p=Pot;p.Stage++;p.Watered=d.Through;
            if(p.Stage==4){d.Page.GardenBlooms++;p.Blooms++;p.BloomDay=d.Through;}
            d.Page.AddMoment(Clock(),p.Stage==4?Growth(d.House)+"啦":"给"+Species+"浇水，长到第 "+p.Stage+" 阶段");
            int was=d.Points;d.Points=Math.Min(99999,d.Points+2);return d.Points-was;
        }
        static string Clock(){return DateTime.Now.ToString("HH:mm",System.Globalization.CultureInfo.InvariantCulture);}
        internal bool Offer(Diary d)
        {
            if(string.CompareOrdinal(LastTreat,d.Through)>=0)return false;
            LastTreat=d.Through;
            LastRecipe=(Plant+Treats)%4;Treats++;
            d.Page.AddMoment(Clock(),"小冰烤了"+Recipes[LastRecipe]+"送给你");
            return true;
        }
        static HouseState Preset(int slot)
        {
            var h=new HouseState();
            if(slot==1)
            {
                h.Poses.Packed=2;h.Hidden|=(1<<2)|(1<<5);
                h.Poses.X[0]=706;h.Poses.Y[0]=365;h.Poses.Scale[13]=2;
                h.X[6]=300;h.Y[6]=363;h.X[4]=733;h.Y[4]=453;
                h.X[7]=409;
            }
            if(slot==2)
            {
                h.Poses.Packed=1;h.Hidden|=(1<<1)|(1<<8)|(1<<3);
                h.Poses.X[1]=152;h.Poses.Y[1]=367;h.Poses.Scale[14]=1;
                h.X[4]=148;h.Y[4]=455;h.X[6]=569;h.Y[6]=360;
                h.X[7]=458;
            }
            return h;
        }
        internal bool Enter(Diary d,int slot)
        {
            if(slot<0 || slot>=3 || slot==Active)return false;
            var h=d.House;
            Rooms[Active]=HabitatSlot.Remember(h);
            var incoming=Rooms[slot]==null?null:Rooms[slot].Open();
            h.ApplyPlan(incoming??Preset(slot));Current=h.Poses;
            Active=slot;return true;
        }
    }

    public sealed partial class Diary
    {
        HabitatState place;
        public HabitatState Habitat {get{return place??(place=new HabitatState());}set{place=value;}}
    }

    public sealed partial class HouseState
    {
        internal HabitatState Garden;
        internal RoomPoses Poses=new RoomPoses();
        internal int Species {get{return Garden==null?0:Garden.Plant;}}
        internal int PlantStage {get{return Garden==null?Stage:Garden.Stage(this);}}
        internal int Px(int i){return i<13?X[i]:Poses.X[i-13];}
        internal int Py(int i){return i<13?Y[i]:Poses.Y[i-13];}
        internal void Place(int i,Point pt)
        {
            if(i<13){X[i]=(int)pt.X;Y[i]=(int)pt.Y;}
            else{Poses.X[i-13]=(int)pt.X;Poses.Y[i-13]=(int)pt.Y;}
        }
        internal bool Packed(int i){return i<13?(Hidden&(1<<i))!=0:(Poses.Packed&(1<<(i-13)))!=0;}
        internal void Toggle(int i)
        {
            if(i<13)Hidden^=1<<i;else Poses.Packed^=1<<(i-13);
        }
        internal double Angle(int i){return Poses.Turn[i]*5;}
        internal Rect Box(int i)
        {
            double scale=1+Poses.Scale[i]*.10;
            double w=Furnishings.Width[i]*scale,h=Furnishings.Height[i]*scale;
            // Use the actual rotated extents so an enlarged item stays wholly on stage.
            double rad=Math.Abs(Angle(i))*Math.PI/180,s=Math.Sin(rad),c=Math.Cos(rad);
            double dx=(c*w+s*h)*.5,dy=(s*w+c*h)*.5;
            double x=Desktop.Clamp(Px(i),5+dx,Furnishings.W-5-dx);
            double y=Desktop.Clamp(Py(i)-h*.5,7+dy,Furnishings.H-5-dy);
            return new Rect(x-w*.5,y-h*.5,w,h);
        }
        internal RotateTransform Spin(int i)
        {
            var box=Box(i);return new RotateTransform(Angle(i),box.X+box.Width*.5,box.Y+box.Height*.5);
        }
    }
}
