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
