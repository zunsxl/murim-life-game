using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Murim.Editor
{
    public static class BuildScript
    {
        public const string ValleyScenePath = "Assets/Scenes/Valley.unity";
        public const string ValleyArtDirectory = "Assets/Resources/Art/Valley";
        public const string OutputExecutablePath = "Builds/Windows/MurimLifeGame.exe";
        public const string BuildReportPath = "artifacts/build/v0.1.0-build-report.json";

        public static readonly string[] RequiredValleyLayerFiles =
        {
            "art001_base_terrain.png",
            "art003_stream_river.png",
            "art003_waterfall.png",
            "art002_slope_upper_terrace.png",
            "art002_slope_north_riverbank.png",
            "art004_spring_pool.png",
            "art007_bamboo_rear.png",
            "art006_trees_backdrop.png",
            "art007_bamboo_front.png",
            "art005_rocks_ridge_crags.png",
            "art006_trees_ridge.png",
            "art005_rocks_waterfall_gorge.png",
            "art005_rocks_mid_left.png",
            "art005_rocks_east_clearing.png",
            "art005_rocks_north_bank.png",
            "art005_rocks_south_bank.png",
            "art008_wildflowers.png",
            "art008_ferns.png",
            "art008_shrubs.png",
            "art006_trees_mid_left_pine.png",
            "art006_trees_left_blossom.png",
            "art004_central_pine.png",
        };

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

        public static List<string> FindMissingValleyLayers()
        {
            var missing = new List<string>();
            for (int i = 0; i < RequiredValleyLayerFiles.Length; i++)
            {
                string fileName = RequiredValleyLayerFiles[i];
                string path = Path.Combine(ValleyArtDirectory, fileName);
                if (!File.Exists(path))
                {
                    missing.Add(fileName);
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

            List<string> missingLayers = FindMissingValleyLayers();
            if (missingLayers.Count > 0)
            {
                string missingList = string.Join(", ", missingLayers);
                Debug.LogError($"Build aborted; missing required Valley art layers: {missingList}");
                throw new InvalidOperationException($"Missing required Valley art layers ({missingLayers.Count}): {missingList}");
            }
        }

        private static void WriteBuildReport(BuildPlayerOptions buildOptions, BuildReport report)
        {
            var packedSet = new SortedSet<string>(StringComparer.Ordinal);
            if (report.packedAssets != null)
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
                        string assetPath = chunk.contents[j].sourceAssetPath;
                        if (!string.IsNullOrEmpty(assetPath))
                        {
                            packedSet.Add(assetPath.Replace('\\', '/'));
                        }
                    }
                }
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
    }
}
