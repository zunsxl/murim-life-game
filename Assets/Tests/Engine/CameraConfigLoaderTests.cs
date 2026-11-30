using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Murim.Core.Camera;
using Murim.Core.World;
using Murim.View;
using NUnit.Framework;
using UnityEngine;

namespace Murim.Tests.Engine
{
    [Category("ConfigLoading")]
    public sealed class CameraConfigLoaderTests
    {
        [Test]
        public void T_ENG_07_ConfigLoading_ValidatesV3V2V1AndFallsBackWithoutPathLeak()
        {
            // T-ENG-07 (F-07, RC-8)
            string shippedDir = Path.Combine(Application.streamingAssetsPath, "Data");
            AssertLoadSuccess(() => CameraConfigLoader.Load(shippedDir), CameraTunables.Default);

            string tempDir = Path.Combine(Path.GetTempPath(), "murim-cfg-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                string configPath = Path.Combine(tempDir, "camera.json");

                // Shipped v3 file copy.
                File.Copy(Path.Combine(shippedDir, "camera.json"), configPath, true);
                AssertLoadSuccess(() => CameraConfigLoader.Load(tempDir), CameraTunables.Default);

                // Non-default schemaVersion 3 file (zoomDefault: 2.0).
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":3,\"zoomMax\":3.0,\"zoomDefault\":2.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                var v3CustomFields = new CameraTunablesFields
                {
                    SchemaVersion = 3,
                    ZoomMax = 3.0f,
                    ZoomDefault = 2.0f,
                    WheelZoomStep = 1.1f,
                    KeyZoomRatePerSec = 1.0f,
                    KeyPanViewHeightsPerSec = 0.8f,
                    PerimeterMistMarginCu = 120.0f,
                };
                Assert.That(CameraTunables.TryCreate(in v3CustomFields, out CameraTunables expectedV3Custom, out _), Is.True);
                CameraTunables loadedV3Custom = AssertLoadSuccess(() => CameraConfigLoader.Load(tempDir), expectedV3Custom);
                Assert.That(loadedV3Custom.ZoomDefault, Is.EqualTo(2.0f));

                // Valid v2 file (without zoomDefault; resolves ZoomDefault to 1.5).
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":2,\"zoomMax\":2.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":80.0}",
                    Encoding.UTF8);
                var v2CustomFields = new CameraTunablesFields
                {
                    SchemaVersion = 2,
                    ZoomMax = 2.0f,
                    ZoomDefault = float.NaN,
                    WheelZoomStep = 1.1f,
                    KeyZoomRatePerSec = 1.0f,
                    KeyPanViewHeightsPerSec = 0.8f,
                    PerimeterMistMarginCu = 80.0f,
                };
                Assert.That(CameraTunables.TryCreate(in v2CustomFields, out CameraTunables expectedV2Custom, out _), Is.True);
                CameraTunables loadedV2 = AssertLoadSuccess(() => CameraConfigLoader.Load(tempDir), expectedV2Custom);
                Assert.That(loadedV2.ZoomDefault, Is.EqualTo(1.5f));
                Assert.That(loadedV2.PerimeterMistMarginCu, Is.EqualTo(80.0f));

                // Valid v2 file with zoomMax: 1.2 (resolves ZoomDefault to min(1.5, 1.2) = 1.2).
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":2,\"zoomMax\":1.2,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                var v2TightFields = new CameraTunablesFields
                {
                    SchemaVersion = 2,
                    ZoomMax = 1.2f,
                    ZoomDefault = float.NaN,
                    WheelZoomStep = 1.1f,
                    KeyZoomRatePerSec = 1.0f,
                    KeyPanViewHeightsPerSec = 0.8f,
                    PerimeterMistMarginCu = 120.0f,
                };
                Assert.That(CameraTunables.TryCreate(in v2TightFields, out CameraTunables expectedV2Tight, out _), Is.True);
                CameraTunables loadedV2Tight = AssertLoadSuccess(() => CameraConfigLoader.Load(tempDir), expectedV2Tight);
                Assert.That(loadedV2Tight.ZoomDefault, Is.EqualTo(1.2f));

