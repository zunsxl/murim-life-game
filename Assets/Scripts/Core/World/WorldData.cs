using System;

namespace Murim.Core.World
{
    /// <summary>
    /// Nine-region world metadata table and region geometry helpers.
    /// </summary>
    public sealed class WorldData
    {
        public const int RegionCount = 9;

        private static readonly int[] RegionCols = { 0, 0, 1, 1, 1, 0, -1, -1, -1 };
        private static readonly int[] RegionRows = { 0, 1, 1, 0, -1, -1, -1, 0, 1 };

        public static WorldData Shipped { get; } = new WorldData(
            new RegionData[]
            {
                Region000.Data,
                Region001.Data,
                Region002.Data,
                Region003.Data,
                Region004.Data,
                Region005.Data,
                Region006.Data,
                Region007.Data,
                Region008.Data,
            });

        public RegionData[] Regions { get; }

        public WorldData(RegionData[] regions)
        {
            Regions = regions;
        }

        /// <summary>
        /// Returns the world rectangle in canvas units for region <paramref name="regionIndex"/> (0..8).
        /// </summary>
        public static RectCu RegionRect(int regionIndex)
        {
            if (regionIndex < 0 || regionIndex >= RegionCount)
            {
                throw new ArgumentOutOfRangeException(nameof(regionIndex));
            }

            int col = RegionCols[regionIndex];
            int row = RegionRows[regionIndex];
            float centerX = col * WorldScale.RegionWidthCu;
            float centerY = row * WorldScale.RegionHeightCu;
            float halfW = WorldScale.RegionWidthCu * 0.5f;
            float halfH = WorldScale.RegionHeightCu * 0.5f;
            return new RectCu(centerX - halfW, centerY - halfH, centerX + halfW, centerY + halfH);
        }
    }
}
