namespace Murim.Core.World
{
    /// <summary>
    /// Single collision primitive in world canvas units (circle when A == B; zero-radius barrier edge when Radius == 0).
    /// </summary>
    public readonly struct Capsule
    {
        public float Ax { get; }
        public float Ay { get; }
        public float Bx { get; }
        public float By { get; }
        public float Radius { get; }

        public Capsule(float ax, float ay, float bx, float by, float radius)
        {
            Ax = ax;
            Ay = ay;
            Bx = bx;
            By = by;
            Radius = radius;
        }
    }
}
