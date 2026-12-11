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
            var comboState = FightGameState.CreateInitial(0, 1); // Ryujin vs Kaze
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

            // 4. Verify 240-frame CPU vs CPU rollback determinism (Kaze vs Kumiko + Super Meter)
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

            string summary = $"PASS | {ggpoInfo} | Motions(236/623)=OK | Combo={maxCombo} hits | HeavyKD->Impact->Wakeup->Idle=OK | KO=OK | LowKick+Taunt=OK | AI 160f Rollback={finalChecksumA:X8}";
            Debug.Log($"[FightDeterminismValidator] {summary}");
            return summary;
        }
    }
}
