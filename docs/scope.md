# Project Scope

Defines what is in scope and out of scope for the project and tracks milestone status. Changes to project scope
require an owner decision recorded in [docs/decisions.md](decisions.md).

## In Scope

- Offline, single-player Windows (x64) Unity game.
- Incremental, versioned milestones (`vX.Y.Z`) each defined by an approved product spec in `docs/specs/vX.Y.Z.md`.

## Out of Scope (Current)

- Online multiplayer, accounts, telemetry, or cloud services.
- Third-party modding SDKs (unless explicitly introduced by a future approved spec).

## Milestone Status

| Version | Spec | Status | Notes |
|---|---|---|---|
| `v0.1.0` | [docs/specs/v0.1.0.md](specs/v0.1.0.md) | Released (2026-11-29) | 1:1 reference map recreation baseline; manual playtest (`PT-2`–`PT-9`) and visual acceptance (`RC-3`–`RC-5`) pending |
| `v0.2.0` | [docs/specs/v0.2.0.md](specs/v0.2.0.md) | Released (2026-11-29) | 3×3 mountain valley expansion and art refinement (`ART-009`–`ART-018`); manual playtest (`PT-1`–`PT-9`) pending |
| `v0.3.0` | [docs/specs/v0.3.0.md](specs/v0.3.0.md) | Candidate on `main` (unreleased) | Continuous-landscape 3×3 derivation (`ART-018`–`ART-020`), gameplay zoom, Y-depth sorting, local canopy fade, and deterministic collision; manual playtest (`PT-1`–`PT-10`) pending |
