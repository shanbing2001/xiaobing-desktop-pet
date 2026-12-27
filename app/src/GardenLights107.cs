using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Xiaobing
{
    // Each itinerary is a witness to solvability: derive tile shapes first,
    // then shuffle orientations. The light accepts any route to the beacon.
    internal sealed class GardenLights107 : GardenExtra107
    {
        static readonly string[,] routes={{"ENEE","EENE"},{"ESSEENNE","SEENNESE"},{"ESESEENNWNNESE","SESEENWNNEESEN"}};
        static readonly string[] coast={"弯月海湾","薄雾群岛","极光海峡"};
        static readonly int[] dx={1,0,-1,0},dy={0,1,0,-1};
        const double cx=333,cy=193;
        readonly int[] tile=new int[30],solution=new int[30],path=new int[30],light=new int[30];
        readonly double[] turnAt=new double[30],chargedAt=new double[30];
        int level,rows,cols,start,exit,count,focus,hot=-1,hinted=-1;
        double cell,left,top,finish=-1,hintEnd,lastTouch,power;
        bool connected,overHelp;
        static readonly Rect help=new Rect(544,319,110,38);
        static readonly Key[] directions={System.Windows.Input.Key.Right,System.Windows.Input.Key.Down,System.Windows.Input.Key.Left,System.Windows.Input.Key.Up};
        internal GardenLights107(GardenRun g,Random random):base(g,random){Prepare();}
        static int Turn(int mask){return ((mask<<1)&15)|(mask>>3);}
        static int Other(int mask,int entry){
            for(int n=0;n<4;n++)if(n!=entry && (mask&(1<<n))!=0)return n;
            return -1;
        }
        void Prepare(){
            cols=level+4;rows=level+3;cell=level==0?86:level==1?68:55;
            left=cx-cols*cell/2;top=cy-rows*cell/2;
            start=level==2?2:1;
            string way=routes[level,R.Next(2)];
            int x=0,y=start,entry=2;
            count=way.Length+1;
            Array.Clear(solution,0,solution.Length);
            for(int i=0;i<count;i++){
                int p=x+cols*y,dir=i==way.Length?0:"ESWN".IndexOf(way[i]);
                path[i]=p;
                solution[p]=(1<<entry)|(1<<dir);
                entry=(dir+2)%4;
                x+=dx[dir];y+=dy[dir];
            }
            exit=y;
            for(int p=0;p<rows*cols;p++){
                light[p]=-1;chargedAt[p]=-4;turnAt[p]=-4;
                int mask=solution[p];
                if(mask==0 && R.Next(10)<1+level*3)mask=R.Next(3)==0?5:3;
                int turns=R.Next(4);
                for(int i=0;i<turns;i++)mask=Turn(mask);
                tile[p]=mask;
            }
            // Always show the first live tile. The next tile faces away
            // from the source, so not even a lucky shuffle can auto-win.
            tile[path[0]]=solution[path[0]];
            int side=(Other(tile[path[0]],2)+2)%4;
            while((tile[path[1]]&(1<<side))!=0)tile[path[1]]=Turn(tile[path[1]]);
            if(level==0)tile[path[count-1]]=solution[path[count-1]];
            lastTouch=G.Time;focus=path[1];hot=-1;hinted=-1;finish=-1;connected=false;
            Trace();
        }
        void Trace(){
            int x=0,y=start,entry=2,n=0;double when=G.Time;
            // Two-port tiles cannot branch. Recompute only after a turn.
            int seen=0;
            while(y>=0 && y<rows && x>=0 && x<cols){
                int p=y*cols+x;
                if((tile[p]&(1<<entry))==0 || (seen&(1<<p))!=0)break;
                seen|=1<<p;
                if(light[p]!=n)chargedAt[p]=when;
                light[p]=n++;
                when=Math.Max(G.Time,chargedAt[p]+.058);
                int dir=Other(tile[p],entry);
                x+=dx[dir];y+=dy[dir];entry=(dir+2)%4;
            }
            for(int p=0;p<rows*cols;p++)if((seen&(1<<p))==0)light[p]=-1;
            connected=x==cols && y==exit;
            if(connected){power=when+.12;finish=power+.88;hinted=-1;}
        }
        int NextTurn(){
            for(int i=0;i<count;i++)if(tile[path[i]]!=solution[path[i]])return path[i];
            return -1;
        }
        bool Frozen {get{return connected || G.Won;}}
        void Hint(){
            if(Frozen)return;
            hinted=NextTurn();hot=-1;focus=hinted;lastTouch=G.Time;
            hintEnd=G.Time+5;
            Say("转动金框里的方块，接上星光。",1.45);
        }
        int At(double x,double y){
            int i=(int)Math.Floor((x-left)/cell),j=(int)Math.Floor((y-top)/cell);
            if(i<0 || j<0 || i>=cols || j>=rows || tile[i+j*cols]==0)return -1;
            return i+j*cols;
        }
        void Rotate(int p){
            if(Frozen || p<0 || tile[p]==0)return;
            focus=p;turnAt[p]=G.Time;lastTouch=G.Time;
            tile[p]=Turn(tile[p]);
            if(hinted==p && tile[p]==solution[p]){hinted=-1;hintEnd=-1;Say("",0);}
            Trace();
            if(connected)Say("",0);
        }
        internal override void Hover(double x,double y){
            hot=At(x,y);overHelp=help.Contains(x,y);
        }
        internal override void Click(double x,double y){
            if(help.Contains(x,y)){Hint();return;}
            Rotate(At(x,y));
        }
        internal override void Key(Key key){
            if(Frozen)return;
            hot=-1;overHelp=false;
            if(key==System.Windows.Input.Key.H){Hint();return;}
            if(key==System.Windows.Input.Key.Space || key==System.Windows.Input.Key.Enter){Rotate(focus);return;}
            int dir=Array.IndexOf(directions,key);if(dir<0)return;
            int x=focus%cols,y=focus/cols;
            // Skip scenery tiles, wrapping in both directions.
            for(int i=0;i<Math.Max(rows,cols);i++){
                x=(x+cols+dx[dir])%cols;y=(y+rows+dy[dir])%rows;
                if(tile[x+y*cols]!=0){focus=x+y*cols;break;}
            }
        }
        internal override void Step(double dt){
            if(!connected){
                if(G.Time>=hintEnd)hinted=-1;
                if(G.Time-lastTouch>14){hinted=NextTurn();hintEnd=G.Time+3;lastTouch=G.Time;}
                return;
            }
            if(G.Time<finish || G.Won)return;
            Hit(level<2?"灯塔亮了！驶向下一座海湾。":"三座灯塔都亮了！");
            if(level<2){level++;Prepare();}
        }

        // Deterministic board input helpers for regression and keyboard tests.
#if VERIFY
        internal int LightRows {get{return rows;}}
        internal int LightColumns {get{return cols;}}
        internal int LightFocus {get{return focus;}}
        internal bool Energized {get{return connected;}}
        internal Point NextLight {
            get{int p=NextTurn();return p<0?new Point(-1,-1):Center(p);}
        }
#endif
        Point Center(int p){return new Point(left+(p%cols+.5)*cell,top+(p/cols+.5)*cell);}
        static Brush B(string code){return PlayArt.Ink("#"+code);}
        static Brush Fade(string a,string b,bool glow=false){
            Color startColor=(Color)ColorConverter.ConvertFromString("#"+a),endColor=(Color)ColorConverter.ConvertFromString("#"+b);
            Brush f=glow?(Brush)new RadialGradientBrush(startColor,endColor):new LinearGradientBrush(startColor,endColor,90);
            f.Freeze();return f;
        }
        static Pen P(string code,double w,bool round=true){
            var cap=round?PenLineCap.Round:PenLineCap.Flat;
            var p=new Pen(B(code),w){StartLineCap=cap,EndLineCap=cap,LineJoin=PenLineJoin.Round};p.Freeze();return p;
        }
        static Geometry Shape(string pathData){var v=Geometry.Parse(pathData);v.Freeze();return v;}
        static readonly Brush[] sky={Fade("101834","678FC2"),Fade("201B47","BD7798"),Fade("121B3E","53B1B3")};
        static readonly Brush
            sea=Fade("304A7B","0B193E"),shell=Fade("F025395D","F0152347"),ink=B("142043"),
            mist=B("DDEBFF"),gold=B("FFE9A2"),bay=B("182A53"),cliff=B("213863"),
            glass=Fade("324D76","24375B"),active=Fade("285878","193E5D"),warm=Fade("754D42","3D344B"),
            lantern=Fade("FFFABC","FFAC35"),lightBlue=Fade("E273EDFF","001BEBFF",true),
            lightGold=Fade("ECFFDC76","00FFC32B",true),lightAir=Fade("717BDEFF","001979F5",true),
            tower=Fade("FFFADA","9DAFCE"),roof=Fade("FFA987","BD434D"),window=B("2A416D"),
            cone=Fade("6CFFDA81","00FFE9AD"),ribbon=Fade("005BE4D9","585FEADD");
        static readonly Pen
            rim=P("699DB9DC",1.25),hover=P("E2FAFF",2),call=P("FFCB5F",2.7),shadow=P("101E3D",2),
            sand=P("6085B7DD",1.05),stars=P("BDA7DFFF",1.15),thread=P("F9DA85",2),
            trench=P("122747",13,false),tube=P("89A5C7",6.7,false),flare=P("FFCA59",10,false),
            flow=P("40DBFF",9,false),inner=P("F4FFFD",3.5,false);
        static readonly Geometry
            bend=Shape("M30,0 H14 Q0,0 0,14 V30"),straight=Shape("M-30,0 H30"),
            sparkle=Shape("M0,-1 Q.07,-.13 .82,0 Q.12,.04 0,1 Q-.13,.1 -.82,0 Q-.13,-.12 0,-1Z"),
            rock=Shape("M494,289 L532,278 L557,252 L599,240 L634,246 L651,268 L672,265 V298 H494Z"),
            far=Shape("M0,213 L33,193 L74,213 L106,172 L204,255 L540,242 L594,220 L646,195 L672,210 V266 H0Z"),
            baseIsland=Shape("M0 318 Q39,311 78,322 Q125,319 165,335 L179,378 H0Z"),
            flag=Shape("M0,0 Q11,4 21,1 L16,6 L20,10 Q10,12 0,9Z"),
            crescent=Shape("M-8,-22 C-48,5 3,53 24,6 Q-10,14 -8,-22Z"),
            aurora=Shape("M0 0 C135 10 164 98 335 27 Q457 -17 672 38 L672 86 Q465 27 337 56 Q141 145 0 46Z"),
            pine=Shape("M0 -54 L-10 -34 H-6 L-16 -18 H-9 L-20 0 H20 L9 -18 H16 L6 -34 H10Z"),
            gleam=Shape("M0,0 L-36,-104 L36,-104 Z");
        static readonly Typeface font=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
        static FormattedText Text(string value,double size,Brush color){
            return new FormattedText(value,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,font,size,color,1);
        }
        static readonly FormattedText[] names={Text(coast[0],14,mist),Text(coast[1],14,mist),Text(coast[2],14,mist)};
        static readonly FormattedText tip=Text("提示  H",14,gold),lit=Text("已点亮",14,gold);
        static void At(DrawingContext d,double x,double y){d.PushTransform(new TranslateTransform(x,y));}
        static void Oval(DrawingContext d,Brush b,double x,double y,double r,double h){d.DrawEllipse(b,null,new Point(x,y),r,h);}
        static void Line(DrawingContext d,Pen p,double x,double y,double u,double v){d.DrawLine(p,new Point(x,y),new Point(u,v));}
        static void Star(DrawingContext d,double x,double y,double size,Brush b){
            At(d,x,y);d.PushTransform(new ScaleTransform(size,size));d.DrawGeometry(b,null,sparkle);d.Pop();d.Pop();
        }
        static void Box(DrawingContext d,Brush b,Pen p,double x,double y,double w,double h,double r){
            d.DrawRoundedRectangle(b,p,new Rect(x,y,w,h),r,r);
        }
        static double S(double value){value=Math.Min(1,Math.Max(0,value));return value*value*(3-2*value);}
        void Panorama(DrawingContext d,double t){
            d.DrawRectangle(sky[level],null,new Rect(0,0,672,378));
            if(level==2)d.DrawGeometry(ribbon,null,aurora);
            for(int i=0;i<62;i++){
                double x=(123*i+67)%669,y=10+((i*77)%209);
                if(x<151 && y<43)continue;
                double size=1+.45*Math.Sin(1.9*t+i);
                if(i%5==0)Star(d,x,y,2.4*size,mist);
                else Oval(d,i%2==0?mist:gold,x,y,size*.75,size*.75);
            }
            Oval(d,lightAir,73,89,80,81);At(d,74,79);d.DrawGeometry(gold,null,crescent);d.Pop();
            Star(d,86,77,7+.69*Math.Sin(t*2),gold);Star(d,74,63,3,mist);
            d.DrawGeometry(cliff,null,far);
            d.DrawRectangle(sea,null,new Rect(0,239,672,139));
            for(int i=0;i<44;i++){
                double x=(i*73)%688+4*Math.Sin(t*1.3+i),y=244+i*47%132;
                Line(d,sand,x,y,x+5+19*(i%7)/6,y);
            }
            d.DrawGeometry(cliff,null,rock);d.DrawGeometry(bay,null,baseIsland);
            for(int i=0;i<4;i++){
                At(d,i==0?12:i==1?30:i==2?651:555,i<2?323:267);
                double scale=i==0?1.8:i==1?1.13:i==2?.94:.63;
                d.PushTransform(new ScaleTransform(scale,scale));d.DrawGeometry(bay,null,pine);d.Pop();d.Pop();
            }
            d.DrawText(names[level],new Point(26,17));
            for(int i=0;i<3;i++)Star(d,101+14*i,27,i<=level?6:3,i<=level?gold:mist);
        }
        void Beacon(DrawingContext d,double t,double litAmount){
            double y=top+(exit+.5)*cell;
            double x=605,h=264-y;
            Line(d,trench,left+cols*cell,y,x,y);
            Line(d,tube,left+cols*cell,y,x,y);
            if(litAmount>0){
                d.PushOpacity(litAmount);
                Line(d,flare,left+cols*cell,y,x,y);Line(d,inner,left+cols*cell,y,x,y);
                At(d,x,y);d.PushTransform(new RotateTransform(20+18*Math.Sin(t*2.4)));
                d.DrawGeometry(cone,null,gleam);d.Pop();d.Pop();
                d.Pop();
            }
            At(d,x,y);
            At(d,0,22);d.PushTransform(new ScaleTransform(1,(h-22)/104));
            d.DrawGeometry(tower,shadow,towerShape);d.DrawGeometry(roof,null,stripes);
            Box(d,window,shadow,-8,80,16,24,6);Box(d,ink,null,-6,33,12,15,4);
            Box(d,lantern,null,-4,35,8,10,2);
            d.Pop();d.Pop();
            Line(d,thread,0,-26,0,-45);At(d,0,-45);d.DrawGeometry(roof,null,flag);d.Pop();
            Box(d,glass,shadow,-17,-15,34,35,3);
            d.DrawGeometry(roof,shadow,roofShape);
            Box(d,ink,rim,-25,17,50,6,2);
            Box(d,window,rim,-13,-10,26,23,2);
            if(litAmount>0){
                d.PushOpacity(litAmount);
                Box(d,lantern,null,-13,-10,26,23,2);
                Oval(d,lightGold,0,0,68,68);Star(d,0,0,21+3*Math.Cos(5*t),Brushes.White);
                for(int j=0;j<9;j++){
                    double angle=j*2*Math.PI/9+.25*t;
                    Star(d,43*Math.Cos(angle),43*Math.Sin(angle),3+(j%3),gold);
                }
                d.Pop();
            }else Star(d,0,0,7+.8*Math.Sin(t*2),mist);
            d.Pop();
        }
        static readonly Geometry towerShape=Shape("M-14,0 H14 L27,104 H-27Z"),
            stripes=Shape("M-16,16 L14,0 L16,16 L-18,34Z M-21,59 L19,39 L21,58 L-23,79Z"),
            roofShape=Shape("M-23,-13 L0,-34 L23,-13Z");
        void Tile(DrawingContext d,int p,double t,bool calm,double litAmount){
            Point loc=Center(p);At(d,loc.X,loc.Y);
            double size=cell-6,radius=cell*.16;
            if(tile[p]==0){
                Star(d,0,0,3.5,rim.Brush);d.Pop();return;
            }
            bool hint=hinted==p && !connected,select=!connected && (hot<0?focus:hot)==p;
            double q=light[p]<0?0:calm?1:S((G.Time-chargedAt[p])/.12);
            Box(d,q>0?(litAmount>0?warm:active):glass,hint?call:select?hover:rim,-size/2,-size/2,size,size,radius);
            if(hint){
                d.PushOpacity(.55+.28*Math.Sin(5*t));Box(d,null,call,-size/2+4,-size/2+4,size-8,size-8,radius-.5);d.Pop();
            }
            double a=calm?0:-90*(1-S((G.Time-turnAt[p])/.16));
            switch(tile[p]){
                case 6:case 10:a+=90;break;
                case 12:a+=180;break;
                case 9:a+=270;break;
            }
            bool flat=tile[p]==5 || tile[p]==10;
            Geometry track=flat?straight:bend;
            d.PushTransform(new ScaleTransform(cell/60,cell/60));
            if(a!=0)d.PushTransform(new RotateTransform(a));
            d.DrawGeometry(null,trench,track);
            d.DrawGeometry(null,tube,track);
            if(q>0){
                d.PushOpacity(q);
                d.DrawGeometry(null,litAmount>0?flare:flow,track);d.DrawGeometry(null,inner,track);
                double w=flat?0:3.5;
                Oval(d,litAmount>0?lightGold:lightBlue,w,w,17,17);
                Star(d,w,w,5.5+1.3*Math.Sin(t*4-light[p]),Brushes.White);
                d.Pop();
            }
            if(a!=0)d.Pop();
            d.Pop();
            if(!calm && G.Time-turnAt[p]<.36){
                double v=S((G.Time-turnAt[p])/.36);
                d.PushOpacity(1-v);d.DrawEllipse(null,stars,new Point(0,0),v*size*.6,v*size*.6);d.Pop();
            }
            d.Pop();
        }
        internal override void Draw(DrawingContext d,Sprites art,Companion fox,bool calm){
            double t=calm?0:G.Time,shine=connected?S((G.Time-power)/.25):0;
            Panorama(d,t);
            Box(d,shell,rim,left-11,top-11,cols*cell+22,rows*cell+22,19);
            double y=top+(start+.5)*cell;
            Line(d,trench,100,y,left,y);Line(d,flow,100,y,left,y);Line(d,inner,100,y,left,y);
            Oval(d,lightBlue,103,y,52,52);d.DrawImage(PlayArt.Get(4),new Rect(75,y-28,56,56));
            Star(d,81,y-20,4+Math.Sin(4*t),gold);
            Beacon(d,t,shine);
            for(int p=0;p<rows*cols;p++)Tile(d,p,t,calm,shine);
            Frame frame=shine>0?Animation.At(Move.Wave,(long)((G.Time-power)*1000)):Frame.Look(1);
            double bob=calm?0:1.3*Math.Sin(2.4*t)-10*Math.Sin(Math.PI*shine);
            Oval(d,ink,83,339,48,7);d.DrawImage(art.DawnLook(frame,fox,false),new Rect(21,211+bob,126,136.5));
            d.DrawRoundedRectangle(overHelp && !connected?active:ink,overHelp && !connected?call:rim,help,13,13);
            Star(d,help.X+23,help.Y+19,8,gold);
            d.DrawText(connected?lit:tip,new Point(help.X+41,help.Y+9));
        }
    }
}
