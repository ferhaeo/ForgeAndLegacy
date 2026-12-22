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
