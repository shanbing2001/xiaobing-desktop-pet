using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using GridItems=System.Windows.Controls.Panel;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        internal Window Extra {get;private set;}
        internal void OpenExtra(int page)
        {
            if(closing || retired || screenLocked)return;
            RememberPerch();
            if(Extra!=null){Extra.Activate();return;}
            if(Settings!=null){Settings.Activate();return;}
            if(Journal!=null){Journal.Activate();return;}
            if(House!=null){House.Activate();return;}
            if(Court!=null){Court.Activate();return;}
            if(Studio!=null){Studio.Activate();return;}
            StopPlay();DismissMenu();ReturnToRest();buddy.Busy=true;
            Window window=page==1?(Window)new BondWindow(art,buddy,NearPet()):
                page==2?(Window)new PlayWindow(art,buddy,NearPet()):
                page==3?(Window)new GlideWindow(art,buddy,NearPet()):
                page>=4 && page<=7?(Window)new StudyWindow(art,buddy,NearPet(),page-4):
                page==8 || page==9 || page>=100?(Window)new LinkWindow(this,art,buddy,NearPet(),page==9,CursorLocation()):new SoulWindow(art,buddy,NearPet());
            if(page>=100)((LinkWindow)window).Page(page-100);
            window.Owner=this;Extra=window;
            window.Closed+=delegate
            {
                Extra=null;buddy.Busy=Away;buddy.Contact(Now);
                if(closing || retired || Away || !IsVisible)return;
                var glide=window as GlideWindow;
                if(glide!=null && glide.Selected>=0)StartGlide(glide.Selected);
                var link=window as LinkWindow;
                if(link!=null){LinkChoice(link.Next);return;}
                var hub=window as SoulWindow;
                var picker=window as PlayWindow;
                if(picker!=null && picker.Selected>=0)StartPlay(picker.Selected);
                if(hub==null)return;
                int next=hub.Next;
                if(next==1 || next==2 || next==8)OpenExtra(next);
                if(next==3)OpenHouse();
                if(next==4)OpenLife();
                if(next==5)OpenSettings();
                if(next==6)buddy.PreviewNap(buddy.Book.Seven.Sleep,Now);
                if(next>=10 && next<16){buddy.Play(SoulWindow.Shows[next-10],Now);buddy.Say(SoulWindow.Words[next-10],Now,3100,false);}
                if(next==7)buddy.Play(Move.Idle,Now);
            };
            window.Show();
#if !VERIFY
            window.Activate();
#endif
        }
    }

    internal sealed class Week
    {
        internal readonly DateTime Start;
        internal readonly DayPage[] Days=new DayPage[7];
        internal int Pats,Games,Snacks,Focus,Count,Flowers,Visits;
        internal long FocusMinutes;
        internal DayPage Last;
        internal Week(Diary d,DateTime start)
        {
            Start=start.Date;
            for(int i=0;i<d.Pages.Count;i++)
            {
                var p=d.Pages[i];var at=DateTime.ParseExact(p.Date,"yyyy-MM-dd",CultureInfo.InvariantCulture);
                int k=(at-Start).Days;if(k<0 || k>6)continue;
                Days[k]=p;Last=p;Count++;Pats+=p.Touches;Games+=p.Wins;Snacks+=p.Meals;Focus+=p.Focus;Flowers+=p.Flowers+p.GardenBlooms;Visits+=p.VisitsAtHome;
                FocusMinutes+=p.FocusTotal;
            }
        }
        internal string Title
        {
            get
            {
                if(Flowers>0)return "等了好久，我们的花开啦。";
                if(Focus>0)return "陪你专心了 "+FocusMinutes+" 分钟，辛苦啦。";
                if(Games>=3)return "一起玩了 "+Games+" 局，下回还想赢！";
                if(Pats>0)return "被你摸了 "+Pats+" 次，耳朵都暖了。";
                if(Snacks>0)return "这周的点心有你的味道。";
                return Count>0?"有你在的桌角，刚刚好。":"这一周没有留下日记。";
            }
        }
        internal string Metrics {get{return "相伴 "+Count+" 天   ·   点心 "+Snacks+" 份   ·   游戏 "+Games+" 局   ·   家园互动 "+Visits+" 次";}}
    }
    internal sealed class SoulWindow:Window
    {
        internal readonly FrameworkElement Root=Sprites.MakePanel("Soul.xaml");
        internal int Next=-1;
        internal static readonly Move[] Shows={Move.Beg,Move.Startle,Move.Bake,Move.Aqua,Move.Dizzy,Move.Plush};
        internal static readonly string[] Names={"求摸摸","吓一跳","烤饼干","看金鱼","晕乎乎","抱月亮"};
        internal static readonly string[] Words={"摸摸我的小卷毛嘛","吓了一跳，原来是你","第一块留给你","它刚刚对我吐泡泡了","尾巴在转圈圈","今晚月亮归我抱"};
        static readonly string[] pastels={"#E3F0FF","#E5F5F0","#FFEFDC","#DFF4FA","#FFE6E4","#EEE8FC"};
        readonly Sprites art;
        readonly Companion buddy;
        Diary D {get{return buddy.Book;}}
        SoulState S {get{return D.Seven;}}
        readonly Image[] moving=new Image[6];
        readonly DispatcherTimer beat=new DispatcherTimer(DispatcherPriority.Background);
        readonly System.Diagnostics.Stopwatch time=System.Diagnostics.Stopwatch.StartNew();
        DateTime monday;
        int offset,active;
        Week album;
        static Brush Ink(string hex){var b=(Brush)new BrushConverter().ConvertFromString(hex);b.Freeze();return b;}
        internal T F<T>(string key) where T:FrameworkElement{return (T)Root.FindName(key);}
        TextBlock L(string key){return F<TextBlock>(key);}
        Button B(string key){return F<Button>(key);}
        GridItems Tiles(string key){return F<GridItems>(key);}
        void On(string name,Action a){B(name).Click+=delegate {a();};}
        void Leave(int k){Next=k;Close();}
        internal SoulWindow(Sprites sprites,Companion pet,Rect area)
        {
            art=sprites;buddy=pet;Title="伙伴中心 · 小冰 10.6.2 灵动原生版";
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;Topmost=true;ShowInTaskbar=false;
            WindowStartupLocation=WindowStartupLocation.Manual;AllowsTransparency=true;Background=Brushes.Transparent;
            double scale=Math.Max(.2,Math.Min(1,Math.Min((area.Width-18)/742,(area.Height-18)/552)));
            Width=742*scale;Height=552*scale;Left=area.X+(area.Width-Width)/2;Top=area.Y+(area.Height-Height)/2;
            Content=scale==1?(object)Root:new Viewbox{Child=Root};
#if VERIFY
            Opacity=0;ShowActivated=false;
#endif
            F<Grid>("Handle").MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e)
            {if(!e.Handled && Mouse.LeftButton==MouseButtonState.Pressed)DragMove();};
            PreviewKeyDown+=delegate(object s,KeyEventArgs e){if(e.Key==Key.Escape){e.Handled=true;Close();}};
            On("Exit",Close);
            for(int i=0;i<4;i++){int k=i;On("Tab"+k,()=>Page(k));}
            On("Link",()=>Leave(8));On("Bond",()=>Leave(1));On("Toys",()=>Leave(2));On("Home",()=>Leave(3));On("Life",()=>Leave(4));On("Care",()=>Leave(5));
            On("TestNap",()=>Leave(6));On("Go",()=>Leave(7));
            On("Original",()=>{buddy.SetSuit(0);RefreshClothes();});On("Seasonal",()=>{buddy.SetSuit(7);RefreshClothes();});
            F<Image>("Sky").Source=buddy.Night?art.Aurora:art.Grounds[buddy.Season];
            string note=buddy.BondThought;
            L("Caption").Text=String.IsNullOrEmpty(note) || note.Length>18?"今天想和我玩什么呀？":note;
            L("Details").Text="相伴第 "+D.Days+" 天    /    亲密度 "+D.Points+"    /    "+buddy.LifeFeeling+
                (buddy.BondCharacter==""?"":"    /    "+buddy.BondCharacter);
            for(int i=0;i<Shows.Length;i++)
            {
                int k=i;
                var img=new Image{Height=86,Width=95};
                moving[k]=img;
                var tile=Tile(Names[i],img,i);
                tile.Click+=delegate {Leave(10+k);};
                Tiles("Theatre").Children.Add(tile);
            }
            var today=DateTime.ParseExact(D.Through,"yyyy-MM-dd",CultureInfo.InvariantCulture);
            monday=today.AddDays(-(((int)today.DayOfWeek+6)%7));
            On("Prev",()=>{offset++;ShowWeek();});On("Next",()=>{offset--;ShowWeek();});
            On("Export",delegate
            {
                try
                {
                    string dest=System.IO.Path.Combine(InstallLocation.Root,"小冰的记忆","每周回忆");
                    Directory.CreateDirectory(dest);
                    string file=System.IO.Path.Combine(dest,album.Start.ToString("yyyy-MM-dd")+"_"+DateTime.Now.ToString("HHmmssfff")+".png");
                    SaveCard(file);L("Hint").Text="已保存到「小冰的记忆 / 每周回忆」   ·   "+System.IO.Path.GetFileName(file);
                }
                catch(Exception){L("Hint").Text="保存失败，请查看存档文件夹的可写权限。";}
            });
            Option("Work","自动工作陪伴","识别常用编辑器和 PDF 阅读器，仅用前台程序名。",S.AutoWork,x=>S.AutoWork=x);
            Option("Rest","工作休息提醒","陪你工作 45 分钟后，提醒喝水或放松肩颈。",S.Rest,x=>S.Rest=x);
            Option("Mouse","忙碌时让路","鼠标频繁移动时，暂停跟跑和靠近，更早淡出。",S.SafeMouse,x=>S.SafeMouse=x);
            Option("Motion","细微动作","呼吸、抖耳、摇尾巴和被拎起时的晃动反馈。",S.Motion,x=>S.Motion=x);
            var home=F<CheckBox>("HomeNap");home.IsChecked=S.Home;
            home.Click+=delegate {S.Home=home.IsChecked==true;buddy.Save();Status();};
            beat.Interval=TimeSpan.FromMilliseconds(140);beat.Tick+=delegate {Animate();};
            IsVisibleChanged+=delegate {Schedule();};Closed+=delegate {beat.Stop();};Page(0);
        }
        void Option(string key,string title,string sub,bool initial,Action<bool> update)
        {
            var host=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
            var cb=new CheckBox{Content=title,IsChecked=initial,Name=key};
            cb.Click+=delegate {update(cb.IsChecked==true);buddy.Save();Status();};
            host.Children.Add(cb);
            host.Children.Add(new TextBlock{Text=sub,FontSize=12,Foreground=Ink("#46647E"),Margin=new Thickness(0,6,0,0),TextWrapping=TextWrapping.Wrap});
            Tiles("Switches").Children.Add(new Border{Background=Ink("#EAF2FC"),CornerRadius=new CornerRadius(13),Padding=new Thickness(13,4,9,4),Margin=new Thickness(3),Child=host});
        }
        static Button Tile(string title,Image source,int shade)
        {
            var content=new StackPanel();
            content.Children.Add(source);
            content.Children.Add(new TextBlock{Text=title,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,3,0,0)});
            return new Button{Content=content,Background=Ink(pastels[shade%6]),Padding=new Thickness(0),ToolTip=title};
        }
        void Schedule(){if(active==0 && IsVisible)beat.Start();else beat.Stop();}
        void Animate()
        {
            long t=time.ElapsedMilliseconds;
            F<Image>("Hero").Source=art[Animation.At(Move.Beg,t+240)];
            for(int k=0;k<Shows.Length;k++)moving[k].Source=art[Animation.At(Shows[k],(long)((t+k*630+1100)*.86))];
        }
        internal void Page(int k)
        {
            active=k;Schedule();string[] names={"Play","Dress","Album","Rules"};
            for(int i=0;i<4;i++)
            {
                B("Tab"+i).Background=Ink(i==k?"#23567F":"#EAF1FA");B("Tab"+i).Foreground=i==k?Brushes.White:Ink("#36536D");
                F<Grid>(names[i]).Visibility=i==k?Visibility.Visible:Visibility.Collapsed;
            }
            if(k==0)Animate();
            if(k==1)RefreshClothes();
            if(k==2)ShowWeek();
            if(k==3)RefreshNaps();
            Status();
        }
        void Status()
        {
            string[] hints={"小剧场仅供点播，玩具和点心可以在桌面上拖动。","静坐时展示整套新衣，活动时保留同款配饰。原衣橱搭配会保留。",
                "每周按日记自动生成，点击下方日期可以翻看当天的记录。","更改即时保存。可在「贴心设置 → 应用规则」为某个程序指定编程或阅读陪伴。"};
            L("Hint").Text=buddy.SaveProblem?"更改暂时无法写入，请检查存档文件夹。":hints[active];
        }
        void RefreshClothes()
        {
            var items=Tiles("Clothes");items.Children.Clear();
            for(int i=0;i<6;i++)
            {
                int k=i;
                var tile=Tile(Companion.Suits[i],new Image{Source=art[new Frame(63,k)],Height=113},i);
                if(buddy.Worn==i)tile.BorderBrush=Ink("#2387BD");
                tile.Click+=delegate {buddy.SetSuit(k+1);RefreshClothes();};items.Children.Add(tile);
            }
            L("Wear").Text=buddy.D8.Theme!=0 || buddy.D8.Style!=0?"新衣橱 · "+Companion.Wardrobe8[buddy.D8.Theme]:S.Suit==0?"已选 · 原衣橱":(S.Suit==7?"自动 · ":"已选 · ")+Companion.Suits[buddy.Worn];
            Status();
        }
        void RefreshNaps()
        {
            var items=Tiles("Naps");items.Children.Clear();
            int[] rows={51,16,60,61,43};
            for(int i=0;i<5;i++)
            {
                int k=i;var tile=Tile(Companion.SleepNames[i],new Image{Source=art[new Frame(rows[i],5)],Height=88},i);
                if(S.Sleep==i)tile.BorderBrush=Ink("#2187B2");
                tile.Click+=delegate {S.Sleep=k;buddy.Save();RefreshNaps();};items.Children.Add(tile);
            }
            Status();
        }
        internal void ShowWeek()
        {
            var first=DateTime.ParseExact(D.Met,"yyyy-MM-dd",CultureInfo.InvariantCulture);
            offset=Math.Max(0,Math.Min(offset,Math.Max(0,(monday.AddDays(6)-first).Days/7)));
            var start=monday.AddDays(-offset*7);album=new Week(D,start);
            L("Week").Text=start.ToString("MM.dd")+"  —  "+start.AddDays(6).ToString("MM.dd");
            B("Next").IsEnabled=offset>0;B("Prev").IsEnabled=start>first;
            L("Span").Text="小冰的每周回忆    /    "+start.ToString("yyyy.MM.dd")+"  —  "+start.AddDays(6).ToString("MM.dd");
            L("Highlight").Text=album.Title;L("Score").Text=album.Metrics;
            F<Image>("Scenery").Source=art.Grounds[((start.Month+9)%12)/3];
            F<Image>("Portrait").Source=art[new Frame(album.Flowers>0?46:album.Games>0?36:album.Snacks>0?54:55,4)];
            var days=Tiles("Days");days.Children.Clear();
            for(int i=0;i<7;i++)
            {
                int k=i;var p=album.Days[i];
                var tile=Tile(start.AddDays(i).ToString("MM/dd"),new Image{Height=68,Width=75,
                    Source=p==null?art[new Frame(51,5)]:art.DayLook(p)},i);
                tile.IsEnabled=p!=null;if(p==null)tile.Opacity=.49;
                tile.Click+=delegate {Day(album.Days[k]);};days.Children.Add(tile);
            }
            int count=0;for(int j=0;j<5;j++)if((S.Toys&(1<<j))!=0)count++;
            L("Progress").Text="玩过的玩具  "+count+" / 5     ·     纪念照  "+buddy.Personality.Photos+" 张";
            Day(album.Last);
        }
        void Day(DayPage page)
        {
            if(page==null){L("SelectedDate").Text="这周没有记录。";return;}
            L("SelectedDate").Text=page.Date+"    ·    摸摸 "+page.Touches+" 次     点心 "+page.Meals+" 份     专注 "+page.Focus+" 次     游戏 "+page.Wins+" 局     家园互动 "+page.VisitsAtHome+" 次";
        }
        internal void SaveCard(string file)
        {
            var card=F<Grid>("Card");card.UpdateLayout();
            var render=new RenderTargetBitmap(1392,316,192,192,PixelFormats.Pbgra32);
            var v=new DrawingVisual();
            using(var dc=v.RenderOpen())dc.DrawRectangle(new VisualBrush(card),null,new Rect(0,0,696,158));
            render.Render(v);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(render));
            using(var stream=new FileStream(file,FileMode.CreateNew,FileAccess.Write))png.Save(stream);
        }
    }
}
