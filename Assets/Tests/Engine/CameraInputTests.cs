using System.Collections;
using Murim.Core.Camera;
using Murim.View;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.TestTools;

namespace Murim.Tests.Engine
{
    public sealed class CameraInputTests : InputTestFixture
    {
        private static readonly RectInt Viewport1920x1080 = new RectInt(0, 0, 1920, 1080);

        private Keyboard _keyboard;
        private Mouse _mouse;

        public override void Setup()
        {
            base.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
        }

        [Test]
        public void T_ENG_05_InputControlsPanDragScrollZoomAndResetMatchSpec()
        {
            // T-ENG-05 (F-04, CE-1, CE-2, CE-3, CE-4, RC-7)
            var reader = new CameraInputReader();
            CameraTunables tunables = CameraTunables.Default;
            var zoomedState = new ViewState(0f, 0f, 2f);

            // Immediate pan at z = 1 (each moves 86.4 cu for dt = 0.1).
            AssertKeyPan(reader, tunables, ViewState.Default, _keyboard.wKey, 0f, 86.4f);
            AssertKeyPan(reader, tunables, ViewState.Default, _keyboard.upArrowKey, 0f, 86.4f);
            AssertKeyPan(reader, tunables, ViewState.Default, _keyboard.sKey, 0f, -86.4f);
            AssertKeyPan(reader, tunables, ViewState.Default, _keyboard.downArrowKey, 0f, -86.4f);
            AssertKeyPan(reader, tunables, ViewState.Default, _keyboard.aKey, -86.4f, 0f);
            AssertKeyPan(reader, tunables, ViewState.Default, _keyboard.leftArrowKey, -86.4f, 0f);
            AssertKeyPan(reader, tunables, ViewState.Default, _keyboard.dKey, 86.4f, 0f);
            AssertKeyPan(reader, tunables, ViewState.Default, _keyboard.rightArrowKey, 86.4f, 0f);

            // Pan keys at z = 2 (each moves 43.2 cu for dt = 0.1).
            AssertKeyPan(reader, tunables, zoomedState, _keyboard.wKey, 0f, 43.2f);
            AssertKeyPan(reader, tunables, zoomedState, _keyboard.upArrowKey, 0f, 43.2f);
            AssertKeyPan(reader, tunables, zoomedState, _keyboard.sKey, 0f, -43.2f);
            AssertKeyPan(reader, tunables, zoomedState, _keyboard.downArrowKey, 0f, -43.2f);
            AssertKeyPan(reader, tunables, zoomedState, _keyboard.aKey, -43.2f, 0f);
            AssertKeyPan(reader, tunables, zoomedState, _keyboard.leftArrowKey, -43.2f, 0f);
            AssertKeyPan(reader, tunables, zoomedState, _keyboard.dKey, 43.2f, 0f);
            AssertKeyPan(reader, tunables, zoomedState, _keyboard.rightArrowKey, 43.2f, 0f);

            // Right-drag and middle-drag by a quarter of the viewport width at z = 1 (-480 cu) and z = 2 (-240 cu).
            AssertMouseDrag(reader, tunables, ViewState.Default, _mouse.rightButton, -480f);
            AssertMouseDrag(reader, tunables, ViewState.Default, _mouse.middleButton, -480f);
            AssertMouseDrag(reader, tunables, zoomedState, _mouse.rightButton, -240f);
            AssertMouseDrag(reader, tunables, zoomedState, _mouse.middleButton, -240f);

            // Cursor movement to each window edge with no button held changes nothing.
            Vector2[] edges =
            {
                new Vector2(0f, 540f),
                new Vector2(1920f, 540f),
                new Vector2(960f, 0f),
                new Vector2(960f, 1080f),
            };
            for (int i = 0; i < edges.Length; i++)
            {
                Set(_mouse.position, edges[i]);
                reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput edgeInput);
                ViewState next = CameraRules.Step(in zoomedState, in edgeInput, in tunables);
                Assert.That(next, Is.EqualTo(zoomedState));
            }

