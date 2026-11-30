using System;
using System.Collections.Generic;
using Murim.Core.World;
using NUnit.Framework;

namespace Murim.Core.Tests
{
    public partial class LayoutTests
    {
        private const float ProbeWalkSpeedCuPerSec = 80f;
        private const float ProbeDeltaSeconds = 0.05f;
        private const float ProbeStepCu = ProbeWalkSpeedCuPerSec * ProbeDeltaSeconds;
        private const float ProbeArrivalToleranceCu = 10f;
        private const int MaxPassProbeSteps = 4000;

        [Test]
        public void T_CORE_28_M1RegionsPassValidationAnchorsAndMovementProbes()
        {
            // T-CORE-28 (F-03, F-06, EC-3, RC-2, RC-3, RC-4)
            WorldData world = WorldData.Shipped;
            List<string> violations = WorldDataValidator.Validate(world);
            Assert.That(violations, Is.Empty, string.Join("\n", violations));

            RegionData r0 = world.Regions[0];
            RegionData r5 = world.Regions[5];
            Assert.That(r0.Derived, Is.True);
            Assert.That(r5.Derived, Is.True);

            var collision = new CollisionWorld(world);

            // 1. Hero pine ("region000_pine_hero", Fade) within 64 cu of (-36, -4).
            Assert.That(TryFindOccluder(r0, "region000_pine_hero", out OccluderDef heroPine), Is.True);
            Assert.That(heroPine.Mode, Is.EqualTo(OcclusionMode.Fade));
            Assert.That(Distance(heroPine.AnchorX, heroPine.AnchorY, -36f, -4f), Is.LessThanOrEqualTo(64f));

            // 2. Central spring pool (BarrierKind.SpringPool, "region000_spring_pool") enclosing (-40, -12) and hero pine anchor.
            Assert.That(TryFindBarrier(r0, "region000_spring_pool", out BarrierLoop springPool), Is.True);
            Assert.That(springPool.Kind, Is.EqualTo(BarrierKind.SpringPool));
            Assert.That(PolygonContainsPoint(springPool.Xy, -40f, -12f), Is.True);
            Assert.That(PolygonContainsPoint(springPool.Xy, heroPine.AnchorX, heroPine.AnchorY), Is.True);

            // 3. Waterfall gorge (REGION_000): blocking SteepBluff / DeepWater barrier(s) within 64 cu of (345, 60).
            bool hasWaterfallGorge = false;
            for (int i = 0; i < r0.Barriers.Length; i++)
            {
                BarrierLoop b = r0.Barriers[i];
                if (b.Kind != BarrierKind.SteepBluff && b.Kind != BarrierKind.DeepWater)
                {
                    continue;
                }

                if (PolygonContainsPoint(b.Xy, 345f, 60f) || MinDistanceToPolygon(b.Xy, 345f, 60f) <= 64f)
                {
                    hasWaterfallGorge = true;
                    break;
                }
            }

            Assert.That(hasWaterfallGorge, Is.True);

            // 4. Western river bend (REGION_000): DeepWater loop encloses a point within 64 cu of (-600, -240).
            bool hasWestBend = false;
            for (int i = 0; i < r0.Barriers.Length; i++)
            {
                BarrierLoop b = r0.Barriers[i];
                if (b.Kind == BarrierKind.DeepWater && LoopEnclosesPointNear(b.Xy, -600f, -240f, 64f))
                {
                    hasWestBend = true;
                    break;
                }
            }

            Assert.That(hasWestBend, Is.True);

            // 5. Rear bamboo grove (REGION_000): at least 4 Fade occluders with anchors inside [24, 960] x [144, 540].
            var rearBambooBox = new RectCu(24f, 144f, 960f, 540f);
            int rearBambooCount = 0;
            for (int i = 0; i < r0.Occluders.Length; i++)
            {
                OccluderDef occ = r0.Occluders[i];
                if (occ.Mode == OcclusionMode.Fade && rearBambooBox.Contains(occ.AnchorX, occ.AnchorY))
                {
                    rearBambooCount++;
                }
            }

            Assert.That(rearBambooCount, Is.GreaterThanOrEqualTo(4));

            // 6. Ford F1 (REGION_005 western crossing) & Ford F2 (REGION_000 lower river crossing).
            AssertFordPair(r5, "ford_f1_pass", "ford_f1_deep", -730f, -1190f);
            AssertFordPair(r0, "ford_f2_pass", "ford_f2_deep", -90f, -180f);

            // Per-region passable + blocked probes and walking checks.
            AssertRegionProbesAndSpawn(collision, r0, 0f, 0f);
            AssertRegionProbesAndSpawn(collision, r5, 0f, -1080f);
        }

