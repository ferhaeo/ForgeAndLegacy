using System;
using System.IO;
using System.Linq;
using ForgeAndLegacy;

static class SocialTests
{
    const Party D=Party.Draven, R=Party.Ravencroft, U=Party.Smith;
    static WorldEvents Again(WorldEvents w)=>WorldEvents.Restore(w.Capture(),w.Minute);
    static bool Rejected(WorldMemory m)
    {
        try { WorldEvents.Restore(m,m.minute);return false; }
        catch(InvalidDataException){return true;}
    }
    public static void Run(Action<bool,string> check)
    {
        var w=new WorldEvents(360);
        var g=w.Relations;
        check(Enum.GetValues<Party>().Select(Fellowship.Name).Distinct().Count()==12,"11 factions and the smith");
        check(g.Value(D,R)==-75 && g.Value(R,D)==-85 && w.Pass.Trust==g.Value(D,R),"two directions are independent");
        check(!g.Adjust(D,D,10) && !g.Adjust((Party)999,D,10) && !g.Adjust(D,R,11),"invalid adjustments rejected");
        check(g.Adjust(R,D,10) && w.Pass.Trust==-75 && w.Pass.Phase==EventPhase.Decision,"reverse edit does not affect dispute");
        check(g.Adjust(D,R,10) && w.Pass.Phase==EventPhase.Cancelled && g.Value(D,R)==-65,"live diplomatic threshold cancels talks");
        check(g.Adjust(D,R,-10) && w.Pass.Phase==EventPhase.Decision,"hostility opens fresh talks");
        int id=w.Pass.Latest.id;
        w.Pass.Latest.id=12;
        w.History[0].id=12;
        check(w.Pass.Latest.id==id && w.History[0].id==1,"journal and rule views cannot rewrite facts");
        check(!g.Decide(Deed.Accord) && !g.Decide(Deed.Test),"no mediation without a record of work");
        check(g.RecordHunter() && !g.RecordHunter() && g.Value(Party.Adventurers,U)==10,"Eren grants one introduction");
        check(g.Decide(Deed.Accord) && g.Value(Party.Valen,U)==50 && !g.Pending && w.Pass.Trust==-60,"earned mediation");
        check(w.History[w.History.Count-2].parent==w.History.Count-2 && w.History[w.History.Count-3].parent==id,"decision points to exact cause");
        check(!g.Decide(Deed.Toll) && !g.Decide(Deed.Accord),"no second choice");
        var copy=Again(w);
        check(copy.Relations.Changes.SequenceEqual(g.Changes) && !copy.Relations.RecordHunter(),"replay trust history and unique reward");
        w=new WorldEvents(1439);
        g=w.Relations;
        check(g.RecordSale() && g.RecordDelivery(0) && !g.RecordSale() && !g.RecordDelivery(0),"one reward per channel per day");
        w=Again(w);
        check(!w.Relations.RecordSale() && !w.Relations.RecordDelivery(0),"reload cannot reset daily awards");
        w.AdvanceTo(1440);
        g=w.Relations;
        check(g.RecordSale() && g.RecordDelivery(0) && g.Value(Party.People,U)==4 && g.Value(Party.Merchants,U)==8,"calendar midnight resets daily awards");
        check(!g.RecordDelivery(-1) && !g.RecordDelivery(3),"invalid buyer rejected");
        check(g.Preview(0) && !g.Preview(1) && !g.Preview(2),"two deliveries reveal only the caravan forecast");
        check(g.RecordDelivery(1) && g.RecordDelivery(2) && !g.RecordDelivery(1) && g.DeliveriesToday==3,"separate buyer caps");
        check(g.Value(Party.Guard,U)==4 && g.Value(D,U)==74 && g.Value(Party.Merchants,U)==8,"correct recipient for each order");
        check(Again(w).Relations.DeliveriesToday==3 && Again(w).Relations.Preview(0),"buyer-specific progress persists");
        check(g.Decide(Deed.Garrison) && !g.Pending && g.Preview(2) && g.Value(D,U)==84 && g.Value(R,U)==-45 &&
            w.Pass.Trust==-85 && w.Pass.Remaining==2879,"garrison choice does not buy time");
        w=Again(w);
        check(!w.Relations.Decide(Deed.Accord) && !w.Relations.Decide(Deed.Toll),"reload cannot change sides");
        w.AdvanceTo(1439+2880);
        check(w.Pass.Blocked && !w.Relations.Decide(Deed.Accord),"embargo begins on original deadline");
        w.AdvanceTo(1439+39*1440);
        check(w.Pass.Initiate() && w.Relations.Pending && w.Relations.Decide(Deed.Toll),"new incident gets its own choice");
        check(w.Pass.Trust==-69 && w.Pass.Phase==EventPhase.Cancelled && !w.Relations.Preview(2) && w.Relations.Value(D,U)==74 &&
            w.Relations.Value(R,U)==-35 && !Again(w).Relations.Pending,"toll prevents embargo and shifts alliances");
        var bad=w.Capture();
        bad.entries[1].target=Party.Draven;
        check(Rejected(bad),"wrong reward recipient rejected");
        bad=w.Capture();bad.entries[1].delta=99;
        check(Rejected(bad),"changed reward rejected");
        bad=w.Capture();bad.entries[1].deed=(Deed)777;
        check(Rejected(bad),"unknown deed rejected");
        bad=w.Capture();bad.schema=1;
        check(Rejected(bad),"social actions cannot be disguised as older schema");
        var old=new WorldEvents(0);
        old.Pass.Mediate();
        bad=old.Capture();bad.schema=1;
        bad.entries[0].reason="previous text";
        bad.entries[0].result=null;
        var migrated=WorldEvents.Restore(bad,0);
        check(migrated.Capture().schema==3 && migrated.Pass.Trust==-60 && migrated.History[0].reason!="previous text","schema 1 regenerated without translated text dependence");
        g=new WorldEvents(0).Relations;
        for(int i=0;i<25;i++)g.Adjust(R,U,10);
        check(g.Value(R,U)==100 && !g.Adjust(R,U,10),"positive saturation");
        for(int i=0;i<25;i++)g.Adjust(R,U,-10);
        check(g.Value(R,U)==-100 && !g.Adjust(R,U,-10),"negative saturation");
        w=new WorldEvents(0);
        var timer=System.Diagnostics.Stopwatch.StartNew();
        for(int day=0;day<3650;day++)
        {
            w.AdvanceTo(day*1440);
            w.Relations.RecordSale();
            w.Relations.RecordDelivery(0);
        }
        copy=Again(w);
        timer.Stop();
        check(copy.Relations.Changes.Count==75 && copy.History.Count==7306 && copy.News.Reports.Count==7301,"10 years of daily documents at cap without duplicate trust");
        Console.WriteLine($"SOCIAL days=3650 entries={copy.History.Count} changes={copy.Relations.Changes.Count} elapsed_ms={timer.Elapsed.TotalMilliseconds:F3}");
    }
}
