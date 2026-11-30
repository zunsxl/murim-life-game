namespace Murim.Core.Camera
{
    /// <summary>
    /// Immutable camera framing state in reference canvas units.
    /// </summary>
    public readonly struct ViewState
    {
        public float CenterX { get; }
        public float CenterY { get; }
        public float Zoom { get; }

        public ViewState(float centerX, float centerY, float zoom)
        {
            CenterX = centerX;
            CenterY = centerY;
            Zoom = zoom;
        }
    }
}
