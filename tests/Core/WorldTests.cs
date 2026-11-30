using System;
using System.Collections.Generic;
using System.Globalization;
using Murim.Core.World;
using NUnit.Framework;

namespace Murim.Core.Tests
{
    public sealed class WorldTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void T_CORE_19_WorldScaleConversionsAndAtlasCutoutWorldRectAreExact()
        {
            // T-CORE-19 (F-01, F-05)
            WorldScale.MasterPixelToWorld(0f, 0f, out float x0, out float y0);
            Assert.That(x0, Is.EqualTo(-2880f));
            Assert.That(y0, Is.EqualTo(1620f));

            WorldScale.MasterPixelToWorld(9216f, 5184f, out float xMid, out float yMid);
            Assert.That(xMid, Is.EqualTo(0f));
            Assert.That(yMid, Is.EqualTo(0f));

            WorldScale.MasterPixelToWorld(18432f, 10368f, out float xEnd, out float yEnd);
            Assert.That(xEnd, Is.EqualTo(2880f));
            Assert.That(yEnd, Is.EqualTo(-1620f));

            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                RectCu rect = WorldData.RegionRect(r);
                float cx = (rect.MinX + rect.MaxX) * 0.5f;
                float cy = (rect.MinY + rect.MaxY) * 0.5f;
                WorldScale.WorldToMasterPixel(cx, cy, out float mx, out float my);
                WorldScale.MasterPixelToWorld(mx, my, out float roundX, out float roundY);
                Assert.That(roundX, Is.EqualTo(cx));
                Assert.That(roundY, Is.EqualTo(cy));
            }

