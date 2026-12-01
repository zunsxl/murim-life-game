namespace Murim.Core.World
{
    /// <summary>
    /// Derived runtime metadata, occluder atlas cutouts, collision primitives, and probes for REGION_005 (Southern river meadow).
    /// </summary>
    internal static class Region005
    {
        internal static readonly RegionData Data = new RegionData(
            regionIndex: 5,
            derived: true,
            groundResource: "ground_region_005",
            occluderAtlasResource: "occluders_region_005",
            atlasWidthPx: 4096,
            atlasHeightPx: 2048,
            occluders: new OccluderDef[]
            {
                new OccluderDef("region005_pine_meadow", OcclusionMode.Fade, 590f, -1033.75f, new AtlasCutout(1096, 988, 708, 528, 476.25f, -1037.5f), true, new AtlasCutout(0, 1504, 892, 544, 456.25f, -1015f), new RectCu(458.75f, -1012.8125f, 733.125f, -846.875f), true, new Capsule(604.375f, -1016.5625f, 604.375f, -1016.5625f, 13f)),
                new OccluderDef("region005_pine_southwest", OcclusionMode.Fade, -585f, -1520f, new AtlasCutout(1588, 540, 720, 444, -702.5f, -1522.5f), true, new AtlasCutout(0, 1032, 1016, 468, -741.25f, -1502.5f), new RectCu(-739.6875f, -1501.25f, -425.3125f, -1358.4375f), true, new Capsule(-592.1875f, -1504.375f, -592.1875f, -1504.375f, 13f)),
                new OccluderDef("region005_pine_southeast", OcclusionMode.Fade, 252.5f, -1352.5f, new AtlasCutout(1588, 108, 664, 428, 140f, -1358.75f), true, new AtlasCutout(896, 1520, 856, 528, 106.25f, -1337.5f), new RectCu(108.75f, -1335.3125f, 371.25f, -1175f), true, new Capsule(256.5625f, -1339.0625f, 256.5625f, -1339.0625f, 12f)),
                new OccluderDef("region005_flower_south", OcclusionMode.Fade, 45f, -1542.5f, new AtlasCutout(2256, 40, 564, 496, -31.25f, -1545f), true, new AtlasCutout(0, 56, 792, 560, -82.5f, -1522.5f), new RectCu(-80.9375f, -1520.3125f, 163.4375f, -1350f), true, new Capsule(51.875f, -1524.0625f, 51.875f, -1524.0625f, 11f)),
                new OccluderDef("region005_flower_east", OcclusionMode.Fade, 877.5f, -1150f, new AtlasCutout(1756, 1548, 736, 500, 766.25f, -1156.25f), true, new AtlasCutout(796, 64, 788, 552, 750f, -1133.75f), new RectCu(752.5f, -1131.875f, 994.6875f, -963.75f), true, new Capsule(881.875f, -1135.3125f, 881.875f, -1135.3125f, 11f)),
                new OccluderDef("region005_crag_meadow", OcclusionMode.Solid, 315f, -1212.5f, new AtlasCutout(0, 620, 1092, 408, 263.75f, -1216.25f), false, default, default, true, new Capsule(266.875f, -1207.8125f, 458.75f, -1200f, 28f)),
                new OccluderDef("region005_fern_east", OcclusionMode.Solid, 815f, -1185f, new AtlasCutout(1096, 860, 160, 124, 788.75f, -1187.5f), false, default, default, true, new Capsule(805f, -1181.25f, 823.75f, -1180.3125f, 10f)),
            },
            footprints: new Capsule[]
            {
                new Capsule(-115f, -625f, -115f, -625f, 22f),
                new Capsule(-245f, -750f, -245f, -750f, 24f),
                new Capsule(-580f, -875f, -580f, -875f, 22f),
                new Capsule(100f, -1135f, 150f, -1130f, 22f),
                new Capsule(-715f, -1575f, -625f, -1560f, 30f),
                new Capsule(295f, -1555f, 425f, -1505f, 36f),
            },
            barriers: new BarrierLoop[]
            {
                new BarrierLoop(
                    "region005_river_channel",
                    BarrierKind.DeepWater,
                    new float[]
                    {
                        -525f, -540f,
                        -255f, -540f,
                        -135f, -580f,
                        -35f, -621.25f,
                        25f, -667.5f,
                        97.5f, -717.5f,
                        102.5f, -741.25f,
                        27.5f, -760f,
                        -27.5f, -781.25f,
                        -103.75f, -826.25f,
                        -165f, -866.25f,
                        -275f, -892.5f,
                        -367.5f, -930f,
                        -465f, -963.75f,
                        -560f, -988.75f,
                        -620f, -1023.75f,
                        -680f, -1065f,
                        -720f, -1106.25f,
                        -680f, -1136.25f,
                        -640f, -1155f,
                        -720f, -1155f,
                        -890f, -1155f,
                        -960f, -1125f,
                        -960f, -960f,
                        -835f, -943.75f,
                        -715f, -916.25f,
                        -605f, -888.75f,
                        -487.5f, -863.75f,
                        -400f, -830f,
                        -310f, -793.75f,
                        -245f, -760f,
                        -220f, -731.25f,
                        -232.5f, -695f,
                        -268.75f, -657.5f,
                        -321.25f, -620f,
                        -390f, -588.75f,
                        -455f, -562.5f,
                    }),
                new BarrierLoop(
                    "region005_bluff_southeast",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        520f, -1620f,
                        960f, -1620f,
                        960f, -1260f,
                        820f, -1280f,
                        680f, -1350f,
                        540f, -1440f,
                        495f, -1540f,
                    }),
            },
            probes: new MovementProbe[]
            {
                new MovementProbe("ford_f1_pass", -830.0f, -1215.0f, -670.0f, -1225.0f, true),
                new MovementProbe("ford_f1_deep", -800.0f, -1010.0f, -800.0f, -1150.0f, false),
                new MovementProbe("r005_meadow_central_pass", -360.0f, -1180.0f, 160.0f, -1350.0f, true),
                new MovementProbe("r005_west_bank_pass", -820.0f, -620.0f, -820.0f, -840.0f, true),
                new MovementProbe("r005_crag_meadow_blocked", 280.0f, -1260.0f, 280.0f, -1160.0f, false),
                new MovementProbe("r005_bluff_se_blocked", 500.0f, -1380.0f, 760.0f, -1460.0f, false),
                new MovementProbe("r005_pine_sw_blocked", -585.0f, -1560.0f, -585.0f, -1480.0f, false),
            });
    }
}
