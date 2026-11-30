namespace Murim.Core.World
{
    /// <summary>
    /// Derived standing occluder metadata: ground-contact anchor, atlas cutouts, canopy fade box, and blocking footprint.
    /// </summary>
    public readonly struct OccluderDef
    {
        public string Id { get; }
        public OcclusionMode Mode { get; }
        public float AnchorX { get; }
        public float AnchorY { get; }
        public AtlasCutout BaseCutout { get; }
        public bool HasCanopy { get; }
        public AtlasCutout CanopyCutout { get; }
        public RectCu FadeRect { get; }
        public bool HasFootprint { get; }
        public Capsule Footprint { get; }

        public OccluderDef(
            string id,
            OcclusionMode mode,
            float anchorX,
            float anchorY,
            AtlasCutout baseCutout,
            bool hasCanopy,
            AtlasCutout canopyCutout,
            RectCu fadeRect,
            bool hasFootprint,
            Capsule footprint)
        {
            Id = id;
            Mode = mode;
            AnchorX = anchorX;
            AnchorY = anchorY;
            BaseCutout = baseCutout;
            HasCanopy = hasCanopy;
            CanopyCutout = canopyCutout;
            FadeRect = fadeRect;
            HasFootprint = hasFootprint;
            Footprint = footprint;
        }
    }
}
