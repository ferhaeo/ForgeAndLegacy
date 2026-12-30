using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        Sheet councilBack;
        Deed offer;
        void ExplainPass(Sheet back,Deed choice=Deed.None)
        {
            councilBack=back;
            offer=choice;
            ShowSheet(Sheet.Council);
        }
        void CouncilPage(float w,float h)
        {
            var pass=hud.Clock.Events.Pass;
            bool test=councilBack==Sheet.Admin, decision=offer!=Deed.None;
            float x=w/2-418,y=h/2-265,l=x+36;
            Panel(0,0,w,h,new Color(.025f,.013f,.004f,.74f));
            Panel(x,y,836,530,charcoal);
            Panel(x,y,836,2,gold);
            Label(l,y+22,755,test?"ADMIN    /    DENEME ALANI":decision?"KARAR ÖNCESİ    /    HENÜZ SÖZ VERMEDİN":"CADIA    /    İSTEĞE BAĞLI",gold,16);
            Label(l,y+54,765,"Kuzey yolunda ne oluyor?",linen,34,Face.Book);
            Label(l,y+119,765,"Draven Hanesi kaleye demir istiyor. Geçiş izni Ravencroft’un elindeyken",linen,20,Face.Prose);
            Label(l,y+152,765,"kervandan ücret alıyorlar. Garnizon buna itiraz ediyor.",linen,20,Face.Prose);
            Label(l,y+196,765,"Anlaşamazlarsa kaleye resmî demir sevkiyatı 7 gün durur.",gold,19,Face.Prose);
            Label(l,y+228,765,"Sen yine madene gidebilir, hançerini dövebilir ve dükkânında satış yapabilirsin.",linen,18,Face.Prose);
            Panel(l,y+274,764,1,rule);
            string title,a,b;
            if(test)
            {
                title="Şu an izin "+(pass.Permit?"Ravencroft’ta":"kalede")+"    /    Haneler arası güven "+pass.Trust;
                a="İzin Ravencroft’taysa ve güven −70’e düşerse iki günlük karar süresi başlar.";
                b="Krizi başlat koşulları ayarlar. Ambargoyu önle iki haneyi hemen uzlaştırır.";
            }
            else if(offer==Deed.Garrison)
            {
                title="Garnizona destek veriyorsun";
                a="Sana duyulan güven değişir. Draven +10, Ravencroft −10.";
                b="Draven’ın Ravencroft’a güveni 10 azalır. Süre dolunca ambargo başlar.";
            }
            else if(offer==Deed.Toll)
            {
                title="Ravencroft’un ücret toplama hakkını savunuyorsun";
                a="Sana duyulan güven değişir. Ravencroft +10, Draven −10.";
                b="Haneler arası güven −69’a çıkar. Demir sevkiyatı devam eder.";
            }
            else if(offer==Deed.Accord)
            {
                title="İki haneye kefil oluyorsun";
                a="Valen’in sana güveni 5 artar. İki hane uzlaşır ve sevkiyat sürer.";
                b="Senden para alınmaz. İlk teslimatın ya da satışın sana bu hakkı kazandırdı.";
            }
            else
            {
                title=pass.Blocked?"Sevkiyat durdu":pass.Phase==EventPhase.Decision?"Görüşme sürüyor":"Yol açık";
                a=pass.Blocked?"Ambargonun bitmesine "+DurationOf(pass.Remaining)+" kaldı. P ile haberleri incele.":
                    pass.Phase==EventPhase.Decision?"Karar süresinin bitmesine "+DurationOf(pass.Remaining)+" kaldı.":
                    "Geçiş izni "+(pass.Permit?"Ravencroft’ta.":"kalede.")+" Bugün dükkânına odaklanabilirsin.";
                b=hud.Clock.Events.Relations.Pending?"U ile taraf seçebilir ya da bekleyebilirsin. Uzlaşmak için önce bir satış yap.":
                    "U ile kimin sana güvendiğini, P ile duyduklarının kaynağını görebilirsin.";
            }
            Label(l,y+298,766,title,gold,23,Face.Book);
            Label(l,y+349,766,a,linen,18,Face.Prose);
            Label(l,y+382,766,b,linen,18,Face.Prose);
            if(Press(l,y+450,214,45,"Geri dön    Esc",!decision)){ShowSheet(councilBack);return;}
            if(!decision)return;
            Label(l+239,y+460,299,"Yalnızca bir kez söz alabilirsin.",rust,16,Face.Prose);
            if(Press(l+546,y+450,217,45,"Kararımı onayla",true))
            {
                if(hud.Clock.Events.Relations.Decide(offer))trustOffset=eventOffset=0;
                ShowSheet(Sheet.Relations);
            }
        }
    }
}
