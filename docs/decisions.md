# Decisions Log

Authoritative record of owner decisions, spec approvals, art direction choices, architectural/balance decisions,
and explicit quality-gate waivers. Update an existing entry rather than recording the same decision twice.

## Standing rules

- **Owner authority:** Only the owner approves product specs, approves technical specs, chooses art directions,
  authorizes merges to `main`, and grants quality-gate waivers.
- **Art changes shown before build:** Visual direction changes and new art items are reviewed via text options and
  illustrative comparison mockups before spec approval.
- **Branch naming:** Use `vX.Y.Z-spec`, `vX.Y.Z-impl`, `vX.Y.Z-impl-ARCH-NNN`, and `vX.Y.Z-docs`. Never name a
  branch `vX.Y.Z` (reserved for release tags).

## Art sourcing rules

| Rule | Policy |
|---|---|
| Production art sourcing | Owner obtains and commits production art; sourcing and licensing are the owner's decision. |
| Illustrative mockups | Allowed before approval using any method, including AI image generation, existing project art, composites, or manual edits. Mockups are illustrative only and are not committed as runtime assets. |
| Shipping exclusions | Never ship watermarked previews, unverified third-party extracts, or reference images from `docs/references/`. |

## Quality-gate waivers

To waive a specific blocking deterministic gate finding, record an entry here containing `WAIVED: <FINDING-ID>`
(for example, `WAIVED: CQ-F-001`), the owner's reason, and the version.

| Finding ID | Status | Version | Reason |
|---|---|---|---|
| — | *(No active waivers)* | — | — |

## Version decisions

### v0.2.0 *(World reference handoff; product and technical specs not yet approved)*

| Topic | Decision | Reason | Link |
|---|---|---|---|
| Central 3x3 world visual reference approval and publication | All nine region paintings (`REGION_000`–`REGION_008`) are approved visual references, with the selected latest refined landscape as `REGION_000` at (6,6). Publish the unchanged complete handoff ZIP on `v0.2.0-spec`, based on `main`. Newly inferred atlas/layout geometry and engine mapping remain proposed; no runtime asset, product-spec or technical-spec approval is implied. | Owner selected `"Latest refined expanded landscape"`, instructed `"Mark all nine regions approved"`, then requested `"create me a pull-request called v0.2.0-spec off main and upload the original complete package there."` | [Complete reference handoff](references/v0.2.0/README.md) |

### v0.1.0 *(Spec Draft 4 — awaiting owner approval)*

