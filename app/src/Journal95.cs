using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.IO;
using Microsoft.Win32;
using System.Globalization;

namespace Xiaobing
{
    internal sealed partial class LinkWindow
    {
        void Journal95()
        {
            var s=fox.S95;
            int count=Enumerable.Range(0,10).Count(i=>(s.EggMask&(1<<i))!=0);
            Card(Body,0,0,306,322,"#EAF4FC");
            At(Body,Text("小冰的性格",18,navy,true),17,13);
            At(Body,Text(fox.Book.Bond.Paused?"已暂停记录":"仅在本机记录",12,sub),196,19);
            for(int i=0;i<6;i++){
                double y=57+30*i;
                At(Body,Text(Companion.Traits95[i],13,dark,true),18,y-3);
                Card(Body,83,y+2,157,9,"#D0E4F3");
                double w=157*(1-Math.Exp(-s.Traits[i]/22.0));
                if(w>0)Card(Body,83,y+2,w,9,new[]{"#E8889D","#8596CD","#E9AC53","#DE896D","#59A7D2","#369D97"}[i]);
                At(Body,Text(s.Traits[i].ToString(),12,navy),249,y-3);
            }
            int food=Soul95.Best(s.Food),look=Soul95.Best(s.Clothes),room=Soul95.Best(s.Rooms);
            At(Body,Text("爱吃   "+(food<0?"还在尝试":new[]{"草莓","牛奶","小鱼饼","冰淇淋"}[food]),13,teal,true),18,239);
            At(Body,Text("常去   "+(room<0?"等待出发":zones8[room]),13,teal,true),160,239);
            At(Body,Text("喜欢穿   "+(look<=0?"再多试几件吧":Companion.Wardrobe8[look]),13,navy,true),18,274);
            Card(Body,318,0,376,322,"#E9F7F4");
            At(Body,Text("藏起来的十件小事",18,teal,true),333,13);
            At(Body,Text("已发现  "+count+" / 10",13,teal),587,19);
            for(int i=0;i<10;i++){
                double x=332+(i%2)*176,y=48+53*(i/2);
                bool seen=(s.EggMask&(1<<i))!=0;
                Card(Body,x,y,170,48,seen?"#FFFFFF":"#F4FCFA");
                At(Body,Text((seen?"✓  ":(i+1).ToString("00")+"   ")+(seen?Companion.Eggs95[i]:"？"),13,seen?teal:sub,true),x+10,y+4);
                At(Body,Text(Companion.Clues95[i],12,sub),x+10,y+24);
            }
            Btn(Body,"旧时光彩蛋",0,336,130,41,()=>Page(3));
            bool confirm=false;
            var reset=Btn(Body,"重置偏好",140,336,165,41,delegate{},"#FBE8E9","#8F4651");
            reset.Click+=delegate{
                if(!confirm){confirm=true;reset.Content="确认清空偏好";hint.Text="只重置六种倾向和食物、衣服、地点偏好。亲密度、日记、照片及彩蛋保留。";return;}
                bool ok=fox.ClearTraits95();Page(10);hint.Text=ok?"偏好已重置，小冰会从接下来的互动重新学习。":"保存失败，偏好已还原。";
            };
            Btn(Body,"去试穿",319,336,120,41,()=>Page(4),"#D5EEE8",teal);
            var photo=Btn(Body,s.Milestone>0?"保存 "+s.Milestone+" 点纪念照":"150 点解锁纪念照",449,336,245,41,SavePhoto95,navy,"#FFFFFF");
            photo.IsEnabled=s.Milestone>0;
            hint.Text="数字记录互动次数，可同时发展多种性格。到「伙伴中心 → 小冰的心事」可暂停记录。";
        }
        internal BitmapSource Keepsake95()
        {
            var a=fox.S95;
            var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen()){
                dc.DrawRectangle(new LinearGradientBrush(Ink("#C9E9FF").Color,Ink("#FAE3EA").Color,65),null,new Rect(0,0,720,860));
                dc.DrawRoundedRectangle(Ink("#A8FFFFFF"),new Pen(Brushes.White,4),new Rect(35,35,650,790),46,46);
                Action<string,int,int,string> label=(message,size,y,color)=>{
                    var text=new FormattedText(message,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,
                        new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal),size,Ink(color),1);
                    dc.DrawText(text,new Point(360-text.Width/2,y));};
                label("给你的第 "+a.Milestone+" 点拥抱",43,82,navy);
                for(int i=0;i<36;i++){
                    double px=80+i*137%550,py=175+i*293%465;
                    dc.DrawEllipse(Brushes.White,null,new Point(px,py),3+i%4,3+i%4);
                }
                var portrait=art.ClassicLook(new Frame(75,4),a.PhotoTheme,a.PhotoStyle,a.PhotoWear,a.PhotoSet);
                dc.DrawImage(portrait,new Rect(110,146,500,542));
                label("小冰  ·  一起走过的时光",32,690,teal);
                label(a.PhotoDate,24,748,sub);
            }
            var image=new RenderTargetBitmap(720,860,96,96,PixelFormats.Pbgra32);image.Render(visual);image.Freeze();return image;
        }
        void SavePhoto95()
        {
            LocalExport(()=>LocalExports.Picture(fox.S95.Milestone+"点纪念照",output=>{
                var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(Keepsake95()));
                png.Save(output);
            }));
        }
    }
}
