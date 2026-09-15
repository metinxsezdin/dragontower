# Dragon Tower Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Dragon Tower playable'ı: helezon rampalı kuleye sarılı, örgü iplikten gövdeli ejderhayı numaralı makaralarla sararak 45 saniye tepeden uzak tutmak; Unity 6000.0.83f1 + URP + Playworks 7.2.0 ile tek dosya export.

**Architecture:** Oyun mantığı (`Helix`, `Body`, `Slots`, `Tray`, `SpoolFeeder`, `Climb`, `Session`, `AdFlow`) UnityEngine'e bağımlı olmayan saf C# assembly'sinde, EditMode testleriyle. Görünüm (`DragonBodyView`, `TrayView`, `ThreadFx`, `Hud`) mantığın durumunu ve olay listesini okur, mantığı değiştirmez. Ejderha gövdesi her kare helis boyunca yeniden kurulan prosedürel tüp mesh'tir (10 submesh). Sahnede yalnızca `GameRoot` + Key ışığı var; her şey koddan kurulur. Tower Pop'un (`D:\Playable_Demos\untitled`) çekirdek kodu ve Playworks dersleri kopyalanır.

**Tech Stack:** Unity 6000.0.83f1, URP 17.0.4, uGUI, Unity Test Framework (NUnit), Playworks 7.2.0, Unity CLI (`unity`), Node (yalnızca `tools/luna-config.js`).

**Spec:** `docs/superpowers/specs/2026-09-15-dragon-tower-design.md`

## Global Constraints

- Unity **6000.0.83f1** (Playworks 7.2.0 en fazla 6000.0'ı destekler), **URP 17.0.4**. Playworks SDK `file:../../../stackrunner-unity/playworks/7.2.0/scripts` ile bağlı, kopyalanmaz.
- **C# 7.0'ı aşma**: switch ifadesi, `using var`, `??=`, range/index, target-typed `new()`, record, `static` yerel fonksiyon, nullable referans tipleri, `is not` YOK.
- DLL, DOTS, NavMesh, IMGUI (`OnGUI`), humanoid animasyon, `ParticleSystem`, coroutine YOK. Zaman tek kaynaktan: `GameRoot` her kare `dt` dağıtır.
- Playworks kuralları (Tower Pop'ta bulundu): adı `I` ile başlayan **property yok** (metot kullan); `transform.Find` yok; runtime `GameObject` yalnızca `Objects.Create` ile; `MaterialPropertyBlock` yok (renk = malzeme klonu); `Resources.Load` edilen her dosya `luna.json` → `unity.assets.includes`; `Resources.GetBuiltinResource` yok (font `Resources/Fonts/Fredoka-Bold.ttf`); `Light.type` ve runtime gölge tipi ataması `#if !UNITY_LUNA` içinde, ışık sahnede; `FindFirstObjectByType` runtime'da yok; klasör adında büyük `I` yok.
- Helis: **1 tur = 40 birim**, açık pencere **±50°**, tepe **`S_top = 200`**, başlangıç **`H₀ = 140`**, kuyruk ucu her zaman **`s < −20`**, `s < 0` kapalı.
- Bölüm **6–20 birim**, **5 renk**; makara kapasitesi **8–24**; **4 slot**; tabla **3 sütun × 4 derinlik** (sıra 0–1 görünür); sarım **10 birim/sn**; tıkanma yenilgisi **3 sn**.
- Tırmanma **2 → 4 birim/sn** (45 sn doğrusal); uyarlanır çarpan **0.6–1.4**; hedef eğri 40. sn'de `S_top − 5`.
- Reklam: tur 45 sn (ilk dokunmayla başlar), reklam başından **55 sn**'de zorunlu end card, outro **2.2 sn**, tek tekrar hakkı `min(45, 55 − geçen − 2.2)`, < 15 sn ise yok.
- Playable boyutu **≤ 5 MB**. Ses yok. Kamera sabit, kule dönmez.
- Yarn Loop'un logosu, adı, karakteri kullanılmaz. Oyun adı **Dragon Tower**.
- Batchmode komutları **Editor kapalıyken** çalışır (proje kilidi). Komutlar `D:\Playable_Demos\dragontower` içinden koşar; `-logFile Logs/x.log` yolu projeye göredir (`DragonTower/Logs/x.log`).
- Test komutu: `unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900` → exit 0 = hepsi geçti; derleme hatası exit 6; test başarısızlığında exit ≠ 0 ve `tests.xml` içinde `result="Failed"`.

## Dosya yapısı

```
dragontower/
  .gitignore  README.md
  tools/luna-config.js
  docs/playworks-spike.md
  DragonTower/
    Packages/manifest.json                         (+ playworks file: yolu, URP)
    luna.json                                      (Playworks penceresi üretir; tools/luna-config.js düzenler)
    Assets/DragonTower/
      Logic/     DragonTower.Logic.asmdef (noEngineReferences)
        DragonTowerInfo.cs  Rng.cs  AdRules.cs  AdFlow.cs          (Rng/AdRules/AdFlow Tower Pop kopyası)
        Helix.cs  Yarn.cs  Segment.cs  Wound.cs  Body.cs  BodyFeeder.cs
        Spool.cs  GameEvent.cs  Slots.cs  Tray.cs  SpoolFeeder.cs
        ClimbConfig.cs  Climb.cs  TutorialSetup.cs  Session.cs
      Runtime/   DragonTower.Runtime.asmdef (refs Logic, UnityEngine.UI)
        Core/    Tween.cs  Ease.cs  Objects.cs  ProcMesh.cs  Palette.cs  Mats.cs   (ilk dördü kopya)
        Dragon/  HelixGeometry.cs  TubeMesh.cs  DragonBodyView.cs  DragonHeadRig.cs
        Tower/   RampMesh.cs  TowerView.cs
        Tray/    TrayLayout.cs  SpoolView.cs  TrayView.cs  TrayInput.cs
        Fx/      ThreadFx.cs
        Art/     ModelSlot.cs  Placeholders.cs  KnitPattern.cs  World.cs          (ModelSlot kopya)
        UI/      UiSprites.cs  Hud.cs                                              (UiSprites kopya)
        Game/    PlayworksBridge.cs  SpikeTube.cs  GameRoot.cs                     (PlayworksBridge kopya)
      Editor/    DragonTower.Editor.asmdef
        DtSetup.cs  UrpSetup.cs  DtSpike.cs  DtArt.cs  DtScene.cs  DtSmoke.cs  DtCapture.cs   (UrpSetup kopya)
      Tests/EditMode/  DragonTower.Tests.asmdef
        SanityTests.cs  AdFlowTests.cs  AdRulesTests.cs  PlayworksNamingTests.cs
        PlayworksTransformFindTests.cs  PlayworksLayerTests.cs
        HelixTests.cs  HelixGeometryTests.cs  TubeMeshTests.cs
        BodyTests.cs  BodyFeederTests.cs  SlotsTests.cs  TrayTests.cs  SpoolFeederTests.cs
        ClimbTests.cs  TutorialSetupTests.cs  SessionTests.cs  ArtTests.cs  WorldTests.cs
        DragonBodyViewTests.cs  TrayViewTests.cs  ThreadFxTests.cs  HudTests.cs  GameRootTests.cs
      Resources/Materials/  Base.mat  BaseEmissive.mat  Knit.mat  KnitGlow.mat  Background.mat
      Resources/Textures/   knit_albedo.png  knit_normal.png  bg_pattern.png
      Resources/Fonts/      Fredoka-Bold.ttf  Fredoka-OFL.txt
      Scenes/  Spike.unity  Main.unity
      Settings/ DragonTower_UrpAsset.asset  DragonTower_Renderer.asset
```

---

### Task 1: Proje iskeleti ve Tower Pop çekirdeğinin kopyası

**Files:**
- Create: `.gitignore`, `DragonTower/` (Unity CLI ile), 4 asmdef, `Logic/DragonTowerInfo.cs`, `Runtime/Core/Palette.cs`, `Runtime/Core/Mats.cs`, `Editor/DtSetup.cs`, `Tests/EditMode/SanityTests.cs`, `PlayworksNamingTests.cs`, `PlayworksTransformFindTests.cs`, `PlayworksLayerTests.cs`
- Copy (Tower Pop'tan, `TowerPop` → `DragonTower`): `Logic/Rng.cs`, `Logic/AdRules.cs`, `Logic/AdFlow.cs`, `Runtime/Core/Tween.cs`, `Ease.cs`, `Objects.cs`, `ProcMesh.cs`, `Runtime/Art/ModelSlot.cs`, `Runtime/Game/PlayworksBridge.cs`, `Runtime/UI/UiSprites.cs`, `Editor/UrpSetup.cs`, `Tests/EditMode/AdFlowTests.cs`, `AdRulesTests.cs`, `Resources/Fonts/Fredoka-Bold.ttf`, `Fredoka-OFL.txt`
- Modify: `DragonTower/Packages/manifest.json`, `Editor/UrpSetup.cs` (malzeme listesi)

**Interfaces:**
- Produces:
  - `DragonTower.Logic.DragonTowerInfo.Name` (`"Dragon Tower"`)
  - `DragonTower.Logic.Rng(uint seed)`: `uint NextUInt()`, `int Range(int maxExclusive)`, `float Value()`
  - `DragonTower.Logic.AdRules` (`RoundSeconds=45`, `HardCapSeconds=55`, `MinRetrySeconds=15`, `OutroSeconds=2.2`, `CanRetry`, `RetryRoundSeconds`, `HardCapReached`)
  - `DragonTower.Logic.AdFlow` (`AdState { Tutorial, Playing, Won, Lost, RetryPrompt, EndCard }`, `Start()`, `OnFirstMove()`, `Tick(float realDt, bool lost)`, `AcceptRetry()`, `State`, `AdElapsed`, `RoundLeft`, `RetryUsed`, `Won`, `event Action<AdState> Changed`)
  - `DragonTower.Tween.Run(float dur, Action<float> up, Action done = null, Func<float,float> ease = null, float delay = 0f) → Tw`, `Tween.Step(float)`, `Tween.KillAll()`, `Tween.Count`; `Tw.Kill()`
  - `DragonTower.Ease.Linear/In/Out/InOut/OutBack(float)`
  - `DragonTower.Objects.Create(string name)`, `Objects.Create(string name, params Type[] components)`
  - `DragonTower.MeshBuilder`, `ProcMesh.Box(Vector3)`, `ProcMesh.Frustum(rBottom, rTop, height, segments)`, `ProcMesh.Cylinder(r, h, segments)`, `ProcMesh.Sphere(r, lon, lat)`
  - `DragonTower.ModelSlot.Create(string name, Transform parent)`, `.Content`, `.Part(string)`
  - `DragonTower.PlayworksBridge.Hook()`, `.InstallFullGame()`, `.GameEnded()`, `event Paused`, `event Resumed`
  - `DragonTower.UiSprites.Rounded`, `.Circle`, `.Hand`, `.Arrow`
  - `DragonTower.Palette.Yarn` (`Color[5]`), `Palette.Background`, `BackgroundGlyph`, `Tower`, `TowerDark`, `Dragon`, `Horn`, `Gold`, `Cushion`, `Wood`, `SpoolCap`, `UiCream`, `UiBrown`, `DangerLow`, `DangerHigh`
  - `DragonTower.Mats.Base`, `Mats.Solid(Color c, float gloss = 0.55f)`, `Mats.Emissive(Color c, Color emission)`
  - `DragonTower.EditorTools.DtSetup.Configure()`, `DtSetup.BaseMatPath`, `DtSetup.EmissiveMatPath`; `UrpSetup.EnsureUrpSettings()`

- [ ] **Step 1: Editor'ün kurulu olduğunu doğrula**

```powershell
unity editors --installed --format json --no-banner
```
Expected: listede `6000.0.83f1` ve `modules` içinde Web. Yoksa: `unity install 6000.0.83f1 --module webgl --yes --accept-eula`.

- [ ] **Step 2: Projeyi oluştur**

```powershell
unity projects create "DragonTower" --path "D:\Playable_Demos\dragontower" --editor-version 6000.0.83f1 --template com.unity.template.3d --non-interactive
```
Expected: `D:\Playable_Demos\dragontower\DragonTower\ProjectSettings\ProjectVersion.txt` → `m_EditorVersion: 6000.0.83f1`.

- [ ] **Step 3: git ve .gitignore**

`D:\Playable_Demos\dragontower\.gitignore`:
```gitignore
DragonTower/[Ll]ibrary/
DragonTower/[Tt]emp/
DragonTower/[Oo]bj/
DragonTower/[Bb]uild/
DragonTower/[Bb]uilds/
DragonTower/[Ll]ogs/
DragonTower/[Uu]ser[Ss]ettings/
DragonTower/LunaTemp/
DragonTower/*.csproj
DragonTower/*.sln
DragonTower/*.slnx
DragonTower/.vs/
DragonTower/.idea/
*.log
test-results*.xml
.superpowers/
```
```powershell
git init -b main
```

- [ ] **Step 4: Paketleri manifest'e ekle**

`DragonTower/Packages/manifest.json` → `"dependencies"` içine ekle (şablonda `com.unity.ugui` ve `com.unity.test-framework` yoksa `"com.unity.ugui": "2.0.0"` ve `"com.unity.test-framework": "1.4.6"` de ekle):
```json
"com.unity.playworks.upp": "file:../../../stackrunner-unity/playworks/7.2.0/scripts",
"com.unity.render-pipelines.universal": "17.0.4",
```
Yol `Packages/` klasörüne göre çözülür: `Packages → DragonTower → dragontower → Playable_Demos`.

- [ ] **Step 5: asmdef dosyaları**

`DragonTower/Assets/DragonTower/Logic/DragonTower.Logic.asmdef`:
```json
{ "name": "DragonTower.Logic", "rootNamespace": "DragonTower.Logic", "references": [], "includePlatforms": [], "excludePlatforms": [], "allowUnsafeCode": false, "overrideReferences": false, "precompiledReferences": [], "autoReferenced": true, "defineConstraints": [], "versionDefines": [], "noEngineReferences": true }
```
`DragonTower/Assets/DragonTower/Runtime/DragonTower.Runtime.asmdef`:
```json
{ "name": "DragonTower.Runtime", "rootNamespace": "DragonTower", "references": ["DragonTower.Logic", "UnityEngine.UI"], "includePlatforms": [], "excludePlatforms": [], "allowUnsafeCode": false, "overrideReferences": false, "precompiledReferences": [], "autoReferenced": true, "defineConstraints": [], "versionDefines": [], "noEngineReferences": false }
```
`DragonTower/Assets/DragonTower/Editor/DragonTower.Editor.asmdef`:
```json
{ "name": "DragonTower.Editor", "rootNamespace": "DragonTower.EditorTools", "references": ["DragonTower.Logic", "DragonTower.Runtime", "UnityEngine.UI", "Unity.RenderPipelines.Universal.Runtime", "Unity.RenderPipelines.Universal.Editor"], "includePlatforms": ["Editor"], "excludePlatforms": [], "allowUnsafeCode": false, "overrideReferences": false, "precompiledReferences": [], "autoReferenced": true, "defineConstraints": [], "versionDefines": [], "noEngineReferences": false }
```
`DragonTower/Assets/DragonTower/Tests/EditMode/DragonTower.Tests.asmdef`:
```json
{ "name": "DragonTower.Tests", "rootNamespace": "DragonTower.Tests", "references": ["DragonTower.Logic", "DragonTower.Runtime", "UnityEngine.TestRunner", "UnityEditor.TestRunner", "Unity.RenderPipelines.Universal.Runtime", "Unity.RenderPipelines.Core.Runtime"], "includePlatforms": ["Editor"], "excludePlatforms": [], "allowUnsafeCode": false, "overrideReferences": true, "precompiledReferences": ["nunit.framework.dll"], "autoReferenced": false, "defineConstraints": ["UNITY_INCLUDE_TESTS"], "versionDefines": [], "noEngineReferences": false }
```

- [ ] **Step 6: Başarısız sanity testini yaz**

`DragonTower/Assets/DragonTower/Tests/EditMode/SanityTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class SanityTests
    {
        [Test]
        public void LogicAssemblyIsReferenced()
        {
            Assert.AreEqual("Dragon Tower", DragonTowerInfo.Name);
        }
    }
}
```

- [ ] **Step 7: Testi koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (derleme hatası: `DragonTowerInfo` yok).

- [ ] **Step 8: Tower Pop dosyalarını kopyala**

```powershell
$src = "D:\Playable_Demos\untitled\TowerPop\Assets\TowerPop"
$dst = "D:\Playable_Demos\dragontower\DragonTower\Assets\DragonTower"
$files = @(
  "Logic\Rng.cs", "Logic\AdRules.cs", "Logic\AdFlow.cs",
  "Runtime\Core\Tween.cs", "Runtime\Core\Ease.cs", "Runtime\Core\Objects.cs", "Runtime\Core\ProcMesh.cs",
  "Runtime\Art\ModelSlot.cs", "Runtime\Game\PlayworksBridge.cs", "Runtime\UI\UiSprites.cs",
  "Editor\UrpSetup.cs",
  "Tests\EditMode\AdFlowTests.cs", "Tests\EditMode\AdRulesTests.cs"
)
$utf8 = New-Object System.Text.UTF8Encoding($false)
foreach ($f in $files) {
  $text = [IO.File]::ReadAllText((Join-Path $src $f))
  $text = $text.Replace("TowerPop", "DragonTower").Replace("Tower Pop", "Dragon Tower")
  $out = Join-Path $dst $f
  New-Item -ItemType Directory -Force (Split-Path $out) | Out-Null
  [IO.File]::WriteAllText($out, $text, $utf8)
}
New-Item -ItemType Directory -Force "$dst\Resources\Fonts" | Out-Null
Copy-Item "$src\Resources\Fonts\Fredoka-Bold.ttf" "$dst\Resources\Fonts\"
Copy-Item "$src\Resources\Fonts\Fredoka-OFL.txt" "$dst\Resources\Fonts\"
Select-String -Path "$dst\**\*.cs" -Pattern "TowerPop" -SimpleMatch
```
Expected: son komut hiçbir satır basmaz (kopyalarda `TowerPop` kalmadı). `.meta` dosyaları kopyalanmaz; Unity yenilerini üretir.

- [ ] **Step 9: UrpSetup malzeme listesini güncelle**

`Editor/UrpSetup.cs` içinde `MaterialPaths` dizisini değiştir:
```csharp
        static readonly string[] MaterialPaths =
        {
            "Assets/DragonTower/Resources/Materials/Base.mat",
            "Assets/DragonTower/Resources/Materials/BaseEmissive.mat",
            "Assets/DragonTower/Resources/Materials/Knit.mat",
            "Assets/DragonTower/Resources/Materials/KnitGlow.mat",
        };
```
(`Knit` ve `KnitGlow` Task 7'de oluşur; olmayan yol `ConvertMaterials` içinde `mat == null` ile atlanır.)

- [ ] **Step 10: Minimal kod, palet, malzemeler, proje ayarları**

`Logic/DragonTowerInfo.cs`:
```csharp
namespace DragonTower.Logic
{
    public static class DragonTowerInfo
    {
        public const string Name = "Dragon Tower";
    }
}
```

`Runtime/Core/Palette.cs`:
```csharp
using UnityEngine;

namespace DragonTower
{
    /// Referans kareden örneklenmiş renkler (sRGB Color32).
    public static class Palette
    {
        /// İplik renkleri; indeks = mantıktaki renk (Yarn.Colors = 5).
        public static readonly Color[] Yarn =
        {
            new Color32(0xE8, 0x3A, 0x3A, 0xFF), // 0 kırmızı
            new Color32(0xF5, 0xA6, 0x23, 0xFF), // 1 turuncu-sarı
            new Color32(0x2B, 0xC8, 0xB8, 0xFF), // 2 turkuaz
            new Color32(0x2F, 0x6D, 0xE0, 0xFF), // 3 mavi
            new Color32(0x45, 0xB8, 0x3F, 0xFF), // 4 yeşil
        };

        public static readonly Color Background = new Color32(0x3A, 0x2A, 0x8A, 0xFF);
        public static readonly Color BackgroundGlyph = new Color32(0x45, 0x34, 0x9B, 0xFF);
        public static readonly Color Tower = new Color32(0x5B, 0x44, 0xB0, 0xFF);
        public static readonly Color TowerDark = new Color32(0x48, 0x35, 0x92, 0xFF);
        public static readonly Color Dragon = new Color32(0xF0, 0x7A, 0x2A, 0xFF);
        public static readonly Color Horn = new Color32(0xF2, 0xE2, 0xC0, 0xFF);
        public static readonly Color Gold = new Color32(0xE9, 0xB4, 0x3A, 0xFF);
        public static readonly Color Cushion = new Color32(0xC6, 0x34, 0x3A, 0xFF);
        public static readonly Color Wood = new Color32(0x7A, 0x4A, 0x2A, 0xFF);
        public static readonly Color SpoolCap = new Color32(0xF6, 0xEE, 0xE6, 0xFF);
        public static readonly Color UiCream = new Color32(0xF6, 0xEE, 0xE6, 0xFF);
        public static readonly Color UiBrown = new Color32(0x5A, 0x33, 0x36, 0xFF);
        public static readonly Color DangerLow = new Color32(0xFF, 0xA2, 0x1F, 0xFF);
        public static readonly Color DangerHigh = new Color32(0xF0, 0x3E, 0x32, 0xFF);
    }
}
```

`Runtime/Core/Mats.cs`:
```csharp
using System.Collections.Generic;
using UnityEngine;

namespace DragonTower
{
    /// Malzemeler Resources'taki URP/Lit asset'lerinden klonlanır (Shader.Find build'de
    /// shader'ı bulamayabilir). Aynı renge aynı malzeme: batching bozulmaz.
    /// Playworks MaterialPropertyBlock referansını paylaşıyor: renk her zaman malzeme klonuyla verilir.
    public static class Mats
    {
        static Material baseMat, emissiveMat;
        static readonly Dictionary<long, Material> Cache = new Dictionary<long, Material>();

        public static Material Base
        {
            get
            {
                if (baseMat == null) baseMat = Resources.Load<Material>("Materials/Base");
                return baseMat;
            }
        }

        public static Material Solid(Color c, float gloss = 0.55f)
        {
            Color32 k = c;
            long key = ((long)k.r << 32) | ((long)k.g << 24) | ((long)k.b << 16) | ((long)k.a << 8) | (long)(gloss * 100f);
            Material m;
            if (Cache.TryGetValue(key, out m) && m != null) return m;
            m = new Material(Base);
            m.color = c;
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", gloss);
            Cache[key] = m;
            return m;
        }

        /// BaseEmissive.mat'ten klonlanır (_EMISSION varyantı build'de kalsın).
        public static Material Emissive(Color c, Color emission)
        {
            if (emissiveMat == null) emissiveMat = Resources.Load<Material>("Materials/BaseEmissive");
            var m = new Material(emissiveMat);
            m.color = c;
            m.SetColor("_BaseColor", c);
            m.SetColor("_EmissionColor", emission);
            return m;
        }
    }
}
```

`Editor/DtSetup.cs`:
```csharp
// Dragon Tower — proje ayarları. Batchmode:
//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSetup.Configure -logFile Logs/setup.log
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace DragonTower.EditorTools
{
    public static class DtSetup
    {
        public const string BaseMatPath = "Assets/DragonTower/Resources/Materials/Base.mat";
        public const string EmissiveMatPath = "Assets/DragonTower/Resources/Materials/BaseEmissive.mat";

        [MenuItem("Dragon Tower/Projeyi ayarla")]
        public static void Configure()
        {
            PlayerSettings.companyName = "Playable Demos";
            PlayerSettings.productName = "Dragon Tower";
            PlayerSettings.colorSpace = ColorSpace.Linear;

            var webgl = NamedBuildTarget.WebGL;
            PlayerSettings.SetScriptingBackend(webgl, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(webgl, ManagedStrippingLevel.High);
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.dataCaching = false;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.stripUnusedMeshComponents = true;
            Physics.simulationMode = SimulationMode.Script;
            SetLegacyInput();
            SetShaderStripping();
            SetShadowQuality();

            EnsureBaseMaterials();
            UrpSetup.EnsureUrpSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("[DragonTower] proje ayarlari yazildi.");
        }

        /// Playworks UnityEngine.Input'u destekler; yeni Input System'e güvenmiyoruz.
        static void SetLegacyInput()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var prop = so.FindProperty("activeInputHandler");
            if (prop == null || prop.intValue == 0) return;
            prop.intValue = 0;
            so.ApplyModifiedProperties();
        }

        /// Playworks LP1001: otomatik stripping sis/lightmap varyantlarını atabilir; Custom + hepsi dahil.
        static void SetShaderStripping()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            string[] custom = { "m_LightmapStripping", "m_FogStripping" };
            string[] keep =
            {
                "m_LightmapKeepPlain", "m_LightmapKeepDirCombined", "m_LightmapKeepDynamicPlain",
                "m_LightmapKeepDynamicDirCombined", "m_LightmapKeepShadowMask", "m_LightmapKeepSubtractive",
                "m_FogKeepLinear", "m_FogKeepExp", "m_FogKeepExp2",
            };
            foreach (var name in custom) { var p = so.FindProperty(name); if (p != null) p.intValue = 1; }
            foreach (var name in keep) { var p = so.FindProperty(name); if (p != null) p.boolValue = true; }
            so.ApplyModifiedProperties();
        }

        /// Playworks Realtime Shadows dokümanı: Shadowmask Mode = Shadowmask, Stable Fit; bütün seviyeler.
        static void SetShadowQuality()
        {
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowResolution = ShadowResolution.Low;
                QualitySettings.shadowCascades = 0;
                QualitySettings.shadowProjection = ShadowProjection.StableFit;
                QualitySettings.shadowNearPlaneOffset = 0f;
                QualitySettings.shadowDistance = 30f;
                QualitySettings.shadowmaskMode = ShadowmaskMode.Shadowmask;
                QualitySettings.antiAliasing = 2;
            }
            QualitySettings.SetQualityLevel(current, false);
        }

        /// Oyun malzemeleri bu asset'lerden klonlanır. Emisyonlu varyant ayrı asset olmalı:
        /// yoksa _EMISSION varyantı build'den atılır. (Shader.Find burada editörde; oyun kodunda yasak.)
        static void EnsureBaseMaterials()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(BaseMatPath));
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(BaseMatPath);
            if (mat == null)
            {
                mat = new Material(lit) { name = "Base" };
                mat.SetFloat("_Smoothness", 0.55f);
                AssetDatabase.CreateAsset(mat, BaseMatPath);
            }
            else mat.shader = lit;

            var emissive = AssetDatabase.LoadAssetAtPath<Material>(EmissiveMatPath);
            if (emissive == null)
            {
                emissive = new Material(lit) { name = "BaseEmissive" };
                emissive.EnableKeyword("_EMISSION");
                emissive.SetColor("_EmissionColor", Color.white);
                emissive.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                AssetDatabase.CreateAsset(emissive, EmissiveMatPath);
            }
            else emissive.shader = lit;
        }
    }
}
```

- [ ] **Step 11: Playworks koruma testleri**

`Tests/EditMode/PlayworksNamingTests.cs`:
```csharp
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class PlayworksNamingTests
    {
        // Playworks Develop build'inin izleme kodu, adı 'I' ile başlayan property getter'ları
        // için bozuk JS üretiyor: TRACE( "X#IsEmpty"#get", this ) → siyah ekran. Metotlar sorunsuz.
        [Test]
        public void NoPropertyNameStartsWithI()
        {
            const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic |
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            var offenders = new List<string>();
            foreach (var asm in new[] { typeof(DragonTowerInfo).Assembly, typeof(Tween).Assembly })
                foreach (var type in asm.GetTypes())
                    foreach (var prop in type.GetProperties(All))
                        if (prop.Name.StartsWith("I")) offenders.Add(type.FullName + "." + prop.Name);
            Assert.IsEmpty(offenders, "Playworks TRACE bozulur; metoda çevir veya yeniden adlandır");
        }
    }
}
```

`Tests/EditMode/PlayworksTransformFindTests.cs`:
```csharp
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace DragonTower.Tests
{
    public class PlayworksTransformFindTests
    {
        // Playworks'te Transform.Find düz Transform döndürüyor; (RectTransform) cast'i patlıyor.
        [Test]
        public void RuntimeCodeDoesNotUseTransformFind()
        {
            var root = Path.Combine(Application.dataPath, "DragonTower/Runtime");
            var offenders = new List<string>();
            foreach (var file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                var lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                    if (lines[i].Contains("transform.Find(")) offenders.Add(Path.GetFileName(file) + ":" + (i + 1));
            }
            Assert.IsEmpty(offenders);
        }
    }
}
```

`Tests/EditMode/PlayworksLayerTests.cs`:
```csharp
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace DragonTower.Tests
{
    public class PlayworksLayerTests
    {
        // Playworks'te `new GameObject` düğümünün layerMask'i 0 kalıyor → gölge haritasına yazılmıyor.
        [Test]
        public void RuntimeCodeCreatesGameObjectsThroughObjects()
        {
            var root = Path.Combine(Application.dataPath, "DragonTower/Runtime");
            var offenders = new List<string>();
            foreach (var file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                if (Path.GetFileName(file) == "Objects.cs") continue;
                var lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                    if (lines[i].Contains("new GameObject(") || lines[i].Contains("GameObject.CreatePrimitive("))
                        offenders.Add(Path.GetFileName(file) + ":" + (i + 1));
            }
            Assert.IsEmpty(offenders);
        }
    }
}
```

- [ ] **Step 12: Ayarları uygula, testleri koştur**

```powershell
unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSetup.Configure -logFile Logs/setup.log
Select-String -Path DragonTower/Logs/setup.log -Pattern "\[DragonTower\]"
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: ilk komut exit 0; log'da `[DragonTower] proje ayarlari yazildi.` ve `[DragonTower] URP aktif`; test exit 0 (Sanity, AdFlow ×10, AdRules ×3, Playworks koruma ×3 geçer).

- [ ] **Step 13: Commit**

```powershell
git add .gitignore docs DragonTower/Assets DragonTower/Packages DragonTower/ProjectSettings
git commit -m "chore: Dragon Tower Unity 6000.0 projesi, URP, Playworks paketi ve Tower Pop çekirdeği"
```

---

### Task 2: Helis, tüp mesh ve Playworks spike'ı (risk avı)

Amaç: mimarinin en riskli varsayımını **gerçek export'ta** ölçmek: helis boyunca her kare yeniden kurulan, çok submesh'li tüp mesh Playworks'te doğru görünüyor ve telefonda yeterince hızlı. Spike üretim kodunu (`Helix`, `HelixGeometry`, `TubeMesh`) kullanır; sonuç doğrudan geçerlidir.

**Files:**
- Create: `Logic/Helix.cs`, `Runtime/Dragon/HelixGeometry.cs`, `Runtime/Dragon/TubeMesh.cs`, `Runtime/Game/SpikeTube.cs`, `Editor/DtSpike.cs`, `tools/luna-config.js`, `docs/playworks-spike.md`
- Test: `Tests/EditMode/HelixTests.cs`, `HelixGeometryTests.cs`, `TubeMeshTests.cs`

**Interfaces:**
- Consumes: `Objects.Create`, `Mats.Solid`, `Palette.Yarn`, `DtSetup.Configure`, `DtSetup.BaseMatPath`
- Produces:
  - `DragonTower.Logic.Helix`: `const int UnitsPerTurn = 40`, `const float WindowDegrees = 50f`, `const float TopS = 200f`, `const float StartGap = 60f`, `static float AngleDegrees(float s)` (0–360), `static float FacingOffset(float s)` (0–180), `static bool IsOpen(float s)`
  - `DragonTower.HelixGeometry`: `const float Radius = 1.25f`, `TurnHeight = 0.72f`, `TubeRadius = 0.27f`, `BaseY = 1.2f`; `static Vector3 Point(float s)`, `Outward(float s)`, `Tangent(float s)`, `static float TopY()`
  - `DragonTower.TubeRing` struct (`float P`, `float Radius`, `int Sub`; ctor `(p, radius, sub)`)
  - `DragonTower.TubeMesh(int submeshes)`: `const int Sides = 10`, `const float UvPerUnit = 0.5f`, `Mesh Mesh`, `void Build(List<TubeRing> rings)`, `int VertexCount()`, `int TriangleIndexCount(int submesh)`
  - `tools/luna-config.js`: `node tools/luna-config.js` → `luna.json`'a Tests hariç tutma, `Resources` altındaki bütün dosyaları includes, doku override'ları, gölge ve Runtime Analysis bayrakları
  - `docs/playworks-spike.md` karar kaydı. **Telefon FPS < 50 ya da build > 4 ms ise sonraki göreve geçilmez**; kullanıcıya bildirilir (yedek yol ayrı plan: sabit tüp + vertex shader bükme).

- [ ] **Step 1: Başarısız Helix testlerini yaz**

`Tests/EditMode/HelixTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class HelixTests
    {
        [Test]
        public void AngleWrapsEveryFortyUnits()
        {
            Assert.AreEqual(0f, Helix.AngleDegrees(0f), 1e-4f);
            Assert.AreEqual(90f, Helix.AngleDegrees(10f), 1e-4f);
            Assert.AreEqual(0f, Helix.AngleDegrees(80f), 1e-4f);
            Assert.AreEqual(315f, Helix.AngleDegrees(-5f), 1e-4f);
        }

        [Test]
        public void FacingOffsetIsDistanceToCameraDirection()
        {
            Assert.AreEqual(0f, Helix.FacingOffset(120f), 1e-4f);
            Assert.AreEqual(45f, Helix.FacingOffset(85f), 1e-4f);
            Assert.AreEqual(45f, Helix.FacingOffset(75f), 1e-4f);
            Assert.AreEqual(180f, Helix.FacingOffset(100f), 1e-4f);
        }

        [Test]
        public void OpenWindowIsPlusMinusFiftyDegreesAboveZero()
        {
            Assert.IsTrue(Helix.IsOpen(80f));
            Assert.IsTrue(Helix.IsOpen(85f));     // 45°
            Assert.IsFalse(Helix.IsOpen(86f));    // 54°
            Assert.IsTrue(Helix.IsOpen(5f));
            Assert.IsTrue(Helix.IsOpen(0f));
            Assert.IsFalse(Helix.IsOpen(-1f));    // tabla örtme çizgisinin altı
            Assert.IsFalse(Helix.IsOpen(100f));   // arka yüz
        }

        [Test]
        public void StartHeadIsSixtyUnitsBelowTop()
        {
            Assert.AreEqual(140f, Helix.TopS - Helix.StartGap, 1e-4f);
        }
    }
}
```

- [ ] **Step 2: Başarısız geometri ve tüp testlerini yaz**

`Tests/EditMode/HelixGeometryTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower.Tests
{
    public class HelixGeometryTests
    {
        [Test]
        public void ZeroFacesCameraOnMinusZ()
        {
            var p = HelixGeometry.Point(0f);
            Assert.AreEqual(0f, p.x, 1e-4f);
            Assert.AreEqual(HelixGeometry.BaseY, p.y, 1e-4f);
            Assert.AreEqual(-HelixGeometry.Radius, p.z, 1e-4f);
        }

        [Test]
        public void QuarterTurnIsOnPlusXAndRisesQuarterTurnHeight()
        {
            var p = HelixGeometry.Point(10f);
            Assert.AreEqual(HelixGeometry.Radius, p.x, 1e-4f);
            Assert.AreEqual(HelixGeometry.BaseY + HelixGeometry.TurnHeight * 0.25f, p.y, 1e-4f);
            Assert.AreEqual(0f, p.z, 1e-4f);
        }

        [Test]
        public void TangentMatchesFiniteDifferenceAndIsPerpendicularToOutward()
        {
            for (float s = -10f; s < 210f; s += 7.3f)
            {
                var diff = (HelixGeometry.Point(s + 0.01f) - HelixGeometry.Point(s)).normalized;
                Assert.Greater(Vector3.Dot(diff, HelixGeometry.Tangent(s)), 0.999f, "s=" + s);
                Assert.AreEqual(0f, Vector3.Dot(HelixGeometry.Outward(s), HelixGeometry.Tangent(s)), 1e-4f);
            }
        }

        [Test]
        public void TopIsFiveTurnsAboveBase()
        {
            Assert.AreEqual(HelixGeometry.BaseY + 5f * HelixGeometry.TurnHeight, HelixGeometry.TopY(), 1e-4f);
            Assert.AreEqual(200f, Helix.TopS, 1e-4f);
        }
    }
}
```

`Tests/EditMode/TubeMeshTests.cs`:
```csharp
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace DragonTower.Tests
{
    public class TubeMeshTests
    {
        static List<TubeRing> ThreeRings()
        {
            return new List<TubeRing>
            {
                new TubeRing(0f, 0.27f, 0),
                new TubeRing(1f, 0.27f, 1),
                new TubeRing(2f, 0.27f, 1),
            };
        }

        [Test]
        public void VertexAndTriangleCountsFollowRingsAndSubmeshes()
        {
            var tube = new TubeMesh(2);
            tube.Build(ThreeRings());
            int ring = TubeMesh.Sides + 1;
            Assert.AreEqual(3 * ring, tube.VertexCount());
            Assert.AreEqual(3 * ring, tube.Mesh.vertexCount);
            Assert.AreEqual(2, tube.Mesh.subMeshCount);
            Assert.AreEqual(TubeMesh.Sides * 6, tube.TriangleIndexCount(0));
            Assert.AreEqual(TubeMesh.Sides * 6, tube.TriangleIndexCount(1));
            Assert.AreEqual(TubeMesh.Sides * 6, tube.Mesh.GetTriangles(1).Length);
        }

        [Test]
        public void TrianglesFaceOutward()
        {
            var tube = new TubeMesh(2);
            tube.Build(ThreeRings());
            var v = tube.Mesh.vertices;
            var n = tube.Mesh.normals;
            for (int sub = 0; sub < 2; sub++)
            {
                var t = tube.Mesh.GetTriangles(sub);
                for (int i = 0; i < t.Length; i += 3)
                {
                    var face = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]);
                    Assert.Greater(Vector3.Dot(face, n[t[i]]), 0f, "üçgen " + (i / 3) + " içe bakıyor");
                }
            }
        }

        [Test]
        public void RingVerticesSitOnTubeRadius()
        {
            var tube = new TubeMesh(1);
            tube.Build(new List<TubeRing> { new TubeRing(5f, 0.3f, 0), new TubeRing(6f, 0.15f, 0) });
            var v = tube.Mesh.vertices;
            int ring = TubeMesh.Sides + 1;
            for (int k = 0; k < ring; k++)
            {
                Assert.AreEqual(0.3f, (v[k] - HelixGeometry.Point(5f)).magnitude, 1e-3f);
                Assert.AreEqual(0.15f, (v[ring + k] - HelixGeometry.Point(6f)).magnitude, 1e-3f);
            }
        }

        [Test]
        public void RebuildReplacesPreviousGeometry()
        {
            var tube = new TubeMesh(2);
            tube.Build(ThreeRings());
            tube.Build(new List<TubeRing> { new TubeRing(0f, 0.27f, 0), new TubeRing(1f, 0.27f, 0) });
            Assert.AreEqual(2 * (TubeMesh.Sides + 1), tube.Mesh.vertexCount);
            Assert.AreEqual(0, tube.TriangleIndexCount(1));
        }
    }
}
```

- [ ] **Step 3: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`Helix`, `HelixGeometry`, `TubeMesh`, `TubeRing` yok).

- [ ] **Step 4: Helix**

`Logic/Helix.cs`:
```csharp
namespace DragonTower.Logic
{
    /// Rampa helisi mantık birimleriyle. s = 0 tabla örtme çizgisi ve kameraya bakan yön (açı 0°).
    public static class Helix
    {
        public const int UnitsPerTurn = 40;
        public const float WindowDegrees = 50f;
        public const float TopS = 200f;
        public const float StartGap = 60f;

        /// 0–360. 360/40 = 9 tam sayı: yarım birimler float'ta tam çıkar.
        public static float AngleDegrees(float s)
        {
            float m = s % UnitsPerTurn;
            if (m < 0f) m += UnitsPerTurn;
            return m * (360f / UnitsPerTurn);
        }

        /// Kamera yönüne açısal uzaklık, 0–180.
        public static float FacingOffset(float s)
        {
            float a = AngleDegrees(s);
            return a > 180f ? 360f - a : a;
        }

        public static bool IsOpen(float s)
        {
            return s >= 0f && FacingOffset(s) <= WindowDegrees;
        }
    }
}
```

- [ ] **Step 5: HelixGeometry**

`Runtime/Dragon/HelixGeometry.cs`:
```csharp
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Mantıktaki helis konumunu (s, birim) dünya uzayına çevirir. Kule ekseni dünya Y;
    /// s = 0 kameraya bakan yüzde (−Z); s arttıkça üstten bakınca saat yönünün tersine döner.
    public static class HelixGeometry
    {
        public const float Radius = 1.25f;
        public const float TurnHeight = 0.72f;
        public const float TubeRadius = 0.27f;
        public const float BaseY = 1.2f;

        static float Theta(float s) { return s / Helix.UnitsPerTurn * Mathf.PI * 2f; }

        public static Vector3 Point(float s)
        {
            float th = Theta(s);
            return new Vector3(Radius * Mathf.Sin(th), BaseY + s / Helix.UnitsPerTurn * TurnHeight, -Radius * Mathf.Cos(th));
        }

        public static Vector3 Outward(float s)
        {
            float th = Theta(s);
            return new Vector3(Mathf.Sin(th), 0f, -Mathf.Cos(th));
        }

        public static Vector3 Tangent(float s)
        {
            float th = Theta(s);
            float k = Mathf.PI * 2f / Helix.UnitsPerTurn;
            return new Vector3(Radius * k * Mathf.Cos(th), TurnHeight / Helix.UnitsPerTurn, Radius * k * Mathf.Sin(th)).normalized;
        }

        public static float TopY() { return Point(Helix.TopS).y; }
    }
}
```

- [ ] **Step 6: TubeMesh**

`Runtime/Dragon/TubeMesh.cs`:
```csharp
using System.Collections.Generic;
using UnityEngine;

