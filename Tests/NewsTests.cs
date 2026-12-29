using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using ForgeAndLegacy;

static class NewsTests
{
    const Party U=Party.Smith, A=Party.Aldren, G=Party.Guard, D=Party.Draven;
    const int Day=WorldEvents.Day;
    static readonly JsonSerializerOptions Json=new JsonSerializerOptions{IncludeFields=true};
    static WorldEvents Again(WorldEvents w)
    {
        var buffer=JsonSerializer.SerializeToUtf8Bytes(w.Capture(),Json);
        return WorldEvents.Restore(JsonSerializer.Deserialize<WorldMemory>(buffer,Json),w.Minute);
    }
    static bool Invalid(WorldMemory m)
    {
        try{WorldEvents.Restore(m,m.minute);return false;}
        catch(InvalidDataException){return true;}
    }
    static string State(WorldEvents w)=>JsonSerializer.Serialize(new {
        clock=w.Minute, log=w.Capture(), changes=w.Relations.Changes, news=w.News.Reports,
        w.News.Pending,w.Pass.Trust,w.Pass.Phase,w.Pass.Due,w.News.Revision
    },Json);
    public static void Run(Action<bool,string> check)
    {
        var w=new WorldEvents(360);
        check(w.News.Reports.Count==0 && !w.News.Publish(1),"no phantom witness at startup");
        w.Relations.RecordSale();
        var r=w.News.Reports.Single();
        check(r.Confidence(Party.People)==100 && r.Confidence(A)==0 && w.News.Pending==2,"firsthand witness only at sale");
        w.AdvanceTo(404);
        check(r.Confidence(Party.Merchants)==0,"rumor cannot arrive early");
        w.AdvanceTo(405);
        check(r.Confidence(Party.Merchants)==56 && r.Confidence(A)==0,"first courier in 45 minutes");
        w.AdvanceTo(465);
        check(r.Confidence(A)==38 && w.Relations.Value(A,U)==10,"unverified rumor has no diplomatic effect");
        check(!w.News.Disclose(r.Id,false) && w.News.Publish(r.Id) && !w.News.Publish(r.Id),"one signed receipt per source");
        w.AdvanceTo(524);
        w=Again(w);
        check(w.News.Pending==2 && w.Relations.Value(A,U)==10,"mid-route restore preserves deadline");
        w.AdvanceTo(525);
        check(w.Relations.Value(A,U)==12 && w.News.Reports.Single().Confidence(A)==98,"delivered evidence upgrades hearsay");
        w.AdvanceTo(585);
        check(w.News.Pending==0 && w.Relations.Value(Party.Smiths,U)==1 && w.Relations.Changes.Last().Id==3,"receipt passed to guild with parent id");
        string state=State(w);
        for(int i=0;i<10;i++)w=Again(w);
        check(State(w)==state,"ten JSON reloads cannot award twice");
        var bad=w.Capture();bad.entries[2].parent=1;
        check(Invalid(bad),"receipt with wrong origin rejected");
        bad=w.Capture();bad.beforeNews=bad.entries.Count+1;
        check(Invalid(bad),"invalid migration boundary rejected");
        w=new WorldEvents(0);
        w.Relations.RecordDelivery(2);
        r=w.News.Reports.Single();
        check(w.News.Disclose(r.Id,false) && !w.News.Publish(r.Id) && !w.News.Disclose(r.Id,true),"private route excludes all competing choices");
        w.AdvanceTo(120);
        var s=w.News.Reports.Last();
        check(s.Confidence(G)==0 && s.Confidence(D)==0 && s.Trail.Count==1 && w.Relations.Value(Party.BlackMarket,U)==6,"private note does not leak without witness");
        check(w.Relations.Value(D,U)==74 && w.Relations.Value(G,U)==0,"public order does not reveal secret");
        check(State(Again(w))==State(w),"concealed outcome survives replay");
        w=new WorldEvents(0);
        w.Relations.RecordDelivery(2);
        w.News.Disclose(2,true);
        w.AdvanceTo(44);
        check(w.Relations.Value(G,U)==0 && w.News.Reports.Last().Confidence(Party.Adventurers)==100,"Eren sees before guard knows");
        w.AdvanceTo(45);
        check(w.Relations.Value(G,U)==-4 && w.Relations.Value(D,U)==74,"guard reacts before the castle");
        w=Again(w);
        w.AdvanceTo(90);
        check(w.Relations.Value(D,U)==66 && w.News.Reports.Last().Confidence(D)==82,"castle learns via guard and loses eight");
        check(w.News.Reports.Last().Trail.Last().From==G && w.Relations.Value(Party.Valen,U)==45,"uninformed house stays neutral");
        bad=w.Capture();bad.entries[2].observed=false;
        check(Invalid(bad),"inconsistent witness fact rejected");
        w=new WorldEvents(0);
        w.Relations.RecordDelivery(1);
        w.News.Disclose(2,true);w.AdvanceTo(91);
        check(w.Relations.Value(G,U)==0 && w.News.Reports.Last().Trail.Count==3,"guard as customer reacts once");
        w=new WorldEvents(0);
        w.Relations.RecordDelivery(0);
        w.News.Publish(2);
        w.AdvanceTo(120);
        check(w.News.Reports[0].Confidence(A)==98 && w.Relations.Value(A,U)==12,"stronger proof is never overwritten by gossip");
        w=new WorldEvents(0);
        w.AdvanceTo(2*Day+120);
        r=w.News.Reports.Single();
        check(w.Pass.Blocked && r.Kind==NewsKind.Allegation && r.Confidence(Party.Valen)==24 &&
            w.Relations.Value(Party.Valen,U)==45,"embargo opens unverified allegation");
        check(w.News.Publish(r.Id) && !r.Corrected,"investigation needs time");
        w.AdvanceTo(2*Day+150);
        check(r.Corrected && w.Pass.Blocked && w.Relations.Value(Party.Valen,U)==48,"debunking an allegation cannot lift embargo");
        w.AdvanceTo(2*Day+210);
        check(r.Trail.Count==7 && r.Confidence(Party.People)==90 && w.News.Pending==0,"public correction reaches all recipients");
        w=new WorldEvents(360);
        w.Relations.RecordSale();
        w.AdvanceTo(360+Day);
        check(!w.News.Publish(2) && w.Relations.RecordSale(),"expired choice cannot block a new day");
        w=new WorldEvents(0);
        w.Relations.RecordHunter();
        var old=w.Capture();old.schema=2;
        w=WorldEvents.Restore(old,0);w.AdvanceTo(180);
        check(w.News.Reports.Count==0 && w.Relations.Value(Party.Smiths,U)==0,"0.7.1 no retroactive witnesses");
        check(w.Relations.RecordSale() && State(Again(w))==State(w),"old history and new reports coexist");
        w=new WorldEvents(0);
        for(int i=0;i<30;i++){w.AdvanceTo(i*Day);w.Relations.RecordDelivery(0);}
        check(w.Relations.Value(Party.Merchants,U)==100 && w.News.Open(w.News.Reports.Last()) &&
              w.News.Reports.Last().At==29*Day,"orders keep generating documents after trust cap");
        DeadEnds(check);
        foreach(int seed in new[]{17,271,991,2072})Chaos(seed,check);
        Years(10,check);Years(100,check);
    }

