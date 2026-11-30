using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Murim.Editor
{
    /// <summary>
    /// Enforces the v0.3.0 import contracts (§3.3, §4) for PNG textures under
    /// <c>Assets/Resources/Art/World/</c>, <c>Ground/</c>, and <c>Occluders/</c>.
    /// </summary>
    public sealed class ArtImportPostprocessor : AssetPostprocessor
    {
        private readonly struct FolderProfile
        {
            public string FolderPrefix { get; }
            public TextureImporterType TextureType { get; }
            public bool IsSprite { get; }
            public float PixelsPerUnit { get; }
            public bool AlphaIsTransparency { get; }
            public int MaxTextureSize { get; }

            public FolderProfile(
                string folderPrefix,
                TextureImporterType textureType,
                bool isSprite,
                float pixelsPerUnit,
                bool alphaIsTransparency,
                int maxTextureSize)
            {
                FolderPrefix = folderPrefix;
                TextureType = textureType;
                IsSprite = isSprite;
                PixelsPerUnit = pixelsPerUnit;
                AlphaIsTransparency = alphaIsTransparency;
                MaxTextureSize = maxTextureSize;
            }
        }

        private static readonly FolderProfile[] Profiles =
        {
            new FolderProfile(
                "Assets/Resources/Art/World/",
                TextureImporterType.Sprite,
                true,
                200f,
                false,
                16384),
            new FolderProfile(
                "Assets/Resources/Art/Ground/",
                TextureImporterType.Sprite,
                true,
                320f,
                false,
                8192),
            new FolderProfile(
                "Assets/Resources/Art/Occluders/",
                TextureImporterType.Default,
                false,
                0f,
                true,
                8192),
        };

        private void OnPreprocessTexture()
        {
            string normalizedPath = assetPath.Replace('\\', '/');
            if (!TryGetProfile(normalizedPath, out FolderProfile profile))
            {
                return;
            }

            var importer = assetImporter as TextureImporter;
            if (importer == null)
            {
                return;
            }

            ApplyImporterDefaults(importer, in profile);
            ClearStandaloneOverride(importer);
            SyncLegacyMaxTextureSize(importer, profile.MaxTextureSize);
            ApplyTextureSettings(importer, in profile);
        }

        private static bool TryGetProfile(string normalizedAssetPath, out FolderProfile matched)
        {
            if (normalizedAssetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            {
                for (int i = 0; i < Profiles.Length; i++)
                {
                    if (normalizedAssetPath.StartsWith(Profiles[i].FolderPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        matched = Profiles[i];
                        return true;
                    }
                }
            }

            matched = default;
            return false;
        }

        private static void ApplyImporterDefaults(TextureImporter importer, in FolderProfile profile)
        {
            importer.textureType = profile.TextureType;
            if (profile.IsSprite)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = profile.PixelsPerUnit;
            }

            importer.sRGBTexture = true;
            importer.alphaIsTransparency = profile.AlphaIsTransparency;
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = profile.MaxTextureSize;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.isReadable = false;
            importer.crunchedCompression = false;

            TextureImporterPlatformSettings defaultPlatform = importer.GetDefaultPlatformTextureSettings();
            defaultPlatform.maxTextureSize = profile.MaxTextureSize;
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

        private static void SyncLegacyMaxTextureSize(TextureImporter importer, int maxTextureSize)
        {
            var serializedImporter = new SerializedObject(importer);
            SerializedProperty legacyMaxSizeProp = serializedImporter.FindProperty("m_MaxTextureSize");
            if (legacyMaxSizeProp != null && legacyMaxSizeProp.intValue != maxTextureSize)
            {
                legacyMaxSizeProp.intValue = maxTextureSize;
                serializedImporter.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void ApplyTextureSettings(TextureImporter importer, in FolderProfile profile)
        {
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);

            if (profile.IsSprite)
            {
                settings.spriteMode = (int)SpriteImportMode.Single;
                settings.spritePixelsPerUnit = profile.PixelsPerUnit;
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                settings.spritePivot = new Vector2(0.5f, 0.5f);
                settings.spriteMeshType = SpriteMeshType.FullRect;
            }

            settings.sRGBTexture = true;
            settings.alphaIsTransparency = profile.AlphaIsTransparency;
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
            for (int i = 0; i < BuildScript.RequiredArtFiles.Length; i++)
            {
                string path = BuildScript.RequiredArtFiles[i];
                if (File.Exists(path))
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
            }

            AssetDatabase.SaveAssets();
        }
    }
}
