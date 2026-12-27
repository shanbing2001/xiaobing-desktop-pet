using System;
using System.Windows;
using System.Windows.Media;
using System.IO;

namespace Xiaobing
{
    internal static class OutfitIdleChecks105
    {
        internal static void Render(Sprites art,int style,Action<bool,string> check){
            var pixels=new int[192*208];
            int frames=0,maxEdge=0;
            for(int t=1;t<=28;t++){
                int changes=0,last=0;
                for(int k=0;k<=188;k++){
                    var p=Ink102.Pose(Move.Dress,k/4,t,k%4);
                    var v=(System.Windows.Media.Imaging.BitmapSource)art.Display102(p,t,style,0,0,false,false);
                    v.CopyPixels(pixels,192*4,0);
                    int area=0,edge=0,hash=13;
                    for(int n=0;n<pixels.Length;n++){
                        if((uint)pixels[n]>>24<85)continue;
                        area++;
                        int x=n%192;
                        if(n<192 || n>=207*192 || x==0 || x==191)edge++;
                        unchecked{hash=hash*31+pixels[n];}
                    }
                    if(hash!=last)changes++;
                    last=hash;frames++;
                    maxEdge=Math.Max(edge,maxEdge);
                    check(area>6500 && edge==0,"signature crop "+t+"/"+k+" style "+style);
                }
                check(changes>180,"live intervals "+t+" unique="+changes);
            }
            Console.WriteLine("Desktop performances: "+frames+" frames style "+style+", max clipped "+maxEdge);
        }
        static Companion At(int theme,int hour=13){
            var date=new DateTime(2026,12,14,hour,0,0);
            var d=new Diary{PresentedDay=1};
            d.Visit(date);d.EnsureCare();d.EnsureLife();
            d.LastMorning=d.LastNight=d.Through;d.Dawn.Theme=theme;
            var pet=new Companion(d,delegate{});pet.LocalTime(date,0);return pet;
        }
        static int Next(Companion b,int start,int end,int dt){
            for(int t=start;t<=end;t+=dt){
                var f=b.Tick(t,null,null);
                if(b.Action==Move.Dress){
                    if(f.Row!=99 || f.Column!=0)throw new Exception("Opening pose");
                    return t;
                }
            }
            return -1;
        }
        internal static void Run(Sprites art,string output,Action<bool,string> check){
            int length=Animation.Get(Move.Dress).Duration;
            var store=new Storage(Path.Combine(output,"ambient-"+Guid.NewGuid().ToString("N")));
            var book=store.Open(DateTime.Today);
            check(!book.Dawn.PauseOutfits105,"autonomous by default");
            book.Dawn.PauseOutfits105=true;book.Dawn.Theme=12;
            store.Save(book);
            book=store.Open(DateTime.Today);
            check(!store.Error && book.Dawn.PauseOutfits105 && book.Dawn.Theme==12,"independent switch persists");
            for(int t=1;t<=28;t++){
                var b=At(t);
                int at=Next(b,0,31000,73);
                check(at>=11000,"automatic show "+t+" at "+at);
                for(int i=0;i<48;i++){
                    long now=at+NativeTrack.Time(Move.Dress,i);
                    var f=b.Tick(now,null,null);
                    var actual=Ink102.Pose(Move.Dress,i,t);
                    check(f.Row==99 && f.Column==actual.key.Column && f.Column!=5 && f.Column!=3,"auto stance "+t+"/"+i);
                }
                b.Tick(at+length,null,null);
                check(b.Action==Move.Idle && b.Book.Page.Outfits==0 && b.Book.Points==0 &&
                      b.D8.Theme==t && b.Book.Life.Interaction==0,"quiet return "+t);
                check(Next(b,at+length+1,at+69999,113)==-1,"normal cooldown "+t);
            }
            foreach(Action<Companion> stop in new Action<Companion>[]{
                b=>b.D8.Theme=0, b=>b.D8.PauseOutfits105=true, b=>b.D8.Details=false,
                b=>b.D8.Voluntary=false, b=>b.Book.Seven.Motion=false,b=>b.S100.QuietMind=true,
                b=>b.Book.MutedInvites=true, b=>b.Book.Life.Enabled=false, b=>b.Busy=true,
                b=>b.BlockDress105=true,b=>b.OnTrip=true,b=>b.PetDown(0),b=>b.PickUp(0),
                b=>b.Focus(0), b=>b.Desk(1,0),b=>b.Play(Move.Sleep,0),
                b=>b.Say("提醒",0,60000,true)}){
                var b=At(19);stop(b);check(Next(b,0,40000,90)==-1,"show blocked "+stop.Method.Name);
            }
            var old=At(1);
            int when=Next(old,0,31000,42);
            old.Outfit8(19,0);old.Tick(when+200,null,null);
            check(old.Action!=Move.Dress,"no inherited performance");
            when=Next(old,when+300,when+32000,56);
            check(when>0 && old.D8.Theme==19,"switch rearmed");
            old.PetDown(when+396);old.Tick(when+480,null,null);
            check(old.Stroking && old.Action==Move.Rub,"hands take priority");
            var manual=At(1);
            manual.Play(Move.Dress,100);manual.Tick(200,null,null);
            check(manual.Action==Move.Dress && Next(manual,4000,69000,99)==-1,"manual resets wait");
            var night=At(2,23);
            check(Next(night,0,31000,39)>0,"night before bedtime");
            for(int t=31500;t<=47500;t+=100)night.Tick(t,null,null);
            check(night.Asleep,"idle performance never pushes sleep back");
            for(int pace=0;pace<=2;pace++){
                var pet=At(4);pet.AutoNap=false;pet.Book.Life.Pace=pace;
                int first=Next(pet,0,31000,123),pause=new[]{150,70,40}[pace]*1000;
                check(first>=11000 && Next(pet,first+length,first+pause-1,109)==-1,"minimum interval "+pace);
                int next=Next(pet,first+pause,first+pause+125000,92);
                check(next>=first+pause,"repeat "+pace);
            }
            var scene=new DrawingVisual();
            int[] outfits={1,19,4,7,13,2},frames={3,5,6,7,9,12,22,31,39,41,42,43};
            using(var d=scene.RenderOpen()){
                d.DrawRectangle(PlayArt.Ink("#E9F1FA"),null,new Rect(0,0,192*frames.Length,208*outfits.Length));
                for(int r=0;r<outfits.Length;r++)for(int i=0;i<frames.Length;i++)
                    d.DrawImage(art.NativePreview(Move.Dress,frames[i],outfits[r],0),new Rect(192*i,208*r,192,208));
            }
            CostumeAudit104.Png(scene,192*frames.Length,208*outfits.Length,Path.Combine(output,"Transitions105.png"));
            Console.WriteLine("Automatic outfit performances 28/28, switching, touch priority, sleep, three cadences and cooldown passed");
        }
    }
}
