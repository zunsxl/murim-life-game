namespace Murim.View
{
    /// <summary>
    /// Authoritative back-to-front draw order table for the 22 Valley sprite layers.
    /// </summary>
    public static class ValleyLayerTable
    {
        public static readonly (string ArtId, string ResourceName, int SortingOrder)[] Layers =
        {
            ("ART-001", "art001_base_terrain", 0),
            ("ART-003", "art003_stream_river", 10),
            ("ART-003", "art003_waterfall", 20),
            ("ART-002", "art002_slope_upper_terrace", 30),
            ("ART-002", "art002_slope_north_riverbank", 40),
            ("ART-004", "art004_spring_pool", 50),
            ("ART-007", "art007_bamboo_rear", 60),
            ("ART-006", "art006_trees_backdrop", 70),
            ("ART-007", "art007_bamboo_front", 80),
            ("ART-005", "art005_rocks_ridge_crags", 90),
            ("ART-006", "art006_trees_ridge", 100),
            ("ART-005", "art005_rocks_waterfall_gorge", 110),
            ("ART-005", "art005_rocks_mid_left", 120),
            ("ART-005", "art005_rocks_east_clearing", 130),
            ("ART-005", "art005_rocks_north_bank", 140),
            ("ART-005", "art005_rocks_south_bank", 150),
            ("ART-008", "art008_wildflowers", 160),
            ("ART-008", "art008_ferns", 170),
            ("ART-008", "art008_shrubs", 180),
            ("ART-006", "art006_trees_mid_left_pine", 190),
            ("ART-006", "art006_trees_left_blossom", 200),
            ("ART-004", "art004_central_pine", 210),
        };
    }
}
