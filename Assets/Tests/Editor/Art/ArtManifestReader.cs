using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Text;
using UnityEngine;

namespace Murim.Tests.Editor.Art
{
    /// <summary>
    /// Validated composition seam entry parsed from <c>master-canvas.manifest.json</c>.
    /// </summary>
    public sealed class CompositionSeamEntry
    {
        public string Axis { get; }
        public int PositionPx { get; }
        public int StartPx { get; }
        public int EndPx { get; }

        public CompositionSeamEntry(string axis, int positionPx, int startPx, int endPx)
        {
            Axis = axis;
            PositionPx = positionPx;
            StartPx = startPx;
            EndPx = endPx;
        }
    }

    /// <summary>
    /// Validated <c>master-canvas.manifest.json</c> payload.
    /// </summary>
    public sealed class CanvasManifestData
    {
        public int CanvasWidthPx { get; }
        public int CanvasHeightPx { get; }
        public CompositionSeamEntry[] CompositionSeams { get; }

        public CanvasManifestData(int canvasWidthPx, int canvasHeightPx, CompositionSeamEntry[] compositionSeams)
        {
            CanvasWidthPx = canvasWidthPx;
            CanvasHeightPx = canvasHeightPx;
            CompositionSeams = compositionSeams;
        }
    }

    /// <summary>
    /// Validated cutout rectangle in atlas and master pixel coordinates.
    /// </summary>
    public sealed class ManifestCutoutRect
    {
        public int AtlasX { get; }
        public int AtlasY { get; }
        public int WidthPx { get; }
        public int HeightPx { get; }
        public int MasterX0 { get; }
        public int MasterY0 { get; }

        public ManifestCutoutRect(int atlasX, int atlasY, int widthPx, int heightPx, int masterX0, int masterY0)
        {
            AtlasX = atlasX;
            AtlasY = atlasY;
            WidthPx = widthPx;
            HeightPx = heightPx;
            MasterX0 = masterX0;
            MasterY0 = masterY0;
        }
    }

    /// <summary>
    /// Validated occluder entry parsed from <c>occluders_region_00N.manifest.json</c>.
    /// </summary>
    public sealed class ManifestOccluderEntry
    {
        public string Id { get; }
        public string Mode { get; }
        public double AnchorMasterX { get; }
        public double AnchorMasterY { get; }
        public ManifestCutoutRect Base { get; }
        public bool HasCanopy { get; }
        public ManifestCutoutRect Canopy { get; }
        public bool HasFadeRect { get; }
        public double FadeMinXMasterPx { get; }
        public double FadeMinYMasterPx { get; }
        public double FadeMaxXMasterPx { get; }
        public double FadeMaxYMasterPx { get; }
        public bool HasFootprint { get; }
        public double FootprintAxMasterPx { get; }
        public double FootprintAyMasterPx { get; }
        public double FootprintBxMasterPx { get; }
        public double FootprintByMasterPx { get; }
        public double FootprintRadiusPx { get; }

        public ManifestOccluderEntry(
            string id,
            string mode,
            double anchorMasterX,
            double anchorMasterY,
            ManifestCutoutRect baseRect,
            bool hasCanopy,
            ManifestCutoutRect canopyRect,
            bool hasFadeRect,
            double fadeMinXMasterPx,
            double fadeMinYMasterPx,
            double fadeMaxXMasterPx,
            double fadeMaxYMasterPx,
            bool hasFootprint,
            double footprintAxMasterPx,
            double footprintAyMasterPx,
            double footprintBxMasterPx,
            double footprintByMasterPx,
            double footprintRadiusPx)
        {
            Id = id;
            Mode = mode;
            AnchorMasterX = anchorMasterX;
            AnchorMasterY = anchorMasterY;
            Base = baseRect;
            HasCanopy = hasCanopy;
            Canopy = canopyRect;
            HasFadeRect = hasFadeRect;
            FadeMinXMasterPx = fadeMinXMasterPx;
            FadeMinYMasterPx = fadeMinYMasterPx;
            FadeMaxXMasterPx = fadeMaxXMasterPx;
            FadeMaxYMasterPx = fadeMaxYMasterPx;
            HasFootprint = hasFootprint;
            FootprintAxMasterPx = footprintAxMasterPx;
            FootprintAyMasterPx = footprintAyMasterPx;
            FootprintBxMasterPx = footprintBxMasterPx;
            FootprintByMasterPx = footprintByMasterPx;
            FootprintRadiusPx = footprintRadiusPx;
        }
    }

    /// <summary>
    /// Validated <c>occluders_region_00N.manifest.json</c> payload.
    /// </summary>
    public sealed class OccluderManifestData
    {
        public int RegionIndex { get; }
        public int AtlasWidthPx { get; }
        public int AtlasHeightPx { get; }
        public ManifestOccluderEntry[] Occluders { get; }

