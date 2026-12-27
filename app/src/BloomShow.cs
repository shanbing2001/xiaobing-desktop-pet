using System;
using System.Windows;
using System.Windows.Media;

namespace Xiaobing
{
    // One score for both the preview and the desktop. All beats are finite
    // painted actions. Nothing here changes a look, a timer or a diary.
    internal static partial class BloomShow
    {
        internal static readonly string[] Names={
            "掌心灯","围巾抱抱","星光来信","跳跳糖","花火拍手","彩虹冲刺",
            "爪尖球","转转风车","月环杂耍","追萤火","泡泡实验","星图探险"
        };
        internal sealed class Score
        {
            internal readonly Move[] steps;
            internal readonly int[] starts;
            internal readonly int length;
            internal Score(params Move[] poses){
                steps=poses;starts=new int[steps.Length];
                for(int i=0;i<steps.Length;i++){
                    starts[i]=length;
                    length+=Animation.Get(steps[i]).Duration;
                }
            }
            internal int Beat(long time){
                int index=0;
                while(index+1<steps.Length && time>=starts[index+1])index++;
                return index;
            }
        }
        static readonly Score[] scores={
            new Score(Move.Ask,Move.Paw,Move.Wave),
            new Score(Move.Scarf,Move.Cuddle,Move.PlushHeart),
            new Score(Move.Think,Move.Postcard,Move.Wave),
            new Score(Move.Paw,Move.Jump,Move.Jump,Move.Wag),
            new Score(Move.Applaud,Move.Cheer,Move.Applaud),
            new Score(Move.Rise,Move.Stride,Move.Stride,Move.Jump,Move.Land,Move.Wiggle),
            new Score(Move.Offer,Move.Hold,Move.Paw),
            new Score(Move.Ask,Move.Wind,Move.Paw,Move.Wave),
            new Score(Move.Offer,Move.Applaud,Move.Cuddle,Move.Wiggle),
            new Score(Move.Peek,Move.Think,Move.Paw),
            new Score(Move.Think,Move.Ask,Move.Wave,Move.Jump,Move.Wiggle),
            new Score(Move.Peek,Move.Draw,Move.Wave,Move.Peek)
        };
        internal static Score For(int id){return id>=0 && id<scores.Length?scores[id]:null;}
        internal static int Duration(int id){var score=For(id);return score==null?0:score.length;}
        internal static bool Play(Desktop host,int id){
            return host!=null && host.Dispatcher.CheckAccess() && For(id)!=null && host.StartBloom(id);
        }
        static readonly Rect foxBox=new Rect(0,0,Sprites.W,Sprites.H);
        static readonly Rect stage=new Rect(0,0,204,158);
        static readonly RectangleGeometry stageMask=Mask(stage,16);
        static readonly RectangleGeometry foxMask=Mask(foxBox,0);
        static RectangleGeometry Mask(Rect rect,double radius){
            var shape=new RectangleGeometry(rect,radius,radius);shape.Freeze();return shape;
        }
        internal static ImageSource Picture(Sprites art,int id,long ms){
            var score=For(id);
            if(art==null || score==null)return null;
            int age=(int)(Math.Max(0,ms)%score.length);
            int beat=score.Beat(age);
            Move move=score.steps[beat];
            int stamp=age-score.starts[beat];
            var fox=art.Preview106(Motion106.Sample(move,stamp,0),0,0,0);
            var group=new DrawingGroup{ClipGeometry=stageMask};
            using(var d=group.Open()){
                Stage(d,id,age/(double)score.length,move,stamp);
                d.PushTransform(new MatrixTransform(.722,0,0,.722,32.688,3.4));
                Draw(d,id,age,fox,true);
                d.Pop();
            }
            group.Freeze();
            var result=new DrawingImage(group);result.Freeze();
            return result;
        }
        internal sealed class Live
        {
            readonly DrawingGroup layer=new DrawingGroup{ClipGeometry=foxMask};
            readonly DrawingImage image;
            internal Live(){image=new DrawingImage(layer);}
            internal ImageSource Compose(int id,int age,ImageSource fox){
                // The desktop renderer may reuse a WriteableBitmap. Never
                // freeze the live tree or hold a stack of previous frames.
                using(var d=layer.Open()){
                    d.DrawRectangle(Brushes.Transparent,null,foxBox);
                    Draw(d,id,age,fox,false);
                }
                return image;
            }
        }
    }

