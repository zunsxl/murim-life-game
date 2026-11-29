using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Murim.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Murim.Tests.Editor.Build
{
    [Category("Build")]
    public sealed class ReleaseBuildVerificationTests
    {
        private const string ReferenceDirectory = "docs/references";
        private const string HandoffChecksumPath = "docs/references/v0.2.0/world-art-handoff-v001.sha256";
        private const int ExpectedChecksumEntryCount = 122;
        private const string AssetsDirectory = "Assets";
        private const string ResourcesDirectory = "Assets/Resources";
        private const string WorldArtPrefix = "Assets/Resources/Art/World/";
        private const string RetiredValleyArtPrefix = "Assets/Resources/Art/Valley/";
        private const string BuiltMurimViewDllPath = "Builds/Windows/MurimLifeGame_Data/Managed/Murim.View.dll";
        private const string BuiltStreamingAssetsDir = "Builds/Windows/MurimLifeGame_Data/StreamingAssets";

        private static readonly HashSet<string> TextureExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".webp", ".tga", ".bmp", ".tif", ".tiff", ".psd", ".exr", ".hdr", ".dds",
        };

        private static readonly HashSet<string> ForbiddenResourceExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".zip", ".psd", ".svg", ".webp",
        };

        private bool _builtInCurrentRun;

        [Test]
        public void T_BLD_02_NoReferenceAssetInAssetsPackedTexturesOnlyFromWorldAndStreamingAssetsClean()
        {
            // T-BLD-02
            EnsureReleaseBuildForCurrentRun();

            Assert.That(Directory.Exists(ReferenceDirectory), Is.True, "docs/references/ directory missing.");
            var referenceHashes = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string refFile in Directory.EnumerateFiles(ReferenceDirectory, "*", SearchOption.AllDirectories))
            {
                if (string.Equals(Path.GetFileName(refFile), ".gitkeep", StringComparison.Ordinal))
                {
                    continue;
                }

                if (string.Equals(Path.GetExtension(refFile), ".zip", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string hash = ComputeSha256Hex(refFile);
                referenceHashes[hash] = refFile.Replace('\\', '/');
            }

            Assert.That(referenceHashes.Count, Is.GreaterThan(0), "No loose reference files found to verify against.");

            Assert.That(File.Exists(HandoffChecksumPath), Is.True, $"Missing handoff checksum file: {HandoffChecksumPath}");
            string[] checksumLines = File.ReadAllLines(HandoffChecksumPath);
            int checksumEntries = 0;
            for (int i = 0; i < checksumLines.Length; i++)
            {
                string line = checksumLines[i].Trim();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }

                int spaceIdx = line.IndexOf(' ');
                Assert.That(spaceIdx, Is.EqualTo(64), $"Malformed SHA-256 entry in {HandoffChecksumPath} at line {i + 1}.");
                string hexHash = line.Substring(0, 64).ToLowerInvariant();
                string archivedRel = line.Substring(64).Trim();
                if (!referenceHashes.ContainsKey(hexHash))
                {
                    referenceHashes[hexHash] = "archive:" + archivedRel;
                }

                checksumEntries++;
            }

            Assert.That(
                checksumEntries,
                Is.EqualTo(ExpectedChecksumEntryCount),
                $"Expected {ExpectedChecksumEntryCount} SHA-256 entries in {HandoffChecksumPath}.");

            foreach (string assetFile in Directory.EnumerateFiles(AssetsDirectory, "*", SearchOption.AllDirectories))
            {
                if (string.Equals(Path.GetFileName(assetFile), ".gitkeep", StringComparison.Ordinal))
                {
                    continue;
                }

                string hash = ComputeSha256Hex(assetFile);
                if (referenceHashes.TryGetValue(hash, out string matchingRef))
                {
                    Assert.Fail(
                        $"Asset file '{assetFile.Replace('\\', '/')}' matches SHA-256 of reference file '{matchingRef}'.");
                }
            }

            if (Directory.Exists(ResourcesDirectory))
            {
                foreach (string resFile in Directory.EnumerateFiles(ResourcesDirectory, "*", SearchOption.AllDirectories))
                {
                    string ext = Path.GetExtension(resFile);
                    Assert.That(
                        ForbiddenResourceExtensions.Contains(ext),
                        Is.False,
                        $"Forbidden file type under {ResourcesDirectory}: {resFile.Replace('\\', '/')}");
                }
            }

            string reportJson = File.ReadAllText(BuildScript.BuildReportPath);
            BuildScript.BuildReportMetadata report = JsonUtility.FromJson<BuildScript.BuildReportMetadata>(reportJson);
            Assert.That(report, Is.Not.Null);
            Assert.That(report.packedAssets, Is.Not.Null);

            var packedWorldTextures = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < report.packedAssets.Length; i++)
            {
                string assetPath = report.packedAssets[i].Replace('\\', '/');
                Assert.That(
                    assetPath.StartsWith(RetiredValleyArtPrefix, StringComparison.Ordinal),
                    Is.False,
                    $"Retired v0.1.0 Valley art path found in build report: {assetPath}");

                if (!assetPath.StartsWith("Assets/", StringComparison.Ordinal))
                {
                    continue;
                }

                Type assetType = AssetDatabase.GetMainAssetTypeAtPath(assetPath);
                string ext = Path.GetExtension(assetPath);
                bool isTexture = (assetType != null && typeof(Texture).IsAssignableFrom(assetType))
                    || TextureExtensions.Contains(ext);

                if (isTexture)
                {
                    Assert.That(
                        assetPath.StartsWith(WorldArtPrefix, StringComparison.Ordinal),
                        Is.True,
                        $"Unexpected packed texture outside {WorldArtPrefix}: {assetPath}");
                    packedWorldTextures.Add(assetPath);
                }
            }

            for (int i = 0; i < BuildScript.RequiredWorldTileFiles.Length; i++)
            {
                string expectedPath = WorldArtPrefix + BuildScript.RequiredWorldTileFiles[i];
                Assert.That(
                    packedWorldTextures.Contains(expectedPath),
                    Is.True,
                    $"Expected World art texture missing from build report: {expectedPath}");
            }

            Assert.That(
                Directory.Exists(BuiltStreamingAssetsDir),
                Is.True,
                $"Built StreamingAssets directory missing: {BuiltStreamingAssetsDir}");
            var streamingFiles = new List<string>();
            string streamingRoot = Path.GetFullPath(BuiltStreamingAssetsDir);
            foreach (string file in Directory.EnumerateFiles(BuiltStreamingAssetsDir, "*", SearchOption.AllDirectories))
            {
                if (string.Equals(Path.GetFileName(file), ".gitkeep", StringComparison.Ordinal)
                    && new FileInfo(file).Length == 0)
                {
                    continue;
                }

                string rel = Path.GetRelativePath(streamingRoot, Path.GetFullPath(file)).Replace('\\', '/');
                streamingFiles.Add(rel);
            }

            streamingFiles.Sort(StringComparer.Ordinal);
            Assert.That(streamingFiles, Is.EqualTo(new[] { "Data/camera.json" }));
        }

        [Test]
        public void T_BLD_04_ReleaseBuildMurimViewDllExcludesDevCaptureType()
        {
            // T-BLD-04
            EnsureReleaseBuildForCurrentRun();

            Assert.That(File.Exists(BuiltMurimViewDllPath), Is.True, $"Missing built assembly: {BuiltMurimViewDllPath}");

            byte[] peBytes = File.ReadAllBytes(BuiltMurimViewDllPath);
            List<string> definedTypes = ReadTypeDefFullNamesFromPeMetadata(peBytes);

            Assert.That(
                definedTypes.Contains("Murim.View.ValleyBootstrap"),
                Is.True,
                "Expected Murim.View.ValleyBootstrap in built Murim.View.dll metadata.");
            Assert.That(
                definedTypes.Contains("Murim.View.Dev.DevCapture"),
                Is.False,
                "Release build must not include Murim.View.Dev.DevCapture.");
        }

        [Test]
        public void T_BLD_05_BuildWindowsReleaseSucceedsWithAll17TilesAndFailsWhenOneTileMissing()
        {
            // T-BLD-05
            Assert.That(BuildScript.FindMissingWorldTiles(), Is.Empty, "All 17 World art tiles must be present.");

            EnsureReleaseBuildForCurrentRun();

            Assert.That(File.Exists(BuildScript.OutputExecutablePath), Is.True, "Release executable was not created.");
            Assert.That(File.Exists(BuildScript.BuildReportPath), Is.True, "Build report JSON was not created.");

            string reportJson = File.ReadAllText(BuildScript.BuildReportPath);
            BuildScript.BuildReportMetadata report = JsonUtility.FromJson<BuildScript.BuildReportMetadata>(reportJson);
            Assert.That(report, Is.Not.Null);
            Assert.That(report.bundleVersion, Is.EqualTo("0.2.0"));
            Assert.That(report.scenes, Is.EqualTo(new[] { BuildScript.ValleyScenePath }));
            Assert.That(report.options, Is.EqualTo("BuildOptions.None"));
            Assert.That(report.options, Does.Not.Contain("Development"));
            Assert.That(report.options, Does.Not.Contain("AllowDebugging"));
            Assert.That(report.options, Does.Not.Contain("Profiler"));

            string tileFileName = BuildScript.RequiredWorldTileFiles[BuildScript.RequiredWorldTileFiles.Length - 1];
            string sourcePng = Path.Combine(BuildScript.WorldArtDirectory, tileFileName);
            string sourceMeta = sourcePng + ".meta";
            string tempDir = Path.Combine(Path.GetTempPath(), "murim-bld-05-" + Guid.NewGuid().ToString("N"));
            string tempPng = Path.Combine(tempDir, tileFileName);
            string tempMeta = tempPng + ".meta";
            bool movedPng = false;
            bool movedMeta = false;

            try
            {
                Directory.CreateDirectory(tempDir);
                File.Move(sourcePng, tempPng);
                movedPng = true;
                if (File.Exists(sourceMeta))
                {
                    File.Move(sourceMeta, tempMeta);
                    movedMeta = true;
                }

                LogAssert.Expect(LogType.Error, new Regex("Build aborted; missing required World art tiles:"));
                Assert.Throws<InvalidOperationException>(BuildScript.BuildWindowsRelease);
            }
            finally
            {
                if (movedMeta && File.Exists(tempMeta) && !File.Exists(sourceMeta))
                {
                    File.Move(tempMeta, sourceMeta);
                }

                if (movedPng && File.Exists(tempPng) && !File.Exists(sourcePng))
                {
                    File.Move(tempPng, sourcePng);
                }

                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        private void EnsureReleaseBuildForCurrentRun()
        {
            if (!_builtInCurrentRun
                || !File.Exists(BuildScript.OutputExecutablePath)
                || !File.Exists(BuildScript.BuildReportPath)
                || !File.Exists(BuiltMurimViewDllPath))
            {
                BuildScript.BuildWindowsRelease();
                _builtInCurrentRun = true;
            }
        }

        private static string ComputeSha256Hex(string filePath)
        {
            using (var sha = SHA256.Create())
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                byte[] hashBytes = sha.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", string.Empty).ToLowerInvariant();
            }
        }

        private static List<string> ReadTypeDefFullNamesFromPeMetadata(byte[] pe)
        {
            int lfanew = BitConverter.ToInt32(pe, 0x3C);
            Assert.That(pe[lfanew], Is.EqualTo((byte)'P'));
            Assert.That(pe[lfanew + 1], Is.EqualTo((byte)'E'));

            int numSections = BitConverter.ToUInt16(pe, lfanew + 6);
            int sizeOfOptionalHeader = BitConverter.ToUInt16(pe, lfanew + 20);
            int optHeaderOffset = lfanew + 24;
            ushort optMagic = BitConverter.ToUInt16(pe, optHeaderOffset);
            int clrDirOffset = optMagic == 0x10B
                ? optHeaderOffset + 208
                : (optMagic == 0x20B ? optHeaderOffset + 224 : throw new InvalidDataException("Unknown PE magic."));

            uint clrRva = BitConverter.ToUInt32(pe, clrDirOffset);
            Assert.That(clrRva, Is.GreaterThan(0u), "Assembly has no CLR header.");

            int sectionTableOffset = optHeaderOffset + sizeOfOptionalHeader;
            int clrOffset = RvaToFileOffset(pe, sectionTableOffset, numSections, clrRva);
            uint metadataRva = BitConverter.ToUInt32(pe, clrOffset + 8);
            int mdOffset = RvaToFileOffset(pe, sectionTableOffset, numSections, metadataRva);

            uint bsjbMagic = BitConverter.ToUInt32(pe, mdOffset);
            Assert.That(bsjbMagic, Is.EqualTo(0x424A5342u), "Invalid CLI metadata root signature.");

            int versionLen = BitConverter.ToInt32(pe, mdOffset + 12);
            int flagsOffset = mdOffset + 16 + ((versionLen + 3) & ~3);
            int numStreams = BitConverter.ToUInt16(pe, flagsOffset + 2);

            int cursor = flagsOffset + 4;
            int tildeOffset = -1;
            int stringsOffset = -1;
            int stringsSize = 0;

            for (int i = 0; i < numStreams; i++)
            {
                uint streamOffset = BitConverter.ToUInt32(pe, cursor);
                uint streamSize = BitConverter.ToUInt32(pe, cursor + 4);
                cursor += 8;

                int nameStart = cursor;
                while (pe[cursor] != 0)
                {
                    cursor++;
                }

                string streamName = Encoding.ASCII.GetString(pe, nameStart, cursor - nameStart);
                cursor++;
                cursor = (cursor + 3) & ~3;

                if (streamName == "#~" || streamName == "#-")
                {
                    tildeOffset = mdOffset + (int)streamOffset;
                }
                else if (streamName == "#Strings")
                {
                    stringsOffset = mdOffset + (int)streamOffset;
                    stringsSize = (int)streamSize;
                }
            }

            Assert.That(tildeOffset, Is.GreaterThan(0), "Missing #~ metadata stream.");
            Assert.That(stringsOffset, Is.GreaterThan(0), "Missing #Strings metadata stream.");

            byte heapSizes = pe[tildeOffset + 6];
            int strIdxSize = (heapSizes & 0x01) != 0 ? 4 : 2;
            int guidIdxSize = (heapSizes & 0x02) != 0 ? 4 : 2;

            ulong validMask = BitConverter.ToUInt64(pe, tildeOffset + 8);
            int[] rowCounts = new int[64];
            int rowCursor = tildeOffset + 24;
            for (int t = 0; t < 64; t++)
            {
                if (((validMask >> t) & 1UL) != 0)
                {
                    rowCounts[t] = (int)BitConverter.ToUInt32(pe, rowCursor);
                    rowCursor += 4;
                }
            }

            int moduleRowSize = 2 + strIdxSize + (3 * guidIdxSize);
            int resolutionScopeMax = Math.Max(
                Math.Max(rowCounts[0x00], rowCounts[0x1A]),
                Math.Max(rowCounts[0x23], rowCounts[0x01]));
            int resolutionScopeSize = resolutionScopeMax < (1 << 14) ? 2 : 4;
            int typeRefRowSize = resolutionScopeSize + (2 * strIdxSize);

            int typeDefOrRefMax = Math.Max(rowCounts[0x02], Math.Max(rowCounts[0x01], rowCounts[0x1B]));
            int typeDefOrRefSize = typeDefOrRefMax < (1 << 14) ? 2 : 4;
            int fieldIdxSize = rowCounts[0x04] < 65536 ? 2 : 4;
            int methodIdxSize = rowCounts[0x06] < 65536 ? 2 : 4;
            int typeDefRowSize = 4 + (2 * strIdxSize) + typeDefOrRefSize + fieldIdxSize + methodIdxSize;

            int typeDefTableOffset = rowCursor + (rowCounts[0] * moduleRowSize) + (rowCounts[1] * typeRefRowSize);
            int typeDefCount = rowCounts[2];
            var result = new List<string>(typeDefCount);

            for (int i = 0; i < typeDefCount; i++)
            {
                int row = typeDefTableOffset + (i * typeDefRowSize);
                int nameIdx = ReadIndex(pe, row + 4, strIdxSize);
                int nsIdx = ReadIndex(pe, row + 4 + strIdxSize, strIdxSize);

                string typeName = ReadUtf8Z(pe, stringsOffset, stringsSize, nameIdx);
                string typeNs = ReadUtf8Z(pe, stringsOffset, stringsSize, nsIdx);
                result.Add(string.IsNullOrEmpty(typeNs) ? typeName : typeNs + "." + typeName);
            }

            return result;
        }

        private static int RvaToFileOffset(byte[] pe, int sectionTableOffset, int numSections, uint rva)
        {
            for (int i = 0; i < numSections; i++)
            {
                int sec = sectionTableOffset + (i * 40);
                uint virtualSize = BitConverter.ToUInt32(pe, sec + 8);
                uint virtualAddr = BitConverter.ToUInt32(pe, sec + 12);
                uint rawSize = BitConverter.ToUInt32(pe, sec + 16);
                uint rawPtr = BitConverter.ToUInt32(pe, sec + 20);
                uint span = Math.Max(virtualSize, rawSize);
                if (rva >= virtualAddr && rva < virtualAddr + span)
                {
                    return (int)(rawPtr + (rva - virtualAddr));
                }
            }

            throw new InvalidDataException($"RVA 0x{rva:X8} not mapped to any PE section.");
        }

        private static int ReadIndex(byte[] buf, int offset, int size)
        {
            return size == 4 ? (int)BitConverter.ToUInt32(buf, offset) : BitConverter.ToUInt16(buf, offset);
        }

        private static string ReadUtf8Z(byte[] buf, int heapOffset, int heapSize, int index)
        {
            if (index == 0)
            {
                return string.Empty;
            }

            int start = heapOffset + index;
            int end = start;
            int limit = heapOffset + heapSize;
            while (end < limit && buf[end] != 0)
            {
                end++;
            }

            return Encoding.UTF8.GetString(buf, start, end - start);
        }
    }
}