namespace DragonTower
{
    /// Helis boyunca bir halka. Sub: bu halkadan bir sonrakine uzanan dilimin submesh'i.
    public struct TubeRing
    {
        public float P;
        public float Radius;
        public int Sub;

        public TubeRing(float p, float radius, int sub) { P = p; Radius = radius; Sub = sub; }
    }

    /// Her kare yeniden kurulan tüp. Listeler ve Mesh yeniden kullanılır: kare başına tahsis yok.
    public sealed class TubeMesh
    {
        public const int Sides = 10;
        /// Doku bir birimde yarım kez döşenir (2 birim = 1 doku yüksekliği).
        public const float UvPerUnit = 0.5f;

        readonly List<Vector3> verts = new List<Vector3>(8192);
        readonly List<Vector3> normals = new List<Vector3>(8192);
        readonly List<Vector2> uvs = new List<Vector2>(8192);
        readonly List<int>[] tris;

        public Mesh Mesh { get; private set; }

        public TubeMesh(int submeshes)
        {
            Mesh = new Mesh { name = "dragon_tube" };
            tris = new List<int>[submeshes];
            for (int i = 0; i < submeshes; i++) tris[i] = new List<int>(4096);
        }

        public int VertexCount() { return verts.Count; }
        public int TriangleIndexCount(int submesh) { return tris[submesh].Count; }

