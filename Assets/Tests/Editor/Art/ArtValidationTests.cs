using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Murim.Tests.Editor.Art
{
    [Category("Art")]
    public sealed class ArtValidationTests
    {
        private const string ValleyArtDirectory = "Assets/Resources/Art/Valley";
        private const string BaseTerrainFileName = "art001_base_terrain.png";
        private const int ExpectedWidth = 3840;
        private const int ExpectedHeight = 2160;
        private const int ExpectedBitDepth = 8;
        private const long MaxPngBytes = 33554432L;

        private static readonly byte[] PngSignature = { 137, 80, 78, 71, 13, 10, 26, 10 };

        private static readonly string[] ExpectedPngFiles =
        {
            "art001_base_terrain.png",
            "art002_slope_north_riverbank.png",
            "art002_slope_upper_terrace.png",
            "art003_stream_river.png",
            "art003_waterfall.png",
            "art004_central_pine.png",
            "art004_spring_pool.png",
            "art005_rocks_east_clearing.png",
            "art005_rocks_mid_left.png",
            "art005_rocks_north_bank.png",
            "art005_rocks_ridge_crags.png",
            "art005_rocks_south_bank.png",
            "art005_rocks_waterfall_gorge.png",
            "art006_trees_backdrop.png",
            "art006_trees_left_blossom.png",
            "art006_trees_mid_left_pine.png",
            "art006_trees_ridge.png",
            "art007_bamboo_front.png",
            "art007_bamboo_rear.png",
            "art008_ferns.png",
            "art008_shrubs.png",
            "art008_wildflowers.png",
        };

        [Test]
        public void T_ART_01_ValleyFolderContainsExactlyThe22SpecPngFilesAndMetas()
        {
            // T-ART-01
            Assert.That(Directory.Exists(ValleyArtDirectory), Is.True, "Valley art directory is missing.");
            Assert.That(
                Directory.GetDirectories(ValleyArtDirectory),
                Is.Empty,
                "Valley art directory must not contain subdirectories.");

            string[] allFiles = Directory.GetFiles(ValleyArtDirectory);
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

            assetFiles.Sort(StringComparer.Ordinal);
            Assert.That(assetFiles, Is.EqualTo(ExpectedPngFiles));

            var expectedMetas = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < ExpectedPngFiles.Length; i++)
            {
                expectedMetas.Add(ExpectedPngFiles[i] + ".meta");
            }

            Assert.That(metaFiles, Is.EquivalentTo(expectedMetas));
        }

        [Test]
        public void T_ART_02_All22PngHeadersSizesAndTextureImporterSettingsMatchSpec()
        {
            // T-ART-02
            for (int i = 0; i < ExpectedPngFiles.Length; i++)
            {
                string fileName = ExpectedPngFiles[i];
                string assetPath = ValleyArtDirectory + "/" + fileName;

                Assert.That(File.Exists(assetPath), Is.True, $"Missing art file: {assetPath}");
                long byteLength = new FileInfo(assetPath).Length;
                Assert.That(byteLength, Is.LessThanOrEqualTo(MaxPngBytes), $"{fileName} exceeds 32 MiB.");

                PngInfo png = ReadPngStructure(assetPath, decodeScanlines: false);
                Assert.That(png.Width, Is.EqualTo(ExpectedWidth), $"{fileName} width mismatch.");
                Assert.That(png.Height, Is.EqualTo(ExpectedHeight), $"{fileName} height mismatch.");
                Assert.That(png.BitDepth, Is.EqualTo(ExpectedBitDepth), $"{fileName} bit depth mismatch.");
                Assert.That(png.CompressionMethod, Is.EqualTo(0), $"{fileName} compression method mismatch.");
                Assert.That(png.FilterMethod, Is.EqualTo(0), $"{fileName} filter method mismatch.");
                Assert.That(png.InterlaceMethod, Is.EqualTo(0), $"{fileName} must be non-interlaced.");

                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                Assert.That(importer, Is.Not.Null, $"Expected TextureImporter for {assetPath}.");
                Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.Sprite), fileName);
                Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), fileName);
                Assert.That(importer.spritePixelsPerUnit, Is.EqualTo(200f).Within(0.0001f), fileName);
                Assert.That(importer.sRGBTexture, Is.True, fileName);
                Assert.That(importer.alphaIsTransparency, Is.True, fileName);
                Assert.That(importer.mipmapEnabled, Is.True, fileName);
                Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Trilinear), fileName);
                Assert.That(importer.wrapMode, Is.EqualTo(TextureWrapMode.Clamp), fileName);
                Assert.That(importer.maxTextureSize, Is.EqualTo(4096), fileName);
                Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.CompressedHQ), fileName);
                Assert.That(importer.isReadable, Is.False, fileName);
                Assert.That(importer.crunchedCompression, Is.False, fileName);

                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                Assert.That(settings.spriteAlignment, Is.EqualTo((int)SpriteAlignment.Center), fileName);
                Assert.That(settings.spritePivot.x, Is.EqualTo(0.5f).Within(0.0001f), fileName);
                Assert.That(settings.spritePivot.y, Is.EqualTo(0.5f).Within(0.0001f), fileName);

                SpriteMeshType expectedMeshType = string.Equals(fileName, BaseTerrainFileName, StringComparison.Ordinal)
                    ? SpriteMeshType.FullRect
                    : SpriteMeshType.Tight;
                Assert.That(settings.spriteMeshType, Is.EqualTo(expectedMeshType), fileName);
            }
        }

        [Test]
        public void T_ART_03_PngPixelFormatsAndAlphaChannelsMatchSpec()
        {
            // T-ART-03
            var failures = new List<string>();
            for (int i = 0; i < ExpectedPngFiles.Length; i++)
            {
                string fileName = ExpectedPngFiles[i];
                string assetPath = ValleyArtDirectory + "/" + fileName;
                PngInfo png = ReadPngStructure(assetPath, decodeScanlines: true);

                if (string.Equals(fileName, BaseTerrainFileName, StringComparison.Ordinal))
                {
                    if (png.ColorType != 2)
                    {
                        failures.Add($"{fileName}: expected RGB (colorType 2), got colorType {png.ColorType}.");
                    }

                    if (png.HasTransparencyChunk)
                    {
                        failures.Add($"{fileName}: must not have a tRNS chunk.");
                    }
                }
                else
                {
                    if (png.ColorType != 6)
                    {
                        failures.Add($"{fileName}: expected RGBA (colorType 6), got colorType {png.ColorType}.");
                        continue;
                    }

                    if (png.MinAlpha != 0)
                    {
                        failures.Add($"{fileName}: expected at least one pixel with alpha 0 (minAlpha={png.MinAlpha}).");
                    }

                    if (png.MaxAlpha != 255)
                    {
                        failures.Add($"{fileName}: expected at least one pixel with alpha 255 (maxAlpha={png.MaxAlpha}).");
                    }
                }
            }

            Assert.That(failures, Is.Empty, string.Join("\n", failures));
        }

        private static PngInfo ReadPngStructure(string filePath, bool decodeScanlines)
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
                        string chunkType = System.Text.Encoding.ASCII.GetString(headerBuf, 4, 4);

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

                        // Skip 4-byte CRC.
                        SkipExact(fs, 4);

                        if (chunkType == "IEND")
                        {
                            hasIend = true;
                            break;
                        }
                    }

                    Assert.That(hasIhdr, Is.True, $"Missing IHDR in {filePath}.");
                    Assert.That(hasIend, Is.True, $"Missing IEND in {filePath}.");

                    byte minAlpha = 255;
                    byte maxAlpha = 0;

                    if (decodeScanlines)
                    {
                        Assert.That(
                            interlace,
                            Is.EqualTo(0),
                            $"Unsupported interlaced PNG (interlace={interlace}) in {filePath}; expected non-interlaced.");

                        byte[] idat = idatStream.ToArray();
                        InspectScanlines(
                            filePath,
                            width,
                            height,
                            bitDepth,
                            colorType,
                            idat,
                            out minAlpha,
                            out maxAlpha);
                    }

                    return new PngInfo
                    {
                        Width = width,
                        Height = height,
                        BitDepth = bitDepth,
                        ColorType = colorType,
                        CompressionMethod = compression,
                        FilterMethod = filter,
                        InterlaceMethod = interlace,
                        HasTransparencyChunk = hasTrns,
                        MinAlpha = minAlpha,
                        MaxAlpha = maxAlpha,
                    };
                }
                finally
                {
                    idatStream?.Dispose();
                }
            }
        }

        private static void InspectScanlines(
            string filePath,
            int width,
            int height,
            byte bitDepth,
            byte colorType,
            byte[] zlibBytes,
            out byte minAlpha,
            out byte maxAlpha)
        {
            minAlpha = 255;
            maxAlpha = 0;

            Assert.That(bitDepth, Is.EqualTo(8), $"Unsupported bit depth in {filePath}.");
            Assert.That(zlibBytes.Length, Is.GreaterThan(6), $"Truncated IDAT zlib stream in {filePath}.");

            byte cmf = zlibBytes[0];
            byte flg = zlibBytes[1];
            Assert.That(cmf & 0x0F, Is.EqualTo(8), $"Invalid zlib compression method in {filePath}.");
            Assert.That(((cmf << 8) | flg) % 31, Is.EqualTo(0), $"Invalid zlib header checksum in {filePath}.");
            Assert.That(flg & 0x20, Is.EqualTo(0), $"Unexpected zlib preset dictionary in {filePath}.");

            int bytesPerPixel = colorType == 2 ? 3 : (colorType == 6 ? 4 : 0);
            Assert.That(bytesPerPixel, Is.GreaterThan(0), $"Unexpected colorType {colorType} in {filePath}.");

            int stride = width * bytesPerPixel;
            byte[] rawRow = new byte[stride + 1];
            byte[] prevRow = new byte[stride];
            byte[] currRow = new byte[stride];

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

                    if (colorType == 6 && !(minAlpha == 0 && maxAlpha == 255))
                    {
                        for (int px = 0; px < width; px++)
                        {
                            byte alpha = currRow[px * 4 + 3];
                            if (alpha < minAlpha)
                            {
                                minAlpha = alpha;
                            }

                            if (alpha > maxAlpha)
                            {
                                maxAlpha = alpha;
                            }

                            if (minAlpha == 0 && maxAlpha == 255)
                            {
                                break;
                            }
                        }
                    }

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

        private struct PngInfo
        {
            public int Width;
            public int Height;
            public byte BitDepth;
            public byte ColorType;
            public byte CompressionMethod;
            public byte FilterMethod;
            public byte InterlaceMethod;
            public bool HasTransparencyChunk;
            public byte MinAlpha;
            public byte MaxAlpha;
        }
    }
}
