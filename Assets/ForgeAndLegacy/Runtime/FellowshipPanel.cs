using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        static readonly string[] agents={
            "Atölyen","Kâtip İlya   /   Yönetim","Yüzbaşı Daren   /   Garnizon","Tacir Mira   /   Kervanlar",
            "Vekil Orven   /   Maden imtiyazı","Ustabaşı Selka   /   Ocak güvenliği","Avcı Eren   /   Keşif",
            "Veznedar Suna   /   Ticaret","Usta Rauf   /   Zanaat","Köprü eri Narin   /   Asayiş",
            "Aracı Kül   /   Gizli ticaret","Fırıncı Ela   /   Mahalle"};
        Party trustSource=Party.Draven,trustTarget=Party.Smith;
        int trustOffset;
        static string Signed(int n)=>n>0?"+"+n:n.ToString();
        static Color TrustColor(int n)=>n>0?sage:n<0?rust:muted;
        void SocialPanel(float w,float h)
        {
            var world=hud.Clock.Events;
            var graph=world.Relations;
            var pass=world.Pass;
            float x=w/2-506,y=h/2-321,r=x+352;
            Panel(0,0,w,h,new Color(.018f,.01f,.006f,.72f));
            Panel(x,y,1012,642,charcoal);
            Panel(x,y,1012,2,gold);
            Label(x+26,y+14,386,"İlişki Defteri",linen,32,Face.Book);
            Label(r,y+24,390,(admin?"TEST   /   ":"CADIA   /   ")+DateOf(world.Minute),gold,16);
            if(Press(x+683,y+16,168,38,"Haberler    P")){OpenNews();return;}
            if(Press(x+862,y+16,124,38,"Kapat    U")){ShowSheet(Sheet.None);return;}
            Panel(x+26,y+69,960,1,rule);
            Panel(x+328,y+88,1,528,hairline);

            Label(x+26,y+85,196,"GÜVENEN TARAF",gold,15);
            Label(x+228,y+85,76,"PUAN",muted,15,Face.Hud,Right);
            for(int i=0;i<Fellowship.Count;i++)
            {
                Party source=(Party)i;
                float row=y+119+i*42;
                bool same=source==trustTarget;
                int value=graph.Value(source,trustTarget);
                if(Press(x+26,row,178,36,GameIdentity.NameFor(source),source==trustSource,!same,17))trustSource=source;
                Panel(x+217,row+17,82,3,hairline);
                Panel(x+257,row+12,1,13,muted);
                float amount=.4f*value;
                Panel(x+257+Mathf.Min(0,amount),row+16,Mathf.Abs(amount),5,TrustColor(value));
                Label(x+211,row-3,94,same?"—":Signed(value),TrustColor(value),14,Face.Hud,Right);
            }

            if(Press(r,y+84,182,38,"Yönü çevir"))
                (trustSource,trustTarget)=(trustTarget,trustSource);
            if(Press(r+192,y+84,159,38,"Bana güven",trustTarget==Party.Smith))
            {
                if(trustSource==Party.Smith)trustSource=trustTarget;
                trustTarget=Party.Smith;
            }
            if(Press(r+361,y+84,273,38,"Draven   →   Ravencroft"))
            {
                trustSource=Party.Draven;
                trustTarget=Party.Ravencroft;
            }
            int score=graph.Value(trustSource,trustTarget);
            Label(r,y+133,499,GameIdentity.NameFor(trustSource)+"   →   "+GameIdentity.NameFor(trustTarget),linen,26,Face.Book);
            Label(r+508,y+133,126,Signed(score)+" / 100",TrustColor(score),21,Face.Hud,Right);
            Label(r,y+174,400,agents[(int)trustSource],muted,17,Face.Prose);
            if(admin)
            {
                if(Press(r+443,y+170,90,33,"−10",false,score> -100))graph.Adjust(trustSource,trustTarget,-10);
                if(Press(r+544,y+170,90,33,"+10",false,score<100))graph.Adjust(trustSource,trustTarget,10);
            }
            else Label(r+410,y+174,224,"Ters yönde    "+Signed(graph.Value(trustTarget,trustSource)),muted,16,Face.Hud,Right);

            Panel(r,y+216,634,1,rule);
            Label(r,y+231,166,"KUZEY YOLU   "+pass.Trust,gold,16);
            if(Press(r+166,y+223,113,34,"Neden?",false,true,16)){ExplainPass(Sheet.Relations);return;}
            Label(r+275,y+231,359,pass.Due>0?PhaseNames[(int)pass.Phase]+"    ·    "+DurationOf(pass.Remaining):"Geçiş açık",rust,16,Face.Prose,Right);
            if(graph.Pending)
            {
                Label(r,y+262,634,"İstersen karışma. Bir seçeneğe tıklarsan önce sonucunu görürsün.",linen,17,Face.Prose);
                if(Press(r,y+300,193,39,"Garnizonu destekle",false,true,16))Choose(Deed.Garrison);
                Label(r+208,y+307,426,"Draven +10, Ravencroft −10. Ambargo riski sürer.",muted,16,Face.Prose);
                if(Press(r,y+347,193,39,"Ücreti savun",false,true,16))Choose(Deed.Toll);
                Label(r+208,y+354,426,"Ravencroft +10, Draven −10. Geçiş açık kalır.",muted,16,Face.Prose);
                if(Press(r,y+394,193,39,"Kefil ol",graph.CanVouch,graph.CanVouch,16))Choose(Deed.Accord);
                Label(r+208,y+401,426,graph.CanVouch?"Valen +5. Haneler uzlaşır, geçiş açık kalır.":"Önce bir satış veya teslimat yap.",gold,16,Face.Prose);
            }
            else
            {
                Label(r,y+265,634,pass.Blocked?"Ambargo sürüyor. Draven’a resmî demir sevkiyatı durdu.":
                    pass.Phase==EventPhase.Decision?"Garnizona destek verdin. Süre dolunca ambargo başlayacak.":
                    "Yol açık. Yeni bir anlaşmazlık için koşulların değişmesi gerekiyor.",linen,18,Face.Prose);
                Label(r,y+313,634,"ATÖLYENİN İTİBARI",gold,15);
                Label(r,y+347,634,"Günün ilk raf satışı   •   Halk +2"+(graph.SoldToday?"    /    İşlendi":""),graph.SoldToday?sage:linen,17,Face.Prose);
                Label(r,y+375,634,$"Talep teslimi   •   İlgili taraf +4",graph.DeliveriesToday>0?sage:linen,17,Face.Prose);
                Label(r,y+403,634,"Eren’e ilk hançer   •   "+GameIdentity.NameFor(Party.Adventurers)+" +10",linen,17,Face.Prose);
            }
            Panel(r,y+453,634,1,rule);
            var list=graph.Changes;
            trustOffset=Mathf.Clamp(trustOffset,0,Mathf.Max(0,list.Count-1));
            int index=list.Count-1-trustOffset;
            Label(r,y+472,326,"GÜVEN GEÇMİŞİ",gold,16);
            if(index<0)
            {
                Label(r,y+523,630,"Henüz değişiklik yok. İlk satışın halkın güvenini artırır.",muted,18,Face.Prose);
                Label(r,y+558,630,"Güven kazanırsan B / Talepler bölümünde yarının siparişini görebilirsin.",muted,16,Face.Prose);
                return;
            }
            if(Press(r+410,y+466,106,34,"Önceki",false,index>0,16))trustOffset++;
            if(Press(r+528,y+466,106,34,"Sonraki",false,trustOffset>0,16))trustOffset--;
            var change=list[index];
            Label(r,y+511,634,GameIdentity.NameFor(change.Source)+"   →   "+GameIdentity.NameFor(change.Target)+
                "       "+Signed(change.Before)+"    →    "+Signed(change.After),TrustColor(change.After-change.Before),20,Face.Book);
            Label(r,y+549,634,change.Reason,linen,18,Face.Prose);
            Label(r,y+584,634,DateOf(change.Minute),muted,16);
        }
        void Choose(Deed choice)
        {
            ExplainPass(Sheet.Relations,choice);
        }
    }
}
