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

            float maxX = 3000f - (960f / state.Zoom);
            float maxY = 1740f - (540f / state.Zoom);
            Assert.That(Math.Abs(state.CenterX), Is.LessThanOrEqualTo(maxX));
            Assert.That(Math.Abs(state.CenterY), Is.LessThanOrEqualTo(maxY));
        }

        [Test]
        public void T_CORE_01_EmptyInputFromLaunchViewRemainsExactAcrossTenThousandSteps()
        {
            // T-CORE-01 (F-07, RC-8)
            ViewState launch = CameraTunables.Default.LaunchView;
            ViewState state = launch;
            var empty = new CameraInput
            {
                DeltaSeconds = 0.016f,
            };

            for (int i = 0; i < 10000; i++)
            {
                state = CameraRules.Step(in state, in empty, in CameraTunables.Default);
                AssertStateExact(state, 0f, 0f, 1.5f);
                AssertStateBitIdentical(state, launch);
            }
        }

        [Test]
        public void T_CORE_02_PanAndDragAtDefaultZoomMoveImmediately()
        {
            // T-CORE-02 (CE-1, CE-2, F-07, RC-8)
            ViewState start = CameraTunables.Default.LaunchView;

            AssertStateApprox(
                CameraRules.Step(in start, new CameraInput { PanRight = true, DeltaSeconds = 0.1f }, in CameraTunables.Default),
                57.6f,
                0f,
                1.5f);
            AssertStateApprox(
                CameraRules.Step(in start, new CameraInput { PanLeft = true, DeltaSeconds = 0.1f }, in CameraTunables.Default),
                -57.6f,
                0f,
                1.5f);
            AssertStateApprox(
                CameraRules.Step(in start, new CameraInput { PanUp = true, DeltaSeconds = 0.1f }, in CameraTunables.Default),
                0f,
                57.6f,
                1.5f);
            AssertStateApprox(
                CameraRules.Step(in start, new CameraInput { PanDown = true, DeltaSeconds = 0.1f }, in CameraTunables.Default),
                0f,
                -57.6f,
                1.5f);
            AssertStateApprox(
                CameraRules.Step(
                    in start,
                    new CameraInput { PanRight = true, PanUp = true, DeltaSeconds = 0.1f },
                    in CameraTunables.Default),
                40.729f,
                40.729f,
                1.5f);

            var drag = new CameraInput
            {
                DragHeld = true,
                DragDeltaU = 0.25f,
                DeltaSeconds = 0.1f,
            };
            AssertStateApprox(CameraRules.Step(in start, in drag, in CameraTunables.Default), -320f, 0f, 1.5f);
        }

        [Test]
        public void T_CORE_03_KeyboardPanSpeedAndDiagonalNormalizationAtCloseZoom()
        {
            // T-CORE-03 (CE-1, F-07, RC-8)
            var start = new ViewState(0f, 0f, 3f);

            var right = new CameraInput { PanRight = true, DeltaSeconds = 0.1f };
            AssertStateApprox(CameraRules.Step(in start, in right, in CameraTunables.Default), 28.8f, 0f, 3f);

            var up = new CameraInput { PanUp = true, DeltaSeconds = 0.1f };
            AssertStateApprox(CameraRules.Step(in start, in up, in CameraTunables.Default), 0f, 28.8f, 3f);

            var rightUp = new CameraInput { PanRight = true, PanUp = true, DeltaSeconds = 0.1f };
            AssertStateApprox(CameraRules.Step(in start, in rightUp, in CameraTunables.Default), 20.365f, 20.365f, 3f);
        }

        [Test]
        public void T_CORE_04_PanClampsCleanlyAtAllFourBordersAcrossZoomLevels()
        {
            // T-CORE-04 (CE-1, EC-5, F-07, RC-8)
            AssertBorderClamp(new ViewState(2000f, 0f, 1f), new CameraInput { PanRight = true, DeltaSeconds = 0.1f }, 2040f, 0f);
            AssertBorderClamp(new ViewState(-2000f, 0f, 1f), new CameraInput { PanLeft = true, DeltaSeconds = 0.1f }, -2040f, 0f);
            AssertBorderClamp(new ViewState(0f, 1150f, 1f), new CameraInput { PanUp = true, DeltaSeconds = 0.1f }, 0f, 1200f);
            AssertBorderClamp(new ViewState(0f, -1150f, 1f), new CameraInput { PanDown = true, DeltaSeconds = 0.1f }, 0f, -1200f);

            AssertBorderClamp(new ViewState(2300f, 0f, 1.5f), new CameraInput { PanRight = true, DeltaSeconds = 0.1f }, 2360f, 0f);
            AssertBorderClamp(new ViewState(-2300f, 0f, 1.5f), new CameraInput { PanLeft = true, DeltaSeconds = 0.1f }, -2360f, 0f);
            AssertBorderClamp(new ViewState(0f, 1350f, 1.5f), new CameraInput { PanUp = true, DeltaSeconds = 0.1f }, 0f, 1380f);
            AssertBorderClamp(new ViewState(0f, -1350f, 1.5f), new CameraInput { PanDown = true, DeltaSeconds = 0.1f }, 0f, -1380f);

            AssertBorderClamp(new ViewState(2650f, 0f, 3f), new CameraInput { PanRight = true, DeltaSeconds = 0.1f }, 2680f, 0f);
            AssertBorderClamp(new ViewState(-2650f, 0f, 3f), new CameraInput { PanLeft = true, DeltaSeconds = 0.1f }, -2680f, 0f);
            AssertBorderClamp(new ViewState(0f, 1550f, 3f), new CameraInput { PanUp = true, DeltaSeconds = 0.1f }, 0f, 1560f);
            AssertBorderClamp(new ViewState(0f, -1550f, 3f), new CameraInput { PanDown = true, DeltaSeconds = 0.1f }, 0f, -1560f);
        }

        [Test]
        public void T_CORE_05_OpposingPanKeysCancel()
        {
            // T-CORE-05 (CE-1, EC-7, F-07, RC-8)
            var start = new ViewState(0f, 0f, 3f);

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
            AssertStateApprox(CameraRules.Step(in start, in cancelHorizAndUp, in CameraTunables.Default), 0f, 28.8f, 3f);
        }

        [Test]
        public void T_CORE_06_DragPanMovementAndExactBorderClamp()
        {
            // T-CORE-06 (CE-2, F-07, RC-8)
            var originZoomed = new ViewState(0f, 0f, 3f);
            var dragLeft = new CameraInput { DragHeld = true, DragDeltaU = 0.25f, DeltaSeconds = 0.016f };
            AssertStateApprox(CameraRules.Step(in originZoomed, in dragLeft, in CameraTunables.Default), -160f, 0f, 3f);

            var nearNorthBorder = new ViewState(0f, 1500f, 3f);
            var dragUpExact = new CameraInput { DragHeld = true, DragDeltaV = -0.5f, DeltaSeconds = 0.016f };
            AssertStateExact(CameraRules.Step(in nearNorthBorder, in dragUpExact, in CameraTunables.Default), 0f, 1560f, 3f);

            var dragUpClamped = new CameraInput { DragHeld = true, DragDeltaV = -0.9f, DeltaSeconds = 0.016f };
            AssertStateExact(CameraRules.Step(in nearNorthBorder, in dragUpClamped, in CameraTunables.Default), 0f, 1560f, 3f);
        }

        [Test]
        public void T_CORE_07_DragOverridesKeyboardPanEvenWithZeroDelta()
        {
            // T-CORE-07 (CE-2, EC-7, F-07, RC-8)
            var start = new ViewState(0f, 0f, 3f);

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
            AssertStateApprox(afterB, 28.8f, 0f, 3f);

            var stepC = new CameraInput { DeltaSeconds = 0.1f };
            ViewState afterC = CameraRules.Step(in afterB, in stepC, in CameraTunables.Default);
            AssertStateBitIdentical(afterC, afterB);
        }

        [Test]
        public void T_CORE_08_WheelZoomAnchorsPointUnderCursor()
        {
            // T-CORE-08 (CE-3, F-07, RC-8)
            ViewState launch = CameraTunables.Default.LaunchView;

            var cornerZoom = new CameraInput
            {
                WheelDetents = 1,
                CursorU = 1f,
                CursorV = 1f,
            };
            AssertStateApprox(
                CameraRules.Step(in launch, in cornerZoom, in CameraTunables.Default),
                58.182f,
                32.727f,
                1.65f);

            var centerZoom = new CameraInput
            {
                WheelDetents = 1,
                CursorU = 0.5f,
                CursorV = 0.5f,
            };
            AssertStateApprox(
                CameraRules.Step(in launch, in centerZoom, in CameraTunables.Default),
                0f,
                0f,
                1.65f);

            var offsetState = new ViewState(0f, 0f, 2f);
            var offCenterZoom = new CameraInput
            {
                WheelDetents = 1,
                CursorU = 0.75f,
                CursorV = 0.5f,
            };
            AssertStateApprox(
                CameraRules.Step(in offsetState, in offCenterZoom, in CameraTunables.Default),
                21.818f,
                0f,
                2.2f);
        }

        [Test]
        public void T_CORE_09_WheelZoomClampsAtMinAndMaxLimits()
        {
            // T-CORE-09 (CE-3, EC-4, F-07, RC-8)
            ViewState launch = CameraTunables.Default.LaunchView;
            ViewState state = launch;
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

            AssertStateExact(state, 0f, 0f, 3.0f);

            state = CameraRules.Step(in state, in wheelInCentered, in CameraTunables.Default);
            AssertStateExact(state, 0f, 0f, 3.0f);

            state = launch;
            var wheelOutCentered = new CameraInput
            {
                WheelDetents = -1,
                CursorU = 0.5f,
                CursorV = 0.5f,
            };

            for (int step = 1; step <= 5; step++)
            {
                state = CameraRules.Step(in state, in wheelOutCentered, in CameraTunables.Default);
            }

            AssertStateExact(state, 0f, 0f, 1.0f);

            state = CameraRules.Step(in state, in wheelOutCentered, in CameraTunables.Default);
            AssertStateExact(state, 0f, 0f, 1.0f);

            var wheelMegaIn = new CameraInput
            {
                WheelDetents = 100,
                CursorU = 0.5f,
                CursorV = 0.5f,
            };
            ViewState megaInState = CameraRules.Step(in launch, in wheelMegaIn, in CameraTunables.Default);
            Assert.That(megaInState.Zoom, Is.EqualTo(3.0f));

            var wheelMegaOut = new CameraInput
            {
                WheelDetents = -100,
                CursorU = 0.5f,
                CursorV = 0.5f,
            };
            ViewState megaOutState = CameraRules.Step(in launch, in wheelMegaOut, in CameraTunables.Default);
            Assert.That(megaOutState.Zoom, Is.EqualTo(1.0f));
        }

        [Test]
        public void T_CORE_10_KeyboardZoomRateAndCancel()
        {
            // T-CORE-10 (CE-3, EC-4, EC-7, F-07, RC-8)
            ViewState launch = CameraTunables.Default.LaunchView;
            var zoomIn = new CameraInput { ZoomInHeld = true, DeltaSeconds = 0.1f };
            AssertStateApprox(
                CameraRules.Step(in launch, in zoomIn, in CameraTunables.Default),
                0f,
                0f,
                1.65f);

            var midState = new ViewState(0f, 0f, 2f);
            var zoomBoth = new CameraInput { ZoomInHeld = true, ZoomOutHeld = true, DeltaSeconds = 0.1f };
            AssertStateBitIdentical(CameraRules.Step(in midState, in zoomBoth, in CameraTunables.Default), midState);

            var pannedState = new ViewState(100f, 50f, 3f);
            var zoomOut = new CameraInput { ZoomOutHeld = true, DeltaSeconds = 0.1f };
            AssertStateApprox(CameraRules.Step(in pannedState, in zoomOut, in CameraTunables.Default), 100f, 50f, 2.7f);
        }

        [Test]
        public void T_CORE_11_ZoomOutFromCornerEdgeAndOuterRegionRemainsInBounds()
        {
            // T-CORE-11 (CE-3, EC-4, EC-5, F-07, RC-8)
            var neCorner = new ViewState(2680f, 1560f, 3f);
            var keyZoomOut = new CameraInput { ZoomOutHeld = true, DeltaSeconds = 0.1f };

            // (a) Keyboard zoom out from NE corner for 11 steps
            AssertStateExact(StepRepeatedChecked(neCorner, keyZoomOut, 11), 2040f, 1200f, 1f);

            // (b) Wheel -1 with cursor (0, 0) and separately cursor (1, 1) for 13 steps each
            var wheelSw = new CameraInput { WheelDetents = -1, CursorU = 0f, CursorV = 0f };
            ViewState swAnchorEnd = StepRepeatedChecked(neCorner, wheelSw, 13);
            Assert.That(swAnchorEnd.CenterX, Is.EqualTo(2040f).Within(Tolerance));
            Assert.That(swAnchorEnd.CenterY, Is.EqualTo(1200f).Within(Tolerance));
            Assert.That(swAnchorEnd.Zoom, Is.EqualTo(1f));

            var wheelNe = new CameraInput { WheelDetents = -1, CursorU = 1f, CursorV = 1f };
            ViewState neAnchorEnd = StepRepeatedChecked(neCorner, wheelNe, 13);
            Assert.That(neAnchorEnd.CenterX, Is.EqualTo(2040f).Within(Tolerance));
            Assert.That(neAnchorEnd.CenterY, Is.EqualTo(1200f).Within(Tolerance));
            Assert.That(neAnchorEnd.Zoom, Is.EqualTo(1f));

            // (c) Off-center North edge preserves CenterX = 1000
            var northEdge = new ViewState(1000f, 1560f, 3f);
            AssertStateExact(StepRepeatedChecked(northEdge, keyZoomOut, 11), 1000f, 1200f, 1f);

            // (d) REGION_003 center stays put and never snaps back to REGION_000
            var region003 = new ViewState(1920f, 0f, 3f);
            AssertStateExact(StepRepeatedChecked(region003, keyZoomOut, 11), 1920f, 0f, 1f);
        }

        [Test]
        public void T_CORE_12_ResetPressedOverridesAllOtherInputsAndUsesZoomDefault()
        {
            // T-CORE-12 (CE-4, EC-6, F-07, RC-8)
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

            var neCorner = new ViewState(2680f, 1560f, 3f);
            AssertStateExact(CameraRules.Step(in neCorner, in input, in CameraTunables.Default), 0f, 0f, 1.5f);

            var swRegion = new ViewState(-1920f, -1080f, 2f);
            AssertStateExact(CameraRules.Step(in swRegion, in input, in CameraTunables.Default), 0f, 0f, 1.5f);

            var customFields = new CameraTunablesFields
            {
                SchemaVersion = 3,
                ZoomMax = 3.0f,
                ZoomDefault = 2.0f,
                WheelZoomStep = 1.10f,
                KeyZoomRatePerSec = 1.0f,
                KeyPanViewHeightsPerSec = 0.8f,
                PerimeterMistMarginCu = 120.0f,
            };
            Assert.That(CameraTunables.TryCreate(in customFields, out CameraTunables customTunables, out _), Is.True);
            AssertStateExact(CameraRules.Step(in neCorner, in input, in customTunables), 0f, 0f, 2.0f);
            AssertStateExact(CameraRules.Step(in swRegion, in input, in customTunables), 0f, 0f, 2.0f);
        }

        [Test]
        public void T_CORE_13_SanitizesDeltaTimeDragAndCursorInputs()
        {
            // T-CORE-13 (EC-8, RC-8)
            var pannedStart = new ViewState(0f, 0f, 3f);

            var largeDt = new CameraInput { PanRight = true, DeltaSeconds = 5.0f };
            AssertStateApprox(CameraRules.Step(in pannedStart, in largeDt, in CameraTunables.Default), 28.8f, 0f, 3f);

            var negativeDt = new CameraInput { PanRight = true, DeltaSeconds = -1f };
            AssertStateBitIdentical(CameraRules.Step(in pannedStart, in negativeDt, in CameraTunables.Default), pannedStart);

            var nanDt = new CameraInput { PanRight = true, DeltaSeconds = float.NaN };
            AssertStateBitIdentical(CameraRules.Step(in pannedStart, in nanDt, in CameraTunables.Default), pannedStart);

            var infDt = new CameraInput { PanRight = true, DeltaSeconds = float.PositiveInfinity };
            AssertStateBitIdentical(CameraRules.Step(in pannedStart, in infDt, in CameraTunables.Default), pannedStart);

            var nanDrag = new CameraInput
            {
                DragHeld = true,
                DragDeltaU = float.NaN,
                DragDeltaV = float.PositiveInfinity,
                PanRight = true,
                DeltaSeconds = 0.1f,
            };
            AssertStateBitIdentical(CameraRules.Step(in pannedStart, in nanDrag, in CameraTunables.Default), pannedStart);

            var infDrag = new CameraInput
            {
                DragHeld = true,
                DragDeltaU = float.PositiveInfinity,
                DragDeltaV = float.NaN,
                PanRight = true,
                DeltaSeconds = 0.1f,
            };
            AssertStateBitIdentical(CameraRules.Step(in pannedStart, in infDrag, in CameraTunables.Default), pannedStart);

            ViewState launch = CameraTunables.Default.LaunchView;
            var nanCursorWheel = new CameraInput
            {
                WheelDetents = 1,
                CursorU = float.NaN,
                CursorV = float.NaN,
            };
            ViewState afterNanCursor = CameraRules.Step(in launch, in nanCursorWheel, in CameraTunables.Default);
            AssertStateApprox(afterNanCursor, 0f, 0f, 1.65f);
            AssertInsideBounds(afterNanCursor);

            var outOfRangeCursorWheel = new CameraInput
            {
                WheelDetents = 1,
                CursorU = 2.0f,
                CursorV = -1.0f,
            };
            ViewState afterClampedCursor = CameraRules.Step(
                in launch,
                in outOfRangeCursorWheel,
                in CameraTunables.Default);
            AssertStateApprox(afterClampedCursor, 58.182f, -32.727f, 1.65f);
            AssertInsideBounds(afterClampedCursor);

            // Verify public CameraRules.Clamp sanitization and clamping for non-finite and out-of-range states.
            ViewState sanitizedZoom = CameraRules.Clamp(new ViewState(float.NaN, float.PositiveInfinity, float.NaN), in CameraTunables.Default);
            AssertStateExact(sanitizedZoom, 0f, 0f, 1.5f);

            ViewState clampedLowZoom = CameraRules.Clamp(new ViewState(2500f, 1500f, 0.5f), in CameraTunables.Default);
            AssertStateExact(clampedLowZoom, 2040f, 1200f, 1.0f);

            ViewState clampedHighZoom = CameraRules.Clamp(new ViewState(-3000f, -2000f, 5.0f), in CameraTunables.Default);
            AssertStateExact(clampedHighZoom, -2680f, -1560f, 3.0f);
        }

        [Test]
        public void T_CORE_14_CameraTunablesTryCreateValidatesSchemaAndInclusiveRanges()
        {
            // T-CORE-14 (F-07, RC-8)
            var v3Defaults = new CameraTunablesFields
            {
                SchemaVersion = 3,
                ZoomMax = 3.0f,
                ZoomDefault = 1.5f,
                WheelZoomStep = 1.10f,
                KeyZoomRatePerSec = 1.0f,
                KeyPanViewHeightsPerSec = 0.8f,
                PerimeterMistMarginCu = 120.0f,
            };
            bool okV3 = CameraTunables.TryCreate(in v3Defaults, out CameraTunables defaults, out string defaultReason);
            Assert.That(okV3, Is.True);
            Assert.That(defaultReason, Is.Empty);
            Assert.That(defaults, Is.EqualTo(CameraTunables.Default));
            Assert.That(defaults.LaunchView, Is.EqualTo(new ViewState(0f, 0f, 1.5f)));

            // Invalid zoomDefault in v3: 0.9, 3.1, NaN
            float[] badZoomDefaults = { 0.9f, 3.1f, float.NaN, float.PositiveInfinity };
            for (int i = 0; i < badZoomDefaults.Length; i++)
            {
                CameraTunablesFields bad = v3Defaults;
                bad.ZoomDefault = badZoomDefaults[i];
                Assert.That(CameraTunables.TryCreate(in bad, out _, out string badZoomDefaultReason), Is.False);
                Assert.That(badZoomDefaultReason, Is.EqualTo("invalid zoomDefault"));
            }

            // v3 with zoomMax 1.2 and zoomDefault 1.2
            CameraTunablesFields v3Tight = v3Defaults;
            v3Tight.ZoomMax = 1.2f;
            v3Tight.ZoomDefault = 1.2f;
            Assert.That(CameraTunables.TryCreate(in v3Tight, out CameraTunables tightTunables, out _), Is.True);
            Assert.That(tightTunables.ZoomMax, Is.EqualTo(1.2f));
            Assert.That(tightTunables.ZoomDefault, Is.EqualTo(1.2f));

            // v2 ignores ZoomDefault (even NaN) and resolves to min(1.5, zoomMax)
            var v2Max2 = new CameraTunablesFields
            {
                SchemaVersion = 2,
                ZoomMax = 2.0f,
                ZoomDefault = float.NaN,
                WheelZoomStep = 1.10f,
                KeyZoomRatePerSec = 1.0f,
                KeyPanViewHeightsPerSec = 0.8f,
                PerimeterMistMarginCu = 120.0f,
            };
            Assert.That(CameraTunables.TryCreate(in v2Max2, out CameraTunables v2Compat2, out string v2Reason2), Is.True);
            Assert.That(v2Reason2, Is.Empty);
            Assert.That(v2Compat2.ZoomMax, Is.EqualTo(2.0f));
            Assert.That(v2Compat2.ZoomDefault, Is.EqualTo(1.5f));

            CameraTunablesFields v2Max12 = v2Max2;
            v2Max12.ZoomMax = 1.2f;
            Assert.That(CameraTunables.TryCreate(in v2Max12, out CameraTunables v2Compat12, out _), Is.True);
            Assert.That(v2Compat12.ZoomMax, Is.EqualTo(1.2f));
            Assert.That(v2Compat12.ZoomDefault, Is.EqualTo(1.2f));

            // v1 backward compatibility ignores perimeterMistMarginCu and zoomDefault (even NaN)
            var v1Fields = new CameraTunablesFields
            {
                SchemaVersion = 1,
                ZoomMax = 3.0f,
                ZoomDefault = float.NaN,
                WheelZoomStep = 1.10f,
                KeyZoomRatePerSec = 1.0f,
                KeyPanViewHeightsPerSec = 0.8f,
                PerimeterMistMarginCu = float.NaN,
            };
            bool okV1 = CameraTunables.TryCreate(in v1Fields, out CameraTunables v1Compat, out string v1Reason);
            Assert.That(okV1, Is.True);
            Assert.That(v1Reason, Is.Empty);
            Assert.That(v1Compat.PerimeterMistMarginCu, Is.EqualTo(120.0f));
            Assert.That(v1Compat.ZoomDefault, Is.EqualTo(1.5f));
            Assert.That(v1Compat, Is.EqualTo(CameraTunables.Default));

            // Unsupported schema versions 0 and 4
            CameraTunablesFields v0Fields = v3Defaults;
            v0Fields.SchemaVersion = 0;
            Assert.That(CameraTunables.TryCreate(in v0Fields, out _, out string v0Reason), Is.False);
            Assert.That(v0Reason, Is.EqualTo("unsupported schemaVersion"));

            CameraTunablesFields v4Fields = v3Defaults;
            v4Fields.SchemaVersion = 4;
            Assert.That(CameraTunables.TryCreate(in v4Fields, out _, out string v4Reason), Is.False);
            Assert.That(v4Reason, Is.EqualTo("unsupported schemaVersion"));

            // Boundary inclusive minimums and maximums
            var minFields = new CameraTunablesFields
            {
                SchemaVersion = 3,
                ZoomMax = 1.0f,
                ZoomDefault = 1.0f,
                WheelZoomStep = 1.01f,
                KeyZoomRatePerSec = 0.1f,
                KeyPanViewHeightsPerSec = 0.1f,
                PerimeterMistMarginCu = 40.0f,
            };
            Assert.That(CameraTunables.TryCreate(in minFields, out CameraTunables minTunables, out _), Is.True);
            Assert.That(minTunables.ZoomMax, Is.EqualTo(1.0f));
            Assert.That(minTunables.ZoomDefault, Is.EqualTo(1.0f));
            Assert.That(minTunables.WheelZoomStep, Is.EqualTo(1.01f));
            Assert.That(minTunables.KeyZoomRatePerSec, Is.EqualTo(0.1f));
            Assert.That(minTunables.KeyPanViewHeightsPerSec, Is.EqualTo(0.1f));
            Assert.That(minTunables.PerimeterMistMarginCu, Is.EqualTo(40.0f));

            var maxFields = new CameraTunablesFields
            {
                SchemaVersion = 3,
                ZoomMax = 4.0f,
                ZoomDefault = 4.0f,
                WheelZoomStep = 2.0f,
                KeyZoomRatePerSec = 5.0f,
                KeyPanViewHeightsPerSec = 5.0f,
                PerimeterMistMarginCu = 140.0f,
            };
            Assert.That(CameraTunables.TryCreate(in maxFields, out CameraTunables maxTunables, out _), Is.True);
            Assert.That(maxTunables.ZoomMax, Is.EqualTo(4.0f));
            Assert.That(maxTunables.ZoomDefault, Is.EqualTo(4.0f));
            Assert.That(maxTunables.WheelZoomStep, Is.EqualTo(2.0f));
            Assert.That(maxTunables.KeyZoomRatePerSec, Is.EqualTo(5.0f));
            Assert.That(maxTunables.KeyPanViewHeightsPerSec, Is.EqualTo(5.0f));
            Assert.That(maxTunables.PerimeterMistMarginCu, Is.EqualTo(140.0f));

            AssertInvalidFieldCases(0, 0.99f, 4.01f, "zoomMax");
            AssertInvalidFieldCases(1, 0.99f, 3.01f, "zoomDefault");
            AssertInvalidFieldCases(2, 1.009f, 2.01f, "wheelZoomStep");
            AssertInvalidFieldCases(3, 0.09f, 5.01f, "keyZoomRatePerSec");
            AssertInvalidFieldCases(4, 0.09f, 5.01f, "keyPanViewHeightsPerSec");
            AssertInvalidFieldCases(5, 39.99f, 140.01f, "perimeterMistMarginCu");
        }

        [Test]
        public void T_CORE_15_RandomFuzzOneHundredThousandStepsMaintainsInvariants()
        {
            // T-CORE-15 (F-07, RC-8)
            var rng = new Random(12345);
            ViewState state = CameraTunables.Default.LaunchView;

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

        [Test]
        public void T_CORE_18_WorldBoundsMaxCenterOffsetLeavesMistBufferAndLaunchHasZeroMist()
        {
            // T-CORE-18 (F-07, EC-5, RC-7)
            Assert.That(WorldBounds.RegionColumns, Is.EqualTo(3));
            Assert.That(WorldBounds.RegionRows, Is.EqualTo(3));
            Assert.That(WorldBounds.RegionCount, Is.EqualTo(9));
            Assert.That(WorldBounds.WorldWidth, Is.EqualTo(5760f));
            Assert.That(WorldBounds.WorldHeight, Is.EqualTo(3240f));
            Assert.That(WorldBounds.WorldHalfWidth, Is.EqualTo(2880f));
            Assert.That(WorldBounds.WorldHalfHeight, Is.EqualTo(1620f));
            Assert.That(WorldBounds.MistBandDepthCu, Is.EqualTo(160f));

            float[] zooms = { 1.0f, 1.5f, 3.0f, 4.0f };
            float[] margins = { 40.0f, 120.0f, 140.0f };

            for (int zi = 0; zi < zooms.Length; zi++)
            {
                for (int mi = 0; mi < margins.Length; mi++)
                {
                    float z = zooms[zi];
                    float m = margins[mi];
                    WorldBounds.ComputeMaxCenterOffset(z, m, out float maxOffsetX, out float maxOffsetY);

                    float outerEdgeX = maxOffsetX + (960f / z);
                    float outerEdgeY = maxOffsetY + (540f / z);
                    Assert.That(outerEdgeX, Is.EqualTo(2880f + m));
                    Assert.That(outerEdgeY, Is.EqualTo(1620f + m));
                    Assert.That(outerEdgeX, Is.LessThan(3040f));
                    Assert.That(outerEdgeY, Is.LessThan(1780f));
                }
            }

            // At launch view (0, 0, 1.5), visible viewport [-640, 640] x [-360, 360] lies strictly inside REGION_000 ([-960, 960] x [-540, 540]).
            ViewState launch = CameraTunables.Default.LaunchView;
            float launchHalfW = ReferenceCanvas.HalfWidth / launch.Zoom;
            float launchHalfH = ReferenceCanvas.HalfHeight / launch.Zoom;
            Assert.That(launchHalfW, Is.EqualTo(640f));
            Assert.That(launchHalfH, Is.EqualTo(360f));
            Assert.That(launchHalfW, Is.LessThan(ReferenceCanvas.HalfWidth));
            Assert.That(launchHalfH, Is.LessThan(ReferenceCanvas.HalfHeight));
            Assert.That(launchHalfW, Is.LessThan(WorldBounds.WorldHalfWidth));
            Assert.That(launchHalfH, Is.LessThan(WorldBounds.WorldHalfHeight));
        }

        private static void AssertBorderClamp(ViewState start, CameraInput input, float expectedX, float expectedY)
        {
            ViewState state = start;
            for (int i = 0; i < 3; i++)
            {
                state = CameraRules.Step(in state, in input, in CameraTunables.Default);
                AssertInsideBounds(state);
            }

            AssertStateExact(state, expectedX, expectedY, start.Zoom);

            state = CameraRules.Step(in state, in input, in CameraTunables.Default);
            AssertStateExact(state, expectedX, expectedY, start.Zoom);
        }

        private static ViewState StepRepeatedChecked(ViewState start, CameraInput input, int steps)
        {
            ViewState state = start;
            for (int i = 0; i < steps; i++)
            {
                state = CameraRules.Step(in state, in input, in CameraTunables.Default);
                AssertInsideBounds(state);
            }

            return state;
        }

        private static void AssertInvalidFieldCases(int fieldIndex, float belowMin, float aboveMax, string fieldName)
        {
            float[] badValues = { belowMin, aboveMax, float.NaN, float.PositiveInfinity };
            for (int i = 0; i < badValues.Length; i++)
            {
                float[] args = { 3.0f, 1.5f, 1.10f, 1.0f, 0.8f, 120.0f };
                args[fieldIndex] = badValues[i];
                var fields = new CameraTunablesFields
                {
                    SchemaVersion = 3,
                    ZoomMax = args[0],
                    ZoomDefault = args[1],
                    WheelZoomStep = args[2],
                    KeyZoomRatePerSec = args[3],
                    KeyPanViewHeightsPerSec = args[4],
                    PerimeterMistMarginCu = args[5],
                };
                bool ok = CameraTunables.TryCreate(in fields, out _, out string reason);
                Assert.That(ok, Is.False);
                Assert.That(reason, Is.EqualTo("invalid " + fieldName));
            }
        }
    }
}
