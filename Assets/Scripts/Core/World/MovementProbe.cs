namespace Murim.Core.World
{
    /// <summary>
    /// Walkability verification segment walked by Core layout tests and drawn by the development collision overlay.
    /// </summary>
    public readonly struct MovementProbe
    {
        public string Label { get; }
        public float Ax { get; }
        public float Ay { get; }
        public float Bx { get; }
        public float By { get; }
        public bool ExpectPass { get; }

        public MovementProbe(string label, float ax, float ay, float bx, float by, bool expectPass)
        {
            Label = label;
            Ax = ax;
            Ay = ay;
            Bx = bx;
            By = by;
            ExpectPass = expectPass;
        }
    }
}
