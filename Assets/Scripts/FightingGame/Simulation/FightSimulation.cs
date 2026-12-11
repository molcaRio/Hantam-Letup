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

                // Fireball spawns projectile on startup frame
                if (f.Action == FighterAction.AttackSpecial &&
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

                // Rising Uppercut lunge impulse on startup
                if (f.Action == FighterAction.AttackUppercut && f.ActionFrame == data.Startup)
                {
                    f.VelY = 310;
                    f.VelX = f.Facing * 115;
                }

                // Super forward rush burst
                if (f.Action == FighterAction.AttackSuper && f.ActionFrame == data.Startup)
                {
                    f.VelX = f.Facing * 195;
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
                return TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: false, allowHeavy: true, allowSpecials: true, allowSuper: true);
            }
            if (f.Action == FighterAction.AttackHeavy || f.Action == FighterAction.AttackLowKick)
            {
                // Heavy / Low Sweep -> Special or Super
                return TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: false, allowHeavy: false, allowSpecials: true, allowSuper: true);
            }
            if (f.Action == FighterAction.AttackSpecial || f.Action == FighterAction.AttackUppercut)
            {
                // Special -> Super Cancel!
                return TryStartAttackFromInput(ref state, playerIdx, ref f, in profile, input, allowLight: false, allowHeavy: false, allowSpecials: false, allowSuper: true);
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
            bool allowSuper)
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
                    f.InvincibleFrames = 14;
                    StartAttack(ref f, FighterAction.AttackSuper);
                    state.SuperFlashFrames = 18;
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
                if (qcfInput && f.Projectile.Active == 0)
                {
                    AddMeter(ref f, 40);
                    StartAttack(ref f, FighterAction.AttackSpecial);
                    return true;
                }
            }

            // 3. NORMALS
            if (allowHeavy && pressHeavy)
            {
                AddMeter(ref f, 25);
                bool holdDown = FightInputReader.Has(input, FightInputFlags.Down);
                StartAttack(ref f, (f.IsGrounded && holdDown) ? FighterAction.AttackLowKick : FighterAction.AttackHeavy);
                return true;
            }
            if (allowLight && pressLight)
            {
                AddMeter(ref f, 15);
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

            bool isHeavyKnockdown = attacker.Action == FighterAction.AttackHeavy ||
                                    attacker.Action == FighterAction.AttackLowKick ||
                                    attacker.Action == FighterAction.AttackUppercut ||
                                    attacker.Action == FighterAction.AttackSuper;
            bool isSuper = attacker.Action == FighterAction.AttackSuper;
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
            bool canBlock = defender.IsGrounded && holdingBack &&
                            (defender.Action == FighterAction.Idle ||
                             defender.Action == FighterAction.WalkBack ||
                             defender.Action == FighterAction.Crouch ||
                             defender.Action == FighterAction.Blockstun);

            int pushDir = attacker.PosX <= defender.PosX ? 1 : -1;
            state.HitstopFrames = Math.Max(state.HitstopFrames, data.Hitstop);
            state.HitSparkFrames = isSuper ? 16 : 10;
            state.HitSparkX = sparkX;
            state.HitSparkY = sparkY;

            if (canBlock)
            {
                state.HitSparkBlocked = 1;
                defender.Health = Math.Max(1, defender.Health - data.ChipDamage);
                defender.Action = FighterAction.Blockstun;
                defender.ActionFrame = 0;
                defender.StunFrames = data.Blockstun;
                defender.VelX = pushDir * (data.Pushback / 2);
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
                   action == FighterAction.Taunt;
        }
    }
}
