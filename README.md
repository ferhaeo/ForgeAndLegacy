# Forge and Legacy • Pre-Alpha 0.0.1

Bu paket yeni bir Unity projesine eklenecek kaynakları içerir. Editör ayarlarını ve URP sürümünü Unity Hub şablonu oluşturur.

## Windows üzerinde ilk kontrol

1. Unity Hub üzerinden Unity 6 ailesinden güncel bir LTS editörü kur. New project → Universal 3D şablonunu seç. ForgeAndLegacy adlı yeni projeyi arşivi açtığın klasörden ayrı bir konumda oluştur.
2. Arşivdeki Assets/ForgeAndLegacy klasörünü projenin Assets klasörüne kopyala. Docs ve Tests klasörlerini proje köküne, Assets ile aynı düzeye koy.
3. Unity derlemeyi bitirince Hierarchy → Create Empty ile bir nesne oluştur. Adını Prototype koy. Assets/ForgeAndLegacy/Runtime/PrototypeHud.cs dosyasını bu nesnenin Inspector paneline sürükle. Sahneyi Workshop olarak kaydet.
4. Play düğmesine bas. Gün 1, 06.00 ve 95 gümüşle başlar. +5 Ag ile 1 altın, ardından −10 Ag ile 90 gümüş görünmeli. +24 h ertesi güne geçirir. Bu değerler test verisidir. Play durunca sıfırlanır.

## Mimari ve doğrulama

Core klasöründe Unity bağımlılığı olmayan dünya saati ve cüzdan bulunur. Saat dünya başına, cüzdan oyuncu başına oluşturulacak. Para tam sayı gümüş olarak saklanır. Runtime klasörü şimdilik yalnızca geçici test arayüzünü içerir. Ağ kodu yoktur.

.NET 8 SDK ile proje kökünden `dotnet run --project Tests` komutuyla çekirdek testlerini çalıştırabilirsin. Cloud'da aynı kaynaklar Roslyn ile doğrudan derlendi ve sekiz kontrol geçti. Unity sahne testi bekliyor.

Unity ilk içe aktarmada .meta dosyalarını oluşturur. Sonraki aktarımlarda Assets ve .meta dosyalarını, Packages ve ProjectSettings klasörlerini birlikte koru. Library klasörünü taşıma. Otomatik senkronizasyon kurulmadı.

## Sonraki işler

- 0.0.2 — Basit bir atölyede WASD ve fare kontrolü. Tab ile izometrik görünüme geçip dönünce oyuncunun konumu, saat ve para korunmalı.
- 0.0.3 — Cevher topla, tart, bırak. Kapasite aşılırsa eşya yerde kalmalı.
- İlk tam döngü — İki keşif rotası, demir damarı, külçe, hançer, müşteriye satış ve kayıt yükleme. Aynı ürün ikinci kez satılamamalı.

Kapsam ve ertelenen özellikler için [tasarım belgesine](Docs/GDD-v2.md) bak.
