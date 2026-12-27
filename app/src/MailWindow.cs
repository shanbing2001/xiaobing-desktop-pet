using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Xiaobing
{
    internal sealed partial class StudyWindow
    {
        bool wasPaused;
        internal bool Stories,Monthly;
        internal int Selected;
        Canvas reader;
        internal Canvas Postcard;
        readonly List<Button> choices=new List<Button>();
        internal void OpenCollection(bool second)
        {
            if(Active==1)Stories=second;else Monthly=second;
            Selected=0;Page(Active);
        }
        void MailPage()
        {
            bool letters=Active==1,second=letters?Stories:Monthly;
            wasPaused=fox.Book.Bond.Paused;
            Postcard=null;choices.Clear();
            if(wasPaused)
            {
                var pause=Card(body,0,0,720,450);
                Photo(pause,Move.Letter,279,49,162);
                Text(pause,"让信纸也歇一会儿",269,226,20,Ink,true);
                Text(pause,"专属记忆已暂停。信箱、故事和纪念卡会在继续记录后重新打开。",155,279,13,Soft);
                Text(pause,"到「小冰的心事」选择「继续记录」，暂停期间的互动不会补记。",155,307,13,Soft);
                Hint("任务和计时仍然可用，原有日记与亲密度照常更新。");
                return;
            }
            var left=Card(body,0,0,231,450);
            reader=Card(body,245,0,475,450);
            Btn(left,letters?"小冰来信":"每周日记",12,13,99,36,delegate{OpenCollection(false);},second?Pale:Blue,second?Blue:White);
            Btn(left,letters?"故事集":"月度卡片",117,13,99,36,delegate{OpenCollection(true);},second?Blue:Pale,second?White:Blue);
            var scroll=Scroll(left,10,63,215,370);
            var list=new StackPanel{Width=193,HorizontalAlignment=HorizontalAlignment.Left};
            scroll.Content=list;
            var notes=MailDay.Recent(fox.Book.Bond);
            Action<int> present;
            if(letters && second)
            {
                var stories=MailStory.Chapters(fox.Book);
                for(int i=0;i<stories.Count;i++)
                {
                    var chapter=stories[i];
                    AddChoice(list,chapter.Title,(chapter.Open?"已收录  ·  ":"待解锁  ·  ")+chapter.Gate,chapter.Open?Sea:Soft);
                }
                present=delegate(int index){Story(stories[index],index);};
                Hint("已收录 "+stories.Count(s=>s.Open)+" / "+stories.Count+" 篇。第一次会留有日期，成长故事随亲密度解锁。");
            }
            else if(letters)
            {
                foreach(var note in notes)AddChoice(list,note.Day.ToString("M 月 d 日  ddd",CultureInfo.GetCultureInfo("zh-CN")),note.Summary(),Sea);
                present=delegate(int index){Letter(notes[index]);};
                Hint("每个有互动的日子写一封，随当天记录更新。信里只用互动统计，不读取聊天内容或任务名称。");
            }
            else
            {
                var periods=MailPeriod.Group(notes,second);
                foreach(var period in periods)AddChoice(list,period.Label,period.Days+" 天的互动足迹",Sea);
                present=delegate(int index){Period(periods[index]);};
                Hint(second?"月卡按自然月整理，可将当前卡片保存为高清 PNG 图片。":"每周一翻开新的一页。只归纳有互动的日子，点「月度卡片」可保存纪念图。");
            }
            if(choices.Count==0)
            {
                Text(left,"还在等第一份回忆",50,112,14,Soft);
                Photo(reader,Move.Letter,150,51,172);
                Text(reader,"从今天的一次摸摸开始",136,236,18,Ink,true);
                Text(reader,"摸摸脑袋、喂一份点心，或者一起完成专注。下次打开这里，就能读到我们的故事。",75,282,14,Soft,false,325);
                if(letters)Btn(reader,"先看看故事集",159,369,154,38,delegate{OpenCollection(true);},Sea,White);
                return;
            }
            Action<int> select=delegate(int n)
            {
                Selected=n;
                for(int i=0;i<choices.Count;i++)choices[i].Background=Paint(i==n?"#DCEEF9":"#F6FAFD");
                reader.Children.Clear();Postcard=null;present(n);
            };
            for(int i=0;i<choices.Count;i++)
            {
                int n=i;choices[i].Click+=delegate{select(n);};
            }
            select(Math.Min(Selected,choices.Count-1));
            if(Selected>4)scroll.ScrollToVerticalOffset((Selected-3)*68);
        }
        void AddChoice(StackPanel list,string title,string line,string color)
        {
            var outer=new Canvas{Width=193,Height=68};
            var item=Btn(outer,"",0,0,193,61,delegate{});
            var words=new Canvas{Width=166,Height=47};
            var name=Text(words,title,0,0,13,Ink,true);
            name.Width=166;name.TextTrimming=TextTrimming.CharacterEllipsis;
            var desc=Text(words,line,0,25,12,color);
            desc.Width=166;desc.TextTrimming=TextTrimming.CharacterEllipsis;
            item.Content=words;item.ToolTip=title+"\n"+line;
            System.Windows.Automation.AutomationProperties.SetName(item,title+"，"+line);
            choices.Add(item);list.Children.Add(outer);
        }
        void Letter(MailDay row)
        {
            var paper=Card(reader,16,15,441,364,"#FFFBF0");
            Text(paper,fox.Book.Link.Name==""?"写给桌前的你":"写给"+fox.Book.Link.Name,23,24,21,Ink,true);
            Text(paper,row.Day.ToString("yyyy  /  MM  /  dd"),24,61,13,Gold,true);
            Photo(paper,Move.Letter,327,7,96);
            Box(paper,23,103,392,1,0,"#EDDEBB");
            var text=Text(paper,row.Note(),24,129,16,Ink,false,387);
            text.LineHeight=27;
            Text(paper,"落款   ·   你的小冰",274,309,14,Gold,true);
            Text(reader,"一封只留在本机的小短信",23,401,13,Soft);
            Btn(reader,"让小冰递信",310,391,143,40,delegate{
                fox.PostMail();Hint("已把信交给小冰，收起窗口后它会找空当递给你。");
            },Sea,White);
        }
        void Story(MailStory story,int index)
        {
            Box(reader,16,15,441,139,14,story.Open?"#E3F4F1":"#EDF3F8");
            Text(reader,index<9?"初次相逢    /    "+(index+1).ToString("00"):"成长篇    /    "+(index-8).ToString("00"),39,37,13,Sea,true);
            Text(reader,story.Title,38,72,22,Ink,true);
            Text(reader,story.Gate,39,114,13,Soft);
            Photo(reader,story.Open?(index<9?Move.Album:Move.Wish):Move.Peek,313,20,129);
            if(story.Open)
            {
                Text(reader,story.Text,33,189,16,Ink,false,405).LineHeight=29;
                Box(reader,33,357,407,1,0,Rule);
                Text(reader,index<9?"依据第一次的记录写下的短篇":"亲密度打开了这一页",34,380,13,Soft);
            }
            else
            {
                Text(reader,"这一页还在等你",34,193,20,Ink,true);
                Text(reader,index==0?"初见日期随专属记忆清除后，不会从旧日记重新导入。":index<9?
                    "解锁条件  ·  "+BondState.Moments[index]+"\n下一次留下这份记录时，我会来这里写下故事。":
                    "解锁条件  ·  "+story.Gate+"\n目前亲密度 "+fox.Book.Points+"。摸摸我、给我点心或一起玩小游戏，都能慢慢靠近。",35,246,15,Soft,false,396);
            }
            Text(reader,"当前亲密度   "+fox.Book.Points+"    ·    "+fox.Book.Title,34,409,12,Sea,true);
        }
        void Period(MailPeriod p)
        {
            if(p.Month)
            {
                Postcard=Card(reader,16,14,441,361,"#F7FBFF");
                int season=((p.Start.Month+9)%12)/3;
                var sky=new Canvas{Width=439,Height=174,Clip=new RectangleGeometry(new Rect(0,0,439,174),15,15)};
                At(Postcard,sky,0,0);
                var picture=At(sky,new Image{Source=art.Grounds[season],Width=439,Height=174,Stretch=Stretch.UniformToFill},0,0);
                RenderOptions.SetBitmapScalingMode(picture,BitmapScalingMode.HighQuality);
                var ink=new LinearGradientBrush(Color.FromArgb(238,21,57,83),Color.FromArgb(8,21,57,83),new Point(0,0),new Point(.86,0));
                Box(sky,0,0,439,174,0,White).Background=ink;
                Text(sky,p.Label,21,24,15,White,true);
                Text(sky,Companion.Seasons[season]+"的来信",20,62,25,White,true);
                Text(sky,p.Days+" 天的温暖足迹",21,119,14,White,true);
                Photo(sky,Move.Letter,260,5,160);
                Text(Postcard,p.Caption(),19,193,16,Ink,true);
                var stats=p.Total.Facts();
                int columns=stats.Count<=4?2:3,spacing=stats.Count>9?20:26;
                for(int i=0;i<stats.Count;i++)
                {
                    int x=20+(i%columns)*(400/columns),y=228+(i/columns)*spacing;
                    Box(Postcard,x,y+8,5,5,3,"#6BA79B");
                    var fact=Text(Postcard,stats[i],x+12,y,stats.Count>9?12:13,Soft);
                    fact.Width=400/columns-13;fact.TextTrimming=TextTrimming.CharacterEllipsis;
                }
                Box(Postcard,20,313,397,1,0,Rule);
                Text(Postcard,"小冰   ·   我们的月度纪念卡",20,326,13,Sea,true);
                Text(Postcard,p.Start.ToString("yyyy  /  MM"),336,326,12,Soft);
                Text(reader,"只保存卡片，不含文件路径或任务名称",20,404,12,Soft);
                Btn(reader,"保存为 PNG",315,391,138,40,delegate{
                    try
                    {
                        string file=LocalExports.Picture(p.Start.ToString("yyyy-MM")+"-月度纪念卡", SaveCard);
                        Hint(LocalExports.Saved(file));
                        status.ToolTip=file;
                    }
                    catch(Exception){Hint(LocalExports.Failure,true);}
                },Blue,White);
                return;
            }
            Box(reader,17,16,439,114,13,Mint);
            Text(reader,p.Label,36,32,14,Sea,true);
            Text(reader,"这一周，有 "+p.Days+" 天的小事",35,58,19,Ink,true);
            Text(reader,p.Caption(),36,97,13,Sea);
            Photo(reader,Move.Album,327,18,110);
            var list=new StackPanel{Width=411,HorizontalAlignment=HorizontalAlignment.Left};
            foreach(var row in p.Notes)
            {
                var day=new StackPanel{Margin=new Thickness(2,7,6,10)};
                day.Children.Add(new TextBlock{Text=row.Day.ToString("M 月 d 日  ddd",CultureInfo.GetCultureInfo("zh-CN")),
                    FontSize=14,FontWeight=FontWeights.SemiBold,Foreground=Paint(Blue)});
                day.Children.Add(new TextBlock{Text=row.Note().Split('\n')[0],TextWrapping=TextWrapping.Wrap,
                    FontSize=14,LineHeight=23,Margin=new Thickness(0,6,0,5),Foreground=Paint(Ink)});
                day.Children.Add(new TextBlock{Text=row.Summary(),TextWrapping=TextWrapping.Wrap,FontSize=12,LineHeight=20,Foreground=Paint(Sea)});
                day.Children.Add(new Border{Height=1,Margin=new Thickness(0,12,0,0),Background=Paint(Rule)});
                list.Children.Add(day);
            }
            Scroll(reader,23,146,431,289).Content=list;
        }
        internal void SaveCard(Stream output)
        {
            if(Postcard==null || fox.Book.Bond.Paused)throw new InvalidOperationException();
            var visual=(Border)Postcard.Parent;
            Root.UpdateLayout();
            var frame=new RenderTargetBitmap(1323,1083,288,288,PixelFormats.Pbgra32);
            var host=new DrawingVisual();
            using(var dc=host.RenderOpen())
            {
                dc.DrawRectangle(Brushes.White,null,new Rect(0,0,441,361));
                dc.DrawRectangle(new VisualBrush(visual){Stretch=Stretch.Fill},null,new Rect(0,0,441,361));
            }
            frame.Render(host);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(frame));png.Save(output);
        }
    }
}
