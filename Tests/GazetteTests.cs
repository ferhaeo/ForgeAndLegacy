using System;
using ForgeAndLegacy;

static class GazetteTests
{
    public static void Run(Action<bool,string> ok)
    {
        const long day=1440, first=420;
        var world=new WorldEvents(360);
        ok(CityCalendar.IssueAt(first-1)==0 && CityCalendar.IssueAt(first)==1 &&
            CityCalendar.IssueAt(first+day-1)==1 && CityCalendar.IssueAt(first+day)==2,"post changes only at seven");
        bool rejected=false;
        try {new Gazette(world,1);}catch(ArgumentOutOfRangeException){rejected=true;}
        ok(rejected,"no premature paper");
        world.AdvanceTo(first);
        var original=new Gazette(world,1);
        ok(original.HasLead && original.Head.Contains("kavgası") && original.Local.Title.Contains("Değirmen"),"public dispute plus unrelated local news");
        ok(world.Relations.Decide(Deed.Toll) && new Gazette(world,1).Head==original.Head,"a choice on the bell cannot rewrite print");
        world.AdvanceTo(day+first);
        ok(new Gazette(world,2).Head.Contains("kabul etti") && !world.Pass.Blocked,"published toll matches decision");
        var copy=WorldEvents.Restore(world.Capture(),world.Minute);
        ok(new Gazette(copy,1).Head==original.Head && new Gazette(copy,2).Body==new Gazette(world,2).Body,"historic print survives replay");
        var idle=new WorldEvents(360);
        idle.AdvanceTo(2*day+first);
        var third=new Gazette(idle,3);
        ok(idle.Pass.Blocked && third.Head.Contains("durdu") && third.Local.Title.Contains("arbede"),"ambargo and guild clash without player input");
        ok(CityCalendar.ForIssue(2).Title.Contains("tartı") && CityCalendar.ForIssue(4).Title.Contains("Terazi"),"cause and outcome in successive editions");
        idle.AdvanceTo(9*day+first);
        ok(!idle.Pass.Blocked && new Gazette(idle,10).Head.Contains("yeniden"),"automatic reopening makes the paper");
        var slow=new WorldEvents(360);
        for(int n=1;n<=125;n++)
        {
            long minute=CityCalendar.Printed(n);
            slow.AdvanceTo(minute);
            if(n==125)idle.AdvanceTo(minute);
        }
        bool same=true;
        for(int n=1;n<=125;n++)
        {
            var a=new Gazette(slow,n);
            var b=new Gazette(idle,n);
            same &= a.Head==b.Head && a.Body==b.Body && a.Local.Notice==b.Local.Notice;
        }
        ok(same,"125 mornings match after time skip");
        var sale=new WorldClock();
        var till=new Wallet();var store=new Ledger();
        var item=Ware.IronBar;
        int basic=Catalog.Get(item).Value;
        sale.Restore(720);
        sale.Advance(2*(first+day*2-360));
        store.stock[(int)item]=2;
        ok(store.Move(item,true) && store.SellNow(item,sale,till) && till.Balance==basic+6 && store.receipts==till.Balance,"guild clash changes actual till");
        ok(!store.SellNow(item,sale,till) && till.Balance==basic+6,"no payment for missing item");
        sale.Advance(2*(day-1));
        ok(CityCalendar.Price(sale.Events.Minute,item,true)==Ledger.Quote(item)+6,"yesterday's premium until 06.59");
        sale.Advance(2);
        ok(store.Move(item,true) && store.SellNow(item,sale,till) && till.Balance==2*basic+6 && store.Valid(),"premium expires at next printing");
        var offers=new System.Collections.Generic.HashSet<Ware>();
        var premiums=new System.Collections.Generic.HashSet<Ware>();
        for(int d=1;d<=700;d++)
        {
            var dayEvent=CityCalendar.ForIssue(d);
            if(dayEvent.Extra==0)continue;
            Ware product=dayEvent.Product;
            var shop=new Ledger();
            var account=new Wallet();
            var today=new WorldClock();
            today.Restore(CityCalendar.Printed(d)*2);
            shop.stock[(int)product]=1;
            if(premiums.Add(product))
                ok(shop.Move(product,true) && shop.SellNow(product,today,account) &&
                    account.Balance==Catalog.Get(product).Value+dayEvent.Extra && shop.Valid(),"market bonus "+product);
            else if(shop.Demand(product,d)>=0 && offers.Add(product))
                ok(shop.Move(product,true) && shop.DeliverNow(product,today,account) &&
                    account.Balance==Ledger.Quote(product)+dayEvent.Extra && shop.Valid() &&
                    !shop.DeliverNow(product,today,account),"commission and premium settle once "+product);
        }
        ok(premiums.Count==6 && offers.Count>=1,"all six economic chains exercised");
        var mediated=new WorldEvents(360);
        mediated.AdvanceTo(500);
        mediated.Relations.RecordHunter();
        ok(mediated.Relations.Decide(Deed.Accord),"qualified smith mediates");
        mediated.AdvanceTo(2*day+first);
        ok(new Gazette(mediated,2).Head.Contains("uzlaşma") && !new Gazette(mediated,3).HasLead &&
            new Gazette(mediated,3).Local.Title==third.Local.Title,"peace prevents embargo but not independent town incident");
        var secret=new WorldEvents(360);
        secret.AdvanceTo(500);
        secret.Relations.RecordDelivery(2);
        ok(secret.News.Disclose(secret.News.Reports[0].Id,false),"make unseen copy");
        secret.AdvanceTo(day+first);
        var news=new Gazette(secret,2);
        ok(news.Source=="Pazar söylentisi" && !news.Body.Contains("Kül") && !news.Head.Contains("suret"),"order is public but clandestine copy stays private");
        var court=new WorldEvents(360);
        court.AdvanceTo(2*day+first);
        ok(court.News.Publish(court.News.Reports[0].Id),"submit correction");
        court.AdvanceTo(2*day+first+90);
        ok(new Gazette(court,3).Head==third.Head,"courier does not replace printed text");
        court.AdvanceTo(3*day+first);
        ok(new Gazette(court,4).Head.Contains("düzeltme"),"public correction in next edition");
    }
}
