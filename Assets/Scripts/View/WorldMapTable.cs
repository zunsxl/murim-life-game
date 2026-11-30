namespace Murim.View
{
    /// <summary>
    /// Immutable placement and sorting metadata for a single exterior perimeter mist sprite.
    /// </summary>
    public readonly struct WorldSpriteEntry
    {
        public string ArtId { get; }
        public string ResourceName { get; }
        public int SortingOrder { get; }
        public float CenterXWu { get; }
        public float CenterYWu { get; }
        public float WidthWu { get; }
        public float HeightWu { get; }

        public WorldSpriteEntry(
            string artId,
            string resourceName,
            int sortingOrder,
            float centerXWu,
            float centerYWu,
            float widthWu,
            float heightWu)
        {
            ArtId = artId;
            ResourceName = resourceName;
            SortingOrder = sortingOrder;
            CenterXWu = centerXWu;
            CenterYWu = centerYWu;
            WidthWu = widthWu;
            HeightWu = heightWu;
        }
    }

    /// <summary>
    /// Authoritative 8-entry exterior perimeter mist table (ART-018) placed strictly outside the 3x3 boundary.
    /// </summary>
    public static class WorldMapTable
    {
        public const int MistSortingOrder = 30000;

        public static readonly WorldSpriteEntry[] Entries =
        {
            new WorldSpriteEntry("ART-018", "art018_mist_north", MistSortingOrder, 0.0f, 17.0f, 57.6f, 1.6f),
            new WorldSpriteEntry("ART-018", "art018_mist_east", MistSortingOrder, 29.6f, 0.0f, 1.6f, 32.4f),
            new WorldSpriteEntry("ART-018", "art018_mist_south", MistSortingOrder, 0.0f, -17.0f, 57.6f, 1.6f),
            new WorldSpriteEntry("ART-018", "art018_mist_west", MistSortingOrder, -29.6f, 0.0f, 1.6f, 32.4f),
            new WorldSpriteEntry("ART-018", "art018_mist_nw", MistSortingOrder, -29.6f, 17.0f, 1.6f, 1.6f),
            new WorldSpriteEntry("ART-018", "art018_mist_ne", MistSortingOrder, 29.6f, 17.0f, 1.6f, 1.6f),
            new WorldSpriteEntry("ART-018", "art018_mist_se", MistSortingOrder, 29.6f, -17.0f, 1.6f, 1.6f),
            new WorldSpriteEntry("ART-018", "art018_mist_sw", MistSortingOrder, -29.6f, -17.0f, 1.6f, 1.6f),
        };
    }
}
