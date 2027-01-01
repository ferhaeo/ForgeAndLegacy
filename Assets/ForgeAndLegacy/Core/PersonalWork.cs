using System;
using System.Collections.Generic;
using System.IO;

namespace ForgeAndLegacy
{
    [Serializable]
    public sealed class WorkProfile
    {
        public string first,second,want,later;
        public int count,hours,rest;
        [NonSerialized] public Ware primary,alternate;
        public void Index()
        {
            bool Read(string text,out Ware id)=>Enum.TryParse(text,out id) && id.ToString()==text &&
                (uint)id<Catalog.All.Length && Catalog.Get(id).Minutes>0 && !Parcel.IsOre(id);
            if(!Read(first,out primary) || !Read(second,out alternate) || primary==alternate ||
               string.IsNullOrWhiteSpace(want) || string.IsNullOrWhiteSpace(later) ||
               count<1 || count>5 || hours<12 || hours>120 || rest<1 || rest>14)
                throw new FormatException("Geçersiz iş tanımı: "+first);
        }
    }

    public enum Terms { Standard, Gift, Double }
    public enum Impression { Met, Asked, Hired, Delivered, Helped, Missed, Overpriced }
    [Serializable]
    public struct Trace
    {
        public long at;
        public Impression what;
        public Ware item;
        public int amount,payment;
    }

    // A sealed order keeps its own terms across morning editions, roster changes and loads.
    [Serializable]
    public struct Pledge
    {
        public Ware item;
        public int amount,payment,rest;
        public long accepted,due;
        public bool Open=>amount>0;
        public Trace Note(Impression what,long minute)=>new Trace{at=minute,what=what,item=item,amount=amount,payment=payment};
        public bool Valid(long now)=>PersonalWork.Product(item) && amount>=1 && amount<=5 && payment>=0 && payment<=10000 &&
            rest>=1 && rest<=14 && accepted>=0 && accepted<=now && now<=due && due>accepted &&
            due-accepted<=120*60 && due<=WorldEvents.MaxMinute;
    }

    [Serializable]
    public sealed class PersonalMemory
    {
        public int id,trust;
        public long kept,missed,refused,gifts,available;
        public Pledge order;
        public List<Trace> recent=new();
        public List<Trace> past=new();
        public bool Repeat=>(kept&1)!=0;
        public bool HasHistory=>past.Count!=0;
        public Trace Last=>HasHistory?past[past.Count-1]:default;
        public bool RecentlyAsked(long now)
        {
            for(int i=recent.Count-1;i>=0;i--)
                if(recent[i].what==Impression.Asked && now-recent[i].at<7*WorldEvents.Day)return true;
            return false;
        }
        public bool CanAsk(long now)=>!order.Open && now>=available;

        internal void Add(Trace note,bool important)
        {
            var entries=important?past:recent;
            if(entries.Count==(important?32:12))entries.RemoveAt(0);
            entries.Add(note);
        }
        internal long Wake(long now)
        {
            long deadline=order.Open?(now<order.due-120?order.due-120:order.due+1):long.MaxValue;
            return recent.Count==0?deadline:Math.Min(deadline,recent[0].at+7*WorldEvents.Day);
        }
        internal void Complete(Impression result,long at)
        {
            Add(order.Note(result,at),true);
            int change;
            if(result==Impression.Missed)
            {
                missed++;
                change=id==10 || id==23?-15:-12;
            }
            else if(result==Impression.Overpriced)
            {
                refused++;
                change=id==10?-10:-6;
            }
            else
            {
                kept++;
                if(result==Impression.Helped)gifts++;
                change=result==Impression.Helped?(id==9?15:11):id==10?9:6;
            }
            trust=Math.Max(-100,Math.Min(100,trust+change));
            available=at+(result==Impression.Overpriced?1:order.rest)*WorldEvents.Day;
            order=default;
        }
        internal void Advance(long now)
        {
            // Resolve at the same instant whether time advanced one minute or several years.
            if(order.Open && now>order.due)Complete(Impression.Missed,order.due+1);
            while(recent.Count>0 && recent[0].at<=now-7*WorldEvents.Day)recent.RemoveAt(0);
        }
        internal bool Valid(long now)
        {
            if(trust< -100 || trust>100 || kept<0 || kept>now+1 || gifts<0 || gifts>kept ||
                missed<0 || missed>now+1 || refused<0 || refused>now+1 || available<0 ||
                available>now+14*WorldEvents.Day || recent==null || recent.Count>12 || past==null || past.Count>32 ||
                (order.Open? !order.Valid(now) || order.accepted<available : order.amount!=0 || order.due!=0))return false;
            bool ValidList(List<Trace> list,bool major)
            {
                long prior=-1;
                foreach(var entry in list)
                {
                    if(entry.at<prior || entry.at>now || entry.at<0 ||
                       (uint)entry.what>(int)Impression.Overpriced || major!=(entry.what>=Impression.Delivered) ||
                       !major && entry.at<=now-7*WorldEvents.Day)return false;
                    if(entry.what>=Impression.Hired && (!PersonalWork.Product(entry.item) ||
                       entry.amount<1 || entry.amount>5 || entry.payment<0 || entry.payment>10000))return false;
                    prior=entry.at;
                }
                return true;
            }
            return ValidList(recent,false) && ValidList(past,true);
        }
    }

