using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Interop;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using Draw = System.Drawing;

namespace Xiaobing
{
    internal sealed partial class Desktop : Window
    {
        readonly Stopwatch watch = Stopwatch.StartNew();
        readonly DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Background);
        readonly PetView view = new PetView();
        readonly Sprites art = new Sprites();
        readonly Companion buddy;
        readonly Storage storage;
        readonly Excursion trip=new Excursion();
        readonly Visit visit=new Visit();
        bool visitSaved;
        long clockRefresh,hoverSince=-1,visitAfter;
        Move tap=Move.Wave;
        internal bool Visiting { get { return visit.Active; } }
        bool chaseNext=true;
        internal bool Out { get { return trip.Active; } }
        internal Companion Buddy { get { return buddy; } }
        internal PetView View { get { return view; } }
        internal Panel Controls { get; private set; }
        Window menu;
        internal HouseWindow House {get;private set;}
        internal StudioWindow Studio {get;private set;}
        internal GardenWindow Court { get; private set; }
        int seasonalChase=-1;
        Forms.NotifyIcon tray;
        Forms.ContextMenuStrip trayMenu;
        Draw.Icon trayPicture;
        int size = 2;
        double dpiX = 1, dpiY = 1;
        bool bodyDown, closing, dragging;
        double grabX, grabY;
        Draw.Point press, lastTripPointer;
        long Now { get { return watch.ElapsedMilliseconds; } }

        internal Desktop(Storage shared=null)
        {
            Title = Companion.Caption;
#if VERIFY
            string folder = "smoke-" + Guid.NewGuid().ToString("N");
#else
            string folder = "小冰的记忆";
#endif
            storage = shared??new Storage(System.IO.Path.Combine(InstallLocation.Root,folder));
            var book=storage.Open(DateTime.Now);
            book.EnsureCare();book.EnsureLife();
            if(shared==null && !storage.Error && !book.Dawn.GuideSeen)storage.Save(book);
            size=book.SizeIndex;
            buddy=new Companion(book,SaveBook);
            buddy.SaveProblem=storage.Error;
            buddy.LocalTime(DateTime.Now,Now);buddy.RestoreClock(DateTime.UtcNow,Now);
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            ShowActivated = false;
            Topmost = true;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.Manual;
            SizeToFox();
            Content = view;
            view.OpenChat=delegate {OpenStudio(0);};
            view.QuickReply=delegate {OpenExtra(107);};
            view.Draw(art.DawnLook(new Frame(0,0),buddy,false), "");
            view.Fox.MouseLeftButtonDown += OnDown;
            view.Fox.MouseDown+=delegate(object sender,MouseButtonEventArgs e){
                if(e.ChangedButton==MouseButton.Middle){e.Handled=true;LetGo();OpenExtra(9);}
                if(e.ChangedButton==MouseButton.Right)RememberPerch();
            };
            view.Fox.MouseLeftButtonUp += OnUp;
            view.Fox.MouseMove += MouseMotion;
            view.Fox.LostMouseCapture += delegate { if (!view.Fox.IsMouseCaptured) CancelPointer1053(); };
            view.Fox.MouseRightButtonUp += delegate(object sender, MouseButtonEventArgs e)
            {
                LetGo(); OpenMenu(); e.Handled = true;
            };
            SourceInitialized += delegate
            {
                var handle = (HwndSource)PresentationSource.FromVisual(this);
                var m = handle.CompositionTarget.TransformToDevice;
                dpiX = m.M11; dpiY = m.M22;
                handle.AddHook(WindowMessage);
#if !VERIFY
                SetCallKey(book.Link.Key);
                sessionRegistered=WTSRegisterSessionNotification(handle.Handle,0);
#endif
                if(book.HasPosition)
                {
                    Left=book.AnchorX-Width/2; Top=book.AnchorY-Height;
                    KeepOnScreen();
                }
                else GoHome();
                bool firstDisplay=book.Displays==null;
                RestoreDisplay();
                if((firstDisplay || book.NewLife) && !storage.Error)SaveBook();
            };
            timer.Interval = TimeSpan.FromMilliseconds(33);
            timer.Tick += delegate { if(!sync || Now-lastRender>=27)Step(); };
            Loaded += delegate
            {
                if(started)return;
                started=true;
#if !VERIFY
                if(buddy.TouchEnabled102)art.StartWarm102();
#endif
                AddTray();
                string hello=buddy.BondHello(Now);
                bool greet=!String.IsNullOrEmpty(hello) && !book.MutedInvites && !buddy.Working && buddy.FocusEnd==0;
                buddy.Play(greet?buddy.BondWelcome:buddy.LifeEnabled && !book.MutedInvites && !buddy.Working ? Move.Beg : Move.Wave,Now);
                if(storage.Error) buddy.Say(storage.ReadOnly?"存档已保护，请检查占用或查看备份":"存档不可用，请检查文件夹",Now,6500,true);
                else if(storage.BackupFailed)buddy.Say("自动备份未完成 · 查看贴心设置",Now,6500,true);
                else buddy.Say(book.Reminder ? "实验计时已到 · 右键看书桌" : greet?hello:"右键打开菜单，中键唤出轮盘",Now,4700,false);
#if !VERIFY
                if(!storage.Error && !storage.BackupFailed && !book.Snow.SkipWelcome && book.Seven.Motion && !book.Reminder && buddy.FocusEnd==0 && !buddy.Working)Welcome100();
#endif
                Step();
                timer.Start();
#if !VERIFY
                pendingGuide=shared==null && !storage.Error && !book.Dawn.GuideSeen && Array.IndexOf(Environment.GetCommandLineArgs(),"--home")<0;
#endif
#if !VERIFY
                if(Array.IndexOf(Environment.GetCommandLineArgs(),"--home")>=0)
                    Dispatcher.BeginInvoke(new Action(delegate {if(!Away)OpenHouse();}));
#endif
            };
        }

