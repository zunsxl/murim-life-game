using System;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using NUnit.Framework;

namespace Murim.Tests.Editor.Art
{
    /// <summary>
    /// Decoded PNG header metadata and optional top-down RGB/RGBA pixel buffer.
    /// </summary>
    public sealed class PngInfo
    {
        public int Width;
        public int Height;
        public byte BitDepth;
        public byte ColorType;
        public byte CompressionMethod;
        public byte FilterMethod;
        public byte InterlaceMethod;
        public bool HasTransparencyChunk;
        public byte[] Pixels;
    }

    /// <summary>
    /// Shared Editor-test PNG header and pixel decoder with pre-allocation IHDR dimension bounds.
    /// </summary>
    public static class PngReader
    {
        public const int ExpectedBitDepth = 8;
        public const int MaxDimensionPx = 16384;

        private static readonly byte[] PngSignature = { 137, 80, 78, 71, 13, 10, 26, 10 };

        /// <summary>
        /// Reads PNG metadata and optionally decodes RGB/RGBA pixels from <paramref name="path"/>.
        /// Rejects any image whose IHDR width or height is &lt;= 0 or &gt; 16384 before allocating pixel memory.
        /// </summary>
        public static PngInfo ReadPng(string path, bool decodePixels)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentException("PNG path must not be null or empty.", nameof(path));
            }

