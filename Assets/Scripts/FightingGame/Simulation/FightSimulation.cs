using System;

namespace FightingGame.Simulation
{
    public struct AttackData
    {
        public int Startup;
        public int Active;
        public int Recovery;
        public int Damage;
        public int ChipDamage;
        public int Hitstun;
        public int Blockstun;
        public int Hitstop;
        public int Pushback;
        public int ReachX;
        public int OffsetY;
        public int HalfW;
        public int HalfH;
        public bool StunsInsteadOfLaunch;

        public int TotalFrames => Startup + Active + Recovery;
        public bool IsActive(int frame) => frame >= Startup && frame < Startup + Active;
    }

    public static class FightSimulation
    {
        public const int STAGE_HALF_WIDTH = 7200;
        public const int GRAVITY = 22;
        public const int GROUND_FRICTION = 26;
        public const int PUSHBOX_HALF_W = 460;
        public const int PROJECTILE_HALF_W = 340;
        public const int PROJECTILE_HALF_H = 250;
        public const int ROUNDS_TO_WIN = 2;
        public const int PATRIOT_ID = 0;
        public const int PRINCIPAL_ID = 1;
        public const int KUMIKO_ID = 2;
        public const int AISYAH_ID = 3;
        public const int MATH_TEACHER_ID = 4;
        public const int NERD_GUY_ID = 5;
        public const int GUITARIST_BRO_ID = 6;
        public const int FIRST_AID_ID = 7;
        public const int DANCE_MACHINE_ID = FighterRoster.DANCE_MACHINE_ID;

        // Deterministic First Aid (Id=7) Tusuk Ganda (2-hit Syringe) & Self Heal (1.25s = 75f) constants
        public const int FIRST_AID_JAB1_START = 4;
        public const int FIRST_AID_JAB1_END = 8;
        public const int FIRST_AID_JAB2_START = 11;
        public const int FIRST_AID_JAB2_END = 15;
        public const int FIRST_AID_HEAL_DURATION = 75;
        public const int FIRST_AID_HEAL_TICK_AMOUNT = 50;

        // Deterministic 3-dive Garuda Nusantara Ultimate windows for Kumiko (Pancasila Teacher)
        public const int KUMIKO_DIVE1_START = 8;
        public const int KUMIKO_DIVE1_END = 18;
        public const int KUMIKO_DIVE2_START = 22;
        public const int KUMIKO_DIVE2_END = 32;
        public const int KUMIKO_DIVE3_START = 36;
        public const int KUMIKO_DIVE3_END = 50;

        // Deterministic 4-loop Stationery Storm Ultimate windows for Nerd Guy (Id=5)
        public const int NERD_WAVE1_START = 8;
        public const int NERD_WAVE1_END = 18;
        public const int NERD_WAVE2_START = 22;
        public const int NERD_WAVE2_END = 32;
        public const int NERD_WAVE3_START = 36;
        public const int NERD_WAVE3_END = 46;
        public const int NERD_WAVE4_START = 50;
        public const int NERD_WAVE4_END = 62;

        // Deterministic 3-lash Tasbih Zamrud Ultimate & Healing Prayer constants for Aisyah
        public const int AISYAH_LASH1_START = 10;
        public const int AISYAH_LASH1_END = 18;
        public const int AISYAH_LASH2_START = 26;
        public const int AISYAH_LASH2_END = 34;
        public const int AISYAH_LASH3_START = 42;
        public const int AISYAH_LASH3_END = 52;
        public const int AISYAH_PRAY_TICK_FRAMES = 30;  // 0.5s @ 60fps -> +30 HP (60 HP/s = 6% max HP/s)
        public const int AISYAH_PRAY_HEAL_AMOUNT = 30;

        public static void Step(ref FightGameState state, long p1Input, long p2Input)
        {
            state.FrameNumber++;

            if (state.HitSparkFrames > 0) state.HitSparkFrames--;
            if (state.P1.ComboDisplayTimer > 0) state.P1.ComboDisplayTimer--;
            if (state.P2.ComboDisplayTimer > 0) state.P2.ComboDisplayTimer--;

            if (state.RoundOverFrames > 0)
            {
                state.RoundOverFrames--;
                // Keep stepping KO physics & animations during the round-over slow-down!
                if (state.HitstopFrames > 0)
                {
                    state.HitstopFrames--;
                }
                else
                {
                    UpdateRoundOverFighter(ref state, ref state.P1);
                    UpdateRoundOverFighter(ref state, ref state.P2);
                    ResolvePushboxes(ref state.P1, ref state.P2);
                }

                if (state.RoundOverFrames == 0)
                {
                    if (state.MatchWinner >= 0)
                    {
                        state = FightGameState.CreateInitial(state.P1.CharacterId, state.P2.CharacterId, 1, 0, 0, 0, 0);
                    }
                    else
                    {
                        state = FightGameState.CreateInitial(
                            state.P1.CharacterId,
                            state.P2.CharacterId,
                            state.RoundNumber + 1,
                            state.P1.RoundsWon,
                            state.P2.RoundsWon,
                            state.P1.SuperMeter,
                            state.P2.SuperMeter);
                    }
                }
                return;
            }

            if (state.SuperFlashFrames > 0)
            {
                state.SuperFlashFrames--;
                if (state.SuperFlashFrames == 0) state.SuperFlashOwner = -1;
                state.P1.MotionBuffer.Push(p1Input, state.P1.Facing);
                state.P2.MotionBuffer.Push(p2Input, state.P2.Facing);
                state.P1.PrevInput = p1Input;
                state.P2.PrevInput = p2Input;
                return;
            }

            if (state.HitstopFrames > 0)
            {
                state.HitstopFrames--;
                state.P1.MotionBuffer.Push(p1Input, state.P1.Facing);
                state.P2.MotionBuffer.Push(p2Input, state.P2.Facing);
                // Keep PrevInput frozen during Hitstop so buttons pressed during hitstop trigger cleanly on exit
                return;
            }

            if (state.RoundTimerFrames > 0)
            {
                state.RoundTimerFrames--;
            }

            UpdateFacing(ref state.P1, in state.P2);
            UpdateFacing(ref state.P2, in state.P1);

            state.P1.MotionBuffer.Push(p1Input, state.P1.Facing);
            state.P2.MotionBuffer.Push(p2Input, state.P2.Facing);

            UpdateFighter(ref state, 0, ref state.P1, p1Input);
            UpdateFighter(ref state, 1, ref state.P2, p2Input);

            ResolvePushboxes(ref state.P1, ref state.P2);

            UpdateProjectile(ref state.P1.Projectile);
            UpdateProjectile(ref state.P2.Projectile);

            ResolveMeleeHit(ref state, ref state.P1, ref state.P2, p2Input);
            ResolveMeleeHit(ref state, ref state.P2, ref state.P1, p1Input);

            ResolveProjectileClash(ref state.P1.Projectile, ref state.P2.Projectile);
            ResolveProjectileHit(ref state, ref state.P1, ref state.P2, p2Input);
            ResolveProjectileHit(ref state, ref state.P2, ref state.P1, p1Input);

            CheckRoundEnd(ref state);

            state.P1.PrevInput = p1Input;
            state.P2.PrevInput = p2Input;
        }