        public OccluderManifestData(
            int regionIndex,
            int atlasWidthPx,
            int atlasHeightPx,
            ManifestOccluderEntry[] occluders)
        {
            RegionIndex = regionIndex;
            AtlasWidthPx = atlasWidthPx;
            AtlasHeightPx = atlasHeightPx;
            Occluders = occluders;
        }
    }

    /// <summary>
    /// Validated barrier polygon entry parsed from <c>ground-collision.manifest.json</c>.
    /// </summary>
    public sealed class ManifestBarrierEntry
    {
        public string Label { get; }
        public string Kind { get; }
        public double[] XyMasterPx { get; }

        public ManifestBarrierEntry(string label, string kind, double[] xyMasterPx)
        {
            Label = label;
            Kind = kind;
            XyMasterPx = xyMasterPx;
        }
    }

    /// <summary>
    /// Validated standalone ground-baked footprint capsule parsed from <c>ground-collision.manifest.json</c>.
    /// </summary>
    public sealed class ManifestFootprintEntry
    {
        public double AxMasterPx { get; }
        public double AyMasterPx { get; }
        public double BxMasterPx { get; }
        public double ByMasterPx { get; }
        public double RadiusPx { get; }

        public ManifestFootprintEntry(
            double axMasterPx,
            double ayMasterPx,
            double bxMasterPx,
            double byMasterPx,
            double radiusPx)
        {
            AxMasterPx = axMasterPx;
            AyMasterPx = ayMasterPx;
            BxMasterPx = bxMasterPx;
            ByMasterPx = byMasterPx;
            RadiusPx = radiusPx;
        }
    }

    /// <summary>
    /// Validated per-region barriers and standalone footprints parsed from <c>ground-collision.manifest.json</c>.
    /// </summary>
    public sealed class GroundCollisionRegionData
    {
        public int RegionIndex { get; }
        public ManifestBarrierEntry[] Barriers { get; }
        public ManifestFootprintEntry[] Footprints { get; }

        public GroundCollisionRegionData(
            int regionIndex,
            ManifestBarrierEntry[] barriers,
            ManifestFootprintEntry[] footprints)
        {
            RegionIndex = regionIndex;
            Barriers = barriers;
            Footprints = footprints;
        }
    }

    /// <summary>
    /// Validated <c>ground-collision.manifest.json</c> payload covering all nine regions (0..8).
    /// </summary>
    public sealed class GroundCollisionManifestData
    {
        public GroundCollisionRegionData[] Regions { get; }

        public GroundCollisionManifestData(GroundCollisionRegionData[] regions)
        {
            Regions = regions;
        }
    }

    /// <summary>
    /// Safe Editor-test reader and strict schema validator for untrusted v0.4.0 non-shipping master manifests (§4.5).
    /// </summary>
    public static class ArtManifestReader
    {
        public const long MaxManifestBytes = 1024L * 1024L;
        public const int CanvasWidthPx = 18432;
        public const int CanvasHeightPx = 10368;
        public const int RegionCount = 9;
        public const int MaxOccludersPerRegion = 450;
        public const int MaxBarriersPerRegion = 64;
        public const int MaxFootprintsPerRegion = 250;
        public const int MaxCompositionSeams = 512;
        public const int MinCutoutSizePx = 16;
        public const int MinBarrierCoordCount = 6;
        public const int MaxBarrierCoordCount = 256;
        public const int MinSeamLengthPx = 256;
        public const int MinSeamMarginPx = 48;
        public const int MaxIdentifierLength = 64;

        private const int VerticalBoundary0 = 6144;
        private const int VerticalBoundary1 = 12288;
        private const int HorizontalBoundary0 = 3456;
        private const int HorizontalBoundary1 = 6912;

        [Serializable]
        private sealed class CanvasManifestDto
        {
            public int canvasWidthPx = 0;
            public int canvasHeightPx = 0;
            public CompositionSeamDto[] compositionSeams = null;
        }

        [Serializable]
        private sealed class CompositionSeamDto
        {
            public string axis = null;
            public int positionPx = 0;
            public int startPx = 0;
            public int endPx = 0;
        }

        [Serializable]
        private sealed class OccluderManifestDto
        {
            public int regionIndex = 0;
            public int atlasWidthPx = 0;
            public int atlasHeightPx = 0;
            public OccluderEntryDto[] occluders = null;
        }

        [Serializable]
        private sealed class OccluderEntryDto
        {
            public string id = null;
            public string mode = null;
            public double[] anchorMasterPx = null;
            public CutoutRectDto @base = null;
            public CutoutRectDto canopy = null;
            public double[] fadeRectMasterPx = null;
            public double[] footprintMasterPx = null;
        }