            var cutout = new AtlasCutout(0, 0, 320, 160, -100f, -50f);
            RectCu worldRect = cutout.WorldRect;
            Assert.That(worldRect.MinX, Is.EqualTo(-100f));
            Assert.That(worldRect.MinY, Is.EqualTo(-50f));
            Assert.That(worldRect.MaxX, Is.EqualTo(0f));
            Assert.That(worldRect.MaxY, Is.EqualTo(0f));
        }

        [Test]
        public void T_CORE_20_CollisionWorldHandlesDeepRunsFordGapBluffBoulderAndFindFreePoint()
        {
            // T-CORE-20 (F-03, F-06, EC-3)
            var westDeep = new BarrierLoop(
                "west_deep",
                BarrierKind.DeepWater,
                new float[] { 0f, -50f, 220f, -50f, 220f, 50f, 0f, 50f });
            var eastDeep = new BarrierLoop(
                "east_deep",
                BarrierKind.DeepWater,
                new float[] { 380f, -50f, 600f, -50f, 600f, 50f, 380f, 50f });
            var bluff = new BarrierLoop(
                "steep_bluff",
                BarrierKind.SteepBluff,
                new float[] { 0f, 120f, 400f, 120f, 400f, 168f, 0f, 168f });
            var boulder = new Capsule(0f, -120f, 0f, -120f, 20f);

            WorldData world = CreateSingleDerivedRegionWorld(
                Array.Empty<OccluderDef>(),
                new[] { boulder },
                new[] { westDeep, eastDeep, bluff });
            var collision = new CollisionWorld(world);
            const float r = WorldScale.FigureRadiusCu;

            // Deep runs block at y = -57 from south and y = +57 from north.
            collision.MoveAndSlide(100f, -100f, 0f, 80f, r, out float wx, out float wy);
            Assert.That(wx, Is.EqualTo(100f).Within(Tolerance));
            Assert.That(wy, Is.EqualTo(-57f).Within(Tolerance));

            collision.MoveAndSlide(100f, 100f, 0f, -80f, r, out wx, out wy);
            Assert.That(wx, Is.EqualTo(100f).Within(Tolerance));
            Assert.That(wy, Is.EqualTo(57f).Within(Tolerance));

            // Ford at x = 300 passes cleanly; walking west/east off ford halts at deep-run edges.
            collision.MoveAndSlide(300f, -100f, 0f, 200f, r, out float fx, out float fy);
            Assert.That(fx, Is.EqualTo(300f).Within(Tolerance));
            Assert.That(fy, Is.EqualTo(100f).Within(Tolerance));

            collision.MoveAndSlide(300f, 0f, -120f, 0f, r, out float westEdgeX, out float westEdgeY);
            Assert.That(westEdgeX, Is.EqualTo(227f).Within(Tolerance));
            Assert.That(westEdgeY, Is.EqualTo(0f).Within(Tolerance));

            collision.MoveAndSlide(300f, 0f, 120f, 0f, r, out float eastEdgeX, out float eastEdgeY);
            Assert.That(eastEdgeX, Is.EqualTo(373f).Within(Tolerance));
            Assert.That(eastEdgeY, Is.EqualTo(0f).Within(Tolerance));

            // Inside loop check and FindFreePoint.
            Assert.That(collision.IsInsideLoop(100f, 0f), Is.True);
            bool found = collision.FindFreePoint(100f, 0f, r, out float freeX, out float freeY);
            Assert.That(found, Is.True);
            Assert.That(collision.IsInsideLoop(freeX, freeY), Is.False);
            Assert.That(Math.Abs(freeY) >= 57f || freeX >= 227f || freeX <= -7f, Is.True);

            // Bluff blocks from both south and north.
            collision.MoveAndSlide(200f, 80f, 0f, 60f, r, out float bsx, out float bsy);
            Assert.That(bsx, Is.EqualTo(200f).Within(Tolerance));
            Assert.That(bsy, Is.EqualTo(113f).Within(Tolerance));

            collision.MoveAndSlide(200f, 220f, 0f, -80f, r, out float bnx, out float bny);
            Assert.That(bnx, Is.EqualTo(200f).Within(Tolerance));
            Assert.That(bny, Is.EqualTo(175f).Within(Tolerance));

            // Boulder stops head-on and slides diagonally.
            collision.MoveAndSlide(0f, -170f, 0f, 50f, r, out float bx, out float by);
            Assert.That(bx, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(by, Is.EqualTo(-147f).Within(Tolerance));

            collision.MoveAndSlide(-25f, -145f, 30f, 30f, r, out float sx, out float sy);
            float distToBoulder = Distance(sx, sy, 0f, -120f);
            Assert.That(distToBoulder, Is.GreaterThanOrEqualTo(27f - 0.01f));
            Assert.That(sx > -25f || sy > -145f, Is.True);
        }

        [Test]
        public void T_CORE_21_MoveAndSlideMatchesSpecWorkedExamplesAndSanitizesInputs()
        {
            // T-CORE-21 (F-06, EC-2, RC-4)
            const float r = 7f;

            // Example 1: circle at (100, 0) r 20.
            var circleWorld = CreateSingleDerivedRegionWorld(
                Array.Empty<OccluderDef>(),
                new[] { new Capsule(100f, 0f, 100f, 0f, 20f) },
                Array.Empty<BarrierLoop>());
            var circleCol = new CollisionWorld(circleWorld);
            circleCol.MoveAndSlide(60f, 0f, 30f, 0f, r, out float x1, out float y1);
            Assert.That(x1, Is.EqualTo(73f).Within(Tolerance));
            Assert.That(y1, Is.EqualTo(0f).Within(Tolerance));

            // Example 2: segment (0, 100)-(200, 100) r 0.
            var segWorld = CreateSingleDerivedRegionWorld(
                Array.Empty<OccluderDef>(),
                new[] { new Capsule(0f, 100f, 200f, 100f, 0f) },
                Array.Empty<BarrierLoop>());
            var segCol = new CollisionWorld(segWorld);
            segCol.MoveAndSlide(50f, 80f, 30f, 30f, r, out float x2, out float y2);
            Assert.That(x2, Is.EqualTo(80f).Within(Tolerance));
            Assert.That(y2, Is.EqualTo(93f).Within(Tolerance));

            // Example 3: diagonal slide around circle (100, 0) r 20 in 8 moves of (5, 5).
            float px = 60f;
            float py = -20f;
            for (int i = 0; i < 8; i++)
            {
                circleCol.MoveAndSlide(px, py, 5f, 5f, r, out px, out py);
                Assert.That(Distance(px, py, 100f, 0f), Is.GreaterThanOrEqualTo(26.99f));
            }

            Assert.That(py, Is.GreaterThan(0f));

            // Example 4: world edge clamp.
            var emptyCol = new CollisionWorld(new WorldData(CloneShippedRegions()));
            emptyCol.MoveAndSlide(2870f, 0f, 30f, 0f, r, out float x4, out float y4);
            Assert.That(x4, Is.EqualTo(2873f));
            Assert.That(y4, Is.EqualTo(0f));

            // Input sanitization & enclosed FindFreePoint failure.
            emptyCol.MoveAndSlide(float.NaN, 0f, 10f, 0f, r, out float nanX, out float nanY);
            Assert.That(nanX, Is.EqualTo(0f));
            Assert.That(nanY, Is.EqualTo(0f));

            emptyCol.MoveAndSlide(10f, 20f, float.PositiveInfinity, 0f, r, out float infX, out float infY);
            Assert.That(infX, Is.EqualTo(10f));
            Assert.That(infY, Is.EqualTo(20f));

            emptyCol.MoveAndSlide(10f, 20f, 5f, 5f, 0f, out float zeroRX, out float zeroRY);
            Assert.That(zeroRX, Is.EqualTo(10f));
            Assert.That(zeroRY, Is.EqualTo(20f));

            Assert.That(emptyCol.IsInsideLoop(float.NaN, 0f), Is.False);
            Assert.That(emptyCol.FindFreePoint(0f, 0f, 0f, out _, out _), Is.False);

            var hugeLoop = new BarrierLoop(
                "huge",
                BarrierKind.DeepWater,
                new float[] { -600f, -600f, 600f, -600f, 600f, 600f, -600f, 600f });
            var enclosedCol = new CollisionWorld(CreateSingleDerivedRegionWorld(
                Array.Empty<OccluderDef>(),
                Array.Empty<Capsule>(),
                new[] { hugeLoop }));
            Assert.That(enclosedCol.FindFreePoint(0f, 0f, r, out _, out _), Is.False);

            // Regression (F1): huge moveLen / (radius * 0.5f) ratio must clamp to MaxSubSteps in float
            // rather than overflowing to int.MinValue and tunneling across a 100-cu DeepWater loop.
            var narrowWaterLoop = new BarrierLoop(
                "narrow_water",
                BarrierKind.DeepWater,
                new float[] { 50f, -50f, 150f, -50f, 150f, 50f, 50f, 50f });
            var subStepCol = new CollisionWorld(CreateSingleDerivedRegionWorld(
                Array.Empty<OccluderDef>(),
                Array.Empty<Capsule>(),
                new[] { narrowWaterLoop }));
            subStepCol.MoveAndSlide(0f, 0f, 300f, 0f, 1e-7f, out float subX, out float subY);
            Assert.That(subX, Is.LessThanOrEqualTo(50f));
            Assert.That(subY, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(subStepCol.IsInsideLoop(subX, subY), Is.False);

            // Regression (Nit 1): RectCu.IsEmpty treats NaN bounds as empty consistently with Contains/Intersects.
            Assert.That(new RectCu(float.NaN, 0f, 10f, 10f).IsEmpty, Is.True);
            Assert.That(new RectCu(0f, 0f, 10f, float.NaN).IsEmpty, Is.True);
            Assert.That(new RectCu(0f, 0f, 0f, 10f).IsEmpty, Is.True);
            Assert.That(new RectCu(0f, 0f, 10f, 10f).IsEmpty, Is.False);
        }

        [Test]
        public void T_CORE_22_TwentyThousandRandomMovesAreDeterministicAndNeverPenetrate()
        {
            // T-CORE-22 (F-06, EC-2, RC-4)
            const float radius = WorldScale.FigureRadiusCu;
            var rng = new Random(777);

            var footprints = new List<Capsule>(300);
            for (int i = 0; i < 200; i++)
            {
                float cx = RandomRange(rng, -2600f, 2600f);
                float cy = RandomRange(rng, -1400f, 1400f);
                float r = RandomRange(rng, 8f, 32f);
                footprints.Add(new Capsule(cx, cy, cx, cy, r));
            }

            for (int i = 0; i < 100; i++)
            {
                float ax = RandomRange(rng, -2600f, 2600f);
                float ay = RandomRange(rng, -1400f, 1400f);
                float bx = ax + RandomRange(rng, -80f, 80f);
                float by = ay + RandomRange(rng, -80f, 80f);
                float r = RandomRange(rng, 6f, 24f);
                footprints.Add(new Capsule(ax, ay, bx, by, r));
            }

            var barriers = new List<BarrierLoop>(20);
            for (int i = 0; i < 20; i++)
            {
                float lx = RandomRange(rng, -2500f, 2400f);
                float ly = RandomRange(rng, -1350f, 1250f);
                float w = RandomRange(rng, 40f, 120f);
                float h = RandomRange(rng, 40f, 120f);
                barriers.Add(new BarrierLoop(
                    "loop_" + i.ToString(CultureInfo.InvariantCulture),
                    BarrierKind.DeepWater,
                    new float[] { lx, ly, lx + w, ly, lx + w, ly + h, lx, ly + h }));
            }

            WorldData world = CreateSingleDerivedRegionWorld(
                Array.Empty<OccluderDef>(),
                footprints.ToArray(),
                barriers.ToArray());
            var collision = new CollisionWorld(world);

            Assert.That(collision.FindFreePoint(0f, 0f, radius, out float startX, out float startY), Is.True);

            var allEdges = new List<Capsule>(footprints);
            for (int i = 0; i < barriers.Count; i++)
            {
                float[] xy = barriers[i].Xy;
                int count = xy.Length / 2;
                for (int k = 0; k < count; k++)
                {
                    int next = (k + 1) % count;
                    allEdges.Add(new Capsule(xy[2 * k], xy[(2 * k) + 1], xy[2 * next], xy[(2 * next) + 1], 0f));
                }
            }

            var deltas = new float[20000 * 2];
            for (int i = 0; i < deltas.Length; i++)
            {
                deltas[i] = RandomRange(rng, -36f, 36f);
            }

            float[] runA = RunMoveSequence(collision, allEdges, startX, startY, radius, deltas, verifyInvariants: true);
            float[] runB = RunMoveSequence(collision, allEdges, startX, startY, radius, deltas, verifyInvariants: false);

            for (int i = 0; i < runA.Length; i++)
            {
                Assert.That(BitConverter.SingleToInt32Bits(runA[i]), Is.EqualTo(BitConverter.SingleToInt32Bits(runB[i])));
            }
        }

        [Test]
        public void T_CORE_23_DepthOrderSortsAnchorsAndComputesFigureOrderWithoutTies()
        {
            // T-CORE-23 (F-02, EC-1)
            var occ0 = CreateSolidOccluder("occ_minus50", 0f, -50f);
            var occ1 = CreateSolidOccluder("occ_100_pos5", 5f, 100f);
            var occ2 = CreateFadeOccluder("occ_300", 0f, 300f, new RectCu(-50f, 320f, 50f, 400f));
            var occ3 = CreateSolidOccluder("occ_100_neg5", -5f, 100f);

            WorldData world = CreateSingleDerivedRegionWorld(
                new[] { occ0, occ1, occ2, occ3 },
                Array.Empty<Capsule>(),
                Array.Empty<BarrierLoop>());
            var order = new DepthOrder(world);

            Assert.That(order.Count, Is.EqualTo(4));

            int idx300 = order.IndexOf(0, 2);
            int idx100Neg5 = order.IndexOf(0, 3);
            int idx100Pos5 = order.IndexOf(0, 1);
            int idxMinus50 = order.IndexOf(0, 0);

            Assert.That(idx300, Is.EqualTo(0));
            Assert.That(idx100Neg5, Is.EqualTo(1));
            Assert.That(idx100Pos5, Is.EqualTo(2));
            Assert.That(idxMinus50, Is.EqualTo(3));

            Assert.That(order.BaseOrder(0), Is.EqualTo(8000));
            Assert.That(order.CanopyOrder(0), Is.EqualTo(8001));
            Assert.That(order.BaseOrder(1), Is.EqualTo(8004));
            Assert.That(order.CanopyOrder(1), Is.EqualTo(8005));
            Assert.That(order.BaseOrder(2), Is.EqualTo(8008));
            Assert.That(order.CanopyOrder(2), Is.EqualTo(8009));
            Assert.That(order.BaseOrder(3), Is.EqualTo(8012));
            Assert.That(order.CanopyOrder(3), Is.EqualTo(8013));

            Assert.That(order.FigureOrder(400f), Is.EqualTo(7998));
            Assert.That(order.FigureOrder(300f), Is.EqualTo(7998));
            Assert.That(order.FigureOrder(200f), Is.EqualTo(8002));
            Assert.That(order.FigureOrder(100f), Is.EqualTo(8002));
            Assert.That(order.FigureOrder(0f), Is.EqualTo(8010));
            Assert.That(order.FigureOrder(-60f), Is.EqualTo(8014));

            var emptyOrder = new DepthOrder(new WorldData(CloneShippedRegions()));
            Assert.That(emptyOrder.Count, Is.EqualTo(0));
            Assert.That(emptyOrder.FigureOrder(0f), Is.EqualTo(7998));
            Assert.That(emptyOrder.IndexOf(0, 0), Is.EqualTo(-1));
        }

        [Test]
        public void T_CORE_24_CanopyFadeRulesObstructsOnlyBehindFadeAndStepsSymmetrically()
        {
            // T-CORE-24 (F-02, EC-1)
            OccluderDef fadeOcc = CreateFadeOccluder("fade_tree", 0f, 0f, new RectCu(-130f, 50f, 130f, 155f));
            OccluderDef solidOcc = CreateSolidOccluder("solid_rock", 0f, 0f);

            Assert.That(CanopyFadeRules.Obstructs(in fadeOcc, 0f, 60f), Is.True);
            Assert.That(CanopyFadeRules.Obstructs(in fadeOcc, 0f, -10f), Is.False);
            Assert.That(CanopyFadeRules.Obstructs(in fadeOcc, 140f, 60f), Is.False);
            Assert.That(CanopyFadeRules.Obstructs(in fadeOcc, 0f, 160f), Is.False);
            Assert.That(CanopyFadeRules.Obstructs(in fadeOcc, 0f, 20f), Is.True);

            Assert.That(CanopyFadeRules.Obstructs(in solidOcc, 0f, 60f), Is.False);
            Assert.That(CanopyFadeRules.Obstructs(in solidOcc, 0f, 20f), Is.False);
            Assert.That(CanopyFadeRules.Obstructs(in fadeOcc, float.NaN, 60f), Is.False);

            OcclusionTunables tunables = OcclusionTunables.Default;
            float alpha = 1f;
            float[] expectedFade = { 0.8375f, 0.675f, 0.5125f, 0.35f };
            for (int i = 0; i < expectedFade.Length; i++)
            {
                alpha = CanopyFadeRules.Step(alpha, obstructs: true, dt: 0.05f, in tunables);
                Assert.That(alpha, Is.EqualTo(expectedFade[i]).Within(0.0001f));
            }

            float[] expectedRestore = { 0.5125f, 0.675f, 0.8375f, 1.0f };
            for (int i = 0; i < expectedRestore.Length; i++)
            {
                alpha = CanopyFadeRules.Step(alpha, obstructs: false, dt: 0.05f, in tunables);
                Assert.That(alpha, Is.EqualTo(expectedRestore[i]).Within(0.0001f));
            }

            float clampedStep = CanopyFadeRules.Step(1f, obstructs: true, dt: 5f, in tunables);
            Assert.That(clampedStep, Is.EqualTo(0.675f).Within(0.0001f));

            Assert.That(CanopyFadeRules.Step(1f, obstructs: true, dt: float.NaN, in tunables), Is.EqualTo(1f));
            Assert.That(CanopyFadeRules.Step(1f, obstructs: true, dt: -1f, in tunables), Is.EqualTo(1f));
        }

        [Test]
        public void T_CORE_25_OcclusionTunablesValidationCoversSchemaAndRanges()
        {
            // T-CORE-25 (F-02)
            Assert.That(
                OcclusionTunables.TryCreate(
                    1,
                    OcclusionTunables.DefaultCanopyFadedAlpha,
                    OcclusionTunables.DefaultCanopyFadeSeconds,
                    out OcclusionTunables defaults,
                    out string reason),
                Is.True);
            Assert.That(reason, Is.Empty);
            Assert.That(defaults.CanopyFadedAlpha, Is.EqualTo(0.35f));
            Assert.That(defaults.CanopyFadeSeconds, Is.EqualTo(0.20f));

            Assert.That(OcclusionTunables.TryCreate(0, 0.35f, 0.20f, out _, out reason), Is.False);
            Assert.That(reason, Is.EqualTo("unsupported schemaVersion"));

            Assert.That(OcclusionTunables.TryCreate(2, 0.35f, 0.20f, out _, out reason), Is.False);
            Assert.That(reason, Is.EqualTo("unsupported schemaVersion"));

            Assert.That(OcclusionTunables.TryCreate(1, 0.09f, 0.20f, out _, out reason), Is.False);
            Assert.That(reason, Is.EqualTo("invalid canopyFadedAlpha"));

            Assert.That(OcclusionTunables.TryCreate(1, 0.91f, 0.20f, out _, out reason), Is.False);
            Assert.That(reason, Is.EqualTo("invalid canopyFadedAlpha"));

            Assert.That(OcclusionTunables.TryCreate(1, float.NaN, 0.20f, out _, out reason), Is.False);
            Assert.That(reason, Is.EqualTo("invalid canopyFadedAlpha"));

            Assert.That(OcclusionTunables.TryCreate(1, 0.35f, 0.04f, out _, out reason), Is.False);
            Assert.That(reason, Is.EqualTo("invalid canopyFadeSeconds"));

            Assert.That(OcclusionTunables.TryCreate(1, 0.35f, 1.01f, out _, out reason), Is.False);
            Assert.That(reason, Is.EqualTo("invalid canopyFadeSeconds"));

            Assert.That(OcclusionTunables.TryCreate(1, 0.35f, float.PositiveInfinity, out _, out reason), Is.False);
            Assert.That(reason, Is.EqualTo("invalid canopyFadeSeconds"));

            Assert.That(OcclusionTunables.TryCreate(1, 0.10f, 0.05f, out OcclusionTunables minT, out _), Is.True);
            Assert.That(minT.CanopyFadedAlpha, Is.EqualTo(0.10f));
            Assert.That(minT.CanopyFadeSeconds, Is.EqualTo(0.05f));

            Assert.That(OcclusionTunables.TryCreate(1, 0.90f, 1.0f, out OcclusionTunables maxT, out _), Is.True);
            Assert.That(maxT.CanopyFadedAlpha, Is.EqualTo(0.90f));
            Assert.That(maxT.CanopyFadeSeconds, Is.EqualTo(1.0f));
        }

        [Test]
        public void T_CORE_26_WorldScaleRegionRectsAndShippedResourceNamesMatchSpec()
        {
            // T-CORE-26 (F-01, F-05, RC-6)
            Assert.That(WorldScale.AdultHeightCu, Is.EqualTo(40f));
            Assert.That(WorldScale.FigureRadiusCu, Is.EqualTo(7f));
            Assert.That(WorldScale.FigureBodyWidthCu, Is.EqualTo(16f));
            Assert.That(WorldScale.PixelsPerWorldUnit, Is.EqualTo(320f));
            Assert.That(WorldScale.PixelsPerCu, Is.EqualTo(3.2f));
            Assert.That(WorldScale.MasterWidthPx, Is.EqualTo(18432));
            Assert.That(WorldScale.MasterHeightPx, Is.EqualTo(10368));
            Assert.That(WorldScale.RegionWidthPx, Is.EqualTo(6144));
            Assert.That(WorldScale.RegionHeightPx, Is.EqualTo(3456));

            var expectedRects = new[]
            {
                new RectCu(-960f, -540f, 960f, 540f),
                new RectCu(-960f, 540f, 960f, 1620f),
                new RectCu(960f, 540f, 2880f, 1620f),
                new RectCu(960f, -540f, 2880f, 540f),
                new RectCu(960f, -1620f, 2880f, -540f),
                new RectCu(-960f, -1620f, 960f, -540f),
                new RectCu(-2880f, -1620f, -960f, -540f),
                new RectCu(-2880f, -540f, -960f, 540f),
                new RectCu(-2880f, 540f, -960f, 1620f),
            };

            Assert.That(WorldData.Shipped.Regions.Length, Is.EqualTo(9));

            float totalArea = 0f;
            float minX = float.MaxValue;
            float minY = float.MaxValue;
            float maxX = float.MinValue;
            float maxY = float.MinValue;

            for (int i = 0; i < 9; i++)
            {
                RectCu r = WorldData.RegionRect(i);
                Assert.That(r.MinX, Is.EqualTo(expectedRects[i].MinX));
                Assert.That(r.MinY, Is.EqualTo(expectedRects[i].MinY));
                Assert.That(r.MaxX, Is.EqualTo(expectedRects[i].MaxX));
                Assert.That(r.MaxY, Is.EqualTo(expectedRects[i].MaxY));
                totalArea += r.Width * r.Height;

                if (r.MinX < minX) minX = r.MinX;
                if (r.MinY < minY) minY = r.MinY;
                if (r.MaxX > maxX) maxX = r.MaxX;
                if (r.MaxY > maxY) maxY = r.MaxY;

                for (int j = i + 1; j < 9; j++)
                {
                    Assert.That(r.Intersects(WorldData.RegionRect(j)), Is.False);
                }

                RegionData region = WorldData.Shipped.Regions[i];
                Assert.That(region.RegionIndex, Is.EqualTo(i));
                Assert.That(region.GroundResource, Is.EqualTo("ground_region_00" + i.ToString(CultureInfo.InvariantCulture)));
                Assert.That(region.OccluderAtlasResource, Is.EqualTo("occluders_region_00" + i.ToString(CultureInfo.InvariantCulture)));
            }

            Assert.That(minX, Is.EqualTo(-2880f));
            Assert.That(maxX, Is.EqualTo(2880f));
            Assert.That(minY, Is.EqualTo(-1620f));
            Assert.That(maxY, Is.EqualTo(1620f));
            Assert.That(totalArea, Is.EqualTo(5760f * 3240f));
        }

        [Test]
        public void T_CORE_27_WorldDataValidatorPassesShippedAndFlagsEveryRuleViolation()
        {
            // T-CORE-27 (F-01, F-07, EC-5, RC-7)
            Assert.That(WorldDataValidator.Validate(WorldData.Shipped), Is.Empty);

            // Baseline valid derived WorldData (region 0 derived, including SpringPool with occluder inside).
            WorldData validDerived = CreateValidDerivedWorldData();
            Assert.That(WorldDataValidator.Validate(validDerived), Is.Empty);

            // 1. Invalid atlas dimensions.
            AssertSingleViolation(
                CloneWorldWithRegion0(atlasW: 1024, atlasH: 1024),
                "invalid atlas size");

            // 2. Non-4-px cutout alignment.
            OccluderDef badAlignOcc = new OccluderDef(
                "bad_align",
                OcclusionMode.Solid,
                0f,
                0f,
                new AtlasCutout(2, 0, 64, 64, -10f, 0f),
                false,
                default,
                default,
                false,
                default);
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[] { badAlignOcc }),
                "4-px aligned");

            // 3. Overlapping cutouts.
            OccluderDef overlapA = CreateSolidOccluderWithAtlas("a", 0f, 0f, 0, 0, 64, 64, -10f, 0f);
            OccluderDef overlapB = CreateSolidOccluderWithAtlas("b", 50f, 0f, 32, 0, 64, 64, 40f, 0f);
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[] { overlapA, overlapB }),
                "overlap");

            // 4. < 4 px gap between cutouts.
            OccluderDef gapA = CreateSolidOccluderWithAtlas("a", 0f, 0f, 0, 0, 64, 64, -10f, 0f);
            OccluderDef gapB = CreateSolidOccluderWithAtlas("b", 50f, 0f, 64, 0, 64, 64, 40f, 0f);
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[] { gapA, gapB }),
                "4-px gap");

            // 5. Cutout protruding past world edge.
            OccluderDef edgeOcc = CreateSolidOccluderWithAtlas("edge", -950f, 0f, 0, 0, 64, 64, -2881f, 0f);
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[] { edgeOcc }),
                "protrudes outside world bounds");

            // 6. Anchor outside owning region.
            OccluderDef outAnchorOcc = CreateSolidOccluderWithAtlas("out_anchor", 1000f, 0f, 0, 0, 64, 64, 990f, 0f);
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[] { outAnchorOcc }),
                "outside owning region");

            // 7. Canopy width > 320 cu (1028 px = 321.25 cu).
            OccluderDef wideCanopyOcc = new OccluderDef(
                "wide_canopy",
                OcclusionMode.Fade,
                0f,
                0f,
                new AtlasCutout(0, 0, 64, 64, -10f, 0f),
                true,
                new AtlasCutout(68, 0, 1028, 128, -160f, 0f),
                new RectCu(-100f, 10f, 100f, 35f),
                false,
                default);
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[] { wideCanopyOcc }),
                "canopy width exceeds");

            // 8. FadeRect outside canopy WorldRect.
            OccluderDef badFadeRectOcc = new OccluderDef(
                "bad_fade_rect",
                OcclusionMode.Fade,
                0f,
                0f,
                new AtlasCutout(0, 0, 64, 64, -10f, 0f),
                true,
                new AtlasCutout(68, 0, 128, 128, -20f, 0f),
                new RectCu(-25f, 5f, 20f, 35f),
                false,
                default);
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[] { badFadeRectOcc }),
                "FadeRect lies outside CanopyCutout.WorldRect");

            // 9. Solid with HasCanopy.
            OccluderDef solidWithCanopy = new OccluderDef(
                "solid_canopy",
                OcclusionMode.Solid,
                0f,
                0f,
                new AtlasCutout(0, 0, 64, 64, -10f, 0f),
                true,
                new AtlasCutout(68, 0, 64, 64, -10f, 0f),
                default,
                false,
                default);
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[] { solidWithCanopy }),
                "HasCanopy");

            // 10. Occluder inside DeepWater loop.
            var deepLoop = new BarrierLoop(
                "deep",
                BarrierKind.DeepWater,
                new float[] { -50f, -50f, 50f, -50f, 50f, 50f, -50f, 50f });
            OccluderDef waterOcc = CreateSolidOccluderWithAtlas("in_water", 0f, 0f, 0, 0, 64, 64, -10f, 0f);
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[] { waterOcc }, barriers: new[] { deepLoop }),
                "strictly inside DeepWater");

            // 11. Non-empty un-derived region.
            RegionData[] nonDerivedRegions = CloneShippedRegions();
            nonDerivedRegions[3] = new RegionData(
                3,
                false,
                "ground_region_003",
                "occluders_region_003",
                0,
                0,
                Array.Empty<OccluderDef>(),
                new[] { new Capsule(1000f, 0f, 1000f, 0f, 10f) },
                Array.Empty<BarrierLoop>(),
                Array.Empty<MovementProbe>());
            AssertSingleViolation(new WorldData(nonDerivedRegions), "non-derived region 3");

            // 12. Duplicate consecutive vertex (wrap-around) in BarrierLoop.
            var dupVertexLoop = new BarrierLoop(
                "dup_wrap",
                BarrierKind.SteepBluff,
                new float[] { -50f, -50f, 50f, -50f, 50f, 50f, -50f, -50f });
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: Array.Empty<OccluderDef>(), barriers: new[] { dupVertexLoop }),
                "duplicate consecutive vertex");

            // 13. Non-finite float.
            AssertSingleViolation(
                CloneWorldWithRegion0(
                    occluders: Array.Empty<OccluderDef>(),
                    footprints: new[] { new Capsule(float.NaN, 0f, 0f, 0f, 10f) }),
                "non-finite float");

            // 14. Region occluder cap (> 450) and world occluder cap (> 4000).
            var manyCaps = new OccluderDef[451];
            for (int i = 0; i < manyCaps.Length; i++)
            {
                int col = i % 30;
                int row = i / 30;
                manyCaps[i] = CreateSolidOccluderWithAtlas(
                    "occ_" + i.ToString(CultureInfo.InvariantCulture),
                    0f,
                    0f,
                    col * 36,
                    row * 36,
                    32,
                    32,
                    -5f,
                    -5f);
            }

            List<string> capViolations = WorldDataValidator.Validate(CloneWorldWithRegion0(occluders: manyCaps));
            Assert.That(capViolations, Has.Some.Contains("exceeds cap 450"));

            // 15. World cap (> 4000) across 9 derived regions (450 * 9 = 4050).
            var overloadedRegions = new RegionData[9];
            for (int r = 0; r < 9; r++)
            {
                RectCu rect = WorldData.RegionRect(r);
                float cx = (rect.MinX + rect.MaxX) * 0.5f;
                float cy = (rect.MinY + rect.MaxY) * 0.5f;
                var occs = new OccluderDef[450];
                for (int i = 0; i < 450; i++)
                {
                    int col = i % 30;
                    int row = i / 30;
                    occs[i] = CreateSolidOccluderWithAtlas(
                        "occ_" + i.ToString(CultureInfo.InvariantCulture),
                        cx,
                        cy,
                        col * 36,
                        row * 36,
                        32,
                        32,
                        cx - 5f,
                        cy - 5f);
                }

                overloadedRegions[r] = new RegionData(
                    r,
                    true,
                    "ground_region_00" + r.ToString(CultureInfo.InvariantCulture),
                    "occluders_region_00" + r.ToString(CultureInfo.InvariantCulture),
                    2048,
                    2048,
                    occs,
                    Array.Empty<Capsule>(),
                    Array.Empty<BarrierLoop>(),
                    Array.Empty<MovementProbe>());
            }

            List<string> worldCapViolations = WorldDataValidator.Validate(new WorldData(overloadedRegions));
            Assert.That(worldCapViolations, Has.Some.Contains("exceeds cap 4000"));

            // 16. Additional edge cases: null world, wrong region count, duplicate ID, small cutout,
            // FadeRect.MaxY <= AnchorY, bad footprint, SteepBluff loop, bad barrier vertex count/bounds.
            AssertSingleViolation(null, "null");
            AssertSingleViolation(new WorldData(new[] { WorldData.Shipped.Regions[0] }), "exactly 9 regions");
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[]
                {
                    CreateSolidOccluderWithAtlas("dup", 0f, 0f, 0, 0, 64, 64, -10f, 0f),
                    CreateSolidOccluderWithAtlas("dup", 10f, 0f, 68, 0, 64, 64, 0f, 0f),
                }),
                "duplicate occluder Id");
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[] { CreateSolidOccluderWithAtlas("tiny", 0f, 0f, 0, 0, 12, 64, -10f, 0f) }),
                "dimensions must be >= 16");
            AssertSingleViolation(
                CloneWorldWithRegion0(occluders: new[]
                {
                    new OccluderDef(
                        "low_fade",
                        OcclusionMode.Fade,
                        0f,
                        50f,
                        new AtlasCutout(0, 0, 64, 64, -10f, 0f),
                        true,
                        new AtlasCutout(68, 0, 128, 128, -20f, 0f),
                        new RectCu(-10f, 5f, 10f, 40f),
                        false,
                        default),
                }),
                "FadeRect.MaxY must exceed AnchorY");
            AssertSingleViolation(
                CloneWorldWithRegion0(
                    occluders: Array.Empty<OccluderDef>(),
                    footprints: new[] { new Capsule(1100f, 0f, 1100f, 0f, 10f) }),
                "expanded by 32 cu");
            AssertSingleViolation(
                CloneWorldWithRegion0(
                    occluders: new[] { CreateSolidOccluderWithAtlas("in_bluff", 0f, 0f, 0, 0, 64, 64, -10f, 0f) },
                    barriers: new[] { new BarrierLoop("bluff", BarrierKind.SteepBluff, new float[] { -50f, -50f, 50f, -50f, 50f, 50f, -50f, 50f }) }),
                "strictly inside SteepBluff");
            AssertSingleViolation(
                CloneWorldWithRegion0(
                    occluders: Array.Empty<OccluderDef>(),
                    barriers: new[] { new BarrierLoop("too_few", BarrierKind.DeepWater, new float[] { 0f, 0f, 10f, 0f }) }),
                "must be even in [6, 256]");
            AssertSingleViolation(
                CloneWorldWithRegion0(
                    occluders: Array.Empty<OccluderDef>(),
                    barriers: new[] { new BarrierLoop("oob", BarrierKind.DeepWater, new float[] { -3100f, 0f, 0f, 0f, 0f, 50f }) }),
                "outside world mist bounds");
        }

        [Test]
        public void Extra_MultiCellSeamCollisionAndDepthOrderRegionTieBreak()
        {
            // Exercises multi-cell capsule deduplication across the x = -960 / y = -540 cell corner.
            var seamCapsule = new Capsule(-960f, -540f, -960f, -540f, 20f);
            WorldData world = CreateSingleDerivedRegionWorld(
                Array.Empty<OccluderDef>(),
                new[] { seamCapsule },
                Array.Empty<BarrierLoop>());
            var collision = new CollisionWorld(world);

            collision.MoveAndSlide(-995f, -540f, 40f, 0f, WorldScale.FigureRadiusCu, out float outX, out float outY);
            Assert.That(outX, Is.EqualTo(-987f).Within(Tolerance));
            Assert.That(outY, Is.EqualTo(-540f).Within(Tolerance));

            // Exercises DepthOrder tie-break by RegionIndex when AnchorY and AnchorX are equal.
            RegionData[] regions = CloneShippedRegions();
            regions[0] = new RegionData(
                0,
                true,
                "ground_region_000",
                "occluders_region_000",
                2048,
                2048,
                new[] { CreateSolidOccluder("r0_tie", 0f, 0f) },
                Array.Empty<Capsule>(),
                Array.Empty<BarrierLoop>(),
                Array.Empty<MovementProbe>());
            regions[5] = new RegionData(
                5,
                true,
                "ground_region_005",
                "occluders_region_005",
                2048,
                2048,
                new[] { CreateSolidOccluder("r5_tie", 0f, -600f) },
                Array.Empty<Capsule>(),
                Array.Empty<BarrierLoop>(),
                Array.Empty<MovementProbe>());
            var depth = new DepthOrder(new WorldData(regions));
            Assert.That(depth.IndexOf(0, 0), Is.EqualTo(0));
            Assert.That(depth.IndexOf(5, 0), Is.EqualTo(1));

            Assert.Throws<ArgumentOutOfRangeException>(() => WorldData.RegionRect(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => WorldData.RegionRect(9));
        }

        private static void AssertSingleViolation(WorldData data, string expectedSubstring)
        {
            List<string> violations = WorldDataValidator.Validate(data);
            Assert.That(violations.Count, Is.GreaterThanOrEqualTo(1), "Expected violation containing: " + expectedSubstring);
            Assert.That(violations, Has.Some.Contains(expectedSubstring));
        }

        private static WorldData CreateValidDerivedWorldData()
        {
            var springPool = new BarrierLoop(
                "spring_pool",
                BarrierKind.SpringPool,
                new float[] { -80f, -80f, 80f, -80f, 80f, 80f, -80f, 80f });
            var heroPine = new OccluderDef(
                "region000_pine_hero",
                OcclusionMode.Fade,
                -36f,
                -4f,
                new AtlasCutout(0, 0, 128, 128, -56f, -10f),
                true,
                new AtlasCutout(132, 0, 320, 256, -86f, 0f),
                new RectCu(-80f, 4f, 10f, 75f),
                true,
                new Capsule(-36f, -4f, -36f, -4f, 12f));
            var boulder = new Capsule(200f, 100f, 200f, 100f, 20f);
            var probe = new MovementProbe("clearing_walk", 100f, 100f, 150f, 100f, true);

            RegionData[] regions = CloneShippedRegions();
            regions[0] = new RegionData(
                0,
                true,
                "ground_region_000",
                "occluders_region_000",
                2048,
                2048,
                new[] { heroPine },
                new[] { boulder },
                new[] { springPool },
                new[] { probe });
            return new WorldData(regions);
        }

        private static WorldData CloneWorldWithRegion0(
            int atlasW = 2048,
            int atlasH = 2048,
            OccluderDef[] occluders = null,
            Capsule[] footprints = null,
            BarrierLoop[] barriers = null,
            MovementProbe[] probes = null)
        {
            RegionData[] regions = CloneShippedRegions();
            regions[0] = new RegionData(
                0,
                true,
                "ground_region_000",
                "occluders_region_000",
                atlasW,
                atlasH,
                occluders ?? new[] { CreateSolidOccluderWithAtlas("valid", 0f, 0f, 0, 0, 64, 64, -10f, -5f) },
                footprints ?? Array.Empty<Capsule>(),
                barriers ?? Array.Empty<BarrierLoop>(),
                probes ?? Array.Empty<MovementProbe>());
            return new WorldData(regions);
        }

        private static RegionData[] CloneShippedRegions()
        {
            var copy = new RegionData[WorldData.RegionCount];
            for (int i = 0; i < WorldData.RegionCount; i++)
            {
                string suffix = "00" + i.ToString(CultureInfo.InvariantCulture);
                copy[i] = new RegionData(
                    i,
                    false,
                    "ground_region_" + suffix,
                    "occluders_region_" + suffix,
                    0,
                    0,
                    Array.Empty<OccluderDef>(),
                    Array.Empty<Capsule>(),
                    Array.Empty<BarrierLoop>(),
                    Array.Empty<MovementProbe>());
            }

            return copy;
        }

        private static WorldData CreateSingleDerivedRegionWorld(
            OccluderDef[] occluders,
            Capsule[] footprints,
            BarrierLoop[] barriers)
        {
            RegionData[] regions = CloneShippedRegions();
            regions[0] = new RegionData(
                0,
                true,
                "ground_region_000",
                "occluders_region_000",
                2048,
                2048,
                occluders,
                footprints,
                barriers,
                Array.Empty<MovementProbe>());
            return new WorldData(regions);
        }

        private static OccluderDef CreateSolidOccluder(string id, float anchorX, float anchorY)
        {
            return CreateSolidOccluderWithAtlas(id, anchorX, anchorY, 0, 0, 32, 32, anchorX - 5f, anchorY);
        }

        private static OccluderDef CreateSolidOccluderWithAtlas(
            string id,
            float anchorX,
            float anchorY,
            int atlasX,
            int atlasY,
            int widthPx,
            int heightPx,
            float worldMinX,
            float worldMinY)
        {
            return new OccluderDef(
                id,
                OcclusionMode.Solid,
                anchorX,
                anchorY,
                new AtlasCutout(atlasX, atlasY, widthPx, heightPx, worldMinX, worldMinY),
                false,
                default,
                default,
                false,
                default);
        }

        private static OccluderDef CreateFadeOccluder(string id, float anchorX, float anchorY, RectCu fadeRect)
        {
            return new OccluderDef(
                id,
                OcclusionMode.Fade,
                anchorX,
                anchorY,
                new AtlasCutout(0, 0, 32, 32, anchorX - 5f, anchorY),
                true,
                new AtlasCutout(36, 0, 320, 320, fadeRect.MinX - 5f, fadeRect.MinY - 5f),
                fadeRect,
                false,
                default);
        }

        private static float[] RunMoveSequence(
            CollisionWorld collision,
            List<Capsule> allEdges,
            float x,
            float y,
            float radius,
            float[] deltas,
            bool verifyInvariants)
        {
            var trace = new float[deltas.Length];
            for (int i = 0; i < deltas.Length; i += 2)
            {
                collision.MoveAndSlide(x, y, deltas[i], deltas[i + 1], radius, out x, out y);
                trace[i] = x;
                trace[i + 1] = y;

                if (verifyInvariants)
                {
                    Assert.That(float.IsFinite(x), Is.True);
                    Assert.That(float.IsFinite(y), Is.True);
                    Assert.That(x, Is.InRange(-2880f + radius, 2880f - radius));
                    Assert.That(y, Is.InRange(-1620f + radius, 1620f - radius));
                    Assert.That(collision.IsInsideLoop(x, y), Is.False);

                    for (int c = 0; c < allEdges.Count; c++)
                    {
                        Capsule cap = allEdges[c];
                        float dist = DistanceToSegment(x, y, cap.Ax, cap.Ay, cap.Bx, cap.By);
                        Assert.That(dist, Is.GreaterThanOrEqualTo(radius + cap.Radius - 0.01f - 1e-4f));
                    }
                }
            }

            return trace;
        }

        private static float Distance(float ax, float ay, float bx, float by)
        {
            float dx = ax - bx;
            float dy = ay - by;
            return MathF.Sqrt((dx * dx) + (dy * dy));
        }

        private static float DistanceToSegment(float px, float py, float ax, float ay, float bx, float by)
        {
            float abx = bx - ax;
            float aby = by - ay;
            float lenSq = (abx * abx) + (aby * aby);
            float t = lenSq > 0f ? Math.Clamp((((px - ax) * abx) + ((py - ay) * aby)) / lenSq, 0f, 1f) : 0f;
            return Distance(px, py, ax + (t * abx), ay + (t * aby));
        }

        private static float RandomRange(Random rng, float min, float max)
        {
            return min + ((float)rng.NextDouble() * (max - min));
        }
    }
}
