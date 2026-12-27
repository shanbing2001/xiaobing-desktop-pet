using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    // Resolution-independent shapes shared by the picker and the draggable item.
    // Bounds stay the same across all nine objects, so the grab point never shifts.
    internal static class PlayArt
    {
        internal static readonly string[] Names={"毛线球","小蝴蝶","逗狐棒","弹力球","发光星星","草莓","牛奶","小鱼饼","冰淇淋"};
        internal static readonly string[] Hints={
            "抛出去，等小冰用爪子拨一拨。","拖着它飞，松手后绕着小冰打转。","晃晃羽毛，看看小冰能不能抓住。",
            "用力抛到地上，弹得高高的！","抛起小星星，它会慢慢飘回来。",
            "一颗红彤彤的草莓。","暖暖的牛奶。","香脆的鱼形小饼干。","香草和莓果的双拼。"};
        internal static readonly string[] Tint={"#FDEBF0","#E1F4FF","#F1EBFF","#DFF6EF","#FFF2D8","#FCECF0","#EAF3FF","#FFF2DD","#F4EDF9"};
        internal static readonly Move[] Meals={Move.Berry,Move.Milk,Move.Fish,Move.Cream};
        static readonly DrawingImage[] cache=new DrawingImage[9];
        internal static Brush Ink(string hex)
        {
            Brush b=(Brush)new BrushConverter().ConvertFromString(hex);
            b.Freeze();return b;
        }
        static Brush Fade(string a,string b,bool radial=false)
        {
            Color p=(Color)ColorConverter.ConvertFromString(a),q=(Color)ColorConverter.ConvertFromString(b);
            if(radial)return new RadialGradientBrush(p,q){Center=new Point(.42,.34),GradientOrigin=new Point(.29,.17),RadiusX=.69,RadiusY=.69};
            return new LinearGradientBrush(p,q,new Point(.19,.04),new Point(.76,.97));
        }
        static void Shape(DrawingContext d,string path,Brush fill,string stroke=null,double size=2)
        {
            Pen p=stroke==null?null:new Pen(Ink(stroke),size){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
            d.DrawGeometry(fill,p,Geometry.Parse(path));
        }
        static void Dot(DrawingContext d,double x,double y,double width,double height,string color)
        {
            d.DrawEllipse(Ink(color),null,new Point(x,y),width,height);
        }
        static void Star(DrawingContext d,string color)
        {
            Shape(d,"M50,24 L56,41 75,42 60,53 65,72 50,61 35,72 40,53 25,42 44,41Z",Ink(color));
        }
        internal static DrawingImage Get(int i)
        {
            if(cache[i]!=null)return cache[i];
            var group=new DrawingGroup();
            using(var d=group.Open())
            {
                d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,100,100));
                switch(i)
                {
                    case 0:
                        Shape(d,"M50,76 C58,91 77,73 83,81 C86,85 81,89 77,86",null,"#BE477C",4.4);
                        d.DrawEllipse(Fade("#FFB4C0","#D73C76",true),new Pen(Ink("#B84475"),2),new Point(46,47),34,34);
                        d.PushClip(new EllipseGeometry(new Point(46,47),33,33));
                        Shape(d,"M22,18 Q5,56 56,82 M33,12 Q6,46 63,80 M44,10 Q14,42 70,75 M56,9 Q20,35 79,70 M69,12 Q29,28 84,63 M82,15 Q39,23 88,54",null,"#FFC1C9",3.8);
                        Shape(d,"M12,47 Q61,25 89,49 L77,81 Q52,56 19,91Z",Fade("#F67191","#E9618A"));
                        Shape(d,"M10,49 Q61,24 90,52 M11,57 Q58,31 91,62 M12,66 Q61,40 85,71 M15,74 Q59,46 83,80 M21,81 Q55,55 78,88",null,"#FFD2D2",3.4);
                        d.Pop();break;
                    case 1:
                        for(int k=0;k<2;k++)
                        {
                            if(k==1)d.PushTransform(new ScaleTransform(-1,1,50,50));
                            Shape(d,"M49,52 C29,-6 -7,17 19,49 C24,56 34,56 49,52Z",Fade("#BBF8FF","#2389D2"),"#3869A6",2.3);
                            Shape(d,"M47,53 C9,43 12,86 33,80 C42,77 44,66 47,53Z",Fade("#A0DDF9","#8A6DD0"),"#544D9A",2.1);
                            Shape(d,"M18,32 Q27,31 40,47 Q24,48 18,32Z",Ink("#DCFCFF"));
                            Shape(d,"M49,45 Q46,30 38,26",null,"#32588B",2.5);
                            Dot(d,38,26,2.5,2.5,"#3668A3");Dot(d,29,66,4.2,4.2,"#FFFAD7");
                            if(k==1)d.Pop();
                        }
                        Dot(d,50,54,5.2,15,"#2B4874");Dot(d,50,42,6,6,"#385A82");
                        Dot(d,48,40,2,2,"#F4F7FF");break;
                    case 2:
                        Shape(d,"M14,82 L59,30 Q63,24 68,27 Q73,30 69,35 L23,89 Q18,94 14,88Z",Fade("#FFDDA2","#BB703E"),"#A35B2B");
                        Shape(d,"M19,85 L37,64",null,"#5B527F",12);
                        Shape(d,"M23,80 L30,72",null,"#B59AE6",3);
                        Shape(d,"M68,29 C90,3 91,41 73,50",null,"#645883",2.8);
                        Shape(d,"M77,42 C84,67 61,84 43,83 C45,61 58,44 77,42Z",Fade("#FEE5FD","#9B6BDE"),"#7B5CA4");
                        Shape(d,"M78,42 C69,59 56,68 42,84 M62,63 L61,55 M54,71 L65,70",null,"#FFF3FF",2.4);
                        Dot(d,76,42,7.1,7.1,"#DD8845");Dot(d,76,41,5.6,5.6,"#FFD55F");Dot(d,73,39,2,2,"#FFFDED");break;
                    case 3:
                        d.DrawEllipse(Fade("#8AEEE3","#16869A",true),new Pen(Ink("#1B7286"),2.4),new Point(50,50),37,37);
                        d.PushClip(new EllipseGeometry(new Point(50,50),36,36));
                        Shape(d,"M8,28 C29,28 54,97 92,61 M76,7 Q23,36 42,98",null,"#FFF7D6",6);
                        Shape(d,"M7,36 C32,37 43,97 96,71",null,"#F28A67",4);
                        Dot(d,37,26,8,4,"#D7FFFD");Dot(d,25,31,3,3,"#F3FFFF");
                        d.Pop();break;
                    case 4:
                        d.DrawEllipse(Fade("#EFFFF7A2","#00FFF29F",true),null,new Point(50,50),49,49);
                        Shape(d,"M47,17 Q50,10 54,17 L64,35 84,38 Q91,39 86,45 L71,60 74,81 Q74,87 68,84 L50,75 32,84 Q26,88 26,81 L29,60 14,45 Q9,39 16,38 L36,35 Z",Fade("#FFFFBD","#FFB12D",true),"#E59030",2.7);
                        Star(d,"#FFF6B2");Dot(d,42,51,2.9,4,"#89502E");Dot(d,58,51,2.9,4,"#89502E");
                        Shape(d,"M46,58 Q50,63 54,58",null,"#995731",2.6);
                        Dot(d,34,56,4,2.5,"#FFAB85");Dot(d,66,56,4,2.5,"#FFAB85");break;
                    case 5:
                        Shape(d,"M50,28 C11,16 6,52 46,86 Q50,89 55,86 C95,51 90,17 50,28Z",Fade("#FF9EA8","#E42F57",true),"#AD395D",2.5);
                        Shape(d,"M49,22 Q36,11 24,17 L36,27 Q23,31 25,39 Q37,39 48,31 L52,42 Q57,36 58,30 L76,36 Q77,29 66,24 L76,17 Q68,11 56,20 L58,11 L51,11 Z",Fade("#C0EB74","#438B47"),"#3F883E");
                        foreach(var point in new[]{new Point(32,47),new Point(45,51),new Point(61,44),new Point(69,53),new Point(36,59),new Point(55,61),new Point(47,72)})
                            Dot(d,point.X,point.Y,2,3,"#FFE9A4");
                        break;
                    case 6:
                        Shape(d,"M37,18 L37,28 C37,39 25,40 25,52 L25,79 Q25,87 36,87 L64,87 Q75,87 75,79 L75,52 C75,40 63,39 63,28 L63,18Z",Fade("#F9FFFF","#C2E3FE"),"#4478A1",2.5);
                        d.DrawRoundedRectangle(Ink("#FFFDF8"),null,new Rect(29,47,42,36),6,6);
                        d.DrawRoundedRectangle(Fade("#81BFFF","#366DCC"),null,new Rect(32,12,36,13),5,5);
                        d.DrawRoundedRectangle(Ink("#75BCEA"),null,new Rect(26,50,48,24),3,3);
                        Shape(d,"M50,54 Q35,69 50,70 Q65,69 50,54Z",Brushes.White);
                        Shape(d,"M42,29 Q42,35 36,40",null,"#FFFFFF",3);
                        break;
                    case 7:
                        Shape(d,"M13,49 Q36,7 68,40 L86,30 Q95,49 86,71 L68,61 Q37,92 13,55Z",Fade("#FFE29C","#D6843E"),"#A86132",3);
                        Shape(d,"M41,33 Q52,51 41,68 M51,38 Q63,51 51,62 M61,43 Q68,49 61,57 M23,58 Q26,61 30,58",null,"#B77739",3);
                        Dot(d,30,45,4,4,"#995027");Dot(d,29,44,1,1,"#FFFFFF");break;
                    case 8:
                        Shape(d,"M27,45 L73,45 54,88 Q50,95 46,88Z",Fade("#FFE098","#CF8840"),"#A76632",2.3);
                        Shape(d,"M36,55 L57,76 M51,53 L62,64 M64,54 L44,75 M47,57 L39,65",null,"#B57E42",2);
                        Shape(d,"M27,52 C9,46 24,18 46,20 C70,16 89,47 73,53 Q67,52 67,58 Q60,67 56,53 Q37,57 27,52Z",Fade("#FFF2F0","#ED8CAE"),"#C6638E",2.4);
                        Shape(d,"M29,35 C28,18 47,5 60,17 Q48,24 67,30 C79,41 44,43 29,35Z",Fade("#FFFEF4","#FFF1C7"),"#D39C77",1.8);
                        Dot(d,55,14,7,7,"#D94666");
                        Shape(d,"M56,12 Q58,6 65,5",null,"#5E9841",2.5);
                        break;
                }
            }
            var result=new DrawingImage(group);result.Freeze();cache[i]=result;return result;
        }
    }
}
