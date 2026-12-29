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
            Label(x+31,y+87,319,"Sönmeyen Köz",linen,51,Face.Menu);
            Panel(x+34,y+179,288,1,rule);Gem(x+324,y+179,6,gold);
            string[] opening={
                "Yıllar sonra Cadia’ya döndün.",
                "Babanın cenazesine yetişemedin.",
                "Yirmi yıl boyunca her sabah",
                "yaktığı ocak şimdi soğuk.",
                "Tezgâhta doksan beş gümüş,",
                "eski bir defter ve sana yazılmış",
                "bir mektup duruyor."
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
            if(Press(x+53,y+467,489,48,"Mektubu katla     /     Enter",true,true,20))ShowSheet(Sheet.None);
        }
        void Dialogue(float w,float h)
        {
            GUI.DrawTexture(new Rect(0,0,w,h),curtain);
            float x=w*.066f,y=h*.5f-231;
            bool paid=tale.payment>0;
            Label(x,y,392,paid?"İLK KAZANÇ      /      ORMAN AVCISI":"İLK MÜŞTERİ      /      ORMAN AVCISI",gold,16);
            Panel(x,y+40,350,1,rule);Gem(x+352,y+40,7,gold);
            Label(x,y+49,410,"Eren",linen,64,Face.Menu);
            if(paid)
            {
                string[] reply={
                    "Kabzayı avucuma tam oturtmuşsun.",
                    "Baban da son törpüyü bana tuttururdu.",
                    "Kılıç döveceksen kuzeydeki madene git.",
                    "Aynı galeride hem demir hem bakır bulursun."
                };
                for(int i=0;i<reply.Length;i++)Label(x,y+161+32*i,449,reply[i],linen,21,Face.Prose);
                Label(x,y+309,448,"Hançer teslim edildi     /     +"+tale.payment+" gümüş",gold,19);
                if(Btn(x,y+365,395,"Sağ ol, Eren.    /    Enter",true))ShowSheet(Sheet.None);
                Label(x,y+425,465,"Vadiye çıkınca M ile haritayı aç. Kuzey yolu işaretli.",muted,17);
                return;
            }
            string[] dialogue={
                "Demek geri döndün… Babanın kaybına çok",
                "üzüldüm. İyi adamdı. Yıllardır av hançerlerimi",
                "ona yaptırırdım. Dün ormanda sonuncusunu",
                "kırdım. Bana yeni bir tane yapabilir misin?"
            };
            for(int i=0;i<dialogue.Length;i++)Label(x,y+161+32*i,449,dialogue[i],linen,21,Face.Prose);
            Label(x,y+309,448,"Demir hançer     /     İşçiliğine göre 45 – 105 gümüş",gold,17);
            if(Btn(x,y+365,395,"Yaparım, Eren.    /    Enter",true))AcceptJob();
            if(Btn(x,y+414,395,"Önce atölyeye bir göz atayım."))ShowSheet(Sheet.None);
            Label(x,y+464,410,"Daha sonra R ile yeniden konuşabilirsin.",muted,16);
        }
        void ChapterTracker()
        {
            if(!Story || tale.quiet || tale.readEnding || Isometric)return;
            int s=Chapter;
            var (a,b)=Lesson();
            float x=27,y=124;
            Panel(x,y,266,124,ink);
            Panel(x,y,2,124,gold);
            Label(x+15,y+7,231,$"GÖREV   {s+1:00} / 12                    L   Günlük",gold,15);
            Label(x+15,y+29,232,chapters[s],linen,21,Face.Book);
            Label(x+15,y+64,236,a,linen,17,Face.Prose);
            Label(x+15,y+88,236,b,muted,17,Face.Prose);
            for(int i=0;i<12;i++)Panel(x+2+i*22,y+122,20,2,i<=s?gold:hairline);
        }
        void Journal(float w,float h)
        {
            int s=Chapter;
            float x=(w-922)/2,y=(h-582)/2;
            Panel(0,0,w,h,new Color(.012f,.007f,.004f,.68f));
            Panel(x,y,922,582,charcoal);Panel(x,y,922,2,gold);
            Label(x+30,y+16,300,"Sönmeyen Köz",gold,36,Face.Menu);
            Label(x+344,y+34,400,"U S T A N I N   N O T L A R I",muted,14);
            if(Press(x+776,y+20,116,36,"Kapat   L"))ShowSheet(Sheet.None);
            Panel(x+30,y+82,862,1,rule);
            for(int i=0;i<12;i++)
            {
                float v=y+97+i*34;
                if(i==s)Panel(x+26,v,280,33,copperInk);
                Gem(x+43,v+16,i==s?8:5,i<s?sage:i==s?gold:rule);
                Label(x+59,v+2,235,$"{i+1:00}     {chapters[i]}",i<=s?linen:muted,17,Face.Prose);
            }
            float r=x+342;
            Panel(x+320,y+99,1,397,hairline);
            Label(r,y+100,506,chapters[s],linen,30,Face.Book);
            var (a,b)=Lesson();
            Label(r,y+157,503,a+"   "+b,gold,19,Face.Prose);
            string[] tips=s<3?new[]{
                "WASD ile yürü, Shift ile koş. Fareyle etrafına bak.",
                "Boşluk zıplatır. Ctrl tuşunu basılı tutarak eğil.",
                "B ile çanta ve depoya bak. Çantan normalde 12 kg alır.",
                "R ile Eren’le konuş. İlk demiri yerde bulacaksın."
            }:s<8?new[]{
                "Bir demir al (E). Ocakta F ile erit, V ile körükle.",
                "F ile külçeyi al. H ile ısıt, kızarınca H ile kaldır.",
                "Örste R, ardından yeşilde beş vuruş. Soğursa H ile ısıt.",
                "Suda R, bileme taşında R ve son olarak Eren’de R."
            }:new[]{
                "Kuzeydeki Demir Madeni’nde hem demir hem bakır var.",
                "B ile çantayı depoya aktar. Üretim planında uzun kılıcı seç.",
                "Malzemeleri al. Üret’e her basışında bir aşama biter.",
                "Depodaki kılıcı rafa koy, Satış rafı sekmesinden sat."
            };
            for(int i=0;i<tips.Length;i++)Label(r,y+211+33*i,546,tips[i],linen,18,Face.Prose);
            if(s>=8)
            {
                var missing=Book.Shortages(Ware.LongSword);
                Label(r,y+361,538,tale.forged?"Uzun kılıç dövüldü.":$"Depoda eksik    /    {missing[(int)Ware.Iron]} demir     {missing[(int)Ware.Copper]} bakır     {Book.BasketCost(missing)} g. tedarik",sage,17);
                Label(r,y+395,530,"Eren’in ödemesi    +"+tale.payment+" gümüş",gold,18,Face.Book);
            }
            if(Press(r,y+452,253,43,s==9 && !Outside && !HasSwordCargo?"Kılıç planına git":"Usta Defteri’ni aç",true))StoryLedger();
            if(Press(r+266,y+452,281,43,"Mektubu tekrar oku"))ShowSheet(Sheet.Letter);
            Panel(x+30,y+514,860,1,rule);
            if(Press(x+30,y+528,276,36,tale.quiet?"Rehberi göster":"Rehberi gizle"))tale.quiet=!tale.quiet;
            Label(r,y+533,548,"Rehberi gizlesen de ilerlemen kaydedilir.",muted,17);
        }
        void Finale(float w,float h)
        {
            Panel(0,0,w,h,new Color(.02f,.01f,.005f,.66f));
            float x=w/2-311,y=h/2-220;
            Paper(x,y,622,440);
            Label(x,y+45,622,"XII     /     SÖNMEYEN KÖZ",ochre,16,Face.Hud,Center);
            Label(x,y+84,622,"Ustanın mirası",sepia,47,Face.Menu,Center);
            Label(x+49,y+188,524,"Defterde babanın yazısı burada bitiyor.",sepia,22,Face.Prose,Center);
            Label(x+49,y+224,524,"İlk boş satıra kendi adını yazıyorsun.",sepia,22,Face.Prose,Center);
            Label(x+49,y+275,524,"Ocak bir gün daha yanacak.",ochre,32,Face.Hand,Center);
            if(Press(x+93,y+346,436,46,"Atölyeye dön    /    Enter",true))EndLesson();
        }
        void DrawSheet(float w,float h)
        {
            switch(sheet)
            {
                case Sheet.Letter:Letter(w,h);break;
                case Sheet.Hunter:Dialogue(w,h);break;
                case Sheet.Journal:Journal(w,h);break;
                case Sheet.Epilogue:Finale(w,h);break;
                case Sheet.Admin:AdminPanel(w,h);break;
                case Sheet.Relations:SocialPanel(w,h);break;
                case Sheet.News:NewsPanel(w,h);break;
            }
        }
    }
}