        private static void AssertFordPair(
            RegionData region,
            string passLabel,
            string deepLabel,
            float anchorX,
            float anchorY)
        {
            Assert.That(TryFindProbe(region, passLabel, out MovementProbe passProbe), Is.True, "Missing " + passLabel);
            Assert.That(TryFindProbe(region, deepLabel, out MovementProbe deepProbe), Is.True, "Missing " + deepLabel);
            Assert.That(passProbe.ExpectPass, Is.True);
            Assert.That(deepProbe.ExpectPass, Is.False);

            float span = Distance(passProbe.Ax, passProbe.Ay, passProbe.Bx, passProbe.By);
            Assert.That(span, Is.InRange(120f, 220f));
            Assert.That(DistanceToSegment(anchorX, anchorY, passProbe.Ax, passProbe.Ay, passProbe.Bx, passProbe.By), Is.LessThanOrEqualTo(96f));

            float passMidX = (passProbe.Ax + passProbe.Bx) * 0.5f;
            float passMidY = (passProbe.Ay + passProbe.By) * 0.5f;
            float deepMidX = (deepProbe.Ax + deepProbe.Bx) * 0.5f;
            float deepMidY = (deepProbe.Ay + deepProbe.By) * 0.5f;
            Assert.That(Distance(deepMidX, deepMidY, anchorX, anchorY), Is.LessThanOrEqualTo(200f));
            Assert.That(Distance(deepMidX, deepMidY, passMidX, passMidY), Is.LessThanOrEqualTo(200f));
        }

        private static void AssertRegionProbesAndSpawn(
            CollisionWorld collision,
            RegionData region,
            float centerX,
            float centerY,
            int minProbesPerKind = 2)
        {
            const float radius = WorldScale.FigureRadiusCu;

            Assert.That(
                collision.FindFreePoint(centerX, centerY, radius, out float spawnX, out float spawnY),
                Is.True,
                $"REGION_00{region.RegionIndex} must have a free point near center.");
            Assert.That(spawnX, Is.InRange(-2880f + radius, 2880f - radius));
            Assert.That(spawnY, Is.InRange(-1620f + radius, 1620f - radius));

            int passCount = 0;
            int blockedCount = 0;

            for (int i = 0; i < region.Probes.Length; i++)
            {
                MovementProbe probe = region.Probes[i];
                if (probe.ExpectPass)
                {
                    passCount++;
                }
                else
                {
                    blockedCount++;
                }

                VerifyProbe(collision, in probe, region.RegionIndex);
            }

            Assert.That(passCount, Is.GreaterThanOrEqualTo(minProbesPerKind));
            Assert.That(blockedCount, Is.GreaterThanOrEqualTo(minProbesPerKind));
        }

