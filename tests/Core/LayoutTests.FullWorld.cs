using System;
using System.Collections.Generic;
using Murim.Core.World;
using NUnit.Framework;

namespace Murim.Core.Tests
{
    public partial class LayoutTests
    {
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

            AssertFordPair(world.Regions[5], "ford_f1_pass", "ford_f1_deep", -730f, -1190f);
            AssertFordPair(world.Regions[0], "ford_f2_pass", "ford_f2_deep", -90f, -180f);
            AssertFordPair(world.Regions[7], "ford_f3_pass", "ford_f3_deep", -1380f, -375f);
            AssertFordPair(world.Regions[6], "ford_f4_pass", "ford_f4_deep", -1890f, -840f);
            AssertFordPair(world.Regions[1], "ford_f5_pass", "ford_f5_deep", 570f, 870f);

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
                    VerifyProbe(collision, in region.Probes[p], r);
                }
            }
        }
    }
}
