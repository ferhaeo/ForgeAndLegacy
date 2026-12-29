using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        int newsOffset,newsPage,seenRevision;
        NewsDesk previousDesk;
        string newsNotice="";
        float newsUntil;
        void OpenNews()
        {
            newsPage=newsOffset=0;
            seenRevision=hud.Clock.Events.News.Revision;
            ShowSheet(Sheet.News);
        }
        void NewsNotice(float w)
        {
            var desk=hud.Clock.Events.News;
            if(previousDesk!=desk)
            {
                previousDesk=desk;
                seenRevision=desk.Revision;
                newsUntil=0;
            }
            if(desk.Revision!=seenRevision)
            {
                seenRevision=desk.Revision;
                newsNotice=desk.LastHeadline;
                newsUntil=Time.unscaledTime+5;
            }
            if(newsUntil<=Time.unscaledTime || string.IsNullOrEmpty(newsNotice))return;
            Panel(w/2-216,79,432,37,ink);
            Panel(w/2-216,79,2,37,gold);
            Label(w/2-206,84,412,"P    /    "+newsNotice,gold,17,Face.Prose,Center);
        }

        static string ProofName(Evidence value)=>value switch {
            Evidence.Receipt=>"Mühürlü",Evidence.Witness=>"Tanık",Evidence.Correction=>"Düzeltme",_=>"Söylenti"
        };
        static string Account(Report r)=>r.Kind switch {
            NewsKind.Secret=>r.Observed?"Eren sureti gördü. İfadesi önce muhafızlara gidecek.":"Suret Kül’de. Bu alışverişi gören başka kimse yok.",
            NewsKind.Allegation=>r.Corrected?"Sicil doğrulandı. Demir kaybolmamış, ambargo yüzünden bekliyor.":"Draven’ın yüke el koyduğu söyleniyor. Narin’in kaydı incelenebilir.",
            NewsKind.Sale=>"Ela satışa tanık oldu. Aldren güvenini artırmak için imzalı makbuz bekliyor.",
            NewsKind.Order=>r.Decision!=0?"Teslimatın belgesi kullanıldı. Aynı kayıt yeniden verilemez.":
                "Kayıt için tek tercih yapabilirsin. Kül’e suret vermek alıcının güvenini riske atar.",
            NewsKind.Hunter=>"Eren ilk hançerini teslim aldı. Usta Rauf’a haber gönderdi.",
            _=>"Toplantıya katılan haneler kararı biliyor. Diğerleri haber bekliyor."
        };
        void NewsPanel(float w,float h)
        {
            float x=w/2-512,y=h/2-326,r=x+355;
            var world=hud.Clock.Events;
            var desk=world.News;
            var reports=desk.Reports;
            Panel(0,0,w,h,new Color(.015f,.012f,.008f,.73f));
            Panel(x,y,1024,652,charcoal);Panel(x,y,1024,2,gold);
            Label(x+27,y+13,300,"Haber Defteri",linen,32,Face.Book);
            Label(r,y+22,335,DateOf(world.Minute)+"    /    Yolda "+desk.Pending,gold,17);
            if(Press(x+682,y+16,173,38,"İlişkiler    U")){ShowSheet(Sheet.Relations);return;}
            if(Press(x+865,y+16,131,38,"Kapat    P")){ShowSheet(Sheet.None);return;}
            Panel(x+27,y+71,970,1,rule);
            Panel(x+331,y+92,1,526,hairline);
            Label(x+29,y+91,280,"HABERLER     /     "+reports.Count,gold,16);
            if(reports.Count==0)
            {
                Label(x+29,y+139,278,"Henüz haber ulaşmadı.",muted,18,Face.Prose);
                Label(r,y+124,593,"İlk haberi nasıl alırım?",linen,27,Face.Book);
                Label(r,y+196,612,"Raftan bir ürün sat veya Eren’e hançerini teslim et.",gold,20,Face.Prose);
                Label(r,y+244,612,"B ile Talepler’i açıp bir sipariş teslim edersen makbuzun sana kalır.",linen,18,Face.Prose);
                Label(r,y+276,612,"Makbuzu Aldren’e gönderebilir veya Kül’e gizlice suret verebilirsin.",linen,18,Face.Prose);
                Label(r,y+342,612,"Haberler oyun saatiyle yol alır. Defter açıkken zaman durur.",muted,17,Face.Prose);
                return;
            }
            const int rows=6;
            int pages=(reports.Count+rows-1)/rows;
            newsPage=Mathf.Clamp(newsPage,0,pages-1);
            newsOffset=Mathf.Clamp(newsOffset,0,reports.Count-1);
            for(int i=0;i<rows;i++)
            {
                int offset=newsPage*rows+i;
                if(offset>=reports.Count)break;
                var item=reports[reports.Count-1-offset];
                float v=y+130+70*i;
                if(Press(x+26,v,283,37,item.Title,newsOffset==offset,true,17))newsOffset=offset;
                Label(x+32,v+39,272,DateOf(item.At)+(desk.Open(item)?"    •    Karar açık":""),desk.Open(item)?gold:muted,15,Face.Prose);
            }
            if(Press(x+27,y+576,95,39,"Yeni",false,newsPage>0))newsOffset=--newsPage*rows;
            if(Press(x+213,y+576,95,39,"Eski",false,newsPage<pages-1))newsOffset=++newsPage*rows;
            Label(x+125,y+583,86,$"{newsPage+1} / {pages}",muted,16,Face.Hud,Center);
            var story=reports[reports.Count-1-newsOffset];
            Label(r,y+88,616,story.Title,linen,27,Face.Book);
            Label(r,y+133,616,$"Olay #{story.Id}    /    {story.Witness}    /    "+DateOf(story.At),gold,17,Face.Prose);
            Label(r,y+167,641,Account(story),linen,17,Face.Prose);
            Panel(r,y+208,641,1,hairline);
            Label(r,y+221,143,"ULAŞTIĞI AN",muted,14);
            Label(r+146,y+221,235,"HABERİN YOLU",muted,14);
            Label(r+391,y+221,177,"KAYNAK  /  GÜVENİLİRLİK",muted,14,Face.Prose);
            Label(r+573,y+221,67,"ETKİ",muted,14,Face.Hud,Right);
            for(int i=0;i<story.Trail.Count;i++)
            {
                var a=story.Trail[i];
                float line=y+250+i*30;
                if(i%2==0)Panel(r,line-2,641,29,paper);
                Label(r+4,line,136,$"Gün {1+a.At/1440}  •  {a.At/60%24:00}.{a.At%60:00}",muted,16,Face.Prose);
                string route=i==0 && story.Kind==NewsKind.Allegation?"Narin → Muhafızlar":Fellowship.Name(a.From)+" → "+Fellowship.Name(a.To);
                Label(r+146,line,235,route,linen,16,Face.Prose);
                Label(r+391,line,171,ProofName(a.Evidence)+"    %"+a.Confidence,a.Confidence>=70?sage:rust,16,Face.Prose);
                Label(r+571,line,66,a.Change==0?"—":Signed(a.Change),TrustColor(a.Change),16,Face.Hud,Right);
            }
            long next=desk.NextFor(story);
            Label(r,y+466,641,next==0?"Bekleyen haberci yok.":"Sonraki haber    /    "+DateOf(next),gold,16,Face.Prose);
            Panel(r,y+498,641,1,rule);
            if(desk.Open(story))
            {
                bool charge=story.Kind==NewsKind.Allegation,order=story.Kind==NewsKind.Order;
                Label(r,y+510,641,"Karar süresi    /    "+DurationOf(story.At+WorldEvents.Day-world.Minute),muted,16);
                if(Press(r,y+546,302,41,charge?"Sicili karşılaştır":"Makbuzu gönder",true))desk.Publish(story.Id);
                if(order && Press(r+316,y+546,323,41,"Kül’e gizlice suret ver",false,!Outside))
                {
                    if(desk.Disclose(story.Id,room.HunterSees(Position)))newsOffset=newsPage=0;
                }
                Label(r,y+600,641,order?(Outside?"Kül’e suret vermek için atölyeye dön.":"Makbuz    Aldren +2     /     Gizli suret    Arka Pazar +6, tanık varsa güven kaybı"):
                    charge?"Kayıtlar iddiayı çürütürse Valen +3.":"Mühürlü kayıt ulaştığında Aldren +2 ve Demirciler +1.",linen,16,Face.Prose);
            }
            else
            {
                Label(r,y+530,635,story.Decision!=0?"Seçimin kaydedildi    /    Olay #"+story.Decision:
                    story.Kind==NewsKind.Secret?"Gizli suret    /    Arka Pazar ile bağlantı kuruldu.":
                    world.Minute>=story.At+WorldEvents.Day?"Dosya kapandı.":"Haber akışını takip edebilirsin.",linen,18,Face.Prose);
                Label(r,y+581,635,"Söylentiler tek başına güveni değiştirmez. Etki sütunu yeni haberlerin sonucunu gösterir.",muted,16,Face.Prose);
            }
        }
    }
    public sealed partial class WorkshopArt
    {
        public bool HunterSees(Vector3 smith)
        {
            if(!visitor || !visitor.gameObject.activeInHierarchy)return false;
            var to=smith-visitor.position;to.y=0;
            if(to.sqrMagnitude>3.5f*3.5f || Vector3.Dot(visitor.forward,to.normalized)<.34f)return false;
            return !Physics.Linecast(visitor.position+Vector3.up*1.52f,smith+Vector3.up*1.25f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        }
    }
}
