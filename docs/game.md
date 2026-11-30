# Game Guide

This document describes the game **as currently implemented on `main`** (features, rules, controls, and active
values). Unimplemented spec requirements are not documented here.

## Current Status (`v0.3.0` candidate on `main`, unreleased)

`v0.3.0` launches directly into a static, silent, UI-free, depth-layered 3×3 natural mountain valley (`Valley`,
`REGION_000`–`REGION_008`) with no main menu, HUD, buildings, masonry walls, constructed or worn paths, bridges,
shipping characters, animation, or audio (`Disable Unity Audio` is enabled and the scene contains no `Canvas`,
`Animator`, `Animation`, `ParticleSystem`, `AudioSource`, `AudioListener`, `Light2D`, or `VideoPlayer`).

All 9 regions (`Region000`–`Region008`, `Derived = true`) and all 26 shipping runtime PNGs are integrated on `main`
(`bundleVersion: 0.3.0`). Live collision, Y-depth sorting, and local canopy fade are authored for future disciples and
exercised in Editor/Development builds via the non-shipping `F9` verification walker and `F10` collision overlay. Manual
owner playtests ([v0.3.0-m1.md](../tests/playtest/v0.3.0-m1.md) `PT-10` and [v0.3.0.md](../tests/playtest/v0.3.0.md)
`PT-1`–`PT-9`) remain pending.

## World & Presentation

- **Reference & world coordinates:** One region canvas is `1920 × 1080` canvas units (`cu`, aspect `16:9`), with
  `100` cu = `1` world unit (`wu`, `19.2 × 10.8` wu per region). Origin `(0, 0)` is the center of `REGION_000`
  (*Starting valley*), with `+x` East and `+y` North. The full 3×3 valley (`REGION_000`–`REGION_008`) spans
  `5760 × 3240` cu (`x ∈ [-2880, 2880]`, `y ∈ [-1620, 1620]`; `57.6 × 32.4` wu):

  | Region | Name | Grid `(col, row)` | World center `(x, y)` wu | World rect `x × y` cu |
  |---|---|---|---|---|
  | `REGION_000` | Starting valley | `(0, 0)` | `(0.0, 0.0)` | `[-960, 960] × [-540, 540]` |
  | `REGION_001` | Northern woodland | `(0, +1)` | `(0.0, +10.8)` | `[-960, 960] × [540, 1620]` |
  | `REGION_002` | Northeastern headwaters | `(+1, +1)` | `(+19.2, +10.8)` | `[960, 2880] × [540, 1620]` |
  | `REGION_003` | Eastern slopes | `(+1, 0)` | `(+19.2, 0.0)` | `[960, 2880] × [-540, 540]` |
  | `REGION_004` | Southeastern fern woods | `(+1, -1)` | `(+19.2, -10.8)` | `[960, 2880] × [-1620, -540]` |
  | `REGION_005` | Southern river meadow | `(0, -1)` | `(0.0, -10.8)` | `[-960, 960] × [-1620, -540]` |
  | `REGION_006` | Southwestern flood meadow | `(-1, -1)` | `(-19.2, -10.8)` | `[-2880, -960] × [-1620, -540]` |
  | `REGION_007` | Western woodland | `(-1, 0)` | `(-19.2, 0.0)` | `[-2880, -960] × [-540, 540]` |
  | `REGION_008` | Northwestern ridge | `(-1, +1)` | `(-19.2, +10.8)` | `[-2880, -960] × [540, 1620]` |

