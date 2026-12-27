using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;
using System.Globalization;

namespace Xiaobing
{
    internal static class ClassicWearChecks
    {
        static readonly Frame[] samples={
            new Frame(0,0),new Frame(1,2),new Frame(11,3),new Frame(12,3),new Frame(75,2),new Frame(13,4)};
        static void Label(DrawingContext d,string text,double x,double y,double size,string ink,bool bold,bool center)
        {
            var line=new FormattedText(text,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,
                      new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,
                        bold?FontWeights.Bold:FontWeights.Normal,FontStretches.Normal),size,PlayArt.Ink(ink),1);
            d.DrawText(line,new Point(center?x-line.Width*.5:x,y));
        }
        static void Render(DrawingVisual v,int width,int height,string path)
        {
            var image=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);image.Render(v);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));
            using(var stream=File.Create(path))png.Save(stream);
        }
        static void Board(Sprites art,string output)
        {
            const int w=1488,h=1128;
            var v=new DrawingVisual();
            using(var d=v.RenderOpen()){
                d.DrawRectangle(PlayArt.Ink("#EAF2F9"),null,new Rect(0,0,w,h));
                Label(d,"小冰的原画衣橱",39,22,34,"#173956",true,false);
                Label(d,"28 套搭配    /    静坐",1253,39,19,"#406788",false,false);
                for(int i=0;i<28;i++){
                    int theme=i+1,x=33+(i%7)*204,y=95+(i/7)*251;
                    d.DrawRoundedRectangle(PlayArt.Ink((i+i/7)%2==1?"#FFFDF8":"#F9FCFF"),null,
                                           new Rect(x,y,192,239),18,18);
                    d.DrawImage(art.ClassicLook(samples[0],theme,0),new Rect(x,y-3,192,208));
                    Label(d,Companion.Wardrobe8[theme],x+96,y+204,theme==10?16:17,"#245070",true,true);
                }
            }
            Render(v,w,h,Path.Combine(output,"ClassicWardrobe.png"));
        }
        static uint Signature(ImageSource image)
        {
            var v=new DrawingVisual();using(var d=v.RenderOpen())d.DrawImage(image,new Rect(0,0,96,104));
            var bmp=new RenderTargetBitmap(96,104,96,96,PixelFormats.Pbgra32);bmp.Render(v);
            var bytes=new byte[96*104*4];bmp.CopyPixels(bytes,96*4,0);
            uint h=2166136261;int inside=0,edge=0;
            for(int i=0;i<bytes.Length;i+=4){
                if(bytes[i+3]<12)continue;
                int pixel=i/4,x=pixel%96,y=pixel/96;
                if(x==0 || y==0 || x==95 || y==103)edge++;
                inside++;
                unchecked{h=(h^((uint)bytes[i]+((uint)bytes[i+1]<<8)+((uint)bytes[i+2]<<16)))*16777619;}
            }
            if(inside<1000 || edge>4)throw new InvalidDataException("Classic look outside sprite bounds "+inside+"/"+edge);
            return h;
        }
        internal static void Run(Sprites art,string output,Action<bool,string> test)
        {
            var unique=new HashSet<uint>();int addresses=0;
            for(int t=1;t<=28;t++)
            {
                for(int row=0;row<Sprites.Counts.Length;row++)
                for(int col=0;col<Sprites.Counts[row];col++)
                {
                    Frame p=Companion.SuitFrame(new Frame(row,col),t);
                    if(p.Row<99 || p.Row>106 || p.Column<0 || p.Column>=6)
                        throw new InvalidDataException("Classic mapping "+t+" "+row+" "+col);
                    addresses++;
                }
                for(int k=0;k<6;k++){
                    var pose=samples[k];var plain=art.ClassicLook(pose,t,0);
                    var parts=art.ClassicLook(pose,t,1023);
                    test(plain.IsFrozen && parts.IsFrozen && parts==art.ClassicLook(pose,t,1023),"classic pose cache "+t+"/"+k);
                    uint id;
                    try{id=Signature(plain);Signature(parts);}
                    catch(InvalidDataException error){throw new InvalidDataException("theme "+t+" pose "+k+" "+error.Message);}
                    if(k==0)unique.Add(id);
                }
                var bed=art.ClassicLook(samples[5],t,516,0,0,true,true);
                test(bed.IsFrozen && bed!=art.ClassicLook(samples[5],t,516),"independent bed "+t);
            }
            test(unique.Count==28,"distinct 28 painted looks");
            var idle=new Frame(0,0);
            test(art.ClassicLook(idle,0,0)==art[idle],"unmodified original art");
            test(Signature(art.ClassicLook(idle,0,4))==Signature(art.Style(idle,8,false)),"one scarf across old and new wardrobes");
            for(int season=1;season<=6;season++)
                test(Signature(art.ClassicLook(idle,0,0,0,season))==Signature(art[new Frame(63,season-1)]),"season "+season);
            Board(art,output);
            Console.WriteLine("Classic wardrobe OK, "+addresses+" frame mappings, 28 looks x 6 poses, with and without accessories");
        }
    }
}
