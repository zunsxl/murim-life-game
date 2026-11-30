using System;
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
            if (!JsonConfigFile.TryReadText(dataDirectory, ConfigFileName, out string jsonText, out string readReason))
            {
                return WarnFallback(readReason);
            }

            if (!JsonConfigFile.TryParse(jsonText, out CameraConfigDto dto, out string parseReason))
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

        private static CameraTunables WarnFallback(string reason)
        {
            Debug.LogWarning($"camera.json: {reason}; using built-in defaults");
            return CameraTunables.Default;
        }
    }
}
