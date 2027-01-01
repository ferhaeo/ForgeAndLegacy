using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        Texture2D armoury, supplies;
        static readonly Color charcoal=new(.031f,.023f,.017f,.995f);
        static readonly Color paper=new(.059f,.044f,.032f,1);
        static readonly Color raised=new(.119f,.087f,.059f,1);
        static readonly Color copperInk=new(.273f,.125f,.048f);
        static readonly Color sage=new(.62f,.84f,.68f);
        static readonly Color rust=new(1,.61f,.45f);
        static readonly Color hairline=new(.84f,.68f,.46f,.22f);
        static readonly string[] pages={"Katalog","Depo ve çanta","Tüccar","Satış rafı","Üretim planı","Talepler","Madencilik"};
        const TextAnchor Center=TextAnchor.MiddleCenter, Right=TextAnchor.MiddleRight;
        void Icon(int icon,float x,float y,float size)
        {
            if(!armoury)armoury=Resources.Load<Texture2D>("Cadia/Armoury");
            if(!supplies)supplies=Resources.Load<Texture2D>("Cadia/Supplies");
            bool weapon=icon<16;
            int n=weapon?4:5;
            int i=weapon?icon:icon-16;
            GUI.DrawTextureWithTexCoords(new Rect(x,y,size,size),weapon?armoury:supplies,
                new Rect((i%n+.005f)/n,1-(i/n+1-.005f)/n,.99f/n,.99f/n));
        }
        bool Press(float x,float y,float w,float h,string value,bool active=false,bool enabled=true,int size=18)
        {
            var box=new Rect(x,y,w,h);
            bool over=enabled && box.Contains(Event.current.mousePosition);
            Panel(x,y,w,h,!enabled?charcoal:over?gold:active?copperInk:raised);
            if(enabled)Panel(x,y,w,1,active?gold:hairline);
            if(active && enabled)Panel(x,y+h-2,w,2,gold);
            Label(x,y+h/2-size*.78f,w,value,over?Color.black:enabled?linen:muted,size,Face.Hud,Center);
            return enabled && GUI.Button(box,GUIContent.none,GUIStyle.none);
        }
        static int Total(int[] counts)
        {
            int sum=0;
            foreach(int n in counts)sum+=n;
            return sum;
        }
        void BookMenu(float x,float y)
        {
            if(page==Page.Catalog)
            {
                Label(x+16,y+10,170,"ÜRÜN GRUPLARI",gold,15,Face.Book);
                for(int i=0;i<Catalog.Groups.Length;i++)
                {
                    float line=y+43+i*46;
                    var rect=new Rect(x+6,line,176,42);
                    bool active=group==i;
                    if(active || rect.Contains(Event.current.mousePosition))Panel(rect.x,line,176,42,active?copperInk:raised);
                    Label(x+17,line+6,142,Catalog.Groups[i],active?linen:muted,19,Face.Book);
                    int n=0;
                    foreach(var item in Catalog.All)if(item.Group==i)n++;
                    Label(x+148,line+9,21,n.ToString(),gold,15,Face.Hud,Right);
                    if(GUI.Button(rect,GUIContent.none,GUIStyle.none))
                    {
                        trail.Clear();
                        foreach(var item in Catalog.All)if(item.Group==i){Browse(Page.Catalog,item.Id);break;}
                    }
                }
                Panel(x+15,y+462,157,1,hairline);
                Label(x+16,y+468,168,Catalog.All.Length+" kayıt",muted,16);
                return;
            }
            string[] titles={"","ATÖLYE","TEDARİK","SATIŞLAR","TAKİPTE","BUGÜN"};
            Label(x+15,y+11,155,titles[(int)page],gold,16,Face.Book);
            int pin=Book.pinned;
            Icon(page==Page.Requests?30:page==Page.Store?25:page==Page.Plan?(pin>=0?Catalog.All[pin].Icon:30):20,x+24,y+54,140);
            void Stat(int i,string title,string value)
            {
                float t=y+215+i*67;
                Label(x+15,t,156,title,muted,15);
                Label(x+15,t+21,157,value,linen,20);
                Panel(x+15,t+57,155,1,hairline);
            }
            if(page==Page.Requests)
            {
                int done=0;
                for(int n=0;n<3;n++)if(Book.Delivered(hud.Clock.Day,n))done++;
                Stat(0,"Teslim edilen",done+" / 3");
                Stat(1,"Teklif süresi","Gece yarısına dek");
                Stat(2,"Prim","%25");
                Label(x+14,y+431,160,"Her talep günde",muted,16);
                Label(x+14,y+453,160,"bir kez karşılanır.",muted,16);
            }
            else if(page==Page.Plan)
            {
                Stat(0,"Seçili hedef",pin>=0?Catalog.All[pin].Name:Catalog.Get(focus).Name);
                Stat(1,"Tamamlanan işler",Book.made.ToString());
                if(pin>=0 && Press(x+12,y+378,164,42,"Hedefi göster"))Browse(Page.Plan,(Ware)pin);
            }
            else if(page==Page.Store)
            {
                Stat(0,"Depoda",Total(Book.stock)+" adet");
                Stat(1,"Satışta",Total(Book.shelf)+" adet");
                Stat(2,"Çanta",Ores.Bag.Weight/1000+" / "+Ores.Bag.Capacity/1000+" kg");
                if(Press(x+11,y+431,165,44,"Depoya aktar",true,!Outside,17))
                    Report(DepositCargo()?"Çantadaki malzemeler depoya aktarıldı.":"Aktarılacak yük yok veya depo dolu.");
            }
            else
            {
                Stat(0,"Raf satışları",Book.receipts+" g.");
                Stat(1,"Tedarik gideri",Book.expenses+" g.");
                Stat(2,"Net nakit akışı",(Book.receipts-Book.expenses)+" g.");
                Label(x+14,y+432,161,"Yalnız defterdeki",muted,16);
                Label(x+14,y+454,161,"işlemler sayılır.",muted,16);
            }
        }
        string RowNote(Item item)
        {
            int count=Book.Count(item.Id);
            if(page==Page.Requests)return Book.Demand(item.Id,hud.Clock.Day)<0?"Teslim edildi":"Teklif   "+MarketPrice(item.Id,true)+" gümüş";
            if(page==Page.Merchant)return item.Value+" gümüş   /   adet";
            if(page==Page.Shelf)return "Rafta  "+Book.Offered(item.Id)+"     •     "+(Book.Demand(item.Id,hud.Clock.Day)>=0?"Özel teklif":MarketPrice(item.Id)+" gümüş");
            if(page==Page.Store)return "Depo  "+count+"     /     Çanta  "+Ores.Bag.Amount(item.Id);
            if(item.Supplied)return "Depo  "+count+"     •     Tüccar";
            if(item.Group==7)return "Depo  "+count+"     /     Çanta  "+Ores.Bag.Amount(item.Id);
            return "Depo  "+count+"     •     "+(Book.Ready(item.Id)?"Üretilebilir":item.Source);
        }
        void BookList(float x,float y)
        {
            string title=page==Page.Catalog?Catalog.Groups[group]:page==Page.Plan?"Hedef seç":pages[(int)page];
            Label(x+15,y+8,235,title,linen,21,Face.Book);
            Label(x+230,y+12,67,entries.Count+" kayıt",muted,15,Face.Hud,Right);
            if(entries.Count==0)
            {
                Icon(25,x+86,y+110,140);
                Label(x,y+275,312,page==Page.Store?"Depon boş":"Satış rafı boş",gold,21,Face.Book,Center);
                Label(x,y+310,312,page==Page.Store?"Cevherleri E ile topla.":"Depodan ürün seçip rafa koy.",muted,17,Face.Book,Center);
                if(page==Page.Shelf && Press(x+38,y+368,236,42,"Depoya git"))Browse(Page.Store,focus);
                return;
            }
            for(int i=offset;i<entries.Count && i<offset+6;i++)
            {
                var id=entries[i];
                var item=Catalog.Get(id);
                float line=y+45+(i-offset)*68;
                var rect=new Rect(x+6,line,300,64);
                bool active=focus==id;
                if(active || rect.Contains(Event.current.mousePosition))Panel(rect.x,line,300,64,active?raised:paper);
                if(active)Panel(rect.x,line,3,64,gold);
                Icon(item.Icon,x+14,line+4,56);
                Label(x+83,line+4,203,item.Name,active?gold:linen,20,Face.Book);
                Label(x+83,line+33,214,RowNote(item),Book.Ready(id)?sage:muted,16);
                if(Book.pinned==(int)id)Gem(x+289,line+19,7,gold);
                if(GUI.Button(rect,GUIContent.none,GUIStyle.none)){focus=id;quantity=1;trail.Clear();}
            }
            if(entries.Count>6)
            {
                bool prev=Press(x+10,y+456,86,34,"Önceki",false,offset>0,16);
                bool next=Press(x+216,y+456,86,34,"Sonraki",false,offset+6<entries.Count,16);
                Label(x+100,y+461,112,(offset/6+1)+" / "+((entries.Count+5)/6),gold,16,Face.Hud,Center);
                if(prev||next){offset+=prev?-6:6;focus=entries[offset];}
            }
            else if(page==Page.Catalog && trail.Count>0 && Press(x+10,y+455,292,35,"Geri   /   "+Catalog.Get(trail.Peek()).Name))
                Browse(Page.Catalog,trail.Pop());
        }
        void DetailTop(Item it,float x,float y)
        {
            Panel(x+16,y+16,161,161,hairline);
            Icon(it.Icon,x+18,y+18,157);
            for(int side=0;side<=1;side++)for(int top=0;top<=1;top++)
            {
                Panel(x+16+side*145,y+16+top*160,16,1,gold);
                Panel(x+16+side*160,y+16+top*145,1,16,gold);
            }
            Label(x+196,y+18,258,Catalog.Groups[it.Group].ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")),gold,15,Face.Book);
            Label(x+195,y+39,274,it.Name,linen,28,Face.Book);
            int price=MarketPrice(it.Id);
            string deal=price>it.Value?"   •   +"+(price-it.Value)+" sabah yediye dek":"    /    "+(it.Supplied?"alış":"satış");
            Label(x+196,y+86,278,price+" gümüş"+deal,gold,19,Face.Prose);
            Label(x+196,y+119,278,"Depo   "+Book.Count(it.Id)+"       Raf   "+Book.Offered(it.Id),muted,17);
            Label(x+196,y+145,278,it.Minutes>0?it.Source+"    •    "+it.Minutes+" dk":it.Source,muted,16);
            Panel(x+18,y+192,430,1,hairline);
        }
        void Recipe(Item it,float x,float y)
        {
            if(it.Inputs.Length==0)
            {
                Label(x+19,y+212,422,it.Supplied?"TÜCCARDAN TEMİN":"MADEN BÖLGESİ",gold,15,Face.Book);
                Label(x+18,y+253,423,it.Source,linen,23);
                Label(x+18,y+300,428,it.Supplied?"Alınan malzemeler doğrudan depoya gider.":"Damara yaklaş ve kazmayla üç kez vur.",muted,18,Face.Prose);
                Label(x+18,y+329,428,it.Supplied?"Bu malzeme satış rafına konamaz.":"Her yük 3 kg. Atölyede depoya aktar.",muted,18,Face.Prose);
                if(Press(x+18,y+434,430,46,it.Supplied?"Tüccara git":"Depo ve çanta",true))
                    Browse(it.Supplied?Page.Merchant:Page.Store,it.Id);
                return;
            }
            Label(x+18,y+201,344,"GEREKENLER    /    Ayrıntı için malzemeyi seç",gold,15,Face.Book);
            Label(x+318,y+201,128,"Stok   /   Gerekli",muted,15,Face.Hud,Right);
            for(int j=0;j<it.Inputs.Length;j++)
            {
                var need=it.Inputs[j];
                var part=Catalog.Get(need.Id);
                int n=Book.Count(need.Id);
                float row=y+230+j*38;
                var box=new Rect(x+18,row,430,36);
                if(box.Contains(Event.current.mousePosition))Panel(x+18,row,430,36,raised);
                Icon(part.Icon,x+19,row+1,34);
                Label(x+66,row+3,245,part.Name,linen,18,Face.Book);
                Label(x+309,row+4,129,n+"    /    "+need.Units,n>=need.Units?sage:rust,18,Face.Hud,Right);
                if(GUI.Button(box,GUIContent.none,GUIStyle.none)){OpenPart(need.Id);return;}
            }
            bool ready=Book.Ready(it.Id);
            string action=Outside?"Atölyeye dön":!AtWork?"Önce işi bitir":!Book.Room(it.Id)?"Depo dolu":!ready?"Malzeme eksik":"Üret   /   "+it.Minutes+" dk";
            if(Press(x+18,y+439,143,42,Book.pinned==(int)it.Id?"Takibi bırak":"Takip et"))Pin(it.Id);
            if(Press(x+166,y+439,109,42,"Plan"))Browse(Page.Plan,it.Id);
            var p=Parcel.IsOre(it.Inputs[0].Id)?Book.oreStock.Peek(it.Inputs[0].Id):default;
            if(p.Valid)
            {
                int units=Book.mill.Output(p);
                Label(x+18,y+353,428,$"Saflık %{p.Percent}   •   Verim {p.Yield()} g   •   {units} adet",gold,18);
                if(units==0)Label(x+18,y+383,428,"2.000 g dolana kadar metal potada kalır.",muted,16,Face.Prose);
            }
            if(Press(x+280,y+439,168,42,action,true,ready && AtWork))CraftOrder(it.Id);
        }
        void Supply(Item it,float x,float y)
        {
            int max=(int)System.Math.Min(Ledger.Limit-Book.Count(it.Id),hud.Purse.Balance/it.Value);
            Label(x+18,y+211,430,"TEDARİK SİPARİŞİ",gold,15,Face.Book);
            Label(x+18,y+245,420,"Teslim yeri    /    Atölye deposu",linen,19);
            if(Press(x+18,y+295,60,44,"−",false,quantity>1,24))quantity--;
            Label(x+81,y+294,168,quantity+" adet",gold,25,Face.Hud,Center);
            if(Press(x+253,y+295,60,44,"+",false,quantity<max,24))quantity++;
            if(Press(x+323,y+295,124,44,"En fazla",false,max>0))quantity=max;
            Label(x+18,y+363,430,"Toplam    "+it.Value*quantity+" gümüş",linen,22);
            bool can=quantity<=max && !Outside;
            if(Press(x+18,y+435,430,45,Outside?"Atölyeye dön":can?"Satın al":"Bakiye veya depo yetersiz",true,can))
            {Buy(it.Id,quantity);quantity=1;}
        }
        void StoreItem(Item it,float x,float y)
        {
            bool listed=page==Page.Shelf;
            Label(x+18,y+207,430,listed?"SABİT FİYATLI SATIŞ":"STOK HAREKETİ",gold,15,Face.Book);
            Label(x+18,y+251,430,listed?"Alıcı    /    Gezgin tüccar":"Çantada    "+Ores.Bag.Amount(it.Id)+" adet",linen,21);
            Label(x+18,y+292,430,listed?"Yalnız raftaki ürünler satılır.":"Raftaki ürünler üretimde kullanılmaz.",muted,18,Face.Prose);
            Label(x+18,y+323,430,listed?"Gelir doğrudan kesene eklenir.":it.Supplied?"Sarf malzemesi yalnızca üretimde kullanılır.":"Tüccara satmak için ürünü rafa taşı.",muted,17,Face.Prose);
            if(!listed && Parcel.IsOre(it.Id) && Press(x+18,y+370,430,40,"Çantaya 1 cevher al",false,!Outside && Book.Count(it.Id)>0))
            {
                bool ok=Book.WithdrawOre(it.Id,Ores.Bag);
                Report(ok?"Cevher çantaya alındı.":"Çantada 3 kg yer aç.",ok);
                RefreshBook();
            }
            if(!listed && it.Id==Ware.IronBar && Press(x+18,y+370,430,40,"Elle dövmek için çantaya 1 külçe al",false,!Outside && Book.Count(it.Id)>0))
                {bool ok=Book.WithdrawBar(Ores.Bag);Report(ok?"Demir külçesi çantada.":"Çantada yer aç.",ok);RefreshBook();}
            if(listed)
            {
                if(Press(x+18,y+435,175,45,"Depoya al",false,!Outside))Offer(it.Id,false);
                if(Book.Demand(it.Id,hud.Clock.Day)>=0)
                {
                    if(Press(x+200,y+435,248,45,"Özel teklifi gör",true))Browse(Page.Requests,it.Id);
                }
                else if(Press(x+200,y+435,248,45,"1 adet sat    /    "+MarketPrice(it.Id)+" g.",true,!Outside))SellOffer(it.Id);
            }
            else
            {
                if(Press(x+18,y+435,175,45,"Katalogda gör"))Browse(Page.Catalog,it.Id);
                if(Press(x+200,y+435,248,45,"1 adet rafa koy",true,!it.Supplied && !Outside && Book.Count(it.Id)>0))Offer(it.Id,true);
            }
        }
        void Requests(Item it,float x,float y)
        {
            int slot=entries.IndexOf(it.Id);
            if((uint)slot>=3)return;
            bool done=Book.Delivered(hud.Clock.Day,slot);
            Label(x+18,y+197,434,slot==0?"Pazar Kervanı":slot==1?GameIdentity.Current.guard.title:"Kale Levazımcısı",gold,29,Face.Hand);
            Label(x+18,y+249,430,done?"Teslim edildi":"1 adet   /   "+MarketPrice(it.Id,true)+" gümüş",done?sage:linen,25);
            Label(x+18,y+311,426,done?"Yeni talepler yarın gelecek.":"Talepler yalnız satış rafından karşılanır.",muted,18,Face.Prose);
            Label(x+18,y+345,426,"Teklife %25 prim dâhil. Küsurat hesaba katılmaz.",muted,16,Face.Prose);
            var graph=hud.Clock.Events.Relations;
            Party buyer=Fellowship.Buyer(slot);
            string standing=GameIdentity.NameFor(buyer)+"   "+ReputationText(graph.Value(buyer,Party.Smith));
            bool known=graph.Preview(slot);
            Label(x+18,y+387,430,standing+(known?"    •    Yarın   "+Catalog.Get(Ledger.Request(hud.Clock.Day+1,slot)).Name:
                "    •    Yarınki talep henüz bilinmiyor"),known?sage:gold,17,Face.Prose);
            if(Press(x+18,y+435,162,45,"Planı incele"))Browse(Page.Plan,it.Id);
            if(done || Outside)return;
            if(Book.Offered(it.Id)>0)
            {
                if(Press(x+187,y+435,261,45,"Raftan teslim et",true))DeliverOffer(it.Id);
            }
            else if(Press(x+187,y+435,261,45,"Depodan rafa koy",true,Book.Count(it.Id)>0))Offer(it.Id,true);
        }
        void Plan(Item it,float x,float y)
        {
            var missing=Book.Shortages(it.Id,planSteps);
            int cost=Book.BasketCost(missing);
            Label(x+18,y+202,430,Total(missing)>0?"1 ADET İÇİN EKSİK HAMMADDE":"ÜRETİM SIRASI",gold,15,Face.Book);
            int j=0;
            foreach(var raw in Catalog.All)
            {
                int n=missing[(int)raw.Id];
                if(n==0)continue;
                float row=y+233+j++*31;
                Label(x+18,row,230,n+" × "+raw.Name,linen,18,Face.Book);
                Label(x+214,row+1,232,raw.Supplied?(raw.Value*n)+" g.":raw.Source,raw.Supplied?gold:rust,16,Face.Hud,Right);
            }
            if(j==0)Label(x+18,y+258,430,Book.Ready(it.Id)?"Üretime hazır.":"Hammadde tamam. Önce ara parçaları üret.",sage,18,Face.Prose);
            if(j>0)Label(x+18,y+393,430,"Çanta ve satış rafı hesaba katılmaz.",muted,16,Face.Prose);
            else
            {
                var next=Catalog.Get(planSteps[0]);
                int minutes=0;
                foreach(var step in planSteps)minutes+=Catalog.Get(step).Minutes;
                Label(x+18,y+303,418,"Kalan   /   "+planSteps.Count+" adım   •   "+minutes+" dk",gold,18);
                Label(x+18,y+340,418,"Sırada   /   "+next.Name,linen,22,Face.Book);
                if(!AtWork)Label(x+18,y+388,430,Outside?"Atölyeye dön.":"Devam eden ocak veya örs işini bitir.",rust,17,Face.Prose);
            }
            if(Press(x+18,y+436,172,45,"Tarife dön"))Browse(Page.Catalog,it.Id);
            if(j==0)
            {
                var next=Catalog.Get(planSteps[0]);
                int before=Book.Count(it.Id);
                if(Press(x+196,y+436,252,45,"Üret    /    "+next.Minutes+" dk",true,AtWork && Book.Ready(next.Id))
                    && CraftOrder(next.Id))
                {
                    if(next.Id==it.Id && Book.Count(it.Id)>before)Browse(Page.Store,it.Id);
                }
            }
            else if(Press(x+196,y+436,252,45,cost>0?"Malzemeleri al   /   "+cost+" g.":"Cevher gerekli",true,cost>0 && !Outside))
            {
                bool ok=Book.SupplyPlan(it.Id,hud.Purse);
                Report(ok?"Sarf malzemeleri alındı.    /    −"+cost+" gümüş":"Yetersiz gümüş veya depo sınırı.",ok);
            }
        }
        public void LedgerView(float width,float height)
        {
            Prepare();
            float x=(width-1040)/2,y=(height-658)/2;
            Panel(0,0,width,height,new Color(.018f,.014f,.01f,.71f));
            Panel(x,y,1040,658,charcoal);
            Panel(x,y,1040,2,gold);
            Panel(x,y+657,1040,1,rule);
            Panel(x+15,y+619,1010,1,hairline);
            Gem(x+33,y+36,17,gold);Gem(x+33,y+36,11,charcoal);Gem(x+33,y+36,5,gold);
            Label(x+58,y+14,Story?158:345,"Usta Defteri",linen,28,Face.Book);
            if(Story && Press(x+227,y+16,105,36,"Günlük",false,true,16)){ShowSheet(Sheet.Journal);return;}
            Label(x+340,y+22,242,$"Gün {hud.Clock.Day}    /    {hud.Clock.Hour:00}.{hud.Clock.Minute:00}     •     "+(Outside?"Cadia":"Atölye"),muted,18);
            if(Press(x+591,y+16,147,36,promisesOpen?"Deftere dön":"Sözlerim",promisesOpen,true,17))
            {
                if(promisesOpen)promisesOpen=false;
                else OpenPromises();
                return;
            }
            Label(x+748,y+20,145,hud.Purse.Balance+" gümüş",gold,20,Face.Hud,Right);
            if(Press(x+913,y+16,110,36,"Kapat   B",false,true,16)){OpenLedger(false);return;}
            if(promisesOpen){PromisesPage(x,y);return;}
            for(int i=0;i<pages.Length;i++)
                if(Press(x+16+i*145,y+68,141,41,pages[i],i==(int)page))
                {
                    trail.Clear();
                    Browse((Page)i,i==(int)Page.Plan && Book.pinned>=0?(Ware)Book.pinned:focus);
                }
            float top=y+121;
            if(page==Page.Mining)
            {
                MiningBook(x+16,top);
                string help=Underground>=0?"Sandık girişte. Arabaya erişmek için galeriden çık.":
                    Outside?"J ile çek veya bırak. Arabayı atölye kapısına park ederek içeriden boşalt.":"Öne aldığın yük önce işlenir. Ocak payı yalnızca elle eritmede kullanılır.";
                Label(x+20,y+626,994,Time.unscaledTime<receiptUntil?receipt:help,Time.unscaledTime<receiptUntil?gold:muted,16,Face.Prose);
                return;
            }
            Panel(x+16,top,188,498,paper);
            Panel(x+214,top,312,498,new Color(.042f,.033f,.026f));
            Panel(x+536,top,488,498,paper);
            BookMenu(x+16,top);
            BookList(x+214,top);
            if(entries.Count>0)
            {
                float right=x+547;
                var item=Catalog.Get(focus);
                DetailTop(item,right,top);
                if(page==Page.Catalog)Recipe(item,right,top);
                else if(page==Page.Merchant)Supply(item,right,top);
                else if(page==Page.Plan)Plan(item,right,top);
                else if(page==Page.Requests)Requests(item,right,top);
                else StoreItem(item,right,top);
            }
            else if(Story && !tale.quiet && !tale.readEnding)
            {
                Icon(Catalog.Get(Chapter<8?Ware.Dagger:Ware.LongSword).Icon,x+713,top+58,134);
                Label(x+558,top+209,440,Chapter<8?"Babanın notu":"Ustanın notu",gold,36,Face.Hand,Center);
                string hint1=Chapter<8?"Çantandaki yük seninle gelir.":"Uzun kılıç için bakır ve demir topla.";
                string hint2=Chapter<8?"Depodaki malzeme atölyede kalır.":"Çantandakileri depoya aktardıktan sonra planı aç.";
                if(page==Page.Store && Chapter<8)
                    hint2=Chapter==1?"B ile kapat. Eren’e yaklaş ve R ile konuş.":"Depo atölyede kalır. İlk demiri çantanda tut.";
                Label(x+559,top+291,440,hint1,linen,22,Face.Prose,Center);
                Label(x+559,top+327,440,hint2,muted,18,Face.Prose,Center);
                if(Press(x+650,top+384,260,44,Chapter<8?"Günlüğü oku":"Kılıç planını aç",true))
                {
                    if(Chapter<8)ShowSheet(Sheet.Journal);
                    else Browse(Page.Plan,Ware.LongSword);
                }
            }
            else
            {
                Icon(30,x+713,top+92,134);
                Label(x+547,top+242,466,"Ustanın notu",gold,35,Face.Hand,Center);
                Label(x+547,top+301,466,"İlk iş için ahşap kalkanı dene.",linen,29,Face.Hand,Center);
                if(Press(x+650,top+375,260,44,"Malzeme planını aç",true))Browse(Page.Plan,Ware.Round);
            }
            string hint=Outside?"Vadi   /   İnceleme açık. Üretim ve ticaret için atölyeye dön.":"Cevherlerini Depo ve çanta bölümünden aktar. Üretim, oyun saatini ilerletir.";
            if(page==Page.Plan && !Outside)hint="Tüccar yalnızca odun, kömür, deri ve kumaş satar. Madenleri kendin çıkar.";
            if(Story && !tale.quiet && page==Page.Store && !Outside)
            {
                if(Chapter==1)hint="Önce siparişini öğren. B ile kapat, Eren’e yaklaş ve R ile konuş.";
                else if(Chapter<8)hint="Eren’in hançeri için demiri çantanda tut. Yerdeki cevheri E ile al, ocakta F ile erit.";
                else if(Chapter==9)hint="Depoya aktar, sonra Üretim planı sekmesinden uzun kılıcı seç.";
                else if(Chapter==10)hint="Uzun kılıcı rafa koy ve Satış rafı sekmesini aç.";
            }
            if(page==Page.Merchant && !Outside)hint="Madenler tüccardan satın alınamaz. Cevher kaynaklarını katalogda bulabilirsin.";
            if(page==Page.Requests && !Outside)hint="Günün üç talebi gece yarısında yenilenir. Üretirken süreyi hesaba kat.";
            var local=CityCalendar.ForIssue(CityCalendar.IssueAt(hud.Clock.Events.Minute));
            if(local.Extra>0 && (page==Page.Shelf || page==Page.Requests))hint=local.Title+"    •    "+Catalog.Get(local.Product).Name+" satışına sabah yediye kadar "+local.Extra+" gümüş eklenir.";
            Label(x+20,y+626,862,Time.unscaledTime<receiptUntil?receipt:hint,Time.unscaledTime<receiptUntil?gold:muted,16,Face.Prose);
            Label(x+847,y+626,170,"CADIA    /    "+Cadia.Build,gold,15,Face.Hud,Right);
        }
    }
}
