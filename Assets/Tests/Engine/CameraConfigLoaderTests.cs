using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Murim.Core.Camera;
using Murim.View;
using NUnit.Framework;
using UnityEngine;

namespace Murim.Tests.Engine
{
    [Category("ConfigLoading")]
    public sealed class CameraConfigLoaderTests
    {
        [Test]
        public void T_ENG_07_ConfigLoading_ValidatesV2V1AndFallsBackWithoutPathLeak()
        {
            // T-ENG-07
            string shippedDir = Path.Combine(Application.streamingAssetsPath, "Data");
            AssertLoadSuccess(shippedDir, CameraTunables.Default);

            string tempDir = Path.Combine(Path.GetTempPath(), "murim-cfg-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                string configPath = Path.Combine(tempDir, "camera.json");

                // Shipped v2 file copy.
                File.Copy(Path.Combine(shippedDir, "camera.json"), configPath, true);
                AssertLoadSuccess(tempDir, CameraTunables.Default);

                // Non-default schemaVersion 2 file (perimeterMistMarginCu: 80.0).
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":2,\"zoomMax\":2.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":80.0}",
                    Encoding.UTF8);
                Assert.That(
                    CameraTunables.TryCreate(2, 2.0f, 1.1f, 1.0f, 0.8f, 80.0f, out CameraTunables expectedV2Custom, out _),
                    Is.True);
                AssertLoadSuccess(tempDir, expectedV2Custom);

                // Valid non-default v0.1.0 schemaVersion 1 file (zoomMax: 3.0, without perimeterMistMarginCu).
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":1,\"zoomMax\":3.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8}",
                    Encoding.UTF8);
                Assert.That(
                    CameraTunables.TryCreate(1, 3.0f, 1.1f, 1.0f, 0.8f, float.NaN, out CameraTunables expectedV1Compat, out _),
                    Is.True);
                CameraTunables loadedV1 = AssertLoadSuccess(tempDir, expectedV1Compat);
                Assert.That(loadedV1.ZoomMax, Is.EqualTo(3.0f));
                Assert.That(loadedV1.PerimeterMistMarginCu, Is.EqualTo(120.0f));

                // Missing file.
                File.Delete(configPath);
                AssertFallbackWithReason(tempDir, "missing");

                // Empty file.
                File.WriteAllText(configPath, string.Empty, Encoding.UTF8);
                AssertFallbackWithReason(tempDir, "malformed");

                // Empty JSON object {}.
                File.WriteAllText(configPath, "{}", Encoding.UTF8);
                AssertFallbackWithReason(tempDir, "unsupported schemaVersion");

                // Malformed JSON {.
                File.WriteAllText(configPath, "{", Encoding.UTF8);
                AssertFallbackWithReason(tempDir, "malformed");

                // 65537-byte file.
                File.WriteAllBytes(configPath, new byte[65537]);
                AssertFallbackWithReason(tempDir, "too large");

                // schemaVersion 3.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":3,\"zoomMax\":2.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                AssertFallbackWithReason(tempDir, "unsupported schemaVersion");

                // zoomMax 9.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":2,\"zoomMax\":9.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                AssertFallbackWithReason(tempDir, "invalid zoomMax");

                // Missing wheelZoomStep.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":2,\"zoomMax\":2.0,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":120.0}",
                    Encoding.UTF8);
                AssertFallbackWithReason(tempDir, "invalid wheelZoomStep");

                // Out-of-range perimeterMistMarginCu: 200.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":2,\"zoomMax\":2.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8,\"perimeterMistMarginCu\":200.0}",
                    Encoding.UTF8);
                AssertFallbackWithReason(tempDir, "invalid perimeterMistMarginCu");

                // schemaVersion 2 missing perimeterMistMarginCu.
                File.WriteAllText(
                    configPath,
                    "{\"schemaVersion\":2,\"zoomMax\":2.0,\"wheelZoomStep\":1.1,\"keyZoomRatePerSec\":1.0,\"keyPanViewHeightsPerSec\":0.8}",
                    Encoding.UTF8);
                AssertFallbackWithReason(tempDir, "invalid perimeterMistMarginCu");
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        private static CameraTunables AssertLoadSuccess(string dataDirectory, CameraTunables expected)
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
                CameraTunables tunables = CameraConfigLoader.Load(dataDirectory);
                Assert.That(tunables, Is.EqualTo(expected));
                Assert.That(warnings.Count, Is.EqualTo(0));
                return tunables;
            }
            finally
            {
                Application.logMessageReceived -= handler;
            }
        }

        private static void AssertFallbackWithReason(string dataDirectory, string expectedReason)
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
                CameraTunables tunables = CameraConfigLoader.Load(dataDirectory);
                Assert.That(tunables, Is.EqualTo(CameraTunables.Default));
                Assert.That(warnings.Count, Is.EqualTo(1));
                Assert.That(warnings[0], Is.EqualTo($"camera.json: {expectedReason}; using built-in defaults"));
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
