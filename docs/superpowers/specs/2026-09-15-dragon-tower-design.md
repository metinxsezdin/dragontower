# Dragon Tower — Tasarım

Tarih: 2026-09-15 · Durum: kullanıcı incelemesi bekliyor

## Özet

Portföy amaçlı 3D playable ad. Mor bir kulenin helezon rampasına sarılı, gövdesi
renkli örgü ipliklerden oluşan bir ejderha **sürekli yukarı tırmanır**. Oyuncu
tabladaki numaralı iplik makaralarına dokunur. Makara slot barına geçer ve
ejderhanın **kameraya bakan** gövdesinden kendi rengindeki ipliği sarar. Sarılan
her birim gövdeden çıkar, kafa tarafı boşluğu kapatarak **geri kayar**. Kafa 45
saniye boyunca tepeye ulaşmazsa oyuncu kazanır.

Öne çıkarılan beceri: **prosedürel örgü tüp gövde** (akıcı kayma, sökülme, uçan
iplik) ve **tek dokunuşla okunan gerilim**.

## Hedefler ve kapsam dışı

**Hedefler**
- İlk 3 saniyede anlaşılan, 45–55 saniyelik tek oturum.
- Görsel referansla uyumlu kompozisyon (aşağıda).
- Unity Playworks ile tek dosya export, **≤ 5 MB**.
- Oyun mantığı saf C#, testli, deterministik (tohumlu RNG).

