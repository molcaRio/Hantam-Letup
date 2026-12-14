using System;
using System.IO;
using Unity.Collections;

namespace FightingGame.Simulation
{
    public enum FighterAction : int
    {
        Idle = 0,
        WalkForward = 1,
        WalkBack = 2,
        Crouch = 3,
        Jump = 4,
        AttackLight = 5,
        AttackHeavy = 6,
        AttackSpecial = 7,   // Fireball (QCF 236 / Special)
        AttackUppercut = 8,  // Rising Dragon (DP 623 / Up+Special)
        AttackSuper = 9,     // Super Art (Double QCF / Heavy+Special @ 100% Meter)
        Hitstun = 10,
        Blockstun = 11,
        Knockdown = 12,
        Wakeup = 13,
        Knockout = 14,
        Victory = 15,
        Taunt = 16,
        AttackLowKick = 17,
        HealingPrayer = 18,  // Aisyah: hold Heavy to channel prayer & restore HP
        DivineGuard = 19,    // Aisyah: hold Special to raise book & emerald ward shield
        SelfHeal = 20        // First Aid: grounded Self Heal (1.25s medical kit heal when HP < MaxHealth)
    }

    public struct FixBox
    {
        public int CenterX;
        public int CenterY;
        public int HalfW;
        public int HalfH;

        public int MinX => CenterX - HalfW;
        public int MaxX => CenterX + HalfW;
        public int MinY => CenterY - HalfH;
        public int MaxY => CenterY + HalfH;

        public bool Overlaps(in FixBox other)
        {
            return MinX < other.MaxX && MaxX > other.MinX &&
                   MinY < other.MaxY && MaxY > other.MinY;
        }
    }

    [Serializable]
    public struct ProjectileState
    {
        public int Active;
        public int PosX;
        public int PosY;
        public int VelX;
        public int RemainingFrames;
        public int HalfW;
        public int HalfH;
    }

    [Serializable]
    public struct FighterState
    {
        public int CharacterId;
        public int PosX;
        public int PosY;
        public int VelX;
        public int VelY;
        public int Facing; // +1 right, -1 left
        public int Health;
        public int MaxHealth;
        public int SuperMeter; // 0..1000
        public FighterAction Action;
        public int ActionFrame;
        public int StunFrames;
        public int InvincibleFrames;
        public int DanceOriginX;
        public int AttackHitConnected; // 0 = none, 1 = hit, 2 = blocked
        public int RoundsWon;
        public int ComboTakenCount; // hits currently being received in a combo
        public int LastComboDealt;  // displayed combo counter for attacker
        public int ComboDisplayTimer;
        public int VariantToggle;   // deterministic alternating attack variant (e.g. Aisyah downward/upward whip)
        public int ActionAux;       // deterministic per-action counter (e.g. prayer heal ticks / multi-lash stage)
        public long PrevInput;
        public MotionInputBuffer MotionBuffer;
        public ProjectileState Projectile;

        public bool IsGrounded => PosY <= 0;
    }

    [Serializable]
    public struct FightGameState
    {
        public const int FIXED_SCALE = 1000;
        public const int MAX_HEALTH = 1000;
        public const int MAX_SUPER_METER = 1000;
        public const int ROUND_TIME_FRAMES = 99 * 60;
        public const int SERIALIZED_SIZE = 400;

        public int FrameNumber;
        public int RoundNumber;
        public int RoundTimerFrames;
        public int HitstopFrames;
        public int SuperFlashFrames;
        public int SuperFlashOwner; // -1 none, 0 P1, 1 P2
        public int RoundOverFrames;
        public int MatchWinner; // -1 none, 0 P1, 1 P2, 2 draw

        // Deterministic hit/block/ground spark state
        public int HitSparkFrames;
        public int HitSparkX;
        public int HitSparkY;
        public int HitSparkBlocked; // 0 = hit, 1 = block, 2 = super, 3 = ground impact dust

        public FighterState P1;
        public FighterState P2;

        public static FightGameState CreateInitial(
            int p1CharId = 0,
            int p2CharId = 2,
            int roundNumber = 1,
            int p1Wins = 0,
            int p2Wins = 0,
            int p1Meter = 0,
            int p2Meter = 0)
        {
            return new FightGameState
            {
                FrameNumber = 0,
                RoundNumber = roundNumber,
                RoundTimerFrames = ROUND_TIME_FRAMES,
                HitstopFrames = 0,
                SuperFlashFrames = 0,
                SuperFlashOwner = -1,
                RoundOverFrames = 0,
                MatchWinner = -1,
                HitSparkFrames = 0,
                HitSparkX = 0,
                HitSparkY = 0,
                HitSparkBlocked = 0,
                P1 = CreateFighter(p1CharId, -2800, 1, p1Wins, p1Meter),
                P2 = CreateFighter(p2CharId, 2800, -1, p2Wins, p2Meter)
            };
        }

        private static FighterState CreateFighter(int charId, int startX, int facing, int roundsWon, int meter)
        {
            ref readonly var profile = ref FighterRoster.Get(charId);
            return new FighterState
            {
                CharacterId = profile.Id,
                PosX = startX,
                PosY = 0,
                VelX = 0,
                VelY = 0,
                Facing = facing,
                Health = profile.MaxHealth,
                MaxHealth = profile.MaxHealth,
                SuperMeter = Math.Clamp(meter, 0, MAX_SUPER_METER),
                Action = FighterAction.Idle,
                ActionFrame = 0,
                StunFrames = 0,
                InvincibleFrames = 0,
                AttackHitConnected = 0,
                RoundsWon = roundsWon,
                ComboTakenCount = 0,
                LastComboDealt = 0,
                ComboDisplayTimer = 0,
                VariantToggle = 0,
                ActionAux = 0,
                PrevInput = 0,
                MotionBuffer = default,
                Projectile = default
            };
        }

