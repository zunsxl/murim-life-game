# Murim Life Game

A Unity game set in the martial world of Murim.

## Project version

**Project version:** `v0.1.0` ([product spec](docs/specs/v0.1.0.md), [GitHub release](https://github.com/zunsxl/murim-life-game/releases/tag/v0.1.0)). Static, silent 1:1 recreation of the natural mountain valley with clamped pan, zoom, exact-framing reset, and letterboxed windowed display. The 22-layer art candidate is integrated; manual owner playtest (`PT-2`–`PT-9`) and strict 1:1 visual acceptance (`RC-3`–`RC-5`) remain pending.

## Folder layout

| Path | Purpose |
|---|---|
| `agents/` | Independent role instructions (`product-manager.md`, `designer.md`, `software-architect.md`, `implementer.md`, `code-reviewer.md`, `technical-writer.md`) |
| `quality-gates/` | Deterministic zero-dependency Python 3 quality gates and unit tests |
| `docs/` | Living project documentation (`vision.md`, `scope.md`, `decisions.md`, `project-profile.md`, `art-direction.md`, `game.md`, `backlog.md`) |
| `docs/specs/` | Versioned product and technical specifications (`vX.Y.Z.md`, `vX.Y.Z-technical.md`) and spec templates |
| `docs/design/` | Supporting design notes |
| `docs/reviews/` | Playtest feedback and review records |
| `docs/references/` | Non-shipping visual reference images, approved masks, and art candidate evidence (never shipped as runtime assets) |
| `Assets/Art/` | Art inventory and source credits ([ART_README.md](Assets/Art/ART_README.md)) |
| `Assets/Editor/` | Unity Editor build and art-import tooling (`Murim.Editor`) |
| `Assets/Resources/` | Runtime 22-layer Valley sprites (`Art/Valley/`) and unlit material (`Materials/`) |
| `Assets/Scenes/` | Unity scenes (`Valley.unity`) |
| `Assets/Scripts/Core/` | Pure C# game rules and deterministic simulation (`Murim.Core`, no UnityEngine references) |
| `Assets/Scripts/View/` | Unity presentation, camera rig, input, config, and developer capture (`Murim.View`) |
| `Assets/Settings/` | URP 2D renderer assets and Input System settings |
| `Assets/StreamingAssets/Data/` | Versioned JSON tunables (`camera.json`, `schemaVersion`, `<= 64 KiB`) |
| `Assets/Tests/Editor/` | Unity EditMode tests (`Art` and `Build` suites) |
| `Assets/Tests/Engine/` | Unity PlayMode tests (`Engine` and `Art` PlayMode suites) |
| `tests/Core/` | Standalone .NET NUnit Core tests |
| `tests/playtest/` | Owner playtest scripts ([v0.1.0.md](tests/playtest/v0.1.0.md)) |
| `tools/` | Build and verification scripts (see [tools/README.md](tools/README.md)) |

## Controls

| Action | Input | Notes |
|---|---|---|
| Pan | `W` / `A` / `S` / `D` or Arrow keys | Available once zoomed in past default framing (`Zoom > 1.0`); opposing keys cancel; clamped inside the `1920 × 1080` canvas |
| Drag pan | Hold Right or Middle mouse button and drag | Overrides keyboard pan while held; cursor movement at window edges does not pan |
| Zoom | Mouse scroll wheel, or `=` / `+` / Numpad `+` (in) and `-` / Numpad `-` (out) | Wheel zooms toward cursor; keys zoom toward viewport center; range `1.0` to `zoomMax` (`2.0` default) |
| Reset view | `R` or `Home` | Immediately returns to exact default reference framing `(0, 0, 1)` |
| Exit | `Esc` or standard window close button | Clean exit to desktop (`Alt+Enter` fullscreen switching is disabled) |

See [docs/game.md](docs/game.md) for full camera, display, and windowing rules.

## Configuration

Runtime tunables live in [Assets/StreamingAssets/Data/camera.json](Assets/StreamingAssets/Data/camera.json) (`schemaVersion` required, `<= 64 KiB` / `65536` bytes):

| Field | Default | Valid range (inclusive) | Meaning |
|---|---|---|---|
| `schemaVersion` | `1` | `1` | Config schema version |
| `zoomMax` | `2.0` | `1.0` – `4.0` | Inner zoom limit (outer limit is fixed at `1.0`) |
| `wheelZoomStep` | `1.10` | `1.01` – `2.0` | Zoom multiplier per scroll wheel detent |
| `keyZoomRatePerSec` | `1.0` | `0.1` – `5.0` | Fractional zoom change per second while holding zoom keys |
| `keyPanViewHeightsPerSec` | `0.8` | `0.1` – `5.0` | Keyboard pan speed in visible view heights per second |

If `camera.json` is missing, unreadable, oversized, malformed, or out of range, the game logs `camera.json: <reason>; using built-in defaults` and falls back to built-in defaults for the whole file. See [docs/project-profile.md](docs/project-profile.md) for data invariants.

## Dev console

There is no in-game developer console in `v0.1.0`. One developer hotkey (`DevCapture`) is compiled in the Unity Editor and development builds only (`#if UNITY_EDITOR || DEVELOPMENT_BUILD`, stripped from release builds):

- **`F12`**: Captures the main camera's current view at `1920 × 1080` without letterbox bars to `Application.persistentDataPath/captures/capture-NNNN.png` (`0001`–`9999`) and logs `capture saved: capture-NNNN.png zoom=<z> center=(<x>, <y>)`.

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
