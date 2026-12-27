using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using Forms=System.Windows.Forms;
using Draw=System.Drawing;

namespace Xiaobing
{
    public sealed partial class Diary
    {
        public MonitorPlaces Displays {get;set;}
    }

    public sealed class MonitorPlace
    {
        public string Key;
        public double X,Y;
    }

    public sealed class MonitorPlaces
    {
        public string Preferred;
        public List<MonitorPlace> Saved=new List<MonitorPlace>();

        internal MonitorPlace Find(string key)
        {
            if(Saved==null || String.IsNullOrEmpty(key))return null;
            for(int i=Saved.Count-1;i>=0;i--)
            {
                var p=Saved[i];
                if(p!=null && p.Key==key && p.X>=0 && p.X<=1 && p.Y>=0 && p.Y<=1)return p;
            }
            return null;
        }
        internal int Select(string[] keys,int fallback)
        {
            for(int i=0;i<keys.Length;i++)if(keys[i]==Preferred)return i;
            return fallback;
        }
        // The ratios describe travel of the top-left corner over the
        // usable work area. A pet against either edge stays at that edge.
        internal void Save(string key,Rect area,Rect fox)
        {
            if(String.IsNullOrEmpty(key))return;
            if(Saved==null)Saved=new List<MonitorPlace>();
            var place=new MonitorPlace{
                Key=key,
                X=Desktop.Clamp((fox.Left-area.Left)/Math.Max(1,area.Width-fox.Width),0,1),
                Y=Desktop.Clamp((fox.Top-area.Top)/Math.Max(1,area.Height-fox.Height),0,1)
            };
            Saved.RemoveAll(p=>p==null || p.Key==key);
            Saved.Add(place);Preferred=key;
            if(Saved.Count>24)Saved.RemoveRange(0,Saved.Count-24);
        }
        internal Point Locate(string key,Rect area,double width,double height)
        {
            var p=Find(key);
            double spanX=Math.Max(0,area.Width-width),spanY=Math.Max(0,area.Height-height);
            if(p==null)return new Point(area.X+Math.Max(0,spanX-Math.Min(185,area.Width*.14)),area.Y+Math.Max(0,spanY-12));
            return new Point(area.X+spanX*p.X,area.Y+spanY*p.Y);
        }
    }

