using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace Xiaobing
{
    // A self-contained tour. Only the host decides when to display it,
    // whether to persist the checkbox, and how to navigate after dismissal.
    internal sealed class ClassicWelcome : Window
    {
        const double W=702,H=426,Pad=14;
        readonly Sprites art;
        readonly Companion buddy;
        readonly Action<int> openPage;
        readonly Action<bool> remember;
        readonly DispatcherTimer pulse=new DispatcherTimer(DispatcherPriority.Background);
        readonly Stopwatch clock=new Stopwatch();
        readonly Canvas sheet=new Canvas {Width=W,Height=H,Background=Brushes.White};
        readonly Image portrait=new Image {Width=216,Height=234,Stretch=Stretch.Uniform};
        readonly TextBlock line;
        readonly CheckBox hideNext;
        readonly Button[] actions=new Button[5];
        readonly ControlTemplate buttonSkin;
        Move sample;
        int destination=-1;
        bool closing,completed;

        static Color ColorOf(string value){return (Color)ColorConverter.ConvertFromString("#"+value);}
        static Brush Ink(string value){var b=new SolidColorBrush(ColorOf(value));b.Freeze();return b;}
        static LinearGradientBrush Wash(string from,string to,double angle){
            var b=new LinearGradientBrush(ColorOf(from),ColorOf(to),angle);b.Freeze();return b;
        }
        static T At<T>(Canvas target,T child,double x,double y) where T:FrameworkElement {
            Canvas.SetLeft(child,x);Canvas.SetTop(child,y);target.Children.Add(child);return child;
        }
        static TextBlock Text(string value,double size,string color,bool bold=false){
            return new TextBlock {Text=value,FontSize=size,Foreground=Ink(color),
                FontWeight=bold?FontWeights.DemiBold:FontWeights.Normal};
        }
        static Image Vector(double w,double h,Action<DrawingContext> paint){
            var g=new DrawingGroup();
            using(var d=g.Open()){
                d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,w,h));paint(d);
            }
            g.Freeze();var src=new DrawingImage(g);src.Freeze();
            return new Image{Width=w,Height=h,Source=src,Stretch=Stretch.Fill,IsHitTestVisible=false};
        }
        static void Fill(DrawingContext d,string shape,Brush paint){
            d.DrawGeometry(paint,null,Geometry.Parse(shape));
        }
        static void Stroke(DrawingContext d,string shape,string color,double width){
            var pen=new Pen(Ink(color),width){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            d.DrawGeometry(null,pen,Geometry.Parse(shape));
        }
        static void Star(DrawingContext d,double x,double y,double r,Brush b){
            d.PushTransform(new MatrixTransform(r,0,0,r,x,y));
            Fill(d,"M0,-1 Q.14,-.14 .89,0 Q.14,.14 0,1 Q-.14,.14 -.89,0 Q-.14,-.14 0,-1Z",b);d.Pop();
        }
        static void Tree(DrawingContext d,double x,double y,double scale,string color){
            d.PushTransform(new MatrixTransform(scale,0,0,scale,x,y));
            Fill(d,"M-2,1 L-2,-11 Q-11,-10 -17,-12 Q-9,-21 -8,-28 L-13,-25 Q-7,-35 -6,-42 L-10,-40 L0,-65 L10,-40 L6,-42 Q7,-35 13,-25 L8,-28 Q9,-21 17,-12 Q10,-10 2,-11 L2,1Z",Ink(color));
            Fill(d,"M0,-65 L8,-46 L3,-50 L0,-47 L-1,-53 L-8,-46Z M-9,-33 L-2,-42 L3,-36 L7,-37 L11,-29 L3,-32 L-2,-31 L-3,-36Z",Ink("B7FFFFFF"));d.Pop();
        }
        static Image Scenery(){
            const double w=274;
            return Vector(w,H,d=>{
                d.PushClip(new RectangleGeometry(new Rect(0,0,w,H)));
                var sky=new LinearGradientBrush{StartPoint=new Point(.30,0),EndPoint=new Point(.66,.95)};
                sky.GradientStops.Add(new GradientStop(ColorOf("92CEF7"),0));
                sky.GradientStops.Add(new GradientStop(ColorOf("CAEDFF"),.46));
                sky.GradientStops.Add(new GradientStop(ColorOf("F7FDFF"),.82));
                sky.GradientStops.Add(new GradientStop(ColorOf("E0F4FF"),1));
                d.DrawRectangle(sky,null,new Rect(0,0,w,H));
                var halo=new RadialGradientBrush(ColorOf("ADFFFBEB"),ColorOf("00FFF7E9"));
                d.DrawEllipse(halo,null,new Point(197,95),124,125);
                Fill(d,"M-8,240 L38,187 L83,227 L130,196 L192,221 L239,172 L293,224 L293,354 L-8,354Z",Wash("A5D6F0","EFF9FE",92));
                Fill(d,"M-8,240 L38,187 L57,204 L43,199 L45,205 L37,200 L16,222Z M199,214 L239,172 L270,201 L243,187 L246,196 L233,190Z",Ink("D4FFFFFF"));
                Fill(d,"M-5,275 Q63,220 121,257 Q185,275 279,218 L279,328 L-5,360Z",Wash("A4CFEA","D9F3FF",90));
                Tree(d,4,294,1.38,"92C3DF");Tree(d,32,298,.93,"AFD8EB");Tree(d,58,297,.72,"BEDFEE");
                Tree(d,269,279,1.35,"92BEDD");Tree(d,241,291,.94,"AFD5EB");Tree(d,218,288,.73,"B1D9EE");
                Fill(d,"M-2,277 Q52,270 113,300 Q160,317 285,264 L285,453 L-2,453Z",Wash("FFFFFF","D9EFFC",86));
                Fill(d,"M-6,302 Q93,318 151,308 Q202,297 284,305 L284,338 Q146,306 -6,342Z",Ink("CAF7FDFF"));
                Fill(d,"M-2,382 Q64,348 154,375 Q225,395 280,372 L280,429 L-2,429Z",Wash("F9FEFF","E8F6FF",95));
                d.DrawEllipse(new RadialGradientBrush(ColorOf("634A89BD"),ColorOf("007AB3DF")),null,new Point(132,342),105,15);
                Star(d,37,119,7,Brushes.White);Star(d,228,62,8,Brushes.White);Star(d,246,80,3.7,Brushes.White);
                Star(d,247,152,6,Brushes.White);Star(d,45,167,3,Brushes.White);Star(d,31,359,4,Brushes.White);
                for(int i=0;i<15;i++){
                    double x=15+(i*103)%247,y=43+(i*61)%211;
                    if(x<61 || x>222)d.DrawEllipse(Ink("AAFFFFFF"),null,new Point(x,y),1.6,1.6);
                }
                for(int i=0;i<3;i++){
                    d.PushTransform(new TranslateTransform(89+35*i,411-15*i+(i%2)*13));
                    d.PushTransform(new RotateTransform(42));d.PushOpacity(.55-.1*i);
                    Brush b=Ink("99BCDDF4");
                    d.DrawEllipse(b,null,new Point(0,1),5.4,4.2);
                    for(int j=-1;j<=1;j++)d.DrawEllipse(b,null,new Point(j*5,-6+Math.Abs(j)*2),1.9,2.2);
                    d.Pop();d.Pop();d.Pop();
                }
                d.Pop();
            });
        }
        static Image GuideIcon(int index){
            return Vector(44,44,d=>{
                string fg=new[]{"2279C2","8A60C0","138980"}[index];
                d.DrawRoundedRectangle(Ink(new[]{"E2F2FF","F1EBFE","DFF6F1"}[index]),null,new Rect(0,0,44,44),15,15);
                if(index==0){
                    Fill(d,"M13,28 C13,24 18,19 22,19 C26,19 31,24 31,28 Q31,32 27,32 Q22,30 17,32 Q13,32 13,28Z",Ink(fg));
                    for(int i=0;i<4;i++)d.DrawEllipse(Ink(fg),null,new Point(12+i*6.7,i==0 || i==3?19:13.9),2.8,3.3);
                }else if(index==1){
                    Stroke(d,"M19,15 A3.6,3.6 0 1 1 24,18 Q22,19 22,21 L34,28 Q36,30 33,30 L11,30 Q8,30 10,28 L22,21",fg,2.3);
                }else{
                    for(int i=0;i<4;i++)d.DrawRoundedRectangle(Ink(i==3?"65BDB0":fg),null,new Rect(11+(i%2)*12,11+(i/2)*12,9.5,9.5),3.4,3.4);
                }
            });
        }

        const string ButtonStyle=@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
            <Border Name='part' Background='{TemplateBinding Background}' CornerRadius='13' BorderThickness='1.5' BorderBrush='Transparent'>
              <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='part' Property='Background' Value='{Binding BorderBrush, RelativeSource={RelativeSource TemplatedParent}}'/></Trigger>
              <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='part' Property='BorderBrush' Value='#70B8EE'/></Trigger>
              <Trigger Property='IsPressed' Value='True'><Setter TargetName='part' Property='Opacity' Value='.73'/></Trigger>
            </ControlTemplate.Triggers></ControlTemplate>";
        const string CheckStyle=@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='CheckBox'>
            <StackPanel Orientation='Horizontal' Background='Transparent'>
              <Border Name='box' BorderBrush='#8BAFC8' BorderThickness='1' Background='White' Width='17' Height='17' CornerRadius='5'>
                <Path Name='tick' Data='M2,7.4 L6,11 L13,4' Stroke='White' StrokeLineJoin='Round' StrokeStartLineCap='Round' StrokeEndLineCap='Round' StrokeThickness='2' Visibility='Collapsed'/>
              </Border>
              <ContentPresenter Margin='8,0,0,0' VerticalAlignment='Center'/>
            </StackPanel><ControlTemplate.Triggers>
              <Trigger Property='IsChecked' Value='True'><Setter TargetName='box' Property='Background' Value='#2480C4'/><Setter TargetName='box' Property='BorderBrush' Value='#2480C4'/><Setter TargetName='tick' Property='Visibility' Value='Visible'/></Trigger>
              <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='box' Property='BorderBrush' Value='#163E68'/></Trigger>
              <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='Opacity' Value='.78'/></Trigger>
            </ControlTemplate.Triggers></ControlTemplate>";

        Button ButtonAt(string title,object content,double x,double y,double w,double h,Brush fill,Brush hover,Action perform){
            var b=new Button{Width=w,Height=h,Template=buttonSkin,Content=content,Cursor=Cursors.Hand,
                Background=fill,BorderBrush=hover,FocusVisualStyle=null};
            AutomationProperties.SetName(b,title);
            b.Click+=delegate {perform();};return At(sheet,b,x,y);
        }
        Button Row(int i,string title,string description,Action click){
            var c=new Canvas{Width=352,Height=54,Background=Brushes.Transparent};
            At(c,GuideIcon(i),2,5);At(c,Text(title,16,"193D60",true),61,2);
            At(c,Text(description,13,"58748F"),61,29);
            At(c,Vector(24,24,d=>{
                if(i==0){
                    d.DrawEllipse(Ink("E6F4FF"),null,new Point(12,12),11,11);
                    Fill(d,"M10,7 L17,12 L10,17Z",Ink("287FBF"));
                }else Stroke(d,"M9,6 L15,12 L9,18","77A1BE",2);
            }),326,15);
            return ButtonAt(title,c,296,113+i*70,376,64,Brushes.Transparent,Ink("F2F8FD"),click);
        }
        internal ClassicWelcome(Sprites art,Companion buddy,Action<int> openPage,Action<bool> remember,bool rememberInitially=true){
            this.art=art;this.buddy=buddy;this.openPage=openPage;this.remember=remember;
            Title="小冰 · 新手引导";ShowInTaskbar=false;ShowActivated=false;WindowStyle=WindowStyle.None;
            ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;Background=Brushes.Transparent;
            WindowStartupLocation=WindowStartupLocation.CenterScreen;Topmost=true;
            FontFamily=new FontFamily("Microsoft YaHei UI, Microsoft YaHei");UseLayoutRounding=true;
            var work=SystemParameters.WorkArea;
            double factor=Math.Min(1,Math.Min(work.Width*.94/(W+2*Pad),work.Height*.94/(H+2*Pad)));
            Width=(W+2*Pad)*factor;Height=(H+2*Pad)*factor;
            buttonSkin=(ControlTemplate)XamlReader.Parse(ButtonStyle);
            sheet.Clip=new RectangleGeometry(new Rect(0,0,W,H),26,26);
            TextOptions.SetTextFormattingMode(sheet,TextFormattingMode.Display);
            var shell=new Grid{Width=W+2*Pad,Height=H+2*Pad};
            shell.Children.Add(new Border{Width=W,Height=H,CornerRadius=new CornerRadius(26),Background=Brushes.White,
                Effect=new DropShadowEffect{BlurRadius=15,ShadowDepth=3,Direction=270,Color=ColorOf("215173"),Opacity=.21}});
            shell.Children.Add(sheet);Content=new Viewbox{Child=shell};
            At(sheet,Scenery(),0,0);
            At(sheet,Vector(23,23,d=>{
                for(int i=0;i<6;i++){
                    d.PushTransform(new RotateTransform(i*60,11.5,11.5));
                    Stroke(d,"M11.5,11.5 L11.5,1.8 M8.7,4.5 L11.5,7.1 L14.3,4.5","215C8F",1.65);d.Pop();
                }
            }),23,21);
            At(sheet,Text("新手引导",14,"20567E",true),53,22);
            line=Text("试着摸摸我的头吧",15,"24597F",true);
            line.HorizontalAlignment=HorizontalAlignment.Center;line.VerticalAlignment=VerticalAlignment.Center;
            At(sheet,new Border{Width=176,Height=42,CornerRadius=new CornerRadius(21),Background=Ink("F5FFFFFF"),Child=line},49,69);
            At(sheet,Vector(22,11,d=>Fill(d,"M0,0 Q7,4 8,10 Q15,8 22,0Z",Ink("F5FFFFFF"))),122,110);
            portrait.Source=art.DawnLook(new Frame(0,0),buddy,false);
            portrait.Cursor=Cursors.Hand;RenderOptions.SetBitmapScalingMode(portrait,BitmapScalingMode.HighQuality);
            AutomationProperties.SetName(portrait,"轻点小冰的头或尾巴，预览互动");
            portrait.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs a){
                Point p=a.GetPosition(portrait);a.Handled=true;Preview(p.X>145 && p.Y>125?Move.Tail:Move.Rub);
            };
            At(sheet,portrait,29,122);
            At(sheet,Text("你好，我是小冰",28,"153A60",true),308,26);
            At(sheet,Vector(36,34,d=>{
                Star(d,15,18,11,Ink("5AB5EA"));Star(d,27,8,5.5,Ink("8BD7F8"));
            }),510,29);
            At(sheet,Text("在桌面上右键点我，就能打开「小冰」菜单。",14,"476583"),309,75);
            actions[0]=Row(0,"陪我玩一会儿","点点我的脑袋，或逗一逗尾巴。",()=>Preview(Move.Rub));
            actions[1]=Row(1,"打开试衣间","在「衣橱」里试穿套装，搭配小配饰。",()=>Finish(7));
            actions[2]=Row(2,"打开小冰菜单","从左侧去庭院、小窝，或翻翻日记。",()=>Finish(0));
            At(sheet,new Border{Width=351,Height=1,Background=Ink("E2EEF6")},309,333);
            hideNext=At(sheet,new CheckBox{Template=(ControlTemplate)XamlReader.Parse(CheckStyle),Content="不再自动显示",
                IsChecked=rememberInitially,FontSize=14,Foreground=Ink("294C6D"),Cursor=Cursors.Hand,Height=25},309,351);
            At(sheet,Text("可从菜单底部的「新手引导」重看。",12,"607B94"),309,380);
            actions[3]=ButtonAt("结束引导",Text("知道啦",16,"FFFFFF",true),553,354,109,43,Wash("298ACD","1D71C5",26),Ink("1261AF"),()=>Finish(-1));
            actions[3].IsDefault=true;
            actions[4]=ButtonAt("关闭引导",Vector(18,18,d=>Stroke(d,"M4,4 L14,14 M14,4 L4,14","53728C",1.8)),
                650,17,33,33,Ink("EEF6FB"),Ink("DFEEF8"),()=>Finish(-1));
            actions[4].ToolTip="关闭引导 (Esc)";
            PreviewKeyDown+=delegate(object sender,KeyEventArgs a){
                if(a.Key==Key.Escape){a.Handled=true;Finish(-1);}
            };
            sheet.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs a){
                if(a.GetPosition(sheet).Y<60 && a.LeftButton==MouseButtonState.Pressed && IsVisible)DragMove();
            };
            pulse.Tick+=Tick;
        }
        void Preview(Move which){
            if(closing)return;
            sample=which;
            pulse.Stop();
            pulse.Interval=TimeSpan.FromMilliseconds(buddy.Book.Seven.Motion?40:1900);
            line.Text=which==Move.Tail?"尾巴有点痒呀！":"好舒服，再摸一下～";
            clock.Restart();ShowFrame(0);
            if(IsVisible)pulse.Start();
        }
        void ShowFrame(long t){
            var clip=Animation.Get(sample);
            bool end=t>=(buddy.Book.Seven.Motion?clip.Duration:1800);
            Frame frame=end?new Frame(0,0):clip.At(buddy.Book.Seven.Motion?Math.Min(t+105,clip.Duration-1):sample==Move.Tail?1380:480);
            portrait.Source=art.DawnLook(frame,buddy,false);
            if(end){
                pulse.Stop();clock.Reset();
                line.Text=sample==Move.Rub?"再点点我的尾巴？":"也可以摸摸头哦";
            }
        }
        void Tick(object sender,EventArgs e){ShowFrame(clock.ElapsedMilliseconds);}
        void Finish(int page){
            if(closing)return;
            closing=true;destination=page;Close();
        }
        protected override void OnClosed(EventArgs e){
            if(completed)return;
            closing=completed=true;
            pulse.Stop();pulse.Tick-=Tick;clock.Stop();
            bool skip=hideNext.IsChecked==true;
            base.OnClosed(e);
            if(remember!=null)remember(skip);
            if(destination>=0 && openPage!=null)openPage(destination);
        }
#if VERIFY
        internal Canvas WelcomeSheet{get{return sheet;}}
        internal CheckBox WelcomeSkip{get{return hideNext;}}
        internal Button[] WelcomeButtons{get{return actions;}}
        internal void SampleWelcome(Move kind,long elapsed){Preview(kind);ShowFrame(elapsed);}
#endif
    }
}
