# Tools & Verification

This directory holds build, verification, and helper scripts for the repository.

## Deterministic quality gates

Deterministic quality gates live in [quality-gates/](../quality-gates/README.md) and require only Python 3 (standard library):

```bash
# List available gates
python quality-gates/run_gates.py --list

# Product spec + art inventory gates
python quality-gates/run_gates.py product-spec art-inventory --spec docs/specs/vX.Y.Z.md

# Technical spec + security gates
python quality-gates/run_gates.py requirements-architecture security-privacy \
  --spec docs/specs/vX.Y.Z-technical.md \
  --product-spec docs/specs/vX.Y.Z.md

# Art quality gate (compare supplied art against art delivery contracts)
python quality-gates/run_gates.py art-quality \
  --spec docs/specs/vX.Y.Z-technical.md

# Implementation code quality + correctness gates
python quality-gates/run_gates.py code-quality correctness-maintainability \
  --base <base-sha> --head <head-sha> \
  --spec docs/specs/vX.Y.Z-technical.md

# Run gate unit tests
python -m unittest discover -s quality-gates/tests -v
```

## Verification runner (`tools/verify-all.sh`)

`tools/verify-all.sh` runs focused and full verification suites for the .NET Core and Unity projects:

```bash
# Focused suite run
bash tools/verify-all.sh --suite <core|engine|art|build> [--filter <expr>]

# Tooling self-test
bash tools/verify-all.sh --self-test

# Full verification run (all suites)
bash tools/verify-all.sh
```

### Prerequisites & suite behavior

- **`core`:** Requires `dotnet` on `PATH` (SDK `10.0.100` in [global.json](../global.json)). Runs `dotnet test tests/Core/Murim.Core.Tests.csproj -c Release -p:RestoreLockedMode=true`.
- **`engine` / `art` / `build`:** Require `UNITY_EDITOR_PATH` pointing to the Unity Editor executable (`6000.3.29f1` in [ProjectSettings/ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt)). Exits `2` if `UNITY_EDITOR_PATH` or `dotnet` is unavailable.
  - `engine`: Unity PlayMode tests under `Assets/Tests/Engine/` (excluding `Art/`) with graphics enabled (no `-nographics`).
  - `art`: Unity EditMode tests (`-testCategory Art`, `-nographics`) in `Assets/Tests/Editor/Art/` and PlayMode tests (`-testCategory Art`, graphics enabled) in `Assets/Tests/Engine/Art/`.
  - `build`: Unity EditMode tests (`-testCategory Build`, `-nographics`) in `Assets/Tests/Editor/Build/`.
- **Evidence & logs:** Written to `artifacts/verify/` (`verify-<suite>-<short_sha>.json`, test result XMLs, and logs).

See [docs/project-profile.md](../docs/project-profile.md) for the path-to-suite map.

## Unity Editor build, art reimport & playtest

- **Windows release build:** Run `Murim > Build > Windows Release` in the Unity Editor (`BuildScript.BuildWindowsRelease` in [Assets/Editor/BuildScript.cs](../Assets/Editor/BuildScript.cs)), which builds `Builds/Windows/MurimLifeGame.exe` (`StandaloneWindows64`, `BuildOptions.None`) and writes `artifacts/build/v0.3.0-build-report.json`.
- **Reimport World art:** Run `Murim > Art > Reimport World Art` (`ArtImportPostprocessor.ReimportWorldArt` in [Assets/Editor/ArtImportPostprocessor.cs](../Assets/Editor/ArtImportPostprocessor.cs)), which reimports all present PNGs listed in `BuildScript.RequiredArtFiles` under `Assets/Resources/Art/World/`, `Ground/`, and `Occluders/`.
- **Owner playtest checklists:** [tests/playtest/v0.3.0-m1.md](../tests/playtest/v0.3.0-m1.md) (`PT-10`, M1 vertical slice) and [tests/playtest/v0.3.0.md](../tests/playtest/v0.3.0.md) (`PT-1`–`PT-9`, full release acceptance). Historical checklists: [v0.1.0.md](../tests/playtest/v0.1.0.md), [v0.2.0.md](../tests/playtest/v0.2.0.md).
