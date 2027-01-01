using ForgeAndLegacy;
using System;
void Check(bool ok, string label)
{
    if (!ok) throw new Exception(label);
    Console.WriteLine("OK " + label);
}
var knownGuilds=0;
var peopleNames=new System.Collections.Generic.HashSet<string>();
var insigniaNames=new System.Collections.Generic.HashSet<string>();
Check(Guilds.People==28 && Guilds.Known(0)==0,"newcomer starts without contacts");
for(int i=0;i<Guilds.People;i++)
{
    int group=Guilds.Of(i);
    Check(peopleNames.Add(Guilds.Name(i)) && group>=0 && group<Guilds.Count,"named citizen "+i);
    if(!Guilds.IsHost(i))continue;
    Check(group==i-Guilds.FirstHost && insigniaNames.Add(Guilds.Get(group).sign),"distinct standard "+group);
    knownGuilds|=1<<group;
}
Check(Guilds.Known(knownGuilds)==Guilds.Count,"all groups have a host");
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
    book.oreStock=Lots.Import(book.Count);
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
    orders.oreStock=Lots.Import(orders.Count);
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

// 0.5.1 • assay, allocation, heat and loss
var blend=new Lots();
blend.items.Add(new Parcel(Ware.Iron,1050));
blend.items.Add(new Parcel(Ware.Copper,1500));
blend.items.Add(new Parcel(Ware.Iron,2701));
Check(blend.Blend(Ware.Iron) && blend.Peek(Ware.Iron).grams==1875 &&
    blend.Peek(Ware.Iron,1).grams==1876 && blend.Peek(Ware.Copper).grams==1500,"blend preserves odd gram");
var refinery=new Refinery();
int cast=0;
long inputGrams=0;
for(int i=0;i<500;i++)
{
    Ware mineral=Ware.Copper+i%4;
    var parcel=new Parcel(mineral,900+(i*347)%2100);
    int count=refinery.Process(parcel,i%6);
    cast+=count;
    inputGrams+=OreBag.PieceGrams;
    long total=refinery.slag+refinery.loss+cast*2000L;
    foreach(int grams in refinery.residue)total+=grams;
    if(inputGrams!=total || !refinery.Valid())throw new Exception("mass imbalance "+i);
}
Check(cast>0,"500 assays conserve grams across four metals");
int silverBefore=refinery.Remainder(Ware.Silver);
Check(refinery.Process(new Parcel(Ware.Diamond,1500))==1 && refinery.cutGrams==1275 &&
    refinery.Remainder(Ware.Silver)==silverBefore,"diamonds cut independently");
