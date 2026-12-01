using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using NUnit.Framework;

namespace Murim.Tests.Editor.Art
{
    [Category("Art")]
    public sealed class ArtAnalyzerTests
    {
        private const double Tolerance = 0.001;

        [Test]
        public void T_ART_06a_JoinRoughnessDetectsDuplicatedStepAndBlendedLines()
        {
            // T-ART-06(a)
            const int lineCount = 80;
            const int lineLength = 2048;

            float[] baseStack = CreateRandomLuminanceStack(lineCount, lineLength, seed: 4040);
            int[] tested = ArtContinuityAnalyzer.CreateJoinTestedPairs();
            int[] baseline = ArtContinuityAnalyzer.CreateJoinBaselinePairs();

            // 1. Unmodified base passes join layout.
            double[] baseRoughness = ArtContinuityAnalyzer.PairRoughness(baseStack, lineCount, lineLength);
            bool basePass = ArtContinuityAnalyzer.RatiosWithin(
                baseRoughness,
                tested,
                baseline,
                ArtContinuityAnalyzer.JoinLowBound,
                ArtContinuityAnalyzer.JoinHighBound,
                out double baseWorst);
            Assert.That(basePass, Is.True, $"Unmodified base should pass (worstRatio={baseWorst:F4}).");
            Assert.That(baseWorst, Is.InRange(ArtContinuityAnalyzer.JoinLowBound, ArtContinuityAnalyzer.JoinHighBound));

            // 2. Line 40 copied from line 39 fails with worstRatio < 0.50.
            float[] duplicated = (float[])baseStack.Clone();
            Array.Copy(baseStack, 39 * lineLength, duplicated, 40 * lineLength, lineLength);
            double[] dupRoughness = ArtContinuityAnalyzer.PairRoughness(duplicated, lineCount, lineLength);
            bool dupPass = ArtContinuityAnalyzer.RatiosWithin(
                dupRoughness,
                tested,
                baseline,
                ArtContinuityAnalyzer.JoinLowBound,
                ArtContinuityAnalyzer.JoinHighBound,
                out double dupWorst);
            Assert.That(dupPass, Is.False);
            Assert.That(dupWorst, Is.LessThan(0.50));

            // 3. Lines 40..79 raised by 60 fails with worstRatio > 2.00.
            float[] stepped = (float[])baseStack.Clone();
            for (int line = 40; line < lineCount; line++)
            {
                int rowOffset = line * lineLength;
                for (int k = 0; k < lineLength; k++)
                {
                    stepped[rowOffset + k] += 60f;
                }
            }

            double[] stepRoughness = ArtContinuityAnalyzer.PairRoughness(stepped, lineCount, lineLength);
            bool stepPass = ArtContinuityAnalyzer.RatiosWithin(
                stepRoughness,
                tested,
                baseline,
                ArtContinuityAnalyzer.JoinLowBound,
                ArtContinuityAnalyzer.JoinHighBound,
                out double stepWorst);
            Assert.That(stepPass, Is.False);
            Assert.That(stepWorst, Is.GreaterThan(2.00));

            // 4. Lines 38..41 each replaced by mean of itself and its two base neighbors fails with worstRatio < 0.50.
            float[] blended = (float[])baseStack.Clone();
            for (int line = 38; line <= 41; line++)
            {
                int prevOffset = (line - 1) * lineLength;
                int currOffset = line * lineLength;
                int nextOffset = (line + 1) * lineLength;
                for (int k = 0; k < lineLength; k++)
                {
                    blended[currOffset + k] = (baseStack[prevOffset + k]
                        + baseStack[currOffset + k]
                        + baseStack[nextOffset + k]) / 3f;
                }
            }

            double[] blendRoughness = ArtContinuityAnalyzer.PairRoughness(blended, lineCount, lineLength);
            bool blendPass = ArtContinuityAnalyzer.RatiosWithin(
                blendRoughness,
                tested,
                baseline,
                ArtContinuityAnalyzer.JoinLowBound,
                ArtContinuityAnalyzer.JoinHighBound,
                out double blendWorst);
            Assert.That(blendPass, Is.False);
            Assert.That(blendWorst, Is.LessThan(0.50));
        }

        [Test]
        public void T_ART_06b_OuterEdgeRoughnessAppliesLowBoundOnly()
        {
            // T-ART-06(b)
            const int lineCount = 40;
            const int lineLength = 2048;

            float[] fullBase = CreateRandomLuminanceStack(80, lineLength, seed: 4040);
            var edgeBase = new float[lineCount * lineLength];
            Array.Copy(fullBase, 0, edgeBase, 0, edgeBase.Length);

            int[] tested = ArtContinuityAnalyzer.CreateOuterEdgeTestedPairs();
            int[] baseline = ArtContinuityAnalyzer.CreateOuterEdgeBaselinePairs();

            // 1. Unmodified base passes outer-edge layout.
            double[] baseRoughness = ArtContinuityAnalyzer.PairRoughness(edgeBase, lineCount, lineLength);
            bool basePass = ArtContinuityAnalyzer.RatiosWithin(
                baseRoughness,
                tested,
                baseline,
                ArtContinuityAnalyzer.OuterEdgeLowBound,
                double.PositiveInfinity,
                out double baseWorst);
            Assert.That(basePass, Is.True, $"Outer-edge base should pass (worstRatio={baseWorst:F4}).");

            // 2. Line 1 copied from line 0 fails.
            float[] duplicated = (float[])edgeBase.Clone();
            Array.Copy(edgeBase, 0, duplicated, lineLength, lineLength);
            double[] dupRoughness = ArtContinuityAnalyzer.PairRoughness(duplicated, lineCount, lineLength);
            bool dupPass = ArtContinuityAnalyzer.RatiosWithin(
                dupRoughness,
                tested,
                baseline,
                ArtContinuityAnalyzer.OuterEdgeLowBound,
                double.PositiveInfinity,
                out double dupWorst);
            Assert.That(dupPass, Is.False);
            Assert.That(dupWorst, Is.LessThan(0.50));

            // 3. Line 0 raised by 60 passes because only the low bound applies to outer edges.
            float[] raised = (float[])edgeBase.Clone();
            for (int k = 0; k < lineLength; k++)
            {
                raised[k] += 60f;
            }

            double[] raisedRoughness = ArtContinuityAnalyzer.PairRoughness(raised, lineCount, lineLength);
            bool raisedPass = ArtContinuityAnalyzer.RatiosWithin(
                raisedRoughness,
                tested,
                baseline,
                ArtContinuityAnalyzer.OuterEdgeLowBound,
                double.PositiveInfinity,
                out double raisedWorst);
            Assert.That(raisedPass, Is.True);
            Assert.That(raisedWorst, Is.GreaterThan(2.00));
        }

