using System;
using System.Windows;
using Draw=System.Drawing;
using Forms=System.Windows.Forms;

namespace Xiaobing
{
    internal sealed partial class Companion
    {
        internal readonly Pointer102 Pointer102=new Pointer102();
        internal int EffectSuit102;
        internal bool Late102 {get{return hour>=23 || hour<5;}}
        internal bool TouchEnabled102 {get{return D8.Details && Book.Seven.Motion;}}
        internal static readonly string[] Eggs102={"碰碰爪","毛绒炸弹","指尖枕头","耳朵打架","围巾歪啦","雪地脚印",
            "熊猫翻滚","学位帽飞了","实验小事故","键盘小助手","不许走","晚安吻"};
        internal static readonly string[] Clues102={"在前爪旁停一会儿","快快地来回摸头","托住下巴，别松开","让两只耳朵轮流听","轻拉围巾，再松手",
            "冰雪套装适合散步","熊猫睡衣的肚皮很怕痒","戴上学位帽，多跳一跳","科研助手的鼻子有点痒","程序员陪你工作","牵手走远一点，再松开","深夜轻点鼻尖"};
        static readonly string[] Lines102={"爪爪碰一下！","哎呀，毛毛全竖起来了！","就借你的指尖，睡一会儿。","左耳说它也想听！",
            "等一下，我把围巾系好。","","滚一圈，变成熊猫团子！","帽子！呼，接住了。","阿嚏！试管里冒泡啦。","","再陪我走一小段嘛。","啵，晚安。"};
        internal void NativeEgg(int id,long now)
        {
            if(id<0 || !TouchEnabled102 || !Pointer102.BeginEffect(id,now))return;
            EffectSuit102=D8.Theme;
            // Passive events and effects during a gesture must not cancel a
            // held pointer, change work mode or interrupt locomotion.
            switch(id){
                case 0:Begin(Move.Paw,now);break;
                case 2:
                    Begin(Move.Sleep,now);SleepingBeside95=true;RestSide95=0;
                    Book.Page.Record(Move.Sleep,Book.Wear,false,false,this);BondEvent("nap");break;
                case 4:Begin(Move.Scarf,now);break;
                case 6:if(Action!=Move.Belly)Begin(Move.Belly,now);break;
                case 8:Begin(Move.Sneeze,now);break;
                case 10:Begin(Move.Offer,now);Series(now,Move.Peek);break;
            }
            if(Book.Link.Echo && (!important || now>=until) && Lines102[id]!="")
                Say(Lines102[id],now,Math.Max(Xiaobing.Pointer102.Duration[id],1920),false);
            if(!Book.Bond.Paused && (S100.NativeEggs&(1<<id))==0){
                S100.NativeEggs|=1<<id;Moment("灵动彩蛋 · "+Eggs102[id]);Save();
            }else if(id==2)Save();
        }
        internal void Jump102(long t)
        {
            if(TouchEnabled102 && Pointer102.Jump(D8.Theme,t))NativeEgg(7,t);
        }
        internal void Hind102(long now)
        {
            Begin(Move.Kicks,now);since=now-270;
            if(Book.Link.Echo)Say("脚趾头也怕痒呀。",now,1500,false);
        }
        internal void Back102(long now)
        {
            Begin(Move.BackRub,now);Series(now,Move.Stretch);
            if(Book.Link.Echo)Say("顺着毛毛，一路摸到尾巴。",now,1980,false);
        }
        internal void LookBack102(long t)
        {
            if(TouchEnabled102)Series(t,Move.Peek);
        }
    }

