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
            public float zoomDefault = float.NaN;
            public float wheelZoomStep = float.NaN;
            public float keyZoomRatePerSec = float.NaN;
            public float keyPanViewHeightsPerSec = float.NaN;
            public float perimeterMistMarginCu = float.NaN;
        }

        /// <summary>
        /// Loads camera tunables from <c>camera.json</c> inside <paramref name="dataDirectory"/>,
        /// logging one path-free warning and returning <see cref="CameraTunables.Default"/> on any failure.
        /// </summary>
        public static CameraTunables Load(string dataDirectory)
        {
            if (!TryReadConfigText(dataDirectory, out string jsonText, out string readReason))
            {
                return WarnFallback(readReason);
            }

            if (!TryParseConfigDto(jsonText, out CameraConfigDto dto, out string parseReason))
            {
                return WarnFallback(parseReason);
            }

            var fields = new CameraTunablesFields
            {
                SchemaVersion = dto.schemaVersion,
                ZoomMax = dto.zoomMax,
                ZoomDefault = dto.zoomDefault,
                WheelZoomStep = dto.wheelZoomStep,
                KeyZoomRatePerSec = dto.keyZoomRatePerSec,
                KeyPanViewHeightsPerSec = dto.keyPanViewHeightsPerSec,
                PerimeterMistMarginCu = dto.perimeterMistMarginCu,
            };

            if (!CameraTunables.TryCreate(in fields, out CameraTunables tunables, out string validationReason))
            {
                return WarnFallback(validationReason);
            }

            return tunables;
        }

        private static bool TryReadConfigText(string dataDirectory, out string jsonText, out string reason)
        {
            jsonText = null;
            reason = null;

            if (string.IsNullOrWhiteSpace(dataDirectory))
            {
                reason = "missing";
                return false;
            }

            string filePath = Path.Combine(dataDirectory, ConfigFileName);
            try
            {
                if (!File.Exists(filePath))
                {
                    reason = "missing";
                    return false;
                }

                var fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > MaxConfigBytes)
                {
                    reason = "too large";
                    return false;
                }

                jsonText = File.ReadAllText(filePath, Encoding.UTF8);
                return true;
            }
            catch (IOException)
            {
                reason = "unreadable";
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                reason = "unreadable";
                return false;
            }
            catch (SecurityException)
            {
                reason = "unreadable";
                return false;
            }
        }

        private static bool TryParseConfigDto(string jsonText, out CameraConfigDto dto, out string reason)
        {
            dto = null;
            reason = null;

            if (string.IsNullOrWhiteSpace(jsonText))
            {
                reason = "malformed";
                return false;
            }

            try
            {
                dto = JsonUtility.FromJson<CameraConfigDto>(jsonText);
            }
            catch (ArgumentException)
            {
                reason = "malformed";
                return false;
            }

            if (dto == null)
            {
                reason = "malformed";
                return false;
            }

            return true;
        }

        private static CameraTunables WarnFallback(string reason)
        {
            Debug.LogWarning($"camera.json: {reason}; using built-in defaults");
            return CameraTunables.Default;
        }
    }
}
