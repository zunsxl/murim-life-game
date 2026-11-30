# Changelog

All notable changes to this project are documented in this file.

The format follows semantic versioning (`vMAJOR.MINOR.PATCH`). Merging a version into `main` does not establish a
release; unreleased versions are marked as candidates until the owner confirms a release.

## [Unreleased]

### [v0.3.0] *(Candidate on `main`, unreleased; merged 2026-11-30 via PR #13 and PR #14)*

Integrated continuous-landscape 3×3 world derivation (`bundleVersion: 0.3.0`) on `main`. Automated test suites (`--self-test`, `core` 42/42, `engine`, `art`, `build`) and deterministic quality gates passed on the integrated branch; manual owner playtests (`tests/playtest/v0.3.0-m1.md` `PT-10` and `tests/playtest/v0.3.0.md` `PT-1`–`PT-9`) remain pending, and no GitHub release has been published yet.

#### Added
- **Pure-C# world model, depth ordering, collision, and canopy fade (`ARCH-002`, `ARCH-005`, `ARCH-006`):**
  - Added `Murim.Core.World` (`WorldScale`, `RectCu`, `Capsule`, `BarrierKind`, `BarrierLoop`, `AtlasCutout`, `OcclusionMode`, `OccluderDef`, `MovementProbe`, `RegionData`, `WorldData`, `WorldDataValidator`, `CollisionWorld`, `DepthOrder`, `CanopyFadeRules`, `OcclusionTunables`).
  - Populated `Assets/Scripts/Core/World/Regions/Region000.cs`–`Region008.cs` (`Derived = true`) from the nine extraction manifests (`418` occluders / `583` cutouts across `165` `Fade` and `253` `Solid`), grounded footprints, closed `BarrierLoop`s, five shallow river crossings (`F1`–`F5`), and movement probes, verified by `T-CORE-19`–`T-CORE-29` (`tests/Core/WorldTests.cs`, `LayoutTests.cs`, `LayoutTests.FullWorld.cs`).
- **Continuous-landscape 3×3 derived runtime art & provenance (`PR #13`, `ART-019`–`ART-020`):**
  - Delivered 9 `6144 × 3456` RGB8 ground plates (`ART-019`, `Assets/Resources/Art/Ground/ground_region_000.png`–`008.png`) and 9 RGBA8 occluder cutout atlases (`ART-020`, `Assets/Resources/Art/Occluders/occluders_region_000.png`–`008.png`) derived from the `18432 × 10368` (`320` px/wu) continuous master composition, keeping the 8 `ART-018` perimeter mist PNGs unchanged.
  - Archived non-shipping master composition crops, extraction manifests, provenance, and validation artifacts under `docs/references/v0.3.0/master/`, and moved the 9 retired `v0.2.0` canvases (`art009`–`art017`) out of `Assets/` to `docs/references/v0.3.0/geography/`.
- **World builder, occlusion config, and developer verification tools (`ARCH-003`, `ARCH-004`, `ARCH-007`):**
  - Added `WorldBuilder`, `BuiltWorld`, `ArtLoader`, `CanopyFader`, `JsonConfigFile`, `OcclusionConfigLoader`, and `Assets/StreamingAssets/Data/occlusion.json` (`schemaVersion: 1`, `canopyFadedAlpha: 0.35`, `canopyFadeSeconds: 0.20`).
  - Added `#if UNITY_EDITOR || DEVELOPMENT_BUILD` developer tools `DevWalker` (`F9`) and `DevCollisionOverlay` (`F10`) alongside `DevCapture` (`F12`), plus `CameraRig.SuppressPanAndReset` and `ValleyBootstrap.DataOverride` / `ArtLoaderOverride`.
  - Added PlayMode, Art, and Build verification tests (`T-ENG-11`–`T-ENG-16`, `T-ART-01`–`T-ART-05`, `T-BLD-02`, `T-BLD-04`, `T-BLD-05`) and owner playtest checklists `tests/playtest/v0.3.0-m1.md` (`PT-10`) and `tests/playtest/v0.3.0.md` (`PT-1`–`PT-9`).

#### Changed
- **Gameplay-zoom framing & camera config schema v3 (`ARCH-001`):**
  - Updated `CameraTunables` (`CurrentSchemaVersion = 3`, `zoomDefault: 1.5`, `zoomMax: 3.0`, `LaunchView`, `CameraTunablesFields`) with backward compatibility for `schemaVersion` `1` and `2`, replaced `ViewState.Default`, made `CameraRules.Clamp` public, updated `Assets/StreamingAssets/Data/camera.json`, and updated `T-CORE-01`–`T-CORE-18` and `T-ENG-03`–`T-ENG-10`.
- **World table, build script, and importer (`ARCH-003`):**
  - Reduced `WorldMapTable.Entries` to the 8 `ART-018` exterior mist sprites at `sortingOrder = 30000` (removing `IsMist` and the 9 retired `v0.2.0` region rows).
  - Updated `BuildScript` (`RequiredArtFiles` covering all 26 shipping PNGs, `FindMissingArt()`, `artifacts/build/v0.3.0-build-report.json`), `ArtImportPostprocessor` (`World`, `Ground`, `Occluders` folder profiles), `ProjectSettings/ProjectSettings.asset` (`bundleVersion: 0.3.0`), and `Assets/Art/ART_README.md`.

## [v0.2.0] - 2026-11-29

