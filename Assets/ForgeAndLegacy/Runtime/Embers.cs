using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        [System.Serializable]
        sealed class Legacy
        {
            public bool started, opened, accepted, mined, forged, listed, sold, quiet, readEnding;
            public int payment, introductions, tracking;
            public TownContacts contacts=new();
            public long lastIssue;
            public System.Collections.Generic.List<Memo> notes=new();
        }
        Legacy tale=new Legacy();
        enum Sheet { None, Letter, Hunter, Journal, Epilogue, Admin, Relations, News, City, Member, Council, Press, StoryBook, Dispatches, Graph, Customer, Closing }
        Sheet sheet;
        bool Blocked => sheet!=Sheet.None || flying;
        bool Story => tale.started;
#if CADIA_NO_ADMIN
        const string ControlsHint="Ctrl   Eğil      Boşluk   Zıpla      B   Defter    U   Haneler    T   Dinlen";
#else
        const string ControlsHint="Ctrl   Eğil      Boşluk   Zıpla      B   Defter    U   Haneler    F10   Admin";
#endif
        static readonly string[] chapters={
            "Babandan kalanlar","Eren’le tanış","Çantanı kontrol et","Eski stoklar",
            "Ocağı yeniden yak","İlk çekiç darbesi","Çeliğe can ver","İlk kazanç",
            "Dağın derinlikleri","İlk kılıcın","Dükkânı aç","Ustanın mirası"
        };
        int Chapter
        {
            get
            {
                if(!tale.accepted)return 1;
                if(!tale.opened && tale.payment==0)return 2;
                if(tale.payment>0)
                {
                    if(!tale.mined)return 8;
                    if(!tale.forged)return 9;
                    if(!tale.listed || !tale.sold)return 10;
                    return 11;
                }
                switch(Journey.stage)
                {
                    case Stage.Finished:return 7;
                    case Stage.Shaped:case Stage.Quenched:return 6;
                    case Stage.Anvil:case Stage.Tongs:return 5;
                    case Stage.Cold:case Stage.Heating:return 4;
                    default:return Ores.Bag.Count+Ores.Bag.Ingots>0 || Ores.Forge.State!=HeatState.Idle?4:3;
                }
            }
        }
        void StartTale()
        {
            Begin();
            tale=new Legacy{started=true};
            RestoreJournal();
            Remember("Cadia’ya ilk kez geldim. Babamın ocağı soğuk, mektubu hâlâ örsün üstünde.","begin");
            ShowSheet(Sheet.Letter);
        }
        void ShowSheet(Sheet next)
        {
            if(LedgerOpen)OpenLedger(false);
            if(Talking)room.EndTalk(view);
            if(next!=Sheet.Customer && next!=Sheet.Member)guestSlot=-1;
            if(sheet==Sheet.Hunter)
            {
                ShowPortrait(-1);
                ShowSmith(false,true);
                Aim();
            }
            if(sheet!=next)EnterFolio(next);
            sheet=next;
            if(sheet==Sheet.Hunter){erenTopic=0;ShowPortrait(0);}
            Time.timeScale=next==Sheet.None?1:0;
            Capture(next==Sheet.None && !Isometric);
        }
        void AcceptJob()
        {
            Remember("Eren’e bir av hançeri yapacağıma söz verdim. İlk demiri atölyenin zemininde bulabilirim.","job");
            tale.accepted=true;
            tale.opened=false;
            ShowSheet(Sheet.None);
            Tell("Eren’in siparişi   /   Bir av hançeri");
        }
        void EndLesson()
        {
            tale.readEnding=true;
            ShowSheet(Sheet.None);
            if(!Testing)Save("auto");
        }
        void StoryLedger()
        {
            ShowSheet(Sheet.None);
            if(Outside)Browse(Page.Mining,Ware.Iron);
            else if(Chapter==9 && !HasSwordCargo)Browse(Page.Plan,Ware.LongSword);
            else if(Chapter==3 && Book.Count(Ware.IronBar)>0)Browse(Page.Store,Ware.IronBar);
            else if(Chapter==10)Browse(Book.Offered(Ware.LongSword)>0?Page.Shelf:Page.Store,Ware.LongSword);
            else Browse(Page.Store,Ware.Iron);
            OpenLedger(true);
        }
        bool SpecialInput()
        {
            if(Testing || intro || menu || Resting || AtlasOpen)return false;
            bool esc=Down(KeyCode.Escape);
            bool enter=Down(KeyCode.Return);
            bool journal=Down(KeyCode.L);
            if(sheet!=Sheet.None)
            {
                if(sheet==Sheet.Customer || sheet==Sheet.Closing)
                {
                    if(esc)ShowSheet(Sheet.None);
                    return true;
                }
                if(IsBook(sheet))
                {
                    if(writing)
                    {
                        if(esc)EndWriting(false);
                        return true;
                    }
                    if(esc || (journal && sheet==Sheet.Journal) || (sheet==Sheet.News && Down(KeyCode.P)) ||
                        (sheet==Sheet.Relations && Down(KeyCode.U)))ShowSheet(Sheet.None);
                    else if(journal)ShowSheet(Sheet.Journal);
                    else if(Down(KeyCode.U))ShowSheet(Sheet.Relations);
                    else if(Down(KeyCode.P))OpenNews();
                    else if(Down(KeyCode.B))StoryLedger();
                    return true;
                }
                if(sheet==Sheet.Graph)
                {
                    if(esc || Down(KeyCode.U))ShowSheet(Sheet.None);
                }
                else if(sheet==Sheet.Admin)
                {
                    if(esc || Down(KeyCode.F10))ShowSheet(Sheet.None);
                    else if(Down(KeyCode.F8))ToggleFlight();
                }
                else if(sheet==Sheet.Council)
                {
                    if(esc || Down(KeyCode.U))ShowSheet(councilBack);
                }
                else if(sheet==Sheet.Member)
                {
                    if(esc)ShowSheet(Sheet.None);
                    else if(journal)ShowSheet(Sheet.City);
                }
                else if(sheet==Sheet.Hunter && enter)
                {
                    if(erenTopic>0)erenTopic=0;
                    else if(Story && !tale.accepted)AcceptJob();
                    else ShowSheet(Sheet.None);
                }
                else if(sheet==Sheet.Epilogue && (enter || esc))EndLesson();
                else if(esc || enter || (journal && sheet==Sheet.Journal))ShowSheet(Sheet.None);
                else if(Down(KeyCode.B))StoryLedger();
                return true;
            }
            if(LedgerOpen)return false;
#if !CADIA_NO_ADMIN
            if(Down(KeyCode.F10))
            {
                if(flying)StopFlight();
                adminNote="";
                ShowSheet(Sheet.Admin);
                return true;
            }
            if(Down(KeyCode.F8)){ToggleFlight();return true;}
            if(flying){FlightInput();return true;}
#endif
            if(Story && Chapter==11 && !tale.readEnding && !tale.quiet)
            {
                ShowSheet(Sheet.Epilogue);
                return true;
            }
            if(Down(KeyCode.P)){OpenNews();return true;}
            if(Down(KeyCode.U))
            {
                trustOffset=0;
                ShowSheet(Sheet.Relations);
                return true;
            }
            if(journal){ShowSheet(Sheet.Journal);return true;}
            return false;
        }
        // The lesson follows real work, including a dropped bar or a cold blade.
        (string,string) Lesson()
        {
            int step=Chapter;
            if(SeekingGuild && Underground<0 && !Hitched)
                return Outside?(tale.contacts.follow>0?("Pusulada gösterilen kişiyi bul.","R    "+Guilds.Name(tale.contacts.follow-1)):("Sancağı bul, üyeyle konuş.","R    "+GameIdentity.Current.Group(tale.tracking-1).sign)):("Atölye kapısına git.","R ile çık. Sancağı takip et.");
            if(step==9)
            {
                if(Time.unscaledTime>=nextNeeds)RefreshNeeds();
                if(Outside)
                {
                    if(NeedOre && Ores.Bag.Capacity-Ores.Bag.Weight>=3000)
                        return ($"Eksik   {needIron} demir, {needCopper} bakır",Underground>=0?"Damara üç kez vur.":"İkisi de Demir Madeni’nde.");
                    if(Underground>=0)return ("Girişe dön, R ile dışarı çık.","M ile atölyeye dön.");
                    return ("M   Atölye’yi seç, yola çık.","Kapıda R ile içeri gir.");
                }
            }
            if(Outside && step!=8 && !(step==3 && Ores.GroundCount==0))
                return Underground>=0?("Girişe dön, R ile dışarı çık.","M ile atölyeyi hedefle."):
                    ("M ile atölyeyi hedefle.","Batı kapısında R ile içeri gir.");
            switch(step)
            {
                case 1:return ("Avcı Eren’e yaklaş.","R ile siparişini dinle.");
                case 2:return ("B ile çantanı kontrol et.","Hançer için bir demir gerek.");
                case 3:
                    if(Ores.Bag.Capacity-Ores.Bag.Weight<3000)return ("Çantan dolu.","B ile fazlalığı depoya aktar.");
                    if(Outside)return ("Demir damarını hedefle.","Üç sol tıkla cevher çıkar.");
                    if(Book.Count(Ware.IronBar)>0)return ("B   Depo ve çanta","Demir külçesini çantaya al.");
                    if(Book.Count(Ware.Iron)>0)return ("B   Depo ve çanta","Demir cevherini çantaya al.");
                    if(Ores.FirstStock(Position,out _,out bool bar))
                        return (bar?"Yerdeki külçeye yaklaş.":"Yerdeki demire yaklaş.","E ile bir parça al.");
                    return
                        ("Kapıda R ile vadiye çık.","Kuzeyde demir çıkar.");
                case 4:
                    if(Journey.stage==Stage.Cold)return ("Demir soğudu. Ocağa dön.","H ile yeniden ısıt.");
                    if(Journey.stage==Stage.Heating)return Journey.heat>=1?("H ile maşaya al.","Sıcakken örse taşı."):("Külçe kızarana kadar bekle.","H ile maşaya al.");
                    if(Ores.Forge.State==HeatState.Ready && Ores.Bag.Capacity-Ores.Bag.Weight<2000)
                        return ("Külçe için çantada yer aç.","B ile depoya aktar.");
                    if(Ores.Forge.State==HeatState.Ready)return ("F ile külçeyi al.","Sonra H ile ısıt.");
                    if(Ores.Forge.State==HeatState.Smelting)return ("V ile körüğü çalıştır.","Eriyince F ile külçeyi al.");
                    if(Ores.Bag.Ingots>0)return ("Ocağın önüne geç.","H ile külçeyi ısıt.");
                    if(Book.mill.starterFuel==0 && Book.Count(Ware.Coal)==0)return ("Kömürün bitti.","B   Tüccar’dan kömür al.");
                    return ("Ocağın önüne geç.","F ile demiri erit.");
                case 5:return Journey.stage==Stage.Tongs?("Örse yaklaş.","R ile demiri örse koy."):
                    ("İbre yeşildeyken sol tık.","Beş vuruş   /   "+Journey.strikes+" tamam");
                case 6:return Journey.stage==Stage.Shaped?("Soldaki su teknesine git.","R ile çeliğe su ver."):
                    ("Sağdaki bileme taşına git.","R ile hançeri bile.");
                case 7:return ("Hançeri Eren’e götür.","R ile teslim et.   +"+Journey.Price+" g.");
                case 8:
                    if(!Outside)return ("Kapıda R ile dışarı çık.","M • Demir Madeni’ni hedefle.");
                    if(Ores.Bag.Capacity-Ores.Bag.Weight<3000)return ("Çantada 3 kg yer aç.","B ile yükünü düzenle.");
                    return ("Bir damara yaklaş.","Nişan al, üç kez sol tıkla.");
                case 9:
                    if(HasSwordCargo)return ("B   Depo ve çanta","Depoya aktar’ı seç.");
                    if(NeedOre)return ($"Eksik   {needIron} demir, {needCopper} bakır","Demir Madeni’ne git.");
                    return ("B   Uzun kılıç planını aç.","Eksikleri al ve sırayla üret.");
                case 10:return Book.Offered(Ware.LongSword)>0?("B   Satış rafı","Uzun kılıcı sat."):
                    Book.Count(Ware.LongSword)>0?("B   Depo ve çanta","Uzun kılıcı rafa koy."):("B   Üretim planı","Yeni bir uzun kılıç üret.");
                default:return ("Atölye artık senin.","L ile günlüğünü aç.");
            }
        }
        bool HasSwordCargo=>Ores.Bag.Count+Ores.Bag.Copper+Ores.Bag.Ingots>0;
        float nextNeeds;
        int needIron,needCopper;
        bool NeedOre=>needIron+needCopper>0;
        void RefreshNeeds()
        {
            var needs=Book.Shortages(Ware.LongSword,null,Ores.Bag);
            needIron=needs[(int)Ware.Iron];
            needCopper=needs[(int)Ware.Copper];
            nextNeeds=Time.unscaledTime+.6f;
        }
        void StorySale(Ware id)
        {
            if(Story && id==Ware.LongSword && tale.forged && tale.listed)tale.sold=true;
        }
    }
}