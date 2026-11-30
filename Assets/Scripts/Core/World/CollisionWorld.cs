using System;
using System.Collections.Generic;

namespace Murim.Core.World
{
    /// <summary>
    /// Deterministic 2D collision world backed by 3x3 cell-bucketed capsules and closed barrier loops.
    /// </summary>
    public sealed class CollisionWorld
    {
        private const int GridColumns = 3;
        private const int GridRows = 3;
        private const int GridCellCount = 9;
        private const float CellExpansionCu = 16f;
        private const int MaxSubSteps = 64;
        private const int MaxResolutionPasses = 4;
        private const float MinPushDistanceCu = 0.0001f;
        private const float MaxAllowedPenetrationCu = 0.01f;
        private const float RingStepCu = 8f;
        private const float MaxSearchRadiusCu = 256f;
        private const float DiagonalScale = 0.70710678f;

        private static readonly float[] SearchDirX = { 0f, DiagonalScale, 1f, DiagonalScale, 0f, -DiagonalScale, -1f, -DiagonalScale };
        private static readonly float[] SearchDirY = { 1f, DiagonalScale, 0f, -DiagonalScale, -1f, -DiagonalScale, 0f, DiagonalScale };

        private readonly Capsule[] _capsules;
        private readonly LoopEntry[] _loops;
        private readonly int[][] _cellCapsules;
        private readonly int[][] _cellLoops;

        public CollisionWorld(WorldData world)
        {
            var capsules = new List<Capsule>();
            var loops = new List<LoopEntry>();

            if (world != null && world.Regions != null)
            {
                for (int r = 0; r < world.Regions.Length; r++)
                {
                    RegionData region = world.Regions[r];
                    if (region == null || !region.Derived)
                    {
                        continue;
                    }

                    CollectRegionPrimitives(region, capsules, loops);
                }
            }

            _capsules = capsules.ToArray();
            _loops = loops.ToArray();
            _cellCapsules = BuildCapsuleGrid(_capsules);
            _cellLoops = BuildLoopGrid(_loops);
        }

