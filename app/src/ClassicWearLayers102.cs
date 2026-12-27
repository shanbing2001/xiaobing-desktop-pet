using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        ImageSource Undercoat102(BitmapSource painted,int theme,ClassicFit fit,bool coral)
        {
            if(fit.pose==1)return DrapedSide104(painted,fit);
            if(fit.pose!=4)return painted;
            int key=0x32000000+(theme<<5)+(fit.pose<<1)+(coral?1:0);
            ImageSource cached;if(looks.TryGetValue(key,out cached))return cached;
            var data=ReadFabric(painted);
            fit.Lining102(data);
            var pic=BitmapSource.Create(W,H,96,96,PixelFormats.Bgra32,null,data,W*4);
            pic.Freeze();return KeepClassic(key,pic);
        }
        internal sealed partial class ClassicFit
        {
            // Contours traced in the native 192 x 208 cells. Each opening
            // cuts a piece out before it is redrawn. The source layer never
            // includes a translucent copy of the whole pet.
            static Geometry Piece(string path)
            {
                var result=Geometry.Parse(path);result.Freeze();return result;
            }
            static Geometry Outside(params Geometry[] holes)
            {
                var mask=new GeometryGroup{FillRule=FillRule.EvenOdd};
                mask.Children.Add(new RectangleGeometry(new Rect(0,0,W,H)));
                foreach(var hole in holes)mask.Children.Add(hole);
                mask.Freeze();return mask;
            }
            static readonly Geometry[] caps102={
                Piece("M23,25 H112 V49 Q99,57 93,68 Q79,59 61,73 Q53,68 44,67 L44,83 46,98 Q37,101 26,96 L32,88 40,66 30,66Z"),
                Piece("M43,28 H119 V49 L106,60 Q102,57 91,65 L86,69 73,66 63,66 Q64,81 72,97 Q63,102 53,97 Q61,77 60,66 H45Z"),
                Piece("M27,29 H119 V50 L104,67 102,75 Q86,71 71,84 Q59,79 48,79 L51,111 Q42,114 31,108 L41,77 H31Z"),
                Piece("M20,20 H109 V48 L93,66 Q78,59 62,72 L44,67 43,84 46,98 Q37,101 28,95 L40,66 H27Z"),
                Piece("M24,23 H111 V47 L94,64 Q79,58 62,71 Q56,68 45,67 Q42,84 48,99 Q40,103 32,98 L42,66 H23Z"),
                Piece("M4,68 H91 V85 L74,102 72,111 Q58,109 43,120 L23,115 30,151 Q21,156 12,151 L18,115 H6Z")
            };
            static readonly Geometry[] uncapped102={
                Outside(Piece("M20,16 H114 V48 L93,68 76,66 58,74 47,87 46,100 H21Z")),
                Outside(Piece("M41,19 H120 V51 L105,62 94,63 82,71 69,77 70,100 H45Z")),
                Outside(Piece("M27,30 H119 V52 L102,73 80,79 54,87 52,113 H27Z")),
                Outside(Piece("M22,20 H109 V49 L92,66 78,65 58,73 47,86 46,100 H20Z")),
                Outside(Piece("M20,18 H111 V49 L94,65 78,63 59,72 49,87 48,102 H23Z")),
                Outside(Piece("M3,69 H92 V86 L73,109 56,111 37,121 31,153 H4Z"))
            };
            // Reveal the clean ear and forehead from the original, uncostumed
            // portrait. This mask stops before the eyes or forehead jewel.
            static readonly Geometry ear102=Piece("M16,22 H77 L94,47 Q89,54 79,56 L76,67 Q61,66 54,75 L51,82 47,87 37,92 29,87Z");
            static readonly int[,] capOffset102={{0,0},{20,0},{3,12},{0,0},{1,0},{-17,49}};
            void UncoverEar102(DrawingContext d,ImageSource ear,Rect rect)
            {
                d.PushTransform(new TranslateTransform(9+capOffset102[pose,0],22+capOffset102[pose,1]));
                d.PushTransform(new ScaleTransform(.92,.92));
                d.PushClip(ear102);d.DrawImage(ear,rect);d.Pop();
                d.Pop();d.Pop();
            }

            sealed class Sleeve
            {
                internal readonly Geometry left,right,shoulders;
                internal byte[] cover,fill;
                internal int fillCount;
                internal readonly double lx,ly,rx,ry;
                internal Sleeve(int x,int y,int u,int v,string a,string b,string c)
                {
                    lx=x;ly=y;rx=u;ry=v;
                    left=Piece(a);right=Piece(b);shoulders=Piece(c);
                }
            }
            // Each cut has its own cuff outline and a third contour for the
            // silhouette that the turning sleeves uncover. Follow the hem of
            // the scarf at the shoulder. Keep the face, ribbons, headphones
            // and tail behind the arms, even at the ends of the wave.
            static readonly Sleeve[] cuffs102={
                null,
                new Sleeve(64,124,123,122,
                    "M16,96 L38,100 Q46,102 50,109 Q61,112 72,122 Q68,131 59,139 Q41,142 33,129 L14,130Z",
                    "M120,112 Q131,108 139,103 L143,96 H165 V124 L148,126 Q145,135 126,138 Q115,132 120,112Z",
                    "M34,90 H146 Q140,102 120,107 Q125,119 126,137 Q142,117 158,133 L172,156 V178 H59 Q47,155 58,139 L65,114 Q47,108 34,90Z"),
                new Sleeve(67,131,120,130,
                    "M27,114 Q31,112 36,107 Q40,105 46,108 Q51,105 56,111 Q71,115 76,127 Q77,140 67,145 Q43,142 35,134 L24,131Z",
                    "M114,121 Q122,111 129,110 Q132,104 137,105 L144,98 H159 V129 L147,131 Q136,141 119,144 Q107,137 114,121Z",
                    "M30,84 H145 Q136,108 126,110 L120,126 122,144 Q143,124 154,136 L167,154 V167 H57 Q46,153 64,143 L67,114 Q42,111 30,103Z"),
                new Sleeve(67,139,120,137,
                    "M22,116 L35,117 Q40,118 44,120 L55,125 Q69,131 78,151 Q68,161 62,165 Q39,176 39,144 L23,141Z",
                    "M111,148 Q117,128 128,123 L135,119 140,109 H161 V132 L143,135 Q141,161 134,162 Q118,164 111,148Z",
                    "M38,95 H139 Q136,114 119,122 L121,140 Q141,126 151,139 L166,158 V170 H58 L63,159 62,130 Q45,124 38,115Z"),
                new Sleeve(65,131,121,132,
                    "M20,105 L45,111 Q48,113 52,117 L64,121 Q76,131 59,145 Q50,151 34,140 L18,143Z",
                    "M125,121 L138,116 146,109 H168 V137 L154,138 Q143,146 124,153 Q109,141 125,121Z",
                    "M41,90 H151 Q150,108 140,112 L125,123 121,145 Q146,131 159,143 L169,170 H45 Q47,155 60,145 L67,121 Q46,114 41,100Z"),
                new Sleeve(72,134,122,131,
                    "M37,122 Q40,111 50,113 Q55,109 62,116 Q70,119 75,125 Q84,137 75,147 Q73,151 67,147 L55,139 Q45,142 38,132 Q35,129 37,122Z",
                    "M115,134 Q119,116 128,114 Q134,111 139,106 Q146,104 152,108 Q162,114 159,122 Q159,130 150,133 L126,145 Q117,145 115,134Z",
                    "M26,86 H151 L152,107 147,113 144,136 Q159,141 163,161 L166,174 H43 L45,139 37,138 39,128 Q33,129 34,120 Q36,115 42,115Z"),
                new Sleeve(69,138,118,137,
                    "M29,112 L43,120 Q48,118 51,121 Q55,125 64,130 Q72,136 76,143 Q74,149 66,151 Q56,148 48,144 L31,142Z",
                    "M110,140 Q114,131 120,129 Q130,123 134,119 L139,113 H157 V138 L138,141 Q124,150 115,150 Q110,148 110,140Z",
                    "M38,96 H140 Q138,114 121,125 L122,142 Q137,130 150,143 L175,176 H38 Q40,169 53,147 L62,130 Q44,123 38,110Z"),
                new Sleeve(67,129,127,130,
                    "M24,116 L35,110 Q43,111 45,109 Q49,108 54,115 L68,122 Q80,128 74,141 Q69,150 49,139 L42,137 24,134Z",
                    "M126,121 Q137,116 144,111 L148,101 H170 V126 Q155,139 125,143 Q123,132 126,121Z",
                    "M21,86 H151 Q145,111 131,119 L125,126 125,141 Q151,131 164,146 L176,178 H22 Q26,141 49,137 L55,115 Q32,109 21,99Z"),
                new Sleeve(69,136,126,136,
                    "M29,110 L46,113 Q52,111 57,116 L67,122 Q80,126 80,141 Q70,165 51,151 L48,142 28,140Z",
                    "M116,140 Q117,125 134,118 L144,109 H169 V134 L152,139 Q143,162 124,152 Q116,148 116,140Z",
                    "M38,95 H148 Q141,114 127,118 L130,130 141,143 Q151,131 163,144 L176,178 H35 Q38,158 48,143 L58,116 Q40,110 38,95Z")
            };
            // Centres of the two visible pads in the original raised cel.
            // Apply the same cuff transforms when deciding what was touched.
            static readonly int[,] pads103={{0,0,0,0},{36,111,150,110},{39,118,144,113},
                {41,127,143,125},{36,125,151,124},{54,127,141,125},{46,131,136,127},
                {39,123,151,120},{50,129,148,128}};
            internal bool Pad103(double px,double py)
            {
                var sleeve=cuffs102[cut];
                bool left=px<96;
                double sx=left?sleeve.lx:sleeve.rx,sy=left?sleeve.ly:sleeve.ry;
                double r=(left?leftPaw:rightPaw)*Math.PI/180;
                int i=left?0:2;
                double u=pads103[cut,i]-sx,v=pads103[cut,i+1]-sy;
                double dx=px-sx-u*Math.Cos(r)+v*Math.Sin(r);
                double dy=py-sy-v*Math.Cos(r)-u*Math.Sin(r);
                return dx*dx+dy*dy<=16*16;
            }
            static byte[] Cover102(params Geometry[] pieces)
            {
                // Only evaluated once per cut. The foreground silhouette
                // includes a one-pixel allowance for antialiased seams.
                var cover=new byte[W*H];
                var visual=new DrawingVisual();
                using(var dc=visual.RenderOpen())
                    foreach(var g in pieces)dc.DrawGeometry(Brushes.White,new Pen(Brushes.White,1.2),g);
                var mask=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
                mask.Render(visual);
                var bits=new int[cover.Length];mask.CopyPixels(bits,W*4,0);
                for(int i=0;i<bits.Length;i++)if(bits[i]!=0)cover[i]=1;
                return cover;
            }
            internal void Lining102(byte[] data)
            {
                if(pose==4)ShoulderLining104(data,cuffs102[cut]);
            }
            void PaintSleeves102(DrawingContext d,ImageSource art,Rect rect,double l,double r)
            {
                var seam=cuffs102[cut];
                var arms=Forearms104((BitmapSource)art,seam);
                d.PushTransform(new RotateTransform(l,seam.lx,seam.ly));
                d.DrawImage(arms.left,arms.boxL);d.Pop();
                d.PushTransform(new RotateTransform(r,seam.rx,seam.ry));
                d.DrawImage(arms.right,arms.boxR);d.Pop();
            }
        }
    }
}
