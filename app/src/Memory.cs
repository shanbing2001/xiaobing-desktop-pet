using System;
using System.Collections.Generic;
using System.Globalization;

namespace Xiaobing
{
    // Derive preferences from counts that already belong to the pet diary.
    // No desktop content, typed messages or pointer history is stored.
    internal sealed class Habits
    {
        internal int Pats,Plays,Studies,Nights,Parties,Chats,Photos,Meals;
        internal readonly int[] Food=new int[4];
        internal static readonly string[] Snacks={"草莓","牛奶","小鱼饼","冰淇淋"};
        internal int Favorite
        {
            get
            {
                int k=0;
                for(int i=1;i<4;i++) if(Food[i]>Food[k]) k=i;
                if(Food[k]<3) return -1;
                for(int i=0;i<4;i++) if(k!=i && Food[k]==Food[i]) return -1;
                return k;
            }
        }
        internal string Flavor { get {return Favorite<0?"口味还在探索中":"最爱"+Snacks[Favorite];} }
        internal string Character
        {
            get
            {
                int play=Plays*3, calm=Studies*3, care=Pats;
                if(Math.Max(play,Math.Max(calm,care))<3) return "好奇宝宝";
                return play>calm && play>care ? "活泼玩伴" : calm>=care && calm>0 ? "安静书友" : "黏人小狐狸";
            }
        }
        internal Habits(Diary book)
        {
            foreach(var p in book.Pages)
            {
                Pats+=p.Head+p.Ears+p.Cheeks;
                Plays+=p.Wins;Studies+=p.Focus+p.Codes+p.Reads;
                if(p.NightSeen || p.Late>0) Nights++;
                Food[0]+=p.Berry;Food[1]+=p.Milk;Food[2]+=p.Fish;Food[3]+=p.Cream;
                Parties+=p.Cheers;Chats+=p.Talks;Meals+=p.Meals;if(p.Photo) Photos++;
            }
        }
    }

    public sealed partial class Diary
    {
        internal static bool ValidBirthday(int value)
        {
            int month=value/100,day=value%100;
            return month>=1 && month<=12 && day>=1 && day<=DateTime.DaysInMonth(2000,month);
        }
        internal static readonly string[] EggNames={"画颗爱心","捂住耳朵","草莓饱饱","扑向光标","七日合影","满月来信","生日蛋糕","跨年烟花"};
        internal static readonly string[] Clues={"在小冰附近，从心形上方的凹口开始，画完一圈回到凹口。","12 秒内轻点耳朵 3 次，点与点之间稍停一下。","连续喂 5 颗草莓，中途不换点心。","在小冰面前快速来回晃动鼠标几次。","相伴满 7 天，解锁相机动作。","相伴满 30 天，收下小冰亲手写的信。","填写生日月日后，生日当天来看看吧。","12 月 31 日晚 8 点至元旦凌晨 2 点。"};
        internal bool Found(int index) {return (Eggs&(1<<index))!=0 || (index==4 && Days>=7) || (index==5 && Days>=30);}
        internal string Recollection(bool yesterday)
        {
            for(int i=Pages.Count-2;i>=0;i--)
            {
                var p=Pages[i];
                bool prev=(Parse(Through)-Parse(p.Date)).Days==1;
                if(yesterday && !prev) break;
                string when=prev?"昨天":p.Date.Substring(5).Replace("-"," 月 ")+" 日";
                if(p.Wins>0)
                {
                    int[] n={p.ThrowsWon,p.HidesWon,p.FluttersWon,p.SnowsWon,p.PairsWon,p.LightsWon,p.JumpsWon,p.FishWon};
                    int j=0;for(int k=1;k<n.Length;k++)if(n[k]>n[j])j=k;
                    return when+"我们玩了 "+n[j]+" 局"+GardenRun.Titles[j]+"，还想再来一局吗？";
                }
                if(p.Meals>0) return when+"你给我准备了 "+p.Meals+" 份点心。我还记得"+(p.Berry>0?"草莓":p.Milk>0?"牛奶":p.Cream>0?"冰淇淋":"小鱼饼")+"的味道。";
                if(p.Focus+p.Codes+p.Reads>0) return when+"我们一起专心做事。今天也陪你慢慢来。";
                if(p.Touches>0) return when+"你摸了我 "+p.Touches+" 次，我的耳尖还暖着呢。";
                if(p.Photo) return when+"你为我留了一张纪念照，还在那天的日记里。";
            }
            return yesterday?"昨天没有记下这些互动，我们从今天开始吧。":"认识你的第 "+Days+" 天，今天你摸了我 "+Page.Touches+" 次，给了我 "+Page.Meals+" 份点心。";
        }
        internal string Letter()
        {
            var h=new Habits(this);
            return "给一直陪我的你\n\n"+Met+"，我第一次在你的桌面上落脚。到今天，我们已经认识 "+Days+" 天了。\n\n"+
                (h.Pats==0 ? "有时候，我喜欢就这么安静地坐在桌角。" : "你摸过我的脑袋、耳朵和脸颊，一共有 "+h.Pats+" 次。那些温柔的小事，我都记下来了。")+
                (h.Plays>0?" 我们还一起完成了 "+h.Plays+" 局游戏。":"")+
                (h.Favorite>=0?" 下次吃"+Habits.Snacks[h.Favorite]+"，留一口给你。":"")+
                "\n\n忙的时候，尽管去做你想做的事。等你回来，蓝围巾旁边还是给你留着一个位置。\n\n小冰   ❄";
        }
        internal string Album()
        {
            var h=new Habits(this);
            return "从 "+Met+" 到 "+Through+"   ·   "+Days+" 天\n\n我们有 "+Pages.Count+" 页日记，留下 "+h.Photos+" 张纪念照。一起完成了 "+h.Plays+" 局游戏、"+h.Studies+" 次专注或学习陪伴，庆祝过 "+h.Parties+" 次。你送了我 "+h.Meals+" 份点心，还陪我聊了 "+h.Chats+" 句。\n\n"+Recollection(false)+"\n\n这些日子里，你一直是我最熟悉的那个人。";
        }
    }

