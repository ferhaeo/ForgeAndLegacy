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
            public int version,discovered;
            public Legacy story;
            public WorldMemory world;
            public PersonalWork people;
            public ShopVisits visitors;
            [NonSerialized] public WorldEvents restored;
            public bool trial,expanded;
            public float bodyHeight;
            public string[] veins;
            public Vector3 position;
            public float yaw,pitch,energy;
            public bool iso;
            public int ore,bars,copper,silver,gold,diamond;
            public Ledger ledger;
            public Mining mine;
            public Lots pack;
            public int[] groundGrades;
            public int fine,air;
            public Vector3 wagon;
            public Quaternion orientation;
            public bool hitched;
            public double elapsed,remaining;
            public long money;
            public Vector3[] rocks,ingots;
            public Craft craft;
            public HeatState state;
            public int[] hits;
            public double[] returns;
        }
        public bool Testing;
        const int SaveGeneration=10;
#if CADIA_FIRST_DAY
        const string SaveFolder="Cadia-IlkGun";
        const string BuildCaption="0.7.2     /     İLK GÜN ÖNİZLEMESİ";
#else
        const string SaveFolder="Cadia";
        const string BuildCaption=Cadia.Build;
#endif
        string Slot(string name,int generation=SaveGeneration)
        {
            if(name!="auto" && name!="quick" && name!="slot1" && name!="slot2" && name!="slot3" && name!="test")
                throw new ArgumentException();
            return name=="test" ? Path.GetFullPath("Logs/TestRun.json") :
                Path.Combine(Testing?Path.GetFullPath("Logs"):Application.persistentDataPath,SaveFolder,
                    admin?(generation==10?"Admin076":generation==9?"Admin075":generation==8?"Admin074":generation==7?"Admin072":generation==6?"Admin071":generation==5?"Admin070":"Admin"):
                    generation==10?"Shop":generation==9?"Promises":generation==8?"Townfolk":generation==7?"Couriers":generation==6?"Bonds":generation==5?"Chronicles":generation==4?"Foundry":
                    generation==3?"Trade":generation==2?"Valley":"",name+".json");
        }
        Snapshot SnapshotNow()
        {
            var bag=Ores.Bag;
            return new Snapshot {
                version=SaveGeneration,visitors=hud.Clock.Shop,people=hud.Clock.Personal,world=hud.Clock.Events.Capture(),story=tale,trial=admin,expanded=bag.Expanded,bodyHeight=player.height,mine=Mine,pack=bag.Cargo,groundGrades=Ores.GroundGrades(),
                fine=Ores.Forge.Fine,air=Ores.Forge.Air,wagon=Wagon,orientation=room.Handcart.rotation,
                hitched=Hitched,ledger=Book,silver=bag.Silver,gold=bag.Gold,diamond=bag.Diamond,
                veins=Array.ConvertAll(Cadia.Mines,m=>m.id),discovered=discovered,position=Position,yaw=yaw,pitch=pitch,energy=energy,iso=Isometric,
                ore=bag.Count,bars=bag.Ingots,copper=bag.Copper,elapsed=hud.Clock.Elapsed,
                remaining=Ores.Forge.Remaining,state=Ores.Forge.State,money=hud.Purse.Balance,
                rocks=Ores.Ground(false),ingots=Ores.Ground(true),craft=Journey,hits=hits,returns=returns
            };
        }
        public bool Save(string name)
        {
            try
            {
                if(flying || (Underground>=0 && Gallery.Index(Position)<0) ||
                    (!Outside && (Mathf.Abs(Position.y)>=2 || Mathf.Abs(Position.x)>=5 || Mathf.Abs(Position.z)>=4)))
                {Tell("Kaydetmek için güvenli bir yere in.");return false;}
                CheckShopDistance();
                var record=SnapshotNow();
                string file=Slot(name);
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllText(file+".tmp",JsonUtility.ToJson(record,true));
                // Never rotate an unreadable primary over a known-good recovery file.
                Read(file+".tmp");
                if(File.Exists(file))
                {
                    bool valid=TryRead(file,out _);
                    // A Windows reader can briefly hold the destination after recovery.
                    for(int retry=0;;retry++)
                    {
                        try {File.Replace(file+".tmp",file,valid?file+".bak":null);break;}
                        catch(IOException) when(retry<2 && File.Exists(file+".tmp") && File.Exists(file))
                        {System.Threading.Thread.Sleep(15*(retry+1));}
                    }
                }
                else File.Move(file+".tmp",file);
                nextSummary=0;
                pendingRecovery=null;
                if(name!="auto") Tell("Kaydedildi");
                return true;
            }
            catch(Exception e) { Debug.LogWarning(e.Message); Tell("Kayıt yazılamadı"); return false; }
        }
        Snapshot Read(string file)
        {
            var r=JsonUtility.FromJson<Snapshot>(File.ReadAllText(file));
            if(r==null || (r.version<1 || r.version>SaveGeneration) || r.craft==null || r.hits==null || r.hits.Length>4096 ||
                r.returns==null || r.returns.Length!=r.hits.Length || r.rocks==null || r.ingots==null ||
                !Enum.IsDefined(typeof(Stage),r.craft.stage) || r.money<0 || r.craft.strikes<0 ||
                r.craft.strikes>5 || r.craft.good<0 || r.craft.good>r.craft.strikes ||
                !(r.energy>=0 && r.energy<=100) || !(Mathf.Abs(r.pitch)<=80) || !float.IsFinite(r.yaw))
                throw new InvalidDataException();
            if(r.trial!=admin || (r.expanded && !admin) || (r.bodyHeight!=0 && !(r.bodyHeight>=Ducking-.001f && r.bodyHeight<=Standing+.001f)))
                throw new InvalidDataException();
            var p=r.position;
            bool interior=Mathf.Abs(p.x)<5 && Mathf.Abs(p.z)<4 && Mathf.Abs(p.y)<2;
            bool old=r.version==1;
            if(!interior)
            {
                if(r.iso)throw new InvalidDataException();
                if(old && p.x>=79 && p.x<=121 && p.z>=-4 && p.z<=44 && p.y>=-1 && p.y<8)
                {
                    r.position=Cadia.Start;
                    r.yaw=84; r.pitch=3;
                }
                else if(r.version>=4 && Gallery.Index(p)>=0) { /* saved inside a gallery */ }
                else if(old || !Cadia.Inside(p.x,p.z) || !(p.y>5.7f && p.y<260)) throw new InvalidDataException();
            }
            if(old)
            {
                // The workshop origin is unchanged. Recover dropped outdoor stock at the west gate.
                int n=0;
                foreach(var list in new[]{r.rocks,r.ingots})
                    for(int i=0;i<list.Length;i++) if(list[i].x>50)
                    {
                        list[i]=Cadia.Point(-62+(n%5)*.48f,17.05f,-2.8f+(n/5%5)*.51f);
                        n++;
                    }
            }
            var ids=old?Cadia.Legacy:r.veins;
            if(ids==null || ids.Length!=r.hits.Length)throw new InvalidDataException();
            var mappedHits=new int[Cadia.Mines.Length];
            var mappedTimes=new double[mappedHits.Length];
            var unique=new System.Collections.Generic.HashSet<string>();
            for(int i=0;i<ids.Length;i++)
            {
                if(string.IsNullOrEmpty(ids[i]) || !unique.Add(ids[i]) || r.hits[i]<0 || r.hits[i]>3 ||
                    !double.IsFinite(r.returns[i]) || r.returns[i]<0)throw new InvalidDataException();
                int j=Array.FindIndex(Cadia.Mines, m=>m.id==ids[i]);
                if(j>=0){mappedHits[j]=r.hits[i];mappedTimes[j]=r.returns[i];}
            }
            r.hits=mappedHits; r.returns=mappedTimes;
            if(r.version<3) { r.ledger=new Ledger(); r.silver=r.gold=r.diamond=0; }
            var bag=new OreBag{Expanded=r.expanded};
            bag.Restore(r.ore,r.bars,r.copper,r.craft.stage!=Stage.Empty,r.silver,r.gold,r.diamond);
            if(r.ledger==null)throw new InvalidDataException();
            if(r.version<4)
            {
                // Validate counters before expanding them into finite 3 kg parcels.
                if(r.ledger.stock?.Length!=Catalog.All.Length || r.ledger.shelf?.Length!=Catalog.All.Length ||
                    !Array.TrueForAll(r.ledger.stock,v=>v>=0 && v<=Ledger.Limit) ||
                    !Array.TrueForAll(r.ledger.shelf,v=>v>=0 && v<=Ledger.Limit))throw new InvalidDataException();
                r.ledger.oreStock=Lots.Import(r.ledger.Count);
                r.ledger.oreShelf=Lots.Import(r.ledger.Offered);
                r.ledger.mill=new Refinery();
                r.mine=new Mining();r.pack=bag.Cargo;
                r.groundGrades=new int[r.rocks.Length];Array.Fill(r.groundGrades,Parcel.Legacy);
                r.wagon=Cadia.Point(-58.5f,17.04f,-2.05f);r.orientation=Quaternion.Euler(0,90,0);
                r.hitched=false;r.air=0;r.fine=Parcel.Legacy;
            }
            if(!r.ledger.Valid() || r.mine?.Valid()!=true || r.groundGrades?.Length!=r.rocks.Length ||
                !Array.TrueForAll(r.groundGrades,v=>v>0 && v<=3000) ||
                !Cadia.Inside(r.wagon.x,r.wagon.z) || !(r.wagon.y>5.7f && r.wagon.y<260) ||
                !(Mathf.Abs(Quaternion.Dot(r.orientation,r.orientation)-1)<.002f) ||
                r.hitched && !(Vector3.Distance(r.wagon,p)<4.25f))
                throw new InvalidDataException();
            bag.RestoreLots(r.pack);
            new Furnace().Restore(r.state,r.remaining,r.fine,r.air);
            new WorldClock().Restore(r.elapsed);
            long minute=(long)(r.elapsed/2);
            if(r.version>=5 && r.world?.schema!=Math.Min(7,r.version)-4)throw new InvalidDataException("Missing relationship journal");
            if(r.version<9)r.people=PersonalWork.New();
            if(r.people==null)throw new InvalidDataException("Kişisel geçmiş eksik");
            r.people.Restore(minute);
            if(r.version<10)r.visitors=new ShopVisits();
            if(r.visitors==null)throw new InvalidDataException("Ziyaret kaydı eksik");
            r.visitors.Validate(minute,!interior);
            if(!interior && r.visitors.open && BeyondShop(r.position))throw new InvalidDataException("Dükkân gözetimsiz");
            r.restored=r.version<5 ? new WorldEvents(minute) : WorldEvents.Restore(r.world,minute);
            return r;
        }
        string pendingRecovery;
        float confirmBefore;
        bool TryRead(string path,out Snapshot record)
        {
            record=null;
            if(!File.Exists(path))return false;
            try {record=Read(path);return true;}
            catch(Exception ex) when(ex is IOException || ex is InvalidDataException || ex is ArgumentException ||
                ex is InvalidOperationException || ex is ArithmeticException || ex is UnauthorizedAccessException ||
                ex is NullReferenceException || ex is IndexOutOfRangeException)
            {
                return false;
            }
        }
        Snapshot FindSave(string name,out bool backup,out bool damaged,out string path)
        {
            backup=damaged=false;
            int last=name=="test"?SaveGeneration:admin?4:1;
            for(int gen=SaveGeneration;gen>=last;gen--)
            {
                path=Slot(name,gen);
                if(TryRead(path,out var primary))return primary;
                if(TryRead(path+".bak",out var spare))
                {
                    backup=true;
                    path+=".bak";
                    return spare;
                }
                if(File.Exists(path) || File.Exists(path+".bak"))damaged=true;
            }
            path=null;
            return null;
        }
        public bool Load(string name)
        {
            var r=FindSave(name,out bool backup,out bool damaged,out string path);
            if(r==null){Tell("Geçerli kayıt bulunamadı");return false;}
            if(damaged && (pendingRecovery!=path || Time.unscaledTime>confirmBefore))
            {
                pendingRecovery=path;
                confirmBefore=Time.unscaledTime+8;
                Tell($"Yeni kayıt hasarlı. Gün {1+(long)(r.elapsed/2880)} için tekrar yükle.");
                return false;
            }
            pendingRecovery=null;
            RestoreSnapshot(r);
            Tell(backup?"Yedek kayıt yüklendi":damaged?"Önceki sürümün kaydı yüklendi":"Kayıt yüklendi");
            return true;
        }
        void RestoreSnapshot(Snapshot r)
        {
            nextNeeds=0;
            tale=r.story??new Legacy();
            RestoreJournal();
            if(!SeekingGuild)tale.tracking=0;
            guideIndex=0;
            Ores.Bag.Expanded=r.expanded;
            Book=r.ledger; Journey=r.craft; discovered=r.discovered|1; headingIndex=SeekingGuild?1:0;
            hits=r.hits; returns=r.returns; energy=r.energy;
            hud.Clock.Restore(r.elapsed,r.restored ?? WorldEvents.Restore(r.world,(long)(r.elapsed/2)),r.people,r.visitors);
            hud.Clock.BindShop(roster,Book);
            guestSlot=-1;
            promisesOpen=false;
            pendingRecovery=null;
            newsOffset=trustOffset=eventOffset=0; hud.Purse.Restore(r.money);
            Ores.Bag.Restore(r.ore,r.bars,r.copper,Journey.stage!=Stage.Empty,r.silver,r.gold,r.diamond);
            Ores.Bag.RestoreLots(r.pack);
            Mine=r.mine;
            room.Handcart.SetPositionAndRotation(r.wagon,r.orientation);
            Hitched=r.hitched;room.ShowLoad(Mine.cart);
            Ores.Forge.Restore(r.state,r.remaining,r.fine,r.air);
            Ores.RestoreGround(r.rocks,r.ingots,r.groundGrades);
            RefreshVeins(); intro=false; SetMenu(false); contact=false; swing=autoTime=0;
            Warp(r.position,r.yaw,r.pitch);
            if(r.bodyHeight>0)Stance(r.bodyHeight);
            SetMode(r.iso);
            UpdateTools();
        }
        string Summary(string slot)
        {
            var r=FindSave(slot,out bool backup,out bool damaged,out _);
            if(r==null)return damaged?"Hasarlı • yedek yok":"Boş";
            string prefix=damaged?"Eski sürüm  •  ":backup?"Yedek  •  ":"";
            return $"{prefix}Gün {1+(long)(r.elapsed/2880)}   •   {r.money} Ag   •   {r.craft.sold+r.ledger.sold} satış";
        }
    }
}