        public void Build(List<TubeRing> rings)
        {
            verts.Clear();
            normals.Clear();
            uvs.Clear();
            for (int i = 0; i < tris.Length; i++) tris[i].Clear();

            int ringSize = Sides + 1;
            for (int i = 0; i < rings.Count; i++)
            {
                var r = rings[i];
                Vector3 c = HelixGeometry.Point(r.P);
                Vector3 n = HelixGeometry.Outward(r.P);
                Vector3 b = Vector3.Cross(HelixGeometry.Tangent(r.P), n);
                for (int k = 0; k <= Sides; k++)
                {
                    float phi = k * Mathf.PI * 2f / Sides;
                    Vector3 d = n * Mathf.Cos(phi) + b * Mathf.Sin(phi);
                    verts.Add(c + d * r.Radius);
                    normals.Add(d);
                    uvs.Add(new Vector2((float)k / Sides, r.P * UvPerUnit));
                }
            }

            // Sarım: (a, c, b) ve (a, a2, c) → cross dışarı bakar (TubeMeshTests.TrianglesFaceOutward).
            for (int i = 0; i + 1 < rings.Count; i++)
            {
                var list = tris[rings[i].Sub];
                int a0 = i * ringSize, b0 = (i + 1) * ringSize;
                for (int k = 0; k < Sides; k++)
                {
                    int a = a0 + k, a2 = a0 + k + 1, b = b0 + k, c = b0 + k + 1;
                    list.Add(a); list.Add(c); list.Add(b);
                    list.Add(a); list.Add(a2); list.Add(c);
                }
            }

            Mesh.Clear();
            Mesh.SetVertices(verts);
            Mesh.SetNormals(normals);
            Mesh.SetUVs(0, uvs);
            Mesh.subMeshCount = tris.Length;
            for (int i = 0; i < tris.Length; i++) Mesh.SetTriangles(tris[i], i);
            Mesh.RecalculateBounds();
        }
    }
}
```

- [ ] **Step 7: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0. `TrianglesFaceOutward` düşerse iki `list.Add` satırında `c` ile `b`'yi ve `a2` ile `c`'yi yer değiştir; testi tekrar koştur.

- [ ] **Step 8: Spike betiği**

`Runtime/Game/SpikeTube.cs`:
```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DragonTower
{
    /// Playworks spike'ı: 300 birimlik 5 submesh'li tüpü her kare yeniden kurar; FPS ve kurma süresini yazar.
    /// Bantlar yukarı kayar (oyundaki tırmanma gibi), yani her kare bütün vertex'ler değişir.
    public sealed class SpikeTube : MonoBehaviour
    {
        const int Units = 300;
        const int Band = 12;

        TubeMesh tube;
        readonly List<TubeRing> rings = new List<TubeRing>(Units * 2 + 1);
        Text label;
        float fps = 60f, buildMs, phase, labelTimer;

        void Start()
        {
            var go = Objects.Create("tube", typeof(MeshFilter), typeof(MeshRenderer));
            tube = new TubeMesh(Palette.Yarn.Length);
            go.GetComponent<MeshFilter>().sharedMesh = tube.Mesh;
            var mats = new Material[Palette.Yarn.Length];
            for (int i = 0; i < mats.Length; i++) mats[i] = Mats.Solid(Palette.Yarn[i], 0.3f);
            go.GetComponent<MeshRenderer>().sharedMaterials = mats;
            label = BuildLabel();
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            fps = Mathf.Lerp(fps, 1f / Mathf.Max(dt, 1e-4f), 0.05f);
            phase += dt * 4f;

            float t0 = Time.realtimeSinceStartup;
            rings.Clear();
            float head = Units - 2 + (phase % 1f);
            int shift = (int)phase;
            for (int j = Units - 1; j >= 0; j--)
            {
                float p = head - j;
                int sub = ((j + shift) / Band) % Palette.Yarn.Length;
                rings.Add(new TubeRing(p - 0.5f, HelixGeometry.TubeRadius, sub));
                rings.Add(new TubeRing(p, HelixGeometry.TubeRadius, sub));
            }
            rings.Add(new TubeRing(head + 0.5f, HelixGeometry.TubeRadius, 0));
            tube.Build(rings);
            buildMs = Mathf.Lerp(buildMs, (Time.realtimeSinceStartup - t0) * 1000f, 0.1f);

            labelTimer -= dt;
            if (labelTimer > 0f) return;
            labelTimer = 0.25f;
            label.text = "FPS " + fps.ToString("0") + "   vert " + tube.VertexCount() + "   build " + buildMs.ToString("0.00") + " ms";
        }

        Text BuildLabel()
        {
            var canvasGo = Objects.Create("canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.referencePixelsPerUnit = 100f;
            canvas.referencePixelsPerUnit = 100f;

            var go = Objects.Create("label", typeof(RectTransform));
            go.transform.SetParent(canvasGo.transform, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -60f);
            rect.sizeDelta = new Vector2(0f, 120f);
            var text = go.AddComponent<Text>();
            text.font = Resources.Load<Font>("Fonts/Fredoka-Bold");
            text.fontSize = 56;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }
    }
}
```

- [ ] **Step 9: Spike sahnesini üreten editör aracı**

`Editor/DtSpike.cs`:
```csharp
//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSpike.Create -logFile Logs/spike.log
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace DragonTower.EditorTools
{
    public static class DtSpike
    {
        public const string ScenePath = "Assets/DragonTower/Scenes/Spike.unity";

        [MenuItem("Dragon Tower/Spike sahnesini üret")]
        public static void Create()
        {
            DtSetup.Configure();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Playworks shader stripping'i Base malzemesini atmasın.
            var keep = GameObject.CreatePrimitive(PrimitiveType.Quad);
            keep.name = "Playworks_Shader_Keep";
            keep.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(DtSetup.BaseMatPath);
            keep.transform.position = new Vector3(0f, -1000f, 0f);

            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.fieldOfView = 35f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Background;
            cam.transform.position = new Vector3(0f, 4.6f, -14f);
            cam.transform.LookAt(new Vector3(0f, 4.2f, 0f));

            var key = new GameObject("Key").AddComponent<Light>();
            key.type = LightType.Directional;
            key.shadows = LightShadows.Soft;
            key.intensity = 1.2f;
            key.transform.rotation = Quaternion.Euler(48f, -35f, 0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.33f, 0.5f);
            RenderSettings.fog = false;

            new GameObject("SpikeTube").AddComponent<SpikeTube>();
            System.IO.Directory.CreateDirectory("Assets/DragonTower/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[DragonTower] spike sahnesi: " + ScenePath);
        }
    }
}
```

- [ ] **Step 10: luna.json düzenleyici**

`tools/luna-config.js`:
```js
// luna.json'u Editor KAPALIYKEN günceller (Playworks penceresi açıkken dosyayı yeniden yazar).
//   node tools/luna-config.js
// - Tests klasörü Playworks derlemesinden çıkar (NUnit yok).
// - Assets/DragonTower/Resources altındaki bütün dosyalar includes'a girer (Playworks
//   yalnızca sahnede kullanılanları paketliyor; Resources.Load edilenler yoksa null).
// - Resources dokuları küçültülmez/quantize edilmez (normal map ve desen bozulmasın).
// - Gerçek zamanlı gölge açık; Runtime Analysis stripping kapalı (URP sınıfları ve yumuşak
//   gölge varyantı ilk build'lerde atılıyordu, Tower Pop playworks-spike.md deneme 13–14).
const fs = require('fs');
const path = require('path');

const ROOT = path.join(__dirname, '..', 'DragonTower');
const FILE = path.join(ROOT, 'luna.json');
const RES = 'Assets/DragonTower/Resources';

function walk(dir, out) {
  if (!fs.existsSync(dir)) return out;
  for (const name of fs.readdirSync(dir)) {
    const full = path.join(dir, name);
    if (fs.statSync(full).isDirectory()) walk(full, out);
    else if (!name.endsWith('.meta') && !name.endsWith('.txt')) out.push(path.relative(ROOT, full).split(path.sep).join('/'));
  }
  return out;
}

if (!fs.existsSync(FILE)) {
  console.error('luna.json yok: önce Editor\'ü açıp Playworks penceresini bir kez aç.');
  process.exit(1);
}
const json = JSON.parse(fs.readFileSync(FILE, 'utf8').replace(/^\uFEFF/, ''));
const unity = json.unity;

if (!unity.scripts.excludes.includes('**/DragonTower/Tests/')) unity.scripts.excludes.push('**/DragonTower/Tests/');

const resources = walk(path.join(ROOT, RES), []).sort();
unity.assets.includes = unity.assets.includes.filter(p => !p.startsWith(RES + '/')).concat(resources);

const overrides = json.assets.rules.texture.overrides;
for (const tex of resources.filter(p => /\.(png|jpg)$/i.test(p))) {
  const rule = { maxWidth: 1024, maxHeight: 1024, format: 'png32', compression: 'none', quality: 65, script: '', ext: '', name: tex };
  const i = overrides.findIndex(o => o.name === tex);
  if (i >= 0) overrides[i] = rule; else overrides.push(rule);
}

unity.enableRealtimeShadows = true;
unity.disableRuntimeAnalysisForCode = true;
unity.disableRuntimeAnalysisForShaders = true;

fs.writeFileSync(FILE, JSON.stringify(json, null, 4) + '\n');
console.log('luna.json güncellendi: ' + resources.length + ' Resources dosyası, Tests hariç, gölge açık, RA kapalı.');
```

- [ ] **Step 11: Sahneyi üret, editörde kontrol et**

```powershell
unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSpike.Create -logFile Logs/spike.log
Select-String -Path DragonTower/Logs/spike.log -Pattern "\[DragonTower\] spike"
```
Expected: exit 0, log'da `[DragonTower] spike sahnesi`.

Sonra (kullanıcı, GUI): `unity open DragonTower` → `Spike.unity` → Play. Expected: mor zemin üzerinde 7.5 turluk, 5 renk bantlı, yukarı kayan tüp; üstte `FPS … vert 6611 build … ms`. Tüp içi görünmüyor (dış yüz), bantlar sert kenarlı. Konsolda hata yok.

- [ ] **Step 12: Playworks export'u (kullanıcı, GUI) ve ölçüm**

1. Editör açıkken Unity Playworks penceresini bir kez aç (böylece `DragonTower/luna.json` oluşur). Editörü **kapat**.
2. `node tools/luna-config.js` → Expected: `luna.json güncellendi: 1 Resources dosyası, …` (Fredoka).
3. `unity open DragonTower` → Playworks penceresi → sahne `Spike` → build öncesi pencerede **Realtime Shadows açık**, Runtime Analysis → Code ve Shaders stripping **kapalı** olduğunu kontrol et (pencere bayrakları geri yazabiliyor) → **Develop** build → tarayıcıda aç.
4. Ölç: masaüstü Chrome FPS; Chrome DevTools → Performance → CPU **4× slowdown** ile FPS; aynı ağdaki orta seviye telefonda (Playworks önizleme bağlantısı/QR) FPS ve `build` ms. Konsol hatalarını not et. Editörü kapat.

- [ ] **Step 13: Sonuçları kaydet**

`docs/playworks-spike.md` — **gözlenen** değerlerle doldurarak yaz:
```markdown
# Playworks spike: her kare yeniden kurulan tüp — 2026-09-15

Sahne `Spike.unity`: 300 birim × 2 halka × 11 vertex = 6611 vertex, 5 submesh, her kare `Mesh.Clear` + `SetVertices/SetNormals/SetUVs/SetTriangles`.
Oyunda görünür gövde ≈ 143 birim (≈ 3150 vertex), 10 submesh; spike daha ağır.

| Ölçüm | Sonuç | Not |
|---|---|---|
| Build hatasız bitti | | hata kodu varsa |
| Tüp dış yüzüyle, 5 renk bantlı görünüyor (submesh malzemeleri doğru) | | |
| Bantlar akıcı kayıyor (her kare güncelleme export'ta çalışıyor) | | |
| Tarayıcı konsolu temiz | | ilk hata satırı |
| Masaüstü FPS / build ms | | |
| CPU 4× yavaşlatmada FPS / build ms | | |
| Telefon (model) FPS / build ms | | |
| Develop build boyutu | | KB |

## Karar
- Telefon FPS ≥ 50 ve build ≤ 4 ms → A yolu (her kare CPU tüp) onaylandı, Task 3'e geç.
- Değilse → DUR, kullanıcıya bildir. Yedek yol (sabit düz tüp mesh + helisi vertex shader'da bükme, renk için birim başına 1D doku) ayrı bir plan ister.
```
Herhangi bir satır olumsuzsa sonraki göreve geçmeden kullanıcıya bildir.

- [ ] **Step 14: Commit**

```powershell
git add tools docs DragonTower/Assets DragonTower/ProjectSettings DragonTower/luna.json
git commit -m "test: helis, tüp mesh ve Playworks spike'ı"
```

---

### Task 3: Gövde ve kuyruk besleyici

**Files:**
- Create: `Logic/Yarn.cs`, `Logic/Segment.cs`, `Logic/Wound.cs`, `Logic/Body.cs`, `Logic/BodyFeeder.cs`
- Test: `Tests/EditMode/BodyTests.cs`, `Tests/EditMode/BodyFeederTests.cs`

**Interfaces:**
- Consumes: `Helix.FacingOffset`, `Helix.WindowDegrees`, `Helix.IsOpen`, `Rng`
- Produces:
  - `DragonTower.Logic.Yarn.Colors` (`const int = 5`)
  - `Segment` (`readonly int Color`, `int Length`, ctor `(color, length)`)
  - `Wound` struct (`int J` — çıkarılmadan önce kafadan indeks, `float S`, `int Color`)
  - `Body(float head)`: `const float HiddenTail = -20f`; `float H { get; }`, `int TotalUnits { get; }`, `int SegmentCount()`, `Segment SegmentAt(int)`, `int LastColor()` (boşsa −1), `float TailS()`, `void Append(int color, int length)` (son bölümle aynı renkse birleşir), `void Advance(float units)`, `int ColorAt(int j)` (dışarıda −1), `void CountVisible(int[] perColor)` (s ≥ 0), `void CountOpen(int[] perColor)`, `bool WindOne(int color, out Wound wound)`
  - `BodyFeeder(uint seed)`: `const int MinLength = 6`, `const int MaxLength = 20`, `void Fill(Body body)` (kuyruk `TailS() ≤ HiddenTail` olana dek, komşu rengi farklı bölüm ekler)

- [ ] **Step 1: Başarısız gövde testlerini yaz**

`Tests/EditMode/BodyTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class BodyTests
    {
        // H = 100: kırmızı j0–4 (s 100–96), turuncu j5–14 (s 95–86), turkuaz j15+ (s ≤ 85).
        static Body ThreeBands()
        {
            var body = new Body(100f);
            body.Append(0, 5);
            body.Append(1, 10);
            body.Append(2, 100);
            return body;
        }

        [Test]
        public void AppendMergesSameColorAndTracksUnits()
        {
            var body = new Body(100f);
            body.Append(0, 5);
            body.Append(0, 3);
            body.Append(1, 4);
            Assert.AreEqual(2, body.SegmentCount());
            Assert.AreEqual(8, body.SegmentAt(0).Length);
            Assert.AreEqual(12, body.TotalUnits);
            Assert.AreEqual(89f, body.TailS(), 1e-4f);
            Assert.AreEqual(0, body.ColorAt(7));
            Assert.AreEqual(1, body.ColorAt(8));
            Assert.AreEqual(-1, body.ColorAt(12));
            Assert.AreEqual(1, body.LastColor());
            Assert.AreEqual(-1, new Body(0f).LastColor());
        }

        [Test]
        public void WindOnePicksUnitClosestToCamera()
        {
            var body = ThreeBands();
            Wound w;
            Assert.IsTrue(body.WindOne(2, out w));
            // Açık turkuaz birimler s 85–75 ve s 45–35 ve s 5–0; s = 80 ile s = 40 ve s = 0 aynı açıda, s'si büyük olan kazanır.
            Assert.AreEqual(20, w.J);
            Assert.AreEqual(80f, w.S, 1e-4f);
            Assert.AreEqual(2, w.Color);
            Assert.AreEqual(99f, body.H, 1e-4f);
        }

        [Test]
        public void HeadSideSlidesBackTailSideStays()
        {
            var body = ThreeBands();
            Wound w;
            body.WindOne(2, out w);
            // Kafa tarafındaki j = 4 birimi: s 96 → 95.
            Assert.AreEqual(0, body.ColorAt(4));
            Assert.AreEqual(95f, body.H - 4, 1e-4f);
            // Kuyruk tarafında eski j = 21 (s 79) şimdi j = 20 ve hâlâ s 79.
            Assert.AreEqual(2, body.ColorAt(20));
            Assert.AreEqual(79f, body.H - 20, 1e-4f);
            Assert.AreEqual(114, body.TotalUnits);
            Assert.AreEqual(99, body.SegmentAt(2).Length);
        }

        [Test]
        public void TieGoesToHigherS()
        {
            var body = new Body(80.5f);
            body.Append(0, 50);
            Wound w;
            Assert.IsTrue(body.WindOne(0, out w)); // s 80.5 ve 79.5 ikisi de 4.5°
            Assert.AreEqual(0, w.J);
            Assert.AreEqual(80.5f, w.S, 1e-4f);
        }

        [Test]
        public void EmptiedSegmentIsRemovedAndNeighboursJoin()
        {
            var body = new Body(82f);
            body.Append(0, 2);
            body.Append(1, 1); // j2, s 80
            body.Append(0, 2);
            body.Append(3, 100);
            Wound w;
            Assert.IsTrue(body.WindOne(1, out w));
            Assert.AreEqual(2, body.SegmentCount());
            Assert.AreEqual(0, body.SegmentAt(0).Color);
            Assert.AreEqual(4, body.SegmentAt(0).Length);
            Assert.AreEqual(104, body.TotalUnits);
            Assert.AreEqual(81f, body.H, 1e-4f);
        }

        [Test]
        public void NoOpenUnitReturnsFalseAndChangesNothing()
        {
            var body = new Body(82f);
            body.Append(0, 200);
            Wound w;
            Assert.IsFalse(body.WindOne(1, out w));
            Assert.AreEqual(82f, body.H, 1e-4f);
            Assert.AreEqual(200, body.TotalUnits);

            var back = new Body(100f);
            back.Append(3, 15); // s 100–86: arka yüz (126°–180°)
            back.Append(0, 300);
            Assert.IsFalse(back.WindOne(3, out w));
        }

        [Test]
        public void UnitsBelowZeroAreNeverWound()
        {
            var body = new Body(3f);
            body.Append(1, 50);
            int wound = 0;
            Wound w;
            while (body.WindOne(1, out w))
            {
                Assert.GreaterOrEqual(w.S, 0f);
                wound++;
            }
            Assert.AreEqual(4, wound); // s 3, 2, 1, 0
            Assert.AreEqual(-1f, body.H, 1e-4f);
        }

        [Test]
        public void CountsOpenAndVisibleUnitsPerColor()
        {
            var body = new Body(80f);
            body.Append(0, 6);   // s 80–75
            body.Append(1, 10);  // s 74–65
            body.Append(2, 100); // s 64 ve altı
            var open = new int[Yarn.Colors];
            body.CountOpen(open);
            Assert.AreEqual(6, open[0]);
            Assert.AreEqual(0, open[1]);   // s 74 = 54°
            Assert.AreEqual(17, open[2]);  // s 45–35 (11) + s 5–0 (6)
            var visible = new int[Yarn.Colors];
            body.CountVisible(visible);
            Assert.AreEqual(6, visible[0]);
            Assert.AreEqual(10, visible[1]);
            Assert.AreEqual(65, visible[2]);
        }

        [Test]
        public void AdvanceMovesHead()
        {
            var body = new Body(10f);
            body.Advance(2.5f);
            Assert.AreEqual(12.5f, body.H, 1e-4f);
        }
    }
}
```

- [ ] **Step 2: Başarısız besleyici testlerini yaz**

`Tests/EditMode/BodyFeederTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class BodyFeederTests
    {
        static void AssertWellFormed(Body body)
        {
            Assert.LessOrEqual(body.TailS(), Body.HiddenTail);
            for (int i = 0; i < body.SegmentCount(); i++)
            {
                var seg = body.SegmentAt(i);
                Assert.That(seg.Color, Is.InRange(0, Yarn.Colors - 1));
                if (i > 0) Assert.AreNotEqual(body.SegmentAt(i - 1).Color, seg.Color, "komşu bölümler aynı renk");
            }
        }

        [Test]
        public void FillsTailBelowHiddenLimitWithSegmentsInRange()
        {
            var body = new Body(140f);
            new BodyFeeder(7u).Fill(body);
            AssertWellFormed(body);
            for (int i = 0; i < body.SegmentCount(); i++)
                Assert.That(body.SegmentAt(i).Length, Is.InRange(BodyFeeder.MinLength, BodyFeeder.MaxLength));
        }

        [Test]
        public void KeepsTailHiddenWhileClimbing()
        {
            var body = new Body(140f);
            var feeder = new BodyFeeder(11u);
            feeder.Fill(body);
            for (int i = 0; i < 300; i++)
            {
                body.Advance(1.7f);
                feeder.Fill(body);
                AssertWellFormed(body);
            }
        }

        [Test]
        public void SameSeedBuildsSameBody()
        {
            var a = new Body(140f);
            var b = new Body(140f);
            new BodyFeeder(42u).Fill(a);
            new BodyFeeder(42u).Fill(b);
            Assert.AreEqual(a.SegmentCount(), b.SegmentCount());
            for (int i = 0; i < a.SegmentCount(); i++)
            {
                Assert.AreEqual(a.SegmentAt(i).Color, b.SegmentAt(i).Color);
                Assert.AreEqual(a.SegmentAt(i).Length, b.SegmentAt(i).Length);
            }
        }
    }
}
```

- [ ] **Step 3: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`Body`, `Yarn`, `Wound`, `BodyFeeder` yok).

- [ ] **Step 4: Veri tipleri**

`Logic/Yarn.cs`:
```csharp
namespace DragonTower.Logic
{
    public static class Yarn
    {
        public const int Colors = 5;
    }
}
```

`Logic/Segment.cs`:
```csharp
namespace DragonTower.Logic
{
    /// Gövdenin tek renkli bölümü.
    public sealed class Segment
    {
        public readonly int Color;
        public int Length;

        public Segment(int color, int length)
        {
            Color = color;
            Length = length;
        }
    }
}
```

`Logic/Wound.cs`:
```csharp
namespace DragonTower.Logic
{
    /// Sarılıp gövdeden çıkan birim. J: çıkarılmadan önceki kafadan indeksi; S: o anki konumu.
    public struct Wound
    {
        public int J;
        public float S;
        public int Color;
    }
}
```

- [ ] **Step 5: Body**

`Logic/Body.cs`:
```csharp
using System.Collections.Generic;

namespace DragonTower.Logic
{
    /// Ejderha gövdesi: kafadan kuyruğa bölümler. Kafadan j. birimin konumu s = H − j.
    public sealed class Body
    {
        /// Kuyruk ucu her zaman bu konumun altında kalır (BodyFeeder).
        public const float HiddenTail = -20f;
        /// Açı eşitliği toleransı (derece): eşitlikte s'si büyük olan birim seçilir.
        const float TieDegrees = 1e-3f;

        readonly List<Segment> segments = new List<Segment>(32);

        public float H { get; private set; }
        public int TotalUnits { get; private set; }

        public Body(float head) { H = head; }

        public int SegmentCount() { return segments.Count; }
        public Segment SegmentAt(int index) { return segments[index]; }
        public int LastColor() { return segments.Count == 0 ? -1 : segments[segments.Count - 1].Color; }
        public float TailS() { return H - (TotalUnits - 1); }

        public void Append(int color, int length)
        {
            if (length <= 0) return;
            if (segments.Count > 0 && segments[segments.Count - 1].Color == color)
                segments[segments.Count - 1].Length += length;
            else
                segments.Add(new Segment(color, length));
            TotalUnits += length;
        }

        public void Advance(float units) { H += units; }

        public int ColorAt(int j)
        {
            if (j < 0) return -1;
            for (int k = 0; k < segments.Count; k++)
            {
                if (j < segments[k].Length) return segments[k].Color;
                j -= segments[k].Length;
            }
            return -1;
        }

        public void CountVisible(int[] perColor) { Count(perColor, false); }
        public void CountOpen(int[] perColor) { Count(perColor, true); }

        void Count(int[] perColor, bool openOnly)
        {
            for (int c = 0; c < perColor.Length; c++) perColor[c] = 0;
            int j = 0;
            for (int k = 0; k < segments.Count; k++)
            {
                var seg = segments[k];
                for (int u = 0; u < seg.Length; u++, j++)
                {
                    float s = H - j;
                    if (s < 0f) return;
                    if (openOnly && !Helix.IsOpen(s)) continue;
                    perColor[seg.Color]++;
                }
            }
        }

        /// O renkteki açık birimlerden kamera yönüne en yakın olanı siler; kafa tarafı 1 birim geri kayar.
        public bool WindOne(int color, out Wound wound)
        {
            wound = new Wound();
            int bestJ = -1, bestSeg = -1;
            float bestOffset = float.MaxValue;
            int j = 0;
            bool below = false;
            for (int k = 0; k < segments.Count && !below; k++)
            {
                var seg = segments[k];
                for (int u = 0; u < seg.Length; u++, j++)
                {
                    float s = H - j;
                    if (s < 0f) { below = true; break; }
                    if (seg.Color != color) continue;
                    float offset = Helix.FacingOffset(s);
                    if (offset > Helix.WindowDegrees) continue;
                    // j artarken s azalır: eşitlikte ilk bulunan (s'si büyük) kalır.
                    if (offset < bestOffset - TieDegrees)
                    {
                        bestOffset = offset;
                        bestJ = j;
                        bestSeg = k;
                    }
                }
            }
            if (bestJ < 0) return false;

            wound.J = bestJ;
            wound.S = H - bestJ;
            wound.Color = color;
            RemoveUnit(bestSeg);
            H -= 1f;
            return true;
        }

        void RemoveUnit(int k)
        {
            segments[k].Length--;
            TotalUnits--;
            if (segments[k].Length > 0) return;
            segments.RemoveAt(k);
            // Boşalan bölümün iki komşusu aynı renkse tek bölüm olur.
            if (k > 0 && k < segments.Count && segments[k - 1].Color == segments[k].Color)
            {
                segments[k - 1].Length += segments[k].Length;
                segments.RemoveAt(k);
            }
        }
    }
}
```

- [ ] **Step 6: BodyFeeder**

`Logic/BodyFeeder.cs`:
```csharp
namespace DragonTower.Logic
{
    /// Kuyruğu kadraj dışında sonsuz besler.
    public sealed class BodyFeeder
    {
        public const int MinLength = 6;
        public const int MaxLength = 20;

        readonly Rng rng;

        public BodyFeeder(uint seed) { rng = new Rng(seed); }

        public void Fill(Body body)
        {
            while (body.TotalUnits == 0 || body.TailS() > Body.HiddenTail)
            {
                int last = body.LastColor();
                int color;
                if (last < 0)
                {
                    color = rng.Range(Yarn.Colors);
                }
                else
                {
                    color = rng.Range(Yarn.Colors - 1);
                    if (color >= last) color++;
                }
                body.Append(color, MinLength + rng.Range(MaxLength - MinLength + 1));
            }
        }
    }
}
```

- [ ] **Step 7: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0.

- [ ] **Step 8: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: ejderha gövdesi, kameraya en yakın birimi sarma ve kuyruk besleyici"
```

---

### Task 4: Makara ve slotlar

**Files:**
- Create: `Logic/Spool.cs`, `Logic/GameEvent.cs`, `Logic/Slots.cs`
- Test: `Tests/EditMode/SlotsTests.cs`

**Interfaces:**
- Consumes: `Body.WindOne`, `Wound`
- Produces:
  - `Spool(int color, int capacity)`: `readonly int Color`, `readonly int Capacity`, `int Left`
  - `enum GameEventType { SpoolPlaced, TapRejected, Wound, SpoolDone }`
  - `GameEvent` struct: `GameEventType Type`, `int Slot`, `int Column`, `int Color`, `Wound Unit`; fabrikalar `GameEvent.Placed(int column, int slot, int color)`, `GameEvent.Rejected(int column)`, `GameEvent.WoundUnit(int slot, Wound unit)`, `GameEvent.Done(int slot, int color)`
  - `Slots`: `const int Count = 4`, `const float WindRate = 10f`, `const float JamSeconds = 3f`; `float JamTimer { get; }`, `Spool At(int slot)`, `int FreeSlot()` (en soldaki boş, yoksa −1), `int Place(Spool)` (slot ya da −1), `bool Jammed()`, `void Tick(float dt, Body body, List<GameEvent> events)`

- [ ] **Step 1: Başarısız slot testlerini yaz**

`Tests/EditMode/SlotsTests.cs`:
```csharp
using System.Collections.Generic;
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class SlotsTests
    {
        // H = 85: kırmızı j0–29 (s 85–56), sonra mavi. Açık kırmızı s 85–75.
        static Body RedFront()
        {
            var body = new Body(85f);
            body.Append(0, 30);
            body.Append(3, 200);
            return body;
        }

        [Test]
        public void PlaceFillsLeftmostFreeSlotAndRejectsWhenFull()
        {
            var slots = new Slots();
            for (int i = 0; i < Slots.Count; i++) Assert.AreEqual(i, slots.Place(new Spool(0, 8)));
            Assert.AreEqual(-1, slots.FreeSlot());
            Assert.AreEqual(-1, slots.Place(new Spool(1, 8)));
        }

        [Test]
        public void WindsTenUnitsPerSecond()
        {
            var body = RedFront();
            var slots = new Slots();
            var spool = new Spool(0, 12);
            slots.Place(spool);
            var events = new List<GameEvent>();
            slots.Tick(0.5f, body, events);
            Assert.AreEqual(7, spool.Left);
            Assert.AreEqual(80f, body.H, 1e-4f);
            Assert.AreEqual(5, events.Count);
            foreach (var e in events)
            {
                Assert.AreEqual(GameEventType.Wound, e.Type);
                Assert.AreEqual(0, e.Slot);
                Assert.AreEqual(0, e.Unit.Color);
            }
        }

        [Test]
        public void FullSpoolLeavesAndFreesSlot()
        {
            var body = RedFront();
            var slots = new Slots();
            slots.Place(new Spool(0, 3));
            var events = new List<GameEvent>();
            slots.Tick(1f, body, events);
            Assert.AreEqual(4, events.Count);
            Assert.AreEqual(GameEventType.SpoolDone, events[3].Type);
            Assert.AreEqual(0, events[3].Slot);
            Assert.IsNull(slots.At(0));
            Assert.AreEqual(0, slots.FreeSlot());
        }

        [Test]
        public void LeftSlotWindsFirstWhenCompeting()
        {
            var body = new Body(80f);
            body.Append(0, 1); // tek açık kırmızı birim s 80
            body.Append(3, 300);
            var slots = new Slots();
            var left = new Spool(0, 5);
            var right = new Spool(0, 5);
            slots.Place(left);
            slots.Place(right);
            var events = new List<GameEvent>();
            slots.Tick(0.15f, body, events);
            Assert.AreEqual(1, events.Count);
            Assert.AreEqual(0, events[0].Slot);
            Assert.AreEqual(4, left.Left);
            Assert.AreEqual(5, right.Left);
        }

        [Test]
        public void SpoolWaitsWhenNoOpenUnit()
        {
            var body = RedFront();
            var slots = new Slots();
            var green = new Spool(4, 10); // RedFront'ta yeşil yok (mavi s 45–35'te açık)
            slots.Place(green);
            var events = new List<GameEvent>();
            for (int i = 0; i < 10; i++) slots.Tick(0.15f, body, events);
            Assert.AreEqual(0, events.Count);
            Assert.AreEqual(10, green.Left);
            Assert.AreEqual(0f, slots.JamTimer, 1e-4f); // boş slot var: tıkanma sayılmaz
        }

        [Test]
        public void FourWaitingSpoolsJamAfterThreeSeconds()
        {
            var body = RedFront();
            var slots = new Slots();
            for (int i = 0; i < Slots.Count; i++) slots.Place(new Spool(4, 10));
            var events = new List<GameEvent>();
            for (int i = 0; i < 5; i++) slots.Tick(0.5f, body, events);
            Assert.IsFalse(slots.Jammed());
            slots.Tick(0.5f, body, events);
            Assert.IsTrue(slots.Jammed());
        }

        [Test]
        public void WindingKeepsJamTimerAtZero()
        {
            var body = RedFront();
            var slots = new Slots();
            for (int i = 0; i < 3; i++) slots.Place(new Spool(4, 10));
            slots.Place(new Spool(0, 24));
            var events = new List<GameEvent>();
            for (int i = 0; i < 10; i++)
            {
                slots.Tick(0.3f, body, events);
                Assert.AreEqual(0f, slots.JamTimer, 1e-4f);
            }
        }
    }
}
```

- [ ] **Step 2: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`Slots`, `Spool`, `GameEvent` yok).

- [ ] **Step 3: Spool ve GameEvent**

`Logic/Spool.cs`:
```csharp
namespace DragonTower.Logic
{
    /// İplik makarası. Left: üstündeki sayı (kalan kapasite).
    public sealed class Spool
    {
        public readonly int Color;
        public readonly int Capacity;
        public int Left;

        public Spool(int color, int capacity)
        {
            Color = color;
            Capacity = capacity;
            Left = capacity;
        }
    }
}
```

`Logic/GameEvent.cs`:
```csharp
namespace DragonTower.Logic
{
    public enum GameEventType { SpoolPlaced, TapRejected, Wound, SpoolDone }

    /// Session'ın ürettiği olay; görünüm bunları sırayla oynatır.
    public struct GameEvent
    {
        public GameEventType Type;
        public int Slot;
        public int Column;
        public int Color;
        public Wound Unit;

        public static GameEvent Placed(int column, int slot, int color)
        {
            return new GameEvent { Type = GameEventType.SpoolPlaced, Column = column, Slot = slot, Color = color };
        }

        public static GameEvent Rejected(int column)
        {
            return new GameEvent { Type = GameEventType.TapRejected, Column = column, Slot = -1, Color = -1 };
        }

        public static GameEvent WoundUnit(int slot, Wound unit)
        {
            return new GameEvent { Type = GameEventType.Wound, Slot = slot, Column = -1, Color = unit.Color, Unit = unit };
        }

        public static GameEvent Done(int slot, int color)
        {
            return new GameEvent { Type = GameEventType.SpoolDone, Slot = slot, Column = -1, Color = color };
        }
    }
}
```

- [ ] **Step 4: Slots**

`Logic/Slots.cs`:
```csharp
using System.Collections.Generic;

namespace DragonTower.Logic
{
    /// Slot barı. Her makaranın sarım bütçesi ayrıdır; açık birim yoksa makara bekler ve bütçesi sıfırlanır.
    /// Aynı tick'te önce soldaki slot sarar.
    public sealed class Slots
    {
        public const int Count = 4;
        public const float WindRate = 10f;
        public const float JamSeconds = 3f;

        readonly Spool[] spools = new Spool[Count];
        readonly float[] budget = new float[Count];

        public float JamTimer { get; private set; }

        public Spool At(int slot) { return spools[slot]; }

        public int FreeSlot()
        {
            for (int i = 0; i < Count; i++) if (spools[i] == null) return i;
            return -1;
        }

        public int Place(Spool spool)
        {
            int slot = FreeSlot();
            if (slot < 0) return -1;
            spools[slot] = spool;
            budget[slot] = 0f;
            return slot;
        }

        public bool Jammed() { return JamTimer >= JamSeconds; }

        public void Tick(float dt, Body body, List<GameEvent> events)
        {
            bool wound = false, free = false;
            for (int i = 0; i < Count; i++)
            {
                var spool = spools[i];
                if (spool == null) { free = true; continue; }
                budget[i] += WindRate * dt;
                while (budget[i] >= 1f)
                {
                    Wound unit;
                    if (!body.WindOne(spool.Color, out unit)) { budget[i] = 0f; break; }
                    budget[i] -= 1f;
                    spool.Left--;
                    wound = true;
                    events.Add(GameEvent.WoundUnit(i, unit));
                    if (spool.Left > 0) continue;
                    events.Add(GameEvent.Done(i, spool.Color));
                    spools[i] = null;
                    budget[i] = 0f;
                    break;
                }
            }
            // Sarım 10 birim/sn: çalışan bir makara en geç 0.1 sn'de sayacı sıfırlar.
            JamTimer = wound || free ? 0f : JamTimer + dt;
        }
    }
}
```

- [ ] **Step 5: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0.

- [ ] **Step 6: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: makara, slot barı, sarım bütçesi ve tıkanma sayacı"
```

---

### Task 5: Tabla ve makara besleyici

**Files:**
- Create: `Logic/Tray.cs`, `Logic/SpoolFeeder.cs`
- Test: `Tests/EditMode/TrayTests.cs`, `Tests/EditMode/SpoolFeederTests.cs`

**Interfaces:**
- Consumes: `Body.CountVisible`, `Slots.At`, `Slots.Count`, `Spool`, `Rng`, `Yarn.Colors`, `BodyFeeder` (yalnızca testte)
- Produces:
  - `Tray`: `const int Columns = 3`, `const int Depth = 4`, `const int FirstHiddenRow = 2`; `int QueueLength(int column)`, `Spool At(int column, int row)` (yoksa null), `Spool Front(int column)`, `void Push(int column, Spool)`, `Spool Pop(int column)` (boşsa null), `void Replace(int column, int row, Spool)`
  - `SpoolFeeder(uint seed)`: `const int MinCapacity = 8`, `const int MaxCapacity = 24`; `void Fill(Tray tray, Slots slots, Body body)`, `Spool Next(Tray tray, Slots slots, Body body)`

- [ ] **Step 1: Başarısız tabla testlerini yaz**

`Tests/EditMode/TrayTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class TrayTests
    {
        [Test]
        public void QueueIsFirstInFirstOutPerColumn()
        {
            var tray = new Tray();
            var a = new Spool(0, 8);
            var b = new Spool(1, 9);
            tray.Push(2, a);
            tray.Push(2, b);
            Assert.AreEqual(2, tray.QueueLength(2));
            Assert.AreEqual(0, tray.QueueLength(0));
            Assert.AreSame(a, tray.Front(2));
            Assert.AreSame(b, tray.At(2, 1));
            Assert.IsNull(tray.At(2, 2));
            Assert.AreSame(a, tray.Pop(2));
            Assert.AreSame(b, tray.Front(2));
            Assert.IsNull(tray.Pop(0));
        }

        [Test]
        public void ReplaceSwapsSpoolInPlace()
        {
            var tray = new Tray();
            for (int i = 0; i < Tray.Depth; i++) tray.Push(1, new Spool(i % Yarn.Colors, 8));
            var c = new Spool(4, 20);
            tray.Replace(1, 3, c);
            Assert.AreSame(c, tray.At(1, 3));
            Assert.AreEqual(Tray.Depth, tray.QueueLength(1));
        }
    }
}
```

- [ ] **Step 2: Başarısız besleyici testlerini yaz**

`Tests/EditMode/SpoolFeederTests.cs`:
```csharp
using System.Collections.Generic;
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class SpoolFeederTests
    {
        static int[] Supply(Tray tray, Slots slots)
        {
            var supply = new int[Yarn.Colors];
            for (int i = 0; i < Slots.Count; i++) if (slots.At(i) != null) supply[slots.At(i).Color] += slots.At(i).Left;
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < tray.QueueLength(col); row++) supply[tray.At(col, row).Color] += tray.At(col, row).Left;
            return supply;
        }

        [Test]
        public void NextPicksLargestDeficitWithClampedCapacity()
        {
            var body = new Body(20f);
            body.Append(0, 30); // görünür kırmızı s 20–0 = 21 birim
            var spool = new SpoolFeeder(1u).Next(new Tray(), new Slots(), body);
            Assert.AreEqual(0, spool.Color);
            Assert.AreEqual(21, spool.Capacity);
            Assert.AreEqual(21, spool.Left);
        }

        [Test]
        public void NextCapsCapacityAtMax()
        {
            var body = new Body(60f);
            body.Append(2, 100);
            var spool = new SpoolFeeder(1u).Next(new Tray(), new Slots(), body);
            Assert.AreEqual(2, spool.Color);
            Assert.AreEqual(SpoolFeeder.MaxCapacity, spool.Capacity);
        }

        [Test]
        public void NextUsesMinCapacityWhenDemandIsCovered()
        {
            var body = new Body(20f);
            body.Append(0, 30);
            var slots = new Slots();
            slots.Place(new Spool(0, 24));
            var spool = new SpoolFeeder(3u).Next(new Tray(), slots, body);
            Assert.AreNotEqual(0, spool.Color);
            Assert.AreEqual(SpoolFeeder.MinCapacity, spool.Capacity);
        }

        [Test]
        public void FillTopsUpEveryQueue()
        {
            var body = new Body(140f);
            new BodyFeeder(9u).Fill(body);
            var tray = new Tray();
            new SpoolFeeder(9u).Fill(tray, new Slots(), body);
            for (int col = 0; col < Tray.Columns; col++) Assert.AreEqual(Tray.Depth, tray.QueueLength(col));
        }

        [Test]
        public void StarvedColorReplacesHiddenSpool()
        {
            var body = new Body(20f);
            body.Append(0, 10); // kırmızı s 20–11
            body.Append(1, 40); // turuncu s 10–0
            var tray = new Tray();
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < Tray.Depth; row++) tray.Push(col, new Spool(1, 10));
            new SpoolFeeder(2u).Fill(tray, new Slots(), body);

            int reds = 0;
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < Tray.Depth; row++)
                {
                    var s = tray.At(col, row);
                    if (s.Color != 0) continue;
                    reds++;
                    Assert.GreaterOrEqual(row, Tray.FirstHiddenRow, "görünür makara değiştirildi");
                    Assert.AreEqual(10, s.Capacity);
                }
            Assert.AreEqual(1, reds);
        }

        [Test]
        public void EveryDemandedColorKeepsSupplyOverTenThousandSteps()
        {
            var rng = new Rng(99u);
            var body = new Body(140f);
            var bodyFeeder = new BodyFeeder(3u);
            var tray = new Tray();
            var slots = new Slots();
            var feeder = new SpoolFeeder(5u);
            var events = new List<GameEvent>();
            var demand = new int[Yarn.Colors];
            bodyFeeder.Fill(body);
            feeder.Fill(tray, slots, body);

            for (int step = 0; step < 10000; step++)
            {
                int action = rng.Range(3);
                if (action == 0)
                {
                    body.Advance(rng.Range(4));
                    if (body.H > 190f) body.Advance(-60f);
                }
                else if (action == 1)
                {
                    if (slots.FreeSlot() >= 0) slots.Place(tray.Pop(rng.Range(Tray.Columns)));
                }
                else
                {
                    events.Clear();
                    slots.Tick(0.2f, body, events);
                    if (body.H < 60f) body.Advance(60f);
                }
                bodyFeeder.Fill(body);
                feeder.Fill(tray, slots, body);

                for (int col = 0; col < Tray.Columns; col++) Assert.AreEqual(Tray.Depth, tray.QueueLength(col));
                body.CountVisible(demand);
                var supply = Supply(tray, slots);
                for (int c = 0; c < Yarn.Colors; c++)
                    if (demand[c] > 0) Assert.Greater(supply[c], 0, "adım " + step + " renk " + c);
            }
        }
    }
}
```

- [ ] **Step 3: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`Tray`, `SpoolFeeder` yok).

- [ ] **Step 4: Tray**

`Logic/Tray.cs`:
```csharp
using System.Collections.Generic;

