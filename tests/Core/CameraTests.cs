using System;
using Murim.Core.Camera;
using NUnit.Framework;

namespace Murim.Core.Tests
{
    public sealed class CameraTests
    {
        private const float Tolerance = 0.001f;

        private static void AssertStateApprox(ViewState actual, float expectedX, float expectedY, float expectedZoom)
        {
            Assert.That(actual.CenterX, Is.EqualTo(expectedX).Within(Tolerance));
            Assert.That(actual.CenterY, Is.EqualTo(expectedY).Within(Tolerance));
            Assert.That(actual.Zoom, Is.EqualTo(expectedZoom).Within(Tolerance));
        }

        private static void AssertStateExact(ViewState actual, float expectedX, float expectedY, float expectedZoom)
        {
            Assert.That(actual.CenterX, Is.EqualTo(expectedX));
            Assert.That(actual.CenterY, Is.EqualTo(expectedY));
            Assert.That(actual.Zoom, Is.EqualTo(expectedZoom));
        }

        private static void AssertStateBitIdentical(ViewState actual, ViewState expected)
        {
            Assert.That(
                BitConverter.SingleToInt32Bits(actual.CenterX),
                Is.EqualTo(BitConverter.SingleToInt32Bits(expected.CenterX)));
            Assert.That(
                BitConverter.SingleToInt32Bits(actual.CenterY),
                Is.EqualTo(BitConverter.SingleToInt32Bits(expected.CenterY)));
            Assert.That(
                BitConverter.SingleToInt32Bits(actual.Zoom),
                Is.EqualTo(BitConverter.SingleToInt32Bits(expected.Zoom)));
        }

        private static void AssertInsideBounds(ViewState state)
        {
            Assert.That(float.IsFinite(state.CenterX), Is.True, "CenterX must be finite");
            Assert.That(float.IsFinite(state.CenterY), Is.True, "CenterY must be finite");
            Assert.That(float.IsFinite(state.Zoom), Is.True, "Zoom must be finite");
            Assert.That(state.Zoom, Is.InRange(1f, CameraTunables.Default.ZoomMax));

            float maxX = 960f * (1f - (1f / state.Zoom));
            float maxY = 540f * (1f - (1f / state.Zoom));
            Assert.That(Math.Abs(state.CenterX), Is.LessThanOrEqualTo(maxX));
            Assert.That(Math.Abs(state.CenterY), Is.LessThanOrEqualTo(maxY));
        }

        [Test]
        public void T_CORE_01_EmptyInputFromDefaultRemainsExactAcrossTenThousandSteps()
        {
            // T-CORE-01 (EC-6, F-05, RC-7)
            ViewState state = ViewState.Default;
            var empty = new CameraInput
            {
                DeltaSeconds = 0.016f,
            };

            for (int i = 0; i < 10000; i++)
            {
                state = CameraRules.Step(in state, in empty, in CameraTunables.Default);
                AssertStateExact(state, 0f, 0f, 1f);
                AssertStateBitIdentical(state, ViewState.Default);
            }
        }

        [Test]
        public void T_CORE_02_PanAndDragAtDefaultZoomStayAtDefault()
        {
            // T-CORE-02 (CE-1, EC-2, F-05, RC-7)
            ViewState state = ViewState.Default;

            CameraInput[] panInputs =
            {
                new CameraInput { PanLeft = true, DeltaSeconds = 0.1f },
                new CameraInput { PanRight = true, DeltaSeconds = 0.1f },
                new CameraInput { PanUp = true, DeltaSeconds = 0.1f },
                new CameraInput { PanDown = true, DeltaSeconds = 0.1f },
            };

            for (int d = 0; d < panInputs.Length; d++)
            {
                for (int step = 0; step < 10; step++)
                {
                    state = CameraRules.Step(in state, in panInputs[d], in CameraTunables.Default);
                    AssertStateExact(state, 0f, 0f, 1f);
                }
            }

            var drag = new CameraInput
            {
                DragHeld = true,
                DragDeltaU = 0.3f,
                DragDeltaV = -0.3f,
                DeltaSeconds = 0.1f,
            };
            state = CameraRules.Step(in state, in drag, in CameraTunables.Default);
            AssertStateExact(state, 0f, 0f, 1f);
        }

