# Forge & Legacy 0.7.2 · Test raporu

## Sonuç

29 Aralık 2026 · Windows x64 · Unity 6000.7.1f1 · Direct3D 12

| Grup | Başarılı kontrol | Kapsam |
|---|---:|---|
| .NET çekirdek | 449 | Haber akışı, olay motoru, ticaret, kayıt tekrarları, zaman ve ilişkiler |
| Unity Play Mode | 384 | Atölye, karakter, harita, haberler ve ayar ekranı etkileşimleri |
| Windows oyuncusu | 108 | JSON geçişi, tanık, teslim süresi, tuşlar, ses, kamera ve görüntü |
| Toplam | **941** | 0.7.1’deki 808 kontrolden 133 fazla |

Sayılar test programlarının ayrı başarılı kontrol satırlarıdır. Tekrarlanan koşular, performans kareleri, genel oynanış turu ve ZIP’ten çıkarılan kopya toplamda ikinci kez sayılmadı. Son koşularda başarısız kontrol yok.

## Haber ve ilişki simülasyonu

Aynı işlemler biri her dakikayı ayrı işleyen, diğeri gün atlayan iki dünyada çalıştırıldı. Olay geçmişi, bekleyen haber sayısı, güven değişimleri, ulaşılan taraflar ve zamanlar karşılaştırıldı. Son dünya ayrıca JSON dosya biçiminden geri kuruldu. Üç sonuç da eşleşti.

| Oyun süresi | Dakika | Olay defteri | Haber | Bilgi güncellemesi |
|---|---:|---:|---:|---:|
| 10 yıl | 5.256.000 | 1.340 | 730 | 2.584 |
| 100 yıl | 52.560.000 | 13.379 | 7.296 | 25.818 |

- Yıl 365 gün kabul edildi. Uzun koşuda 13 günde bir teslimat, 17 günde bir satış ve 39 günde bir yeni gerilim denendi. Kamuya açıklama, tanık bulunan ve bulunmayan gizli teslimatlar birlikte işletildi. Bu, kural motorunun testi. Unity sahnesi 100 oyun yılı boyunca açık bırakılmadı.
- **Kaos testi** 17, 271, 991 ve 2072 başlangıç değerleriyle toplam 4.800 işlem içerdi. Kararlar, geçiş izni, karışık zaman atlamaları, rastgele taraflar, tekrarlanan seçenekler ve kayıt yüklemeleri kullanıldı.
- **Çıkmaz testi** 96 farklı güven, geçiş izni, önceki iş ve karar bileşimini kapsadı. Süre bitimlerinde ambargo ve bekleyen haberler sona erdi. Yeni görüşme açılarak kefaletle sonuçlandırılabildi.
- **Çapraz olaylar** kapsamında asılsız iddianın düzeltilmesinin ambargoyu kaldırmadığı, belgenin tek karara izin verdiği, güçlü kanıtın söylentiyle gerilemediği ve muhafızın hem alıcı hem tanık olduğu durumda aynı olaydan iki ceza almadığı doğrulandı.
- **Kayıtlar** için yolda kalan haberler, on tekrar yüklemede tek ödül, bozuk ana dosyadan yedeğe dönüş, geçersiz kaynak ve değiştirilen tanık bilgisi denendi. Eski sürüm geçişleri kontrollü dosyalarla sınandı. Kullanıcının kayıtları değiştirilmedi.
- Ayrı 3.650 günlük yoğun ticaret testinde her gün bir satış ve bir talep işlendi. Güven tavana ulaştıktan sonra belgeler oluşmaya devam etti. 7.306 kalıcı olay kaydına karşılık 75 gerçek güven değişimi oluştu.

Bu kontroller mevcut kuralların sınanmış yollarını kapsar. Gelecekte eklenecek kurallar ve tüm olası oyuncu dizileri için çakışmazlık garantisi vermez.

## Ayarlar ve arayüz

