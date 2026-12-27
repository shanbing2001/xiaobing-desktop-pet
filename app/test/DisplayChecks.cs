using System;
using System.IO;
using System.Windows;
using System.Runtime.Serialization.Json;
using Draw=System.Drawing;

namespace Xiaobing
{
    internal static class DisplayChecks
    {
        static bool Near(double x,double y){return Math.Abs(x-y)<.0001;}
        internal static void Run(string output,Action<bool,string> test)
        {
            var positions=new MonitorPlaces();
            Rect main=new Rect(0,0,1536,816),left=new Rect(-1700,-160,1700,940);
            var mini=new Rect(0,0,236,162);
            var edge=new Rect(left.Right-mini.Width,left.Bottom-mini.Height,mini.Width,mini.Height);
            positions.Save("main",main,new Rect(650,327,236,162));
            positions.Save("side",left,edge);
            test(positions.Preferred=="side" && positions.Saved.Count==2,"remember per-monitor points");
            test(positions.Locate("side",left,236,162)==edge.Location,"negative monitor edge");
            test(positions.Select(new[]{"main"},0)==0 && positions.Preferred=="side","fall back on unplug");
            test(positions.Select(new[]{"side","main"},1)==0 && positions.Select(new[]{"main","side"},0)==1,
                "return on reconnect irrespective of index");
            var scaled=new Rect(-1280,90,1280,690);
            var p=positions.Locate("main",scaled,280,186);
            test(Near(p.X,-780) && Near(p.Y,342),"relative centre after DPI and resolution changes");
            p=positions.Locate("side",scaled,280,186);
            test(Near(p.X,-280) && Near(p.Y,594),"right and bottom follow work area");
            var tiny=new Rect(-40,-25,78,90);
            test(positions.Locate("unknown",tiny,236,162)==tiny.TopLeft,"undersized screen remains reachable");
            foreach(double scale in new[]{1.0,1.25,1.5,1.75,2.0})
            {
                var area=new Rect(-2560/scale,-100/scale,2560/scale,1400/scale);
                for(int k=0;k<=10;k++)
                {
                    var fox=new Rect(area.X+(area.Width-236)*k/10,area.Y+(area.Height-162)*(10-k)/10,236,162);
                    positions.Save("side",area,fox);
                    p=positions.Locate("side",area,fox.Width,fox.Height);
                    test(Near(p.X,fox.X)&&Near(p.Y,fox.Y),"scaled monitor roundtrip");
                }
            }
            var diary=new Diary{Displays=positions};
            var serializer=new DataContractJsonSerializer(typeof(Diary));
            using(var stream=new MemoryStream())
            {
                serializer.WriteObject(stream,diary);stream.Position=0;
                var restored=(Diary)serializer.ReadObject(stream);
                test(restored.Displays.Saved.Count==2 && restored.Displays.Preferred=="side" &&
                    restored.Displays.Find("side").X==1 && restored.Displays.Find("side").Y==0,"screen save roundtrip");
            }
            positions.Save("main",main,mini);
            test(positions.Select(new[]{"side","main"},0)==1,"explicit move cancels old preference");
            for(int k=0;k<40;k++)positions.Save("temp-"+k,main,mini);
            test(positions.Saved.Count==24 && positions.Preferred=="temp-39","bounded places");
            test(DisplayWatcher.Resolve(Coverage.Clear,true,Coverage.Full)==Coverage.Full,"secondary focus retains fullscreen");
            test(DisplayWatcher.Resolve(Coverage.Clear,false,Coverage.Full)==Coverage.Clear,"active window covers video");
            test(DisplayWatcher.Resolve(Coverage.Clear,true,Coverage.Clear)==Coverage.Clear,"closed or minimized releases hold");
            test(DisplayWatcher.Resolve(Coverage.Transient,true,Coverage.Full)==Coverage.Full,"transient overlay on second screen");
            var bounds=new Draw.Rectangle(-2560,-120,2560,1440);
            var work=new Draw.Rectangle(-2560,-120,2560,1392);
            test(DisplayWatcher.Resolve(Coverage.Clear,true,ScreenCover.Classify(bounds,work,work,true,true))==Coverage.Clear,
                "maximized work area not mistaken for video");
            test(DisplayWatcher.Resolve(Coverage.Clear,true,ScreenCover.Classify(bounds,work,bounds,false,false))==Coverage.Full,
                "video fullscreen with negative origin");
            Console.WriteLine("Display memory, reconnect, multiple scales and fullscreen during secondary focus OK");
        }
    }
}
