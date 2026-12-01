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
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Murim.Tests.Engine.Art
{
    [Category("Art")]
    public sealed class WorldArtPlayModeTests : InputTestFixture
    {
        private const int CaptureWidth = 1920;
        private const int CaptureHeight = 1080;
        private const int OverviewWidth = 3840;
        private const int OverviewHeight = 2160;
        private const float OverviewOrthographicSize = 16.2f;
        private const float WorldTol = 0.001f;
        private const string CaptureDirectory = "artifacts/capture";
        private const string GeographyReferenceDirectory = "docs/references/v0.3.0/geography";
        private const string V030MasterReferenceDirectory = "docs/references/v0.3.0/master";
        private const string MasterReferenceDirectory = "docs/references/v0.4.0/master";

        private static readonly int[] RegionCols = { 0, 0, 1, 1, 1, 0, -1, -1, -1 };
        private static readonly int[] RegionRows = { 0, 1, 1, 0, -1, -1, -1, 0, 1 };

        private static readonly (int RegA, int RegB, bool IsVerticalSeam)[] InternalJoins =
        {
            // 6 west-east joins
            (8, 1, true),
            (1, 2, true),
            (7, 0, true),
            (0, 3, true),
            (6, 5, true),
            (5, 4, true),

            // 6 north-south joins
            (8, 7, false),
            (7, 6, false),
            (1, 0, false),
            (0, 5, false),
            (2, 3, false),
            (3, 4, false),
        };

        private static readonly (string Tag, float X, float Y)[] Region004Groves =
        {
            ("a", 1500f, -900f),
            ("b", 1900f, -1100f),
            ("c", 2300f, -900f),
        };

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

        private Keyboard _keyboard;
        private GameObject _overviewCameraObject;
        private RenderTexture _overviewRenderTexture;

        public override void Setup()
        {
            base.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            DevCollisionOverlay.FocusOverrideForTests = true;
        }

        [UnityTearDown]
        public IEnumerator TearDownValleyScene()
        {
            DevCollisionOverlay.FocusOverrideForTests = null;
            ValleyBootstrap.DataOverride = null;
            ValleyBootstrap.ArtLoaderOverride = null;

            if (_overviewCameraObject != null)
            {
                UnityEngine.Object.DestroyImmediate(_overviewCameraObject);
                _overviewCameraObject = null;
            }

            if (_overviewRenderTexture != null)
            {
                _overviewRenderTexture.Release();
                UnityEngine.Object.DestroyImmediate(_overviewRenderTexture);
                _overviewRenderTexture = null;
            }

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
            // T-ART-04 (F-01, F-02, F-03, F-04, F-05, F-07, EC-1, EC-3, EC-5, RC-2, RC-3, RC-4, RC-7, RC-8, ART-018, ART-019, ART-020)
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

                Assert.That(expectedDerivedCount, Is.EqualTo(WorldData.RegionCount));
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
                byte[] region000Z10Bytes = null;

                // 1. Per-region captures at zoom 1.0, 1.5, 3.0 + macro geography, before-and-after, and master fidelity.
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

                        string fileName = string.Format(CultureInfo.InvariantCulture, "v0.4.0-region-00{0}-{1}.png", r, zoomTags[z]);
                        zoomCaptures[z] = CaptureAndValidate(bootstrap.MainCamera, fileName);
                    }

                    Assert.That(zoomCaptures[0], Is.Not.EqualTo(zoomCaptures[1]), $"z10 and z15 captures matched for REGION_{r:D3}");
                    Assert.That(zoomCaptures[1], Is.Not.EqualTo(zoomCaptures[2]), $"z15 and z30 captures matched for REGION_{r:D3}");
                    Assert.That(zoomCaptures[0], Is.Not.EqualTo(zoomCaptures[2]), $"z10 and z30 captures matched for REGION_{r:D3}");

                    if (r == 0)
                    {
                        region000Z10Bytes = zoomCaptures[0];
                    }

                    string z10FileName = string.Format(CultureInfo.InvariantCulture, "v0.4.0-region-00{0}-z10.png", r);
                    string z10Path = Path.Combine(CaptureDirectory, z10FileName);

                    string geoFileName = string.Format(CultureInfo.InvariantCulture, "region_00{0}.png", r);
                    string geoPath = Path.Combine(GeographyReferenceDirectory, geoFileName);
                    Assert.That(File.Exists(geoPath), Is.True, $"Missing geography reference: {geoFileName}");

                    string comparePath = Path.Combine(
                        CaptureDirectory,
                        string.Format(CultureInfo.InvariantCulture, "v0.4.0-region-00{0}-compare.png", r));
                    string overlayPath = Path.Combine(
                        CaptureDirectory,
                        string.Format(CultureInfo.InvariantCulture, "v0.4.0-region-00{0}-overlay.png", r));
                    WriteComparisonAndOverlay(z10Path, geoPath, comparePath, overlayPath);

                    string masterFileName = string.Format(CultureInfo.InvariantCulture, "region_00{0}_master.png", r);

                    string v030MasterPath = Path.Combine(V030MasterReferenceDirectory, masterFileName);
                    Assert.That(File.Exists(v030MasterPath), Is.True, $"Missing v0.3.0 master reference: {masterFileName}");
                    string beforeAfterPath = Path.Combine(
                        CaptureDirectory,
                        string.Format(CultureInfo.InvariantCulture, "v0.4.0-region-00{0}-before-after.png", r));
                    WriteComparisonAndOverlay(z10Path, v030MasterPath, beforeAfterPath, overlayOutputPath: null);

                    string v040MasterPath = Path.Combine(MasterReferenceDirectory, masterFileName);
                    Assert.That(File.Exists(v040MasterPath), Is.True, $"Missing v0.4.0 master reference: {masterFileName}");
                    string masterComparePath = Path.Combine(
                        CaptureDirectory,
                        string.Format(CultureInfo.InvariantCulture, "v0.4.0-region-00{0}-master-compare.png", r));
                    WriteComparisonAndOverlay(z10Path, v040MasterPath, masterComparePath, overlayOutputPath: null);
                }

                // 2. Full 3x3 overview at 3840x2160 using a test-owned orthographic camera.
                CaptureOverviewAndVerifyCleanup(bootstrap.MainCamera, "v0.4.0-overview-3x3.png");

                // 3. All 12 internal joins: q1/q2/q3 at zoom 1.5 and q2 at zoom 3.0 (48 files).
                float[] joinFractions = { 0.25f, 0.50f, 0.75f };
                string[] joinQuarterTags = { "q1", "q2", "q3" };
                for (int j = 0; j < InternalJoins.Length; j++)
                {
                    (int regA, int regB, bool isVerticalSeam) = InternalJoins[j];
                    RectCu rectA = WorldData.RegionRect(regA);
                    RectCu rectB = WorldData.RegionRect(regB);

                    if (isVerticalSeam)
                    {
                        Assert.That(rectA.MaxX, Is.EqualTo(rectB.MinX).Within(WorldTol), $"Vertical join {regA:D3}-{regB:D3} X mismatch.");
                        Assert.That(rectA.MinY, Is.EqualTo(rectB.MinY).Within(WorldTol), $"Vertical join {regA:D3}-{regB:D3} MinY mismatch.");
                        Assert.That(rectA.MaxY, Is.EqualTo(rectB.MaxY).Within(WorldTol), $"Vertical join {regA:D3}-{regB:D3} MaxY mismatch.");
                    }
                    else
                    {
                        Assert.That(rectA.MinY, Is.EqualTo(rectB.MaxY).Within(WorldTol), $"Horizontal join {regA:D3}-{regB:D3} Y mismatch.");
                        Assert.That(rectA.MinX, Is.EqualTo(rectB.MinX).Within(WorldTol), $"Horizontal join {regA:D3}-{regB:D3} MinX mismatch.");
                        Assert.That(rectA.MaxX, Is.EqualTo(rectB.MaxX).Within(WorldTol), $"Horizontal join {regA:D3}-{regB:D3} MaxX mismatch.");
                    }

                    for (int q = 0; q < joinFractions.Length; q++)
                    {
                        float jx = isVerticalSeam ? rectA.MaxX : Mathf.Lerp(rectA.MinX, rectA.MaxX, joinFractions[q]);
                        float jy = isVerticalSeam ? Mathf.Lerp(rectA.MinY, rectA.MaxY, joinFractions[q]) : rectA.MinY;
                        bootstrap.CameraRig.SetState(new ViewState(jx, jy, 1.5f));
                        yield return null;

                        string fileName = string.Format(
                            CultureInfo.InvariantCulture,
                            "v0.4.0-join-{0:D3}-{1:D3}-{2}-z15.png",
                            regA,
                            regB,
                            joinQuarterTags[q]);
                        CaptureAndValidate(bootstrap.MainCamera, fileName);
                    }

                    float midX = isVerticalSeam ? rectA.MaxX : (rectA.MinX + rectA.MaxX) * 0.5f;
                    float midY = isVerticalSeam ? (rectA.MinY + rectA.MaxY) * 0.5f : rectA.MinY;
                    bootstrap.CameraRig.SetState(new ViewState(midX, midY, 3.0f));
                    yield return null;

                    string z30FileName = string.Format(
                        CultureInfo.InvariantCulture,
                        "v0.4.0-join-{0:D3}-{1:D3}-q2-z30.png",
                        regA,
                        regB);
                    CaptureAndValidate(bootstrap.MainCamera, z30FileName);
                }

                // 4. Eastern transition centered on (960, 540) cu at zooms 1.0, 1.5, 3.0 (3 files).
                for (int z = 0; z < zooms.Length; z++)
                {
                    bootstrap.CameraRig.SetState(new ViewState(960f, 540f, zooms[z]));
                    yield return null;

                    string fileName = string.Format(CultureInfo.InvariantCulture, "v0.4.0-east-transition-{0}.png", zoomTags[z]);
                    CaptureAndValidate(bootstrap.MainCamera, fileName);
                }

                // 5. REGION_004 groves at zoom 3.0 (3 files).
                for (int g = 0; g < Region004Groves.Length; g++)
                {
                    (string tag, float gx, float gy) = Region004Groves[g];
                    bootstrap.CameraRig.SetState(new ViewState(gx, gy, 3.0f));
                    yield return null;

                    string fileName = string.Format(CultureInfo.InvariantCulture, "v0.4.0-grove-004-{0}-z30.png", tag);
                    CaptureAndValidate(bootstrap.MainCamera, fileName);
                }

                // 6. Outer perimeter stops bordering derived regions at z = 1.0, 1.5, 3.0 (24 files).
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

                        string fileName = string.Format(
                            CultureInfo.InvariantCulture,
                            "v0.4.0-perimeter-{0}-{1}.png",
                            label,
                            zoomTags[z]);
                        CaptureAndValidate(bootstrap.MainCamera, fileName);
                    }
                }

                // 7. REGION_000 landmarks at zoom 3.0 (4 files).
                if (world.Regions[0].Derived)
                {
                    byte[] prevLandmark = null;
                    for (int i = 0; i < Region000Landmarks.Length; i++)
                    {
                        (string suffix, float lx, float ly) = Region000Landmarks[i];
                        bootstrap.CameraRig.SetState(new ViewState(lx, ly, 3.0f));
                        yield return null;

                        string fileName = string.Format(CultureInfo.InvariantCulture, "v0.4.0-landmark-000-{0}-z30.png", suffix);
                        byte[] bytes = CaptureAndValidate(bootstrap.MainCamera, fileName);
                        if (prevLandmark != null)
                        {
                            Assert.That(bytes, Is.Not.EqualTo(prevLandmark), $"Landmark {suffix} capture unexpectedly matched previous landmark.");
                        }

                        prevLandmark = bytes;
                    }
                }

                // 8. Collision overlay captures (17 files): toggle ON via simulated F10, capture, then toggle OFF.
                DevCollisionOverlay overlay = bootstrap.GetComponent<DevCollisionOverlay>();
                Assert.That(overlay, Is.Not.Null, "Valley must carry DevCollisionOverlay.");
                Assert.That(overlay.IsVisible, Is.False, "Collision overlay must start off.");

                yield return PressAndReleaseKey(_keyboard.f10Key);
                Assert.That(overlay.IsBuilt, Is.True, "Collision overlay must build on F10.");
                Assert.That(overlay.IsVisible, Is.True, "Collision overlay must be visible after F10.");
                Assert.That(overlay.OverlayRenderer, Is.Not.Null);
                Assert.That(overlay.OverlayRenderer.enabled, Is.True, "Collision overlay renderer must be enabled.");

                // 8a. Per-region collision overlay at zoom 1.0 (9 files).
                for (int r = 0; r < world.Regions.Length; r++)
                {
                    RectCu rect = WorldData.RegionRect(r);
                    float cx = (rect.MinX + rect.MaxX) * 0.5f;
                    float cy = (rect.MinY + rect.MaxY) * 0.5f;
                    bootstrap.CameraRig.SetState(new ViewState(cx, cy, 1.0f));
                    yield return null;

                    string fileName = string.Format(CultureInfo.InvariantCulture, "v0.4.0-region-00{0}-collision.png", r);
                    byte[] bytes = CaptureAndValidate(bootstrap.MainCamera, fileName);
                    if (r == 0 && region000Z10Bytes != null)
                    {
                        Assert.That(bytes, Is.Not.EqualTo(region000Z10Bytes), "REGION_000 collision capture matched non-overlay capture.");
                    }
                }

                // 8b. Fords F1-F5 collision overlay at zoom 3.0 centered on each ford_fN_pass probe midpoint (5 files).
                for (int ford = 1; ford <= 5; ford++)
                {
                    string probeLabel = string.Format(CultureInfo.InvariantCulture, "ford_f{0}_pass", ford);
                    Assert.That(
                        TryFindProbeMidpoint(world, probeLabel, out float midX, out float midY),
                        Is.True,
                        $"Missing probe {probeLabel}");
                    bootstrap.CameraRig.SetState(new ViewState(midX, midY, 3.0f));
                    yield return null;

                    string fileName = string.Format(CultureInfo.InvariantCulture, "v0.4.0-ford-f{0}-collision-z30.png", ford);
                    CaptureAndValidate(bootstrap.MainCamera, fileName);
                }

                // 8c. REGION_004 groves collision overlay at zoom 3.0 (3 files).
                for (int g = 0; g < Region004Groves.Length; g++)
                {
                    (string tag, float gx, float gy) = Region004Groves[g];
                    bootstrap.CameraRig.SetState(new ViewState(gx, gy, 3.0f));
                    yield return null;

                    string fileName = string.Format(CultureInfo.InvariantCulture, "v0.4.0-grove-004-{0}-collision-z30.png", tag);
                    CaptureAndValidate(bootstrap.MainCamera, fileName);
                }

                // Toggle overlay OFF via simulated F10 and verify it is off afterward.
                yield return PressAndReleaseKey(_keyboard.f10Key);
                Assert.That(overlay.IsVisible, Is.False, "Collision overlay must be off after second F10.");
                Assert.That(overlay.OverlayRenderer.enabled, Is.False, "Collision overlay renderer must be disabled after second F10.");
            }
            finally
            {
                Application.logMessageReceived -= logHandler;
            }
        }

        private void CaptureOverviewAndVerifyCleanup(Camera mainCamera, string fileName)
        {
            string filePath = Path.Combine(CaptureDirectory, fileName);
            RenderTexture previousActive = RenderTexture.active;
            Texture2D tex = null;
            Camera overviewCamera = null;

            try
            {
                _overviewCameraObject = new GameObject("OverviewCaptureCamera");
                _overviewCameraObject.transform.position = new Vector3(0f, 0f, -10f);
                _overviewCameraObject.transform.rotation = Quaternion.identity;

                overviewCamera = _overviewCameraObject.AddComponent<Camera>();
                overviewCamera.orthographic = true;
                overviewCamera.orthographicSize = OverviewOrthographicSize;
                overviewCamera.clearFlags = mainCamera.clearFlags;
                overviewCamera.backgroundColor = mainCamera.backgroundColor;
                overviewCamera.cullingMask = mainCamera.cullingMask;
                overviewCamera.nearClipPlane = mainCamera.nearClipPlane;
                overviewCamera.farClipPlane = mainCamera.farClipPlane;
                overviewCamera.rect = new Rect(0f, 0f, 1f, 1f);
                overviewCamera.enabled = false;

                UniversalAdditionalCameraData urpData = overviewCamera.GetUniversalAdditionalCameraData();
                urpData.renderType = CameraRenderType.Base;
                urpData.renderPostProcessing = false;
                urpData.antialiasing = AntialiasingMode.None;

                _overviewRenderTexture = new RenderTexture(OverviewWidth, OverviewHeight, 24, RenderTextureFormat.ARGB32);
                overviewCamera.targetTexture = _overviewRenderTexture;
                overviewCamera.Render();

                RenderTexture.active = _overviewRenderTexture;
                tex = new Texture2D(OverviewWidth, OverviewHeight, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0f, 0f, OverviewWidth, OverviewHeight), 0, 0);
                tex.Apply(false, false);

                File.WriteAllBytes(filePath, tex.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previousActive;
                if (overviewCamera != null)
                {
                    overviewCamera.targetTexture = null;
                }

                if (tex != null)
                {
                    UnityEngine.Object.DestroyImmediate(tex);
                }

                if (_overviewCameraObject != null)
                {
                    UnityEngine.Object.DestroyImmediate(_overviewCameraObject);
                }

                if (_overviewRenderTexture != null)
                {
                    _overviewRenderTexture.Release();
                    UnityEngine.Object.DestroyImmediate(_overviewRenderTexture);
                }
            }

            Assert.That(_overviewCameraObject == null, Is.True, "Overview camera GameObject must be destroyed after capture.");
            Assert.That(_overviewRenderTexture == null, Is.True, "Overview RenderTexture must be destroyed after capture.");
            _overviewCameraObject = null;
            _overviewRenderTexture = null;

            Assert.That(File.Exists(filePath), Is.True, $"Missing capture: {fileName}");
            AssertCaptureIsNonBlackAndNonUniform(File.ReadAllBytes(filePath), OverviewWidth, OverviewHeight, fileName);
        }

        private IEnumerator PressAndReleaseKey(KeyControl key)
        {
            Press(key);
            yield return null;
            Release(key);
            yield return null;
        }

        private static byte[] CaptureAndValidate(Camera mainCamera, string fileName)
        {
            string filePath = Path.Combine(CaptureDirectory, fileName);
            DevCapture.CaptureToFile(mainCamera, filePath);
            Assert.That(File.Exists(filePath), Is.True, $"Missing capture: {fileName}");

            byte[] bytes = File.ReadAllBytes(filePath);
            AssertCaptureIsNonBlackAndNonUniform(bytes, CaptureWidth, CaptureHeight, fileName);
            return bytes;
        }

        private static bool TryFindProbeMidpoint(WorldData world, string probeLabel, out float midX, out float midY)
        {
            for (int r = 0; r < world.Regions.Length; r++)
            {
                MovementProbe[] probes = world.Regions[r].Probes;
                if (probes == null)
                {
                    continue;
                }

                for (int p = 0; p < probes.Length; p++)
                {
                    if (string.Equals(probes[p].Label, probeLabel, StringComparison.Ordinal))
                    {
                        midX = (probes[p].Ax + probes[p].Bx) * 0.5f;
                        midY = (probes[p].Ay + probes[p].By) * 0.5f;
                        return true;
                    }
                }
            }

            midX = 0f;
            midY = 0f;
            return false;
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
                string runtimeFileName = Path.GetFileName(runtimeCapturePath);
                string referenceFileName = Path.GetFileName(referencePath);
                Assert.That(ImageConversion.LoadImage(runtimeTex, File.ReadAllBytes(runtimeCapturePath)), Is.True, runtimeFileName);
                Assert.That(ImageConversion.LoadImage(refTex, File.ReadAllBytes(referencePath)), Is.True, referenceFileName);
                Assert.That(runtimeTex.width, Is.EqualTo(CaptureWidth), runtimeFileName);
                Assert.That(runtimeTex.height, Is.EqualTo(CaptureHeight), runtimeFileName);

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
                byte[] compareBytes = ImageConversion.EncodeToPNG(compareTex);
                File.WriteAllBytes(compareOutputPath, compareBytes);
                string compareFileName = Path.GetFileName(compareOutputPath);
                Assert.That(File.Exists(compareOutputPath), Is.True, $"Missing capture: {compareFileName}");
                AssertCaptureIsNonBlackAndNonUniform(compareBytes, CaptureWidth * 2, CaptureHeight, compareFileName);

                if (overlayTex != null)
                {
                    overlayTex.SetPixels32(overlayPixels);
                    overlayTex.Apply(false, false);
                    byte[] overlayBytes = ImageConversion.EncodeToPNG(overlayTex);
                    File.WriteAllBytes(overlayOutputPath, overlayBytes);
                    string overlayFileName = Path.GetFileName(overlayOutputPath);
                    Assert.That(File.Exists(overlayOutputPath), Is.True, $"Missing capture: {overlayFileName}");
                    AssertCaptureIsNonBlackAndNonUniform(overlayBytes, CaptureWidth, CaptureHeight, overlayFileName);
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

        private static void AssertCaptureIsNonBlackAndNonUniform(
            byte[] pngBytes,
            int expectedWidth,
            int expectedHeight,
            string label)
        {
            Assert.That(pngBytes, Is.Not.Null.And.Length.GreaterThan(0), label);
            var decoded = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                Assert.That(ImageConversion.LoadImage(decoded, pngBytes), Is.True, label);
                Assert.That(decoded.width, Is.EqualTo(expectedWidth), label);
                Assert.That(decoded.height, Is.EqualTo(expectedHeight), label);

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
