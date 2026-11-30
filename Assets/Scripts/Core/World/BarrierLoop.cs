namespace Murim.Core.World
{
    /// <summary>
    /// Closed impassable barrier polygon in world canvas units, emitting zero-radius edges and interior blocking.
    /// </summary>
    public sealed class BarrierLoop
    {
        private const float BoundaryEpsilon = 1e-5f;

        public string Label { get; }
        public BarrierKind Kind { get; }
        public float[] Xy { get; }

        public BarrierLoop(string label, BarrierKind kind, float[] xy)
        {
            Label = label;
            Kind = kind;
            Xy = xy;
        }

        internal static bool ContainsPoint(float[] xy, float x, float y)
        {
            if (xy == null || xy.Length < 6 || (xy.Length % 2) != 0)
            {
                return false;
            }

            bool inside = false;
            int count = xy.Length / 2;
            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                float xi = xy[2 * i];
                float yi = xy[(2 * i) + 1];
                float xj = xy[2 * j];
                float yj = xy[(2 * j) + 1];

                if ((yi > y) != (yj > y))
                {
                    float intersectX = (((xj - xi) * (y - yi)) / (yj - yi)) + xi;
                    if (x < intersectX)
                    {
                        inside = !inside;
                    }
                }
            }

            return inside;
        }

        internal static bool IsPointStrictlyInside(float[] xy, float x, float y)
        {
            if (xy == null || xy.Length < 6 || (xy.Length % 2) != 0)
            {
                return false;
            }

            if (IsPointOnBoundary(xy, x, y))
            {
                return false;
            }

            return ContainsPoint(xy, x, y);
        }

        private static bool IsPointOnBoundary(float[] xy, float x, float y)
        {
            int count = xy.Length / 2;
            float epsSq = BoundaryEpsilon * BoundaryEpsilon;
            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                float ax = xy[2 * j];
                float ay = xy[(2 * j) + 1];
                float bx = xy[2 * i];
                float by = xy[(2 * i) + 1];

                float abx = bx - ax;
                float aby = by - ay;
                float lenSq = (abx * abx) + (aby * aby);
                float t = 0f;
                if (lenSq > 0f)
                {
                    t = (((x - ax) * abx) + ((y - ay) * aby)) / lenSq;
                    if (t < 0f)
                    {
                        t = 0f;
                    }
                    else if (t > 1f)
                    {
                        t = 1f;
                    }
                }

                float dx = x - (ax + (t * abx));
                float dy = y - (ay + (t * aby));
                if (((dx * dx) + (dy * dy)) <= epsSq)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
