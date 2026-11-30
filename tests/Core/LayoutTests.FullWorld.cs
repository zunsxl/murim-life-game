using System;
using System.Collections.Generic;
using Murim.Core.World;
using NUnit.Framework;

namespace Murim.Core.Tests
{
    public partial class LayoutTests
    {
        private const float FullWorldStepCu = 4f;
        private const float FullWorldProbeArrivalRadiusCu = 10f;
        private const int FullWorldMaxPassSteps = 4000;

        [Test]
        public void T_CORE_29_AllNineRegionsAreDerivedAndAllFordsAndProbesWalkCleanly()
        {
            // T-CORE-29 (F-03, F-06, F-07, EC-3, EC-5, RC-3, RC-7)
            WorldData world = WorldData.Shipped;
            List<string> violations = WorldDataValidator.Validate(world);
            Assert.That(violations, Is.Empty, "WorldDataValidator violations: " + string.Join("; ", violations));

            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                RegionData region = world.Regions[r];
                Assert.That(region.Derived, Is.True, $"REGION_00{r} must be Derived.");

                int fadeCount = 0;
                int solidCount = 0;
                for (int i = 0; i < region.Occluders.Length; i++)
                {
                    if (region.Occluders[i].Mode == OcclusionMode.Fade)
                    {
                        fadeCount++;
                    }
                    else if (region.Occluders[i].Mode == OcclusionMode.Solid)
                    {
                        solidCount++;
                    }
                }

                Assert.That(fadeCount, Is.GreaterThanOrEqualTo(1), $"REGION_00{r} must have >= 1 Fade occluder.");
                Assert.That(solidCount, Is.GreaterThanOrEqualTo(1), $"REGION_00{r} must have >= 1 Solid occluder.");

                int passCount = 0;
                int blockCount = 0;
                for (int p = 0; p < region.Probes.Length; p++)
                {
                    if (region.Probes[p].ExpectPass)
                    {
                        passCount++;
                    }
                    else
                    {
                        blockCount++;
                    }
                }

                Assert.That(passCount, Is.GreaterThanOrEqualTo(1), $"REGION_00{r} must have >= 1 ExpectPass probe.");
                Assert.That(blockCount, Is.GreaterThanOrEqualTo(1), $"REGION_00{r} must have >= 1 blocked probe.");
            }

            FullWorldAssertFordPair(world.Regions[5], "ford_f1_pass", "ford_f1_deep", -730f, -1190f);
            FullWorldAssertFordPair(world.Regions[0], "ford_f2_pass", "ford_f2_deep", -90f, -180f);
            FullWorldAssertFordPair(world.Regions[7], "ford_f3_pass", "ford_f3_deep", -1380f, -375f);
            FullWorldAssertFordPair(world.Regions[6], "ford_f4_pass", "ford_f4_deep", -1890f, -840f);
            FullWorldAssertFordPair(world.Regions[1], "ford_f5_pass", "ford_f5_deep", 570f, 870f);

            var collision = new CollisionWorld(world);
            const float radius = WorldScale.FigureRadiusCu;

            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                RectCu rect = WorldData.RegionRect(r);
                float centerX = (rect.MinX + rect.MaxX) * 0.5f;
                float centerY = (rect.MinY + rect.MaxY) * 0.5f;
                bool foundCenter = collision.FindFreePoint(centerX, centerY, radius, out float freeX, out float freeY);
                Assert.That(foundCenter, Is.True, $"REGION_00{r} must have a free point near center.");
                Assert.That(freeX, Is.InRange(-2880f + radius, 2880f - radius));
                Assert.That(freeY, Is.InRange(-1620f + radius, 1620f - radius));

