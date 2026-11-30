using System;
using System.Collections;
using System.Collections.Generic;
using Murim.Core.World;
using Murim.View;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Murim.Tests.Engine
{
    public sealed class ValleySceneTests
    {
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
        public IEnumerator T_ENG_01_ValleySceneHierarchyCamerasMaterialsAndStaticSilentInvariants()
        {
            // T-ENG-01 (F-08, EC-9, RC-1)
            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            Scene activeScene = SceneManager.GetActiveScene();
            GameObject[] roots = activeScene.GetRootGameObjects();
            Assert.That(roots.Length, Is.EqualTo(1));
            Assert.That(roots[0].name, Is.EqualTo("Valley"));

            ValleyBootstrap bootstrap = roots[0].GetComponent<ValleyBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);

            Camera[] cameras = roots[0].GetComponentsInChildren<Camera>(true);
            Assert.That(cameras.Length, Is.EqualTo(2));

            Camera barsCamera = null;
            Camera mainCamera = null;
            for (int i = 0; i < cameras.Length; i++)
            {
                Camera cam = cameras[i];
                UniversalAdditionalCameraData urpData = cam.GetComponent<UniversalAdditionalCameraData>();
                Assert.That(urpData, Is.Not.Null);
                Assert.That(urpData.renderType, Is.EqualTo(CameraRenderType.Base));

                if (cam.depth < 0f)
                {
                    barsCamera = cam;
                }
                else
                {
                    mainCamera = cam;
                }
            }

            Assert.That(barsCamera, Is.Not.Null);
            Assert.That(barsCamera.depth, Is.EqualTo(-1f));
            Assert.That(barsCamera.cullingMask, Is.EqualTo(0));
            Assert.That(barsCamera.clearFlags, Is.EqualTo(CameraClearFlags.SolidColor));
            Assert.That(barsCamera.backgroundColor.r, Is.EqualTo(0f));
            Assert.That(barsCamera.backgroundColor.g, Is.EqualTo(0f));
            Assert.That(barsCamera.backgroundColor.b, Is.EqualTo(0f));

            Assert.That(mainCamera, Is.Not.Null);
            Assert.That(mainCamera.depth, Is.EqualTo(0f));
            Assert.That(mainCamera.orthographic, Is.True);
            Assert.That(mainCamera.orthographicSize, Is.EqualTo(3.6f).Within(0.0001f));
            Assert.That(mainCamera.transform.position.x, Is.EqualTo(0f).Within(0.0001f));
            Assert.That(mainCamera.transform.position.y, Is.EqualTo(0f).Within(0.0001f));
            Assert.That(mainCamera.transform.position.z, Is.EqualTo(-10f).Within(0.0001f));
            Assert.That(mainCamera.transform.rotation, Is.EqualTo(Quaternion.identity));
            Assert.That(mainCamera.clearFlags, Is.EqualTo(CameraClearFlags.SolidColor));
            Color32 mainClearColor = mainCamera.backgroundColor;
            Assert.That(mainClearColor.r, Is.EqualTo(218));
            Assert.That(mainClearColor.g, Is.EqualTo(204));
            Assert.That(mainClearColor.b, Is.EqualTo(163));
            Assert.That(mainClearColor.a, Is.EqualTo(255));
            Assert.That(mainCamera.cullingMask, Is.EqualTo(1 << 0));

            SpriteRenderer[] renderers = roots[0].GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                Assert.That(sr.sharedMaterial, Is.Not.Null);
                Assert.That(sr.sharedMaterial.name, Is.EqualTo("ValleySpriteUnlit"));
                Assert.That(
                    sr.sharedMaterial.shader.name,
                    Is.EqualTo("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            }

            string[] forbiddenComponentNames =
            {
                "Canvas",
                "AudioSource",
                "AudioListener",
                "Animator",
                "Animation",
                "ParticleSystem",
                "Light2D",
                "VideoPlayer",
            };
            var forbiddenSet = new HashSet<string>(forbiddenComponentNames);
            Component[] allComponents = roots[0].GetComponentsInChildren<Component>(true);
            for (int i = 0; i < allComponents.Length; i++)
            {
                Component comp = allComponents[i];
                Assert.That(comp, Is.Not.Null);
                string typeName = comp.GetType().Name;
                Assert.That(
                    forbiddenSet.Contains(typeName),
                    Is.False,
                    $"Unexpected forbidden component {typeName} on {comp.gameObject.name}.");
            }
        }

        [Test]
        public void T_ENG_02_WorldMapTableAndSyntheticWorldBuildMatchSpecGeometry()
        {
            // T-ENG-02 (EC-5, RC-7, ART-018)
            WorldSpriteEntry[] expectedMist =
            {
                new WorldSpriteEntry("ART-018", "art018_mist_north", 30000, 0.0f, 17.0f, 57.6f, 1.6f),
                new WorldSpriteEntry("ART-018", "art018_mist_east", 30000, 29.6f, 0.0f, 1.6f, 32.4f),
                new WorldSpriteEntry("ART-018", "art018_mist_south", 30000, 0.0f, -17.0f, 57.6f, 1.6f),
                new WorldSpriteEntry("ART-018", "art018_mist_west", 30000, -29.6f, 0.0f, 1.6f, 32.4f),
                new WorldSpriteEntry("ART-018", "art018_mist_nw", 30000, -29.6f, 17.0f, 1.6f, 1.6f),
                new WorldSpriteEntry("ART-018", "art018_mist_ne", 30000, 29.6f, 17.0f, 1.6f, 1.6f),
                new WorldSpriteEntry("ART-018", "art018_mist_se", 30000, 29.6f, -17.0f, 1.6f, 1.6f),
                new WorldSpriteEntry("ART-018", "art018_mist_sw", 30000, -29.6f, -17.0f, 1.6f, 1.6f),
            };

            WorldSpriteEntry[] actualMist = WorldMapTable.Entries;
            Assert.That(actualMist.Length, Is.EqualTo(8));

            var seenMistNames = new HashSet<string>();
            float mistMinX = float.PositiveInfinity;
            float mistMaxX = float.NegativeInfinity;
            float mistMinY = float.PositiveInfinity;
            float mistMaxY = float.NegativeInfinity;
            float mistAreaSum = 0f;

            for (int i = 0; i < actualMist.Length; i++)
            {
                WorldSpriteEntry entry = actualMist[i];
                Assert.That(entry.ArtId, Is.EqualTo(expectedMist[i].ArtId));
                Assert.That(entry.ResourceName, Is.EqualTo(expectedMist[i].ResourceName));
                Assert.That(entry.SortingOrder, Is.EqualTo(30000));
                Assert.That(entry.CenterXWu, Is.EqualTo(expectedMist[i].CenterXWu).Within(0.001f));
                Assert.That(entry.CenterYWu, Is.EqualTo(expectedMist[i].CenterYWu).Within(0.001f));
                Assert.That(entry.WidthWu, Is.EqualTo(expectedMist[i].WidthWu).Within(0.001f));
                Assert.That(entry.HeightWu, Is.EqualTo(expectedMist[i].HeightWu).Within(0.001f));
                Assert.That(seenMistNames.Add(entry.ResourceName), Is.True);

                GetRectBounds(entry, out float minX, out float maxX, out float minY, out float maxY);
                AssertNoInteriorOverlap(minX, maxX, minY, maxY, -28.8f, 28.8f, -16.2f, 16.2f);
                mistMinX = Mathf.Min(mistMinX, minX);
                mistMaxX = Mathf.Max(mistMaxX, maxX);
                mistMinY = Mathf.Min(mistMinY, minY);
                mistMaxY = Mathf.Max(mistMaxY, maxY);
                mistAreaSum += entry.WidthWu * entry.HeightWu;

                for (int j = i + 1; j < actualMist.Length; j++)
                {
                    GetRectBounds(actualMist[j], out float oMinX, out float oMaxX, out float oMinY, out float oMaxY);
                    AssertNoInteriorOverlap(minX, maxX, minY, maxY, oMinX, oMaxX, oMinY, oMaxY);
                }
            }

            Assert.That(mistMinX, Is.EqualTo(-30.4f).Within(0.001f));
            Assert.That(mistMaxX, Is.EqualTo(30.4f).Within(0.001f));
            Assert.That(mistMinY, Is.EqualTo(-17.8f).Within(0.001f));
            Assert.That(mistMaxY, Is.EqualTo(17.8f).Within(0.001f));
            Assert.That(mistAreaSum, Is.EqualTo((60.8f * 35.6f) - (57.6f * 32.4f)).Within(0.05f));

            // Build a synthetic all-9-derived WorldData via ArtLoader.
            WorldData syntheticWorld = CreateSyntheticAllNineWorld(out int expectedTotalOccluders, out int expectedFadeOccluders);

            var root = new GameObject("SyntheticWorldRoot");
            var groundTex = new Texture2D(192, 108, TextureFormat.RGB24, false);
            Sprite groundSprite = Sprite.Create(
                groundTex,
                new Rect(0f, 0f, 192f, 108f),
                new Vector2(0.5f, 0.5f),
                10f,
                0,
                SpriteMeshType.FullRect);
            var mistTex = new Texture2D(16, 16, TextureFormat.RGB24, false);
            Sprite mistSprite = Sprite.Create(
                mistTex,
                new Rect(0f, 0f, 16f, 16f),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect);
            var atlasTex = new Texture2D(256, 256, TextureFormat.RGBA32, false);

            BuiltWorld builtWorld = null;
            try
            {
                var loader = new ArtLoader(
                    resourcePath => resourcePath.StartsWith("Art/Ground/", StringComparison.Ordinal)
                        ? groundSprite
                        : mistSprite,
                    _ => atlasTex);

                builtWorld = WorldBuilder.Build(root.transform, syntheticWorld, loader);

                Assert.That(builtWorld.GroundPlateCount, Is.EqualTo(9));
                Assert.That(builtWorld.BaseSpriteCount, Is.EqualTo(expectedTotalOccluders));
                Assert.That(builtWorld.CanopySpriteCount, Is.EqualTo(expectedFadeOccluders));
                Assert.That(builtWorld.MistSpriteCount, Is.EqualTo(8));

                SpriteRenderer[] renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
                Assert.That(
                    renderers.Length,
                    Is.EqualTo(9 + expectedTotalOccluders + expectedFadeOccluders + 8));

                var groundBoundsList = new List<Rect>();
                for (int i = 0; i < renderers.Length; i++)
                {
                    SpriteRenderer sr = renderers[i];
                    if (!sr.gameObject.name.StartsWith("ground_region_", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    Assert.That(sr.sortingOrder, Is.EqualTo(0));
                    Bounds b = sr.sprite.bounds;
                    Vector3 pos = sr.transform.localPosition;
                    groundBoundsList.Add(new Rect(
                        pos.x + b.min.x,
                        pos.y + b.min.y,
                        b.size.x,
                        b.size.y));
                }

                Assert.That(groundBoundsList.Count, Is.EqualTo(9));
                float groundMinX = float.PositiveInfinity;
                float groundMaxX = float.NegativeInfinity;
                float groundMinY = float.PositiveInfinity;
                float groundMaxY = float.NegativeInfinity;
                float groundAreaSum = 0f;

                for (int i = 0; i < groundBoundsList.Count; i++)
                {
                    Rect r = groundBoundsList[i];
                    groundMinX = Mathf.Min(groundMinX, r.xMin);
                    groundMaxX = Mathf.Max(groundMaxX, r.xMax);
                    groundMinY = Mathf.Min(groundMinY, r.yMin);
                    groundMaxY = Mathf.Max(groundMaxY, r.yMax);
                    groundAreaSum += r.width * r.height;

                    for (int j = i + 1; j < groundBoundsList.Count; j++)
                    {
                        Rect o = groundBoundsList[j];
                        AssertNoInteriorOverlap(r.xMin, r.xMax, r.yMin, r.yMax, o.xMin, o.xMax, o.yMin, o.yMax);
                    }
                }

                Assert.That(groundMinX, Is.EqualTo(-28.8f).Within(0.001f));
                Assert.That(groundMaxX, Is.EqualTo(28.8f).Within(0.001f));
                Assert.That(groundMinY, Is.EqualTo(-16.2f).Within(0.001f));
                Assert.That(groundMaxY, Is.EqualTo(16.2f).Within(0.001f));
                Assert.That(groundAreaSum, Is.EqualTo(57.6f * 32.4f).Within(0.05f));
            }
            finally
            {
                builtWorld?.DestroyCreatedSprites();
                UnityEngine.Object.DestroyImmediate(root);
                UnityEngine.Object.DestroyImmediate(groundSprite);
                UnityEngine.Object.DestroyImmediate(groundTex);
                UnityEngine.Object.DestroyImmediate(mistSprite);
                UnityEngine.Object.DestroyImmediate(mistTex);
                UnityEngine.Object.DestroyImmediate(atlasTex);
            }
        }

        private static WorldData CreateSyntheticAllNineWorld(out int totalOccluders, out int fadeOccluders)
        {
            var regions = new RegionData[WorldData.RegionCount];
            totalOccluders = 0;
            fadeOccluders = 0;

            for (int i = 0; i < WorldData.RegionCount; i++)
            {
                RectCu rect = WorldData.RegionRect(i);
                float cx = (rect.MinX + rect.MaxX) * 0.5f;
                float cy = (rect.MinY + rect.MaxY) * 0.5f;

                var solid = new OccluderDef(
                    $"reg{i:D3}_solid",
                    OcclusionMode.Solid,
                    cx - 40f,
                    cy,
                    new AtlasCutout(4, 4, 32, 32, cx - 45f, cy),
                    false,
                    default,
                    default,
                    false,
                    default);

                OccluderDef[] occluders;
                if (i % 2 == 0)
                {
                    var canopyCutout = new AtlasCutout(76, 4, 48, 48, cx + 15f, cy + 10f);
                    var fade = new OccluderDef(
                        $"reg{i:D3}_fade",
                        OcclusionMode.Fade,
                        cx + 20f,
                        cy,
                        new AtlasCutout(40, 4, 32, 32, cx + 15f, cy),
                        true,
                        canopyCutout,
                        canopyCutout.WorldRect,
                        false,
                        default);
                    occluders = new[] { solid, fade };
                    totalOccluders += 2;
                    fadeOccluders += 1;
                }
                else
                {
                    occluders = new[] { solid };
                    totalOccluders += 1;
                }

                regions[i] = new RegionData(
                    i,
                    true,
                    $"ground_region_{i:D3}",
                    $"occluders_region_{i:D3}",
                    2048,
                    2048,
                    occluders,
                    Array.Empty<Capsule>(),
                    Array.Empty<BarrierLoop>(),
                    Array.Empty<MovementProbe>());
            }

            return new WorldData(regions);
        }

        private static void GetRectBounds(
            in WorldSpriteEntry entry,
            out float minX,
            out float maxX,
            out float minY,
            out float maxY)
        {
            float halfW = entry.WidthWu * 0.5f;
            float halfH = entry.HeightWu * 0.5f;
            minX = entry.CenterXWu - halfW;
            maxX = entry.CenterXWu + halfW;
            minY = entry.CenterYWu - halfH;
            maxY = entry.CenterYWu + halfH;
        }

        private static void AssertNoInteriorOverlap(
            float aMinX,
            float aMaxX,
            float aMinY,
            float aMaxY,
            float bMinX,
            float bMaxX,
            float bMinY,
            float bMaxY)
        {
            float overlapX = Mathf.Min(aMaxX, bMaxX) - Mathf.Max(aMinX, bMinX);
            float overlapY = Mathf.Min(aMaxY, bMaxY) - Mathf.Max(aMinY, bMinY);
            Assert.That(overlapX <= 0.001f || overlapY <= 0.001f, Is.True);
        }
    }
}
