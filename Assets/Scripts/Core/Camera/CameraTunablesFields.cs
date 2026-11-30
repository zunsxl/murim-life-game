namespace Murim.Core.Camera
{
    /// <summary>
    /// Raw camera tunable fields passed to <see cref="CameraTunables.TryCreate"/>.
    /// </summary>
    public struct CameraTunablesFields
    {
        public int SchemaVersion;
        public float ZoomMax;
        public float ZoomDefault;
        public float WheelZoomStep;
        public float KeyZoomRatePerSec;
        public float KeyPanViewHeightsPerSec;
        public float PerimeterMistMarginCu;
    }
}
