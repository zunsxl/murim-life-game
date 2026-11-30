namespace Murim.Core.World
{
    /// <summary>
    /// Axis-aligned rectangle in world canvas units.
    /// </summary>
    public readonly struct RectCu
    {
        public float MinX { get; }
        public float MinY { get; }
        public float MaxX { get; }
        public float MaxY { get; }

        public RectCu(float minX, float minY, float maxX, float maxY)
        {
            MinX = minX;
            MinY = minY;
            MaxX = maxX;
            MaxY = maxY;
        }

        public float Width => MaxX - MinX;
        public float Height => MaxY - MinY;
        public bool IsEmpty => !(MaxX > MinX && MaxY > MinY);

        public bool Contains(float x, float y)
        {
            return x >= MinX && x <= MaxX && y >= MinY && y <= MaxY;
        }

        public bool Contains(in RectCu other, float tolerance = 0f)
        {
            return other.MinX >= MinX - tolerance
                && other.MaxX <= MaxX + tolerance
                && other.MinY >= MinY - tolerance
                && other.MaxY <= MaxY + tolerance;
        }

        public bool Intersects(in RectCu other)
        {
            return MinX < other.MaxX
                && MaxX > other.MinX
                && MinY < other.MaxY
                && MaxY > other.MinY;
        }

        public RectCu Expand(float margin)
        {
            return new RectCu(MinX - margin, MinY - margin, MaxX + margin, MaxY + margin);
        }
    }
}
