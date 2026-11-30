#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections.Generic;
using Murim.Core.Camera;
using Murim.Core.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Murim.View.Dev
{
    /// <summary>
    /// Developer-only F10 toggle rendering capsules, barrier loops, fade rectangles, and movement probes
    /// across all derived regions in a single line-topology mesh. Compiled out of release builds.
    /// </summary>
    public sealed class DevCollisionOverlay : MonoBehaviour
    {
        private const int DefaultLayerIndex = 0;
        private const int OverlaySortingOrder = 32000;
        private const int CircleSegments = 24;
        private const int SemicircleSegments = 12;
        private const float MinSegmentLengthCu = 0.0001f;
        private const string UnlitMaterialResourcePath = "Materials/ValleySpriteUnlit";

        private static readonly Color32 BarrierColor = new Color32(255, 0, 0, 255);
        private static readonly Color32 FadeRectColor = new Color32(255, 255, 0, 255);
        private static readonly Color32 ProbePassColor = new Color32(0, 255, 0, 255);
        private static readonly Color32 ProbeBlockedColor = new Color32(255, 0, 255, 255);

        private WorldData _worldData;
        private bool _built;
        private bool _visible;

        private GameObject _overlayObject;
        private MeshRenderer _meshRenderer;
        private Mesh _mesh;
        private Texture2D _whiteTexture;

        public static bool? FocusOverrideForTests { get; set; }

        public bool IsBuilt => _built;
        public bool IsVisible => _visible;
        public Mesh OverlayMesh => _mesh;
        public MeshRenderer OverlayRenderer => _meshRenderer;

        /// <summary>
        /// Binds the world metadata drawn when F10 is first pressed.
        /// </summary>
        public void Initialize(WorldData worldData)
        {
            _worldData = worldData;
        }

        private void Update()
        {
            bool isFocused = FocusOverrideForTests ?? Application.isFocused;
            if (!isFocused)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.f10Key.wasPressedThisFrame)
            {
                return;
            }

            if (!_built)
            {
                BuildOverlay();
                _built = true;
                _visible = true;
                if (_meshRenderer != null)
                {
                    _meshRenderer.enabled = true;
                }

                return;
            }

            _visible = !_visible;
            if (_meshRenderer != null)
            {
                _meshRenderer.enabled = _visible;
            }
        }

        private void OnDestroy()
        {
            if (_overlayObject != null)
            {
                DestroyImmediate(_overlayObject);
                _overlayObject = null;
                _meshRenderer = null;
            }

            if (_mesh != null)
            {
                DestroyImmediate(_mesh);
                _mesh = null;
            }

            if (_whiteTexture != null)
            {
                DestroyImmediate(_whiteTexture);
                _whiteTexture = null;
            }
        }

        private void BuildOverlay()
        {
            var vertices = new List<Vector3>();
            var colors = new List<Color32>();
            var uvs = new List<Vector2>();
            var indices = new List<int>();

            if (_worldData != null && _worldData.Regions != null)
            {
                for (int r = 0; r < _worldData.Regions.Length; r++)
                {
                    RegionData region = _worldData.Regions[r];
                    if (region == null || !region.Derived)
                    {
                        continue;
                    }

                    AppendRegionGeometry(region, vertices, colors, uvs, indices);
                }
            }

            _mesh = new Mesh
            {
                name = "DevCollisionOverlayMesh",
                indexFormat = IndexFormat.UInt32,
            };
            _mesh.SetVertices(vertices);
            _mesh.SetColors(colors);
            _mesh.SetUVs(0, uvs);
            _mesh.SetIndices(indices, MeshTopology.Lines, 0);
            _mesh.RecalculateBounds();

            _whiteTexture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            _whiteTexture.SetPixel(0, 0, Color.white);
            _whiteTexture.Apply(false, false);

            Material sharedMaterial = Resources.Load<Material>(UnlitMaterialResourcePath);
            var propertyBlock = new MaterialPropertyBlock();
            propertyBlock.SetTexture("_MainTex", _whiteTexture);

            _overlayObject = new GameObject("DevCollisionOverlayMesh");
            _overlayObject.transform.SetParent(transform, false);
            _overlayObject.transform.localPosition = Vector3.zero;
            _overlayObject.transform.localRotation = Quaternion.identity;
            _overlayObject.transform.localScale = Vector3.one;
            _overlayObject.layer = DefaultLayerIndex;

            MeshFilter filter = _overlayObject.AddComponent<MeshFilter>();
            filter.sharedMesh = _mesh;

            _meshRenderer = _overlayObject.AddComponent<MeshRenderer>();
            _meshRenderer.sharedMaterial = sharedMaterial;
            _meshRenderer.SetPropertyBlock(propertyBlock);
            _meshRenderer.sortingLayerID = 0;
            _meshRenderer.sortingOrder = OverlaySortingOrder;
            _meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            _meshRenderer.receiveShadows = false;
        }

        private static void AppendRegionGeometry(
            RegionData region,
            List<Vector3> vertices,
            List<Color32> colors,
            List<Vector2> uvs,
            List<int> indices)
        {
            if (region.Occluders != null)
            {
                for (int i = 0; i < region.Occluders.Length; i++)
                {
                    OccluderDef occ = region.Occluders[i];
                    if (occ.HasFootprint)
                    {
                        Capsule footprint = occ.Footprint;
                        AppendCapsule(in footprint, BarrierColor, vertices, colors, uvs, indices);
                    }

                    if (occ.Mode == OcclusionMode.Fade && !occ.FadeRect.IsEmpty)
                    {
                        RectCu fadeRect = occ.FadeRect;
                        AppendRect(in fadeRect, FadeRectColor, vertices, colors, uvs, indices);
                    }
                }
            }

            if (region.Footprints != null)
            {
                for (int i = 0; i < region.Footprints.Length; i++)
                {
                    AppendCapsule(in region.Footprints[i], BarrierColor, vertices, colors, uvs, indices);
                }
            }

            if (region.Barriers != null)
            {
                for (int i = 0; i < region.Barriers.Length; i++)
                {
                    AppendBarrierLoop(region.Barriers[i], BarrierColor, vertices, colors, uvs, indices);
                }
            }

            if (region.Probes != null)
            {
                for (int i = 0; i < region.Probes.Length; i++)
                {
                    MovementProbe probe = region.Probes[i];
                    Color32 color = probe.ExpectPass ? ProbePassColor : ProbeBlockedColor;
                    AppendSegment(probe.Ax, probe.Ay, probe.Bx, probe.By, color, vertices, colors, uvs, indices);
                }
            }
        }

        private static void AppendCapsule(
            in Capsule capsule,
            Color32 color,
            List<Vector3> vertices,
            List<Color32> colors,
            List<Vector2> uvs,
            List<int> indices)
        {
            if (capsule.Radius <= 0f)
            {
                AppendSegment(capsule.Ax, capsule.Ay, capsule.Bx, capsule.By, color, vertices, colors, uvs, indices);
                return;
            }

            float dx = capsule.Bx - capsule.Ax;
            float dy = capsule.By - capsule.Ay;
            float len = Mathf.Sqrt((dx * dx) + (dy * dy));
            float r = capsule.Radius;

            if (len < MinSegmentLengthCu)
            {
                float step = (2f * Mathf.PI) / CircleSegments;
                for (int i = 0; i < CircleSegments; i++)
                {
                    float a0 = i * step;
                    float a1 = (i + 1) * step;
                    AppendSegment(
                        capsule.Ax + (Mathf.Cos(a0) * r),
                        capsule.Ay + (Mathf.Sin(a0) * r),
                        capsule.Ax + (Mathf.Cos(a1) * r),
                        capsule.Ay + (Mathf.Sin(a1) * r),
                        color,
                        vertices,
                        colors,
                        uvs,
                        indices);
                }

                return;
            }

            float ux = dx / len;
            float uy = dy / len;
            float px = -uy;
            float py = ux;

            AppendSegment(
                capsule.Ax + (px * r),
                capsule.Ay + (py * r),
                capsule.Bx + (px * r),
                capsule.By + (py * r),
                color,
                vertices,
                colors,
                uvs,
                indices);
            AppendSegment(
                capsule.Ax - (px * r),
                capsule.Ay - (py * r),
                capsule.Bx - (px * r),
                capsule.By - (py * r),
                color,
                vertices,
                colors,
                uvs,
                indices);

            float semiStep = Mathf.PI / SemicircleSegments;
            for (int i = 0; i < SemicircleSegments; i++)
            {
                float t0 = i * semiStep;
                float t1 = (i + 1) * semiStep;
                float c0 = Mathf.Cos(t0);
                float s0 = Mathf.Sin(t0);
                float c1 = Mathf.Cos(t1);
                float s1 = Mathf.Sin(t1);

                AppendSegment(
                    capsule.Bx + (((c0 * px) + (s0 * ux)) * r),
                    capsule.By + (((c0 * py) + (s0 * uy)) * r),
                    capsule.Bx + (((c1 * px) + (s1 * ux)) * r),
                    capsule.By + (((c1 * py) + (s1 * uy)) * r),
                    color,
                    vertices,
                    colors,
                    uvs,
                    indices);

                AppendSegment(
                    capsule.Ax - (((c0 * px) + (s0 * ux)) * r),
                    capsule.Ay - (((c0 * py) + (s0 * uy)) * r),
                    capsule.Ax - (((c1 * px) + (s1 * ux)) * r),
                    capsule.Ay - (((c1 * py) + (s1 * uy)) * r),
                    color,
                    vertices,
                    colors,
                    uvs,
                    indices);
            }
        }

        private static void AppendBarrierLoop(
            BarrierLoop loop,
            Color32 color,
            List<Vector3> vertices,
            List<Color32> colors,
            List<Vector2> uvs,
            List<int> indices)
        {
            if (loop == null || loop.Xy == null || loop.Xy.Length < 6)
            {
                return;
            }

            int pointCount = loop.Xy.Length / 2;
            for (int i = 0; i < pointCount; i++)
            {
                int next = (i + 1) % pointCount;
                AppendSegment(
                    loop.Xy[2 * i],
                    loop.Xy[(2 * i) + 1],
                    loop.Xy[2 * next],
                    loop.Xy[(2 * next) + 1],
                    color,
                    vertices,
                    colors,
                    uvs,
                    indices);
            }
        }

        private static void AppendRect(
            in RectCu rect,
            Color32 color,
            List<Vector3> vertices,
            List<Color32> colors,
            List<Vector2> uvs,
            List<int> indices)
        {
            AppendSegment(rect.MinX, rect.MinY, rect.MaxX, rect.MinY, color, vertices, colors, uvs, indices);
            AppendSegment(rect.MaxX, rect.MinY, rect.MaxX, rect.MaxY, color, vertices, colors, uvs, indices);
            AppendSegment(rect.MaxX, rect.MaxY, rect.MinX, rect.MaxY, color, vertices, colors, uvs, indices);
            AppendSegment(rect.MinX, rect.MaxY, rect.MinX, rect.MinY, color, vertices, colors, uvs, indices);
        }

        private static void AppendSegment(
            float axCu,
            float ayCu,
            float bxCu,
            float byCu,
            Color32 color,
            List<Vector3> vertices,
            List<Color32> colors,
            List<Vector2> uvs,
            List<int> indices)
        {
            int startIndex = vertices.Count;
            var uv = new Vector2(0.5f, 0.5f);

            vertices.Add(new Vector3(axCu / ReferenceCanvas.PixelsPerWorldUnit, ayCu / ReferenceCanvas.PixelsPerWorldUnit, 0f));
            vertices.Add(new Vector3(bxCu / ReferenceCanvas.PixelsPerWorldUnit, byCu / ReferenceCanvas.PixelsPerWorldUnit, 0f));
            colors.Add(color);
            colors.Add(color);
            uvs.Add(uv);
            uvs.Add(uv);
            indices.Add(startIndex);
            indices.Add(startIndex + 1);
        }
    }
}
#endif
