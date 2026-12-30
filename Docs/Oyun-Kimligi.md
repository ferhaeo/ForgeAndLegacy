# Finalde oyun kimliğini değiştirmek

Unity'de Play modundan çık. **Cadia → Oyun kimliğini aç** menüsü, `Assets/Resources/GameIdentity.asset` dosyasını seçer. Inspector üzerinden düzenle. Denemeler için bu dosyanın bir kopyasını Resources dışında tutabilirsin. Oyunda kullanılacak dosyanın adı ve konumu sabittir.

## Başlık ve işaretler

| Alan | Oyunda nerede kullanılır? |
| --- | --- |
| First Line ve Second Line | Ana menü ve duraklatma ekranındaki oyun adı. Tek satır için ikinci alanı boş bırak. |
| Logo | Ana menüde iki satırlı yazının yerini alır. Saydam arka planlı, yatay bir Texture2D seç. Görsel en boy oranını korur. |
| Subtitle ve Chapter Title | Ana menüdeki üst yazı ve ilk hikâyenin adı. Mektup, günlük ve bölüm sonu aynı hikâye adını okur. |
| Windows File | `CadiaBuild.Windows` ile üretilen dosya adı. Uzantı yazma. Değiştirince temiz bir çıktı dizininde derle ve dağıtım betiklerini kontrol et. |
| Workshop Sign | Dışarıdaki asılı yuvarlak örs tabelasının yerine geçecek görsel prefab. Merkezden hizala, iki yüzden görülecek şekilde yaklaşık 1,16 m çap kullan. Askılar yerinde kalır. |
| Furnace Mark | Ocağın üzerindeki işaretin yerine geçecek görsel prefab. Merkezden hizala, yaklaşık 0,44 m çap ve yerel −Z yönüne bakan bir ön yüz kullan. |

İki prefab alanını boş bırakırsan mevcut modeller çizilir. Görsel prefab içine fizik, ses veya oyun mantığı eklememek görünüş değişimini mekaniklerden bağımsız tutar.

## Loncalar ve muhafızlar

Her grubun alanı sabittir. Örneğin Maceracılar için **Adventurers** bölümünü düzenle.

- **Title** tam addır. **Short Name** kısa menülerde kullanılır. Yeni bir ad verip kısa adı boş bırakırsan menüler de tam adı alır.
- **Sign** oyuncunun takip ettiği işaretin adıdır. Sancağı değiştirirken bu adı da güncelle. Eren, görev yönü ve şehir rehberi aynı adı okur.
- **Symbol** ve **Fabric** mevcut beş simgeden biriyle yeni renk düzeni kurar.
- **Artwork** alanına 4:5 oranlı, zemini ve çerçevesi dâhil bir Texture2D bırak. Örneğin 512 × 640 piksel kullanabilirsin. Kumaş opak olduğu için görselde zemini doldur. Bu alan doluysa Symbol ve Fabric devre dışı kalır. Meydan sancağı, kemer, konuşma ekranı ve rehber aynı resmi kullanır.

Kayıt dosyalarında gruplar sayısal kimliklerle izlenir. Yeniden adlandırırken Party değerlerini, Guilds sırasını ve tanışma kayıtlarını değiştirme. Muhafızlık gibi görevler, görev metinleri, şehir ve hane adları ayrı hikâye içeriğidir.

## Ambiyans

**Ambience** bölümünden gündüz, gece, gün batımı, iç ve dış ortam renkleri, sis, güneş, sokak ve atölye ışıklarını değiştir. Yoğunluklarda 1 mevcut değeri korur. Saat, çalışma süresi ve NPC takvimi aynı kalır.

**Fire, Wind, Birds, Brook** alanlarına döngüye uygun AudioClip dosyaları atanabilir. Boş alanlar mevcut ocak, rüzgâr, kuş ve su kayıtlarını kullanır. Gain her sesi ayrı ayarlar. Oyuncunun ortam sesi tercihi ayrıca uygulanır.

## Kontrol ve yayın

1. **Cadia → Oyun kimliğini denetle** ile boş alanları, çakışan adları ve tekrarlanan sancakları kontrol et. Otomatik deneme geçici bir kopyada çalışır.
2. Play modunu yeniden başlat. Menü, Eren, beş temsilci, şehir rehberi, ilişkiler ve haberler ekranlarını kontrol et. Yeni görsellerin en küçük hâllerinde okunabilirliğine bak.
3. Yeni Windows paketi al. `-cadiaCheck -introCheck` testi bir kaydı, oyun ve lonca adı değişmişken yeniden yükler. Kaydı, güven puanını ve hedefi denetler.
4. Unity Company Name, Product Name, uygulama kimliği ve kayıt dizinleri sabit kaldı. Finalde pencere adı ve mağaza kimliği değişecekse önce kayıt ve ayar taşımasını ayrı bir kopyada dene. Önceden oluşturulan EXE ve ZIP dosyaları kendiliğinden güncellenmez.

Derleme denetimi için Unity CLI içindeki `build-run-test.md` ve `common-workflows.md` başvuruları kullanıldı.