            // Scroll +1.0 detent from Default (fractional +0.5 + +0.5) gives zoom 1.1.
            Set(_mouse.position, new Vector2(960f, 540f));
            Set(_mouse.scroll, new Vector2(0f, 0.5f));
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput halfScrollIn1);
            Assert.That(halfScrollIn1.WheelDetents, Is.EqualTo(0));
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput halfScrollIn2);
            Assert.That(halfScrollIn2.WheelDetents, Is.EqualTo(1));
            Set(_mouse.scroll, Vector2.zero);
            ViewState afterScrollIn = CameraRules.Step(in ViewState.Default, in halfScrollIn2, in tunables);
            Assert.That(afterScrollIn.Zoom, Is.EqualTo(1.1f).Within(0.001f));

            // Scroll -1.0 detent from (0, 0, 2) (fractional -0.5 + -0.5) lowers zoom to 2.0 / 1.1.
            Set(_mouse.scroll, new Vector2(0f, -0.5f));
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput halfScrollOut1);
            Assert.That(halfScrollOut1.WheelDetents, Is.EqualTo(0));
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput halfScrollOut2);
            Assert.That(halfScrollOut2.WheelDetents, Is.EqualTo(-1));
            Set(_mouse.scroll, Vector2.zero);
            ViewState afterScrollOut = CameraRules.Step(in zoomedState, in halfScrollOut2, in tunables);
            Assert.That(afterScrollOut.Zoom, Is.EqualTo(2.0f / 1.1f).Within(0.001f));

            // Keyboard zoom in keys (=, Shift + =, Numpad +) raise zoom; zoom out keys (-, Numpad -) lower zoom.
            AssertZoomKey(reader, tunables, new ViewState(0f, 0f, 1.5f), _keyboard.equalsKey, false, true);
            AssertZoomKey(reader, tunables, new ViewState(0f, 0f, 1.5f), _keyboard.equalsKey, true, true);
            AssertZoomKey(reader, tunables, new ViewState(0f, 0f, 1.5f), _keyboard.numpadPlusKey, false, true);
            AssertZoomKey(reader, tunables, new ViewState(0f, 0f, 1.5f), _keyboard.minusKey, false, false);
            AssertZoomKey(reader, tunables, new ViewState(0f, 0f, 1.5f), _keyboard.numpadMinusKey, false, false);

            // R and Home reset to exact (0, 0, 1) from outer perimeter and outer region positions.
            var nePerimeter = new ViewState(2040f, 1200f, 1f);
            var swRegion = new ViewState(-1920f, -1080f, 2f);
            AssertResetKey(reader, tunables, nePerimeter, _keyboard.rKey);
            AssertResetKey(reader, tunables, nePerimeter, _keyboard.homeKey);
            AssertResetKey(reader, tunables, swRegion, _keyboard.rKey);
            AssertResetKey(reader, tunables, swRegion, _keyboard.homeKey);
        }

        [Test]
        public void T_ENG_06_ConflictingInputsFocusLossDragInterruptionAndEmptyViewport()
        {
            // T-ENG-06 (EC-5, EC-6, RC-7, RC-8)
            var reader = new CameraInputReader();
            CameraTunables tunables = CameraTunables.Default;
            var zoomed = new ViewState(0f, 0f, 2f);

            // (a) Hold A and D -> no movement; hold = and - -> no zoom change.
            Press(_keyboard.aKey);
            Press(_keyboard.dKey);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput inputA);
            ViewState stateA = CameraRules.Step(in zoomed, in inputA, in tunables);
            Assert.That(stateA, Is.EqualTo(zoomed));
            Release(_keyboard.aKey);
            Release(_keyboard.dKey);

            var midZoom = new ViewState(0f, 0f, 1.5f);
            Press(_keyboard.equalsKey);
            Press(_keyboard.minusKey);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput inputZoomCancel);
            ViewState stateZoomCancel = CameraRules.Step(in midZoom, in inputZoomCancel, in tunables);
            Assert.That(stateZoomCancel, Is.EqualTo(midZoom));
            Release(_keyboard.equalsKey);
            Release(_keyboard.minusKey);

            // (b) Hold D and right button with still cursor, then release button, then release D.
            Set(_mouse.position, new Vector2(960f, 540f));
            Press(_keyboard.dKey);
            Press(_mouse.rightButton);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput inputB1);
            ViewState stateB1 = CameraRules.Step(in zoomed, in inputB1, in tunables);
            Assert.That(stateB1, Is.EqualTo(zoomed));

            Release(_mouse.rightButton);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput inputB2);
            ViewState stateB2 = CameraRules.Step(in stateB1, in inputB2, in tunables);
            Assert.That(stateB2.CenterX, Is.EqualTo(43.2f).Within(0.001f));

            Release(_keyboard.dKey);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput inputB3);
            ViewState stateB3 = CameraRules.Step(in stateB2, in inputB3, in tunables);
            Assert.That(stateB3, Is.EqualTo(stateB2));

            // (c) Hold D, lose focus, release D, regain focus -> empty while unfocused, no movement after refocus.
            Press(_keyboard.dKey);
            reader.Read(false, Viewport1920x1080, 0.1f, out CameraInput inputC1);
            Assert.That(inputC1.PanRight, Is.False);
            Assert.That(inputC1.DeltaSeconds, Is.EqualTo(0f));

            Release(_keyboard.dKey);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput inputC2);
            ViewState stateC2 = CameraRules.Step(in zoomed, in inputC2, in tunables);
            Assert.That(stateC2, Is.EqualTo(zoomed));

            // (d) Start a drag, lose focus, regain focus with button still down -> no drag until pressed again.
            Set(_mouse.position, new Vector2(960f, 540f));
            Press(_mouse.rightButton);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput inputD1);
            Assert.That(inputD1.DragHeld, Is.True);

            reader.Read(false, Viewport1920x1080, 0.1f, out CameraInput inputD2);
            Assert.That(inputD2.DragHeld, Is.False);

            Set(_mouse.position, new Vector2(1440f, 540f));
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput inputD3);
            Assert.That(inputD3.DragHeld, Is.False);
            Assert.That(inputD3.DragDeltaU, Is.EqualTo(0f));

            Release(_mouse.rightButton);
            Press(_mouse.rightButton);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput inputD4);
            Assert.That(inputD4.DragHeld, Is.True);
            Assert.That(inputD4.DragDeltaU, Is.EqualTo(0f));

            // (e) Empty viewportPx (0, 0, 0, 0) -> empty input, drag cleared, no NaN/Infinity.
            Set(_mouse.position, new Vector2(1200f, 540f));
            reader.Read(true, new RectInt(0, 0, 0, 0), 0.1f, out CameraInput inputE);
            Assert.That(inputE.DragHeld, Is.False);
            Assert.That(inputE.DragDeltaU, Is.EqualTo(0f));
            Assert.That(inputE.DragDeltaV, Is.EqualTo(0f));
            Assert.That(inputE.CursorU, Is.EqualTo(0f));
            Assert.That(inputE.CursorV, Is.EqualTo(0f));
            Assert.That(float.IsFinite(inputE.CursorU), Is.True);
            Assert.That(float.IsFinite(inputE.CursorV), Is.True);
            Release(_mouse.rightButton);
        }

        [UnityTest]
        public IEnumerator T_ENG_09_QuitOnEscapeInvokesActionOnlyOnEscape()
        {
            // T-ENG-09 (CE-5, RC-8)
            var go = new GameObject("QuitOnEscapeTest");
            try
            {
                QuitOnEscape quit = go.AddComponent<QuitOnEscape>();
                int quitCount = 0;
                quit.SetQuitAction(() => quitCount++);

                Press(_keyboard.escapeKey);
                yield return null;
                Assert.That(quitCount, Is.EqualTo(1));

                Release(_keyboard.escapeKey);
                Press(_keyboard.spaceKey);
                Press(_keyboard.rKey);
                yield return null;
                Assert.That(quitCount, Is.EqualTo(1));

                Release(_keyboard.spaceKey);
                Release(_keyboard.rKey);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        private void AssertKeyPan(
            CameraInputReader reader,
            CameraTunables tunables,
            ViewState start,
            KeyControl key,
            float expectedX,
            float expectedY)
        {
            Press(key);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput input);
            ViewState next = CameraRules.Step(in start, in input, in tunables);
            Release(key);

            Assert.That(next.CenterX, Is.EqualTo(expectedX).Within(0.001f));
            Assert.That(next.CenterY, Is.EqualTo(expectedY).Within(0.001f));
            Assert.That(next.Zoom, Is.EqualTo(start.Zoom));
        }

        private void AssertMouseDrag(
            CameraInputReader reader,
            CameraTunables tunables,
            ViewState start,
            ButtonControl button,
            float expectedCenterX)
        {
            Set(_mouse.position, new Vector2(500f, 540f));
            Press(button);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput frame1);
            ViewState state1 = CameraRules.Step(in start, in frame1, in tunables);
            Assert.That(state1, Is.EqualTo(start));

            Set(_mouse.position, new Vector2(500f + 480f, 540f));
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput frame2);
            ViewState state2 = CameraRules.Step(in state1, in frame2, in tunables);
            Release(button);
            reader.Read(true, Viewport1920x1080, 0.1f, out _);

            Assert.That(state2.CenterX, Is.EqualTo(expectedCenterX).Within(0.001f));
            Assert.That(state2.CenterY, Is.EqualTo(0f).Within(0.001f));
        }

        private void AssertZoomKey(
            CameraInputReader reader,
            CameraTunables tunables,
            ViewState start,
            KeyControl key,
            bool withShift,
            bool expectIncrease)
        {
            if (withShift)
            {
                Press(_keyboard.leftShiftKey);
            }

            Press(key);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput input);
            ViewState next = CameraRules.Step(in start, in input, in tunables);
            Release(key);

            if (withShift)
            {
                Release(_keyboard.leftShiftKey);
            }

            if (expectIncrease)
            {
                Assert.That(next.Zoom, Is.GreaterThan(start.Zoom));
            }
            else
            {
                Assert.That(next.Zoom, Is.LessThan(start.Zoom));
            }
        }

        private void AssertResetKey(
            CameraInputReader reader,
            CameraTunables tunables,
            ViewState start,
            KeyControl key)
        {
            Press(key);
            reader.Read(true, Viewport1920x1080, 0.1f, out CameraInput input);
            ViewState next = CameraRules.Step(in start, in input, in tunables);
            Release(key);

            Assert.That(next, Is.EqualTo(ViewState.Default));
        }
    }
}