        public static FixBox GetHurtbox(in FighterState f)
        {
            ref readonly var p = ref FighterRoster.Get(f.CharacterId);
            bool crouching = f.Action == FighterAction.Crouch || f.Action == FighterAction.AttackLowKick;
            int baseHalfH = crouching ? 650 : 950;
            int halfH = (baseHalfH * p.BodyHeightScale) / 1000;
            int halfW = (480 * p.BodyWidthScale) / 1000;
            return new FixBox
            {
                CenterX = f.PosX,
                CenterY = f.PosY + halfH,
                HalfW = halfW,
                HalfH = halfH
            };
        }

        public static bool TryGetActiveHitbox(in FighterState f, out FixBox box, out AttackData data)
        {
            ref readonly var profile = ref FighterRoster.Get(f.CharacterId);
            switch (f.Action)
            {
                case FighterAction.AttackSpecial when f.CharacterId == FighterRoster.DANCE_MACHINE_ID:
                    data = profile.Fireball; break;
                case FighterAction.AttackLight:    data = profile.Light; break;
                case FighterAction.AttackHeavy:    data = profile.Heavy; break;
                case FighterAction.AttackLowKick:
                    data = profile.Heavy;
                    data.OffsetY = 380;
                    data.HalfH = 240;
                    data.Damage = (profile.Heavy.Damage * 85) / 100;
                    break;
                case FighterAction.AttackUppercut: data = profile.Uppercut; break;
                case FighterAction.AttackSuper:    data = profile.Super; break;
                default:
                    box = default;
                    data = default;
                    return false;
            }

            if (!data.IsActive(f.ActionFrame))
            {
                box = default;
                return false;
            }

            if (f.CharacterId == DANCE_MACHINE_ID && f.Action == FighterAction.AttackSuper)
            {
                int beat = f.ActionFrame - data.Startup;
                if (beat % 9 >= 4)
                {
                    box = default;
                    return false;
                }
                if (beat < 27)
                {
                    data.StunsInsteadOfLaunch = true;
                    data.Pushback = 0;
                }
                else
                {
                    data.StunsInsteadOfLaunch = false;
                    data.Hitstop = 11;
                }
            }

            // Aisyah (Tasbih Guardian) 3-lash Giant Tasbih Zamrud Ultimate hit windows
            if (f.CharacterId == AISYAH_ID && f.Action == FighterAction.AttackSuper)
            {
                bool inLash1 = f.ActionFrame >= AISYAH_LASH1_START && f.ActionFrame <= AISYAH_LASH1_END;
                bool inLash2 = f.ActionFrame >= AISYAH_LASH2_START && f.ActionFrame <= AISYAH_LASH2_END;
                bool inLash3 = f.ActionFrame >= AISYAH_LASH3_START && f.ActionFrame <= AISYAH_LASH3_END;
                if (!inLash1 && !inLash2 && !inLash3)
                {
                    box = default;
                    return false;
                }

                if (!inLash3)
                {
                    data.Pushback = 70;
                    data.Hitstop = 6;
                    data.Hitstun = 28;
                }
                else
                {
                    data.Damage = 125;
                    data.Pushback = 360;
                    data.Hitstop = 12;
                }

                box = new FixBox
                {
                    CenterX = f.PosX + f.Facing * data.ReachX,
                    CenterY = f.PosY + data.OffsetY,
                    HalfW = data.HalfW,
                    HalfH = data.HalfH
                };
                return true;
            }

            // Kumiko (Pancasila Teacher) signature moving/multi-hit hologram attack hitboxes
            // (AttackLight is a crisp melee Bintang burst using profile.Light directly;
            //  AttackSpecial summons the ranged Rantai projectile via ProjectileState)
            if (f.CharacterId == KUMIKO_ID)
            {
                if (f.Action == FighterAction.AttackHeavy && f.IsGrounded)
                {
                    // Red Hologram Banteng emerging from BEHIND Kumiko (-1.55u) and charging forward (+4.45u)
                    int t = f.ActionFrame - data.Startup;
                    int bullDist = -1550 + t * 350;
                    box = new FixBox
                    {
                        CenterX = f.PosX + f.Facing * bullDist,
                        CenterY = f.PosY + data.OffsetY,
                        HalfW = data.HalfW,
                        HalfH = data.HalfH
                    };
                    return true;
                }

                if (f.Action == FighterAction.AttackSuper)
                {
                    // Golden Hologram Garuda Nusantara diving 3 separate times!
                    bool inDive1 = f.ActionFrame >= KUMIKO_DIVE1_START && f.ActionFrame <= KUMIKO_DIVE1_END;
                    bool inDive2 = f.ActionFrame >= KUMIKO_DIVE2_START && f.ActionFrame <= KUMIKO_DIVE2_END;
                    bool inDive3 = f.ActionFrame >= KUMIKO_DIVE3_START && f.ActionFrame <= KUMIKO_DIVE3_END;
                    if (!inDive1 && !inDive2 && !inDive3)
                    {
                        box = default;
                        return false;
                    }

                    // Keep opponent in combo for dives 1 & 2; huge launch on climactic dive 3!
                    if (!inDive3)
                    {
                        data.Pushback = 85;
                        data.Hitstop = 6;
                    }
                    else
                    {
                        data.Pushback = 360;
                        data.Hitstop = 12;
                    }
                }
            }

            // Nerd Guy (Id=5): Ultimate — Stationery Storm throws all backpack tools in 4 consecutive loops!
            if (f.CharacterId == NERD_GUY_ID && f.Action == FighterAction.AttackSuper)
            {
                bool inW1 = f.ActionFrame >= NERD_WAVE1_START && f.ActionFrame <= NERD_WAVE1_END;
                bool inW2 = f.ActionFrame >= NERD_WAVE2_START && f.ActionFrame <= NERD_WAVE2_END;
                bool inW3 = f.ActionFrame >= NERD_WAVE3_START && f.ActionFrame <= NERD_WAVE3_END;
                bool inW4 = f.ActionFrame >= NERD_WAVE4_START && f.ActionFrame <= NERD_WAVE4_END;
                if (!inW1 && !inW2 && !inW3 && !inW4)
                {
                    box = default;
                    return false;
                }

                // Waves 1..3 keep enemy trapped in rapid stationery barrage; Wave 4 delivers climactic knockback!
                if (!inW4)
                {
                    data.Pushback = 70;
                    data.Hitstop = 4;
                }
                else
                {
                    data.Pushback = 380;
                    data.Hitstop = 11;
                }
            }

            // Math Teacher (Id=4) ranged chalk throws (~2x Patriot reach) & hurled spinning Pythagoras chalkboard Ultimate
            if (f.CharacterId == MATH_TEACHER_ID)
            {
                if (f.Action == FighterAction.AttackLight)
                {
                    // J — Chalk Throw: fast flying chalk traveling +1.20u -> +3.60u
                    int t = f.ActionFrame - data.Startup;
                    int chalkDist = 1200 + t * 265;
                    box = new FixBox
                    {
                        CenterX = f.PosX + f.Facing * chalkDist,
                        CenterY = f.PosY + data.OffsetY,
                        HalfW = data.HalfW,
                        HalfH = data.HalfH
                    };
                    return true;
                }

                if (f.Action == FighterAction.AttackHeavy && f.IsGrounded)
                {
                    // K — Heavy Chalk: farther flying chalk traveling +1.35u -> +4.55u
                    int t = f.ActionFrame - data.Startup;
                    int chalkDist = 1350 + t * 245;
                    box = new FixBox
                    {
                        CenterX = f.PosX + f.Facing * chalkDist,
                        CenterY = f.PosY + data.OffsetY,
                        HalfW = data.HalfW,
                        HalfH = data.HalfH
                    };
                    return true;
                }

                if (f.Action == FighterAction.AttackSuper)
                {
                    // UJIAN AKHIR: spinning Pythagoras chalkboard hurled across the arena (+1.20u -> +5.20u)
                    int t = f.ActionFrame - data.Startup;
                    int boardDist = 1200 + t * 235;
                    box = new FixBox
                    {
                        CenterX = f.PosX + f.Facing * boardDist,
                        CenterY = f.PosY + data.OffsetY,
                        HalfW = data.HalfW,
                        HalfH = data.HalfH
                    };
                    return true;
                }
            }

            // First Aid (Id=7): Tusuk Ganda (2-hit rapid cyan syringe jabs) & AMBULANCE RUSH charging across arena!
            if (f.CharacterId == FIRST_AID_ID)
            {
                if (f.Action == FighterAction.AttackLight)
                {
                    bool inJab1 = f.ActionFrame >= FIRST_AID_JAB1_START && f.ActionFrame <= FIRST_AID_JAB1_END;
                    bool inJab2 = f.ActionFrame >= FIRST_AID_JAB2_START && f.ActionFrame <= FIRST_AID_JAB2_END;
                    if (!inJab1 && !inJab2)
                    {
                        box = default;
                        return false;
                    }

                    int reach = inJab1 ? data.ReachX : data.ReachX + 120;
                    if (inJab1)
                    {
                        data.Pushback = 50;
                        data.Hitstop = 3;
                        data.Hitstun = 18;
                    }
                    else
                    {
                        data.Pushback = 135;
                        data.Hitstop = 5;
                    }

                    box = new FixBox
                    {
                        CenterX = f.PosX + f.Facing * reach,
                        CenterY = f.PosY + data.OffsetY,
                        HalfW = data.HalfW,
                        HalfH = data.HalfH
                    };
                    return true;
                }

                if (f.Action == FighterAction.AttackSuper)
                {
                    // AMBULANCE RUSH: speeding emergency ambulance charging from behind (-2.6u -> +5.45u)
                    int t = f.ActionFrame - data.Startup;
                    int ambDist = -2600 + t * 350;
                    box = new FixBox
                    {
                        CenterX = f.PosX + f.Facing * ambDist,
                        CenterY = f.PosY + data.OffsetY,
                        HalfW = data.HalfW,
                        HalfH = data.HalfH
                    };
                    return true;
                }
            }

            box = new FixBox
            {
                CenterX = f.PosX + f.Facing * data.ReachX,
                CenterY = f.PosY + data.OffsetY,
                HalfW = data.HalfW,
                HalfH = data.HalfH
            };
            return true;
        }

