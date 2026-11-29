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
        public void T_CORE_02_PanAndDragAtDefaultZoomMoveImmediately()
        {
            // T-CORE-02 (CE-1, CE-2, EC-1, F-01, F-04, RC-7)
            ViewState start = ViewState.Default;

            AssertStateApprox(
                CameraRules.Step(in start, new CameraInput { PanRight = true, DeltaSeconds = 0.1f }, in CameraTunables.Default),
                86.4f,
                0f,
                1f);
            AssertStateApprox(
                CameraRules.Step(in start, new CameraInput { PanLeft = true, DeltaSeconds = 0.1f }, in CameraTunables.Default),
                -86.4f,
                0f,
                1f);
            AssertStateApprox(
                CameraRules.Step(in start, new CameraInput { PanUp = true, DeltaSeconds = 0.1f }, in CameraTunables.Default),
                0f,
                86.4f,
                1f);
            AssertStateApprox(
                CameraRules.Step(in start, new CameraInput { PanDown = true, DeltaSeconds = 0.1f }, in CameraTunables.Default),
                0f,
                -86.4f,
                1f);
            AssertStateApprox(
                CameraRules.Step(
                    in start,
                    new CameraInput { PanRight = true, PanUp = true, DeltaSeconds = 0.1f },
                    in CameraTunables.Default),
                61.094f,
                61.094f,
                1f);

            var drag = new CameraInput
            {
                DragHeld = true,
                DragDeltaU = 0.25f,
                DeltaSeconds = 0.1f,
            };
            AssertStateApprox(CameraRules.Step(in start, in drag, in CameraTunables.Default), -480f, 0f, 1f);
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
            // T-CORE-04 (CE-1, EC-2, F-03, F-04, RC-7)
            AssertBorderClamp(new ViewState(2000f, 0f, 1f), new CameraInput { PanRight = true, DeltaSeconds = 0.1f }, 2040f, 0f);
            AssertBorderClamp(new ViewState(-2000f, 0f, 1f), new CameraInput { PanLeft = true, DeltaSeconds = 0.1f }, -2040f, 0f);
            AssertBorderClamp(new ViewState(0f, 1150f, 1f), new CameraInput { PanUp = true, DeltaSeconds = 0.1f }, 0f, 1200f);
            AssertBorderClamp(new ViewState(0f, -1150f, 1f), new CameraInput { PanDown = true, DeltaSeconds = 0.1f }, 0f, -1200f);

            AssertBorderClamp(new ViewState(2500f, 0f, 2f), new CameraInput { PanRight = true, DeltaSeconds = 0.1f }, 2520f, 0f);
            AssertBorderClamp(new ViewState(-2500f, 0f, 2f), new CameraInput { PanLeft = true, DeltaSeconds = 0.1f }, -2520f, 0f);
            AssertBorderClamp(new ViewState(0f, 1450f, 2f), new CameraInput { PanUp = true, DeltaSeconds = 0.1f }, 0f, 1470f);
            AssertBorderClamp(new ViewState(0f, -1450f, 2f), new CameraInput { PanDown = true, DeltaSeconds = 0.1f }, 0f, -1470f);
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
            // T-CORE-06 (CE-2, F-04, RC-7)
            var originZoomed = new ViewState(0f, 0f, 2f);
            var dragLeft = new CameraInput { DragHeld = true, DragDeltaU = 0.25f, DeltaSeconds = 0.016f };
            AssertStateApprox(CameraRules.Step(in originZoomed, in dragLeft, in CameraTunables.Default), -240f, 0f, 2f);

            var nearNorthBorder = new ViewState(0f, 1400f, 2f);
            var dragUpExact = new CameraInput { DragHeld = true, DragDeltaV = -0.5f, DeltaSeconds = 0.016f };
            AssertStateExact(CameraRules.Step(in nearNorthBorder, in dragUpExact, in CameraTunables.Default), 0f, 1470f, 2f);

            var dragUpClamped = new CameraInput { DragHeld = true, DragDeltaV = -0.9f, DeltaSeconds = 0.016f };
            AssertStateExact(CameraRules.Step(in nearNorthBorder, in dragUpClamped, in CameraTunables.Default), 0f, 1470f, 2f);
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
        public void T_CORE_11_ZoomOutFromCornerEdgeAndOuterRegionRemainsInBounds()
        {
            // T-CORE-11 (CE-3, EC-2, EC-3, F-03, F-04, RC-7)
            var neCorner = new ViewState(2520f, 1470f, 2f);
            var keyZoomOut = new CameraInput { ZoomOutHeld = true, DeltaSeconds = 0.1f };

            // (a) Keyboard zoom out from NE corner for 7 steps
            AssertStateExact(StepRepeatedChecked(neCorner, keyZoomOut, 7), 2040f, 1200f, 1f);

            // (b) Wheel -1 with cursor (0, 0) and separately cursor (1, 1) for 8 steps each
            var wheelSw = new CameraInput { WheelDetents = -1, CursorU = 0f, CursorV = 0f };
            AssertStateExact(StepRepeatedChecked(neCorner, wheelSw, 8), 2040f, 1200f, 1f);

            var wheelNe = new CameraInput { WheelDetents = -1, CursorU = 1f, CursorV = 1f };
            ViewState neAnchorEnd = StepRepeatedChecked(neCorner, wheelNe, 8);
            Assert.That(neAnchorEnd.CenterX, Is.EqualTo(2040f).Within(Tolerance));
            Assert.That(neAnchorEnd.CenterY, Is.EqualTo(1200f).Within(Tolerance));
            Assert.That(neAnchorEnd.Zoom, Is.EqualTo(1f));

            // (c) Off-center North edge preserves CenterX = 1000
            var northEdge = new ViewState(1000f, 1470f, 2f);
            AssertStateExact(StepRepeatedChecked(northEdge, keyZoomOut, 7), 1000f, 1200f, 1f);

            // (d) REGION_003 center stays put and never snaps back to REGION_000
            var region003 = new ViewState(1920f, 0f, 2f);
            AssertStateExact(StepRepeatedChecked(region003, keyZoomOut, 7), 1920f, 0f, 1f);
        }

        [Test]
        public void T_CORE_12_ResetPressedOverridesAllOtherInputs()
        {
            // T-CORE-12 (CE-4, EC-4, F-04, RC-7)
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

            var neCorner = new ViewState(2520f, 1470f, 2f);
            AssertStateExact(CameraRules.Step(in neCorner, in input, in CameraTunables.Default), 0f, 0f, 1f);

            var swRegion = new ViewState(-1920f, -1080f, 1.5f);
            AssertStateExact(CameraRules.Step(in swRegion, in input, in CameraTunables.Default), 0f, 0f, 1f);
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
            // T-CORE-14 (F-04)
            bool okV2 = CameraTunables.TryCreate(
                2,
                2.0f,
                1.10f,
                1.0f,
                0.8f,
                120.0f,
                out CameraTunables defaults,
                out string defaultReason);
            Assert.That(okV2, Is.True);
            Assert.That(defaultReason, Is.Empty);
            Assert.That(defaults, Is.EqualTo(CameraTunables.Default));

            // v1 backward compatibility ignores perimeterMistMarginCu even when NaN and defaults to 120.0f
            bool okV1 = CameraTunables.TryCreate(
                1,
                2.0f,
                1.10f,
                1.0f,
                0.8f,
                float.NaN,
                out CameraTunables v1Compat,
                out string v1Reason);
            Assert.That(okV1, Is.True);
            Assert.That(v1Reason, Is.Empty);
            Assert.That(v1Compat.PerimeterMistMarginCu, Is.EqualTo(120.0f));
            Assert.That(v1Compat, Is.EqualTo(CameraTunables.Default));

            Assert.That(CameraTunables.TryCreate(0, 2.0f, 1.10f, 1.0f, 0.8f, 120.0f, out _, out string v0Reason), Is.False);
            Assert.That(v0Reason, Is.EqualTo("unsupported schemaVersion"));
            Assert.That(CameraTunables.TryCreate(3, 2.0f, 1.10f, 1.0f, 0.8f, 120.0f, out _, out string v3Reason), Is.False);
            Assert.That(v3Reason, Is.EqualTo("unsupported schemaVersion"));

            // Boundary inclusive minimums and maximums
            Assert.That(CameraTunables.TryCreate(2, 1.0f, 1.01f, 0.1f, 0.1f, 40.0f, out CameraTunables minTunables, out _), Is.True);
            Assert.That(minTunables.ZoomMax, Is.EqualTo(1.0f));
            Assert.That(minTunables.WheelZoomStep, Is.EqualTo(1.01f));
            Assert.That(minTunables.KeyZoomRatePerSec, Is.EqualTo(0.1f));
            Assert.That(minTunables.KeyPanViewHeightsPerSec, Is.EqualTo(0.1f));
            Assert.That(minTunables.PerimeterMistMarginCu, Is.EqualTo(40.0f));

            Assert.That(CameraTunables.TryCreate(2, 4.0f, 2.0f, 5.0f, 5.0f, 140.0f, out CameraTunables maxTunables, out _), Is.True);
            Assert.That(maxTunables.ZoomMax, Is.EqualTo(4.0f));
            Assert.That(maxTunables.WheelZoomStep, Is.EqualTo(2.0f));
            Assert.That(maxTunables.KeyZoomRatePerSec, Is.EqualTo(5.0f));
            Assert.That(maxTunables.KeyPanViewHeightsPerSec, Is.EqualTo(5.0f));
            Assert.That(maxTunables.PerimeterMistMarginCu, Is.EqualTo(140.0f));

            AssertInvalidFieldCases(0, 0.99f, 4.01f, "zoomMax");
            AssertInvalidFieldCases(1, 1.009f, 2.01f, "wheelZoomStep");
            AssertInvalidFieldCases(2, 0.09f, 5.01f, "keyZoomRatePerSec");
            AssertInvalidFieldCases(3, 0.09f, 5.01f, "keyPanViewHeightsPerSec");
            AssertInvalidFieldCases(4, 39.99f, 140.01f, "perimeterMistMarginCu");
        }

        [Test]
        public void T_CORE_15_RandomFuzzOneHundredThousandStepsMaintainsInvariants()
        {
            // T-CORE-15 (EC-2, F-03, F-04, RC-7)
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

        [Test]
        public void T_CORE_18_WorldBoundsMaxCenterOffsetLeavesMistBufferAndLaunchHasZeroMist()
        {
            // T-CORE-18 (F-03, EC-2, RC-5, RC-8)
            Assert.That(WorldBounds.RegionColumns, Is.EqualTo(3));
            Assert.That(WorldBounds.RegionRows, Is.EqualTo(3));
            Assert.That(WorldBounds.RegionCount, Is.EqualTo(9));
            Assert.That(WorldBounds.WorldWidth, Is.EqualTo(5760f));
            Assert.That(WorldBounds.WorldHeight, Is.EqualTo(3240f));
            Assert.That(WorldBounds.WorldHalfWidth, Is.EqualTo(2880f));
            Assert.That(WorldBounds.WorldHalfHeight, Is.EqualTo(1620f));
            Assert.That(WorldBounds.MistBandDepthCu, Is.EqualTo(160f));

            float[] zooms = { 1.0f, 2.0f, 4.0f };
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

            // At z = 1 default (0, 0, 1), visible viewport [-960, 960] x [-540, 540] is strictly inside 3x3 world
            Assert.That(ReferenceCanvas.HalfWidth, Is.LessThan(WorldBounds.WorldHalfWidth));
            Assert.That(ReferenceCanvas.HalfHeight, Is.LessThan(WorldBounds.WorldHalfHeight));
        }

        private static void AssertBorderClamp(ViewState start, CameraInput input, float expectedX, float expectedY)
        {
            ViewState state = start;
            for (int i = 0; i < 3; i++)
            {
                state = CameraRules.Step(in state, in input, in CameraTunables.Default);
                AssertStateExact(state, expectedX, expectedY, start.Zoom);
            }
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
                float[] args = { 2.0f, 1.10f, 1.0f, 0.8f, 120.0f };
                args[fieldIndex] = badValues[i];
                bool ok = CameraTunables.TryCreate(
                    2,
                    args[0],
                    args[1],
                    args[2],
                    args[3],
                    args[4],
                    out _,
                    out string reason);
                Assert.That(ok, Is.False);
                Assert.That(reason, Is.EqualTo("invalid " + fieldName));
            }
        }
    }
}
