using System;

namespace Xiaobing
{
    // Playback advances in real milliseconds, but the scrubber and both step
    // buttons address exact sample indices, including nonuniform story beats.
    internal sealed class StudioPlayback106
    {
        internal int Clip { get; private set; }
        internal int Duration { get; private set; }
        internal int Count { get; private set; }
        internal double Time { get; private set; }
        internal bool Playing { get; private set; }
        internal bool Loop = true;
        internal bool Finished { get; private set; }
        internal bool Story { get { return Clip >= Trail111.Walk; } }
        internal int Index {
            get { return Story ? Motion106.StoryIndex(Clip,Time) : Motion106.Index((Move)Clip,Time); }
        }

        internal StudioPlayback106(int clip,bool play) { Playing=play; Select(clip); }

        internal void Select(int clip) {
            if (Duration!=0 && Clip==clip) return;
            Clip=clip;
            Duration=Trail111.Length(clip);
            Count=Story ? Motion106.StoryCount(clip) : Motion106.Count;
            Time=0;
            Finished=false;
        }

        internal void Seek(int index) {
            index=Math.Max(0,Math.Min(Count-1,index));
            Time=Story ? Motion106.StoryAt(Clip,index) : Motion106.At((Move)Clip,index);
            Playing=Finished=false;
        }

        internal void Step(int offset) {
            int n=Index+offset;
            Seek(Loop ? ((n%Count)+Count)%Count : n);
        }

        internal void Toggle() {
            if (Playing) { Seek(Index); return; }
            if (Finished || (!Loop && Index==Count-1)) Restart();
            else Playing=true;
        }

        internal void Restart() { Time=0; Finished=false; Playing=true; }

        internal void Advance(double elapsed) {
            if (!Playing || elapsed<=0) return;
            Time+=elapsed;
            if (Time<Duration) return;
            if (Loop) Time%=Duration;
            else { Seek(Count-1); Finished=true; }
        }
    }
}
