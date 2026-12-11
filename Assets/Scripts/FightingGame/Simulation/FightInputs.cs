using System;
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
        public static long ReadPlayer1Input()
        {
            long input = 0;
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
            long input = 0;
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
