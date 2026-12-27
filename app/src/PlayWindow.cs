using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Xiaobing
{
    internal sealed class PlayWindow:Window
    {
        internal int Selected=-1;
        internal readonly FrameworkElement Root;
        internal readonly Button[] Choices=new Button[9];
        readonly TextBlock note;
        const double W=632,H=470;
        static TextBlock TextOf(string value,double size,string color,bool bold=false)
        {
            return new TextBlock{Text=value,FontSize=size,Foreground=PlayArt.Ink(color),
                FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center};
        }
        static Button Chip(FrameworkElement item,string fill,string name)
        {
            var frame=new Border{Background=PlayArt.Ink(fill),CornerRadius=new CornerRadius(14),
                Child=item,BorderThickness=new Thickness(1.5),BorderBrush=Brushes.Transparent};
            var button=new Button{Content=frame,FontFamily=new FontFamily("Microsoft YaHei UI"),Cursor=Cursors.Hand,
                Margin=new Thickness(4,0,4,0),HorizontalContentAlignment=HorizontalAlignment.Stretch};
            button.Template=new ControlTemplate(typeof(Button)){VisualTree=new FrameworkElementFactory(typeof(ContentPresenter))};
            AutomationProperties.SetName(button,name);
            var accent=PlayArt.Ink("#4581BE");
            Action hover=delegate {frame.BorderBrush=button.IsMouseOver || button.IsKeyboardFocused?accent:Brushes.Transparent;};
            button.MouseEnter+=delegate{hover();};button.MouseLeave+=delegate{hover();};
            button.GotKeyboardFocus+=delegate{hover();};button.LostKeyboardFocus+=delegate{hover();};
            return button;
        }
        internal PlayWindow(Sprites art,Companion buddy,Rect work)
        {
            Title="小冰的玩具箱 · 10.6.2 灵动原生版";Topmost=true;ShowInTaskbar=false;
            WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;
            WindowStartupLocation=WindowStartupLocation.Manual;Background=Brushes.Transparent;
            double zoom=Math.Min(1,Math.Min((work.Width-16)/W,(work.Height-16)/H));
            Width=W*zoom;Height=H*zoom;Left=work.Left+(work.Width-Width)/2;Top=work.Top+(work.Height-Height)/2;
#if VERIFY
            Opacity=0;ShowActivated=false;
#endif
            var stack=new StackPanel();
            Root=new Border{Width=W,Height=H,CornerRadius=new CornerRadius(23),Background=PlayArt.Ink("#FCFDFF"),
                BorderThickness=new Thickness(1),BorderBrush=PlayArt.Ink("#BCD4E6"),Padding=new Thickness(16,16,16,11),Child=stack};
            TextElementFont(Root);Content=zoom==1?(object)Root:new Viewbox{Child=Root,Stretch=Stretch.Uniform};
            var hero=new Grid{Height=100,Margin=new Thickness(4,0,4,0),Background=Brushes.Transparent};
            hero.Clip=new RectangleGeometry(new Rect(0,0,590,100),17,17);
            hero.Children.Add(new Image{Source=art.Grounds[buddy.Season],Stretch=Stretch.UniformToFill});
            hero.Children.Add(new Border{Background=new LinearGradientBrush(Color.FromArgb(250,17,50,86),Color.FromArgb(18,25,104,154),0)});
            var title=new StackPanel{VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(21,0,0,0)};
            title.Children.Add(TextOf("小冰的玩具箱",23,"#FFFFFF",true));
            var sub=TextOf("选一件放到桌面，用鼠标陪小冰玩一会儿。",13,"#F5FBFF");
            sub.Margin=new Thickness(1,8,0,0);title.Children.Add(sub);
            hero.Children.Add(title);
            hero.Children.Add(new Image{Source=art[new Frame(42,4)],Height=101,Width=95,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,-3,91,0)});
            hero.Children.Add(new Image{Source=PlayArt.Get(4),Height=50,Width=50,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,0,180,0)});
            var cross=TextOf("×",19,"#163858");cross.HorizontalAlignment=HorizontalAlignment.Center;
            var close=Chip(cross,"#ECF9FFFF","收起玩具箱");close.Margin=new Thickness(0,10,10,0);close.VerticalAlignment=VerticalAlignment.Top;
            close.Width=close.Height=30;close.HorizontalAlignment=HorizontalAlignment.Right;close.Click+=delegate {Close();};
            hero.Children.Add(close);
            hero.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){if(!e.Handled && Mouse.LeftButton==MouseButtonState.Pressed)DragMove();};
            stack.Children.Add(hero);
            note=TextOf("右键桌面上的玩具或点心就能收起，闲置 45 秒也会自动收好。",12,"#47647F");
            note.HorizontalAlignment=HorizontalAlignment.Center;note.Margin=new Thickness(0,15,0,0);
            AddRow(stack,0,5,"一起玩","按住拖动，松手抛出。轻点玩具也可以。");
            AddRow(stack,5,4,"喂点心","拖到小冰嘴边，等它张嘴后松开。");
            stack.Children.Add(note);
            PreviewKeyDown+=delegate(object sender,KeyEventArgs e)
            {if(e.Key==Key.Escape){e.Handled=true;Close();}};
        }
        static void TextElementFont(FrameworkElement root)
        {
            root.SetValue(System.Windows.Documents.TextElement.FontFamilyProperty,new FontFamily("Microsoft YaHei UI"));
            TextOptions.SetTextRenderingMode(root,TextRenderingMode.Grayscale);
            RenderOptions.SetBitmapScalingMode(root,BitmapScalingMode.HighQuality);
        }
        void AddRow(StackPanel parent,int first,int count,string label,string description)
        {
            var line=new Grid{Height=47,Margin=new Thickness(7,0,7,0)};
            line.Children.Add(TextOf(label,15,"#163858",true));
            var right=TextOf(description,12,"#526D89");right.HorizontalAlignment=HorizontalAlignment.Right;
            line.Children.Add(right);parent.Children.Add(line);
            var row=new UniformGrid{Rows=1,Columns=count,Height=first==0?110:96};
            for(int i=first;i<first+count;i++)
            {
                int k=i;
                var card=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
                card.Children.Add(new Image{Source=PlayArt.Get(k),Width=first==0?65:57,Height=first==0?65:57});
                var word=TextOf(PlayArt.Names[k],13,"#183B58",true);
                word.HorizontalAlignment=HorizontalAlignment.Center;word.Margin=new Thickness(0,2,0,4);card.Children.Add(word);
                var item=Choices[k]=Chip(card,PlayArt.Tint[k],word.Text);
                string prompt=note.Text;
                item.Click+=delegate {Selected=k;Close();};
                item.MouseEnter+=delegate {note.Text=PlayArt.Hints[k];};
                item.MouseLeave+=delegate {note.Text=prompt;};
                row.Children.Add(item);
            }
            parent.Children.Add(row);
        }
    }
}
