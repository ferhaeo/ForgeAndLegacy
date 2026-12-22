using System;
using System.IO;
using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        [Serializable]
        class Snapshot
        {
            public int version;
            public Vector3 position;
            public float yaw,pitch,energy;
            public bool iso;
            public int ore,bars,copper;
            public double elapsed,remaining;
            public long money;
            public Vector3[] rocks,ingots;
            public Craft craft;
            public HeatState state;
            public int[] hits;
            public double[] returns;
        }
        public bool Testing;
        static string Slot(string name)
        {
            if(name!="auto" && name!="quick" && name!="slot1" && name!="slot2" && name!="slot3" && name!="test")
                throw new ArgumentException();
            return name=="test" ? Path.GetFullPath("Logs/TestRun.json") :
                Path.Combine(Application.persistentDataPath,"Cadia",name+".json");
        }
        public bool Save(string name)
        {
            try
            {
                var bag=Ores.Bag;
                var record=new Snapshot {
                    version=1,position=Position,yaw=yaw,pitch=pitch,energy=energy,iso=Isometric,
                    ore=bag.Count,bars=bag.Ingots,copper=bag.Copper,elapsed=hud.Clock.Elapsed,
                    remaining=Ores.Forge.Remaining,state=Ores.Forge.State,money=hud.Purse.Balance,
                    rocks=Ores.Ground(false),ingots=Ores.Ground(true),craft=Journey,hits=hits,returns=returns
                };
                string file=Slot(name);
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllText(file+".tmp",JsonUtility.ToJson(record,true));
                if(File.Exists(file)) File.Replace(file+".tmp",file,file+".bak");
                else File.Move(file+".tmp",file);
                if(name!="auto") Tell("Kaydedildi");
                return true;
            }
            catch(Exception e) { Debug.LogWarning(e.Message); Tell("Kayıt yazılamadı"); return false; }
        }
        static Snapshot Read(string file)
        {
            var r=JsonUtility.FromJson<Snapshot>(File.ReadAllText(file));
            if(r==null || r.version!=1 || r.craft==null || r.hits==null || r.hits.Length!=6 ||
                r.returns==null || r.returns.Length!=6 || r.rocks==null || r.ingots==null ||
                !Enum.IsDefined(typeof(Stage),r.craft.stage) || r.money<0 || r.craft.strikes<0 ||
                r.craft.strikes>5 || r.craft.good<0 || r.craft.good>r.craft.strikes ||
                !(r.energy>=0 && r.energy<=100) || !(Mathf.Abs(r.pitch)<=80) || !float.IsFinite(r.yaw))
                throw new InvalidDataException();
            var p=r.position;
            if(!(p.x>=79 && p.x<=121 && p.z>=-4 && p.z<=44 && p.y>=-1 && p.y<8 && !r.iso) &&
               !(Mathf.Abs(p.x)<5 && Mathf.Abs(p.z)<4 && Mathf.Abs(p.y)<2)) throw new InvalidDataException();
            for(int i=0;i<6;i++) if(r.hits[i]<0 || r.hits[i]>3) throw new InvalidDataException();
            new OreBag().Restore(r.ore,r.bars,r.copper,r.craft.stage!=Stage.Empty);
            new Furnace().Restore(r.state,r.remaining);
            new WorldClock().Restore(r.elapsed);
            return r;
        }
        public bool Load(string name)
        {
            Snapshot r;
            bool backup=false;
            try { r=Read(Slot(name)); }
            catch
            {
                try { r=Read(Slot(name)+".bak"); backup=true; }
                catch { Tell("Geçerli kayıt bulunamadı"); return false; }
            }
            Journey=r.craft;
            hits=r.hits; returns=r.returns; energy=r.energy;
            hud.Clock.Restore(r.elapsed); hud.Purse.Restore(r.money);
            Ores.Bag.Restore(r.ore,r.bars,r.copper,Journey.stage!=Stage.Empty);
            Ores.Forge.Restore(r.state,r.remaining);
            Ores.RestoreGround(r.rocks,r.ingots);
            RefreshVeins(); intro=false; SetMenu(false); contact=false; swing=autoTime=0;
            Warp(r.position,r.yaw,r.pitch); SetMode(r.iso);
            UpdateTools();
            Tell(backup?"Yedek kayıt yüklendi":"Kayıt yüklendi");
            return true;
        }
        string Summary(string slot)
        {
            if(!File.Exists(Slot(slot))) return "Boş";
            try
            {
                var r=Read(Slot(slot));
                return $"Gün {1+(long)(r.elapsed/2880)}   •   {r.money} Ag   •   {r.craft.sold} satış";
            }
            catch { return "Hasarlı • yedeği dene"; }
        }
    }
}
