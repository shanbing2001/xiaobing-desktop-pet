using System;
using System.Windows;
using InputKey=System.Windows.Input.Key;

namespace Xiaobing
{
    internal enum GameKind { Ball, Hide, Fly, Snow, Pairs, Lights, Jump, Fishing }

    // Positions use the same 672 by 378 logical field as LawnView. No timeouts
    // or negative scores. Each instance can be credited exactly once.
    internal sealed class GardenRun
    {
        internal const double Floor=308, Flight=.70;
        internal static readonly string[] Titles={"抛球接力","捉迷藏","追蝴蝶","接雪花","甜点翻翻","星灯小径","云朵跑酷","月湾钓鱼"};
        internal static readonly string[] Help={
            "瞄准地上的爪印，绿圈亮起时点按抛球。接住 3 次。",
            "点击露出耳朵的花丛，或按 1、2、3。找到小冰 3 次。",
            "点击紫蝴蝶，小冰会跳起来碰它。成功 4 次。",
            "移动鼠标或按住左右键，跟着冰晶下方的光圈，接住 5 朵。",
            "找出 6 对相同甜点。方向键选牌，空格翻牌，H 提示一次。",
            "点击旋转光路，点亮 3 座灯塔。方向键选格，空格旋转，H 提示。",
            "看到起跳提示时，点击或按空格越过乌云，收集 6 颗星。",
            "点击或按空格抛竿。浮标下沉、亮起时再按一次，钓到 4 条鱼。"
        };
        static readonly int[] Goals={3,3,4,5,6,3,6,4};
        internal readonly GardenExtra107 Extra;
        internal double WalkDistance,Velocity;
        internal bool KeyboardAim;
        internal void Stop107(){Aim=X;slide=0;}
        internal int Hovered=-1,LastBush=-1,Chain,BestChain;
        internal double FlyX=-1,FlyY=-1;
        internal double LastMiss=-99;
        internal double Forecast { get{return ProjectedX(Time+Flight);} }
        internal bool Aligned {get{return Math.Abs(Aim-Forecast)<=78;}}
        internal double SnowMark {get{return Limit(offset+41*Math.Sin(2.1*(177.0/(104+Score*8))+phase));}}
        readonly Random random;
        internal readonly GameKind Kind;
        internal int Id { get { return (int)Kind; } }
        internal int Goal { get { return Goals[Id]; } }
        internal int Score { get; private set; }
        internal int Misses { get; private set; }
        internal bool Won { get {return Score>=Goal;} }
        internal bool Credited { get; private set; }
        internal bool Started,Paused;
        internal double Time,X=336,Y=Floor,Aim=336,TargetX,TargetY,Rotation;
        internal bool Shooting;
        internal double landing;
        internal int Hole { get; private set; }
        internal bool Shown { get {return Kind==GameKind.Hide && (Time<hold || Won);} }
        internal double EarHeight
        {
            get
            {
                if(Time<clue) return 56;
                double beat=(Time-changed)%2.55;
                return beat>1.25?0:Math.Max(0,Math.Sin(beat*Math.PI/1.25)*59);
            }
        }
        internal double HitAge {get {return Time-lastPoint;}}
        internal string Message {get {return Time<until?feedback:"";}}
        internal Frame Pose { get; private set; }
        internal static double Bush(int index) {return 132+204*index;}
        static int BushAt(double x,double y){
            for(int i=0;i<3;i++){
                double dx=Math.Abs(x-Bush(i));
                if(dx<=90 && y>=132 && y<=333 || dx<=26 && y>=310 && y<=360)return i;
            }
            return -1;
        }
        internal bool Airborne {get {return Y<Floor-3;}}
        internal bool Busy {get {return Time<hold;}}
        internal double FlightTime {get {return Time-launched;}}
        internal Point RecentFly(double lag){
            double t=Math.Max(0,Time-changed-(Reaching?FlightTime:0)-lag);
            return new Point(offset+74*Math.Sin(1.63*t+phase)+17*Math.Sin(3.8*t),
                             128+57*Math.Sin(1.95*t+phase*.67)+9*Math.Cos(4.7*t));
        }
        internal bool Reaching {get {return Kind==GameKind.Fly && launched>=0;}}
        internal bool ButterflyPresent {get {return !Reaching || FlightTime<.48;}}
        internal bool FlakePresent {get {return Time>=hold && !Won;}}
        double launched=-1,from,changed,clue,offset,phase,hold,until,lastPoint=-30,jumpX,jumpY;
        string feedback="";
        internal GardenRun(GameKind kind,int seed)
        {
            Kind=kind; random=new Random(seed);
            Pose=new Frame(0,0); Hole=-1;
            switch(kind){
                case GameKind.Pairs:Extra=new GardenPairs107(this,random);break;
                case GameKind.Lights:Extra=new GardenLights107(this,random);break;
                case GameKind.Jump:Extra=new GardenJump107(this,random);break;
                case GameKind.Fishing:Extra=new GardenFishing107(this,random);break;
                default:ResetTarget();break;
            }
        }
        internal static double Limit(double x) {return Math.Max(63,Math.Min(609,x));}
        internal void MoveTo(double x) { if(!Paused && !Won) Aim=Limit(x); }
        internal void Start(){ Started=true; Paused=false; }
        internal void Hover(double x,double y){
            if(!Started || Paused || Won)return;
            if(Extra!=null){Extra.Hover(x,y);return;}
            Hovered=-1;
            if(x<0 || x>672 || y<0 || y>378){FlyX=-1;return;}
            KeyboardAim=false;
            if(Kind==GameKind.Ball || Kind==GameKind.Snow)MoveTo(x);
            if(Kind==GameKind.Hide)Hovered=BushAt(x,y);
            FlyX=x;FlyY=y;
            if(Kind==GameKind.Fly && (x-TargetX)*(x-TargetX)+(y-TargetY)*(y-TargetY)<=47*47)Hovered=0;
        }
        internal void Key(InputKey key){
            if(!Started || Paused || Won)return;
            if(Extra!=null){Extra.Key(key);return;}
            if(Kind==GameKind.Hide){
                int n=(int)key-(int)InputKey.D1;
                if(n<0 || n>2)n=(int)key-(int)InputKey.NumPad1;
                if(n>=0 && n<3)Click(Bush(n),230);
            }
            if(Kind==GameKind.Fly && key==InputKey.Space){
                KeyboardAim=true;Click(Aim,TargetY);
            }
            if(Kind==GameKind.Ball && key==InputKey.Space)Click(Aim,217);
        }
        internal int Credit(Companion buddy,long now)
        {
            if(!Won || Credited) return 0;
            Credited=true;
            return buddy.CompleteGame(Kind,now);
        }
        internal void Notice107(string text,double length)
        {
            feedback=text; until=Time+length;
        }
        internal void Add107(string text){
            if(!Started || Paused || Won)return;
            Score++; lastPoint=Time;Chain++;BestChain=Math.Max(BestChain,Chain);
            Notice107(text,.70);
        }
        void PointForFox()
        {
            Add107(Kind==GameKind.Hide?"找到啦！":Kind==GameKind.Fly?"碰到啦！":"接住啦！");
            Pose=Animation.At(Move.Jump,180);
        }
        internal void Miss107(string hint) {Misses++;Chain=0;LastMiss=Time;Notice107(hint,1.05);}
        void ResetTarget()
        {
            phase=random.NextDouble()*Math.PI*2;
            changed=Time;
            if(Kind==GameKind.Hide)
            {
                Hole=Hole<0 ? random.Next(3) : (Hole+1+random.Next(2))%3;
                X=Bush(Hole);
            }
            else if(Kind==GameKind.Snow)
            {
                offset=random.Next(108,565);
                TargetX=offset+41*Math.Sin(phase); TargetY=28;
            }
            else if(Kind==GameKind.Fly)
            {
                offset=random.Next(145,528); FlyTarget();
            }
            else {TargetX=336;TargetY=324;}
        }
        void FlyTarget()
        {
            double a=Time-changed;
            Point at=RecentFly(0);TargetX=at.X;TargetY=at.Y;
            Rotation=19*Math.Cos(1.63*a+phase);
        }
        internal double ProjectedX(double time) { return 336+202*Math.Sin(time*1.12); }
        internal static Point Arc(double x,double f)
        {
            return new Point(336+(x-336)*f,324-107*f-494*f*(1-f));
        }
        internal void Click(double x,double y)
        {
            if(!Started || Paused || Won || Busy) return;
            if(Extra!=null){Extra.Click(x,y);return;}
            MoveTo(x);
            switch(Kind)
            {
                case GameKind.Ball:
                    if(Shooting) return;
                    landing=Aim; launched=Time; Shooting=true; break;
                case GameKind.Hide:
                    int pick=BushAt(x,y);
                    if(pick<0)return;
                    if(pick!=Hole)
                    {
                        LastBush=pick;
                        clue=Time+1.15; Miss107("嘘，再看看哪儿在动"); return;
                    }
                    PointForFox(); hold=Time+1.04; break;
                case GameKind.Fly:
                    if(Reaching) return;
                    if(Math.Pow(x-TargetX,2)+Math.Pow(y-TargetY,2)>47*47)
                    { Miss107("点紫色蝴蝶就好"); return; }
                    launched=Time; from=X; jumpX=TargetX; jumpY=TargetY;
                    break;
            }
        }
        static double Chase(double pos,double goal,double distance)
        {
            return pos+Math.Sign(goal-pos)*Math.Min(distance,Math.Abs(pos-goal));
        }
        internal void Step(double delta)
        {
            if(!Started || Paused || Won || delta<=0 || Double.IsInfinity(delta) || Double.IsNaN(delta)) return;
            while(delta>1e-9 && !Won)
            {
                double dt=Math.Min(delta,1.0/60);
                Advance(dt); delta-=dt;
            }
        }
        void Advance(double dt)
        {
            Time+=dt;
            long ms=(long)(Time*1000);
            double old=X;
            if(Extra!=null){Extra.Step(dt);return;}
            Pose=Animation.At(Move.Idle,ms);
            switch(Kind)
            {
                case GameKind.Ball:
                    X=ProjectedX(Time);
                    Pose=Animation.At(Math.Cos(Time*1.12)>0?Move.Right:Move.Left,ms);
                    if(Math.Abs(Math.Cos(Time*1.12))<.10)Pose=Frame.Look(0);
                    if(Shooting)
                    {
                        double f=Math.Min(1,FlightTime/Flight);
                        Point ball=Arc(landing,f); TargetX=ball.X; TargetY=ball.Y; Rotation=530*f;
                        if(f>.70 && Math.Abs(ProjectedX(launched+Flight)-landing)<85)
                            Pose=Animation.At(Move.Jump,(long)(210+(f-.7)*400));
                        if(f>=1)
                        {
                            Shooting=false;
                            if(Math.Abs(ProjectedX(launched+Flight)-landing)<=78) PointForFox();
                            else Miss107("瞄准爪印，等落点变绿再抛");
                            hold=Time+.50;
                        }
                    }
                    else
                    {
                        TargetX=336;TargetY=324;Rotation=0;
                        if(HitAge<.45) Pose=Animation.At(Move.Wave,(long)(HitAge*1000)+275);
                    }
                    break;
                case GameKind.Hide:
                    if(Busy) Pose=Animation.At(Move.Wave,(long)(HitAge*1000));
                    else if(hold>0) {hold=0; ResetTarget();}
                    break;
                case GameKind.Fly:
                    if(!Reaching)
                    {
                        FlyTarget();
                        X=Chase(X,TargetX,135*dt);
                        Pose=Math.Abs(X-TargetX)>5 ? Animation.At(X< TargetX ? Move.Right : Move.Left,ms) :
                            Frame.Look(TargetX<X ? 15 : 1);
                    }
                    else
                    {
                        double f=Math.Min(1,FlightTime/.96);
                        double approach=Math.Min(1,f*2);
                        X=from+(jumpX-from)*Town95.Smooth(approach);
                        Y=Floor-4*f*(1-f)*(Floor-jumpY-84);
                        Pose=Animation.At(Move.Jump,(long)(f*622));
                        if(f>=1)
                        {
                            Y=Floor; launched=-1; PointForFox(); ResetTarget();
                        }
                    }
                    break;
                case GameKind.Snow:
                    // Brake into the pointer instead of instantly reversing the foot cycle.
                    double speed=Math.Min(560,Math.Sqrt(2*3800*Math.Abs(Aim-X)));
                    slide=Chase(slide,Math.Sign(Aim-X)*speed,dt*4300);
                    double advance=slide*dt;
                    if((Aim-X-advance)*(Aim-X)<=0){X=Aim;slide=0;}
                    else X=Limit(X+advance);
                    if(Math.Abs(X-old)>.02) Pose=Animation.At(X>old?Move.Right:Move.Left,ms);
                    else Pose=Frame.Look(TargetX<X ? 15 : 1);
                    if(Busy) {Pose=Animation.At(Move.Jump,(long)(HitAge*1000)+110);break;}
                    if(hold>0) { hold=0; ResetTarget(); }
                    double age=Time-changed;
                    TargetX=offset+41*Math.Sin(2.1*age+phase);
                    TargetY=28+age*(104+Score*8);
                    Rotation=age*88;
                    if(TargetY>=205 && TargetY<=289 && Math.Abs(X-TargetX)<=53)
                    { PointForFox();hold=Time+.52; }
                    else if(TargetY>334)
                    {Miss107("跟着下一朵慢慢来");ResetTarget();}
                    break;
            }
            Velocity=(X-old)/dt;
            WalkDistance+=Math.Abs(X-old);
        }
        double slide;
    }
}
