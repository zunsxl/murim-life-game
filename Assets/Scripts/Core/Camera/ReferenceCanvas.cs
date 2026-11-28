namespace Murim.Core.Camera
{
    /// <summary>
    /// Fixed 16:9 reference canvas dimensions in canvas units (1 cu = 1 px at 1920x1080).
    /// </summary>
    public static class ReferenceCanvas
    {
        public const float Width = 1920f;
        public const float Height = 1080f;
        public const float HalfWidth = Width * 0.5f;
        public const float HalfHeight = Height * 0.5f;
        public const float PixelsPerWorldUnit = 100f;
    }
}
