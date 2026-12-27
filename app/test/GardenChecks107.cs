using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class GardenChecks107
    {
        static BitmapSource Shot(FrameworkElement root,string file){
            root.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
            root.Arrange(new Rect(root.DesiredSize));root.UpdateLayout();
            var pic=new RenderTargetBitmap((int)root.ActualWidth,(int)root.ActualHeight,96,96,PixelFormats.Pbgra32);
            pic.Render(root);pic.Freeze();Save(pic,file);return pic;
        }
        static void Save(BitmapSource b,string file){
            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));
            using(var stream=File.Create(file))enc.Save(stream);
        }
        static void Album(BitmapSource[] pics,string dir){
            var v=new DrawingVisual();
            using(var d=v.RenderOpen()){
                d.DrawRectangle(PlayArt.Ink("#E6F1F7"),null,new Rect(0,0,1240,1860));
                var f=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
                var co=System.Globalization.CultureInfo.CurrentCulture;
                d.DrawText(new FormattedText("小冰的四季庭院",co,FlowDirection.LeftToRight,f,33,PlayArt.Ink("#1B3D5C"),1.0),new Point(31,21));
                d.DrawText(new FormattedText("右键小冰  /  庭院     ·     八款小游戏",co,FlowDirection.LeftToRight,f,19,PlayArt.Ink("#207675"),1.0),new Point(874,36));
                for(int j=0;j<8;j++){
                    int i=(j+4)%8;
                    d.DrawImage(pics[i],new Rect(26+604*(j%2),87+440*(j/2),584,420));
                }
            }
            var b=new RenderTargetBitmap(1240,1860,96,96,PixelFormats.Pbgra32);b.Render(v);
            Save(b,Path.Combine(dir,"Garden107.png"));
        }
        static void Cast(GardenRun g,Action<bool,string> test){
            var fish=(GardenFishing107)g.Extra;
            g.Key(Key.Space);
            for(int i=0;i<122 && fish.State!=GardenFishing107.Phase.Bite;i++)g.Step(.038);
            test(fish.State==GardenFishing107.Phase.Bite,"fishing bite cue");
        }
        static void Solve(GardenRun g,Action<bool,string> test){
            for(int guard=0;guard<1800 && !g.Won;guard++){
                switch(g.Kind){
                    case GameKind.Ball:g.MoveTo(g.Forecast);g.Key(Key.Space);g.Step(1.25);break;
                    case GameKind.Hide:g.Key((Key)((int)Key.D1+g.Hole));g.Step(1.1);break;
                    case GameKind.Fly:g.MoveTo(g.TargetX);g.Key(Key.Space);g.Step(1.01);break;
                    case GameKind.Snow:g.Hover(g.TargetX,190);g.Step(.048);break;
                    case GameKind.Pairs:
                        var pairs=(GardenPairs107)g.Extra;int target=g.Score;
                        for(int i=0;i<12;i++)if(pairs.Card(i)==target){
                            Point p=GardenPairs107.Center(i);g.Click(p.X,p.Y);g.Step(.28);
                        }
                        break;
                    case GameKind.Lights:
                        var lights=(GardenLights107)g.Extra;
                        if(lights.Energized){g.Step(2.9);break;}
                        g.Key(Key.H);g.Key(Key.Space);g.Step(.21);break;
                    case GameKind.Jump:
                        var jump=(GardenJump107)g.Extra;
                        if(!jump.InAir && jump.SecondsToCloud<.48)g.Key(Key.Space);g.Step(.043);break;
                    case GameKind.Fishing:
                        Cast(g,test);g.Click(145,156);g.Step(1.32);break;
                }
            }
            test(g.Won,"integrated playthrough "+g.Kind);
        }
        static void Showcase(GardenRun g,Action<bool,string> test){
            g.Start();
            switch(g.Kind){
                case GameKind.Ball:g.Step(.54);g.Hover(g.Forecast,225);break;
                case GameKind.Hide:g.Step(.66);g.Hover(g.X,265);break;
                case GameKind.Fly:g.Step(1.06);g.Hover(g.TargetX,g.TargetY);break;
                case GameKind.Snow:g.MoveTo(439);g.Step(.95);break;
                case GameKind.Pairs:g.Key(Key.H);g.Step(.96);break;
                case GameKind.Lights:
                    g.Step(.54);for(int n=0;n<80 && !((GardenLights107)g.Extra).Energized;n++){g.Key(Key.H);g.Key(Key.Space);g.Step(.23);}
                    g.Step(.53);break;
                case GameKind.Jump:g.Step(1.42);g.Click(240,124);g.Step(.36);break;
                case GameKind.Fishing:Cast(g,test);g.Step(.38);break;
            }
        }
        static void FishingOutfits(Sprites a,Action<bool,string> test,string dir){
            var fox=new Companion();
            for(int theme=0;theme<=28;theme++){
                fox.D8.Theme=theme;
                var g=new GardenRun(GameKind.Fishing,theme+11);
                g.Start();
                var view=new LawnView(a,fox){Game=g};
                view.Measure(new Size(672,378));view.Arrange(new Rect(0,0,672,378));
                for(int i=0;i<6;i++){
                    if(i==1){g.Click(412,237);g.Step(.34);}
                    if(i==2)g.Step(.77);
                    if(i==3){for(int k=0;k<90 && ((GardenFishing107)g.Extra).State!=GardenFishing107.Phase.Bite;k++)g.Step(.035);}
                    if(i==4){g.Key(Key.Space);g.Step(.5);}
                    if(i==5)g.Step(.75);
                    view.InvalidateVisual();view.UpdateLayout();
                    var r=new RenderTargetBitmap(672,378,96,96,PixelFormats.Pbgra32);r.Render(view);
                    var c=new int[146*157];r.CopyPixels(new Int32Rect(74,117,146,157),c,584,0);
                    int white=0;foreach(int color in c)if(((color>>16)&255)>200 && (color&255)>190)white++;
                    test(white>230 && g.Score==(i==5?1:0),"fishing pose "+theme+"-"+i);
                    if((theme==0 || theme==19) && i==4)Save(r,Path.Combine(dir,"rod-"+theme+".png"));
                }
            }
            Console.WriteLine("Fishing: ready, cast, wait, bite, reel and settle, 29 looks x 6 renders OK.");
        }
        static void CheckLimits(Action<bool,string> test){
            for(int i=1;i<60;i++){
                var fish=new GardenRun(GameKind.Fishing,i);fish.Start();
                fish.Click(0,0);fish.Step(.92);fish.Click(1,1);
                test(fish.Misses==1 && fish.Score==0,"early reel");
                fish.Step(.89);Cast(fish,test);fish.Paused=true;fish.Step(6);fish.Key(Key.Space);
                test(((GardenFishing107)fish.Extra).State==GardenFishing107.Phase.Bite && fish.Score==0,"bite paused");
                fish.Start();fish.Step(2.38);test(fish.Misses==2,"late reel");
                Solve(fish,test);
                var hide=new GardenRun(GameKind.Hide,i);hide.Start();
                hide.Click(hide.X,338);test(hide.Shown && hide.Score==1,"numbered bush clickable");
                double time=i*.31;
                foreach(double error in new[]{-79.0,-77.0,0.0,77.0,79.0}){
                    var ball=new GardenRun(GameKind.Ball,i);ball.Start();ball.Step(time);
                    ball.Hover(ball.Forecast+error,224);
                    bool green=ball.Aligned;
                    ball.Key(Key.Space);ball.Step(.83);
                    test(green==(ball.Score==1),"ball aim matches catch");
                }
            }
        }
        internal static void Run(Sprites a,string root,Action<bool,string> test,bool deep){
            string dir=Path.Combine(root,"Garden107");Directory.CreateDirectory(dir);
            var state=new Storage(Path.Combine(dir,Guid.NewGuid().ToString("N")));
            var book=state.Open(DateTime.Today);
            var f=new Companion(book,()=>state.Save(book));f.LocalTime(DateTime.Now,1010);
            var menu=new Panel(f,a,()=>1100,2,delegate{},delegate{},delegate{});
            int selected=-1;menu.StartGame=kind=>selected=(int)kind;
            menu.OpenGarden();Shot(menu.Root,Path.Combine(dir,"Menu107.png"));
            var shots=new BitmapSource[8];int[] themes={17,4,13,19,27,16,19,22};
            for(int i=0;i<8;i++){
                var k=(GameKind)i;
                var btn=menu.Find<Button>("Play"+i);btn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Point end=btn.TranslatePoint(new Point(btn.ActualWidth,btn.ActualHeight),menu.Root);
                test(selected==i && btn.ActualHeight>=45 && end.Y<=507,"menu "+k+" "+end);
                f.D8.Theme=themes[i];f.ChooseSeason(1+(i%4));int points=book.Points;
                var w=new GardenWindow(a,f,()=>1400,k,new Rect(0,0,950,690));
                var g=w.Round;
                test(g.Score==0 && !g.Started && g.Credit(f,1300)==0,"cannot skip "+k);
                w.Press107(Key.Enter,false);
                var b=w.Find<Button>("Tempo");if(w.Slow107)b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));w.Tick107(.05);
                test(Math.Abs(g.Time-.036)<.00001 && w.Slow107,"slow tick "+k);
                w.Press107(Key.P,false);
                double saved=g.Time;w.Tick107(5);g.Step(3);g.Key(Key.Space);g.Click(222,250);
                test(g.Time==saved && g.Paused && !g.Won && g.Score==0,"pause "+k);
                w.Press107(Key.P,false);test(!g.Paused,"resume "+k);
                if(k==GameKind.Snow){
                    w.Press107(Key.Right,false);
                    for(int q=0;q<12;q++)w.Tick107(.016);
                    w.Release107(Key.Right);double x=g.X;w.Tick107(.06);
                    test(x>336 && g.X==x,"snow stop on key release");
                }
                Solve(g,test);
                w.Refresh();w.Refresh();
                test(g.Credited && g.Credit(f,1650)==0 && book.Points==points+6 && book.Page.Wins==i+1,"one award "+k);
                test(book.Page.Text().Contains(GardenRun.Titles[i]),"diary "+k);
                w.Play();test(w.Round.Score==0 && w.Round!=g,"replay "+k);
                b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                w.Field.Game=new GardenRun(k,1029+i);g=w.Round;
                Showcase(g,test);w.Refresh();
                shots[i]=Shot(w.Root,Path.Combine(dir,"Play-"+k+".png"));
                if(k==GameKind.Fishing){
                    g.Click(1,1);g.Step(.61);w.Refresh();
                    Shot(w.Root,Path.Combine(dir,"Reel.png"));
                }
                w.Close();
            }
            var reload=state.Open(DateTime.Today);
            test(!state.Error && reload.Page.Wins==8 && (reload.Seven.Games&255)==255 && reload.Points==book.Points,"all 8 games persist");
            Album(shots,dir);
            if(deep){
                CheckLimits(test);FishingOutfits(a,test,dir);
                PairsChecks107.Run(a,dir,test);JumpChecks107.Run(a,dir,test);LightsChecks107.Run(a,dir,test);
            }
            Console.WriteLine("Garden 107: all 8 menus, both speeds, pause, replay, one credit, day counts and save reload OK.");
        }
    }
}
