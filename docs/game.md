# Game Guide

This document describes the game **as currently implemented on `main`** (features, rules, controls, and active
values). Unimplemented spec requirements are not documented here.

## Current Status (`v0.1.0`)

`v0.1.0` launches directly into a static, silent, 1:1 recreation of the mountain valley scene (`Valley`) with no main
menu, HUD, characters, buildings, bridges, paths, walls, props, smoke, animation, or audio (`Disable Unity Audio` is
enabled and the scene contains no `Canvas`, `Animator`, `Animation`, `ParticleSystem`, `AudioSource`, `AudioListener`,
or `Light2D`).

The build ships with the 22-layer `ART-001`–`ART-008` art candidate integrated under `Assets/Resources/Art/Valley/`.
Manual owner playtest (`tests/playtest/v0.1.0.md` `PT-2`–`PT-9`) and strict 1:1 visual acceptance (`RC-3`–`RC-5`)
remain pending.

## World & Presentation

- **Reference canvas:** `1920 × 1080` (`16:9`), centered at `(0, 0)` with `+x` right and `+y` up (`x ∈ [-960, 960]`,
  `y ∈ [-540, 540]`). One world unit equals `100` canvas units (`19.2 × 10.8` world units).
- **22-layer sprite stack:** `ValleyBootstrap` spawns one `SpriteRenderer` child per row of `ValleyLayerTable.Layers`
  at `(0, 0, 0)` with `sortingOrder` `0` through `210` in ascending back-to-front order, using the shared unlit URP 2D
  material `Assets/Resources/Materials/ValleySpriteUnlit.mat` and Gamma color space. See
  [Assets/Art/ART_README.md](../Assets/Art/ART_README.md) and
  [v0.1.0-technical.md · Art delivery contracts](specs/v0.1.0-technical.md#4-art-delivery-contracts) for the full layer
  inventory and stacking order.

## Display & Window Rules

- **Default launch window (`WindowRules.DefaultSize`):** In standalone player builds, `WindowSetup.ApplyDefaultSize()`
  chooses a `16:9` windowed size from the active monitor's dimensions:
  - `>= 2560 × 1440` desktop: `1920 × 1080`
  - `>= 1920 × 1080` desktop: `1600 × 900`
  - Smaller desktop: `1280 × 720`
- **Resizable & locked mode:** The window is resizable; `Alt+Enter` fullscreen switching is disabled.
- **Aspect-ratio framing (`LetterboxRules.Fit`):** Two URP Base cameras render the scene (`BarsCamera` at depth `-1`
  clearing the window to solid black; `MainCamera` at depth `0` orthographic at `z = -10`, `orthographicSize = 5.4 / Zoom`,
  identity rotation). Non-`16:9` window sizes display black letterboxing or pillarboxing while keeping the `16:9` view
  state and framing unchanged.

## Camera Exploration Rules & Numbers

`CameraRules.Step` updates `ViewState { CenterX, CenterY, Zoom }` deterministically each frame with no velocity,
smoothing, or inertia:

- **Default state (`ViewState.Default`):** `(CenterX: 0, CenterY: 0, Zoom: 1.0)`.
- **Zoom range:** Fixed outer limit `1.0` (full `1920 × 1080` canvas visible) to `zoomMax` (`2.0` default, tunable
  `1.0`–`4.0`; `960 × 540` canvas units visible at `Zoom = 2.0`).
- **Input sanitization:** `DeltaSeconds` is clamped to `[0, 0.1]`; wheel detents are clamped to `[-20, 20]`; cursor
  viewport coordinates `(CursorU, CursorV)` are clamped to `[0, 1]`.
- **Reset (`R` or `Home`):** Immediately sets state to `(0, 0, 1.0)` and ignores all other camera inputs for that frame.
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
    (`0.8` view heights/s default, or `432` canvas units/s at `Zoom = 2.0`), scaled by `0.70710678` on diagonals.
    Opposing pan keys (`A` + `D`, `W` + `S`) cancel to zero along that axis.
- **Border clamping:** After zoom and pan, `CenterX` is clamped to `[-960 * (1 - 1 / Zoom), 960 * (1 - 1 / Zoom)]` and
  `CenterY` to `[-540 * (1 - 1 / Zoom), 540 * (1 - 1 / Zoom)]`. At `Zoom = 1.0`, bounds are `(0, 0)`, so panning does
  not move the view; zooming out from an off-center border shifts the view inward to stay within bounds, converging to
  `(0, 0, 1.0)`.

## Controls

| Action | Input | Behavior |
|---|---|---|
| Pan | `W` / `A` / `S` / `D` or Arrow keys | Continuous clamped pan when `Zoom > 1.0` |
| Drag pan | Right or Middle mouse button drag | Continuous clamped pan following cursor; overrides keyboard pan while held |
| Zoom (cursor) | Mouse scroll wheel | Zooms toward cursor position |
| Zoom (center) | `=` / `+` / Numpad `+` (in), `-` / Numpad `-` (out) | Zooms toward viewport center |
| Reset view | `R` or `Home` | Immediate reset to `(0, 0, 1.0)` |
| Exit | `Esc` or window close button | Exits cleanly (stops Play mode in the Unity Editor) |

## Configuration

Runtime camera tunables are loaded once at startup from `Assets/StreamingAssets/Data/camera.json` (max `65536` bytes,
UTF-8 JSON):

```json
{
  "schemaVersion": 1,
  "zoomMax": 2.0,
  "wheelZoomStep": 1.10,
  "keyZoomRatePerSec": 1.0,
  "keyPanViewHeightsPerSec": 0.8
}
```

| Field | Default | Inclusive range |
|---|---|---|
| `schemaVersion` | `1` | `1` |
| `zoomMax` | `2.0` | `1.0` – `4.0` |
| `wheelZoomStep` | `1.10` | `1.01` – `2.0` |
| `keyZoomRatePerSec` | `1.0` | `0.1` – `5.0` |
| `keyPanViewHeightsPerSec` | `0.8` | `0.1` – `5.0` |

Any missing, unreadable, oversized (`> 65536` bytes), malformed, schema-mismatched, or out-of-range file logs one
warning (`camera.json: <reason>; using built-in defaults`) and uses built-in defaults for all fields.

## Developer Controls

In the Unity Editor and development builds only (`#if UNITY_EDITOR || DEVELOPMENT_BUILD`; compiled out of release
builds), `DevCapture` binds `F12` to render the main camera off-screen at `1920 × 1080` without letterbox bars and save
`capture-NNNN.png` (`0001`–`9999`) to `Application.persistentDataPath/captures/`, logging
`capture saved: capture-NNNN.png zoom=<z> center=(<x>, <y>)`.