                RegionData region = world.Regions[r];
                for (int p = 0; p < region.Probes.Length; p++)
                {
                    FullWorldVerifyProbe(collision, region.Probes[p], radius, r);
                }
            }
        }

        private static void FullWorldAssertFordPair(
            RegionData region,
            string passLabel,
            string deepLabel,
            float targetX,
            float targetY)
        {
            Assert.That(FullWorldTryFindProbe(region, passLabel, out MovementProbe passProbe), Is.True, $"Missing probe '{passLabel}' in REGION_00{region.RegionIndex}.");
            Assert.That(FullWorldTryFindProbe(region, deepLabel, out MovementProbe deepProbe), Is.True, $"Missing probe '{deepLabel}' in REGION_00{region.RegionIndex}.");
            Assert.That(passProbe.ExpectPass, Is.True, $"'{passLabel}' must have ExpectPass = true.");
            Assert.That(deepProbe.ExpectPass, Is.False, $"'{deepLabel}' must have ExpectPass = false.");

            float span = FullWorldDistance(passProbe.Ax, passProbe.Ay, passProbe.Bx, passProbe.By);
            Assert.That(span, Is.InRange(120f, 220f), $"'{passLabel}' span must be 120-220 cu (was {span}).");

            float distToSite = FullWorldDistanceToSegment(targetX, targetY, passProbe.Ax, passProbe.Ay, passProbe.Bx, passProbe.By);
            Assert.That(distToSite, Is.LessThanOrEqualTo(96f), $"'{passLabel}' must cross within 96 cu of ({targetX}, {targetY}) (was {distToSite}).");

            float passMidX = (passProbe.Ax + passProbe.Bx) * 0.5f;
            float passMidY = (passProbe.Ay + passProbe.By) * 0.5f;
            float deepMidX = (deepProbe.Ax + deepProbe.Bx) * 0.5f;
            float deepMidY = (deepProbe.Ay + deepProbe.By) * 0.5f;
            float pairDist = FullWorldDistance(passMidX, passMidY, deepMidX, deepMidY);
            Assert.That(pairDist, Is.LessThanOrEqualTo(200f), $"'{deepLabel}' midpoint must be within 200 cu of '{passLabel}' midpoint (was {pairDist}).");
        }

        private static bool FullWorldTryFindProbe(RegionData region, string label, out MovementProbe found)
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

        private static void FullWorldVerifyProbe(CollisionWorld collision, in MovementProbe probe, float radius, int regionIndex)
        {
            bool spawned = collision.FindFreePoint(probe.Ax, probe.Ay, radius, out float px, out float py);
            Assert.That(spawned, Is.True, $"REGION_00{regionIndex} probe '{probe.Label}' start ({probe.Ax}, {probe.Ay}) could not find free spawn point.");

            if (probe.ExpectPass)
            {
                for (int step = 0; step < FullWorldMaxPassSteps; step++)
                {
                    float remaining = FullWorldDistance(px, py, probe.Bx, probe.By);
                    if (remaining <= FullWorldProbeArrivalRadiusCu)
                    {
                        break;
                    }

                    float move = remaining < FullWorldStepCu ? remaining : FullWorldStepCu;
                    float dx = ((probe.Bx - px) / remaining) * move;
                    float dy = ((probe.By - py) / remaining) * move;
                    collision.MoveAndSlide(px, py, dx, dy, radius, out px, out py);
                }

                float finalDist = FullWorldDistance(px, py, probe.Bx, probe.By);
                Assert.That(
                    finalDist,
                    Is.LessThanOrEqualTo(FullWorldProbeArrivalRadiusCu),
                    $"REGION_00{regionIndex} ExpectPass probe '{probe.Label}' stalled at ({px}, {py}), {finalDist} cu from ({probe.Bx}, {probe.By}).");
            }
            else
            {
                float span = FullWorldDistance(probe.Ax, probe.Ay, probe.Bx, probe.By);
                Assert.That(span, Is.GreaterThan(0.001f), $"REGION_00{regionIndex} blocked probe '{probe.Label}' must have non-zero span.");
                float dirX = (probe.Bx - probe.Ax) / span;
                float dirY = (probe.By - probe.Ay) / span;
                int steps = (int)MathF.Ceiling((1.5f * span) / FullWorldStepCu);

                for (int step = 0; step < steps; step++)
                {
                    collision.MoveAndSlide(px, py, dirX * FullWorldStepCu, dirY * FullWorldStepCu, radius, out px, out py);
                    float distToTarget = FullWorldDistance(px, py, probe.Bx, probe.By);
                    Assert.That(
                        distToTarget,
                        Is.GreaterThanOrEqualTo(FullWorldProbeArrivalRadiusCu),
                        $"REGION_00{regionIndex} blocked probe '{probe.Label}' reached ({px}, {py}) within {distToTarget} cu of ({probe.Bx}, {probe.By}) on step {step}.");
                }
            }
        }

        private static float FullWorldDistance(float ax, float ay, float bx, float by)
        {
            float dx = ax - bx;
            float dy = ay - by;
            return MathF.Sqrt((dx * dx) + (dy * dy));
        }

        private static float FullWorldDistanceToSegment(float px, float py, float ax, float ay, float bx, float by)
        {
            float abx = bx - ax;
            float aby = by - ay;
            float lenSq = (abx * abx) + (aby * aby);
            float t = lenSq > 0f ? Math.Clamp((((px - ax) * abx) + ((py - ay) * aby)) / lenSq, 0f, 1f) : 0f;
            return FullWorldDistance(px, py, ax + (t * abx), ay + (t * aby));
        }
    }
}
