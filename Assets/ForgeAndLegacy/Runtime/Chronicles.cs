using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        string RoadAccount()
        {
            var p=hud.Clock.Events.Pass;
            if(p.Blocked)return "Kaleye demir sevkiyatı durdu. Ambargonun bitmesine "+DurationOf(p.Remaining)+" kaldı. Kendi cevherimi taşıyabilirim.";
            if(p.Phase==EventPhase.Decision)return "Draven geçiş ücretine itiraz etti. İki hane anlaşamazsa kalenin demiri yedi gün bekler. Maden yolu halka açık.";
            return "Kaleye demir sevkiyatı serbest. Geçiş izni "+(p.Permit?"Ravencroft’ta.":"kalede.");
        }

        void Chronicles()
        {
            var world=hud.Clock.Events;
            var p=world.Pass;
            var graph=world.Relations;
            Heading(Lx,"Cadia kronikleri","Kuzeyde bekleyen demir");
            Art(0,Lx+Pw/2,226,209);
            var account=tale.notes.FindLast(m=>m.key?.StartsWith("road")==true);
            Entry(Lx,370,account!=null?"Eren’in anlattığı   ·   "+DateOf(account.minute):"Köprüdeki iki hane",
                account?.text??"Kaleye giden demir Draven’ın. Geçit için akçe isteyen ise Ravencroft.",117);
            if(edition==null)Entry(Lx,492,"Kâtibin ilanı","Henüz okumadım. Her sabah yedide dükkânın dışına asılır.",101);
            else Entry(Lx,492,"Okuduğum ilan   ·   "+CityCalendar.Date(edition.Day),
                edition.Head+(edition.HasLead?"   ·   "+edition.Local.Title:""),101);
            Entry(Lx,600,"Şimdi   ·   "+DateOf(world.Minute),RoadAccount(),127);
            if(PaperButton(Lx,738,202,"İlanı oku")){ShowSheet(Sheet.Press);return;}
            if(PaperButton(Lx+222,738,268,"Haber ve mektuplar",true)){ShowSheet(Sheet.Dispatches);return;}
            if(!graph.Pending)
            {
                Heading(Rx,"Geçit meselesi",p.Blocked?"Yükler bekliyor":p.Phase==EventPhase.Decision?"Sözümü verdim":"Yol açık");
                Art(7,Rx+Pw/2,238,263);
                Entry(Rx,438,"Atölyem",p.Blocked?"Ambargo yalnızca resmî sevkiyatı durdurdu. Kendi madenimi çıkarabilir, kılıç dövebilir ve dükkânda satabilirim.":
                    p.Phase==EventPhase.Decision?"Garnizondan yana oldum. Artık aynı meselede ikinci bir söz veremem.":"Kale ile yolun vekili arasında benden cevap bekleyen bir mesele yok.",144);
                Entry(Rx,596,"Kim ne duydu?","Söylentileri, makbuzlarımı ve tanıkların ifadelerini mektuplarımda bulabilirim.",121);
                if(PaperButton(Rx,738,Pw,"Mektuplarımı aç"))ShowSheet(Sheet.Dispatches);
                return;
            }
            if(offer==Deed.None)
            {
                Heading(Rx,"Geçit meselesi","Kime söz vereceğim?");
                Entry(Rx,253,"Görüşmelerin bitmesine "+DurationOf(p.Remaining),"Karışmak zorunda değilim. Bir yol seçersem önce sonuçlarını okuyacağım. Mührümü basana kadar söz vermiş sayılmam.",171);
                if(PaperButton(Rx,444,Pw,"Garnizonun itirazını destekle"))offer=Deed.Garrison;
                if(PaperButton(Rx,517,Pw,"Geçiş ücretini kabul et"))offer=Deed.Toll;
                if(graph.CanVouch)
                {
                    if(PaperButton(Rx,590,Pw,"İki haneye kefil ol"))offer=Deed.Accord;
                }
                else Fit(Rx,590,Pw,89,"Kefil olabilmem için önce bir satış ya da teslimat yapmam gerek.",brownInk,23);
                if(PaperButton(Rx,738,Pw,"Şimdilik bekle"))ShowSheet(Sheet.None);
                return;
            }
            bool peace=offer==Deed.Accord,castle=offer==Deed.Garrison;
            string choice=peace?"İki haneye kefil ol":castle?"Garnizonu destekle":"Geçiş ücretini kabul et";
            Heading(Rx,"Geçit meselesi",choice);
            Art(peace?8:castle?2:6,Rx+Pw/2,234,253);
            Fit(Rx,411,Pw,93,peace?"Yaptığım iş sayesinde kâtip sözümü dinleyecek.":castle?"Kalenin demiri için ücret alınmasına karşı çıkacağım.":"Vekil Orven’in geçiş hakkını tanıyacağım.",pen,24);
            string consequence=peace?"Valen bana daha çok güvenir. Haneler uzlaşır, sevkiyat sürer. Benden para alınmaz.":
                castle?"Draven’ın güvenini kazanırım, Ravencroft’un güvenini kaybederim. Süre dolunca ambargo başlar.":
                "Ravencroft’un güvenini kazanırım, Draven’ın güvenini kaybederim. Demir kaleye ulaşır.";
            Entry(Rx,518,"Bunu yaparsam",consequence,144);
            Fit(Rx,669,Pw,58,"Bir kez mühür basarsam geri alamam.",brownInk,22);
            if(PaperButton(Rx,738,171,"Vazgeç"))offer=Deed.None;
            else if(PaperButton(Rx+225,738,265,"Mührümü bas",true) && graph.Decide(offer))
            {
                Remember((peace?"İki haneye kefil oldum. ":castle?"Garnizonu destekledim. ":"Geçiş ücretini kabul ettim. ")+consequence);
                trustOffset=eventOffset=0;
                offer=Deed.None;
            }
        }

        void Letters()
        {
            var world=hud.Clock.Events;
            var desk=world.News;
            var reports=desk.Reports;
            Heading(Lx,"Kronikler","Haber ve mektuplar");
            if(PaperButton(Lx,740,Pw,"Kuzey yoluna dön")){OpenNews();return;}
            if(reports.Count==0)
            {
                Art(6,Lx+Pw/2,253,310);
                Fit(Lx,508,Pw,126,"Henüz haberci gelmedi.",pen,34,Face.Hand);
                Heading(Rx,"Haberin yolu","Kime ulaşır?");
                Entry(Rx,266,"Tanık","İlk hançeri teslim ettiğimde Eren, Usta Rauf’a haber gönderecek. Çarşıdaki bir satışın da tanığı olabilir.",167);
                Entry(Rx,468,"Makbuz","Usta Defteri’ndeki bir talebi karşılarsam makbuzu Aldren’e gönderebilir veya atölyede Kül’e gizlice bir suret verebilirim.",186);
                return;
            }
            const int rows=5;
            newsOffset=Mathf.Clamp(newsOffset,0,reports.Count-1);
            newsPage=newsOffset/rows;
            for(int i=0;i<rows;i++)
            {
                int offset=newsPage*rows+i;
                if(offset>=reports.Count)break;
                var item=reports[reports.Count-1-offset];
                float y=242+i*83;
                var b=new Rect(Lx,y,Pw,82);
                Fit(Lx,y,Pw,40,item.Title,newsOffset==offset?redInk:pen,29,Face.Book,TextAnchor.MiddleLeft,false);
                Fit(Lx,y+39,Pw,38,DateOf(item.At)+(desk.Open(item)?"    ·    Cevap bekliyor":""),brownInk,20);
                Panel(Lx,y+81,Pw,1,stroke);
                if(b.Contains(Event.current.mousePosition) || offset==newsOffset)Gem(Lx-10,y+22,5,redInk);
                if(GUI.Button(b,GUIContent.none,GUIStyle.none))newsOffset=offset;
            }
            if(newsPage>0 && PaperButton(Lx,669,180,"Daha yeni"))newsOffset=(newsPage-1)*rows;
            if((newsPage+1)*rows<reports.Count && PaperButton(Lx+277,669,213,"Daha eski",true))newsOffset=(newsPage+1)*rows;
            var story=reports[reports.Count-1-newsOffset];
            Heading(Rx,story.Witness+"  ·  "+DateOf(story.At),story.Title);
            Entry(Rx,244,"Bildiğim kadarıyla",Account(story),132);
            float gap=Mathf.Min(42,191f/Mathf.Max(1,story.Trail.Count));
            int iRow=0;
            foreach(var a in story.Trail)
            {
                string from=iRow==0 && story.Kind==NewsKind.Allegation?"Narin":GameIdentity.NameFor(a.From);
                float y=386+gap*iRow++;
                string impact=a.Change>0?"  ·  güven arttı":a.Change<0?"  ·  güven azaldı":"";
                Fit(Rx,y,Pw,gap,from+"  ›  "+GameIdentity.NameFor(a.To)+"   ·   "+ProofName(a.Evidence)+impact,pen,22,Face.Prose,TextAnchor.MiddleLeft,false);
            }
            long next=desk.NextFor(story);
            Fit(Rx,581,Pw,48,next==0?"Haberci yolda değil.":"Sonraki haber   ·   "+DateOf(next),brownInk,22);
            if(!desk.Open(story))
            {
                Fit(Rx,654,Pw,87,story.Decision!=0?"Bu belge hakkında kararımı verdim.":"Şu an benden cevap beklenmiyor.",brownInk,26,Face.Hand);
                return;
            }
            bool charge=story.Kind==NewsKind.Allegation,order=story.Kind==NewsKind.Order;
            Fit(Rx,637,Pw,85,"Kalan süre   ·   "+DurationOf(story.At+WorldEvents.Day-world.Minute)+"\n"+
                (order && Outside?"Gizli suret vermek için atölyeye dönmeliyim.":charge?"Sicil söylentiyi çürütebilir.":"Mühürlü makbuz Aldren’in güvenini artırır."),brownInk,22);
            if(PaperButton(Rx,738,order?236:Pw,charge?"Sicili karşılaştır":"Makbuzu gönder") && desk.Publish(story.Id))
                Remember(charge?"Narin’in sicilini karşılaştırmaları için gönderdim.":"Aldren’e mühürlü bir makbuz gönderdim.");
            else if(order && !Outside && PaperButton(Rx+245,738,245,"Kül’e suret ver",true) && desk.Disclose(story.Id,room.HunterSees(Position)))
            {
                Remember("Kül’e makbuzun bir suretini gizlice verdim.");
                newsOffset=newsPage=0;
            }
        }
    }
}