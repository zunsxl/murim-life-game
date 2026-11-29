namespace Murim.Core.Camera
{
    /// <summary>
    /// Validated camera tuning parameters loaded from camera.json or built-in defaults.
    /// </summary>
    public readonly struct CameraTunables
    {
        public const int CurrentSchemaVersion = 1;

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

        public static readonly CameraTunables Default = new CameraTunables(
            DefaultZoomMax,
            DefaultWheelZoomStep,
            DefaultKeyZoomRatePerSec,
            DefaultKeyPanViewHeightsPerSec);

        public float ZoomMax { get; }
        public float WheelZoomStep { get; }
        public float KeyZoomRatePerSec { get; }
        public float KeyPanViewHeightsPerSec { get; }

        private CameraTunables(
            float zoomMax,
            float wheelZoomStep,
            float keyZoomRatePerSec,
            float keyPanViewHeightsPerSec)
        {
            ZoomMax = zoomMax;
            WheelZoomStep = wheelZoomStep;
            KeyZoomRatePerSec = keyZoomRatePerSec;
            KeyPanViewHeightsPerSec = keyPanViewHeightsPerSec;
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
            out CameraTunables tunables,
            out string reason)
        {
            if (schemaVersion != CurrentSchemaVersion)
            {
                tunables = default;
                reason = "unsupported schemaVersion";
                return false;
            }

            if (!IsInRange(zoomMax, MinZoomMax, MaxZoomMax))
            {
                tunables = default;
                reason = "invalid zoomMax";
                return false;
            }

            if (!IsInRange(wheelZoomStep, MinWheelZoomStep, MaxWheelZoomStep))
            {
                tunables = default;
                reason = "invalid wheelZoomStep";
                return false;
            }

            if (!IsInRange(keyZoomRatePerSec, MinKeyZoomRatePerSec, MaxKeyZoomRatePerSec))
            {
                tunables = default;
                reason = "invalid keyZoomRatePerSec";
                return false;
            }

            if (!IsInRange(keyPanViewHeightsPerSec, MinKeyPanViewHeightsPerSec, MaxKeyPanViewHeightsPerSec))
            {
                tunables = default;
                reason = "invalid keyPanViewHeightsPerSec";
                return false;
            }

            tunables = new CameraTunables(zoomMax, wheelZoomStep, keyZoomRatePerSec, keyPanViewHeightsPerSec);
            reason = string.Empty;
            return true;
        }

        private static bool IsInRange(float value, float min, float max)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value) && value >= min && value <= max;
        }
    }
}
