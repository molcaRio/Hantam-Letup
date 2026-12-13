using System;
using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public enum FighterSpriteStyle
    {
        Ryujin = 0,
        Kaze = 1,
        Kumiko = 2,
        Volt = 3,
        Sigma = 4,
        Gizmo = 5
    }

    public class FighterSpriteSet
    {
        public FighterSpriteStyle Style;
        public Sprite[] Idle;
        public Sprite[] Light;      // Ryujin: 6f | Kaze: 12f | Kumiko: 5f | Volt: 4f | Sigma: 6f Ruler Strike | Gizmo: 4f Set-Square
        public Sprite[] Heavy;      // Ryujin: 6f | Kaze: 12f | Kumiko: 6f | Volt: 4f | Sigma: 6f Overhead Slam | Gizmo: 4f Long Ruler
        public Sprite[] Kick;       // Ryujin: 6f | Kumiko: 6f | Sigma: 6f High & Low Kicks
        public Sprite[] Block;      // Ryujin: 6f | Kumiko: 5f | Volt: 4f | Gizmo: 4f Guard
        public Sprite[] Special;    // Gizmo: 4f Giant Compass / Jangka Thrust
        public Sprite[] Hit;        // Ryujin: 6f | Kaze: 12f | Sigma: 6f Being Hit
        public Sprite[] Knockdown;  // Sigma: 6f Full Knockdown + Ground Impact + Getting Up
        public Sprite[] Victory;    // Ryujin: 6f | Kaze: 12f | Kumiko: 6f | Volt: 12f | Sigma: 6f Victory Pose
        public Sprite[] JumpHeavy;  // Ryujin: 6f
        public Sprite[] Ultimate;   // Ryujin: 6f | Kaze: 12f | Kumiko: 6f | Volt: 12f | Sigma: 6f Math Overload | Gizmo: 4f Stationery Barrage
        public Sprite[] Taunt;      // Ryujin: 6f
        public Sprite[] HitFX;      // Kaze: 12f Red Impact Burst VFX
        public Texture2D Portrait;

        public bool IsValid => Idle != null && Idle.Length > 0;
    }

    public static class FighterSpriteLibrary
    {
        private static bool _initialized;
        private static FighterSpriteSet _ryujinSet;
        private static FighterSpriteSet _kazeSet;
        private static FighterSpriteSet _kumikoSet;
        private static FighterSpriteSet _voltSet;
        private static FighterSpriteSet _sigmaSet;
        private static FighterSpriteSet _gizmoSet;

        public static void Reload()
        {
            _initialized = false;
            _ryujinSet = null;
            _kazeSet = null;
            _kumikoSet = null;
            _voltSet = null;
            _sigmaSet = null;
            _gizmoSet = null;
            EnsureLoaded();
        }

        private static void EnsureLoaded()
        {
            if (_initialized) return;
            _initialized = true;

            var ryujin = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Ryujin,
                Idle = LoadSorted("Sprites/Ryujin/Ryujin_Idle"),
                Light = LoadSorted("Sprites/Ryujin/Ryujin_Light"),
                Heavy = LoadSorted("Sprites/Ryujin/Ryujin_Heavy"),
                Kick = LoadSorted("Sprites/Ryujin/Ryujin_Kick"),
                Block = LoadSorted("Sprites/Ryujin/Ryujin_Block"),
                Hit = LoadSorted("Sprites/Ryujin/Ryujin_Hit"),
                Victory = LoadSorted("Sprites/Ryujin/Ryujin_Victory"),
                JumpHeavy = LoadSorted("Sprites/Ryujin/Ryujin_JumpHeavy"),
                Ultimate = LoadSorted("Sprites/Ryujin/Ryujin_Ultimate"),
                Taunt = LoadSorted("Sprites/Ryujin/Ryujin_Taunt"),
                Portrait = Resources.Load<Texture2D>("Sprites/Ryujin/Ryujin_Portrait")
            };
            if (ryujin.IsValid) _ryujinSet = ryujin;

            var kaze = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Kaze,
                Idle = LoadSorted("Sprites/Kaze/Kaze_Idle"),
                Light = LoadSorted("Sprites/Kaze/Kaze_Light"),
                Heavy = LoadSorted("Sprites/Kaze/Kaze_Heavy"),
                Hit = LoadSorted("Sprites/Kaze/Kaze_Fall"),
                Victory = LoadSorted("Sprites/Kaze/Kaze_Victory"),
                Ultimate = LoadSorted("Sprites/Kaze/Kaze_Ultimate"),
                HitFX = LoadSorted("Sprites/Kaze/Kaze_HitFX"),
                Portrait = Resources.Load<Texture2D>("Sprites/Kaze/Kaze_Portrait")
            };
            if (kaze.IsValid) _kazeSet = kaze;

            var kumiko = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Kumiko,
                Idle = LoadSorted("Sprites/Kumiko/Kumiko_Idle"),
                Light = LoadSorted("Sprites/Kumiko/Kumiko_Normal"),
                Heavy = LoadSorted("Sprites/Kumiko/Kumiko_Heavy"),
                Kick = LoadSorted("Sprites/Kumiko/Kumiko_Kick"),
                Block = LoadSorted("Sprites/Kumiko/Kumiko_Defend"),
                Victory = LoadSorted("Sprites/Kumiko/Kumiko_Victory"),
                Ultimate = LoadSorted("Sprites/Kumiko/Kumiko_Ultimate"),
                Portrait = Resources.Load<Texture2D>("Sprites/Kumiko/Kumiko_Portrait")
            };
            if (kumiko.IsValid) _kumikoSet = kumiko;

            var volt = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Volt,
                Idle = LoadSorted("Sprites/Volt/Volt_Idle"),
                Light = LoadSorted("Sprites/Volt/Volt_Light"),
                Heavy = LoadSorted("Sprites/Volt/Volt_Heavy"),
                Block = LoadSorted("Sprites/Volt/Volt_Block"),
                Victory = LoadSorted("Sprites/Volt/Volt_Victory"),
                Ultimate = LoadSorted("Sprites/Volt/Volt_Ultimate"),
                Portrait = Resources.Load<Texture2D>("Sprites/Volt/Volt_Portrait")
            };
            if (volt.IsValid) _voltSet = volt;

            var sigma = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Sigma,
                Idle = LoadSorted("Sprites/Sigma/Sigma_Idle"),
                Light = LoadSorted("Sprites/Sigma/Sigma_Light"),
                Heavy = LoadSorted("Sprites/Sigma/Sigma_Heavy"),
                Kick = LoadSorted("Sprites/Sigma/Sigma_Kick"),
                Hit = LoadSorted("Sprites/Sigma/Sigma_Hit"),
                Knockdown = LoadSorted("Sprites/Sigma/Sigma_Knockdown"),
                Victory = LoadSorted("Sprites/Sigma/Sigma_Victory"),
                Ultimate = LoadSorted("Sprites/Sigma/Sigma_Ultimate"),
                Portrait = Resources.Load<Texture2D>("Sprites/Sigma/Sigma_Portrait")
            };
            if (sigma.IsValid) _sigmaSet = sigma;

            var gizmo = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Gizmo,
                Idle = LoadSorted("Sprites/Gizmo/Gizmo_Idle"),
                Light = LoadSorted("Sprites/Gizmo/Gizmo_Light"),
                Block = LoadSorted("Sprites/Gizmo/Gizmo_Block"),
                Heavy = LoadSorted("Sprites/Gizmo/Gizmo_Heavy"),
                Special = LoadSorted("Sprites/Gizmo/Gizmo_Special"),
                Ultimate = LoadSorted("Sprites/Gizmo/Gizmo_Ultimate"),
                Portrait = Resources.Load<Texture2D>("Sprites/Gizmo/Gizmo_Portrait")
            };
            if (gizmo.IsValid) _gizmoSet = gizmo;
        }

        private static Sprite[] LoadSorted(string resourcePath)
        {
            var sprites = Resources.LoadAll<Sprite>(resourcePath);
            if (sprites != null && sprites.Length > 1)
            {
                Array.Sort(sprites, CompareSpriteNames);
            }
            return sprites;
        }

        private static int CompareSpriteNames(Sprite a, Sprite b)
        {
            string na = a.name, nb = b.name;
            int ia = na.LastIndexOf('_');
            int ib = nb.LastIndexOf('_');
            if (ia >= 0 && ib >= 0 &&
                int.TryParse(na.Substring(ia + 1), out int numA) &&
                int.TryParse(nb.Substring(ib + 1), out int numB))
            {
                int prefixCmp = string.CompareOrdinal(na.Substring(0, ia), nb.Substring(0, ib));
                if (prefixCmp != 0) return prefixCmp;
                return numA.CompareTo(numB);
            }
            return string.CompareOrdinal(na, nb);
        }

        public static FighterSpriteSet GetSet(int characterId)
        {
            EnsureLoaded();
            if (characterId == 0) return _ryujinSet;
            if (characterId == 1) return _kazeSet;
            if (characterId == 2) return _kumikoSet;
            if (characterId == 3) return _voltSet;
            if (characterId == 4) return _sigmaSet;
            if (characterId == 5) return _gizmoSet;
            return null;
        }

        public static Texture2D GetPortrait(int characterId)
        {
            var set = GetSet(characterId);
            return set != null ? set.Portrait : null;
        }

        public static Sprite[] GetHitVfxFrames()
        {
            EnsureLoaded();
            return _kazeSet != null ? _kazeSet.HitFX : null;
        }

        public static Sprite ResolveFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            if (set.Style == FighterSpriteStyle.Kaze)
            {
                return ResolveKazeFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.Kumiko)
            {
                return ResolveKumikoFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.Volt)
            {
                return ResolveVoltFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.Sigma)
            {
                return ResolveSigmaFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.Gizmo)
            {
                return ResolveGizmoFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            return ResolveRyujinFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
        }

        private static Sprite ResolveSigmaFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, f / 8);

                case FighterAction.WalkForward:
                {
                    int step = (f / 6) % 4;
                    extraTiltDeg = -3.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.04f : 0f;
                    if (step == 0) return Pick(set.Light, 0, set.Idle);
                    if (step == 1) return Pick(set.Light, 1, set.Idle);
                    if (step == 2) return Pick(set.Kick, 2, set.Idle);
                    return Pick(set.Idle, 3, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    int step = (f / 7) % 4;
                    extraTiltDeg = 2.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.03f : 0f;
                    if (step == 0) return Pick(set.Light, 5, set.Idle);
                    if (step == 1) return Pick(set.Idle, 4, set.Idle);
                    if (step == 2) return Pick(set.Kick, 5, set.Idle);
                    return Pick(set.Idle, 1, set.Idle);
                }

                case FighterAction.Crouch:
                    return Pick(set.Kick, 3, set.Idle);

                case FighterAction.Jump:
                {
                    extraTiltDeg = state.VelY > 60 ? -7f : 4f;
                    return state.VelY > 60 ? Pick(set.Kick, 0, set.Idle) : Pick(set.Light, 1, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // Full 6-frame Wooden Ruler Strike
                    int idx = MapProgress(f, Math.Max(1, profile.Light.TotalFrames), 6);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    if (!state.IsGrounded)
                    {
                        int aIdx = f < profile.Heavy.Startup ? 0 : (f < profile.Heavy.Startup + profile.Heavy.Active + 3 ? 1 : 2);
                        return Pick(set.Kick, aIdx, set.Heavy);
                    }
                    // Full 6-frame Two-Handed Overhead Ruler Slam!
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 6);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    // Dedicated Low Kick Sweep (Kick frames 3 -> 4 -> 5)
                    int kIdx;
                    if (f < profile.Heavy.Startup) kIdx = 3;
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active + 5) kIdx = 4;
                    else kIdx = 5;
                    return Pick(set.Kick, kIdx, set.Heavy);
                }

                case FighterAction.AttackSpecial:
                {
                    // Formula Barrage Projectile Cast (Ultimate frames 0 -> 2 -> 3 -> 5)
                    int step = MapProgress(f, Math.Max(1, profile.Fireball.TotalFrames), 4);
                    int[] seq = { 0, 2, 3, 5 };
                    return Pick(set.Ultimate, seq[step], set.Light);
                }

                case FighterAction.AttackUppercut:
                {
                    // Rising High Kick Anti-Air (Kick frames 0 -> 1 -> 2 -> 5)
                    int uIdx;
                    if (f < profile.Uppercut.Startup) uIdx = 0;
                    else if (f < profile.Uppercut.Startup + profile.Uppercut.Active + 2) uIdx = 1;
                    else if (f < profile.Uppercut.TotalFrames - 5) uIdx = 2;
                    else uIdx = 5;
                    return Pick(set.Kick, uIdx, set.Heavy);
                }

                case FighterAction.AttackSuper:
                {
                    // FULL 6-frame MATHEMATICAL OVERLOAD! (Charge -> Equation Ring -> Formula Beam -> 3x Barrage -> Detonation -> Finish)
                    int idx = MapProgress(f, Math.Max(1, profile.Super.TotalFrames), 6);
                    return Pick(set.Ultimate, idx, set.Heavy);
                }

                case FighterAction.Blockstun:
                {
                    // Authoritative ruler guard / crossed-arm block
                    return Pick(set.Victory, f < 6 ? 3 : 2, set.Light);
                }

                case FighterAction.Hitstun:
                {
                    if (!state.IsGrounded) return Pick(set.Knockdown, state.VelY > 0 ? 1 : 2, set.Hit);
                    int hIdx = MapProgress(f, Math.Max(6, state.StunFrames + 4), 6);
                    return Pick(set.Hit, hIdx, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    // Dedicated 6-frame Knockdown: Hit (0) -> Airborne (1) -> Falling (2) -> Ground Impact Dust (3) -> Flat (4)
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (f < 3) return Pick(set.Knockdown, 0, set.Hit);
                        return Pick(set.Knockdown, state.VelY > 25 ? 1 : 2, set.Hit);
                    }
                    return Pick(set.Knockdown, f < 10 ? 3 : 4, set.Hit);
                }

                case FighterAction.Wakeup:
                {
                    // Dedicated Getting-Up kneeling frame (Knockdown[5]) -> Ready Stance!
                    if (f < 12) return Pick(set.Knockdown, 5, set.Idle);
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (f < 4) return Pick(set.Knockdown, 0, set.Hit);
                        return Pick(set.Knockdown, state.VelY > 25 ? 1 : 2, set.Hit);
                    }
                    return Pick(set.Knockdown, f < 14 ? 3 : 4, set.Hit);
                }

                case FighterAction.Victory:
                {
                    // Full 6-frame Strict Teacher Victory Pose (Relax -> Adjust Tie -> Ruler Tap -> Cross Arms -> Salute -> Idle)
                    int idx = Math.Min(5, f / 18);
                    return Pick(set.Victory, idx, set.Idle);
                }

                case FighterAction.Taunt:
                {
                    // Adjust Tie & Authoritative Ruler Tap
                    if (f < 12) return Pick(set.Victory, 1, set.Idle);
                    if (f < 26) return Pick(set.Victory, 2, set.Idle);
                    if (f < 40) return Pick(set.Victory, 3, set.Idle);
                    return Pick(set.Victory, 4, set.Idle);
                }

                default:
                    return PickLoop(set.Idle, f / 8);
            }
        }

        private static Sprite ResolveGizmoFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);

            switch (state.Action)
            {
                case FighterAction.Idle:
                    // 4-frame nervous trembling set-square loop
                    return PickLoop(set.Idle, f / 8);

                case FighterAction.WalkForward:
                {
                    int step = (f / 6) % 4;
                    extraTiltDeg = -4f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.04f : 0f;
                    if (step == 0) return Pick(set.Light, 0, set.Idle);
                    if (step == 1) return Pick(set.Idle, 1, set.Idle);
                    if (step == 2) return Pick(set.Special, 0, set.Idle);
                    return Pick(set.Idle, 3, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    int step = (f / 7) % 4;
                    extraTiltDeg = 3.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.03f : 0f;
                    if (step == 0) return Pick(set.Block, 0, set.Idle);
                    if (step == 1) return Pick(set.Block, 1, set.Idle);
                    if (step == 2) return Pick(set.Idle, 2, set.Idle);
                    return Pick(set.Block, 3, set.Idle);
                }

                case FighterAction.Crouch:
                    extraOffsetY = -0.10f;
                    return Pick(set.Idle, 2, set.Idle);

                case FighterAction.Jump:
                {
                    extraTiltDeg = state.VelY > 60 ? -8f : 4f;
                    return state.VelY > 60 ? Pick(set.Heavy, 0, set.Idle) : Pick(set.Block, 1, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // Full 4-frame Awkward Set-Square Thrust!
                    int idx = MapProgress(f, Math.Max(1, profile.Light.TotalFrames), 4);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    // Full 4-frame Two-Handed Long Wooden Ruler Slam!
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 4);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    // Low Long-Ruler Sweep
                    extraTiltDeg = -9f;
                    extraOffsetY = -0.08f;
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 4);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackSpecial:
                {
                    // Full 4-frame Giant Compass / Jangka Long Lunge Thrust!
                    int idx = MapProgress(f, Math.Max(1, profile.Fireball.TotalFrames), 4);
                    return Pick(set.Special, idx, set.Light);
                }

                case FighterAction.AttackUppercut:
                {
                    // Panicked Rising Overhead Ruler Swing
                    int step = MapProgress(f, Math.Max(1, profile.Uppercut.TotalFrames), 4);
                    int[] seq = { 0, 1, 1, 3 };
                    return Pick(set.Heavy, seq[step], set.Light);
                }

                case FighterAction.AttackSuper:
                {
                    // FULL 4-frame ULTIMATE STATIONERY BARRAGE! (Unzip Backpack -> Erupting Books/Rulers -> Full Beam Throw -> Paper Recovery)
                    int idx = MapProgress(f, Math.Max(1, profile.Super.TotalFrames), 4);
                    return Pick(set.Ultimate, idx, set.Heavy);
                }

                case FighterAction.Blockstun:
                {
                    // Full 4-frame Set-Square Guard / Block Impact!
                    int bIdx;
                    if (f < 2) bIdx = 0;
                    else if (f < 5) bIdx = 1;
                    else if (f < 11) bIdx = 2;
                    else bIdx = 3;
                    return Pick(set.Block, bIdx, set.Idle);
                }

                case FighterAction.Hitstun:
                {
                    extraTiltDeg = state.IsGrounded ? 18f : 32f;
                    extraOffsetY = state.IsGrounded ? 0.02f : 0.10f;
                    return Pick(set.Block, f < 5 ? 2 : 1, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 48f : 74f;
                        extraOffsetY = 0.22f;
                        return Pick(set.Ultimate, 3, set.Idle);
                    }
                    float bounce = f < 8 ? Mathf.Sin(f * 0.45f) * 0.12f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.24f + bounce;
                    return Pick(set.Block, 1, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    if (f < 10) { extraOffsetY = -0.07f; return Pick(set.Idle, 2, set.Idle); }
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 52f : 76f;
                        extraOffsetY = 0.24f;
                        return Pick(set.Ultimate, 3, set.Idle);
                    }
                    float bounce = f < 10 ? Mathf.Sin(f * 0.38f) * 0.14f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.22f + bounce;
                    return Pick(set.Block, 1, set.Idle);
                }

                case FighterAction.Victory:
                {
                    // Relieved Stationery Victory!
                    if (f < 22) return Pick(set.Ultimate, 3, set.Idle);
                    if (f < 48) return Pick(set.Special, 0, set.Idle);
                    if (f < 78) return Pick(set.Heavy, 0, set.Idle);
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Taunt:
                {
                    // Glowing Backpack Power-Up Tease
                    if (f < 16) return Pick(set.Ultimate, 0, set.Idle);
                    if (f < 36) return Pick(set.Special, 0, set.Idle);
                    return Pick(set.Ultimate, 3, set.Idle);
                }

                default:
                    return PickLoop(set.Idle, f / 8);
            }
        }

        private static Sprite ResolveVoltFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, f / 10);

                case FighterAction.WalkForward:
                {
                    int step = (f / 6) % 4;
                    extraTiltDeg = -3.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.04f : 0f;
                    if (step == 0) return Pick(set.Light, 0, set.Idle);
                    if (step == 1) return Pick(set.Block, 0, set.Idle);
                    if (step == 2) return Pick(set.Heavy, 0, set.Idle);
                    return Pick(set.Light, 3, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    int step = (f / 7) % 4;
                    extraTiltDeg = 2.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.03f : 0f;
                    if (step == 0) return Pick(set.Block, 0, set.Idle);
                    if (step == 1) return Pick(set.Block, 3, set.Idle);
                    if (step == 2) return Pick(set.Idle, 1, set.Idle);
                    return Pick(set.Idle, 3, set.Idle);
                }

                case FighterAction.Crouch:
                    extraOffsetY = -0.10f;
                    return Pick(set.Block, 0, set.Idle);

                case FighterAction.Jump:
                {
                    extraTiltDeg = state.VelY > 60 ? -7f : 3f;
                    return state.VelY > 60 ? Pick(set.Heavy, 0, set.Idle) : Pick(set.Block, 0, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // 4-frame Emerald Tasbih Energy Wave
                    int idx = MapProgress(f, Math.Max(1, profile.Light.TotalFrames), 4);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    // 4-frame Spinning Emerald Tasbih Strike
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 4);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    // Low Sweeping Emerald Energy Arc
                    extraTiltDeg = -9f;
                    extraOffsetY = -0.10f;
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 4);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackSpecial:
                {
                    // Emerald Tasbih Projectile Cast
                    int idx = MapProgress(f, Math.Max(1, profile.Fireball.TotalFrames), 4);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackUppercut:
                {
                    // Rising Emerald Spirit Blast (Ultimate frames 1, 2, 7, 8, 10)
                    int step = MapProgress(f, Math.Max(1, profile.Uppercut.TotalFrames), 5);
                    int[] seq = { 1, 2, 7, 8, 10 };
                    return Pick(set.Ultimate, seq[step], set.Heavy);
                }

                case FighterAction.AttackSuper:
                {
                    // FULL 12-frame GIANT ORBITING TASBIH EMERALD CANNON!
                    int idx = MapProgress(f, Math.Max(1, profile.Super.TotalFrames), 12);
                    return Pick(set.Ultimate, idx, set.Heavy);
                }

                case FighterAction.Blockstun:
                {
                    // Full 4-frame Radiant Emerald Spirit Barrier Shield
                    int bIdx;
                    if (f < 2) bIdx = 0;
                    else if (f < 5) bIdx = 1;
                    else if (f < 11) bIdx = 2;
                    else bIdx = 3;
                    return Pick(set.Block, bIdx, set.Idle);
                }

                case FighterAction.Hitstun:
                {
                    extraTiltDeg = state.IsGrounded ? 18f : 32f;
                    extraOffsetY = state.IsGrounded ? 0.02f : 0.10f;
                    return Pick(set.Block, f < 5 ? 0 : 3, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 48f : 74f;
                        extraOffsetY = 0.22f;
                        return Pick(set.Block, 0, set.Idle);
                    }
                    float bounce = f < 8 ? Mathf.Sin(f * 0.45f) * 0.12f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.24f + bounce;
                    return Pick(set.Block, 0, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    if (f < 10) { extraOffsetY = -0.06f; return Pick(set.Block, 0, set.Idle); }
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 52f : 76f;
                        extraOffsetY = 0.24f;
                        return Pick(set.Block, 0, set.Idle);
                    }
                    float bounce = f < 10 ? Mathf.Sin(f * 0.38f) * 0.14f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.22f + bounce;
                    return Pick(set.Block, 0, set.Idle);
                }

                case FighterAction.Victory:
                {
                    // Full 12-frame Radiant Smiling Emerald Tasbih Victory Pose!
                    int idx = Math.Min(11, f / 9);
                    return Pick(set.Victory, idx, set.Idle);
                }

                case FighterAction.Taunt:
                {
                    // Emerald Sparkle Flourish
                    if (f < 10) return Pick(set.Victory, 3, set.Idle);
                    if (f < 22) return Pick(set.Victory, 5, set.Idle);
                    if (f < 36) return Pick(set.Victory, 6, set.Idle);
                    if (f < 48) return Pick(set.Victory, 7, set.Idle);
                    return Pick(set.Victory, 9, set.Idle);
                }

                default:
                    return PickLoop(set.Idle, f / 10);
            }
        }

        private static Sprite ResolveKazeFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);

            switch (state.Action)
            {
                case FighterAction.Idle:
                    // 12-frame smooth breathing Kepala Sekolah idle stance
                    return PickLoop(set.Idle, f / 5);

                case FighterAction.WalkForward:
                {
                    int step = (f / 5) % 4;
                    extraTiltDeg = -4.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.04f : 0f;
                    if (step == 0) return Pick(set.Light, 3, set.Idle);
                    if (step == 1) return Pick(set.Light, 4, set.Idle);
                    if (step == 2) return Pick(set.Light, 8, set.Idle);
                    return Pick(set.Light, 9, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    int step = (f / 6) % 4;
                    extraTiltDeg = 3f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.03f : 0f;
                    if (step == 0) return Pick(set.Light, 0, set.Idle);
                    if (step == 1) return Pick(set.Light, 10, set.Idle);
                    if (step == 2) return Pick(set.Light, 1, set.Idle);
                    return Pick(set.Light, 11, set.Idle);
                }

                case FighterAction.Crouch:
                    // Low power-stance crouch (Ultimate frame 1)
                    extraOffsetY = -0.06f;
                    return Pick(set.Ultimate, 1, set.Idle);

                case FighterAction.Jump:
                {
                    extraTiltDeg = state.VelY > 60 ? -8f : 4f;
                    return state.VelY > 60 ? Pick(set.Victory, 4, set.Light) : Pick(set.Light, 3, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // Full 12-frame Normal Attack (Pukulan Tangan Kosong)
                    int idx = MapProgress(f, Math.Max(1, profile.Light.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    // Full 12-frame Heavy Attack (Charge Body & Red Shield Attack!)
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    // Low Crimson Lunge Sweep
                    extraTiltDeg = -10f;
                    extraOffsetY = -0.10f;
                    int idx = Math.Clamp(2 + MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 8), 2, 9);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackSpecial:
                {
                    // Crimson Shield Fireball Cast (Heavy frames 2..11)
                    int idx = Math.Clamp(2 + MapProgress(f, Math.Max(1, profile.Fireball.TotalFrames), 10), 2, 11);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackUppercut:
                {
                    // Rising Crimson Demon Uppercut (Ultimate frames 3..11)
                    int idx = Math.Clamp(3 + MapProgress(f, Math.Max(1, profile.Uppercut.TotalFrames), 9), 3, 11);
                    return Pick(set.Ultimate, idx, set.Heavy);
                }

                case FighterAction.AttackSuper:
                {
                    // FULL 12-frame RED DEVIL AURA PUNCH! (Peak crimson devil head at frames 6 & 7!)
                    int idx = MapProgress(f, Math.Max(1, profile.Super.TotalFrames), 12);
                    return Pick(set.Ultimate, idx, set.Heavy);
                }

                case FighterAction.Blockstun:
                {
                    // Crimson Energy Shield Guard (Heavy frames 4..7)!
                    int bIdx = f < 4 ? 6 : (f < 8 ? 5 : 4);
                    return Pick(set.Heavy, bIdx, set.Light);
                }

                case FighterAction.Hitstun:
                {
                    if (!state.IsGrounded) return Pick(set.Hit, state.VelY > 0 ? 2 : 4, set.Idle);
                    return Pick(set.Hit, f < 5 ? 0 : 1, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    // Full 12-frame Fall & Knockdown: Airborne (2..5) -> Ground Impact Dust (6) -> Bounce (7..8) -> Flat (9..11)
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (state.VelY > 90) return Pick(set.Hit, 2, set.Idle);
                        if (state.VelY > 15) return Pick(set.Hit, 3, set.Idle);
                        if (state.VelY > -60) return Pick(set.Hit, 4, set.Idle);
                        return Pick(set.Hit, 5, set.Idle);
                    }
                    if (f < 7) return Pick(set.Hit, 6, set.Idle);   // Ground impact dust cloud!
                    if (f < 13) return Pick(set.Hit, 7, set.Idle);  // Bounce
                    if (f < 19) return Pick(set.Hit, 8, set.Idle);
                    return Pick(set.Hit, 10, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    // Smooth getting up from floor -> crouch -> combat guard
                    if (f < 6) return Pick(set.Hit, 8, set.Idle);
                    if (f < 12) return Pick(set.Ultimate, 1, set.Idle);
                    return Pick(set.Light, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    // Dramatic 12-frame K.O.: Hit (1) -> Airborne Tumble (2..5) -> Ground Impact Dust (6) -> Knocked Out Flat (10..11)
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (f < 3) return Pick(set.Hit, 1, set.Idle);
                        if (state.VelY > 75) return Pick(set.Hit, 2, set.Idle);
                        if (state.VelY > 10) return Pick(set.Hit, 3, set.Idle);
                        if (state.VelY > -55) return Pick(set.Hit, 4, set.Idle);
                        return Pick(set.Hit, 5, set.Idle);
                    }
                    if (f < 8) return Pick(set.Hit, 6, set.Idle);
                    if (f < 15) return Pick(set.Hit, 7, set.Idle);
                    if (f < 22) return Pick(set.Hit, 9, set.Idle);
                    return Pick(set.Hit, 11, set.Idle);
                }

                case FighterAction.Victory:
                {
                    // Full 12-frame Kepala Sekolah Victory Pose!
                    int idx = Math.Min(11, f / 9);
                    return Pick(set.Victory, idx, set.Idle);
                }

                case FighterAction.Taunt:
                {
                    // Kepala Sekolah Crimson Aura Flex & Smug Fist Pump!
                    if (f < 10) return Pick(set.Ultimate, 1, set.Victory);
                    if (f < 24) return Pick(set.Ultimate, 2, set.Victory);
                    if (f < 38) return Pick(set.Victory, 5, set.Idle);
                    return Pick(set.Victory, 9, set.Idle);
                }

                default:
                    return PickLoop(set.Idle, f / 5);
            }
        }

        private static int MapProgress(int frame, int totalFrames, int frameCount)
        {
            if (totalFrames <= 1) return 0;
            int idx = (frame * frameCount) / totalFrames;
            return Math.Clamp(idx, 0, frameCount - 1);
        }

        private static Sprite ResolveKumikoFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, f / 9);

                case FighterAction.WalkForward:
                {
                    int step = (f / 7) % 4;
                    extraTiltDeg = -4f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.04f : 0f;
                    if (step == 0) return Pick(set.Idle, 4, set.Idle);
                    if (step == 1) return Pick(set.Light, 1, set.Idle);
                    if (step == 2) return Pick(set.Idle, 1, set.Idle);
                    return Pick(set.Block, 1, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    int step = (f / 8) % 4;
                    extraTiltDeg = 3f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.03f : 0f;
                    if (step == 0) return Pick(set.Block, 0, set.Idle);
                    if (step == 1) return Pick(set.Block, 1, set.Idle);
                    if (step == 2) return Pick(set.Idle, 4, set.Idle);
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Crouch:
                    return Pick(set.Kick, 4, set.Idle);

                case FighterAction.Jump:
                {
                    if (state.VelY > 70) return Pick(set.Kick, 1, set.Idle);
                    return Pick(set.Kick, 2, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    if (!state.IsGrounded)
                    {
                        int airIdx = f < profile.Light.Startup ? 2 : 3;
                        return Pick(set.Kick, airIdx, set.Light);
                    }
                    int idx;
                    if (f < 2) idx = 0;
                    else if (f < profile.Light.Startup) idx = 1;
                    else if (f < profile.Light.Startup + profile.Light.Active + 2) idx = 2;
                    else if (f < profile.Light.TotalFrames - 3) idx = 3;
                    else idx = 4;
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    if (!state.IsGrounded)
                    {
                        int aIdx;
                        if (f < profile.Heavy.Startup / 2) aIdx = 1;
                        else if (f < profile.Heavy.Startup) aIdx = 2;
                        else if (f < profile.Heavy.Startup + profile.Heavy.Active + 4) aIdx = 3;
                        else aIdx = 4;
                        return Pick(set.Kick, aIdx, set.Heavy);
                    }
                    int hIdx;
                    if (f < 3) hIdx = 0;
                    else if (f < profile.Heavy.Startup) hIdx = 1;
                    else if (f < profile.Heavy.Startup + 3) hIdx = 2;
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active + 3) hIdx = 3;
                    else if (f < profile.Heavy.TotalFrames - 6) hIdx = 4;
                    else hIdx = 5;
                    return Pick(set.Heavy, hIdx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    int kIdx;
                    if (f < profile.Heavy.Startup) { kIdx = 4; }
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active + 4) { kIdx = 3; extraTiltDeg = -10f; extraOffsetY = -0.10f; }
                    else if (f < profile.Heavy.TotalFrames - 6) { kIdx = 4; }
                    else { kIdx = 5; }
                    return Pick(set.Kick, kIdx, set.Heavy);
                }

                case FighterAction.AttackSpecial:
                {
                    int sIdx;
                    if (f < profile.Fireball.Startup / 2) sIdx = 1;
                    else if (f < profile.Fireball.Startup + 6) sIdx = 2;
                    else if (f < profile.Fireball.TotalFrames - 5) sIdx = 3;
                    else sIdx = 4;
                    return Pick(set.Light, sIdx, set.Idle);
                }

                case FighterAction.AttackUppercut:
                {
                    int uIdx;
                    if (f < profile.Uppercut.Startup) uIdx = 1;
                    else if (f < profile.Uppercut.Startup + 6) uIdx = 2;
                    else if (!state.IsGrounded) uIdx = 3;
                    else if (f < profile.Uppercut.TotalFrames - 5) uIdx = 4;
                    else uIdx = 5;
                    return Pick(set.Kick, uIdx, set.Heavy);
                }

                case FighterAction.AttackSuper:
                {
                    int uIdx;
                    if (f < Math.Max(3, profile.Super.Startup / 2)) uIdx = 0;
                    else if (f < profile.Super.Startup + 2) uIdx = 1;
                    else if (f < profile.Super.Startup + 6) uIdx = 2;
                    else if (f < profile.Super.Startup + 11) uIdx = 3;
                    else if (f < profile.Super.TotalFrames - 7) uIdx = 4;
                    else uIdx = 5;
                    return Pick(set.Ultimate, uIdx, set.Heavy);
                }

                case FighterAction.Blockstun:
                {
                    int bIdx;
                    if (f < 2) bIdx = 1;
                    else if (f < 10) bIdx = 2;
                    else if (f < 14) bIdx = 3;
                    else bIdx = 4;
                    return Pick(set.Block, bIdx, set.Idle);
                }

                case FighterAction.Hitstun:
                {
                    extraTiltDeg = state.IsGrounded ? 18f : 32f;
                    extraOffsetY = state.IsGrounded ? 0.02f : 0.10f;
                    return Pick(set.Block, f < 5 ? 1 : 3, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 46f : 72f;
                        extraOffsetY = 0.22f;
                        return Pick(set.Light, 1, set.Idle);
                    }
                    float bounce = f < 8 ? Mathf.Sin(f * 0.45f) * 0.12f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.24f + bounce;
                    return Pick(set.Block, 1, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    if (f < 12) return Pick(set.Kick, 4, set.Idle);
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 52f : 76f;
                        extraOffsetY = 0.24f;
                        return Pick(set.Light, 1, set.Idle);
                    }
                    float bounce = f < 10 ? Mathf.Sin(f * 0.38f) * 0.14f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.22f + bounce;
                    return Pick(set.Block, 1, set.Idle);
                }

                case FighterAction.Victory:
                {
                    int vIdx;
                    if (f < 16) vIdx = 0;
                    else if (f < 34) vIdx = 1;
                    else if (f < 62) vIdx = 2;
                    else if (f < 86) vIdx = 3;
                    else if (f < 108) vIdx = 4;
                    else vIdx = 5;
                    return Pick(set.Victory, vIdx, set.Idle);
                }

                case FighterAction.Taunt:
                {
                    if (f < 14) return Pick(set.Idle, 2, set.Idle);
                    if (f < 28) return Pick(set.Victory, 1, set.Idle);
                    if (f < 42) return Pick(set.Victory, 2, set.Idle);
                    return Pick(set.Victory, 4, set.Idle);
                }

                default:
                    return PickLoop(set.Idle, f / 9);
            }
        }

        private static Sprite ResolveRyujinFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, f / 7);

                case FighterAction.WalkForward:
                {
                    int step = (f / 6) % 4;
                    extraTiltDeg = -3.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.04f : 0f;
                    if (step == 0) return Pick(set.Light, 0, set.Idle);
                    if (step == 1) return Pick(set.Light, 1, set.Idle);
                    if (step == 2) return Pick(set.Idle, 2, set.Idle);
                    return Pick(set.JumpHeavy, 1, set.Light);
                }

                case FighterAction.WalkBack:
                {
                    int step = (f / 7) % 4;
                    extraTiltDeg = 2.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.03f : 0f;
                    if (step == 0) return Pick(set.Block, 0, set.Idle);
                    if (step == 1) return Pick(set.Idle, 4, set.Idle);
                    if (step == 2) return Pick(set.Block, 5, set.Idle);
                    return Pick(set.Idle, 1, set.Idle);
                }

                case FighterAction.Crouch:
                    return Pick(set.Block, 2, set.Idle);

                case FighterAction.Jump:
                {
                    if (f < 3) return Pick(set.JumpHeavy, 0, set.Idle);
                    if (state.VelY > 60) return Pick(set.JumpHeavy, 1, set.Light);
                    return Pick(set.JumpHeavy, 2, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    if (!state.IsGrounded)
                    {
                        int idx = f < profile.Light.Startup ? 1 : (f < profile.Light.Startup + profile.Light.Active ? 3 : 2);
                        return Pick(set.JumpHeavy, idx, set.Light);
                    }
                    return PickAttackPhase(set.Light, f, in profile.Light, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    if (!state.IsGrounded)
                    {
                        int idx;
                        if (f < profile.Heavy.Startup / 2) idx = 1;
                        else if (f < profile.Heavy.Startup) idx = 2;
                        else if (f < profile.Heavy.Startup + profile.Heavy.Active + 4) idx = 3;
                        else idx = 4;
                        return Pick(set.JumpHeavy, idx, set.Kick);
                    }
                    int kIdx;
                    if (f < profile.Heavy.Startup) kIdx = 0;
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active + 3) kIdx = 1;
                    else if (f < profile.Heavy.TotalFrames - 5) kIdx = 2;
                    else kIdx = 5;
                    return Pick(set.Kick, kIdx, set.Heavy);
                }

                case FighterAction.AttackLowKick:
                {
                    int kIdx;
                    if (f < profile.Heavy.Startup) kIdx = 3;
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active + 4) kIdx = 4;
                    else if (f < profile.Heavy.TotalFrames - 6) kIdx = 3;
                    else kIdx = 5;
                    return Pick(set.Kick, kIdx, set.Heavy);
                }

                case FighterAction.AttackUppercut:
                {
                    int idx;
                    if (f < 2) idx = 0;
                    else if (f < profile.Uppercut.Startup + 3) idx = 1;
                    else if (f < profile.Uppercut.Startup + profile.Uppercut.Active) idx = 2;
                    else if (!state.IsGrounded) idx = 3;
                    else if (f < profile.Uppercut.TotalFrames - 5) idx = 4;
                    else idx = 5;
                    return Pick(set.JumpHeavy, idx, set.Heavy);
                }

                case FighterAction.AttackSpecial:
                {
                    if (f < profile.Fireball.Startup / 2) return Pick(set.Ultimate, 0, set.Light);
                    if (f < profile.Fireball.Startup) return Pick(set.Ultimate, 1, set.Light);
                    if (f < profile.Fireball.Startup + 5) return Pick(set.Light, 3, set.Ultimate);
                    if (f < profile.Fireball.TotalFrames - 5) return Pick(set.Ultimate, 4, set.Light);
                    return Pick(set.Ultimate, 5, set.Idle);
                }

                case FighterAction.AttackSuper:
                {
                    int idx;
                    if (f < Math.Max(2, profile.Super.Startup / 2)) idx = 0;
                    else if (f < profile.Super.Startup) idx = 1;
                    else if (f < profile.Super.Startup + 4) idx = 2;
                    else if (f < profile.Super.Startup + profile.Super.Active) idx = 3;
                    else if (f < profile.Super.TotalFrames - 7) idx = 4;
                    else idx = 5;
                    return Pick(set.Ultimate, idx, set.Heavy);
                }

                case FighterAction.Blockstun:
                {
                    if (FightInputReader.Has(state.PrevInput, FightInputFlags.Down))
                    {
                        return Pick(set.Block, 2, set.Idle);
                    }
                    int idx;
                    if (f < 4) idx = 4;
                    else if (f < 9) idx = 1;
                    else if (f < 12) idx = 3;
                    else idx = 5;
                    return Pick(set.Block, idx, set.Idle);
                }

                case FighterAction.Hitstun:
                {
                    if (!state.IsGrounded)
                    {
                        return Pick(set.Hit, state.VelY > 0 ? 2 : 3, set.Idle);
                    }
                    return Pick(set.Hit, (state.StunFrames > 14 || f >= 6) ? 1 : 0, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        return Pick(set.Hit, state.VelY > 25 ? 2 : 3, set.Idle);
                    }
                    return Pick(set.Hit, f < 12 ? 4 : 5, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    if (f < 8) return Pick(set.JumpHeavy, 4, set.Idle);
                    if (f < 14) return Pick(set.JumpHeavy, 0, set.Idle);
                    return Pick(set.Block, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (f < 4) return Pick(set.Hit, 1, set.Idle);
                        return Pick(set.Hit, state.VelY > 25 ? 2 : 3, set.Idle);
                    }
                    return Pick(set.Hit, f < 14 ? 4 : 5, set.Idle);
                }

                case FighterAction.Victory:
                {
                    int idx;
                    if (f < 18) idx = 0;
                    else if (f < 36) idx = 1;
                    else if (f < 62) idx = 2;
                    else if (f < 86) idx = 3;
                    else if (f < 108) idx = 4;
                    else idx = 5;
                    return Pick(set.Victory, idx, set.Idle);
                }

                case FighterAction.Taunt:
                {
                    int idx;
                    if (f < 9) idx = 0;
                    else if (f < 19) idx = 1;
                    else if (f < 29) idx = 2;
                    else if (f < 39) idx = 3;
                    else if (f < 47) idx = 4;
                    else idx = 5;
                    return Pick(set.Taunt, idx, set.Idle);
                }

                default:
                    return PickLoop(set.Idle, f / 7);
            }
        }

        private static Sprite PickAttackPhase(Sprite[] frames, int frame, in AttackData data, Sprite[] fallback)
        {
            if (frames == null || frames.Length < 6) return PickLoop(fallback, frame / 6);

            int idx;
            if (frame < data.Startup)
            {
                idx = frame < Math.Max(1, data.Startup / 2) ? 0 : 1;
            }
            else if (frame < data.Startup + data.Active)
            {
                int activeFrame = frame - data.Startup;
                idx = activeFrame < Math.Max(1, data.Active / 2) ? 2 : 3;
            }
            else
            {
                int recFrame = frame - (data.Startup + data.Active);
                idx = recFrame < Math.Max(1, data.Recovery / 2) ? 4 : 5;
            }
            return frames[idx];
        }

        private static Sprite PickLoop(Sprite[] arr, int step)
        {
            if (arr == null || arr.Length == 0) return null;
            return arr[Math.Abs(step) % arr.Length];
        }

        private static Sprite Pick(Sprite[] arr, int index, Sprite[] fallback)
        {
            if (arr != null && arr.Length > 0)
            {
                return arr[Math.Clamp(index, 0, arr.Length - 1)];
            }
            return PickLoop(fallback, index);
        }
    }
}