        [Serializable]
        private sealed class CutoutRectDto
        {
            public int atlasX = 0;
            public int atlasY = 0;
            public int widthPx = 0;
            public int heightPx = 0;
            public int masterX0 = 0;
            public int masterY0 = 0;
        }

        [Serializable]
        private sealed class GroundCollisionManifestDto
        {
            public GroundCollisionRegionDto[] regions = null;
        }

        [Serializable]
        private sealed class GroundCollisionRegionDto
        {
            public int regionIndex = 0;
            public BarrierEntryDto[] barriers = null;
            public FootprintEntryDto[] footprints = null;
        }

        [Serializable]
        private sealed class BarrierEntryDto
        {
            public string label = null;
            public string kind = null;
            public double[] xyMasterPx = null;
        }

        [Serializable]
        private sealed class FootprintEntryDto
        {
            public double[] capsuleMasterPx = null;
        }

        /// <summary>
        /// Reads a repository-relative JSON manifest file after verifying it is not rooted, contains no parent
        /// traversal segments, exists, and does not exceed 1 MiB. All failure reasons are path-free.
        /// </summary>
        public static bool TryReadManifestFile(string repositoryRelativePath, out string json, out string reason)
        {
            return TryReadManifestFile(null, repositoryRelativePath, out json, out reason);
        }

        internal static bool TryReadManifestFile(
            string baseDirectory,
            string repositoryRelativePath,
            out string json,
            out string reason)
        {
            json = null;
            reason = string.Empty;

            if (string.IsNullOrWhiteSpace(repositoryRelativePath))
            {
                reason = "manifest path is empty";
                return false;
            }

            string fileName = "manifest";
            try
            {
                if (Path.IsPathRooted(repositoryRelativePath) || ContainsParentTraversal(repositoryRelativePath))
                {
                    reason = "manifest path must be repository-relative";
                    return false;
                }

                fileName = Path.GetFileName(repositoryRelativePath);
                if (string.IsNullOrEmpty(fileName))
                {
                    reason = "manifest file name is empty";
                    return false;
                }

                string targetPath = string.IsNullOrEmpty(baseDirectory)
                    ? repositoryRelativePath
                    : Path.Combine(baseDirectory, repositoryRelativePath);

                if (!File.Exists(targetPath))
                {
                    reason = "manifest file missing: " + fileName;
                    return false;
                }

                var fileInfo = new FileInfo(targetPath);
                if (fileInfo.Length > MaxManifestBytes)
                {
                    reason = "manifest file exceeds 1 MiB cap: " + fileName;
                    return false;
                }

                json = File.ReadAllText(targetPath, Encoding.UTF8);
                return true;
            }
            catch (IOException)
            {
                reason = "manifest file unreadable: " + fileName;
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                reason = "manifest file unreadable: " + fileName;
                return false;
            }
            catch (SecurityException)
            {
                reason = "manifest file unreadable: " + fileName;
                return false;
            }
            catch (ArgumentException)
            {
                reason = "manifest file unreadable: " + fileName;
                return false;
            }
            catch (NotSupportedException)
            {
                reason = "manifest file unreadable: " + fileName;
                return false;
            }
        }

        /// <summary>
        /// Parses and validates <c>master-canvas.manifest.json</c> against every rule in v0.4.0-technical §4.5.
        /// </summary>
        public static bool TryParseCanvas(string json, out CanvasManifestData manifest, out string reason)
        {
            manifest = null;
            if (!TryDeserializeObject(json, out CanvasManifestDto dto, out reason))
            {
                return false;
            }

            if (dto.canvasWidthPx != CanvasWidthPx)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "invalid canvasWidthPx: expected {0}, got {1}",
                    CanvasWidthPx,
                    dto.canvasWidthPx);
                return false;
            }

