using System.IO;
using Murim.Core.Camera;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Murim.View
{
    /// <summary>
    /// Scene entrypoint on the sole root GameObject <c>Valley</c>.
    /// Creates both URP Base cameras, camera rig, lifecycle handlers, and the 22 Valley layer sprites in <see cref="Awake"/>.
    /// </summary>
    public sealed class ValleyBootstrap : MonoBehaviour
    {
        private const int DefaultLayerIndex = 0;
        private const string UnlitMaterialResourcePath = "Materials/ValleySpriteUnlit";
        private const string ValleyArtResourcePrefix = "Art/Valley/";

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

            BuildValleyLayers();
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
            camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << DefaultLayerIndex;

            UniversalAdditionalCameraData urpData = camera.GetUniversalAdditionalCameraData();
            urpData.renderType = CameraRenderType.Base;
            urpData.renderPostProcessing = false;
            urpData.antialiasing = AntialiasingMode.None;

            return camera;
        }

        private void BuildValleyLayers()
        {
            Material sharedMaterial = Resources.Load<Material>(UnlitMaterialResourcePath);
            for (int i = 0; i < ValleyLayerTable.Layers.Length; i++)
            {
                (string _, string resourceName, int sortingOrder) = ValleyLayerTable.Layers[i];
                Sprite sprite = Resources.Load<Sprite>(ValleyArtResourcePrefix + resourceName);
                if (sprite == null)
                {
                    Debug.LogWarning($"Valley layer missing: {resourceName}");
                    continue;
                }

                var layerGo = new GameObject(resourceName);
                layerGo.transform.SetParent(transform, false);
                layerGo.transform.localPosition = Vector3.zero;
                layerGo.transform.localRotation = Quaternion.identity;
                layerGo.transform.localScale = Vector3.one;
                layerGo.layer = DefaultLayerIndex;

                var renderer = layerGo.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sharedMaterial = sharedMaterial;
                renderer.color = Color.white;
                renderer.sortingLayerID = 0;
                renderer.sortingOrder = sortingOrder;
            }
        }
    }
}
