using System;
namespace Xiaobing
{
    // All clocks in milliseconds. Both cameras, the scrubber, and the
    // exported motion sheets use the same distance and contact phase.
    internal static class Trail111
    {
        internal const int Walk=200,Nap=201,Hello=202,Album=203;
        internal const int Span=1540,Turn=920,Distance=104;
        internal static readonly int[] Stories={Walk,Nap,Hello,Album};
        static readonly Move[][] scenes={
            new Move[0],
            new[]{Move.Stretch,Move.Sleep,Move.Wake},
            new[]{Move.Wave,Move.Jump,Move.Land},
            new[]{Move.Scarf,Move.Camera,Move.Album}
        };
        internal static readonly string[] Titles={"散步往返","伸懒腰 · 小睡 · 苏醒","挥爪 · 起跳 · 落地","系围巾 · 拍照 · 翻相册"};
        static int Len(Move m){return Animation.Get(m).Duration;}
        static readonly int[][] lengths=BuildParts();
        static int[][] BuildParts(){
            var parts=new int[scenes.Length][];
            parts[0]=new[]{Len(Move.Rise),Span,Turn,Span,Len(Move.Brake),480};
            for(int i=1;i<scenes.Length;i++){
                var list=new System.Collections.Generic.List<int>();
                foreach(var m in scenes[i]){
                    list.Add(Len(m));
                    if(m==Move.Sleep)list.Add(1520);
                }
                list.Add(420);
                parts[i]=list.ToArray();
            }
            return parts;
        }
        internal static int[] Parts(int id){return lengths[id-Walk];}
        internal static bool Valid(int id){return id>=Walk && id<=Album || Enum.IsDefined(typeof(Move),id);}
        internal static int Length(int id){
            if(id<Walk)return Len((Move)id);
            int duration=0;
            foreach(int length in Parts(id))duration+=length;
            return duration;
        }
        static double Ease(double t){return t<.12?t*t/.2112:t>.88?1-(1-t)*(1-t)/.2112:(t-.06)/.88;}
        internal static Ink102 Sample(int id,double ms,int theme,out double x,out bool mirror){
            x=Distance*.5;mirror=false;
            if(id<Walk)return Motion106.Sample((Move)id,ms,theme);
            if(id!=Walk){
                foreach(var m in scenes[id-Walk]){
                    int n=Len(m);
                    if(ms<n)return Motion106.Sample(m,ms,theme);
                    ms-=n;
                    if(m==Move.Sleep){
                        if(ms<1520){
                            var rest=Motion106.Sample(Move.Sleep,n-1,theme);
                            double s=ms*Math.PI/1520;
                            rest.breath+=.58*Math.Sin(s);rest.headY-=1.34*Math.Sin(s);
                            rest.tail+=1.22*Math.Sin(2*s);rest.doze110-=.68*Math.Sin(s);return rest;
                        }
                        ms-=1520;
                    }
                }
                return Motion106.Sample(Move.Idle,ms,theme);
            }
            x=0;
            if(ms<Len(Move.Rise))return Motion106.Sample(Move.Rise,ms,theme);
            ms-=Len(Move.Rise);
            double cycle=theme==0?62:Sprites.Cycle103(Sprites.ClassicCut(theme));
            int last=(int)(Distance*64/cycle)&63;
            if(ms>=Span && ms<Span+Turn){
                x=Distance;
                double t=(ms-Span)/Turn;
                var p=new Ink102{key=new Frame(88,5-(int)(6*t)),move=Move.Pivot,phase=(int)(15*t),between103=(int)(60*t)&3};
                Between110.Route(ref p,Move.Pivot,theme,t,last,false);
                return p;
            }
            if(ms<Span*2+Turn){
                bool back=ms>=Span;
                double dist=Distance*Ease((ms-(back?Span+Turn:0))/Span);
                x=back?Distance-dist:dist;
                return Motion106.Step(back?Move.Left:Move.Right,dist/cycle,theme);
            }
            ms-=Span*2+Turn;
            if(ms<Len(Move.Brake)){
                var p=Motion106.Sample(Move.Brake,ms,theme,last);
                mirror=p.key.Row==98 && p.key.Column<3;
                return p;
            }
            return Motion106.Sample(Move.Idle,ms-Len(Move.Brake),theme);
        }
    }
}
