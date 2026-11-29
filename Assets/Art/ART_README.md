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
