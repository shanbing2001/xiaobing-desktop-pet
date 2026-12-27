using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Xiaobing
{
    internal static class KeepsakeChecks
    {
        internal static void Run(string output,Action<bool,string> test)
        {
            var codec=new DataContractJsonSerializer(typeof(Diary));
            var start=new DateTime(2026,12,26);
            var old="{\"Version\":6,\"Met\":\"2026-12-26\",\"Through\":\"2026-12-26\","+
                "\"Points\":55,\"Pages\":[{\"Day\":1,\"Date\":\"2026-12-26\",\"Head\":4}]}";
            Diary d;
            using(var stream=new MemoryStream(Encoding.UTF8.GetBytes(old))) d=(Diary)codec.ReadObject(stream);
            test(d.KeepsakeMask==0 && d.LastKeepsake==-1 && d.Page.Moments()=="" && d.Page.Head==4,"legacy keepsake defaults");
            d.Visit(start.AddDays(1));
            test(d.KeepsakeMask==0 && d.Points==55,"no passive gift");
            test(d.TryKeepsake()==3 && d.LastKeepsake==3 && d.Points==55,"winter gift without points");
            d.Visit(start.AddDays(2));
            test(d.TryKeepsake()==-1,"no retroactive tiers");
            d.Points=59;
            test(d.TryKeepsake()==-1,"not yet at tier");
            d.Points=60;
            test(d.TryKeepsake()>=0,"first new tier");
            d.Points=100;
            test(d.TryKeepsake()==-1,"daily cap");
            d.Page.AddMoment("09:01","晒太阳");
            d.Page.AddMoment("09:05","看云朵");
            d.Page.AddMoment("09:14","晒太阳");
            d.Page.AddMoment("25:14","无效");
            d.Page.AddMoment("09:14",null);
            test(d.Page.Moments()=="09:01  晒太阳\n09:05  看云朵","deduplicate moments");
            d.Page.AddMoment("09:16","晒太阳");
            var diary=d.Page.Text();
            test(diary.Split(new[]{"晒太阳"},StringSplitOptions.None).Length==3,"two distinct moments appear once each");
            for(int k=0;k<6;k++) d.Page.AddMoment("11:0"+k,"印记"+k);
            test(d.Page.Moments().Split('\n').Length==6 && !d.Page.Moments().Contains("晒太阳"),"bounded daily moments");
            var saved=d;
            using(var stream=new MemoryStream())
            {
                codec.WriteObject(stream,d); stream.Position=0;
                d=(Diary)codec.ReadObject(stream);
            }
            d.Visit(start);
            test(d.LastKeepsake==saved.LastKeepsake && d.KeepsakeMask==saved.KeepsakeMask &&
                 d.Page.Moments()==saved.Page.Moments() && d.TryKeepsake()==-1,"reload and clock rollback");
            for(int day=3;day<=6;day++)
            {
                d.Visit(start.AddDays(day));
                int oldMask=d.KeepsakeMask;
                int item=d.TryKeepsake();
                test(item>=0 && d.LastKeepsake==item && (oldMask&(1<<item))==0 &&
                     d.Page.Moments()=="" && d.TryKeepsake()==-1,"one unclaimed tier per day");
            }
            d.Visit(start.AddDays(7));d.Points=110;
            test(d.KeepsakeMask==63 && d.TryKeepsake()==-1 && d.Points==110,"box complete");
            var pet=new Companion();
            var chat=new Conversation();
            string feeling=pet.LifeFeeling;
            test(chat.Reply("小冰，你现在心情怎么样？",pet,100).Contains(feeling),"feeling reply");
            string activity=pet.LifeActivity;
            test(chat.Reply("你现在在做什么呀？",pet,200).Contains(activity),"activity reply");
            pet.Book.TryKeepsake();
            string latest=Diary.KeepsakeNames[pet.Book.LastKeepsake];
            test(chat.Reply("今天的纪念品是什么？",pet,300).Contains(latest),"keepsake reply");
            chat.Reply("我今天心情不好",pet,400);
            test(pet.Action==Move.Comfort,"respond to user's feelings");
        }
    }
}
