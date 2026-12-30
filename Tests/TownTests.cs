using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using ForgeAndLegacy;

static class TownTests
{
    static readonly JsonSerializerOptions Json=new(){IncludeFields=true};
    const int Day=WorldEvents.Day;
    const StreetTopic Quiet=StreetTopic.Greeting,Claim=StreetTopic.Missing,Fact=StreetTopic.Corrected;
    static WorldEvents Copy(WorldEvents w)=>WorldEvents.Restore(w.Capture(),w.Minute);
    static StreetTopic Know(WorldEvents w,int id)=>w.News.Town.Bridge(id,w.Pass.Blocked);
    public static void Run(Action<bool,string> check)
    {
        string data=File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Townspeople.json"));
        TownRoster Read()=>JsonSerializer.Deserialize<TownRoster>(data,Json);
        var book=Read();
        Array.Reverse(book.people);
        book.Index();
        bool Reject(Action<TownRoster> change)
        {
            var b=Read();
            change(b);
            try{b.Index();return false;}catch(FormatException){return true;}
        }
        check(Reject(b=>b.people[1].id=0) && Reject(b=>b.people[1].g=3) &&
            Reject(b=>b.people[0].lines[0]=null) && Reject(b=>b.people[2].lines=b.people[3].lines),
            "bad ID, wrong banner, missing and repeated lines rejected");
        check(Reject(b=>b.links[1].a=b.links[1].b) && Reject(b=>b.links[2].a=28) &&
            Reject(b=>b.links[1]=new Connection{a=8,b=9,kind="Güven",ab="a",ba="b"}) &&
            Reject(b=>b.links.First(e=>e.Private).ab="leak"),"self, missing, reversed duplicate and private disclosures rejected");
        check(book.links.Count(e=>e.Private)==6 && book.people.Sum(p=>book.FriendsOf(p.id).Count)==92,
            "52 ties including six private pairs and 92 public perspectives");
        for(int id=0;id<28;id++)
        {
            var p=book[id];
            var list=book.FriendsOf(id);
            check(p.id==id && list.Count>0 && list.All(e=>!e.Private && e.Quote(id)!=e.Quote(e.Other(id)) &&
                book.FriendsOf(e.Other(id)).Contains(e)) && p.lines.Length==4,
                "stable profile, four voices and symmetric introductions "+p.name);
        }
        var contact=new TownContacts{follow=int.MaxValue,met=1<<27,stories=-1,wishes=4};
        contact.Normalize(1);
        check(contact.follow==0 && contact.stories==1<<27 && contact.wishes==0 && !contact.Meet(27) &&
            contact.Meet(8) && !contact.Meet(8),"compact contacts, first and repeat visit, corrupt tracking");
        var w=new WorldEvents(360);
        w.Relations.RecordHunter();
        w.AdvanceTo(419);
        check(!w.News.Town.SmithHeard && !w.News.Town.MinerHeard,"Eren has not reached Rauf");
        w.AdvanceTo(420);
        w=Copy(w);
        check(w.News.Town.Aside(8,default,Quiet)!=null && w.News.Town.Aside(9,default,Quiet)==null,
            "Eren reaches Rauf but not Kaya");
        w.AdvanceTo(509);
        check(!w.News.Town.MinerHeard,"Kaya does not learn from a social edge");
        w.AdvanceTo(510);
        check(w.News.Town.Aside(9,default,Quiet)!=null && !w.Relations.RecordHunter(),"Kaya receives his own delayed report");
        w.Relations.RecordDelivery(0);
        w.News.Disclose(w.News.Reports.Last().Id,false);
        w.AdvanceTo(870);
        check(w.News.Reports.Last().Trail.Count==1 && Know(w,10)==Quiet && Know(Copy(w),25)==Quiet,"no public echo of a secret");
        long at=2*Day+360;
        w.AdvanceTo(at);
        check(Know(w,25)==Claim && Know(w,11)==Quiet && Know(w,23)==Quiet &&
            w.News.Town.Aside(25,default,Claim)!=null,"only Narin can speak before the courier arrives");
        int report=w.News.Reports.Last().Id;
        w.AdvanceTo(at+29);
        check(Know(w,8)==Quiet,"no early street rumor");
        w.AdvanceTo(at+30);
        check(Enumerable.Range(0,28).All(i=>Know(w,i)==Claim) && w.News.Publish(report),"Allegation reaches all after 30 minutes");
        w.AdvanceTo(at+60);
        var city=CityCalendar.ForIssue(CityCalendar.IssueAt(w.Minute));
        check(w.News.Reports.Last().Corrected && Know(w,10)==Claim,"Valen knows but Cem still hears a rumor");
        check(city.Story==MarketStory.QuayFight && city.Extra==6 && w.News.Town.Aside(10,city,Claim).Contains("6 gümüş"),
            "Cem sees the premium and independent bridge dispute together");
        check(w.News.Town.Aside(23,CityCalendar.ForIssue(2),Quiet)!=null && w.News.Town.Aside(23,CityCalendar.ForIssue(4),Quiet)!=null,
            "Selka comments on both the closed and reopened scales");
        w.AdvanceTo(at+119);
        check(Know(w,25)==Claim && Know(Copy(w),8)==Claim,"a correction in flight is not public");
        w=Copy(w);
        w.AdvanceTo(at+120);
        check(Enumerable.Range(0,28).All(i=>Know(w,i)==Fact) && Know(Copy(w),9)==Fact && !w.News.Publish(report),
            "public correction wins, including after replay, no repeated publication");
        w.AdvanceTo(at+7*Day);
        check(Know(w,25)==Quiet && Know(Copy(w),9)==Quiet,"expired bridge topic is hidden");
        w.AdvanceTo(360+39*Day);
        check(w.Pass.Initiate(),"second dispute");
        w.AdvanceTo(w.Minute+2*Day);
        check(Know(w,9)==Quiet && Know(Copy(w),25)==Claim,"new incident clears previous correction");
        var calm=new WorldEvents(360);
        calm.Pass.Mediate();
        calm.AdvanceTo(at+60);
        check(Know(calm,25)==Quiet && CityCalendar.ForIssue(CityCalendar.IssueAt(calm.Minute)).Story==MarketStory.QuayFight,
            "mediation does not erase independent city news");
        Weekly(check);
        if(Environment.GetEnvironmentVariable("CADIA_STRESS")=="1")Stress(check);
    }