    internal sealed class MonitorDescriptor
    {
        [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
        struct Device
        {
            internal int Size;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] internal string Name;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] internal string Description;
            internal int Flags;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] internal string Id;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] internal string Key;
        }
        [DllImport("user32.dll",CharSet=CharSet.Unicode)]
        static extern bool EnumDisplayDevices(string name,uint index,ref Device device,uint flags);
        internal Forms.Screen Screen;
        internal string Key;
        static string Identity(Forms.Screen s)
        {
            // Prefer the monitor interface path over display numbers which
            // can be reassigned after docking. Store only a local token.
            var info=new Device{Size=Marshal.SizeOf(typeof(Device))};
            if(!EnumDisplayDevices(s.DeviceName,0,ref info,1) || String.IsNullOrEmpty(info.Id))return s.DeviceName;
            ulong token=14695981039346656037UL;
            foreach(char c in info.Id)unchecked{token=(token^c)*1099511628211UL;}
            return "M"+token.ToString("X16");
        }
        internal static MonitorDescriptor[] All()
        {
            var screens=(Forms.Screen[])Forms.Screen.AllScreens.Clone();
            Array.Sort(screens,delegate(Forms.Screen a,Forms.Screen b)
            {
                int v=a.Bounds.Left.CompareTo(b.Bounds.Left);
                return v==0?a.Bounds.Top.CompareTo(b.Bounds.Top):v;
            });
            var result=new MonitorDescriptor[screens.Length];
            var tokens=new HashSet<string>();
            for(int i=0;i<screens.Length;i++)
            {
                string key=Identity(screens[i]);
                if(!tokens.Add(key))key+=screens[i].DeviceName;
                result[i]=new MonitorDescriptor{Screen=screens[i],Key=key};
            }
            return result;
        }
    }

    internal sealed partial class Desktop
    {
        MonitorDescriptor[] choices;
        MonitorPlaces Locations
        {
            get {return buddy.Book.Displays ?? (buddy.Book.Displays=new MonitorPlaces());}
        }
        int DisplayAtPet(MonitorDescriptor[] list)
        {
            var where=Forms.Screen.FromPoint(new Draw.Point((int)Math.Round((Left+Width*.5)*dpiX),
                                                            (int)Math.Round((Top+Height*.65)*dpiY)));
            return Array.FindIndex(list,item=>item.Screen.DeviceName==where.DeviceName);
        }
        internal string[] DisplayChoices()
        {
            choices=MonitorDescriptor.All();
            var labels=new string[choices.Length];
            for(int i=0;i<labels.Length;i++)
            {
                var s=choices[i].Screen;
                labels[i]=(i+1)+"  ·  "+(s.Primary?"主屏":"扩展屏")+"  "+s.Bounds.Width+" × "+s.Bounds.Height;
            }
            return labels;
        }
        internal int CurrentDisplayIndex()
        {
            if(choices==null)DisplayChoices();
            return DisplayAtPet(choices);
        }
        internal void RememberDisplay()
        {
            var list=MonitorDescriptor.All();
            int i=DisplayAtPet(list);
            if(i<0)return;
            Locations.Save(list[i].Key,WorkArea(list[i].Screen),new Rect(Left,Top,Width,Height));
        }
        void PlaceOn(MonitorDescriptor target)
        {
            Rect area=WorkArea(target.Screen);
            var p=Locations.Locate(target.Key,area,Width,Height);
            Fit(p.X,p.Y,area);
        }
        internal void RestoreDisplay()
        {
            var places=Locations;
            // Bootstrap in memory from the old anchor, without touching
            // the carried-over 6.1 fields just because the app started.
            if(places.Find(places.Preferred)==null){RememberDisplay();return;}
            var list=MonitorDescriptor.All();
            if(list.Length==0)return;
            int main=Array.FindIndex(list,item=>item.Screen.Primary);
            var keys=Array.ConvertAll(list,item=>item.Key);
            int target=places.Select(keys,Math.Max(0,main));
            // Falling back never changes Preferred. Reconnecting a display
            // returns the pet unless the user deliberately moved it again.
            PlaceOn(list[target]);
        }
        internal void MoveDisplay(int index)
        {
            if(choices==null)DisplayChoices();
            if(index<0 || index>=choices.Length || closing || dragging)return;
            var key=choices[index].Key;
            var current=MonitorDescriptor.All();
            var target=Array.Find(current,item=>item.Key==key);
            if(target==null){DisplaysChanged();return;}
            ReturnToRest();
            PlaceOn(target);
            SavePlace();
            buddy.Contact(Now);
        }
        internal void DisplaysChanged()
        {
            if(closing || dragging || bodyDown)return;
            ReturnToRest();RestoreDisplay();
            // If an unplug left an owned window off-screen, make its
            // controls reachable again without closing it or losing edits.
            foreach(Window child in OwnedWindows)
            {
                if(!child.IsLoaded || Double.IsNaN(child.Left) || Double.IsNaN(child.Top) ||
                   Double.IsNaN(child.Width) || Double.IsNaN(child.Height))continue;
                var pt=new Draw.Point((int)((child.Left+child.Width*.5)*dpiX),(int)((child.Top+20)*dpiY));
                var area=WorkArea(Forms.Screen.FromPoint(pt));
                child.Left=Clamp(child.Left,area.X,area.Right-child.Width);
                child.Top=Clamp(child.Top,area.Y,area.Bottom-child.Height);
            }
        }
    }
}