        [Test]
        public void T_CORE_03_KeyboardPanSpeedAndDiagonalNormalization()
        {
            // T-CORE-03 (CE-1, F-05, RC-7)
            var start = new ViewState(0f, 0f, 2f);

            var right = new CameraInput { PanRight = true, DeltaSeconds = 0.1f };
            AssertStateApprox(CameraRules.Step(in start, in right, in CameraTunables.Default), 43.2f, 0f, 2f);

            var up = new CameraInput { PanUp = true, DeltaSeconds = 0.1f };
            AssertStateApprox(CameraRules.Step(in start, in up, in CameraTunables.Default), 0f, 43.2f, 2f);

            var rightUp = new CameraInput { PanRight = true, PanUp = true, DeltaSeconds = 0.1f };
            AssertStateApprox(CameraRules.Step(in start, in rightUp, in CameraTunables.Default), 30.547f, 30.547f, 2f);
        }

        [Test]
        public void T_CORE_04_PanClampsCleanlyAtAllFourBorders()
        {
            // T-CORE-04 (CE-1, EC-2, F-05, RC-7)
            ViewState rightState = new ViewState(470f, 0f, 2f);
            var panRight = new CameraInput { PanRight = true, DeltaSeconds = 0.1f };
            for (int i = 0; i < 3; i++)
            {
                rightState = CameraRules.Step(in rightState, in panRight, in CameraTunables.Default);
                AssertStateExact(rightState, 480f, 0f, 2f);
            }

            ViewState leftState = new ViewState(-470f, 0f, 2f);
            var panLeft = new CameraInput { PanLeft = true, DeltaSeconds = 0.1f };
            for (int i = 0; i < 3; i++)
            {
                leftState = CameraRules.Step(in leftState, in panLeft, in CameraTunables.Default);
                AssertStateExact(leftState, -480f, 0f, 2f);
            }

            ViewState upState = new ViewState(0f, 260f, 2f);
            var panUp = new CameraInput { PanUp = true, DeltaSeconds = 0.1f };
            for (int i = 0; i < 3; i++)
            {
                upState = CameraRules.Step(in upState, in panUp, in CameraTunables.Default);
                AssertStateExact(upState, 0f, 270f, 2f);
            }

            ViewState downState = new ViewState(0f, -260f, 2f);
            var panDown = new CameraInput { PanDown = true, DeltaSeconds = 0.1f };
            for (int i = 0; i < 3; i++)
            {
                downState = CameraRules.Step(in downState, in panDown, in CameraTunables.Default);
                AssertStateExact(downState, 0f, -270f, 2f);
            }
        }

        [Test]
        public void T_CORE_05_OpposingPanKeysCancel()
        {
            // T-CORE-05 (CE-1, EC-3, F-05, RC-7)
            var start = new ViewState(0f, 0f, 2f);

            var leftRight = new CameraInput { PanLeft = true, PanRight = true, DeltaSeconds = 0.1f };
            AssertStateBitIdentical(CameraRules.Step(in start, in leftRight, in CameraTunables.Default), start);

            var upDown = new CameraInput { PanUp = true, PanDown = true, DeltaSeconds = 0.1f };
            AssertStateBitIdentical(CameraRules.Step(in start, in upDown, in CameraTunables.Default), start);

            var cancelHorizAndUp = new CameraInput
            {
                PanLeft = true,
                PanRight = true,
                PanUp = true,
                DeltaSeconds = 0.1f,
            };
            AssertStateApprox(CameraRules.Step(in start, in cancelHorizAndUp, in CameraTunables.Default), 0f, 43.2f, 2f);
        }

