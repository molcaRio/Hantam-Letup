using UnityEngine;

namespace FightingGame.Simulation
{
    public struct FighterProfile
    {
        public int Id;
        public string Name;
        public string Archetype;
        public string SuperName;
        public int MaxHealth;
        public int WalkForwardSpeed;
        public int WalkBackSpeed;
        public int JumpVelY;
        public int JumpVelX;
        public int ProjectileSpeed;
        public AttackData Light;
        public AttackData Heavy;
        public AttackData Fireball;
        public AttackData Uppercut;
        public AttackData Super;

        // Visual palette (used only by View layer)
        public Color PrimaryColor;
        public Color SecondaryColor;
        public Color AccentColor;
        public Color EnergyColor;
        public int BodyWidthScale;   // 1000 = 1.0x
        public int BodyHeightScale;  // 1000 = 1.0x
    }

    public static class FighterRoster
    {
        public const int COUNT = 9;
        public const int DANCE_MACHINE_ID = 8;
        public const int AISYAH_ID = 3;
        public const int FIRST_AID_ID = 7;

        private static readonly FighterProfile[] Profiles =
        {
            // 0: PATRIOT (replacing Ryujin) - Solar Striker (SMA Patriot - Red Headband, Yellow Energy Orbs & ONE PUNCH Ultimate)
            new FighterProfile
            {
                Id = 0,
                Name = "PATRIOT",
                Archetype = "Solar Striker",
                SuperName = "ONE PUNCH",
                MaxHealth = 1000,
                WalkForwardSpeed = 115,
                WalkBackSpeed = 88,
                JumpVelY = 345,
                JumpVelX = 95,
                ProjectileSpeed = 225,
                Light = new AttackData
                {
                    Startup = 4, Active = 4, Recovery = 8,
                    Damage = 60, ChipDamage = 8, Hitstun = 14, Blockstun = 9, Hitstop = 4,
                    Pushback = 125, ReachX = 920, OffsetY = 1280, HalfW = 460, HalfH = 220
                },
                Heavy = new AttackData
                {
                    Startup = 9, Active = 5, Recovery = 16,
                    Damage = 130, ChipDamage = 22, Hitstun = 22, Blockstun = 14, Hitstop = 7,
                    Pushback = 225, ReachX = 1120, OffsetY = 1120, HalfW = 580, HalfH = 300
                },
                Fireball = new AttackData
                {
                    Startup = 11, Active = 4, Recovery = 20,
                    Damage = 105, ChipDamage = 20, Hitstun = 20, Blockstun = 13, Hitstop = 6,
                    Pushback = 190, ReachX = 950, OffsetY = 1150, HalfW = 340, HalfH = 250
                },
                Uppercut = new AttackData
                {
                    Startup = 4, Active = 10, Recovery = 22,
                    Damage = 155, ChipDamage = 25, Hitstun = 28, Blockstun = 14, Hitstop = 8,
                    Pushback = 210, ReachX = 680, OffsetY = 1550, HalfW = 480, HalfH = 620
                },
                Super = new AttackData
                {
                    // ONE PUNCH: ~1s golden energy charge (18f SuperFlash + 36f Charge) -> rapid dash release -> single 340-dmg (34 HP) shockwave impact!
                    Startup = 36, Active = 10, Recovery = 22,
                    Damage = 340, ChipDamage = 60, Hitstun = 42, Blockstun = 20, Hitstop = 14,
                    Pushback = 420, ReachX = 1480, OffsetY = 1240, HalfW = 940, HalfH = 440
                },
                PrimaryColor = new Color(0.95f, 0.94f, 0.97f, 1f),
                SecondaryColor = new Color(0.36f, 0.37f, 0.42f, 1f),
                AccentColor = new Color(0.92f, 0.16f, 0.16f, 1f),
                EnergyColor = new Color(1.00f, 0.88f, 0.14f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 1: KEPALA SEKOLAH (replacing Kaze) - Crimson Principal (SMA Budi Pekerti - Pukul, Uppercut, Buku Tata Tertib & TATA TERTIB Ultimate)
            new FighterProfile
            {
                Id = 1,
                Name = "KEPALA SEKOLAH",
                Archetype = "Crimson Principal",
                SuperName = "TATA TERTIB",
                MaxHealth = 1120,
                WalkForwardSpeed = 114,
                WalkBackSpeed = 92,
                JumpVelY = 342,
                JumpVelX = 96,
                ProjectileSpeed = 250,
                Light = new AttackData
                {
                    // J — Pukul: heavy-knuckle brawler straight punch
                    Startup = 4, Active = 4, Recovery = 8,
                    Damage = 66, ChipDamage = 10, Hitstun = 15, Blockstun = 9, Hitstop = 4,
                    Pushback = 130, ReachX = 940, OffsetY = 1260, HalfW = 480, HalfH = 230
                },
                Heavy = new AttackData
                {
                    // K — Uppercut: signature ferocious rising Crimson Uppercut!
                    Startup = 8, Active = 6, Recovery = 15,
                    Damage = 148, ChipDamage = 24, Hitstun = 26, Blockstun = 14, Hitstop = 8,
                    Pushback = 245, ReachX = 960, OffsetY = 1420, HalfW = 540, HalfH = 480
                },
                Fireball = new AttackData
                {
                    // L — Buku Tata Tertib: hurled spinning crimson school rulebook
                    Startup = 10, Active = 4, Recovery = 18,
                    Damage = 105, ChipDamage = 20, Hitstun = 20, Blockstun = 13, Hitstop = 6,
                    Pushback = 200, ReachX = 960, OffsetY = 1180, HalfW = 360, HalfH = 260
                },
                Uppercut = new AttackData
                {
                    // W+L / DP — Invincible Crimson Demon Anti-Air Uppercut
                    Startup = 4, Active = 10, Recovery = 20,
                    Damage = 160, ChipDamage = 26, Hitstun = 28, Blockstun = 14, Hitstop = 8,
                    Pushback = 225, ReachX = 720, OffsetY = 1580, HalfW = 500, HalfH = 620
                },
                Super = new AttackData
                {
                    // K+L — TATA TERTIB: Roaring rulebook proclamation (20f) -> Crimson bull-charge -> devastating Uppercut explosion (320 dmg)!
                    Startup = 20, Active = 16, Recovery = 20,
                    Damage = 320, ChipDamage = 60, Hitstun = 40, Blockstun = 20, Hitstop = 14,
                    Pushback = 410, ReachX = 1420, OffsetY = 1320, HalfW = 920, HalfH = 520
                },
                PrimaryColor = new Color(0.72f, 0.56f, 0.36f, 1f),
                SecondaryColor = new Color(0.48f, 0.36f, 0.22f, 1f),
                AccentColor = new Color(0.96f, 0.22f, 0.16f, 1f),
                EnergyColor = new Color(1.00f, 0.32f, 0.12f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 2: PANCASILA TEACHER (Attack: Bintang Melee | Heavy: Summon Banteng Merah | Range: Summon Rantai | Ult: Summon Garuda 3x | Defend: Beringin)
            new FighterProfile
            {
                Id = 2,
                Name = "PANCASILA TEACHER",
                Archetype = "Garuda Guardian",
                MaxHealth = 1100,
                WalkForwardSpeed = 104,
                WalkBackSpeed = 84,
                JumpVelY = 340,
                JumpVelX = 92,
                ProjectileSpeed = 285,
                Light = new AttackData
                {
                    // J — Bintang Melee: Fast golden hologram star burst at wooden pointer melee strike!
                    Startup = 4, Active = 6, Recovery = 9,
                    Damage = 75, ChipDamage = 12, Hitstun = 16, Blockstun = 10, Hitstop = 4,
                    Pushback = 135, ReachX = 1120, OffsetY = 1280, HalfW = 580, HalfH = 340
                },
                Heavy = new AttackData
                {
                    // K — Summon Banteng Merah: Red hologram bull emerging from behind & charging forward!
                    Startup = 10, Active = 18, Recovery = 16,
                    Damage = 145, ChipDamage = 24, Hitstun = 24, Blockstun = 15, Hitstop = 8,
                    Pushback = 285, ReachX = 1800, OffsetY = 1080, HalfW = 780, HalfH = 540
                },
                Fireball = new AttackData
                {
                    // L — Summon Rantai (Range Attack): Golden hologram Sila-2 chain streaking across range!
                    Startup = 10, Active = 5, Recovery = 17,
                    Damage = 100, ChipDamage = 20, Hitstun = 20, Blockstun = 13, Hitstop = 6,
                    Pushback = 210, ReachX = 1120, OffsetY = 1260, HalfW = 560, HalfH = 260
                },
                Uppercut = new AttackData
                {
                    Startup = 5, Active = 10, Recovery = 22,
                    Damage = 160, ChipDamage = 26, Hitstun = 28, Blockstun = 15, Hitstop = 8,
                    Pushback = 230, ReachX = 760, OffsetY = 1600, HalfW = 540, HalfH = 640
                },
                Super = new AttackData
                {
                    Startup = 8, Active = 44, Recovery = 18,
                    Damage = 115, ChipDamage = 20, Hitstun = 24, Blockstun = 14, Hitstop = 7,
                    Pushback = 240, ReachX = 2150, OffsetY = 1220, HalfW = 2450, HalfH = 1120
                },
                PrimaryColor = new Color(0.83f, 0.10f, 0.14f, 1f),
                SecondaryColor = new Color(0.38f, 0.23f, 0.11f, 1f),
                AccentColor = new Color(1.00f, 0.75f, 0.26f, 1f),
                EnergyColor = new Color(1.00f, 0.79f, 0.20f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 3: AISYAH - Tasbih Guardian (Siswi SMA Berhijab - Cambuk Tasbih, Doa Penyembuhan & Perisai Buku)
            new FighterProfile
            {
                Id = 3,
                Name = "AISYAH",
                Archetype = "Tasbih Guardian",
                SuperName = "TASBIH ZAMRUD",
                MaxHealth = 1000,
                WalkForwardSpeed = 120,
                WalkBackSpeed = 106,
                JumpVelY = 350,
                JumpVelX = 104,
                ProjectileSpeed = 290,
                Light = new AttackData
                {
                    // Tasbih Whip (Mid-range alternating downward / upward lash)
                    Startup = 6, Active = 6, Recovery = 12,
                    Damage = 78, ChipDamage = 14, Hitstun = 16, Blockstun = 11, Hitstop = 5,
                    Pushback = 145, ReachX = 1420, OffsetY = 1260, HalfW = 860, HalfH = 310
                },
                Heavy = new AttackData
                {
                    // Standing K = Healing Prayer (channeling); Down+K = Low Tasbih Sweep
                    Startup = 8, Active = 5, Recovery = 15,
                    Damage = 118, ChipDamage = 20, Hitstun = 22, Blockstun = 13, Hitstop = 7,
                    Pushback = 230, ReachX = 1460, OffsetY = 520, HalfW = 880, HalfH = 260
                },
                Fireball = new AttackData
                {
                    // Neutral L = Divine Book Guard (0 chip ward); motion QCF fallback if triggered
                    Startup = 9, Active = 4, Recovery = 15,
                    Damage = 105, ChipDamage = 20, Hitstun = 20, Blockstun = 13, Hitstop = 6,
                    Pushback = 200, ReachX = 1080, OffsetY = 1180, HalfW = 360, HalfH = 240
                },
                Uppercut = new AttackData
                {
                    // Rising Emerald Tasbih Anti-Air Whip
                    Startup = 4, Active = 10, Recovery = 20,
                    Damage = 140, ChipDamage = 22, Hitstun = 26, Blockstun = 13, Hitstop = 8,
                    Pushback = 215, ReachX = 880, OffsetY = 1600, HalfW = 620, HalfH = 640
                },
                Super = new AttackData
                {
                    // TASBIH ZAMRUD - Giant Tasbih 3-Lash Alternating Whip (Down -> Up -> Down Finisher)
                    Startup = 8, Active = 48, Recovery = 14,
                    Damage = 115, ChipDamage = 22, Hitstun = 28, Blockstun = 14, Hitstop = 8,
                    Pushback = 260, ReachX = 1680, OffsetY = 1220, HalfW = 1320, HalfH = 480
                },
                PrimaryColor = new Color(0.92f, 0.96f, 0.94f, 1f),
                SecondaryColor = new Color(0.45f, 0.44f, 0.50f, 1f),
                AccentColor = new Color(0.22f, 0.94f, 0.56f, 1f),
                EnergyColor = new Color(0.22f, 1.00f, 0.59f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 4: MATH TEACHER (replacing Sigma) - Chalk Marksman (SMA Budi Pekerti - Lempar Kapur, VFX Rumus & Ultimate Papan Tulis "UJIAN AKHIR")
            new FighterProfile
            {
                Id = 4,
                Name = "MATH TEACHER",
                Archetype = "Chalk Marksman",
                SuperName = "UJIAN AKHIR",
                MaxHealth = 1000,
                WalkForwardSpeed = 112,
                WalkBackSpeed = 94,
                JumpVelY = 342,
                JumpVelX = 96,
                ProjectileSpeed = 320,
                Light = new AttackData
                {
                    // J — Chalk Throw: fast ranged chalk (~2x Patriot reach, lower damage for balancing)
                    Startup = 5, Active = 10, Recovery = 9,
                    Damage = 50, ChipDamage = 12, Hitstun = 14, Blockstun = 9, Hitstop = 4,
                    Pushback = 125, ReachX = 1850, OffsetY = 1280, HalfW = 440, HalfH = 260
                },
                Heavy = new AttackData
                {
                    // K — Heavy Chalk: longer ranged heavy chalk throw with gold math formula VFX
                    Startup = 9, Active = 14, Recovery = 15,
                    Damage = 105, ChipDamage = 18, Hitstun = 22, Blockstun = 13, Hitstop = 6,
                    Pushback = 215, ReachX = 2250, OffsetY = 1260, HalfW = 480, HalfH = 290
                },
                Fireball = new AttackData
                {
                    // L — Formula Chalk Shot: full-screen flying chalk projectile
                    Startup = 10, Active = 4, Recovery = 17,
                    Damage = 95, ChipDamage = 18, Hitstun = 20, Blockstun = 13, Hitstop = 6,
                    Pushback = 195, ReachX = 1100, OffsetY = 1260, HalfW = 360, HalfH = 240
                },
                Uppercut = new AttackData
                {
                    // Up+L / DP — Rising Knee Counter anti-air
                    Startup = 4, Active = 10, Recovery = 21,
                    Damage = 140, ChipDamage = 24, Hitstun = 26, Blockstun = 14, Hitstop = 7,
                    Pushback = 210, ReachX = 720, OffsetY = 1560, HalfW = 500, HalfH = 600
                },
                Super = new AttackData
                {
                    // UJIAN AKHIR: Summon Pythagoras chalkboard -> write a²+b²=c² (48f) -> hurl spinning board (18f active) -> shatter! 300 dmg (30 HP) / 60 blocked (6 HP)
                    Startup = 48, Active = 18, Recovery = 22,
                    Damage = 300, ChipDamage = 60, Hitstun = 38, Blockstun = 20, Hitstop = 12,
                    Pushback = 410, ReachX = 2400, OffsetY = 1280, HalfW = 740, HalfH = 540
                },
                PrimaryColor = new Color(0.08f, 0.28f, 0.24f, 1f),
                SecondaryColor = new Color(0.28f, 0.27f, 0.30f, 1f),
                AccentColor = new Color(0.95f, 0.78f, 0.24f, 1f),
                EnergyColor = new Color(0.02f, 0.86f, 1.00f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 5: NERD GUY - Stationery Storm (Anak SMA Culun: Buku Jarak Dekat, Jepit Jangka, Lempar Segitiga, Loop 4x Tas, Blok Punggung Tas)
            new FighterProfile
            {
                Id = 5,
                Name = "NERD GUY",
                Archetype = "Stationery Storm",
                SuperName = "STATIONERY STORM",
                MaxHealth = 950,
                WalkForwardSpeed = 124,
                WalkBackSpeed = 108,
                JumpVelY = 362,
                JumpVelX = 110,
                ProjectileSpeed = 320,
                Light = new AttackData
                {
                    // Attack (J): Pakai Buku Jarak Dekat (Close-Range Heavy Textbook Bash)
                    Startup = 4, Active = 4, Recovery = 8,
                    Damage = 62, ChipDamage = 10, Hitstun = 15, Blockstun = 9, Hitstop = 4,
                    Pushback = 125, ReachX = 860, OffsetY = 1240, HalfW = 450, HalfH = 260
                },
                Heavy = new AttackData
                {
                    // Heavy Attack (K): Di Jepit Jangka (Giant Metal Drafting Compass Clamp)
                    Startup = 9, Active = 6, Recovery = 15,
                    Damage = 142, ChipDamage = 24, Hitstun = 25, Blockstun = 15, Hitstop = 9,
                    Pushback = 240, ReachX = 1140, OffsetY = 1200, HalfW = 590, HalfH = 320
                },
                Fireball = new AttackData
                {
                    // Range Attack (L): Melempar Penggaris Segitiga (Spinning Acrylic Set-Square Projectile)
                    Startup = 9, Active = 4, Recovery = 15,
                    Damage = 112, ChipDamage = 22, Hitstun = 21, Blockstun = 13, Hitstop = 6,
                    Pushback = 220, ReachX = 1080, OffsetY = 1180, HalfW = 390, HalfH = 290
                },
                Uppercut = new AttackData
                {
                    // Rising Book/Compass Anti-Air
                    Startup = 4, Active = 9, Recovery = 20,
                    Damage = 142, ChipDamage = 22, Hitstun = 26, Blockstun = 13, Hitstop = 7,
                    Pushback = 200, ReachX = 760, OffsetY = 1540, HalfW = 520, HalfH = 600
                },
                Super = new AttackData
                {
                    // Ultimate (K+L): Lempar Semua Peralatan dari Tas — 4 Loop Barrage (4 x 80 = 320 dmg!)
                    Startup = 8, Active = 54, Recovery = 18,
                    Damage = 80, ChipDamage = 18, Hitstun = 26, Blockstun = 14, Hitstop = 5,
                    Pushback = 380, ReachX = 1850, OffsetY = 1220, HalfW = 1350, HalfH = 540
                },
                PrimaryColor = new Color(0.14f, 0.45f, 0.48f, 1f),
                SecondaryColor = new Color(0.38f, 0.40f, 0.48f, 1f),
                AccentColor = new Color(0.95f, 0.52f, 0.16f, 1f),
                EnergyColor = new Color(0.18f, 0.78f, 1.00f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 6: GUITARIST BRO - Sonic Rocker (Anak SMA Emo - Gitar Elektrik Magenta & Sonic Solo Stun 1.6s)
            new FighterProfile
            {
                Id = 6,
                Name = "GUITARIST BRO",
                Archetype = "Sonic Rocker",
                SuperName = "SONIC SOLO",
                MaxHealth = 980,
                WalkForwardSpeed = 122,
                WalkBackSpeed = 98,
                JumpVelY = 355,
                JumpVelX = 104,
                ProjectileSpeed = 270,
                Light = new AttackData
                {
                    // Playing guitar with medium-range sonic shockwave
                    Startup = 5, Active = 5, Recovery = 9,
                    Damage = 64, ChipDamage = 10, Hitstun = 16, Blockstun = 10, Hitstop = 4,
                    Pushback = 150, ReachX = 1240, OffsetY = 1200, HalfW = 680, HalfH = 290
                },
                Heavy = new AttackData
                {
                    // Overhead-to-horizontal electric guitar smash
                    Startup = 10, Active = 5, Recovery = 16,
                    Damage = 148, ChipDamage = 26, Hitstun = 24, Blockstun = 15, Hitstop = 8,
                    Pushback = 285, ReachX = 1280, OffsetY = 1140, HalfW = 660, HalfH = 340
                },
                Fireball = new AttackData
                {
                    // Power chord sonic shockwave projectile
                    Startup = 10, Active = 4, Recovery = 18,
                    Damage = 108, ChipDamage = 20, Hitstun = 20, Blockstun = 13, Hitstop = 6,
                    Pushback = 200, ReachX = 980, OffsetY = 1160, HalfW = 380, HalfH = 270
                },
                Uppercut = new AttackData
                {
                    // Rising guitar riff anti-air swing
                    Startup = 4, Active = 10, Recovery = 21,
                    Damage = 155, ChipDamage = 25, Hitstun = 27, Blockstun = 14, Hitstop = 8,
                    Pushback = 215, ReachX = 720, OffsetY = 1560, HalfW = 520, HalfH = 620
                },
                Super = new AttackData
                {
                    // SONIC SOLO: Rapid guitar fingering + purple/magenta shockwave stunning enemy for 1.6s (96 frames @ 60fps)
                    Startup = 6, Active = 14, Recovery = 18,
                    Damage = 260, ChipDamage = 52, Hitstun = 96, Blockstun = 20, Hitstop = 12,
                    Pushback = 260, ReachX = 1620, OffsetY = 1200, HalfW = 1120, HalfH = 480,
                    StunsInsteadOfLaunch = true
                },
                PrimaryColor = new Color(0.90f, 0.88f, 0.96f, 1f),
                SecondaryColor = new Color(0.24f, 0.24f, 0.30f, 1f),
                AccentColor = new Color(0.95f, 0.14f, 0.62f, 1f),
                EnergyColor = new Color(0.82f, 0.18f, 1.00f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 7: FIRST AID - PMR Medic (SMA Budi Pekerti - Tusuk Ganda Jarum Suntik, Self Heal & AMBULANCE RUSH Ultimate)
            new FighterProfile
            {
                Id = 7,
                Name = "FIRST AID",
                Archetype = "PMR Medic",
                SuperName = "AMBULANCE RUSH",
                MaxHealth = 1000,
                WalkForwardSpeed = 122,
                WalkBackSpeed = 100,
                JumpVelY = 352,
                JumpVelX = 104,
                ProjectileSpeed = 285,
                Light = new AttackData
                {
                    // J — Tusuk Ganda: rapid 2-hit cyan syringe strike (60 dmg x 2 hits)
                    Startup = 4, Active = 12, Recovery = 8,
                    Damage = 60, ChipDamage = 8, Hitstun = 16, Blockstun = 10, Hitstop = 4,
                    Pushback = 125, ReachX = 960, OffsetY = 1240, HalfW = 540, HalfH = 240
                },
                Heavy = new AttackData
                {
                    // K (when full HP / crouching / combo cancel) — First-Aid Kit Smash; grounded neutral K when hurt -> Self Heal (1.25s)
                    Startup = 8, Active = 5, Recovery = 15,
                    Damage = 132, ChipDamage = 22, Hitstun = 22, Blockstun = 14, Hitstop = 7,
                    Pushback = 235, ReachX = 1100, OffsetY = 1140, HalfW = 590, HalfH = 310
                },
                Fireball = new AttackData
                {
                    // L — Syringe Dart: glowing cyan syringe projectile
                    Startup = 9, Active = 4, Recovery = 16,
                    Damage = 92, ChipDamage = 16, Hitstun = 19, Blockstun = 12, Hitstop = 5,
                    Pushback = 180, ReachX = 980, OffsetY = 1220, HalfW = 360, HalfH = 220
                },
                Uppercut = new AttackData
                {
                    // Up+L / DP — Rising First-Aid Kit Anti-Air Uppercut
                    Startup = 4, Active = 10, Recovery = 20,
                    Damage = 145, ChipDamage = 22, Hitstun = 26, Blockstun = 13, Hitstop = 7,
                    Pushback = 210, ReachX = 720, OffsetY = 1540, HalfW = 500, HalfH = 600
                },
                Super = new AttackData
                {
                    // K+L — AMBULANCE RUSH: Summon speeding emergency ambulance across arena! 320 dmg (32 HP) / 60 guarded (6 HP)
                    Startup = 24, Active = 24, Recovery = 18,
                    Damage = 320, ChipDamage = 60, Hitstun = 40, Blockstun = 20, Hitstop = 14,
                    Pushback = 420, ReachX = 1800, OffsetY = 920, HalfW = 1150, HalfH = 680
                },
                PrimaryColor = new Color(0.96f, 0.96f, 0.98f, 1f),
                SecondaryColor = new Color(0.42f, 0.44f, 0.48f, 1f),
                AccentColor = new Color(0.92f, 0.14f, 0.18f, 1f),
                EnergyColor = new Color(0.16f, 0.92f, 0.96f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },
            // 8: DANCE MACHINE - Street Dancer (Cowok SMA Budi Pekerti - Headset di Leher: Tendang, MJ Dance Kick, Dance Dash & Return, Combo Dance Brazil, Defend Kaki Split Ke Atas)
            new FighterProfile
            {
                Id = DANCE_MACHINE_ID,
                Name = "DANCE MACHINE",
                Archetype = "Street Dancer",
                SuperName = "SAMBA FRENZY",
                MaxHealth = 1000,
                WalkForwardSpeed = 144,
                WalkBackSpeed = 115,
                JumpVelY = 352,
                JumpVelX = 104,
                ProjectileSpeed = 0,
                Light = new AttackData
                {
                    // J — Tendang: fast snappy martial-dance kick
                    Startup = 4, Active = 5, Recovery = 8,
                    Damage = 72, ChipDamage = 8, Hitstun = 16, Blockstun = 10, Hitstop = 4,
                    Pushback = 125, ReachX = 1060, OffsetY = 1240, HalfW = 540, HalfH = 240
                },
                Heavy = new AttackData
                {
                    // K — Dance Tendang ala Michael Jackson: MJ spin & high straight-leg toe kick!
                    Startup = 8, Active = 5, Recovery = 15,
                    Damage = 132, ChipDamage = 22, Hitstun = 22, Blockstun = 14, Hitstop = 7,
                    Pushback = 235, ReachX = 1120, OffsetY = 1360, HalfW = 590, HalfH = 310
                },
                Fireball = new AttackData
                {
                    // L — Range Attack: Dance berlari ke musuh, hantam tendang, lalu dance balik lagi!
                    Startup = 16, Active = 5, Recovery = 18,
                    Damage = 92, ChipDamage = 16, Hitstun = 19, Blockstun = 12, Hitstop = 5,
                    Pushback = 180, ReachX = 980, OffsetY = 1220, HalfW = 360, HalfH = 220
                },
                Uppercut = new AttackData
                {
                    // W+L / DP — Rising Breakdance Anti-Air Kick
                    Startup = 4, Active = 10, Recovery = 20,
                    Damage = 145, ChipDamage = 22, Hitstun = 26, Blockstun = 13, Hitstop = 7,
                    Pushback = 210, ReachX = 720, OffsetY = 1540, HalfW = 500, HalfH = 600
                },
                Super = new AttackData
                {
                    // K+L — SAMBA FRENZY (Combo Dance Brazil): 4-hit Capoeira/Samba beat combo (beats 0..3, 9..12, 18..21, 27..30 -> 340 total dmg!)
                    Startup = 8, Active = 31, Recovery = 18,
                    Damage = 100, ChipDamage = 15, Hitstun = 20, Blockstun = 11, Hitstop = 5,
                    Pushback = 340, ReachX = 1080, OffsetY = 980, HalfW = 780, HalfH = 680
                },
                PrimaryColor = new Color(0.96f, 0.96f, 0.98f, 1f),
                SecondaryColor = new Color(0.42f, 0.44f, 0.48f, 1f),
                AccentColor = new Color(1f, 0.48f, 0.1f, 1f),
                EnergyColor = new Color(0.16f, 0.92f, 0.96f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            }
        };

        public static ref readonly FighterProfile Get(int id)
        {
            if (id < 0 || id >= Profiles.Length) id = 0;
            return ref Profiles[id];
        }
    }
}
