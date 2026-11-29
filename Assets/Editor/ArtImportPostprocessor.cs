using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Murim.Editor
{
    /// <summary>
    /// Enforces the v0.1.0 Valley sprite import contract (§4.1) for all PNG textures
    /// under <c>Assets/Resources/Art/Valley/</c>.
    /// </summary>
    public sealed class ArtImportPostprocessor : AssetPostprocessor
    {
        private const string ValleyArtFolderPrefix = "Assets/Resources/Art/Valley/";
        private const string BaseTerrainFileName = "art001_base_terrain.png";
        private const float TargetPixelsPerUnit = 200f;
        private const int TargetMaxTextureSize = 4096;

        private void OnPreprocessTexture()
        {
            string normalizedPath = assetPath.Replace('\\', '/');
            if (!IsValleyLayerPng(normalizedPath))
            {
                return;
            }

            var importer = assetImporter as TextureImporter;
            if (importer == null)
            {
                return;
            }

            string fileName = Path.GetFileName(normalizedPath);
            SpriteMeshType meshType = string.Equals(fileName, BaseTerrainFileName, StringComparison.OrdinalIgnoreCase)
                ? SpriteMeshType.FullRect
                : SpriteMeshType.Tight;

            ApplyImporterDefaults(importer);
            SyncLegacyMaxTextureSize(importer);
            ApplySpriteTextureSettings(importer, meshType);
        }

        private static void ApplyImporterDefaults(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = TargetPixelsPerUnit;
            importer.sRGBTexture = true;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = TargetMaxTextureSize;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.isReadable = false;
            importer.crunchedCompression = false;

            TextureImporterPlatformSettings defaultPlatform = importer.GetDefaultPlatformTextureSettings();
            defaultPlatform.maxTextureSize = TargetMaxTextureSize;
            defaultPlatform.textureCompression = TextureImporterCompression.CompressedHQ;
            defaultPlatform.crunchedCompression = false;
            importer.SetPlatformTextureSettings(defaultPlatform);
        }

        private static void SyncLegacyMaxTextureSize(TextureImporter importer)
        {
            var serializedImporter = new SerializedObject(importer);
            SerializedProperty legacyMaxSizeProp = serializedImporter.FindProperty("m_MaxTextureSize");
            if (legacyMaxSizeProp != null && legacyMaxSizeProp.intValue != TargetMaxTextureSize)
            {
                legacyMaxSizeProp.intValue = TargetMaxTextureSize;
                serializedImporter.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void ApplySpriteTextureSettings(TextureImporter importer, SpriteMeshType meshType)
        {
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spritePixelsPerUnit = TargetPixelsPerUnit;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spritePivot = new Vector2(0.5f, 0.5f);
            settings.spriteMeshType = meshType;
            settings.sRGBTexture = true;
            settings.alphaIsTransparency = true;
            settings.mipmapEnabled = true;
            settings.filterMode = FilterMode.Trilinear;
            settings.wrapMode = TextureWrapMode.Clamp;
            settings.wrapModeU = TextureWrapMode.Clamp;
            settings.wrapModeV = TextureWrapMode.Clamp;
            settings.readable = false;
            importer.SetTextureSettings(settings);
        }

        [MenuItem("Murim/Art/Reimport Valley Art")]
        public static void ReimportValleyArt()
        {
            for (int i = 0; i < BuildScript.RequiredValleyLayerFiles.Length; i++)
            {
                string path = ValleyArtFolderPrefix + BuildScript.RequiredValleyLayerFiles[i];
                if (File.Exists(path))
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
            }

            AssetDatabase.SaveAssets();
        }

        private static bool IsValleyLayerPng(string normalizedAssetPath)
        {
            return normalizedAssetPath.StartsWith(ValleyArtFolderPrefix, StringComparison.OrdinalIgnoreCase)
                && normalizedAssetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
        }
    }
}