        [Test]
        public void T_CORE_06_DragPanMovementAndExactBorderClamp()
        {
            // T-CORE-06 (CE-2, F-05, RC-7)
            var start = new ViewState(0f, 0f, 2f);

            var dragLeft = new CameraInput { DragHeld = true, DragDeltaU = 0.25f, DeltaSeconds = 0.016f };
            AssertStateApprox(CameraRules.Step(in start, in dragLeft, in CameraTunables.Default), -240f, 0f, 2f);

            var dragUpExact = new CameraInput { DragHeld = true, DragDeltaV = -0.5f, DeltaSeconds = 0.016f };
            AssertStateExact(CameraRules.Step(in start, in dragUpExact, in CameraTunables.Default), 0f, 270f, 2f);

            var dragUpClamped = new CameraInput { DragHeld = true, DragDeltaV = -0.9f, DeltaSeconds = 0.016f };
            AssertStateExact(CameraRules.Step(in start, in dragUpClamped, in CameraTunables.Default), 0f, 270f, 2f);
        }

        [Test]
        public void T_CORE_07_DragOverridesKeyboardPanEvenWithZeroDelta()
        {
            // T-CORE-07 (CE-2, EC-3, F-05, RC-7)
            var start = new ViewState(0f, 0f, 2f);

            var stepA = new CameraInput
            {
                DragHeld = true,
                DragDeltaU = 0f,
                DragDeltaV = 0f,
                PanRight = true,
                DeltaSeconds = 0.1f,
            };
            ViewState afterA = CameraRules.Step(in start, in stepA, in CameraTunables.Default);
            AssertStateBitIdentical(afterA, start);

            var stepB = new CameraInput { PanRight = true, DeltaSeconds = 0.1f };
            ViewState afterB = CameraRules.Step(in afterA, in stepB, in CameraTunables.Default);
            AssertStateApprox(afterB, 43.2f, 0f, 2f);

            var stepC = new CameraInput { DeltaSeconds = 0.1f };
            ViewState afterC = CameraRules.Step(in afterB, in stepC, in CameraTunables.Default);
            AssertStateBitIdentical(afterC, afterB);
        }

        [Test]
        public void T_CORE_08_WheelZoomAnchorsPointUnderCursor()
        {
            // T-CORE-08 (CE-3, F-05, RC-7)
            var cornerZoom = new CameraInput
            {
                WheelDetents = 1,
                CursorU = 1f,
                CursorV = 1f,
            };
            AssertStateApprox(
                CameraRules.Step(in ViewState.Default, in cornerZoom, in CameraTunables.Default),
                87.273f,
                49.091f,
                1.1f);

            var centerZoom = new CameraInput
            {
                WheelDetents = 1,
                CursorU = 0.5f,
                CursorV = 0.5f,
            };
            AssertStateApprox(
                CameraRules.Step(in ViewState.Default, in centerZoom, in CameraTunables.Default),
                0f,
                0f,
                1.1f);

            var offsetState = new ViewState(0f, 0f, 1.5f);
            var offCenterZoom = new CameraInput
            {
                WheelDetents = 1,
                CursorU = 0.75f,
                CursorV = 0.5f,
            };
            AssertStateApprox(
                CameraRules.Step(in offsetState, in offCenterZoom, in CameraTunables.Default),
                29.091f,
                0f,
                1.65f);
        }

        [Test]
        public void T_CORE_09_WheelZoomClampsAtMinAndMaxLimits()
        {
            // T-CORE-09 (CE-3, EC-2, F-05, RC-7)
            ViewState state = ViewState.Default;
            var wheelInCentered = new CameraInput
            {
                WheelDetents = 1,
                CursorU = 0.5f,
                CursorV = 0.5f,
            };

            for (int step = 1; step <= 8; step++)
            {
                state = CameraRules.Step(in state, in wheelInCentered, in CameraTunables.Default);
            }

            AssertStateExact(state, 0f, 0f, 2.0f);

            state = CameraRules.Step(in state, in wheelInCentered, in CameraTunables.Default);
            AssertStateExact(state, 0f, 0f, 2.0f);

            var wheelOutFromDefault = new CameraInput
            {
                WheelDetents = -1,
                CursorU = 0.5f,
                CursorV = 0.5f,
            };
            AssertStateExact(
                CameraRules.Step(in ViewState.Default, in wheelOutFromDefault, in CameraTunables.Default),
                0f,
                0f,
                1f);

            var wheelMegaIn = new CameraInput
            {
                WheelDetents = 100,
                CursorU = 0.5f,
                CursorV = 0.5f,
            };
            ViewState megaState = CameraRules.Step(in ViewState.Default, in wheelMegaIn, in CameraTunables.Default);
            Assert.That(megaState.Zoom, Is.EqualTo(2.0f));
        }

