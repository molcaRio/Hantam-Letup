using System;

namespace FightingGame.Simulation
{
    public enum AIDifficulty
    {
        Easy = 0,
        Normal = 1,
        Hard = 2
    }

    /// <summary>
    /// 100% deterministic CPU opponent that outputs standard FightInputFlags bitmasks.
    /// Uses a pure hash of FrameNumber + positions so it stays deterministic even under GGPO SyncTest rollback.
    /// </summary>
    public static class FightAIController
    {
        public static long ComputeInput(in FightGameState state, int aiPlayerIndex, AIDifficulty difficulty)
        {
            if (state.RoundOverFrames > 0) return 0;

            FighterState self = aiPlayerIndex == 0 ? state.P1 : state.P2;
            FighterState opp = aiPlayerIndex == 0 ? state.P2 : state.P1;

            int dx = opp.PosX - self.PosX;
            int dist = Math.Abs(dx);
            long forwardFlag = (long)(self.Facing >= 0 ? FightInputFlags.Right : FightInputFlags.Left);
            long backFlag = (long)(self.Facing >= 0 ? FightInputFlags.Left : FightInputFlags.Right);

            uint rng = Hash(state.FrameNumber, self.PosX, opp.PosX, self.Health, aiPlayerIndex);
            int roll = (int)(rng % 100);

            int blockChance = difficulty == AIDifficulty.Easy ? 25 : (difficulty == AIDifficulty.Normal ? 58 : 85);
            int comboChance = difficulty == AIDifficulty.Easy ? 20 : (difficulty == AIDifficulty.Normal ? 60 : 90);
            int antiAirChance = difficulty == AIDifficulty.Easy ? 10 : (difficulty == AIDifficulty.Normal ? 45 : 80);
            int attackRate = difficulty == AIDifficulty.Easy ? 4 : (difficulty == AIDifficulty.Normal ? 9 : 16);

            // Dedicated Aisyah AI: mid-range Tasbih Whip, Divine Book Guard, Healing Prayer at safe range, 3-Lash Ultimate
            if (self.CharacterId == FightSimulation.AISYAH_ID)
            {
                // Keep channeling Healing Prayer while safely distant and below 85% HP
                if (self.Action == FighterAction.HealingPrayer)
                {
                    if (dist > 2200 && self.Health < (self.MaxHealth * 85) / 100 && opp.Projectile.Active == 0)
                    {
                        return (long)FightInputFlags.Heavy;
                    }
                    // Otherwise release prayer to defend or engage
                }

                // Trigger Ultimate (Tasbih Zamrud 3-lash) when full meter & within whip range
                if (self.SuperMeter >= FightGameState.MAX_SUPER_METER && dist < 2900 && self.IsGrounded && roll < comboChance)
                {
                    return (long)(FightInputFlags.Heavy | FightInputFlags.Special);
                }

                // Divine Book Guard against incoming projectile or opponent attack
                if (opp.Projectile.Active != 0)
                {
                    int projDist = Math.Abs(opp.Projectile.PosX - self.PosX);
                    bool movingTowardMe = (opp.Projectile.VelX > 0 && opp.Projectile.PosX < self.PosX) ||
                                          (opp.Projectile.VelX < 0 && opp.Projectile.PosX > self.PosX);
                    if (movingTowardMe && projDist < 2200 && roll < blockChance)
                    {
                        return (long)FightInputFlags.Special;
                    }
                }

                bool oppThreat = opp.Action == FighterAction.AttackLight ||
                                 opp.Action == FighterAction.AttackHeavy ||
                                 opp.Action == FighterAction.AttackLowKick ||
                                 opp.Action == FighterAction.AttackUppercut ||
                                 opp.Action == FighterAction.AttackSuper;
                if (oppThreat && dist < 2250 && roll < blockChance)
                {
                    return (long)FightInputFlags.Special; // Divine Book Guard (0 chip!)
                }

                // Anti-air rising Tasbih Whip
                if (!opp.IsGrounded && opp.PosY > 700 && dist < 1850 && self.IsGrounded && roll < antiAirChance && (state.FrameNumber % 4 == 0))
                {
                    return (long)(FightInputFlags.Up | FightInputFlags.Special);
                }

                // Start Healing Prayer at safe distance when hurt
                if (self.IsGrounded && dist > 2750 && self.Health < (self.MaxHealth * 75) / 100 && state.FrameNumber > 180 && roll < 45)
                {
                    return (long)FightInputFlags.Heavy;
                }

                // Mid-range Tasbih Whip pokes
                if (dist <= 2350)
                {
                    if ((state.FrameNumber % 7 == 0) && roll < attackRate * 3)
                    {
                        if (dist < 1600 && (rng % 4 == 0)) return (long)(FightInputFlags.Down | FightInputFlags.Heavy);
                        return (long)FightInputFlags.Light;
                    }
                    return dist < 1350 ? backFlag : forwardFlag;
                }

                return forwardFlag;
            }

            // Dedicated First Aid AI: Tusuk Ganda (2-hit syringe), Self Heal at safe distance, Syringe Dart & AMBULANCE RUSH
            if (self.CharacterId == FightSimulation.FIRST_AID_ID)
            {
                if (self.Action == FighterAction.SelfHeal)
                {
                    return 0;
                }

                // Combo cancel after 2nd syringe jab connects into Heavy Medkit Smash or AMBULANCE RUSH!
                if (self.AttackHitConnected == 1 && self.Action == FighterAction.AttackLight &&
                    self.ActionFrame >= FightSimulation.FIRST_AID_JAB2_START && roll < comboChance)
                {
                    if (self.SuperMeter >= FightGameState.MAX_SUPER_METER)
                        return (long)(FightInputFlags.Heavy | FightInputFlags.Special);
                    return (long)FightInputFlags.Heavy;
                }

                // Trigger AMBULANCE RUSH when full meter & opponent within road charge range
                if (self.SuperMeter >= FightGameState.MAX_SUPER_METER && dist < 4000 && self.IsGrounded && roll < comboChance)
                {
                    return (long)(FightInputFlags.Heavy | FightInputFlags.Special);
                }

                // Defend incoming projectile or melee threats
                if (opp.Projectile.Active != 0)
                {
                    int projDist = Math.Abs(opp.Projectile.PosX - self.PosX);
                    bool movingTowardMe = (opp.Projectile.VelX > 0 && opp.Projectile.PosX < self.PosX) ||
                                          (opp.Projectile.VelX < 0 && opp.Projectile.PosX > self.PosX);
                    if (movingTowardMe && projDist < 2200 && roll < blockChance)
                        return backFlag;
                }

                bool oppThreat = opp.Action == FighterAction.AttackLight ||
                                 opp.Action == FighterAction.AttackHeavy ||
                                 opp.Action == FighterAction.AttackLowKick ||
                                 opp.Action == FighterAction.AttackUppercut ||
                                 opp.Action == FighterAction.AttackSuper;
                if (oppThreat && dist < 2100 && roll < blockChance)
                {
                    return backFlag;
                }

                // Anti-air rising medkit uppercut
                if (!opp.IsGrounded && opp.PosY > 700 && dist < 1750 && self.IsGrounded && roll < antiAirChance && (state.FrameNumber % 4 == 0))
                {
                    return (long)(FightInputFlags.Up | FightInputFlags.Special);
                }

                // Use Self Heal at safe range when below 72% HP
                if (self.IsGrounded && dist > 2650 && self.Health < (self.MaxHealth * 72) / 100 && opp.Projectile.Active == 0 && state.FrameNumber > 160 && roll < 38)
                {
                    return (long)FightInputFlags.Heavy;
                }

                // Close-range Tusuk Ganda pressure
                if (dist < 1550)
                {
                    if ((state.FrameNumber % 6 == 0) && roll < attackRate * 3)
                    {
                        if (self.Health >= self.MaxHealth && (rng % 3 == 0)) return (long)FightInputFlags.Heavy;
                        if (dist < 1350 && (rng % 5 == 0)) return (long)(FightInputFlags.Down | FightInputFlags.Heavy);
                        return (long)FightInputFlags.Light;
                    }
                    return (state.FrameNumber / 18) % 3 == 0 ? backFlag : forwardFlag;
                }

                // Mid/long-range syringe dart zoning or closing in
                if (self.Projectile.Active == 0 && dist > 2100 && (state.FrameNumber % 16 == 0) && roll < attackRate * 2)
                {
                    return (long)FightInputFlags.Special;
                }

                return forwardFlag;
            }

            // Dedicated Dance Machine AI: Tendang -> MJ Dance Kick combos, Dash-in & Return Range Attack, Kaki Split Defend, Samba Frenzy Ultimate!
            if (self.CharacterId == FightSimulation.DANCE_MACHINE_ID)
            {
                // Combo cancel chain on hit: Light (Tendang) -> Heavy (MJ Kick) -> Samba Frenzy Ultimate!
                if (self.AttackHitConnected == 1 && roll < comboChance)
                {
                    if (self.Action == FighterAction.AttackLight)
                    {
                        if (self.SuperMeter >= FightGameState.MAX_SUPER_METER && roll < comboChance / 2)
                            return (long)(FightInputFlags.Heavy | FightInputFlags.Special);
                        return (long)FightInputFlags.Heavy;
                    }
                    if (self.Action == FighterAction.AttackHeavy || self.Action == FighterAction.AttackSpecial)
                    {
                        if (self.SuperMeter >= FightGameState.MAX_SUPER_METER && dist < 2100)
                            return (long)(FightInputFlags.Heavy | FightInputFlags.Special);
                        if (self.Action == FighterAction.AttackHeavy && dist < 1750)
                            return (long)(FightInputFlags.Up | FightInputFlags.Special);
                    }
                }

                // Trigger SAMBA FRENZY (Combo Dance Brazil) at close/mid range when full meter
                if (self.SuperMeter >= FightGameState.MAX_SUPER_METER && dist < 2100 && self.IsGrounded && roll < comboChance && (state.FrameNumber % 5 == 0))
                {
                    return (long)(FightInputFlags.Heavy | FightInputFlags.Special);
                }

                // Defend (Kaki Split Ke Atas) against incoming projectile or enemy attack
                if (opp.Projectile.Active != 0)
                {
                    int projDist = Math.Abs(opp.Projectile.PosX - self.PosX);
                    bool movingTowardMe = (opp.Projectile.VelX > 0 && opp.Projectile.PosX < self.PosX) ||
                                          (opp.Projectile.VelX < 0 && opp.Projectile.PosX > self.PosX);
                    if (movingTowardMe && projDist < 2200)
                    {
                        if (projDist > 1250 && roll < (difficulty == AIDifficulty.Hard ? 35 : 15))
                            return forwardFlag | (long)FightInputFlags.Up;
                        if (roll < blockChance)
                            return backFlag;
                    }
                }

                bool oppThreat = opp.Action == FighterAction.AttackLight ||
                                 opp.Action == FighterAction.AttackHeavy ||
                                 opp.Action == FighterAction.AttackLowKick ||
                                 opp.Action == FighterAction.AttackUppercut ||
                                 opp.Action == FighterAction.AttackSuper;
                if (oppThreat && dist < 2150 && roll < blockChance)
                {
                    return backFlag;
                }

                // Anti-air rising kick
                if (!opp.IsGrounded && opp.PosY > 700 && dist < 1750 && self.IsGrounded && roll < antiAirChance && (state.FrameNumber % 4 == 0))
                {
                    return (long)(FightInputFlags.Up | FightInputFlags.Special);
                }

                // Close-range Tendang & MJ Dance Kick pressure
                if (dist < 1550)
                {
                    if ((state.FrameNumber % 6 == 0) && roll < attackRate * 3)
                    {
                        if (dist < 1300 && (rng % 5 == 0)) return (long)(FightInputFlags.Down | FightInputFlags.Heavy);
                        return (rng % 3 == 0) ? (long)FightInputFlags.Heavy : (long)FightInputFlags.Light;
                    }
                    return (state.FrameNumber / 16) % 3 == 0 ? backFlag : forwardFlag;
                }

                // Mid-to-long range: signature Dance Berlari ke Musuh & Balik Lagi (Special)!
                if (dist >= 1750 && dist <= 4600 && self.IsGrounded && (state.FrameNumber % 14 == 0) && roll < attackRate * 3)
                {
                    return (long)FightInputFlags.Special;
                }

                return forwardFlag;
            }

            // 1. Combo Cancel follow-ups on hit!
            if (self.AttackHitConnected == 1)
            {
                if (self.Action == FighterAction.AttackLight && roll < comboChance)
                {
                    if (self.SuperMeter >= FightGameState.MAX_SUPER_METER && roll < comboChance / 2)
                        return (long)(FightInputFlags.Heavy | FightInputFlags.Special);
                    return (long)FightInputFlags.Heavy;
                }
                if (self.Action == FighterAction.AttackHeavy && roll < comboChance)
                {
                    if (self.SuperMeter >= FightGameState.MAX_SUPER_METER)
                        return (long)(FightInputFlags.Heavy | FightInputFlags.Special);
                    if (dist < 1700)
                        return (long)(FightInputFlags.Up | FightInputFlags.Special); // Dragon Punch finish!
                    return (long)FightInputFlags.Special; // Fireball cancel!
                }
            }

            // 2. React to incoming projectile (block or jump over)
            if (opp.Projectile.Active != 0)
            {
                int projDist = Math.Abs(opp.Projectile.PosX - self.PosX);
                bool movingTowardMe = (opp.Projectile.VelX > 0 && opp.Projectile.PosX < self.PosX) ||
                                      (opp.Projectile.VelX < 0 && opp.Projectile.PosX > self.PosX);
                if (movingTowardMe && projDist < 2200)
                {
                    if (projDist > 1200 && roll < (difficulty == AIDifficulty.Hard ? 35 : 15))
                        return forwardFlag | (long)FightInputFlags.Up; // Jump over projectile
                    if (roll < blockChance)
                        return backFlag; // Block projectile
                }
            }

            // 3. Defend against opponent melee / super attacks
            bool oppAttacking = opp.Action == FighterAction.AttackLight ||
                                opp.Action == FighterAction.AttackHeavy ||
                                opp.Action == FighterAction.AttackUppercut ||
                                opp.Action == FighterAction.AttackSuper;
            if (oppAttacking && dist < 2100)
            {
                if (roll < blockChance)
                    return backFlag;
            }

            // 4. Anti-Air Rising Uppercut against jumping opponent
            if (!opp.IsGrounded && opp.PosY > 700 && dist < 1750 && self.IsGrounded)
            {
                if (roll < antiAirChance && (state.FrameNumber % 4 == 0))
                    return (long)(FightInputFlags.Up | FightInputFlags.Special);
            }

            // 5. Close-range offense
            if (dist < 1450)
            {
                if ((state.FrameNumber % 6 == 0) && roll < attackRate * 3)
                {
                    if (self.SuperMeter >= FightGameState.MAX_SUPER_METER && (rng % 5 == 0))
                        return (long)(FightInputFlags.Heavy | FightInputFlags.Special);
                    return (rng % 3 == 0) ? (long)FightInputFlags.Heavy : (long)FightInputFlags.Light;
                }
                // Micro-spacing
                return (state.FrameNumber / 18) % 3 == 0 ? backFlag : forwardFlag;
            }

            // 6. Mid-range poke / approach
            if (dist < 2600)
            {
                if ((state.FrameNumber % 10 == 0) && roll < attackRate * 2)
                {
                    if (dist < 1850) return (long)FightInputFlags.Heavy;
                    if (self.Projectile.Active == 0) return (long)FightInputFlags.Special;
                }
                if ((state.FrameNumber % 45 == 0) && roll < 22)
                    return forwardFlag | (long)FightInputFlags.Up;
                return forwardFlag;
            }

            // 7. Long-range zoning or closing distance
            if (self.Projectile.Active == 0 && (state.FrameNumber % 20 == 0) && roll < attackRate * 3)
            {
                return (long)FightInputFlags.Special;
            }
            return forwardFlag;
        }

        private static uint Hash(int a, int b, int c, int d, int e)
        {
            unchecked
            {
                uint h = 2166136261u;
                h = (h ^ (uint)a) * 16777619u;
                h = (h ^ (uint)b) * 16777619u;
                h = (h ^ (uint)c) * 16777619u;
                h = (h ^ (uint)d) * 16777619u;
                h = (h ^ (uint)e) * 16777619u;
                return h;
            }
        }
    }
}
