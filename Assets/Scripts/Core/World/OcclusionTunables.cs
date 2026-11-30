namespace Murim.Core.World
{
    /// <summary>
    /// Validated canopy fade tuning parameters loaded from occlusion.json or built-in defaults.
    /// </summary>
    public readonly struct OcclusionTunables
    {
        public const int CurrentSchemaVersion = 1;

        public const float DefaultCanopyFadedAlpha = 0.35f;
        public const float MinCanopyFadedAlpha = 0.10f;
        public const float MaxCanopyFadedAlpha = 0.90f;

        public const float DefaultCanopyFadeSeconds = 0.20f;
        public const float MinCanopyFadeSeconds = 0.05f;
        public const float MaxCanopyFadeSeconds = 1.0f;

        public static readonly OcclusionTunables Default = new OcclusionTunables(
            DefaultCanopyFadedAlpha,
            DefaultCanopyFadeSeconds);

        public float CanopyFadedAlpha { get; }
        public float CanopyFadeSeconds { get; }

        private OcclusionTunables(float canopyFadedAlpha, float canopyFadeSeconds)
        {
            CanopyFadedAlpha = canopyFadedAlpha;
            CanopyFadeSeconds = canopyFadeSeconds;
        }

        /// <summary>
        /// Validates schema version and inclusive ranges, returning a failure reason naming the offending field.
        /// </summary>
        public static bool TryCreate(
            int schemaVersion,
            float canopyFadedAlpha,
            float canopyFadeSeconds,
            out OcclusionTunables tunables,
            out string reason)
        {
            if (schemaVersion != CurrentSchemaVersion)
            {
                tunables = default;
                reason = "unsupported schemaVersion";
                return false;
            }

            if (!IsInRange(canopyFadedAlpha, MinCanopyFadedAlpha, MaxCanopyFadedAlpha))
            {
                tunables = default;
                reason = "invalid canopyFadedAlpha";
                return false;
            }

            if (!IsInRange(canopyFadeSeconds, MinCanopyFadeSeconds, MaxCanopyFadeSeconds))
            {
                tunables = default;
                reason = "invalid canopyFadeSeconds";
                return false;
            }

            tunables = new OcclusionTunables(canopyFadedAlpha, canopyFadeSeconds);
            reason = string.Empty;
            return true;
        }

        private static bool IsInRange(float value, float min, float max)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value) && value >= min && value <= max;
        }
    }
}