| Topic | Decision | Reason | Link |
|---|---|---|---|
| Fresh-start baseline & version | `v0.1.0` is the fresh-start baseline with a single fixed, authored 1:1 map (no seeded/procedural variation), superseding earlier seeded-world and `v0.1.0` roadmap wording in `docs/vision.md` and `docs/project-profile.md`. | Authoritative reference recreation requires exact fixed layout; owner instructed `1A` and `Q3B` ("v0.1.0 will be the fresh start and the new baseline"). | [v0.1.0.md · Design principles](specs/v0.1.0.md#design-principles) |
| Camera & exploration bounds | Launch at exact reference framing; allow clamped pan (`WASD`/Arrows, right/middle-mouse drag, no edge pan), zoom (scroll wheel toward cursor; `=`, `+`, Numpad `+`, `-`, Numpad `-` toward viewport center), and reset (`R`/`Home`), with camera angle locked and exploration clamped strictly inside reference borders (no off-frame terrain). Opposing pan keys cancel; mouse drag overrides keyboard pan while held. | Owner selected `2C`, `Q1B`, `Q2A`, and accepted `D5` plus proposed defaults 1, 3, and 4. | [v0.1.0.md · Controls](specs/v0.1.0.md#controls) |
| Central water pool | Preserve the central water pool as a natural spring/rock pool around the central tree; remove only the built stone enclosure and replace its rim with natural rocks and mossy bank. | Owner selected `3B` to preserve natural water feature while removing masonry. | [v0.1.0.md · Design principles](specs/v0.1.0.md#design-principles) |
| Retaining wall reconstruction | Reconstruct removed stone retaining walls (upper terrace and near riverbank) as natural earthen/grassy slopes with scattered boulders and vegetation, preserving exact elevation steps. | Owner selected `4A` to match surrounding valley hillside naturally. | [v0.1.0.md · Design principles](specs/v0.1.0.md#design-principles) |
| Paths & UI-occluded corners | Replace all constructed/worn paths and stone steps with continuous natural groundcover; reconstruct UI-occluded corners seamlessly to match adjacent natural terrain, gated by pre-implementation masks. | Owner accepted `D1` and `D2`. | [v0.1.0.md · Features](specs/v0.1.0.md#features) |
| Presentation & lighting | Completely static visual scene, silent, and locked to the reference scene's warm golden-hour lighting and clear atmosphere. | Owner selected `5C` and accepted `D3`. | [v0.1.0.md · Out of scope](specs/v0.1.0.md#out-of-scope) |
| Direct launch, display mode & lifecycle | Launch directly into a resizable widescreen window (defaulting to a reference-matching size) with no main menu, HUD, or gameplay UI; support clean exit via `Esc` or standard window close; keep the view intact and silent on focus loss, minimize, or resize without stuck keys. | Owner accepted `D4` and proposed default 2. | [v0.1.0.md · Edge cases](specs/v0.1.0.md#edge-cases) |
| Reference asset non-shipping & verification | Ship only the recreated 1:1 environment; never ship the reference image inside the player build. Verify externally at reference resolution/framing via side-by-side and opacity overlay. | Owner clarified in Q6 (`Build the copy and ship the copy, not the reference art`). | [v0.1.0.md · Release acceptance](specs/v0.1.0.md#release-acceptance) |
| Aspect ratio handling | Preserve exact reference framing across displays using letterboxing/pillarboxing on non-matching aspect ratios and clean scaling on matching widescreen resolutions. | Owner delegated Q7 and accepted `D6`. | [v0.1.0.md · Edge cases](specs/v0.1.0.md#edge-cases) |
| Superseded doc cleanup & scope sync | Owner authorized direct removal of conflicting seeded-world and old `v0.1.0` roadmap wording from `docs/vision.md` and `docs/project-profile.md`, and syncing `docs/scope.md` line 20 on the `v0.1.0-spec` branch. | Owner selected `Q3B` and `6A`. | [scope.md · Milestone Status](scope.md#milestone-status) |
| Art requirements inventory (`ART-001`–`ART-008`) & direction | Approved 8-item / 22-variant `v0.1.0` runtime art inventory (`ART-001`–`ART-008`, all `New`) under layered 2.5D hand-painted valley direction (`2A`, static regional depth bands; per-boulder/per-tree unit sorting deferred to `v0.2.0+`), with low mossy river-stone/earth central pool rim (`3A`, `ART-004`), grass-and-moss earthen slopes with boulder accents (`4A`, `ART-002`), `F-04` visual masks tracked as non-shipping review artifacts (`D2`), and `docs/art-direction.md` left unchanged (`D3`). | Owner provided authoritative reference image (`1A`), confirmed `2A`/`3A`/`4A`/static regional depth bands/`D1`–`D5` (`defaults ok`), and approved with quote: `"Approved. Push it to the PR."` | [v0.1.0.md · Art requirements](specs/v0.1.0.md#art-requirements) |
| Art inventory timing & pre-approval mockup waiver (`v0.1.0`) | Populated `## Art requirements` in `docs/specs/v0.1.0.md` before final product-spec approval (`6A` / spec Open Question 1 = `5A`, ready for PM closure), and waived pre-approval illustrative comparison mockups from Standing Rule *"Art changes shown before build"* for `v0.1.0` (visual review anchored by the authoritative 1:1 reference image and gated by `F-04` pre-implementation masks). | Owner instructed no art generation yet, accepted `5A` and `6A` (`defaults ok`), and approved (`"Approved. Push it to the PR."`). | [v0.1.0.md · Art requirements](specs/v0.1.0.md#art-requirements) |
| Technical: reference canvas & project stack | Reference canvas fixed at `1920 × 1080` (`16:9`); the reference file `docs/references/v0.1.0-reference.webp` is `1896 × 1066` and is resampled to the canvas for comparison; Unity 6.3 LTS, URP 2D Renderer, Gamma color space, Input System, Mono; uGUI/TextMesh Pro not added until a version has an interface. | Owner supplied the reference image and instructed `"No, just assume 1920x1080."` (2026-11-29). Gamma blending matches the paint-program composite used for the 1:1 comparison. | [v0.1.0-technical.md · Conventions](specs/v0.1.0-technical.md#2-conventions-and-shared-contracts) |
| Technical: camera balance | Zoom range `1.0`–`2.0` (`zoomMax` tunable), wheel step `1.10` per detent, key zoom `1.0`/s, key pan `0.8` view heights/s, immediate motion with no smoothing or inertia; tunables in `Assets/StreamingAssets/Data/camera.json`. | `2.0` gives one texel per pixel with 2× art at the default window; no inertia makes exact reset and exact return to the reference framing true by construction. | [v0.1.0-technical.md · Camera rules](specs/v0.1.0-technical.md#33-camera-rules-f-05) |
| Technical: art delivery format & layer stack | 22 full-canvas `3840 × 2160` PNG layers (one per approved variant) under `Assets/Resources/Art/Valley`, fixed back-to-front `sortingOrder`, BC7, no per-layer placement data. | Full-canvas registration removes every code-side alignment error for a 1:1 recreation; about `232 MiB` texture memory is acceptable on Windows desktop. | [v0.1.0-technical.md · Art delivery contracts](specs/v0.1.0-technical.md#4-art-delivery-contracts) |
| Technical spec approval | Owner approved `docs/specs/v0.1.0-technical.md` at commit `3a2c101` after both deterministic gates (`requirements-architecture`, `security-privacy`) passed with 0 findings. Subsequent owner-instructed amendments fixed the `1920 × 1080` canvas against the `1896 × 1066` reference file (`b189f7f`) and resolved technical-review findings (PlayMode/EditMode test assembly split, `ARCH-001`/`003`/`004` release-build gate sequencing, Unity 6 `UniformAcrossAllPlatforms` scroll behavior, committed URP 2D unlit sprite material, `DevCapture`/`T-BLD-02`/`T-BLD-04` fixes, input/config/window hardening, and `docs/project-profile.md` sync). | Owner instructions in chat on 2026-11-29 (`"Approve and push"` and `"Make the changes yourself, then push it to the PR."`). | [v0.1.0-technical.md](specs/v0.1.0-technical.md) |
| F-04 removal/reconstruction mask agreement | Approved the 38 removal/reconstruction mask regions presented in this chat; their geometry is preserved in the committed non-shipping SVG and coordinate inventory. | Owner reply: `"Approved"`. This approves mask boundaries only, not generated-art fidelity or release acceptance. | [Approved masks](references/v0.1.0-masks/approved-masks.svg) · [Coordinates](references/v0.1.0-masks/approved-mask-regions.json) |
| Art candidate generation, processing and publication | Authorized generating the 22 art layers, image processing for sizing/alignment/transparency/compositing, and publishing the resulting candidate to PR #8. Following implementation review, corrected the backdrop-tree and wildflower alpha endpoints and synchronized the source credits. Corrected PNG checks pass; strict 1:1 visual acceptance remains unmet. The reviewer reports Unity checks on the prior candidate; corrected assets require reimport and retesting. No art deferral, quality-gate waiver or release approval is granted. | Owner requests: `"Generate the art in accordance to the contract in the technical-spec."`, `"Yes—use image processing to finish the layers"`, `"Push it to the PR."`, and `"Review the latest PR comment and start work."` The latest review requested alpha corrections and source credits. | [Candidate and evidence](references/v0.1.0-art-candidate/README.md) · [Review](https://github.com/zunsxl/murim-life-game/pull/8#issuecomment-7248159409) |
