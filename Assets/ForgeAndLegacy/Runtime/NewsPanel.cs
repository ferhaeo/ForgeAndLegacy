using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        long announced;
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
                announced=LatestIssue;
                seenRevision=desk.Revision;
                newsUntil=0;
            }
            if(desk.Revision!=seenRevision)
            {
                seenRevision=desk.Revision;
                newsNotice="Kroniklere yeni bir haber ulaştı.";
                newsUntil=Time.unscaledTime+5;
            }
            if(announced!=LatestIssue)
            {
                announced=LatestIssue;
                newsNotice="Yeni ilan atölyenin kapısında.";
                newsUntil=Time.unscaledTime+6;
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
