using System;
using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public enum FighterSpriteStyle
    {
        Ryujin = 0,
        Kumiko = 2
    }

    public class FighterSpriteSet
    {
        public FighterSpriteStyle Style;
        public Sprite[] Idle;
        public Sprite[] Light;      // Ryujin: Light Attack (6f) | Kumiko: Normal Garuda Strike (5f)
        public Sprite[] Heavy;      // Ryujin: Heavy backup (6f) | Kumiko: Heavy Garuda Triple Slash (6f)
        public Sprite[] Kick;       // Ryujin: High/Low Kick (6f) | Kumiko: Garuda Air Strike (6f)
        public Sprite[] Block;      // Ryujin: Defense & Blocking (6f) | Kumiko: Defend Garuda Shield (5f)
        public Sprite[] Hit;        // Ryujin: Hit Reaction & Fall (6f) | Kumiko: optional
        public Sprite[] Victory;    // Ryujin: Victory Pose (6f) | Kumiko: Victory Garuda Flourish (6f)
        public Sprite[] JumpHeavy;  // Ryujin: Jumping Heavy (6f)
        public Sprite[] Ultimate;   // Ryujin: Charged Fist (6f) | Kumiko: Garuda Talon Strike (6f)
        public Sprite[] Taunt;      // Ryujin: Taunt & Provoke (6f)
        public Texture2D Portrait;

        public bool IsValid => Idle != null && Idle.Length > 0;
    }

    public static class FighterSpriteLibrary
    {
        private static bool _initialized;
        private static FighterSpriteSet _ryujinSet;
        private static FighterSpriteSet _kumikoSet;

        public static void Reload()
        {
            _initialized = false;
            _ryujinSet = null;
            _kumikoSet = null;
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
        }

        private static Sprite[] LoadSorted(string resourcePath)
        {
            var sprites = Resources.LoadAll<Sprite>(resourcePath);
            if (sprites != null && sprites.Length > 1)
            {
                Array.Sort(sprites, (a, b) => string.CompareOrdinal(a.name, b.name));
            }
            return sprites;
        }

        public static FighterSpriteSet GetSet(int characterId)
        {
            EnsureLoaded();
            if (characterId == 0) return _ryujinSet;
            if (characterId == 2) return _kumikoSet;
            return null;
        }

        public static Texture2D GetPortrait(int characterId)
        {
            var set = GetSet(characterId);
            return set != null ? set.Portrait : null;
        }

        public static Sprite ResolveFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            if (set.Style == FighterSpriteStyle.Kumiko)
            {
                return ResolveKumikoFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            return ResolveRyujinFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
        }

        private static Sprite ResolveKumikoFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);

            switch (state.Action)
            {
                case FighterAction.Idle:
                    // 07_Idle_Sheet: Neutral -> Breath In -> Adjust Glasses -> Breath Out -> Weight Shift -> Return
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
                    // 06_Kick_Sheet frame 5 (Impact & Landing kneeling pose)
                    return Pick(set.Kick, 4, set.Idle);

                case FighterAction.Jump:
                {
                    // 06_Kick_Sheet: Summon & Leap (idx 1) -> Garuda Ride (idx 2)!
                    if (state.VelY > 70) return Pick(set.Kick, 1, set.Idle);
                    return Pick(set.Kick, 2, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    if (!state.IsGrounded)
                    {
                        int airIdx = f < profile.Light.Startup ? 2 : 3; // Garuda Ride -> Aerial Kick
                        return Pick(set.Kick, airIdx, set.Light);
                    }
                    // 03_Normal_Attack_Sheet_Garuda_Strike (5 frames: 0 Idle, 1 Wind-up, 2 Garuda Strike, 3 Follow-through, 4 Recovery)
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
                        // 06_Kick_Sheet: Garuda Air Strike!
                        int aIdx;
                        if (f < profile.Heavy.Startup / 2) aIdx = 1;
                        else if (f < profile.Heavy.Startup) aIdx = 2;
                        else if (f < profile.Heavy.Startup + profile.Heavy.Active + 4) aIdx = 3;
                        else aIdx = 4;
                        return Pick(set.Kick, aIdx, set.Heavy);
                    }
                    // 05_Heavy_Attack_Sheet_Garuda_Triple_Slash (6 frames: 0 Idle, 1 Charge, 2 Slash 1, 3 Slash 2, 4 Slash 3, 5 Recovery)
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
                    // Low Garuda Sweep: Impact & Landing crouch prep (4) -> Low Aerial Kick (3) -> Ground Crash (4) -> Recovery (5)
                    int kIdx;
                    if (f < profile.Heavy.Startup) { kIdx = 4; }
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active + 4) { kIdx = 3; extraTiltDeg = -10f; extraOffsetY = -0.10f; }
                    else if (f < profile.Heavy.TotalFrames - 6) { kIdx = 4; }
                    else { kIdx = 5; }
                    return Pick(set.Kick, kIdx, set.Heavy);
                }

                case FighterAction.AttackSpecial:
                {
                    // Garuda Strike Fireball cast (03_Normal_Attack_Sheet_Garuda_Strike)
                    int sIdx;
                    if (f < profile.Fireball.Startup / 2) sIdx = 1;
                    else if (f < profile.Fireball.Startup + 6) sIdx = 2;
                    else if (f < profile.Fireball.TotalFrames - 5) sIdx = 3;
                    else sIdx = 4;
                    return Pick(set.Light, sIdx, set.Idle);
                }

                case FighterAction.AttackUppercut:
                {
                    // Garuda Air Strike Rising Anti-Air (06_Kick_Sheet: Summon & Leap -> Garuda Ride -> Aerial Kick -> Landing -> Recovery)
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
                    // 09_Ultimate_Sheet_Garuda_Talon_Strike (6 frames: 0 Cast, 1 Portal, 2 Left Claw, 3 Right Claw, 4 Dual Talon Crush, 5 Recovery)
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
                    // 04_Defend_Sheet_Garuda_Shield (5 frames: 0 Idle, 1 Anticipation, 2 Garuda Shield Guard, 3 Dissipate, 4 Recovery)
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
                    // Ground Impact bounce -> Knocked Down flat on floor
                    float bounce = f < 8 ? Mathf.Sin(f * 0.45f) * 0.12f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.24f + bounce;
                    return Pick(set.Block, 1, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    // Kneeling hand-on-ground push-up (06_Kick_Sheet frame 5!) -> Stand into Idle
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
                    // 08_Victory_Sheet: 0 Calm -> 1 Raise Book -> 2 Garuda Flourish -> 3 Victory Pose -> 4 Proud Nod -> 5 Hold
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
                    // Teacher Provoke: Adjust Glasses (Idle 2) -> Raise Book (Victory 1) -> Garuda Flourish (Victory 2) -> Proud Nod (Victory 4)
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
