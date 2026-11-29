using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
    public sealed class WorldArtPlayModeTests
    {
        private const float WorldTol = 0.001f;
        private const string CaptureDirectory = "artifacts/capture";

        private readonly struct CaptureSpec
        {
            public readonly string FileName;
            public readonly ViewState State;

            public CaptureSpec(string fileName, float centerX, float centerY, float zoom)
            {
                FileName = fileName;
                State = new ViewState(centerX, centerY, zoom);
            }
        }

        private static readonly CaptureSpec[] PerimeterCaptures =
        {
            new CaptureSpec("v0.2.0-perimeter-n.png", 0f, 1200f, 1f),
            new CaptureSpec("v0.2.0-perimeter-e.png", 2040f, 0f, 1f),
            new CaptureSpec("v0.2.0-perimeter-s.png", 0f, -1200f, 1f),
            new CaptureSpec("v0.2.0-perimeter-w.png", -2040f, 0f, 1f),
            new CaptureSpec("v0.2.0-perimeter-ne.png", 2040f, 1200f, 1f),
            new CaptureSpec("v0.2.0-perimeter-se.png", 2040f, -1200f, 1f),
            new CaptureSpec("v0.2.0-perimeter-sw.png", -2040f, -1200f, 1f),
            new CaptureSpec("v0.2.0-perimeter-nw.png", -2040f, 1200f, 1f),
            new CaptureSpec("v0.2.0-perimeter-ne-zoom2x.png", 2520f, 1470f, 2f),
        };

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
        public IEnumerator T_ART_04_ValleyLoadsAll17WorldSpritesWithBoundsZeroMistOverlapAndCaptures()
        {
            // T-ART-04
            var observedWarnings = new List<string>();
            Application.LogCallback logHandler = (condition, _, type) =>
            {
                if (type == LogType.Warning && condition.Contains("World tile missing"))
                {
                    observedWarnings.Add(condition);
                }
            };

            Application.logMessageReceived += logHandler;
            try
            {
                yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
                yield return null;

                Assert.That(observedWarnings, Is.Empty, "Unexpected World tile missing warning(s).");

                Scene activeScene = SceneManager.GetActiveScene();
                GameObject[] roots = activeScene.GetRootGameObjects();
                Assert.That(roots.Length, Is.EqualTo(1));
                Assert.That(roots[0].name, Is.EqualTo("Valley"));

                ValleyBootstrap bootstrap = roots[0].GetComponent<ValleyBootstrap>();
                Assert.That(bootstrap, Is.Not.Null);
                Assert.That(bootstrap.MainCamera, Is.Not.Null);
                Assert.That(bootstrap.CameraRig, Is.Not.Null);

                SpriteRenderer[] renderers = roots[0].GetComponentsInChildren<SpriteRenderer>(true);
                Assert.That(renderers.Length, Is.EqualTo(WorldMapTable.Entries.Length));
                Assert.That(renderers.Length, Is.EqualTo(17));

                var byName = new Dictionary<string, SpriteRenderer>(StringComparer.Ordinal);
                for (int i = 0; i < renderers.Length; i++)
                {
                    SpriteRenderer sr = renderers[i];
                    byName[sr.gameObject.name] = sr;
                }

                for (int i = 0; i < WorldMapTable.Entries.Length; i++)
                {
                    WorldSpriteEntry entry = WorldMapTable.Entries[i];
                    Assert.That(
                        byName.TryGetValue(entry.ResourceName, out SpriteRenderer sr),
                        Is.True,
                        $"Missing world tile {entry.ResourceName}.");
                    Assert.That(sr.sprite, Is.Not.Null, $"{entry.ResourceName} sprite is null.");
                    Assert.That(sr.sharedMaterial, Is.Not.Null, $"{entry.ResourceName} material is null.");
                    Assert.That(sr.sharedMaterial.name, Is.EqualTo("ValleySpriteUnlit"), entry.ResourceName);
                    Assert.That(
                        sr.sharedMaterial.shader.name,
                        Is.EqualTo("Universal Render Pipeline/2D/Sprite-Unlit-Default"),
                        entry.ResourceName);
                    Assert.That(sr.sortingLayerID, Is.EqualTo(0), entry.ResourceName);
                    Assert.That(sr.sortingOrder, Is.EqualTo(entry.SortingOrder), entry.ResourceName);

                    Rect spriteRect = sr.sprite.rect;
                    Assert.That(spriteRect.width, Is.EqualTo(entry.WidthWu * 200f).Within(WorldTol), entry.ResourceName);
                    Assert.That(spriteRect.height, Is.EqualTo(entry.HeightWu * 200f).Within(WorldTol), entry.ResourceName);
                    Assert.That(sr.sprite.pixelsPerUnit, Is.EqualTo(200f).Within(WorldTol), entry.ResourceName);

                    Bounds rendererBounds = sr.bounds;
                    Assert.That(rendererBounds.center.x, Is.EqualTo(entry.CenterXWu).Within(WorldTol), entry.ResourceName);
                    Assert.That(rendererBounds.center.y, Is.EqualTo(entry.CenterYWu).Within(WorldTol), entry.ResourceName);
                    Assert.That(rendererBounds.size.x, Is.EqualTo(entry.WidthWu).Within(WorldTol), entry.ResourceName);
                    Assert.That(rendererBounds.size.y, Is.EqualTo(entry.HeightWu).Within(WorldTol), entry.ResourceName);

                    Bounds spriteBounds = sr.sprite.bounds;
                    Assert.That(spriteBounds.center.x, Is.EqualTo(0f).Within(WorldTol), entry.ResourceName);
                    Assert.That(spriteBounds.center.y, Is.EqualTo(0f).Within(WorldTol), entry.ResourceName);
                    Assert.That(spriteBounds.size.x, Is.EqualTo(entry.WidthWu).Within(WorldTol), entry.ResourceName);
                    Assert.That(spriteBounds.size.y, Is.EqualTo(entry.HeightWu).Within(WorldTol), entry.ResourceName);

                    if (entry.IsMist)
                    {
                        float overlapX = Mathf.Min(rendererBounds.max.x, 28.8f) - Mathf.Max(rendererBounds.min.x, -28.8f);
                        float overlapY = Mathf.Min(rendererBounds.max.y, 16.2f) - Mathf.Max(rendererBounds.min.y, -16.2f);
                        Assert.That(
                            overlapX <= WorldTol || overlapY <= WorldTol,
                            Is.True,
                            $"Mist tile {entry.ResourceName} overlaps interior 3x3 world bounds.");
                    }
                }

                bootstrap.CameraRig.enabled = false;
                Directory.CreateDirectory(CaptureDirectory);

                byte[] defaultCapture = null;
                byte[] region002Capture = null;

                for (int i = 0; i < 9; i++)
                {
                    WorldSpriteEntry regionEntry = WorldMapTable.Entries[i];
                    Assert.That(regionEntry.IsMist, Is.False);
                    var regionState = new ViewState(regionEntry.CenterXWu * 100f, regionEntry.CenterYWu * 100f, 1f);
                    bootstrap.CameraRig.SetState(regionState);
                    yield return null;

                    string fileName = $"v0.2.0-region-00{i}.png";
                    string filePath = Path.Combine(CaptureDirectory, fileName);
                    DevCapture.CaptureToFile(bootstrap.MainCamera, filePath);
                    Assert.That(File.Exists(filePath), Is.True, $"Missing capture: {filePath}");

                    if (i == 0)
                    {
                        defaultCapture = DevCapture.CaptureToPngBytes(bootstrap.MainCamera);
                        AssertCaptureIsNonBlackAndNonUniform(defaultCapture);
                    }
                    else if (i == 2)
                    {
                        region002Capture = DevCapture.CaptureToPngBytes(bootstrap.MainCamera);
                    }
                }

                Assert.That(defaultCapture, Is.Not.Null);
                Assert.That(region002Capture, Is.Not.Null);
                Assert.That(region002Capture, Is.Not.EqualTo(defaultCapture));

                byte[] zoomedNeCapture = null;
                for (int i = 0; i < PerimeterCaptures.Length; i++)
                {
                    CaptureSpec spec = PerimeterCaptures[i];
                    bootstrap.CameraRig.SetState(spec.State);
                    yield return null;

                    string filePath = Path.Combine(CaptureDirectory, spec.FileName);
                    DevCapture.CaptureToFile(bootstrap.MainCamera, filePath);
                    Assert.That(File.Exists(filePath), Is.True, $"Missing capture: {filePath}");

                    if (spec.FileName == "v0.2.0-perimeter-ne-zoom2x.png")
                    {
                        zoomedNeCapture = DevCapture.CaptureToPngBytes(bootstrap.MainCamera);
                    }
                }

                Assert.That(zoomedNeCapture, Is.Not.Null);
                Assert.That(zoomedNeCapture, Is.Not.EqualTo(defaultCapture));
            }
            finally
            {
                Application.logMessageReceived -= logHandler;
            }
        }

        private static void AssertCaptureIsNonBlackAndNonUniform(byte[] pngBytes)
        {
            Assert.That(pngBytes, Is.Not.Null.And.Length.GreaterThan(0));
            var decoded = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                Assert.That(decoded.LoadImage(pngBytes), Is.True);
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
        }
    }
}