        IntPtr WindowMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if(msg==0x312 && wParam.ToInt32()==CallId){handled=true;Dispatcher.BeginInvoke(new Action(CallByKey));return IntPtr.Zero;}
            // Keep the foreground application focused when the fox is touched.
            if(msg==0x02B1 && (wParam.ToInt64()==7 || wParam.ToInt64()==8))
            {
                bool hide=wParam.ToInt64()==7;
                Dispatcher.BeginInvoke(new Action(()=>SessionRest(hide)));
            }
            if(msg==0x02E0)Dispatcher.BeginInvoke(new Action(RefreshScale));
            if (msg == 0x0021) { handled = true; return (IntPtr)3; } // WM_MOUSEACTIVATE, MA_NOACTIVATE
            if ((msg == 0x007e || (msg == 0x001a && wParam.ToInt64()==47)) && !closing)
                Dispatcher.BeginInvoke(new Action(delegate { if (!closing && !retired){RefreshScale();if(Settings!=null)Settings.LoadDisplays();nextSample=0;} }));
            return IntPtr.Zero;
        }

        void SizeToFox()
        {
            view.SetScale(Panel.Percent(buddy.Book,size)/100.0);
            Width = view.Width; Height = view.Height;
        }
        internal static double Clamp(double value, double lo, double hi)
        {
            return Math.Max(lo,Math.Min(hi,value));
        }
        Rect WorkArea(Forms.Screen screen)
        {
            Draw.Rectangle a = screen.WorkingArea;
            return new Rect(a.Left/dpiX, a.Top/dpiY, a.Width/dpiX, a.Height/dpiY);
        }
        Rect NearPet()
        {
            return WorkArea(Forms.Screen.FromPoint(new Draw.Point((int)((Left+Width/2)*dpiX),
                (int)((Top+Height*0.65)*dpiY))));
        }
        void Fit(double x, double y, Rect area)
        {
            Left = Clamp(x,area.Left,area.Right-Width);
            Top = Clamp(y,area.Top,area.Bottom-Height);
        }
        void GoHome()
        {
            Rect a = WorkArea(Forms.Screen.PrimaryScreen);
            // Reserve the corner itself for the in-app pet or desktop notifications.
            Fit(a.Right - Width - Math.Min(185,a.Width*0.14), a.Bottom-Height-12,a);
        }
        void SaveBook()
        {
            if(retired)return;
            storage.Save(buddy.Book);
            buddy.SaveProblem=storage.Error;
        }
        void SavePlace()
        {
            var book=buddy.Book;
            book.HasPosition=true; book.SizeIndex=size;
            book.AnchorX=Left+Width/2; book.AnchorY=Top+Height;
            RememberDisplay();
            SaveBook();
        }
        void KeepOnScreen() { InterruptWalk(); Fit(Left,Top,NearPet()); }
        bool scaling;
        double zoomCenter,zoomFoot;
        Rect zoomArea;
        void PreviewScale(int p)
        {
            if(retired || closing)return;
            p=(int)Clamp(p,40,180);
            if(Panel.Percent(buddy.Book,size)==p)return;
            if(!scaling){
                scaling=true;zoomCenter=Left+Width/2;zoomFoot=Top+Height;zoomArea=NearPet();
            }
            size=Panel.Nearest(p);
            buddy.Book.SizeIndex=size;
            buddy.D8.ScalePercent=p;
            SizeToFox();
            Fit(zoomCenter-Width/2,zoomFoot-Height,zoomArea);
        }
        void CommitScale()
        {
            if(!scaling)return;
            scaling=false;
            if(!retired)SavePlace();
        }
        internal void Zoom(int newSize)
        {
            PreviewScale(Panel.Presets[newSize]);CommitScale();
        }

        void OnDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            DismissMenu();
            if(buddy.Inviting && buddy.FocusEnd==0 && Studio==null && House==null){OpenGame(GameKind.Ball);return;}
            Point p = e.GetPosition(view.Fox);
            SurfacePress(p.X*Sprites.W/view.Fox.Width,p.Y*Sprites.H/view.Fox.Height,e.ClickCount,Forms.Cursor.Position);
            if ((faceDown95 || buddy.Stroking || bodyDown) && !view.Fox.CaptureMouse()) CancelPointer1053();
        }

        Move ZoneAt(double x,double y)
        {
            return buddy.TouchEnabled102?TouchMap102.Action(SpotAt102(x,y)):ClassicZone(lastClassicFrame,lastClassicSuit,x,y);
        }
        internal void SurfacePress(double x,double y,int clicks,Draw.Point at)
        {
            Press(x,y,clicks,at,ZoneAt(x,y));
        }
        internal void Press(double x,double y,int clicks,Draw.Point at,Move? displayZone=null)
        {
            EndIntro100();if(toy100!=0){toy100=0;return;}
            InterruptWalk();StopPlay();long t=Now;BeginTouch(x,y,at,t);buddy.StartHand(x,y,t);
            visitAfter=Now+2900; hoverSince=-1;
            if (buddy.Asleep) { buddy.Play(Move.Wake,t);buddy.AnswerTap(Move.Wake,t);Step();return; }
            var contact=displayZone??Companion.Touch(x,y);
            if(clicks%2==0 && (contact==Move.Wave || contact==Move.Belly)) { buddy.Play(Move.Jump,t);buddy.AnswerTap(Move.Jump,t);Step();return; }
            gestureBlocked=false;tap=contact;
            if(tap==Move.Cheek)tap=Move.Squeeze;
            press=at;Hand95(x,y,tap,t);Press102(x,y,t);
            if (tap==Move.Rub){buddy.PetDown(t);buddy.AnswerTap(tap,t);}
            else if(tap==Move.EarLeft || tap==Move.EarRight || tap==Move.Squeeze || tap==Move.Chin || tap==Move.Sniff)
            {buddy.Play(tap,t);buddy.AnswerTap(tap,t);}
            else
            {
                bodyDown = true;
                if(tap==Move.Hold){if(pad100==0){buddy.Play(Move.Hold,t);buddy.AnswerTap(tap,t);}else buddy.Hind102(t);}
                press = at;
                grabX = at.X / dpiX - Left;
                grabY = at.Y / dpiY - Top;
            }
            buddy.Touch95(tap,t);buddy.Tap100(tap,side95,t);
            if(buddy.TouchEnabled102 && buddy.Pointer102.Ears())buddy.NativeEgg(3,t);
            Step();
        }

        void MouseMotion(object sender, MouseEventArgs e)
        {
            if ((buddy.Stroking || faceDown95 || bodyDown) && e.LeftButton == MouseButtonState.Pressed)
                TrackPointer1053(Forms.Cursor.Position);
            else if (!view.Fox.IsMouseCaptured)
            {
                Point pos = e.GetPosition(view.Fox);
                Move zone=ZoneAt(pos.X*Sprites.W/view.Fox.Width,pos.Y*Sprites.H/view.Fox.Height);
                bool head=zone!=Move.Wave && zone!=Move.Belly && zone!=Move.Tail;
                view.Fox.Cursor = (head || buddy.Asleep || Locked) ? Cursors.Hand : Cursors.SizeAll;
            }
        }

        internal void Slide(Draw.Point at)
        {
            DragPointer1053(at);
        }
        void OnUp(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            FinishPointer1053(Forms.Cursor.Position);
        }
        internal void Lift()
        {
            if (bodyDown && !dragging && !gestureBlocked && !buddy.BodyHandled && tap!=Move.Hold)
            {
                if(tap==Move.Expect)AccessoryTap110(Now);
                else if(tap==Move.BackRub)buddy.Back102(Now);
                else if(tap==Move.Wave && buddy.Pointer102.Hit==Spot102.Scarf && buddy.Pointer102.Reach>=5)buddy.Play(Move.Scarf,Now);
                else if(tap==Move.Wave) buddy.HighFive(Now);
                else buddy.Play(tap,Now);
                if(tap!=Move.Expect && (tap!=Move.Wave || buddy.Action!=Move.Scarf))buddy.AnswerTap(tap,Now);
            }
            LetGo();
        }
        void LetGo()
        {
            bool wasTouch=faceDown95 || bodyDown;
            if(faceDown95 && tap==Move.Squeeze){release100=Now;activeThrough=Now+650;}
            faceDown95=false;
            bool wasDragging=dragging;bool wasLeading=LeadingPaw;LeadingPaw=false;
            bool dizzy=dragging && buddy.Swaying;
            if(dragging){view.Motion.Drop(Top,NearPet().Bottom-Height);SavePlace();}
            dragging = false; bodyDown = false;
            if(wasTouch)buddy.Busy=Away || Extra!=null || Journal!=null || Settings!=null || menu!=null || Court!=null || Studio!=null || House!=null;
            buddy.Release(Now);
            if(dizzy && buddy.Action==Move.Land)buddy.DizzyAfterLanding(Now);
            else if(wasDragging && buddy.Action==Move.Land)buddy.Straighten95(Now);
            buddy.Swaying=false;
            if(wasLeading){SavePlace();buddy.RestPaw(Now);if(buddy.Book.Link.Echo)buddy.Say("走到这里，歇一歇吧",Now,2100,false);}
            Release102(wasLeading,wasDragging,Now);
            if (view.Fox.IsMouseCaptured) view.Fox.ReleaseMouseCapture();
            if(wasDragging && !dizzy)DropGlide();
        }

        internal void SeasonScene()
        {
            int s=buddy.Season;
            if(!Locked && (s==0 || s==2))
            {
                StartWalk(true);
                if(trip.Active) {seasonalChase=s;return;}
            }
            buddy.Play(buddy.SeasonMove,Now);
        }
        internal void OpenHouse()
        {
            if(Extra!=null){Extra.Activate();return;}
            StopPlay();
            if(Journal!=null){Journal.Activate();return;}
            if(Settings!=null){Settings.Activate();return;}
            if(closing)return;
            if(House!=null){House.Activate();return;}
            if(Court!=null){Court.Activate();return;}
            if(Studio!=null){Studio.Activate();return;}
            DismissMenu();InterruptWalk();buddy.Busy=true;
            House=new HouseWindow(art,buddy,NearPet()){Owner=this};
            House.Closed+=delegate {var exited=House;House=null;buddy.Busy=false;buddy.Contact(Now);LeaveWorld(exited);};
            House.Show();
#if !VERIFY
            House.Activate();
#endif
        }
        internal void OpenStudio(int tab)
        {
            if(Extra!=null){Extra.Activate();return;}
            StopPlay();
            if(Journal!=null){Journal.Activate();return;}
            if(Settings!=null){Settings.Activate();return;}
            if(closing)return;
            if(House!=null){House.Activate();return;}
            if(Court!=null){Court.Activate();return;}
            if(Studio!=null){Studio.Activate();Studio.Page(tab);return;}
            DismissMenu();InterruptWalk();buddy.Busy=true;
            Studio=new StudioWindow(art,buddy,()=>Now,NearPet(),tab){Owner=this};
            Studio.Closed+=delegate {Studio=null;buddy.Busy=false;buddy.Contact(Now);};
            Studio.Show();
#if !VERIFY
            Studio.Activate();
#endif
        }
        internal void OpenGame(GameKind kind)
        {
            if(Extra!=null){Extra.Activate();return;}
            StopPlay();
            if(Journal!=null){Journal.Activate();return;}
            if(Settings!=null){Settings.Activate();return;}
            if(closing || buddy.FocusEnd!=0 || Studio!=null || House!=null) return;
            if(Court!=null) {Court.Activate();return;}
            DismissMenu(); InterruptWalk();
            buddy.Busy=true;
            Court=new GardenWindow(art,buddy,() => Now,kind,NearPet()) { Owner=this };
            Court.Closed+=delegate
            {
                bool choose=Court.ChooseAnother;
                Court=null; buddy.Busy=false; buddy.Contact(Now);
                if(choose && !closing)
                {
                    OpenMenu(); if(Controls!=null) Controls.OpenGarden();
                }
            };
            Court.Show();
        }
        internal void StartWalk(bool chase)
        {
            if(Locked){buddy.Say("位置已锁定 · 右键设置解锁",Now,2600,true);return;}
            if(menu!=null || bodyDown || buddy.Stroking || buddy.FocusEnd!=0 || trip.Active || visit.Active) return;
            long t=Now;
            if(!trip.Start(Left,Width,GlideArea(),view.Scale,chase,t,buddy.Book.Seven.Motion,buddy.Pace102(t)))
            {
                buddy.Contact(t);
                buddy.Say("这边有一点挤，挪挪我吧",t,2000,false); return;
            }
            if(buddy.Follow) lastTripPointer=Forms.Cursor.Position;
            buddy.Book.Page.Trips++;
            buddy.Book.Page.Portrait(new Frame(chase?4:1,chase?2:3),buddy.Book.Wear,false,false,false,buddy);
            buddy.Save(); buddy.Trip(true,t);
        }
        Point CursorLocation()
        {
            var point=Forms.Cursor.Position;
            return new Point(point.X/dpiX,point.Y/dpiY);
        }
        internal void CallFox()
        {
            if(Locked){buddy.Say("位置已锁定 · 右键设置解锁",Now,2600,true);return;}
            if(buddy.FocusEnd!=0 || menu!=null || trip.Active || visit.Active) return;
            if(buddy.Asleep) buddy.Play(Move.Wake,Now);
            buddy.RescheduleCuddle(Now);
            BeginVisit(false,Now);
        }
        void BeginVisit(bool avoid,long t,bool automatic=false)
        {
            Point mouse=CursorLocation();
            if(!visit.Begin(avoid,new Rect(Left,Top,Width,Height),automatic?GlideArea():NearPet(),mouse,view.Scale,t))
            {
                if(!avoid && !automatic) buddy.Say("到我这块屏幕来吧",t,1500,false);
                return;
            }
            visitSaved=false;
            if(!avoid) buddy.Trip(true,t);
            hoverSince=-1; view.SetGift(null);
        }
        void InterruptWalk()
        {
            StopGlide();
            hoverSince=-1;
            if(visit.Active)
            {
                if(visit.Playful){Left=visit.Home.X;Top=visit.Home.Y;}
                visit.Active=false;
                if(!visit.Avoid) buddy.Trip(false,Now);
                buddy.Contact(Now); visitAfter=Now+2900;
            }
            if(!trip.Active) return;
            seasonalChase=-1; trip.Cancel(); buddy.Trip(false,Now); buddy.Contact(Now);
            view.Snow(null,0,0,0);
        }

        void RenderPose(Frame shown,string line,bool bed)
        {
            long now=Now;
            if(!buddy.Talk && Opening100)line="";
            if(menu==null) { buddy.PhotoFrame=shown; buddy.PhotoBed=bed; }
            Frame95(now);
            var snow=Input100(now);
            Feedback102(ref shown,now);
            Choose102(ref shown,snow,now);
            view.AnimateIdle=buddy.Book.Seven.Motion && !buddy.Busy && !snow.Opening;
            view.HomeScene(buddy.AtHome(now),art);
            view.Prepare(shown,buddy.Book.Link.Soft && buddy.Book.Seven.Motion,buddy.Eyes.Current,now);
            view.jumpTrack102=useInk102 && ink.move==Move.Jump && shown.Row==4;
            if(view.jumpTrack102){
                view.jumpHeight102=Math.Min(0,ink.arc);
                view.jumpTilt102=3.6*Math.Sin(Math.PI*ink.phase/7.5);
            }
            view.SuitMotion(buddy,shown,now,useInk102 && ink.walk);
            view.ClassicMotion(snow,now,faceDown95?offset95:0,faceDown95?up95:0,buddy.Book.Seven.Motion);
            view.Express(buddy,line,now,Left,line.Length==0?Rect.Empty:NearPet(),shown);
            view.Draw(BloomOverlay(ClassicFrame(shown,bed,now,snow),now),line);
            view.Animate(buddy.Action,Now,buddy.Age(Now));
        }
        bool VisitFrame(long t)
        {
            if(!visit.Active) return false;
            Point mouse=visit.Avoid ? CursorLocation() : new Point();
            visit.Advance(mouse,t);
            Left=visit.Position.X; Top=visit.Position.Y;
            if(!visit.Active)
            {
                visitAfter=t+2000;
                if(!visit.Avoid)
                {
                    buddy.Trip(false,t);
                    if(visitSaved && buddy.Book.Points>=100)buddy.ReturnHug(t);
                }
                return false;
            }
            if(!visitSaved && visit.Nuzzled)
            {
                visitSaved=true; buddy.Book.Page.Record(Move.Nuzzle,buddy.Book.Wear,false,false,buddy); buddy.Save();
            }
            if(visit.Avoid)
            {
                // Timers and sleep keep advancing even if someone leaves the mouse parked.
                buddy.BlockDress105=true;
                var f=buddy.Tick(t,null,null);
                string text=buddy.Line(t);
                RenderPose(buddy.Asleep || buddy.Action!=Move.Idle ? f : visit.Pose,text,buddy.InBed);
            }
            else RenderPose(visit.Pose,"",false);
            return true;
        }

        void Step()
        {
            // Recover if Windows delivered the button-up to another window
            // while the fox was being stroked or dragged beyond a screen edge.
            if ((faceDown95 || bodyDown || buddy.Stroking) && view.Fox.IsMouseCaptured &&
                (Forms.Control.MouseButtons & Forms.MouseButtons.Left) == 0)
                FinishPointer1053(Forms.Cursor.Position);
            if(retired || closing)return;
            long t = Now;lastRender=t;
            if(t>=nextSample)PollView(t,DateTime.UtcNow);
            buddy.Busy=Away || Extra!=null || Journal!=null || Settings!=null || menu!=null || bodyDown || faceDown95 || Court!=null || Studio!=null || House!=null;
            if(t>=clockRefresh)
            {
                clockRefresh=t+1000;
                MaintainTimers(t,DateTime.UtcNow);
            }
            if(Away){EndIntro100();toy100=0;cursorPass.Reset();buddy.ForgetNear95();return;}
            Draw.Point screen = Forms.Cursor.Position;
            Adapt(t,screen);
            if(Intro100(t))return;
            if(pendingGuide)TryGuide();
            Sample100(t);
            WorldTick(t);Lead(t);PointerStep102(t);
            if(bodyDown && !dragging && !gestureBlocked && !ScarfTug1053){buddy.HoldBody(tap,t-downAt,t);buddy.StillBody(tap,t-downAt,t);}
            if(StepPlay(t))return;
            if(StepGlide(t))return;
            if(VisitFrame(t)) return;
            if(trip.Active && buddy.Follow)
            {
                // Walking under a stationary cursor (e.g. the button just clicked)
                // is different from someone reaching for the moving fox.
                var cursor=screen;
                if(view.Fox.IsMouseOver && (Math.Abs(cursor.X-lastTripPointer.X)+Math.Abs(cursor.Y-lastTripPointer.Y)>2))
                    InterruptWalk();
                lastTripPointer=cursor;
            }
            if(trip.Active)
            {
                trip.Update(t,buddy.TouchEnabled102 && buddy.D8.Theme!=0);
                Left=trip.X;
                var toy=seasonalChase==0 ? art.Toys[2] : seasonalChase==2 ? art.Toys[5] : art.Gifts[0];
                view.Snow(trip.SnowVisible ? toy : null,trip.SnowX,trip.SnowY,trip.Angle);
                if(trip.Active)
                {
                    RenderPose(trip.Pose,"",false); view.SetGift(null); return;
                }
                buddy.Trip(false,t);
                if(seasonalChase<0 && buddy.D8.Details && !buddy.Book.MutedInvites){
                    brakeLeft102=!trip.OutboundLeft;
                    buddy.EndWalk(t);
                }
                if(seasonalChase>=0) {buddy.Play((Move)((int)Move.Spring+seasonalChase),t); seasonalChase=-1;}
            }
            double? x = null, y = null;
            if (toy100==0 && buddy.NeedsCursor && !bodyDown && menu == null)
            {
                // Express the cursor in native sprite units relative to the fox's eyes.
                x = (screen.X/dpiX - Left - Width/2) / view.Scale + 7;
                y = (screen.Y/dpiY - Top - PetView.TopSpace) / view.Scale - 94;
            }
            buddy.BlockDress105=Playing || Gliding || LeadingPaw || Opening100 || toy100!=0 ||
                t<labUntil100 || t<visitAfter || view.Fox.IsMouseOver || view.Fox.IsMouseCaptured ||
                dragging || trayMenu!=null && trayMenu.Visible;
            AdvanceBloom(t);
            var shown = buddy.Tick(t,x,y);
            string line=buddy.Line(t);
            view.SetGift(buddy.PresentIndex<0 || line.Length==0 ? null : art.Gifts[buddy.PresentIndex]);
            if(line.Length==0 && buddy.Dream(t))
            {
                line="梦里有草莓…"; view.SetGift(art.Gifts[1]);
            }
            RenderPose(shown,line,buddy.InBed);
            if(!Locked && !Passing && view.Fox.IsMouseOver && buddy.Book.Dodge && !buddy.Busy && !buddy.Stroking &&
                !view.Fox.IsMouseCaptured && t>=visitAfter && !buddy.SleepingBeside95 && buddy.Show95(t)<0)
            {
                if(hoverSince<0) hoverSince=t;
                bool urgent=(Keyboard.Modifiers&ModifierKeys.Shift)!=0 ||
                    (Forms.Control.MouseButtons&Forms.MouseButtons.Left)!=0;
                if(urgent || (t-hoverSince>2400 && (buddy.Action==Move.Idle || buddy.Asleep)))
                {
                    BeginVisit(true,t); hoverSince=-1;
                }
            }
            else hoverSince=-1;
            if(TryCursorPlay(t,!LowKey(t) && buddy.LifeEnabled && buddy.Book.Life.Chase))return;
            if(!LowKey(t) && !Locked && !Passing && !visit.Active && buddy.WantsCuddle(t) && !view.Fox.IsMouseOver)
            {
                buddy.RescheduleCuddle(t);
                if(NearPet().Contains(CursorLocation())) BeginVisit(false,t,true);
            }
            else if(!LowKey(t) && !Passing && !Locked && !visit.Active && buddy.WantsWalk(t) && !view.Fox.IsMouseOver)
            {
                if(chaseNext && (buddy.Season==0 || buddy.Season==2)) SeasonScene();
                else StartWalk(chaseNext);
                chaseNext=!chaseNext;
            }
            if (Controls != null && t>=nextMenuSample){nextMenuSample=t+180;Controls.Refresh();}
        }

        internal void OpenMenu()
        {
            if(Extra!=null){Extra.Activate();return;}
            StopPlay();
            if(Journal!=null){Journal.Activate();return;}
            if(Settings!=null){Settings.Activate();return;}
            if (closing) return;
            if(House!=null){House.Activate();return;}
            if(Studio!=null){Studio.Activate();return;}
            if(Court!=null) {Court.Activate();return;}
            if (menu != null) { menu.Activate(); return; }
            EndIntro100();InterruptWalk();
            buddy.Busy=true;
            Controls = new Panel(buddy, art, () => Now, size, DismissMenu, Zoom, Close);
            Controls.PreviewSize=PreviewScale;Controls.CommitSize=CommitScale;
            Controls.Trip=StartWalk;
            Controls.ComeNow=CallFox;
            Controls.StartGame=OpenGame;
            Controls.SeasonScene=SeasonScene;
            Controls.ShowStudio=OpenStudio;
            Controls.OpenHouse=OpenHouse;
            Controls.ShowCare=OpenSettings;
            Controls.ShowLife=OpenLife;
            Controls.ShowSoul=()=>OpenExtra(0);
            Controls.ShowLink=()=>OpenExtra(8);
            Controls.ShowMore=OpenExtra;
            Controls.ShowGuide=()=>OpenGuide(false);
            Controls.AutoHide=SetAutomatic;
            Controls.Find<CheckBox>("Pass").IsChecked=Passing;
            Controls.ClickThrough=SetPassing;
            Controls.Snooze=()=>HideFor(15);
            FrameworkElement panel = Controls.Root;
            panel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Rect a = NearPet();
            double w = panel.DesiredSize.Width;
            double h = panel.DesiredSize.Height;
            var menuWindow = new Window {
                Title = "小冰 · 经典原画菜单", WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize,
                Background = Brushes.Transparent, AllowsTransparency = true, ShowInTaskbar = false, Topmost = true,
                WindowStartupLocation = WindowStartupLocation.Manual, Owner = this,
                Width = Math.Min(w,a.Width), Height = Math.Min(h,a.Height),
                Content = h <= a.Height && w <= a.Width ? (object)panel :
                    new Viewbox { Child = panel, Stretch = Stretch.Uniform }
            };
            double center = Left + Width/2;
            double offset = Math.Max(view.Fox.Width/2,Math.Min(Sprites.W*.90,Math.Max(0,Math.Max(center-a.Left,a.Right-center)-w-8)))+8;
            double left = center - offset - w;
            if (left < a.Left) left = center + offset;
            menuWindow.Left = Clamp(left,a.Left,a.Right-w);
            menuWindow.Top = Clamp(Top+Height-h,a.Top,a.Bottom-h);
            menu = menuWindow;
            menuWindow.Closed += delegate { CommitScale();menu = null; Controls = null; buddy.Busy=false; buddy.Contact(Now); };
            menuWindow.Deactivated += delegate
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (!closing && menu == menuWindow && !menuWindow.IsActive) DismissMenu();
                }));
            };
            menuWindow.PreviewKeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Escape) { e.Handled = true; DismissMenu(); }
                else if(e.Key==Key.Tab && (Keyboard.Modifiers&ModifierKeys.Control)!=0 && Controls!=null){
                    e.Handled=true;Controls.NextPage((Keyboard.Modifiers&ModifierKeys.Shift)!=0?-1:1);
                }
            };
