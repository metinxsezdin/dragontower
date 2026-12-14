# Dragon Tower

[English](README.md)

Portföy playable'ı: helezon rampalı mor kuleye sarılı, gövdesi renkli örgü
ipliklerden oluşan ejderha tepeye tırmanıyor. Numaralı makaralara dokun,
makara slota geçip kameraya bakan gövdeden kendi rengindeki ipliği sarsın;
sarılan her birim kafayı geri kaydırır. Kafayı 45 saniye tepeden uzak tut.

- Tasarım: `docs/superpowers/specs/2026-09-15-dragon-tower-design.md`
- Uygulama planı: `docs/superpowers/plans/2026-09-15-dragon-tower.md`
- Playworks bulguları ve ölçümler: `docs/playworks-spike.md`

## Gereksinimler

Unity **6000.0.83f1** + URP 17.0.4 (Playworks 7.2.0 en fazla 6000.0'ı destekler),
Unity CLI (`unity`), Node (yalnızca `tools/luna-config.js`), Playworks SDK
`../stackrunner-unity/playworks/7.2.0` (manifest'te `file:` yoluyla bağlı).

## Komutlar

Hepsi bu klasörden ve **Editor kapalıyken**:

| İş | Komut |
|---|---|
| Proje ayarları | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSetup.Configure -logFile Logs/setup.log` |
| Örgü dokuları + malzemeler | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtArt.Generate -logFile Logs/art.log` |
| Ana sahne | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtScene.Create -logFile Logs/scene.log` |
| Testler | `unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900` |
| Duman testi | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSmoke.Run -logFile Logs/smoke.log` |
| Kompozisyon çekimi | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtCapture.CaptureWorld -logFile Logs/capture.log` |
| Spike sahnesi (tüp performansı) | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSpike.Create -logFile Logs/spike.log` |
| Export öncesi luna.json | `node tools/luna-config.js` |

## Mimari

| Katman | Nerede | Not |
|---|---|---|
| Oyun mantığı | `Assets/DragonTower/Logic` | Unity'siz C#: `Helix` (1 tur = 40 birim, ±50° açık pencere), `Body` (s = H − j), `Slots`, `Tray`, `SpoolFeeder`, `Climb`, `Session`, `AdFlow` |
| Gövde | `Runtime/Dragon` | `DragonBodyView` tüpü her kare `Body`'den kurar (10 submesh: renk × açık/kapalı); sarım boşlukları 0.25 sn'de kapanır |
| Kule | `Runtime/Tower` | prosedürel sütun, helezon rampa, kapak |
| Tabla | `Runtime/Tray` | `TrayView` olayları oynatır ve `Sync` ile mantığa eşitlenir; `TrayInput` izdüşen dairelerle isabet |
| Efekt | `Runtime/Fx` | `ThreadFx`: havuzlu bezier şerit, ParticleSystem yok |
| Dünya ve modeller | `Runtime/Art` | yer tutucular, `ModelSlot`, `KnitPattern` |
| HUD | `Runtime/UI` | uGUI, prosedürel sprite'lar, Fredoka Bold |
| Oturum | `Runtime/Game/GameRoot` | tek zaman kaynağı, reklam akışı, Playworks çağrıları |

Sahnede yalnızca `GameRoot`, `Key` ışığı ve shader koruma quad'ları var; her şey çalışma anında koddan kurulur.

## Yer tutucu modeli gerçek modelle değiştirmek

Her model bir `ModelSlot` kökünün `content` çocuğu altında. Gerçek modeli
`content` altına koy, eskisini sil; **aşağıdaki düğüm adları korunursa oyun
kodu değişmez**:

| Slot | Köken | Zorunlu düğümler |
|---|---|---|
| `dragon_head` | boyun bağlantısı, ileri +Z | `head`, `jaw` (arka menteşe pivotu; açılma +X), `horn_l`, `horn_r` |
| `spool` | taban merkezi, yükseklik 0.46 (kapak üstü) | `base`, `thread` (X/Z ölçeği doluluk: 0.55 → 1), `cap` (sayı diski) |

Gövde tüpü (`TubeMesh`) değiştirilmez: helis yarıçapı ve birim boyu oyun mantığının parçası.
