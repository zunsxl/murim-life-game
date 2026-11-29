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
            // T-ENG-01 (F-02, F-06, EC-6, RC-2, RC-6)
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
            Assert.That(mainCamera.backgroundColor.r, Is.EqualTo(0f));
            Assert.That(mainCamera.backgroundColor.g, Is.EqualTo(0f));
            Assert.That(mainCamera.backgroundColor.b, Is.EqualTo(0f));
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
        public void T_ENG_02_ValleyLayerTableMatchesSpecOrderAndUniqueness()
        {
            // T-ENG-02
            (string ArtId, string ResourceName, int SortingOrder)[] expected =
            {
                ("ART-001", "art001_base_terrain", 0),
                ("ART-003", "art003_stream_river", 10),
                ("ART-003", "art003_waterfall", 20),
                ("ART-002", "art002_slope_upper_terrace", 30),
                ("ART-002", "art002_slope_north_riverbank", 40),
                ("ART-004", "art004_spring_pool", 50),
                ("ART-007", "art007_bamboo_rear", 60),
                ("ART-006", "art006_trees_backdrop", 70),
                ("ART-007", "art007_bamboo_front", 80),
                ("ART-005", "art005_rocks_ridge_crags", 90),
                ("ART-006", "art006_trees_ridge", 100),
                ("ART-005", "art005_rocks_waterfall_gorge", 110),
                ("ART-005", "art005_rocks_mid_left", 120),
                ("ART-005", "art005_rocks_east_clearing", 130),
                ("ART-005", "art005_rocks_north_bank", 140),
                ("ART-005", "art005_rocks_south_bank", 150),
                ("ART-008", "art008_wildflowers", 160),
                ("ART-008", "art008_ferns", 170),
                ("ART-008", "art008_shrubs", 180),
                ("ART-006", "art006_trees_mid_left_pine", 190),
                ("ART-006", "art006_trees_left_blossom", 200),
                ("ART-004", "art004_central_pine", 210),
            };

            (string ArtId, string ResourceName, int SortingOrder)[] actual = ValleyLayerTable.Layers;
            Assert.That(actual.Length, Is.EqualTo(22));
            Assert.That(actual[0].SortingOrder, Is.EqualTo(0));
            Assert.That(actual[actual.Length - 1].SortingOrder, Is.EqualTo(210));

            var seenNames = new HashSet<string>();
            int previousOrder = int.MinValue;
            for (int i = 0; i < actual.Length; i++)
            {
                Assert.That(actual[i].ArtId, Is.EqualTo(expected[i].ArtId));
                Assert.That(actual[i].ResourceName, Is.EqualTo(expected[i].ResourceName));
                Assert.That(actual[i].SortingOrder, Is.EqualTo(expected[i].SortingOrder));
                Assert.That(seenNames.Add(actual[i].ResourceName), Is.True);
                Assert.That(actual[i].SortingOrder, Is.GreaterThan(previousOrder));
                previousOrder = actual[i].SortingOrder;
            }
        }

    }
}
