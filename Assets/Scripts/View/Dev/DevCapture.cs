#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Globalization;
using System.IO;
using Murim.Core.Camera;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Murim.View.Dev
{
    /// <summary>
    /// Developer-only off-screen 1920x1080 PNG capture routine and F12 hotkey handler.
    /// Compiled out of release builds.
    /// </summary>
    public sealed class DevCapture : MonoBehaviour
    {
        private const int CaptureWidth = 1920;
        private const int CaptureHeight = 1080;
        private const int MaxCaptureIndex = 9999;

        private Camera _mainCamera;
        private CameraRig _cameraRig;

        /// <summary>
        /// Binds the main camera and rig used for F12 hotkey captures.
        /// </summary>
        public void Initialize(Camera mainCamera, CameraRig cameraRig)
        {
            _mainCamera = mainCamera;
            _cameraRig = cameraRig;
        }

        /// <summary>
        /// Renders <paramref name="mainCamera"/> at full 1920x1080 without letterbox bars and encodes as PNG bytes.
        /// Restores the camera's <c>rect</c> and <c>targetTexture</c> in a <c>finally</c> block.
        /// </summary>
        public static byte[] CaptureToPngBytes(Camera mainCamera)
        {
            if (mainCamera == null)
            {
                throw new ArgumentNullException(nameof(mainCamera));
            }

            Rect previousRect = mainCamera.rect;
            RenderTexture previousTarget = mainCamera.targetTexture;
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture rt = null;
            Texture2D tex = null;

            try
            {
                rt = new RenderTexture(CaptureWidth, CaptureHeight, 24, RenderTextureFormat.ARGB32);
                mainCamera.rect = new Rect(0f, 0f, 1f, 1f);
                mainCamera.targetTexture = rt;
                mainCamera.Render();

                RenderTexture.active = rt;
                tex = new Texture2D(CaptureWidth, CaptureHeight, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0f, 0f, CaptureWidth, CaptureHeight), 0, 0);
                tex.Apply(false, false);

                return tex.EncodeToPNG();
            }
            finally
            {
                RenderTexture.active = previousActive;
                mainCamera.targetTexture = previousTarget;
                mainCamera.rect = previousRect;

                if (tex != null)
                {
                    DestroyImmediate(tex);
                }

                if (rt != null)
                {
                    rt.Release();
                    DestroyImmediate(rt);
                }
            }
        }

        /// <summary>
        /// Renders <paramref name="mainCamera"/> at 1920x1080 and writes the PNG to <paramref name="path"/>.
        /// </summary>
        public static void CaptureToFile(Camera mainCamera, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Capture path must not be empty.", nameof(path));
            }

            byte[] pngBytes = CaptureToPngBytes(mainCamera);
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllBytes(path, pngBytes);
        }

        private void Update()
        {
            if (_mainCamera == null)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f12Key.wasPressedThisFrame)
            {
                SaveNextCapture();
            }
        }

        private void SaveNextCapture()
        {
            string capturesDir = Path.Combine(Application.persistentDataPath, "captures");
            Directory.CreateDirectory(capturesDir);

            for (int index = 1; index <= MaxCaptureIndex; index++)
            {
                string fileName = string.Format(CultureInfo.InvariantCulture, "capture-{0:D4}.png", index);
                string filePath = Path.Combine(capturesDir, fileName);
                if (File.Exists(filePath))
                {
                    continue;
                }

                CaptureToFile(_mainCamera, filePath);

                ViewState state = _cameraRig != null ? _cameraRig.State : CameraTunables.Default.LaunchView;
                Debug.Log(
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "capture saved: {0} zoom={1} center=({2}, {3})",
                        fileName,
                        state.Zoom,
                        state.CenterX,
                        state.CenterY));
                return;
            }

            Debug.LogWarning("capture skipped: capture-0001.png to capture-9999.png all exist");
        }
    }
}
#endif
