using Murim.Core.Display;
using UnityEngine;

namespace Murim.View
{
    /// <summary>
    /// Keeps the main camera's pixel viewport letterboxed or pillarboxed to 16:9 when screen size changes.
    /// </summary>
    public sealed class LetterboxViewport : MonoBehaviour
    {
        private Camera _camera;
        private int _lastScreenWidth = -1;
        private int _lastScreenHeight = -1;
        private RectInt _viewportPx;

        public RectInt ViewportPx => _viewportPx;

        /// <summary>
        /// Binds the target camera and resets cached screen dimensions.
        /// </summary>
        public void Initialize(Camera targetCamera)
        {
            _camera = targetCamera;
            _lastScreenWidth = -1;
            _lastScreenHeight = -1;
        }

        /// <summary>
        /// Synchronizes the camera viewport with the current <see cref="Screen.width"/> and <see cref="Screen.height"/>.
        /// </summary>
        public void SyncViewport()
        {
            SyncViewport(Screen.width, Screen.height);
        }

        /// <summary>
        /// Synchronizes the camera viewport for explicit <paramref name="screenWidth"/> and <paramref name="screenHeight"/>.
        /// </summary>
        public void SyncViewport(int screenWidth, int screenHeight)
        {
            if (screenWidth == _lastScreenWidth && screenHeight == _lastScreenHeight)
            {
                return;
            }

            _lastScreenWidth = screenWidth;
            _lastScreenHeight = screenHeight;

            (int x, int y, int w, int h) = LetterboxRules.Fit(screenWidth, screenHeight);
            _viewportPx = new RectInt(x, y, w, h);

            if (w <= 0 || h <= 0)
            {
                return;
            }

            if (_camera != null)
            {
                _camera.pixelRect = new Rect(x, y, w, h);
            }
        }

        private void Awake()
        {
            if (_camera == null)
            {
                _camera = GetComponent<Camera>();
            }
        }
    }
}
