using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.Win32;

internal static class UpdateUI
{
    internal static void ConfigureRendering()
    {
        // The updater is a small two-dimensional dialog. Keep it independent
        // of the GPU driver and of the companion's own rendering settings.
        RenderOptions.ProcessRenderMode=System.Windows.Interop.RenderMode.SoftwareOnly;
    }

#if !DELTA_TEST
    [STAThread]
    static void Main()
    {
        ConfigureRendering();
        var app=new Application{ShutdownMode=ShutdownMode.OnMainWindowClose};
        app.Run(new Wizard());
    }
#endif

    // Use measured WPF rows. File selection and commands are always outside
    // the scrolling region, including when a long error is being displayed.
    internal sealed class Wizard : Window
    {
        const string Stable="小冰桌宠.exe", Legacy="小冰桌宠10.2.3.exe";
        internal static string ExistingInstall(string command){
            if(String.IsNullOrEmpty(command) || command.Length<8 || command[0]!='"' || command[command.Length-1]!='"')return null;
            string entry=command.Substring(1,command.Length-2);
            if(entry.IndexOf('"')>=0 || entry[1]!=':' || entry[2]!='\\' || entry.IndexOf(':',2)>=0)return null;
            try {
                string name=Path.GetFileName(entry);
                if(!String.Equals(name,Stable,StringComparison.OrdinalIgnoreCase) &&
                   !String.Equals(name,Legacy,StringComparison.OrdinalIgnoreCase) &&
                   !String.Equals(name,"Xiaobing.exe",StringComparison.OrdinalIgnoreCase))return null;
                if(new DriveInfo(entry.Substring(0,3)).DriveType!=DriveType.Fixed || !File.Exists(entry))return null;
                return Xiaobing.InstallLocation.PhysicalImage(entry);
            }catch(Exception){return null;}
        }
        const string Prompt="先复制要保留的聊天，再右键托盘图标选「退出小冰」。";
        const string Dark="#173A5D",Blue="#165DA5",Sub="#45627D",Green="#0B6A52",Red="#9E343A";
        internal readonly FrameworkElement Surface;
        internal readonly Button action,browse,cancel;
        internal readonly TextBox file;
        internal readonly TextBlock status;
        readonly TextBlock title,step,subtitle,shortcut;
        readonly Border heading,notice;
        readonly ScrollViewer feedback;
        readonly Grid fields,bar;
        readonly ProgressBar activity;
        int selection,sourceVersion;
        bool closed,applying,ready,done;

