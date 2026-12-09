# Sky Ball Game

Balonu havada tutup para topladığın bir Unity oyunu. **Boşluk** tuşunu basılı tuttuğunda balona yukarı yönlü kuvvet uygulanır. Tuşu bıraktığında yerçekimi balonu aşağı çeker. Yaklaşan nesnelere göre yüksekliğini ayarlayarak bombalardan kaçarsın.

| Temas | Oyundaki karşılığı |
| --- | --- |
| Para | Para kaybolur, ses ve havai fişek efekti oynar. |
| Bomba | Patlama efekti oynar ve oyun sona erer. |

## Unity’de açma

1. `git clone https://github.com/mangaltepe/SkyBallGame__.git` komutuyla depoyu indir.
2. Unity Hub’da **Add → Add project from disk** ile proje klasörünü seç ve **6000.0.46f1** sürümüyle aç.
3. Project penceresinde `Assets/Scenes/Oyunum.unity` sahnesini açıp **Play** düğmesine bas.

Uçuş fiziği, çarpışmalar ve sesler için [PlayerControllerX.cs](Assets/Challenge%203/Scripts/PlayerControllerX.cs), sahneye gelen nesneler için [SpawnManagerX.cs](Assets/Challenge%203/Scripts/SpawnManagerX.cs) dosyasına bakabilirsin.
