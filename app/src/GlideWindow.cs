using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Xiaobing
{
    internal sealed class GlideWindow:Window
    {
        const double W=696,H=571;
        static readonly string[] labels={"任务栏散步","边缘探头","爬墙滑落","窗口小憩","跨屏旅行","松手落地","智能避障"};
        static readonly string[] hints={
            "沿任务栏走一小段路","从屏幕侧边悄悄探出头","爬上屏幕侧边再滑下来",
            "坐在普通前台窗口上沿","去相邻的扩展屏打个招呼","拖动后落到底边，记住落点"
        };
        static readonly string[] details={
            "自动隐藏任务栏时，小冰会沿工作区底边走。",
            "小冰只会探出半张脸，点它就能叫回来。",
            "小冰会先抓稳屏幕侧边，再向上爬。",
            "先把普通窗口往下挪出一只小冰的高度。窗口移动时，小冰会回来。",
            "两块屏幕要有相接的工作区。自动跨屏时，记得把活动范围调大。",
            "关闭后，拖到哪里就停在哪里。试一试只演示弹跳，不会改变位置。",
            "自动选路时尽量避开鼠标和普通前台窗口。途中遇到鼠标，小冰会折返。"
        };
        static readonly string[] rangeNames={"120","320","640","不限"};
        static readonly Move[] icons={Move.Right,Move.Peep,Move.Climb,Move.Slow,Move.Wave,Move.Jump};
        readonly Companion buddy;
        readonly Border[] toggles=new Border[7],ranges=new Border[4];
        readonly TextBlock note;
        internal readonly Button[] Choices=new Button[6],Switches=new Button[7],Limits=new Button[4];
        internal readonly Border Root;
        internal int Selected=-1;
        static Brush Paint(string hex){return PlayArt.Ink(hex);}
        static TextBlock Text(string value,double size,string hex,bool strong=false)
        {
            return new TextBlock{Text=value,FontSize=size,Foreground=Paint(hex),
                FontWeight=strong?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center};
        }
        static Button Clickable(Border card,string label,Action action)
        {
            var button=new Button{Content=card,Cursor=Cursors.Hand,
                HorizontalContentAlignment=HorizontalAlignment.Stretch,VerticalContentAlignment=VerticalAlignment.Stretch};
            button.Template=new ControlTemplate(typeof(Button)){VisualTree=new FrameworkElementFactory(typeof(ContentPresenter))};
            AutomationProperties.SetName(button,label);
            var line=Paint("#4794BB");
            card.BorderThickness=new Thickness(1);card.BorderBrush=Brushes.Transparent;
            Action refresh=delegate{card.BorderBrush=button.IsMouseOver || button.IsKeyboardFocused?line:Brushes.Transparent;};
            button.MouseEnter+=delegate{refresh();};button.MouseLeave+=delegate{refresh();};
            button.GotKeyboardFocus+=delegate{refresh();};button.LostKeyboardFocus+=delegate{refresh();};
            button.Click+=delegate{action();};
            return button;
        }
        Button Switch(int i)
        {
            var mark=new Border{Width=16,Height=16,Background=Brushes.White,CornerRadius=new CornerRadius(10),Margin=new Thickness(2)};
            var track=toggles[i]=new Border{Width=40,Height=22,CornerRadius=new CornerRadius(11),Child=mark};
            var b=Switches[i]=Clickable(track,labels[i],delegate
            {
                buddy.Book.Glide.Toggle(i);
                Save();
            });
            b.HorizontalAlignment=HorizontalAlignment.Right;b.VerticalAlignment=VerticalAlignment.Center;
            b.ToolTip=details[i];
            return b;
        }
        void Save()
        {
            buddy.Save();Refresh();
        }
        void Refresh()
        {
            var settings=buddy.Book.Glide;
            for(int i=0;i<toggles.Length;i++)
            {
                bool on=settings.Enabled(i);
                toggles[i].Background=Paint(on?"#147F79":"#A4B4C4");
                ((Border)toggles[i].Child).HorizontalAlignment=on?HorizontalAlignment.Right:HorizontalAlignment.Left;
                AutomationProperties.SetName(Switches[i],labels[i]+(on?"已开启":"已关闭"));
            }
            for(int i=0;i<ranges.Length;i++)
            {
                bool chosen=i==settings.Range;
                ranges[i].Background=Paint(chosen?"#22639B":"#E5EFF8");
                ((TextBlock)ranges[i].Child).Foreground=chosen?Brushes.White:Paint("#224568");
                AutomationProperties.SetName(Limits[i],"自动移动上限 "+rangeNames[i]+(chosen?" 已选中":""));
            }
            note.Foreground=Paint(buddy.SaveProblem?"#AF4438":"#46647C");
            note.Text=buddy.SaveProblem?"这次设置还没存好，请在「贴心设置」里检查存档。":
                buddy.Book.Care.Locked?"位置已锁定。到「贴心设置」解锁后，就能试试漫游了。":
                !buddy.Book.Explore?"「自动探索」已关闭。你仍然可以点「试一试」，也可以单独使用松手落地。":
                buddy.Book.MutedInvites?"主动邀请已静音。仍可点「试一试」或使用松手落地。":
                "小冰只在白天有空时自动出发。关闭「自动探索」可暂停漫游，松手落地单独控制。";
        }
        Grid Header(Sprites art)
        {
            var bar=new Grid{Height=94,Margin=new Thickness(4,0,4,9),
                Background=new LinearGradientBrush(Color.FromRgb(25,65,110),Color.FromRgb(50,137,159),0)};
            bar.Clip=new RectangleGeometry(new Rect(0,0,650,94),16,16);
            var title=new StackPanel{VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(20,0,0,1)};
            title.Children.Add(Text("小冰的桌面漫游",22,"#FFFFFF",true));
            var sub=Text("打开喜欢的动作，或点「试一试」看一次演示。演示结束后回到原位。",12.5,"#EDF9FF");
            sub.Margin=new Thickness(0,7,0,0);title.Children.Add(sub);bar.Children.Add(title);
            var sky=new Canvas{IsHitTestVisible=false};
            sky.Children.Add(new Path{Data=Geometry.Parse("M419,24 C453,70 488,88 533,62 S601,46 651,77"),Stroke=Paint("#ACDFED"),
                StrokeThickness=1.6,StrokeDashArray=new DoubleCollection{2,4},StrokeDashCap=PenLineCap.Round});
            foreach(Point p in new[]{new Point(477,19),new Point(449,46),new Point(504,74),new Point(608,59)})
            {
                var star=new Path{Data=Geometry.Parse("M0,-6 Q1,-1 5,0 Q1,1 0,6 Q-1,1 -5,0 Q-1,-1 0,-6 Z"),
                    Fill=Paint("#FFDB8F"),RenderTransform=new TranslateTransform(p.X,p.Y)};
                sky.Children.Add(star);
            }
            bar.Children.Add(sky);
            bar.Children.Add(new Image{Source=art[new Frame(1,4)],Height=100,Width=96,Margin=new Thickness(0,-5,56,-5),HorizontalAlignment=HorizontalAlignment.Right});
            var x=Text("×",19,"#163B5B",true);x.HorizontalAlignment=HorizontalAlignment.Center;
            var close=Clickable(new Border{Width=29,Height=29,Background=Paint("#EAF7FB"),Child=x,CornerRadius=new CornerRadius(15)},"关闭漫游设置",Close);
            close.VerticalAlignment=VerticalAlignment.Top;close.HorizontalAlignment=HorizontalAlignment.Right;close.Margin=new Thickness(0,10,10,0);
            bar.Children.Add(close);
            bar.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e)
            {if(!e.Handled && Mouse.LeftButton==MouseButtonState.Pressed)DragMove();};
            return bar;
        }
        Border Card(Sprites art,int i)
        {
            var cell=new Grid();
            var frame=Animation.Get(icons[i]);
            var pic=art[frame.At(frame.Duration*2/5)];
            var badge=new Border{Width=60,Height=63,CornerRadius=new CornerRadius(16),Background=Paint(i%2==0?"#E8F5FC":"#E5F6F2"),
                HorizontalAlignment=HorizontalAlignment.Left,Child=new Image{Width=57,Height=61,Source=pic}};
            cell.Children.Add(badge);
            var labelsBlock=new StackPanel{Margin=new Thickness(72,0,0,1),VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Left};
            labelsBlock.Children.Add(Text(labels[i],15,"#133B5D",true));
            var sub=Text(hints[i],12,"#486880");sub.Margin=new Thickness(0,6,0,0);labelsBlock.Children.Add(sub);
            cell.Children.Add(labelsBlock);
            var right=new StackPanel{HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Center};
            var toggle=Switch(i);toggle.HorizontalAlignment=HorizontalAlignment.Center;
            right.Children.Add(toggle);
            var label=Text("试一试",12,"#1F5787",true);label.HorizontalAlignment=HorizontalAlignment.Center;
            var trial=Choices[i]=Clickable(new Border{Width=55,Height=25,Child=label,CornerRadius=new CornerRadius(9),
                Background=Paint("#EAF3FD")},"演示"+labels[i],delegate{Selected=i;Close();});
            trial.Margin=new Thickness(0,8,0,0);trial.ToolTip=details[i];
            right.Children.Add(trial);cell.Children.Add(right);
            return new Border{Child=cell,CornerRadius=new CornerRadius(15),Padding=new Thickness(10,6,10,6),Margin=new Thickness(4),
                Background=Brushes.White,BorderBrush=Paint("#D6E6F2"),BorderThickness=new Thickness(1)};
        }
        internal GlideWindow(Sprites art,Companion fox,Rect area)
        {
            buddy=fox;
            Title="桌面漫游 · 小冰 10.6.2 灵动原生版";
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;Topmost=true;
            Background=Brushes.Transparent;AllowsTransparency=true;WindowStartupLocation=WindowStartupLocation.Manual;
            double zoom=Math.Min(1,Math.Min((area.Width-16)/W,(area.Height-16)/H));
            Width=W*zoom;Height=H*zoom;Left=area.Left+(area.Width-Width)/2;Top=area.Top+(area.Height-Height)/2;
#if VERIFY
            Opacity=0;ShowActivated=false;
#endif
            var content=new StackPanel();
            Root=new Border{Width=W,Height=H,Background=Paint("#F5FAFF"),BorderThickness=new Thickness(1),BorderBrush=Paint("#BED5E8"),
                CornerRadius=new CornerRadius(22),Padding=new Thickness(18,18,18,12),Child=content};
            Root.SetValue(System.Windows.Documents.TextElement.FontFamilyProperty,new FontFamily("Microsoft YaHei UI"));
            TextOptions.SetTextRenderingMode(Root,TextRenderingMode.Grayscale);RenderOptions.SetBitmapScalingMode(Root,BitmapScalingMode.HighQuality);
            Content=zoom==1?(object)Root:new Viewbox{Child=Root};
            content.Children.Add(Header(art));
            var cards=new UniformGrid{Rows=3,Columns=2,Height=291};
            for(int i=0;i<6;i++)cards.Children.Add(Card(art,i));
            content.Children.Add(cards);
            var options=new Grid{Height=89};
            var left=new StackPanel{HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center};
            left.Children.Add(Text("自动移动范围",14,"#163D60",true));
            var scale=Text("每个方向最多移动的逻辑像素",12,"#506C86");scale.Margin=new Thickness(0,6,0,0);left.Children.Add(scale);
            options.Children.Add(left);
            var choices=new UniformGrid{Rows=1,Columns=4,Width=230,Height=33,HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(178,0,0,0)};
            for(int i=0;i<4;i++)
            {
                int k=i;
                var label=Text(rangeNames[k],13,"#295679",true);label.HorizontalAlignment=HorizontalAlignment.Center;
                ranges[k]=new Border{Child=label,CornerRadius=new CornerRadius(11),Margin=new Thickness(2,0,2,0)};
                var pick=Limits[k]=Clickable(ranges[k],rangeNames[k],delegate{buddy.Book.Glide.Range=k;Save();});
                choices.Children.Add(pick);
            }
            options.Children.Add(choices);
            var avoid=new StackPanel{HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Center,Width=179};
            var line=new Grid();line.Children.Add(Text("智能避障",14,"#163D60",true));line.Children.Add(Switch(6));avoid.Children.Add(line);
            var detail=Text("避开鼠标和普通前台窗口",12,"#506C86");detail.Margin=new Thickness(0,6,0,0);avoid.Children.Add(detail);
            options.Children.Add(avoid);
            content.Children.Add(new Border{Child=options,Margin=new Thickness(5,0,5,0),Padding=new Thickness(11,0,11,0)});
            note=Text("",12,"#46647C");note.HorizontalAlignment=HorizontalAlignment.Center;
            content.Children.Add(new Border{Child=note,Height=38,Background=Paint("#E8F2F9"),CornerRadius=new CornerRadius(11),Margin=new Thickness(4,0,4,0)});
            Refresh();
            PreviewKeyDown+=delegate(object sender,KeyEventArgs e)
            {if(e.Key==Key.Escape){e.Handled=true;Close();}};
        }
    }
}
