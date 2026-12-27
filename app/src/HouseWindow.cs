using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Xiaobing
{
    internal sealed partial class HouseWindow:Window
    {
        internal readonly FrameworkElement Root=Sprites.MakePanel("House.xaml");
        readonly DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Background);
        readonly Stopwatch clock=Stopwatch.StartNew();
        readonly Sprites art;
        internal readonly RoomView Board;
        internal HouseVisit V {get{return Board.Visit;}}
        Diary D {get{return V.D;}}
        HouseState Home {get{return D.House;}}
        internal Decorator EditMode {get{return Board.Edit;}}
        readonly Button[] cards=new Button[Furnishings.All];
        readonly TextBlock[] counts=new TextBlock[Furnishings.All];
        readonly Brush chosen=ColorBrush("#C4E8DC"), ordinary=ColorBrush("#F4EADA"), dark=ColorBrush("#255C50");
        static Brush ColorBrush(string s){return (Brush)new BrushConverter().ConvertFromString(s);}
        long last,toastUntil,confirmUntil=-1;
        HouseState before;
        Vector offset;
        bool album;
        bool suspended,loaded;
        string lastNote,lastDay;
        int lastTarget,lastPoints,lastLight,lastStage;
        bool lastWalking,lastWater,lastNight,lastProblem;
        internal T F<T>(string id) where T:FrameworkElement
        {
            var ctrl=Root.FindName(id) as T;
            if(ctrl==null)throw new InvalidOperationException(id);return ctrl;
        }
        internal Button Btn(string id){return F<Button>(id);}
        TextBlock Label(string id){return F<TextBlock>(id);}
        void Bind(string id,Action act){Btn(id).Click+=delegate {act();};}
        void ShowPart(string id,bool on){F<FrameworkElement>(id).Visibility=on?Visibility.Visible:Visibility.Collapsed;}
        internal HouseWindow(Sprites sprites,Companion buddy,Rect work)
        {
            art=sprites;Title="小冰的家 · 10.6.2 灵动原生版";
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;Topmost=true;
            AllowsTransparency=true;Background=Brushes.Transparent;ShowInTaskbar=false;
            WindowStartupLocation=WindowStartupLocation.Manual;
            double z=Math.Min(1,Math.Min((work.Width-16)/896,(work.Height-16)/672));
            Width=z*896;Height=z*672;Left=work.X+(work.Width-Width)/2;Top=work.Y+(work.Height-Height)/2;
            Content=z==1?(object)Root:new Viewbox{Child=Root,Stretch=Stretch.Uniform};
            Board=new RoomView(art,new HouseVisit(buddy));
            F<Grid>("Scene").Children.Add(Board);
            F<Grid>("Handle").MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e)
            {if(!e.Handled && Mouse.LeftButton==MouseButtonState.Pressed)DragMove();};
            for(int i=0;i<Furnishings.All;i++)MakeCard(i);
            Bind("Exit",Close);
            SetupHabitat();SetupWorld();
            Bind("Light",()=>{Home.Light=(Home.Light+1)%3;buddy.Save();Refresh();});
            Bind("Weather",()=>{Home.Weather=(Home.Weather+1)%HouseState.Skies.Length;buddy.Save();Refresh();});
            Bind("Edit",BeginEdit); Bind("Cancel",()=>Finish(false));Bind("Commit",()=>Finish(true));
            Bind("StoreItem",()=>{EditMode.Toggle();Refresh();});
            Bind("Undo",Undo);
            Bind("Default",()=>{EditMode.Default();Refresh();Toast("已预览初始布局，植物和相片都会保留。");});
            Bind("Quiet",()=>{Home.Quiet=!Home.Quiet;buddy.Save();Refresh();
                Toast(Home.Quiet?"我会等你点家具，再过去玩。":"闲下来时，我会自己在家里玩。");});
            Bind("Water",Tend);
            Bind("Snap",Snapshot);Bind("OpenAlbum",OpenAlbum);
            Bind("Return",Back);Bind("Prev",()=>Browse(-1));Bind("Next",()=>Browse(1));
            Board.PreviewMouseWheel+=delegate(object sender,MouseWheelEventArgs e)
            {
                if(EditMode==null || EditMode.Selected<0 || before!=null || e.Delta==0)return;
                int step=Math.Sign(e.Delta);
                bool turn=(Keyboard.Modifiers & ModifierKeys.Shift)!=0;
                ResizeItem(turn?0:step,turn?step:0);e.Handled=true;
            };
            Board.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e)
            {
                Point p=e.GetPosition(Board);e.Handled=true;
                if(EditMode!=null){if(BeginDrag(p))Board.CaptureMouse();}
                else Tap(p);
            };
            Board.MouseMove+=delegate(object sender,MouseEventArgs e)
            {
                Point p=e.GetPosition(Board);
                if(before!=null)
                {
                    if(e.LeftButton!=MouseButtonState.Pressed)EndDrag();
                    else DragTo(p);
                }
                else PointAt(p);
            };
            Board.MouseLeftButtonUp+=delegate {EndDrag();};
            Board.LostMouseCapture+=delegate {EndDrag();};
            Board.MouseLeave+=delegate {Board.Hover=-1;Board.ToolTip=null;Board.InvalidateVisual();};
            PreviewKeyDown+=Keys;
            timer.Tick+=delegate
            {
                long t=clock.ElapsedMilliseconds;
                double dt=Math.Min(.20,(t-last)*.001);last=t;
                if(toastUntil>0 && t>=toastUntil){toastUntil=0;ShowPart("Toast",false);}
                if(confirmUntil>0 && t>confirmUntil){confirmUntil=-1;Refresh();}
                if(EditMode==null && !album && !greenhouse)Tick(dt);
                else Schedule();
            };
            Loaded+=delegate {loaded=true;Schedule();};
            StateChanged+=delegate {Schedule();};
            Closed+=delegate {loaded=false;timer.Stop();clock.Stop();EndDrag();F<Image>("Print").Source=null;};
