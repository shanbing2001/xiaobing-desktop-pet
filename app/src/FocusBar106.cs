using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Xiaobing
{
    // Shared by the research page and the offline desk. Each view uses
    // its host's existing refresh loop. No extra dispatcher timer is needed.
    internal sealed class FocusBar106:Grid
    {
        readonly Companion buddy;
        readonly Func<long> now;
        readonly TextBlock label,unit;
        readonly Border shell;
        readonly UniformGrid presets;
        readonly Grid active;
        readonly Button start,stop;
        readonly TextBox input;
        readonly Border amount;
        readonly TextBlock left;
        FocusMode106 mode;
        int defaultMinutes;
        bool initialized;
        long lastSecond=-1;
        static readonly Brush dark=PlayArt.Ink("#164467"),main=PlayArt.Ink("#18547E"),
            mint=PlayArt.Ink("#146E6B"),soft=PlayArt.Ink("#EDF5FD"),error=PlayArt.Ink("#A3382C");

        static TextBlock Text(string value)
        {
            return new TextBlock{Text=value,VerticalAlignment=VerticalAlignment.Center,
                HorizontalAlignment=HorizontalAlignment.Center,Foreground=dark,FontSize=14,FontWeight=FontWeights.SemiBold};
        }
        static Button ButtonOf(string title)
        {
            return new Button{Content=title,Margin=new Thickness(2,0,2,0),Padding=new Thickness(0),Height=34,
                FontWeight=FontWeights.SemiBold,VerticalAlignment=VerticalAlignment.Center};
        }
        internal static Button Preset(int minutes,TextBox input)
        {
            var b=ButtonOf(minutes.ToString());
            b.Tag=minutes;
            string name=minutes+" 分钟"+(minutes==FocusClock106.Default?"（默认）":"");
            b.ToolTip=name;AutomationProperties.SetName(b,"选择专注时长 "+name);
            b.Click+=delegate {input.Text=minutes.ToString();};
            return b;
        }
        internal static void Select(UniformGrid list,int chosen)
        {
            foreach(Button b in list.Children)
            {
                bool current=(int)b.Tag==chosen;
                b.Foreground=current?Brushes.White:dark;
                b.Background=current?main:soft;
                AutomationProperties.SetItemStatus(b,current?"已选择":"");
            }
        }
        T Place<T>(T control,int column) where T:FrameworkElement
        {
            SetColumn(control,column);Children.Add(control);return control;
        }
        internal FocusBar106(Companion fox,Func<long> clock)
        {
            buddy=fox;now=clock;Height=38;
            ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(70)});
            ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
            ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(62)});
            ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(37)});
            ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(83)});
            label=Place(Text("专注"),0);
            presets=Place(new UniformGrid{Rows=1,Columns=FocusClock106.Presets.Length,Margin=new Thickness(0,0,4,0)},1);
            input=new TextBox{MaxLength=12,Name="Minutes106",Padding=new Thickness(2,0,2,0),
                BorderThickness=new Thickness(0),Background=Brushes.Transparent,Foreground=dark,FontSize=15,
                TextAlignment=TextAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center};
            AutomationProperties.SetName(input,"自定义专注分钟，1 至 180");
            input.ToolTip="自定义时长，输入 1 至 180 分钟。按 Enter 开始。";
            shell=Place(new Border{Background=Brushes.White,Height=34,CornerRadius=new CornerRadius(9),Child=input,BorderThickness=new Thickness(1)},2);
            foreach(int n in FocusClock106.Presets)presets.Children.Add(Preset(n,input));
            unit=Place(Text("分钟"),3);unit.FontSize=13;
            active=Place(new Grid{Margin=new Thickness(2,0,8,0)},1);
            var track=new Border{Background=Brushes.White,Height=6,CornerRadius=new CornerRadius(3),Margin=new Thickness(0,0,2,0)};
            amount=new Border{Background=mint,Height=6,CornerRadius=new CornerRadius(3),HorizontalAlignment=HorizontalAlignment.Left};
            track.Child=amount;
            active.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(106)});
            active.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
            left=Text("");left.Name="Left106";left.FontSize=19;left.Foreground=mint;
            active.Children.Add(left);SetColumn(track,1);active.Children.Add(track);
            track.SizeChanged+=delegate{lastSecond=-1;Refresh();};
            stop=Place(ButtonOf("结束本轮"),2);SetColumnSpan(stop,2);stop.Name="Stop106";
            stop.Foreground=error;stop.Background=PlayArt.Ink("#FFEDE9");stop.ToolTip="提前结束本轮，不计入完成时间。";
            start=Place(ButtonOf("开始"),4);start.Name="Start106";start.Background=main;start.Foreground=Brushes.White;
            start.Click+=delegate {Apply();};
            stop.Click+=delegate {
                if(mode!=FocusMode106.Ready && mode==buddy.FocusMode)buddy.StopFocus(now());
                Refresh();
            };
            input.TextChanged+=delegate {Validate();};
            input.GotKeyboardFocus+=delegate {input.SelectAll();Validate();};
            input.LostKeyboardFocus+=delegate {Validate();};
            input.KeyDown+=delegate(object sender,KeyEventArgs e) {
                if(e.Key==Key.Enter){e.Handled=true;if(!e.IsRepeat && mode==FocusMode106.Ready)Apply();}
            };
            Refresh();
        }
        void Apply()
        {
            int minutes=0;
            if(mode==FocusMode106.Ready && !FocusClock106.Parse(input.Text,out minutes))return;
            buddy.ChangeFocus(now(),mode,minutes);
            Refresh();
        }
        void Validate()
        {
            if(mode!=FocusMode106.Ready)return;
            int minutes;
            bool valid=FocusClock106.Parse(input.Text,out minutes);
            start.IsEnabled=valid;start.Content=valid?"开始":"1–180 分";
            start.Background=valid?main:error;
            start.ToolTip=valid?"开始 "+minutes+" 分钟专注并记住时长":"请输入 1 至 180 之间的整数。";
            AutomationProperties.SetName(start,(string)start.ToolTip);
            label.Text=valid?"专注时长":"请输入";
            label.Foreground=valid?dark:error;
            shell.BorderBrush=valid?PlayArt.Ink(input.IsKeyboardFocusWithin?"#187884":"#97BBD6"):error;
            Select(presets,valid?minutes:0);
        }
        internal void Refresh()
        {
            var next=buddy.FocusMode;
            bool ready=next==FocusMode106.Ready;
            if(!initialized || next!=mode || defaultMinutes!=buddy.PreferredFocusMinutes)
            {
                mode=next;initialized=true;lastSecond=-1;
                defaultMinutes=buddy.PreferredFocusMinutes;
                presets.Visibility=shell.Visibility=unit.Visibility=ready?Visibility.Visible:Visibility.Collapsed;
                active.Visibility=stop.Visibility=ready?Visibility.Collapsed:Visibility.Visible;
                if(ready)
                {
                    input.Text=defaultMinutes.ToString();Validate();
                }
                else
                {
                    bool paused=mode==FocusMode106.Paused;
                    label.Text=paused?"已暂停":"专注中";label.Foreground=mint;
                    start.IsEnabled=true;start.Content=paused?"继续":"暂停";
                    start.Background=paused?main:mint;
                    start.ToolTip=start.Content+"本轮 "+buddy.SessionFocusMinutes+" 分钟专注";
                    AutomationProperties.SetName(start,(string)start.ToolTip);
                }
            }
            if(ready)return;
            long remaining=buddy.FocusLeft(now()),second=(remaining+999)/1000;
            if(second==lastSecond)return;
            lastSecond=second;
            left.Text=FocusClock106.Format(remaining);
            amount.Width=((Border)amount.Parent).ActualWidth*Desktop.Clamp(1-remaining/(buddy.SessionFocusMinutes*60000.0),0,1);
        }
    }
}
