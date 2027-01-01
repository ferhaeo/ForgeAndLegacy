using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        ShopVisits shop=>hud.Clock.Shop;
        int guestSlot=-1;
        bool exitAfterClose;
        AudioClip doorBell;
        static readonly string[] passers={"Gezgin","Kervancı","Taş ustası","Yolcu","Seyis","Muhafız"};
        static readonly string[] inquiries={
            "“Yola çıkmadan bir eksiğimi tamamlayayım dedim. Elinde var mı?”",
            "“Kervan çok beklemez. Aradığım parça sende bulunur mu?”",
            "“Taş ocağından buraya kadar geldim. Elinde hazırı var mı usta?”",
            "“Yol üstünde senin adını verdiler. Bir de sana sorayım dedim.”",
            "“Atları hana bıraktım, fazla vaktim yok. Elinde var mı?”",
            "“Nöbetim başlamadan dönmeliyim. Hazır malın var mı usta?”"};
        string VisitorName(ShopGuest guest)=>guest.Stranger?passers[guest.appearance]:roster[guest.local].name;
        static bool BeyondShop(Vector3 position)=>(position-Cadia.Door).sqrMagnitude>144;
        void CheckShopDistance()
        {
            if(!shop.open && shop.away==Outside)return;
            bool wasOpen=shop.open;
            shop.SetAway(Outside,Underground>=0 || Outside && BeyondShop(Position),minuteNow);
            if(wasOpen && !shop.open)Tell("Atölyeden uzaklaştın. Dükkân kapandı.");
        }
        bool CanGreet=>captured && !Isometric && !Hitched && Underground<0 && !flying && !Blocked;
        bool AtShopSign=>CanGreet && room.AimedAtBoard(view,Outside);
        int CustomerInView()=>CanGreet && !Outside && shop.open?room.LookAtGuest(view,shop,minuteNow):-1;
        bool UseShop()
        {
            if(AtShopSign)
            {
                if(shop.Count>0)AskToClose(false);
                else if(shop.open){shop.Close();Tell("Dükkânı kapattın");Sound("Cloth");}
                else
                {
                    shop.Open(minuteNow);
                    Tell(Outside?"Dükkân açık. İçeri girip müşterileri karşıla.":"Dükkân açık. Zili duyunca kapıya bak.");
                    Sound("Cloth");
                }
                return true;
            }
            int slot=CustomerInView();
            if(slot<0)return false;
            guestSlot=slot;
            ShowSheet(Sheet.Customer);
            room.FrameGuest(view,slot);
            return true;
        }
        void AskToClose(bool exit)
        {
            exitAfterClose=exit;
            ShowSheet(Sheet.Closing);
        }
        void CloseForDay()
        {
            shop.Close();
            ShowSheet(Sheet.None);
            Tell("Müşterileri uğurladın. Dükkân kapalı.");
            if(exitAfterClose)Travel();
        }
        void ClosingPage(float width,float height)
        {
            float x=(width-558)/2,y=(height-246)/2;
            Panel(0,0,width,height,dialogueShade);
            Panel(x,y,558,246,dialogueGround);
            Panel(x,y,558,2,gold);
            Fit(x+28,y+17,502,54,"İçeride müşteri var",gold,34,Face.Menu);
            Fit(x+28,y+74,500,78,"Dükkânı kapatırsan bekleyenler ayrılacak. Daha önce söz verdiğin işler devam eder.",linen,22);
            if(Press(x+28,y+174,292,46,exitAfterClose?"Uğurla, kapat ve çık":"Uğurla ve kapat",true)){CloseForDay();return;}
            if(Press(x+334,y+174,194,46,"Vazgeç    Esc"))ShowSheet(Sheet.None);
        }
        void ShopFrame()
        {
            CheckShopDistance();
            room.DisplayShop(shop,hud.Clock.Elapsed/2,Outside,Position);
            if(shop.ring>=0)
            {
                RingDoor();
                Tell(VisitorName(shop.guests[shop.ring])+" içeri girdi. Yaklaş ve R ile konuş.");
            }
            else if(shop.callout>=0)
                Tell(VisitorName(shop.guests[shop.callout])+"   “Usta, bir bakar mısın?”");
            else if(shop.walkedOut && Time.unscaledTime>=noticeTime)Tell("Bekleyen bir müşteri ayrıldı.");
            shop.ClearSignals();
        }
        void RingDoor()
        {
            if(Testing || !effect)return;
            if(!doorBell)
            {
                // A small brass bell struck twice by the door latch.
                const int rate=22050;
                var samples=new float[rate];
                for(int i=0;i<samples.Length;i++)
                {
                    float t=i/(float)rate;
                    samples[i]=Clink(t)+(t>.113f?.43f*Clink(t-.113f):0);
                }
                doorBell=AudioClip.Create("Kapı zili",rate,1,rate,false);
                doorBell.SetData(samples,0);
            }
            effect.PlayOneShot(doorBell,.44f);
        }
        static float Clink(float t)=>Mathf.Min(1,t*780)*Mathf.Exp(-6.4f*t)*
            (.38f*Mathf.Sin(5547*t)+.18f*Mathf.Sin(13177*t)+.13f*Mathf.Sin(20537*t));

        // This is the existing shelf sale. Only an explicit click can hand over the piece.
        bool ServeTraveller()
        {
            if(sheet!=Sheet.Customer || guestSlot<0 || !shop.open || Outside)return false;
            var guest=shop.guests[guestSlot];
            if(!guest.Stranger || guest.units!=1 || minuteNow<guest.arrived+3 || minuteNow>=guest.depart ||
               !guest.Present || guest.Interest(Book,minuteNow)!=Prospect.Interested || !SellOffer(guest.wanted))return false;
            shop.Dismiss(guestSlot,minuteNow,true);
            ShowSheet(Sheet.None);
            Tell(VisitorName(guest)+"   “Sağ ol usta.”    +"+Pay(MarketPrice(guest.wanted)));
            Sound("Ring",.23f);
            return true;
        }
        void CustomerPage(float width,float height)
        {
            var g=shop.guests[guestSlot];
            var product=Catalog.Get(g.wanted);
            int stock=Book.Offered(g.wanted);
            var interest=g.Interest(Book,minuteNow);
            string reaction=interest switch {
                Prospect.Interested=>g.Stranger?"“Tam aradığım gibi. Söylediğin fiyata alırım usta.”":"“Raftaki işçiliği beğendim. Benim için bir sipariş alır mısın?”",
                Prospect.TooDear=>"“Elin iyiymiş usta, ama bu fiyata kesem yetmez.”",
                _=>stock>0?"“Buradakiler yetmiyor. Başka var mı elinde?”":
                    Book.Count(g.wanted)>0?"“Rafta göremedim. Depoda kalmış olabilir mi?”":inquiries[g.appearance]
            };
            if(!g.Stranger && interest==Prospect.Missing)
            {
                var work=roster[g.local].work;
                reaction="“"+(personal[g.local].Repeat?work.later:work.want)+"”";
            }
            float x=width-610,y=height/2-286,a=x+30;
            Panel(0,0,width,height,new Color(.018f,.012f,.006f,.13f));
            Panel(x-6,y+7,580,572,dialogueShade);
            Panel(x,y,574,572,dialogueGround);
            Panel(x,y,574,2,gold);
            Panel(a,y+110,514,1,rule);
            Fit(a,y+18,514,26,g.Stranger?"YOLDAN GEÇEN BİRİ":roster[g.local].job.ToUpper(GameIdentity.Turkish),gold,16,Face.Book);
            Fit(a,y+42,514,60,VisitorName(g),linen,42,Face.Menu);
            Icon(product.Icon,a,y+133,94);
            Fit(a+113,y+122,396,47,g.units>1?Goods(g.wanted,g.units):product.Name,linen,28,Face.Book);
            Fit(a+113,y+171,396,37,(g.Stranger?"Kesemde ":"Bu işe ayırdığım ")+Pay(g.budget)+" var.",gold,20);
            Fit(a,y+233,514,78,reaction,linen,24);
            Panel(a,y+319,514,1,rule);
            Fit(a,y+326,514,42,stock==0?"Satış rafında yok":"Rafta "+stock+" adet   ·   Tanesi "+Pay(CityCalendar.Price(minuteNow,g.wanted,false)),muted,19);
            Fit(a,y+365,514,39,g.delayed?"Biraz daha beklemeyi kabul etti.":"Yaklaşık "+(g.depart-minuteNow)+" dakika daha bekleyebilir.",gold,18);
            if(!g.Stranger)
            {
                if(Press(a,y+417,514,44,"Siparişi konuş",true)){MeetMember(g.local);DiscussWork();return;}
            }
            else if(interest==Prospect.Interested)
            {
                if(Press(a,y+417,514,44,"Raftan sat    ·    "+Pay(MarketPrice(g.wanted)),true)){ServeTraveller();return;}
            }
            else if(Press(a,y+417,514,44,stock>0?"Satış rafını incele":Book.Count(g.wanted)>0?"Depoya bak":product.Minutes>0?"Üretim planına bak":"Ürün kataloğuna bak",true))
            {
                ShowSheet(Sheet.None);
                Browse(stock>0?Page.Shelf:Book.Count(g.wanted)>0?Page.Store:product.Minutes>0?Page.Plan:Page.Catalog,g.wanted);
                OpenLedger(true);
                return;
            }
            if(Press(a,y+475,246,42,"Biraz bekler misin?",false,!g.delayed))
            {
                shop.Extend(guestSlot,minuteNow);
                ShowSheet(Sheet.None);
                Tell("“Peki usta, bir çeyrek saat daha beklerim.”");
                return;
            }
            if(Press(a+260,y+475,254,42,"Uğurla"))
            {
                shop.Dismiss(guestSlot,minuteNow,true);
                ShowSheet(Sheet.None);
                Tell("“Kolay gelsin usta.”");
                return;
            }
            Fit(a,y+524,514,32,"Esc    Konuşmaya ara ver",muted,16,Face.Hud,TextAnchor.MiddleCenter);
        }
    }
}
