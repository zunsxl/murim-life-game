using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Murim.Core.World;
using NUnit.Framework;

namespace Murim.Tests.Editor.Art
{
    [Category("Art")]
    public sealed class ArtContinuityTests
    {
        private const string GroundArtDirectory = "Assets/Resources/Art/Ground";
        private const string CanvasManifestPath = "docs/references/v0.4.0/master/master-canvas.manifest.json";

        private const int PlateWidthPx = WorldScale.RegionWidthPx;
        private const int PlateHeightPx = WorldScale.RegionHeightPx;
        private const int JoinHalfWidthLines = ArtContinuityAnalyzer.JoinHalfWidthLines;
        private const int JoinStackLines = JoinHalfWidthLines * 2;
        private const int OuterEdgeLines = ArtContinuityAnalyzer.OuterEdgeLines;
        private const int JoinBandDepthLines = 256;
        private const double MinAdjacentPlateSharpnessRatio = 0.40;
        private const double MinJoinBandSharpnessRatio = 0.55;

        private static readonly double[] RegionSharpnessFloors =
        {
            5.62, // REGION_000
            4.89, // REGION_001
            5.34, // REGION_002
            1.46, // REGION_003
            1.39, // REGION_004
            4.20, // REGION_005
            2.47, // REGION_006
            2.05, // REGION_007
            5.35, // REGION_008
        };

        // 3x3 master canvas layout indexed by [gridRow, gridCol] (top-to-bottom, west-to-east).
        private static readonly int[,] GridRegions =
        {
            { 8, 1, 2 },
            { 7, 0, 3 },
            { 6, 5, 4 },
        };

        private static readonly InternalJoinSpec[] InternalJoins =
        {
            new InternalJoinSpec(8, 1, isVertical: true, "008|001"),
            new InternalJoinSpec(1, 2, isVertical: true, "001|002"),
            new InternalJoinSpec(7, 0, isVertical: true, "007|000"),
            new InternalJoinSpec(0, 3, isVertical: true, "000|003"),
            new InternalJoinSpec(6, 5, isVertical: true, "006|005"),
            new InternalJoinSpec(5, 4, isVertical: true, "005|004"),
            new InternalJoinSpec(8, 7, isVertical: false, "008/007"),
            new InternalJoinSpec(7, 6, isVertical: false, "007/006"),
            new InternalJoinSpec(1, 0, isVertical: false, "001/000"),
            new InternalJoinSpec(0, 5, isVertical: false, "000/005"),
            new InternalJoinSpec(2, 3, isVertical: false, "002/003"),
            new InternalJoinSpec(3, 4, isVertical: false, "003/004"),
        };

        private static readonly OuterEdgeSpec[] OuterEdges =
        {
            new OuterEdgeSpec(8, OuterSide.North, "North"),
            new OuterEdgeSpec(1, OuterSide.North, "North"),
            new OuterEdgeSpec(2, OuterSide.North, "North"),
            new OuterEdgeSpec(6, OuterSide.South, "South"),
            new OuterEdgeSpec(5, OuterSide.South, "South"),
            new OuterEdgeSpec(4, OuterSide.South, "South"),
            new OuterEdgeSpec(8, OuterSide.West, "West"),
            new OuterEdgeSpec(7, OuterSide.West, "West"),
            new OuterEdgeSpec(6, OuterSide.West, "West"),
            new OuterEdgeSpec(2, OuterSide.East, "East"),
            new OuterEdgeSpec(3, OuterSide.East, "East"),
            new OuterEdgeSpec(4, OuterSide.East, "East"),
        };

        private enum OuterSide
        {
            North,
            South,
            West,
            East,
        }

        private readonly struct InternalJoinSpec
        {
            public readonly int RegionA;
            public readonly int RegionB;
            public readonly bool IsVertical;
            public readonly string Label;

            public InternalJoinSpec(int regionA, int regionB, bool isVertical, string label)
            {
                RegionA = regionA;
                RegionB = regionB;
                IsVertical = isVertical;
                Label = label;
            }
        }

