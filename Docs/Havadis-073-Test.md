# Cadia Havadisi · 0.7.3 doğrulama

Windows 64 bit, Unity 6000.7.1f1, Direct3D 12. Sürüm yerel olarak derlendi. Testler ayrı çalışma ve kayıt klasörlerinde koştu.

| Denetim | Sonuç |
| --- | --- |
| .NET çekirdek testleri | 516 kontrol geçti |
| Unity Play Mode ve menü tıklamaları | 419 kontrol geçti |
| Windows dünya, kayıt ve ayarlar | 108 kontrol geçti |
| Windows ilk gün, sancaklar, ilan ve günlük | 34 kontrol geçti |
| Windows genel oyun akışı | CADIA CHECK True |
| Windows derlemesi | Succeeded, 0 hata |
| ZIP içeriği | 197 dosyanın CRC ve kaynak dosyayla SHA-256 karşılaştırması geçti |
| ZIP’ten çıkan oyun | İlk gün testi tekrar geçti |

## Özellikle sınanan durumlar

- 06.59’da boş pano, 07.00’de yeni baskı. Kapı ve ilan etkileşimleri ayrı hedefler. Sabah değişse de yeni sayı okunana dek defterde eski suret kalıyor.
- Aynı makale iki kez kopyalanmıyor. Sol sayfada manşet ve yerel duyuru beraber okunabiliyor. Geri ve ileri sayfa düğmeleri, Türkçe not, düzenlemeyi iptal etme, kaydetme ve yükleme sınandı.
- Eski kayıt denemesinde yeni günlük alanlarını içermeyen bir v7 kaydı üretildi ve ilerleme korunarak okundu. Kullanıcının kişisel kayıtlarıyla test yapılmadı.
- Aynı sabah basılmış metin oyuncu kararından sonra değişmiyor. İlk ilan ertesi günkü kararı önceden göstermiyor. İmza atılmadan geri dönülebiliyor. Şahit, özel suret ve kamuya ulaşmış düzeltme farklı sonuçlar veriyor.
- 125 sabahı tek tek geçirmenin ve doğrudan zaman atlamanın baskıları karşılaştırıldı. Oyuncu müdahale etmezse ambargo başlayıp bitiyor. İki hane anlaşsa da yerel tartı kavgası gerçekleşiyor.
- Altı fiyat artışı, uygun siparişlerde ödeme, boş rafta ödeme yapılmaması ve sabah yedide normal fiyata dönüş sınandı.

## Tekrarlama

Çekirdek testleri için proje kökünde `dotnet run --project Tests/CoreTests.csproj -c Release` çalıştır. Unity’de `WorkshopPlay.Run` ve `CadiaBuild.Windows` girişlerini sırayla kullan. Her Windows denemesini yazılabilir ayrı bir çalışma klasöründe, kendine ait Logs alt klasörü ve mutlak günlük dosyasıyla başlat.

- `ForgeAndLegacy.exe -cadiaCheck -introCheck -logFile <dosya>`
- `ForgeAndLegacy.exe -cadiaCheck -worldCheck -logFile <dosya>`
- `ForgeAndLegacy.exe -cadiaCheck -logFile <dosya>`

Bu denemeler otomatik oynanış ve görsel kontrolleri kapsar. Uzun süreli performans ölçümü ve insan oyuncuyla kullanılabilirlik testi yapılmadı.