        public static FixBox GetProjectileBox(in ProjectileState proj)
        {
            int hw = proj.HalfW > 0 ? proj.HalfW : PROJECTILE_HALF_W;
            int hh = proj.HalfH > 0 ? proj.HalfH : PROJECTILE_HALF_H;
            return new FixBox
            {
                CenterX = proj.PosX,
                CenterY = proj.PosY,
                HalfW = hw,
                HalfH = hh
            };
        }

        private static void UpdateFacing(ref FighterState self, in FighterState opponent)
        {
            if (!self.IsGrounded) return;
            if (IsCommittedAction(self.Action)) return;

            if (opponent.PosX > self.PosX) self.Facing = 1;
            else if (opponent.PosX < self.PosX) self.Facing = -1;
        }

        private static void UpdateFighter(ref FightGameState state, int playerIdx, ref FighterState f, long input)
        {
            ref readonly var profile = ref FighterRoster.Get(f.CharacterId);
            f.ActionFrame++;
            if (f.InvincibleFrames > 0) f.InvincibleFrames--;

            if (f.Action == FighterAction.Hitstun || f.Action == FighterAction.Blockstun)
            {
                f.StunFrames--;
                ApplyPhysics(ref f);
                if (f.StunFrames <= 0 && f.IsGrounded)
                {
                    f.Action = FighterAction.Idle;
                    f.ActionFrame = 0;
                    f.ComboTakenCount = 0;
                }
                return;
            }

            if (f.Action == FighterAction.Knockdown)
            {
                ApplyPhysics(ref f);
                if (f.IsGrounded)
                {
                    if (f.StunFrames == 0)
                    {
                        // Just impacted the ground! Start Ground Impact -> Knocked Down sequence
                        f.StunFrames = 28; // 12f Ground Impact + 16f Knocked Down
                        f.ActionFrame = 0;
                        f.InvincibleFrames = 28;
                        TriggerGroundImpactDust(ref state, f.PosX);
                    }
                    else
                    {
                        f.StunFrames--;
                        if (f.StunFrames <= 0)
                        {
                            // Transition to Getting Up (Wakeup) animation
                            f.Action = FighterAction.Wakeup;
                            f.ActionFrame = 0;
                            f.StunFrames = 18;
                            f.InvincibleFrames = 18;
                            f.VelX = 0;
                        }
                    }
                }
                return;
            }

            if (f.Action == FighterAction.Wakeup)
            {
                f.StunFrames--;
                ApplyPhysics(ref f);
                if (f.StunFrames <= 0)
                {
                    f.Action = FighterAction.Idle;
                    f.ActionFrame = 0;
                    f.ComboTakenCount = 0;
                }
                return;
            }

            if (f.Action == FighterAction.Knockout || f.Action == FighterAction.Victory)
            {
                UpdateRoundOverFighter(ref state, ref f);
                return;
            }

            if (f.Action == FighterAction.HealingPrayer)
            {
                // Aisyah: hold Heavy (K) to channel Healing Prayer (+30 HP every 0.5s = 60 HP/s, interrupted on hit!)
                bool holdHeavy = FightInputReader.Has(input, FightInputFlags.Heavy);
                bool interruptMove = FightInputReader.Has(input, FightInputFlags.Left) ||
                                     FightInputReader.Has(input, FightInputFlags.Right) ||
                                     FightInputReader.Has(input, FightInputFlags.Up);
                bool pressOther = FightInputReader.JustPressed(input, f.PrevInput, FightInputFlags.Light) ||
                                  FightInputReader.JustPressed(input, f.PrevInput, FightInputFlags.Special);

                // Allow immediate cancel into Super (K+L) or Light/Special
                if (pressOther && TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: true, allowHeavy: false, allowSpecials: true, allowSuper: true))
                {
                    return;
                }

                f.VelX = 0;
                ApplyPhysics(ref f);

                if (f.ActionFrame > 0 && (f.ActionFrame % AISYAH_PRAY_TICK_FRAMES) == 0 && f.Health < f.MaxHealth)
                {
                    int heal = Math.Min(AISYAH_PRAY_HEAL_AMOUNT, f.MaxHealth - f.Health);
                    f.Health += heal;
                    f.ActionAux++;
                    AddMeter(ref f, 12);
                }

                if (!f.IsGrounded || interruptMove || (!holdHeavy && f.ActionFrame >= 10))
                {
                    f.Action = f.IsGrounded ? FighterAction.Idle : FighterAction.Jump;
                    f.ActionFrame = 0;
                }
                return;
            }

