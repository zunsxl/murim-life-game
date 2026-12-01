namespace Murim.Core.World
{
    /// <summary>
    /// Derived runtime metadata, occluder atlas cutouts, collision primitives, and probes for REGION_000 (Starting valley).
    /// </summary>
    internal static class Region000
    {
        internal static readonly RegionData Data = new RegionData(
            regionIndex: 0,
            derived: true,
            groundResource: "ground_region_000",
            occluderAtlasResource: "occluders_region_000",
            atlasWidthPx: 4096,
            atlasHeightPx: 2048,
            occluders: new OccluderDef[]
            {
                new OccluderDef("region000_pine_hero", OcclusionMode.Fade, -35.9375f, -4.0625f, new AtlasCutout(0, 0, 380, 352, -91.25f, -8.75f), true, new AtlasCutout(2804, 196, 588, 384, -125f, 6.25f), new RectCu(-123.4375f, 8.4375f, 56.875f, 123.75f), true, new Capsule(-30.9375f, 5.9375f, -30.9375f, 5.9375f, 14f)),
                new OccluderDef("region000_tree_west", OcclusionMode.Fade, -390f, 132.5f, new AtlasCutout(3076, 1632, 316, 416, -427.5f, 128.75f), true, new AtlasCutout(2176, 260, 624, 508, -482.5f, 150f), new RectCu(-480f, 151.5625f, -290f, 306.25f), true, new Capsule(-384.375f, 148.125f, -384.375f, 148.125f, 10f)),
                new OccluderDef("region000_flower_nw", OcclusionMode.Fade, -847.5f, 265f, new AtlasCutout(3396, 1668, 528, 380, -917.5f, 261.25f), true, new AtlasCutout(1452, 1508, 756, 540, -950f, 283.75f), new RectCu(-947.8125f, 285.3125f, -715.9375f, 450.3125f), true, new Capsule(-842.8125f, 281.875f, -842.8125f, 281.875f, 12f)),
                new OccluderDef("region000_crag_west", OcclusionMode.Solid, -685f, -72.5f, new AtlasCutout(0, 1384, 1448, 664, -887.5f, -75f), false, default, default, true, new Capsule(-798.4375f, -49.0625f, -553.4375f, -48.75f, 34f)),
                new OccluderDef("region000_crag_rear", OcclusionMode.Solid, -291.25f, 325f, new AtlasCutout(0, 768, 1052, 612, -440f, 321.25f), false, default, default, true, new Capsule(-383.125f, 345.3125f, -188.125f, 345.3125f, 32f)),
                new OccluderDef("region000_crag_river", OcclusionMode.Solid, 527.5f, -303.75f, new AtlasCutout(1056, 964, 1068, 416, 483.75f, -311.25f), false, default, default, true, new Capsule(507.8125f, -294.0625f, 707.8125f, -290.3125f, 28f)),
                new OccluderDef("region000_crag_south", OcclusionMode.Solid, -585f, -480f, new AtlasCutout(0, 356, 1164, 408, -831.25f, -483.75f), false, default, default, true, new Capsule(-710.625f, -467.5f, -494.0625f, -467.1875f, 30f)),
                new OccluderDef("region000_bamboo_rear_01", OcclusionMode.Fade, 213.4375f, 235.3125f, new AtlasCutout(3396, 68, 180, 700, 182.5f, 232.5f), true, new AtlasCutout(2804, 584, 424, 656, 123.75f, 248.75f), new RectCu(126.5625f, 250.9375f, 254.0625f, 451.875f), true, new Capsule(209.375f, 255.9375f, 221.5625f, 255.625f, 11f)),
                new OccluderDef("region000_bamboo_rear_04", OcclusionMode.Fade, 143.125f, 347.8125f, new AtlasCutout(3232, 1208, 156, 420, 117.5f, 341.25f), true, new AtlasCutout(2212, 1528, 396, 520, 108.75f, 355f), new RectCu(111.25f, 357.1875f, 230.3125f, 515.625f), true, new Capsule(120f, 359.375f, 154.0625f, 360.3125f, 11f)),
                new OccluderDef("region000_bamboo_rear_02", OcclusionMode.Fade, 282.8125f, 224.375f, new AtlasCutout(3396, 1208, 436, 456, 211.25f, 215f), true, new AtlasCutout(1680, 116, 492, 844, 198.75f, 237.5f), new RectCu(200.9375f, 239.6875f, 350.3125f, 499.375f), true, new Capsule(233.4375f, 247.1875f, 293.125f, 249.375f, 12f)),
                new OccluderDef("region000_bamboo_rear_03", OcclusionMode.Fade, 258.75f, 286.5625f, new AtlasCutout(3836, 808, 236, 408, 220f, 283.75f), true, new AtlasCutout(2660, 1244, 412, 804, 197.5f, 305f), new RectCu(200f, 306.875f, 324.375f, 554.6875f), true, new Capsule(224.0625f, 306.875f, 273.125f, 312.1875f, 12f)),
                new OccluderDef("region000_bamboo_gorge_01", OcclusionMode.Fade, 755f, -54.0625f, new AtlasCutout(3232, 772, 384, 432, 683.75f, -57.5f), true, new AtlasCutout(2176, 772, 480, 732, 663.75f, -38.75f), new RectCu(665.9375f, -36.875f, 811.25f, 188.75f), true, new Capsule(724.0625f, -36.875f, 782.8125f, -31.25f, 12f)),
                new OccluderDef("region000_bamboo_gorge_02", OcclusionMode.Fade, 883.75f, -53.4375f, new AtlasCutout(3836, 1220, 228, 444, 840f, -56.25f), true, new AtlasCutout(1168, 136, 508, 824, 808.75f, -35f), new RectCu(811.25f, -33.125f, 965f, 220.9375f), true, new Capsule(844.375f, -33.125f, 902.1875f, -33.125f, 12f)),
                new OccluderDef("region000_fern_west", OcclusionMode.Solid, -697.5f, -116.25f, new AtlasCutout(384, 8, 372, 124, -760f, -118.75f), false, default, default, true, new Capsule(-732.5f, -111.875f, -665f, -111.875f, 11f)),
            },
            footprints: new Capsule[]
            {
                new Capsule(-870f, 235f, -810f, 235f, 22f),
                new Capsule(-515f, 385f, -490f, 385f, 18f),
                new Capsule(-750f, 75f, -620f, 50f, 40f),
                new Capsule(845f, -430f, 915f, -415f, 24f),
                new Capsule(-335f, -495f, -315f, -495f, 18f),
                new Capsule(-190f, -520f, -155f, -515f, 18f),
            },
            barriers: new BarrierLoop[]
            {
                new BarrierLoop(
                    "region000_spring_pool",
                    BarrierKind.SpringPool,
                    new float[]
                    {
                        -248f, -12f,
                        -230f, 16f,
                        -155f, 34f,
                        -40f, 38f,
                        68f, 30f,
                        122f, 6f,
                        125f, -22f,
                        72f, -48f,
                        -40f, -56f,
                        -155f, -50f,
                        -230f, -34f,
                    }),
                new BarrierLoop(
                    "region000_river_west_bend",
                    BarrierKind.DeepWater,
                    new float[]
                    {
                        -230f, -205f,
                        -350f, -210f,
                        -500f, -215f,
                        -620f, -230f,
                        -760f, -260f,
                        -890f, -295f,
                        -960f, -315f,
                        -960f, -445f,
                        -820f, -445f,
                        -720f, -465f,
                        -630f, -460f,
                        -575f, -475f,
                        -550f, -505f,
                        -525f, -540f,
                        -255f, -540f,
                        -330f, -505f,
                        -450f, -475f,
                        -590f, -450f,
                        -700f, -425f,
                        -735f, -380f,
                        -735f, -325f,
                        -640f, -295f,
                        -480f, -280f,
                        -330f, -275f,
                        -230f, -255f,
                    }),
                new BarrierLoop(
                    "region000_river_east_pool",
                    BarrierKind.DeepWater,
                    new float[]
                    {
                        50f, -145f,
                        160f, -110f,
                        260f, -90f,
                        420f, -90f,
                        560f, -105f,
                        580f, -170f,
                        450f, -205f,
                        250f, -230f,
                        75f, -205f,
                    }),
                new BarrierLoop(
                    "region000_waterfall_gorge",
                    BarrierKind.SteepBluff,
                    new float[]
                    {
                        580f, 540f,
                        790f, 540f,
                        780f, 360f,
                        700f, 220f,
                        620f, 110f,
                        555f, 25f,
                        480f, -50f,
                        230f, -50f,
                        215f, 25f,
                        275f, 110f,
                        345f, 175f,
                        450f, 200f,
                        515f, 290f,
                        545f, 410f,
                    }),
            },
            probes: new MovementProbe[]
            {
                new MovementProbe("ford_f2_pass", -110.0f, -165.0f, -110.0f, -315.0f, true),
                new MovementProbe("ford_f2_deep", -275.0f, -170.0f, -275.0f, -270.0f, false),
                new MovementProbe("r000_north_clearing_pass", -200.0f, 140.0f, 120.0f, 140.0f, true),
                new MovementProbe("r000_south_clearing_pass", -100.0f, -380.0f, 320.0f, -380.0f, true),
                new MovementProbe("r000_peninsula_pass", -340.0f, -360.0f, -640.0f, -360.0f, true),
                new MovementProbe("r000_spring_pool_blocked", -40.0f, 70.0f, -40.0f, -12.0f, false),
                new MovementProbe("r000_waterfall_gorge_blocked", 160.0f, 60.0f, 345.0f, 60.0f, false),
                new MovementProbe("r000_bamboo_rear_blocked", 280.0f, 180.0f, 280.0f, 260.0f, false),
                new MovementProbe("r000_crag_west_blocked", -680.0f, -100.0f, -680.0f, -20.0f, false),
            });
    }
}
