# Art Inventory & Credits

This document tracks committed production art assets, their `ART-XXX` inventory IDs, sources, and licensing/attribution credits.

> Visual reference images belong in `docs/references/` and are **never** committed here as shipping art.

## Committed Assets

| ART ID | Asset / Family | Path | Source & License | Version Added |
|---|---|---|---|---|
| ART-001 | Base terrain (1 PNG) | `Assets/Resources/Art/Valley/art001_*.png` | Built-in image_gen; owner-authorized generation and processing; see provenance below | v0.1.0 candidate |
| ART-002 | Natural terrace and riverbank slopes (2 PNGs) | `Assets/Resources/Art/Valley/art002_*.png` | Built-in image_gen; see provenance below | v0.1.0 candidate |
| ART-003 | Waterfall and stream/river (2 PNGs) | `Assets/Resources/Art/Valley/art003_*.png` | Built-in image_gen; see provenance below | v0.1.0 candidate |
| ART-004 | Central pine and spring pool (2 PNGs) | `Assets/Resources/Art/Valley/art004_*.png` | Built-in image_gen; see provenance below | v0.1.0 candidate |
| ART-005 | Regional rock formations (6 PNGs) | `Assets/Resources/Art/Valley/art005_*.png` | Built-in image_gen; see provenance below | v0.1.0 candidate |
| ART-006 | Regional tree groups (4 PNGs) | `Assets/Resources/Art/Valley/art006_*.png` | Built-in image_gen; see provenance below | v0.1.0 candidate |
| ART-007 | Rear and foreground bamboo (2 PNGs) | `Assets/Resources/Art/Valley/art007_*.png` | Built-in image_gen; see provenance below | v0.1.0 candidate |
| ART-008 | Wildflowers, ferns and shrubs (3 PNGs) | `Assets/Resources/Art/Valley/art008_*.png` | Built-in image_gen; see provenance below | v0.1.0 candidate |

## Credits & Licenses

All 22 candidate images were generated for this project using OpenAI's built-in image_gen, then
processed with Sharp under the owner's authorization. The backdrop-tree and wildflower layers received
an alpha-only normalization using Pillow to satisfy technical-spec test `T-ART-03`.

The owner requested generation, authorized image processing, and instructed publication to PR #8.
See [the decision record](../../docs/decisions.md), [exact filenames and family mapping](../../docs/references/v0.1.0-art-candidate/manifest.json),
[per-file sources](../../docs/references/v0.1.0-art-candidate/sources.json), and
[generation prompts](../../docs/references/v0.1.0-art-candidate/prompts.json).
No reference-image pixels or third-party asset packs were copied into these runtime PNGs.
No separate third-party asset license is asserted by this inventory; source/licensing acceptance remains
the owner's decision. The supplied reference is non-shipping review material.

These files remain an art candidate: visual acceptance `RC-3`–`RC-5` has not passed.
Credits and file-format compliance do not grant release approval.

## v0.2.0 world art candidate (ART-009–ART-018)

Owner-authorized new image generation for PR #10, following the approved 3×3 references and selected mist option 2A. These are production-target PNG candidates, not release-approved art. All files below were authored with OpenAI built-in image_gen and processed with Pillow/OpenCV under the existing image-processing authorization. No reference pixel colors were copied into runtime art; reference luminance was used only for geometric registration. No third-party asset pack or separate third-party license is claimed.

