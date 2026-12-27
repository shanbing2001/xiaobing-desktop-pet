using System;
using Forms=System.Windows.Forms;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        internal long FocusNow106 {get{return Now;}}
        bool FocusTrayFree106
        {
            get {return !closing && !retired && !screenLocked && !buddy.Stroking && !bodyDown && !faceDown95 &&
                Journal==null && Settings==null && Court==null && House==null && Studio==null && Extra==null;}
        }
        void TrayFocus106(FocusMode106 expected,int minutes,bool stop)
        {
            if(!FocusTrayFree106 || expected!=buddy.FocusMode)return;
            DismissMenu();EndIntro100();StopPlay();ReturnToRest();
            if(stop)buddy.StopFocus(Now);
            else buddy.ChangeFocus(Now,expected,minutes);
        }
        void AddFocusTray106()
        {
            var focus=new Forms.ToolStripMenuItem("专注计时"){Name="Focus106"};
            var shown=buddy.FocusMode;
            var toggle=focus.DropDownItems.Add("开始",null,delegate {
                FocusMode106 clicked=shown;int minutes=buddy.PreferredFocusMinutes;
                TrayDo(()=>TrayFocus106(clicked,minutes,false),true);
            });
            var end=focus.DropDownItems.Add("结束本轮",null,delegate {
                FocusMode106 clicked=shown;
                TrayDo(()=>TrayFocus106(clicked,0,true),true);
            });
            var more=new Forms.ToolStripMenuItem("按时长开始");
            foreach(int n in FocusClock106.Presets)
            {
                int duration=n;
                more.DropDownItems.Add(n+" 分钟"+(n==FocusClock106.Default?"（默认）":""),null,
                    delegate {TrayDo(()=>TrayFocus106(FocusMode106.Ready,duration,false),true);});
            }
            focus.DropDownItems.Add(more);
            var set=focus.DropDownItems.Add("自定义时长…",null,delegate {
                TrayDo(delegate {
                    if(!FocusTrayFree106 || buddy.FocusMode!=FocusMode106.Ready)return;
                    OpenMenu();if(Controls!=null)Controls.OpenFocus106();
                },true);
            });
            trayMenu.Opening+=delegate {
                shown=buddy.FocusMode;
                bool ready=shown==FocusMode106.Ready;
                focus.Enabled=FocusTrayFree106;
                focus.ToolTipText=focus.Enabled?"专注期间暂停自动探索":"请先收起小冰的其他窗口";
                focus.Text=ready?"专注计时":(shown==FocusMode106.Paused?"专注已暂停  ":"专注还剩  ")+buddy.Remaining(Now);
                toggle.Text=ready?"开始专注  "+buddy.PreferredFocusMinutes+" 分钟":shown==FocusMode106.Paused?"继续专注":"暂停专注";
                set.Visible=more.Visible=ready;end.Visible=!ready;
            };
            trayMenu.Items.Add(focus);
        }
    }
}
