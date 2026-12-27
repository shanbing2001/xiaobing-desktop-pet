using System;
using System.Collections.Generic;
namespace Xiaobing {
    public sealed partial class Diary {
        // 0 = standard status / first performance. Positive values are one-based.
        public int BloomBadge, BloomFavorite;
    }
    // The original pages are authoritative, including pages created before 10.5.
    // Only the four game counts, claimed wishes and two display choices are new.
    internal sealed class BloomProgress {
        internal static readonly string[] Skills={"暖心","活力","灵巧","好奇"};
        internal static readonly string[] Ways={"轻摸、喂食、抱抱","庭院游戏、出游、击掌","换装、合照、打理小屋","本地聊天、专注、读书"};
        internal static readonly string[] Titles={"雪团初醒","探头小狐","蓝巾玩伴","林间信使","晨光旅人","月下向导","极光魔术师","星河领航员","雪境守护者","四季同行"};
        internal static readonly int[] Ranks={0,16,44,90,160,260,420,650,960,1400};
        internal static readonly int[] Gates={0,12,48};
        internal static readonly string[] Badges={
            "暖手炉","追风爪","巧手狐","问号尾巴","心愿邮差","小小行家","满天星","踏雪成诗",
            "围巾守护者","逐光小将","月光巧匠","星图学者"
        };
        internal static readonly string[] Rules={
            "暖心达到 12","活力达到 12","灵巧达到 12","好奇达到 12",
            "完成 8 个心愿","玩过全部四种新游戏","学会全部 12 套动作","在 7 个不同日子玩新游戏",
            "暖心达到 100","活力达到 100","灵巧达到 100","好奇达到 100"
        };
        internal readonly int[] Score=new int[4];
        internal int Wishes,DaysPlayed,PlayedMask,Level,Total;
        internal int ActionCount{get{int n=0;for(int i=0;i<12;i++)if(Knows(i))n++;return n;}}
        internal static void Normalize(Diary b){
            if(b.BloomBadge<0||b.BloomBadge>Badges.Length)b.BloomBadge=0;
            if(b.BloomFavorite<0||b.BloomFavorite>12)b.BloomFavorite=0;
            if(b.Pages==null)return;
            foreach(var p in b.Pages){
                if(p==null)continue;
                if(p.BloomWishes<0||p.BloomWishes>15)p.BloomWishes=0;
                if(p.BloomPlays==null)continue;
                if(p.BloomPlays.Length!=4){p.BloomPlays=null;continue;}
                for(int i=0;i<4;i++)p.BloomPlays[i]=Math.Min(9999,Math.Max(0,p.BloomPlays[i]));
            }
        }
        internal static int Wins(DayPage p,int i){return p.BloomPlays==null||p.BloomPlays.Length!=4?0:p.BloomPlays[i];}
        internal static bool Claimed(DayPage p,int i){return (p.BloomWishes&(1<<i))!=0;}
        internal static int Daily(DayPage p,int i){
            long n;
            switch(i){
                case 0:n=(long)p.Head+p.Cheeks+p.Ears+p.Belly+p.Tail+2L*(p.Berry+(long)p.Milk+p.Cream+p.Fish+p.Cuddles+p.Embraces+p.Hearts);break;
                case 1:n=3L*(p.ThrowsWon+(long)p.HidesWon+p.FluttersWon+p.SnowsWon+p.PairsWon+p.LightsWon+p.JumpsWon+p.FishWon)+2L*p.Trips+p.Wave;break;
                case 2:n=2L*p.Outfits+(p.Photo?3:0)+2L*(p.Sprinkles+(long)p.Renovations+p.HousePhotos+p.Flowers+p.GardenBlooms);break;
                default:n=(long)p.Talks+4L*p.Focus+2L*(p.Codes+(long)p.Reads+p.VisitsAtHome+p.Timers);break;
            }
            return (int)Math.Max(0L,Math.Min(12L,n));
        }
        internal static int Target(DayPage p,int i){return 2+(int)(((long)p.Day+i)%3);}
        internal static bool Ready(DayPage p,int i){return Wins(p,i)>0||Daily(p,i)>=Target(p,i);}
        internal static int GameScore(int n){return n<=0?0:n==1?6:n==2?10:12;}
        internal static int Today(DayPage p,int i){
            return Daily(p,i)+GameScore(Wins(p,i))+(Claimed(p,i)?4:0);
        }
        internal BloomProgress(Diary book){
            foreach(var day in book.Pages){
                bool played=false;
                for(int i=0;i<4;i++){
                    Score[i]+=Today(day,i);
                    if(Wins(day,i)>0){PlayedMask|=1<<i;played=true;}
                    if(Claimed(day,i))Wishes++;
                }
                if(played)DaysPlayed++;
            }
            foreach(int n in Score)Total+=n;
            while(Level+1<Ranks.Length&&Total>=Ranks[Level+1])Level++;
        }
        internal bool Knows(int id){return id>=0&&id<12&&Score[id/3]>=Gates[id%3];}
        internal int Favorite(Diary book){return Knows(book.BloomFavorite-1)?book.BloomFavorite-1:0;}
        internal bool Earned(int id){
            if(id<0||id>=12)return false;
            if(id<4)return Score[id]>=12;
            if(id>=8)return Score[id-8]>=100;
            return id==4?Wishes>=8:id==5?PlayedMask==15:id==6?ActionCount==12:DaysPlayed>=7;
        }
        internal static string Worn(Diary book){
            int id=book.BloomBadge-1;
            return id>=0&&id<Badges.Length&&new BloomProgress(book).Earned(id)?Badges[id]:"";
        }
        internal static bool Claim(DayPage p,int i){
            if(i<0||i>=4||!Ready(p,i)||Claimed(p,i))return false;
            p.BloomWishes|=1<<i;return true;
        }
        internal static int Complete(DayPage p,int i){
            if(i<0||i>=4)throw new ArgumentOutOfRangeException();
            int n=Wins(p,i);
            if(p.BloomPlays==null||p.BloomPlays.Length!=4)p.BloomPlays=new int[4];
            p.BloomPlays[i]=Math.Min(n+1,9999);
            return GameScore(n+1)-GameScore(n);
        }
        internal static string Story(DayPage p){
            if(p.BloomPlays==null&&p.BloomWishes==0)return "";
            var parts=new List<string>();
            int wishes=0;
            for(int i=0;i<4;i++){
                int n=Wins(p,i);
                if(n>0)parts.Add(n+" 局"+LinkWindow.BloomGames[i]);
                if(Claimed(p,i))wishes++;
            }
            return (parts.Count>0?"我们一起玩了 "+string.Join("、",parts)+"。":"")+
                (wishes>0?"你帮我完成了 "+wishes+" 个小心愿。":"");
        }
    }
}