                // Valid v0.1.0 schemaVersion 1 file (zoomMax: 3.0, without zoomDefault or perimeterMistMarginCu).
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":1,\"zoomMax\":3.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8}",
                    Encoding.UTF8);
                var v1Fields = new CameraTunablesFields
                {
                    SchemaVersion = 1,
                    ZoomMax = 3.0f,
                    ZoomDefault = float.NaN,
                    WheelZoomStep = 1.1f,
                    KeyZoomRatePerSec = 1.0f,
                    KeyPanViewHeightsPerSec = 0.8f,
                    PerimeterMistMarginCu = float.NaN,
                };
                Assert.That(CameraTunables.TryCreate(in v1Fields, out CameraTunables expectedV1Compat, out _), Is.True);
                CameraTunables loadedV1 = AssertLoadSuccess(() => CameraConfigLoader.Load(tempDir), expectedV1Compat);
                Assert.That(loadedV1.ZoomMax, Is.EqualTo(3.0f));
                Assert.That(loadedV1.ZoomDefault, Is.EqualTo(1.5f));
                Assert.That(loadedV1.PerimeterMistMarginCu, Is.EqualTo(120.0f));

                // Missing file.
                File.Delete(configPath);
                AssertCameraFallback(tempDir, "missing");

                // Empty file.
                File.WriteAllText(configPath, string.Empty, Encoding.UTF8);
                AssertCameraFallback(tempDir, "malformed");

                // Empty JSON object {}.
                File.WriteAllText(configPath, "{}", Encoding.UTF8);
                AssertCameraFallback(tempDir, "unsupported schemaVersion");

                // Malformed JSON {.
                File.WriteAllText(configPath, "{", Encoding.UTF8);
                AssertCameraFallback(tempDir, "malformed");

                // 65537-byte file.
                File.WriteAllBytes(configPath, new byte[65537]);
                AssertCameraFallback(tempDir, "too large");

                // Unsupported schemaVersion 4.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":4,\"zoomMax\":3.0,\"zoomDefault\":1.5,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                AssertCameraFallback(tempDir, "unsupported schemaVersion");

                // v3 zoomDefault 5.0 (out of range).
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":3,\"zoomMax\":3.0,\"zoomDefault\":5.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                AssertCameraFallback(tempDir, "invalid zoomDefault");

                // v3 zoomDefault 0.5 (below 1.0).
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":3,\"zoomMax\":3.0,\"zoomDefault\":0.5,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                AssertCameraFallback(tempDir, "invalid zoomDefault");

                // v3 missing zoomDefault.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":3,\"zoomMax\":3.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                AssertCameraFallback(tempDir, "invalid zoomDefault");

                // zoomMax 9.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":3,\"zoomMax\":9.0,\"zoomDefault\":1.5,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                AssertCameraFallback(tempDir, "invalid zoomMax");

                // Missing wheelZoomStep.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":3,\"zoomMax\":3.0,\"zoomDefault\":1.5,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                AssertCameraFallback(tempDir, "invalid wheelZoomStep");

