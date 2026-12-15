# TR Futbok Simülasyonu

Unity tabanlı mobil futbol kariyeri oyunu. İlk oynanabilir dikey dilim: penaltı atışları, kaleci tepkisi, 5 şutluk maçlar ve kalıcı kariyer istatistikleri.

## Mevcut prototip
- Topu parmağınla geriye/ters yöne sürükleyip bırakınca şut çekersin.
- Kaleci şut yönünü tahmin edip kurtarış yapmaya çalışır.
- Her maç 5 şuttan oluşur.
- Her gol kariyer bakiyesine 250 TL ekler.
- Toplam maç, gol ve para bilgileri cihazda PlayerPrefs ile saklanır.
- Maç bitince SONRAKİ MAÇ düğmesiyle devam edilir.
- Türkçe gol/kurtarış sesleri için Commentary nesnesine AudioClip eklenebilir.

## Unity'de açma
1. Unity 6 projesinin kök dizinine depodaki Assets ve Packages klasörlerini al.
2. Unity Editor'de TR Futbok > Build Prototype Scene komutunu çalıştır.
3. Açılan Assets/Scenes/FutbokPrototype.unity sahnesinde Play'e bas.
4. Topu ekranda sürükleyip bırak. Beş şut sonunda maç tamamlanır.

## Önemli
Bu depo kaynak kodu ve sahne üreticisi içerir. Bu sürüm henüz Unity Editor'de derlenip cihazda test edilmiş değildir. iOS/Android paketi üretmek için Unity Editor çalışan bir bilgisayar veya uzak geliştirme ortamı gerekir.
