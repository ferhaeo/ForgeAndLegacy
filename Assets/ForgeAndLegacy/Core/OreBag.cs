using System;

namespace ForgeAndLegacy
{
    public sealed class OreBag
    {
        public const int PieceGrams = 3000;
        public int Capacity { get; }
        public int Count { get; private set; }
        public const int IngotGrams = 2000;
        public int Ingots { get; private set; }
        public int Copper { get; private set; }
        public int Silver { get; private set; }
        public int Gold { get; private set; }
        public int Diamond { get; private set; }
        public int Amount(Ware id)=>id switch {
            Ware.Iron=>Count, Ware.Copper=>Copper, Ware.Silver=>Silver, Ware.Gold=>Gold,
            Ware.Diamond=>Diamond, Ware.IronBar=>Ingots, _=>0
        };
        public bool TakeMineral(Ware id)
        {
            if(Capacity-Weight<PieceGrams)return false;
            switch(id)
            {
                case Ware.Copper:return TakeCopper();
                case Ware.Silver:Silver++;return true;
                case Ware.Gold:Gold++;return true;
                case Ware.Diamond:Diamond++;return true;
                default:return false;
            }
        }
        public bool Workpiece { get; private set; }
        public int Weight => (Count + Copper + Silver + Gold + Diamond) * PieceGrams + (Ingots + (Workpiece ? 1 : 0)) * IngotGrams;
        public bool TakeCopper() { if (Capacity-Weight<PieceGrams) return false; Copper++; return true; }
        public bool SellCopper() { if (Copper==0) return false; Copper--; return true; }
        public bool Reserve() { if (Workpiece || !TryDropIngot()) return false; Workpiece=true; return true; }
        public void Release() => Workpiece=false;
        public void Restore(int ore,int bars,int copper,bool piece,int silver=0,int gold=0,int diamond=0)
        {
            if (ore<0 || bars<0 || copper<0 || silver<0 || gold<0 || diamond<0 || (ore+(long)copper+silver+gold+diamond)*PieceGrams + (bars+(piece?1L:0L))*IngotGrams>Capacity)
                throw new ArgumentException("Invalid inventory");
            Count=ore; Ingots=bars; Copper=copper; Workpiece=piece; Silver=silver; Gold=gold; Diamond=diamond;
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
        public float SpeedFactor => 1f - .4f * Weight / Capacity;

        public OreBag(int capacity = 12000)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            Capacity = capacity;
        }

        public bool TryTake()
        {
            if (Capacity - Weight < PieceGrams) return false;
            Count++;
            return true;
        }

        public bool TryDrop()
        {
            if (Count == 0) return false;
            Count--;
            return true;
        }
    }
}
