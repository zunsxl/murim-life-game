using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Murim.Core.Camera;
using Murim.Core.World;
using Murim.View;
using Murim.View.Dev;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Murim.Tests.Engine.Art
{
    [Category("Art")]
    public sealed class WorldArtPlayModeTests
    {
        private const int CaptureWidth = 1920;
        private const int CaptureHeight = 1080;
        private const float WorldTol = 0.001f;
        private const string CaptureDirectory = "artifacts/capture";
        private const string GeographyReferenceDirectory = "docs/references/v0.3.0/geography";
        private const string MasterReferenceDirectory = "docs/references/v0.3.0/master";

        private static readonly int[] RegionCols = { 0, 0, 1, 1, 1, 0, -1, -1, -1 };
        private static readonly int[] RegionRows = { 0, 1, 1, 0, -1, -1, -1, 0, 1 };

        private static readonly (string Label, int DirX, int DirY)[] PerimeterStops =
        {
            ("n", 0, 1),
            ("e", 1, 0),
            ("s", 0, -1),
            ("w", -1, 0),
            ("nw", -1, 1),
            ("ne", 1, 1),
            ("se", 1, -1),
            ("sw", -1, -1),
        };

        private static readonly (string Suffix, float X, float Y)[] Region000Landmarks =
        {
            ("hero-pine", -36f, -4f),
            ("waterfall", 345f, 60f),
            ("west-bend", -600f, -240f),
            ("rear-bamboo", 350f, 240f),
        };

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            ValleyBootstrap.DataOverride = null;
            ValleyBootstrap.ArtLoaderOverride = null;

            ValleyBootstrap[] bootstraps = UnityEngine.Object.FindObjectsByType<ValleyBootstrap>(FindObjectsSortMode.None);
            for (int i = 0; i < bootstraps.Length; i++)
            {
                if (bootstraps[i] != null)
                {
                    UnityEngine.Object.DestroyImmediate(bootstraps[i].gameObject);
                }
            }

            Scene valleyScene = SceneManager.GetSceneByName("Valley");
            if (valleyScene.IsValid() && valleyScene.isLoaded)
            {
                Scene emptyScene = SceneManager.CreateScene("EmptyTeardown_" + Guid.NewGuid().ToString("N"));
                SceneManager.SetActiveScene(emptyScene);
                yield return SceneManager.UnloadSceneAsync(valleyScene);
            }
        }

        [UnityTest]
        public IEnumerator T_ART_04_ValleyLoadsDerivedRegionsAndMistAndGeneratesReviewCaptures()
        {
            // T-ART-04 (F-01, F-07, RC-2, ART-018, ART-019, ART-020)
            var observedWarnings = new List<string>();
            Application.LogCallback logHandler = (condition, _, type) =>
            {
                if (type == LogType.Warning && condition.Contains("World art missing"))
                {
                    observedWarnings.Add(condition);
                }
            };

            Application.logMessageReceived += logHandler;
            try
            {
                yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
                yield return null;

                Assert.That(observedWarnings, Is.Empty, "Unexpected World art missing warning(s): " + string.Join("; ", observedWarnings));

                Scene activeScene = SceneManager.GetActiveScene();
                GameObject[] roots = activeScene.GetRootGameObjects();
                Assert.That(roots.Length, Is.EqualTo(1));
                Assert.That(roots[0].name, Is.EqualTo("Valley"));

                ValleyBootstrap bootstrap = roots[0].GetComponent<ValleyBootstrap>();
                Assert.That(bootstrap, Is.Not.Null);
                Assert.That(bootstrap.MainCamera, Is.Not.Null);
                Assert.That(bootstrap.CameraRig, Is.Not.Null);
                Assert.That(bootstrap.BuiltWorld, Is.Not.Null);

                WorldData world = bootstrap.WorldData;
                int expectedDerivedCount = 0;
                int expectedBaseCount = 0;
                int expectedCanopyCount = 0;
                for (int r = 0; r < world.Regions.Length; r++)
                {
                    RegionData reg = world.Regions[r];
                    if (!reg.Derived)
                    {
                        continue;
                    }

                    expectedDerivedCount++;
                    expectedBaseCount += reg.Occluders.Length;
                    for (int j = 0; j < reg.Occluders.Length; j++)
                    {
                        if (reg.Occluders[j].HasCanopy)
                        {
                            expectedCanopyCount++;
                        }
                    }
                }

                Assert.That(expectedDerivedCount, Is.GreaterThanOrEqualTo(2));
                Assert.That(bootstrap.BuiltWorld.GroundPlateCount, Is.EqualTo(expectedDerivedCount));
                Assert.That(bootstrap.BuiltWorld.BaseSpriteCount, Is.EqualTo(expectedBaseCount));
                Assert.That(bootstrap.BuiltWorld.CanopySpriteCount, Is.EqualTo(expectedCanopyCount));
                Assert.That(bootstrap.BuiltWorld.MistSpriteCount, Is.EqualTo(WorldMapTable.Entries.Length));

                SpriteRenderer[] renderers = roots[0].GetComponentsInChildren<SpriteRenderer>(true);
                Assert.That(
                    renderers.Length,
                    Is.EqualTo(expectedDerivedCount + expectedBaseCount + expectedCanopyCount + WorldMapTable.Entries.Length));

                var byName = new Dictionary<string, SpriteRenderer>(StringComparer.Ordinal);
                for (int i = 0; i < renderers.Length; i++)
                {
                    SpriteRenderer sr = renderers[i];
                    Assert.That(sr.sprite, Is.Not.Null, $"{sr.gameObject.name} sprite is null.");
                    Assert.That(sr.sprite.texture, Is.Not.Null, $"{sr.gameObject.name} texture is null.");
                    Assert.That(sr.sharedMaterial, Is.Not.Null, $"{sr.gameObject.name} material is null.");
                    Assert.That(sr.sharedMaterial.name, Is.EqualTo("ValleySpriteUnlit"), sr.gameObject.name);
                    Assert.That(
                        sr.sharedMaterial.shader.name,
                        Is.EqualTo("Universal Render Pipeline/2D/Sprite-Unlit-Default"),
                        sr.gameObject.name);
                    Assert.That(sr.sortingLayerID, Is.EqualTo(0), sr.gameObject.name);
                    byName[sr.gameObject.name] = sr;
                }

                for (int i = 0; i < WorldMapTable.Entries.Length; i++)
                {
                    WorldSpriteEntry entry = WorldMapTable.Entries[i];
                    Assert.That(byName.TryGetValue(entry.ResourceName, out SpriteRenderer mistSr), Is.True, entry.ResourceName);
                    Assert.That(mistSr.sortingOrder, Is.EqualTo(WorldMapTable.MistSortingOrder), entry.ResourceName);
                    Bounds mistBounds = mistSr.bounds;
                    float overlapX = Mathf.Min(mistBounds.max.x, 28.8f) - Mathf.Max(mistBounds.min.x, -28.8f);
                    float overlapY = Mathf.Min(mistBounds.max.y, 16.2f) - Mathf.Max(mistBounds.min.y, -16.2f);
                    Assert.That(overlapX <= WorldTol || overlapY <= WorldTol, Is.True, entry.ResourceName);
                }

                for (int r = 0; r < world.Regions.Length; r++)
                {
                    RegionData reg = world.Regions[r];
                    if (!reg.Derived)
                    {
                        continue;
                    }

                    Assert.That(byName.TryGetValue(reg.GroundResource, out SpriteRenderer groundSr), Is.True, reg.GroundResource);
                    Assert.That(groundSr.sortingOrder, Is.EqualTo(0), reg.GroundResource);
                    RectCu expectedRect = WorldData.RegionRect(r);
                    Assert.That(groundSr.bounds.min.x, Is.EqualTo(expectedRect.MinX / 100f).Within(WorldTol), reg.GroundResource);
                    Assert.That(groundSr.bounds.max.x, Is.EqualTo(expectedRect.MaxX / 100f).Within(WorldTol), reg.GroundResource);
                    Assert.That(groundSr.bounds.min.y, Is.EqualTo(expectedRect.MinY / 100f).Within(WorldTol), reg.GroundResource);
                    Assert.That(groundSr.bounds.max.y, Is.EqualTo(expectedRect.MaxY / 100f).Within(WorldTol), reg.GroundResource);
                }

                bootstrap.CameraRig.enabled = false;
                Directory.CreateDirectory(CaptureDirectory);

                float[] zooms = { 1.0f, 1.5f, 3.0f };
                string[] zoomTags = { "z10", "z15", "z30" };

                // 1. Capture every Derived region at center at zoom 1.0, 1.5, 3.0 + comparisons.
                for (int r = 0; r < world.Regions.Length; r++)
                {
                    RegionData reg = world.Regions[r];
                    if (!reg.Derived)
                    {
                        continue;
                    }

                    RectCu rect = WorldData.RegionRect(r);
                    float cx = (rect.MinX + rect.MaxX) * 0.5f;
                    float cy = (rect.MinY + rect.MaxY) * 0.5f;

                    byte[][] zoomCaptures = new byte[zooms.Length][];
                    for (int z = 0; z < zooms.Length; z++)
                    {
                        bootstrap.CameraRig.SetState(new ViewState(cx, cy, zooms[z]));
                        yield return null;

                        string fileName = string.Format(CultureInfo.InvariantCulture, "v0.3.0-region-00{0}-{1}.png", r, zoomTags[z]);
                        string filePath = Path.Combine(CaptureDirectory, fileName);
                        DevCapture.CaptureToFile(bootstrap.MainCamera, filePath);
                        Assert.That(File.Exists(filePath), Is.True, $"Missing capture: {filePath}");

                        byte[] bytes = File.ReadAllBytes(filePath);
                        AssertCaptureIsNonBlackAndNonUniform(bytes, fileName);
                        zoomCaptures[z] = bytes;
                    }

                    Assert.That(zoomCaptures[0], Is.Not.EqualTo(zoomCaptures[1]), $"z10 and z15 captures matched for REGION_{r:D3}");
                    Assert.That(zoomCaptures[1], Is.Not.EqualTo(zoomCaptures[2]), $"z15 and z30 captures matched for REGION_{r:D3}");
                    Assert.That(zoomCaptures[0], Is.Not.EqualTo(zoomCaptures[2]), $"z10 and z30 captures matched for REGION_{r:D3}");

                    string z10Path = Path.Combine(CaptureDirectory, $"v0.3.0-region-00{r}-z10.png");
                    string geoPath = Path.Combine(GeographyReferenceDirectory, $"region_00{r}.png");
                    Assert.That(File.Exists(geoPath), Is.True, $"Missing geography reference: {geoPath}");

                    string comparePath = Path.Combine(CaptureDirectory, $"v0.3.0-region-00{r}-compare.png");
                    string overlayPath = Path.Combine(CaptureDirectory, $"v0.3.0-region-00{r}-overlay.png");
                    WriteComparisonAndOverlay(z10Path, geoPath, comparePath, overlayPath);

                    string masterPath = Path.Combine(MasterReferenceDirectory, $"region_00{r}_master.png");
                    if (File.Exists(masterPath))
                    {
                        string masterComparePath = Path.Combine(CaptureDirectory, $"v0.3.0-region-00{r}-master-compare.png");
                        WriteComparisonAndOverlay(z10Path, masterPath, masterComparePath, overlayOutputPath: null);
                    }
                }

                // 2. Outer perimeter stops bordering derived regions at z = 1.0, 1.5, 3.0.
                float margin = bootstrap.CameraRig.Tunables.PerimeterMistMarginCu;
                for (int p = 0; p < PerimeterStops.Length; p++)
                {
                    (string label, int dirX, int dirY) = PerimeterStops[p];
                    if (!BordersAnyDerivedRegion(world, dirX, dirY))
                    {
                        continue;
                    }

                    for (int z = 0; z < zooms.Length; z++)
                    {
                        WorldBounds.ComputeMaxCenterOffset(zooms[z], margin, out float maxX, out float maxY);
                        float stopX = dirX * maxX;
                        float stopY = dirY * maxY;
                        bootstrap.CameraRig.SetState(new ViewState(stopX, stopY, zooms[z]));
                        yield return null;

                        string fileName = $"v0.3.0-perimeter-{label}-{zoomTags[z]}.png";
                        string filePath = Path.Combine(CaptureDirectory, fileName);
                        DevCapture.CaptureToFile(bootstrap.MainCamera, filePath);
                        Assert.That(File.Exists(filePath), Is.True, $"Missing perimeter capture: {filePath}");
                        AssertCaptureIsNonBlackAndNonUniform(File.ReadAllBytes(filePath), fileName);
                    }
                }

                // 3. REGION_000 landmarks at zoom 3.0.
                if (world.Regions[0].Derived)
                {
                    byte[] prevLandmark = null;
                    for (int i = 0; i < Region000Landmarks.Length; i++)
                    {
                        (string suffix, float lx, float ly) = Region000Landmarks[i];
                        bootstrap.CameraRig.SetState(new ViewState(lx, ly, 3.0f));
                        yield return null;

                        string fileName = $"v0.3.0-landmark-000-{suffix}-z30.png";
                        string filePath = Path.Combine(CaptureDirectory, fileName);
                        DevCapture.CaptureToFile(bootstrap.MainCamera, filePath);
                        Assert.That(File.Exists(filePath), Is.True, $"Missing landmark capture: {filePath}");

                        byte[] bytes = File.ReadAllBytes(filePath);
                        AssertCaptureIsNonBlackAndNonUniform(bytes, fileName);
                        if (prevLandmark != null)
                        {
                            Assert.That(bytes, Is.Not.EqualTo(prevLandmark), $"Landmark {suffix} capture unexpectedly matched previous landmark.");
                        }

                        prevLandmark = bytes;
                    }
                }
            }
            finally
            {
                Application.logMessageReceived -= logHandler;
            }
        }

        private static bool BordersAnyDerivedRegion(WorldData world, int dirX, int dirY)
        {
            for (int r = 0; r < world.Regions.Length; r++)
            {
                if (!world.Regions[r].Derived)
                {
                    continue;
                }

                bool matchesX = dirX == 0 || RegionCols[r] == dirX;
                bool matchesY = dirY == 0 || RegionRows[r] == dirY;
                if (matchesX && matchesY)
                {
                    return true;
                }
            }

            return false;
        }

        private static void WriteComparisonAndOverlay(
            string runtimeCapturePath,
            string referencePath,
            string compareOutputPath,
            string overlayOutputPath)
        {
            var runtimeTex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            var refTex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            var compareTex = new Texture2D(CaptureWidth * 2, CaptureHeight, TextureFormat.RGB24, false);
            Texture2D overlayTex = overlayOutputPath != null
                ? new Texture2D(CaptureWidth, CaptureHeight, TextureFormat.RGB24, false)
                : null;

            try
            {
                Assert.That(ImageConversion.LoadImage(runtimeTex, File.ReadAllBytes(runtimeCapturePath)), Is.True);
                Assert.That(ImageConversion.LoadImage(refTex, File.ReadAllBytes(referencePath)), Is.True);
                Assert.That(runtimeTex.width, Is.EqualTo(CaptureWidth));
                Assert.That(runtimeTex.height, Is.EqualTo(CaptureHeight));

                Color32[] runtimePixels = runtimeTex.GetPixels32();
                Color32[] refScaled = DownsampleBilinear(refTex.GetPixels32(), refTex.width, refTex.height, CaptureWidth, CaptureHeight);

                var comparePixels = new Color32[CaptureWidth * 2 * CaptureHeight];
                Color32[] overlayPixels = overlayTex != null ? new Color32[CaptureWidth * CaptureHeight] : null;

                for (int y = 0; y < CaptureHeight; y++)
                {
                    int srcRow = y * CaptureWidth;
                    int cmpRow = y * CaptureWidth * 2;
                    for (int x = 0; x < CaptureWidth; x++)
                    {
                        Color32 refPx = refScaled[srcRow + x];
                        Color32 runPx = runtimePixels[srcRow + x];
                        comparePixels[cmpRow + x] = refPx;
                        comparePixels[cmpRow + CaptureWidth + x] = runPx;

                        if (overlayPixels != null)
                        {
                            overlayPixels[srcRow + x] = new Color32(
                                (byte)((refPx.r + runPx.r) >> 1),
                                (byte)((refPx.g + runPx.g) >> 1),
                                (byte)((refPx.b + runPx.b) >> 1),
                                255);
                        }
                    }
                }

                compareTex.SetPixels32(comparePixels);
                compareTex.Apply(false, false);
                File.WriteAllBytes(compareOutputPath, ImageConversion.EncodeToPNG(compareTex));
                Assert.That(File.Exists(compareOutputPath), Is.True);

                if (overlayTex != null)
                {
                    overlayTex.SetPixels32(overlayPixels);
                    overlayTex.Apply(false, false);
                    File.WriteAllBytes(overlayOutputPath, ImageConversion.EncodeToPNG(overlayTex));
                    Assert.That(File.Exists(overlayOutputPath), Is.True);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(runtimeTex);
                UnityEngine.Object.DestroyImmediate(refTex);
                UnityEngine.Object.DestroyImmediate(compareTex);
                if (overlayTex != null)
                {
                    UnityEngine.Object.DestroyImmediate(overlayTex);
                }
            }
        }

        private static Color32[] DownsampleBilinear(Color32[] src, int srcW, int srcH, int dstW, int dstH)
        {
            if (srcW == dstW && srcH == dstH)
            {
                return src;
            }

            var dst = new Color32[dstW * dstH];
            for (int y = 0; y < dstH; y++)
            {
                float sy = ((y + 0.5f) * srcH / dstH) - 0.5f;
                int y0 = Mathf.Clamp(Mathf.FloorToInt(sy), 0, srcH - 1);
                int y1 = Mathf.Min(y0 + 1, srcH - 1);
                float ty = Mathf.Clamp01(sy - y0);

                for (int x = 0; x < dstW; x++)
                {
                    float sx = ((x + 0.5f) * srcW / dstW) - 0.5f;
                    int x0 = Mathf.Clamp(Mathf.FloorToInt(sx), 0, srcW - 1);
                    int x1 = Mathf.Min(x0 + 1, srcW - 1);
                    float tx = Mathf.Clamp01(sx - x0);

                    Color32 c00 = src[(y0 * srcW) + x0];
                    Color32 c10 = src[(y0 * srcW) + x1];
                    Color32 c01 = src[(y1 * srcW) + x0];
                    Color32 c11 = src[(y1 * srcW) + x1];

                    float w00 = (1f - tx) * (1f - ty);
                    float w10 = tx * (1f - ty);
                    float w01 = (1f - tx) * ty;
                    float w11 = tx * ty;

                    byte r = (byte)Mathf.RoundToInt((c00.r * w00) + (c10.r * w10) + (c01.r * w01) + (c11.r * w11));
                    byte g = (byte)Mathf.RoundToInt((c00.g * w00) + (c10.g * w10) + (c01.g * w01) + (c11.g * w11));
                    byte b = (byte)Mathf.RoundToInt((c00.b * w00) + (c10.b * w10) + (c01.b * w01) + (c11.b * w11));
                    dst[(y * dstW) + x] = new Color32(r, g, b, 255);
                }
            }

            return dst;
        }

        private static void AssertCaptureIsNonBlackAndNonUniform(byte[] pngBytes, string label)
        {
            Assert.That(pngBytes, Is.Not.Null.And.Length.GreaterThan(0), label);
            var decoded = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                Assert.That(ImageConversion.LoadImage(decoded, pngBytes), Is.True, label);
                Assert.That(decoded.width, Is.EqualTo(CaptureWidth), label);
                Assert.That(decoded.height, Is.EqualTo(CaptureHeight), label);

                Color32[] pixels = decoded.GetPixels32();
                bool hasNonBlack = false;
                Color32 first = pixels[0];
                bool hasVariation = false;
                for (int i = 0; i < pixels.Length; i++)
                {
                    Color32 c = pixels[i];
                    if (c.r > 0 || c.g > 0 || c.b > 0)
                    {
                        hasNonBlack = true;
                    }

                    if (c.r != first.r || c.g != first.g || c.b != first.b)
                    {
                        hasVariation = true;
                    }

                    if (hasNonBlack && hasVariation)
                    {
                        break;
                    }
                }

                Assert.That(hasNonBlack, Is.True, $"{label} must not be solid black.");
                Assert.That(hasVariation, Is.True, $"{label} must not be uniform.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(decoded);
            }
        }
    }
}
