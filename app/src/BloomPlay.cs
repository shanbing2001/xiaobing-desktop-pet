using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Xiaobing
{
    internal sealed partial class LinkWindow
    {
        internal static readonly string[] BloomGames={"心意礼盒","雪球冰壶","击掌节拍","寻宝罗盘"};
        void BloomPlay(int kind,Action<bool> done)
        {
            new BloomBoard(this,kind,done).Start();
        }

        sealed partial class BloomBoard
        {
            const string White="#FFFFFF",Blue="#254E76";
            static readonly string[] Primary={"#983E5B","#225982","#15665E","#875023"};
            static readonly string[] Pastel={"#FFE2E8","#DCEFFF","#D6F4EE","#FFE8C9"};
            static readonly string[] AssistText={"给点提示","看看推力","提示一拍","看看线索"};
            static readonly string[] Footer={
                "点击礼物或按 1、2、3。送错了也能再选，不扣分。",
                "冰面很滑，推力越大滑得越远。拖动滑块或用方向键微调，空格推出。",
                "不用赶时间，按亮起的顺序击掌即可。按 R 可重新示范。",
                "每片叶子下都有方向提示。横竖各走一格算两步，不限翻找次数。"
            };
            readonly LinkWindow host;
            readonly Action<bool> done;
            readonly int kind;
            readonly bool motion;
            readonly BloomRound game;
            readonly Canvas root=new Canvas{Name="BloomGame",Width=694,Height=388,Focusable=true};
            readonly Canvas scene=new Canvas{Width=694,Height=273};
            readonly Border[] progress=new Border[3];
            readonly Image hero;
            readonly TextBlock speech,count,caption;
            readonly Button leave,continueBtn,assist;
            readonly BloomAir air;
            readonly Button[] tiles;
            readonly string accent;
            readonly Canvas controls=new Canvas{Width=694,Height=54};
            Button replay,push;
            Slider power;
            Canvas powerReadout;
            Border fillPower,grip;
            TextBlock powerLabel;
            TextBlock[] marks;
            Border[] slots;
            long stamp;
            int poseIndex=-1;
            Move previousPose;
            bool Current{get{return !game.Ended&&host.Body.Children.Contains(root);}}

            internal BloomBoard(LinkWindow owner,int id,Action<bool> finish)
            {
                host=owner;done=finish;kind=id;game=new BloomRound(id,host.rnd.Next());accent=Primary[id];
                motion=host.fox.Book.Seven.Motion;
                root.Tag=this;root.PreviewKeyDown+=Keys;
                Card(root,0,4,76,30,bloomTint[id]);
                BloomSymbol(root,id,11,11,16);
                At(root,Text(BloomProgress.Skills[kind],13,bloomInk[id],true),34,10);
                At(root,Text(BloomGames[id],21,navy,true),87,3);
                count=At(root,Text("",13,sub,true),301,10);
                for(int i=0;i<3;i++){
                    progress[i]=Card(root,384+57*i,15,49,9,"#D9E6F0");
                    progress[i].CornerRadius=new CornerRadius(4.5);
                }
                leave=Btn(root,"退出练习",585,1,109,36,()=>Finish(false));leave.Name="BloomQuit";
                At(root,scene,0,46);scene.Clip=new RectangleGeometry(new Rect(0,0,694,273),20,20);
                var garden=host.art.Grounds[new[]{0,3,1,2}[id]];
                scene.Background=new ImageBrush(garden){Stretch=Stretch.UniformToFill,AlignmentY=AlignmentY.Center};
                air=At(scene,new BloomAir(game,motion),0,0);
                int x=id==1?7:id==3?55:19;
                int w=id==1?133:id==3?156:174;
                hero=At(scene,new Image{Width=w,Height=w*13.0/12,Stretch=Stretch.Fill,IsHitTestVisible=false},x,(id==1?219:247)-w*13.0/12);
                RenderOptions.SetBitmapScalingMode(hero,BitmapScalingMode.HighQuality);
                // A separate speech strip leaves the scenery and paws fully visible.
                var balloon=Card(scene,17,13,660,47,"#F5FFFFFF");
                balloon.CornerRadius=new CornerRadius(15);
                var label=new Canvas{Width=660,Height=47};
                balloon.Child=label;
                var name=Card(label,9,8,59,31,Pastel[id]);name.Child=Center("小冰",13,accent,true);
                speech=At(label,Text("",15,dark,true),83,13);speech.Width=563;
                speech.TextTrimming=TextTrimming.CharacterEllipsis;
                At(root,controls,0,331);
                caption=At(root,Text("",14,Blue,true),5,346);caption.Width=478;caption.TextTrimming=TextTrimming.CharacterEllipsis;
                assist=Btn(root,AssistText[id],550,336,144,43,()=>{if(Current){game.Assist();Update();}},Pastel[id],accent);assist.Name="BloomAssist";
                continueBtn=Btn(root,"下一轮",542,336,152,44,Continue,accent,White);
                continueBtn.Name="BloomNext";continueBtn.FontSize=15;
                tiles=new Button[id==3?12:id==1?0:3];
                if(id==1)BuildIce();
                else if(id==2)BuildRhythm();
                else if(id==3)BuildMap();
                else BuildGifts();
                root.Loaded+=delegate{if(Current&&root.IsVisible)root.Focus();};
            }
            static TextBlock Center(string s,double font,string ink,bool bold)
            {
                var t=Text(s,font,ink,bold);
                t.HorizontalAlignment=HorizontalAlignment.Center;t.VerticalAlignment=VerticalAlignment.Center;
                return t;
            }
            internal void Start()
            {
                At(host.Body,root,0,0);
                Setup();
                stamp=host.Now8;
                host.Repeat(motion?38:65,delegate{
                    if(!Current)return;
                    long now=host.Now8;int elapsed=(int)Math.Max(0,Math.Min(110,now-stamp));stamp=now;
                    // Never skip a demonstration beat because the window was hidden.
                    if(game.Tick(elapsed))Update();
                    else if(motion||game.Sliding)Frame();
                });
            }
            void Setup()
            {
                if(kind==0)for(int i=0;i<3;i++)SetGift(i);
                if(kind==1)power.Value=game.Power;
                if(kind==2)for(int i=0;i<marks.Length;i++){
                    slots[i].Visibility=i<game.Beats.Length?Visibility.Visible:Visibility.Collapsed;
                    Canvas.SetLeft(slots[i],443-24.5*game.Beats.Length+49*i);
                }
                Update();
            }
            void Continue()
            {
                if(!Current||!game.Solved)return;
                if(game.Complete){Finish(true);return;}
                game.Next();Setup();root.Focus();
            }
            void Finish(bool record)
            {
                if(!Current||!game.Leave(record))return;
                host.StopPages();host.Body.Children.Remove(root);root.Tag=null;
                done(record);
            }
            void Pick(int n)
            {
                if(!Current||game.Solved||game.Showing)return;
                game.Choose(n);Update();
            }
            void Update()
            {
                if(!Current)return;
                speech.Text=game.Message;speech.ToolTip=game.Message;
                count.Text="完成  "+game.Score+" / 3";
                for(int i=0;i<3;i++)progress[i].Background=Ink(i<game.Score?accent:"#D5E4EF");
                leave.Visibility=game.Complete?Visibility.Collapsed:Visibility.Visible;
                caption.Visibility=kind==1&&!game.Solved?Visibility.Collapsed:Visibility.Visible;
                caption.Text=game.Guidance;caption.ToolTip=caption.Text;
                caption.Width=kind==2&&!game.Solved?419:525;
                controls.Visibility=game.Solved?Visibility.Collapsed:Visibility.Visible;
                continueBtn.Visibility=game.Solved?Visibility.Visible:Visibility.Collapsed;
                continueBtn.Content=game.Complete?"完成并记录":"下一轮  ›";
                assist.Visibility=game.Solved?Visibility.Collapsed:Visibility.Visible;
                assist.IsEnabled=!game.Showing&&!game.Sliding;
                host.hint.Text=game.Complete?"每项每天前三次完成可获得 6、4、2 点成长值，之后仍可练习。":Footer[kind];
                host.hint.ToolTip=host.hint.Text;
                if(kind==1){
                    power.IsEnabled=push.IsEnabled=!game.Sliding;
                    powerReadout.Opacity=game.Sliding?.58:1;
                    push.Content=game.Sliding?"滑行中…":"推出雪球";
                    if(!game.Solved && (game.Helped||game.Misses>0))host.hint.Text=game.Guidance;
                    host.hint.ToolTip=host.hint.Text;
                }
                if(kind==2){
                    for(int i=0;i<marks.Length;i++){
                        bool shown=game.Showing && game.DemoTime>=BloomRound.Lead+i*BloomRound.Period;
                        bool played=!game.Showing && i<game.Entered;
                        marks[i].Text=shown?(game.Beats[i]+1).ToString():played?"✓":"·";
                        marks[i].Foreground=Ink(shown||played?accent:"#7F93A7");
                        slots[i].Background=Ink(shown||played?"#C6F8E7":"#ECFFFFFF");
                    }
                }
                for(int i=0;i<tiles.Length;i++){
                    var b=tiles[i];
                    if(kind==3){MapCell(i);continue;}
                    bool winner=game.Solved && (kind==2 || i==game.Answer);
                    bool active=kind==2 && game.Flash==i;
                    bool hint=!game.Solved && game.Helped && (kind==2?game.Beats[game.Entered]==i:game.Answer==i);
                    b.IsHitTestVisible=!game.Solved&&!game.Tried[i]&&!game.Showing;
                    b.Focusable=b.IsHitTestVisible;
                    b.Background=Ink(winner?"#F0FFFA":active?"#FFF1AC":hint?"#FFF5C6":"#F7FFFFFF");
                    b.BorderBrush=Ink(winner?"#33846F":active||hint?"#EC9C31":"#B3FFFFFF");
                    b.Opacity=winner||active?1:game.Solved?.69:game.Tried[i]?.53:1;
                    if(kind==2){
                        var scale=active&&motion?1.085:1.0;
                        b.RenderTransform=new ScaleTransform(scale,scale);
                    }
                }
                Frame();
            }
            void Frame()
            {
                int age=game.Clock-game.PoseAt;
                Move move=game.Pose;
                if(age>=Animation.Get(move).Duration && !game.Solved){move=Move.Idle;age=game.Clock;}
                if(game.Solved && age>Animation.Get(move).Duration)move=Move.Wag;
                int index=Motion106.Index(move,motion?age%Animation.Get(move).Duration:Animation.Get(move).Duration/2);
                if(move!=previousPose||index!=poseIndex){
                    previousPose=move;poseIndex=index;
                    var pet=host.fox;
                    var pose=Motion106.Sample(move,Motion106.At(move,index),pet.D8.Theme);
                    hero.Source=host.art.Preview106(pose,pet.D8.Theme,pet.D8.Style,pet.Book.Wear,pet.Worn+1);
                }
                air.InvalidateVisual();
            }
            void Keys(object sender,KeyEventArgs e)
            {
                if(!Current||e.IsRepeat||Keyboard.Modifiers!=ModifierKeys.None)return;
                if(game.Solved)return;
                int n=(int)e.Key-(int)Key.D1;
                if(n<0||n>2)n=(int)e.Key-(int)Key.NumPad1;
                if((kind==0||kind==2)&&n>=0&&n<3){Pick(n);e.Handled=true;}
                if(kind==2&&e.Key==Key.R){Replay();e.Handled=true;}
                if(kind==1&&!game.Sliding){
                    if(e.Key==Key.Left||e.Key==Key.Right){power.Value+=e.Key==Key.Left?-1:1;e.Handled=true;}
                    if(e.Key==Key.Space&&!(e.OriginalSource is Button)){Launch();e.Handled=true;}
                }
            }
            Button Choice(int i,object content,int x,int y,int width,int height)
            {
                var b=Btn(scene,content,x,y,width,height,()=>Pick(i),"#F7FFFFFF",dark);
                b.Name="BloomPick"+i;b.RenderTransformOrigin=new Point(.5,.5);tiles[i]=b;return b;
            }
            ImageSource Picture(int id){return id<6?host.art.Gifts[id]:host.art.Toys[id-6];}
            void BuildGifts()
            {
                for(int i=0;i<3;i++)Choice(i,null,209+i*157,92,146,148);
            }
            void SetGift(int index)
            {
                int gift=game.Options[index];
                var item=new Canvas{Width=138,Height=134};
                At(item,new Ellipse{Width=75,Height=9,Fill=Ink("#19345574")},32,88);
                At(item,new Image{Width=85,Height=81,Stretch=Stretch.Uniform,Source=Picture(gift)},27,13);
                var label=At(item,Text(BloomRound.GiftNames[gift],15,navy,true),1,104);label.Width=136;label.TextAlignment=TextAlignment.Center;
                var number=Card(item,3,1,22,22,Pastel[kind]);number.Child=Center((index+1).ToString(),12,accent,true);
                tiles[index].Content=item;AutomationProperties.SetName(tiles[index],"送出"+BloomRound.GiftNames[gift]);
            }
            void BuildIce()
            {
                Canvas.SetLeft(assist,408);assist.Width=117;
                powerLabel=At(controls,Text("推力 42%",15,accent,true),3,15);
                powerReadout=At(controls,new Canvas{Width=295,Height=43,IsHitTestVisible=false},92,6);
                var baseBar=Card(powerReadout,7,17,281,10,"#D5E5F1");baseBar.CornerRadius=new CornerRadius(5);
                fillPower=Card(powerReadout,7,17,118,10,accent);fillPower.CornerRadius=new CornerRadius(5);
                fillPower.Background=new LinearGradientBrush(Ink("#63BDD0").Color,Ink("#2766A1").Color,0);
                for(int i=1;i<10;i++)At(powerReadout,new Ellipse{Width=3,Height=3,Fill=Brushes.White},5.5+i*28.1,20.5);
                grip=Card(powerReadout,114,11,22,22,White);grip.BorderBrush=Ink(accent);grip.BorderThickness=new Thickness(3);
                power=At(controls,new Slider{Minimum=0,Maximum=100,SmallChange=1,LargeChange=5,IsSnapToTickEnabled=true,
                    TickFrequency=1,IsMoveToPointEnabled=true,Width=295,Height=32,Opacity=0,Cursor=Cursors.Hand,
                    Background=Brushes.Transparent,VerticalAlignment=VerticalAlignment.Center},92,12);
                AutomationProperties.SetName(power,"雪球推力百分比");
                power.GotKeyboardFocus+=delegate{grip.BorderBrush=Ink("#CE7623");};
                power.LostKeyboardFocus+=delegate{grip.BorderBrush=Ink(accent);};
                power.ValueChanged+=delegate{
                    if(!Current||game.Sliding||game.Solved)return;
                    game.Power=power.Value;powerLabel.Text="推力 "+(int)power.Value+"%";
                    fillPower.Width=2.81*game.Power;
                    Canvas.SetLeft(grip,fillPower.Width-4);
                    air.InvalidateVisual();
                };
                push=Btn(controls,"推出雪球",539,5,155,43,Launch,accent,White);push.Name="BloomPush";
            }
            void Launch()
            {
                if(!Current||game.Sliding||game.Solved)return;
                game.Push((int)power.Value);Update();
                if(root.IsVisible)root.Focus();
            }
            void Replay(){if(Current&&!game.Solved){game.ShowPattern();Update();}}
            void BuildRhythm()
            {
                Canvas.SetLeft(assist,440);assist.Width=119;
                replay=Btn(controls,"重播",570,5,124,43,Replay,accent,White);replay.Name="BloomReplay";
                marks=new TextBlock[4];slots=new Border[4];
                for(int i=0;i<4;i++){
                    slots[i]=Card(scene,349+i*49,75,42,30,White);slots[i].CornerRadius=new CornerRadius(9);
                    slots[i].Child=marks[i]=Center("·",18,accent,true);
                }
                for(int i=0;i<3;i++){
                    var item=new Canvas{Width=138,Height=110};
                    string hue=new[]{"#D8688A","#508ACC","#3C997F"}[i];
                    var fill=Ink(hue);
                    // Four toes and a curved palm are scaled together on the beat.
                    for(int j=0;j<4;j++){
                        var toe=At(item,new Ellipse{Width=15,Height=22,Fill=fill,RenderTransformOrigin=new Point(.5,.5)},29+j*21,6+(j==0||j==3?13:0));
                        toe.RenderTransform=new RotateTransform((j-1.5)*15);
                    }
                    At(item,new System.Windows.Shapes.Path{Fill=fill,Data=Geometry.Parse("M 38,60 C 43,45 58,31 69,31 C 81,31 95,46 100,60 C 103,75 91,80 78,75 Q 69,71 60,75 C 47,80 35,74 38,60 Z")},0,0);
                    var label=At(item,Text((i+1)+"  "+new[]{"桃花","晴空","薄荷"}[i],14,dark,true),0,86);label.Width=138;label.TextAlignment=TextAlignment.Center;
                    var b=Choice(i,item,215+i*156,125,140,121);AutomationProperties.SetName(b,"第 "+(i+1)+" 号爪垫");
                }
            }
            void BuildMap()
            {
                for(int i=0;i<12;i++)Choice(i,null,293+(i%4)*98,76+(i/4)*62,91,55);
            }
            void MapCell(int i)
            {
                var b=tiles[i];bool open=game.Tried[i],won=open&&game.Answer==i;
                bool current=game.Last==i,mark=game.Helped&&game.Answer==i;
                b.IsHitTestVisible=b.Focusable=!game.Solved&&!open;
                b.BorderBrush=Ink(mark||current?"#BF711D":"#AEFFFFFF");
                b.Background=Ink(mark||won?"#FFF1BE":current?"#FFE1BB":open?"#E0F7EEE2":"#EEFFFEF8");
                string label="第 "+(i/4+1)+" 行第 "+(i%4+1)+" 列";
                if(!open||won){
                    b.Content=new Image{Source=won?Picture(game.Prize):host.art.Toys[5],Width=44,Height=41,Stretch=Stretch.Uniform,
                        RenderTransformOrigin=new Point(.5,.5),RenderTransform=new RotateTransform(won?0:(i*31%46)-23)};
                    AutomationProperties.SetName(b,won?BloomRound.GiftNames[game.Prize]:label);
                }else{
                    b.Content=Center(game.Bearing(i),27,accent,true);
                    AutomationProperties.SetName(b,label+"，向"+game.Bearing(i)+"寻找");
                }
            }
        }
    }
}
