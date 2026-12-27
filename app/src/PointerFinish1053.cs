using System;
using System.Windows;
using Draw=System.Drawing;
using Forms=System.Windows.Forms;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        bool ScarfTug1053
        {
            get {return buddy.TouchEnabled102 && buddy.Pointer102.Hit==Spot102.Scarf && buddy.Pointer102.Reach>=5;}
        }

        // Strokes, face gestures and drags use the same final cursor sample.
        // WPF can coalesce MouseMove before a very short press/move/release.
        void TrackPointer1053(Draw.Point at)
        {
            if(at==strokePos)return;
            long t=Now;
            if(buddy.Stroking){
                Travel102(at,t);
                double dx=(at.X-strokePos.X)/dpiX/view.Scale,dy=(at.Y-strokePos.Y)/dpiY/view.Scale;
                buddy.HandDelta(dx,dy,t);
                buddy.Stroke(Math.Abs(dx)+Math.Abs(dy),t);
            }else if(faceDown95){
                Travel102(at,t);
                Shift95(at,t);
            }else if(bodyDown)Slide(at);
            strokePos=at;
        }
        bool HasPointer1053 {get{return bodyDown || faceDown95 || buddy.Stroking || dragging || LeadingPaw;}}
        void FinishPointer1053(Draw.Point at)
        {
            if(!HasPointer1053)return;
            if(Away || retired || closing || screenLocked || Passing){CancelPointer1053();return;}
            TrackPointer1053(at);
            if(LeadingPaw){
                // Sample before Lift persists the position. Disk latency
                // must not decide if a recent step still carries momentum.
                Vector room=PointerTarget1053(at,NearPet())-new Point(Left,Top);
                pendingCoast1053=ReleaseTravel1053(lastStep102,room,Now-stepAt102,view.Scale);
            }
            Lift();
        }
        void CancelPointer1053()
        {
            // Releasing our own capture raises LostMouseCapture synchronously
            // after LetGo cleared the contact. Only handle an external loss.
            if(!HasPointer1053)return;
            gestureBlocked=true;
            LetGo();
        }
        Point PointerTarget1053(Draw.Point at,Rect area)
        {
            return new Point(Clamp(at.X/dpiX-grabX,area.Left,area.Right-Width),
                             Clamp(at.Y/dpiY-grabY,area.Top,area.Bottom-Height));
        }
        void DragPointer1053(Draw.Point at)
        {
            if(!bodyDown || tap==Move.Hold || buddy.BodyHandled || gestureBlocked)return;
            strokePos=at;
            long t=Now;
            if(Travel102(at,t) && !dragging)return;
            if(!dragging && Math.Abs(at.X-press.X)/dpiX<4 && Math.Abs(at.Y-press.Y)/dpiY<4)return;
            if(Locked){gestureBlocked=true;return;}
            dragging=true;
            var dest=PointerTarget1053(at,WorkArea(Forms.Screen.FromPoint(at)));
            // A cursor pressing against the edge must not keep shaking a
            // stationary pet or stretching its tail further on every event.
            double dx=dest.X-Left,dy=dest.Y-Top;
            if(dx!=0 || dy!=0){
                view.Motion.Shake(dx,dy,t);
                buddy.Swaying=view.Motion.Dizzy && buddy.Book.Seven.Motion;
                if(dx!=0){
                    view.Motion.Pull(dx);
                    buddy.Pointer102.Drag(dx/view.Scale,t);
                }
                Left=dest.X;Top=dest.Y;
            }
            buddy.PickUp(t);
        }
    }
}