        [Test]
        public void T_CORE_10_KeyboardZoomRateAndCancel()
        {
            // T-CORE-10 (CE-3, F-05, RC-7)
            var zoomIn = new CameraInput { ZoomInHeld = true, DeltaSeconds = 0.1f };
            AssertStateApprox(
                CameraRules.Step(in ViewState.Default, in zoomIn, in CameraTunables.Default),
                0f,
                0f,
                1.1f);

            var midState = new ViewState(0f, 0f, 1.5f);
            var zoomBoth = new CameraInput { ZoomInHeld = true, ZoomOutHeld = true, DeltaSeconds = 0.1f };
            AssertStateBitIdentical(CameraRules.Step(in midState, in zoomBoth, in CameraTunables.Default), midState);

            var pannedState = new ViewState(100f, 50f, 2f);
            var zoomOut = new CameraInput { ZoomOutHeld = true, DeltaSeconds = 0.1f };
            AssertStateApprox(CameraRules.Step(in pannedState, in zoomOut, in CameraTunables.Default), 100f, 50f, 1.8f);
        }

        [Test]
        public void T_CORE_11_ZoomOutFromCornerRemainsInBoundsAndConvergesToDefault()
        {
            // T-CORE-11 (CE-3, EC-2, F-05, RC-7)
            var start = new ViewState(480f, 270f, 2f);

            // (a) Keyboard zoom out for 7 steps of dt = 0.1
            ViewState keyState = start;
            var keyZoomOut = new CameraInput { ZoomOutHeld = true, DeltaSeconds = 0.1f };
            for (int step = 0; step < 7; step++)
            {
                keyState = CameraRules.Step(in keyState, in keyZoomOut, in CameraTunables.Default);
                AssertInsideBounds(keyState);
            }

            AssertStateExact(keyState, 0f, 0f, 1f);

            // (b) Wheel -1 with cursor (0, 0) for 8 steps
            ViewState wheelState = start;
            var wheelZoomOut = new CameraInput { WheelDetents = -1, CursorU = 0f, CursorV = 0f };
            for (int step = 0; step < 8; step++)
            {
                wheelState = CameraRules.Step(in wheelState, in wheelZoomOut, in CameraTunables.Default);
                AssertInsideBounds(wheelState);
            }

            AssertStateExact(wheelState, 0f, 0f, 1f);
        }

        [Test]
        public void T_CORE_12_ResetPressedOverridesAllOtherInputs()
        {
            // T-CORE-12 (CE-4, EC-4, F-05, RC-7)
            var start = new ViewState(480f, -270f, 2f);
            var input = new CameraInput
            {
                ResetPressed = true,
                PanLeft = true,
                ZoomInHeld = true,
                DragHeld = true,
                DragDeltaU = 0.2f,
                DragDeltaV = 0.2f,
                WheelDetents = 3,
                CursorU = 0.8f,
                CursorV = 0.2f,
                DeltaSeconds = 0.1f,
            };

            ViewState next = CameraRules.Step(in start, in input, in CameraTunables.Default);
            AssertStateExact(next, 0f, 0f, 1f);
        }