        public NativeArray<byte> Serialize(out int checksum)
        {
            using var ms = new MemoryStream(SERIALIZED_SIZE);
            using var bw = new BinaryWriter(ms);

            bw.Write(FrameNumber);
            bw.Write(RoundNumber);
            bw.Write(RoundTimerFrames);
            bw.Write(HitstopFrames);
            bw.Write(SuperFlashFrames);
            bw.Write(SuperFlashOwner);
            bw.Write(RoundOverFrames);
            bw.Write(MatchWinner);
            bw.Write(HitSparkFrames);
            bw.Write(HitSparkX);
            bw.Write(HitSparkY);
            bw.Write(HitSparkBlocked);
            WriteFighter(bw, in P1);
            WriteFighter(bw, in P2);

            byte[] bytes = ms.ToArray();
            checksum = ComputeFnv1aChecksum(bytes);

            var native = new NativeArray<byte>(bytes.Length, Allocator.Persistent);
            native.CopyFrom(bytes);
            return native;
        }

        public void Deserialize(NativeArray<byte> data)
        {
            byte[] bytes = data.ToArray();
            using var ms = new MemoryStream(bytes);
            using var br = new BinaryReader(ms);

            FrameNumber = br.ReadInt32();
            RoundNumber = br.ReadInt32();
            RoundTimerFrames = br.ReadInt32();
            HitstopFrames = br.ReadInt32();
            SuperFlashFrames = br.ReadInt32();
            SuperFlashOwner = br.ReadInt32();
            RoundOverFrames = br.ReadInt32();
            MatchWinner = br.ReadInt32();
            HitSparkFrames = br.ReadInt32();
            HitSparkX = br.ReadInt32();
            HitSparkY = br.ReadInt32();
            HitSparkBlocked = br.ReadInt32();
            P1 = ReadFighter(br);
            P2 = ReadFighter(br);
        }

        public int ComputeChecksum()
        {
            var data = Serialize(out int checksum);
            data.Dispose();
            return checksum;
        }

        private static void WriteFighter(BinaryWriter bw, in FighterState f)
        {
            bw.Write(f.CharacterId);
            bw.Write(f.PosX);
            bw.Write(f.PosY);
            bw.Write(f.VelX);
            bw.Write(f.VelY);
            bw.Write(f.Facing);
            bw.Write(f.Health);
            bw.Write(f.MaxHealth);
            bw.Write(f.SuperMeter);
            bw.Write((int)f.Action);
            bw.Write(f.ActionFrame);
            bw.Write(f.DanceOriginX);
            bw.Write(f.StunFrames);
            bw.Write(f.InvincibleFrames);
            bw.Write(f.AttackHitConnected);
            bw.Write(f.RoundsWon);
            bw.Write(f.ComboTakenCount);
            bw.Write(f.LastComboDealt);
            bw.Write(f.ComboDisplayTimer);
            bw.Write(f.VariantToggle);
            bw.Write(f.ActionAux);
            bw.Write(f.PrevInput);
            f.MotionBuffer.Write(bw);
            bw.Write(f.Projectile.Active);
            bw.Write(f.Projectile.PosX);
            bw.Write(f.Projectile.PosY);
            bw.Write(f.Projectile.VelX);
            bw.Write(f.Projectile.RemainingFrames);
            bw.Write(f.Projectile.HalfW);
            bw.Write(f.Projectile.HalfH);
        }

        private static FighterState ReadFighter(BinaryReader br)
        {
            return new FighterState
            {
                CharacterId = br.ReadInt32(),
                PosX = br.ReadInt32(),
                PosY = br.ReadInt32(),
                VelX = br.ReadInt32(),
                VelY = br.ReadInt32(),
                Facing = br.ReadInt32(),
                Health = br.ReadInt32(),
                MaxHealth = br.ReadInt32(),
                SuperMeter = br.ReadInt32(),
                Action = (FighterAction)br.ReadInt32(),
                ActionFrame = br.ReadInt32(),
                DanceOriginX = br.ReadInt32(),
                StunFrames = br.ReadInt32(),
                InvincibleFrames = br.ReadInt32(),
                AttackHitConnected = br.ReadInt32(),
                RoundsWon = br.ReadInt32(),
                ComboTakenCount = br.ReadInt32(),
                LastComboDealt = br.ReadInt32(),
                ComboDisplayTimer = br.ReadInt32(),
                VariantToggle = br.ReadInt32(),
                ActionAux = br.ReadInt32(),
                PrevInput = br.ReadInt64(),
                MotionBuffer = MotionInputBuffer.Read(br),
                Projectile = new ProjectileState
                {
                    Active = br.ReadInt32(),
                    PosX = br.ReadInt32(),
                    PosY = br.ReadInt32(),
                    VelX = br.ReadInt32(),
                    RemainingFrames = br.ReadInt32(),
                    HalfW = br.ReadInt32(),
                    HalfH = br.ReadInt32()
                }
            };
        }

        private static int ComputeFnv1aChecksum(byte[] bytes)
        {
            unchecked
            {
                uint hash = 2166136261u;
                for (int i = 0; i < bytes.Length; i++)
                {
                    hash ^= bytes[i];
                    hash *= 16777619u;
                }
                return (int)hash;
            }
        }
    }
}
