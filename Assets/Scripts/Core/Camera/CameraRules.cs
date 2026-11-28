namespace Murim.Core.Camera
{
    /// <summary>
    /// Pure deterministic camera step rules for pan, zoom, clamp, and exact framing reset.
    /// </summary>
    public static class CameraRules
    {
        private const float MaxDeltaSeconds = 0.1f;
        private const int MaxWheelDetentsPerFrame = 20;
        private const float DiagonalPanScale = 0.70710678f;

        /// <summary>
        /// Advances <paramref name="state"/> by one frame according to <paramref name="input"/> and <paramref name="tunables"/>.
        /// </summary>
        public static ViewState Step(in ViewState state, in CameraInput input, in CameraTunables tunables)
        {
            // Step 1: Sanitize inputs.
            float dt = SanitizeDeltaSeconds(input.DeltaSeconds);
            float dragDeltaU = SanitizeFiniteOrZero(input.DragDeltaU);
            float dragDeltaV = SanitizeFiniteOrZero(input.DragDeltaV);
            float cursorU = SanitizeCursor(input.CursorU);
            float cursorV = SanitizeCursor(input.CursorV);
            int detents = ClampInt(input.WheelDetents, -MaxWheelDetentsPerFrame, MaxWheelDetentsPerFrame);

            // Step 2: Reset takes precedence over all other input this frame.
            if (input.ResetPressed)
            {
                return ViewState.Default;
            }

            float centerX = state.CenterX;
            float centerY = state.CenterY;
            float zoom = state.Zoom;

            // Step 3: Wheel zoom toward the cursor.
            if (detents != 0)
            {
                float zoomFactor = PowInt(tunables.WheelZoomStep, detents);
                float nextZoom = Clamp(zoom * zoomFactor, 1f, tunables.ZoomMax);
                if (nextZoom != zoom)
                {
                    float anchorX = centerX + ((cursorU - 0.5f) * ReferenceCanvas.Width / zoom);
                    float anchorY = centerY + ((cursorV - 0.5f) * ReferenceCanvas.Height / zoom);
                    float ratio = zoom / nextZoom;
                    centerX = anchorX + ((centerX - anchorX) * ratio);
                    centerY = anchorY + ((centerY - anchorY) * ratio);
                    zoom = nextZoom;
                }
            }

            // Step 4: Keyboard zoom toward the view center.
            int zoomDir = (input.ZoomInHeld ? 1 : 0) - (input.ZoomOutHeld ? 1 : 0);
            if (zoomDir != 0 && dt > 0f)
            {
                zoom = Clamp(zoom * (1f + (zoomDir * tunables.KeyZoomRatePerSec * dt)), 1f, tunables.ZoomMax);
            }

            // Step 5: Pan (mouse drag overrides keyboard pan even with zero delta).
            if (input.DragHeld)
            {
                if (dragDeltaU != 0f)
                {
                    centerX -= dragDeltaU * ReferenceCanvas.Width / zoom;
                }

                if (dragDeltaV != 0f)
                {
                    centerY -= dragDeltaV * ReferenceCanvas.Height / zoom;
                }
            }
            else if (dt > 0f)
            {
                float axisX = (input.PanRight ? 1f : 0f) - (input.PanLeft ? 1f : 0f);
                float axisY = (input.PanUp ? 1f : 0f) - (input.PanDown ? 1f : 0f);
                if (axisX != 0f || axisY != 0f)
                {
                    if (axisX != 0f && axisY != 0f)
                    {
                        axisX *= DiagonalPanScale;
                        axisY *= DiagonalPanScale;
                    }

                    float distance = tunables.KeyPanViewHeightsPerSec * (ReferenceCanvas.Height / zoom) * dt;
                    centerX += axisX * distance;
                    centerY += axisY * distance;
                }
            }

            // Step 6: Clamp center inside reference bounds for current zoom.
            float maxOffsetX = ReferenceCanvas.HalfWidth * (1f - (1f / zoom));
            float maxOffsetY = ReferenceCanvas.HalfHeight * (1f - (1f / zoom));
            centerX = Clamp(centerX, -maxOffsetX, maxOffsetX);
            centerY = Clamp(centerY, -maxOffsetY, maxOffsetY);

            return new ViewState(centerX, centerY, zoom);
        }

        private static float SanitizeDeltaSeconds(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return 0f;
            }

            return Clamp(value, 0f, MaxDeltaSeconds);
        }

        private static float SanitizeFiniteOrZero(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return 0f;
            }

            return value;
        }

        private static float SanitizeCursor(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return 0.5f;
            }

            return Clamp(value, 0f, 1f);
        }

        private static float PowInt(float baseValue, int exponent)
        {
            float result = 1f;
            if (exponent > 0)
            {
                for (int i = 0; i < exponent; i++)
                {
                    result *= baseValue;
                }
            }
            else
            {
                for (int i = 0; i < -exponent; i++)
                {
                    result /= baseValue;
                }
            }

            return result;
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        private static int ClampInt(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }
    }
}
