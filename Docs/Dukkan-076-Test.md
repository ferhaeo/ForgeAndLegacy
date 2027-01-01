# Kapı Zili · 0.7.6 test raporu

Windows x64 üzerinde Unity 6000.7.1f1 ile üretilen sürüm, ses kapalı olarak arka planda çalıştırıldı. Kontrollerin kayıt dizinleri normal oyundan ayrı tutuldu.

## Sonuçlar

| Ortam | Sonuç |
| --- | --- |
| .NET Release ve uzun süre testi | 664 kontrol geçti |
| Unity Play Mode ve menü tıklamaları | 492 kontrol geçti |
| Windows ilk gün, kayıt ve ziyaretler | 103 kontrol geçti |
| Windows dünya, ayarlar ve admin | 112 kontrol geçti |
| Genel oynanış | CADIA CHECK True |
| Windows ZIP | 200 dosya, CRC ve kaynakla SHA-256 eşleşmesi |
| ZIP’ten çıkarılan kopya | İlk gün ve kayıt grubundaki 103 kontrol yeniden geçti |

Aynı senaryolar birden çok ortamda çalıştığından toplam sayı verilmedi.

## Gerçekleşen senaryolar

- Eren’in dükkân anlatımı, iki tabela, kapı, dışarıdaki gazete, üç farklı noktada müşteri karşılama, bekletme, uğurlama ve çıkıştan vazgeçme denendi. Üç müşteri varken kapanıştan vazgeçilince üçü de kaldı. Kapanış onaylandığında hepsi ayrıldı.
- 75 gümüşlük hançerde düşük bütçeli bir yolcu için stok ve para sabit kaldı. Yeterli bütçeyle düğmeye basıldığında bir hançer satıldı ve ikinci işlem reddedildi. Yerleşik müşteriden doğru kişinin sipariş ekranına geçildi.
- 28 şehir sakininin tamamı için açık sipariş varken hiçbiri ikinci bir iş istemedi. Yoldan geçenler gelmeye devam etti. Dükkân kapanınca önceden kabul edilen işler korundu.
- Bekleme süresi uzatılan müşterinin kaydı yüklendi. Kapı zili yeniden tetiklenmedi. Yüklenen durum ile kesintisiz oturumun sonraki 35 oyun saatinde ziyaretçiler, bütçeler ve çıkışlar eşleşti. Hatalı bir kayıtta aynı ziyaretçi iki kez yazıldığında temiz yedek kullanıldı.
- Önceki sürüm biçimindeki örnek kayıt boş ve kapalı dükkânla açıldı. Sokakta kayıt alıp dönme, misafir varken dinlenmenin önlenmesi, madene geçiş ve kapıdan uzaklaşınca kapanma sınandı.

## Simülasyon

Sabit tohumla 45 oyun gününü tek adımda ilerletmek, 64.800 birer dakikalık adımla aynı kalıcı dükkân durumunu üretti. 1.132 yerel ziyaret ve 869 yolcu ziyareti oldu. 28 sakinin hepsi geldi, eşzamanlı ziyaret sayısı üçü aşmadı. Bu örnekte dükkân gece de açık bırakıldı.

3.650 oyun günlük ayrı test son ölçümde 183 ms sürdü. Son dükkân durumunun .NET testindeki JSON karşılığı 732 bayttı. Bu değer oyun kaydının tamamını veya Unity’nin bellek tüketimini ölçmez.

## Görüntü performansı

RTX 3050 Laptop GPU, Ryzen 7 7445HS, Direct3D 12, 1920 × 1080, PC kalite ayarı. Her açı için 45 ısınma karesi ardından 240 kare ölçüldü. Gerçek oyun kamerası hedef dokuya çizildi ve tek piksel okunarak GPU beklendi. Sonuçlar bu arka plan çalıştırmasına ait. Açık pencerede, farklı donanımda veya başka uygulamalar çalışırken değişebilir.

| Sahne | Ortalama FPS | Ortalama kare süresi | Yüzde 95 kare süresi |
| --- | ---: | ---: | ---: |
| Girişten ocak | 118,95 | 8,41 ms | 9,20 ms |
| Kapıya doğru, ziyaretçi yok | 96,09 | 10,41 ms | 11,42 ms |
| Aynı açı, üç ziyaretçi | 87,19 | 11,47 ms | 12,69 ms |
| Yol | 50,04 | 19,98 ms | 22,29 ms |
| Pazar | 53,00 | 18,87 ms | 20,05 ms |
| Tezgâh | 73,46 | 13,61 ms | 15,58 ms |
| Akşam | 43,08 | 23,21 ms | 24,76 ms |
| Gece | 58,30 | 17,15 ms | 18,68 ms |

Aynı açıda üç ziyaretçi ortalama kareye yaklaşık 1,06 ms ekledi. Unity’nin ayırdığı bellek iki ölçümde de tam MiB olarak 582 göründü. Dış dünyadaki akşam sahnesi en yavaş açıydı. Kapı zili için olay kontrolü yapıldı. Sesin şiddeti ve tınısı kulakla değerlendirilmedi.
