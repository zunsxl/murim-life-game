using System;
using Murim.Core.World;
using UnityEngine;

namespace Murim.View
{
    /// <summary>
    /// Loads and validates <c>occlusion.json</c> from a data directory with safe fallback to defaults.
    /// </summary>
    public static class OcclusionConfigLoader
    {
        private const string ConfigFileName = "occlusion.json";

        [Serializable]
        private sealed class OcclusionConfigDto
        {
            public int schemaVersion = 0;
            public float canopyFadedAlpha = float.NaN;
            public float canopyFadeSeconds = float.NaN;
        }

        /// <summary>
        /// Loads occlusion tunables from <c>occlusion.json</c> inside <paramref name="dataDirectory"/>,
        /// logging one path-free warning and returning <see cref="OcclusionTunables.Default"/> on any failure.
        /// </summary>
        public static OcclusionTunables Load(string dataDirectory)
        {
            if (!JsonConfigFile.TryReadText(dataDirectory, ConfigFileName, out string jsonText, out string readReason))
            {
                return WarnFallback(readReason);
            }

            if (!JsonConfigFile.TryParse(jsonText, out OcclusionConfigDto dto, out string parseReason))
            {
                return WarnFallback(parseReason);
            }

            if (!OcclusionTunables.TryCreate(
                    dto.schemaVersion,
                    dto.canopyFadedAlpha,
                    dto.canopyFadeSeconds,
                    out OcclusionTunables tunables,
                    out string validationReason))
            {
                return WarnFallback(validationReason);
            }

            return tunables;
        }

        private static OcclusionTunables WarnFallback(string reason)
        {
            Debug.LogWarning($"occlusion.json: {reason}; using built-in defaults");
            return OcclusionTunables.Default;
        }
    }
}