**Kapsam dışı**
- Birden fazla seviye, meta ilerleme, ayarlar menüsü.
- Kule döndürme ya da kamera hareketi (kamera sabit; tek girdi dokunmak).
- Kule tepesinde karakter (şimdilik yok).
- Ses (bu sürümde yok).
- Ağ başına ayrı özelleştirme (Playworks'e bırakılır).

## Görsel referans

Referans: kullanıcının paylaştığı Yarn Loop reklam karesi (dikey 9:16). Marka,
logo ve karakterler **alınmaz**; yalnızca kompozisyon ve malzeme dili referanstır.

Korunacaklar:

- Koyu mor zemin, üzerinde soluk ve büyük tipografik bir desen (harfler bizim).
- Kadraj ortasında mor, mat plastik kule: tepede kalın kapak diski, merkez
  sütunun etrafında helezon rampa. Kamera hafif yukarıdan bakar.
- Ejderha: turuncu, pullu, boynuzlu kafa (sol üst-orta). Gövde rampaya yatmış,
  kalın, **örgü dokulu tüp**; 4–5 tur aşağı iner, kuyruk tablanın arkasında
  kadrajdan çıkar.
- 5 renk bandı (kırmızı, turuncu-sarı, turkuaz, mavi, yeşil); bant uzunlukları farklı.
- Sarılma anı: bölümün örgüsü sökülür, tek iplik eğri çizerek slottaki makaraya uçar.
- Altın çerçeveli, kapitone kırmızı minderli **4 slot**; ahşap taban.
- Barın altında tabla; pim formunda makaralar, tepelerinde sayı diski.
- Beyaz eldivenli tutorial eli.

Bilinçli farklar:

| Görselde | Tasarımda | Neden |
|---|---|---|
| Yarn Loop logosu, turuncu karakter | Dragon Tower logosu; tepede karakter yok | Marka ve karakter başkasına ait; karakter şimdilik istenmedi |
| Süre göstergesi yok | Üst hap: geri sayım + tehlike barı | Kazanma koşulu süre |
| Sütun arkaları seçilmiyor | Sütunlar kameraya doğru uzar: ön makara slot barının hemen altında, 2. makara onun altında tam görünür; 3. ve 4. tablanın içinde gizli | Oyuncu plan yapabilmeli |

## Oyun kuralları

> Sayılar başlangıç ayar değerleridir; config sınıflarında durur, oynanarak ayarlanır.

### Helis ve birim

- Rampa bir helis. Mesafe **birim** ile ölçülür: 1 birim bir ilmek boyu,
  **1 tur = 40 birim**.
- Helis konumu `s` (birim). `s = 0` tabla örtme çizgisi; `s < 0` kadraj dışı
  besleme bölgesi. Tepe (kapak diski) `S_top`.
- **Açık birim:** `s ≥ 0` ve helis üzerindeki açısı kamera yönüne **±50°**
  içinde olan birim (turda ≈ 11 birim). Açık olmayan birimler sarılamaz.

### Gövde

- Gövde, kafadan kuyruğa sıralı **bölüm** listesidir. Bölüm = renk + uzunluk
  (**6–20 birim**). 5 renk.
- Kafanın konumu `H` (ondalıklı). Kafadan `j`. birimin konumu `s = H − j`.
- Gövde kuyruk tarafında kesintisizdir: `BodyFeeder` listenin sonu her zaman
  `s < −20` olacak kadar bölüm ekler. Görsel olarak kuyruk tablanın arkasında
  kadrajdan çıkar.
- Başlangıç `H₀ = S_top − 60` (tepeye ≈ 1.5 tur).

### Tırmanma

- Her karede `H += v · dt`.
- `v` taban değeri **2 birim/sn**'den 45 sn'de **4 birim/sn**'ye doğrusal çıkar.
- **Uyarlanır zorluk:** `v` 0.6×–1.4× arasında ölçeklenir; hedef eğri `H`'yi
  40. saniye civarında `S_top − 5`'e getirir. Amaç: çoğu oyuncu son saniyelerde
  kıl payı kazansın.

### Makara, tabla ve slot

- Tabla **3 sütun kuyruğudur**, her sütun **4 makara** derinliğindedir: sıra 0
  (ön, dokunulabilir) ve sıra 1 görünür; sıra 2–3 gizlidir. Ön makara alınınca
  arkadakiler bir sıra öne gelir. Kuyruklar `SpoolFeeder` ile sonsuz dolar.
- Kule tepesi `S_top = 200` (5 tur); başlangıç `H₀ = 140`.
- Makara = renk + kapasite (**8–24**). Tepesindeki sayı **kalan kapasitedir**.
- Dokunulan makara boş olan en soldaki slota uçar. Boş slot yoksa dokunma
  reddedilir; makara "hayır" sallantısı yapar.
- Slottaki her makara **10 birim/sn** sarım bütçesi biriktirir. Bütçedeki her tam
  birim için `Body.WindOne(renk)` çağrılır:
  - o renkteki açık birimler arasından açısı kamera yönüne **en yakın** olanı
    seçilir (eşitlikte `s`'si büyük olan);
  - birim gövdeden silinir, kafa tarafındaki bütün birimler 1 birim geri kayar
    (`H −= 1`); bölüm uzunluğu 0'a inerse bölüm silinir, komşu bölümler bitişir;
  - makaranın sayısı 1 azalır.
- Açık birim yoksa makara bekler ve bütçe birikmez.
- Her makaranın bütçesi ayrıdır. Aynı renkte birden fazla makara açık birimler
  için yarışırsa her tick'te önce soldaki slot sarar.
- Sayı 0 olunca makara slottan kalkar, slot boşalır.
- Kayma bölümlerin açılarını değiştirir: kamera sabitken öne yeni renkler gelir.

### SpoolFeeder

- Renk başına **açık**: `talep(c)` = gövdede `0 ≤ s ≤ H` aralığındaki `c`
  birimleri; `arz(c)` = slotlardaki ve bütün kuyruklardaki `c` makaralarının
  kalan kapasite toplamı.
- Yeni makara, `talep − arz` farkı en büyük olan renkte üretilir (eşitlikte
  tohumlu rastgele başlangıç); kapasite `clamp(fark, 8, 24)`.
- `Fill` her tick'te çalışır: önce kuyrukları 4'e tamamlar, sonra talebi olup
  arzı sıfır olan her renk için **gizli sıralardaki** (2–3) bir makarayı o
  renkte yenisiyle değiştirir. Değiştirilecek makara, fazlası (`arz − talep`)
  en büyük olan ve değişince kendi rengi arzsız kalmayacak olandır.
- Garanti: her `Fill` sonrası `talep(c) > 0` olan her renk için `arz(c) > 0`.
  (Gizli 6 makara, arzsız renk hariç en fazla 4 renge dağılır; en az bir renkte
  iki makara vardır, o renk değişimden sonra arzsız kalmaz.)

### Bitiş

- **Zafer:** tur sayacı 0'a iner ve `H < S_top`. Outro: gövde hızla sökülüp
  aşağı kayar, kule parlar.
- **Yenilgi (tepe):** `H ≥ S_top`. Outro: kafa kapak diskinin üstüne kıvrılıp kükrer.
- **Yenilgi (tıkanma):** 4 slotun hepsi dolu ve **3 sn** boyunca hiçbir makara
  birim saramamış.
- **Tehlike barı:** `(H − H₀) / (S_top − H₀)`, 0–1 arasında kırpılır.

### Tutorial ve ipucu

- Başlangıç gövdesi ve tablası elle kurulur (`TutorialSetup`): ön sütunlardan
  birinin rengi, kameraya bakan uzun bir bölümle eşleşir; el o makarayı gösterir.
- 3 sn dokunma olmazsa el, boş slot varken **açık birimi en çok** olan rengin
  dokunulabilir makarasını gösterir.

## Reklam akışı

Tower Pop ile aynı (`AdFlow`, `AdRules` kopyalanır):

| Zaman | Olay |
|---|---|
| 0 → ilk dokunma | Tırmanma ve sayaç durur; el işareti. İlk dokunmayla tur başlar: `min(45, 55 − geçen − 2.2)` sn. |
| Oyun | Serbest oyun; 3 sn dokunma yoksa ipucu. |
| Bitiş | Zafer ya da yenilgi outrosu (2.2 sn). |
| Yenilgide | **Bir** tekrar hakkı (aynı başlangıç, tutorial yok); tekrar süresi 15 sn'nin altındaysa doğrudan end card. |
| Zaferde | Doğrudan end card. |
| 55 sn | End card zorunlu (güvenlik ağı). |

**End card:** Dragon Tower logosu, CTA düğmesi → `Luna.Unity.Playable.InstallFullGame`.

## HUD (uGUI, Fredoka Bold)

- Üst hap: geri sayım · tehlike barı.
- Makara sayıları: makara tepesindeki diskin ekran izdüşümüne bağlı etiketler;
  kalın font, kontur.
- Alt banner: tutorial sırasında `TAP A SPOOL!`, sonra gizlenir.
- Retry ekranı, end card. Safe-area payı.

## Teknik mimari

### Proje

| | |
|---|---|
| Konum | `D:\Playable_Demos\dragontower\DragonTower` |
| Unity | **6000.0.83f1**, URP 17.0.4, WebGL, lineer renk |
| Paketler | `com.unity.ugui`, `com.unity.test-framework`, `com.unity.render-pipelines.universal`, `com.unity.playworks.upp` |
| Playworks | 7.2.0; SDK `file:` ile `D:\Playable_Demos\stackrunner-unity\playworks\7.2.0` yoluna bağlanır |
| C# | 7.0 sınırı; DLL, DOTS, NavMesh, humanoid animasyon, IMGUI, ParticleSystem yok |

### Tower Pop'tan kopyalanan kod

Namespace `DragonTower` olur; davranış değişmez.

- Core: `Tween`, `Ease`, `Objects`, `Mats`, `Palette`, `ProcMesh`
- `ModelSlot`, `AdFlow`, `AdRules`, `PlayworksBridge`
- Editör: `TpSetup`, `UrpSetup`, `TpScene`, `TpSmoke`, `TpCapture` karşılıkları (`Dt*`)
- Testler: `AdFlowTests`, `AdRulesTests`, `PlayworksNamingTests`,
  `PlayworksTransformFindTests`, `PlayworksLayerTests`

### Playworks kuralları (Tower Pop'ta bulundu)

- Adı `I` ile başlayan property yok (JS izleme kodu bozuluyor) → metot kullan.
- `transform.Find` yok; referanslar kurulumda alanlara yazılır.
- Runtime'da oluşturulan her GameObject'e `layer` ataması (yoksa gölge vermez).
- `MaterialPropertyBlock` nesne başına instance (motor referansı saklıyor).
- `Resources.Load` ile yüklenen her şey `luna.json` → `unity.assets.includes`.
- `Resources.GetBuiltinResource` yok; font `Resources/Fonts/Fredoka-Bold.ttf`.
- `Light.type` ve runtime gölge tipi ataması `#if !UNITY_LUNA` içinde; ışık sahnede.
- `**/DragonTower/Tests/` → `unity.scripts.excludes`.

### Logic (saf C#, UnityEngine yok)

| Birim | Ne yapar |
|---|---|
| `Helix` | `s` → açı, yükseklik, tur; `IsOpen(s)` (pencere ±50°, `s ≥ 0`); açının kameraya uzaklığı. |
| `Body` | Bölüm listesi + `H`. `Advance(birim)`, `WindOne(renk, out Wound) → bool`. `Wound` = kafadan indeks `J`, konum `S`, renk; `Session` bunu `Wound` olayı olarak yayar. Bölüm ekleme/silme olayı yok: görünüm her kare `Body` durumundan kurulur. |
| `BodyFeeder` | Kuyruğa tohumlu RNG ile bölüm ekler. |
| `Tray` | 3 sütun kuyruğu; `TryTap(sütun) → slot indeksi \| Rejected`. |
| `SpoolFeeder` | Talep–arz farkına göre makara üretir. |
| `Slots` | 4 slot; sarım bütçesi, makara çıkışı, tıkanma sayacı. |
| `Climb` | `v` eğrisi, uyarlanır çarpan, tehlike oranı, tepe yenilgisi. |
| `Session` | Tick sırası tek yerde: `Climb → Slots(WindOne) → BodyFeeder`; sıralı olay listesi döner. |
| `TutorialSetup` | Elle kurulmuş başlangıç gövdesi ve tablası. |
| `AdFlow`, `AdRules` | Tower Pop'tan. |

### Runtime

| Birim | Ne yapar | Bağımlılık |
|---|---|---|
| `DragonBodyView` | Tüp mesh'i her kare `Body`'den helis boyunca yeniden kurar: birim başına 2 halka × 11 vertex (10 kenar + dikiş), yalnızca `s ≥ −2` birimler (≈ 150 birim → ≈ 3300 vertex). Renk **submesh** ile: 10 submesh = 5 renk × (kapalı `Knit` / açık `KnitGlow` malzeme), çünkü URP/Lit vertex color okumaz. UV uzunluk boyunca, örgü dokusu döşenir. Sarılan birim 0.25 sn'de incelip kaybolur (yalnızca görsel geçici durum). Kafa `dragon_head` slotu `H` noktasına bağlı, helis teğetine bakar. | `Body`, `Helix` |
| `ThreadFx` | Sarılan birimden makaraya bezier iplik; havuzlu şerit mesh. | `UnitWound` |
| `TowerView` | Sütun, helis rampa, kapak diski; prosedürel. | `Helix` |
| `TrayView`, `SpoolView` | Slot barı, 3 sütun, makaralar; uçuş, sallantı, dolup kalkma tween'leri. Makara `spool` slotu; sarılı iplik hacmi (`thread`) doluluğa göre ölçeklenir. | `Tray`, `Slots` |
| `TrayInput` | Dokunmayı makaraların ekrana izdüşen dairelerine göre çözer; collider yok. | Kamera, `TrayView` |
| `Hud` | Yukarıdaki HUD. | `AdFlow`, `Climb`, `SpoolView` |
| `GameRoot` | Tek zaman kaynağı, `Session` + `AdFlow`, Playworks çağrıları. Sahnede yalnızca `GameRoot` ve key ışığı. | Hepsi |

### Veri akışı

```
dokunma ─▶ TrayInput ─▶ Tray.TryTap ─▶ Slots
                                         │ her tick
Climb.Advance ──▶ Body ◀── Slots.WindOne ┘
                   │ olaylar
     ┌─────────────┼──────────────┬───────────┐
DragonBodyView   ThreadFx      SpoolView     Hud
```

- Mantık animasyonu beklemez; `Session.Tick` anında kararlı duruma geçer.
- Görünüm yalnızca olay listesini ve `Body` durumunu okur, mantığı değiştirmez.

### Grafik varlıkları

| Varlık | Kaynak | Not |
|---|---|---|
| Ejderha gövdesi | Prosedürel tüp (her kare) | 10 submesh; `Knit.mat` + `KnitGlow.mat` renk başına klonlanır |
| Örgü dokusu | Editörde prosedürel (albedo gri + normal, döşenebilir, 256²) | `unity.assets.includes` |
| Ejderha kafası | Placeholder → `ModelSlot` `dragon_head` | Düğümler: `head`, `jaw` (menteşe pivotu), `horn_l`, `horn_r` |
| Makara | Placeholder → `ModelSlot` `spool` | Düğümler: `base`, `thread` (doluluk ölçeği), `cap` (sayı diski) |
| Kule, rampa, kapak | Prosedürel | Yarıçap ve adım `Helix` ile ortak |
| Slot barı, tabla | Placeholder | Altın çerçeve, kapitone minder, ahşap |
| Arka plan deseni | Editörde üretilen doku | Kendi harflerimiz |
| Efektler | Tween'li quad havuzu | ParticleSystem yok |

Aydınlatma: sahnedeki directional key ışığı (Soft) + ambient; URP gölge ayarları
Tower Pop'taki gibi.

### Boyut bütçesi

| Kalem | Bütçe |
|---|---|
| Playworks motoru + kod | ~2.0 MB |
| Modeller | ≤ 1.0 MB |
| Dokular | ≤ 1.2 MB |
| Ses | 0 |
| Pay | ~0.8 MB |
| **Toplam** | **≤ 5.0 MB** |

## Doğrulama

1. **Playworks spike (ilk iş):** 300 birimlik tüpü her kare yeniden kuran sahne;
   export, tarayıcı konsolu temiz, orta seviye telefonda FPS ölçümü. Sonuç
   `docs/playworks-spike.md`'ye yazılır; mimarinin geri kalanı buna göre kesinleşir.
2. **EditMode testleri:**
   - `Helix`: pencere sınırları (±50°), `s < 0` kapalı, tur sayımı;
   - `Body.WindOne`: kameraya en yakın birimi seçer; `H` 1 azalır; kafa tarafı
     kayar, kuyruk tarafı yerinde kalır; boşalan bölüm silinir, komşular bitişir;
     açık birim yoksa `false` döner ve durum değişmez;
   - `Slots`: boş slot yokken `Rejected`; sayı 0'da makara kalkar; 3 sn tıkanma yenilgisi;
   - `SpoolFeeder`: 10 000 rastgele adımda her `Fill` sonrası kuyruklar 4 derin ve
     talebi olan her rengin arzı > 0;
   - `Climb`: `H ≥ S_top` yenilgi; uyarlanır çarpan 0.6–1.4 dışına çıkmaz;
   - `AdFlow`/`AdRules` ve Playworks koruma testleri (Tower Pop'tan).
3. **Batchmode smoke testi:** sahneyi kurar; tüp vertex sayısı, helis yarıçapı,
   kadraj, makara sayı diskinin ekran boyutu sayılarla kontrol edilir.
4. **Görsel kontrol:** oyun kamerasından çekim, referansla yan yana.

## Riskler

| Risk | Etki | Önlem |
|---|---|---|
| Her kare mesh yeniden kurmak Playworks/JS'te yavaş (Tower Pop'ta mesh'ler bir kez kuruluyordu; kanıtlanmadı) | Takılma | İlk gün spike. Yedek: sabit düz tüp mesh + helisi vertex shader'da bükmek, renk için birim başına 1D doku |
| Prosedürel örgü referans kadar "yün" durmaz | Görsel kalite | Normal map, kalın tüp, referansla karşılaştırmalı çekim |
| Makara sayıları küçük ekranda okunmaz | Oynanış | Kalın font + kontur; smoke testte minimum ekran boyutu |
| Açık birim penceresi (±50°) oyuncuya okunmaz | "Neden sarmıyor?" | Açık birimler hafif parlar; kapalı birimler normal |
| Boyut 5 MB'ı aşar | Ağlara yüklenemez | İlk export'ta ve her varlık eklenişinde ölçüm |

## Karar kaydı

| Karar | Alternatifler | Neden |
|---|---|---|
| Slot barı + dolunca kaybolan makara | Anında çözme; yalnızca kuyruktan yeme | Kullanıcı seçimi |
| Kameraya bakan birimler açık | Dış katman; kuyruktan başa sıra | Kullanıcı seçimi; 3D kuralın parçası |
| Sarılan birim kafa tarafını geri kaydırır | Gövde kısalıp kuyruk yükselir | Kullanıcı: "öndeki bölümler boşluğu kapatıyor, kafa geri geliyor" |
| Süreyle zafer | İplik bitince; ikisi birden | Kullanıcı seçimi |
| Kuyruk sonsuz beslenir | Sabit uzunluk | Süreli zaferle tutarlı; baskı 45 sn sürer |
| Tabla sütun kuyrukları | Katlı yığın; tek kat | Kullanıcı seçimi; plan yapılabilir |
| Sabit kamera, döndürme yok | Sürükleyerek döndürme | Kullanıcı seçimi; tek girdi |
| 4 slot | 5 slot | Görsel referansla birebir |
| Prosedürel tüp gövde (her kare) | Rigid halkalar; skinned mesh | Kullanıcı seçimi; referanstaki kesintisiz örgü tüp |
| Tepede karakter yok | Koyun; şövalye/prenses | Kullanıcı: "şimdilik olmasın" |
| Unity 6000.0.83f1 + URP + Playworks 7.2.0 | PlayCanvas | Kullanıcı seçimi; Tower Pop hattı ve bilinen tuzaklar |