namespace DragonTower.Logic
{
    /// 3 sütun kuyruğu. Sıra 0 dokunulabilir, sıra 1 görünür, sıra 2–3 tablanın içinde gizli.
    public sealed class Tray
    {
        public const int Columns = 3;
        public const int Depth = 4;
        public const int FirstHiddenRow = 2;

        readonly List<Spool>[] queues;

        public Tray()
        {
            queues = new List<Spool>[Columns];
            for (int c = 0; c < Columns; c++) queues[c] = new List<Spool>(Depth + 1);
        }

        public int QueueLength(int column) { return queues[column].Count; }

        public Spool At(int column, int row)
        {
            var q = queues[column];
            return row >= 0 && row < q.Count ? q[row] : null;
        }

        public Spool Front(int column) { return At(column, 0); }

        public void Push(int column, Spool spool) { queues[column].Add(spool); }

        public Spool Pop(int column)
        {
            var q = queues[column];
            if (q.Count == 0) return null;
            var spool = q[0];
            q.RemoveAt(0);
            return spool;
        }

        public void Replace(int column, int row, Spool spool) { queues[column][row] = spool; }
    }
}
```

- [ ] **Step 5: SpoolFeeder**

`Logic/SpoolFeeder.cs`:
```csharp
namespace DragonTower.Logic
{
    /// Talep (gövdede s ≥ 0 birimler) ile arzı (slot + tabla kalan kapasiteleri) dengeler.
    /// Garanti: Fill sonrası talebi olan her rengin arzı > 0.
    public sealed class SpoolFeeder
    {
        public const int MinCapacity = 8;
        public const int MaxCapacity = 24;

        readonly Rng rng;
        readonly int[] demand = new int[Yarn.Colors];
        readonly int[] supply = new int[Yarn.Colors];

        public SpoolFeeder(uint seed) { rng = new Rng(seed); }

        public void Fill(Tray tray, Slots slots, Body body)
        {
            for (int col = 0; col < Tray.Columns; col++)
                while (tray.QueueLength(col) < Tray.Depth)
                    tray.Push(col, Next(tray, slots, body));
            EnsureEveryColor(tray, slots, body);
        }

        public Spool Next(Tray tray, Slots slots, Body body)
        {
            Measure(tray, slots, body);
            int start = rng.Range(Yarn.Colors);
            int best = start, bestGap = int.MinValue;
            for (int i = 0; i < Yarn.Colors; i++)
            {
                int c = (start + i) % Yarn.Colors;
                int gap = demand[c] - supply[c];
                if (gap > bestGap) { bestGap = gap; best = c; }
            }
            return new Spool(best, ClampCapacity(bestGap));
        }

        /// Arzsız kalan renk için gizli sıradaki bir makarayı değiştirir. Gizli 6 makara arzsız renk
        /// dışındaki en fazla 4 renge dağıldığından, değişince arzsız kalmayacak bir aday hep vardır.
        void EnsureEveryColor(Tray tray, Slots slots, Body body)
        {
            for (int c = 0; c < Yarn.Colors; c++)
            {
                Measure(tray, slots, body);
                if (demand[c] == 0 || supply[c] > 0) continue;

                int bestCol = -1, bestRow = -1, bestSurplus = int.MinValue;
                for (int col = 0; col < Tray.Columns; col++)
                    for (int row = Tray.FirstHiddenRow; row < tray.QueueLength(col); row++)
                    {
                        var s = tray.At(col, row);
                        if (demand[s.Color] > 0 && supply[s.Color] - s.Left <= 0) continue;
                        int surplus = supply[s.Color] - demand[s.Color];
                        if (surplus > bestSurplus) { bestSurplus = surplus; bestCol = col; bestRow = row; }
                    }
                if (bestCol >= 0) tray.Replace(bestCol, bestRow, new Spool(c, ClampCapacity(demand[c])));
            }
        }

        void Measure(Tray tray, Slots slots, Body body)
        {
            body.CountVisible(demand);
            for (int c = 0; c < Yarn.Colors; c++) supply[c] = 0;
            for (int i = 0; i < Slots.Count; i++)
            {
                var s = slots.At(i);
                if (s != null) supply[s.Color] += s.Left;
            }
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < tray.QueueLength(col); row++)
                {
                    var s = tray.At(col, row);
                    supply[s.Color] += s.Left;
                }
        }

        static int ClampCapacity(int gap)
        {
            return gap < MinCapacity ? MinCapacity : (gap > MaxCapacity ? MaxCapacity : gap);
        }
    }
}
```

- [ ] **Step 6: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0.

- [ ] **Step 7: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: tabla kuyrukları ve talep-arz dengeli makara besleyici"
```

---

### Task 6: Tırmanma, başlangıç düzeni ve oturum

**Files:**
- Create: `Logic/ClimbConfig.cs`, `Logic/Climb.cs`, `Logic/TutorialSetup.cs`, `Logic/Session.cs`
- Test: `Tests/EditMode/ClimbTests.cs`, `Tests/EditMode/TutorialSetupTests.cs`, `Tests/EditMode/SessionTests.cs`

**Interfaces:**
- Consumes: `Body`, `BodyFeeder`, `Tray`, `Slots`, `Spool`, `SpoolFeeder`, `GameEvent`, `Helix.TopS`, `Helix.StartGap`, `Yarn.Colors`
- Produces:
  - `ClimbConfig` (public alanlar): `StartSpeed = 2f`, `EndSpeed = 4f`, `RampSeconds = 45f`, `MinScale = 0.6f`, `MaxScale = 1.4f`, `TargetSeconds = 40f`, `TargetGap = 5f`, `AdaptRate = 0.8f`
  - `Climb(ClimbConfig)`: `bool Paused` (alan), `float Elapsed { get; }`, `float Scale { get; }`, `float BaseSpeed()`, `float Speed()`, `float TargetHead()`, `void Tick(float dt, Body body)`, `float Danger(Body body)` (0–1), `bool Lost(Body body)` (`H ≥ TopS`)
  - `TutorialSetup`: `const int HintColumn = 1`, `static void Build(Body body, Tray tray)` (boş gövde ve tablaya elle kurulmuş düzen; `H` 140 olmalı)
  - `Session(uint seed, bool tutorialLayout)`: `readonly Body Body`, `Tray Tray`, `Slots Slots`, `Climb Climb` (başta `Paused = true`), `List<GameEvent> Events`; `int Tap(int column)` (slot ya da −1), `void Tick(float dt)`, `bool ReachedTop()`, `bool Jammed()`, `bool Lost()`, `float Danger()`, `int HintColumn()` (boş slot yoksa ya da açık birimi olan ön makara yoksa −1)

- [ ] **Step 1: Başarısız tırmanma testlerini yaz**

`Tests/EditMode/ClimbTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class ClimbTests
    {
        static ClimbConfig NoAdapt() { return new ClimbConfig { AdaptRate = 0f }; }

        [Test]
        public void SpeedRampsFromTwoToFourOverFortyFiveSeconds()
        {
            var climb = new Climb(NoAdapt());
            var body = new Body(0f);
            Assert.AreEqual(2f, climb.Speed(), 1e-4f);
            climb.Tick(22.5f, body);
            Assert.AreEqual(3f, climb.Speed(), 1e-4f);
            climb.Tick(30f, body);
            Assert.AreEqual(4f, climb.Speed(), 1e-4f);
        }

        [Test]
        public void TickAdvancesBodyBySpeedTimesDt()
        {
            var climb = new Climb(NoAdapt());
            var body = new Body(140f);
            climb.Tick(0.5f, body);
            Assert.AreEqual(140f + climb.Speed() * 0.5f, body.H, 1e-3f);
        }

        [Test]
        public void PausedClimbDoesNothing()
        {
            var climb = new Climb(new ClimbConfig());
            climb.Paused = true;
            var body = new Body(140f);
            climb.Tick(5f, body);
            Assert.AreEqual(140f, body.H, 1e-4f);
            Assert.AreEqual(0f, climb.Elapsed, 1e-4f);
        }

        [Test]
        public void ScaleRisesToMaxWhenHeadLags()
        {
            var climb = new Climb(new ClimbConfig());
            var body = new Body(140f);
            for (int i = 0; i < 2000; i++)
            {
                float before = body.H;
                climb.Tick(0.05f, body);
                body.Advance(before - body.H); // oyuncu her şeyi geri itiyor
                Assert.That(climb.Scale, Is.InRange(0.6f, 1.4f));
            }
            Assert.AreEqual(1.4f, climb.Scale, 1e-3f);
        }

        [Test]
        public void ScaleFallsToMinWhenHeadIsAhead()
        {
            var climb = new Climb(new ClimbConfig());
            var body = new Body(199f);
            for (int i = 0; i < 2000; i++)
            {
                float before = body.H;
                climb.Tick(0.05f, body);
                body.Advance(before - body.H);
                Assert.That(climb.Scale, Is.InRange(0.6f, 1.4f));
            }
            Assert.AreEqual(0.6f, climb.Scale, 1e-3f);
        }

        [Test]
        public void DangerAndLossFollowHead()
        {
            var climb = new Climb(new ClimbConfig());
            Assert.AreEqual(0f, climb.Danger(new Body(140f)), 1e-4f);
            Assert.AreEqual(0.5f, climb.Danger(new Body(170f)), 1e-4f);
            Assert.AreEqual(1f, climb.Danger(new Body(250f)), 1e-4f);
            Assert.AreEqual(0f, climb.Danger(new Body(100f)), 1e-4f);
            Assert.IsFalse(climb.Lost(new Body(199.9f)));
            Assert.IsTrue(climb.Lost(new Body(200f)));
        }
    }
}
```

- [ ] **Step 2: Başarısız başlangıç düzeni testlerini yaz**

`Tests/EditMode/TutorialSetupTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class TutorialSetupTests
    {
        static void Build(out Body body, out Tray tray)
        {
            body = new Body(Helix.TopS - Helix.StartGap);
            tray = new Tray();
            TutorialSetup.Build(body, tray);
        }

        [Test]
        public void BodyTailIsHiddenAndNeighbourColorsDiffer()
        {
            Body body; Tray tray;
            Build(out body, out tray);
            Assert.AreEqual(171, body.TotalUnits);
            Assert.AreEqual(-30f, body.TailS(), 1e-4f);
            for (int i = 1; i < body.SegmentCount(); i++)
                Assert.AreNotEqual(body.SegmentAt(i - 1).Color, body.SegmentAt(i).Color);
        }

        [Test]
        public void OpenUnitsMakeRedTheBestFrontSpool()
        {
            Body body; Tray tray;
            Build(out body, out tray);
            var open = new int[Yarn.Colors];
            body.CountOpen(open);
            Assert.AreEqual(11, open[0]); // kırmızı j55–65: ikinci pencere tamamen
            Assert.AreEqual(7, open[1]);
            Assert.AreEqual(9, open[2]);
            Assert.AreEqual(12, open[3]);  // mavi en çok ama ön sırada mavi makara yok
            Assert.AreEqual(0, open[4]);
        }

        [Test]
        public void TrayFrontRowAndDepth()
        {
            Body body; Tray tray;
            Build(out body, out tray);
            for (int col = 0; col < Tray.Columns; col++) Assert.AreEqual(Tray.Depth, tray.QueueLength(col));
            Assert.AreEqual(2, tray.Front(0).Color);
            Assert.AreEqual(10, tray.Front(0).Capacity);
            Assert.AreEqual(0, tray.Front(1).Color);
            Assert.AreEqual(12, tray.Front(1).Capacity);
            Assert.AreEqual(1, tray.Front(2).Color);
            Assert.AreEqual(9, tray.Front(2).Capacity);
            Assert.AreEqual(4, tray.At(1, 1).Color);
        }
    }
}
```

- [ ] **Step 3: Başarısız oturum testlerini yaz**

`Tests/EditMode/SessionTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class SessionTests
    {
        static Session Tutorial() { return new Session(1u, true); }

        [Test]
        public void StartsPausedWithTutorialLayout()
        {
            var s = Tutorial();
            Assert.IsTrue(s.Climb.Paused);
            Assert.AreEqual(140f, s.Body.H, 1e-4f);
            Assert.AreEqual(0, s.Tray.Front(1).Color);
            Assert.IsFalse(s.Lost());
        }

        [Test]
        public void TapMovesFrontSpoolToLeftmostSlotAndRefillsQueue()
        {
            var s = Tutorial();
            Assert.AreEqual(0, s.Tap(1));
            Assert.AreEqual(0, s.Slots.At(0).Color);
            Assert.AreEqual(12, s.Slots.At(0).Capacity);
            Assert.AreEqual(4, s.Tray.Front(1).Color);
            Assert.AreEqual(Tray.Depth, s.Tray.QueueLength(1));
            Assert.AreEqual(1, s.Events.Count);
            Assert.AreEqual(GameEventType.SpoolPlaced, s.Events[0].Type);
            Assert.AreEqual(1, s.Events[0].Column);
            Assert.AreEqual(0, s.Events[0].Slot);
            Assert.AreEqual(0, s.Events[0].Color);
        }

        [Test]
        public void TapIsRejectedWhenSlotsAreFull()
        {
            var s = Tutorial();
            s.Tap(0); s.Tap(1); s.Tap(2); s.Tap(0);
            Assert.AreEqual(-1, s.Tap(1));
            Assert.AreEqual(1, s.Events.Count);
            Assert.AreEqual(GameEventType.TapRejected, s.Events[0].Type);
            Assert.AreEqual(1, s.Events[0].Column);
        }

        [Test]
        public void HintPointsAtRedInTutorialAndIsNoneWhenSlotsAreFull()
        {
            var s = Tutorial();
            Assert.AreEqual(TutorialSetup.HintColumn, s.HintColumn());
            s.Tap(0); s.Tap(1); s.Tap(2); s.Tap(0);
            Assert.AreEqual(-1, s.HintColumn());
        }

        [Test]
        public void TickWindsPlacedSpoolWhileClimbIsPaused()
        {
            var s = Tutorial();
            s.Tap(1);
            int wound = 0;
            for (int i = 0; i < 10; i++)
            {
                s.Tick(0.1f);
                foreach (var e in s.Events) if (e.Type == GameEventType.Wound) wound++;
            }
            Assert.AreEqual(10, wound);
            Assert.AreEqual(2, s.Slots.At(0).Left);
            Assert.AreEqual(130f, s.Body.H, 1e-3f);
        }

        [Test]
        public void UnpausedClimbAdvancesHead()
        {
            var s = Tutorial();
            s.Climb.Paused = false;
            s.Tick(1f);
            Assert.Greater(s.Body.H, 141.5f);
        }

        [Test]
        public void ReachingTopLoses()
        {
            var s = Tutorial();
            s.Body.Advance(60f);
            Assert.IsTrue(s.ReachedTop());
            Assert.IsTrue(s.Lost());
            Assert.AreEqual(1f, s.Danger(), 1e-4f);
        }

        [Test]
        public void JamLoses()
        {
            var s = Tutorial();
            for (int i = 0; i < Slots.Count; i++) s.Slots.Place(new Spool(4, 10)); // tutorial'da açık yeşil yok
            for (int i = 0; i < 6; i++) s.Tick(0.5f);
            Assert.IsTrue(s.Jammed());
            Assert.IsTrue(s.Lost());
        }

        [Test]
        public void TickKeepsTailHiddenAndQueuesFull()
        {
            var s = new Session(7u, false);
            s.Climb.Paused = false;
            var rng = new Rng(3u);
            for (int i = 0; i < 900; i++)
            {
                if (i % 7 == 0) s.Tap(rng.Range(Tray.Columns));
                s.Tick(1f / 30f);
                if (s.Body.H > 190f) s.Body.Advance(-40f);
                Assert.LessOrEqual(s.Body.TailS(), Body.HiddenTail);
                for (int col = 0; col < Tray.Columns; col++) Assert.AreEqual(Tray.Depth, s.Tray.QueueLength(col));
            }
        }
    }
}
```

- [ ] **Step 4: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`Climb`, `ClimbConfig`, `TutorialSetup`, `Session` yok).

- [ ] **Step 5: Climb**

`Logic/ClimbConfig.cs`:
```csharp
namespace DragonTower.Logic
{
    /// Başlangıç ayar değerleri; oynanarak ayarlanır.
    public sealed class ClimbConfig
    {
        public float StartSpeed = 2f;
        public float EndSpeed = 4f;
        public float RampSeconds = 45f;
        public float MinScale = 0.6f;
        public float MaxScale = 1.4f;
        /// Hedef eğri: bu saniyede kafa S_top − TargetGap'e varır.
        public float TargetSeconds = 40f;
        public float TargetGap = 5f;
        /// Ölçek değişim hızı (sn başına, normalize hata × bu değer).
        public float AdaptRate = 0.8f;
    }
}
```

`Logic/Climb.cs`:
```csharp
using System;

namespace DragonTower.Logic
{
    /// Kafanın sürekli tırmanması ve uyarlanır zorluk: kafa hedef eğrinin altındaysa hız artar, üstündeyse azalır.
    public sealed class Climb
    {
        readonly ClimbConfig cfg;

        public bool Paused;
        public float Elapsed { get; private set; }
        public float Scale { get; private set; }

        public Climb(ClimbConfig config)
        {
            cfg = config;
            Scale = 1f;
        }

        static float StartHead() { return Helix.TopS - Helix.StartGap; }
        static float Clamp01(float v) { return Math.Max(0f, Math.Min(1f, v)); }

        public float BaseSpeed()
        {
            return cfg.StartSpeed + (cfg.EndSpeed - cfg.StartSpeed) * Clamp01(Elapsed / cfg.RampSeconds);
        }

        public float Speed() { return BaseSpeed() * Scale; }

        public float TargetHead()
        {
            float h0 = StartHead();
            return h0 + (Helix.TopS - cfg.TargetGap - h0) * Clamp01(Elapsed / cfg.TargetSeconds);
        }

        public void Tick(float dt, Body body)
        {
            if (Paused || dt <= 0f) return;
            Elapsed += dt;
            float error = (TargetHead() - body.H) / Helix.StartGap;
            Scale = Math.Max(cfg.MinScale, Math.Min(cfg.MaxScale, Scale + error * cfg.AdaptRate * dt));
            body.Advance(Speed() * dt);
        }

        public float Danger(Body body)
        {
            float h0 = StartHead();
            return Clamp01((body.H - h0) / (Helix.TopS - h0));
        }

        public bool Lost(Body body) { return body.H >= Helix.TopS; }
    }
}
```

- [ ] **Step 6: TutorialSetup**

`Logic/TutorialSetup.cs`:
```csharp
namespace DragonTower.Logic
{
    /// Elle kurulmuş açılış. H = 140'ta açık pencereler j 15–25, 55–65, 95–105, 135–140.
    /// Kırmızı bölüm (j 54–67) ikinci pencereyi tamamen doldurur; orta sütunun ön makarası kırmızı → el onu gösterir.
    public static class TutorialSetup
    {
        public const int HintColumn = 1;

        /// Kafadan kuyruğa {renk, uzunluk} çiftleri; toplam 171 birim (kuyruk s = −30).
        static readonly int[] BodyPlan =
        {
            4, 12,  2, 8,  3, 22,  1, 12,  0, 14,  4, 12,
            3, 12,  1, 10, 2, 16,  4, 12,  3, 21,  0, 20,
        };

        /// Sütun başına sıra 0'dan 3'e {renk, kapasite} çiftleri.
        static readonly int[][] TrayPlan =
        {
            new[] { 2, 10,  3, 16,  0, 15,  1, 12 },
            new[] { 0, 12,  4, 14,  2, 18,  3, 10 },
            new[] { 1, 9,   3, 23,  4, 16,  0, 20 },
        };

        public static void Build(Body body, Tray tray)
        {
            for (int i = 0; i < BodyPlan.Length; i += 2) body.Append(BodyPlan[i], BodyPlan[i + 1]);
            for (int col = 0; col < Tray.Columns; col++)
                for (int i = 0; i < TrayPlan[col].Length; i += 2)
                    tray.Push(col, new Spool(TrayPlan[col][i], TrayPlan[col][i + 1]));
        }
    }
}
```

- [ ] **Step 7: Session**

`Logic/Session.cs`:
```csharp
using System.Collections.Generic;

namespace DragonTower.Logic
{
    /// Tek oyun turu. Tick sırası: Climb → Slots (WindOne) → BodyFeeder → SpoolFeeder.
    /// Her değiştirici çağrı (Tap, Tick) Events'i temizler ve kendi olaylarını yazar.
    public sealed class Session
    {
        public readonly Body Body;
        public readonly Tray Tray;
        public readonly Slots Slots;
        public readonly Climb Climb;
        public readonly List<GameEvent> Events = new List<GameEvent>(32);

        readonly BodyFeeder bodyFeeder;
        readonly SpoolFeeder spoolFeeder;
        readonly int[] open = new int[Yarn.Colors];

        public Session(uint seed, bool tutorialLayout)
        {
            Body = new Body(Helix.TopS - Helix.StartGap);
            Tray = new Tray();
            Slots = new Slots();
            Climb = new Climb(new ClimbConfig());
            Climb.Paused = true; // AdFlow Playing'e geçince GameRoot açar
            bodyFeeder = new BodyFeeder(seed);
            spoolFeeder = new SpoolFeeder(seed ^ 0x5BD1E995u);
            if (tutorialLayout) TutorialSetup.Build(Body, Tray);
            bodyFeeder.Fill(Body);
            spoolFeeder.Fill(Tray, Slots, Body);
        }

        public int Tap(int column)
        {
            Events.Clear();
            if (column < 0 || column >= Tray.Columns || Tray.Front(column) == null || Slots.FreeSlot() < 0)
            {
                Events.Add(GameEvent.Rejected(column));
                return -1;
            }
            var spool = Tray.Pop(column);
            int slot = Slots.Place(spool);
            Events.Add(GameEvent.Placed(column, slot, spool.Color));
            spoolFeeder.Fill(Tray, Slots, Body);
            return slot;
        }

        public void Tick(float dt)
        {
            Events.Clear();
            Climb.Tick(dt, Body);
            Slots.Tick(dt, Body, Events);
            bodyFeeder.Fill(Body);
            spoolFeeder.Fill(Tray, Slots, Body);
        }

        public bool ReachedTop() { return Climb.Lost(Body); }
        public bool Jammed() { return Slots.Jammed(); }
        public bool Lost() { return ReachedTop() || Jammed(); }
        public float Danger() { return Climb.Danger(Body); }

        /// Boş slot varken, ön makaraları arasında açık birimi en çok olan rengin sütunu (eşitlikte soldaki).
        public int HintColumn()
        {
            if (Slots.FreeSlot() < 0) return -1;
            Body.CountOpen(open);
            int best = -1, bestCount = 0;
            for (int col = 0; col < Tray.Columns; col++)
            {
                var spool = Tray.Front(col);
                if (spool == null) continue;
                if (open[spool.Color] > bestCount)
                {
                    bestCount = open[spool.Color];
                    best = col;
                }
            }
            return best;
        }
    }
}
```

- [ ] **Step 8: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0.

- [ ] **Step 9: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: tırmanma, uyarlanır zorluk, açılış düzeni ve oturum"
```

---

### Task 7: Örgü dokusu, gövde malzemeleri ve arka plan

**Files:**
- Create: `Runtime/Art/KnitPattern.cs`, `Editor/DtArt.cs`
- Generated: `Resources/Textures/knit_albedo.png`, `knit_normal.png`, `bg_pattern.png`; `Resources/Materials/Knit.mat`, `KnitGlow.mat`, `Background.mat`
- Modify: `Runtime/Core/Mats.cs` (Knit, KnitSet, Background)
- Test: `Tests/EditMode/ArtTests.cs`

**Interfaces:**
- Consumes: `Palette.Yarn`, `Palette.Background`, `Palette.BackgroundGlyph`
- Produces:
  - `KnitPattern`: `const int Size = 256`, `const int Stitches = 4`, `static float Height(float x, float y)` (0–1, `Size` periyotlu)
  - `DtArt.Generate()` (batchmode), yollar `DtArt.AlbedoPath`, `NormalPath`, `BgPath`, `KnitMatPath`, `KnitGlowMatPath`, `BackgroundMatPath`
  - `Mats.Knit(int color, bool glow)` (renk × parıltı başına önbellekli klon; submesh indeksi `color * 2 + (glow ? 1 : 0)`), `Mats.KnitSet()` (10 elemanlı, submesh sırasıyla), `Mats.Background`

- [ ] **Step 1: Başarısız sanat testlerini yaz**

`Tests/EditMode/ArtTests.cs`:
```csharp
using NUnit.Framework;
using UnityEngine;

namespace DragonTower.Tests
{
    public class ArtTests
    {
        [Test]
        public void KnitPatternTilesAndStaysInRange()
        {
            for (float y = 0f; y < KnitPattern.Size; y += 13.7f)
                for (float x = 0f; x < KnitPattern.Size; x += 11.3f)
                {
                    float h = KnitPattern.Height(x, y);
                    Assert.That(h, Is.InRange(0f, 1f));
                    Assert.AreEqual(h, KnitPattern.Height(x + KnitPattern.Size, y), 1e-3f);
                    Assert.AreEqual(h, KnitPattern.Height(x, y + KnitPattern.Size), 1e-3f);
                }
            float cell = (float)KnitPattern.Size / KnitPattern.Stitches;
            Assert.Greater(KnitPattern.Height(cell * 0.3f, cell * 0.5f), 0.9f, "sol bacağın merkezi");
        }

        [Test]
        public void KnitMaterialsExistWithNormalMapAndGlowVariant()
        {
            var knit = Resources.Load<Material>("Materials/Knit");
            var glow = Resources.Load<Material>("Materials/KnitGlow");
            Assert.IsNotNull(knit);
            Assert.IsNotNull(glow);
            Assert.IsTrue(knit.IsKeywordEnabled("_NORMALMAP"));
            Assert.IsNotNull(knit.GetTexture("_BumpMap"));
            Assert.IsNotNull(knit.GetTexture("_BaseMap"));
            Assert.IsFalse(knit.IsKeywordEnabled("_EMISSION"));
            Assert.IsTrue(glow.IsKeywordEnabled("_EMISSION"));
            Assert.IsTrue(glow.IsKeywordEnabled("_NORMALMAP"));
        }

        [Test]
        public void KnitIsCachedPerColorAndGlow()
        {
            Assert.AreSame(Mats.Knit(0, false), Mats.Knit(0, false));
            Assert.AreNotSame(Mats.Knit(0, false), Mats.Knit(1, false));
            Assert.AreNotSame(Mats.Knit(0, false), Mats.Knit(0, true));
            Assert.AreEqual(Palette.Yarn[2], Mats.Knit(2, false).GetColor("_BaseColor"));
        }

        [Test]
        public void KnitSetFollowsSubmeshOrder()
        {
            var set = Mats.KnitSet();
            Assert.AreEqual(Palette.Yarn.Length * 2, set.Length);
            Assert.AreSame(Mats.Knit(3, true), set[7]);
            Assert.AreSame(Mats.Knit(4, false), set[8]);
        }

        [Test]
        public void BackgroundMaterialHasPattern()
        {
            Assert.IsNotNull(Mats.Background);
            Assert.IsNotNull(Mats.Background.GetTexture("_BaseMap"));
        }
    }
}
```

- [ ] **Step 2: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`KnitPattern`, `Mats.Knit`, `Mats.KnitSet`, `Mats.Background` yok).

- [ ] **Step 3: KnitPattern**

`Runtime/Art/KnitPattern.cs`:
```csharp
using UnityEngine;

namespace DragonTower
{
    /// Döşenebilir örgü deseni: her hücrede aşağıda birleşen iki eğik ilmek bacağı (V).
    /// Komşu hücreler de örneklenir: hücre sınırında dikiş olmaz. DtArt dokuları bundan üretir.
    public static class KnitPattern
    {
        public const int Size = 256;
        public const int Stitches = 4;

        public static float Height(float x, float y)
        {
            float cell = (float)Size / Stitches;
            float cx = Mathf.Floor(x / cell), cy = Mathf.Floor(y / cell);
            float h = 0f;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    float u = (x - (cx + dx + 0.5f) * cell) / cell;
                    float v = (y - (cy + dy + 0.5f) * cell) / cell;
                    h = Mathf.Max(h, Mathf.Max(Leg(u + 0.2f, v, 1f), Leg(u - 0.2f, v, -1f)));
                }
            return h;
        }

