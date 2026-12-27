using System;

namespace Xiaobing
{
    // Missing in earlier saves. Mask == 0 distinguishes an unopened box from
    // one that started at fewer than ten points, even after a JSON round trip.
    public sealed class KeepsakeBox
    {
        public int Mask, Last, ClaimedTier;
        public string ClaimedDate;
    }

    public sealed partial class Diary
    {
        KeepsakeBox keepsakes;
        public KeepsakeBox Keepsakes
        {
            get { return keepsakes ?? (keepsakes=new KeepsakeBox()); }
            set { keepsakes=value; }
        }

        internal static readonly string[] KeepsakeNames={
            "晚安纸星","春日小花","秋叶书签","冬雪结晶","晨露一滴","晚霞软糖"
        };
        internal static readonly string[] KeepsakeNotes={
            "我折了五个角，给你留了五个愿望。",
            "这朵小花长得低，刚好让我闻了个满鼻子。",
            "读到这里啦。下回我用小爪子帮你翻页。",
            "雪落在我的蓝围巾上，我接住了最亮的一片。",
            "你凑近看，里面倒映着一只小小的我。",
            "今天的云像橘子糖，我给你留了最软的一块。"
        };
        internal int KeepsakeMask { get { return Keepsakes.Mask & ((1<<KeepsakeNames.Length)-1); } }
        internal int LastKeepsake
        {
            get
            {
                int i=Keepsakes.Last;
                return i>=0 && i<KeepsakeNames.Length && (KeepsakeMask&(1<<i))!=0 ? i : -1;
            }
        }

        // Only called on a real interaction. Through is the diary's monotonic
        // local date, so a midnight rollover or clock correction cannot reroll.
        internal int TryKeepsake()
        {
            var box=Keepsakes;
            int mask=KeepsakeMask,tier=Points/10;
            if(string.IsNullOrEmpty(Through) || string.CompareOrdinal(Through,box.ClaimedDate)<=0 ||
                (mask!=0 && tier<=box.ClaimedTier)) return -1;
            int season=SeasonChoice==0 ? ((Parse(Through).Month+9)%12)/3 : SeasonChoice-1;
            int first=season==0 ? 1 : season==1 ? 4 : season==2 ? 2 : 3;
            for(int offset=0;offset<KeepsakeNames.Length;offset++)
            {
                int item=(first+offset)%KeepsakeNames.Length;
                if((mask & (1<<item))!=0) continue;
                // Start at the current tier, never award pre-upgrade milestones.
                // A busy day can earn several future visits, still one per day.
                box.ClaimedTier=mask==0 ? tier : box.ClaimedTier+1;
                box.ClaimedDate=Through;
                box.Last=item;
                box.Mask=mask | (1<<item);
                return item;
            }
            return -1;
        }
    }
}
