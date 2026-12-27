using System;
using System.Windows;
using Draw=System.Drawing;
using Forms=System.Windows.Forms;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        CareGate gate=new CareGate();
        readonly ActiveApp foreground=new ActiveApp();
        readonly DisplayWatcher displays=new DisplayWatcher();
        internal CareWindow Settings {get;private set;}
        internal CareOptions Options {get{return buddy.Book.Care;}}
        bool manualPass,tempPass,retired,gestureBlocked;
        long priorFrame=-1,activeThrough;
        Draw.Point lastSample;
        Forms.ToolStripMenuItem lockOption;
#if VERIFY
        internal string TestApp="";
        internal bool TestKey;
        internal void ForceKeyTest(){Hotkey();}
#endif
        internal bool Locked {get{return Options.Locked;}}
        string ForegroundName()
        {
#if VERIFY
            return TestApp;
#else
            if(Options.Apps.Count==0 && !buddy.Book.Seven.AutoWork && !buddy.Book.Link.Meetings)return "";
            return foreground.Read();
#endif
        }
        void Hotkey()
        {
#if VERIFY
            var pressed=TestKey;
#else
            var pressed=ActiveApp.Pressed(Options.Shortcut);
#endif
            if(tempPass!=pressed && !bodyDown && !buddy.Stroking && !view.Fox.IsMouseCaptured)
            {
                tempPass=pressed;
                MatchPass(false);
            }
        }
        void MatchPass(bool notify)
        {
            bool expected=manualPass || tempPass || gate.Mode==3;
            if(expected==Passing || bodyDown || buddy.Stroking || view.Fox.IsMouseCaptured)return;
            ApplyPass(expected,notify);
        }
        internal void SetPassing(bool enabled)
        {
            manualPass=enabled;
            if(!enabled && gate.Mode==3)gate.OverrideRule();
            MatchPass(true);
        }
        internal void SetLock(bool value)
        {
            if(value && (bodyDown || buddy.Stroking))LetGo();
            if(value)ReturnToRest();
            Options.Locked=value;buddy.Save();RefreshTray();
            if(!Away)buddy.Say(value?"位置锁好了，还是可以摸摸我":"可以拖动我啦",Now,2300,false);
        }
        void CareSection()
        {
            trayMenu.Items.Add("存档与备份",null,delegate {TrayDo(()=>OpenExtra(102),true);});
            trayMenu.Items.Add("贴心设置",null,delegate {TrayDo(OpenSettings,true);});
            lockOption=new Forms.ToolStripMenuItem("锁定位置",null,delegate {TrayDo(()=>SetLock(!Locked),false);});
            trayMenu.Items.Add(lockOption);
        }
        // Keep movement responsive while idle render work falls to 8-12 Hz.
        internal static int Cadence(bool motion,bool asleep,bool active,bool panel)
        {
            if(motion)return 33;
            if(panel)return 110;
            if(active)return 33;
            return asleep?130:87;
        }
        double Distance(Draw.Point point)
        {
            double dx=(point.X/dpiX-Left-Width/2)/(view.Fox.Width*.54);
            double dy=(point.Y/dpiY-Top-PetView.TopSpace-view.Fox.Height*.56)/(view.Fox.Height*.54);
            return Math.Sqrt(dx*dx+dy*dy);
        }
        internal void FadeTo(long t,double distance,bool interact)
        {
            double target=Options.Target(distance,interact,gate.Mode==4,tempPass);
            if(buddy.Night && buddy.Book.Link.NightSoft && !interact)target*=.91;
            double elapsed=priorFrame<0?120:Clamp(t-priorFrame,0,190);
            priorFrame=t;
            double old=view.Fox.Opacity;
            if(Math.Abs(old-target)<.007)
            {
                if(old!=target)view.Fox.Opacity=target;
                return;
            }
            double mix=1-Math.Exp(-elapsed/(target<old?81.0:103.0));
            view.Fox.Opacity=old+(target-old)*mix;
            activeThrough=Math.Max(activeThrough,t+180);
        }
        long gazeThrough110;
        void Adapt(long t, Draw.Point pos)
        {
            Hotkey();
            double distance=Distance(pos);WatchPointer(pos,t);
            if(lastSample!=pos)
            {
                // Cursor movement in another window only needs a gaze update.
                // Restore full cadence as soon as the pointer nears the pet.
                if(distance<1.6 || buddy.Follow && distance<3.25)activeThrough=t+740;
                else if(buddy.Follow)gazeThrough110=t+220;
                lastSample=pos;
            }
            bool acting=Opening100 || toy100>0 || buddy.Visible100(t)!=0 || t<labUntil100 || faceDown95 || buddy.Show95(t)>=0 || buddy.Stroking || bodyDown || view.Fox.IsMouseCaptured;
            bool moving=FineMotion102(t) || Gliding || view.InTransition || acting || trip.Active || visit.Active || (buddy.Action!=Move.Idle && !buddy.Asleep);
            FadeTo(t,LowKey(t)?Math.Max(0,distance-.55):distance,acting || menu!=null || Settings!=null || Extra!=null);
            bool responding=t<activeThrough || tempPass;
            int delay=RenderDelay(buddy.Book.Link.Quality,moving,buddy.Asleep,responding,buddy.Busy);
            if(buddy.Book.Link.Quality==1 && !moving && responding)delay=32;
            if(!moving && !buddy.Busy && t>=activeThrough && distance>1.6 && buddy.Asleep)delay=buddy.Book.Link.Quality>1?160:200;
            delay=QuietCadence110(delay,buddy.Book.Link.Quality,moving,responding,buddy.Asleep,buddy.Busy,
                    distance,t<gazeThrough110,buddy.Book.Seven.Motion);
            FrameSync((delay<=16 || delay<=24 && buddy.Book.Link.Quality==1) && !Away && IsVisible);
            // Rendering is the primary clock while synced. Only run the
            // dispatcher fallback if the compositor has missed a frame.
            if(sync)delay=40;
            if(timer.Interval.TotalMilliseconds!=delay)timer.Interval=TimeSpan.FromMilliseconds(delay);
        }
        internal static int QuietCadence110(int delay,int quality,bool moving,bool active,bool sleep,bool busy,
            double distance,bool gaze,bool animate)
        {
            if(moving || active || busy || distance<1.7)return delay;
            if(sleep)return Math.Max(delay,quality>1?180:215);
            if(gaze)return Math.Min(delay,quality==0?70:quality==1?53:42);
            if(!animate)return Math.Max(delay,150);
            return Math.Max(delay,quality==0?135:quality==1?92:65);
        }
        internal void OpenSettings()
        {
            if(closing || retired)return;
            if(Extra!=null){Extra.Activate();return;}
            StopPlay();
            if(Journal!=null){Journal.Activate();return;}
            if(Settings!=null){Settings.Activate();return;}
            if(House!=null){House.Activate();return;}
            if(Court!=null){Court.Activate();return;}
            if(Studio!=null){Studio.Activate();return;}
            DismissMenu();ReturnToRest();buddy.Busy=true;
            if(Away)Reveal();
            Settings=new CareWindow(art,this,storage,NearPet()){Owner=this};
            Settings.Closed+=delegate
            {
                Settings=null;buddy.Busy=Away;buddy.Contact(Now);nextSample=0;
            };
            Settings.Show();
#if !VERIFY
            Settings.Activate();
#endif
        }
        internal bool Configure(CareOptions opt,int destination)
        {
            opt.Normalize();
            var old=Options;
            if(opt.Locked)ReturnToRest();
            buddy.Book.Care=opt.Copy();
            buddy.Save();
            if(buddy.SaveProblem){buddy.Book.Care=old;return false;}
            if(destination>=0)MoveDisplay(destination);
            if(buddy.SaveProblem)return false;
            if(old.Schedule!=opt.Schedule || old.Weekdays!=opt.Weekdays || old.Start!=opt.Start || old.End!=opt.End ||
               !SameRules(old,opt))gate=new CareGate();
            nextSample=0;RefreshTray();
            return true;
        }
        static bool SameRules(CareOptions a,CareOptions b)
        {
            if(a.Apps.Count!=b.Apps.Count)return false;
            foreach(var rule in a.Apps)if(rule.Mode!=b.RuleFor(rule.Name))return false;
            return true;
        }
        internal bool RestoreBackup(string name)
        {
            if(!storage.Restore(name,DateTime.Now))return false;
            // Keep the single-instance mutex. Recreate the host on the same
            // dispatcher and never write stale memory over a restored book.
            retired=true;timer.Stop();ReleaseKey();
            Dispatcher.BeginInvoke(new Action(delegate
            {
                if(closing)return;
                var fresh=new Desktop(storage);
#if VERIFY
                fresh.Opacity=0;
#endif
                var app=Application.Current;
                app.MainWindow=fresh;fresh.Show();Close();
            }));
            return true;
        }
    }
}
