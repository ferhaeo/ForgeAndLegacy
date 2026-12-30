namespace ForgeAndLegacy
{
    // Indices are saved in the player's introductions mask. Keep their order stable.
    public static class Guilds
    {
        public const int Count=5;
        public const int FirstHost=8;
        public sealed class House
        {
            public readonly Party group;
            public readonly string title, dye, sign, need, duty, help, advice, action;
            internal House(Party group,string title,string dye,string sign,string need,string duty,string help,string advice,string action)
            {
                this.group=group;this.title=title;this.dye=dye;this.sign=sign;this.need=need;
                this.duty=duty;this.help=help;this.advice=advice;this.action=action;
            }
        }
        static readonly House[] entries={
            new House(Party.Smiths,"Demirciler Loncası","902C23","Kızıl çekiç","Bir silah yapmak istiyorum.",
                "Çırak yetiştirir, atölyelerde işin usulünü öğretiriz.",
                "Eren’in hançeri için bir demir külçesiyle başla. Kızgınken örse götür.",
                "Uzun kılıcı ise atölyende Usta Defteri’ndeki üretim planından dövebilirsin.","Kılıç planını incele"),
            new House(Party.Miners,"Madenciler Loncası","614129","Çapraz kazmalar","Demir ve bakır nerede?",
                "Ocaklardaki vardiyaları düzenler, galerilerin güvenliğine bakarız.",
                "Kuzeydeki Demir Madeni’nde bakır da çıkar. İkisi için tek yolculuk yeter.",
                "Kazmanı kontrol et. Bir yük cevher için çantanda üç kilo yer aç.","Madeni hedefle"),
            new House(Party.Merchants,"Tüccarlar Loncası","1C635A","Yeşil terazi","Ne üretsem para kazanırım?",
                "Kervanların siparişlerini toplar, teslim edilen malı kayda geçiririz.",
                "Bugünün taleplerini kontrol et. İstenen ürünü rafa koyup alıcıya teslim et.",
                "Güvenimizi kazanırsan yarın ne isteyeceğimizi de önceden öğrenirsin.","Bugünün taleplerine bak"),
            new House(Party.Guard,"Şehir Muhafızları","233E74","Mavi kule","Yol neden kapandı?",
                "Köprüyü korur, geçen yükleri kaydederiz. Geçiş ücretini biz belirlemeyiz.",
                "Draven kaleye demir ister. Ravencroft geçiş ücreti ister. Sorun bu.",
                "Bir suçlama duyarsan Kronikler’deki mektuplardan sicili kontrol et. Söylenti kanıt sayılmaz.","Haberleri incele"),
            new House(Party.Adventurers,"Maceracılar Loncası","593560","Mor pusula","Yolumu nasıl bulurum?",
                "Dağ yollarını keşfeder, gördüklerimizi şehre taşırız. Eren de bizden.",
                "M ile haritayı açıp hedef seç. Üstteki işaret seni oraya götürür.",
                "Buradan batıya giden çarşı yolunu izlersen babanın dükkânına çıkarsın.","Atölyeyi hedefle")
        };
        static readonly string[] names={
            "Boran","Yaman","Orhan","Veli","Emin","Tunç","İlyas","Tan",
            "Usta Rauf","Ocakçı Kaya","Tacir Cem","Çavuş Aras","İzci Deniz","Salih",
            "Alp","Ozan","Kadir","Ferit","Baran","Arda","Mahir","Efe",
            "Suna","Selka","Ayla","Narin","İdris","Usta Halim"
        };
        static readonly int[] assignments={4,1,2,0,1,4,3,0,0,1,2,3,4,2,1,3,4,3,0,1,2,4,2,1,4,3,0,2};
        public static int People=>names.Length;
        public static House Get(int guild)=>entries[guild];
        public static int Of(int person)=>assignments[person];
        public static string Name(int person)=>names[person];
        public static bool IsHost(int id)=>id>=FirstHost && id<FirstHost+Count;
        public static bool Met(int mask,int guild)=>(mask & (1<<guild))!=0;
        public static int Known(int mask)
        {
            int total=0;
            for(int i=0;i<Count;i++)if(Met(mask,i))total++;
            return total;
        }
    }
}
