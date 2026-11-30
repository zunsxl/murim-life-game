namespace Murim.Core.World
{
    /// <summary>
    /// Shared human-scale, master-canvas, and pixel-density constants with deterministic coordinate conversions.
    /// </summary>
    public static class WorldScale
    {
        public const float AdultHeightCu = 40f;
        public const float FigureRadiusCu = 7f;
        public const float FigureBodyWidthCu = 16f;
        public const float PixelsPerWorldUnit = 320f;
        public const float PixelsPerCu = 3.2f;
        public const int MasterWidthPx = 18432;
        public const int MasterHeightPx = 10368;
        public const int RegionWidthPx = 6144;
        public const int RegionHeightPx = 3456;

        internal const float WorldHalfWidthCu = 2880f;
        internal const float WorldHalfHeightCu = 1620f;
        internal const float RegionWidthCu = 1920f;
        internal const float RegionHeightCu = 1080f;

        /// <summary>
        /// Converts top-left master pixel coordinates (<paramref name="mx"/>, <paramref name="my"/>) to world canvas units.
        /// </summary>
        public static void MasterPixelToWorld(float mx, float my, out float x, out float y)
        {
            x = -WorldHalfWidthCu + (mx / PixelsPerCu);
            y = WorldHalfHeightCu - (my / PixelsPerCu);
        }

        /// <summary>
        /// Converts world canvas units (<paramref name="x"/>, <paramref name="y"/>) to top-left master pixel coordinates.
        /// </summary>
        public static void WorldToMasterPixel(float x, float y, out float mx, out float my)
        {
            mx = (x + WorldHalfWidthCu) * PixelsPerCu;
            my = (WorldHalfHeightCu - y) * PixelsPerCu;
        }
    }
}
