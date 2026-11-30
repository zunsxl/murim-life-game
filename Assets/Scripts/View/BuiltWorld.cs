using System;
using Murim.Core.World;
using UnityEngine;

namespace Murim.View
{
    /// <summary>
    /// Tracks runtime-created sprites, depth-ordered canopy renderers, and diagnostic counts
    /// produced by <see cref="WorldBuilder.Build"/>.
    /// </summary>
    public sealed class BuiltWorld
    {
        private readonly Sprite[] _createdSprites;
        private readonly OccluderDef[] _sortedOccluders;
        private readonly SpriteRenderer[] _canopyRenderers;

        public DepthOrder DepthOrder { get; }
        public int GroundPlateCount { get; }
        public int BaseSpriteCount { get; }
        public int CanopySpriteCount { get; }
        public int MistSpriteCount { get; }
        public int CreatedSpriteCount => _createdSprites.Length;

        public OccluderDef[] SortedOccluders => _sortedOccluders;
        public SpriteRenderer[] CanopyRenderers => _canopyRenderers;

        public BuiltWorld(
            DepthOrder depthOrder,
            OccluderDef[] sortedOccluders,
            SpriteRenderer[] canopyRenderers,
            Sprite[] createdSprites,
            int groundPlateCount,
            int baseSpriteCount,
            int canopySpriteCount,
            int mistSpriteCount)
        {
            DepthOrder = depthOrder ?? throw new ArgumentNullException(nameof(depthOrder));
            _sortedOccluders = sortedOccluders ?? Array.Empty<OccluderDef>();
            _canopyRenderers = canopyRenderers ?? Array.Empty<SpriteRenderer>();
            _createdSprites = createdSprites ?? Array.Empty<Sprite>();
            GroundPlateCount = groundPlateCount;
            BaseSpriteCount = baseSpriteCount;
            CanopySpriteCount = canopySpriteCount;
            MistSpriteCount = mistSpriteCount;
        }

        /// <summary>
        /// Destroys every runtime-created <see cref="Sprite"/> instance immediately so no objects leak across tests.
        /// </summary>
        public void DestroyCreatedSprites()
        {
            for (int i = 0; i < _createdSprites.Length; i++)
            {
                Sprite sprite = _createdSprites[i];
                if (sprite != null)
                {
                    UnityEngine.Object.DestroyImmediate(sprite);
                    _createdSprites[i] = null;
                }
            }
        }
    }
}
