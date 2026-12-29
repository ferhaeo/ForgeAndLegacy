# Forge & Legacy 0.7.0 · Kuzey yolu

Windows için ZIP’i tamamen çıkar ve ForgeAndLegacy.exe dosyasını veri klasörünün yanından çalıştır. Hızlı deneme için ana menüden **Serbest oyun** seç.

## İki yolu da dene

1. **F10 → Araçları etkinleştir → Dünya Simülasyonu** yolunu izle. Yeni dünyada iki günlük görüşme zaten başlamış durumda. Üstte gün ve saat, solda kalan süre, sağda olay defteri bulunuyor.
2. **Uzlaşma sağla** ile ilk krizi çöz. Güven −60 olur, ambargo başlamaz. **Olayı başlat** yeni bir örnek gerilim kurar.
3. **+1 gün** düğmesine iki kez bas. Görüşmenin süresi dolar ve yedi günlük demir ambargosu başlar. **Önceki** ile nedenleri, **En yeni** ile son sonucu izle.
4. Üç kez daha **+1 gün** seç. Dört gün kaldığını göreceksin. Paneli F10 ile kapat. Yerde ve güvenli bir konumdayken F5 ile test kaydı al. Bir hafta ileri sarıp paneli kapattıktan sonra F9 ile geri yükle. Dört gün kalmış olmalı.
5. **+7 gün** ile ambargo biter. **+30 gün** ile tekrar kilidi de kalkar. Süre bitince yeni bir gerilim ya da elle başlatma beklenir. Geçiş iznini ve güven puanını değiştirerek iki koşulu ayrı ayrı dene.
6. **Testi bitir ve dön** oturuma girdiğin anı geri getirir. F10 ile paneli kapatmak tek başına test oturumunu sonlandırmaz.

## Bu sürümün sınırları

- Draven → Ravencroft güveni en fazla −70 ve izin Ravencroft’ta olduğunda görüşme başlar. Başlangıç örneğinde güven −75’tir. Koşullar iki gün içinde ortadan kalkarsa görüşme iptal edilir. Süre dolduğu anda ambargo önce işlenir. Başlamış ambargonun ve tekrar kilidinin süreleri girişler değiştirilerek uzatılamaz.
- Dünya saati normal oyunda da işler. Bu sürümde arabuluculuk ve olay incelemesi Admin Modu’ndadır. Örnek sevkiyat durumu cüzdanı, fiyatları, görevleri ve kişisel madenciliği etkilemez.
- Yönetici panelinde geçmiş bir saate geçmek sonraki güne ilerler. Gün atlama, mevcut üretim ve ocak sürelerini de ilerletir. Panel açıkken normal saat durur.
- Yeni kayıtlar Cadia/Chronicles ve Cadia/Admin070 klasörlerine gider. Eski v1–v4 kayıtlar kendi klasörlerinde korunur. Önce yeni yuva ve yedeği aranır. Eski kayıttan başlanırsa geçmişe dönük ambargo yazılmaz, ilk görüşme kayıt saatinde açılır.

## Geliştirici notu

WorldClock oyun dünyasını tam dakika değişimlerinde ilerletir. WorldEvents her kuralın sonraki vadesini kontrol eder. Eşit zamanda kayıt sırası geçerlidir. Kural, vadesini kaldırmalı veya ileri taşımalıdır. NorthPass ilk kuraldır. Yeni kurallar WorldRule üzerinden eklenebilir. Gelecekte farklı zincirlerin birbirine ve birden fazla nedene bağlanması için kayıt bağlantıları genişletilecek.

Her kayıt oluşum numarası, bir önceki nedenin numarası, tür, durum, yer, taraflar, zaman, bitiş, karar, koşullar, neden ve sonucu taşır. Bir işlemin etkisi geçmişi okuyarak tekrar verilmez. Yüklemede komutlardan yeniden oluşturulan olay defteri kayıtla karşılaştırılır. Geçersiz bir dosyada yedeğe başvurulur. Yeni kural sürümlerinde geçmiş kayıtlar için sürüm geçişi gerekir.

- Çekirdek kontrolleri için proje kökünde `dotnet run --project Tests/CoreTests.csproj -c Release` çalıştır.
- Unity içinde WorkshopPlay.Run mevcut atölyeyi ve yeni panelin tıklamalarını sınar.
- Windows oyuncusunda `-cadiaCheck -worldCheck` ayrı bir çalışma klasöründe çalıştırılır. Test, bu klasörde Logs/TestRun.json ve günlük klasöründe WorldChecks.txt oluşturur. Kişisel kayıt yuvalarını kullanmaz.
