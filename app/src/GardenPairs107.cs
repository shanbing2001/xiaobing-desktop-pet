using System;
using System.Windows;
using System.Windows.Media;
using System.Globalization;
using InputKey=System.Windows.Input.Key;

namespace Xiaobing
{
    // Twelve cards, one shared stage clock. Neither the free peek nor a
    // mismatch advances while the game is paused or the window loses focus.
    internal sealed class GardenPairs107:GardenExtra107
    {
        const double Flip=.21;
        readonly int[] deck=new int[12];
        readonly bool[] won=new bool[6];
        readonly double[] turn=new double[12],crown=new double[6];
        int first=-1,second=-1,cursor;
        double reveal,peek=-10,shiver=-10;
        bool overHint;
        internal int Card(int i){return deck[i];}
        internal int Cursor {get{return cursor;}}
        internal bool Peek {get{return G.Time-peek<1.82;}}
        internal bool Locked {get{return second>=0 || Peek;}}
        internal static Point Center(int i){return new Point(274+106*(i%4),98+101*(i/4));}
        static readonly Rect hintButton=new Rect(33,315,146,39);
        internal GardenPairs107(GardenRun game,Random random):base(game,random)
        {
            for(int i=0;i<12;i++){
                int j=R.Next(i+1);
                deck[i]=deck[j];deck[j]=i/2;
                turn[i]=-10;
            }
        }
        int Locate(double x,double y){
            for(int i=0;i<12;i++){
                Point p=Center(i);
                if(Math.Abs(p.X-x)<=46 && Math.Abs(p.Y-y)<=44)return i;
            }
            return -1;
        }
        internal override void Hover(double x,double y){
            int i=Locate(x,y);
            overHint=hintButton.Contains(x,y);
            if(i>=0)cursor=i;
        }
        void Hint(){
            if(Locked || peek>=0)return;
            peek=G.Time;
            Say("一起记住甜点的位置吧",1.56);
        }
        internal override void Click(double x,double y){
            Hover(x,y);
            if(overHint){Hint();return;}
            int i=Locate(x,y);if(i>=0)Select(i);
        }
        internal override void Key(InputKey key){
            overHint=false;
            if(key==InputKey.H){Hint();return;}
            if(key==InputKey.Space){Select(cursor);return;}
            int r=cursor/4,c=cursor%4;
            if(key==InputKey.Left)c=(c+3)%4;
            if(key==InputKey.Right)c=(c+1)%4;
            if(key==InputKey.Up)r=(r+2)%3;
            if(key==InputKey.Down)r=(r+1)%3;
            cursor=4*r+c;
        }
        void Select(int i){
            if(Locked || i==first || won[deck[i]])return;
            turn[i]=G.Time;
            if(first<0){first=i;return;}
            second=i;reveal=G.Time;
        }
        internal override void Step(double dt){
            if(second<0)return;
            double age=G.Time-reveal;
            if(age<Flip+.05)return;
            int face=deck[first];
            if(face==deck[second]){
                won[face]=true;crown[face]=G.Time;
                Hit(Names[face]+"配对成功！");
                first=second=-1;
            }else{
                if(shiver<reveal){
                    shiver=G.Time;Miss("记住这两张，再试一次");
                }
                if(age>=.84+Flip)first=second=-1;
            }
        }