#if VERIFY
            Opacity=0;ShowActivated=false;
#endif
            Refresh();
        }
        internal void Suspend(bool paused)
        {
            suspended=paused;
            if(paused){EndDrag();timer.Stop();clock.Stop();}
            else{clock.Start();last=clock.ElapsedMilliseconds;Refresh();}
        }
        // Static pages only need a tick to expire a visible hint. Edits and
        // album navigation are driven by input, not a repeating render loop.
        internal int Cadence
        {
            get
            {
                if(suspended || WindowState==WindowState.Minimized)return 0;
                int anim=D.Link.Quality==0?50:D.Link.Quality==3?11:D.Link.Quality==2?20:33;
                if(Exploring)return landscape.Fast ? anim : 72;
                if(EditMode!=null || album || greenhouse)
                    return toastUntil>0 || confirmUntil>0 ? 150 : 0;
                return V.Walking || V.Motion!=Move.Idle || V.BusyWater ? anim : 90;
            }
        }
        void Schedule()
        {
            if(!loaded)return;
            int interval=Cadence;
            if(interval==0){timer.Stop();return;}
            if(timer.Interval.TotalMilliseconds!=interval)timer.Interval=TimeSpan.FromMilliseconds(interval);
            if(!timer.IsEnabled){last=clock.ElapsedMilliseconds;timer.Start();}
        }
        internal void Tick(double dt)
        {
            if(Exploring){landscape.Advance(dt);Schedule();return;}
            V.Advance(dt);
            if(V.PhotoDue){V.PhotoDue=false;Snapshot();}
            if(V.Note!=lastNote || V.Target!=lastTarget || V.Walking!=lastWalking || V.BusyWater!=lastWater ||
               D.Points!=lastPoints || Home.Light!=lastLight || Home.Stage!=lastStage || D.Through!=lastDay || lastSky!=Home.Sky(V.Buddy.Season) ||
               V.Buddy.Night!=lastNight || V.Buddy.SaveProblem!=lastProblem)Refresh();
            else {Schedule();Board.InvalidateVisual();}
        }
        void PointAt(Point p)
        {
            int i=Board.Pick(p);bool pet=Board.OnPet(p);
            if(pet && (i<0 || i==7 || i==V.Target)) i=-2;
            if(i==Board.Hover)return;
            Board.Hover=i;
            Board.Cursor=i==-2?Cursors.Hand:i<0?Cursors.Arrow:EditMode==null?Cursors.Hand:Cursors.SizeAll;
            Board.ToolTip=i==-2?"摸摸小冰":i<0?null:Furnishings.Names[i]+"  ·  "+(EditMode==null?Furnishings.Tips[i]:"拖动摆放");
            Board.InvalidateVisual();
        }
        internal void Tap(Point p)
        {
            if(album || greenhouse || EditMode!=null || V.BusyWater)return;
            int i=Board.Pick(p);
            if(Board.OnPet(p) && (i<0 || i==7 || i==V.Target)){V.Pet();V.Buddy.RoomPat();}
            else if(i>=0)V.Go(i,true);
            else if(p.Y>=305)V.Stroll(p);
            else V.Note="试着点一下窗户，或者点地板叫我过去。";
            confirmUntil=-1;Board.Hover=-1;Refresh();
        }
        void Tend()
        {
            if(!Home.Visible(6,D.Points)){BeginEdit();Choose(6);return;}
            if(Home.PlantStage==4)
            {
                if(clock.ElapsedMilliseconds>confirmUntil)
                {
                    confirmUntil=clock.ElapsedMilliseconds+5300;
                    Toast("再点一次「确认换种」会收起这朵花，留下开花记录，重新播种。",5200);
                }
                else
                {
                    Garden.Sow(Home);V.Buddy.Save();confirmUntil=-1;Toast("新种子住进花盆啦，开花次数还在。");
                }
            }
            else if(!V.BusyWater && Garden.CanWater(D))V.Go(6,true);
            Refresh();
        }
        internal void Toast(string text,int length=2100)
        {
            Label("Hint").Text=text;toastUntil=clock.ElapsedMilliseconds+length;ShowPart("Toast",true);Schedule();
        }
        void MakeCard(int i)
        {
            var stack=new StackPanel();
            var icon=new Image{Width=45,Height=43,Stretch=Stretch.Uniform};
            stack.Children.Add(icon);
            stack.Children.Add(new TextBlock{Text=Furnishings.Names[i],FontSize=12,Margin=new Thickness(0,3,0,0),HorizontalAlignment=HorizontalAlignment.Center});
            var count=new TextBlock{FontSize=10.5,FontWeight=FontWeights.Normal,Foreground=dark,Margin=new Thickness(0,1,0,0),HorizontalAlignment=HorizontalAlignment.Center};
            counts[i]=count;stack.Children.Add(count);
            var btn=new Button{Content=stack,Padding=new Thickness(0),Height=94,Margin=new Thickness(2,0,2,0)};
            cards[i]=btn;
            btn.Click+=delegate {Choose(i);};
            F<UniformGrid>("Inventory").Children.Add(btn);
        }
        internal void BeginEdit()
        {
            if(V.BusyWater){Toast("等我浇完水再布置吧。");return;}
            EndDrag();Board.Edit=new Decorator(D);V.Idle();confirmUntil=-1;
            Board.Hover=-1;Board.ToolTip=null;Board.Cursor=Cursors.Arrow;
            ShowPart("Toast",false);Refresh();
        }
        void Finish(bool save)
        {
            EndDrag();if(EditMode==null)return;
            bool changed=save && EditMode.Commit();Board.Edit=null;
            if(changed)V.Buddy.Save();
            V.Here=new Point(431,411);V.Idle();
            V.Note=changed?"喜欢新布置！点一件家具，我们一起试试吧。":"点家具和我玩，点地板叫我过去。";
            Board.Hover=-1;Board.ToolTip=null;Board.Cursor=Cursors.Arrow;
            ShowPart("Toast",false);Refresh();
            if(changed)Toast(V.Buddy.SaveProblem?"布局暂时只在本次生效，请检查存档目录。":"新布置已保存");
        }
        void Undo(){EndDrag();if(EditMode!=null){EditMode.Undo();Refresh();}}
        internal void Choose(int i)
        {
            if(EditMode==null)return;
            if(!EditMode.Select(i)){Toast("亲密度达到 "+Furnishings.Need[i]+" 点就可以摆放"+Furnishings.Names[i]+"。");return;}
            if(!EditMode.Draft.Visible(i,D.Points))EditMode.Toggle();
            Refresh();
        }
        internal bool BeginDrag(Point p)
        {
            int i=Board.Pick(p);
            if(!EditMode.Select(i)){EditMode.Selected=-1;Refresh();return false;}
            before=EditMode.Draft.Copy();
            offset=p-new Point(before.Px(i),before.Py(i));Refresh();return true;
        }
        internal void DragTo(Point p)
        {
            if(before==null)return;
            EditMode.Move(p.X-offset.X,p.Y-offset.Y);Board.InvalidateVisual();
        }
        internal void EndDrag()
        {
            if(before==null)return;
            if(EditMode!=null)EditMode.Record(before);
            before=null;
            if(Board.IsMouseCaptured)Board.ReleaseMouseCapture();
            Refresh();
        }
        void Keys(object sender,KeyEventArgs e)
        {
            if(e.Key==Key.Escape)
            {e.Handled=true;if(Exploring)BackInside();else if(greenhouse)CloseGarden();else if(album)Back();else if(EditMode!=null)Finish(false);else Close();return;}
            if(album && (e.Key==Key.Left || e.Key==Key.Right)){e.Handled=true;Browse(e.Key==Key.Left?-1:1);return;}
            if(EditMode==null)return;
            if(e.Key==Key.Z && (Keyboard.Modifiers&ModifierKeys.Control)!=0){e.Handled=true;Undo();return;}
            int i=EditMode.Selected;
            if(before!=null || !Board.Plan.Visible(i,D.Points))return;
            int step=(Keyboard.Modifiers&ModifierKeys.Shift)!=0?12:2;
            int dx=e.Key==Key.Left?-step:e.Key==Key.Right?step:0;
            int dy=e.Key==Key.Up?-step:e.Key==Key.Down?step:0;
            if(dx==0 && dy==0)return;
            e.Handled=true;
            var previous=Board.Plan.Copy();
            EditMode.Move(previous.Px(i)+dx,previous.Py(i)+dy);EditMode.Record(previous);Refresh();
        }
        internal void Refresh()
        {
            Schedule();
            lastNote=V.Note;lastTarget=V.Target;lastWalking=V.Walking;lastWater=V.BusyWater;
            lastPoints=D.Points;lastLight=Home.Light;lastStage=Home.Stage;lastDay=D.Through;
            lastNight=V.Buddy.Night;lastProblem=V.Buddy.SaveProblem;
            lastSky=Home.Sky(V.Buddy.Season);
            bool edit=EditMode!=null;
            ShowPart("Rooms",!album && !edit);ShowPart("Greenhouse",greenhouse);
            F<Grid>("NormalBar").IsEnabled=!greenhouse;
            F<StackPanel>("NormalTools").IsEnabled=!greenhouse;
            F<StackPanel>("Rooms").IsEnabled=!greenhouse && !V.BusyWater;
            ShowPart("Exit",!edit);ShowPart("NormalBar",!album && !edit && !Exploring);ShowPart("NormalTools",!album && !edit && !Exploring);
            ShowPart("EditTools",edit);ShowPart("Inventory",edit);
            ShowPart("Album",album);ShowPart("AlbumBar",album);ShowPart("Scene",!album && !Exploring);
            ShowPart("WorldBar",Exploring);ShowPart("WorldTabs",Exploring);ShowPart("Terrace",Exploring);ShowPart("Explore",!Exploring);
            Label("Heading").Text=album?"家园相册":edit?"布置小屋":"小冰的家";
            Board.InvalidateVisual();
            if(album){Label("Subhead").Text="小冰的家  /  "+photos.Length+" 张";return;}
            if(edit)
            {
                int sel=EditMode.Selected;
                var h=Board.Plan;bool present=h.Visible(sel,D.Points);
                Label("Subhead").Text=sel<0?"拖动家具  ·  方向键微调":Furnishings.Names[sel]+"  ·  "+(100+h.Poses.Scale[sel]*10)+"%  ·  "+h.Angle(sel)+"°";
                Btn("TurnLeft").IsEnabled=present && h.Poses.Turn[sel]>-3;
                Btn("TurnRight").IsEnabled=present && h.Poses.Turn[sel]<3;
                Btn("Shrink").IsEnabled=present && h.Poses.Scale[sel]>-3;
                Btn("Enlarge").IsEnabled=present && h.Poses.Scale[sel]<3;
                Btn("Undo").IsEnabled=EditMode.CanUndo;
                Btn("StoreItem").IsEnabled=sel>=0;
                Btn("StoreItem").Content=sel<0 || present?"收起":"摆放";
                for(int i=0;i<cards.Length;i++)
                {
                    var btn=cards[i];bool ok=D.Points>=Furnishings.Need[i];
                    var image=(Image)((StackPanel)btn.Content).Children[0];
                    image.Source=art.Interior.Icon(i,h);image.Opacity=ok?1:.44;
                    btn.Background=sel==i?chosen:ordinary;btn.BorderBrush=sel==i?dark:Brushes.Transparent;
                    btn.ToolTip=ok?Furnishings.Tips[i]:"需要 "+Furnishings.Need[i]+" 点亲密度，当前 "+D.Points+" 点";
                    counts[i].Text=!ok?Furnishings.Need[i]+" 点":h.Visible(i,D.Points)?sel==i?"已选中":"已摆放":"点我摆放";
                }
                return;
            }
            Label("Subhead").Text="";
            for(int i=0;i<3;i++)
            {
                var tab=Btn("Room"+i);
                tab.Background=!Exploring && i==Garden.Active?dark:ordinary;tab.Foreground=!Exploring && i==Garden.Active?Brushes.White:dark;
            }
            if(Exploring){WorldLabels();return;}
            Label("Day").Text=Companion.Seasons[V.Buddy.Season]+"  ·  相伴第 "+D.Days+" 天  ·  亲密度 "+D.Points;
            Btn("Light").Content="光线  "+HouseState.Lamps[Home.Light];
            Btn("Weather").Content=(Home.Weather==5?"流转  ":"窗外  ")+HouseState.Skies[Home.Weather==5?lastSky:Home.Weather];
            Btn("Quiet").Content=Home.Quiet?"等你来玩":"自由活动";
            Label("State").Text=V.State;
            Label("Note").Text=V.Buddy.SaveProblem?"存档暂时无法写入，请检查「小冰的记忆」文件夹。":V.Note;
            F<Image>("Flower").Source=art.Interior.Icon(6,Home);
            int stage=Home.PlantStage;
            Label("Plant").Text=Garden.Species+"  ·  "+(stage==4?(Garden.Plant==3?"成熟":"盛开"):Garden.Growth(Home))+"   "+stage+" / 4";
            bool inRoom=Home.Visible(6,D.Points),mature=stage==4,can=Garden.CanWater(D);
            Label("PlantStatus").Text=!inRoom?"花盆已收起":mature?"累计收获 "+Garden.Harvests(Home)+" 次":V.BusyWater?"小冰来浇水啦":can?"今日可浇水  ·  亲密度 +2":"今天浇过啦，明天见";
            Btn("Water").Content=!inRoom?"摆花盆":mature?confirmUntil>=0?"确认换种":"再种一盆":V.BusyWater?"浇水中":can?"浇水":"已浇水";
            Btn("Water").IsEnabled=!inRoom || mature || can&&!V.BusyWater;
            Btn("Garden").IsEnabled=Btn("Edit").IsEnabled=!V.BusyWater;
        }
    }
}
