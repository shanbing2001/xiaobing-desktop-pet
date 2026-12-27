using System;
using System.Windows;
using System.Windows.Media;
using Forms=System.Windows.Forms;
using Draw=System.Drawing;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        bool faceDown95;
        double side95,offset95,up95,shake95;
        long shakeAt95,faceStart95;
        int direction95;
        double stop95;
        long countStart95,frames95,seenFrame95=-1;
        double rate95,activeRate95;
        internal string Rate95 {get{return "桌面 "+(rate95==0?"采样中":rate95.ToString("0.0")+" FPS")+
            (activeRate95>0?"   上次互动 "+activeRate95.ToString("0.0"):"");}}
        void Frame95(long t)
        {
            if(t==seenFrame95)return;
            if(t-seenFrame95>900){countStart95=t;frames95=0;rate95=0;}
            seenFrame95=t;
            if(t-countStart95>=1000){
                rate95=frames95*1000.0/(t-countStart95);
                if(!buddy.Busy && !buddy.Asleep && (t<=activeThrough+500 || trip.Active || buddy.Action!=Move.Idle))activeRate95=rate95;
                countStart95=t;frames95=0;
            }
            frames95++;
        }
        void Hand95(double x,double y,Move zone,long t)
        {
            faceDown95=(zone==Move.Squeeze || zone==Move.Chin || zone==Move.Sniff || zone==Move.EarLeft || zone==Move.EarRight);
            side95=x<88?-1:1;
            if(zone==Move.Tail)pullDir100=x<86?-1:1;
            pad100=0;
            stop95=offset95=up95=shake95=direction95=0;shakeAt95=-5000;faceStart95=t;
            buddy.EventEnd95=t;
        }
        void Shift95(Draw.Point at,long t)
        {
            offset95=Clamp((at.X-press.X)/dpiX/view.Scale,-88,88);
            up95=Clamp((at.Y-press.Y)/dpiY/view.Scale,-65,65);
            if(tap==Move.Hold && !LeadingPaw && Math.Abs(offset95-stop95)>8){
                int dir=Math.Sign(offset95-stop95);
                if(direction95!=0 && direction95!=dir && t-shakeAt95<820){
                    if(shake95==0 && buddy.Book.Link.Echo)buddy.Say("一二，一二，握握手！",t,1980,false);
                    shake95=1;
                }
                direction95=dir;stop95=offset95;shakeAt95=t;
            }
        }
    }
    internal sealed partial class Companion
    {
        internal double RubShift95 {get{return Desktop.Clamp(handX-fromX,-52,52);}}
    }
}
