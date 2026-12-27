using System;
using System.Windows;
using System.Windows.Media;
using Forms=System.Windows.Forms;
namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        bool pendingGuide;
        long nextMenuSample;
        Frame lastClassicFrame;
        int lastClassicSuit,lastPhase102;
        static readonly Sprites.ClassicFit[,] paintedHeads=new Sprites.ClassicFit[8,6];
        internal static Move ClassicZone(Frame frame,int suit,double x,double y)
        {
            if(suit==0)return Companion.Touch(x,y);
            var artFrame=Companion.SuitFrame(frame,suit);
            int cut=artFrame.Row-99,pose=artFrame.Column;
            if(cut<0 || cut>=8 || pose<0 || pose>=6 || pose==5)return Companion.Touch(x,y);
            var anchor=paintedHeads[cut,pose]??(paintedHeads[cut,pose]=new Sprites.ClassicFit(artFrame));
            bool left=frame.Row==2 || frame.Row==88 && frame.Column<2;
            double eye=left?Sprites.W-anchor.x:anchor.x;
            if(pose==1 && (left?x>115:x<77) && y>102)return Move.Tail;
            if(y>anchor.y+44 || y>=154)return Companion.Touch(x,y);
            // Input already follows the visual transform. Only map the local
            // face back into the original idle drawing's interaction regions.
            double cx=91+(x-eye)/anchor.scale,cy=89+(y-anchor.y)/anchor.scale;
            if(cy>=130 || Math.Abs(cx-91)>72)return Companion.Touch(x,y);
            return Companion.Touch(cx,cy);
        }
        void TryGuide()
        {
            if(Away || !IsVisible || closing || retired || buddy.Busy || screenLocked || bodyDown ||
                buddy.Working || buddy.Asleep || buddy.Stroking || buddy.FocusEnd>0 || buddy.Book.Reminder ||
                Opening100 || trip.Active || visit.Active || toy100!=0 || buddy.SaveProblem)return;
            OpenGuide(true);
        }
        internal void OpenGuide(bool automatic)
        {
            if(closing || retired || Away || screenLocked)return;
            if(Extra!=null){Extra.Activate();return;}
            if(Settings!=null || House!=null || Studio!=null || Journal!=null || Court!=null){OpenMenu();return;}
            pendingGuide=false;EndIntro100();StopPlay();DismissMenu();ReturnToRest();
            buddy.Busy=true;
            Action<int> jump=i=>Dispatcher.BeginInvoke(new Action(delegate{
                if(closing || retired || Away || !IsVisible)return;
                if(i==7){OpenExtra(104);return;}
                OpenMenu();if(Controls!=null)Controls.SelectPage(i);
            }));
            var guide=new ClassicWelcome(art,buddy,jump,seen=>{
                if(!retired && buddy.D8.GuideSeen!=seen){buddy.D8.GuideSeen=seen;buddy.Save();}
            },automatic || buddy.D8.GuideSeen);
            Extra=guide;guide.Owner=this;
            guide.Closed+=delegate{
                Extra=null;buddy.Busy=Away;buddy.Contact(Now);
            };
#if VERIFY
            guide.ShowActivated=false;guide.Opacity=0;
#endif
            guide.Show();
#if !VERIFY
            if(!automatic)guide.Activate();
#endif
        }
        internal void OpenAiConversation()
        {
            if(closing || retired || screenLocked || Away)return;
            // Keep the offline controls in memory. OpenExtra normally focuses
            // an existing Studio, so park it while the companion center is open.
            var offline=Studio;
            if(offline!=null){
                offline.Suspend(true);
                offline.Hide();
                Studio=null;
            }
            try{
                OpenExtra(107);
                var link=Extra as LinkWindow;
                if(link!=null)link.SelectAIChat();
            }finally{
                if(offline!=null)ResumeOfflineWhenFree(offline);
            }
        }
        void ResumeOfflineWhenFree(StudioWindow offline)
        {
            if(closing || retired || offline.Owner!=this || Dispatcher.HasShutdownStarted)return;
            // The companion center may have handed off to another panel.
            Window next=Extra ?? (Window)Settings ?? (Window)Journal ?? (Window)House ?? Court;
            if(next!=null){
                next.Closed+=delegate {ResumeOfflineWhenFree(offline);};
                return;
            }
            Studio=offline;
            buddy.Busy=true;
            if(Away)return;
            offline.Show();
            offline.Suspend(false);
#if !VERIFY
            offline.Activate();
#endif
        }
        void AddClassicTray()
        {
            trayMenu.Items.Add("打开小冰菜单",null,delegate {TrayDo(OpenMenu,true);});
            trayMenu.Items.Add("AI 对话",null,delegate {TrayDo(OpenAiConversation,true);});
            AddFocusTray106();
            AddBloomTray();
            trayMenu.Items.Add("试衣间",null,delegate {TrayDo(()=>OpenExtra(104),true);});
            var perform=new Forms.ToolStripMenuItem("服装专属动作",null,delegate{
                TrayDo(delegate{
                    if(buddy.D8.Theme<=0 || buddy.Busy)return;
                    InterruptWalk();EndIntro100();buddy.Play(Move.Dress,Now);
                },true);
            });
            trayMenu.Opening+=delegate{
                int t=buddy.D8.Theme;
                perform.Visible=t>0;
                perform.Enabled=!buddy.Busy && buddy.TouchEnabled102;
                if(t>0)perform.Text="表演  ·  "+OutfitScore104.Names[t];
            };
            trayMenu.Items.Add(perform);
            trayMenu.Items.Add("喂一颗草莓",null,delegate {TrayDo(delegate {InterruptWalk();buddy.Play(Move.Berry,Now);},true);});
            var play=new Forms.ToolStripMenuItem("互动与陪伴");
            play.DropDownItems.Add("快捷轮盘 · 鼠标中键",null,delegate {TrayDo(()=>OpenExtra(9),true);});
            play.DropDownItems.Add("桌面玩具和喂食",null,delegate {TrayDo(()=>OpenExtra(2),true);});
            play.DropDownItems.Add("小冰的家",null,delegate {TrayDo(OpenHouse,true);});
            play.DropDownItems.Add("聊天和书桌",null,delegate {TrayDo(()=>OpenStudio(0),true);});
            play.DropDownItems.Add("小冰的心事",null,delegate {TrayDo(()=>OpenExtra(1),true);});
            play.DropDownItems.Add("生活手帐",null,delegate {TrayDo(OpenLife,true);});
            play.DropDownItems.Add("伙伴中心",null,delegate {TrayDo(()=>OpenExtra(0),true);});
            play.DropDownItems.Add("陪伴中心",null,delegate {TrayDo(()=>OpenExtra(8),true);});
            trayMenu.Items.Add(play);
            trayMenu.Items.Add(new Forms.ToolStripSeparator());
            CareSection();AddQuietItems();
            trayMenu.Items.Add("新手引导",null,delegate {TrayDo(()=>OpenGuide(false),true);});
        }

        bool brakeLeft102,mirrorProfile102;
        DrawingImage mirrored102;
        ImageDrawing profile102;
        ImageSource MirrorProfile102(ImageSource fox)
        {
            // Keep the cache keyed by the painted frame. Reflect only the
            // complete character, before adding screen-space effects.
            if(mirrored102==null){
                profile102=new ImageDrawing(fox,new Rect(0,0,Sprites.W,Sprites.H));
                var group=new DrawingGroup{Transform=new MatrixTransform(-1,0,0,1,Sprites.W,0)};
                group.Children.Add(profile102);mirrored102=new DrawingImage(group);
            }else if(profile102.ImageSource!=fox)profile102.ImageSource=fox;
            return mirrored102;
        }

        internal ImageSource ClassicFrame(Frame frame,bool bed,long now,Touch100 effect)
        {
            int theme=effect.Show==15?19:effect.Show==7?20:effect.Show==8?24:0;
            // Preserve the selected clothes during local status updates.
            lastClassicFrame=frame;lastClassicSuit=theme==0?buddy.D8.Theme:theme;
            ImageSource fox=useInk102 ? art.Display102(ink,lastClassicSuit,theme==0?buddy.D8.Style:0,
                theme==0?buddy.Book.Wear:0,theme==0?buddy.Worn+1:0,bed,buddy.Book.MoonBed) :
                theme==0 ? art.DawnLook(frame,buddy,bed,now) :
                art.ClassicLook(frame,theme,0,0,0,bed,buddy.Book.MoonBed);
            if(frame.Row!=98)brakeLeft102=false;
            bool left=frame.Row==78 ? (trip.Active && trip.OutboundLeft || Gliding && glidePath.StartsLeft102) :
                frame.Row==98 && brakeLeft102;
            mirrorProfile102=left && useInk102 && lastClassicSuit!=0 && !bed &&
                art.FitPose102(frame,lastClassicSuit,lastPhase102).Column==1;
            if(mirrorProfile102)fox=MirrorProfile102(fox);
            return effects.Paint(fox,effect,now,buddy.Book.Seven.Motion);
        }
        readonly ClassicEffects effects=new ClassicEffects();
    }
    internal sealed class ClassicEffects
    {
        readonly DrawingGroup drawing=new DrawingGroup();
        readonly DrawingImage composite;
        static readonly Rect area=new Rect(0,0,Sprites.W,Sprites.H);
        static readonly Pen rain=new Pen(PlayArt.Ink("#9B52A0DE"),1.35);
        static readonly Brush floret=PlayArt.Ink("#FFF0AABC"),leaf=PlayArt.Ink("#FFEAAA58");
        internal ClassicEffects(){
            drawing.ClipGeometry=new RectangleGeometry(area);
            composite=new DrawingImage(drawing);
        }
        internal ImageSource Paint(ImageSource image,Touch100 s,long t,bool animate)
        {
            int id=s.Show,weather=animate?s.Weather:0;
            if(!s.Opening && s.Toy==0 && id==0 && s.Lab==0 && weather==0)return image;
            if(!animate)t=730;
            // Open replaces all instructions, including the last toy and the last outfit.
            using(var d=drawing.Open()){
                d.DrawRectangle(Brushes.Transparent,null,area);
                bool snowman=id==8 && s.EventAge>610 && s.EventAge<3150;
                if(snowman){
                    Trinket100.Draw(d,17,97,115-4*Math.Sin(t*.011),t,2.12);
                    Trinket100.Draw(d,16,97,35,t,1.26);
                }else d.DrawImage(image,area);
                int prop=id==9?22:id==11?11:id==12?12:id==13?13:id==14?14:id==15?15:
                     s.Lab==5?22:s.Lab==4?19:s.Lab==6 || s.Lab==8?13:s.Lab==2 || s.Lab==7?18:0;
                if(prop>0)Trinket100.Draw(d,prop,id==14?143:156,164+Math.Sin(t*.006)*2,t,.85);
                if(id==10)Trinket100.Draw(d,21,138,98,t,.85);
                if(id==3)Trinket100.Draw(d,21,94,28,t,1.2);
                if(id==6 && s.EventAge<1180)Trinket100.Draw(d,6,36+s.EventAge*.018,151,t,.67);
                if(weather>0 || id==5 || id==15 || s.Lab==5 || s.Opening || snowman){
                    for(int i=0;i<10;i++){
                        double phase=((t+587*i)%2700)/2700.0;
                        double x=(i%2==0?14:174)+Math.Sin(i*1.72+phase*5)*10,y=phase*193;
                        d.PushOpacity(Math.Sin(phase*Math.PI)*.88);
                        if(weather==2)d.DrawLine(rain,new Point(x,y),new Point(x-3,y+8));
                        else if(weather==3)d.DrawEllipse(Brushes.AliceBlue,rain,new Point(x,y),2,2);
                        else if(weather==4 || weather==5)d.DrawEllipse(weather==4?floret:leaf,null,new Point(x,y),4,2.4);
                        else Trinket100.Draw(d,21,x,202-y,t,.34+.45*phase);
                        d.Pop();
                    }
                }
                if(s.Toy>0)Trinket100.Draw(d,s.Toy,s.TargetX,s.TargetY,t);
            }
            return composite;
        }
    }
    internal sealed partial class PetView
    {
        readonly RotateTransform touchLean=new RotateTransform(0);
        readonly TranslateTransform touchShift=new TranslateTransform();
        long touchTime;
        internal void ClassicMotion(Touch100 s,long now,double x,double y,bool animate)
        {
            double dt=Desktop.Clamp(now-touchTime,0,88);touchTime=now;
            double k=animate?1-Math.Exp(-dt/62):1;
            double lean=animate?Desktop.Clamp(.065*x,-4,4):0;
            double dip=animate?Desktop.Clamp(y*.08,-4,4):0;
            if(s.Opening && animate)dip-=Math.Sin(Math.PI*Desktop.Clamp((s.Intro-1100)/850.0,0,1))*12;
            if(s.Show==1 && animate)dip+=5*Math.Sin(Math.PI*Desktop.Clamp(s.EventAge/2360.0,0,1));
            touchLean.Angle=Ease(touchLean.Angle,lean,k);
            touchShift.X=Ease(touchShift.X,lean*Scale*.43,k);
            touchShift.Y=Ease(touchShift.Y,dip*Scale,k);
        }
    }
}

