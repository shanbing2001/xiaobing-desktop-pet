using System;

namespace Xiaobing
{
    internal static class Gesture106Checks
    {
        static Ink102 At(Move move,double t,int suit){
            var p=new Ink102{move=move,key=new Frame(17,2),phase=6,between103=2,
                special104=17,stance110=5,body=.88,arc=-8,heel=4,lift=6,fore=4,back=-5,lid=.47};
            Gesture106.Accent(ref p,move,t,suit);
            return p;
        }
        static bool ContactKept(Ink102 p,Move m){
            return p.move==m && p.key.Row==17 && p.key.Column==2 && p.phase==6 && p.between103==2 &&
                p.special104==17 && p.stance110==5 && p.body==.88 && p.arc==-8 &&
                p.heel==4 && p.lift==6 && p.fore==4 && p.back==-5 && p.lid==.47;
        }
        static double Size(Ink102 p){
            return Math.Abs(p.headX)+Math.Abs(p.headY)+Math.Abs(p.tilt)+Math.Abs(p.tail)+
                Math.Abs(p.earL)+Math.Abs(p.earR)+Math.Abs(p.tuft)+Math.Abs(p.reach)+
                Math.Abs(p.breath)+Math.Abs(p.jewel)+Math.Abs(p.eyeX)+Math.Abs(p.eyeY)+
                Math.Abs(p.tip110)+Math.Abs(p.doze110);
        }
        static double Delta(Ink102 a,Ink102 b){
            return Math.Max(Math.Max(Math.Abs(a.headX-b.headX),Math.Abs(a.headY-b.headY)),
                Math.Max(Math.Abs(a.tilt-b.tilt),Math.Max(Math.Abs(a.tail-b.tail),Math.Abs(a.reach-b.reach)*.29)));
        }
        static bool Dedicated(Move m,int suit){
            switch(m){
                case Move.Idle: case Move.Jump: case Move.Land: case Move.Left: case Move.Right:
                case Move.Stride: case Move.Sleep: case Move.Wake: case Move.Rise: case Move.Pivot:
                case Move.Brake: return true;
                case Move.Dress: return suit!=0;
                default: return false;
            }
        }
        internal static void Run(Action<bool,string> check){
            int poses=0;
            double largest=0;
            foreach(int suit in new[]{0,2,5,19,28})foreach(Move move in Enum.GetValues(typeof(Move))){
                bool special=Dedicated(move,suit),valid=true;
                var previous=At(move,0,suit);
                double maximum=0,peak=0;
                for(int i=1;i<=120;i++){
                    double t=i/120.0;
                    var p=At(move,t,suit);
                    valid &= ContactKept(p,move) && Math.Abs(p.headX)<6 && Math.Abs(p.headY)<6.5 &&
                        Math.Abs(p.tilt)<4 && Math.Abs(p.tail)<7 && Math.Abs(p.reach)<8 &&
                        !p.left && Math.Abs(p.eyeX)<=1 && Math.Abs(p.eyeY)<=1 &&
                        Math.Abs(p.earL)<1.3 && Math.Abs(p.earR)<1.3;
                    maximum=Math.Max(maximum,Size(p));peak=Math.Max(peak,Delta(p,previous));
                    previous=p;poses++;
                }
                string where="gesture "+move+" suit "+suit;
                check(valid,where+" pose limits and foot contacts");
                check(Size(At(move,0,suit))==0 && Size(previous)==0 && Size(At(move,.0001,suit))<1e-6 &&
                    Size(At(move,.9999,suit))<1e-6,where+" neutral entry and exit");
                check(special?maximum==0:maximum>.68,where+" intended acting track "+maximum);
                check(peak<1.25,where+" local continuity "+peak);
                largest=Math.Max(largest,peak);
            }
            check(At(Move.EarLeft,.27,0).earL>.8 && At(Move.EarRight,.27,0).earR>.8,"ear contacts on the touched side");
            check(At(Move.Sneeze,.35,0).headY<0 && At(Move.Sneeze,.51,0).headY>0,"inhale precedes sneeze");
            check(At(Move.Present,.14,0).headY>0 && At(Move.Present,.38,0).reach<0,"gift anticipation before lift");
            check(At(Move.Read,.41,0).eyeY>0 && At(Move.Berry,.38,0).headY>0,"page and bite target");
            check(At(Move.Tail,.44,0).tail<0 && At(Move.Tail,.73,0).tail>0,"tail settles after lift");
            Console.WriteLine("Gesture106: "+poses+" absolute poses, cues preserve contact and cels, max 1/120-cycle delta "+largest.ToString("0.000"));
        }
    }
}