        /// Elips bacak; side = +1 sol bacak (üstü sola yatık), −1 sağ bacak.
        static float Leg(float u, float v, float side)
        {
            const float c = 0.883f, s = 0.469f; // 28°
            float lu = c * u + side * s * v;
            float lv = -side * s * u + c * v;
            float e = lu * lu / (0.19f * 0.19f) + lv * lv / (0.46f * 0.46f);
            return e >= 1f ? 0f : Mathf.Sqrt(1f - e);
        }
    }
}
```

- [ ] **Step 4: Mats'e örgü ve arka plan malzemeleri**

`Runtime/Core/Mats.cs` içinde `Emissive` metodundan sonra (sınıf kapanışından önce) ekle:
```csharp

        static Material knitMat, knitGlowMat, backgroundMat;
        static readonly Material[] KnitCache = new Material[Palette.Yarn.Length * 2];

        /// Gövde dilimi malzemesi. Submesh indeksi = color * 2 + (glow ? 1 : 0).
        /// KnitGlow.mat ayrı asset: _EMISSION varyantı build'de kalsın.
        public static Material Knit(int color, bool glow)
        {
            int index = color * 2 + (glow ? 1 : 0);
            if (KnitCache[index] != null) return KnitCache[index];
            if (knitMat == null) knitMat = Resources.Load<Material>("Materials/Knit");
            if (knitGlowMat == null) knitGlowMat = Resources.Load<Material>("Materials/KnitGlow");
            var m = new Material(glow ? knitGlowMat : knitMat);
            var c = Palette.Yarn[color];
            m.SetColor("_BaseColor", c);
            if (glow) m.SetColor("_EmissionColor", c * 0.35f);
            KnitCache[index] = m;
            return m;
        }

        public static Material[] KnitSet()
        {
            var set = new Material[KnitCache.Length];
            for (int i = 0; i < set.Length; i++) set[i] = Knit(i / 2, i % 2 == 1);
            return set;
        }

        public static Material Background
        {
            get
            {
                if (backgroundMat == null) backgroundMat = Resources.Load<Material>("Materials/Background");
                return backgroundMat;
            }
        }
```

- [ ] **Step 5: DtArt**

`Editor/DtArt.cs`:
```csharp
// Örgü dokuları, gövde malzemeleri ve arka plan deseni. Batchmode:
//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtArt.Generate -logFile Logs/art.log
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DragonTower.EditorTools
{
    public static class DtArt
    {
        const string TexDir = "Assets/DragonTower/Resources/Textures";
        const string MatDir = "Assets/DragonTower/Resources/Materials";
        public const string AlbedoPath = TexDir + "/knit_albedo.png";
        public const string NormalPath = TexDir + "/knit_normal.png";
        public const string BgPath = TexDir + "/bg_pattern.png";
        public const string KnitMatPath = MatDir + "/Knit.mat";
        public const string KnitGlowMatPath = MatDir + "/KnitGlow.mat";
        public const string BackgroundMatPath = MatDir + "/Background.mat";

        [MenuItem("Dragon Tower/Sanat varlıklarını üret")]
        public static void Generate()
        {
            Directory.CreateDirectory(TexDir);
            Directory.CreateDirectory(MatDir);
            WritePng(AlbedoPath, KnitAlbedo());
            WritePng(NormalPath, KnitNormal());
            WritePng(BgPath, BackgroundPattern());
            AssetDatabase.Refresh();
            ConfigureTexture(AlbedoPath, false, TextureWrapMode.Repeat);
            ConfigureTexture(NormalPath, true, TextureWrapMode.Repeat);
            ConfigureTexture(BgPath, false, TextureWrapMode.Clamp);

            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(AlbedoPath);
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(NormalPath);
            SetupKnit(EnsureMaterial(KnitMatPath, lit, "Knit"), albedo, normal, false);
            SetupKnit(EnsureMaterial(KnitGlowMatPath, lit, "KnitGlow"), albedo, normal, true);

            var bg = EnsureMaterial(BackgroundMatPath, Shader.Find("Universal Render Pipeline/Unlit"), "Background");
            bg.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(BgPath));
            bg.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(bg);

            AssetDatabase.SaveAssets();
            Debug.Log("[DragonTower] sanat varlıkları üretildi: knit_albedo, knit_normal, bg_pattern, Knit, KnitGlow, Background");
        }

        static void SetupKnit(Material m, Texture2D albedo, Texture2D normal, bool glow)
        {
            m.SetTexture("_BaseMap", albedo);
            m.SetTexture("_BumpMap", normal);
            m.EnableKeyword("_NORMALMAP");
            m.SetFloat("_BumpScale", 1.2f);
            m.SetFloat("_Smoothness", 0.15f);
            m.SetColor("_BaseColor", Color.white);
            if (glow)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", new Color(0.35f, 0.35f, 0.35f));
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            EditorUtility.SetDirty(m);
        }

        static Material EnsureMaterial(string path, Shader shader, string name)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(m, path);
            }
            else m.shader = shader;
            return m;
        }

        static Texture2D KnitAlbedo()
        {
            int n = KnitPattern.Size;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var pixels = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    // İlmek arası oluklar koyu: renk malzemede, doku yalnızca açıklık verir.
                    byte g = (byte)((0.45f + 0.55f * KnitPattern.Height(x + 0.5f, y + 0.5f)) * 255f);
                    pixels[y * n + x] = new Color32(g, g, g, 255);
                }
            tex.SetPixels32(pixels);
            tex.Apply();
            return tex;
        }

        static Texture2D KnitNormal()
        {
            int n = KnitPattern.Size;
            const float strength = 8f;
            var heights = new float[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++) heights[y * n + x] = KnitPattern.Height(x + 0.5f, y + 0.5f);

            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false, true);
            var pixels = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (heights[y * n + (x + 1) % n] - heights[y * n + (x - 1 + n) % n]) * 0.5f * strength;
                    float dy = (heights[((y + 1) % n) * n + x] - heights[((y - 1 + n) % n) * n + x]) * 0.5f * strength;
                    var v = new Vector3(-dx, -dy, 1f).normalized;
                    pixels[y * n + x] = new Color32(
                        (byte)((v.x * 0.5f + 0.5f) * 255f), (byte)((v.y * 0.5f + 0.5f) * 255f), (byte)((v.z * 0.5f + 0.5f) * 255f), 255);
                }
            tex.SetPixels32(pixels);
            tex.Apply();
            return tex;
        }

        /// 2 × 4 hücrede dönüşümlü dolgu D ve T harfleri (bizim harflerimiz; referanstaki desen alınmaz).
        static Texture2D BackgroundPattern()
        {
            const int w = 512, h = 1024, cell = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color32[w * h];
            Color32 bg = Palette.Background, glyph = Palette.BackgroundGlyph;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float lx = x % cell + 0.5f, ly = y % cell + 0.5f;
                    float d = ((x / cell) + (y / cell)) % 2 == 0 ? GlyphD(lx, ly) : GlyphT(lx, ly);
                    pixels[y * w + x] = Color32.Lerp(bg, glyph, Mathf.Clamp01(0.5f - d));
                }
            tex.SetPixels32(pixels);
            tex.Apply();
            return tex;
        }

        static float GlyphD(float x, float y)
        {
            float bar = Capsule(x, y, 72f, 52f, 72f, 204f, 24f);
            float top = Capsule(x, y, 72f, 204f, 120f, 204f, 24f);
            float bottom = Capsule(x, y, 72f, 52f, 120f, 52f, 24f);
            float ring = Mathf.Abs(Mathf.Sqrt((x - 120f) * (x - 120f) + (y - 128f) * (y - 128f)) - 76f) - 24f;
            if (x < 120f) ring = 1e3f;
            return Mathf.Min(Mathf.Min(bar, ring), Mathf.Min(top, bottom));
        }

        static float GlyphT(float x, float y)
        {
            return Mathf.Min(Capsule(x, y, 48f, 200f, 208f, 200f, 24f), Capsule(x, y, 128f, 200f, 128f, 52f, 24f));
        }

        static float Capsule(float px, float py, float ax, float ay, float bx, float by, float r)
        {
            float pax = px - ax, pay = py - ay, bax = bx - ax, bay = by - ay;
            float t = Mathf.Clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay));
            float dx = pax - bax * t, dy = pay - bay * t;
            return Mathf.Sqrt(dx * dx + dy * dy) - r;
        }

        static void WritePng(string path, Texture2D tex)
        {
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        static void ConfigureTexture(string path, bool normalMap, TextureWrapMode wrap)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = !normalMap;
            importer.wrapMode = wrap;
            importer.mipmapEnabled = true;
            importer.maxTextureSize = 1024;
            importer.isReadable = false;
            importer.SaveAndReimport();
        }
    }
}
```

- [ ] **Step 6: Varlıkları üret, testleri koştur, dokulara bak**

```powershell
unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtArt.Generate -logFile Logs/art.log
Select-String -Path DragonTower/Logs/art.log -Pattern "\[DragonTower\] sanat"
unity run DragonTower -- -executeMethod DragonTower.EditorTools.UrpSetup.EnsureUrpSettings -logFile Logs/urp.log
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: `[DragonTower] sanat varlıkları üretildi`; test exit 0.
Sonra `knit_albedo.png` ve `bg_pattern.png` dosyalarını Read aracıyla aç: albedo'da 4 × 4 V ilmek, desende okunur D/T harfleri. Bozuksa `KnitPattern.Leg` elips yarıçaplarını (0.19, 0.46) ya da `GlyphD` / `GlyphT` sabitlerini düzelt ve bu adımı tekrarla.

- [ ] **Step 7: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: prosedürel örgü dokusu, Knit/KnitGlow malzemeleri ve arka plan deseni"
```

---

### Task 8: Dünya, kule, rampa ve yer tutucu modeller

**Files:**
- Create: `Runtime/Tray/TrayLayout.cs`, `Runtime/Art/Placeholders.cs`, `Runtime/Tower/RampMesh.cs`, `Runtime/Tower/TowerView.cs`, `Runtime/Art/World.cs`
- Test: `Tests/EditMode/WorldTests.cs`

**Interfaces:**
- Consumes: `HelixGeometry`, `Helix.TopS`, `Slots.Count`, `Tray.Columns`, `ProcMesh`, `MeshBuilder`, `ModelSlot`, `Objects`, `Mats.Solid`, `Mats.Emissive`, `Mats.Background`, `Palette`
- Produces:
  - `TrayLayout`: `const float SlotSpacing = 0.78f`, `static readonly Vector3 SlotBarCenter`, `const float ColumnSpacing = 0.9f`, `static readonly Vector3 FrontRowCenter`, `static readonly Vector3 RowStep`, `static Vector3 Slot(int slot)`, `static Vector3 Queue(int column, int row)`
  - `Placeholders`: `Mesh Box`, `Mesh Sphere`, `Mesh Cone`, `Mesh Quad` (property), `static Mesh Cylinder(float r, float h)`, `static Transform Node(Transform parent, string name, Vector3 pos, Vector3 euler)`, `static Transform Part(Transform parent, string name, Mesh mesh, Material mat, Vector3 pos, Vector3 scale, Vector3 euler)`, `static ModelSlot DragonHead(Transform parent)` (düğümler `head`, `jaw`, `horn_l`, `horn_r`), `static ModelSlot Spool(Transform parent, int color)` (düğümler `base`, `thread`, `cap`; `const float SpoolCapY = 0.46f`), `static Transform SlotBar(Transform parent)` (çocuklar `slot_0`…`slot_3`), `static Transform TrayBase(Transform parent)`, `static Transform Background(Transform parent)`
  - `RampMesh`: `const float InnerRadius = 0.9f`, `OuterRadius = 1.62f`, `Thickness = 0.1f`; `static Mesh Build(float fromS, float toS)`
  - `TowerView(Transform parent)`: `Transform Root`, `static float CapBottomY()`, `static float CapTopY()`, `void SetGlow(float amount)`
  - `World` (alanlar `Root`, `Camera`, `Key`, `Tower`, `Head`, `SlotBar`, `TrayBase`, `Background`)
  - `WorldBuilder`: `const string KeyLightName = "Key"`, `CameraPosition`, `CameraTarget`, `const float CameraFov = 32f`, `static World Build(Transform parent)`, `static void ConfigureKey(Light)`, `static void ApplyEnvironment()`

- [ ] **Step 1: Başarısız dünya testlerini yaz**

`Tests/EditMode/WorldTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower.Tests
{
    public class WorldTests
    {
        World world;

        [SetUp] public void SetUp() { world = WorldBuilder.Build(null); }
        [TearDown] public void TearDown() { Object.DestroyImmediate(world.Root.gameObject); }

        static Transform Child(Transform t, string name)
        {
            for (int i = 0; i < t.childCount; i++) if (t.GetChild(i).name == name) return t.GetChild(i);
            return null;
        }

        [Test]
        public void BuildsCameraLightTowerTrayHeadAndBackground()
        {
            Assert.IsNotNull(world.Camera);
            Assert.AreEqual(WorldBuilder.CameraFov, world.Camera.fieldOfView, 1e-4f);
            Assert.IsNotNull(world.Key);
            Assert.IsNotNull(Child(world.Tower.Root, "column"));
            Assert.IsNotNull(Child(world.Tower.Root, "ramp"));
            Assert.IsNotNull(Child(world.Tower.Root, "cap"));
            for (int i = 0; i < Slots.Count; i++) Assert.IsNotNull(Child(world.SlotBar, "slot_" + i));
            Assert.IsNotNull(world.TrayBase);
            Assert.IsNotNull(world.Background);
        }

        [Test]
        public void HeadAndSpoolFollowModelSlotContract()
        {
            foreach (var part in new[] { "head", "jaw", "horn_l", "horn_r" }) Assert.IsNotNull(world.Head.Part(part), part);
            var spool = Placeholders.Spool(world.Root, 2);
            foreach (var part in new[] { "base", "thread", "cap" }) Assert.IsNotNull(spool.Part(part), part);
        }

        [Test]
        public void CapSitsAboveTheTopOfTheTube()
        {
            Assert.Greater(TowerView.CapBottomY(), HelixGeometry.TopY() + HelixGeometry.TubeRadius);
            Assert.AreEqual(TowerView.CapBottomY() + 0.5f, TowerView.CapTopY(), 1e-4f);
        }

        [Test]
        public void TrayLayoutRunsLeftToRightAndRowsComeTowardCamera()
        {
            for (int i = 1; i < Slots.Count; i++) Assert.Greater(TrayLayout.Slot(i).x, TrayLayout.Slot(i - 1).x);
            Assert.AreEqual(0f, (TrayLayout.Slot(1) + TrayLayout.Slot(2)).x, 1e-4f);
            for (int row = 1; row < Tray.Depth; row++)
            {
                Assert.Less(TrayLayout.Queue(1, row).z, TrayLayout.Queue(1, row - 1).z);
                Assert.Less(TrayLayout.Queue(1, row).y, TrayLayout.Queue(1, row - 1).y);
            }
            Assert.Less(TrayLayout.Queue(0, 0).z, TrayLayout.Slot(0).z, "tabla slot barının önünde");
        }

        [Test]
        public void BackgroundQuadFacesCamera()
        {
            var mesh = world.Background.GetComponent<MeshFilter>().sharedMesh;
            var v = mesh.vertices;
            var t = mesh.triangles;
            var face = world.Background.TransformDirection(Vector3.Cross(v[t[1]] - v[t[0]], v[t[2]] - v[t[0]]));
            Assert.Greater(Vector3.Dot(face, world.Camera.transform.position - world.Background.position), 0f);
            Assert.AreEqual(4, mesh.uv.Length);
        }

        [Test]
        public void RampTopRunsUnderTheTube()
        {
            var mesh = RampMesh.Build(0f, 40f);
            Assert.Greater(mesh.vertexCount, 0);
            float expected = HelixGeometry.Point(0f).y - HelixGeometry.TubeRadius;
            bool found = false;
            foreach (var p in mesh.vertices)
                if (Mathf.Abs(p.y - expected) < 1e-3f && Mathf.Abs(new Vector2(p.x, p.z).magnitude - RampMesh.OuterRadius) < 1e-3f) found = true;
            Assert.IsTrue(found, "s = 0'da dış kenar üst köşesi yok");
        }
    }
}
```

- [ ] **Step 2: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`World`, `WorldBuilder`, `TowerView`, `TrayLayout`, `Placeholders`, `RampMesh` yok).

- [ ] **Step 3: TrayLayout**

`Runtime/Tray/TrayLayout.cs`:
```csharp
using UnityEngine;

namespace DragonTower
{
    /// Slot barı ve tabla yerleşimi (dünya uzayı). Sütunlar kameraya doğru uzar: sıra 0 slot barının hemen önünde,
    /// her sıra bir öncekinden aşağıda ve kameraya daha yakın; sıra 2–3 tabla kutusunun içinde gizli.
    /// Sayılar başlangıç değeri; Task 14'te referans kareyle karşılaştırmalı çekimde ayarlanır.
    public static class TrayLayout
    {
        public const float SlotSpacing = 0.78f;
        public static readonly Vector3 SlotBarCenter = new Vector3(0f, 0.55f, -3.4f);
        public const float ColumnSpacing = 0.9f;
        public static readonly Vector3 FrontRowCenter = new Vector3(0f, 0.05f, -4.2f);
        public static readonly Vector3 RowStep = new Vector3(0f, -0.28f, -0.62f);

        /// Slottaki makaranın taban noktası (minderin üstü).
        public static Vector3 Slot(int slot)
        {
            return SlotBarCenter + Vector3.right * ((slot - 1.5f) * SlotSpacing);
        }

        /// Kuyruktaki makaranın taban noktası.
        public static Vector3 Queue(int column, int row)
        {
            return FrontRowCenter + Vector3.right * ((column - 1) * ColumnSpacing) + RowStep * row;
        }
    }
}
```

- [ ] **Step 4: Placeholders**

`Runtime/Art/Placeholders.cs`:
```csharp
using System.Collections.Generic;
using DragonTower.Logic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DragonTower
{
    /// Primitive birleşimi yer tutucular. Parça adları ModelSlot sözleşmesidir (README tablosu).
    public static class Placeholders
    {
        public const float SpoolCapY = 0.46f;

        static Mesh box, sphere, cone, quad;
        static readonly Dictionary<long, Mesh> Cylinders = new Dictionary<long, Mesh>();

        public static Mesh Box { get { return box != null ? box : (box = ProcMesh.Box(Vector3.one)); } }
        public static Mesh Sphere { get { return sphere != null ? sphere : (sphere = ProcMesh.Sphere(0.5f, 18, 12)); } }
        public static Mesh Cone { get { return cone != null ? cone : (cone = ProcMesh.Frustum(0.5f, 0f, 1f, 16)); } }
        public static Mesh Quad { get { return quad != null ? quad : (quad = BuildQuad()); } }

        public static Mesh Cylinder(float r, float h)
        {
            long key = ((long)(r * 1000f) << 24) | (long)(h * 1000f);
            Mesh m;
            if (Cylinders.TryGetValue(key, out m) && m != null) return m;
            m = ProcMesh.Cylinder(r, h, 24);
            Cylinders[key] = m;
            return m;
        }

        public static Transform Node(Transform parent, string name, Vector3 pos, Vector3 euler)
        {
            var t = Objects.Create(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localEulerAngles = euler;
            return t;
        }

        public static Transform Part(Transform parent, string name, Mesh mesh, Material mat, Vector3 pos, Vector3 scale, Vector3 euler)
        {
            var go = Objects.Create(name, typeof(MeshFilter), typeof(MeshRenderer));
            var t = go.transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localScale = scale;
            t.localEulerAngles = euler;
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return t;
        }

        /// Köken: boyun bağlantısı; ileri +Z (DragonBodyView helis teğetine bakar). Çene menteşesi arkada.
        public static ModelSlot DragonHead(Transform parent)
        {
            var slot = ModelSlot.Create("dragon_head", parent);
            var skin = Mats.Solid(Palette.Dragon, 0.35f);
            var horn = Mats.Solid(Palette.Horn, 0.4f);
            var eye = Mats.Solid(Color.white, 0.8f);
            var c = slot.Content;
            var head = Part(c, "head", Sphere, skin, new Vector3(0f, 0.1f, 0.25f), new Vector3(0.62f, 0.5f, 0.78f), Vector3.zero);
            Part(head, "snout", Sphere, skin, new Vector3(0f, -0.1f, 0.45f), new Vector3(0.7f, 0.6f, 0.6f), Vector3.zero);
            Part(head, "eye_l", Sphere, eye, new Vector3(-0.3f, 0.25f, 0.2f), Vector3.one * 0.22f, Vector3.zero);
            Part(head, "eye_r", Sphere, eye, new Vector3(0.3f, 0.25f, 0.2f), Vector3.one * 0.22f, Vector3.zero);
            var jaw = Node(c, "jaw", new Vector3(0f, -0.06f, 0.05f), Vector3.zero);
            Part(jaw, "jaw_mesh", Box, skin, new Vector3(0f, -0.05f, 0.35f), new Vector3(0.36f, 0.1f, 0.55f), Vector3.zero);
            Part(c, "horn_l", Cone, horn, new Vector3(-0.18f, 0.32f, 0.1f), new Vector3(0.12f, 0.35f, 0.12f), new Vector3(-35f, 0f, 20f));
            Part(c, "horn_r", Cone, horn, new Vector3(0.18f, 0.32f, 0.1f), new Vector3(0.12f, 0.35f, 0.12f), new Vector3(-35f, 0f, -20f));
            return slot;
        }

        /// Köken: taban merkezi. thread ölçeği doluluğu gösterir (SpoolView). cap: sayı diski.
        public static ModelSlot Spool(Transform parent, int color)
        {
            var slot = ModelSlot.Create("spool", parent);
            var body = Mats.Solid(Palette.Yarn[color], 0.35f);
            var c = slot.Content;
            Part(c, "base", Cylinder(0.2f, 0.08f), body, Vector3.zero, Vector3.one, Vector3.zero);
            Part(c, "thread", Cylinder(0.17f, 0.38f), Mats.Solid(Palette.Yarn[color], 0.15f), new Vector3(0f, 0.08f, 0f), Vector3.one, Vector3.zero);
            Part(c, "cap", Cylinder(0.22f, 0.07f), Mats.Solid(Palette.SpoolCap, 0.4f), new Vector3(0f, SpoolCapY - 0.07f, 0f), Vector3.one, Vector3.zero);
            return slot;
        }

        public static Transform SlotBar(Transform parent)
        {
            var root = Node(parent, "slot_bar", TrayLayout.SlotBarCenter, Vector3.zero);
            var wood = Mats.Solid(Palette.Wood, 0.25f);
            var gold = Mats.Solid(Palette.Gold, 0.7f);
            var cushion = Mats.Solid(Palette.Cushion, 0.2f);
            float width = TrayLayout.SlotSpacing * Slots.Count + 0.2f;
            Part(root, "base", Box, wood, new Vector3(0f, -0.15f, 0f), new Vector3(width, 0.16f, 0.95f), Vector3.zero);
            float s = TrayLayout.SlotSpacing - 0.1f;
            for (int i = 0; i < Slots.Count; i++)
            {
                var slot = Node(root, "slot_" + i, TrayLayout.Slot(i) - TrayLayout.SlotBarCenter, Vector3.zero);
                Part(slot, "cushion", Box, cushion, new Vector3(0f, -0.04f, 0f), new Vector3(s - 0.08f, 0.06f, s - 0.08f), Vector3.zero);
                Part(slot, "frame_n", Box, gold, new Vector3(0f, -0.02f, s * 0.5f), new Vector3(s, 0.08f, 0.05f), Vector3.zero);
                Part(slot, "frame_s", Box, gold, new Vector3(0f, -0.02f, -s * 0.5f), new Vector3(s, 0.08f, 0.05f), Vector3.zero);
                Part(slot, "frame_e", Box, gold, new Vector3(s * 0.5f, -0.02f, 0f), new Vector3(0.05f, 0.08f, s), Vector3.zero);
                Part(slot, "frame_w", Box, gold, new Vector3(-s * 0.5f, -0.02f, 0f), new Vector3(0.05f, 0.08f, s), Vector3.zero);
            }
            return root;
        }

        /// Sıra 0–1'in altında eğimli plaka; sıra 2–3'ü örten kutu.
        public static Transform TrayBase(Transform parent)
        {
            var root = Node(parent, "tray", TrayLayout.Queue(1, 0), Vector3.zero);
            var wood = Mats.Solid(Palette.Wood, 0.25f);
            float width = TrayLayout.ColumnSpacing * Tray.Columns + 0.2f;
            float slope = Mathf.Atan2(-TrayLayout.RowStep.y, -TrayLayout.RowStep.z) * Mathf.Rad2Deg;
            Part(root, "plate", Box, wood, TrayLayout.RowStep * 0.5f + new Vector3(0f, -0.06f, 0f), new Vector3(width, 0.1f, 1.4f), new Vector3(-slope, 0f, 0f));
            Part(root, "box", Box, wood, new Vector3(0f, -0.45f, -1.6f), new Vector3(width + 0.1f, 1.1f, 1.5f), Vector3.zero);
            return root;
        }

        public static Transform Background(Transform parent)
        {
            var t = Part(parent, "background", Quad, Mats.Background, new Vector3(0f, 2.6f, 9f), new Vector3(9f, 18f, 1f), Vector3.zero);
            var r = t.GetComponent<MeshRenderer>();
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return t;
        }

        /// XY düzleminde birim kare, ön yüzü −Z'ye (kameraya) bakar.
        static Mesh BuildQuad()
        {
            var m = new Mesh { name = "quad" };
            m.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(0.5f, -0.5f, 0f) };
            m.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) };
            m.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            m.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            m.RecalculateBounds();
            return m;
        }
    }
}
```

- [ ] **Step 5: RampMesh ve TowerView**

`Runtime/Tower/RampMesh.cs`:
```csharp
using UnityEngine;

namespace DragonTower
{
    /// Tüpün altında helezon şerit. Üst yüzü tüp merkezinin TubeRadius altında; bir birimlik adımlarla.
    public static class RampMesh
    {
        public const float InnerRadius = 0.9f;
        public const float OuterRadius = 1.62f;
        public const float Thickness = 0.1f;

        public static Mesh Build(float fromS, float toS)
        {
            var b = new MeshBuilder();
            Vector3 up = Vector3.up;
            for (float s = fromS; s < toS; s += 1f)
            {
                float s1 = Mathf.Min(toS, s + 1f);
                Vector3 o0 = HelixGeometry.Outward(s), o1 = HelixGeometry.Outward(s1);
                float y0 = HelixGeometry.Point(s).y - HelixGeometry.TubeRadius;
                float y1 = HelixGeometry.Point(s1).y - HelixGeometry.TubeRadius;
                Vector3 ti0 = o0 * InnerRadius + up * y0, to0 = o0 * OuterRadius + up * y0;
                Vector3 ti1 = o1 * InnerRadius + up * y1, to1 = o1 * OuterRadius + up * y1;
                Vector3 bi0 = ti0 - up * Thickness, bo0 = to0 - up * Thickness;
                Vector3 bi1 = ti1 - up * Thickness, bo1 = to1 - up * Thickness;
                b.Quad(ti0, to0, to1, ti1, up);
                b.Quad(bi0, bi1, bo1, bo0, -up);
                b.Quad(to0, bo0, bo1, to1, (o0 + o1).normalized);
            }
            return b.Build("ramp");
        }
    }
}
```

`Runtime/Tower/TowerView.cs`:
```csharp
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Mor kule: sütun, helezon rampa ve kapak diski. Kapak zafer anında parlar.
    public sealed class TowerView
    {
        public const float ColumnRadius = 0.92f;
        public const float CapRadius = 1.75f;
        public const float CapHeight = 0.5f;
        const float ColumnBottom = -3f;

        readonly Material capMat;

        public Transform Root { get; private set; }

        public static float CapBottomY() { return HelixGeometry.TopY() + HelixGeometry.TubeRadius + 0.12f; }
        public static float CapTopY() { return CapBottomY() + CapHeight; }

        public TowerView(Transform parent)
        {
            Root = Placeholders.Node(parent, "tower", Vector3.zero, Vector3.zero);
            Placeholders.Part(Root, "column", ProcMesh.Cylinder(ColumnRadius, CapBottomY() - ColumnBottom, 32),
                Mats.Solid(Palette.TowerDark, 0.3f), new Vector3(0f, ColumnBottom, 0f), Vector3.one, Vector3.zero);
            Placeholders.Part(Root, "ramp", RampMesh.Build(-60f, Helix.TopS + 6f),
                Mats.Solid(Palette.Tower, 0.3f), Vector3.zero, Vector3.one, Vector3.zero);
            capMat = Mats.Emissive(Palette.Tower, Color.black);
            Placeholders.Part(Root, "cap", ProcMesh.Cylinder(CapRadius, CapHeight, 48), capMat,
                new Vector3(0f, CapBottomY(), 0f), Vector3.one, Vector3.zero);
        }

        public void SetGlow(float amount)
        {
            capMat.SetColor("_EmissionColor", Palette.Tower * (Mathf.Clamp01(amount) * 1.5f));
        }
    }
}
```

- [ ] **Step 6: World**

`Runtime/Art/World.cs`:
```csharp
using UnityEngine;
using UnityEngine.Rendering;

