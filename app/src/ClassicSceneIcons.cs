using System.Collections.Generic;
using System.Windows.Controls;

namespace Xiaobing
{
    // Long-lived menus keep the Image controls, not a snapshot of the first outfit.
    // Reward previews and diary photos deliberately use their own recorded art.
    internal sealed class ClassicSceneIcons
    {
        readonly Dictionary<Image,Frame> poses=new Dictionary<Image,Frame>();
        int theme=-1,style,wear,season;
        internal void Add(Image image,Frame pose)
        {
            poses[image]=pose;theme=-1;
        }
        internal void Refresh(Sprites art,Companion buddy)
        {
            if(theme==buddy.D8.Theme && style==buddy.D8.Style && wear==buddy.Book.Wear && season==buddy.Worn)return;
            foreach(var item in poses)item.Key.Source=art.DawnLook(item.Value,buddy,false);
            theme=buddy.D8.Theme;style=buddy.D8.Style;wear=buddy.Book.Wear;season=buddy.Worn;
        }
    }
}
