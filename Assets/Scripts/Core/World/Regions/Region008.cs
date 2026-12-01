namespace Murim.Core.World
{
    /// <summary>
    /// Derived runtime metadata, occluder atlas cutouts, collision primitives, and probes for REGION_008 (Northwestern ridge).
    /// </summary>
    internal static class Region008
    {
        internal static readonly RegionData Data = new RegionData(
            regionIndex: 8,
            derived: true,
            groundResource: "ground_region_008",
            occluderAtlasResource: "occluders_region_008",
            atlasWidthPx: 4096,
            atlasHeightPx: 2048,
            occluders: new OccluderDef[]
            {
                new OccluderDef("region008_pine_north", OcclusionMode.Fade, -1905f, 1295f, new AtlasCutout(2920, 1648, 428, 400, -1965f, 1291.25f), true, new AtlasCutout(3372, 1128, 688, 416, -2010f, 1307.5f), new RectCu(-2007.8125f, 1309.6875f, -1797.8125f, 1435.625f), true, new Capsule(-1906.25f, 1306.875f, -1906.25f, 1306.875f, 12f)),
                new OccluderDef("region008_pine_south", OcclusionMode.Fade, -1785f, 657.5f, new AtlasCutout(2920, 1300, 420, 344, -1836.25f, 653.75f), true, new AtlasCutout(0, 32, 628, 368, -1867.5f, 668.75f), new RectCu(-1865.3125f, 670.9375f, -1673.75f, 781.5625f), true, new Capsule(-1791.25f, 668.4375f, -1791.25f, 668.4375f, 12f)),
                new OccluderDef("region008_flower_east", OcclusionMode.Fade, -1450f, 773.75f, new AtlasCutout(2668, 772, 504, 376, -1508.75f, 768.75f), true, new AtlasCutout(956, 4, 636, 408, -1550f, 786.25f), new RectCu(-1547.5f, 787.5f, -1353.75f, 911.5625f), true, new Capsule(-1450f, 784.6875f, -1450f, 784.6875f, 11f)),
                new OccluderDef("region008_pine_northeast", OcclusionMode.Fade, -1298.75f, 1313.75f, new AtlasCutout(956, 416, 848, 536, -1375f, 1308.75f), true, new AtlasCutout(0, 404, 952, 548, -1393.75f, 1332.5f), new RectCu(-1391.25f, 1333.75f, -1098.125f, 1501.875f), true, new Capsule(-1291.875f, 1330f, -1291.875f, 1330f, 14f)),
                new OccluderDef("region008_pine_center", OcclusionMode.Fade, -2067.5f, 1238.75f, new AtlasCutout(3372, 828, 528, 296, -2115f, 1233.75f), true, new AtlasCutout(976, 1076, 1020, 444, -2228.75f, 1252.5f), new RectCu(-2226.5625f, 1254.0625f, -1912.5f, 1389.0625f), true, new Capsule(-2060.9375f, 1251.875f, -2060.9375f, 1251.875f, 14f)),
                new OccluderDef("region008_pine_west", OcclusionMode.Fade, -2715f, 1175f, new AtlasCutout(2624, 32, 744, 508, -2810f, 1170f), true, new AtlasCutout(1084, 1544, 876, 504, -2828.75f, 1190f), new RectCu(-2827.1875f, 1192.1875f, -2556.5625f, 1345.9375f), true, new Capsule(-2712.8125f, 1189.0625f, -2712.8125f, 1189.0625f, 14f)),
                new OccluderDef("region008_pine_lower", OcclusionMode.Fade, -2412.5f, 770f, new AtlasCutout(1808, 8, 812, 532, -2543.75f, 767.5f), true, new AtlasCutout(0, 956, 972, 564, -2570f, 790f), new RectCu(-2567.8125f, 792.1875f, -2268.75f, 964.6875f), true, new Capsule(-2406.25f, 788.4375f, -2406.25f, 788.4375f, 14f)),
                new OccluderDef("region008_pine_east", OcclusionMode.Fade, -1285f, 847.5f, new AtlasCutout(3372, 1548, 664, 500, -1380f, 845f), true, new AtlasCutout(1808, 544, 856, 528, -1407.5f, 866.25f), new RectCu(-1405.9375f, 868.125f, -1141.5625f, 1029.6875f), true, new Capsule(-1281.25f, 864.6875f, -1281.25f, 864.6875f, 13f)),
                new OccluderDef("region008_crag_1", OcclusionMode.Solid, -2414.375f, 857.5f, new AtlasCutout(1964, 1588, 952, 460, -2547.5f, 855f), false, default, default, true, new Capsule(-2496.25f, 874.6875f, -2320.625f, 877.5f, 38f)),
                new OccluderDef("region008_crag_2", OcclusionMode.Solid, -1617.5f, 1126.25f, new AtlasCutout(0, 1524, 1080, 524, -1738.75f, 1123.75f), false, default, default, true, new Capsule(-1704.0625f, 1144.6875f, -1502.5f, 1146.25f, 40f)),
                new OccluderDef("region008_crag_3", OcclusionMode.Solid, -1133.125f, 657.5f, new AtlasCutout(2000, 1152, 884, 432, -1252.5f, 655f), false, default, default, true, new Capsule(-1213.4375f, 672.5f, -1050.625f, 673.125f, 38f)),
                new OccluderDef("region008_fern_center", OcclusionMode.Solid, -1825f, 895f, new AtlasCutout(2888, 1168, 144, 128, -1846.25f, 892.5f), false, default, default, true, new Capsule(-1825.3125f, 898.4375f, -1825.3125f, 898.4375f, 10f)),
                new OccluderDef("region008_fern_east", OcclusionMode.Solid, -1511.25f, 932.5f, new AtlasCutout(3036, 1176, 136, 120, -1532.5f, 930f), false, default, default, true, new Capsule(-1511.25f, 935.9375f, -1511.25f, 935.9375f, 10f)),
                new OccluderDef("region008_boulder_south", OcclusionMode.Solid, -2133.125f, 657.5f, new AtlasCutout(2668, 552, 512, 216, -2212.5f, 655f), false, default, default, true, new Capsule(-2176.875f, 666.875f, -2085.625f, 665.3125f, 20f)),
            },
            footprints: new Capsule[]
            {
                new Capsule(-2870f, 1012f, -2820f, 1012f, 18f),
                new Capsule(-2660f, 776f, -2600f, 782f, 16f),
                new Capsule(-2175f, 722f, -2055f, 722f, 25f),
            },
            barriers: new BarrierLoop[]
            {
                new BarrierLoop(
                    "region008_bluff_nw_upper",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -2880f, 1620f,
                        -2880f, 1455.6061f,
                        -2720f, 1475f,
                        -2560f, 1495f,
                        -2420f, 1565f,
                        -2350f, 1550f,
                        -2220f, 1545f,
                        -2140f, 1565f,
                        -2140f, 1620f,
                    }),
                new BarrierLoop(
                    "region008_bluff_nw_lower",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -2690f, 1295f,
                        -2540f, 1265f,
                        -2400f, 1295f,
                        -2270f, 1315f,
                        -2140f, 1340f,
                        -2095f, 1400f,
                        -2095f, 1468f,
                        -1990f, 1472f,
                        -1975f, 1505f,
                        -2080f, 1538f,
                        -2240f, 1515f,
                        -2380f, 1492f,
                        -2520f, 1445f,
                        -2625f, 1380f,
                    }),
                new BarrierLoop(
                    "region008_bluff_north_mid",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -1984.6875f, 1620f,
                        -1980f, 1545f,
                        -1865f, 1485f,
                        -1845f, 1420f,
                        -1750f, 1378f,
                        -1620f, 1392f,
                        -1535f, 1440f,
                        -1550f, 1490f,
                        -1630f, 1512f,
                        -1520f, 1555f,
                        -1510.7142f, 1620f,
                    }),
                new BarrierLoop(
                    "region008_bluff_north_east",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -1434.6875f, 1620f,
                        -1430f, 1545f,
                        -1320f, 1525f,
                        -1180f, 1505f,
                        -1030f, 1520f,
                        -958f, 1540f,
                        -958f, 1620f,
                    }),
                new BarrierLoop(
                    "region008_bluff_west_mid",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -2880f, 885.4f,
                        -2760f, 895f,
                        -2620f, 912f,
                        -2490f, 918f,
                        -2360f, 912f,
                        -2220f, 915f,
                        -2100f, 920f,
                        -2090f, 948f,
                        -2210f, 1005f,
                        -2245f, 1075f,
                        -2340f, 1125f,
                        -2490f, 1135f,
                        -2605f, 1095f,
                        -2665f, 1030f,
                        -2715f, 985f,
                        -2800f, 945f,
                        -2880f, 935.58826f,
                    }),
                new BarrierLoop(
                    "region008_bluff_center_west",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -2230f, 1075f,
                        -2060f, 1065f,
                        -1995f, 1015f,
                        -1985f, 955f,
                        -1890f, 922f,
                        -1770f, 935f,
                        -1665f, 965f,
                        -1600f, 1025f,
                        -1600f, 1118f,
                        -1628f, 1128f,
                        -1695f, 1175f,
                        -1765f, 1205f,
                        -1860f, 1190f,
                        -1945f, 1196f,
                        -2060f, 1175f,
                        -2175f, 1125f,
                    }),
                new BarrierLoop(
                    "region008_bluff_center_east",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -1595f, 1138f,
                        -1590f, 1045f,
                        -1470f, 1020f,
                        -1350f, 1042f,
                        -1240f, 1085f,
                        -1100f, 1125f,
                        -958f, 1165f,
                        -958f, 1365f,
                        -1120f, 1352f,
                        -1230f, 1305f,
                        -1310f, 1298f,
                        -1405f, 1335f,
                        -1525f, 1352f,
                        -1680f, 1315f,
                        -1670f, 1255f,
                        -1740f, 1230f,
                        -1670f, 1185f,
                    }),
                new BarrierLoop(
                    "region008_bluff_south_west",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -2440f, 538f,
                        -2455f, 625f,
                        -2420f, 710f,
                        -2340f, 722f,
                        -2288f, 685f,
                        -2295f, 620f,
                        -2330f, 538f,
                    }),
                new BarrierLoop(
                    "region008_bluff_south_mid",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -2310f, 538f,
                        -2240f, 615f,
                        -2133f, 650f,
                        -2010f, 652f,
                        -1910f, 615f,
                        -1825f, 538f,
                    }),
                new BarrierLoop(
                    "region008_bluff_se",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -1290f, 675f,
                        -1260f, 765f,
                        -1265f, 845f,
                        -1180f, 910f,
                        -1060f, 948f,
                        -958f, 972f,
                        -958f, 715f,
                        -1030f, 672f,
                        -1133f, 668f,
                        -1240f, 668f,
                    }),
            },
            probes: new MovementProbe[]
            {
                new MovementProbe("west_saddle_pass", -2780f, 1235f, -2320f, 1245f, true),
                new MovementProbe("central_saddle_pass", -2150f, 1270f, -1780f, 1300f, true),
                new MovementProbe("lower_valley_pass", -2050f, 840f, -1540f, 840f, true),
                new MovementProbe("east_saddle_pass", -1420f, 960f, -1050f, 1020f, true),
                new MovementProbe("central_bluff_block", -1850f, 880f, -1850f, 1020f, false),
                new MovementProbe("crag_1_block", -2415f, 810f, -2415f, 920f, false),
                new MovementProbe("nw_bluff_block", -2450f, 1220f, -2450f, 1350f, false),
            });
    }
}
