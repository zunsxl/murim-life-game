using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Murim.Tests.Editor.Art
{
    /// <summary>
    /// Single failing pair reported by <see cref="ArtContinuityAnalyzer.ScanPlateInterior"/>.
    /// </summary>
    public readonly struct InteriorPairFailure
    {
        public int PairIndex { get; }
        public double Ratio { get; }

        public InteriorPairFailure(int pairIndex, double ratio)
        {
            PairIndex = pairIndex;
            Ratio = ratio;
        }
    }

    /// <summary>
    /// Pure continuity, sharpness, cutout-hashing, and base-grounding measures defined in v0.4.0-technical §3.2–§3.3.
    /// </summary>
    public static class ArtContinuityAnalyzer
    {
        public const double MinBaselineMedian = 0.05;
        public const double JoinLowBound = 0.50;
        public const double JoinHighBound = 2.00;
        public const double OuterEdgeLowBound = 0.50;
        public const int MinSeamPieceLengthPx = 2048;
        public const int JoinHalfWidthLines = 40;
        public const int OuterEdgeLines = 40;
        public const int InteriorEdgeMarginPairs = 48;
        public const int InteriorBaselineOffsetMin = 9;
        public const int InteriorBaselineOffsetMax = 40;
        public const byte PaintedAlphaThreshold = 128;

        private const string LowerHexDigits = "0123456789abcdef";

        /// <summary>
        /// Converts top-down row-major 8-bit sRGB <paramref name="rgb"/> bytes into Rec. 709 luminance floats.
        /// </summary>
        public static float[] ToLuminance(byte[] rgb, int width, int height)
        {
            if (rgb == null)
            {
                throw new ArgumentNullException(nameof(rgb));
            }

            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width));
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height));
            }

            int pixelCount = checked(width * height);
            int expectedBytes = checked(pixelCount * 3);
            if (rgb.Length != expectedBytes)
            {
                throw new ArgumentException("RGB buffer length does not match width * height * 3.", nameof(rgb));
            }

            var lum = new float[pixelCount];
            for (int i = 0; i < pixelCount; i++)
            {
                int offset = i * 3;
                lum[i] = (0.2126f * rgb[offset])
                    + (0.7152f * rgb[offset + 1])
                    + (0.0722f * rgb[offset + 2]);
            }

            return lum;
        }

        /// <summary>
        /// Computes adjacent-line mean absolute luminance difference for a line-major stack.
        /// Sums are accumulated in <see cref="double"/> in ascending index order.
        /// </summary>
        public static double[] PairRoughness(float[] stack, int lineCount, int lineLength)
        {
            if (stack == null)
            {
                throw new ArgumentNullException(nameof(stack));
            }

            if (lineCount < 2)
            {
                throw new ArgumentOutOfRangeException(nameof(lineCount));
            }

            if (lineLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(lineLength));
            }

            int expectedLength = checked(lineCount * lineLength);
            if (stack.Length != expectedLength)
            {
                throw new ArgumentException("Stack length does not match lineCount * lineLength.", nameof(stack));
            }

            int pairCount = lineCount - 1;
            var roughness = new double[pairCount];
            for (int p = 0; p < pairCount; p++)
            {
                int offsetA = p * lineLength;
                int offsetB = (p + 1) * lineLength;
                double sum = 0.0;
                for (int k = 0; k < lineLength; k++)
                {
                    sum += Math.Abs((double)stack[offsetB + k] - stack[offsetA + k]);
                }

                roughness[p] = sum / lineLength;
            }

            return roughness;
        }

        /// <summary>
        /// Evaluates tested pair roughness ratios against the baseline median.
        /// Returns <c>false</c> with <paramref name="worstRatio"/> = 0 when the baseline median &lt; 0.05;
        /// otherwise returns <c>true</c> iff every tested ratio lies in [<paramref name="low"/>, <paramref name="high"/>].
        /// </summary>
        public static bool RatiosWithin(
            double[] m,
            int[] testedPairs,
            int[] baselinePairs,
            double low,
            double high,
            out double worstRatio)
        {
            if (m == null)
            {
                throw new ArgumentNullException(nameof(m));
            }

            if (testedPairs == null)
            {
                throw new ArgumentNullException(nameof(testedPairs));
            }

            if (baselinePairs == null)
            {
                throw new ArgumentNullException(nameof(baselinePairs));
            }

            if (testedPairs.Length == 0)
            {
                throw new ArgumentException("At least one tested pair index is required.", nameof(testedPairs));
            }

            if (baselinePairs.Length == 0)
            {
                throw new ArgumentException("At least one baseline pair index is required.", nameof(baselinePairs));
            }

            if (double.IsNaN(low) || double.IsNaN(high))
            {
                worstRatio = 0.0;
                return false;
            }

            var baselineValues = new double[baselinePairs.Length];
            for (int i = 0; i < baselinePairs.Length; i++)
            {
                int idx = baselinePairs[i];
                if (idx < 0 || idx >= m.Length)
                {
                    throw new ArgumentOutOfRangeException(nameof(baselinePairs));
                }

                double val = m[idx];
                if (double.IsNaN(val) || double.IsInfinity(val))
                {
                    worstRatio = 0.0;
                    return false;
                }

                baselineValues[i] = val;
            }

            Array.Sort(baselineValues);
            int mid = baselineValues.Length / 2;
            double median = (baselineValues.Length & 1) == 1
                ? baselineValues[mid]
                : 0.5 * (baselineValues[mid - 1] + baselineValues[mid]);

            if (double.IsNaN(median) || double.IsInfinity(median) || median < MinBaselineMedian)
            {
                worstRatio = 0.0;
                return false;
            }

            bool allWithin = true;
            double selectedWorstRatio = 0.0;
            double maxLogDistance = -1.0;

            for (int i = 0; i < testedPairs.Length; i++)
            {
                int idx = testedPairs[i];
                if (idx < 0 || idx >= m.Length)
                {
                    throw new ArgumentOutOfRangeException(nameof(testedPairs));
                }

                double ratio = m[idx] / median;
                if (double.IsNaN(ratio) || double.IsInfinity(ratio) || ratio < low || ratio > high)
                {
                    allWithin = false;
                }

                double logDistance = (double.IsNaN(ratio) || ratio <= 0.0)
                    ? double.PositiveInfinity
                    : Math.Abs(Math.Log(ratio));

                if (i == 0 || logDistance > maxLogDistance)
                {
                    maxLogDistance = logDistance;
                    selectedWorstRatio = ratio;
                }
            }

            worstRatio = selectedWorstRatio;
            return allWithin;
        }

        /// <summary>
        /// Computes the mean 4-neighbor absolute Laplacian sharpness over interior pixels x in [1, width-2], y in [1, height-2].
        /// Sums are accumulated in <see cref="double"/> in ascending index order.
        /// </summary>
        public static double MeanSharpness(float[] lum, int width, int height)
        {
            if (lum == null)
            {
                throw new ArgumentNullException(nameof(lum));
            }

            if (width < 3)
            {
                throw new ArgumentOutOfRangeException(nameof(width));
            }

            if (height < 3)
            {
                throw new ArgumentOutOfRangeException(nameof(height));
            }

            int expectedLength = checked(width * height);
            if (lum.Length != expectedLength)
            {
                throw new ArgumentException("Luminance array length does not match width * height.", nameof(lum));
            }

            double sum = 0.0;
            for (int y = 1; y <= height - 2; y++)
            {
                int row = y * width;
                int rowUp = (y - 1) * width;
                int rowDown = (y + 1) * width;
                for (int x = 1; x <= width - 2; x++)
                {
                    double laplacian = (4.0 * lum[row + x])
                        - lum[row + x - 1]
                        - lum[row + x + 1]
                        - lum[rowUp + x]
                        - lum[rowDown + x];
                    sum += Math.Abs(laplacian);
                }
            }

            long interiorCount = (long)(width - 2) * (height - 2);
            return sum / interiorCount;
        }

        /// <summary>
        /// Returns lower-case hex SHA-256 over little-endian int32 width, int32 height, and top-down RGBA bytes
        /// with RGB zeroed wherever alpha == 0.
        /// </summary>
        public static string CutoutContentHash(byte[] rgba, int width, int height)
        {
            if (rgba == null)
            {
                throw new ArgumentNullException(nameof(rgba));
            }

            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width));
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height));
            }

            int pixelCount = checked(width * height);
            int expectedBytes = checked(pixelCount * 4);
            if (rgba.Length != expectedBytes)
            {
                throw new ArgumentException("RGBA buffer length does not match width * height * 4.", nameof(rgba));
            }

            var payload = new byte[checked(8 + expectedBytes)];
            payload[0] = (byte)(width & 0xFF);
            payload[1] = (byte)((width >> 8) & 0xFF);
            payload[2] = (byte)((width >> 16) & 0xFF);
            payload[3] = (byte)((width >> 24) & 0xFF);
            payload[4] = (byte)(height & 0xFF);
            payload[5] = (byte)((height >> 8) & 0xFF);
            payload[6] = (byte)((height >> 16) & 0xFF);
            payload[7] = (byte)((height >> 24) & 0xFF);

            for (int i = 0; i < pixelCount; i++)
            {
                int src = i * 4;
                int dst = 8 + src;
                byte alpha = rgba[src + 3];
                if (alpha == 0)
                {
                    payload[dst] = 0;
                    payload[dst + 1] = 0;
                    payload[dst + 2] = 0;
                    payload[dst + 3] = 0;
                }
                else
                {
                    payload[dst] = rgba[src];
                    payload[dst + 1] = rgba[src + 1];
                    payload[dst + 2] = rgba[src + 2];
                    payload[dst + 3] = alpha;
                }
            }

            using var sha256 = SHA256.Create();
            byte[] digest = sha256.ComputeHash(payload);
            var hex = new char[digest.Length * 2];
            for (int i = 0; i < digest.Length; i++)
            {
                byte b = digest[i];
                hex[i * 2] = LowerHexDigits[b >> 4];
                hex[(i * 2) + 1] = LowerHexDigits[b & 0x0F];
            }

            return new string(hex);
        }

        /// <summary>
        /// Measures the largest share of painted columns (any pixel with alpha &gt;= 128)
        /// whose lowest painted row lies within 1 row of one common row. Returns 0.0 when no column is painted.
        /// </summary>
        public static double BottomFlatShare(byte[] rgba, int width, int height, out int paintedColumns)
        {
            if (rgba == null)
            {
                throw new ArgumentNullException(nameof(rgba));
            }

            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width));
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height));
            }

            int expectedBytes = checked(width * height * 4);
            if (rgba.Length != expectedBytes)
            {
                throw new ArgumentException("RGBA buffer length does not match width * height * 4.", nameof(rgba));
            }

            var bottomRowCounts = new int[height];
            int painted = 0;

            for (int x = 0; x < width; x++)
            {
                for (int y = height - 1; y >= 0; y--)
                {
                    byte alpha = rgba[(((y * width) + x) * 4) + 3];
                    if (alpha >= PaintedAlphaThreshold)
                    {
                        bottomRowCounts[y]++;
                        painted++;
                        break;
                    }
                }
            }

            paintedColumns = painted;
            if (painted == 0)
            {
                return 0.0;
            }

            int maxColumnsWithinOneRow = 0;
            for (int r = 0; r < height; r++)
            {
                int windowCount = bottomRowCounts[r];
                if (r > 0)
                {
                    windowCount += bottomRowCounts[r - 1];
                }

                if (r + 1 < height)
                {
                    windowCount += bottomRowCounts[r + 1];
                }

                if (windowCount > maxColumnsWithinOneRow)
                {
                    maxColumnsWithinOneRow = windowCount;
                }
            }

            return (double)maxColumnsWithinOneRow / painted;
        }

        /// <summary>
        /// Extends a half-open seam piece [<paramref name="pieceStart"/>, <paramref name="pieceEnd"/>) inside
        /// [<paramref name="regionStart"/>, <paramref name="regionEnd"/>) to at least 2048 px symmetrically,
        /// then shifts to remain inside the region span.
        /// </summary>
        public static void ExtendSeamPiece(
            int regionStart,
            int regionEnd,
            int pieceStart,
            int pieceEnd,
            out int extendedStart,
            out int extendedEnd)
        {
            if (regionEnd <= regionStart)
            {
                throw new ArgumentException("regionEnd must be greater than regionStart.");
            }

            if (pieceStart < regionStart || pieceEnd > regionEnd || pieceEnd <= pieceStart)
            {
                throw new ArgumentOutOfRangeException(nameof(pieceStart), "Seam piece must be a non-empty sub-span of the region.");
            }

            int pieceLength = pieceEnd - pieceStart;
            int regionLength = regionEnd - regionStart;
            if (pieceLength >= MinSeamPieceLengthPx)
            {
                extendedStart = pieceStart;
                extendedEnd = pieceEnd;
                return;
            }

            if (regionLength <= MinSeamPieceLengthPx)
            {
                extendedStart = regionStart;
                extendedEnd = regionEnd;
                return;
            }

            int deficit = MinSeamPieceLengthPx - pieceLength;
            int padBefore = deficit / 2;
            int padAfter = deficit - padBefore;

            int start = pieceStart - padBefore;
            int end = pieceEnd + padAfter;

            if (start < regionStart)
            {
                int shift = regionStart - start;
                start += shift;
                end += shift;
            }
            else if (end > regionEnd)
            {
                int shift = end - regionEnd;
                start -= shift;
                end -= shift;
            }

            extendedStart = start;
            extendedEnd = end;
        }

        /// <summary>
        /// Returns the Measure A join / declared-seam tested pair indices (31..47).
        /// </summary>
        public static int[] CreateJoinTestedPairs()
        {
            var pairs = new int[17];
            for (int i = 0; i < pairs.Length; i++)
            {
                pairs[i] = 31 + i;
            }

            return pairs;
        }

        /// <summary>
        /// Returns the Measure A join / declared-seam baseline pair indices (0..30 and 48..78).
        /// </summary>
        public static int[] CreateJoinBaselinePairs()
        {
            var pairs = new int[62];
            int idx = 0;
            for (int p = 0; p <= 30; p++)
            {
                pairs[idx++] = p;
            }

            for (int p = 48; p <= 78; p++)
            {
                pairs[idx++] = p;
            }

            return pairs;
        }

        /// <summary>
        /// Returns the Measure A outer-edge tested pair indices (0..7).
        /// </summary>
        public static int[] CreateOuterEdgeTestedPairs()
        {
            var pairs = new int[8];
            for (int i = 0; i < pairs.Length; i++)
            {
                pairs[i] = i;
            }

            return pairs;
        }

        /// <summary>
        /// Returns the Measure A outer-edge baseline pair indices (8..38).
        /// </summary>
        public static int[] CreateOuterEdgeBaselinePairs()
        {
            var pairs = new int[31];
            for (int i = 0; i < pairs.Length; i++)
            {
                pairs[i] = 8 + i;
            }

            return pairs;
        }

        /// <summary>
        /// Runs the Measure A plate-interior scan across all pairs p in [48, n - 49] with baseline
        /// p-40..p-9 and p+9..p+40 and returns every failing pair.
        /// </summary>
        public static List<InteriorPairFailure> ScanPlateInterior(
            double[] pairRoughness,
            double low = JoinLowBound,
            double high = JoinHighBound)
        {
            if (pairRoughness == null)
            {
                throw new ArgumentNullException(nameof(pairRoughness));
            }

            var failures = new List<InteriorPairFailure>();
            int n = pairRoughness.Length;
            int lastPair = n - 1 - InteriorEdgeMarginPairs;
            if (lastPair < InteriorEdgeMarginPairs)
            {
                return failures;
            }

            int baselineSideCount = InteriorBaselineOffsetMax - InteriorBaselineOffsetMin + 1;
            var tested = new int[1];
            var baseline = new int[baselineSideCount * 2];

            for (int p = InteriorEdgeMarginPairs; p <= lastPair; p++)
            {
                tested[0] = p;
                int b = 0;
                for (int offset = InteriorBaselineOffsetMax; offset >= InteriorBaselineOffsetMin; offset--)
                {
                    baseline[b++] = p - offset;
                }

                for (int offset = InteriorBaselineOffsetMin; offset <= InteriorBaselineOffsetMax; offset++)
                {
                    baseline[b++] = p + offset;
                }

                if (!RatiosWithin(pairRoughness, tested, baseline, low, high, out double ratio))
                {
                    failures.Add(new InteriorPairFailure(p, ratio));
                }
            }

            return failures;
        }

        /// <summary>
        /// Extracts a line-major stack of <paramref name="rowCount"/> horizontal rows starting at
        /// (<paramref name="startCol"/>, <paramref name="startRow"/>), each of length <paramref name="colCount"/>.
        /// </summary>
        public static float[] ExtractRowStack(
            float[] lum,
            int width,
            int height,
            int startRow,
            int rowCount,
            int startCol,
            int colCount)
        {
            ValidateSubrect(lum, width, height, startCol, colCount, startRow, rowCount);

            var stack = new float[checked(rowCount * colCount)];
            for (int r = 0; r < rowCount; r++)
            {
                Array.Copy(lum, ((startRow + r) * width) + startCol, stack, r * colCount, colCount);
            }

            return stack;
        }

        /// <summary>
        /// Extracts a line-major stack of <paramref name="colCount"/> vertical columns starting at
        /// (<paramref name="startCol"/>, <paramref name="startRow"/>), each of length <paramref name="rowCount"/>.
        /// </summary>
        public static float[] ExtractColumnStack(
            float[] lum,
            int width,
            int height,
            int startCol,
            int colCount,
            int startRow,
            int rowCount)
        {
            ValidateSubrect(lum, width, height, startCol, colCount, startRow, rowCount);

            var stack = new float[checked(colCount * rowCount)];
            for (int c = 0; c < colCount; c++)
            {
                int srcCol = startCol + c;
                int dstBase = c * rowCount;
                for (int r = 0; r < rowCount; r++)
                {
                    stack[dstBase + r] = lum[((startRow + r) * width) + srcCol];
                }
            }

            return stack;
        }

        private static void ValidateSubrect(
            float[] lum,
            int width,
            int height,
            int startCol,
            int colCount,
            int startRow,
            int rowCount)
        {
            if (lum == null)
            {
                throw new ArgumentNullException(nameof(lum));
            }

            if (width <= 0 || height <= 0 || lum.Length != checked(width * height))
            {
                throw new ArgumentException("Luminance dimensions do not match array length.");
            }

            if (startCol < 0 || colCount <= 0 || (long)startCol + colCount > width)
            {
                throw new ArgumentOutOfRangeException(nameof(startCol));
            }

            if (startRow < 0 || rowCount <= 0 || (long)startRow + rowCount > height)
            {
                throw new ArgumentOutOfRangeException(nameof(startRow));
            }
        }
    }
}
