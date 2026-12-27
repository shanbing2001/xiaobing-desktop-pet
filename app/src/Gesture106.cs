using System;

namespace Xiaobing
{
    // Acting on the existing local joints. The clip owns the drawings, time
    // and contacts. All cues are absolute samples, so scrubbing, time scaling
    // and a skipped repaint cannot accumulate momentum or change the diary.
    internal static class Gesture106
    {
        const double Turn=2*Math.PI;
        static double Ease(double u){
            return u<=0?0:u>=1?1:u*u*u*(10+u*(6*u-15));
        }
        // Compact bell with zero speed and acceleration at each end.
        static double Beat(double t,double centre,double halfWidth){
            double u=(t-centre)/halfWidth;
            if(u<=-1 || u>=1)return 0;
            double z=1-u*u;
            return z*z*z;
        }
        static double Hold(double t,double start,double lift,double rest,double end){
            return Ease((t-start)/(lift-start))*Ease((end-t)/(end-rest));
        }
        static double Sway(double t,double cycles,double delay){
            return Math.Sin(Turn*cycles*(t-delay));
        }

        // x,y and tail are local pixels; roll is in degrees. Never offset the
        // root, shift a foot, pick a new cel or replace the pointer's blink.
        struct Cue
        {
            internal double x,y,roll,tail,reach,left,right,tuft,chest,lookX,lookY,doze,tip;
            internal void TurnTo(double v){
                x+=3.6*v;roll+=2.2*v;lookX+=.58*v;
                left+=.13*v;right-=.13*v;
            }
            internal void Nod(double v){
                y+=3.3*v;chest-=.16*v;lookY+=.4*v;
            }
            internal void Lift(double v){
                reach-=6.1*v;chest+=.16*v;
            }
            internal void Prick(double v){left-=.54*v;right-=.47*v;}
            internal void Drowse(double v){
                y+=1.16*v;doze+=1.28*v;tip-=1.06*v;chest-=.21*v;
            }
        }

        // A bite has a separate lift of the paws, a nose dip, a swallow and
        // a small release. Offsets are in fractions of this particular bite.
        static void Bite(ref Cue c,double t,double at,double half,double size){
            double scoop=Beat(t,at-half*.46,half*1.12)*size;
            double chew=Beat(t,at,half)*size;
            double gulp=Beat(t,at+half*.54,half*.76)*size;
            c.Lift(.5*scoop);c.Nod(chew-.41*gulp);
            c.roll+=.62*scoop-.49*gulp;
            c.left+=.23*gulp;c.right+=.14*chew;
            c.tail+=1.18*(gulp-.47*scoop);
        }
        // Lean into a gift, present it then let the weight come back. The
        // fingers and prop stay on the same source cel.
        static void Offer(ref Cue c,double t,double at,double side){
            double ready=Beat(t,at-.17,.18);
            double up=Hold(t,at-.13,at+.07,.75,.99);
            double settle=Beat(t,at+.22,.25);
            c.Nod(.68*ready-.56*up+.36*settle);
            c.Lift(up-.45*ready);
            c.TurnTo(side*(.44*settle-.23*ready));
            c.Prick(.7*Beat(t,at+.02,.22));
            c.tail+=side*(1.24*ready-2.1*settle);
        }
        static void Huddle(ref Cue c,double t,double at,double side){
            double wrap=Hold(t,at-.25,at,.73,1);
            double nest=Beat(t,at+.11,.23)+.44*Beat(t,.8,.17);
            c.Nod(.83*wrap+.3*nest);
            c.roll+=side*(2.15*wrap+.83*nest);
            c.x+=side*1.71*nest;
            c.left+=.29*wrap;c.right+=.36*wrap;
            c.Lift(.72*wrap-.22*nest);
            c.tail-=1.94*Beat(t,at+.08,.36);
        }
        // In a quiet pose the body takes the breath before the tip of the tail.
        static void Rest(ref Cue c,double t,double at,double cycles){
            double ease=Ease(t/at);
            double breath=Sway(t,cycles,at*.44);
            c.Drowse(-ease*breath);
            c.tip+=.86*ease*Sway(t,cycles,at*.44+.066);
            c.roll-=.71*ease;c.right+=.26*Beat(t,at+.19,.12);
        }

