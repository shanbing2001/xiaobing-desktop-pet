using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Media;
namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        internal const double JumpPreviewFactor102=.49;
    }
    internal sealed partial class LinkWindow
    {
        static readonly string[] Description95={
            "白大褂、胸牌和一管薄荷色试剂","蓝白研究服，双螺旋徽章","粉色猫耳、软软的铃铛和肉垫口袋","青绿色兜帽和金色背鳍，尾巴也变成小恐龙",
            "樱花发簪、绣花宽袖和金边腰封","毛绒圆耳与焦糖色背带裤","深绿围裙、咖啡豆帽章和热拿铁","渐变星空披风与会轻轻摇晃的星星吊坠",
            "双螺旋发箍和细胞图谱","霓虹耳机和芯片徽章","流苏学位帽和绶带","软耳兜帽与胡萝卜","赤狐尖耳和杏色绒领","小企鹅和暖黄围巾",
            "珊瑚龙角与金鳞","霜雪尖帽和宝石披风","银甲与红缨","羽饰猎帽和指南针","蓬松厨师帽和麦穗围裙","极光绒披风和金冠"
        };
        // Keep the order of Move. Future clips remain selectable even before
        // their short localized labels have been added.
        static readonly string[] Looks95=(
            "静坐 挥爪 起跳 提问 思考 摸头 草莓 入睡 苏醒 向左 "+
            "向右 偷看 伸懒腰 害羞 抱尾巴 送礼物 比心 踮脚 哈欠 牛奶 "+
            "小鱼 奶油 翻肚皮 摸尾巴 拎起来 落地 左耳 右耳 揉脸 理毛 "+
            "挠痒 打喷嚏 吐舌头 移开视线 贴贴 春樱 清凉西瓜 秋叶 堆雪人 许愿 "+
            "敲键盘 阅读 夜灯 蛋糕 欢呼 烟花 邀请 扑过去 捂脸 安慰 "+
            "拥抱 摇尾 慢动作 睡衣 星星 喝水 吃饱啦 拍照 信件 相册 "+
            "闻一闻 击掌 盖被 抱小熊 纸箱 浇花 观望 休息 梳毛 包裹 "+
            "犯困 找尾巴 灯笼 饭团 撒娇 惊讶 嘴馋 烘焙 看鱼 打盹 "+
            "毛绒玩具 扑蝶 换装 晕乎乎 挠下巴 捏脸 牵手 接球 分享 送花 "+
            "攀爬 探头 拍手 明信片 抱抱 围巾 扭一扭 起身 趴一会 裹起来 "+
            "等你摸头 蹭手 挠耳根 顺毛 蹬腿 递爪 大步走 转身 学你动 假装睡觉 "+
            "藏草莓 擦屏幕 贴屏幕 画画像 吹风 晚安 爱心玩偶 刹车 整理衣服").Split(' ');
        static string Name102(Move move)
        {
            int k=(int)move;
            return k>=0 && k<Looks95.Length?Looks95[k]:move.ToString();
        }
        internal Move PreviewZone102(Move move,int index,int suit,double x,double y)
        {
            return Pick106(Motion106.Sample(move,Motion106.At(move,index),suit),suit,x,y);
        }
        Move Pick106(Ink102 motion,int suit,double x,double y)
        {
            Move move=motion.move;
            if(suit!=0 && (move==Move.Jump || move==Move.Land)){
                x=96+(x-96)/.96;y=200+(y-200)/.93-motion.arc*Sprites.JumpPreviewFactor102;
            }
            var pose=art.FitPose102(motion.key,suit,motion.phase);
            y-=motion.body;
            if(y<136){x-=motion.headX+motion.look110;y-=motion.headY;}
            var spot=TouchMap102.At(motion.key,pose,suit,x,y,motion.phase,motion.between103,motion.stance110);
            switch(spot){
                case Spot102.Hind:return Move.Kicks;
                case Spot102.Front:return Move.Paw;
                case Spot102.EarBaseL:case Spot102.EarBaseR:return Move.Itch;
                case Spot102.Scarf:return Move.Scarf;
                default:return TouchMap102.Action(spot);
            }
        }
        // WPF converts the pointer through the inverse of the current zoom and
        // pan matrix. Only the preview changes, never the desktop pet's status.
        void TouchPreview102(Image image,bool original,Func<Move> move,Func<double> elapsed,Action<Move> show,
            MatrixTransform zoom,TranslateTransform follow)
        {
            var group=new TransformGroup();group.Children.Add(follow);
            if(zoom!=null)group.Children.Add(zoom);
            image.RenderTransform=group;image.Cursor=Cursors.Hand;
            Point origin=new Point();
            image.MouseLeftButtonDown+=(s,e)=>{
                Point p=e.GetPosition(image);
                int suit=original?0:trying?theme:D.Theme;
                Move pose=Pick106(Motion106.Sample(move(),elapsed(),suit),suit,p.X*Sprites.W/image.Width,p.Y*Sprites.H/image.Height);
                show(pose);e.Handled=true;
                if(!fox.Book.Seven.Motion)return;
                follow.BeginAnimation(TranslateTransform.XProperty,null);
                follow.BeginAnimation(TranslateTransform.YProperty,null);
                origin=e.GetPosition(Body);image.CaptureMouse();
            };
            image.MouseMove+=(s,e)=>{
                if(!image.IsMouseCaptured || e.LeftButton!=MouseButtonState.Pressed)return;
                var delta=e.GetPosition(Body)-origin;
                double k=zoom==null?1:zoom.Matrix.M11;
                follow.X=Desktop.Clamp(delta.X*.18,-6,6)/k;
                follow.Y=Desktop.Clamp(delta.Y*.14,-4,4)/k;
            };
            image.MouseLeftButtonUp+=(s,e)=>{if(image.IsMouseCaptured){image.ReleaseMouseCapture();e.Handled=true;}};
            image.LostMouseCapture+=delegate{
                var ease=new QuadraticEase{EasingMode=EasingMode.EaseOut};
                var duration=new Duration(TimeSpan.FromMilliseconds(190));
                var x=new DoubleAnimation(follow.X,0,duration){EasingFunction=ease,FillBehavior=FillBehavior.Stop};
                var y=new DoubleAnimation(follow.Y,0,duration){EasingFunction=ease,FillBehavior=FillBehavior.Stop};
                follow.X=follow.Y=0;
                follow.BeginAnimation(TranslateTransform.XProperty,x);
                follow.BeginAnimation(TranslateTransform.YProperty,y);
            };
        }
        static Brush Transparency102()
        {
            var grid=new DrawingGroup();
            using(var c=grid.Open()){
                Brush tint=Ink("#D7E4EB");
                c.DrawRectangle(Ink("#FAFCFD"),null,new Rect(0,0,24,24));
                c.DrawRectangle(tint,null,new Rect(0,0,12,12));
                c.DrawRectangle(tint,null,new Rect(12,12,12,12));
            }
            var tile=new DrawingBrush(grid){TileMode=TileMode.Tile,ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,24,24)};
            tile.Freeze();return tile;
        }
        Action restorePreview102;
        static Geometry PreviewCut102(FrameworkElement surface,double x,double y)
        {
            Geometry cut=new RectangleGeometry(new Rect(0,0,surface.Width,surface.Height));
            for(int i=0;i<2;i++){
                var aperture=new RectangleGeometry(new Rect(x+8+216*i,y+38,209,208),13,13);
                cut=new CombinedGeometry(GeometryCombineMode.Exclude,cut,aperture);
            }
            cut.Freeze();return cut;
        }
        void ReviewLooks95(int returnPage)
        {
            StopPages();Body.Children.Clear();
            if(!trying)KeepLook();
            if(!OldWardrobe102)art.Warm102(theme,style,pins108);
            var sheet=Card(Body,0,0,441,382,"#E6F1FA");Card(Body,452,0,242,382,"#E5F4F0");
            var leftTitle=At(Body,Text("经典蓝围巾",14,navy,true),8,10);
            var rightTitle=At(Body,Text("",14,teal,true),224,10);
            foreach(var label in new[]{leftTitle,rightTitle}){
                label.Width=209;label.TextAlignment=TextAlignment.Center;label.TextTrimming=TextTrimming.CharacterEllipsis;
            }
            var frames=new Canvas[2];var pictures=new Image[2];
            // Keep the two panes registered even while the user zooms around
            // the cursor, drags the view or advances one exposure at a time.
            var transform=new MatrixTransform();
            var follow=new TranslateTransform();
            var minus=Btn(Body,"−",10,257,34,32,()=>{},"#FFFFFF");minus.FontSize=19;
            var factor=Btn(Body,"100%",48,257,68,32,()=>{},"#FFFFFF");factor.ToolTip="恢复原始大小与居中位置";
            var plus=Btn(Body,"＋",120,257,34,32,()=>{},"#FFFFFF");plus.FontSize=16;
            double scale=1,x=0,y=0;
            Action apply=()=>{
                x=Desktop.Clamp(x,Math.Min(0,Sprites.W*(1-scale)),0);
                y=Desktop.Clamp(y,Math.Min(0,Sprites.H*(1-scale)),0);
                transform.Matrix=new Matrix(scale,0,0,scale,x,y);
                minus.IsEnabled=scale>1;plus.IsEnabled=scale<3;
                factor.Content=(int)Math.Round(scale*100)+"%";
            };
            Action<double,Point> zoom=(step,p)=>{
                double s=Desktop.Clamp(scale+step,1,3);
                x=p.X-(p.X-x)*s/scale;y=p.Y-(p.Y-y)*s/scale;scale=s;apply();
            };
            Point middle=new Point(Sprites.W/2,Sprites.H/2);
            plus.Click+=delegate{zoom(.5,middle);};minus.Click+=delegate{zoom(-.5,middle);};
            factor.Click+=delegate{scale=1;apply();};apply();
            for(int i=0;i<2;i++){
                var frame=frames[i]=At(Body,new Canvas{Width=209,Height=208,ClipToBounds=true,
                    Clip=new RectangleGeometry(new Rect(0,0,209,208),13,13)},8+i*216,38);
                var picture=pictures[i]=At(frame,new Image{Width=Sprites.W,Height=Sprites.H,Stretch=Stretch.Fill},8.5,0);
                picture.Name=i==0?"ClassicCompare":"DressedCompare";
                Point grip=new Point();
                frame.MouseWheel+=(s,e)=>{
                    Point p=e.GetPosition(frame);p.X-=8.5;
                    zoom(e.Delta>0?.5:-.5,p);e.Handled=true;
                };
                frame.MouseRightButtonDown+=(s,e)=>{
                    if(scale<=1 || e.LeftButton==MouseButtonState.Pressed)return;
                    grip=e.GetPosition(frame);frame.CaptureMouse();frame.Cursor=Cursors.SizeAll;e.Handled=true;
                };
                frame.MouseMove+=(s,e)=>{
                    if(!frame.IsMouseCaptured)return;
                    Point p=e.GetPosition(frame);x+=p.X-grip.X;y+=p.Y-grip.Y;grip=p;apply();
                };
                frame.MouseRightButtonUp+=(s,e)=>{if(frame.IsMouseCaptured)frame.ReleaseMouseCapture();};
                frame.LostMouseCapture+=delegate{frame.Cursor=null;};
            }
            int backdrop=0;
            // The panel itself is transparent. Punch two apertures in its
            // backing cards, without reading or copying any desktop pixels.
            // One step of alpha keeps pointer events inside the aperture.
            var panel=Root.Children[0] as Border;
            var originalClip=panel==null?null:panel.Clip;
            var panelCut=panel==null?null:PreviewCut102(panel,Canvas.GetLeft(Body),Canvas.GetTop(Body));
            var sheetCut=PreviewCut102(sheet,0,0);
            restorePreview102=()=>{if(panel!=null)panel.Clip=originalClip;sheet.Clip=null;};
            Brush[] grounds={Ink("#F8FBFF"),Transparency102(),Ink("#223852"),Ink("#01000000")};
            string[] names={"柔光","透明","夜色","桌面"};
            var ground=Btn(Body,"",162,257,132,32,()=>{},"#FFFFFF");
            ground.Name="Background102";ground.ToolTip="柔光、透明棋盘格、夜色、实时透出后方桌面";
            Action setGround=()=>{
                if(backdrop==3 && panel!=null){panel.Clip=panelCut;sheet.Clip=sheetCut;}
                else restorePreview102();
                foreach(var frame in frames)frame.Background=grounds[backdrop];
                ground.Content="背景   "+names[backdrop]+"   ›";
            };
            setGround();ground.Click+=delegate{backdrop=(backdrop+1)%(panel==null?3:grounds.Length);setGround();};
            var wear=Btn(Body,"",302,257,129,32,()=>{},navy,"#FFFFFF");
            var timeline=At(Body,new Slider{Name="Frame102",Minimum=0,SmallChange=1,LargeChange=1,TickFrequency=1,
                IsSnapToTickEnabled=true,IsMoveToPointEnabled=true,Width=315,Height=26,ToolTip="拖动到指定帧并暂停"},10,300);
            var readout=At(Body,Text("",13,navy,true),324,300);readout.Width=107;readout.TextAlignment=TextAlignment.Center;
            var prev=Btn(Body,"上一帧",10,334,99,36,()=>{},"#FFFFFF");
            var pause=Btn(Body,"暂停",117,334,100,36,()=>{},teal,"#FFFFFF");
            var next=Btn(Body,"下一帧",225,334,99,36,()=>{},"#FFFFFF");
            var replay=Btn(Body,"从头播放",332,334,99,36,()=>{},"#FFFFFF");
            var moves=(Move[])Enum.GetValues(typeof(Move));
            string[] labels=new string[moves.Length];
            for(int j=0;j<labels.Length;j++)labels[j]=(j+1).ToString("000")+"   "+Name102(moves[j]);
            Btn(Body,"动作工作室",465,9,106,34,()=>Studio111(),teal,"#FFFFFF").Name="Studio111";
            Btn(Body,"返回试衣间",579,9,102,34,()=>Page(returnPage),"#FFFFFF");
            var choice=At(Body,new ComboBox{Name="Action102",ItemsSource=labels,Width=216,Height=34,
                Padding=new Thickness(7,5,2,4),MaxDropDownHeight=246},465,54);
            Action<int> change=delta=>choice.SelectedIndex=(choice.SelectedIndex+delta+moves.Length)%moves.Length;
            Btn(Body,"上一个",465,96,104,33,()=>change(-1),"#FFFFFF");
            Btn(Body,"下一个",577,96,104,33,()=>change(1),"#FFFFFF");
            var speed=At(Body,new ComboBox{Name="Speed102",ItemsSource=new[]{"0.25 ×","0.5 ×","0.75 ×","1 ×","1.25 ×","1.5 ×"},
                SelectedIndex=3,Width=104,Height=33,Padding=new Thickness(8,5,2,4),ToolTip="播放速度"},465,139);
            var loop=Check("单个循环",true,583,146);
            var featureButton=Btn(Body,"服装专属动作",465,178,216,29,()=>{},"#BFEFE5",teal);
            featureButton.Name="Perform104";featureButton.FontSize=13;
            Move current=Move.Idle;
            bool frozen=false,writing=false;
            int last=-1;long exposure110=-1;
            double elapsed=0;
            long clock=Now8;
            // Both figures share real time in playback. Pausing or seeking
            // snaps to the same one of the 30 poses, regardless of costume.
            Action draw=()=>{
                int n=Motion106.Count;
                int index=Motion106.Index(current,elapsed);
                long tick=(long)(elapsed/(fox.Book.Link.Quality==0?38:16));
                if(last==index && exposure110==tick)return;
                last=index;exposure110=tick;
                pictures[0].Source=art.Preview106(Motion106.Sample(current,elapsed,0),0,0,0);
                pictures[1].Source=Sample106(current,elapsed);
                writing=true;timeline.Maximum=n-1;timeline.Value=index;writing=false;
                readout.Text="第 "+(index+1)+" / "+n+" 帧";
            };
            Action<bool> freeze=on=>{
                frozen=on;pause.Content=on?"继续":"暂停";clock=Now8;
                if(ticker!=null){
                    if(on)ticker.Stop();else if(!ticker.IsEnabled)ticker.Start();
                }
            };
            Action restart=()=>{freeze(false);elapsed=0;last=-1;draw();};
            Action<Move> play=pose=>{
                int k=Array.IndexOf(moves,pose);
                if(k==choice.SelectedIndex)restart();else if(k>=0)choice.SelectedIndex=k;
            };
            featureButton.Click+=delegate{play(Move.Dress);};
            Action<int> seek=index=>{
                freeze(true);
                int count=Motion106.Count;
                int target=(index+count)%count;
                elapsed=Motion106.At(current,target);
                last=-1;draw();
            };
            timeline.ValueChanged+=delegate{if(!writing)seek((int)Math.Round(timeline.Value));};
            timeline.PreviewMouseLeftButtonDown+=delegate{seek(last);};
            choice.SelectionChanged+=delegate{
                if(choice.SelectedIndex<0)return;
                current=moves[choice.SelectedIndex];restart();
            };
            pause.Click+=delegate{if(frozen)freeze(false);else seek(last);};
            prev.Click+=delegate{seek(last-1);};next.Click+=delegate{seek(last+1);};
            replay.Click+=delegate{restart();};
            var quick=new[]{Move.Left,Move.Right,Move.Jump,Move.Rub,Move.Cheek,Move.Paw,Move.Sleep,Move.Wake,Move.Stretch};
            for(int j=0;j<quick.Length;j++){
                Move pose=quick[j];
                Btn(Body,Name102(pose),465+74*(j%3),213+39*(j/3),68,33,()=>play(pose),"#FFFFFF");
            }
            var star=StarButton102(465,334,104,36);
            Action refresh=()=>{
                int selected=trying?theme:D.Theme;
                featureButton.Content=selected==0?"整理衣服  ›":"专属动作  ·  "+OutfitScore104.Names[selected]+"  ›";
                rightTitle.Text=(trying?"试穿  ·  ":"已穿  ·  ")+LookName;
                rightTitle.ToolTip=LookName+"  ·  "+Parts102(CurrentLook102%1024,Accessory108.Wear(CurrentLook102));
                wear.IsEnabled=trying;wear.Content=trying?"穿上":"已穿上";star();last=-1;draw();
            };
            wear.Click+=delegate{
                WearLook();refresh();
                hint.Text=fox.SaveProblem?"存档写入失败。":"已穿上「"+LookName+"」，小镇和桌面同步。";
            };
            Btn(Body,"恢复蓝围巾",577,334,104,36,()=>{
                fox.Outfit8(0,0);KeepLook();refresh();
                hint.Text=fox.SaveProblem?"存档写入失败。":"已恢复经典蓝围巾。收藏、最近穿过和快捷搭配均可在试衣间查看。";
            },"#D2E6FC",navy).ToolTip="桌面和小镇立即恢复经典蓝围巾";
            choice.SelectedIndex=0;refresh();
            for(int i=0;i<2;i++)
                TouchPreview102(pictures[i],i==0,()=>current,()=>elapsed,play,transform,follow);
            Repeat(fox.Book.Link.Quality==0?40:17,()=>{
                if(frozen)return;
                long t=Now8;elapsed+=Math.Max(0,t-clock)*(speed.SelectedIndex+1)*.25;clock=t;
                int length=Animation.Get(current).Duration;
                if(elapsed>=length){
                    if(loop.IsChecked!=true){change(1);return;}
                    elapsed%=length;
                }
                draw();
            });
            hint.Text="左右同步播放 "+moves.Length+" 个动作。滚轮放大，按住右键平移，点倍率复位。轻触小冰可摸头、揉脸、碰爪。";
        }
    }
}
