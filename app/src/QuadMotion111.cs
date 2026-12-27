using System;
namespace Xiaobing
{
    // Angles and distances are sampled in the same 16 beats as the feet.
    // Near and far contacts are eight beats apart, hips lead shoulders by four.
    internal static class QuadMotion111
    {
        internal static void Score(ref Ink102 p,int theme,double beat)
        {
            double lift,lag,nod,tail;
            switch(theme){
                case 5:  lift=1.23;lag=.22;nod=1.04;tail=4.25;break;
                case 6:  lift=.97;lag=.43;nod=.82;tail=3.71;break;
                case 8:  lift=.90;lag=.35;nod=.67;tail=3.45;break;
                case 13: lift=.81;lag=.51;nod=.57;tail=3.28;break;
                case 15: lift=1.04;lag=.31;nod=.74;tail=2.92;break;
                case 24: lift=.89;lag=.57;nod=.64;tail=3.88;break;
                case 25: lift=.79;lag=.46;nod=.51;tail=2.64;break;
                default: lift=1.02;lag=.39;nod=.78;tail=4.04;break;
            }
            double dir=p.left?-1:1,q=beat*Math.PI/8;
            double contact=(beat-.6)*Math.PI/4, transfer=Math.Cos(contact);
            // Let each end sink into support while the opposite leg swings.
            // The centre moves much less than either end of the spine.
            p.body=lift*(.38*Math.Cos(2*contact-.25)-.37);
            p.hip111=lift*1.45*transfer;
            p.shoulder111=-lift*1.67*transfer;
            p.headY=nod*(.68*transfer-.88*Math.Cos(contact-lag));
            p.headX=dir*nod*(.81*Math.Sin(contact-lag)+.49*Math.Sin(q-lag));
            p.tilt=dir*nod*(.59*Math.Sin(contact-lag)+.48*Math.Sin(q-.45));
            p.jewel=.46*lift*Math.Sin(contact-.45-lag);
            p.breath=.15*(1-Math.Cos(contact));
            p.tail=tail*(Math.Sin(q-.73-lag)+.15*Math.Sin(contact-.71));
        }
        internal static void Settle(ref Ink102 p,int suit,double pull){
            var step=new Ink102{left=p.key.Row==88 && p.key.Column<2};
            Score(ref step,suit,((p.stance110-1)&63)*.25);
            double w=1-pull;
            p.hip111=step.hip111*w;p.shoulder111=step.shoulder111*w;
            p.body=step.body*w;p.headY+=step.headY*w;
            p.tilt+=step.tilt*w;p.headX+=step.headX*w;
            p.breath+=step.breath*w;p.jewel+=step.jewel*w;
            p.tail=step.tail*w+pull*p.tail;
        }
    }
}
