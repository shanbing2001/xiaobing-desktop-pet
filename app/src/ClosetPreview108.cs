using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Xiaobing
{
    internal sealed partial class Panel
    {
        int preview108,exposure108=-1;
        void ClosetPreview108(){
            var room=Find<StackPanel>("Closet");
            var timer=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromMilliseconds(20)};
            timer.Tick+=delegate{DressModel108(false);};
            Action sync=()=>{
                if(room.IsVisible && preview108!=0 && buddy.Book.Seven.Motion)timer.Start();
                else timer.Stop();
            };
            room.IsVisibleChanged+=delegate{sync();};
            room.Unloaded+=delegate{timer.Stop();};
            room.Loaded+=delegate{sync();};
            for(int j=0;j<3;j++){
                int at=j;
                Find<Button>("Pose108_"+j).Click+=delegate{
                    preview108=at;DressModel108(true);sync();
                };
            }
            Find<Button>("Clear108").Click+=delegate{
                buddy.Mix108(buddy.D8.Theme,0,0);Refresh();
            };
        }
        void DressModel108(bool force){
            if(force)for(int i=0;i<3;i++)StyleTab(Find<Button>("Pose108_"+i),i==preview108);
            var model=Find<Image>("Model");
            int theme=buddy.D8.Theme,style=buddy.D8.Style;
            if(preview108==0){model.Source=art.DawnLook(new Frame(0,0),buddy,false);return;}
            var move=preview108==1?Move.Left:Move.Right;
            int n=buddy.Book.Seven.Motion?(int)(Sprites.SampleTime%880*64/880):6;
            if(!force && exposure108==n)return;
            exposure108=n;
            model.Source=art.Preview106(Motion106.Step(move,n/64.0,theme),theme,style,buddy.Book.Wear,buddy.Worn+1);
        }
    }
}