        static readonly string[] Names={"草莓","牛奶","小鱼饼","冰淇淋","甜甜圈","布丁"};
        static Brush B(string s){return PlayArt.Ink("#"+s);}
        static Brush Fade(string a,string b){
            var g=new LinearGradientBrush((Color)ColorConverter.ConvertFromString("#"+a),
                (Color)ColorConverter.ConvertFromString("#"+b),72);
            g.Freeze();return g;
        }
        static Geometry Path(string s){var g=Geometry.Parse(s);g.Freeze();return g;}
        static Pen Stroke(string s,double thickness){
            var p=new Pen(B(s),thickness){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
            p.Freeze();return p;
        }
        static readonly Brush paper=B("FFF8E6"),shadow=B("52411F26"),ink=B("304662"),dark=B("143850"),
            honey=B("FFC970"),blush=B("F88287"),cream=B("FFEDCB"),sea=B("198476"),
            veil=B("7B602733"),tray=Fade("A96449","713F39"),felt=Fade("4B7282","1C435C"),
            back=Fade("65C8BA","276F8A"),band=B("35F8FFDD"),pink=Fade("FDA3CA","EF6097"),
            cake=Fade("FFE396","DE7638"),jelly=Fade("FFEF9F","FFB94A"),glaze=Fade("E19041","9C4935");
        static readonly Brush[] shells={B("FFDFDE"),B("DAF2FE"),B("FFECC3"),B("F1E1FF"),B("FBDCEB"),B("F9F2AE")};
        static readonly Pen edge=Stroke("693C39",1.35),rim=Stroke("FFD99A",1.8),
            fine=Stroke("ABFFF5CF",1.1),white=Stroke("FFFFFF",2.6),active=Stroke("FFE275",3.2),
            mint=Stroke("AFECD3",2.6),bead=Stroke("FFEAB8",2.5),sugar=Stroke("B9FFF2",2.5);
        static readonly Geometry
            pad=Path("M-16,9 Q0,-16 16,9 C26,22 9,21 0,18 C-9,21 -26,22 -16,9Z"),
            sparkle=Path("M0,-1 Q.12,-.08 .76,0 Q.1,.1 0,1 Q-.1,.08 -.76,0 Q-.08,-.12 0,-1Z"),
            frosting=Path("M0,-23 C15,-25 24,-14 23,0 Q22,9 16,6 Q10,2 10,11 Q8,20 0,16 Q-6,8 -12,16 Q-21,20 -23,4 Q-26,-20 0,-23 Z M-8,0 A8,8 0 1 0 8,0 A8,8 0 1 0 -8,0 Z"),
            custard=Path("M-17,-12 Q-16,-19 0,-19 Q16,-19 17,-12 L23,12 Q24,21 0,21 Q-24,21 -23,12Z"),
            syrup=Path("M-17,-12 Q-17,-20 0,-20 Q17,-20 17,-12 L19,-4 Q16,-1 12,-3 Q8,-5 8,2 Q7,10 3,5 Q5,-4 -4,-3 Q-16,-4 -19,-7Z");
        static readonly Typeface font=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
        static readonly System.Collections.Generic.Dictionary<string,FormattedText> labels=
            new System.Collections.Generic.Dictionary<string,FormattedText>();
        static void Text(DrawingContext d,string s,double x,double y,double size,Brush b){
            // Only fixed captions and the six dessert names reach this cache.
            FormattedText t;
            if(!labels.TryGetValue(s,out t)){
                t=new FormattedText(s,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,font,size,b,1.0);
                labels.Add(s,t);
            }
            d.DrawText(t,new Point(x-t.Width/2,y-t.Height/2));
        }
        static void Box(DrawingContext d,Brush b,Pen p,double x,double y,double w,double h,double r){
            d.DrawRoundedRectangle(b,p,new Rect(x,y,w,h),r,r);
        }
        static void Dot(DrawingContext d,Brush b,double x,double y,double w,double h,Pen p=null){
            d.DrawEllipse(b,p,new Point(x,y),w,h);
        }
        static void Here(DrawingContext d,double x,double y){d.PushTransform(new TranslateTransform(x,y));}
        static void Shine(DrawingContext d,double x,double y,double size){
            Here(d,x,y);d.PushTransform(new ScaleTransform(size,size));d.DrawGeometry(paper,null,sparkle);d.Pop();d.Pop();
        }
        static void Dessert(DrawingContext d,int id,double x,double y,double size){
            Here(d,x,y);d.PushTransform(new ScaleTransform(size,size));
            if(id<4)d.DrawImage(PlayArt.Get(id+5),new Rect(-34,-34,68,68));
            if(id==4){
                Dot(d,cake,0,1,26,25,edge);d.DrawGeometry(pink,edge,frosting);
                Dot(d,glaze,0,1,7.6,7.3);Dot(d,shells[id],0,3,7,5.6);
                for(int k=0;k<9;k++){
                    double a=k*.698,px=16*Math.Sin(a),py=15*Math.Cos(a)-4;
                    d.DrawLine(k%2==0?bead:sugar,new Point(px-1,py-1.3),new Point(px+1,py+1.3));
                }
            }
            if(id==5){
                Dot(d,paper,0,16,29,9,edge);d.DrawGeometry(jelly,edge,custard);d.DrawGeometry(glaze,edge,syrup);
                Dot(d,cream,-9,-14,5,1.5);Dot(d,blush,4,-22,6,6,edge);Dot(d,paper,2,-24,1.6,1.6);
                Dot(d,paper,-14,7,2.5,5);
            }
            d.Pop();d.Pop();
        }
        static void Reverse(DrawingContext d){
            Box(d,back,rim,-46,-44,92,88,13);
            Box(d,null,fine,-41,-39,82,78,10);
            Dot(d,band,0,0,30,30,fine);
            d.DrawGeometry(cream,null,pad);
            for(int i=0;i<4;i++){
                bool outside=i==0 || i==3;
                int dx=(i<2?-1:1)*(outside?18:6),dy=outside?-6:-15;
                d.PushTransform(new RotateTransform(i*20-30,dx,dy));
                Dot(d,cream,dx,dy,5.1,7.4);d.Pop();
            }
            Shine(d,32,-29,5);Shine(d,-32,29,5);
        }
        static double Smooth(double n){n=Math.Max(0,Math.Min(1,n));return n*n*(3-2*n);}
        double Amount(int i){
            if(won[deck[i]])return 1;
            if(first==i || second==i){
                double p=Smooth((G.Time-turn[i])/Flip);
                if(second>=0)p*=1-Smooth((G.Time-reveal-.84)/Flip);
                return p;
            }
            return Peek?Smooth((G.Time-peek)/Flip)*Smooth((1.82-G.Time+peek)/Flip):0;
        }
        void DrawCard(DrawingContext d,int i,bool calm){
            var c=Center(i);int face=deck[i];
            bool done=won[face],focus=cursor==i;
            double q=Amount(i),age=G.Time-crown[face],r=G.Time-shiver;
            double push=done && age<.48 && !calm?Math.Sin(age*Math.PI/.48):0;
            double shake=!calm && second>=0 && (first==i || second==i) && r<.38?Math.Sin(r*46)*3*(1-r/.38):0;
            Here(d,c.X+shake,c.Y-(focus && !done && !calm?2:0)-push*3);
            d.PushTransform(new ScaleTransform(calm?1:Math.Max(.04,Math.Abs(Math.Cos(q*Math.PI))),1));
            Box(d,shadow,null,-46,-38,92,88,13);
            Box(d,cream,edge,-46,-41,92,88,13);
            if(q<.50)Reverse(d);
            else{
                Box(d,paper,done?mint:rim,-46,-44,92,88,13);
                Dot(d,shells[face],0,-7,29,29);
                Dessert(d,face,0,-7,.92);
                Text(d,Names[face],0,30,12,ink);
                if(done){
                    Dot(d,sea,33,-31,10,10);
                    d.DrawLine(white,new Point(28,-31),new Point(32,-27));
                    d.DrawLine(white,new Point(32,-27),new Point(38,-35));
                    if(push>.01){Shine(d,-32,-19,10*push); Shine(d,33,17,8*push);}
                }
            }
            if(focus)Box(d,null,active,-49,-47,98,94,15);
            d.Pop();d.Pop();
        }
        internal override void Draw(DrawingContext d,Sprites art,Companion fox,bool calm){
            d.DrawImage(art.Place8(0),new Rect(0,0,672,378));
            d.DrawRectangle(veil,null,new Rect(192,0,480,378));
            Box(d,tray,edge,199,8,465,363,22);
            Box(d,felt,rim,205,14,453,351,18);
            Box(d,null,fine,211,20,441,339,15);
            // The shared feedback toast occupies this strip after a turn.
            if(G.Message.Length==0){
                Text(d,"甜  点  记  忆  盘",431,34,14,cream);
                Shine(d,357,34,6);Shine(d,505,34,6);
            }
            for(int i=0;i<12;i++)DrawCard(d,i,calm);
            Box(d,shadow,null,15,20,172,84,15);
            Box(d,paper,rim,15,16,172,84,15);
            for(int j=0;j<6;j++){
                double x=50+(j%3)*51,y=39+(j/3)*39;
                Dot(d,shells[j],x,y,17,17,won[j]?mint:null);
                d.PushOpacity(won[j]?1:.32);Dessert(d,j,x,y,.53);d.Pop();
            }
            double t=G.Time,lift=calm?0:Math.Sin(Math.Max(0,Math.Min(1,G.HitAge/.54))*Math.PI)*10;
            var f=G.HitAge<.86?Animation.At(Move.Wave,(long)(G.HitAge*1000)):
                Peek?Animation.At(Move.Sniff,(long)((t-peek)*1000)):
                t-shiver<.64?Animation.At(Move.Think,(long)((t-shiver)*1000)):
                Frame.Look(2+2*(cursor/4));
            Dot(d,shadow,103,286,70,10);
            d.DrawImage(art.DawnLook(f,fox,false),new Rect(21,112-lift,164,177));
            bool used=peek>=0;
            Box(d,shadow,null,33,319,146,39,14);
            d.DrawRoundedRectangle(used?dark:overHint?honey:paper,used?fine:rim,hintButton,14,14);
            Text(d,Peek?"记住它们哦":used?"提示已用":"看一眼  ·  H",106,334,14,used?paper:ink);
        }
    }
}