        static Brush Paint(string color){
            var b=(SolidColorBrush)new BrushConverter().ConvertFromString(color);b.Freeze();return b;
        }
        static TextBlock Label(string s,double size,string color,bool bold=false){
            return new TextBlock{Text=s,FontSize=size,Foreground=Paint(color),TextWrapping=TextWrapping.Wrap,
                FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center};
        }
        static void Place(Grid g,UIElement control,int row,int col=0){
            Grid.SetRow(control,row);Grid.SetColumn(control,col);g.Children.Add(control);
        }
        static Grid Line(){
            var g=new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
            g.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            g.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            return g;
        }
        static Button Command(string caption,string name,double width,bool primary=false){
            var b=new Button{Content=caption,Name=name,Height=40,Width=width,FontSize=14,FontWeight=FontWeights.SemiBold,
                Background=Paint(primary?Blue:"#E8F0F8"),Foreground=Paint(primary?"#FFFFFF":Dark),Cursor=Cursors.Hand,
                Margin=new Thickness(9,0,0,0),FocusVisualStyle=null};
            b.Template=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
              <Border Name='box' CornerRadius='9' BorderThickness='2' BorderBrush='Transparent' Background='{TemplateBinding Background}'>
                <ContentPresenter VerticalAlignment='Center' HorizontalAlignment='Center'/>
              </Border><ControlTemplate.Triggers>
                <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='BorderBrush' Value='#75ABD5'/></Trigger>
                <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='box' Property='BorderBrush' Value='#D8943F'/></Trigger>
                <Trigger Property='IsPressed' Value='True'><Setter TargetName='box' Property='Opacity' Value='0.75'/></Trigger>
                <Trigger Property='IsEnabled' Value='False'><Setter TargetName='box' Property='Opacity' Value='0.46'/></Trigger>
              </ControlTemplate.Triggers></ControlTemplate>");
            return b;
        }
        internal Wizard(){
            Title="小冰桌宠 "+Upgrade.NewLabel+" · 离线升级助手";
            WindowStartupLocation=WindowStartupLocation.CenterScreen;
            ResizeMode=ResizeMode.CanResize;
            var work=SystemParameters.WorkArea;
            MinWidth=Math.Min(360,work.Width);MinHeight=Math.Min(278,work.Height);
            Width=Math.Min(582,work.Width-12);Height=Math.Min(368,work.Height-12);
            UseLayoutRounding=true;SnapsToDevicePixels=true;
            FontFamily=new FontFamily("Microsoft YaHei UI");FontSize=14;
            TextOptions.SetTextFormattingMode(this,TextFormattingMode.Display);
            AllowsTransparency=false;Opacity=1;Background=Brushes.White;
            var surface=new Grid{Background=Brushes.White};
            Surface=surface;Content=surface;
            WizardSurface106.Install(this,surface);
            for(int i=0;i<5;i++)surface.RowDefinitions.Add(new RowDefinition{Height=i==4?new GridLength(1,GridUnitType.Star):GridLength.Auto});

            var headingLine=Line();
            var words=new StackPanel();
            title=Label("升级到 "+Upgrade.NewLabel,21,Dark,true);
            subtitle=Label("接入小冰桌宠 GitHub 发布页，更新前先校验来源。",13,Blue);
            subtitle.Margin=new Thickness(0,3,0,0);
            words.Children.Add(title);words.Children.Add(subtitle);Place(headingLine,words,0);
            var mark=new System.Windows.Shapes.Path{Data=Geometry.Parse(
                "M24,1 L24,47 M4,12 L44,36 M4,36 L44,12 M17,6 L24,13 L31,6 M17,42 L24,35 L31,42 "+
                "M4,20 L14,18 L12,8 M36,40 L34,30 L44,28 M4,28 L14,30 L12,40 M36,8 L34,18 L44,20"),
                Stroke=Paint("#529BD4"),StrokeThickness=2.8,StrokeStartLineCap=PenLineCap.Round,
                StrokeEndLineCap=PenLineCap.Round,StrokeLineJoin=PenLineJoin.Round,
                Width=43,Height=43,Stretch=Stretch.Uniform,VerticalAlignment=VerticalAlignment.Center};
            Place(headingLine,mark,0,1);
            heading=new Border{Child=headingLine,Background=Paint("#EAF5FF"),Padding=new Thickness(23,12,25,12)};
            Place(surface,heading,0);
            step=Label(Prompt,14,Dark,true);step.Margin=new Thickness(23,16,23,10);Place(surface,step,1);
            fields=Line();fields.Margin=new Thickness(22,0,22,0);
            file=new TextBox{Name="ProgramPath",Text="正在查找已安装的小冰…",IsReadOnly=true,IsReadOnlyCaretVisible=true,
                Background=Paint("#F2F6FB"),Foreground=Paint(Dark),BorderBrush=Paint("#CEDDEB"),
                Padding=new Thickness(9,2,9,2),FontSize=14,Height=40,VerticalContentAlignment=VerticalAlignment.Center,
                TextWrapping=TextWrapping.NoWrap};
            AutomationProperties.SetName(file,"小冰主程序完整路径");
            // Keep the filename in view when a long path is selected or the window gets narrower.
            file.SizeChanged+=delegate{RevealName();};
            Place(fields,file,0);
            browse=Command("浏览…","Browse",84);Place(fields,browse,0,1);Place(surface,fields,2);

            bar=Line();bar.Margin=new Thickness(22,16,22,16);
            shortcut=Label("保留存档、设置和开机自启",12.5,Sub);
            Place(bar,shortcut,0);
            cancel=Command("取消","Cancel",80);Place(bar,cancel,0,1);
            action=Command("确认升级","ApplyUpdate",122,true);action.IsDefault=true;action.IsEnabled=false;
            AutomationProperties.SetAcceleratorKey(action,"Enter");Place(bar,action,0,2);Place(surface,bar,3);
            status=Label("正在查找小冰主程序，也可以点「浏览」手动选择。确认升级前不会修改任何文件。",13,Sub);
            status.LineHeight=21;status.Name="Status";
            AutomationProperties.SetName(status,"更新提示");
            feedback=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Content=status,Focusable=false};
            activity=new ProgressBar{Height=3,IsIndeterminate=true,Visibility=Visibility.Collapsed,Foreground=Paint(Blue)};
            var bottom=new Grid();
            bottom.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
            bottom.RowDefinitions.Add(new RowDefinition());
            Place(bottom,activity,0);Place(bottom,feedback,1);
            notice=new Border{Child=bottom,Background=Paint("#F4F8FC"),Padding=new Thickness(22,10,20,10)};
            Place(surface,notice,4);
            surface.SizeChanged+=delegate{
                bool small=surface.ActualHeight<305||surface.ActualWidth<445;
                heading.Padding=small?new Thickness(14,6,16,6):new Thickness(23,12,25,12);
                title.FontSize=small?17:21;subtitle.FontSize=small?12:13;
                mark.Width=mark.Height=small?32:43;
                step.Margin=small?new Thickness(14,8,14,7):new Thickness(23,16,23,10);
                fields.Margin=small?new Thickness(14,0,14,0):new Thickness(22,0,22,0);
                bar.Margin=small?new Thickness(14,8,14,8):new Thickness(22,16,22,16);
                notice.Padding=small?new Thickness(14,5,14,6):new Thickness(22,10,20,10);
                shortcut.Visibility=surface.ActualWidth<430?Visibility.Collapsed:Visibility.Visible;
                heading.Visibility=surface.ActualHeight<220?Visibility.Collapsed:Visibility.Visible;
            };
            cancel.Click+=delegate{if(!applying)Close();};
            action.Click+=delegate{Confirm();};
            browse.Click+=delegate{ChoosePath();};
            PreviewKeyDown+=delegate(object sender,KeyEventArgs ev){
                if(ev.Key==Key.Escape){ev.Handled=true;if(!applying)Close();return;}
                if(ev.Key!=Key.Enter)return;
                if(ev.IsRepeat||applying){ev.Handled=true;return;}
                if(browse.IsKeyboardFocusWithin||cancel.IsKeyboardFocusWithin)return;
                ev.Handled=true;
                if(action.IsEnabled)Confirm();else if(browse.IsEnabled)ChoosePath();
            };
            Closing+=delegate(object sender,System.ComponentModel.CancelEventArgs e){if(applying)e.Cancel=true;};
            Closed+=delegate{closed=true;selection++;};
            ContentRendered+=FirstView;
        }
        internal async void FirstView(object sender,EventArgs e){
            ContentRendered-=FirstView;
            if(closed||selection!=0)return;
            // Only begin filesystem and startup-entry lookups once the first
            // frame is readable. A manual selection always wins a race.
            string found=null;
            try{found=await Task.Run(()=>FindInstalled());}
            catch(Exception){ /* Manual selection is still available. */ }
            if(closed||selection!=0)return;
            if(found!=null){SelectFile(found);return;}
            file.Text="尚未选择小冰主程序";
            Note("支持小冰 "+Upgrade.Supported+"。点「浏览」选择原安装目录里的小冰桌宠.exe 或小冰桌宠10.2.3.exe。",Sub);
            browse.Focus();
        }
        static string FindInstalled(){
            string folder=AppDomain.CurrentDomain.BaseDirectory;
            string found=null;int matches=0;
            foreach(var name in new[]{Stable,Legacy,"Xiaobing.exe"}){
                string here=Path.Combine(folder,name);
                if(File.Exists(here)){found=here;matches++;}
            }
            if(matches==1)return found;
#if !DELTA_TEST
            if(matches==0){
                try {
                    using(var run=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run")){
                        string path=run==null?null:ExistingInstall(run.GetValue("XiaobingDesktop80") as string);
                        if(path!=null)return path;
                    }
                }catch(Exception){ /* Manual selection is still available. */ }
            }
#endif
            return null;
        }
        void ChoosePath(){
#if !DELTA_TEST
            if(!browse.IsEnabled||done||applying)return;
            var pick=new OpenFileDialog{Title="选择原安装目录里的小冰主程序",CheckFileExists=true,
                Filter="小冰桌宠主程序|"+Stable+";"+Legacy+";Xiaobing.exe|应用程序 (*.exe)|*.exe"};
            try{if(pick.ShowDialog(this)==true)SelectFile(pick.FileName);}
            catch(Exception){Note("无法打开文件选择窗口。把更新包放到小冰主程序旁，再重新打开。",Red);}
#else
            throw new InvalidOperationException("An off-screen check cannot open a file picker.");
#endif
        }
        void Note(string text,string color){
            status.Foreground=Paint(color);status.Text=text;feedback.ScrollToTop();
        }
        void Busy(string message){
            ready=false;action.IsEnabled=browse.IsEnabled=false;cancel.IsEnabled=!applying;
            activity.Visibility=Visibility.Visible;
            Note(message,Blue);
        }
        void Idle(){
            activity.Visibility=Visibility.Collapsed;
            cancel.IsEnabled=true;browse.IsEnabled=true;
        }
        void RevealName(){
            file.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded,new Action(delegate{
                if(!closed && file.ViewportWidth>0 && file.ExtentWidth > file.ViewportWidth)
                    file.ScrollToHorizontalOffset(file.ExtentWidth);
            }));
        }
        internal async void SelectFile(string path){
            if(closed||done||applying)return;
            int id=++selection;
            file.Text=path;file.ToolTip=path;file.CaretIndex=path.Length;RevealName();
            step.Text=Prompt;cancel.Content="取消";Busy("正在检查主程序版本…");
            try{
                var result=await Task.Run(delegate{
                    string resolved=Xiaobing.InstallLocation.PhysicalImage(path);
                    return new { Path=resolved, Version=Upgrade.VersionOf(resolved) };
                });
                if(closed||id!=selection)return;
                if(file.Text!=result.Path){
                    file.Text=result.Path;file.ToolTip=result.Path;file.CaretIndex=result.Path.Length;RevealName();
                }
                int version=result.Version;
                Idle();
                if(version==Upgrade.NewVersion){
                    step.Text="小冰已是 "+Upgrade.NewLabel+"，无需重复升级。";
                    cancel.Content="关闭";Note("本次没有修改任何文件。右键托盘里的小冰，选「检查更新」就能查看新版本。",Green);
                    cancel.Focus();return;
                }
                sourceVersion=version;
                ready=true;action.IsEnabled=true;
                string release=Upgrade.Release(version);
                Note("小冰 "+release+" 将升级到 "+Upgrade.NewLabel+"。升级前会备份旧程序，保留原文件名。\n可从 GitHub 自动检查更新，也可在托盘菜单关闭。",Green);
                action.Focus();
            }catch(Exception ex){
                if(closed||id!=selection)return;
                Idle();Note(Problem(ex),Red);browse.Focus();
            }
        }
        static string Problem(Exception ex){
            return ex is InvalidOperationException?ex.Message:"无法完成操作。请确认小冰已经退出，且安装目录可写。";
        }
        async void Confirm(){
            if(done){Close();return;}
            if(closed||!ready||applying||!action.IsEnabled)return;
            string path=file.Text;
            applying=true;
            Busy("正在备份并更新小冰，请稍候…");
            try{
                int expected=sourceVersion;
                await Task.Run(()=>Upgrade.Apply(path,expected));
                applying=false;Idle();done=true;
                title.Text="已升级到 "+Upgrade.NewLabel;subtitle.Text="从原入口打开小冰，右键托盘图标可检查更新。";
                step.Text="点「完成」，从原来的入口重新打开小冰。";
                browse.Visibility=cancel.Visibility=Visibility.Collapsed;
                action.Content="完成";action.IsEnabled=true;action.Focus();
                Note("旧程序已存入原目录下以「"+Upgrade.NewLabel+"升级前备份」开头的文件夹。\n小冰可从 GitHub 检查新版本，确认后才安装。",Green);
            }catch(Exception ex){
                applying=false;Idle();ready=true;action.IsEnabled=true;Note(Problem(ex),Red);action.Focus();
            }
        }
    }
}
