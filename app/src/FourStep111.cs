using System;
using System.Windows;
namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        // Values in the 192 x 208 art space. Keep the same distance per cycle
        // for all suits. A heavy cape spends longer in support and swings
        // closer to the ground, a short skirt leaves more room to lift.
        struct Walk111
        {
            public readonly double support,front,rear,roll,bend;
            public Walk111(double stance,double wrist,double hock,double toe,double knee)
            {support=stance;front=wrist;rear=hock;roll=toe;bend=knee;}
        }
        static Walk111 WalkStyle111(int theme)
        {
            switch(theme){
                case  5:return new Walk111(8.55,13.2,10.9,1.07,1.08); // strawberry
                case 13:return new Walk111(9.25,10.7, 8.9, .78, .69); // kimono
                case 15:return new Walk111(8.80,12.0,10.6, .95, .87); // cafe
                case  6:return new Walk111(8.75,12.8,10.0,1.00, .96); // moon
                case 24:return new Walk111(9.05,11.7, 9.1, .87, .81); // frost mage
                case  8:return new Walk111(8.95,11.5, 9.7, .93, .90); // snow prince
                case 25:return new Walk111(9.40,10.5, 8.7, .74, .74); // knight
                default:return new Walk111(8.65,12.3,10.3,1.02,1.00); // aurora
            }
        }
        struct Limb111
        {
            public double hip,ankle,sole,angle,bend,width;
        }
        static Limb111 Place111(int theme,int cut,int phase,int between,bool near,bool hind,int fold)
        {
            Walk111 style=WalkStyle111(theme);
            // Near hind, near fore, far hind, far fore. Contralateral paws
            // are half a cycle apart. Both ends retain at least one support.
            double beat=((phase+(near?0:8)+(hind?0:12))&15)+between*.25;
            double stride=Cycle103(cut),stance=style.support+(hind?-.12:.12);
            double dx=stride*(stance*.5-beat)/16;
            double lift=0,angle=0;
            // While planted the heel is fixed. The joint yields under the
            // weight, then the hind hock extends just before the push.
            double bend=(hind?1.8:-1.5)*Ramp102(beat/1.4)*(1-Ramp102((beat-1.4)/3.6));
            if(beat>stance){
                // Smoothly leave the trailing position, pass the opposite
                // foot with the wrist folded, then open the toes to land.
                // Both contact velocities equal the negative travel speed.
                double q=(beat-stance)/(16-stance),s=Math.Sin(Math.PI*q),c=Math.Cos(Math.PI*q);
                dx+=stride*q*q*(3-2*q);
                double arc=s*s*(1+.54*c*c);
                lift=(hind?style.rear:style.front)*arc*(1+(hind?.19:.10)*c);
                angle=style.roll*arc*(hind?3.5+18*c:6.5+24*c)*(Math.PI/180);
                bend=(hind?4.7:-4.1)*arc*(1+(hind?.25:-.18)*c);
            }
            // Stop over the same planted paws that are used when departing.
            double f=fold*.125;
            dx+=((near?5.3:-5.3)-dx)*f;
            double station=hind?(cut==5?82:cut==8?79:77):(cut==5?129:cut==8?127:124);
            double level=near?199:hind?197:196;
            return new Limb111{
                hip=station+(hind?4:-4)+(near?-1.5:1.5),
                ankle=station+dx,sole=level-lift*(1-f),angle=angle*(1-f),
                bend=style.bend*bend*(1-f),width=(near?.91:.84)*(hind?1:.97)
            };
        }
        // Centre of the painted toe pad, including its roll about the ankle.
        // Touch and ground feedback use exactly the same path as the pixels.
        internal static Point Foot111(int theme,int phase,int between,bool near,bool hind,int fold=0)
        {
            Limb111 p=Place111(theme,ClassicCut(theme),phase,between,near,hind,fold);
            double c=Math.Cos(p.angle),s=Math.Sin(p.angle),x=3*p.width;
            return new Point(p.ankle+c*x-s*3,p.sole-8+s*x+c*3);
        }
    }
}
