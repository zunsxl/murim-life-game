using System;
using System.Collections.Generic;
using Murim.Core.Camera;
using Murim.Core.World;
using UnityEngine;

namespace Murim.View
{
    /// <summary>
    /// Instantiates derived regional ground plates, depth-sorted occluder cutouts,
    /// and the eight exterior perimeter mist sprites under a scene root transform.
    /// </summary>
    public static class WorldBuilder
    {
        private const int DefaultLayerIndex = 0;
        private const string UnlitMaterialResourcePath = "Materials/ValleySpriteUnlit";
        private const string GroundArtResourcePrefix = "Art/Ground/";
        private const string OccluderArtResourcePrefix = "Art/Occluders/";
        private const string WorldArtResourcePrefix = "Art/World/";

        /// <summary>
        /// Builds all derived ground plates, extracted occluders, and exterior mist sprites under <paramref name="root"/>.
        /// </summary>
        public static BuiltWorld Build(Transform root, WorldData data, ArtLoader art)
        {
            if (root == null)
            {
                throw new ArgumentNullException(nameof(root));
            }

            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (art == null)
            {
                throw new ArgumentNullException(nameof(art));
            }

            Material sharedMaterial = Resources.Load<Material>(UnlitMaterialResourcePath);
            var depthOrder = new DepthOrder(data);
            var sortedOccluders = new OccluderDef[depthOrder.Count];
            var canopyRenderers = new SpriteRenderer[depthOrder.Count];
            var createdSprites = new List<Sprite>();
            var missingLogged = new HashSet<string>(StringComparer.Ordinal);

            int groundPlateCount = 0;
            int baseSpriteCount = 0;
            int canopySpriteCount = 0;

            if (data.Regions != null)
            {
                for (int r = 0; r < data.Regions.Length; r++)
                {
                    RegionData region = data.Regions[r];
                    if (region == null || !region.Derived)
                    {
                        continue;
                    }

                    if (SpawnGroundPlate(root, region, art, sharedMaterial, missingLogged))
                    {
                        groundPlateCount++;
                    }

                    SpawnRegionOccluders(
                        root,
                        region,
                        art,
                        sharedMaterial,
                        depthOrder,
                        sortedOccluders,
                        canopyRenderers,
                        createdSprites,
                        missingLogged,
                        ref baseSpriteCount,
                        ref canopySpriteCount);
                }
            }

            int mistSpriteCount = SpawnMistSprites(root, art, sharedMaterial, missingLogged);

            return new BuiltWorld(
                depthOrder,
                sortedOccluders,
                canopyRenderers,
                createdSprites.ToArray(),
                groundPlateCount,
                baseSpriteCount,
                canopySpriteCount,
                mistSpriteCount);
        }

        private static bool SpawnGroundPlate(
            Transform root,
            RegionData region,
            ArtLoader art,
            Material sharedMaterial,
            HashSet<string> missingLogged)
        {
            Sprite groundSprite = art.LoadSprite(GroundArtResourcePrefix + region.GroundResource);
            if (groundSprite == null)
            {
                LogMissingOnce(missingLogged, region.GroundResource);
                return false;
            }

            RectCu rect = WorldData.RegionRect(region.RegionIndex);
            float centerXWu = (rect.MinX + rect.MaxX) * 0.5f / ReferenceCanvas.PixelsPerWorldUnit;
            float centerYWu = (rect.MinY + rect.MaxY) * 0.5f / ReferenceCanvas.PixelsPerWorldUnit;

            CreateSpriteRendererObject(
                root,
                region.GroundResource,
                new Vector3(centerXWu, centerYWu, 0f),
                groundSprite,
                sharedMaterial,
                0);
            return true;
        }

