namespace Murim.Core.World
{
    /// <summary>
    /// Pure deterministic canopy obstruction test and alpha stepping rules.
    /// </summary>
    public static class CanopyFadeRules
    {
        private const float MaxDeltaSeconds = 0.1f;

        /// <summary>
        /// Returns true when <paramref name="occ"/> is a fading canopy north-blocking a figure at (<paramref name="fx"/>, <paramref name="fy"/>).
        /// </summary>
        public static bool Obstructs(in OccluderDef occ, float fx, float fy)
        {
            if (float.IsNaN(fx) || float.IsInfinity(fx) || float.IsNaN(fy) || float.IsInfinity(fy))
            {
                return false;
            }

            if (occ.Mode != OcclusionMode.Fade || fy < occ.AnchorY)
            {
                return false;
            }

            float halfWidth = WorldScale.FigureBodyWidthCu * 0.5f;
            var figureBox = new RectCu(fx - halfWidth, fy, fx + halfWidth, fy + WorldScale.AdultHeightCu);
            RectCu fadeRect = occ.FadeRect;
            return figureBox.Intersects(in fadeRect);
        }

        /// <summary>
        /// Advances canopy alpha toward <see cref="OcclusionTunables.CanopyFadedAlpha"/> when obstructed or 1.0 when clear.
        /// </summary>
        public static float Step(float alpha, bool obstructs, float dt, in OcclusionTunables t)
        {
            float clampedDt = SanitizeDeltaSeconds(dt);
            float safeAlpha = (float.IsNaN(alpha) || float.IsInfinity(alpha)) ? 1f : alpha;
            float target = obstructs ? t.CanopyFadedAlpha : 1f;

            if (clampedDt <= 0f)
            {
                return safeAlpha;
            }

            if (t.CanopyFadeSeconds <= 0f)
            {
                return target;
            }

            float maxDelta = ((1f - t.CanopyFadedAlpha) / t.CanopyFadeSeconds) * clampedDt;
            if (safeAlpha > target)
            {
                float next = safeAlpha - maxDelta;
                return next < target ? target : next;
            }

            if (safeAlpha < target)
            {
                float next = safeAlpha + maxDelta;
                return next > target ? target : next;
            }

            return target;
        }

        private static float SanitizeDeltaSeconds(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return 0f;
            }

            if (value < 0f)
            {
                return 0f;
            }

            return value > MaxDeltaSeconds ? MaxDeltaSeconds : value;
        }
    }
}