        [Test]
        public void T_ART_06c_ConstantStackFailsLowBaselineMedian()
        {
            // T-ART-06(c)
            const int lineCount = 80;
            const int lineLength = 2048;

            var constantStack = new float[lineCount * lineLength];
            for (int i = 0; i < constantStack.Length; i++)
            {
                constantStack[i] = 128f;
            }

            double[] roughness = ArtContinuityAnalyzer.PairRoughness(constantStack, lineCount, lineLength);
            bool pass = ArtContinuityAnalyzer.RatiosWithin(
                roughness,
                ArtContinuityAnalyzer.CreateJoinTestedPairs(),
                ArtContinuityAnalyzer.CreateJoinBaselinePairs(),
                ArtContinuityAnalyzer.JoinLowBound,
                ArtContinuityAnalyzer.JoinHighBound,
                out double worstRatio);

            Assert.That(pass, Is.False);
            Assert.That(worstRatio, Is.EqualTo(0.0));
        }

        [Test]
        public void T_ART_06_RatiosWithinRejectsNonFiniteTestedValuesAndNanBounds()
        {
            // Regression: +Infinity tested roughness must fail even when high == +Infinity (outer-edge layout).
            double[] m = { 2.0, 2.0, 2.0, 2.0, double.PositiveInfinity };
            int[] baseline = { 0, 1, 2, 3 };
            int[] tested = { 4 };

            bool infPass = ArtContinuityAnalyzer.RatiosWithin(
                m,
                tested,
                baseline,
                ArtContinuityAnalyzer.OuterEdgeLowBound,
                double.PositiveInfinity,
                out _);
            Assert.That(infPass, Is.False);

            double[] finiteM = { 2.0, 2.0, 2.0, 2.0, 2.0 };
            bool nanLowPass = ArtContinuityAnalyzer.RatiosWithin(finiteM, tested, baseline, double.NaN, 2.0, out double nanLowWorst);
            Assert.That(nanLowPass, Is.False);
            Assert.That(nanLowWorst, Is.EqualTo(0.0));

            bool nanHighPass = ArtContinuityAnalyzer.RatiosWithin(finiteM, tested, baseline, 0.5, double.NaN, out double nanHighWorst);
            Assert.That(nanHighPass, Is.False);
            Assert.That(nanHighWorst, Is.EqualTo(0.0));
        }

        [Test]
        public void T_ART_06d_MeanSharpnessAndToLuminanceMatchSpecValues()
        {
            // T-ART-06(d)
            const int size = 64;

            float[] checker140 = CreateCheckerboard(size, size, 100f, 140f);
            float[] checker120 = CreateCheckerboard(size, size, 100f, 120f);
            float[] checker124 = CreateCheckerboard(size, size, 100f, 124f);
            float[] flat100 = CreateCheckerboard(size, size, 100f, 100f);

            double sharp140 = ArtContinuityAnalyzer.MeanSharpness(checker140, size, size);
            double sharp120 = ArtContinuityAnalyzer.MeanSharpness(checker120, size, size);
            double sharp124 = ArtContinuityAnalyzer.MeanSharpness(checker124, size, size);
            double sharpFlat = ArtContinuityAnalyzer.MeanSharpness(flat100, size, size);

            Assert.That(sharp140, Is.EqualTo(160.0).Within(Tolerance));
            Assert.That(sharp120, Is.EqualTo(80.0).Within(Tolerance));
            Assert.That(sharp124, Is.EqualTo(96.0).Within(Tolerance));
            Assert.That(sharpFlat, Is.EqualTo(0.0).Within(Tolerance));

            double lowRatio = sharp120 / sharp140;
            double highRatio = sharp124 / sharp140;
            Assert.That(lowRatio, Is.EqualTo(0.50).Within(Tolerance));
            Assert.That(lowRatio, Is.LessThan(0.55));
            Assert.That(highRatio, Is.EqualTo(0.60).Within(Tolerance));
            Assert.That(highRatio, Is.GreaterThan(0.55));

            // Verify Rec. 709 luminance conversion in ToLuminance.
            byte[] rgb =
            {
                255, 0, 0,
                0, 255, 0,
                0, 0, 255,
                100, 150, 200,
            };
            float[] lum = ArtContinuityAnalyzer.ToLuminance(rgb, 2, 2);
            Assert.That(lum[0], Is.EqualTo(0.2126f * 255f).Within(0.001f));
            Assert.That(lum[1], Is.EqualTo(0.7152f * 255f).Within(0.001f));
            Assert.That(lum[2], Is.EqualTo(0.0722f * 255f).Within(0.001f));
            Assert.That(
                lum[3],
                Is.EqualTo((0.2126f * 100f) + (0.7152f * 150f) + (0.0722f * 200f)).Within(0.001f));
        }

        [Test]
        public void T_ART_06e_BottomFlatShareMeasuresFlatSlopedAndEmptyCutouts()
        {
            // T-ART-06(e)
            const int width = 100;
            const int height = 20;

            // Flat bottom at row 15 across all 100 columns.
            var flatRgba = new byte[width * height * 4];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y <= 15; y++)
                {
                    int idx = ((y * width) + x) * 4;
                    flatRgba[idx] = 80;
                    flatRgba[idx + 1] = 120;
                    flatRgba[idx + 2] = 60;
                    flatRgba[idx + 3] = 255;
                }
            }

            double flatShare = ArtContinuityAnalyzer.BottomFlatShare(flatRgba, width, height, out int flatCols);
            Assert.That(flatCols, Is.EqualTo(100));
            Assert.That(flatShare, Is.EqualTo(1.00).Within(Tolerance));

            // Bottom row y = x mod 10 across 100 columns.
            var modRgba = new byte[width * height * 4];
            for (int x = 0; x < width; x++)
            {
                int bottomY = x % 10;
                for (int y = 0; y <= bottomY; y++)
                {
                    int idx = ((y * width) + x) * 4;
                    modRgba[idx] = 80;
                    modRgba[idx + 1] = 120;
                    modRgba[idx + 2] = 60;
                    modRgba[idx + 3] = 255;
                }
            }

            double modShare = ArtContinuityAnalyzer.BottomFlatShare(modRgba, width, height, out int modCols);
            Assert.That(modCols, Is.EqualTo(100));
            Assert.That(modShare, Is.EqualTo(0.30).Within(Tolerance));

