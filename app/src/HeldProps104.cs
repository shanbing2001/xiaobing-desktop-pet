using System;
using System.Windows;
using System.Windows.Media;
namespace Xiaobing {
    internal static partial class DressedProps {
        static readonly Geometry melon104=Path("M-23,-4 Q-19,17 0,17 Q19,17 23,-4Z"),
            rice104=Path("M-19,7 Q-14,-5 -6,-15 Q0,-22 7,-14 Q14,-5 19,7 Q23,16 11,17 H-12 Q-23,16 -19,7Z");
        static bool Extras104(DrawingContext d,int r,int c,Sprites.ClassicFit fit,double up,double beat){
            double sway=Math.Sin(beat),fall=.5-.5*Math.Cos(beat);
            bool laptop=fit.cut==2;
            switch(r){
                case 28:
                    Put104(d,laptop?43:94,laptop?159:170-20*up,-9*sway,.85);
                    d.DrawGeometry(berry,Stroke(leaf104,4),melon104);
                    for(int i=-1;i<=1;i++)Dot(d,navy,i*9,3-i*i,1.2);
                    End104(d);return true;
                case 29:
                    Leaf104(d,25+11*fall,57+112*fall,100*sway,honey);
                    Leaf104(d,160-4*sway,109+40*sway,-50*sway,cream104);return true;
                case 30:
                    Put104(d,37,170-2*up,8*sway,.84);
                    Dot(d,frost,0,10,16,rim104);Dot(d,white,0,-12,12,rim104);
                    Dot(d,navy,4,-12,1.65);Dot(d,navy,-5,-12,1.65);
                    Line(d,line,0,-9,8,-7);Line(d,band,-10,-2,10,-2);
                    Line(d,band,5,-2,11,8);Dot(d,red104,0,-26,5);End104(d);return true;
                case 32:
                    if(!laptop)return false;
                    // The laptop is already painted into the programmer's coat.
                    Keys104(d,74,176,beat*4);
                    Line(d,mint104,78,169,83+14*fall,169);
                    return true;
                case 33:case 41:
                    if(!laptop || (r==41 && c<4))return false;
                    Put104(d,89,158,-4+4*sway,.73);
                    d.PushTransform(new TranslateTransform(-94,-169));Book(d,up);d.Pop();End104(d);return true;
                case 35:
                    if(c<3 || c==3)return false;
                    for(int j=0;j<2;j++){
                        double x=j==0?26:163,y=j==0?68:52;
                        double radius=7+11*(j==0?fall:1-fall);
                        for(int i=0;i<8;i++){
                            double a=i*.7854+beat*.18;
                            Line(d,i%2==0?spark104:mint104,x+radius*.55*Math.Cos(a),y+radius*.55*Math.Sin(a),
                                x+radius*Math.Cos(a),y+radius*Math.Sin(a));
                        }
                    }return true;
                case 39:
                    if(c<3)return false;
                    for(int j=0;j<3;j++)Shine104(d,j==0?22:155+7*j,51+26*j+9*sway,.82+.2*Math.Cos(beat+j),gold);
                    return true;
                case 40:
                    if(c<3){
                        Put104(d,fit.x+3,Math.Min(167,fit.y+48-11*fall),-10*up);
                        Box(d,sky,rim104,-12,-12,24,27,5);
                        Box(d,ice104,null,-9,-5,18,16,2);
                        Line(d,light,-8,-7,-8,6);
                        d.DrawEllipse(null,rim104,new Point(14,0),4,8);End104(d);
                    }
                    return true;
                case 43:
                    if(c<3)return false;
                    Put104(d,126,174,6*sway);
                    d.DrawGeometry(PlayArt.Ink("#9DC9ED"),rim104,Path("M-26,7 Q-4,-33 28,-24 Q51,-12 40,17 Q18,24 -32,20Z"));
                    d.DrawGeometry(null,light,Path("M-26,10 Q0,-25 27,-20"));
                    Crystal104(d,14,1,.72,15);End104(d);return true;
                case 53:
                    Put104(d,36,149,10*sway);
                    Line(d,line,0,-31,0,24);
                    d.DrawEllipse(berry,line,new Point(0,0),15,18);
                    d.DrawEllipse(null,line,new Point(),8,18);
                    Box(d,gold,line,-7,-21,14,6);Box(d,gold,line,-7,15,14,5);Line(d,band,0,24,0,34);
                    End104(d);return true;
                case 54:
                    Put104(d,fit.x+5,169-22*up,-7*sway,.88);
                    d.DrawGeometry(white,edge,rice104);Box(d,navy,null,-6,1,12,16,1);
                    Dot(d,berry,0,-7,4.1);End104(d);return true;
                case 57:
                    Icon(d,5,fit.x+4,fit.y+44-7*up,39-7*fall,8*sway);return true;
                case 59:
                    Put104(d,39+8*sway,166-7*fall,-4*sway,.88);
                    Dot(d,sky,0,0,23,rim104);
                    Box(d,frost,rim104,-16,-21,32,6,2);
                    Icon(d,7,3*sway,1,33,8*sway);
                    Bubble104(d,10,-9,3,ice104);End104(d);return true;
                case 61:
                    Put104(d,146,165+2*sway,6*sway,.93);
                    Dot(d,honey,0,9,14,line);
                    for(int j=-1;j<=1;j+=2)Dot(d,honey,j*11,-17,6,line);
                    Dot(d,cream104,0,-8,14,line);
                    Dot(d,brown104,0,-4,2.8);Dot(d,navy,-6,-10,1.7);Dot(d,navy,6,-10,1.7);
                    Heart(d,0,9,0,.5);End104(d);return true;
                case 62:
                    Icon(d,1,157+6*sway,75+30*sway,35+5*Math.Cos(beat*3),19*sway);return true;
                case 95:
                    Put104(d,34,109+16*sway,-14);
                    d.DrawGeometry(null,light,Path("M-21,-9 H8 Q19,-9 14,-17 Q10,-21 6,-15 M-17,0 H22 M-12,9 H5 Q17,9 12,15 Q10,18 5,14"));End104(d);return true;
            }
            return false;
        }
        static readonly Brush red104=PlayArt.Ink("#CA4E53");
    }
}
