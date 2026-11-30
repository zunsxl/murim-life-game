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
            // Reset takes precedence over all other input this frame.
            if (input.ResetPressed)
            {
                return tunables.LaunchView;
            }

            float dt = SanitizeDeltaSeconds(input.DeltaSeconds);
            ViewState next = ApplyWheelZoom(state, input, tunables);
            next = ApplyKeyboardZoom(next, input, tunables, dt);
            next = ApplyPan(next, input, tunables, dt);
            return Clamp(in next, in tunables);
        }

        /// <summary>
        /// Sanitizes and clamps <paramref name="state"/> to valid zoom and 3x3 perimeter bounds.
        /// </summary>
        public static ViewState Clamp(in ViewState state, in CameraTunables tunables)
        {
            float zoom = float.IsNaN(state.Zoom) || float.IsInfinity(state.Zoom)
                ? tunables.ZoomDefault
                : state.Zoom;
            zoom = ClampFloat(zoom, 1f, tunables.ZoomMax);

            float centerX = SanitizeFiniteOrZero(state.CenterX);
            float centerY = SanitizeFiniteOrZero(state.CenterY);

            WorldBounds.ComputeMaxCenterOffset(
                zoom,
                tunables.PerimeterMistMarginCu,
                out float maxOffsetX,
                out float maxOffsetY);

            centerX = ClampFloat(centerX, -maxOffsetX, maxOffsetX);
            centerY = ClampFloat(centerY, -maxOffsetY, maxOffsetY);
            return new ViewState(centerX, centerY, zoom);
        }

        private static ViewState ApplyWheelZoom(in ViewState state, in CameraInput input, in CameraTunables tunables)
        {
            int detents = ClampInt(input.WheelDetents, -MaxWheelDetentsPerFrame, MaxWheelDetentsPerFrame);
            if (detents == 0)
            {
                return state;
            }

            float zoom = state.Zoom;
            float zoomFactor = PowInt(tunables.WheelZoomStep, detents);
            float nextZoom = ClampFloat(zoom * zoomFactor, 1f, tunables.ZoomMax);
            if (nextZoom == zoom)
            {
                return state;
            }

            float cursorU = SanitizeCursor(input.CursorU);
            float cursorV = SanitizeCursor(input.CursorV);
            float anchorX = state.CenterX + ((cursorU - 0.5f) * ReferenceCanvas.Width / zoom);
            float anchorY = state.CenterY + ((cursorV - 0.5f) * ReferenceCanvas.Height / zoom);
            float ratio = zoom / nextZoom;
            float centerX = anchorX + ((state.CenterX - anchorX) * ratio);
            float centerY = anchorY + ((state.CenterY - anchorY) * ratio);
            return new ViewState(centerX, centerY, nextZoom);
        }

        private static ViewState ApplyKeyboardZoom(
            in ViewState state,
            in CameraInput input,
            in CameraTunables tunables,
            float dt)
        {
            int zoomDir = (input.ZoomInHeld ? 1 : 0) - (input.ZoomOutHeld ? 1 : 0);
            if (zoomDir == 0 || dt <= 0f)
            {
                return state;
            }

            float nextZoom = ClampFloat(
                state.Zoom * (1f + (zoomDir * tunables.KeyZoomRatePerSec * dt)),
                1f,
                tunables.ZoomMax);
            return new ViewState(state.CenterX, state.CenterY, nextZoom);
        }

        private static ViewState ApplyPan(
            in ViewState state,
            in CameraInput input,
            in CameraTunables tunables,
            float dt)
        {
            // Mouse drag overrides keyboard pan even with zero delta.
            if (input.DragHeld)
            {
                return ApplyDragPan(state, input);
            }

            if (dt <= 0f)
            {
                return state;
            }

            return ApplyKeyboardPan(state, input, tunables, dt);
        }

        private static ViewState ApplyDragPan(in ViewState state, in CameraInput input)
        {
            float dragDeltaU = SanitizeFiniteOrZero(input.DragDeltaU);
            float dragDeltaV = SanitizeFiniteOrZero(input.DragDeltaV);
            float centerX = state.CenterX;
            float centerY = state.CenterY;

            if (dragDeltaU != 0f)
            {
                centerX -= dragDeltaU * ReferenceCanvas.Width / state.Zoom;
            }

            if (dragDeltaV != 0f)
            {
                centerY -= dragDeltaV * ReferenceCanvas.Height / state.Zoom;
            }

            return new ViewState(centerX, centerY, state.Zoom);
        }

        private static ViewState ApplyKeyboardPan(
            in ViewState state,
            in CameraInput input,
            in CameraTunables tunables,
            float dt)
        {
            float axisX = (input.PanRight ? 1f : 0f) - (input.PanLeft ? 1f : 0f);
            float axisY = (input.PanUp ? 1f : 0f) - (input.PanDown ? 1f : 0f);
            if (axisX == 0f && axisY == 0f)
            {
                return state;
            }

            if (axisX != 0f && axisY != 0f)
            {
                axisX *= DiagonalPanScale;
                axisY *= DiagonalPanScale;
            }

            float distance = tunables.KeyPanViewHeightsPerSec * (ReferenceCanvas.Height / state.Zoom) * dt;
            float centerX = state.CenterX + (axisX * distance);
            float centerY = state.CenterY + (axisY * distance);
            return new ViewState(centerX, centerY, state.Zoom);
        }

        private static float SanitizeDeltaSeconds(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return 0f;
            }

            return ClampFloat(value, 0f, MaxDeltaSeconds);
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

            return ClampFloat(value, 0f, 1f);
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

        private static float ClampFloat(float value, float min, float max)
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
