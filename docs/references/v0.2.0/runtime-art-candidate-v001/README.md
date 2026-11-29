# v0.2.0 world art delivery candidate

Nine new regional canvases and eight exterior mist pieces follow PR #10's technical delivery contract and the approved 3×3 layout. The selected mist direction is **2A**.

![Assembled art preview](review/WORLD_assembled_preview_v001.png)

This is an assembled raster-art preview, not an integrated-game screenshot.

## Delivery

- Exactly 17 opaque RGB PNGs at the contract paths under `Assets/Resources/Art/World`.
- Nine 3840×2160 region images; two 11520×320 bands, two 320×6480 bands, and four 320×320 corners.
- Every image is 8-bit, sRGB, non-interlaced, has no alpha/tRNS, and is below 32 MiB.
- All 32 touching-edge checks pass; maximum per-channel mean absolute difference is 6.16849 against a limit of 16.
- Art-quality gate passes with zero findings. Unity metadata check is skipped because the integration has not supplied `.meta` files.
- Eighteen newly generated source paintings, generation prompts, per-file hashes and native dimensions are supplied here. The original reference archive remains unchanged.

## Review and integration limits

**The generator returned sub-4K source paintings.** Final PNGs are resampled to the required dimensions; they are not native 4K renders. Owner review of fidelity and maximum-zoom sharpness remains necessary. This delivery does not waive that requirement or claim release-ready quality.

The nine core candidate PNGs stayed byte-identical while eight new exterior paintings replaced mirrored outer-context terrain. All runtime colors come from new artwork. Geometric registration uses the approved reference only to determine displacement. The exterior mist continues newly authored terrain at its inner edge and does not overlap the core.

Unity import settings, scene integration, the retirement of the old Valley art, build verification and owner playtests remain with ARCH-002/ARCH-003. No game code or Unity metadata changes are included. Current game captures would still show the old implementation.

See [manifest](manifest.json), [generation prompts](generation-prompts.json), [raster checks](review/raster-validation.json), [gate result](review/art-quality-gate.txt), [internal seams](review/WORLD_internal_seams_v001.png), and [camera review](review/WORLD_camera_review_v001.png). All review and authoring files are non-shipping evidence; only the 17 PNGs at the contract destination are proposed runtime inputs.
