using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Murim.Tests.Editor.Art
{
    [Category("Art")]
    public sealed class ArtValidationTests
    {
        private const string WorldArtDirectory = "Assets/Resources/Art/World";
        private const string RetiredValleyArtDirectory = "Assets/Resources/Art/Valley";
        private const int ExpectedBitDepth = 8;
        private const long MaxPngBytes = 33554432L;
        private const double MaxJoinMeanChannelDiff = 16.0;

        private static readonly byte[] PngSignature = { 137, 80, 78, 71, 13, 10, 26, 10 };

        private readonly struct ExpectedPngSpec
        {
            public readonly string FileName;
            public readonly int Width;
            public readonly int Height;

            public ExpectedPngSpec(string fileName, int width, int height)
            {
                FileName = fileName;
                Width = width;
                Height = height;
            }
        }

        private static readonly ExpectedPngSpec[] ExpectedPngSpecs =
        {
            new ExpectedPngSpec("art009_region_000.png", 3840, 2160),
            new ExpectedPngSpec("art010_region_001.png", 3840, 2160),
            new ExpectedPngSpec("art011_region_002.png", 3840, 2160),
            new ExpectedPngSpec("art012_region_003.png", 3840, 2160),
            new ExpectedPngSpec("art013_region_004.png", 3840, 2160),
            new ExpectedPngSpec("art014_region_005.png", 3840, 2160),
            new ExpectedPngSpec("art015_region_006.png", 3840, 2160),
            new ExpectedPngSpec("art016_region_007.png", 3840, 2160),
            new ExpectedPngSpec("art017_region_008.png", 3840, 2160),
            new ExpectedPngSpec("art018_mist_east.png", 320, 6480),
            new ExpectedPngSpec("art018_mist_ne.png", 320, 320),
            new ExpectedPngSpec("art018_mist_north.png", 11520, 320),
            new ExpectedPngSpec("art018_mist_nw.png", 320, 320),
            new ExpectedPngSpec("art018_mist_se.png", 320, 320),
            new ExpectedPngSpec("art018_mist_south.png", 11520, 320),
            new ExpectedPngSpec("art018_mist_sw.png", 320, 320),
            new ExpectedPngSpec("art018_mist_west.png", 320, 6480),
        };

        private sealed class PngEdges
        {
            public int Width;
            public int Height;
            public byte BitDepth;
            public byte ColorType;
            public byte CompressionMethod;
            public byte FilterMethod;
            public byte InterlaceMethod;
            public bool HasTransparencyChunk;
            public byte[] TopRow;
            public byte[] BottomRow;
            public byte[] LeftCol;
            public byte[] RightCol;
        }

        [Test]
        public void T_ART_01_WorldFolderContainsOnlyThe17SpecPngsAndMetasAndValleyDoesNotExist()
        {
            // T-ART-01
            Assert.That(
                Directory.Exists(RetiredValleyArtDirectory),
                Is.False,
                "Retired v0.1.0 Valley art directory must not exist.");
            Assert.That(
                File.Exists(RetiredValleyArtDirectory + ".meta"),
                Is.False,
                "Retired v0.1.0 Valley art directory .meta must not exist.");

            Assert.That(Directory.Exists(WorldArtDirectory), Is.True, "World art directory is missing.");
            Assert.That(
                Directory.GetDirectories(WorldArtDirectory),
                Is.Empty,
                "World art directory must not contain subdirectories.");

            string[] allFiles = Directory.GetFiles(WorldArtDirectory);
            var assetFiles = new List<string>();
            var metaFiles = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < allFiles.Length; i++)
            {
                string fileName = Path.GetFileName(allFiles[i]);
                if (fileName.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                {
                    metaFiles.Add(fileName);
                }
                else
                {
                    assetFiles.Add(fileName);
                }
            }

            var expectedNames = new string[ExpectedPngSpecs.Length];
            var expectedMetas = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < ExpectedPngSpecs.Length; i++)
            {
                expectedNames[i] = ExpectedPngSpecs[i].FileName;
                expectedMetas.Add(ExpectedPngSpecs[i].FileName + ".meta");
            }

            Array.Sort(expectedNames, StringComparer.Ordinal);
            assetFiles.Sort(StringComparer.Ordinal);
            Assert.That(assetFiles, Is.EqualTo(expectedNames));
            Assert.That(metaFiles, Is.EquivalentTo(expectedMetas));
        }

        [Test]
        public void T_ART_02_All17PngHeadersSizesAndTextureImporterSettingsMatchSpec()
        {
            // T-ART-02
            for (int i = 0; i < ExpectedPngSpecs.Length; i++)
            {
                ExpectedPngSpec spec = ExpectedPngSpecs[i];
                string assetPath = WorldArtDirectory + "/" + spec.FileName;

                Assert.That(File.Exists(assetPath), Is.True, $"Missing art file: {assetPath}");
                long byteLength = new FileInfo(assetPath).Length;
                Assert.That(byteLength, Is.LessThanOrEqualTo(MaxPngBytes), $"{spec.FileName} exceeds 32 MiB.");

                PngEdges png = ReadPngEdges(assetPath, decodeScanlines: false);
                Assert.That(png.Width, Is.EqualTo(spec.Width), $"{spec.FileName} width mismatch.");
                Assert.That(png.Height, Is.EqualTo(spec.Height), $"{spec.FileName} height mismatch.");
                Assert.That(png.BitDepth, Is.EqualTo(ExpectedBitDepth), $"{spec.FileName} bit depth mismatch.");
                Assert.That(png.CompressionMethod, Is.EqualTo(0), $"{spec.FileName} compression method mismatch.");
                Assert.That(png.FilterMethod, Is.EqualTo(0), $"{spec.FileName} filter method mismatch.");
                Assert.That(png.InterlaceMethod, Is.EqualTo(0), $"{spec.FileName} must be non-interlaced.");

                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                Assert.That(importer, Is.Not.Null, $"Expected TextureImporter for {assetPath}.");
                Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.Sprite), spec.FileName);
                Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), spec.FileName);
                Assert.That(importer.spritePixelsPerUnit, Is.EqualTo(200f).Within(0.0001f), spec.FileName);
                Assert.That(importer.sRGBTexture, Is.True, spec.FileName);
                Assert.That(importer.alphaIsTransparency, Is.False, spec.FileName);
                Assert.That(importer.mipmapEnabled, Is.True, spec.FileName);
                Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Trilinear), spec.FileName);
                Assert.That(importer.wrapMode, Is.EqualTo(TextureWrapMode.Clamp), spec.FileName);
                Assert.That(importer.maxTextureSize, Is.EqualTo(16384), spec.FileName);
                Assert.That(
                    importer.GetDefaultPlatformTextureSettings().maxTextureSize,
                    Is.EqualTo(16384),
                    spec.FileName);
                Assert.That(
                    importer.GetPlatformTextureSettings("Standalone").overridden,
                    Is.False,
                    spec.FileName);
                Assert.That(
                    importer.textureCompression,
                    Is.EqualTo(TextureImporterCompression.CompressedHQ),
                    spec.FileName);
                Assert.That(importer.isReadable, Is.False, spec.FileName);
                Assert.That(importer.crunchedCompression, Is.False, spec.FileName);

                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                Assert.That(settings.spriteAlignment, Is.EqualTo((int)SpriteAlignment.Center), spec.FileName);
                Assert.That(settings.spritePivot.x, Is.EqualTo(0.5f).Within(0.0001f), spec.FileName);
                Assert.That(settings.spritePivot.y, Is.EqualTo(0.5f).Within(0.0001f), spec.FileName);
                Assert.That(settings.spriteMeshType, Is.EqualTo(SpriteMeshType.FullRect), spec.FileName);
            }
        }

        [Test]
        public void T_ART_03_All17PngsAreOpaqueRgbAndAll32TouchingJoinsAreContinuous()
        {
            // T-ART-03
            var edgesByName = new Dictionary<string, PngEdges>(StringComparer.Ordinal);
            var formatFailures = new List<string>();

            for (int i = 0; i < ExpectedPngSpecs.Length; i++)
            {
                ExpectedPngSpec spec = ExpectedPngSpecs[i];
                string assetPath = WorldArtDirectory + "/" + spec.FileName;
                PngEdges png = ReadPngEdges(assetPath, decodeScanlines: true);
                edgesByName[spec.FileName] = png;

                if (png.ColorType != 2)
                {
                    formatFailures.Add($"{spec.FileName}: expected RGB (colorType 2), got colorType {png.ColorType}.");
                }

                if (png.InterlaceMethod != 0)
                {
                    formatFailures.Add($"{spec.FileName}: expected non-interlaced (0), got {png.InterlaceMethod}.");
                }

                if (png.HasTransparencyChunk)
                {
                    formatFailures.Add($"{spec.FileName}: must not contain a tRNS chunk.");
                }
            }

            Assert.That(formatFailures, Is.Empty, string.Join("\n", formatFailures));

            var joinFailures = new List<string>();
            int joinCount = 0;

            // 6 horizontal internal region joins (E column -> W column, length 2160)
            CheckEdgeJoin(
                "008 E -> 001 W",
                edgesByName["art017_region_008.png"].RightCol, 0,
                edgesByName["art010_region_001.png"].LeftCol, 0,
                2160,
                joinFailures,
                ref joinCount);
            CheckEdgeJoin(
                "001 E -> 002 W",
                edgesByName["art010_region_001.png"].RightCol, 0,
                edgesByName["art011_region_002.png"].LeftCol, 0,
                2160,
                joinFailures,
                ref joinCount);
            CheckEdgeJoin(
                "007 E -> 000 W",
                edgesByName["art016_region_007.png"].RightCol, 0,
                edgesByName["art009_region_000.png"].LeftCol, 0,
                2160,
                joinFailures,
                ref joinCount);
            CheckEdgeJoin(
                "000 E -> 003 W",
                edgesByName["art009_region_000.png"].RightCol, 0,
                edgesByName["art012_region_003.png"].LeftCol, 0,
                2160,
                joinFailures,
                ref joinCount);
            CheckEdgeJoin(
                "006 E -> 005 W",
                edgesByName["art015_region_006.png"].RightCol, 0,
                edgesByName["art014_region_005.png"].LeftCol, 0,
                2160,
                joinFailures,
                ref joinCount);
            CheckEdgeJoin(
                "005 E -> 004 W",
                edgesByName["art014_region_005.png"].RightCol, 0,
                edgesByName["art013_region_004.png"].LeftCol, 0,
                2160,
                joinFailures,
                ref joinCount);

            // 6 vertical internal region joins (S row -> N row, length 3840)
            CheckEdgeJoin(
                "008 S -> 007 N",
                edgesByName["art017_region_008.png"].BottomRow, 0,
                edgesByName["art016_region_007.png"].TopRow, 0,
                3840,
                joinFailures,
                ref joinCount);
            CheckEdgeJoin(
                "007 S -> 006 N",
                edgesByName["art016_region_007.png"].BottomRow, 0,
                edgesByName["art015_region_006.png"].TopRow, 0,
                3840,
                joinFailures,
                ref joinCount);
            CheckEdgeJoin(
                "001 S -> 000 N",
                edgesByName["art010_region_001.png"].BottomRow, 0,
                edgesByName["art009_region_000.png"].TopRow, 0,
                3840,
                joinFailures,
                ref joinCount);
            CheckEdgeJoin(
                "000 S -> 005 N",
                edgesByName["art009_region_000.png"].BottomRow, 0,
                edgesByName["art014_region_005.png"].TopRow, 0,
                3840,
                joinFailures,
                ref joinCount);
            CheckEdgeJoin(
                "002 S -> 003 N",
                edgesByName["art011_region_002.png"].BottomRow, 0,
                edgesByName["art012_region_003.png"].TopRow, 0,
                3840,
                joinFailures,
                ref joinCount);
            CheckEdgeJoin(
                "003 S -> 004 N",
                edgesByName["art012_region_003.png"].BottomRow, 0,
                edgesByName["art013_region_004.png"].TopRow, 0,
                3840,
                joinFailures,
                ref joinCount);

            // 12 region-to-mist joins
            PngEdges mistNorth = edgesByName["art018_mist_north.png"];
            CheckEdgeJoin("mist_north S -> 008 N", mistNorth.BottomRow, 0, edgesByName["art017_region_008.png"].TopRow, 0, 3840, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_north S -> 001 N", mistNorth.BottomRow, 3840, edgesByName["art010_region_001.png"].TopRow, 0, 3840, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_north S -> 002 N", mistNorth.BottomRow, 7680, edgesByName["art011_region_002.png"].TopRow, 0, 3840, joinFailures, ref joinCount);

            PngEdges mistSouth = edgesByName["art018_mist_south.png"];
            CheckEdgeJoin("mist_south N -> 006 S", mistSouth.TopRow, 0, edgesByName["art015_region_006.png"].BottomRow, 0, 3840, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_south N -> 005 S", mistSouth.TopRow, 3840, edgesByName["art014_region_005.png"].BottomRow, 0, 3840, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_south N -> 004 S", mistSouth.TopRow, 7680, edgesByName["art013_region_004.png"].BottomRow, 0, 3840, joinFailures, ref joinCount);

            PngEdges mistWest = edgesByName["art018_mist_west.png"];
            CheckEdgeJoin("mist_west E -> 008 W", mistWest.RightCol, 0, edgesByName["art017_region_008.png"].LeftCol, 0, 2160, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_west E -> 007 W", mistWest.RightCol, 2160, edgesByName["art016_region_007.png"].LeftCol, 0, 2160, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_west E -> 006 W", mistWest.RightCol, 4320, edgesByName["art015_region_006.png"].LeftCol, 0, 2160, joinFailures, ref joinCount);

            PngEdges mistEast = edgesByName["art018_mist_east.png"];
            CheckEdgeJoin("mist_east W -> 002 E", mistEast.LeftCol, 0, edgesByName["art011_region_002.png"].RightCol, 0, 2160, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_east W -> 003 E", mistEast.LeftCol, 2160, edgesByName["art012_region_003.png"].RightCol, 0, 2160, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_east W -> 004 E", mistEast.LeftCol, 4320, edgesByName["art013_region_004.png"].RightCol, 0, 2160, joinFailures, ref joinCount);

            // 8 band-to-corner mist joins
            PngEdges mistNw = edgesByName["art018_mist_nw.png"];
            CheckEdgeJoin("mist_nw E -> mist_north W", mistNw.RightCol, 0, mistNorth.LeftCol, 0, 320, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_nw S -> mist_west N", mistNw.BottomRow, 0, mistWest.TopRow, 0, 320, joinFailures, ref joinCount);

            PngEdges mistNe = edgesByName["art018_mist_ne.png"];
            CheckEdgeJoin("mist_ne W -> mist_north E", mistNe.LeftCol, 0, mistNorth.RightCol, 0, 320, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_ne S -> mist_east N", mistNe.BottomRow, 0, mistEast.TopRow, 0, 320, joinFailures, ref joinCount);

            PngEdges mistSe = edgesByName["art018_mist_se.png"];
            CheckEdgeJoin("mist_se W -> mist_south E", mistSe.LeftCol, 0, mistSouth.RightCol, 0, 320, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_se N -> mist_east S", mistSe.TopRow, 0, mistEast.BottomRow, 0, 320, joinFailures, ref joinCount);

            PngEdges mistSw = edgesByName["art018_mist_sw.png"];
            CheckEdgeJoin("mist_sw E -> mist_south W", mistSw.RightCol, 0, mistSouth.LeftCol, 0, 320, joinFailures, ref joinCount);
            CheckEdgeJoin("mist_sw N -> mist_west S", mistSw.TopRow, 0, mistWest.BottomRow, 0, 320, joinFailures, ref joinCount);

            Assert.That(joinCount, Is.EqualTo(32), "Expected all 32 touching-edge joins to be verified.");
            Assert.That(joinFailures, Is.Empty, string.Join("\n", joinFailures));
        }

        private static void CheckEdgeJoin(
            string joinLabel,
            byte[] edgeA,
            int startPixelA,
            byte[] edgeB,
            int startPixelB,
            int pixelCount,
            List<string> failures,
            ref int joinCount)
        {
            joinCount++;
            long sumDiffR = 0;
            long sumDiffG = 0;
            long sumDiffB = 0;

            for (int i = 0; i < pixelCount; i++)
            {
                int offA = (startPixelA + i) * 3;
                int offB = (startPixelB + i) * 3;
                sumDiffR += Math.Abs(edgeA[offA] - edgeB[offB]);
                sumDiffG += Math.Abs(edgeA[offA + 1] - edgeB[offB + 1]);
                sumDiffB += Math.Abs(edgeA[offA + 2] - edgeB[offB + 2]);
            }

            double meanR = (double)sumDiffR / pixelCount;
            double meanG = (double)sumDiffG / pixelCount;
            double meanB = (double)sumDiffB / pixelCount;

            if (meanR > MaxJoinMeanChannelDiff || meanG > MaxJoinMeanChannelDiff || meanB > MaxJoinMeanChannelDiff)
            {
                failures.Add(
                    $"{joinLabel}: mean channel diff (R={meanR:F2}, G={meanG:F2}, B={meanB:F2}) exceeds {MaxJoinMeanChannelDiff:F1}.");
            }
        }

        private static PngEdges ReadPngEdges(string filePath, bool decodeScanlines)
        {
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                byte[] sig = new byte[8];
                ReadExact(fs, sig, 0, 8);
                for (int i = 0; i < 8; i++)
                {
                    Assert.That(sig[i], Is.EqualTo(PngSignature[i]), $"Invalid PNG signature in {filePath}.");
                }

                bool hasIhdr = false;
                bool hasIend = false;
                bool hasTrns = false;
                int width = 0;
                int height = 0;
                byte bitDepth = 0;
                byte colorType = 0;
                byte compression = 0;
                byte filter = 0;
                byte interlace = 0;

                MemoryStream idatStream = decodeScanlines ? new MemoryStream() : null;
                byte[] headerBuf = new byte[8];

                try
                {
                    while (fs.Position < fs.Length)
                    {
                        ReadExact(fs, headerBuf, 0, 8);
                        uint chunkLength = ReadUInt32BigEndian(headerBuf, 0);
                        string chunkType = Encoding.ASCII.GetString(headerBuf, 4, 4);

                        if (chunkType == "IHDR")
                        {
                            Assert.That(chunkLength, Is.EqualTo(13u), $"Invalid IHDR length in {filePath}.");
                            byte[] ihdr = new byte[13];
                            ReadExact(fs, ihdr, 0, 13);
                            width = (int)ReadUInt32BigEndian(ihdr, 0);
                            height = (int)ReadUInt32BigEndian(ihdr, 4);
                            bitDepth = ihdr[8];
                            colorType = ihdr[9];
                            compression = ihdr[10];
                            filter = ihdr[11];
                            interlace = ihdr[12];
                            hasIhdr = true;
                        }
                        else if (chunkType == "tRNS")
                        {
                            hasTrns = true;
                            SkipExact(fs, chunkLength);
                        }
                        else if (chunkType == "IDAT" && decodeScanlines)
                        {
                            byte[] chunkData = new byte[chunkLength];
                            ReadExact(fs, chunkData, 0, (int)chunkLength);
                            idatStream.Write(chunkData, 0, chunkData.Length);
                        }
                        else
                        {
                            SkipExact(fs, chunkLength);
                        }

                        SkipExact(fs, 4);

                        if (chunkType == "IEND")
                        {
                            hasIend = true;
                            break;
                        }
                    }

                    Assert.That(hasIhdr, Is.True, $"Missing IHDR in {filePath}.");
                    Assert.That(hasIend, Is.True, $"Missing IEND in {filePath}.");

                    var info = new PngEdges
                    {
                        Width = width,
                        Height = height,
                        BitDepth = bitDepth,
                        ColorType = colorType,
                        CompressionMethod = compression,
                        FilterMethod = filter,
                        InterlaceMethod = interlace,
                        HasTransparencyChunk = hasTrns,
                    };

                    if (decodeScanlines)
                    {
                        Assert.That(
                            interlace,
                            Is.EqualTo(0),
                            $"Unsupported interlaced PNG (interlace={interlace}) in {filePath}; expected non-interlaced.");

                        DecodeScanlineEdges(filePath, idatStream.ToArray(), info);
                    }

                    return info;
                }
                finally
                {
                    idatStream?.Dispose();
                }
            }
        }

        private static void DecodeScanlineEdges(string filePath, byte[] zlibBytes, PngEdges info)
        {
            Assert.That(info.BitDepth, Is.EqualTo(8), $"Unsupported bit depth in {filePath}.");
            Assert.That(zlibBytes.Length, Is.GreaterThan(6), $"Truncated IDAT zlib stream in {filePath}.");

            byte cmf = zlibBytes[0];
            byte flg = zlibBytes[1];
            Assert.That(cmf & 0x0F, Is.EqualTo(8), $"Invalid zlib compression method in {filePath}.");
            Assert.That(((cmf << 8) | flg) % 31, Is.EqualTo(0), $"Invalid zlib header checksum in {filePath}.");
            Assert.That(flg & 0x20, Is.EqualTo(0), $"Unexpected zlib preset dictionary in {filePath}.");

            Assert.That(info.ColorType, Is.EqualTo(2), $"Expected opaque RGB (colorType 2) in {filePath}.");

            const int bytesPerPixel = 3;
            int width = info.Width;
            int height = info.Height;
            int stride = width * bytesPerPixel;

            byte[] rawRow = new byte[stride + 1];
            byte[] prevRow = new byte[stride];
            byte[] currRow = new byte[stride];

            info.TopRow = new byte[stride];
            info.BottomRow = new byte[stride];
            info.LeftCol = new byte[height * bytesPerPixel];
            info.RightCol = new byte[height * bytesPerPixel];

            int rightColOffset = (width - 1) * bytesPerPixel;

            using (var compressed = new MemoryStream(zlibBytes, 2, zlibBytes.Length - 2))
            using (var deflate = new DeflateStream(compressed, CompressionMode.Decompress))
            {
                for (int y = 0; y < height; y++)
                {
                    ReadExact(deflate, rawRow, 0, stride + 1);
                    byte filterType = rawRow[0];

                    for (int x = 0; x < stride; x++)
                    {
                        byte raw = rawRow[x + 1];
                        byte left = x >= bytesPerPixel ? currRow[x - bytesPerPixel] : (byte)0;
                        byte up = prevRow[x];
                        byte upLeft = x >= bytesPerPixel ? prevRow[x - bytesPerPixel] : (byte)0;

                        byte recon;
                        switch (filterType)
                        {
                            case 0:
                                recon = raw;
                                break;
                            case 1:
                                recon = (byte)(raw + left);
                                break;
                            case 2:
                                recon = (byte)(raw + up);
                                break;
                            case 3:
                                recon = (byte)(raw + ((left + up) >> 1));
                                break;
                            case 4:
                                recon = (byte)(raw + PaethPredictor(left, up, upLeft));
                                break;
                            default:
                                Assert.Fail($"Invalid PNG scanline filter type {filterType} at row {y} in {filePath}.");
                                return;
                        }

                        currRow[x] = recon;
                    }

                    if (y == 0)
                    {
                        Buffer.BlockCopy(currRow, 0, info.TopRow, 0, stride);
                    }

                    if (y == height - 1)
                    {
                        Buffer.BlockCopy(currRow, 0, info.BottomRow, 0, stride);
                    }

                    int colDst = y * bytesPerPixel;
                    info.LeftCol[colDst] = currRow[0];
                    info.LeftCol[colDst + 1] = currRow[1];
                    info.LeftCol[colDst + 2] = currRow[2];

                    info.RightCol[colDst] = currRow[rightColOffset];
                    info.RightCol[colDst + 1] = currRow[rightColOffset + 1];
                    info.RightCol[colDst + 2] = currRow[rightColOffset + 2];

                    byte[] swap = prevRow;
                    prevRow = currRow;
                    currRow = swap;
                }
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

            if (pb <= pc)
            {
                return b;
            }

            return c;
        }

        private static uint ReadUInt32BigEndian(byte[] buffer, int offset)
        {
            return ((uint)buffer[offset] << 24)
                | ((uint)buffer[offset + 1] << 16)
                | ((uint)buffer[offset + 2] << 8)
                | buffer[offset + 3];
        }

        private static void ReadExact(Stream stream, byte[] buffer, int offset, int count)
        {
            int total = 0;
            while (total < count)
            {
                int read = stream.Read(buffer, offset + total, count - total);
                if (read <= 0)
                {
                    throw new EndOfStreamException("Unexpected end of PNG stream.");
                }

                total += read;
            }
        }

        private static void SkipExact(Stream stream, long count)
        {
            if (stream.CanSeek)
            {
                stream.Seek(count, SeekOrigin.Current);
                return;
            }

            byte[] scratch = new byte[4096];
            long remaining = count;
            while (remaining > 0)
            {
                int chunk = (int)Math.Min(scratch.Length, remaining);
                ReadExact(stream, scratch, 0, chunk);
                remaining -= chunk;
            }
        }
    }
}
