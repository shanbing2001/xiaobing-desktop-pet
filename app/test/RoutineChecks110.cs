using System;
using System.Collections.Generic;

namespace Xiaobing
{
    internal static class RoutineChecks110
    {
        static Companion Pet(int hour=14,int pace=1){
            var day=new DateTime(2026,12,14,hour,0,0);
            var d=new Diary{PresentedDay=1};
            d.Visit(day);d.EnsureLife();d.LastMorning=d.LastNight=d.Through;
            d.Life.Pace=pace;
            var pet=new Companion(d,delegate{});
            pet.LocalTime(day,0);pet.AutoNap=false;
            return pet;
        }
        internal static void Run(Sprites art,Action<bool,string> check){
            var seen=new HashSet<Routine110>();
            var rng=new Random(110);
            int draws=0;
            for(int theme=0;theme<=28;theme++)for(int j=0;j<6;j++){
                var time=(Routine110.When)(1<<j);
                int matched=0;
                Move last=Move.Idle,prior=Move.Idle,ending=Move.Idle;
                foreach(Manner102 mood in Enum.GetValues(typeof(Manner102))){
                    for(int k=0;k<20;k++){
                        int style=k%4==0?128:0,wear=k%4==1?16:k%4==2?128:0;
                        var pick=Routine110.Choose(rng,time,mood,theme,style,wear,last,prior,ending,false);
                        check(pick!=null && (pick.period & time)!=0,"period "+j+" / "+mood);
                        check(pick.moves[0]!=last && pick.moves[0]!=prior && pick.moves[0]!=ending,"opening variety");
                        check(pick.interest==Routine110.Interest.Any || pick.interest==Routine110.Bag(wear,style) ||
                            pick.interest==Routine110.Outfit(theme),"outfit only");
                        if(pick.interest==Routine110.Outfit(theme))matched++;
                        if(mood==Manner102.Sleepy)check(pick.mood!=Manner102.Excited && pick.mood!=Manner102.Happy,"quiet clips");
                        prior=last;last=pick.moves[0];ending=pick.moves[pick.moves.Length-1];
                        seen.Add(pick);draws++;
                    }
                }
                if(j==4)check(matched>0,"outfit walk-up "+theme);
            }
            check(seen.Count==Routine110.Stories.Length,"all stories reachable "+seen.Count);
            foreach(var story in seen){
                check(story.moves.Length>=2 && story.moves.Length<=3 && story.duration<12500,"short story "+story.line);
                foreach(var move in story.moves){
                    check(move!=Move.Sleep && move!=Move.HugTail && move!=Move.Dress && move!=Move.Carry && move!=Move.Idle &&
                        (move<Move.Mimic || move>Move.Night),"no automatic unlocks "+move);
                    check(art.NativeSample(move,NativeTrack.Count(move)/2,0,0,0,0)!=null,"render "+move);
                }
            }
            foreach(int hour in new[]{7,10,12,14,19,23})foreach(int pace in new[]{0,1,2}){
                var b=Pet(hour,pace);long t=pace==0?215000:pace==1?76000:43000;
                b.Tick(t,null,null);
                var story=b.RoutineNow110;
                check(story!=null && b.LifeActivity==story.line,"active "+hour+" "+pace+" "+b.Action);
                foreach(var move in story.moves){
                    check(b.Action==move,"part "+b.Action+" expected "+move);
                    t+=Animation.Get(move).Duration;
                    b.Tick(t,null,null);
                }
                check(b.RoutineNow110==null && b.Action==Move.Idle,"quiet finish");
                var page=b.Book.Page;
                check(page.Meals+page.Touches+page.Naps+page.Trips+page.Codes+page.Reads+page.Drinks+b.Book.Points==0 &&
                    b.D8.Eggs==0 && b.Book.Life.Interaction==0 && page.Moments().Contains(story.line),"no simulated input");
            }
            foreach(Action<Companion> cancel in new Action<Companion>[]{
                b=>b.Book.MutedInvites=true,b=>b.Book.Seven.Motion=false,b=>b.Book.Link.Sequences=false,
                b=>b.Book.Life.Enabled=false,b=>b.D8.Details=false,b=>b.D8.Voluntary=false,b=>b.S100.QuietMind=true,
                b=>b.Busy=true,b=>b.OnTrip=true,b=>b.D8.Theme=17,b=>b.Book.Wear=16,b=>b.Say("提醒",76100,2000,true),
                b=>{b.StartHand(91,52,76100);b.PetDown(76100);},b=>b.PetDown(76100),b=>b.Run(false,76100),b=>b.PickUp(76100),
                b=>b.Desk(1,76100),b=>b.Focus(76100),b=>b.Play(Move.Sleep,76100)
            }){
                var pet=Pet();
                pet.Tick(76000,null,null);check(pet.RoutineNow110!=null,"before interruption");
                cancel(pet);pet.Tick(76200,null,null);
                check(pet.RoutineNow110==null,"interruption "+cancel.Method.Name);
            }
            var direct=Pet();direct.Tick(76000,null,null);
            direct.StartHand(91,52,76100);direct.PetDown(76100);direct.Tick(76200,null,null);
            check(direct.Stroking && direct.Action==Move.Rub,"first touch replaces the current part");
            direct.Release(76250);direct.Tick(80000,null,null);
            check(direct.RoutineNow110==null && direct.Action==Move.Idle,"no inherited read or grooming clip");
            var hands=Pet();hands.Tick(76000,null,null);hands.Run(true,76100);hands.Tick(76200,null,null);
            check(hands.Action==Move.Left && hands.RoutineNow110==null,"take the lead immediately");
            var single=Pet();single.Book.Link.Sequences=false;single.Tick(76000,null,null);
            check(single.RoutineNow110==null && single.Action!=Move.Idle,"single action option");
            var delayed=Pet();delayed.Tick(76000,null,null);delayed.Tick(94000,null,null);
            check(delayed.RoutineNow110==null,"no resume burst");
            var hover=Pet();hover.BlockDress105=true;hover.Tick(76000,null,null);
            check(hover.RoutineNow110==null,"pointer priority");
            var paused=Pet();paused.Book.Bond.Paused=true;paused.Tick(76000,null,null);
            check(paused.Book.Page.Moments()=="","no new note while memory paused");
            var nap=Pet();nap.AutoNap=true;nap.Tick(76000,null,null);nap.Tick(180000,null,null);
            check(nap.Asleep && nap.RoutineNow110==null,"nap still on time");
            Console.WriteLine("Life routines: "+seen.Count+" stories, "+draws+" schedules, six periods, three paces, hand priority, memory and naps passed.");
        }
    }
}
