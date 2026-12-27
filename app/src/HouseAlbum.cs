using System;
using System.Globalization;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using FilePath=System.IO.Path;

namespace Xiaobing
{
    internal sealed partial class HouseWindow
    {
#if VERIFY
        internal readonly string GardenAlbum=FilePath.Combine(InstallLocation.Root,"album-test-"+Guid.NewGuid().ToString("N"));
#else
        internal readonly string GardenAlbum=FilePath.Combine(InstallLocation.Root,"小冰的记忆","家园相册");
#endif
        string[] photos=new string[0];
        int current;
        internal void Snapshot()
        {
            if(EditMode!=null || album)return;
            try
            {
                var encoder=new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(Exploring?landscape.Portrait():Board.Portrait(2)));
                Directory.CreateDirectory(GardenAlbum);
                string name="小冰-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff",CultureInfo.InvariantCulture)+"-"+Guid.NewGuid().ToString("N").Substring(0,6)+".png";
                using(var file=new FileStream(FilePath.Combine(GardenAlbum,name),FileMode.CreateNew,FileAccess.Write,FileShare.None))
                    encoder.Save(file);
                D.Page.HousePhotos++;V.Buddy.Save();Toast("照片已放进家园相册。");Refresh();
            }
            catch(Exception){Toast("这一张没能保存，请检查家园相册是否可写。");}
        }
        void OpenAlbum()
        {
            if(V.BusyWater){Toast("等我浇完水再看相册吧。");return;}
            try
            {
                photos=Directory.Exists(GardenAlbum)?Directory.GetFiles(GardenAlbum,"小冰-*.png"):new string[0];
                Array.Sort(photos,StringComparer.Ordinal);
                album=true;confirmUntil=-1;ShowPart("Toast",false);Refresh();
                current=Math.Max(0,photos.Length-1);Browse(0);
            }
            catch(Exception){Toast("暂时打不开家园相册，请检查文件夹权限。");}
        }
        void Browse(int dir)
        {
            int n=photos.Length;
            current=Math.Max(0,Math.Min(n-1,current+dir));
            Btn("Prev").IsEnabled=current>0;Btn("Next").IsEnabled=current<n-1;
            var print=F<Image>("Print");print.Source=null;
            Label("Empty").Text="相册还是空的。回到小屋，给小冰拍张照片吧。";
            Label("Taken").Text="第一张合影，等你来拍";
            if(n==0)return;
            Label("Taken").Text=(current+1)+" / "+n;
            try
            {
                var info=new FileInfo(photos[current]);
                if(info.Length>32*1024*1024)throw new InvalidDataException();
                var image=new BitmapImage();
                using(var stream=info.OpenRead())
                {
                    image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;
                    image.DecodePixelWidth=864;image.StreamSource=stream;image.EndInit();image.Freeze();
                }
                print.Source=image;
                Label("Empty").Text="";
                Label("Taken").Text=info.LastWriteTime.ToString("yyyy 年 M 月 d 日   HH:mm:ss")+"     ·     "+(current+1)+" / "+n;
            }
            catch(Exception){Label("Empty").Text="这张照片暂时打不开，可以试试另一张。";}
        }
        void Back()
        {
            album=false;F<Image>("Print").Source=null;Refresh();
        }
    }
}
