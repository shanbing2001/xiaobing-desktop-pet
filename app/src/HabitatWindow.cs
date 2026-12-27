using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
namespace Xiaobing
{
    internal sealed partial class HouseWindow
    {
        bool greenhouse;
        int lastSky;
        HabitatState Garden {get{return D.Habitat;}}
        void SetupHabitat()
        {
            for(int j=0;j<3;j++)
            {
                int k=j;Bind("Room"+k,()=>Room(k));
            }
            Bind("TurnLeft",()=>ResizeItem(0,-1));
            Bind("TurnRight",()=>ResizeItem(0,1));
            Bind("Shrink",()=>ResizeItem(-1,0));
            Bind("Enlarge",()=>ResizeItem(1,0));
            Bind("Garden",OpenGarden);
            Bind("CloseGarden",CloseGarden);
        }
        void Room(int index)
        {
            if(Exploring)BackInside();
            if(album || greenhouse || EditMode!=null || V.BusyWater || !Garden.Enter(D,index))return;
            V.Idle();V.Here=new Point(431,411);
            V.Note=index==1?"点水族箱，一起来数金鱼吐的泡泡。":
                index==2?"点甜品台，等小冰把点心烤好。每天可收下一份。":"每间房都能单独布置，换房间会保留你的摆法。";
            Board.Hover=-1;Board.ToolTip=null;Board.Cursor=System.Windows.Input.Cursors.Arrow;
            ShowPart("Toast",false);confirmUntil=-1;
            V.Buddy.Save();Refresh();
        }
        void ResizeItem(int scale,int turn)
        {
            EndDrag();
            if(EditMode==null)return;
            EditMode.Adjust(scale,turn);Refresh();
        }
        void OpenGarden()
        {
            if(album || V.BusyWater || EditMode!=null)return;
            greenhouse=true;confirmUntil=-1;ShowPart("Toast",false);
            var grid=F<UniformGrid>("Varieties");
            grid.Children.Clear();
            for(int i=0;i<4;i++)
            {
                var pot=i==0?null:Garden.Plants[i-1];
                int stage=i==0?Home.Stage:pot.Stage;
                int harvest=i==0?Home.Blooms:pot.Blooms;
                bool ready=i==0?Home.CanWater(D.Through):pot.CanWater(D.Through);
                var text=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};
                text.Children.Add(new Image{Source=art.Interior.Bloom(i,4),Width=98,Height=116,Stretch=Stretch.Fill});
                text.Children.Add(new TextBlock{Text=HabitatState.Varieties[i]+(i==Garden.Plant?"  ·  当前":""),FontSize=15,
                    HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,9,0,0),Foreground=dark});
                text.Children.Add(new TextBlock{Text="生长 "+stage+"/4   ·   收获 "+harvest,FontWeight=FontWeights.Normal,
                    HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,6,0,4),FontSize=12});
                text.Children.Add(new TextBlock{Text=stage==4?"可以换种":ready?"今天可浇水":"今天已浇水",FontSize=12,Foreground=dark,HorizontalAlignment=HorizontalAlignment.Center});
                var card=new Button{Content=text,Background=i==Garden.Plant?chosen:ordinary,BorderBrush=i==Garden.Plant?dark:Brushes.Transparent,
                    Padding=new Thickness(0),Height=222};
                int k=i;card.Click+=delegate{SelectPlant(k);};
                grid.Children.Add(card);
            }
            Label("Harvest").Text="总收获 "+Garden.TotalBlooms(Home)+" 次     ·     已收到 "+Garden.Treats+" 份点心"+
                (Garden.Treats>0?"     ·     最近一份是"+HabitatState.Recipes[Garden.LastRecipe]:"");
            Refresh();
        }
        void CloseGarden()
        {
            greenhouse=false;Refresh();Btn("Garden").Focus();
        }
        internal void SelectPlant(int i)
        {
            if(!greenhouse || i<0 || i>3)return;
            V.Idle();
            if(Garden.Plant!=i){Garden.Plant=i;V.Buddy.Save();}
            V.Note="选中"+Garden.Species+"啦。"+(Home.Visible(6,D.Points)?"点花盆，或在下方照料它。":"点「摆花盆」把它放回小屋。");
            CloseGarden();
        }
    }
}
