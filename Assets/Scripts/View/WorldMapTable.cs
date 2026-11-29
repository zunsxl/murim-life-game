namespace Murim.View
{
    /// <summary>
    /// Immutable placement and sorting metadata for a single World sprite tile.
    /// </summary>
    public readonly struct WorldSpriteEntry
    {
        public string ArtId { get; }
        public string ResourceName { get; }
        public int SortingOrder { get; }
        public bool IsMist { get; }
        public float CenterXWu { get; }
        public float CenterYWu { get; }
        public float WidthWu { get; }
        public float HeightWu { get; }

        public WorldSpriteEntry(
            string artId,
            string resourceName,
            int sortingOrder,
            bool isMist,
            float centerXWu,
            float centerYWu,
            float widthWu,
            float heightWu)
        {
            ArtId = artId;
            ResourceName = resourceName;
            SortingOrder = sortingOrder;
            IsMist = isMist;
            CenterXWu = centerXWu;
            CenterYWu = centerYWu;
            WidthWu = widthWu;
            HeightWu = heightWu;
        }
    }

    /// <summary>
    /// Authoritative 17-entry world sprite table for the 3x3 regions (ART-009..ART-017)
    /// and the 8 exterior perimeter mist tiles (ART-018).
    /// </summary>
    public static class WorldMapTable
    {
        public static readonly WorldSpriteEntry[] Entries =
        {
            // 9 region tiles (SortingOrder = 0, IsMist = false, 19.2 x 10.8 wu)
            new WorldSpriteEntry("ART-009", "art009_region_000", 0, false, 0.0f, 0.0f, 19.2f, 10.8f),
            new WorldSpriteEntry("ART-010", "art010_region_001", 0, false, 0.0f, 10.8f, 19.2f, 10.8f),
            new WorldSpriteEntry("ART-011", "art011_region_002", 0, false, 19.2f, 10.8f, 19.2f, 10.8f),
            new WorldSpriteEntry("ART-012", "art012_region_003", 0, false, 19.2f, 0.0f, 19.2f, 10.8f),
            new WorldSpriteEntry("ART-013", "art013_region_004", 0, false, 19.2f, -10.8f, 19.2f, 10.8f),
            new WorldSpriteEntry("ART-014", "art014_region_005", 0, false, 0.0f, -10.8f, 19.2f, 10.8f),
            new WorldSpriteEntry("ART-015", "art015_region_006", 0, false, -19.2f, -10.8f, 19.2f, 10.8f),
            new WorldSpriteEntry("ART-016", "art016_region_007", 0, false, -19.2f, 0.0f, 19.2f, 10.8f),
            new WorldSpriteEntry("ART-017", "art017_region_008", 0, false, -19.2f, 10.8f, 19.2f, 10.8f),

            // 8 exterior perimeter mist tiles (SortingOrder = 10, IsMist = true)
            new WorldSpriteEntry("ART-018", "art018_mist_north", 10, true, 0.0f, 17.0f, 57.6f, 1.6f),
            new WorldSpriteEntry("ART-018", "art018_mist_east", 10, true, 29.6f, 0.0f, 1.6f, 32.4f),
            new WorldSpriteEntry("ART-018", "art018_mist_south", 10, true, 0.0f, -17.0f, 57.6f, 1.6f),
            new WorldSpriteEntry("ART-018", "art018_mist_west", 10, true, -29.6f, 0.0f, 1.6f, 32.4f),
            new WorldSpriteEntry("ART-018", "art018_mist_nw", 10, true, -29.6f, 17.0f, 1.6f, 1.6f),
            new WorldSpriteEntry("ART-018", "art018_mist_ne", 10, true, 29.6f, 17.0f, 1.6f, 1.6f),
            new WorldSpriteEntry("ART-018", "art018_mist_se", 10, true, 29.6f, -17.0f, 1.6f, 1.6f),
            new WorldSpriteEntry("ART-018", "art018_mist_sw", 10, true, -29.6f, -17.0f, 1.6f, 1.6f),
        };
    }
}
