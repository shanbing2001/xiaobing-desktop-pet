using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class TailChecks105
    {
        internal static void Run(Sprites art,Action<bool,string> check)
        {
            // Read the five boundary samples at the painted tail root before
            // secondary tail motion. Check both coverage and colour so a wider
            // cut that merely erases fur cannot pass as a clean seam.
            const int width=72,height=16;
            var plate=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
            var visual=new DrawingVisual();
            var pixels=new uint[width*height];
            int frames=0;
            for(int t=1;t<=28;t++)if(Sprites.ClassicCut(t)==4){
                foreach(var move in new[]{Move.Right,Move.Left})for(int j=0;j<64;j++){
                    var pose=Ink102.Pose(move,j/4,t,j%4);
                    var image=art.FittedLook(pose.key,t,0,0,0,false,false,pose.phase,0,pose.between103);
                    using(var d=visual.RenderOpen()){
                        if(move==Move.Left)d.PushTransform(new MatrixTransform(-1,0,0,1,width,0));
                        d.DrawImage(image,new Rect(move==Move.Left?width+56-192:-56,-162,192,208));
                        if(move==Move.Left)d.Pop();
                    }
                    plate.Clear();plate.Render(visual);plate.CopyPixels(pixels,width*4,0);
                    bool fur=true,clear=true;
                    for(int x=57;x<=61;x++){
                        int i=(224-x-162)*width+x-56;
                        uint p=pixels[i],alpha=p>>24;
                        fur&=alpha>=36 && (p&255)>alpha*.61 && ((p>>8)&255)>alpha*.51;
                        clear&=(pixels[i+width]>>24)<=15;
                    }
                    check(fur && clear,"panda cuff seam "+t+" / "+move+" / "+j);
                    bool lined=true;
                    for(int x=113;x<=124;x++)
                        lined&=(pixels[(175-162)*width+x-56]>>24)>215;
                    check(lined,"pyjama hem below the last button "+t+" / "+move+" / "+j);
                    frames++;
                }
            }
            check(frames==1024,"all eight panda-derived cuts, both directions and all substeps");
        }
    }
}