        private readonly struct OuterEdgeSpec
        {
            public readonly int RegionIndex;
            public readonly OuterSide Side;
            public readonly string Label;

            public OuterEdgeSpec(int regionIndex, OuterSide side, string label)
            {
                RegionIndex = regionIndex;
                Side = side;
                Label = label;
            }
        }

        private readonly struct SeamPieceTask
        {
            public readonly int SeamIndex;
            public readonly bool IsVertical;
            public readonly int MasterPositionPx;
            public readonly int LocalPositionPx;
            public readonly int LocalStartPx;
            public readonly int LocalLengthPx;

            public SeamPieceTask(
                int seamIndex,
                bool isVertical,
                int masterPositionPx,
                int localPositionPx,
                int localStartPx,
                int localLengthPx)
            {
                SeamIndex = seamIndex;
                IsVertical = isVertical;
                MasterPositionPx = masterPositionPx;
                LocalPositionPx = localPositionPx;
                LocalStartPx = localStartPx;
                LocalLengthPx = localLengthPx;
            }
        }

        [Test]
        public void T_ART_07_GroundPlatesPassMeasureAContinuityAndMeasureBSharpness()
        {
            // T-ART-07 (F-01, F-02, F-05, EC-1, EC-2, EC-7, EC-8, RC-2, RC-3, RC-8, ART-019)
            bool readOk = ArtManifestReader.TryReadManifestFile(CanvasManifestPath, out string canvasJson, out string readReason);
            Assert.That(readOk, Is.True, "master-canvas.manifest.json read failed: " + readReason);

            bool parseOk = ArtManifestReader.TryParseCanvas(canvasJson, out CanvasManifestData canvasManifest, out string parseReason);
            Assert.That(parseOk, Is.True, "master-canvas.manifest.json parse failed: " + parseReason);

            List<SeamPieceTask>[] seamTasksByRegion = BuildSeamTasksByRegion(canvasManifest.CompositionSeams);

            int[] joinTestedPairs = ArtContinuityAnalyzer.CreateJoinTestedPairs();
            int[] joinBaselinePairs = ArtContinuityAnalyzer.CreateJoinBaselinePairs();
            int[] outerTestedPairs = ArtContinuityAnalyzer.CreateOuterEdgeTestedPairs();
            int[] outerBaselinePairs = ArtContinuityAnalyzer.CreateOuterEdgeBaselinePairs();

            var regionSharpness = new double[WorldData.RegionCount];
            var joinStripA = new float[InternalJoins.Length][];
            var joinStripB = new float[InternalJoins.Length][];
            var joinBandSharpnessA = new double[InternalJoins.Length];
            var joinBandSharpnessB = new double[InternalJoins.Length];
            var failures = new List<string>();

            WorldData shipped = WorldData.Shipped;
            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                RegionData region = shipped.Regions[r];
                string fileName = region.GroundResource + ".png";
                string groundPath = GroundArtDirectory + "/" + fileName;
                Assert.That(File.Exists(groundPath), Is.True, "Missing ground plate: " + fileName);

                // Keep at most one decoded plate (and one temporary column stack) in memory at a time.
                float[] lum = LoadPlateLuminance(groundPath, fileName);

                // Measure B: whole-plate sharpness floor.
                double plateSharp = ArtContinuityAnalyzer.MeanSharpness(lum, PlateWidthPx, PlateHeightPx);
                regionSharpness[r] = plateSharp;
                if (plateSharp < RegionSharpnessFloors[r])
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "Measure B floor REGION_{0:D3}: sharpness={1:F4} < floor {2:F2}",
                        r,
                        plateSharp,
                        RegionSharpnessFloors[r]));
                }

                // Measure A: plate-interior scans (rows and columns).
                CheckPlateInterior(r, lum, failures);

                // Measure A: outer edges belonging to this plate.
                for (int e = 0; e < OuterEdges.Length; e++)
                {
                    if (OuterEdges[e].RegionIndex == r)
                    {
                        CheckOuterEdge(OuterEdges[e], lum, outerTestedPairs, outerBaselinePairs, failures);
                    }
                }

                // Measure A: declared composition seam pieces inside this plate.
                List<SeamPieceTask> regionSeams = seamTasksByRegion[r];
                for (int s = 0; s < regionSeams.Count; s++)
                {
                    CheckSeamPiece(r, regionSeams[s], lum, joinTestedPairs, joinBaselinePairs, failures);
                }

                // Extract 40-line Measure A strips and 256-line Measure B band sharpness for joins touching plate r.
                for (int j = 0; j < InternalJoins.Length; j++)
                {
                    InternalJoinSpec join = InternalJoins[j];
                    if (join.RegionA == r)
                    {
                        ExtractJoinSideA(join, lum, out joinStripA[j], out joinBandSharpnessA[j]);
                    }
                    else if (join.RegionB == r)
                    {
                        ExtractJoinSideB(join, lum, out joinStripB[j], out joinBandSharpnessB[j]);
                    }
                }
            }

            // Evaluate all 12 internal joins for Measure A and Measure B ratios.
            for (int j = 0; j < InternalJoins.Length; j++)
            {
                InternalJoinSpec join = InternalJoins[j];
                int lineLength = join.IsVertical ? PlateHeightPx : PlateWidthPx;

                var combinedStack = new float[JoinStackLines * lineLength];
                Array.Copy(joinStripA[j], 0, combinedStack, 0, joinStripA[j].Length);
                Array.Copy(joinStripB[j], 0, combinedStack, joinStripA[j].Length, joinStripB[j].Length);

                double[] roughness = ArtContinuityAnalyzer.PairRoughness(combinedStack, JoinStackLines, lineLength);
                bool joinPass = ArtContinuityAnalyzer.RatiosWithin(
                    roughness,
                    joinTestedPairs,
                    joinBaselinePairs,
                    ArtContinuityAnalyzer.JoinLowBound,
                    ArtContinuityAnalyzer.JoinHighBound,
                    out double worstRatio);
                if (!joinPass)
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "Measure A internal join {0}: worstRatio={1:F4} (joinPair39Roughness={2:F4}) outside [{3:F2}, {4:F2}]",
                        join.Label,
                        worstRatio,
                        roughness[JoinHalfWidthLines - 1],
                        ArtContinuityAnalyzer.JoinLowBound,
                        ArtContinuityAnalyzer.JoinHighBound));
                }

                double sharpA = regionSharpness[join.RegionA];
                double sharpB = regionSharpness[join.RegionB];
                double adjRatio = ComputeMinMaxRatio(sharpA, sharpB);
                if (adjRatio < MinAdjacentPlateSharpnessRatio)
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "Measure B adjacent-plate ratio join {0}: ratio={1:F4} < {2:F2} (REGION_{3:D3}={4:F4}, REGION_{5:D3}={6:F4})",
                        join.Label,
                        adjRatio,
                        MinAdjacentPlateSharpnessRatio,
                        join.RegionA,
                        sharpA,
                        join.RegionB,
                        sharpB));
                }

                double bandA = joinBandSharpnessA[j];
                double bandB = joinBandSharpnessB[j];
                double bandRatio = ComputeMinMaxRatio(bandA, bandB);
                if (bandRatio < MinJoinBandSharpnessRatio)
                {
                    failures.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "Measure B join-band ratio join {0}: ratio={1:F4} < {2:F2} (REGION_{3:D3} band={4:F4}, REGION_{5:D3} band={6:F4})",
                        join.Label,
                        bandRatio,
                        MinJoinBandSharpnessRatio,
                        join.RegionA,
                        bandA,
                        join.RegionB,
                        bandB));
                }
            }

            Assert.That(failures, Is.Empty, string.Join("\n", failures));
        }

        private static float[] LoadPlateLuminance(string groundPath, string fileName)
        {
            PngInfo png = PngReader.ReadPng(groundPath, decodePixels: true);
            Assert.That(png.ColorType, Is.EqualTo(2), "Ground plate must be RGB (colorType 2): " + fileName);
            Assert.That(png.InterlaceMethod, Is.EqualTo(0), "Ground plate must be non-interlaced: " + fileName);
            Assert.That(png.HasTransparencyChunk, Is.False, "Ground plate must not contain tRNS: " + fileName);
            Assert.That(png.Width, Is.EqualTo(PlateWidthPx), "Ground plate width mismatch: " + fileName);
            Assert.That(png.Height, Is.EqualTo(PlateHeightPx), "Ground plate height mismatch: " + fileName);

            return ArtContinuityAnalyzer.ToLuminance(png.Pixels, PlateWidthPx, PlateHeightPx);
        }

        private static void CheckPlateInterior(int regionIndex, float[] lum, List<string> failures)
        {
            // Rows: lum is already row-major (3456 lines of 6144 px).
            double[] rowRoughness = ArtContinuityAnalyzer.PairRoughness(lum, PlateHeightPx, PlateWidthPx);
            List<InteriorPairFailure> rowFailures = ArtContinuityAnalyzer.ScanPlateInterior(
                rowRoughness,
                ArtContinuityAnalyzer.JoinLowBound,
                ArtContinuityAnalyzer.JoinHighBound);
            for (int i = 0; i < rowFailures.Count; i++)
            {
                InteriorPairFailure f = rowFailures[i];
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "Measure A plate interior REGION_{0:D3} rows pair {1}: ratio={2:F4} outside [{3:F2}, {4:F2}]",
                    regionIndex,
                    f.PairIndex,
                    f.Ratio,
                    ArtContinuityAnalyzer.JoinLowBound,
                    ArtContinuityAnalyzer.JoinHighBound));
            }

            // Columns: transpose into column-major stack (6144 lines of 3456 px).
            float[] colStack = ArtContinuityAnalyzer.ExtractColumnStack(
                lum,
                PlateWidthPx,
                PlateHeightPx,
                startCol: 0,
                colCount: PlateWidthPx,
                startRow: 0,
                rowCount: PlateHeightPx);
            double[] colRoughness = ArtContinuityAnalyzer.PairRoughness(colStack, PlateWidthPx, PlateHeightPx);
            List<InteriorPairFailure> colFailures = ArtContinuityAnalyzer.ScanPlateInterior(
                colRoughness,
                ArtContinuityAnalyzer.JoinLowBound,
                ArtContinuityAnalyzer.JoinHighBound);
            for (int i = 0; i < colFailures.Count; i++)
            {
                InteriorPairFailure f = colFailures[i];
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "Measure A plate interior REGION_{0:D3} cols pair {1}: ratio={2:F4} outside [{3:F2}, {4:F2}]",
                    regionIndex,
                    f.PairIndex,
                    f.Ratio,
                    ArtContinuityAnalyzer.JoinLowBound,
                    ArtContinuityAnalyzer.JoinHighBound));
            }
        }

        private static void CheckOuterEdge(
            OuterEdgeSpec edge,
            float[] lum,
            int[] testedPairs,
            int[] baselinePairs,
            List<string> failures)
        {
            float[] stack;
            int lineLength;

            switch (edge.Side)
            {
                case OuterSide.North:
                    lineLength = PlateWidthPx;
                    stack = ArtContinuityAnalyzer.ExtractRowStack(
                        lum,
                        PlateWidthPx,
                        PlateHeightPx,
                        startRow: 0,
                        rowCount: OuterEdgeLines,
                        startCol: 0,
                        colCount: PlateWidthPx);
                    break;
                case OuterSide.South:
                    lineLength = PlateWidthPx;
                    stack = ExtractBottomRowsEdgeInward(lum, OuterEdgeLines);
                    break;
                case OuterSide.West:
                    lineLength = PlateHeightPx;
                    stack = ArtContinuityAnalyzer.ExtractColumnStack(
                        lum,
                        PlateWidthPx,
                        PlateHeightPx,
                        startCol: 0,
                        colCount: OuterEdgeLines,
                        startRow: 0,
                        rowCount: PlateHeightPx);
                    break;
                case OuterSide.East:
                    lineLength = PlateHeightPx;
                    stack = ExtractRightColumnsEdgeInward(lum, OuterEdgeLines);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(edge));
            }

            double[] roughness = ArtContinuityAnalyzer.PairRoughness(stack, OuterEdgeLines, lineLength);
            bool pass = ArtContinuityAnalyzer.RatiosWithin(
                roughness,
                testedPairs,
                baselinePairs,
                ArtContinuityAnalyzer.OuterEdgeLowBound,
                double.PositiveInfinity,
                out double worstRatio);
            if (!pass)
            {
                failures.Add(FormatOuterEdgeFailure(edge, roughness, testedPairs, baselinePairs, worstRatio));
            }
        }

        private static string FormatOuterEdgeFailure(
            OuterEdgeSpec edge,
            double[] roughness,
            int[] testedPairs,
            int[] baselinePairs,
            double worstRatio)
        {
            var baselineValues = new double[baselinePairs.Length];
            for (int i = 0; i < baselinePairs.Length; i++)
            {
                baselineValues[i] = roughness[baselinePairs[i]];
            }

            Array.Sort(baselineValues);
            int mid = baselineValues.Length / 2;
            double median = (baselineValues.Length & 1) == 1
                ? baselineValues[mid]
                : 0.5 * (baselineValues[mid - 1] + baselineValues[mid]);

            if (double.IsNaN(median) || double.IsInfinity(median) || median < ArtContinuityAnalyzer.MinBaselineMedian)
            {
                return string.Format(
                    CultureInfo.InvariantCulture,
                    "Measure A outer edge REGION_{0:D3} {1}: baselineMedian={2:F4} < {3:F2}",
                    edge.RegionIndex,
                    edge.Label,
                    median,
                    ArtContinuityAnalyzer.MinBaselineMedian);
            }

            double minRatio = double.PositiveInfinity;
            for (int i = 0; i < testedPairs.Length; i++)
            {
                double ratio = roughness[testedPairs[i]] / median;
                if (ratio < minRatio)
                {
                    minRatio = ratio;
                }
            }

            return string.Format(
                CultureInfo.InvariantCulture,
                "Measure A outer edge REGION_{0:D3} {1}: minRatio={2:F4} < {3:F2} (worstRatio={4:F4})",
                edge.RegionIndex,
                edge.Label,
                minRatio,
                ArtContinuityAnalyzer.OuterEdgeLowBound,
                worstRatio);
        }

        private static float[] ExtractBottomRowsEdgeInward(float[] lum, int lineCount)
        {
            var stack = new float[lineCount * PlateWidthPx];
            for (int i = 0; i < lineCount; i++)
            {
                int srcRow = PlateHeightPx - 1 - i;
                Array.Copy(lum, srcRow * PlateWidthPx, stack, i * PlateWidthPx, PlateWidthPx);
            }

            return stack;
        }

        private static float[] ExtractRightColumnsEdgeInward(float[] lum, int lineCount)
        {
            var stack = new float[lineCount * PlateHeightPx];
            for (int i = 0; i < lineCount; i++)
            {
                int srcCol = PlateWidthPx - 1 - i;
                int dstBase = i * PlateHeightPx;
                for (int r = 0; r < PlateHeightPx; r++)
                {
                    stack[dstBase + r] = lum[(r * PlateWidthPx) + srcCol];
                }
            }

            return stack;
        }

        private static List<SeamPieceTask>[] BuildSeamTasksByRegion(CompositionSeamEntry[] seams)
        {
            var tasksByRegion = new List<SeamPieceTask>[WorldData.RegionCount];
            for (int r = 0; r < WorldData.RegionCount; r++)
            {
                tasksByRegion[r] = new List<SeamPieceTask>();
            }

            for (int i = 0; i < seams.Length; i++)
            {
                CompositionSeamEntry seam = seams[i];
                if (seam.Axis == "v")
                {
                    int gridCol = seam.PositionPx / PlateWidthPx;
                    int localPos = seam.PositionPx - (gridCol * PlateWidthPx);
                    for (int gridRow = 0; gridRow < 3; gridRow++)
                    {
                        int regStart = gridRow * PlateHeightPx;
                        int regEnd = regStart + PlateHeightPx;
                        int pieceStart = Math.Max(seam.StartPx, regStart);
                        int pieceEnd = Math.Min(seam.EndPx, regEnd);
                        if (pieceStart >= pieceEnd)
                        {
                            continue;
                        }

                        ArtContinuityAnalyzer.ExtendSeamPiece(
                            regStart,
                            regEnd,
                            pieceStart,
                            pieceEnd,
                            out int extStart,
                            out int extEnd);

                        int regionIndex = GridRegions[gridRow, gridCol];
                        tasksByRegion[regionIndex].Add(new SeamPieceTask(
                            i,
                            isVertical: true,
                            seam.PositionPx,
                            localPos,
                            extStart - regStart,
                            extEnd - extStart));
                    }
                }
                else
                {
                    int gridRow = seam.PositionPx / PlateHeightPx;
                    int localPos = seam.PositionPx - (gridRow * PlateHeightPx);
                    for (int gridCol = 0; gridCol < 3; gridCol++)
                    {
                        int regStart = gridCol * PlateWidthPx;
                        int regEnd = regStart + PlateWidthPx;
                        int pieceStart = Math.Max(seam.StartPx, regStart);
                        int pieceEnd = Math.Min(seam.EndPx, regEnd);
                        if (pieceStart >= pieceEnd)
                        {
                            continue;
                        }

                        ArtContinuityAnalyzer.ExtendSeamPiece(
                            regStart,
                            regEnd,
                            pieceStart,
                            pieceEnd,
                            out int extStart,
                            out int extEnd);

                        int regionIndex = GridRegions[gridRow, gridCol];
                        tasksByRegion[regionIndex].Add(new SeamPieceTask(
                            i,
                            isVertical: false,
                            seam.PositionPx,
                            localPos,
                            extStart - regStart,
                            extEnd - extStart));
                    }
                }
            }

            return tasksByRegion;
        }

        private static void CheckSeamPiece(
            int regionIndex,
            SeamPieceTask task,
            float[] lum,
            int[] testedPairs,
            int[] baselinePairs,
            List<string> failures)
        {
            float[] stack = task.IsVertical
                ? ArtContinuityAnalyzer.ExtractColumnStack(
                    lum,
                    PlateWidthPx,
                    PlateHeightPx,
                    startCol: task.LocalPositionPx - JoinHalfWidthLines,
                    colCount: JoinStackLines,
                    startRow: task.LocalStartPx,
                    rowCount: task.LocalLengthPx)
                : ArtContinuityAnalyzer.ExtractRowStack(
                    lum,
                    PlateWidthPx,
                    PlateHeightPx,
                    startRow: task.LocalPositionPx - JoinHalfWidthLines,
                    rowCount: JoinStackLines,
                    startCol: task.LocalStartPx,
                    colCount: task.LocalLengthPx);

            double[] roughness = ArtContinuityAnalyzer.PairRoughness(stack, JoinStackLines, task.LocalLengthPx);
            bool pass = ArtContinuityAnalyzer.RatiosWithin(
                roughness,
                testedPairs,
                baselinePairs,
                ArtContinuityAnalyzer.JoinLowBound,
                ArtContinuityAnalyzer.JoinHighBound,
                out double worstRatio);
            if (!pass)
            {
                failures.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "Measure A compositionSeam[{0}] ({1} pos={2} REGION_{3:D3} localSpan=[{4},{5})): worstRatio={6:F4} (seamPair39Roughness={7:F4}) outside [{8:F2}, {9:F2}]",
                    task.SeamIndex,
                    task.IsVertical ? "v" : "h",
                    task.MasterPositionPx,
                    regionIndex,
                    task.LocalStartPx,
                    task.LocalStartPx + task.LocalLengthPx,
                    worstRatio,
                    roughness[JoinHalfWidthLines - 1],
                    ArtContinuityAnalyzer.JoinLowBound,
                    ArtContinuityAnalyzer.JoinHighBound));
            }
        }

        private static void ExtractJoinSideA(
            InternalJoinSpec join,
            float[] lum,
            out float[] strip40,
            out double bandSharpness)
        {
            if (join.IsVertical)
            {
                strip40 = ArtContinuityAnalyzer.ExtractColumnStack(
                    lum,
                    PlateWidthPx,
                    PlateHeightPx,
                    startCol: PlateWidthPx - JoinHalfWidthLines,
                    colCount: JoinHalfWidthLines,
                    startRow: 0,
                    rowCount: PlateHeightPx);

                float[] band = ArtContinuityAnalyzer.ExtractRowStack(
                    lum,
                    PlateWidthPx,
                    PlateHeightPx,
                    startRow: 0,
                    rowCount: PlateHeightPx,
                    startCol: PlateWidthPx - JoinBandDepthLines,
                    colCount: JoinBandDepthLines);
                bandSharpness = ArtContinuityAnalyzer.MeanSharpness(band, JoinBandDepthLines, PlateHeightPx);
            }
            else
            {
                strip40 = ArtContinuityAnalyzer.ExtractRowStack(
                    lum,
                    PlateWidthPx,
                    PlateHeightPx,
                    startRow: PlateHeightPx - JoinHalfWidthLines,
                    rowCount: JoinHalfWidthLines,
                    startCol: 0,
                    colCount: PlateWidthPx);

                float[] band = ArtContinuityAnalyzer.ExtractRowStack(
                    lum,
                    PlateWidthPx,
                    PlateHeightPx,
                    startRow: PlateHeightPx - JoinBandDepthLines,
                    rowCount: JoinBandDepthLines,
                    startCol: 0,
                    colCount: PlateWidthPx);
                bandSharpness = ArtContinuityAnalyzer.MeanSharpness(band, PlateWidthPx, JoinBandDepthLines);
            }
        }

        private static void ExtractJoinSideB(
            InternalJoinSpec join,
            float[] lum,
            out float[] strip40,
            out double bandSharpness)
        {
            if (join.IsVertical)
            {
                strip40 = ArtContinuityAnalyzer.ExtractColumnStack(
                    lum,
                    PlateWidthPx,
                    PlateHeightPx,
                    startCol: 0,
                    colCount: JoinHalfWidthLines,
                    startRow: 0,
                    rowCount: PlateHeightPx);

                float[] band = ArtContinuityAnalyzer.ExtractRowStack(
                    lum,
                    PlateWidthPx,
                    PlateHeightPx,
                    startRow: 0,
                    rowCount: PlateHeightPx,
                    startCol: 0,
                    colCount: JoinBandDepthLines);
                bandSharpness = ArtContinuityAnalyzer.MeanSharpness(band, JoinBandDepthLines, PlateHeightPx);
            }
            else
            {
                strip40 = ArtContinuityAnalyzer.ExtractRowStack(
                    lum,
                    PlateWidthPx,
                    PlateHeightPx,
                    startRow: 0,
                    rowCount: JoinHalfWidthLines,
                    startCol: 0,
                    colCount: PlateWidthPx);

                float[] band = ArtContinuityAnalyzer.ExtractRowStack(
                    lum,
                    PlateWidthPx,
                    PlateHeightPx,
                    startRow: 0,
                    rowCount: JoinBandDepthLines,
                    startCol: 0,
                    colCount: PlateWidthPx);
                bandSharpness = ArtContinuityAnalyzer.MeanSharpness(band, PlateWidthPx, JoinBandDepthLines);
            }
        }

        private static double ComputeMinMaxRatio(double a, double b)
        {
            double max = Math.Max(a, b);
            if (max <= 0.0)
            {
                return 0.0;
            }

            return Math.Min(a, b) / max;
        }
    }
}