| Art ID | Exact runtime file | Generated source(s) | Status |
|---|---|---|---|
| ART-009 | `Assets/Resources/Art/World/art009_region_000.png` | `authoring/region_000_generated.png` plus newly generated neighboring overlap contexts | v0.2.0 candidate |
| ART-010 | `Assets/Resources/Art/World/art010_region_001.png` | `authoring/region_001_generated.png` plus newly generated neighboring overlap contexts | v0.2.0 candidate |
| ART-011 | `Assets/Resources/Art/World/art011_region_002.png` | `authoring/region_002_generated.png` plus newly generated neighboring overlap contexts | v0.2.0 candidate |
| ART-012 | `Assets/Resources/Art/World/art012_region_003.png` | `authoring/region_003_generated.png` plus newly generated neighboring overlap contexts | v0.2.0 candidate |
| ART-013 | `Assets/Resources/Art/World/art013_region_004.png` | `authoring/region_004_generated.png` plus newly generated neighboring overlap contexts | v0.2.0 candidate |
| ART-014 | `Assets/Resources/Art/World/art014_region_005.png` | `authoring/region_005_generated.png` plus newly generated neighboring overlap contexts | v0.2.0 candidate |
| ART-015 | `Assets/Resources/Art/World/art015_region_006.png` | `authoring/region_006_generated.png` plus newly generated neighboring overlap contexts | v0.2.0 candidate |
| ART-016 | `Assets/Resources/Art/World/art016_region_007.png` | `authoring/region_007_generated.png` plus newly generated neighboring overlap contexts | v0.2.0 candidate |
| ART-017 | `Assets/Resources/Art/World/art017_region_008.png` | `authoring/region_008_generated.png` plus newly generated neighboring overlap contexts | v0.2.0 candidate |
| ART-018 | `Assets/Resources/Art/World/art018_mist_north.png` | `authoring/mist_2A_generated.png`, `authoring/outer_001_generated.png`–`outer_008_generated.png`, and new core edge samples | v0.2.0 candidate |
| ART-018 | `Assets/Resources/Art/World/art018_mist_east.png` | `authoring/mist_2A_generated.png`, `authoring/outer_001_generated.png`–`outer_008_generated.png`, and new core edge samples | v0.2.0 candidate |
| ART-018 | `Assets/Resources/Art/World/art018_mist_south.png` | `authoring/mist_2A_generated.png`, `authoring/outer_001_generated.png`–`outer_008_generated.png`, and new core edge samples | v0.2.0 candidate |
| ART-018 | `Assets/Resources/Art/World/art018_mist_west.png` | `authoring/mist_2A_generated.png`, `authoring/outer_001_generated.png`–`outer_008_generated.png`, and new core edge samples | v0.2.0 candidate |
| ART-018 | `Assets/Resources/Art/World/art018_mist_nw.png` | `authoring/mist_2A_generated.png`, `authoring/outer_001_generated.png`–`outer_008_generated.png`, and new core edge samples | v0.2.0 candidate |
| ART-018 | `Assets/Resources/Art/World/art018_mist_ne.png` | `authoring/mist_2A_generated.png`, `authoring/outer_001_generated.png`–`outer_008_generated.png`, and new core edge samples | v0.2.0 candidate |
| ART-018 | `Assets/Resources/Art/World/art018_mist_se.png` | `authoring/mist_2A_generated.png`, `authoring/outer_001_generated.png`–`outer_008_generated.png`, and new core edge samples | v0.2.0 candidate |
| ART-018 | `Assets/Resources/Art/World/art018_mist_sw.png` | `authoring/mist_2A_generated.png`, `authoring/outer_001_generated.png`–`outer_008_generated.png`, and new core edge samples | v0.2.0 candidate |

Source paths above are relative to [the authoring handoff](../../docs/references/v0.2.0/runtime-art-candidate-v001/README.txt). [Manifest](../../docs/references/v0.2.0/runtime-art-candidate-v001/manifest.json) records per-file SHA-256, source hashes, native sizes and processing; [prompts](../../docs/references/v0.2.0/runtime-art-candidate-v001/generation-prompts.json) record generation instructions.

The generator returned sub-4K paintings (regional contexts about 1559×1009). The delivered region PNGs are resampled to 3840×2160, not native 4K paintings. Dimension and seam checks do not establish maximum-zoom sharpness or exact reference fidelity. Unity importer, integration, release-build and owner visual/playtest acceptance remain pending. ARCH-002 owns retirement of the old Valley set; this art-only delivery does not remove assets still used by the current game.

## v0.3.0 layered world art (`ART-018`–`ART-020`)

In `v0.3.0`, the nine `v0.2.0` region canvases (`art009_region_000.png`–`art017_region_008.png`) were retired from `Assets/Resources/Art/World/` to non-shipping macro geography references under `docs/references/v0.3.0/geography/region_000.png`–`region_008.png`. Shipping runtime art consists of 26 PNGs: the 8 unchanged `ART-018` perimeter mist sprites (`Assets/Resources/Art/World/art018_*.png`), 9 `ART-019` derived continuous regional ground plates (`Assets/Resources/Art/Ground/ground_region_000.png`–`008.png`), and 9 `ART-020` derived regional occluder cutout atlases (`Assets/Resources/Art/Occluders/occluders_region_000.png`–`008.png`).

All `ART-019` and `ART-020` files were derived from the owner-authorized `18432 × 10368` continuous 3×3 master composition (`320` px/wu) using built-in OpenAI image generation for ground cleanup/underpainting and transparent subject extraction, plus C#/System.Drawing registered cropping, padding, atlas packing, and lossless RGB8/RGBA8 sRGB PNG encoding. No third-party asset packs or separate third-party licenses are claimed; sourcing and licensing acceptance remain the owner's decision.

| Art ID | Exact runtime file | Source & Provenance | Status |
|---|---|---|---|
| ART-018 | `Assets/Resources/Art/World/art018_mist_*.png` (8 files) | Reused byte-identical from `v0.2.0` (`OD3`) | v0.3.0 shipping |
| ART-019 | `Assets/Resources/Art/Ground/ground_region_000.png`–`ground_region_008.png` (9 files) | Derived `6144 × 3456` RGB8 ground plates from the 3×3 master; built-in OpenAI image generation + System.Drawing registration ([provenance](../../docs/references/v0.3.0/master/full-source-provenance.json)) | v0.3.0 shipping |
| ART-020 | `Assets/Resources/Art/Occluders/occluders_region_000.png`–`occluders_region_008.png` (9 files) | Derived RGBA8 occluder atlases (418 occluders / 583 cutouts); built-in OpenAI image generation + System.Drawing atlas packing ([handoff](../../docs/references/v0.3.0/master/FULL-HANDOFF.txt), [provenance](../../docs/references/v0.3.0/master/full-source-provenance.json)) | v0.3.0 shipping |
