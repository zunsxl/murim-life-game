# Project Vision

## Setting & Tone

A single-player Unity game set in the martial world of **Murim**—a grounded martial society of sects, disciples,
training grounds, rival schools, mountain valleys, and cultivation.

- **Murim:** martial society, sect identity, discipline, rank, training grounds, grounded clothing and equipment.
- **Wuxia:** wandering martial artists, mountain monasteries, courtyards, bamboo groves, stone paths, rivers, and
  restrained displays of extraordinary martial skill.
- **Xuanhuan:** cultivation realms, spirit stones, seclusion, and supernatural phenomena—used deliberately where
  explicitly approved in [docs/scope.md](scope.md).

## Core Experience Pillars

*(To be confirmed and expanded by the owner.)*

1. **Readable, atmospheric martial world** at the game's working camera angle and zoom.
2. **Clear player feedback** for every action, state, and outcome.

## Roadmap

| Milestone | Version | Status | Summary |
|---|---|---|---|
| Initial playable slice | `v0.1.0` | Released (2026-11-29; manual playtest & `RC-3`–`RC-5` pending) | 1:1 reference map recreation of the natural mountain valley with clamped pan, zoom, and exact-framing reset (specified in `docs/specs/v0.1.0.md`). |
| 3×3 world expansion | `v0.2.0` | Released (2026-11-29; manual playtest `PT-1`–`PT-9` pending) | Continuous 3×3 natural mountain valley (`REGION_000`–`REGION_008`) with 17 opaque sprites, static exterior mist border (`ART-018`), 3×3 camera bounds, and 1-region zoom-out cap (specified in `docs/specs/v0.2.0.md`). |
| World asset expansion | `v0.3.0` | Candidate on `main` (unreleased; manual playtest `PT-1`–`PT-10` pending) | Continuous-landscape 3×3 derivation (`ART-019` ground plates, `ART-020` occluder atlases, reused `ART-018` mist), gameplay zoom (`1.5` launch, `3.0` close zoom), Y-depth sorting, local canopy fade, and aligned collision/fords (specified in `docs/specs/v0.3.0.md`). |
