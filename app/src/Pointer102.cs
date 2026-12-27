using System;
using System.Windows;

namespace Xiaobing
{
    internal enum Spot102 { None,Forehead,EarTipL,EarTipR,EarBaseL,EarBaseR,Nose,
        CheekL,CheekR,Chin,Front,Hind,Belly,Tail,Scarf,Back,Chest,PullAgain,Expedition,Caramel,Lenses,Cap,Tassel }

    // Native drawing coordinates after inverse WPF transforms. Distinguish the
    // scarf and paw pads without changing the old API for direct action calls.
    internal static class TouchMap102
    {
        static readonly Sprites.ClassicFit[,] anchors=new Sprites.ClassicFit[107,8];
        internal static Sprites.ClassicFit Fit(Frame f)
        {
            return anchors[f.Row,f.Column]??(anchors[f.Row,f.Column]=new Sprites.ClassicFit(f));
        }
        internal static Spot102 At(Frame shown,Frame pose,int theme,double x,double y,int phase=-1,int between=0,int stance=0)
        {
            bool left=shown.Row==2 || shown.Row==88 && shown.Column<2;
            var fit=Fit(pose);
            double eye=theme>0 && left?Sprites.W-fit.x:fit.x;
            double ratio=fit.scale;
            double a=(x-eye)/ratio,b=(y-fit.y)/ratio;
            bool side=fit.side;
            if(theme>0 && fit.pose==4 && fit.cut>0){
                if(y>=181 && x>=63 && x<132)return Spot102.Hind;
                if(y>=85 && y<=161 && Math.Abs(x-96)>=21){
                    var arms=phase<0?fit:new Sprites.ClassicFit(pose).Motion102(shown,phase,0);
                    if(phase>=0)arms.Style104(theme,shown,phase);
                    if(arms.Pad103(x,y))return Spot102.Front;
                }
            }
            if(theme>0 && fit.pose==1 && fit.cut>0){
                double u=left?Sprites.W-x:x;
                bool four=Sprites.FourPaws103(fit.cut);
                if(four && phase>=0 && y>=168 && u>=45 && u<=166){
                    if(stance>0){phase=((stance-1)&63)/4;between=(stance-1)&3;}
                    double best=1;Spot102 pad=Spot102.None;
                    for(int leg=0;leg<4;leg++){
                        var paw=Sprites.Foot111(theme,phase,between,leg<2,(leg&1)!=0,stance>0?(stance-1)>>6:0);
                        double dx=(u-paw.X)/12,dy=(y-paw.Y)/9,dist=dx*dx+dy*dy;
                        if(dist<best){best=dist;pad=(leg&1)!=0?Spot102.Hind:Spot102.Front;}
                    }
                    if(pad!=Spot102.None)return pad;
                }
                if(!four && fit.SidePad105(theme,phase,u,y))return Spot102.Front;
                if(y>=180 && u>=54 && u<=159)
                    return four && u>104?Spot102.Front:Spot102.Hind;
                if(!four && u>137 && y>=143 && y<180)return Spot102.Front;
            }
            // A profile's tail and back move across the centre on reversal.
            if(side && (left?x>118:x<74) && y>=99)
                return y>=136 || (left?x>145:x<47)?Spot102.Tail:Spot102.Back;
            if(!side && y>=111 && x>=138 && a>43)return Spot102.Tail;
            if(b< -28 && Math.Abs(a)>23 && y<89)
            {
                bool tip=b<=-46;
                return a<0?(tip?Spot102.EarTipL:Spot102.EarBaseL):(tip?Spot102.EarTipR:Spot102.EarBaseR);
            }
            if(Math.Abs(a)<=14 && b>=4 && b<24 && y<150)return Spot102.Nose;
            if(Math.Abs(a)<=23 && b>=24 && b<=41 && y<153)return Spot102.Chin;
            if(Math.Abs(a)>14 && Math.Abs(a)<70 && b>=2 && b<34 && y<143)
                return a<0?Spot102.CheekL:Spot102.CheekR;
            if(b<35 && Math.Abs(a)<73 && y<131)return Spot102.Forehead;
            double centre=theme>0 && left?Sprites.W-fit.cx:fit.cx;
            double width=Math.Abs(x-centre);
            if(y>=(theme==0?180:177) && width<=32)return Spot102.Front;
            if(side && y>165 && width>37)return Spot102.Hind;
            if(y>=174 && width>32 && width<=53)return Spot102.Hind;
            if((y>=154 && y<180 || b>=63 && y<177) && width<32)return Spot102.Belly;
            if(y>=155 && y<180 && width>=32 && width<=50)return Spot102.Front;
            if(!fit.hideNeck && Math.Abs(y-fit.cy)<=12 && width<34)return Spot102.Scarf;
            if(y>111 && y<174 && (side || width>32))return Spot102.Back;
            return Spot102.Chest;
        }
        internal static Move Action(Spot102 s)
        {
            switch(s){
                case Spot102.Forehead:return Move.Rub;
                case Spot102.Nose:return Move.Sniff;
                case Spot102.Chin:return Move.Chin;
                case Spot102.EarBaseL:case Spot102.EarTipL:return Move.EarLeft;
                case Spot102.EarBaseR:case Spot102.EarTipR:return Move.EarRight;
                case Spot102.CheekL:case Spot102.CheekR:return Move.Cheek;
                case Spot102.Front:case Spot102.Hind:return Move.Hold;
                case Spot102.Belly:return Move.Belly;
                case Spot102.Tail:return Move.Tail;
                case Spot102.Back:return Move.BackRub;
                case Spot102.PullAgain:return Move.Scarf;
                case Spot102.Expedition:case Spot102.Caramel:case Spot102.Lenses:
                case Spot102.Cap:case Spot102.Tassel:return Move.Expect;
                default:return Move.Wave;
            }
        }
    }