namespace DragonTower
{
    public sealed class World
    {
        public Transform Root;
        public Camera Camera;
        public Light Key;
        public TowerView Tower;
        public ModelSlot Head;
        public Transform SlotBar;
        public Transform TrayBase;
        public Transform Background;
    }

    public static class WorldBuilder
    {
        public const string KeyLightName = "Key";
        public const float CameraFov = 32f;
        /// Başlangıç kadrajı; Task 14'te referans kareyle ayarlanır.
        public static readonly Vector3 CameraPosition = new Vector3(0f, 5.2f, -13.2f);
        public static readonly Vector3 CameraTarget = new Vector3(0f, 2.3f, 0f);

        public static World Build(Transform parent)
        {
            var w = new World();
            w.Root = Objects.Create("world").transform;
            if (parent != null) w.Root.SetParent(parent, false);

            var camGo = Objects.Create("Main Camera");
            camGo.transform.SetParent(w.Root, false);
            camGo.tag = "MainCamera";
            w.Camera = camGo.AddComponent<Camera>();
            w.Camera.fieldOfView = CameraFov;
            w.Camera.nearClipPlane = 0.3f;
            w.Camera.farClipPlane = 60f;
            w.Camera.clearFlags = CameraClearFlags.SolidColor;
            w.Camera.backgroundColor = Palette.Background;
            camGo.transform.position = CameraPosition;
            camGo.transform.LookAt(CameraTarget);

            w.Key = FindSceneKey();
            if (w.Key == null)
            {
                // Sahnesiz kurulum (testler, editör çekimi). Export'ta ışık Main.unity'deki Key'den gelir.
                var keyGo = Objects.Create(KeyLightName);
                keyGo.transform.SetParent(w.Root, false);
                w.Key = keyGo.AddComponent<Light>();
#if !UNITY_LUNA
                w.Key.type = LightType.Directional;
#endif
            }
            ConfigureKey(w.Key);

            w.Background = Placeholders.Background(w.Root);
            w.Tower = new TowerView(w.Root);
            w.Head = Placeholders.DragonHead(w.Root);
            w.SlotBar = Placeholders.SlotBar(w.Root);
            w.TrayBase = Placeholders.TrayBase(w.Root);
            return w;
        }

        static Light FindSceneKey()
        {
#pragma warning disable 0618
            var lights = Object.FindObjectsOfType<Light>();
#pragma warning restore 0618
            foreach (var l in lights) if (l.name == KeyLightName) return l;
            return null;
        }

        public static void ConfigureKey(Light key)
        {
            key.intensity = 1.2f;
            key.color = new Color(1f, 0.97f, 0.92f);
#if !UNITY_LUNA
            // Playworks gölge tipinin runtime'da değişmesini desteklemiyor; export'ta sahnedeki Key'in ayarı geçer.
            key.shadows = LightShadows.Soft;
#endif
            key.shadowStrength = 0.8f;
            key.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        }

        /// Editör araçlarından çağrılır; sahneye kaydedilir.
        public static void ApplyEnvironment()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.33f, 0.52f);
            RenderSettings.fog = false;
        }
    }
}
```

- [ ] **Step 7: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0. `BackgroundQuadFacesCamera` düşerse `BuildQuad` üçgenlerini `0, 2, 1, 0, 3, 2` yap.

- [ ] **Step 8: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: dünya, kamera, helezon rampalı kule, slot barı, tabla ve yer tutucu modeller"
```

---

### Task 9: Ejderha gövdesi görünümü ve kafa rig'i

**Files:**
- Create: `Runtime/Dragon/DragonBodyView.cs`, `Runtime/Dragon/DragonHeadRig.cs`
- Test: `Tests/EditMode/DragonBodyViewTests.cs`

**Interfaces:**
- Consumes: `Body` (`H`, `SegmentCount`, `SegmentAt`), `Wound`, `Helix.IsOpen`, `HelixGeometry`, `TubeMesh`, `TubeRing`, `Mats.KnitSet`, `ModelSlot`, `Objects`, `Tween`, `Ease`, `Placeholders.DragonHead`
- Produces:
  - `DragonBodyView(Transform parent, ModelSlot head)`: `const float GapSeconds = 0.25f`, `const float VisibleFromS = -2f`; alanlar `float Sink`, `float Thickness`, `bool HeadLocked`; `Transform Root { get; }`, `float HeadP { get; }`; `void SetBody(Body)`, `void OnWound(Wound)`, `void Tick(float dt)`, `float VisualP(int j)`, `int GapCount()`, `int RingCount()`, `TubeRing RingAt(int i)`, `TubeMesh Tube()`
  - `DragonHeadRig(ModelSlot slot)`: `float JawAngle()`, `void Roar(float duration)`, `void ClimbOnto(Vector3 target, float duration, Action done)`

- [ ] **Step 1: Başarısız görünüm testlerini yaz**

`Tests/EditMode/DragonBodyViewTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower.Tests
{
    public class DragonBodyViewTests
    {
        Transform root;
        ModelSlot head;
        DragonBodyView view;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            root = Objects.Create("test_root").transform;
            head = Placeholders.DragonHead(root);
            view = new DragonBodyView(root, head);
        }

        [TearDown] public void TearDown() { Tween.KillAll(); Object.DestroyImmediate(root.gameObject); }

        static Body TutorialBody()
        {
            var body = new Body(140f);
            TutorialSetup.Build(body, new Tray());
            return body;
        }

        [Test]
        public void BuildsTwoRingsPerVisibleUnitPlusHeadRing()
        {
            view.SetBody(TutorialBody());
            view.Tick(0f);
            // p = 140 − j ≥ −2 → j 0–142 → 143 birim.
            Assert.AreEqual(143 * 2 + 1, view.RingCount());
            Assert.AreEqual(view.RingCount() * (TubeMesh.Sides + 1), view.Tube().VertexCount());
            Assert.AreEqual(Palette.Yarn.Length * 2, view.Tube().Mesh.subMeshCount);
            Assert.AreEqual(140.5f, view.HeadP, 1e-4f);
        }

        [Test]
        public void OpenUnitsUseGlowSubmesh()
        {
            view.SetBody(TutorialBody());
            view.Tick(0f);
            // Halkalar kuyruktan kafaya: j birimi (142 − j) * 2 ve +1 indekslerinde.
            Assert.AreEqual(0 * 2 + 1, view.RingAt((142 - 60) * 2).Sub, "j60 kırmızı, açık");
            Assert.AreEqual(4 * 2 + 0, view.RingAt((142 - 70) * 2).Sub, "j70 yeşil, s 70 kapalı");
        }

        [Test]
        public void WoundGapClosesOverQuarterSecond()
        {
            var body = new Body(85f);
            body.Append(0, 30);
            body.Append(3, 200);
            view.SetBody(body);
            view.Tick(0f);
            Assert.AreEqual(85.5f, view.HeadP, 1e-4f);

            Wound w;
            Assert.IsTrue(body.WindOne(0, out w));
            view.OnWound(w);
            view.Tick(0f);
            Assert.AreEqual(85.5f, view.HeadP, 1e-4f, "boşluk henüz açık: kafa yerinde");
            view.Tick(DragonBodyView.GapSeconds * 0.5f);
            Assert.AreEqual(85f, view.HeadP, 1e-3f);
            view.Tick(DragonBodyView.GapSeconds);
            Assert.AreEqual(84.5f, view.HeadP, 1e-4f);
            Assert.AreEqual(0, view.GapCount());
        }

        [Test]
        public void LaterWindAboveShiftsOlderGapIndex()
        {
            var body = new Body(100f);
            body.Append(0, 300);
            view.SetBody(body);
            view.OnWound(new Wound { J = 5, S = 95f, Color = 0 });
            view.OnWound(new Wound { J = 3, S = 97f, Color = 0 });
            Assert.AreEqual(2f, view.VisualP(2) - (body.H - 2), 1e-4f);
            Assert.AreEqual(1f, view.VisualP(3) - (body.H - 3), 1e-4f);
            Assert.AreEqual(0f, view.VisualP(4) - (body.H - 4), 1e-4f);
        }

        [Test]
        public void HeadFollowsHelixUnlessLocked()
        {
            view.SetBody(TutorialBody());
            view.Tick(0f);
            Assert.Less((head.transform.localPosition - HelixGeometry.Point(view.HeadP)).magnitude, 1e-3f);
            Assert.Greater(Vector3.Dot(head.transform.forward, HelixGeometry.Tangent(view.HeadP)), 0.99f);

            view.HeadLocked = true;
            head.transform.localPosition = Vector3.zero;
            view.Tick(0f);
            Assert.AreEqual(Vector3.zero, head.transform.localPosition);
        }

        [Test]
        public void SinkLowersBodyAndTurnsGlowOff()
        {
            view.SetBody(TutorialBody());
            view.Sink = 10f;
            view.Tick(0f);
            Assert.AreEqual(130.5f, view.HeadP, 1e-4f);
            for (int i = 0; i < view.RingCount(); i++) Assert.AreEqual(0, view.RingAt(i).Sub % 2);
        }

        [Test]
        public void RoarOpensAndClosesJaw()
        {
            var rig = new DragonHeadRig(head);
            rig.Roar(0.7f);
            Tween.Step(0.35f);
            Assert.AreEqual(35f, rig.JawAngle(), 1f);
            Tween.Step(0.5f);
            Assert.AreEqual(0f, rig.JawAngle(), 1e-3f);
        }

        [Test]
        public void ClimbOntoEndsAtTarget()
        {
            var rig = new DragonHeadRig(head);
            bool done = false;
            var target = new Vector3(0f, TowerView.CapTopY(), 0f);
            rig.ClimbOnto(target, 0.8f, () => done = true);
            Tween.Step(0.4f);
            Tween.Step(0.5f);
            Assert.IsTrue(done);
            Assert.Less((head.transform.localPosition - target).magnitude, 1e-3f);
        }
    }
}
```

- [ ] **Step 2: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`DragonBodyView`, `DragonHeadRig` yok).

- [ ] **Step 3: DragonBodyView**

`Runtime/Dragon/DragonBodyView.cs`:
```csharp
using System.Collections.Generic;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Gövdeyi her kare Body'den kurar (10 submesh: renk × açık/kapalı). Sarılan birimin yerinde 0.25 sn'de
    /// kapanan görsel bir boşluk kalır: boşluğun kafa tarafındaki birimler kalan boşluk kadar yukarıda çizilir.
    public sealed class DragonBodyView
    {
        public const float GapSeconds = 0.25f;
        public const float VisibleFromS = -2f;
        /// Boşluk tam açıkken sınır halkasının yarıçap kaybı.
        const float GapNeck = 0.6f;

        sealed class Gap
        {
            public int J;
            public float T;
        }

        readonly TubeMesh tube = new TubeMesh(Palette.Yarn.Length * 2);
        readonly List<TubeRing> rings = new List<TubeRing>(512);
        readonly List<Gap> gaps = new List<Gap>(32);
        readonly List<float> unitP = new List<float>(256);
        readonly List<int> unitSub = new List<int>(256);
        readonly List<float> unitNeck = new List<float>(256);
        readonly ModelSlot head;
        Body body;

        /// Outro: bütün gövde bu kadar birim aşağı çizilir.
        public float Sink;
        /// Outro: tüp yarıçap çarpanı.
        public float Thickness = 1f;
        /// Outro: kafayı DragonHeadRig taşır.
        public bool HeadLocked;

        public Transform Root { get; private set; }
        public float HeadP { get; private set; }

        public DragonBodyView(Transform parent, ModelSlot head)
        {
            var go = Objects.Create("dragon_body", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = tube.Mesh;
            go.GetComponent<MeshRenderer>().sharedMaterials = Mats.KnitSet();
            Root = go.transform;
            this.head = head;
        }

        public void SetBody(Body value)
        {
            body = value;
            gaps.Clear();
            Sink = 0f;
            Thickness = 1f;
            HeadLocked = false;
        }

        public int GapCount() { return gaps.Count; }
        public int RingCount() { return rings.Count; }
        public TubeRing RingAt(int i) { return rings[i]; }
        public TubeMesh Tube() { return tube; }

        /// Yeni boşluk j < w.J birimlerini iter. Daha eski ve daha aşağıdaki boşluklar bir indeks yukarı kayar.
        public void OnWound(Wound w)
        {
            for (int i = 0; i < gaps.Count; i++) if (w.J < gaps[i].J) gaps[i].J--;
            gaps.Add(new Gap { J = w.J, T = 0f });
        }

        public void Tick(float dt)
        {
            if (body == null) return;
            for (int i = gaps.Count - 1; i >= 0; i--)
            {
                gaps[i].T += dt;
                if (gaps[i].T >= GapSeconds) gaps.RemoveAt(i);
            }
            Rebuild();
        }

        public float VisualP(int j)
        {
            float p = body.H - j - Sink;
            for (int i = 0; i < gaps.Count; i++) if (j < gaps[i].J) p += Remaining(gaps[i]);
            return p;
        }

        static float Remaining(Gap g)
        {
            float k = Mathf.Clamp01(g.T / GapSeconds);
            return 1f - k * k * (3f - 2f * k);
        }

        float NeckAt(int j)
        {
            float neck = 1f;
            for (int i = 0; i < gaps.Count; i++)
                if (gaps[i].J - 1 == j) neck = Mathf.Min(neck, 1f - GapNeck * Remaining(gaps[i]));
            return neck;
        }

        void Rebuild()
        {
            unitP.Clear();
            unitSub.Clear();
            unitNeck.Clear();
            int j = 0;
            bool done = false;
            for (int k = 0; k < body.SegmentCount() && !done; k++)
            {
                var seg = body.SegmentAt(k);
                for (int u = 0; u < seg.Length; u++, j++)
                {
                    float p = VisualP(j);
                    if (p < VisibleFromS) { done = true; break; }
                    bool open = Sink <= 0f && Helix.IsOpen(body.H - j);
                    unitP.Add(p);
                    unitSub.Add(seg.Color * 2 + (open ? 1 : 0));
                    unitNeck.Add(NeckAt(j));
                }
            }

            rings.Clear();
            float radius = HelixGeometry.TubeRadius * Thickness;
            for (int i = unitP.Count - 1; i >= 0; i--)
            {
                rings.Add(new TubeRing(unitP[i] - 0.5f, radius * unitNeck[i], unitSub[i]));
                rings.Add(new TubeRing(unitP[i], radius, unitSub[i]));
            }
            if (unitP.Count > 0)
            {
                HeadP = unitP[0] + 0.5f;
                rings.Add(new TubeRing(HeadP, radius, unitSub[0]));
            }
            tube.Build(rings);

            if (HeadLocked || head == null || unitP.Count == 0) return;
            head.transform.localPosition = HelixGeometry.Point(HeadP);
            head.transform.localRotation = Quaternion.LookRotation(HelixGeometry.Tangent(HeadP), Vector3.up);
        }
    }
}
```

- [ ] **Step 4: DragonHeadRig**

`Runtime/Dragon/DragonHeadRig.cs`:
```csharp
using System;
using UnityEngine;

namespace DragonTower
{
    /// Kafa animasyonları; yalnızca ModelSlot düğüm adlarına (jaw) bağlı.
    public sealed class DragonHeadRig
    {
        const float JawOpenDegrees = 35f;

        readonly ModelSlot slot;
        readonly Transform jaw;
        Tw roar;

        public DragonHeadRig(ModelSlot slot)
        {
            this.slot = slot;
            jaw = slot.Part("jaw");
        }

        public float JawAngle()
        {
            if (jaw == null) return 0f;
            float x = jaw.localEulerAngles.x;
            return x > 180f ? x - 360f : x;
        }

        public void Roar(float duration)
        {
            if (jaw == null) return;
            if (roar != null) roar.Kill();
            roar = Tween.Run(duration,
                k => jaw.localEulerAngles = new Vector3(Mathf.Sin(k * Mathf.PI) * JawOpenDegrees, 0f, 0f),
                () => jaw.localEulerAngles = Vector3.zero, Ease.Linear);
        }

        /// Kafayı kavisli yolla hedefe taşır ve kameraya çevirir (tepeye kıvrılma outrosu).
        public void ClimbOnto(Vector3 target, float duration, Action done)
        {
            var t = slot.transform;
            Vector3 from = t.localPosition;
            Quaternion fromRot = t.localRotation;
            Quaternion toRot = Quaternion.LookRotation(new Vector3(0f, -0.35f, -1f), Vector3.up);
            Tween.Run(duration, k =>
            {
                t.localPosition = Vector3.Lerp(from, target, k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * 0.6f);
                t.localRotation = Quaternion.Slerp(fromRot, toRot, k);
            }, done, Ease.InOut);
        }
    }
}
```

- [ ] **Step 5: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0.

- [ ] **Step 6: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: her kare kurulan ejderha gövdesi, kapanan sarım boşlukları ve kafa rig'i"
```

---

### Task 10: Makara ve tabla görünümü, dokunma

**Files:**
- Create: `Runtime/Tray/SpoolView.cs`, `Runtime/Tray/TrayView.cs`, `Runtime/Tray/TrayInput.cs`
- Test: `Tests/EditMode/TrayViewTests.cs`

**Interfaces:**
- Consumes: `Session` (`Tray`, `Slots`, `Tap`, `Tick`, `Events`), `GameEvent`, `GameEventType`, `Spool`, `Tray.Columns`, `Tray.Depth`, `Slots.Count`, `TrayLayout`, `Placeholders.Spool`, `Placeholders.SpoolCapY`, `Placeholders.Node`, `Tween`, `Ease`, `Objects`
- Produces:
  - `SpoolView(Transform parent, Spool spool, Vector3 position)`: `const float ThreadMinScale = 0.55f`; `readonly Spool Spool`, `readonly ModelSlot Slot`; `bool Leaving { get; }`; `Vector3 Position()`, `Vector3 CapWorld()`, `Vector3 CenterWorld()`, `float ThreadScale()`, `void UpdateFill()`, `void MoveTo(Vector3 target, float duration, float hop)`, `void Shake()`, `void Leave(Action done)`, `void Destroy()`
  - `TrayView(Transform parent, Session session)`: `const float FlyDuration = 0.3f`, `const float ShiftDuration = 0.2f`; `SpoolView QueueView(int column, int row)`, `SpoolView SlotView(int slot)`, `int LeavingCount()`, `void OnEvent(GameEvent e)`, `void Sync()`, `void CollectVisible(List<SpoolView> into)` (sıra 0–1 + slotlar), `int HitColumn(Camera cam, Vector2 screen)`
  - `TrayInput(TrayView tray, Camera cam)`: `bool Locked` (alan), `event Action<int> Tapped`, `event Action Touched`, `void Tick()`

- [ ] **Step 1: Başarısız tabla görünümü testlerini yaz**

`Tests/EditMode/TrayViewTests.cs`:
```csharp
using System.Collections.Generic;
using NUnit.Framework;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower.Tests
{
    public class TrayViewTests
    {
        Transform root;
        Session session;
        TrayView tray;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            root = Objects.Create("test_root").transform;
            session = new Session(1u, true);
            tray = new TrayView(root, session);
        }

        [TearDown] public void TearDown() { Tween.KillAll(); Object.DestroyImmediate(root.gameObject); }

        void Play()
        {
            foreach (var e in session.Events) tray.OnEvent(e);
        }

        static void AssertNear(Vector3 expected, Vector3 actual)
        {
            Assert.Less((expected - actual).magnitude, 1e-3f, expected + " != " + actual);
        }

        [Test]
        public void BuildsAViewForEveryQueuedSpool()
        {
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < Tray.Depth; row++)
                {
                    var view = tray.QueueView(col, row);
                    Assert.IsNotNull(view);
                    Assert.AreSame(session.Tray.At(col, row), view.Spool);
                    AssertNear(TrayLayout.Queue(col, row), view.Position());
                }
            for (int i = 0; i < Slots.Count; i++) Assert.IsNull(tray.SlotView(i));
        }

        [Test]
        public void PlacedSpoolFliesToSlotAndQueueShiftsForward()
        {
            session.Tap(1);
            Play();
            Tween.Step(1f);
            Assert.AreSame(session.Slots.At(0), tray.SlotView(0).Spool);
            AssertNear(TrayLayout.Slot(0), tray.SlotView(0).Position());
            for (int row = 0; row < Tray.Depth; row++)
            {
                Assert.AreSame(session.Tray.At(1, row), tray.QueueView(1, row).Spool);
                AssertNear(TrayLayout.Queue(1, row), tray.QueueView(1, row).Position());
            }
        }

        [Test]
        public void WindingGrowsThreadOnSlotSpool()
        {
            session.Tap(1);
            Play();
            session.Tick(0.5f);
            Play();
            var view = tray.SlotView(0);
            float fill = 1f - (float)view.Spool.Left / view.Spool.Capacity;
            Assert.AreEqual(Mathf.Lerp(SpoolView.ThreadMinScale, 1f, fill), view.ThreadScale(), 1e-4f);
            Assert.Greater(view.ThreadScale(), SpoolView.ThreadMinScale);
        }

        [Test]
        public void FinishedSpoolLeavesAndIsDestroyed()
        {
            session.Slots.Place(new Spool(0, 2));
            tray.Sync();
            Assert.IsNotNull(tray.SlotView(0));
            session.Tick(0.3f);
            Play();
            Assert.IsNull(tray.SlotView(0));
            Assert.AreEqual(1, tray.LeavingCount());
            Tween.Step(1f);
            Assert.AreEqual(0, tray.LeavingCount());
        }

        [Test]
        public void RejectedTapShakesFrontSpoolAndReturnsHome()
        {
            session.Tap(0); Play();
            session.Tap(1); Play();
            session.Tap(2); Play();
            session.Tap(0); Play();
            Tween.Step(1f);
            session.Tap(2);
            Play();
            Tween.Step(0.025f);
            Assert.Greater((tray.QueueView(2, 0).Position() - TrayLayout.Queue(2, 0)).magnitude, 0.01f, "sallanmıyor");
            Tween.Step(1f);
            AssertNear(TrayLayout.Queue(2, 0), tray.QueueView(2, 0).Position());
        }

        [Test]
        public void SyncRebuildsViewWhenLogicSpoolIsReplaced()
        {
            var replacement = new Spool(4, 8);
            session.Tray.Replace(0, 3, replacement);
            tray.Sync();
            Assert.AreSame(replacement, tray.QueueView(0, 3).Spool);
        }

        [Test]
        public void CollectVisibleSkipsHiddenRows()
        {
            session.Tap(1);
            Play();
            var list = new List<SpoolView>();
            tray.CollectVisible(list);
            Assert.AreEqual(Tray.Columns * 2 + 1, list.Count);
        }

        [Test]
        public void HitColumnFindsFrontSpoolOnScreen()
        {
            var cam = Objects.Create("cam").AddComponent<Camera>();
            cam.transform.SetParent(root, false);
            cam.fieldOfView = WorldBuilder.CameraFov;
            cam.transform.position = WorldBuilder.CameraPosition;
            cam.transform.LookAt(WorldBuilder.CameraTarget);
            for (int col = 0; col < Tray.Columns; col++)
            {
                Vector2 screen = cam.WorldToScreenPoint(tray.QueueView(col, 0).CenterWorld());
                Assert.AreEqual(col, tray.HitColumn(cam, screen));
            }
            Vector2 tower = cam.WorldToScreenPoint(new Vector3(0f, 5f, 0f));
            Assert.AreEqual(-1, tray.HitColumn(cam, tower));
        }
    }
}
```

- [ ] **Step 2: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`TrayView`, `SpoolView` yok).

- [ ] **Step 3: SpoolView**

`Runtime/Tray/SpoolView.cs`:
```csharp
using System;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Tek makaranın görünümü. İplik hacmi (thread) doluluğa göre kalınlaşır.
    public sealed class SpoolView
    {
        public const float ThreadMinScale = 0.55f;

        public readonly Spool Spool;
        public readonly ModelSlot Slot;
        readonly Transform thread;
        Tw move;

        public bool Leaving { get; private set; }

        public SpoolView(Transform parent, Spool spool, Vector3 position)
        {
            Spool = spool;
            Slot = Placeholders.Spool(parent, spool.Color);
            Slot.transform.localPosition = position;
            thread = Slot.Part("thread");
            UpdateFill();
        }

        public Vector3 Position() { return Slot.transform.localPosition; }
        public Vector3 CapWorld() { return Slot.transform.TransformPoint(new Vector3(0f, Placeholders.SpoolCapY, 0f)); }
        public Vector3 CenterWorld() { return Slot.transform.TransformPoint(new Vector3(0f, Placeholders.SpoolCapY * 0.5f, 0f)); }
        public float ThreadScale() { return thread.localScale.x; }

        public void UpdateFill()
        {
            float fill = Spool.Capacity > 0 ? 1f - (float)Spool.Left / Spool.Capacity : 0f;
            float s = Mathf.Lerp(ThreadMinScale, 1f, fill);
            thread.localScale = new Vector3(s, 1f, s);
        }

        public void MoveTo(Vector3 target, float duration, float hop)
        {
            KillMove();
            var t = Slot.transform;
            Vector3 from = t.localPosition;
            move = Tween.Run(duration,
                k => t.localPosition = Vector3.Lerp(from, target, k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * hop),
                null, Ease.InOut);
        }

        /// Reddedilen dokunma: yerinde sağa sola sallanır.
        public void Shake()
        {
            KillMove();
            var t = Slot.transform;
            Vector3 home = t.localPosition;
            move = Tween.Run(0.3f,
                k => t.localPosition = home + Vector3.right * (Mathf.Sin(k * Mathf.PI * 6f) * (1f - k) * 0.08f),
                () => t.localPosition = home, Ease.Linear);
        }

        /// Dolan makara: şişip yukarı süzülür, küçülür ve yok olur.
        public void Leave(Action done)
        {
            Leaving = true;
            KillMove();
            var t = Slot.transform;
            Vector3 from = t.localPosition;
            move = Tween.Run(0.35f, k =>
            {
                t.localPosition = from + Vector3.up * (k * 1.2f);
                t.localScale = Vector3.one * (Mathf.Lerp(1f, 0.1f, k) + 0.3f * Mathf.Sin(k * Mathf.PI));
            }, () =>
            {
                move = null;
                Destroy();
                if (done != null) done();
            }, Ease.In);
        }

        public void Destroy()
        {
            KillMove();
            if (Slot == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(Slot.gameObject);
            else UnityEngine.Object.DestroyImmediate(Slot.gameObject);
        }

        void KillMove()
        {
            if (move != null) move.Kill();
            move = null;
        }
    }
}
```

- [ ] **Step 4: TrayView**

`Runtime/Tray/TrayView.cs`:
```csharp
using System.Collections.Generic;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Tabla ve slot makaralarının görünümü. Olayları animasyona çevirir; Sync görünümü mantıkla eşitler
    /// (SpoolFeeder'ın gizli sıralarda yaptığı değişimler ve yeni itilen makaralar).
    public sealed class TrayView
    {
        public const float FlyDuration = 0.3f;
        public const float ShiftDuration = 0.2f;
        const float HitRadiusWorld = 0.32f;
        const float HitSlack = 1.3f;

        readonly Transform root;
        readonly Session session;
        readonly SpoolView[,] queue = new SpoolView[Tray.Columns, Tray.Depth];
        readonly SpoolView[] slots = new SpoolView[Slots.Count];
        readonly List<SpoolView> leaving = new List<SpoolView>(8);

        public TrayView(Transform parent, Session session)
        {
            root = Placeholders.Node(parent, "spools", Vector3.zero, Vector3.zero);
            this.session = session;
            Sync();
        }

        public SpoolView QueueView(int column, int row) { return queue[column, row]; }
        public SpoolView SlotView(int slot) { return slots[slot]; }
        public int LeavingCount() { return leaving.Count; }

        public void OnEvent(GameEvent e)
        {
            switch (e.Type)
            {
                case GameEventType.SpoolPlaced:
                    Placed(e.Column, e.Slot);
                    break;
                case GameEventType.TapRejected:
                    if (e.Column >= 0 && e.Column < Tray.Columns && queue[e.Column, 0] != null) queue[e.Column, 0].Shake();
                    break;
                case GameEventType.Wound:
                    if (slots[e.Slot] != null) slots[e.Slot].UpdateFill();
                    break;
                case GameEventType.SpoolDone:
                    Done(e.Slot);
                    break;
            }
        }

        void Placed(int column, int slot)
        {
            var view = queue[column, 0];
            for (int row = 0; row < Tray.Depth - 1; row++) queue[column, row] = queue[column, row + 1];
            queue[column, Tray.Depth - 1] = null;
            if (view != null)
            {
                slots[slot] = view;
                view.MoveTo(TrayLayout.Slot(slot), FlyDuration, 0.8f);
            }
            for (int row = 0; row < Tray.Depth; row++)
                if (queue[column, row] != null) queue[column, row].MoveTo(TrayLayout.Queue(column, row), ShiftDuration, 0f);
            Sync();
        }

        void Done(int slot)
        {
            var view = slots[slot];
            slots[slot] = null;
            if (view == null) return;
            leaving.Add(view);
            view.Leave(() => leaving.Remove(view));
        }

        public void Sync()
        {
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < Tray.Depth; row++)
                {
                    var logic = session.Tray.At(col, row);
                    var view = queue[col, row];
                    if (view != null && view.Spool == logic) continue;
                    if (view != null) view.Destroy();
                    queue[col, row] = logic == null ? null : new SpoolView(root, logic, TrayLayout.Queue(col, row));
                }
            for (int i = 0; i < Slots.Count; i++)
            {
                var logic = session.Slots.At(i);
                var view = slots[i];
                if (view != null && view.Spool == logic) continue;
                if (view != null) view.Destroy();
                slots[i] = logic == null ? null : new SpoolView(root, logic, TrayLayout.Slot(i));
            }
        }

        public void CollectVisible(List<SpoolView> into)
        {
            into.Clear();
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < Tray.FirstHiddenRow; row++)
                    if (queue[col, row] != null) into.Add(queue[col, row]);
            for (int i = 0; i < Slots.Count; i++) if (slots[i] != null) into.Add(slots[i]);
        }

        /// Ön sıradaki makaraların ekrana izdüşen dairesi; en yakın isabet.
        public int HitColumn(Camera cam, Vector2 screen)
        {
            int best = -1;
            float bestDistance = float.MaxValue;
            for (int col = 0; col < Tray.Columns; col++)
            {
                var view = queue[col, 0];
                if (view == null) continue;
                Vector3 center = view.CenterWorld();
                Vector2 c = cam.WorldToScreenPoint(center);
                Vector2 edge = cam.WorldToScreenPoint(center + cam.transform.right * HitRadiusWorld);
                float radius = (edge - c).magnitude * HitSlack;
                float d = (screen - c).magnitude;
                if (d <= radius && d < bestDistance)
                {
                    bestDistance = d;
                    best = col;
                }
            }
            return best;
        }
    }
}
```

- [ ] **Step 5: TrayInput**

`Runtime/Tray/TrayInput.cs`:
```csharp
using System;
using UnityEngine;