- Mevcut IMGUI düzeni korundu. Ana menü ve F1 üzerinden giriş, çakışma uyarısı, iptal, ana ses önizlemesi, kamera, kare hızı ve varsayılana dönüş düğmeleri editörde tıklanarak denendi. 1280×720 ve 1920×1080 görüntüleri alındı.
- 38 varsayılan eylemin tamamına ayrı ayrı yeni tuş atanabildi. Oyun içi yönlendirmelerde örnek tuşlar, JSON’a yazma ve geri okuma, bozuk tercihlerden dönüş, yanlış aralıklar, kamera ve ses kanalları sınandı. Fiziksel klavye modellerinin tamamı elle denenmedi.
- Windows’ta URP çizim ölçeği, gölge mesafesi ve FPS limiti kontrol edildi. Pencere 1280×720’den 960×540’a geçti. Geri sayımın sonuna test tarafından hızlandırılarak onaysız değişikliğin geri alındığı ve kaydın değişmediği görüldü. İlk testte sabit süreli bekleme erken sonuç verdi. Son testler pencere boyutunu kareler boyunca izleyerek doğruladı. Kenarlıksız tam ekran ve çoklu monitör geçişleri elle sınanmadı.
- Eren’in yakındaki kişiyi görmesi, arkadaki ve uzaktaki kişiyi görmemesi, haberin 45 ve 90. dakikalarda farklı taraflara ulaşması oyuncuda denendi. Sahne görüş testi atölyede Eren’le sınırlı. Diğer kaynaklar olay kurallarıyla tanımlı.
- Arayüz için incelenen Unity 6000.7 belgeleri *IMGUI Controls* ve *IMGUI Layout Modes*. Ana değişiklikler CadiaOptions.cs, SettingsPanel.cs, NewsPanel.cs, NewsDesk.cs, WorldEvents.cs ve Fellowship.cs içinde. Sahne dosyası değiştirilmedi.

## 1080p performans

ZIP’ten açılan kopya, RTX 3050 Laptop GPU, Ryzen 7 7445HS, PC kalite profili ve VSync kapalı. Her noktada 45 hazırlık karesi hariç 240 kare ölçüldü. İlk kamera çıktısı 3,851 saniyede alındı.

| Konum | Ortanca | 95. yüzdelik | Ortalama kare/sn |
|---|---:|---:|---:|
| Atölye | 8,34 ms | 9,45 ms | 117,3 |
| Yol | 16,48 ms | 17,59 ms | 60,4 |
| Öğle pazarı | 15,92 ms | 16,85 ms | 62,6 |
| Satıcı | 11,89 ms | 12,70 ms | 83,5 |
| Akşam pazarı | 19,85 ms | 20,91 ms | 50,4 |
| Gece | 14,85 ms | 16,00 ms | 66,9 |

Akşam pazarı bu ölçümde 60 kare/sn altında kaldı. Sabit kamera, 1920×1080 dokuya çizim ve bir piksel geri okumasıyla ölçüldü. Serbest dolaşım sonuçları farklı olabilir.

## Paket ve tekrar

- Windows derlemesi sıfır hatayla tamamlandı. Unity lisans belirteci yenilemesi ve Direct3D bilgi kuyruğu sorgusuyla ilgili günlük uyarıları vardı. Çalışmalar sonuç verdi.
- ZIP içindeki 196 dosyanın CRC ve SHA-256 kontrolleri geçti. Arşiv ayrı bir klasöre açıldı. Çıkan kopyada 108 dünya/ayar kontrolü ve genel oyuncu turu tekrar geçti.
- Boyut 200.307.881 bayt. SHA-256 özeti `ef1104cac0051778b735e62f595c197e4b14c2c13caac33f0a56ebfed189187d`.
- Çekirdek için `dotnet run --project Tests/CoreTests.csproj -c Release`, Play Mode için `WorkshopPlay.Run` kullanılır. Windows testlerini ayrı çalışma klasörlerinde, Logs alt klasörüyle, 1280×720 pencere modunda ve her biri için ayrı `-logFile` yolu vererek çalıştır. Genel tur `-cadiaCheck`, dünya ve ayarlar `-cadiaCheck -worldCheck`, performans `-cadiaCheck -marketBench` seçeneklerini kullanır.