    // No cursor trace is saved. Keep only the current contact, filtered motion
    // and short counters. Distance and time thresholds are invariant to DPI.
    internal sealed partial class Pointer102
    {
        internal double EarLeft,EarRight,HatLift,TailLag,LookX,LookY,Close,Fluff,Run;
        internal double Lean,Shift,Lift,Roll;
        internal Spot102 Hit;
        internal long DownAt,ShownAt,Until;
        internal int Egg=-1;
        internal bool Down {get{return Hit!=Spot102.None;}}
        internal bool Fast {get{return quickUntil>sampleAt;}}
        internal double Reach {get{return reach;}}
        internal long Age(long t){return Math.Max(0,t-ShownAt);}
        internal int Visible(long t){return t<Until?Egg:-1;}
        long lastStroke,lastTurn,quickUntil,heldAt=-1,sampleAt=-1,releaseAt=-5000,leadAt=-1;
        long firstPull=-5000,lastJump=-6000,lastPoint=-1,seekAt=-5000,overAt=-1,lookWait=-1;
        long nextOffer,nextPaw,workAt=-1,hoverUntil,stillAt=-1,lastMove=-5000,earAt=-5000;
        long pullAt=-5000,noseAt=-1,nextSniff;
        double u,v,extreme,dragSpeed,reach,rush,earSign,direction,runTarget;
        double radius,sourceX,sourceY,leanX,leanY,lingerX,lingerY;
        int turns,pulls,jumpSuit,earCount;
        long lastEar=-5000;
        int earSide;
        Point prior,parked,handPrior1053,lookAnchor1053;
        bool pulled,triggered,failedHold;
        readonly long[] cooldown=new long[12];
        static double Limit(double value){return Desktop.Clamp(value,-1,1);}
        static double Unit(double value){return Desktop.Clamp(value,0,1);}
        static double Ease(double a,double b,double dt,double rate)
        {
            return Math.Abs(a-b)<.0005?b:b+(a-b)*Math.Exp(-dt/rate);
        }
        internal bool RepeatPull(long t){return pulls>0 && t-pullAt<1470 && t-firstPull<4200;}
        internal void Interrupt()
        {
            Until=quickUntil=0;Egg=-1;HatLift=Roll=0;Accent110=Spot102.None;
        }
        internal void Start(Spot102 point,long now)
        {
            if(point==Spot102.PullAgain)point=Spot102.Scarf;
            Interrupt();
            Hit=point;DownAt=lastStroke=lastTurn=now;ResetHover();
            u=v=reach=direction=extreme=dragSpeed=0;
            triggered=failedHold=pulled=false;turns=0;leadAt=-1;
            if(point==Spot102.EarTipL || point==Spot102.EarTipR ||
               point==Spot102.EarBaseL || point==Spot102.EarBaseR)
            {
                earAt=now;earSign=point==Spot102.EarTipL || point==Spot102.EarBaseL?-1:1;
                int sign=(int)earSign;
                earCount=now-lastEar<2200 && earSide!=sign?earCount+1:1;
                lastEar=now;earSide=sign;
            }
            else earCount=0;
            if(point!=Spot102.Scarf)pulls=0;
        }
        internal bool Ears(){
            if(earCount<4)return false;
            earCount=0;return true;
        }
        internal bool Jump(int suit,long now){
            bool ok=(suit==19 || suit==3) && suit==jumpSuit && now-lastJump<=3200;
            jumpSuit=ok?0:suit;lastJump=now;return ok;
        }
        internal bool BeginEffect(int id,long now)
        {
            if(id<0 || id>=12 || now<cooldown[id])return false;
            Egg=id;ShownAt=now;Until=now+Duration[id];
            cooldown[id]=Until+(id==0?6000:id==5?3000:250);
            return true;
        }
        internal static readonly int[] Duration={1560,1610,2700,1970,1830,1600,1950,1040,1720,1900,2150,1770};
        internal int Travel(double x,double y,long t,int theme,double axisDips=double.MaxValue)
        {
            if(!Down)return -1;
            double dx=x-u,dy=y-v,d=Math.Sqrt(dx*dx+dy*dy);
            u=x;v=y;
            double excursion=Math.Sqrt(x*x+y*y);
            // Small pets turn a few screen DIPs into a large sprite-space
            // distance. Keep the entire click tolerance usable at 40% too.
            if(IsPin110 && axisDips<4)excursion=Math.Min(6,excursion);
            if(Hit==Spot102.Scarf && axisDips<3)excursion=Math.Min(4,excursion);
            reach=Math.Max(reach,excursion);
            if(excursion>20)failedHold=true;
            dragSpeed=dragSpeed*Math.Exp(-Math.Max(0,t-lastStroke)/125.0)+Math.Min(60,d)/125.0;
            lastStroke=t;
            if(triggered)return -1;
            if(Hit==Spot102.Scarf)
            {
                if(excursion>=5 && excursion<19)pulled=true;
                return -1;
            }
            if(Hit!=Spot102.Forehead && Hit!=Spot102.Nose)return -1;
            double value=Hit==Spot102.Nose?x+.63*y:x+.24*y;
            if(t-lastTurn>400){turns=0;direction=0;extreme=value;lastTurn=t;}
            double delta=value-extreme;
            double threshold=Hit==Spot102.Nose?5:15;
            if(direction==0 && Math.Abs(delta)>=threshold)
            {direction=Math.Sign(delta);extreme=value;lastTurn=t;}
            else if(direction!=0 && delta*direction>0)extreme=value;
            else if(direction!=0 && -delta*direction>=threshold)
            {
                direction=-direction;turns++;extreme=value;lastTurn=t;
                if(Hit==Spot102.Forehead && turns>=3 && dragSpeed>.39){
                    triggered=true;quickUntil=t+1230;return 1;
                }
                if(Hit==Spot102.Nose && theme==1 && turns>=1 && reach<=32){triggered=true;return 8;}
            }
            return -1;
        }
        internal void Drag(double delta,long t)
        {
            rush=Limit(rush+delta/34);lastMove=t;
        }
        internal void Lead(double distance,long elapsed,long t)
        {
            if(leadAt<0)leadAt=t;
            runTarget=Ease(runTarget,Unit((distance-65)/155),elapsed,110);
            Run=runTarget;
        }
        internal void RestLead1053(){runTarget=Run=0;}
        internal int Hold(long t,int theme,bool dragging)
        {
            if(triggered || dragging || !Down)return -1;
            if(Hit==Spot102.Chin && !failedHold && t-DownAt>=2600){triggered=true;return 2;}
            if(Hit==Spot102.Belly && theme==4 && t-DownAt>=480){triggered=true;return 6;}
            return -1;
        }
        internal int Release(long t,int theme,bool leading,bool dragging,bool night)
        {
            int found=-1;
            long time=t-DownAt;
            if(Down && !dragging && !triggered){
                if(Hit==Spot102.Scarf && pulled && !failedHold && time<=850){
                    pullAt=t;
                    if(pulls==0 || t-firstPull>4200){pulls=0;firstPull=t;}
                    if(++pulls>=3){pulls=0;found=4;}
                }else if(Hit==Spot102.Nose && night && reach<=5 && time<=520)found=11;
                else if(Hit==Spot102.Belly && theme==4)found=6;
                else if(leading && leadAt>=0 && t-leadAt>=5000)found=10;
            }
            if(Down){releaseAt=t;lingerX=Shift;lingerY=Lift;}
            runTarget=Run=0;Hit=Spot102.None;leadAt=-1;
            return found;
        }
        internal int Work(bool enabled,long t)
        {
            if(!enabled){workAt=-1;return -1;}
            if(workAt<0)workAt=t+3200;
            if(t<workAt)return -1;
            workAt=t+59000+t%37000;return 9;
        }
        internal void ResetHover()
        {
            lastPoint=heldAt=overAt=stillAt=lookWait=noseAt=-1;
            hoverUntil=0;seekAt=-5000;sourceX=sourceY=0;pace110=new Vector();
        }
        internal Move Watch(double x,double y,Spot102 spot,long t,bool quiet,out int found,Point? localHand=null)
        {
            found=-1;
            Point here=new Point(x,y);
            Point hand=localHand??here;
            double r=Math.Sqrt(x*x+y*y);
            long elapsed=t-lastPoint;
            if(lastPoint<0 || elapsed<0 || elapsed>270){ResetHover();prior=here;handPrior1053=hand;radius=r;}
            // The eye position moves with breathing and head turns. Measure
            // intent in the unanimated window, and aim in the displayed pose.
            double speed=(hand-handPrior1053).Length/Math.Max(8,elapsed);
            bool swift=speed>1.18 && (radius<172 || r<172);
            if(swift){earSign=0;earAt=t;hoverUntil=t+480;}
            if(radius<164 && r>306 && speed>1.40 && t-seekAt>3900)seekAt=t;
            if(r<=245 && t-seekAt<1200)seekAt=-5000;
            if(r<450 && (lastPoint<0 || radius>=450 || (hand-lookAnchor1053).LengthSquared>=2.25))
            {
                lookAnchor1053=hand;
                if(lookWait<0 || radius>=450)lookWait=t+(swift?15:49);
                hoverUntil=t+3550;
            }
            Pursue110(hand==handPrior1053?new Vector():here-prior,elapsed,r,swift);
            prior=here;handPrior1053=hand;lastPoint=t;radius=r;
            if(r<450 && t>=lookWait && t<hoverUntil){
                sourceX=Limit((x+pace110.X)/Math.Max(82,r));
                sourceY=Limit((y+pace110.Y)/Math.Max(82,r));
            }else sourceX=sourceY=0;
            if(quiet || r>=159 || speed>.34){
                heldAt=overAt=stillAt=noseAt=-1;return Move.Idle;
            }
            // A slow sweep is not a dwell. Require the whole wait to stay
            // near its initial point, rather than just checking each frame.
            if(stillAt<0 || (hand-parked).LengthSquared>64){
                stillAt=t;parked=hand;heldAt=overAt=noseAt=-1;
            }
            if(spot==Spot102.Nose){
                if(noseAt<0)noseAt=t;
                if(t-noseAt>=400 && t>=nextSniff){nextSniff=t+6200;return Move.Sniff;}
            }else noseAt=-1;
            if(spot==Spot102.Front){
                if(heldAt<0)heldAt=t;
                if(t-heldAt>=580 && t>=nextPaw){
                    nextPaw=t+11000;nextOffer=t+9000;found=0;heldAt=-1;return Move.Paw;
                }
            }else heldAt=-1;
            if(spot==Spot102.Forehead && y<=-31){
                if(overAt<0)overAt=t;
                if(t-overAt>=460 && t>=nextOffer){nextOffer=t+12000;return Move.Nuzzle;}
            }else overAt=-1;
            if(t>=nextOffer && t-stillAt>=4100){nextOffer=t+23000;return Move.Offer;}
            return Move.Idle;
        }
        internal void Update(long t,bool enabled,bool dragging,bool leading)
        {
            double dt=sampleAt<0?16:Desktop.Clamp(t-sampleAt,0,100);sampleAt=t;
            EarLeft=EarRight=HatLift=Roll=0;
            if(!enabled){
                Close=LookX=LookY=Lean=Shift=Lift=Fluff=TailLag=leanX=leanY=0;
                ResetHover();return;
            }
            int id=Visible(t);
            long age=Age(t);
            double seconds=(t-DownAt)*.001;
            double left=0,right=0,squeeze=0,fuzz=0,angle=0,x=0,y=0;
            double gazeX=sourceX,gazeY=sourceY;
            if(t-seekAt<1010){
                double phase=(t-seekAt)/1010.0;
                gazeX=Math.Sin(phase*7.1)*.94;gazeY=-Math.Sin(phase*Math.PI)*.35;
            }
            if(t-earAt<550){
                double f=Unit((t-earAt)/550.0);
                double pulse=Math.Sin(f*Math.PI)*(.63+.37*Math.Cos(f*16));
                if(earSign<=0)left=pulse;if(earSign>=0)right=pulse;
            }
            if(Down && !dragging && !leading){
                gazeX=Limit(u/38);gazeY=Limit(v/36);
                switch(Hit){
                    case Spot102.Forehead:
                        double pace=dragSpeed*Math.Exp(-Math.Max(0,t-lastStroke)/150.0);
                        squeeze=Unit((seconds-.15)/.95);
                        x=4.5*gazeX;y=-2.5*squeeze+gazeY;
                        angle=gazeX*3.25;fuzz=Unit((pace-.21)*2.1);break;
                    case Spot102.EarBaseL:case Spot102.EarBaseR:
                        double stroke=Unit(dragSpeed*Math.Exp(-Math.Max(0,t-lastStroke)/155.0)*1.6);
                        double flick=(.22+.52*stroke)*Math.Sin(18*seconds+v*.11);
                        if(earSign<0)left+=flick;else right+=flick;
                        angle=earSign*(4.2+stroke)+gazeX*1.1;x=earSign*3;
                        squeeze=.66+.23*stroke;break;
                    case Spot102.CheekL:case Spot102.CheekR:
                        x=4*Limit(u/21);angle=2.2*gazeX+(Hit==Spot102.CheekL?-1.7:1.7);
                        squeeze=.52;break;
                    case Spot102.Chin:squeeze=Unit(seconds*2.1);y=-5*squeeze;angle=-2;break;
                    case Spot102.Lenses:gazeY=-.32;angle=gazeX*1.7;break;
                    case Spot102.Cap:case Spot102.Tassel:gazeY=-.74;y=-1.8*Unit(seconds*6);break;
                    case Spot102.Expedition:case Spot102.Caramel:gazeY=.69;gazeX=AccentOrigin110.X<96?-.63:.63;break;
                    case Spot102.Nose:y=-1.1*Math.Sin(15*seconds);break;
                    case Spot102.Scarf:x=Limit(u/12)*3.5;y=Limit(v/12)*3.5;angle=x*.75;break;
                    case Spot102.Hind:y=-Math.Sin(Math.PI*Unit(seconds*2.7))*4;break;
                    case Spot102.Tail:gazeX=.93;angle=3.2;break;
                }
            }else if(dragging){
                gazeY=-.88;y=-4*Math.Exp(-seconds*4);angle=-rush*1.8;
            }else if(!Down && t-releaseAt<315){
                double r=Math.Sin(Math.PI*Unit((t-releaseAt)/315.0))*.23;
                x=-lingerX*r;y=-lingerY*r;
            }
            if(id==1 || Fast){
                double q=id==1?Unit((1510-age)/460.0):.4;
                fuzz=Math.Max(q,fuzz);angle+=Math.Sin(age*.039)*6.3*q;
                y-=Math.Abs(Math.Sin(age*.019))*3*q;left=right=q*.62;
            }else if(id==3){
                double q=age/228.0;
                bool side=(((int)q&1)==0)==(earSign<0);
                double pulse=Math.Sin((q%1)*Math.PI);
                left=side?pulse:0;right=side?0:pulse;angle=(side?-1:1)*pulse*3.7;
            }else if(id==6){
                double p=Unit((age-260)/1190.0);
                Roll=p>=1?0:360*p*p*(3-2*p);
                y-=12*Math.Sin(Math.PI*p);x+=6*Math.Sin(2*Math.PI*p);squeeze=.9;
            }else if(id==7){
                double q=Unit((age-105)/740.0);HatLift=4*q*(1-q);
            }else if(id==9)y-=Math.Abs(Math.Sin(Math.PI*Unit((age-180)/850.0)*2))*2.5;
            else if(id==11){
                double p=Math.Sin(Unit(age/1460.0)*Math.PI);
                x+=p*3;y-=p*3.6;squeeze=Unit(p*1.7);
            }
            if(!Down && !dragging && !leading && id<0)
                React110(t,ref gazeX,ref gazeY,ref angle,ref left,ref right,ref squeeze,ref y);
            EarLeft=left;EarRight=right;
            rush*=Math.Exp(-Math.Max(0,Math.Min(t-lastMove,dt))/178.0);
            TailLag=Ease(TailLag,-rush,dt,104);
            LookX=Ease(LookX,gazeX,dt,38);LookY=Ease(LookY,gazeY,dt,38);
            leanX=Ease(leanX,LookX,dt,182);leanY=Ease(leanY,LookY,dt,182);
            Shift=Ease(Shift,x+1.7*leanX,dt,68);Lift=Ease(Lift,y+1.3*leanY,dt,72);
            Lean=Ease(Lean,angle+1.8*leanX,dt,id==1?21:88);
            Close=Ease(Close,squeeze,dt,Down?92:195);
            Fluff=Ease(Fluff,fuzz,dt,fuzz>Fluff?50:220);
        }
    }
}
