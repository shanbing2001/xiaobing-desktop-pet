using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Linq;
namespace Xiaobing {
    internal sealed partial class LinkWindow {
        static readonly string[] bloomGreetings={
            "借我一点暖意","今天想跑两步","帮我打扮一下","陪我学点新东西",
            "想要一个抱抱","爪子痒痒的","跟我练练手","我们去探险吧",
            "小肚子咕咕叫","尾巴准备好啦","来点小巧思","想听你讲故事"
        };
        void BloomWishes(){
            DayPage p=fox.Book.Page;
            for(int i=0;i<4;i++){
                int k=i;
                int x=i%2*352,y=69+(i/2)*163;
                bool claimed=BloomProgress.Claimed(p,k),ready=BloomProgress.Ready(p,k);
                int goal=BloomProgress.Target(p,k),got=Math.Min(goal,BloomProgress.Daily(p,k));
                Card(Body,x,y,342,154,bloomTint[k]);
                BloomSymbol(Body,k,x+14,y+15,21);
                string title=bloomGreetings[k+4*((p.Day+k)%3)];
                At(Body,Text(title,16,bloomInk[k],true),x+43,y+14);
                At(Body,Text(BloomProgress.Skills[k]+" ＋4",13,bloomInk[k],true),x+266,y+16);
                At(Body,Text(BloomProgress.Ways[k]+"累计 "+goal+" 点",13,navy),x+16,y+48);
                At(Body,Text("或完成一局「"+BloomGames[k]+"」",13,navy),x+16,y+71);
                BloomBar(Body,x+16,y+114,123,ready?1:(double)got/goal,bloomColor[k],"#FFFFFF");
                At(Body,Text(claimed?"已领取":ready?"已完成":got+" / "+goal,12,bloomInk[k],true),x+150,y+108);
                var button=Btn(Body,claimed?"再玩一次":ready?"领取  +4":"去玩",x+210,y+98,117,43,delegate{
                    if(fox.Book.Page!=p){BloomPage(1,"新的一天，来看看今天的小心愿。");return;}
                    if(!ready||claimed){StartBloomGame(k);return;}
                    var old=new BloomProgress(fox.Book);
                    if(BloomProgress.Claim(p,k)){fox.Save();BloomReward(old,k,4);}
                    else BloomPage(1,"今天的这份心愿已经完成啦。");
                },ready&&!claimed?bloomInk[k]:"#FFFFFF",ready&&!claimed?"#FFFFFF":bloomInk[k]);
                button.Name="BloomWish"+i;
            }
            BloomMessage("每天每项心愿可以领取一次。普通互动每项每天最多积累 12 点，游戏和心愿另算。没来玩的日子不会扣分。");
        }
        void BloomBadges(BloomProgress stats){
            int worn=fox.Book.BloomBadge-1;
            for(int i=0;i<12;i++){
                int index=i,k=i%4;
                bool earned=stats.Earned(i),on=earned&&i==worn;
                int x=i%4*175,y=69+i/4*107;
                var c=new Canvas{Width=156,Height=87};
                var disc=At(c,new Border{Height=34,Width=34,CornerRadius=new CornerRadius(17),Background=Ink("#FFFFFF")},61,2);
                disc.BorderBrush=Ink(earned?bloomColor[k]:"#CEDBE6");disc.BorderThickness=new Thickness(1);
                BloomSymbol(c,k,69,10,18,!earned);
                if(on)At(c,Text("佩戴中",11,bloomInk[k],true),108,10);
                if(earned&&!on)At(c,Text("已获得",11,bloomInk[k]),108,10);
                var n=At(c,Text(BloomProgress.Badges[i],14,earned?bloomInk[k]:sub,true),0,39);n.Width=156;n.TextAlignment=TextAlignment.Center;
                var rule=At(c,Text(BloomProgress.Rules[i],11,sub),0,64);rule.Width=156;rule.TextAlignment=TextAlignment.Center;
                var b=Btn(Body,c,x,y,169,101,delegate{
                    if(!earned){BloomMessage("「"+BloomProgress.Badges[index]+"」的获得条件是"+BloomProgress.Rules[index]+"。"+BadgeHint(stats,index));return;}
                    fox.Book.BloomBadge=on?0:index+1;fox.Save();
                    BloomPage(2,on?"已取下徽章，恢复原来的心情显示。":"已佩戴「"+BloomProgress.Badges[index]+"」。在小冰主菜单里能看到它。");
                },earned?bloomTint[k]:"#EAF1F8");
                b.Name="BloomBadge"+i;b.ToolTip=earned?on?"点击取下":"佩戴到主菜单":BadgeHint(stats,i);
                if(on){b.BorderBrush=Ink(bloomColor[k]);b.BorderThickness=new Thickness(2);}
            }
            BloomMessage("已获得 "+Enumerable.Range(0,12).Count(stats.Earned)+" / 12 枚徽章。点击已获得的徽章佩戴到小冰主菜单，再点一次可取下。");
        }
        string BadgeHint(BloomProgress stats,int id){
            if(id<4||id>=8)return "当前 "+stats.Score[id%4]+" 点。";
            if(id==4)return "已完成 "+stats.Wishes+" 个。";
            if(id==5)return "已玩过 "+Enumerable.Range(0,4).Count(i=>(stats.PlayedMask&(1<<i))!=0)+" 种。";
            if(id==6)return "已学会 "+stats.ActionCount+" 套。";
            return "已玩 "+stats.DaysPlayed+" 天，不必连续。";
        }
        static readonly string[] bloomNotes={
            "今天我在你的桌角画了个圈，刚好够把尾巴也放进去。\n\n圈外留了一点空，给你放手指。要不要过来碰一下我的爪子？",
            "刚才听见一点响动，我把耳朵竖起来，等了好久。\n\n你一回来，我就赶紧把耳朵放下了。假装我一直在忙。",
            "围巾洗过以后，少了一点熟悉的味道。我戴着它在你的桌角跑了三圈。\n\n嗯，现在又像我们的家了。",
            "我把一片落叶折成信封，写了收件人的名字。走到林子边才想起来，我还没写信。\n\n就把这片叶子送给你吧。",
            "天刚亮，我看见一排脚印从雪地里绕回来。小的那排是我的。\n\n大的那排是我用两只爪子并在一起踩的，像不像我们一起走过？",
            "月亮从窗户这边走到那边，我也跟着挪了好几次窝。\n\n最后还是选了你身边。这里的光刚好够我看清你的手。",
            "我学会了一个小魔术。把一颗星星藏进左爪，吹口气，右爪就能摸出另一颗。\n\n别数我的爪子，快选一颗。",
            "昨晚我在纸上画地图，把最亮的星星连起来，越画越像你送我的围巾。\n\n有了这张图，再远我也认得回家的路。",
            "下雪的时候，我用尾巴把门口的雪扫开，扫出一条弯弯的小路。\n\n走慢一点也没关系。我在路的尽头给你留了盏灯。",
            "最早那个圈已经快看不清了。我重新画了一遍，这次画得大了些。\n\n点心、玩具、我们的来信都放得下。还有你第一次伸过手来的那个位置，仍然空着。"
        };
        void BloomLetters(BloomProgress stats){
            if(bloomLetter<0||bloomLetter>stats.Level)bloomLetter=stats.Level;
            int current=bloomLetter;
            Card(Body,0,70,449,316,"#FFF3DC");
            At(Body,Text("小冰的第 "+(current+1)+" 封信",19,"#71422C",true),23,90);
            At(Body,Text(BloomProgress.Titles[current],13,"#915E36"),24,123);
            var note=At(Body,Text(bloomNotes[current],15,"#553F31"),24,160);
            note.Width=399;note.LineHeight=25;note.TextWrapping=TextWrapping.Wrap;
            At(Body,Text("一只戴蓝围巾的小狐狸",13,"#86502E",true),215,340);
            At(Body,Pic(75,4,69),367,308);
            Card(Body,459,70,235,316,"#EAF2FA");
            At(Body,Text("成长来信   "+(stats.Level+1)+" / 10",16,navy,true),474,86);
            for(int j=0;j<10;j++){
                int idx=j;
                bool unlocked=j<=stats.Level,marked=j==current;
                var b=Btn(Body,unlocked?"第 "+(j+1)+" 封":BloomProgress.Ranks[j]+" 点",471+(j%2)*108,121+50*(j/2),102,44,delegate{
                    if(!unlocked){BloomMessage("再积累 "+(BloomProgress.Ranks[idx]-stats.Total)+" 点成长值就能读到这封信。");return;}
                    bloomLetter=idx;BloomPage(3,"");
                },marked?navy:unlocked?"#FFFFFF":"#DCE7F1",marked?"#FFFFFF":unlocked?navy:sub);
                b.Name="BloomLetter"+j;
            }
            BloomMessage("四项本领的分数相加就是成长值。每升一级，小冰会为你留下一封信。信件可以随时重读。");
        }
    }
}
