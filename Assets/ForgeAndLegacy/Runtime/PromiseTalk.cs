using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        PersonalWork personal=>hud.Clock.Personal;
        long minuteNow=>hud.Clock.Events.Minute;
        bool workTalk,quoting;
        Terms proposed;
        Pledge proposal;
        string needLine,workTitle,feeLabel,deadlineLabel,wageLabel,askHigh,consequence;

        static string Goods(Ware item,int count)=>count+" × "+Catalog.Get(item).Name;
        static string Pay(int amount)=>amount==0?"Bedelsiz":amount+" gümüş";
        static string Recollection(PersonalMemory p)
        {
            if(!p.HasHistory)return null;
            switch(p.Last.what)
            {
                case Impression.Overpriced:
                    return p.id==10?"Bana iki katını söyledin. Ben de kervanı başka tezgâha sürdüm.":
                        "Geçen sefer iki katını istedin. O fiyatı unutmadım.";
                case Impression.Missed:
                    return p.id switch
                    {
                        8=>"Tan tezgâhta seni bekledi. Çocuğa söz verirken beni bir daha böyle zor durumda bırakma.",
                        9=>"Vardiya boşuna bekledi. Taş bekler, yevmiye beklemez.",
                        10=>"Araba senin malın olmadan kalktı. Bir daha sana göre yola çıkmam.",
                        23=>"O gün adamları paydosa yolladım. Sözünü tutmadın, yükü bize kaldı.",
                        25=>"Söz verdiğin saat geçti. Nöbeti başkasının malzemesiyle tuttum.",
                        _=>"O gün seni bekledim. Yeni bir iş verirsem önce eskisini hatırlarım."
                    };
                case Impression.Helped:
                    return p.id switch
                    {
                        8=>"Para almadığını Tan’a anlattım. İyi ustalığın bir yanı da bu.",
                        9=>"O gün para almadın. Ocağa dönebildik. Bunu unutmam, usta.",
                        10=>"Gümüşü keseme geri koydun. O satırı defterden silmem.",
                        23=>"Vardiyadan tek akçe istemedin. Herkesin payı evine gitti.",
                        25=>"Nöbet harçlığım cebimde kaldı. İyiliğini hatırlıyorum.",
                        _=>"Geçen işte benden bir akçe almadın. O iyiliğin hâlâ aklımda."
                    };
                default:
                    return p.id switch
                    {
                        8=>"Son işin vaktinde yetişti. Babanın ocağına yakışan da bu.",
                        9=>"Sözünü tuttun. Adamlar işbaşı yaptı, ben de rahat uyudum.",
                        10=>"Son yükün tam vaktinde geldi. Seninle yola çıkılır.",
                        23=>"Geçen sefer paydos çalmadan iş bitti. Sözünün eriymişsin.",
                        25=>"Sicile teslim saatini de yazdım. Bir dakika bile geç kalmadın.",
                        _=>p.trust<0?"Son sözünü tuttun. Eski gecikmeyi de unutmadım.":"Son işin tam vaktinde geldi. Sözüne güvenebilirim."
                    };
            }
        }

        void DiscussWork()
        {
            var who=roster[speaker];
            var state=personal[speaker];
            personal.Hear(speaker,true,minuteNow);
            workTalk=true;quoting=false;
            proposal=state.order.Open?state.order:personal.Offer(who,hud.Clock.Events);
            workTitle=state.order.Open?"Verdiğin söz":"Bir ricam var";
            if(!proposal.Open)
            {
                workTitle="Şimdilik işim yok";
                needLine=Recollection(state)??"Bugünlük bir eksiğim yok.";
                deadlineLabel="Yeniden uğra    ·    "+DateOf(state.available);
                return;
            }
            needLine=state.Repeat?who.work.later:who.work.want;
            if(!state.order.Open)
            {
                var world=hud.Clock.Events;
                var city=CityCalendar.ForIssue(CityCalendar.IssueAt(minuteNow));
                if(state.trust<0)needLine+=" Bu sefer daha erken isterim.";
                else if(state.trust>=10)needLine+=" Emeğine biraz fazla ayırdım.";
                else if(speaker==8 && world.News.Town.SmithHeard)needLine+=" Eren sana kefil oldu, altı saat daha beklerim.";
                else if(speaker==9 && world.News.Town.MinerHeard)needLine+=" Eren senden iyi bahsetti. Altı saat daha beklerim.";
                else if((speaker==10 || speaker==23) && city.Story==MarketStory.QuayFight)
                    needLine+=" İskele karıştı. Bu kez erkenden yetişmeli.";
                else if(speaker==25 && bridgeTopic==StreetTopic.Missing)
                    needLine+=" Köprüde işler karışık. Çabuk olsun.";
            }
            deadlineLabel="Son teslim    ·    "+DateOf(proposal.due);
            feeLabel=Goods(proposal.item,proposal.amount)+"    ·    "+Pay(proposal.payment);
            wageLabel="Söz ver    ·    "+Pay(proposal.payment);
            askHigh="İki katını iste    ·    "+Pay(proposal.payment*2);
        }

        void ChooseTerms(Terms terms)
        {
            proposed=terms;
            quoting=true;
            consequence=terms switch
            {
                Terms.Double=>"Bu ücret bütçesini aşıyor. İşten vazgeçecek ve sana olan güveni sarsılacak.",
                Terms.Gift=>"Malzemeyi sen karşılayacaksın. Teslimde para almayacaksın. Sözünü tutamazsan seni beklemiş olacak.",
                _=>"Ücreti teslimde alacaksın. Süreyi geçirirsen bu iş kapanacak ve sana duyduğu güven azalacak."
            };
        }

        void ConfirmWork()
        {
            if(!workTalk || !quoting)return;
            var who=roster[speaker];
            var offer=personal.Offer(who,hud.Clock.Events);
            if(!offer.Open || offer.accepted!=proposal.accepted || offer.payment!=proposal.payment ||
               offer.due!=proposal.due || offer.item!=proposal.item || offer.amount!=proposal.amount ||
               !personal.Commit(who,hud.Clock.Events,proposed)){DiscussWork();return;}
            int slot=shop.Find(speaker);
            if(slot>=0)shop.Dismiss(slot,minuteNow,true);
            var state=personal[speaker];
            if(state.order.Open)
            {
                var job=state.order;
                Remember(who.name+" için söz verdim. "+Goods(job.item,job.amount)+" · "+Pay(job.payment)+
                    ". Son teslim "+DateOf(job.due)+". Atölyede Usta Defteri’nden göndereceğim.");
                Tell("Söz verdin    ·    B ile Usta Defteri’ni aç, Sözlerim’e bak.");
            }
            else Remember(who.name+" iki kat ücreti duyunca işten vazgeçti.");
            DiscussWork();
        }

        void WorkDialogue(float x,float y)
        {
            var state=personal[speaker];
            bool offered=proposal.Open && !state.order.Open;
            Fit(x,y+163,516,33,quoting?"Son kararın mı?":workTitle,gold,21,Face.Book,Center);
            Fit(x+4,y+198,508,91,quoting?consequence:needLine,linen,22,Face.Prose,Center);
            if(proposal.Open)
            {
                Panel(x,y+299,516,89,raised);
                Icon(Catalog.Get(proposal.item).Icon,x+12,y+307,72);
                string details=quoting?Goods(proposal.item,proposal.amount)+"    ·    "+
                    Pay(proposed==Terms.Gift?0:proposed==Terms.Double?2*proposal.payment:proposal.payment):feeLabel;
                Fit(x+98,y+306,407,37,details,linen,21,Face.Book);
                Fit(x+98,y+346,407,31,deadlineLabel,gold,18);
            }
            if(quoting)
            {
                Fit(x+5,y+397,506,74,proposed==Terms.Double?"Sipariş alınmayacak.":Hint("Ürünü atölyede depoya koy. B ile Sözlerim’i aç ve teslim et."),muted,19,Face.Prose,Center);
                if(Press(x,y+486,516,45,proposed==Terms.Double?"Yine de iki katını iste":proposed==Terms.Gift?"Bedelsiz yapacağıma söz veriyorum":"Anlaştık, söz veriyorum",true))
                    {ConfirmWork();return;}
            }
            else if(offered)
            {
                if(Press(x,y+406,516,49,wageLabel,true)){ChooseTerms(Terms.Standard);return;}
                if(Press(x,y+467,199,46,"Benden olsun")){ChooseTerms(Terms.Gift);return;}
                if(Press(x+209,y+467,307,46,askHigh)){ChooseTerms(Terms.Double);return;}
            }
            else
            {
                if(!proposal.Open)Fit(x,y+305,516,60,deadlineLabel,gold,20,Face.Book,Center);
                Fit(x+8,y+394,500,121,proposal.Open?Hint("Atölyede ürünü depoya koy. B ile Usta Defteri’ni aç ve Sözlerim’den teslim et. Raftaki ürünleri önce depoya geri al."):"Yeni bir söz vermeden sohbet edebilirsin.",muted,20,Face.Prose,Center);
            }
            Panel(x,y+547,516,1,rule);
            if(Press(x,y+559,254,40,quoting?"Ücreti değiştir":"Sohbete dön"))
            {
                if(quoting)quoting=false;
                else {workTalk=false;BeginTalk(false);}
                return;
            }
            if(Press(x+262,y+559,254,40,"Hoşça kal    Esc"))ShowSheet(Sheet.None);
        }
    }
}
