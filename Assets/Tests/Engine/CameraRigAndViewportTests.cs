using System;
using System.Collections;
using System.IO;
using Murim.Core.Camera;
using Murim.View;
using Murim.View.Dev;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = NUnit.Framework.Is;

namespace Murim.Tests.Engine
{
    public sealed class CameraRigAndViewportTests : InputTestFixture
    {
        private Keyboard _keyboard;
        private Mouse _mouse;

        public override void Setup()
        {
            base.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
        }

        [UnityTearDown]
        public IEnumerator TearDownValleyScene()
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
        public IEnumerator T_ENG_03_CameraRigAppliesSetStateAndLocksRotationAcrossSixtyInputFrames()
        {
            // T-ENG-03 (F-05, CE-3)
            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);

            CameraRig rig = bootstrap.CameraRig;
            Camera mainCamera = bootstrap.MainCamera;
            rig.enabled = false;

            rig.SetState(new ViewState(480f, 270f, 2f));
            Assert.That(mainCamera.transform.position.x, Is.EqualTo(4.8f).Within(0.001f));
            Assert.That(mainCamera.transform.position.y, Is.EqualTo(2.7f).Within(0.001f));
            Assert.That(mainCamera.transform.position.z, Is.EqualTo(-10f).Within(0.001f));
            Assert.That(mainCamera.orthographicSize, Is.EqualTo(2.7f).Within(0.001f));
            Assert.That(mainCamera.transform.rotation, Is.EqualTo(Quaternion.identity));

            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.A, Key.S, Key.Minus));
            yield return null;

            var viewport = new RectInt(0, 0, 1920, 1080);
            for (int frame = 0; frame < 60; frame++)
            {
                rig.InputReader.Read(true, viewport, 1f / 60f, out CameraInput input);
                if (frame == 0)
                {
                    Assert.That(input.PanLeft && input.PanDown && input.ZoomOutHeld, Is.True);
                }

                rig.StepAndApply(in input);
                Assert.That(mainCamera.transform.rotation, Is.EqualTo(Quaternion.identity));
                yield return null;
            }

            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return null;

            Assert.That(rig.State.Zoom, Is.LessThan(2f));
            Assert.That(rig.State.CenterX, Is.LessThan(480f));
            Assert.That(rig.State.CenterY, Is.LessThan(270f));
        }

        [UnityTest]
        public IEnumerator T_ENG_04_LetterboxViewportPreservesRigStateAndBarsCamera()
        {
            // T-ENG-04 (F-06, EC-1, EC-5, RC-8)
            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);

            CameraRig rig = bootstrap.CameraRig;
            LetterboxViewport letterbox = bootstrap.LetterboxViewport;
            Camera mainCamera = bootstrap.MainCamera;
            Camera barsCamera = bootstrap.BarsCamera;
            rig.enabled = false;

            var expectedState = new ViewState(480f, 270f, 2f);
            rig.SetState(expectedState);

            RenderTexture rt1920x1200 = null;
            RenderTexture rt2560x1080 = null;
            RenderTexture originalTarget = mainCamera.targetTexture;

            try
            {
                rt1920x1200 = new RenderTexture(1920, 1200, 24);
                mainCamera.targetTexture = rt1920x1200;
                letterbox.SyncViewport(1920, 1200);
                AssertRectApprox(mainCamera.pixelRect, 0f, 60f, 1920f, 1080f);
                Assert.That(letterbox.ViewportPx, Is.EqualTo(new RectInt(0, 60, 1920, 1080)));
                Assert.That(rig.State, Is.EqualTo(expectedState));

                rt2560x1080 = new RenderTexture(2560, 1080, 24);
                mainCamera.targetTexture = rt2560x1080;
                letterbox.SyncViewport(2560, 1080);
                AssertRectApprox(mainCamera.pixelRect, 320f, 0f, 1920f, 1080f);
                Assert.That(letterbox.ViewportPx, Is.EqualTo(new RectInt(320, 0, 1920, 1080)));
                Assert.That(rig.State, Is.EqualTo(expectedState));

                letterbox.SyncViewport(0, 0);
                AssertRectApprox(mainCamera.pixelRect, 320f, 0f, 1920f, 1080f);
                Assert.That(letterbox.ViewportPx, Is.EqualTo(new RectInt(0, 0, 0, 0)));
                Assert.That(rig.State, Is.EqualTo(expectedState));

                Assert.That(barsCamera.clearFlags, Is.EqualTo(CameraClearFlags.SolidColor));
                Assert.That(barsCamera.backgroundColor.r, Is.EqualTo(0f));
                Assert.That(barsCamera.backgroundColor.g, Is.EqualTo(0f));
                Assert.That(barsCamera.backgroundColor.b, Is.EqualTo(0f));
                Assert.That(barsCamera.cullingMask, Is.EqualTo(0));
            }
            finally
            {
                mainCamera.targetTexture = originalTarget;
                if (rt1920x1200 != null)
                {
                    rt1920x1200.Release();
                    UnityEngine.Object.DestroyImmediate(rt1920x1200);
                }

                if (rt2560x1080 != null)
                {
                    rt2560x1080.Release();
                    UnityEngine.Object.DestroyImmediate(rt2560x1080);
                }
            }
        }

        [UnityTest]
        public IEnumerator T_ENG_08_DevCaptureProducesIdentical1920x1080PngsAndRestoresRect()
        {
            // T-ENG-08 (CE-4, EC-4, EC-6, RC-3, RC-6)
            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);

            CameraRig rig = bootstrap.CameraRig;
            LetterboxViewport letterbox = bootstrap.LetterboxViewport;
            Camera mainCamera = bootstrap.MainCamera;
            rig.enabled = false;

            RenderTexture nonSixteenNineRt = null;
            RenderTexture originalTarget = mainCamera.targetTexture;
            Texture2D loadedTex = null;

            try
            {
                nonSixteenNineRt = new RenderTexture(1920, 1200, 24);
                mainCamera.targetTexture = nonSixteenNineRt;
                letterbox.SyncViewport(1920, 1200);
                Rect expectedRect = mainCamera.rect;
                Assert.That(expectedRect, Is.Not.EqualTo(new Rect(0f, 0f, 1f, 1f)));

                string capturePath = Path.Combine("artifacts", "capture", "v0.1.0-default-1920x1080.png");
                DevCapture.CaptureToFile(mainCamera, capturePath);
                Assert.That(File.Exists(capturePath), Is.True);
                AssertRectApprox(mainCamera.rect, expectedRect.x, expectedRect.y, expectedRect.width, expectedRect.height);
                Assert.That(mainCamera.targetTexture, Is.EqualTo(nonSixteenNineRt));

                byte[] capture1 = File.ReadAllBytes(capturePath);
                loadedTex = new Texture2D(2, 2);
                Assert.That(ImageConversion.LoadImage(loadedTex, capture1), Is.True);
                Assert.That(loadedTex.width, Is.EqualTo(1920));
                Assert.That(loadedTex.height, Is.EqualTo(1080));

                // Verify idle stability over 120 frames with CameraRig enabled, then re-apply non-16:9 rect for capture 2.
                rig.enabled = true;
                for (int i = 0; i < 120; i++)
                {
                    yield return null;
                }

                Assert.That(rig.State, Is.EqualTo(ViewState.Default));
                rig.enabled = false;
                mainCamera.targetTexture = nonSixteenNineRt;
                letterbox.SyncViewport(1920, 1200);
                expectedRect = mainCamera.rect;

                byte[] capture2 = DevCapture.CaptureToPngBytes(mainCamera);
                AssertRectApprox(mainCamera.rect, expectedRect.x, expectedRect.y, expectedRect.width, expectedRect.height);
                Assert.That(capture2, Is.EqualTo(capture1));

                Press(_keyboard.equalsKey);
                yield return null;
                rig.InputReader.Read(true, letterbox.ViewportPx, 0.1f, out CameraInput zoomInput);
                Assert.That(zoomInput.ZoomInHeld, Is.True);
                rig.StepAndApply(in zoomInput);
                Release(_keyboard.equalsKey);
                yield return null;

                Press(_keyboard.dKey);
                yield return null;
                rig.InputReader.Read(true, letterbox.ViewportPx, 0.1f, out CameraInput panInput);
                Assert.That(panInput.PanRight, Is.True);
                rig.StepAndApply(in panInput);
                Release(_keyboard.dKey);
                yield return null;
                Assert.That(rig.State, Is.Not.EqualTo(ViewState.Default));

                Press(_keyboard.rKey);
                yield return null;
                rig.InputReader.Read(true, letterbox.ViewportPx, 0.1f, out CameraInput resetInput);
                Assert.That(resetInput.ResetPressed, Is.True);
                rig.StepAndApply(in resetInput);
                Release(_keyboard.rKey);
                yield return null;
                Assert.That(rig.State, Is.EqualTo(ViewState.Default));

                byte[] capture3 = DevCapture.CaptureToPngBytes(mainCamera);
                AssertRectApprox(mainCamera.rect, expectedRect.x, expectedRect.y, expectedRect.width, expectedRect.height);
                Assert.That(capture3, Is.EqualTo(capture1));
            }
            finally
            {
                mainCamera.targetTexture = originalTarget;
                if (loadedTex != null)
                {
                    UnityEngine.Object.DestroyImmediate(loadedTex);
                }

                if (nonSixteenNineRt != null)
                {
                    nonSixteenNineRt.Release();
                    UnityEngine.Object.DestroyImmediate(nonSixteenNineRt);
                }
            }
        }

        [UnityTest]
        public IEnumerator T_ENG_10_PerFrameUpdatePathAllocatesZeroGcMemory()
        {
            // T-ENG-10 (EC-6)
            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);

            CameraRig rig = bootstrap.CameraRig;
            LetterboxViewport letterbox = bootstrap.LetterboxViewport;
            CameraInputReader reader = rig.InputReader;
            rig.enabled = false;

            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.D, Key.W, Key.Equals));
            Set(_mouse.position, new Vector2(960f, 540f));
            yield return null;

            // Warmup call before GC assertion.
            letterbox.SyncViewport();
            Assert.That(letterbox.ViewportPx.width, Is.GreaterThan(0));
            reader.Read(true, letterbox.ViewportPx, 1f / 60f, out CameraInput warmupInput);
            Assert.That(warmupInput.PanRight && warmupInput.PanUp && warmupInput.ZoomInHeld, Is.True);
            rig.StepAndApply(in warmupInput);

            Assert.That(
                () =>
                {
                    for (int i = 0; i < 300; i++)
                    {
                        letterbox.SyncViewport();
                        reader.Read(true, letterbox.ViewportPx, 1f / 60f, out CameraInput input);
                        rig.StepAndApply(in input);
                    }
                },
                UnityEngine.TestTools.Constraints.Is.Not.AllocatingGCMemory());

            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return null;
        }

        private static void AssertRectApprox(Rect actual, float x, float y, float width, float height)
        {
            Assert.That(actual.x, Is.EqualTo(x).Within(0.001f));
            Assert.That(actual.y, Is.EqualTo(y).Within(0.001f));
            Assert.That(actual.width, Is.EqualTo(width).Within(0.001f));
            Assert.That(actual.height, Is.EqualTo(height).Within(0.001f));
        }
    }
}