            if (f.Action == FighterAction.DivineGuard)
            {
                // Aisyah: hold Special (L) to raise her green book with emerald ward shield (0 chip vs normal attacks)
                bool holdSpec = FightInputReader.Has(input, FightInputFlags.Special);
                if (FightInputReader.JustPressed(input, f.PrevInput, FightInputFlags.Heavy) &&
                    TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: false, allowHeavy: false, allowSpecials: false, allowSuper: true))
                {
                    return;
                }

                f.VelX = 0;
                ApplyPhysics(ref f);

                if (!f.IsGrounded || (!holdSpec && f.ActionFrame >= 12))
                {
                    f.Action = f.IsGrounded ? FighterAction.Idle : FighterAction.Jump;
                    f.ActionFrame = 0;
                }
                return;
            }

            if (f.Action == FighterAction.SelfHeal)
            {
                // First Aid: grounded Self Heal (1.25s = 75 frames), restores +150 HP in 3 medical ticks (+50 each)
                bool pressAttack = FightInputReader.JustPressed(input, f.PrevInput, FightInputFlags.Heavy) ||
                                   FightInputReader.JustPressed(input, f.PrevInput, FightInputFlags.Special);
                if (pressAttack && TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: false, allowHeavy: false, allowSpecials: false, allowSuper: true, isCancel: true))
                {
                    return;
                }

                f.VelX = 0;
                ApplyPhysics(ref f);

                if ((f.ActionFrame == 25 || f.ActionFrame == 50 || f.ActionFrame == 72) && f.Health < f.MaxHealth)
                {
                    int heal = Math.Min(FIRST_AID_HEAL_TICK_AMOUNT, f.MaxHealth - f.Health);
                    f.Health += heal;
                    f.ActionAux++;
                    AddMeter(ref f, 10);
                }