namespace DragonTower
{
    /// Dokunma → sütun. UnityEngine.Input (Playworks yeni Input System'i desteklemiyor); dokunma fareye çevrilir.
    public sealed class TrayInput
    {
        readonly TrayView tray;
        readonly Camera cam;

        public bool Locked;
        public event Action<int> Tapped;
        public event Action Touched;

        public TrayInput(TrayView tray, Camera cam)
        {
            this.tray = tray;
            this.cam = cam;
        }

        public void Tick()
        {
            if (!Input.GetMouseButtonDown(0)) return;
            if (Touched != null) Touched();
            if (Locked) return;
            int column = tray.HitColumn(cam, Input.mousePosition);
            if (column >= 0 && Tapped != null) Tapped(column);
        }
    }
}
```

- [ ] **Step 6: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0. `HitColumnFindsFrontSpoolOnScreen` düşerse batchmode kamerasının piksel boyutunu log'a yaz (`cam.pixelWidth`, `cam.pixelHeight`); 0 ise testte `cam.targetTexture = new RenderTexture(1080, 1920, 16)` ata.

- [ ] **Step 7: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: makara ve tabla görünümü, slota uçuş, dolup kalkma ve dokunma"
```

---

### Task 11: Uçan iplik efekti

**Files:**
- Create: `Runtime/Fx/ThreadFx.cs`
- Test: `Tests/EditMode/ThreadFxTests.cs`

**Interfaces:**
- Consumes: `Objects`, `Mats.Solid`, `Palette.Yarn`
- Produces: `ThreadFx(Transform parent, Camera cam)`: `const int PoolSize = 16`, `const int Points = 12`, `const float Duration = 0.3f`; `void Spawn(Vector3 from, Vector3 to, int color)`, `void Tick(float dt)`, `int ActiveCount()`, `Mesh MeshAt(int i)`

- [ ] **Step 1: Başarısız efekt testlerini yaz**

`Tests/EditMode/ThreadFxTests.cs`:
```csharp
using NUnit.Framework;
using UnityEngine;

namespace DragonTower.Tests
{
    public class ThreadFxTests
    {
        Transform root;
        ThreadFx fx;

        [SetUp]
        public void SetUp()
        {
            root = Objects.Create("test_root").transform;
            fx = new ThreadFx(root, null);
        }

        [TearDown] public void TearDown() { Object.DestroyImmediate(root.gameObject); }

        [Test]
        public void SpawnStartsAtSourceAndExpires()
        {
            var from = new Vector3(1f, 3f, -1f);
            fx.Spawn(from, new Vector3(0f, 0.5f, -3.4f), 2);
            Assert.AreEqual(1, fx.ActiveCount());
            var verts = fx.MeshAt(0).vertices;
            Assert.AreEqual(ThreadFx.Points * 2, verts.Length);
            Assert.Less(((verts[0] + verts[1]) * 0.5f - from).magnitude, 1e-3f);

            fx.Tick(ThreadFx.Duration * 0.5f);
            Assert.AreEqual(1, fx.ActiveCount());
            fx.Tick(ThreadFx.Duration);
            Assert.AreEqual(0, fx.ActiveCount());
        }

        [Test]
        public void StrandReachesTargetMidway()
        {
            var to = new Vector3(0f, 0.5f, -3.4f);
            fx.Spawn(new Vector3(1f, 3f, -1f), to, 0);
            fx.Tick(ThreadFx.Duration * 0.7f); // uç 1.12 → 1'e kırpılır
            var verts = fx.MeshAt(0).vertices;
            int last = ThreadFx.Points * 2 - 2;
            Assert.Less(((verts[last] + verts[last + 1]) * 0.5f - to).magnitude, 1e-3f);
        }

        [Test]
        public void PoolIsReusedWhenExhausted()
        {
            for (int i = 0; i < ThreadFx.PoolSize + 5; i++) fx.Spawn(Vector3.zero, Vector3.one, i % 5);
            Assert.AreEqual(ThreadFx.PoolSize, fx.ActiveCount());
        }
    }
}
```

- [ ] **Step 2: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`ThreadFx` yok).

- [ ] **Step 3: ThreadFx**

`Runtime/Fx/ThreadFx.cs`:
```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DragonTower
{
    /// Sarılan birimden makaraya uçan iplik: yukarı kavisli bezier boyunca kameraya dönük şerit.
    /// Uç 0.19 sn'de makaraya varır, kuyruk arkasından toplanır. ParticleSystem yok: havuzlu mesh.
    public sealed class ThreadFx
    {
        public const int PoolSize = 16;
        public const int Points = 12;
        public const float Duration = 0.3f;
        const float Width = 0.05f;
        const float Arc = 1.2f;

        sealed class Strand
        {
            public GameObject Go;
            public Mesh Mesh;
            public MeshRenderer Renderer;
            public Vector3[] Verts;
            public Vector3 From, To;
            public float Age;
            public bool Alive;
        }

        readonly List<Strand> strands = new List<Strand>(PoolSize);
        readonly Camera cam;
        int next;

        public ThreadFx(Transform parent, Camera cam)
        {
            this.cam = cam;
            var tris = new int[(Points - 1) * 12];
            for (int i = 0; i < Points - 1; i++)
            {
                int a = i * 2, o = i * 12;
                // İki yüzlü: şerit hangi yöne dönerse dönsün görünür.
                tris[o] = a; tris[o + 1] = a + 2; tris[o + 2] = a + 1;
                tris[o + 3] = a + 1; tris[o + 4] = a + 2; tris[o + 5] = a + 3;
                tris[o + 6] = a; tris[o + 7] = a + 1; tris[o + 8] = a + 2;
                tris[o + 9] = a + 1; tris[o + 10] = a + 3; tris[o + 11] = a + 2;
            }
            for (int i = 0; i < PoolSize; i++)
            {
                var go = Objects.Create("thread_" + i, typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(parent, false);
                var s = new Strand { Go = go, Mesh = new Mesh { name = "thread" }, Verts = new Vector3[Points * 2] };
                s.Mesh.vertices = s.Verts;
                s.Mesh.triangles = tris;
                go.GetComponent<MeshFilter>().sharedMesh = s.Mesh;
                s.Renderer = go.GetComponent<MeshRenderer>();
                s.Renderer.shadowCastingMode = ShadowCastingMode.Off;
                s.Renderer.receiveShadows = false;
                go.SetActive(false);
                strands.Add(s);
            }
        }

        public int ActiveCount()
        {
            int n = 0;
            for (int i = 0; i < strands.Count; i++) if (strands[i].Alive) n++;
            return n;
        }

        public Mesh MeshAt(int i) { return strands[i].Mesh; }

        public void Spawn(Vector3 from, Vector3 to, int color)
        {
            Strand s = null;
            for (int i = 0; i < strands.Count && s == null; i++) if (!strands[i].Alive) s = strands[i];
            if (s == null)
            {
                s = strands[next];
                next = (next + 1) % PoolSize;
            }
            s.From = from;
            s.To = to;
            s.Age = 0f;
            s.Alive = true;
            s.Renderer.sharedMaterial = Mats.Solid(Palette.Yarn[color], 0.2f);
            s.Go.SetActive(true);
            Rebuild(s);
        }

        public void Tick(float dt)
        {
            for (int i = 0; i < strands.Count; i++)
            {
                var s = strands[i];
                if (!s.Alive) continue;
                s.Age += dt;
                if (s.Age >= Duration)
                {
                    s.Alive = false;
                    s.Go.SetActive(false);
                    continue;
                }
                Rebuild(s);
            }
        }

        void Rebuild(Strand s)
        {
            float k = s.Age / Duration;
            float head = Mathf.Min(1f, k * 1.6f);
            float tail = Mathf.Max(0f, k * 1.6f - 0.6f);
            Vector3 control = (s.From + s.To) * 0.5f + Vector3.up * Arc;
            Vector3 view = cam != null ? cam.transform.forward : Vector3.forward;
            for (int i = 0; i < Points; i++)
            {
                float t = Mathf.Lerp(tail, head, (float)i / (Points - 1));
                float u = 1f - t;
                Vector3 p = u * u * s.From + 2f * u * t * control + t * t * s.To;
                Vector3 tangent = 2f * u * (control - s.From) + 2f * t * (s.To - control);
                Vector3 side = Vector3.Cross(tangent, view);
                side = side.sqrMagnitude > 1e-8f ? side.normalized * (Width * 0.5f) : Vector3.right * (Width * 0.5f);
                // Uç ve kuyruk sıfır genişlik değil: ince ama görünür (0.5 → 1 → 0.5).
                float taper = 0.5f + 0.5f * Mathf.Sin((float)i / (Points - 1) * Mathf.PI);
                s.Verts[i * 2] = p - side * taper;
                s.Verts[i * 2 + 1] = p + side * taper;
            }
            s.Mesh.vertices = s.Verts;
            s.Mesh.RecalculateNormals();
            s.Mesh.RecalculateBounds();
        }
    }
}
```

- [ ] **Step 4: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0.

- [ ] **Step 5: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: gövdeden makaraya uçan iplik efekti"
```

---

### Task 12: HUD

**Files:**
- Create: `Runtime/UI/Hud.cs`
- Test: `Tests/EditMode/HudTests.cs`

**Interfaces:**
- Consumes: `UiSprites.Rounded`, `UiSprites.Hand`, `Objects`, `Tween`, `Ease`, `Palette`
- Produces: `Hud(Camera camera)`: `const int LabelPool = 12`; `GameObject Root`, `float DangerFill`, `bool HandVisible`, `bool BannerVisible`, `bool RetryVisible`, `bool EndCardVisible`, `string TimerText`, `Vector2 HandPoint` (hepsi get); `static string FormatTime(float seconds)`, `void SetTimer(float)`, `void SetDanger(float)`, `void ShowBanner(string)`, `void HideBanner()`, `void ShowHand(Vector2 screen)`, `void UpdateHand(Vector2 screen)`, `void HideHand()`, `void BeginLabels()`, `void AddLabel(Vector3 world, int number)`, `void EndLabels()`, `int VisibleLabels()`, `string LabelText(int i)`, `Button RetryButton()`, `Button CtaButton()`, `void ShowRetry(Action onRetry)`, `void ShowEndCard(bool won, Action onCta)`, `string EndSubtitle()`, `void Tick(float dt)`

- [ ] **Step 1: Başarısız HUD testlerini yaz**

`Tests/EditMode/HudTests.cs`:
```csharp
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DragonTower.Tests
{
    public class HudTests
    {
        GameObject camGo;
        Hud hud;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            camGo = Objects.Create("cam");
            var cam = camGo.AddComponent<Camera>();
            cam.transform.position = WorldBuilder.CameraPosition;
            cam.transform.LookAt(WorldBuilder.CameraTarget);
            hud = new Hud(cam);
        }

        [TearDown]
        public void TearDown()
        {
            Tween.KillAll();
            Object.DestroyImmediate(hud.Root);
            Object.DestroyImmediate(camGo);
#pragma warning disable 0618
            foreach (var es in Object.FindObjectsOfType<EventSystem>()) Object.DestroyImmediate(es.gameObject);
#pragma warning restore 0618
        }

        [Test]
        public void FormatsTimeRoundingUp()
        {
            Assert.AreEqual("0:45", Hud.FormatTime(45f));
            Assert.AreEqual("0:45", Hud.FormatTime(44.2f));
            Assert.AreEqual("0:10", Hud.FormatTime(9.5f));
            Assert.AreEqual("0:00", Hud.FormatTime(0f));
            hud.SetTimer(12.3f);
            Assert.AreEqual("0:13", hud.TimerText);
        }

        [Test]
        public void DangerIsClamped()
        {
            hud.SetDanger(1.5f);
            Assert.AreEqual(1f, hud.DangerFill, 1e-4f);
            hud.SetDanger(-1f);
            Assert.AreEqual(0f, hud.DangerFill, 1e-4f);
        }

        [Test]
        public void LabelsAreReusedAndExtrasHidden()
        {
            hud.BeginLabels();
            hud.AddLabel(new Vector3(0f, 0.5f, -4f), 9);
            hud.AddLabel(new Vector3(0.9f, 0.5f, -4f), 12);
            hud.AddLabel(new Vector3(-0.9f, 0.5f, -4f), 23);
            hud.EndLabels();
            Assert.AreEqual(3, hud.VisibleLabels());
            Assert.AreEqual("12", hud.LabelText(1));

            hud.BeginLabels();
            hud.AddLabel(Vector3.zero, 5);
            hud.EndLabels();
            Assert.AreEqual(1, hud.VisibleLabels());
            Assert.AreEqual("5", hud.LabelText(0));
        }

        [Test]
        public void BannerAndHandToggle()
        {
            hud.ShowBanner("TAP A SPOOL!");
            Assert.IsTrue(hud.BannerVisible);
            hud.HideBanner();
            Assert.IsFalse(hud.BannerVisible);

            hud.ShowHand(new Vector2(100f, 200f));
            Assert.IsTrue(hud.HandVisible);
            hud.Tick(0.1f);
            hud.HideHand();
            Assert.IsFalse(hud.HandVisible);
        }

        [Test]
        public void RetryButtonHidesPromptAndCallsBack()
        {
            bool called = false;
            hud.ShowRetry(() => called = true);
            Assert.IsTrue(hud.RetryVisible);
            hud.RetryButton().onClick.Invoke();
            Assert.IsTrue(called);
            Assert.IsFalse(hud.RetryVisible);
        }

        [Test]
        public void EndCardHidesPromptsAndWiresCta()
        {
            bool cta = false;
            hud.ShowHand(Vector2.zero);
            hud.ShowBanner("TAP A SPOOL!");
            hud.ShowEndCard(true, () => cta = true);
            Assert.IsTrue(hud.EndCardVisible);
            Assert.IsFalse(hud.HandVisible);
            Assert.IsFalse(hud.BannerVisible);
            Assert.AreEqual("THE TOWER HOLDS!", hud.EndSubtitle());
            hud.CtaButton().onClick.Invoke();
            Assert.IsTrue(cta);

            hud.ShowEndCard(false, () => { });
            Assert.AreEqual("SO CLOSE!", hud.EndSubtitle());
        }
    }
}
```

- [ ] **Step 2: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`Hud` yok).

- [ ] **Step 3: Hud**

`Runtime/UI/Hud.cs`:
```csharp
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DragonTower
{
    /// uGUI HUD: üst hap (sayaç + tehlike barı), tutorial bannerı, dokunma eli, makara sayıları, retry, end card.
    /// Görseller prosedürel (UiSprites). Font Resources'tan: Playworks'te GetBuiltinResource uygulanmamış.
    public sealed class Hud
    {
        public const int LabelPool = 12;
        const float BarInner = 300f;
        const float BarInset = 14f;
        const float BarFillH = 44f;

        sealed class LabelItem
        {
            public RectTransform Rect;
            public Text Text;
        }

        public GameObject Root { get; private set; }
        public float DangerFill { get; private set; }
        public bool HandVisible { get { return hand.gameObject.activeSelf; } }
        public bool BannerVisible { get { return bannerRoot.activeSelf; } }
        public bool RetryVisible { get { return retry.activeSelf; } }
        public bool EndCardVisible { get { return endCard.activeSelf; } }
        public string TimerText { get { return timer.text; } }
        public Vector2 HandPoint { get { return handPoint; } }

        readonly Camera worldCamera;
        readonly Font font;
        readonly CanvasScaler scaler;
        readonly RectTransform safe;
        readonly Text timer, banner;
        readonly RectTransform barFill;
        readonly Image barFillImage;
        readonly GameObject bannerRoot, retry, endCard;
        readonly RectTransform hand;
        readonly List<LabelItem> labels = new List<LabelItem>(LabelPool);
        // Kurulumda saklanır: Playworks'te transform.Find düz Transform döndürüyor, RectTransform cast'i patlıyor.
        Button retryButton, ctaButton;
        RectTransform retryRect, ctaRect, endPanel;
        Text endSubtitle;
        Rect lastSafe;
        int lastScreenW, lastScreenH, labelsUsed;
        Vector2 handPoint;
        float handTime;

        public Hud(Camera camera)
        {
            worldCamera = camera;
            font = Resources.Load<Font>("Fonts/Fredoka-Bold");
            EnsureEventSystem();

            Root = Objects.Create("hud");
            var canvas = Root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            scaler = Root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            // Playworks'te koddan eklenen Canvas'ın referencePixelsPerUnit'i 0 kalıyor: 9-slice kenarları çöker.
            scaler.referencePixelsPerUnit = 100f;
            canvas.referencePixelsPerUnit = 100f;
            ApplyOrientation();
            Root.AddComponent<GraphicRaycaster>();

            safe = NewRect("safe", Root.transform);
            Stretch(safe);

            var pill = Panel("pill", safe, UiSprites.Rounded, Palette.UiCream, new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(760f, 130f));
            var timerBox = NewRect("timer_box", pill);
            timerBox.anchoredPosition = new Vector2(-210f, 0f);
            timerBox.sizeDelta = new Vector2(260f, 120f);
            timer = MakeText("timer", timerBox, "0:45", 88, Palette.UiBrown);
            var bar = Panel("danger_bar", pill, UiSprites.Rounded, new Color(0.35f, 0.22f, 0.24f), new Vector2(0.5f, 0.5f), new Vector2(140f, 0f), new Vector2(BarInner + BarInset * 2f, 72f));
            barFill = Panel("fill", bar, UiSprites.Rounded, Palette.DangerLow, new Vector2(0f, 0.5f), new Vector2(BarInset, 0f), new Vector2(BarInner, BarFillH));
            barFill.pivot = new Vector2(0f, 0.5f);
            barFillImage = barFill.GetComponent<Image>();

            var bannerRect = Panel("banner", safe, UiSprites.Rounded, Palette.UiCream, new Vector2(0.5f, 1f), new Vector2(0f, -300f), new Vector2(760f, 130f));
            bannerRoot = bannerRect.gameObject;
            banner = MakeText("text", bannerRect, "TAP A SPOOL!", 70, Palette.UiBrown);
            bannerRoot.SetActive(false);

            for (int i = 0; i < LabelPool; i++)
            {
                var r = NewRect("spool_label", safe);
                r.sizeDelta = new Vector2(160f, 100f);
                var t = MakeText("text", r, "", 64, Color.white);
                var outline = t.gameObject.AddComponent<Outline>();
                outline.effectDistance = new Vector2(4f, -4f);
                outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
                r.gameObject.SetActive(false);
                labels.Add(new LabelItem { Rect = r, Text = t });
            }

            hand = Panel("hand", safe, UiSprites.Hand, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, 188f));
            hand.pivot = new Vector2(0.5f, 0.85f); // parmak ucu işaret edilen noktada
            hand.gameObject.AddComponent<Outline>().effectDistance = new Vector2(3f, -3f);
            hand.GetComponent<Image>().raycastTarget = false;
            hand.gameObject.SetActive(false);

            retry = BuildRetry();
            endCard = BuildEndCard();
            ApplySafeArea();
        }

        public static string FormatTime(float seconds)
        {
            int s = Mathf.Max(0, Mathf.CeilToInt(seconds - 1e-3f));
            return (s / 60) + ":" + (s % 60).ToString("00");
        }

        public void SetTimer(float seconds) { timer.text = FormatTime(seconds); }

        public void SetDanger(float danger)
        {
            DangerFill = Mathf.Clamp01(danger);
            barFill.sizeDelta = new Vector2(Mathf.Max(BarFillH, BarInner * DangerFill), BarFillH);
            barFillImage.color = Color.Lerp(Palette.DangerLow, Palette.DangerHigh, DangerFill);
            barFill.gameObject.SetActive(DangerFill > 0.001f);
        }

        public void ShowBanner(string text) { banner.text = text; bannerRoot.SetActive(true); }
        public void HideBanner() { bannerRoot.SetActive(false); }

        public void ShowHand(Vector2 screen)
        {
            UpdateHand(screen);
            handTime = 0f;
            hand.gameObject.SetActive(true);
        }

        public void UpdateHand(Vector2 screen)
        {
            handPoint = ScreenToLocal(screen);
            hand.anchoredPosition = handPoint;
        }

        public void HideHand() { hand.gameObject.SetActive(false); }

        public void BeginLabels() { labelsUsed = 0; }

        public void AddLabel(Vector3 world, int number)
        {
            if (labelsUsed >= labels.Count) return;
            var item = labels[labelsUsed++];
            item.Text.text = number.ToString();
            item.Rect.anchoredPosition = ScreenToLocal(worldCamera.WorldToScreenPoint(world));
            if (!item.Rect.gameObject.activeSelf) item.Rect.gameObject.SetActive(true);
        }

        public void EndLabels()
        {
            for (int i = labelsUsed; i < labels.Count; i++)
                if (labels[i].Rect.gameObject.activeSelf) labels[i].Rect.gameObject.SetActive(false);
        }

        public int VisibleLabels()
        {
            int n = 0;
            for (int i = 0; i < labels.Count; i++) if (labels[i].Rect.gameObject.activeSelf) n++;
            return n;
        }

        public string LabelText(int i) { return labels[i].Text.text; }
        public Button RetryButton() { return retryButton; }
        public Button CtaButton() { return ctaButton; }
        public string EndSubtitle() { return endSubtitle.text; }

        public void ShowRetry(Action onRetry)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(() => { retry.SetActive(false); onRetry(); });
            retry.SetActive(true);
            Pulse(retryRect);
        }

        public void ShowEndCard(bool won, Action onCta)
        {
            HideHand();
            HideBanner();
            retry.SetActive(false);
            endSubtitle.text = won ? "THE TOWER HOLDS!" : "SO CLOSE!";
            ctaButton.onClick.RemoveAllListeners();
            ctaButton.onClick.AddListener(() => onCta());
            endCard.SetActive(true);
            Tween.Run(0.45f, k => endPanel.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, k), null, Ease.OutBack);
            Pulse(ctaRect);
        }

        public void Tick(float dt)
        {
            if (Screen.width != lastScreenW || Screen.height != lastScreenH) ApplyOrientation();
            if (Screen.safeArea != lastSafe) ApplySafeArea();
            if (!hand.gameObject.activeSelf) return;
            // Dokunma animasyonu: bas (0–0.25), bekle, bırak (0.5–0.75), bekle.
            handTime = (handTime + dt) % 1f;
            float press = handTime < 0.25f ? handTime / 0.25f : (handTime < 0.5f ? 1f : (handTime < 0.75f ? 1f - (handTime - 0.5f) / 0.25f : 0f));
            hand.localScale = Vector3.one * (1f - 0.15f * press);
            hand.anchoredPosition = handPoint + new Vector2(0f, -18f * press);
        }

        void Pulse(RectTransform rect)
        {
            Tween.Run(1.2f, k => { if (rect != null) rect.localScale = Vector3.one * (1f + Mathf.Sin(k * Mathf.PI * 2f) * 0.04f); },
                () => { if (rect != null && rect.gameObject.activeInHierarchy) Pulse(rect); else if (rect != null) rect.localScale = Vector3.one; },
                Ease.Linear);
        }

        GameObject BuildRetry()
        {
            var root = NewRect("retry", safe);
            Stretch(root);
            root.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.45f);
            retryRect = MakeButton(root, "retry_button", "TRY AGAIN", Palette.Yarn[4], Vector2.zero);
            retryButton = retryRect.GetComponent<Button>();
            root.gameObject.SetActive(false);
            return root.gameObject;
        }

        GameObject BuildEndCard()
        {
            var root = NewRect("endcard", safe);
            Stretch(root);
            root.gameObject.AddComponent<Image>().color = new Color(0.05f, 0.03f, 0.15f, 0.6f);
            endPanel = Panel("panel", root, UiSprites.Rounded, Palette.UiCream, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(920f, 980f));
            var titleRect = NewRect("title", endPanel);
            titleRect.anchoredPosition = new Vector2(0f, 270f);
            titleRect.sizeDelta = new Vector2(880f, 220f);
            var title = MakeText("text", titleRect, "DRAGON TOWER", 120, Palette.Dragon);
            title.gameObject.AddComponent<Outline>().effectDistance = new Vector2(6f, -6f);
            var subRect = NewRect("subtitle", endPanel);
            subRect.anchoredPosition = new Vector2(0f, 60f);
            subRect.sizeDelta = new Vector2(880f, 120f);
            endSubtitle = MakeText("text", subRect, "", 70, Palette.UiBrown);
            ctaRect = MakeButton(endPanel, "cta", "PLAY NOW", Palette.Yarn[0], new Vector2(0f, -230f));
            ctaButton = ctaRect.GetComponent<Button>();
            root.gameObject.SetActive(false);
            return root.gameObject;
        }

        RectTransform MakeButton(RectTransform parent, string name, string text, Color color, Vector2 pos)
        {
            var rect = Panel(name, parent, UiSprites.Rounded, color, new Vector2(0.5f, 0.5f), pos, new Vector2(660f, 180f));
            rect.gameObject.AddComponent<Button>().targetGraphic = rect.GetComponent<Image>();
            var label = MakeText("label", rect, text, 84, Color.white);
            label.gameObject.AddComponent<Outline>().effectDistance = new Vector2(3f, -3f);
            return rect;
        }

        /// Dikeyde genişliğe, yatayda yüksekliğe göre ölçekle.
        void ApplyOrientation()
        {
            lastScreenW = Screen.width;
            lastScreenH = Screen.height;
            scaler.matchWidthOrHeight = Screen.width > Screen.height ? 1f : 0f;
        }

        void ApplySafeArea()
        {
            lastSafe = Screen.safeArea;
            if (Screen.width <= 0 || Screen.height <= 0) return;
            safe.anchorMin = new Vector2(lastSafe.xMin / Screen.width, lastSafe.yMin / Screen.height);
            safe.anchorMax = new Vector2(lastSafe.xMax / Screen.width, lastSafe.yMax / Screen.height);
        }

        Vector2 ScreenToLocal(Vector2 screen)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(safe, screen, null, out local);
            return local;
        }

        static void EnsureEventSystem()
        {
            // Playworks'ün UnityEngine'inde FindFirstObjectByType yok; Unity 6 eskisini obsolete sayar.
#pragma warning disable 0618
            if (UnityEngine.Object.FindObjectOfType<EventSystem>() != null) return;
#pragma warning restore 0618
            var go = Objects.Create("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = Objects.Create(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var r = (RectTransform)go.transform;
            // Playworks'te yeni RectTransform'un varsayılan anchor/pivot'u (0.5, 0.5) değil; açıkça ortala.
            r.anchorMin = new Vector2(0.5f, 0.5f);
            r.anchorMax = new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0.5f, 0.5f);
            return r;
        }

        static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }

        static RectTransform Panel(string name, Transform parent, Sprite sprite, Color color, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var r = NewRect(name, parent);
            r.anchorMin = anchor;
            r.anchorMax = anchor;
            r.anchoredPosition = pos;
            r.sizeDelta = size;
            var img = r.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sprite.border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            return r;
        }

        Text MakeText(string name, Transform parent, string text, int size, Color color)
        {
            var r = NewRect(name, parent);
            Stretch(r);
            var t = r.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontStyle = FontStyle.Normal; // Fredoka-Bold zaten kalın
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.color = color;
            t.text = text;
            t.raycastTarget = false;
            return t;
        }
    }
}
```

- [ ] **Step 4: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0.

- [ ] **Step 5: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: HUD — sayaç, tehlike barı, makara sayıları, dokunma eli, retry ve end card"
```

