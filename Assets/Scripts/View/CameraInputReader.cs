using Murim.Core.Camera;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Murim.View
{
    /// <summary>
    /// Polls <see cref="Keyboard.current"/> and <see cref="Mouse.current"/> each frame without allocations
    /// and populates a viewport-normalized <see cref="CameraInput"/>.
    /// </summary>
    public sealed class CameraInputReader
    {
        private bool _dragActive;
        private Vector2 _lastMousePosition;
        private float _wheelRemainder;

        /// <summary>
        /// Reads current keyboard and mouse state into <paramref name="input"/>.
        /// Clears drag and wheel accumulator state when unfocused, empty viewport, or devices are absent.
        /// </summary>
        public void Read(bool focused, RectInt viewportPx, float unscaledDeltaTime, out CameraInput input)
        {
            input = default;

            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (!focused || viewportPx.width <= 0 || viewportPx.height <= 0 || keyboard == null || mouse == null)
            {
                _dragActive = false;
                _wheelRemainder = 0f;
                return;
            }

            input.DeltaSeconds = unscaledDeltaTime;

            input.PanUp = keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed;
            input.PanDown = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed;
            input.PanLeft = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
            input.PanRight = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;

            input.ZoomInHeld = keyboard.equalsKey.isPressed || keyboard.numpadPlusKey.isPressed;
            input.ZoomOutHeld = keyboard.minusKey.isPressed || keyboard.numpadMinusKey.isPressed;
            input.ResetPressed = keyboard.rKey.wasPressedThisFrame || keyboard.homeKey.wasPressedThisFrame;

            Vector2 mousePos = mouse.position.ReadValue();
            input.CursorU = Clamp01Finite((mousePos.x - viewportPx.x) / viewportPx.width);
            input.CursorV = Clamp01Finite((mousePos.y - viewportPx.y) / viewportPx.height);

            bool anyDragButtonHeld = mouse.rightButton.isPressed || mouse.middleButton.isPressed;
            bool anyDragButtonPressed = mouse.rightButton.wasPressedThisFrame || mouse.middleButton.wasPressedThisFrame;

            if (!_dragActive)
            {
                if (anyDragButtonPressed && anyDragButtonHeld)
                {
                    _dragActive = true;
                    _lastMousePosition = mousePos;
                    input.DragHeld = true;
                }
            }
            else if (!anyDragButtonHeld)
            {
                _dragActive = false;
            }
            else
            {
                input.DragHeld = true;
                input.DragDeltaU = (mousePos.x - _lastMousePosition.x) / viewportPx.width;
                input.DragDeltaV = (mousePos.y - _lastMousePosition.y) / viewportPx.height;
                _lastMousePosition = mousePos;
            }

            float scrollY = mouse.scroll.ReadValue().y;
            if (!float.IsNaN(scrollY) && !float.IsInfinity(scrollY))
            {
                _wheelRemainder += scrollY;
                int detents = (int)_wheelRemainder;
                if (detents != 0)
                {
                    _wheelRemainder -= detents;
                    input.WheelDetents = detents;
                }
            }
        }

        private static float Clamp01Finite(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return 0.5f;
            }

            if (value < 0f)
            {
                return 0f;
            }

            if (value > 1f)
            {
                return 1f;
            }

            return value;
        }
    }
}
