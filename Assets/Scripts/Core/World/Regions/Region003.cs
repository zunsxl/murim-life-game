using System;

namespace Murim.Core.World
{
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
                new OccluderDef("region003_pine_arch_north", OcclusionMode.Fade, 1703.75f, 315f, new AtlasCutout(1764, 3584, 940, 512, 1546.25f, 303.75f), true, new AtlasCutout(1020, 2076, 1016, 392, 1545f, 362.5f), new RectCu(1546.5625f, 364.0625f, 1860.9375f, 483.4375f), true, new Capsule(1736.56f, 323f, 1736.56f, 323f, 12f)),
                new OccluderDef("region003_pine_small_north", OcclusionMode.Fade, 2235f, 358.75f, new AtlasCutout(1916, 2500, 552, 420, 2151.25f, 356.25f), true, new AtlasCutout(732, 1736, 700, 332, 2123.75f, 406.25f), new RectCu(2125.625f, 407.5f, 2340.3125f, 508.125f), true, new Capsule(2222.5f, 366.75f, 2222.5f, 366.75f, 12f)),
                new OccluderDef("region003_pine_small_west", OcclusionMode.Fade, 1350.625f, 21.25f, new AtlasCutout(1332, 2484, 580, 436, 1262.5f, 18.75f), true, new AtlasCutout(0, 1720, 728, 348, 1235f, 70f), new RectCu(1236.5625f, 71.875f, 1460.3125f, 176.875f), true, new Capsule(1337.81f, 29.25f, 1337.81f, 29.25f, 12f)),
                new OccluderDef("region003_pine_upright_east", OcclusionMode.Fade, 2644.375f, -269.375f, new AtlasCutout(1164, 3572, 596, 524, 2548.75f, -273.75f), true, new AtlasCutout(2472, 2516, 872, 404, 2508.75f, -212.5f), new RectCu(2510.3125f, -210.9375f, 2778.75f, -87.8125f), true, new Capsule(2679.38f, -261.38f, 2679.38f, -261.38f, 12f)),
                new OccluderDef("region003_pine_small_south", OcclusionMode.Fade, 1353.75f, -525.625f, new AtlasCutout(2988, 2948, 644, 484, 1256.25f, -527.5f), true, new AtlasCutout(2596, 2084, 816, 384, 1223.75f, -470f), new RectCu(1225.9375f, -468.75f, 1476.5625f, -351.25f), true, new Capsule(1338.44f, -517.62f, 1338.44f, -517.62f, 12f)),
                new OccluderDef("region003_pine_arch_west_edge", OcclusionMode.Fade, 997.5f, -400.625f, new AtlasCutout(2708, 3584, 940, 512, 840f, -412.5f), true, new AtlasCutout(0, 2072, 1016, 396, 838.75f, -353.75f), new RectCu(840.3125f, -351.5625f, 1154.6875f, -232.1875f), true, new Capsule(1030.31f, -392.62f, 1030.31f, -392.62f, 12f)),
                new OccluderDef("region003_flower_glade", OcclusionMode.Fade, 1997.5f, -388.125f, new AtlasCutout(3416, 2112, 500, 356, 1932.5f, -395f), true, new AtlasCutout(2072, 1788, 576, 280, 1910f, -353.75f), new RectCu(1912.1875f, -352.1875f, 2087.8125f, -268.125f), true, new Capsule(2011.25f, -380.12f, 2011.25f, -380.12f, 12f)),
                new OccluderDef("region003_flower_east", OcclusionMode.Fade, 2366.25f, -322.5f, new AtlasCutout(2040, 2076, 552, 392, 2293.75f, -330f), true, new AtlasCutout(1436, 1764, 632, 304, 2270f, -283.75f), new RectCu(2272.1875f, -282.5f, 2465.625f, -190.3125f), true, new Capsule(2382.81f, -314.5f, 2382.81f, -314.5f, 12f)),
                new OccluderDef("region003_crag_long_north", OcclusionMode.Solid, 1978.75f, 211.875f, new AtlasCutout(0, 2472, 1328, 448, 1778.75f, 187.5f), false, default, default, true, new Capsule(1825f, 226f, 2145f, 232f, 26f)),
                new OccluderDef("region003_crag_high_east", OcclusionMode.Solid, 2566.25f, 8.75f, new AtlasCutout(0, 3436, 1160, 660, 2385f, -22.5f), false, default, default, true, new Capsule(2435f, 12f, 2695f, 125f, 34f)),
                new OccluderDef("region003_crag_long_glade", OcclusionMode.Solid, 1522.5f, -191.25f, new AtlasCutout(0, 2924, 1508, 508, 1295f, -218.75f), false, default, default, true, new Capsule(1345f, -182f, 1715f, -172f, 28f)),
                new OccluderDef("region003_crag_long_south", OcclusionMode.Solid, 2647.5f, -497.5f, new AtlasCutout(1512, 2924, 1472, 508, 2420f, -525f), false, default, default, true, new Capsule(2470f, -488f, 2830f, -478f, 28f)),
                new OccluderDef("region003_boulder_2420_850", OcclusionMode.Solid, 1716.25f, 274.375f, new AtlasCutout(2652, 1876, 328, 192, 1665f, 271.25f), false, default, default, true, new Capsule(1699.88f, 291.8f, 1732.31f, 291.8f, 19f)),
                new OccluderDef("region003_boulder_4470_720", OcclusionMode.Solid, 2356.875f, 315f, new AtlasCutout(3648, 1876, 324, 192, 2306.25f, 312.5f), false, default, default, true, new Capsule(2340.51f, 332.42f, 2372.93f, 332.42f, 19f)),
                new OccluderDef("region003_boulder_3450_3080", OcclusionMode.Solid, 2038.125f, -422.5f, new AtlasCutout(0, 1524, 324, 192, 1987.5f, -425f), false, default, default, true, new Capsule(2021.76f, -405.08f, 2054.18f, -405.08f, 19f)),
                new OccluderDef("region003_boulder_4750_2930", OcclusionMode.Solid, 2444.375f, -375.625f, new AtlasCutout(328, 1524, 324, 192, 2393.75f, -378.75f), false, default, default, true, new Capsule(2428.01f, -358.2f, 2460.43f, -358.2f, 19f)),
                new OccluderDef("region003_boulder_1300_1830", OcclusionMode.Solid, 1366.25f, -31.875f, new AtlasCutout(2984, 1876, 328, 192, 1315f, -35f), false, default, default, true, new Capsule(1349.88f, -14.45f, 1382.31f, -14.45f, 19f)),
                new OccluderDef("region003_boulder_2900_2220", OcclusionMode.Solid, 1866.25f, -153.75f, new AtlasCutout(3316, 1876, 328, 192, 1815f, -156.25f), false, default, default, true, new Capsule(1849.88f, -136.32f, 1882.31f, -136.32f, 19f)),
                new OccluderDef("region003_shrub_border_1", OcclusionMode.Solid, 1085f, 336.875f, new AtlasCutout(1920, 1604, 128, 112, 1066.25f, 333.75f), false, default, default, true, new Capsule(1086.09f, 344.56f, 1086.09f, 344.56f, 9f)),
                new OccluderDef("region003_shrub_border_2", OcclusionMode.Solid, 1163.125f, 196.25f, new AtlasCutout(3240, 1604, 124, 112, 1145f, 193.75f), false, default, default, true, new Capsule(1164.22f, 203.94f, 1164.22f, 203.94f, 9f)),
                new OccluderDef("region003_fern_border_3", OcclusionMode.Solid, 1210f, -22.5f, new AtlasCutout(816, 1596, 156, 120, 1186.25f, -28.75f), false, default, default, true, new Capsule(1210f, -18.25f, 1210f, -18.25f, 9f)),
                new OccluderDef("region003_shrub_border_4", OcclusionMode.Solid, 1303.75f, -69.375f, new AtlasCutout(2052, 1604, 128, 112, 1285f, -72.5f), false, default, default, true, new Capsule(1304.84f, -61.69f, 1304.84f, -61.69f, 9f)),
                new OccluderDef("region003_shrub_border_5", OcclusionMode.Solid, 1241.25f, -216.25f, new AtlasCutout(2184, 1604, 128, 112, 1222.5f, -218.75f), false, default, default, true, new Capsule(1242.34f, -208.56f, 1242.34f, -208.56f, 9f)),
                new OccluderDef("region003_fern_border_6", OcclusionMode.Solid, 1819.375f, -210f, new AtlasCutout(976, 1596, 156, 120, 1795f, -216.25f), false, default, default, true, new Capsule(1819.38f, -205.75f, 1819.38f, -205.75f, 9f)),
                new OccluderDef("region003_shrub_border_7", OcclusionMode.Solid, 1891.25f, -253.75f, new AtlasCutout(2316, 1604, 128, 112, 1872.5f, -256.25f), false, default, default, true, new Capsule(1892.34f, -246.06f, 1892.34f, -246.06f, 9f)),
                new OccluderDef("region003_shrub_border_8", OcclusionMode.Solid, 1991.25f, 236.875f, new AtlasCutout(2448, 1604, 128, 112, 1972.5f, 233.75f), false, default, default, true, new Capsule(1992.34f, 244.56f, 1992.34f, 244.56f, 9f)),
                new OccluderDef("region003_fern_border_9", OcclusionMode.Solid, 2072.5f, 177.5f, new AtlasCutout(1136, 1596, 156, 120, 2048.75f, 171.25f), false, default, default, true, new Capsule(2072.5f, 181.75f, 2072.5f, 181.75f, 9f)),
                new OccluderDef("region003_shrub_border_10", OcclusionMode.Solid, 2147.5f, 68.125f, new AtlasCutout(2580, 1604, 128, 112, 2128.75f, 65f), false, default, default, true, new Capsule(2148.59f, 75.81f, 2148.59f, 75.81f, 9f)),
                new OccluderDef("region003_shrub_border_11", OcclusionMode.Solid, 2356.875f, -47.5f, new AtlasCutout(3368, 1604, 124, 112, 2338.75f, -50f), false, default, default, true, new Capsule(2357.97f, -39.81f, 2357.97f, -39.81f, 9f)),
                new OccluderDef("region003_fern_border_12", OcclusionMode.Solid, 2428.75f, -85f, new AtlasCutout(1296, 1596, 156, 120, 2405f, -91.25f), false, default, default, true, new Capsule(2428.75f, -80.75f, 2428.75f, -80.75f, 9f)),
                new OccluderDef("region003_shrub_border_13", OcclusionMode.Solid, 2528.75f, -60f, new AtlasCutout(2712, 1604, 128, 112, 2510f, -62.5f), false, default, default, true, new Capsule(2529.84f, -52.31f, 2529.84f, -52.31f, 9f)),
                new OccluderDef("region003_shrub_border_14", OcclusionMode.Solid, 2788.125f, -10f, new AtlasCutout(3496, 1604, 124, 112, 2770f, -12.5f), false, default, default, true, new Capsule(2789.22f, -2.31f, 2789.22f, -2.31f, 9f)),
                new OccluderDef("region003_fern_border_15", OcclusionMode.Solid, 2860f, 46.25f, new AtlasCutout(1776, 1596, 140, 120, 2836.25f, 40f), false, default, default, true, new Capsule(2858.12f, 50.5f, 2858.12f, 50.5f, 9f)),
                new OccluderDef("region003_shrub_border_16", OcclusionMode.Solid, 2478.75f, -338.125f, new AtlasCutout(2844, 1604, 128, 112, 2460f, -341.25f), false, default, default, true, new Capsule(2479.84f, -330.44f, 2479.84f, -330.44f, 9f)),
                new OccluderDef("region003_shrub_border_17", OcclusionMode.Solid, 2544.375f, -347.5f, new AtlasCutout(3624, 1604, 124, 112, 2526.25f, -350f), false, default, default, true, new Capsule(2545.47f, -339.81f, 2545.47f, -339.81f, 9f)),
                new OccluderDef("region003_fern_border_18", OcclusionMode.Solid, 2738.125f, -328.75f, new AtlasCutout(1456, 1596, 156, 120, 2713.75f, -335f), false, default, default, true, new Capsule(2738.12f, -324.5f, 2738.12f, -324.5f, 9f)),
                new OccluderDef("region003_shrub_border_19", OcclusionMode.Solid, 2819.375f, -350.625f, new AtlasCutout(3752, 1604, 124, 112, 2801.25f, -353.75f), false, default, default, true, new Capsule(2820.47f, -342.94f, 2820.47f, -342.94f, 9f)),
                new OccluderDef("region003_shrub_border_20", OcclusionMode.Solid, 2266.25f, -422.5f, new AtlasCutout(2976, 1604, 128, 112, 2247.5f, -425f), false, default, default, true, new Capsule(2267.34f, -414.81f, 2267.34f, -414.81f, 9f)),
                new OccluderDef("region003_fern_border_21", OcclusionMode.Solid, 2491.25f, -516.25f, new AtlasCutout(1616, 1596, 156, 120, 2467.5f, -522.5f), false, default, default, true, new Capsule(2491.25f, -512f, 2491.25f, -512f, 9f)),
                new OccluderDef("region003_shrub_border_22", OcclusionMode.Solid, 2866.25f, -503.75f, new AtlasCutout(3880, 1604, 104, 112, 2847.5f, -506.25f), false, default, default, true, new Capsule(2864.22f, -496.06f, 2864.22f, -496.06f, 9f)),
                new OccluderDef("region003_shrub_border_23", OcclusionMode.Solid, 1078.75f, -497.5f, new AtlasCutout(3108, 1604, 128, 112, 1060f, -500f), false, default, default, true, new Capsule(1079.84f, -489.81f, 1079.84f, -489.81f, 9f)),
                new OccluderDef("region003_fern_border_24", OcclusionMode.Solid, 1478.75f, -525.625f, new AtlasCutout(656, 1592, 156, 124, 1455f, -532.5f), false, default, default, true, new Capsule(1478.75f, -521.38f, 1478.75f, -521.38f, 9f)),
            },
            footprints: Array.Empty<Capsule>(),
            barriers: new BarrierLoop[]
            {
                new BarrierLoop("region003_bluff_east_ridge", BarrierKind.SteepBluff, new float[] { 2050f, 120f, 2180f, 90f, 2350f, 150f, 2550f, 220f, 2720f, 290f, 2860f, 345f, 2830f, 410f, 2650f, 375f, 2450f, 295f, 2250f, 225f, 2100f, 165f }),
                new BarrierLoop("region003_bluff_north_rib", BarrierKind.SteepBluff, new float[] { 1950f, 300f, 2150f, 390f, 2200f, 360f, 2010f, 275f }),
                new BarrierLoop("region003_bluff_se_rib", BarrierKind.SteepBluff, new float[] { 2040f, -400f, 2320f, -335f, 2415f, -355f, 2220f, -408f }),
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
