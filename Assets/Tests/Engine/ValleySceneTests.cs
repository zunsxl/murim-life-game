using System;
using System.Collections;
using System.Collections.Generic;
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
            // T-ENG-01 (F-01, F-05, F-06, EC-7, RC-1, RC-6)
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
            Assert.That(mainCamera.orthographicSize, Is.EqualTo(5.4f).Within(0.0001f));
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
        public void T_ENG_02_WorldMapTableMatchesSpecGeometryAndDisjointInvariants()
        {
            // T-ENG-02 (F-01, F-03, EC-1, RC-4, RC-5)
            WorldSpriteEntry[] expected =
            {
                new WorldSpriteEntry("ART-009", "art009_region_000", 0, false, 0.0f, 0.0f, 19.2f, 10.8f),
                new WorldSpriteEntry("ART-010", "art010_region_001", 0, false, 0.0f, 10.8f, 19.2f, 10.8f),
                new WorldSpriteEntry("ART-011", "art011_region_002", 0, false, 19.2f, 10.8f, 19.2f, 10.8f),
                new WorldSpriteEntry("ART-012", "art012_region_003", 0, false, 19.2f, 0.0f, 19.2f, 10.8f),
                new WorldSpriteEntry("ART-013", "art013_region_004", 0, false, 19.2f, -10.8f, 19.2f, 10.8f),
                new WorldSpriteEntry("ART-014", "art014_region_005", 0, false, 0.0f, -10.8f, 19.2f, 10.8f),
                new WorldSpriteEntry("ART-015", "art015_region_006", 0, false, -19.2f, -10.8f, 19.2f, 10.8f),
                new WorldSpriteEntry("ART-016", "art016_region_007", 0, false, -19.2f, 0.0f, 19.2f, 10.8f),
                new WorldSpriteEntry("ART-017", "art017_region_008", 0, false, -19.2f, 10.8f, 19.2f, 10.8f),
                new WorldSpriteEntry("ART-018", "art018_mist_north", 10, true, 0.0f, 17.0f, 57.6f, 1.6f),
                new WorldSpriteEntry("ART-018", "art018_mist_east", 10, true, 29.6f, 0.0f, 1.6f, 32.4f),
                new WorldSpriteEntry("ART-018", "art018_mist_south", 10, true, 0.0f, -17.0f, 57.6f, 1.6f),
                new WorldSpriteEntry("ART-018", "art018_mist_west", 10, true, -29.6f, 0.0f, 1.6f, 32.4f),
                new WorldSpriteEntry("ART-018", "art018_mist_nw", 10, true, -29.6f, 17.0f, 1.6f, 1.6f),
                new WorldSpriteEntry("ART-018", "art018_mist_ne", 10, true, 29.6f, 17.0f, 1.6f, 1.6f),
                new WorldSpriteEntry("ART-018", "art018_mist_se", 10, true, 29.6f, -17.0f, 1.6f, 1.6f),
                new WorldSpriteEntry("ART-018", "art018_mist_sw", 10, true, -29.6f, -17.0f, 1.6f, 1.6f),
            };

            WorldSpriteEntry[] actual = WorldMapTable.Entries;
            Assert.That(actual.Length, Is.EqualTo(17));

            var seenNames = new HashSet<string>();
            int regionCount = 0;
            int mistCount = 0;

            float regionMinX = float.PositiveInfinity;
            float regionMaxX = float.NegativeInfinity;
            float regionMinY = float.PositiveInfinity;
            float regionMaxY = float.NegativeInfinity;
            float regionAreaSum = 0f;

            float allMinX = float.PositiveInfinity;
            float allMaxX = float.NegativeInfinity;
            float allMinY = float.PositiveInfinity;
            float allMaxY = float.NegativeInfinity;
            float allAreaSum = 0f;

            for (int i = 0; i < actual.Length; i++)
            {
                WorldSpriteEntry entry = actual[i];
                Assert.That(entry.ArtId, Is.EqualTo(expected[i].ArtId));
                Assert.That(entry.ResourceName, Is.EqualTo(expected[i].ResourceName));
                Assert.That(entry.SortingOrder, Is.EqualTo(expected[i].SortingOrder));
                Assert.That(entry.IsMist, Is.EqualTo(expected[i].IsMist));
                Assert.That(entry.CenterXWu, Is.EqualTo(expected[i].CenterXWu).Within(0.001f));
                Assert.That(entry.CenterYWu, Is.EqualTo(expected[i].CenterYWu).Within(0.001f));
                Assert.That(entry.WidthWu, Is.EqualTo(expected[i].WidthWu).Within(0.001f));
                Assert.That(entry.HeightWu, Is.EqualTo(expected[i].HeightWu).Within(0.001f));
                Assert.That(seenNames.Add(entry.ResourceName), Is.True);

                GetRectBounds(entry, out float minX, out float maxX, out float minY, out float maxY);
                float area = entry.WidthWu * entry.HeightWu;
                allMinX = Mathf.Min(allMinX, minX);
                allMaxX = Mathf.Max(allMaxX, maxX);
                allMinY = Mathf.Min(allMinY, minY);
                allMaxY = Mathf.Max(allMaxY, maxY);
                allAreaSum += area;

                if (entry.IsMist)
                {
                    mistCount++;
                    Assert.That(entry.SortingOrder, Is.EqualTo(10));
                    AssertNoInteriorOverlap(minX, maxX, minY, maxY, -28.8f, 28.8f, -16.2f, 16.2f);
                }
                else
                {
                    regionCount++;
                    Assert.That(entry.SortingOrder, Is.EqualTo(0));
                    regionMinX = Mathf.Min(regionMinX, minX);
                    regionMaxX = Mathf.Max(regionMaxX, maxX);
                    regionMinY = Mathf.Min(regionMinY, minY);
                    regionMaxY = Mathf.Max(regionMaxY, maxY);
                    regionAreaSum += area;
                }

                for (int j = i + 1; j < actual.Length; j++)
                {
                    GetRectBounds(actual[j], out float oMinX, out float oMaxX, out float oMinY, out float oMaxY);
                    AssertNoInteriorOverlap(minX, maxX, minY, maxY, oMinX, oMaxX, oMinY, oMaxY);
                }
            }

            Assert.That(regionCount, Is.EqualTo(9));
            Assert.That(mistCount, Is.EqualTo(8));

            Assert.That(regionMinX, Is.EqualTo(-28.8f).Within(0.001f));
            Assert.That(regionMaxX, Is.EqualTo(28.8f).Within(0.001f));
            Assert.That(regionMinY, Is.EqualTo(-16.2f).Within(0.001f));
            Assert.That(regionMaxY, Is.EqualTo(16.2f).Within(0.001f));
            Assert.That(regionAreaSum, Is.EqualTo(57.6f * 32.4f).Within(0.05f));

            Assert.That(allMinX, Is.EqualTo(-30.4f).Within(0.001f));
            Assert.That(allMaxX, Is.EqualTo(30.4f).Within(0.001f));
            Assert.That(allMinY, Is.EqualTo(-17.8f).Within(0.001f));
            Assert.That(allMaxY, Is.EqualTo(17.8f).Within(0.001f));
            Assert.That(allAreaSum, Is.EqualTo(60.8f * 35.6f).Within(0.05f));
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