        [Test]
        public void T_CORE_13_SanitizesDeltaTimeDragAndCursorInputs()
        {
            // T-CORE-13 (EC-5, F-05, RC-7)
            var pannedStart = new ViewState(0f, 0f, 2f);

            var largeDt = new CameraInput { PanRight = true, DeltaSeconds = 5.0f };
            AssertStateApprox(CameraRules.Step(in pannedStart, in largeDt, in CameraTunables.Default), 43.2f, 0f, 2f);

            var negativeDt = new CameraInput { PanRight = true, DeltaSeconds = -1f };
            AssertStateBitIdentical(CameraRules.Step(in pannedStart, in negativeDt, in CameraTunables.Default), pannedStart);

            var nanDt = new CameraInput { PanRight = true, DeltaSeconds = float.NaN };
            AssertStateBitIdentical(CameraRules.Step(in pannedStart, in nanDt, in CameraTunables.Default), pannedStart);

            var nanDrag = new CameraInput
            {
                DragHeld = true,
                DragDeltaU = float.NaN,
                DragDeltaV = float.PositiveInfinity,
                PanRight = true,
                DeltaSeconds = 0.1f,
            };
            AssertStateBitIdentical(CameraRules.Step(in pannedStart, in nanDrag, in CameraTunables.Default), pannedStart);

            var infDt = new CameraInput { PanRight = true, DeltaSeconds = float.PositiveInfinity };
            AssertStateBitIdentical(CameraRules.Step(in pannedStart, in infDt, in CameraTunables.Default), pannedStart);

            var nanCursorWheel = new CameraInput
            {
                WheelDetents = 1,
                CursorU = float.NaN,
                CursorV = float.NaN,
            };
            ViewState afterNanCursor = CameraRules.Step(in ViewState.Default, in nanCursorWheel, in CameraTunables.Default);
            AssertStateApprox(afterNanCursor, 0f, 0f, 1.1f);
            AssertInsideBounds(afterNanCursor);

            var outOfRangeCursorWheel = new CameraInput
            {
                WheelDetents = 1,
                CursorU = 2.0f,
                CursorV = -1.0f,
            };
            ViewState afterClampedCursor = CameraRules.Step(
                in ViewState.Default,
                in outOfRangeCursorWheel,
                in CameraTunables.Default);
            AssertStateApprox(afterClampedCursor, 87.273f, -49.091f, 1.1f);
            AssertInsideBounds(afterClampedCursor);
        }

        [Test]
        public void T_CORE_14_CameraTunablesTryCreateValidatesSchemaAndInclusiveRanges()
        {
            // T-CORE-14 (F-05)
            bool okDefault = CameraTunables.TryCreate(
                1,
                2.0f,
                1.10f,
                1.0f,
                0.8f,
                out CameraTunables defaults,
                out string defaultReason);
            Assert.That(okDefault, Is.True);
            Assert.That(defaultReason, Is.Empty);
            Assert.That(defaults, Is.EqualTo(CameraTunables.Default));

            Assert.That(CameraTunables.TryCreate(0, 2.0f, 1.10f, 1.0f, 0.8f, out _, out string v0Reason), Is.False);
            Assert.That(v0Reason, Is.EqualTo("unsupported schemaVersion"));
            Assert.That(CameraTunables.TryCreate(2, 2.0f, 1.10f, 1.0f, 0.8f, out _, out string v2Reason), Is.False);
            Assert.That(v2Reason, Is.EqualTo("unsupported schemaVersion"));

            // Boundary inclusive minimums and maximums
            Assert.That(CameraTunables.TryCreate(1, 1.0f, 1.01f, 0.1f, 0.1f, out CameraTunables minTunables, out _), Is.True);
            Assert.That(minTunables.ZoomMax, Is.EqualTo(1.0f));
            Assert.That(minTunables.WheelZoomStep, Is.EqualTo(1.01f));
            Assert.That(minTunables.KeyZoomRatePerSec, Is.EqualTo(0.1f));
            Assert.That(minTunables.KeyPanViewHeightsPerSec, Is.EqualTo(0.1f));

            Assert.That(CameraTunables.TryCreate(1, 4.0f, 2.0f, 5.0f, 5.0f, out CameraTunables maxTunables, out _), Is.True);
            Assert.That(maxTunables.ZoomMax, Is.EqualTo(4.0f));
            Assert.That(maxTunables.WheelZoomStep, Is.EqualTo(2.0f));
            Assert.That(maxTunables.KeyZoomRatePerSec, Is.EqualTo(5.0f));
            Assert.That(maxTunables.KeyPanViewHeightsPerSec, Is.EqualTo(5.0f));

            // Invalid zoomMax
            AssertInvalidField(0.99f, 1.10f, 1.0f, 0.8f, "zoomMax");
            AssertInvalidField(4.01f, 1.10f, 1.0f, 0.8f, "zoomMax");
            AssertInvalidField(float.NaN, 1.10f, 1.0f, 0.8f, "zoomMax");
            AssertInvalidField(float.PositiveInfinity, 1.10f, 1.0f, 0.8f, "zoomMax");

            // Invalid wheelZoomStep
            AssertInvalidField(2.0f, 1.009f, 1.0f, 0.8f, "wheelZoomStep");
            AssertInvalidField(2.0f, 2.01f, 1.0f, 0.8f, "wheelZoomStep");
            AssertInvalidField(2.0f, float.NaN, 1.0f, 0.8f, "wheelZoomStep");
            AssertInvalidField(2.0f, float.PositiveInfinity, 1.0f, 0.8f, "wheelZoomStep");

            // Invalid keyZoomRatePerSec
            AssertInvalidField(2.0f, 1.10f, 0.09f, 0.8f, "keyZoomRatePerSec");
            AssertInvalidField(2.0f, 1.10f, 5.01f, 0.8f, "keyZoomRatePerSec");
            AssertInvalidField(2.0f, 1.10f, float.NaN, 0.8f, "keyZoomRatePerSec");
            AssertInvalidField(2.0f, 1.10f, float.PositiveInfinity, 0.8f, "keyZoomRatePerSec");

            // Invalid keyPanViewHeightsPerSec
            AssertInvalidField(2.0f, 1.10f, 1.0f, 0.09f, "keyPanViewHeightsPerSec");
            AssertInvalidField(2.0f, 1.10f, 1.0f, 5.01f, "keyPanViewHeightsPerSec");
            AssertInvalidField(2.0f, 1.10f, 1.0f, float.NaN, "keyPanViewHeightsPerSec");
            AssertInvalidField(2.0f, 1.10f, 1.0f, float.PositiveInfinity, "keyPanViewHeightsPerSec");
        }

