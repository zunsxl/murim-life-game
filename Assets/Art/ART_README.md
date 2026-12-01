# Art Inventory & Credits

This document tracks committed production art assets, their `ART-XXX` inventory IDs, sources, and licensing/attribution credits.

> Visual reference images belong in `docs/references/` and are **never** committed here as shipping art.

## Current Shipping Runtime Assets (`v0.4.0`, 26 PNGs)

Shipping runtime art consists of 26 PNGs across three `ART-XXX` families:

- **8 `ART-018` perimeter mist sprites** (`Assets/Resources/Art/World/art018_mist_*.png`), reused byte-identical from `v0.2.0`/`v0.3.0` (`OD3`).
- **9 `ART-019` refined continuous regional ground plates** (`Assets/Resources/Art/Ground/ground_region_000.png`–`008.png`, `6144 × 3456` RGB8).
- **9 `ART-020` refined extracted regional occluder atlases** (`Assets/Resources/Art/Occluders/occluders_region_000.png`–`008.png`, RGBA8; `418` registered occluders across `165` `Fade` and `253` `Solid` entries represented by `583` unique packed cutouts, with `3` `8192 × 4096` atlases).

All `ART-019` and `ART-020` files are the `v0.4.0` Revision 4 refined delivery derived from the owner-authorized `18432 × 10368` continuous 3×3 master painting (`3.2` px/cu; `docs/references/v0.4.0/full-3x3-revision4.png` and `docs/references/v0.4.0/master/`), using built-in ImageGen for raster refinements alongside registered source slicing, repair passes, atlas packing, and lossless RGB8/RGBA8 sRGB PNG encoding. Editable layers, native outputs, prompts, and authoring scripts are preserved in `docs/references/v0.4.0/production-source-revision4.zip`. No third-party asset packs or separate third-party licenses are claimed; sourcing and licensing acceptance remain the owner's decision. Manual owner visual and playtest acceptance is tracked in [tests/playtest/v0.4.0.md](../../tests/playtest/v0.4.0.md) (`PT-1`–`PT-10`).

| Art ID | Exact runtime file(s) | Source & Provenance | Status |
|---|---|---|---|
| ART-018 | `Assets/Resources/Art/World/art018_mist_*.png` (8 files) | Reused byte-identical from `v0.2.0`/`v0.3.0` (`OD3`, selected mist option `2A`) | v0.4.0 shipping |
| ART-019 | `Assets/Resources/Art/Ground/ground_region_000.png`–`ground_region_008.png` (9 files) | `v0.4.0` Revision 4 refined `6144 × 3456` RGB8 ground plates sliced directly from the `18432 × 10368` master; built-in ImageGen + registered processing ([handoff](../../docs/references/v0.4.0/delivery/HANDOFF.txt), [validation](../../docs/references/v0.4.0/delivery/validation-report.json), [checksums](../../docs/references/v0.4.0/delivery/SHA256SUMS.json)) | v0.4.0 shipping |
| ART-020 | `Assets/Resources/Art/Occluders/occluders_region_000.png`–`occluders_region_008.png` (9 files) | `v0.4.0` Revision 4 refined RGBA8 occluder atlases (`418` occluders / `583` unique cutouts); built-in ImageGen + registered atlas packing ([handoff](../../docs/references/v0.4.0/delivery/HANDOFF.txt), [repository handoff](../../docs/references/v0.4.0/delivery/REPOSITORY-HANDOFF.txt), [checksums](../../docs/references/v0.4.0/delivery/SHA256SUMS.json)) | v0.4.0 shipping |

---

## Historical / Retired Assets

### `v0.3.0` layered world art (`ART-019`–`ART-020`, superseded in `v0.4.0`)

