using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using ForgeAndLegacy;

static class WorldTests
{
    const int Day=WorldEvents.Day;
    static readonly JsonSerializerOptions Json=new JsonSerializerOptions{ IncludeFields=true };
    static string Serialize(WorldEvents w)=>JsonSerializer.Serialize(w.Capture(),Json);
    static WorldEvents RoundTrip(WorldEvents w) =>
        WorldEvents.Restore(JsonSerializer.Deserialize<WorldMemory>(Serialize(w),Json),w.Minute);
    static bool Rejected(WorldMemory damaged,long minute)
    {
        try{WorldEvents.Restore(damaged,minute);return false;}
        catch(InvalidDataException){return true;}
        catch(ArgumentOutOfRangeException){return true;}
    }

    public static void Run(Action<bool,string> check)
    {
        const long start=6*60+17;
        var w=new WorldEvents(start);
        var pass=w.Pass;
        check(pass.Phase==EventPhase.Decision && pass.Due==start+2*Day && pass.Eligible,"D0 seeded on saved minute");
        check(!pass.Initiate() && !pass.SetConditions(-101,true) && !pass.SetConditions(101,true),"duplicate and invalid commands rejected");
        w.AdvanceTo(start+Day);
        pass.SetConditions(-70,true);
        check(pass.Remaining==Day && pass.Phase==EventPhase.Decision,"inclusive threshold does not renew negotiation");
        check(Serialize(RoundTrip(w))==Serialize(w),"round trip pending negotiation");
        w.AdvanceTo(start+2*Day-1);
        check(pass.Mediate() && !pass.Mediate() && !pass.Blocked,"last minute mediation only once");
        w.AdvanceTo(start+10*Day);
        check(pass.Trust==-60 && !pass.Initiate() && w.History.All(e=>e.code!="D1"),"peace cancels expiry");
        pass.SetConditions(-85,false);
        check(!pass.Eligible && !pass.Initiate(),"permission required");
        pass.SetConditions(-70,true);
        check(pass.Remaining==2*Day,"restored permit opens incident");
        pass.SetConditions(-69,true);
        check(pass.Phase==EventPhase.Cancelled && !pass.Mediate(),"above threshold cancels");
        pass.SetConditions(-75,true);
        pass.SetConditions(-75,false);
        check(pass.Phase==EventPhase.Cancelled && pass.Due==0,"permit withdrawal cancels");
        check(Serialize(RoundTrip(w))==Serialize(w),"all action types replay after branching");
        w=new WorldEvents(start);
        pass=w.Pass;
        w.AdvanceTo(start+2*Day);
        check(pass.Blocked && !pass.Mediate() && pass.Remaining==7*Day,"D1 deadline wins a tie with mediation");
        w.AdvanceTo(start+5*Day);
        pass.SetConditions(20,false);
        check(pass.Remaining==4*Day && pass.Blocked,"committed embargo unaffected by later edits");
        string saved=Serialize(w);
        for(int i=0;i<10;i++)w=RoundTrip(w);
        check(Serialize(w)==saved && w.Pass.Remaining==4*Day,"ten reloads preserve four days and no duplicate effect");
        w.AdvanceTo(start+9*Day-1);
        check(w.Pass.Blocked && w.Pass.Remaining==1,"last minute of embargo");
        w.AdvanceTo(start+9*Day);
        w.Pass.SetConditions(-80,true);
        check(!w.Pass.Blocked && w.Pass.Phase==EventPhase.Cooldown && w.Pass.Remaining==30*Day,"lock survives new hostility");
        w.AdvanceTo(start+39*Day-1);
        check(!w.Pass.Initiate() && RoundTrip(w).Pass.Remaining==1,"last minute of cooldown");
        w.AdvanceTo(start+39*Day);
        check(w.Pass.Initiate() && !w.Pass.Initiate(),"manual reopening only once after cooldown");
        check(Serialize(RoundTrip(w))==Serialize(w),"manual reopen round trip");
        var skip=new WorldEvents(start);
        skip.AdvanceTo(start+3650*Day);
        check(skip.History.Count==6 && skip.Pass.Phase==EventPhase.Waiting,"ten years idle does not create a loop");
        check(skip.History[2].at==start+2*Day && skip.History[3].at==start+9*Day && skip.History[5].at==start+39*Day,
              "skipped deadlines fire at original times");
        bool rejected=false;
        try{skip.AdvanceTo(start);}catch(InvalidOperationException){rejected=true;}
        check(rejected,"clock cannot rewind live history");
        var bad=skip.Capture();
        bad.entries[0].parent=1;
        check(Rejected(bad,skip.Minute) && skip.History[0].parent==0,"causal cycle rejected and snapshot independent");
        bad=skip.Capture();
        bad.entries.Add(bad.entries[2]);
        check(Rejected(bad,skip.Minute),"duplicate outcome rejected");
        bad=skip.Capture();
        bad.entries.RemoveAt(3);
        check(Rejected(bad,skip.Minute),"missing outcome rejected");
        bad=skip.Capture();
        bad.entries[2].until++;
        check(Rejected(bad,skip.Minute),"altered expiry rejected");
        check(Rejected(skip.Capture(),skip.Minute+1),"clock drift rejected");
        var clock=new WorldClock();
        clock.Restore(start*2);
        clock.Advance(4*Day-.125);
        check(!clock.Events.Pass.Blocked && clock.Events.Pass.Remaining==1,"fractional clock before deadline");
        clock.Advance(.125);
        check(clock.Events.Pass.Blocked,"fractional clock reaches exact deadline");
        clock.Restore(clock.Elapsed,RoundTrip(clock.Events));
        check(clock.Events.Pass.Remaining==7*Day,"clock and journal restored together");

        foreach(int days in new[]{30,365,3650})Benchmark(days,check);
    }

