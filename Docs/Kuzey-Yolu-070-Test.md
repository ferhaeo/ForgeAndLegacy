# Forge & Legacy 0.7.0 · Kuzey yolu · Test raporu

Unity 6000.7.1f1, Windows x64, .NET SDK 8.0.428. Bu çalışma örnek anlaşmazlık ve ambargo zincirini kapsıyor. Ekonomi veya hane yapay zekâsı için sonuç çıkarılamaz.

## Sonuçlar

| Grup | Geçen | Kapsam |
|---|---:|---|
| .NET çekirdek | 375 | Önceki 336 kontrol ve 39 yeni zaman, olay, kayıt ve yük testi |
| Unity Play Mode | 361 | Önceki 351 kontrol ile 10 yeni Admin paneli tıklama testi |
| Windows oyun dosyası | 20 | Yeni dünya, uzlaşma, gün atlama, gerçek JSON, yedek ve geri dönüş |
| Toplam | 756 | ZIP açıldıktan sonra tekrarlanan kontroller bu toplama katılmadı |

Standart Windows senaryosu da CADIA CHECK True döndürdü. Son Unity derlemesinde CADIA BUILD Succeeded 0 kaydı var. Windows arşivindeki 196 dosya tek tek SHA-256 ile kaynaklarıyla karşılaştırıldı. Çıkarılan paket 20 dünya kontrolünü yeniden geçti ve sıfır çıkış koduyla kapandı.

## Yalnız olay motorunun maliyeti

| Oyun günü | Dakika çağrısı | Defter satırı | Başlayan / biten ambargo | Süre (ms) | Ayrılan bellek (bayt) | JSON (bayt) |
|---:|---:|---:|---:|---:|---:|---:|
| 30 | 43.200 | 5 | 1 / 1 | 2,921 | 504 | 1.676 |
| 365 | 525.600 | 59 | 10 / 10 | 10,870 | 8.096 | 19.579 |
| 3.650 | 5.256.000 | 563 | 94 / 94 | 105,984 | 85.376 | 188.436 |

Release yapılandırmasında Stopwatch ile alınan tek koşu ölçümleridir. Test her 39. gün yeniden anlaşmazlık başlatır. Adım adım ve toplu zaman atlamaları aynı defteri üretti. Ayrılan bellek yalnız ölçülen döngüde o iş parçacığının toplam tahsisidir. JSON boyutu tek başına olay defterine aittir. Grafik, sahne ve dosya yazımı süreye dahil edilmedi. Tam oyunun FPS veya RAM ölçümü değildir.

## Hata yakalama ve sınırlar

- Küsuratlı oyun dakikasında yapılan kontrol, olay motorunun ilk okumaya kadar gecikebildiğini gösterdi. Başlangıç dünya saatine taşındı. Tam sınırın hemen öncesi ve sınır anı yeniden sınandı.
- Dört gün kalan ambargo yüklemede süresini korudu. Bozuk neden bağlantısı yedekten kurtarıldı. Örnek v4 dosyası kayıt anında açıldı. Kişisel kayıtlar kullanılmadı.
- Windows oyuncusunun gizli penceresinde ekran görüntüsü alınamadı. Panel görüntüleri Unity Editöründe 1280 × 720 ve 1920 × 1080 çözünürlüklerinde alındı. Etkileşimler otomatik tıklamalarla sınandı. Uzun süreli elle oynanış testi yapılmadı.
- Bu sürümde etkilerin tekilleştirilmesi ambargonun açılıp kapanması üzerinde sınandı. Henüz gerçek ödül, ceza veya ticaret işlemi yok.

## Tekrar çalıştırma

[Olay motoru ve deneme adımları](Kuzey-Yolu-070.md) belgesindeki komutları kullan. Yerel paketin Testler klasöründe Core.txt, WorkshopChecks.txt, Dunya/WorldChecks.txt ve Paket/WorldChecks.txt bulunuyor.

## Teknik başvuru

Unity becerisinin unity-cli.md ve build-run-test.md kılavuzları ile create-ui.md, imgui-skill.md, [IMGUI Controls](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/ui-imgui/gui-controls) ve [IMGUI Layout Modes](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/ui-imgui/gui-layout) sayfaları incelendi. Unity CLI 1.4.0 geçici çalışma alanında kullanıldı. Play Mode testi kendi çıkışını yönettiği için WorkshopPlay.Run editörün batch modunda çalıştırıldı.
