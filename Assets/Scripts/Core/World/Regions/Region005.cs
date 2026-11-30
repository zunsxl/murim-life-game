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
            occluders: new[]
            {
                new OccluderDef(
                    "region005_pine_meadow",
                    OcclusionMode.Fade,
                    590.0f,
                    -1033.75f,
                    new AtlasCutout(2132, 1524, 596, 524, 492.5f, -1036.25f),
                    true,
                    new AtlasCutout(1584, 1040, 888, 416, 453.75f, -975.0f),
                    new RectCu(455.625f, -973.125f, 729.375f, -847.5f),
                    true,
                    new Capsule(585.0f, -1028.0f, 585.0f, -1028.0f, 13.0f)),
                new OccluderDef(
                    "region005_pine_southwest",
                    OcclusionMode.Fade,
                    -585.0f,
                    -1520.0f,
                    new AtlasCutout(2732, 1612, 676, 436, -702.5f, -1522.5f),
                    true,
                    new AtlasCutout(856, 672, 1020, 356, -745.0f, -1468.75f),
                    new RectCu(-743.125f, -1462.1875f, -428.75f, -1360.0f),
                    true,
                    new Capsule(-585.0f, -1512.0f, -585.0f, -1512.0f, 13.0f)),
                new OccluderDef(
                    "region005_pine_southeast",
                    OcclusionMode.Fade,
                    452.5f,
                    -1430.0f,
                    new AtlasCutout(1584, 1520, 544, 528, 375.0f, -1432.5f),
                    true,
                    new AtlasCutout(0, 628, 852, 400, 325.0f, -1372.5f),
                    new RectCu(327.1875f, -1370.9375f, 589.6875f, -1249.6875f),
                    true,
                    new Capsule(456.0f, -1422.0f, 456.0f, -1422.0f, 12.0f)),
                new OccluderDef(
                    "region005_flower_south",
                    OcclusionMode.Fade,
                    177.5f,
                    -1595.0f,
                    new AtlasCutout(0, 1460, 792, 588, 53.75f, -1597.5f),
                    true,
                    new AtlasCutout(0, 1032, 792, 424, 53.75f, -1533.75f),
                    new RectCu(55.3125f, -1532.5f, 299.6875f, -1402.8125f),
                    true,
                    new Capsule(182.0f, -1586.0f, 182.0f, -1586.0f, 11.0f)),
                new OccluderDef(
                    "region005_flower_east",
                    OcclusionMode.Fade,
                    877.5f,
                    -1150.0f,
                    new AtlasCutout(796, 1468, 784, 580, 755.0f, -1153.75f),
                    true,
                    new AtlasCutout(796, 1036, 784, 420, 755.0f, -1091.25f),
                    new RectCu(756.875f, -1089.0625f, 998.125f, -961.5625f),
                    true,
                    new Capsule(880.0f, -1140.0f, 880.0f, -1140.0f, 11.0f)),
                new OccluderDef(
                    "region005_crag_meadow",
                    OcclusionMode.Solid,
                    315.0f,
                    -1212.5f,
                    new AtlasCutout(2476, 1048, 1088, 408, 145.0f, -1230.0f),
                    false,
                    default,
                    default,
                    true,
                    new Capsule(175.0f, -1205.0f, 395.0f, -1175.0f, 28.0f)),
                new OccluderDef(
                    "region005_fern_east",
                    OcclusionMode.Solid,
                    815.0f,
                    -1185.0f,
                    new AtlasCutout(1880, 908, 160, 120, 790.0f, -1187.5f),
                    false,
                    default,
                    default,
                    true,
                    new Capsule(805.0f, -1178.0f, 825.0f, -1178.0f, 10.0f)),
            },
            footprints: new[]
            {
                new Capsule(-115.0f, -625.0f, -115.0f, -625.0f, 22.0f),
                new Capsule(-245.0f, -750.0f, -245.0f, -750.0f, 24.0f),
                new Capsule(-580.0f, -875.0f, -580.0f, -875.0f, 22.0f),
                new Capsule(100.0f, -1135.0f, 150.0f, -1130.0f, 22.0f),
                new Capsule(-715.0f, -1575.0f, -625.0f, -1560.0f, 30.0f),
                new Capsule(295.0f, -1555.0f, 425.0f, -1505.0f, 36.0f),
            },
            barriers: new[]
            {
                new BarrierLoop(
                    "region005_river_channel",
                    BarrierKind.DeepWater,
                    new float[]
                    {
                        -525.0f, -540.0f,
                        -255.0f, -540.0f,
                        -220.0f, -640.0f,
                        -250.0f, -770.0f,
                        -340.0f, -880.0f,
                        -510.0f, -960.0f,
                        -660.0f, -1040.0f,
                        -720.0f, -1155.0f,
                        -890.0f, -1155.0f,
                        -955.0f, -1125.0f,
                        -955.0f, -960.0f,
                        -800.0f, -915.0f,
                        -620.0f, -850.0f,
                        -460.0f, -760.0f,
                        -420.0f, -660.0f,
                    }),
                new BarrierLoop(
                    "region005_bluff_southeast",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        520.0f, -1620.0f,
                        960.0f, -1620.0f,
                        960.0f, -1260.0f,
                        820.0f, -1280.0f,
                        680.0f, -1350.0f,
                        540.0f, -1440.0f,
                        495.0f, -1540.0f,
                    }),
            },
            probes: new[]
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
