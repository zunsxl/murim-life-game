using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Murim.Editor
{
    /// <summary>
    /// Enforces the v0.2.0 World sprite import contract (§4.1) for all PNG textures
    /// under <c>Assets/Resources/Art/World/</c>.
    /// </summary>
    public sealed class ArtImportPostprocessor : AssetPostprocessor
    {
        private const string WorldArtFolderPrefix = "Assets/Resources/Art/World/";
        private const float TargetPixelsPerUnit = 200f;
        private const int TargetMaxTextureSize = 16384;

        private void OnPreprocessTexture()
        {
            string normalizedPath = assetPath.Replace('\\', '/');
            if (!IsWorldTilePng(normalizedPath))
            {
                return;
            }

            var importer = assetImporter as TextureImporter;
            if (importer == null)
            {
                return;
            }

            ApplyImporterDefaults(importer);
            ClearStandaloneOverride(importer);
            SyncLegacyMaxTextureSize(importer);
            ApplySpriteTextureSettings(importer);
        }

        private static void ApplyImporterDefaults(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = TargetPixelsPerUnit;
            importer.sRGBTexture = true;
            importer.alphaIsTransparency = false;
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

        private static void ClearStandaloneOverride(TextureImporter importer)
        {
            TextureImporterPlatformSettings standalone = importer.GetPlatformTextureSettings("Standalone");
            if (standalone.overridden)
            {
                standalone.overridden = false;
                importer.SetPlatformTextureSettings(standalone);
            }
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

        private static void ApplySpriteTextureSettings(TextureImporter importer)
        {
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spritePixelsPerUnit = TargetPixelsPerUnit;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spritePivot = new Vector2(0.5f, 0.5f);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.sRGBTexture = true;
            settings.alphaIsTransparency = false;
            settings.mipmapEnabled = true;
            settings.filterMode = FilterMode.Trilinear;
            settings.wrapMode = TextureWrapMode.Clamp;
            settings.wrapModeU = TextureWrapMode.Clamp;
            settings.wrapModeV = TextureWrapMode.Clamp;
            settings.readable = false;
            importer.SetTextureSettings(settings);
        }

        [MenuItem("Murim/Art/Reimport World Art")]
        public static void ReimportWorldArt()
        {
            for (int i = 0; i < BuildScript.RequiredWorldTileFiles.Length; i++)
            {
                string path = WorldArtFolderPrefix + BuildScript.RequiredWorldTileFiles[i];
                if (File.Exists(path))
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
            }

            AssetDatabase.SaveAssets();
        }

        private static bool IsWorldTilePng(string normalizedAssetPath)
        {
            return normalizedAssetPath.StartsWith(WorldArtFolderPrefix, StringComparison.OrdinalIgnoreCase)
                && normalizedAssetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
        }
    }
}
