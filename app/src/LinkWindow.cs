using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Shapes;


namespace Xiaobing
{
    internal sealed partial class LinkWindow:Window
    {
        readonly Desktop host;
        readonly Sprites art;
        readonly Companion fox;
        internal int Next=-1;
        internal readonly Canvas Root;
        internal readonly Canvas Body=new Canvas{Width=696,Height=390};
        readonly Button[] tabs=new Button[10];
        readonly TextBlock hint=Text("",12,"#54738E");
        readonly TextBlock monitor=Text("",13,"#255873",true);
        readonly DispatcherTimer sample=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(1800)};
        TimeSpan lastCPU;
        long lastTime;
        int active;
        const string dark="#173B60",sub="#506982",navy="#214D77",teal="#135C5B";
        static SolidColorBrush Ink(string name)
        {
            var b=new SolidColorBrush((Color)ColorConverter.ConvertFromString(name));b.Freeze();return b;
        }
        static T At<T>(Canvas canvas,T e,double x,double y) where T:UIElement
        {Canvas.SetLeft(e,x);Canvas.SetTop(e,y);canvas.Children.Add(e);return e;}
        static TextBlock Text(string text,double size=14,string color=dark,bool bold=false)
        {
            return new TextBlock{Text=text,Foreground=Ink(color),FontSize=size,FontWeight=bold?FontWeights.Bold:FontWeights.Normal};
        }
        static Border Card(Canvas plane,double x,double y,double w,double h,string background)
        {
            return At(plane,new Border{Background=Ink(background),Width=w,Height=h,CornerRadius=new CornerRadius(18)},x,y);
        }
        static Button Btn(Canvas parent,object label,double x,double y,double w,double h,Action action,string fill="#E4F0FB",string ink=dark)
        {
            var b=At(parent,new Button{Content=label,Width=w,Height=h,Margin=new Thickness(),Padding=new Thickness(),
                Background=Ink(fill),Foreground=Ink(ink)},x,y);b.Click+=delegate{action();};return b;
        }
        Image Pic(int row,int col,double size)
        {return new Image{Source=art[new Frame(row,col)],Width=size,Height=size,Stretch=Stretch.Uniform};}
        void Leave(int next){Next=next;Close();}
        internal LinkWindow(Desktop desktop,Sprites sprites,Companion pet,Rect area,bool wheel,Point mouse)
        {
            host=desktop;art=sprites;fox=pet;Title="小冰 10.6.2 · 陪伴中心";
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;Topmost=true;
            AllowsTransparency=true;Background=Brushes.Transparent;WindowStartupLocation=WindowStartupLocation.Manual;
            FontFamily=new FontFamily("Microsoft YaHei UI");FontSize=13;
            var theme=Sprites.MakePanel("Soul.xaml");
            Root=new Canvas{Width=wheel?376:742,Height=wheel?376:552};
            Root.Resources.MergedDictionaries.Add(theme.Resources);
            TextOptions.SetTextRenderingMode(Root,TextRenderingMode.Grayscale);
            double zoom=Math.Min(1,Math.Min(area.Width/Root.Width,area.Height/Root.Height));
            Width=Root.Width*zoom;Height=Root.Height*zoom;
            Left=Desktop.Clamp((wheel?mouse.X:area.X+area.Width/2)-Width/2,area.Left,area.Right-Width);
            Top=Desktop.Clamp((wheel?mouse.Y:area.Y+area.Height/2)-Height/2,area.Top,area.Bottom-Height);
            Content=zoom==1?(object)Root:new Viewbox{Child=Root};
            PreviewKeyDown+=delegate(object sender,KeyEventArgs e){if(e.Key==Key.Escape){e.Handled=true;Close();}};
#if VERIFY
            ShowActivated=false;Opacity=0;
#endif
            if(wheel){WheelMenu();return;}
            var back=Card(Root,0,0,742,552,"#FAFCFF");back.BorderThickness=new Thickness(1);back.BorderBrush=Ink("#B7CFE0");
            var head=At(Root,new Border{Width=652,Height=63,Background=Brushes.Transparent,Cursor=Cursors.SizeAll},0,0);
            head.MouseLeftButtonDown+=delegate{DragMove();};
            At(Root,Text("陪伴中心",23,dark,true),26,19).IsHitTestVisible=false;
            var details=At(Root,Text("10.6.2   ·   第 "+fox.Book.Days+" 天   ·   亲密度 "+fox.Book.Points,12,sub),141,29);
            details.Width=205;details.TextTrimming=TextTrimming.CharacterEllipsis;details.IsHitTestVisible=false;
            Btn(Root,"×",677,17,40,36,Close).FontSize=20;
            string[] names={"互动","偏好","存档","心情彩蛋","试衣间","小镇","科研","聊天","声音","动作"};
            for(int i=0;i<10;i++){int p=i;tabs[i]=Btn(Root,names[i],24+69.7*i,66,65,41,()=>Page(p));tabs[i].FontSize=13;}
            Btn(Root,"成长手账",350,17,101,36,()=>Page(16),"#FFE5D7","#883E27").Name="BloomBook";
            Btn(Root,"雪灵中心",459,17,100,36,()=>Page(11),navy,"#FFFFFF");
            Btn(Root,"灵韵手记",567,17,99,36,()=>Page(10),"#D6F2ED",teal);
            At(Root,Body,24,120);At(Root,hint,28,515);
            sample.Tick+=delegate{if(IsVisible && active==2){ResourcesNow();RefreshSavePage(false);}};
            bool resumeTicker=false,resumeResources=false;
            IsVisibleChanged+=delegate{
                if(!IsVisible){
                    resumeTicker=ticker!=null && ticker.IsEnabled;
                    resumeResources=sample.IsEnabled;
                    if(ticker!=null)ticker.Stop();
                    sample.Stop();
                }else{
                    if(resumeTicker && ticker!=null)ticker.Start();
                    if(resumeResources && active==2)sample.Start();
                    resumeTicker=resumeResources=false;
                }
            };
            Closed+=delegate{bloomEpoch++;sample.Stop();StopPages();if(iceChat!=null){iceChat.Dispose();iceChat=null;}};
            Page(0);
        }
        void WheelMenu()
        {
            At(Root,new Ellipse{Width=374,Height=374,Stroke=Ink("#8BC9E5"),StrokeThickness=1,Fill=Ink("#F0173556")},1,1);
            At(Root,new Ellipse{Width=251,Height=251,Stroke=Ink("#677FABD8"),StrokeThickness=1.5},62.5,62.5);
            int[] rows={75,12,71,50,32,74,76,51},ids={10,11,3,12,4,5,8,13};
            string[] words={"抱抱","草莓","桌面漫游","小冰的家","任务计时","时光信箱","陪伴中心",host.NestVisible?"收起小窝":"桌面小窝"};
            for(int i=0;i<8;i++)
            {
                var stack=new StackPanel();stack.Children.Add(Pic(rows[i],i==1?2:3,53));
                var label=Text(words[i],12,dark,true);label.HorizontalAlignment=HorizontalAlignment.Center;stack.Children.Add(label);
                double a=i*Math.PI/4;int id=ids[i];
                Btn(Root,stack,146+Math.Sin(a)*135,146-Math.Cos(a)*135,84,84,()=>Leave(id),i%2==0?"#E5FCF6":"#EAF4FF");
            }
            Btn(Root,"互动道具",143,137,90,40,()=>Leave(112),"#FFE5B4","#76482B");
            Btn(Root,"收起",145,184,86,40,Close,"#365C81","#FFFFFF");
#if !VERIFY
            Deactivated+=delegate{Dispatcher.BeginInvoke(new Action(()=>{if(IsVisible && !IsActive)Close();}));};
#endif
        }
        internal void Page(int page)
        {
            bloomEpoch++;StopPages();active=page;Body.Children.Clear();sample.Stop();hint.Text="";hint.ToolTip=null;
            for(int i=0;i<10;i++){tabs[i].Background=Ink(i==page?navy:"#E7F0F9");tabs[i].Foreground=Ink(i==page?"#FFFFFF":dark);}
            if(page==16){BloomHome();return;}
            if(page>=11){SnowPage(page);return;}
            if(page==10){Journal95();return;}
            if(page>=3){NewPage(page);return;}
            if(page==0)Interact();else if(page==1)Options();else Files();
        }
        void Interact()
        {
            var banner=Card(Body,0,0,694,152,navy);
            banner.Background=new LinearGradientBrush(Ink("#235B76").Color,Ink("#182E57").Color,17);
            At(Body,new Image{Source=art.DawnLook(new Frame(75,4),fox,false),Height=149,Width=144},18,2);
            At(Body,Text("想摸摸哪里？",20,"#FFFFFF",true),178,17);
            At(Body,Text("头顶轻点或按住慢慢摸，轻点鼻尖，长按脸颊或挠下巴。",13,"#D4ECFF"),178,52);
            At(Body,Text("握住爪爪小幅左右摇，拉远就牵手走。拖围巾搬家，双击身体跳。",13,"#D4ECFF"),178,77);
            Btn(Body,"抱一抱",178,106,107,33,()=>Leave(10),"#FFE2BE","#783B25");
            Btn(Body,"桌面玩具",295,106,108,33,()=>Leave(2),"#CDEFE8",teal);
            Btn(Body,host.NestVisible?"收起小窝":"摆出小窝",413,106,109,33,()=>Leave(13),"#D6E6FC");
            Btn(Body,"叫到身边",532,106,110,33,()=>Leave(17),"#D6E6FC");
            int[] row={71,70,32,74,73,69,76,63},choice={3,12,4,5,6,7,0,16};
            string[] names={"桌面漫游","小冰的家","任务计时","时光信箱","周记月卡","实验通知","伙伴中心","生活手帐"};
            string[] color={"#E4F2FC","#FCF0D9","#E1F5F1","#F6E8F6","#FCE8EA","#E6EDFF","#E0F3F8","#F0EDF9"};
            for(int i=0;i<8;i++)
            {
                int id=choice[i];var p=new StackPanel{Orientation=Orientation.Horizontal};
                p.Children.Add(Pic(row[i],4,62));var text=Text(names[i],14,dark,true);text.Margin=new Thickness(6,0,4,0);
                text.VerticalAlignment=VerticalAlignment.Center;p.Children.Add(text);
                Btn(Body,p,i%4*175,164+i/4*81,167,74,()=>Leave(id),color[i]);
            }
            At(Body,Text("连贯小剧场",14,navy,true),5,349);
            string[] clips={"毛球玩累了","整理围巾","金鱼的心事","晚安星灯"};
            for(int i=0;i<4;i++){int id=i+18;Btn(Body,clips[i],101+i*150,338,143,39,()=>Leave(id));}
            hint.Text="在小冰身上按鼠标中键，唤出快捷轮盘。   ·   点肚皮会翻身，点尾巴会躲，连摸耳朵还有彩蛋。";
        }
        ComboBox Choice(string title,string[] items,int current,int x,int y)
        {
            At(Body,Text(title,13,dark,true),x,y+6);
            return At(Body,new ComboBox{ItemsSource=items,SelectedIndex=current,Width=174,Height=32,Padding=new Thickness(7,4,3,4)},x+118,y);
        }
        CheckBox Check(string text,bool state,int x,int y)
        {return At(Body,new CheckBox{Content=text,IsChecked=state,FontSize=13},x,y);}
        void Options()
        {
            var o=fox.Book.Link;
            Card(Body,0,0,340,311,"#EBF4FD");Card(Body,352,0,342,311,"#EAF6F4");
            At(Body,Text("互动与动作",17,navy,true),20,16);
            At(Body,Text("怎么称呼你",13,dark,true),20,65);
            var name=At(Body,new TextBox{MaxLength=6,Width=174,Height=32,Text=o.Name,Padding=new Thickness(7,5,3,3),ToolTip="不超过六个字，留空时不加称呼"},138,59);
            var quality=Choice("动画模式",new[]{"节能","均衡","流畅","极致流畅"},o.Quality,20,106);
            var pace=Choice("日常节奏",new[]{"安静","适中","活泼"},fox.Book.Life.Pace,20,153);
            var soft=Check("柔和过渡和点击爱心",o.Soft,21,203);
            var echo=Check("点击时说悄悄话",o.Echo,21,237);
            var chain=Check("连贯动作与小剧场",o.Sequences,21,271);
            At(Body,Text("桌面与安静时段",17,teal,true),373,16);
            var key=Choice("召唤快捷键",new[]{"关闭","Ctrl + Alt + X","Ctrl + Alt + B","Ctrl + Alt + J","Ctrl + Alt + F8"},o.Key,373,59);
            var night=Check("夜间柔光（22 点至次日 6 点）",o.NightSoft,373,115);
            var meet=Check("会议软件在前台时自动隐藏",o.Meetings,373,156);
            At(Body,Text("仅匹配 Zoom、Teams、腾讯会议进程。",12,sub),374,186);
            At(Body,Text("不判断是否在通话，应用规则优先。",12,sub),374,209);
            var boot=Check("登录 Windows 时启动这份小冰",host.Boot,373,257);
            Btn(Body,"漫游范围与重力",0,332,164,45,()=>Leave(3));
            Btn(Body,"贴心设置",174,332,134,45,()=>Leave(14));
            Btn(Body,"回到主屏默认位置",318,332,173,45,()=>Leave(15));
            Btn(Body,"保存偏好",501,332,193,45,delegate{
                if(!host.SetCallKey(key.SelectedIndex)){hint.Text="这个快捷键已被占用，请换一个。";return;}
                if(!host.SetBoot(boot.IsChecked==true)){host.SetCallKey(o.Key);hint.Text="无法更新登录启动项，请检查权限。";return;}
                o.Name=LinkOptions.CleanName(name.Text);name.Text=o.Name;o.Key=key.SelectedIndex;
                o.Quality=quality.SelectedIndex;o.Soft=soft.IsChecked==true;o.Echo=echo.IsChecked==true;
                o.Sequences=chain.IsChecked==true;o.NightSoft=night.IsChecked==true;o.Meetings=meet.IsChecked==true;
                fox.Book.Life.Pace=pace.SelectedIndex;fox.ResetPace();fox.Save();
                hint.Text=fox.SaveProblem?"存档不可写，请检查目录权限。":"偏好已保存。Windows 登录自启"+(host.Boot?"已开启。":"已关闭。");
            },navy,"#FFFFFF");
            hint.Text=host.KeyMissing?"召唤键已被其他程序使用，请重新选择。":"修改后请点「保存偏好」。若已关闭气泡、灵动动作或锁定位置，相关互动会受限。";
        }
        void ResourcesNow()
        {
            using(var p=Process.GetCurrentProcess())
            {
                var cpu=p.TotalProcessorTime;long now=Stopwatch.GetTimestamp();
                double ratio=(cpu-lastCPU).TotalSeconds*100*Stopwatch.Frequency/Math.Max(1,now-lastTime)/Math.Max(1,Environment.ProcessorCount);
                monitor.Text=host.Rate95+"     ·     内存  "+(p.WorkingSet64/1048576.0).ToString("0.0")+" MB     ·     CPU  "+(lastTime==0?"采样中":Math.Min(100,ratio).ToString("0.0")+"%")+"     ·     "+new[]{"节能","均衡","流畅","极致流畅"}[fox.Book.Link.Quality];
                lastCPU=cpu;lastTime=now;
            }
        }
        void LocalExport(Func<string> write)
        {
            try
            {
                string path=write();
                hint.Text=LocalExports.Saved(path);
                hint.ToolTip=path;
            }
            catch(Exception){hint.Text=LocalExports.Failure;hint.ToolTip=null;}
        }
    }
}