                // Out-of-range perimeterMistMarginCu: 200.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":3,\"zoomMax\":3.0,\"zoomDefault\":1.5,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":200.0}",
                    Encoding.UTF8);
                AssertCameraFallback(tempDir, "invalid perimeterMistMarginCu");

                // schemaVersion 3 missing perimeterMistMarginCu.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":3,\"zoomMax\":3.0,\"zoomDefault\":1.5,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8}",
                    Encoding.UTF8);
                AssertCameraFallback(tempDir, "invalid perimeterMistMarginCu");

                // schemaVersion 2 missing perimeterMistMarginCu.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":2,\"zoomMax\":2.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8}",
                    Encoding.UTF8);
                AssertCameraFallback(tempDir, "invalid perimeterMistMarginCu");
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        [Test]
        public void T_ENG_07_OcclusionConfigLoading_ValidatesV1AndFallsBackWithoutPathLeak()
        {
            // T-ENG-07 (F-02, §3.8)
            string shippedDir = Path.Combine(Application.streamingAssetsPath, "Data");
            AssertLoadSuccess(() => OcclusionConfigLoader.Load(shippedDir), OcclusionTunables.Default);

            // Reject unsafe file names in JsonConfigFile.TryReadText.
            Assert.That(JsonConfigFile.TryReadText(shippedDir, string.Empty, out _, out _), Is.False);
            Assert.That(JsonConfigFile.TryReadText(shippedDir, "../occlusion.json", out _, out _), Is.False);
            Assert.That(JsonConfigFile.TryReadText(shippedDir, "sub/occlusion.json", out _, out _), Is.False);
            Assert.That(JsonConfigFile.TryReadText(shippedDir, "sub\\occlusion.json", out _, out _), Is.False);

            string tempDir = Path.Combine(Path.GetTempPath(), "murim-occ-cfg-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                string configPath = Path.Combine(tempDir, "occlusion.json");

                // Shipped v1 file copy.
                File.Copy(Path.Combine(shippedDir, "occlusion.json"), configPath, true);
                AssertLoadSuccess(() => OcclusionConfigLoader.Load(tempDir), OcclusionTunables.Default);

                // Valid custom v1 file.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":1,\"canopyFadedAlpha\":0.5,\"canopyFadeSeconds\":0.4}",
                    Encoding.UTF8);
                Assert.That(
                    OcclusionTunables.TryCreate(1, 0.5f, 0.4f, out OcclusionTunables expectedCustom, out _),
                    Is.True);
                AssertLoadSuccess(() => OcclusionConfigLoader.Load(tempDir), expectedCustom);

                // Missing file.
                File.Delete(configPath);
                AssertOcclusionFallback(tempDir, "missing");

                // Empty file.
                File.WriteAllText(configPath, string.Empty, Encoding.UTF8);
                AssertOcclusionFallback(tempDir, "malformed");

                // Malformed JSON {.
                File.WriteAllText(configPath, "{", Encoding.UTF8);
                AssertOcclusionFallback(tempDir, "malformed");

                // Empty JSON object {}.
                File.WriteAllText(configPath, "{}", Encoding.UTF8);
                AssertOcclusionFallback(tempDir, "unsupported schemaVersion");

                // 65537-byte file.
                File.WriteAllBytes(configPath, new byte[65537]);
                AssertOcclusionFallback(tempDir, "too large");

                // Unsupported schemaVersion 2.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":2,\"canopyFadedAlpha\":0.35,\"canopyFadeSeconds\":0.20}",
                    Encoding.UTF8);
                AssertOcclusionFallback(tempDir, "unsupported schemaVersion");

                // Out-of-range canopyFadedAlpha 2.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":1,\"canopyFadedAlpha\":2.0,\"canopyFadeSeconds\":0.20}",
                    Encoding.UTF8);
                AssertOcclusionFallback(tempDir, "invalid canopyFadedAlpha");

                // Missing canopyFadeSeconds.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":1,\"canopyFadedAlpha\":0.35}",
                    Encoding.UTF8);
                AssertOcclusionFallback(tempDir, "invalid canopyFadeSeconds");
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        private static T AssertLoadSuccess<T>(Func<T> loadFunc, T expected)
        {
            var warnings = new List<string>();
            Application.LogCallback handler = (condition, _, type) =>
            {
                if (type == LogType.Warning || type == LogType.Error)
                {
                    warnings.Add(condition);
                }
            };

            Application.logMessageReceived += handler;
            try
            {
                T loaded = loadFunc();
                Assert.That(loaded, Is.EqualTo(expected));
                Assert.That(warnings.Count, Is.EqualTo(0));
                return loaded;
            }
            finally
            {
                Application.logMessageReceived -= handler;
            }
        }

        private static void AssertCameraFallback(string dataDirectory, string expectedReason)
        {
            AssertFallbackWithReason(
                () => CameraConfigLoader.Load(dataDirectory),
                CameraTunables.Default,
                "camera.json",
                expectedReason);
        }

        private static void AssertOcclusionFallback(string dataDirectory, string expectedReason)
        {
            AssertFallbackWithReason(
                () => OcclusionConfigLoader.Load(dataDirectory),
                OcclusionTunables.Default,
                "occlusion.json",
                expectedReason);
        }

        private static void AssertFallbackWithReason<T>(
            Func<T> loadFunc,
            T expectedDefault,
            string fileName,
            string expectedReason)
        {
            var warnings = new List<string>();
            Application.LogCallback handler = (condition, _, type) =>
            {
                if (type == LogType.Warning)
                {
                    warnings.Add(condition);
                }
            };

            Application.logMessageReceived += handler;
            try
            {
                T loaded = loadFunc();
                Assert.That(loaded, Is.EqualTo(expectedDefault));
                Assert.That(warnings.Count, Is.EqualTo(1));
                Assert.That(warnings[0], Is.EqualTo($"{fileName}: {expectedReason}; using built-in defaults"));
                Assert.That(warnings[0], Does.Not.Contain("/"));
                Assert.That(warnings[0], Does.Not.Contain("\\"));
                Assert.That(warnings[0], Does.Not.Contain(":\\"));
            }
            finally
            {
                Application.logMessageReceived -= handler;
            }
        }
    }
}
