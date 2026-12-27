using System;
using System.IO;
using System.Windows;
using System.Runtime.InteropServices;
using Microsoft.Win32;
namespace Xiaobing
{
    internal sealed partial class Storage
    {
        internal bool ExportDiary(string dest,Diary d)
        {
            string temp=dest+"."+Guid.NewGuid().ToString("N")+".tmp";
            try
            {
                if(File.Exists(dest) || Error || ReadOnly || !dest.EndsWith(".json",StringComparison.OrdinalIgnoreCase))return false;
                WriteVerified(temp,d);File.Move(temp,dest);return true;
            }
            catch(Exception){return false;}
            finally{ReleaseTemporary(temp);}
        }
        internal bool ImportCopy(string source)
        {
            try
            {
                if(!File.Exists(source) || !Regular(source) || !source.EndsWith(".json",StringComparison.OrdinalIgnoreCase))return false;
                var d=Validated(source);
                if(d==null)return false;
                Publish(d,DateTime.Now,Manual);
                return true;
            }catch(Exception){return false;}
        }
    }
    internal sealed partial class Desktop
    {
        const int CallId=0x4B75;
        const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run", AppKey="XiaobingDesktop80";
        static readonly int[] callKeys={0,0x58,0x42,0x4A,0x77};
        int boundKey;
        IntPtr boundHandle;
        [DllImport("user32.dll")]static extern bool RegisterHotKey(IntPtr h,int id,uint modifiers,uint key);
        [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr h,int id);
        internal bool KeyMissing{get{return buddy.Book.Link.Key!=boundKey;}}
        internal void ReleaseKey()
        {
            if(boundKey>0 && boundHandle!=IntPtr.Zero)UnregisterHotKey(boundHandle,CallId);
            boundKey=0;boundHandle=IntPtr.Zero;
        }
        internal bool SetCallKey(int index)
        {
            if(index<0 || index>=callKeys.Length)return false;
            if(index==boundKey)return true;
#if VERIFY
            return index==0;
#else
            int old=boundKey;
            ReleaseKey();
            if(index==0)return true;
            boundHandle=Handle;
            if(RegisterHotKey(boundHandle,CallId,0x4003,(uint)callKeys[index])){boundKey=index;return true;}
            if(old!=0 && RegisterHotKey(boundHandle,CallId,0x4003,(uint)callKeys[old]))boundKey=old;
            return false;
#endif
        }
        void CallByKey()
        {
            if(closing || screenLocked || retired || buddy.Busy && !Away || bodyDown || buddy.Stroking)return;
            if(Away)Reveal();
            StopPlay();InterruptWalk();
            if(buddy.FocusEnd>0){buddy.Say("专注结束再去散步吧",Now,2000,false);return;}
            if(!Locked && !NearPet().Contains(CursorLocation()))
            {
                var at=CursorLocation();var target=WorkArea(System.Windows.Forms.Screen.FromPoint(System.Windows.Forms.Cursor.Position));
                Fit(at.X-Width*.5,at.Y-Height*.4,target);SavePlace();
                buddy.Play(Move.Wave,Now);buddy.AnswerTap(Move.Wave,Now);return;
            }
            CallFox();
        }
        internal bool Boot
        {
            get
            {
#if !VERIFY
                try{using(var key=Registry.CurrentUser.OpenSubKey(RunKey))
                    return key!=null && InstallLocation.MatchesStartup(key.GetValue(AppKey) as string);}
                catch(Exception){}
#endif
                return false;
            }
        }
        internal bool SetBoot(bool enabled)
        {
            if(enabled==Boot)return true;
#if !VERIFY
            try
            {
                using(var key=Registry.CurrentUser.CreateSubKey(RunKey))
                {
                    if(enabled)key.SetValue(AppKey,"\""+InstallLocation.Image+"\"");
                    else key.DeleteValue(AppKey,false);
                }
                return Boot==enabled;
            }catch(Exception){}
#endif
            return false;
        }
        long meetingSince=-1,meetingLast=-5000;
        bool meetingAway,meetingOverride;
        void IgnoreMeeting(){if(meetingSince>=0)meetingOverride=true;meetingAway=false;}
        internal static bool IsMeeting(string name)
        {
            switch(CareOptions.Clean(name??"").ToLowerInvariant())
            {
                case "zoom":case "zoomworkplace":case "teams":case "ms-teams":case "wemeetapp":case "tencentmeeting":return true;
                default:return false;
            }
        }
        void CheckMeeting(string app,long t)
        {
            if(!buddy.Book.Link.Meetings || gate.Mode!=0)
            {meetingAway=meetingOverride=false;meetingSince=-1;return;}
            if(IsMeeting(app))
            {
                if(meetingSince<0)meetingSince=t;
                meetingLast=t;meetingAway=t-meetingSince>=1200 && !meetingOverride;
            }
            else if(t-meetingLast>1550){meetingAway=meetingOverride=false;meetingSince=-1;}
        }
        internal bool ExportTo(string file){return storage.ExportDiary(file,buddy.Book);}
        internal bool ImportFrom(string file){return storage.ImportCopy(file);}
        internal bool BackupLink(){return storage.BackupNow(buddy.Book);}
        internal void LinkChoice(int i)
        {
            if(i<0)return;
            if(i>=200 && i<=210){StartToy100(i-200);return;}
            if(i==211){Welcome100();return;}
            if(i>=220 && i<=234){buddy.SnowMagic(i-220,Now,true);return;}
            if(i>=241 && i<=248){LabAct100(i-240,Now,true);return;}
            if(i<=9 || i>=100){OpenExtra(i);return;}
            if(i>=22 && i<=29){buddy.StartEgg(i-22,Now);return;}
            long t=Now;
            switch(i)
            {
                case 10:buddy.Cuddle(t);break;
                case 11:buddy.Play(Move.Berry,t);break;
                case 12:OpenHouse();break;
                case 13:ToggleNest();break;
                case 14:OpenSettings();break;
                case 15:BringBack();InterruptWalk();GoHome();SavePlace();buddy.Play(Move.Wave,t);break;
                case 16:OpenLife();break;
                case 17:CallFox();break;
                case 18:buddy.Play(Move.Fetch,t);buddy.Say("叼到一团小晚霞！",t,2400,false);break;
                case 19:buddy.Play(Move.Scarf,t);buddy.Say("围巾系好，可以出发啦",t,2400,false);break;
                case 20:buddy.Play(Move.Aqua,t);buddy.Say("你说，鱼儿会做梦吗？",t,2350,false);break;
                case 30:buddy.Desk(1,t);buddy.D8.Desk=1;buddy.Save();buddy.Say("实验本准备好了，一起开工",t,3300,false);break;
                case 31:buddy.Desk(2,t);buddy.D8.Desk=2;buddy.Save();buddy.Say("我来守着这页，你慢慢写",t,3300,false);break;
                case 32:buddy.D8.Desk=0;buddy.Desk(0,t);break;
                case 33:buddy.Focus(t);break;
                case 34:buddy.D8.RecordRest(buddy.Book.Through);buddy.Save();buddy.Play(Move.Stretch,t);break;
                case 35:OpenSettings();if(Settings!=null)Settings.Page(3);break;
                case 21:buddy.Play(Move.Lantern,t);buddy.Say("给你留一盏小星灯",t,2800,false);break;
            }
        }
    }
}
