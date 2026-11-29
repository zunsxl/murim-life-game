using System;
using System.IO;
using System.Text.RegularExpressions;
using Murim.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;

namespace Murim.Tests.Editor.Build
{
    [Category("Build")]
    public sealed class BaselineBuildTests
    {
        [Test]
        public void T_BLD_01_BuildWindowsReleaseRequiresAllWorldTilesAndUsesReleaseOptions()
        {
            // T-BLD-01
            BuildPlayerOptions buildOptions = BuildScript.CreateWindowsReleaseBuildOptions();
            Assert.That(buildOptions.scenes, Is.EqualTo(new[] { BuildScript.ValleyScenePath }));
            Assert.That(buildOptions.target, Is.EqualTo(BuildTarget.StandaloneWindows64));
            Assert.That(buildOptions.locationPathName, Is.EqualTo(BuildScript.OutputExecutablePath));
            Assert.That(buildOptions.options, Is.EqualTo(BuildOptions.None));
            Assert.That(BuildScript.RequiredWorldTileFiles.Length, Is.EqualTo(17));

            bool exeExistedBefore = File.Exists(BuildScript.OutputExecutablePath);
            DateTime exeWriteTimeBefore = exeExistedBefore
                ? File.GetLastWriteTimeUtc(BuildScript.OutputExecutablePath)
                : DateTime.MinValue;

            string tileFileName = BuildScript.RequiredWorldTileFiles[0];
            string sourcePng = Path.Combine(BuildScript.WorldArtDirectory, tileFileName);
            string sourceMeta = sourcePng + ".meta";
            bool movedPng = false;
            bool movedMeta = false;
            string tempDir = Path.Combine(Path.GetTempPath(), "murim-bld-01-" + Guid.NewGuid().ToString("N"));
            string tempPng = Path.Combine(tempDir, tileFileName);
            string tempMeta = tempPng + ".meta";

            try
            {
                if (BuildScript.FindMissingWorldTiles().Count == 0 && File.Exists(sourcePng))
                {
                    Directory.CreateDirectory(tempDir);
                    File.Move(sourcePng, tempPng);
                    movedPng = true;
                    if (File.Exists(sourceMeta))
                    {
                        File.Move(sourceMeta, tempMeta);
                        movedMeta = true;
                    }
                }

                LogAssert.Expect(LogType.Error, new Regex("Build aborted; missing required World art tiles:"));
                Assert.Throws<InvalidOperationException>(BuildScript.BuildWindowsRelease);

                if (exeExistedBefore)
                {
                    Assert.That(
                        File.GetLastWriteTimeUtc(BuildScript.OutputExecutablePath),
                        Is.EqualTo(exeWriteTimeBefore));
                }
                else
                {
                    Assert.That(File.Exists(BuildScript.OutputExecutablePath), Is.False);
                }
            }
            finally
            {
                if (movedMeta && File.Exists(tempMeta) && !File.Exists(sourceMeta))
                {
                    File.Move(tempMeta, sourceMeta);
                }

                if (movedPng && File.Exists(tempPng) && !File.Exists(sourcePng))
                {
                    File.Move(tempPng, sourcePng);
                }

                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        [Test]
        public void T_BLD_03_PlayerQualityInputAudioAndUrp2DSettingsMatchSpec()
        {
            // T-BLD-03
            Assert.That(PlayerSettings.productName, Is.EqualTo("Murim Life Game"));
            Assert.That(PlayerSettings.companyName, Is.EqualTo("Murim Life Game"));
            Assert.That(PlayerSettings.bundleVersion, Is.EqualTo("0.2.0"));
            Assert.That(PlayerSettings.colorSpace, Is.EqualTo(ColorSpace.Gamma));

            Assert.That(PlayerSettings.fullScreenMode, Is.EqualTo(FullScreenMode.Windowed));
            Assert.That(PlayerSettings.defaultScreenWidth, Is.EqualTo(1920));
            Assert.That(PlayerSettings.defaultScreenHeight, Is.EqualTo(1080));
            Assert.That(PlayerSettings.resizableWindow, Is.True);
            Assert.That(PlayerSettings.allowFullscreenSwitch, Is.False);
            Assert.That(PlayerSettings.runInBackground, Is.False);
            Assert.That(PlayerSettings.SplashScreen.show, Is.False);

            Assert.That(
                PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone),
                Is.EqualTo(ScriptingImplementation.Mono2x));
            Assert.That(
                PlayerSettings.GetApiCompatibilityLevel(NamedBuildTarget.Standalone),
                Is.EqualTo(ApiCompatibilityLevel.NET_Standard));

            Assert.That(PlayerSettings.GetStackTraceLogType(LogType.Log), Is.EqualTo(StackTraceLogType.None));
            Assert.That(PlayerSettings.GetStackTraceLogType(LogType.Warning), Is.EqualTo(StackTraceLogType.None));
            Assert.That(PlayerSettings.GetStackTraceLogType(LogType.Error), Is.EqualTo(StackTraceLogType.ScriptOnly));
            Assert.That(PlayerSettings.GetStackTraceLogType(LogType.Assert), Is.EqualTo(StackTraceLogType.ScriptOnly));
            Assert.That(PlayerSettings.GetStackTraceLogType(LogType.Exception), Is.EqualTo(StackTraceLogType.ScriptOnly));

            Assert.That(QualitySettings.vSyncCount, Is.EqualTo(1));
            Assert.That(Application.targetFrameRate, Is.EqualTo(-1));

            // Disable Unity Audio
            UnityEngine.Object[] audioAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/AudioManager.asset");
            Assert.That(audioAssets, Is.Not.Null.And.Length.GreaterThan(0));
            using (var audioSo = new SerializedObject(audioAssets[0]))
            {
                SerializedProperty disableAudioProp = audioSo.FindProperty("m_DisableAudio");
                Assert.That(disableAudioProp, Is.Not.Null);
                Assert.That(disableAudioProp.boolValue, Is.True);
            }

            // Active Input Handling: Input System Package (New) == 1
            UnityEngine.Object[] psAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            Assert.That(psAssets, Is.Not.Null.And.Length.GreaterThan(0));
            using (var psSo = new SerializedObject(psAssets[0]))
            {
                SerializedProperty activeInputProp = psSo.FindProperty("activeInputHandler");
                Assert.That(activeInputProp, Is.Not.Null);
                Assert.That(activeInputProp.intValue, Is.EqualTo(1));
            }

            // Input System ScrollDeltaBehavior wired in ProjectSettings
            Assert.That(InputSystem.settings, Is.Not.Null);
            Assert.That(
                InputSystem.settings.scrollDeltaBehavior,
                Is.EqualTo(InputSettings.ScrollDeltaBehavior.UniformAcrossAllPlatforms));
            Assert.That(
                EditorBuildSettings.TryGetConfigObject("com.unity.input.settings", out InputSettings configuredInput),
                Is.True);
            Assert.That(configuredInput, Is.EqualTo(InputSystem.settings));

            // URP 2D Renderer with HDR, MSAA, and post-processing off
            var urpAsset = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            Assert.That(urpAsset, Is.Not.Null);
            Assert.That(QualitySettings.renderPipeline, Is.EqualTo(urpAsset));
            Assert.That(urpAsset.supportsHDR, Is.False);
            Assert.That(urpAsset.msaaSampleCount, Is.EqualTo(1));
            Assert.That(urpAsset.rendererDataList.Length, Is.GreaterThan(0));

            var renderer2D = urpAsset.rendererDataList[0] as Renderer2DData;
            Assert.That(renderer2D, Is.Not.Null);
            using (var rendererSo = new SerializedObject(renderer2D))
            {
                SerializedProperty postProcProp = rendererSo.FindProperty("m_PostProcessData");
                Assert.That(postProcProp, Is.Not.Null);
                Assert.That(postProcProp.objectReferenceValue, Is.Null);
            }

            // Unlit sprite material
            Material unlitMat = Resources.Load<Material>("Materials/ValleySpriteUnlit");
            Assert.That(unlitMat, Is.Not.Null);
            Assert.That(unlitMat.shader, Is.Not.Null);
            Assert.That(unlitMat.shader.name, Is.EqualTo("Universal Render Pipeline/2D/Sprite-Unlit-Default"));

            // Build scene list
            Assert.That(EditorBuildSettings.scenes.Length, Is.EqualTo(1));
            Assert.That(EditorBuildSettings.scenes[0].path, Is.EqualTo(BuildScript.ValleyScenePath));
            Assert.That(EditorBuildSettings.scenes[0].enabled, Is.True);
        }
    }
}
