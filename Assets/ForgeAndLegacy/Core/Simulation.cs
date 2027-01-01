using System;

namespace ForgeAndLegacy
{
    public sealed class WorldClock
    {
        private double elapsed;
        public double Elapsed => elapsed;
        public PersonalWork Personal {get;private set;}=PersonalWork.New();
        public ShopVisits Shop {get;private set;}=new ShopVisits();
        TownRoster roster;
        Ledger inventory;
        public void BindShop(TownRoster residents,Ledger book)
        {
            roster=residents;inventory=book;
        }
        public WorldEvents Events { get; private set; } = new WorldEvents(0);

        public void Restore(double time, WorldEvents restored = null, PersonalWork people=null, ShopVisits shop=null)
        {
            if (!(time >= 0 && time < long.MaxValue) || (restored!=null && restored.Minute!=(long)(time/2)))
                throw new ArgumentOutOfRangeException(nameof(time));
            people?.Restore((long)(time/2));
            Shop=shop??new ShopVisits();
            Personal=people??PersonalWork.New();
            elapsed=time;
            Events=restored ?? new WorldEvents(Minutes);
        }
        private long Minutes => (long)(elapsed / 2);
        public long Day => 1 + Minutes / 1440;
        public int Hour => (int)(Minutes / 60 % 24);
        public int Minute => (int)(Minutes % 60);

        public void Advance(double seconds)
        {
            if (seconds < 0 || double.IsNaN(seconds) || elapsed + seconds >= long.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(seconds));
            long before=Minutes;
            elapsed += seconds;
            long target=Minutes;
            if(target==before)return;
            if(Shop.open && roster!=null && !Shop.away)
            {
                while(true)
                {
                    long due=Shop.Due(Events.Minute);
                    if(due>target)break;
                    Events.AdvanceTo(Math.Max(due,Events.Minute));
                    Personal.Advance(Events.Minute);
                    Shop.Tick(Events,Personal,roster,inventory);
                }
            }
            Events.AdvanceTo(target);
            Personal.Advance(target);
        }
    }

    public sealed class Wallet
    {
        private long balance;
        public long Balance => balance;
        public void Restore(long value) { if(value<0) throw new ArgumentOutOfRangeException(); balance=value; }
        public long Gold => balance / 100;
        public long Silver => balance % 100;

        public void Credit(long silver)
        {
            if (silver < 0) throw new ArgumentOutOfRangeException(nameof(silver));
            balance = checked(balance + silver);
        }

        public bool TrySpend(long silver)
        {
            if (silver < 0) throw new ArgumentOutOfRangeException(nameof(silver));
            if (silver > balance) return false;
            balance -= silver;
            return true;
        }
    }
}
