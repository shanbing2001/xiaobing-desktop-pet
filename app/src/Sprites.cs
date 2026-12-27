using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Markup;

namespace Xiaobing
{
    internal sealed partial class Sprites
    {
        private readonly BitmapSource[,] pictures = new BitmapSource[107, 8];
        internal const int W = 192, H = 208;
        internal static readonly int[] Counts = {7,8,8,4,5,8,6,6,6,8,8,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6};
        // The desktop initially needs just the fox. Decode optional scenes and
        // poses on first use, then keep the immutable resources for reuse.
        static readonly int[] sheets={0,11,14,19,27,32,43,49,55,65,81,107};
        readonly long[] usedAt=new long[sheets.Length-1];
        internal void TrimSheets(long now)
        {
            TrimRest110(now);
            bool released=false;
            for(int k=1;k<usedAt.Length;k++)
            {
                if(pictures[sheets[k],0]==null || now-usedAt[k]<150000)continue;
                for(int row=sheets[k];row<sheets[k+1];row++)for(int col=0;col<8;col++)pictures[row,col]=null;
                released=true;
            }
            if(released){looks.Clear();lookOrder.Clear();}
        }
        internal static long SampleTime {get{return System.Diagnostics.Stopwatch.GetTimestamp()/(System.Diagnostics.Stopwatch.Frequency/1000);}}
        BitmapSource[] gifts,grounds,toys;
        BitmapSource moon,aurora;
        internal BitmapSource[] Gifts
        {
            get {return gifts??(gifts=Regions("Gifts.png",new Int32Rect(36,175,331,379),new Int32Rect(369,242,397,269),
                new Int32Rect(770,160,293,400),new Int32Rect(1079,185,347,367),
                new Int32Rect(1440,204,347,325),new Int32Rect(1803,175,348,367)));}
        }
        internal BitmapSource[] Grounds
        {
            get {return grounds??(grounds=Regions("Garden.png",new Int32Rect(4,4,828,461),new Int32Rect(840,4,828,461),
                new Int32Rect(4,475,828,461),new Int32Rect(840,475,828,461)));}
        }
        internal BitmapSource[] Toys
        {
            get {return toys??(toys=Regions("Toys.png",new Int32Rect(5,210,317,316),new Int32Rect(340,231,358,280),
                new Int32Rect(709,203,362,319),new Int32Rect(1076,175,357,355),
                new Int32Rect(1453,205,379,309),new Int32Rect(1849,201,311,329)));}
        }
        internal BitmapSource Moon
        {
            get {return moon??(moon=Regions("Moon.png",new Int32Rect(36,96,1702,739))[0]);}
        }
        internal BitmapSource Aurora
        {
            get {return aurora??(aurora=Decode("Aurora.png"));}
        }
        static BitmapSource Decode(string key)
        {
            using(var file=Resource(key))
            {
                var image=new PngBitmapDecoder(file,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad).Frames[0];
                image.Freeze();return image;
            }
        }
        static BitmapSource[] Regions(string key,params Int32Rect[] crops)
        {
            var source=Decode(key);
            var parts=new BitmapSource[crops.Length];
            for(int n=0;n<crops.Length;n++)
            {
                parts[n]=new CroppedBitmap(source,crops[n]);parts[n].Freeze();
            }
            return parts;
        }
        internal Sprites()
        {
            Load("Fox.png",0,11,8);
        }
#if VERIFY
        internal bool SheetReady(int row){return pictures[row,0]!=null;}
        internal int OutfitCount {get{return looks.Count;}}
#endif
        void EnsureSheet(int row)
        {
            if(row<11)return;
            if(row<14)Load("Extras.png",11,3,6);
            else if(row<19)Load("Friends.png",14,5,6);
            else if(row<27)Load("Deluxe.png",19,8,6);
            else if(row<32)Load("Seasons.png",27,5,6);
            else if(row<43)Load("Spirit.png",32,11,6);
            else if(row<49)Load("Hearth.png",43,6,6);
            else if(row<55)Load("Life.png",49,6,6);
            else if(row<65)Load("Soul.png",55,10,6);
            else if(row<81)Load("Resonance.png",65,16,6);
            else Load("Dawn.png",81,26,6);
        }
        static Stream Resource(string key)
        {
            Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(key);
            if (s == null) throw new InvalidDataException(key);
            return s;
        }
        static internal FrameworkElement MakePanel(string file="Panel.xaml")
        {
            using (Stream s = Resource(file)) return (FrameworkElement)XamlReader.Load(s);
        }
        private void Load(string file,int start,int rows,int cols)
        {
            AttachSheet(Decode(file),file,start,rows,cols);
        }
        void AttachSheet(BitmapSource source,string file,int start,int rows,int cols)
        {
            if(pictures[start,0]!=null)return;
            if(source.PixelWidth!=W*cols || source.PixelHeight!=H*rows)throw new InvalidDataException(file);
            for (int r = 0; r < rows; r++)
            for (int c = 0; c < Counts[start+r]; c++)
            {
                var image = new CroppedBitmap(source,new Int32Rect(c*W, r*H, W, H));
                image.Freeze();
                pictures[start+r,c] = image;
            }
        }
        // Decode the costly optional sheets in a worker. Only frozen bitmaps
        // cross the dispatcher boundary. The regular on-demand path remains
        // available if a touch arrives before the idle publication.
        bool loaded102;
        internal void StartWarm102()
        {
            if(loaded102)return;
            loaded102=true;
            var ui=System.Windows.Threading.Dispatcher.CurrentDispatcher;
            System.Threading.ThreadPool.QueueUserWorkItem(delegate{
                string[] keys={"Extras.png","Dawn.png","Friends.png","Deluxe.png"};
                int[] starts={11,81,14,19},sizes={3,26,5,8};
                for(int k=0;k<keys.Length;k++){
                    int start=starts[k],rows=sizes[k];string name=keys[k];
                    if(ui.HasShutdownStarted)return;
                    try{
                        // BitmapFrame retains a thread-affine decoder even when frozen.
                        // Detach the pixel buffer before publishing the sheet.
                        BitmapSource frame=Decode(name);
                        if(frame.Format!=PixelFormats.Bgra32)frame=new FormatConvertedBitmap(frame,PixelFormats.Bgra32,null,0);
                        int w=frame.PixelWidth,h=frame.PixelHeight;
                        if(w!=W*6 || h!=H*rows)return;
                        var data=new byte[w*h*4];frame.CopyPixels(data,w*4,0);
                        if(ui.HasShutdownStarted)return;
                        ui.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background,new Action(delegate{
                            if(pictures[start,0]!=null)return;
                            var sheet=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,data,w*4);
                            sheet.Freeze();AttachSheet(sheet,name,start,rows,6);
                            int slot=Array.IndexOf(sheets,start);if(slot>=0)usedAt[slot]=SampleTime;
                        }));
                    }catch(System.IO.IOException){return;}
                    catch(System.InvalidOperationException){return;}
                    catch(System.NotSupportedException){return;}
                }
            });
        }
        internal BitmapSource this[Frame frame]
        {
            get
            {
                if(frame.Row>=11){int k=1;while(k+1<usedAt.Length && frame.Row>=sheets[k+1])k++;usedAt[k]=SampleTime;}
                if(pictures[frame.Row,0]==null)EnsureSheet(frame.Row);
                BitmapSource image = pictures[frame.Row,frame.Column];
                if (image == null) throw new InvalidDataException("Frame " + frame);
                if(image is CroppedBitmap){
                    int centre=HindCentre(frame);
                    if(centre!=0) pictures[frame.Row,frame.Column]=image=SeatedPaws(frame,image,centre);
                }
                return image;
            }
        }
    }

    internal sealed partial class PetView : Grid
    {
        internal readonly Image Fox;
        internal const int TopSpace = 46;
        internal double Scale { get; private set; }
        internal Action OpenChat;
        internal readonly Kinetics Motion=new Kinetics();
        readonly Spark spark=new Spark{IsHitTestVisible=false,ClipToBounds=true};
        readonly RotateTransform sway=new RotateTransform();
        readonly TranslateTransform lift=new TranslateTransform();
        private readonly Border tip;
        private readonly TextBlock label;
        private readonly Image keepsake;
        private readonly Image flake;
        private readonly TranslateTransform flakeOffset = new TranslateTransform();

        internal PetView()
        {
            Background = null;
            Fox = new Image {
                Stretch = Stretch.Fill, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0,TopSpace,0,0), Cursor = System.Windows.Input.Cursors.Hand,
                ToolTip = null
            };
            RenderOptions.SetBitmapScalingMode(Fox, BitmapScalingMode.HighQuality);
            label = new TextBlock {
                Foreground = Brushes.White, FontSize = 13, FontFamily = new FontFamily("Microsoft YaHei UI"),
                FontWeight = FontWeights.Medium, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.NoWrap, TextTrimming=TextTrimming.CharacterEllipsis,MaxWidth=204
            };
            tip = new Border {
                Child=label, Background = new SolidColorBrush(Color.FromArgb(243,29,58,98)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(185,150,223,251)),
                Padding = new Thickness(13,7,13,8), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16), HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0,7,0,0),
                Visibility = Visibility.Collapsed, IsHitTestVisible = false
            };
            keepsake = new Image { Width=25, Height=25, Margin=new Thickness(0,0,7,0), Visibility=Visibility.Collapsed };
            RenderOptions.SetBitmapScalingMode(keepsake,BitmapScalingMode.HighQuality);
            var row = new StackPanel { Orientation=Orientation.Horizontal };
            tip.Child=null; label.VerticalAlignment=VerticalAlignment.Center;
            row.Children.Add(keepsake); row.Children.Add(label); tip.Child=row;
            var group = new TransformGroup(); group.Children.Add(new RotateTransform(0)); group.Children.Add(flakeOffset);
            flake = new Image { Width=23, Height=23, HorizontalAlignment=HorizontalAlignment.Center,
                VerticalAlignment=VerticalAlignment.Top, Visibility=Visibility.Collapsed, IsHitTestVisible=false,
                RenderTransformOrigin=new Point(0.5,0.5), RenderTransform=group };
            RenderOptions.SetBitmapScalingMode(flake,BitmapScalingMode.HighQuality);
            var motion=new TransformGroup();motion.Children.Add(breath);motion.Children.Add(sway);motion.Children.Add(lift);
            Fox.RenderTransformOrigin=new Point(.5,.29);Fox.RenderTransform=motion;
            tip.IsHitTestVisible=true;tip.Cursor=System.Windows.Input.Cursors.Hand;
            tip.ToolTip="点气泡快捷回复，双击打开手记";
            tip.MouseLeftButtonDown+=delegate(object sender,System.Windows.Input.MouseButtonEventArgs e)
            {e.Handled=true;BubbleClick(e.ClickCount);};
            Children.Add(Fox); AddLayers(motion);Children.Add(flake);Children.Add(spark);Children.Add(trace);Children.Add(tip);
            SetScale(1);
        }
        internal void SetScale(double scale)
        {
            Scale = scale;
            Fox.Width = Math.Round(Sprites.W * scale);
            Fox.Height = Math.Round(Sprites.H * scale);
            Width = Math.Max(Fox.Width, 236); Height = TopSpace + Fox.Height;
        }
        internal void Animate(Move move,long t,long age)
        {
            double y=Motion.Advance(t,move,age)*Scale;
            if(sway.Angle!=Motion.Angle)sway.Angle=Motion.Angle;
            if(lift.Y!=y)lift.Y=y;
            Breathe(move,t,age);spark.Animate(move==Move.Applaud?Move.Cheer:move,age);
        }
        internal void Draw(ImageSource frame, string message)
        {
            if (Fox.Source != frame) Exchange(frame);
            ShowSign(message.Contains("计时") && message.Contains("到"));
            if (bubbleMessage != message)
            {
                StartText(message);
                FitLine();tip.ToolTip=message+"  ·  单击回复，双击手记";
                tip.Visibility = message.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
            }
        }
        void FitLine()
        {
            label.MaxWidth=keepsake.Source==null?204:174;
            label.FontSize=Math.Max(10.5,Math.Min(13,label.MaxWidth/Math.Max(1,bubbleMessage.Length)));
        }
        internal void SetGift(BitmapSource item)
        {
            if (keepsake.Source == item) return;
            keepsake.Source = item;FitLine();
            keepsake.Visibility = item == null ? Visibility.Collapsed : Visibility.Visible;
        }
        internal void Snow(BitmapSource item,double x,double y,double rotation)
        {
            if (item==null)
            {
                if (flake.IsVisible) flake.Visibility=Visibility.Collapsed;
                flake.Source = null; return;
            }
            flake.Source=item; flake.Visibility=Visibility.Visible;
            flakeOffset.X=x; flakeOffset.Y=y;
            ((RotateTransform)((TransformGroup)flake.RenderTransform).Children[0]).Angle=rotation;
        }
    }
}
