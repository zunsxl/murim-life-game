using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Murim.Core.World;
using NUnit.Framework;

namespace Murim.Tests.Editor.Art
{
    [Category("Art")]
    public sealed class ArtManifestParityTests
    {
        private const string MasterDirectory = "docs/references/v0.4.0/master";
        private const string OccludersArtDirectory = "Assets/Resources/Art/Occluders";
        private const string CanvasManifestFileName = "master-canvas.manifest.json";
        private const string GroundCollisionManifestFileName = "ground-collision.manifest.json";
        private const string OverviewPngFileName = "master-overview.png";

        private const double WorldHalfWidthCu = 2880.0;
        private const double WorldHalfHeightCu = 1620.0;
        private const double PixelsPerCu = 3.2;
        private const double ParityToleranceCu = 0.001;

        private const int ExpectedMasterRegionWidthPx = WorldScale.RegionWidthPx;
        private const int ExpectedMasterRegionHeightPx = WorldScale.RegionHeightPx;
        private const int MaxOverviewWidthPx = 4096;

        private const float MinFootprintRadiusCu = 6f;
        private const float MaxFadeFootprintRadiusCu = 16f;
        private const float MaxSolidFootprintRadiusCu = 40f;
        private const float MaxFootprintBaseContactPx = 24f;
        private const byte MinPaintedAlpha = 128;

        [Test]
        public void T_ART_08_AllElevenManifestsParseAndMatchShippedWorldData()
        {
            // T-ART-08 (§3.1, §4.5, §6.4: 11 JSON manifests parse cleanly and match WorldData.Shipped)
            string canvasPath = MasterDirectory + "/" + CanvasManifestFileName;
            bool canvasReadOk = ArtManifestReader.TryReadManifestFile(canvasPath, out string canvasJson, out string reason);
            Assert.That(canvasReadOk, Is.True, CanvasManifestFileName + " read failed: " + reason);
            bool canvasParseOk = ArtManifestReader.TryParseCanvas(canvasJson, out CanvasManifestData _, out reason);
            Assert.That(canvasParseOk, Is.True, CanvasManifestFileName + " parse failed: " + reason);

            string groundPath = MasterDirectory + "/" + GroundCollisionManifestFileName;
            bool groundReadOk = ArtManifestReader.TryReadManifestFile(groundPath, out string groundJson, out reason);
            Assert.That(groundReadOk, Is.True, GroundCollisionManifestFileName + " read failed: " + reason);
            bool groundParseOk = ArtManifestReader.TryParseGroundCollision(
                groundJson,
                out GroundCollisionManifestData groundManifest,
                out reason);
            Assert.That(groundParseOk, Is.True, GroundCollisionManifestFileName + " parse failed: " + reason);

            var groundByRegion = new Dictionary<int, GroundCollisionRegionData>();
            for (int i = 0; i < groundManifest.Regions.Length; i++)
            {
                groundByRegion[groundManifest.Regions[i].RegionIndex] = groundManifest.Regions[i];
            }

            WorldData shipped = WorldData.Shipped;
            Assert.That(shipped.Regions.Length, Is.EqualTo(WorldData.RegionCount), "WorldData.Shipped must contain 9 regions.");

            var failures = new List<string>();
            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                string occFileName = string.Format(CultureInfo.InvariantCulture, "occluders_region_{0:D3}.manifest.json", r);
                string occPath = MasterDirectory + "/" + occFileName;

                bool occReadOk = ArtManifestReader.TryReadManifestFile(occPath, out string occJson, out reason);
                Assert.That(occReadOk, Is.True, occFileName + " read failed: " + reason);
                bool occParseOk = ArtManifestReader.TryParseOccluders(occJson, r, out OccluderManifestData occManifest, out reason);
                Assert.That(occParseOk, Is.True, occFileName + " parse failed: " + reason);

                RegionData region = shipped.Regions[r];
                Assert.That(region.Derived, Is.True, string.Format(CultureInfo.InvariantCulture, "REGION_{0:D3} must be Derived.", r));

                CompareRegionOccluders(region, occManifest, failures);
                CompareRegionGroundCollision(region, groundByRegion[r], failures);
            }

            Assert.That(failures, Is.Empty, string.Join("\n", failures));
        }

