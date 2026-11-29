namespace Murim.Core.Camera
{
    /// <summary>
    /// Fixed 3x3 world dimensions and perimeter mist clamp bounds in reference canvas units.
    /// </summary>
    public static class WorldBounds
    {
        public const int RegionColumns = 3;
        public const int RegionRows = 3;
        public const int RegionCount = 9;

        public const float WorldWidth = 5760f;
        public const float WorldHeight = 3240f;
        public const float WorldHalfWidth = 2880f;
        public const float WorldHalfHeight = 1620f;
        public const float MistBandDepthCu = 160f;

        /// <summary>
        /// Computes maximum center offsets from origin for <paramref name="zoom"/> and <paramref name="perimeterMistMarginCu"/>.
        /// </summary>
        public static void ComputeMaxCenterOffset(
            float zoom,
            float perimeterMistMarginCu,
            out float maxOffsetX,
            out float maxOffsetY)
        {
            maxOffsetX = (WorldHalfWidth + perimeterMistMarginCu) - (ReferenceCanvas.HalfWidth / zoom);
            maxOffsetY = (WorldHalfHeight + perimeterMistMarginCu) - (ReferenceCanvas.HalfHeight / zoom);
        }
    }
}
