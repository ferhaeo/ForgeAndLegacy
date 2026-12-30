# Meydanın insanları · 0.7.4 test raporu

## Sonuç

Yerel Windows x64 paketi derlendi. Bütün kayıt denemeleri ayrı test klasörlerinde yapıldı. Aşağıdaki sayılar başarılı kontrolleri gösteriyor. Ayrı senaryolardaki benzer kontroller toplanmadı.

| Denetim | Sonuç |
| --- | --- |
| .NET çekirdek, uzun simülasyon ve yük | 570 geçti |
| Unity Play Mode, fizik ve menü tıklamaları | 459 geçti |
| Windows dünya, kayıt, admin ve ayarlar | 110 geçti |
| Windows ilk gün, NPC, pusula ve günlük | 78 geçti |
| Windows genel oyun akışı | CADIA CHECK True |
| Derleme | Succeeded, 0 hata |
| ZIP | 198 dosya, CRC ve kaynakla SHA-256 karşılaştırması geçti |
| ZIP’ten çıkarılmış oyun | İlk gün ve NPC kontrolleri tekrar geçti |

## Ne sınandı?

- 28 kart ve 112 ayrı olay repliği. Ters sırayla yükleme, yanlış lonca, eksik metin, mükerrer kimlik, bozuk ve yinelenen bağlar. 52 bağın altısı gizli. Kalan 46 bağ iki yönden konuşulabiliyor. Herkese açık ilişkiler üzerinden 28 kişiye de erişilebiliyor.
- 28 kişinin her biri için gündüz meydanında engel olmayan bir konuşma noktası bulundu. Bu deneme bir andaki fizik ve görüş çizgisi kontrolü. Beş lonca temsilcisinin yanına ayrıca Windows oyununda gidilip etkileşim çalıştırıldı.
- Rauf’un Kaya’yı tanıtması, pusula hedefinin kayıtta kalması, aynı loncadan Selka ile konuşunca kaybolmaması. Kamera açısının geri gelmesi, tekrar tanışmada farklı selamlama, yinelenmeyen notlar ve 28 geçmişin kaydı.
- Eren’in haberi 60 dakika sonra Rauf’a, 150 dakika sonra Kaya’ya ulaşıyor. Narin görgü tanığı. Köprü söylentisi 30 dakika sonra halka yayılıyor. Sicilin yayımlanmasından 90 dakika sonra düzeltme halka ulaşıyor. Eski düzeltme yeni olayı etkilemiyor. Gizli suret konuşma konusu olmuyor.
- Cem’in aynı gün hem iskeleyi hem köprüyü anlatması, fiyat farkının ilandan gelmesi ve Selka’nın tartıyla ilgili sözleri. Kuzey Yolu’nda uzlaşma iskeledeki kavgayı engellemiyor.
- 0.7.3 günlüğündeki tanışma notlarının korunması, kaydedilmemiş konuşmaların uydurulmaması, admin oturumundaki notların geri alınması. Eski kayıtların üzerine yazılmıyor.

## Mimari

Sabit profiller ve bağlar Assets/Resources/Cadia/Townspeople.json dosyasından okunuyor. Dizideki sıra yerine kişi kimliği kullanılıyor. Yüklemede kimlik ve lonca eşleşmeleri, replikler, bağlar ve ağın erişilebilirliği denetleniyor. Yazarın özel açıklamaları oyun verisinde yok.

NewsDesk, teslim edilmiş ve kabul edilmiş haberleri dünya başına tek TownSignals nesnesine iletiyor. Yalnızca ilgili haber türü ve alıcı bilgi durumunu değiştiriyor. Kaynak olay numarası eski olayın yeni habere karışmasını önlüyor. Görüşme açılırken mevcut saat ve gazete baskısından o an konuşulabilecek konular seçiliyor. Her karakter her karede geçmişi taramıyor. Tanışma, hikâye, dilek ve hedef dört tamsayı ile tutuluyor. Oyuncunun okuduğu ve yazdığı notlar ayrıca günlüğe giriyor.

32 metre içinde hareket her karede, 32–80 metre arasında dört karede bir, 80–100 metre arasında on iki karede bir güncelleniyor. Görüş sınırı 100 metre. Uzakta ve gece pazar uyuyor. Pusula yürüyen karakterin yerini rotanın geçen süresinden hesaplıyor. Işınlanma ve uyanışta konum aynı karede güncelleniyor.

## 0.7.3 ve 0.7.4 karşılaştırması