    internal sealed partial class Desktop
    {
        long coastAt102=-5000,stepAt102;
        Vector coast102,lastStep102,pendingCoast1053;
        double coastDone102;
        bool wroteStep102;
        void Unproject102(ref double x,ref double y)
        {
            if(!useInk102)return;
            if(mirrorProfile102)x=Sprites.W-x;
            if(buddy.InBed){x=(x-29)/.7;y=(y-17)/.7;}
            y-=ink.walk && lastClassicSuit!=0?ink.body*(1-Desktop.Clamp((y-157)/32,0,1)):ink.body;
            if(y<134){
                double q=ink.tilt*.01745329;
                double u=x-90,v=y-88;
                x-=ink.headX+ink.look110-q*v;y-=ink.headY+q*u;
            }
        }
        Spot102 SpotAt102(double x,double y)
        {
            Unproject102(ref x,ref y);
            Frame pose=art.FitPose102(lastClassicFrame,lastClassicSuit,lastPhase102);
            if(buddy.Worn<0 && lastClassicSuit==buddy.D8.Theme && buddy.Visible100(Now)==0){
                var pin=art.AccessorySpot110(lastClassicFrame,pose,lastClassicSuit,buddy.D8.Style,buddy.Book.Wear,x,y,
                    useInk102?ink.phase+.25*ink.between103:-1,useInk102?ink.stance110:0);
                if(pin!=Spot102.None)return pin;
            }
            var spot=TouchMap102.At(lastClassicFrame,pose,lastClassicSuit,x,y,lastPhase102,useInk102?ink.between103:0,useInk102?ink.stance110:0);
            // The first tug can shift the collar. Keep a short continuation
            // window so WPF's second button-down isn't mistaken for a jump.
            if(buddy.Pointer102.RepeatPull(Now) && (spot==Spot102.Scarf ||
                x>=57 && x<=126 && y>=129 && y<=159))return Spot102.PullAgain;
            return spot;
        }
        void Press102(double x,double y,long t)
        {
            if(!buddy.TouchEnabled102)return;
            var p=buddy.Pointer102;
            var spot=SpotAt102(x,y);
            p.Start(spot,t);
            if(p.IsPin110){
                p.AccentOrigin110=new Point(x,y);
                p.Look110=buddy.LookCode110;
            }
            if(tap==Move.Hold && spot==Spot102.Hind)pad100=x<91?-1:1;
            if(tap==Move.Squeeze)side95=spot==Spot102.CheekL?-1:1;
            lastStep102=new Vector();stepAt102=-1000;
        }
        bool Travel102(Draw.Point at,long now)
        {
            var p=buddy.Pointer102;
            if(!p.Down || !buddy.TouchEnabled102)return false;
            double dx=(at.X-press.X)/dpiX,dy=(at.Y-press.Y)/dpiY;
            int id=p.Travel(dx/view.Scale,dy/view.Scale,now,buddy.D8.Theme,Math.Max(Math.Abs(dx),Math.Abs(dy)));
            if(id>=0)buddy.NativeEgg(id,now);
            if(p.IsPin110 && p.Reach<=6 && now-downAt<=650)return true;
            return p.Hit==Spot102.Scarf && p.Reach<19 && now-downAt<=850;
        }
        void LeadStep102(double dx,double dy,long elapsed,long now)
        {
            if(elapsed<=0)return;
            var velocity=new Vector(dx/elapsed,dy/elapsed);
            if(now-stepAt102>85 || Vector.Multiply(velocity,lastStep102)<0)lastStep102=velocity;
            else lastStep102+=(velocity-lastStep102)*(1-Math.Exp(-elapsed/41.0));
            stepAt102=now;
        }
        static Vector ReleaseTravel1053(Vector velocity,Vector room,long age,double scale)
        {
            double speed=velocity.Length;
            if(age<0 || age>=90 || speed<=.025)return new Vector();
            Vector heading=velocity/speed;
            double ahead=Vector.Multiply(heading,room);
            if(ahead<=2)return new Vector();
            // Retain a short follow-through on a moving release, but never
            // coast past the hand, against a reversal or on an old sample.
            double fresh=Clamp((90-age)/60.0,0,1);
            return heading*(fresh*Math.Min(ahead,Math.Min(speed*55,18*scale)));
        }
        void Release102(bool led,bool wasDragging,long now)
        {
            var p=buddy.Pointer102;
            if(!p.Down)return;
            int id=p.Release(now,buddy.D8.Theme,led,wasDragging || gestureBlocked,buddy.Late102);
            if(!buddy.TouchEnabled102 || Away || retired || closing || gestureBlocked)return;
            if(led && !Locked && !Passing){
                coast102=pendingCoast1053;
                if(coast102.LengthSquared>0){
                    coastDone102=0;coastAt102=now;
                }
                if(id!=10)buddy.LookBack102(now);
            }
            if(id==11 && (buddy.Show95(now)>=0 || buddy.Action==Move.Sneeze))return;
            buddy.NativeEgg(id,now);
        }
        void Coast102(long t)
        {
            if(coastAt102<0)return;
            bool cancel=Locked || Passing || buddy.Pointer102.Down || buddy.Busy || buddy.Stroking || buddy.OnTrip || Playing ||
                visit.Active || trip.Active || Gliding || !buddy.TouchEnabled102 || t-coastAt102>450;
            double u=Clamp((t-coastAt102)/215.0,0,1);
            if(!cancel){
                double p=1-Math.Pow(1-u,3);
                var delta=(p-coastDone102)*coast102;coastDone102=p;
                Fit(Left+delta.X,Top+delta.Y,NearPet());wroteStep102=true;
                activeThrough=Math.Max(activeThrough,t+260);
            }
            if(cancel || u>=1){
                if(wroteStep102 && !visit.Active && !trip.Active && !Gliding && !dragging)SavePlace();
                wroteStep102=false;coastAt102=-5000;
            }
        }
        void PointerStep102(long t)
        {
            Coast102(t);
            var p=buddy.Pointer102;
            bool active=buddy.TouchEnabled102 && !Passing && !Opening100 && !Playing && toy100==0 &&
                !trip.Active && !visit.Active && !Gliding && !buddy.OnTrip;
            if(p.Down && !(bodyDown || faceDown95 || buddy.Stroking))p.Release(t,0,false,true,false);
            if(p.Down && active){
                buddy.NativeEgg(p.Hold(t,buddy.D8.Theme,dragging || gestureBlocked),t);
                if(!dragging && !gestureBlocked && tap==Move.BackRub && buddy.Action==Move.Idle && t-downAt>350)buddy.Back102(t);
            }
            bool free=active && !buddy.Busy && !buddy.Asleep && !buddy.Stroking &&
                !bodyDown && !faceDown95 && buddy.FocusEnd==0 && buddy.Show95(t)<0 && buddy.Visible100(t)==0;
            bool ambient=!buddy.Book.MutedInvites && buddy.D8.Voluntary && !buddy.S100.QuietMind && buddy.LifeEnabled;
            buddy.NativeEgg(p.Work(free && ambient && buddy.Working && buddy.D8.Theme==2,t),t);
            if(!free || !buddy.Follow || buddy.Working){p.ResetHover();return;}
            var local=new Point(lastSample.X/dpiX-Left,lastSample.Y/dpiY-Top);
            var hand=new Point(local.X/view.Scale,local.Y/view.Scale);
            if(view.IsArrangeValid && view.Fox.IsArrangeValid)local=view.TranslatePoint(local,view.Fox);
            else local=new Point(local.X-(Width-view.Fox.Width)*.5,local.Y-PetView.TopSpace);
            double x=local.X*Sprites.W/view.Fox.Width,y=local.Y*Sprites.H/view.Fox.Height;
            Frame pose=art.FitPose102(lastClassicFrame,lastClassicSuit,lastPhase102);
            var fit=TouchMap102.Fit(pose);
            Unproject102(ref x,ref y);
            bool hit=x>=0 && x<Sprites.W && y>=0 && y<Sprites.H;
            var spot=hit?TouchMap102.At(lastClassicFrame,pose,lastClassicSuit,x,y,lastPhase102,useInk102?ink.between103:0,useInk102?ink.stance110:0):Spot102.None;
            if(hit && buddy.Worn<0 && lastClassicSuit==buddy.D8.Theme){
                var pin=art.AccessorySpot110(lastClassicFrame,pose,lastClassicSuit,buddy.D8.Style,buddy.Book.Wear,x,y,
                    useInk102?ink.phase+.25*ink.between103:-1,useInk102?ink.stance110:0);
                if(pin!=Spot102.None)spot=pin;
            }
            bool quiet=!ambient || buddy.Action!=Move.Idle || t<visitAfter ||
                Forms.Control.MouseButtons!=Forms.MouseButtons.None;
            int id;
            bool mirrored=lastClassicSuit>0 && (lastClassicFrame.Row==2 || lastClassicFrame.Row==88 && lastClassicFrame.Column<2);
            var response=p.Watch(x-(mirrored?Sprites.W-fit.x:fit.x),y-fit.y,spot,t,quiet,out id,hand);
            if(id>=0)buddy.NativeEgg(id,t);
            else if(response!=Move.Idle)buddy.Play(response,t);
            if(response!=Move.Idle){hoverSince=-1;visitAfter=t+2300;}
        }
        void Feedback102(ref Frame shown,long now)
        {
            var p=buddy.Pointer102;
            bool animate=buddy.TouchEnabled102 && !Opening100 && !Away;
            bool walking=trip.Active || LeadingPaw || Gliding;
            int theme=buddy.D8.Theme;
            if(!animate || p.Visible(now)>=0 && buddy.EffectSuit102!=theme)p.Interrupt();
            bool tracks=animate && (theme==8 || theme==24 || theme==28);
            bool stride=walking && (shown.Row==1 || shown.Row==2 || shown.Row==87);
            if(view.Tracks102(tracks,stride,Left,Top,now))buddy.NativeEgg(5,now);
            if(p.Accent110!=Spot102.None){
                if(!animate || !p.Showing110(now) || buddy.Asleep || Passing || walking || dragging ||
                    buddy.Worn>=0 || buddy.LookCode110!=p.Look110 || buddy.Visible100(now)!=0 || p.Visible(now)>=0)
                    p.Accent110=Spot102.None;
                else activeThrough=Math.Max(activeThrough,p.AccentAt110+Pointer102.AccentDuration110);
            }
            if(animate && visit.Active && visit.Playful && buddy.Follow && !buddy.Asleep && !Passing && !p.Down)
                p.Aim110(visit.ChaseLook110);
            p.Update(now,animate,dragging,LeadingPaw);
            int id=animate?p.Visible(now):-1;
            if(id>=0)activeThrough=Math.Max(activeThrough,p.Until);
            if(!walking && !dragging && !buddy.Asleep && animate){
                if(id==1 && buddy.Stroking)shown=Animation.At(Move.Wiggle,p.Age(now));
                else if(id==3)shown=Animation.At(((p.Age(now)/228)&1)==0?Move.EarLeft:Move.EarRight,p.Age(now)%228+66);
                else if(id==11 && (buddy.Action==Move.Sniff || buddy.Action==Move.Idle))shown=Animation.At(Move.Nuzzle,Math.Min(1270,p.Age(now)));
                else if(id==9 && buddy.Working && (buddy.Action==Move.Idle || buddy.Action==Move.Code || buddy.Action==Move.Read))
                    shown=Animation.At(Move.Code,530+p.Age(now));
                else if(p.Hit==Spot102.Chin && now-p.DownAt>=820)shown=Animation.At(Move.Chin,840);
                else if(p.Hit==Spot102.Forehead && buddy.Stroking && p.Close>.68 && now-p.DownAt<4300 && shown.Row!=83 && shown.Row!=84)
                    shown=Animation.At(Move.Rub,490+(long)(195*Math.Sin(now*.004)));
                else if(buddy.Action==Move.BackRub)shown=Animation.At(Move.BackRub,buddy.Age(now));
            }
            view.ApplyPointer102(p,now,id,animate);
        }
    }
}
