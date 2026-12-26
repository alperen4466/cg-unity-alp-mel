# The Last of Run • Teslim öncesi kontrol

Bu sürüm bir çalışma örneğidir. PDF’deki son tarih 25 Aralık 2026, 23.59 CET. Geç teslim kesintisi ile son tarihten sonraki commitlerin sayılmayacağı maddesi birlikte yazılmış. Hocanın değerlendirmeyi kabul edip etmediğini netleştir. Geçmiş tarihli kayıt üretme.

## Unity'de açılış

1. Unity Hub üzerinden geçerli lisansla oturum aç. Unity 6000.0.85f2 ve Web Build Support kullan. Unity 2022 ile kaynak klasörünü açma.
2. Hub’a Assets klasörünün bir üstündeki Helio klasörünü ekle. Paketler yüklenirken Input System sorulursa etkinleştir ve Editor’ü yeniden başlat. Project Settings → Player → Active Input Handling alanında Input System Package (New) seçilebilir.
3. Sahne açılmazsa Helio → 1 Create station seç. Helio → Validate station çalıştır. Console’da hata varsa öncelikle ilk kırmızı hatayı çöz. Helio → 2 Bake probes ile ışık verisini hesaplat. Reflection Probe ve Light Probe Group sonuçlarını kontrol et.
4. Animation penceresinde Airlock anahtar karelerini kendi tasarımına göre yeniden oluştur. Eğriyi başlangıç ve bitişte yavaşlat. Blender’da kendi modelini ve UV açılımını yap. Kendi mesh, shader ve oyun kodunu geliştir. Üretim sürecini gerçek commitlerle belgele ve README’de yapay zekâ katkısını güncel tut.
5. Sahneyi kaydet. File → Build Profiles içinde Helio sahnesinin ilk sırada olduğunu, görünür .meta dosyalarını ve Force Text ayarını doğrula.

## Oyun testi

- [ ] Ana menüde süre ilerlemiyor. Enter ile 420 saniyelik tam görev, Q ile 300 saniyelik kısa görev başlıyor. İki modda da dört kalkan var.
- [ ] WASD ile yürürken bacaklar ters yönlü hareket ediyor. C ile görüş alanı daralıyor.
- [ ] Uzaktaki hücre tıklaması reddediliyor. Yakındayken E ve fare aynı hücreyi yalnızca bir kez sayıyor.
- [ ] Lazer kalkanı bir azaltıyor. İki saniyelik koruma çalışıyor. Hasarda parçacık ve ses var.
- [ ] İlk üç hücreden önce röle açılmıyor. Tam görevde A ve D ile işareti turkuaz alanda tutarak hücre başına 12 saniye şarj et. Hatalı rakam diziyi sıfırlıyor. Doğru diziler sırasıyla 213, 3121 ve 13223.
- [ ] Her açılan kapı aşağı iniyor. Kalkan 4'ü aşmıyor. Son turkuaz çizgiden geçince başarı ekranı geliyor.
- [ ] Esc, R, süre aşımı ve son kalkanın kaybı doğru sonuç veriyor.
- [ ] F3 ile FPS, gölge ve görüntü efektleri test edildi. Gerçek bir turu zamanla. 3 dakikadan kısaysa oyuna anlamlı bir görev daha ekle.
- [ ] Üç farklı F9 karesi ve gerçek Unity oynanışından bir GIF README'ye eklendi.
- [ ] Gizli pencerede yayın bağlantısını Chrome, Firefox ve Edge ile dene. Açılış süresini ve en düşük FPS'yi kaydet. WebGL hedefleri yaklaşık 60 saniyenin altı ve en az 30 FPS.
- [ ] GitHub deposu, öğrenci bilgileri, katkılar, lisanslar, v1.0 masaüstü ZIP, canlı URL, demo URL ve Docs sunumu hazır. Bağlantıları ders sayfasına ekle.

## 2 dakika 45 saniyelik demo çekim planı

| Süre | Görüntü | Anlatılacak konu |
|---|---|---|
| 0–15 sn | Başlangıç ve yürüyüş | Amaç, klavye, fare, ses ve FOV |
| 15–35 sn | Hiyerarşi, drone ve hücre | Yerel koordinatlar, quaternion, Bézier, MVP |
| 35–55 sn | Blender modeli, UV ve halka | Topoloji, Mesh API, UV dikişi, PBR |
| 55–80 sn | Shader kodu ve lazer yakın planı | Lambert, Blinn–Phong, hareketli UV, saydamlık |
| 80–105 sn | Işıklar, probe ve F3 | Gölge, ACES, bloom, FPS ve gökyüzü |
| 105–135 sn | Hücre seçimi, hasar ve kapı | Raycast, tetikleyici, parçacık ve easing |
| 135–150 sn | Animator ve yürüyüş | Kemik ağırlıkları ve blend tree |
| 150–165 sn | Tahliye ve yayın | Son görev, WebGL ve GitHub sürümü |

## English presentation notes • 10 minutes

1. **The rescue mission, 45 seconds.** Three sectors have lost power. The astronaut must bring nine cells back online and reach the escape pod before reserve power runs out.
2. **Transformations, 75 seconds.** Turn the explorer and identify a local helmet offset that stays constant. Compare it with the changing world position. Explain how projection changes apparent size while the camera stays at the same distance.
3. **Modeling, 75 seconds.** Show the Blender source and its wireframe. Walk through two adjacent pairs of vertices in the beacon. Explain why the final radial pair repeats at the UV seam. Show the three interpolation stages of the drone curve.
4. **Texture mapping, 75 seconds.** Compare albedo and normal data. The tile material repeats across the deck. A scrolling coordinate drives energy bands while geometry stays in place.
5. **Shading, 75 seconds.** Rotate the ion cell. Explain why diffuse intensity follows the normal and light direction, while the highlight also depends on the viewer. Compare the opaque finish with additive energy.
6. **Rendering, 75 seconds.** Identify the directional, point and spot lights. Show the baked data and compare shadows and bloom using F3. Report only measured browser results.
7. **Animation and simulation, 75 seconds.** Demonstrate the idle and walk blend, then take a laser hit. Explain the separation between trigger events and the damage cooldown. Inspect the gate curve.
8. **Interaction, 75 seconds.** Demonstrate an out-of-range pickup, a successful camera ray, a wrong digit and the restored relay. Explain how the state machine prevents double collection.
9. **Evidence and contributions, 30 seconds.** Show the live build, repository history and individual work. Identify the AI-assisted parts. Prepare for five minutes of questions.