        [Test]
        public void T_ART_08_ShippedOccludersSatisfyFootprintPresenceRadiusAndPaintedBaseRules()
        {
            // T-ART-08 (§3.3: footprint present except in SpringPool, trunk-tight radius, footprint on painted base)
            WorldData shipped = WorldData.Shipped;
            var failures = new List<string>();

            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                RegionData region = shipped.Regions[r];
                string atlasFileName = region.OccluderAtlasResource + ".png";
                string atlasPath = OccludersArtDirectory + "/" + atlasFileName;
                Assert.That(File.Exists(atlasPath), Is.True, "Missing occluder atlas: " + atlasFileName);

                // Decode one occluder atlas at a time.
                PngInfo atlasPng = PngReader.ReadPng(atlasPath, decodePixels: true);
                Assert.That(atlasPng.ColorType, Is.EqualTo(6), "Occluder atlas must be RGBA (colorType 6): " + atlasFileName);
                Assert.That(atlasPng.InterlaceMethod, Is.EqualTo(0), "Occluder atlas must be non-interlaced: " + atlasFileName);
                Assert.That(atlasPng.Width, Is.EqualTo(region.AtlasWidthPx), "Atlas width mismatch: " + atlasFileName);
                Assert.That(atlasPng.Height, Is.EqualTo(region.AtlasHeightPx), "Atlas height mismatch: " + atlasFileName);

                for (int i = 0; i < region.Occluders.Length; i++)
                {
                    OccluderDef occ = region.Occluders[i];
                    if (!occ.HasFootprint)
                    {
                        if (!IsAnchorInsideSpringPool(shipped, occ.AnchorX, occ.AnchorY))
                        {
                            failures.Add(string.Format(
                                CultureInfo.InvariantCulture,
                                "REGION_{0:D3} {1}: missing footprint outside SpringPool (anchor=({2:F2}, {3:F2}))",
                                r,
                                occ.Id,
                                occ.AnchorX,
                                occ.AnchorY));
                        }

                        continue;
                    }

                    float maxRadius = occ.Mode == OcclusionMode.Fade ? MaxFadeFootprintRadiusCu : MaxSolidFootprintRadiusCu;
                    if (occ.Footprint.Radius < MinFootprintRadiusCu || occ.Footprint.Radius > maxRadius)
                    {
                        failures.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "REGION_{0:D3} {1} ({2}): Footprint.Radius={3:F4} outside [{4:F1}, {5:F1}] cu",
                            r,
                            occ.Id,
                            occ.Mode,
                            occ.Footprint.Radius,
                            MinFootprintRadiusCu,
                            maxRadius));
                    }

                    float midX = (occ.Footprint.Ax + occ.Footprint.Bx) * 0.5f;
                    float midY = (occ.Footprint.Ay + occ.Footprint.By) * 0.5f;

