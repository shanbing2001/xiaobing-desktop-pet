using System;
using System.Linq;
using System.IO;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
namespace Xiaobing
{
    internal sealed partial class LinkWindow
    {
        void SnowPage(int p){
            string[] names={"原画与动作","互动道具","雪灵图鉴","共同回忆","科研与天气"};
            for(int j=0;j<5;j++){int n=j+11;Btn(Body,names[j],j*139,0,132,35,()=>Page(n),p==n?"#235678":"#DDF0F7",p==n?"#FFFFFF":navy);}
            if(p==11)ShowFox100();
            if(p==12)ShowToys100();
            if(p==13)ShowEggs100();
            if(p==14)Memories100();
            if(p==15)Connect100();
        }
        void ShowFox100(){
            var s=fox.S100;
            Card(Body,0,46,288,339,"#E5F3FF");Card(Body,299,46,391,339,"#EBF7F5");
            var pic=At(Body,new Image{Width=212,Height=222},38,63);
            long start=Now8;
            var labels=new[]{"挥爪","迈步","拥抱","打盹"};
            var clips=new[]{Move.Wave,Move.Right,Move.Cuddle,Move.Sleep};
            int activePose=0;
            int shown=-1;
            Action paint=delegate{
                Move m=clips[activePose];
                int duration=Animation.Get(m).Duration;
                long t=fox.Book.Seven.Motion?(Now8-start)%(duration+(m==Move.Sleep?1250:0)):new[]{380,170,620,1510}[activePose];
                int index=Motion106.Index(m,t);
                int id=activePose*Motion106.Count+index;
                if(shown==id)return;
                shown=id;
                var pose=Motion106.Sample(m,Motion106.At(m,index),fox.D8.Theme);
                pic.Source=art.Preview106(pose,fox.D8.Theme,fox.D8.Style,fox.Book.Wear,fox.Worn+1);
            };
            for(int j=0;j<labels.Length;j++){
                int k=j;Btn(Body,labels[k],13+66*j,292,62,35,()=>{activePose=k;start=Now8;paint();},"#FFFFFF",navy);
            }
            paint();if(fox.Book.Seven.Motion)Repeat(16,paint);
            Btn(Body,"重播出场",15,338,123,37,()=>Leave(211),navy,"#FFFFFF");
            Btn(Body,"打开试衣间",147,338,125,37,()=>Page(4),"#FFFFFF",navy);
            At(Body,Text("经典原画",17,teal,true),316,63);
            At(Body,Text("原画补帧随步速变化，试衣间可逐帧对比。",13,sub),316,98);
            Btn(Body,"全部动作",557,62,110,35,()=>Page(9),"#FFFFFF",teal);
            var welcome=Check("启动时播放动画",!s.SkipWelcome,318,139);
            var mind=Check("自主行为",!s.QuietMind,508,139);
            welcome.Click+=delegate{s.SkipWelcome=welcome.IsChecked!=true;fox.Save();};
            mind.Click+=delegate{s.QuietMind=mind.IsChecked!=true;fox.Save();};
            At(Body,Text("此刻的小冰",16,teal,true),316,176);
            At(Body,Text(Companion.Stages100[fox.Level100]+"  ·  "+fox.Book.Points+" 点",13,sub),502,179);
            var a=fox.Needs100(host.Clock100);
            for(int j=0;j<9;j++){
                int x=316+120*(j%3),y=211+j/3*47;
                At(Body,Text(Companion.Labels100[j],12,sub),x,y);
                At(Body,Text(a[j].ToString(),13,teal,true),x+72,y);
                Card(Body,x,y+23,101,6,"#CFDFE6");Card(Body,x,y+23,Math.Max(1,a[j]),6,j==6 || j==7?"#E6A473":"#47AAA1");
            }
            At(Body,Text(host.Rate95,12,sub),316,356);
            hint.Text="点动作预览当前搭配。首次引导可在右键菜单底部重新打开。";
        }
        void ShowToys100(){
            string[] lines={"顺毛与逆毛","快速左右晃","滚到爪边","伸爪戳泡泡","盯住再扑","凑近闻闻","搂一搂","跳起接盘","来场雪仗","跟着飞舞"};
            for(int j=0;j<10;j++){
                int k=j+1;var panel=new StackPanel();var g=new DrawingGroup();
                using(var d=g.Open()){d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,64,62));Trinket100.Draw(d,k,30,30,520);}
                panel.Children.Add(new Image{Source=new DrawingImage(g),Width=66,Height=60});
                foreach(var text in new[]{Text(Desktop.Toys100[j],15,navy,true),Text(lines[j],12,sub)}){text.HorizontalAlignment=HorizontalAlignment.Center;panel.Children.Add(text);}
                Btn(Body,panel,(j%5)*139,48+j/5*139,131,130,()=>Leave(200+k),j%2==0?"#E2F2FE":"#E4F7EF");
            }
            Btn(Body,"收起道具",5,338,112,38,()=>Leave(200),navy,"#FFFFFF");
            At(Body,Text("选好后把鼠标移到小冰身边。轻点小冰收起，40 秒后也会自动结束。",13,sub),136,348);
            hint.Text="中键轮盘中央可直达道具。原来的桌面玩具仍在互动页。";
        }
        void ShowEggs100(){
            EggTabs102();if(NativePage102){NativeCards102();return;}
            int count=0;
            for(int j=0;j<15;j++){
                int id=j;bool seen=(fox.S100.Discoveries&(1<<j))!=0;if(seen)count++;
                int x=j%3*232,y=86+j/3*60;var stack=new StackPanel();
                stack.Children.Add(Text((j+1).ToString("00")+"   "+(seen?Companion.Eggs100[j]:"尚未发现"),14,seen?teal:navy,true));
                stack.Children.Add(Text(seen?"重温这一刻  ›":Companion.Hints100[j],12,sub));
                Btn(Body,stack,x,y,223,54,()=>{if(seen)Leave(220+id);else hint.Text="线索   "+Companion.Hints100[id];},seen?"#D7F3E9":"#EBF3FC");
            }
            hint.Text="雪灵图鉴   "+count+" / 15     ·     点击已发现的彩蛋可重播。旧版彩蛋保留在心情彩蛋和灵韵手记。";
        }
        void Memories100(){
            var s=fox.S100;int level=fox.Level100;
            Card(Body,0,47,271,338,"#E9F3FE");Card(Body,282,47,410,338,"#E4F6F2");
            At(Body,Text("相伴第 "+fox.Book.Days+" 天",18,navy,true),17,59);
            for(int j=0;j<8;j++){
                bool seen=level>=j;int y=101+j*34;
                At(Body,Text(Companion.Levels100[j].ToString(),13,seen?teal:sub,true),17,y);
                At(Body,Text(Companion.Stages100[j],13,seen?navy:sub,seen),65,y);
                At(Body,Text(Companion.Habits100[j],12,sub),160,y+1).ToolTip=s.Marks[j];
            }
            At(Body,Text(fox.Book.Bond.Paused?"专属记忆已暂停":"小冰记得",17,teal,true),301,59);
            Btn(Body,fox.Book.Bond.Paused?"继续记录":"暂停记录",473,56,92,32,()=>{fox.ChangeBond(!fox.Book.Bond.Paused,false);Page(14);},"#FFFFFF");
            var clear=Btn(Body,"清空记忆",575,56,102,32,delegate{},"#FBE7E4","#934F42");
            clear.Click+=delegate{if((string)clear.Content!="确认清空"){clear.Content="确认清空";hint.Text="将清空专属记忆、偏好及彩蛋记录并暂停记录，保留日记、亲密度、衣服和设置。";return;}
                bool ok=fox.ChangeBond(true,true);Page(14);if(!ok)hint.Text="写入失败，已恢复原记录。";};
            int room=Soul95.Best(fox.S95.Rooms),suit=Soul95.Best(fox.S95.Clothes),food=Soul95.Best(fox.S95.Food);
            string[] list={"最早留存的摸头    "+(String.IsNullOrEmpty(s.FirstHead)?"等你摸摸":s.FirstHead),
                "常穿    "+(suit<0?"还在试穿":Companion.Wardrobe8[suit])+"      常去    "+(room<0?"还在探索":zones8[room]),
                "最爱    "+(food<0?"草莓":new[]{"草莓","牛奶","小鱼","奶油"}[food])+"      一起专注 "+D.FocusCount+" 次     陪你熬夜 "+s.Nights+" 次"};
            for(int j=0;j<list.Length;j++)At(Body,Text(list[j],13,teal),302,102+j*26);
            At(Body,Text("硕士毕业日",13,navy,true),302,192);
            var date=At(Body,new TextBox{Text=s.Graduation,Width=151,Height=32,MaxLength=10,Padding=new Thickness(6,5,2,2),ToolTip="年-月-日，留空取消"},391,186);
            Btn(Body,"保存日期",553,185,121,34,()=>{string value=date.Text.Trim();if(value!="" && !SnowState.Valid(value)){hint.Text="请输入有效日期，例如 2027-06-25。";return;}
                s.Graduation=value;fox.Save();hint.Text=fox.SaveProblem?"保存失败":value==""?"已取消毕业日。":"已记下毕业日 "+value+"。";},navy,"#FFFFFF");
            string[] names={"第七天的信","成长纪念册","毕业照","实验纪念卡"};
            string[] dates={s.Letter,s.Album,s.GraduatePhoto,s.NewBest};
            for(int j=0;j<4;j++){int i=j;bool ok=!String.IsNullOrEmpty(dates[j]);
                Btn(Body,names[j]+(ok?"   保存 ›":"   ·  待解锁"),301+j%2*191,239+j/2*66,181,54,()=>{
                    if(!ok){hint.Text=i==3?"本地收到「指标提升」时，会点亮纪念卡。":"线索   "+Companion.Hints100[i<2?i+11:14];return;}
                    Photo100(i,names[i],dates[i]);
                },ok?"#FFFFFF":"#D5EAE9");
            }
            hint.Text="毕业日按年-月-日填写，生日沿用旧设置。点击已解锁的纪念品可导出 PNG。";
        }
        internal BitmapSource Card100(int id,string title,string date){
            var v=new DrawingVisual();
            using(var d=v.RenderOpen()){
                d.DrawRectangle(new LinearGradientBrush(Ink("#D1ECFF").Color,Ink("#FDEBF3").Color,70),null,new Rect(0,0,860,1020));
                d.DrawRoundedRectangle(Ink("#DFFFFFFF"),new Pen(Brushes.White,3),new Rect(44,44,772,932),40,40);
                Action<string,int,int,string> type=(message,size,y,color)=>{
                    var text=new FormattedText(message,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,new Typeface("Microsoft YaHei UI"),size,Ink(color),1);
                    d.DrawText(text,new Point(430-text.Width/2,y));};
                type(title,54,99,navy);type(date,26,186,sub);
                int[] themes=id==1?new[]{0,Math.Max(0,Soul95.Best(fox.S95.Clothes)),fox.D8.Theme}:new[]{id==2?19:id==3?17:0};
                for(int j=0;j<themes.Length;j++){
                    var src=art.ClassicLook(new Frame(id==1?new[]{3,4,75}[j]:id==0?74:id==2?3:32,3),themes[j],0);
                    d.DrawImage(src,id==1?new Rect(65+244*j,312,240,260):new Rect(222,239,416,451));
                }
                string name=fox.Book.Link.Name;
                type(id==0?(name.Length>0?name+"，":"")+"谢谢你，把桌角分给我一小块。":id==1?"从第一次挥爪，到一起看星星。":id==2?"毕业快乐！下一段旅程也一起走吧。":"今天的实验，又向前迈了一步。",29,718,teal);
                type(id==0?"第七天了，我还是会在你靠近时竖起耳朵。":id==1?"我们一起度过了第一个月。":id==2?"小小的学位帽，也有大大的梦想。":"这份进步，值得好好收藏。",25,778,sub);
                type("小冰   ·   经典原画",23,896,navy);
            }
            var b=new RenderTargetBitmap(860,1020,96,96,PixelFormats.Pbgra32);b.Render(v);b.Freeze();return b;
        }
        void Photo100(int id,string name,string date){
            LocalExport(()=>LocalExports.Picture(name+"-"+date,output=>{
                var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(Card100(id,name,date)));
                png.Save(output);
            }));
        }
        void Connect100(){
            var s=fox.S100;
            for(int j=0;j<2;j++){
                bool lab=j==0;int x=351*j;string path=lab?s.LabFile:s.WeatherFile;
                Card(Body,x,48,339,223,lab?"#E6F3FF":"#E6F7F4");
                At(Body,Text(lab?"IMMUGATE  ·  本地状态":"桌边天气",16,navy,true),x+17,61);
                At(Body,Text(path==""?"暂未连接":"已连接本地文件",12,sub),x+18,97).ToolTip=path;
                Btn(Body,"选择状态文件",x+17,128,149,36,()=>{
                    var file=new OpenFileDialog{Filter="本机文本|*.txt;*.status"};
                    if(file.ShowDialog(this)!=true)return;
                    if(file.FileName.StartsWith(@"\\") || file.FileName.Length>512){hint.Text="请选择本机文本文件。";return;}
                    if(lab)s.LabFile=file.FileName;else s.WeatherFile=file.FileName;
                    fox.Save();host.ResetSignals100();Page(15);
                },navy,"#FFFFFF");
                Btn(Body,"断开",x+178,128,82,36,()=>{if(lab)s.LabFile="";else s.WeatherFile="";fox.Save();host.ResetSignals100();Page(15);},"#FFFFFF");
            }
            At(Body,Text("读到的信号    "+host.Latest100,13,teal,true),17,183);
            At(Body,Text("仅认下方关键词，不连接服务器。",13,sub),17,219);
            var combo=Choice("手动天气",Desktop.Weather100,s.Weather,368,180);
            combo.SelectionChanged+=delegate{if(combo.SelectedIndex>=0){s.Weather=combo.SelectedIndex;fox.Save();host.ResetSignals100();}};
            At(Body,Text("文件优先，可填放晴、小雨、飘雪、落樱、秋叶。",12,sub),368,225);
            for(int j=0;j<8;j++){int k=j+1;Btn(Body,Desktop.Lab100[k],j%4*174,283+50*(j/4),165,43,()=>Leave(240+k));}
            hint.Text="点按钮可预演。可选本地 UTF-8 文本，首行一个状态词，每 4 秒读取一次。不执行文件内容。";
        }
    }
}