    internal sealed class Conversation
    {
        int turn;
        string pending="";
        static bool Has(string input,params string[] keys)
        {
            foreach(string k in keys) if(input.Contains(k)) return true;
            return false;
        }
        static string KeepsakeReply(string m,Diary d)
        {
            int count=0;
            for(int i=0;i<Diary.KeepsakeNames.Length;i++)
            {
                bool seen=(d.KeepsakeMask&(1<<i))!=0;
                if(seen) count++;
                if(m.Contains(Diary.KeepsakeNames[i]))
                    return seen ? Diary.KeepsakeNotes[i] : "这件还没找到呢。多陪我玩一会儿，我们一起攒齐六件吧。";
            }
            if(Has(m,"怎么","下一","再送","获得","解锁") && count<6)
                return "第一次陪我玩就能收到一件。之后亲密度每到一个新的整十数，我就再准备一件，每天最多送一件哦。";
            if(d.LastKeepsake<0) return "我把第一份小纪念藏在爪心里啦。来摸摸我的头吧！";
            return (count==6 ? "六件纪念品都集齐啦！" : "我们已经收集了 "+count+" 件纪念品。")+
                "最近这件是「"+Diary.KeepsakeNames[d.LastKeepsake]+"」。"+Diary.KeepsakeNotes[d.LastKeepsake];
        }
        internal string Reply(string message,Companion b,long t)
        {
            string m=(message??"").Trim().ToLowerInvariant();
            if(m.Length==0) return "";
            if(m.Length>180) m=m.Substring(0,180);
            var d=b.Book; var h=new Habits(d);
            d.Page.Talks++;
            string prev=pending;pending="";
            Move move=Move.Wave;string reply;
            var bond=d.Bond;
            if(Has(m,"删除记忆","忘掉记忆","清空记忆","暂停记忆","暂停记录","关闭记忆","开启记忆","删除偏好"))
            {move=Move.Think;reply="可以在「小冰的心事」里暂停记录，或清除当前的专属记忆。日记和亲密度会保留。";}
            else if(Has(m,"作息","经常什么时候","通常什么时候","常在哪个时段","几点来找你","什么时间工作","一般什么时候"))
            {move=Move.Read;reply=bond.Schedule();}
            else if(Has(m,"摸哪里","摸哪儿","摸什么地方","摸我哪里","摸你的哪","摸你哪","摸我的哪","摸哪","抚摸偏好","喜欢摸"))
            {move=Move.Wag;reply=bond.TouchLine();}
            else if(Has(m,"最常喂","经常喂","常吃什么","喂过最多","喂得最多","吃得最多"))
            {move=Move.Tongue;reply=bond.TasteLine();}
            else if(Has(m,"第一次见面","初次见面","第一次相遇","初次相遇","初遇那天","哪天认识","何时认识","什么时候认识"))
            {move=Move.Letter;reply="我们在 "+d.Met+" 第一次见面。今天是第 "+d.Days+" 天啦！";}
            else if(Has(m,"第一次","里程碑","最早的记忆"))
            {
                int index=Has(m,"花开","开花")?6:Has(m,"送礼","礼物","纪念品")?5:Has(m,"游戏","一起玩")?3:
                    Has(m,"专注","工作","学习")?4:Has(m,"摸","抚")?1:Has(m,"喂","吃","点心")?2:Has(m,"家","小屋")?7:0;
                if(index==5 && bond.First[5]==null)index=8;
                move=Move.Read;
                reply=bond.First[index]==null?"这一页还没有日期呢。去「小冰的心事」看一看吧。":
                    bond.First[index]+"，"+BondState.Moments[index]+"。"+BondState.Lines[index];
            }
            else if(Has(m,"饱腹","吃饱","精力值","还有精力","好奇心","愉悦度","依恋感","六项状态","你的状态","你饿不饿","你饿了吗"))
            {
                move=Move.Think;
                reply=(bond.Paused?"专属记忆暂停了。":"")+"现在的亲密度是 "+d.Points+"，愉悦度 "+bond.Joy+"，饱腹感 "+bond.Fullness+
                    "，精力 "+bond.Energy+"，好奇心 "+bond.Curiosity+"，依恋感 "+bond.Attachment+"。离开几天也不会扣分哦。";
            }
            else if(Has(m,"什么性格","你的性格","你性格","性格变化","性格倾向","性格成长","黏人吗","粘人吗") || m=="性格")
            {move=Move.Wag;reply=bond.KindLine();}
            else if(Has(m,"你记得什么","专属记忆","关于我的记忆","你知道我什么","我的习惯"))
            {move=Move.Read;reply=bond.Paused?"专属记忆已经暂停，你可以在「小冰的心事」里继续记录。":bond.TouchLine()+bond.TasteLine();}
            else if(Has(m,"纪念品","小纪念","收藏","小物件","小礼物","收集了","小宝物") || Has(m,Diary.KeepsakeNames))
            {move=Move.Paw;reply=KeepsakeReply(m,d);}
            else if(Has(m,"在做什么","在干什么","在忙什么","忙啥","在干嘛","在干吗","在做啥","在干啥","你干嘛","现在做什么","现在干什么","你在玩什么"))
            {move=Move.Wave;reply="我这会儿"+b.LifeActivity+"。你呢，今天忙得怎么样？";}
            else if(!Has(m,"我心情","我的心情","我今天","我现在","我不开心") &&
                (Has(m,"你开心吗","你开心嘛","你开心不","你还好吗","你感觉","你现在感觉","你今天感觉","你累吗","你累不累") ||
                 (Has(m,"心情") && Has(m,"你","小冰","怎么样","如何","好不好","好吗","怎样","现在","？","?")) || m=="心情"))
            {
                move=Move.Wag;
                string mood=b.LifeFeeling;
                reply="我现在"+(mood=="想贴贴" || mood=="困困的" ? "" : "很")+mood+"。你愿意把今天的心情也告诉我吗？";
            }
            else if(Has(m,"昨天","上次","还记得","回忆","以前"))
            {move=Move.Think;reply=d.Recollection(m.Contains("昨天"));}
            else if(Has(m,"今天做","今天干","今天玩","今天的","日记","几次"))
            {move=Move.Read;reply="今天有 "+d.Page.Touches+" 次轻抚、"+d.Page.Meals+" 份点心、"+d.Page.Wins+" 局游戏。我们已经聊了 "+d.Page.Talks+" 句。";}
            else if(!Has(m,"没有失败","没失败") && Has(m,"失败","没成功","没有成功","没完成","没有完成","没做完","不顺","报错","没通过","没过","崩了","出错","bug","没跑通","不理想","搞砸"))
            {move=Move.Comfort;reply="这次辛苦啦。先靠着我歇一下吧。想听我帮你理一理下一步，还是想安静待会儿？";pending="help";}
            else if(Has(m,"难过","不开心","累","焦虑","烦","压力","紧张","伤心","委屈","抱抱","不好","孤单","崩溃","加油","没精神","困了"))
            {move=Move.Comfort;reply=turn%2==0?"给你一个毛茸茸的抱抱。今天不用把所有难题都解决，先陪我喝口水吧。":"我往旁边挪了一小步，这里给你靠。要不要把最难的那件事先放五分钟？";pending="rest";}
            else if(Has(m,"安静","待会","不用了","歇会","陪着"))
            {move=Move.NightLight;reply="好，我抱着小枕头在你身边。你想说话的时候再叫我。";}
            else if(Has(m,"下一步","怎么办","理一理") || (prev=="help" && Has(m,"好","嗯","行","可以","想","说说")))
            {move=Move.Read;reply="先写下你原本期待的结果，再记下实际发生了什么。挑最先出问题的一小步试一次，我陪你。";}
            else if(prev=="rest" && Has(m,"好","嗯","行","可以","想"))
            {move=Move.Water;reply="来，捧起杯子，肩膀放松一下。我也跟你一起休息。";}
            else if(Has(m,"生日","跨年","彩蛋"))
            {move=Move.Paw;reply="去「彩蛋」页看看吧。生日只要填月日。也可以试着在我附近画个爱心。";}
            else if(Has(m,"恭喜","成功","没失败","没有失败","开心","完成","搞定","跑通","过了","做到了","庆祝","棒"))
            {move=Move.Cheer;reply="彩带准备好了！这一步是你亲手做成的，我要在今天的日记里给你记一笔。";}
            else if(Has(m,"几天","认识","亲密","解锁","等级","成长"))
            {move=Move.Paw;reply="从 "+d.Met+" 到现在是第 "+d.Days+" 天啦，亲密度 "+d.Points+" 点。"+(d.Unlocked==Diary.Gates.Length?"所有奖励都到手啦。":"再来 "+(Diary.Gates[d.Unlocked]-d.Points)+" 点就能解锁"+Diary.UnlockNames[d.Unlocked]+"。");}
            else if(Has(m,"喜欢吃","最爱","点心","草莓","吃什么","牛奶","偏好","饿"))
            {move=Move.Tongue;reply=h.Favorite<0?"我的口味还没定呢。小窝里有四种点心，陪我尝尝吧。":"我最爱"+Habits.Snacks[h.Favorite]+"！你给我吃过 "+h.Food[h.Favorite]+" 份，我都记得。";}
            else if(Has(m,"性格","你是谁","自己","什么样"))
            {move=Move.Wag;reply="我是小冰，最近像个"+h.Character+"。我会根据我们一起玩的游戏、摸摸和学习记录慢慢变化。";}
            else if(Has(m,"晚安","睡觉","熬夜","深夜"))
            {move=Move.NightLight;reply="小枕头已经抱好啦。给明天留一点力气，晚安。";}
            else if(Has(m,"早安","早上","早呀"))
            {move=Move.Stretch;reply="早呀！和我一起伸个懒腰。今天先挑一件最想做的小事吧。";}
            else if(Has(m,"计时","定时","提醒","闹钟"))
            {move=Move.Think;reply=d.AlarmUtc>0?"计时还剩 "+b.AlarmText(DateTime.UtcNow)+"。到点我会举爪提醒你。":"去「书桌」输入分钟数，再点开始。到时我会提醒你，记得让我留在桌面上。";}
            else if(Has(m,"论文","科研","读书","看书","面试","复习","学习"))
            {move=Move.Read;reply=m.Contains("面试")?"试着用三句话讲给我听吧。解决了什么问题？为什么这么选？结果怎么样？":"把今天最想写清楚的结论先写成一句话吧。想让我一直翻书，可以在「书桌」打开论文陪伴。";}
            else if(Has(m,"实验","代码","编程","程序","跑模型","python","java","immugate"))
            {move=Move.Code;reply="我也把电脑打开啦。「书桌」里可以开编程陪伴和实验计时，等你来告诉我结果。";}
            else if(Has(m,"玩","游戏","球","雪花","蝴蝶"))
            {move=Move.Invite;reply="球已经叼来啦！右键去「庭院」，我们玩一局吧。";}
            else if(Has(m,"喜欢你","爱你","想你","谢谢","好可爱","想我"))
            {move=d.Points>=15?Move.Love:Move.Wag;reply="听到了，耳尖都暖起来啦。有你陪着，我很开心。";}
            else if(Has(m,"你好","嗨","小冰","在吗","hello","hi","回来"))
            {move=Move.Wag;reply=turn%2==0?"我在呀！今天想摸摸头，还是陪我玩一局？":d.Recollection(false);}
            else
            {
                move=Move.Think;
                string[] choices={"这句我还没学会。可以和我说说今天的心情，或者问问我喜欢吃什么。","我在听。想让我陪你写代码、读论文，还是和我聊聊昨天？","我的离线词库还小。试试告诉我「实验失败了」或「今天完成啦」。"};
                reply=choices[turn%choices.Length];
            }
            turn++;b.Play(move,t);b.Save();return reply;
        }
    }
}
