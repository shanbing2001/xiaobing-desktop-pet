using System;
using System.IO;
using System.Windows;
using Forms=System.Windows.Forms;
namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        internal static readonly string[] Toys100={"软毛梳","羽毛逗猫棒","毛线球","泡泡机","激光小红点","草莓串","小熊玩偶","飞盘","小雪球","蝴蝶"};
        internal static readonly string[] Weather100={"不显示","放晴","小雨","飘雪","落樱","秋叶"};
        internal static readonly string[] Lab100={"等待状态","实验开始","训练中","实验成功","实验失败","指标提升","读论文","写论文","模拟面试"};
        long intro100=-1,nextCheck100,toyUntil100,toyCue100,warmKeep100,dream100=-1,dreamNext100,release100=-2000;
        long labUntil100,strokeTime100=-2000,brushStart100;
        int toy100,weather100,lab100,brush100,brushDir100;
        double pullDir100=1,homeLeft100,homeTop100,toyX100,toyY100,brushX100,pad100,fluff100,oldPull100;
        string prevLab100="";
        Point dreamAt100;
        internal long Clock100{get{return Now;}}
        internal string Latest100{get{return prevLab100.Length==0?"等待本地状态文件":prevLab100;}}
        internal bool Opening100{get{return intro100>=0;}}
        internal void Welcome100(){
            if(Away || closing || retired)return;
            EndIntro100();InterruptWalk();StopPlay();toy100=0;
            homeLeft100=Left;homeTop100=Top;intro100=Now;activeThrough=intro100+4900;
        }
        void EndIntro100(){
            if(!Opening100)return;
            intro100=-1;Left=homeLeft100;Top=homeTop100;
        }
        bool Intro100(long t){
            if(!Opening100)return false;
            long u=t-intro100;
            if(u>=4800 || buddy.Busy || bodyDown || buddy.Stroking){EndIntro100();return false;}
            if(!Locked && !buddy.D8.CalmRig){
                var a=WorkArea(Forms.Screen.FromPoint(new System.Drawing.Point((int)((homeLeft100+Width/2)*dpiX),(int)((homeTop100+Height*.68)*dpiY))));
                double k=Clamp((u-1120)/850.0,0,1);k=k*k*(3-2*k);
                Left=Clamp(homeLeft100+(a.Right-Width-homeLeft100)*(1-k)-16*view.Scale*Math.Sin(Math.PI*k),a.Left,a.Right-Width);
                Top=homeTop100+(a.Bottom-Height-homeTop100)*(1-k);
            }
            string name=buddy.Book.Link.Name;
            string line=u<3220 || !buddy.Book.Link.Echo?"":(String.IsNullOrWhiteSpace(name)?"":name+"，")+"小冰又来陪你啦～";
            Frame frame=u<750?Animation.At(Move.Peek,u):u<1940?Animation.At(Move.Left,u-750):
                u<3070?Animation.At(Move.Wave,u-1940):u<4220?Animation.At(Move.Love,u-3070):Animation.At(Move.Idle,u-4220);
            RenderPose(frame,line,false);
            return true;
        }
        internal static int ReadSignal100(string path,string[] list){
            try{
                if(String.IsNullOrWhiteSpace(path) || path.Length>512 || path.StartsWith(@"\\") || !Path.IsPathRooted(path))return -1;
                string ext=Path.GetExtension(path).ToLowerInvariant();
                if(ext!=".txt" && ext!=".status")return -1;
                var info=new FileInfo(path);
                if(!info.Exists || info.Length>512 || info.Length==0 || (info.Attributes & FileAttributes.ReparsePoint)!=0)return -1;
                using(var fs=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
                using(var sr=new StreamReader(fs,System.Text.Encoding.UTF8,true)){
                    var line=(sr.ReadLine()??"").Split('|')[0].Trim();
                    return Array.IndexOf(list,line);
                }
            }catch(Exception){return -1;}
        }
        internal void ResetSignals100(){nextCheck100=0;prevLab100="";labUntil100=0;}
        internal void LabAct100(int key,long t,bool demo){
            if(key<1 || key>=Lab100.Length)return;
            lab100=key;labUntil100=t+(key==2 || key==7?14000:6400);
            if(!buddy.Working && buddy.FocusEnd==0)
                buddy.Play(new[]{Move.Idle,Move.Scarf,Move.Code,Move.Cheer,Move.Think,Move.Present,Move.Read,Move.Code,Move.Ask}[key],t);
            if(key==5 && !demo && !buddy.Book.Bond.Paused){
                buddy.S100.NewBest=Diary.Stamp(DateTime.Now);buddy.S100.BestCards++;buddy.Moment("实验有了新进展 · 指标提升");buddy.Save();
            }
            if(buddy.Book.Link.Echo)buddy.Say(new[]{"","白大褂穿好，准备开工！","我陪你盯着这轮训练。","跑完啦，击爪！","扳手给你，一起看看日志。","比上次更好！纪念卡收好啦。","这一页慢慢读。","我也来敲两行字。","准备好啦，说说你的项目吧。"}[key],t,3500,false);
        }
        void Poll100(long t){
            if(t<nextCheck100)return;nextCheck100=t+4000;
            var p=buddy.S100;weather100=p.Weather;
            int climate=ReadSignal100(p.WeatherFile,Weather100);
            if(climate>=0)weather100=climate;
            if(buddy.Busy || buddy.Stroking || buddy.Asleep || trip.Active || visit.Active || buddy.Visible100(t)!=0 || toy100!=0)return;
            int lab=ReadSignal100(p.LabFile,Lab100);
            if(lab>=0 && prevLab100!=Lab100[lab]){
                prevLab100=Lab100[lab];
                if(lab==0)labUntil100=0;else LabAct100(lab,t,false);
            }
        }
        internal void StartToy100(int id){
            toy100=id;toyUntil100=Now+40000;toyCue100=Now;brush100=brushDir100=0;
            strokeTime100=Now;brushStart100=Now;brushX100=toyX100=91;toyY100=89;
            if(id==0)return;
            buddy.Play(Move.Watch,Now);buddy.Say(Toys100[id-1]+" · 移动鼠标来玩，点我收起",Now,3300,false);
        }
        void PlayToy100(long t,ref Touch100 s,double x,double y){
            int a=toy100;if(a==0)return;
            if(t>toyUntil100 || buddy.Busy || buddy.Asleep || trip.Active || visit.Active){toy100=0;return;}
            s.Toy=a;
            double gain=a==1 || a==5?1:a==3?.16:.41;
            toyX100+=gain*(Clamp(x,18,173)-toyX100);toyY100+=gain*(Clamp(y,24,180)-toyY100);
            double u=t*.006;
            s.TargetX=toyX100+(a==10?13*Math.Sin(u):0);
            s.TargetY=a==3?166-20*Math.Abs(Math.Sin(u)):a==9?toyY100+9*Math.Abs(Math.Sin(u)):toyY100+(a==10?14*Math.Cos(u*.6):0);
            bool near=Math.Abs(x-92)<122 && Math.Abs(y-99)<128;
            if(a==1 || a==2){
                double along=a==1?x+y*.62:x;
                if(!near || t-strokeTime100>(a==1?1300:540)){brush100=0;brushDir100=0;brushStart100=t;brushX100=along;}
                if(near && Math.Abs(along-brushX100)>16){
                    int dir=Math.Sign(along-brushX100);
                    if(brushDir100!=dir)brush100++;
                    brushDir100=dir;strokeTime100=t;brushX100=along;
                    if(a==1){warmKeep100=t+2400;fluff100=dir>0?.19:.89;s.Pull=dir*.19;}
                    if((a==2 && brush100>=5 || a==1 && brush100>=7 && t-brushStart100>1800) && buddy.Visible100(t)==0){
                        buddy.SnowMagic(a==1?4:3,t);brush100=0;brushStart100=t;toyCue100=t+3400;
                    }
                }
            }
            s.Reach=a==1?0:a==4?.4:a==7?.65:.88;
            if(t>toyCue100 && near && buddy.Visible100(t)==0){
                toyCue100=t+2300;
                buddy.Play(new[]{Move.Idle,Move.Nuzzle,Move.Expect,Move.Fetch,Move.Paw,Move.Pounce,Move.Sniff,Move.Teddy,Move.Jump,Move.Winter,Move.Flutter}[a],t);
            }
        }
        void Sample100(long t){
            Poll100(t);
            if(!buddy.Busy && !trip.Active && !visit.Active && toy100==0 && t>=labUntil100 && !Gliding)buddy.Think100(t);
            if(buddy.Asleep && !buddy.Busy && buddy.Follow && !buddy.Book.MutedInvites && buddy.D8.Details && t>=dreamNext100){
                var pos=Forms.Cursor.Position;
                var p=new Point((pos.X/dpiX-Left-Width*.5)/view.Scale,(pos.Y/dpiY-Top-PetView.TopSpace)/view.Scale-99);
                if(Math.Abs(p.X)<145 && Math.Abs(p.Y)<115 && (p-dreamAt100).LengthSquared<36){
                    if(dream100<0)dream100=t;
                    if(t-dream100>=4200){buddy.SnowMagic(9,t);dream100=-1;dreamNext100=t+60000;}
                }else{dreamAt100=p;dream100=-1;}
            }else dream100=-1;
        }
        Touch100 Input100(long t){
            var s=new Touch100{Opening=Opening100,Intro=t-intro100,Weather=weather100,Lab=t<labUntil100?lab100:0,
                Show=buddy.Visible100(t),EventAge=t-buddy.Since100};
            if(s.Opening){s.Show=s.Lab=s.Weather=0;s.Fluff=Clamp(1-Math.Abs(s.Intro-2300)/490.0,0,1);return s;}
            if(trip.Active)s.Pace=trip.Chase?2:buddy.Night || buddy.Book.Bond.Energy<50?3:trip.X==trip.Home || Math.Abs(trip.X-trip.Home)/view.Scale<34?1:0;
            else if(LeadingPaw)s.Pace=1;
            var p=Forms.Cursor.Position;
            double x=(p.X/dpiX-Left-Width*.5)/view.Scale+96,y=(p.Y/dpiY-Top-PetView.TopSpace)/view.Scale;
            s.TargetX=x;s.TargetY=y;
            if(s.Show==10){
                s.Reach=.86;
                if(buddy.InBed){s.TargetX=(x-29)/.70;s.TargetY=(y-17)/.70;}
            }
            if(faceDown95){
                if(tap==Move.Squeeze){s.Pull=Clamp(offset95/29,-1,1);oldPull100=s.Pull;}
                if(tap==Move.Sniff)s.Cross=Clamp((t-faceStart95)/430.0,0,1);
                if(tap==Move.EarLeft || tap==Move.EarRight)s.Scratch=(tap==Move.EarLeft?-1:1)*Clamp((t-faceStart95-230)/420.0,0,1);
            }else if(t-release100<340)s.Pull=-.46*oldPull100*Math.Sin((t-release100)*.028)*Math.Exp((release100-t)/135.0);
            if(bodyDown && tap==Move.Tail)s.Yank=pullDir100*Clamp(Math.Abs(x-96)/98,.16,1);
            if(bodyDown && tap==Move.Hold)s.Pad=pad100;
            if(buddy.Stroking){
                double r=buddy.Ruffle100(t);
                if(r>.08){fluff100=r*(buddy.RubShift95<0?1:.45);warmKeep100=t+1500;}
            }
            if(s.Show==5)s.Fluff=1;
            else if(t<warmKeep100)s.Fluff=fluff100*Clamp((warmKeep100-t)/670.0,0,1);
            PlayToy100(t,ref s,x,y);
            return s;
        }
    }
}
