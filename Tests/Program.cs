using ForgeAndLegacy;
using System;
void Check(bool ok, string label)
{
    if (!ok) throw new Exception(label);
    Console.WriteLine("OK " + label);
}
var clock = new WorldClock();
clock.Advance(1.5);
Check(clock.Minute == 0, "partial minute");
clock.Advance(.5);
Check(clock.Minute == 1, "two seconds");
clock.Advance(2877);
Check(clock.Day == 1 && clock.Hour == 23 && clock.Minute == 59, "before midnight");
clock.Advance(1);
Check(clock.Day == 2 && clock.Hour == 0 && clock.Minute == 0, "48 minutes");
var wallet = new Wallet();
wallet.Credit(95);
wallet.Credit(5);
Check(wallet.Gold == 1 && wallet.Silver == 0, "conversion");
Check(wallet.TrySpend(10) && wallet.Gold == 0 && wallet.Silver == 90, "change");
Check(!wallet.TrySpend(91) && wallet.Silver == 90, "insufficient funds");
try { wallet.TrySpend(-1); throw new Exception(); }
catch (ArgumentOutOfRangeException) { Check(wallet.Silver == 90, "negative spend"); }

var bag = new OreBag();
Check(!bag.TryDrop() && bag.Weight == 0, "empty drop");
Check(bag.TryTake() && bag.Weight == 3000 && bag.SpeedFactor < 1, "weight and slowdown");
float partialSpeed = bag.SpeedFactor;
Check(bag.TryTake() && bag.TryTake() && bag.TryTake() && bag.Weight == bag.Capacity, "exact capacity");
Check(!bag.TryTake() && bag.Count == 4 && bag.SpeedFactor < partialSpeed, "refuse overweight");
Check(bag.TryDrop() && bag.Weight == 9000 && bag.TryTake(), "drop and recover");
while (bag.TryDrop()) {}
Check(bag.Weight == 0 && bag.SpeedFactor == 1, "restore speed");
Check(!new OreBag(2999).TryTake(), "one gram short");

var furnace = new Furnace();
Check(!furnace.Start(bag) && !furnace.Collect(bag), "empty furnace");
bag.TryTake();
bag.TryTake();
Check(furnace.Start(bag) && bag.Count == 1 && !furnace.Start(bag) && bag.Count == 1, "single charge");
furnace.Advance(5.99);
Check(!furnace.Collect(bag) && furnace.State == HeatState.Smelting, "not ready");
furnace.Advance(1);
Check(furnace.State == HeatState.Ready && !furnace.Start(bag), "output blocks next charge");
while (bag.TryTake()) {}
Check(!furnace.Collect(bag) && furnace.State == HeatState.Ready, "full bag holds output");
bag.TryDrop();
Check(furnace.Collect(bag) && bag.Ingots == 1 && bag.Weight == 11000, "mixed weight");
Check(!furnace.Collect(bag) && !bag.TryAddIngot() && !bag.TryTake(), "no duplicates or overflow");
Check(furnace.Start(bag), "second charge");
furnace.Advance(Furnace.Seconds);
Check(furnace.Collect(bag) && bag.Ingots == 2 && bag.Count == 2, "repeat production");
Check(bag.TryDropIngot() && bag.TryDropIngot() && !bag.TryDropIngot(), "ingot removal");

foreach(int accurate in new[]{0,2,5})
{
    var load = new OreBag();
    var job = new Craft();
    var money = new Wallet();
    Check(!job.Heat(load) && !job.Strike() && job.Sell(load,money)==0,"no free craft "+accurate);
    load.TryAddIngot();
    Check(job.Heat(load) && load.Weight==2000 && !job.Lift(),"heat reserves mass "+accurate);
    job.Tick(3);
    Check(job.Lift() && job.Place(),"lift and place "+accurate);
    job.Tick(36);
    Check(!job.Strike() && job.Heat(load) && load.Weight==2000,"cold reheat "+accurate);
    job.Tick(3);
    job.Lift(); job.Place();
    for(int hit=0;hit<5;hit++)
    {
        job.beat=hit<accurate?.5f:0f;
        job.Strike();
    }
    Check(!job.Strike() && !job.Sharpen() && job.Quench() && job.Sharpen(),"finish sequence "+accurate);
    int expected=accurate==0?45:accurate==2?75:105;
    Check(job.Sell(load,money)==expected && money.Balance==expected && load.Weight==0,"quality price "+accurate);
    Check(job.Sell(load,money)==0 && money.Balance==expected && job.sold==1,"one sale "+accurate);
}

