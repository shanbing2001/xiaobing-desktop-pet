using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace Xiaobing
{
    internal sealed partial class StudyWindow : Window
    {
        const string Ink="#1D3851",Soft="#49677D",Blue="#215981",Pale="#E8F2FA",Sea="#186F65",Mint="#DEF3EA",
            Rose="#9E455F",Pink="#FDEDF1",White="#FFFFFF",Gold="#995D19",Cream="#FFF2D9",Rule="#DEEBF4";
        const double W=766,H=622;
        readonly Companion fox;
        readonly Sprites art;
        readonly DispatcherTimer watch=new DispatcherTimer(DispatcherPriority.Background);
        readonly Canvas board=new Canvas(),body=new Canvas{Width=720,Height=450};
        readonly ControlTemplate template;
        readonly TextBlock status;
        readonly Button[] tabs=new Button[4];
        readonly Dictionary<StudyEntry,TextBlock> clocks=new Dictionary<StudyEntry,TextBlock>();
        internal readonly Border Root;
        internal int Active {get;private set;}
        internal TextBox NameBox,MinuteBox;
        internal Button AddTask,AddClock;
        TextBlock labText,progress,starText;
        ScrollViewer entries;
        Image portrait;
        string draft="",duration="30",file="";
        int lastDone;
        bool confirmAll;
        StudyEntry confirm;
        StudyState State {get{return fox.Book.Study;}}

        internal StudyWindow(Sprites art,Companion buddy,Rect area,int tab)
        {
            this.art=art;fox=buddy;
            Title="小冰的书桌与信箱 · 10.6.2 灵动原生版";
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;
            Topmost=true;AllowsTransparency=true;Background=Brushes.Transparent;
            WindowStartupLocation=WindowStartupLocation.Manual;
            double scale=Math.Min(1,Math.Min(Math.Max(1,area.Width-16)/W,Math.Max(1,area.Height-16)/H));
            Width=W*scale;Height=H*scale;
            Left=area.Left+(area.Width-Width)/2;Top=area.Top+(area.Height-Height)/2;
            Root=new Border{Width=W,Height=H,BorderThickness=new Thickness(1),BorderBrush=Paint("#B5CBDF"),
                Background=Paint("#F7FBFF"),CornerRadius=new CornerRadius(24),Padding=new Thickness(22,16,22,16),Child=board};
            TextBlock.SetFontFamily(Root,new FontFamily("Microsoft YaHei UI"));
            TextOptions.SetTextRenderingMode(Root,TextRenderingMode.Grayscale);
            Content=scale==1?(object)Root:new Viewbox{Child=Root,Stretch=Stretch.Uniform};
#if VERIFY
            Opacity=0;ShowActivated=false;
#endif
            template=(ControlTemplate)XamlReader.Parse(
                @"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>
                  <Border x:Name='Shell' Background='{TemplateBinding Background}' CornerRadius='10' BorderThickness='1.5' BorderBrush='Transparent'>
                    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                  </Border>
                  <ControlTemplate.Triggers>
                    <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Shell' Property='BorderBrush' Value='#6AA3CD'/></Trigger>
                    <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='Shell' Property='BorderBrush' Value='#C98826'/></Trigger>
                    <Trigger Property='IsPressed' Value='True'><Setter TargetName='Shell' Property='Opacity' Value='.72'/></Trigger>
                    <Trigger Property='IsEnabled' Value='False'><Setter TargetName='Shell' Property='Opacity' Value='.48'/></Trigger>
                  </ControlTemplate.Triggers>
                </ControlTemplate>");
            var grip=At(board,new Canvas{Width=667,Height=39,Background=Brushes.Transparent},0,0);
            Text(grip,"书桌与信箱",2,0,23,Ink,true);
            Text(grip,"小冰  10.6.2    /    陪伴中心",155,10,13,Soft);
            Text(grip,"相伴第 "+fox.Book.Days+" 天",540,10,13,Sea,true);
            grip.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){if(e.LeftButton==MouseButtonState.Pressed)DragMove();};
            var close=Btn(board,"×",685,0,35,34,Close);close.FontSize=19;close.ToolTip="关闭（Esc）";
            System.Windows.Automation.AutomationProperties.SetName(close,"关闭");
            string[] titles={"任务计时","来信与故事","周记与月卡","实验通知"};
            for(int i=0;i<4;i++)
            {
                int k=i;
                tabs[i]=Btn(board,titles[i],182*i,47,174,39,delegate{Page(k);});tabs[i].FontSize=14;
            }
            At(board,body,0,101);
            Box(board,0,562,720,1,0,Rule);
            status=Text(board,"",3,571,12,Soft);status.Width=715;status.TextTrimming=TextTrimming.CharacterEllipsis;
            PreviewKeyDown+=delegate(object sender,KeyEventArgs e)
            {
                if(e.Key!=Key.Escape)return;
                e.Handled=true;
                if(Active==0 && (confirm!=null || confirmAll)){confirm=null;confirmAll=false;Rows(false);Hint("已取消移除。");}
                else Close();
            };
            watch.Interval=TimeSpan.FromSeconds(1);
            watch.Tick+=delegate{Refresh();};
            IsVisibleChanged+=delegate{if(IsVisible){Refresh();watch.Start();}else watch.Stop();};
            Closed+=delegate{watch.Stop();};
            Page(tab);
        }
        static Brush Paint(string c)
        {
            var b=(SolidColorBrush)new BrushConverter().ConvertFromString(c);b.Freeze();return b;
        }
        static T At<T>(Canvas c,T child,double x,double y) where T:FrameworkElement
        {
            Canvas.SetLeft(child,x);Canvas.SetTop(child,y);c.Children.Add(child);return child;
        }
        static Border Box(Canvas c,double x,double y,double w,double h,double radius,string color)
        {
            return At(c,new Border{Width=w,Height=h,CornerRadius=new CornerRadius(radius),Background=Paint(color)},x,y);
        }
        static TextBlock Text(Canvas c,string value,double x,double y,double size=13,string color=Ink,bool bold=false,double width=0)
        {
            var t=At(c,new TextBlock{Text=value,FontSize=size,Foreground=Paint(color),
                FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal},x,y);
            if(width>0){t.Width=width;t.TextWrapping=TextWrapping.Wrap;t.LineHeight=Math.Round(size*1.62);}
            return t;
        }
        static Canvas Card(Canvas c,double x,double y,double w,double h,string color=White)
        {
            var inner=new Canvas{Width=w-2,Height=h-2};
            var b=Box(c,x,y,w,h,17,color);b.Child=inner;b.BorderThickness=new Thickness(1);
            b.BorderBrush=Paint(Rule);
            return inner;
        }
        Image Photo(Canvas c,Move move,double x,double y,double size)
        {
            var pic=At(c,new Image{Width=size,Height=size,Source=art[Animation.At(move,780)],Stretch=Stretch.Uniform},x,y);
            RenderOptions.SetBitmapScalingMode(pic,BitmapScalingMode.HighQuality);return pic;
        }
        Button Btn(Canvas c,string label,double x,double y,double w,double h,Action click,string bg=Pale,string fg=Blue)
        {
            var b=At(c,new Button{Content=label,Width=w,Height=h,Template=template,FontSize=13,
                Background=Paint(bg),Foreground=Paint(fg),FontWeight=FontWeights.SemiBold,Cursor=Cursors.Hand},x,y);
            b.Click+=delegate{click();};
            return b;
        }
        static TextBox Field(Canvas c,string name,string value,int max,double x,double y,double w)
        {
            var field=At(c,new TextBox{Text=value,MaxLength=max,Width=w,Height=37,Foreground=Paint(Ink),
                FontSize=14,Background=Brushes.White,BorderBrush=Paint("#A5C1D5"),VerticalContentAlignment=VerticalAlignment.Center,
                Padding=new Thickness(8,0,8,0)},x,y);
            System.Windows.Automation.AutomationProperties.SetName(field,name);
            return field;
        }
        static ScrollViewer Scroll(Canvas c,double x,double y,double w,double h)
        {
            return At(c,new ScrollViewer{Width=w,Height=h,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,CanContentScroll=false},x,y);
        }
        void Hint(string line,bool warning=false)
        {
            if(fox.SaveProblem && Active==0){warning=true;line="保存遇到问题。更改暂存于本次运行，请检查存档目录。";}
            status.Text=line;status.Foreground=Paint(warning?Rose:Soft);status.ToolTip=line;
        }
        internal void Page(int tab)
        {
            Active=Math.Max(0,Math.Min(3,tab));
            for(int i=0;i<tabs.Length;i++)
            {tabs[i].Background=Paint(i==Active?Blue:Pale);tabs[i].Foreground=Paint(i==Active?White:Blue);}
            body.Children.Clear();clocks.Clear();confirm=null;confirmAll=false;
            if(Active==0)Desk();
            else if(Active==3)Lab();
            else MailPage();
        }
        void Refresh()
        {
            if(Active==0)
            {
                if(State.Items.Count(i=>i.Done)!=lastDone){Rows(false);Hint("计时到了。收起窗口后，小冰也会提醒你。");}
                DateTime now=DateTime.UtcNow;
                foreach(var pair in clocks)pair.Value.Text=pair.Key.TimeLeft(now);
            }
            else if(Active==3)
            {
                if(wasActive!=fox.Signal.Active)Page(3);
                else labText.Text=fox.Signal.Status??"未启用";
            }
            else if(fox.Book.Bond.Paused!=wasPaused)Page(Active);
        }
        void Desk()
        {
            var left=Card(body,0,0,280,450);
            Box(left,14,14,250,87,13,"#E6F4F0");
            Text(left,"给今天攒一颗星",29,30,16,Sea,true);
            starText=Text(left,"",29,60,13,Sea);
            portrait=Photo(left,Move.Read,174,14,86);
            Text(left,"任务或实验名称",19,121,14,Ink,true);
            NameBox=Field(left,"任务或实验名称",draft,36,19,149,240);
            NameBox.TextChanged+=delegate{draft=NameBox.Text;};
            NameBox.KeyDown+=delegate(object o,KeyEventArgs e){if(e.Key==Key.Enter){e.Handled=true;Add(false);}};
            AddTask=Btn(left,"＋   加入待办",19,196,240,38,delegate{Add(false);},Blue,White);
            Box(left,19,256,240,1,0,Rule);
            Text(left,"也可以直接倒计时",19,272,14,Ink,true);
            MinuteBox=Field(left,"分钟数（1 至 1440）",duration,4,19,300,72);
            MinuteBox.TextChanged+=delegate{duration=MinuteBox.Text;};
            MinuteBox.KeyDown+=delegate(object o,KeyEventArgs e){if(e.Key==Key.Enter){e.Handled=true;Add(true);}};
            Text(left,"分钟",97,309,13,Soft);
            foreach(int n in new[]{5,25,60})
            {
                int v=n;double x=n==5?138:n==25?179:220;
                Btn(left,n.ToString(),x,301,39,35,delegate{MinuteBox.Text=v.ToString();});
            }
            AddClock=Btn(left,"启动计时",19,349,240,38,delegate{Add(true);},Sea,White);
            Text(left,"1 至 1440 分钟，可同时运行多个计时。",19,403,12,Soft);
            var right=Card(body,294,0,426,450);
            progress=Text(right,"",17,21,15,Ink,true);
            Btn(right,"清理已完成",311,14,95,33,delegate{
                if(!State.Items.Any(i=>i.Done)){Hint("还没有可以清理的记录。");return;}
                confirm=null;confirmAll=true;Rows(false);Hint("清理后保留星星和互动统计。按 Esc 可取消。");
            });
            Box(right,16,58,392,1,0,Rule);
            entries=Scroll(right,12,69,405,366);
            Rows(true);
            Hint("名称会随本机存档和备份保留。隐藏期间照常计时，回来后统一提醒。");
        }
        void Add(bool timer)
        {
            int minutes=0;
            if(StudyState.Clean(draft).Length==0){Hint("先写一个名字吧，例如「复核训练结果」。",true);NameBox.Focus();return;}
            if(timer && (!Int32.TryParse(duration,NumberStyles.None,CultureInfo.InvariantCulture,out minutes) || minutes<1 || minutes>1440))
            {Hint("请输入 1 至 1440 之间的整数分钟。",true);MinuteBox.Focus();MinuteBox.SelectAll();return;}
            if(!fox.AddStudy(draft,minutes,DateTime.UtcNow)){Hint("清单最多 48 项，清理几项已完成记录后再试。",true);return;}
            NameBox.Clear();NameBox.Focus();confirm=null;confirmAll=false;Rows(true);
            Hint(timer?"计时已启动。重启小冰后也会按截止时间继续。":"已加入待办。点「完成」，小冰会为你鼓掌。");
        }
        void Rows(bool top)
        {
            var rows=new StackPanel{Width=384,HorizontalAlignment=HorizontalAlignment.Left};
            double offset=entries.VerticalOffset;
            clocks.Clear();
            var all=State.Items;
            lastDone=all.Count(i=>i.Done);
            progress.Text="待办 "+all.Count(i=>!i.Done&&!i.Timer)+"    计时 "+all.Count(i=>!i.Done&&i.Timer)+"    完成 "+lastDone;
            starText.Text="★   已收集 "+State.Stars+" 颗";
            if(confirmAll)
            {
                var ask=new Canvas{Width=382,Height=62};
                Box(ask,0,0,382,54,12,Pink);
                Text(ask,"移除 "+lastDone+" 项完成记录？",12,17,13,Rose,true);
                Btn(ask,"取消",228,10,61,33,delegate{confirmAll=false;Rows(false);});
                Btn(ask,"确认",298,10,70,33,delegate{
                    all.RemoveAll(i=>i.Done);fox.Save();confirmAll=false;Rows(true);Hint("已清理完成记录，星星保留。");
                },Rose,White);
                rows.Children.Add(ask);top=true;
            }
            if(all.Count==0)
            {
                var empty=new Canvas{Width=382,Height=343};
                Photo(empty,Move.Code,121,34,140);
                Text(empty,"先从一件小事开始",111,183,18,Ink,true);
                Text(empty,"写下要做的事，或者让我守着实验计时。",64,220,13,Soft);
                Btn(empty,"了解实验完成通知",104,267,174,38,delegate{Page(3);});
                rows.Children.Add(empty);
            }
            foreach(var item in all.OrderBy(i=>i.Done))
            {
                StudyEntry row=item;
                var line=new Canvas{Width=382,Height=73};
                string paper=item.Done?"#F3F6F9":item.Timer?"#EAF7F4":"#EDF4FC";
                bool asking=confirm==row;
                Box(line,0,0,382,66,11,asking?Pink:paper);
                var name=Text(line,item.Name,13,8,14,item.Done?Soft:Ink,true);
                name.Width=224;name.TextTrimming=TextTrimming.CharacterEllipsis;
                name.ToolTip=item.Name;
                string sub=asking?(item.Timer&&!item.Done?"取消计时并移除？":"确认移除这一项？"):item.TimeLeft(DateTime.UtcNow);
                var desc=Text(line,sub,13,36,13,asking?Rose:item.Timer?Sea:Soft);
                if(item.Timer && !item.Done && !asking)
                {
                    clocks.Add(item,desc);
                    desc.FontFamily=new FontFamily("Consolas");desc.FontSize=15;
                    DateTime end=new DateTime(item.Due,DateTimeKind.Utc).ToLocalTime();
                    Text(line,end.ToString("MM.dd  HH:mm")+" 到时",99,34,12,Soft);
                }
                if(asking)Btn(line,"取消",240,16,60,34,delegate{confirm=null;Rows(false);});
                else if(!item.Done && !item.Timer)
                    Btn(line,"完成",240,16,60,34,delegate{
                        if(!fox.FinishStudy(row))return;
                        portrait.Source=art[Animation.At(Move.Applaud,760)];confirm=null;confirmAll=false;
                        Rows(false);Hint("★  收到一颗星！收起窗口，看看小冰为你鼓掌。");
                    },Sea,White);
                Btn(line,asking?"确认":"移除",309,16,61,34,delegate{
                    if(confirm==row)
                    {
                        fox.RemoveStudy(row);confirm=null;Rows(false);Hint("已移除这一项。");return;
                    }
                    confirmAll=false;confirm=row;Rows(false);Hint("按 Esc 可取消移除。");
                },asking?Rose:White,asking?White:Soft);
                rows.Children.Add(line);
            }
            entries.Content=rows;entries.ScrollToVerticalOffset(top?0:offset);
        }
        bool wasActive;
        void Lab()
        {
            var input=fox.Signal;wasActive=input.Active;
            if(wasActive)file=input.FileName;
            var c=Card(body,0,0,298,450);
            Box(c,15,15,266,87,14,wasActive?Mint:Pale);
            Text(c,"本机信号",30,29,17,Ink,true);
            labText=Text(c,input.Status??"未启用",30,60,12,Sea,true);
            Photo(c,Move.Code,202,16,80);
            Text(c,"1    选择专用通知文件",18,120,15,Ink,true);
            Text(c,"请先在本机固定磁盘新建一个空白 .txt 文件。关闭小冰后，授权自动失效。",18,151,13,Soft,false,260);
            var path=Text(c,file.Length>0?file:"尚未选择文件",18,208,12,file.Length>0?Blue:Soft);
            path.Width=259;path.TextTrimming=TextTrimming.CharacterEllipsis;path.ToolTip=path.Text;
            Btn(c,"选择 .txt 文件",18,237,260,36,delegate{
                var picker=new OpenFileDialog{Title="选择专用通知文件",Filter="本机文本文件 (*.txt)|*.txt",CheckFileExists=true,DereferenceLinks=false};
                if(picker.ShowDialog(this)==true){file=picker.FileName;Page(3);}
            }).IsEnabled=!wasActive;
            Text(c,"2    "+(wasActive?"正在等待下次写入":"启用本次通知"),18,296,15,Ink,true);
            Text(c,"只读取选定文件，限 64 字节。已有内容会跳过。停用后立即停止检查。",18,325,13,Soft,false,258);
            Btn(c,wasActive?"停用并忘记路径":"仅本次启用",18,390,260,39,delegate{
                if(input.Active){input.Disable();file="";Page(3);Hint("已停用，路径也已忘记。");}
                else if(!input.Enable(file))Hint("请选择本机普通 .txt 文件，大小不超过 64 字节。暂不支持网络盘或链接。",true);
                else {Page(3);Hint("本次运行已启用。等待下一次写入，隐藏期间仅在返回后提示。");}
            },wasActive?Rose:Sea,White).IsEnabled=file.Length!=0;
            var code=Card(body,312,0,408,450);
            Text(code,"让训练脚本报个平安",20,20,18,Ink,true);
            Text(code,"把下面的 Python 代码加在训练成功之后。用 UTF-8 覆盖写入文件，不要追加内容。",20,55,13,Soft,false,360);
            string sample=file.Length==0?@"C:\work\notify.txt":file;
            string python="from pathlib import Path\n\nnotice = Path('"+sample.Replace("\\","\\\\").Replace("'","\\'")+"')\nnotice.write_text('DONE', encoding='utf-8')";
            Box(code,18,119,370,139,12,"#193950");
            var source=At(code,new TextBox{Width=344,Height=113,Text=python,TextWrapping=TextWrapping.Wrap,IsReadOnly=true,
                FontFamily=new FontFamily("Consolas, Microsoft YaHei UI"),FontSize=13,Foreground=Paint("#E1F7FC"),Background=Brushes.Transparent,
                BorderThickness=new Thickness(0),VerticalScrollBarVisibility=ScrollBarVisibility.Auto},31,132);
            Btn(code,"复制代码",277,269,110,34,delegate{
                try{Clipboard.SetText(source.Text);Hint("示例已复制。请在训练脚本所在的本机使用。");}
                catch(Exception){source.Focus();source.SelectAll();Hint("剪贴板暂不可用。可按 Ctrl+C 复制选中代码。",true);}
            });
            Text(code,file.Length>0?"已填入选定路径":"示例路径，请替换",20,277,12,Soft);
            Text(code,"DONE",20,323,14,Sea,true);
            Text(code,"训练结束，小冰会鼓掌。",101,323,13,Ink);
            Text(code,"FAILED",20,354,14,Rose,true);
            Text(code,"实验未成功，提醒你检查日志。",101,354,13,Ink);
            Text(code,"只识别上面两个标记。若文件不在本机，请先使用自有流程在本机写出通知。",20,388,12,Soft,false,358);
            Hint("默认关闭。小冰不会执行命令、读取实验日志或保存文件路径，也不会连接服务器。");
        }
    }
}