    static void DeadEnds(Action<bool,string> check)
    {
        int paths=0;
        bool ok=true;
        foreach(bool previousWork in new[]{false,true})
        foreach(bool permit in new[]{false,true})
        foreach(int trust in new[]{-100,-75,-70,-69,0,100})
        foreach(var decision in new[]{Deed.None,Deed.Garrison,Deed.Toll,Deed.Accord})
        {
            var w=new WorldEvents(0);
            if(previousWork)w.Relations.RecordSale();
            w.Pass.SetConditions(trust,permit);
            w.Relations.Decide(decision);
            w.AdvanceTo(41*Day);
            ok &= w.News.Pending==0 && w.Pass.CanInitiate && !w.Pass.Blocked && w.Pass.Due==0;
            w.Pass.SetConditions(-75,true);
            if(w.Pass.CanInitiate)w.Pass.Initiate();
            ok &= w.Relations.Pending && w.Relations.RecordDelivery(0) && w.Relations.Decide(Deed.Accord);
            paths++;
        }
        check(ok && paths==96,"96 permit, trust, work and decision paths can close and reopen");
    }

    static void Chaos(int seed,Action<bool,string> check)
    {
        var rng=new Random(seed);
        var w=new WorldEvents(360);
        bool valid=true;
        for(int i=0;i<1200;i++)
        {
            w.AdvanceTo(w.Minute+rng.Next(0,201));
            int id=w.News.Reports.Count==0?0:w.News.Reports[rng.Next(Math.Max(0,w.News.Reports.Count-6),w.News.Reports.Count)].Id;
            switch(rng.Next(11))
            {
                case 0:w.News.Publish(id);break;
                case 1:w.News.Disclose(id,rng.Next(2)==0);break;
                case 2:w.Relations.RecordHunter();break;
                case 3:w.Relations.RecordDelivery(rng.Next(3));break;
                case 4:w.Pass.SetConditions(rng.Next(-100,101),rng.Next(2)==1);break;
                case 5:w.Relations.RecordSale();break;
                case 6:w.Pass.Initiate();break;
                case 7:w.Relations.Decide((Deed)rng.Next(4,7));break;
                case 8:w.Relations.Adjust((Party)rng.Next(12),(Party)rng.Next(12),rng.Next(2)==0?10:-10);break;
                case 9:w.Pass.Mediate();break;
                default:w.AdvanceTo(w.Minute+Day);break;
            }
            valid &= w.Pass.Due==0 || w.Pass.Due>w.Minute;
            if(i%301==300){var copy=Again(w);valid &= State(w)==State(copy);w=copy;}
        }
        w.AdvanceTo(w.Minute+42*Day);
        check(valid && w.News.Pending==0 && !w.Pass.Blocked && w.Pass.CanInitiate &&
            w.Relations.Changes.All(c=>Math.Abs(c.After)<=100 && c.Id>0 && c.Id<=w.History.Count) &&
            w.News.Reports.All(r=>r.Trail.All(a=>a.At>=r.At && a.At<=w.Minute && a.Confidence>0 && a.Confidence<=100 &&
                    (a.Change==0 || (a.Evidence!=Evidence.Rumor && a.Confidence>=70)))) &&
            State(w)==State(Again(w)),"chaos seed "+seed+" 1200 mixed inputs and reloads");
    }

