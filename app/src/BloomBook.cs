using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Linq;
using Forms=System.Windows.Forms;
namespace Xiaobing {
    internal sealed partial class Desktop {
        void AddBloomTray(){
            trayMenu.Items.Add("成长手账",null,delegate {TrayDo(delegate{
                var w=Extra as LinkWindow;
                if(w!=null&&w.Root.Width>=700){w.Activate();if(!w.InBloom)w.Page(16);}
                else OpenExtra(116);
            },true);});
            var favorite=new Forms.ToolStripMenuItem("拿手动作");
            favorite.Click+=delegate{TrayDo(delegate{
                if(!buddy.Busy)BloomShow.Play(this,new BloomProgress(buddy.Book).Favorite(buddy.Book));
            },true);};
            trayMenu.Opening+=delegate{
                favorite.Text="拿手动作  ·  "+BloomShow.Names[new BloomProgress(buddy.Book).Favorite(buddy.Book)];
                favorite.Enabled=!buddy.Busy&&buddy.AllowsBloom(Now);
                favorite.ToolTipText=favorite.Enabled?"播放你选中的拿手动作":"休息、专注、免打扰或关闭动作时暂停表演";
            };
            trayMenu.Items.Add(favorite);
        }
    }
    internal sealed partial class LinkWindow {
        internal bool InBloom {get{return active==16;}}
        int bloomEpoch,bloomSkill,bloomMove,bloomTab,bloomLetter=-1;
        bool bloomOpened;
        static readonly string[] bloomTint={"#FDE7DF","#FFF1D5","#E5E8FC","#D7F2E9"};
        static readonly string[] bloomInk={"#993C32","#834D10","#514196","#116557"};
        static readonly string[] bloomColor={"#D65850","#DE8C32","#7568CD","#228F77"};
        static readonly string[] bloomGlyph={
            "M12,21 C8,18 2,14 2,8.5 C2,3 8,1 12,6 C16,1 22,3 22,8.5 C22,14 16,18 12,21 Z",
            "M14,1 L4,14 L11,14 L9,23 L21,9 L14,9 Z",
            "M11,2 L14,9 L21,12 L14,15 L11,22 L8,15 L1,12 L8,9 Z M19,1 L20,4 L23,5 L20,6 L19,9 L18,6 L15,5 L18,4 Z",
            "M2,12 A10,10 0 1 1 22,12 A10,10 0 1 1 2,12 Z M6,18 L10,10 L18,6 L14,14 Z"
        };
        static void BloomSymbol(Canvas parent,int k,int x,int y,int size,bool muted=false){
            var icon=new Path{Data=Geometry.Parse(bloomGlyph[k]),Fill=Ink(muted?"#859BAD":bloomColor[k]),Stretch=Stretch.Uniform,
                Width=size,Height=size,IsHitTestVisible=false};
            At(parent,icon,x,y);
        }
        static void BloomBar(Canvas parent,int x,int y,int w,double fraction,string fill,string back){
            var line=At(parent,new Border{Background=Ink(back),Width=w,Height=6,CornerRadius=new CornerRadius(3)},x,y);
            if(fraction<=0)return;
            line.Child=new Border{Background=Ink(fill),Width=Math.Min(w,Math.Max(5,w*fraction)),Height=6,
                CornerRadius=new CornerRadius(3),HorizontalAlignment=HorizontalAlignment.Left};
        }
        void BloomHome(){
            if(!bloomOpened){
                bloomOpened=true;
                var stats=new BloomProgress(fox.Book);
                bloomMove=stats.Favorite(fox.Book);
                bloomSkill=bloomMove/3;
            }
            BloomPage(0,"");
        }
        void BloomMessage(string line){
            hint.Width=683;hint.TextTrimming=TextTrimming.CharacterEllipsis;
            hint.Text=fox.SaveProblem?"未能保存成长记录。请检查「小冰的记忆」目录是否可写。":line;
            hint.ToolTip=hint.Text;
        }
        static int AvailableWishes(DayPage p){
            int n=0;
            for(int i=0;i<4;i++)if(BloomProgress.Ready(p,i)&&!BloomProgress.Claimed(p,i))n++;
            return n;
        }
        void BloomPage(int tab,string note){
            StopPages();Body.Children.Clear();bloomTab=tab;
            var stats=new BloomProgress(fox.Book);
            int level=stats.Level;
            var banner=Card(Body,0,0,694,59,navy);
            banner.Background=new LinearGradientBrush(Ink("#1B4468").Color,Ink("#24696F").Color,12);
            At(Body,Text("Lv."+ (level+1)+"   "+BloomProgress.Titles[level],17,"#FFFFFF",true),16,8);
            bool last=level+1==BloomProgress.Ranks.Length;
            int begin=BloomProgress.Ranks[level],end=last?begin:BloomProgress.Ranks[level+1];
            BloomBar(Body,17,40,113,last?1:(stats.Total-begin)/(double)(end-begin),"#FFD29D","#6087A0");
            At(Body,Text(last?stats.Total+"  已满级":stats.Total+" / "+end+"  成长值",12,"#EFFBFF"),141,33);
            int count=AvailableWishes(fox.Book.Page);
            string[] tabs={"本领",count==0?"今日心愿":"心愿  "+count,"徽章","来信"};
            for(int i=0;i<4;i++){
                int next=i;
                var b=Btn(Body,tabs[i],289+i*99,10,93,39,()=>BloomPage(next,""),i==tab?"#FFFFFF":"#315E78",i==tab?navy:"#F5FBFF");
                b.Name="BloomTab"+i;
                if(i==1&&count>0&&i!=tab){b.Background=Ink("#FFE6C8");b.Foreground=Ink("#82491E");}
            }
            if(tab==0)BloomSkills(stats);
            else if(tab==1)BloomWishes();
            else if(tab==2)BloomBadges(stats);
            else BloomLetters(stats);
            if(!string.IsNullOrEmpty(note))BloomMessage(note);
        }
        void BloomSkills(BloomProgress stats){
            var p=fox.Book.Page;
            int k=bloomSkill;
            if(bloomMove/3!=k||!stats.Knows(bloomMove))bloomMove=k*3;
            int id=bloomMove;
            var bg=Card(Body,0,69,279,318,"#EFF4FC");
            bg.Background=new LinearGradientBrush(Ink(bloomTint[k]).Color,Ink("#EAF3FB").Color,80);
            At(Body,Text(BloomShow.Names[id],17,navy,true),15,80);
            At(Body,Text("已学会 "+stats.ActionCount+" / 12",12,sub),181,85);
            var portrait=At(Body,new Image{Width=204,Height=158,Cursor=Cursors.Hand,ToolTip="点小冰，在桌面上看这个动作"},38,111);
            long start=Now8;
            Action frame=delegate{portrait.Source=BloomShow.Picture(art,id,fox.Book.Seven.Motion?Now8-start:BloomShow.Duration(id)/2);};
            frame();if(fox.Book.Seven.Motion)Repeat(55,frame);
            portrait.MouseLeftButtonUp+=delegate{PlayBloom(id);};
            for(int j=0;j<3;j++){
                int f=k*3+j;
                bool unlocked=stats.Knows(f);
                string label=unlocked?BloomShow.Names[f]:BloomProgress.Gates[j]+" 点解锁";
                var b=Btn(Body,label,8+j*88,277,85,38,delegate{
                    if(!unlocked){BloomMessage(BloomShow.Names[f]+"还差 "+(BloomProgress.Gates[f%3]-stats.Score[k])+" 点"+BloomProgress.Skills[k]+"。试试「"+BloomGames[k]+"」吧。");return;}
                    bloomMove=f;BloomPage(0,"");
                },f==id?navy:"#FFFFFF",f==id?"#FFFFFF":unlocked?navy:"#607188");
                b.Name="BloomMove"+j;b.FontSize=12;
                b.ToolTip=BloomShow.Names[f]+"   ·   "+(unlocked?"点击预览":BloomProgress.Skills[k]+"达到 "+BloomProgress.Gates[j]+" 点");
            }
            Btn(Body,"桌面表演",9,325,126,49,()=>PlayBloom(id),teal,"#FFFFFF").Name="BloomPerform";
            bool pinned=stats.Favorite(fox.Book)==id;
            Btn(Body,pinned?"★  拿手动作":"设为拿手动作",142,325,128,49,delegate{
                fox.Book.BloomFavorite=id+1;fox.Save();
                BloomPage(0,"右键托盘图标，点「拿手动作」就能看小冰表演"+BloomShow.Names[id]+"。");
            },pinned?"#FFEDC2":"#FFFFFF",pinned?"#85520B":navy).Name="BloomPin";
            for(int i=0;i<4;i++){
                int choice=i;
                int v=stats.Score[i];
                var c=new Canvas{Width=183,Height=84};
                BloomSymbol(c,i,7,9,19);
                At(c,Text(BloomProgress.Skills[i],16,bloomInk[i],true),33,7);
                var points=At(c,Text(v+" 点",14,bloomInk[i],true),87,9);points.Width=87;points.TextAlignment=TextAlignment.Right;
                int goal=v<12?12:v<48?48:v<100?100:0;
                BloomBar(c,9,40,164,goal==0?1:(double)v/goal,bloomColor[i],"#FCFDFE");
                At(c,Text(goal==0?"已获得专属徽章":(goal-v)+" 点后解锁"+(goal==100?"专属徽章":BloomShow.Names[i*3+(goal==12?1:2)]),12,bloomInk[i]),8,55);
                var b=Btn(Body,c,291+(i%2)*206,69+i/2*106,198,99,delegate{
                    bloomSkill=choice;bloomMove=choice*3;
                    if(stats.Favorite(fox.Book)/3==choice)bloomMove=stats.Favorite(fox.Book);
                    else if(stats.Knows(bloomMove+2))bloomMove+=2;
                    else if(stats.Knows(bloomMove+1))bloomMove++;
                    BloomPage(0,"");
                },bloomTint[i]);
                b.Name="BloomSkill"+i;b.ToolTip=BloomProgress.Ways[i]+"都能增加"+BloomProgress.Skills[i]+"。";
                if(i==k){b.BorderBrush=Ink(bloomColor[i]);b.BorderThickness=new Thickness(2);}
            }
            Card(Body,291,281,403,106,"#EAF2F9");
            At(Body,Text(BloomProgress.Skills[k]+"  ·  "+BloomGames[k],16,navy,true),305,293);
            int times=BloomProgress.Wins(p,k);
            At(Body,Text(times>=3?"今日已练习 "+times+" 次，继续玩不加点":"完成这局可加 "+(BloomProgress.GameScore(times+1)-BloomProgress.GameScore(times))+" 点"+BloomProgress.Skills[k],12,sub),306,321);
            At(Body,Text("平时也能积累   ·   "+BloomProgress.Ways[k],12,teal),306,355);
            Btn(Body,"一起玩  ›",554,292,125,51,()=>StartBloomGame(k),navy,"#FFFFFF").Name="BloomPlay";
            BloomMessage("选择一项本领，点动作名看预览。每天每款游戏前三次完成加 6、4、2 点，平时的互动也会算进来。");
        }
        void PlayBloom(int id){
            if(!InBloom||!new BloomProgress(fox.Book).Knows(id))return;
            BloomMessage(BloomShow.Play(host,id)?"小冰正在桌面表演「"+BloomShow.Names[id]+"」。":"小冰正在忙或暂停了动作。等休息、专注或免打扰结束后再试。");
        }
        void StartBloomGame(int k){
            if(!InBloom)return;
            if(fox.FocusEnd!=0||fox.Working){BloomMessage("专注结束后再一起玩吧。");return;}
            StopPages();Body.Children.Clear();hint.Text="";hint.ToolTip=null;
            int epoch=++bloomEpoch;
            bloomSkill=k;
            BloomPlay(k,delegate(bool completed){
                if(!InBloom||epoch!=bloomEpoch)return;
                bloomEpoch++;
                if(!completed){BloomPage(bloomTab,"这次先休息一下，随时可以再来。");return;}
                var before=new BloomProgress(fox.Book);
                int added=BloomProgress.Complete(fox.Book.Page,k);
                fox.Save();
                BloomReward(before,k,added);
            });
        }
        void BloomReward(BloomProgress before,int k,int added){
            var after=new BloomProgress(fox.Book);
            string line=added>0?BloomProgress.Skills[k]+" +"+added+"。":"又顺利完成一局！今天这项练习的成长值已拿满。";
            for(int i=k*3+1;i<k*3+3;i++)if(!before.Knows(i)&&after.Knows(i)){
                bloomMove=i;line+="学会了「"+BloomShow.Names[i]+"」！";
            }
            if(after.Level>before.Level)line+="升到 Lv."+(after.Level+1)+"，小冰写了一封新信。";
            if(Enumerable.Range(0,12).Any(i=>!before.Earned(i)&&after.Earned(i)))line+="获得了新徽章。";
            if(AvailableWishes(fox.Book.Page)>0)line+="有心愿可以领取。";
            bloomSkill=k;BloomPage(bloomTab,line);
        }
    }
}
