using UnityEngine;

namespace FightingGame.Simulation
{
    public struct FighterProfile
    {
        public int Id;
        public string Name;
        public string Archetype;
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
        public const int COUNT = 6;

        private static readonly FighterProfile[] Profiles =
        {
            // 0: RYUJIN - Balanced Shoto
            new FighterProfile
            {
                Id = 0,
                Name = "RYUJIN",
                Archetype = "Balanced Shoto",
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
                    Startup = 6, Active = 12, Recovery = 22,
                    Damage = 275, ChipDamage = 55, Hitstun = 36, Blockstun = 18, Hitstop = 12,
                    Pushback = 360, ReachX = 1450, OffsetY = 1200, HalfW = 920, HalfH = 440
                },
                PrimaryColor = new Color(0.20f, 0.50f, 0.96f, 1f),
                SecondaryColor = new Color(0.92f, 0.94f, 0.98f, 1f),
                AccentColor = new Color(0.95f, 0.22f, 0.24f, 1f),
                EnergyColor = new Color(0.32f, 0.88f, 1.00f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 1: KAZE - Crimson Principal (Kepala Sekolah - Red Devil Aura)
            new FighterProfile
            {
                Id = 1,
                Name = "KAZE",
                Archetype = "Crimson Principal",
                MaxHealth = 920,
                WalkForwardSpeed = 148,
                WalkBackSpeed = 116,
                JumpVelY = 375,
                JumpVelX = 122,
                ProjectileSpeed = 275,
                Light = new AttackData
                {
                    Startup = 3, Active = 3, Recovery = 7,
                    Damage = 52, ChipDamage = 7, Hitstun = 14, Blockstun = 8, Hitstop = 3,
                    Pushback = 105, ReachX = 880, OffsetY = 1250, HalfW = 450, HalfH = 210
                },
                Heavy = new AttackData
                {
                    Startup = 7, Active = 5, Recovery = 13,
                    Damage = 112, ChipDamage = 18, Hitstun = 21, Blockstun = 13, Hitstop = 6,
                    Pushback = 190, ReachX = 1060, OffsetY = 1160, HalfW = 540, HalfH = 280
                },
                Fireball = new AttackData
                {
                    Startup = 9, Active = 4, Recovery = 17,
                    Damage = 85, ChipDamage = 16, Hitstun = 18, Blockstun = 11, Hitstop = 5,
                    Pushback = 160, ReachX = 900, OffsetY = 1150, HalfW = 310, HalfH = 220
                },
                Uppercut = new AttackData
                {
                    Startup = 3, Active = 9, Recovery = 19,
                    Damage = 135, ChipDamage = 20, Hitstun = 26, Blockstun = 12, Hitstop = 7,
                    Pushback = 185, ReachX = 640, OffsetY = 1520, HalfW = 450, HalfH = 580
                },
                Super = new AttackData
                {
                    Startup = 5, Active = 12, Recovery = 19,
                    Damage = 250, ChipDamage = 48, Hitstun = 34, Blockstun = 16, Hitstop = 11,
                    Pushback = 310, ReachX = 1380, OffsetY = 1200, HalfW = 860, HalfH = 400
                },
                PrimaryColor = new Color(0.68f, 0.58f, 0.42f, 1f),
                SecondaryColor = new Color(0.48f, 0.40f, 0.28f, 1f),
                AccentColor = new Color(0.96f, 0.22f, 0.22f, 1f),
                EnergyColor = new Color(1.00f, 0.22f, 0.20f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 2: KUMIKO - Garuda Guardian (Guru Pendidikan Pancasila)
            new FighterProfile
            {
                Id = 2,
                Name = "KUMIKO",
                Archetype = "Garuda Guardian",
                MaxHealth = 1200,
                WalkForwardSpeed = 92,
                WalkBackSpeed = 72,
                JumpVelY = 315,
                JumpVelX = 78,
                ProjectileSpeed = 190,
                Light = new AttackData
                {
                    Startup = 5, Active = 5, Recovery = 9,
                    Damage = 78, ChipDamage = 12, Hitstun = 16, Blockstun = 11, Hitstop = 5,
                    Pushback = 155, ReachX = 1020, OffsetY = 1320, HalfW = 520, HalfH = 260
                },
                Heavy = new AttackData
                {
                    Startup = 11, Active = 6, Recovery = 18,
                    Damage = 175, ChipDamage = 32, Hitstun = 26, Blockstun = 16, Hitstop = 9,
                    Pushback = 290, ReachX = 1280, OffsetY = 1180, HalfW = 660, HalfH = 360
                },
                Fireball = new AttackData
                {
                    Startup = 14, Active = 4, Recovery = 22,
                    Damage = 135, ChipDamage = 28, Hitstun = 24, Blockstun = 15, Hitstop = 7,
                    Pushback = 240, ReachX = 1020, OffsetY = 1180, HalfW = 400, HalfH = 300
                },
                Uppercut = new AttackData
                {
                    Startup = 5, Active = 11, Recovery = 25,
                    Damage = 190, ChipDamage = 32, Hitstun = 30, Blockstun = 16, Hitstop = 10,
                    Pushback = 260, ReachX = 760, OffsetY = 1620, HalfW = 560, HalfH = 660
                },
                Super = new AttackData
                {
                    Startup = 7, Active = 14, Recovery = 24,
                    Damage = 330, ChipDamage = 65, Hitstun = 40, Blockstun = 20, Hitstop = 14,
                    Pushback = 420, ReachX = 1550, OffsetY = 1240, HalfW = 1000, HalfH = 500
                },
                PrimaryColor = new Color(0.18f, 0.44f, 0.78f, 1f),
                SecondaryColor = new Color(0.14f, 0.19f, 0.30f, 1f),
                AccentColor = new Color(1.00f, 0.80f, 0.22f, 1f),
                EnergyColor = new Color(1.00f, 0.78f, 0.20f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 3: VOLT - Emerald Zoner (Siswi Rohis - Spirit Tasbih Energy)
            new FighterProfile
            {
                Id = 3,
                Name = "VOLT",
                Archetype = "Emerald Zoner",
                MaxHealth = 960,
                WalkForwardSpeed = 118,
                WalkBackSpeed = 104,
                JumpVelY = 350,
                JumpVelX = 102,
                ProjectileSpeed = 305,
                Light = new AttackData
                {
                    Startup = 4, Active = 4, Recovery = 8,
                    Damage = 56, ChipDamage = 9, Hitstun = 14, Blockstun = 9, Hitstop = 4,
                    Pushback = 135, ReachX = 980, OffsetY = 1260, HalfW = 500, HalfH = 220
                },
                Heavy = new AttackData
                {
                    Startup = 8, Active = 5, Recovery = 15,
                    Damage = 122, ChipDamage = 22, Hitstun = 22, Blockstun = 14, Hitstop = 7,
                    Pushback = 245, ReachX = 1220, OffsetY = 1160, HalfW = 620, HalfH = 280
                },
                Fireball = new AttackData
                {
                    Startup = 9, Active = 4, Recovery = 15,
                    Damage = 115, ChipDamage = 24, Hitstun = 21, Blockstun = 14, Hitstop = 6,
                    Pushback = 215, ReachX = 980, OffsetY = 1160, HalfW = 360, HalfH = 240
                },
                Uppercut = new AttackData
                {
                    Startup = 4, Active = 10, Recovery = 21,
                    Damage = 145, ChipDamage = 24, Hitstun = 27, Blockstun = 14, Hitstop = 8,
                    Pushback = 220, ReachX = 720, OffsetY = 1550, HalfW = 500, HalfH = 600
                },
                Super = new AttackData
                {
                    Startup = 6, Active = 14, Recovery = 20,
                    Damage = 290, ChipDamage = 60, Hitstun = 36, Blockstun = 18, Hitstop = 12,
                    Pushback = 380, ReachX = 1650, OffsetY = 1200, HalfW = 1100, HalfH = 420
                },
                PrimaryColor = new Color(0.88f, 0.92f, 0.95f, 1f),
                SecondaryColor = new Color(0.38f, 0.48f, 0.58f, 1f),
                AccentColor = new Color(0.18f, 0.90f, 0.52f, 1f),
                EnergyColor = new Color(0.20f, 0.96f, 0.58f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 4: SIGMA - Math Enforcer (Guru Matematika - Penggaris Kayu & Mathematical Overload)
            new FighterProfile
            {
                Id = 4,
                Name = "SIGMA",
                Archetype = "Math Enforcer",
                MaxHealth = 1040,
                WalkForwardSpeed = 108,
                WalkBackSpeed = 86,
                JumpVelY = 335,
                JumpVelX = 90,
                ProjectileSpeed = 240,
                Light = new AttackData
                {
                    Startup = 4, Active = 4, Recovery = 8,
                    Damage = 62, ChipDamage = 10, Hitstun = 15, Blockstun = 10, Hitstop = 4,
                    Pushback = 140, ReachX = 980, OffsetY = 1280, HalfW = 500, HalfH = 230
                },
                Heavy = new AttackData
                {
                    Startup = 10, Active = 6, Recovery = 16,
                    Damage = 148, ChipDamage = 26, Hitstun = 24, Blockstun = 15, Hitstop = 8,
                    Pushback = 250, ReachX = 1220, OffsetY = 1140, HalfW = 630, HalfH = 340
                },
                Fireball = new AttackData
                {
                    Startup = 11, Active = 4, Recovery = 19,
                    Damage = 112, ChipDamage = 22, Hitstun = 21, Blockstun = 13, Hitstop = 6,
                    Pushback = 205, ReachX = 980, OffsetY = 1160, HalfW = 360, HalfH = 260
                },
                Uppercut = new AttackData
                {
                    Startup = 4, Active = 10, Recovery = 22,
                    Damage = 165, ChipDamage = 28, Hitstun = 28, Blockstun = 15, Hitstop = 8,
                    Pushback = 225, ReachX = 720, OffsetY = 1580, HalfW = 520, HalfH = 620
                },
                Super = new AttackData
                {
                    Startup = 6, Active = 14, Recovery = 22,
                    Damage = 310, ChipDamage = 62, Hitstun = 38, Blockstun = 19, Hitstop = 13,
                    Pushback = 400, ReachX = 1700, OffsetY = 1200, HalfW = 1120, HalfH = 460
                },
                PrimaryColor = new Color(0.94f, 0.48f, 0.16f, 1f),
                SecondaryColor = new Color(0.46f, 0.38f, 0.28f, 1f),
                AccentColor = new Color(1.00f, 0.80f, 0.26f, 1f),
                EnergyColor = new Color(1.00f, 0.72f, 0.18f, 1f),
                BodyWidthScale = 1000,
                BodyHeightScale = 1000
            },

            // 5: GIZMO - Stationery Tactician (Siswa Kutubuku - Penggaris, Jangka & Stationery Barrage)
            new FighterProfile
            {
                Id = 5,
                Name = "GIZMO",
                Archetype = "Stationery Tactician",
                MaxHealth = 940,
                WalkForwardSpeed = 128,
                WalkBackSpeed = 106,
                JumpVelY = 360,
                JumpVelX = 112,
                ProjectileSpeed = 290,
                Light = new AttackData
                {
                    Startup = 3, Active = 4, Recovery = 7,
                    Damage = 54, ChipDamage = 8, Hitstun = 14, Blockstun = 9, Hitstop = 4,
                    Pushback = 120, ReachX = 960, OffsetY = 1260, HalfW = 490, HalfH = 220
                },
                Heavy = new AttackData
                {
                    Startup = 8, Active = 5, Recovery = 15,
                    Damage = 128, ChipDamage = 22, Hitstun = 23, Blockstun = 14, Hitstop = 7,
                    Pushback = 255, ReachX = 1300, OffsetY = 1140, HalfW = 660, HalfH = 300
                },
                Fireball = new AttackData
                {
                    Startup = 9, Active = 4, Recovery = 16,
                    Damage = 110, ChipDamage = 22, Hitstun = 21, Blockstun = 13, Hitstop = 6,
                    Pushback = 220, ReachX = 1120, OffsetY = 1180, HalfW = 420, HalfH = 240
                },
                Uppercut = new AttackData
                {
                    Startup = 4, Active = 9, Recovery = 20,
                    Damage = 140, ChipDamage = 22, Hitstun = 26, Blockstun = 13, Hitstop = 7,
                    Pushback = 200, ReachX = 740, OffsetY = 1540, HalfW = 500, HalfH = 600
                },
                Super = new AttackData
                {
                    Startup = 6, Active = 14, Recovery = 20,
                    Damage = 285, ChipDamage = 58, Hitstun = 36, Blockstun = 18, Hitstop = 12,
                    Pushback = 385, ReachX = 1680, OffsetY = 1200, HalfW = 1080, HalfH = 440
                },
                PrimaryColor = new Color(0.90f, 0.93f, 0.97f, 1f),
                SecondaryColor = new Color(0.24f, 0.34f, 0.50f, 1f),
                AccentColor = new Color(0.24f, 0.76f, 1.00f, 1f),
                EnergyColor = new Color(1.00f, 0.84f, 0.30f, 1f),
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
