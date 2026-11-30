namespace Murim.Core.World
{
    /// <summary>
    /// Packed occluder atlas rectangle (Unity bottom-left pixel coordinates) and world bottom-left origin in cu.
    /// </summary>
    public readonly struct AtlasCutout
    {
        public int AtlasX { get; }
        public int AtlasY { get; }
        public int WidthPx { get; }
        public int HeightPx { get; }
        public float WorldMinX { get; }
        public float WorldMinY { get; }

        public AtlasCutout(int atlasX, int atlasY, int widthPx, int heightPx, float worldMinX, float worldMinY)
        {
            AtlasX = atlasX;
            AtlasY = atlasY;
            WidthPx = widthPx;
            HeightPx = heightPx;
            WorldMinX = worldMinX;
            WorldMinY = worldMinY;
        }

        public RectCu WorldRect => new RectCu(
            WorldMinX,
            WorldMinY,
            WorldMinX + (WidthPx / WorldScale.PixelsPerCu),
            WorldMinY + (HeightPx / WorldScale.PixelsPerCu));
    }
}