        internal static void Accent(ref Ink102 p,Move m,double t,int theme)
        {
            // Leave the analytic flight, support foot, turn, sleep fold and
            // individually choreographed costumes to their dedicated clocks.
            if(!(t>0 && t<1) || p.walk)return;
            var c=new Cue();
            double a,b,d;
            // OutfitScore104 already supplies primary movement in some cels.
            // In those poses leave headroom for the hood and carried item.
            double weight=1;
            switch(m){
                case Move.Idle: case Move.Jump: case Move.Land: case Move.Left:
                case Move.Right: case Move.Stride: case Move.Rise: case Move.Pivot:
                case Move.Brake: case Move.Sleep: case Move.Wake:
                    return;

                // Attention and touch. The two ears do not move in lockstep.
                case Move.Wave:
                    a=Beat(t,.31,.19)+.84*Beat(t,.69,.18);
                    c.y=-1.19*a+.71*Beat(t,.53,.15);c.left=-.28*a;
                    c.tail=1.61*Sway(t,2,.084);weight=.61;break;
                case Move.Ask:
                    a=Beat(t,.35,.23)+.64*Beat(t,.73,.21);
                    c.Nod(.51*Beat(t,.13,.13)-a);
                    c.roll=2.8*Beat(t,.53,.39);c.x=2.8*a;c.Lift(.74*a);
                    c.left=-.52*Beat(t,.24,.18);c.right=.35*Beat(t,.68,.17);
                    weight=.39;break;
                case Move.Think:
                    a=Hold(t,.02,.21,.64,.95);
                    c.TurnTo(-.7*a+1.04*Beat(t,.72,.29));
                    c.Nod(.76*a-.86*Beat(t,.91,.16));
                    c.Lift(.46*Beat(t,.49,.25));
                    c.right=.5*Beat(t,.49,.15)-.37*Beat(t,.85,.12);break;
                case Move.Rub: case Move.Nuzzle:
                    a=m==Move.Rub?1:-1;
                    c.left=.38*Beat(t,.24,.19);c.right=.43*Beat(t,.59,.21);
                    c.tuft=.22*a*Sway(t,1.5,.12);c.tail=-1.4*a*Sway(t,1,.19);
                    c.chest=.26*Beat(t,.63,.41);weight=.74;break;
                case Move.Peek:
                    c.lookX=1.05*Beat(t,.36,.23);
                    c.TurnTo(-.55*Beat(t,.15,.15)+1.26*Beat(t,.53,.31));
                    c.Nod(.57*Beat(t,.15,.21)-.74*Beat(t,.56,.24));
                    c.Prick(.89*Beat(t,.42,.2));weight=.41;break;
                case Move.Stretch:
                    a=Hold(t,.15,.38,.62,.91);
                    c.chest=.45*a;c.right=.34*a;c.left=.21*a;c.tail=-1.38*a;
                    c.y=.81*Beat(t,.16,.16)+1.21*Beat(t,.82,.2);break;
                case Move.Shy:
                    a=Hold(t,.13,.42,.66,.9);
                    c.Nod(.8*a);c.TurnTo(-.84*Beat(t,.52,.34));
                    c.Lift(.93*a);c.Prick(-.7*a);c.right-=.44*Beat(t,.78,.12);weight=.44;break;
                case Move.Sneak:
                    c.TurnTo(.65*Beat(t,.38,.21)-.54*Beat(t,.72,.29));
                    c.Nod(-.72*Beat(t,.52,.28));
                    c.left=.52*Beat(t,.32,.12);c.right=-.51*Beat(t,.63,.15);
                    c.Lift(.55*Hold(t,.08,.28,.7,.96));weight=.51;break;
                case Move.Belly:
                    // The animal is on its side. Keep the underside on the floor.
                    a=Sway(t,2.45,.09);b=Hold(t,.09,.31,.72,.93);
                    c.x=2.3*b*a;c.roll=2.27*b*a;c.tail=-3.3*b*Sway(t,2.45,.16);
                    c.reach=-3.7*b*a;c.chest=.16*Beat(t,.42,.22);break;
                case Move.Tail:
                    c.TurnTo(1.2*Hold(t,.05,.34,.53,.89));
                    c.tail=-5.3*Beat(t,.44,.25)+3.1*Beat(t,.73,.2);
                    c.left=.44*Beat(t,.6,.17);c.Lift(.72*Beat(t,.53,.22));weight=.42;break;
                case Move.Carry:
                    a=Sway(t,1.28,.13);
                    c.roll=2.8*a;c.x=-2.6*a;
                    c.tail=2.54*Sway(t,1.28,.21);c.Prick(-.71*Beat(t,.52,.31));break;
                case Move.EarLeft: case Move.EarRight:
                    a=Beat(t,.27,.21)+.68*Beat(t,.67,.24);
                    b=Beat(t,.44,.23)+.52*Beat(t,.8,.18);
                    d=m==Move.EarLeft?-1:1;
                    c.roll=2.67*d*b;c.x=1.71*d*b;
                    c.left=d<0?.94*a:-.23*b;c.right=d>0?.94*a:-.23*b;
                    c.tuft=-d*.28*a;weight=.32;break;
                case Move.Cheek:
                    a=Beat(t,.48,.37);
                    c.Nod(.65*a);c.roll=-2.31*a;
                    c.left=.45*a;c.right=.29*Beat(t,.68,.24);c.tuft=.34*a;break;
                case Move.Groom:
                    a=Beat(t,.28,.22)+.95*Beat(t,.75,.2);
                    c.Nod(.77*a);c.Lift(.72*a);c.TurnTo(.56*a);
                    c.right=.36*Beat(t,.48,.15);weight=.48;break;
                case Move.Scratch: case Move.Itch:
                    a=m==Move.Scratch?1:-1;
                    b=Sway(t,3.05,.069)*Hold(t,0,.2,.75,1);
                    c.x=2.11*a*b;c.roll=2.07*a*b;c.tail=-1.82*b;
                    c.Nod(.56*b);c.Lift(.68*b);
                    c.left=a<0?.49*b:-.17*b;c.right=a>0?.49*b:-.17*b;
                    weight=.42;break;
                case Move.Sneeze:
                    // The two painted hits occur at 510 and 850 milliseconds.
                    a=Beat(t,.35,.24)+.45*Beat(t,.7,.116);
                    b=Beat(t,.51,.134)+.56*Beat(t,.81,.119);
                    c.Nod(-1.03*a+1.21*b);c.Prick(.66*a-1.17*b);
                    c.chest=.24*a-.39*b;c.tuft=.46*b;
                    c.tail=2.74*Beat(t,.56,.16)+1.51*Beat(t,.86,.12);weight=.27;break;
                case Move.Tongue:
                    a=Beat(t,.47,.34);
                    c.TurnTo(.51*a);c.Nod(.49*a);
                    c.Prick(.54*Beat(t,.76,.17));c.tuft=-.22*a;break;
                case Move.GazeAway:
                    c.lookX=-.78*Beat(t,.39,.22)+.66*Beat(t,.69,.24);
                    c.TurnTo(-.91*Beat(t,.51,.24)+.76*Beat(t,.8,.22));
                    c.roll-=1.6*Beat(t,.25,.21);c.right=-.45*Beat(t,.33,.21);break;

                // Food and household props. Contact times follow each sheet.
                case Move.Berry:
                    Bite(ref c,t,.38,.19,1);Bite(ref c,t,.73,.18,.73);
                    c.lookX=-.45*Beat(t,.22,.2);weight=.46;break;
                case Move.Milk:
                    a=Hold(t,.03,.24,.54,.78);
                    c.Lift(.61*a);c.Nod(-.74*a+.68*Beat(t,.59,.16));
                    c.left=.29*Beat(t,.42,.17);c.roll=-1.12*a;weight=.48;break;
                case Move.Fish:
                    Bite(ref c,t,.36,.2,1);Bite(ref c,t,.67,.15,.83);
                    c.TurnTo(.49*Beat(t,.78,.21));weight=.43;break;
                case Move.Cream:
                    Bite(ref c,t,.28,.26,.81);
                    c.Prick(.83*Beat(t,.56,.18));c.Nod(-.83*Beat(t,.64,.24));
                    c.roll=2*Beat(t,.82,.17);weight=.47;break;
                case Move.Water:
                    c.Lift(.89*Hold(t,.1,.31,.48,.76));
                    c.Nod(-.72*Beat(t,.36,.19)+.72*Beat(t,.58,.17));
                    c.roll=-1.22*Beat(t,.75,.22);c.Prick(.42*Beat(t,.72,.22));weight=.42;break;
                case Move.Full:
                    c.chest=.8*Beat(t,.44,.33);c.roll=2.3*Beat(t,.67,.29);
                    c.Nod(-.89*Beat(t,.42,.26)+.66*Beat(t,.78,.23));
                    c.tail=2.9*Beat(t,.86,.24);c.left=.37*Beat(t,.71,.24);break;
                case Move.Cake:
                    c.Nod(.86*Beat(t,.19,.19)-.72*Beat(t,.61,.38));
                    c.Lift(.56*Beat(t,.5,.22));c.Prick(.64*Beat(t,.31,.19));
                    c.tail=-1.44*Sway(t,1.2,.27);break;
                case Move.Rice:
                    Bite(ref c,t,.33,.18,1);Bite(ref c,t,.63,.17,.92);
                    c.roll-=1.47*Beat(t,.79,.18);weight=.38;break;
                case Move.Munch:
                    Bite(ref c,t,.38,.16,.86);Bite(ref c,t,.57,.15,.7);
                    c.TurnTo(.73*Beat(t,.76,.19));c.left-=.34*Beat(t,.7,.12);weight=.52;break;
                case Move.Bake:
                    a=Hold(t,.02,.15,.45,.61);b=Sway(t,3.7,.09);
                    c.x=2.67*b*a;c.Lift(.78*Sway(t,3.7,.17)*a);
                    c.Nod(.67*a-.72*Beat(t,.79,.23));c.roll=-1.33*b*a;
                    c.tail=1.8*Sway(t,1.64,.14);weight=.59;break;
                case Move.Sniff:
                    a=Beat(t,.24,.16)+.78*Beat(t,.61,.15);
                    c.Nod(-.77*a);c.Prick(.71*a);c.chest=.45*a;
                    c.TurnTo(.47*Beat(t,.82,.18));weight=.58;break;
                case Move.Can:
                    a=Hold(t,.21,.44,.68,.89);
                    c.TurnTo(-.93*a+.51*Beat(t,.19,.2));c.Nod(.83*a);
                    c.Lift(-.84*a);c.tail=2.24*Beat(t,.7,.25);break;
                case Move.BrushFur:
                    a=Hold(t,.07,.22,.59,.8);
                    c.Lift(a*(.68+.3*Sway(t,2.1,.07)));
                    c.roll=2.61*a*Sway(t,1.7,.16);
                    c.tuft=.33*a*Sway(t,1.7,.23);c.right=.34*Beat(t,.64,.18);break;
                case Move.Clean:
                    a=Hold(t,.06,.23,.68,.94);
                    b=Sway(t,2.45,.15);
                    c.TurnTo(.75*a*b);c.Lift(.86*a);
                    c.Nod(-.65*a+.44*a*Sway(t,2.45,.21));c.tail=-1.98*a*b;break;
                case Move.Glass:
                    a=Beat(t,.3,.21)+.82*Beat(t,.76,.2);
                    c.Lift(.88*a);c.Nod(.71*a-.41*Beat(t,.52,.21));
                    c.Prick(-.55*a);c.tuft=.25*a;break;

                // Eyes resolve a target first. Head, ears and pendant follow.
                case Move.Spring:
                    c.Nod(-.76*Beat(t,.22,.22)+.82*Beat(t,.54,.22));
                    c.TurnTo(-.53*Beat(t,.28,.24)+.79*Beat(t,.78,.23));
                    c.right=.43*Beat(t,.71,.16);c.left=-.31*Beat(t,.33,.16);break;
                case Move.Summer:
                    Bite(ref c,t,.31,.2,.86);
                    c.Prick(-.91*Beat(t,.61,.16));c.Nod(.82*Beat(t,.62,.18));
                    c.roll+=1.65*Beat(t,.83,.22);break;
                case Move.Autumn:
                    c.TurnTo(-.85*Beat(t,.25,.27)+.62*Beat(t,.53,.24));
                    c.Nod(-.8*Beat(t,.19,.24)+.81*Beat(t,.58,.19));
                    c.Lift(.72*Beat(t,.69,.28));c.left=.48*Beat(t,.38,.15);break;
                case Move.Winter:
                    c.Nod(.84*Beat(t,.26,.21)+.65*Beat(t,.51,.18)-.53*Beat(t,.79,.2));
                    c.TurnTo(.52*Beat(t,.66,.28));c.Lift(.56*Beat(t,.74,.26));break;
                case Move.Wish:
                    a=Beat(t,.64,.21);
                    c.Nod(.72*Beat(t,.14,.16)-.96*a+.55*Beat(t,.84,.18));
                    c.Lift(a);c.Prick(.75*a);c.tail=-2*Beat(t,.72,.24);break;
                case Move.Lantern:
                    a=Beat(t,.42,.24);
                    c.TurnTo(.79*a-.49*Beat(t,.63,.19));
                    c.Nod(.71*Beat(t,.17,.16)-.97*a+.74*Beat(t,.82,.23));
                    c.Lift(.81*a);c.Prick(.48*a);break;
                case Move.StarForm:
                    a=Beat(t,.36,.22)+.8*Beat(t,.83,.2);
                    c.Prick(.65*a);c.Nod(-.87*a+.54*Beat(t,.63,.17));
                    c.Lift(.71*a);c.roll=1.67*Sway(t,1.31,.24);break;
                case Move.Aqua:
                    // Follow the fish across the bowl before it jumps.
                    c.TurnTo(.89*Beat(t,.24,.24)-.96*Beat(t,.58,.29));
                    c.Nod(.68*Beat(t,.11,.17)-.73*Beat(t,.28,.17)+.95*Beat(t,.62,.31));
                    c.Prick(-.82*Beat(t,.65,.14));c.left-=.47*Beat(t,.85,.13);break;
                case Move.Flutter:
                    c.TurnTo(-.79*Beat(t,.21,.21)+1.18*Beat(t,.52,.32)-.51*Beat(t,.78,.2));
                    c.Nod(-.54*Beat(t,.47,.42));
                    c.left=-.5*Beat(t,.13,.13);c.right=-.58*Beat(t,.43,.19);
                    c.tail=1.72*Sway(t,1.48,.19);break;
                case Move.Watch:
                    c.TurnTo(-.8*Beat(t,.37,.32)+.85*Beat(t,.75,.25));
                    c.Nod(-.66*Beat(t,.45,.32));
                    c.tail=2.6*Sway(t,1.16,.19);c.right=-.51*Beat(t,.7,.16);break;
                case Move.Camera:
                    // Compose, press the shutter, and let the camera settle.
                    a=Beat(t,.43,.102)+.85*Beat(t,.78,.103);
                    c.TurnTo(.41*Beat(t,.14,.18)-.41*Beat(t,.61,.17));
                    c.Nod(.45*a);c.Lift(.72*Hold(t,.12,.29,.8,1)-.41*a);
                    c.Prick(-.52*a);c.tail=-1.02*Beat(t,.87,.16);break;
                case Move.Code:
                    a=Hold(t,0,.15,.69,.88);b=Sway(t,4.14,.08);
                    c.Lift(.42*b*a);c.lookY=.43*a;
                    c.x=1.78*Sway(t,1.13,.09)*a;c.y=1.71*a+.73*b*a-1.53*Beat(t,.88,.14);
                    c.left=-.43*Beat(t,.84,.12);weight=.44;break;
                case Move.Read: case Move.Draw:
                    a=m==Move.Read?.73:.49;
                    b=Hold(t,.02,.17,a,a+.16);
                    d=Sway(t,m==Move.Read?2.51:3.29,.086);
                    c.TurnTo(.66*b*d);c.Nod(.67*b-.52*Beat(t,a+.12,.15));
                    c.Lift(m==Move.Read?.55*Beat(t,.36,.16):.58*b*Sway(t,3.29,.13));
                    c.right=.37*Beat(t,a+.14,.12);weight=.44;break;
                case Move.Letter:
                    c.TurnTo(.48*Beat(t,.16,.19)-.59*Beat(t,.53,.21));
                    c.Nod(.64*Beat(t,.13,.17)+.66*Beat(t,.61,.18));
                    c.Lift(.56*Beat(t,.36,.19)+.71*Beat(t,.84,.16));weight=.57;break;
                case Move.Album:
                    a=Beat(t,.52,.29);c.Nod(.65-.97*a);
                    c.TurnTo(-.71*a+.43*Beat(t,.81,.21));
                    c.Lift(.8*a);c.right=.48*a;weight=.49;break;
                case Move.Postcard:
                    Offer(ref c,t,.34,-1);c.Nod(.62*Beat(t,.13,.13)+.39*Beat(t,.85,.15));break;

                // Settling poses keep the pillow and floor fixed.
                case Move.HugTail:
                    Huddle(ref c,t,.48,1);Rest(ref c,t,.76,1.17);break;
                case Move.Yawn:
                    a=Beat(t,.38,.31);
                    c.Nod(-.81*a+1.07*Beat(t,.75,.22));
                    c.chest=.47*a;c.Prick(-.65*a);c.tuft=.24*a;weight=.49;break;
                case Move.Pajamas:
                    c.Nod(-.84*Beat(t,.32,.19)+.92*Beat(t,.55,.19));
                    Rest(ref c,t,.59,1.3);weight=.64;break;
                case Move.NightLight:
                    c.TurnTo(-.49*Beat(t,.27,.18));c.Nod(-.69*Beat(t,.4,.2));
                    Rest(ref c,t,.55,1.41);break;
                case Move.Quilt:
                    c.Lift(.89*Beat(t,.24,.21));
                    c.Nod(-.61*Beat(t,.2,.18)+.54*Beat(t,.46,.21));
                    Rest(ref c,t,.54,1.85);break;
                case Move.Teddy:
                    Huddle(ref c,t,.46,1);
                    Rest(ref c,t,.71,1.26);break;
                case Move.Cozy:
                    c.TurnTo(-.75*Beat(t,.18,.24));
                    c.Prick(.69*Beat(t,.17,.13));Rest(ref c,t,.49,1.64);break;
                case Move.Drowsy:
                    c.Nod(.77*Beat(t,.19,.14)+.57*Beat(t,.36,.16)-.7*Beat(t,.51,.16));
                    Rest(ref c,t,.69,1.54);weight=.63;break;
                case Move.Doze:
                    c.Nod(.95*Beat(t,.16,.15));
                    Rest(ref c,t,.35,1.47);weight=.6;break;
                case Move.Plush:
                    c.TurnTo(.58*Beat(t,.24,.21));c.Lift(.72*Beat(t,.32,.19));
                    Rest(ref c,t,.49,1.6);weight=.72;break;
                case Move.Bundle:
                    c.Nod(-.57*Beat(t,.12,.14)+.89*Beat(t,.45,.23));
                    c.Lift(.65*Beat(t,.31,.22));Rest(ref c,t,.55,1.06);break;
                case Move.Lap:
                    c.Nod(-.67*Beat(t,.18,.19)+.71*Beat(t,.78,.21));
                    c.TurnTo(-.59*Sway(t,1.1,.05));c.left=.39*Beat(t,.46,.19);break;
                case Move.Night:
                    c.Lift(.55*Beat(t,.39,.17));
                    c.TurnTo(-.5*Beat(t,.59,.2));Rest(ref c,t,.67,1.17);break;
                case Move.Fake:
                    c.Drowse(Sway(t,1.34,.23)*Ease((.73-t)/.3));
                    c.left=-.46*Beat(t,.46,.13);c.right=-.41*Beat(t,.78,.14);
                    c.Nod(-.71*Beat(t,.86,.14));weight=.58;break;

                // Gifts and cuddles have different weight and contact timing.
                case Move.Present:
                    Offer(ref c,t,.31,1);break;
                case Move.Parcel:
                    c.Nod(.66*Beat(t,.19,.16));Offer(ref c,t,.52,-1);break;
                case Move.Share:
                    c.Lift(.57*Beat(t,.13,.14));Offer(ref c,t,.42,-1);break;
                case Move.FlowerGift:
                    Offer(ref c,t,.38,1);c.Nod(.56*Beat(t,.31,.17));break;
                case Move.Love:
                    Huddle(ref c,t,.43,-1);c.left-=.56*Beat(t,.17,.14);break;
                case Move.PlushHeart:
                    Huddle(ref c,t,.54,1);c.Nod(-.62*Beat(t,.28,.19));break;
                case Move.Comfort:
                    Huddle(ref c,t,.57,-1);c.Prick(.51*Beat(t,.29,.26));break;
                case Move.Embrace:
                    a=Beat(t,.4,.23)+.92*Beat(t,.81,.19);
                    c.Nod(.58*a);c.Lift(.72*a-.46*Beat(t,.62,.18));
                    c.roll=-1.91*a;c.left=.42*a;c.tail=1.46*Sway(t,1.46,.25);break;
                case Move.Cuddle:
                    Huddle(ref c,t,.42,1);c.Lift(-.64*Beat(t,.8,.19));break;
                case Move.Paw: case Move.Offer:
                    a=m==Move.Paw?Beat(t,.29,.21)+.84*Beat(t,.72,.2):Beat(t,.54,.32);
                    c.Lift(.86*a);c.Nod(-.61*a);
                    c.roll=-1.61*a;c.Prick(.72*a);c.tail=1.87*Sway(t,1.43,.09);break;
                case Move.Hold:
                    a=Hold(t,.09,.39,.67,.91);
                    c.TurnTo(.43*a);c.Lift(.7*a+.25*Beat(t,.74,.15));
                    c.tail=-2.09*Sway(t,1,.18);break;
                case Move.Invite:
                    a=Beat(t,.24,.17)+.91*Beat(t,.56,.16);
                    c.Nod(-.59*a+.61*Beat(t,.77,.18));
                    c.Lift(.66*a);c.Prick(.53*a);c.roll=1.62*Sway(t,1.8,.03);break;
                case Move.Beg:
                    a=Beat(t,.33,.19)+.62*Beat(t,.65,.2);
                    c.Nod(.96*a-.62*Beat(t,.17,.16));c.Prick(-.77*a);
                    c.TurnTo(.57*Beat(t,.81,.16));break;
                case Move.Expect:
                    a=Hold(t,.03,.27,.59,.87);
                    c.Nod(-.82*a+.47*Beat(t,.64,.15));
                    c.Prick(.69*Beat(t,.27,.2)-.5*Beat(t,.67,.16));
                    c.TurnTo(-.59*Beat(t,.86,.2));break;
                case Move.Chin:
                    c.Nod(-.64*Beat(t,.35,.28));
                    c.left=.45*Beat(t,.48,.23);c.right=.42*Beat(t,.65,.23);
                    c.chest=.33*Beat(t,.57,.27);break;
                case Move.Squeeze:
                    a=Hold(t,.1,.39,.57,.92);
                    c.tuft=-.54*a+.27*Beat(t,.78,.2);c.chest=-.24*a;
                    c.Prick(-.81*a+.54*Beat(t,.83,.17));c.Lift(.71*a);break;
                case Move.Lean:
                    c.Nod(-.47*Beat(t,.31,.22)+.4*Beat(t,.7,.26));
                    c.tail=-2.45*Sway(t,1.03,.14);c.tuft=.31*Sway(t,1.08,.07);break;
                case Move.BackRub:
                    a=Hold(t,.1,.35,.71,.95);
                    c.tail=3.48*a*Sway(t,1.44,.08);c.y=2.17*a;
                    c.chest=-.39*a;c.left=.53*Beat(t,.48,.2);weight=.51;break;
                case Move.Kicks:
                    a=Sway(t,2.74,.14)*Hold(t,.04,.2,.85,.98);
                    c.roll=2.36*a;c.reach=4.97*a;c.tail=-2.45*a;
                    c.left=.38*Beat(t,.54,.29);break;
                case Move.Scarf: case Move.Dress:
                    if(m==Move.Dress && theme!=0)return;
                    a=Beat(t,.29,.17)+.82*Beat(t,.67,.18);
                    c.Nod(.68*a-.52*Beat(t,.82,.2));c.Lift(.71*a);
                    c.TurnTo(.61*Sway(t,1.22,.13));c.tuft=.22*a;weight=.43;break;

                // Short gestures delay the ears and tail by a fraction of
                // a beat. The arm timing remains tied to the painted contacts.
                case Move.Cheer: case Move.Fireworks:
                    a=m==Move.Cheer?2:2.8;
                    b=Sway(t,a,.13);c.Nod(.76*b);
                    c.Lift(-.75*b);c.Prick(-.61*b);
                    c.roll=1.45*Sway(t,a,.17);c.tail=-2.39*Sway(t,a,.21);
                    weight=.54;break;
                case Move.Pounce:
                    a=Beat(t,.49,.18);b=Beat(t,.71,.16);d=Beat(t,.88,.13);
                    c.Nod(1.22*a-.91*b+.87*d);c.Prick(-.69*a+.59*b);
                    c.Lift(.62*b);c.tail=-2.27*a+2.06*d;weight=.61;break;
                case Move.Cover:
                    a=Beat(t,.29,.21)+.83*Beat(t,.67,.2);
                    c.Nod(.72*a);c.Lift(.78*a);c.tuft=.24*a;
                    c.tail=1.53*Sway(t,1.67,.15);weight=.52;break;
                case Move.Wag: case Move.Slow:
                    a=m==Move.Wag?2.39:1.18;
                    c.tail=5.68*Sway(t,a,.09);
                    c.TurnTo(-.49*Sway(t,a,.01));c.left=.36*Beat(t,.73,.19);
                    weight=.34;break;
                case Move.HideBox:
                    // The box and its rim remain stationary.
                    c.y=2.46*Beat(t,.21,.16)-2.3*Beat(t,.78,.14);
                    c.x=-1.67*Beat(t,.42,.18)+1.28*Beat(t,.74,.2);
                    c.right=-.74*Beat(t,.34,.1);c.left=-.66*Beat(t,.68,.11);break;
                case Move.PeekTail:
                    a=Beat(t,.23,.21)+.85*Beat(t,.62,.17);
                    c.tail=-3.67*a+1.81*Beat(t,.81,.17);
                    c.Nod(-.64*Beat(t,.44,.21));c.right=-.49*Beat(t,.47,.12);weight=.47;break;
                case Move.Startle:
                    a=Beat(t,.19,.17);b=Beat(t,.36,.15);
                    c.Prick(a-.92*b);c.Nod(-1.04*a+.9*b-.52*Beat(t,.7,.19));
                    c.tail=-3.42*Beat(t,.32,.26);weight=.52;break;
                case Move.Costume:
                    a=Sway(t,3,.02);c.x=1.91*a;
                    c.y=1.49*Sway(t,3,.09);c.roll=1.49*a;
                    c.Prick(.38*Sway(t,2,.09));break;
                case Move.Dizzy: case Move.Wiggle:
                    a=m==Move.Dizzy?1.75:2.25;
                    c.x=2.7*Sway(t,a,.037);c.roll=2.7*Sway(t,a,.061);
                    c.y=1.78*Sway(t,a,.15);c.tail=-2.1*Sway(t,a,.11);
                    c.tuft=.17*Sway(t,a,.12);weight=.39;break;
                case Move.Fetch:
                    a=Hold(t,.03,.19,.54,.77);
                    c.y=2.45*a*Sway(t,3.19,.065);c.roll=1.7*Sway(t,1.5,.08);
                    c.Prick(.56*Beat(t,.71,.21));c.tail=-2.53*a;weight=.62;break;
                case Move.Climb:
                    a=Sway(t,2.92,.021);
                    c.Lift(.72*a);c.y=1.97*a;c.tail=-2.76*Sway(t,2.92,.08);weight=.44;break;
                case Move.Peep:
                    a=Hold(t,.03,.36,.66,.97);
                    c.TurnTo(.95*a);c.Nod(-.65*a+.61*Beat(t,.76,.23));
                    c.right=-.56*Beat(t,.28,.19);weight=.48;break;
                case Move.Applaud:
                    a=Beat(t,.27,.12)+Beat(t,.49,.12)+.88*Beat(t,.73,.13);
                    c.Lift(.71*a);c.Nod(.46*a-.37);c.Prick(.61*a);
                    c.tail=1.84*Sway(t,1.52,.18);break;
                case Move.Mimic:
                    a=Beat(t,.23,.17)+.81*Beat(t,.61,.18);
                    c.Nod(.61*a-.62*Beat(t,.83,.17));c.Lift(.42*a);
                    c.TurnTo(.73*Beat(t,.72,.22));c.left=-.36*Beat(t,.79,.17);break;
                case Move.Stash:
                    a=Beat(t,.29,.21);
                    c.Lift(.96*a);c.Nod(-.72*a+.65*Beat(t,.56,.19));
                    c.TurnTo(.73*a-.54*Beat(t,.73,.28));
                    c.tail=-2.89*Beat(t,.69,.26);break;
                case Move.Wind:
                    a=Beat(t,.34,.26)+.81*Beat(t,.63,.19);
                    c.x=-3.91*a;c.roll=-2.09*a;c.tuft=-.63*a;
                    c.Nod(.58*a);c.tail=-2.81*a;c.Prick(-.61*a);weight=.34;break;
                default:return;
            }

            // The final cue fades to the original neutral pose with zero
            // velocity. Leave a small counter-motion on long prop holds.
            double fade=Ease(Math.Min(t,1-t)/.136);
            double gain=fade*(theme==0?1:weight*.84);
            double thread=Sway(t,1,.18);
            p.headX+=gain*c.x;
            p.headY+=gain*(c.y+.32*thread);
            p.tilt+=gain*c.roll;
            p.tail+=gain*(c.tail+.73*Sway(t,1,.29));
            p.earL+=gain*c.left;p.earR+=gain*c.right;
            p.tuft+=gain*c.tuft;p.reach+=gain*c.reach;
            p.breath+=gain*(c.chest+.08*thread);
            p.jewel+=gain*(.09*c.roll-.06*c.x);
            p.doze110+=gain*c.doze;p.tip110+=gain*c.tip;
            p.eyeX=Desktop.Clamp(p.eyeX+gain*c.lookX,-1,1);
            p.eyeY=Desktop.Clamp(p.eyeY+gain*c.lookY,-1,1);
        }
    }
}
