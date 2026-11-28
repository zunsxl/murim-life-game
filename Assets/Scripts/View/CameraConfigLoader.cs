using System;
using System.IO;
using System.Security;
using System.Text;
using Murim.Core.Camera;
using UnityEngine;

namespace Murim.View
{
    /// <summary>
    /// Loads and validates <c>camera.json</c> from a data directory with safe fallback to defaults.
    /// </summary>
    public static class CameraConfigLoader
    {
        private const string ConfigFileName = "camera.json";
        private const long MaxConfigBytes = 65536;

        [Serializable]
        private sealed class CameraConfigDto
        {
            public int schemaVersion = 0;
            public float zoomMax = float.NaN;
            public float wheelZoomStep = float.NaN;
            public float keyZoomRatePerSec = float.NaN;
            public float keyPanViewHeightsPerSec = float.NaN;
        }

        /// <summary>
        /// Loads camera tunables from <c>camera.json</c> inside <paramref name="dataDirectory"/>,
        /// logging one path-free warning and returning <see cref="CameraTunables.Default"/> on any failure.
        /// </summary>
        public static CameraTunables Load(string dataDirectory)
        {
            if (string.IsNullOrWhiteSpace(dataDirectory))
            {
                return WarnFallback("missing");
            }

            string filePath = Path.Combine(dataDirectory, ConfigFileName);
            string jsonText;
            try
            {
                if (!File.Exists(filePath))
                {
                    return WarnFallback("missing");
                }

                var fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > MaxConfigBytes)
                {
                    return WarnFallback("too large");
                }

                jsonText = File.ReadAllText(filePath, Encoding.UTF8);
            }
            catch (IOException)
            {
                return WarnFallback("unreadable");
            }
            catch (UnauthorizedAccessException)
            {
                return WarnFallback("unreadable");
            }
            catch (SecurityException)
            {
                return WarnFallback("unreadable");
            }

            if (string.IsNullOrWhiteSpace(jsonText))
            {
                return WarnFallback("malformed");
            }

            CameraConfigDto dto;
            try
            {
                dto = JsonUtility.FromJson<CameraConfigDto>(jsonText);
            }
            catch (ArgumentException)
            {
                return WarnFallback("malformed");
            }

            if (dto == null)
            {
                return WarnFallback("malformed");
            }

            if (!CameraTunables.TryCreate(
                    dto.schemaVersion,
                    dto.zoomMax,
                    dto.wheelZoomStep,
                    dto.keyZoomRatePerSec,
                    dto.keyPanViewHeightsPerSec,
                    out CameraTunables tunables,
                    out string reason))
            {
                return WarnFallback(reason);
            }

            return tunables;
        }

        private static CameraTunables WarnFallback(string reason)
        {
            Debug.LogWarning($"camera.json: {reason}; using built-in defaults");
            return CameraTunables.Default;
        }
    }
}
