using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Murim.Core.Camera;
using Murim.Core.World;
using Murim.View;
using Murim.View.Dev;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Murim.Tests.Engine
{
    public sealed class DevWalkerTests : InputTestFixture
    {
        private static readonly Regex WalkerOnLogRegex = new Regex(
            @"^walker on at \(-?\d+(?:\.\d+)?(?:E[+-]?\d+)?, -?\d+(?:\.\d+)?(?:E[+-]?\d+)?\)$",
            RegexOptions.CultureInvariant);

        private readonly List<UnityEngine.Object> _allocatedAssets = new List<UnityEngine.Object>();
        private Keyboard _keyboard;
        private Application.LogCallback _activeLogCallback;

        public override void Setup()
        {
            base.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            DevWalker.FocusOverrideForTests = true;
            DevCollisionOverlay.FocusOverrideForTests = true;
        }

        [UnityTearDown]
        public IEnumerator TearDownValleyScene()
        {
            DevWalker.FocusOverrideForTests = null;
            DevCollisionOverlay.FocusOverrideForTests = null;
            if (_activeLogCallback != null)
            {
                Application.logMessageReceived -= _activeLogCallback;
                _activeLogCallback = null;
            }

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
        public IEnumerator T_ENG_13_DepthSortingCanopyFadeAndSolidRockOcclusionMatchPixels()
        {
            // T-ENG-13 (F-02, EC-1, RC-5)
            // Tree at (0, 0): blue trunk [-5, 5] x [0, 20], green canopy [-40, 40] x [10, 90].
            // Rock at (300, 10): grey solid [-25..25 around 300] x [10, 70].
            var treeBase = new AtlasCutout(4, 4, 32, 64, -5f, 0f);
            var treeCanopy = new AtlasCutout(40, 4, 256, 256, -40f, 10f);
            var tree = new OccluderDef(
                "test_tree",
                OcclusionMode.Fade,
                0f,
                0f,
                treeBase,
                true,
                treeCanopy,
                new RectCu(-40f, 10f, 40f, 90f),
                false,
                default);

            var rockBase = new AtlasCutout(300, 4, 160, 192, 275f, 10f);
            var rock = new OccluderDef(
                "test_rock",
                OcclusionMode.Solid,
                300f,
                10f,
                rockBase,
                false,
                default,
                default,
                false,
                default);

            WorldData worldData = CreateSingleRegionWorld(
                new[] { tree, rock },
                Array.Empty<Capsule>(),
                Array.Empty<BarrierLoop>(),
                Array.Empty<MovementProbe>());

            Texture2D atlasTex = CreateBlankAtlas(512, 512);
            FillAtlasRect(atlasTex, 4, 4, 32, 64, new Color32(0, 0, 220, 255));
            FillAtlasRect(atlasTex, 40, 4, 256, 256, new Color32(0, 200, 0, 255));
            FillAtlasRect(atlasTex, 300, 4, 160, 192, new Color32(128, 128, 128, 255));
            atlasTex.Apply(false, false);

            SetupOverrides(worldData, new Color32(40, 60, 40, 255), atlasTex);

            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);

            DevWalker walker = bootstrap.GetComponent<DevWalker>();
            Assert.That(walker, Is.Not.Null);

            DepthOrder depthOrder = bootstrap.BuiltWorld.DepthOrder;
            int treeOrderIdx = depthOrder.IndexOf(0, 0);
            int rockOrderIdx = depthOrder.IndexOf(0, 1);

            SpriteRenderer treeCanopyRenderer = FindChildRenderer(bootstrap.transform, "test_tree_canopy");
            SpriteRenderer rockRenderer = FindChildRenderer(bootstrap.transform, "test_rock");
            Assert.That(treeCanopyRenderer, Is.Not.Null);
            Assert.That(rockRenderer, Is.Not.Null);

            // 1. North of tree (fy = 20 >= AnchorY 0): chest (0, 40) shows canopy (alpha 0.35) over figure (#EDE6D6).
            walker.SpawnAt(0f, 20f);
            Assert.That(walker.FigureRenderer.sortingOrder, Is.LessThan(depthOrder.BaseOrder(treeOrderIdx)));

            float settleDeadline = Time.realtimeSinceStartup + 5f;
            while (Mathf.Abs(treeCanopyRenderer.color.a - 0.35f) > 0.001f
                && Time.realtimeSinceStartup < settleDeadline)
            {
                yield return null;
            }

            Assert.That(treeCanopyRenderer.color.a, Is.EqualTo(0.35f).Within(0.001f));
            yield return null;

            Color32 northTreeChest = CapturePixelAtWorld(bootstrap.MainCamera, bootstrap.CameraRig.State, 0f, 40f);
            // Expected Gamma blend: 0.35 * (0, 200, 0) + 0.65 * (237, 230, 214) = (154, 219.5, 139)
            AssertColorApprox(northTreeChest, 154, 220, 139, 18, "North of tree chest blend");

            // Check sorting order flips only on crossing tree AnchorY (0).
            walker.SpawnAt(0f, 0f);
            Assert.That(walker.FigureRenderer.sortingOrder, Is.LessThan(depthOrder.BaseOrder(treeOrderIdx)));
            walker.SpawnAt(0f, -0.01f);
            Assert.That(walker.FigureRenderer.sortingOrder, Is.GreaterThan(depthOrder.CanopyOrder(treeOrderIdx)));
            // -0.01f is also south of rock (AnchorY 10f).
            Assert.That(walker.FigureRenderer.sortingOrder, Is.GreaterThan(depthOrder.BaseOrder(rockOrderIdx)));

            // 2. South of tree (fy = -15 < AnchorY 0): chest (0, 5) shows pure figure (#EDE6D6) and canopy restores.
            walker.SpawnAt(0f, -15f);
            settleDeadline = Time.realtimeSinceStartup + 5f;
            while (Mathf.Abs(treeCanopyRenderer.color.a - 1f) > 0.001f
                && Time.realtimeSinceStartup < settleDeadline)
            {
                yield return null;
            }

            Assert.That(treeCanopyRenderer.color.a, Is.EqualTo(1f).Within(0.001f));
            yield return null;

            Color32 southTreeChest = CapturePixelAtWorld(bootstrap.MainCamera, bootstrap.CameraRig.State, 0f, 5f);
            AssertColorApprox(southTreeChest, 237, 230, 214, 15, "South of tree chest figure");

            // 3. North of rock (fy = 20 >= AnchorY 10): chest (300, 40) shows solid rock grey (128, 128, 128), no fade.
            walker.SpawnAt(300f, 20f);
            Assert.That(walker.FigureRenderer.sortingOrder, Is.LessThan(depthOrder.BaseOrder(rockOrderIdx)));
            yield return null;
            yield return null;

            Assert.That(rockRenderer.color.a, Is.EqualTo(1f));
            Color32 northRockChest = CapturePixelAtWorld(bootstrap.MainCamera, bootstrap.CameraRig.State, 300f, 40f);
            AssertColorApprox(northRockChest, 128, 128, 128, 10, "North of rock chest solid");

            // Sorting order flips only on crossing rock AnchorY (10).
            walker.SpawnAt(300f, 10f);
            Assert.That(walker.FigureRenderer.sortingOrder, Is.LessThan(depthOrder.BaseOrder(rockOrderIdx)));
            walker.SpawnAt(300f, 9.99f);
            Assert.That(walker.FigureRenderer.sortingOrder, Is.GreaterThan(depthOrder.BaseOrder(rockOrderIdx)));

            // 4. South of rock (fy = -5 < AnchorY 10): chest (300, 15) shows pure figure (#EDE6D6).
            walker.SpawnAt(300f, -5f);
            yield return null;
            yield return null;

            Color32 southRockChest = CapturePixelAtWorld(bootstrap.MainCamera, bootstrap.CameraRig.State, 300f, 15f);
            AssertColorApprox(southRockChest, 237, 230, 214, 15, "South of rock chest figure");
        }

        [UnityTest]
        public IEnumerator T_ENG_14_OverlappingCanopiesEaseSmoothlyWhileDistantCanopyAndTrunksStayOpaque()
        {
            // T-ENG-14 (F-02, EC-1, RC-5)
            var treeA = new OccluderDef(
                "tree_a",
                OcclusionMode.Fade,
                -15f,
                0f,
                new AtlasCutout(4, 4, 32, 32, -20f, 0f),
                true,
                new AtlasCutout(40, 4, 160, 160, -40f, 10f),
                new RectCu(-40f, 10f, 20f, 100f),
                false,
                default);

            var treeB = new OccluderDef(
                "tree_b",
                OcclusionMode.Fade,
                15f,
                0f,
                new AtlasCutout(4, 40, 32, 32, 10f, 0f),
                true,
                new AtlasCutout(204, 4, 160, 160, -20f, 10f),
                new RectCu(-20f, 10f, 40f, 100f),
                false,
                default);

            var treeFar = new OccluderDef(
                "tree_far",
                OcclusionMode.Fade,
                400f,
                0f,
                new AtlasCutout(4, 76, 32, 32, 395f, 0f),
                true,
                new AtlasCutout(40, 168, 160, 160, 350f, 10f),
                new RectCu(350f, 10f, 450f, 100f),
                false,
                default);

            WorldData worldData = CreateSingleRegionWorld(
                new[] { treeA, treeB, treeFar },
                Array.Empty<Capsule>(),
                Array.Empty<BarrierLoop>(),
                Array.Empty<MovementProbe>());

            Texture2D atlasTex = CreateSolidTexture(512, 512, TextureFormat.RGBA32, new Color32(40, 180, 40, 255));
            SetupOverrides(worldData, new Color32(100, 140, 80, 255), atlasTex);

            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            DevWalker walker = bootstrap.GetComponent<DevWalker>();

            SpriteRenderer baseA = FindChildRenderer(bootstrap.transform, "tree_a_base");
            SpriteRenderer canopyA = FindChildRenderer(bootstrap.transform, "tree_a_canopy");
            SpriteRenderer baseB = FindChildRenderer(bootstrap.transform, "tree_b_base");
            SpriteRenderer canopyB = FindChildRenderer(bootstrap.transform, "tree_b_canopy");
            SpriteRenderer baseFar = FindChildRenderer(bootstrap.transform, "tree_far_base");
            SpriteRenderer canopyFar = FindChildRenderer(bootstrap.transform, "tree_far_canopy");

            OcclusionTunables tunables = bootstrap.OcclusionTunables;
            float maxRate = (1f - tunables.CanopyFadedAlpha) / tunables.CanopyFadeSeconds;

            walker.SpawnAt(-55f, 20f);
            yield return null;

            float prevA = canopyA.color.a;
            float prevB = canopyB.color.a;
            Assert.That(prevA, Is.EqualTo(1f));
            Assert.That(prevB, Is.EqualTo(1f));

            // Walk east into the overlap zone [-20, 20] (at x = 0, [fx-8, fx+8] = [-8, 8] is inside both).
            SetKeys(Key.D);
            float deadline = Time.realtimeSinceStartup + 5f;
            while (walker.X < 0f && Time.realtimeSinceStartup < deadline)
            {
                float frameDt = Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.1f);
                yield return null;
                SampleFadeStep(canopyA, canopyB, canopyFar, baseA, baseB, baseFar, ref prevA, ref prevB, maxRate, frameDt);
            }

            SetKeys();
            Assert.That(walker.X, Is.GreaterThanOrEqualTo(0f));

            // Settle at overlap center until both canopies reach 0.35.
            deadline = Time.realtimeSinceStartup + 5f;
            while ((prevA > 0.3505f || prevB > 0.3505f) && Time.realtimeSinceStartup < deadline)
            {
                float frameDt = Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.1f);
                yield return null;
                SampleFadeStep(canopyA, canopyB, canopyFar, baseA, baseB, baseFar, ref prevA, ref prevB, maxRate, frameDt);
            }

            Assert.That(canopyA.color.a, Is.EqualTo(0.35f).Within(0.001f));
            Assert.That(canopyB.color.a, Is.EqualTo(0.35f).Within(0.001f));

            // Walk east out past x = 55 ([fx-8, fx+8] = [47, 63] > 40, clear of both).
            SetKeys(Key.D);
            deadline = Time.realtimeSinceStartup + 5f;
            while (walker.X < 55f && Time.realtimeSinceStartup < deadline)
            {
                float frameDt = Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.1f);
                yield return null;
                SampleFadeStep(canopyA, canopyB, canopyFar, baseA, baseB, baseFar, ref prevA, ref prevB, maxRate, frameDt);
            }

            SetKeys();
            Assert.That(walker.X, Is.GreaterThanOrEqualTo(55f));

            // Wait until both canopies ease back to exact 1.0.
            deadline = Time.realtimeSinceStartup + 5f;
            while ((prevA < 1f || prevB < 1f) && Time.realtimeSinceStartup < deadline)
            {
                float frameDt = Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.1f);
                yield return null;
                SampleFadeStep(canopyA, canopyB, canopyFar, baseA, baseB, baseFar, ref prevA, ref prevB, maxRate, frameDt);
            }

            Assert.That(canopyA.color.a, Is.EqualTo(1f));
            Assert.That(canopyB.color.a, Is.EqualTo(1f));
            Assert.That(canopyFar.color.a, Is.EqualTo(1f));
            Assert.That(baseA.color.a, Is.EqualTo(1f));
            Assert.That(baseB.color.a, Is.EqualTo(1f));
            Assert.That(baseFar.color.a, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator T_ENG_15_WalkerF9SpawnMoveSlideSprintCancelBoundsResetAndLogsMatchSpec()
        {
            // T-ENG-15 (F-06, EC-2, RC-4, §3.9)
            var boulder = new Capsule(60f, 0f, 60f, 0f, 20f);
            var shorelineLoop = new BarrierLoop(
                "pond",
                BarrierKind.DeepWater,
                new[] { 150f, -120f, 350f, -120f, 350f, 120f, 150f, 120f });
            var blockedSeaLoop = new BarrierLoop(
                "blocked_sea",
                BarrierKind.DeepWater,
                new[] { 1000f, -400f, 1800f, -400f, 1800f, 400f, 1000f, 400f });

            WorldData worldData = CreateSingleRegionWorld(
                Array.Empty<OccluderDef>(),
                new[] { boulder },
                new[] { shorelineLoop, blockedSeaLoop },
                Array.Empty<MovementProbe>());
            var collisionWorld = new CollisionWorld(worldData);

            Texture2D atlasTex = CreateSolidTexture(256, 256, TextureFormat.RGBA32, Color.white);
            SetupOverrides(worldData, new Color32(100, 140, 80, 255), atlasTex);

            var capturedLogs = new List<string>();
            var unexpectedLogs = new List<string>();
            _activeLogCallback = (condition, stackTrace, type) =>
            {
                if (type == LogType.Log)
                {
                    capturedLogs.Add(condition);
                }
                else
                {
                    unexpectedLogs.Add($"{type}: {condition}");
                }
            };
            Application.logMessageReceived += _activeLogCallback;

            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            CameraRig rig = bootstrap.CameraRig;
            DevWalker walker = bootstrap.GetComponent<DevWalker>();
            Assert.That(walker, Is.Not.Null);
            Assert.That(walker.IsActive, Is.False);

            // 1. F9 over free ground (0, 0): spawns at (0, 0), suppresses camera pan.
            yield return PressAndReleaseKey(_keyboard.f9Key);
            Assert.That(walker.IsActive, Is.True);
            Assert.That(walker.X, Is.EqualTo(0f).Within(0.001f));
            Assert.That(walker.Y, Is.EqualTo(0f).Within(0.001f));
            Assert.That(rig.SuppressPanAndReset, Is.True);

            // Walk east (D) over open ground at 80 cu/s before reaching boulder (x <= 33).
            float startX = walker.X;
            float elapsedDt = 0f;
            float deadline = Time.realtimeSinceStartup + 5f;
            SetKeys(Key.D);
            while (elapsedDt < 0.15f && walker.X < 25f && Time.realtimeSinceStartup < deadline)
            {
                elapsedDt += Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.1f);
                yield return null;
            }

            SetKeys();
            yield return null;
            Assert.That(elapsedDt, Is.GreaterThan(0f));
            Assert.That(walker.X - startX, Is.EqualTo(80f * elapsedDt).Within(0.15f));
            Assert.That(walker.Y, Is.EqualTo(0f).Within(0.001f));
            Assert.That(rig.State.CenterX, Is.EqualTo(walker.X).Within(0.001f));

            // Opposing keys A + D cancel to zero movement.
            float xBeforeCancel = walker.X;
            float yBeforeCancel = walker.Y;
            SetKeys(Key.A, Key.D);
            for (int f = 0; f < 5; f++)
            {
                yield return null;
            }

            SetKeys();
            yield return null;
            Assert.That(walker.X, Is.EqualTo(xBeforeCancel).Within(0.0001f));
            Assert.That(walker.Y, Is.EqualTo(yBeforeCancel).Within(0.0001f));

            // Walk east into boulder (60, 0) r 20, then hold D + W to slide around it without penetrating.
            SetKeys(Key.D);
            deadline = Time.realtimeSinceStartup + 5f;
            while (walker.X < 32.9f && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                float dist = Vector2.Distance(new Vector2(walker.X, walker.Y), new Vector2(60f, 0f));
                Assert.That(dist, Is.GreaterThanOrEqualTo(26.99f));
            }

            // Hold D against boulder briefly to verify it halts at contact.
            for (int f = 0; f < 5; f++)
            {
                yield return null;
                float dist = Vector2.Distance(new Vector2(walker.X, walker.Y), new Vector2(60f, 0f));
                Assert.That(dist, Is.GreaterThanOrEqualTo(26.99f));
            }

            Assert.That(walker.X, Is.LessThanOrEqualTo(33.01f));

            SetKeys(Key.D, Key.W);
            deadline = Time.realtimeSinceStartup + 5f;
            while (walker.X < 85f && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                float dist = Vector2.Distance(new Vector2(walker.X, walker.Y), new Vector2(60f, 0f));
                Assert.That(dist, Is.GreaterThanOrEqualTo(26.99f));
            }

            SetKeys();
            yield return null;
            Assert.That(walker.X, Is.GreaterThan(60f));
            Assert.That(walker.Y, Is.GreaterThan(0f));

            // Walk east into deep shoreline [150, 350] x [-120, 120] and slide along shore with D + W without penetrating.
            walker.SpawnAt(130f, 0f);
            yield return null;
            SetKeys(Key.D);
            deadline = Time.realtimeSinceStartup + 5f;
            while (walker.X < 142.9f && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                Assert.That(collisionWorld.IsInsideLoop(walker.X, walker.Y), Is.False);
            }

            Assert.That(walker.X, Is.LessThanOrEqualTo(150f));
            SetKeys(Key.D, Key.W);
            deadline = Time.realtimeSinceStartup + 5f;
            while (walker.Y < 80f && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                Assert.That(collisionWorld.IsInsideLoop(walker.X, walker.Y), Is.False);
            }

            SetKeys();
            yield return null;
            Assert.That(walker.Y, Is.GreaterThan(40f));

            // Sprint (D + Shift) moves at 320 cu/s on open ground.
            walker.SpawnAt(-300f, 300f);
            yield return null;
            float sprintStartX = walker.X;
            float sprintDt = 0f;
            SetKeys(Key.D, Key.LeftShift);
            deadline = Time.realtimeSinceStartup + 5f;
            while (sprintDt < 0.25f && walker.X < -100f && Time.realtimeSinceStartup < deadline)
            {
                sprintDt += Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.1f);
                yield return null;
            }

            SetKeys();
            yield return null;
            Assert.That(sprintDt, Is.GreaterThan(0f));
            Assert.That(walker.X - sprintStartX, Is.EqualTo(320f * sprintDt).Within(0.25f));

            // Walk to East world edge: clamps at 2880 - 7 = 2873 while camera stays within perimeter bounds.
            walker.SpawnAt(2820f, 0f);
            yield return null;
            SetKeys(Key.D, Key.LeftShift);
            deadline = Time.realtimeSinceStartup + 5f;
            while (walker.X < 2872.9f && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            for (int f = 0; f < 5; f++)
            {
                yield return null;
            }

            SetKeys();
            yield return null;
            Assert.That(walker.X, Is.EqualTo(2880f - WorldScale.FigureRadiusCu).Within(0.01f));
            WorldBounds.ComputeMaxCenterOffset(
                rig.State.Zoom,
                rig.Tunables.PerimeterMistMarginCu,
                out float maxCamX,
                out float maxCamY);
            Assert.That(rig.State.CenterX, Is.EqualTo(maxCamX).Within(0.01f));
            Assert.That(Mathf.Abs(rig.State.CenterY), Is.LessThanOrEqualTo(maxCamY + 0.001f));

            // Press R: removes walker, clears suppression, resets camera to (0, 0, 1.5).
            yield return PressAndReleaseKey(_keyboard.rKey);
            Assert.That(walker.IsActive, Is.False);
            Assert.That(rig.SuppressPanAndReset, Is.False);
            Assert.That(rig.State, Is.EqualTo(new ViewState(0f, 0f, 1.5f)));

            // Press F9 twice from (0, 0): spawns at (0, 0), then turns off leaving camera in place.
            yield return PressAndReleaseKey(_keyboard.f9Key);
            Assert.That(walker.IsActive, Is.True);
            Assert.That(walker.X, Is.EqualTo(0f).Within(0.001f));
            yield return PressAndReleaseKey(_keyboard.f9Key);
            Assert.That(walker.IsActive, Is.False);
            Assert.That(rig.SuppressPanAndReset, Is.False);

            // F9 over shallow edge of deep water (200, 0): spawns at nearest free point outside shoreline.
            rig.SetState(new ViewState(200f, 0f, 1.5f));
            yield return null;
            yield return PressAndReleaseKey(_keyboard.f9Key);
            Assert.That(walker.IsActive, Is.True);
            Assert.That(collisionWorld.IsInsideLoop(walker.X, walker.Y), Is.False);
            Assert.That(Mathf.Abs(walker.X), Is.LessThanOrEqualTo(2880f - WorldScale.FigureRadiusCu));
            float spawnedNearShoreX = walker.X;
            yield return PressAndReleaseKey(_keyboard.f9Key);
            Assert.That(walker.IsActive, Is.False);
            Assert.That(rig.State.CenterX, Is.EqualTo(spawnedNearShoreX).Within(0.001f));

            // F9 over fully-blocked interior (1400, 0): logs "walker spawn blocked" and stays off.
            rig.SetState(new ViewState(1400f, 0f, 1.5f));
            yield return null;
            yield return PressAndReleaseKey(_keyboard.f9Key);
            Assert.That(walker.IsActive, Is.False);
            Assert.That(rig.SuppressPanAndReset, Is.False);
            Assert.That(capturedLogs, Has.Member("walker spawn blocked"));

            // Verify every log line emitted matches only the three path-free §3.9 formats.
            Assert.That(unexpectedLogs, Is.Empty);
            Assert.That(capturedLogs.Count, Is.GreaterThanOrEqualTo(4));
            for (int i = 0; i < capturedLogs.Count; i++)
            {
                string line = capturedLogs[i];
                bool valid = line == "walker off"
                    || line == "walker spawn blocked"
                    || WalkerOnLogRegex.IsMatch(line);
                Assert.That(valid, Is.True, $"Unexpected log line: '{line}'");
            }
        }

        [UnityTest]
        public IEnumerator T_ENG_16_CollisionOverlayTogglesMeshMaterialPropertyBlockAndEmptyWorldCleanly()
        {
            // T-ENG-16 (§3.9)
            var fadeOcc = new OccluderDef(
                "fade_occ",
                OcclusionMode.Fade,
                0f,
                0f,
                new AtlasCutout(4, 4, 32, 32, -5f, 0f),
                true,
                new AtlasCutout(40, 4, 64, 64, -10f, 10f),
                new RectCu(-20f, 10f, 20f, 50f),
                true,
                new Capsule(0f, 0f, 0f, 0f, 12f));

            var solidOcc = new OccluderDef(
                "solid_occ",
                OcclusionMode.Solid,
                100f,
                0f,
                new AtlasCutout(108, 4, 32, 32, 95f, 0f),
                false,
                default,
                default,
                true,
                new Capsule(90f, 0f, 110f, 0f, 8f));

            var standaloneCapsule = new Capsule(-100f, 50f, -100f, 50f, 15f);
            var barrierLoop = new BarrierLoop(
                "test_loop",
                BarrierKind.SteepBluff,
                new[] { 200f, 0f, 260f, 0f, 260f, 40f, 200f, 40f });
            var passProbe = new MovementProbe("pass_probe", -200f, -100f, -100f, -100f, true);
            var blockedProbe = new MovementProbe("blocked_probe", 180f, 20f, 240f, 20f, false);

            WorldData syntheticWorld = CreateSingleRegionWorld(
                new[] { fadeOcc, solidOcc },
                new[] { standaloneCapsule },
                new[] { barrierLoop },
                new[] { passProbe, blockedProbe });

            Texture2D atlasTex = CreateSolidTexture(256, 256, TextureFormat.RGBA32, Color.white);
            SetupOverrides(syntheticWorld, new Color32(100, 140, 80, 255), atlasTex);

            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            Material valleyMaterial = Resources.Load<Material>("Materials/ValleySpriteUnlit");
            Assert.That(valleyMaterial, Is.Not.Null);

            // Before first F10 press: zero MeshRenderers exist.
            Assert.That(UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Length, Is.EqualTo(0));

            // First F10 press: creates one line-topology MeshRenderer with UInt32, order 32000, MaterialPropertyBlock.
            yield return PressAndReleaseKey(_keyboard.f10Key);

            MeshRenderer[] renderers = UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
            Assert.That(renderers.Length, Is.EqualTo(1));
            MeshRenderer overlayRenderer = renderers[0];
            Assert.That(overlayRenderer.enabled, Is.True);
            Assert.That(overlayRenderer.sortingOrder, Is.EqualTo(32000));
            Assert.That(ReferenceEquals(overlayRenderer.sharedMaterial, valleyMaterial), Is.True);
            Assert.That(valleyMaterial.GetTexture("_MainTex"), Is.Null);

            var mpb = new MaterialPropertyBlock();
            overlayRenderer.GetPropertyBlock(mpb);
            Texture mainTex = mpb.GetTexture("_MainTex");
            Assert.That(mainTex, Is.Not.Null);
            Assert.That(mainTex.width, Is.EqualTo(1));
            Assert.That(mainTex.height, Is.EqualTo(1));

            MeshFilter meshFilter = overlayRenderer.GetComponent<MeshFilter>();
            Assert.That(meshFilter, Is.Not.Null);
            Mesh mesh = meshFilter.sharedMesh;
            Assert.That(mesh, Is.Not.Null);
            Assert.That(mesh.indexFormat, Is.EqualTo(IndexFormat.UInt32));
            Assert.That(mesh.GetTopology(0), Is.EqualTo(MeshTopology.Lines));

            // 2 circle capsules (2 * 24 = 48) + 1 stadium capsule (26) + 1 4-edge loop (4) + 1 fade rect (4) + 2 probes (2) = 84 segments = 168 indices.
            Assert.That(mesh.GetIndexCount(0), Is.EqualTo(168));

            Vector2[] uvs = mesh.uv;
            for (int i = 0; i < uvs.Length; i++)
            {
                Assert.That(uvs[i].x, Is.EqualTo(0.5f).Within(0.0001f));
                Assert.That(uvs[i].y, Is.EqualTo(0.5f).Within(0.0001f));
            }

            Color32[] colors = mesh.colors32;
            AssertContainsColor(colors, new Color32(255, 0, 0, 255));
            AssertContainsColor(colors, new Color32(255, 255, 0, 255));
            AssertContainsColor(colors, new Color32(0, 255, 0, 255));
            AssertContainsColor(colors, new Color32(255, 0, 255, 255));

            // Second F10 press: hides the overlay without creating a second renderer.
            yield return PressAndReleaseKey(_keyboard.f10Key);
            Assert.That(UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
            Assert.That(overlayRenderer.enabled, Is.False);

            // Destroy Valley and verify Mesh and white Texture2D are destroyed in OnDestroy.
            UnityEngine.Object.DestroyImmediate(bootstrap.gameObject);
            Assert.That(mesh == null, Is.True);
            Assert.That(mainTex == null, Is.True);

            // Now test an un-derived empty world.
            var emptyRegions = new RegionData[WorldData.RegionCount];
            for (int i = 0; i < WorldData.RegionCount; i++)
            {
                emptyRegions[i] = new RegionData(
                    i,
                    false,
                    $"ground_region_{i:D3}",
                    $"occluders_region_{i:D3}",
                    0,
                    0,
                    Array.Empty<OccluderDef>(),
                    Array.Empty<Capsule>(),
                    Array.Empty<BarrierLoop>(),
                    Array.Empty<MovementProbe>());
            }

            SetupOverrides(new WorldData(emptyRegions), new Color32(100, 140, 80, 255), atlasTex);

            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            yield return PressAndReleaseKey(_keyboard.f10Key);
            MeshRenderer[] emptyWorldRenderers = UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
            Assert.That(emptyWorldRenderers.Length, Is.EqualTo(1));
            Mesh emptyMesh = emptyWorldRenderers[0].GetComponent<MeshFilter>().sharedMesh;
            Assert.That(emptyMesh, Is.Not.Null);
            Assert.That(emptyMesh.indexFormat, Is.EqualTo(IndexFormat.UInt32));
            Assert.That(emptyMesh.GetIndexCount(0), Is.EqualTo(0));
            Assert.That(emptyMesh.vertexCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator T_ENG_15_SuppressPanAndResetAndUnfocusedInputGatingBehaveCorrectly()
        {
            // T-ENG-15 / T-ENG-16 behavioral regression (F2): CameraRig.SuppressPanAndReset and focus gating.
            var fadeTree = new OccluderDef(
                "focus_tree",
                OcclusionMode.Fade,
                0f,
                0f,
                new AtlasCutout(4, 4, 32, 64, -5f, 0f),
                true,
                new AtlasCutout(40, 4, 160, 160, -40f, 10f),
                new RectCu(-40f, 10f, 40f, 90f),
                false,
                default);

            WorldData worldData = CreateSingleRegionWorld(
                new[] { fadeTree },
                Array.Empty<Capsule>(),
                Array.Empty<BarrierLoop>(),
                Array.Empty<MovementProbe>());

            Texture2D atlasTex = CreateSolidTexture(256, 256, TextureFormat.RGBA32, new Color32(40, 180, 40, 255));
            SetupOverrides(worldData, new Color32(100, 140, 80, 255), atlasTex);

            yield return SceneManager.LoadSceneAsync("Valley", LoadSceneMode.Single);
            yield return null;

            ValleyBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<ValleyBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);

            CameraRig rig = bootstrap.CameraRig;
            DevWalker walker = bootstrap.GetComponent<DevWalker>();
            DevCollisionOverlay overlay = bootstrap.GetComponent<DevCollisionOverlay>();
            SpriteRenderer canopyRenderer = FindChildRenderer(bootstrap.transform, "focus_tree_canopy");
            Assert.That(walker, Is.Not.Null);
            Assert.That(overlay, Is.Not.Null);
            Assert.That(canopyRenderer, Is.Not.Null);

            // 1. CameraRig.SuppressPanAndReset suppresses pan, drag, and reset while keeping zoom active.
            rig.enabled = false;
            rig.SetState(new ViewState(120f, -80f, 1.5f));
            rig.SuppressPanAndReset = true;
            var suppressedInput = new CameraInput
            {
                PanRight = true,
                DragHeld = true,
                DragDeltaU = 0.25f,
                DragDeltaV = -0.15f,
                ResetPressed = true,
                WheelDetents = 1,
                CursorU = 0.5f,
                CursorV = 0.5f,
                ZoomInHeld = true,
                DeltaSeconds = 0.1f,
            };
            rig.StepAndApply(in suppressedInput);
            Assert.That(rig.State.CenterX, Is.EqualTo(120f).Within(0.001f));
            Assert.That(rig.State.CenterY, Is.EqualTo(-80f).Within(0.001f));
            Assert.That(rig.State.Zoom, Is.GreaterThan(1.5f));

            rig.SuppressPanAndReset = false;
            rig.SetState(rig.Tunables.LaunchView);
            rig.enabled = true;
            yield return null;

            // 2. DevCollisionOverlay ignores F10 while unfocused.
            DevCollisionOverlay.FocusOverrideForTests = false;
            yield return PressAndReleaseKey(_keyboard.f10Key);
            Assert.That(overlay.IsBuilt, Is.False);
            Assert.That(overlay.IsVisible, Is.False);
            Assert.That(UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Length, Is.EqualTo(0));
            DevCollisionOverlay.FocusOverrideForTests = true;

            // 3. DevWalker ignores F9 while inactive and unfocused.
            DevWalker.FocusOverrideForTests = false;
            yield return PressAndReleaseKey(_keyboard.f9Key);
            Assert.That(walker.IsActive, Is.False);

            // 4. While active and unfocused, DevWalker ignores F9, R, and WASD while canopy fade still ticks.
            walker.SpawnAt(0f, 20f);
            Assert.That(walker.IsActive, Is.True);
            Assert.That(canopyRenderer.color.a, Is.EqualTo(1f));

            yield return PressAndReleaseKey(_keyboard.f9Key);
            Assert.That(walker.IsActive, Is.True);

            yield return PressAndReleaseKey(_keyboard.rKey);
            Assert.That(walker.IsActive, Is.True);

            SetKeys(Key.D, Key.W);
            float settleDeadline = Time.realtimeSinceStartup + 5f;
            int heldFrames = 0;
            while ((heldFrames < 5 || Mathf.Abs(canopyRenderer.color.a - 0.35f) > 0.001f)
                && Time.realtimeSinceStartup < settleDeadline)
            {
                yield return null;
                heldFrames++;
            }

            SetKeys();
            yield return null;

            Assert.That(walker.IsActive, Is.True);
            Assert.That(walker.X, Is.EqualTo(0f).Within(0.0001f));
            Assert.That(walker.Y, Is.EqualTo(20f).Within(0.0001f));
            Assert.That(canopyRenderer.color.a, Is.EqualTo(0.35f).Within(0.001f));

            // 5. After despawning, canopy clear still ticks back to 1.0 cleanly while unfocused.
            DevWalker.FocusOverrideForTests = true;
            yield return PressAndReleaseKey(_keyboard.f9Key);
            Assert.That(walker.IsActive, Is.False);

            DevWalker.FocusOverrideForTests = false;
            settleDeadline = Time.realtimeSinceStartup + 5f;
            while (Mathf.Abs(canopyRenderer.color.a - 1f) > 0.001f
                && Time.realtimeSinceStartup < settleDeadline)
            {
                yield return null;
            }

            Assert.That(canopyRenderer.color.a, Is.EqualTo(1f).Within(0.001f));
            yield return PressAndReleaseKey(_keyboard.f9Key);
            Assert.That(walker.IsActive, Is.False);
        }

        private void SetKeys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }

        private IEnumerator PressAndReleaseKey(UnityEngine.InputSystem.Controls.KeyControl key)
        {
            Press(key);
            yield return null;
            Release(key);
            yield return null;
        }

        private static WorldData CreateSingleRegionWorld(
            OccluderDef[] occluders,
            Capsule[] footprints,
            BarrierLoop[] barriers,
            MovementProbe[] probes)
        {
            var regions = new RegionData[WorldData.RegionCount];
            for (int i = 0; i < WorldData.RegionCount; i++)
            {
                bool derived = i == 0;
                regions[i] = new RegionData(
                    i,
                    derived,
                    $"ground_region_{i:D3}",
                    $"occluders_region_{i:D3}",
                    derived ? 512 : 0,
                    derived ? 512 : 0,
                    derived ? occluders : Array.Empty<OccluderDef>(),
                    derived ? footprints : Array.Empty<Capsule>(),
                    derived ? barriers : Array.Empty<BarrierLoop>(),
                    derived ? probes : Array.Empty<MovementProbe>());
            }

            return new WorldData(regions);
        }

        private void SetupOverrides(WorldData worldData, Color32 groundColor, Texture2D atlasTex)
        {
            Texture2D groundTex = CreateSolidTexture(192, 108, TextureFormat.RGB24, groundColor);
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

            ValleyBootstrap.DataOverride = worldData;
            ValleyBootstrap.ArtLoaderOverride = new ArtLoader(
                resourcePath => resourcePath.StartsWith("Art/Ground/", StringComparison.Ordinal)
                    ? groundSprite
                    : mistSprite,
                _ => atlasTex);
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

        private Texture2D CreateBlankAtlas(int width, int height)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color32[width * height];
            tex.SetPixels32(pixels);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Point;
            _allocatedAssets.Add(tex);
            return tex;
        }

        private static void FillAtlasRect(
            Texture2D atlas,
            int rectX,
            int rectY,
            int rectW,
            int rectH,
            Color32 color)
        {
            var block = new Color32[rectW * rectH];
            for (int i = 0; i < block.Length; i++)
            {
                block[i] = color;
            }

            atlas.SetPixels32(rectX, rectY, rectW, rectH, block);
        }

        private Color32 CapturePixelAtWorld(Camera mainCamera, ViewState camState, float worldXCu, float worldYCu)
        {
            byte[] png = DevCapture.CaptureToPngBytes(mainCamera);
            var captured = new Texture2D(2, 2, TextureFormat.RGB24, false);
            _allocatedAssets.Add(captured);
            Assert.That(ImageConversion.LoadImage(captured, png), Is.True);

            int px = Mathf.RoundToInt(960f + ((worldXCu - camState.CenterX) * camState.Zoom));
            int py = Mathf.RoundToInt(540f + ((worldYCu - camState.CenterY) * camState.Zoom));
            return captured.GetPixel(px, py);
        }

        private static SpriteRenderer FindChildRenderer(Transform root, string childName)
        {
            Transform child = root.Find(childName);
            return child != null ? child.GetComponent<SpriteRenderer>() : null;
        }

        private static void SampleFadeStep(
            SpriteRenderer canopyA,
            SpriteRenderer canopyB,
            SpriteRenderer canopyFar,
            SpriteRenderer baseA,
            SpriteRenderer baseB,
            SpriteRenderer baseFar,
            ref float prevA,
            ref float prevB,
            float maxRate,
            float clampedDt)
        {
            float alphaA = canopyA.color.a;
            float alphaB = canopyB.color.a;
            float maxDelta = (maxRate * clampedDt) + 0.0001f;
            Assert.That(Mathf.Abs(alphaA - prevA), Is.LessThanOrEqualTo(maxDelta));
            Assert.That(Mathf.Abs(alphaB - prevB), Is.LessThanOrEqualTo(maxDelta));
            Assert.That(canopyFar.color.a, Is.EqualTo(1f));
            Assert.That(baseA.color.a, Is.EqualTo(1f));
            Assert.That(baseB.color.a, Is.EqualTo(1f));
            Assert.That(baseFar.color.a, Is.EqualTo(1f));
            prevA = alphaA;
            prevB = alphaB;
        }

        private static void AssertColorApprox(
            Color32 actual,
            byte expectedR,
            byte expectedG,
            byte expectedB,
            int tolerance,
            string label)
        {
            Assert.That(Mathf.Abs(actual.r - expectedR), Is.LessThanOrEqualTo(tolerance), $"{label}: got {actual}");
            Assert.That(Mathf.Abs(actual.g - expectedG), Is.LessThanOrEqualTo(tolerance), $"{label}: got {actual}");
            Assert.That(Mathf.Abs(actual.b - expectedB), Is.LessThanOrEqualTo(tolerance), $"{label}: got {actual}");
        }

        private static void AssertContainsColor(Color32[] colors, Color32 target)
        {
            for (int i = 0; i < colors.Length; i++)
            {
                Color32 c = colors[i];
                if (c.r == target.r && c.g == target.g && c.b == target.b && c.a == target.a)
                {
                    return;
                }
            }

            Assert.Fail($"Expected color {target} not found in overlay mesh vertex colors.");
        }
    }
}