        private static void VerifyProbe(CollisionWorld collision, in MovementProbe probe, int regionIndex)
        {
            const float radius = WorldScale.FigureRadiusCu;
            Assert.That(
                collision.FindFreePoint(probe.Ax, probe.Ay, radius, out float x, out float y),
                Is.True,
                $"REGION_00{regionIndex} probe '{probe.Label}' start ({probe.Ax}, {probe.Ay}) has no free point");

            if (probe.ExpectPass)
            {
                bool arrived = false;
                for (int step = 0; step < MaxPassProbeSteps; step++)
                {
                    float distToGoal = Distance(x, y, probe.Bx, probe.By);
                    if (distToGoal <= ProbeArrivalToleranceCu)
                    {
                        arrived = true;
                        break;
                    }

                    float stepLen = distToGoal < ProbeStepCu ? distToGoal : ProbeStepCu;
                    float dx = (probe.Bx - x) / distToGoal * stepLen;
                    float dy = (probe.By - y) / distToGoal * stepLen;
                    collision.MoveAndSlide(x, y, dx, dy, radius, out x, out y);

                    if (Distance(x, y, probe.Bx, probe.By) <= ProbeArrivalToleranceCu)
                    {
                        arrived = true;
                        break;
                    }
                }

                Assert.That(arrived, Is.True, $"REGION_00{regionIndex} pass probe '{probe.Label}' did not reach ({probe.Bx}, {probe.By}); stopped at ({x}, {y})");
            }
            else
            {
                float totalDist = Distance(probe.Ax, probe.Ay, probe.Bx, probe.By);
                Assert.That(totalDist, Is.GreaterThan(0.01f), $"REGION_00{regionIndex} blocked probe '{probe.Label}' has zero span");

                float dirX = (probe.Bx - probe.Ax) / totalDist;
                float dirY = (probe.By - probe.Ay) / totalDist;
                int steps = (int)MathF.Ceiling(1.5f * totalDist / ProbeStepCu);

                for (int step = 0; step < steps; step++)
                {
                    collision.MoveAndSlide(x, y, dirX * ProbeStepCu, dirY * ProbeStepCu, radius, out x, out y);
                    float distToB = Distance(x, y, probe.Bx, probe.By);
                    Assert.That(
                        distToB,
                        Is.GreaterThanOrEqualTo(ProbeArrivalToleranceCu),
                        $"REGION_00{regionIndex} blocked probe '{probe.Label}' came within {distToB} cu of blocked target");
                }
            }
        }

        private static bool TryFindOccluder(RegionData region, string id, out OccluderDef found)
        {
            for (int i = 0; i < region.Occluders.Length; i++)
            {
                if (region.Occluders[i].Id == id)
                {
                    found = region.Occluders[i];
                    return true;
                }
            }

            found = default;
            return false;
        }

        private static bool TryFindBarrier(RegionData region, string label, out BarrierLoop found)
        {
            for (int i = 0; i < region.Barriers.Length; i++)
            {
                if (region.Barriers[i].Label == label)
                {
                    found = region.Barriers[i];
                    return true;
                }
            }

            found = null;
            return false;
        }

        private static bool TryFindProbe(RegionData region, string label, out MovementProbe found)
        {
            for (int i = 0; i < region.Probes.Length; i++)
            {
                if (region.Probes[i].Label == label)
                {
                    found = region.Probes[i];
                    return true;
                }
            }

            found = default;
            return false;
        }

        private static bool LoopEnclosesPointNear(float[] xy, float cx, float cy, float maxRadius)
        {
            if (PolygonContainsPoint(xy, cx, cy))
            {
                return true;
            }

            float rSq = maxRadius * maxRadius;
            for (float dy = -maxRadius; dy <= maxRadius; dy += 8f)
            {
                for (float dx = -maxRadius; dx <= maxRadius; dx += 8f)
                {
                    if ((dx * dx) + (dy * dy) <= rSq && PolygonContainsPoint(xy, cx + dx, cy + dy))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool PolygonContainsPoint(float[] xy, float x, float y)
        {
            bool inside = false;
            int count = xy.Length / 2;
            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                float xi = xy[2 * i];
                float yi = xy[(2 * i) + 1];
                float xj = xy[2 * j];
                float yj = xy[(2 * j) + 1];

                if ((yi > y) != (yj > y))
                {
                    float intersectX = (((xj - xi) * (y - yi)) / (yj - yi)) + xi;
                    if (x < intersectX)
                    {
                        inside = !inside;
                    }
                }
            }

            return inside;
        }

        private static float MinDistanceToPolygon(float[] xy, float px, float py)
        {
            float best = float.MaxValue;
            int count = xy.Length / 2;
            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                float d = DistanceToSegment(px, py, xy[2 * j], xy[(2 * j) + 1], xy[2 * i], xy[(2 * i) + 1]);
                if (d < best)
                {
                    best = d;
                }
            }

            return best;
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
    }
}
