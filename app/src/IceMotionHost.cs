namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        internal bool StartIceMotion(string name){
            var chat=Extra as LinkWindow;
            if(!Ice.Animate || closing || retired || screenLocked || !IsVisible || Away || meetingAway ||
                chat==null || !chat.IsVisible || chat.Root.Width<700 || gate.Hide(Quiet) ||
                Settings!=null || House!=null || Journal!=null || Studio!=null || menu!=null || Court!=null ||
                bodyDown || faceDown95 || dragging || view.Fox.IsMouseCaptured || trip.Active || visit.Active ||
                Playing || Gliding || LeadingPaw || Opening100 || toy100!=0 || Now<labUntil100)return false;
            // The chat window is why Busy is true. Tick still renders finite
            // moves in that state; no need to clear Busy or start another timer.
            return buddy.PreviewIceMotion(name,Now);
        }
    }
    internal sealed partial class Companion
    {
        internal bool PreviewIceMotion(string name,long now){
            Move move=IceMotion.ClipFor(name);
            if(move==Move.Idle || !Book.Seven.Motion || S100.QuietMind || Book.MutedInvites ||
                Working || FocusEnd!=0 || Asleep || Stroking || OnTrip || Running || Pointer102.Down ||
                Book.Reminder || (important && now<until) || Visible100(now)!=0 || Show95(now)>=0 ||
                Pointer102.Visible(now)>=0)return false;
            // Begin is the pose-only path. Play would also record interactions,
            // award points, produce speech and potentially modify a diary.
            Begin(move,now);
            return true;
        }
    }
}
