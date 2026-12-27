using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static partial class MotionChecks106
    {
        static void ExportSheet(string file,DrawingVisual sheet,int width,int height){
            var bitmap=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
            bitmap.Render(sheet);
            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bitmap));
            using(var stream=File.Create(file))enc.Save(stream);
        }
        static void Sheets(string dir,Action<bool,string> test,bool gallery){
            var art=new Sprites();var raster=new Raster();int[] data=new int[W*H];
            Move[] group={Move.Pounce,Move.Drowsy,Move.HideBox,Move.Doze,Move.Pajamas,Move.Cozy,Move.Bundle,Move.Belly,
                Move.Plush,Move.Dizzy,Move.Beg,Move.Watch,Move.Pivot,Move.PeekTail,Move.HugTail,Move.Rise,
                Move.Jump,Move.Land,Move.Wave,Move.Stretch,Move.Sleep,Move.Wake,Move.Right,Move.Dress};
            int[] centre={19,19,18,7,14,15,8,4,12,3,24,10,10,5,12,15,10,9,4,14,22,7,15,15};
            if(gallery)group=new[]{Move.Glass,Move.Embrace,Move.Postcard,Move.Share,Move.Milk,Move.Read,Move.Present,Move.Rice,Move.FlowerGift,Move.Can,Move.Draw,Move.Wave};
            using(var csv=new StreamWriter(Path.Combine(dir,gallery?"gallery.csv":"samples.csv"),false)){
                csv.WriteLine("Theme,Move,Length,Index,Row,Col,Phase,ApproxX,ApproxY,HeadX,HeadY,CentreX,CentreY,Body,Roll");
                foreach(int theme in (gallery?new[]{0}:new[]{0,10,3})){
                    var section=new DrawingVisual();DrawingContext panels=null;
                    int width=7*138,height=8*151;
                    for(int j=0;j<group.Length;j++){
                        Move m=group[j];
                        int suit=gallery?(m==Move.Dress?19:m==Move.Right?8:m==Move.Cuddle?10:0):theme;
                        if(!gallery && j%8==0){
                            section=new DrawingVisual();panels=section.RenderOpen();
                            panels.DrawRectangle(Brushes.AliceBlue,null,new Rect(0,0,width,height));
                            for(int r=1;r<8;r+=2)panels.DrawRectangle(Brushes.White,null,new Rect(0,r*151,width,151));
                        }
                        var strip=new DrawingVisual();
                        using(var dc=strip.RenderOpen()){
                            for(int i=0;i<30;i++){
                                var p=Motion106.Sample(m,Motion106.At(m,i),suit);
                                var f=suit>0?Sprites.FittedFrame106(p.key,suit,p.phase):p.key;
                                var pin=TouchMap102.Fit(f);
                                var image=art.Preview106(p,suit,0,0);
                                raster.Pixels(image,data);
                                long sx=0,sy=0,sum=0;
                                for(int k=0;k<data.Length;k++){int a=(int)((uint)data[k]>>24);if(a<=80)continue;sx+=k%W*a;sy+=k/W*a;sum+=a;}
                                test(sum>100000,"visible gallery character");
                                csv.WriteLine(String.Format(CultureInfo.InvariantCulture,
                                    "{0},{1},{2},{3},{4},{5},{6},{7:F2},{8:F2},{9:F2},{10:F2},{11:F2},{12:F2},{13:F2},{14:F2}",
                                    suit,m,Animation.Get(m).Duration,i,f.Row,f.Column,p.phase+.25*p.between103,pin.x,pin.y,p.headX,p.headY,sx/(double)sum,sy/(double)sum,p.body,p.tilt));
                                if(gallery)dc.DrawImage(image,new Rect(i%6*W,i/6*H,W,H));
                                int col=i-centre[j]+3;
                                if(!gallery && col>=0 && col<7)panels.DrawImage(image,new Rect(138*col,151*(j%8),138,149.5));
                            }
                        }
                        if(gallery)ExportSheet(Path.Combine(dir,"play-"+m+".png"),strip,6*W,5*H);
                        else if(j%8==7){panels.Close();ExportSheet(Path.Combine(dir,"test-"+theme+"-"+(j/8)+".png"),section,width,height);}
                    }
                    art.Trim102();
                }
            }
        }
    }
}
