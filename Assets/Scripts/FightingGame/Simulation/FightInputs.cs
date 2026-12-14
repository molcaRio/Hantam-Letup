using System;
using System.Threading;
using UnityEngine;

namespace FightingGame.Simulation
{
    [Flags]
    public enum FightInputFlags : long
    {
        None    = 0,
        Left    = 1L << 0,
        Right   = 1L << 1,
        Up      = 1L << 2,
        Down    = 1L << 3,
        Light   = 1L << 4,
        Heavy   = 1L << 5,
        Special = 1L << 6,
        Taunt   = 1L << 7
    }

    public static class FightInputReader
    {
        private const long VALID_INPUT_MASK =
            (long)(FightInputFlags.Left | FightInputFlags.Right | FightInputFlags.Up | FightInputFlags.Down |
                   FightInputFlags.Light | FightInputFlags.Heavy | FightInputFlags.Special | FightInputFlags.Taunt);

        /// <summary>
        /// Optional on-screen hexagonal button input OR'd into P1 local input (cleared each GUI frame).
        /// </summary>
        public static long VirtualP1Input;

        private static long _webP1Input;
        private static long _webP2Input;
        private static int _webPauseTogglePending;

        public static long WebP1Input => Interlocked.Read(ref _webP1Input);
        public static long WebP2Input => Interlocked.Read(ref _webP2Input);

        public static void SetWebInput(int playerIndex, long inputMask)
        {
            long sanitized = inputMask & VALID_INPUT_MASK;
            if (playerIndex == 0)
            {
                Interlocked.Exchange(ref _webP1Input, sanitized);
            }
            else if (playerIndex == 1)
            {
                Interlocked.Exchange(ref _webP2Input, sanitized);
            }
        }

        public static void ClearWebInputs()
        {
            Interlocked.Exchange(ref _webP1Input, 0L);
            Interlocked.Exchange(ref _webP2Input, 0L);
        }

        public static void RequestWebPauseToggle()
        {
            Interlocked.Exchange(ref _webPauseTogglePending, 1);
        }

        public static bool ConsumeWebPauseToggle()
        {
            return Interlocked.Exchange(ref _webPauseTogglePending, 0) != 0;
        }

        public static long ReadPlayer1Input()
        {
            long input = VirtualP1Input | Interlocked.Read(ref _webP1Input);
            if (Input.GetKey(KeyCode.A)) input |= (long)FightInputFlags.Left;
            if (Input.GetKey(KeyCode.D)) input |= (long)FightInputFlags.Right;
            if (Input.GetKey(KeyCode.W)) input |= (long)FightInputFlags.Up;
            if (Input.GetKey(KeyCode.S)) input |= (long)FightInputFlags.Down;
            if (Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.F)) input |= (long)FightInputFlags.Light;
            if (Input.GetKey(KeyCode.K) || Input.GetKey(KeyCode.G)) input |= (long)FightInputFlags.Heavy;
            if (Input.GetKey(KeyCode.L) || Input.GetKey(KeyCode.H)) input |= (long)FightInputFlags.Special;
            if (Input.GetKey(KeyCode.T)) input |= (long)FightInputFlags.Taunt;
            return input;
        }

        public static long ReadPlayer2Input()
        {
            long input = Interlocked.Read(ref _webP2Input);
            if (Input.GetKey(KeyCode.LeftArrow)) input |= (long)FightInputFlags.Left;
            if (Input.GetKey(KeyCode.RightArrow)) input |= (long)FightInputFlags.Right;
            if (Input.GetKey(KeyCode.UpArrow)) input |= (long)FightInputFlags.Up;
            if (Input.GetKey(KeyCode.DownArrow)) input |= (long)FightInputFlags.Down;
            if (Input.GetKey(KeyCode.Keypad1) || Input.GetKey(KeyCode.U)) input |= (long)FightInputFlags.Light;
            if (Input.GetKey(KeyCode.Keypad2) || Input.GetKey(KeyCode.I)) input |= (long)FightInputFlags.Heavy;
            if (Input.GetKey(KeyCode.Keypad3) || Input.GetKey(KeyCode.O)) input |= (long)FightInputFlags.Special;
            if (Input.GetKey(KeyCode.Keypad0) || Input.GetKey(KeyCode.P)) input |= (long)FightInputFlags.Taunt;
            return input;
        }

        public static bool Has(long input, FightInputFlags flag)
        {
            return (input & (long)flag) != 0;
        }

        public static bool JustPressed(long current, long previous, FightInputFlags flag)
        {
            return Has(current, flag) && !Has(previous, flag);
        }
    }
}