    static void Weekly(Action<bool,string> check)
    {
        var w=new WorldEvents(360);
        WorldEvents resumed=null;
        bool match=true;
        for(int d=0;d<364;d++)
        {
            void Step(WorldEvents game)
            {
                game.AdvanceTo((long)d*Day+360);
                if(d%39==0)game.Pass.Initiate();
                if(d%39==2 && d%2==0)game.News.Publish(game.News.Reports.Last().Id);
                if(d==6)game.Relations.RecordHunter();
                game.Relations.RecordDelivery(d%3);
            }
            Step(w);
            if(resumed!=null)
            {
                Step(resumed);
                match&=Know(w,25)==Know(resumed,25) && Know(w,10)==Know(resumed,10) &&
                       w.News.Pending==resumed.News.Pending && w.News.Revision==resumed.News.Revision &&
                       w.News.Town.MinerHeard==resumed.News.Town.MinerHeard &&
                       w.News.Town.SmithHeard==resumed.News.Town.SmithHeard;
            }
            if(d%7!=6)continue;
            if(resumed!=null)match&=JsonSerializer.Serialize(w.Capture(),Json)==JsonSerializer.Serialize(resumed.Capture(),Json);
            resumed=Copy(w);
        }
        check(match,"52 weekly restores with couriers in flight agree with continuous simulation");
    }

    static void Stress(Action<bool,string> check)
    {
        const int days=25000;
        var w=new WorldEvents(0);
        var timer=Stopwatch.StartNew();
        for(int day=0;day<days;day++)
        {
            w.AdvanceTo(day*Day);
            w.Relations.RecordSale();
            for(int i=0;i<3;i++)w.Relations.RecordDelivery(i);
        }
        double sim=timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        var bytes=JsonSerializer.SerializeToUtf8Bytes(w.Capture(),Json);
        double save=timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        var replay=WorldEvents.Restore(JsonSerializer.Deserialize<WorldMemory>(bytes,Json),w.Minute);
        double load=timer.Elapsed.TotalMilliseconds;
        check(w.News.Reports.Count==100001 && w.News.Reports.Count(r=>r.Kind==NewsKind.Sale || r.Kind==NewsKind.Order)==100000 && w.News.Revision==replay.News.Revision &&
            w.News.Pending==replay.News.Pending && Know(w,25)==Know(replay,25) &&
            w.History.Count==replay.History.Count,"100k reports restored with the same outstanding couriers");
        Console.WriteLine(FormattableString.Invariant($"TOWN events={w.History.Count} reports={w.News.Reports.Count} arrivals={w.News.Revision} simulation_ms={sim:F2} json_bytes={bytes.Length} save_ms={save:F2} load_ms={load:F2}"));
        // A logical reader is a topic and an actor id, not a Unity GameObject.
        var signals=w.News.Town;
        var info=new Arrival(17,Party.Guard,Party.People,42,Evidence.Rumor,0);
        var witness=new Arrival(0,Party.Smith,Party.Guard,100,Evidence.Witness,0);
        foreach(int count in new[]{28,100,500})
        {
            var stamps=new long[2000];
            var ids=new int[count];
            var state=new StreetTopic[count];
            for(int i=0;i<count;i++)ids[i]=i%Guilds.People;
            void Batch(int source)
            {
                signals.Receive(NewsKind.Allegation,source,witness);
                signals.Receive(NewsKind.Allegation,source,info);
                for(int i=0;i<count;i++)state[i]=signals.Bridge(ids[i],true);
            }
            for(int n=0;n<500;n++)Batch(200000+n);
            long allocated=GC.GetAllocatedBytesForCurrentThread();
            var pause=GC.GetTotalPauseDuration();
            int gc=GC.CollectionCount(0);
            for(int n=0;n<stamps.Length;n++)
            {
                long before=Stopwatch.GetTimestamp();
                Batch(300000+count*10000+n);
                stamps[n]=Stopwatch.GetTimestamp()-before;
            }
            var heap=GC.GetAllocatedBytesForCurrentThread()-allocated;
            int collections=GC.CollectionCount(0)-gc;
            double ms=(GC.GetTotalPauseDuration()-pause).TotalMilliseconds;
            Array.Sort(stamps);
            double Us(int index)=>stamps[index]*1e6/Stopwatch.Frequency;
            Console.WriteLine(FormattableString.Invariant($"TOWN readers={count} batches=2000 p95_us={Us(1899):F3} p99_us={Us(1979):F3} heap_bytes={heap} gen0={collections} gc_pause_ms={ms:F4}"));
            check(state.All(s=>s==Claim) && heap==0,"allocation-free delivery and topic query for "+count+" logical readers");
        }
    }
}
