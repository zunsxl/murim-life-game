using System.IO;
using Murim.Core.Camera;
using Murim.Core.World;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Murim.View
{
    /// <summary>
    /// Scene entrypoint on the sole root GameObject <c>Valley</c>.
    /// Creates both URP Base cameras, camera rig, lifecycle handlers, and the derived world sprites in <see cref="Awake"/>.
    /// </summary>
    public sealed class ValleyBootstrap : MonoBehaviour
    {
        private const int DefaultLayerIndex = 0;
        private static readonly Color32 MainCameraClearColor = new Color32(218, 204, 163, 255);

        public static WorldData DataOverride { get; set; }
        public static ArtLoader ArtLoaderOverride { get; set; }

        public Camera BarsCamera { get; private set; }
        public Camera MainCamera { get; private set; }
        public LetterboxViewport LetterboxViewport { get; private set; }
        public CameraRig CameraRig { get; private set; }
        public QuitOnEscape QuitOnEscape { get; private set; }
        public WorldData WorldData { get; private set; }
        public BuiltWorld BuiltWorld { get; private set; }
        public CanopyFader CanopyFader { get; private set; }
        public OcclusionTunables OcclusionTunables { get; private set; }

        private void Awake()
        {
#if !UNITY_EDITOR
            WindowSetup.ApplyDefaultSize();
#endif

            string dataDirectory = Path.Combine(Application.streamingAssetsPath, "Data");
            CameraTunables tunables = CameraConfigLoader.Load(dataDirectory);
            OcclusionTunables = OcclusionConfigLoader.Load(dataDirectory);

            BarsCamera = CreateBarsCamera();
            MainCamera = CreateMainCamera();

            LetterboxViewport = MainCamera.gameObject.AddComponent<LetterboxViewport>();
            LetterboxViewport.Initialize(MainCamera);

            CameraRig = MainCamera.gameObject.AddComponent<CameraRig>();
            CameraRig.Initialize(MainCamera, LetterboxViewport, tunables);

            QuitOnEscape = gameObject.AddComponent<QuitOnEscape>();

            WorldData = DataOverride ?? WorldData.Shipped;
            ArtLoader artLoader = ArtLoaderOverride ?? ArtLoader.FromResources;
            BuiltWorld = WorldBuilder.Build(transform, WorldData, artLoader);
            CanopyFader = new CanopyFader(BuiltWorld, OcclusionTunables);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Dev.DevCapture devCapture = gameObject.AddComponent<Dev.DevCapture>();
            devCapture.Initialize(MainCamera, CameraRig);

            var collisionWorld = new CollisionWorld(WorldData);
            Dev.DevWalker devWalker = gameObject.AddComponent<Dev.DevWalker>();
            devWalker.Initialize(collisionWorld, BuiltWorld.DepthOrder, CanopyFader, CameraRig);

            Dev.DevCollisionOverlay devCollisionOverlay = gameObject.AddComponent<Dev.DevCollisionOverlay>();
            devCollisionOverlay.Initialize(WorldData);
#endif
        }

        private void OnDestroy()
        {
            BuiltWorld?.DestroyCreatedSprites();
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
    }
}