// Ledger integration: expand every recipe all the way back to raw materials.
Check(Catalog.All.Length==Enum.GetValues<Ware>().Length && Catalog.All.Length==38,"catalog coverage");
var icons=new System.Collections.Generic.HashSet<string>();
foreach(var it in Catalog.All)
{
    Check(Catalog.Get(it.Id)==it && it.Value>0 && it.Icon>=0 && it.Icon<=40 && icons.Add(it.Name),"item "+it.Id);
    var book=new Ledger();
    var account=new Wallet();
    account.Credit(2000);
    bool allowed=it.Id is Ware.Wood or Ware.Coal or Ware.Hide or Ware.Cloth;
    Check(book.Buy(it.Id,2,account)==allowed && book.Count(it.Id)==(allowed?2:0) &&
          account.Balance==(allowed?2000-it.Value*2:2000),"merchant "+it.Id);
    if(allowed)
    {
        Check(!book.Move(it.Id,true) && !book.Sell(it.Id,account),"no supply resale "+it.Id);
        continue;
    }
    Check(!book.Make(it.Id) && !book.Sell(it.Id,account) && account.Balance==2000,"no phantom item "+it.Id);
    if(it.Minutes==0)continue;
    var missing=book.Shortages(it.Id);
    var planPrice=book.BasketCost(missing);
    Check(book.SupplyPlan(it.Id,account)==(planPrice>0) && account.Balance==2000-planPrice &&
        !book.SupplyPlan(it.Id,account),"restock once "+it.Id);
    foreach(var raw in Catalog.All)if(raw.Group==7)book.stock[(int)raw.Id]=missing[(int)raw.Id];
    void BuildOne(Ware part)
    {
        foreach(var input in Catalog.Get(part).Inputs)
        {
            if(book.Count(input.Id)<input.Units && Catalog.Get(input.Id).Minutes==0)throw new Exception("raw shortage "+part);
            while(book.Count(input.Id)<input.Units)BuildOne(input.Id);
        }
        if(!book.Make(part))throw new Exception("craft blocked "+part);
    }
    BuildOne(it.Id);
    Check(book.Move(it.Id,true) && !book.Move(it.Id,true) && !book.Make(it.Id) &&
        Array.TrueForAll(book.stock,n=>n==0),"exact materials "+it.Id);
    Check(book.Move(it.Id,false) && !book.Sell(it.Id,account) && book.Move(it.Id,true) &&
        book.Sell(it.Id,account) && !book.Sell(it.Id,account) && book.Valid() &&
        account.Balance==2000-planPrice+it.Value && book.receipts==it.Value && book.expenses==planPrice,"single transaction "+it.Id);
}
var trade=new Ledger();
var coins=new Wallet();
coins.Credit(12);
Check(!trade.SupplyPlan(Ware.Round,coins) && coins.Balance==12 && trade.Count(Ware.Wood)==0,"basket rollback");
Check(!trade.Buy(Ware.Wood,0,coins) && !trade.Buy(Ware.Wood,int.MaxValue,coins) && !trade.Buy(Ware.Hide,-1,coins),"invalid quantity");
var pack=new OreBag();
Check(pack.TakeMineral(Ware.Gold) && pack.TakeMineral(Ware.Silver) && pack.TakeMineral(Ware.Diamond) &&
    pack.TryTake() && pack.Weight==12000 && !pack.TakeCopper(),"precious cargo weight");
trade.stock[(int)Ware.Gold]=Ledger.Limit;
Check(!trade.Unload(pack) && pack.Count==1 && trade.Count(Ware.Iron)==0,"deposit rollback");
trade.stock[(int)Ware.Gold]=0;
Check(trade.Unload(pack) && !trade.Unload(pack) && pack.Weight==0 && trade.Count(Ware.Diamond)==1,"deposit all once");
trade.stock[(int)Ware.IronBar]=1;
Check(trade.WithdrawBar(pack) && !trade.WithdrawBar(pack) && pack.Ingots==1,"bar to manual forge");
var plan=new Ledger();
plan.stock[(int)Ware.Blade]=1;
plan.stock[(int)Ware.Grip]=1;
plan.Move(Ware.Grip,true);
var needs=plan.Shortages(Ware.LongSword);
Check(needs[(int)Ware.Iron]==1 && needs[(int)Ware.Copper]==1 && needs[(int)Ware.Hide]==1 &&
      needs[(int)Ware.Coal]==2,"use existing blade and protect reserved grip");
plan.stock[(int)Ware.Diamond]=-1;
Check(!plan.Valid(),"reject corrupt ledger");

var stages=new System.Collections.Generic.List<Ware>();
foreach(var entry in Catalog.All)
{
    if(entry.Minutes==0)continue;
    var orders=new Ledger();
    var raw=orders.Shortages(entry.Id,stages);
    int remaining=stages.Count;
    orders.stock=raw;
    while(remaining>0)
    {
        if(stages.Count!=remaining || !orders.Make(stages[0]))throw new Exception("stage "+entry.Id);
        remaining--;
        if(remaining>0)orders.Shortages(entry.Id,stages);
    }
    Check(orders.Count(entry.Id)==1 && orders.Valid(),"step planner "+entry.Id);
}
var sales=new Ledger();
var floatCash=new Wallet();
for(int day=1;day<=8;day++)
{
    for(int slot=0;slot<3;slot++)
    {
        var id=Ledger.Request(day,slot);
        sales.stock[(int)id]+=2;
        long start=floatCash.Balance;
        Check(sales.Demand(id,day)==slot && !sales.Deliver(id,day,floatCash) &&
              sales.Move(id,true) && sales.Move(id,true) && sales.Deliver(id,day,floatCash) &&
              sales.Delivered(day,slot) && !sales.Deliver(id,day,floatCash) && sales.Offered(id)==1 &&
              floatCash.Balance==start+Ledger.Quote(id) && sales.Move(id,false),"daily premium "+day+"-"+slot);
    }
}
