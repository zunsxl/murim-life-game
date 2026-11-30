using Murim.Core.Camera;
using UnityEngine;

namespace Murim.View
{
    /// <summary>
    /// Drives the locked orthographic Valley camera by polling input, stepping <see cref="CameraRules"/>,
    /// and applying position and orthographic size without per-frame allocations.
    /// </summary>
    public sealed class CameraRig : MonoBehaviour
    {
        private const float CameraDepthZ = -10f;

        private readonly CameraInputReader _inputReader = new CameraInputReader();

        private Camera _mainCamera;
        private LetterboxViewport _letterboxViewport;
        private CameraTunables _tunables = CameraTunables.Default;
        private ViewState _state = CameraTunables.Default.LaunchView;
        private bool _initialized;

        public ViewState State => _state;
        public CameraTunables Tunables => _tunables;
        public Camera MainCamera => _mainCamera;
        public LetterboxViewport LetterboxViewport => _letterboxViewport;
        public CameraInputReader InputReader => _inputReader;
        public bool SuppressPanAndReset { get; set; }

        /// <summary>
        /// Binds camera dependencies and applies the initial default framing and letterboxed viewport.
        /// </summary>
        public void Initialize(Camera mainCamera, LetterboxViewport letterboxViewport, CameraTunables tunables)
        {
            _mainCamera = mainCamera;
            _letterboxViewport = letterboxViewport;
            _tunables = tunables;
            _state = tunables.LaunchView;
            _initialized = true;

            if (_letterboxViewport != null)
            {
                _letterboxViewport.SyncViewport();
            }

            ApplyState();
        }

        /// <summary>
        /// Sets the camera state explicitly and updates the camera transform and orthographic size.
        /// </summary>
        public void SetState(ViewState state)
        {
            _state = state;
            ApplyState();
        }

        /// <summary>
        /// Advances <see cref="State"/> by one step and applies the resulting transform and orthographic size.
        /// </summary>
        public void StepAndApply(in CameraInput input)
        {
            CameraInput effective = input;
            if (SuppressPanAndReset)
            {
                effective.PanLeft = false;
                effective.PanRight = false;
                effective.PanUp = false;
                effective.PanDown = false;
                effective.DragHeld = false;
                effective.DragDeltaU = 0f;
                effective.DragDeltaV = 0f;
                effective.ResetPressed = false;
            }

            _state = CameraRules.Step(in _state, in effective, in _tunables);
            ApplyState();
        }

        private void Update()
        {
            if (!_initialized || _mainCamera == null || _letterboxViewport == null)
            {
                return;
            }

            _letterboxViewport.SyncViewport();
            _inputReader.Read(
                Application.isFocused,
                _letterboxViewport.ViewportPx,
                Time.unscaledDeltaTime,
                out CameraInput input);
            StepAndApply(in input);
        }

        private void ApplyState()
        {
            if (_mainCamera == null)
            {
                return;
            }

            float worldX = _state.CenterX / ReferenceCanvas.PixelsPerWorldUnit;
            float worldY = _state.CenterY / ReferenceCanvas.PixelsPerWorldUnit;
            _mainCamera.transform.position = new Vector3(worldX, worldY, CameraDepthZ);
            _mainCamera.orthographicSize = ReferenceCanvas.HalfHeight / ReferenceCanvas.PixelsPerWorldUnit / _state.Zoom;
        }
    }
}