            // Fully transparent cutout yields 0 painted columns and 0.0 share.
            var emptyRgba = new byte[width * height * 4];
            double emptyShare = ArtContinuityAnalyzer.BottomFlatShare(emptyRgba, width, height, out int emptyCols);
            Assert.That(emptyCols, Is.EqualTo(0));
            Assert.That(emptyShare, Is.EqualTo(0.0));
        }

        [Test]
        public void T_ART_06f_CutoutContentHashNormalizesTransparentPixels()
        {
            // T-ART-06(f)
            const int size = 16;
            byte[] blockA = CreateTestRgbaBlock(size, size);
            byte[] blockB = (byte[])blockA.Clone();

            string hashA = ArtContinuityAnalyzer.CutoutContentHash(blockA, size, size);
            string hashB = ArtContinuityAnalyzer.CutoutContentHash(blockB, size, size);
            Assert.That(hashA.Length, Is.EqualTo(64));
            Assert.That(hashA, Is.EqualTo(hashA.ToLowerInvariant()));
            Assert.That(hashB, Is.EqualTo(hashA));

            // Differ in one opaque byte -> different hash.
            byte[] opaqueDiff = (byte[])blockA.Clone();
            int opaqueIdx = ((8 * size) + 8) * 4;
            Assert.That(opaqueDiff[opaqueIdx + 3], Is.GreaterThan(0));
            opaqueDiff[opaqueIdx] ^= 0x01;
            string hashOpaqueDiff = ArtContinuityAnalyzer.CutoutContentHash(opaqueDiff, size, size);
            Assert.That(hashOpaqueDiff, Is.Not.EqualTo(hashA));

            // Differ only in RGB where A == 0 -> equal hash.
            byte[] transparentRgbDiff = (byte[])blockA.Clone();
            int transparentIdx = 0;
            Assert.That(transparentRgbDiff[transparentIdx + 3], Is.EqualTo(0));
            transparentRgbDiff[transparentIdx] = 211;
            transparentRgbDiff[transparentIdx + 1] = 173;
            transparentRgbDiff[transparentIdx + 2] = 99;
            string hashTransparentDiff = ArtContinuityAnalyzer.CutoutContentHash(transparentRgbDiff, size, size);
            Assert.That(hashTransparentDiff, Is.EqualTo(hashA));
        }

        [Test]
        public void T_ART_06g_PlateInteriorScanAndSeamPieceExtensionMatchSpec()
        {
            // T-ART-06(g)
            const int width = 6144;
            const int height = 3456;

            float[] plate = CreateRandomLuminanceStack(height, width, seed: 4041);
            Array.Copy(plate, 1699 * width, plate, 1700 * width, width);

            double[] rowRoughness = ArtContinuityAnalyzer.PairRoughness(plate, height, width);
            List<InteriorPairFailure> rowFailures = ArtContinuityAnalyzer.ScanPlateInterior(rowRoughness);
            Assert.That(rowFailures.Count, Is.EqualTo(1));
            Assert.That(rowFailures[0].PairIndex, Is.EqualTo(1699));
            Assert.That(rowFailures[0].Ratio, Is.LessThan(0.50));

            float[] colStack = ArtContinuityAnalyzer.ExtractColumnStack(plate, width, height, 0, width, 0, height);
            double[] colRoughness = ArtContinuityAnalyzer.PairRoughness(colStack, width, height);
            List<InteriorPairFailure> colFailures = ArtContinuityAnalyzer.ScanPlateInterior(colRoughness);
            Assert.That(colFailures, Is.Empty);

            // 512-px "v" seam piece at positionPx 3000, rows 2944..3455 (half-open [2944, 3456)) inside [0, 3456)
            // extends symmetrically and shifts to rows 1408..3455 ([1408, 3456)).
            ArtContinuityAnalyzer.ExtendSeamPiece(0, 3456, 2944, 3456, out int extStart, out int extEnd);
            Assert.That(extStart, Is.EqualTo(1408));
            Assert.That(extEnd, Is.EqualTo(3456));
        }

        [Test]
        public void T_ART_10_ValidSpecExamplesParseToExpectedValues()
        {
            // T-ART-10: valid wrapped §4.5 examples
            string canvasJson = BuildCanvasJson(
                18432,
                10368,
                "{ \"axis\": \"v\", \"positionPx\": 9216, \"startPx\": 3456, \"endPx\": 6912 }");
            Assert.That(ArtManifestReader.TryParseCanvas(canvasJson, out CanvasManifestData canvas, out string reason), Is.True, reason);
            Assert.That(canvas.CanvasWidthPx, Is.EqualTo(18432));
            Assert.That(canvas.CanvasHeightPx, Is.EqualTo(10368));
            Assert.That(canvas.CompositionSeams.Length, Is.EqualTo(1));
            Assert.That(canvas.CompositionSeams[0].Axis, Is.EqualTo("v"));
            Assert.That(canvas.CompositionSeams[0].PositionPx, Is.EqualTo(9216));
            Assert.That(canvas.CompositionSeams[0].StartPx, Is.EqualTo(3456));
            Assert.That(canvas.CompositionSeams[0].EndPx, Is.EqualTo(6912));

            // Empty compositionSeams array is valid for a single-pass painting.
            string emptyCanvasJson = BuildCanvasJson(18432, 10368, string.Empty);
            Assert.That(ArtManifestReader.TryParseCanvas(emptyCanvasJson, out CanvasManifestData emptyCanvas, out reason), Is.True, reason);
            Assert.That(emptyCanvas.CompositionSeams, Is.Empty);

            // Valid occluder manifest wrapping §4.5 Fade example + Solid + no-footprint entry.
            string occludersJson = BuildOccludersJson(
                regionIndex: 4,
                atlasW: 4096,
                atlasH: 4096,
                BuildSpecFadeOccluderJson()
                + ","
                + BuildValidSolidOccluderJson("region004_rock_west", includeFootprint: false));
            Assert.That(
                ArtManifestReader.TryParseOccluders(occludersJson, expectedRegionIndex: 4, out OccluderManifestData occManifest, out reason),
                Is.True,
                reason);
            Assert.That(occManifest.RegionIndex, Is.EqualTo(4));
            Assert.That(occManifest.AtlasWidthPx, Is.EqualTo(4096));
            Assert.That(occManifest.AtlasHeightPx, Is.EqualTo(4096));
            Assert.That(occManifest.Occluders.Length, Is.EqualTo(2));

            ManifestOccluderEntry fade = occManifest.Occluders[0];
            Assert.That(fade.Id, Is.EqualTo("region004_broadleaf_large_west"));
            Assert.That(fade.Mode, Is.EqualTo("Fade"));
            Assert.That(fade.AnchorMasterX, Is.EqualTo(13148.0).Within(Tolerance));
            Assert.That(fade.AnchorMasterY, Is.EqualTo(9062.0).Within(Tolerance));
            Assert.That(fade.Base.AtlasX, Is.EqualTo(660));
            Assert.That(fade.Base.AtlasY, Is.EqualTo(3544));
            Assert.That(fade.Base.WidthPx, Is.EqualTo(480));
            Assert.That(fade.Base.HeightPx, Is.EqualTo(552));
            Assert.That(fade.Base.MasterX0, Is.EqualTo(12908));
            Assert.That(fade.Base.MasterY0, Is.EqualTo(8540));
            Assert.That(fade.HasCanopy, Is.True);
            Assert.That(fade.Canopy.WidthPx, Is.EqualTo(656));
            Assert.That(fade.HasFadeRect, Is.True);
            Assert.That(fade.FadeMinXMasterPx, Is.EqualTo(12827.0).Within(Tolerance));
            Assert.That(fade.FadeMaxYMasterPx, Is.EqualTo(8900.0).Within(Tolerance));
            Assert.That(fade.HasFootprint, Is.True);
            Assert.That(fade.FootprintRadiusPx, Is.EqualTo(35.0).Within(Tolerance));

            ManifestOccluderEntry solid = occManifest.Occluders[1];
            Assert.That(solid.Id, Is.EqualTo("region004_rock_west"));
            Assert.That(solid.Mode, Is.EqualTo("Solid"));
            Assert.That(solid.HasCanopy, Is.False);
            Assert.That(solid.HasFadeRect, Is.False);
            Assert.That(solid.HasFootprint, Is.False);

            // Valid ground-collision manifest wrapping §4.5 example across regions 0..8.
            string groundJson = BuildGroundCollisionJson();
            Assert.That(
                ArtManifestReader.TryParseGroundCollision(groundJson, out GroundCollisionManifestData ground, out reason),
                Is.True,
                reason);
            Assert.That(ground.Regions.Length, Is.EqualTo(9));
            Assert.That(ground.Regions[0].RegionIndex, Is.EqualTo(0));
            Assert.That(ground.Regions[0].Barriers.Length, Is.EqualTo(1));
            Assert.That(ground.Regions[0].Barriers[0].Label, Is.EqualTo("region000_spring_pool"));
            Assert.That(ground.Regions[0].Barriers[0].Kind, Is.EqualTo("SpringPool"));
            Assert.That(ground.Regions[0].Barriers[0].XyMasterPx.Length, Is.EqualTo(8));
            Assert.That(ground.Regions[0].Footprints.Length, Is.EqualTo(1));
            Assert.That(ground.Regions[0].Footprints[0].RadiusPx, Is.EqualTo(70.0).Within(Tolerance));
        }

        [Test]
        public void T_ART_10_MalformedAndEmptyInputsAreRejectedWithPathFreeReason()
        {
            // T-ART-10: empty text, whitespace, truncated "{", non-object "[]"
            string[] badInputs = { null, string.Empty, "   ", "{", "[]", "null" };
            for (int i = 0; i < badInputs.Length; i++)
            {
                string input = badInputs[i];
                AssertInvalid(ArtManifestReader.TryParseCanvas(input, out _, out string r1), r1, "JSON");
                AssertInvalid(ArtManifestReader.TryParseOccluders(input, 0, out _, out string r2), r2, "JSON");
                AssertInvalid(ArtManifestReader.TryParseGroundCollision(input, out _, out string r3), r3, "JSON");
            }
        }

        [Test]
        public void T_ART_10_InvalidOccluderManifestRulesAreRejectedWithFieldName()
        {
            // T-ART-10: every occluder rule of §4.5
            string validFade = BuildSpecFadeOccluderJson();

            // Wrong regionIndex
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(5, 4096, 4096, validFade), 4, out _, out string reason),
                reason,
                "regionIndex");

            // Missing regionIndex when expecting 0
            string missingRegionIdx = "{ \"atlasWidthPx\": 4096, \"atlasHeightPx\": 4096, \"occluders\": [" + validFade + "] }";
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(missingRegionIdx, 0, out _, out reason),
                reason,
                "regionIndex");

            // Invalid atlas size
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 1024, 1024, validFade), 4, out _, out reason),
                reason,
                "atlasWidthPx");

            // Empty occluders
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, string.Empty), 4, out _, out reason),
                reason,
                "occluders");

            // 451 occluders (> 450 cap)
            var sb451 = new StringBuilder();
            for (int i = 0; i < 451; i++)
            {
                if (i > 0)
                {
                    sb451.Append(',');
                }

                sb451.Append(BuildValidSolidOccluderJson(string.Format(CultureInfo.InvariantCulture, "occ_{0}", i)));
            }

            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, sb451.ToString()), 4, out _, out reason),
                reason,
                "occluders");

            // Duplicate id
            string dupId = BuildValidSolidOccluderJson("dup_id") + "," + BuildValidSolidOccluderJson("dup_id");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, dupId), 4, out _, out reason),
                reason,
                "id");

            // Upper-case id
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, BuildValidSolidOccluderJson("Upper_Case")), 4, out _, out reason),
                reason,
                "id");

            // Too-long id (65 chars)
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, BuildValidSolidOccluderJson(new string('a', 65))), 4, out _, out reason),
                reason,
                "id");

            // Invalid mode "Tree"
            string badMode = validFade.Replace("\"mode\": \"Fade\"", "\"mode\": \"Tree\"");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, badMode), 4, out _, out reason),
                reason,
                "mode");

            // Anchor outside canvas
            string anchorOut = validFade.Replace("[13148, 9062]", "[19000, 9062]");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, anchorOut), 4, out _, out reason),
                reason,
                "anchorMasterPx");

            // Anchor wrong length
            string anchorShort = validFade.Replace("[13148, 9062]", "[13148]");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, anchorShort), 4, out _, out reason),
                reason,
                "anchorMasterPx");

            // Non-finite number (1e309) in anchorMasterPx
            string nonFiniteAnchor = validFade.Replace("[13148, 9062]", "[1e309, 9062]");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, nonFiniteAnchor), 4, out _, out reason),
                reason,
                string.Empty);

            // Base too small (< 16)
            string baseSmall = validFade.Replace("\"widthPx\": 480", "\"widthPx\": 12");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, baseSmall), 4, out _, out reason),
                reason,
                "base");

            // Base outside atlas
            string baseOutsideAtlas = validFade.Replace("\"atlasX\": 660", "\"atlasX\": 3900");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, baseOutsideAtlas), 4, out _, out reason),
                reason,
                "base");

            // Base master rect outside canvas
            string baseOutsideCanvas = validFade.Replace("\"masterX0\": 12908", "\"masterX0\": 18200");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, baseOutsideCanvas), 4, out _, out reason),
                reason,
                "base");

            // Fade without canopy
            string fadeNoCanopy =
                "{ \"id\": \"fade_no_canopy\", \"mode\": \"Fade\", \"anchorMasterPx\": [1000, 1000],"
                + " \"base\": { \"atlasX\": 0, \"atlasY\": 0, \"widthPx\": 64, \"heightPx\": 64, \"masterX0\": 968, \"masterY0\": 936 },"
                + " \"fadeRectMasterPx\": [950, 900, 1050, 1000],"
                + " \"footprintMasterPx\": [990, 990, 1010, 990, 20] }";
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, fadeNoCanopy), 4, out _, out reason),
                reason,
                "canopy");

            // Fade with inverted fadeRectMasterPx (x0 >= x1)
            string fadeBadRect = validFade.Replace("[12827, 8475, 13469, 8900]", "[13469, 8475, 12827, 8900]");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, fadeBadRect), 4, out _, out reason),
                reason,
                "fadeRectMasterPx");

            // Solid with canopy
            string solidWithCanopy =
                "{ \"id\": \"solid_with_canopy\", \"mode\": \"Solid\", \"anchorMasterPx\": [1000, 1000],"
                + " \"base\": { \"atlasX\": 0, \"atlasY\": 0, \"widthPx\": 64, \"heightPx\": 64, \"masterX0\": 968, \"masterY0\": 936 },"
                + " \"canopy\": { \"atlasX\": 64, \"atlasY\": 0, \"widthPx\": 64, \"heightPx\": 64, \"masterX0\": 968, \"masterY0\": 900 } }";
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, solidWithCanopy), 4, out _, out reason),
                reason,
                "canopy");

            // Solid with fadeRectMasterPx
            string solidWithFadeRect =
                "{ \"id\": \"solid_with_faderect\", \"mode\": \"Solid\", \"anchorMasterPx\": [1000, 1000],"
                + " \"base\": { \"atlasX\": 0, \"atlasY\": 0, \"widthPx\": 64, \"heightPx\": 64, \"masterX0\": 968, \"masterY0\": 936 },"
                + " \"fadeRectMasterPx\": [950, 900, 1050, 1000] }";
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, solidWithFadeRect), 4, out _, out reason),
                reason,
                "fadeRectMasterPx");

            // 4-element footprint
            string fp4 = validFade.Replace("[13120, 9040, 13176, 9040, 35]", "[13120, 9040, 13176, 9040]");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, fp4), 4, out _, out reason),
                reason,
                "footprintMasterPx");

            // Zero radius footprint
            string fpZeroR = validFade.Replace("[13120, 9040, 13176, 9040, 35]", "[13120, 9040, 13176, 9040, 0]");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, fpZeroR), 4, out _, out reason),
                reason,
                "footprintMasterPx");

            // Footprint point outside canvas
            string fpOutside = validFade.Replace("[13120, 9040, 13176, 9040, 35]", "[-5, 9040, 13176, 9040, 35]");
            AssertInvalid(
                ArtManifestReader.TryParseOccluders(BuildOccludersJson(4, 4096, 4096, fpOutside), 4, out _, out reason),
                reason,
                "footprintMasterPx");
        }

        [Test]
        public void T_ART_10_InvalidGroundCollisionManifestRulesAreRejectedWithFieldName()
        {
            // T-ART-10: every ground-collision rule of §4.5
            // Missing region 8
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(BuildGroundCollisionJson(omitRegionIndex: 8), out _, out string reason),
                reason,
                "regionIndex");

            // Duplicate region 0
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(BuildGroundCollisionJson(duplicateRegion0: true), out _, out reason),
                reason,
                "regionIndex");

            // Invalid kind "Lava"
            string badKind = BuildGroundCollisionJson(
                region0BarriersOverride: "{ \"label\": \"lava_pool\", \"kind\": \"Lava\", \"xyMasterPx\": [100, 100, 200, 100, 150, 200] }");
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(badKind, out _, out reason),
                reason,
                "kind");

            // 5-element xyMasterPx (odd length)
            string xy5 = BuildGroundCollisionJson(
                region0BarriersOverride: "{ \"label\": \"bad_poly\", \"kind\": \"DeepWater\", \"xyMasterPx\": [100, 100, 200, 100, 150] }");
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(xy5, out _, out reason),
                reason,
                "xyMasterPx");

            // 4-element xyMasterPx (< 6)
            string xy4 = BuildGroundCollisionJson(
                region0BarriersOverride: "{ \"label\": \"short_poly\", \"kind\": \"DeepWater\", \"xyMasterPx\": [100, 100, 200, 100] }");
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(xy4, out _, out reason),
                reason,
                "xyMasterPx");

            // 258-element xyMasterPx (> 256)
            var sb258 = new StringBuilder();
            for (int i = 0; i < 258; i++)
            {
                if (i > 0)
                {
                    sb258.Append(',');
                }

                sb258.Append("100");
            }

            string xy258 = BuildGroundCollisionJson(
                region0BarriersOverride: "{ \"label\": \"huge_poly\", \"kind\": \"DeepWater\", \"xyMasterPx\": [" + sb258 + "] }");
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(xy258, out _, out reason),
                reason,
                "xyMasterPx");

            // xyMasterPx point outside canvas
            string xyOut = BuildGroundCollisionJson(
                region0BarriersOverride: "{ \"label\": \"out_poly\", \"kind\": \"DeepWater\", \"xyMasterPx\": [100, 100, 20000, 100, 150, 200] }");
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(xyOut, out _, out reason),
                reason,
                "xyMasterPx");

            // Invalid label (upper-case)
            string badLabel = BuildGroundCollisionJson(
                region0BarriersOverride: "{ \"label\": \"Bad_Label\", \"kind\": \"DeepWater\", \"xyMasterPx\": [100, 100, 200, 100, 150, 200] }");
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(badLabel, out _, out reason),
                reason,
                "label");

            // Duplicate barrier label
            string dupLabel = BuildGroundCollisionJson(
                region0BarriersOverride:
                "{ \"label\": \"dup_barrier\", \"kind\": \"DeepWater\", \"xyMasterPx\": [100, 100, 200, 100, 150, 200] },"
                + "{ \"label\": \"dup_barrier\", \"kind\": \"SteepBluff\", \"xyMasterPx\": [300, 100, 400, 100, 350, 200] }");
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(dupLabel, out _, out reason),
                reason,
                "label");

            // 65 barriers in one region (> 64 cap)
            var sbBarriers = new StringBuilder();
            for (int i = 0; i < 65; i++)
            {
                if (i > 0)
                {
                    sbBarriers.Append(',');
                }

                sbBarriers.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "{{ \"label\": \"barrier_{0}\", \"kind\": \"SolidCluster\", \"xyMasterPx\": [100, 100, 200, 100, 150, 200] }}",
                    i);
            }

            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(BuildGroundCollisionJson(region0BarriersOverride: sbBarriers.ToString()), out _, out reason),
                reason,
                "barriers");

            // 251 footprints in one region (> 250 cap)
            var sbFootprints = new StringBuilder();
            for (int i = 0; i < 251; i++)
            {
                if (i > 0)
                {
                    sbFootprints.Append(',');
                }

                sbFootprints.Append("{ \"capsuleMasterPx\": [500, 500, 520, 500, 30] }");
            }

            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(BuildGroundCollisionJson(region0FootprintsOverride: sbFootprints.ToString()), out _, out reason),
                reason,
                "footprints");

            // 4-element capsuleMasterPx
            string badCapLen = BuildGroundCollisionJson(
                region0FootprintsOverride: "{ \"capsuleMasterPx\": [500, 500, 520, 500] }");
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(badCapLen, out _, out reason),
                reason,
                "capsuleMasterPx");

            // Zero radius capsuleMasterPx
            string badCapRadius = BuildGroundCollisionJson(
                region0FootprintsOverride: "{ \"capsuleMasterPx\": [500, 500, 520, 500, 0] }");
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(badCapRadius, out _, out reason),
                reason,
                "capsuleMasterPx");

            // capsuleMasterPx outside canvas
            string badCapOut = BuildGroundCollisionJson(
                region0FootprintsOverride: "{ \"capsuleMasterPx\": [500, 500, 520, 12000, 30] }");
            AssertInvalid(
                ArtManifestReader.TryParseGroundCollision(badCapOut, out _, out reason),
                reason,
                "capsuleMasterPx");
        }

        [Test]
        public void T_ART_10_InvalidCanvasManifestRulesAreRejectedWithFieldName()
        {
            // T-ART-10: every master-canvas rule of §4.5
            AssertInvalid(
                ArtManifestReader.TryParseCanvas(BuildCanvasJson(18430, 10368, string.Empty), out _, out string reason),
                reason,
                "canvasWidthPx");

            AssertInvalid(
                ArtManifestReader.TryParseCanvas(BuildCanvasJson(18432, 10360, string.Empty), out _, out reason),
                reason,
                "canvasHeightPx");

            // axis "d"
            AssertInvalid(
                ArtManifestReader.TryParseCanvas(
                    BuildCanvasJson(18432, 10368, "{ \"axis\": \"d\", \"positionPx\": 3000, \"startPx\": 0, \"endPx\": 1000 }"),
                    out _,
                    out reason),
                reason,
                "axis");

            // Vertical seam on region boundary positionPx 6144
            AssertInvalid(
                ArtManifestReader.TryParseCanvas(
                    BuildCanvasJson(18432, 10368, "{ \"axis\": \"v\", \"positionPx\": 6144, \"startPx\": 0, \"endPx\": 1000 }"),
                    out _,
                    out reason),
                reason,
                "positionPx");

            // Horizontal seam on region boundary positionPx 3456
            AssertInvalid(
                ArtManifestReader.TryParseCanvas(
                    BuildCanvasJson(18432, 10368, "{ \"axis\": \"h\", \"positionPx\": 3456, \"startPx\": 0, \"endPx\": 1000 }"),
                    out _,
                    out reason),
                reason,
                "positionPx");

            // Seam too close to canvas edge (positionPx 20)
            AssertInvalid(
                ArtManifestReader.TryParseCanvas(
                    BuildCanvasJson(18432, 10368, "{ \"axis\": \"v\", \"positionPx\": 20, \"startPx\": 0, \"endPx\": 1000 }"),
                    out _,
                    out reason),
                reason,
                "positionPx");

            // Seam too close to far canvas edge (positionPx 18400)
            AssertInvalid(
                ArtManifestReader.TryParseCanvas(
                    BuildCanvasJson(18432, 10368, "{ \"axis\": \"v\", \"positionPx\": 18400, \"startPx\": 0, \"endPx\": 1000 }"),
                    out _,
                    out reason),
                reason,
                "positionPx");

            // Seam 200 px long (< 256)
            AssertInvalid(
                ArtManifestReader.TryParseCanvas(
                    BuildCanvasJson(18432, 10368, "{ \"axis\": \"v\", \"positionPx\": 3000, \"startPx\": 1000, \"endPx\": 1200 }"),
                    out _,
                    out reason),
                reason,
                "startPx");

            // Seam endPx beyond canvas extent
            AssertInvalid(
                ArtManifestReader.TryParseCanvas(
                    BuildCanvasJson(18432, 10368, "{ \"axis\": \"v\", \"positionPx\": 3000, \"startPx\": 9000, \"endPx\": 10400 }"),
                    out _,
                    out reason),
                reason,
                "endPx");

            // 513 seams (> 512 cap)
            var sbSeams = new StringBuilder();
            for (int i = 0; i < 513; i++)
            {
                if (i > 0)
                {
                    sbSeams.Append(',');
                }

                sbSeams.Append("{ \"axis\": \"v\", \"positionPx\": 3000, \"startPx\": 0, \"endPx\": 512 }");
            }

            AssertInvalid(
                ArtManifestReader.TryParseCanvas(BuildCanvasJson(18432, 10368, sbSeams.ToString()), out _, out reason),
                reason,
                "compositionSeams");
        }

        [Test]
        public void T_ART_10_TryReadManifestFileRejectsRootedTraversalAndMissingFilesPathFree()
        {
            // T-ART-10: file reader safety & path-free reasons
            string rootedPath = Path.Combine(Path.GetTempPath(), "should_not_read.json");
            AssertInvalid(ArtManifestReader.TryReadManifestFile(rootedPath, out _, out string reason), reason, "relative");

            AssertInvalid(
                ArtManifestReader.TryReadManifestFile("../outside.json", out _, out reason),
                reason,
                "relative");

            AssertInvalid(
                ArtManifestReader.TryReadManifestFile("docs/references/v0.4.0/master/does_not_exist_manifest.json", out _, out reason),
                reason,
                "missing");

            // Invalid path characters (e.g. NUL) must not throw and must remain path-free.
            AssertInvalid(
                ArtManifestReader.TryReadManifestFile("bad\0manifest.json", out _, out reason),
                reason,
                "unreadable");
        }

        [Test]
        public void T_ART_10_TryReadManifestFileEnforcesOneMiBCapAndReadsValidFile()
        {
            // T-ART-10: pre-read 1 MiB file-size cap and valid file read
            string tempDir = Path.Combine(Path.GetTempPath(), "murim_manifest_cap_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            try
            {
                string validFileName = "valid_manifest.json";
                string validContent = "{ \"ok\": true }";
                File.WriteAllText(Path.Combine(tempDir, validFileName), validContent, Encoding.UTF8);

                bool validOk = ArtManifestReader.TryReadManifestFile(tempDir, validFileName, out string readJson, out string validReason);
                Assert.That(validOk, Is.True, validReason);
                Assert.That(readJson, Is.EqualTo(validContent));

                string oversizedFileName = "oversized_manifest.json";
                File.WriteAllBytes(Path.Combine(tempDir, oversizedFileName), new byte[ArtManifestReader.MaxManifestBytes + 1]);

                bool oversizedOk = ArtManifestReader.TryReadManifestFile(tempDir, oversizedFileName, out string oversizedJson, out string oversizedReason);
                AssertInvalid(oversizedOk, oversizedReason, "1 MiB");
                Assert.That(oversizedReason, Does.Contain(oversizedFileName));
                Assert.That(oversizedJson, Is.Null);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, recursive: true);
                }
            }
        }

        [Test]
        public void PngReader_RejectsIhdrDimensionsInvalidOrOver16384BeforePixelAllocation()
        {
            // §4.5 PNG decoding guard
            (int Width, int Height)[] invalidDims =
            {
                (16385, 64),
                (64, 16385),
                (16385, 16385),
                (0, 64),
                (64, 0),
                (-1, 64),
                (64, -1),
            };

            for (int i = 0; i < invalidDims.Length; i++)
            {
                (int width, int height) = invalidDims[i];
                byte[] headerOnlyPng = BuildMinimalPngBytes(width, height, includeIdat: false, rgbPixels: null);

                using (var streamHeaderOnly = new MemoryStream(headerOnlyPng))
                {
                    InvalidDataException ex = Assert.Throws<InvalidDataException>(
                        () => PngReader.ReadPng(streamHeaderOnly, "synthetic_invalid.png", decodePixels: false));
                    AssertReasonIsPathFree(ex.Message);
                }

                using (var streamDecode = new MemoryStream(headerOnlyPng))
                {
                    InvalidDataException ex = Assert.Throws<InvalidDataException>(
                        () => PngReader.ReadPng(streamDecode, "synthetic_invalid.png", decodePixels: true));
                    AssertReasonIsPathFree(ex.Message);
                }
            }

            // Valid 2x2 RGB PNG decodes cleanly to exact pixel bytes.
            byte[] expectedRgb =
            {
                10, 20, 30, 40, 50, 60,
                70, 80, 90, 100, 110, 120,
            };
            byte[] validPng = BuildMinimalPngBytes(2, 2, includeIdat: true, rgbPixels: expectedRgb);
            using var validStream = new MemoryStream(validPng);
            PngInfo info = PngReader.ReadPng(validStream, "valid_2x2.png", decodePixels: true);
            Assert.That(info.Width, Is.EqualTo(2));
            Assert.That(info.Height, Is.EqualTo(2));
            Assert.That(info.BitDepth, Is.EqualTo(8));
            Assert.That(info.ColorType, Is.EqualTo(2));
            Assert.That(info.Pixels, Is.EqualTo(expectedRgb));

            // Truncated IDAT declaring int.MaxValue bytes must throw EndOfStreamException without allocating.
            byte[] truncatedIdatPng = BuildTruncatedHugeIdatPngBytes(2, 2);
            using var truncatedStream = new MemoryStream(truncatedIdatPng);
            EndOfStreamException eofEx = Assert.Throws<EndOfStreamException>(
                () => PngReader.ReadPng(truncatedStream, "truncated_idat.png", decodePixels: true));
            AssertReasonIsPathFree(eofEx.Message);
        }

        private static float[] CreateRandomLuminanceStack(int lineCount, int lineLength, int seed)
        {
            var rng = new Random(seed);
            var stack = new float[checked(lineCount * lineLength)];
            for (int i = 0; i < stack.Length; i++)
            {
                float u = (float)((rng.NextDouble() * 2.0) - 1.0);
                stack[i] = 128f + (40f * u);
            }

            return stack;
        }

        private static float[] CreateCheckerboard(int width, int height, float valueA, float valueB)
        {
            var lum = new float[width * height];
            for (int y = 0; y < height; y++)
            {
                int row = y * width;
                for (int x = 0; x < width; x++)
                {
                    lum[row + x] = ((x + y) & 1) == 0 ? valueA : valueB;
                }
            }

            return lum;
        }

        private static byte[] CreateTestRgbaBlock(int width, int height)
        {
            var rgba = new byte[width * height * 4];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int idx = ((y * width) + x) * 4;
                    bool isInterior = x >= 4 && x < width - 4 && y >= 4 && y < height - 4;
                    if (isInterior)
                    {
                        rgba[idx] = (byte)(60 + x);
                        rgba[idx + 1] = (byte)(100 + y);
                        rgba[idx + 2] = (byte)(40 + x + y);
                        rgba[idx + 3] = 255;
                    }
                    else
                    {
                        rgba[idx] = 10;
                        rgba[idx + 1] = 20;
                        rgba[idx + 2] = 30;
                        rgba[idx + 3] = 0;
                    }
                }
            }

            return rgba;
        }

        private static string BuildCanvasJson(int widthPx, int heightPx, string seamsBody)
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "{{ \"canvasWidthPx\": {0}, \"canvasHeightPx\": {1}, \"compositionSeams\": [{2}] }}",
                widthPx,
                heightPx,
                seamsBody);
        }

        private static string BuildOccludersJson(int regionIndex, int atlasW, int atlasH, string occludersBody)
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "{{ \"regionIndex\": {0}, \"atlasWidthPx\": {1}, \"atlasHeightPx\": {2}, \"occluders\": [{3}] }}",
                regionIndex,
                atlasW,
                atlasH,
                occludersBody);
        }

        private static string BuildSpecFadeOccluderJson()
        {
            return "{ \"id\": \"region004_broadleaf_large_west\","
                + " \"mode\": \"Fade\","
                + " \"anchorMasterPx\": [13148, 9062],"
                + " \"base\": { \"atlasX\": 660, \"atlasY\": 3544, \"widthPx\": 480, \"heightPx\": 552, \"masterX0\": 12908, \"masterY0\": 8540 },"
                + " \"canopy\": { \"atlasX\": 0, \"atlasY\": 3520, \"widthPx\": 656, \"heightPx\": 576, \"masterX0\": 12820, \"masterY0\": 8468 },"
                + " \"fadeRectMasterPx\": [12827, 8475, 13469, 8900],"
                + " \"footprintMasterPx\": [13120, 9040, 13176, 9040, 35] }";
        }

        private static string BuildValidSolidOccluderJson(string id, bool includeFootprint = true)
        {
            string fp = includeFootprint ? ", \"footprintMasterPx\": [980, 980, 1020, 980, 24]" : string.Empty;
            return "{ \"id\": \"" + id + "\","
                + " \"mode\": \"Solid\","
                + " \"anchorMasterPx\": [1000, 1000],"
                + " \"base\": { \"atlasX\": 0, \"atlasY\": 0, \"widthPx\": 64, \"heightPx\": 64, \"masterX0\": 968, \"masterY0\": 936 }"
                + fp + " }";
        }

        private static string BuildGroundCollisionJson(
            int omitRegionIndex = -1,
            bool duplicateRegion0 = false,
            string region0BarriersOverride = null,
            string region0FootprintsOverride = null)
        {
            string defaultR0Barriers =
                "{ \"label\": \"region000_spring_pool\", \"kind\": \"SpringPool\", \"xyMasterPx\": [8990, 5120, 9150, 5090, 9260, 5200, 9080, 5300] }";
            string defaultR0Footprints = "{ \"capsuleMasterPx\": [7400, 5600, 7460, 5600, 70] }";

            var sb = new StringBuilder();
            sb.Append("{ \"regions\": [");
            bool first = true;

            for (int r = 0; r < 9; r++)
            {
                if (r == omitRegionIndex)
                {
                    continue;
                }

                if (!first)
                {
                    sb.Append(',');
                }

                first = false;
                if (r == 0)
                {
                    string barriers = region0BarriersOverride ?? defaultR0Barriers;
                    string footprints = region0FootprintsOverride ?? defaultR0Footprints;
                    sb.Append("{ \"regionIndex\": 0, \"barriers\": [")
                        .Append(barriers)
                        .Append("], \"footprints\": [")
                        .Append(footprints)
                        .Append("] }");
                }
                else
                {
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "{{ \"regionIndex\": {0}, \"barriers\": [], \"footprints\": [] }}",
                        r);
                }
            }

            if (duplicateRegion0)
            {
                sb.Append(", { \"regionIndex\": 0, \"barriers\": [], \"footprints\": [] }");
            }

            sb.Append("] }");
            return sb.ToString();
        }

        private static void AssertInvalid(bool parsed, string reason, string expectedFieldFragment)
        {
            Assert.That(parsed, Is.False, $"Expected parse failure for '{expectedFieldFragment}'.");
            Assert.That(string.IsNullOrWhiteSpace(reason), Is.False, "Failure reason must not be empty.");
            AssertReasonIsPathFree(reason);
            if (!string.IsNullOrEmpty(expectedFieldFragment))
            {
                Assert.That(
                    reason.IndexOf(expectedFieldFragment, StringComparison.OrdinalIgnoreCase),
                    Is.GreaterThanOrEqualTo(0),
                    $"Failure reason '{reason}' did not name '{expectedFieldFragment}'.");
            }
        }

        private static void AssertReasonIsPathFree(string reason)
        {
            Assert.That(reason.IndexOf('\\'), Is.LessThan(0), $"Reason must not contain backslashes: {reason}");
            Assert.That(reason.IndexOf('/'), Is.LessThan(0), $"Reason must not contain slashes: {reason}");
            Assert.That(reason.IndexOf(":\\", StringComparison.Ordinal), Is.LessThan(0), $"Reason must not contain drive paths: {reason}");
        }

        private static byte[] BuildMinimalPngBytes(int width, int height, bool includeIdat, byte[] rgbPixels)
        {
            using var ms = new MemoryStream();
            byte[] signature = { 137, 80, 78, 71, 13, 10, 26, 10 };
            ms.Write(signature, 0, signature.Length);

            var ihdr = new byte[13];
            WriteInt32BigEndian(ihdr, 0, width);
            WriteInt32BigEndian(ihdr, 4, height);
            ihdr[8] = 8; // bit depth
            ihdr[9] = 2; // RGB colorType
            ihdr[10] = 0; // compression
            ihdr[11] = 0; // filter
            ihdr[12] = 0; // non-interlaced
            WritePngChunk(ms, "IHDR", ihdr);

            if (includeIdat && rgbPixels != null)
            {
                using var zlib = new MemoryStream();
                zlib.WriteByte(0x78);
                zlib.WriteByte(0x01);

                using (var deflate = new DeflateStream(zlib, CompressionMode.Compress, leaveOpen: true))
                {
                    int stride = width * 3;
                    for (int y = 0; y < height; y++)
                    {
                        deflate.WriteByte(0); // filter None
                        deflate.Write(rgbPixels, y * stride, stride);
                    }
                }

                // Dummy Adler32 trailer (not verified by PngReader)
                zlib.Write(new byte[4], 0, 4);
                WritePngChunk(ms, "IDAT", zlib.ToArray());
            }

            WritePngChunk(ms, "IEND", Array.Empty<byte>());
            return ms.ToArray();
        }

        private static byte[] BuildTruncatedHugeIdatPngBytes(int width, int height)
        {
            using var ms = new MemoryStream();
            byte[] signature = { 137, 80, 78, 71, 13, 10, 26, 10 };
            ms.Write(signature, 0, signature.Length);

            var ihdr = new byte[13];
            WriteInt32BigEndian(ihdr, 0, width);
            WriteInt32BigEndian(ihdr, 4, height);
            ihdr[8] = 8;
            ihdr[9] = 2;
            WritePngChunk(ms, "IHDR", ihdr);

            var bogusIdatHeader = new byte[8];
            WriteInt32BigEndian(bogusIdatHeader, 0, int.MaxValue);
            Encoding.ASCII.GetBytes("IDAT", 0, 4, bogusIdatHeader, 4);
            ms.Write(bogusIdatHeader, 0, bogusIdatHeader.Length);
            ms.Write(new byte[4], 0, 4);
            return ms.ToArray();
        }

        private static void WritePngChunk(Stream stream, string type, byte[] data)
        {
            var header = new byte[8];
            WriteInt32BigEndian(header, 0, data.Length);
            Encoding.ASCII.GetBytes(type, 0, 4, header, 4);
            stream.Write(header, 0, header.Length);
            if (data.Length > 0)
            {
                stream.Write(data, 0, data.Length);
            }

            stream.Write(new byte[4], 0, 4); // CRC placeholder
        }

        private static void WriteInt32BigEndian(byte[] buffer, int offset, int value)
        {
            buffer[offset] = (byte)((value >> 24) & 0xFF);
            buffer[offset + 1] = (byte)((value >> 16) & 0xFF);
            buffer[offset + 2] = (byte)((value >> 8) & 0xFF);
            buffer[offset + 3] = (byte)(value & 0xFF);
        }
    }
}