In `v0.4.0`, the initial `v0.3.0` `ART-019` ground plates and `ART-020` occluder atlases (derived from the `v0.3.0` `18432 × 10368` master composed via 144 overlapping detailed crops using OpenAI built-in image generation and C#/System.Drawing packing; archived under `docs/references/v0.3.0/master/`, see [provenance](../../docs/references/v0.3.0/master/full-source-provenance.json), [validation](../../docs/references/v0.3.0/master/full-asset-validation.json), and [handoff](../../docs/references/v0.3.0/master/FULL-HANDOFF.txt)) were replaced in place by the `v0.4.0` Revision 4 assets. The 8 `ART-018` mist files remain shipping unchanged.

### `v0.2.0` world art (`ART-009`–`ART-018`)

In `v0.3.0`, the nine `v0.2.0` single-layer regional canvases (`art009_region_000.png`–`art017_region_008.png`, `3840 × 2160` RGB8) were retired from `Assets/Resources/Art/World/` to non-shipping macro geography baselines under `docs/references/v0.3.0/geography/region_000.png`–`region_008.png`. The 8 `ART-018` mist files remain shipping in `v0.3.0`.

All `v0.2.0` files were authored with OpenAI built-in image_gen and processed with Pillow/OpenCV under the owner's image-processing authorization, following the approved 3×3 references and selected mist option `2A`. No reference pixel colors were copied into runtime art (reference luminance was used only for geometric registration), and no third-party asset pack or separate third-party license is claimed.

| Art ID | Historical `v0.2.0` runtime path | Generated source(s) | Current Status |
|---|---|---|---|
| ART-009 | `Assets/Resources/Art/World/art009_region_000.png` | `authoring/region_000_generated.png` plus newly generated neighboring overlap contexts | Retired in `v0.3.0` (`docs/references/v0.3.0/geography/region_000.png`) |
| ART-010 | `Assets/Resources/Art/World/art010_region_001.png` | `authoring/region_001_generated.png` plus newly generated neighboring overlap contexts | Retired in `v0.3.0` (`docs/references/v0.3.0/geography/region_001.png`) |
| ART-011 | `Assets/Resources/Art/World/art011_region_002.png` | `authoring/region_002_generated.png` plus newly generated neighboring overlap contexts | Retired in `v0.3.0` (`docs/references/v0.3.0/geography/region_002.png`) |
| ART-012 | `Assets/Resources/Art/World/art012_region_003.png` | `authoring/region_003_generated.png` plus newly generated neighboring overlap contexts | Retired in `v0.3.0` (`docs/references/v0.3.0/geography/region_003.png`) |
| ART-013 | `Assets/Resources/Art/World/art013_region_004.png` | `authoring/region_004_generated.png` plus newly generated neighboring overlap contexts | Retired in `v0.3.0` (`docs/references/v0.3.0/geography/region_004.png`) |
| ART-014 | `Assets/Resources/Art/World/art014_region_005.png` | `authoring/region_005_generated.png` plus newly generated neighboring overlap contexts | Retired in `v0.3.0` (`docs/references/v0.3.0/geography/region_005.png`) |
| ART-015 | `Assets/Resources/Art/World/art015_region_006.png` | `authoring/region_006_generated.png` plus newly generated neighboring overlap contexts | Retired in `v0.3.0` (`docs/references/v0.3.0/geography/region_006.png`) |
| ART-016 | `Assets/Resources/Art/World/art016_region_007.png` | `authoring/region_007_generated.png` plus newly generated neighboring overlap contexts | Retired in `v0.3.0` (`docs/references/v0.3.0/geography/region_007.png`) |
| ART-017 | `Assets/Resources/Art/World/art017_region_008.png` | `authoring/region_008_generated.png` plus newly generated neighboring overlap contexts | Retired in `v0.3.0` (`docs/references/v0.3.0/geography/region_008.png`) |
| ART-018 | `Assets/Resources/Art/World/art018_mist_{north,east,south,west,nw,ne,se,sw}.png` | `authoring/mist_2A_generated.png`, `authoring/outer_001_generated.png`–`outer_008_generated.png`, and new core edge samples | Reused in `v0.3.0` (shipping) |

Source paths above are relative to [the authoring handoff](../../docs/references/v0.2.0/runtime-art-candidate-v001/README.txt). [Manifest](../../docs/references/v0.2.0/runtime-art-candidate-v001/manifest.json) records per-file SHA-256, source hashes, native sizes and processing; [prompts](../../docs/references/v0.2.0/runtime-art-candidate-v001/generation-prompts.json) record generation instructions.

### `v0.1.0` valley art candidate (`ART-001`–`ART-008`, retired in `v0.2.0`)

The 22 `3840 × 2160` PNG sprite layers (`ART-001`–`ART-008`) previously committed under `Assets/Resources/Art/Valley/` were retired and removed from `Assets/` in `v0.2.0`. All 22 images were generated for this project using OpenAI's built-in image_gen and processed with Sharp (with alpha-only normalization using Pillow on backdrop-tree and wildflower layers) under the owner's authorization. See [the decision record](../../docs/decisions.md), [exact filenames and family mapping](../../docs/references/v0.1.0-art-candidate/manifest.json), [per-file sources](../../docs/references/v0.1.0-art-candidate/sources.json), and [generation prompts](../../docs/references/v0.1.0-art-candidate/prompts.json).

| ART ID | Asset / Family | Historical `v0.1.0` path | Current Status |
|---|---|---|---|
| ART-001 | Base terrain (1 PNG) | `Assets/Resources/Art/Valley/art001_*.png` | Retired and removed in `v0.2.0` |
| ART-002 | Natural terrace and riverbank slopes (2 PNGs) | `Assets/Resources/Art/Valley/art002_*.png` | Retired and removed in `v0.2.0` |
| ART-003 | Waterfall and stream/river (2 PNGs) | `Assets/Resources/Art/Valley/art003_*.png` | Retired and removed in `v0.2.0` |
| ART-004 | Central pine and spring pool (2 PNGs) | `Assets/Resources/Art/Valley/art004_*.png` | Retired and removed in `v0.2.0` |
| ART-005 | Regional rock formations (6 PNGs) | `Assets/Resources/Art/Valley/art005_*.png` | Retired and removed in `v0.2.0` |
| ART-006 | Regional tree groups (4 PNGs) | `Assets/Resources/Art/Valley/art006_*.png` | Retired and removed in `v0.2.0` |
| ART-007 | Rear and foreground bamboo (2 PNGs) | `Assets/Resources/Art/Valley/art007_*.png` | Retired and removed in `v0.2.0` |
| ART-008 | Wildflowers, ferns and shrubs (3 PNGs) | `Assets/Resources/Art/Valley/art008_*.png` | Retired and removed in `v0.2.0` |
