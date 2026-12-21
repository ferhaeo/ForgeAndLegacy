# Forge and Legacy • Oyun tasarım belgesi v2.0

**Cadia Krallığı | PC / Windows | Tek oyunculu simülasyon**

Oyuncu kendi adını taşıyan bir demirci olarak küçük bir dükkânı işletir. Nerede cevher arayacağına, ne üreteceğine ve kiminle çalışacağına kendisi karar verir. Ana hikâye zorunluluğu ve sabit bir bitiş yoktur. Aşağıdaki kararlar tasarım hedefidir. Uygulama durumu README dosyasında izlenir.

## Bir iş günü

Bir avcı demir hançer ister. Oyuncu stoktan teslim edebilir veya demir açısından zengin kayalıklara yürüyebilir. Dönüş yükü arttıkça hareketi yavaşlar. Atölyede cevheri külçeye dönüştürür, hançeri döver ve avcıya satar. Bu örnek, ilk oynanabilir prototipin sınırlarını belirler.

- Bir gün 48 gerçek dakika, bir oyun dakikası iki saniye sürer. Uyku zamanı ilerletir. Takvim ve mevsim süreleri henüz açık.
- FPS ile dolaşım ve üretim, izometrik 3D ile işletme yönetimi. İki kamera aynı envanteri ve dünya durumunu gösterir. Dükkân sabit planlıdır. Ekipman noktaları ve genişletmeler önceden tasarlanır.
- Oyuncu isim, cinsiyet, yüz, görünüş ve geçmiş seçer. Ortak başlangıç küçük bir dükkândır. Geçmişe özgü avantajlar ve bağlantılar sonraki uzmanlıkları kısıtlamaz. Miras hikâyesi zorunlu değildir.

## Dünya ve keşif

**Öncelik, manzaraları ve bölgesel kaynak farklarıyla keşfe değer yarı açık bir dünya kurmak.** Kasaba, çiftlikler, orman yolları ve maden girişleri arasında serbestçe yürünür. Maden içleri ayrı yüklenir. Uzak şehirler müşteriler, haberler ve ticaretle temsil edilir.

Prototipte iki rota önerisi var. Kısa dere yolunda bakır, uzun kayalık sırtta demir daha sık bulunur. Sırttan kasabanın ve iki yolun görülebildiği bir seyir noktası eklenir. Testte oyuncu mini harita olmadan yolunu bulabilmeli ve ikinci seferinde ihtiyacına göre rota seçebilmelidir. Nihai boyut, bölge isimleri ve oranlar açık.

- Yürüme, koşma ve önceden keşfedilmiş belirli noktalara hızlı seyahat. Yolculuk oyun zamanını ilerletir.
- Kazmayla nişan alıp darbe vurma, damarın kademeli kırılması ve cevher toplama. Kazma kalitesi erişimi ve verimi etkiler. Derin katlar daha tehlikelidir.
- Gerçekçi kurgusal Orta Çağ. Fare, akrep ve kurt gibi doğal hayvanlar bulunur. Büyü ve mistik yaratık yoktur. Gerçek alaşımlar yanında büyüsüz kurgusal nadir metaller mümkündür. Bazı malzemeler yalnızca özel ilişkiler ve maceracılarla edinilebilir.

## Üretim ve ticaret

1. Cevheri erit, külçe ya da alaşım hazırla.
2. Külçeyi ısıt, maşayla örse taşı ve zamanlamalı darbelerle döv.
3. Soğut ve uygun ürünleri bile. Malzeme, alet, ustalık ve performans kaliteyi belirler. Üç kademe düşük, normal ve yüksek.
4. Basit siparişi stoktan veya üretimle karşıla ve ödemeyi al. Teslim süresi ve sözleşme cezası yok. 100 gümüş otomatik olarak 1 altına çevrilir. Fiyatlar henüz belirlenmedi.

İlerleyen Alpha sürümlerinde savaşlar, kıtlık, arz ve talep fiyatları etkiler. Açık artırmaya uygun ürünlerde piyasanın çok üstünde açılış fiyatı ticari itibarı zedeleyebilir.

## İhtiyaçlar ve risk

Sağlık, enerji, uyku, açlık ve yaralanma takip edilir. Hijyen kozmetiktir. Açlık tek başına öldürmez. Envanter kilogramla sınırlıdır, yuva sınırı yoktur. Ağır yük hareketi yavaşlatır ve enerji tüketimini artırır. Çanta ve ekipman kapasiteyi yükseltir.

Sınırlı saldırı ve blok, kendi ekipmanını kullanma, kaçma ve paralı asker desteği vardır. Bayılan oyuncu şifacıda 6–12 oyun saati sonra uyanır. Tedavi ücreti öder ve o seferde topladığı cevherin %10–25’ini kaybeder. Koruma kaybı azaltır. Kişisel ekipman korunur. Kalıcı ölüm ve tedavi sonrası geçici sağlık cezası yoktur.

## Kasaba ve ilerleme

NPC’lerin program, kişilik, mesleki ihtiyaç, hava tepkisi, yakınlık ve ticaret hafızası ayrı geliştirilir. Taverna tanışma, asker ofisi koruma, maceracı loncası nadir malzeme bağlantıları sağlar. Çıraklar rutin işleri devralır. En üst kalite özel üretimler oyuncuya kalır.

Demircilik, madencilik, ticaret, liderlik, sosyal ilişkiler ve araştırma ayrı deneyim kazanır. Basit tekrarların getirisi sınırlanır. Başarımlar ve özel koşullar ustalık açar. Sıfırlama sınırlıdır. Demircilik, ticaret, sosyal çevre ve asilzadeler nezdindeki itibar ayrı izlenir. Acemiden köy demircisine, ustalığa, bölgesel ustalığa ve kraliyet demirciliğine yükselmek isteğe bağlı hedeflerdir.

## Sunum ve kayıt

- Gerçekçi, düşük depolama ve donanım maliyetli 3D. Yönsel çevre sesleri, maden yankısı, malzemeye özgü darbeler, bölge ve saate uygun müzik. Yazılı diyalog ve kısa sesli tepkiler.
- Minimal HUD sağlık, enerji, etkileşim, saat ve para gösterir. Mini harita yok. Türkçe ve İngilizce metinler genişletilebilir dil tablolarında tutulur.
- Manuel, otomatik, F5 hızlı kayıt ve F9 hızlı yükleme. Birden fazla yuvada karakter, gün, süre ve para özeti.
- Unity 6 URP ve C#. GTX 1050 Ti düşük ayarlarda 30 FPS, RTX 3050 dizüstünde 1080p orta ayarlarda 60 FPS ve 5–8 GB kurulum ölçülmemiş hedeflerdir.

## Yayın

Ayrı demo yok. Önce özel prototip, ardından ücretli Steam Erken Erişim ve Alpha güncellemeleri, Beta ve 1.0. İlk satıştan önce tekrarlanabilir üretim ve ticaret döngüsü, keşif, kayıt güvenilirliği, iki dil ve performans doğrulanmalı. Co-op, serbest inşaat, gelişmiş madencilik, ek diller ve daha ayrıntılı ihtiyaçlar sonraki değerlendirmelerdir.
