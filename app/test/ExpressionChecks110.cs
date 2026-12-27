using System;
using System.Windows.Media.Imaging;
namespace Xiaobing
{
    internal static class ExpressionChecks110
    {
        static void Sample(Sprites art,Ink102 p,int theme,int style,int wear,int[] data){
            ((BitmapSource)art.Resolve102(p,theme,style,wear,0,false,false)).CopyPixels(data,768,0);
        }
        static int Iris(int[] pixels,int cx,int cy){
            int blue=0;
            for(int y=cy-8;y<=cy+8;y++)for(int x=cx-11;x<=cx+11;x++){
                int c=pixels[192*y+x];
                if((c&255)-((c>>16)&255)>95 && (c&255)>138)blue++;
            }
            return blue;
        }
        static int Delta(int[] a,int[] b,int x,int y,int w,int h){
            int count=0;
            for(int j=y;j<y+h;j++)for(int k=x;k<x+w;k++)
                if(a[j*192+k]!=b[j*192+k])count++;
            return count;
        }
        static double Nose(int[] a){
            double sum=0,n=0;
            for(int y=86;y<104;y++)for(int x=91;x<=98;x++){
                int c=a[192*y+x];int value=(c>>8)&255;
                if(value>=144)continue;
                sum+=y*(144-value);n+=144-value;
            }
            return sum/n;
        }
        internal static void Run(Sprites art,Action<bool,string> check){
            int[] open=new int[192*208],other=new int[192*208];int pairs=0;
            for(int suit=1;suit<=28;suit++)foreach(int kind in new[]{0,1,2,3,4}){
                int style=kind==4?0:kind<<4,wear=kind==4?4:0,cut=Sprites.ClassicCut(suit);
                var p=Ink102.Pose(Move.Idle,0,suit);p.tail=0;p.tip110=0;
                Sample(art,p,suit,style,wear,open);
                p.lid=1;Sample(art,p,suit,style,wear,other);
                for(int k=0;k<4;k+=2){
                    int cx=Sprites.ClassicFit.SeatedLens110(cut,k),cy=Sprites.ClassicFit.SeatedLens110(cut,k+1);
                    int blue=Iris(open,cx,cy),closed=Iris(other,cx,cy);
                    check(blue>14 && closed<=blue*.16,"iris closes "+suit+"/"+kind+"/"+k+" "+blue+"/"+closed);
                }
                check(Delta(open,other,0,136,192,72)==0,"no blink below face");
                p.lid=0;p.eyeX=.98;p.eyeY=-.45;
                Sample(art,p,suit,style,wear,other);
                int moved=Delta(open,other,0,0,192,208);
                check(moved>105 && moved<920,"local iris movement "+suit+" "+moved);
                pairs++;
            }
            double lo=1000,hi=0;
            for(int c=0;c<6;c++){
                var p=new Ink102{key=new Frame(0,c),move=Move.Idle,headY=c==1?4:0};
                Sample(art,p,0,0,0,open);
                double v=Nose(open);lo=Math.Min(lo,v);hi=Math.Max(hi,v);
            }
            check(hi-lo<1.14,"steady resting muzzle "+lo+" "+hi);
            foreach(int suit in new[]{0,1,3,4,5,6,7,8,19,28}){
                var p=new Ink102{key=new Frame(0,0),move=Move.Idle};
                Sample(art,p,suit,0,0,open);
                var channel=new FoxExpression110();
                channel.Live(ref p,Manner102.Excited,2010,100,false,false);
                check(p.smile110>.1 && p.ruff110!=0 && p.eyeX<0,"excited expression");
                p.eyeX=0;p.eyeY=0;p.earL=p.earR=p.ruff110=0;
                Sample(art,p,suit,0,0,other);
                check(Delta(open,other,68,91,56,40)>35 && Delta(open,other,0,139,192,69)==0,"smile "+suit);
                p=new Ink102{key=new Frame(13,4),move=Move.Sleep};
                Sample(art,p,suit,0,0,open);
                channel.Live(ref p,Manner102.Sleepy,2400,128,true,true);
                Sample(art,p,suit,0,0,other);
                check(p.eyeX==0 && p.eyeY==0 && Delta(open,other,118,108,60,79)>70,"sleep coat "+suit);
            }
            Console.WriteLine("Eyes and fur: "+pairs+" open, blink and gaze triples. Idle nose spread "+(hi-lo).ToString("0.00")+" px.");
        }
    }
}
