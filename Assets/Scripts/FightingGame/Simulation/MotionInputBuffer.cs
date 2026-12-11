using System;
using System.IO;

namespace FightingGame.Simulation
{
    /// <summary>
    /// 16-frame deterministic facing-relative numpad direction history (1..9).
    /// Stored inside FighterState so GGPO rollback restores exact motion buffers.
    /// Packed into two ulong values (16 entries x 4 bits each = 64 bits -> fits in a single ulong!).
    /// </summary>
    [Serializable]
    public struct MotionInputBuffer
    {
        // 16 nibbles (4 bits each): nibble 0 = most recent frame, nibble 15 = 15 frames ago
        public ulong PackedDirs;

        public static byte ToNumpadDirection(long input, int facing)
        {
            bool left = FightInputReader.Has(input, FightInputFlags.Left);
            bool right = FightInputReader.Has(input, FightInputFlags.Right);
            bool up = FightInputReader.Has(input, FightInputFlags.Up);
            bool down = FightInputReader.Has(input, FightInputFlags.Down);

            int rawX = (right ? 1 : 0) - (left ? 1 : 0);
            int relX = rawX * (facing >= 0 ? 1 : -1); // +1 forward (6), -1 back (4)
            int relY = (up ? 1 : 0) - (down ? 1 : 0); // +1 up (8), -1 down (2)

            // Numpad layout:
            // 7 8 9
            // 4 5 6
            // 1 2 3
            int row = relY + 1; // 0=down, 1=mid, 2=up
            int col = relX + 2; // 1=back, 2=neutral, 3=forward
            return (byte)(row * 3 + col);
        }

        public void Push(long input, int facing)
        {
            byte dir = ToNumpadDirection(input, facing);
            PackedDirs = (PackedDirs << 4) | (ulong)(uint)(dir & 0xF);
        }

        public byte GetDir(int framesAgo)
        {
            if (framesAgo < 0 || framesAgo >= 16) return 5;
            return (byte)((PackedDirs >> (framesAgo * 4)) & 0xF);
        }

        /// <summary>Quarter-Circle Forward: Down(2) -> DownForward(3) -> Forward(6)</summary>
        public bool HasQCF(int window = 14)
        {
            return MatchSequence(new byte[] { 2, 3, 6 }, window);
        }

        /// <summary>Dragon Punch: Forward(6) -> Down(2) -> DownForward(3)</summary>
        public bool HasDP(int window = 15)
        {
            return MatchSequence(new byte[] { 6, 2, 3 }, window);
        }

        /// <summary>Double QCF (Super): 2 -> 6 -> 2 -> 6 within 16 frames</summary>
        public bool HasDoubleQCF()
        {
            return MatchSequence(new byte[] { 2, 6, 2, 6 }, 16);
        }

        private bool MatchSequence(byte[] seq, int maxWindow)
        {
            int limit = Math.Min(16, maxWindow);
            int step = seq.Length - 1;

            for (int age = 0; age < limit; age++)
            {
                byte d = GetDir(age);
                if (d == seq[step])
                {
                    step--;
                    if (step < 0) return true;
                }
            }
            return false;
        }

        public void Write(BinaryWriter bw)
        {
            bw.Write(PackedDirs);
        }

        public static MotionInputBuffer Read(BinaryReader br)
        {
            return new MotionInputBuffer { PackedDirs = br.ReadUInt64() };
        }
    }
}
