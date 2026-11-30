#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Globalization;
using Murim.Core.Camera;
using Murim.Core.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Murim.View.Dev
{
    /// <summary>
    /// Non-shipping adult-scale verification walker toggled via F9 for live collision, depth sorting,
    /// and local canopy-fade verification. Compiled out of release builds.
    /// </summary>
    public sealed class DevWalker : MonoBehaviour
    {
        private const int DefaultLayerIndex = 0;
        private const int ShadowSortingOrder = 7997;
        private const float WalkSpeedCuPerSec = 80f;
        private const float SprintSpeedCuPerSec = 320f;
        private const float DiagonalMoveScale = 0.70710678f;
        private const float MaxDeltaSeconds = 0.1f;
        private const float ShadowOffsetXCu = 4f;
        private const float ShadowOffsetYCu = -2f;
        private const string UnlitMaterialResourcePath = "Materials/ValleySpriteUnlit";

        private const int FigureTexWidthPx = 32;
        private const int FigureTexHeightPx = 80;
        private const float FigureSpritePpu = 200f;

        private const int ShadowTexWidthPx = 48;
        private const int ShadowTexHeightPx = 24;
        private const float ShadowSpritePpu = 200f;
        private const byte MaxShadowAlpha = 110; // 110 / 255 ~= 0.431 <= 0.45

        private CollisionWorld _collisionWorld;
        private DepthOrder _depthOrder;
        private CanopyFader _canopyFader;
        private CameraRig _cameraRig;
        private bool _initialized;

        private bool _active;
        private bool _clearingCanopies;
        private float _x;
        private float _y;

        private GameObject _figureObject;
        private SpriteRenderer _figureRenderer;
        private Texture2D _figureTexture;
        private Sprite _figureSprite;

        private GameObject _shadowObject;
        private SpriteRenderer _shadowRenderer;
        private Texture2D _shadowTexture;
        private Sprite _shadowSprite;

        public static bool? FocusOverrideForTests { get; set; }

        public bool IsActive => _active;
        public float X => _x;
        public float Y => _y;
        public SpriteRenderer FigureRenderer => _figureRenderer;
        public SpriteRenderer ShadowRenderer => _shadowRenderer;

        /// <summary>
        /// Binds runtime collision, depth-sorting, canopy-fade, and camera dependencies.
        /// </summary>
        public void Initialize(
            CollisionWorld collisionWorld,
            DepthOrder depthOrder,
            CanopyFader canopyFader,
            CameraRig cameraRig)
        {
            _collisionWorld = collisionWorld;
            _depthOrder = depthOrder;
            _canopyFader = canopyFader;
            _cameraRig = cameraRig;
            _initialized = true;
        }

        /// <summary>
        /// Spawns or repositions the verification walker at world coordinates (<paramref name="x"/>, <paramref name="y"/>) cu.
        /// </summary>
        public void SpawnAt(float x, float y)
        {
            if (!_initialized || !IsFinite(x) || !IsFinite(y))
            {
                return;
            }

            _active = true;
            _clearingCanopies = false;
            _x = x;
            _y = y;

            EnsureVisualsCreated();
            UpdateVisualsTransformAndOrder();

            if (_cameraRig != null)
            {
                _cameraRig.SuppressPanAndReset = true;
                ClampCameraToWalker();
            }

            Debug.Log(string.Format(CultureInfo.InvariantCulture, "walker on at ({0}, {1})", _x, _y));
        }

        private void LateUpdate()
        {
            if (!_initialized)
            {
                return;
            }

            float dt = ClampDeltaSeconds(Time.unscaledDeltaTime);
            bool isFocused = FocusOverrideForTests ?? Application.isFocused;

            if (!isFocused)
            {
                if (_active)
                {
                    UpdateVisualsTransformAndOrder();
                    ClampCameraToWalker();
                    _canopyFader?.Tick(_x, _y, dt);
                }
                else if (_clearingCanopies)
                {
                    TickClearCanopies(dt);
                }

                return;
            }

            Keyboard keyboard = Keyboard.current;
            bool f9Pressed = keyboard != null && keyboard.f9Key.wasPressedThisFrame;
            bool resetPressed = keyboard != null && (keyboard.rKey.wasPressedThisFrame || keyboard.homeKey.wasPressedThisFrame);

            if (!_active)
            {
                if (f9Pressed)
                {
                    TrySpawnFromViewCenter();
                    return;
                }

                if (_clearingCanopies)
                {
                    TickClearCanopies(dt);
                }

                return;
            }

            if (resetPressed)
            {
                Despawn(resetCamera: true);
                TickClearCanopies(dt);
                return;
            }

            if (f9Pressed)
            {
                Despawn(resetCamera: false);
                TickClearCanopies(dt);
                return;
            }

            StepMovement(keyboard, dt);
            UpdateVisualsTransformAndOrder();
            ClampCameraToWalker();
            _canopyFader?.Tick(_x, _y, dt);
        }

        private void OnDestroy()
        {
            if (_active && _cameraRig != null)
            {
                _cameraRig.SuppressPanAndReset = false;
            }

            _active = false;
            _clearingCanopies = false;
            DestroyVisuals();
        }

        private void TrySpawnFromViewCenter()
        {
            ViewState viewState = _cameraRig != null ? _cameraRig.State : CameraTunables.Default.LaunchView;
            if (_collisionWorld == null || !_collisionWorld.FindFreePoint(
                viewState.CenterX,
                viewState.CenterY,
                WorldScale.FigureRadiusCu,
                out float fx,
                out float fy))
            {
                Debug.Log("walker spawn blocked");
                return;
            }

            SpawnAt(fx, fy);
        }

        private void Despawn(bool resetCamera)
        {
            _active = false;
            _clearingCanopies = true;
            DestroyVisuals();

            if (_cameraRig != null)
            {
                _cameraRig.SuppressPanAndReset = false;
                if (resetCamera)
                {
                    _cameraRig.SetState(_cameraRig.Tunables.LaunchView);
                }
            }

            Debug.Log("walker off");
        }

        private void StepMovement(Keyboard keyboard, float dt)
        {
            if (keyboard == null || _collisionWorld == null || dt <= 0f)
            {
                return;
            }

            bool up = keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed;
            bool down = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed;
            bool left = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
            bool right = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;

            float axisX = (right ? 1f : 0f) - (left ? 1f : 0f);
            float axisY = (up ? 1f : 0f) - (down ? 1f : 0f);
            if (axisX == 0f && axisY == 0f)
            {
                return;
            }

            if (axisX != 0f && axisY != 0f)
            {
                axisX *= DiagonalMoveScale;
                axisY *= DiagonalMoveScale;
            }

            bool sprint = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            float speed = sprint ? SprintSpeedCuPerSec : WalkSpeedCuPerSec;
            float dx = axisX * speed * dt;
            float dy = axisY * speed * dt;

            _collisionWorld.MoveAndSlide(_x, _y, dx, dy, WorldScale.FigureRadiusCu, out float nextX, out float nextY);
            _x = nextX;
            _y = nextY;
        }

        private void ClampCameraToWalker()
        {
            if (_cameraRig == null)
            {
                return;
            }

            CameraTunables tunables = _cameraRig.Tunables;
            var target = new ViewState(_x, _y, _cameraRig.State.Zoom);
            ViewState clamped = CameraRules.Clamp(in target, in tunables);
            _cameraRig.SetState(clamped);
        }

        private void TickClearCanopies(float dt)
        {
            if (_canopyFader == null || _canopyFader.TickClear(dt))
            {
                _clearingCanopies = false;
            }
        }

        private void UpdateVisualsTransformAndOrder()
        {
            if (_figureObject != null)
            {
                _figureObject.transform.localPosition = new Vector3(
                    _x / ReferenceCanvas.PixelsPerWorldUnit,
                    _y / ReferenceCanvas.PixelsPerWorldUnit,
                    0f);
            }

            if (_figureRenderer != null && _depthOrder != null)
            {
                _figureRenderer.sortingOrder = _depthOrder.FigureOrder(_y);
            }

            if (_shadowObject != null)
            {
                _shadowObject.transform.localPosition = new Vector3(
                    (_x + ShadowOffsetXCu) / ReferenceCanvas.PixelsPerWorldUnit,
                    (_y + ShadowOffsetYCu) / ReferenceCanvas.PixelsPerWorldUnit,
                    0f);
            }
        }

        private void EnsureVisualsCreated()
        {
            if (_figureObject != null && _shadowObject != null)
            {
                return;
            }

            Material sharedMaterial = Resources.Load<Material>(UnlitMaterialResourcePath);

            if (_shadowObject == null)
            {
                _shadowTexture = CreateShadowTexture();
                _shadowSprite = Sprite.Create(
                    _shadowTexture,
                    new Rect(0f, 0f, ShadowTexWidthPx, ShadowTexHeightPx),
                    new Vector2(0.5f, 0.5f),
                    ShadowSpritePpu,
                    0,
                    SpriteMeshType.FullRect);
                _shadowSprite.name = "DevWalkerShadowSprite";

                _shadowObject = new GameObject("DevWalkerShadow");
                _shadowObject.transform.SetParent(transform, false);
                _shadowObject.transform.localRotation = Quaternion.identity;
                _shadowObject.transform.localScale = Vector3.one;
                _shadowObject.layer = DefaultLayerIndex;

                _shadowRenderer = _shadowObject.AddComponent<SpriteRenderer>();
                _shadowRenderer.sprite = _shadowSprite;
                _shadowRenderer.sharedMaterial = sharedMaterial;
                _shadowRenderer.color = Color.white;
                _shadowRenderer.sortingLayerID = 0;
                _shadowRenderer.sortingOrder = ShadowSortingOrder;
            }

            if (_figureObject == null)
            {
                _figureTexture = CreateFigureTexture();
                _figureSprite = Sprite.Create(
                    _figureTexture,
                    new Rect(0f, 0f, FigureTexWidthPx, FigureTexHeightPx),
                    new Vector2(0.5f, 0f),
                    FigureSpritePpu,
                    0,
                    SpriteMeshType.FullRect);
                _figureSprite.name = "DevWalkerFigureSprite";

                _figureObject = new GameObject("DevWalkerFigure");
                _figureObject.transform.SetParent(transform, false);
                _figureObject.transform.localRotation = Quaternion.identity;
                _figureObject.transform.localScale = Vector3.one;
                _figureObject.layer = DefaultLayerIndex;

                _figureRenderer = _figureObject.AddComponent<SpriteRenderer>();
                _figureRenderer.sprite = _figureSprite;
                _figureRenderer.sharedMaterial = sharedMaterial;
                _figureRenderer.color = Color.white;
                _figureRenderer.sortingLayerID = 0;
                _figureRenderer.sortingOrder = _depthOrder != null ? _depthOrder.FigureOrder(_y) : 7998;
            }
        }

        private void DestroyVisuals()
        {
            if (_figureObject != null)
            {
                DestroyImmediate(_figureObject);
                _figureObject = null;
                _figureRenderer = null;
            }

            if (_figureSprite != null)
            {
                DestroyImmediate(_figureSprite);
                _figureSprite = null;
            }

            if (_figureTexture != null)
            {
                DestroyImmediate(_figureTexture);
                _figureTexture = null;
            }

            if (_shadowObject != null)
            {
                DestroyImmediate(_shadowObject);
                _shadowObject = null;
                _shadowRenderer = null;
            }

            if (_shadowSprite != null)
            {
                DestroyImmediate(_shadowSprite);
                _shadowSprite = null;
            }

            if (_shadowTexture != null)
            {
                DestroyImmediate(_shadowTexture);
                _shadowTexture = null;
            }
        }

        private static Texture2D CreateFigureTexture()
        {
            var tex = new Texture2D(FigureTexWidthPx, FigureTexHeightPx, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;

            var mask = new bool[FigureTexWidthPx * FigureTexHeightPx];
            const float centerX = (FigureTexWidthPx - 1) * 0.5f;

            for (int y = 0; y < FigureTexHeightPx; y++)
            {
                float halfWidth = GetSilhouetteHalfWidth(y);
                if (halfWidth <= 0f)
                {
                    continue;
                }

                int rowOffset = y * FigureTexWidthPx;
                for (int x = 0; x < FigureTexWidthPx; x++)
                {
                    if (Mathf.Abs(x - centerX) <= halfWidth)
                    {
                        mask[rowOffset + x] = true;
                    }
                }
            }

            var robeColor = new Color32(0xED, 0xE6, 0xD6, 0xFF);
            var outlineColor = new Color32(0x2B, 0x2B, 0x33, 0xFF);
            var clearColor = new Color32(0, 0, 0, 0);
            var pixels = new Color32[FigureTexWidthPx * FigureTexHeightPx];

            for (int y = 0; y < FigureTexHeightPx; y++)
            {
                int rowOffset = y * FigureTexWidthPx;
                for (int x = 0; x < FigureTexWidthPx; x++)
                {
                    int idx = rowOffset + x;
                    if (!mask[idx])
                    {
                        pixels[idx] = clearColor;
                        continue;
                    }

                    pixels[idx] = IsSilhouetteOutline(mask, x, y) ? outlineColor : robeColor;
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            return tex;
        }

        private static float GetSilhouetteHalfWidth(int y)
        {
            if (y <= 34)
            {
                // Flowing lower robe tapering upward from hem (12.5 px) to waist (8.5 px).
                float t = y / 34f;
                return Mathf.Lerp(12.5f, 8.5f, t);
            }

            if (y <= 54)
            {
                // Chest/torso widening from waist (8.5 px) to shoulders (13.0 px).
                float t = (y - 34) / 20f;
                return Mathf.Lerp(8.5f, 13f, t);
            }

            if (y <= 59)
            {
                // Collar and neck.
                return 5f;
            }

            if (y <= 73)
            {
                // Rounded head ellipse.
                float ny = (y - 66.5f) / 7f;
                float sq = 1f - (ny * ny);
                return sq > 0f ? 6.5f * Mathf.Sqrt(sq) : 0f;
            }

            if (y <= 78)
            {
                // Topknot.
                return 3f;
            }

            return 0f;
        }

        private static bool IsSilhouetteOutline(bool[] mask, int x, int y)
        {
            const int outlineThickness = 2;
            for (int dy = -outlineThickness; dy <= outlineThickness; dy++)
            {
                int ny = y + dy;
                for (int dx = -outlineThickness; dx <= outlineThickness; dx++)
                {
                    if ((dx * dx) + (dy * dy) > outlineThickness * outlineThickness)
                    {
                        continue;
                    }

                    int nx = x + dx;
                    if (nx < 0 || nx >= FigureTexWidthPx || ny < 0 || ny >= FigureTexHeightPx)
                    {
                        return true;
                    }

                    if (!mask[(ny * FigureTexWidthPx) + nx])
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static Texture2D CreateShadowTexture()
        {
            var tex = new Texture2D(ShadowTexWidthPx, ShadowTexHeightPx, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            var pixels = new Color32[ShadowTexWidthPx * ShadowTexHeightPx];
            float halfW = (ShadowTexWidthPx - 2) * 0.5f;
            float halfH = (ShadowTexHeightPx - 2) * 0.5f;
            float centerX = ShadowTexWidthPx * 0.5f;
            float centerY = ShadowTexHeightPx * 0.5f;

            for (int y = 0; y < ShadowTexHeightPx; y++)
            {
                float ny = (y + 0.5f - centerY) / halfH;
                int rowOffset = y * ShadowTexWidthPx;
                for (int x = 0; x < ShadowTexWidthPx; x++)
                {
                    float nx = (x + 0.5f - centerX) / halfW;
                    float r2 = (nx * nx) + (ny * ny);
                    if (r2 >= 1f)
                    {
                        pixels[rowOffset + x] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    float falloff = 1f - r2;
                    byte alpha = (byte)Mathf.RoundToInt(MaxShadowAlpha * falloff * falloff);
                    pixels[rowOffset + x] = new Color32(30, 26, 22, alpha);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            return tex;
        }

        private static float ClampDeltaSeconds(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value < 0f)
            {
                return 0f;
            }

            return value > MaxDeltaSeconds ? MaxDeltaSeconds : value;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}
#endif
