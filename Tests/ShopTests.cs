using ForgeAndLegacy;
using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Text.Json;

static class ShopTests
{
    static readonly JsonSerializerOptions Format=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};
    static string Save(ShopVisits shop)=>JsonSerializer.Serialize(shop,Format);
    static ShopVisits Copy(ShopVisits shop)=>JsonSerializer.Deserialize<ShopVisits>(Save(shop),Format);
    public static void Run(Action<bool,string> check)
    {
        var roster=JsonSerializer.Deserialize<TownRoster>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Townspeople.json")),Format);
        roster.Index();
        var stock=new Ledger();
        WorldClock Start()
        {
            var c=new WorldClock();
            c.Restore(1200);
            c.BindShop(roster,stock);
            return c;
        }
        var clock=Start();
        var shop=clock.Shop;
        long Now()=>clock.Events.Minute;
        void To(long time)=>clock.Advance((time-Now())*2);
        check(!shop.open && shop.Count==0,"empty shop is closed by default");
        To(2040);
        check(shop.Count==0 && shop.next==0,"closed days do not roll traffic");
        shop.Open(Now());
        var first=shop.next;
        shop.Open(Now());
        check(first==shop.next && first-Now() is >=2 and <=4,"opening is idempotent");
        To(first);
        int slot=shop.ring;
        var g=shop.guests[slot];
        check(slot>=0 && g.Phase(Now())==VisitStage.Entering && !shop.Dismiss(slot,Now(),true),"arrival bell and threshold");
        shop.ClearSignals();
        To(first+3);
        check(g.Phase(Now())==VisitStage.Browsing && shop.ring==-1,"one doorbell per visit");
        To(first+7);
        check(g.Phase(Now())==VisitStage.Waiting,"browse before waiting");
        To(g.call);
        check(g.Phase(Now())==VisitStage.Calling && shop.callout==slot,"call for attention exactly on time");
        check(shop.Extend(slot,Now()) && !shop.Extend(slot,Now()) && shop.guests[slot].depart==g.depart+15 && shop.callout==-1,"wait added once");
        var saved=Copy(shop);
        saved.Validate(Now(),false);
        check(Save(saved)==Save(shop) && saved.callout<0 && saved.ring<0,"open store resumes without replay");
        void Bad(Action<ShopVisits> change,string label)
        {
            var invalid=Copy(shop);
            change(invalid);
            try{invalid.Validate(Now(),false);check(false,label);}
            catch(InvalidDataException){check(true,label);}
        }
        Bad(s=>s.guests[(slot+1)%3]=s.guests[slot],"reject duplicate visitors");
        Bad(s=>s.guests[slot].budget=-55,"reject negative purse");
        Bad(s=>s.guests[slot].wanted=(Ware)999,"reject invalid product");
        Bad(s=>s.seed=0,"reject invalid random state");
        Bad(s=>s.next=Now(),"reject stale scheduler");
        Bad(s=>s.open=false,"reject abandoned visitors");
        To(g.depart+15);
        check(shop.walkedOut && shop.guests[slot].Phase(Now())==VisitStage.Leaving && !shop.Extend(slot,Now()),"patience runs out");
        To(g.depart+18);
        check(!shop.guests[slot].Present || shop.guests[slot].arrived>g.arrived,"visitor vacates the aisle");
        shop.Close();
        check(shop.Count==0 && shop.ring<0 && shop.callout<0,"closing frees seats and alerts");
        shop.Open(Now());
        shop.SetAway(true,false,Now());
        To(Now()+450);
        check(shop.open && shop.Count==0,"reading outside pauses arrivals");
        shop.SetAway(false,false,Now());
        check(shop.next==Now()+2,"no queue burst on return");
        To(shop.next+4);
        slot=shop.ring;
        check(shop.Count==1 && shop.Dismiss(slot,Now(),true) && !shop.Dismiss(slot,Now(),true),"single farewell");
        To(Now()+3);
        check(!shop.walkedOut && shop.Count==0,"served customer walks out quietly");
        shop.SetAway(true,true,Now());
        To(Now()+1440);
        check(!shop.open && shop.Count==0,"mine trip closes until reopened");
        int Gap(long at,MarketStory story=MarketStory.Other,int trust=0,bool blocked=false)=>ShopVisits.Interval(at,story,trust,blocked);
        check(Gap(60)>Gap(370) && Gap(370)>Gap(650) && Gap(650)<Gap(1000),"traffic follows time of day");
        check(Gap(600,MarketStory.QuayFight)>Gap(600) && Gap(600,MarketStory.ScalesOpen)<Gap(600)
              && Gap(600,blocked:true)>Gap(600) && Gap(600,trust:60)<Gap(600,trust:-60),"news, reputation and pass alter footfall");
        stock.stock[(int)Ware.Dagger]=1;
        var buyer=new ShopGuest{wanted=Ware.Dagger,units=1,budget=1};
        check(buyer.Interest(stock,Now())==Prospect.Missing && stock.Move(Ware.Dagger,true) &&
              buyer.Interest(stock,Now())==Prospect.TooDear,"stockroom is not a sales shelf");
        buyer.budget=1000;
        check(buyer.Interest(stock,Now())==Prospect.Interested && stock.Offered(Ware.Dagger)==1,"customer inspects, never silently buys");

        var fast=Start();
        var slow=Start();
        fast.Shop.Open(600);
        slow.Shop.Open(600);
        int locals=0,strangers=0,max=0,seen=0,stockHits=0;
        long last=0;
        var cooldown=new long[Guilds.People];
        int period=1440*45;
        fast.Advance(period*2);
        for(int n=0;n<period;n++)
        {
            slow.Advance(2);
            var s=slow.Shop;
            max=Math.Max(max,s.Count);
            if(s.ring>=0)
            {
                var v=s.guests[s.ring];
                if(v.arrived<=last)throw new Exception("duplicate arrival");
                last=v.arrived;
                if(v.Stranger){strangers++;if(v.wanted==Ware.Dagger)stockHits++;}
                else
                {
                    if(last<cooldown[v.local])throw new Exception("repeated local");
                    cooldown[v.local]=s.returns[v.local];
                    seen|=1<<v.local;
                    var offer=slow.Personal.Offer(roster[v.local],slow.Events);
                    if(v.wanted!=offer.item || v.units!=offer.amount || v.budget!=offer.payment)throw new Exception("mismatched need");
                    locals++;
                }
            }
            s.Validate(slow.Events.Minute,false);
        }
        check(max==3 && seen==(1<<28)-1 && strangers>100 && locals>100 && stockHits>strangers/2,"28 local needs and transient shoppers, bounded capacity and shelf bias");
        fast.Shop.ClearSignals();
        check(Save(fast.Shop)==Save(slow.Shop),"single jump matches 64800 minute ticks across news and day boundaries");
        check(stock.Valid() && stock.Offered(Ware.Dagger)==1 && slow.Personal.members.All(x=>x.past.Count==0),"passers create no memories, charges or stock changes");
        // Commit to every local job and check that no one requests a second one.
        var busy=Start();
        foreach(var person in roster.people)
            if(!busy.Personal.Commit(person,busy.Events,Terms.Standard))throw new Exception("could not reserve job");
        busy.Shop.Open(600);
        bool duplicates=false;
        int passing=0;
        for(int i=0;i<300;i++)
        {
            busy.Advance(2);
            int door=busy.Shop.ring;
            if(door<0)continue;
            if(busy.Shop.guests[door].Stranger)passing++;else duplicates=true;
            busy.Shop.ClearSignals();
        }
        check(!duplicates && passing>5,"all 28 active jobs prevent repeat approaches but travellers still arrive");
        busy.Shop.Close();
        check(busy.Personal.members.All(x=>x.order.Open),"closing leaves all accepted orders intact");

        var live=Start();
        live.Shop.Open(600);
        live.Advance((live.Shop.next-600+4)*2);
        int firstSlot=live.Shop.ring;
        live.Shop.ClearSignals(); // Consume the original bell as the view does before saving.
        live.Shop.Extend(firstSlot,live.Events.Minute);
        var resume=Copy(live.Shop);
        resume.Validate(live.Events.Minute,false);
        var reloaded=Start();
        reloaded.Restore(live.Elapsed,WorldEvents.Restore(live.Events.Capture(),live.Events.Minute),shop:resume);
        bool same=true;
        for(int i=0;i<300;i++)
        {
            live.Advance(14);
            reloaded.Advance(14);
            same&=Save(live.Shop)==Save(reloaded.Shop);
        }
        check(same,"a saved extended visit preserves the next 35 hours of arrivals, prices and exits");
        var away=Start();
        away.Shop.Open(600);
        away.Shop.SetAway(true,false,600);
        away.Advance(400);
        var outsideSave=Copy(away.Shop);
        outsideSave.Validate(away.Events.Minute,true);
        check(outsideSave.away && outsideSave.open && outsideSave.next<away.Events.Minute,"open sign survives a saved newspaper break");
        outsideSave.SetAway(false,false,away.Events.Minute);
        check(outsideSave.next==away.Events.Minute+2,"saved break cannot release a backlog of customers");

        var longRun=Start();
        longRun.Shop.Open(600);
        var watch=Stopwatch.StartNew();
        int days=Environment.GetEnvironmentVariable("CADIA_STRESS")=="1"?3650:90;
        for(int i=0;i<days;i++)
        {
            longRun.Advance(2880);
            longRun.Shop.Validate(longRun.Events.Minute,false);
        }
        watch.Stop();
        int bytes=Save(longRun.Shop).Length;
        Console.WriteLine($"SHOP days={days} ms={watch.ElapsedMilliseconds} bytes={bytes} sample45d locals={locals} passers={strangers} peak={max}");
        check(bytes<1600 && longRun.Shop.Count<=3 && longRun.Shop.returns.Length==28,"visitor state stays bounded");
    }
}
