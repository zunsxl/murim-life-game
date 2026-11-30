using System.Collections.Generic;
using System.Globalization;

namespace Murim.Core.World
{
    /// <summary>
    /// Validates <see cref="WorldData"/> against all structural, packing, numeric, and geometric invariants.
    /// </summary>
    public static class WorldDataValidator
    {
        private const int MaxRegionOccluders = 450;
        private const int MaxRegionFootprints = 250;
        private const int MaxRegionBarriers = 64;
        private const int MaxRegionProbes = 24;
        private const int MaxWorldOccluders = 4000;
        private const int MinBarrierVertices = 3;
        private const int MaxBarrierVertices = 128;
        private const float MaxBarrierWorldHalfWidthCu = 3040f;
        private const float MaxBarrierWorldHalfHeightCu = 1780f;
        private const float WorldRectToleranceCu = 0.001f;
        private const int MinCutoutSizePx = 16;
        private const int CutoutGridAlignmentPx = 4;
        private const int MinCutoutGapPx = 4;
        private const float MaxCanopyWidthCu = 320f;
        private const float OccluderFootprintMarginCu = 8f;
        private const float StandaloneFootprintMarginCu = 32f;

        /// <summary>
        /// Validates <paramref name="data"/> and returns a list of violation descriptions (empty when valid).
        /// </summary>
        public static List<string> Validate(WorldData data)
        {
            var violations = new List<string>();
            if (data == null || data.Regions == null)
            {
                violations.Add("world data or Regions array is null");
                return violations;
            }

            if (data.Regions.Length != WorldData.RegionCount)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "world must contain exactly {0} regions (found {1})",
                    WorldData.RegionCount,
                    data.Regions.Length));
            }

            var blockingLoops = CollectDerivedBlockingLoops(data.Regions);
            int totalOccluders = 0;

            for (int i = 0; i < data.Regions.Length; i++)
            {
                RegionData region = data.Regions[i];
                if (region == null)
                {
                    violations.Add(string.Format(CultureInfo.InvariantCulture, "region {0} is null", i));
                    continue;
                }

                ValidateRegionMetadata(region, i, violations);
                totalOccluders += ValidateRegionCapsAndHygiene(region, i, violations);

                if (region.Derived)
                {
                    ValidateDerivedRegion(region, i, blockingLoops, violations);
                }
                else
                {
                    ValidateNonDerivedRegion(region, i, violations);
                }
            }

            if (totalOccluders > MaxWorldOccluders)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "world occluder count {0} exceeds cap {1}",
                    totalOccluders,
                    MaxWorldOccluders));
            }

            return violations;
        }

        private static List<BarrierLoop> CollectDerivedBlockingLoops(RegionData[] regions)
        {
            var loops = new List<BarrierLoop>();
            for (int r = 0; r < regions.Length; r++)
            {
                RegionData region = regions[r];
                if (region == null || !region.Derived || region.Barriers == null)
                {
                    continue;
                }

                for (int b = 0; b < region.Barriers.Length; b++)
                {
                    BarrierLoop loop = region.Barriers[b];
                    if (loop == null || loop.Xy == null || loop.Xy.Length < 6 || (loop.Xy.Length % 2) != 0)
                    {
                        continue;
                    }

                    if (loop.Kind == BarrierKind.DeepWater || loop.Kind == BarrierKind.SteepBluff)
                    {
                        loops.Add(loop);
                    }
                }
            }

            return loops;
        }

        private static void ValidateRegionMetadata(RegionData region, int slotIndex, List<string> violations)
        {
            if (region.RegionIndex != slotIndex)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region slot {0} has mismatched RegionIndex {1}",
                    slotIndex,
                    region.RegionIndex));
            }

            if (slotIndex >= 0 && slotIndex < WorldData.RegionCount)
            {
                string suffix = slotIndex.ToString(CultureInfo.InvariantCulture);
                string expectedGround = "ground_region_00" + suffix;
                string expectedAtlas = "occluders_region_00" + suffix;

                if (region.GroundResource != expectedGround)
                {
                    violations.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "region {0} GroundResource must be {1}",
                        slotIndex,
                        expectedGround));
                }

                if (region.OccluderAtlasResource != expectedAtlas)
                {
                    violations.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "region {0} OccluderAtlasResource must be {1}",
                        slotIndex,
                        expectedAtlas));
                }
            }
        }

        private static int ValidateRegionCapsAndHygiene(RegionData region, int slotIndex, List<string> violations)
        {
            int occluderCount = 0;

            if (region.Occluders == null)
            {
                violations.Add(string.Format(CultureInfo.InvariantCulture, "region {0} Occluders is null", slotIndex));
            }
            else
            {
                occluderCount = region.Occluders.Length;
                if (occluderCount > MaxRegionOccluders)
                {
                    violations.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "region {0} occluder count {1} exceeds cap {2}",
                        slotIndex,
                        occluderCount,
                        MaxRegionOccluders));
                }

                for (int j = 0; j < occluderCount; j++)
                {
                    ValidateOccluderFinite(region.Occluders[j], slotIndex, j, violations);
                }
            }

            if (region.Footprints == null)
            {
                violations.Add(string.Format(CultureInfo.InvariantCulture, "region {0} Footprints is null", slotIndex));
            }
            else
            {
                if (region.Footprints.Length > MaxRegionFootprints)
                {
                    violations.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "region {0} footprint count {1} exceeds cap {2}",
                        slotIndex,
                        region.Footprints.Length,
                        MaxRegionFootprints));
                }

                for (int k = 0; k < region.Footprints.Length; k++)
                {
                    if (!IsCapsuleFinite(region.Footprints[k]))
                    {
                        violations.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "region {0} footprint[{1}] contains non-finite float",
                            slotIndex,
                            k));
                    }
                }
            }

            if (region.Barriers == null)
            {
                violations.Add(string.Format(CultureInfo.InvariantCulture, "region {0} Barriers is null", slotIndex));
            }
            else
            {
                if (region.Barriers.Length > MaxRegionBarriers)
                {
                    violations.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "region {0} barrier count {1} exceeds cap {2}",
                        slotIndex,
                        region.Barriers.Length,
                        MaxRegionBarriers));
                }

                for (int b = 0; b < region.Barriers.Length; b++)
                {
                    ValidateBarrierLoop(region.Barriers[b], slotIndex, b, violations);
                }
            }

            if (region.Probes == null)
            {
                violations.Add(string.Format(CultureInfo.InvariantCulture, "region {0} Probes is null", slotIndex));
            }
            else
            {
                if (region.Probes.Length > MaxRegionProbes)
                {
                    violations.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "region {0} probe count {1} exceeds cap {2}",
                        slotIndex,
                        region.Probes.Length,
                        MaxRegionProbes));
                }

                for (int p = 0; p < region.Probes.Length; p++)
                {
                    MovementProbe probe = region.Probes[p];
                    if (!IsFinite(probe.Ax) || !IsFinite(probe.Ay) || !IsFinite(probe.Bx) || !IsFinite(probe.By))
                    {
                        violations.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "region {0} probe[{1}] contains non-finite float",
                            slotIndex,
                            p));
                    }
                }
            }

            return occluderCount;
        }

        private static void ValidateOccluderFinite(in OccluderDef occ, int regionIndex, int occIndex, List<string> violations)
        {
            if (!IsFinite(occ.AnchorX)
                || !IsFinite(occ.AnchorY)
                || !IsFinite(occ.BaseCutout.WorldMinX)
                || !IsFinite(occ.BaseCutout.WorldMinY)
                || !IsFinite(occ.CanopyCutout.WorldMinX)
                || !IsFinite(occ.CanopyCutout.WorldMinY)
                || !IsFinite(occ.FadeRect.MinX)
                || !IsFinite(occ.FadeRect.MinY)
                || !IsFinite(occ.FadeRect.MaxX)
                || !IsFinite(occ.FadeRect.MaxY)
                || !IsCapsuleFinite(occ.Footprint))
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] contains non-finite float",
                    regionIndex,
                    occIndex));
            }
        }

        private static void ValidateBarrierLoop(BarrierLoop loop, int regionIndex, int barrierIndex, List<string> violations)
        {
            if (loop == null)
            {
                violations.Add(string.Format(CultureInfo.InvariantCulture, "region {0} barrier[{1}] is null", regionIndex, barrierIndex));
                return;
            }

            if (loop.Kind < BarrierKind.DeepWater || loop.Kind > BarrierKind.SolidCluster)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} barrier[{1}] has invalid BarrierKind",
                    regionIndex,
                    barrierIndex));
            }

            if (loop.Xy == null)
            {
                violations.Add(string.Format(CultureInfo.InvariantCulture, "region {0} barrier[{1}] Xy is null", regionIndex, barrierIndex));
                return;
            }

            int len = loop.Xy.Length;
            if ((len % 2) != 0 || len < MinBarrierVertices * 2 || len > MaxBarrierVertices * 2)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} barrier[{1}] Xy length {2} must be even in [6, 256]",
                    regionIndex,
                    barrierIndex,
                    len));
                return;
            }

            int vertexCount = len / 2;
            bool allFinite = true;
            for (int k = 0; k < vertexCount; k++)
            {
                float vx = loop.Xy[2 * k];
                float vy = loop.Xy[(2 * k) + 1];
                if (!IsFinite(vx) || !IsFinite(vy))
                {
                    violations.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "region {0} barrier[{1}] vertex[{2}] is non-finite",
                        regionIndex,
                        barrierIndex,
                        k));
                    allFinite = false;
                    continue;
                }

                if (vx < -MaxBarrierWorldHalfWidthCu
                    || vx > MaxBarrierWorldHalfWidthCu
                    || vy < -MaxBarrierWorldHalfHeightCu
                    || vy > MaxBarrierWorldHalfHeightCu)
                {
                    violations.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "region {0} barrier[{1}] vertex[{2}] outside world mist bounds",
                        regionIndex,
                        barrierIndex,
                        k));
                }
            }

            if (!allFinite)
            {
                return;
            }

            for (int k = 0; k < vertexCount; k++)
            {
                int next = (k + 1) % vertexCount;
                if (loop.Xy[2 * k] == loop.Xy[2 * next] && loop.Xy[(2 * k) + 1] == loop.Xy[(2 * next) + 1])
                {
                    violations.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "region {0} barrier[{1}] has duplicate consecutive vertex at {2}",
                        regionIndex,
                        barrierIndex,
                        k));
                    break;
                }
            }
        }

        private static void ValidateNonDerivedRegion(RegionData region, int slotIndex, List<string> violations)
        {
            if ((region.Occluders != null && region.Occluders.Length > 0)
                || (region.Footprints != null && region.Footprints.Length > 0)
                || (region.Barriers != null && region.Barriers.Length > 0)
                || (region.Probes != null && region.Probes.Length > 0))
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "non-derived region {0} must have empty Occluders, Footprints, Barriers, and Probes",
                    slotIndex));
            }
        }

        private static void ValidateDerivedRegion(
            RegionData region,
            int slotIndex,
            List<BarrierLoop> blockingLoops,
            List<string> violations)
        {
            if (!IsValidAtlasSize(region.AtlasWidthPx, region.AtlasHeightPx))
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} invalid atlas size {1}x{2}",
                    slotIndex,
                    region.AtlasWidthPx,
                    region.AtlasHeightPx));
            }

            if (slotIndex < 0 || slotIndex >= WorldData.RegionCount)
            {
                return;
            }

            RectCu regionRect = WorldData.RegionRect(slotIndex);

            if (region.Occluders != null)
            {
                var ids = new HashSet<string>();
                var cutouts = new List<CutoutEntry>(region.Occluders.Length * 2);

                for (int j = 0; j < region.Occluders.Length; j++)
                {
                    OccluderDef occ = region.Occluders[j];
                    ValidateDerivedOccluder(
                        occ,
                        region,
                        slotIndex,
                        j,
                        regionRect,
                        ids,
                        cutouts,
                        blockingLoops,
                        violations);
                }

                ValidateCutoutPacking(cutouts, slotIndex, violations);
            }

            if (region.Footprints != null)
            {
                RectCu expandedRegion = regionRect.Expand(StandaloneFootprintMarginCu);
                for (int k = 0; k < region.Footprints.Length; k++)
                {
                    Capsule cap = region.Footprints[k];
                    if (cap.Radius <= 0f)
                    {
                        violations.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "region {0} standalone footprint[{1}] must have Radius > 0",
                            slotIndex,
                            k));
                    }

                    if (!expandedRegion.Contains(cap.Ax, cap.Ay) || !expandedRegion.Contains(cap.Bx, cap.By))
                    {
                        violations.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "region {0} standalone footprint[{1}] outside region bounds expanded by 32 cu",
                            slotIndex,
                            k));
                    }
                }
            }
        }

        private static void ValidateDerivedOccluder(
            in OccluderDef occ,
            RegionData region,
            int regionIndex,
            int occIndex,
            in RectCu regionRect,
            HashSet<string> ids,
            List<CutoutEntry> cutouts,
            List<BarrierLoop> blockingLoops,
            List<string> violations)
        {
            ValidateOccluderIdentityAndAnchor(in occ, in regionRect, regionIndex, occIndex, ids, violations);
            ValidateCutout(occ.BaseCutout, region.AtlasWidthPx, region.AtlasHeightPx, regionIndex, occIndex, "BaseCutout", violations);
            cutouts.Add(new CutoutEntry(occ.BaseCutout, occIndex, "BaseCutout"));

            if (occ.HasCanopy)
            {
                ValidateCutout(occ.CanopyCutout, region.AtlasWidthPx, region.AtlasHeightPx, regionIndex, occIndex, "CanopyCutout", violations);
                cutouts.Add(new CutoutEntry(occ.CanopyCutout, occIndex, "CanopyCutout"));
            }

            if (occ.Mode == OcclusionMode.Fade)
            {
                ValidateFadeOccluder(in occ, regionIndex, occIndex, violations);
            }

            if (occ.HasFootprint)
            {
                ValidateOccluderFootprint(in occ, regionIndex, occIndex, violations);
            }

            ValidateAnchorClearOfBarriers(in occ, regionIndex, occIndex, blockingLoops, violations);
        }

        private static void ValidateOccluderIdentityAndAnchor(
            in OccluderDef occ,
            in RectCu regionRect,
            int regionIndex,
            int occIndex,
            HashSet<string> ids,
            List<string> violations)
        {
            if (string.IsNullOrWhiteSpace(occ.Id))
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] has empty Id",
                    regionIndex,
                    occIndex));
            }
            else if (!ids.Add(occ.Id))
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} duplicate occluder Id '{1}'",
                    regionIndex,
                    occ.Id));
            }

            if (occ.Mode != OcclusionMode.Solid && occ.Mode != OcclusionMode.Fade)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] has invalid OcclusionMode",
                    regionIndex,
                    occIndex));
            }

            if (!regionRect.Contains(occ.AnchorX, occ.AnchorY))
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] anchor ({2}, {3}) outside owning region",
                    regionIndex,
                    occIndex,
                    occ.AnchorX,
                    occ.AnchorY));
            }

            bool expectedCanopy = occ.Mode == OcclusionMode.Fade;
            if (occ.HasCanopy != expectedCanopy)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] HasCanopy ({2}) mismatches Mode ({3})",
                    regionIndex,
                    occIndex,
                    occ.HasCanopy,
                    occ.Mode));
            }
        }

        private static void ValidateFadeOccluder(
            in OccluderDef occ,
            int regionIndex,
            int occIndex,
            List<string> violations)
        {
            if (occ.CanopyCutout.WidthPx / WorldScale.PixelsPerCu > MaxCanopyWidthCu)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] canopy width exceeds {2} cu",
                    regionIndex,
                    occIndex,
                    MaxCanopyWidthCu));
            }

            if (occ.FadeRect.IsEmpty)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] FadeRect is empty",
                    regionIndex,
                    occIndex));
            }

            RectCu fadeRect = occ.FadeRect;
            if (occ.HasCanopy && !occ.CanopyCutout.WorldRect.Contains(in fadeRect))
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] FadeRect lies outside CanopyCutout.WorldRect",
                    regionIndex,
                    occIndex));
            }

            if (occ.FadeRect.MaxY <= occ.AnchorY)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] FadeRect.MaxY must exceed AnchorY",
                    regionIndex,
                    occIndex));
            }
        }

        private static void ValidateOccluderFootprint(
            in OccluderDef occ,
            int regionIndex,
            int occIndex,
            List<string> violations)
        {
            if (occ.Footprint.Radius <= 0f)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] Footprint.Radius must be > 0",
                    regionIndex,
                    occIndex));
            }

            RectCu baseExpanded = occ.BaseCutout.WorldRect.Expand(OccluderFootprintMarginCu);
            if (!baseExpanded.Contains(occ.Footprint.Ax, occ.Footprint.Ay)
                || !baseExpanded.Contains(occ.Footprint.Bx, occ.Footprint.By))
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] Footprint outside BaseCutout.WorldRect expanded by 8 cu",
                    regionIndex,
                    occIndex));
            }
        }

        private static void ValidateAnchorClearOfBarriers(
            in OccluderDef occ,
            int regionIndex,
            int occIndex,
            List<BarrierLoop> blockingLoops,
            List<string> violations)
        {
            for (int b = 0; b < blockingLoops.Count; b++)
            {
                if (BarrierLoop.IsPointStrictlyInside(blockingLoops[b].Xy, occ.AnchorX, occ.AnchorY))
                {
                    violations.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "region {0} occluder[{1}] anchor lies strictly inside {2} barrier loop",
                        regionIndex,
                        occIndex,
                        blockingLoops[b].Kind));
                    break;
                }
            }
        }

        private static void ValidateCutout(
            in AtlasCutout cutout,
            int atlasWidthPx,
            int atlasHeightPx,
            int regionIndex,
            int occIndex,
            string label,
            List<string> violations)
        {
            if (cutout.AtlasX < 0
                || cutout.AtlasY < 0
                || (cutout.AtlasX % CutoutGridAlignmentPx) != 0
                || (cutout.AtlasY % CutoutGridAlignmentPx) != 0
                || (cutout.WidthPx % CutoutGridAlignmentPx) != 0
                || (cutout.HeightPx % CutoutGridAlignmentPx) != 0)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] {2} must be non-negative and 4-px aligned",
                    regionIndex,
                    occIndex,
                    label));
            }

            if (cutout.WidthPx < MinCutoutSizePx || cutout.HeightPx < MinCutoutSizePx)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] {2} dimensions must be >= {3} px",
                    regionIndex,
                    occIndex,
                    label,
                    MinCutoutSizePx));
            }

            if (cutout.AtlasX < 0
                || cutout.AtlasY < 0
                || (long)cutout.AtlasX + cutout.WidthPx > atlasWidthPx
                || (long)cutout.AtlasY + cutout.HeightPx > atlasHeightPx)
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] {2} exceeds atlas bounds {3}x{4}",
                    regionIndex,
                    occIndex,
                    label,
                    atlasWidthPx,
                    atlasHeightPx));
            }

            var worldRect = new RectCu(
                -WorldScale.WorldHalfWidthCu,
                -WorldScale.WorldHalfHeightCu,
                WorldScale.WorldHalfWidthCu,
                WorldScale.WorldHalfHeightCu);
            if (!worldRect.Contains(cutout.WorldRect, WorldRectToleranceCu))
            {
                violations.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "region {0} occluder[{1}] {2} WorldRect protrudes outside world bounds",
                    regionIndex,
                    occIndex,
                    label));
            }
        }

        private static void ValidateCutoutPacking(List<CutoutEntry> cutouts, int regionIndex, List<string> violations)
        {
            for (int a = 0; a < cutouts.Count; a++)
            {
                AtlasCutout ca = cutouts[a].Cutout;
                long ax0 = ca.AtlasX;
                long ay0 = ca.AtlasY;
                long ax1 = ax0 + ca.WidthPx;
                long ay1 = ay0 + ca.HeightPx;

                for (int b = a + 1; b < cutouts.Count; b++)
                {
                    AtlasCutout cb = cutouts[b].Cutout;
                    long bx0 = cb.AtlasX;
                    long by0 = cb.AtlasY;
                    long bx1 = bx0 + cb.WidthPx;
                    long by1 = by0 + cb.HeightPx;

                    bool overlaps = ax0 < bx1 && ax1 > bx0 && ay0 < by1 && ay1 > by0;
                    if (overlaps)
                    {
                        violations.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "region {0} cutouts {1}[{2}] and {3}[{4}] overlap in atlas",
                            regionIndex,
                            cutouts[a].Label,
                            cutouts[a].OccluderIndex,
                            cutouts[b].Label,
                            cutouts[b].OccluderIndex));
                        continue;
                    }

                    bool separated = ax1 + MinCutoutGapPx <= bx0
                        || bx1 + MinCutoutGapPx <= ax0
                        || ay1 + MinCutoutGapPx <= by0
                        || by1 + MinCutoutGapPx <= ay0;
                    if (!separated)
                    {
                        violations.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "region {0} cutouts {1}[{2}] and {3}[{4}] lack 4-px gap in atlas",
                            regionIndex,
                            cutouts[a].Label,
                            cutouts[a].OccluderIndex,
                            cutouts[b].Label,
                            cutouts[b].OccluderIndex));
                    }
                }
            }
        }

        private static bool IsValidAtlasSize(int width, int height)
        {
            return (width == 2048 && height == 2048)
                || (width == 4096 && height == 2048)
                || (width == 4096 && height == 4096)
                || (width == 8192 && height == 4096);
        }

        private static bool IsCapsuleFinite(in Capsule cap)
        {
            return IsFinite(cap.Ax)
                && IsFinite(cap.Ay)
                && IsFinite(cap.Bx)
                && IsFinite(cap.By)
                && IsFinite(cap.Radius);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private readonly struct CutoutEntry
        {
            public readonly AtlasCutout Cutout;
            public readonly int OccluderIndex;
            public readonly string Label;

            public CutoutEntry(AtlasCutout cutout, int occluderIndex, string label)
            {
                Cutout = cutout;
                OccluderIndex = occluderIndex;
                Label = label;
            }
        }
    }
}
