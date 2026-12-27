using System;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

internal static class UpdateUiProof {
    const BindingFlags S=BindingFlags.Static|BindingFlags.NonPublic;
    const BindingFlags I=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static Type panel;
    static void Require(bool passed,string what){if(!passed)throw new Exception(what);}
    static Window Make(string name,params object[] args){
        return (Window)panel.GetMethod(name,S).Invoke(null,args);
    }
    static IEnumerable<T> Enumerate<T>(DependencyObject parent) where T:DependencyObject {
        if(parent is T)yield return (T)parent;
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(parent);i++){
            foreach(T child in Enumerate<T>(VisualTreeHelper.GetChild(parent,i)))yield return child;
        }
    }
    static void Shot(Window w,string name,double width,params string[] expected) {
        var element=(FrameworkElement)w.Content;
        ((ScrollViewer)element).Background=Brushes.White;
        element.Measure(new Size(width,Double.PositiveInfinity));
        int h=(int)Math.Ceiling(element.DesiredSize.Height);
        element.Arrange(new Rect(0,0,width,h));element.UpdateLayout();
        var texts=Enumerate<TextBlock>(element).Select(t=>t.Text).ToArray();
        string all=String.Join("\n",texts);
        foreach(var piece in expected)Require(all.Contains(piece),name+" missing element "+piece);
        Require(all.Contains("shanbing2001/xiaobing-desktop-pet")&&all.Contains("10.6.2"),name+" identity");
        foreach(var b in Enumerate<Button>(element)){
            var at=b.TransformToAncestor(element).Transform(new Point(0,0));
            Require(b.ActualWidth>=80 && at.X>=0 && at.X+b.ActualWidth<=width+1 && at.Y+b.ActualHeight<=h+1,
                name+" clipped button "+b.Content);
        }
        Require(h>=190&&h<700,"Unexpected dialog height "+h);
        var bitmap=new RenderTargetBitmap((int)width,h,96,96,PixelFormats.Pbgra32);
        var drawing=new DrawingVisual();
        using(var dc=drawing.RenderOpen()){
            var box=new Rect(0,0,width,h);
            dc.DrawRectangle(Brushes.White,null,box);
            dc.DrawRectangle(new VisualBrush(element),null,box);
        }
        bitmap.Render(drawing);
        var writer=new PngBitmapEncoder();writer.Frames.Add(BitmapFrame.Create(bitmap));
        using(var stream=File.Create(Path.Combine("checks",name+".png")))writer.Save(stream);
        Console.WriteLine("PASS "+name+" "+width+" x "+h);
        w.Close();
    }
    [STAThread] static void Main(){
        var app=new Application { ShutdownMode=ShutdownMode.OnExplicitShutdown };
        var assembly=Assembly.LoadFrom(@"app\bin\Xiaobing.exe");
        panel=assembly.GetType("Xiaobing.UpdateWindow",true);
        var rt=assembly.GetType("Xiaobing.ReleaseInfo",true);
        var r=Activator.CreateInstance(rt,true);
        rt.GetField("Version",I).SetValue(r,"10.6.3");
        rt.GetField("DeltaSize",I).SetValue(r,510874L);
        rt.GetField("ZipSize",I).SetValue(r,64438402L);
        rt.GetField("Notes",I).SetValue(r,"本地界面测试。用同一份签名清单校验版本和文件，更新前备份旧程序。");
        foreach(int width in new[]{454,380}) {
            string id="update-"+width+"-";
            Shot(Make("Checking"),id+"checking",width,"取消检查");
            Shot(Make("Outcome",null,true),id+"latest",width,"已是最新版本","查看发布页","知道了","6 小时");
            Shot(Make("Outcome","暂时连不上 GitHub。请检查网络并稍后重试，小冰可以继续使用。",false),id+"error",width,"关闭","查看发布页");
            rt.GetField("Patch",I).SetValue(r,true);
            Shot(Make("Offer",r,false),id+"offer",width,"增量包","下载并重启","稍后再说","查看发布页");
            var download=Make("Download",r);
            panel.GetMethod("Progress",I).Invoke(download,new object[]{240000L,510874L});
            Shot(download,id+"progress",width,"46%","取消更新");
            rt.GetField("Patch",I).SetValue(r,false);
            Shot(Make("Offer",r,true),id+"fallback",width,"完整包","61.45 MiB","下载并重启");
        }
        app.Shutdown();
    }
}