        private static void SpawnRegionOccluders(
            Transform root,
            RegionData region,
            ArtLoader art,
            Material sharedMaterial,
            DepthOrder depthOrder,
            OccluderDef[] sortedOccluders,
            SpriteRenderer[] canopyRenderers,
            List<Sprite> createdSprites,
            HashSet<string> missingLogged,
            ref int baseCount,
            ref int canopyCount)
        {
            if (region.Occluders == null || region.Occluders.Length == 0)
            {
                return;
            }

            Texture2D atlasTex = art.LoadTexture(OccluderArtResourcePrefix + region.OccluderAtlasResource);
            if (atlasTex == null)
            {
                LogMissingOnce(missingLogged, region.OccluderAtlasResource);
                return;
            }

            for (int j = 0; j < region.Occluders.Length; j++)
            {
                OccluderDef occ = region.Occluders[j];
                int sortedIndex = depthOrder.IndexOf(region.RegionIndex, j);
                if (sortedIndex < 0)
                {
                    continue;
                }

                sortedOccluders[sortedIndex] = occ;

                AtlasCutout baseCutout = occ.BaseCutout;
                Sprite baseSprite = CreateCutoutSprite(atlasTex, in baseCutout, occ.Id + "_base");
                createdSprites.Add(baseSprite);

                string baseName = occ.HasCanopy ? occ.Id + "_base" : occ.Id;
                CreateSpriteRendererObject(
                    root,
                    baseName,
                    CutoutWorldPosition(in baseCutout),
                    baseSprite,
                    sharedMaterial,
                    depthOrder.BaseOrder(sortedIndex));
                baseCount++;

                if (!occ.HasCanopy)
                {
                    continue;
                }

                AtlasCutout canopyCutout = occ.CanopyCutout;
                Sprite canopySprite = CreateCutoutSprite(atlasTex, in canopyCutout, occ.Id + "_canopy");
                createdSprites.Add(canopySprite);

                SpriteRenderer canopyRenderer = CreateSpriteRendererObject(
                    root,
                    occ.Id + "_canopy",
                    CutoutWorldPosition(in canopyCutout),
                    canopySprite,
                    sharedMaterial,
                    depthOrder.CanopyOrder(sortedIndex));
                canopyRenderers[sortedIndex] = canopyRenderer;
                canopyCount++;
            }
        }

        private static int SpawnMistSprites(
            Transform root,
            ArtLoader art,
            Material sharedMaterial,
            HashSet<string> missingLogged)
        {
            int count = 0;
            for (int i = 0; i < WorldMapTable.Entries.Length; i++)
            {
                WorldSpriteEntry entry = WorldMapTable.Entries[i];
                Sprite mistSprite = art.LoadSprite(WorldArtResourcePrefix + entry.ResourceName);
                if (mistSprite == null)
                {
                    LogMissingOnce(missingLogged, entry.ResourceName);
                    continue;
                }

                CreateSpriteRendererObject(
                    root,
                    entry.ResourceName,
                    new Vector3(entry.CenterXWu, entry.CenterYWu, 0f),
                    mistSprite,
                    sharedMaterial,
                    entry.SortingOrder);
                count++;
            }

            return count;
        }

        private static Sprite CreateCutoutSprite(Texture2D atlasTex, in AtlasCutout cutout, string spriteName)
        {
            Sprite sprite = Sprite.Create(
                atlasTex,
                new Rect(cutout.AtlasX, cutout.AtlasY, cutout.WidthPx, cutout.HeightPx),
                Vector2.zero,
                WorldScale.PixelsPerWorldUnit,
                0,
                SpriteMeshType.FullRect);
            sprite.name = spriteName;
            return sprite;
        }

        private static Vector3 CutoutWorldPosition(in AtlasCutout cutout)
        {
            return new Vector3(
                cutout.WorldMinX / ReferenceCanvas.PixelsPerWorldUnit,
                cutout.WorldMinY / ReferenceCanvas.PixelsPerWorldUnit,
                0f);
        }

        private static SpriteRenderer CreateSpriteRendererObject(
            Transform parent,
            string objectName,
            Vector3 localPosition,
            Sprite sprite,
            Material sharedMaterial,
            int sortingOrder)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            go.layer = DefaultLayerIndex;

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = sharedMaterial;
            renderer.color = Color.white;
            renderer.sortingLayerID = 0;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static void LogMissingOnce(HashSet<string> missingLogged, string resourceName)
        {
            if (missingLogged.Add(resourceName))
            {
                Debug.LogWarning($"World art missing: {resourceName}");
            }
        }
    }
}
