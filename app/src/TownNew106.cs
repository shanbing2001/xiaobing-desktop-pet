using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // These effects use the activity clock, including during a tour or a
    // panorama export. They don't own a timer or store any simulation state.
    internal static class TownNew106
    {
        internal static void Back(DrawingContext d,int zone,int id,double u,double phase,double fade,double x,double y,bool calm,int suit)
        {
            if(zone<6 || id<40 || fade<=0)return;
            d.PushOpacity(fade);
            TownProps.Behind106(d,id,u,phase,x,y-8,calm,suit);
            d.Pop();
        }
        internal static void Front(DrawingContext d,int zone,int id,double u,double phase,double fade,double x,double y,bool calm,int suit)
        {
            if(zone<6 || id<40 || fade<=0)return;
            d.PushOpacity(fade);
            TownProps.Detail106(d,id,u,phase,x,y-8,calm);
            d.Pop();
        }
    }

    internal static partial class TownProps
    {
        static readonly Brush deep106=G100(0x16526D,0x121E49),
            frame106=G100(0xF3FCFF,0x8EBBD4,23), blush106=G100(0xFFF6EC,0xF47C9C),
            shore106=G100(0x46B9D5,0xACF1DE), dune106=G100(0xFFF1B8,0xECAB60),
            sand106=G100(0xFDDA92,0xD48B55,24), night106=G100(0x142746,0x283563),
            moonlight106=Shadow(0xFFE68D), pinkLight106=Shadow(0xFFB4DC),
            snowcap106=G100(0xFFFFFD,0xACDDED);
        static readonly Pen froth106=Stroke(Paint(0xFFFDF6),2.6), mist106=Stroke(Paint(0xC5FFFF),1.3),
            sandEdge106=Stroke(Paint(0xB56944),1.5), lavender106=Stroke(Paint(0x9888D4),1.35),
            signal106=Stroke(Paint(0x8EFBD6),2.15);
        static readonly Geometry bean106=Shape("M-4,-4 C-14,4 -3,13 4,5 C13,-5 3,-12 -4,-4Z"),
            steam106=Shape("M0,0 C-8,-7 7,-11 1,-18"),
            foam106=Shape("M0,-3 C-7,-9 -22,-3 0,4 C22,-3 7,-9 0,-3Z"),
            shoreLine106=Shape("M-25,5 Q43,-6 95,13 T192,26 Q251,47 301,34 T419,27 Q498,26 559,40"),
            surf106=Shape("M82,6 Q134,-6 194,16 T316,34 Q373,27 426,42 Q399,49 386,66 Q373,97 336,96 Q304,95 279,105 Q231,119 207,101 Q175,102 162,77 Q150,53 122,46 Q96,37 82,6Z"),
            foamEdge106=Shape("M419,44 Q399,49 386,66 Q373,97 336,96 Q304,95 279,105 Q231,119 207,101 Q175,102 162,77 Q150,53 122,46 Q96,37 82,6"),
            carriagePane106=Shape("M52,65 H166 V140 H145 V139 H34 L28,123 Q41,112 52,65Z"),
            gull106=Shape("M-14,0 Q-6,-4 0,3 Q7,-5 14,-3 Q7,-7 0,0 Q-6,-7 -14,0Z"),
            sandDoor106=Shape("M-10,0 V-14 A10,10 0 0 1 10,-14 V0Z"),
            tower106=Shape("M-20,0 L-14,-53 H14 L20,0Z"),
            cloudStep106=Shape("M-62,0 Q-62,-9 -45,-10 Q-39,-15 -28,-10 Q-12,-18 0,-11 Q17,-16 31,-9 Q47,-15 51,-6 Q67,-5 60,5 Q56,12 42,11 Q29,19 15,14 Q-5,22 -20,13 Q-35,19 -44,11 Q-60,14 -62,0Z"),
            starCurve106=Shape("M426,100 Q510,164 399,202 Q347,210 311,244");

        static double Wrap106(double t){return t-Math.Floor(t);}
        static double Pulse106(double t){return .5-.5*Math.Cos(Math.PI*2*t);}
        internal static void Behind106(DrawingContext d,int id,double u,double phase,double x,double y,bool calm,int suit)
        {
            double t=calm?u*.45:u;
            switch(id){
                case 40:Scope106(d,t);break;
                case 41:case 58:Scan106(d,id==58,t);break;
                case 42:case 43:case 44:Display106(d,id,u,calm);break;
                case 45:
                    d.DrawEllipse(moonlight106,null,new Point(x,y-34),95,56);
                    for(int k=0;k<3;k++){
                        double q=Wrap106(t*.44+k/3.0);
                        d.PushOpacity(.64*Pulse106(q));
                        d.PushTransform(new TranslateTransform(x+(k==0?-1:1)*(68+26*q),y-35-52*q));
                        d.PushTransform(new RotateTransform(45*Math.Sin(4*q+k)));
                        d.DrawGeometry(caramel,coffeeEdge,bean106);Line(d,stitch,-3,5,3,-5);d.Pop();d.Pop();d.Pop();
                    }
                    break;
                case 46:case 47:case 48:Blossom106(d,id,u,phase,x,y,calm);break;
                case 49:
                    for(int k=0;k<3;k++){
                        double sx=k==0?116:k==1?163:388,sy=k==0?281:k==1?301:256;
                        d.PushTransform(new TranslateTransform(sx,sy));
                        d.PushTransform(new RotateTransform(k*38-35));
                        d.PushTransform(new ScaleTransform(.49,.49));
                        d.DrawGeometry(k==0?blush106:k==1?cloud100:gold100,sandEdge106,lip100);
                        for(int j=-2;j<=2;j++)Line(d,stitch,0,15,j*9,-9+Math.Abs(j)*3);
                        d.Pop();d.Pop();d.Pop();
                        Spark(d,sx+9,sy-8,.23+.55*Pulse106(.55*t+k*.31));
                    }
                    break;
                case 50:Castle106(d,u,t,x+141,y);break;
                case 51:Surf106(d,u,phase,x,y,calm,suit);break;
                case 52:case 53:case 54:TrainTrip106(d,id,u,t,calm);break;
                case 56:Star106(d,u,phase,calm);break;
                case 57:Moon106(d,t);break;
            }
        }
        internal static void Detail106(DrawingContext d,int id,double u,double phase,double x,double y,bool calm)
        {
            double t=calm?u*.45:u;
            if(id==51){
                // Only the foam outside the feet is in the foreground.
                for(int side=-1;side<=1;side+=2){
                    double r=Pulse106(t*.92+.25*side);
                    d.DrawEllipse(ice,null,new Point(x+side*(38+7*r),y+6),12+4*r,1.5);
                }
            }
            if(id==57 || id==49){
                for(int j=0;j<4;j++){
                    double q=Wrap106(.46*t+j*.25);
                    d.PushOpacity(Pulse106(q));
                    Spark(d,x+(j%2==0?1:-1)*(68+18*q),y-25-47*q,.39+.35*Pulse106(q));
                    d.Pop();
                }
            }
        }

        // The specimen comes into focus under the reticle. The cells drift
        // independently and stay clipped to the circular optical field.
        static void Scope106(DrawingContext d,double t)
        {
            d.PushTransform(new TranslateTransform(426,171));
            d.DrawEllipse(cool,null,new Point(2,8),93,83);
            Dot(d,frame106,0,0,68,edge);Dot(d,deep106,0,0,62,thin100);
            d.PushClip(new EllipseGeometry(new Point(),60,60));
            for(int i=-2;i<=2;i++){
                d.PushOpacity(.18);Line(d,starline,-62,i*20,62,i*20);Line(d,starline,i*20,-62,i*20,62);d.Pop();
            }
            double focus=Town95.Smooth(t/1.28);
            for(int i=0;i<9;i++){
                double a=i*2.399,b=i==0?0:23+4*i;
                double cx=b*Math.Cos(a)+4*Math.Sin(t*.81+i),cy=b*Math.Sin(a)+3*Math.Cos(t*1.03+i);
                double r=(i==0?16:7+i%4*2)+2*(1-focus);
                Brush dye=i%3==0?blush106:i%3==1?tide100:gold100;
                d.DrawEllipse(neon100,null,new Point(cx,cy),r*2,r*2);
                d.PushOpacity(.64+.27*focus);Dot(d,dye,cx,cy,r,starline);d.Pop();
                d.PushOpacity(.22+.78*focus);
                Dot(d,i%3==0?plum100:pewter100,cx+r*.15,cy+1,.49*r);
                Dot(d,dye,cx+r*.26,cy-1,.18*r);Dot(d,snow,cx-.45*r,cy-.46*r,1.55);
                Dot(d,milkfoam,cx-.52*r,cy+.41*r,1);d.Pop();
            }
            d.Pop();
            for(int i=0;i<28;i++){
                double a=i*Math.PI/14,b=i%7==0?49:57;
                Line(d,i%7==0?sun100:starline,b*Math.Cos(a),b*Math.Sin(a),60*Math.Cos(a),60*Math.Sin(a));
            }
            Dot(d,null,0,0,21+9*(1-focus),stitch);d.Pop();
        }
        static void Scan106(DrawingContext d,bool secret,double t)
        {
            d.PushTransform(new TranslateTransform(427,171+3*Math.Sin(t*1.7)));
            d.DrawEllipse(cool,null,new Point(2,6),106,84);
            d.DrawDrawing(Diagram100(secret));
            if(secret){
                for(int k=0;k<6;k++)Spark(d,-69+27*k,-58-8*Pulse106(.35*t+.17*k),.3+.66*Pulse106(.7*t+.31*k));
            }else{
                int k=(int)(t/.96)%5;
                double x=112*(-.33+.16*k),y=-27+67*(.52+.19*Math.Sin(k*2.71)),p=Wrap106(t/.96);
                d.PushOpacity(Pulse106(p));Dot(d,null,x,y,13+7*p,stitch);
                d.DrawEllipse(neon100,null,new Point(x,y),33,33);d.Pop();
            }
            d.PushOpacity(.66);
            double cy=-26+64*Pulse106(.31*t);
            d.DrawEllipse(neon100,null,new Point(0,cy),63,9);
            Line(d,mist106,-59,cy,59,cy);d.Pop();d.Pop();
        }

        static DrawingGroup code106,fixed106;
        static DrawingGroup Debug106(bool ok)
        {
            if((ok?fixed106:code106)!=null)return ok?fixed106:code106;
            var g=new DrawingGroup();
            using(var c=g.Open()){
                T100(c,"def  hello():",8,12,10,pink);
                T100(c,ok?"    print('fox')":"    print('fox'",8,27,10,ice);
                R100(c,ok?mint:coral100,8,45,89,1.4);
                T100(c,ok?"✓  fox":"!  missing  ')'",9,49,10,ok?mint:gold);
                if(ok){Line(c,signal106,95,52,100,57);Line(c,signal106,100,57,109,47);}
            }
            g.Freeze();if(ok)fixed106=g;else code106=g;return g;
        }
        static void Display106(DrawingContext d,int id,double u,bool calm)
        {
            d.PushTransform(new TranslateTransform(id==42?378:357,76));
            R100(d,id==42?deep106:night106,0,0,128,70,3);
            for(int j=0;j<3;j++)Dot(d,j==0?coral:j==1?gold:mint,6+6*j,7,1.6);
            if(id==42){
                for(int j=0;j<3;j++)Line(d,thread,10,22+20*j,118,22+20*j);
                double oldX=0,oldY=0;
                for(int k=0;k<6;k++){
                    double p=Town95.Smooth((u-.31*k)/.66),h=(16+k*4+6*Math.Sin(k*2.1))*p;
                    double x=18+18*k,y=61-h;
                    R100(d,k%2==0?mint:sky,x-5,y,10,h,1.6);
                    if(k>0 && p>0)Line(d,stitch,oldX,oldY,oldX+18*p,oldY+(y-5-oldY)*p);
                    if(p>0)Dot(d,gold,x,y-5,p*2.6);
                    oldX=x;oldY=y-5;
                }
            }else if(id==43){
                double progress=Math.Min(8,u*1.96);
                for(int j=0;j<8;j++){
                    double x=9+7*(j%4),y=15+6.5*j,w=70+(j%3)*8,p=Desktop.Clamp(progress-j,0,1);
                    if(p<=0)continue;
                    R100(d,j%2==0?pink:lilac,x,y,Math.Min(14,p*w),3,1);
                    if(p*w>17)R100(d,sky,x+17,y,Math.Min(26,p*w-17),3,1);
                    if(p*w>46)R100(d,j%3==0?gold:mint,x+46,y,p*w-46,3,1);
                    if(p<1 || j==7){d.PushOpacity(calm?.8:.45+.55*Pulse106(1.6*u));R100(d,cream,x+w*p+1,y-1,1.8,6,.7);d.Pop();}
                }
            }else{
                double q=Town95.Smooth((u-2.22)/.33);
                d.PushOpacity(1-q);d.DrawDrawing(Debug106(false));d.Pop();
                d.PushOpacity(q);d.DrawDrawing(Debug106(true));d.Pop();
                if(q<1){d.PushOpacity(.44+.5*Pulse106(u*(calm?.53:1.3)));R100(d,coral,79,28,2,13);d.Pop();}
            }
            d.Pop();
        }
        static void Latte106(DrawingContext d,double u,Point l,Point r)
        {
            double x=Desktop.Clamp((l.X+r.X)*.5,-16,16),y=Desktop.Clamp((l.Y+r.Y)*.5,-16,15);
            d.PushTransform(new TranslateTransform(x,y+2));
            Dot(d,null,19,-1,9,handle);Box(d,mint,edge,-20,-17,40,34,9);
            d.DrawEllipse(caramel,coffeeEdge,new Point(0,-16),20,7);
            d.PushTransform(new TranslateTransform(0,-16));d.DrawGeometry(milkfoam,null,foam106);d.Pop();
            d.DrawGeometry(chocolate,null,bean106);Line(d,print,-3,5,3,-5);
            for(int k=0;k<2;k++){
                double p=Wrap106(u*.81+k*.5);
                d.PushOpacity(.72*Pulse106(p));
                d.PushTransform(new TranslateTransform(-6+12*k+2*Math.Sin(5*p),-20-7*p));
                d.DrawGeometry(null,milk,steam106);d.Pop();d.Pop();
            }
            d.Pop();
        }


        static void Petal106(DrawingContext d,double x,double y,double r,double angle,Brush hue)
        {
            d.PushTransform(new TranslateTransform(x,y));
            d.PushTransform(new RotateTransform(angle));
            d.PushTransform(new ScaleTransform(r*(.72+.26*Math.Cos(angle*.036)),r));
            d.DrawGeometry(hue,stitch,petal100);
            d.Pop();d.Pop();d.Pop();
        }
        static void Blossom106(DrawingContext d,int id,double u,double phase,double x,double y,bool calm)
        {
            double t=calm?u*.44:u;
            if(id==46){
                for(int k=4;k>=0;k--){
                    double t0=t-.12*k,earlier=Math.Max(0,u-.07*k);
                    double px=Lead106(id,earlier,phase,calm)+11*Math.Cos(t0*3.34),
                        py=101+17*Math.Sin(t0*3.7)-2*k;
                    d.PushOpacity(1-k*.18);
                    if(k==0)d.DrawEllipse(pinkLight106,null,new Point(px,py),28,28);
                    Petal106(d,px,py,1.7-.22*k,51*t0+51*k,blush106);d.Pop();
                }
            }else if(id==47){
                // Approach alternately from each side. The basket blossoms
                // open on the same clock in Held100, above the sprite.
                for(int k=0;k<5;k++){
                    double p=Desktop.Clamp((u-.61*k)/1.35,0,1);
                    if(p==0 || p==1)continue;
                    double cx=x+(k%2==0?-1:1)*(157-125*p+17*Math.Sin(5*p)),
                        cy=y-195+147*p+18*Math.Sin(4*p);
                    d.PushOpacity(Town95.Smooth(p*6)*Town95.Smooth((1-p)*4));
                    d.DrawEllipse(pinkLight106,null,new Point(cx,cy),24,24);
                    d.PushTransform(new RotateTransform(p*167,cx,cy));
                    Daisy(d,cx,cy,1.2,k%2==0?pink:milkfoam);d.Pop();d.Pop();
                }
            }else{
                for(int k=0;k<(calm?4:9);k++){
                    double p=Wrap106(t*.63+k*.29),sgn=k%2==0?1:-1;
                    d.PushOpacity(.85*Pulse106(p*.8+.1));
                    Petal106(d,x+sgn*(64+p*63)+18*Math.Cos(t*3+k),y-13-p*139+8*Math.Cos(6*p+k),
                        .73+.3*Math.Sin(4*p+k),k*80+230*p,k%2==0?rose:blush106);
                    d.Pop();
                }
            }
        }
        static void Coast106(DrawingContext d,double t)
        {
            // Keep the glints on the water. The foam line rolls in and
            // dissolves, rather than translating the entire coastline.
            for(int i=0;i<13;i++){
                double a=Wrap106(.41*t+i*.273);
                double x=87+(i*83%285)+a*21,y=175+Math.Sin(i*35+t*.76)*15;
                d.PushOpacity(Pulse106(a));Spark(d,x,y,.22+.43*Pulse106(a));d.Pop();
            }
            for(int i=0;i<2;i++){
                double a=Wrap106(.23*t+i*.5);
                d.PushOpacity(Pulse106(a)*.79);
                d.PushTransform(new TranslateTransform(94,176+22*a));
                d.PushTransform(new ScaleTransform(.57,.89));
                d.DrawGeometry(null,froth106,shoreLine106);d.Pop();d.Pop();d.Pop();
            }
            for(int i=0;i<3;i++){
                double p=Wrap106(.058*t+.78+i*.065),x=117+p*341,y=58+i*11+9*Math.Sin(7*p+i*.5);
                d.PushOpacity(.77*Town95.Smooth(Math.Min(1-p,p)*7));
                d.PushTransform(new TranslateTransform(x,y));
                d.PushTransform(new ScaleTransform(.66+i*.13,.42+1.02*Pulse106(t*.66+i*.19)));
                d.DrawGeometry(pewter100,null,gull106);d.Pop();d.Pop();d.Pop();
            }
        }
        static void Turret106(DrawingContext d,double x,double y,double s,double h)
        {
            // Reveal each layer through the sand, preserving the proportions
            // of its windows, brickwork and parapet.
            if(h<=0)return;
            d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(s,s));
            d.PushClip(new RectangleGeometry(new Rect(-23,-66,46,66)));
            d.PushTransform(new TranslateTransform(0,64*(1-h)));
            d.DrawGeometry(sand106,sandEdge106,tower106);
            for(int j=0;j<3;j++)Line(d,print,-15,-41+j*11,15,-41+j*11);
            for(int j=0;j<4;j++)Line(d,stitch,j%2==1?7:-6,-41+j*11,j%2==1?7:-6,-36+j*11);
            Box(d,bark100,wood,-4,-42,8,12,4);Line(d,stitch,-5,-30,4,-30);
            for(int k=-1;k<=1;k++)Box(d,dune106,sandEdge106,12*k-4,-62,8,11,1);
            Box(d,dune106,sandEdge106,-17,-54,34,7,2);
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
        static void Castle106(DrawingContext d,double u,double t,double x,double y)
        {
            d.PushTransform(new TranslateTransform(x,y));
            d.DrawEllipse(soft,null,new Point(0,5),83,14);
            d.DrawEllipse(sand106,null,new Point(0,1),67,8);
            double left=Town95.Smooth((u-.15)/.91),right=Town95.Smooth((u-.82)/.87),
                keep=Town95.Smooth((u-1.43)/.92),wall=Town95.Smooth((u-.33)/1.05);
            Turret106(d,0,-1,1.36,keep);
            d.PushClip(new RectangleGeometry(new Rect(-45,-45,90,45)));
            d.PushTransform(new TranslateTransform(0,43*(1-wall)));
            Box(d,dune106,sandEdge106,-42,-34,84,39,4);
            for(int k=-2;k<=2;k++)Box(d,dune106,sandEdge106,12*k-4,-41,8,10,1);
            Line(d,sandEdge106,-28,-30,28,-30);Line(d,stitch,-28,-28,28,-28);
            d.DrawGeometry(chocolate,sandEdge106,sandDoor106);d.Pop();d.Pop();
            Turret106(d,-40,1,1.02,left);Turret106(d,40,1,1.02,right);
            for(int k=0;k<18;k++){
                double sx=-59+k*7,sy=2+3*Math.Sin(11*k);
                d.DrawEllipse(k%2==0?biscuit:linen,null,new Point(sx,sy),4+k%4,2+k%4);
            }
            double flag=Town95.Smooth((u-2.23)/.57);
            if(flag>0){
                d.PushOpacity(flag);d.PushTransform(new TranslateTransform(0,-80-13*(1-flag)));
                Line(d,tip,0,0,0,-33);Dot(d,gold,0,-34,2.5);
                for(int j=0;j<13;j++){
                    double dy=-32+Math.Sin(5*t-j*.49)*1.6*j/12;
                    R100(d,j<8?coral:rose,j*2,dy,2.4,14-.75*j);
                }
                Dot(d,cream,7,-27,2.6);d.Pop();d.Pop();
            }
            if(u<2.56){
                double cx=u<.86?-40:u<1.45?40:0;
                for(int i=0;i<9;i++){
                    double p=Wrap106(u*1.7+i*.37);
                    d.PushOpacity(Pulse106(p));
                    Dot(d,i%2==0?caramel:cream,cx+(i%2==0?1:-1)*(15+p*(11+i)),-p*(1-p)*(46+5*i),2-p);d.Pop();
                }
            }else Spark(d,27,-119+3*Math.Sin(t*4),.69+.32*Math.Sin(t*5));
            d.Pop();
        }
        static void Surf106(DrawingContext d,double u,double phase,double x,double y,bool calm,int suit)
        {
            double t=calm?u*.42:u;
            // A single wave spreads in from the existing surf and retreats.
            double height=.95+.10*Pulse106(.58*t);
            d.PushTransform(new TranslateTransform(0,187));
            d.PushTransform(new ScaleTransform(1,height));
            d.PushOpacity(.85);d.DrawGeometry(shore106,null,surf106);d.Pop();
            d.DrawGeometry(null,froth106,foamEdge106);
            d.PushOpacity(.7);d.PushTransform(new TranslateTransform(0,-4));
            d.DrawGeometry(null,mist106,foamEdge106);d.Pop();d.Pop();d.Pop();d.Pop();
            d.DrawEllipse(wash,null,new Point(x,y+2),107,15);
            var step=TownStep105.Chase(51,u,phase,calm?.43:1);
            int cut=Sprites.ClassicCut(suit);
            // Four-paw spray is placed at the individual toe pads in Landings111.
            if(Sprites.FourPaws103(cut))return;
            // Align spray with the distance clock that advances the stride.
            double stride=(cut==0?96:Sprites.Cycle103(cut))*160.0/192;
            for(int k=0;k<2;k++){
                double p=Wrap106(step.Distance*2/stride+.5*k);
                if(step.Direction==0)continue;
                int side=k==0?-1:1;
                d.PushOpacity(Pulse106(p));
                double cx=x+side*25-step.Direction*19*p;
                d.DrawEllipse(null,starline,new Point(cx,y+3),14+p*33,2+p*5);
                for(int i=0;i<(calm?4:9);i++){
                    double ox=side*(5+(23+i*4)*p),oy=-4*p*(1-p)*(16+25*Math.Abs(Math.Cos(i*4)))*(calm?.52:1);
                    Dot(d,i%2==0?ice:sky,cx+ox,y+oy+i%3,(4-.15*i)*(1-.43*p),stitch);
                }
                d.Pop();
            }
        }


        static void Passing106(DrawingContext d,double t,bool calm)
        {
            // Use a common world coordinate for all three panes. The same
            // trees reappear after passing behind the window frames.
            for(int i=0;i<3;i++){
                d.PushTransform(new TranslateTransform(177*i,0));
                d.PushClip(carriagePane106);
                d.PushTransform(new TranslateTransform(-177*i,0));
                for(int layer=0;layer<2;layer++){
                    double spacing=layer==0?62:104,offset=(t*(layer==0?35:103))%(spacing*3);
                    int begin=(int)Math.Floor((45+177*i+offset)/spacing);
                    for(int j=begin;j<begin+4;j++){
                        double x=j*spacing-offset,y=layer==0?155:163;
                        if(x<27+i*177 || x>193+i*177)continue;
                        Pine100(d,x,y,(layer==0?.62:.84)+.11*(j%3),layer==0?leaf:sea);
                    }
                }
                if(!calm){
                    double x=650-(t*138)%764;
                    R100(d,pewter100,x,62,4,84);R100(d,pewter100,x-10,72,26,4);
                }
                d.Pop();d.Pop();d.Pop();
            }
        }
        static DrawingGroup photo106;
        static DrawingGroup Print106()
        {
            if(photo106!=null)return photo106;
            var pic=new DrawingGroup();
            using(var d=pic.Open()){
                Box(d,milkfoam,print,-54,-55,108,112,3);
                d.PushClip(new RectangleGeometry(new Rect(-48,-49,96,82)));
                R100(d,G100(0x4BA1D9,0xFFEDBB),-48,-49,96,82);
                Dot(d,cream,21,-30,11);
                P100(d,pewter100,"M-60,15 L-15,-25 5,-4 23,-14 51,5 V35 H-60Z");
                P100(d,milkfoam,"M-30,-12 L-15,-25 -4,-13 -13,-17 -17,-14 -20,-18Z");
                P100(d,leaf,"M-60,0 Q-11,-10 54,24 V38 H-58Z");
                P100(d,sea,"M-64,33 Q4,1 55,-2 V38 H-64Z");
                for(int k=0;k<5;k++)Pine100(d,-44+20*k,35,k%2==0?.62:.42,ink);
                d.Pop();T100(d,"FOREST   10",-36,36,10,brown);
                d.PushTransform(new TranslateTransform(33,43));d.DrawGeometry(rose,null,foam106);d.Pop();
            }
            pic.Freeze();photo106=pic;return pic;
        }
        static void TrainTrip106(DrawingContext d,int id,double u,double t,bool calm)
        {
            if(id==52){
                for(int i=0;i<3;i++){
                    d.PushClip(new RectangleGeometry(new Rect(54+i*177,65,112,74),4,4));
                    for(int j=0;j<4;j++){
                        double px=610-Wrap106(t*.172+j*.047)*680,py=83+7*Math.Sin(4*t+j)+5*(j%2);
                        d.PushTransform(new TranslateTransform(px,py));
                        d.PushTransform(new ScaleTransform(.47,.5+.45*Math.Sin(4*t+j)));
                        d.DrawGeometry(ink,null,gull106);d.Pop();d.Pop();
                    }
                    d.Pop();
                }
            }else if(id==53){
                double q=Town95.Smooth((u-.41)/2.66);
                d.PushTransform(new TranslateTransform(450,199));
                Box(d,cream,sandEdge106,-66,-23,132,46,6);
                for(int k=-5;k<=5;k++)Line(d,print,k*10,-1,k*10,4);
                Line(d,rim,-52,1,52,1);Line(d,signal106,-52,1,-52+104*q,1);
                for(int j=0;j<3;j++)Dot(d,2*q>=j?leaf:milkfoam,-52+52*j,1,4,thin100);
                double pos=-52+q*104;
                Box(d,coral100,thin100,pos-10,-15,19,12,3);
                for(int k=-1;k<=1;k++){
                    R100(d,ice,pos-7+5*k,-13,4,4,.7);
                    Dot(d,ink,pos+5*k,-4,1.8);
                }
                if(q>.8){d.PushOpacity((q-.8)*5);Spark(d,51,11,.88);d.Pop();}
                d.Pop();
            }else{
                double p=Town95.Smooth((u-2.05)/.75);
                if(p<=0)return;
                d.PushOpacity(p);d.PushTransform(new TranslateTransform(428,216-22*p));
                d.PushTransform(new RotateTransform(calm?5:7-19*(1-p)+1.5*Math.Sin(3*t)));
                d.DrawEllipse(cool,null,new Point(2,8),87,86);d.DrawDrawing(Print106());
                Spark(d,52,-50,.57+.25*Math.Cos(5*t));d.Pop();d.Pop();d.Pop();
            }
        }
        static void CloudWalk106(DrawingContext d,double u,double x,double y,bool calm)
        {
            double p=Wrap106(u*4.6/Math.PI),contact=Math.Pow(Math.Cos(Math.PI*p),4);
            d.PushTransform(new TranslateTransform(x,y+6+3*contact));
            d.PushTransform(new ScaleTransform(1+.08*contact,1-.22*contact));
            d.DrawGeometry(snowcap106,lavender106,cloudStep106);d.Pop();d.Pop();
            d.DrawEllipse(moonlight106,null,new Point(x,y),84,24);
            d.DrawEllipse(null,starline,new Point(x,y+6),46,6.5);
            if(calm)return;
            d.PushOpacity(Pulse106(p));
            for(int i=0;i<8;i++){
                double cx=x+(i%2==0?-1:1)*(39+p*(28+i*4)),cy=y-13*p*(1-p)*(6+i%4);
                if(i%3==0)Spark(d,cx,cy,.7*(1-.45*p));
                else Dot(d,ice,cx,cy,5-3*p,stitch);
            }
            d.Pop();
        }
        static double Lead106(int id,double u,double phase,bool calm)
        {
            // Ease through the two planned turnarounds. The actor turns on
            // a planted foot, while the chased object moves continuously.
            double s=u/phase,lead=1-2*Town95.Smooth((s-.17)/.16)+2*Town95.Smooth((s-.66)/.16);
            return TownStep105.Chase(id,u,phase,calm?.43:1).X+
                (calm?39:id==46?83:68)*lead*Town95.Smooth((1-s)/.1);
        }
        static void Star106(DrawingContext d,double u,double phase,bool calm)
        {
            for(int i=0;i<(calm?4:12);i++){
                double t=u-.036*i;if(t<0)break;
                double cx=Lead106(56,t,phase,calm),cy=91+(calm?7:16)*Math.Sin(t*(calm?1.85:4.14));
                if(i==0)Bright100(d,cx,cy,15);
                if(i<3)continue;
                double q=(12-i)/10.0;
                d.PushOpacity(q*.74);Dot(d,i%2==0?gold:cream,cx,cy,q*4.1);
                if(i%4==0)Spark(d,cx+4,cy+9,.63*q);d.Pop();
            }
        }
        static void Moon106(DrawingContext d,double t)
        {
            d.PushOpacity(.4+.33*Pulse106(.51*t));
            d.DrawEllipse(moonlight106,null,new Point(408,72),92,85);
            d.DrawGeometry(null,stitch,starCurve106);d.Pop();
            for(int i=0;i<10;i++){
                double p=Wrap106(t*.39+i*.1),a=p<.5?p*2:p*2-1,b=1-a;
                double cx=p<.5?426*b*b+1020*a*b+399*a*a:399*b*b+694*a*b+311*a*a;
                double cy=p<.5?100*b*b+328*a*b+202*a*a:202*b*b+420*a*b+244*a*a;
                d.PushOpacity(.41+.58*Pulse106(p));
                if(i%3==0)Bright100(d,cx,cy,4+4*Pulse106(p));
                else Dot(d,cream,cx,cy+4*Math.Sin(t*4+i),1.4);d.Pop();
            }
        }
    }
}
