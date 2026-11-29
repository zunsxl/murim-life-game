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
