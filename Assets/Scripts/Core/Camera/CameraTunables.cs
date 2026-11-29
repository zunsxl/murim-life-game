namespace Murim.Core.Camera
{
    /// <summary>
    /// Validated camera tuning parameters loaded from camera.json or built-in defaults.
    /// </summary>
    public readonly struct CameraTunables
    {
        public const int CurrentSchemaVersion = 2;

        public const float DefaultZoomMax = 2.0f;
        public const float MinZoomMax = 1.0f;
        public const float MaxZoomMax = 4.0f;

        public const float DefaultWheelZoomStep = 1.10f;
        public const float MinWheelZoomStep = 1.01f;
        public const float MaxWheelZoomStep = 2.0f;

        public const float DefaultKeyZoomRatePerSec = 1.0f;
        public const float MinKeyZoomRatePerSec = 0.1f;
        public const float MaxKeyZoomRatePerSec = 5.0f;

        public const float DefaultKeyPanViewHeightsPerSec = 0.8f;
        public const float MinKeyPanViewHeightsPerSec = 0.1f;
        public const float MaxKeyPanViewHeightsPerSec = 5.0f;

        public const float DefaultPerimeterMistMarginCu = 120.0f;
        public const float MinPerimeterMistMarginCu = 40.0f;
        public const float MaxPerimeterMistMarginCu = 140.0f;

        public static readonly CameraTunables Default = new CameraTunables(
            DefaultZoomMax,
            DefaultWheelZoomStep,
            DefaultKeyZoomRatePerSec,
            DefaultKeyPanViewHeightsPerSec,
            DefaultPerimeterMistMarginCu);

        public float ZoomMax { get; }
        public float WheelZoomStep { get; }
        public float KeyZoomRatePerSec { get; }
        public float KeyPanViewHeightsPerSec { get; }
        public float PerimeterMistMarginCu { get; }

        private CameraTunables(
            float zoomMax,
            float wheelZoomStep,
            float keyZoomRatePerSec,
            float keyPanViewHeightsPerSec,
            float perimeterMistMarginCu)
        {
            ZoomMax = zoomMax;
            WheelZoomStep = wheelZoomStep;
            KeyZoomRatePerSec = keyZoomRatePerSec;
            KeyPanViewHeightsPerSec = keyPanViewHeightsPerSec;
            PerimeterMistMarginCu = perimeterMistMarginCu;
        }

        /// <summary>
        /// Validates schema version and inclusive ranges, returning a failure reason naming the offending field.
        /// </summary>
        public static bool TryCreate(
            int schemaVersion,
            float zoomMax,
            float wheelZoomStep,
            float keyZoomRatePerSec,
            float keyPanViewHeightsPerSec,
            float perimeterMistMarginCu,
            out CameraTunables tunables,
            out string reason)
        {
            if (schemaVersion != 1 && schemaVersion != CurrentSchemaVersion)
            {
                tunables = default;
                reason = "unsupported schemaVersion";
                return false;
            }

            if (!TryValidateBaseFields(zoomMax, wheelZoomStep, keyZoomRatePerSec, keyPanViewHeightsPerSec, out reason))
            {
                tunables = default;
                return false;
            }

            // v0.1.0 schemaVersion 1 ignores perimeterMistMarginCu and defaults to 120.0f.
            float resolvedMargin = schemaVersion == 1 ? DefaultPerimeterMistMarginCu : perimeterMistMarginCu;
            if (schemaVersion == CurrentSchemaVersion &&
                !IsInRange(resolvedMargin, MinPerimeterMistMarginCu, MaxPerimeterMistMarginCu))
            {
                tunables = default;
                reason = "invalid perimeterMistMarginCu";
                return false;
            }

            tunables = new CameraTunables(
                zoomMax,
                wheelZoomStep,
                keyZoomRatePerSec,
                keyPanViewHeightsPerSec,
                resolvedMargin);
            reason = string.Empty;
            return true;
        }

        private static bool TryValidateBaseFields(
            float zoomMax,
            float wheelZoomStep,
            float keyZoomRatePerSec,
            float keyPanViewHeightsPerSec,
            out string reason)
        {
            if (!IsInRange(zoomMax, MinZoomMax, MaxZoomMax))
            {
                reason = "invalid zoomMax";
                return false;
            }

            if (!IsInRange(wheelZoomStep, MinWheelZoomStep, MaxWheelZoomStep))
            {
                reason = "invalid wheelZoomStep";
                return false;
            }

            if (!IsInRange(keyZoomRatePerSec, MinKeyZoomRatePerSec, MaxKeyZoomRatePerSec))
            {
                reason = "invalid keyZoomRatePerSec";
                return false;
            }

            if (!IsInRange(keyPanViewHeightsPerSec, MinKeyPanViewHeightsPerSec, MaxKeyPanViewHeightsPerSec))
            {
                reason = "invalid keyPanViewHeightsPerSec";
                return false;
            }

            reason = string.Empty;
            return true;
        }

        private static bool IsInRange(float value, float min, float max)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value) && value >= min && value <= max;
        }
    }
}
