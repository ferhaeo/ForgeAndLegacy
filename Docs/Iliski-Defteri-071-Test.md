# Forge & Legacy 0.7.1 · Test raporu

## Sonuç

Unity 6000.7.1f1, Windows x64 ve .NET 8 ile 808 kontrol geçti. Windows genel oynanış turu ve ZIP’ten tekrarlanan çalışmalar toplama dahil edilmedi.

| Grup | Geçen | Kapsam |
|---|---:|---|
| Çekirdek | 409 | 375 mevcut kontrol, 34 yeni ilişki, karar, alıcı ve kayıt kontrolü |
| Unity Play Mode | 366 | Atölye, madencilik, karakter, kayıt, IMGUI tıklamaları ve 5 yeni ilişki kontrolü |
| Windows dünya testi | 33 | Sürüm, süre, kayıt geçişi, bozuk dosya, yedek, test oturumu ve kalıcı güven |
| Toplam | 808 | Başarısız kontrol bulunmadı |

- Oyuncu denemesinde satış, normal raf satışı ve primli talep teslimi geçti. Defterde para farkları +26 ve +36 gümüş oldu. Test, gerçek satış ve talep işlevlerinden sonra ilişki durumunu kontrol ediyor.
- Editörde 1280×720 ve 1920×1080 görüntüleri incelendi. Tıklama testinde yön değiştirme, ön koşulu karşılanmayan kefalet, geçerli kefalet, güven geçmişi ve garnizon desteğinin sipariş bilgisine etkisi sınandı. Fiziksel U tuşu ve bütün olası oyun akışları manuel olarak denenmedi.
- Eski sürüm geçişleri kontrollü test dosyalarıyla çalıştırıldı. Kişisel kayıtlar kullanılmadı. Geçersiz olay zincirinden yedeğe dönüş, hasarlı ana dosyanın yedeği ezmemesi ve bozuk yeni nesilden eski nesle onaylı geçiş geçti.
- Windows derlemesi sıfır hatayla tamamlandı. Unity lisans istemcisi erişim belirtecini yenileyemediğiyle ilgili bir günlük satırı yazdı. Direct3D 12 bilgi kuyruğu sorgusunda da uyarı görüldü. Bunlar derlemeyi, oyuncu denemelerini veya kamera ölçümünü durdurmadı.
- ZIP içindeki 196 dosyanın CRC ve SHA-256 kontrolleri yapıldı. Arşiv ayrı klasöre açıldı. Aynı 33 dünya kontrolü ve genel oyuncu testi açılan kopyada tekrar geçti.

## Olay motoru

3.650 oyun günü, toplam 5.256.000 dakika. Tek tek dakika adımları ile toplu ilerleme aynı geçmişi oluşturdu. Her tekrar kilidinden sonra yeni gerilim başlatılan koşuda 94 ambargo açıldı, 93’ü süre sonunda kapandı ve 563 olay kaydı oluştu. Dakika adımlarının toplamı bu koşuda 159,56 ms sürdü. Bu sonuç Unity sahne çizimi veya oynanış FPS değeri içermez.

Ayrı sosyal stres testinde 3.650 gün boyunca her gün bir raf satışı ve bir kervan teslimi uygulandı. Güven tavana ulaştıktan sonra etkisiz tekrarlar defteri büyütmedi. Yeniden yükleme sonrası 75 değişiklik ve 81 kayıt vardı.

## 1080p kamera ölçümü

RTX 3050 Laptop, Ryzen 7 7445HS, Direct3D 12, PC kalite ayarı, VSync kapalı. Her açı için ilk 45 kare dışarıda tutuldu ve 240 kare ölçüldü. Toplam 1.440 ölçüm alındı. İlk kamera çıktısı 3,865 saniyede oluştu.

| Konum | Ortanca kare süresi | 95. yüzdelik | Ortalama kare/sn |
|---|---:|---:|---:|
| Atölye | 8,14 ms | 8,86 ms | 121,8 |
| Yol | 16,11 ms | 16,94 ms | 61,8 |
| Öğlen pazarı | 15,38 ms | 16,21 ms | 64,7 |
| Satıcı | 11,69 ms | 12,54 ms | 84,9 |
| Akşam pazarı | 19,01 ms | 19,97 ms | 52,3 |
| Gece | 14,27 ms | 15,03 ms | 69,7 |

Akşam pazarı bu koşuda 60 kare/sn altında kaldı. Test sabit kamera ile 1920×1080 dokuya çizim ve tek piksel geri okuması yapıyor. Serbest dolaşımda veya başka donanımda farklı sonuçlar alınabilir. Önceki sürümle eş koşullu bir kıyas yapılmadı.

## Tekrarlama

- Çekirdek için `dotnet run --project Tests/CoreTests.csproj -c Release` çalıştır.
- Editör Play Mode için `WorkshopPlay.Run` kullan. Sonuçlar Logs/WorkshopChecks.txt içine yazılır.
- Windows paketinde ayrı çalışma dizinleri ve ayrı `-logFile` yolları kullan. Genel tur için `-cadiaCheck`, dünya için `-cadiaCheck -worldCheck`, kamera için `-cadiaCheck -marketBench` ekle. Çalışma klasörlerinde Logs alt dizini oluştur.
- Windows ZIP boyutu 200.291.230 bayt. SHA-256 özeti `100dde051e6bad4063e26a3298f70e5075a5a14d463f332b84a74f562816668b`.
