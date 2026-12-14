using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public struct MenuPlayerPulse
    {
        public bool Left;
        public bool Right;
        public bool Up;
        public bool Down;
        public bool Confirm; // Light (J / Num1 / U)
        public bool Cancel;  // Heavy (K / Num2 / I)
        public bool Special; // Special (L / Num3 / O) -> Random pick
        public bool Taunt;   // Taunt (T / P)
        public bool AnyPressed;
    }

    /// <summary>
    /// Samples Web Joystick (P1 & P2) inputs once per Unity frame with smooth arcade hold-to-repeat
    /// so UI screens (Main Menu, Character Select, Arena Select, Pause, Match Result) never double-fire in OnGUI.
    /// </summary>
    public static class WebMenuInput
    {
        private const float REPEAT_INITIAL_DELAY = 0.30f;
        private const float REPEAT_INTERVAL = 0.13f;

        private struct SlotTracker
        {
            public long PrevMask;
            public long HeldDirMask;
            public float NextRepeatTime;
            public MenuPlayerPulse Pulse;
        }

        private static int _lastSampleFrame = -1;
        private static SlotTracker _p1;
        private static SlotTracker _p2;

        public static MenuPlayerPulse P1 { get { SampleOncePerFrame(); return _p1.Pulse; } }
        public static MenuPlayerPulse P2 { get { SampleOncePerFrame(); return _p2.Pulse; } }

        public static MenuPlayerPulse Any
        {
            get
            {
                SampleOncePerFrame();
                return new MenuPlayerPulse
                {
                    Left = _p1.Pulse.Left || _p2.Pulse.Left,
                    Right = _p1.Pulse.Right || _p2.Pulse.Right,
                    Up = _p1.Pulse.Up || _p2.Pulse.Up,
                    Down = _p1.Pulse.Down || _p2.Pulse.Down,
                    Confirm = _p1.Pulse.Confirm || _p2.Pulse.Confirm,
                    Cancel = _p1.Pulse.Cancel || _p2.Pulse.Cancel,
                    Special = _p1.Pulse.Special || _p2.Pulse.Special,
                    Taunt = _p1.Pulse.Taunt || _p2.Pulse.Taunt,
                    AnyPressed = _p1.Pulse.AnyPressed || _p2.Pulse.AnyPressed
                };
            }
        }

        public static void SampleOncePerFrame()
        {
            int frame = Time.frameCount;
            if (_lastSampleFrame == frame) return;
            _lastSampleFrame = frame;

            float now = Time.unscaledTime;
            UpdateSlot(ref _p1, FightInputReader.WebP1Input, now);
            UpdateSlot(ref _p2, FightInputReader.WebP2Input, now);
        }

        public static void ConsumeAll()
        {
            SampleOncePerFrame();
            _p1.Pulse = default;
            _p2.Pulse = default;
        }

        private static void UpdateSlot(ref SlotTracker t, long curr, float now)
        {
            const long DIR_BITS = (long)(FightInputFlags.Left | FightInputFlags.Right | FightInputFlags.Up | FightInputFlags.Down);
            long prev = t.PrevMask;
            long justPressed = curr & ~prev;
            long currDirs = curr & DIR_BITS;

            bool repeatFire = false;
            if (currDirs == 0)
            {
                t.HeldDirMask = 0;
                t.NextRepeatTime = 0f;
            }
            else if (currDirs != t.HeldDirMask)
            {
                t.HeldDirMask = currDirs;
                t.NextRepeatTime = now + REPEAT_INITIAL_DELAY;
            }
            else if (now >= t.NextRepeatTime)
            {
                repeatFire = true;
                t.NextRepeatTime = now + REPEAT_INTERVAL;
            }

            bool dirEdgeOrRepeat(FightInputFlags flag)
            {
                long bit = (long)flag;
                if ((justPressed & bit) != 0) return true;
                if (repeatFire && (curr & bit) != 0) return true;
                return false;
            }

            t.Pulse = new MenuPlayerPulse
            {
                Left = dirEdgeOrRepeat(FightInputFlags.Left),
                Right = dirEdgeOrRepeat(FightInputFlags.Right),
                Up = dirEdgeOrRepeat(FightInputFlags.Up),
                Down = dirEdgeOrRepeat(FightInputFlags.Down),
                Confirm = (justPressed & (long)FightInputFlags.Light) != 0,
                Cancel = (justPressed & (long)FightInputFlags.Heavy) != 0,
                Special = (justPressed & (long)FightInputFlags.Special) != 0,
                Taunt = (justPressed & (long)FightInputFlags.Taunt) != 0,
                AnyPressed = justPressed != 0
            };

            t.PrevMask = curr;
        }
    }
}
