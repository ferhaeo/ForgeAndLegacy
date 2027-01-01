using ForgeAndLegacy;
using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Linq;

static class PersonalTests
{
    static readonly JsonSerializerOptions Json=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};
    const int Day=WorldEvents.Day;
    static PersonalWork RoundTrip(PersonalWork book,long now)
    {
        var fresh=JsonSerializer.Deserialize<PersonalWork>(JsonSerializer.SerializeToUtf8Bytes(book,Json),Json);
        Array.Reverse(fresh.members);
        fresh.Restore(now);
        return fresh;
    }
    public static void Run(Action<bool,string> check)
    {
        var roster=JsonSerializer.Deserialize<TownRoster>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Townspeople.json")),Json);
        roster.Index();
        var clock=new WorldClock();
        clock.Restore(720);
        void To(long time)=>clock.Advance((time-clock.Events.Minute)*2);
        var purse=new Wallet();
        var stock=new Ledger();
        var people=clock.Personal;
        var w=clock.Events;
        for(int i=0;i<Guilds.People;i++)
        {
            var who=roster[i];
            for(int j=0;j<50;j++)
            {
                people.Hear(i,false,w.Minute);
                people.Hear(i,true,w.Minute);
            }
            var job=people.Offer(who,w);
            check(job.Valid(w.Minute) && job.item==who.work.primary && people[i].trust==0 && people[i].recent.Count==2 &&
                !people[i].order.Open && people.Commit(who,w,Terms.Standard) && !people.Commit(who,w,Terms.Gift),
                "independent offer, no trust farming or double booking "+who.name);
        }
        var all=RoundTrip(people,w.Minute);
        check(all.members.All(p=>p.order.Open && p.order.item==roster[p.id].work.primary),"28 active promises survive reordered JSON");
        var cem=people[10].order;
        stock.stock[(int)cem.item]=2;
        stock.Move(cem.item,true);
        check(!people.Deliver(10,w,stock,purse) && stock.Count(cem.item)==1 && stock.Offered(cem.item)==1 &&
             purse.Balance==0 && people[10].trust==0,"no partial dispatch or double dipping from shelf");
        stock.Move(cem.item,false);
        purse.Restore(long.MaxValue);
        check(!people.Deliver(10,w,stock,purse) && stock.Count(cem.item)==2 && stock.receipts==0,"wallet overflow blocks dispatch atomically");
        purse.Restore(0);
        check(people.Deliver(10,w,stock,purse) && !people.Deliver(10,w,stock,purse) && !people.Commit(roster[10],w,Terms.Standard) &&
             stock.sold==2 && purse.Balance==cem.payment && stock.receipts==cem.payment && stock.Valid(),"Cem pays once for whole order and observes cooldown");
        check(people[10].trust>0 && people[9].trust==0 && people[8].trust==0 && w.News.Reports.Count==0,
              "no unintended social spread, faction news or personal trust");
        long due=people[9].order.due;
        To(due);
        stock.stock[(int)Ware.Pick]=1;
        check(people.Deliver(9,w,stock,purse) && people[25].order.Open,"deadline minute is inclusive");
        To(due+1);
        check(!people[25].order.Open && people[25].missed==1 && people[25].trust<0 && people[25].Last.at==due+1 &&
            !people.Deliver(25,w,stock,purse),"missed exactly once at first late minute");
        To(10*Day);
        check(people[25].missed==1 && people[25].recent.Count==0 && people[25].HasHistory &&
            people.Offer(roster[25],w).due-w.Minute<36*60,"forget routine talk, keep missed deadline and shorter term");
        check(people.Offer(roster[9],w).item==Ware.Chisel,"fulfilled needs rotate");
        check(people.Commit(roster[8],w,Terms.Double) && !people[8].order.Open && people[8].refused==1 &&
            !people.Commit(roster[8],w,Terms.Double) && people[8].Last.what==Impression.Overpriced,
            "excessive quote rejected once without phantom order");
        var again=RoundTrip(people,w.Minute);
        check(again[8].trust==people[8].trust && again[8].refused==1 && again[9].kept==1 && again[25].missed==1,
            "consequences persist without granting rewards again");
        bool Rejected(Action<PersonalWork> tamper)
        {
            var copy=RoundTrip(all,360);
            tamper(copy);
            try{copy.Restore(360);return false;}catch(InvalidDataException){return true;}
        }
        check(Rejected(x=>x.members[2].id=1) && Rejected(x=>x.members[0].trust=101) &&
            Rejected(x=>x[9].order.payment=-1) && Rejected(x=>x[9].order.item=Ware.Diamond) &&
            Rejected(x=>x[10].order.due=359) && Rejected(x=>x[10].recent=null),"invalid personal records rejected");
        clock.Restore(720);
        people=clock.Personal;w=clock.Events;
        people.Commit(roster[9],w,Terms.Gift);
        long balance=purse.Balance,qty=stock.sold;
        stock.stock[(int)Ware.Pick]=1;
        check(people.Deliver(9,w,stock,purse) && stock.Count(Ware.Pick)==0 && qty==stock.sold &&
            balance==purse.Balance && people[9].trust>10 && people[9].gifts==1 && people[8].trust==0,
            "Kaya remembers actual gift, no cash or fake sale, Rauf unchanged");
        To(people[9].available);
        check(people.Offer(roster[9],w).payment>Catalog.Get(Ware.Chisel).Value,"earned trust improves next budget");
        clock.Restore((2*Day+420)*2);
        w=clock.Events;people=clock.Personal;
        people.Commit(roster[10],w,Terms.Standard);
        int locked=people[10].order.payment;
        check(locked==2*(Catalog.Get(Ware.IronBar).Value+6) && people[10].order.due==w.Minute+30*60,
            "local news changes urgency and quoted value");
        To(w.Minute+Day);
        stock.stock[(int)Ware.IronBar]=2;balance=purse.Balance;
        check(people.Deliver(10,w,stock,purse) && purse.Balance==balance+locked,"agreed price survives morning edition");
        clock.Restore(720);
        w=clock.Events;people=clock.Personal;
        w.Relations.RecordHunter();
        To(419);
        check(people.Offer(roster[8],w).due==419+48*60,"no extra time before Eren arrives");
        To(420);
        check(people.Offer(roster[8],w).due==420+54*60 && people.Offer(roster[9],w).due==420+36*60,"Rauf alone offers extra time");
        To(510);
        check(people.Offer(roster[9],w).due==510+42*60,"Kaya hears Eren after 150 minutes");
        people.Commit(roster[9],w,Terms.Standard);
        long warnedAt=people[9].order.due-120;
        To(warnedAt-1);
        check(!people.PopReminder(out _,out _),"no early reminder");
        To(warnedAt);
        check(people.PopReminder(out int client,out bool late) && client==9 && !late &&
            !people.PopReminder(out _,out _),"one reminder two hours before deadline");
        var restored=RoundTrip(people,w.Minute);
        restored.Advance(warnedAt+1);
        check(!restored.PopReminder(out _,out _),"restore does not show the reminder twice");
        To(warnedAt+121);
        check(people.PopReminder(out client,out late) && client==9 && late && !people.PopReminder(out _,out _),
            "one distinct missed deadline notice");
        clock.Restore(720);
        w=clock.Events;people=clock.Personal;
        people.Commit(roster[9],w,Terms.Gift);
        people.Commit(roster[25],w,Terms.Standard);
        To(people[9].order.due-8);
        stock.stock[(int)Ware.Pick]=1;
        people.Deliver(9,w,stock,purse);
        To(people[25].order.due+2);
        check(people.PopReminder(out client,out late) && late && client==25 && !people.PopReminder(out _,out _),
            "skips and delivery drop obsolete reminders");
        people.Hear(2,true,w.Minute);
        check(people[2].RecentlyAsked(w.Minute),"asking without acceptance is remembered");
        To(w.Minute+Day*7);
        check(!people[2].RecentlyAsked(w.Minute) && people[2].trust==0,"an unfinished inquiry fades after a week");
        foreach(int years in new[]{10,100})
        {
            var a=new WorldClock();var b=new WorldClock();
            for(int id=0;id<28;id++)
            {
                a.Personal.Commit(roster[id],a.Events,Terms.Standard);
                b.Personal.Commit(roster[id],b.Events,Terms.Standard);
            }
            for(int i=0;i<years*365;i++)a.Advance(2*Day);
            b.Advance(years*365*2*Day);
            check(JsonSerializer.Serialize(a.Personal,Json)==JsonSerializer.Serialize(b.Personal,Json) &&
                a.Personal.members.All(p=>p.missed==1 && !p.order.Open && p.recent.Count==0),
                years+" years daily vs bulk, equal memories and no repeated missed jobs");
        }
        clock.Restore(720);
        people=clock.Personal;w=clock.Events;
        var timer=Stopwatch.StartNew();
        for(int i=0;i<100000;i++)
        {
            var p=people[i%28];
            if(!people.Commit(roster[p.id],w,Terms.Gift))throw new Exception("unavailable");
            stock.stock[(int)p.order.item]=p.order.amount;
            if(!people.Deliver(p.id,w,stock,purse))throw new Exception("no delivery");
            clock.Advance(1440);
        }
        timer.Stop();
        var saved=JsonSerializer.SerializeToUtf8Bytes(people,Json);
        check(people.members.All(p=>p.recent.Count<=12 && p.past.Count==32 && p.trust==100) &&
            RoundTrip(people,w.Minute).members.Sum(p=>p.kept)==100000,"100k completed jobs, bounded archive, aggregate retained");
        long allocated=GC.GetAllocatedBytesForCurrentThread();
        for(int k=0;k<100000;k++)people.Advance(w.Minute);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;
        check(allocated==0,"100k idle schedule checks without allocation");
        Console.WriteLine($"PERSONAL completed=100000 ms={timer.ElapsedMilliseconds} json_bytes={saved.Length} idle_allocated={allocated}");
    }
}
