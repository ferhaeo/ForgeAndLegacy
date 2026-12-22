using System;

namespace ForgeAndLegacy
{
    public enum HeatState { Idle, Smelting, Ready }

    public sealed class Furnace
    {
        public const double Seconds = 6;
        public HeatState State { get; private set; }
        public double Remaining { get; private set; }

        public void Restore(HeatState state, double remaining)
        {
            if(!Enum.IsDefined(typeof(HeatState),state) || double.IsNaN(remaining) || remaining<0 || remaining>Seconds ||
               (state==HeatState.Smelting)!=(remaining>0)) throw new ArgumentException();
            State=state; Remaining=remaining;
        }

        public bool Start(OreBag bag)
        {
            if (State != HeatState.Idle || !bag.TryDrop()) return false;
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

        public bool Collect(OreBag bag)
        {
            if (State != HeatState.Ready || !bag.TryAddIngot()) return false;
            State = HeatState.Idle;
            return true;
        }
    }
}