Unity 6000.7.1f1, Direct3D 12, RTX 3050 Laptop GPU, Ryzen 7 7445HS, PC kalite ayarı, 1920 × 1080 render hedefi, vSync kapalı. Her sürümde bir ısınma turu ve üç ölçüm turu. Sabit kamera konumları, aynı oyun saatleri ve yeni oyun durumu. Her sahnede ilk 45 kare atıldı ve ardından 240 kare ölçüldü. Değerler üç turun medyanı. P95, karelerin %95’inin tamamlandığı süre. Daha düşük süre daha iyi.

| Sahne | P95 eski → yeni (ms) | P99 eski → yeni (ms) | P95 farkı | Unity belleği eski → yeni (MiB) |
| --- | --- | --- | --- | --- |
| Atölye | 10,08 → 8,53 | 10,62 → 8,83 | −%15,37 | 624 → 625 |
| Yol | 18,09 → 16,87 | 18,56 → 17,22 | −%6,73 | 738 → 729 |
| Gündüz pazarı | 17,39 → 16,15 | 17,86 → 16,63 | −%7,11 | 738 → 733 |
| Tezgâh | 13,22 → 12,07 | 13,92 → 12,50 | −%8,67 | 742 → 734 |
| Akşam | 21,30 → 20,05 | 21,68 → 20,51 | −%5,83 | 751 → 746 |
| Gece | 16,37 → 14,90 | 17,16 → 15,19 | −%8,99 | 747 → 746 |

Hiçbir sahnede %5 yavaşlama eşiği aşılmadı. Kamera her kareyi ekran dışında çiziyor ve GPU’dan bir piksel okunmasını bekliyor. Ölçüm render ve bekleme süresini de içeriyor. Konuşma açıkken menü çizimi veya normal ekrandaki FPS bu tablodan çıkarılamaz. Turlar sırayla koştu. Donanım yükü ve sıcaklığı fark yaratabilir. Özellikle atölyedeki değişimi yalnızca NPC koduna bağlamak mümkün değil.

## Uzun oyun ve toplu haber yükü

- 10 ve 100 yıllık testlerde birer dakikalık ilerleme, toplu atlama ve JSON’dan yeniden oynatma eşleşti. Stres takvimi yılda 365 gün kullanıyor. Ayrı bir denemede 52 hafta boyunca her hafta bekleyen haberlerle kayıt yeniden kuruldu ve kesintisiz simülasyonla karşılaştırıldı.
- 100.000 ticaret haberi ve bir köprü olayıyla toplam 100.006 dünya kaydı ve 299.996 teslimat işlendi. .NET Release altında simülasyon 200,90 ms, bellekte JSON oluşturma 275,48 ms, okuma ve baştan oynatma 428,86 ms sürdü. Dünya geçmişi 36.160.074 bayt tuttu. Bunlar diske yazma veya tam Unity kayıt süreleri değil.
- 2.000 tekrarda iki teslimat ve konu sorgularının P95 / P99 süreleri 28 okuyucuda 0,4 / 0,4 µs, 100 okuyucuda 0,9 / 1,0 µs, 500 okuyucuda 4,4 / 4,6 µs. .NET sorgu döngüsünde ölçülen ek tahsis 0 bayt, GC duraklaması 0 ms. Bunlar aynı 28 profil üzerinde mantıksal sorgular. Sahne 28 model içeriyor. Unity’nin tüm kareleri ve menüleri için sıfır tahsis iddiası yok.
- Dünya geçmişi korunuyor ve yüklemede baştan oynatılıyor. Haftalık deneme doğruluk testi olarak kaldı. Uzun vadede geçmişin büyümesi kayıt boyutunu ve yükleme süresini artıracak. Kişisel güven puanları, sınırlı kişisel anı arşivi ve bağlar üzerinde otomatik haber aktarımı bu sürümde açılmadı.

## Tekrar çalıştırma

Proje kökünde PowerShell kullan.

```powershell
$env:CADIA_STRESS = "1"
dotnet run --project Tests/CoreTests.csproj -c Release
```

Unity test giriş noktası WorkshopPlay.Run. Windows kontrolleri ayrı çalışma klasörlerinde -cadiaCheck ile çalışır. İlk gün için -introCheck, dünya için -worldCheck, performans için -marketBench ve -force-d3d12 eklenir. Her performans turunun market-system.txt ve market-frames.csv dosyalarını Bench altında 73-0 ile 73-3 ve 74-0 ile 74-3 klasörlerine koy. Sıfırıncı tur ısınma içindir.

```powershell
python Tools/CompareMarket.py Bench
```
