# Forge & Legacy 0.7.2 · Haber Defteri ve ayarlar

ZIP’i tamamen çıkar. ForgeAndLegacy.exe dosyasını ForgeAndLegacy_Data klasörünün yanında tut.

## İlk deneme

1. Ana menüden **Ayarlar** bölümünü aç. **Tuş atamaları** altında eylemin karşısındaki tuşa tıkla, yeni tuşa bas ve **Uygula ve kaydet** seçeneğini kullan. Atamayı iptal etmek için Esc yeterli. Kullanılan bir tuşu seçersen hangi eyleme bağlı olduğunu görürsün.
2. **Serbest oyun** aç. **B → Talepler** altında bir siparişi üret, rafa koy ve teslim et. Bir raf satışı ya da hikâyede Eren’in ilk hançerini teslim etmek de haber oluşturur.
3. Defteri kapat. **F5** ile kaydet, sonra **P** ile Haber Defteri’ne gir. Haberlerin kaynağını, kime hangi saatte ulaştığını ve güven etkilerini görebilirsin. **U** ile İlişki Defteri’ne geçebilirsin.
4. **Makbuzu gönder** seçeneğiyle belgeyi Aldren’e ilet. Bir oyun saati sonra Aldren’in sana güveni 2, ikinci saatin sonunda Demirciler’in güveni 1 artar. Puanlar 100’de durur. Defterler açıkken oyun saati durur.
5. Defteri kapat ve **F9** ile ilk kayda dön. Bu kez atölyedeyken teslimat belgesinin bir suretini gizlice Kül’e ver. Arka Pazar’a +6 güven kazanırsın. Eren yakınındaysa, sana bakıyorsa ve görüşü açıksa değiş tokuşu görebilir. Tanık yoksa alıcıya gizli suret haberi gitmez.
6. Eren gördüyse 45 oyun dakikası sonra muhafızların güveni 4 düşer. Alıcı başka bir tarafsa 90. dakikada onun güveni de 8 düşer. Muhafızlar kendi siparişleri için iki kez ceza vermez.

**Bir belge, bir karar.** İki yolu birden seçemezsin. Karar süresi belgenin oluşmasından itibaren 24 oyun saati. Sıradan raf satışlarında ilk günlük satış haber olur. Her talep teslimi kendi alıcısına kaydedilir.

## Söylentiyi sınamak

Yeni bir dünyada Kuzey Yolu’nda uzlaşma sağlamadan iki oyun günü geçir. Hızlı deneme için **F10 → Araçları etkinleştir → Dünya Simülasyonu** ekranında iki kez **+1 gün** kullan. F10 ile panelden çık, P ile **Köprüdeki kayıp demir** dosyasını aç.

Narin’in gördüğü yük hakkında doğrulanmamış bir iddia halk, Aldren ve Valen arasında dolaşır. Güvenilirlik puanı haberi alan tarafın elindeki kanıtın gücünü gösterir. Söylenti tek başına ceza doğurmaz. **Sicili karşılaştır** seçeneğiyle gerçeği araştır. Düzeltme yarım saat sonra Valen’e ulaşır, güvenin 3 artar. Bir buçuk saat içinde diğer taraflar da öğrenir. Bu düzeltme ambargoyu kaldırmaz. Deneme oturumunu **Testi bitir ve dön** ile kapat.

## Ayarlar

- **38 eylem** üç sayfaya ayrıldı. Yukarıdaki kısayollar varsayılan tuşları gösterir. Atamalar değiştiğinde oyun içi yönlendirmeler de güncellenir. Esc iptal için ayrıldı. Sol ve sağ tık oyun sırasında vurma ve fare yakalama işlevlerine ayrıldı. Menü tıklamaları, portre sürükleme ve tekerlek hareketi sabit kalır.
- **Fare ve kamera** altında hassasiyet, ters dikey eksen, 50–95 derece görüş açısı ve kamera sarsıntısı var. Sarsıntı sıfırda yürüyüş ve vuruş kaynaklı kamera hareketleri durur.
- **Görüntü** altında çözünürlük, pencere veya kenarlıksız tam ekran, üç kalite düzeyi ve FPS sınırı bulunur. Performans ve Dengeli seçenekleri çizim ölçeğini ve gölge mesafesini azaltır. Ekran değişikliğini 15 saniye içinde onaylamazsan eski ayarlara dönülür.
- **Ses** altında genel ses, ortam, efektler ve müzik ayrı ayarlanır. Önizleme için Efekti dinle seçeneğini kullan. **Vazgeç** eski değerleri geri getirir.
- Oyun sırasında **F1 → Ayarlar** yolunu kullan. Değişiklikler tüm kayıtlar için geçerlidir. **Varsayılana dön** bütün sekmeleri sıfırlar. Kalıcı olması için kaydet.

## Kayıtlar ve sınırlar

Windows’ta %USERPROFILE%\AppData\LocalLow\Cadia\ForgeAndLegacy\Cadia altında tercihler Settings.json, normal oyun Couriers, deneme oturumu Admin072 içinde tutulur. 0.7.1’in Bonds ve Admin071 kayıtları ayrı kalır. Eski kayıtlarda geçmiş işlemler için yeni tanık üretilmez.

Bu sürümde sahnedeki görüş kontrolü Eren’in atölyedeki gizli alışverişe tanıklığı için çalışır. Diğer tanıklar ve haberciler olayların tanımlı yollarını izler. Hareketli haberci modelleri, her NPC için bağımsız bir görüş simülasyonu, vergi ve dinamik fiyatlandırma bu sürümün kapsamı dışında.
