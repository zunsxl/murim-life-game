# v0.1.0 valley art candidate

The owner requested publication of this 22-layer candidate on PR #8 with **“Push it to the PR.”**
It is **not release-approved**: the strict 1:1 visual check is not passed and no quality-gate waiver exists.

![Generated composite preview, not a Unity screenshot](composite-1920x1080.png)

## Delivered art and evidence

- [22 PNG layers](../../../Assets/Resources/Art/Valley), covering ART-001–ART-008, use the exact filenames and sorting order in [manifest.json](manifest.json).
- [PNG format validation](technical-validation.json): 22/22 pass; 3840 × 2160, 8 bits/channel, non-interlaced, sRGB, one RGB base, 21 straight-alpha RGBA overlays, each below 32 MiB. This is an image-file check, not a repository gate or Unity test.
- [Layer contact sheet](layer-contact-sheet.png), [50% reference overlay](reference-overlay-50percent-NONSHIPPING.png), and [reference-left / candidate-right comparison](reference-left-composite-right-NONSHIPPING.png).
- [Sources](sources.json), [generation prompts](prompts.json), and [authoring/visual validation](validation.json).
- [Approved removal/reconstruction masks](../v0.1.0-masks/approved-masks.svg) and [mask coordinates](../v0.1.0-masks/approved-mask-regions.json). Approval is recorded in [decisions.md](../../decisions.md).

## Known limitations

The newly generated rock/foliage silhouettes and ground texture differ from the reference outside the approved reconstruction regions. Product release checks RC-3, RC-4 and RC-5 have not passed. Authoring registration corrections improve bounds and layering but do not establish exact reference fidelity.

Images were generated at **1672 × 941**, then resampled to the delivery canvas with the owner's authorization: **“Yes—use image processing to finish the layers”**. They are not native 4K paintings. The [implementation review](https://github.com/zunsxl/murim-life-game/pull/8#issuecomment-7248159409) reports Unity import and PlayMode checks on the previous candidate; the corrected PNGs still require reimport and an art-suite rerun on the implementation branch. No game code, Unity metadata, or project settings are changed by this art delivery.

## Alpha correction after implementation review

The original authoring validator incorrectly accepted any nonzero alpha maximum. Technical-spec `T-ART-03`
requires every RGBA layer to contain both alpha 0 and alpha 255. The backdrop trees had a maximum of 253;
the wildflowers had a maximum of 246.

Both coverage channels are now normalized using `round(alpha * 255 / previousMax)`. This corrects the whole
painted layer rather than inserting a test-only opaque pixel. Straight RGB values, fully transparent pixel
locations, canvas registration and ICC profiles are unchanged. Maximum alpha adjustments are 2 and 9 respectively.
The other 20 PNGs are byte-identical. Independent Sharp decoding verifies the exact endpoints for all 21 RGBA
layers, and the base remains RGB without alpha. See [correction measurements](alpha-correction.json) and
[updated file checks](technical-validation.json). Composite previews and file hashes have been refreshed.
This resolves the file-level blocker only; `RC-3`–`RC-5` remain unmet.

## Provenance and integration

All 22 layers were newly generated with built-in image_gen, with three targeted corrections to remove accidental steps and wall-like geometry. Sharp was used for alpha cleanup, authoring alignment, compositing, palette normalization and PNG export. No reference pixels were copied into the runtime PNGs. Prompts and sources are recorded per file; source/licensing acceptance remains the owner's decision.

Use [technical spec §4](../../specs/v0.1.0-technical.md#4-art-delivery-contracts) for import settings, including alpha transparency on all 22 files and Full Rect for the RGB terrain base. The [source inventory and credits](../../../Assets/Art/ART_README.md) now cover all eight families as requested by the latest review.

Everything in this review directory and the mask directory is **non-shipping**. Only the 22 intended asset PNGs are placed under `Assets/Resources/Art/Valley`. Candidate publication is not permission to ship, waive visual requirements or merge the PR.