    // Independent of guild standing. No passive trust for meeting, browsing or advancing time.
    [Serializable]
    public sealed class PersonalWork
    {
        public PersonalMemory[] members;
        [NonSerialized] long next=long.MaxValue;
        [NonSerialized] int approaching,overdue;
        // One-shot prompts. A restored game only schedules future transitions.
        public bool PopReminder(out int id,out bool late)
        {
            late=overdue!=0;
            int mask=late?overdue:approaching;
            id=-1;
            if(mask==0)return false;
            for(int i=0;i<members.Length;i++)
                if((mask&(1<<i))!=0 && (id<0 || !late && members[i].order.due<members[id].order.due))id=i;
            if(late)overdue&=~(1<<id);
            else approaching&=~(1<<id);
            return true;
        }
        public PersonalMemory this[int id]=>members[id];
        internal static bool Product(Ware item)=>(uint)item<Catalog.All.Length &&
            Catalog.Get(item).Minutes>0 && !Parcel.IsOre(item);

        public static PersonalWork New()
        {
            var table=new PersonalWork{members=new PersonalMemory[Guilds.People]};
            for(int id=0;id<table.members.Length;id++)
                table.members[id]=new PersonalMemory{id=id};
            return table;
        }
        public void Restore(long now)
        {
            if(members==null || members.Length!=Guilds.People)throw new InvalidDataException("Kişi sayısı");
            approaching=overdue=0;
            next=long.MaxValue;
            var index=new PersonalMemory[Guilds.People];
            foreach(var p in members)
            {
                if(p==null || (uint)p.id>=index.Length || index[p.id]!=null || !p.Valid(now))
                    throw new InvalidDataException("Kişisel geçmiş");
                index[p.id]=p;
                next=Math.Min(next,p.Wake(now));
            }
            members=index;
        }
        internal void Advance(long minute)
        {
            if(minute<next)return;
            long boundary=next;
            next=long.MaxValue;
            foreach(var p in members)
            {
                if(p.order.Open)
                {
                    int bit=1<<p.id;
                    if(minute>p.order.due)
                    {
                        approaching&=~bit;
                        overdue|=bit;
                    }
                    else if(boundary<=p.order.due-120 && minute>=p.order.due-120)approaching|=bit;
                }
                p.Advance(minute);
                next=Math.Min(next,p.Wake(minute));
            }
        }
        public void Hear(int id,bool ask,long now)
        {
            var p=this[id];
            var what=ask?Impression.Asked:Impression.Met;
            for(int i=p.recent.Count-1;i>=0 && p.recent[i].at/1440==now/1440;i--)
                if(p.recent[i].what==what)return;
            p.Add(new Trace{what=what,at=now},false);
            next=Math.Min(next,p.Wake(now));
        }
        public Pledge Offer(Villager who,WorldEvents world)
        {
            var p=this[who.id];
            long now=world.Minute;
            if(!p.CanAsk(now))return default;
            var work=who.work;
            var item=p.Repeat?work.alternate:work.primary;
            int hours=work.hours;
            var city=CityCalendar.ForIssue(CityCalendar.IssueAt(now));
            if(((p.id==10 || p.id==23) && city.Story==MarketStory.QuayFight) ||
               (p.id==25 && world.News.Town.Bridge(25,world.Pass.Blocked)==StreetTopic.Missing))
                hours-=6;
            // Eren can vouch for the smith only once his news has actually arrived.
            if((p.id==8 && world.News.Town.SmithHeard) || (p.id==9 && world.News.Town.MinerHeard))
                hours+=6;
            if(p.trust<0)hours-=6;
            hours=Math.Max(12,hours);
            int price=CityCalendar.Price(now,item,false)*work.count;
            if(p.trust>=10)price+=price/10;
            if(now>WorldEvents.MaxMinute-hours*60)return default;
            return new Pledge{item=item,amount=work.count,payment=price,accepted=now,due=now+hours*60,rest=work.rest};
        }
        public bool Commit(Villager who,WorldEvents world,Terms terms)
        {
            var promise=Offer(who,world);
            if(!promise.Open || (uint)terms>(int)Terms.Double)return false;
            var p=this[who.id];
            if(terms==Terms.Gift)promise.payment=0;
            if(terms==Terms.Double)promise.payment*=2;
            p.order=promise;
            if(terms==Terms.Double)p.Complete(Impression.Overpriced,world.Minute);
            else p.Add(promise.Note(Impression.Hired,world.Minute),false);
            overdue&=~(1<<p.id);
            next=Math.Min(next,p.Wake(world.Minute));
            return true;
        }
        public bool Deliver(int id,WorldEvents world,Ledger shop,Wallet purse)
        {
            var p=this[id];
            var o=p.order;
            long now=world.Minute;
            if(!o.Open || !o.Valid(now) || !shop.Dispatch(o.item,o.amount,o.payment,purse))return false;
            approaching&=~(1<<id);
            p.Complete(o.payment==0?Impression.Helped:Impression.Delivered,now);
            return true;
        }
    }
}