                    CheckFootprintPointOnBase(r, occ, "A", occ.Footprint.Ax, occ.Footprint.Ay, atlasPng, failures);
                    CheckFootprintPointOnBase(r, occ, "Mid", midX, midY, atlasPng, failures);
                    CheckFootprintPointOnBase(r, occ, "B", occ.Footprint.Bx, occ.Footprint.By, atlasPng, failures);
                }
            }

            Assert.That(failures, Is.Empty, string.Join("\n", failures));
        }

        [Test]
        public void T_ART_08_MasterCompositeAndOverviewPngsExistWithStatedDimensions()
        {
            // T-ART-08 (§4.5, §6.4: 9 master region PNGs 6144x3456 and master-overview.png width <= 4096)
            var failures = new List<string>();

            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                string fileName = string.Format(CultureInfo.InvariantCulture, "region_{0:D3}_master.png", r);
                string filePath = MasterDirectory + "/" + fileName;
                if (!File.Exists(filePath))
                {
                    failures.Add("Missing master PNG: " + fileName);
                    continue;
                }

                PngInfo info = PngReader.ReadPng(filePath, decodePixels: false);
                if (info.Width != ExpectedMasterRegionWidthPx || info.Height != ExpectedMasterRegionHeightPx)
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}: expected {1}x{2}, got {3}x{4}",
                        fileName,
                        ExpectedMasterRegionWidthPx,
                        ExpectedMasterRegionHeightPx,
                        info.Width,
                        info.Height));
                }
            }

            string overviewPath = MasterDirectory + "/" + OverviewPngFileName;
            if (!File.Exists(overviewPath))
            {
                failures.Add("Missing master overview PNG: " + OverviewPngFileName);
            }
            else
            {
                PngInfo overview = PngReader.ReadPng(overviewPath, decodePixels: false);
                if (overview.Width <= 0 || overview.Width > MaxOverviewWidthPx || overview.Height <= 0)
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}: invalid dimensions {1}x{2} (width must be in 1..{3}, height > 0)",
                        OverviewPngFileName,
                        overview.Width,
                        overview.Height,
                        MaxOverviewWidthPx));
                }
            }

            Assert.That(failures, Is.Empty, string.Join("\n", failures));
        }

        private static void CompareRegionOccluders(
            RegionData region,
            OccluderManifestData manifest,
            List<string> failures)
        {
            int r = region.RegionIndex;
            if (region.AtlasWidthPx != manifest.AtlasWidthPx || region.AtlasHeightPx != manifest.AtlasHeightPx)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "REGION_{0:D3}: atlas size mismatch (shipped={1}x{2}, manifest={3}x{4})",
                    r,
                    region.AtlasWidthPx,
                    region.AtlasHeightPx,
                    manifest.AtlasWidthPx,
                    manifest.AtlasHeightPx));
            }

            var shippedIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < region.Occluders.Length; i++)
            {
                shippedIds.Add(region.Occluders[i].Id);
            }

            var manifestIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < manifest.Occluders.Length; i++)
            {
                string id = manifest.Occluders[i].Id;
                manifestIds.Add(id);
                if (!shippedIds.Contains(id))
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "REGION_{0:D3}: manifest occluder '{1}' missing from WorldData.Shipped",
                        r,
                        id));
                }
            }

            for (int i = 0; i < region.Occluders.Length; i++)
            {
                string id = region.Occluders[i].Id;
                if (!manifestIds.Contains(id))
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "REGION_{0:D3}: shipped occluder '{1}' absent from manifest",
                        r,
                        id));
                }
            }

            if (region.Occluders.Length != manifest.Occluders.Length)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "REGION_{0:D3}: occluder count mismatch (shipped={1}, manifest={2})",
                    r,
                    region.Occluders.Length,
                    manifest.Occluders.Length));
                return;
            }

            for (int i = 0; i < manifest.Occluders.Length; i++)
            {
                OccluderDef actual = region.Occluders[i];
                ManifestOccluderEntry expected = manifest.Occluders[i];
                string context = string.Format(
                    CultureInfo.InvariantCulture,
                    "REGION_{0:D3} occluder[{1}] '{2}'",
                    r,
                    i,
                    expected.Id);

                if (!string.Equals(actual.Id, expected.Id, StringComparison.Ordinal))
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "REGION_{0:D3} occluder[{1}] Id order mismatch: shipped='{2}', manifest='{3}'",
                        r,
                        i,
                        actual.Id,
                        expected.Id));
                    continue;
                }

                OcclusionMode expectedMode = expected.Mode == "Fade" ? OcclusionMode.Fade : OcclusionMode.Solid;
                if (actual.Mode != expectedMode)
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}: Mode mismatch (shipped={1}, manifest={2})",
                        context,
                        actual.Mode,
                        expectedMode));
                }

                CheckFloatParity(context, "AnchorX", actual.AnchorX, MasterXToWorld(expected.AnchorMasterX), failures);
                CheckFloatParity(context, "AnchorY", actual.AnchorY, MasterYToWorld(expected.AnchorMasterY), failures);

                CompareCutout(context, "BaseCutout", actual.BaseCutout, expected.Base, failures);

                if (actual.HasCanopy != expected.HasCanopy)
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}: HasCanopy mismatch (shipped={1}, manifest={2})",
                        context,
                        actual.HasCanopy,
                        expected.HasCanopy));
                }
                else if (expected.HasCanopy)
                {
                    CompareCutout(context, "CanopyCutout", actual.CanopyCutout, expected.Canopy, failures);
                    CheckFloatParity(context, "FadeRect.MinX", actual.FadeRect.MinX, MasterXToWorld(expected.FadeMinXMasterPx), failures);
                    CheckFloatParity(context, "FadeRect.MaxX", actual.FadeRect.MaxX, MasterXToWorld(expected.FadeMaxXMasterPx), failures);
                    CheckFloatParity(context, "FadeRect.MinY", actual.FadeRect.MinY, MasterYToWorld(expected.FadeMaxYMasterPx), failures);
                    CheckFloatParity(context, "FadeRect.MaxY", actual.FadeRect.MaxY, MasterYToWorld(expected.FadeMinYMasterPx), failures);
                }

                if (actual.HasFootprint != expected.HasFootprint)
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}: HasFootprint mismatch (shipped={1}, manifest={2})",
                        context,
                        actual.HasFootprint,
                        expected.HasFootprint));
                }
                else if (expected.HasFootprint)
                {
                    CompareCapsule(
                        context,
                        "Footprint",
                        actual.Footprint,
                        expected.FootprintAxMasterPx,
                        expected.FootprintAyMasterPx,
                        expected.FootprintBxMasterPx,
                        expected.FootprintByMasterPx,
                        expected.FootprintRadiusPx,
                        failures);
                }
            }
        }

        private static void CompareCutout(
            string context,
            string label,
            in AtlasCutout actual,
            ManifestCutoutRect expected,
            List<string> failures)
        {
            if (actual.AtlasX != expected.AtlasX)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0} {1}.AtlasX mismatch (shipped={2}, manifest={3})",
                    context,
                    label,
                    actual.AtlasX,
                    expected.AtlasX));
            }

            if (actual.AtlasY != expected.AtlasY)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0} {1}.AtlasY mismatch (shipped={2}, manifest={3})",
                    context,
                    label,
                    actual.AtlasY,
                    expected.AtlasY));
            }

            if (actual.WidthPx != expected.WidthPx)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0} {1}.WidthPx mismatch (shipped={2}, manifest={3})",
                    context,
                    label,
                    actual.WidthPx,
                    expected.WidthPx));
            }

            if (actual.HeightPx != expected.HeightPx)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0} {1}.HeightPx mismatch (shipped={2}, manifest={3})",
                    context,
                    label,
                    actual.HeightPx,
                    expected.HeightPx));
            }

            double expectedMinX = MasterXToWorld(expected.MasterX0);
            double expectedMinY = MasterYToWorld(expected.MasterY0 + expected.HeightPx);
            CheckFloatParity(context, label + ".WorldMinX", actual.WorldMinX, expectedMinX, failures);
            CheckFloatParity(context, label + ".WorldMinY", actual.WorldMinY, expectedMinY, failures);
        }

        private static void CompareRegionGroundCollision(
            RegionData region,
            GroundCollisionRegionData groundRegion,
            List<string> failures)
        {
            int r = region.RegionIndex;

            if (region.Barriers.Length != groundRegion.Barriers.Length)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "REGION_{0:D3}: Barriers count mismatch (shipped={1}, manifest={2})",
                    r,
                    region.Barriers.Length,
                    groundRegion.Barriers.Length));
            }
            else
            {
                for (int b = 0; b < groundRegion.Barriers.Length; b++)
                {
                    BarrierLoop actual = region.Barriers[b];
                    ManifestBarrierEntry expected = groundRegion.Barriers[b];
                    string context = string.Format(
                        CultureInfo.InvariantCulture,
                        "REGION_{0:D3} barrier[{1}] '{2}'",
                        r,
                        b,
                        expected.Label);

                    if (!string.Equals(actual.Label, expected.Label, StringComparison.Ordinal))
                    {
                        failures.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "REGION_{0:D3} barrier[{1}] Label mismatch (shipped='{2}', manifest='{3}')",
                            r,
                            b,
                            actual.Label,
                            expected.Label));
                    }

                    BarrierKind expectedKind = ParseBarrierKind(expected.Kind);
                    if (actual.Kind != expectedKind)
                    {
                        failures.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "{0}: Kind mismatch (shipped={1}, manifest={2})",
                            context,
                            actual.Kind,
                            expectedKind));
                    }

                    if (actual.Xy.Length != expected.XyMasterPx.Length)
                    {
                        failures.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "{0}: Xy length mismatch (shipped={1}, manifest={2})",
                            context,
                            actual.Xy.Length,
                            expected.XyMasterPx.Length));
                        continue;
                    }

                    for (int k = 0; k < expected.XyMasterPx.Length; k += 2)
                    {
                        int vertex = k / 2;
                        CheckFloatParity(
                            context,
                            string.Format(CultureInfo.InvariantCulture, "Xy[{0}].x", vertex),
                            actual.Xy[k],
                            MasterXToWorld(expected.XyMasterPx[k]),
                            failures);
                        CheckFloatParity(
                            context,
                            string.Format(CultureInfo.InvariantCulture, "Xy[{0}].y", vertex),
                            actual.Xy[k + 1],
                            MasterYToWorld(expected.XyMasterPx[k + 1]),
                            failures);
                    }
                }
            }

            if (region.Footprints.Length != groundRegion.Footprints.Length)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "REGION_{0:D3}: standalone Footprints count mismatch (shipped={1}, manifest={2})",
                    r,
                    region.Footprints.Length,
                    groundRegion.Footprints.Length));
            }
            else
            {
                for (int f = 0; f < groundRegion.Footprints.Length; f++)
                {
                    ManifestFootprintEntry expected = groundRegion.Footprints[f];
                    string context = string.Format(CultureInfo.InvariantCulture, "REGION_{0:D3} footprint[{1}]", r, f);
                    CompareCapsule(
                        context,
                        "Capsule",
                        region.Footprints[f],
                        expected.AxMasterPx,
                        expected.AyMasterPx,
                        expected.BxMasterPx,
                        expected.ByMasterPx,
                        expected.RadiusPx,
                        failures);
                }
            }
        }

        private static void CompareCapsule(
            string context,
            string fieldPrefix,
            in Capsule actual,
            double axMasterPx,
            double ayMasterPx,
            double bxMasterPx,
            double byMasterPx,
            double radiusPx,
            List<string> failures)
        {
            CheckFloatParity(context, fieldPrefix + ".Ax", actual.Ax, MasterXToWorld(axMasterPx), failures);
            CheckFloatParity(context, fieldPrefix + ".Ay", actual.Ay, MasterYToWorld(ayMasterPx), failures);
            CheckFloatParity(context, fieldPrefix + ".Bx", actual.Bx, MasterXToWorld(bxMasterPx), failures);
            CheckFloatParity(context, fieldPrefix + ".By", actual.By, MasterYToWorld(byMasterPx), failures);
            CheckFloatParity(context, fieldPrefix + ".Radius", actual.Radius, radiusPx / PixelsPerCu, failures);
        }

        private static void CheckFloatParity(
            string context,
            string field,
            float actual,
            double expected,
            List<string> failures)
        {
            double diff = Math.Abs(actual - expected);
            if (double.IsNaN(diff) || diff > ParityToleranceCu)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0} {1}: shipped={2:F4}, manifest={3:F4}, diff={4:F4} > {5:F3}",
                    context,
                    field,
                    actual,
                    expected,
                    diff,
                    ParityToleranceCu));
            }
        }

        private static void CheckFootprintPointOnBase(
            int regionIndex,
            in OccluderDef occ,
            string pointLabel,
            float ptX,
            float ptY,
            PngInfo atlasPng,
            List<string> failures)
        {
            AtlasCutout c = occ.BaseCutout;
            int stride = atlasPng.Width * 4;

            float targetLx = ((ptX - c.WorldMinX) * WorldScale.PixelsPerCu) - 0.5f;
            float targetLy = ((ptY - c.WorldMinY) * WorldScale.PixelsPerCu) - 0.5f;
            int searchMargin = (int)Math.Ceiling(MaxFootprintBaseContactPx) + 1;

            int lxMin = Math.Max(0, (int)Math.Floor(targetLx - searchMargin));
            int lxMax = Math.Min(c.WidthPx - 1, (int)Math.Ceiling(targetLx + searchMargin));
            int lyMin = Math.Max(0, (int)Math.Floor(targetLy - searchMargin));
            int lyMax = Math.Min(c.HeightPx - 1, (int)Math.Ceiling(targetLy + searchMargin));

            for (int ly = lyMin; ly <= lyMax; ly++)
            {
                int pngY = atlasPng.Height - 1 - (c.AtlasY + ly);
                int rowOffset = pngY * stride;
                float wy = c.WorldMinY + ((ly + 0.5f) / WorldScale.PixelsPerCu);

                for (int lx = lxMin; lx <= lxMax; lx++)
                {
                    int pngX = c.AtlasX + lx;
                    byte alpha = atlasPng.Pixels[rowOffset + (pngX * 4) + 3];
                    if (alpha < MinPaintedAlpha)
                    {
                        continue;
                    }

                    float wx = c.WorldMinX + ((lx + 0.5f) / WorldScale.PixelsPerCu);
                    float dxPx = (wx - ptX) * WorldScale.PixelsPerCu;
                    float dyPx = (wy - ptY) * WorldScale.PixelsPerCu;
                    float distPx = MathF.Sqrt((dxPx * dxPx) + (dyPx * dyPx));
                    if (distPx <= MaxFootprintBaseContactPx)
                    {
                        return;
                    }
                }
            }

            // Compute exact nearest painted pixel across full BaseCutout for failure diagnostics.
            float minDistPx = float.PositiveInfinity;
            for (int ly = 0; ly < c.HeightPx; ly++)
            {
                int pngY = atlasPng.Height - 1 - (c.AtlasY + ly);
                int rowOffset = pngY * stride;
                float wy = c.WorldMinY + ((ly + 0.5f) / WorldScale.PixelsPerCu);

                for (int lx = 0; lx < c.WidthPx; lx++)
                {
                    int pngX = c.AtlasX + lx;
                    byte alpha = atlasPng.Pixels[rowOffset + (pngX * 4) + 3];
                    if (alpha < MinPaintedAlpha)
                    {
                        continue;
                    }

                    float wx = c.WorldMinX + ((lx + 0.5f) / WorldScale.PixelsPerCu);
                    float dxPx = (wx - ptX) * WorldScale.PixelsPerCu;
                    float dyPx = (wy - ptY) * WorldScale.PixelsPerCu;
                    float distPx = MathF.Sqrt((dxPx * dxPx) + (dyPx * dyPx));
                    if (distPx < minDistPx)
                    {
                        minDistPx = distPx;
                    }
                }
            }

            failures.Add(string.Format(
                CultureInfo.InvariantCulture,
                "REGION_{0:D3} {1} footprint {2} ({3:F2}, {4:F2}): nearest BaseCutout alpha>=128 pixel is {5:F2} px (> {6:F1} px)",
                regionIndex,
                occ.Id,
                pointLabel,
                ptX,
                ptY,
                minDistPx,
                MaxFootprintBaseContactPx));
        }

        private static bool IsAnchorInsideSpringPool(WorldData world, float anchorX, float anchorY)
        {
            if (world?.Regions == null)
            {
                return false;
            }

            for (int r = 0; r < world.Regions.Length; r++)
            {
                BarrierLoop[] barriers = world.Regions[r]?.Barriers;
                if (barriers == null)
                {
                    continue;
                }

                for (int i = 0; i < barriers.Length; i++)
                {
                    BarrierLoop loop = barriers[i];
                    if (loop != null && loop.Kind == BarrierKind.SpringPool && PointInPolygon(loop.Xy, anchorX, anchorY))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool PointInPolygon(float[] xy, float x, float y)
        {
            if (xy == null || xy.Length < 6 || (xy.Length % 2) != 0)
            {
                return false;
            }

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

        private static double MasterXToWorld(double mx)
        {
            return -WorldHalfWidthCu + (mx / PixelsPerCu);
        }

        private static double MasterYToWorld(double my)
        {
            return WorldHalfHeightCu - (my / PixelsPerCu);
        }

        private static BarrierKind ParseBarrierKind(string kind)
        {
            switch (kind)
            {
                case "DeepWater":
                    return BarrierKind.DeepWater;
                case "SteepBluff":
                    return BarrierKind.SteepBluff;
                case "SpringPool":
                    return BarrierKind.SpringPool;
                case "SolidCluster":
                    return BarrierKind.SolidCluster;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown BarrierKind.");
            }
        }
    }
}
