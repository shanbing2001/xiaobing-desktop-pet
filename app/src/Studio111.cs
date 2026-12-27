using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Xiaobing
{
    public sealed partial class DawnState
    {
        int[] motionStars111=new int[0];
        public int[] ActionStars111 {
            get{return motionStars111;}
            set{motionStars111=(value??new int[0]).Where(Trail111.Valid).Distinct().Take(128).ToArray();}
        }
    }
    internal sealed partial class LinkWindow
    {
        static string ClipName111(int n){
            return n>=Trail111.Walk?Trail111.Titles[n-Trail111.Walk]:
                n==(int)Move.Dress?"服装专属动作":Name102((Move)n);
        }
        ComboBox Drop111(string name,string title,string[] labels,int choose,int x,int y,int width){
            var box=At(Body,new ComboBox{Name=name,ItemsSource=labels,SelectedIndex=choose,ToolTip=title,
                MaxDropDownHeight=264,Width=width,Height=30,Foreground=Ink(dark),Template=StudioChrome106.Drop},x,y);
            AutomationProperties.SetName(box,title);
            return box;
        }
        void Studio111(){
            StopPages();Body.Children.Clear();if(!trying)KeepLook();
            int[] order=Enumerable.Range(0,Companion.Wardrobe8.Length)
                .OrderBy(t=>Sprites.FourPaws103(Sprites.ClassicCut(t))?0:1).ToArray();
            var labels=order.Select(n=>Companion.Wardrobe8[n]).ToArray();
            var packs=(string[])accessories102[3].Clone();packs[0]="不背包";
            // Keep the current look on the left. Only B starts with an alternate pack.
            int[] suits={theme,theme==0?5:theme},styles={style,style},wear={pins108,pins108};
            Accessory108.Select(3,Accessory108.Index(3,styles[0],wear[0])>3?1:4,ref styles[1],ref wear[1]);
            var pictures=new Image[2];var captions=new TextBlock[2];var shadows=new Ellipse[2];
            var flip=new[]{new ScaleTransform(1,1),new ScaleTransform(1,1)};
            Action draw=null;
            for(int i=0;i<2;i++){
                int k=i,left=i*224;string letter=i==0?"A":"B",tone=i==0?navy:teal;
                var pane=Card(Body,left,0,216,264,"#FFFFFF");
                pane.Background=new LinearGradientBrush(Ink(i==0?"#E8F6FF":"#E4F8F3").Color,
                    Ink(i==0?"#D8EAF9":"#D4ECE7").Color,78);
                var badge=Card(Body,left+11,8,24,24,tone);
                var tag=Text(letter,13,"#FFFFFF",true);
                tag.VerticalAlignment=VerticalAlignment.Center;tag.HorizontalAlignment=HorizontalAlignment.Center;badge.Child=tag;
                captions[i]=At(Body,Text("",13,tone,true),left+42,11);
                Btn(Body,"试穿 "+letter,left+134,6,72,28,()=>{
                    SelectLook(suits[k],styles[k],wear[k]);Page(4);
                },"#FFFFFF",tone).Name="Try111"+letter;
                shadows[i]=At(Body,new Ellipse{Width=112,Height=12,IsHitTestVisible=false,
                    Fill=new RadialGradientBrush(Ink("#43244B6A").Color,Ink("#00244B6A").Color)},left+52,172);
                pictures[i]=At(Body,new Image{Name="Model111"+letter,Stretch=Stretch.Fill,
                    RenderTransformOrigin=new Point(.5,.5),RenderTransform=flip[k]},left+40,37);
                AutomationProperties.SetName(pictures[i],"预览 "+letter);
                var look=Drop111("Suit111"+letter,"搭配 "+letter+" 的服装",labels,Array.IndexOf(order,suits[i]),left+11,187,194);
                var bag=Drop111("Pack111"+letter,"搭配 "+letter+" 的背包",packs,Accessory108.Index(3,styles[i],wear[i]),left+11,224,194);
                look.SelectionChanged+=delegate{if(look.SelectedIndex>=0){suits[k]=order[look.SelectedIndex];draw();}};
                bag.SelectionChanged+=delegate{if(bag.SelectedIndex>=0){
                    Accessory108.Select(3,bag.SelectedIndex,ref styles[k],ref wear[k]);draw();
                }};
            }

            Card(Body,450,0,244,264,"#EDF3FA");
            At(Body,Text("动作工作室",17,navy,true),464,13);
            Btn(Body,"返回试衣间",582,9,100,31,()=>Page(4),"#FFFFFF");
            var actions=Trail111.Stories.Concat(new[]{(int)Move.Dress}).Concat(
                Enum.GetValues(typeof(Move)).Cast<Move>().Where(m=>m!=Move.Dress).Select(m=>(int)m)).ToArray();
            var cursor=new StudioPlayback106((int)Move.Wave,fox.Book.Seven.Motion);
            var group=Drop111("Group111","筛选动作",new[]{"全部","连续动作","已收藏","单个动作"},0,463,50,91);
            var outline=Card(Body,562,50,119,30,"#FFFFFF");outline.CornerRadius=new CornerRadius(9);
            outline.BorderThickness=new Thickness(1);outline.BorderBrush=Ink("#BCD6E4");
            var search=At(Body,new TextBox{Name="Find111",Width=84,Height=26,VerticalContentAlignment=VerticalAlignment.Center,
                Foreground=Ink(dark),BorderThickness=new Thickness(0),Background=Brushes.Transparent,
                ToolTip="按动作名查找，例如「散步」或「挥爪」"},569,52);
            AutomationProperties.SetName(search,"查找动作");
            search.IsKeyboardFocusWithinChanged+=delegate{outline.BorderBrush=Ink(search.IsKeyboardFocusWithin?"#247A88":"#BCD6E4");};
            var prompt=At(Body,Text("查找动作",12,sub),571,56);prompt.IsHitTestVisible=false;
            var clear=Btn(Body,"×",653,52,26,26,()=>{search.Clear();search.Focus();},"#FFFFFF",sub);
            clear.Name="Clear111";clear.Visibility=Visibility.Hidden;clear.ToolTip="清除查找内容";
            AutomationProperties.SetName(clear,"清除查找内容");
            var choose=Drop111("Clip111","选择动作",actions.Select(ClipName111).ToArray(),Array.IndexOf(actions,cursor.Clip),463,88,218);
            var star=Btn(Body,"收藏动作",463,126,105,32,()=>{},"#FFE7CB","#754720");star.Name="Star111";
            double[] rates={.25,.5,1,1.5};
            var speed=Drop111("Speed111","播放速度",new[]{"0.25 ×","0.5 ×","1 ×","1.5 ×"},2,577,127,104);
            var status=At(Body,Text("",15,teal,true),464,174);
            var detail=Wrap("",464,205,217,12);detail.LineHeight=19;
            Card(Body,450,272,244,110,"#E3F3EE");
            var auto=Check("空闲时做服装专属动作",!D.PauseOutfits105,464,284);auto.Name="Auto111";
            At(Body,Text("频率",13,teal,true),465,322);
            var pace=Drop111("Pace111","空闲动作频率",new[]{"跟随生活节奏","安静","适中","活泼"},
                D.OutfitTempo111>=0 && D.OutfitTempo111<=3?D.OutfitTempo111:0,507,315,174);
            pace.IsEnabled=!D.PauseOutfits105;
            At(Body,Text("专注和免打扰期间会暂停。",12,sub),465,352);
            Action save=()=>{fox.Save();hint.Text=fox.SaveProblem?"存档写入失败，请检查存档目录。":"偏好已保存。试穿时，桌面上的小冰会保留原来的搭配。";};
            auto.Click+=delegate{D.PauseOutfits105=auto.IsChecked!=true;pace.IsEnabled=!D.PauseOutfits105;save();};
            pace.SelectionChanged+=delegate{if(pace.SelectedIndex>=0){D.OutfitTempo111=pace.SelectedIndex;save();}};

            Card(Body,0,272,440,110,"#EAF2FB");
            var frame=At(Body,Text("",14,navy,true),16,280);frame.Name="Frame111";
            frame.ToolTip="单个动作分为 30 帧，连续动作依次播放多个片段。";
            var loop=Check("循环播放",true,176,281);loop.Name="Loop111";
            var elapsed=At(Body,Text("",12,sub,true),276,282);
            elapsed.Name="Clock111";elapsed.Width=148;elapsed.TextAlignment=TextAlignment.Right;
            var bar=At(Body,new Slider{Name="Seek111",Width=416,Minimum=0,Height=24,Template=StudioChrome106.Ruler,
                IsMoveToPointEnabled=true,TickFrequency=1,SmallChange=1,LargeChange=5,IsSnapToTickEnabled=true,
                ToolTip="拖到任一帧暂停，方向键逐帧查看，空格键播放或暂停"},12,303);
            AutomationProperties.SetName(bar,"动作帧");
            var prev=Btn(Body,"上一帧",11,335,98,35,()=>{},"#FFFFFF");prev.Name="Previous111";
            var play=Btn(Body,"暂停",117,335,98,35,()=>{},teal,"#FFFFFF");play.Name="Play111";
            var next=Btn(Body,"下一帧",223,335,98,35,()=>{},"#FFFFFF");next.Name="Next111";
            var reset=Btn(Body,"重播",330,335,99,35,()=>{},"#FFFFFF");reset.Name="Reset111";

            int[] list=actions;
            bool writing=false;
            long clock=Now8;
            draw=()=>{
                bool found=list.Length>0;
                int index=cursor.Index,id=cursor.Clip;
                writing=true;
                bar.TickPlacement=cursor.Story?TickPlacement.None:TickPlacement.BottomRight;
                bar.Maximum=cursor.Count-1;bar.Value=index;
                writing=false;
                frame.Text=found?"帧 "+(index+1).ToString("00")+" / "+cursor.Count:"帧 —";
                elapsed.Text=found?(cursor.Time/1000).ToString("0.00")+" / "+(cursor.Duration/1000.0).ToString("0.00")+" 秒":"";
                prev.IsEnabled=found && (cursor.Loop || index>0);
                next.IsEnabled=found && (cursor.Loop || index<bar.Maximum);
                play.Content=found && cursor.Playing?"暂停":"播放";
                for(int i=0;i<2;i++){
                    int n=suits[i];double x;bool mirror;
                    var p=Trail111.Sample(id,cursor.Time,n,out x,out mirror);
                    bool walking=id==Trail111.Walk;
                    double width=walking?134:139;
                    double centre=224*i+108+(x-Trail111.Distance*.5)*width/192;
                    pictures[i].Width=width;pictures[i].Height=width*13/12;
                    pictures[i].Opacity=found?1:.45;
                    Canvas.SetTop(pictures[i],181-pictures[i].Height);
                    Canvas.SetLeft(pictures[i],centre-width/2);
                    Canvas.SetLeft(shadows[i],centre-shadows[i].Width/2);
                    shadows[i].Opacity=p.move==Move.Jump?Math.Max(.22,1+p.arc/45):1;
                    flip[i].ScaleX=mirror?-1:1;
                    pictures[i].Source=art.Preview106(p,n,styles[i],wear[i]);
                    captions[i].Text=n==0?"经典原画":Sprites.FourPaws103(Sprites.ClassicCut(n))?"四足":"双足";
                    if(i==0){
                        status.Text=!found?"没有匹配的动作":(cursor.Playing?"播放中":cursor.Finished?"已播完":"已暂停")+
                            "   ·   "+ClipName111((int)p.move);
                        detail.Text=!found?"清除查找内容，或切回「全部」。":p.move==Move.Dress?
                            "A  "+OutfitScore104.Names[suits[0]]+"\nB  "+OutfitScore104.Names[suits[1]]:
                            walking?"起步、向右走、转身，再向左走回原地，最后收爪停下。":
                            "拖动进度条，停在想看的那一帧。\n按左右方向键可逐帧查看。";
                    }
                }
            };
            Action refresh=()=>{
                draw();clock=Now8;
                if(ticker==null)return;
                if(cursor.Playing && list.Length>0)ticker.Start();else ticker.Stop();
            };
            prev.Click+=delegate{cursor.Step(-1);refresh();};
            next.Click+=delegate{cursor.Step(1);refresh();};
            play.Click+=delegate{cursor.Toggle();refresh();};
            reset.Click+=delegate{cursor.Restart();refresh();};
            loop.Click+=delegate{cursor.Loop=loop.IsChecked==true;refresh();};
            speed.SelectionChanged+=delegate{clock=Now8;};
            bar.ValueChanged+=delegate{
                if(!writing && list.Length>0){cursor.Seek((int)Math.Round(bar.Value,MidpointRounding.AwayFromZero));refresh();}
            };
            bar.PreviewMouseLeftButtonDown+=delegate{
                bar.Focus();
                if(cursor.Playing){cursor.Seek(cursor.Index);refresh();}
            };
            bar.PreviewKeyDown+=(s,e)=>{
                if(e.Key==Key.Left || e.Key==Key.Right)cursor.Step(e.Key==Key.Left?-1:1);
                else if(e.Key==Key.Space)cursor.Toggle();
                else return;
                e.Handled=true;refresh();
            };
            Action updateStar=()=>{star.Content=D.ActionStars111.Contains(cursor.Clip)?"★ 已收藏":"☆ 收藏动作";};
            Action<int> select=n=>{cursor.Select(n);updateStar();refresh();};
            choose.SelectionChanged+=delegate{if(!writing && choose.SelectedIndex>=0)select(list[choose.SelectedIndex]);};
            Action filter=()=>{
                string q=search.Text.Trim();prompt.Visibility=search.Text.Length==0?Visibility.Visible:Visibility.Hidden;
                clear.Visibility=search.Text.Length==0?Visibility.Hidden:Visibility.Visible;
                list=actions.Where(n=>(group.SelectedIndex==0 || (group.SelectedIndex==1?n>=Trail111.Walk:
                        group.SelectedIndex==2?D.ActionStars111.Contains(n):n<Trail111.Walk))
                      && ClipName111(n).Contains(q)).ToArray();
                writing=true;choose.ItemsSource=list.Select(ClipName111).ToArray();
                choose.IsEnabled=star.IsEnabled=play.IsEnabled=reset.IsEnabled=bar.IsEnabled=speed.IsEnabled=loop.IsEnabled=list.Length>0;
                choose.SelectedIndex=list.Length>0?Math.Max(0,Array.IndexOf(list,cursor.Clip)):-1;
                writing=false;
                select(list.Length==0?cursor.Clip:list[choose.SelectedIndex]);
            };
            group.SelectionChanged+=delegate{filter();};search.TextChanged+=delegate{filter();};
            star.Click+=delegate{
                int id=cursor.Clip;
                var saved=D.ActionStars111;
                D.ActionStars111=saved.Contains(id)?saved.Where(v=>v!=id).ToArray():new[]{id}.Concat(saved).ToArray();
                save();filter();
            };
            Repeat(fox.Book.Link.Quality==0?32:16,()=>{
                long time=Now8;
                if(cursor.Playing && list.Length!=0 && WindowState!=WindowState.Minimized){
                    cursor.Advance(Math.Min(110,Math.Max(0,time-clock))*rates[Math.Max(0,speed.SelectedIndex)]);
                    draw();
                    if(!cursor.Playing)ticker.Stop();
                }
                clock=time;
            });
            updateStar();refresh();
            hint.Text="A 和 B 同步播放。点「试穿」可回到试衣间，确认「穿上」后才会更换桌面搭配。";
        }
    }
}
