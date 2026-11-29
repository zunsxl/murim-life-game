# v0.2.0 world art reference handoff

[Download the original complete ZIP](https://github.com/zunsxl/murim-life-game/raw/refs/heads/v0.2.0-spec/docs/references/v0.2.0/world-art-handoff-v001.zip)
or open [the archive file](world-art-handoff-v001.zip) and choose **Download raw file**.

The archive is the unchanged complete package, not either of the two split ZIPs.
It contains 124 files and is 300,275,272 bytes (286.36 MiB).

```text
SHA-256: e4c1943092674747608c5efedfd57b625bb6a96bf9fda3684148751c6ce60a61
```

## Contents and use

Extract the ZIP and open `world-art-handoff-v001/index.html` locally. The package includes
nine clean region references, annotated copies, top-down planning layouts, detail sheets,
PSD/SVG sources, the world atlas, overlap references, twelve seam comparisons, an art guide,
manifest, checksums, approval record and change log.

All nine region paintings are approved visual references; REGION_000 is the selected starting
landscape at grid (6,6). The atlas and layout interpretations remain planning proposals.
PSDs contain the flattened approved painting plus editable guide layers; they do not contain
independently separated terrain, water or vegetation artwork.

Everything in this package is reference art or supporting documentation. It is not a shipping
runtime asset package, heightmap, terrain mesh, collision map or navmesh. Physical scale, camera
calibration and production formats still need agreement with the software architect. This
handoff does not approve a product or technical specification for v0.2.0.

## Git LFS

The complete ZIP is tracked through Git LFS. To retrieve it from a checkout of this branch:

```sh
git lfs install
git lfs pull --include="docs/references/v0.2.0/world-art-handoff-v001.zip"
```

Use the direct file download above if you only need the package. Verify the SHA-256 after
downloading; a small text pointer is not the actual ZIP. No game code, Unity data or runtime
assets are changed by this handoff.
