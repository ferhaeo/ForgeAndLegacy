using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        static readonly Color sepia=new(.18f,.093f,.044f);
        static readonly Color ochre=new(.45f,.212f,.083f);
        Texture2D vellum;
        void Paper(float x,float y,float w,float h)
        {
            if(!vellum)
            {
                const int n=256;
                vellum=new Texture2D(n,n,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};
                var pixels=new Color32[n*n];
                var random=new System.Random(1287);
                for(int j=0;j<n;j++)
                for(int i=0;i<n;i++)
                {
                    float edge=Mathf.Min(Mathf.Min(i,n-1-i),Mathf.Min(j,n-1-j));
                    float wear=Mathf.Exp(-edge*.22f)*.32f;
                    float f=.78f+.16f*Mathf.PerlinNoise(i*.045f,j*.045f)+.06f*(float)random.NextDouble()-wear;
                    pixels[j*n+i]=new Color(f,f*.858f,f*.625f);
                }
                vellum.SetPixels32(pixels);vellum.Apply(false,true);
            }
            Panel(x+8,y+9,w,h,new Color(0,0,0,.42f));
            GUI.DrawTexture(new Rect(x,y,w,h),vellum);
            for(int i=0;i<2;i++)
            {
                float u=x+18,v=y+18+i*(h-36);
                Panel(u,v,w-36,1,ochre);
                Panel(u+i*(w-36),y+18,1,h-36,ochre);
                Gem(u,v,7,ochre);Gem(x+w-18,v,7,ochre);
            }
        }
        void Letter(float width,float height)
        {
            float x=(width-968)/2,y=(height-554)/2;
            Panel(0,0,width,height,new Color(.02f,.012f,.004f,.58f));
            Panel(x,y+14,391,526,charcoal);
            Panel(x,y+14,386,2,gold);
            Label(x+33,y+53,300,"CADIA KRALLIĞI      /      1287",gold,16);
            Label(x+31,y+87,319,GameIdentity.Current.chapterTitle,linen,51,Face.Menu);
            Panel(x+34,y+179,288,1,rule);Gem(x+324,y+179,6,gold);
            string[] opening={
                "Cadia’ya ilk kez geldin.",
                "Babanın cenazesine yetişemedin.",
                "Babanın dükkânı artık senin.",
                "Kasada 95 gümüş var.",
                "Amacın ocağı yeniden yakıp",
                "ilk uzun kılıcını satmak.",
                "Avcı Eren seni içeride bekliyor."
            };
            for(int i=0;i<opening.Length;i++)
                Label(x+33,y+201+i*29+(i>3?15:0),316,opening[i],linen,19,Face.Prose);
            Label(x+34,y+466,305,"I     /     Babandan kalanlar",gold,18,Face.Book);
            x+=371;
            Paper(x,y,597,554);
            Label(x+52,y+35,473,"Evladım,",sepia,38,Face.Hand);
            string[] lines={
                "Bu satırları okuyorsan artık örsün başında",
                "olamayacağım. Sana büyük bir servet bırakamadım.",
                "Ama bu dükkânda geçirdiğim bütün yılları,",
                "öğrendiğim her şeyi defterime yazdım.",
                "Unutma, iyi bir demirciyi yaptığı kılıcın keskinliği",
                "kadar, verdiği sözün sağlamlığı da tanımlar.",
                "Ocağı yeniden yak. Gerisini ellerin hatırlayacaktır."
            };
            for(int i=0;i<lines.Length;i++)
                Label(x+52,y+105+31*i+(i>=4?17:0)+(i==6?19:0),495,lines[i],sepia,21,Face.Prose);
            Label(x+305,y+362,226,"Baban",ochre,44,Face.Hand,Right);
            Gem(x+71,y+398,27,new Color(.44f,.099f,.04f));Gem(x+71,y+398,17,gold);Gem(x+71,y+398,14,ochre);
            Panel(x+55,y+448,486,1,ochre);
            if(Press(x+53,y+467,489,48,"Eren’i bul     /     Enter",true,true,20))ShowSheet(Sheet.None);
        }
        void Dialogue(float w,float h)
        {
            GUI.DrawTexture(new Rect(0,0,w,h),curtain);
            float x=w*.057f,y=h/2-290;
            bool job=Story && !tale.accepted;
            var pass=hud.Clock.Events.Pass;
            bool paid=tale.payment>0 || Journey.sold>0;
            GUI.DrawTexture(new Rect(x,y+7,50,62),room.Crest(4));
            Label(x+69,y+4,395,GameIdentity.Current.adventurers.title.ToUpper(GameIdentity.Turkish)+"    /    AVCI",gold,16,Face.Prose);
            Label(x+67,y+26,395,"Eren",linen,41,Face.Menu);
            Panel(x,y+93,440,1,rule);Gem(x+441,y+93,6,gold);
            string[] words;
            if(erenTopic==3)
                words=new[]{"Kapının yanındaki tabelayı gördün mü?","Yaklaş, ona bak ve R ile çevir. Zili duyunca",
                    "raflara bak. Müşteriye R ile ne aradığını sor.","Yolcuya raftan satış yapabilirsin. Cadialılar",
                    "sipariş de verir. B ile Sözlerim’e bak.","Madene gidersen dükkân kapanır."};
            else if(erenTopic==1)
                words=new[]{"Krallığın yönetimi Valen Hanesi’nde.","Kayıtları tutar, anlaşmazlıklara bakarlar.",
                    "Draven kaleyi korur. Ravencroft madenlerden","çıkan yüklerin geçişini yönetir. Aldren ise","kervanları yola çıkarır. Biz lonca üyeleriyiz.","Ben yolları gezer, duyduklarımı getiririm."};
            else if(erenTopic==2)
            {
                if(pass.Blocked)words=new[]{"Kuzeyden geliyorum. Kaleye giden demir","sevkiyatını durdurmuşlar. Ambargonun","bitmesine "+DurationOf(pass.Remaining)+" kaldı.",
                    "İnsanlar yüke el konduğunu söylüyor.","P ile Kronikler’i aç. Narin’in kaydını","araştırabilirsin. Madene hâlâ gidebilirsin."};
                else if(pass.Phase==EventPhase.Decision)
                    words=new[]{"Draven kaleye demir bekliyor. Ravencroft","geçiş ücreti istiyor. Draven parayı vermeyince","demir yolda kalabilir. Senin yolun açık.",
                        "Karar için "+DurationOf(pass.Remaining)+" kaldı.",hud.Clock.Events.Relations.Pending?"Önce işini öğren. P ile sonradan söz alabilir,":"Garnizona destek verdin. Şimdi görüşmenin",
                        hud.Clock.Events.Relations.Pending?"istersen bu işe hiç karışmayabilirsin.":"sonucunu bekleyeceğiz."};
                else words=new[]{"Kuzey yolu açık. Kale demir alabiliyor.","Hanelerin sana nasıl baktığını",
                    "U ile Haneler sayfasında görebilirsin.","Bir de duyduklarına hemen inanma.","P ile aç, mektuplarına bak.","Söylentiyle mühürlü kayıt aynı şey değil."};
            }
            else if(job)words=new[]{"Cadia’ya hoş geldin. Babanın dostuydum.","Buraları bilmiyorsun. İlk müşterin ben olayım.",
                "Av hançerim kırıldı. Yenisini döver misin?","Yerdeki demirden bir parça yeter.","İşçiliğine göre 45 ile 105 gümüş öderim.","Sonra kendi kılıcını yapıp satarsın."};
            else if(paid)words=new[]{tale.payment>0?$"Hançer için sana {tale.payment} gümüş ödedim.":"Hançer elime tam oturdu, sağ ol.","Kendi kılıcın için kuzeydeki madene git.","Aynı galeride hem demir hem bakır var.",
                "Şu sancağı ara    /    "+GameIdentity.Current.adventurers.sign,"Loncamızdan birini bulursun. Meydanda","her topluluğun ayrı bir sancağı vardır."};
            else words=new[]{"Babanın ocağı uzun süredir soğuktu.","Şimdi onu yeniden yakmak sana düşüyor.",
                "Bir demir parçasını ocakta erit. Külçeyi","kızdır, örste döv, su ver ve ağzını bile.","İlk hançerini bana getir. Satıştan sonra","uzun kılıç için malzeme toplayabilirsin."};
            for(int i=0;i<words.Length;i++)Label(x,y+111+30*i,464,words[i],linen,19,Face.Prose);
            if(erenTopic!=0)
            {
                if(Press(x,y+332,441,43,"Başka bir şey soracağım",true))erenTopic=0;
                if(Press(x,y+385,441,43,"Meydanı ve sancakları göster"))OpenCity();
                if(Press(x,y+438,441,43,"Görüşürüz    Esc"))ShowSheet(Sheet.None);
                return;
            }
            if(Press(x,y+321,441,46,job?"Hançeri yaparım    /    Enter":"İşimin başına döneyim    /    Enter",true))
            {
                if(job)AcceptJob();else ShowSheet(Sheet.None);
                return;
            }
            if(Press(x,y+378,441,42,"Krallığı kim yönetiyor?"))
            {
                erenTopic=1;
                Remember("Eren’e göre Valen sicili tutar, Draven kaleyi korur. Geçiş hakkı Ravencroft’ta, kervanlar Aldren’de.","kingdom");
            }
            if(Press(x,y+429,441,42,"Kuzeyden ne haber var?"))
            {
                erenTopic=2;
                string heard=pass.Blocked?"Eren, köprüdeki yük hakkında bir söylenti duymuş. Narin’in siciline bakmalıyım.":
                    pass.Phase==EventPhase.Decision?"Eren’in dediğine göre kale, demiri için istenen geçiş akçesini ödememiş.":
                    "Eren kuzeyde arabaların yeniden geçtiğini söyledi.";
                Remember(heard,"road"+pass.Latest.id);
            }
            if(Press(x,y+480,441,42,"Loncaları nerede bulabilirim?"))OpenCity();
            if(!job && Journey.stage==Stage.Empty && Ores.Bag.Copper>0)
            {
                if(Press(x,y+531,441,42,"1 bakır sat    /    +12 gümüş")){ShowSheet(Sheet.None);Interact();}
                return;
            }
            if(Press(x,y+531,441,42,"Dükkâna nasıl müşteri çekerim?"))
            {
                erenTopic=3;
                Remember("Eren kapının yanındaki tabelayı gösterdi. Dükkânı açıp satış rafını dolduracağım. Zili duyunca müşteriye ne aradığını sormalıyım.","shopDoor");
            }
        }
        void ChapterTracker()
        {
            if(!Story || tale.quiet || tale.readEnding || Isometric)return;
            int s=Chapter;
            var (a,b)=Lesson();
            float x=27,y=124;
            Panel(x,y,266,124,ink);
            Panel(x,y,2,124,gold);
            Label(x+15,y+7,231,"L   Günlük   •   Hikâyem",gold,15);
            Label(x+15,y+29,232,SeekingGuild && Underground<0 && !Hitched?"Meydanda tanış":chapters[s],linen,21,Face.Book);
            Label(x+15,y+64,236,a,linen,17,Face.Prose);
            Label(x+15,y+88,236,b,muted,17,Face.Prose);
            Panel(x,y+122,266,1,rule);
        }
        void Finale(float w,float h)
        {
            Panel(0,0,w,h,new Color(.02f,.01f,.005f,.66f));
            float x=w/2-311,y=h/2-220;
            Paper(x,y,622,440);
            Label(x,y+45,622,"XII     /     "+GameIdentity.Current.chapterTitle.ToUpper(GameIdentity.Turkish),ochre,16,Face.Prose,Center);
            Label(x,y+84,622,"Ustanın mirası",sepia,47,Face.Menu,Center);
            Label(x+49,y+188,524,"Defterde babanın yazısı burada bitiyor.",sepia,22,Face.Prose,Center);
            Label(x+49,y+224,524,"L ile günlüğünü aç. Loncalar sayfasında bir sancak seç.",sepia,22,Face.Prose,Center);
            Label(x+49,y+275,524,"Ocak bir gün daha yanacak.",ochre,32,Face.Hand,Center);
            if(Press(x+93,y+346,436,46,"Serbestçe devam et    /    Enter",true))EndLesson();
        }
        void DrawSheet(float w,float h)
        {
            if(IsBook(sheet)){Folio(w,h);return;}
            switch(sheet)
            {
                case Sheet.Letter:Letter(w,h);break;
                case Sheet.Hunter:Dialogue(w,h);break;
                case Sheet.Epilogue:Finale(w,h);break;
                case Sheet.Admin:AdminPanel(w,h);break;
                case Sheet.Graph:SocialPanel(w,h);break;
                case Sheet.Customer:CustomerPage(w,h);break;
                case Sheet.Closing:ClosingPage(w,h);break;
                case Sheet.Member:MemberPage(w,h);break;
                case Sheet.Council:CouncilPage(w,h);break;
            }
        }
    }
}