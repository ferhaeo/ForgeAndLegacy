using System;

namespace ForgeAndLegacy
{
    // Issue days are one-based. Civil time, not frames or the act of reading, drives the market.
    public enum MarketStory { Other, ScalesClosed, QuayFight, ScalesOpen }
    public readonly struct CityDay
    {
        public readonly MarketStory Story;
        public readonly string Title,Text;
        public readonly int Picture,Extra;
        public readonly Ware Product;
        public CityDay(string title,string text,int picture,Ware product=Ware.IronBar,int extra=0,MarketStory story=MarketStory.Other)
        {Story=story;Title=title;Text=text;Picture=picture;Product=product;Extra=extra;}
        public string Notice=>Extra==0?Text:Text+" "+Catalog.Get(Product).Name+" için yarın sabaha dek "+Extra+" gümüş fazla ödenir.";
        public int Price(Ware product,bool contract)=>(contract?Ledger.Quote(product):Catalog.Get(product).Value)+(product==Product?Extra:0);
    }

    public static class CityCalendar
    {
        public const int Morning=7*60;
        public static long IssueAt(long minute)=>minute<Morning?0:1+(minute-Morning)/WorldEvents.Day;
        public static long Printed(long issue)=>(issue-1)*WorldEvents.Day+Morning;
        static readonly string[] seasons={"Bahar","Yaz","Güz","Kış"};
        public static string Date(long day)=>seasons[(int)((day-1)/30%4)]+"   ·   "+(1+(day-1)%30)+". gün   ·   "+(1287+(day-1)/120);
        // Each incident spans three editions. The order changes with the season.
        static readonly CityDay[][] chains={
            new[]{
                new CityDay("Pazarda tartı kavgası","Selka, tüccarların terazisini mühürletti. Madenciler yeni tartı gelene dek mal vermeyecek.",5,story:MarketStory.ScalesClosed),
                new CityDay("İskelede arbede","Madencilerle tüccarlar iskelede çatıştı. Narin iki yaralıyı revire götürdü.",4,Ware.IronBar,6,MarketStory.QuayFight),
                new CityDay("Terazi yeniden kuruldu","Kâtip İlya eksik dirhemi buldu. Suna zararı karşılayınca madenciler yeniden yük indirdi.",7,story:MarketStory.ScalesOpen)},
            new[]{
                new CityDay("Doğu köprüsünde çatlak","İki kemer taşının arasından su sızıyor. Gece nöbetçileri ağır arabaları tek tek geçiriyor.",0),
                new CityDay("Ustalar köprüde","Yeni demir bağlar için sabah çanı çaldı. Ustalar ellerindeki aletleri getirsin.",5,Ware.Hammer,9),
                new CityDay("Son kemer sağlam","Köprüden ilk un arabasını değirmencinin kızı geçirdi. Çarşıda ekmek kuyruğu dağıldı.",0)},
            new[]{
                new CityDay("Konuklar yolda","Aldren’in dağ köylerinden çağırdığı okçular batı kapısında konaklıyor. Yarın meydanda şenlik var.",3),
                new CityDay("Meydanda ok bayramı","Gün batımında en iyi okçuya işlemeli bir av hançeri verilecek.",1,Ware.Dagger,12),
                new CityDay("Çobanın oku","Ödülü dağ köyünden bir çoban aldı. Hançeri annesine armağan edip sürüsüne döndü.",3)},
            new[]{
                new CityDay("Eski ocağın izi","Bir çırak, tepenin yamacında eski bir maden ağzı buldu. Selka içerideki havayı sınayacak.",8),
                new CityDay("Yeni kazma aranıyor","Ocaktan çıkan ilk örnek bakır. Selka keşif için alet topluyor.",5,Ware.Pick,11),
                new CityDay("Çırağın payı","Maden kâtibi ilk payı ocağı bulan çırağa verdi. Çocuk kazancıyla ailesinin borcunu kapattı.",7)},
            new[]{
                new CityDay("Kaybolan ulak","Valen’in mühürlü çantasını taşıyan ulak hana varmadı. İzini sürenler ormana girdi.",6),
                new CityDay("Ormanda nöbet","İzciler boş bir eyer buldu. Akşam yola çıkacak devriyeye kalkan aranıyor.",4,Ware.Kite,14),
                new CityDay("Ulak sağ döndü","Atından düşen ulağı bir kömürcü buldu. Mühürler sağlam, mektuplar bu akşam dağıtılacak.",3)},
            new[]{
                new CityDay("Batı hanında düğün","Hancı kızının düğününe mahalleyi çağırdı. Avluda kurulacak sofraya herkes kendi tasını getirsin.",8),
                new CityDay("Kuyumcunun hediyesi","Genç çiftin kemerlerini işleyecek usta, eritmek için gümüş arıyor.",1,Ware.SilverBar,9),
                new CityDay("Boş kalan sandalye","Düğünde gurbetten dönemeyen işçiler için bir sofra daha kuruldu. Erzakları köylere yollandı.",7)}
        };
        static readonly CityDay[] quiet={
            new CityDay("Değirmen sırası","Bugün batı yakasının buğdayı öğütülecek. Karşı kıyıdan gelen çuvallar yarına kalır.",8),
            new CityDay("Çarşıda bir emanet","Çeşme başında işlemeli bir beşik örtüsü bulundu. Desenini tarif eden sahibi fırıncı Ela’ya uğrasın.",8),
            new CityDay("Yolculara duyuru","Taş köprüde gece çanı onarılıyor. Karanlığa kalanlar dönüş için değirmenin ışığını izlesin.",0),
            new CityDay("Avluda masal gecesi","Gün batınca han avlusunda eski dağ masalları anlatılacak. Çocuklardan akçe alınmayacak.",3),
            new CityDay("Siciller açılıyor","Valen kâtipleri bugün eski tapuları okuyacak. Köylerden gelenler mühürlerini yanında getirsin.",2),
            new CityDay("Sığırcıklar döndü","Kale çatısında kuşlar yeniden yuva kurdu. Çatı ustaları işi yavrular uçana dek erteledi.",2),
            new CityDay("Çeşmenin suyu","Gün ortasında çeşmenin taşları temizlenecek. Sucular sabahtan mahalleyi dolaşacak.",7)
        };
        public static CityDay ForIssue(long day)
        {
            if(day<1)return new CityDay("","",0);
            long block=(day-1)/5;
            int phase=(int)((day-1)%5);
            if(phase==0 || phase==4)return quiet[(int)((block*2+(phase==4?1:0))%quiet.Length)];
            int chain=(int)((block%6*5+block/6)%chains.Length);
            return chains[chain][phase-1];
        }
        public static int Price(long minute,Ware item,bool contract)=>ForIssue(IssueAt(minute)).Price(item,contract);
    }

