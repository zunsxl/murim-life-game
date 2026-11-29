using System;
using System.Collections;
using System.Collections.Generic;
using Murim.Core.Camera;
using Murim.View;
using Murim.View.Dev;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Murim.Tests.Engine.Art
{
    [Category("Art")]
    public sealed class ValleyArtPlayModeTests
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
        public IEnumerator T_ART_04_ValleyLoadsAll22LayersWithBoundsSortOrderMaterialAndCaptures()
        {
            // T-ART-04
            var observedWarnings = new List<string>();
            Application.LogCallback logHandler = (condition, _, type) =>
            {
                if (type == LogType.Warning && condition.Contains("Valley layer missing"))
                {
                    observedWarnings.Add(condition);
                }
            };

            Application.logMessageReceived += logHandler;
            try
            {
                yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
                yield return null;

                Assert.That(observedWarnings, Is.Empty, "Unexpected Valley layer missing warning(s).");

                Scene activeScene = SceneManager.GetActiveScene();
                GameObject[] roots = activeScene.GetRootGameObjects();
                Assert.That(roots.Length, Is.EqualTo(1));
                Assert.That(roots[0].name, Is.EqualTo("Valley"));

                ValleyBootstrap bootstrap = roots[0].GetComponent<ValleyBootstrap>();
                Assert.That(bootstrap, Is.Not.Null);
                Assert.That(bootstrap.MainCamera, Is.Not.Null);
                Assert.That(bootstrap.CameraRig, Is.Not.Null);

                SpriteRenderer[] renderers = roots[0].GetComponentsInChildren<SpriteRenderer>(true);
                Assert.That(renderers.Length, Is.EqualTo(22));

                var byName = new Dictionary<string, SpriteRenderer>(StringComparer.Ordinal);
                for (int i = 0; i < renderers.Length; i++)
                {
                    SpriteRenderer sr = renderers[i];
                    byName[sr.gameObject.name] = sr;
                }

                for (int i = 0; i < ValleyLayerTable.Layers.Length; i++)
                {
                    (string _, string resourceName, int expectedSortOrder) = ValleyLayerTable.Layers[i];
                    Assert.That(byName.TryGetValue(resourceName, out SpriteRenderer sr), Is.True, $"Missing layer {resourceName}.");
                    Assert.That(sr.sprite, Is.Not.Null, $"{resourceName} sprite is null.");
                    Assert.That(sr.sharedMaterial, Is.Not.Null, $"{resourceName} material is null.");
                    Assert.That(sr.sharedMaterial.name, Is.EqualTo("ValleySpriteUnlit"), resourceName);
                    Assert.That(
                        sr.sharedMaterial.shader.name,
                        Is.EqualTo("Universal Render Pipeline/2D/Sprite-Unlit-Default"),
                        resourceName);
                    Assert.That(sr.sortingOrder, Is.EqualTo(expectedSortOrder), resourceName);

                    Rect spriteRect = sr.sprite.rect;
                    Assert.That(spriteRect.width, Is.EqualTo(3840f).Within(0.001f), resourceName);
                    Assert.That(spriteRect.height, Is.EqualTo(2160f).Within(0.001f), resourceName);
                    Assert.That(sr.sprite.pixelsPerUnit, Is.EqualTo(200f).Within(0.001f), resourceName);

                    Bounds rendererBounds = sr.bounds;
                    Assert.That(rendererBounds.center.x, Is.EqualTo(0f).Within(0.001f), resourceName);
                    Assert.That(rendererBounds.center.y, Is.EqualTo(0f).Within(0.001f), resourceName);
                    Assert.That(rendererBounds.size.x, Is.EqualTo(19.2f).Within(0.001f), resourceName);
                    Assert.That(rendererBounds.size.y, Is.EqualTo(10.8f).Within(0.001f), resourceName);

                    Bounds spriteBounds = sr.sprite.bounds;
                    Assert.That(spriteBounds.center.x, Is.EqualTo(0f).Within(0.001f), resourceName);
                    Assert.That(spriteBounds.center.y, Is.EqualTo(0f).Within(0.001f), resourceName);
                    Assert.That(spriteBounds.size.x, Is.EqualTo(19.2f).Within(0.001f), resourceName);
                    Assert.That(spriteBounds.size.y, Is.EqualTo(10.8f).Within(0.001f), resourceName);
                }

                byte[] defaultCapture = DevCapture.CaptureToPngBytes(bootstrap.MainCamera);
                Assert.That(defaultCapture, Is.Not.Null.And.Length.GreaterThan(0));

                var decoded = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                try
                {
                    Assert.That(decoded.LoadImage(defaultCapture), Is.True);
                    Assert.That(decoded.width, Is.EqualTo(1920));
                    Assert.That(decoded.height, Is.EqualTo(1080));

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

                    Assert.That(hasNonBlack, Is.True, "Default capture must not be solid black.");
                    Assert.That(hasVariation, Is.True, "Default capture must not be uniform.");
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(decoded);
                }

                bootstrap.CameraRig.SetState(new ViewState(200f, 100f, 2f));
                yield return null;

                byte[] zoomedPannedCapture = DevCapture.CaptureToPngBytes(bootstrap.MainCamera);
                Assert.That(zoomedPannedCapture, Is.Not.Null.And.Length.GreaterThan(0));
                Assert.That(zoomedPannedCapture, Is.Not.EqualTo(defaultCapture));
            }
            finally
            {
                Application.logMessageReceived -= logHandler;
            }
        }
    }
}