            if (dto.canvasHeightPx != CanvasHeightPx)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "invalid canvasHeightPx: expected {0}, got {1}",
                    CanvasHeightPx,
                    dto.canvasHeightPx);
                return false;
            }

            CompositionSeamDto[] rawSeams = dto.compositionSeams;
            if (rawSeams == null || rawSeams.Length == 0)
            {
                manifest = new CanvasManifestData(dto.canvasWidthPx, dto.canvasHeightPx, Array.Empty<CompositionSeamEntry>());
                reason = string.Empty;
                return true;
            }

            if (rawSeams.Length > MaxCompositionSeams)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "compositionSeams count {0} exceeds maximum {1}",
                    rawSeams.Length,
                    MaxCompositionSeams);
                return false;
            }

            var seams = new CompositionSeamEntry[rawSeams.Length];
            for (int i = 0; i < rawSeams.Length; i++)
            {
                if (!TryParseSeamEntry(rawSeams[i], i, out seams[i], out reason))
                {
                    return false;
                }
            }

            manifest = new CanvasManifestData(dto.canvasWidthPx, dto.canvasHeightPx, seams);
            reason = string.Empty;
            return true;
        }

        private static bool TryParseSeamEntry(
            CompositionSeamDto seam,
            int index,
            out CompositionSeamEntry entry,
            out string reason)
        {
            entry = null;
            if (seam == null)
            {
                reason = string.Format(CultureInfo.InvariantCulture, "compositionSeams[{0}] is null", index);
                return false;
            }

            bool isVertical;
            if (seam.axis == "v")
            {
                isVertical = true;
            }
            else if (seam.axis == "h")
            {
                isVertical = false;
            }
            else
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "invalid axis in compositionSeams[{0}]: must be 'v' or 'h'",
                    index);
                return false;
            }

            int extentAlongSeam = isVertical ? CanvasHeightPx : CanvasWidthPx;
            int perpExtent = isVertical ? CanvasWidthPx : CanvasHeightPx;
            int boundary0 = isVertical ? VerticalBoundary0 : HorizontalBoundary0;
            int boundary1 = isVertical ? VerticalBoundary1 : HorizontalBoundary1;

            if (seam.startPx < 0 || seam.endPx > extentAlongSeam || seam.startPx >= seam.endPx)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "invalid startPx or endPx in compositionSeams[{0}]: [{1}, {2}) outside [0, {3}]",
                    index,
                    seam.startPx,
                    seam.endPx,
                    extentAlongSeam);
                return false;
            }

            long spanLength = (long)seam.endPx - seam.startPx;
            if (spanLength < MinSeamLengthPx)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "compositionSeams[{0}] span endPx - startPx ({1}) is below minimum {2}",
                    index,
                    spanLength,
                    MinSeamLengthPx);
                return false;
            }

            if (seam.positionPx < MinSeamMarginPx || seam.positionPx > perpExtent - MinSeamMarginPx)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "invalid positionPx ({1}) in compositionSeams[{0}]: must be at least {2} px from canvas edges",
                    index,
                    seam.positionPx,
                    MinSeamMarginPx);
                return false;
            }

            if (Math.Abs((long)seam.positionPx - boundary0) < MinSeamMarginPx
                || Math.Abs((long)seam.positionPx - boundary1) < MinSeamMarginPx)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "invalid positionPx ({1}) in compositionSeams[{0}]: must be at least {2} px from region boundaries",
                    index,
                    seam.positionPx,
                    MinSeamMarginPx);
                return false;
            }

            entry = new CompositionSeamEntry(seam.axis, seam.positionPx, seam.startPx, seam.endPx);
            reason = string.Empty;
            return true;
        }

        /// <summary>
        /// Parses and validates <c>occluders_region_00N.manifest.json</c> against every rule in v0.4.0-technical §4.5.
        /// </summary>
        public static bool TryParseOccluders(
            string json,
            int expectedRegionIndex,
            out OccluderManifestData manifest,
            out string reason)
        {
            manifest = null;

            if (expectedRegionIndex < 0 || expectedRegionIndex >= RegionCount)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "invalid regionIndex expectation: {0}",
                    expectedRegionIndex);
                return false;
            }

            if (!TryDeserializeObject(json, out OccluderManifestDto dto, out reason))
            {
                return false;
            }

            if (!HasTopLevelJsonProperty(json, "regionIndex"))
            {
                reason = "missing regionIndex";
                return false;
            }

            if (dto.regionIndex != expectedRegionIndex)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "invalid regionIndex: expected {0}, got {1}",
                    expectedRegionIndex,
                    dto.regionIndex);
                return false;
            }

            if (!IsAllowedAtlasSize(dto.atlasWidthPx, dto.atlasHeightPx))
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "invalid atlasWidthPx or atlasHeightPx: {0}x{1}",
                    dto.atlasWidthPx,
                    dto.atlasHeightPx);
                return false;
            }

            if (dto.occluders == null || dto.occluders.Length < 1 || dto.occluders.Length > MaxOccludersPerRegion)
            {
                int count = dto.occluders == null ? 0 : dto.occluders.Length;
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "invalid occluders count: {0} (allowed 1..{1})",
                    count,
                    MaxOccludersPerRegion);
                return false;
            }

            var seenIds = new HashSet<string>(StringComparer.Ordinal);
            var entries = new ManifestOccluderEntry[dto.occluders.Length];

            for (int i = 0; i < dto.occluders.Length; i++)
            {
                if (!TryParseOccluderEntry(
                    dto.occluders[i],
                    i,
                    dto.atlasWidthPx,
                    dto.atlasHeightPx,
                    seenIds,
                    out entries[i],
                    out reason))
                {
                    return false;
                }
            }

            manifest = new OccluderManifestData(dto.regionIndex, dto.atlasWidthPx, dto.atlasHeightPx, entries);
            reason = string.Empty;
            return true;
        }

        private static bool TryParseOccluderEntry(
            OccluderEntryDto raw,
            int index,
            int atlasWidthPx,
            int atlasHeightPx,
            HashSet<string> seenIds,
            out ManifestOccluderEntry entry,
            out string reason)
        {
            entry = null;
            if (raw == null)
            {
                reason = string.Format(CultureInfo.InvariantCulture, "occluders[{0}] is null", index);
                return false;
            }

            if (!IsValidIdentifier(raw.id))
            {
                reason = string.Format(CultureInfo.InvariantCulture, "invalid id at occluders[{0}]", index);
                return false;
            }

            if (!seenIds.Add(raw.id))
            {
                reason = "duplicate id: " + raw.id;
                return false;
            }

            bool isFade;
            if (raw.mode == "Fade")
            {
                isFade = true;
            }
            else if (raw.mode == "Solid")
            {
                isFade = false;
            }
            else
            {
                reason = "invalid mode for " + raw.id;
                return false;
            }

            if (raw.anchorMasterPx == null || raw.anchorMasterPx.Length != 2)
            {
                reason = "invalid anchorMasterPx length for " + raw.id;
                return false;
            }

            double anchorX = raw.anchorMasterPx[0];
            double anchorY = raw.anchorMasterPx[1];
            if (!IsPointInCanvas(anchorX, anchorY))
            {
                reason = "invalid anchorMasterPx outside canvas for " + raw.id;
                return false;
            }

            if (!TryValidateCutoutRect(raw.@base, atlasWidthPx, atlasHeightPx, "base", raw.id, out ManifestCutoutRect baseRect, out reason))
            {
                return false;
            }

            bool hasCanopy = false;
            ManifestCutoutRect canopyRect = null;
            bool hasFadeRect = false;
            double fadeX0 = 0.0;
            double fadeY0 = 0.0;
            double fadeX1 = 0.0;
            double fadeY1 = 0.0;

            if (isFade)
            {
                if (!TryValidateFadeFields(
                    raw,
                    atlasWidthPx,
                    atlasHeightPx,
                    out canopyRect,
                    out fadeX0,
                    out fadeY0,
                    out fadeX1,
                    out fadeY1,
                    out reason))
                {
                    return false;
                }

                hasCanopy = true;
                hasFadeRect = true;
            }
            else
            {
                if (!IsZeroOrNullCutoutRect(raw.canopy))
                {
                    reason = "canopy must be absent or zero for Solid occluder " + raw.id;
                    return false;
                }

                if (raw.fadeRectMasterPx != null && raw.fadeRectMasterPx.Length != 0)
                {
                    reason = "fadeRectMasterPx must be empty for Solid occluder " + raw.id;
                    return false;
                }
            }

            bool hasFootprint = false;
            double fpAx = 0.0;
            double fpAy = 0.0;
            double fpBx = 0.0;
            double fpBy = 0.0;
            double fpRadius = 0.0;

            if (raw.footprintMasterPx != null && raw.footprintMasterPx.Length > 0)
            {
                if (!TryValidateCapsule(
                    raw.footprintMasterPx,
                    "footprintMasterPx",
                    raw.id,
                    out fpAx,
                    out fpAy,
                    out fpBx,
                    out fpBy,
                    out fpRadius,
                    out reason))
                {
                    return false;
                }

                hasFootprint = true;
            }

            entry = new ManifestOccluderEntry(
                raw.id,
                raw.mode,
                anchorX,
                anchorY,
                baseRect,
                hasCanopy,
                canopyRect,
                hasFadeRect,
                fadeX0,
                fadeY0,
                fadeX1,
                fadeY1,
                hasFootprint,
                fpAx,
                fpAy,
                fpBx,
                fpBy,
                fpRadius);
            reason = string.Empty;
            return true;
        }

        private static bool TryValidateFadeFields(
            OccluderEntryDto raw,
            int atlasWidthPx,
            int atlasHeightPx,
            out ManifestCutoutRect canopyRect,
            out double fadeX0,
            out double fadeY0,
            out double fadeX1,
            out double fadeY1,
            out string reason)
        {
            fadeX0 = 0.0;
            fadeY0 = 0.0;
            fadeX1 = 0.0;
            fadeY1 = 0.0;

            if (!TryValidateCutoutRect(raw.canopy, atlasWidthPx, atlasHeightPx, "canopy", raw.id, out canopyRect, out reason))
            {
                return false;
            }

            if (raw.fadeRectMasterPx == null || raw.fadeRectMasterPx.Length != 4)
            {
                reason = "invalid fadeRectMasterPx length for " + raw.id;
                return false;
            }

            fadeX0 = raw.fadeRectMasterPx[0];
            fadeY0 = raw.fadeRectMasterPx[1];
            fadeX1 = raw.fadeRectMasterPx[2];
            fadeY1 = raw.fadeRectMasterPx[3];

            if (!IsPointInCanvas(fadeX0, fadeY0)
                || !IsPointInCanvas(fadeX1, fadeY1)
                || !(fadeX0 < fadeX1)
                || !(fadeY0 < fadeY1))
            {
                reason = "invalid fadeRectMasterPx bounds for " + raw.id;
                return false;
            }

            reason = string.Empty;
            return true;
        }

        /// <summary>
        /// Parses and validates <c>ground-collision.manifest.json</c> against every rule in v0.4.0-technical §4.5.
        /// </summary>
        public static bool TryParseGroundCollision(string json, out GroundCollisionManifestData manifest, out string reason)
        {
            manifest = null;
            if (!TryDeserializeObject(json, out GroundCollisionManifestDto dto, out reason))
            {
                return false;
            }

            if (dto.regions == null || dto.regions.Length == 0)
            {
                reason = "missing regions (regionIndex 0..8 required)";
                return false;
            }

            var seenRegions = new bool[RegionCount];
            var seenLabels = new HashSet<string>(StringComparer.Ordinal);
            var regions = new GroundCollisionRegionData[dto.regions.Length];

            for (int r = 0; r < dto.regions.Length; r++)
            {
                if (!TryParseGroundRegion(dto.regions[r], r, seenRegions, seenLabels, out regions[r], out reason))
                {
                    return false;
                }
            }

            for (int i = 0; i < RegionCount; i++)
            {
                if (!seenRegions[i])
                {
                    reason = string.Format(CultureInfo.InvariantCulture, "missing regionIndex {0}", i);
                    return false;
                }
            }

            manifest = new GroundCollisionManifestData(regions);
            reason = string.Empty;
            return true;
        }

        private static bool TryParseGroundRegion(
            GroundCollisionRegionDto rawRegion,
            int listIndex,
            bool[] seenRegions,
            HashSet<string> seenLabels,
            out GroundCollisionRegionData region,
            out string reason)
        {
            region = null;
            if (rawRegion == null)
            {
                reason = string.Format(CultureInfo.InvariantCulture, "regions[{0}] is null", listIndex);
                return false;
            }

            int regionIndex = rawRegion.regionIndex;
            if (regionIndex < 0 || regionIndex >= RegionCount)
            {
                reason = string.Format(CultureInfo.InvariantCulture, "invalid regionIndex: {0}", regionIndex);
                return false;
            }

            if (seenRegions[regionIndex])
            {
                reason = string.Format(CultureInfo.InvariantCulture, "duplicate regionIndex: {0}", regionIndex);
                return false;
            }

            seenRegions[regionIndex] = true;

            if (!TryParseBarriers(rawRegion.barriers, regionIndex, seenLabels, out ManifestBarrierEntry[] barriers, out reason))
            {
                return false;
            }

            if (!TryParseFootprints(rawRegion.footprints, regionIndex, out ManifestFootprintEntry[] footprints, out reason))
            {
                return false;
            }

            region = new GroundCollisionRegionData(regionIndex, barriers, footprints);
            reason = string.Empty;
            return true;
        }

        private static bool TryParseBarriers(
            BarrierEntryDto[] rawBarriers,
            int regionIndex,
            HashSet<string> seenLabels,
            out ManifestBarrierEntry[] barriers,
            out string reason)
        {
            barriers = null;
            if (rawBarriers == null || rawBarriers.Length == 0)
            {
                barriers = Array.Empty<ManifestBarrierEntry>();
                reason = string.Empty;
                return true;
            }

            if (rawBarriers.Length > MaxBarriersPerRegion)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "barriers count {0} exceeds maximum {1} in regionIndex {2}",
                    rawBarriers.Length,
                    MaxBarriersPerRegion,
                    regionIndex);
                return false;
            }

            var parsed = new ManifestBarrierEntry[rawBarriers.Length];
            for (int b = 0; b < rawBarriers.Length; b++)
            {
                BarrierEntryDto rawBarrier = rawBarriers[b];
                if (rawBarrier == null)
                {
                    reason = string.Format(
                        CultureInfo.InvariantCulture,
                        "barriers[{0}] is null in regionIndex {1}",
                        b,
                        regionIndex);
                    return false;
                }

                if (!IsValidIdentifier(rawBarrier.label))
                {
                    reason = string.Format(
                        CultureInfo.InvariantCulture,
                        "invalid label at barriers[{0}] in regionIndex {1}",
                        b,
                        regionIndex);
                    return false;
                }

                if (!seenLabels.Add(rawBarrier.label))
                {
                    reason = "duplicate label: " + rawBarrier.label;
                    return false;
                }

                if (!IsValidBarrierKind(rawBarrier.kind))
                {
                    reason = "invalid kind for " + rawBarrier.label;
                    return false;
                }

                double[] xy = rawBarrier.xyMasterPx;
                if (xy == null
                    || xy.Length < MinBarrierCoordCount
                    || xy.Length > MaxBarrierCoordCount
                    || (xy.Length & 1) != 0)
                {
                    reason = "invalid xyMasterPx length for " + rawBarrier.label;
                    return false;
                }

                var xyCopy = new double[xy.Length];
                for (int k = 0; k < xy.Length; k += 2)
                {
                    double x = xy[k];
                    double y = xy[k + 1];
                    if (!IsPointInCanvas(x, y))
                    {
                        reason = "invalid xyMasterPx point outside canvas for " + rawBarrier.label;
                        return false;
                    }

                    xyCopy[k] = x;
                    xyCopy[k + 1] = y;
                }

                parsed[b] = new ManifestBarrierEntry(rawBarrier.label, rawBarrier.kind, xyCopy);
            }

            barriers = parsed;
            reason = string.Empty;
            return true;
        }

        private static bool TryParseFootprints(
            FootprintEntryDto[] rawFootprints,
            int regionIndex,
            out ManifestFootprintEntry[] footprints,
            out string reason)
        {
            footprints = null;
            if (rawFootprints == null || rawFootprints.Length == 0)
            {
                footprints = Array.Empty<ManifestFootprintEntry>();
                reason = string.Empty;
                return true;
            }

            if (rawFootprints.Length > MaxFootprintsPerRegion)
            {
                reason = string.Format(
                    CultureInfo.InvariantCulture,
                    "footprints count {0} exceeds maximum {1} in regionIndex {2}",
                    rawFootprints.Length,
                    MaxFootprintsPerRegion,
                    regionIndex);
                return false;
            }

            var parsed = new ManifestFootprintEntry[rawFootprints.Length];
            for (int f = 0; f < rawFootprints.Length; f++)
            {
                FootprintEntryDto rawFootprint = rawFootprints[f];
                if (rawFootprint == null)
                {
                    reason = string.Format(
                        CultureInfo.InvariantCulture,
                        "footprints[{0}] is null in regionIndex {1}",
                        f,
                        regionIndex);
                    return false;
                }

                string context = string.Format(
                    CultureInfo.InvariantCulture,
                    "regionIndex {0} footprints[{1}]",
                    regionIndex,
                    f);

                if (!TryValidateCapsule(
                    rawFootprint.capsuleMasterPx,
                    "capsuleMasterPx",
                    context,
                    out double ax,
                    out double ay,
                    out double bx,
                    out double by,
                    out double radiusPx,
                    out reason))
                {
                    return false;
                }

                parsed[f] = new ManifestFootprintEntry(ax, ay, bx, by, radiusPx);
            }

            footprints = parsed;
            reason = string.Empty;
            return true;
        }

        private static bool TryDeserializeObject<T>(string json, out T dto, out string reason)
            where T : class
        {
            dto = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                reason = "malformed JSON: empty input";
                return false;
            }

            int startIndex = 0;
            while (startIndex < json.Length && char.IsWhiteSpace(json[startIndex]))
            {
                startIndex++;
            }

            if (startIndex >= json.Length || json[startIndex] != '{')
            {
                reason = "malformed JSON: expected object";
                return false;
            }

            try
            {
                dto = JsonUtility.FromJson<T>(json);
            }
            catch (ArgumentException)
            {
                reason = "malformed JSON";
                return false;
            }

            if (dto == null)
            {
                reason = "malformed JSON";
                return false;
            }

            reason = string.Empty;
            return true;
        }

        private static bool TryValidateCutoutRect(
            CutoutRectDto rect,
            int atlasWidthPx,
            int atlasHeightPx,
            string fieldName,
            string occluderId,
            out ManifestCutoutRect validated,
            out string reason)
        {
            validated = null;
            if (rect == null)
            {
                reason = "missing " + fieldName + " for " + occluderId;
                return false;
            }

            if (rect.widthPx < MinCutoutSizePx || rect.heightPx < MinCutoutSizePx)
            {
                reason = fieldName + " widthPx or heightPx below minimum 16 for " + occluderId;
                return false;
            }

            long atlasRight = (long)rect.atlasX + rect.widthPx;
            long atlasBottom = (long)rect.atlasY + rect.heightPx;
            if (rect.atlasX < 0 || rect.atlasY < 0 || atlasRight > atlasWidthPx || atlasBottom > atlasHeightPx)
            {
                reason = fieldName + " atlas rect outside atlas bounds for " + occluderId;
                return false;
            }

            long masterRight = (long)rect.masterX0 + rect.widthPx;
            long masterBottom = (long)rect.masterY0 + rect.heightPx;
            if (rect.masterX0 < 0 || rect.masterY0 < 0 || masterRight > CanvasWidthPx || masterBottom > CanvasHeightPx)
            {
                reason = fieldName + " master rect outside canvas bounds for " + occluderId;
                return false;
            }

            validated = new ManifestCutoutRect(
                rect.atlasX,
                rect.atlasY,
                rect.widthPx,
                rect.heightPx,
                rect.masterX0,
                rect.masterY0);
            reason = string.Empty;
            return true;
        }

        private static bool IsZeroOrNullCutoutRect(CutoutRectDto rect)
        {
            if (rect == null)
            {
                return true;
            }

            return rect.atlasX == 0
                && rect.atlasY == 0
                && rect.widthPx == 0
                && rect.heightPx == 0
                && rect.masterX0 == 0
                && rect.masterY0 == 0;
        }

        private static bool TryValidateCapsule(
            double[] values,
            string fieldName,
            string context,
            out double ax,
            out double ay,
            out double bx,
            out double by,
            out double radiusPx,
            out string reason)
        {
            ax = 0.0;
            ay = 0.0;
            bx = 0.0;
            by = 0.0;
            radiusPx = 0.0;

            if (values == null || values.Length != 5)
            {
                reason = "invalid " + fieldName + " length for " + context;
                return false;
            }

            ax = values[0];
            ay = values[1];
            bx = values[2];
            by = values[3];
            radiusPx = values[4];

            if (!IsPointInCanvas(ax, ay) || !IsPointInCanvas(bx, by))
            {
                reason = "invalid " + fieldName + " point outside canvas for " + context;
                return false;
            }

            if (!IsFinite(radiusPx) || radiusPx <= 0.0)
            {
                reason = "invalid " + fieldName + " radiusPx for " + context;
                return false;
            }

            reason = string.Empty;
            return true;
        }

        private static bool IsAllowedAtlasSize(int width, int height)
        {
            return (width == 2048 && height == 2048)
                || (width == 4096 && height == 2048)
                || (width == 4096 && height == 4096)
                || (width == 8192 && height == 4096);
        }

        private static bool IsValidIdentifier(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length > MaxIdentifierLength)
            {
                return false;
            }

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                bool ok = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_';
                if (!ok)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsValidBarrierKind(string kind)
        {
            return kind == "DeepWater"
                || kind == "SteepBluff"
                || kind == "SpringPool"
                || kind == "SolidCluster";
        }

        private static bool IsPointInCanvas(double x, double y)
        {
            return IsFinite(x)
                && IsFinite(y)
                && x >= 0.0
                && x <= CanvasWidthPx
                && y >= 0.0
                && y <= CanvasHeightPx;
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private static bool ContainsParentTraversal(string relativePath)
        {
            string[] segments = relativePath.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < segments.Length; i++)
            {
                if (segments[i] == "..")
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasTopLevelJsonProperty(string json, string propertyName)
        {
            int depth = 0;
            bool inString = false;
            bool escaped = false;
            int i = 0;

            while (i < json.Length)
            {
                char c = json[i];
                if (inString)
                {
                    if (escaped)
                    {
                        escaped = false;
                    }
                    else if (c == '\\')
                    {
                        escaped = true;
                    }
                    else if (c == '"')
                    {
                        inString = false;
                    }

                    i++;
                    continue;
                }

                if (c == '{' || c == '[')
                {
                    depth++;
                    i++;
                    continue;
                }

                if (c == '}' || c == ']')
                {
                    depth--;
                    i++;
                    continue;
                }

                if (c == '"')
                {
                    if (depth == 1)
                    {
                        int start = i + 1;
                        int end = start;
                        bool keyEscaped = false;
                        while (end < json.Length)
                        {
                            char kc = json[end];
                            if (keyEscaped)
                            {
                                keyEscaped = false;
                            }
                            else if (kc == '\\')
                            {
                                keyEscaped = true;
                            }
                            else if (kc == '"')
                            {
                                break;
                            }

                            end++;
                        }

                        if (end >= json.Length)
                        {
                            return false;
                        }

                        int colonIndex = end + 1;
                        while (colonIndex < json.Length && char.IsWhiteSpace(json[colonIndex]))
                        {
                            colonIndex++;
                        }

                        if (colonIndex < json.Length
                            && json[colonIndex] == ':'
                            && end - start == propertyName.Length
                            && string.CompareOrdinal(json, start, propertyName, 0, propertyName.Length) == 0)
                        {
                            return true;
                        }

                        i = end + 1;
                        continue;
                    }

                    inString = true;
                    i++;
                    continue;
                }

                i++;
            }

            return false;
        }
    }
}
