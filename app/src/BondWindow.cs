using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Markup;
using System.Windows.Threading;
using System.Windows.Controls.Primitives;

namespace Xiaobing
{
    internal sealed class BondWindow : Window
    {
        internal readonly Border Root;
        internal readonly Button Pause,Erase;
        internal readonly Button[] Tabs=new Button[3];
        internal int Active {get;private set;}
        readonly Companion fox;
        readonly Sprites art;
        readonly Canvas board=new Canvas(), page=new Canvas();
        readonly Canvas banner=new Canvas();
        readonly TextBlock note,header;
        readonly Button cancel;
        readonly ControlTemplate buttonTemplate;
        readonly DispatcherTimer pulse=new DispatcherTimer(DispatcherPriority.Background);
        BondState B {get{return fox.Book.Bond;}}
        bool confirm;
        string fingerprint="";
        static readonly string[] hues={"#B9536E","#BF7530","#18826F","#326EB5","#7B62B6","#A14E7F"};
        static readonly string[] tiles={"#FCEEF4","#FFF3DF","#E4F6ED","#E7F2FF","#F1EDFD","#FBEAF3"};
        static readonly string[] labels={"亲密度","愉悦度","饱腹感","精力值","好奇心","依恋感"};
        static readonly string[] guides={"沿用全部亲密度","轻抚或玩耍","吃一份点心","打个盹，恢复精力","试试新玩具","多来摸摸我"};
        static readonly Frame[] icons={new Frame(18,4),new Frame(38,4),new Frame(54,1),new Frame(51,5),new Frame(52,3),new Frame(44,3)};
        static readonly Frame[] firsts={new Frame(3,2),new Frame(11,2),new Frame(12,1),new Frame(36,2),
            new Frame(33,2),new Frame(50,4),new Frame(46,3),new Frame(45,4),new Frame(17,4)};
        static readonly string[] events={"常来找我","专心作伴","小冰打盹"};
        static Brush Paint(string s)
        {
            var b=(Brush)new BrushConverter().ConvertFromString(s);b.Freeze();return b;
        }
        static T At<T>(Canvas c,T child,double x,double y) where T:FrameworkElement
        {
            Canvas.SetLeft(child,x);Canvas.SetTop(child,y);c.Children.Add(child);return child;
        }
        static Border Plate(Canvas c,double x,double y,double w,double h,double radius,Brush background)
        {
            return At(c,new Border{Width=w,Height=h,CornerRadius=new CornerRadius(radius),Background=background},x,y);
        }
        static TextBlock Line(Canvas c,string words,double x,double y,double font,string color,bool bold=false)
        {
            return At(c,new TextBlock{Text=words,FontSize=font,Foreground=Paint(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal},x,y);
        }
        void Photo(Canvas c,Frame pose,double x,double y,double w,double h)
        {
            var sprite=At(c,new Image{Width=w,Height=h,Source=art[pose],Stretch=Stretch.Uniform},x,y);
            RenderOptions.SetBitmapScalingMode(sprite,BitmapScalingMode.HighQuality);
        }
        Button Link(Canvas c,string text,int x,int y,int w,int h,Action onClick)
        {
            var btn=At(c,new Button{Content=text,Width=w,Height=h,Template=buttonTemplate,
                Background=Paint("#E8F1FA"),Foreground=Paint("#244E73"),FontWeight=FontWeights.SemiBold,
                Cursor=Cursors.Hand,FontSize=13},x,y);
            btn.Click+=delegate {onClick();};return btn;
        }
        internal BondWindow(Sprites sprites,Companion buddy,Rect work)
        {
            fox=buddy;art=sprites;Title="小冰的心事 · 10.6.2 灵动原生版";
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;
            Topmost=true;AllowsTransparency=true;Background=Brushes.Transparent;WindowStartupLocation=WindowStartupLocation.Manual;
            double scale=Math.Min(1,Math.Min((work.Width-18)/704,(work.Height-18)/564));
            Width=704*scale;Height=564*scale;
            Left=work.Left+(work.Width-Width)/2;Top=work.Top+(work.Height-Height)/2;
            Root=new Border{Width=704,Height=564,BorderThickness=new Thickness(1),BorderBrush=Paint("#B7D0E4"),
                Background=Paint("#FBFDFF"),CornerRadius=new CornerRadius(24),Padding=new Thickness(22,16,22,16),Child=board};
            TextBlock.SetFontFamily(Root,new FontFamily("Microsoft YaHei UI"));
            TextOptions.SetTextRenderingMode(Root,TextRenderingMode.Grayscale);
            Content=scale==1?(object)Root:new Viewbox{Child=Root,Stretch=Stretch.Uniform};
#if VERIFY
            Opacity=0;ShowActivated=false;
#endif
            buttonTemplate=(ControlTemplate)XamlReader.Parse(
                @"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>
                  <Border x:Name='Shell' Background='{TemplateBinding Background}' CornerRadius='11' BorderThickness='1.5' BorderBrush='Transparent'>
                    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                  </Border>
                  <ControlTemplate.Triggers>
                    <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Shell' Property='BorderBrush' Value='#5BA7DD'/></Trigger>
                    <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='Shell' Property='BorderBrush' Value='#F0A549'/></Trigger>
                    <Trigger Property='IsPressed' Value='True'><Setter TargetName='Shell' Property='Opacity' Value='.7'/></Trigger>
                  </ControlTemplate.Triggers>
                </ControlTemplate>");
            var head=At(board,new Canvas{Width=615,Height=42,Background=Brushes.Transparent},0,0);
            Line(head,"小冰的心事",1,2,21,"#173A5C",true);
            header=Line(head,"",124,11,12,"#506F8C");
            head.MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e)
            {if(e.LeftButton==MouseButtonState.Pressed)DragMove();};
            var exit=Link(board,"×",625,0,32,32,Close);exit.FontSize=19;exit.ToolTip="收起（Esc）";
            System.Windows.Automation.AutomationProperties.SetName(exit,"关闭");
            banner.Width=658;banner.Height=130;banner.Clip=new RectangleGeometry(new Rect(0,0,658,130),17,17);
            At(board,banner,0,44);
            for(int i=0;i<3;i++)
            {
                int k=i;
                Tabs[i]=Link(board,new[]{"此刻的我","相伴习惯","第一次"}[i],222*i,186,214,36,delegate {Page(k);});
            }
            At(board,page,0,236);
            Plate(board,0,474,658,1,0,Paint("#DCE8F3"));
            note=Line(board,"",2,488,12,"#476780");note.TextWrapping=TextWrapping.Wrap;note.Width=426;note.LineHeight=19;
            Pause=Link(board,"暂停记录",448,488,98,35,Toggle);
            cancel=Link(board,"取消",448,488,98,35,delegate {Page(Active);});
            Erase=Link(board,"清除记忆",558,488,100,35,Clear);
            PreviewKeyDown+=delegate(object sender,KeyEventArgs e)
            {
                if(e.Key!=Key.Escape)return;
                e.Handled=true;
                if(confirm)Page(Active);else Close();
            };
            pulse.Interval=TimeSpan.FromSeconds(2);
            pulse.Tick+=delegate {Refresh(false);};
            IsVisibleChanged+=delegate {if(IsVisible){Refresh(false);pulse.Start();}else pulse.Stop();};
            Closed+=delegate {pulse.Stop();};
            Page(0);
        }
        internal void Page(int n)
        {
            Active=n;
            for(int i=0;i<3;i++)
            {
                Tabs[i].Background=Paint(i==n?"#265782":"#EAF2FA");
                Tabs[i].Foreground=i==n?Brushes.White:Paint("#345875");
            }
            confirm=false;cancel.Visibility=Visibility.Collapsed;Pause.Visibility=Visibility.Visible;
            Pause.Content=B.Paused?"继续记录":"暂停记录";
            Erase.Content="清除记忆";Erase.Background=Paint("#FCECF0");Erase.Foreground=Paint("#A13D56");
            note.Foreground=Paint("#476780");
            note.Text=B.Paused?"专属记忆已暂停，原有日记和亲密度仍会更新。":
                "专属记忆只留在本机，保留统计和日期，不保存聊天原文。\n暂停后停止更新这里的记忆，原有日记和亲密度照常记录。";
            Refresh(true);
        }
        void Toggle()
        {
            bool ok=fox.ChangeBond(!B.Paused,false);Page(Active);
            if(!ok)Error();
        }
        void Clear()
        {
            if(!confirm)
            {
                confirm=true;cancel.Visibility=Visibility.Visible;Pause.Visibility=Visibility.Collapsed;
                note.Foreground=Paint("#9B3D4D");note.Text="清除当前专属记忆和情感状态，并暂停新记录？\n亲密度、日记、家园、收藏和已有备份会保留。";
                Erase.Content="确认清除";Erase.Background=Paint("#AD4158");Erase.Foreground=Brushes.White;
                cancel.Focus();return;
            }
            bool ok=fox.ChangeBond(true,true);Page(Active);
            if(ok)note.Text="专属记忆已清除并暂停。继续记录后会从新的互动开始。";
            else Error();
        }
        void Error(){note.Foreground=Paint("#A13D56");note.Text="保存失败，请检查存档文件夹。刚才的更改已撤销。";}
        void Refresh(bool force)
        {
            string key=fox.Book.Points+"|"+B.LastSeen+"|"+fox.Book.Through+"|"+fox.LifeFeeling+"|"+fox.Season+"|"+fox.Night+"|"+
                B.Joy+"|"+B.Fullness+"|"+B.Energy+"|"+B.Curiosity+"|"+B.Attachment;
            if(!force && key==fingerprint)return;
            fingerprint=key;
            header.Text="相伴第 "+fox.Book.Days+" 天    ·    "+(B.Paused?"专属记忆已暂停":"10.6.2  灵动原生版");
            banner.Children.Clear();page.Children.Clear();
            var sky=At(banner,new Image{Source=fox.Night?art.Aurora:art.Grounds[fox.Season],Width=658,Height=130,Stretch=Stretch.UniformToFill},0,0);
            RenderOptions.SetBitmapScalingMode(sky,BitmapScalingMode.HighQuality);
            var haze=new LinearGradientBrush{StartPoint=new Point(0,0),EndPoint=new Point(1,0)};
            haze.GradientStops.Add(new GradientStop(Color.FromArgb(255,20,48,85),0));
            haze.GradientStops.Add(new GradientStop(Color.FromArgb(222,37,80,116),.55));
            haze.GradientStops.Add(new GradientStop(Color.FromArgb(30,50,88,115),.82));
            Plate(banner,0,0,658,130,0,haze);
            string kind=B.Kind<0?"慢慢长大":B.Kind>=0?BondState.Kinds[B.Kind]+"型":"";
            string quote=fox.BondThought;
            Line(banner,fox.LifeFeeling+"    /    "+kind+"    /    "+fox.Book.Title,21,18,13,"#B9EEE8",true);
            Line(banner,string.IsNullOrEmpty(quote)?fox.Thought:quote+"。",20,46,20,"#FFFFFF",true);
            string hint=Active==0?"离开几天也没关系，我会好好等你回来。":Active==1?
                "只从我们一起玩的时刻，慢慢认识你的习惯。":"第一次发生的小事，也值得好好收藏。";
            Line(banner,hint,21,91,13,"#E0EEFF");
            var ellipse=new System.Windows.Shapes.Ellipse{Width=124,Height=11,Fill=Paint("#67243A58")};
            At(banner,ellipse,478,113);
            Frame pose=fox.Asleep?new Frame(51,5):Active==2?new Frame(50,5):
                B.Kind<0?new Frame(3,2):new[]{new Frame(44,3),new Frame(52,3),new Frame(53,2),new Frame(49,4)}[B.Kind];
            Photo(banner,pose,464,-4,150,130);
            if(Active==0)State();
            if(Active==1)HabitsPage();
            if(Active==2)FirstPage();
        }
        void State()
        {
            int[] values={fox.Book.Points,B.Joy,B.Fullness,B.Energy,B.Curiosity,B.Attachment};
            int unlocked=fox.Book.Unlocked;
            int target=unlocked>=Diary.Gates.Length?Diary.Gates[Diary.Gates.Length-1]:Diary.Gates[unlocked];
            for(int i=0;i<6;i++)
            {
                int x=222*(i%3),y=116*(i/3);
                Plate(page,x,y,214,106,14,Paint(tiles[i]));
                Photo(page,icons[i],x+9,y+8,55,53);
                Line(page,labels[i],x+70,y+22,13,"#27425B",true);
                var value=Line(page,values[i].ToString(),x+118,y+12,23,hues[i],true);
                value.Width=80;value.TextAlignment=TextAlignment.Right;
                Plate(page,x+15,y+61,184,6,3,Paint("#1D425A76"));
                Plate(page,x+15,y+61,184*Math.Min(1,values[i]/(i==0?(double)target:100)),6,3,Paint(hues[i]));
                string guide=i==0?(unlocked==Diary.Gates.Length?"成长奖励已全部解锁":"下一份奖励在 "+target+" 点"):guides[i]+"  +";
                Line(page,guide,x+15,y+76,12,"#416078");
            }
        }
        void HabitsPage()
        {
            Plate(page,0,0,298,222,14,Paint("#EAF2FC"));
            Line(page,"最近的偏好",16,13,15,"#214665",true);
            string[] name={"最常摸","最常喂","性格倾向"};
            string[] data={B.Zone<0?"还在观察":BondState.Zones[B.Zone]+"  ·  "+B.Touch[B.Zone]+" 次",
                B.Favorite<0?"还在观察":Habits.Snacks[B.Favorite]+"  ·  "+B.Treats[B.Favorite]+" 份",
                B.Kind<0?"还在成长":BondState.Kinds[B.Kind]};
            for(int i=0;i<3;i++)
            {
                int top=50+35*i;
                Line(page,name[i],17,top,13,"#506A84");
                Line(page,data[i],109,top,14,"#234B72",true);
            }
            Line(page,B.Kind<0?"多互动几次，就能看出倾向。":BondState.Styles[B.Kind],17,162,12,"#27625E");
            Line(page,"两次以上且次数领先，才会记下偏好。",17,188,12,"#506A84");
            Plate(page,308,0,350,222,14,Paint("#E6F5F1"));
            Line(page,"一天的习惯",324,13,15,"#195D55",true);
            for(int k=0;k<6;k++)Line(page,Companion.Hours[k],402+k*40,45,11,"#446D6D");
            for(int i=0;i<3;i++)
            {
                int y=67+35*i;
                Line(page,events[i],324,y+4,12,"#446D6D");
                for(int k=0;k<6;k++)
                {
                    int n=B.Votes[6*i+k];
                    bool best=k==B.Period(i);
                    Plate(page,397+40*k,y,34,26,7,Paint(best?"#277D73":n==0?"#F9FEFD":"#BDE6DC"));
                    var value=Line(page,n==0?"·":n>99?"99+":n.ToString(),397+40*k,y+4,12,best?"#FFFFFF":"#315A5B",best);
                    value.Width=34;value.TextAlignment=TextAlignment.Center;
                    value.ToolTip=events[i]+" · "+Companion.Hours[k]+" · "+n+" 天";
                }
            }
            Line(page,"每个时段每天计一次，深色标出常见时段。",324,181,12,"#406C67");
            Line(page,"打盹只统计小冰睡觉的时间。",324,199,11,"#406C67");
        }
        void FirstPage()
        {
            for(int i=0;i<B.First.Length;i++)
            {
                int x=i%3*222,y=i/3*77;
                bool done=B.First[i]!=null;
                var card=Plate(page,x,y,214,69,13,Paint(done?tiles[i%6]:"#EEF3F8"));
                card.ToolTip=done?BondState.Lines[i]:"还没有留下日期。";
                Photo(page,firsts[i],x+10,y+5,53,56);
                page.Children[page.Children.Count-1].Opacity=done?1:.42;
                Line(page,BondState.Moments[i],x+69,y+12,13,done?"#214967":"#6C8499",true);
                Line(page,done?B.First[i]:"等你写下",x+69,y+38,12,done?"#39586E":"#6D8599");
                for(int c=page.Children.Count-3;c<page.Children.Count;c++)page.Children[c].IsHitTestVisible=false;
            }
        }
    }
}
