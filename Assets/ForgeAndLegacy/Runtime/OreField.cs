using UnityEngine;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed class OreField
    {
        readonly List<GameObject> pieces = new List<GameObject>();
        readonly Dictionary<GameObject,int> assays=new();
        public OreBag Bag { get; } = new OreBag();
        public int GroundCount => pieces.FindAll(p => p.activeSelf).Count;
        readonly WorkshopArt art;
        readonly HashSet<GameObject> bars = new HashSet<GameObject>();
        public Furnace Forge { get; } = new Furnace();

        public Vector3[] Ground(bool bar)
        {
            var list = new List<Vector3>();
            foreach(var p in pieces) if(p.activeSelf && bars.Contains(p)==bar) list.Add(p.transform.position);
            return list.ToArray();
        }
        public int[] GroundGrades()
        {
            var grades=new List<int>();
            foreach(var p in pieces)if(p.activeSelf && !bars.Contains(p))grades.Add(Grade(p));
            return grades.ToArray();
        }
        int Grade(GameObject o)=>assays.TryGetValue(o,out int fine)?fine:Parcel.Legacy;
        public void RestoreGround(Vector3[] rocks,Vector3[] ingots,int[] grades=null)
        {
            foreach(var o in pieces) { o.SetActive(false); Object.Destroy(o); }
            pieces.Clear(); bars.Clear(); assays.Clear();
            for(int i=0;i<rocks.Length;i++)
            {
                var ore=art.Ore(rocks[i]);pieces.Add(ore);
                if(grades!=null)assays[ore]=grades[i];
            }
            foreach(var pos in ingots)
            {
                var o=art.Ingot(pos,false); pieces.Add(o); bars.Add(o);
            }
            art.ShowHeat(Forge.State);
            until=0;
        }
        public bool Unload(Ledger ledger)=>ledger.Unload(Bag);
        public bool MineIron()=>Bag.TryTake();
        public bool AtForge(Vector3 feet) =>
            Mathf.Abs(feet.x) <= 1.35f && feet.z >= .65f && feet.z <= 1.95f;

        public void Tick(double seconds)
        {
            var before = Forge.State;
            Forge.Advance(seconds);
            if (before != Forge.State) art.ShowHeat(Forge.State);
        }

        public bool UseForge(Vector3 feet,Ledger book)
        {
            if (!AtForge(feet)) return Notify("Ocağın önüne yaklaş",false);
            if (Forge.State == HeatState.Smelting) return Notify("Eritme sürüyor",false);
            if (Forge.State == HeatState.Ready)
            {
                int before=Bag.Ingots;
                if (!Forge.Collect(Bag,book.mill)) return Notify("Külçeler için yer aç",false);
                art.ShowHeat(Forge.State);
                return Notify($"+{Bag.Ingots-before} külçe   •   Kalanda {book.mill.Remainder(Ware.Iron)} g demir",true);
            }
            if(book.mill.starterFuel==0 && book.Count(Ware.Coal)==0)return Notify("B   Tüccardan kömür al",false);
            if(!Forge.Start(Bag)) return Notify("1 demir cevheri gerekiyor",false);
            if(book.mill.starterFuel>0)book.mill.starterFuel--;
            else book.stock[(int)Ware.Coal]--;
            art.ShowHeat(Forge.State);
            return Notify("1 demir ve 1 kömür yüklendi",true);
        }
        public bool Cancel()
        {
            if(!Forge.Cancel(Bag))return Notify("Çantada 3 kg yer aç",false);
            art.ShowHeat(Forge.State);
            return Notify("Cevher geri alındı • Kömür yandı",true);
        }
        string message;
        float until;

        public OreField(WorkshopArt art)
        {
            this.art = art;
            for (int i=-2; i<=2; i++)
                pieces.Add(art.Ore(new Vector3(i*.53f,.03f,-1.06f-.052f*i*i)));
        }

        public bool FirstStock(Vector3 feet,out Vector3 point,out bool bar)
        {
            point=default;
            bar=false;
            float closest=float.PositiveInfinity;
            foreach(var item in pieces)
            {
                if(!item.activeSelf)continue;
                float d=(item.transform.position-feet).sqrMagnitude;
                if(d>=closest)continue;
                closest=d;
                point=item.transform.position;
                bar=bars.Contains(item);
            }
            return closest<float.PositiveInfinity;
        }

        GameObject Nearby(Vector3 feet)
        {
            GameObject best = null;
            float range = 1.85f;
            foreach (var o in pieces)
            {
                if (!o.activeSelf) continue;
                var d = o.transform.position - feet;
                float distance = d.magnitude;
                if (distance > range || Physics.Linecast(feet+Vector3.up*.6f,o.transform.position+Vector3.up*.16f)) continue;
                best = o;
                range = distance;
            }
            return best;
        }

        bool Notify(string text, bool ok)
        {
            message = text;
            until = Time.unscaledTime + 2;
            return ok;
        }

        public bool Take(Vector3 feet)
        {
            var ore = Nearby(feet);
            if (!ore) return Notify("Cevhere yaklaş",false);
            if (bars.Contains(ore))
            {
                if (!Bag.TryAddIngot()) return Notify("Külçe için 2 kg yer aç",false);
                bars.Remove(ore);
                pieces.Remove(ore);
                ore.SetActive(false);
                Object.Destroy(ore);
                return Notify("Külçe alındı   +2 kg",true);
            }
            if (!Bag.Pack(new Parcel(Ware.Iron,Grade(ore)))) return Notify("Çanta dolu • Cevher yerde",false);
            ore.SetActive(false);
            pieces.Remove(ore);assays.Remove(ore);Object.Destroy(ore);
            return Notify("Demir cevheri toplandı   +3 kg",true);
        }

        public bool Drop(Vector3 feet, Vector3 forward, bool ingot = false)
        {
            if (ingot ? Bag.Ingots == 0 : Bag.Count == 0)
                return Notify(ingot ? "Külçe yok" : "Cevher yok",false);
            for (int i=0;i<12;i++)
            {
                float angle = (i%2==0 ? 1 : -1)*((i+1)/2)*30;
                Vector3 dir = Quaternion.Euler(0,angle,0)*forward;
                Vector3 point = feet + dir*.92f;
                if (!Physics.Raycast(point+Vector3.up*.62f, Vector3.down, out var floor, 1.5f) || floor.normal.y<.9f) continue;
                point.y = floor.point.y+.03f;
                if (Physics.CheckSphere(point+Vector3.up*.3f,.27f) ||
                    Physics.Linecast(feet+Vector3.up*.5f,point+Vector3.up*.2f) ||
                    pieces.Exists(p => p.activeSelf && Vector3.Distance(p.transform.position,point)<.49f)) continue;
                if (ingot)
                {
                    if (!Bag.TryDropIngot()) return false;
                    var bar = art.Ingot(point,false);
                    pieces.Add(bar);
                    bars.Add(bar);
                    return Notify("Külçe bırakıldı   −2 kg",true);
                }
                var lot=Bag.Cargo.Pop(Ware.Iron);
                var ore=art.Ore(point);
                assays[ore]=lot.grams;pieces.Add(ore);
                return Notify("Demir cevheri bırakıldı   −3 kg",true);
            }
            return Notify("Yerde boş alan yok",false);
        }

        public string Message => Time.unscaledTime<until ? message : "";
        public string Pickup(Vector3 feet)
        {
            var item=Nearby(feet);
            return !item?"":bars.Contains(item)?"E   Külçeyi al":"E   Cevheri al";
        }
    }
}
