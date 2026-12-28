using System;

namespace ForgeAndLegacy
{
    public enum HeatState { Idle, Smelting, Ready }

    public sealed class Furnace
    {
        public const double Seconds = 6;
        public HeatState State { get; private set; }
        public double Remaining { get; private set; }

        public int Fine {get;private set;}
        public int Air {get;private set;}
        public int Temperature=>State==HeatState.Idle?20:(int)(780+810*(1-Remaining/Seconds)+Air*16);
        public bool Pump()
        {
            if(State!=HeatState.Smelting || Air>=5)return false;
            Air++;
            Advance(.38);
            return true;
        }
        public bool Cancel(OreBag bag)
        {
            if(State!=HeatState.Smelting || !bag.Pack(new Parcel(Ware.Iron,Fine)))return false;
            Restore(HeatState.Idle,0);return true;
        }
        public void Restore(HeatState state, double remaining,int fine=Parcel.Legacy,int air=0)
        {
            if(!Enum.IsDefined(typeof(HeatState),state) || double.IsNaN(remaining) || remaining<0 || remaining>Seconds ||
               (state==HeatState.Smelting)!=(remaining>0)) throw new ArgumentException();
            if(air<0 || air>5 || state!=HeatState.Idle && (fine<=0 || fine>3000))throw new ArgumentException();
            Fine=state==HeatState.Idle?0:fine;Air=state==HeatState.Idle?0:air;
            State=state; Remaining=remaining;
        }

        public bool Start(OreBag bag)
        {
            if (State != HeatState.Idle || bag.Count==0) return false;
            Fine=bag.Cargo.Pop(Ware.Iron).grams;Air=0;
            Remaining = Seconds;
            State = HeatState.Smelting;
            return true;
        }

        public void Advance(double seconds)
        {
            if (seconds < 0 || double.IsNaN(seconds) || double.IsInfinity(seconds))
                throw new ArgumentOutOfRangeException(nameof(seconds));
            if (State != HeatState.Smelting) return;
            Remaining = Math.Max(0, Remaining - seconds);
            if (Remaining == 0) State = HeatState.Ready;
        }

        public bool Collect(OreBag bag,Refinery mill=null)
        {
            if(State!=HeatState.Ready)return false;
            mill ??= new Refinery();
            var lot=new Parcel(Ware.Iron,Fine);
            int count=mill.Output(lot,Air);
            if(bag.Capacity-bag.Weight<count*OreBag.IngotGrams)return false;
            mill.Process(lot,Air);
            for(int n=0;n<count;n++)bag.TryAddIngot();
            Restore(HeatState.Idle,0);
            return true;
        }
    }
}
