using System;
using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public class FighterSpriteSet
    {
        public Sprite[] Idle;
        public Sprite[] Light;
        public Sprite[] Heavy;
        public Sprite[] Kick;       // 05_high_low_kick_sheet (0-2 High Kick, 3-4 Low Sweep, 5 Stance)
        public Sprite[] Block;      // 04_defense_blocking_sheet (0 Ready, 1 High Guard, 2 Low Guard, 3 Parry, 4 Guard Impact, 5 Recovery)
        public Sprite[] Hit;        // 06_hit_reaction_fall_sheet (0 Light Hit, 1 Heavy Hit, 2 Launched, 3 Tumbling, 4 Ground Impact, 5 Downed/KO)
        public Sprite[] Victory;    // 07_victory_pose_sheet (0 Relief, 1 Collar, 2 Fist, 3 V-Sign, 4 Pocket, 5 Thumbs-Up)
        public Sprite[] JumpHeavy;  // 08_jumping_heavy_attack_sheet (0 Crouch Prep, 1 High Leap, 2 Apex, 3 Diving Strike, 4 Heavy Landing, 5 Stance)
        public Sprite[] Ultimate;   // 09_ultimate_charged_fist_sheet (0 Charge, 1 Max Charge, 2 Rocket Dash, 3 Ultimate Impact, 4 Discharge, 5 Reset)
        public Sprite[] Taunt;      // 10_taunt_provoke_sheet (0 Beckon, 1 Laugh, 2 Chest Tap, 3 Wave, 4 Collar, 5 Guard)
        public Texture2D Portrait;

        public bool IsValid => Idle != null && Idle.Length > 0;
    }

    public static class FighterSpriteLibrary
    {
        private static bool _initialized;
        private static FighterSpriteSet _ryujinSet;

        public static void Reload()
        {
            _initialized = false;
            _ryujinSet = null;
            EnsureLoaded();
        }

        private static void EnsureLoaded()
        {
            if (_initialized) return;
            _initialized = true;

            var set = new FighterSpriteSet
            {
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

            if (set.IsValid)
            {
                _ryujinSet = set;
            }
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
            return null;
        }

        public static Texture2D GetPortrait(int characterId)
        {
            var set = GetSet(characterId);
            return set != null ? set.Portrait : null;
        }

        public static Sprite ResolveFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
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
                    // 03: Crouching Block / Low Guard stance from v2 defense sheet
                    return Pick(set.Block, 2, set.Idle);

                case FighterAction.Jump:
                {
                    // 08_jumping_heavy_attack_sheet: 01 Crouch Prep -> 02 High Leap -> 03 Apex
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
                    // 03_light_attack_vertical: 6-frame Forward Lunge Punch
                    return PickAttackPhase(set.Light, f, in profile.Light, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    if (!state.IsGrounded)
                    {
                        // 08_jumping_heavy_attack_sheet: High Leap -> Apex Wind-up -> Diving Heavy Strike -> Heavy Landing
                        int idx;
                        if (f < profile.Heavy.Startup / 2) idx = 1;
                        else if (f < profile.Heavy.Startup) idx = 2;
                        else if (f < profile.Heavy.Startup + profile.Heavy.Active + 4) idx = 3;
                        else idx = 4;
                        return Pick(set.JumpHeavy, idx, set.Kick);
                    }
                    // 05_high_low_kick_sheet (High Kick: 01 Wind-up -> 02 Head Height Impact -> 03 Recovery -> 06 Stance)
                    int kIdx;
                    if (f < profile.Heavy.Startup) kIdx = 0;
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active + 3) kIdx = 1;
                    else if (f < profile.Heavy.TotalFrames - 5) kIdx = 2;
                    else kIdx = 5;
                    return Pick(set.Kick, kIdx, set.Heavy);
                }

                case FighterAction.AttackLowKick:
                {
                    // 05_high_low_kick_sheet (Low Sweep: 04 Crouching Prep -> 05 Shin Level Sweep -> 04 -> 06 Stance)
                    int kIdx;
                    if (f < profile.Heavy.Startup) kIdx = 3;
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active + 4) kIdx = 4;
                    else if (f < profile.Heavy.TotalFrames - 6) kIdx = 3;
                    else kIdx = 5;
                    return Pick(set.Kick, kIdx, set.Heavy);
                }

                case FighterAction.AttackUppercut:
                {
                    // 08_jumping_heavy_attack_sheet: Crouch Prep -> High Leap -> Apex Charge -> Strike -> Heavy Landing Crash -> Stance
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
                    // Energy Fireball cast: Charge Start (Ultimate 01) -> Thrust (Light 03) -> Energy Discharge (Ultimate 05) -> Cooldown (Ultimate 06)
                    if (f < profile.Fireball.Startup / 2) return Pick(set.Ultimate, 0, set.Light);
                    if (f < profile.Fireball.Startup) return Pick(set.Ultimate, 1, set.Light);
                    if (f < profile.Fireball.Startup + 5) return Pick(set.Light, 3, set.Ultimate);
                    if (f < profile.Fireball.TotalFrames - 5) return Pick(set.Ultimate, 4, set.Light);
                    return Pick(set.Ultimate, 5, set.Idle);
                }

                case FighterAction.AttackSuper:
                {
                    // 09_ultimate_charged_fist_sheet: FULL 6-frame Ultimate Charged Fist sequence!
                    int idx;
                    if (f < Math.Max(2, profile.Super.Startup / 2)) idx = 0;          // 01 Charge Start
                    else if (f < profile.Super.Startup) idx = 1;                       // 02 Maximum Charge
                    else if (f < profile.Super.Startup + 4) idx = 2;                   // 03 Explosive Dash (Rocket Lunge)
                    else if (f < profile.Super.Startup + profile.Super.Active) idx = 3;// 04 Ultimate Impact (Charged Fist Strike!)
                    else if (f < profile.Super.TotalFrames - 7) idx = 4;               // 05 Burst Follow-Through
                    else idx = 5;                                                      // 06 Cooldown & Reset
                    return Pick(set.Ultimate, idx, set.Heavy);
                }

                case FighterAction.Blockstun:
                {
                    // 04_defense_blocking_sheet: Crouching Low Guard (03) if holding Down; else Guard Impact (05) -> High Guard (02) -> Parry (04) -> Recovery (06)
                    if (FightInputReader.Has(state.PrevInput, FightInputFlags.Down))
                    {
                        return Pick(set.Block, 2, set.Idle);
                    }
                    int idx;
                    if (f < 4) idx = 4;       // 05 Guard Impact (Heavy Block)
                    else if (f < 9) idx = 1;  // 02 Standing Block (High Guard)
                    else if (f < 12) idx = 3; // 04 Parry / Deflect
                    else idx = 5;             // 06 Recovery / Reset
                    return Pick(set.Block, idx, set.Idle);
                }

                case FighterAction.Hitstun:
                {
                    // 06_hit_reaction_fall_sheet: 01 Light Hit, 02 Heavy Hit, 03 Launched, 04 Tumbling
                    if (!state.IsGrounded)
                    {
                        return Pick(set.Hit, state.VelY > 0 ? 2 : 3, set.Idle);
                    }
                    return Pick(set.Hit, (state.StunFrames > 14 || f >= 6) ? 1 : 0, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    // 06_hit_reaction_fall_sheet: Launched (03) -> Tumbling Fall (04) -> Ground Impact (05) -> Downed (06)
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        return Pick(set.Hit, state.VelY > 25 ? 2 : 3, set.Idle);
                    }
                    return Pick(set.Hit, f < 12 ? 4 : 5, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    // 3-stage Getting Up: Kneeling hand-push off floor (JumpHeavy 05) -> Low crouch rise (JumpHeavy 01) -> Combat Ready (Block 01)
                    if (f < 8) return Pick(set.JumpHeavy, 4, set.Idle);
                    if (f < 14) return Pick(set.JumpHeavy, 0, set.Idle);
                    return Pick(set.Block, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    // Dramatic K.O.: Heavy Hit (02) -> Launched (03) -> Tumbling Fall (04) -> Ground Impact (05) -> Downed/KO flat (06)
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (f < 4) return Pick(set.Hit, 1, set.Idle);
                        return Pick(set.Hit, state.VelY > 25 ? 2 : 3, set.Idle);
                    }
                    return Pick(set.Hit, f < 14 ? 4 : 5, set.Idle);
                }

                case FighterAction.Victory:
                {
                    // 07_victory_pose_sheet: 01 Relief -> 02 Collar -> 03 Triumphant Fist -> 04 V-Sign -> 05 Pocket -> 06 Thumbs-Up Hold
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
                    // 10_taunt_provoke_sheet: 01 Beckon -> 02 Laugh -> 03 Chest Tap -> 04 Wave -> 05 Collar -> 06 Smug Guard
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
