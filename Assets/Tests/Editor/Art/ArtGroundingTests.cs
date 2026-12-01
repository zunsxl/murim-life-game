using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Murim.Core.World;
using NUnit.Framework;

namespace Murim.Tests.Editor.Art
{
    [Category("Art")]
    public sealed class ArtGroundingTests
    {
        private const string OccludersArtDirectory = "Assets/Resources/Art/Occluders";
        private const int Region004Index = 4;
        private const int MinRegion004FadeOccluders = 33;
        private const int MinPaintedColumnsForFlatCheck = 64;
        private const double MaxBottomFlatShare = 0.35;
        private const int LargeAtlasWidthPx = 8192;
        private const int LargeAtlasHeightPx = 4096;
        private const int MaxLargeAtlases = 3;

        [Test]
        public void T_ART_09_ShippedAtlasesPassNoStampingWoodlandDensityBaseGroundingAndMemoryCap()
        {
            // T-ART-09 (F-03, F-04, EC-3, RC-4, ART-020)
            WorldData shipped = WorldData.Shipped;
            Assert.That(shipped.Regions.Length, Is.EqualTo(WorldData.RegionCount), "WorldData.Shipped must contain 9 regions.");

            var hashOwners = new Dictionary<string, string>(StringComparer.Ordinal);
            var largeAtlasRegions = new List<string>();
            var failures = new List<string>();

            // Rule 2: Woodland density in REGION_004.
            RegionData region004 = shipped.Regions[Region004Index];
            int region004FadeCount = 0;
            for (int i = 0; i < region004.Occluders.Length; i++)
            {
                if (region004.Occluders[i].Mode == OcclusionMode.Fade)
                {
                    region004FadeCount++;
                }
            }

            if (region004FadeCount < MinRegion004FadeOccluders)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "Woodland density REGION_004: Fade occluder count={0} < minimum {1}",
                    region004FadeCount,
                    MinRegion004FadeOccluders));
            }

            // Decode one occluder atlas at a time across all nine regions.
            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                RegionData region = shipped.Regions[r];
                string atlasFileName = region.OccluderAtlasResource + ".png";
                string atlasPath = OccludersArtDirectory + "/" + atlasFileName;
                Assert.That(File.Exists(atlasPath), Is.True, "Missing occluder atlas: " + atlasFileName);

                PngInfo atlasPng = PngReader.ReadPng(atlasPath, decodePixels: true);
                Assert.That(atlasPng.ColorType, Is.EqualTo(6), "Occluder atlas must be RGBA (colorType 6): " + atlasFileName);
                Assert.That(atlasPng.InterlaceMethod, Is.EqualTo(0), "Occluder atlas must be non-interlaced: " + atlasFileName);
                Assert.That(atlasPng.Width, Is.EqualTo(region.AtlasWidthPx), "Atlas width mismatch: " + atlasFileName);
                Assert.That(atlasPng.Height, Is.EqualTo(region.AtlasHeightPx), "Atlas height mismatch: " + atlasFileName);

                if (region.AtlasWidthPx == LargeAtlasWidthPx && region.AtlasHeightPx == LargeAtlasHeightPx)
                {
                    largeAtlasRegions.Add(string.Format(CultureInfo.InvariantCulture, "REGION_{0:D3}", r));
                }

                for (int i = 0; i < region.Occluders.Length; i++)
                {
                    OccluderDef occ = region.Occluders[i];

                    // BaseCutout: Rule 1 (no stamped assets) and Rule 3 (no bare cut base).
                    byte[] baseRgba = ExtractCutoutRgbaTopDown(atlasPng, occ.BaseCutout);
                    string baseEntry = string.Format(
                        CultureInfo.InvariantCulture,
                        "(REGION_{0:D3}, {1}, BaseCutout)",
                        r,
                        occ.Id);
                    RecordCutoutHash(baseRgba, occ.BaseCutout.WidthPx, occ.BaseCutout.HeightPx, baseEntry, hashOwners, failures);

                    double flatShare = ArtContinuityAnalyzer.BottomFlatShare(
                        baseRgba,
                        occ.BaseCutout.WidthPx,
                        occ.BaseCutout.HeightPx,
                        out int paintedColumns);
                    if (paintedColumns >= MinPaintedColumnsForFlatCheck && flatShare > MaxBottomFlatShare)
                    {
                        failures.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "Bare cut base REGION_{0:D3} {1}: paintedColumns={2}, BottomFlatShare={3:F4} > {4:F2}",
                            r,
                            occ.Id,
                            paintedColumns,
                            flatShare,
                            MaxBottomFlatShare));
                    }

                    // CanopyCutout (when Fade / HasCanopy): Rule 1 (no stamped assets).
                    if (occ.HasCanopy)
                    {
                        byte[] canopyRgba = ExtractCutoutRgbaTopDown(atlasPng, occ.CanopyCutout);
                        string canopyEntry = string.Format(
                            CultureInfo.InvariantCulture,
                            "(REGION_{0:D3}, {1}, CanopyCutout)",
                            r,
                            occ.Id);
                        RecordCutoutHash(
                            canopyRgba,
                            occ.CanopyCutout.WidthPx,
                            occ.CanopyCutout.HeightPx,
                            canopyEntry,
                            hashOwners,
                            failures);
                    }
                }
            }

            // Rule 4: Atlas memory cap (at most 3 atlases at 8192x4096).
            if (largeAtlasRegions.Count > MaxLargeAtlases)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "Atlas memory cap: {0} atlases are {1}x{2} (> {3}): {4}",
                    largeAtlasRegions.Count,
                    LargeAtlasWidthPx,
                    LargeAtlasHeightPx,
                    MaxLargeAtlases,
                    string.Join(", ", largeAtlasRegions)));
            }

            Assert.That(failures, Is.Empty, string.Join("\n", failures));
        }

        private static byte[] ExtractCutoutRgbaTopDown(PngInfo atlasPng, in AtlasCutout cutout)
        {
            int width = cutout.WidthPx;
            int height = cutout.HeightPx;
            int rowBytes = checked(width * 4);
            int atlasStride = checked(atlasPng.Width * 4);
            int pngYTop = atlasPng.Height - (cutout.AtlasY + height);
            int srcXOffset = cutout.AtlasX * 4;

            var cutoutRgba = new byte[checked(height * rowBytes)];
            for (int row = 0; row < height; row++)
            {
                int pngY = pngYTop + row;
                int srcOffset = (pngY * atlasStride) + srcXOffset;
                Buffer.BlockCopy(atlasPng.Pixels, srcOffset, cutoutRgba, row * rowBytes, rowBytes);
            }

            return cutoutRgba;
        }

        private static void RecordCutoutHash(
            byte[] cutoutRgba,
            int width,
            int height,
            string entryLabel,
            Dictionary<string, string> hashOwners,
            List<string> failures)
        {
            string hash = ArtContinuityAnalyzer.CutoutContentHash(cutoutRgba, width, height);
            if (hashOwners.TryGetValue(hash, out string existingOwner))
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "Stamped asset duplicate CutoutContentHash {0}: {1} collides with {2}",
                    hash,
                    existingOwner,
                    entryLabel));
            }
            else
            {
                hashOwners[hash] = entryLabel;
            }
        }
    }
}