    internal sealed partial class Companion
    {
        internal bool AllowsBloom(long t){
            return Book.Seven.Motion && !Book.MutedInvites && !S100.QuietMind && !Working &&
                FocusEnd==0 && !OnTrip && !Stroking && !Running && !Asleep && !Pointer102.Down &&
                !Book.Reminder && (!important || t>=until) && Visible100(t)==0 && Show95(t)<0 &&
                Pointer102.Visible(t)<0;
        }
        internal void BloomBeat(int id,int index,long t){
            var score=BloomShow.For(id);
            if(score==null || index<0 || index>=score.steps.Length)return;
            if(index==0)Contact(t);
            Begin(score.steps[index],t);
        }
        internal bool OwnsBloom(Move move,long began){return Action==move && since==began;}
        internal void EndBloom(Move move,long began,long now){
            if(savedAction==move && holdStart>=began && holdStart-savedAge==began){
                // A drag must not queue half of a choreographed pose for later.
                savedAction=Move.Idle;savedTail=null;hasNext=false;
            }
            if(OwnsBloom(move,began) && !Stroking && !Asleep && !Running && !OnTrip)Begin(Move.Idle,now);
        }
    }

    internal sealed partial class Desktop
    {
        int bloomId=-1,bloomPart;
        long bloomStart,bloomLast;
        BloomShow.Live bloomDrawing;
        bool ReadyForBloom(long t){
            // Invoked either by the growth page or directly from the tray.
            return !closing && !retired && !screenLocked && IsVisible && !Away && !meetingAway &&
                !gate.Hide(Quiet) && !bodyDown && !faceDown95 && !dragging && !view.Fox.IsMouseCaptured &&
                !trip.Active && !visit.Active && !Playing && !Gliding && !LeadingPaw &&
                toy100==0 && t>=labUntil100 && buddy.AllowsBloom(t);
        }
        internal bool StartBloom(int id){
            long now=Now;
            if(BloomShow.For(id)==null || !ReadyForBloom(now))return false;
            EndIntro100();
            bloomId=id;bloomPart=0;bloomStart=bloomLast=now;
            buddy.BloomBeat(id,0,now);
            return true;
        }
        void StopBloom(long t){
            if(bloomId<0)return;
            var score=BloomShow.For(bloomId);
            buddy.EndBloom(score.steps[bloomPart],bloomStart+score.starts[bloomPart],t);
            bloomId=-1;bloomDrawing=null;
        }
        bool HasBloomPose(){
            var score=BloomShow.For(bloomId);
            return score!=null && buddy.OwnsBloom(score.steps[bloomPart],bloomStart+score.starts[bloomPart]);
        }
        // Called immediately before Tick, which would otherwise end the outgoing
        // clip. Elapsed time, including a late frame, belongs to the whole score.
        void AdvanceBloom(long t){
            if(bloomId<0)return;
            long elapsed=t-bloomStart;
            var score=BloomShow.For(bloomId);
            if(elapsed<0 || elapsed>=score.length || t-bloomLast>900 || !HasBloomPose() ||
               !ReadyForBloom(t) || Opening100){StopBloom(t);return;}
            bloomLast=t;
            int part=score.Beat(elapsed);
            if(part==bloomPart)return;
            bloomPart=part;
            buddy.BloomBeat(bloomId,part,bloomStart+score.starts[part]);
        }
        ImageSource BloomOverlay(ImageSource image,long now){
            if(bloomId<0)return image;
            if(!HasBloomPose() || !ReadyForBloom(now) || Opening100 || now-bloomLast>900){
                StopBloom(now);return image;
            }
            long elapsed=now-bloomStart;
            if(elapsed<0 || elapsed>=BloomShow.Duration(bloomId))return image;
            if(bloomDrawing==null)bloomDrawing=new BloomShow.Live();
            return bloomDrawing.Compose(bloomId,(int)elapsed,image);
        }
    }
}
