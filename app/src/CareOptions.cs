using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;

namespace Xiaobing
{
    public sealed partial class Diary
    {
        public CareOptions Care {get;set;}
        internal void EnsureCare()
        {
            if(Care==null)Care=new CareOptions();
            Care.Normalize();
        }
    }

    public sealed class AppPreference
    {
        public string Name;
        public int Mode;
    }

    public sealed class CareOptions
    {
        public bool Fade=true,Locked,Schedule,Weekdays;
        public int Strength=100,Shortcut,Start=22*60+30,End=7*60;
        public List<AppPreference> Apps=new List<AppPreference>();
        internal static readonly string[] Modes={"跟随默认","隐藏小冰","保持显示","鼠标穿透","淡化显示","编程陪伴","阅读陪伴"};
        internal static readonly string[] Shortcuts={"Ctrl + Alt","Ctrl + Shift","右 Alt","关闭"};
        internal CareOptions Copy()
        {
            var result=(CareOptions)MemberwiseClone();
            result.Apps=new List<AppPreference>();
            foreach(var r in Apps)result.Apps.Add(new AppPreference{Name=r.Name,Mode=r.Mode});
            return result;
        }
        internal void Normalize()
        {
            if(Strength<30 || Strength>100)Strength=100;
            if(Shortcut<0 || Shortcut>=Shortcuts.Length)Shortcut=0;
            if(Start<0 || Start>=1440 || End<0 || End>=1440 || Start==End)
            {Start=1350;End=420;Schedule=false;}
            var old=Apps;Apps=new List<AppPreference>();
            if(old!=null)foreach(var r in old)
                if(r!=null && r.Mode>0 && r.Mode<Modes.Length)SetRule(r.Name,r.Mode);
        }
        internal static string Clean(string input)
        {
            string name=(input??"").Trim().Trim('"').Trim();
            if(name.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))name=name.Substring(0,name.Length-4).Trim();
            if(name=="" || name.Length>240 || name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars())>=0 ||
                name=="." || name==".." || name.EndsWith("."))return "";
            return name;
        }
        internal bool SetRule(string input,int mode)
        {
            string name=Clean(input);
            if(name=="" || mode<0 || mode>=Modes.Length)return false;
            int index=Apps.FindIndex(x=>string.Equals(x.Name,name,StringComparison.OrdinalIgnoreCase));
            if(mode==0){if(index>=0)Apps.RemoveAt(index);return true;}
            if(index>=0)Apps[index].Mode=mode;
            else Apps.Add(new AppPreference{Name=name,Mode=mode});
            return true;
        }
        internal int RuleFor(string name)
        {
            if(Apps.Count==0 || string.IsNullOrEmpty(name))return 0;
            foreach(var a in Apps)if(string.Equals(a.Name,name,StringComparison.OrdinalIgnoreCase))return a.Mode;
            return 0;
        }
        internal static string Clock(int minutes){return (minutes/60).ToString("00")+":"+(minutes%60).ToString("00");}
        internal static bool ParseClock(string str,out int value)
        {
            value=0;DateTime dt;
            if(!DateTime.TryParseExact((str??"").Trim().Replace('：',':'),new[]{"H:mm","HH:mm"},CultureInfo.InvariantCulture,DateTimeStyles.None,out dt))return false;
            value=dt.Hour*60+dt.Minute;return true;
        }
        // For an overnight interval, the start day determines whether it is a weekday.
        internal DateTime QuietStart(DateTime local)
        {
            if(!Schedule || Start==End)return DateTime.MinValue;
            int minute=local.Hour*60+local.Minute;
            DateTime day=local.Date;
            if(Start<End){if(minute<Start || minute>=End)return DateTime.MinValue;}
            else if(minute<End)day=day.AddDays(-1);
            else if(minute<Start)return DateTime.MinValue;
            if(Weekdays && (day.DayOfWeek==DayOfWeek.Saturday || day.DayOfWeek==DayOfWeek.Sunday))return DateTime.MinValue;
            return day.AddMinutes(Start);
        }
        internal double Target(double distance,bool interact,bool dim,bool temp)
        {
            double normal=Strength/100.0;
            if(dim)normal=Math.Min(normal,.42);
            if(temp)return Math.Min(normal,.32);
            if(!Fade || interact)return normal;
            double f=Desktop.Clamp((distance-.32)/1.0,0,1);
            f=f*f*(3-2*f);
            return normal*(.55+.45*f);
        }
    }

    internal sealed class CareGate
    {
        internal int Mode {get;private set;}
        internal bool Scheduled {get;private set;}
        internal bool AppHidden {get{return Mode==1;}}
        internal bool ForceVisible {get{return Mode==2;}}
        string app="",ignored="";
        DateTime active,skip;
        internal void Sample(CareOptions options,DateTime local,string foreground)
        {
            active=options.QuietStart(local);
            if(skip!=active)skip=DateTime.MinValue;
            Scheduled=active!=DateTime.MinValue && active!=skip;
            if(foreground!=null && !string.Equals(app,foreground,StringComparison.OrdinalIgnoreCase))
            {app=foreground;ignored="";}
            Mode=ignored==app?0:options.RuleFor(app);
        }
        internal void OverrideRule()
        {
            if(Mode==1 || Mode==3){ignored=app;Mode=0;}
        }
        internal void Resume()
        {
            if(Scheduled){skip=active;Scheduled=false;}
            OverrideRule();
        }
        internal bool Hide(QuietTime quiet)
        {
            return quiet.Snoozing || Scheduled || AppHidden || (!ForceVisible && quiet.Hidden);
        }
    }

    internal sealed class ActiveApp
    {
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vk);
        static readonly uint self=(uint)Process.GetCurrentProcess().Id;
        static bool Down(int key){return (GetAsyncKeyState(key)&0x8000)!=0;}
        internal static bool Pressed(int key)
        {
            switch(key)
            {
                case 0:return Down(0x11) && Down(0x12);
                case 1:return Down(0x11) && Down(0x10);
                case 2:return Down(0xA5);
                default:return false;
            }
        }
        uint lastPid;
        string cached="";
        // Resolve one foreground basename only when there are configured rules.
        // The pet's own UI does not count as switching applications.
        internal string Read()
        {
            uint id;
            var h=GetForegroundWindow();
            if(h==IntPtr.Zero || GetWindowThreadProcessId(h,out id)==0)return "";
            if(id==self)return null;
            if(lastPid==id)return cached;
            try
            {
                using(var p=Process.GetProcessById((int)id))cached=p.ProcessName;
                lastPid=id;
            }
            catch(ArgumentException){lastPid=0;cached="";}
            catch(InvalidOperationException){lastPid=0;cached="";}
            catch(System.ComponentModel.Win32Exception){lastPid=0;cached="";}
            catch(NotSupportedException){lastPid=0;cached="";}
            return cached;
        }
    }
}
