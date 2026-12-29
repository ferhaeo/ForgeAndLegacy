using System;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    // Persist numeric IDs. Append only, irrespective of UI order or translation.
    public enum Party
    {
        Smith=0, Valen=1, Draven=2, Aldren=3, Ravencroft=4, Miners=5, Adventurers=6,
        Merchants=7, Smiths=8, Guard=9, BlackMarket=10, People=11
    }
    public enum Deed { None=0, Hunter=1, Sale=2, Delivery=3, Garrison=4, Toll=5, Accord=6, Test=7, GuardOrder=8, CastleOrder=9 }

    public readonly struct TrustChange
    {
        public readonly int Id, Before, After;
        public readonly Party Source, Target;
        public readonly long Minute;
        public readonly string Reason;
        internal TrustChange(int id,long minute,Party source,Party target,int before,int after,string reason)
        {
            Id=id; Minute=minute; Source=source; Target=target; Before=before; After=after; Reason=reason;
        }
    }

    public sealed class Fellowship
    {
        public const int Count=12;
        static readonly string[] names={"Usta","Valen","Draven","Aldren","Ravencroft","Madenciler",
            "Maceracılar","Tüccarlar","Demirciler","Muhafızlar","Arka Pazar","Halk"};
        public static string Name(Party party)=>names[(int)party];
        static bool Valid(Party p)=>(uint)p<Count;
        readonly WorldEvents world;
        readonly int[,] scores=new int[Count,Count];
        readonly List<TrustChange> changes=new List<TrustChange>();
        public IReadOnlyList<TrustChange> Changes { get; }
        long saleDay=-1;
        readonly long[] deliveryDays={-1,-1,-1};
        static readonly Party[] buyers={Party.Merchants,Party.Guard,Party.Draven};
        static readonly Deed[] orders={Deed.Delivery,Deed.GuardOrder,Deed.CastleOrder};
        public static Party Buyer(int slot)=>buyers[slot];
        public static int RequiredTrust(int slot)=>slot==2?78:8;
        public bool Preview(int slot)=>Value(Buyer(slot),Party.Smith)>=RequiredTrust(slot);
        public bool DeliveredToday(int slot)=>deliveryDays[slot]==world.Minute/WorldEvents.Day;
        public int DeliveriesToday=>(DeliveredToday(0)?1:0)+(DeliveredToday(1)?1:0)+(DeliveredToday(2)?1:0);
        bool hunter;
        int resolved;
        public bool CanVouch => hunter || saleDay>=0 || deliveryDays[0]>=0 || deliveryDays[1]>=0 || deliveryDays[2]>=0;
        public bool Pending => world.Pass.Phase==EventPhase.Decision && resolved!=world.Pass.Incident;
        public bool SoldToday => saleDay==world.Minute/WorldEvents.Day;

        internal Fellowship(WorldEvents owner)
        {
            world=owner;
            Changes=changes.AsReadOnly();
            // Rows give trust, columns receive it. Unspecified pairs start neutral.
            int[,] seed={
                {0,45,70,10,-35},
                {45,0,65,30,-20},
                {70,65,0,15,-75},
                {10,30,15,0,55},
                {-35,-20,-85,55,0}
            };
            for(int i=0;i<5;i++)for(int j=0;j<5;j++)scores[i,j]=seed[i,j];
        }
        public int Value(Party source,Party target)=>scores[(int)source,(int)target];
        void Set(Party from,Party to,int value,string reason,int id)
        {
            int before=Value(from,to);
            if(before==value)return;
            changes.Add(new TrustChange(id,world.Minute,from,to,before,value,reason));
            scores[(int)from,(int)to]=value;
        }
        internal int React(Party from,int delta,string reason,int id)
        {
            int before=Value(from,Party.Smith);
            int after=Limit(before+delta);
            Set(from,Party.Smith,after,reason,id);
            return after-before;
        }
        internal void PassTrust(int value,string reason) =>
            Set(Party.Draven,Party.Ravencroft,value,reason,world.History.Count+1);

        public bool RecordSale()=>Apply(Deed.Sale,Party.People,Party.Smith,2);
        public bool RecordDelivery(int slot)=>(uint)slot<orders.Length && Apply(orders[slot],Buyer(slot),Party.Smith,4);
        public bool RecordHunter()=>Apply(Deed.Hunter,Party.Adventurers,Party.Smith,10);
        public bool Decide(Deed choice)
        {
            switch(choice)
            {
                case Deed.Garrison:return Apply(choice,Party.Draven,Party.Smith,10);
                case Deed.Toll:return Apply(choice,Party.Ravencroft,Party.Smith,10);
                case Deed.Accord:return Apply(choice,Party.Valen,Party.Smith,5);
                default:return false;
            }
        }
        public bool Adjust(Party from,Party to,int delta)
        {
            if(delta!=10 && delta!=-10)return false;
            if(from==Party.Draven && to==Party.Ravencroft)
                return world.Pass.SetConditions(Limit(Value(from,to)+delta),world.Pass.Permit);
            return Apply(Deed.Test,from,to,delta);
        }
        static int Limit(int v)=>Math.Max(-100,Math.Min(100,v));
        internal bool Replay(WorldEntry e)
        {
            switch(e.deed)
            {
                case Deed.Hunter:return RecordHunter();
                case Deed.Sale:return RecordSale();
                case Deed.Delivery:return RecordDelivery(0);
                case Deed.GuardOrder:return RecordDelivery(1);
                case Deed.CastleOrder:return RecordDelivery(2);
                case Deed.Test:return Adjust(e.source,e.target,e.delta);
                default:return Decide(e.deed);
            }
        }

        bool Apply(Deed deed,Party from,Party to,int delta)
        {
            if(!Valid(from) || !Valid(to) || from==to)return false;
            int old=Value(from,to), next=Limit(old+delta);
            bool decision=false;
            string reason;
            switch(deed)
            {
                case Deed.Hunter:
                    if(hunter)return false;
                    hunter=true; reason="Eren ilk hançerini teslim aldı.";break;
                case Deed.Sale:
                    if(SoldToday)return false;
                    saleDay=world.Minute/WorldEvents.Day;reason="Raftan günün ilk satışı yapıldı.";break;
                case Deed.Delivery:
                case Deed.GuardOrder:
                case Deed.CastleOrder:
                    int slot=Array.IndexOf(orders,deed);
                    if(DeliveredToday(slot))return false;
                    deliveryDays[slot]=world.Minute/WorldEvents.Day;
                    reason=slot==0?"Pazar kervanının talebi karşılandı.":slot==1?"Şehir muhafızlarına teslim edildi.":"Kale levazımcısına teslim edildi.";
                    break;
                case Deed.Garrison:decision=true;reason="Usta garnizonun itirazını destekledi.";break;
                case Deed.Toll:decision=true;reason="Usta geçiş ücretini savundu.";break;
                case Deed.Accord:decision=true;reason="Usta iki haneye kefil oldu.";break;
                case Deed.Test:
                    if(old==next)return false;
                    reason="Admin güven ayarı.";break;
                default:return false;
            }
            var pass=world.Pass;
            if(decision && (!Pending || (deed==Deed.Accord && !CanVouch)))return false;
            var entry=new WorldEntry {code="R"+(int)deed,action=WorldAction.Relation,
                phase=EventPhase.Completed,parent=decision?pass.Latest.id:0,
                source=from,target=to,trust=next,delta=delta,deed=deed,
                title=decision?"Kuzey yolu kararı":"Güven değişimi",place=decision?"Kuzey yolu":"Cadia",
                parties=Name(from)+" → "+Name(to),reason=reason,result=$"Güven {old} → {next}"};
            world.Append(entry);
            Set(from,to,next,reason,entry.id);
            if(!decision)return true;

            resolved=pass.Incident;
            if(deed==Deed.Accord)
            {
                pass.Mediate(entry.id);
                return true;
            }
            Party other=from==Party.Draven?Party.Ravencroft:Party.Draven;
            Set(other,Party.Smith,Limit(Value(other,Party.Smith)-10),reason,entry.id);
            if(deed==Deed.Toll)
                pass.SetConditions(NorthPass.Threshold+1,pass.Permit,entry.id);
            else
                pass.SetConditions(Limit(pass.Trust-10),pass.Permit,entry.id);
            return true;
        }
    }
}
