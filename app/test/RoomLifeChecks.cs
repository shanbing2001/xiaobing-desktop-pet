using System;

namespace Xiaobing
{
    internal static class RoomLifeChecks
    {
        static void Arrive(HouseVisit visit)
        {
            if(visit.Walking)visit.Advance(4);
        }
        internal static void Run(Sprites art,Action<bool,string> test)
        {
            const string curious="好奇宝宝";
            for(int p=0;p<6;p++)for(int m=0;m<6;m++)
            {
                foreach(int i in new[]{6,8,9})
                    test(HouseVisit.Interest(i,p,m,curious,-1)==0,"interactive items need a click");
                for(int i=0;i<Furnishings.N;i++)
                    test(HouseVisit.Interest(i,p,m,curious,i)==0,"avoid last scene");
            }
            test(HouseVisit.Interest(3,5,0,curious,-1)>HouseVisit.Interest(3,0,0,curious,-1),"night favors bed");
            test(HouseVisit.Interest(3,2,4,curious,-1)>HouseVisit.Interest(3,2,0,curious,-1),"sleepy mood");
            test(HouseVisit.Interest(1,1,0,"安静书友",-1)>HouseVisit.Interest(1,1,0,curious,-1),"reader personality");
            test(HouseVisit.Interest(11,1,0,curious,1)>HouseVisit.Interest(11,1,0,curious,-1),"tea after reading");

            var d=new Diary{Points=150};
            var today=DateTime.Today.AddHours(10);
            d.Visit(today);
            int writes=0;
            var b=new Companion(d,delegate{writes++;});
            b.LocalTime(today,0);
            int baseline=writes;
            var home=d.House;
            home.Hidden=0;
            var visit=new HouseVisit(b);
            int last=-1,previous=-1;
            for(int n=0;n<48;n++)
            {
                visit.Advance(30);
                int id=visit.Target;
                test(id>=0 && !visit.Manual && id!=last && id!=previous && id!=6 && id!=8 && id!=9,"varied automatic scene");
                Arrive(visit);
                test(visit.Standing(id) && art[visit.Pose]!=null && visit.State.Length>0,"arrived with sprite and caption");
                visit.Advance(20);
                Arrive(visit);
                if(id==3 || id==4 || id==5)
                {
                    test(visit.Motion==(id==3?Move.Stretch:id==5?Move.Peek:Move.Wag) && art[visit.Pose]!=null,"exit gesture");
                    visit.Advance(5);
                }
                test(!visit.PhotoDue && visit.Motion==Move.Idle && !visit.Walking,"clean exit");
                previous=last;last=id;
            }
            test(writes==baseline && d.Page.VisitsAtHome==0 && d.Page.HousePhotos==0 && d.Points==150 &&
                 home.Light==0 && home.Stage==0 && d.Page.Sprinkles==0,"passive visits do not touch save");

            // Of the visible items, the desk is locked and all except the window need user input.
            d.Points=43;
            home.Hidden=((1<<Furnishings.N)-1) & ~((1<<0)|(1<<6)|(1<<8)|(1<<9)|(1<<10));
            home.Weather=2;
            visit=new HouseVisit(b);
            visit.Advance(24);Arrive(visit);
            test(visit.Standing(0) && visit.Note.Contains("雨"),"visible, unlocked and weather aware");
            visit.Advance(20);visit.Advance(40);
            test(visit.Target==-1,"one available scene does not loop");
            home.Hidden&=~(1<<1);
            visit.Advance(30);Arrive(visit);
            test(visit.Standing(1),"newly placed bookshelf");
            home.Quiet=true;visit.Advance(.1);
            test(visit.Target==-1 && !visit.Walking,"quiet cancels free play");
            home.Quiet=false;d.Care.Locked=true;visit.Advance(60);
            test(visit.Target==-1,"locked");
            d.Care.Locked=false;d.WorkMode=1;visit.Advance(60);
            test(visit.Target==-1,"work mode");
            d.WorkMode=0;b.Focus(1);visit.Advance(60);
            test(visit.Target==-1,"focus");
            b.Focus(2);
            home.Quiet=true;
            baseline=writes;
            visit.Go(1,true);Arrive(visit);
            test(visit.Standing(1) && visit.Manual && visit.Motion==Move.Read && writes==baseline+1 &&
                 d.Page.VisitsAtHome==1,"manual arrival still saved once");
            visit.Go(6,true);Arrive(visit);
            visit.Advance(2.1);
            test(home.Stage==0 && visit.BusyWater,"manual water keeps delay");
            visit.Advance(.1);
            test(home.Stage==1 && d.Page.Sprinkles==1 && writes==baseline+2,"water once");
        }
    }
}
