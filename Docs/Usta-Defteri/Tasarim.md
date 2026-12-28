# Forge & Legacy · Usta Defteri
**Karar taslağı · Unity projesinden bağımsız**

Bir siparişi alırken oyuncu hangi işi yapacağını, hangi malzemeye ihtiyacı olduğunu ve sonunda ne kazanacağını görür. Defter hazırlığı ve takibi üstlenir. Usta işi tezgâhta yapar.

## Bir sabahın akışı

| Saat | Oyuncunun yaptığı iş | Dünyadaki sonuç |
|---|---|---|
| 08.10 | Uzun kılıç talebini inceler. | Namlu, kabza ve kabza başı depoda. Balçak eksik. |
| 08.10 | Çantadan bir demir külçesini depoya aktarır. | Yük 11 kg’dan 9 kg’a iner. |
| 08.30 | Örste külçeyi döver. | Bir külçe tüketilir, bir balçak hazır olur. |
| 09.25 | Montaj tezgâhında dört parçayı birleştirir. | Dört parça stoktan düşer. Depoya bir uzun kılıç girer. |
| 09.25 | Kılıcı rafa ayırıp müşteriye teslim eder. | Raf boşalır. 306 gümüş alınır, sipariş kapanır. |

Katalog fiyatı 245 gümüş. Oyun günlük talep bedelini fiyatın 5/4’ünü aşağı yuvarlayarak hesaplar. 295 gümüşle başlayan örnek kayıt teslimattan sonra 601 gümüşe ulaşır. Bu tutar kasadaki paradır. Malzeme maliyetleri düşülmediği için kârı göstermez.

## Dört ekranın görevleri

| Ekran | Ana karar | Önerilen erişim |
|---|---|---|
| Çanta | Hangi yükü taşıyacağım? | Her yerde incelenebilir. Çanta ile depo arasında yalnızca atölyede aktarım yapılır. |
| Depo | Neyi üretime bırakacağım, neyi satacağım? | Atölyede adet seçerek aktarım, rafa ayırma ve sarf malzemesi alımı. Tüccar cevher satmaz. |
| Atölye | Hangi tezgâhta hangi sırayla çalışacağım? | Tarif her yerde incelenebilir. İş yalnızca uygun tezgâhta başlar. |
| Mağaza | Kime, neyi, hangi bedelle vereceğim? | Ürün ve maden rafı, günlük sipariş, fiyat görüşmesi ve onarım kabulü dükkânda yönetilir. |

## Oyuna aktarılması önerilen kurallar

- **Malzemenin yeri** her an tek olmalı. Çantadaki, depodaki, iş için ayrılmış ve raftaki adetler ayrı tutulmalı. Eksik ürünün satırı önce nerede bulunduğunu göstermeli. Bulunmuyorsa tarife, tüccara veya maden bölgesine yönlendirmeli.
- **Üretim** için defterden bir tarif seçilir ve sıradaki tezgâh işaretlenir. Başlarken malzeme ayrılır. Ocakta ısı ve yakıt, örste vuruş zamanı, montajda uygun parçalar, bilemede kesici ağız kontrol edilir. Soğuyan parça tekrar ısıtılabilir. Oyuncu ara verdiğinde parça tezgâhta kalır.
- **Zaman** defteri incelerken durur. Aktif tezgâhta geçen süre ikinci kez tarif süresi olarak eklenmemeli. Taslakta fiziksel çalışma yerine tarif süresi tek onayda ilerler.
- **Mağaza** için müşteri açık dükkânda uygun rafı inceler. Etiket fiyatını kabul eder, teklif verir veya ayrılır. Teklif reddedilirse para ve stok değişmez. Bir müşteri aynı ürünü satın alırken sipariş teslimatı ikinci kez yapılamaz.
- **Onarım** kabul edilirken müşteri eşyasının hasarı, gereken malzeme, ücret ve süre gösterilir. Eşya müşteriye ait kalır. Satış listesine giremez. Ücret yalnızca teslimatta alınır.

## Önce hangi temeli kuralım?

1. **Stok ve kayıt** — tek işlemde eksiltme ve ekleme, ağırlık sınırı, eski kayıttan geçiş ve hatalı işlemi geri alma.
2. **Çanta ve depo** — adet, toplu aktarım, filtre, arama, sarf tedariki ve raf ayırma.
3. **Atölye** — ilk uçtan uca tarif olarak uzun kılıç, yarım işi kaydetme ve kaldığı yerden devam. Ardından diğer tarifler.
4. **Mağaza** — tek ürünün raftan teslimine kadar müşteri akışı, günlük talepler, fiyat görüşmesi ve onarım.
5. **Birleşik oyun testi** — çanta doluyken aktarım, yetersiz para, son ürün, teklif reddi, yarım iş, gün değişimi, kayıt yükleme ve iki kez ödeme kontrolü.

## Bu denemenin sınırları

HTML dosyası oyunun 38 katalog kaydını, 29 tarifini, eşya görsellerini ve fiyatlarını kullanır. Örnek envanter, tek günlük sipariş listesi, adetli aktarım, %80–95 pazarlık aralığı ve 44 gümüşlük onarım örnek kararlardır. Müşteri hareketleri, maden saflığı, potada artan metal, zamanlı vuruşlar ve kalıcı kayıt bu menü denemesinde simüle edilmez. Grafik ve animasyon çalışmaları final aşamalarına bırakılmıştır.
