using System;
using System.Collections.Generic;
using System.IO;
using Murim.Core.World;
using Murim.View;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace Murim.Editor
{
    public static class BuildScript
    {
        public const string ValleyScenePath = "Assets/Scenes/Valley.unity";
        public const string WorldArtDirectory = "Assets/Resources/Art/World";
        public const string GroundArtDirectory = "Assets/Resources/Art/Ground";
        public const string OccludersArtDirectory = "Assets/Resources/Art/Occluders";
        public const string OutputExecutablePath = "Builds/Windows/MurimLifeGame.exe";
        public const string BuildReportPath = "artifacts/build/v0.4.0-build-report.json";

        public static readonly string[] RequiredArtFiles = CreateRequiredArtFiles();

        private static string[] CreateRequiredArtFiles()
        {
            WorldSpriteEntry[] mistEntries = WorldMapTable.Entries;
            RegionData[] regions = WorldData.Shipped.Regions;
            var files = new List<string>(mistEntries.Length + (regions.Length * 2));

            for (int i = 0; i < mistEntries.Length; i++)
            {
                files.Add(WorldArtDirectory + "/" + mistEntries[i].ResourceName + ".png");
            }

            for (int i = 0; i < regions.Length; i++)
            {
                files.Add(GroundArtDirectory + "/" + regions[i].GroundResource + ".png");
            }

            for (int i = 0; i < regions.Length; i++)
            {
                files.Add(OccludersArtDirectory + "/" + regions[i].OccluderAtlasResource + ".png");
            }

            return files.ToArray();
        }

        [Serializable]
        public sealed class BuildReportMetadata
        {
            public string bundleVersion;
            public string target;
            public string outputPath;
            public string options;
            public string[] scenes;
            public string[] packedAssets;
        }

        public static BuildPlayerOptions CreateWindowsReleaseBuildOptions()
        {
            return new BuildPlayerOptions
            {
                scenes = new[] { ValleyScenePath },
                locationPathName = OutputExecutablePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };
        }

        public static List<string> FindMissingArt()
        {
            var missing = new List<string>();
            for (int i = 0; i < RequiredArtFiles.Length; i++)
            {
                string path = RequiredArtFiles[i];
                if (!File.Exists(path))
                {
                    missing.Add(path);
                }
            }

            return missing;
        }

        [MenuItem("Murim/Build/Windows Release")]
        public static void BuildWindowsRelease()
        {
            ValidateBuildInputs();

            BuildPlayerOptions buildOptions = CreateWindowsReleaseBuildOptions();
            string outputDirectory = Path.GetDirectoryName(buildOptions.locationPathName);
            if (!string.IsNullOrEmpty(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException($"Windows release build failed with result: {report.summary.result}");
            }

            WriteBuildReport(buildOptions, report);
        }

        private static void ValidateBuildInputs()
        {
            if (!File.Exists(ValleyScenePath))
            {
                throw new FileNotFoundException($"Required scene missing: {ValleyScenePath}");
            }

            List<string> missingArt = FindMissingArt();
            if (missingArt.Count > 0)
            {
                string missingList = string.Join(", ", missingArt);
                Debug.LogError($"Build aborted; missing required art: {missingList}");
                throw new InvalidOperationException($"Missing required art ({missingArt.Count}): {missingList}");
            }
        }

        private static void WriteBuildReport(BuildPlayerOptions buildOptions, BuildReport report)
        {
            var packedSet = new SortedSet<string>(StringComparer.Ordinal);
            if (report != null && report.packedAssets != null)
            {
                for (int i = 0; i < report.packedAssets.Length; i++)
                {
                    PackedAssets chunk = report.packedAssets[i];
                    if (chunk == null || chunk.contents == null)
                    {
                        continue;
                    }

                    for (int j = 0; j < chunk.contents.Length; j++)
                    {
                        AddNormalizedAssetPath(packedSet, chunk.contents[j].sourceAssetPath);
                    }
                }
            }

            if (packedSet.Count == 0)
            {
                CollectFallbackPackedAssets(buildOptions, packedSet);
            }

            var packedArray = new string[packedSet.Count];
            packedSet.CopyTo(packedArray);

            var metadata = new BuildReportMetadata
            {
                bundleVersion = PlayerSettings.bundleVersion,
                target = buildOptions.target.ToString(),
                outputPath = buildOptions.locationPathName.Replace('\\', '/'),
                options = buildOptions.options == BuildOptions.None ? "BuildOptions.None" : buildOptions.options.ToString(),
                scenes = buildOptions.scenes,
                packedAssets = packedArray,
            };

            string reportDir = Path.GetDirectoryName(BuildReportPath);
            if (!string.IsNullOrEmpty(reportDir))
            {
                Directory.CreateDirectory(reportDir);
            }

            File.WriteAllText(BuildReportPath, JsonUtility.ToJson(metadata, true) + "\n");
        }

        private static void CollectFallbackPackedAssets(BuildPlayerOptions buildOptions, SortedSet<string> packedSet)
        {
            var rootSet = new SortedSet<string>(StringComparer.Ordinal);

            if (buildOptions.scenes != null)
            {
                for (int i = 0; i < buildOptions.scenes.Length; i++)
                {
                    AddNormalizedAssetPath(rootSet, buildOptions.scenes[i]);
                }
            }

            if (Directory.Exists("Assets"))
            {
                var resourcesDirs = new List<string>();
                foreach (string dir in Directory.EnumerateDirectories("Assets", "Resources", SearchOption.AllDirectories))
                {
                    resourcesDirs.Add(dir.Replace('\\', '/'));
                }

                resourcesDirs.Sort(StringComparer.Ordinal);
                if (resourcesDirs.Count > 0)
                {
                    string[] guids = AssetDatabase.FindAssets(string.Empty, resourcesDirs.ToArray());
                    for (int i = 0; i < guids.Length; i++)
                    {
                        AddNormalizedAssetPath(rootSet, AssetDatabase.GUIDToAssetPath(guids[i]));
                    }
                }
            }

            UnityEngine.Object[] preloadedAssets = PlayerSettings.GetPreloadedAssets();
            if (preloadedAssets != null)
            {
                for (int i = 0; i < preloadedAssets.Length; i++)
                {
                    AddObjectAssetPath(rootSet, preloadedAssets[i]);
                }
            }

            AddObjectAssetPath(rootSet, GraphicsSettings.defaultRenderPipeline);
            AddObjectAssetPath(rootSet, QualitySettings.renderPipeline);

            if (rootSet.Count == 0)
            {
                return;
            }

            var rootArray = new string[rootSet.Count];
            rootSet.CopyTo(rootArray);

            string[] dependencies = AssetDatabase.GetDependencies(rootArray, true);
            if (dependencies != null)
            {
                for (int i = 0; i < dependencies.Length; i++)
                {
                    AddNormalizedAssetPath(packedSet, dependencies[i]);
                }
            }
        }

        private static void AddObjectAssetPath(SortedSet<string> targetSet, UnityEngine.Object asset)
        {
            if (asset != null)
            {
                AddNormalizedAssetPath(targetSet, AssetDatabase.GetAssetPath(asset));
            }
        }

        private static void AddNormalizedAssetPath(SortedSet<string> targetSet, string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                return;
            }

            string normalized = assetPath.Replace('\\', '/');
            if (!AssetDatabase.IsValidFolder(normalized))
            {
                targetSet.Add(normalized);
            }
        }
    }
}
