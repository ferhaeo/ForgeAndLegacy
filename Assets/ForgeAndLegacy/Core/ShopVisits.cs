using System;
using System.IO;

namespace ForgeAndLegacy
{
    public enum VisitStage { Empty, Entering, Browsing, Waiting, Calling, Leaving }
    public enum Prospect { Missing, TooDear, Interested }

    [Serializable]
    public struct ShopGuest
    {
        // A local has an existing person ID. A passing traveller has only a temporary appearance.
        public int local,appearance,budget,units;
        public long arrived,call,depart;
        public Ware wanted;
        public bool delayed,served;
        public bool Present=>depart!=0;
        public bool Stranger=>local<0;
        public VisitStage Phase(long minute)
        {
            if(!Present || minute>=depart+3)return VisitStage.Empty;
            if(minute>=depart)return VisitStage.Leaving;
            if(minute<arrived+3)return VisitStage.Entering;
            if(minute<arrived+7)return VisitStage.Browsing;
            if(minute<call)return VisitStage.Waiting;
            return VisitStage.Calling;
        }
        public Prospect Interest(Ledger book,long now)
        {
            if(book.Offered(wanted)<units)return Prospect.Missing;
            return budget<units*CityCalendar.Price(now,wanted,false)?Prospect.TooDear:Prospect.Interested;
        }
    }

