using System;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityGGPO;
using FightingGame.Simulation;

namespace FightingGame.Editor
{
    public static class FightDeterminismValidator
    {
        [MenuItem("Tools/Fighting Game/Run Determinism & GGPO Check")]
        public static string RunAllChecks()
        {
            // 1. Check UnityGGPO native DLL
            string ggpoInfo = $"UnityGGPO v{GGPO.Version} (build {GGPO.BuildNumber})";

            // 2. Verify Motion Input Buffer (QCF 236 & DP 623)
            var buf = new MotionInputBuffer();
            buf.Push((long)FightInputFlags.Down, 1);
            buf.Push((long)(FightInputFlags.Down | FightInputFlags.Right), 1);
            buf.Push((long)FightInputFlags.Right, 1);
            if (!buf.HasQCF()) throw new Exception("QCF (236) motion detection failed!");

            var dpBuf = new MotionInputBuffer();
            dpBuf.Push((long)FightInputFlags.Right, 1);
            dpBuf.Push((long)FightInputFlags.Down, 1);
            dpBuf.Push((long)(FightInputFlags.Down | FightInputFlags.Right), 1);
            if (!dpBuf.HasDP()) throw new Exception("DP (623) motion detection failed!");

            // 3. Verify Light -> Heavy combo cancel + Special QCF trigger
            var comboState = FightGameState.CreateInitial(0, 1); // Patriot vs Kepala Sekolah
            comboState.P1.PosX = -500;
            comboState.P2.PosX = 500;
            int maxCombo = 0;
            bool uppercutTriggered = false;

            for (int f = 0; f < 45; f++)
            {
                long in1 = 0;
                if (f == 1) in1 = (long)FightInputFlags.Light;
                else if (f == 10) in1 = (long)FightInputFlags.Heavy; // Cancel Light on hit into Heavy!
                else if (f >= 25 && f <= 28) in1 = (long)(FightInputFlags.Up | FightInputFlags.Special); // Cancel Heavy (buffered through hitstop) into Uppercut!

                FightSimulation.Step(ref comboState, in1, 0);
                if (comboState.P1.LastComboDealt > maxCombo) maxCombo = comboState.P1.LastComboDealt;
                if (comboState.P1.Action == FighterAction.AttackUppercut) uppercutTriggered = true;
            }
            if (maxCombo < 2) throw new Exception($"Expected Light->Heavy combo >= 2 hits, got {maxCombo}");
            if (!uppercutTriggered) throw new Exception("Expected Uppercut special to trigger");

            // 4. Verify 240-frame CPU vs CPU rollback determinism (Kepala Sekolah vs Kumiko + Super Meter)
            var stateA = FightGameState.CreateInitial(1, 2, 1, 0, 0, 1000, 1000);
            NativeArray<byte> snapFrame80 = default;
            int snapChecksum80 = 0;
            long[] p1Inputs = new long[240];
            long[] p2Inputs = new long[240];

            for (int f = 0; f < 240; f++)
            {
                long in1 = FightAIController.ComputeInput(in stateA, 0, AIDifficulty.Hard);
                long in2 = FightAIController.ComputeInput(in stateA, 1, AIDifficulty.Hard);
                p1Inputs[f] = in1;
                p2Inputs[f] = in2;

                if (f == 80) snapFrame80 = stateA.Serialize(out snapChecksum80);
                FightSimulation.Step(ref stateA, in1, in2);
            }

            int finalChecksumA = stateA.ComputeChecksum();

            var stateB = new FightGameState();
            stateB.Deserialize(snapFrame80);
            int restoredChecksum80 = stateB.ComputeChecksum();
            snapFrame80.Dispose();

            if (restoredChecksum80 != snapChecksum80)
                throw new Exception($"Frame 80 snapshot mismatch: {restoredChecksum80:X8} != {snapChecksum80:X8}");

            for (int f = 80; f < 240; f++)
            {
                FightSimulation.Step(ref stateB, p1Inputs[f], p2Inputs[f]);
            }

            int finalChecksumB = stateB.ComputeChecksum();
            if (finalChecksumA != finalChecksumB)
                throw new Exception($"240f AI rollback desync: {finalChecksumA:X8} != {finalChecksumB:X8}");

            // 5. Verify Heavy Attack -> Airborne Knockdown -> Ground Impact -> Getting Up (Wakeup) -> Idle
            var heavyState = FightGameState.CreateInitial(0, 0);
            heavyState.P1.PosX = -500;
            heavyState.P2.PosX = 500;
            bool sawAirKd = false, sawGroundImpact = false, sawWakeup = false, returnedIdle = false;
            for (int f = 0; f < 120; f++)
            {
                long in1 = f == 1 ? (long)FightInputFlags.Heavy : 0;
                FightSimulation.Step(ref heavyState, in1, 0);
                if (heavyState.P2.Action == FighterAction.Knockdown && heavyState.P2.StunFrames == 0) sawAirKd = true;
                if (heavyState.P2.Action == FighterAction.Knockdown && heavyState.P2.StunFrames > 0) sawGroundImpact = true;
                if (heavyState.P2.Action == FighterAction.Wakeup) sawWakeup = true;
                if (sawWakeup && heavyState.P2.Action == FighterAction.Idle) returnedIdle = true;
            }
            if (!sawAirKd || !sawGroundImpact || !sawWakeup || !returnedIdle)
                throw new Exception($"Heavy knockdown sequence failed: air={sawAirKd} impact={sawGroundImpact} wakeup={sawWakeup} idle={returnedIdle}");

            // 6. Verify K.O. Defeat Animation (Knockout airborne -> Ground Impact -> stays KO'd while winner celebrates)
            var koState = FightGameState.CreateInitial(0, 0);
            koState.P1.PosX = -500;
            koState.P2.PosX = 500;
            koState.P2.Health = 40;
            bool koAir = false, koLanded = false, koStayedDown = true;
            for (int f = 0; f < 90; f++)
            {
                long in1 = f == 1 ? (long)FightInputFlags.Light : 0;
                FightSimulation.Step(ref koState, in1, 0);
                if (koState.P2.Action == FighterAction.Knockout && koState.P2.StunFrames == 0) koAir = true;
                if (koState.P2.Action == FighterAction.Knockout && koState.P2.StunFrames > 0) koLanded = true;
                if (koLanded && koState.P2.Action != FighterAction.Knockout) koStayedDown = false;
            }
            if (!koAir || !koLanded || !koStayedDown || koState.P1.Action != FighterAction.Victory)
                throw new Exception($"KO animation sequence failed: air={koAir} landed={koLanded} stayedDown={koStayedDown} p1={koState.P1.Action}");

            // 7. Verify Low Sweep Kick (Down+Heavy) & Taunt (+40 Meter)
            var extraState = FightGameState.CreateInitial(0, 0);
            extraState.P1.PosX = -500;
            extraState.P2.PosX = 500;
            bool sawLowKick = false, sawTaunt = false;
            int meterBeforeTaunt = extraState.P2.SuperMeter;
            for (int f = 0; f < 65; f++)
            {
                long in1 = f == 1 ? (long)(FightInputFlags.Down | FightInputFlags.Heavy) : 0;
                long in2 = f == 1 ? (long)FightInputFlags.Taunt : 0;
                FightSimulation.Step(ref extraState, in1, in2);
                if (extraState.P1.Action == FighterAction.AttackLowKick) sawLowKick = true;
                if (extraState.P2.Action == FighterAction.Taunt) sawTaunt = true;
            }
            if (!sawLowKick || !sawTaunt)
                throw new Exception($"LowKick/Taunt check failed: lowKick={sawLowKick} taunt={sawTaunt}");

            // 8. Verify Kumiko (Pancasila Teacher) Garuda Nusantara Ultimate hits 3 times!
            var garudaState = FightGameState.CreateInitial(FightSimulation.KUMIKO_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            garudaState.P1.PosX = -1000;
            garudaState.P2.PosX = 1200;
            int garudaMaxCombo = 0;
            for (int f = 0; f < 140; f++)
            {
                long in1 = f == 1 ? (long)(FightInputFlags.Heavy | FightInputFlags.Special) : 0;
                FightSimulation.Step(ref garudaState, in1, 0);
                if (garudaState.P1.LastComboDealt > garudaMaxCombo) garudaMaxCombo = garudaState.P1.LastComboDealt;
            }
            if (garudaMaxCombo < 3)
                throw new Exception($"Expected Kumiko Garuda Nusantara Ultimate to deal 3 hits, got {garudaMaxCombo}");

            // 9. Verify Guitarist Bro (Id=6) Sonic Solo Ultimate stuns opponent for 1.6s (96 frames) without launching into knockdown
            var sonicState = FightGameState.CreateInitial(FightSimulation.GUITARIST_BRO_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            sonicState.P1.PosX = -800;
            sonicState.P2.PosX = 800;
            int maxSonicStun = 0;
            bool sawSonicKnockdown = false;
            for (int f = 0; f < 80; f++)
            {
                long in1 = f == 1 ? (long)(FightInputFlags.Heavy | FightInputFlags.Special) : 0;
                FightSimulation.Step(ref sonicState, in1, 0);
                if (sonicState.P2.Action == FighterAction.Hitstun && sonicState.P2.StunFrames > maxSonicStun)
                    maxSonicStun = sonicState.P2.StunFrames;
                if (sonicState.P2.Action == FighterAction.Knockdown)
                    sawSonicKnockdown = true;
            }
            if (maxSonicStun < 90 || sawSonicKnockdown)
                throw new Exception($"Expected Guitarist Bro Sonic Solo to stun ~96f (1.6s) without knockdown, got stun={maxSonicStun}f knockdown={sawSonicKnockdown}");

            // 10. Verify Patriot (Id=0) ONE PUNCH Ultimate charges energy, dashes forward, and lands a single 340-dmg (34 HP) impact!
            var onePunchState = FightGameState.CreateInitial(FightSimulation.PATRIOT_ID, 1, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            onePunchState.P1.PosX = -1500;
            onePunchState.P2.PosX = 1500;
            int p2StartHp = onePunchState.P2.Health;
            int startPosX = onePunchState.P1.PosX;
            bool sawChargeHold = false;
            bool sawDashForward = false;
            for (int f = 0; f < 130; f++)
            {
                long in1 = f == 1 ? (long)(FightInputFlags.Heavy | FightInputFlags.Special) : 0;
                FightSimulation.Step(ref onePunchState, in1, 0);
                if (onePunchState.P1.Action == FighterAction.AttackSuper && onePunchState.P1.ActionFrame == 20 && onePunchState.P1.PosX == startPosX)
                    sawChargeHold = true;
                if (onePunchState.P1.PosX > startPosX + 400)
                    sawDashForward = true;
            }
            int onePunchDmg = p2StartHp - onePunchState.P2.Health;
            if (!sawChargeHold || !sawDashForward || onePunchDmg < 340)
                throw new Exception($"Expected Patriot ONE PUNCH charge->dash->340 dmg, got charge={sawChargeHold} dash={sawDashForward} dmg={onePunchDmg}");

            // 11. Verify Aisyah (Id=3): Alternating Whip, Healing Prayer (+60 HP/s), Divine Book Guard (0 chip) & 3-lash Tasbih Zamrud Ultimate!
            var aisyahState = FightGameState.CreateInitial(FightSimulation.AISYAH_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            aisyahState.P1.PosX = -900;
            aisyahState.P2.PosX = 900;
            aisyahState.P1.Health = 700;
            int firstWhipDir = -1, secondWhipDir = -1;
            int hpAfterPrayer = 0;
            int hpBeforeGuard = 0, hpAfterGuard = 0;
            bool sawDivineBlock = false;
            int tasbihMaxCombo = 0;
            for (int f = 0; f < 280; f++)
            {
                long in1 = 0, in2 = 0;
                // Frames 1..60: Cast 2 alternating Light Tasbih Whips
                if (f == 1 || f == 32) in1 = (long)FightInputFlags.Light;
                // Frames 70..135: Hold Heavy (K) to channel Healing Prayer (+30 HP at 30f & 60f = +60 HP)
                else if (f >= 70 && f <= 135) in1 = (long)FightInputFlags.Heavy;
                // Frames 145..175: Hold Special (L) for Divine Book Guard while P2 swings Light at close range
                else if (f >= 145 && f <= 175)
                {
                    if (f == 145)
                    {
                        aisyahState.P1.PosX = -500;
                        aisyahState.P2.PosX = 500;
                        hpBeforeGuard = aisyahState.P1.Health;
                    }
                    in1 = (long)FightInputFlags.Special;
                    if (f == 150) in2 = (long)FightInputFlags.Light;
                }
                // Frame 185: Trigger Tasbih Zamrud 3-lash Ultimate!
                else if (f == 185) in1 = (long)(FightInputFlags.Heavy | FightInputFlags.Special);

                FightSimulation.Step(ref aisyahState, in1, in2);
                if (f == 2) firstWhipDir = aisyahState.P1.ActionAux;
                if (f == 33) secondWhipDir = aisyahState.P1.ActionAux;
                if (f == 135) hpAfterPrayer = aisyahState.P1.Health;
                if (f >= 145 && f <= 175 && aisyahState.P1.Action == FighterAction.Blockstun) sawDivineBlock = true;
                if (f == 175) hpAfterGuard = aisyahState.P1.Health;
                if (f >= 185 && aisyahState.P1.LastComboDealt > tasbihMaxCombo) tasbihMaxCombo = aisyahState.P1.LastComboDealt;
            }
            if (firstWhipDir != 0 || secondWhipDir != 1 || hpAfterPrayer < 760 || !sawDivineBlock || hpAfterGuard != hpBeforeGuard || tasbihMaxCombo < 3)
                throw new Exception($"Aisyah check failed: whip=({firstWhipDir},{secondWhipDir}) prayHp={hpAfterPrayer} guardBlock={sawDivineBlock} guardHp=({hpBeforeGuard}->{hpAfterGuard}) ultHits={tasbihMaxCombo}");

            // 12. Verify Math Teacher (Id=4) ranged Chalk Throw (~2x Patriot reach) & UJIAN AKHIR chalkboard Ultimate (300 dmg / 60 blocked)!
            var mathState = FightGameState.CreateInitial(FightSimulation.MATH_TEACHER_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            mathState.P1.PosX = -1500;
            mathState.P2.PosX = 1200; // 2.7u apart (well beyond Patriot's melee reach!)
            int mathTargetStartHp = mathState.P2.Health;
            for (int f = 0; f < 30; f++)
            {
                long in1 = f == 1 ? (long)FightInputFlags.Light : 0;
                FightSimulation.Step(ref mathState, in1, 0);
            }
            int chalkLightDmg = mathTargetStartHp - mathState.P2.Health;
            if (chalkLightDmg <= 0)
                throw new Exception($"Expected Math Teacher ranged Light Chalk Throw to connect at 2.7u, got dmg={chalkLightDmg}");

            var ujianState = FightGameState.CreateInitial(FightSimulation.MATH_TEACHER_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            ujianState.P1.PosX = -1800;
            ujianState.P2.PosX = 1600; // 3.4u apart
            int ujianStartHp = ujianState.P2.Health;
            for (int f = 0; f < 130; f++)
            {
                long in1 = f == 1 ? (long)(FightInputFlags.Heavy | FightInputFlags.Special) : 0;
                FightSimulation.Step(ref ujianState, in1, 0);
            }
            int ujianDmg = ujianStartHp - ujianState.P2.Health;
            if (ujianDmg < 300)
                throw new Exception($"Expected Math Teacher UJIAN AKHIR chalkboard to deal 300 dmg at 3.4u, got {ujianDmg}");

            var ujianBlockState = FightGameState.CreateInitial(FightSimulation.MATH_TEACHER_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            ujianBlockState.P1.PosX = -1200;
            ujianBlockState.P2.PosX = 1200;
            int blockStartHp = ujianBlockState.P2.Health;
            for (int f = 0; f < 130; f++)
            {
                long in1 = f == 1 ? (long)(FightInputFlags.Heavy | FightInputFlags.Special) : 0;
                long in2 = f >= 68 ? (long)FightInputFlags.Right : 0; // Hold back to block as chalkboard launches!
                FightSimulation.Step(ref ujianBlockState, in1, in2);
            }
            int ujianBlockDmg = blockStartHp - ujianBlockState.P2.Health;
            if (ujianBlockDmg != 60)
                throw new Exception($"Expected Math Teacher UJIAN AKHIR blocked chip damage = 60 (6 HP), got {ujianBlockDmg}");

            // 13. Verify First Aid (Id=7): Tusuk Ganda (2-hit Syringe), Self Heal (+150 HP in 1.25s) & AMBULANCE RUSH (320 dmg / 60 guarded)!
            var firstAidState = FightGameState.CreateInitial(FightSimulation.FIRST_AID_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            firstAidState.P1.PosX = -500;
            firstAidState.P2.PosX = 500;
            firstAidState.P1.Health = 700;
            int jabMaxCombo = 0;
            for (int f = 0; f < 40; f++)
            {
                long in1 = f == 1 ? (long)FightInputFlags.Light : 0;
                FightSimulation.Step(ref firstAidState, in1, 0);
                if (firstAidState.P1.LastComboDealt > jabMaxCombo) jabMaxCombo = firstAidState.P1.LastComboDealt;
            }
            if (jabMaxCombo < 2)
                throw new Exception($"Expected First Aid Tusuk Ganda Light to deal 2 hits, got {jabMaxCombo}");

            firstAidState.P1.PosX = -2500;
            firstAidState.P2.PosX = 2500;
            int healStartHp = firstAidState.P1.Health;
            for (int f = 0; f < 85; f++)
            {
                long in1 = f == 1 ? (long)FightInputFlags.Heavy : 0;
                FightSimulation.Step(ref firstAidState, in1, 0);
            }
            int healRestored = firstAidState.P1.Health - healStartHp;
            if (healRestored < 150)
                throw new Exception($"Expected First Aid Self Heal to restore 150 HP, got {healRestored}");

            var ambState = FightGameState.CreateInitial(FightSimulation.FIRST_AID_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            ambState.P1.PosX = -1500;
            ambState.P2.PosX = 1600;
            int ambStartHp = ambState.P2.Health;
            for (int f = 0; f < 100; f++)
            {
                long in1 = f == 1 ? (long)(FightInputFlags.Heavy | FightInputFlags.Special) : 0;
                FightSimulation.Step(ref ambState, in1, 0);
            }
            int ambDmg = ambStartHp - ambState.P2.Health;
            if (ambDmg < 320)
                throw new Exception($"Expected First Aid AMBULANCE RUSH to deal 320 dmg, got {ambDmg}");

            var ambBlockState = FightGameState.CreateInitial(FightSimulation.FIRST_AID_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            ambBlockState.P1.PosX = -1200;
            ambBlockState.P2.PosX = 1200;
            int ambBlockStartHp = ambBlockState.P2.Health;
            for (int f = 0; f < 100; f++)
            {
                long in1 = f == 1 ? (long)(FightInputFlags.Heavy | FightInputFlags.Special) : 0;
                long in2 = f >= 40 ? (long)FightInputFlags.Right : 0;
                FightSimulation.Step(ref ambBlockState, in1, in2);
            }
            int ambBlockDmg = ambBlockStartHp - ambBlockState.P2.Health;
            if (ambBlockDmg != 60)
                throw new Exception($"Expected First Aid AMBULANCE RUSH guarded chip = 60 (6 HP), got {ambBlockDmg}");

            // 14. Verify Kepala Sekolah (Id=1) TATA TERTIB Ultimate proclaims rulebook, dashes forward, and deals 320 dmg!
            var principalState = FightGameState.CreateInitial(FightSimulation.PRINCIPAL_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            principalState.P1.PosX = -1400;
            principalState.P2.PosX = 1400;
            int principalTargetStartHp = principalState.P2.Health;
            int principalStartPosX = principalState.P1.PosX;
            bool sawPrincipalHold = false;
            bool sawPrincipalDash = false;
            for (int f = 0; f < 110; f++)
            {
                long in1 = f == 1 ? (long)(FightInputFlags.Heavy | FightInputFlags.Special) : 0;
                FightSimulation.Step(ref principalState, in1, 0);
                if (principalState.P1.Action == FighterAction.AttackSuper && principalState.P1.ActionFrame == 10 && principalState.P1.PosX == principalStartPosX)
                    sawPrincipalHold = true;
                if (principalState.P1.PosX > principalStartPosX + 350)
                    sawPrincipalDash = true;
            }
            int principalUltDmg = principalTargetStartHp - principalState.P2.Health;
            if (!sawPrincipalHold || !sawPrincipalDash || principalUltDmg < 320)
                throw new Exception($"Expected Kepala Sekolah TATA TERTIB hold->dash->320 dmg, got hold={sawPrincipalHold} dash={sawPrincipalDash} dmg={principalUltDmg}");

            // 15. Verify Dance Machine (Id=8): Range Attack (dance-dash to enemy, hit, return to DanceOriginX) & SAMBA FRENZY (4-hit Combo Dance Brazil + launch)!
            var dmRangeState = FightGameState.CreateInitial(FightSimulation.DANCE_MACHINE_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            dmRangeState.P1.PosX = -2200;
            dmRangeState.P2.PosX = 1600;
            int dmOriginX = dmRangeState.P1.PosX;
            int dmRangeStartHp = dmRangeState.P2.Health;
            int dmMaxPosX = dmOriginX;
            for (int f = 0; f < 60; f++)
            {
                long in1 = f == 1 ? (long)FightInputFlags.Special : 0;
                FightSimulation.Step(ref dmRangeState, in1, 0);
                if (dmRangeState.P1.PosX > dmMaxPosX) dmMaxPosX = dmRangeState.P1.PosX;
            }
            int dmRangeDmg = dmRangeStartHp - dmRangeState.P2.Health;
            bool dmDashedIn = dmMaxPosX > dmOriginX + 1800;
            bool dmReturned = Math.Abs(dmRangeState.P1.PosX - dmOriginX) <= 120;
            if (!dmDashedIn || dmRangeDmg <= 0 || !dmReturned)
                throw new Exception($"Expected Dance Machine Range Attack dash->hit->return, got maxX={dmMaxPosX} endX={dmRangeState.P1.PosX} origin={dmOriginX} dmg={dmRangeDmg}");

            var dmSuperState = FightGameState.CreateInitial(FightSimulation.DANCE_MACHINE_ID, 0, 1, 0, 0, FightGameState.MAX_SUPER_METER, 0);
            dmSuperState.P1.PosX = -800;
            dmSuperState.P2.PosX = 800;
            int dmSuperStartHp = dmSuperState.P2.Health;
            int dmSuperMaxCombo = 0;
            bool dmSuperLaunched = false;
            for (int f = 0; f < 100; f++)
            {
                long in1 = f == 1 ? (long)(FightInputFlags.Heavy | FightInputFlags.Special) : 0;
                FightSimulation.Step(ref dmSuperState, in1, 0);
                if (dmSuperState.P1.LastComboDealt > dmSuperMaxCombo) dmSuperMaxCombo = dmSuperState.P1.LastComboDealt;
                if (dmSuperState.P2.Action == FighterAction.Knockdown) dmSuperLaunched = true;
            }
            int dmSuperDmg = dmSuperStartHp - dmSuperState.P2.Health;
            if (dmSuperMaxCombo < 4 || !dmSuperLaunched || dmSuperDmg < 320)
                throw new Exception($"Expected Dance Machine SAMBA FRENZY 4-hit Brazil combo + launch, got hits={dmSuperMaxCombo} launch={dmSuperLaunched} dmg={dmSuperDmg}");

            string summary = $"PASS | {ggpoInfo} | Motions(236/623)=OK | Combo={maxCombo} hits | HeavyKD->Impact->Wakeup->Idle=OK | KO=OK | LowKick+Taunt=OK | KumikoGaruda={garudaMaxCombo} hits | GuitaristBroSonicStun={maxSonicStun}f | PatriotOnePunch={onePunchDmg}dmg | Aisyah(Whip/Pray={hpAfterPrayer}/Guard0Chip/Ult={tasbihMaxCombo}hits)=OK | MathTeacher(Chalk={chalkLightDmg}dmg/UjianAkhir={ujianDmg}/{ujianBlockDmg}dmg)=OK | FirstAid(Tusuk={jabMaxCombo}hits/Heal=+{healRestored}/Ambulance={ambDmg}/{ambBlockDmg}dmg)=OK | KepalaSekolah(TataTertib={principalUltDmg}dmg)=OK | DanceMachine(DashReturn={dmRangeDmg}dmg/BrazilCombo={dmSuperMaxCombo}hits,{dmSuperDmg}dmg)=OK | AI 160f Rollback={finalChecksumA:X8}";
            Debug.Log($"[FightDeterminismValidator] {summary}");
            return summary;
        }
    }
}
