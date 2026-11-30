using System;

namespace Murim.Core.World
{
    internal static class Region002
    {
        internal static readonly RegionData Data = new RegionData(
            regionIndex: 2,
            derived: true,
            groundResource: "ground_region_002",
            occluderAtlasResource: "occluders_region_002",
            atlasWidthPx: 4096,
            atlasHeightPx: 4096,
            occluders: new OccluderDef[]
            {
                new OccluderDef("region002_bamboo_north_01", OcclusionMode.Fade, 1444.6875f, 1295f, new AtlasCutout(3080, 1580, 172, 372, 1435f, 1291.25f), true, new AtlasCutout(1248, 3520, 476, 576, 1371.25f, 1405f), new RectCu(1373.75f, 1406.25f, 1517.5f, 1583.125f), true, new Capsule(1441.5f, 1299f, 1464.75f, 1299f, 9f)),
                new OccluderDef("region002_bamboo_north_02", OcclusionMode.Fade, 1547.5f, 1282.5f, new AtlasCutout(2384, 1580, 396, 372, 1483.75f, 1277.5f), true, new AtlasCutout(760, 3520, 484, 576, 1471.25f, 1390f), new RectCu(1473.75f, 1391.5625f, 1620.625f, 1568.4375f), true, new Capsule(1490.56f, 1286.5f, 1577.88f, 1286.5f, 9f)),
                new OccluderDef("region002_bamboo_north_03", OcclusionMode.Fade, 1627.1875f, 1289.0625f, new AtlasCutout(3256, 1580, 164, 372, 1600f, 1283.75f), true, new AtlasCutout(1728, 3520, 468, 576, 1572.5f, 1397.5f), new RectCu(1574.6875f, 1398.75f, 1717.1875f, 1575.625f), true, new Capsule(1606.5f, 1293.06f, 1627.56f, 1293.06f, 9f)),
                new OccluderDef("region002_bamboo_west_01", OcclusionMode.Fade, 1136.5625f, 1110.9375f, new AtlasCutout(1352, 1188, 364, 360, 1083.75f, 1095f), true, new AtlasCutout(2588, 3536, 460, 560, 1063.75f, 1203.75f), new RectCu(1065.9375f, 1205.625f, 1205.3125f, 1375.9375f), true, new Capsule(1131.81f, 1114.94f, 1178.19f, 1114.94f, 9f)),
                new OccluderDef("region002_bamboo_west_02", OcclusionMode.Fade, 1235f, 1095f, new AtlasCutout(1720, 1188, 360, 360, 1178.75f, 1091.25f), true, new AtlasCutout(884, 2956, 416, 556, 1172.5f, 1201.25f), new RectCu(1175f, 1202.5f, 1301.25f, 1373.125f), true, new Capsule(1184.94f, 1099f, 1273.5f, 1099f, 9f)),
                new OccluderDef("region002_bamboo_west_03", OcclusionMode.Fade, 1296.5625f, 1102.8125f, new AtlasCutout(2084, 1188, 320, 360, 1268.75f, 1098.75f), true, new AtlasCutout(456, 2952, 424, 560, 1265f, 1207.5f), new RectCu(1266.25f, 1209.6875f, 1394.0625f, 1374.375f), true, new Capsule(1280.56f, 1106.81f, 1309.12f, 1106.81f, 9f)),
                new OccluderDef("region002_bamboo_south_01", OcclusionMode.Fade, 1065.9375f, 598.125f, new AtlasCutout(3424, 1580, 164, 372, 1051.25f, 590f), true, new AtlasCutout(396, 3516, 360, 580, 1002.5f, 702.5f), new RectCu(1005.3125f, 704.375f, 1113.4375f, 877.5f), true, new Capsule(1069.94f, 602.12f, 1094.12f, 602.12f, 9f)),
                new OccluderDef("region002_bamboo_south_02", OcclusionMode.Fade, 1128.75f, 595f, new AtlasCutout(2784, 1580, 292, 372, 1077.5f, 586.25f), true, new AtlasCutout(0, 3516, 392, 580, 1067.5f, 698.75f), new RectCu(1070f, 700.625f, 1187.5f, 877.5f), true, new Capsule(1095.56f, 599f, 1159.75f, 599f, 9f)),
                new OccluderDef("region002_bamboo_south_03", OcclusionMode.Fade, 1178.75f, 606.5625f, new AtlasCutout(3592, 1584, 128, 368, 1156.25f, 602.5f), true, new AtlasCutout(2200, 3520, 384, 576, 1152.5f, 715f), new RectCu(1154.0625f, 716.25f, 1270f, 893.125f), true, new Capsule(1163.69f, 610.56f, 1176.94f, 610.56f, 9f)),
                new OccluderDef("region002_pine_river", OcclusionMode.Fade, 2128.75f, 1057.5f, new AtlasCutout(988, 1964, 868, 460, 1998.75f, 1053.75f), true, new AtlasCutout(0, 828, 1016, 352, 1970f, 1105f), new RectCu(1971.5625f, 1107.1875f, 2285.9375f, 1212.5f), true, new Capsule(2111.25f, 1065.5f, 2111.25f, 1065.5f, 12f)),
                new OccluderDef("region002_pine_hill", OcclusionMode.Fade, 2710f, 922.5f, new AtlasCutout(0, 1956, 984, 468, 2553.75f, 920f), true, new AtlasCutout(0, 1184, 964, 364, 2563.75f, 970f), new RectCu(2566.25f, 974.375f, 2862.8125f, 1081.5625f), true, new Capsule(2705.94f, 930.5f, 2705.94f, 930.5f, 12f)),
                new OccluderDef("region002_pine_small", OcclusionMode.Fade, 2310f, 1251.25f, new AtlasCutout(3208, 844, 280, 336, 2266.25f, 1248.75f), true, new AtlasCutout(2264, 556, 544, 268, 2225f, 1287.5f), new RectCu(2226.25f, 1288.75f, 2393.125f, 1369.6875f), true, new Capsule(2305.94f, 1259.25f, 2305.94f, 1259.25f, 10f)),
                new OccluderDef("region002_broad_south", OcclusionMode.Fade, 1335f, 682.5f, new AtlasCutout(1720, 840, 292, 340, 1295f, 678.75f), true, new AtlasCutout(2016, 844, 468, 336, 1261.25f, 727.5f), new RectCu(1263.125f, 729.6875f, 1405.3125f, 830f), true, new Capsule(1324.38f, 690.5f, 1324.38f, 690.5f, 10f)),
                new OccluderDef("region002_flower_north", OcclusionMode.Fade, 2447.5f, 1363.75f, new AtlasCutout(3312, 2000, 364, 424, 2386.25f, 1358.75f), true, new AtlasCutout(1824, 512, 436, 312, 2378.75f, 1405f), new RectCu(2380.9375f, 1406.875f, 2513.125f, 1500.625f), true, new Capsule(2437.81f, 1371.75f, 2437.81f, 1371.75f, 10f)),
                new OccluderDef("region002_broad_northeast", OcclusionMode.Fade, 2722.5f, 1440f, new AtlasCutout(2596, 2000, 712, 424, 2602.5f, 1436.25f), true, new AtlasCutout(876, 1564, 848, 388, 2590f, 1492.5f), new RectCu(2592.5f, 1495f, 2853.4375f, 1612.5f), true, new Capsule(2730f, 1448f, 2730f, 1448f, 12f)),
                new OccluderDef("region002_fern", OcclusionMode.Solid, 2672.5f, 1170f, new AtlasCutout(3676, 700, 168, 124, 2647.5f, 1167.5f), false, default, default, true, new Capsule(2673.44f, 1178f, 2673.44f, 1178f, 9f)),
                new OccluderDef("region002_placement_011_01", OcclusionMode.Fade, 1080f, 1356.25f, new AtlasCutout(3492, 844, 156, 336, 1071.25f, 1352.5f), true, new AtlasCutout(440, 2428, 428, 520, 1013.75f, 1453.75f), new RectCu(1016.5625f, 1455.9375f, 1145.3125f, 1614.375f), true, new Capsule(1077.75f, 1360.25f, 1097.56f, 1360.25f, 9f)),
                new OccluderDef("region002_placement_011_02", OcclusionMode.Fade, 1172.5f, 1355f, new AtlasCutout(2488, 844, 356, 336, 1115f, 1350f), true, new AtlasCutout(3388, 2992, 436, 520, 1103.75f, 1451.25f), new RectCu(1106.25f, 1452.8125f, 1237.8125f, 1611.25f), true, new Capsule(1122.12f, 1359f, 1199.12f, 1359f, 9f)),
                new OccluderDef("region002_placement_011_03", OcclusionMode.Fade, 1243.4375f, 1356.25f, new AtlasCutout(3812, 844, 148, 336, 1218.75f, 1351.25f), true, new AtlasCutout(1304, 2428, 424, 520, 1193.75f, 1452.5f), new RectCu(1196.5625f, 1454.6875f, 1324.375f, 1613.125f), true, new Capsule(1225.25f, 1360.25f, 1243.5f, 1360.25f, 9f)),
                new OccluderDef("region002_placement_012_01", OcclusionMode.Fade, 1745.3125f, 1341.875f, new AtlasCutout(1396, 836, 160, 344, 1736.25f, 1338.75f), true, new AtlasCutout(1760, 2976, 440, 536, 1677.5f, 1443.75f), new RectCu(1679.375f, 1445f, 1812.8125f, 1609.6875f), true, new Capsule(1742.75f, 1345.88f, 1763.5f, 1345.88f, 9f)),
                new OccluderDef("region002_placement_012_02", OcclusionMode.Fade, 1835f, 1332.5f, new AtlasCutout(1020, 832, 372, 348, 1775f, 1327.5f), true, new AtlasCutout(1304, 2972, 452, 540, 1763.75f, 1432.5f), new RectCu(1765.9375f, 1434.0625f, 1902.5f, 1598.75f), true, new Capsule(1782.12f, 1336.5f, 1862.88f, 1336.5f, 9f)),
                new OccluderDef("region002_placement_012_03", OcclusionMode.Fade, 1909.6875f, 1337.8125f, new AtlasCutout(1560, 836, 156, 344, 1883.75f, 1333.75f), true, new AtlasCutout(2204, 2976, 440, 536, 1858.75f, 1438.75f), new RectCu(1860.9375f, 1440f, 1993.75f, 1604.375f), true, new Capsule(1890.88f, 1341.81f, 1910.06f, 1341.81f, 9f)),
                new OccluderDef("region002_placement_013_01", OcclusionMode.Fade, 970.625f, 1172.5f, new AtlasCutout(648, 500, 148, 324, 961.25f, 1161.25f), true, new AtlasCutout(2992, 2448, 400, 500, 908.75f, 1258.75f), new RectCu(911.5625f, 1260.625f, 1031.5625f, 1413.125f), true, new Capsule(968.69f, 1176.5f, 986.62f, 1176.5f, 9f)),
                new OccluderDef("region002_placement_013_02", OcclusionMode.Fade, 1053.75f, 1163.75f, new AtlasCutout(1476, 504, 344, 320, 998.75f, 1158.75f), true, new AtlasCutout(2160, 2448, 420, 500, 987.5f, 1256.25f), new RectCu(989.6875f, 1257.5f, 1116.25f, 1410f), true, new Capsule(1005.25f, 1167.75f, 1079.12f, 1167.75f, 9f)),
                new OccluderDef("region002_placement_013_03", OcclusionMode.Fade, 1122.8125f, 1168.75f, new AtlasCutout(800, 500, 144, 324, 1098.75f, 1163.75f), true, new AtlasCutout(2584, 2448, 404, 500, 1076.25f, 1261.25f), new RectCu(1077.8125f, 1263.125f, 1200.625f, 1415.625f), true, new Capsule(1105.88f, 1172.75f, 1122.88f, 1172.75f, 9f)),
                new OccluderDef("region002_placement_014_01", OcclusionMode.Fade, 1385.625f, 1104.6875f, new AtlasCutout(2408, 1188, 168, 360, 1376.25f, 1101.25f), true, new AtlasCutout(3052, 3536, 456, 560, 1315f, 1210f), new RectCu(1317.1875f, 1211.875f, 1455.625f, 1382.5f), true, new Capsule(1382.75f, 1108.69f, 1404.75f, 1108.69f, 9f)),
                new OccluderDef("region002_placement_014_02", OcclusionMode.Fade, 1478.75f, 1095f, new AtlasCutout(968, 1188, 380, 360, 1417.5f, 1090f), true, new AtlasCutout(3512, 3536, 456, 560, 1405f, 1198.75f), new RectCu(1407.5f, 1200.625f, 1544.6875f, 1371.25f), true, new Capsule(1424f, 1099f, 1507.56f, 1099f, 9f)),
                new OccluderDef("region002_placement_014_03", OcclusionMode.Fade, 1555.9375f, 1100.9375f, new AtlasCutout(2580, 1188, 156, 360, 1530f, 1096.25f), true, new AtlasCutout(0, 2952, 452, 560, 1503.75f, 1205f), new RectCu(1505.3125f, 1207.1875f, 1643.125f, 1377.8125f), true, new Capsule(1536.19f, 1104.94f, 1556.62f, 1104.94f, 9f)),
                new OccluderDef("region002_placement_015_01", OcclusionMode.Fade, 1630f, 1205.625f, new AtlasCutout(3652, 844, 156, 336, 1621.25f, 1202.5f), true, new AtlasCutout(872, 2428, 428, 520, 1563.75f, 1303.75f), new RectCu(1566.5625f, 1305.3125f, 1695.3125f, 1463.75f), true, new Capsule(1627.75f, 1209.62f, 1647.56f, 1209.62f, 9f)),
                new OccluderDef("region002_placement_015_02", OcclusionMode.Fade, 1722.5f, 1195f, new AtlasCutout(2848, 844, 356, 336, 1665f, 1190f), true, new AtlasCutout(0, 2428, 436, 520, 1653.75f, 1291.25f), new RectCu(1656.25f, 1292.8125f, 1787.8125f, 1451.25f), true, new Capsule(1672.12f, 1199f, 1749.12f, 1199f, 9f)),
                new OccluderDef("region002_placement_015_03", OcclusionMode.Fade, 1793.4375f, 1200.9375f, new AtlasCutout(0, 488, 148, 336, 1768.75f, 1196.25f), true, new AtlasCutout(1732, 2428, 424, 520, 1743.75f, 1297.5f), new RectCu(1746.5625f, 1299.375f, 1874.375f, 1457.8125f), true, new Capsule(1775.25f, 1204.94f, 1793.5f, 1204.94f, 9f)),
                new OccluderDef("region002_placement_016", OcclusionMode.Fade, 1897.5f, 1420f, new AtlasCutout(1860, 1984, 732, 440, 1773.75f, 1415f), true, new AtlasCutout(0, 1552, 872, 400, 1761.25f, 1473.75f), new RectCu(1763.4375f, 1476.25f, 2031.875f, 1596.875f), true, new Capsule(1904.69f, 1428f, 1904.69f, 1428f, 12f)),
                new OccluderDef("region002_placement_017", OcclusionMode.Fade, 2622.5f, 1455f, new AtlasCutout(1728, 1564, 652, 388, 2512.5f, 1451.25f), true, new AtlasCutout(2740, 1192, 776, 356, 2501.25f, 1502.5f), new RectCu(2503.4375f, 1505f, 2741.875f, 1612.5f), true, new Capsule(2629.06f, 1463f, 2629.06f, 1463f, 12f)),
                new OccluderDef("region002_placement_018", OcclusionMode.Fade, 2822.5f, 1332.5f, new AtlasCutout(152, 492, 492, 332, 2726.25f, 1328.75f), true, new AtlasCutout(948, 504, 524, 320, 2716.25f, 1372.5f), new RectCu(2718.4375f, 1375.9375f, 2878.75f, 1470.3125f), true, new Capsule(2827.5f, 1340.5f, 2827.5f, 1340.5f, 12f)),
                new OccluderDef("region002_placement_028", OcclusionMode.Solid, 1672.5f, 920f, new AtlasCutout(3848, 700, 168, 124, 1647.5f, 917.5f), false, default, default, true, new Capsule(1673.44f, 928f, 1673.44f, 928f, 9f)),
                new OccluderDef("region002_placement_029", OcclusionMode.Solid, 1972.5f, 813.75f, new AtlasCutout(512, 368, 156, 116, 1948.75f, 811.25f), false, default, default, true, new Capsule(1973.12f, 821.75f, 1973.12f, 821.75f, 9f)),
                new OccluderDef("region002_placement_030", OcclusionMode.Solid, 2178.75f, 813.75f, new AtlasCutout(0, 360, 168, 124, 2153.75f, 811.25f), false, default, default, true, new Capsule(2179.69f, 821.75f, 2179.69f, 821.75f, 9f)),
                new OccluderDef("region002_placement_031", OcclusionMode.Solid, 2460f, 632.5f, new AtlasCutout(832, 372, 152, 112, 2437.5f, 630f), false, default, default, true, new Capsule(2460.78f, 640.5f, 2460.78f, 640.5f, 9f)),
                new OccluderDef("region002_placement_032", OcclusionMode.Solid, 2710f, 657.5f, new AtlasCutout(172, 360, 168, 124, 2685f, 655f), false, default, default, true, new Capsule(2710.94f, 665.5f, 2710.94f, 665.5f, 9f)),
                new OccluderDef("region002_placement_033", OcclusionMode.Solid, 2460f, 1182.5f, new AtlasCutout(344, 364, 164, 120, 2435f, 1180f), false, default, default, true, new Capsule(2460.94f, 1190.5f, 2460.94f, 1190.5f, 9f)),
                new OccluderDef("region002_placement_034", OcclusionMode.Solid, 1335f, 920f, new AtlasCutout(672, 368, 156, 116, 1311.25f, 917.5f), false, default, default, true, new Capsule(1335.62f, 928f, 1335.62f, 928f, 9f)),
                new OccluderDef("region002_placement_035", OcclusionMode.Solid, 1016.25f, 595f, new AtlasCutout(988, 372, 152, 112, 993.75f, 592.5f), false, default, default, true, new Capsule(1017.03f, 603f, 1017.03f, 603f, 9f)),
                new OccluderDef("region002_placement_039", OcclusionMode.Solid, 1522.5f, 932.5f, new AtlasCutout(3416, 668, 256, 156, 1482.5f, 930f), false, default, default, true, new Capsule(1510.78f, 947.08f, 1533.91f, 947.08f, 16f)),
                new OccluderDef("region002_placement_040", OcclusionMode.Solid, 1953.75f, 1063.75f, new AtlasCutout(2812, 636, 312, 188, 1905f, 1061.25f), false, default, default, true, new Capsule(1938.46f, 1081.01f, 1968.73f, 1081.01f, 18.5f)),
                new OccluderDef("region002_placement_041", OcclusionMode.Solid, 2385f, 920f, new AtlasCutout(3128, 652, 284, 172, 2341.25f, 917.5f), false, default, default, true, new Capsule(2371.2f, 935.65f, 2398.8f, 935.65f, 16.8f)),
                new OccluderDef("region002_crag_ridge", OcclusionMode.Solid, 2485f, 1082.5f, new AtlasCutout(2648, 2992, 736, 520, 2370f, 1076.25f), false, default, default, true, new Capsule(2435f, 1110f, 2545f, 1150f, 32f)),
            },
            footprints: new Capsule[]
            {
                new Capsule(1900f, 680f, 1900f, 680f, 22f),
                new Capsule(2170f, 640f, 2210f, 645f, 22f),
            },
            barriers: new BarrierLoop[]
            {
                new BarrierLoop("region002_headwater_channel", BarrierKind.DeepWater, new float[] { 960f, 1096f, 1060f, 1072f, 1230f, 1062f, 1460f, 1072f, 1555f, 1094f, 1640f, 1155f, 1720f, 1186f, 1800f, 1192f, 1930f, 1260f, 2050f, 1345f, 2140f, 1425f, 2135f, 1510f, 2085f, 1580f, 2065f, 1620f, 2585f, 1620f, 2460f, 1555f, 2280f, 1500f, 2240f, 1420f, 2160f, 1310f, 1990f, 1210f, 1820f, 1140f, 1670f, 1065f, 1580f, 995f, 1350f, 985f, 1120f, 1005f, 960f, 1020f }),
                new BarrierLoop("region002_bluff_central_west", BarrierKind.SteepBluff, new float[] { 1545f, 905f, 1690f, 895f, 1850f, 875f, 2050f, 910f, 2300f, 955f, 2460f, 995f, 2350f, 1045f, 2240f, 1085f, 2160f, 1055f, 2128f, 1042f, 2090f, 1065f, 1950f, 1052f, 1750f, 1020f, 1690f, 965f, 1672f, 908f, 1640f, 955f, 1555f, 925f }),
                new BarrierLoop("region002_bluff_central_cap", BarrierKind.SteepBluff, new float[] { 2148f, 1068f, 2270f, 1118f, 2360f, 1082f, 2245f, 1050f }),
                new BarrierLoop("region002_bluff_southeast", BarrierKind.SteepBluff, new float[] { 1840f, 640f, 1980f, 635f, 2150f, 615f, 2350f, 650f, 2550f, 700f, 2750f, 770f, 2880f, 810f, 2880f, 905f, 2745f, 905f, 2710f, 912f, 2650f, 925f, 2520f, 895f, 2420f, 845f, 2240f, 855f, 2178f, 798f, 2070f, 770f, 1980f, 705f, 1860f, 680f }),
                new BarrierLoop("region002_bluff_se_corner", BarrierKind.SteepBluff, new float[] { 2630f, 540f, 2880f, 540f, 2880f, 645f, 2760f, 630f }),
                new BarrierLoop("region002_bluff_east_shoulder", BarrierKind.SteepBluff, new float[] { 2475f, 1210f, 2640f, 1370f, 2780f, 1415f, 2805f, 1345f, 2785f, 1220f, 2620f, 1150f }),
            },
            probes: new MovementProbe[]
            {
                new MovementProbe("region002_meadow_clearing_pass", 1320f, 795f, 1750f, 795f, true),
                new MovementProbe("region002_ridge_saddle_pass", 1980f, 1130f, 2380f, 1300f, true),
                new MovementProbe("region002_headwater_blocked", 1950f, 1340f, 2220f, 1250f, false),
                new MovementProbe("region002_bluff_central_blocked", 1900f, 830f, 1900f, 1020f, false),
                new MovementProbe("region002_bluff_se_blocked", 2350f, 610f, 2350f, 820f, false),
                new MovementProbe("region002_bamboo_west_blocked", 1220f, 1030f, 1220f, 1150f, false),
            });
    }
}
