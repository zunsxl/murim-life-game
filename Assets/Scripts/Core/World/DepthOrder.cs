using System;
using System.Collections.Generic;

namespace Murim.Core.World
{
    /// <summary>
    /// Deterministic ground-contact Y-sort order for derived standing occluders and figures.
    /// </summary>
    public sealed class DepthOrder
    {
        private const int BaseSortOrigin = 8000;
        private const int SortStride = 4;
        private const int EmptyFigureOrder = 7998;

        private readonly float[] _anchorYs;
        private readonly int[][] _regionToSortedIndex;

        public int Count { get; }

        public DepthOrder(WorldData world)
        {
            if (world == null || world.Regions == null || world.Regions.Length == 0)
            {
                _anchorYs = Array.Empty<float>();
                _regionToSortedIndex = Array.Empty<int[]>();
                Count = 0;
                return;
            }

            var entries = new List<Entry>();
            int maxRegionIndex = WorldData.RegionCount - 1;

            for (int r = 0; r < world.Regions.Length; r++)
            {
                RegionData region = world.Regions[r];
                if (region == null || !region.Derived || region.Occluders == null)
                {
                    continue;
                }

                if (region.RegionIndex > maxRegionIndex)
                {
                    maxRegionIndex = region.RegionIndex;
                }

                for (int j = 0; j < region.Occluders.Length; j++)
                {
                    OccluderDef occ = region.Occluders[j];
                    entries.Add(new Entry(occ.AnchorY, occ.AnchorX, region.RegionIndex, j));
                }
            }

            entries.Sort(EntryComparer.Instance);

            Count = entries.Count;
            _anchorYs = new float[Count];
            _regionToSortedIndex = new int[maxRegionIndex + 1][];

            for (int r = 0; r < world.Regions.Length; r++)
            {
                RegionData region = world.Regions[r];
                if (region == null || !region.Derived || region.Occluders == null || region.RegionIndex < 0)
                {
                    continue;
                }

                _regionToSortedIndex[region.RegionIndex] = new int[region.Occluders.Length];
            }

            for (int i = 0; i < Count; i++)
            {
                Entry e = entries[i];
                _anchorYs[i] = e.AnchorY;
                if (e.RegionIndex >= 0 && e.RegionIndex < _regionToSortedIndex.Length)
                {
                    _regionToSortedIndex[e.RegionIndex][e.OccluderIndex] = i;
                }
            }
        }

        public int IndexOf(int regionIndex, int occluderIndex)
        {
            if (regionIndex < 0 || regionIndex >= _regionToSortedIndex.Length)
            {
                return -1;
            }

            int[] map = _regionToSortedIndex[regionIndex];
            if (map == null || occluderIndex < 0 || occluderIndex >= map.Length)
            {
                return -1;
            }

            return map[occluderIndex];
        }

        public int BaseOrder(int sortedIndex)
        {
            return BaseSortOrigin + (SortStride * sortedIndex);
        }

        public int CanopyOrder(int sortedIndex)
        {
            return BaseSortOrigin + (SortStride * sortedIndex) + 1;
        }

        /// <summary>
        /// Computes the sortingOrder for a figure with feet at <paramref name="figureY"/> without allocating.
        /// </summary>
        public int FigureOrder(float figureY)
        {
            if (_anchorYs.Length == 0 || float.IsNaN(figureY))
            {
                return EmptyFigureOrder;
            }

            int lo = 0;
            int hi = _anchorYs.Length;
            while (lo < hi)
            {
                int mid = lo + ((hi - lo) >> 1);
                if (_anchorYs[mid] > figureY)
                {
                    lo = mid + 1;
                }
                else
                {
                    hi = mid;
                }
            }

            return BaseSortOrigin + (SortStride * lo) - 2;
        }

        private readonly struct Entry
        {
            public readonly float AnchorY;
            public readonly float AnchorX;
            public readonly int RegionIndex;
            public readonly int OccluderIndex;

            public Entry(float anchorY, float anchorX, int regionIndex, int occluderIndex)
            {
                AnchorY = anchorY;
                AnchorX = anchorX;
                RegionIndex = regionIndex;
                OccluderIndex = occluderIndex;
            }
        }

        private sealed class EntryComparer : IComparer<Entry>
        {
            public static readonly EntryComparer Instance = new EntryComparer();

            public int Compare(Entry a, Entry b)
            {
                int cmp = b.AnchorY.CompareTo(a.AnchorY);
                if (cmp != 0)
                {
                    return cmp;
                }

                cmp = a.AnchorX.CompareTo(b.AnchorX);
                if (cmp != 0)
                {
                    return cmp;
                }

                cmp = a.RegionIndex.CompareTo(b.RegionIndex);
                if (cmp != 0)
                {
                    return cmp;
                }

                return a.OccluderIndex.CompareTo(b.OccluderIndex);
            }
        }
    }
}
