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
