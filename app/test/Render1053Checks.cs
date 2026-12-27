using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class Render1053Checks
    {
        static bool Equal(int[] expected,int[] actual)
        {
            for(int i=0;i<actual.Length;i++)if(expected[i]!=actual[i])return false;
            return true;
        }

        static void Read(ImageSource source,int[] pixels)
        {
            var frame=(BitmapSource)source;
            if(frame.Format!=PixelFormats.Pbgra32 || frame.PixelWidth!=Sprites.W || frame.PixelHeight!=Sprites.H)
                throw new InvalidOperationException("Unexpected ink surface format.");
            frame.CopyPixels(pixels,Sprites.W*4,0);
        }

        internal static void Run(Sprites reference,Action<bool,string> check)
        {
            var sample=new Sprites();
            var expected=new int[Sprites.W*Sprites.H];
            var actual=new int[expected.Length];
            Ink102 plain=Ink102.Pose(Move.Idle,0,0);
            var surface=sample.Display102(plain,0,0,0,0,false,false);
            check(sample.IdleLayers1053==0,"plain atlas bypasses idle layer storage");

            // Exercise all 16 idle sources twice. The second pass has a different
            // gaze, smile, ear and tip on exactly the same clothing layers.
            for(int i=0;i<48;i++){
                int k=i%16,theme=i<32?19:6;
                var pose=Ink102.Pose(Move.Idle,k,theme);
                pose.key=new Frame(0,k>=5 && k<=11?1:0);
                pose.eyeX=Math.Sin(.29*i);pose.eyeY=Math.Cos(.22*i);
                pose.ruff110=i%3==0?0:.34;pose.tip110=i%2==0?0:.68;
                pose.earL=i%5==0?0:Math.Cos(.11*i);pose.tuft=.42*pose.earL;
                pose.lid=i%7==2?.84:0;pose.smile110=.75*Math.Sin(.51*i);
                int style=i<32?80:0,wear=i<32?128:16;
                Read(reference.Resolve102(pose,theme,style,wear,0,false,false),expected);
                var live=sample.Display102(pose,theme,style,wear,0,false,false);
                Read(live,actual);
                check(live==surface && Equal(expected,actual),"live clothing and expression "+i);
            }
            check(sample.IdleLayers1053==16,"one idle clothing layer per breathing phase");
            sample.TrimRest110(Sprites.SampleTime+45001);
            check(sample.IdleLayers1053==0,"expired idle clothes released");
            var seated=Ink102.Pose(Move.Idle,0,6);
            sample.Display102(seated,6,0,16,0,false,false);
            check(sample.IdleLayers1053==1,"reloaded one pose after expiry");

            // Dressed profiles retain their unwarped native pixels, not a
            // second display image. Varying expression must still repaint.
            foreach(int theme in new[]{3,8,19,28})foreach(Move move in new[]{Move.Left,Move.Right}){
                for(int i=0;i<4;i++){
                    var walk=Ink102.Pose(move,7,theme,i);
                    var first=sample.FittedLook(walk.key,theme,64,16,0,false,false,walk.phase,0,i);
                    var second=sample.FittedLook(walk.key,theme,64,16,0,false,false,walk.phase,0,i);
                    check(first==second && first.IsFrozen && first is BitmapSource,"native cached clothing profile");
                    walk.tail+=1.73;walk.headY-=.82;
                    Read(reference.Resolve102(walk,theme,64,16,0,false,false),expected);
                    Read(sample.Display102(walk,theme,64,16,0,false,false),actual);
                    check(Equal(expected,actual),"live profile "+theme+" "+move+" "+i);
                }
            }
            check(sample.OutfitCount<=160,"profile cache shares the clothing cap");
            sample.Trim102();
            check(sample.IdleLayers1053==0 && sample.OutfitCount==0,"hide releases clothing layers");
            Read(sample.Display102(plain,0,0,0,0,false,false),actual);
            Read(reference.Resolve102(plain,0,0,0,0,false,false),expected);
            check(Equal(expected,actual),"no stale channels on return to classic");
            Console.WriteLine("Render: 48 live idle frames, 32 biped and quadruped profiles, expiration and hide/reset OK");
        }
    }
}
