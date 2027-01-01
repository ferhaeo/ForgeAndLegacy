using System;
using System.Collections.Generic;
using static ForgeAndLegacy.Ware;

namespace ForgeAndLegacy
{
    [Serializable]
    public sealed class Ledger
    {
        public const int Limit=999;
        public int[] stock=new int[Catalog.All.Length], shelf=new int[Catalog.All.Length];
        public Lots oreStock=new(),oreShelf=new();
        public Refinery mill=new();
        public int pinned=-1;
        public long marketDay;
        public int fulfilled;
        public static Ware Request(long day,int slot)
        {
            if(day<1 || slot<0 || slot>2)throw new ArgumentOutOfRangeException();
            // One accessible order, one armour commission, one premium weapon each day.
            int index=(int)((day-1)%7);
            return slot switch {
                0=>new[]{Round,Chisel,Hammer,Pick,Kite,Spear,Dagger}[index],
                1=>new[]{Helmet,Gloves,Greaves,Shield,Mail,Breastplate,Axe}[index],
                _=>new[]{LongSword,WarHammer,ShortSword,GreatSword,Sabre,Blade,Steel}[index]
            };
        }
        public int Demand(Ware id,long day)
        {
            for(int i=0;i<3;i++)
                if(Request(day,i)==id && (marketDay!=day || (fulfilled&(1<<i))==0))return i;
            return -1;
        }
        public bool Delivered(long day,int slot)=>marketDay==day && (fulfilled&(1<<slot))!=0;
        public static int Quote(Ware id)=>Catalog.Get(id).Value*5/4;
        public bool Deliver(Ware id,long day,Wallet purse)=>DeliverAt(id,day,purse,Quote(id));
        public bool DeliverNow(Ware id,WorldClock clock,Wallet purse)=>DeliverAt(id,clock.Day,purse,CityCalendar.Price(clock.Events.Minute,id,true));
        bool DeliverAt(Ware id,long day,Wallet purse,int price)
        {
            int slot=Demand(id,day);
            if(slot<0 || day<marketDay || !TransferSale(id,price,purse))return false;
            if(day>marketDay){marketDay=day;fulfilled=0;}
            fulfilled|=1<<slot;
            return true;
        }
        public long expenses, receipts, made, sold;
        public int Count(Ware id)=>stock[(int)id];
        public int Offered(Ware id)=>shelf[(int)id];
        public bool Valid()
        {
            if(stock==null || shelf==null || stock.Length!=Catalog.All.Length || shelf.Length!=stock.Length ||
                marketDay<0 || fulfilled<0 || fulfilled>7 || pinned < -1 || pinned>=stock.Length || expenses<0 || receipts<0 || made<0 || sold<0)return false;
            for(int i=0;i<stock.Length;i++)
                if(stock[i]<0 || stock[i]>Limit || shelf[i]<0 || shelf[i]>Limit-stock[i] ||
                   (shelf[i]>0 && Catalog.All[i].Supplied))return false;
            return oreStock?.Matches(Count)==true && oreShelf?.Matches(Offered)==true && mill?.Valid()==true;
        }
        public bool Room(Ware id,int n=1)=>n>0 && n<=Limit-Count(id)-Offered(id);
        public bool Buy(Ware id,int n,Wallet purse)
        {
            var item=Catalog.Get(id);
            if(!item.Supplied || !Room(id,n))return false;
            long cost=item.Value*n;
            if(expenses>long.MaxValue-cost || !purse.TrySpend(cost))return false;
            stock[(int)id]+=n; expenses+=cost;
            return true;
        }
        public bool Move(Ware id,bool display)
        {
            if(Catalog.Get(id).Supplied || (display?Count(id):Offered(id))==0)return false;
            if(Parcel.IsOre(id))
            {
                var src=display?oreStock:oreShelf;
                var dst=display?oreShelf:oreStock;
                dst.items.Add(src.Pop(id));
            }
            int amount=display?1:-1;
            stock[(int)id]-=amount;shelf[(int)id]+=amount;
            return true;
        }
        public bool Sell(Ware id,Wallet purse)=>TransferSale(id,Catalog.Get(id).Value,purse);
        public bool SellNow(Ware id,WorldClock clock,Wallet purse)=>TransferSale(id,CityCalendar.Price(clock.Events.Minute,id,false),purse);
        // Personal commissions leave the workshop directly from storage. A display item
        // cannot also pay out for a promise, and a partial consignment never leaves.
        internal bool Dispatch(Ware item,int amount,int price,Wallet purse)
        {
            if(!PersonalWork.Product(item) || amount<1 || amount>Count(item) || price<0 ||
               receipts>long.MaxValue-price || purse.Balance>long.MaxValue-price ||
               price>0 && sold>long.MaxValue-amount)return false;
            stock[(int)item]-=amount;
            if(price>0){receipts+=price;sold+=amount;purse.Credit(price);}
            return true;
        }
        bool TransferSale(Ware id,int price,Wallet purse)
        {
            if(Offered(id)<=0 || Catalog.Get(id).Supplied)return false;
            if(receipts>long.MaxValue-price || purse.Balance>long.MaxValue-price || sold==long.MaxValue)return false;
            if(Parcel.IsOre(id))oreShelf.Pop(id);
            shelf[(int)id]--; receipts+=price; sold++; purse.Credit(price);
            return true;
        }
        public bool Ready(Ware id)
        {
            var item=Catalog.Get(id);
            if(item.Inputs.Length==0 || !Room(id) || made==long.MaxValue)return false;
            var ore=item.Inputs[0].Id;
            if(Parcel.IsOre(ore))
            {
                var parcel=oreStock.Peek(ore);
                if(!parcel.Valid || mill.Output(parcel)>1 && !Room(id,2))return false;
            }
            foreach(var need in item.Inputs)if(Count(need.Id)<need.Units)return false;
            return true;
        }
        public bool Make(Ware id)
        {
            if(!Ready(id))return false;
            foreach(var need in Catalog.Get(id).Inputs)stock[(int)need.Id]-=need.Units;
            var ore=Catalog.Get(id).Inputs[0].Id;
            stock[(int)id]+=Parcel.IsOre(ore)?mill.Process(oreStock.Pop(ore)):1;
            made++;
            return true;
        }
        // Expand one more unit. Consume each available component at most once
        // even if several intermediate recipes share it. Never touch the shelf.
        public int[] Shortages(Ware id,List<Ware> steps=null,OreBag incoming=null)
        {
            steps?.Clear();
            int[] remaining=(int[])stock.Clone(), missing=new int[stock.Length];
            int[] pool=(int[])mill.residue.Clone(),usedLots=new int[4];
            // Preview a deposit without moving items or losing assay order.
            if(incoming!=null)
                foreach(var raw in Cargo)remaining[(int)raw]+=incoming.Amount(raw);
            void Plan(Ware part,int quantity)
            {
                int use=Math.Min(remaining[(int)part],quantity);
                remaining[(int)part]-=use; quantity-=use;
                if(quantity==0)return;
                var inputs=Catalog.Get(part).Inputs;
                if(inputs.Length>0 && Parcel.IsOre(inputs[0].Id) && inputs[0].Id!=Diamond)
                {
                    var ore=inputs[0].Id;
                    int k=ore-Copper;
                    pool[k]-=quantity*OreBag.IngotGrams;
                    while(pool[k]<0)
                    {
                        int index=usedLots[k]++;
                        var lot=oreStock.Peek(ore,index);
                        if(!lot.Valid && incoming!=null)
                            lot=incoming.Cargo.Peek(ore,index-Count(ore));
                        pool[k]+=(lot.Valid?lot:new Parcel(ore,Parcel.Legacy)).Yield();
                        Plan(ore,1);Plan(Coal,1);steps?.Add(part);
                    }
                    return;
                }
                if(inputs.Length==0)missing[(int)part]+=quantity;
                foreach(var n in inputs)Plan(n.Id,n.Units*quantity);
                if(inputs.Length>0 && steps!=null)
                    for(int i=0;i<quantity;i++)steps.Add(part);
            }
            if(id>=CopperBar && id<=GoldBar)
            {
                // Request one additional bar, even if a prior casting is in stock.
                remaining[(int)id]=0;
                Plan(id,1);
                return missing;
            }
            foreach(var input in Catalog.Get(id).Inputs)Plan(input.Id,input.Units);
            if(Catalog.Get(id).Inputs.Length>0)steps?.Add(id);
            return missing;
        }
        public int BasketCost(int[] missing)
        {
            int cost=0;
            foreach(var item in Catalog.All)
                if(item.Supplied)cost+=item.Value*missing[(int)item.Id];
            return cost;
        }
        public bool SupplyPlan(Ware id,Wallet purse)
        {
            var missing=Shortages(id);
            int cost=BasketCost(missing);
            if(cost==0 || expenses>long.MaxValue-cost)return false;
            foreach(var item in Catalog.All)
                if(item.Supplied && missing[(int)item.Id]>0 && !Room(item.Id,missing[(int)item.Id]))return false;
            if(!purse.TrySpend(cost))return false;
            foreach(var item in Catalog.All)if(item.Supplied)stock[(int)item.Id]+=missing[(int)item.Id];
            expenses+=cost;
            return true;
        }
        public static readonly Ware[] Cargo={Iron,Copper,Silver,Gold,Diamond,IronBar};
        public bool Unload(OreBag bag)
        {
            bool any=false;
            foreach(var id in Cargo)
            {
                int n=bag.Amount(id);
                if(n>0 && !Room(id,n))return false;
                any|=n>0;
            }
            if(!any)return false;
            foreach(var id in Cargo)stock[(int)id]+=bag.Amount(id);
            oreStock.items.AddRange(bag.Cargo.items);
            bag.Restore(0,0,0,bag.Workpiece);
            return true;
        }
        public bool WithdrawOre(Ware id,OreBag bag)
        {
            if(!Parcel.IsOre(id) || Count(id)==0 || !bag.Pack(oreStock.Peek(id)))return false;
            oreStock.Pop(id);
            stock[(int)id]--;
            return true;
        }
        public bool WithdrawBar(OreBag bag)
        {
            if(Count(IronBar)==0 || !bag.TryAddIngot())return false;
            stock[(int)IronBar]--;
            return true;
        }
    }
}
