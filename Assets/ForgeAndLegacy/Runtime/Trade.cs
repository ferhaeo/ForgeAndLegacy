using UnityEngine;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        public enum Page { Catalog, Store, Merchant, Shelf, Plan, Requests, Mining }
        public bool LedgerOpen { get; private set; }
        Page page;
        Ware focus=Ware.LongSword;
        int group, offset, quantity=1;
        bool restoreMouse;
        string receipt="";
        float receiptUntil;
        readonly List<Ware> planSteps=new();
        readonly List<Ware> entries=new();
        readonly Stack<Ware> trail=new();
        bool AtWork => !Outside && Journey.stage==Stage.Empty && Ores.Forge.State==HeatState.Idle;

        public void OpenLedger(bool open)
        {
            if(open==LedgerOpen || (open && (intro || menu || InTour || AtlasOpen || Resting)))return;
            LedgerOpen=open;
            promisesOpen=false;
            if(open)
            {
                if(Story)tale.opened=true;
                restoreMouse=captured;
                Time.timeScale=0;
                Capture(false);
                receipt="";
                trail.Clear();
                RefreshBook();
            }
            else
            {
                nextNeeds=0;
                Time.timeScale=1;
                Capture(restoreMouse && !Isometric);
            }
        }
        void Report(string text,bool ok=true)
        {
            receipt=text;
            receiptUntil=Time.unscaledTime+3.6f;
            if(ok)Sound("Ring",.15f);
        }
        public void Browse(Page section,Ware id)
        {
            page=section;
            focus=id;
            group=Catalog.Get(id).Group;
            offset=0;
            quantity=1;
            RefreshBook();
            offset=Mathf.Max(0,entries.IndexOf(focus)/6*6);
            if(page!=Page.Catalog)trail.Clear();
        }
        void RefreshBook()
        {
            entries.Clear();
            if(page==Page.Requests)
            {
                for(int i=0;i<3;i++)entries.Add(Ledger.Request(hud.Clock.Day,i));
                if(!entries.Contains(focus))focus=entries[0];
                return;
            }
            foreach(var it in Catalog.All)
            {
                bool show=page switch {
                    Page.Catalog=>it.Group==group,
                    Page.Merchant=>it.Supplied,
                    Page.Store=>Book.Count(it.Id)>0 || Ores.Bag.Amount(it.Id)>0,
                    Page.Shelf=>Book.Offered(it.Id)>0,
                    _=>it.Minutes>0
                };
                if(show)entries.Add(it.Id);
            }
            offset=Mathf.Min(offset,Mathf.Max(0,(entries.Count-1)/6*6));
            if(entries.Count>0 && !entries.Contains(focus))focus=entries[offset];
            if(entries.Count>0 && entries.IndexOf(focus)/6!=offset/6)offset=entries.IndexOf(focus)/6*6;
        }
        public bool DepositCargo()
        {
            if(Outside || !Ores.Unload(Book))return false;
            RefreshBook();
            return true;
        }
        public bool CraftOrder(Ware id)
        {
            int before=Book.Count(id);
            if(!AtWork || !Book.Make(id))return false;
            int amount=Book.Count(id)-before;
            if(Story && id==Ware.LongSword && amount>0)tale.forged=true;
            Report(amount==0?"Metal potada birikti. Bir sonraki yükle dökümü tamamla.":
                $"{amount} × {Catalog.Get(id).Name} depoya eklendi    /    {Catalog.Get(id).Minutes} dk geçti.");
            float seconds=Catalog.Get(id).Minutes*2;
            hud.Clock.Advance(seconds);
            if(amount>0)Remember("Tezgâhtan "+amount+" adet "+Catalog.Get(id).Name+" çıktı.");
            Journey.Tick(seconds);Ores.Tick(seconds);
            RefreshVeins();
            Sound("Strike",.26f);
            return true;
        }
        void Pin(Ware id)
        {
            Book.pinned=Book.pinned==(int)id?-1:(int)id;
            Report(Book.pinned<0?"Takip kaldırıldı.":"Takipte   /   "+Catalog.Get(id).Name+"    •    Üretim planına eklendi");
        }
        void OpenPart(Ware id)
        {
            if(page==Page.Catalog)trail.Push(focus);
            Browse(Page.Catalog,id);
        }
        void Buy(Ware id,int count)
        {
            if(Outside)return;
            var item=Catalog.Get(id);
            if(!Book.Buy(id,count,hud.Purse)){Report("Yetersiz gümüş veya depo sınırı.",false);return;}
            Report($"{count} × {item.Name} depoya geldi    /    −{item.Value*count} gümüş");
            RefreshBook();
        }
        void Offer(Ware id,bool list)
        {
            if(Outside || !Book.Move(id,list))return;
            if(Story && list && id==Ware.LongSword && tale.forged)tale.listed=true;
            Report(Catalog.Get(id).Name+(list?" satış rafına kondu.":" depoya geri alındı."));
            RefreshBook();
        }
        int MarketPrice(Ware id,bool contract=false)=>CityCalendar.Price(hud.Clock.Events.Minute,id,contract);
        bool DeliverOffer(Ware id)
        {
            int slot=Book.Demand(id,hud.Clock.Day);
            if(Outside || slot<0 || !Book.DeliverNow(id,hud.Clock,hud.Purse))return false;
            StorySale(id);
            bool bond=hud.Clock.Events.Relations.RecordDelivery(slot);
            Remember(GameIdentity.NameFor(Fellowship.Buyer(slot))+" için "+Catalog.Get(id).Name+" teslim ettim. "+MarketPrice(id,true)+" gümüş aldım.");
            Report(Catalog.Get(id).Name+" teslim edildi.    /    +"+MarketPrice(id,true)+" gümüş"+(bond?"    •    Alıcının güvenini kazandın":""));
            return true;
        }
        bool SellOffer(Ware id)
        {
            if(Outside || !Book.SellNow(id,hud.Clock,hud.Purse))return false;
            StorySale(id);
            Remember("Raftan bir ürün sattım. "+Catalog.Get(id).Name+" için "+MarketPrice(id)+" gümüş aldım.");
            bool bond=hud.Clock.Events.Relations.RecordSale();
            Report($"{Catalog.Get(id).Name} satıldı    /    +{MarketPrice(id)} gümüş"+(bond?"    •    Halkın güveni arttı":""));
            RefreshBook();
            return true;
        }
    }
}
