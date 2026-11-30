using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using Murim.Core.World;
using Murim.View;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Murim.Tests.Editor.Art
{
    [Category("Art")]
    public sealed class ArtValidationTests
    {
        private const string WorldArtDirectory = "Assets/Resources/Art/World";
        private const string GroundArtDirectory = "Assets/Resources/Art/Ground";
        private const string OccludersArtDirectory = "Assets/Resources/Art/Occluders";
        private const string RetiredValleyArtDirectory = "Assets/Resources/Art/Valley";

        private const int ExpectedBitDepth = 8;
        private const long MaxPngBytes = 48L * 1024L * 1024L;
        private const int GroundWidthPx = 6144;
        private const int GroundHeightPx = 3456;
        private const double MaxJoinMeanChannelDiff = 16.0;
        private const double MinFordLuminanceRatio = 1.15;
        private const int FordSampleSizePx = 64;
        private const int CutoutTransparentBorderPx = 4;
        private const byte MinOpaqueInteriorAlpha = 240;
        private const byte MinVisualObstructionAlpha = 128;
        private const float MaxAnchorContactPx = 16f;
        private const float FadeRectToleranceCu = 0.001f;

        private static readonly byte[] PngSignature = { 137, 80, 78, 71, 13, 10, 26, 10 };

        private static readonly (string FileName, int Width, int Height)[] ExpectedMistSpecs =
        {
            ("art018_mist_east.png", 320, 6480),
            ("art018_mist_ne.png", 320, 320),
            ("art018_mist_north.png", 11520, 320),
            ("art018_mist_nw.png", 320, 320),
            ("art018_mist_se.png", 320, 320),
            ("art018_mist_south.png", 11520, 320),
            ("art018_mist_sw.png", 320, 320),
            ("art018_mist_west.png", 320, 6480),
        };

        private static readonly (int RegionA, int RegionB, bool Horizontal, string Label)[] InternalSeamSpecs =
        {
            (8, 1, true, "008 E -> 001 W"),
            (1, 2, true, "001 E -> 002 W"),
            (7, 0, true, "007 E -> 000 W"),
            (0, 3, true, "000 E -> 003 W"),
            (6, 5, true, "006 E -> 005 W"),
            (5, 4, true, "005 E -> 004 W"),
            (8, 7, false, "008 S -> 007 N"),
            (7, 6, false, "007 S -> 006 N"),
            (1, 0, false, "001 S -> 000 N"),
            (0, 5, false, "000 S -> 005 N"),
            (2, 3, false, "002 S -> 003 N"),
            (3, 4, false, "003 S -> 004 N"),
        };

        private enum EdgeSide
        {
            Top,
            Bottom,
            Left,
            Right,
        }

        private sealed class PngInfo
        {
            public int Width;
            public int Height;
            public byte BitDepth;
            public byte ColorType;
            public byte CompressionMethod;
            public byte FilterMethod;
            public byte InterlaceMethod;
            public bool HasTransparencyChunk;
            public byte[] Pixels;
        }

        private sealed class GroundEdges
        {
            public byte[] TopRow;
            public byte[] BottomRow;
            public byte[] LeftCol;
            public byte[] RightCol;
        }

        [Test]
        public void T_ART_01_ArtFoldersContainOnlySpecFilesAndZeroLegacyRegionArt()
        {
            // T-ART-01 (F-01, RC-2, ART-018, ART-019, ART-020)
            Assert.That(Directory.Exists(RetiredValleyArtDirectory), Is.False, "Retired Valley folder must not exist.");
            Assert.That(File.Exists(RetiredValleyArtDirectory + ".meta"), Is.False, "Retired Valley .meta must not exist.");

            // Zero legacy art009..art017 files anywhere under Assets/.
            foreach (string filePath in Directory.EnumerateFiles("Assets", "*", SearchOption.AllDirectories))
            {
                string fileName = Path.GetFileName(filePath);
                for (int n = 9; n <= 17; n++)
                {
                    string prefix = string.Format(CultureInfo.InvariantCulture, "art{0:D3}", n);
                    Assert.That(
                        fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase),
                        Is.False,
                        $"Legacy v0.2.0 file must not exist under Assets/: {filePath}");
                }
            }

            // World folder: exact 8 ART-018 mist files + their .meta files.
            AssertFolderHasAllowedFiles(
                WorldArtDirectory,
                GetExpectedMistFileNames(),
                requireAllAllowedPresent: true);

            // Ground folder: only ground_region_000..008.png + .meta, no subfolders.
            AssertFolderHasAllowedFiles(
                GroundArtDirectory,
                GetExpectedRegionFileNames("ground_region_00", ".png"),
                requireAllAllowedPresent: false);

            // Occluders folder: only occluders_region_000..008.png + .meta, no subfolders.
            AssertFolderHasAllowedFiles(
                OccludersArtDirectory,
                GetExpectedRegionFileNames("occluders_region_00", ".png"),
                requireAllAllowedPresent: false);
        }

        [Test]
        public void T_ART_02_AllPresentPngHeadersSizesAndTextureImportersMatchSpec()
        {
            // T-ART-02 (F-01, F-05, EC-4, RC-2, ART-018, ART-019, ART-020)
            for (int i = 0; i < ExpectedMistSpecs.Length; i++)
            {
                (string fileName, int width, int height) = ExpectedMistSpecs[i];
                string assetPath = WorldArtDirectory + "/" + fileName;
                Assert.That(File.Exists(assetPath), Is.True, $"Missing ART-018 file: {assetPath}");

                PngInfo png = ValidatePngHeaderAndSize(assetPath, width, height, expectedColorType: 2, allowTrns: false);
                Assert.That(png.Width, Is.EqualTo(width));
                AssertCommonImporter(assetPath, maxTextureSize: 16384, alphaIsTransparency: false);
                AssertSpriteImporter(assetPath, expectedPpu: 200f);
            }

            WorldData shipped = WorldData.Shipped;
            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                RegionData region = shipped.Regions[r];
                string groundPath = GroundArtDirectory + "/" + region.GroundResource + ".png";
                if (File.Exists(groundPath))
                {
                    ValidatePngHeaderAndSize(
                        groundPath,
                        GroundWidthPx,
                        GroundHeightPx,
                        expectedColorType: 2,
                        allowTrns: false);
                    AssertCommonImporter(groundPath, maxTextureSize: 8192, alphaIsTransparency: false);
                    AssertSpriteImporter(groundPath, expectedPpu: 320f);
                }

                string atlasPath = OccludersArtDirectory + "/" + region.OccluderAtlasResource + ".png";
                if (File.Exists(atlasPath))
                {
                    PngInfo atlasPng = ReadPng(atlasPath, decodePixels: false);
                    AssertPngCommonHeader(atlasPath, atlasPng, expectedColorType: 6, allowTrns: true);
                    AssertFileSizeUnderCap(atlasPath);
                    if (region.Derived)
                    {
                        Assert.That(atlasPng.Width, Is.EqualTo(region.AtlasWidthPx), atlasPath);
                        Assert.That(atlasPng.Height, Is.EqualTo(region.AtlasHeightPx), atlasPath);
                    }
                    else
                    {
                        Assert.That(IsValidAtlasDimensions(atlasPng.Width, atlasPng.Height), Is.True, atlasPath);
                    }

                    AssertCommonImporter(atlasPath, maxTextureSize: 8192, alphaIsTransparency: true);
                    var importer = AssetImporter.GetAtPath(atlasPath) as TextureImporter;
                    Assert.That(importer, Is.Not.Null, atlasPath);
                    Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.Default), atlasPath);
                }
            }
        }

        [Test]
        public void T_ART_03_PixelContractsGroundSeamsFordContrastMistJoinsAndAtlasesHold()
        {
            // T-ART-03 (F-03, F-04, EC-5, EC-9, RC-2, RC-3, RC-6, RC-7)
            CheckMistJoins();

            WorldData shipped = WorldData.Shipped;
            var groundEdgesByRegion = new Dictionary<int, GroundEdges>();
            var fordFailures = new List<string>();
            var atlasFailures = new List<string>();

            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                RegionData region = shipped.Regions[r];
                string groundPath = GroundArtDirectory + "/" + region.GroundResource + ".png";
                if (File.Exists(groundPath))
                {
                    PngInfo groundPng = ReadPng(groundPath, decodePixels: true);
                    Assert.That(groundPng.ColorType, Is.EqualTo(2), groundPath);
                    Assert.That(groundPng.InterlaceMethod, Is.EqualTo(0), groundPath);
                    Assert.That(groundPng.HasTransparencyChunk, Is.False, $"{groundPath} must not contain tRNS.");
                    Assert.That(groundPng.Width, Is.EqualTo(GroundWidthPx), groundPath);
                    Assert.That(groundPng.Height, Is.EqualTo(GroundHeightPx), groundPath);

                    groundEdgesByRegion[r] = ExtractRgbEdges(groundPng);

                    if (region.Derived)
                    {
                        CheckRegionFordContrast(region, groundPng, fordFailures);
                    }
                }

                string atlasPath = OccludersArtDirectory + "/" + region.OccluderAtlasResource + ".png";
                if (region.Derived && File.Exists(atlasPath))
                {
                    PngInfo atlasPng = ReadPng(atlasPath, decodePixels: true);
                    Assert.That(atlasPng.ColorType, Is.EqualTo(6), atlasPath);
                    Assert.That(atlasPng.InterlaceMethod, Is.EqualTo(0), atlasPath);
                    Assert.That(atlasPng.Width, Is.EqualTo(region.AtlasWidthPx), atlasPath);
                    Assert.That(atlasPng.Height, Is.EqualTo(region.AtlasHeightPx), atlasPath);

                    CheckRegionAtlasPixels(region, atlasPng, atlasFailures);
                }
            }

            var seamFailures = new List<string>();
            for (int i = 0; i < InternalSeamSpecs.Length; i++)
            {
                (int regA, int regB, bool horizontal, string label) = InternalSeamSpecs[i];
                if (!groundEdgesByRegion.TryGetValue(regA, out GroundEdges edgesA)
                    || !groundEdgesByRegion.TryGetValue(regB, out GroundEdges edgesB))
                {
                    continue;
                }

                byte[] lineA = horizontal ? edgesA.RightCol : edgesA.BottomRow;
                byte[] lineB = horizontal ? edgesB.LeftCol : edgesB.TopRow;
                int expectedPixels = horizontal ? GroundHeightPx : GroundWidthPx;
                double meanDiff = ComputeMeanChannelDiff(lineA, lineB, expectedPixels);
                if (meanDiff > MaxJoinMeanChannelDiff)
                {
                    seamFailures.Add(
                        string.Format(
                            CultureInfo.InvariantCulture,
                            "{0}: mean channel diff {1:F4} exceeds {2:F1}",
                            label,
                            meanDiff,
                            MaxJoinMeanChannelDiff));
                }
            }

            Assert.That(seamFailures, Is.Empty, string.Join("\n", seamFailures));
            Assert.That(fordFailures, Is.Empty, string.Join("\n", fordFailures));
            Assert.That(atlasFailures, Is.Empty, string.Join("\n", atlasFailures));
        }

        [Test]
        public void T_ART_05_ShippedDerivedRegionsMatchPresentArtFilesOneToOne()
        {
            // T-ART-05 (ART-018, ART-019, ART-020)
            for (int i = 0; i < ExpectedMistSpecs.Length; i++)
            {
                string mistPath = WorldArtDirectory + "/" + ExpectedMistSpecs[i].FileName;
                Assert.That(File.Exists(mistPath), Is.True, $"Missing required ART-018 mist file: {mistPath}");
            }

            WorldData shipped = WorldData.Shipped;
            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                RegionData region = shipped.Regions[r];
                string groundPath = GroundArtDirectory + "/" + region.GroundResource + ".png";
                string atlasPath = OccludersArtDirectory + "/" + region.OccluderAtlasResource + ".png";

                Assert.That(
                    File.Exists(groundPath),
                    Is.EqualTo(region.Derived),
                    $"Ground plate parity mismatch for REGION_{r:D3} (Derived={region.Derived}): {groundPath}");
                Assert.That(
                    File.Exists(atlasPath),
                    Is.EqualTo(region.Derived),
                    $"Occluder atlas parity mismatch for REGION_{r:D3} (Derived={region.Derived}): {atlasPath}");
            }
        }

        private static void CheckMistJoins()
        {
            var mistEdges = new Dictionary<string, GroundEdges>(StringComparer.Ordinal);
            for (int i = 0; i < ExpectedMistSpecs.Length; i++)
            {
                string fileName = ExpectedMistSpecs[i].FileName;
                string path = WorldArtDirectory + "/" + fileName;
                PngInfo png = ReadPng(path, decodePixels: true);
                Assert.That(png.ColorType, Is.EqualTo(2), path);
                Assert.That(png.InterlaceMethod, Is.EqualTo(0), path);
                Assert.That(png.HasTransparencyChunk, Is.False, $"{path} must not contain tRNS.");
                mistEdges[fileName] = ExtractRgbEdges(png);
            }

            (string NameA, EdgeSide SideA, string NameB, EdgeSide SideB, int Length, string Label)[] joins =
            {
                ("art018_mist_nw.png", EdgeSide.Right, "art018_mist_north.png", EdgeSide.Left, 320, "NW R -> North L"),
                ("art018_mist_north.png", EdgeSide.Right, "art018_mist_ne.png", EdgeSide.Left, 320, "North R -> NE L"),
                ("art018_mist_ne.png", EdgeSide.Bottom, "art018_mist_east.png", EdgeSide.Top, 320, "NE B -> East T"),
                ("art018_mist_east.png", EdgeSide.Bottom, "art018_mist_se.png", EdgeSide.Top, 320, "East B -> SE T"),
                ("art018_mist_se.png", EdgeSide.Left, "art018_mist_south.png", EdgeSide.Right, 320, "SE L -> South R"),
                ("art018_mist_south.png", EdgeSide.Left, "art018_mist_sw.png", EdgeSide.Right, 320, "South L -> SW R"),
                ("art018_mist_sw.png", EdgeSide.Top, "art018_mist_west.png", EdgeSide.Bottom, 320, "SW T -> West B"),
                ("art018_mist_west.png", EdgeSide.Top, "art018_mist_nw.png", EdgeSide.Bottom, 320, "West T -> NW B"),
            };

            var failures = new List<string>();
            for (int i = 0; i < joins.Length; i++)
            {
                var j = joins[i];
                byte[] stripA = GetEdgeStrip(mistEdges[j.NameA], j.SideA);
                byte[] stripB = GetEdgeStrip(mistEdges[j.NameB], j.SideB);

                double diff = ComputeMeanChannelDiff(stripA, stripB, j.Length);
                if (diff > MaxJoinMeanChannelDiff)
                {
                    failures.Add(string.Format(CultureInfo.InvariantCulture, "{0}: diff {1:F4} > {2:F1}", j.Label, diff, MaxJoinMeanChannelDiff));
                }
            }

            Assert.That(failures, Is.Empty, string.Join("\n", failures));
        }

        private static byte[] GetEdgeStrip(GroundEdges edges, EdgeSide side)
        {
            switch (side)
            {
                case EdgeSide.Top:
                    return edges.TopRow;
                case EdgeSide.Bottom:
                    return edges.BottomRow;
                case EdgeSide.Left:
                    return edges.LeftCol;
                case EdgeSide.Right:
                    return edges.RightCol;
                default:
                    throw new ArgumentOutOfRangeException(nameof(side));
            }
        }

        private static void CheckRegionFordContrast(RegionData region, PngInfo groundPng, List<string> failures)
        {
            if (region.Probes == null || region.Probes.Length == 0)
            {
                return;
            }

            var probesByLabel = new Dictionary<string, MovementProbe>(StringComparer.Ordinal);
            for (int i = 0; i < region.Probes.Length; i++)
            {
                MovementProbe probe = region.Probes[i];
                if (!string.IsNullOrEmpty(probe.Label))
                {
                    probesByLabel[probe.Label] = probe;
                }
            }

            for (int n = 1; n <= 5; n++)
            {
                string passLabel = string.Format(CultureInfo.InvariantCulture, "ford_f{0}_pass", n);
                string deepLabel = string.Format(CultureInfo.InvariantCulture, "ford_f{0}_deep", n);
                bool hasPass = probesByLabel.TryGetValue(passLabel, out MovementProbe passProbe);
                bool hasDeep = probesByLabel.TryGetValue(deepLabel, out MovementProbe deepProbe);
                if (!hasPass && !hasDeep)
                {
                    continue;
                }

                if (!hasPass || !hasDeep)
                {
                    failures.Add($"REGION_{region.RegionIndex:D3}: incomplete ford probe pair for F{n}.");
                    continue;
                }

                double passLum = ComputePatchRec709Luminance(region.RegionIndex, groundPng, passProbe);
                double deepLum = ComputePatchRec709Luminance(region.RegionIndex, groundPng, deepProbe);
                if (deepLum <= 0.0 || passLum < deepLum * MinFordLuminanceRatio)
                {
                    failures.Add(
                        string.Format(
                            CultureInfo.InvariantCulture,
                            "REGION_{0:D3} F{1}: passLum={2:F2} < 1.15 * deepLum={3:F2}",
                            region.RegionIndex,
                            n,
                            passLum,
                            deepLum));
                }
            }
        }

        private static double ComputePatchRec709Luminance(int regionIndex, PngInfo groundPng, in MovementProbe probe)
        {
            RectCu rect = WorldData.RegionRect(regionIndex);
            float midX = (probe.Ax + probe.Bx) * 0.5f;
            float midY = (probe.Ay + probe.By) * 0.5f;

            int centerPx = (int)Math.Round((midX - rect.MinX) * WorldScale.PixelsPerCu);
            int centerPy = (int)Math.Round((rect.MaxY - midY) * WorldScale.PixelsPerCu);

            int half = FordSampleSizePx / 2;
            int x0 = Math.Clamp(centerPx - half, 0, groundPng.Width - FordSampleSizePx);
            int y0 = Math.Clamp(centerPy - half, 0, groundPng.Height - FordSampleSizePx);

            double sum = 0.0;
            int stride = groundPng.Width * 3;
            for (int y = y0; y < y0 + FordSampleSizePx; y++)
            {
                int rowOffset = y * stride;
                for (int x = x0; x < x0 + FordSampleSizePx; x++)
                {
                    int idx = rowOffset + (x * 3);
                    double r = groundPng.Pixels[idx];
                    double g = groundPng.Pixels[idx + 1];
                    double b = groundPng.Pixels[idx + 2];
                    sum += (0.2126 * r) + (0.7152 * g) + (0.0722 * b);
                }
            }

            return sum / (FordSampleSizePx * FordSampleSizePx);
        }

        private static void CheckRegionAtlasPixels(RegionData region, PngInfo atlasPng, List<string> failures)
        {
            if (region.Occluders == null)
            {
                return;
            }

            for (int i = 0; i < region.Occluders.Length; i++)
            {
                OccluderDef occ = region.Occluders[i];
                CheckCutoutBorderAndOpacity(region.RegionIndex, occ.Id, "BaseCutout", occ.BaseCutout, atlasPng, failures);
                CheckBaseAnchorContact(region.RegionIndex, occ, atlasPng, failures);

                if (occ.HasCanopy)
                {
                    CheckCutoutBorderAndOpacity(region.RegionIndex, occ.Id, "CanopyCutout", occ.CanopyCutout, atlasPng, failures);
                    CheckCanopyInsideFadeRect(region.RegionIndex, occ, atlasPng, failures);
                }
            }
        }

        private static void CheckCutoutBorderAndOpacity(
            int regionIndex,
            string occId,
            string label,
            in AtlasCutout cutout,
            PngInfo atlasPng,
            List<string> failures)
        {
            int stride = atlasPng.Width * 4;
            bool hasOpaque = false;

            for (int ly = 0; ly < cutout.HeightPx; ly++)
            {
                int pngY = atlasPng.Height - 1 - (cutout.AtlasY + ly);
                int rowOffset = pngY * stride;
                bool isBorderY = ly < CutoutTransparentBorderPx || ly >= cutout.HeightPx - CutoutTransparentBorderPx;

                for (int lx = 0; lx < cutout.WidthPx; lx++)
                {
                    int pngX = cutout.AtlasX + lx;
                    byte alpha = atlasPng.Pixels[rowOffset + (pngX * 4) + 3];
                    bool isBorder = isBorderY || lx < CutoutTransparentBorderPx || lx >= cutout.WidthPx - CutoutTransparentBorderPx;

                    if (isBorder)
                    {
                        if (alpha != 0)
                        {
                            failures.Add($"REGION_{regionIndex:D3} {occId} {label}: non-zero alpha ({alpha}) in 4-px border at ({lx}, {ly}).");
                            return;
                        }
                    }
                    else if (alpha >= MinOpaqueInteriorAlpha)
                    {
                        hasOpaque = true;
                    }
                }
            }

            if (!hasOpaque)
            {
                failures.Add($"REGION_{regionIndex:D3} {occId} {label}: no opaque pixel (alpha >= {MinOpaqueInteriorAlpha}) in interior.");
            }
        }

        private static void CheckBaseAnchorContact(int regionIndex, in OccluderDef occ, PngInfo atlasPng, List<string> failures)
        {
            AtlasCutout c = occ.BaseCutout;
            int stride = atlasPng.Width * 4;
            float minDistPx = float.MaxValue;

            for (int ly = 0; ly < c.HeightPx; ly++)
            {
                int pngY = atlasPng.Height - 1 - (c.AtlasY + ly);
                int rowOffset = pngY * stride;
                float wy = c.WorldMinY + ((ly + 0.5f) / WorldScale.PixelsPerCu);

                for (int lx = 0; lx < c.WidthPx; lx++)
                {
                    int pngX = c.AtlasX + lx;
                    byte alpha = atlasPng.Pixels[rowOffset + (pngX * 4) + 3];
                    if (alpha < MinVisualObstructionAlpha)
                    {
                        continue;
                    }

                    float wx = c.WorldMinX + ((lx + 0.5f) / WorldScale.PixelsPerCu);
                    float dxPx = (wx - occ.AnchorX) * WorldScale.PixelsPerCu;
                    float dyPx = (wy - occ.AnchorY) * WorldScale.PixelsPerCu;
                    float distPx = MathF.Sqrt((dxPx * dxPx) + (dyPx * dyPx));
                    if (distPx < minDistPx)
                    {
                        minDistPx = distPx;
                        if (minDistPx <= MaxAnchorContactPx)
                        {
                            return;
                        }
                    }
                }
            }

            failures.Add(
                string.Format(
                    CultureInfo.InvariantCulture,
                    "REGION_{0:D3} {1}: BaseCutout nearest alpha>=128 pixel is {2:F2} px from anchor (> {3} px).",
                    regionIndex,
                    occ.Id,
                    minDistPx,
                    MaxAnchorContactPx));
        }

        private static void CheckCanopyInsideFadeRect(int regionIndex, in OccluderDef occ, PngInfo atlasPng, List<string> failures)
        {
            AtlasCutout c = occ.CanopyCutout;
            RectCu fadeRect = occ.FadeRect;
            int stride = atlasPng.Width * 4;

            for (int ly = 0; ly < c.HeightPx; ly++)
            {
                int pngY = atlasPng.Height - 1 - (c.AtlasY + ly);
                int rowOffset = pngY * stride;
                float wy = c.WorldMinY + ((ly + 0.5f) / WorldScale.PixelsPerCu);

                for (int lx = 0; lx < c.WidthPx; lx++)
                {
                    int pngX = c.AtlasX + lx;
                    byte alpha = atlasPng.Pixels[rowOffset + (pngX * 4) + 3];
                    if (alpha < MinVisualObstructionAlpha)
                    {
                        continue;
                    }

                    float wx = c.WorldMinX + ((lx + 0.5f) / WorldScale.PixelsPerCu);
                    if (wx < fadeRect.MinX - FadeRectToleranceCu
                        || wx > fadeRect.MaxX + FadeRectToleranceCu
                        || wy < fadeRect.MinY - FadeRectToleranceCu
                        || wy > fadeRect.MaxY + FadeRectToleranceCu)
                    {
                        failures.Add(
                            string.Format(
                                CultureInfo.InvariantCulture,
                                "REGION_{0:D3} {1}: CanopyCutout pixel ({2:F2}, {3:F2}) with alpha={4} lies outside FadeRect.",
                                regionIndex,
                                occ.Id,
                                wx,
                                wy,
                                alpha));
                        return;
                    }
                }
            }
        }

        private static void AssertFolderHasAllowedFiles(
            string directoryPath,
            HashSet<string> allowedPngNames,
            bool requireAllAllowedPresent)
        {
            Assert.That(Directory.Exists(directoryPath), Is.True, $"Missing directory: {directoryPath}");
            Assert.That(Directory.GetDirectories(directoryPath), Is.Empty, $"Subfolders not allowed in {directoryPath}");

            string[] files = Directory.GetFiles(directoryPath);
            var pngNames = new HashSet<string>(StringComparer.Ordinal);
            var metaNames = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < files.Length; i++)
            {
                string fileName = Path.GetFileName(files[i]);
                if (fileName.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                {
                    metaNames.Add(fileName);
                }
                else
                {
                    Assert.That(
                        allowedPngNames.Contains(fileName),
                        Is.True,
                        $"Unexpected file in {directoryPath}: {fileName}");
                    pngNames.Add(fileName);
                }
            }

            if (requireAllAllowedPresent)
            {
                Assert.That(pngNames, Is.EquivalentTo(allowedPngNames), $"Missing required file(s) in {directoryPath}");
            }

            var expectedMetas = new HashSet<string>(StringComparer.Ordinal);
            foreach (string pngName in pngNames)
            {
                expectedMetas.Add(pngName + ".meta");
            }

            Assert.That(metaNames, Is.EquivalentTo(expectedMetas), $"Meta parity mismatch in {directoryPath}");
        }

        private static HashSet<string> GetExpectedMistFileNames()
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < ExpectedMistSpecs.Length; i++)
            {
                names.Add(ExpectedMistSpecs[i].FileName);
            }

            return names;
        }

        private static HashSet<string> GetExpectedRegionFileNames(string prefix, string extension)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < WorldData.RegionCount; i++)
            {
                names.Add(prefix + i.ToString(CultureInfo.InvariantCulture) + extension);
            }

            return names;
        }

        private static PngInfo ValidatePngHeaderAndSize(
            string assetPath,
            int expectedWidth,
            int expectedHeight,
            byte expectedColorType,
            bool allowTrns)
        {
            AssertFileSizeUnderCap(assetPath);
            PngInfo png = ReadPng(assetPath, decodePixels: false);
            AssertPngCommonHeader(assetPath, png, expectedColorType, allowTrns);
            Assert.That(png.Width, Is.EqualTo(expectedWidth), $"{assetPath} width mismatch.");
            Assert.That(png.Height, Is.EqualTo(expectedHeight), $"{assetPath} height mismatch.");
            return png;
        }

        private static void AssertFileSizeUnderCap(string assetPath)
        {
            long byteLength = new FileInfo(assetPath).Length;
            Assert.That(byteLength, Is.LessThanOrEqualTo(MaxPngBytes), $"{assetPath} exceeds 48 MiB cap.");
        }

        private static void AssertPngCommonHeader(string assetPath, PngInfo png, byte expectedColorType, bool allowTrns)
        {
            Assert.That(png.BitDepth, Is.EqualTo(ExpectedBitDepth), $"{assetPath} bit depth mismatch.");
            Assert.That(png.ColorType, Is.EqualTo(expectedColorType), $"{assetPath} colorType mismatch.");
            Assert.That(png.CompressionMethod, Is.EqualTo(0), $"{assetPath} compression method mismatch.");
            Assert.That(png.FilterMethod, Is.EqualTo(0), $"{assetPath} filter method mismatch.");
            Assert.That(png.InterlaceMethod, Is.EqualTo(0), $"{assetPath} must be non-interlaced.");
            if (!allowTrns)
            {
                Assert.That(png.HasTransparencyChunk, Is.False, $"{assetPath} must not contain a tRNS chunk.");
            }
        }

        private static bool IsValidAtlasDimensions(int width, int height)
        {
            return (width == 2048 && height == 2048)
                || (width == 4096 && height == 2048)
                || (width == 4096 && height == 4096)
                || (width == 8192 && height == 4096);
        }

        private static void AssertCommonImporter(string assetPath, int maxTextureSize, bool alphaIsTransparency)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            Assert.That(importer, Is.Not.Null, $"Expected TextureImporter for {assetPath}.");
            Assert.That(importer.sRGBTexture, Is.True, assetPath);
            Assert.That(importer.alphaIsTransparency, Is.EqualTo(alphaIsTransparency), assetPath);
            Assert.That(importer.mipmapEnabled, Is.True, assetPath);
            Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Trilinear), assetPath);
            Assert.That(importer.wrapMode, Is.EqualTo(TextureWrapMode.Clamp), assetPath);
            Assert.That(importer.maxTextureSize, Is.EqualTo(maxTextureSize), assetPath);
            Assert.That(importer.GetDefaultPlatformTextureSettings().maxTextureSize, Is.EqualTo(maxTextureSize), assetPath);
            Assert.That(importer.GetPlatformTextureSettings("Standalone").overridden, Is.False, assetPath);
            Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.CompressedHQ), assetPath);
            Assert.That(importer.crunchedCompression, Is.False, assetPath);
            Assert.That(importer.isReadable, Is.False, assetPath);
        }

        private static void AssertSpriteImporter(string assetPath, float expectedPpu)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            Assert.That(importer, Is.Not.Null, assetPath);
            Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.Sprite), assetPath);
            Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), assetPath);
            Assert.That(importer.spritePixelsPerUnit, Is.EqualTo(expectedPpu).Within(0.0001f), assetPath);

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            Assert.That(settings.spriteMeshType, Is.EqualTo(SpriteMeshType.FullRect), assetPath);
            Assert.That(settings.spritePivot.x, Is.EqualTo(0.5f).Within(0.0001f), assetPath);
            Assert.That(settings.spritePivot.y, Is.EqualTo(0.5f).Within(0.0001f), assetPath);
        }

        private static GroundEdges ExtractRgbEdges(PngInfo png)
        {
            int stride = png.Width * 3;
            var edges = new GroundEdges
            {
                TopRow = new byte[stride],
                BottomRow = new byte[stride],
                LeftCol = new byte[png.Height * 3],
                RightCol = new byte[png.Height * 3],
            };

            Buffer.BlockCopy(png.Pixels, 0, edges.TopRow, 0, stride);
            Buffer.BlockCopy(png.Pixels, (png.Height - 1) * stride, edges.BottomRow, 0, stride);

            for (int y = 0; y < png.Height; y++)
            {
                int rowOffset = y * stride;
                int colOffset = y * 3;
                edges.LeftCol[colOffset] = png.Pixels[rowOffset];
                edges.LeftCol[colOffset + 1] = png.Pixels[rowOffset + 1];
                edges.LeftCol[colOffset + 2] = png.Pixels[rowOffset + 2];

                int rightIdx = rowOffset + stride - 3;
                edges.RightCol[colOffset] = png.Pixels[rightIdx];
                edges.RightCol[colOffset + 1] = png.Pixels[rightIdx + 1];
                edges.RightCol[colOffset + 2] = png.Pixels[rightIdx + 2];
            }

            return edges;
        }

        private static double ComputeMeanChannelDiff(byte[] a, byte[] b, int pixelCount)
        {
            int channelCount = pixelCount * 3;
            Assert.That(a.Length, Is.EqualTo(channelCount));
            Assert.That(b.Length, Is.EqualTo(channelCount));

            long diffSum = 0;
            for (int i = 0; i < channelCount; i++)
            {
                diffSum += Math.Abs(a[i] - b[i]);
            }

            return (double)diffSum / channelCount;
        }

        private static PngInfo ReadPng(string path, bool decodePixels)
        {
            using FileStream fs = File.OpenRead(path);
            using var reader = new BinaryReader(fs);

            byte[] sig = reader.ReadBytes(8);
            Assert.That(sig, Is.EqualTo(PngSignature), $"Invalid PNG signature: {path}");

            var info = new PngInfo();
            MemoryStream idatStream = decodePixels ? new MemoryStream() : null;
            bool seenIhdr = false;

            try
            {
                while (fs.Position < fs.Length)
                {
                    int chunkLen = ReadInt32BigEndian(reader);
                    string chunkType = Encoding.ASCII.GetString(reader.ReadBytes(4));

                    if (chunkType == "IHDR")
                    {
                        Assert.That(chunkLen, Is.EqualTo(13), $"Invalid IHDR length in {path}");
                        info.Width = ReadInt32BigEndian(reader);
                        info.Height = ReadInt32BigEndian(reader);
                        info.BitDepth = reader.ReadByte();
                        info.ColorType = reader.ReadByte();
                        info.CompressionMethod = reader.ReadByte();
                        info.FilterMethod = reader.ReadByte();
                        info.InterlaceMethod = reader.ReadByte();
                        seenIhdr = true;
                        reader.ReadUInt32(); // CRC
                    }
                    else if (chunkType == "tRNS")
                    {
                        info.HasTransparencyChunk = true;
                        fs.Seek(chunkLen + 4L, SeekOrigin.Current);
                    }
                    else if (chunkType == "IDAT" && decodePixels)
                    {
                        byte[] data = reader.ReadBytes(chunkLen);
                        idatStream.Write(data, 0, data.Length);
                        reader.ReadUInt32(); // CRC
                    }
                    else if (chunkType == "IEND")
                    {
                        fs.Seek(chunkLen + 4L, SeekOrigin.Current);
                        break;
                    }
                    else
                    {
                        fs.Seek(chunkLen + 4L, SeekOrigin.Current);
                    }
                }

                Assert.That(seenIhdr, Is.True, $"Missing IHDR in {path}");
                Assert.That(info.BitDepth, Is.EqualTo(ExpectedBitDepth), $"Unexpected PNG bit depth {info.BitDepth} in {path}");
                Assert.That(info.InterlaceMethod, Is.EqualTo(0), $"Unexpected interlaced PNG (method {info.InterlaceMethod}) in {path}");
                Assert.That(info.ColorType == 2 || info.ColorType == 6, Is.True, $"Unexpected PNG color type {info.ColorType} in {path}");

                if (decodePixels)
                {
                    int bpp = info.ColorType == 6 ? 4 : 3;
                    idatStream.Position = 0;
                    int cmf = idatStream.ReadByte();
                    int flg = idatStream.ReadByte();
                    Assert.That(cmf & 0x0F, Is.EqualTo(8), $"Invalid zlib CM in {path}");
                    Assert.That(((cmf << 8) | flg) % 31, Is.EqualTo(0), $"Invalid zlib header check in {path}");

                    int stride = info.Width * bpp;
                    var pixels = new byte[info.Height * stride];
                    var rawRow = new byte[stride];
                    var prevRow = new byte[stride];
                    var currRow = new byte[stride];

                    using var deflate = new DeflateStream(idatStream, CompressionMode.Decompress, leaveOpen: true);
                    for (int y = 0; y < info.Height; y++)
                    {
                        int filter = deflate.ReadByte();
                        Assert.That(filter, Is.InRange(0, 4), $"Unsupported PNG filter {filter} in {path}");
                        ReadExact(deflate, rawRow, 0, stride);

                        UnfilterRow(filter, rawRow, prevRow, currRow, bpp, stride);
                        Buffer.BlockCopy(currRow, 0, pixels, y * stride, stride);

                        byte[] swap = prevRow;
                        prevRow = currRow;
                        currRow = swap;
                    }

                    info.Pixels = pixels;
                }

                return info;
            }
            finally
            {
                idatStream?.Dispose();
            }
        }

        private static void UnfilterRow(
            int filter,
            byte[] raw,
            byte[] prev,
            byte[] curr,
            int bpp,
            int stride)
        {
            switch (filter)
            {
                case 0:
                    Buffer.BlockCopy(raw, 0, curr, 0, stride);
                    break;
                case 1:
                    for (int i = 0; i < stride; i++)
                    {
                        byte left = i >= bpp ? curr[i - bpp] : (byte)0;
                        curr[i] = (byte)(raw[i] + left);
                    }
                    break;
                case 2:
                    for (int i = 0; i < stride; i++)
                    {
                        curr[i] = (byte)(raw[i] + prev[i]);
                    }
                    break;
                case 3:
                    for (int i = 0; i < stride; i++)
                    {
                        int left = i >= bpp ? curr[i - bpp] : 0;
                        int up = prev[i];
                        curr[i] = (byte)(raw[i] + ((left + up) >> 1));
                    }
                    break;
                case 4:
                    for (int i = 0; i < stride; i++)
                    {
                        byte left = i >= bpp ? curr[i - bpp] : (byte)0;
                        byte up = prev[i];
                        byte upLeft = i >= bpp ? prev[i - bpp] : (byte)0;
                        curr[i] = (byte)(raw[i] + PaethPredictor(left, up, upLeft));
                    }
                    break;
            }
        }

        private static byte PaethPredictor(byte a, byte b, byte c)
        {
            int p = a + b - c;
            int pa = Math.Abs(p - a);
            int pb = Math.Abs(p - b);
            int pc = Math.Abs(p - c);
            if (pa <= pb && pa <= pc)
            {
                return a;
            }

            return pb <= pc ? b : c;
        }

        private static void ReadExact(Stream stream, byte[] buffer, int offset, int count)
        {
            int totalRead = 0;
            while (totalRead < count)
            {
                int read = stream.Read(buffer, offset + totalRead, count - totalRead);
                if (read <= 0)
                {
                    throw new EndOfStreamException("Unexpected end of PNG IDAT stream.");
                }

                totalRead += read;
            }
        }

        private static int ReadInt32BigEndian(BinaryReader reader)
        {
            byte[] bytes = reader.ReadBytes(4);
            return (bytes[0] << 24) | (bytes[1] << 16) | (bytes[2] << 8) | bytes[3];
        }
    }
}