#if VERIFY
            menuWindow.Opacity = 0;
            menuWindow.ShowActivated = false;
#endif
            menuWindow.Show();
#if !VERIFY
            menuWindow.Activate();
#endif
        }
        void DismissMenu()
        {
            if (menu != null) menu.Close();
        }

        void AddTray()
        {
            trayPicture = Draw.Icon.ExtractAssociatedIcon(Forms.Application.ExecutablePath);
            trayMenu = new Forms.ContextMenuStrip();
            AddClassicTray();
            trayMenu.Items.Add("回到主屏右下角",null,delegate {TrayDo(delegate {BringBack();InterruptWalk();GoHome();SavePlace();buddy.Play(Move.Wave,Now);},true);});
            trayMenu.Items.Add(new Forms.ToolStripSeparator());
            tray = new Forms.NotifyIcon {
                Icon = trayPicture ?? Draw.SystemIcons.Application, Text = "小冰桌宠 · 单击互动，右键更多", ContextMenuStrip = trayMenu
            };
#if !VERIFY
            AddUpdates();
#endif
            trayMenu.Items.Add("退出小冰",null,delegate { Dispatcher.BeginInvoke(new Action(Close)); });
            RefreshTray();
            tray.MouseClick += delegate(object sender, Forms.MouseEventArgs e)
            {
                if (e.Button == Forms.MouseButtons.Left) TrayDo(TrayClick,false);
            };
#if !VERIFY
            tray.Visible = true;
#endif
        }
        protected override void OnClosed(EventArgs e)
        {
            CommitScale();closing = true;StopPlay();CloseNest();ReleaseKey();
#if !VERIFY
            StopUpdates();
#endif
            if(sessionRegistered)WTSUnRegisterSessionNotification(new WindowInteropHelper(this).Handle);
            if(!retired)
            {
                if(!buddy.Book.Bond.Paused && !Away)buddy.Book.Bond.LastSeen=DateTime.Now.Ticks;
                if(buddy.FocusEnd!=0)buddy.CloseClock(Now);
                else if(!buddy.Book.Bond.Paused && !Away)SaveBook();
            }
            view.Silence();FrameSync(false);timer.Stop();
            if(!retired && buddy.SaveProblem) SaveBook();
            if (tray != null) { tray.Visible = false; tray.Dispose(); }
            if (trayMenu != null) trayMenu.Dispose();
            if (trayPicture != null) trayPicture.Dispose();
            base.OnClosed(e);
        }
    }
}