        [Test]
        public void T_CORE_15_RandomFuzzOneHundredThousandStepsMaintainsInvariants()
        {
            // T-CORE-15 (EC-2, F-05, RC-7)
            var rng = new Random(12345);
            ViewState state = ViewState.Default;

            for (int step = 0; step < 100000; step++)
            {
                var input = new CameraInput
                {
                    PanLeft = rng.Next(2) == 1,
                    PanRight = rng.Next(2) == 1,
                    PanUp = rng.Next(2) == 1,
                    PanDown = rng.Next(2) == 1,
                    DragHeld = rng.Next(4) == 0,
                    DragDeltaU = (float)((rng.NextDouble() * 4.0) - 2.0),
                    DragDeltaV = (float)((rng.NextDouble() * 4.0) - 2.0),
                    WheelDetents = rng.Next(-30, 31),
                    CursorU = (float)((rng.NextDouble() * 4.0) - 2.0),
                    CursorV = (float)((rng.NextDouble() * 4.0) - 2.0),
                    ZoomInHeld = rng.Next(2) == 1,
                    ZoomOutHeld = rng.Next(2) == 1,
                    ResetPressed = rng.Next(200) == 0,
                    DeltaSeconds = (float)((rng.NextDouble() * 2.0) - 1.0),
                };

                state = CameraRules.Step(in state, in input, in CameraTunables.Default);
                AssertInsideBounds(state);
            }
        }

        private static void AssertInvalidField(
            float zoomMax,
            float wheelZoomStep,
            float keyZoomRatePerSec,
            float keyPanViewHeightsPerSec,
            string fieldName)
        {
            bool ok = CameraTunables.TryCreate(
                1,
                zoomMax,
                wheelZoomStep,
                keyZoomRatePerSec,
                keyPanViewHeightsPerSec,
                out _,
                out string reason);
            Assert.That(ok, Is.False);
            Assert.That(reason, Is.EqualTo("invalid " + fieldName));
        }
    }
}
