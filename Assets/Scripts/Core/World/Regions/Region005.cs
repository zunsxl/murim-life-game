using System;

namespace Murim.Core.World
{
    internal static class Region005
    {
        internal static readonly RegionData Data = new RegionData(
            regionIndex: 5,
            derived: false,
            groundResource: "ground_region_005",
            occluderAtlasResource: "occluders_region_005",
            atlasWidthPx: 0,
            atlasHeightPx: 0,
            occluders: Array.Empty<OccluderDef>(),
            footprints: Array.Empty<Capsule>(),
            barriers: Array.Empty<BarrierLoop>(),
            probes: Array.Empty<MovementProbe>());
    }
}
