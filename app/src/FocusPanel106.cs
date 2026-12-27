using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Xiaobing
{
    // The menu editor stays inside the menu HWND, so it also works when the
    // whole menu is scaled down to fit a small monitor.
    internal sealed partial class Panel
    {
        FocusMode106 shownFocus;
        bool focusEditorReady;

        void SetupFocus106()
        {
            Find<Button>("Focus").Click+=delegate {
                if(buddy.ChangeFocus(time(),shownFocus,buddy.PreferredFocusMinutes))dismiss();
                else Refresh();
            };
            Find<Button>("FocusOptions").Click+=delegate {
                if(shownFocus!=buddy.FocusMode){Refresh();return;}
                if(shownFocus==FocusMode106.Ready)OpenFocus106();
                else {buddy.StopFocus(time());dismiss();}
            };
        }

        void BuildFocus106()
        {
            var input=Find<TextBox>("FocusInput");
            Find<Image>("FocusPortrait").Source=art[new Frame(99,0)];
            var presets=Find<UniformGrid>("FocusPresets");
            foreach(int n in FocusClock106.Presets)
            {
                int duration=n;
                var b=FocusBar106.Preset(duration,input);
                presets.Children.Add(b);
            }
            Find<Button>("FocusBack").Click+=delegate {Page(0);};
            Find<Button>("FocusLess").Click+=delegate {StepFocus106(-1);};
            Find<Button>("FocusMore").Click+=delegate {StepFocus106(1);};
            Find<Button>("FocusSave").Click+=delegate {CommitFocus106(false);};
            Find<Button>("FocusStart").Click+=delegate {CommitFocus106(true);};
            input.KeyDown+=delegate(object sender,KeyEventArgs e){
                if(e.Key==Key.Enter){e.Handled=true;if(!e.IsRepeat)CommitFocus106(true);}
                else if(e.Key==Key.Up || e.Key==Key.Down){e.Handled=true;StepFocus106(e.Key==Key.Up?1:-1);}
            };
            input.GotKeyboardFocus+=delegate {input.SelectAll();UpdateFocus106();};
            input.LostKeyboardFocus+=delegate {UpdateFocus106();};
            input.TextChanged+=delegate {UpdateFocus106();};
            focusEditorReady=true;
        }

        internal void OpenFocus106()
        {
            Page(0);
            if(buddy.FocusMode!=FocusMode106.Ready)return;
            if(!focusEditorReady)BuildFocus106();
            Find<StackPanel>("Actions").Visibility=Visibility.Collapsed;
            Find<Grid>("FocusPicker").Visibility=Visibility.Visible;
            Find<TextBox>("FocusInput").Text=buddy.PreferredFocusMinutes.ToString();
            UpdateFocus106();
        }
        void StepFocus106(int delta)
        {
            var input=Find<TextBox>("FocusInput");
            int n;
            if(!FocusClock106.Parse(input.Text,out n))n=buddy.PreferredFocusMinutes;
            input.Text=Math.Max(1,Math.Min(FocusClock106.Maximum,n+delta)).ToString();
            input.SelectAll();
        }
        void CommitFocus106(bool start)
        {
            int n;
            if(buddy.FocusMode!=FocusMode106.Ready){Page(0);return;}
            if(!FocusClock106.Parse(Find<TextBox>("FocusInput").Text,out n))return;
            if(start){if(buddy.BeginFocus(time(),n))dismiss();return;}
            buddy.ChooseFocusMinutes(n);Page(0);
            Find<TextBlock>("Hint").Text=buddy.SaveProblem?"本次可用，存档暂时无法写入":"已记住 "+n+" 分钟，下次可直接开始";
        }
        void UpdateFocus106()
        {
            int n;
            var input=Find<TextBox>("FocusInput");
            bool ok=FocusClock106.Parse(input.Text,out n);
            Find<Border>("FocusInputShell").BorderBrush=PlayArt.Ink(!ok?"#B4413F":input.IsKeyboardFocusWithin?"#14798D":"#95B9D7");
            Find<TextBlock>("FocusPreview").Text=ok?FocusClock106.Format(60000L*n):"--:--";
            Find<TextBlock>("FocusToday").Text="今天已专注 "+buddy.Book.Page.FocusTotal+" 分钟，完成 "+buddy.Book.Page.Focus+" 轮";
            Find<Button>("FocusStart").IsEnabled=Find<Button>("FocusSave").IsEnabled=ok;
            Find<Button>("FocusLess").IsEnabled=!ok || n>1;
            Find<Button>("FocusMore").IsEnabled=!ok || n<FocusClock106.Maximum;
            var guide=Find<TextBlock>("FocusGuide");
            guide.Text=ok?"可选 1 至 180 分钟，默认 45 分钟。\n开始后会记住时长，右键小冰可暂停或继续。":
                "请输入 1 至 180 之间的整数分钟。";
            guide.Foreground=PlayArt.Ink(ok?"#42637B":"#A53E29");
            FocusBar106.Select(Find<UniformGrid>("FocusPresets"),ok?n:0);
        }
        void RefreshFocus106(string value)
        {
            shownFocus=buddy.FocusMode;
            bool ready=shownFocus==FocusMode106.Ready;
            string caption=ready?"开始":shownFocus==FocusMode106.Running?"暂停":"继续";
            var action=Find<Button>("Focus");
            var options=Find<Button>("FocusOptions");
            Find<TextBlock>("Timer").Text=value;
            Find<TextBlock>("TimerAction").Text=caption;
            AutomationProperties.SetName(action,caption+"专注，"+value);
            action.ToolTip=ready?"按已选时长开始专注，可在旁边更改时长。":caption+"本轮专注，还剩 "+buddy.Remaining(time());
            options.Content=ready?"时长":"结束";
            options.ToolTip=ready?"设置专注时长，默认 45 分钟":"提前结束本轮，不计入完成时间。";
            options.Background=PlayArt.Ink(ready?"#EAF3FD":"#FDEDE9");
            options.Foreground=PlayArt.Ink(ready?"#155481":"#953D29");
            AutomationProperties.SetName(options,ready?"设置专注时长":"提前结束本轮专注");
            if(Find<Grid>("FocusPicker").Visibility==Visibility.Visible){
                if(!ready){Page(0);return;}
                UpdateFocus106();
            }
        }
    }
}
