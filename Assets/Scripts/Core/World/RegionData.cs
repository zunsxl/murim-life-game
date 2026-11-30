namespace Murim.Core.World
{
    /// <summary>
    /// Derived runtime metadata, occluder atlas cutouts, collision primitives, and probes for one world region.
    /// </summary>
    public sealed class RegionData
    {
        public int RegionIndex { get; }
        public bool Derived { get; }
        public string GroundResource { get; }
        public string OccluderAtlasResource { get; }
        public int AtlasWidthPx { get; }
        public int AtlasHeightPx { get; }
        public OccluderDef[] Occluders { get; }
        public Capsule[] Footprints { get; }
        public BarrierLoop[] Barriers { get; }
        public MovementProbe[] Probes { get; }

        public RegionData(
            int regionIndex,
            bool derived,
            string groundResource,
            string occluderAtlasResource,
            int atlasWidthPx,
            int atlasHeightPx,
            OccluderDef[] occluders,
            Capsule[] footprints,
            BarrierLoop[] barriers,
            MovementProbe[] probes)
        {
            RegionIndex = regionIndex;
            Derived = derived;
            GroundResource = groundResource;
            OccluderAtlasResource = occluderAtlasResource;
            AtlasWidthPx = atlasWidthPx;
            AtlasHeightPx = atlasHeightPx;
            Occluders = occluders;
            Footprints = footprints;
            Barriers = barriers;
            Probes = probes;
        }
    }
}