    // All times are absolute game minutes. Rendering, dialogue and reopening a save never roll a visit.
    [Serializable]
    public sealed class ShopVisits
    {
        public const int Capacity=3,Looks=6;
        public bool open;
        public int seed=76331;
        public long next;
        public long[] returns=new long[Guilds.People];
        public ShopGuest[] guests=new ShopGuest[Capacity];
        [NonSerialized] public bool away;
        [NonSerialized] public int ring=-1,callout=-1;
        [NonSerialized] public bool walkedOut;
        // Reserve one market actor for each passing look until the visitor has left.
        static readonly int[] standIns={0,22,5,15,26,24};
        public static int Actor(ShopGuest guest)=>guest.Stranger?standIns[guest.appearance]:guest.local;
        static readonly Ware[] wants={Ware.Dagger,Ware.Gloves,Ware.Pick,Ware.Helmet,Ware.Hammer,Ware.Round};
        public int Count
        {
            get {int n=0;foreach(var g in guests)if(g.Present)n++;return n;}
        }
        public int Find(int id)
        {
            for(int i=0;i<Capacity;i++)if(guests[i].Present && guests[i].local==id)return i;
            return -1;
        }
        public static int Interval(long now,MarketStory story,int standing,bool embargo)
        {
            int hour=(int)(now/60%24);
            int minutes=hour<5 || hour>=22?95:hour<7 || hour>=19?40:hour<10 || hour>=16?22:12;
            if(story==MarketStory.QuayFight)minutes+=7;
            if(story==MarketStory.ScalesOpen)minutes-=3;
            if(embargo)minutes+=3;
            return Math.Max(9,minutes-Math.Max(-5,Math.Min(5,standing/12)));
        }
        int Draw(int range)
        {
            seed=(int)((long)seed*48271%2147483647);
            return seed%range;
        }
        public void Open(long now)
        {
            if(open)return;
            open=true;
            long hour=now/60%24;
            next=Math.Max(next,now+(hour<5 || hour>=22?30+Draw(48):2+Draw(3)));
        }
        public void Close()
        {
            open=false;
            ClearSignals();
            Array.Clear(guests,0,guests.Length);
        }
        public void ClearSignals(){ring=callout=-1;walkedOut=false;}
        public void SetAway(bool outside,bool distant,long now)
        {
            if(distant || outside && Count>0)Close();
            if(away && !outside && open && next<=now)next=now+2;
            away=outside;
        }
        public bool Extend(int slot,long now)
        {
            ref var g=ref guests[slot];
            if(!g.Present || now<g.arrived+3 || now>=g.depart || g.delayed)return false;
            g.delayed=true;
            g.depart+=15;g.call=Math.Max(g.call,now+10);
            if(callout==slot)callout=-1;
            return true;
        }
        public bool Dismiss(int slot,long now,bool served)
        {
            ref var g=ref guests[slot];
            if(!g.Present || now>=g.depart || now<g.arrived+3)return false;
            g.depart=now;g.served=served;
            if(callout==slot)callout=-1;
            if(ring==slot)ring=-1;
            return true;
        }
        // Split bulk time at each decision, so tomorrow's news never influences yesterday's visitors.
        internal long Due(long now)
        {
            if(!open || away)return long.MaxValue;
            long due=next;
            foreach(var g in guests)
            {
                if(!g.Present)continue;
                if(g.call>now && g.call<g.depart)due=Math.Min(due,g.call);
                if(g.depart>now)due=Math.Min(due,g.depart);
                due=Math.Min(due,g.depart+3);
            }
            return due;
        }
        internal void Tick(WorldEvents world,PersonalWork personal,TownRoster roster,Ledger stock)
        {
            long now=world.Minute;
            for(int i=0;i<Capacity;i++)
            {
                var g=guests[i];
                if(!g.Present)continue;
                if(now>=g.depart+3)
                {
                    guests[i]=default;
                    if(ring==i)ring=-1;
                    if(callout==i)callout=-1;
                }
                else if(now>=g.depart)
                {
                    if(now==g.depart && !g.served)walkedOut=true;
                    if(callout==i)callout=-1;
                }
                else if(now==g.call)callout=i;
            }
            if(now<next)return;
            var city=CityCalendar.ForIssue(CityCalendar.IssueAt(now));
            int gap=Interval(now,city.Story,world.Relations.Value(Party.People,Party.Smith),world.Pass.Blocked);
            next=now+gap+Draw(1+gap/2);
            int slot=-1;
            for(int i=0;i<Capacity;i++)if(!guests[i].Present){slot=i;break;}
            if(slot<0)return;
            var guest=new ShopGuest{local=-1,arrived=now,units=1};
            int loyalty=0;
            if(Draw(100)<58)
            {
                int total=0;
                foreach(var actor in roster.people)
                {
                    int id=actor.id;
                    var memory=personal[id];
                    if(now<returns[id] || !memory.CanAsk(now) || Occupied(id))continue;
                    Ware need=memory.Repeat?actor.work.alternate:actor.work.primary;
                    int chance=Math.Max(1,6+memory.trust/5);
                    if(stock.Offered(need)>=actor.work.count)chance+=18;
                    if(city.Story==MarketStory.QuayFight && (id==10 || id==23 || id==25))chance+=14;
                    total+=chance;
                    if(Draw(total)<chance)guest.local=id;
                }
            }
            if(guest.Stranger)
            {
                int look=Draw(Looks);
                while(Occupied(standIns[look]))look=(look+1)%Looks;
                guest.appearance=look;
                guest.wanted=wants[look];
                int matches=0;
                if(Draw(100)<65)
                    foreach(var item in Catalog.All)
                        if(stock.Offered(item.Id)>0 && Draw(++matches)==0)guest.wanted=item.Id;
                guest.budget=Math.Max(1,Catalog.Get(guest.wanted).Value*(80+Draw(61))/100);
            }
            else
            {
                var offer=personal.Offer(roster[guest.local],world);
                if(!offer.Open)return;
                guest.wanted=offer.item;
                guest.units=offer.amount;
                guest.budget=offer.payment;
                loyalty=personal[guest.local].trust;
                returns[guest.local]=now+360+Draw(481);
            }
            // The weapon rack, workbench and front display each have one clear standing place.
            int preferred=Catalog.Get(guest.wanted).Group switch {0 or 1=>0,4 or 5 or 7 or 8=>1,_=>2};
            if(!guests[preferred].Present)slot=preferred;
            guest.call=now+10+Draw(6);
            guest.depart=guest.call+Math.Max(6,10+Draw(14)+loyalty/10);
            guests[slot]=guest;
            ring=slot;
        }
        bool Occupied(int id)
        {
            foreach(var g in guests)if(g.Present && Actor(g)==id)return true;
            return false;
        }
        public void Validate(long now,bool outside)
        {
            if(guests==null || guests.Length!=Capacity || returns==null || returns.Length!=Guilds.People ||
               seed<=0 || seed>=int.MaxValue || next<0 || next>now+180 || (open && !outside && next<=now))
                throw new InvalidDataException("Dükkân saatleri");
            foreach(long t in returns)if(t<0 || t>now+840)throw new InvalidDataException("Ziyaret saati");
            int occupied=0;
            foreach(var g in guests)
            {
                if(!g.Present)continue;
                if(!open || outside || g.local< -1 || g.local>=Guilds.People ||
                   (uint)g.appearance>=Looks || g.arrived<0 || g.arrived>now || g.call<g.arrived+7 ||
                   g.call>g.arrived+65 || g.depart<g.arrived+3 || g.depart>g.arrived+70 || g.depart+3<=now ||
                   g.units<1 || g.units>5 || g.Stranger && g.units!=1 || g.budget<=0 || g.budget>10000 ||
                   (uint)g.wanted>=Catalog.All.Length || Catalog.Get(g.wanted).Supplied ||
                   g.served && g.depart>now)throw new InvalidDataException("Geçersiz ziyaret");
                int bit=1<<Actor(g);
                if((bit&occupied)!=0)throw new InvalidDataException("Yinelenen ziyaretçi");
                occupied|=bit;
            }
            away=outside;
            ClearSignals();
        }
    }
}