    // Stress one incident per cooldown. Compare bulk time jumps with one update per minute.
    static void Benchmark(int days,Action<bool,string> check)
    {
        var bulk=new WorldEvents(360);
        var fine=new WorldEvents(360);
        long bytes=GC.GetAllocatedBytesForCurrentThread();
        long now=Stopwatch.GetTimestamp();
        for(int day=1;day<=days;day++)
        {
            long end=360+day*Day;
            for(long t=fine.Minute+1;t<=end;t++)fine.AdvanceTo(t);
            if(day%39==0)fine.Pass.Initiate();
        }
        double ms=Stopwatch.GetElapsedTime(now).TotalMilliseconds;
        long allocated=GC.GetAllocatedBytesForCurrentThread()-bytes;
        for(int day=39;day<=days;day+=39)
        {
            bulk.AdvanceTo(360+day*Day);
            bulk.Pass.Initiate();
        }
        bulk.AdvanceTo(360+days*Day);
        check(Serialize(fine)==Serialize(bulk),days+" days minute steps and bulk jumps agree");
        check(Serialize(RoundTrip(fine))==Serialize(fine),days+" days replay all deadlines");
        int applied=0,removed=0;
        bool chain=true;
        for(int i=0;i<fine.History.Count;i++)
        {
            var e=fine.History[i];
            chain &= e.id==i+1 && e.parent==i && (i==0 || e.at>=fine.History[i-1].at);
            if(e.phase==EventPhase.Active)applied++;
            if(e.code=="D1" && e.phase==EventPhase.Completed)removed++;
        }
        check(chain && applied==(days+37)/39 && removed==(days+30)/39,days+" days unique effects, removals and parent IDs");
        Console.WriteLine($"WORLD days={days} minutes={days*Day} entries={fine.History.Count} applied={applied} removed={removed} elapsed_ms={ms:F3} allocated_bytes={allocated} json_bytes={System.Text.Encoding.UTF8.GetByteCount(Serialize(fine))}");
    }
}