    public sealed class Gazette
    {
        public readonly long Day;
        public readonly CityDay Local;
        public string Title {get;private set;}
        public string Text {get;private set;}
        public int Picture {get;private set;}
        public string Source {get;private set;}
        public bool HasLead=>Title!=null;
        public string Head=>Title??Local.Title;
        public string Body=>Text??Local.Text;
        public int Art=>HasLead?Picture:Local.Picture;
        int priority;
        long last=-1;
        readonly long cutoff;
        void Consider(long at,int rank,string title,string body,int picture,string source="Kâtip İlya")
        {
            if(at>=cutoff || at<cutoff-WorldEvents.Day || rank<priority || rank==priority && last>at)return;
            priority=rank;last=at;Title=title;Text=body;Picture=picture;Source=source;
        }
        // A late arrival cannot rewrite a sheet already on the wall. Never print private copies.
        public Gazette(WorldEvents world,long day)
        {
            if(day<=0 || day>CityCalendar.IssueAt(world.Minute))throw new ArgumentOutOfRangeException(nameof(day));
            Day=day;Local=CityCalendar.ForIssue(day);
            cutoff=CityCalendar.Printed(day);
            var history=world.History;
            for(int i=history.Count-1;i>=0;i--)
            {
                var e=history[i];
                if(e.at<cutoff-WorldEvents.Day)break;
                if(e.at>=cutoff)continue;
                if(e.code=="D0" && e.phase==EventPhase.Decision)
                    Consider(e.at,2,"Kuzey yolunda geçiş kavgası","Ravencroft kaleye giden demirden geçiş akçesi istedi. Draven itiraz etti. Kendi cevherini taşıyan ustalar serbestçe geçebilir.",0);
                if(e.code=="D1" && e.phase==EventPhase.Active)
                    Consider(e.at,6,"Kaleye demir sevkiyatı durdu","İki hane anlaşamadı. Yedi gün boyunca yalnızca kalenin resmî yükü bekletilecek. Maden yolu halka açık.",7);
                if(e.code=="D1" && e.phase==EventPhase.Completed)
                    Consider(e.at,6,"Kervanlar yeniden yolda","Bekleme süresi doldu. Köprü eri Narin, garnizonun demir arabalarını yeniden geçirmeye başladı.",0);
                if(e.action==WorldAction.Mediate || e.deed==Deed.Accord)
                    Consider(e.at,5,"Kuzey yolunda uzlaşma","Valen kâtipleri iki hanenin anlaşmasını mühürledi. Batı kapısındaki demircinin kefaletiyle kervan kaleye doğru yola çıktı.",7);
                if(e.deed==Deed.Toll)Consider(e.at,5,"Kale geçiş ücretini kabul etti","Ravencroft’un geçiş hakkı tanındı. Köprüde bekleyen demir arabaları yeniden yola çıktı.",0);
                if(e.deed==Deed.Garrison)Consider(e.at,5,"Garnizon itirazını sürdürüyor","Bir demirci de garnizona destek verdi. Görüşme süresi dolana dek demir arabaları bekleyecek.",2);
                if(e.phase==EventPhase.Cancelled && e.action==WorldAction.Conditions)
                    Consider(e.at,4,"Geçit açık kalacak","Geçiş koşulları değişti. Kale ile maden vekili arasındaki görüşme sona erdi.",0);
            }
            var reports=world.News.Reports;
            for(int i=reports.Count-1;i>=0;i--)
            {
                var report=reports[i];
                if(report.At<cutoff-3*WorldEvents.Day)break;
                foreach(var a in report.Trail)
                {
                    if(a.To!=Party.People)continue;
                    if(report.Kind==NewsKind.Allegation && a.Evidence==Evidence.Correction)
                        Consider(a.At,7,"Köprü sicilinden düzeltme","Kayıp sanılan demire el konmadı. Narin’in gönderdiği sicil, yükün köprüde bekletildiğini doğruladı.",4,"Köprü sicili");
                    if(report.Kind==NewsKind.Order && a.Evidence==Evidence.Rumor)
                        Consider(a.At,1,"Pazarın dilindeki sipariş",report.Title+" hakkında çarşıda konuşuluyor. Teslimatın ayrıntıları henüz kâtibe ulaşmadı.",5,"Pazar söylentisi");
                }
            }
        }
    }
}
