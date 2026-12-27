using System;
using System.Windows;
using System.Windows.Media;
namespace Xiaobing
{
    internal static partial class ClassicEmbroidery
    {
        // Hood shell and fabric cutout share one transform. In side view
        // the embroidered face moves around the head towards the nose.
        internal struct HoodMark
        {
            internal readonly double x,y,angle,width,offset;
            internal HoodMark(double x,double y,double angle,double width,double offset){
                this.x=x;this.y=y;this.angle=angle;this.width=width;this.offset=offset;
            }
        }
        internal static readonly HoodMark[] hoods={
            new HoodMark(82,49,-3,.97,2),new HoodMark(106,48,-11,.9,11),
            new HoodMark(73,55,-19,1,6),new HoodMark(80,47,-5,.94,3),
            new HoodMark(96,46,0,.94,1),new HoodMark(61,104,-23,1,0)
        };
        static void Hood(DrawingContext d,Sprites.ClassicFit a,int t)
        {
            var mark=hoods[a.pose];
            At(d,mark.x,mark.y,1,mark.angle);
            d.PushTransform(new ScaleTransform(mark.width,1));
            Brush fur=t==11?lavender:t==12||t==23?mint:t==21?Silk(0xFFBF82,0xF27931,0xBA3F16):
                      t==22?Silk(0x5393AE,0x225178,0x16284D):t==14?coffee:ice;
            int edge=t==12||t==23?0x327D6A:t==11?0x865FA2:t==20?0xB58199:t==22?0x274461:0xB06941;
            double shore=a.pose==2?33:41;
            for(int k=-1;k<=1;k+=2)
            {
                d.PushTransform(new ScaleTransform(k,1));
                if(t==11 || t==21)
                {
                    Shape(d,"M16,-3 Q25,-21 47,-28 Q55,-8 46,18 L37,6Z",fur,edge,1.4);
                    Shape(d,"M24,-4 Q34,-16 43,-20 Q47,-6 43,8Z",rose,edge,.8);
                    Shape(d,"M24,-6 Q36,-15 43,-20",null,0xFFF0E0,1.6);
                }
                if(t==20)
                {
                    double scale=Math.Min(1,(mark.y-(k==1 && (a.pose==2 || a.side)?17:10))/42);
                    At(d,23,0,scale,k==-1?9:17);
                    Shape(d,"M-11,0 C-16,-45 20,-60 15,-25 Q12,-9 4,8Z",ice,edge,1.3);
                    Shape(d,"M-6,-1 C-7,-26 11,-44 9,-25 Q5,-6 0,2Z",rose);
                    Shape(d,"M-8,-13 Q-4,-34 7,-37",null,0xFFFFFF,1.5);End(d);
                }
                if(t==23)
                {
                    Shape(d,"M21,0 C21,-10 34,-16 24,-27 Q26,-36 32,-30 Q39,-22 37,-18 Q43,-19 46,-24 Q57,-22 48,-15 Q42,-10 38,-10 L33,5Z",gold,0xA56428,1.2);
                    Shape(d,"M34,5 Q48,-3 56,2 Q56,12 45,19Z",mint,edge);
                }
                if(t==14){Dot(d,36,-3,15,15,coffee,0x794522);Dot(d,36,-3,9,9,rose);}
                d.Pop();
            }
            if(t==12){
                for(int k=-2;k<=2;k++){
                    At(d,k*17,-12+4*k*k,.87-Math.Abs(k)*.08,k*23);
                    Shape(d,"M-13,4 Q0,-27 13,4Z",gold,0xAE6826,1.3);End(d);
                }
            }
            Shape(d,"M-51,28 C-46,2 -27,-12 0,-12 C27,-12 46,2 51,28 Q32,11 4,10 Q-30,10 -51,28Z",fur,edge,.85);
            Shape(d,"M-41,10 Q-21,-11 11,-8",null,0xFFF9DF,1.2);
            d.PushTransform(new TranslateTransform(mark.offset,0));
            d.PushTransform(new ScaleTransform(a.side?.88:1,1));
            if(t==22){
                Shape(d,"M-35,13 Q-24,-7 0,4 Q21,-9 37,13 Q0,6 -35,13",ice);
                Shape(d,"M-12,6 Q1,-2 12,6 Q10,13 1,17 Q-9,12 -12,6Z",gold,0xBA7027);
            }
            else if(t==12 || t==23){
                Shape(d,"M-25,9 L-19,19 -13,8 M14,8 L20,18 26,9",ice,edge);
                Dot(d,0,5,13,6,t==12?leaf:gold,edge);Dot(d,-5,4,1.3,1.3,B(edge));Dot(d,5,4,1.3,1.3,B(edge));
            }
            else{
                Dot(d,0,6,11,6,ice);Dot(d,0,3,3.1,2.1,B(t==20?0xB54F6C:0x503D4E));
                Shape(d,"M-5,6 Q-2,9 0,5 Q3,9 5,6",null,0x684756,1);
            }
            for(int i=-1;i<2;i+=2){
                Dot(d,i*18,3,2.9,3.2,B(0x312939));Dot(d,i*18-.7,2,.9,.9,snow);
                Dot(d,i*26,7,4.5,1.8,rose);
            }
            d.Pop();d.Pop();
            if(t==11)Flower(d,shore,7,.77);
            d.Pop();
            End(d);
        }
        static void Crown(DrawingContext d,int t,bool cap)
        {
            if(t==9){
                Shape(d,"M-34,3 L-41,-20 Q-5,-37 35,-23 L30,2 Q0,-5 -34,3Z",ice,0x537F9C,1.25);
                Shape(d,"M-35,-4 Q-5,-12 31,-6",null,0x318E9F,3.2);
                Shape(d,"M-4,-25 H2 V-20 H7 V-14 H2 V-9 H-4 V-14 H-9 V-20 H-4Z",berry);
            }
            if((t==10 || t==17) && cap){
                At(d,-32,3,1,-14);Dot(d,0,0,12,12,B(t==10?0x18569D:0x15554B),0xFFEDA6);Helix(d,1);End(d);
            }
            if(t==13){
                Shape(d,"M15,-5 L47,-14",null,0xBE6D35,2);Flower(d,22,1,1.28);Flower(d,38,7,.76);
                Shape(d,"M38,11 L44,27 42,30 M42,10 L49,23",null,0xD7A042,1.6);
                Dot(d,42,31,2.8,2.8,rose);Dot(d,49,24,2.8,2.8,gold);
            }
            if(t==15){
                Shape(d,"M-38,0 C-45,-23 -16,-32 7,-27 Q43,-26 41,-4 L21,0 Q-9,-7 -38,0Z",mint,0x335741,1.3);
                Shape(d,"M-35,-6 Q0,-14 32,-6 L34,0 Q0,-4 -35,2Z",coffee,0x713E18);
                Dot(d,-16,-12,9,11,coffee,0xFFE5A9);Shape(d,"M-13,-22 C-23,-14 -9,-9 -19,-3",null,0xFFE8B2,1.5);
            }
            if(t==16){Dot(d,-27,1,11,11,lavender,0x573B8B);Shape(d,"M-38,3 Q-56,18 -25,5 Q-4,-6 -17,-7",null,0xFFDA75,3);Star(d,-8,-9,.47);}
            if(t==18){At(d,-39,19,.74,-30);Dot(d,0,0,12,12,B(0x222550),0x76FAE8);Shape(d,"M-6,-3 L-10,2 -5,5 M5,-3 L10,2 5,5 M-2,8 L2,-8",null,0x76FAE8,2);End(d);}
            if(t==19)Star(d,0,0,.55);
            if(t==24){At(d,0,-9,.94);Dot(d,0,0,11,11,sky,0xCAF2F8);Flake(d,.96);End(d);}
            if(t==25){
                Shape(d,"M-5,-12 C-30,-21 -41,-10 -44,6 C-66,-4 -43,-45 -3,-29 L11,-16Z",berry,0x9C3A47);
                Shape(d,"M-7,-22 Q-28,-29 -42,-12",null,0xF7B197,2);
                Shape(d,"M-33,3 Q-31,-30 4,-25 Q29,-23 31,4 L0,-1Z",ice,0x58708A,1.2);
                Shape(d,"M-35,2 Q-10,-8 34,1 L34,8 Q2,0 -34,9Z",gold,0xBA7336);
                Star(d,0,-5,.93);
            }
            if(t==26 && cap){
                Shape(d,"M-37,-5 C-38,-27 -11,-31 12,-29 Q35,-28 36,-6Z",mint,0x315F46,1.3);
                Shape(d,"M-34,-12 Q1,-19 35,-11 L34,-5 H-35Z",coffee);
                Shape(d,"M-27,-6 Q-54,-14 -42,-36 Q-22,-33 -27,-6Z",gold,0xAD702F);
                Shape(d,"M-43,-32 L-27,-6",null,0xFFFAE4,1.2);
                Shape(d,"M-49,0 Q-7,-16 48,-3 Q34,10 0,5 Q-32,11 -49,0Z",mint,0x2C6343,1.25);
            }
            if(t==27){
                Shape(d,"M-32,-4 C-56,-4 -44,-36 -22,-32 Q-5,-53 15,-34 C40,-39 51,-12 32,-4 L30,6 H-31Z",ice,0x9F796C,1.1);
                Shape(d,"M-31,-6 Q0,-14 31,-6 L32,7 Q0,0 -32,7Z",ice,0xB6998F);
                Shape(d,"M-30,2 Q0,-4 31,2",null,0xC4552D,3);
                Dot(d,0,-5,6,6,gold,0xA76523);
            }
            if(t==28){
                Shape(d,"M-21,6 L-28,-15 -11,-9 0,-29 11,-9 28,-15 21,6 Q0,2 -21,6Z",gold,0x915520);
                Shape(d,"M-21,2 Q0,-2 21,2",null,0xFFF6B5,1.4);
                Dot(d,0,-8,5,7,sky,0xFFF6B5);Dot(d,-27,-16,3,3,gold);Dot(d,27,-16,3,3,gold);
            }
        }
        static void Cloth(DrawingContext d,int t)
        {
            if(t==9){
                At(d,-25,18,.82,-12);
                Shape(d,"M-11,-7 H12 V8 H-11Z",ice,0x266585);Dot(d,-5,-1,3,3,mint);
                Shape(d,"M-9,6 Q-5,0 -2,6 M1,-2 L9,-2 M1,2 L7,2",null,0x267997,1.35);End(d);
            }
            if(t==10 || t==17){
                At(d,-36,3,.84,-8);Dot(d,0,0,11,11,B(t==10?0x225E9C:0x226455),0xCDF9F9);
                if(t==10)Helix(d,.81);
                else{Shape(d,"M-6,-1 L-3,-6 5,-2 3,5 -4,4Z M-4,4 L5,-2",null,0xE3FFFC,1.1);
                     Dot(d,-6,-1,2.8,2.8,rose);Dot(d,-3,-6,2.8,2.8,leaf);Dot(d,5,-2,2.8,2.8,gold);Dot(d,3,5,2.8,2.8,sky);}
                End(d);
            }
            if(t==13){
                Shape(d,"M-24,15 Q0,23 24,15 L24,27 Q0,33 -24,27Z",gold,0xA9534E);
                Shape(d,"M-24,21 Q0,27 24,21",null,0xBC4F79,3);
                Flower(d,-31,18,.79);Flower(d,27,18,.67);
            }
            if(t==15 || t==27){
                At(d,0,t==15?2:1,t==15?.85:.78);
                Shape(d,"M-17,7 L-16,14 -28,43 Q0,49 28,43 L16,14 17,7 Q0,15 -17,7Z",t==15?mint:coffee,0x674C29);
                Shape(d,"M-18,26 Q0,31 18,26 L17,40 H-16Z",t==15?B(0x23624A):B(0x96411B),0xFFE3AF,.8);
                if(t==15){
                    Shape(d,"M8,24 Q20,22 12,31 L7,30 M-10,23 H10 Q10,37 0,36 Q-10,37 -10,23",ice,0x5C4536);
                    Shape(d,"M-4,20 Q-8,17 -4,15 M2,21 Q-2,18 2,16",null,0xF8F2E4,1.3);
                }else{
                    Shape(d,"M0,37 L0,18",null,0xFFC05B,1.8);
                    for(int k=0;k<3;k++){Dot(d,-4,21+k*5,3,2,gold);Dot(d,4,21+k*5,3,2,gold);}
                }
                End(d);
            }
            if(t==19){Shape(d,"M13,-5 L25,-11 17,21 11,16 5,21Z",sky,0xBEEFFF,.9);Star(d,17,1,.55);}
            if(t==28){Star(d,-34,8,.71);Star(d,31,9,.52);}
        }
    }
}
