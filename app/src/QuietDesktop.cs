using System;
using System.Windows;
using System.Windows.Interop;
using Forms=System.Windows.Forms;
using Draw=System.Drawing;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        internal readonly QuietTime Quiet=new QuietTime();
        internal bool Away {get;private set;}
        internal bool Passing {get;private set;}
        bool focusDue,alarmDue,started;
        long nextSample;
        Forms.ToolStripMenuItem autoOption,passOption,showOption,delayOption;
        bool Automatic {get{return !buddy.Book.KeepDuringFullscreen;}}
        IntPtr Handle {get{return new WindowInteropHelper(this).Handle;}}
        Draw.Point CenterPixel
        {
            get {return new Draw.Point((int)Math.Round((Left+Width*.5)*dpiX),(int)Math.Round((Top+Height*.65)*dpiY));}
        }
#if VERIFY
        internal Coverage TestScreen=Coverage.Clear;
        internal bool TrayHasChoices {get{return autoOption.Checked==Automatic && passOption.Checked==Passing && delayOption.DropDownItems.Count==4;}}
#endif
        Coverage ReadCover()
        {
#if VERIFY
            return TestScreen;
#else
            return displays.Read(CenterPixel);
#endif
        }
        internal void PollView(long t,DateTime utc)
        {
            if(screenLocked)return;
            var sample=Automatic ? ReadCover() : Coverage.Clear;
            if(Automatic && buddy.D8.PresentHide && Presenting())sample=PresentationCover();
            Quiet.Observe(sample,Automatic,t,utc);
            string item=ForegroundName();gate.Sample(Options,utc.ToLocalTime(),item);
            MatchWork(item,t);
            CheckMeeting(item,t);
            nextSample=t+(Away?340:235);
            if(!bodyDown && !buddy.Stroking && !view.Fox.IsMouseCaptured)
            {
                if(Away && tempPass)tempPass=false;
                bool protectUi=(Journal!=null || Settings!=null || menu!=null) && !Quiet.Snoozing && !Quiet.Hidden;
                SetAway(!protectUi && (gate.Hide(Quiet) || meetingAway));
                if(!Away)MatchPass(false);
            }
        }
        internal void SetAutomatic(bool on)
        {
            if(Automatic!=on)
            {
                buddy.Book.KeepDuringFullscreen=!on;buddy.Save();
            }
            PollView(Now,DateTime.UtcNow);RefreshTray();
        }
        internal void HideFor(int minutes)
        {
            Quiet.Snooze(minutes,DateTime.UtcNow);
            PollView(Now,DateTime.UtcNow);RefreshTray();
        }
        internal void Reveal()
        {
            if(closing || screenLocked)return;
            Quiet.Reveal();gate.Resume();IgnoreMeeting();SetAway(false);RefreshTray();
        }
        void ApplyPass(bool pass,bool notify)
        {
            if(pass)StopGlide();
            if(pass && (bodyDown || buddy.Stroking || view.Fox.IsMouseCaptured))LetGo();
            if(pass && visit.Active)ReturnToRest();
            bool success=ScreenCover.SetPassage(Handle,pass);
            Passing=ScreenCover.PassesClicks(Handle);
            view.IsHitTestVisible=!Passing;
            hoverSince=-1;visitAfter=Now+2000;
            if(notify)buddy.Contact(Now);
            if(!success)buddy.Say("切换失败，试试托盘里的选项",Now,4200,true);
            else if(notify && !Away)buddy.Say(Passing?"鼠标已穿透 · 单击托盘恢复":"又可以摸摸我啦",Now,3700,true);
            RefreshTray();
        }
        void ReturnToRest()
        {
            if(visit.Active){Left=visit.Home.X;Top=visit.Home.Y;}
            if(trip.Active)Left=trip.Home;
            InterruptWalk();
        }
        void QuietWindow(Window child,bool value)
        {
            if(child==null)return;
            if(value){child.Hide();return;}
            bool activate=child.ShowActivated;
            child.ShowActivated=false;
            child.Show();
            child.ShowActivated=activate;
        }
        void SetAway(bool hide)
        {
            if(Away==hide || closing)return;
            if(!hide)MaintainTimers(Now,DateTime.UtcNow);
            Away=hide;
            if(hide)
            {
                view.Silence();FrameSync(false);art.Trim102();buddy.BondAway(Now);StopPlay();CloseNest();
                DismissMenu();
                ReturnToRest();
                buddy.Busy=true;
                if(Court!=null)Court.Pause();
                if(House!=null)House.Suspend(true);
                if(Studio!=null)Studio.Suspend(true);
                QuietWindow(Extra,true);QuietWindow(Journal,true);QuietWindow(Settings,true);QuietWindow(Court,true);QuietWindow(House,true);QuietWindow(Studio,true);
                Hide();
                timer.Interval=TimeSpan.FromMilliseconds(420);
            }
            else
            {
                KeepOnScreen();
                long t=Now;
                buddy.Tracking(buddy.Follow,t);buddy.RescheduleCuddle(t);
                buddy.Busy=Extra!=null || Journal!=null || Settings!=null || Court!=null || Studio!=null || House!=null;
                visitAfter=t+2000;
                string hello=buddy.BondHello(t);
                if(!focusDue && !alarmDue && !buddy.Busy && !buddy.Working && !buddy.Asleep && buddy.FocusEnd==0 &&
                    !buddy.Book.MutedInvites && !String.IsNullOrEmpty(hello))
                {buddy.Play(buddy.BondWelcome,t);buddy.Say(hello,t,4300,false);}
                if(focusDue || alarmDue)
                {
                    string text=focusDue && alarmDue?"专注和实验计时都到啦":focusDue?buddy.CompletedFocusMinutes+" 分钟专注已完成":"实验计时已到 · 右键看书桌";
                    buddy.Say(text,t,12500,true);
                }
                focusDue=alarmDue=false;
                // Refresh the pose before showing the HWND, without an activation.
                var frame=buddy.Tick(t,null,null);
                RenderPose(frame,buddy.Line(t),buddy.InBed);
                timer.Interval=TimeSpan.FromMilliseconds(33);
                Show();
                if(Passing && !ScreenCover.PassesClicks(Handle))ApplyPass(true,false);
                QuietWindow(Extra,false);QuietWindow(Journal,false);QuietWindow(Settings,false);QuietWindow(Court,false);QuietWindow(House,false);QuietWindow(Studio,false);
                if(House!=null)House.Suspend(false);
                if(Studio!=null)Studio.Suspend(false);
            }
            RefreshTray();
        }
        internal void MaintainTimers(long t,DateTime utc)
        {
            if(t>=trimAt){art.TrimSheets(Sprites.SampleTime);trimAt=t+60000;}
            buddy.LocalTime(utc.ToLocalTime(),t);
            buddy.StudyTick(t,utc,Away);
            bool due=buddy.Book.AlarmUtc!=0 && utc.Ticks>=buddy.Book.AlarmUtc;
            buddy.AlarmTick(utc,t,Away);
            if(!Away)return;
            if(due)alarmDue=true;
            if(buddy.CompleteFocus(t,true))focusDue=true;
        }
        void RefreshTray()
        {
            if(tray==null)return;
            lockOption.Checked=Locked;
            autoOption.Checked=Automatic;passOption.Checked=Passing;
            showOption.Visible=Away || Passing;
            showOption.Text=Away?"立即显示小冰":"恢复鼠标互动";
            delayOption.Text=Quiet.Snoozing?"更改隐藏时长":"暂时隐藏";
            string reason=Quiet.Snoozing?Quiet.Status:gate.Scheduled?"定时勿扰，单击唤回":gate.AppHidden?"应用规则隐藏，单击唤回":meetingAway?"会议软件在前台，单击唤回":Quiet.Status;
            string line=Away?reason:Passing?"鼠标穿透中，单击恢复":"单击互动，右键更多";
            string title="小冰桌宠 · "+line;
            if(tray.Text!=title)tray.Text=title;
        }
        void BringBack()
        {
            if(Passing)SetPassing(false);
            if(Away)Reveal();
        }
        void TrayDo(Action action,bool reveal)
        {
            Dispatcher.BeginInvoke(new Action(delegate
            {
                if(closing)return;
                if(reveal && Away)Reveal();
                action();
            }));
        }
        internal void TrayClick()
        {
            if(Away || Passing)BringBack();
            else OpenMenu();
        }
        void AddQuietItems()
        {
            showOption=new Forms.ToolStripMenuItem("立即显示小冰",null,delegate {TrayDo(BringBack,false);});
            trayMenu.Items.Add(showOption);
            autoOption=new Forms.ToolStripMenuItem("全屏自动隐藏",null,delegate {TrayDo(()=>SetAutomatic(!Automatic),false);});
            passOption=new Forms.ToolStripMenuItem("鼠标穿透",null,delegate {TrayDo(()=>SetPassing(!Passing),false);});
            passOption.ToolTipText="操作小冰背后的窗口，单击托盘里的小冰即可恢复";
            delayOption=new Forms.ToolStripMenuItem("暂时隐藏");
            foreach(int length in new[]{15,30,60,0})
            {
                int minutes=length;
                string label=minutes==0?"直到手动显示":minutes+" 分钟";
                delayOption.DropDownItems.Add(label,null,delegate {TrayDo(()=>HideFor(minutes),false);});
            }
            trayMenu.Items.Add(autoOption);trayMenu.Items.Add(passOption);trayMenu.Items.Add(delayOption);
            trayMenu.Items.Add(new Forms.ToolStripSeparator());
            trayMenu.Opening+=delegate {RefreshTray();};
        }
    }
}