Confirmed GitHub release (`MurimLifeGame-v0.2.0-win-x64.zip`) targeting `main` (`5afb768dd225a4ea3be283d3737829c97fd98630`, PR #10 / PR #12). Automated test suites and deterministic quality gates passed on the integrated branch; manual owner playtest (`tests/playtest/v0.2.0.md` `PT-1`–`PT-9`) remains pending.

### Added
- **3×3 world bounds & camera schema v2 (`ARCH-001`):**
  - Added `Assets/Scripts/Core/Camera/WorldBounds.cs` (`5760 × 3240` cu 3×3 world bounds, `160` cu mist band depth, `ComputeMaxCenterOffset`), extended `CameraTunables` (`CurrentSchemaVersion = 2`, `perimeterMistMarginCu: 120.0` in `[40.0, 140.0]`, backward-compatible `schemaVersion: 1` support), and updated `CameraRules.Step` clamping and `T-CORE-01`–`T-CORE-18`.
- **3×3 world tile table, art set, and verification (`ARCH-002`, `ARCH-003`):**
  - Replaced `ValleyLayerTable` with `WorldMapTable` (`17` entries: 9 regional canvases `ART-009`–`ART-017` at `sortingOrder = 0` and 8 `2A` exterior mist sprites `ART-018` at `sortingOrder = 10`), updated `ValleyBootstrap` (clearing `MainCamera` to `#DACCA3`), `CameraConfigLoader`, and `Assets/StreamingAssets/Data/camera.json` (`schemaVersion: 2`).
  - Integrated 17 opaque RGB sprites under `Assets/Resources/Art/World/`, updated `BuildScript` (`artifacts/build/v0.2.0-build-report.json`), `ArtImportPostprocessor` (`FullRect`, `200` PPU, `maxTextureSize = 16384`, `ReimportWorldArt()`), `ProjectSettings/ProjectSettings.asset` (`bundleVersion: 0.2.0`), `ArtValidationTests` (`T-ART-01`–`T-ART-03`), `WorldArtPlayModeTests` (`T-ART-04`), `ReleaseBuildVerificationTests` (`T-BLD-02`, `T-BLD-04`, `T-BLD-05`), and `tests/playtest/v0.2.0.md` (`PT-1`–`PT-9`).

### Removed
- Retired and removed all 22 superseded `v0.1.0` single-region PNGs (`ART-001`–`ART-008`) and `.meta` files under `Assets/Resources/Art/Valley/`.

## [v0.1.0] - 2026-11-29

Confirmed GitHub release (`MurimLifeGame-v0.1.0-win-x64.zip`) targeting `main` (`5686c5904162a7c9543ac064f715d43cb9f52d6e`). Automated test suites and deterministic quality gates passed on the integrated branch; manual owner playtest (`PT-2`–`PT-9`) and strict 1:1 visual art acceptance (`RC-3`–`RC-5`) remain pending.

### Added
- **Unity 6.3 LTS (`6000.3.29f1`) URP 2D project & release build (`ARCH-001`):**
  - Configured Gamma color space, Unity audio disabled (`Disable Unity Audio`), `bundleVersion: 0.1.0`, `UniformAcrossAllPlatforms` scroll delta, splash screen off, and resizable `1920 × 1080` windowed player defaults.
  - Added `Assets/Editor/BuildScript.cs` (`BuildWindowsRelease` targeting `Builds/Windows/MurimLifeGame.exe` with `BuildOptions.None` and `artifacts/build/v0.1.0-build-report.json`), `Assets/Resources/Materials/ValleySpriteUnlit.mat`, `tools/verify-all.sh`, and baseline build tests (`T-BLD-01`, `T-BLD-03`).
- **Pure-C# camera & display rules (`ARCH-002`):**
  - Added `Murim.Core.Camera` (`ReferenceCanvas`, `ViewState`, `CameraInput`, `CameraTunables`, `CameraRules`) for inertia-free clamped pan (`WASD`/Arrows, right/middle-mouse drag), cursor-anchored wheel zoom, viewport-centered keyboard zoom, and exact framing reset.
  - Added `Murim.Core.Display` (`LetterboxRules`, `WindowRules`) and standalone .NET 10 NUnit tests (`tests/Core/`, `T-CORE-01`–`T-CORE-17`).
- **Valley view, input, config & developer capture (`ARCH-003`):**
  - Added `Assets/Scenes/Valley.unity` with `ValleyBootstrap`, `ValleyLayerTable`, `CameraRig`, `CameraInputReader`, `CameraConfigLoader`, `LetterboxViewport`, `WindowSetup`, `QuitOnEscape`, and `Assets/StreamingAssets/Data/camera.json`.
  - Added `#if UNITY_EDITOR || DEVELOPMENT_BUILD` off-screen capture (`DevCapture`, `F12`) and PlayMode tests (`Assets/Tests/Engine/`, `T-ENG-01`–`T-ENG-10`).
- **22-layer Valley art candidate, import pipeline & verification (`ARCH-004`, PR #8):**
  - Integrated 22 `3840 × 2160` PNG sprite layers (`ART-001`–`ART-008`) under `Assets/Resources/Art/Valley/`, `Assets/Editor/ArtImportPostprocessor.cs`, and source credits in `Assets/Art/ART_README.md`.
  - Added non-shipping visual reference, 38-region removal/reconstruction masks, and art candidate review artifacts under `docs/references/`.
  - Added EditMode/PlayMode art and release verification tests (`T-ART-01`–`T-ART-04`, `T-BLD-02`, `T-BLD-04`, `T-BLD-05`) and owner playtest script `tests/playtest/v0.1.0.md` (`PT-1`–`PT-9`).
- **Repository & governance foundation (pre-`v0.1.0` scaffold):**
  - Initialized independent agent profiles in `agents/`, deterministic Python 3 quality gates in `quality-gates/`, and living documentation in `docs/`.
