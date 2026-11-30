# Murim Life Game

A Unity game set in the martial world of Murim.

## Project version

**Project version:** `v0.3.0` (unreleased candidate on `main`, [product spec](docs/specs/v0.3.0.md); latest GitHub release: [`v0.2.0`](https://github.com/zunsxl/murim-life-game/releases/tag/v0.2.0) on 2026-11-29). Depth-layered, purely natural 3×3 Murim mountain valley (`REGION_000`–`REGION_008`) derived from an `18432 × 10368` continuous master landscape, featuring 9 regional ground plates (`ART-019`), 9 occluder atlases (`ART-020`, 418 occluders / 583 cutouts for Y-depth sorting and local canopy fade), 8 static exterior perimeter mist tiles (`ART-018`), gameplay-zoom launch framing (`1.5`), close-inspection zoom (`3.0`), and aligned deterministic collision footprints, barriers, and five shallow river crossings. Manual owner playtests ([v0.3.0-m1.md](tests/playtest/v0.3.0-m1.md) `PT-10` and [v0.3.0.md](tests/playtest/v0.3.0.md) `PT-1`–`PT-9`) remain pending.

## Folder layout

| Path | Purpose |
|---|---|
| `agents/` | Independent role instructions (`product-manager.md`, `designer.md`, `software-architect.md`, `implementer.md`, `code-reviewer.md`, `technical-writer.md`) |
| `quality-gates/` | Deterministic zero-dependency Python 3 quality gates and unit tests |
| `docs/` | Living project documentation (`vision.md`, `scope.md`, `decisions.md`, `project-profile.md`, `art-direction.md`, `game.md`, `backlog.md`) |
| `docs/specs/` | Versioned product and technical specifications (`vX.Y.Z.md`, `vX.Y.Z-technical.md`) and spec templates |
| `docs/design/` | Supporting design notes |
| `docs/reviews/` | Playtest feedback and review records |
| `docs/references/` | Non-shipping visual reference images, masks, macro geography baselines, master extraction manifests, and art candidate evidence (never shipped as runtime assets) |
| `Assets/Art/` | Art inventory and source credits ([ART_README.md](Assets/Art/ART_README.md)) |
| `Assets/Editor/` | Unity Editor build and art-import tooling (`Murim.Editor`) |
| `Assets/Resources/` | Runtime world art (`Art/World/` exterior mist, `Art/Ground/` regional ground plates, `Art/Occluders/` regional occluder atlases) and unlit material (`Materials/`) |
| `Assets/Scenes/` | Unity scenes (`Valley.unity`) |
| `Assets/Scripts/Core/` | Pure C# game rules and deterministic simulation (`Murim.Core`, no UnityEngine references): `Camera/`, `Display/`, and `World/` (`Region000.cs`–`Region008.cs`, collision, depth ordering, canopy fade) |
| `Assets/Scripts/View/` | Unity presentation, world builder, camera rig, input, JSON config loaders, canopy fader, and developer tools under `Dev/` (`Murim.View`) |
| `Assets/Settings/` | URP 2D renderer assets and Input System settings |
| `Assets/StreamingAssets/Data/` | Versioned JSON tunables (`camera.json`, `occlusion.json`, `schemaVersion`, `<= 64 KiB`) |
| `Assets/Tests/Editor/` | Unity EditMode tests (`Art` and `Build` suites) |
| `Assets/Tests/Engine/` | Unity PlayMode tests (`Engine` and `Art` PlayMode suites) |
| `tests/Core/` | Standalone .NET NUnit Core tests |
| `tests/playtest/` | Owner playtest scripts ([v0.1.0.md](tests/playtest/v0.1.0.md), [v0.2.0.md](tests/playtest/v0.2.0.md), [v0.3.0-m1.md](tests/playtest/v0.3.0-m1.md), [v0.3.0.md](tests/playtest/v0.3.0.md)) |
| `tools/` | Build and verification scripts (see [tools/README.md](tools/README.md)) |

## Controls

| Action | Input | Notes |
|---|---|---|
| Pan | `W` / `A` / `S` / `D` or Arrow keys | Active immediately from launch (`Zoom = 1.5` default) across all nine regions (`REGION_000`–`REGION_008`); opposing keys cancel; clamped inside the `5760 × 3240` cu 3×3 world plus `perimeterMistMarginCu` (`120.0` cu default) |
| Drag pan | Hold Right or Middle mouse button and drag | Active immediately from launch; overrides keyboard pan while held; cursor movement at window edges does not pan |
| Zoom | Mouse scroll wheel, or `=` / `+` (`Shift + =`) / Numpad `+` (in) and `-` / Numpad `-` (out) | Wheel zooms toward cursor; keys zoom toward viewport center; range `1.0` (single-region framing cap) to `zoomMax` (`3.0` default; launch/reset default `1.5`) |
| Reset view | `R` or `Home` | Immediately returns to `REGION_000` at default gameplay framing `(0, 0, 1.5)` (or `(0, 0, zoomDefault)`) and removes the `F9` verification walker if active |
| Exit | `Esc` or standard window close button | Clean exit to desktop (`Alt+Enter` fullscreen switching is disabled) |

See [docs/game.md](docs/game.md) for full world, camera, collision, canopy-fade, and windowing rules.

## Configuration

Runtime tunables live under `Assets/StreamingAssets/Data/` (`schemaVersion` required, `<= 64 KiB` / `65536` bytes per file).

### [Assets/StreamingAssets/Data/camera.json](Assets/StreamingAssets/Data/camera.json)

| Field | Default | Valid range (inclusive) | Meaning |
|---|---|---|---|
| `schemaVersion` | `3` | `1` – `3` | Config schema version (`v1` and `v2` configs remain supported) |
| `zoomMax` | `3.0` | `1.0` – `4.0` | Inner close-inspection zoom limit (outer limit is fixed at `1.0`) |
| `zoomDefault` | `1.5` | `1.0` – `zoomMax` | Launch and reset gameplay zoom (ignored in `v1`/`v2`, resolving to `min(1.5, zoomMax)`) |
| `wheelZoomStep` | `1.10` | `1.01` – `2.0` | Zoom multiplier per scroll wheel detent |
| `keyZoomRatePerSec` | `1.0` | `0.1` – `5.0` | Fractional zoom change per second while holding zoom keys |
| `keyPanViewHeightsPerSec` | `0.8` | `0.1` – `5.0` | Keyboard pan speed in visible view heights per second |
| `perimeterMistMarginCu` | `120.0` | `40.0` – `140.0` | Outer camera stop extension past the 3×3 boundary in canvas units (ignored in `v1`, defaulting to `120.0`) |

### [Assets/StreamingAssets/Data/occlusion.json](Assets/StreamingAssets/Data/occlusion.json)

| Field | Default | Valid range (inclusive) | Meaning |
|---|---|---|---|
| `schemaVersion` | `1` | `1` | Config schema version |
| `canopyFadedAlpha` | `0.35` | `0.10` – `0.90` | Target alpha for locally obstructing `Fade` canopies |
| `canopyFadeSeconds` | `0.20` | `0.05` – `1.0` | Fade transition duration between `1.0` and `canopyFadedAlpha` |

If `camera.json` or `occlusion.json` is missing, unreadable, oversized, malformed, schema-mismatched, or out of range, the game logs `<file>: <reason>; using built-in defaults` and falls back to built-in defaults for that whole file. See [docs/project-profile.md](docs/project-profile.md) for data invariants.

## Dev console

There is no in-game developer console in `v0.3.0`. Three developer hotkeys live in `Murim.View.Dev` and are compiled in the Unity Editor and development builds only (`#if UNITY_EDITOR || DEVELOPMENT_BUILD`, stripped from release builds):

- **`F9` (`DevWalker`):** Toggles the non-shipping adult-scale (`40` cu) verification walker at the view center (or nearest free point). Move with `W`/`A`/`S`/`D` or Arrow keys (`80` cu/s; `320` cu/s with `Shift`) while the camera follows and suppresses pan/reset; exercises collision, Y-depth sorting, and local canopy fade (`R`/`Home` removes the walker and resets the camera). Logs `walker on at (<x>, <y>)`, `walker off`, or `walker spawn blocked`.
- **`F10` (`DevCollisionOverlay`):** Toggles a line overlay showing `Capsule` footprints and `BarrierLoop` boundaries (red), canopy `FadeRect`s (yellow), passable `MovementProbe`s (green), and blocked `MovementProbe`s (magenta).
- **`F12` (`DevCapture`):** Captures the main camera's current view at `1920 × 1080` without letterbox bars to `Application.persistentDataPath/captures/capture-NNNN.png` (`0001`–`9999`) and logs `capture saved: capture-NNNN.png zoom=<z> center=(<x>, <y>)`.

## Building and testing

See [tools/README.md](tools/README.md) for `tools/verify-all.sh` test suites (`core`, `engine`, `art`, `build`) and the Windows release build command (`BuildScript.BuildWindowsRelease`).

## Running deterministic quality gates

```bash
# List all gates
python quality-gates/run_gates.py --list

# Run the quality-gates unit test suite
python -m unittest discover -s quality-gates/tests -v
```

See [quality-gates/README.md](quality-gates/README.md) for per-gate usage, exit codes, and waiver rules.
