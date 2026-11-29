# Changelog

All notable changes to this project are documented in this file.

The format follows semantic versioning (`vMAJOR.MINOR.PATCH`). Merging a version into `main` does not establish a
release; unreleased versions are marked as candidates until the owner confirms a release.

## [Unreleased]

- *(No unreleased changes yet.)*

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