            string displayName = Path.GetFileName(path);
            using FileStream fs = File.OpenRead(path);
            return ReadPng(fs, displayName, decodePixels);
        }

        /// <summary>
        /// Reads PNG metadata and optionally decodes RGB/RGBA pixels from <paramref name="stream"/>.
        /// Rejects any image whose IHDR width or height is &lt;= 0 or &gt; 16384 before allocating pixel memory.
        /// </summary>
        public static PngInfo ReadPng(Stream stream, string fileName, bool decodePixels)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            string displayName = string.IsNullOrEmpty(fileName) ? "<png>" : Path.GetFileName(fileName);
            using var reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);

            byte[] sig = reader.ReadBytes(8);
            Assert.That(sig, Is.EqualTo(PngSignature), $"Invalid PNG signature: {displayName}");

            var info = new PngInfo();
            MemoryStream idatStream = decodePixels ? new MemoryStream() : null;
            bool seenIhdr = false;

            try
            {
                while (stream.Position < stream.Length)
                {
                    int chunkLen = ReadInt32BigEndian(reader);
                    if (chunkLen < 0)
                    {
                        throw new InvalidDataException($"Negative PNG chunk length in {displayName}.");
                    }

                    byte[] chunkTypeBytes = reader.ReadBytes(4);
                    if (chunkTypeBytes.Length != 4)
                    {
                        throw new EndOfStreamException($"Unexpected end of PNG chunk header in {displayName}.");
                    }

                    string chunkType = Encoding.ASCII.GetString(chunkTypeBytes);

                    if (chunkType == "IHDR")
                    {
                        Assert.That(chunkLen, Is.EqualTo(13), $"Invalid IHDR length in {displayName}");
                        info.Width = ReadInt32BigEndian(reader);
                        info.Height = ReadInt32BigEndian(reader);
                        info.BitDepth = reader.ReadByte();
                        info.ColorType = reader.ReadByte();
                        info.CompressionMethod = reader.ReadByte();
                        info.FilterMethod = reader.ReadByte();
                        info.InterlaceMethod = reader.ReadByte();

                        if (info.Width <= 0 || info.Width > MaxDimensionPx)
                        {
                            throw new InvalidDataException(
                                string.Format(
                                    CultureInfo.InvariantCulture,
                                    "PNG width {0} out of allowed range 1..{1} in {2}.",
                                    info.Width,
                                    MaxDimensionPx,
                                    displayName));
                        }

                        if (info.Height <= 0 || info.Height > MaxDimensionPx)
                        {
                            throw new InvalidDataException(
                                string.Format(
                                    CultureInfo.InvariantCulture,
                                    "PNG height {0} out of allowed range 1..{1} in {2}.",
                                    info.Height,
                                    MaxDimensionPx,
                                    displayName));
                        }

                        seenIhdr = true;
                        reader.ReadUInt32(); // CRC
                    }
                    else if (chunkType == "tRNS")
                    {
                        info.HasTransparencyChunk = true;
                        stream.Seek(chunkLen + 4L, SeekOrigin.Current);
                    }
                    else if (chunkType == "IDAT" && decodePixels)
                    {
                        if (!seenIhdr)
                        {
                            throw new InvalidDataException($"IDAT encountered before IHDR in {displayName}.");
                        }

                        long remaining = stream.Length - stream.Position;
                        if (chunkLen > remaining - 4L)
                        {
                            throw new EndOfStreamException($"Unexpected end of PNG IDAT chunk in {displayName}.");
                        }

                        byte[] data = reader.ReadBytes(chunkLen);
                        if (data.Length != chunkLen)
                        {
                            throw new EndOfStreamException($"Unexpected end of PNG IDAT chunk in {displayName}.");
                        }

                        idatStream.Write(data, 0, data.Length);
                        reader.ReadUInt32(); // CRC
                    }
                    else if (chunkType == "IEND")
                    {
                        stream.Seek(chunkLen + 4L, SeekOrigin.Current);
                        break;
                    }
                    else
                    {
                        stream.Seek(chunkLen + 4L, SeekOrigin.Current);
                    }
                }

                Assert.That(seenIhdr, Is.True, $"Missing IHDR in {displayName}");
                Assert.That(info.BitDepth, Is.EqualTo(ExpectedBitDepth), $"Unexpected PNG bit depth {info.BitDepth} in {displayName}");
                Assert.That(info.InterlaceMethod, Is.EqualTo(0), $"Unexpected interlaced PNG (method {info.InterlaceMethod}) in {displayName}");
                Assert.That(info.ColorType == 2 || info.ColorType == 6, Is.True, $"Unexpected PNG color type {info.ColorType} in {displayName}");

                if (decodePixels)
                {
                    int bpp = info.ColorType == 6 ? 4 : 3;
                    idatStream.Position = 0;
                    int cmf = idatStream.ReadByte();
                    int flg = idatStream.ReadByte();
                    Assert.That(cmf & 0x0F, Is.EqualTo(8), $"Invalid zlib CM in {displayName}");
                    Assert.That(((cmf << 8) | flg) % 31, Is.EqualTo(0), $"Invalid zlib header check in {displayName}");

                    int stride = checked(info.Width * bpp);
                    var pixels = new byte[checked(info.Height * stride)];
                    var rawRow = new byte[stride];
                    var prevRow = new byte[stride];
                    var currRow = new byte[stride];

                    using var deflate = new DeflateStream(idatStream, CompressionMode.Decompress, leaveOpen: true);
                    for (int y = 0; y < info.Height; y++)
                    {
                        int filter = deflate.ReadByte();
                        Assert.That(filter, Is.InRange(0, 4), $"Unsupported PNG filter {filter} in {displayName}");
                        ReadExact(deflate, rawRow, 0, stride);

                        UnfilterRow(filter, rawRow, prevRow, currRow, bpp, stride);
                        Buffer.BlockCopy(currRow, 0, pixels, y * stride, stride);

                        byte[] swap = prevRow;
                        prevRow = currRow;
                        currRow = swap;
                    }

                    info.Pixels = pixels;
                }

                return info;
            }
            finally
            {
                idatStream?.Dispose();
            }
        }

        private static void UnfilterRow(
            int filter,
            byte[] raw,
            byte[] prev,
            byte[] curr,
            int bpp,
            int stride)
        {
            switch (filter)
            {
                case 0:
                    Buffer.BlockCopy(raw, 0, curr, 0, stride);
                    break;
                case 1:
                    for (int i = 0; i < stride; i++)
                    {
                        byte left = i >= bpp ? curr[i - bpp] : (byte)0;
                        curr[i] = (byte)(raw[i] + left);
                    }

                    break;
                case 2:
                    for (int i = 0; i < stride; i++)
                    {
                        curr[i] = (byte)(raw[i] + prev[i]);
                    }

                    break;
                case 3:
                    for (int i = 0; i < stride; i++)
                    {
                        int left = i >= bpp ? curr[i - bpp] : 0;
                        int up = prev[i];
                        curr[i] = (byte)(raw[i] + ((left + up) >> 1));
                    }

                    break;
                case 4:
                    for (int i = 0; i < stride; i++)
                    {
                        byte left = i >= bpp ? curr[i - bpp] : (byte)0;
                        byte up = prev[i];
                        byte upLeft = i >= bpp ? prev[i - bpp] : (byte)0;
                        curr[i] = (byte)(raw[i] + PaethPredictor(left, up, upLeft));
                    }

                    break;
            }
        }

        private static byte PaethPredictor(byte a, byte b, byte c)
        {
            int p = a + b - c;
            int pa = Math.Abs(p - a);
            int pb = Math.Abs(p - b);
            int pc = Math.Abs(p - c);
            if (pa <= pb && pa <= pc)
            {
                return a;
            }

            return pb <= pc ? b : c;
        }

        private static void ReadExact(Stream stream, byte[] buffer, int offset, int count)
        {
            int totalRead = 0;
            while (totalRead < count)
            {
                int read = stream.Read(buffer, offset + totalRead, count - totalRead);
                if (read <= 0)
                {
                    throw new EndOfStreamException("Unexpected end of PNG IDAT stream.");
                }

                totalRead += read;
            }
        }

        private static int ReadInt32BigEndian(BinaryReader reader)
        {
            byte[] bytes = reader.ReadBytes(4);
            if (bytes.Length != 4)
            {
                throw new EndOfStreamException("Unexpected end of PNG stream.");
            }

            return (bytes[0] << 24) | (bytes[1] << 16) | (bytes[2] << 8) | bytes[3];
        }
    }
}
