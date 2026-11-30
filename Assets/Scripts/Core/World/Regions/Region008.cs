using System;

namespace Murim.Core.World
{
    internal static class Region008
    {
        internal static readonly RegionData Data = new RegionData(
            regionIndex: 8,
            derived: false,
            groundResource: "ground_region_008",
            occluderAtlasResource: "occluders_region_008",
            atlasWidthPx: 0,
            atlasHeightPx: 0,
            occluders: Array.Empty<OccluderDef>(),
            footprints: Array.Empty<Capsule>(),
            barriers: Array.Empty<BarrierLoop>(),
            probes: Array.Empty<MovementProbe>());
    }
}
