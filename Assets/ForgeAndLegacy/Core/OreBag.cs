using System;

namespace ForgeAndLegacy
{
    public sealed class OreBag
    {
        public const int PieceGrams = 3000;
        readonly int normalCapacity;
        public bool Expanded { get; set; }
        public int Capacity => Expanded?240000:normalCapacity;
        public int Count => Cargo.Count(Ware.Iron);
        public const int IngotGrams = 2000;
        public int Ingots { get; private set; }
        public int Copper => Cargo.Count(Ware.Copper);
        public int Silver => Cargo.Count(Ware.Silver);
        public int Gold => Cargo.Count(Ware.Gold);
        public int Diamond => Cargo.Count(Ware.Diamond);
        public int Amount(Ware id)=>id switch {
            Ware.Iron=>Count, Ware.Copper=>Copper, Ware.Silver=>Silver, Ware.Gold=>Gold,
            Ware.Diamond=>Diamond, Ware.IronBar=>Ingots, _=>0
        };
        public Lots Cargo {get; private set;}=new();
        public bool Pack(Parcel p)
        {
            if(!p.Valid || Capacity-Weight<PieceGrams)return false;
            Cargo.items.Add(p);return true;
        }
        public bool TakeMineral(Ware id)=>id!=Ware.Iron && Pack(new Parcel(id,Parcel.Legacy));
        public bool Workpiece { get; private set; }
        public int Weight => Cargo.items.Count * PieceGrams + (Ingots + (Workpiece ? 1 : 0)) * IngotGrams;
        public bool TakeCopper() => TakeMineral(Ware.Copper);
        public bool SellCopper() { if (Copper==0) return false; Cargo.Pop(Ware.Copper); return true; }
        public bool Reserve() { if (Workpiece || !TryDropIngot()) return false; Workpiece=true; return true; }
        public void Release() => Workpiece=false;
        public void Restore(int ore,int bars,int copper,bool piece,int silver=0,int gold=0,int diamond=0)
        {
            if (ore<0 || bars<0 || copper<0 || silver<0 || gold<0 || diamond<0 || (ore+(long)copper+silver+gold+diamond)*PieceGrams + (bars+(piece?1L:0L))*IngotGrams>Capacity)
                throw new ArgumentException("Invalid inventory");
            Ingots=bars; Workpiece=piece;
            Cargo=Lots.Import(id=>id switch {
                Ware.Iron=>ore, Ware.Copper=>copper, Ware.Silver=>silver, Ware.Gold=>gold, _=>diamond });
        }
        public void RestoreLots(Lots lots)
        {
            if(lots==null || !lots.Matches(Amount))throw new ArgumentException();
            Cargo=lots;
        }

        public bool TryAddIngot()
        {
            if (Capacity - Weight < IngotGrams) return false;
            Ingots++;
            return true;
        }

        public bool TryDropIngot()
        {
            if (Ingots == 0) return false;
            Ingots--;
            return true;
        }
        public float SpeedFactor => Expanded?1f:1f - .4f * Weight / Capacity;

        public OreBag(int capacity = 12000)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            normalCapacity = capacity;
        }

        public bool TryTake()=>Pack(new Parcel(Ware.Iron,Parcel.Legacy));
        public bool TryDrop()
        {
            if(Count==0)return false;
            Cargo.Pop(Ware.Iron);return true;
        }
    }
}
