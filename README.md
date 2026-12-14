# Dragon Tower

[Türkçe](README.tr.md)

A portfolio playable: a dragon whose body is made of coloured knitting yarn is
wrapped around a purple tower with a spiral ramp and is climbing to the top.
Tap the numbered spools; a spool moves into a slot and winds the yarn of its own
colour off the part of the body facing the camera, and every unit wound pushes
the head back down. Keep the head away from the top for 45 seconds.

- Design: `docs/superpowers/specs/2026-09-15-dragon-tower-design.md`
- Implementation plan: `docs/superpowers/plans/2026-09-15-dragon-tower.md`
- Playworks findings and measurements: `docs/playworks-spike.md`

## Requirements

Unity **6000.0.83f1** + URP 17.0.4 (Playworks 7.2.0 supports up to 6000.0),
Unity CLI (`unity`), Node (only for `tools/luna-config.js`), Playworks SDK
`../stackrunner-unity/playworks/7.2.0` (linked in the manifest via a `file:` path).

## Commands

All from this folder, **with the Editor closed**:

| Task | Command |
|---|---|
| Project settings | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSetup.Configure -logFile Logs/setup.log` |
| Knit textures + materials | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtArt.Generate -logFile Logs/art.log` |
| Main scene | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtScene.Create -logFile Logs/scene.log` |
| Tests | `unity test DragonTower --mode EditMode --output DragonTower/Logs/tests.xml --timeout 900` |
| Smoke test | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSmoke.Run -logFile Logs/smoke.log` |
| Composition capture | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtCapture.CaptureWorld -logFile Logs/capture.log` |
| Spike scene (tube performance) | `unity run DragonTower -- -executeMethod DragonTower.EditorTools.DtSpike.Create -logFile Logs/spike.log` |
| luna.json before export | `node tools/luna-config.js` |

## Architecture

| Layer | Where | Notes |
|---|---|---|
| Game logic | `Assets/DragonTower/Logic` | Unity-free C#: `Helix` (1 turn = 40 units, ±50° open window), `Body` (s = H − j), `Slots`, `Tray`, `SpoolFeeder`, `Climb`, `Session`, `AdFlow` |
| Body | `Runtime/Dragon` | `DragonBodyView` rebuilds the tube from `Body` every frame (10 submeshes: colour × open/closed); winding gaps close in 0.25 s |
| Tower | `Runtime/Tower` | procedural column, spiral ramp, cap |
| Tray | `Runtime/Tray` | `TrayView` plays back events and is synced to the logic with `Sync`; `TrayInput` hit-tests with projected circles |
| Effects | `Runtime/Fx` | `ThreadFx`: pooled bezier ribbon, no ParticleSystem |
| World and models | `Runtime/Art` | placeholders, `ModelSlot`, `KnitPattern` |
| HUD | `Runtime/UI` | uGUI, procedural sprites, Fredoka Bold |
| Session | `Runtime/Game/GameRoot` | single time source, ad flow, Playworks calls |

The scene only contains `GameRoot`, the `Key` light and shader-keeping quads; everything else is built from code at runtime.

## Replacing a placeholder model with a real one

Every model sits under the `content` child of a `ModelSlot` root. Put the real
model under `content` and delete the old one; **as long as the node names below
are kept, the game code does not change**:

| Slot | Origin | Required nodes |
|---|---|---|
| `dragon_head` | neck joint, forward +Z | `head`, `jaw` (rear hinge pivot; opens on +X), `horn_l`, `horn_r` |
| `spool` | base centre, height 0.46 (top of the cap) | `base`, `thread` (X/Z scale is the fill: 0.55 → 1), `cap` (number disc) |

The body tube (`TubeMesh`) is not replaced: the helix radius and unit length are part of the game logic.
