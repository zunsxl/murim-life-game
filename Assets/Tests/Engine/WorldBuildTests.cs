using System;
using System.Collections;
using System.Collections.Generic;
using Murim.Core.Camera;
using Murim.Core.World;
using Murim.View;
using Murim.View.Dev;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Murim.Tests.Engine
{
    public sealed class WorldBuildTests
    {
        private readonly List<UnityEngine.Object> _allocatedAssets = new List<UnityEngine.Object>();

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

            for (int i = 0; i < _allocatedAssets.Count; i++)
            {
                UnityEngine.Object asset = _allocatedAssets[i];
                if (asset != null)
                {
                    UnityEngine.Object.DestroyImmediate(asset);
                }
            }

            _allocatedAssets.Clear();

            Scene valleyScene = SceneManager.GetSceneByName("Valley");
            if (valleyScene.IsValid() && valleyScene.isLoaded)
            {
                Scene emptyScene = SceneManager.CreateScene("EmptyTeardown_" + Guid.NewGuid().ToString("N"));
                SceneManager.SetActiveScene(emptyScene);
                yield return SceneManager.UnloadSceneAsync(valleyScene);
            }
        }

        [UnityTest]
        public IEnumerator T_ENG_11_SeamStraddlingCutoutRendersCleanlyAcrossRegion000And005()
        {
            // T-ENG-11 (F-01, RC-7)
            var cutout = new AtlasCutout(16, 16, 128, 128, -20f, -560f);
            var seamOccluder = new OccluderDef(
                "seam_cutout",
                OcclusionMode.Solid,
                0f,
                -520f,
                cutout,
                false,
                default,
                default,
                false,
                default);

            var regions = new RegionData[WorldData.RegionCount];
            for (int i = 0; i < WorldData.RegionCount; i++)
            {
                bool derived = i == 0 || i == 5;
                OccluderDef[] occluders = i == 0 ? new[] { seamOccluder } : Array.Empty<OccluderDef>();
                regions[i] = new RegionData(
                    i,
                    derived,
                    $"ground_region_{i:D3}",
                    $"occluders_region_{i:D3}",
                    256,
                    256,
                    occluders,
                    Array.Empty<Capsule>(),
                    Array.Empty<BarrierLoop>(),
                    Array.Empty<MovementProbe>());
            }

            Texture2D groundTex = CreateSolidTexture(192, 108, TextureFormat.RGB24, new Color32(0, 200, 0, 255));
            Sprite groundSprite = Sprite.Create(
                groundTex,
                new Rect(0f, 0f, 192f, 108f),
                new Vector2(0.5f, 0.5f),
                10f,
                0,
                SpriteMeshType.FullRect);
            _allocatedAssets.Add(groundSprite);

            Texture2D mistTex = CreateSolidTexture(16, 16, TextureFormat.RGB24, new Color32(218, 204, 163, 255));
            Sprite mistSprite = Sprite.Create(
                mistTex,
                new Rect(0f, 0f, 16f, 16f),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect);
            _allocatedAssets.Add(mistSprite);

            Texture2D atlasTex = CreateAtlasWithRedRect(256, 256, 20, 20, 120, 120, new Color32(220, 0, 0, 255));

            ValleyBootstrap.DataOverride = new WorldData(regions);
            ValleyBootstrap.ArtLoaderOverride = new ArtLoader(
                resourcePath => resourcePath.StartsWith("Art/Ground/", StringComparison.Ordinal)
                    ? groundSprite
                    : mistSprite,
                _ => atlasTex);

            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);

            CameraRig rig = bootstrap.CameraRig;
            rig.enabled = false;
            rig.SetState(new ViewState(0f, -540f, 1.5f));
            yield return null;

            byte[] png = DevCapture.CaptureToPngBytes(bootstrap.MainCamera);
            var captured = new Texture2D(2, 2, TextureFormat.RGB24, false);
            _allocatedAssets.Add(captured);
            Assert.That(ImageConversion.LoadImage(captured, png), Is.True);
            Assert.That(captured.width, Is.EqualTo(1920));
            Assert.That(captured.height, Is.EqualTo(1080));

            // At ViewState(0, -540, 1.5), 1 cu = 1.5 screen px; (0, -540) maps to (960, 540).
            AssertGreen(captured, WorldToCapturePx(-200f), WorldToCapturePy(-538f));
            AssertGreen(captured, WorldToCapturePx(-200f), WorldToCapturePy(-540f));
            AssertGreen(captured, WorldToCapturePx(-200f), WorldToCapturePy(-542f));
            AssertGreen(captured, WorldToCapturePx(200f), WorldToCapturePy(-538f));
            AssertGreen(captured, WorldToCapturePx(200f), WorldToCapturePy(-540f));
            AssertGreen(captured, WorldToCapturePx(200f), WorldToCapturePy(-542f));

            // Cutout red interior spans [-18.75, 18.75] x [-558.75, -521.25] across the y = -540 seam.
            AssertRed(captured, WorldToCapturePx(0f), WorldToCapturePy(-530f));
            AssertRed(captured, WorldToCapturePx(0f), WorldToCapturePy(-550f));
            AssertRed(captured, WorldToCapturePx(-15f), WorldToCapturePy(-525f));
            AssertRed(captured, WorldToCapturePx(15f), WorldToCapturePy(-525f));
            AssertRed(captured, WorldToCapturePx(-15f), WorldToCapturePy(-555f));
            AssertRed(captured, WorldToCapturePx(15f), WorldToCapturePy(-555f));

            // Ground immediately outside the cutout stays green.
            AssertGreen(captured, WorldToCapturePx(-25f), WorldToCapturePy(-530f));
            AssertGreen(captured, WorldToCapturePx(25f), WorldToCapturePy(-530f));
            AssertGreen(captured, WorldToCapturePx(-25f), WorldToCapturePy(-550f));
            AssertGreen(captured, WorldToCapturePx(25f), WorldToCapturePy(-550f));
            AssertGreen(captured, WorldToCapturePx(0f), WorldToCapturePy(-515f));
            AssertGreen(captured, WorldToCapturePx(0f), WorldToCapturePy(-565f));
        }

        [UnityTest]
        public IEnumerator T_ENG_12_DepthOrderingCanopyFadeAndOnDestroySpriteCleanup()
        {
            // T-ENG-12 (F-02, F-04, §3.3, §3.5)
            var solidHigh = new OccluderDef(
                "solid_high",
                OcclusionMode.Solid,
                -200f,
                200f,
                new AtlasCutout(4, 4, 32, 32, -205f, 200f),
                false,
                default,
                default,
                false,
                default);

            var fadeNorthCanopy = new AtlasCutout(76, 4, 64, 64, -10f, 110f);
            var fadeNorth = new OccluderDef(
                "fade_north",
                OcclusionMode.Fade,
                0f,
                100f,
                new AtlasCutout(40, 4, 32, 32, -5f, 100f),
                true,
                fadeNorthCanopy,
                new RectCu(-100f, 110f, 100f, 210f),
                false,
                default);

            var solidMid = new OccluderDef(
                "solid_mid",
                OcclusionMode.Solid,
                100f,
                0f,
                new AtlasCutout(4, 40, 32, 32, 95f, 0f),
                false,
                default,
                default,
                false,
                default);

            var fadeSouthCanopy = new AtlasCutout(76, 76, 64, 64, 290f, -90f);
            var fadeSouth = new OccluderDef(
                "fade_south",
                OcclusionMode.Fade,
                300f,
                -100f,
                new AtlasCutout(40, 40, 32, 32, 295f, -100f),
                true,
                fadeSouthCanopy,
                new RectCu(200f, -90f, 400f, 10f),
                false,
                default);

            var solidLow = new OccluderDef(
                "solid_low",
                OcclusionMode.Solid,
                -150f,
                -200f,
                new AtlasCutout(4, 76, 32, 32, -155f, -200f),
                false,
                default,
                default,
                false,
                default);

            var regions = new RegionData[WorldData.RegionCount];
            for (int i = 0; i < WorldData.RegionCount; i++)
            {
                bool derived = i == 0;
                OccluderDef[] occluders = derived
                    ? new[] { solidLow, fadeNorth, solidHigh, fadeSouth, solidMid }
                    : Array.Empty<OccluderDef>();
                regions[i] = new RegionData(
                    i,
                    derived,
                    $"ground_region_{i:D3}",
                    $"occluders_region_{i:D3}",
                    256,
                    256,
                    occluders,
                    Array.Empty<Capsule>(),
                    Array.Empty<BarrierLoop>(),
                    Array.Empty<MovementProbe>());
            }

            Texture2D groundTex = CreateSolidTexture(192, 108, TextureFormat.RGB24, new Color32(100, 140, 80, 255));
            Sprite groundSprite = Sprite.Create(
                groundTex,
                new Rect(0f, 0f, 192f, 108f),
                new Vector2(0.5f, 0.5f),
                10f,
                0,
                SpriteMeshType.FullRect);
            _allocatedAssets.Add(groundSprite);

            Texture2D mistTex = CreateSolidTexture(16, 16, TextureFormat.RGB24, new Color32(218, 204, 163, 255));
            Sprite mistSprite = Sprite.Create(
                mistTex,
                new Rect(0f, 0f, 16f, 16f),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect);
            _allocatedAssets.Add(mistSprite);

            Texture2D atlasTex = CreateSolidTexture(256, 256, TextureFormat.RGBA32, new Color32(255, 255, 255, 255));

            ValleyBootstrap.DataOverride = new WorldData(regions);
            ValleyBootstrap.ArtLoaderOverride = new ArtLoader(
                resourcePath => resourcePath.StartsWith("Art/Ground/", StringComparison.Ordinal)
                    ? groundSprite
                    : mistSprite,
                _ => atlasTex);

            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(bootstrap.BuiltWorld.GroundPlateCount, Is.EqualTo(1));
            Assert.That(bootstrap.BuiltWorld.BaseSpriteCount, Is.EqualTo(5));
            Assert.That(bootstrap.BuiltWorld.CanopySpriteCount, Is.EqualTo(2));
            Assert.That(bootstrap.BuiltWorld.CreatedSpriteCount, Is.EqualTo(7));

            SpriteRenderer groundRenderer = FindChildRenderer(bootstrap.transform, "ground_region_000");
            Assert.That(groundRenderer, Is.Not.Null);
            Assert.That(groundRenderer.sortingOrder, Is.EqualTo(0));

            DepthOrder depthOrder = bootstrap.BuiltWorld.DepthOrder;
            var createdSprites = new List<Sprite>();

            // Region 0 occluder order: [0]=solidLow, [1]=fadeNorth, [2]=solidHigh, [3]=fadeSouth, [4]=solidMid
            SpriteRenderer solidHighRenderer = FindChildRenderer(bootstrap.transform, "solid_high");
            SpriteRenderer fadeNorthBaseRenderer = FindChildRenderer(bootstrap.transform, "fade_north_base");
            SpriteRenderer fadeNorthCanopyRenderer = FindChildRenderer(bootstrap.transform, "fade_north_canopy");
            SpriteRenderer solidMidRenderer = FindChildRenderer(bootstrap.transform, "solid_mid");
            SpriteRenderer fadeSouthBaseRenderer = FindChildRenderer(bootstrap.transform, "fade_south_base");
            SpriteRenderer fadeSouthCanopyRenderer = FindChildRenderer(bootstrap.transform, "fade_south_canopy");
            SpriteRenderer solidLowRenderer = FindChildRenderer(bootstrap.transform, "solid_low");

            Assert.That(solidHighRenderer.sortingOrder, Is.EqualTo(depthOrder.BaseOrder(depthOrder.IndexOf(0, 2))));
            Assert.That(fadeNorthBaseRenderer.sortingOrder, Is.EqualTo(depthOrder.BaseOrder(depthOrder.IndexOf(0, 1))));
            Assert.That(fadeNorthCanopyRenderer.sortingOrder, Is.EqualTo(depthOrder.CanopyOrder(depthOrder.IndexOf(0, 1))));
            Assert.That(solidMidRenderer.sortingOrder, Is.EqualTo(depthOrder.BaseOrder(depthOrder.IndexOf(0, 4))));
            Assert.That(fadeSouthBaseRenderer.sortingOrder, Is.EqualTo(depthOrder.BaseOrder(depthOrder.IndexOf(0, 3))));
            Assert.That(fadeSouthCanopyRenderer.sortingOrder, Is.EqualTo(depthOrder.CanopyOrder(depthOrder.IndexOf(0, 3))));
            Assert.That(solidLowRenderer.sortingOrder, Is.EqualTo(depthOrder.BaseOrder(depthOrder.IndexOf(0, 0))));

            createdSprites.Add(solidHighRenderer.sprite);
            createdSprites.Add(fadeNorthBaseRenderer.sprite);
            createdSprites.Add(fadeNorthCanopyRenderer.sprite);
            createdSprites.Add(solidMidRenderer.sprite);
            createdSprites.Add(fadeSouthBaseRenderer.sprite);
            createdSprites.Add(fadeSouthCanopyRenderer.sprite);
            createdSprites.Add(solidLowRenderer.sprite);

            // Obstruct only fade_north (AnchorY = 100, FadeRect = [-100, 100] x [110, 210]).
            bootstrap.CanopyFader.Tick(0f, 120f, 0.05f);
            Assert.That(fadeNorthCanopyRenderer.color.a, Is.EqualTo(0.8375f).Within(0.001f));
            Assert.That(fadeSouthCanopyRenderer.color.a, Is.EqualTo(1f));
            Assert.That(fadeNorthBaseRenderer.color.a, Is.EqualTo(1f));
            Assert.That(fadeSouthBaseRenderer.color.a, Is.EqualTo(1f));
            Assert.That(solidHighRenderer.color.a, Is.EqualTo(1f));

            for (int step = 0; step < 3; step++)
            {
                bootstrap.CanopyFader.Tick(0f, 120f, 0.05f);
            }

            Assert.That(fadeNorthCanopyRenderer.color.a, Is.EqualTo(0.35f).Within(0.001f));
            Assert.That(fadeSouthCanopyRenderer.color.a, Is.EqualTo(1f));

            // Clear obstruction and confirm exact restoration to 1.0.
            Assert.That(bootstrap.CanopyFader.TickClear(0.05f), Is.False);
            Assert.That(bootstrap.CanopyFader.TickClear(0.05f), Is.False);
            Assert.That(bootstrap.CanopyFader.TickClear(0.05f), Is.False);
            Assert.That(bootstrap.CanopyFader.TickClear(0.05f), Is.True);
            Assert.That(fadeNorthCanopyRenderer.color.a, Is.EqualTo(1f));
            Assert.That(fadeSouthCanopyRenderer.color.a, Is.EqualTo(1f));

            // Destroying the Valley root must destroy all runtime-created Sprite instances.
            UnityEngine.Object.DestroyImmediate(bootstrap.gameObject);
            for (int i = 0; i < createdSprites.Count; i++)
            {
                Assert.That(createdSprites[i] == null, Is.True);
            }
        }

        private Texture2D CreateSolidTexture(int width, int height, TextureFormat format, Color32 color)
        {
            var tex = new Texture2D(width, height, format, false);
            var pixels = new Color32[width * height];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            tex.SetPixels32(pixels);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(false, false);
            _allocatedAssets.Add(tex);
            return tex;
        }

        private Texture2D CreateAtlasWithRedRect(
            int width,
            int height,
            int rectX,
            int rectY,
            int rectW,
            int rectH,
            Color32 fillColor)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color32[width * height];
            for (int y = rectY; y < rectY + rectH; y++)
            {
                int rowOffset = y * width;
                for (int x = rectX; x < rectX + rectW; x++)
                {
                    pixels[rowOffset + x] = fillColor;
                }
            }

            tex.SetPixels32(pixels);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(false, false);
            _allocatedAssets.Add(tex);
            return tex;
        }

        private static SpriteRenderer FindChildRenderer(Transform root, string childName)
        {
            Transform child = root.Find(childName);
            return child != null ? child.GetComponent<SpriteRenderer>() : null;
        }

        private static int WorldToCapturePx(float worldXCu)
        {
            return Mathf.RoundToInt(960f + (worldXCu * 1.5f));
        }

        private static int WorldToCapturePy(float worldYCu)
        {
            return Mathf.RoundToInt(540f + ((worldYCu + 540f) * 1.5f));
        }

        private static void AssertGreen(Texture2D tex, int px, int py)
        {
            Color32 c = tex.GetPixel(px, py);
            Assert.That(c.g, Is.GreaterThanOrEqualTo(180), $"Expected green at ({px}, {py}), got {c}");
            Assert.That(c.r, Is.LessThanOrEqualTo(20), $"Expected green at ({px}, {py}), got {c}");
            Assert.That(c.b, Is.LessThanOrEqualTo(20), $"Expected green at ({px}, {py}), got {c}");
        }

        private static void AssertRed(Texture2D tex, int px, int py)
        {
            Color32 c = tex.GetPixel(px, py);
            Assert.That(c.r, Is.GreaterThanOrEqualTo(180), $"Expected red at ({px}, {py}), got {c}");
            Assert.That(c.g, Is.LessThanOrEqualTo(20), $"Expected red at ({px}, {py}), got {c}");
            Assert.That(c.b, Is.LessThanOrEqualTo(20), $"Expected red at ({px}, {py}), got {c}");
        }
    }
}