var tools=new Mining();
Check(tools.Wear() && tools.Life==35 && tools.durability[1]==18,"independent handles");
tools.active=1;tools.durability[1]=1;
Check(tools.Wear() && !tools.Wear() && tools.Repair(new Wallet()) && tools.Life==6,"no broken tool lockout");
var workPurse=new Wallet();workPurse.Credit(20);
Check(tools.Repair(workPurse) && tools.Life==18 && workPurse.Balance==16,"priced repair");
var loaded=new OreBag();
var pit=new Furnace();
var ladle=new Refinery();
Check(loaded.Pack(new Parcel(Ware.Iron,2700)) && pit.Start(loaded) && pit.Pump() && pit.Temperature>780,"pump changes heat");
while(loaded.TakeCopper()){}
Check(!pit.Cancel(loaded) && pit.Fine==2700,"cancel needs free space");
loaded.SellCopper();
Check(pit.Cancel(loaded) && !pit.Cancel(loaded) && loaded.Cargo.Peek(Ware.Iron).grams==2700,"cancel once");
Check(pit.Start(loaded) && !pit.Start(loaded),"reserve exactly one ore");
for(int i=0;i<5;i++)pit.Pump();
Check(pit.Air==5 && !pit.Pump(),"bounded bellows boost");
pit.Advance(6);
ladle.residue[1]=1750;
Check(!pit.Collect(loaded,ladle) && ladle.loss==0 && pit.State==HeatState.Ready,"hold two bars");
loaded.SellCopper();
Check(pit.Collect(loaded,ladle) && loaded.Ingots==2 && ladle.residue[1]==423 && !pit.Collect(loaded,ladle),"cast two bars once");
var batch=new Ledger();
var haul=new OreBag();
haul.Pack(new Parcel(Ware.Iron,1200));haul.Pack(new Parcel(Ware.Iron,1500));
Check(batch.Unload(haul) && batch.Valid() && batch.Shortages(Ware.Grip)[(int)Ware.Hide]==1,"deposit parcels");
var workSteps=new System.Collections.Generic.List<Ware>();
var bill=batch.Shortages(Ware.IronBar,workSteps);
Check(bill[(int)Ware.Coal]==2 && workSteps.Count==2,"plan one additional bar from lean charges");
bill=batch.Shortages(Ware.Guard,workSteps);
Check(bill[(int)Ware.Coal]==2 && bill[(int)Ware.Iron]==0 && workSteps.Count==3,"planner accounts for lean ore");
Check(batch.Move(Ware.Iron,true) && batch.oreShelf.Peek(Ware.Iron).grams==1200 && batch.Valid(),"shelf reserves exact assay");
Check(batch.Buy(Ware.Coal,2,workPurse) && batch.Make(Ware.IronBar) && batch.Count(Ware.IronBar)==0 &&
    batch.mill.residue[1]==1410 && !batch.Make(Ware.IronBar),"low yield cannot spend shelf");
Check(batch.Move(Ware.Iron,false) && batch.Make(Ware.IronBar) && batch.Count(Ware.IronBar)==1 &&
    batch.mill.residue[1]==538 && batch.Valid(),"residue carries to next cast");
batch.stock[(int)Ware.Gold]=1;
Check(!batch.Valid(),"unmatched raw counter rejected");

// 0.6.0 - A forecast must not consume a single piece, or treat lean ore as rich ore.
var testPack=new OreBag();
var trialStore=new Ledger();
Check(testPack.Pack(new Parcel(Ware.Iron,1250)) && testPack.Pack(new Parcel(Ware.Iron,2400))
    && testPack.Pack(new Parcel(Ware.Copper,1080)), "assorted parcels for story preview");
var forecast=trialStore.Shortages(Ware.LongSword,null,testPack);
Check(testPack.Weight==9000 && trialStore.Count(Ware.Iron)==0 && forecast[(int)Ware.Iron]==1 &&
    forecast[(int)Ware.Copper]==1,"sword forecast accounts for grades without moving cargo");
Check(trialStore.Unload(testPack) && System.Linq.Enumerable.SequenceEqual(forecast,trialStore.Shortages(Ware.LongSword)),
    "sword forecast matches real deposit");
Check(trialStore.WithdrawOre(Ware.Iron,testPack) && testPack.Cargo.Peek(Ware.Iron).grams==1250 &&
    trialStore.oreStock.Peek(Ware.Iron).grams==2400 && trialStore.Valid(), "withdraw starter ore keeps exact grade");
Check(testPack.TryTake() && testPack.TryTake() && testPack.TryTake() &&
    !trialStore.WithdrawOre(Ware.Iron,testPack) && trialStore.Count(Ware.Iron)==1 && trialStore.Valid(),
    "full pack leaves store untouched");
testPack.Expanded=true;
Check(trialStore.WithdrawOre(Ware.Iron,testPack) && testPack.Weight==15000 && testPack.SpeedFactor==1 &&
    trialStore.Valid(),"admin load ignores speed penalty");
Check(new OreBag().Capacity==12000 && !new OreBag().Expanded, "admin settings remain local");

WorldTests.Run(Check);
SocialTests.Run(Check);
NewsTests.Run(Check);

GazetteTests.Run(Check);

TownTests.Run(Check);

PersonalTests.Run(Check);
ShopTests.Run(Check);
