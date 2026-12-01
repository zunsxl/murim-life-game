using System;

namespace Murim.Core.World
{
    /// <summary>
    /// Derived runtime metadata, occluder atlas cutouts, collision primitives, and probes for REGION_003 (Eastern slopes).
    /// </summary>
    internal static class Region003
    {
        internal static readonly RegionData Data = new RegionData(
            regionIndex: 3,
            derived: true,
            groundResource: "ground_region_003",
            occluderAtlasResource: "occluders_region_003",
            atlasWidthPx: 4096,
            atlasHeightPx: 4096,
            occluders: new OccluderDef[]
            {
                new OccluderDef("region003_pine_small_north", OcclusionMode.Fade, 2235f, 358.75f, new AtlasCutout(3552, 2324, 536, 424, 2171.25f, 355f), true, new AtlasCutout(692, 1932, 704, 436, 2140f, 373.75f), new RectCu(2142.5f, 375f, 2357.8125f, 507.1875f), true, new Capsule(2239.0625f, 371.875f, 2239.0625f, 371.875f, 12f)),
                new OccluderDef("region003_flower_glade", OcclusionMode.Fade, 1997.5f, -388.125f, new AtlasCutout(1400, 1640, 572, 404, 1903.75f, -391.25f), true, new AtlasCutout(0, 1236, 576, 368, 1902.5f, -376.25f), new RectCu(1904.375f, -374.6875f, 2080.9375f, -264.0625f), true, new Capsule(1997.5f, -377.1875f, 1997.5f, -377.1875f, 12f)),
                new OccluderDef("region003_flower_east", OcclusionMode.Fade, 2366.25f, -322.5f, new AtlasCutout(620, 1532, 568, 396, 2285f, -325f), true, new AtlasCutout(2356, 1888, 636, 400, 2265f, -308.75f), new RectCu(2268.125f, -307.1875f, 2461.25f, -185.3125f), true, new Capsule(2369.6875f, -310f, 2369.6875f, -310f, 12f)),
                new OccluderDef("region003_pine_arch_north", OcclusionMode.Fade, 1703.75f, 315f, new AtlasCutout(0, 2556, 932, 508, 1547.5f, 308.75f), true, new AtlasCutout(0, 3068, 1016, 512, 1535f, 330f), new RectCu(1536.5625f, 331.25f, 1850.9375f, 488.4375f), true, new Capsule(1710.625f, 327.8125f, 1710.625f, 327.8125f, 12f)),
                new OccluderDef("region003_pine_small_west", OcclusionMode.Fade, 1350.625f, 21.25f, new AtlasCutout(0, 1608, 616, 440, 1271.25f, 17.5f), true, new AtlasCutout(2820, 2292, 728, 456, 1251.25f, 36.25f), new RectCu(1252.8125f, 38.125f, 1477.1875f, 176.875f), true, new Capsule(1347.5f, 35f, 1347.5f, 35f, 12f)),
                new OccluderDef("region003_pine_upright_east", OcclusionMode.Fade, 2644.375f, -269.375f, new AtlasCutout(1760, 2048, 592, 532, 2540f, -272.5f), true, new AtlasCutout(1944, 2584, 872, 532, 2485f, -250f), new RectCu(2486.875f, -248.125f, 2755.9375f, -85.625f), true, new Capsule(2647.5f, -251.5625f, 2647.5f, -251.5625f, 12f)),
                new OccluderDef("region003_pine_small_south", OcclusionMode.Fade, 1353.75f, -525.625f, new AtlasCutout(0, 2052, 688, 500, 1262.5f, -531.25f), true, new AtlasCutout(936, 2372, 820, 504, 1241.25f, -510f), new RectCu(1243.4375f, -508.75f, 1495.3125f, -355f), true, new Capsule(1349.6875f, -512.1875f, 1349.6875f, -512.1875f, 12f)),
                new OccluderDef("region003_pine_arch_west_edge", OcclusionMode.Fade, 997.5f, -400.625f, new AtlasCutout(1020, 2880, 920, 548, 841.25f, -408.75f), true, new AtlasCutout(2684, 3120, 1020, 520, 826.25f, -387.5f), new RectCu(828.125f, -385.3125f, 1142.5f, -227.5f), true, new Capsule(1000.9375f, -388.4375f, 1000.9375f, -388.4375f, 12f)),
                new OccluderDef("region003_crag_long_north", OcclusionMode.Solid, 1978.75f, 211.875f, new AtlasCutout(2684, 3644, 1332, 452, 1861.25f, 208.75f), false, default, default, true, new Capsule(1863.75f, 229.6875f, 2107.5f, 240.625f, 26f)),
                new OccluderDef("region003_crag_high_east", OcclusionMode.Solid, 2566.25f, 8.75f, new AtlasCutout(1516, 3432, 1164, 664, 2503.75f, 5f), false, default, default, true, new Capsule(2506.25f, 29.6875f, 2708.125f, 34.6875f, 34f)),
                new OccluderDef("region003_crag_long_glade", OcclusionMode.Solid, 1522.5f, -191.25f, new AtlasCutout(0, 3584, 1512, 512, 1395f, -195f), false, default, default, true, new Capsule(1399.0625f, -173.75f, 1680f, -160f, 28f)),
                new OccluderDef("region003_crag_long_south", OcclusionMode.Solid, 2647.5f, -497.5f, new AtlasCutout(2820, 2752, 1044, 364, 2553.75f, -500f), false, default, default, true, new Capsule(2555.3125f, -483.75f, 2745.3125f, -474.0625f, 28f)),
                new OccluderDef("region003_shrub_border_1", OcclusionMode.Solid, 1085f, 336.875f, new AtlasCutout(1944, 3120, 132, 112, 1065f, 335f), false, default, default, true, new Capsule(1085f, 340f, 1085f, 340f, 9f)),
                new OccluderDef("region003_shrub_border_2", OcclusionMode.Solid, 1163.125f, 196.25f, new AtlasCutout(2688, 2464, 128, 116, 1142.5f, 193.75f), false, default, default, true, new Capsule(1162.8125f, 199.375f, 1162.8125f, 199.375f, 9f)),
                new OccluderDef("region003_fern_border_3", OcclusionMode.Solid, 1210f, -22.5f, new AtlasCutout(1760, 2752, 160, 124, 1185f, -25f), false, default, default, true, new Capsule(1210f, -19.0625f, 1210f, -19.0625f, 9f)),
                new OccluderDef("region003_shrub_border_4", OcclusionMode.Solid, 1303.75f, -69.375f, new AtlasCutout(2352, 3196, 128, 112, 1283.75f, -71.25f), false, default, default, true, new Capsule(1303.4375f, -66.25f, 1303.4375f, -66.25f, 9f)),
                new OccluderDef("region003_shrub_border_5", OcclusionMode.Solid, 1241.25f, -216.25f, new AtlasCutout(1400, 2052, 132, 116, 1222.5f, -218.75f), false, default, default, true, new Capsule(1242.1875f, -212.8125f, 1242.1875f, -212.8125f, 9f)),
                new OccluderDef("region003_fern_border_6", OcclusionMode.Solid, 1819.375f, -210f, new AtlasCutout(1760, 2624, 160, 124, 1793.75f, -212.5f), false, default, default, true, new Capsule(1819.6875f, -206.25f, 1819.6875f, -206.25f, 9f)),
                new OccluderDef("region003_shrub_border_7", OcclusionMode.Solid, 1891.25f, -253.75f, new AtlasCutout(1536, 2052, 132, 116, 1872.5f, -256.25f), false, default, default, true, new Capsule(1891.5625f, -250.625f, 1891.5625f, -250.625f, 9f)),
                new OccluderDef("region003_shrub_border_8", OcclusionMode.Solid, 1991.25f, 236.875f, new AtlasCutout(2688, 2344, 128, 116, 1971.25f, 235f), false, default, default, true, new Capsule(1991.25f, 240.3125f, 1991.25f, 240.3125f, 9f)),
                new OccluderDef("region003_fern_border_9", OcclusionMode.Solid, 2072.5f, 177.5f, new AtlasCutout(1184, 3456, 160, 124, 2047.5f, 175f), false, default, default, true, new Capsule(2073.125f, 180.625f, 2073.125f, 180.625f, 9f)),
                new OccluderDef("region003_shrub_border_10", OcclusionMode.Solid, 2060f, 75.625f, new AtlasCutout(2408, 3316, 128, 112, 2041.25f, 73.75f), false, default, default, true, new Capsule(2060f, 78.75f, 2060f, 78.75f, 9f)),
                new OccluderDef("region003_shrub_border_11", OcclusionMode.Solid, 2356.875f, -47.5f, new AtlasCutout(1192, 1684, 128, 116, 2337.5f, -50f), false, default, default, true, new Capsule(2357.5f, -44.375f, 2357.5f, -44.375f, 9f)),
                new OccluderDef("region003_fern_border_12", OcclusionMode.Solid, 2428.75f, -85f, new AtlasCutout(1348, 3456, 160, 124, 2403.75f, -87.5f), false, default, default, true, new Capsule(2428.75f, -81.5625f, 2428.75f, -81.5625f, 9f)),
                new OccluderDef("region003_shrub_border_13", OcclusionMode.Solid, 2528.75f, -60f, new AtlasCutout(1192, 1564, 128, 116, 2508.75f, -62.5f), false, default, default, true, new Capsule(2528.4375f, -56.5625f, 2528.4375f, -56.5625f, 9f)),
                new OccluderDef("region003_shrub_border_14", OcclusionMode.Solid, 2788.125f, -10f, new AtlasCutout(2280, 3312, 124, 116, 2770f, -12.5f), false, default, default, true, new Capsule(2788.75f, -6.875f, 2788.75f, -6.875f, 9f)),
                new OccluderDef("region003_fern_border_15", OcclusionMode.Solid, 2805f, 8.75f, new AtlasCutout(2484, 3204, 124, 108, 2786.25f, 6.25f), false, default, default, true, new Capsule(2805f, 11.875f, 2805f, 11.875f, 9f)),
                new OccluderDef("region003_shrub_border_16", OcclusionMode.Solid, 2441.25f, -378.125f, new AtlasCutout(2080, 3120, 132, 112, 2422.5f, -380f), false, default, default, true, new Capsule(2442.1875f, -375f, 2442.1875f, -375f, 9f)),
                new OccluderDef("region003_shrub_border_17", OcclusionMode.Solid, 2514.375f, -397.5f, new AtlasCutout(3868, 3124, 128, 116, 2498.75f, -401.25f), false, default, default, true, new Capsule(2515.9375f, -395.3125f, 2515.9375f, -395.3125f, 9f)),
                new OccluderDef("region003_fern_border_18", OcclusionMode.Solid, 2708.125f, -283.75f, new AtlasCutout(1192, 1804, 160, 124, 2686.25f, -287.5f), false, default, default, true, new Capsule(2708.75f, -280.625f, 2708.75f, -280.625f, 9f)),
                new OccluderDef("region003_shrub_border_19", OcclusionMode.Solid, 2819.375f, -395.625f, new AtlasCutout(2540, 3316, 124, 112, 2801.25f, -397.5f), false, default, default, true, new Capsule(2819.6875f, -392.5f, 2819.6875f, -392.5f, 9f)),
                new OccluderDef("region003_shrub_border_20", OcclusionMode.Solid, 2266.25f, -422.5f, new AtlasCutout(692, 2436, 132, 116, 2248.75f, -426.25f), false, default, default, true, new Capsule(2267.8125f, -420.3125f, 2267.8125f, -420.3125f, 9f)),
                new OccluderDef("region003_fern_border_21", OcclusionMode.Solid, 2491.25f, -516.25f, new AtlasCutout(3708, 3120, 156, 120, 2471.25f, -518.75f), false, default, default, true, new Capsule(2493.4375f, -513.4375f, 2493.4375f, -513.4375f, 9f)),
                new OccluderDef("region003_shrub_border_22", OcclusionMode.Solid, 2866.25f, -503.75f, new AtlasCutout(2484, 3120, 72, 80, 2857.5f, -506.25f), false, default, default, true, new Capsule(2867.1875f, -501.875f, 2867.1875f, -501.875f, 9f)),
                new OccluderDef("region003_shrub_border_23", OcclusionMode.Solid, 1078.75f, -497.5f, new AtlasCutout(2216, 3120, 132, 112, 1062.5f, -500f), false, default, default, true, new Capsule(1080.9375f, -495f, 1080.9375f, -495f, 9f)),
                new OccluderDef("region003_fern_border_24", OcclusionMode.Solid, 1478.75f, -525.625f, new AtlasCutout(1020, 3452, 160, 128, 1458.75f, -528.75f), false, default, default, true, new Capsule(1481.25f, -522.5f, 1481.25f, -522.5f, 9f)),
                new OccluderDef("region003_boulder_2420_850", OcclusionMode.Solid, 1716.25f, 274.375f, new AtlasCutout(1400, 2172, 332, 196, 1666.25f, 271.25f), false, default, default, true, new Capsule(1700.3125f, 280.3125f, 1732.8125f, 280.3125f, 19f)),
                new OccluderDef("region003_boulder_4470_720", OcclusionMode.Solid, 2356.875f, 315f, new AtlasCutout(3708, 3444, 328, 196, 2308.75f, 311.25f), false, default, default, true, new Capsule(2341.5625f, 320f, 2374.0625f, 320f, 19f)),
                new OccluderDef("region003_boulder_3450_3080", OcclusionMode.Solid, 2038.125f, -422.5f, new AtlasCutout(3708, 3244, 328, 196, 1986.25f, -427.5f), false, default, default, true, new Capsule(2021.5625f, -419.0625f, 2054.0625f, -419.0625f, 19f)),
                new OccluderDef("region003_boulder_4750_2930", OcclusionMode.Solid, 2444.375f, -375.625f, new AtlasCutout(2356, 2384, 328, 196, 2396.25f, -378.75f), false, default, default, true, new Capsule(2427.5f, -369.6875f, 2460f, -369.6875f, 19f)),
                new OccluderDef("region003_boulder_1300_1830", OcclusionMode.Solid, 1366.25f, -31.875f, new AtlasCutout(1944, 3236, 332, 192, 1317.5f, -33.75f), false, default, default, true, new Capsule(1350f, -25.625f, 1382.5f, -25.625f, 19f)),
                new OccluderDef("region003_boulder_2900_2220", OcclusionMode.Solid, 1866.25f, -153.75f, new AtlasCutout(1976, 1848, 332, 196, 1820f, -156.25f), false, default, default, true, new Capsule(1850.9375f, -147.5f, 1883.4375f, -147.5f, 19f)),
            },
            footprints: Array.Empty<Capsule>(),
            barriers: new BarrierLoop[]
            {
                new BarrierLoop(
                    "region003_bluff_east_ridge",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        2050f, 120f,
                        2180f, 90f,
                        2350f, 150f,
                        2550f, 220f,
                        2720f, 290f,
                        2860f, 345f,
                        2830f, 410f,
                        2650f, 375f,
                        2450f, 295f,
                        2250f, 225f,
                        2100f, 165f,
                    }),
                new BarrierLoop(
                    "region003_bluff_north_rib",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        1950f, 300f,
                        2150f, 390f,
                        2200f, 360f,
                        2010f, 275f,
                    }),
                new BarrierLoop(
                    "region003_bluff_se_rib",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        2040f, -400f,
                        2320f, -335f,
                        2415f, -355f,
                        2220f, -408f,
                    }),
            },
            probes: new MovementProbe[]
            {
                new MovementProbe("region003_glade_clearing_pass", 1100f, -100f, 1620f, 150f, true),
                new MovementProbe("region003_eastern_slope_pass", 1750f, -80f, 2300f, -120f, true),
                new MovementProbe("region003_bluff_east_blocked", 2450f, 150f, 2450f, 340f, false),
                new MovementProbe("region003_crag_glade_blocked", 1520f, -240f, 1520f, -110f, false),
                new MovementProbe("region003_crag_high_east_blocked", 2580f, 0f, 2500f, 130f, false),
                new MovementProbe("region003_boulder_blocked", 1715f, 230f, 1715f, 340f, false),
            });
    }
}
