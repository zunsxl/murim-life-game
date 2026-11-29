using System.IO;
using Murim.Core.Camera;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Murim.View
{
    /// <summary>
    /// Scene entrypoint on the sole root GameObject <c>Valley</c>.
    /// Creates both URP Base cameras, camera rig, lifecycle handlers, and the 17 World sprites in <see cref="Awake"/>.
    /// </summary>
    public sealed class ValleyBootstrap : MonoBehaviour
    {
        private const int DefaultLayerIndex = 0;
        private const string UnlitMaterialResourcePath = "Materials/ValleySpriteUnlit";
        private const string WorldArtResourcePrefix = "Art/World/";
        private static readonly Color32 MainCameraClearColor = new Color32(218, 204, 163, 255);

        public Camera BarsCamera { get; private set; }
        public Camera MainCamera { get; private set; }
        public LetterboxViewport LetterboxViewport { get; private set; }
        public CameraRig CameraRig { get; private set; }
        public QuitOnEscape QuitOnEscape { get; private set; }

        private void Awake()
        {
#if !UNITY_EDITOR
            WindowSetup.ApplyDefaultSize();
#endif

            string dataDirectory = Path.Combine(Application.streamingAssetsPath, "Data");
            CameraTunables tunables = CameraConfigLoader.Load(dataDirectory);

            BarsCamera = CreateBarsCamera();
            MainCamera = CreateMainCamera();

            LetterboxViewport = MainCamera.gameObject.AddComponent<LetterboxViewport>();
            LetterboxViewport.Initialize(MainCamera);

            CameraRig = MainCamera.gameObject.AddComponent<CameraRig>();
            CameraRig.Initialize(MainCamera, LetterboxViewport, tunables);

            QuitOnEscape = gameObject.AddComponent<QuitOnEscape>();

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Dev.DevCapture devCapture = gameObject.AddComponent<Dev.DevCapture>();
            devCapture.Initialize(MainCamera, CameraRig);
#endif

            BuildWorldTiles();
        }

        private Camera CreateBarsCamera()
        {
            var barsGo = new GameObject("BarsCamera");
            barsGo.transform.SetParent(transform, false);
            barsGo.layer = DefaultLayerIndex;

            var camera = barsGo.AddComponent<Camera>();
            camera.depth = -1f;
            camera.cullingMask = 0;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.orthographic = true;

            UniversalAdditionalCameraData urpData = camera.GetUniversalAdditionalCameraData();
            urpData.renderType = CameraRenderType.Base;
            urpData.renderPostProcessing = false;
            urpData.antialiasing = AntialiasingMode.None;

            return camera;
        }

        private Camera CreateMainCamera()
        {
            var mainGo = new GameObject("MainCamera");
            mainGo.transform.SetParent(transform, false);
            mainGo.transform.localPosition = new Vector3(0f, 0f, -10f);
            mainGo.transform.localRotation = Quaternion.identity;
            mainGo.layer = DefaultLayerIndex;

            var camera = mainGo.AddComponent<Camera>();
            camera.depth = 0f;
            camera.orthographic = true;
            camera.orthographicSize = ReferenceCanvas.HalfHeight / ReferenceCanvas.PixelsPerWorldUnit;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = MainCameraClearColor;
            camera.cullingMask = 1 << DefaultLayerIndex;

            UniversalAdditionalCameraData urpData = camera.GetUniversalAdditionalCameraData();
            urpData.renderType = CameraRenderType.Base;
            urpData.renderPostProcessing = false;
            urpData.antialiasing = AntialiasingMode.None;

            return camera;
        }

        private void BuildWorldTiles()
        {
            Material sharedMaterial = Resources.Load<Material>(UnlitMaterialResourcePath);
            for (int i = 0; i < WorldMapTable.Entries.Length; i++)
            {
                WorldSpriteEntry entry = WorldMapTable.Entries[i];
                Sprite sprite = Resources.Load<Sprite>(WorldArtResourcePrefix + entry.ResourceName);
                if (sprite == null)
                {
                    Debug.LogWarning($"World tile missing: {entry.ResourceName}");
                    continue;
                }

                var tileGo = new GameObject(entry.ResourceName);
                tileGo.transform.SetParent(transform, false);
                tileGo.transform.localPosition = new Vector3(entry.CenterXWu, entry.CenterYWu, 0f);
                tileGo.transform.localRotation = Quaternion.identity;
                tileGo.transform.localScale = Vector3.one;
                tileGo.layer = DefaultLayerIndex;

                var renderer = tileGo.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sharedMaterial = sharedMaterial;
                renderer.color = Color.white;
                renderer.sortingLayerID = 0;
                renderer.sortingOrder = entry.SortingOrder;
            }
        }
    }
}
