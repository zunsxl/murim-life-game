namespace Murim.Core.Camera
{
    /// <summary>
    /// Per-frame viewport-normalized camera input polled by the view layer.
    /// </summary>
    public struct CameraInput
    {
        public bool PanLeft;
        public bool PanRight;
        public bool PanUp;
        public bool PanDown;
        public bool DragHeld;
        public float DragDeltaU;
        public float DragDeltaV;
        public int WheelDetents;
        public float CursorU;
        public float CursorV;
        public bool ZoomInHeld;
        public bool ZoomOutHeld;
        public bool ResetPressed;
        public float DeltaSeconds;
    }
}