        /// <summary>
        /// Returns true when (<paramref name="x"/>, <paramref name="y"/>) lies inside any impassable closed barrier loop.
        /// </summary>
        public bool IsInsideLoop(float x, float y)
        {
            if (!IsFinite(x) || !IsFinite(y))
            {
                return false;
            }

            int cell = CellX(x) + (GridColumns * CellY(y));
            int[] indices = _cellLoops[cell];
            for (int i = 0; i < indices.Length; i++)
            {
                LoopEntry loop = _loops[indices[i]];
                if (x < loop.MinX || x > loop.MaxX || y < loop.MinY || y > loop.MaxY)
                {
                    continue;
                }

                if (BarrierLoop.ContainsPoint(loop.Xy, x, y))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Moves a circle of <paramref name="radius"/> from (<paramref name="x"/>, <paramref name="y"/>) by
        /// (<paramref name="dx"/>, <paramref name="dy"/>), sliding along capsules and halting at barriers and world bounds.
        /// </summary>
        public void MoveAndSlide(
            float x,
            float y,
            float dx,
            float dy,
            float radius,
            out float outX,
            out float outY)
        {
            if (!IsFinite(x) || !IsFinite(y))
            {
                outX = 0f;
                outY = 0f;
                return;
            }

            if (!IsFinite(dx) || !IsFinite(dy) || !IsFinite(radius) || radius <= 0f)
            {
                outX = x;
                outY = y;
                return;
            }

            float minWorldX = -WorldScale.WorldHalfWidthCu + radius;
            float maxWorldX = WorldScale.WorldHalfWidthCu - radius;
            float minWorldY = -WorldScale.WorldHalfHeightCu + radius;
            float maxWorldY = WorldScale.WorldHalfHeightCu - radius;
            if (minWorldX > maxWorldX || minWorldY > maxWorldY)
            {
                outX = x;
                outY = y;
                return;
            }

            float moveLen = MathF.Sqrt((dx * dx) + (dy * dy));
            float rawSteps = MathF.Ceiling(moveLen / (radius * 0.5f));
            int steps = rawSteps >= MaxSubSteps ? MaxSubSteps : (rawSteps > 1f ? (int)rawSteps : 1);
            float stepX = dx / steps;
            float stepY = dy / steps;

            float posX = x;
            float posY = y;

            for (int s = 0; s < steps; s++)
            {
                float candX = Clamp(posX + stepX, minWorldX, maxWorldX);
                float candY = Clamp(posY + stepY, minWorldY, maxWorldY);
                bool cancelled = false;

                for (int pass = 0; pass < MaxResolutionPasses; pass++)
                {
                    bool moved = ResolveCapsulesPass(ref candX, ref candY, radius, out bool degenerate);
                    if (degenerate)
                    {
                        cancelled = true;
                        break;
                    }

                    candX = Clamp(candX, minWorldX, maxWorldX);
                    candY = Clamp(candY, minWorldY, maxWorldY);

                    if (!moved)
                    {
                        break;
                    }
                }

                if (cancelled
                    || PenetratesAnyCapsule(candX, candY, radius, MaxAllowedPenetrationCu)
                    || IsInsideLoop(candX, candY))
                {
                    candX = posX;
                    candY = posY;
                }

                posX = candX;
                posY = candY;
            }

            outX = posX;
            outY = posY;
        }

        /// <summary>
        /// Searches concentric 8-cu rings out to 256 cu for the first clear point inside walkable world bounds.
        /// </summary>
        public bool FindFreePoint(float x, float y, float radius, out float fx, out float fy)
        {
            if (!IsFinite(x) || !IsFinite(y) || !IsFinite(radius) || radius <= 0f)
            {
                fx = 0f;
                fy = 0f;
                return false;
            }

            float minWorldX = -WorldScale.WorldHalfWidthCu + radius;
            float maxWorldX = WorldScale.WorldHalfWidthCu - radius;
            float minWorldY = -WorldScale.WorldHalfHeightCu + radius;
            float maxWorldY = WorldScale.WorldHalfHeightCu - radius;
            if (minWorldX > maxWorldX || minWorldY > maxWorldY)
            {
                fx = 0f;
                fy = 0f;
                return false;
            }

            if (IsPointFree(x, y, radius, minWorldX, maxWorldX, minWorldY, maxWorldY))
            {
                fx = x;
                fy = y;
                return true;
            }

            for (float dist = RingStepCu; dist <= MaxSearchRadiusCu; dist += RingStepCu)
            {
                for (int dir = 0; dir < 8; dir++)
                {
                    float px = x + (SearchDirX[dir] * dist);
                    float py = y + (SearchDirY[dir] * dist);
                    if (IsPointFree(px, py, radius, minWorldX, maxWorldX, minWorldY, maxWorldY))
                    {
                        fx = px;
                        fy = py;
                        return true;
                    }
                }
            }

            fx = 0f;
            fy = 0f;
            return false;
        }

        private bool IsPointFree(
            float px,
            float py,
            float radius,
            float minWorldX,
            float maxWorldX,
            float minWorldY,
            float maxWorldY)
        {
            if (px < minWorldX || px > maxWorldX || py < minWorldY || py > maxWorldY)
            {
                return false;
            }

            if (PenetratesAnyCapsule(px, py, radius, 0f))
            {
                return false;
            }

            return !IsInsideLoop(px, py);
        }

        private bool ResolveCapsulesPass(ref float candX, ref float candY, float radius, out bool degenerate)
        {
            int cx0 = CellX(candX - radius);
            int cx1 = CellX(candX + radius);
            int cy0 = CellY(candY - radius);
            int cy1 = CellY(candY + radius);
            bool moved = false;
            degenerate = false;

            if (cx0 == cx1 && cy0 == cy1)
            {
                int[] list = _cellCapsules[cx0 + (GridColumns * cy0)];
                for (int i = 0; i < list.Length; i++)
                {
                    if (!ResolveSingleCapsule(_capsules[list[i]], ref candX, ref candY, radius, ref moved))
                    {
                        degenerate = true;
                        return false;
                    }
                }

                return moved;
            }

            Span<int> cursors = stackalloc int[GridCellCount];
            Span<int> cellIds = stackalloc int[GridCellCount];
            int activeCount = 0;
            for (int cy = cy0; cy <= cy1; cy++)
            {
                for (int cx = cx0; cx <= cx1; cx++)
                {
                    int cellId = cx + (GridColumns * cy);
                    if (_cellCapsules[cellId].Length > 0)
                    {
                        cellIds[activeCount] = cellId;
                        cursors[activeCount] = 0;
                        activeCount++;
                    }
                }
            }

            while (activeCount > 0)
            {
                int minIdx = int.MaxValue;
                for (int k = 0; k < activeCount; k++)
                {
                    int pos = cursors[k];
                    int[] list = _cellCapsules[cellIds[k]];
                    if (pos < list.Length && list[pos] < minIdx)
                    {
                        minIdx = list[pos];
                    }
                }

                if (minIdx == int.MaxValue)
                {
                    break;
                }

                for (int k = 0; k < activeCount; k++)
                {
                    int pos = cursors[k];
                    int[] list = _cellCapsules[cellIds[k]];
                    if (pos < list.Length && list[pos] == minIdx)
                    {
                        cursors[k] = pos + 1;
                    }
                }

                if (!ResolveSingleCapsule(_capsules[minIdx], ref candX, ref candY, radius, ref moved))
                {
                    degenerate = true;
                    return false;
                }
            }

            return moved;
        }

        private static bool ResolveSingleCapsule(
            in Capsule cap,
            ref float candX,
            ref float candY,
            float radius,
            ref bool moved)
        {
            ClosestPointOnSegment(candX, candY, cap.Ax, cap.Ay, cap.Bx, cap.By, out float qx, out float qy);
            float nx = candX - qx;
            float ny = candY - qy;
            float d = MathF.Sqrt((nx * nx) + (ny * ny));
            float minD = radius + cap.Radius;
            if (d < minD)
            {
                if (d < MinPushDistanceCu)
                {
                    return false;
                }

                float scale = (minD - d) / d;
                candX += nx * scale;
                candY += ny * scale;
                moved = true;
            }

            return true;
        }

        private bool PenetratesAnyCapsule(float px, float py, float radius, float tolerance)
        {
            int cx0 = CellX(px - radius);
            int cx1 = CellX(px + radius);
            int cy0 = CellY(py - radius);
            int cy1 = CellY(py + radius);

            for (int cy = cy0; cy <= cy1; cy++)
            {
                for (int cx = cx0; cx <= cx1; cx++)
                {
                    int[] list = _cellCapsules[cx + (GridColumns * cy)];
                    for (int i = 0; i < list.Length; i++)
                    {
                        Capsule cap = _capsules[list[i]];
                        ClosestPointOnSegment(px, py, cap.Ax, cap.Ay, cap.Bx, cap.By, out float qx, out float qy);
                        float dx = px - qx;
                        float dy = py - qy;
                        float d = MathF.Sqrt((dx * dx) + (dy * dy));
                        float minD = radius + cap.Radius - tolerance;
                        if (d < minD)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static void CollectRegionPrimitives(RegionData region, List<Capsule> capsules, List<LoopEntry> loops)
        {
            if (region.Occluders != null)
            {
                for (int i = 0; i < region.Occluders.Length; i++)
                {
                    OccluderDef occ = region.Occluders[i];
                    if (occ.HasFootprint)
                    {
                        capsules.Add(occ.Footprint);
                    }
                }
            }

            if (region.Footprints != null)
            {
                for (int i = 0; i < region.Footprints.Length; i++)
                {
                    capsules.Add(region.Footprints[i]);
                }
            }

            if (region.Barriers != null)
            {
                for (int i = 0; i < region.Barriers.Length; i++)
                {
                    BarrierLoop loop = region.Barriers[i];
                    if (loop == null || loop.Xy == null || loop.Xy.Length < 6 || (loop.Xy.Length % 2) != 0)
                    {
                        continue;
                    }

                    float[] xy = loop.Xy;
                    int vertexCount = xy.Length / 2;
                    float minX = xy[0];
                    float maxX = xy[0];
                    float minY = xy[1];
                    float maxY = xy[1];

                    for (int k = 0; k < vertexCount; k++)
                    {
                        int next = (k + 1) % vertexCount;
                        float ax = xy[2 * k];
                        float ay = xy[(2 * k) + 1];
                        float bx = xy[2 * next];
                        float by = xy[(2 * next) + 1];

                        capsules.Add(new Capsule(ax, ay, bx, by, 0f));

                        if (ax < minX)
                        {
                            minX = ax;
                        }

                        if (ax > maxX)
                        {
                            maxX = ax;
                        }

                        if (ay < minY)
                        {
                            minY = ay;
                        }

                        if (ay > maxY)
                        {
                            maxY = ay;
                        }
                    }

                    loops.Add(new LoopEntry(xy, minX, minY, maxX, maxY));
                }
            }
        }

        private static int[][] BuildCapsuleGrid(Capsule[] capsules)
        {
            var buckets = new List<int>[GridCellCount];
            for (int c = 0; c < GridCellCount; c++)
            {
                buckets[c] = new List<int>();
            }

            for (int i = 0; i < capsules.Length; i++)
            {
                Capsule cap = capsules[i];
                float pad = cap.Radius + CellExpansionCu;
                float minX = (cap.Ax < cap.Bx ? cap.Ax : cap.Bx) - pad;
                float maxX = (cap.Ax > cap.Bx ? cap.Ax : cap.Bx) + pad;
                float minY = (cap.Ay < cap.By ? cap.Ay : cap.By) - pad;
                float maxY = (cap.Ay > cap.By ? cap.Ay : cap.By) + pad;

                AddToTouchedCells(buckets, i, minX, minY, maxX, maxY);
            }

            return ConvertBuckets(buckets);
        }

        private static int[][] BuildLoopGrid(LoopEntry[] loops)
        {
            var buckets = new List<int>[GridCellCount];
            for (int c = 0; c < GridCellCount; c++)
            {
                buckets[c] = new List<int>();
            }

            for (int i = 0; i < loops.Length; i++)
            {
                LoopEntry loop = loops[i];
                AddToTouchedCells(
                    buckets,
                    i,
                    loop.MinX - CellExpansionCu,
                    loop.MinY - CellExpansionCu,
                    loop.MaxX + CellExpansionCu,
                    loop.MaxY + CellExpansionCu);
            }

            return ConvertBuckets(buckets);
        }

        private static void AddToTouchedCells(
            List<int>[] buckets,
            int index,
            float minX,
            float minY,
            float maxX,
            float maxY)
        {
            int cx0 = CellX(minX);
            int cx1 = CellX(maxX);
            int cy0 = CellY(minY);
            int cy1 = CellY(maxY);

            for (int cy = cy0; cy <= cy1; cy++)
            {
                for (int cx = cx0; cx <= cx1; cx++)
                {
                    buckets[cx + (GridColumns * cy)].Add(index);
                }
            }
        }

        private static int[][] ConvertBuckets(List<int>[] buckets)
        {
            var result = new int[GridCellCount][];
            for (int c = 0; c < GridCellCount; c++)
            {
                result[c] = buckets[c].ToArray();
            }

            return result;
        }

        private static void ClosestPointOnSegment(
            float px,
            float py,
            float ax,
            float ay,
            float bx,
            float by,
            out float qx,
            out float qy)
        {
            float abx = bx - ax;
            float aby = by - ay;
            float lenSq = (abx * abx) + (aby * aby);
            if (lenSq <= 0f)
            {
                qx = ax;
                qy = ay;
                return;
            }

            float t = (((px - ax) * abx) + ((py - ay) * aby)) / lenSq;
            if (t < 0f)
            {
                t = 0f;
            }
            else if (t > 1f)
            {
                t = 1f;
            }

            qx = ax + (t * abx);
            qy = ay + (t * aby);
        }

        private static int CellX(float x)
        {
            int cx = (int)MathF.Floor((x + WorldScale.WorldHalfWidthCu) / WorldScale.RegionWidthCu);
            return ClampInt(cx, 0, GridColumns - 1);
        }

        private static int CellY(float y)
        {
            int cy = (int)MathF.Floor((y + WorldScale.WorldHalfHeightCu) / WorldScale.RegionHeightCu);
            return ClampInt(cy, 0, GridRows - 1);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min)
            {
                return min;
            }

            return value > max ? max : value;
        }

        private static int ClampInt(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            return value > max ? max : value;
        }

        private readonly struct LoopEntry
        {
            public readonly float[] Xy;
            public readonly float MinX;
            public readonly float MinY;
            public readonly float MaxX;
            public readonly float MaxY;

            public LoopEntry(float[] xy, float minX, float minY, float maxX, float maxY)
            {
                Xy = xy;
                MinX = minX;
                MinY = minY;
                MaxX = maxX;
                MaxY = maxY;
            }
        }
    }
}
