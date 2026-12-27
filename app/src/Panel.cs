using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed partial class Panel
    {
        internal static readonly int[] Presets = { 56, 76, 100, 126 };
        internal static int Percent(Diary d,int index)
        {
            int p=d.Dawn.ScalePercent;
            return p>=40 && p<=180?p:Presets[index];
        }
        internal static int Nearest(int p)
        {
            int best=0;
            for(int i=1;i<Presets.Length;i++)if(Math.Abs(Presets[i]-p)<Math.Abs(Presets[best]-p))best=i;
            return best;
        }
        internal Action<int> PreviewSize;
        internal Action CommitSize;
        internal readonly FrameworkElement Root = Sprites.MakePanel();
        internal T Find<T>(string key) where T : FrameworkElement
        {
            var c = Root.FindName(key) as T;
            if (c == null) throw new InvalidOperationException(key);
            return c;
        }
        readonly Companion buddy;
        readonly Sprites art;
        readonly ClassicSceneIcons activityIcons=new ClassicSceneIcons();
        readonly Func<long> time;
        readonly Action dismiss;
        readonly Action<int> resize;
        readonly Action quit;
        string previous;
        string active="Actions";
        int note;
        string lastDate;
        internal Action ComeNow;
        internal Action<int> ShowStudio,ShowMore;
        internal Action ShowGuide;
        internal Action OpenHouse,Snooze,ShowCare,ShowLife,ShowSoul,ShowLink;
        internal Action<bool> AutoHide,ClickThrough;
        static readonly string[] tabs={"PlayPage","GardenPage","HomePage","ClosetPage","BookPage","LogPage","PrefsPage"};
        static readonly string[] pages={"Actions","Garden","Home","Closet","Album","Story","Preferences"};
        int lastGift = -1;
        internal Action<bool> Trip;
        internal bool BookOpen { get { return active=="Album"; } }
        internal void OpenGarden() {Page(1);}
        internal void SelectPage(int n){if(n>=0 && n<pages.Length)Page(n);}
        internal void NextPage(int delta)
        {
            int n=(Array.IndexOf(pages,active)+pages.Length+delta)%pages.Length;
            Page(n);Find<Button>(tabs[n]).Focus();
        }
        void Page(int which)
        {
            Find<Grid>("FocusPicker").Visibility=Visibility.Collapsed;
            active=pages[which];
            for(int i=0;i<pages.Length;i++)
            {
                Find<StackPanel>(pages[i]).Visibility=i==which ? Visibility.Visible : Visibility.Collapsed;
                StyleTab(Find<Button>(tabs[i]),i==which);
            }
            if(active=="Story") { note=buddy.Book.Pages.Count-1; ShowEntry(); }
            previous=null; Refresh();
        }
        void ShowEntry()
        {
            var pagesList=buddy.Book.Pages;
            note=Math.Max(0,Math.Min(pagesList.Count-1,note));
            var p=pagesList[note];
            bool current=note==pagesList.Count-1;
            Find<TextBlock>("EntryDate").Text=p.Date;
            Find<TextBlock>("Caption").Text="小冰的第 "+p.Day+" 天";
            Find<TextBlock>("Counts").Text="轻抚 "+p.Touches+" 次   ·   点心 "+p.Meals+" 份";
            Find<Image>("Print").Source=art.DayLook(p);
            Find<TextBlock>("Entry").Text=p.Text();
            Find<Button>("Earlier").IsEnabled=note>0;
            Find<Button>("Later").IsEnabled=!current;
            Find<Button>("Take").IsEnabled=current;
            Find<Button>("Take").Content=current ? (p.Photo ? "更新今天的纪念照" : "留一张纪念照") : "那天的小冰";
            Find<ScrollViewer>("StoryScroll").ScrollToTop();
        }
        void Closet()
        {
            ClosetPreview108();
            var shelf=Find<System.Windows.Controls.Primitives.UniformGrid>("Hangers");
            for(int i=0;i<8;i++)
            {
                int item=i;
                var box=new StackPanel();
                box.Children.Add(new Image {Source=art.Clothes[i],Width=54,Height=47,Margin=new Thickness(0,1,0,5)});
                box.Children.Add(new TextBlock { Text=Sprites.ClothesNames[i],HorizontalAlignment=HorizontalAlignment.Center,FontSize=12 });
                var b=new Button { Content=box };
                System.Windows.Automation.AutomationProperties.SetName(b,Sprites.ClothesNames[i]);
                b.Click+=delegate {buddy.Toggle108(item); Refresh();};
                shelf.Children.Add(b);
            }
            Find<Button>("Plain").Click+=delegate { buddy.Outfit(0); Refresh(); };
        }
        void Clothes()
        {
            var pieces=Find<System.Windows.Controls.Primitives.UniformGrid>("Hangers");
            var worn=new System.Collections.Generic.List<string>();
            int mask=buddy.Worn<0?buddy.Book.Wear:0;
            int style=buddy.D8.Style;
            if((style&12)==4)mask|=8;
            if((style&192)!=0 && (mask&16)==0)mask|=128;
            for(int i=0;i<8;i++)
            {
                bool selected=(mask&(1<<i))!=0;
                var b=(Button)pieces.Children[i];
                int need=i<6 ? 0 : Diary.Gates[i-4];
                b.IsEnabled=selected || buddy.Book.Points>=need;
                var name=((TextBlock)((StackPanel)b.Content).Children[1]);
                name.Text=b.IsEnabled ? Sprites.ClothesNames[i] : need+" 点解锁";
                b.ToolTip=Sprites.ClothesNames[i]+(b.IsEnabled ? "" : " · "+need+" 点解锁");
                b.Background=selected?PlayArt.Ink("#D6F3ED"):PlayArt.Ink(i==4 || i==7?"#FDF0DD":i==5 || i==6?"#F7EEF9":"#EEF4FD");
                b.BorderBrush=selected ? new SolidColorBrush(Color.FromRgb(41,141,185)) : Brushes.Transparent;
                if(selected) worn.Add(Sprites.ClothesNames[i]);
            }
            if((style&3)!=0)worn.Add("帽饰");
            if((style&12)>4)worn.Add("颈饰");
            if((style&48)!=0)worn.Add("眼镜");
            if((style&768)!=0)worn.Add("吊坠");
            Find<TextBlock>("LookTitle108").Text=buddy.Worn>=0?Companion.Suits[buddy.Worn]:Companion.Wardrobe8[buddy.D8.Theme];
            var label=Find<TextBlock>("Wearing");
            label.Text=worn.Count==0?"原画搭配":string.Join(" · ",worn);label.ToolTip=label.Text;
            Find<Button>("Clear108").IsEnabled=worn.Count>0;
            DressModel108(true);
        }
        static void StyleTab(Button b,bool current)
        {
            b.Foreground=current ? Brushes.White : new SolidColorBrush(Color.FromRgb(41,79,116));
            b.Background=new SolidColorBrush(current ? Color.FromRgb(39,104,155) : Color.FromRgb(240,246,252));
        }
        void BuildCollection()
        {
            var group=Find<System.Windows.Controls.Primitives.UniformGrid>("Gifts");
            group.Children.Clear();
            lastGift=buddy.Book.Latest;
            for(int i=0; i<Diary.Names.Length; i++)
            {
                int n=i;
                bool open=n<=lastGift;
                string name=open ? Diary.Names[n] : "第 " + Diary.DaysForGift[n]+" 天";
                var cell = new StackPanel {Orientation=Orientation.Vertical};
                cell.Children.Add(new Image {Source=art.Gifts[n],Height=26,Width=42,Opacity=open ? 1 : 0.35});
                cell.Children.Add(new TextBlock {Text=name, FontSize=11, Margin=new Thickness(0,1,0,0),HorizontalAlignment=HorizontalAlignment.Center});
                var button=new Button { Content=cell, Padding=new Thickness(0,2,0,2), ToolTip=open ? Diary.Notes[n] : name+"收到"+Diary.Names[n] };
                if(open)
                {
                    button.Background=new SolidColorBrush(Color.FromRgb(226,246,251));
                    button.Click+=delegate { buddy.Gift(n,time()); dismiss(); };
                    button.MouseEnter+=delegate { Find<TextBlock>("GiftNote").Text=Diary.Notes[n]; };
                    button.MouseLeave+=delegate { Find<TextBlock>("GiftNote").Text=Diary.Notes[lastGift]; };
                }
                else button.IsEnabled=false;
                System.Windows.Automation.AutomationProperties.SetName(button,name);
                group.Children.Add(button);
            }
            Find<TextBlock>("GiftNote").Text=Diary.Notes[lastGift];
            Find<TextBlock>("Collection").Text="纪念礼物   "+(lastGift+1)+" / 6";
        }
        internal Action<GameKind> StartGame;
        internal Action SeasonScene;
        static readonly string[] rewards={"Shy","Love","Blossom","Bag","Moon","Wish"};
        void GardenSetup()
        {
            for(int i=0;i<5;i++)
            {
                int choice=i;
                Find<Button>("Month"+i).Click+=delegate {buddy.ChooseSeason(choice);Refresh();};
            }
            for(int i=0;i<GardenRun.Titles.Length;i++)
            {
                int k=i;
                Find<Image>("Token"+k).Source=GardenWindow.Emblem107(art,(GameKind)k);
                Find<Button>("Play"+k).ToolTip=GardenRun.Help[k];
                Find<Button>("Play"+k).Click+=delegate
                {
                    if(StartGame==null || buddy.FocusEnd!=0) return;
                    dismiss(); StartGame((GameKind)k);
                };
            }
            Find<Button>("Landscape").Click+=delegate
            {
                dismiss();
                if(SeasonScene!=null) SeasonScene(); else buddy.Play(buddy.SeasonMove,time());
            };
            Find<Button>("CloudBed").Click+=delegate {buddy.BedStyle(false); Refresh();};
            Find<Button>("MoonBed").Click+=delegate {buddy.BedStyle(true); Refresh();};
            Find<Image>("BlossomPic").Source=art.Toys[2];
            Find<Image>("BagPic").Source=art.Toys[3];
            Find<Image>("MoonPic").Source=art.Moon;
            Find<Button>("Blossom").Click+=delegate {DressReward(6);};
            Find<Button>("Bag").Click+=delegate {DressReward(7);};
            Find<Button>("Moon").Click+=delegate {buddy.BedStyle(true);Page(2);};
            ActionButton("Wish",Move.Wish,31,5);
        }
        void DressReward(int item)
        {
            bool already=item==7 && (buddy.D8.Style&192)!=0 && (buddy.Book.Wear&16)==0;
            if(!already && (buddy.Book.Wear&(1<<item))==0)buddy.Toggle108(item);
            Page(3);
        }
        void GardenDetails(bool focus)
        {
            var b=buddy.Book;int s=buddy.Season;
            Find<Image>("Scenery").Source=b.Aurora ? art.Aurora : art.Grounds[s];
            Find<Image>("Star").Source=art.DawnLook(new Frame(27+s,s==1 ? 3 : 5),buddy,false);
            Find<TextBlock>("GardenTitle").Text=b.Aurora ? "极光小屋" : Companion.Seasons[s]+"庭院";
            Find<TextBlock>("SeasonLabel").Text="点我"+Companion.Activities[s]+"  ›";
            Find<TextBlock>("TodayGames").Text="小游戏   ·   今日 "+b.Page.Wins+" 局";
            for(int i=0;i<5;i++) StyleTab(Find<Button>("Month"+i),b.SeasonChoice==i);
            for(int i=0;i<GardenRun.Titles.Length;i++) Find<Button>("Play"+i).IsEnabled=!focus;
            for(int i=0;i<rewards.Length;i++)
            {
                bool ready=i<b.Unlocked;
                var reward=Find<Button>(rewards[i]);
                reward.IsEnabled=ready;
                reward.ToolTip=ready ? (i==2 || i==3 ? "穿上试试" : i==4 ? "换上月牙睡篮" : "播放动作") : "亲密度达到 "+Diary.Gates[i]+" 点解锁";
                Find<TextBlock>(rewards[i]+"Title").Text=Diary.UnlockNames[i]+(ready?"":" · "+Diary.Gates[i]+" 点");
            }
            int n=b.Unlocked;
            bool all=n==Diary.Gates.Length;
            Find<TextBlock>("Milestone").Text=all ? "此生相伴  ·  12 件奖励全部解锁" :
                "再攒 "+(Diary.Gates[n]-b.Points)+" 点，解锁「"+Diary.UnlockNames[n]+"」";
            Find<Border>("Progress").Width=276*(all ? 1 : (double)b.Points/Diary.Gates[n]);
            StyleTab(Find<Button>("CloudBed"),!b.MoonBed);
            StyleTab(Find<Button>("MoonBed"),b.MoonBed);
            Find<Button>("MoonBed").IsEnabled=n>=5;
            Find<Button>("MoonBed").Content=n>=5 ? "月牙睡篮" : "月牙睡篮 · 54 点解锁";
            Find<TextBlock>("NestName").Text=b.MoonBed ? "月牙睡篮" : "云朵小窝";
        }
        void Outing(bool snow)
        {
            if(Trip==null || buddy.FocusEnd!=0) return;
            dismiss(); Trip(snow);
        }
        internal Panel(Companion brain, Sprites sprites, Func<long> clock, int size,
                       Action close, Action<int> zoom, Action exit)
        {
            buddy = brain; art = sprites; time = clock; dismiss = close; resize = zoom; quit = exit;
            ActionButton("Rub", Move.Rub, 11, 3);
            ActionButton("Berry", Move.Berry, 12, 1);
            ActionButton("Jump", Move.Jump, 4, 2);
            ActionButton("Wave", Move.Wave, 3, 2);
            ActionButton("Ask", Move.Ask, 6, 3);
            ActionButton("Sleep", Move.Sleep, 13, 4);

            ActionButton("Stretch",Move.Stretch,14,3);
            ActionButton("Shy",Move.Shy,15,4);
            ActionButton("Love",Move.Love,18,4);
            activityIcons.Add(Find<Image>("WalkPic"),new Frame(1,1));
            Find<Image>("SnowPic").Source=art.Gifts[0];
            for(int i=0;i<tabs.Length;i++)
            {
                int which=i;
                Find<Button>(tabs[i]).Click+=delegate { Page(which); };
            }
            activityIcons.Add(Find<Image>("Avatar"),new Frame(0,0));
            Closet(); GardenSetup();
            Find<Button>("Guide").Click+=delegate {if(ShowGuide!=null){dismiss();ShowGuide();}};
            Find<Button>("Awards").Click+=delegate {if(ShowStudio!=null){dismiss();ShowStudio(2);}};
            Action<string,int> shortcut=(name,page)=>Find<Button>(name).Click+=delegate{
                if(ShowMore!=null){dismiss();ShowMore(page);}
            };
            shortcut("Fit",104);shortcut("Town",105);shortcut("Toys",112);
            shortcut("Bloom",116);shortcut("BloomBook",116);
            shortcut("PreferenceLink",101);shortcut("Files",102);shortcut("Sounds",108);
            Find<Button>("Earlier").Click+=delegate { note--; ShowEntry(); };
            Find<Button>("Later").Click+=delegate { note++; ShowEntry(); };
            Find<Button>("Take").Click+=delegate { buddy.Snapshot(); ShowEntry(); };
            ActionButton("Fruit",Move.Berry,12,1);
            ActionButton("Milk",Move.Milk,19,1);
            ActionButton("Fish",Move.Fish,20,0);
            ActionButton("Cream",Move.Cream,21,2);
            Toggle("Come",buddy.Book.Come,v=>buddy.Book.Come=v);
            Toggle("Dodge",buddy.Book.Dodge,v=>buddy.Book.Dodge=v);
            Toggle("Nest",buddy.Book.Nest,v=>buddy.Book.Nest=v);
            Find<Button>("Bed").Click+=delegate
            {
                if(!buddy.Asleep) buddy.Book.Nest=true;
                buddy.Play(buddy.Asleep?Move.Wake:Move.Sleep,time()); dismiss();
            };
            Find<Button>("ComeNow").Click+=delegate
            {
                if(ComeNow==null || buddy.FocusEnd!=0) return;
                dismiss(); ComeNow();
            };
            Find<Button>("Walk").Click+=delegate { Outing(false); };
            Find<Button>("Chase").Click+=delegate { Outing(true); };
            Toggle("Explore",buddy.Book.Explore,v=>buddy.Book.Explore=v);
            Find<Button>("EnterHouse").Click+=delegate {if(OpenHouse!=null){dismiss();OpenHouse();}};
            Find<Button>("Studio").Click+=delegate
            {
                if(ShowStudio==null)return;
                int page=BookOpen ? 2 : buddy.Book.Reminder ? 1 : 0;
                dismiss();ShowStudio(page);
            };
            Find<Button>("Dismiss").Click += delegate { dismiss(); };
            Find<Button>("Quit").Click += delegate { quit(); };
            SetupFocus106();
            Find<Button>("Link").Click+=delegate {if(ShowLink!=null){dismiss();ShowLink();}};
            Find<Button>("Soul").Click+=delegate {if(ShowSoul!=null){dismiss();ShowSoul();}};
            Find<Button>("Life").Click+=delegate {if(ShowLife!=null){dismiss();ShowLife();}};
            Find<Button>("Care").Click+=delegate {if(ShowCare!=null){dismiss();ShowCare();}};
            Find<Button>("Snooze").Click+=delegate {if(Snooze!=null){dismiss();Snooze();}};
            var autos=Find<CheckBox>("AutoHide");autos.IsChecked=!buddy.Book.KeepDuringFullscreen;
            autos.Click+=delegate {if(AutoHide!=null)AutoHide(autos.IsChecked==true);};
            var passage=Find<CheckBox>("Pass");
            passage.Click+=delegate {if(ClickThrough!=null){dismiss();ClickThrough(passage.IsChecked==true);}};
            Toggle("Follow", buddy.Follow, v => buddy.Tracking(v, time()));
            Toggle("Talk", buddy.Talk, v => buddy.Talk = v);
            Toggle("Nap", buddy.AutoNap, v => { buddy.AutoNap = v; buddy.Contact(time()); });
            var slider=Find<Slider>("SizeSlide");
            bool sync=false;
            Action<int> paint=p=>{
                Find<TextBlock>("SizeValue").Text=p+"%";
                Highlight(Array.IndexOf(Presets,p));
            };
            slider.Value=Percent(buddy.Book,size);paint((int)slider.Value);
            slider.ValueChanged+=delegate{
                int p=(int)Math.Round(slider.Value);paint(p);
                if(!sync && PreviewSize!=null)PreviewSize(p);
            };
            Action<double> scrub=x=>slider.Value=Math.Round(40+140*Desktop.Clamp((x-8.5)/Math.Max(1,slider.ActualWidth-17),0,1));
            slider.PreviewMouseLeftButtonDown+=delegate(object sender,System.Windows.Input.MouseButtonEventArgs e){
                e.Handled=true;slider.Focus();
                if(e.ClickCount==2){slider.Value=100;if(CommitSize!=null)CommitSize();return;}
                slider.CaptureMouse();scrub(e.GetPosition(slider).X);
            };
            slider.PreviewMouseMove+=delegate(object sender,System.Windows.Input.MouseEventArgs e){
                if(slider.IsMouseCaptured && e.LeftButton==System.Windows.Input.MouseButtonState.Pressed)scrub(e.GetPosition(slider).X);
            };
            slider.PreviewMouseLeftButtonUp+=delegate(object sender,System.Windows.Input.MouseButtonEventArgs e){
                if(slider.IsMouseCaptured){e.Handled=true;slider.ReleaseMouseCapture();}
            };
            slider.LostMouseCapture+=delegate{if(CommitSize!=null)CommitSize();};
            slider.KeyUp+=delegate{if(CommitSize!=null)CommitSize();};
            slider.LostKeyboardFocus+=delegate{if(CommitSize!=null)CommitSize();};
            for (int i = 0; i < Presets.Length; i++)
            {
                int value = i;
                Find<Button>("S" + i).Click += delegate { sync=true;slider.Value=Presets[value];sync=false;resize(value);paint(Presets[value]); };
            }
            Page(0);
        }
        void Toggle(string name, bool initial, Action<bool> change)
        {
            var box = Find<CheckBox>(name);
            box.IsChecked = initial;
            box.Click += delegate { change(box.IsChecked == true); buddy.Save(); Refresh(); };
        }
        void Highlight(int index)
        {
            for (int i = 0; i < Presets.Length; i++)
            {
                Button b = Find<Button>("S" + i);
                b.Background = i == index ? new SolidColorBrush(Color.FromRgb(31,97,151))
                                          : new SolidColorBrush(Color.FromRgb(239,245,253));
                b.Foreground = i == index ? Brushes.White : new SolidColorBrush(Color.FromRgb(29,59,90));
            }
        }
        void ActionButton(string key, Move move, int row, int column)
        {
            if(move!=Move.Sleep)activityIcons.Add(Find<Image>(key+"Pic"),new Frame(row,column));
            Find<Button>(key).Click += delegate
            {
                if(move==Move.Wave) buddy.HighFive(time());
                else buddy.Play(move == Move.Sleep && buddy.Asleep ? Move.Wake : move, time());
                if(buddy.Action==Move.Rub || buddy.Action==Move.Jump || buddy.Action==Move.Wave || buddy.Action==Move.Wake)buddy.AnswerTap(buddy.Action,time());
                dismiss();
            };
        }
        internal void Refresh()
        {
            bool focus = buddy.FocusEnd != 0;
            string value = buddy.FocusMode==FocusMode106.Ready?"专注 "+buddy.PreferredFocusMinutes+" 分钟":
                (focus?"专注 ":"暂停 ")+buddy.Remaining(time());
            var b=buddy.Book;
            if(b.Through!=lastDate)
            {
                lastDate=b.Through;
                if(active=="Story") { note=b.Pages.Count-1; ShowEntry(); }
            }
            string state=buddy.Mood(time());
            string key=value+state+b.Through+"/"+b.Points+"/"+buddy.SaveProblem+"/"+buddy.Night+"/"+buddy.Morning+"/"+b.Wear+"/"+b.Nest+"/"+b.Page.Photo+"/"+b.SeasonChoice+"/"+buddy.Season+"/"+b.MoonBed+"/"+b.Page.Wins+"/"+b.Reminder+"/"+b.WorkMode;
            key+="/"+buddy.D8.Theme+"/"+buddy.D8.Style+"/"+buddy.Worn;
            key+="/"+b.BloomBadge+"/"+b.Page.FocusTotal;
            if (key==previous) return;
            previous=key;
            activityIcons.Refresh(art,buddy);
            Find<TextBlock>("Days").Text="相伴第 "+b.Days+" 天";
            Find<TextBlock>("Points").Text="亲密度 "+b.Points;
            Find<TextBlock>("Points").ToolTip=b.Title;
            Find<TextBlock>("SleepWord").Text=buddy.Asleep ? "叫醒它" : buddy.Night ? "抱尾巴睡" : "打个盹";
            var sleep=new Frame(buddy.Night?16:13,buddy.Night?5:4);
            Find<Image>("SleepPic").Source=art.DawnLook(sleep,buddy,false);
            string medal=BloomProgress.Worn(b);
            Find<TextBlock>("Status").Text=medal.Length==0?state:medal+" · "+state;
            Find<TextBlock>("Status").ToolTip=Find<TextBlock>("Status").Text;
            Find<Button>("Studio").Content=b.Reminder ? "计时已到" : BookOpen?"更多奖励":"聊天";
            Find<TextBlock>("Hint").Text=buddy.SaveProblem ? "请检查存档目录" :
                BookOpen ? "点亮的礼物可以重播" : active=="Story" ? "日记保存在本机" :
                active=="Preferences" ? "双击滑杆恢复 100%" : active=="Closet" ? "配饰随套装保存，点选可取下" : active=="Home" ? "右键随时回来看看" :
                (focus ? "专注时暂停探索和游戏" : active=="Garden" ? "点风景看四季动作" : "鼠标中键打开快捷轮盘");
            Find<Button>("ComeNow").IsEnabled=!focus;
            Find<Button>("Bed").Content=buddy.Asleep ? "叫醒小冰" : "回窝睡觉";
            Find<TextBlock>("BedLine").Text=buddy.Asleep ? "嘘，小冰在做梦。" : "盖好毯子，做个甜梦。";
            Find<Image>("BedImage").Source=art.DawnLook(sleep,buddy,true);
            if(active=="Closet") Clothes();
            Find<Button>("Walk").IsEnabled=Find<Button>("Chase").IsEnabled=!focus;
            GardenDetails(focus);
            if(lastGift!=b.Latest) BuildCollection();
            RefreshFocus106(value);
        }
    }
}
