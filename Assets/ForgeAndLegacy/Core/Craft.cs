using System;

namespace ForgeAndLegacy
{
    public enum Stage { Empty, Heating, Tongs, Anvil, Cold, Shaped, Quenched, Finished }

    [Serializable]
    public sealed class Craft
    {
        public Stage stage;
        public float heat, beat;
        public int strikes, good, sold;
        public int Quality => good >= 4 ? 2 : good >= 2 ? 1 : 0;
        public int Price => 45 + Quality * 30;
        public float Needle => 1f - Math.Abs(beat - 1f);

        public bool Heat(OreBag bag)
        {
            if(stage != Stage.Cold && (stage != Stage.Empty || !bag.Reserve())) return false;
            stage=Stage.Heating; heat=0;
            return true;
        }
        public void Tick(float dt)
        {
            if(dt<0 || float.IsInfinity(dt) || float.IsNaN(dt)) throw new ArgumentException();
            if(stage==Stage.Heating) heat=Math.Min(1,heat+dt/3);
            if(stage==Stage.Tongs || stage==Stage.Anvil)
            {
                heat=Math.Max(0,heat-dt/35);
                if(heat<=0) stage=Stage.Cold;
            }
            if(stage==Stage.Anvil) beat=(beat+dt*1.4f)%2;
        }
        public bool Lift()
        {
            if(stage!=Stage.Heating || heat<1) return false;
            stage=Stage.Tongs; return true;
        }
        public bool Place()
        {
            if(stage!=Stage.Tongs) return false;
            stage=Stage.Anvil; beat=0; return true;
        }
        public bool Strike()
        {
            if(stage!=Stage.Anvil) return false;
            if(Math.Abs(Needle-.5f)<=.16f) good++;
            if(++strikes==5) stage=Stage.Shaped;
            return true;
        }
        public bool Quench()
        {
            if(stage!=Stage.Shaped) return false;
            stage=Stage.Quenched; heat=0; return true;
        }
        public bool Sharpen()
        {
            if(stage!=Stage.Quenched) return false;
            stage=Stage.Finished; return true;
        }
        public int Sell(OreBag bag, Wallet purse)
        {
            if(stage!=Stage.Finished || !bag.Workpiece) return 0;
            int amount=Price;
            purse.Credit(amount);
            bag.Release(); sold++;
            stage=Stage.Empty; heat=beat=0; good=strikes=0;
            return amount;
        }
    }
}
