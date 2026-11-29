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
        private const string AssetsDirectory = "Assets";
        private const string ValleyArtPrefix = "Assets/Resources/Art/Valley/";
        private const string BuiltMurimViewDllPath = "Builds/Windows/MurimLifeGame_Data/Managed/Murim.View.dll";

        private static readonly HashSet<string> TextureExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".webp", ".tga", ".bmp", ".tif", ".tiff", ".psd", ".exr", ".hdr", ".dds",
        };

        private bool _builtInCurrentRun;

        [Test]
        public void T_BLD_05_BuildWindowsReleaseSucceedsWithAll22LayersAndFailsWhenOneLayerMissing()
        {
            Assert.That(BuildScript.FindMissingValleyLayers(), Is.Empty, "All 22 Valley art layers must be present.");

            EnsureReleaseBuildForCurrentRun();

            Assert.That(File.Exists(BuildScript.OutputExecutablePath), Is.True, "Release executable was not created.");
            Assert.That(File.Exists(BuildScript.BuildReportPath), Is.True, "Build report JSON was not created.");

            string reportJson = File.ReadAllText(BuildScript.BuildReportPath);
            BuildScript.BuildReportMetadata report = JsonUtility.FromJson<BuildScript.BuildReportMetadata>(reportJson);
            Assert.That(report, Is.Not.Null);
            Assert.That(report.scenes, Is.EqualTo(new[] { BuildScript.ValleyScenePath }));
            Assert.That(report.options, Is.EqualTo("BuildOptions.None"));
            Assert.That(report.options, Does.Not.Contain("Development"));
            Assert.That(report.options, Does.Not.Contain("AllowDebugging"));
            Assert.That(report.options, Does.Not.Contain("Profiler"));

            string layerFileName = BuildScript.RequiredValleyLayerFiles[BuildScript.RequiredValleyLayerFiles.Length - 1];
            string sourcePng = Path.Combine(BuildScript.ValleyArtDirectory, layerFileName);
            string sourceMeta = sourcePng + ".meta";
            string tempDir = Path.Combine(Path.GetTempPath(), "murim-bld-05-" + Guid.NewGuid().ToString("N"));
            string tempPng = Path.Combine(tempDir, layerFileName);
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

                LogAssert.Expect(LogType.Error, new Regex("missing required Valley art layers"));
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

        [Test]
        public void T_BLD_02_NoReferenceAssetInAssetsAndPackedTexturesComeOnlyFromValleyArt()
        {
            EnsureReleaseBuildForCurrentRun();

            Assert.That(Directory.Exists(ReferenceDirectory), Is.True, "docs/references/ directory missing.");
            var referenceHashes = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string refFile in Directory.EnumerateFiles(ReferenceDirectory, "*", SearchOption.AllDirectories))
            {
                if (string.Equals(Path.GetFileName(refFile), ".gitkeep", StringComparison.Ordinal))
                {
                    continue;
                }

                string hash = ComputeSha256Hex(refFile);
                referenceHashes[hash] = refFile.Replace('\\', '/');
            }

            Assert.That(referenceHashes.Count, Is.GreaterThan(0), "No reference files found to verify against.");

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

            string reportJson = File.ReadAllText(BuildScript.BuildReportPath);
            BuildScript.BuildReportMetadata report = JsonUtility.FromJson<BuildScript.BuildReportMetadata>(reportJson);
            Assert.That(report, Is.Not.Null);
            Assert.That(report.packedAssets, Is.Not.Null);

            var packedValleyTextures = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < report.packedAssets.Length; i++)
            {
                string assetPath = report.packedAssets[i].Replace('\\', '/');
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
                        assetPath.StartsWith(ValleyArtPrefix, StringComparison.Ordinal),
                        Is.True,
                        $"Unexpected packed texture outside {ValleyArtPrefix}: {assetPath}");
                    packedValleyTextures.Add(assetPath);
                }
            }

            for (int i = 0; i < BuildScript.RequiredValleyLayerFiles.Length; i++)
            {
                string expectedPath = ValleyArtPrefix + BuildScript.RequiredValleyLayerFiles[i];
                Assert.That(
                    packedValleyTextures.Contains(expectedPath),
                    Is.True,
                    $"Expected Valley art texture missing from build report: {expectedPath}");
            }
        }

        [Test]
        public void T_BLD_04_ReleaseBuildMurimViewDllExcludesDevCaptureType()
        {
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