                if (!f.IsGrounded || f.ActionFrame >= FIRST_AID_HEAL_DURATION)
                {
                    f.Action = f.IsGrounded ? FighterAction.Idle : FighterAction.Jump;
                    f.ActionFrame = 0;
                }
                return;
            }

            if (f.Action == FighterAction.Taunt)
            {
                // Mid-taunt swagger meter bonus
                if (f.ActionFrame == 24) AddMeter(ref f, 40);
                // Allow late cancel into attack after frame 36
                if (f.ActionFrame >= 36 && TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: true, allowHeavy: true, allowSpecials: true, allowSuper: true))
                {
                    return;
                }
                ApplyPhysics(ref f);
                if (f.ActionFrame >= 54)
                {
                    f.Action = FighterAction.Idle;
                    f.ActionFrame = 0;
                }
                return;
            }

            if (IsAttackAction(f.Action))
            {
                // Combo Cancel Checks! (On hit or block)
                if (f.AttackHitConnected != 0 && TryExecuteCancel(ref state, playerIdx, ref f, in profile, input))
                {
                    return;
                }

                AttackData data = GetAttackData(in profile, f.Action);

                // First Aid Tusuk Ganda: reset hit flag on frame 11 for the 2nd rapid syringe jab!
                if (f.CharacterId == FIRST_AID_ID &&
                    f.Action == FighterAction.AttackLight &&
                    f.ActionFrame == FIRST_AID_JAB2_START)
                {
                    f.AttackHitConnected = 0;
                }

                if (f.CharacterId == FighterRoster.DANCE_MACHINE_ID && f.Action == FighterAction.AttackSpecial)
                {
                    int otherX = playerIdx == 0 ? state.P2.PosX : state.P1.PosX;
                    int gap = (otherX - f.PosX) * f.Facing - 1150;
                    f.VelX = 0;
                    if (f.ActionFrame < data.Startup)
                        f.VelX = f.Facing * Math.Min(480, Math.Max(0, gap));
                    else if (!data.IsActive(f.ActionFrame))
                        f.VelX = (f.DanceOriginX - f.PosX) / (data.TotalFrames - f.ActionFrame + 1);
                }
                else if (f.Action == FighterAction.AttackSpecial &&
                    f.ActionFrame == data.Startup &&
                    f.Projectile.Active == 0)
                {
                    f.Projectile = new ProjectileState
                    {
                        Active = 1,
                        PosX = f.PosX + f.Facing * 860,
                        PosY = f.PosY + 1150,
                        VelX = f.Facing * profile.ProjectileSpeed,
                        RemainingFrames = 95,
                        HalfW = data.HalfW,
                        HalfH = data.HalfH
                    };
                }

                // Kepala Sekolah (Id=1) Heavy Uppercut forward power lunge on startup
                if (f.CharacterId == PRINCIPAL_ID && f.Action == FighterAction.AttackHeavy && f.IsGrounded && f.ActionFrame == data.Startup)
                {
                    f.VelX = f.Facing * 115;
                }

                // Rising Uppercut lunge impulse on startup
                if (f.Action == FighterAction.AttackUppercut && f.ActionFrame == data.Startup)
                {
                    f.VelY = 310;
                    f.VelX = f.Facing * 115;
                }

                // Super forward rush burst
                if (f.Action == FighterAction.AttackSuper)
                {
                    if (f.CharacterId == FighterRoster.DANCE_MACHINE_ID)
                    {
                        int beat = f.ActionFrame - data.Startup;
                        if (beat >= 0 && beat < data.Active && beat % 9 == 0)
                            f.AttackHitConnected = 0;
                        f.VelX = beat < 0 ? f.Facing * 125 : 0;
                    }
                    else if (f.CharacterId == AISYAH_ID)
                    {
                        // Reset hit flag at each of the 3 alternating Giant Tasbih Zamrud lashes!
                        if (f.ActionFrame == AISYAH_LASH1_START ||
                            f.ActionFrame == AISYAH_LASH2_START ||
                            f.ActionFrame == AISYAH_LASH3_START)
                        {
                            f.AttackHitConnected = 0;
                        }
                        f.VelX = 0;
                    }
                    else if (f.CharacterId == KUMIKO_ID)
                    {
                        // Reset hit flag at the start of each of the 3 Garuda dive beats!
                        if (f.ActionFrame == KUMIKO_DIVE1_START ||
                            f.ActionFrame == KUMIKO_DIVE2_START ||
                            f.ActionFrame == KUMIKO_DIVE3_START)
                        {
                            f.AttackHitConnected = 0;
                        }
                    }
                    else if (f.CharacterId == NERD_GUY_ID)
                    {
                        // Reset hit flag at the start of each of the 4 Stationery Storm throw loops!
                        if (f.ActionFrame == NERD_WAVE1_START ||
                            f.ActionFrame == NERD_WAVE2_START ||
                            f.ActionFrame == NERD_WAVE3_START ||
                            f.ActionFrame == NERD_WAVE4_START)
                        {
                            f.AttackHitConnected = 0;
                        }
                        f.VelX = 0;
                    }
                    else if (f.CharacterId == PATRIOT_ID)
                    {
                        // ONE PUNCH: stay planted charging golden orb -> explosive rapid dash -> single devastating strike!
                        int dashStart = Math.Max(1, data.Startup - 3);
                        if (f.ActionFrame < dashStart)
                        {
                            f.VelX = 0;
                        }
                        else if (f.ActionFrame == dashStart)
                        {
                            f.VelX = f.Facing * 440;
                        }
                        else if (f.ActionFrame == data.Startup)
                        {
                            f.VelX = f.Facing * 240;
                        }
                        else if (f.ActionFrame == data.Startup + data.Active)
                        {
                            f.VelX = 0;
                        }
                    }
                    else if (f.CharacterId == PRINCIPAL_ID)
                    {
                        // TATA TERTIB: stays planted proclaiming rulebook -> explosive crimson bull-charge -> rising uppercut smash!
                        int dashStart = Math.Max(1, data.Startup - 3);
                        if (f.ActionFrame < dashStart)
                        {
                            f.VelX = 0;
                        }
                        else if (f.ActionFrame == dashStart)
                        {
                            f.VelX = f.Facing * 360;
                        }
                        else if (f.ActionFrame == data.Startup)
                        {
                            f.VelX = f.Facing * 185;
                        }
                        else if (f.ActionFrame == data.Startup + data.Active)
                        {
                            f.VelX = 0;
                        }
                    }
                    else if (f.CharacterId == MATH_TEACHER_ID)
                    {
                        // UJIAN AKHIR: stays firmly planted writing a²+b²=c² on the chalkboard, then hurls it forward!
                        f.VelX = 0;
                    }
                    else if (f.CharacterId == FIRST_AID_ID)
                    {
                        // AMBULANCE RUSH: stays planted signalling the speeding emergency ambulance!
                        f.VelX = 0;
                    }
                    else if (f.ActionFrame == data.Startup)
                    {
                        f.VelX = f.Facing * (data.StunsInsteadOfLaunch ? 80 : 195);
                    }
                }

                ApplyPhysics(ref f);

                if (f.ActionFrame >= data.TotalFrames && f.IsGrounded)
                {
                    f.Action = FighterAction.Idle;
                    f.ActionFrame = 0;
                    f.AttackHitConnected = 0;
                }
                else if (f.ActionFrame >= data.TotalFrames && !f.IsGrounded)
                {
                    f.Action = FighterAction.Jump;
                    f.ActionFrame = 0;
                    f.AttackHitConnected = 0;
                }
                return;
            }

            // Check Super / Special motions & attacks from neutral / movement
            if (TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: true, allowHeavy: true, allowSpecials: true, allowSuper: true))
            {
                return;
            }

            // Grounded Taunt / Provoke (T for P1, P/Num0 for P2)
            if (f.IsGrounded && FightInputReader.JustPressed(input, f.PrevInput, FightInputFlags.Taunt))
            {
                f.Action = FighterAction.Taunt;
                f.ActionFrame = 0;
                f.VelX = 0;
                ApplyPhysics(ref f);
                return;
            }

            bool holdLeft = FightInputReader.Has(input, FightInputFlags.Left);
            bool holdRight = FightInputReader.Has(input, FightInputFlags.Right);
            bool holdUp = FightInputReader.Has(input, FightInputFlags.Up);
            bool holdDown = FightInputReader.Has(input, FightInputFlags.Down);
            int moveDir = (holdRight ? 1 : 0) - (holdLeft ? 1 : 0);

            if (f.IsGrounded)
            {
                if (holdUp)
                {
                    f.VelY = profile.JumpVelY;
                    f.VelX = moveDir * profile.JumpVelX;
                    f.Action = FighterAction.Jump;
                    f.ActionFrame = 0;
                }
                else if (holdDown)
                {
                    f.VelX = 0;
                    if (f.Action != FighterAction.Crouch)
                    {
                        f.Action = FighterAction.Crouch;
                        f.ActionFrame = 0;
                    }
                }
                else if (moveDir != 0)
                {
                    bool forward = moveDir == f.Facing;
                    f.VelX = moveDir * (forward ? profile.WalkForwardSpeed : profile.WalkBackSpeed);
                    FighterAction walkAct = forward ? FighterAction.WalkForward : FighterAction.WalkBack;
                    if (f.Action != walkAct)
                    {
                        f.Action = walkAct;
                        f.ActionFrame = 0;
                    }
                }
                else
                {
                    f.VelX = 0;
                    if (f.Action != FighterAction.Idle)
                    {
                        f.Action = FighterAction.Idle;
                        f.ActionFrame = 0;
                    }
                }
            }

            ApplyPhysics(ref f);

            if (f.IsGrounded && f.Action == FighterAction.Jump)
            {
                f.Action = FighterAction.Idle;
                f.ActionFrame = 0;
            }
        }

        private static bool TryExecuteCancel(ref FightGameState state, int playerIdx, ref FighterState f, in FighterProfile profile, long input)
        {
            if (f.Action == FighterAction.AttackLight)
            {
                // Light -> Heavy, Special, or Super
                return TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: false, allowHeavy: true, allowSpecials: true, allowSuper: true, isCancel: true);
            }
            if (f.Action == FighterAction.AttackHeavy || f.Action == FighterAction.AttackLowKick)
            {
                // Heavy / Low Sweep -> Special or Super
                return TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: false, allowHeavy: false, allowSpecials: true, allowSuper: true, isCancel: true);
            }
            if (f.Action == FighterAction.AttackSpecial || f.Action == FighterAction.AttackUppercut)
            {
                // Special -> Super Cancel!
                return TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: false, allowHeavy: false, allowSpecials: false, allowSuper: true, isCancel: true);
            }
            return false;
        }

        private static bool TryStartAttackFromInput(
            ref FightGameState state,
            int playerIdx,
            ref FighterState f,
            in FighterProfile profile,
            long input,
            bool allowLight,
            bool allowHeavy,
            bool allowSpecials,
            bool allowSuper,
            bool isCancel = false)
        {
            bool pressLight = FightInputReader.JustPressed(input, f.PrevInput, FightInputFlags.Light);
            bool pressHeavy = FightInputReader.JustPressed(input, f.PrevInput, FightInputFlags.Heavy);
            bool pressSpecial = FightInputReader.JustPressed(input, f.PrevInput, FightInputFlags.Special);
            bool anyAttackPress = pressLight || pressHeavy || pressSpecial;

            if (!anyAttackPress) return false;

            bool holdHeavy = FightInputReader.Has(input, FightInputFlags.Heavy);
            bool holdSpecial = FightInputReader.Has(input, FightInputFlags.Special);
            bool holdUp = FightInputReader.Has(input, FightInputFlags.Up);

            // 1. SUPER ART: Double QCF (236236) + any attack OR Heavy+Special shortcut at full meter
            if (allowSuper && f.IsGrounded && f.SuperMeter >= FightGameState.MAX_SUPER_METER)
            {
                bool superShortcut = (pressHeavy && holdSpecial) || (pressSpecial && holdHeavy);
                if (superShortcut || f.MotionBuffer.HasDoubleQCF())
                {
                    f.SuperMeter = 0;
                    bool longStartupSuper = f.CharacterId == PATRIOT_ID || f.CharacterId == PRINCIPAL_ID || f.CharacterId == MATH_TEACHER_ID || f.CharacterId == FIRST_AID_ID;
                    f.InvincibleFrames = longStartupSuper ? profile.Super.Startup + 4 : 14;
                    StartAttack(ref f, FighterAction.AttackSuper);
                    state.SuperFlashFrames = longStartupSuper ? 22 : 18;
                    state.SuperFlashOwner = playerIdx;
                    return true;
                }
            }

            // 2. SPECIALS: Dragon Punch (623 + Attack or Up+Special) & Fireball (236 + Attack or Special)
            if (allowSpecials && f.IsGrounded)
            {
                bool dpInput = (pressSpecial && holdUp) || ((pressLight || pressHeavy) && f.MotionBuffer.HasDP());
                if (dpInput)
                {
                    f.InvincibleFrames = 8; // Anti-air invincibility!
                    AddMeter(ref f, 45);
                    StartAttack(ref f, FighterAction.AttackUppercut);
                    return true;
                }

                bool qcfInput = pressSpecial || ((pressLight || pressHeavy) && f.MotionBuffer.HasQCF());
                if (f.CharacterId == AISYAH_ID && pressSpecial && !holdUp)
                {
                    // Aisyah L · Divine Book Guard (blocks attacks with emerald aura & 0 chip damage!)
                    f.Action = FighterAction.DivineGuard;
                    f.ActionFrame = 0;
                    f.AttackHitConnected = 0;
                    f.VelX = 0;
                    return true;
                }
                if (qcfInput && f.Projectile.Active == 0)
                {
                    AddMeter(ref f, 40);
                    if (f.CharacterId == FighterRoster.DANCE_MACHINE_ID) f.DanceOriginX = f.PosX;
                    StartAttack(ref f, FighterAction.AttackSpecial);
                    return true;
                }
            }

            // 3. NORMALS
            if (allowHeavy && pressHeavy)
            {
                bool holdDown = FightInputReader.Has(input, FightInputFlags.Down);
                if (f.CharacterId == AISYAH_ID && f.IsGrounded && !holdDown)
                {
                    // Aisyah K · Healing Prayer (hold to channel prayer & restore HP)
                    f.Action = FighterAction.HealingPrayer;
                    f.ActionFrame = 0;
                    f.ActionAux = 0;
                    f.AttackHitConnected = 0;
                    f.VelX = 0;
                    return true;
                }
                if (f.CharacterId == FIRST_AID_ID && f.IsGrounded && !holdDown && !isCancel && f.Health < f.MaxHealth)
                {
                    // First Aid K · Self Heal (1.25s grounded heal when HP < MaxHealth!)
                    f.Action = FighterAction.SelfHeal;
                    f.ActionFrame = 0;
                    f.ActionAux = 0;
                    f.AttackHitConnected = 0;
                    f.VelX = 0;
                    return true;
                }
                AddMeter(ref f, 25);
                StartAttack(ref f, (f.IsGrounded && holdDown) ? FighterAction.AttackLowKick : FighterAction.AttackHeavy);
                return true;
            }
            if (allowLight && pressLight)
            {
                AddMeter(ref f, 15);
                if (f.CharacterId == AISYAH_ID)
                {
                    // Alternate downward (0) and upward (1) Tasbih Whip on each cast
                    f.ActionAux = f.VariantToggle & 1;
                    f.VariantToggle ^= 1;
                }
                StartAttack(ref f, FighterAction.AttackLight);
                return true;
            }

            return false;
        }

        private static void StartAttack(ref FighterState f, FighterAction action)
        {
            f.Action = action;
            f.ActionFrame = 0;
            f.AttackHitConnected = 0;
            if (f.IsGrounded) f.VelX = 0;
        }

        private static void AddMeter(ref FighterState f, int amount)
        {
            f.SuperMeter = Math.Min(FightGameState.MAX_SUPER_METER, f.SuperMeter + amount);
        }

        private static void ApplyPhysics(ref FighterState f)
        {
            f.PosX += f.VelX;
            f.PosY += f.VelY;

            if (f.PosY > 0)
            {
                f.VelY -= GRAVITY;
            }

            if (f.PosY <= 0)
            {
                f.PosY = 0;
                f.VelY = 0;

                if (f.Action != FighterAction.WalkForward && f.Action != FighterAction.WalkBack)
                {
                    if (f.VelX > GROUND_FRICTION) f.VelX -= GROUND_FRICTION;
                    else if (f.VelX < -GROUND_FRICTION) f.VelX += GROUND_FRICTION;
                    else f.VelX = 0;
                }
            }

            int maxPos = STAGE_HALF_WIDTH - PUSHBOX_HALF_W;
            if (f.PosX < -maxPos) f.PosX = -maxPos;
            if (f.PosX > maxPos) f.PosX = maxPos;
        }

        private static void ResolvePushboxes(ref FighterState p1, ref FighterState p2)
        {
            if (Math.Abs(p1.PosY - p2.PosY) > 1600) return;

            int minDist = PUSHBOX_HALF_W * 2;
            int dx = p2.PosX - p1.PosX;
            int absDx = Math.Abs(dx);
            if (absDx >= minDist) return;

            int push = (minDist - absDx + 1) / 2;
            int dir = dx >= 0 ? 1 : -1;
            p1.PosX -= dir * push;
            p2.PosX += dir * push;

            int maxPos = STAGE_HALF_WIDTH - PUSHBOX_HALF_W;
            if (p1.PosX < -maxPos) { int ov = -maxPos - p1.PosX; p1.PosX = -maxPos; p2.PosX += ov; }
            if (p2.PosX > maxPos)  { int ov = p2.PosX - maxPos;  p2.PosX = maxPos;  p1.PosX -= ov; }
            if (p2.PosX < -maxPos) { int ov = -maxPos - p2.PosX; p2.PosX = -maxPos; p1.PosX += ov; }
            if (p1.PosX > maxPos)  { int ov = p1.PosX - maxPos;  p1.PosX = maxPos;  p2.PosX -= ov; }
        }

        private static void UpdateProjectile(ref ProjectileState proj)
        {
            if (proj.Active == 0) return;
            proj.PosX += proj.VelX;
            proj.RemainingFrames--;
            if (proj.RemainingFrames <= 0 || Math.Abs(proj.PosX) > STAGE_HALF_WIDTH + 600)
            {
                proj.Active = 0;
            }
        }

        private static void ResolveMeleeHit(ref FightGameState state, ref FighterState attacker, ref FighterState defender, long defenderInput)
        {
            if (attacker.AttackHitConnected != 0) return;
            if (defender.InvincibleFrames > 0) return;
            if (!TryGetActiveHitbox(in attacker, out FixBox hitbox, out AttackData data)) return;

            FixBox hurtbox = GetHurtbox(in defender);
            if (!hitbox.Overlaps(in hurtbox)) return;

            bool isSuper = attacker.Action == FighterAction.AttackSuper;
            bool isKumikoEarlyDive = isSuper && attacker.CharacterId == KUMIKO_ID && attacker.ActionFrame < KUMIKO_DIVE3_START;
            bool isAisyahEarlyLash = isSuper && attacker.CharacterId == AISYAH_ID && attacker.ActionFrame < AISYAH_LASH3_START;
            bool isNerdEarlyWave = isSuper && attacker.CharacterId == NERD_GUY_ID && attacker.ActionFrame < NERD_WAVE4_START;
            bool isDanceMachineEarlyBeat = isSuper && attacker.CharacterId == DANCE_MACHINE_ID &&
                                           (attacker.ActionFrame - FighterRoster.Get(DANCE_MACHINE_ID).Super.Startup) < 27;
            bool isHeavyKnockdown = attacker.Action == FighterAction.AttackHeavy ||
                                    attacker.Action == FighterAction.AttackLowKick ||
                                    attacker.Action == FighterAction.AttackUppercut ||
                                    (isSuper && !isKumikoEarlyDive && !isAisyahEarlyLash && !isNerdEarlyWave && !isDanceMachineEarlyBeat);
            int sparkX = (hitbox.CenterX + hurtbox.CenterX) / 2;
            int sparkY = hitbox.CenterY;

            bool blocked = ApplyHit(ref state, ref attacker, ref defender, in data, defenderInput, isHeavyKnockdown, isSuper, sparkX, sparkY);
            attacker.AttackHitConnected = blocked ? 2 : 1;
        }

        private static void ResolveProjectileClash(ref ProjectileState a, ref ProjectileState b)
        {
            if (a.Active == 0 || b.Active == 0) return;
            if (GetProjectileBox(in a).Overlaps(GetProjectileBox(in b)))
            {
                a.Active = 0;
                b.Active = 0;
            }
        }

        private static void ResolveProjectileHit(ref FightGameState state, ref FighterState attacker, ref FighterState defender, long defenderInput)
        {
            if (attacker.Projectile.Active == 0) return;
            if (defender.InvincibleFrames > 0) return;
            FixBox projBox = GetProjectileBox(in attacker.Projectile);
            FixBox hurtbox = GetHurtbox(in defender);
            if (!projBox.Overlaps(in hurtbox)) return;

            int sparkX = attacker.Projectile.PosX;
            int sparkY = attacker.Projectile.PosY;
            attacker.Projectile.Active = 0;

            ref readonly var profile = ref FighterRoster.Get(attacker.CharacterId);
            ApplyHit(ref state, ref attacker, ref defender, in profile.Fireball, defenderInput, false, false, sparkX, sparkY);
        }

        private static bool ApplyHit(
            ref FightGameState state,
            ref FighterState attacker,
            ref FighterState defender,
            in AttackData data,
            long defenderInput,
            bool launches,
            bool isSuper,
            int sparkX,
            int sparkY)
        {
            bool holdingBack = (defender.Facing == 1 && FightInputReader.Has(defenderInput, FightInputFlags.Left)) ||
                               (defender.Facing == -1 && FightInputReader.Has(defenderInput, FightInputFlags.Right));
            bool aisyahBookWard = defender.CharacterId == AISYAH_ID && defender.IsGrounded &&
                                  (defender.Action == FighterAction.DivineGuard ||
                                   (defender.Action == FighterAction.Blockstun && FightInputReader.Has(defenderInput, FightInputFlags.Special)));
            bool canBlock = aisyahBookWard ||
                            (defender.IsGrounded && holdingBack &&
                             (defender.Action == FighterAction.Idle ||
                              defender.Action == FighterAction.WalkBack ||
                              defender.Action == FighterAction.Crouch ||
                              defender.Action == FighterAction.Blockstun));

            int pushDir = attacker.PosX <= defender.PosX ? 1 : -1;
            state.HitstopFrames = Math.Max(state.HitstopFrames, data.Hitstop);
            state.HitSparkFrames = isSuper ? 16 : 10;
            state.HitSparkX = sparkX;
            state.HitSparkY = sparkY;

            if (canBlock)
            {
                state.HitSparkBlocked = 1;
                // Aisyah's Divine Book Guard wards off non-Super attacks for 0 chip damage!
                // Kumiko's Green Hologram Pohon Beringin Shield halves incoming chip damage & braces pushback!
                int chip;
                if (defender.CharacterId == AISYAH_ID)
                {
                    chip = isSuper ? Math.Max(1, data.ChipDamage / 2) : 0;
                }
                else if (defender.CharacterId == KUMIKO_ID || defender.CharacterId == NERD_GUY_ID)
                {
                    // Kumiko's Beringin Shield & Nerd Guy's giant backpack block halve incoming chip damage!
                    chip = Math.Max(1, data.ChipDamage / 2);
                }
                else
                {
                    chip = data.ChipDamage;
                }
                int blockPush = (defender.CharacterId == KUMIKO_ID || defender.CharacterId == AISYAH_ID)
                    ? (data.Pushback * 3) / 8
                    : data.Pushback / 2;
                defender.Health = Math.Max(1, defender.Health - chip);
                defender.Action = FighterAction.Blockstun;
                defender.ActionFrame = 0;
                defender.StunFrames = data.Blockstun;
                defender.VelX = pushDir * blockPush;
                AddMeter(ref attacker, 35);
                AddMeter(ref defender, 45);
                return true;
            }
            else
            {
                state.HitSparkBlocked = isSuper ? 2 : 0;

                // Combo damage scaling: 100%, 90%, 80%, 70%, 60%, min 50%
                int scalePercent = Math.Max(50, 100 - defender.ComboTakenCount * 10);
                int scaledDamage = Math.Max(10, (data.Damage * scalePercent) / 100);

                defender.Health = Math.Max(0, defender.Health - scaledDamage);
                defender.ComboTakenCount++;

                attacker.LastComboDealt = defender.ComboTakenCount;
                attacker.ComboDisplayTimer = 90;

                if (defender.Health <= 0)
                {
                    // Dramatic K.O. launch!
                    defender.Action = FighterAction.Knockout;
                    defender.ActionFrame = 0;
                    defender.StunFrames = 0; // 0 = airborne until ground impact
                    defender.VelX = pushDir * Math.Max(data.Pushback, 210);
                    defender.VelY = 260;
                    if (defender.PosY <= 0) defender.PosY = 20;
                    state.HitstopFrames = Math.Max(state.HitstopFrames, 14);
                }
                else if (data.StunsInsteadOfLaunch)
                {
                    // Sonic stun super (e.g., Guitarist Bro - Sonic Solo): stuns opponent in place for full Hitstun (96f = 1.6s @ 60fps)
                    defender.Action = FighterAction.Hitstun;
                    defender.ActionFrame = 0;
                    defender.StunFrames = data.Hitstun;
                    defender.VelX = pushDir * (data.Pushback / 2);
                    if (!defender.IsGrounded) defender.VelY = 60;
                }
                else if (launches)
                {
                    // Heavy Attack / Uppercut / Super -> Hard Knockdown (Airborne -> Ground Impact -> Knocked Down -> Getting Up -> Idle)
                    defender.Action = FighterAction.Knockdown;
                    defender.ActionFrame = 0;
                    defender.StunFrames = 0; // 0 = airborne; ground impact sets landed timer & invincibility
                    defender.VelX = pushDir * data.Pushback;
                    defender.VelY = isSuper ? 290 : (attacker.Action == FighterAction.AttackUppercut ? 265 : 205);
                    if (defender.PosY <= 0) defender.PosY = 20;
                }
                else
                {
                    defender.Action = FighterAction.Hitstun;
                    defender.ActionFrame = 0;
                    defender.StunFrames = data.Hitstun;
                    defender.VelX = pushDir * data.Pushback;
                    if (!defender.IsGrounded) defender.VelY = 155;
                }

                if (!isSuper) AddMeter(ref attacker, 85);
                AddMeter(ref defender, 65);
                return false;
            }
        }

        private static void TriggerGroundImpactDust(ref FightGameState state, int posX)
        {
            state.HitSparkFrames = 12;
            state.HitSparkX = posX;
            state.HitSparkY = 160;
            state.HitSparkBlocked = 3; // Ground impact dust burst
        }

        private static void UpdateRoundOverFighter(ref FightGameState state, ref FighterState f)
        {
            f.ActionFrame++;
            ApplyPhysics(ref f);

            if (f.Action == FighterAction.Knockout && f.IsGrounded && f.StunFrames == 0)
            {
                // K.O. Ground Impact!
                f.StunFrames = 1;
                f.ActionFrame = 0;
                f.VelX /= 2;
                TriggerGroundImpactDust(ref state, f.PosX);
            }
        }

        private static void CheckRoundEnd(ref FightGameState state)
        {
            bool p1Dead = state.P1.Health <= 0;
            bool p2Dead = state.P2.Health <= 0;
            bool timeout = state.RoundTimerFrames <= 0;

            if (!p1Dead && !p2Dead && !timeout) return;

            state.RoundOverFrames = 150;

            if (p1Dead && p2Dead)
            {
                EnsureKnockoutPose(ref state.P1, -1);
                EnsureKnockoutPose(ref state.P2, 1);
            }
            else if (p2Dead || (timeout && state.P1.Health > state.P2.Health))
            {
                state.P1.RoundsWon++;
                state.P1.Action = FighterAction.Victory;
                state.P1.ActionFrame = 0;
                state.P1.VelX = 0;
                EnsureKnockoutPose(ref state.P2, state.P1.PosX <= state.P2.PosX ? 1 : -1);
                if (state.P1.RoundsWon >= ROUNDS_TO_WIN) state.MatchWinner = 0;
            }
            else if (p1Dead || (timeout && state.P2.Health > state.P1.Health))
            {
                state.P2.RoundsWon++;
                state.P2.Action = FighterAction.Victory;
                state.P2.ActionFrame = 0;
                state.P2.VelX = 0;
                EnsureKnockoutPose(ref state.P1, state.P2.PosX <= state.P1.PosX ? 1 : -1);
                if (state.P2.RoundsWon >= ROUNDS_TO_WIN) state.MatchWinner = 1;
            }
            else
            {
                state.P1.Action = FighterAction.Idle;
                state.P2.Action = FighterAction.Idle;
            }
        }

        private static void EnsureKnockoutPose(ref FighterState loser, int pushDir)
        {
            if (loser.Action == FighterAction.Knockout) return;
            loser.Action = FighterAction.Knockout;
            loser.ActionFrame = 0;
            loser.StunFrames = 0;
            loser.VelX = pushDir * 190;
            loser.VelY = 230;
            if (loser.PosY <= 0) loser.PosY = 20;
        }

        private static AttackData GetAttackData(in FighterProfile profile, FighterAction action)
        {
            return action switch
            {
                FighterAction.AttackLight => profile.Light,
                FighterAction.AttackHeavy => profile.Heavy,
                FighterAction.AttackLowKick => profile.Heavy,
                FighterAction.AttackSpecial => profile.Fireball,
                FighterAction.AttackUppercut => profile.Uppercut,
                FighterAction.AttackSuper => profile.Super,
                _ => profile.Light
            };
        }

        private static bool IsAttackAction(FighterAction action)
        {
            return action == FighterAction.AttackLight ||
                   action == FighterAction.AttackHeavy ||
                   action == FighterAction.AttackLowKick ||
                   action == FighterAction.AttackSpecial ||
                   action == FighterAction.AttackUppercut ||
                   action == FighterAction.AttackSuper;
        }

        private static bool IsCommittedAction(FighterAction action)
        {
            return IsAttackAction(action) ||
                   action == FighterAction.Hitstun ||
                   action == FighterAction.Blockstun ||
                   action == FighterAction.Knockdown ||
                   action == FighterAction.Wakeup ||
                   action == FighterAction.Knockout ||
                   action == FighterAction.Victory ||
                   action == FighterAction.Taunt ||
                   action == FighterAction.HealingPrayer ||
                   action == FighterAction.SelfHeal;
        }
    }
}
