using System;
using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public enum FighterSpriteStyle
    {
        Ryujin = 0,
        Kaze = 1,
        Kumiko = 2,
        Aisyah = 3,
        Sigma = 4,
        Gizmo = 5,
        GuitaristBro = 6,
        FirstAid = 7,
        DanceMachine = 8
    }

    public class FighterSpriteSet
    {
        public FighterSpriteStyle Style;
        public Sprite[] Idle;
        public Sprite[] Walk;       // GuitaristBro: 2f Stride | Aisyah: 4f Elegant Stride
        public Sprite[] WalkBack;   // Kumiko: 6f Dedicated Retreating / Jalan Mundur Cycle
        public Sprite[] Move;       // Nerd Guy: 4f (Step, Wide Stride, Hunched Crouch, Mid-Air Jump)
        public Sprite[] Jump;       // GuitaristBro: 1f Mid-Air Guitar Jump | Aisyah: 1f Airborne Jump
        public Sprite[] Pray;       // Aisyah: 4f Healing Prayer Channeling
        public Sprite[] Heal;       // FirstAid: 4f Self Heal Medical Treatment
        public Sprite[] Light;      // Ryujin: 6f | Kaze: 12f | Kumiko: 5f | Aisyah: 3f Tasbih Whip (High/Mid/Low) | Sigma: 6f Ruler Strike | Nerd Guy: 4f Lempar Pensil Cepat | GuitaristBro: 3f Guitar Shockwave
        public Sprite[] Heavy;      // Ryujin: 6f | Kaze: 12f | Kumiko: 6f | Sigma: 6f Overhead Slam | Nerd Guy: 4f Lempar Penggaris Berputar
        public Sprite[] Kick;       // Ryujin: 6f | Kumiko: 6f | Sigma: 6f High & Low Kicks
        public Sprite[] Block;      // Ryujin: 6f | Kumiko: 5f | Aisyah: 2f Divine Book Guard | Nerd Guy: 4f Hands-Over-Face Guard
        public Sprite[] Special;    // Nerd Guy: 4f Lempar Alat Tulis dari Tas
        public Sprite[] Hit;        // Ryujin: 6f | Kaze: 12f | Sigma: 6f | Nerd Guy: 4f Recoil
        public Sprite[] Knockdown;  // Sigma: 6f Full Knockdown + Ground Impact + Getting Up
        public Sprite[] Victory;    // Ryujin: 6f | Kaze: 12f | Kumiko: 6f | Sigma: 6f Victory Pose
        public Sprite[] JumpHeavy;  // Ryujin: 6f
        public Sprite[] Ultimate;   // Ryujin: 6f | Kaze: 12f | Kumiko: 6f | Sigma: 6f Math Overload | Nerd Guy: 4f Stationery Storm
        public Sprite[] Taunt;      // Ryujin: 6f
        public Sprite[] HitFX;      // Kaze: 12f Red Impact Burst VFX
        public Texture2D Portrait;

        public bool IsValid => Idle != null && Idle.Length > 0;
    }

    public static class FighterSpriteLibrary
    {
        public const int STEP_12FPS = 5; // 60Hz fixed simulation / 5 = 12 FPS for all 12-frame sprite sheets

        private static bool _initialized;
        private static FighterSpriteSet _ryujinSet;
        private static FighterSpriteSet _kazeSet;
        private static FighterSpriteSet _kumikoSet;
        private static FighterSpriteSet _aisyahSet;
        private static FighterSpriteSet _sigmaSet;
        private static FighterSpriteSet _gizmoSet;
        private static FighterSpriteSet _guitaristBroSet;
        private static FighterSpriteSet _firstAidSet;
        private static FighterSpriteSet _danceMachineSet;

        // First Aid (Id=7) Ambulance Rush & Syringe Dart VFX sprites
        private static Sprite _firstAidAmbulanceVfx;
        private static Sprite _firstAidSyringeVfx;

        // Kumiko (Pancasila Teacher) Hologram VFX sprites
        private static Sprite _kumikoStarVfx;
        private static Sprite _kumikoBantengVfx;
        private static Sprite _kumikoRantaiVfx;
        private static Sprite _kumikoBeringinVfx;
        private static Sprite _kumikoGarudaVfx;

        // Nerd Guy Stationery Throw & Skill VFX sprites (4x anti-aliased)
        private static Sprite _nerdPencilVfx;
        private static Sprite _nerdRulerVfx;
        private static Sprite _nerdEraserVfx;
        private static Sprite _nerdNotebookVfx;
        private static Sprite _nerdSetSquareVfx;
        private static Sprite _nerdCompassArmVfx;
        private static Sprite _nerdCompassVfx;
        private static Sprite _nerdPageVfx;

        // Patriot Solar Orb & ONE PUNCH VFX sprites
        private static Sprite _patriotSolarOrbVfx;
        private static Sprite _patriotSolarMoteVfx;
        private static Sprite _patriotShockwaveRingVfx;
        private static Sprite _patriotEnergyRayVfx;
        private static Sprite _patriotOnePunchBurstVfx;
        private static Sprite _patriotHitSparkVfx;

        // Kepala Sekolah (Id=1) Crimson Rulebook ("TATA TERTIB") VFX sprite
        private static Sprite _principalRulebookVfx;

        // Math Teacher (Id=4) Chalk Stick, Pythagoras Chalkboard Stages & Floating Formula VFX sprites
        private static Sprite _mathChalkVfx;
        private static Sprite[] _mathBoardVfx;
        private static Sprite[] _mathFormulaVfx;

        public static void Reload()
        {
            _initialized = false;
            _ryujinSet = null;
            _kazeSet = null;
            _kumikoSet = null;
            _aisyahSet = null;
            _sigmaSet = null;
            _gizmoSet = null;
            _guitaristBroSet = null;
            _firstAidSet = null;
            _danceMachineSet = null;
            _firstAidAmbulanceVfx = null;
            _firstAidSyringeVfx = null;
            _kumikoStarVfx = null;
            _kumikoBantengVfx = null;
            _kumikoRantaiVfx = null;
            _kumikoBeringinVfx = null;
            _kumikoGarudaVfx = null;
            _nerdPencilVfx = null;
            _nerdRulerVfx = null;
            _nerdEraserVfx = null;
            _nerdNotebookVfx = null;
            _nerdSetSquareVfx = null;
            _nerdCompassArmVfx = null;
            _nerdCompassVfx = null;
            _nerdPageVfx = null;
            _patriotSolarOrbVfx = null;
            _patriotSolarMoteVfx = null;
            _patriotShockwaveRingVfx = null;
            _patriotEnergyRayVfx = null;
            _patriotOnePunchBurstVfx = null;
            _patriotHitSparkVfx = null;
            _principalRulebookVfx = null;
            _mathChalkVfx = null;
            _mathBoardVfx = null;
            _mathFormulaVfx = null;
            EnsureLoaded();
        }

        private static void EnsureLoaded()
        {
            if (_initialized) return;
            _initialized = true;

            var ryujin = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Ryujin,
                Idle = LoadSorted("Sprites/Ryujin/Ryujin_Idle"),
                Light = LoadSorted("Sprites/Ryujin/Ryujin_Light"),
                Heavy = LoadSorted("Sprites/Ryujin/Ryujin_Heavy"),
                Kick = LoadSorted("Sprites/Ryujin/Ryujin_Kick"),
                Block = LoadSorted("Sprites/Ryujin/Ryujin_Block"),
                Hit = LoadSorted("Sprites/Ryujin/Ryujin_Hit"),
                Victory = LoadSorted("Sprites/Ryujin/Ryujin_Victory"),
                JumpHeavy = LoadSorted("Sprites/Ryujin/Ryujin_JumpHeavy"),
                Ultimate = LoadSorted("Sprites/Ryujin/Ryujin_Ultimate"),
                Taunt = LoadSorted("Sprites/Ryujin/Ryujin_Taunt"),
                Portrait = Resources.Load<Texture2D>("Sprites/Ryujin/Ryujin_Portrait")
            };
            if (ryujin.IsValid) _ryujinSet = ryujin;

            var kaze = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Kaze,
                Idle = LoadSorted("Sprites/Kaze/Kaze_Idle"),
                Light = LoadSorted("Sprites/Kaze/Kaze_Light"),
                Heavy = LoadSorted("Sprites/Kaze/Kaze_Heavy"),
                Hit = LoadSorted("Sprites/Kaze/Kaze_Fall"),
                Victory = LoadSorted("Sprites/Kaze/Kaze_Victory"),
                Ultimate = LoadSorted("Sprites/Kaze/Kaze_Ultimate"),
                HitFX = LoadSorted("Sprites/Kaze/Kaze_HitFX"),
                Portrait = Resources.Load<Texture2D>("Sprites/Kaze/Kaze_Portrait")
            };
            if (kaze.IsValid) _kazeSet = kaze;

            var kumiko = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Kumiko,
                Idle = LoadSorted("Sprites/Kumiko/Kumiko_Idle"),
                WalkBack = LoadSortedOrSlice("Sprites/Kumiko/Kumiko_WalkBack", 12, 128f),
                Light = LoadSorted("Sprites/Kumiko/Kumiko_Normal"),
                Heavy = LoadSorted("Sprites/Kumiko/Kumiko_Heavy"),
                Kick = LoadSorted("Sprites/Kumiko/Kumiko_Kick"),
                Block = LoadSorted("Sprites/Kumiko/Kumiko_Defend"),
                Victory = LoadSorted("Sprites/Kumiko/Kumiko_Victory"),
                Ultimate = LoadSorted("Sprites/Kumiko/Kumiko_Ultimate"),
                Portrait = Resources.Load<Texture2D>("Sprites/Kumiko/Kumiko_Portrait")
            };
            if (kumiko.IsValid) _kumikoSet = kumiko;

            var aisyah = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Aisyah,
                Idle = LoadSorted("Sprites/Aisyah/Aisyah_Idle"),
                Walk = LoadSorted("Sprites/Aisyah/Aisyah_Walk"),
                Light = LoadSorted("Sprites/Aisyah/Aisyah_Whip"),
                Block = LoadSorted("Sprites/Aisyah/Aisyah_Block"),
                Pray = LoadSorted("Sprites/Aisyah/Aisyah_Pray"),
                Jump = LoadSorted("Sprites/Aisyah/Aisyah_Jump"),
                Portrait = Resources.Load<Texture2D>("Sprites/Aisyah/Aisyah_Portrait")
            };
            if (aisyah.IsValid) _aisyahSet = aisyah;

            var sigma = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Sigma,
                Idle = LoadSorted("Sprites/Sigma/Sigma_Idle"),
                Light = LoadSorted("Sprites/Sigma/Sigma_Light"),
                Heavy = LoadSorted("Sprites/Sigma/Sigma_Heavy"),
                Kick = LoadSorted("Sprites/Sigma/Sigma_Kick"),
                Hit = LoadSorted("Sprites/Sigma/Sigma_Hit"),
                Knockdown = LoadSorted("Sprites/Sigma/Sigma_Knockdown"),
                Victory = LoadSorted("Sprites/Sigma/Sigma_Victory"),
                Ultimate = LoadSorted("Sprites/Sigma/Sigma_Ultimate"),
                Portrait = Resources.Load<Texture2D>("Sprites/Sigma/Sigma_Portrait")
            };
            if (sigma.IsValid) _sigmaSet = sigma;

            var gizmo = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.Gizmo,
                Idle = LoadSorted("Sprites/Gizmo/Gizmo_Idle"),
                Move = LoadSorted("Sprites/Gizmo/Gizmo_Move"),
                Light = LoadSorted("Sprites/Gizmo/Gizmo_Light"),
                Block = LoadSorted("Sprites/Gizmo/Gizmo_Block"),
                Heavy = LoadSorted("Sprites/Gizmo/Gizmo_Heavy"),
                Special = LoadSorted("Sprites/Gizmo/Gizmo_Special"),
                Hit = LoadSorted("Sprites/Gizmo/Gizmo_Hit"),
                Ultimate = LoadSorted("Sprites/Gizmo/Gizmo_Ultimate"),
                Portrait = Resources.Load<Texture2D>("Sprites/Gizmo/Gizmo_Portrait")
            };
            if (gizmo.IsValid) _gizmoSet = gizmo;

            var guitaristBro = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.GuitaristBro,
                Idle = LoadSorted("Sprites/GuitaristBro/GuitaristBro_Idle"),
                Walk = LoadSorted("Sprites/GuitaristBro/GuitaristBro_Walk"),
                Light = LoadSorted("Sprites/GuitaristBro/GuitaristBro_Light"),
                Heavy = LoadSorted("Sprites/GuitaristBro/GuitaristBro_Heavy"),
                Block = LoadSorted("Sprites/GuitaristBro/GuitaristBro_Block"),
                Jump = LoadSorted("Sprites/GuitaristBro/GuitaristBro_Jump"),
                Ultimate = LoadSorted("Sprites/GuitaristBro/GuitaristBro_Ultimate"),
                Portrait = Resources.Load<Texture2D>("Sprites/GuitaristBro/GuitaristBro_Portrait")
            };
            if (guitaristBro.IsValid) _guitaristBroSet = guitaristBro;

            var firstAid = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.FirstAid,
                Idle = LoadSorted("Sprites/FirstAid/FirstAid_Idle"),
                Walk = LoadSorted("Sprites/FirstAid/FirstAid_Walk"),
                Light = LoadSorted("Sprites/FirstAid/FirstAid_Light"),
                Heavy = LoadSorted("Sprites/FirstAid/FirstAid_Heavy"),
                Heal = LoadSorted("Sprites/FirstAid/FirstAid_Heal"),
                Block = LoadSorted("Sprites/FirstAid/FirstAid_Block"),
                Jump = LoadSorted("Sprites/FirstAid/FirstAid_Jump"),
                Ultimate = LoadSorted("Sprites/FirstAid/FirstAid_Ultimate"),
                Portrait = Resources.Load<Texture2D>("Sprites/FirstAid/FirstAid_Portrait")
            };
            if (firstAid.IsValid) _firstAidSet = firstAid;

            var danceMachine = new FighterSpriteSet
            {
                Style = FighterSpriteStyle.DanceMachine,
                Idle = LoadSorted("Sprites/DanceMachine/DanceMachine_Idle"),
                Walk = LoadSorted("Sprites/DanceMachine/DanceMachine_Walk"),
                Jump = LoadSorted("Sprites/DanceMachine/DanceMachine_Jump"),
                Light = LoadSorted("Sprites/DanceMachine/DanceMachine_Light"),
                Heavy = LoadSorted("Sprites/DanceMachine/DanceMachine_Heavy"),
                Special = LoadSorted("Sprites/DanceMachine/DanceMachine_Special"),
                Ultimate = LoadSorted("Sprites/DanceMachine/DanceMachine_Ultimate"),
                Block = LoadSorted("Sprites/DanceMachine/DanceMachine_Block"),
                Portrait = Resources.Load<Texture2D>("Sprites/DanceMachine/DanceMachine_Portrait")
            };
            if (danceMachine.IsValid) _danceMachineSet = danceMachine;

            _firstAidAmbulanceVfx = LoadSingleVfxSprite("Sprites/FirstAid/FirstAid_VFX_Ambulance", 150f);
            _firstAidSyringeVfx = LoadSingleVfxSprite("Sprites/FirstAid/FirstAid_VFX_Syringe", 150f);

            _kumikoStarVfx = LoadSingleVfxSprite("Sprites/Kumiko/Kumiko_VFX_Star", 128f);
            _kumikoBantengVfx = LoadSingleVfxSprite("Sprites/Kumiko/Kumiko_VFX_Banteng", 180f);
            _kumikoRantaiVfx = LoadSingleVfxSprite("Sprites/Kumiko/Kumiko_VFX_Rantai", 160f);
            _kumikoBeringinVfx = LoadSingleVfxSprite("Sprites/Kumiko/Kumiko_VFX_Beringin", 180f);
            _kumikoGarudaVfx = LoadSingleVfxSprite("Sprites/Kumiko/Kumiko_VFX_Garuda", 170f);

            _nerdPencilVfx = LoadSingleVfxSprite("Sprites/Gizmo/Gizmo_VFX_Pencil", 150f);
            _nerdRulerVfx = LoadSingleVfxSprite("Sprites/Gizmo/Gizmo_VFX_Ruler", 150f);
            _nerdEraserVfx = LoadSingleVfxSprite("Sprites/Gizmo/Gizmo_VFX_Eraser", 160f);
            _nerdNotebookVfx = LoadSingleVfxSprite("Sprites/Gizmo/Gizmo_VFX_Notebook", 165f);
            _nerdSetSquareVfx = LoadSingleVfxSprite("Sprites/Gizmo/Gizmo_VFX_SetSquare", 155f);
            _nerdCompassVfx = LoadSingleVfxSprite("Sprites/Gizmo/Gizmo_VFX_Compass", 155f);
            _nerdPageVfx = LoadSingleVfxSprite("Sprites/Gizmo/Gizmo_VFX_Page", 160f);
            {
                Texture2D armTex = Resources.Load<Texture2D>("Sprites/Gizmo/Gizmo_VFX_CompassArm");
                if (armTex != null)
                {
                    // Hinge pivot sits cleanly at the circular cyan compass joint (x=34 of 220)
                    _nerdCompassArmVfx = Sprite.Create(
                        armTex,
                        new Rect(0, 0, armTex.width, armTex.height),
                        new Vector2(34f / Mathf.Max(1f, armTex.width), 0.5f),
                        140f);
                }
            }

            _patriotSolarOrbVfx = LoadSingleVfxSprite("Sprites/Ryujin/Patriot_VFX_SolarOrb", 0f);
            _patriotSolarMoteVfx = LoadSingleVfxSprite("Sprites/Ryujin/Patriot_VFX_SolarMote", 0f);
            _patriotShockwaveRingVfx = LoadSingleVfxSprite("Sprites/Ryujin/Patriot_VFX_ShockwaveRing", 0f);
            _patriotEnergyRayVfx = LoadSingleVfxSprite("Sprites/Ryujin/Patriot_VFX_EnergyRay", 0f);
            _patriotOnePunchBurstVfx = LoadSingleVfxSprite("Sprites/Ryujin/Patriot_VFX_OnePunchBurst", 0f);
            _patriotHitSparkVfx = LoadSingleVfxSprite("Sprites/Ryujin/Patriot_VFX_HitSpark", 0f);
            _principalRulebookVfx = LoadSingleVfxSprite("Sprites/Kaze/Kaze_VFX_Rulebook", 160f);

            _mathChalkVfx = LoadSingleVfxSprite("Sprites/Sigma/Sigma_VFX_Chalk", 150f);
            _mathBoardVfx = new Sprite[4];
            for (int i = 0; i < 4; i++)
            {
                _mathBoardVfx[i] = LoadSingleVfxSprite($"Sprites/Sigma/Sigma_VFX_Board_{i}", 160f);
            }
            _mathFormulaVfx = new Sprite[6];
            for (int i = 0; i < 6; i++)
            {
                _mathFormulaVfx[i] = LoadSingleVfxSprite($"Sprites/Sigma/Sigma_VFX_Formula_{i}", 140f);
            }
        }

        private static Sprite LoadSingleVfxSprite(string resourcePath, float pixelsPerUnit)
        {
            Texture2D tex = Resources.Load<Texture2D>(resourcePath);
            if (tex == null) return null;
            float ppu = pixelsPerUnit > 0f ? pixelsPerUnit : Mathf.Max(1f, Mathf.Max(tex.width, tex.height));
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
        }

        public static Sprite GetKumikoStarVfx() { EnsureLoaded(); return _kumikoStarVfx; }
        public static Sprite GetKumikoBantengVfx() { EnsureLoaded(); return _kumikoBantengVfx; }
        public static Sprite GetKumikoRantaiVfx() { EnsureLoaded(); return _kumikoRantaiVfx; }
        public static Sprite GetKumikoBeringinVfx() { EnsureLoaded(); return _kumikoBeringinVfx; }
        public static Sprite GetKumikoGarudaVfx() { EnsureLoaded(); return _kumikoGarudaVfx; }

        public static Sprite GetNerdPencilVfx() { EnsureLoaded(); return _nerdPencilVfx; }
        public static Sprite GetNerdRulerVfx() { EnsureLoaded(); return _nerdRulerVfx; }
        public static Sprite GetNerdEraserVfx() { EnsureLoaded(); return _nerdEraserVfx; }
        public static Sprite GetNerdNotebookVfx() { EnsureLoaded(); return _nerdNotebookVfx; }
        public static Sprite GetNerdSetSquareVfx() { EnsureLoaded(); return _nerdSetSquareVfx; }
        public static Sprite GetNerdCompassArmVfx() { EnsureLoaded(); return _nerdCompassArmVfx; }
        public static Sprite GetNerdCompassVfx() { EnsureLoaded(); return _nerdCompassVfx; }
        public static Sprite GetNerdPageVfx() { EnsureLoaded(); return _nerdPageVfx; }

        public static Sprite GetMathChalkVfx() { EnsureLoaded(); return _mathChalkVfx; }
        public static Sprite GetMathBoardVfx(int stage)
        {
            EnsureLoaded();
            if (_mathBoardVfx == null || _mathBoardVfx.Length == 0) return null;
            return _mathBoardVfx[Mathf.Clamp(stage, 0, _mathBoardVfx.Length - 1)];
        }
        public static Sprite GetMathFormulaVfx(int index)
        {
            EnsureLoaded();
            if (_mathFormulaVfx == null || _mathFormulaVfx.Length == 0) return null;
            int idx = ((index % _mathFormulaVfx.Length) + _mathFormulaVfx.Length) % _mathFormulaVfx.Length;
            return _mathFormulaVfx[idx];
        }

        public static Sprite GetPatriotSolarOrbVfx() { EnsureLoaded(); return _patriotSolarOrbVfx; }
        public static Sprite GetPatriotSolarMoteVfx() { EnsureLoaded(); return _patriotSolarMoteVfx; }
        public static Sprite GetPatriotShockwaveRingVfx() { EnsureLoaded(); return _patriotShockwaveRingVfx; }
        public static Sprite GetPatriotEnergyRayVfx() { EnsureLoaded(); return _patriotEnergyRayVfx; }
        public static Sprite GetPatriotOnePunchBurstVfx() { EnsureLoaded(); return _patriotOnePunchBurstVfx; }
        public static Sprite GetPatriotHitSparkVfx() { EnsureLoaded(); return _patriotHitSparkVfx; }
        public static Sprite GetPrincipalRulebookVfx() { EnsureLoaded(); return _principalRulebookVfx; }
        public static Sprite GetFirstAidAmbulanceVfx() { EnsureLoaded(); return _firstAidAmbulanceVfx; }
        public static Sprite GetFirstAidSyringeVfx() { EnsureLoaded(); return _firstAidSyringeVfx; }

        private static Sprite[] LoadSorted(string resourcePath)
        {
            var sprites = Resources.LoadAll<Sprite>(resourcePath);
            if (sprites != null && sprites.Length > 1)
            {
                Array.Sort(sprites, CompareSpriteNames);
            }
            return sprites;
        }

        private static Sprite[] LoadSortedOrSlice(string resourcePath, int frameCount, float pixelsPerUnit)
        {
            var sprites = LoadSorted(resourcePath);
            if (sprites != null && sprites.Length >= frameCount)
            {
                return sprites;
            }

            Texture2D tex = Resources.Load<Texture2D>(resourcePath);
            if (tex == null || frameCount <= 0) return sprites;

            int frameW = tex.width / frameCount;
            if (frameW <= 0) return sprites;

            var sliced = new Sprite[frameCount];
            for (int i = 0; i < frameCount; i++)
            {
                sliced[i] = Sprite.Create(
                    tex,
                    new Rect(i * frameW, 0, frameW, tex.height),
                    new Vector2(0.5f, 0f),
                    pixelsPerUnit);
            }
            return sliced;
        }

        private static int CompareSpriteNames(Sprite a, Sprite b)
        {
            string na = a.name, nb = b.name;
            int ia = na.LastIndexOf('_');
            int ib = nb.LastIndexOf('_');
            if (ia >= 0 && ib >= 0 &&
                int.TryParse(na.Substring(ia + 1), out int numA) &&
                int.TryParse(nb.Substring(ib + 1), out int numB))
            {
                int prefixCmp = string.CompareOrdinal(na.Substring(0, ia), nb.Substring(0, ib));
                if (prefixCmp != 0) return prefixCmp;
                return numA.CompareTo(numB);
            }
            return string.CompareOrdinal(na, nb);
        }

        public static FighterSpriteSet GetSet(int characterId)
        {
            EnsureLoaded();
            if (characterId == 0) return _ryujinSet;
            if (characterId == 1) return _kazeSet;
            if (characterId == 2) return _kumikoSet;
            if (characterId == 3) return _aisyahSet;
            if (characterId == 4) return _sigmaSet;
            if (characterId == 5) return _gizmoSet;
            if (characterId == 6) return _guitaristBroSet;
            if (characterId == 7) return _firstAidSet;
            if (characterId == FighterRoster.DANCE_MACHINE_ID) return _danceMachineSet;
            return null;
        }

        public const float BASE_VISUAL_SCALE = 1.12f;

        /// <summary>
        /// Returns the calibrated in-game sprite visual scale per character so head proportions
        /// remain consistent across all 9 heroes (compensating for hunched/wide stances vs upright stances
        /// when all sheets are packed at 128 PPU with ~260px total frame height).
        /// </summary>
        public static float GetVisualScale(int characterId)
        {
            switch (characterId)
            {
                case 0: return 0.97f; // PATRIOT (Ryujin) — crouched fighting stance (raw head ~47px)
                case 1: return 0.89f; // KEPALA SEKOLAH (Kaze) — wide brawler stance (raw head ~52px)
                case 2: return 0.98f; // PANCASILA TEACHER (Kumiko) — upright (raw head ~46px)
                case 3: return 1.12f; // AISYAH — upright with hijab silhouette (raw head ~37px)
                case 4: return 0.92f; // MATH TEACHER (Sigma) — deep wide martial stance (raw head ~50px)
                case 5: return 0.86f; // NERD GUY (Gizmo) — hunched forward stance (raw head ~52px)
                case 6: return 1.16f; // GUITARIST BRO — upright (raw head ~37px)
                case 7: return 1.07f; // FIRST AID — upright (raw head ~42px)
                case FighterRoster.DANCE_MACHINE_ID: return 1.22f; // DANCE MACHINE — tall upright (raw head ~35px)
                default: return BASE_VISUAL_SCALE;
            }
        }

        public static Texture2D GetPortrait(int characterId)
        {
            var set = GetSet(characterId);
            return set != null ? set.Portrait : null;
        }

        public static Sprite[] GetHitVfxFrames()
        {
            EnsureLoaded();
            return _kazeSet != null ? _kazeSet.HitFX : null;
        }

        public static Sprite ResolveFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            if (set.Style == FighterSpriteStyle.Kaze)
            {
                return ResolveKazeFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.Kumiko)
            {
                return ResolveKumikoFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.Aisyah)
            {
                return ResolveAisyahFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.Sigma)
            {
                return ResolveSigmaFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.Gizmo)
            {
                return ResolveGizmoFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.GuitaristBro)
            {
                return ResolveGuitaristBroFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.FirstAid)
            {
                return ResolveFirstAidFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            if (set.Style == FighterSpriteStyle.DanceMachine)
            {
                return ResolveDanceMachineFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
            }
            return ResolveRyujinFrame(set, in state, in profile, out extraTiltDeg, out extraOffsetY);
        }

        private static Sprite ResolveDanceMachineFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            // Dance Machine (Id=8) — ALL sheets 12-frame (4x3 @ 12 FPS, STEP_12FPS = 5):
            // Light: Tendang | Heavy: Dance Tendang ala Michael Jackson | Special: Dance Berlari ke Musuh & Balik Lagi | Super: Combo Dance Brazil | Block: [0..5] Kaki Split Defend, [6..11] Hit/Recoil
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);
            int step12 = f / STEP_12FPS;

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, step12);

                case FighterAction.WalkForward:
                {
                    extraTiltDeg = -3.5f;
                    return Pick(set.Walk, step12 % 12, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    // Moonwalk-groove retreat @ 12 FPS!
                    extraTiltDeg = 3.5f;
                    return Pick(set.Walk, 11 - (step12 % 12), set.Idle);
                }

                case FighterAction.Crouch:
                    extraOffsetY = -0.10f;
                    extraTiltDeg = -6f;
                    return Pick(set.Idle, 3 + Math.Min(2, step12), set.Idle);

                case FighterAction.Jump:
                {
                    if (step12 == 0) return Pick(set.Jump, 0, set.Idle);
                    if (state.VelY > 110) return Pick(set.Jump, Math.Min(3, 1 + step12), set.Idle);
                    if (state.VelY > -60) return Pick(set.Jump, 4 + (step12 % 3), set.Idle);
                    return Pick(set.Jump, Math.Min(11, 7 + (step12 % 5)), set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // J — Tendang (12f @ 12 FPS)
                    if (!state.IsGrounded)
                    {
                        extraTiltDeg = -10f;
                        return Pick(set.Light, Math.Clamp(4 + step12, 4, 8), set.Jump ?? set.Idle);
                    }
                    int idx = MapProgress(f, Math.Max(1, profile.Light.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    // K — Dance Tendang ala Michael Jackson (12f @ 12 FPS)
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Heavy, idx, set.Light ?? set.Idle);
                }

                case FighterAction.AttackLowKick:
                {
                    // S+K — Breakdance low sweep kick (12f)
                    extraTiltDeg = -12f;
                    extraOffsetY = -0.10f;
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackSpecial:
                {
                    // L — Range Attack: Dance berlari ke musuh -> slide-kick -> moonwalk balik lagi (12f)
                    int startup = profile.Fireball.Startup;
                    int activeEnd = startup + profile.Fireball.Active;
                    if (f < startup)
                    {
                        extraTiltDeg = -8f;
                        return Pick(set.Special, MapProgress(f, Math.Max(1, startup), 3), set.Walk ?? set.Idle);
                    }
                    if (f < activeEnd + 2)
                    {
                        extraTiltDeg = -10f;
                        return Pick(set.Special, 3 + MapProgress(f - startup, Math.Max(1, profile.Fireball.Active + 2), 3), set.Light ?? set.Idle);
                    }
                    int rem = Math.Max(1, profile.Fireball.TotalFrames - (activeEnd + 2));
                    extraTiltDeg = 6f;
                    return Pick(set.Special, 6 + MapProgress(f - (activeEnd + 2), rem, 6), set.Walk ?? set.Idle);
                }

                case FighterAction.AttackUppercut:
                {
                    // W+L / DP — Rising Breakdance Anti-Air Kick (12f)
                    int idx = MapProgress(f, Math.Max(1, profile.Uppercut.TotalFrames), 12);
                    if (f >= profile.Uppercut.Startup && f < profile.Uppercut.Startup + profile.Uppercut.Active)
                        extraTiltDeg = -10f;
                    return Pick(set.Heavy, idx, set.Jump ?? set.Idle);
                }

                case FighterAction.AttackSuper:
                {
                    // K+L — SAMBA FRENZY (Combo Dance Brazil, 12f @ 12 FPS):
                    // Startup (0..2) -> Beat 1 (3..5) -> Beat 2 (6..8) -> Beat 3 flurry (3..8 @ 12 FPS) -> Beat 4 Finisher (9..11)
                    int startup = profile.Super.Startup;
                    if (f < startup) return Pick(set.Ultimate, MapProgress(f, Math.Max(1, startup), 3), set.Idle);
                    int beat = f - startup;
                    if (beat < 9)
                    {
                        extraTiltDeg = -8f;
                        return Pick(set.Ultimate, 3 + MapProgress(beat, 9, 3), set.Light ?? set.Idle);
                    }
                    if (beat < 18)
                    {
                        extraTiltDeg = 8f;
                        extraOffsetY = 0.05f;
                        return Pick(set.Ultimate, 6 + MapProgress(beat - 9, 9, 3), set.Heavy ?? set.Idle);
                    }
                    if (beat < 27)
                    {
                        int spin = ((beat - 18) / STEP_12FPS) % 2;
                        extraTiltDeg = spin == 0 ? -10f : 10f;
                        extraOffsetY = 0.05f;
                        return Pick(set.Ultimate, spin == 0 ? 4 : 7, set.Heavy ?? set.Idle);
                    }
                    if (beat < profile.Super.Active + 6)
                    {
                        extraTiltDeg = -12f;
                        extraOffsetY = 0.10f;
                        return Pick(set.Ultimate, 9 + Math.Min(2, (beat - 27) / STEP_12FPS), set.Heavy ?? set.Idle);
                    }
                    return Pick(set.Idle, 6, set.Idle);
                }

                case FighterAction.Blockstun:
                    // Defend — Kaki Split Ke Atas (Block[0..5] @ 12 FPS)
                    return Pick(set.Block, Math.Min(5, step12), set.Idle);

                case FighterAction.Hitstun:
                    extraTiltDeg = state.IsGrounded ? 10f : 24f;
                    extraOffsetY = state.IsGrounded ? 0.01f : 0.08f;
                    return Pick(set.Block, 6 + Math.Min(5, step12), set.Idle);

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 46f : 74f;
                        extraOffsetY = 0.22f;
                        return Pick(set.Block, 7 + Math.Min(2, step12), set.Idle);
                    }
                    float bounce = f < 8 ? Mathf.Sin(f * 0.45f) * 0.12f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.24f + bounce;
                    return Pick(set.Block, 9 + Math.Min(2, step12), set.Idle);
                }

                case FighterAction.Wakeup:
                    if (f < 10) { extraOffsetY = -0.07f; return Pick(set.Idle, 3 + Math.Min(2, step12), set.Idle); }
                    return Pick(set.Idle, 0, set.Idle);

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 50f : 76f;
                        extraOffsetY = 0.24f;
                        return Pick(set.Block, 7 + Math.Min(2, step12), set.Idle);
                    }
                    float bounce = f < 10 ? Mathf.Sin(f * 0.38f) * 0.14f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.22f + bounce;
                    return Pick(set.Block, 10 + Math.Min(1, step12), set.Idle);
                }

                case FighterAction.Victory:
                {
                    // Victory dance celebration @ 12 FPS!
                    if (step12 < 4) return Pick(set.Idle, 6 + (step12 % 3), set.Idle);
                    if (step12 < 10) return Pick(set.Heavy, 6 + ((step12 - 4) % 6), set.Idle);
                    if (step12 < 16) return Pick(set.Ultimate, 6 + ((step12 - 10) % 6), set.Idle);
                    return PickLoop(set.Idle, step12);
                }

                case FighterAction.Taunt:
                    return PickLoop(set.Idle, step12);

                default:
                    return PickLoop(set.Idle, step12);
            }
        }

        private static Sprite ResolveFirstAidFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            // First Aid (Id=7) — ALL sheets 12-frame (4x3 @ 12 FPS, STEP_12FPS = 5):
            // Block: [0..5] Shield Block, [6..11] Hit/Recoil
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);
            int step12 = f / STEP_12FPS;

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, step12);

                case FighterAction.WalkForward:
                    extraTiltDeg = -2.5f;
                    return Pick(set.Walk, step12 % 12, set.Idle);

                case FighterAction.WalkBack:
                    extraTiltDeg = 2.0f;
                    return Pick(set.Walk, 11 - (step12 % 12), set.Idle);

                case FighterAction.Crouch:
                    extraOffsetY = -0.08f;
                    return Pick(set.Heal, Math.Min(2, step12), set.Idle);

                case FighterAction.Jump:
                {
                    if (step12 == 0) return Pick(set.Jump, 0, set.Idle);
                    if (state.VelY > 110) return Pick(set.Jump, Math.Min(3, 1 + step12), set.Idle);
                    if (state.VelY > -60) return Pick(set.Jump, 4 + (step12 % 3), set.Idle);
                    return Pick(set.Jump, Math.Min(11, 7 + (step12 % 5)), set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // Tusuk Ganda (12f): windup (0..2) -> Jab 1 (3..5) -> coil (2) -> Jab 2 (6..8) -> recover (9..11)
                    if (!state.IsGrounded) return Pick(set.Light, Math.Clamp(5 + step12, 5, 9), set.Jump);
                    if (f < FightSimulation.FIRST_AID_JAB1_START)
                        return Pick(set.Light, MapProgress(f, Math.Max(1, FightSimulation.FIRST_AID_JAB1_START), 3), set.Idle);
                    if (f <= FightSimulation.FIRST_AID_JAB1_END)
                        return Pick(set.Light, 3 + MapProgress(f - FightSimulation.FIRST_AID_JAB1_START, Math.Max(1, FightSimulation.FIRST_AID_JAB1_END - FightSimulation.FIRST_AID_JAB1_START + 1), 3), set.Idle);
                    if (f < FightSimulation.FIRST_AID_JAB2_START)
                        return Pick(set.Light, 2, set.Idle);
                    if (f <= FightSimulation.FIRST_AID_JAB2_END)
                        return Pick(set.Light, 6 + MapProgress(f - FightSimulation.FIRST_AID_JAB2_START, Math.Max(1, FightSimulation.FIRST_AID_JAB2_END - FightSimulation.FIRST_AID_JAB2_START + 1), 3), set.Idle);
                    return Pick(set.Light, 9 + Math.Min(2, (f - FightSimulation.FIRST_AID_JAB2_END) / 3), set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    extraTiltDeg = -9f;
                    extraOffsetY = -0.09f;
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackSpecial:
                {
                    int idx = MapProgress(f, Math.Max(1, profile.Fireball.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackUppercut:
                {
                    if (f < profile.Uppercut.Startup) return Pick(set.Heavy, MapProgress(f, Math.Max(1, profile.Uppercut.Startup), 3), set.Idle);
                    if (f < profile.Uppercut.Startup + profile.Uppercut.Active)
                    {
                        extraTiltDeg = -8f;
                        return Pick(set.Jump, 2 + Math.Min(4, (f - profile.Uppercut.Startup) / STEP_12FPS), set.Heavy);
                    }
                    return Pick(set.Heavy, 9 + Math.Min(2, (f - (profile.Uppercut.Startup + profile.Uppercut.Active)) / STEP_12FPS), set.Idle);
                }

                case FighterAction.SelfHeal:
                    // Self Heal (1.25s = 75f) smoothly cycling all 12 Heal frames @ 12 FPS!
                    return PickLoop(set.Heal, step12);

                case FighterAction.AttackSuper:
                {
                    // AMBULANCE RUSH (12f @ 12 FPS)
                    int startup = profile.Super.Startup;
                    if (f < startup) return Pick(set.Ultimate, MapProgress(f, Math.Max(1, startup), 5), set.Idle);
                    if (f < startup + profile.Super.Active)
                        return Pick(set.Ultimate, 5 + MapProgress(f - startup, Math.Max(1, profile.Super.Active), 4), set.Idle);
                    return Pick(set.Ultimate, 9 + Math.Min(2, (f - (startup + profile.Super.Active)) / STEP_12FPS), set.Idle);
                }

                case FighterAction.Blockstun:
                    return Pick(set.Block, Math.Min(5, step12), set.Idle);

                case FighterAction.Hitstun:
                    extraTiltDeg = state.IsGrounded ? 10f : 24f;
                    extraOffsetY = state.IsGrounded ? 0.01f : 0.08f;
                    return Pick(set.Block, 6 + Math.Min(5, step12), set.Idle);

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 46f : 74f;
                        extraOffsetY = 0.22f;
                        return Pick(set.Block, 7 + Math.Min(2, step12), set.Idle);
                    }
                    float bounce = f < 8 ? Mathf.Sin(f * 0.45f) * 0.12f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.24f + bounce;
                    return Pick(set.Block, 9 + Math.Min(2, step12), set.Idle);
                }

                case FighterAction.Wakeup:
                    if (f < 10) { extraOffsetY = -0.07f; return Pick(set.Heal, Math.Min(2, step12), set.Idle); }
                    return Pick(set.Idle, 0, set.Idle);

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 50f : 76f;
                        extraOffsetY = 0.24f;
                        return Pick(set.Block, 7 + Math.Min(2, step12), set.Idle);
                    }
                    float bounce = f < 10 ? Mathf.Sin(f * 0.38f) * 0.14f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.22f + bounce;
                    return Pick(set.Block, 10 + Math.Min(1, step12), set.Idle);
                }

                case FighterAction.Victory:
                {
                    if (step12 < 5) return Pick(set.Ultimate, Math.Min(4, step12), set.Idle);
                    if (step12 < 12) return Pick(set.Heal, (step12 - 5) % 12, set.Idle);
                    return Pick(set.Ultimate, Math.Min(11, 8 + ((step12 - 12) % 4)), set.Idle);
                }

                case FighterAction.Taunt:
                    return Pick(set.Ultimate, Math.Min(11, step12), set.Idle);

                default:
                    return PickLoop(set.Idle, step12);
            }
        }

        private static Sprite ResolveGuitaristBroFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            // Guitarist Bro (Id=6) — ALL sheets 12-frame (4x3 @ 12 FPS, STEP_12FPS = 5):
            // Block: [0..5] Vertical Electric Guitar Shield Guard, [6..11] Hit/Recoil
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);
            int step12 = f / STEP_12FPS;

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, step12);

                case FighterAction.WalkForward:
                    extraTiltDeg = -3.0f;
                    return Pick(set.Walk, step12 % 12, set.Idle);

                case FighterAction.WalkBack:
                    extraTiltDeg = 2.5f;
                    return Pick(set.Walk, 11 - (step12 % 12), set.Idle);

                case FighterAction.Crouch:
                    extraOffsetY = -0.10f;
                    return Pick(set.Light, 4 + Math.Min(1, step12), set.Idle);

                case FighterAction.Jump:
                {
                    if (step12 == 0) return Pick(set.Jump, 0, set.Idle);
                    if (state.VelY > 110) return Pick(set.Jump, Math.Min(3, 1 + step12), set.Idle);
                    if (state.VelY > -60) return Pick(set.Jump, 4 + (step12 % 3), set.Idle);
                    return Pick(set.Jump, Math.Min(11, 7 + (step12 % 5)), set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // Playing electric guitar with medium-range shockwave (12f @ 12 FPS)!
                    if (!state.IsGrounded) return Pick(set.Jump, 4 + (step12 % 3), set.Light);
                    int idx = MapProgress(f, Math.Max(1, profile.Light.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    // Overhead guitar raise -> Full horizontal guitar smash (12f @ 12 FPS)!
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    // Low sweeping guitar bash (12f)
                    extraTiltDeg = -10f;
                    extraOffsetY = -0.09f;
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackSpecial:
                {
                    // Power chord sonic shockwave projectile cast (12f)
                    int idx = MapProgress(f, Math.Max(1, profile.Fireball.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackUppercut:
                {
                    // Rising guitar riff anti-air (12f)
                    if (f < profile.Uppercut.Startup) return Pick(set.Heavy, MapProgress(f, Math.Max(1, profile.Uppercut.Startup), 3), set.Idle);
                    if (f < profile.Uppercut.Startup + profile.Uppercut.Active)
                    {
                        extraTiltDeg = -8f;
                        return Pick(set.Jump, 2 + Math.Min(4, (f - profile.Uppercut.Startup) / STEP_12FPS), set.Heavy);
                    }
                    return Pick(set.Light, 8 + Math.Min(3, (f - (profile.Uppercut.Startup + profile.Uppercut.Active)) / STEP_12FPS), set.Idle);
                }

                case FighterAction.AttackSuper:
                {
                    // SONIC SOLO (12f @ 12 FPS): Grip (0..2) -> Rapid Guitar Fingering & Solo Climax (3..8) -> Sonic Release (9..11)!
                    if (f < profile.Super.Startup)
                        return Pick(set.Ultimate, MapProgress(f, Math.Max(1, profile.Super.Startup), 3), set.Idle);
                    if (f < profile.Super.Startup + profile.Super.Active)
                    {
                        int rel = f - profile.Super.Startup;
                        int shredIdx = 3 + ((rel / 2) % 6); // crisp high-energy shred across frames 3..8!
                        extraOffsetY = (shredIdx % 2 == 1) ? 0.025f : 0f;
                        return Pick(set.Ultimate, shredIdx, set.Light);
                    }
                    return Pick(set.Ultimate, 9 + Math.Min(2, (f - (profile.Super.Startup + profile.Super.Active)) / STEP_12FPS), set.Idle);
                }

                case FighterAction.Blockstun:
                    // Vertical electric guitar shield guard (Block[0..5] @ 12 FPS)!
                    return Pick(set.Block, Math.Min(5, step12), set.Idle);

                case FighterAction.Hitstun:
                    extraTiltDeg = state.IsGrounded ? 10f : 26f;
                    extraOffsetY = state.IsGrounded ? 0.01f : 0.08f;
                    return Pick(set.Block, 6 + Math.Min(5, step12), set.Idle);

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 46f : 74f;
                        extraOffsetY = 0.22f;
                        return Pick(set.Block, 7 + Math.Min(2, step12), set.Idle);
                    }
                    float bounce = f < 8 ? Mathf.Sin(f * 0.45f) * 0.12f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.24f + bounce;
                    return Pick(set.Block, 9 + Math.Min(2, step12), set.Idle);
                }

                case FighterAction.Wakeup:
                    if (f < 10) { extraOffsetY = -0.07f; return Pick(set.Block, Math.Min(2, step12), set.Idle); }
                    return Pick(set.Idle, 0, set.Idle);

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 50f : 76f;
                        extraOffsetY = 0.24f;
                        return Pick(set.Block, 7 + Math.Min(2, step12), set.Idle);
                    }
                    float bounce = f < 10 ? Mathf.Sin(f * 0.38f) * 0.14f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.22f + bounce;
                    return Pick(set.Block, 10 + Math.Min(1, step12), set.Idle);
                }

                case FighterAction.Victory:
                {
                    // Rock star guitar victory riff @ 12 FPS!
                    if (step12 < 4) return Pick(set.Light, 3 + step12, set.Idle);
                    if (step12 < 10) return Pick(set.Ultimate, 6 + ((step12 - 4) % 6), set.Idle);
                    if (step12 < 16) return Pick(set.Heavy, (step12 - 10) % 3, set.Idle);
                    return PickLoop(set.Idle, step12);
                }

                case FighterAction.Taunt:
                    return Pick(set.Ultimate, Math.Min(11, step12), set.Idle);

                default:
                    return PickLoop(set.Idle, step12);
            }
        }

        private static Sprite ResolveSigmaFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            // Math Teacher (Id=4) — ALL sheets 12-frame (4x3 @ 12 FPS, STEP_12FPS = 5):
            // Kick: [0..5] High Knee / Uppercut, [6..11] Low Sweep / Crouch / Jump
            // Victory: [0..5] Proud Teacher Victory, [6..11] Dedicated Two-Arm Guard
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);
            int step12 = f / STEP_12FPS;

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, step12);

                case FighterAction.WalkForward:
                {
                    int step = step12 % 8;
                    extraTiltDeg = -2.5f;
                    extraOffsetY = (step % 2 == 1) ? 0.035f : 0f;
                    if (step == 1 || step == 5) return Pick(set.Kick, 2, set.Idle);
                    return Pick(set.Idle, (step * 3) % 12, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    int step = step12 % 8;
                    extraTiltDeg = 2.0f;
                    extraOffsetY = (step % 2 == 1) ? 0.025f : 0f;
                    if (step == 2 || step == 6) return Pick(set.Kick, 1, set.Idle);
                    return Pick(set.Idle, 11 - ((step * 3) % 12), set.Idle);
                }

                case FighterAction.Crouch:
                    extraOffsetY = -0.10f;
                    return Pick(set.Kick, 6 + Math.Min(1, step12), set.Idle);

                case FighterAction.Jump:
                    extraTiltDeg = state.VelY > 60 ? -5f : 3f;
                    return Pick(set.Kick, state.VelY > 30 ? 6 : 7, set.Idle);

                case FighterAction.AttackLight:
                {
                    // J — Chalk Throw (12f @ 12 FPS)
                    int idx = MapProgress(f, Math.Max(1, profile.Light.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    if (!state.IsGrounded)
                    {
                        int aIdx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 6);
                        return Pick(set.Kick, aIdx, set.Heavy);
                    }
                    // K — Heavy Chalk (12f @ 12 FPS)
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    // Low sweeping chalk strike (Kick[6..11])
                    extraOffsetY = -0.06f;
                    int kIdx = 6 + MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 6);
                    return Pick(set.Kick, kIdx, set.Heavy);
                }

                case FighterAction.AttackSpecial:
                {
                    // L — Formula Chalk Shot projectile cast (12f)
                    int idx = MapProgress(f, Math.Max(1, profile.Fireball.TotalFrames), 12);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackUppercut:
                {
                    // Up+L / DP — Rising High Knee Strike Anti-Air (Kick[0..5])
                    int uIdx = MapProgress(f, Math.Max(1, profile.Uppercut.TotalFrames), 6);
                    return Pick(set.Kick, uIdx, set.Heavy);
                }

                case FighterAction.AttackSuper:
                {
                    // UJIAN AKHIR (12f @ 12 FPS): Summon (0..1) -> Write a²+b²=c² (2..5 @ 12 FPS) -> Windup (6..7) -> Hurl Board (8..9) -> Finish (10..11)
                    int startup = profile.Super.Startup;
                    if (f < 8) return Pick(set.Ultimate, Math.Min(1, step12), set.Idle);
                    if (f < startup - 6)
                    {
                        int stroke = 2 + (((f - 8) / STEP_12FPS) % 4);
                        extraOffsetY = (stroke % 2 == 0) ? 0.02f : -0.01f;
                        return Pick(set.Ultimate, stroke, set.Light);
                    }
                    if (f < startup)
                    {
                        extraTiltDeg = 4f;
                        return Pick(set.Ultimate, f < startup - 3 ? 6 : 7, set.Heavy);
                    }
                    if (f < startup + profile.Super.Active)
                    {
                        return Pick(set.Ultimate, 8 + Math.Min(1, (f - startup) / STEP_12FPS), set.Heavy);
                    }
                    return Pick(set.Ultimate, 10 + Math.Min(1, (f - (startup + profile.Super.Active)) / STEP_12FPS), set.Idle);
                }

                case FighterAction.Blockstun:
                    // Dedicated Two-Arm Guard (Victory[6..11] @ 12 FPS)
                    return Pick(set.Victory, 6 + Math.Min(5, step12), set.Idle);

                case FighterAction.Hitstun:
                {
                    if (!state.IsGrounded) return Pick(set.Knockdown, state.VelY > 0 ? 2 : 4, set.Hit);
                    int hIdx = MapProgress(f, Math.Max(6, state.StunFrames + f), 12);
                    return Pick(set.Hit, hIdx, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (f < 4) return Pick(set.Knockdown, Math.Min(1, f / 2), set.Hit);
                        return Pick(set.Knockdown, state.VelY > 25 ? 2 + (step12 % 2) : 4 + (step12 % 2), set.Hit);
                    }
                    return Pick(set.Knockdown, 6 + Math.Min(3, step12), set.Hit);
                }

                case FighterAction.Wakeup:
                    if (f < 12) return Pick(set.Knockdown, 10 + Math.Min(1, step12), set.Idle);
                    return Pick(set.Idle, 0, set.Idle);

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (f < 4) return Pick(set.Knockdown, Math.Min(1, f / 2), set.Hit);
                        return Pick(set.Knockdown, state.VelY > 25 ? 2 + (step12 % 2) : 4 + (step12 % 2), set.Hit);
                    }
                    return Pick(set.Knockdown, 6 + Math.Min(3, step12), set.Hit);
                }

                case FighterAction.Victory:
                    // Composed teacher victory (Victory[0..5] @ 12 FPS)
                    return Pick(set.Victory, Math.Min(5, step12 / 2), set.Idle);

                case FighterAction.Taunt:
                    return Pick(set.Victory, Math.Min(5, 1 + (step12 / 2)), set.Idle);

                default:
                    return PickLoop(set.Idle, step12);
            }
        }

        private static Sprite ResolveGizmoFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);

            switch (state.Action)
            {
                case FighterAction.Idle:
                    // 12-frame smooth breathing & nervous weight-shift loop @ 12 FPS (60Hz / 5 = 12fps)
                    return PickLoop(set.Idle, f / 5);

                case FighterAction.WalkForward:
                {
                    // 8-frame awkward Nerd Guy stride cycle (Move[0..7]) @ 12 FPS
                    int step = (f / 5) % 8;
                    extraTiltDeg = -2.0f;
                    return Pick(set.Move, step, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    // Cautious backward shuffle @ 12 FPS
                    int step = (f / 5) % 8;
                    extraTiltDeg = 2.0f;
                    return Pick(set.Move, 7 - step, set.Idle);
                }

                case FighterAction.Crouch:
                {
                    // Dedicated hunched-low crouch breathing (Move[8..9]) @ 12 FPS
                    int cIdx = 8 + ((f / 10) % 2);
                    extraOffsetY = -0.05f;
                    return Pick(set.Move, cIdx, set.Idle);
                }

                case FighterAction.Jump:
                {
                    // Dedicated mid-air tucked-knees jump (Move[10]=rise, Move[11]=fall)
                    return Pick(set.Move, state.VelY > 30 ? 10 : 11, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // Attack (J): 12-frame Close-Range Textbook Bash (Pakai Buku Jarak Dekat)
                    int idx = MapProgress(f, Math.Max(1, profile.Light.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    // Heavy Attack (K): 12-frame Giant Metal Compass Clamp (Di Jepit Jangka)
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    // Low hunched textbook sweep
                    extraTiltDeg = -7f;
                    extraOffsetY = -0.08f;
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackSpecial:
                {
                    // Range Attack (L): 12-frame Spinning Acrylic Set-Square Throw (Melempar Penggaris Segitiga)
                    int idx = MapProgress(f, Math.Max(1, profile.Fireball.TotalFrames), 12);
                    return Pick(set.Special, idx, set.Light);
                }

                case FighterAction.AttackUppercut:
                {
                    // Rising anti-air compass / backpack fling
                    int idx = MapProgress(f, Math.Max(1, profile.Uppercut.TotalFrames), 12);
                    return idx >= 6 && idx <= 9 ? Pick(set.Move, 10, set.Idle) : Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackSuper:
                {
                    // Ultimate (K+L): Lempar Semua Peralatan dari Tas — LOOP 4 KALI!
                    // Charge [0..1] -> 4 loops of 8-frame throw cycle [2..9] synced with NERD_WAVE1..4 -> Exhausted [10..11]
                    if (f < FightSimulation.NERD_WAVE1_START)
                    {
                        int cIdx = (f * 2) / Math.Max(1, FightSimulation.NERD_WAVE1_START);
                        return Pick(set.Ultimate, Math.Clamp(cIdx, 0, 1), set.Idle);
                    }
                    const int WAVE_LEN = 14;
                    int rel = f - FightSimulation.NERD_WAVE1_START;
                    if (rel < WAVE_LEN * 4)
                    {
                        int inWave = rel % WAVE_LEN;
                        int step = (inWave * 8) / WAVE_LEN; // loops Ultimate[2..9] exactly 4 times!
                        return Pick(set.Ultimate, 2 + Math.Clamp(step, 0, 7), set.Heavy);
                    }
                    int recIdx = (f - (FightSimulation.NERD_WAVE1_START + WAVE_LEN * 4)) < 9 ? 10 : 11;
                    return Pick(set.Ultimate, recIdx, set.Idle);
                }

                case FighterAction.Blockstun:
                {
                    // Defend: 12-frame Turn-Backward Backpack Block (Hadap ke belakang agar tas ngeblock serangan musuh!)
                    int bIdx;
                    if (f < 2) bIdx = 1;
                    else if (f < 4) bIdx = 3;
                    else if (f < 8) bIdx = 4 + ((f - 4) / 2); // Impact frames 4..5
                    else if (state.StunFrames <= 3) bIdx = 10;
                    else bIdx = 6 + ((f / 5) % 4); // Hold backward-facing backpack block smoothly @ 12fps
                    return Pick(set.Block, Math.Clamp(bIdx, 0, 11), set.Idle);
                }

                case FighterAction.Hitstun:
                {
                    // 12-frame smooth Hit / Recoil stagger @ 12 FPS
                    if (!state.IsGrounded)
                    {
                        extraTiltDeg = 20f;
                        extraOffsetY = 0.08f;
                        return Pick(set.Hit, 5, set.Idle);
                    }
                    int hIdx = MapProgress(f, Math.Max(8, state.StunFrames + f), 12);
                    return Pick(set.Hit, hIdx, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 42f : 68f;
                        extraOffsetY = 0.22f;
                        return Pick(set.Hit, 5, set.Idle);
                    }
                    float bounce = f < 8 ? Mathf.Sin(f * 0.45f) * 0.12f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.24f + bounce;
                    return Pick(set.Hit, 7, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    if (f < 10) { extraOffsetY = -0.05f; return Pick(set.Move, 8, set.Idle); }
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 46f : 72f;
                        extraOffsetY = 0.24f;
                        return Pick(set.Hit, 5, set.Idle);
                    }
                    float bounce = f < 10 ? Mathf.Sin(f * 0.38f) * 0.14f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.22f + bounce;
                    return Pick(set.Hit, 7, set.Idle);
                }

                case FighterAction.Victory:
                {
                    // Relieved Nerd Guy celebration @ 12 FPS
                    if (f < 20) return Pick(set.Ultimate, 10 + ((f / 5) % 2), set.Idle);
                    if (f < 40) { extraOffsetY = 0.18f; return Pick(set.Move, 10, set.Idle); }
                    return PickLoop(set.Idle, f / 5);
                }

                case FighterAction.Taunt:
                {
                    // Nervous backpack check @ 12 FPS
                    if (f < 16) return Pick(set.Ultimate, (f / 5) % 2, set.Idle);
                    if (f < 36) return Pick(set.Block, 2 + ((f / 5) % 3), set.Idle);
                    return Pick(set.Ultimate, 10, set.Idle);
                }

                default:
                    return PickLoop(set.Idle, f / 5);
            }
        }

        private static Sprite ResolveAisyahFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            // Aisyah (Id=3) — ALL sheets 12-frame (4x3 @ 12 FPS, STEP_12FPS = 5):
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);
            int step12 = f / STEP_12FPS;

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, step12);

                case FighterAction.WalkForward:
                    return PickLoop(set.Walk, step12);

                case FighterAction.WalkBack:
                    return Pick(set.Walk, 11 - (step12 % 12), set.Idle);

                case FighterAction.Crouch:
                    extraOffsetY = -0.06f;
                    return Pick(set.Idle, step12 % 4, set.Idle);

                case FighterAction.Jump:
                {
                    if (step12 == 0) return Pick(set.Jump, 0, set.Idle);
                    if (state.VelY > 110) return Pick(set.Jump, Math.Min(3, 1 + step12), set.Idle);
                    if (state.VelY > -60) return Pick(set.Jump, 4 + (step12 % 3), set.Idle);
                    return Pick(set.Jump, Math.Min(11, 7 + (step12 % 5)), set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // J · Tasbih Whip (12f @ 12 FPS) — alternating downward (0..11) and upward (11..0)
                    bool upward = (state.ActionAux & 1) != 0;
                    int total = Math.Max(1, profile.Light.TotalFrames);
                    int phase = MapProgress(f, total, 12);
                    int idx = upward ? (11 - phase) : phase;
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                case FighterAction.HealingPrayer:
                    // K · Healing Prayer — 12-frame calm channeling loop @ 12 FPS
                    return PickLoop(set.Pray, step12);

                case FighterAction.AttackLowKick:
                {
                    int idx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.DivineGuard:
                    // L · Divine Book Guard (12f @ 12 FPS)
                    return Pick(set.Block, Math.Min(11, step12), set.Idle);

                case FighterAction.AttackSpecial:
                {
                    int idx = MapProgress(f, Math.Max(1, profile.Fireball.TotalFrames), 12);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackUppercut:
                {
                    // Rising upward Emerald Tasbih Anti-Air Whip (11 -> 0)
                    int step = MapProgress(f, Math.Max(1, profile.Uppercut.TotalFrames), 12);
                    return Pick(set.Light, 11 - step, set.Idle);
                }

                case FighterAction.AttackSuper:
                {
                    // TASBIH ZAMRUD — 3 Giant Alternating 12-frame Lashes!
                    if (f < 8) return Pick(set.Light, MapProgress(f, 8, 3), set.Idle);
                    if (f < 24)
                    {
                        int p = MapProgress(f - 8, 16, 12);
                        return Pick(set.Light, p, set.Idle);
                    }
                    if (f < 40)
                    {
                        int p = MapProgress(f - 24, 16, 12);
                        return Pick(set.Light, 11 - p, set.Idle);
                    }
                    if (f < 56)
                    {
                        int p = MapProgress(f - 40, 16, 12);
                        return Pick(set.Light, p, set.Idle);
                    }
                    return PickLoop(set.Idle, step12);
                }

                case FighterAction.Blockstun:
                    // Braced green book guard absorbing attack (12f @ 12 FPS)
                    return Pick(set.Block, Math.Min(11, 2 + step12), set.Idle);

                case FighterAction.Hitstun:
                {
                    extraTiltDeg = state.IsGrounded ? 14f : 28f;
                    extraOffsetY = state.IsGrounded ? 0.02f : 0.08f;
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 45f : 72f;
                        extraOffsetY = 0.22f;
                        return Pick(set.Jump, 5, set.Idle);
                    }
                    float bounce = f < 8 ? Mathf.Sin(f * 0.45f) * 0.12f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.24f + bounce;
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    if (f < 10) { extraOffsetY = -0.05f; return Pick(set.Block, Math.Min(4, step12), set.Idle); }
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 50f : 76f;
                        extraOffsetY = 0.24f;
                        return Pick(set.Jump, 5, set.Idle);
                    }
                    float bounce = f < 10 ? Mathf.Sin(f * 0.38f) * 0.14f : 0f;
                    extraTiltDeg = 88f;
                    extraOffsetY = 0.22f + bounce;
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Victory:
                {
                    if (f < 60) return PickLoop(set.Pray, step12);
                    return PickLoop(set.Idle, step12);
                }

                case FighterAction.Taunt:
                    return PickLoop(set.Pray, step12);

                default:
                    return PickLoop(set.Idle, step12);
            }
        }

        private static Sprite ResolveKazeFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            // KEPALA SEKOLAH (Id=1, SMA Budi Pekerti) — 2D Comic Powerhouse Brawler:
            // Idle[0..11]     = 12f smooth breathing combat brawler stance
            // Light[0..7]     = 8f Pukul (Heavy-Knuckle Brawler Punch) | [8..9]=Walk Stride 1 & 2 | [10]=Crouch | [11]=Jump
            // Heavy[0..8]     = 9f Rising Crimson Uppercut | [9]=Block Guard | [10]=Block Impact | [11]=Rulebook Throw
            // Hit[0..11]      = 12f Fall/KO (0..1 Hit, 2..5 Air Tumble, 6..7 Impact Dust, 8 Wakeup, 9..11 Flat KO)
            // Ultimate[0..11] = 12f TATA TERTIB (0..1 Gather, 2..4 Rulebook Proclamation, 5 Dash, 6..8 Crimson Uppercut Explosion, 9..11 Finish)
            // Victory[0..11]  = 12f Proud Principal Victory holding TATA TERTIB rulebook
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);
            int step12 = f / STEP_12FPS;

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, step12);

                case FighterAction.WalkForward:
                {
                    int step = step12 % 4;
                    extraTiltDeg = -2.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.035f : 0f;
                    if (step == 0) return Pick(set.Light, 8, set.Idle);
                    if (step == 1) return Pick(set.Idle, 1, set.Idle);
                    if (step == 2) return Pick(set.Light, 9, set.Idle);
                    return Pick(set.Idle, 7, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    int step = step12 % 4;
                    extraTiltDeg = 2.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.025f : 0f;
                    if (step == 0) return Pick(set.Heavy, 9, set.Idle);
                    if (step == 1) return Pick(set.Light, 8, set.Idle);
                    if (step == 2) return Pick(set.Idle, 0, set.Idle);
                    return Pick(set.Light, 9, set.Idle);
                }

                case FighterAction.Crouch:
                    return Pick(set.Light, 10, set.Idle);

                case FighterAction.Jump:
                {
                    extraTiltDeg = state.VelY > 60 ? -5f : 4f;
                    return Pick(set.Light, 11, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // J — Pukul: 8-frame Heavy-Knuckle Brawler Punch (Light[0..7])
                    if (!state.IsGrounded)
                    {
                        int aIdx = f < profile.Light.Startup ? 1 : (f < profile.Light.Startup + profile.Light.Active ? 4 : 6);
                        return Pick(set.Light, aIdx, set.Idle);
                    }
                    int idx;
                    if (f < 2) idx = 0;
                    else if (f < profile.Light.Startup) idx = 1;
                    else if (f < profile.Light.Startup + 2) idx = 3;
                    else if (f < profile.Light.Startup + profile.Light.Active) idx = 4;
                    else if (f < profile.Light.TotalFrames - 4) idx = 5;
                    else if (f < profile.Light.TotalFrames - 2) idx = 6;
                    else idx = 7;
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    // K — Uppercut: Signature Rising Crimson Uppercut (Heavy[0..8])
                    int idx;
                    if (f < 3) idx = 0;
                    else if (f < profile.Heavy.Startup) idx = 1;
                    else if (f < profile.Heavy.Startup + 2) idx = 2;
                    else if (f < profile.Heavy.Startup + 4) idx = 3;
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active) idx = 4;
                    else if (f < profile.Heavy.TotalFrames - 9) idx = 5;
                    else if (f < profile.Heavy.TotalFrames - 5) idx = 6;
                    else if (f < profile.Heavy.TotalFrames - 2) idx = 7;
                    else idx = 8;
                    return Pick(set.Heavy, idx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    // S+K — Low Heavy Haymaker Sweep
                    extraTiltDeg = -10f;
                    extraOffsetY = -0.10f;
                    if (f < profile.Heavy.Startup) return Pick(set.Light, 10, set.Idle);
                    if (f < profile.Heavy.Startup + profile.Heavy.Active + 2) return Pick(set.Light, 4, set.Heavy);
                    return Pick(set.Light, 6, set.Idle);
                }

                case FighterAction.AttackSpecial:
                {
                    // L — Buku Tata Tertib Throw (windup -> Heavy[11] rulebook hurl -> stance)
                    if (f < profile.Fireball.Startup / 2) return Pick(set.Light, 10, set.Idle);
                    if (f < profile.Fireball.Startup) return Pick(set.Victory, 4, set.Heavy);
                    if (f < profile.Fireball.Startup + 8) return Pick(set.Heavy, 11, set.Light);
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.AttackUppercut:
                {
                    // W+L / DP — Rising Crimson Demon Anti-Air Uppercut (Heavy[1..6])
                    if (f < profile.Uppercut.Startup) return Pick(set.Heavy, 1, set.Idle);
                    if (f < profile.Uppercut.Startup + 3) return Pick(set.Heavy, 3, set.Idle);
                    if (f < profile.Uppercut.Startup + profile.Uppercut.Active) return Pick(set.Heavy, 4, set.Idle);
                    return Pick(set.Heavy, 6, set.Idle);
                }

                case FighterAction.AttackSuper:
                {
                    // K+L — TATA TERTIB: Gather (0..4) -> Rulebook Proclamation (5..16) -> Bull-Charge Dash (17..19) -> Crimson Explosion (20..35) -> Finish (36+)
                    int startup = profile.Super.Startup;
                    int dashStart = Math.Max(1, startup - 3);
                    int activeEnd = startup + profile.Super.Active;
                    if (f < 5) return Pick(set.Ultimate, f < 2 ? 0 : 1, set.Idle);
                    if (f < dashStart)
                    {
                        int pIdx = 2 + Math.Min(2, (f - 5) / 4);
                        extraOffsetY = ((f % 4) < 2) ? 0.015f : 0f;
                        return Pick(set.Ultimate, pIdx, set.Victory);
                    }
                    if (f < startup) return Pick(set.Ultimate, 5, set.Heavy);
                    if (f < startup + 4) return Pick(set.Ultimate, 6, set.Heavy);
                    if (f < startup + 11) return Pick(set.Ultimate, 7, set.Heavy);
                    if (f < activeEnd) return Pick(set.Ultimate, 8, set.Heavy);
                    if (f < activeEnd + 6) return Pick(set.Ultimate, 9, set.Idle);
                    if (f < activeEnd + 14) return Pick(set.Ultimate, 10, set.Idle);
                    return Pick(set.Ultimate, 11, set.Idle);
                }

                case FighterAction.Blockstun:
                {
                    // Dedicated Crossed-Forearm Guard (Heavy[10] on impact flash -> Heavy[9] steady guard)
                    return Pick(set.Heavy, f < 6 ? 10 : 9, set.Idle);
                }

                case FighterAction.Hitstun:
                {
                    if (!state.IsGrounded) return Pick(set.Hit, state.VelY > 0 ? 2 : 4, set.Idle);
                    return Pick(set.Hit, f < 5 ? 0 : 1, set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (state.VelY > 90) return Pick(set.Hit, 2, set.Idle);
                        if (state.VelY > 15) return Pick(set.Hit, 3, set.Idle);
                        if (state.VelY > -60) return Pick(set.Hit, 4, set.Idle);
                        return Pick(set.Hit, 5, set.Idle);
                    }
                    if (f < 7) return Pick(set.Hit, 6, set.Idle);
                    if (f < 13) return Pick(set.Hit, 7, set.Idle);
                    return Pick(set.Hit, 9, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    if (f < 8) return Pick(set.Hit, 8, set.Idle);
                    if (f < 14) return Pick(set.Light, 10, set.Idle);
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        if (f < 3) return Pick(set.Hit, 1, set.Idle);
                        if (state.VelY > 75) return Pick(set.Hit, 2, set.Idle);
                        if (state.VelY > 10) return Pick(set.Hit, 3, set.Idle);
                        if (state.VelY > -55) return Pick(set.Hit, 4, set.Idle);
                        return Pick(set.Hit, 5, set.Idle);
                    }
                    if (f < 8) return Pick(set.Hit, 6, set.Idle);
                    if (f < 15) return Pick(set.Hit, 7, set.Idle);
                    if (f < 22) return Pick(set.Hit, 10, set.Idle);
                    return Pick(set.Hit, 11, set.Idle);
                }

                case FighterAction.Victory:
                {
                    // Full 12-frame Kepala Sekolah TATA TERTIB Victory Pose @ 12 FPS!
                    int idx = Math.Min(11, step12);
                    return Pick(set.Victory, idx, set.Idle);
                }

                case FighterAction.Taunt:
                {
                    // Stern Principal TATA TERTIB Rulebook Warning!
                    if (f < 12) return Pick(set.Victory, 3, set.Idle);
                    if (f < 34) return Pick(set.Victory, 6, set.Idle);
                    return Pick(set.Victory, 9, set.Idle);
                }

                default:
                    return PickLoop(set.Idle, step12);
            }
        }

        private static int MapProgress(int frame, int totalFrames, int frameCount)
        {
            if (totalFrames <= 1) return 0;
            int idx = (frame * frameCount) / totalFrames;
            return Math.Clamp(idx, 0, frameCount - 1);
        }

        private static Sprite ResolveKumikoFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            // Pancasila Teacher (Id=2) — ALL sheets 12-frame (4x3 @ 12 FPS, STEP_12FPS = 5):
            // Idle[0..11]      = 12f smooth breathing stance
            // WalkBack[0..11]  = 12f dedicated retreating stride
            // Light[0..9]      = 10f wooden pointer star thrust | Light[10..11] = Walk stride 1
            // Heavy[0..11]     = 12f Banteng lunge
            // Kick[0..11]      = [0..3] Jump Arc | [4..5] Uppercut | [6..7] Crouch | [8..9] Hit Recoil | [10..11] Walk Stride 2
            // Block[0..11]     = 12f Pohon Beringin vertical pointer guard
            // Ultimate[0..11]  = 12f Garuda Nusantara 3x dive command
            // Victory[0..11]   = 12f skyward triumphant pose
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);
            int step12 = f / STEP_12FPS;

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, step12);

                case FighterAction.WalkForward:
                {
                    int step = step12 % 4;
                    extraTiltDeg = -3.0f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.035f : 0f;
                    if (step == 0) return Pick(set.Light, 10, set.Idle);
                    if (step == 1) return Pick(set.Light, 11, set.Idle);
                    if (step == 2) return Pick(set.Kick, 10, set.Idle);
                    return Pick(set.Kick, 11, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    if (set.WalkBack != null && set.WalkBack.Length > 0)
                    {
                        return PickLoop(set.WalkBack, step12);
                    }
                    int step = step12 % 4;
                    extraTiltDeg = 2.5f;
                    extraOffsetY = (step == 1 || step == 3) ? 0.03f : 0f;
                    if (step == 0) return Pick(set.Block, 0, set.Idle);
                    if (step == 1) return Pick(set.Idle, 0, set.Idle);
                    if (step == 2) return Pick(set.Light, 10, set.Idle);
                    return Pick(set.Block, 8, set.Idle);
                }

                case FighterAction.Crouch:
                    return Pick(set.Kick, 6 + Math.Min(1, step12), set.Idle);

                case FighterAction.Jump:
                {
                    if (state.VelY > 90) return Pick(set.Kick, 0, set.Idle);
                    if (state.VelY > 15) return Pick(set.Kick, 1, set.Idle);
                    if (state.VelY > -60) return Pick(set.Kick, 2, set.Idle);
                    return Pick(set.Kick, 3, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    // Wooden pointer thrust firing Yellow Hologram Star (Light[0..9])
                    if (!state.IsGrounded)
                    {
                        return f < profile.Light.Startup ? Pick(set.Light, 2, set.Idle) : Pick(set.Light, 5, set.Idle);
                    }
                    int idx = MapProgress(f, Math.Max(1, profile.Light.TotalFrames), 10);
                    return Pick(set.Light, idx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    if (!state.IsGrounded)
                    {
                        return f < profile.Heavy.Startup ? Pick(set.Heavy, 1, set.Light) : Pick(set.Heavy, 5, set.Light);
                    }
                    int hIdx = MapProgress(f, Math.Max(1, profile.Heavy.TotalFrames), 12);
                    return Pick(set.Heavy, hIdx, set.Light);
                }

                case FighterAction.AttackLowKick:
                {
                    if (f < profile.Heavy.Startup) return Pick(set.Kick, 6, set.Block);
                    if (f < profile.Heavy.Startup + profile.Heavy.Active)
                    {
                        extraTiltDeg = -8f;
                        extraOffsetY = -0.10f;
                        return Pick(set.Heavy, 4 + MapProgress(f - profile.Heavy.Startup, Math.Max(1, profile.Heavy.Active), 4), set.Light);
                    }
                    return Pick(set.Kick, 7, set.Block);
                }

                case FighterAction.AttackSpecial:
                {
                    int sIdx = MapProgress(f, Math.Max(1, profile.Fireball.TotalFrames), 10);
                    return Pick(set.Light, sIdx, set.Idle);
                }

                case FighterAction.AttackUppercut:
                {
                    if (f < profile.Uppercut.Startup) return Pick(set.Heavy, MapProgress(f, Math.Max(1, profile.Uppercut.Startup), 3), set.Idle);
                    if (f < profile.Uppercut.Startup + profile.Uppercut.Active) return Pick(set.Kick, f < profile.Uppercut.Startup + 4 ? 4 : 5, set.Heavy);
                    return Pick(set.Ultimate, 4 + Math.Min(3, step12), set.Idle);
                }

                case FighterAction.AttackSuper:
                {
                    // Garuda Nusantara 3x Dive Command across Ultimate[0..11] @ 12 FPS
                    int uIdx;
                    if (f < 4) uIdx = MapProgress(f, 4, 2);
                    else if (f < FightSimulation.KUMIKO_DIVE1_START) uIdx = 2 + MapProgress(f - 4, Math.Max(1, FightSimulation.KUMIKO_DIVE1_START - 4), 2);
                    else if (f < FightSimulation.KUMIKO_DIVE2_START) uIdx = 4 + MapProgress(f - FightSimulation.KUMIKO_DIVE1_START, Math.Max(1, FightSimulation.KUMIKO_DIVE2_START - FightSimulation.KUMIKO_DIVE1_START), 2);
                    else if (f < FightSimulation.KUMIKO_DIVE3_START) uIdx = 6 + MapProgress(f - FightSimulation.KUMIKO_DIVE2_START, Math.Max(1, FightSimulation.KUMIKO_DIVE3_START - FightSimulation.KUMIKO_DIVE2_START), 2);
                    else if (f <= FightSimulation.KUMIKO_DIVE3_END + 4) uIdx = 8 + MapProgress(f - FightSimulation.KUMIKO_DIVE3_START, Math.Max(1, FightSimulation.KUMIKO_DIVE3_END + 5 - FightSimulation.KUMIKO_DIVE3_START), 2);
                    else uIdx = 10 + Math.Min(1, (f - (FightSimulation.KUMIKO_DIVE3_END + 5)) / STEP_12FPS);
                    return Pick(set.Ultimate, uIdx, set.Heavy);
                }

                case FighterAction.Blockstun:
                    // 12-frame Pohon Beringin vertical pointer guard @ 12 FPS
                    return Pick(set.Block, Math.Min(11, step12), set.Idle);

                case FighterAction.Hitstun:
                {
                    extraTiltDeg = state.IsGrounded ? 4f : 18f;
                    extraOffsetY = state.IsGrounded ? 0f : 0.08f;
                    return Pick(set.Kick, 8 + Math.Min(1, step12), set.Block);
                }

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 36f : 66f;
                        extraOffsetY = 0.22f;
                        return Pick(set.Kick, 8, set.Idle);
                    }
                    float bounce = f < 8 ? Mathf.Sin(f * 0.45f) * 0.12f : 0f;
                    extraTiltDeg = 86f;
                    extraOffsetY = 0.24f + bounce;
                    return Pick(set.Kick, 9, set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    if (f < 12) return Pick(set.Kick, 6 + Math.Min(1, step12), set.Idle);
                    return Pick(set.Idle, 0, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        extraTiltDeg = state.VelY > 25 ? 42f : 70f;
                        extraOffsetY = 0.24f;
                        return Pick(set.Kick, 8, set.Idle);
                    }
                    float bounce = f < 10 ? Mathf.Sin(f * 0.38f) * 0.14f : 0f;
                    extraTiltDeg = 86f;
                    extraOffsetY = 0.22f + bounce;
                    return Pick(set.Kick, 9, set.Idle);
                }

                case FighterAction.Victory:
                    return Pick(set.Victory, Math.Min(11, step12), set.Idle);

                case FighterAction.Taunt:
                    return Pick(set.Victory, Math.Min(11, step12), set.Idle);

                default:
                    return PickLoop(set.Idle, step12);
            }
        }

        private static Sprite ResolveRyujinFrame(FighterSpriteSet set, in FighterState state, in FighterProfile profile, out float extraTiltDeg, out float extraOffsetY)
        {
            // PATRIOT (slot 0, replacing Ryujin) — Restyled clean anime cel-shading matching Dance Machine (400x300 @ 128 PPU, 254px height)
            // ALL 10 sprite sheets are 12-frame (4x3 grid = 1600x900) driven at true 12 FPS (60Hz / 5 = 12 FPS!):
            // Idle[0..11]      = 12f smooth fighting bounce & breathing cycle
            // Heavy[0..11]     = 12f athletic forward/reverse walk stride cycle
            // Light[0..11]     = 12f punch anticipation -> coil -> snap thrust -> peak -> follow-through -> guard
            // Kick[0..11]      = [0..5] High Kick | [6..11] Low Sweep Kick
            // Block[0..11]     = [0..5] Tight Forearm Guard & Recoil | [6..11] Smooth Crouch & Hold
            // Hit[0..11]       = [0..3] Standing Hit | [4..7] Airborne Tumble | [8..11] Ground Bounce & Flat KO
            // JumpHeavy[0..11] = [0..3] Jump Arc | [4..7] Rising Uppercut | [8..11] Air Kick & Landing
            // Ultimate[0..11]  = 12f ONE PUNCH: [0..1] Gather -> [2..5] Golden Charge -> [6..7] Dash -> [8..10] Impact -> [11] Finish
            // Victory[0..11]   = 12f celebratory fist-pump jump cheer
            // Taunt[0..11]     = 12f confident fighting taunt
            const int STEP_12FPS = 5; // 60Hz fixed simulation / 5 = 12 FPS
            extraTiltDeg = 0f;
            extraOffsetY = 0f;
            int f = Math.Max(0, state.ActionFrame);
            int step12 = f / STEP_12FPS;

            switch (state.Action)
            {
                case FighterAction.Idle:
                    return PickLoop(set.Idle, step12);

                case FighterAction.WalkForward:
                {
                    int idx = step12 % 12;
                    extraTiltDeg = -2.0f;
                    return Pick(set.Heavy, idx, set.Idle);
                }

                case FighterAction.WalkBack:
                {
                    int idx = 11 - (step12 % 12);
                    extraTiltDeg = 2.0f;
                    return Pick(set.Heavy, idx, set.Idle);
                }

                case FighterAction.Crouch:
                    return Pick(set.Block, 6 + Math.Min(5, step12), set.Idle);

                case FighterAction.Jump:
                {
                    if (step12 == 0) return Pick(set.JumpHeavy, 0, set.Idle);
                    if (state.VelY > 90) return Pick(set.JumpHeavy, 1, set.Idle);
                    if (state.VelY > -60) return Pick(set.JumpHeavy, 2, set.Idle);
                    return Pick(set.JumpHeavy, 3, set.Idle);
                }

                case FighterAction.AttackLight:
                {
                    if (!state.IsGrounded)
                    {
                        int airIdx = Math.Clamp(8 + step12, 8, 11);
                        return Pick(set.JumpHeavy, airIdx, set.Light);
                    }
                    // Map Light frames smoothly across all 12 frames (or 12 FPS step)
                    int lIdx;
                    if (f < profile.Light.Startup)
                        lIdx = MapProgress(f, profile.Light.Startup, 3); // 0..2 coil
                    else if (f < profile.Light.Startup + profile.Light.Active)
                        lIdx = 3 + MapProgress(f - profile.Light.Startup, profile.Light.Active, 4); // 3..6 punch thrust & peak
                    else
                        lIdx = 7 + MapProgress(f - (profile.Light.Startup + profile.Light.Active), Math.Max(1, profile.Light.Recovery), 5); // 7..11 retract
                    return Pick(set.Light, lIdx, set.Idle);
                }

                case FighterAction.AttackHeavy:
                {
                    if (!state.IsGrounded)
                    {
                        int airIdx = Math.Clamp(8 + step12, 8, 11);
                        return Pick(set.JumpHeavy, airIdx, set.Kick);
                    }
                    int hIdx;
                    if (f < profile.Heavy.Startup)
                        hIdx = MapProgress(f, profile.Heavy.Startup, 2); // 0..1 knee lift windup
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active + 2)
                        hIdx = 2 + MapProgress(f - profile.Heavy.Startup, profile.Heavy.Active + 2, 2); // 2..3 high kick
                    else
                        hIdx = 4 + MapProgress(f - (profile.Heavy.Startup + profile.Heavy.Active + 2), Math.Max(1, profile.Heavy.Recovery - 2), 2); // 4..5 retract
                    return Pick(set.Kick, hIdx, set.Heavy);
                }

                case FighterAction.AttackLowKick:
                {
                    int kIdx;
                    if (f < profile.Heavy.Startup)
                        kIdx = 6 + MapProgress(f, profile.Heavy.Startup, 2); // 6..7 low crouch windup
                    else if (f < profile.Heavy.Startup + profile.Heavy.Active + 2)
                        kIdx = 8 + MapProgress(f - profile.Heavy.Startup, profile.Heavy.Active + 2, 2); // 8..9 low sweep kick
                    else
                        kIdx = 10 + MapProgress(f - (profile.Heavy.Startup + profile.Heavy.Active + 2), Math.Max(1, profile.Heavy.Recovery - 2), 2); // 10..11 recover
                    return Pick(set.Kick, kIdx, set.Heavy);
                }

                case FighterAction.AttackUppercut:
                {
                    if (!state.IsGrounded && f >= profile.Uppercut.Startup + profile.Uppercut.Active)
                    {
                        return Pick(set.JumpHeavy, 7, set.Idle);
                    }
                    int uIdx = 4 + Math.Min(3, step12);
                    if (state.IsGrounded && f >= profile.Uppercut.TotalFrames - 6)
                        uIdx = 10 + Math.Min(1, (f - (profile.Uppercut.TotalFrames - 6)) / 3);
                    return Pick(set.JumpHeavy, uIdx, set.Light);
                }

                case FighterAction.AttackSpecial:
                {
                    if (f < profile.Fireball.Startup)
                    {
                        int cIdx = 2 + MapProgress(f, profile.Fireball.Startup, 4); // 2..5 coiled golden charge
                        return Pick(set.Ultimate, cIdx, set.Light);
                    }
                    int relIdx = 4 + Math.Min(7, (f - profile.Fireball.Startup) / 3); // 4..11 release punch & retract
                    return Pick(set.Light, relIdx, set.Idle);
                }

                case FighterAction.AttackSuper:
                {
                    // ONE PUNCH (12-frame @ 12 FPS):
                    // 0..1 gather crouch -> 2..5 escalating coiled golden charge -> 6..7 explosive dash -> 8..10 ONE PUNCH impact -> 11 follow-through
                    int startup = profile.Super.Startup;
                    int dashStart = Math.Max(1, startup - 4);
                    int activeEnd = startup + profile.Super.Active;
                    if (f < 10)
                    {
                        return Pick(set.Ultimate, Math.Min(1, step12), set.Idle);
                    }
                    if (f < dashStart)
                    {
                        int chargeStep = 2 + (((f - 10) / STEP_12FPS) % 4); // cycles 2..5 at 12 FPS while charging!
                        extraOffsetY = ((f % 4) < 2) ? 0.014f : 0f;
                        return Pick(set.Ultimate, chargeStep, set.Light);
                    }
                    if (f < startup + 1)
                    {
                        return Pick(set.Ultimate, f < dashStart + 2 ? 6 : 7, set.Heavy);
                    }
                    if (f < activeEnd + 6)
                    {
                        int impStep = 8 + Math.Min(2, (f - (startup + 1)) / STEP_12FPS);
                        return Pick(set.Ultimate, impStep, set.Light);
                    }
                    return Pick(set.Ultimate, 11, set.Idle);
                }

                case FighterAction.Blockstun:
                {
                    if (FightInputReader.Has(state.PrevInput, FightInputFlags.Down))
                    {
                        return Pick(set.Block, 8 + Math.Min(3, step12), set.Idle);
                    }
                    return Pick(set.Block, Math.Min(5, step12), set.Idle);
                }

                case FighterAction.Hitstun:
                {
                    if (!state.IsGrounded)
                    {
                        return Pick(set.Hit, 4 + Math.Min(3, step12), set.Idle);
                    }
                    return Pick(set.Hit, Math.Min(3, step12), set.Idle);
                }

                case FighterAction.Knockdown:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        return Pick(set.Hit, 4 + Math.Min(3, step12), set.Idle);
                    }
                    return Pick(set.Hit, 8 + Math.Min(3, step12), set.Idle);
                }

                case FighterAction.Wakeup:
                {
                    if (step12 == 0) return Pick(set.Block, 7, set.Idle);
                    if (step12 == 1) return Pick(set.JumpHeavy, 10, set.Idle);
                    return Pick(set.JumpHeavy, 11, set.Idle);
                }

                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        return Pick(set.Hit, 4 + Math.Min(3, step12), set.Idle);
                    }
                    return Pick(set.Hit, 8 + Math.Min(3, step12), set.Idle);
                }

                case FighterAction.Victory:
                    return Pick(set.Victory, Math.Min(11, step12), set.Idle);

                case FighterAction.Taunt:
                    return Pick(set.Taunt, Math.Min(11, step12), set.Idle);

                default:
                    return PickLoop(set.Idle, step12);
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
