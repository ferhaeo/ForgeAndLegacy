using System;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    // One parcel always weighs 3 kg. Store assayed content in grams, not
    // percentages, so splitting a blend cannot create metal by rounding.
    [Serializable]
    public struct Parcel
    {
        public Ware ore;
        public int grams;
        public Parcel(Ware id,int fine) { ore=id; grams=fine; }
        public bool Valid => IsOre(ore) && grams>0 && grams<=OreBag.PieceGrams;
        public static bool IsOre(Ware id)=>id>=Ware.Copper && id<=Ware.Diamond;
        public const int Legacy=2160;
        public int Percent=>(grams+15)/30;
        public Ware Product=>ore==Ware.Diamond?Ware.Gemstone:Ware.CopperBar+(ore-Ware.Copper);
        public int Yield(int boost=0)=>ore==Ware.Diamond?grams*85/100:grams*(94+boost)/100;
    }

    [Serializable]
    public sealed class Lots
    {
        public List<Parcel> items=new();
        public int Count(Ware id)
        {
            int n=0;
            foreach(var p in items)if(p.ore==id)n++;
            return n;
        }
        public Parcel Peek(Ware id,int skip=0)
        {
            foreach(var p in items)if(p.ore==id && skip--==0)return p;
            return default;
        }
        public Parcel Pop(Ware id)
        {
            for(int i=0;i<items.Count;i++)
                if(items[i].ore==id){var p=items[i];items.RemoveAt(i);return p;}
            throw new InvalidOperationException("Missing ore parcel");
        }
        public void Prioritize(int index)
        {
            var p=items[index];items.RemoveAt(index);items.Insert(0,p);
        }
        public bool Blend(Ware id)
        {
            if(!Parcel.IsOre(id) || id==Ware.Diamond || Count(id)<2)return false;
            int total=0,n=0;
            foreach(var p in items)if(p.ore==id){total+=p.grams;n++;}
            for(int i=0;i<items.Count;i++)
                if(items[i].ore==id)
                {
                    int fine=total/n;
                    items[i]=new Parcel(id,fine);total-=fine;n--;
                }
            return true;
        }
        public bool Valid(int capacity)
        {
            if(items==null || items.Count>capacity)return false;
            foreach(var p in items)if(!p.Valid)return false;
            return true;
        }
        public bool Matches(Func<Ware,int> amount)
        {
            if(!Valid(5*Ledger.Limit))return false;
            for(Ware id=Ware.Copper;id<=Ware.Diamond;id++)
                if(Count(id)!=amount(id))return false;
            return true;
        }
        public static Lots Import(Func<Ware,int> amount)
        {
            var lots=new Lots();
            for(Ware id=Ware.Copper;id<=Ware.Diamond;id++)
                for(int n=amount(id);n>0;n--)lots.items.Add(new Parcel(id,Parcel.Legacy));
            return lots;
        }
    }

    [Serializable]
    public sealed class Mining
    {
        public const int ChestSlots=12, CartSlots=20;
        public Lots brook=new(), ridge=new(), deep=new(), cart=new();
        public Lots Chest(int number)=>number switch {0=>brook,1=>ridge,2=>deep,_=>null};
        public int active;
        public int[] durability={36,18};
        public int Life=>durability[active];
        public int Capacity=>active==0?36:18;
        public bool Wear()
        {
            if(Life<=0)return false;
            durability[active]--;
            return true;
        }
        public int RepairPrice=>(Capacity-Life+2)/3;
        public bool Repair(Wallet purse)
        {
            if(Life==Capacity)return false;
            // A hand-sharpened emergency edge is always available in the shop.
            if(Life==0 && purse.Balance<RepairPrice)durability[active]=6;
            else if(purse.TrySpend(RepairPrice))durability[active]=Capacity;
            else return false;
            return true;
        }
        public bool Valid()=>active>=0 && active<2 && durability?.Length==2 &&
            durability[0]>=0 && durability[0]<=36 && durability[1]>=0 && durability[1]<=18 &&
            brook?.Valid(ChestSlots)==true && ridge?.Valid(ChestSlots)==true &&
            deep?.Valid(ChestSlots)==true && cart?.Valid(CartSlots)==true;
    }

    [Serializable]
    public sealed class Refinery
    {
        // Metal is cast in 2 kg bars. Residues never cross mineral boundaries.
        public int[] residue=new int[4];
        public long slag,loss,cutGrams;
        public int starterFuel=3;
        public int Remainder(Ware ore)=>ore==Ware.Diamond?0:residue[ore-Ware.Copper];
        public int Output(Parcel p,int boost=0)=>p.ore==Ware.Diamond?1:(Remainder(p.ore)+p.Yield(boost))/OreBag.IngotGrams;
        public int Process(Parcel p,int boost=0)
        {
            if(!p.Valid || boost<0 || boost>5)throw new ArgumentException();
            int bars=Output(p,boost);
            slag+=OreBag.PieceGrams-p.grams;
            loss+=p.grams-p.Yield(boost);
            if(p.ore==Ware.Diamond)cutGrams+=p.Yield(boost);
            else residue[p.ore-Ware.Copper]+=p.Yield(boost)-bars*OreBag.IngotGrams;
            return bars;
        }
        public bool Valid()=>residue?.Length==4 && Array.TrueForAll(residue,n=>n>=0 && n<OreBag.IngotGrams) &&
            starterFuel>=0 && starterFuel<=3 && slag>=0 && loss>=0 && cutGrams>=0;
    }
}
