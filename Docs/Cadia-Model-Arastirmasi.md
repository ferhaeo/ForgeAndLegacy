# Cadia için hazır model ve animasyon seçimi

**Forge & Legacy · 0.5.1 NPC önizlemesi**
Unity 6000.7.1f1 ve URP 17.7.0 kullandık. Oyunun açılış ekranında 0.5.1 yazmaya devam ediyor. Bu çalışma 0.5.2 kapsamında yeni bir oynanış sürümü oluşturmuyor.

## Doğrudan oyunda kullanılanlar

Çarşıdaki 22 kişinin önceki iki yüz dosyasındaki 4.616 temel köşe birebir aynıydı. Dosyalardan biri ayrıca üç mimik içeriyordu. Yeni sürümde 11 farklı yüz kalıbı var. Her kalıp iki kişide kullanılıyor. Bu iki kişi farklı cilt, kıl rengi ve sakal kesimiyle ayrılıyor. Yüz ve cilt eşleşmeleri 22 kişide de farklı. Her kişinin görünüşü çarşıdaki sabit sırasına bağlı. Oyuncunun, atölyedeki avcının ve kayıt dosyalarının yapısı korundu.

- [MakeHuman ve MPFB](https://github.com/makehumancommunity/mpfb2) temel başı ve çene, ağız, burun biçimleri. Model verilerinin [CC0 kapsamı](https://static.makehumancommunity.org/about/license.html) uygulama kodunun lisansından ayrı. Uygulama kodunu oyuna katmadık.
- [Burun](https://static.makehumancommunity.org/assets/assetpacks/nose01.html), [yanak](https://static.makehumancommunity.org/assets/assetpacks/cheek01.html) ve [kulak](https://static.makehumancommunity.org/assets/assetpacks/ears01.html) için Elvaerwyn, Jujube ve Mindfront imzalı hazır şekillerden yararlandık. Yüzleri dışarıda biçimlendirip oyunun mevcut model biçimine aktardık. Göz yuvası, saç çizgisi ve boyun bağlantısı korundu.
- [Skins 02](https://static.makehumancommunity.org/assets/assetpacks/skins02.html) içinden Mindfront Aksel ve African Middleage, OnlyTheGhosts Old Eurasian, MargaretToigo Freckles yüzeyleri kullanıldı. Aksel dokusundaki göz çevresi morluğu dokuya ait. Oyunda alınmış bir yara anlamına gelmiyor. İki dokunun kendi yüzey kabartma haritaları var.
- [MakeHuman sistem varlıkları](https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html) içinden short01, short02, short03 ve ponytail01 ile kahverengi, yeşil ve mavi-yeşil gözler kullanıldı. Açık saç modelleri başlıksız kişilere ayrıldı. Başlık ve kapüşonlarda kısa saç kullanılıyor.
- [Bodyparts 05](https://static.makehumancommunity.org/assets/assetpacks/bodyparts05.html) katalogda CC0 görünüyor. İndirilen bazı OBJ başlıklarında AGPL3 ibaresi bulunduğu için bu paketten oyuna dosya alınmadı. Mevcut iki sakal modelinden tutamlar seçildi ve yüz hatlarına oturtuldu. Sekiz eski sakal toplam 256.416 üçgendi. Yeni 11 sakal, bıyık ve favori modeli 84.252 üçgen. Bu sayıların kapsamı yalnızca sakal bölgesi. FPS kazancı olarak okunmamalı.

Bu deneme erkek kasabalı modellerini çeşitlendiriyor. Aynı gövde, mevcut kumaşlar, temel ifadeler ve yürüyüşler devam ediyor. Kapüşonlar profilden yüzü örtebiliyor. Tam kapsamlı karakterler için ilk adaylar aşağıda.

## Kaynak seçimi

### 1 · Karakterler ve kıyafetler

**Ücretli aday** — Beast Games Official [Modular Medieval Peasants • Male](https://assetstore.unity.com/packages/3d/characters/humanoids/humans/modular-medieval-peasants-male-423036) ve [Female](https://assetstore.unity.com/packages/3d/characters/humanoids/humans/modular-medieval-peasants-female-423038). İki sayfa da Unity 6000.0.54f1 için URP uyumu bildiriyor. Yayıncı aynı iskelet ve animasyonların iki pakette de kullanılabildiğini belirtiyor. Aşağıdaki rakamlar erkek paketi için geçerli.

- 10 baş, 10 üst giysi, 10 alt gövde ve 10 başlık bulunuyor. Kumaş rengi ayrıca değiştirilebilir. Kasabalının görünüşünü kayıtlar arasında sabit tutmak için rastgele üretimi kapatırız.
- Hazır 34 hareket arasında para sayma, alışverişte eşya uzatma, yük taşıma ve farklı yaşlarda yürüyüş var. İlk dükkân testinde ek bir müşteri animasyon paketini erteleyebiliriz.
- En ayrıntılı hâli kişi başına yaklaşık 7.200–9.500 üçgen. Eller ve gözler dışındaki parçalarda beş ayrıntı kademesi var. Uzaktaki kalabalıkta kumaş simülasyonu kapatılabilir.
- **Önemli eksik** — Erkek paketinde yüz mimikleri için şekil anahtarları yok. Çarşı kalabalığı için güçlü bir aday. Tezgâhtaki yakın plan diyaloglar için kaş, göz kapağı ve ağız hareketleri ayrıca denenmeli. Satın almadan önce sanat tarzını ve kıyafet birleşimlerini kontrol et. Mağaza sayfası 6000.7.1f1 testinin yerine geçmez.

**GitHub alternatifi** — [UMA](https://github.com/umasteeringgroup/UMA) vücut ölçülerini, giysi yuvalarını ve görünümü oyunda değiştirmek için. Hazır orta çağ gardırobu ayrıca gerekir. Karakter oluşturma ekranı geldiğinde tek bir örnek üzerinde denenebilir. Sabit 22 kişi için bu aşamada projeye eklemedik.

**Elenen aday** — [Medieval Villager Man Realistic](https://assetstore.unity.com/packages/3d/characters/humanoids/humans/medieval-villager-man-realistic-355004) için yayıncı URP uyumu belirtmiyor ve tabloda desteklenmediğini işaretliyor. Malzeme dönüştürme yükünden dolayı öncelik vermedim.

### 2 · Hazır hareketler

| Öncelik | Kaynak | Kullanım ve sınır |
|---|---|---|
| İlk ücretsiz deneme | [Human Basic Motions FREE](https://assetstore.unity.com/packages/3d/animations/human-basic-motions-free-154271) | Unity 6000.0.59f2 uyumu listeleniyor. Ücretsiz sürümde 118 animasyon dosyası, sekiz yönlü yürüyüş ve koşu, dönüş, bekleme ve konuşma var. Varyantlar dosya sayısına dahil. Önce tek bir yürüyüş rotasında ayak kaymasını kontrol et. |
| Genel hareket havuzu | [Adobe Mixamo](https://www.mixamo.com/) ve [kullanım koşulları](https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html) | Adobe hesabıyla ücretsiz. Oyun içi ticari kullanıma izin veriliyor. Yük taşıma ve gündelik hareketleri burada arayabiliriz. |
| Açık lisanslı alternatif | Quaternius [Universal Animation Library](https://quaternius.com/packs/universalanimationlibrary.html) ve [ikinci paket](https://quaternius.com/packs/universalanimationlibrary2.html) | CC0 ve Humanoid uyarlaması. Ücretsiz paketin kliplerini ayrı doğrula. İlanın tamamındaki hareketler farklı sürümlere dağılabiliyor. |
| Mesleğe özel ücretli paket | [MoCap Central • Blacksmith](https://www.mocapcentral.com/resources/blacksmith) ve [Unity sürümü](https://assetstore.unity.com/packages/3d/animations/mc-blacksmith-believable-3d-animations-by-mocap-central-296544) | Üretici 45 hareket, parmak animasyonları ve örnek aksesuarlar bildiriyor. Örs, ocak, bileme, su verme ve istasyonlar arası taşıma içeriyor. Tam vücut hareketinin birinci şahıs ellerine, kılıç kabzasına ve mevcut örs yüksekliğine uyumu ayrıca sınanmalı. |
| Alternatif | [100+ Blacksmith Animations](https://assetstore.unity.com/packages/3d/animations/100-blacksmith-animations-293838) | Daha düşük fiyatlı ikinci aday. Vuruş temasları ve parmak kalitesi örnek videoda karşılaştırılmalı. |
| Müşteriler | [MC Greet & Talk](https://assetstore.unity.com/packages/3d/animations/mc-greet-talk-believable-3d-animations-by-mocap-central-288923) | Ücretli. Selamlama ve konuşma için değerlendir. Raf inceleme ve para uzatma hareketleri ayrıca kontrol edilmeli. |

**Teknik sınır** — Çarşıdaki kemiklerin dönüşlerini MarketDay.cs içindeki Shoppers güncelliyor. [Unity Humanoid uyarlaması](https://docs.unity3d.com/6000.0/Documentation/Manual/Retargeting.html) için eşleştirilmiş bir Avatar gerekiyor. İlk denemede bir kişide oynatılan klibin yönettiği kemiklere aynı anda mevcut hareket hesabının yazmasını önle. Yürüme hızını oyuncunun yanından geçişte sınayıp ellerin, tabanların ve taşınan nesnenin temasını kontrol et. Çekiç isabeti, ses ve kıvılcım aynı kareye bağlanmalı.

### 3 · Yapılar ve pazar

- **Ücretsiz ilk deneme** — [Slavic Medieval Village Free](https://assetstore.unity.com/packages/3d/environments/fantasy/slavic-medieval-village-free-modular-environment-kit-167010). 27,8 MB ve URP uyumu listelenmiş. Ücretsiz seçkide dış cephe ve aksesuarlarla kapı ölçeğini sınayabiliriz. Düşük poligonlu üslubu nedeniyle gerçekçi yakın çekim için önce bir cepheyi PBR malzemelerle karşılaştır.
- **Ücretsiz ikinci seçenek** — [Medieval House Modular Lite URP](https://assetstore.unity.com/packages/3d/environments/fantasy/medieval-house-modular-v2-0-lite-urp-189718). İlk sürümü Unity 2019.4.16. Ayrı projede malzeme ve gölge kontrolü yapılmalı.
- **Ücretli alternatifler** — [Modular Medieval Village Kit](https://assetstore.unity.com/packages/3d/environments/historic/modular-medieval-village-kit-410014) için Unity 6000.5 ve URP listeleniyor. [Medieval Market](https://assetstore.unity.com/packages/3d/environments/historic/medieval-market-medieval-town-marketplace-shops-stalls-carts-pro-444476) pazar tezgâhı, araba ve dükkân için. Paket 4,5 GB olduğundan önce kısa bir sokakta bütçe ölçülmeli. [Medieval Blacksmith Forge](https://assetstore.unity.com/packages/3d/environments/medieval-blacksmith-forge-411670) atölyede örs ve ocakla etkileşim mesafeleri korunarak denenebilir.

### 4 · Yüzeyler

[Poly Haven CC0](https://polyhaven.com/license) koleksiyonundan [taş duvar](https://polyhaven.com/a/medieval_blocks_05), [döşeme](https://polyhaven.com/a/cobblestone_floor_02), [ahşap](https://polyhaven.com/a/wood_planks) ve [aşınmış metal](https://polyhaven.com/a/metal_plate_02). İlk denemede yakında 2K, uzakta 1K kullan. URP Lit üzerinde renk, normal ve pürüzlülük haritaları birlikte ele alınmalı. Pürüzlülüğü ters çevirerek parlaklık kanalına aktar. Aynı cepheyi tekrarlamak yerine bir sokakta iki kapı çeşidi, farklı sıva aşınmaları, kumaş tenteler ve asimetrik tezgâhlarla karşılaştır.

## Önizlemeyi değerlendirirken

1. **Yüz ve giysi** — Bir metre mesafede gündüz ve dükkân ışığında göz, saç, yaka ve el rengini kontrol et.
2. **Hareket** — Bir müşteri kapıdan girip ürünü alsın, dönsün, tezgâha bıraksın. Ayağın kaydığı ya da nesnenin avuçtan koptuğu anları not et.
3. **Ortam** — Aynı açıdan 30–50 metrelik pazar sokağını çek. Taşların ölçeği, kapı yüksekliği, temas gölgeleri ve tezgâh yoğunluğunu karşılaştır.
4. **Maliyet** — 22 kişi ve tam sokakta 1080p orta ayarlarda 60 FPS hedefini, kare sürelerinin yüzde 95 eşiğini, bellek ve yükleme süresini ölç. Önceki 720p kamera testi bu hedefi doğrulamaz.

Mağaza paketleri, Mixamo ve Quaternius yalnızca araştırıldı. Satın alma veya hesaba ekleme yapılmadı. [Unity Asset Store koşullarını](https://unity.com/legal/as-terms) ve her ürünün kendi lisansını edinme anında tekrar kontrol et. Mağazadan gelen ham modelleri ve animasyonları herkese açık kaynak deposuna koyma. Katkıda bulunanların erişimini lisans kapsamına göre sınırla. Özel lisans, kısıtlı içerik veya kullanıcı başına lisans gerektiren araçları ayrı değerlendir.

