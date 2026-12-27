using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using System.Windows.Automation;

namespace Xiaobing {
    // The same controls are rendered by the update dialog and the offline UI tests.
    internal sealed class UpdateWindow : Window {
        internal readonly StackPanel Body=new StackPanel();
        readonly TextBlock message,stats;
        readonly ProgressBar bar;
        readonly TextBlock title;
        static SolidColorBrush ColorOf(string value) {
            var b=(SolidColorBrush)new BrushConverter().ConvertFromString(value);
            b.Freeze();return b;
        }
        internal static string Current {get{return typeof(UpdateWindow).Assembly.GetName().Version.ToString(3);}}
        static TextBlock Text(string value,string color,double size,bool bold=false) {
            return new TextBlock {Text=value,Foreground=ColorOf(color),FontSize=size,
                FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,TextWrapping=TextWrapping.Wrap,
                LineHeight=size*1.55,LineStackingStrategy=LineStackingStrategy.BlockLineHeight};
        }
        static Button ActionButton(string caption,bool primary) {
            var button=new Button{Content=caption,FontSize=14,Padding=new Thickness(15,7,15,7),
                MinHeight=36,MinWidth=85,BorderThickness=new Thickness(0),
                Background=ColorOf(primary?"#155E93":"#EAF2FA"),Foreground=ColorOf(primary?"#FFFFFF":"#19466B"),
                Cursor=System.Windows.Input.Cursors.Hand};
            var border=new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.CornerRadiusProperty,new CornerRadius(9));
            border.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(BackgroundProperty));
            border.SetValue(Border.PaddingProperty,new TemplateBindingExtension(PaddingProperty));
            var content=new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(VerticalAlignmentProperty,VerticalAlignment.Center);
            content.SetValue(HorizontalAlignmentProperty,HorizontalAlignment.Center);
            border.AppendChild(content);
            button.Template=new ControlTemplate(typeof(Button)){VisualTree=border};
            button.MouseEnter+=delegate{button.Background=ColorOf(primary?"#104C76":"#D8EAFB");};
            button.MouseLeave+=delegate{button.Background=ColorOf(primary?"#155E93":"#EAF2FA");};
            AutomationProperties.SetName(button,caption);
            return button;
        }
        internal static void ViewReleases() {
            try {
                using(var process=Process.Start(new ProcessStartInfo(ReleaseInfo.Latest){UseShellExecute=true})){}
            } catch {
                MessageBox.Show("请在浏览器中打开\n"+ReleaseInfo.Latest,"小冰桌宠 · 发布页");
            }
        }
        internal static string Amount(long bytes){return (bytes/1048576.0).ToString("0.00")+" MiB";}

        UpdateWindow(string heading,string chip,string note,string detail,string cancel,string confirm,bool working) {
            Title="小冰桌宠 · 软件更新";
            FontFamily=new FontFamily("Microsoft YaHei UI");
            Width=470;MaxWidth=Math.Max(320,SystemParameters.WorkArea.Width-20);
            MaxHeight=Math.Max(260,SystemParameters.WorkArea.Height-28);
            SizeToContent=SizeToContent.Height;
            ResizeMode=ResizeMode.NoResize;WindowStartupLocation=WindowStartupLocation.CenterScreen;
            Background=Brushes.White;UseLayoutRounding=true;SnapsToDevicePixels=true;
            var head=new DockPanel{LastChildFill=true};
            try {
                using(var icon=System.Drawing.Icon.ExtractAssociatedIcon(typeof(UpdateWindow).Assembly.Location)) {
                    if(icon!=null) {
                        Icon=Imaging.CreateBitmapSourceFromHIcon(icon.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());
                        var fox=new Image{Source=Icon,Width=36,Height=36,Margin=new Thickness(0,0,10,0)};
                        DockPanel.SetDock(fox,Dock.Left);head.Children.Add(fox);
                    }
                }
            }catch{}
            var badge=new Border{Background=ColorOf("#D9F5EE"),CornerRadius=new CornerRadius(10),
                Padding=new Thickness(10,4,10,4),VerticalAlignment=VerticalAlignment.Center,
                Child=Text(chip,"#086255",12,true)};
            DockPanel.SetDock(badge,Dock.Right);head.Children.Add(badge);
            title=Text(heading,"#163D63",20,true);
            title.VerticalAlignment=VerticalAlignment.Center;
            head.Children.Add(title);
            Body.Children.Add(new Border{Background=ColorOf("#EEF7FF"),Padding=new Thickness(22,18,22,18),Child=head});
            var main=new StackPanel{Margin=new Thickness(24,18,24,20)};
            Body.Children.Add(main);
            var owner=Text("本机 "+Current+"    ·    "+ReleaseInfo.Repo,"#486782",12);
            main.Children.Add(owner);
            message=Text(note,"#173E60",15);
            message.Margin=new Thickness(0,12,0,0);main.Children.Add(message);
            bar=new ProgressBar{Minimum=0,Maximum=100,Value=0,Height=7,Margin=new Thickness(0,16,0,0),
                Foreground=ColorOf("#127C78"),Background=ColorOf("#E4EEF6"),IsIndeterminate=working,
                Visibility=working?Visibility.Visible:Visibility.Collapsed};
            AutomationProperties.SetName(bar,"下载进度");main.Children.Add(bar);
            stats=Text(detail,"#3E5F77",13);
            stats.Margin=new Thickness(0,11,0,0);main.Children.Add(stats);
            var row=new DockPanel{Margin=new Thickness(0,20,0,0),LastChildFill=false};
            if(!working) {
                var link=ActionButton("查看发布页",false);
                link.Click+=delegate{ViewReleases();};DockPanel.SetDock(link,Dock.Left);row.Children.Add(link);
            }
            if(confirm!=null) {
                var yes=ActionButton(confirm,true);yes.Margin=new Thickness(8,0,0,0);
                yes.Click+=delegate{DialogResult=true;};DockPanel.SetDock(yes,Dock.Right);row.Children.Add(yes);
            }
            var no=ActionButton(cancel,confirm==null && !working);
            no.IsCancel=true;no.Click+=delegate{if(IsVisible)Close();};
            DockPanel.SetDock(no,Dock.Right);row.Children.Add(no);main.Children.Add(row);
            Content=new ScrollViewer{Content=Body,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Focusable=false};
        }
        internal static UpdateWindow Checking(){
            return new UpdateWindow("正在检查更新","GitHub","正在读取最新正式版的签名清单。","仅检查版本，不会自动安装。","取消检查",null,true);
        }
        internal static UpdateWindow Outcome(string problem,bool auto){
            return new UpdateWindow(problem==null?"已是最新版本":"本次未更新",problem==null?"已核验":"保留原版",
                problem??"小冰 "+Current+" 与 GitHub 最新正式版一致。",
                auto?"自动检查已开启，每 6 小时检查一次。发现新版本时会先询问你。":"自动检查已关闭。随时可以从托盘手动检查更新。",
                "知道了",null,false);
        }
        internal static UpdateWindow Offer(ReleaseInfo info,bool fallback) {
            string notes=String.Join(" ",(info.Notes??"").Split((char[])null,StringSplitOptions.RemoveEmptyEntries));
            string kind=info.Patch?"增量包":"完整包";
            return new UpdateWindow("发现新版本 "+info.Version,"签名已验证",
                (fallback?"增量包暂时无法下载，可改用完整包。\n":"")+kind+"  ·  "+Amount(info.Bytes)+"\n"+notes,
                "下载并校验后，将备份旧程序并重启小冰。保留存档、本机设置和自启选项。重启会结束聊天并清除临时连接，请先留存重要内容。",
                "稍后再说","下载并重启",false);
        }
        internal static UpdateWindow Download(ReleaseInfo info) {
            return new UpdateWindow("正在更新 "+info.Version,info.Patch?"增量更新":"完整更新",
                "正在确认 GitHub 正式版…","校验后将备份旧程序并重启。取消后会保留当前版本。","取消更新",null,true);
        }
        internal void Progress(long current,long total) {
            if(current<0||total<=0||current>total)return;
            bar.IsIndeterminate=false;bar.Value=100.0*current/total;
            message.Text=current==total?"下载完成，正在校验文件…":
                String.Format("已下载 {0} / {1}  ·  {2}%",Amount(current),Amount(total),(int)bar.Value);
        }
    }
}
