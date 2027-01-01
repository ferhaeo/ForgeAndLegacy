# Ustanın Sözü · 0.7.5 test raporu

Windows x64, Unity 6000.7.1f1, Direct3D 12. Testler ayrı kayıt dizinleri kullanıyor. Oyun, kullanıcının masaüstünde pencere açmadan ve ses çıkarmadan çalıştırıldı.

## Kabul kontrolleri

| Ortam | Kontrol |
| --- | --- |
| .NET Release, yük testleri açık | 628 kontrol |
| Unity Play Mode ve menü etkileşimleri | 473 kontrol |
| Windows ilk gün, kişisel işler ve eski kayıtlar | 87 kontrol |
| Windows dünya, admin, kayıt ve ayarlar | 112 kontrol |
| Genel Windows oynanışı | CADIA CHECK True |
| Dağıtım paketi | 199 dosyada CRC ve kaynakla SHA-256 eşleşti |
| ZIP’ten çıkarılan Windows oyunu | İlk gün ve kayıt sınamaları yeniden geçti |

Kontroller birbirini kapsayabildiği için sayılar toplanmıyor.

- 28 kişinin tamamına aynı anda farklı işler verildi. Her kişi için ilk ihtiyaç, konuşmayı tekrarlama, söz vermeden ayrılma, ikinci siparişi engelleme ve kayıt sonrası eşleşme sınandı.
- Kaya için ücretli teslimat, Selka için iki külçelik bedelsiz iş ve Cem için reddedilen yüksek teklif aynı oturumda denendi. Teslim düğmesi atölye dışında işlem yapmıyor. Stok yetersizken kısmi ödeme alınmıyor. Raftaki mal depoda sayılmıyor. Kabul edilen fiyat sabah ilanı değişince korunuyor.
- Rauf’a işini sorduktan sonra ayrılıp dönüldü. İlk denemede köprü haberi, yarım kalmış konuşmayı karşılamada gölgeliyordu. Konuşma önceliği değiştirildi. Her iki şehir konusu da ayrıca erişilebilir kaldı.
- Tam son dakikada kaydetme, yükleme, bir dakika geç kalma, tekrar yükleme, bozuk kayıttan yedeğe dönüş, aynı siparişi ikinci kez teslim etme ve admin modundan çıkma kontrol edildi.
- Eren’in haberi varıştan önce süreyi değiştirmiyor. Rauf ve Kaya kendi haberlerini sırasıyla 60 ve 150 dakika sonra alıyor. Yeni tekliflerde altı saat ek süre var. Cem ve Selka iskeledeki arbede sırasında, Narin kayıp demir haberi sürerken daha erken teslim istiyor.

## Bellek ve güven

Her kişinin son yedi günde en fazla 12 gündelik izi ve en fazla 32 iş sonucu saklanır. En eski ayrıntı çıktığında toplamlar ve güven kalır. Açık söz ayrı bir kayıttadır. Aynı gün defalarca soru sormak kişisel güveni değiştirmez. Gecikme, ücret reddi, bedelsiz yardım ve ücretli teslimat kişisel sonuç doğurur. Başka kişiler veya loncalar bu sonuçtan otomatik puan almaz.

Oyun saati en yakın uyarı, vade veya unutma zamanına kadar yalnızca sıradaki eşikle karşılaştırılır. Süre atlanınca gecikme atlanan zamanın sonuna taşınmaz. Bitiş dakikasının bir sonrasına işlenir. Bekleyen uyarıyı teslimat iptal eder. Kayıttan dönüşte geçmiş uyarılar tekrar çalmaz.

Kayıt nesli 9, dünya geçmişi şeması 3. Önceki nesillerde kişisel işler boş başlar. Günlük, tanışmalar ve mevcut dünya olayları taşınır. Normal kayıtlar Promises, admin kayıtları Admin075 dizinlerindedir.

## Yük deneyi

10 ve 100 yıllık günlük ilerleme ile tek seferde zaman atlama kişisel durumlar için aynı sonucu verdi. Ayrı bir testte 100.000 bedelsiz iş tamamlandı. Son .NET koşusunda bu döngü 141 ms sürdü. Sonuçların ve özetlerin kişisel JSON verisi 57.654 bayttı. 100.000 boş zamanlayıcı çağrısında ölçülen ek tahsis 0 bayttı. Sayılar yalnızca çekirdek modeli kapsar. Tam Unity kaydı, oyuncu günlüğü, dünya geçmişi ve çizim maliyeti bu hesaba dahil değildir. Bilgisayar kullanımda olduğu için karşılaştırmalı FPS testi yapılmadı.

## Tekrar çalıştırma

```powershell
$env:CADIA_STRESS = "1"
dotnet run --project Tests/CoreTests.csproj -c Release
```

Unity Play Mode giriş noktası WorkshopPlay.Run. Derleme giriş noktası CadiaBuild.Windows. Ayrı bir çalışma dizininde Windows oyuncusunu -batchmode -noaudio -cadiaCheck -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -force-d3d12 ile çalıştır. İlk gün için -introCheck, dünya için -worldCheck ekle. Her koşu için ayrı -logFile yolu kullan.
