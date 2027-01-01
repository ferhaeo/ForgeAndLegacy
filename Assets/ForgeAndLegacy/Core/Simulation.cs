using System;

namespace ForgeAndLegacy
{
    public sealed class WorldClock
    {
        private double elapsed;
        public double Elapsed => elapsed;
        public PersonalWork Personal {get;private set;}=PersonalWork.New();
        public WorldEvents Events { get; private set; } = new WorldEvents(0);

        public void Restore(double time, WorldEvents restored = null, PersonalWork people=null)
        {
            if (!(time >= 0 && time < long.MaxValue) || (restored!=null && restored.Minute!=(long)(time/2)))
                throw new ArgumentOutOfRangeException(nameof(time));
            people?.Restore((long)(time/2));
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
            if(Minutes!=before){Events.AdvanceTo(Minutes);Personal.Advance(Minutes);}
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
