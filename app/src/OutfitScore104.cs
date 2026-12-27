using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // One score drives the desktop, the fitting room and the frame slider.
    // Neutral intervals bookend the performance so looping always lands back
    // in the selected outfit. Decisions here never change the saved outfit.
    internal static class OutfitScore104
    {
        internal static readonly string[] Names={
            "整理衣服","摇匀试剂","敲出代码","鞠躬谢幕","抱竹打盹","草莓转转",
            "牵引月光","失重漂浮","雪花礼仪","追逐细胞","点亮双螺旋","猫爪洗脸",
            "小恐龙踏步","袖里落樱","小熊抱心","拉花点头","行星环游","追踪峰线",
            "像素击掌","抛帽致意","兔耳蹦蹦","甩尾追叶","企鹅摇摆","游龙戏珠",
            "冰晶绽放","骑士敬礼","指南针寻路","面团弹弹","极光谢礼"
        };
        // Step height, shoulder rhythm, head roll, tail range, phase lag
        // and free hand. Deliberately paired with the weight of the costume.
        static readonly double[,] style={
            {1,1,1,1,0,1},{.82,1.12,.77,.8,.24,1},{.72,.68,.64,.8,.47,-1},
            {.72,.85,.66,.71,.51,1},{.84,.73,1.4,.77,.72,-1},{1.06,1.2,1.15,1.33,.3,-1},
            {.8,1,1.15,1.31,.56,1},{.6,.63,.55,.76,.84,-1},{.74,.82,.77,1.35,.34,1},
            {.95,1.2,1.05,1,.38,-1},{.78,.88,.8,1.1,.6,1},{1.11,1.16,1.15,1.46,.21,-1},
            {1.24,1.21,1.21,1.22,.12,1},{.67,.76,.87,1.27,.78,-1},{.92,.87,1.31,.88,.54,1},
            {.84,.82,.74,.86,.71,1},{.52,.6,.64,1.2,.91,1},{.87,.93,.95,1,.4,-1},
            {.89,1.06,1.05,.78,.27,1},{.61,.87,.7,.89,.67,-1},{1.32,1.23,1.22,1.37,.16,1},
            {1.07,1.03,1.12,1.63,.19,-1},{.92,.7,1.54,.58,.42,-1},{1.18,1.21,.94,1.43,.17,1},
            {.65,.74,.82,1.51,.83,-1},{.88,.66,.6,.7,.35,-1},{1.05,1.28,1.14,1.14,.23,1},
            {1.19,1.01,.85,.93,.57,-1},{.68,.9,1.01,1.52,.49,1}
        };
        internal static double Swing(int theme){return style[theme,1];}
        internal static double Lead(int theme){return style[theme,5];}
        internal static double Smooth(double x){x=Desktop.Clamp(x,0,1);return x*x*(3-2*x);}
        static double Pulse(double s,double centre,double half){
            double t=(s-centre)/half;return Math.Abs(t)>=1?0:.5+.5*Math.Cos(Math.PI*t);
        }
        internal static double Show(double s){return Smooth((s-.12)/.15)*Smooth((.91-s)/.16);}
        internal static int Stance(int t,double s)
        {
            if(s<.12 || s>.91)return 0;
            switch(t){
                case 2:case 17:case 18:return 0;
                case 3:return s>.28&&s<.63?2:0;
                case 4:return s>.42&&s<.84?2:0;
                case 11:return s>.57&&s<.77?2:4;
                case 13:return s<.24||s>.79?2:4;
                case 15:return s>.57&&s<.82?2:0;
                case 21:return s>.53&&s<.72?2:0;
                case 22:return 0;
                case 26:return 0;
                case 27:return s>.66&&s<.84?2:4;
                default:return 4;
            }
        }
        internal static void Score(ref Ink102 p,int t,int i,int count)
        {
            double s=(i+(p.move==Move.Dress?.25*p.between103:0))/(count-1),w=2*Math.PI*s,g=Math.Sin(w*.5),a=g*g;
            double hand=style[t,5],lag=style[t,4],roll=style[t,2];
            p.tail*=style[t,3];
            if(p.walk){
                double q=(i+.25*p.between103)*Math.PI/8;
                int cut=Sprites.ClassicCut(t);
                if(!Sprites.FourPaws103(cut)){
                    // Weight transfers just after contact. The head follows
                    // the shoulders, while the free arm leads the tail.
                    double sign=p.left?-1:1,step=q*2-.51;
                    double up=.5-.5*Math.Cos(step),strength=style[t,0];
                    double rollDelay=.24+.29*lag;
                    double forward=Math.Sin(q-.22-.4*lag);
                    double load=cut==2 || cut==7?.77:cut==3?.89:1;
                    p.body=strength*(.53-3.54*up+.13*Math.Sin(2*step));
                    p.breath=.42*strength*up;
                    p.jewel=.68*load*Math.Sin(step-.48)-.55*style[t,1]*Math.Cos(q-.26);
                    p.headX=sign*(.85*forward*style[t,1]+.46*load*Math.Sin(step-rollDelay));
                    p.headY=strength*(.51*Math.Sin(step-rollDelay)-.32*Math.Cos(step));
                    p.tilt=sign*roll*(.61*Math.Sin(step-rollDelay)+.54*forward);
                    p.tail=style[t,3]*(4.4*Math.Sin(q-.67-.66*lag)+.74*Math.Sin(step-.69));
                    return;
                }
                QuadMotion111.Score(ref p,t,i+.25*p.between103);
                return;
            }
            // Secondary motion is expressed in head, ears and tail. Props
            // and hands have a separate track and never clone the figure.
            double sway1=Math.Sin(w-lag)*g,sway2=Math.Sin(2*w-lag)*g;
            switch(p.move){
                case Move.Idle:
                    p.headX+=1.38*hand*roll*sway1;p.tilt+=.85*roll*sway1;
                    p.headY*=.74+.23*style[t,0];p.earL+=.28*Pulse(s,.46+lag*.12,.09);return;
                case Move.Wave:
                    p.tilt+=hand*roll*1.7*sway1;p.headY+=1.6*sway2;
                    p.tail+=style[t,3]*sway2*2.5;return;
                case Move.Land:
                    p.headY+=p.body*.56;p.body=0;return;
                case Move.Sleep:case Move.Wake:case Move.Jump:return;
                case Move.Dress:
                    p.key=new Frame(99,Stance(t,i/47.0));p.special104=i;
                    Performance(ref p,t,s);
                    FollowStance105(ref p,t,i);return;
                case Move.Tongue:
                    p.key=new Frame(7,0);p.special104=i;p.headY+=a*2;p.tilt=2*sway1;break;
                case Move.EarLeft:p.earL=1.25*Pulse(s,.42,.24)+.71*Pulse(s,.77,.14);p.tilt=-2*g;break;
                case Move.EarRight:p.earR=1.25*Pulse(s,.42,.24)+.71*Pulse(s,.77,.14);p.tilt=2*g;break;
                case Move.Sneeze:p.headY+=-5*Pulse(s,.37,.29)+10*Pulse(s,.69,.22);p.earL=p.earR=-a;break;
                case Move.Sneak:case Move.Peek:case Move.Peep:p.headX+=8*sway1;p.headY+=5*a;p.tilt+=5*sway1;break;
                case Move.Tail:case Move.PeekTail:case Move.Wag:case Move.Slow:p.tail+=10*sway2;p.tilt=4*sway1;break;
                case Move.Code:p.headY+=a*5+2*g*Math.Sin(4*w);p.eyeY=a;p.headX=2*sway2;break;
                case Move.Read:case Move.Album:case Move.Letter:case Move.Draw:p.eyeY=a;p.eyeX=sway2;p.headX=4*sway2;p.tilt=1.8*sway2;p.headY+=6*g;break;
                case Move.Wiggle:case Move.Dizzy:case Move.Fake:p.headX+=g*6*Math.Sin(2*w);p.tilt=4.2*sway2;break;
                case Move.Sniff:case Move.Water:case Move.Munch:case Move.Berry:case Move.Rice:case Move.Milk:
                case Move.Fish:case Move.Cream:case Move.Bake:p.headY+=4*g-3.4*g*Math.Cos(3*w);p.tilt=1.7*sway1;break;
                case Move.Pajamas:case Move.Doze:case Move.Plush:p.breath=.75*Math.Sin(w);p.headY+=2.3*sway1;break;
                case Move.Climb:p.headY+=3.3*Math.Sin(2*w)*g;p.tilt=3*sway1;break;
                case Move.Scarf:case Move.Ask:case Move.Think:p.headX=5.1*sway1;p.tilt=hand*5*a;p.earL+=.7*g;break;
                case Move.Cover:case Move.Shy:case Move.Yawn:case Move.Drowsy:p.headY+=6*g;p.tilt=3.6*sway1;break;
                case Move.Wind:p.headX=-4*a;p.earL=p.earR=-.62*g;p.tail-=8*a;p.tuft=1.4*sway2;break;
                case Move.Groom:case Move.Scratch:case Move.Itch:case Move.BackRub:p.tilt+=4*sway2;p.headX+=3*g*Math.Sin(3*w);break;
                case Move.Startle:case Move.Cheer:case Move.Fireworks:p.headY-=6*g;p.earL=p.earR=a;break;
                case Move.Pounce:case Move.Fetch:p.headX+=4*sway1;p.headY-=5*g;break;
            }
            p.tilt+=roll*.84*hand*sway1;p.headX+=hand*sway1;
            p.jewel+=sway2*.73;
        }
        // Interpolate the measured eye bridge and head angle across pose
        // boundaries. Keep one intact drawing at a time, including the paws.
        static void FollowStance105(ref Ink102 p,int t,int i)
        {
            int row=98+Sprites.ClassicCut(t);
            var here=TouchMap102.Fit(new Frame(row,p.key.Column));
            double dx=0,dy=0,turn=0,fraction=.25*p.between103;
            for(int j=-3;j<=4;j++){
                int col=Stance(t,(i+j)/47.0);
                if(col==p.key.Column)continue;
                var other=TouchMap102.Fit(new Frame(row,col));
                double w=(4-Math.Abs(j-fraction))/16.0;
                dx+=(other.x-here.x)*w;dy+=(other.y-here.y)*w;
                turn+=(other.angle-here.angle)*w;
            }
            p.headX+=dx;p.headY+=dy;p.tilt+=turn*.66;
            // Rock back almost imperceptibly before reaching and settle
            // into the coat after the prop has been put down.
            double s=(i+fraction)/47.0;
            p.headY+=2.4*Pulse(s,.078,.078)+1.65*Pulse(s,.92,.08);
        }
        static void Performance(ref Ink102 p,int t,double s){
            double k=Show(s),q=s*Math.PI*2,x=k*Math.Sin(q),z=k*Math.Sin(2*q),b=k*Math.Cos(3*q);
            double nod=Pulse(s,.48,.31),hop=Pulse(s,.36,.12)+.76*Pulse(s,.64,.12);
            p.headY=0;p.tilt=0;p.tail+=style[t,3]*z*3;
            switch(t){
                case 1:p.headX=-3*z;p.tilt=2*z;p.headY=2*b;p.eyeX=-k;break;
                case 2:p.headY=4*k+1.9*k*Math.Sin(6*q);p.eyeY=k;p.headX=3*z;break;
                case 3:p.headY=12*nod;p.tilt=3*x;p.earR=-nod;p.tail=-5*nod;break;
                case 4:p.headX=4*nod;p.tilt=6*nod;p.headY=6*k-2*b;break;
                case 5:p.headX=6*z;p.tilt=5*z;p.tail=-8*x;p.eyeX=z;break;
                case 6:p.headY=-5*nod;p.tilt=4*x;p.eyeX=k;p.eyeY=-nod;break;
                case 7:p.body=-10*nod;p.tilt=-5*x;p.tail+=6*x;break;
                case 8:p.headY=7*Pulse(s,.72,.17);p.tilt=3*z;p.eyeX=-x;break;
                case 9:p.headX=-7*x;p.headY=-4*z;p.tilt=3*z;p.eyeX=-x;break;
                case 10:p.headY=3*z;p.tilt=-3*x;p.tail=-6*z;break;
                case 11:p.tilt=-6*nod;p.headX=-4*k;p.headY=4*z;p.earL=b*k;break;
                case 12:p.body=-3*hop;p.headY=3.5*b;p.tilt=4*z;p.tail=10*x;break;
                case 13:p.headX=-5*x;p.tilt=5*x;p.headY=2*k;p.tail+=4*z;break;
                case 14:p.headY=5*nod;p.headX=4*z;p.tilt=-3*z;break;
                case 15:p.headY=5*k+3.2*z;p.tilt=3*nod;p.eyeY=k;break;
                case 16:p.body=-6*k;p.headX=5*k*Math.Cos(q);p.tilt=3*z;p.eyeX=x;break;
                case 17:p.headX=-5*x;p.headY=5*k-3*z;p.tilt=-2*x;p.eyeY=k;break;
                case 18:p.headX=6*Pulse(s,.56,.23);p.tilt=-4*k;p.headY=-5*hop;p.earR=k;break;
                case 19:p.hat=Pulse(s,.52,.29);p.headY=4*Pulse(s,.19,.11)-5*nod+3*Pulse(s,.83,.09);p.eyeY=-nod;break;
                case 20:p.body=-10*hop;p.earL=p.earR=hop;p.tilt=3*x;p.tail=-6*b;break;
                case 21:p.tail=12*z;p.tilt=5*nod;p.headX=5*nod;break;
                case 22:p.headX=7*z;p.tilt=6*z;p.headY=-3*Math.Abs(z);p.tail=-6*z;break;
                case 23:p.headX=5*x;p.eyeX=x;p.headY=-5*z;p.earR=k;break;
                case 24:p.headY=-6*nod;p.tilt=3*nod;p.tail=-8*x;break;
                case 25:p.headY=8*nod;p.tilt=-4*k;p.earL=-k;break;
                case 26:p.headX=7*z;p.tilt=3*z;p.eyeX=z;p.headY=3*k;break;
                case 27:p.headY=4*b;p.tilt=3*x;p.body=-2*hop;break;
                case 28:p.headY=8*Pulse(s,.70,.18);p.headX=4*x;p.tilt=4*x;p.tail=7*z;break;
            }
        }
    }
    internal sealed partial class Sprites{
        internal sealed partial class ClassicFit{
            internal Point Palm104(bool left){
                var seam=cuffs102[cut];double a=left?seam.lx:seam.rx,b=left?seam.ly:seam.ry;
                double r=(left?leftPaw:rightPaw)*Math.PI/180;
                int j=left?0:2;double u=pads103[cut,j]-a,v=pads103[cut,j+1]-b;
                return new Point(a+u*Math.Cos(r)-v*Math.Sin(r),b+u*Math.Sin(r)+v*Math.Cos(r));
            }
            internal void Style104(int t,Frame f,double phase){
                if(cut==0 || t==0 || sleep)return;
                double amp=OutfitScore104.Swing(t),q=phase*Math.PI/8;
                if(f.Row==3 && pose==4){
                    if(OutfitScore104.Lead(t)<0){
                        double old=leftPaw;leftPaw=-rightPaw;rightPaw=-old;
                    }
                    leftPaw*=amp;rightPaw*=amp;
                }
                if(f.Row==99 && pose==4){
                    double s=phase*3/47,k=OutfitScore104.Show(s),u=Math.Sin(2*q),v=Math.Cos(q),w=Math.Sin(3*q);
                    double l=0,r=0;
                    switch(t){
                        case 1:l=12*w;r=5*v;break;
                        case 5:l=6+7*u;r=-4-8*v;break;
                        case 6:l=4*u;r=-13*Math.Sin(q*.5);break;
                        case 7:l=4+6*v;r=-4+6*v;break;
                        case 8:l=12*Math.Sin(q*.5);r=2*u;break;
                        case 9:l=8*v;r=10*v;break;
                        case 10:l=7*u+4;r=-7*u-4;break;
                        case 11:l=14*Math.Abs(w);r=-7*Math.Abs(u);break;
                        case 12:l=6+7*u;r=-6+7*u;break;
                        case 13:l=6+8*v;r=-6+8*v;break;
                        case 14:l=-10*Math.Abs(u);r=-l;break;
                        case 16:l=6+6*u;r=-6-6*v;break;
                        case 19:l=13*Math.Abs(v);r=-l;break;
                        case 20:l=8*Math.Abs(w);r=-l;break;
                        case 23:l=7+7*w;r=-6-7*u;break;
                        case 24:l=12*u;r=-12*u;break;
                        case 25:l=-3;r=-15;break;
                        case 27:l=7+6*w;r=-l;break;
                        case 28:l=9*u+3;r=-9*v-3;break;
                    }
                    leftPaw=l*k-8*(1-k);rightPaw=r*k+8*(1-k);
                }
                double low=cut==2 || cut==5 || cut==7?-1.6:-16;
                leftPaw=Desktop.Clamp(leftPaw,low,16);rightPaw=Desktop.Clamp(rightPaw,-16,-low);
                if(f.Row==99 && pose==4){
                    // Let the elbows lead. Short sleeves on the tablet,
                    // strawberry and helmet paintings have less clearance.
                    double i=phase*3;
                    double start=t==13?12:6,end=t==13?37:t==27?31:42;
                    if(t==11){if(i<27)end=26;else start=37;}
                    double open=OutfitScore104.Smooth((i-start)/4)*OutfitScore104.Smooth((end-i)/4);
                    double fold=cut==5?12:cut==7?17:cut==3?35:cut==8?31:43;
                    leftPaw=leftPaw*open-fold*(1-open);
                    rightPaw=rightPaw*open+fold*.96*(1-open);
                }
                scarf*=.74+.25*amp;drop*=.80+.18*amp;
            }
        }
    }
}
