using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Linq;
using System.IO;
using System.Windows.Media.Imaging;
using System.Globalization;
namespace Xiaobing
{
    internal sealed partial class LinkWindow
    {
        DawnState D{get{return fox.D8;}}
        DispatcherTimer ticker;
        Random rnd=new Random();
        int theme=-1,style,pins108,room=-1;
        long Now8{get{return Sprites.SampleTime;}}
        void Repeat(int delay,Action fn)
        {
            if(ticker!=null)ticker.Stop();
            var timer=ticker=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(delay)};
            timer.Tick+=delegate{if(IsVisible && ticker==timer)fn();};timer.Start();
        }
        void StopPages()
        {
            if(InBloom){hint.Width=double.NaN;hint.TextTrimming=TextTrimming.None;}
            if(ticker!=null){ticker.Stop();ticker=null;}
            if(restorePreview102!=null){restorePreview102();restorePreview102=null;}
            stage=null;
            if(iceChat!=null)iceChat.Detach();
        }
        void NewPage(int page)
        {
            if(page==3)Secrets();if(page==4)Clothes();if(page==5)Town();
            if(page==6)Lab();if(page==7)Chat();if(page==8)Sound();if(page==9)ReviewLooks95(4);
        }
        TextBlock Wrap(string s,double x,double y,double width,double font=13)
        {
            var a=At(Body,Text(s,font,sub),x,y);a.Width=width;a.TextWrapping=TextWrapping.Wrap;return a;
        }
        void Secrets()
        {
            int seen=Enumerable.Range(0,8).Count(i=>(D.Eggs&(1<<i))!=0);
            Card(Body,0,0,694,88,navy);At(Body,Pic(97,4,85),11,0);
            At(Body,Text("此刻 · "+Companion.Feelings[fox.Emotion(fox.Time8)]+"    /    "+fox.Nature,19,"#FFFFFF",true),103,13);
            At(Body,Text(fox.Book.Bond.Paused?"专属记忆已暂停，体验彩蛋不会留记录。":"已发现 "+seen+" / 8     ·     点一张卡片，小冰就会回到桌面表演。",13,"#D3F3F5"),104,50);
            Btn(Body,"给个抱抱",548,23,125,41,()=>Leave(10),"#FFD7BD");
            for(int i=0;i<8;i++)
            {
                int k=i;var p=new StackPanel();p.Children.Add(Pic(89+i,4,79));
                var a=Text(((D.Eggs&(1<<i))!=0?"✓  ":"")+Companion.Secrets[i],14,dark,true);
                a.HorizontalAlignment=HorizontalAlignment.Center;p.Children.Add(a);
                var b=Text(Companion.SecretHint[i],11,sub);b.HorizontalAlignment=HorizontalAlignment.Center;p.Children.Add(b);
                Btn(Body,p,175*(i%4),100+i/4*143,168,136,()=>Leave(22+k),new[]{"#E7F2FD","#F8EDEC","#FDF1D9","#DEF4EE"}[(i+i/4)%4]);
            }
            hint.Text="小冰也会在空闲时自己触发。跟随、专注、免打扰和作息设置都会影响触发时机。";
        }
        bool trying,walkTown;
        void SelectLook(int suit,int accessories,int pins=0)
        {
            theme=suit;pins108=fox.UnlockedPins108(pins);
            style=Accessory108.Clean(accessories,pins108);
            trying=theme!=D.Theme || style!=D.Style || pins108!=fox.Book.Wear || fox.Book.Seven.Suit!=0;
        }
        void WearLook()
        {
            fox.Mix108(theme,style,pins108);KeepLook();
        }
        void KeepLook()
        {
            theme=D.Theme;style=D.Style;pins108=fox.Worn<0?fox.Book.Wear:0;trying=false;
        }
        string LookName
        {
            get{
                if(!trying && D.Theme==0 && D.Style==0){
                    if(fox.Worn>=0)return Companion.Suits[fox.Worn];
                    if(fox.Book.Wear!=0)return "原衣橱搭配";
                }
                int current=trying?theme:D.Theme;
                return current==0 && ((trying?style:D.Style)!=0 || pins108!=0)?"轻装混搭":Companion.Wardrobe8[current];
            }
        }
        ImageSource Sample106(Move move,double elapsed)
        {
            if(OldWardrobe102)return art.Preview106(Motion106.Sample(move,elapsed,0),0,0,fox.Book.Wear,fox.Worn+1);
            int outfit=trying?theme:D.Theme;
            return art.Preview106(Motion106.Sample(move,elapsed,outfit),outfit,trying?style:D.Style,trying?pins108:fox.Book.Wear);
        }
        void Clothes()
        {
            if(!trying)KeepLook();
            Card(Body,0,0,227,380,"#E3F1FB");
            var model=At(Body,new Image{Width=162,Height=175.5,Stretch=Stretch.Fill},32,10);int phase=0;
            long shownAt=Now8;
            var samples=new[]{Move.Idle,Move.Right,Move.Left,Move.Wave,Move.Jump,Move.Rub,Move.Berry,Move.Cuddle,Move.Sleep};
            var pose=samples[0];int lastIndex=-1;
            long displayed=-1;
            Action animateLayer=delegate {
                int length=Animation.Get(pose).Duration;
                long age=fox.Book.Seven.Motion?(Now8-shownAt)%length:pose==Move.Idle?0:pose==Move.Sleep?length-1:length/2;
                int index=Motion106.Index(pose,age);
                if(index==lastIndex && displayed/20==age/20)return;
                model.Source=Sample106(pose,age);displayed=age;lastIndex=index;
            };
            var caption=At(Body,Text("",14,navy,true),0,191);caption.Width=227;caption.TextAlignment=TextAlignment.Center;
            var choices=new ComboBox[5];var tiles=new Button[28];bool load=false;
            Func<int,int> book=k=>k<16?k/8:2+(k-16)/6;
            var tabs95=new Button[4];int collection=theme>0?book(theme-1):0;
            Action<int> switchTo=n=>{
                collection=n;
                for(int j=0;j<tiles.Length;j++)tiles[j].Visibility=book(j)==n?Visibility.Visible:Visibility.Collapsed;
                for(int j=0;j<4;j++){
                    tabs95[j].Background=Ink(j==n?navy:"#E5EDF8");
                    tabs95[j].Foreground=Ink(j==n?"#FFFFFF":dark);
                }
            };
            for(int i=0;i<4;i++){
                int k=i;tabs95[i]=Btn(Body,new[]{"经典","灵韵","雪灵 · 上","雪灵 · 下"}[i],240+i*81,0,76,32,()=>switchTo(k));
            }
            Btn(Body,"对比与逐帧  ›",564,0,129,32,()=>ReviewLooks95(4),"#C6F1E6",teal).Name="CompareLooks";
            var status=At(Body,Text("",12,teal,true),0,215);status.Width=227;status.TextAlignment=TextAlignment.Center;
            var wear=Btn(Body,"穿上",118,242,92,36,()=>{WearLook();Page(4);hint.Text=fox.SaveProblem?"存档写入失败":
                D.Theme>0 && fox.AllowDress105?"已换上「"+LookName+"」。回到桌面后，小冰空闲时会自己表演「"+OutfitScore104.Names[D.Theme]+"」。":
                "已换上「"+LookName+"」，桌面和小镇同步。";},navy,"#FFFFFF");
            var star=StarButton102(568,265,125,34);
            Action<Move> show=m=>{
                pose=m;shownAt=Now8;lastIndex=-1;animateLayer();
                caption.Text=pose==Move.Dress?"专属  ·  "+OutfitScore104.Names[theme]:LookName+"  ·  "+Name102(pose);
            };
            Action render=delegate{
                show(samples[phase]);star();
                status.Text=trying?"试穿中  ·  桌面仍保留原搭配":"已穿上  ·  桌面与小镇同步";
                status.Foreground=Ink(trying?"#9A4723":teal);
                wear.IsEnabled=trying;wear.Content=trying?"穿上":"已穿上";
                for(int j=0;j<tiles.Length;j++)tiles[j].BorderBrush=j==theme-1?Ink("#2082A4"):Brushes.Transparent;
                for(int j=0;j<5;j++){
                    string tip=j==0 && !Sprites.ClassicHat(theme)?"遇到自带帽兜的服装，改用小帽徽":
                        j==3?"探险背包和焦糖小包可分别选择标准、靠里和靠外的位置":"第一项取下这类配件";
                    choices[j].ToolTip=tip+"  ·  "+Parts102(style,pins108);
                    ToolTipService.SetShowOnDisabled(choices[j],true);
                }
            };
            TouchPreview102(model,false,()=>pose,()=>displayed,show,null,new TranslateTransform());
            Btn(Body,"换个姿势",15,242,95,36,()=>{phase=(phase+1)%samples.Length;show(samples[phase]);},"#FFFFFF");
            Action<int,int,int> choose=(n,s,pins)=>{
                bool stay=n==theme && (pose==Move.Left || pose==Move.Right);
                SelectLook(n,s,pins);
                art.Warm102(n,style,pins108);
                phase=stay?Array.IndexOf(samples,pose):0;load=true;if(n>0 && book(n-1)!=collection)switchTo(book(n-1));
                for(int j=0;j<5;j++)choices[j].SelectedIndex=Accessory108.Index(j,style,pins108);
                load=false;render();
                if(!stay && n>0 && fox.Book.Seven.Motion)show(Move.Dress);
                hint.Text=n>0?"专属动作「"+OutfitScore104.Names[n]+"」  ·  点「对比与逐帧」慢放。"+(trying?"点「穿上」后才会更换桌面造型。":"已同步到桌面。"):
                    "轻装模式沿用经典动作，关闭窗口会放弃试穿。";
            };
            Btn(Body,"随机搭配",15,288,95,36,()=>choose(1+rnd.Next(tiles.Length),rnd.Next(1024),0),"#FFDDBE");
            Btn(Body,"恢复经典",118,288,92,36,()=>{fox.Outfit8(0,0);KeepLook();Page(4);hint.Text=fox.SaveProblem?"存档写入失败":"已恢复蓝围巾和经典造型。";},"#FFFFFF");
            Btn(Body,"轻装混搭",15,333,95,35,()=>{
                choose(0,style==0 && pins108==0?2+8+64:style,pins108);
                hint.Text="轻装模式沿用原版动作。选择配件，点「换个姿势」看动态效果，满意后点「穿上」。";
            },"#FBE6B7","#764411").ToolTip="只穿配件，保留原版完整动作。";
            Btn(Body,"去小镇看看",118,333,92,35,()=>Page(5),"#C6F1E6",teal);
            for(int i=0;i<tiles.Length;i++)
            {
                int k=i;var p=new StackPanel();var tile=Pic(i<8?99+i:0,0,65);
                tile.Source=art.ClassicLook(new Frame(0,0),i+1,0);
                p.Children.Add(tile);
                var a=Text(Companion.Wardrobe8[i+1],i==9?10:12,dark,true);a.HorizontalAlignment=HorizontalAlignment.Center;p.Children.Add(a);
                int col=i<16?4:3,pos=i<16?i%8:(i-16)%6,cell=i<16?115:153;
                tiles[i]=Btn(Body,p,240+(pos%col)*cell,38+93*(pos/col),cell-7,87,()=>choose(k+1,style,pins108),i%3==0?"#FDF0E2":i%3==1?"#E3F3EF":"#EDF0FC");
                tiles[i].Name="Suit"+(i+1);
                if(i>=8)tiles[i].ToolTip=Description95[i-8];
            }
            switchTo(collection);
            string[][] parts=accessories102;
            for(int i=0;i<5;i++)
            {
                int k=i;
                var options=i==0 && fox.Book.Points<Diary.Gates[2]?parts[i].Take(7).ToArray():parts[i];
                var cb=choices[i]=At(Body,new ComboBox{ItemsSource=options,Width=86,Height=33,
                    SelectedIndex=Accessory108.Index(i,style,pins108),FontSize=12,Padding=new Thickness(3,6,1,4)},240+91*i,225);
                cb.SelectionChanged+=delegate{
                    if(load || cb.SelectedIndex<0)return;
                    int s=style,pins=pins108;
                    Accessory108.Select(k,cb.SelectedIndex,ref s,ref pins);
                    choose(theme,s,pins);
                    if(k==3 && theme>0 && pose!=Move.Left && pose!=Move.Right){phase=1;show(Move.Right);}
                    hint.Text=Parts102(style,pins108)+(trying?"  ·  点「穿上」应用搭配。":"  ·  已穿上。");
                };
            }
            for(int j=0;j<4;j++){
                int k=j;
                Btn(Body,"存到 "+(k+1),240+j*82,265,75,34,()=>{D.Sets[k]=Accessory108.Code(theme,style,pins108);fox.Save();hint.Text=fox.SaveProblem?"存档写入失败":"搭配 "+(k+1)+" 已保存。";});
                Btn(Body,"试穿 "+(k+1),240+j*82,304,75,34,()=>choose(Accessory108.Theme(D.Sets[k]),Accessory108.Style(D.Sets[k]),Accessory108.Wear(D.Sets[k])),"#D9F3ED");
            }
            Btn(Body,"收藏与最近",568,304,125,34,()=>Shelf102(D.Favorites102.Length==0,0),"#D9F3ED",teal);
            Btn(Body,"动作工作室",240,345,130,34,()=>Studio111(),teal,"#FFFFFF").Name="Studio111";
            Btn(Body,"原衣橱和四季套装",378,345,182,34,()=>Leave(0),"#EAF0F8");
            Btn(Body,"取消试穿",568,345,125,34,()=>{KeepLook();Page(4);},"#FBEEDF");
            render();if(fox.Book.Seven.Motion)Repeat(fox.Book.Link.Quality==0?45:20,animateLayer);
            hint.Text=trying?"直接在左侧摸头、揉脸或碰爪。点「对比与逐帧」看穿搭细节，点「穿上」同步到桌面。":"先选套装和配饰，摸摸左侧的小冰。点「对比与逐帧」放大查看经典原画与穿搭。";
        }
        internal static readonly string[] zones8={"甜点厨房","小小书房","泡泡浴室","户外庭院","雪山乐园","星空营地",
            "IMMUGATE 实验室","AI 开发工作室","樱花花园","海边度假村","森林小火车","云端梦境"};
        bool? freeTown100;
        static readonly string[] play8={"做蛋糕|热牛奶|草莓布丁","看书|记日记|整理书架","洗泡泡澡|吹毛|梳尾巴","野餐|扑蝴蝶|荡秋千","滑雪|堆雪人|打雪仗","搭帐篷|烤棉花糖|看流星"};
        static readonly Move[] sceneMoves={Move.Bake,Move.Milk,Move.Berry,Move.Read,Move.Draw,Move.BrushFur,Move.Kicks,Move.Wind,Move.Groom,Move.Rice,Move.Pounce,Move.Hold,Move.Stride,Move.Winter,Move.Paw,Move.Scarf,Move.Munch,Move.Wish};
        static readonly string[] sayings={"蛋糕出炉啦，分你一半","热牛奶，捧在手心里","最甜的一颗留给你","这一页我读给你听","今天的日记画了我们俩","小书也要排好队","泡泡落在鼻尖上啦","蓬松度，满分！","慢慢梳，尾巴会发光","树荫底下野餐吧","差一点就扑到了","抓紧啦，一起飞","哧溜，一路滑到你身边","给雪人也围条围巾","接招，小雪球！","把帐篷撑起来，最后点亮门口的小灯。","烤到金黄就刚刚好","点一下夜空，让愿望跟着流星飞起来。"};
        DawnScene stage;
#if VERIFY
        internal void TestScene(int i){room=i;Page(5);stage.Act(1,i<6?sceneMoves[3*i+1]:Town100.Clips[3*i-17]);}
#endif
        void Town()
        {
            if(room<0)room=Math.Max(0,Array.IndexOf(zones8,D.LastRoom));
            int z=room;
            bool fresh=z>5;
            for(int i=0;i<6;i++){int j=i+(fresh?6:0);var button=Btn(Body,zones8[j],116*i,0,111,35,()=>{if(j!=room){room=j;Page(5);}},z==j?navy:"#E3EDF9",z==j?"#FFFFFF":dark);if(j==6)button.FontSize=11;}
            var scene=stage=At(Body,new DawnScene(art,fox,z),0,45);
            if(trying)scene.TryOn(theme,style,pins108);
            int toolbarY=z==5?338:57;
            var badge=Card(Body,13,toolbarY,192,31,trying?"#F9FFE9CC":"#F0DFF8F2");
            var title=Text((trying?"试穿中":"已穿上")+"   /   "+LookName,12,trying?"#844119":teal,true);
            title.HorizontalAlignment=HorizontalAlignment.Center;title.VerticalAlignment=VerticalAlignment.Center;
            badge.Child=title;badge.CornerRadius=new CornerRadius(11);badge.IsHitTestVisible=false;
            long entered=Now8,next=entered+17500;
            long drawn=0,explore=entered+430,souvenir=0;
            if(!freeTown100.HasValue)freeTown100=fox.Book.Life.Enabled && D.Voluntary;
            var life=Btn(Body,"",222,toolbarY,119,31,()=>{}, "#EFF8F6ED",teal);
            Action sync=()=>life.Content=freeTown100.Value?"自由生活  ·  开":"自由生活  ·  关";
            sync();
            life.Click+=delegate{freeTown100=!freeTown100.Value;sync();explore=Now8+200;scene.StopRoute100();};
            life.ToolTip="小冰会自己走动、找道具和休息，穿上套装还会偶尔表演。点击动作可以随时接手。";
            Btn(Body,fresh?"‹  返回旧街":"新地图  ›",363,toolbarY,164,31,()=>{room=fresh?0:6;Page(5);},"#FA204869","#FFFFFF");
            fox.Visit95(z);
            Action<int> play=k=>{
                int index=(z%6)*3+k%3;
                scene.Act(k,fresh?Town100.Clips[index]:k<3?sceneMoves[index]:Town95.Moves[index]);
                souvenir=z==10 && k==2?Now8+1420:0;
                hint.Text=fresh?Town100.Lines[index]:k<3?sayings[index]:Town95.Say[index];
                explore=Now8+10800;
                D.LastRoom=zones8[z];fox.Book.Page.VisitsAtHome++;fox.Save();next=Now8+17500;
            };
            string[] extras=(fresh?Town100.Choices[z-6]:Town95.Choices[z]).Split('|');
            for(int i=0;i<3;i++)
            {
                int k=i;
                if(fresh){Btn(Body,extras[k],551,45+43*i,143,38,()=>play(k),"#D9F3EB",teal).ToolTip=Town100.Lines[3*(z-6)+k];continue;}
                Btn(Body,play8[z].Split('|')[i],551,45+43*i,69,38,()=>play(k),"#E5EDFC").FontSize=12;
                var more=Btn(Body,extras[k],625,45+43*i,69,38,()=>play(k+3),"#D9F3EB",teal);
                more.FontSize=12;more.ToolTip=Town95.Say[3*z+k];
            }
            scene.Cursor=System.Windows.Input.Cursors.Hand;
            scene.MouseLeftButtonDown+=(s,e)=>{
                var p=e.GetPosition(scene);e.Handled=true;
                if(scene.MakeWish(p)){hint.Text="收到啦！这颗星星，替你保管小小的心愿。";return;}
                play((fresh?0:3)+Town95.Part(p));
            };
            scene.MouseMove+=(s,e)=>{
                var p=e.GetPosition(scene);scene.LookToward(p);
                string label=scene.Wishing?"点一下许愿":extras[Town95.Part(p)];
                if((scene.ToolTip as string)!=label)scene.ToolTip=label;
            };
            scene.MouseLeave+=delegate{scene.LookToward(null);};
            Btn(Body,"拍全景照",551,177,143,38,()=>{try{scene.Snap();hint.Text="已把「"+LookName+"」的照片放进小冰的家 → 家园相册。";}catch(Exception){hint.Text="无法保存相片，请检查目录。";}},navy,"#FFFFFF");
            Btn(Body,"回家布置家具",551,221,143,36,()=>Leave(12));
            Btn(Body,"打开玩具箱",551,262,143,36,()=>Leave(2));
            var roam=Check("自己串门",walkTown,563,308);
            roam.Click+=delegate{walkTown=roam.IsChecked==true;next=Now8+17500;};
            if(trying){
                Btn(Body,"穿上",551,338,70,37,()=>{WearLook();Page(5);hint.Text=fox.SaveProblem?"存档写入失败":"已穿上「"+LookName+"」，桌面与小镇同步。";},teal,"#FFFFFF");
                Btn(Body,"取消",625,338,69,37,()=>{KeepLook();Page(5);},"#FFEAD4");
            }else Btn(Body,"去试衣间",551,338,143,37,()=>Page(4),"#D9F3EB",teal);
            Repeat(fox.Book.Link.Quality==0?49:fox.Book.Link.Quality==1?33:fox.Book.Link.Quality==2?16:10,()=>{
                if(active!=5 || stage!=scene)return;
                if(souvenir>0 && Now8>=souvenir){
                    souvenir=0;
                    try{scene.Snap();hint.Text="旅行照片已放进「小冰的家 → 家园相册」。";}
                    catch(Exception){hint.Text="旅行照未能保存，请检查目录。";}
                }
                if(scene.TryMeteor(Now8-entered)){
                    hint.Text="一场流星雨！点一下夜空，一起许个愿吧。";
                }
                if(scene.TryAtlas100(Now8-entered))hint.Text="图谱里有一团星星，仔细看，好像一只小雪狐。";
                if(walkTown && Now8>=next && !scene.Acting){room=(z+1)%zones8.Length;Page(5);return;}
                if(freeTown100.Value && !scene.Acting && Now8>=explore && (!walkTown || Now8+16100<=next)){
                    scene.StartRoute100();explore=Now8+21000;
                    hint.Text=Town100.Routes[z];
                }
                if(scene.Acting || scene.IsMouseOver || Now8-drawn>=60){
                    scene.InvalidateVisual();drawn=Now8;
                }
            });
            hint.Text=trying?"试穿不改变桌面。拍照保留当前造型，点「穿上」同步到桌面，点「取消」恢复原搭配。":"点画面的左侧、中间或右侧，试试右栏三个新动作。鼠标移近时，小冰会跟着看。";
            if(scene.TryReport()){
                hint.Text="小冰把迷你研究报告推到你面前。「单兵教授，请审阅！」";
            }else if(freeTown100.Value){
                scene.StartRoute100();explore=entered+21000;
                hint.Text=Town100.Routes[z];
            }
        }
        void Lab()
        {
            var b=fox.Book;D.Day(b.Through);
            Card(Body,0,0,694,92,"#DDF2EC");
            At(Body,Pic(99,0,86),5,2);
            var today=At(Body,Text("",15,teal,true),98,13);
            today.Name="FocusToday106";today.Width=510;today.TextTrimming=TextTrimming.CharacterEllipsis;
            var tree=At(Body,new Image{Width=77,Height=77},609,6);
            var focusBar=At(Body,new FocusBar106(fox,()=>host.FocusNow106){Width=511},94,43);
            int lastCount=-1;string lastDate="";
            Action refreshFocus=delegate {
                focusBar.Refresh();
                if(lastCount==b.Page.Focus && lastDate==b.Through)return;
                D.Day(b.Through);lastDate=b.Through;lastCount=b.Page.Focus;
                long focus=b.Pages.Sum(x=>(long)x.Focus);
                string phase=focus<1?"种子":focus<4?"嫩芽":focus<10?"小树":focus<25?"开花":"结果";
                today.Text="今日专注 "+b.Page.FocusTotal+" 分钟  ·  "+b.Page.Focus+" 轮      成长树 "+phase+"  ·  累计 "+focus+" 轮";
                today.ToolTip=today.Text+"    今日庆祝 "+b.Page.Cheers+" 次，主动休息 "+D.TodayRest+" 次";
                tree.Source=art.Interior.Bloom(0,focus<4?(int)Math.Max(0,focus):focus<10?2:focus<25?3:4);
                tree.ToolTip=today.ToolTip;
            };
            refreshFocus();
            int[] actions={30,31,32,34,4,7};
            string[] titles={"科研陪伴","论文陪伴","自由活动","休息一下","多项计时","实验通知"};
            for(int i=0;i<actions.Length;i++){int id=actions[i];Btn(Body,titles[i],i*117,102,109,40,()=>Leave(id),"#E1EEFA",dark);}
            Card(Body,0,156,333,222,"#F2EDFD");
            At(Body,Text("灵感便签",16,navy,true),13,169);
            var notes=At(Body,new TextBox{Text=D.Notes,MaxLength=1500,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Padding=new Thickness(7),Width=305,Height=143},14,217);
            notes.LostKeyboardFocus+=delegate{if(D.Notes!=notes.Text){D.Notes=notes.Text;fox.Save();}};
            Btn(Body,"保存",233,166,84,35,()=>{D.Notes=notes.Text;fox.Save();hint.Text=fox.SaveProblem?"保存失败":"便签已保存到本机进度。";},"#FFFFFF");
            Card(Body,347,156,347,222,"#E8F1FC");
            At(Body,Text("两分钟模拟面试",16,navy,true),362,171);
            var clock=At(Body,Text("02:00",17,teal,true),611,171);
            var question=Wrap("",363,216,311,14);
            string[] bank={"一个模型上线后效果突然下降，你会先检查哪些数据？","如何让一个需要重试的后台任务保持幂等？","检索增强生成答错时，怎样区分检索问题和生成问题？","讲一个你定位显存不足的例子，你测了哪些指标？","如何验证多模态模型确实利用了两个模态？","设计一个实验任务队列，怎样应对执行进程意外退出？","偏好向量检索还是关键词检索？如何设计对比实验？","怎么给工具调用型智能体设计回归测试？","简述 Java 线程池排队和拒绝任务的过程。","如果两个服务都需要更新状态，如何保证最终一致？"};
            long end=0;int idq=rnd.Next(bank.Length);question.Text=bank[idq];
            Btn(Body,"换一题",363,318,141,42,()=>{idq=(idq+1+rnd.Next(bank.Length-1))%bank.Length;question.Text=bank[idq];clock.Text="02:00";end=0;});
            Btn(Body,"开始计时",516,318,159,42,()=>{end=Now8+120000;},navy,"#FFFFFF");
            Repeat(200,()=>{refreshFocus();if(end==0)return;long n=Math.Max(0,(end-Now8+999)/1000);clock.Text=(n/60).ToString("00")+":"+(n%60).ToString("00");if(n==0){end=0;hint.Text="时间到，试着用一句话总结刚才的回答。";}});
            hint.Text="专注可选 1 至 180 分钟，开始后记住时长。面试计时仅在本页运行，不录音。";
        }
        void Sound()
        {
            Card(Body,0,0,337,377,"#E5F4F0");Card(Body,351,0,343,377,"#EEF2FD");
            At(Body,Text("小冰的声音",19,teal,true),20,20);
            At(Body,Text("互动与环境",19,navy,true),371,20);
            string[] sounds={"呼噜声","脚步声","吃点心","打哈欠"};
            for(int i=0;i<4;i++)
            {
                int k=i;var box=Check(sounds[i],(D.Effects&(1<<k))!=0,22,86+i*61);
                box.Click+=delegate{D.Effects^=1<<k;fox.Save();if((D.Effects&(1<<k))==0)host.View.Silence();};
                Btn(Body,"试听",228,75+i*61,85,37,()=>host.View.Cue(k),"#FFFFFF");
            }
            Btn(Body,"全部静音",21,317,293,40,()=>{D.Effects=0;fox.Save();host.View.Silence();Page(8);},navy,"#FFFFFF");
            string[] opts={"精细动作与手势","自主彩蛋与邀请","气泡逐字显示","演示时自动隐藏","小镇节日装饰","空闲时表演服装专属动作"};
            bool[] current={D.Details,D.Voluntary,D.Type,D.PresentHide,D.Seasonal,!D.PauseOutfits105};
            for(int i=0;i<opts.Length;i++){
                int k=i;var c=Check(opts[i],current[i],373,69+i*40);
                if(k==5)c.ToolTip="穿上套装后，小冰会在桌面空闲时和小镇自由活动中偶尔表演。频率跟随生活手帐中的节奏。";
                c.Click+=delegate{bool on=c.IsChecked==true;switch(k){case 0:D.Details=on;break;case 1:D.Voluntary=on;break;case 2:D.Type=on;break;case 3:D.PresentHide=on;break;case 4:D.Seasonal=on;break;case 5:D.PauseOutfits105=!on;break;}fox.Save();};
            }
            Btn(Body,"应用规则与透明度",370,317,302,40,()=>Leave(14));
            hint.Text="改动自动保存。试听会播放单次音效。工作、专注和自动隐藏时暂停自动音效。";
        }
    }
}
