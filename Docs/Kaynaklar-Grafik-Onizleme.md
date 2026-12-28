# Cadia · Grafik önizlemesi

Bu önizleme Forge & Legacy 0.5.1 üzerine kuruldu. Batı çarşısı ile demirci dükkânı örnek alanlar olarak seçildi. Kaynak modeller oyun içinde kullanılmak için ölçeklendi, sadeleştirildi ve Unity URP malzemelerine bağlandı.

## Dış modeller ve dokular

[Poly Haven](https://polyhaven.com/license) modelleri ve doku setleri CC0 kapsamında sunuluyor. Ağaçta gövde ve dalların geometrisi azaltıldı. Yapraklar özgün ağaçtan örneklenen noktalara yerleştirilmiş saydam kesitler kullanıyor. Tezgâhlar, sokaktaki yapılar ve demirci atölyesi projenin kendi düzenini koruyor.

| Oyun kaynağı | Özgün varlık | Katkı |
| --- | --- | --- |
| Linen | [rough_linen](https://polyhaven.com/a/rough_linen) | colormass, Rico Cilliers |
| Wool | [poly_wool_herringbone](https://polyhaven.com/a/poly_wool_herringbone) | colormass, Rico Cilliers |
| Brick | [medieval_red_brick](https://polyhaven.com/a/medieval_red_brick) | Rob Tuytel |
| Cobbles | [cobblestone_floor_02](https://polyhaven.com/a/cobblestone_floor_02) | Rob Tuytel |
| Moss | [mossy_cobblestone](https://polyhaven.com/a/mossy_cobblestone) | Sơn Nguyễn |
| Timber | [medieval_wood](https://polyhaven.com/a/medieval_wood) | Rob Tuytel |
| Render | [rough_plaster_brick_02](https://polyhaven.com/a/rough_plaster_brick_02) | Rob Tuytel |
| Apple | [food_apple_01](https://polyhaven.com/a/food_apple_01) | Oliver Harries |
| Pear | [food_pears_asian_01](https://polyhaven.com/a/food_pears_asian_01) | Amal Kumar |
| Basket | [wicker_basket_01](https://polyhaven.com/a/wicker_basket_01) | Kuutti Siitonen |
| Weave | [wicker_basket_02](https://polyhaven.com/a/wicker_basket_02) | Kuutti Siitonen |
| Vase | [ceramic_vase_03](https://polyhaven.com/a/ceramic_vase_03) | James Ray Cock |
| Jug | [jug_01](https://polyhaven.com/a/jug_01) | Kuutti Siitonen |
| Pitcher | [metal_jug](https://polyhaven.com/a/metal_jug) | Anzor Lezhava |
| Bowl | [wooden_bowl_01](https://polyhaven.com/a/wooden_bowl_01) | Oliver Harries |
| Mace | [ornate_medieval_mace](https://polyhaven.com/a/ornate_medieval_mace) | Ulan Cabanilla |
| PlaneTree | [tree_small_02](https://polyhaven.com/a/tree_small_02) | Rico Cilliers |
| Door | [large_castle_door](https://polyhaven.com/a/large_castle_door) | Tina |
| Flower | [flower_gazania](https://polyhaven.com/a/flower_gazania) | James Ray Cock, Jenelle van Heerden |
| Dagger | [ornate_medieval_dagger](https://polyhaven.com/a/ornate_medieval_dagger) | Sofia Pahaoja |
| Foliage | [periwinkle_plant](https://polyhaven.com/a/periwinkle_plant) | Amal Kumar |
| Bush | [shrub_02](https://polyhaven.com/a/shrub_02) | Rico Cilliers |
| Clay | [planter_pot_clay](https://polyhaven.com/a/planter_pot_clay) | Amal Kumar |

## Karakter ve kumaş

[MakeHuman sistem verileri](https://static.makehumancommunity.org/about/license.html) ve [MPFB](https://github.com/makehumancommunity/mpfb2) üzerinden CC0 taban geometri ve yetişkin kadın yüz hedefleri kullanıldı. İki farklı yüz, örgü ve kısa saç (braid01, bob02), uyarlanmış üst giysi ve omuz şalı eklendi. [Skirts01](https://static.makehumancommunity.org/assets/assetpacks/skirts01.html) paketindeki MRT imzalı CC0 skirt_full_long modeli karakterin bel ve bacak iskeletine bağlandı. [Skins01](https://static.makehumancommunity.org/assets/assetpacks/skins01.html) içindeki toigo_light_skin_female_freckles dokusu kullanıldı. Bu paketlerden yalnızca uyarlanmış oyun verileri yer alıyor.

## Hareket yakalama

[CMU Graphics Lab](http://mocap.cs.cmu.edu/) kayıtlarından 07_01 yürüyüş, 18_08 ve 19_08 karşılıklı jest, 40_10 bekleme için kullanıldı. B. Hahne BVH dönüşümü [arşivinden](https://github.com/una-dinosauria/cmu-mocap) alınan eklem yönleri Cadia iskeletine uyarlanarak döngüler hâlinde örneklendi. Avuç ve hançer teması için ayrıca iki eklemli ters kinematik kullanılıyor.

The data used in this project was obtained from mocap.cs.cmu.edu. The database was created with funding from NSF EIA-0196217.

## Kapsam

Pazardaki meyveler, seramikler, kumaşlar ve diğer sergi nesneleri dekor. Atölyedeki örnek hançer de aynı şekilde ticaret envanterinden bağımsız. Mevcut üretim ve satış kuralları korunuyor.

[0.5.1 kaynakları](Kaynaklar-051.md)
