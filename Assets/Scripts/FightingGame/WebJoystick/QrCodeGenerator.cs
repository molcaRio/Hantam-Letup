using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace FightingGame.WebJoystick
{
    /// <summary>
    /// Pure C# ISO/IEC 18004 QR Code encoder (Byte mode, Error Correction Level M, Versions 1-6).
    /// Zero external dependencies; renders razor-sharp Texture2D QR codes directly inside Unity.
    /// </summary>
    public static class QrCodeGenerator
    {
        private struct VersionSpec
        {
            public int Version;
            public int DataCodewordsPerBlock;
            public int EcCodewordsPerBlock;
            public int NumBlocks;
            public int[] AlignmentCenters;

            public int Size => 17 + Version * 4;
            public int TotalDataCodewords => DataCodewordsPerBlock * NumBlocks;
        }

        // ISO/IEC 18004 Table 9 - Error Correction Level M (15% recovery), Versions 1-6 (up to 106 UTF-8 bytes)
        private static readonly VersionSpec[] SpecsM =
        {
            new VersionSpec { Version = 1, DataCodewordsPerBlock = 16, EcCodewordsPerBlock = 10, NumBlocks = 1, AlignmentCenters = Array.Empty<int>() },
            new VersionSpec { Version = 2, DataCodewordsPerBlock = 28, EcCodewordsPerBlock = 16, NumBlocks = 1, AlignmentCenters = new[] { 6, 18 } },
            new VersionSpec { Version = 3, DataCodewordsPerBlock = 44, EcCodewordsPerBlock = 26, NumBlocks = 1, AlignmentCenters = new[] { 6, 22 } },
            new VersionSpec { Version = 4, DataCodewordsPerBlock = 32, EcCodewordsPerBlock = 18, NumBlocks = 2, AlignmentCenters = new[] { 6, 26 } },
            new VersionSpec { Version = 5, DataCodewordsPerBlock = 43, EcCodewordsPerBlock = 24, NumBlocks = 2, AlignmentCenters = new[] { 6, 30 } },
            new VersionSpec { Version = 6, DataCodewordsPerBlock = 27, EcCodewordsPerBlock = 16, NumBlocks = 4, AlignmentCenters = new[] { 6, 34 } },
        };

        /// <summary>
        /// Encodes UTF-8 text into a boolean QR matrix where matrix[row, col] == true means dark module.
        /// Row 0 is top, Col 0 is left.
        /// </summary>
        public static bool[,] Encode(string text)
        {
            if (text == null) text = string.Empty;
            byte[] payload = Encoding.UTF8.GetBytes(text);

            // Find smallest version that fits Byte Mode (4-bit mode + 8-bit length + 8*N data bits)
            int requiredBits = 4 + 8 + payload.Length * 8;
            int specIndex = -1;
            for (int i = 0; i < SpecsM.Length; i++)
            {
                if (requiredBits <= SpecsM[i].TotalDataCodewords * 8)
                {
                    specIndex = i;
                    break;
                }
            }

            if (specIndex < 0)
            {
                throw new ArgumentException($"QR content too long ({payload.Length} bytes, max 106 bytes).");
            }

            VersionSpec spec = SpecsM[specIndex];
            byte[] dataCodewords = BuildDataCodewords(payload, spec.TotalDataCodewords);
            byte[] allCodewords = AddReedSolomonAndInterleave(dataCodewords, spec);

            int size = spec.Size;
            bool[,] modules = new bool[size, size];
            bool[,] isFunction = new bool[size, size];

            DrawFunctionPatterns(modules, isFunction, spec);
            DrawDataBits(modules, isFunction, allCodewords);

            // Evaluate all 8 mask patterns and select the lowest penalty score
            int bestMask = 0;
            int bestPenalty = int.MaxValue;
            bool[,] bestMatrix = null;

            for (int mask = 0; mask < 8; mask++)
            {
                bool[,] candidate = (bool[,])modules.Clone();
                ApplyMask(candidate, isFunction, mask);
                DrawFormatBits(candidate, mask);
                int penalty = ComputePenaltyScore(candidate);
                if (penalty < bestPenalty)
                {
                    bestPenalty = penalty;
                    bestMask = mask;
                    bestMatrix = candidate;
                }
            }

            return bestMatrix ?? modules;
        }

        /// <summary>
        /// Generates a crisp point-filtered Unity Texture2D for the given content.
        /// Caller owns the returned Texture2D and should destroy it when no longer needed.
        /// </summary>
        public static Texture2D GenerateTexture(string content, int pixelsPerModule = 8, int quietZone = 4, Color? darkColor = null, Color? lightColor = null)
        {
            bool[,] matrix = Encode(content);
            int size = matrix.GetLength(0);
            int totalModules = size + quietZone * 2;
            int texSize = totalModules * pixelsPerModule;

            Color dark = darkColor ?? Color.black;
            Color light = lightColor ?? Color.white;

            Color32 dark32 = dark;
            Color32 light32 = light;
            Color32[] pixels = new Color32[texSize * texSize];

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = light32;
            }

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    if (!matrix[row, col]) continue;

                    int startX = (quietZone + col) * pixelsPerModule;
                    // Unity Texture2D has y=0 at bottom, QR row=0 is top
                    int topY = texSize - 1 - (quietZone + row) * pixelsPerModule;

                    for (int dy = 0; dy < pixelsPerModule; dy++)
                    {
                        int py = topY - dy;
                        int rowOffset = py * texSize + startX;
                        for (int dx = 0; dx < pixelsPerModule; dx++)
                        {
                            pixels[rowOffset + dx] = dark32;
                        }
                    }
                }
            }

            var tex = new Texture2D(texSize, texSize, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            return tex;
        }

        private static byte[] BuildDataCodewords(byte[] payload, int totalDataCodewords)
        {
            var bits = new List<bool>(totalDataCodewords * 8);

            // Byte mode indicator: 0100
            AppendBits(bits, 0b0100, 4);
            // Character count indicator (8 bits for Versions 1-9)
            AppendBits(bits, payload.Length, 8);

            for (int i = 0; i < payload.Length; i++)
            {
                AppendBits(bits, payload[i], 8);
            }

            int capacityBits = totalDataCodewords * 8;
            // Terminator (up to 4 zero bits)
            int termLen = Math.Min(4, capacityBits - bits.Count);
            AppendBits(bits, 0, termLen);

            // Pad to byte boundary
            while (bits.Count % 8 != 0)
            {
                bits.Add(false);
            }

            byte[] result = new byte[totalDataCodewords];
            int byteCount = bits.Count / 8;
            for (int i = 0; i < byteCount; i++)
            {
                byte b = 0;
                for (int bit = 0; bit < 8; bit++)
                {
                    b = (byte)((b << 1) | (bits[i * 8 + bit] ? 1 : 0));
                }
                result[i] = b;
            }

            // Pad codewords: alternating 0xEC, 0x11
            bool toggle = false;
            for (int i = byteCount; i < totalDataCodewords; i++)
            {
                result[i] = toggle ? (byte)0x11 : (byte)0xEC;
                toggle = !toggle;
            }

            return result;
        }

        private static void AppendBits(List<bool> bits, int value, int length)
        {
            for (int i = length - 1; i >= 0; i--)
            {
                bits.Add(((value >> i) & 1) != 0);
            }
        }

        private static byte[] AddReedSolomonAndInterleave(byte[] data, VersionSpec spec)
        {
            int numBlocks = spec.NumBlocks;
            int dataLen = spec.DataCodewordsPerBlock;
            int ecLen = spec.EcCodewordsPerBlock;

            byte[][] dataBlocks = new byte[numBlocks][];
            byte[][] ecBlocks = new byte[numBlocks][];
            byte[] generator = ComputeRsGenerator(ecLen);

            for (int b = 0; b < numBlocks; b++)
            {
                dataBlocks[b] = new byte[dataLen];
                Array.Copy(data, b * dataLen, dataBlocks[b], 0, dataLen);
                ecBlocks[b] = ComputeRsRemainder(dataBlocks[b], generator, ecLen);
            }

            byte[] interleaved = new byte[numBlocks * (dataLen + ecLen)];
            int idx = 0;

            for (int i = 0; i < dataLen; i++)
            {
                for (int b = 0; b < numBlocks; b++)
                {
                    interleaved[idx++] = dataBlocks[b][i];
                }
            }

            for (int i = 0; i < ecLen; i++)
            {
                for (int b = 0; b < numBlocks; b++)
                {
                    interleaved[idx++] = ecBlocks[b][i];
                }
            }

            return interleaved;
        }

        private static byte[] ComputeRsGenerator(int degree)
        {
            byte[] poly = new byte[degree];
            poly[degree - 1] = 1;
            byte root = 1;

            for (int i = 0; i < degree; i++)
            {
                for (int j = 0; j < degree; j++)
                {
                    poly[j] = GfMul(poly[j], root);
                    if (j + 1 < degree)
                    {
                        poly[j] ^= poly[j + 1];
                    }
                }
                root = GfMul(root, 0x02);
            }
            return poly;
        }

        private static byte[] ComputeRsRemainder(byte[] data, byte[] generator, int ecLen)
        {
            byte[] rem = new byte[ecLen];
            for (int i = 0; i < data.Length; i++)
            {
                byte factor = (byte)(data[i] ^ rem[0]);
                Array.Copy(rem, 1, rem, 0, ecLen - 1);
                rem[ecLen - 1] = 0;
                for (int j = 0; j < ecLen; j++)
                {
                    rem[j] ^= GfMul(generator[j], factor);
                }
            }
            return rem;
        }

        private static byte GfMul(byte x, byte y)
        {
            int z = 0;
            for (int i = 7; i >= 0; i--)
            {
                z = (z << 1) ^ ((z >> 7) * 0x11D);
                z ^= ((y >> i) & 1) * x;
            }
            return (byte)z;
        }

        private static void DrawFunctionPatterns(bool[,] modules, bool[,] isFunction, VersionSpec spec)
        {
            int size = spec.Size;

            // Timing patterns (row 6 and col 6)
            for (int i = 0; i < size; i++)
            {
                SetFunctionModule(modules, isFunction, 6, i, i % 2 == 0);
                SetFunctionModule(modules, isFunction, i, 6, i % 2 == 0);
            }

            // Three Finder Patterns + 1-module white separators
            DrawFinderPattern(modules, isFunction, 3, 3);
            DrawFinderPattern(modules, isFunction, 3, size - 4);
            DrawFinderPattern(modules, isFunction, size - 4, 3);

            // Alignment patterns (Versions 2-6)
            int[] centers = spec.AlignmentCenters;
            for (int i = 0; i < centers.Length; i++)
            {
                for (int j = 0; j < centers.Length; j++)
                {
                    // Skip corners that overlap finder patterns
                    if ((i == 0 && j == 0) ||
                        (i == 0 && j == centers.Length - 1) ||
                        (i == centers.Length - 1 && j == 0))
                    {
                        continue;
                    }
                    DrawAlignmentPattern(modules, isFunction, centers[i], centers[j]);
                }
            }

            // Reserve format info areas (actual bits written after masking)
            for (int i = 0; i <= 8; i++)
            {
                if (i != 6)
                {
                    SetFunctionModule(modules, isFunction, 8, i, false);
                    SetFunctionModule(modules, isFunction, i, 8, false);
                }
            }
            for (int i = size - 8; i < size; i++)
            {
                SetFunctionModule(modules, isFunction, 8, i, false);
                SetFunctionModule(modules, isFunction, i, 8, false);
            }

            // Always-dark module at (4 * version + 9, 8) == (size - 8, 8)
            SetFunctionModule(modules, isFunction, size - 8, 8, true);
        }

        private static void DrawFinderPattern(bool[,] modules, bool[,] isFunction, int centerRow, int centerCol)
        {
            int size = modules.GetLength(0);
            for (int dr = -4; dr <= 4; dr++)
            {
                for (int dc = -4; dc <= 4; dc++)
                {
                    int r = centerRow + dr;
                    int c = centerCol + dc;
                    if (r < 0 || r >= size || c < 0 || c >= size) continue;
                    int dist = Math.Max(Math.Abs(dr), Math.Abs(dc));
                    bool dark = dist != 2 && dist != 4;
                    SetFunctionModule(modules, isFunction, r, c, dark);
                }
            }
        }

        private static void DrawAlignmentPattern(bool[,] modules, bool[,] isFunction, int centerRow, int centerCol)
        {
            for (int dr = -2; dr <= 2; dr++)
            {
                for (int dc = -2; dc <= 2; dc++)
                {
                    int dist = Math.Max(Math.Abs(dr), Math.Abs(dc));
                    SetFunctionModule(modules, isFunction, centerRow + dr, centerCol + dc, dist != 1);
                }
            }
        }

        private static void SetFunctionModule(bool[,] modules, bool[,] isFunction, int r, int c, bool dark)
        {
            modules[r, c] = dark;
            isFunction[r, c] = true;
        }

        private static void DrawDataBits(bool[,] modules, bool[,] isFunction, byte[] data)
        {
            int size = modules.GetLength(0);
            int bitIndex = 0;
            int totalBits = data.Length * 8;
            bool upward = true;

            for (int right = size - 1; right >= 1; right -= 2)
            {
                if (right == 6) right = 5; // Skip vertical timing column

                for (int vert = 0; vert < size; vert++)
                {
                    int row = upward ? (size - 1 - vert) : vert;
                    for (int j = 0; j < 2; j++)
                    {
                        int col = right - j;
                        if (isFunction[row, col]) continue;

                        bool bit = false;
                        if (bitIndex < totalBits)
                        {
                            bit = ((data[bitIndex >> 3] >> (7 - (bitIndex & 7))) & 1) != 0;
                            bitIndex++;
                        }
                        modules[row, col] = bit;
                    }
                }
                upward = !upward;
            }
        }

        private static void ApplyMask(bool[,] modules, bool[,] isFunction, int mask)
        {
            int size = modules.GetLength(0);
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (isFunction[r, c]) continue;

                    bool invert = mask switch
                    {
                        0 => (r + c) % 2 == 0,
                        1 => r % 2 == 0,
                        2 => c % 3 == 0,
                        3 => (r + c) % 3 == 0,
                        4 => ((r / 2) + (c / 3)) % 2 == 0,
                        5 => ((r * c) % 2) + ((r * c) % 3) == 0,
                        6 => (((r * c) % 2) + ((r * c) % 3)) % 2 == 0,
                        7 => (((r + c) % 2) + ((r * c) % 3)) % 2 == 0,
                        _ => false
                    };

                    if (invert)
                    {
                        modules[r, c] = !modules[r, c];
                    }
                }
            }
        }

        private static void DrawFormatBits(bool[,] modules, int mask)
        {
            // EC Level M indicator = 00
            int data = (0b00 << 3) | (mask & 0x7);
            int rem = data;
            for (int i = 0; i < 10; i++)
            {
                rem = (rem << 1) ^ ((rem >> 9) * 0x537);
            }
            int bits = ((data << 10) | rem) ^ 0x5412;

            int size = modules.GetLength(0);

            // First copy (around top-left finder)
            for (int i = 0; i <= 5; i++)
            {
                modules[8, i] = ((bits >> (14 - i)) & 1) != 0;
            }
            modules[8, 7] = ((bits >> 8) & 1) != 0;
            modules[8, 8] = ((bits >> 7) & 1) != 0;
            modules[7, 8] = ((bits >> 6) & 1) != 0;
            for (int i = 9; i < 15; i++)
            {
                modules[14 - i, 8] = ((bits >> (14 - i)) & 1) != 0;
            }

            // Second copy (bottom-left and top-right)
            for (int i = 0; i < 7; i++)
            {
                modules[size - 1 - i, 8] = ((bits >> (14 - i)) & 1) != 0;
            }
            modules[size - 8, 8] = true; // Dark module
            for (int i = 7; i < 15; i++)
            {
                modules[8, size - 15 + i] = ((bits >> (14 - i)) & 1) != 0;
            }
        }

        private static int ComputePenaltyScore(bool[,] m)
        {
            int size = m.GetLength(0);
            int score = 0;

            // Rule 1: Runs of 5+ same-color modules in rows and columns
            for (int r = 0; r < size; r++)
            {
                int runLen = 1;
                for (int c = 1; c < size; c++)
                {
                    if (m[r, c] == m[r, c - 1])
                    {
                        runLen++;
                        if (runLen == 5) score += 3;
                        else if (runLen > 5) score += 1;
                    }
                    else
                    {
                        runLen = 1;
                    }
                }
            }
            for (int c = 0; c < size; c++)
            {
                int runLen = 1;
                for (int r = 1; r < size; r++)
                {
                    if (m[r, c] == m[r - 1, c])
                    {
                        runLen++;
                        if (runLen == 5) score += 3;
                        else if (runLen > 5) score += 1;
                    }
                    else
                    {
                        runLen = 1;
                    }
                }
            }

            // Rule 2: 2x2 blocks of same color
            for (int r = 0; r < size - 1; r++)
            {
                for (int c = 0; c < size - 1; c++)
                {
                    bool color = m[r, c];
                    if (color == m[r, c + 1] && color == m[r + 1, c] && color == m[r + 1, c + 1])
                    {
                        score += 3;
                    }
                }
            }

            // Rule 3: Finder-like 1:1:3:1:1 patterns with 4 light modules on either side
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c <= size - 11; c++)
                {
                    if (MatchesFinderLikeRow(m, r, c)) score += 40;
                    if (MatchesFinderLikeCol(m, c, r)) score += 40;
                }
            }

            // Rule 4: Dark/light ratio balance
            int darkCount = 0;
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (m[r, c]) darkCount++;
                }
            }
            int total = size * size;
            int k = Math.Abs(darkCount * 20 - total * 10) / total;
            score += k * 10;

            return score;
        }

        private static bool MatchesFinderLikeRow(bool[,] m, int r, int c)
        {
            // 10111010000 or 00001011101
            bool p1 = m[r, c] && !m[r, c + 1] && m[r, c + 2] && m[r, c + 3] && m[r, c + 4] && !m[r, c + 5] && m[r, c + 6]
                   && !m[r, c + 7] && !m[r, c + 8] && !m[r, c + 9] && !m[r, c + 10];
            bool p2 = !m[r, c] && !m[r, c + 1] && !m[r, c + 2] && !m[r, c + 3] && m[r, c + 4] && !m[r, c + 5] && m[r, c + 6]
                   && m[r, c + 7] && m[r, c + 8] && !m[r, c + 9] && m[r, c + 10];
            return p1 || p2;
        }

        private static bool MatchesFinderLikeCol(bool[,] m, int r, int c)
        {
            bool p1 = m[r, c] && !m[r + 1, c] && m[r + 2, c] && m[r + 3, c] && m[r + 4, c] && !m[r + 5, c] && m[r + 6, c]
                   && !m[r + 7, c] && !m[r + 8, c] && !m[r + 9, c] && !m[r + 10, c];
            bool p2 = !m[r, c] && !m[r + 1, c] && !m[r + 2, c] && !m[r + 3, c] && m[r + 4, c] && !m[r + 5, c] && m[r + 6, c]
                   && m[r + 7, c] && m[r + 8, c] && !m[r + 9, c] && m[r + 10, c];
            return p1 || p2;
        }
    }
}
