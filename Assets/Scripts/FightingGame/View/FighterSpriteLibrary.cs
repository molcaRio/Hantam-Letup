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
        public Sprite[] Block;
        public Sprite[] Hit;
        public Texture2D Portrait;

        public bool IsValid => Idle != null && Idle.Length > 0;
    }

    public static class FighterSpriteLibrary
    {
        private static bool _initialized;
        private static FighterSpriteSet _ryujinSet;

        private static void EnsureLoaded()
        {
            if (_initialized) return;
            _initialized = true;

            var set = new FighterSpriteSet
            {
                Idle = LoadSorted("Sprites/Ryujin/Ryujin_Idle"),
                Light = LoadSorted("Sprites/Ryujin/Ryujin_Light"),
                Heavy = LoadSorted("Sprites/Ryujin/Ryujin_Heavy"),
                Block = LoadSorted("Sprites/Ryujin/Ryujin_Block"),
                Hit = LoadSorted("Sprites/Ryujin/Ryujin_Hit"),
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
                    // Dynamic stride cycling anticipation/dash/stance frames with slight forward lean
                    int step = (f / 6) % 4;
                    extraTiltDeg = -4f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.05f : 0f;
                    if (step == 0) return Pick(set.Light, 0, set.Idle);
                    if (step == 1) return Pick(set.Light, 1, set.Idle);
                    if (step == 2) return Pick(set.Idle, 2, set.Idle);
                    return Pick(set.Heavy, 1, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    int step = (f / 7) % 4;
                    extraTiltDeg = 3f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.03f : 0f;
                    if (step == 0) return Pick(set.Block, 0, set.Idle);
                    if (step == 1) return Pick(set.Idle, 4, set.Idle);
                    if (step == 2) return Pick(set.Block, 1, set.Idle);
                    return Pick(set.Idle, 1, set.Idle);
                }

                case FighterAction.Crouch:
                    return Pick(set.Block, 3, set.Idle);

                case FighterAction.Jump:
                    if (state.VelY > 60)
                    {
                        extraTiltDeg = -6f;
                        return Pick(set.Light, 1, set.Idle);
                    }
                    return Pick(set.Idle, 1, set.Idle);

                case FighterAction.AttackLight:
                    return PickAttackPhase(set.Light, f, in profile.Light, set.Idle);

                case FighterAction.AttackHeavy:
                    return PickAttackPhase(set.Heavy, f, in profile.Heavy, set.Idle);

                case FighterAction.AttackUppercut:
                {
                    int idx;
                    if (f < profile.Uppercut.Startup) idx = f < 2 ? 0 : 1;
                    else if (f < profile.Uppercut.Startup + profile.Uppercut.Active) idx = 2;
                    else if (f < profile.Uppercut.TotalFrames - 6) idx = 4;
                    else idx = 5;
                    return Pick(set.Heavy, idx, set.Idle);
                }

                case FighterAction.AttackSpecial:
                {
                    int idx;
                    if (f < profile.Fireball.Startup / 2) idx = 0;
                    else if (f < profile.Fireball.Startup) idx = 1;
                    else if (f < profile.Fireball.Startup + 4) idx = 2;
                    else if (f < profile.Fireball.Startup + 9) idx = 3;
                    else if (f < profile.Fireball.TotalFrames - 4) idx = 4;
                    else idx = 5;
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackSuper:
                {
                    int idx;
                    if (f < profile.Super.Startup) idx = 0;
                    else if (f < profile.Super.Startup + 4) idx = 2;
                    else if (f < profile.Super.Startup + profile.Super.Active) idx = 3;
                    else if (f < profile.Super.TotalFrames - 5) idx = 4;
                    else idx = 5;
                    return Pick(set.Heavy, idx, set.Idle);
                }

                case FighterAction.Blockstun:
                {
                    int idx = f < 3 ? 2 : (f < 7 ? 1 : 4);
                    return Pick(set.Block, idx, set.Idle);
                }

                case FighterAction.Hitstun:
                {
                    if (!state.IsGrounded)
                    {
                        return Pick(set.Hit, state.VelY > 0 ? 1 : 2, set.Idle);
                    }
                    return Pick(set.Hit, f < 6 ? 0 : 1, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    // Airborne knockback -> Falling -> Ground Impact -> Knocked Down
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        return Pick(set.Hit, state.VelY > 30 ? 1 : 2, set.Idle);
                    }
                    // Landed on floor: first 12 frames Ground Impact (04), then Knocked Down (05)
                    return Pick(set.Hit, f < 12 ? 3 : 4, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    // Getting Up (06) -> smooth stand into Idle
                    return f < 14 ? Pick(set.Hit, 5, set.Idle) : Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    // Dramatic K.O.: Hit Impact (01) -> Airborne Knockback (02) -> Falling (03) -> Ground Impact (04) -> Knocked Out flat (05)
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (f < 4) return Pick(set.Hit, 0, set.Idle);
                        return Pick(set.Hit, state.VelY > 25 ? 1 : 2, set.Idle);
                    }
                    return Pick(set.Hit, f < 14 ? 3 : 4, set.Idle);
                }

                case FighterAction.Victory:
                    return (f / 18) % 2 == 0 ? Pick(set.Heavy, 2, set.Idle) : Pick(set.Idle, 0, set.Idle);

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
