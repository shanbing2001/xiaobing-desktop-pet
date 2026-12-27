using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed class CareWindow:Window
    {
        internal readonly FrameworkElement Root=Sprites.MakePanel("Care.xaml");
        readonly Desktop host;
        readonly Storage storage;
        internal readonly CareOptions Draft;
        int originalMonitor;
        string[] copies=new string[0];
        string restoreName;
        bool ready;
        internal int Active {get;private set;}
        static readonly Brush accent=Ink("#136F68"),normal=Ink("#31546A"),error=Ink("#A04724");
        static readonly string[] hints={
            "按住临时穿透键再点击，松开后恢复原来的状态。",
            "点列表中的程序名可修改规则，保存后生效。",
            "支持当天或跨午夜的一个时间段。",
            "备份只包含已保存的进度。手动备份和恢复立即生效。"
        };
        static Brush Ink(string s){var b=(Brush)new BrushConverter().ConvertFromString(s);b.Freeze();return b;}
        internal T F<T>(string name) where T:FrameworkElement
        {
            var el=Root.FindName(name) as T;if(el==null)throw new InvalidOperationException(name);return el;
        }
        internal Button Btn(string name){return F<Button>(name);}
        TextBlock TextOf(string name){return F<TextBlock>(name);}
        CheckBox Check(string name){return F<CheckBox>(name);}
        ComboBox Combo(string name){return F<ComboBox>(name);}
        TextBox Field(string name){return F<TextBox>(name);}
        void Bind(string name,Action run){Btn(name).Click+=delegate {run();};}
        void Note(string text,bool warn=false)
        {
            var note=TextOf("Notice");note.Foreground=warn?error:normal;note.Text=text;
        }
        internal CareWindow(Sprites art,Desktop parent,Storage disk,Rect work)
        {
            host=parent;storage=disk;Draft=host.Options.Copy();
            Title="小冰的贴心设置 · 10.6.2";Topmost=true;ShowInTaskbar=false;
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
            WindowStartupLocation=WindowStartupLocation.Manual;
            AllowsTransparency=true;Background=Brushes.Transparent;
            double zoom=Math.Min(1,Math.Min((work.Width-16)/662,(work.Height-16)/540));
            Width=662*zoom;Height=540*zoom;
            Left=work.X+(work.Width-Width)/2;Top=work.Y+(work.Height-Height)/2;
            Content=zoom==1?(object)Root:new Viewbox{Child=Root,Stretch=Stretch.Uniform};
#if VERIFY
            Opacity=0;ShowActivated=false;
#endif
            F<Image>("Landscape").Source=art.Grounds[3];
            var sample=F<Image>("Fox");
            Action refreshLook=delegate {
                F<Image>("Avatar").Source=art.DawnLook(new Frame(3,2),host.Buddy,false);
                F<Image>("Nap").Source=art.DawnLook(new Frame(43,5),host.Buddy,false);
                sample.Source=art.DawnLook(new Frame(0,0),host.Buddy,false);
            };
            refreshLook();Activated+=delegate {refreshLook();};
            TextOf("Intro").Text="小冰 10.6.2   ·   灵动原生版";
            F<Grid>("Handle").MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e)
            {if(!e.Handled && Mouse.LeftButton==MouseButtonState.Pressed)DragMove();};
            for(int i=0;i<4;i++){int k=i;Bind("Tab"+k,()=>Page(k));}
            Bind("Exit",Close);Bind("Cancel",Close);Bind("Save",Save);
            PreviewKeyDown+=delegate(object sender,KeyEventArgs e)
            {
                if(e.Key==Key.Escape){e.Handled=true;if(restoreName!=null)ResetConfirm();else Close();}
            };
            var amount=F<Slider>("Amount");
            amount.Value=Draft.Strength;Check("Fade").IsChecked=Draft.Fade;
            Check("Lock").IsChecked=Draft.Locked;
            amount.ValueChanged+=delegate {Preview();};
            Check("Fade").Click+=delegate {Preview();};
            sample.MouseEnter+=delegate {Preview();};sample.MouseLeave+=delegate {Preview();};
            Combo("Keys").ItemsSource=CareOptions.Shortcuts;Combo("Keys").SelectedIndex=Draft.Shortcut;
            LoadDisplays();
            Combo("Rule").ItemsSource=new[]{CareOptions.Modes[1],CareOptions.Modes[2],CareOptions.Modes[3],CareOptions.Modes[4],CareOptions.Modes[5],CareOptions.Modes[6]};
            Combo("Rule").SelectedIndex=0;
            Field("AppName").TextChanged+=delegate {TextOf("Placeholder").Visibility=Field("AppName").Text.Length>0?Visibility.Collapsed:Visibility.Visible;};
            Field("AppName").KeyDown+=delegate(object sender,KeyEventArgs e){if(e.Key==Key.Enter){e.Handled=true;AddRule();}};
            Bind("Pick",Pick);Bind("Add",AddRule);
            Field("From").Text=CareOptions.Clock(Draft.Start);Field("To").Text=CareOptions.Clock(Draft.End);
            Check("Schedule").IsChecked=Draft.Schedule;Check("Weekdays").IsChecked=Draft.Weekdays;
            Check("Schedule").Click+=delegate {TimeLine();};Check("Weekdays").Click+=delegate {TimeLine();};
            Field("From").TextChanged+=delegate {TimeLine();};Field("To").TextChanged+=delegate {TimeLine();};
            F<ListBox>("Copies").SelectionChanged+=delegate {ResetConfirm();};
            Bind("Backup",delegate
            {
                bool success=storage.BackupNow(host.Buddy.Book);
                LoadCopies();Note(storage.BackupMessage,!success);
            });
            Bind("Restore",Restore);
            ready=true;Preview();RenderRules();TimeLine();Page(0);
        }
        internal void LoadDisplays()
        {
            Combo("Screens").ItemsSource=host.DisplayChoices();
            originalMonitor=host.CurrentDisplayIndex();Combo("Screens").SelectedIndex=originalMonitor;
        }
        internal void Page(int k)
        {
            Active=k;ResetConfirm();
            for(int i=0;i<4;i++)
            {
                F<FrameworkElement>("Page"+i).Visibility=k==i?Visibility.Visible:Visibility.Collapsed;
                var b=Btn("Tab"+i);b.Background=i==k?accent:Brushes.Transparent;b.Foreground=i==k?Brushes.White:normal;
            }
            Note(hints[k]);if(k==3)LoadCopies();
        }
        void Preview()
        {
            if(!ready)return;
            Draft.Strength=(int)Math.Round(F<Slider>("Amount").Value);
            Draft.Fade=Check("Fade").IsChecked==true;
            TextOf("Percent").Text=Draft.Strength+"%";
            var fox=F<Image>("Fox");
            fox.Opacity=Draft.Target(fox.IsMouseOver?0:3,false,false,false);
            TextOf("PreviewNote").Text=Draft.Fade?"把鼠标移到小冰身上\n试试看淡化效果":"智能淡化已关闭\n小冰会保持当前不透明度";
        }
        void Pick()
        {
            var picker=new Microsoft.Win32.OpenFileDialog{Title="选择应用程序",Filter="应用程序 (*.exe)|*.exe",CheckFileExists=true,Multiselect=false};
            if(picker.ShowDialog(this)==true)Field("AppName").Text=picker.SafeFileName;
        }
        void AddRule()
        {
            if(!Draft.SetRule(Field("AppName").Text,Combo("Rule").SelectedIndex+1))
            {Note("请输入一个有效程序名，例如 Code.exe，不需要路径。",true);return;}
            Field("AppName").Clear();RenderRules();Note("已更新列表，点「保存设置」后生效。");
        }
        void RenderRules()
        {
            var rows=F<StackPanel>("Rules");rows.Children.Clear();
            TextOf("NoRules").Visibility=Draft.Apps.Count==0?Visibility.Visible:Visibility.Collapsed;
            foreach(var value in Draft.Apps)
            {
                var r=value;
                var row=new Grid{Margin=new Thickness(3,3,3,2)};
                var app=new Button{Content=new TextBlock{Text=r.Name+".exe",TextTrimming=TextTrimming.CharacterEllipsis,Width=245},
                    ToolTip=r.Name+".exe  ·  点此修改",HorizontalAlignment=HorizontalAlignment.Left,Background=Brushes.White,Padding=new Thickness(11,5,11,5)};
                var mode=new TextBlock{Text=CareOptions.Modes[r.Mode],Margin=new Thickness(286,0,0,0),Foreground=accent,VerticalAlignment=VerticalAlignment.Center};
                var remove=new Button{Content="移除",HorizontalAlignment=HorizontalAlignment.Right,Padding=new Thickness(10,4,10,5),FontSize=12};
                app.Click+=delegate {Field("AppName").Text=r.Name+".exe";Combo("Rule").SelectedIndex=r.Mode-1;};
                remove.Click+=delegate {if(string.Equals(CareOptions.Clean(Field("AppName").Text),r.Name,StringComparison.OrdinalIgnoreCase))Field("AppName").Clear();Draft.Apps.Remove(r);RenderRules();Note("已从列表移除，保存后生效。");};
                row.Children.Add(app);row.Children.Add(mode);row.Children.Add(remove);rows.Children.Add(row);
            }
        }
        bool Times()
        {
            int start,end;
            if(!CareOptions.ParseClock(Field("From").Text,out start) || !CareOptions.ParseClock(Field("To").Text,out end) || start==end)return false;
            Draft.Start=start;Draft.End=end;return true;
        }
        void TimeLine()
        {
            Draft.Schedule=Check("Schedule").IsChecked==true;
            Draft.Weekdays=Check("Weekdays").IsChecked==true;
            bool valid=Times();
            if(ready && Active==2 && (valid || !Draft.Schedule))Note(hints[2]);
            TextOf("TimePreview").Text=!Draft.Schedule?"勿扰未开启":!valid?"请检查时间":CareOptions.Clock(Draft.Start)+" – "+(Draft.Start>Draft.End?"次日 ":"")+CareOptions.Clock(Draft.End);
            TextOf("TimeDetail").Text=!Draft.Schedule?"按平时的习惯陪你":Draft.Weekdays?"周一至周五开始":"每天";
        }
        void Save()
        {
            TimeLine();
            if(Draft.Schedule && !Times())
            {Page(2);Note("请用 24 小时制填写两个不同时间，例如 22:30 和 07:00。",true);return;}
            if(Field("AppName").Text.Trim().Length>0)
            {Page(1);Note("请先点「添加或更新」，或清空未添加的程序名。",true);return;}
            Preview();Draft.Shortcut=Combo("Keys").SelectedIndex;
            Draft.Locked=Check("Lock").IsChecked==true;
            int display=Combo("Screens").SelectedIndex;
            if(!host.Configure(Draft,display==originalMonitor?-1:display))
            {Note("未能写入存档，请检查小冰的记忆文件夹。",true);return;}
            Close();
        }
        void ResetConfirm()
        {
            restoreName=null;
            Btn("Restore").Content="恢复选中备份";
            Btn("Restore").IsEnabled=F<ListBox>("Copies").SelectedIndex>=0;
            TextOf("Warning").Text="选中一个时间点即可恢复，原进度会先自动备份。";
            TextOf("Warning").Foreground=normal;
        }
        void LoadCopies()
        {
            var list=F<ListBox>("Copies");
            copies=storage.Backups();list.Items.Clear();
            foreach(var name in copies)
            {
                var row=new Grid{Margin=new Thickness(7,5,8,5)};
                string kind=System.IO.Path.GetFileNameWithoutExtension(name).Substring(24);
                string stamp=name.Substring(0,10)+"    "+name.Substring(11,8).Replace('-',':');
                row.Children.Add(new TextBlock{Text=stamp,ToolTip=name,Foreground=normal});
                row.Children.Add(new TextBlock{Text=kind+"备份",HorizontalAlignment=HorizontalAlignment.Right,Foreground=accent});
                list.Items.Add(row);
            }
            if(list.Items.Count!=0)list.SelectedIndex=0;
            ResetConfirm();
            if(storage.BackupFailed)Note(storage.BackupMessage,true);
            else if(copies.Length==0)Note("还没有备份。可以先点「立即备份」。");
        }
        void Restore()
        {
            int i=F<ListBox>("Copies").SelectedIndex;
            if(i<0 || i>=copies.Length)return;
            if(restoreName!=copies[i])
            {
                restoreName=copies[i];Btn("Restore").Content="确认恢复";
                TextOf("Warning").Text="将用所选记录替换进度和设置，并重新加载小冰。当前专注和未保存设置不会保留。按 Esc 取消。";
                TextOf("Warning").Foreground=error;return;
            }
            if(host.RestoreBackup(restoreName)){Root.IsEnabled=false;return;}
            ResetConfirm();Note(storage.BackupMessage,true);
        }
    }
}
