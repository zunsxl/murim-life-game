# v0.1.0 valley art candidate

The owner requested publication of this 22-layer candidate on PR #8 with **“Push it to the PR.”**
It is **not release-approved**: the strict 1:1 visual check is not passed and no quality-gate waiver exists.

![Generated composite](composite-1920x1080.png)

## Delivered art and evidence

- [22 PNG layers](../../../Assets/Resources/Art/Valley), covering ART-001–ART-008, use the exact filenames and sorting order in [manifest.json](manifest.json).
- [PNG format validation](technical-validation.json): 22/22 pass; 3840 × 2160, 8 bits/channel, non-interlaced, sRGB, one RGB base, 21 straight-alpha RGBA overlays, each below 32 MiB. This is an image-file check, not a repository gate or Unity test.
- [Layer contact sheet](layer-contact-sheet.png), [50% reference overlay](reference-overlay-50percent-NONSHIPPING.png), and [reference-left / candidate-right comparison](reference-left-composite-right-NONSHIPPING.png).
- [Sources](sources.json), [generation prompts](prompts.json), and [authoring/visual validation](validation.json).
- [Approved removal/reconstruction masks](../v0.1.0-masks/approved-masks.svg) and [mask coordinates](../v0.1.0-masks/approved-mask-regions.json). Approval is recorded in [decisions.md](../../decisions.md).

## Known limitations

The newly generated rock/foliage silhouettes and ground texture differ from the reference outside the approved reconstruction regions. Product release checks RC-3, RC-4 and RC-5 have not passed. Authoring registration corrections improve bounds and layering but do not establish exact reference fidelity.

Images were generated at **1672 × 941**, then resampled to the delivery canvas with the owner's authorization: **“Yes—use image processing to finish the layers”**. They are not native 4K paintings. Unity imports, maximum-zoom runtime inspection, build captures, and release-package checks have not run. No game code, Unity metadata, or project settings are changed by this art delivery.

## Provenance and integration

All 22 layers were newly generated with built-in image_gen, with three targeted corrections to remove accidental steps and wall-like geometry. Sharp was used for alpha cleanup, authoring alignment, compositing, palette normalization and PNG export. No reference pixels were copied into the runtime PNGs. Prompts and sources are recorded per file; source/licensing acceptance remains the owner's decision.

Use [technical spec §4](../../specs/v0.1.0-technical.md#4-art-delivery-contracts) for import settings, including alpha transparency on all 22 files and Full Rect for the RGB terrain base. The source inventory in `Assets/Art/ART_README.md` still needs synchronization by the owner/documentation role; the Designer profile excludes edits to that file.

Everything in this review directory and the mask directory is **non-shipping**. Only the 22 intended asset PNGs are placed under `Assets/Resources/Art/Valley`. Candidate publication is not permission to ship, waive visual requirements or merge the PR.