    static void Years(int years,Action<bool,string> check)
    {
        var timer=Stopwatch.StartNew();
        int days=365*years;
        var minute=new WorldEvents(0);
        var bulk=new WorldEvents(0);
        void Input(WorldEvents w,int d)
        {
            if(d%39==0)w.Pass.Initiate();
            if(d%13==0)
            {
                w.Relations.RecordDelivery(d%3);
                int id=w.News.Reports.Last().Id;
                if(d%2==0)w.News.Publish(id);
                else w.News.Disclose(id,d%5!=0);
            }
            if(d%17==0)w.Relations.RecordSale();
        }
        for(int d=0;d<days;d++)
        {
            Input(minute,d);Input(bulk,d);
            long end=(long)(d+1)*Day;
            for(long m=minute.Minute+1;m<=end;m++)minute.AdvanceTo(m);
            bulk.AdvanceTo(end);
        }
        timer.Stop();
        string expected=State(minute);
        check(expected==State(bulk),years+" year stepped and bulk timelines identical including diplomatic effects");
        check(expected==State(Again(bulk)),years+" year full JSON replay includes in-flight news");
        Console.WriteLine($"NEWS years={years} minutes={minute.Minute} entries={minute.History.Count} reports={minute.News.Reports.Count} arrivals={minute.News.Revision} elapsed_ms={timer.Elapsed.TotalMilliseconds:F3}");
    }
}