---

### Task 13: GameRoot — oturum, reklam akışı, ipucu ve outrolar

**Files:**
- Create: `Runtime/Game/GameRoot.cs`
- Test: `Tests/EditMode/GameRootTests.cs`

**Interfaces:**
- Consumes: `AdFlow`, `AdRules`, `AdState`, `Session`, `TutorialSetup.HintColumn`, `GameEvent`, `WorldBuilder.Build`, `World`, `DragonBodyView`, `DragonHeadRig`, `TrayView`, `SpoolView`, `TrayInput`, `ThreadFx`, `Hud`, `HelixGeometry`, `TowerView.CapTopY`, `PlayworksBridge`, `Tween`, `Ease`
- Produces: `GameRoot : MonoBehaviour`: `const uint Seed = 20260915u`; `AdFlow Flow`, `Session Session`, `World World`, `DragonBodyView BodyView`, `TrayView TrayView`, `Hud Hud` (get); `void Boot()`, `void Step(float rawDt)`, `bool Tap(int column)`, `void Retry()`

- [ ] **Step 1: Başarısız GameRoot testlerini yaz**

`Tests/EditMode/GameRootTests.cs`:
```csharp
using NUnit.Framework;
using DragonTower.Logic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DragonTower.Tests
{
    public class GameRootTests
    {
        const float Dt = 0.05f;
        GameObject go;
        GameRoot root;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            go = new GameObject("GameRoot");
            root = go.AddComponent<GameRoot>();
            root.Boot();
        }

        [TearDown]
        public void TearDown()
        {
            Tween.KillAll();
            if (root.Hud != null) Object.DestroyImmediate(root.Hud.Root);
            Object.DestroyImmediate(go);
#pragma warning disable 0618
            foreach (var es in Object.FindObjectsOfType<EventSystem>()) Object.DestroyImmediate(es.gameObject);
#pragma warning restore 0618
        }

        void Run(float seconds)
        {
            for (float t = 0f; t < seconds; t += Dt) root.Step(Dt);
        }

        [Test]
        public void BootStartsTutorialWithBannerHandAndLabels()
        {
            Assert.AreEqual(AdState.Tutorial, root.Flow.State);
            root.Step(Dt);
            Assert.IsTrue(root.Hud.BannerVisible);
            Assert.IsTrue(root.Hud.HandVisible);
            Assert.AreEqual(Tray.Columns * 2, root.Hud.VisibleLabels());
            Assert.IsTrue(root.Session.Climb.Paused);
        }

        [Test]
        public void TappingHintColumnStartsRoundAndWinds()
        {
            Assert.IsTrue(root.Tap(TutorialSetup.HintColumn));
            Assert.AreEqual(AdState.Playing, root.Flow.State);
            Assert.IsFalse(root.Session.Climb.Paused);
            Assert.IsFalse(root.Hud.BannerVisible);
            Assert.IsFalse(root.Hud.HandVisible);
            Run(0.75f);
            Assert.IsNotNull(root.TrayView.SlotView(0));
            Assert.Less(root.Session.Slots.At(0).Left, 12);
            Assert.AreEqual(Tray.Columns * 2 + 1, root.Hud.VisibleLabels());
        }

        [Test]
        public void IdleHintWaitsThreeSeconds()
        {
            root.Tap(TutorialSetup.HintColumn);
            Run(2.5f);
            Assert.IsFalse(root.Hud.HandVisible);
            Run(1f);
            Assert.AreEqual(root.Session.HintColumn() >= 0, root.Hud.HandVisible);
        }

        [Test]
        public void ReachingTopLosesThenRetryRebuildsSession()
        {
            root.Tap(TutorialSetup.HintColumn);
            root.Session.Body.Advance(61f); // tam 200'de aynı karedeki sarım kafayı tepenin altına indirebilir
            root.Step(Dt);
            Assert.AreEqual(AdState.Lost, root.Flow.State);
            Run(AdRules.OutroSeconds + 0.3f);
            Assert.AreEqual(AdState.RetryPrompt, root.Flow.State);
            Assert.IsTrue(root.Hud.RetryVisible);

            root.Retry();
            Assert.AreEqual(AdState.Playing, root.Flow.State);
            Assert.IsTrue(root.Flow.RetryUsed);
            Assert.AreEqual(140f, root.Session.Body.H, 1e-3f);
            Assert.IsFalse(root.Session.Climb.Paused);
        }

        [Test]
        public void JammedSlotsLose()
        {
            root.Flow.OnFirstMove();
            root.Session.Climb.Paused = true; // gövde kıpırdamasın: açık yeşil hiç oluşmasın
            for (int i = 0; i < Slots.Count; i++) root.Session.Slots.Place(new Spool(4, 10));
            root.TrayView.Sync();
            Run(3.3f);
            Assert.AreEqual(AdState.Lost, root.Flow.State);
        }

        [Test]
        public void SurvivingRoundWinsAndShowsEndCard()
        {
            root.Tap(TutorialSetup.HintColumn);
            for (int i = 0; i < 1200 && root.Flow.State == AdState.Playing; i++)
            {
                root.Session.Body.Advance(140f - root.Session.Body.H);
                root.Step(Dt);
            }
            Assert.AreEqual(AdState.Won, root.Flow.State);
            Run(AdRules.OutroSeconds + 0.3f);
            Assert.AreEqual(AdState.EndCard, root.Flow.State);
            Assert.IsTrue(root.Flow.Won);
            Assert.IsTrue(root.Hud.EndCardVisible);
            Assert.AreEqual(0, root.Hud.VisibleLabels());
        }

        [Test]
        public void HardCapShowsEndCardEvenWhenIdle()
        {
            Run(AdRules.HardCapSeconds + 0.5f);
            Assert.AreEqual(AdState.EndCard, root.Flow.State);
            Assert.IsFalse(root.Flow.Won);
        }
    }
}
```

- [ ] **Step 2: Testleri koştur, derleme hatasıyla düştüğünü gör**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit `6` (`GameRoot` yok).

- [ ] **Step 3: GameRoot**

`Runtime/Game/GameRoot.cs`:
```csharp
using System.Collections.Generic;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Tek zaman kaynağı: oturum, görünümler, reklam akışı ve Playworks çağrıları. Sahnede yalnızca bu ve Key ışığı var.
    public sealed class GameRoot : MonoBehaviour
    {
        public const uint Seed = 20260915u;
        const float HintDelay = 3f;
        const float WinSeconds = 2f;
        const float WinSinkUnits = 170f;
        const float ClimbSeconds = 0.9f;
        const float RoarSeconds = 0.8f;

        public AdFlow Flow { get; private set; }
        public Session Session { get; private set; }
        public World World { get; private set; }
        public DragonBodyView BodyView { get; private set; }
        public TrayView TrayView { get; private set; }
        public Hud Hud { get; private set; }

        TrayInput input;
        ThreadFx thread;
        DragonHeadRig headRig;
        readonly List<SpoolView> labelViews = new List<SpoolView>(12);
        float hintIdle;
        int hintColumn = -1;
        bool booted, paused;

        void Start() { Boot(); }
        void Update() { Step(Time.unscaledDeltaTime); }

        void OnDestroy()
        {
            PlayworksBridge.Paused -= OnPaused;
            PlayworksBridge.Resumed -= OnResumed;
        }

        public void Boot()
        {
            if (booted) return;
            booted = true;
            PlayworksBridge.Hook();
            PlayworksBridge.Paused += OnPaused;
            PlayworksBridge.Resumed += OnResumed;
            Flow = new AdFlow();
            Flow.Changed += OnState;
            BuildSession();
            Flow.Start();
        }

        void OnPaused() { paused = true; }
        void OnResumed() { paused = false; }

        void BuildSession()
        {
            Tween.KillAll();
            if (World != null) Kill(World.Root.gameObject);
            if (Hud != null) Kill(Hud.Root);

            World = WorldBuilder.Build(transform);
            Session = new Session(Seed, true);
            BodyView = new DragonBodyView(World.Root, World.Head);
            BodyView.SetBody(Session.Body);
            BodyView.Tick(0f);
            headRig = new DragonHeadRig(World.Head);
            TrayView = new TrayView(World.Root, Session);
            thread = new ThreadFx(World.Root, World.Camera);
            input = new TrayInput(TrayView, World.Camera);
            input.Tapped += OnTapped;
            input.Touched += OnTouched;
            Hud = new Hud(World.Camera);
            Hud.SetTimer(AdRules.RoundSeconds);
            Hud.SetDanger(0f);
            hintIdle = 0f;
            hintColumn = -1;
        }

        /// rawDt: kırpılmamış gerçek süre (reklam saati). Simülasyon 0.05 sn ile kırpılır.
        public void Step(float rawDt)
        {
            if (!booted || paused) return;
            float dt = Mathf.Min(rawDt, 0.05f);
            Tween.Step(dt);
            if (Live())
            {
                Session.Tick(dt);
                PlayEvents();
            }
            Flow.Tick(rawDt, Session.Lost());
            BodyView.Tick(dt);
            thread.Tick(dt);
            input.Tick();
            if (Live()) Hud.SetTimer(Flow.RoundLeft);
            Hud.SetDanger(Session.Danger());
            UpdateLabels();
            UpdateHint(dt);
            Hud.Tick(rawDt);
        }

        public bool Tap(int column)
        {
            if (!Live()) return false;
            int slot = Session.Tap(column);
            PlayEvents();
            ResetHint();
            if (slot < 0) return false;
            if (Flow.State == AdState.Tutorial) Flow.OnFirstMove();
            return true;
        }

        public void Retry()
        {
            if (Flow.State != AdState.RetryPrompt) return;
            if (!AdRules.CanRetry(Flow.AdElapsed, Flow.RetryUsed))
            {
                Flow.AcceptRetry(); // pencere kapandı: AdFlow end card'a geçer
                return;
            }
            BuildSession();
            Flow.AcceptRetry();
        }

        bool Live() { return Flow.State == AdState.Tutorial || Flow.State == AdState.Playing; }

        void OnTapped(int column) { Tap(column); }
        void OnTouched() { if (Live()) ResetHint(); }

        void PlayEvents()
        {
            var events = Session.Events;
            for (int i = 0; i < events.Count; i++)
            {
                var e = events[i];
                if (e.Type == GameEventType.Wound)
                {
                    BodyView.OnWound(e.Unit);
                    var target = TrayView.SlotView(e.Slot);
                    if (target != null)
                    {
                        float s = e.Unit.S;
                        thread.Spawn(HelixGeometry.Point(s) + HelixGeometry.Outward(s) * HelixGeometry.TubeRadius, target.CapWorld(), e.Color);
                    }
                }
                TrayView.OnEvent(e);
            }
            // SpoolFeeder gizli sıralarda makara değiştirmiş olabilir.
            TrayView.Sync();
        }

        void UpdateLabels()
        {
            Hud.BeginLabels();
            if (!Hud.EndCardVisible)
            {
                TrayView.CollectVisible(labelViews);
                for (int i = 0; i < labelViews.Count; i++) Hud.AddLabel(labelViews[i].CapWorld(), labelViews[i].Spool.Left);
            }
            Hud.EndLabels();
        }

        /// Tutorial'da el hemen kırmızı makarayı gösterir; oyunda 3 sn dokunma yoksa Session.HintColumn.
        void UpdateHint(float dt)
        {
            if (!Live()) return;
            if (hintColumn >= 0)
            {
                var view = TrayView.QueueView(hintColumn, 0);
                if (view == null) { ResetHint(); return; }
                Hud.UpdateHand(ScreenOf(view));
                return;
            }
            bool tutorial = Flow.State == AdState.Tutorial;
            if (!tutorial)
            {
                hintIdle += dt;
                if (hintIdle < HintDelay) return;
            }
            hintColumn = tutorial ? TutorialSetup.HintColumn : Session.HintColumn();
            if (hintColumn >= 0) Hud.ShowHand(ScreenOf(TrayView.QueueView(hintColumn, 0)));
        }

        Vector2 ScreenOf(SpoolView view) { return World.Camera.WorldToScreenPoint(view.CenterWorld()); }

        void ResetHint()
        {
            hintIdle = 0f;
            hintColumn = -1;
            if (Hud != null) Hud.HideHand();
        }

        void OnState(AdState state)
        {
            switch (state)
            {
                case AdState.Tutorial:
                    input.Locked = false;
                    Hud.ShowBanner("TAP A SPOOL!");
                    break;
                case AdState.Playing:
                    Session.Climb.Paused = false;
                    input.Locked = false;
                    Hud.HideBanner();
                    ResetHint();
                    break;
                case AdState.Won:
                    input.Locked = true;
                    ResetHint();
                    PlayWin();
                    break;
                case AdState.Lost:
                    input.Locked = true;
                    ResetHint();
                    PlayLose();
                    break;
                case AdState.RetryPrompt:
                    Hud.ShowRetry(Retry);
                    break;
                case AdState.EndCard:
                    input.Locked = true;
                    ResetHint();
                    Hud.ShowEndCard(Flow.Won, PlayworksBridge.InstallFullGame);
                    PlayworksBridge.GameEnded();
                    break;
            }
        }

        /// Zafer: gövde incelip hızla aşağı kayar, kapak parlar.
        void PlayWin()
        {
            var body = BodyView;
            var tower = World.Tower;
            Tween.Run(WinSeconds, k =>
            {
                body.Sink = WinSinkUnits * k;
                body.Thickness = Mathf.Lerp(1f, 0.35f, k);
                tower.SetGlow(Mathf.Sin(Mathf.Min(1f, k * 1.5f) * Mathf.PI * 0.5f));
            }, null, Ease.In);
        }

        /// Tepe: kafa kapağın üstüne kıvrılıp kükrer. Tıkanma: slot barı titrer, kafa yerinde kükrer.
        void PlayLose()
        {
            if (Session.ReachedTop())
            {
                BodyView.HeadLocked = true;
                var rig = headRig;
                rig.ClimbOnto(new Vector3(0f, TowerView.CapTopY() + 0.35f, -0.4f), ClimbSeconds, () => rig.Roar(RoarSeconds));
                return;
            }
            headRig.Roar(RoarSeconds);
            var bar = World.SlotBar;
            Vector3 home = bar.localPosition;
            Tween.Run(0.5f, k => bar.localPosition = home + Vector3.right * (Mathf.Sin(k * Mathf.PI * 8f) * (1f - k) * 0.06f),
                () => bar.localPosition = home, Ease.Linear);
        }

        static void Kill(Object obj)
        {
            if (obj == null) return;
            if (Application.isPlaying) Destroy(obj);
            else DestroyImmediate(obj);
        }
    }
}
```

- [ ] **Step 4: Testleri koştur**

```powershell
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
```
Expected: exit 0.

- [ ] **Step 5: Commit**

```powershell
git add DragonTower/Assets
git commit -m "feat: GameRoot — oturum, reklam akışı, ipucu, zafer ve yenilgi outroları"
```

---

### Task 14: Ana sahne, duman testi, kompozisyon çekimi, Playworks export'u ve README

**Files:**
- Create: `Editor/DtScene.cs`, `Editor/DtSmoke.cs`, `Editor/DtCapture.cs`, `README.md`
- Generated: `Scenes/Main.unity`, `DragonTower/Logs/capture-start.png`, `capture-danger.png`
- Modify: `docs/playworks-spike.md` (son export), gerekirse `Runtime/Tray/TrayLayout.cs`, `Runtime/Art/World.cs` (kamera), `Runtime/Dragon/HelixGeometry.cs` (yalnızca kompozisyon sabitleri)

**Interfaces:**
- Consumes: `GameRoot`, `WorldBuilder`, `Session`, `DragonBodyView`, `TrayView`, `TutorialSetup.HintColumn`, `DtSetup`, `DtArt` yolları, `tools/luna-config.js`
- Produces: `DtScene.Create()`, `DtScene.ScenePath`, `DtSmoke.Run()` (batchmode; başarısızlıkta exit 1), `DtCapture.CaptureWorld()`, `DtCapture.Render(Camera, string)`, çalışan Playworks export'u, README

- [ ] **Step 1: Ana sahne üreticisi**

`Editor/DtScene.cs`:
```csharp
//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtScene.Create -logFile Logs/scene.log
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DragonTower.EditorTools
{
    public static class DtScene
    {
        public const string ScenePath = "Assets/DragonTower/Scenes/Main.unity";

        /// Runtime'da klonlanan malzemelerin shader varyantları stripping'e takılmasın diye sahnede birer kopya.
        static readonly string[] KeepMaterials =
        {
            DtSetup.BaseMatPath, DtSetup.EmissiveMatPath, DtArt.KnitMatPath, DtArt.KnitGlowMatPath, DtArt.BackgroundMatPath,
        };

        [MenuItem("Dragon Tower/Ana sahneyi üret")]
        public static void Create()
        {
            DtSetup.Configure();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            for (int i = 0; i < KeepMaterials.Length; i++)
            {
                var keep = GameObject.CreatePrimitive(PrimitiveType.Quad);
                keep.name = "Playworks_Shader_Keep" + i;
                Object.DestroyImmediate(keep.GetComponent<Collider>());
                keep.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(KeepMaterials[i]);
                keep.transform.position = new Vector3(i * 2f, -1000f, 0f);
            }

            WorldBuilder.ApplyEnvironment();
            // Işık sahnede: Playworks'te Light.type koddan ayarlanamıyor.
            var key = new GameObject(WorldBuilder.KeyLightName).AddComponent<Light>();
            key.type = LightType.Directional;
            WorldBuilder.ConfigureKey(key);
            new GameObject("GameRoot").AddComponent<GameRoot>();

            System.IO.Directory.CreateDirectory("Assets/DragonTower/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[DragonTower] ana sahne: " + ScenePath);
        }
    }
}
```

- [ ] **Step 2: Duman testi**

`Editor/DtSmoke.cs`:
```csharp
// Ana sahneyi açar, GameRoot'u edit mode'da boot eder, ipucunu izleyen botla 20 sn oynatır ve ölçer.
//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSmoke.Run -logFile Logs/smoke.log
using System.Collections.Generic;
using DragonTower.Logic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DragonTower.EditorTools
{
    public static class DtSmoke
    {
        [MenuItem("Dragon Tower/Duman testi")]
        public static void Run()
        {
            EditorSceneManager.OpenScene(DtScene.ScenePath);
            var root = Object.FindFirstObjectByType<GameRoot>();
            var errors = new List<string>();
            if (root == null) { Fail("GameRoot sahnede yok"); return; }

            root.Boot();
            if (root.Flow.State != AdState.Tutorial) errors.Add("başlangıç durumu " + root.Flow.State);
            if (!root.Tap(TutorialSetup.HintColumn)) errors.Add("tutorial dokunuşu reddedildi");

            const float dt = 1f / 30f;
            float t = 0f, next = 0f, minH = float.MaxValue, maxH = 0f;
            int taps = 1, maxVerts = 0;
            while (t < 20f && root.Flow.State == AdState.Playing)
            {
                root.Step(dt);
                t += dt;
                minH = Mathf.Min(minH, root.Session.Body.H);
                maxH = Mathf.Max(maxH, root.Session.Body.H);
                maxVerts = Mathf.Max(maxVerts, root.BodyView.Tube().VertexCount());
                if (t < next) continue;
                int col = root.Session.HintColumn();
                if (col >= 0 && root.Tap(col)) taps++;
                next = t + 0.6f;
            }

            var cam = root.World.Camera;
            cam.aspect = 1080f / 1920f;
            Vector3 cap = root.TrayView.QueueView(1, 0).CapWorld();
            Vector3 right = cam.transform.right * 0.22f;
            float capPx = Mathf.Abs(cam.WorldToViewportPoint(cap + right).x - cam.WorldToViewportPoint(cap - right).x) * 1080f;

            int renderers = 0, tris = 0;
            var materials = new HashSet<Material>();
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                renderers++;
                var mf = r.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null) tris += mf.sharedMesh.triangles.Length / 3;
                foreach (var m in r.sharedMaterials) materials.Add(m);
            }

            Debug.Log("[DragonTower] smoke: durum=" + root.Flow.State + " süre=" + t.ToString("0.0") + " dokunuş=" + taps
                + " H=" + minH.ToString("0.0") + ".." + maxH.ToString("0.0") + " tüp vertex=" + maxVerts
                + " renderer=" + renderers + " üçgen=" + tris + " malzeme=" + materials.Count + " kapak px=" + capPx.ToString("0"));

            if (t < 20f) errors.Add("20 sn dolmadan tur bitti (" + root.Flow.State + "): denge ayarı gerekebilir");
            if (taps < 8) errors.Add("dokunuş sayısı düşük: " + taps);
            if (maxVerts > 8000) errors.Add("tüp vertex bütçesi aşıldı: " + maxVerts);
            if (tris > 60000) errors.Add("üçgen bütçesi aşıldı: " + tris);
            if (materials.Count > 40) errors.Add("malzeme sayısı yüksek: " + materials.Count);
            if (capPx < 60f) errors.Add("makara sayı diski küçük: " + capPx.ToString("0") + " px (1080 genişlikte)");

            if (errors.Count > 0) { Fail(string.Join("; ", errors.ToArray())); return; }
            Debug.Log("[DragonTower] smoke OK");
        }

        static void Fail(string message)
        {
            Debug.LogError("[DragonTower] smoke FAIL: " + message);
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
```

- [ ] **Step 3: Kompozisyon çekimi**

`Editor/DtCapture.cs`:
```csharp
// Oyun kamerasından 1080×1920 çekim. -nographics OLMADAN koşmalı.
//   unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtCapture.CaptureWorld -logFile Logs/capture.log
// Not: HUD (overlay canvas) ve edit mode'da yönlü ışık gölgesi çekime girmez; bu çekim yerleşim/oran/renk içindir.
using System.IO;
using DragonTower.Logic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DragonTower.EditorTools
{
    public static class DtCapture
    {
        [MenuItem("Dragon Tower/Kompozisyon çek")]
        public static void CaptureWorld()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            WorldBuilder.ApplyEnvironment();
            var world = WorldBuilder.Build(null);
            var session = new Session(GameRoot.Seed, true);
            var body = new DragonBodyView(world.Root, world.Head);
            body.SetBody(session.Body);
            body.Tick(0f);
            new TrayView(world.Root, session);
            Render(world.Camera, "Logs/capture-start.png");

            session.Body.Advance(50f);
            body.Tick(0f);
            Render(world.Camera, "Logs/capture-danger.png");
            Debug.Log("[DragonTower] çekimler: Logs/capture-start.png, Logs/capture-danger.png");
        }

        public static void Render(Camera cam, string path)
        {
            const int w = 1080, h = 1920;
            var rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            cam.aspect = (float)w / h;
            cam.Render(); // ısınma: ilk karede shader'lar henüz derlenmemiş olabilir
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }
    }
}
```

- [ ] **Step 4: Sahneyi üret, testleri ve duman testini koştur**

```powershell
unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtArt.Generate -logFile Logs/art.log
unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtScene.Create -logFile Logs/scene.log
unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900
unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSmoke.Run -logFile Logs/smoke.log
Select-String -Path DragonTower/Logs/smoke.log -Pattern "\[DragonTower\] smoke"
```
Expected: testler exit 0; `smoke OK` ve ölçüm satırı. `20 sn dolmadan tur bitti` hatası denge sorunudur: ölçüm satırıyla birlikte kullanıcıya bildir, `ClimbConfig` sayılarını kendi başına değiştirme.

- [ ] **Step 5: Kompozisyonu referansla karşılaştır ve ayarla**

```powershell
unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtCapture.CaptureWorld -logFile Logs/capture.log
```
`DragonTower/Logs/capture-start.png` dosyasını Read aracıyla aç (Unity MCP bağlıysa `Unity_Camera_Capture` ile Play mode çekimi de alınabilir) ve referans kareyle (spec → Görsel referans) karşılaştır:
- Kule kadraj genişliğinin ~%60'ı, ortada; kapak diski üstte görünür, altında boşluk kalmaz.
- Kafa sol üst-orta bölgede; gövde 3–4 tur aşağı iniyor, en alt tur tablanın arkasında kayboluyor (s = 0 çizgisi tabla üst kenarıyla aynı hizada).
- Slot barı ekranın alt üçte birinin üstünde, 4 slot tam görünür; altında 3 sütun, her sütunda 2 makara görünür, sıra 2–3 görünmez.
- Arka plan kadrajı tamamen kaplıyor; kenarda düz mor boşluk yok.

Sapma varsa yalnızca şu sabitleri değiştir: `WorldBuilder.CameraPosition` / `CameraTarget` / `CameraFov`, `TrayLayout.SlotBarCenter` / `FrontRowCenter` / `RowStep` / aralıklar, `HelixGeometry.BaseY`. Her değişiklikten sonra çekimi tekrarla, sonra testleri ve duman testini yeniden koştur (Step 4). Mantık sabitlerine (`Helix`, `ClimbConfig`, `TutorialSetup`) dokunma.

- [ ] **Step 6: Editörde oynanış kontrolü (kullanıcı, GUI)**

`unity open DragonTower` → Game view **1080×1920 Portrait** → `Main.unity` → Play. Kontrol listesi:
- [ ] Üst hapta `0:45` ve boş tehlike barı; altında `TAP A SPOOL!`; el orta sütunun kırmızı `12` makarasına basıyor.
- [ ] Makara sayıları kapak disklerinin üstünde, konturlu ve okunur; her sütunda 2 makara görünür.
- [ ] Kırmızıya dokununca makara zıplayarak 1. slota uçuyor, sütun öne kayıyor; kameraya bakan kırmızı bölümden iplikler makaraya uçuyor, sayı azalıyor, iplik hacmi kalınlaşıyor; gövde akıcı biçimde geri kayıyor, kafa iniyor.
- [ ] Açık (kameraya bakan) birimler hafif parlıyor.
- [ ] Makara dolunca şişip süzülerek kayboluyor, slot boşalıyor.
- [ ] Slotlar doluyken dokunulan makara sallanıyor.
- [ ] 3 sn dokunmayınca el doğru makarayı gösteriyor.
- [ ] Beklemede kafa tırmanıyor, tehlike barı doluyor; tepede kafa kapağın üstüne kıvrılıp kükrüyor → `TRY AGAIN` → yeni tur.
- [ ] 45 sn dayanınca gövde incelip aşağı kayıyor, kapak parlıyor → end card `DRAGON TOWER` / `THE TOWER HOLDS!` / `PLAY NOW`.
Sorunları listele, düzelt, Step 4–5'i tekrarla. Editörü kapat.

- [ ] **Step 7: Playworks export'u ve boyut (kullanıcı, GUI)**

1. Editör kapalıyken: `node tools/luna-config.js` → Expected: `luna.json güncellendi: 7 Resources dosyası, …` (Base, BaseEmissive, Knit, KnitGlow, Background, 3 doku, font; `.txt` hariç → sayı klasördeki gerçek dosya sayısıyla eşleşmeli).
2. `unity open DragonTower` → Playworks penceresi → sahne `Main` → build öncesi Realtime Shadows açık, Runtime Analysis Code/Shaders stripping kapalı olduğunu kontrol et → **Develop** build → tarayıcıda aç (Chrome DevTools cihaz araç çubuğu 1080×1920, dokunma emülasyonu). Step 6 listesini export'ta tekrarla; ek olarak konsol temiz, CTA'ya tıklayınca `InstallFullGame` logu, gölgeler görünüyor.
3. Bir ağ için playable build al (ör. AppLovin) ve dosya boyutunu ölç. Telefonda FPS ölç.
4. Editörü kapat.

`docs/playworks-spike.md` sonuna ekle ve **gözlenen** değerlerle doldur:
```markdown
## Son export — Dragon Tower

| Ölçüm | Değer |
|---|---|
| Smoke: süre / dokunuş / H aralığı / tüp vertex / renderer / üçgen / malzeme / kapak px | |
| Develop build çalışıyor (tutorial, sarım, uçan iplik, parıltı, ipucu, tıkanma, tepe yenilgisi + tekrar, zafer, CTA) | |
| Konsol hataları | |
| Gerçek zamanlı gölge export'ta | |
| Telefon (model) FPS | |
| Ağ | |
| Playable dosya boyutu | KB (bütçe ≤ 5000) |
```
Boyut 5 MB'ı aşıyorsa kullanıcıya bildir; en büyük kalemi (Playworks raporu) not et, kendi başına içerik silme.

- [ ] **Step 8: README**

`README.md`:
````markdown
# Dragon Tower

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
````

- [ ] **Step 9: Commit**

```powershell
git add README.md tools docs DragonTower/Assets DragonTower/ProjectSettings DragonTower/luna.json
git commit -m "feat: ana sahne, duman testi, kompozisyon çekimi, Playworks export'u ve README"
```
