using System;
using UnityEngine;

namespace Murim.View
{
    /// <summary>
    /// Immutable asset-loading delegates for sprites and occluder atlas textures.
    /// </summary>
    public sealed class ArtLoader
    {
        public static ArtLoader FromResources { get; } = new ArtLoader(
            Resources.Load<Sprite>,
            Resources.Load<Texture2D>);

        public Func<string, Sprite> LoadSprite { get; }
        public Func<string, Texture2D> LoadTexture { get; }

        public ArtLoader(Func<string, Sprite> loadSprite, Func<string, Texture2D> loadTexture)
        {
            LoadSprite = loadSprite ?? throw new ArgumentNullException(nameof(loadSprite));
            LoadTexture = loadTexture ?? throw new ArgumentNullException(nameof(loadTexture));
        }
    }
}
