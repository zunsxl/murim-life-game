namespace Murim.Core.World
{
    /// <summary>
    /// Derived runtime metadata, occluder atlas cutouts, collision primitives, and probes for REGION_007 (Western woodland).
    /// </summary>
    internal static class Region007
    {
        internal static readonly RegionData Data = new RegionData(
            regionIndex: 7,
            derived: true,
            groundResource: "ground_region_007",
            occluderAtlasResource: "occluders_region_007",
            atlasWidthPx: 4096,
            atlasHeightPx: 4096,
            occluders: new OccluderDef[]
            {
                new OccluderDef("region007_flower_east", OcclusionMode.Fade, -1408.4375f, -18.4375f, new AtlasCutout(2168, 1712, 440, 404, -1460f, -25f), true, new AtlasCutout(2936, 2560, 548, 436, -1493.75f, -6.25f), new RectCu(-1491.875f, -5f, -1324.6875f, 127.8125f), true, new Capsule(-1405.9375f, -8.125f, -1405.9375f, -8.125f, 11f)),
                new OccluderDef("region007_flower_eastlower", OcclusionMode.Fade, -1263.4375f, -140f, new AtlasCutout(1700, 2092, 464, 408, -1300f, -142.5f), true, new AtlasCutout(612, 1712, 480, 392, -1305f, -127.5f), new RectCu(-1302.8125f, -125.3125f, -1157.1875f, -6.5625f), true, new Capsule(-1260.3125f, -127.8125f, -1260.3125f, -127.8125f, 11f)),
                new OccluderDef("region007_flower_north", OcclusionMode.Fade, -2460f, 110f, new AtlasCutout(2264, 2120, 468, 428, -2490f, 107.5f), true, new AtlasCutout(2936, 2104, 488, 452, -2496.25f, 125f), new RectCu(-2494.6875f, 127.1875f, -2345.3125f, 264.6875f), true, new Capsule(-2459.375f, 124.375f, -2459.375f, 124.375f, 10f)),
                new OccluderDef("region007_flower_northeast", OcclusionMode.Fade, -1528.4375f, 191.5625f, new AtlasCutout(1096, 1624, 392, 392, -1586.25f, 188.75f), true, new AtlasCutout(1700, 1708, 424, 380, -1593.75f, 203.75f), new RectCu(-1591.875f, 205.625f, -1463.75f, 320.625f), true, new Capsule(-1525.625f, 203.125f, -1525.625f, 203.125f, 11f)),
                new OccluderDef("region007_flower_upperleft", OcclusionMode.Fade, -2575f, 165f, new AtlasCutout(1284, 2020, 412, 480, -2632.5f, 161.25f), true, new AtlasCutout(3428, 1752, 472, 436, -2643.75f, 180f), new RectCu(-2641.875f, 181.5625f, -2499.0625f, 313.75f), true, new Capsule(-2575.3125f, 178.75f, -2575.3125f, 178.75f, 11f)),
                new OccluderDef("region007_flower_westmiddle", OcclusionMode.Fade, -2736.5625f, -165f, new AtlasCutout(680, 2108, 600, 500, -2788.75f, -170f), true, new AtlasCutout(0, 2060, 608, 452, -2791.25f, -152.5f), new RectCu(-2789.0625f, -150.3125f, -2603.75f, -13.125f), true, new Capsule(-2738.75f, -153.125f, -2738.75f, -153.125f, 11f)),
                new OccluderDef("region007_flower_westnorth", OcclusionMode.Fade, -2788.4375f, 236.5625f, new AtlasCutout(0, 1700, 520, 356, -2847.5f, 232.5f), true, new AtlasCutout(3488, 2560, 548, 436, -2850f, 251.25f), new RectCu(-2847.5f, 252.8125f, -2680.625f, 385.3125f), true, new Capsule(-2789.6875f, 249.6875f, -2789.6875f, 249.6875f, 11f)),
                new OccluderDef("region007_flower_westsouth", OcclusionMode.Fade, -2480f, -256.5625f, new AtlasCutout(1592, 2504, 668, 500, -2575f, -258.75f), true, new AtlasCutout(2264, 2552, 668, 452, -2575f, -241.25f), new RectCu(-2573.4375f, -239.0625f, -2368.125f, -101.875f), true, new Capsule(-2475.3125f, -241.5625f, -2475.3125f, -241.5625f, 12f)),
                new OccluderDef("region007_pine_river", OcclusionMode.Fade, -2106.5625f, -300f, new AtlasCutout(524, 1352, 404, 356, -2160f, -302.5f), true, new AtlasCutout(3428, 2192, 588, 364, -2186.25f, -287.5f), new RectCu(-2184.0625f, -286.25f, -2005f, -175.3125f), true, new Capsule(-2107.1875f, -288.4375f, -2107.1875f, -288.4375f, 12f)),
                new OccluderDef("region007_pine_center", OcclusionMode.Fade, -2063.4375f, 185f, new AtlasCutout(2128, 3008, 792, 520, -2153.75f, 181.25f), true, new AtlasCutout(3124, 3576, 912, 520, -2171.25f, 202.5f), new RectCu(-2168.75f, 204.0625f, -1888.125f, 363.4375f), true, new Capsule(-2062.5f, 200.625f, -2062.5f, 200.625f, 14f)),
                new OccluderDef("region007_pine_eastmiddle", OcclusionMode.Fade, -1685f, -131.5625f, new AtlasCutout(0, 3028, 812, 504, -1805f, -135f), true, new AtlasCutout(1180, 3560, 1000, 536, -1836.25f, -113.75f), new RectCu(-1834.0625f, -111.5625f, -1526.25f, 52.5f), true, new Capsule(-1683.75f, -115f, -1683.75f, -115f, 14f)),
                new OccluderDef("region007_pine_northeast", OcclusionMode.Fade, -1298.4375f, 195f, new AtlasCutout(3124, 3000, 808, 572, -1366.25f, 186.25f), true, new AtlasCutout(2184, 3532, 936, 564, -1386.25f, 210f), new RectCu(-1384.0625f, 211.875f, -1095.9375f, 384.375f), true, new Capsule(-1285.3125f, 208.125f, -1285.3125f, 208.125f, 15f)),
                new OccluderDef("region007_pine_northwest", OcclusionMode.Fade, -2743.4375f, 423.4375f, new AtlasCutout(0, 2516, 676, 508, -2793.75f, 421.25f), true, new AtlasCutout(816, 2612, 772, 480, -2797.5f, 441.25f), new RectCu(-2794.6875f, 442.5f, -2558.4375f, 588.4375f), true, new Capsule(-2740.9375f, 439.375f, -2740.9375f, 439.375f, 14f)),
                new OccluderDef("region007_crag_east", OcclusionMode.Solid, -1496.5625f, -248.4375f, new AtlasCutout(0, 3536, 1176, 560, -1682.5f, -252.5f), false, default, default, true, new Capsule(-1608.4375f, -230.3125f, -1390.3125f, -230.3125f, 38f)),
                new OccluderDef("region007_crag_riverbend", OcclusionMode.Solid, -2320f, -380f, new AtlasCutout(1180, 3096, 944, 460, -2456.25f, -383.75f), false, default, default, true, new Capsule(-2379.375f, -365.625f, -2249.375f, -365.625f, 38f)),
                new OccluderDef("region007_fern_eastmiddle", OcclusionMode.Solid, -1085f, -255f, new AtlasCutout(1032, 3196, 140, 120, -1105f, -257.5f), false, default, default, true, new Capsule(-1084.6875f, -252.1875f, -1084.6875f, -252.1875f, 10f)),
                new OccluderDef("region007_fern_eastnorth", OcclusionMode.Solid, -1403.4375f, 251.5625f, new AtlasCutout(680, 2640, 108, 128, -1420f, 248.75f), false, default, default, true, new Capsule(-1403.4375f, 255f, -1403.4375f, 255f, 9f)),
                new OccluderDef("region007_fern_rivermiddle", OcclusionMode.Solid, -1858.4375f, -350f, new AtlasCutout(680, 2904, 128, 120, -1877.5f, -352.5f), false, default, default, true, new Capsule(-1858.4375f, -346.875f, -1858.4375f, -346.875f, 10f)),
                new OccluderDef("region007_fern_riverwest", OcclusionMode.Solid, -2515f, -283.4375f, new AtlasCutout(680, 2772, 120, 128, -2533.75f, -286.25f), false, default, default, true, new Capsule(-2514.6875f, -279.6875f, -2514.6875f, -279.6875f, 9f)),
                new OccluderDef("region007_fern_southwest", OcclusionMode.Solid, -2743.4375f, -503.4375f, new AtlasCutout(3904, 2060, 188, 128, -2770f, -506.25f), false, default, default, true, new Capsule(-2744.0625f, -499.6875f, -2744.0625f, -499.6875f, 11f)),
                new OccluderDef("region007_fern_westmiddle", OcclusionMode.Solid, -2265f, -1.5625f, new AtlasCutout(2936, 3408, 180, 120, -2291.25f, -3.75f), false, default, default, true, new Capsule(-2265f, 1.5625f, -2265f, 1.5625f, 10f)),
                new OccluderDef("region007_fern_westnorth", OcclusionMode.Solid, -2756.5625f, 121.5625f, new AtlasCutout(816, 3188, 212, 128, -2790f, 118.75f), false, default, default, true, new Capsule(-2756.5625f, 125f, -2756.5625f, 125f, 11f)),
                new OccluderDef("region007_flower_shrub_south", OcclusionMode.Solid, -2065f, -523.4375f, new AtlasCutout(1284, 2508, 112, 100, -2081.25f, -526.25f), false, default, default, true, new Capsule(-2064.6875f, -520.9375f, -2064.6875f, -520.9375f, 9f)),
                new OccluderDef("region007_boulder_riversouth", OcclusionMode.Solid, -1718.4375f, -513.4375f, new AtlasCutout(816, 3320, 356, 212, -1768.75f, -516.25f), false, default, default, true, new Capsule(-1739.0625f, -507.5f, -1692.8125f, -507.5f, 18f)),
            },
            footprints: new Capsule[]
            {
                new Capsule(-1185f, 245f, -1130f, 240f, 25f),
                new Capsule(-1100f, 200f, -1040f, 206f, 20f),
                new Capsule(-1125f, 92f, -1125f, 92f, 12f),
                new Capsule(-1115f, 68f, -1115f, 68f, 13f),
                new Capsule(-1045f, 65f, -998f, 72f, 12f),
            },
            barriers: new BarrierLoop[]
            {
                new BarrierLoop(
                    "region007_deep_river_west",
                    BarrierKind.DeepWater,
                    new float[]
                    {
                        -1520f, -372f,
                        -1660f, -352f,
                        -1790f, -342f,
                        -1858f, -354f,
                        -1970f, -375f,
                        -2100f, -395f,
                        -2210f, -402f,
                        -2320f, -385f,
                        -2435f, -368f,
                        -2545f, -338f,
                        -2660f, -278f,
                        -2780f, -218f,
                        -2880f, -164.66667f,
                        -2880f, -240.91304f,
                        -2770f, -305f,
                        -2650f, -372f,
                        -2525f, -432f,
                        -2400f, -478f,
                        -2250f, -498f,
                        -2100f, -478f,
                        -1960f, -455f,
                        -1830f, -458f,
                        -1718f, -490f,
                        -1610f, -485f,
                        -1520f, -495f,
                    }),
                new BarrierLoop(
                    "region007_deep_river_east",
                    BarrierKind.DeepWater,
                    new float[]
                    {
                        -1315f, -382f,
                        -1200f, -382f,
                        -1090f, -362f,
                        -958f, -298f,
                        -958f, -475f,
                        -1090f, -502f,
                        -1224f, -508f,
                        -1315f, -505f,
                    }),
                new BarrierLoop(
                    "region007_bluff_north",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        -2485f, 542f,
                        -2410f, 495f,
                        -2320f, 442f,
                        -2210f, 422f,
                        -2080f, 412f,
                        -1940f, 405f,
                        -1820f, 412f,
                        -1680f, 425f,
                        -1605f, 452f,
                        -1615f, 542f,
                    }),
            },
            probes: new MovementProbe[]
            {
                new MovementProbe("ford_f3_pass", -1411.25f, -333.75f, -1411.25f, -513.75f, true),
                new MovementProbe("ford_f3_deep", -1223.75f, -342.5f, -1223.75f, -522.5f, false),
                new MovementProbe("woodland_clearing_pass", -2350f, -40f, -1600f, 40f, true),
                new MovementProbe("east_slope_pass", -1220f, -40f, -1240f, 360f, true),
                new MovementProbe("crag_east_block", -1495f, -300f, -1495f, -180f, false),
                new MovementProbe("north_bluff_block", -2020f, 350f, -2020f, 470f, false),
                new MovementProbe("deep_river_west_block", -2050f, -360f, -2050f, -470f, false),
            });
    }
}