- **Derived layered runtime art (26 PNGs):** `WorldBuilder.Build` instantiates all runtime sprites in `Awake` using
  the shared unlit URP 2D material `Assets/Resources/Materials/ValleySpriteUnlit.mat` and Gamma color space (no custom
  shaders). See [Assets/Art/ART_README.md](../Assets/Art/ART_README.md) and
  [v0.3.0-technical.md · Art delivery contracts](specs/v0.3.0-technical.md#4-art-delivery-contracts) for the full
  asset inventory and delivery contracts:
  - **9 continuous ground plates (`ART-019`):** `Assets/Resources/Art/Ground/ground_region_000.png`–`008.png` (`6144 × 3456` px RGB8, `320` px/wu = `3.2` px/cu, `sortingOrder = 0`), carrying clearings, steep bluffs, gentler slopes, rivers, five shallow cobble crossings, baked golden-hour shadows, and clean underpainted ground behind occluders.
  - **9 extracted occluder atlases (`ART-020`):** `Assets/Resources/Art/Occluders/occluders_region_000.png`–`008.png` (RGBA8, `320` px/wu), sliced at runtime via `Sprite.Create(..., FullRect)` from compiled `Region000.cs`–`Region008.cs` tables (`418` occluders / `583` cutouts: `Solid` non-fading granite crags/boulders/standing edge flora and `Fade` paired opaque trunk/culm base + locally fadeable canopy `<= 320` cu wide).
  - **8 exterior perimeter mist sprites (`ART-018`):** `Assets/Resources/Art/World/art018_mist_*.png` (opaque RGB, `200` PPU, `sortingOrder = 30000`), forming a static `160` cu (`1.6` wu) ring strictly outside the 3×3 boundary (`x ∈ [-3040, 3040]`, `y ∈ [-1780, 1780]`) with zero overlap onto region art.
- **Depth ordering (`DepthOrder`):** Collects all derived occluders across the 9 regions and sorts by `AnchorY`
  descending, then `AnchorX` ascending, `RegionIndex`, and array index (`BaseOrder = 8000 + 4i`, `CanopyOrder = 8000 + 4i + 1`,
  `FigureOrder(y) = 8000 + 4n - 2`, or `7998` when empty). Figures render in front of occluders north of their feet
  and behind occluders at or south of their feet.
- **Human scale (`WorldScale`):** `AdultHeightCu = 40` (`1.7` m), `FigureRadiusCu = 7`, `FigureBodyWidthCu = 16`,
  `PixelsPerWorldUnit = 320`, `PixelsPerCu = 3.2`.

## Display & Window Rules

- **Default launch window (`WindowRules.DefaultSize`):** In standalone player builds, `WindowSetup.ApplyDefaultSize()`
  chooses a `16:9` windowed size from the active monitor's dimensions:
  - `>= 2560 × 1440` desktop: `1920 × 1080`
  - `>= 1920 × 1080` desktop: `1600 × 900`
  - Smaller desktop: `1280 × 720`
- **Resizable & locked mode:** The window is resizable; `Alt+Enter` fullscreen switching is disabled.
- **Aspect-ratio framing (`LetterboxRules.Fit`):** Two URP Base cameras render the scene (`BarsCamera` at depth `-1`
  clearing the window to solid black; `MainCamera` at depth `0` orthographic at `z = -10`,
  `orthographicSize = 5.4 / Zoom`—`3.6` at launch zoom `1.5`—identity rotation, clearing the `16:9` viewport to `#DACCA3`
  / `RGB (218, 204, 163)` to match the `ART-018` dense mist tone). Non-`16:9` window sizes display black letterboxing
  or pillarboxing while keeping the `16:9` view state and framing unchanged.

## Camera Exploration Rules & Numbers

`CameraRules.Step` updates `ViewState { CenterX, CenterY, Zoom }` deterministically each frame with no velocity,
smoothing, or inertia:

- **Launch & reset state (`CameraTunables.LaunchView`):** `(CenterX: 0, CenterY: 0, Zoom: ZoomDefault)` =
  `(0, 0, 1.5)` by default (`1280 × 720` cu visible—two-thirds of `REGION_000` across, zero mist visible).
- **Zoom range:** Fixed outer limit `1.0` (single-region framing cap, `1920 × 1080` cu visible) to `zoomMax` (`3.0`
  default, tunable `1.0`–`4.0`; `640 × 360` cu visible at `Zoom = 3.0`, matching `320` px/wu art 1:1 on `1920 × 1080`).
- **Input sanitization:** `DeltaSeconds` is clamped to `[0, 0.1]`; wheel detents are clamped to `[-20, 20]`; cursor
  viewport coordinates `(CursorU, CursorV)` are clamped to `[0, 1]`.
- **Reset (`R` or `Home`):** Immediately sets state to `LaunchView` (`(0, 0, 1.5)` by default) and ignores all other
  camera inputs for that frame.
- **Mouse wheel zoom:** Multiplies zoom by `wheelZoomStep^detents` (`1.10` default per whole detent; fractionally
  accumulated in `CameraInputReader`) while keeping the canvas point under the cursor fixed.
- **Keyboard zoom:** `Zoom = clamp(Zoom * (1 + dir * keyZoomRatePerSec * dt), 1.0, zoomMax)` (`1.0`/s default) toward
  the viewport center. Opposing zoom keys cancel.
- **Pan:**
  - **Mouse drag (Right or Middle button):** `Center -= (DragDeltaU * 1920 / Zoom, DragDeltaV * 1080 / Zoom)`. Mouse
    drag overrides held keyboard pan even when the cursor is stationary. Drag activates only while focused in a
    non-empty viewport and clears on focus loss or minimize. Moving the cursor to window edges without holding a drag
    button does not pan.
  - **Keyboard (`W`/`A`/`S`/`D` or Arrow keys):** `Center += (ax, ay) * keyPanViewHeightsPerSec * (1080 / Zoom) * dt`
    (`0.8` view heights/s default: `864` cu/s at `Zoom = 1.0`, `576` cu/s at `Zoom = 1.5`, `288` cu/s at `Zoom = 3.0`),
    scaled by `0.70710678` on diagonals. Opposing pan keys (`A` + `D`, `W` + `S`) cancel to zero along that axis.
- **3×3 perimeter clamping (`WorldBounds.ComputeMaxCenterOffset`):** After zoom and pan, `CenterX` is clamped to
  `[-mx, mx]` and `CenterY` to `[-my, my]`, where `mx = (2880 + perimeterMistMarginCu) - (960 / Zoom)` and
  `my = (1620 + perimeterMistMarginCu) - (540 / Zoom)`. With default `perimeterMistMarginCu = 120.0`, bounds are
  `±2040 × ±1200` at `Zoom = 1.0`, `±2360 × ±1380` at `Zoom = 1.5`, and `±2680 × ±1560` at `Zoom = 3.0`. Because
  `perimeterMistMarginCu <= 140.0 < 160.0`, at least `20` cu of exterior mist always remains past the outer stop, and
  zooming out near an outer border shifts the view inward smoothly without snapping back to `REGION_000`.

## Collision, Fords & Canopy Fade

These deterministic `Murim.Core.World` systems are compiled into the game for future characters and exercised in
Editor/Development builds via `DevWalker` (`F9`) and `DevCollisionOverlay` (`F10`); in the uninhabited release build,
no figure is spawned so the valley remains completely static.

- **Collision (`CollisionWorld.MoveAndSlide`):** Combines rounded `Capsule` footprints (on blocking occluders and
  standalone low boulders) and closed `BarrierLoop` polygons (`DeepWater`, `SteepBluff`, `SpringPool`, `SolidCluster`).
  Sub-steps movement (up to `64` sub-steps of length `<= radius * 0.5`) with up to `4` push-out passes for diagonal
  sliding along rounded obstacles and cliff/shore edges, and clamps the figure circle to
  `[-2880 + radius, 2880 - radius] × [-1620 + radius, 1620 - radius]` so figures cannot enter exterior mist.
- **Shallow river crossings (F1–F5):** Five cobble-shoal fords break deep-water loops across the 3×3 valley:
  - **F1:** `REGION_005` western river crossing near `(-730, -1190)`
  - **F2:** `REGION_000` lower river crossing near `(-90, -180)`
  - **F3:** `REGION_007` western corridor crossing near `(-1380, -375)`
  - **F4:** `REGION_006` northern flood-loop crossing near `(-1890, -840)`
  - **F5:** `REGION_001` headwater crossing near `(570, 870)`
- **Local canopy fade (`CanopyFadeRules` + `CanopyFader`):** A `Fade` occluder's canopy obstructs a figure at
  `(fx, fy)` when `fy >= AnchorY` and the figure body box `[fx - 8, fx + 8] × [fy, fy + 40]` intersects `FadeRect`.
  Obstructed canopies fade linearly toward `canopyFadedAlpha` (`0.35` default) over `canopyFadeSeconds` (`0.20` s
  default) and restore to `1.0` on exit. `Solid` occluders never fade.

## Controls

| Action | Input | Behavior |
|---|---|---|
| Pan | `W` / `A` / `S` / `D` or Arrow keys | Continuous clamped pan across all nine regions (`Zoom = 1.0` to `zoomMax`) |
| Drag pan | Right or Middle mouse button drag | Continuous clamped pan following cursor; overrides keyboard pan while held |
| Zoom (cursor) | Mouse scroll wheel | Zooms toward cursor position |
| Zoom (center) | `=` / `+` (`Shift + =`) / Numpad `+` (in), `-` / Numpad `-` (out) | Zooms toward viewport center |
| Reset view | `R` or `Home` | Immediate reset to `LaunchView` (`(0, 0, 1.5)` default); also removes `F9` dev walker if active |
| Exit | `Esc` or window close button | Exits cleanly (stops Play mode in the Unity Editor) |

## Configuration

Runtime tunables are loaded once at startup from `Assets/StreamingAssets/Data/` (max `65536` bytes per file, UTF-8 JSON):

### `camera.json`

```json
{
  "schemaVersion": 3,
  "zoomMax": 3.0,
  "zoomDefault": 1.5,
  "wheelZoomStep": 1.10,
  "keyZoomRatePerSec": 1.0,
  "keyPanViewHeightsPerSec": 0.8,
  "perimeterMistMarginCu": 120.0
}
```

| Field | Default | Inclusive range |
|---|---|---|
| `schemaVersion` | `3` | `1` – `3` (`v1` and `v2` configs remain supported) |
| `zoomMax` | `3.0` | `1.0` – `4.0` |
| `zoomDefault` | `1.5` | `1.0` – `zoomMax` (ignored in `v1`/`v2`, resolving to `min(1.5, zoomMax)`) |
| `wheelZoomStep` | `1.10` | `1.01` – `2.0` |
| `keyZoomRatePerSec` | `1.0` | `0.1` – `5.0` |
| `keyPanViewHeightsPerSec` | `0.8` | `0.1` – `5.0` |
| `perimeterMistMarginCu` | `120.0` | `40.0` – `140.0` (ignored in `v1`, defaulting to `120.0`) |

### `occlusion.json`

```json
{
  "schemaVersion": 1,
  "canopyFadedAlpha": 0.35,
  "canopyFadeSeconds": 0.20
}
```

| Field | Default | Inclusive range |
|---|---|---|
| `schemaVersion` | `1` | `1` |
| `canopyFadedAlpha` | `0.35` | `0.10` – `0.90` |
| `canopyFadeSeconds` | `0.20` | `0.05` – `1.0` |

Any missing, unreadable, oversized (`> 65536` bytes), malformed, schema-mismatched, or out-of-range file logs one
path-free warning (`<file>: <reason>; using built-in defaults`) and uses built-in defaults for all fields of that file.

## Developer Controls

In the Unity Editor and development builds only (`#if UNITY_EDITOR || DEVELOPMENT_BUILD`; compiled out of release
builds and verified absent from `Murim.View.dll` by `T-BLD-04`):

- **`F9` (`DevWalker`):** Toggles the non-shipping `16 × 40` cu robed verification walker (with generated ground shadow
  at `sortingOrder = 7997`). Spawns at the view center or nearest free point (`CollisionWorld.FindFreePoint`) and logs
  `walker on at (<x>, <y>)` (or `walker spawn blocked` if blocked). While active, `WASD`/Arrow keys move the walker at
  `80` cu/s (`320` cu/s with `Shift`), `CameraRig.SuppressPanAndReset` locks pan/drag/reset while keeping zoom active and
  clamping the camera to the walker, `DepthOrder.FigureOrder` updates sorting order, and `CanopyFader.Tick` drives
  local canopy fade. Pressing `F9` removes the walker in place (`walker off`) and `R`/`Home` removes the walker and
  resets the camera to `LaunchView`.
- **`F10` (`DevCollisionOverlay`):** Toggles a line-topology `MeshRenderer` (`sortingOrder = 32000`) outlining all
  derived `Capsule` footprints and `BarrierLoop` edges (red), canopy `FadeRect`s (yellow), passable `MovementProbe`s
  (green), and blocked `MovementProbe`s (magenta).
- **`F12` (`DevCapture`):** Renders the main camera off-screen at `1920 × 1080` without letterbox bars and saves
  `capture-NNNN.png` (`0001`–`9999`) to `Application.persistentDataPath/captures/`, logging
  `capture saved: capture-NNNN.png zoom=<z> center=(<x>, <y>)`.
