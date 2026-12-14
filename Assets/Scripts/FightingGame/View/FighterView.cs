using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public class FighterView : MonoBehaviour
    {
        private const float INV_SCALE = 1f / FightGameState.FIXED_SCALE;

        public bool ShowDebugBoxes = false;

        private Transform _shadow;
        private Transform _rigRoot;
        private Transform _vfxRoot;
        private Transform _proceduralRoot;
        private Transform _spriteVisual;
        private SpriteRenderer _spriteSr;
        private Transform _torso;
        private Transform _belt;
        private Transform _head;
        private Transform _headband;
        private Transform _headbandTail;
        private Transform _frontArm;
        private Transform _backArm;
        private Transform _frontLeg;
        private Transform _backLeg;
        private Transform _attackArc;
        private Transform _superAura;
        private Transform _projectile;
        private Transform _projectileCore;
        private Transform _hurtboxVis;
        private Transform _hitboxVis;

        private SpriteRenderer _torsoSr;
        private SpriteRenderer _beltSr;
        private SpriteRenderer _headSr;
        private SpriteRenderer _headbandSr;
        private SpriteRenderer _headbandTailSr;
        private SpriteRenderer _frontArmSr;
        private SpriteRenderer _backArmSr;
        private SpriteRenderer _frontLegSr;
        private SpriteRenderer _backLegSr;
        private SpriteRenderer _attackArcSr;
        private SpriteRenderer _superAuraSr;
        private SpriteRenderer _projectileSr;
        private SpriteRenderer _projectileCoreSr;
        private SpriteRenderer _hurtboxSr;
        private SpriteRenderer _hitboxSr;
        private Transform _comicSlashArc;
        private SpriteRenderer _comicSlashArcSr;

        // Kumiko (Pancasila Teacher) Hologram VFX nodes (Star, Banteng, Beringin, 3x Garuda Dive)
        private Transform _holoMain;
        private SpriteRenderer _holoMainSr;
        private Transform[] _holoTrails;
        private SpriteRenderer[] _holoTrailSrs;
        private Transform _holoScanBar;
        private SpriteRenderer _holoScanBarSr;
        private Transform _holoGuardArc;
        private SpriteRenderer _holoGuardArcSr;

        // Guitarist Bro Sonic Shockwave Rings, Musical Note Particles & Sonic Stun Halo VFX
        private Transform[] _sonicRings;
        private SpriteRenderer[] _sonicRingSrs;
        private Transform[] _musicNotes;
        private SpriteRenderer[] _musicNoteSrs;
        private Transform _stunHaloRing;
        private SpriteRenderer _stunHaloRingSr;
        private Transform[] _stunNotes;
        private SpriteRenderer[] _stunNoteSrs;

        // Nerd Guy Thrown Stationery & Stationery Storm VFX pool (Pencils, Spinning Rulers, Erasers, Notebooks)
        private Transform[] _nerdStationery;
        private SpriteRenderer[] _nerdStationerySrs;

        // Patriot Solar Yellow Orb Attack VFX + ONE PUNCH Charge/Dash/Explosion VFX pool
        private Transform _patriotMainOrb;
        private SpriteRenderer _patriotMainOrbSr;
        private Transform _patriotOnePunchBurst;
        private SpriteRenderer _patriotOnePunchBurstSr;
        private Transform[] _patriotOrbitOrbs;
        private SpriteRenderer[] _patriotOrbitOrbSrs;
        private Transform[] _patriotChargeRings;
        private SpriteRenderer[] _patriotChargeRingSrs;
        private Transform[] _patriotBurstRays;
        private SpriteRenderer[] _patriotBurstRaySrs;

        // Math Teacher (Id=4) Chalk Stick, Chalk Dust, Floating Math Formulas & Ujian Akhir Pythagoras Chalkboard + Shatter Shards
        private Transform _mathChalk;
        private SpriteRenderer _mathChalkSr;
        private Transform[] _mathDust;
        private SpriteRenderer[] _mathDustSrs;
        private Transform[] _mathFormulas;
        private SpriteRenderer[] _mathFormulaSrs;
        private Transform _mathChalkboard;
        private SpriteRenderer _mathChalkboardSr;
        private Transform _mathBoardGlow;
        private SpriteRenderer _mathBoardGlowSr;
        private Transform[] _mathBoardShards;
        private SpriteRenderer[] _mathBoardShardSrs;
        private FighterAction _mathPrevAction;
        private int _mathFormulaCycle;
        private int _mathBoardShatterFrame = -1;
        private float _mathBoardShatterX = 2.6f;
        private float _mathBoardShatterY = 1.4f;

        // Aisyah Emerald Tasbih Whip, Giant 3-Lash Ultimate, Healing Prayer Aura & Divine Book Guard VFX pool
        private Transform[] _aisyahBeads;
        private SpriteRenderer[] _aisyahBeadSrs;
        private Transform[] _aisyahCordSegs;
        private SpriteRenderer[] _aisyahCordSrs;
        private Transform[] _aisyahGuardRings;
        private SpriteRenderer[] _aisyahGuardRingSrs;
        private Transform _aisyahPrayGlow;
        private SpriteRenderer _aisyahPrayGlowSr;
        private Transform _aisyahPrayGroundHalo;
        private SpriteRenderer _aisyahPrayGroundHaloSr;
        private Transform[] _aisyahSparkles;
        private SpriteRenderer[] _aisyahSparkleSrs;

        // First Aid (Id=7) Tusuk Ganda Cyan Syringe Streaks, Self Heal Crosses & AMBULANCE RUSH + Flashing Sirens VFX pool
        private Transform _firstAidAmbulance;
        private SpriteRenderer _firstAidAmbulanceSr;
        private Transform _firstAidSirenRed;
        private SpriteRenderer _firstAidSirenRedSr;
        private Transform _firstAidSirenBlue;
        private SpriteRenderer _firstAidSirenBlueSr;
        private Transform[] _firstAidJabStreaks;
        private SpriteRenderer[] _firstAidJabStreakSrs;
        private Transform _firstAidHealGlow;
        private SpriteRenderer _firstAidHealGlowSr;
        private Transform[] _firstAidHealCrosses;
        private SpriteRenderer[] _firstAidHealCrossSrs;

        // Kepala Sekolah (Id=1) Crimson Principal Uppercut Shockwave, Fiery Embers & TATA TERTIB Rulebook VFX pool
        private Transform _principalBookVfx;
        private SpriteRenderer _principalBookVfxSr;
        private Transform[] _principalRings;
        private SpriteRenderer[] _principalRingSrs;
        private Transform[] _principalRays;
        private SpriteRenderer[] _principalRaySrs;

        // Dance Machine (Id=8) Beat Rings, MJ Star Flash, Dash Trails, Brazilian Carnival Combo & Split Guard VFX pool
        private Transform[] _danceRings;
        private SpriteRenderer[] _danceRingSrs;
        private Transform[] _danceStreaks;
        private SpriteRenderer[] _danceStreakSrs;
        private Transform[] _danceNotes;
        private SpriteRenderer[] _danceNoteSrs;
        private Transform _danceStarFlash;
        private SpriteRenderer _danceStarFlashSr;

        private static Sprite _whiteSprite;
        private static Sprite _circleSprite;
        private static Sprite _slashArcSprite;
        private static Sprite _starburstSprite;
        private static Sprite _shockwaveRingSprite;
        private static Sprite _musicNoteSprite;
        private static Sprite _solarOrbSprite;
        private static Sprite _solarMoteSprite;
        private static Sprite _patriotShockwaveRingSprite;
        private static Sprite _patriotEnergyRaySprite;
        private static Sprite _patriotOnePunchBurstSprite;
        private static Sprite _patriotHitSparkSprite;
        private static Sprite _emeraldBeadSprite;
        private static Sprite _healCrossSprite;

        /// <summary>
        /// Procedural glowing emerald tasbih bead with white-jade specular highlight and deep emerald rim.
        /// </summary>
        public static Sprite GetEmeraldBeadSprite()
        {
            if (_emeraldBeadSprite == null)
            {
                const int size = 64;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                float half = (size - 1) * 0.5f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x - half) / half;
                        float dy = (y - half) / half;
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        float hx = dx + 0.28f;
                        float hy = dy - 0.28f;
                        float hr = Mathf.Sqrt(hx * hx + hy * hy);

                        if (r <= 0.72f)
                        {
                            float spec = Mathf.Clamp01(1f - hr / 0.52f);
                            float rim = Mathf.Clamp01((r - 0.36f) / 0.36f);
                            Color col = Color.Lerp(new Color(0.25f, 1.00f, 0.58f, 1f), new Color(0.00f, 0.43f, 0.29f, 1f), rim);
                            col = Color.Lerp(col, Color.white, spec * 0.85f);
                            tex.SetPixel(x, y, col);
                        }
                        else if (r <= 1.0f)
                        {
                            float halo = Mathf.Clamp01(1f - (r - 0.72f) / 0.28f);
                            tex.SetPixel(x, y, new Color(0.25f, 1.00f, 0.58f, halo * halo * 0.55f));
                        }
                        else
                        {
                            tex.SetPixel(x, y, Color.clear);
                        }
                    }
                }
                tex.Apply();
                tex.filterMode = FilterMode.Bilinear;
                _emeraldBeadSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }
            return _emeraldBeadSprite;
        }

        /// <summary>
        /// Procedural glowing 4-point jade sparkle / healing cross sprite for Aisyah's Prayer & Tasbih Whip blooms.
        /// </summary>
        public static Sprite GetHealCrossSprite()
        {
            if (_healCrossSprite == null)
            {
                const int size = 64;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                float half = (size - 1) * 0.5f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float ax = Mathf.Abs((x - half) / half);
                        float ay = Mathf.Abs((y - half) / half);
                        float horiz = Mathf.Clamp01(1f - ay / 0.22f) * Mathf.Clamp01(1f - ax / 0.88f);
                        float vert = Mathf.Clamp01(1f - ax / 0.22f) * Mathf.Clamp01(1f - ay / 0.88f);
                        float core = Mathf.Clamp01(1f - Mathf.Sqrt(ax * ax + ay * ay) / 0.55f);
                        float a = Mathf.Clamp01(Mathf.Max(Mathf.Max(horiz, vert), core * 0.65f));
                        tex.SetPixel(x, y, new Color(Mathf.Lerp(0.55f, 1f, core), 1f, Mathf.Lerp(0.76f, 1f, core), a));
                    }
                }
                tex.Apply();
                tex.filterMode = FilterMode.Bilinear;
                _healCrossSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }
            return _healCrossSprite;
        }

        public static Sprite GetWhiteSprite()
        {
            if (_whiteSprite == null)
            {
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var cols = new Color[16];
                for (int i = 0; i < 16; i++) cols[i] = Color.white;
                tex.SetPixels(cols);
                tex.Apply();
                tex.filterMode = FilterMode.Point;
                _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            }
            return _whiteSprite;
        }

        public static Sprite GetCircleSprite()
        {
            if (_circleSprite == null)
            {
                const int size = 32;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                float half = (size - 1) * 0.5f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x - half) / half;
                        float dy = (y - half) / half;
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        float a = r <= 0.85f ? 1f : Mathf.Clamp01((1f - r) / 0.15f);
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
                tex.Apply();
                tex.filterMode = FilterMode.Bilinear;
                _circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }
            return _circleSprite;
        }

        /// <summary>
        /// Procedural glowing comic crescent slash arc matching the neon melee trail VFX in Fight to Conquer.
        /// </summary>
        public static Sprite GetSlashArcSprite()
        {
            if (_slashArcSprite == null)
            {
                const int size = 128;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                float half = (size - 1) * 0.5f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x - half) / half;
                        float dy = (y - half) / half;
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        float ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg; // -180..180
                        // Crescent sweeping from top-left (~135deg) to right-mid (~-15deg)
                        float a = 0f;
                        if (ang >= -25f && ang <= 150f && r >= 0.42f && r <= 0.98f)
                        {
                            float tAng = Mathf.InverseLerp(-25f, 150f, ang);
                            float taper = Mathf.Sin(tAng * Mathf.PI);
                            float bandCenter = 0.78f - (1f - taper) * 0.08f;
                            float halfThick = 0.16f * taper + 0.02f;
                            float dist = Mathf.Abs(r - bandCenter);
                            a = Mathf.Clamp01(1f - dist / halfThick);
                            a = Mathf.Pow(a, 0.65f);
                        }
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
                tex.Apply();
                tex.filterMode = FilterMode.Bilinear;
                _slashArcSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }
            return _slashArcSprite;
        }

        /// <summary>
        /// Procedural spiky comic starburst impact flash for punches, kicks, and supers.
        /// </summary>
        public static Sprite GetStarburstSprite()
        {
            if (_starburstSprite == null)
            {
                const int size = 128;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                float half = (size - 1) * 0.5f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x - half) / half;
                        float dy = (y - half) / half;
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        float ang = Mathf.Atan2(dy, dx);
                        float spike = 0.48f + 0.46f * Mathf.Pow(Mathf.Abs(Mathf.Sin(ang * 5f + 0.4f)), 1.6f);
                        float a = Mathf.Clamp01((spike - r) / 0.12f);
                        // Bright white hot core blending into colored spikes
                        float core = Mathf.Clamp01(1f - r / 0.42f);
                        tex.SetPixel(x, y, new Color(1f, Mathf.Lerp(0.86f, 1f, core), Mathf.Lerp(0.42f, 1f, core), a));
                    }
                }
                tex.Apply();
                tex.filterMode = FilterMode.Bilinear;
                _starburstSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }
            return _starburstSprite;
        }

        /// <summary>
        /// Procedural glowing purple/magenta acoustic shockwave ring for Guitarist Bro's sonic attacks.
        /// </summary>
        public static Sprite GetShockwaveRingSprite()
        {
            if (_shockwaveRingSprite == null)
            {
                const int size = 128;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                float half = (size - 1) * 0.5f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x - half) / half;
                        float dy = (y - half) / half;
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        float ang = Mathf.Atan2(dy, dx);
                        float ripple = 0.032f * Mathf.Sin(ang * 10f);
                        float distOuter = Mathf.Abs(r - (0.80f + ripple));
                        float distInner = Mathf.Abs(r - (0.56f - ripple * 0.6f));
                        float outerRing = Mathf.Clamp01(1f - distOuter / 0.14f);
                        float innerRing = Mathf.Clamp01(1f - distInner / 0.09f) * 0.65f;
                        float a = Mathf.Clamp01(Mathf.Max(outerRing, innerRing));
                        a = Mathf.Pow(a, 0.72f);
                        float hotCore = Mathf.Clamp01(1f - distOuter / 0.045f);
                        tex.SetPixel(x, y, new Color(1f, Mathf.Lerp(0.75f, 1f, hotCore), 1f, a));
                    }
                }
                tex.Apply();
                tex.filterMode = FilterMode.Bilinear;
                _shockwaveRingSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }
            return _shockwaveRingSprite;
        }

        /// <summary>
        /// Procedural glowing musical eighth-note particle for Guitarist Bro's Sonic Solo & chord shockwaves.
        /// </summary>
        public static Sprite GetMusicNoteSprite()
        {
            if (_musicNoteSprite == null)
            {
                const int size = 64;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float u = x / (float)(size - 1);
                        float v = y / (float)(size - 1);
                        // Tilted oval note head at bottom-left
                        float hx = (u - 0.36f) / 0.19f;
                        float hy = (v - 0.24f) / 0.14f;
                        float rHead = Mathf.Sqrt(hx * hx + hy * hy);
                        float head = Mathf.Clamp01((1.05f - rHead) / 0.25f);
                        // Vertical stem on right side of note head
                        float stem = (u >= 0.48f && u <= 0.58f && v >= 0.24f && v <= 0.86f) ? 1f : 0f;
                        // Flowing top flag curving down-right
                        float flagCurveY = 0.84f - (u - 0.52f) * 0.62f - Mathf.Sin(Mathf.Clamp01((u - 0.52f) / 0.34f) * Mathf.PI) * 0.06f;
                        float flag = (u >= 0.52f && u <= 0.86f && Mathf.Abs(v - flagCurveY) <= 0.075f) ? 1f : 0f;
                        float a = Mathf.Clamp01(Mathf.Max(head, Mathf.Max(stem, flag)));
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
                tex.Apply();
                tex.filterMode = FilterMode.Bilinear;
                _musicNoteSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }
            return _musicNoteSprite;
        }

        /// <summary>
        /// Glowing golden-yellow solar light orb for Patriot's strikes, projectile, and ONE PUNCH.
        /// Loads the generated Patriot_VFX_SolarOrb sprite asset and falls back to a procedural radial orb.
        /// </summary>
        public static Sprite GetSolarOrbSprite()
        {
            if (_solarOrbSprite == null)
            {
                Sprite vfxAsset = FighterSpriteLibrary.GetPatriotSolarOrbVfx();
                if (vfxAsset != null)
                {
                    _solarOrbSprite = vfxAsset;
                    return _solarOrbSprite;
                }

                const int size = 128;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                float half = (size - 1) * 0.5f;
                Color cWhite = new Color(1.00f, 1.00f, 1.00f, 1.00f);
                Color cCream = new Color(1.00f, 0.996f, 0.831f, 1.00f);
                Color cYellow = new Color(1.00f, 0.961f, 0.129f, 1.00f);
                Color cAmber = new Color(1.00f, 0.749f, 0.000f, 0.96f);
                Color cRing = new Color(1.00f, 0.984f, 0.757f, 0.88f);
                Color cHalo = new Color(1.00f, 0.875f, 0.000f, 0.60f);
                Color cClear = new Color(1.00f, 0.737f, 0.000f, 0.00f);

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x - half) / half;
                        float dy = (y - half) / half;
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        Color col;
                        if (r <= 0.23f)
                            col = Color.Lerp(cWhite, cCream, r / 0.23f);
                        else if (r <= 0.37f)
                            col = Color.Lerp(cCream, cYellow, (r - 0.23f) / 0.14f);
                        else if (r <= 0.415f)
                            col = Color.Lerp(cYellow, cAmber, (r - 0.37f) / 0.045f);
                        else if (r <= 0.44f)
                            col = Color.Lerp(cAmber, cRing, (r - 0.415f) / 0.025f);
                        else if (r <= 0.47f)
                            col = Color.Lerp(cRing, cHalo, (r - 0.44f) / 0.03f);
                        else if (r < 1.0f)
                            col = Color.Lerp(cHalo, cClear, Mathf.Pow((r - 0.47f) / 0.53f, 0.82f));
                        else
                            col = cClear;
                        tex.SetPixel(x, y, col);
                    }
                }
                tex.Apply();
                tex.filterMode = FilterMode.Bilinear;
                _solarOrbSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }
            return _solarOrbSprite;
        }

        /// <summary>
        /// Glowing golden solar spark mote with 4-point star flare for Patriot's orbiting motes & hit bursts.
        /// Falls back to GetSolarOrbSprite() if the sprite asset is unavailable.
        /// </summary>
        public static Sprite GetSolarMoteSprite()
        {
            if (_solarMoteSprite == null)
            {
                _solarMoteSprite = FighterSpriteLibrary.GetPatriotSolarMoteVfx() ?? GetSolarOrbSprite();
            }
            return _solarMoteSprite;
        }

        public static Sprite GetPatriotShockwaveRingSprite()
        {
            if (_patriotShockwaveRingSprite == null)
            {
                _patriotShockwaveRingSprite = FighterSpriteLibrary.GetPatriotShockwaveRingVfx() ?? GetShockwaveRingSprite();
            }
            return _patriotShockwaveRingSprite;
        }

        public static Sprite GetPatriotEnergyRaySprite()
        {
            if (_patriotEnergyRaySprite == null)
            {
                _patriotEnergyRaySprite = FighterSpriteLibrary.GetPatriotEnergyRayVfx() ?? GetWhiteSprite();
            }
            return _patriotEnergyRaySprite;
        }

        public static Sprite GetPatriotOnePunchBurstSprite()
        {
            if (_patriotOnePunchBurstSprite == null)
            {
                _patriotOnePunchBurstSprite = FighterSpriteLibrary.GetPatriotOnePunchBurstVfx() ?? GetSolarOrbSprite();
            }
            return _patriotOnePunchBurstSprite;
        }

        public static Sprite GetPatriotHitSparkSprite()
        {
            if (_patriotHitSparkSprite == null)
            {
                _patriotHitSparkSprite = FighterSpriteLibrary.GetPatriotHitSparkVfx() ?? GetSolarOrbSprite();
            }
            return _patriotHitSparkSprite;
        }

        public void EnsureVisuals()
        {
            if (_rigRoot != null) return;

            // Remove Edit Mode preview or any stale RigRoot left by a mid-Play-Mode domain reload
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);
                if (child.name == "EditModePreview" || child.name == "RigRoot")
                {
                    if (Application.isPlaying) Destroy(child.gameObject);
                    else DestroyImmediate(child.gameObject);
                }
            }

            _shadow = CreatePart("Shadow", null, GetCircleSprite(), new Color(0f, 0f, 0f, 0.42f), 2, out _);

            var rigGo = new GameObject("RigRoot");
            rigGo.transform.SetParent(transform, false);
            _rigRoot = rigGo.transform;

            // Dedicated VFX root scaled proportionally to each hero's calibrated sprite visual scale
            var vfxGo = new GameObject("VfxRoot");
            vfxGo.transform.SetParent(_rigRoot, false);
            _vfxRoot = vfxGo.transform;

            _superAura = CreatePart("SuperAura", _vfxRoot, GetCircleSprite(), new Color(1f, 0.9f, 0.3f, 0.25f), 4, out _superAuraSr);

            // Sprite-sheet character renderer (used for characters with custom sprites, e.g., Ryujin)
            _spriteVisual = CreatePart("CharacterSprite", _rigRoot, GetWhiteSprite(), Color.white, 14, out _spriteSr);
            _spriteVisual.gameObject.SetActive(false);

            // Comic glowing melee slash arc (active for both sprite-sheet and procedural fighters!)
            _comicSlashArc = CreatePart("ComicSlashArc", _vfxRoot, GetSlashArcSprite(), Color.white, 19, out _comicSlashArcSr);
            _comicSlashArc.gameObject.SetActive(false);

            // Kumiko (Pancasila Teacher) Hologram VFX pool (Star, Banteng, Beringin Shield, 3x Garuda Dives)
            _holoMain = CreatePart("KumikoHoloMain", _vfxRoot, GetWhiteSprite(), Color.white, 20, out _holoMainSr);
            _holoMain.gameObject.SetActive(false);
            _holoTrails = new Transform[4];
            _holoTrailSrs = new SpriteRenderer[4];
            for (int i = 0; i < 4; i++)
            {
                _holoTrails[i] = CreatePart($"KumikoHoloTrail_{i}", _vfxRoot, GetWhiteSprite(), Color.white, 18 - i, out _holoTrailSrs[i]);
                _holoTrails[i].gameObject.SetActive(false);
            }
            _holoScanBar = CreatePart("KumikoHoloScanBar", _vfxRoot, GetWhiteSprite(), Color.white, 21, out _holoScanBarSr);
            _holoScanBar.gameObject.SetActive(false);
            _holoGuardArc = CreatePart("KumikoHoloGuardArc", _vfxRoot, GetSlashArcSprite(), new Color(0.73f, 1f, 0.57f, 0.85f), 19, out _holoGuardArcSr);
            _holoGuardArc.gameObject.SetActive(false);

            // Guitarist Bro Sonic Shockwave Rings + Musical Note Particles + Opponent Sonic Stun Halo
            _sonicRings = new Transform[3];
            _sonicRingSrs = new SpriteRenderer[3];
            for (int i = 0; i < 3; i++)
            {
                _sonicRings[i] = CreatePart($"SonicRing_{i}", _vfxRoot, GetShockwaveRingSprite(), Color.magenta, 20 + i, out _sonicRingSrs[i]);
                _sonicRings[i].gameObject.SetActive(false);
            }
            _musicNotes = new Transform[6];
            _musicNoteSrs = new SpriteRenderer[6];
            for (int i = 0; i < 6; i++)
            {
                _musicNotes[i] = CreatePart($"MusicNote_{i}", _vfxRoot, GetMusicNoteSprite(), Color.magenta, 22, out _musicNoteSrs[i]);
                _musicNotes[i].gameObject.SetActive(false);
            }
            _stunHaloRing = CreatePart("SonicStunHaloRing", _vfxRoot, GetShockwaveRingSprite(), new Color(0.86f, 0.22f, 1f, 0.88f), 21, out _stunHaloRingSr);
            _stunHaloRing.gameObject.SetActive(false);
            _stunNotes = new Transform[2];
            _stunNoteSrs = new SpriteRenderer[2];
            for (int i = 0; i < 2; i++)
            {
                _stunNotes[i] = CreatePart($"SonicStunNote_{i}", _vfxRoot, GetMusicNoteSprite(), Color.magenta, 22, out _stunNoteSrs[i]);
                _stunNotes[i].gameObject.SetActive(false);
            }

            // Nerd Guy Thrown Stationery & Stationery Storm VFX pool (8 reusable comic stationery props)
            _nerdStationery = new Transform[8];
            _nerdStationerySrs = new SpriteRenderer[8];
            for (int i = 0; i < _nerdStationery.Length; i++)
            {
                _nerdStationery[i] = CreatePart($"NerdStationery_{i}", _vfxRoot, GetWhiteSprite(), Color.white, 20 + (i % 2), out _nerdStationerySrs[i]);
                _nerdStationery[i].gameObject.SetActive(false);
            }

            // Patriot Yellow Solar Orb + Orbiting Motes + ONE PUNCH Charge/Explosion VFX pool
            _patriotMainOrb = CreatePart("PatriotSolarOrbMain", _vfxRoot, GetSolarOrbSprite(), Color.white, 21, out _patriotMainOrbSr);
            _patriotMainOrb.gameObject.SetActive(false);
            _patriotOnePunchBurst = CreatePart("PatriotOnePunchBurst", _vfxRoot, GetPatriotOnePunchBurstSprite(), Color.white, 23, out _patriotOnePunchBurstSr);
            _patriotOnePunchBurst.gameObject.SetActive(false);
            _patriotOrbitOrbs = new Transform[5];
            _patriotOrbitOrbSrs = new SpriteRenderer[5];
            for (int i = 0; i < _patriotOrbitOrbs.Length; i++)
            {
                _patriotOrbitOrbs[i] = CreatePart($"PatriotOrbitOrb_{i}", _vfxRoot, GetSolarMoteSprite(), Color.white, 22, out _patriotOrbitOrbSrs[i]);
                _patriotOrbitOrbs[i].gameObject.SetActive(false);
            }
            _patriotChargeRings = new Transform[3];
            _patriotChargeRingSrs = new SpriteRenderer[3];
            for (int i = 0; i < _patriotChargeRings.Length; i++)
            {
                _patriotChargeRings[i] = CreatePart($"PatriotChargeRing_{i}", _vfxRoot, GetPatriotShockwaveRingSprite(), Color.white, 20, out _patriotChargeRingSrs[i]);
                _patriotChargeRings[i].gameObject.SetActive(false);
            }
            _patriotBurstRays = new Transform[8];
            _patriotBurstRaySrs = new SpriteRenderer[8];
            for (int i = 0; i < _patriotBurstRays.Length; i++)
            {
                _patriotBurstRays[i] = CreatePart($"PatriotBurstRay_{i}", _vfxRoot, GetPatriotEnergyRaySprite(), Color.white, 20, out _patriotBurstRaySrs[i]);
                _patriotBurstRays[i].gameObject.SetActive(false);
            }

            // Math Teacher (Id=4) Chalk Stick, Chalk Dust, Floating Formulas & Ujian Akhir Chalkboard + Shatter Shards
            _mathBoardGlow = CreatePart("MathBoardGlow", _vfxRoot, GetCircleSprite(), new Color(0.02f, 0.86f, 1f, 0.55f), 19, out _mathBoardGlowSr);
            _mathBoardGlow.gameObject.SetActive(false);
            _mathChalkboard = CreatePart("MathChalkboard", _vfxRoot, GetWhiteSprite(), Color.white, 21, out _mathChalkboardSr);
            _mathChalkboard.gameObject.SetActive(false);
            _mathChalk = CreatePart("MathChalkStick", _vfxRoot, GetWhiteSprite(), Color.white, 22, out _mathChalkSr);
            _mathChalk.gameObject.SetActive(false);
            _mathDust = new Transform[10];
            _mathDustSrs = new SpriteRenderer[10];
            for (int i = 0; i < _mathDust.Length; i++)
            {
                _mathDust[i] = CreatePart($"MathChalkDust_{i}", _vfxRoot, GetCircleSprite(), new Color(0.90f, 1f, 1f, 0.85f), 20, out _mathDustSrs[i]);
                _mathDust[i].gameObject.SetActive(false);
            }
            _mathFormulas = new Transform[2];
            _mathFormulaSrs = new SpriteRenderer[2];
            for (int i = 0; i < _mathFormulas.Length; i++)
            {
                _mathFormulas[i] = CreatePart($"MathFormula_{i}", _vfxRoot, GetWhiteSprite(), Color.white, 23, out _mathFormulaSrs[i]);
                _mathFormulas[i].gameObject.SetActive(false);
            }
            _mathBoardShards = new Transform[16];
            _mathBoardShardSrs = new SpriteRenderer[16];
            for (int i = 0; i < _mathBoardShards.Length; i++)
            {
                _mathBoardShards[i] = CreatePart($"MathBoardShard_{i}", _vfxRoot, GetWhiteSprite(), Color.white, 22, out _mathBoardShardSrs[i]);
                _mathBoardShards[i].gameObject.SetActive(false);
            }

            // Aisyah Emerald Tasbih Whip (16 beads + 15 cord segments), Divine Book Guard Aura & Healing Prayer VFX pool
            _aisyahCordSegs = new Transform[15];
            _aisyahCordSrs = new SpriteRenderer[15];
            for (int i = 0; i < _aisyahCordSegs.Length; i++)
            {
                _aisyahCordSegs[i] = CreatePart($"AisyahWhipCord_{i}", _vfxRoot, GetWhiteSprite(), new Color(0.80f, 1.00f, 0.69f, 0.92f), 20, out _aisyahCordSrs[i]);
                _aisyahCordSegs[i].gameObject.SetActive(false);
            }
            _aisyahBeads = new Transform[16];
            _aisyahBeadSrs = new SpriteRenderer[16];
            for (int i = 0; i < _aisyahBeads.Length; i++)
            {
                _aisyahBeads[i] = CreatePart($"AisyahTasbihBead_{i}", _vfxRoot, GetEmeraldBeadSprite(), Color.white, 21, out _aisyahBeadSrs[i]);
                _aisyahBeads[i].gameObject.SetActive(false);
            }
            _aisyahGuardRings = new Transform[2];
            _aisyahGuardRingSrs = new SpriteRenderer[2];
            for (int i = 0; i < _aisyahGuardRings.Length; i++)
            {
                _aisyahGuardRings[i] = CreatePart($"AisyahGuardShield_{i}", _vfxRoot, GetShockwaveRingSprite(), new Color(0.58f, 1.00f, 0.80f, 0.85f), 21 + i, out _aisyahGuardRingSrs[i]);
                _aisyahGuardRings[i].gameObject.SetActive(false);
            }
            _aisyahPrayGlow = CreatePart("AisyahPrayGlow", _vfxRoot, GetCircleSprite(), new Color(0.13f, 1.00f, 0.56f, 0.30f), 11, out _aisyahPrayGlowSr);
            _aisyahPrayGlow.gameObject.SetActive(false);
            _aisyahPrayGroundHalo = CreatePart("AisyahPrayGroundHalo", _vfxRoot, GetShockwaveRingSprite(), new Color(0.58f, 1.00f, 0.80f, 0.85f), 12, out _aisyahPrayGroundHaloSr);
            _aisyahPrayGroundHalo.gameObject.SetActive(false);
            _aisyahSparkles = new Transform[8];
            _aisyahSparkleSrs = new SpriteRenderer[8];
            for (int i = 0; i < _aisyahSparkles.Length; i++)
            {
                _aisyahSparkles[i] = CreatePart($"AisyahEmeraldSparkle_{i}", _vfxRoot, GetHealCrossSprite(), new Color(0.72f, 1.00f, 0.78f, 0.95f), 22, out _aisyahSparkleSrs[i]);
                _aisyahSparkles[i].gameObject.SetActive(false);
            }

            // First Aid (Id=7) Tusuk Ganda Syringe Streaks, Self Heal Medical Crosses & AMBULANCE RUSH + Flashing Sirens
            _firstAidAmbulance = CreatePart("FirstAidAmbulance", _vfxRoot, GetWhiteSprite(), Color.white, 21, out _firstAidAmbulanceSr);
            _firstAidAmbulance.gameObject.SetActive(false);
            _firstAidSirenRed = CreatePart("FirstAidSirenRed", _vfxRoot, GetCircleSprite(), new Color(1.00f, 0.14f, 0.18f, 0.85f), 22, out _firstAidSirenRedSr);
            _firstAidSirenRed.gameObject.SetActive(false);
            _firstAidSirenBlue = CreatePart("FirstAidSirenBlue", _vfxRoot, GetCircleSprite(), new Color(0.14f, 0.56f, 1.00f, 0.85f), 22, out _firstAidSirenBlueSr);
            _firstAidSirenBlue.gameObject.SetActive(false);
            _firstAidJabStreaks = new Transform[2];
            _firstAidJabStreakSrs = new SpriteRenderer[2];
            for (int i = 0; i < _firstAidJabStreaks.Length; i++)
            {
                _firstAidJabStreaks[i] = CreatePart($"FirstAidJabStreak_{i}", _vfxRoot, GetWhiteSprite(), new Color(0.18f, 0.96f, 1.00f, 0.92f), 21, out _firstAidJabStreakSrs[i]);
                _firstAidJabStreaks[i].gameObject.SetActive(false);
            }
            _firstAidHealGlow = CreatePart("FirstAidHealGlow", _vfxRoot, GetCircleSprite(), new Color(0.18f, 0.95f, 0.96f, 0.32f), 11, out _firstAidHealGlowSr);
            _firstAidHealGlow.gameObject.SetActive(false);
            _firstAidHealCrosses = new Transform[8];
            _firstAidHealCrossSrs = new SpriteRenderer[8];
            for (int i = 0; i < _firstAidHealCrosses.Length; i++)
            {
                _firstAidHealCrosses[i] = CreatePart($"FirstAidHealCross_{i}", _vfxRoot, GetHealCrossSprite(), Color.white, 22, out _firstAidHealCrossSrs[i]);
                _firstAidHealCrosses[i].gameObject.SetActive(false);
            }

            // Kepala Sekolah (Id=1) Crimson Principal Uppercut Shockwaves, Fiery Rays & TATA TERTIB Rulebook VFX pool
            _principalBookVfx = CreatePart("PrincipalRulebookVfx", _vfxRoot, GetWhiteSprite(), Color.white, 22, out _principalBookVfxSr);
            _principalBookVfx.gameObject.SetActive(false);
            _principalRings = new Transform[3];
            _principalRingSrs = new SpriteRenderer[3];
            for (int i = 0; i < _principalRings.Length; i++)
            {
                _principalRings[i] = CreatePart($"PrincipalCrimsonRing_{i}", _vfxRoot, GetShockwaveRingSprite(), new Color(1f, 0.30f, 0.12f, 0.9f), 20, out _principalRingSrs[i]);
                _principalRings[i].gameObject.SetActive(false);
            }
            _principalRays = new Transform[8];
            _principalRaySrs = new SpriteRenderer[8];
            for (int i = 0; i < _principalRays.Length; i++)
            {
                _principalRays[i] = CreatePart($"PrincipalFlameRay_{i}", _vfxRoot, GetWhiteSprite(), new Color(1f, 0.48f, 0.16f, 0.88f), 21, out _principalRaySrs[i]);
                _principalRays[i].gameObject.SetActive(false);
            }

            // Dance Machine (Id=8) Beat Rings, MJ Star Flash, Dash Trails, Brazilian Samba Carnival & Split Guard VFX pool
            _danceRings = new Transform[3];
            _danceRingSrs = new SpriteRenderer[3];
            for (int i = 0; i < _danceRings.Length; i++)
            {
                _danceRings[i] = CreatePart($"DanceBeatRing_{i}", _vfxRoot, GetShockwaveRingSprite(), new Color(0.16f, 0.92f, 0.96f, 0.88f), 20, out _danceRingSrs[i]);
                _danceRings[i].gameObject.SetActive(false);
            }
            _danceStreaks = new Transform[8];
            _danceStreakSrs = new SpriteRenderer[8];
            for (int i = 0; i < _danceStreaks.Length; i++)
            {
                _danceStreaks[i] = CreatePart($"DanceRhythmStreak_{i}", _vfxRoot, GetWhiteSprite(), new Color(1.00f, 0.50f, 0.12f, 0.90f), 21, out _danceStreakSrs[i]);
                _danceStreaks[i].gameObject.SetActive(false);
            }
            _danceNotes = new Transform[6];
            _danceNoteSrs = new SpriteRenderer[6];
            for (int i = 0; i < _danceNotes.Length; i++)
            {
                _danceNotes[i] = CreatePart($"DanceBeatNote_{i}", _vfxRoot, GetMusicNoteSprite(), new Color(1.00f, 0.84f, 0.16f, 0.94f), 22, out _danceNoteSrs[i]);
                _danceNotes[i].gameObject.SetActive(false);
            }
            _danceStarFlash = CreatePart("DanceStarFlash", _vfxRoot, GetStarburstSprite(), new Color(1.00f, 0.92f, 0.35f, 0.94f), 22, out _danceStarFlashSr);
            _danceStarFlash.gameObject.SetActive(false);

            // Procedural articulated fallback rig (used for characters without sprite sheets)
            var procGo = new GameObject("ProceduralRig");
            procGo.transform.SetParent(_rigRoot, false);
            _proceduralRoot = procGo.transform;

            _backLeg = CreatePart("BackLeg", _proceduralRoot, GetWhiteSprite(), Color.gray, 6, out _backLegSr);
            _backArm = CreatePart("BackArm", _proceduralRoot, GetWhiteSprite(), Color.gray, 7, out _backArmSr);
            _torso = CreatePart("Torso", _proceduralRoot, GetWhiteSprite(), Color.blue, 10, out _torsoSr);
            _belt = CreatePart("Belt", _proceduralRoot, GetWhiteSprite(), Color.black, 11, out _beltSr);
            _frontLeg = CreatePart("FrontLeg", _proceduralRoot, GetWhiteSprite(), Color.white, 12, out _frontLegSr);
            _head = CreatePart("Head", _proceduralRoot, GetCircleSprite(), new Color(0.96f, 0.82f, 0.68f, 1f), 13, out _headSr);
            _headband = CreatePart("Headband", _proceduralRoot, GetWhiteSprite(), Color.red, 14, out _headbandSr);
            _headbandTail = CreatePart("HeadbandTail", _proceduralRoot, GetWhiteSprite(), Color.red, 12, out _headbandTailSr);
            _frontArm = CreatePart("FrontArm", _proceduralRoot, GetWhiteSprite(), Color.yellow, 15, out _frontArmSr);
            _attackArc = CreatePart("AttackArc", _proceduralRoot, GetCircleSprite(), new Color(1f, 0.92f, 0.4f, 0.65f), 16, out _attackArcSr);

            _projectile = CreatePart("ProjectileOuter", null, GetCircleSprite(), Color.cyan, 17, out _projectileSr);
            _projectileCore = CreatePart("ProjectileCore", _projectile, GetCircleSprite(), Color.white, 18, out _projectileCoreSr);

            _hurtboxVis = CreatePart("HurtboxDebug", null, GetWhiteSprite(), new Color(0.2f, 1f, 0.35f, 0.16f), 22, out _hurtboxSr);
            _hitboxVis = CreatePart("HitboxDebug", null, GetWhiteSprite(), new Color(1f, 0.16f, 0.16f, 0.38f), 23, out _hitboxSr);

            _attackArc.gameObject.SetActive(false);
            _superAura.gameObject.SetActive(false);
            _projectile.gameObject.SetActive(false);
            _hitboxVis.gameObject.SetActive(false);
        }

        private static Transform CreatePart(string objName, Transform parent, Sprite sprite, Color color, int sortingOrder, out SpriteRenderer sr)
        {
            var go = new GameObject(objName);
            if (parent != null) go.transform.SetParent(parent, false);
            sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = sortingOrder;
            return go.transform;
        }

        public void ApplyState(in FighterState state, bool showBoxes)
        {
            EnsureVisuals();
            ShowDebugBoxes = showBoxes;

            ref readonly var profile = ref FighterRoster.Get(state.CharacterId);
            float wScale = profile.BodyWidthScale * INV_SCALE;
            float hScale = profile.BodyHeightScale * INV_SCALE;
            float x = state.PosX * INV_SCALE;
            float y = state.PosY * INV_SCALE;
            float facing = state.Facing >= 0 ? 1f : -1f;
            float t = state.ActionFrame;

            transform.position = new Vector3(x, y, 0f);
            _rigRoot.localScale = new Vector3(facing * wScale, hScale, 1f);

            // Dynamic shadow on ground shrinks with jump height and subtly tracks per-hero sprite scale
            float visualScale = FighterSpriteLibrary.GetVisualScale(state.CharacterId);
            float vfxScale = visualScale / FighterSpriteLibrary.BASE_VISUAL_SCALE;
            if (_vfxRoot != null)
            {
                _vfxRoot.localScale = new Vector3(vfxScale, vfxScale, 1f);
            }
            float shadowRatio = Mathf.Lerp(1f, vfxScale, 0.55f);
            float shadowScale = Mathf.Clamp(1.35f - y * 0.14f, 0.55f, 1.35f) * wScale * shadowRatio;
            _shadow.position = new Vector3(x, 0.03f, 0f);
            _shadow.localScale = new Vector3(shadowScale, 0.22f, 1f);

            // Base palette + status tinting
            Color primary = profile.PrimaryColor;
            Color secondary = profile.SecondaryColor;
            Color accent = profile.AccentColor;
            Color skin = new Color(0.95f, 0.80f, 0.66f, 1f);

            if (state.Action == FighterAction.Hitstun)
            {
                float flash = (state.ActionFrame % 4 < 2) ? 0.65f : 0.25f;
                primary = Color.Lerp(primary, Color.white, flash);
                secondary = Color.Lerp(secondary, new Color(1f, 0.3f, 0.3f, 1f), flash);
            }
            else if (state.Action == FighterAction.Blockstun)
            {
                primary = Color.Lerp(primary, new Color(0.45f, 0.88f, 1f, 1f), 0.5f);
            }
            else if (state.InvincibleFrames > 0)
            {
                float pulse = (state.ActionFrame % 2 == 0) ? 0.55f : 0.15f;
                primary = Color.Lerp(primary, Color.white, pulse);
            }

            _torsoSr.color = primary;
            _beltSr.color = accent;
            _headSr.color = skin;
            _headbandSr.color = accent;
            _headbandTailSr.color = accent;
            _frontArmSr.color = Color.Lerp(primary, skin, 0.35f);
            _backArmSr.color = Color.Lerp(primary, Color.black, 0.25f);
            _frontLegSr.color = secondary;
            _backLegSr.color = Color.Lerp(secondary, Color.black, 0.28f);

            // Super Aura when Meter == MAX or during Super Attack
            bool showAura = state.SuperMeter >= FightGameState.MAX_SUPER_METER || state.Action == FighterAction.AttackSuper;
            _superAura.gameObject.SetActive(showAura);
            if (showAura)
            {
                float pulse = 1f + Mathf.Sin(Time.time * 16f) * 0.12f;
                float auraSize = state.Action == FighterAction.AttackSuper ? 2.8f : 2.0f;
                _superAura.localPosition = new Vector3(0f, 0.95f, 0f);
                _superAura.localScale = new Vector3(auraSize * pulse, auraSize * 1.15f * pulse, 1f);
                _superAuraSr.color = new Color(profile.EnergyColor.r, profile.EnergyColor.g, profile.EnergyColor.b,
                    state.Action == FighterAction.AttackSuper ? 0.42f : 0.18f);
            }

            // Use custom sprite-sheet animations if available for this character (e.g., RYUJIN)
            var spriteSet = FighterSpriteLibrary.GetSet(state.CharacterId);
            bool useSprites = spriteSet != null && spriteSet.IsValid;
            _spriteVisual.gameObject.SetActive(useSprites);
            _proceduralRoot.gameObject.SetActive(!useSprites);

            if (useSprites)
            {
                Sprite frameSprite = FighterSpriteLibrary.ResolveFrame(spriteSet, in state, in profile, out float tiltDeg, out float offsetY);
                _spriteSr.sprite = frameSprite;
                _spriteVisual.localPosition = new Vector3(0f, offsetY, 0f);
                _spriteVisual.localRotation = Quaternion.Euler(0f, 0f, tiltDeg);
                _spriteVisual.localScale = new Vector3(visualScale, visualScale, 1f);

                Color spriteTint = Color.white;
                if (state.Action == FighterAction.Hitstun || (state.Action == FighterAction.Knockout && state.StunFrames == 0))
                {
                    spriteTint = (state.ActionFrame % 4 < 2) ? new Color(1f, 0.45f, 0.45f, 1f) : Color.white;
                }
                else if (state.Action == FighterAction.Knockout && state.StunFrames > 0)
                {
                    spriteTint = new Color(0.82f, 0.80f, 0.85f, 1f);
                }
                else if (state.Action == FighterAction.Blockstun)
                {
                    spriteTint = new Color(0.75f, 0.92f, 1f, 1f);
                }
                else if (state.Action == FighterAction.Wakeup)
                {
                    spriteTint = (state.ActionFrame % 4 < 2) ? new Color(0.92f, 0.96f, 1f, 0.85f) : Color.white;
                }
                else if (state.InvincibleFrames > 0)
                {
                    spriteTint = (state.ActionFrame % 2 == 0) ? new Color(1f, 0.96f, 0.65f, 1f) : Color.white;
                }
                _spriteSr.color = spriteTint;
            }
            else
            {
                float breathe = Mathf.Sin(t * 0.16f) * 0.04f;
                float torsoY = 1.02f + breathe;
            float torsoTilt = 0f;
            float headY = 1.62f + breathe;
            float headX = 0.05f;
            float fLegX = 0.22f, fLegY = 0.38f, fLegRot = -8f;
            float bLegX = -0.22f, bLegY = 0.38f, bLegRot = 10f;
            float fArmX = 0.34f, fArmY = 1.16f, fArmRot = 12f, fArmW = 0.52f;
            float bArmX = -0.24f, bArmY = 1.12f, bArmRot = -18f, bArmW = 0.46f;
            bool showArc = false;
            Vector3 arcPos = Vector3.zero;
            Vector3 arcScale = Vector3.one;
            Color arcCol = profile.EnergyColor;

            switch (state.Action)
            {
                case FighterAction.WalkForward:
                case FighterAction.WalkBack:
                {
                    float speed = state.Action == FighterAction.WalkForward ? 0.32f : -0.26f;
                    float stride = Mathf.Sin(t * speed);
                    torsoY = 1.00f + Mathf.Abs(stride) * 0.06f;
                    torsoTilt = state.Action == FighterAction.WalkForward ? -7f : 6f;
                    fLegX = stride * 0.32f; fLegRot = -stride * 28f;
                    bLegX = -stride * 0.32f; bLegRot = stride * 28f;
                    fArmX = 0.28f - stride * 0.12f; fArmRot = stride * 22f;
                    bArmX = -0.22f + stride * 0.12f; bArmRot = -stride * 22f;
                    break;
                }
                case FighterAction.Crouch:
                {
                    torsoY = 0.66f; torsoTilt = -12f;
                    headY = 1.18f; headX = 0.12f;
                    fLegX = 0.30f; fLegY = 0.24f; fLegRot = -35f;
                    bLegX = -0.28f; bLegY = 0.24f; bLegRot = 35f;
                    fArmX = 0.36f; fArmY = 0.80f; fArmRot = 25f;
                    bArmX = -0.15f; bArmY = 0.78f; bArmRot = -10f;
                    break;
                }
                case FighterAction.Jump:
                {
                    torsoY = 1.06f; torsoTilt = -10f;
                    headY = 1.66f;
                    fLegX = 0.28f; fLegY = 0.56f; fLegRot = -42f;
                    bLegX = -0.24f; bLegY = 0.48f; bLegRot = 34f;
                    fArmX = 0.36f; fArmY = 1.32f; fArmRot = 35f;
                    bArmX = -0.32f; bArmY = 1.24f; bArmRot = -35f;
                    break;
                }
                case FighterAction.AttackLight:
                {
                    bool active = profile.Light.IsActive(state.ActionFrame);
                    torsoTilt = active ? -14f : -5f;
                    fArmX = active ? 0.76f : 0.25f;
                    fArmY = 1.22f;
                    fArmW = active ? 0.92f : 0.50f;
                    fArmRot = 0f;
                    bArmX = -0.30f; bArmY = 1.08f;
                    showArc = active;
                    arcPos = new Vector3(1.05f, 1.24f, 0f);
                    arcScale = new Vector3(0.68f, 0.34f, 1f);
                    arcCol = new Color(accent.r, accent.g, accent.b, 0.65f);
                    break;
                }
                case FighterAction.AttackHeavy:
                {
                    bool active = profile.Heavy.IsActive(state.ActionFrame);
                    bool startup = state.ActionFrame < profile.Heavy.Startup;
                    torsoTilt = startup ? 16f : (active ? -22f : -8f);
                    fLegX = active ? 0.56f : 0.24f;
                    fLegY = active ? 0.95f : 0.38f;
                    fLegRot = active ? 76f : -12f;
                    fArmX = active ? 0.84f : -0.18f;
                    fArmY = 1.15f;
                    fArmW = active ? 1.08f : 0.52f;
                    showArc = active;
                    arcPos = new Vector3(1.18f, 1.12f, 0f);
                    arcScale = new Vector3(1.10f, 0.68f, 1f);
                    arcCol = new Color(profile.EnergyColor.r, profile.EnergyColor.g, profile.EnergyColor.b, 0.78f);
                    break;
                }
                case FighterAction.AttackLowKick:
                {
                    bool active = profile.Heavy.IsActive(state.ActionFrame);
                    torsoY = 0.60f; torsoTilt = active ? -20f : -10f;
                    headY = 1.08f; headX = 0.14f;
                    fLegX = active ? 0.72f : 0.30f; fLegY = 0.24f; fLegRot = active ? 84f : -28f;
                    bLegX = -0.26f; bLegY = 0.22f; bLegRot = 36f;
                    fArmX = -0.28f; fArmY = 0.44f; fArmRot = -60f;
                    showArc = active;
                    arcPos = new Vector3(1.05f, 0.32f, 0f);
                    arcScale = new Vector3(1.05f, 0.34f, 1f);
                    arcCol = new Color(accent.r, accent.g, accent.b, 0.72f);
                    break;
                }
                case FighterAction.Taunt:
                {
                    float sway = Mathf.Sin(t * 0.28f);
                    torsoY = 1.04f + Mathf.Abs(sway) * 0.04f;
                    torsoTilt = 6f + sway * 5f;
                    headY = 1.64f + Mathf.Abs(sway) * 0.04f;
                    fArmX = 0.38f; fArmY = 1.38f + sway * 0.08f; fArmRot = 36f + sway * 16f;
                    bArmX = -0.26f; bArmY = 1.00f; bArmRot = -45f;
                    break;
                }
                case FighterAction.AttackSpecial:
                {
                    bool cast = state.ActionFrame >= profile.Fireball.Startup;
                    torsoTilt = cast ? -18f : 14f;
                    fArmX = cast ? 0.72f : -0.20f;
                    bArmX = cast ? 0.66f : -0.26f;
                    fArmY = 1.16f; bArmY = 1.06f;
                    fArmW = cast ? 0.85f : 0.50f;
                    bArmW = cast ? 0.80f : 0.50f;
                    showArc = state.ActionFrame >= profile.Fireball.Startup - 2 && state.ActionFrame <= profile.Fireball.Startup + 4;
                    arcPos = new Vector3(0.95f, 1.14f, 0f);
                    arcScale = new Vector3(0.75f, 0.75f, 1f);
                    arcCol = new Color(profile.EnergyColor.r, profile.EnergyColor.g, profile.EnergyColor.b, 0.85f);
                    break;
                }
                case FighterAction.AttackUppercut:
                {
                    bool active = profile.Uppercut.IsActive(state.ActionFrame);
                    torsoTilt = active ? 12f : -18f;
                    torsoY = 1.15f; headY = 1.76f;
                    fArmX = 0.38f; fArmY = active ? 1.88f : 1.10f; fArmRot = 82f; fArmW = 0.95f;
                    fLegX = 0.26f; fLegY = 0.62f; fLegRot = -45f;
                    showArc = active;
                    arcPos = new Vector3(0.55f, 1.65f, 0f);
                    arcScale = new Vector3(0.95f, 1.45f, 1f);
                    arcCol = new Color(1f, 0.72f, 0.2f, 0.82f);
                    break;
                }
                case FighterAction.AttackSuper:
                {
                    bool active = profile.Super.IsActive(state.ActionFrame);
                    torsoTilt = active ? -24f : 18f;
                    fArmX = active ? 0.95f : -0.22f;
                    bArmX = active ? 0.85f : -0.28f;
                    fArmY = 1.20f; bArmY = 1.08f;
                    fArmW = 1.15f; bArmW = 1.05f;
                    showArc = active;
                    arcPos = new Vector3(1.55f, 1.20f, 0f);
                    arcScale = new Vector3(2.10f, 1.05f, 1f);
                    arcCol = new Color(profile.EnergyColor.r, profile.EnergyColor.g, profile.EnergyColor.b, 0.90f);
                    break;
                }
                case FighterAction.Hitstun:
                {
                    torsoTilt = 26f;
                    headX = -0.18f; headY = 1.56f;
                    fArmX = 0.16f; fArmY = 1.34f; fArmRot = 55f;
                    bArmX = -0.38f; bArmY = 1.24f; bArmRot = -50f;
                    break;
                }
                case FighterAction.Blockstun:
                {
                    torsoTilt = 10f;
                    fArmX = 0.34f; fArmY = 1.28f; fArmRot = 72f;
                    bArmX = 0.24f; bArmY = 1.20f; bArmRot = 68f;
                    showArc = true;
                    arcPos = new Vector3(0.56f, 1.20f, 0f);
                    arcScale = new Vector3(0.32f, 1.15f, 1f);
                    arcCol = new Color(0.4f, 0.85f, 1f, 0.65f);
                    break;
                }
                case FighterAction.Knockdown:
                case FighterAction.Knockout:
                {
                    if (state.StunFrames == 0 || !state.IsGrounded)
                    {
                        // Airborne tumble knockback
                        torsoY = 1.05f; torsoTilt = 56f;
                        headX = -0.45f; headY = 1.42f;
                        fLegX = 0.48f; fLegY = 0.64f; fLegRot = 52f;
                        bLegX = 0.34f; bLegY = 0.56f; bLegRot = 38f;
                        fArmX = 0.12f; fArmY = 1.38f; fArmRot = 64f;
                        bArmX = -0.34f; bArmY = 1.24f; bArmRot = -45f;
                    }
                    else
                    {
                        // Ground impact bounce -> flat on ground
                        float impactBounce = state.ActionFrame < 8 ? Mathf.Sin(state.ActionFrame * 0.4f) * 0.14f : 0f;
                        torsoY = 0.28f + impactBounce; torsoTilt = 88f;
                        headX = -0.72f; headY = 0.30f + impactBounce;
                        fLegX = 0.65f; fLegY = 0.24f + impactBounce; fLegRot = state.ActionFrame < 10 ? 60f : 88f;
                        bLegX = 0.55f; bLegY = 0.20f + impactBounce; bLegRot = 82f;
                        fArmX = -0.20f; fArmY = 0.36f + impactBounce; fArmRot = 12f;
                        bArmX = -0.45f; bArmY = 0.24f + impactBounce; bArmRot = -15f;
                    }
                    break;
                }
                case FighterAction.Wakeup:
                {
                    // Kneeling -> pushing up smoothly into standing stance
                    float rise = Mathf.Clamp01(state.ActionFrame / 16f);
                    torsoY = Mathf.Lerp(0.56f, 1.00f, rise);
                    torsoTilt = Mathf.Lerp(-24f, 0f, rise);
                    headY = Mathf.Lerp(1.06f, 1.60f, rise);
                    headX = Mathf.Lerp(0.18f, 0.05f, rise);
                    fLegX = 0.28f; fLegY = Mathf.Lerp(0.22f, 0.38f, rise); fLegRot = Mathf.Lerp(-32f, -8f, rise);
                    bLegX = -0.26f; bLegY = Mathf.Lerp(0.20f, 0.38f, rise); bLegRot = Mathf.Lerp(40f, 10f, rise);
                    fArmX = 0.32f; fArmY = Mathf.Lerp(0.45f, 1.14f, rise); fArmRot = Mathf.Lerp(-45f, 12f, rise);
                    bArmX = -0.18f; bArmY = Mathf.Lerp(0.50f, 1.10f, rise); bArmRot = Mathf.Lerp(-30f, -18f, rise);
                    break;
                }
                case FighterAction.Victory:
                {
                    float bounce = Mathf.Abs(Mathf.Sin(t * 0.22f)) * 0.14f;
                    torsoY = 1.06f + bounce;
                    headY = 1.66f + bounce;
                    fArmX = 0.28f; fArmY = 1.72f + bounce; fArmRot = 80f;
                    bArmX = -0.28f; bArmY = 1.68f + bounce; bArmRot = -80f;
                    break;
                }
            }

            _torso.localPosition = new Vector3(0f, torsoY, 0f);
            _torso.localRotation = Quaternion.Euler(0f, 0f, torsoTilt);
            _torso.localScale = new Vector3(0.68f, 0.78f, 1f);

            _belt.localPosition = new Vector3(0f, torsoY - 0.24f, 0f);
            _belt.localRotation = Quaternion.Euler(0f, 0f, torsoTilt);
            _belt.localScale = new Vector3(0.72f, 0.14f, 1f);

            _head.localPosition = new Vector3(headX, headY, 0f);
            _head.localScale = new Vector3(0.46f, 0.46f, 1f);

            _headband.localPosition = new Vector3(headX + 0.02f, headY + 0.10f, 0f);
            _headband.localScale = new Vector3(0.48f, 0.11f, 1f);

            float tailWave = Mathf.Sin(Time.time * 12f + state.PosX * 0.01f) * 14f;
            _headbandTail.localPosition = new Vector3(headX - 0.32f, headY + 0.04f, 0f);
            _headbandTail.localRotation = Quaternion.Euler(0f, 0f, -18f + tailWave);
            _headbandTail.localScale = new Vector3(0.36f, 0.09f, 1f);

            _frontLeg.localPosition = new Vector3(fLegX, fLegY, 0f);
            _frontLeg.localRotation = Quaternion.Euler(0f, 0f, fLegRot);
            _frontLeg.localScale = new Vector3(0.24f, 0.76f, 1f);

            _backLeg.localPosition = new Vector3(bLegX, bLegY, 0f);
            _backLeg.localRotation = Quaternion.Euler(0f, 0f, bLegRot);
            _backLeg.localScale = new Vector3(0.24f, 0.76f, 1f);

            _frontArm.localPosition = new Vector3(fArmX, fArmY, 0f);
            _frontArm.localRotation = Quaternion.Euler(0f, 0f, fArmRot);
            _frontArm.localScale = new Vector3(fArmW, 0.21f, 1f);

            _backArm.localPosition = new Vector3(bArmX, bArmY, 0f);
            _backArm.localRotation = Quaternion.Euler(0f, 0f, bArmRot);
            _backArm.localScale = new Vector3(bArmW, 0.20f, 1f);

            _attackArc.gameObject.SetActive(showArc);
            if (showArc)
            {
                _attackArc.localPosition = arcPos;
                _attackArc.localScale = arcScale;
                _attackArcSr.color = arcCol;
            }
            }

            // Comic Crescent Slash Arc VFX on active melee attacks (disabled for Kumiko's Light/Heavy/Super so her Star, Banteng, and Garuda holograms shine!)
            if (_comicSlashArc != null)
            {
                bool isKumikoHoloAttack = state.CharacterId == FightSimulation.KUMIKO_ID &&
                                          (state.Action == FighterAction.AttackLight ||
                                           state.Action == FighterAction.AttackHeavy ||
                                           state.Action == FighterAction.AttackSuper);
                bool isNerdStationeryAttack = state.CharacterId == FightSimulation.NERD_GUY_ID &&
                                              (state.Action == FighterAction.AttackLight ||
                                               state.Action == FighterAction.AttackHeavy ||
                                               state.Action == FighterAction.AttackSuper);
                bool isPatriotSolarAttack = state.CharacterId == FightSimulation.PATRIOT_ID &&
                                            (state.Action == FighterAction.AttackLight ||
                                             state.Action == FighterAction.AttackHeavy ||
                                             state.Action == FighterAction.AttackLowKick ||
                                             state.Action == FighterAction.AttackUppercut ||
                                             state.Action == FighterAction.AttackSuper);
                bool isAisyahTasbihAttack = state.CharacterId == FightSimulation.AISYAH_ID &&
                                            (state.Action == FighterAction.AttackLight ||
                                             state.Action == FighterAction.AttackHeavy ||
                                             state.Action == FighterAction.AttackLowKick ||
                                             state.Action == FighterAction.AttackUppercut ||
                                             state.Action == FighterAction.AttackSuper);
                bool isMathChalkAttack = state.CharacterId == FightSimulation.MATH_TEACHER_ID &&
                                         (state.Action == FighterAction.AttackLight ||
                                          state.Action == FighterAction.AttackHeavy ||
                                          state.Action == FighterAction.AttackSuper);
                bool isFirstAidSpecialAttack = state.CharacterId == FightSimulation.FIRST_AID_ID &&
                                               (state.Action == FighterAction.AttackLight ||
                                                state.Action == FighterAction.AttackSuper);
                bool isPrincipalCrimsonAttack = state.CharacterId == FightSimulation.PRINCIPAL_ID &&
                                                (state.Action == FighterAction.AttackLight ||
                                                 state.Action == FighterAction.AttackHeavy ||
                                                 state.Action == FighterAction.AttackUppercut ||
                                                 state.Action == FighterAction.AttackSuper);
                bool suppressSlash = isKumikoHoloAttack || isNerdStationeryAttack || isPatriotSolarAttack || isAisyahTasbihAttack || isMathChalkAttack || isFirstAidSpecialAttack || isPrincipalCrimsonAttack;
                bool showSlash = false;
                Vector3 sPos = new Vector3(0.55f, 1.35f, -0.05f);
                Vector3 sScale = new Vector3(1.9f, 1.55f, 1f);
                float sRot = 0f;
                Color sCol = Color.Lerp(profile.EnergyColor, Color.white, 0.22f);
                sCol.a = 0.88f;

                if (!suppressSlash && state.Action == FighterAction.AttackLight && profile.Light.IsActive(state.ActionFrame))
                {
                    showSlash = true;
                    sPos = new Vector3(0.70f, 1.32f, -0.05f);
                    sScale = new Vector3(1.55f, 1.15f, 1f);
                    sRot = -18f;
                }
                else if (!suppressSlash && state.Action == FighterAction.AttackHeavy && profile.Heavy.IsActive(state.ActionFrame))
                {
                    showSlash = true;
                    sPos = new Vector3(0.68f, 1.36f, -0.05f);
                    sScale = new Vector3(2.35f, 1.85f, 1f);
                    sRot = -8f;
                }
                else if (!suppressSlash && state.Action == FighterAction.AttackLowKick && profile.Heavy.IsActive(state.ActionFrame))
                {
                    showSlash = true;
                    sPos = new Vector3(0.75f, 0.42f, -0.05f);
                    sScale = new Vector3(2.15f, 0.92f, 1f);
                    sRot = -142f;
                }
                else if (!suppressSlash && state.Action == FighterAction.AttackUppercut && profile.Uppercut.IsActive(state.ActionFrame))
                {
                    showSlash = true;
                    sPos = new Vector3(0.45f, 1.75f, -0.05f);
                    sScale = new Vector3(1.95f, 2.35f, 1f);
                    sRot = 42f;
                }
                else if (!suppressSlash && state.Action == FighterAction.AttackSuper && profile.Super.IsActive(state.ActionFrame))
                {
                    showSlash = true;
                    sPos = new Vector3(0.95f, 1.30f, -0.05f);
                    sScale = new Vector3(3.1f, 2.4f, 1f);
                    sRot = -5f;
                    sCol = Color.Lerp(profile.EnergyColor, ArcadeStyleUI.HotYellow, 0.35f);
                    sCol.a = 0.94f;
                }

                _comicSlashArc.gameObject.SetActive(showSlash);
                if (showSlash)
                {
                    _comicSlashArc.localPosition = sPos;
                    _comicSlashArc.localRotation = Quaternion.Euler(0f, 0f, sRot);
                    _comicSlashArc.localScale = sScale;
                    _comicSlashArcSr.color = sCol;
                }
            }

            // Kumiko (Pancasila Teacher) Signature Hologram VFX: Yellow Star, Red Banteng, Green Beringin, Golden 3x Garuda
            UpdateKumikoHologramVfx(in state, in profile);

            // Guitarist Bro Signature Sonic Shockwave & Musical Note VFX + Universal Sonic Stun Halo on Stunned Targets
            UpdateGuitaristBroSonicVfx(in state, in profile);
            UpdateSonicStunHaloVfx(in state);

            // Nerd Guy Signature Thrown Stationery VFX (Pencils, Spinning Rulers, Erasers, Notebooks & Stationery Storm)
            UpdateNerdGuyStationeryVfx(in state, in profile);

            // Patriot Signature Yellow Solar Orb Attacks & ONE PUNCH Charge/Dash/Impact VFX
            UpdatePatriotSolarVfx(in state, in profile);

            // Math Teacher (Id=4) Signature Chalk Throw, Chalk Dust, Floating Math Formulas & UJIAN AKHIR Chalkboard VFX
            UpdateMathTeacherVfx(in state, in profile);

            // Aisyah Signature Emerald Tasbih Whip, Giant 3-Lash Ultimate, Healing Prayer & Divine Book Guard VFX
            UpdateAisyahTasbihVfx(in state, in profile);

            // Kepala Sekolah (Id=1) Signature Crimson Uppercut, Fiery Shockwaves & TATA TERTIB Ultimate VFX
            UpdatePrincipalCrimsonVfx(in state, in profile);

            // First Aid (Id=7) Signature Tusuk Ganda Cyan Streaks, Self Heal Crosses & AMBULANCE RUSH VFX
            UpdateFirstAidVfx(in state, in profile);

            // Dance Machine (Id=8) Signature Beat Rings, MJ Star Kick, Dash & Moonwalk Trails, Brazil Samba Frenzy & Vertical Split Shield VFX
            UpdateDanceMachineVfx(in state, in profile);

            // Glowing Energy Projectile (Kumiko fires spinning Yellow Hologram Star; Guitarist Bro fires Purple/Magenta Sonic Shockwave!)
            bool hasProj = state.Projectile.Active != 0;
            _projectile.gameObject.SetActive(hasProj);
            if (hasProj)
            {
                float pw = (state.Projectile.HalfW > 0 ? state.Projectile.HalfW : FightSimulation.PROJECTILE_HALF_W) * 2f * INV_SCALE;
                float ph = (state.Projectile.HalfH > 0 ? state.Projectile.HalfH : FightSimulation.PROJECTILE_HALF_H) * 2f * INV_SCALE;
                float pulse = 1f + Mathf.Sin(Time.time * 28f) * 0.12f;
                float projDir = state.Projectile.VelX != 0 ? (state.Projectile.VelX > 0 ? 1f : -1f) : facing;
                _projectile.position = new Vector3(state.Projectile.PosX * INV_SCALE, state.Projectile.PosY * INV_SCALE, 0f);

                Sprite kumikoRantai = state.CharacterId == FightSimulation.KUMIKO_ID ? FighterSpriteLibrary.GetKumikoRantaiVfx() : null;
                if (kumikoRantai != null)
                {
                    // Kumiko Range Attack (L): Summoned Golden Hologram Rantai (Sila-2 Chain) streaking horizontally!
                    float shimmerP = 0.86f + Mathf.Sin(Time.time * 42f) * 0.08f;
                    float waveTilt = Mathf.Sin(Time.time * 26f) * 3.5f;
                    _projectileSr.sprite = kumikoRantai;
                    _projectile.localScale = new Vector3(0.76f * projDir * pulse, 0.72f, 1f);
                    _projectile.localRotation = Quaternion.Euler(0f, 0f, waveTilt);
                    _projectileSr.color = new Color(1f, 0.96f, 0.78f, 0.95f * shimmerP);
                    _projectileCore.gameObject.SetActive(true);
                    _projectileCoreSr.sprite = GetCircleSprite();
                    _projectileCore.localScale = new Vector3(2.40f * pulse, 0.58f * pulse, 1f);
                    _projectileCoreSr.color = new Color(1.00f, 0.76f, 0.16f, 0.24f);
                }
                else if (state.CharacterId == FightSimulation.GUITARIST_BRO_ID)
                {
                    _projectileSr.sprite = GetShockwaveRingSprite();
                    _projectile.localScale = new Vector3(pw * 1.35f * pulse, ph * 1.45f * pulse, 1f);
                    _projectile.localRotation = Quaternion.Euler(0f, 0f, -Time.time * 240f * projDir);
                    _projectileSr.color = new Color(0.92f, 0.18f, 1.00f, 0.95f);
                    _projectileCore.gameObject.SetActive(true);
                    _projectileCoreSr.sprite = GetMusicNoteSprite();
                    _projectileCore.localScale = new Vector3(0.45f, 0.45f, 1f);
                    _projectileCoreSr.color = new Color(1f, 0.72f, 0.96f, 1f);
                }
                else if (state.CharacterId == FightSimulation.NERD_GUY_ID)
                {
                    // Range Attack (L): Spinning 4x-AA translucent cyan acrylic Penggaris Segitiga!
                    Sprite triSp = FighterSpriteLibrary.GetNerdSetSquareVfx() ?? FighterSpriteLibrary.GetNerdRulerVfx();
                    if (triSp != null)
                    {
                        _projectileSr.sprite = triSp;
                        float sz = Mathf.Max(pw, ph) * 0.96f;
                        _projectile.localScale = new Vector3(sz * projDir, sz, 1f);
                        _projectile.localRotation = Quaternion.Euler(0f, 0f, -Time.time * 620f * projDir);
                        _projectileSr.color = Color.white;
                        _projectileCore.gameObject.SetActive(true);
                        _projectileCoreSr.sprite = GetCircleSprite();
                        _projectileCore.localScale = new Vector3(0.70f * pulse, 0.70f * pulse, 1f);
                        _projectileCoreSr.color = new Color(0.22f, 0.84f, 1f, 0.22f);
                    }
                    else
                    {
                        _projectileSr.sprite = GetCircleSprite();
                        _projectile.localScale = new Vector3(pw * 1.15f * pulse, ph * 1.15f * pulse, 1f);
                        _projectile.localRotation = Quaternion.identity;
                        _projectileSr.color = profile.EnergyColor;
                        _projectileCore.gameObject.SetActive(true);
                        _projectileCoreSr.sprite = GetCircleSprite();
                        _projectileCore.localScale = new Vector3(0.55f, 0.55f, 1f);
                        _projectileCoreSr.color = Color.white;
                    }
                }
                else if (state.CharacterId == FightSimulation.FIRST_AID_ID)
                {
                    Sprite syringeSp = FighterSpriteLibrary.GetFirstAidSyringeVfx();
                    if (syringeSp != null)
                    {
                        _projectileSr.sprite = syringeSp;
                        _projectile.localScale = new Vector3(1.10f * projDir, 1.10f, 1f);
                        _projectile.localRotation = Quaternion.identity;
                        _projectileSr.color = Color.white;
                        _projectileCore.gameObject.SetActive(true);
                        _projectileCoreSr.sprite = GetCircleSprite();
                        _projectileCore.localScale = new Vector3(0.65f * pulse, 0.34f * pulse, 1f);
                        _projectileCoreSr.color = new Color(0.18f, 0.96f, 1.00f, 0.38f);
                    }
                    else
                    {
                        _projectileSr.sprite = GetCircleSprite();
                        _projectile.localScale = new Vector3(pw * 1.15f * pulse, ph * 1.15f * pulse, 1f);
                        _projectile.localRotation = Quaternion.identity;
                        _projectileSr.color = profile.EnergyColor;
                        _projectileCore.gameObject.SetActive(true);
                        _projectileCoreSr.sprite = GetCircleSprite();
                        _projectileCore.localScale = new Vector3(0.55f, 0.55f, 1f);
                        _projectileCoreSr.color = Color.white;
                    }
                }
                else if (state.CharacterId == FightSimulation.PRINCIPAL_ID)
                {
                    Sprite bookSp = FighterSpriteLibrary.GetPrincipalRulebookVfx();
                    if (bookSp != null)
                    {
                        _projectileSr.sprite = bookSp;
                        float bkSz = Mathf.Max(pw, ph) * 0.96f;
                        _projectile.localScale = new Vector3(bkSz * projDir, bkSz, 1f);
                        _projectile.localRotation = Quaternion.Euler(0f, 0f, -Time.time * 640f * projDir);
                        _projectileSr.color = Color.white;
                        _projectileCore.gameObject.SetActive(true);
                        _projectileCoreSr.sprite = GetCircleSprite();
                        _projectileCore.localScale = new Vector3(0.75f * pulse, 0.75f * pulse, 1f);
                        _projectileCoreSr.color = new Color(1.00f, 0.28f, 0.10f, 0.42f);
                    }
                    else
                    {
                        _projectileSr.sprite = GetCircleSprite();
                        _projectile.localScale = new Vector3(pw * 1.15f * pulse, ph * 1.15f * pulse, 1f);
                        _projectile.localRotation = Quaternion.identity;
                        _projectileSr.color = profile.EnergyColor;
                        _projectileCore.gameObject.SetActive(true);
                        _projectileCoreSr.sprite = GetCircleSprite();
                        _projectileCore.localScale = new Vector3(0.55f, 0.55f, 1f);
                        _projectileCoreSr.color = Color.white;
                    }
                }
                else if (state.CharacterId == FightSimulation.PATRIOT_ID)
                {
                    _projectileSr.sprite = GetSolarOrbSprite();
                    float orbSz = Mathf.Max(pw, ph) * 1.95f * pulse;
                    _projectile.localScale = new Vector3(orbSz, orbSz, 1f);
                    _projectile.localRotation = Quaternion.Euler(0f, 0f, -Time.time * 260f * projDir);
                    _projectileSr.color = Color.white;
                    _projectileCore.gameObject.SetActive(false);
                }
                else if (state.CharacterId == FightSimulation.MATH_TEACHER_ID)
                {
                    Sprite chalkSp = FighterSpriteLibrary.GetMathChalkVfx();
                    if (chalkSp != null)
                    {
                        _projectileSr.sprite = chalkSp;
                        _projectile.localScale = new Vector3(0.95f * projDir, 0.95f, 1f);
                        _projectile.localRotation = Quaternion.Euler(0f, 0f, -12f * projDir);
                        _projectileSr.color = Color.white;
                        _projectileCore.gameObject.SetActive(true);
                        _projectileCoreSr.sprite = GetCircleSprite();
                        _projectileCore.localScale = new Vector3(0.70f * pulse, 0.36f * pulse, 1f);
                        _projectileCoreSr.color = new Color(0.38f, 1.00f, 0.96f, 0.38f);
                    }
                    else
                    {
                        _projectileSr.sprite = GetCircleSprite();
                        _projectile.localScale = new Vector3(pw * 1.15f * pulse, ph * 1.15f * pulse, 1f);
                        _projectile.localRotation = Quaternion.identity;
                        _projectileSr.color = profile.EnergyColor;
                        _projectileCore.gameObject.SetActive(true);
                        _projectileCoreSr.sprite = GetCircleSprite();
                        _projectileCore.localScale = new Vector3(0.55f, 0.55f, 1f);
                        _projectileCoreSr.color = Color.white;
                    }
                }
                else
                {
                    _projectileSr.sprite = GetCircleSprite();
                    _projectile.localScale = new Vector3(pw * 1.15f * pulse, ph * 1.15f * pulse, 1f);
                    _projectile.localRotation = Quaternion.identity;
                    _projectileSr.color = profile.EnergyColor;
                    _projectileCore.gameObject.SetActive(true);
                    _projectileCoreSr.sprite = GetCircleSprite();
                    _projectileCore.localScale = new Vector3(0.55f, 0.55f, 1f);
                    _projectileCoreSr.color = Color.white;
                }
            }

            // Hitbox / Hurtbox Debug Overlay
            _hurtboxVis.gameObject.SetActive(ShowDebugBoxes);
            if (ShowDebugBoxes)
            {
                FixBox hurt = FightSimulation.GetHurtbox(in state);
                PositionBox(_hurtboxVis, in hurt);

                bool hasHit = FightSimulation.TryGetActiveHitbox(in state, out FixBox hit, out _);
                _hitboxVis.gameObject.SetActive(hasHit);
                if (hasHit) PositionBox(_hitboxVis, in hit);
            }
            else
            {
                _hitboxVis.gameObject.SetActive(false);
            }
        }

        private void UpdateKumikoHologramVfx(in FighterState state, in FighterProfile profile)
        {
            if (_holoMain == null) return;

            _holoMain.gameObject.SetActive(false);
            _holoScanBar.gameObject.SetActive(false);
            _holoGuardArc.gameObject.SetActive(false);
            for (int i = 0; i < _holoTrails.Length; i++)
            {
                _holoTrails[i].gameObject.SetActive(false);
            }

            if (state.CharacterId != FightSimulation.KUMIKO_ID) return;

            int f = state.ActionFrame;
            float shimmer = 0.84f + Mathf.Sin(Time.time * 38f + f * 0.7f) * 0.08f;
            float scanPhase = Mathf.Repeat(Time.time * 0.95f, 1f);

            // 1. NORMAL ATTACK (Light — J): VFX Bintang Melee! Crisp Golden Hologram Star burst at pointer strike!
            if (state.Action == FighterAction.AttackLight)
            {
                int start = profile.Light.Startup;
                int activeEnd = start + profile.Light.Active;
                int end = activeEnd + 3;
                if (f >= start && f <= end)
                {
                    Sprite starSp = FighterSpriteLibrary.GetKumikoStarVfx();
                    if (starSp != null)
                    {
                        float t = Mathf.Clamp01((f - start) / (float)Mathf.Max(1, profile.Light.Active));
                        float fade = f >= activeEnd
                            ? Mathf.Clamp01(1f - (f - activeEnd) / 3.5f)
                            : 1f;
                        // Melee strike zone right off Kumiko's wooden pointer tip (+1.02u -> +1.46u)
                        float starX = Mathf.Lerp(1.02f, 1.46f, t);
                        float starY = 1.32f;
                        float spinDeg = -(f - start) * 44f;
                        float popScale = Mathf.Lerp(0.36f, 0.64f, Mathf.Sin(t * Mathf.PI * 0.75f));

                        _holoMain.gameObject.SetActive(true);
                        _holoMainSr.sprite = starSp;
                        _holoMainSr.sortingOrder = 20;
                        _holoMain.localPosition = new Vector3(starX, starY, -0.05f);
                        _holoMain.localRotation = Quaternion.Euler(0f, 0f, spinDeg);
                        _holoMain.localScale = new Vector3(popScale, popScale, 1f);
                        _holoMainSr.color = new Color(1f, 0.96f, 0.72f, 0.94f * shimmer * fade);

                        // 3 radiating golden hologram mini-star melee impact sparks bursting around the pointer tip!
                        float burstR = 0.22f + t * 0.42f;
                        for (int i = 0; i < 3; i++)
                        {
                            float aRad = (i * 120f + (f - start) * 18f) * Mathf.Deg2Rad;
                            float sx = starX + Mathf.Cos(aRad) * burstR;
                            float sy = starY + Mathf.Sin(aRad) * burstR * 0.78f;
                            float spScale = popScale * (0.44f - i * 0.05f);
                            _holoTrails[i].gameObject.SetActive(true);
                            _holoTrailSrs[i].sprite = starSp;
                            _holoTrailSrs[i].sortingOrder = 19 - i;
                            _holoTrails[i].localPosition = new Vector3(sx, sy, -0.04f);
                            _holoTrails[i].localRotation = Quaternion.Euler(0f, 0f, -spinDeg + i * 35f);
                            _holoTrails[i].localScale = new Vector3(spScale, spScale, 1f);
                            _holoTrailSrs[i].color = new Color(1f, 0.90f, 0.34f, 0.65f * fade);
                        }

                        // Sharp golden hologram melee strike flash line
                        _holoScanBar.gameObject.SetActive(true);
                        _holoScanBar.localPosition = new Vector3(starX, starY, -0.06f);
                        _holoScanBar.localRotation = Quaternion.Euler(0f, 0f, -12f);
                        _holoScanBar.localScale = new Vector3(1.15f + t * 0.45f, 0.055f, 1f);
                        _holoScanBarSr.color = new Color(1f, 0.95f, 0.60f, 0.58f * fade);
                    }
                }
                return;
            }

            // 1B. RANGE ATTACK (Special — L): Summon Golden Hologram Rantai emerging from wooden pointer!
            if (state.Action == FighterAction.AttackSpecial)
            {
                int start = Mathf.Max(2, profile.Fireball.Startup - 5);
                int end = profile.Fireball.Startup + 10;
                if (f >= start && f <= end)
                {
                    Sprite rantaiSp = FighterSpriteLibrary.GetKumikoRantaiVfx();
                    if (rantaiSp != null)
                    {
                        float t = Mathf.Clamp01((f - start) / (float)Mathf.Max(1, end - start));
                        float fade = f < profile.Fireball.Startup
                            ? Mathf.Clamp01((f - start + 1) / 4f)
                            : Mathf.Clamp01(1f - (f - profile.Fireball.Startup) / 10f);
                        float cx = Mathf.Lerp(1.05f, 1.95f, t);
                        float cy = 1.26f;

                        _holoMain.gameObject.SetActive(true);
                        _holoMainSr.sprite = rantaiSp;
                        _holoMainSr.sortingOrder = 20;
                        _holoMain.localPosition = new Vector3(cx, cy, -0.05f);
                        _holoMain.localRotation = Quaternion.identity;
                        _holoMain.localScale = new Vector3(Mathf.Lerp(0.35f, 0.78f, t), 0.68f, 1f);
                        _holoMainSr.color = new Color(1f, 0.94f, 0.72f, 0.88f * shimmer * fade);

                        // Luminous golden hologram summon scan-bar across the launching chain
                        _holoScanBar.gameObject.SetActive(true);
                        _holoScanBar.localPosition = new Vector3(cx, cy + Mathf.Lerp(-0.35f, 0.35f, scanPhase), -0.06f);
                        _holoScanBar.localRotation = Quaternion.identity;
                        _holoScanBar.localScale = new Vector3(1.65f, 0.055f, 1f);
                        _holoScanBarSr.color = new Color(1f, 0.92f, 0.50f, 0.55f * fade);
                    }
                }
                return;
            }

            // 2. HEAVY ATTACK: Red Hologram Banteng emerging from BEHIND Kumiko and charging fiercely forward!
            if (state.Action == FighterAction.AttackHeavy && state.IsGrounded)
            {
                int start = profile.Heavy.Startup - 2;
                int activeStart = profile.Heavy.Startup;
                int activeEnd = activeStart + profile.Heavy.Active;
                int end = activeEnd + 4;
                if (f >= start && f <= end)
                {
                    Sprite bullSp = FighterSpriteLibrary.GetKumikoBantengVfx();
                    if (bullSp != null)
                    {
                        float bullX;
                        float fade = 1f;
                        if (f < activeStart)
                        {
                            // Materializing behind Kumiko
                            float m = (f - start + 1) / 3f;
                            bullX = -1.65f;
                            fade = Mathf.Clamp01(m);
                        }
                        else if (f <= activeEnd)
                        {
                            float t = (f - activeStart) / (float)Mathf.Max(1, profile.Heavy.Active);
                            bullX = Mathf.Lerp(-1.55f, 4.45f, t);
                        }
                        else
                        {
                            float outT = (f - activeEnd) / 4f;
                            bullX = 4.45f + outT * 0.45f;
                            fade = Mathf.Clamp01(1f - outT);
                        }

                        float gallopY = 1.12f + Mathf.Sin(f * 0.85f) * 0.08f;
                        float bullScale = 0.92f;

                        _holoMain.gameObject.SetActive(true);
                        _holoMainSr.sprite = bullSp;
                        _holoMainSr.sortingOrder = 20;
                        _holoMain.localPosition = new Vector3(bullX, gallopY, -0.06f);
                        _holoMain.localRotation = Quaternion.Euler(0f, 0f, -2.5f);
                        _holoMain.localScale = new Vector3(bullScale, bullScale, 1f);
                        _holoMainSr.color = new Color(1f, 0.88f, 0.90f, 0.86f * shimmer * fade);

                        // 2 crimson hologram afterimages trailing behind the charging Banteng
                        for (int i = 0; i < 2; i++)
                        {
                            _holoTrails[i].gameObject.SetActive(true);
                            _holoTrailSrs[i].sprite = bullSp;
                            _holoTrailSrs[i].sortingOrder = 18 - i;
                            _holoTrails[i].localPosition = new Vector3(bullX - (i + 1) * 0.45f, gallopY - (i + 1) * 0.02f, -0.05f);
                            _holoTrails[i].localRotation = Quaternion.Euler(0f, 0f, -2.5f);
                            _holoTrails[i].localScale = new Vector3(bullScale * (0.95f - i * 0.06f), bullScale * (0.95f - i * 0.06f), 1f);
                            _holoTrailSrs[i].color = new Color(1f, 0.20f, 0.32f, (0.38f - i * 0.14f) * fade);
                        }

                        // Moving luminous horizontal hologram optical sweep bar
                        _holoScanBar.gameObject.SetActive(true);
                        _holoScanBar.localPosition = new Vector3(bullX, gallopY + Mathf.Lerp(-0.75f, 0.75f, scanPhase), -0.07f);
                        _holoScanBar.localRotation = Quaternion.identity;
                        _holoScanBar.localScale = new Vector3(2.2f, 0.065f, 1f);
                        _holoScanBarSr.color = new Color(1f, 0.72f, 0.78f, 0.42f * fade);
                    }
                }
                return;
            }

            // 3. DEFENCE / GUARD: Green Hologram Pohon Beringin Shield + Emerald Protective Barrier Arc!
            bool isBlocking = state.Action == FighterAction.Blockstun;
            bool isDefensiveStance = state.Action == FighterAction.Crouch || state.Action == FighterAction.WalkBack;
            if (isBlocking || isDefensiveStance)
            {
                Sprite treeSp = FighterSpriteLibrary.GetKumikoBeringinVfx();
                if (treeSp != null)
                {
                    float strength = isBlocking ? 0.88f : 0.44f;
                    float treeScale = isBlocking ? (0.96f + Mathf.Sin(f * 0.9f) * 0.03f) : 0.80f;
                    float treeY = isBlocking ? 1.32f : 1.18f;

                    // Translucent Green Hologram Pohon Beringin framing Kumiko
                    _holoMain.gameObject.SetActive(true);
                    _holoMainSr.sprite = treeSp;
                    _holoMainSr.sortingOrder = 12; // Behind Kumiko's body so she stands proudly inside the hologram tree
                    _holoMain.localPosition = new Vector3(0.08f, treeY, 0.02f);
                    _holoMain.localRotation = Quaternion.identity;
                    _holoMain.localScale = new Vector3(treeScale, treeScale, 1f);
                    _holoMainSr.color = new Color(0.84f, 1f, 0.92f, strength * shimmer);

                    // Luminous Emerald Protective Shield Arc in front (#BAFF92 matching pancasila.js!)
                    _holoGuardArc.gameObject.SetActive(true);
                    _holoGuardArc.localPosition = new Vector3(0.56f, 1.24f, -0.06f);
                    _holoGuardArc.localRotation = Quaternion.Euler(0f, 0f, -58f);
                    float arcSz = isBlocking ? 2.15f : 1.72f;
                    _holoGuardArc.localScale = new Vector3(arcSz * 0.85f, arcSz, 1f);
                    _holoGuardArcSr.color = new Color(0.73f, 1f, 0.57f, isBlocking ? 0.88f : 0.42f);

                    // Rising green hologram scan-bar across the banyan tree
                    _holoScanBar.gameObject.SetActive(true);
                    _holoScanBar.localPosition = new Vector3(0.08f, treeY + Mathf.Lerp(-0.95f, 0.95f, scanPhase), -0.07f);
                    _holoScanBar.localRotation = Quaternion.identity;
                    _holoScanBar.localScale = new Vector3(isBlocking ? 2.35f : 1.90f, 0.06f, 1f);
                    _holoScanBarSr.color = new Color(0.68f, 1f, 0.84f, isBlocking ? 0.45f : 0.22f);
                }
                return;
            }

            // 4. ULTIMATE (GARUDA NUSANTARA): Golden Hologram Garuda swooping down 3 TIMES!
            if (state.Action == FighterAction.AttackSuper)
            {
                Sprite garudaSp = FighterSpriteLibrary.GetKumikoGarudaVfx();
                if (garudaSp != null && f >= 6 && f <= 54)
                {
                    int diveIdx;
                    float u;
                    float startX, endX, startY, endY, scaleMag, tiltDeg, dirSign;

                    if (f < 20)
                    {
                        // Dive 1: Upper-behind swooping diagonally down-forward
                        diveIdx = 0;
                        u = Mathf.Clamp01((f - 6) / 14f);
                        startX = -2.2f; endX = 3.8f;
                        startY = 4.4f;  endY = 0.90f;
                        scaleMag = 1.00f;
                        tiltDeg = -22f;
                        dirSign = 1f;
                    }
                    else if (f < 34)
                    {
                        // Dive 2: Mirrored swoop from opposite upper sky! (side = -1 matching pancasila.js)
                        diveIdx = 1;
                        u = Mathf.Clamp01((f - 20) / 14f);
                        startX = 4.8f;  endX = -0.8f;
                        startY = 4.5f;  endY = 0.88f;
                        scaleMag = 1.08f;
                        tiltDeg = 22f;
                        dirSign = -1f;
                    }
                    else
                    {
                        // Dive 3: Giant climactic Golden Garuda dive!
                        diveIdx = 2;
                        u = Mathf.Clamp01((f - 34) / 20f);
                        startX = -2.6f; endX = 4.6f;
                        startY = 5.1f;  endY = 0.72f;
                        scaleMag = 1.32f;
                        tiltDeg = -32f;
                        dirSign = 1f;
                    }

                    // Smooth dive arc ease (fast plunge, slight flare at impact)
                    float ease = 1f - Mathf.Pow(1f - u, 1.35f);
                    float gx = Mathf.Lerp(startX, endX, ease);
                    float gy = Mathf.Lerp(startY, endY, ease) + Mathf.Sin(u * Mathf.PI) * 0.25f;
                    float fade = Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI);
                    fade = Mathf.Clamp01(fade * 2.2f);

                    _holoMain.gameObject.SetActive(true);
                    _holoMainSr.sprite = garudaSp;
                    _holoMainSr.sortingOrder = 21;
                    _holoMain.localPosition = new Vector3(gx, gy, -0.08f);
                    _holoMain.localRotation = Quaternion.Euler(0f, 0f, tiltDeg);
                    _holoMain.localScale = new Vector3(dirSign * scaleMag, scaleMag, 1f);
                    _holoMainSr.color = new Color(1f, 0.96f, 0.76f, 0.92f * shimmer * fade);

                    // 2 golden hologram afterimages trailing along the dive vector
                    float dx = (endX - startX) * 0.085f;
                    float dy = (endY - startY) * 0.085f;
                    for (int i = 0; i < 2; i++)
                    {
                        _holoTrails[i].gameObject.SetActive(true);
                        _holoTrailSrs[i].sprite = garudaSp;
                        _holoTrailSrs[i].sortingOrder = 20 - i;
                        _holoTrails[i].localPosition = new Vector3(gx - dx * (i + 1), gy - dy * (i + 1), -0.07f);
                        _holoTrails[i].localRotation = Quaternion.Euler(0f, 0f, tiltDeg);
                        float trS = scaleMag * (0.94f - i * 0.08f);
                        _holoTrails[i].localScale = new Vector3(dirSign * trS, trS, 1f);
                        _holoTrailSrs[i].color = new Color(1f, 0.78f, 0.14f, (0.36f - i * 0.13f) * fade);
                    }

                    // Radiant golden hologram optical sweep across Garuda's wings
                    _holoScanBar.gameObject.SetActive(true);
                    _holoScanBar.localPosition = new Vector3(gx, gy + Mathf.Lerp(-1.1f, 1.1f, scanPhase), -0.09f);
                    _holoScanBar.localRotation = Quaternion.Euler(0f, 0f, tiltDeg * 0.4f);
                    _holoScanBar.localScale = new Vector3((2.6f + diveIdx * 0.4f), 0.08f, 1f);
                    _holoScanBarSr.color = new Color(1f, 0.94f, 0.56f, 0.48f * fade);
                }
            }
        }

        private void UpdateGuitaristBroSonicVfx(in FighterState state, in FighterProfile profile)
        {
            if (_sonicRings == null) return;

            for (int i = 0; i < _sonicRings.Length; i++) _sonicRings[i].gameObject.SetActive(false);
            for (int i = 0; i < _musicNotes.Length; i++) _musicNotes[i].gameObject.SetActive(false);

            if (state.CharacterId != FightSimulation.GUITARIST_BRO_ID) return;

            int f = state.ActionFrame;
            Color purple = new Color(0.64f, 0.16f, 1.00f, 1f);
            Color magenta = new Color(1.00f, 0.14f, 0.72f, 1f);
            Color hotPink = new Color(1.00f, 0.62f, 0.94f, 1f);

            // 1. LIGHT ATTACK (J): Playing guitar with medium-range purple/magenta shockwave + musical notes!
            if (state.Action == FighterAction.AttackLight && f >= profile.Light.Startup - 1 && f <= profile.Light.Startup + profile.Light.Active + 4)
            {
                float t = Mathf.Clamp01((f - (profile.Light.Startup - 1)) / (float)(profile.Light.Active + 4));
                float fade = 1f - t * 0.85f;
                for (int i = 0; i < 2; i++)
                {
                    float phase = Mathf.Clamp01(t - i * 0.18f);
                    if (phase <= 0f) continue;
                    _sonicRings[i].gameObject.SetActive(true);
                    float rx = Mathf.Lerp(0.55f, 1.95f, phase);
                    float sz = Mathf.Lerp(0.75f, 2.25f, phase) * (i == 0 ? 1f : 0.78f);
                    _sonicRings[i].localPosition = new Vector3(rx, 1.18f, -0.06f);
                    _sonicRings[i].localRotation = Quaternion.Euler(0f, 0f, f * (i == 0 ? 18f : -24f));
                    _sonicRings[i].localScale = new Vector3(sz * 0.78f, sz, 1f);
                    Color c = i == 0 ? magenta : purple;
                    c.a = fade * (i == 0 ? 0.92f : 0.75f);
                    _sonicRingSrs[i].color = c;
                }

                for (int i = 0; i < 4; i++)
                {
                    float ang = (-0.55f + i * 0.38f) + t * 0.25f;
                    float dist = Mathf.Lerp(0.45f, 2.15f, t) + (i % 2) * 0.22f;
                    _musicNotes[i].gameObject.SetActive(true);
                    _musicNotes[i].localPosition = new Vector3(0.35f + Mathf.Cos(ang) * dist, 1.15f + Mathf.Sin(ang) * dist * 0.75f, -0.07f);
                    _musicNotes[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(f * 0.6f + i * 1.4f) * 20f);
                    float ns = Mathf.Lerp(0.34f, 0.48f, Mathf.Sin(t * Mathf.PI));
                    _musicNotes[i].localScale = new Vector3(ns, ns, 1f);
                    Color nc = (i % 2 == 0) ? hotPink : magenta;
                    nc.a = fade;
                    _musicNoteSrs[i].color = nc;
                }
                return;
            }

            // 2. HEAVY ATTACK (K): Guitar smash impact burst + flying notes
            if ((state.Action == FighterAction.AttackHeavy || state.Action == FighterAction.AttackLowKick) &&
                f >= profile.Heavy.Startup && f <= profile.Heavy.Startup + profile.Heavy.Active + 4)
            {
                float t = Mathf.Clamp01((f - profile.Heavy.Startup) / (float)(profile.Heavy.Active + 4));
                float fade = 1f - t * 0.85f;
                float hitY = state.Action == FighterAction.AttackLowKick ? 0.50f : 1.16f;
                _sonicRings[0].gameObject.SetActive(true);
                _sonicRings[0].localPosition = new Vector3(1.38f, hitY, -0.06f);
                _sonicRings[0].localRotation = Quaternion.Euler(0f, 0f, -f * 26f);
                float sz = Mathf.Lerp(0.95f, 2.35f, t);
                _sonicRings[0].localScale = new Vector3(sz, sz * 0.72f, 1f);
                _sonicRingSrs[0].color = new Color(magenta.r, magenta.g, magenta.b, fade * 0.92f);

                for (int i = 0; i < 3; i++)
                {
                    float ang = -0.6f + i * 0.65f;
                    float dist = Mathf.Lerp(0.55f, 1.85f, t);
                    _musicNotes[i].gameObject.SetActive(true);
                    _musicNotes[i].localPosition = new Vector3(1.15f + Mathf.Cos(ang) * dist * 0.7f, hitY + Mathf.Sin(ang) * dist * 0.7f, -0.07f);
                    _musicNotes[i].localRotation = Quaternion.Euler(0f, 0f, f * 14f + i * 35f);
                    _musicNotes[i].localScale = new Vector3(0.40f, 0.40f, 1f);
                    _musicNoteSrs[i].color = new Color(purple.r, 0.35f, 1f, fade);
                }
                return;
            }

            // 3. SPECIAL / UPPERCUT: Chord burst or rising sonic riff
            if ((state.Action == FighterAction.AttackSpecial && f >= profile.Fireball.Startup - 1 && f <= profile.Fireball.Startup + 6) ||
                (state.Action == FighterAction.AttackUppercut && profile.Uppercut.IsActive(f)))
            {
                bool isUp = state.Action == FighterAction.AttackUppercut;
                float t = isUp
                    ? Mathf.Clamp01((f - profile.Uppercut.Startup) / (float)Mathf.Max(1, profile.Uppercut.Active))
                    : Mathf.Clamp01((f - (profile.Fireball.Startup - 1)) / 7f);
                float fade = 1f - t * 0.75f;
                _sonicRings[0].gameObject.SetActive(true);
                _sonicRings[0].localPosition = isUp ? new Vector3(0.55f, 1.55f + t * 0.6f, -0.06f) : new Vector3(0.95f, 1.16f, -0.06f);
                _sonicRings[0].localRotation = Quaternion.Euler(0f, 0f, f * 22f);
                float sz = Mathf.Lerp(0.85f, 2.25f, t);
                _sonicRings[0].localScale = new Vector3(sz, sz, 1f);
                _sonicRingSrs[0].color = new Color(0.84f, 0.22f, 1f, fade * 0.90f);

                for (int i = 0; i < 3; i++)
                {
                    _musicNotes[i].gameObject.SetActive(true);
                    float ang = (isUp ? 1.1f : 0f) + (i - 1) * 0.55f;
                    float dist = Mathf.Lerp(0.5f, 1.9f, t);
                    _musicNotes[i].localPosition = new Vector3(0.55f + Mathf.Cos(ang) * dist, 1.25f + Mathf.Sin(ang) * dist, -0.07f);
                    _musicNotes[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(f * 0.5f + i) * 22f);
                    _musicNotes[i].localScale = new Vector3(0.42f, 0.42f, 1f);
                    _musicNoteSrs[i].color = new Color(hotPink.r, hotPink.g, hotPink.b, fade);
                }
                return;
            }

            // 4. ULTIMATE (SONIC SOLO): Multi-ring giant purple/magenta shockwaves + swirling musical note storm!
            if (state.Action == FighterAction.AttackSuper && f >= profile.Super.Startup - 2)
            {
                float totalActive = Mathf.Max(1f, profile.Super.Active + 10f);
                float overallT = Mathf.Clamp01((f - (profile.Super.Startup - 2)) / totalActive);
                float fade = overallT > 0.78f ? Mathf.Clamp01((1f - overallT) / 0.22f) : 1f;

                // 3 repeating concentric purple/magenta sonic shockwaves pulsing out from his guitar!
                for (int i = 0; i < 3; i++)
                {
                    float pulse = Mathf.Repeat(overallT * 2.4f + i * 0.333f, 1f);
                    float ringFade = Mathf.Sin(pulse * Mathf.PI) * fade;
                    _sonicRings[i].gameObject.SetActive(true);
                    float rx = Mathf.Lerp(0.45f, 2.35f, pulse);
                    float sz = Mathf.Lerp(1.05f, 4.35f, pulse);
                    _sonicRings[i].localPosition = new Vector3(rx, 1.22f, -0.06f);
                    _sonicRings[i].localRotation = Quaternion.Euler(0f, 0f, f * (i % 2 == 0 ? 16f : -20f) + i * 40f);
                    _sonicRings[i].localScale = new Vector3(sz * 0.88f, sz, 1f);
                    Color rc = i == 0 ? magenta : (i == 1 ? purple : hotPink);
                    rc.a = ringFade * 0.92f;
                    _sonicRingSrs[i].color = rc;
                }

                // 6 energetic musical note particles rocketing & swirling outward!
                for (int i = 0; i < _musicNotes.Length; i++)
                {
                    float noteCycle = Mathf.Repeat(overallT * 2.1f + i * 0.165f, 1f);
                    float ang = -0.85f + (i / (float)(_musicNotes.Length - 1)) * 1.70f + Mathf.Sin(f * 0.45f + i) * 0.18f;
                    float dist = Mathf.Lerp(0.50f, 3.65f, noteCycle);
                    float nFade = Mathf.Sin(noteCycle * Mathf.PI) * fade;
                    _musicNotes[i].gameObject.SetActive(true);
                    _musicNotes[i].localPosition = new Vector3(0.40f + Mathf.Cos(ang) * dist, 1.22f + Mathf.Sin(ang) * dist * 0.62f, -0.08f);
                    _musicNotes[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(f * 0.7f + i * 1.2f) * 26f);
                    float ns = Mathf.Lerp(0.42f, 0.64f, Mathf.Sin(noteCycle * Mathf.PI));
                    _musicNotes[i].localScale = new Vector3(ns, ns, 1f);
                    Color nc = (i % 3 == 0) ? magenta : (i % 3 == 1 ? purple : hotPink);
                    nc.a = nFade;
                    _musicNoteSrs[i].color = nc;
                }
            }
        }

        private void UpdateSonicStunHaloVfx(in FighterState state)
        {
            if (_stunHaloRing == null) return;

            // Show dizzy purple/magenta sonic stun halo & orbiting musical notes whenever stunned by Sonic Solo (> 28 frames remaining)
            bool sonicStunned = state.Action == FighterAction.Hitstun && state.StunFrames > 28;
            _stunHaloRing.gameObject.SetActive(sonicStunned);
            for (int i = 0; i < _stunNotes.Length; i++) _stunNotes[i].gameObject.SetActive(sonicStunned);
            if (!sonicStunned) return;

            float spin = Time.time * 7.5f;
            float pulse = 1f + Mathf.Sin(Time.time * 16f) * 0.10f;
            _stunHaloRing.localPosition = new Vector3(0f, 2.08f, -0.07f);
            _stunHaloRing.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(spin) * 10f);
            _stunHaloRing.localScale = new Vector3(1.15f * pulse, 0.36f * pulse, 1f);
            _stunHaloRingSr.color = new Color(0.92f, 0.18f, 1.00f, 0.88f);

            for (int i = 0; i < _stunNotes.Length; i++)
            {
                float ang = spin + i * Mathf.PI;
                _stunNotes[i].localPosition = new Vector3(Mathf.Cos(ang) * 0.56f, 2.12f + Mathf.Sin(ang) * 0.16f, -0.08f);
                _stunNotes[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(spin * 1.4f + i) * 18f);
                _stunNotes[i].localScale = new Vector3(0.36f, 0.36f, 1f);
                _stunNoteSrs[i].color = i == 0
                    ? new Color(1.00f, 0.22f, 0.82f, 0.96f)
                    : new Color(0.76f, 0.42f, 1.00f, 0.96f);
            }
        }

        private void UpdateNerdGuyStationeryVfx(in FighterState state, in FighterProfile profile)
        {
            if (_nerdStationery == null) return;

            for (int i = 0; i < _nerdStationery.Length; i++)
            {
                _nerdStationery[i].gameObject.SetActive(false);
            }

            if (state.CharacterId != FightSimulation.NERD_GUY_ID) return;

            Sprite notebookSp = FighterSpriteLibrary.GetNerdNotebookVfx();
            Sprite setSquareSp = FighterSpriteLibrary.GetNerdSetSquareVfx();
            Sprite compassArmSp = FighterSpriteLibrary.GetNerdCompassArmVfx();
            Sprite compassSp = FighterSpriteLibrary.GetNerdCompassVfx();
            Sprite pencilSp = FighterSpriteLibrary.GetNerdPencilVfx();
            Sprite rulerSp = FighterSpriteLibrary.GetNerdRulerVfx();
            Sprite eraserSp = FighterSpriteLibrary.GetNerdEraserVfx();
            Sprite pageSp = FighterSpriteLibrary.GetNerdPageVfx();

            int f = state.ActionFrame;

            // 1. ATTACK (J): Pakai Buku Jarak Dekat — clean fluttering notebook pages + subtle golden hit pop!
            if ((state.Action == FighterAction.AttackLight || state.Action == FighterAction.AttackLowKick) &&
                f >= profile.Light.Startup && f <= profile.Light.TotalFrames + 2)
            {
                float t = Mathf.Clamp01((f - profile.Light.Startup) / (float)Mathf.Max(1, profile.Light.Active + 6));
                float fade = 1f - t * t;
                float hitY = state.Action == FighterAction.AttackLowKick ? 0.58f : 1.32f;

                if (pageSp != null)
                {
                    float[] angs = { 0.55f, 0.05f, -0.45f };
                    float[] speeds = { 0.85f, 1.05f, 0.78f };
                    for (int i = 0; i < 3; i++)
                    {
                        float dist = Mathf.Lerp(0.10f, speeds[i], Mathf.Sqrt(t));
                        _nerdStationery[i].gameObject.SetActive(true);
                        _nerdStationerySrs[i].sprite = pageSp;
                        _nerdStationery[i].localPosition = new Vector3(
                            0.85f + Mathf.Cos(angs[i]) * dist,
                            hitY + Mathf.Sin(angs[i]) * dist * 0.75f - t * t * 0.22f,
                            -0.07f);
                        _nerdStationery[i].localRotation = Quaternion.Euler(0f, 0f, (i - 1) * 28f + Mathf.Sin(t * 7f + i) * 32f);
                        float sc = 0.42f + (i == 1 ? 0.08f : 0f);
                        _nerdStationery[i].localScale = new Vector3(sc, sc, 1f);
                        _nerdStationerySrs[i].color = new Color(1f, 1f, 1f, fade * 0.92f);
                    }
                }
                return;
            }

            // 2. HEAVY ATTACK (K): Di Jepit Jangka — two articulated metallic compass jaws OPEN WIDE then SNAP SHUT!
            if (state.Action == FighterAction.AttackHeavy && f >= 3 && f <= profile.Heavy.TotalFrames - 2)
            {
                int startup = Mathf.Max(4, profile.Heavy.Startup);
                int activeEnd = startup + profile.Heavy.Active;

                float jawHalfAngle;
                float reachX;
                float alpha = 1f;
                bool clampImpact = false;

                if (f < startup)
                {
                    // Opening jaws wide as compass extends forward
                    float u = Mathf.Clamp01((f - 3) / (float)Mathf.Max(1, startup - 3));
                    jawHalfAngle = Mathf.Lerp(14f, 40f, Mathf.Sin(u * Mathf.PI * 0.5f));
                    reachX = Mathf.Lerp(0.55f, 0.92f, u);
                }
                else if (f <= activeEnd)
                {
                    // SNAP SHUT ("JEPIT!") on enemy!
                    float u = Mathf.Clamp01((f - startup) / (float)Mathf.Max(1, profile.Heavy.Active - 1));
                    float snapEase = 1f - Mathf.Pow(1f - u, 3f);
                    jawHalfAngle = Mathf.Lerp(38f, 4.5f, snapEase);
                    reachX = Mathf.Lerp(0.92f, 1.06f, snapEase);
                    clampImpact = u >= 0.25f && u <= 0.85f;
                }
                else
                {
                    // Hold closed & retract smoothly
                    float u = Mathf.Clamp01((f - activeEnd) / (float)Mathf.Max(1, profile.Heavy.Recovery - 2));
                    jawHalfAngle = Mathf.Lerp(4.5f, 10f, u);
                    reachX = Mathf.Lerp(1.06f, 0.65f, u);
                    alpha = 1f - u;
                }

                if (compassArmSp != null)
                {
                    // Upper compass leg (rotates down to clamp)
                    _nerdStationery[0].gameObject.SetActive(true);
                    _nerdStationerySrs[0].sprite = compassArmSp;
                    _nerdStationery[0].localPosition = new Vector3(reachX, 1.32f, -0.07f);
                    _nerdStationery[0].localRotation = Quaternion.Euler(0f, 0f, jawHalfAngle);
                    _nerdStationery[0].localScale = new Vector3(0.92f, 0.92f, 1f);
                    _nerdStationerySrs[0].color = new Color(1f, 1f, 1f, alpha);

                    // Lower compass leg (rotates up to clamp)
                    _nerdStationery[1].gameObject.SetActive(true);
                    _nerdStationerySrs[1].sprite = compassArmSp;
                    _nerdStationery[1].localPosition = new Vector3(reachX, 1.32f, -0.075f);
                    _nerdStationery[1].localRotation = Quaternion.Euler(0f, 0f, -jawHalfAngle);
                    _nerdStationery[1].localScale = new Vector3(0.92f, -0.92f, 1f);
                    _nerdStationerySrs[1].color = new Color(1f, 1f, 1f, alpha);
                }

                // Crisp cyan pinch shock-ring right at the clamped compass tips!
                if (clampImpact)
                {
                    float cT = Mathf.Clamp01((f - startup) / (float)Mathf.Max(1, profile.Heavy.Active));
                    _nerdStationery[2].gameObject.SetActive(true);
                    _nerdStationerySrs[2].sprite = GetShockwaveRingSprite();
                    _nerdStationery[2].localPosition = new Vector3(reachX + 1.08f, 1.32f, -0.08f);
                    _nerdStationery[2].localRotation = Quaternion.Euler(0f, 0f, f * 24f);
                    float rSz = Mathf.Lerp(0.45f, 1.15f, cT);
                    _nerdStationery[2].localScale = new Vector3(rSz * 0.72f, rSz, 1f);
                    _nerdStationerySrs[2].color = new Color(0.28f, 0.88f, 1f, (1f - cT * 0.7f) * 0.85f);
                }
                return;
            }

            // 3. RANGE ATTACK (L) / UPPERCUT: Clean aero ring + fluttering pages when tossing Penggaris Segitiga
            if ((state.Action == FighterAction.AttackSpecial && f >= profile.Fireball.Startup - 1 && f <= profile.Fireball.Startup + 7) ||
                (state.Action == FighterAction.AttackUppercut && f >= profile.Uppercut.Startup && f <= profile.Uppercut.Startup + profile.Uppercut.Active + 3))
            {
                bool isUp = state.Action == FighterAction.AttackUppercut;
                float t = isUp
                    ? Mathf.Clamp01((f - profile.Uppercut.Startup) / (float)Mathf.Max(1, profile.Uppercut.Active + 3))
                    : Mathf.Clamp01((f - (profile.Fireball.Startup - 1)) / 8f);
                float fade = 1f - t;

                _nerdStationery[0].gameObject.SetActive(true);
                _nerdStationerySrs[0].sprite = GetShockwaveRingSprite();
                _nerdStationery[0].localPosition = isUp ? new Vector3(0.45f, 1.65f + t * 0.45f, -0.06f) : new Vector3(0.88f + t * 0.35f, 1.24f, -0.06f);
                _nerdStationery[0].localRotation = Quaternion.Euler(0f, 0f, -f * 20f);
                float rSz = Mathf.Lerp(0.55f, 1.25f, t);
                _nerdStationery[0].localScale = new Vector3(rSz * 0.55f, rSz, 1f);
                _nerdStationerySrs[0].color = new Color(0.28f, 0.86f, 1f, fade * 0.72f);

                if (pageSp != null)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        _nerdStationery[1 + i].gameObject.SetActive(true);
                        _nerdStationerySrs[1 + i].sprite = pageSp;
                        _nerdStationery[1 + i].localPosition = new Vector3(
                            0.50f + t * (0.65f + i * 0.25f),
                            1.36f + (i == 0 ? 0.22f : -0.18f) * t,
                            -0.06f);
                        _nerdStationery[1 + i].localRotation = Quaternion.Euler(0f, 0f, (i == 0 ? 25f : -30f) + t * 80f);
                        _nerdStationery[1 + i].localScale = new Vector3(0.36f, 0.36f, 1f);
                        _nerdStationerySrs[1 + i].color = new Color(1f, 1f, 1f, fade * 0.85f);
                    }
                }
                return;
            }

            // 4. DEFEND (Blockstun): Clean curved cyan barrier pulse right on the backpack facing the attacker!
            if (state.Action == FighterAction.Blockstun && f < 9)
            {
                float t = Mathf.Clamp01(f / 8f);
                _nerdStationery[0].gameObject.SetActive(true);
                _nerdStationerySrs[0].sprite = GetShockwaveRingSprite();
                _nerdStationery[0].localPosition = new Vector3(0.56f, 1.26f, -0.07f);
                _nerdStationery[0].localRotation = Quaternion.identity;
                float rSz = Mathf.Lerp(0.75f, 1.38f, t);
                _nerdStationery[0].localScale = new Vector3(rSz * 0.42f, rSz * 0.95f, 1f);
                _nerdStationerySrs[0].color = new Color(0.25f, 0.86f, 1f, (1f - t) * 0.82f);
                return;
            }

            // 5. ULTIMATE (K+L): LEMPAR SEMUA PERALATAN DARI TAS — LOOP 4 KALI!
            //    Synchronized with the 4 deterministic barrage waves (NERD_WAVE1..4, 14f per loop)!
            if (state.Action == FighterAction.AttackSuper && f >= FightSimulation.NERD_WAVE1_START)
            {
                const int WAVE_LEN = 14;
                int rel = f - FightSimulation.NERD_WAVE1_START;
                int waveIdx = rel / WAVE_LEN;
                if (waveIdx >= 0 && waveIdx < 4)
                {
                    float wt = Mathf.Clamp01((rel % WAVE_LEN) / (float)(WAVE_LEN - 1));
                    float waveAlpha = Mathf.Clamp01(Mathf.Sin(wt * Mathf.PI) * 2.2f);

                    // All backpack tools hurled together on EVERY loop (4 distinct loops!)
                    Sprite[] allTools =
                    {
                        notebookSp, setSquareSp, compassSp, rulerSp,
                        pencilSp, eraserSp, pageSp, pageSp
                    };
                    float[] baseLanesY = { 1.72f, 1.36f, 1.04f, 1.56f, 1.22f, 0.86f, 1.88f, 0.74f };
                    float[] toolScales = { 0.68f, 0.66f, 0.72f, 0.76f, 0.66f, 0.56f, 0.42f, 0.38f };
                    float[] spinRates  = { -240f, -520f, 340f, -460f, -90f, 420f, 180f, -210f };

                    for (int i = 0; i < _nerdStationery.Length; i++)
                    {
                        Sprite sp = allTools[(i + waveIdx) % allTools.Length] ?? notebookSp ?? pencilSp;
                        if (sp == null) continue;

                        // Slight per-item launch stagger inside each loop so the volley fans cleanly!
                        float stagger = (i % 4) * 0.055f;
                        float u = Mathf.Clamp01((wt - stagger) / Mathf.Max(0.15f, 1f - stagger));
                        if (u <= 0f) continue;

                        float px = Mathf.Lerp(0.18f, 3.85f + (i % 3) * 0.25f, 1f - Mathf.Pow(1f - u, 1.55f));
                        float waveShiftY = ((waveIdx % 2 == 0) ? 1f : -1f) * 0.10f;
                        float py = baseLanesY[i] + waveShiftY + Mathf.Sin(u * Mathf.PI) * (0.28f - (i % 3) * 0.06f);
                        float itemAlpha = Mathf.Clamp01(Mathf.Sin(u * Mathf.PI) * 2.4f) * waveAlpha;

                        _nerdStationery[i].gameObject.SetActive(true);
                        _nerdStationerySrs[i].sprite = sp;
                        _nerdStationery[i].localPosition = new Vector3(px, py, -0.07f - (i % 2) * 0.01f);
                        _nerdStationery[i].localRotation = Quaternion.Euler(0f, 0f, waveIdx * 32f + u * spinRates[i]);
                        float sc = toolScales[i] * (0.86f + Mathf.Sin(u * Mathf.PI) * 0.18f);
                        _nerdStationery[i].localScale = new Vector3(sc, sc, 1f);
                        _nerdStationerySrs[i].color = new Color(1f, 1f, 1f, itemAlpha);
                    }
                }
            }
        }

        private void UpdatePatriotSolarVfx(in FighterState state, in FighterProfile profile)
        {
            if (_patriotMainOrb == null) return;

            _patriotMainOrb.gameObject.SetActive(false);
            if (_patriotOnePunchBurst != null) _patriotOnePunchBurst.gameObject.SetActive(false);
            for (int i = 0; i < _patriotOrbitOrbs.Length; i++) _patriotOrbitOrbs[i].gameObject.SetActive(false);
            for (int i = 0; i < _patriotChargeRings.Length; i++) _patriotChargeRings[i].gameObject.SetActive(false);
            for (int i = 0; i < _patriotBurstRays.Length; i++) _patriotBurstRays[i].gameObject.SetActive(false);

            if (state.CharacterId != FightSimulation.PATRIOT_ID) return;

            int f = Mathf.Max(0, state.ActionFrame);
            float phaseSpin = Time.time * 13f;

            // Helper lambda to draw Patriot's signature yellow solar orb + 5 orbiting golden light motes
            void ShowAttackOrb(Vector3 center, float radius, float normT, float alpha)
            {
                float power = Mathf.Clamp01(Mathf.Min(normT / 0.28f, (1f - normT) / 0.28f));
                if (power <= 0.02f) return;

                float orbScale = radius * (0.75f + 0.45f * power);
                _patriotMainOrb.gameObject.SetActive(true);
                _patriotMainOrb.localPosition = center;
                _patriotMainOrb.localRotation = Quaternion.Euler(0f, 0f, f * 18f);
                _patriotMainOrb.localScale = new Vector3(orbScale, orbScale, 1f);
                _patriotMainOrbSr.color = new Color(1f, 0.98f, 0.80f, alpha * power);

                float spread = 0.34f + radius * 0.38f + Mathf.Max(0f, normT - 0.65f) * 1.15f;
                for (int i = 0; i < _patriotOrbitOrbs.Length; i++)
                {
                    float ang = phaseSpin + i * (Mathf.PI * 2f / _patriotOrbitOrbs.Length);
                    float moteSz = orbScale * (0.28f + (i % 2) * 0.08f);
                    _patriotOrbitOrbs[i].gameObject.SetActive(true);
                    _patriotOrbitOrbs[i].localPosition = center + new Vector3(Mathf.Cos(ang) * spread, Mathf.Sin(ang) * spread * 0.72f, -0.01f);
                    _patriotOrbitOrbs[i].localScale = new Vector3(moteSz, moteSz, 1f);
                    _patriotOrbitOrbSrs[i].color = new Color(1f, 0.96f, 0.55f, alpha * power * 0.95f);
                }
            }

            // 1. PUNCH (Light): Yellow solar orb on coiled -> extended fist + 5 orbiting light motes
            if (state.Action == FighterAction.AttackLight)
            {
                int total = profile.Light.Startup + profile.Light.Active + 3;
                if (f >= 1 && f <= total)
                {
                    float normT = Mathf.Clamp01((f - 1) / (float)Mathf.Max(1, total - 1));
                    bool striking = f >= profile.Light.Startup;
                    Vector3 pos = striking ? new Vector3(1.18f, 1.48f, -0.06f) : new Vector3(-0.24f, 1.38f, -0.06f);
                    ShowAttackOrb(pos, striking ? 0.92f : 0.62f, normT, 0.96f);
                }
                return;
            }

            // 2. KICK (Heavy & Low Sweep): Larger yellow solar orb on foot + 5 orbiting light motes
            if (state.Action == FighterAction.AttackHeavy || state.Action == FighterAction.AttackLowKick)
            {
                int total = profile.Heavy.Startup + profile.Heavy.Active + 5;
                if (f >= 2 && f <= total)
                {
                    float normT = Mathf.Clamp01((f - 2) / (float)Mathf.Max(1, total - 2));
                    bool striking = f >= profile.Heavy.Startup;
                    bool isLow = state.Action == FighterAction.AttackLowKick;
                    Vector3 pos = !striking
                        ? new Vector3(0.28f, isLow ? 0.52f : 0.95f, -0.06f)
                        : (isLow ? new Vector3(1.24f, 0.44f, -0.06f) : new Vector3(1.30f, 1.28f, -0.06f));
                    ShowAttackOrb(pos, striking ? 1.18f : 0.72f, normT, 0.96f);
                }
                return;
            }

            // 3. UPPERCUT & SPECIAL: Rising golden fist orb / Solar fireball charge orb
            if (state.Action == FighterAction.AttackUppercut)
            {
                int total = profile.Uppercut.Startup + profile.Uppercut.Active + 2;
                if (f >= 1 && f <= total)
                {
                    float normT = Mathf.Clamp01((f - 1) / (float)Mathf.Max(1, total - 1));
                    ShowAttackOrb(new Vector3(0.66f, 1.72f, -0.06f), 1.12f, normT, 0.98f);
                }
                return;
            }

            if (state.Action == FighterAction.AttackSpecial)
            {
                int total = profile.Fireball.Startup + 5;
                if (f >= 1 && f <= total)
                {
                    float normT = Mathf.Clamp01((f - 1) / (float)Mathf.Max(1, total - 1));
                    Vector3 pos = f < profile.Fireball.Startup
                        ? new Vector3(-0.22f, 1.35f, -0.06f)
                        : new Vector3(0.95f, 1.38f, -0.06f);
                    ShowAttackOrb(pos, 1.05f, normT, 0.96f);
                }
                return;
            }

            // 4. ULTIMATE (ONE PUNCH): Golden Charge on pulled-back fist -> Explosive Dash & Giant Impact Shockwave!
            if (state.Action == FighterAction.AttackSuper)
            {
                int startup = profile.Super.Startup;
                int dashStart = Mathf.Max(1, startup - 3);
                int activeEnd = startup + profile.Super.Active;

                if (f < dashStart)
                {
                    // CHARGE PHASE: Inward-streaming golden rays + 3 rotating orbital rings + growing fist orb!
                    float chargeT = Mathf.Clamp01(f / (float)Mathf.Max(1, dashStart));
                    Vector3 fistPos = new Vector3(-0.34f, 1.36f, -0.07f);
                    float pulse = 1f + Mathf.Sin(Time.time * 32f) * 0.14f;

                    float orbSz = Mathf.Lerp(0.55f, 1.55f, chargeT) * pulse;
                    _patriotMainOrb.gameObject.SetActive(true);
                    _patriotMainOrb.localPosition = fistPos;
                    _patriotMainOrb.localRotation = Quaternion.Euler(0f, 0f, f * 24f);
                    _patriotMainOrb.localScale = new Vector3(orbSz, orbSz, 1f);
                    _patriotMainOrbSr.color = new Color(1f, 0.98f, 0.72f, 0.98f);

                    // 3 rotating golden orbital rings contracting onto his fist
                    for (int i = 0; i < _patriotChargeRings.Length; i++)
                    {
                        float rPhase = Mathf.Repeat(chargeT * 2.2f + i * 0.333f, 1f);
                        float rSz = Mathf.Lerp(2.45f, 0.52f, rPhase) * (0.85f + chargeT * 0.3f);
                        float rAlpha = Mathf.Sin(rPhase * Mathf.PI) * (0.65f + 0.35f * chargeT);
                        _patriotChargeRings[i].gameObject.SetActive(true);
                        _patriotChargeRings[i].localPosition = fistPos + new Vector3(0f, 0f, 0.01f);
                        _patriotChargeRings[i].localRotation = Quaternion.Euler(0f, 0f, Time.time * (i % 2 == 0 ? 220f : -280f) + i * 55f);
                        _patriotChargeRings[i].localScale = new Vector3(rSz, rSz * (0.58f + i * 0.14f), 1f);
                        _patriotChargeRingSrs[i].color = new Color(1f, 1f, 1f, rAlpha);
                    }

                    // 8 golden inward-streaming energy rays pulling light into Patriot's fist
                    for (int i = 0; i < _patriotBurstRays.Length; i++)
                    {
                        float rayPhase = Mathf.Repeat(chargeT * 3.0f + i * 0.125f, 1f);
                        float ang = (i / (float)_patriotBurstRays.Length) * Mathf.PI * 2f + Time.time * 1.4f;
                        float dist = Mathf.Lerp(2.15f, 0.25f, rayPhase);
                        float rayLen = Mathf.Lerp(0.85f, 0.30f, rayPhase);
                        float rayAlpha = Mathf.Sin(rayPhase * Mathf.PI) * 0.95f;
                        _patriotBurstRays[i].gameObject.SetActive(true);
                        _patriotBurstRays[i].localPosition = fistPos + new Vector3(Mathf.Cos(ang) * dist, Mathf.Sin(ang) * dist, 0.01f);
                        _patriotBurstRays[i].localRotation = Quaternion.Euler(0f, 0f, ang * Mathf.Rad2Deg + 180f);
                        _patriotBurstRays[i].localScale = new Vector3(rayLen * 1.15f, 0.72f + chargeT * 0.28f, 1f);
                        _patriotBurstRaySrs[i].color = new Color(1f, 1f, 1f, rayAlpha);
                    }

                    // 5 orbiting golden motes tightening as charge nears peak
                    float orbitRad = Mathf.Lerp(1.05f, 0.42f, chargeT);
                    for (int i = 0; i < _patriotOrbitOrbs.Length; i++)
                    {
                        float ang = phaseSpin * 1.4f + i * (Mathf.PI * 2f / _patriotOrbitOrbs.Length);
                        float ms = Mathf.Lerp(0.28f, 0.48f, chargeT);
                        _patriotOrbitOrbs[i].gameObject.SetActive(true);
                        _patriotOrbitOrbs[i].localPosition = fistPos + new Vector3(Mathf.Cos(ang) * orbitRad, Mathf.Sin(ang) * orbitRad * 0.75f, -0.01f);
                        _patriotOrbitOrbs[i].localScale = new Vector3(ms, ms, 1f);
                        _patriotOrbitOrbSrs[i].color = new Color(1f, 0.96f, 0.52f, 0.95f);
                    }
                }
                else if (f <= activeEnd + 10)
                {
                    // RELEASE & ONE PUNCH EXPLOSION: Giant golden fist orb + shockwave rings + radial burst & horizontal speed lines!
                    float relT = Mathf.Clamp01((f - dashStart) / (float)Mathf.Max(1, (activeEnd + 10) - dashStart));
                    float fade = relT > 0.65f ? Mathf.Clamp01((1f - relT) / 0.35f) : 1f;
                    Vector3 punchPos = f < startup
                        ? new Vector3(0.55f, 1.38f, -0.07f)
                        : new Vector3(1.42f, 1.44f, -0.07f);

                    float mainSz = Mathf.Lerp(2.45f, 1.15f, relT) * (1f + Mathf.Sin(relT * Mathf.PI) * 0.35f);
                    _patriotMainOrb.gameObject.SetActive(true);
                    _patriotMainOrb.localPosition = punchPos;
                    _patriotMainOrb.localRotation = Quaternion.Euler(0f, 0f, f * 20f);
                    _patriotMainOrb.localScale = new Vector3(mainSz, mainSz, 1f);
                    _patriotMainOrbSr.color = new Color(1f, 0.98f, 0.78f, fade);

                    // Explosive ONE PUNCH starburst flash right on the fist release!
                    if (_patriotOnePunchBurst != null && f >= startup)
                    {
                        float burstT = Mathf.Clamp01((f - startup) / (float)Mathf.Max(1, profile.Super.Active + 6));
                        float burstSz = Mathf.Lerp(1.25f, 3.65f, Mathf.Sqrt(burstT));
                        _patriotOnePunchBurst.gameObject.SetActive(true);
                        _patriotOnePunchBurst.localPosition = punchPos + new Vector3(0.18f, 0f, -0.02f);
                        _patriotOnePunchBurst.localRotation = Quaternion.Euler(0f, 0f, f * 15f);
                        _patriotOnePunchBurst.localScale = new Vector3(burstSz, burstSz, 1f);
                        _patriotOnePunchBurstSr.color = new Color(1f, 1f, 1f, (1f - burstT * 0.72f) * fade);
                    }

                    // 2 expanding golden shockwave rings
                    for (int i = 0; i < 2; i++)
                    {
                        float ringT = Mathf.Clamp01(relT * (i == 0 ? 1.25f : 1.0f));
                        float ringSz = Mathf.Lerp(0.95f, i == 0 ? 4.4f : 3.2f, ringT);
                        _patriotChargeRings[i].gameObject.SetActive(true);
                        _patriotChargeRings[i].localPosition = punchPos + new Vector3(0.15f, 0f, 0.01f);
                        _patriotChargeRings[i].localRotation = Quaternion.Euler(0f, 0f, f * (i == 0 ? 14f : -18f));
                        _patriotChargeRings[i].localScale = new Vector3(ringSz * (i == 0 ? 0.85f : 1.15f), ringSz, 1f);
                        _patriotChargeRingSrs[i].color = new Color(1f, 1f, 1f, (1f - ringT * 0.85f) * fade);
                    }

                    // 8 golden radial burst streaks + horizontal dash speed lines
                    for (int i = 0; i < _patriotBurstRays.Length; i++)
                    {
                        bool horizontalStreak = i < 3;
                        _patriotBurstRays[i].gameObject.SetActive(true);
                        if (horizontalStreak)
                        {
                            float laneY = 1.10f + i * 0.34f;
                            float streakX = Mathf.Lerp(-0.6f, 2.2f, relT) - i * 0.25f;
                            _patriotBurstRays[i].localPosition = new Vector3(streakX, laneY, -0.05f);
                            _patriotBurstRays[i].localRotation = Quaternion.identity;
                            _patriotBurstRays[i].localScale = new Vector3(2.8f * (1.1f - relT * 0.45f), 0.85f, 1f);
                            _patriotBurstRaySrs[i].color = new Color(1f, 1f, 1f, fade * 0.92f);
                        }
                        else
                        {
                            float ang = ((i - 3) / 5f) * Mathf.PI * 2f + 0.35f;
                            float dist = Mathf.Lerp(0.35f, 2.35f, relT);
                            _patriotBurstRays[i].localPosition = punchPos + new Vector3(Mathf.Cos(ang) * dist, Mathf.Sin(ang) * dist, 0.01f);
                            _patriotBurstRays[i].localRotation = Quaternion.Euler(0f, 0f, ang * Mathf.Rad2Deg);
                            _patriotBurstRays[i].localScale = new Vector3(1.55f * (1f - relT * 0.35f), 0.75f, 1f);
                            _patriotBurstRaySrs[i].color = new Color(1f, 1f, 1f, fade * 0.94f);
                        }
                    }

                    // 5 explosive golden spark orbs rocketing outward from the ONE PUNCH impact!
                    for (int i = 0; i < _patriotOrbitOrbs.Length; i++)
                    {
                        float ang = -0.85f + (i / 4f) * 1.70f;
                        float dist = Mathf.Lerp(0.45f, 2.85f, relT) * (0.85f + (i % 2) * 0.22f);
                        float ms = Mathf.Lerp(0.68f, 0.22f, relT);
                        _patriotOrbitOrbs[i].gameObject.SetActive(true);
                        _patriotOrbitOrbs[i].localPosition = punchPos + new Vector3(Mathf.Cos(ang) * dist, Mathf.Sin(ang) * dist * 0.85f, -0.02f);
                        _patriotOrbitOrbs[i].localScale = new Vector3(ms, ms, 1f);
                        _patriotOrbitOrbSrs[i].color = new Color(1f, 0.95f, 0.48f, fade);
                    }
                }
            }
        }

        private void UpdateAisyahTasbihVfx(in FighterState state, in FighterProfile profile)
        {
            if (_aisyahBeads == null) return;

            for (int i = 0; i < _aisyahBeads.Length; i++) _aisyahBeads[i].gameObject.SetActive(false);
            for (int i = 0; i < _aisyahCordSegs.Length; i++) _aisyahCordSegs[i].gameObject.SetActive(false);
            for (int i = 0; i < _aisyahGuardRings.Length; i++) _aisyahGuardRings[i].gameObject.SetActive(false);
            _aisyahPrayGlow.gameObject.SetActive(false);
            _aisyahPrayGroundHalo.gameObject.SetActive(false);
            for (int i = 0; i < _aisyahSparkles.Length; i++) _aisyahSparkles[i].gameObject.SetActive(false);

            if (state.CharacterId != FightSimulation.AISYAH_ID) return;

            int f = Mathf.Max(0, state.ActionFrame);
            float tNow = Time.time;

            // Helper to render Aisyah's glowing beaded Emerald Tasbih Whip along a sweeping whip curve
            void DrawTasbihWhip(float progress, bool upward, bool giant, float reachX, float targetY)
            {
                // progress in [-1..+1]: -1 = windup, 0 = mid-snap peak extension, +1 = follow-through
                float signed = progress * (upward ? -1f : 1f);
                float power = Mathf.Clamp01(1f - Mathf.Abs(progress));
                if (power <= 0.03f) return;

                // Anchor near Aisyah's hand depending on High / Mid / Low pose
                Vector2 start;
                if (signed < -0.35f) start = new Vector2(-0.18f, 2.28f);       // Overhead raised hand
                else if (signed > 0.35f) start = new Vector2(0.56f, 1.06f);    // Low downward hand
                else start = new Vector2(0.76f, 1.62f);                        // Mid forward hand

                float ext = Mathf.Lerp(0.45f, 1.05f, Mathf.Sin(power * Mathf.PI * 0.5f));
                Vector2 tip = new Vector2(start.x + reachX * ext, targetY - signed * (giant ? 0.92f : 0.68f));
                Vector2 ctrl = new Vector2(
                    Mathf.Lerp(start.x, tip.x, 0.52f),
                    Mathf.Lerp(start.y, tip.y, 0.45f) + (upward ? -1f : 1f) * (giant ? 0.65f : 0.42f) * (1f - power * 0.4f));

                int count = giant ? 16 : 12;
                float baseBeadSz = giant ? (0.20f + 0.14f * power) : (0.115f + 0.045f * power);
                float cordThick = giant ? (0.068f * (0.7f + 0.3f * power)) : 0.032f;
                float alpha = Mathf.Clamp01(power * 1.65f);

                Vector2 prevPt = start;
                for (int i = 0; i < count; i++)
                {
                    float u = (i + 1) / (float)count;
                    float omt = 1f - u;
                    Vector2 pt = omt * omt * start + 2f * omt * u * ctrl + u * u * tip;
                    // Subtle whip ripple along trailing beads
                    pt.y += Mathf.Sin(u * Mathf.PI * 2.2f - progress * 5.0f) * (giant ? 0.14f : 0.08f) * u * power;

                    // Energy cord segment connecting prevPt -> pt
                    if (i < _aisyahCordSegs.Length)
                    {
                        Vector2 diff = pt - prevPt;
                        float len = diff.magnitude;
                        if (len > 0.001f)
                        {
                            _aisyahCordSegs[i].gameObject.SetActive(true);
                            _aisyahCordSegs[i].localPosition = new Vector3((prevPt.x + pt.x) * 0.5f, (prevPt.y + pt.y) * 0.5f, -0.05f);
                            _aisyahCordSegs[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg);
                            _aisyahCordSegs[i].localScale = new Vector3(len * 1.08f, cordThick, 1f);
                            _aisyahCordSrs[i].color = new Color(0.80f, 1.00f, 0.69f, alpha * 0.92f);
                        }
                    }

                    // Glowing emerald bead (tip bead is slightly larger & golden tassel tinted!)
                    bool isTip = i == count - 1;
                    float bSz = baseBeadSz * (isTip ? 1.38f : (0.86f + u * 0.24f));
                    _aisyahBeads[i].gameObject.SetActive(true);
                    _aisyahBeads[i].localPosition = new Vector3(pt.x, pt.y, -0.06f);
                    _aisyahBeads[i].localScale = new Vector3(bSz, bSz, 1f);
                    _aisyahBeadSrs[i].color = isTip
                        ? new Color(1.00f, 0.92f, 0.42f, alpha)
                        : new Color(0.78f, 1.00f, 0.88f, alpha);

                    prevPt = pt;
                }

                // Emerald jade sparkle bloom near whip tip at peak snap!
                if (power > 0.35f)
                {
                    int spCount = giant ? 8 : 5;
                    float spAlpha = Mathf.Clamp01((power - 0.35f) / 0.55f);
                    for (int i = 0; i < spCount; i++)
                    {
                        float ang = (i / (float)spCount) * Mathf.PI * 2f + progress * 2.2f;
                        float dist = (giant ? 0.42f : 0.24f) + (1f - power) * (giant ? 0.95f : 0.55f);
                        float sc = (giant ? 0.42f : 0.25f) * (0.75f + (i % 2) * 0.35f);
                        _aisyahSparkles[i].gameObject.SetActive(true);
                        _aisyahSparkles[i].localPosition = new Vector3(tip.x + Mathf.Cos(ang) * dist, tip.y + Mathf.Sin(ang) * dist, -0.07f);
                        _aisyahSparkles[i].localRotation = Quaternion.Euler(0f, 0f, ang * Mathf.Rad2Deg);
                        _aisyahSparkles[i].localScale = new Vector3(sc, sc, 1f);
                        _aisyahSparkleSrs[i].color = new Color(0.54f, 1.00f, 0.68f, spAlpha);
                    }
                }
            }

            // 1. J · TASBIH WHIP (Light): Alternating Downward (ActionAux==0) and Upward (ActionAux==1)
            if (state.Action == FighterAction.AttackLight)
            {
                int total = Mathf.Max(1, profile.Light.TotalFrames);
                if (f >= 2 && f < total - 2)
                {
                    float norm = (f - 2) / (float)Mathf.Max(1, total - 5);
                    float prog = norm * 2f - 1f; // -1..+1
                    bool upward = (state.ActionAux & 1) != 0;
                    DrawTasbihWhip(prog, upward, giant: false, reachX: 2.35f, targetY: 1.48f);
                }
                return;
            }

            // 2. S+K · LOW TASBIH WHIP SWEEP
            if (state.Action == FighterAction.AttackLowKick || state.Action == FighterAction.AttackHeavy)
            {
                int total = Mathf.Max(1, profile.Heavy.TotalFrames);
                if (f >= 3 && f < total - 2)
                {
                    float norm = (f - 3) / (float)Mathf.Max(1, total - 6);
                    DrawTasbihWhip(norm * 2f - 1f, upward: false, giant: false, reachX: 2.45f, targetY: 0.72f);
                }
                return;
            }

            // 3. W+L · RISING ANTI-AIR TASBIH WHIP
            if (state.Action == FighterAction.AttackUppercut)
            {
                int total = Mathf.Max(1, profile.Uppercut.TotalFrames);
                if (f >= 2 && f < total - 4)
                {
                    float norm = (f - 2) / (float)Mathf.Max(1, total - 7);
                    DrawTasbihWhip(norm * 2f - 1f, upward: true, giant: false, reachX: 1.85f, targetY: 2.15f);
                }
                return;
            }

            // 4. K+L · ULTIMATE: TASBIH ZAMRUD (Giant Tasbih Whip lashing 3 times: Down -> Up -> Down Finisher!)
            if (state.Action == FighterAction.AttackSuper)
            {
                if (f < 8)
                {
                    // Emerald charge halo around raised hand during windup
                    float ch = f / 8f;
                    _aisyahPrayGlow.gameObject.SetActive(true);
                    _aisyahPrayGlow.localPosition = new Vector3(-0.18f, 2.28f, -0.05f);
                    float sz = Mathf.Lerp(0.6f, 1.8f, ch);
                    _aisyahPrayGlow.localScale = new Vector3(sz, sz, 1f);
                    _aisyahPrayGlowSr.color = new Color(0.22f, 1.00f, 0.59f, 0.55f);
                }
                else if (f < 24)
                {
                    float prog = ((f - 8) / 15f) * 2f - 1f;
                    DrawTasbihWhip(prog, upward: false, giant: true, reachX: 3.15f, targetY: 1.65f);
                }
                else if (f < 40)
                {
                    float prog = ((f - 24) / 15f) * 2f - 1f;
                    DrawTasbihWhip(prog, upward: true, giant: true, reachX: 3.25f, targetY: 1.38f);
                }
                else if (f < 56)
                {
                    float prog = ((f - 40) / 15f) * 2f - 1f;
                    DrawTasbihWhip(prog, upward: false, giant: true, reachX: 3.45f, targetY: 1.52f);
                }
                return;
            }

            // 5. K (HOLD) · HEALING PRAYER — Soft emerald aura, jade ground ring & rising healing cross sparkles!
            if (state.Action == FighterAction.HealingPrayer)
            {
                float pulse = 1f + Mathf.Sin(tNow * 8f) * 0.08f;
                bool healFlash = f > 0 && (f % FightSimulation.AISYAH_PRAY_TICK_FRAMES) < 8;

                _aisyahPrayGlow.gameObject.SetActive(true);
                _aisyahPrayGlow.localPosition = new Vector3(0.05f, 1.38f, 0.04f);
                _aisyahPrayGlow.localScale = new Vector3(2.15f * pulse, 2.55f * pulse, 1f);
                _aisyahPrayGlowSr.color = healFlash
                    ? new Color(0.55f, 1.00f, 0.72f, 0.42f)
                    : new Color(0.13f, 1.00f, 0.56f, 0.26f);

                _aisyahPrayGroundHalo.gameObject.SetActive(true);
                _aisyahPrayGroundHalo.localPosition = new Vector3(0f, 0.08f, 0.02f);
                _aisyahPrayGroundHalo.localRotation = Quaternion.identity;
                _aisyahPrayGroundHalo.localScale = new Vector3(1.68f * pulse, 0.34f * pulse, 1f);
                _aisyahPrayGroundHaloSr.color = new Color(0.58f, 1.00f, 0.80f, healFlash ? 0.98f : 0.78f);

                // 8 rising luminous emerald-mint healing crosses
                for (int i = 0; i < _aisyahSparkles.Length; i++)
                {
                    float cycle = Mathf.Repeat(tNow * 0.95f + i * 0.125f, 1f);
                    float px = Mathf.Sin(i * 1.9f + tNow * 1.4f) * 0.68f;
                    float py = 0.25f + cycle * 2.35f;
                    float spAlpha = Mathf.Sin(cycle * Mathf.PI) * (healFlash ? 1f : 0.88f);
                    float sc = (0.20f + (i % 3) * 0.06f) * (healFlash ? 1.25f : 1f);

                    _aisyahSparkles[i].gameObject.SetActive(true);
                    _aisyahSparkles[i].localPosition = new Vector3(px, py, -0.06f);
                    _aisyahSparkles[i].localRotation = Quaternion.identity;
                    _aisyahSparkles[i].localScale = new Vector3(sc, sc, 1f);
                    _aisyahSparkleSrs[i].color = new Color(0.73f, 1.00f, 0.78f, spAlpha);
                }
                return;
            }

            // 6. L (HOLD) / BLOCK · DIVINE BOOK GUARD — Dual pulsing vertical emerald barrier aura in front of raised book!
            if (state.Action == FighterAction.DivineGuard || state.Action == FighterAction.Blockstun)
            {
                bool impactFlash = state.Action == FighterAction.Blockstun && f < 8;
                float pulse = 0.05f * Mathf.Sin(tNow * 9f);
                Vector3 shieldCenter = new Vector3(0.62f, 1.32f, -0.05f);

                _aisyahPrayGlow.gameObject.SetActive(true);
                _aisyahPrayGlow.localPosition = shieldCenter + new Vector3(0f, 0f, 0.02f);
                _aisyahPrayGlow.localScale = new Vector3(impactFlash ? 1.45f : 1.05f, impactFlash ? 2.65f : 2.30f, 1f);
                _aisyahPrayGlowSr.color = impactFlash
                    ? new Color(0.86f, 1.00f, 0.85f, 0.56f)
                    : new Color(0.09f, 0.93f, 0.50f, 0.26f);

                for (int i = 0; i < _aisyahGuardRings.Length; i++)
                {
                    float rx = (0.78f + i * 0.20f + pulse) * (impactFlash ? 1.12f : 1f);
                    float ry = (2.15f + i * 0.22f) * (impactFlash ? 1.06f : 1f);
                    _aisyahGuardRings[i].gameObject.SetActive(true);
                    _aisyahGuardRings[i].localPosition = shieldCenter;
                    _aisyahGuardRings[i].localRotation = Quaternion.identity;
                    _aisyahGuardRings[i].localScale = new Vector3(rx, ry, 1f);
                    _aisyahGuardRingSrs[i].color = impactFlash
                        ? new Color(0.88f, 1.00f, 0.86f, 0.98f - i * 0.18f)
                        : new Color(0.58f, 1.00f, 0.80f, 0.86f - i * 0.24f);
                }

                // Bright emerald sparkles bursting off book shield on block impact
                if (impactFlash)
                {
                    float tImp = f / 8f;
                    for (int i = 0; i < 6; i++)
                    {
                        float ang = -1.1f + (i / 5f) * 2.2f;
                        float dist = 0.45f + tImp * 0.95f;
                        _aisyahSparkles[i].gameObject.SetActive(true);
                        _aisyahSparkles[i].localPosition = shieldCenter + new Vector3(Mathf.Cos(ang) * dist, Mathf.Sin(ang) * dist, -0.02f);
                        _aisyahSparkles[i].localRotation = Quaternion.Euler(0f, 0f, ang * Mathf.Rad2Deg);
                        _aisyahSparkles[i].localScale = new Vector3(0.30f, 0.30f, 1f);
                        _aisyahSparkleSrs[i].color = new Color(0.75f, 1.00f, 0.80f, 1f - tImp);
                    }
                }
            }
        }

        private void UpdateMathTeacherVfx(in FighterState state, in FighterProfile profile)
        {
            if (_mathChalk == null) return;

            _mathChalk.gameObject.SetActive(false);
            _mathChalkboard.gameObject.SetActive(false);
            _mathBoardGlow.gameObject.SetActive(false);
            for (int i = 0; i < _mathDust.Length; i++) _mathDust[i].gameObject.SetActive(false);
            for (int i = 0; i < _mathFormulas.Length; i++) _mathFormulas[i].gameObject.SetActive(false);
            for (int i = 0; i < _mathBoardShards.Length; i++) _mathBoardShards[i].gameObject.SetActive(false);

            if (state.CharacterId != FightSimulation.MATH_TEACHER_ID)
            {
                _mathPrevAction = state.Action;
                _mathBoardShatterFrame = -1;
                return;
            }

            if (state.Action != _mathPrevAction || state.ActionFrame <= 1)
            {
                if (state.Action == FighterAction.AttackLight ||
                    state.Action == FighterAction.AttackHeavy ||
                    state.Action == FighterAction.AttackSpecial ||
                    state.Action == FighterAction.AttackSuper)
                {
                    _mathFormulaCycle++;
                }
                if (state.Action != FighterAction.AttackSuper || state.ActionFrame <= 1)
                {
                    _mathBoardShatterFrame = -1;
                }
                _mathPrevAction = state.Action;
            }

            int f = Mathf.Max(0, state.ActionFrame);
            float facingSign = state.Facing >= 0 ? 1f : -1f; // Keep readable text left-to-right even when facing left!
            Sprite chalkSp = FighterSpriteLibrary.GetMathChalkVfx();
            Color cyanTint = new Color(0.45f, 1.00f, 0.95f, 1f);
            Color goldTint = new Color(1.00f, 0.89f, 0.41f, 1f);

            void ShowFormula(int slot, int formulaIdx, float lx, float ly, float scale, Color tint, float alpha)
            {
                Sprite fSp = FighterSpriteLibrary.GetMathFormulaVfx(formulaIdx);
                if (fSp == null || alpha <= 0.02f) return;
                _mathFormulas[slot].gameObject.SetActive(true);
                _mathFormulaSrs[slot].sprite = fSp;
                _mathFormulas[slot].localPosition = new Vector3(lx, ly, -0.09f);
                _mathFormulas[slot].localRotation = Quaternion.Euler(0f, 0f, -9f * facingSign);
                _mathFormulas[slot].localScale = new Vector3(scale * facingSign, scale, 1f);
                tint.a = alpha;
                _mathFormulaSrs[slot].color = tint;
            }

            // 1. LIGHT (J — Chalk Throw) & HEAVY (K — Heavy Chalk): Flying glowing chalk stick + dust trail + math formulas!
            bool isLightChalk = state.Action == FighterAction.AttackLight;
            bool isHeavyChalk = state.Action == FighterAction.AttackHeavy && state.IsGrounded;
            if (isLightChalk || isHeavyChalk)
            {
                AttackData data = isLightChalk ? profile.Light : profile.Heavy;
                int startF = data.Startup;
                int endF = startF + data.Active;
                if (f >= startF && f <= endF + 7)
                {
                    float flightT = Mathf.Clamp01((f - startF) / (float)Mathf.Max(1, data.Active));
                    float startX = isLightChalk ? 1.20f : 1.35f;
                    float endX = isLightChalk ? 3.60f : 4.55f;
                    float chalkX = Mathf.Lerp(startX, endX, flightT);
                    float chalkY = (isLightChalk ? 1.36f : 1.32f) + Mathf.Sin(flightT * Mathf.PI) * (isLightChalk ? 0.06f : 0.12f);

                    bool chalkFlying = f < endF && state.AttackHitConnected == 0;
                    if (chalkFlying && chalkSp != null)
                    {
                        float cScale = isLightChalk ? 0.72f : 0.94f;
                        _mathChalk.gameObject.SetActive(true);
                        _mathChalkSr.sprite = chalkSp;
                        _mathChalk.localPosition = new Vector3(chalkX, chalkY, -0.07f);
                        _mathChalk.localRotation = Quaternion.Euler(0f, 0f, -12f);
                        _mathChalk.localScale = new Vector3(cScale, cScale, 1f);
                        _mathChalkSr.color = isLightChalk ? Color.white : new Color(1f, 0.97f, 0.82f, 1f);
                    }

                    // Trailing chalk dust puffs + tip/impact dust burst
                    float dustFade = f < endF ? 1f : Mathf.Clamp01(1f - (f - endF) / 7f);
                    int dustCount = isLightChalk ? 7 : 10;
                    for (int i = 0; i < dustCount; i++)
                    {
                        _mathDust[i].gameObject.SetActive(true);
                        if (chalkFlying && i < 5)
                        {
                            float trailX = chalkX - 0.18f - i * (isLightChalk ? 0.22f : 0.28f);
                            float jitterY = Mathf.Sin(f * 0.9f + i * 2.1f) * 0.11f;
                            float dSz = Mathf.Lerp(0.24f, 0.10f, i / 5f) * (isLightChalk ? 1f : 1.25f);
                            _mathDust[i].localPosition = new Vector3(Mathf.Max(0.85f, trailX), chalkY + jitterY, -0.06f);
                            _mathDust[i].localScale = new Vector3(dSz, dSz, 1f);
                            _mathDustSrs[i].color = new Color(0.82f, 1f, 0.98f, (0.75f - i * 0.11f) * dustFade);
                        }
                        else
                        {
                            float burstT = f < endF ? Mathf.Repeat(flightT * 2.2f + i * 0.17f, 1f) : Mathf.Clamp01((f - endF + 2) / 9f);
                            float ang = (i / (float)dustCount) * Mathf.PI * 2f + 0.4f;
                            float rad = Mathf.Lerp(0.08f, isLightChalk ? 0.62f : 0.92f, burstT);
                            float dSz = Mathf.Lerp(0.26f, 0.08f, burstT);
                            _mathDust[i].localPosition = new Vector3(chalkX + Mathf.Cos(ang) * rad, chalkY + Mathf.Sin(ang) * rad, -0.06f);
                            _mathDust[i].localScale = new Vector3(dSz, dSz, 1f);
                            Color dc = isLightChalk ? new Color(0.85f, 1f, 0.98f, (1f - burstT) * dustFade * 0.85f)
                                                    : new Color(1f, 0.95f, 0.68f, (1f - burstT) * dustFade * 0.92f);
                            _mathDustSrs[i].color = dc;
                        }
                    }

                    // Formula 0: Spawns near hand on throw & drifts upward
                    float f0T = Mathf.Clamp01((f - startF) / (float)Mathf.Max(1, data.Active + 6));
                    float f0Alpha = Mathf.Clamp01(Mathf.Min(f0T * 5f, (1f - f0T) * 2.5f));
                    Color fTint = isLightChalk ? cyanTint : goldTint;
                    ShowFormula(0, _mathFormulaCycle, 1.05f + f0T * 0.35f, 1.98f + f0T * 0.52f, isLightChalk ? 0.56f : 0.68f, fTint, f0Alpha);

                    // Formula 1: Spawns near chalk tip / target impact!
                    if (flightT >= 0.42f || state.AttackHitConnected != 0)
                    {
                        float f1T = Mathf.Clamp01((f - (startF + data.Active * 0.4f)) / 14f);
                        float f1Alpha = Mathf.Clamp01(Mathf.Min(f1T * 4.5f, (1f - f1T) * 2.2f));
                        ShowFormula(1, _mathFormulaCycle + 2, chalkX, chalkY + 0.42f + f1T * 0.46f, isLightChalk ? 0.62f : 0.78f, fTint, f1Alpha);
                    }
                }
                return;
            }

            // 2. SPECIAL (L — Formula Chalk Shot) & UPPERCUT: Throw chalk dust + rising formula popup
            if ((state.Action == FighterAction.AttackSpecial && f >= profile.Fireball.Startup - 1 && f <= profile.Fireball.Startup + 14) ||
                (state.Action == FighterAction.AttackUppercut && f >= profile.Uppercut.Startup && f <= profile.Uppercut.Startup + profile.Uppercut.Active + 4))
            {
                bool isUp = state.Action == FighterAction.AttackUppercut;
                int sF = isUp ? profile.Uppercut.Startup : profile.Fireball.Startup - 1;
                float t = Mathf.Clamp01((f - sF) / 14f);
                float alpha = Mathf.Clamp01(Mathf.Min(t * 4.5f, (1f - t) * 2.2f));
                ShowFormula(0, _mathFormulaCycle, isUp ? 0.68f : 1.15f + t * 0.45f, (isUp ? 2.10f : 1.85f) + t * 0.55f, 0.62f, cyanTint, alpha);

                for (int i = 0; i < 6; i++)
                {
                    float ang = (i / 6f) * Mathf.PI * 2f + t * 1.2f;
                    float rad = Mathf.Lerp(0.10f, 0.68f, t);
                    _mathDust[i].gameObject.SetActive(true);
                    _mathDust[i].localPosition = new Vector3((isUp ? 0.55f : 1.05f) + Mathf.Cos(ang) * rad, 1.38f + Mathf.Sin(ang) * rad, -0.06f);
                    float ds = Mathf.Lerp(0.24f, 0.07f, t);
                    _mathDust[i].localScale = new Vector3(ds, ds, 1f);
                    _mathDustSrs[i].color = new Color(0.72f, 1f, 0.96f, alpha * 0.8f);
                }
                return;
            }

            // 3. ULTIMATE (K+L — UJIAN AKHIR):
            //    Phase A (0..41): Glowing blue-aura Pythagoras chalkboard appears -> writes a² + b² = c² stroke by stroke!
            //    Phase B (42..47): Board shrinks & pulls back to throwing stance!
            //    Phase C (48..65): Spinning chalkboard flies across the arena (+1.20u -> +5.20u) with parabolic arc & speed trails!
            //    Phase D (On hit OR f >= 66): Chalkboard SHATTERS into 16 gravity-affected wooden & teal debris shards + gold formula!
            if (state.Action == FighterAction.AttackSuper)
            {
                int startup = profile.Super.Startup;
                int activeEnd = startup + profile.Super.Active;

                if (f < startup)
                {
                    float summonT = Mathf.Clamp01(f / 8f);
                    float windupT = f >= startup - 6 ? Mathf.Clamp01((f - (startup - 6)) / 6f) : 0f;

                    int stage = 0;
                    if (f >= 35) stage = 3;
                    else if (f >= 26) stage = 2;
                    else if (f >= 17) stage = 1;

                    Sprite boardSp = FighterSpriteLibrary.GetMathBoardVfx(stage);
                    float bx = Mathf.Lerp(1.68f, 1.02f, windupT);
                    float by = Mathf.Lerp(1.68f, 1.48f, windupT) + Mathf.Sin(f * 0.25f) * 0.03f;
                    float bScale = Mathf.Lerp(0.18f, 1.08f, summonT) * Mathf.Lerp(1f, 0.78f, windupT);

                    float glowPulse = 1f + Mathf.Sin(Time.time * 18f) * 0.08f;
                    _mathBoardGlow.gameObject.SetActive(true);
                    _mathBoardGlow.localPosition = new Vector3(bx, by, -0.05f);
                    _mathBoardGlow.localScale = new Vector3(3.85f * bScale * glowPulse, 2.55f * bScale * glowPulse, 1f);
                    _mathBoardGlowSr.color = new Color(0.02f, 0.86f, 1.00f, 0.42f * summonT);

                    if (boardSp != null)
                    {
                        _mathChalkboard.gameObject.SetActive(true);
                        _mathChalkboardSr.sprite = boardSp;
                        _mathChalkboard.localPosition = new Vector3(bx, by, -0.07f);
                        _mathChalkboard.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, 12f, windupT));
                        _mathChalkboard.localScale = new Vector3(bScale * facingSign, bScale, 1f);
                        _mathChalkboardSr.color = Color.white;
                    }

                    if (f >= 8 && f < startup - 6)
                    {
                        float writeT = Mathf.Clamp01((f - 8) / (float)Mathf.Max(1, (startup - 6) - 8));
                        float tipX = bx - 0.96f + writeT * 1.18f;
                        float tipY = by - 0.08f + Mathf.Sin(f * 1.45f) * 0.14f;

                        if (chalkSp != null)
                        {
                            _mathChalk.gameObject.SetActive(true);
                            _mathChalkSr.sprite = chalkSp;
                            _mathChalk.localPosition = new Vector3(tipX, tipY, -0.09f);
                            _mathChalk.localRotation = Quaternion.Euler(0f, 0f, 38f);
                            _mathChalk.localScale = new Vector3(0.58f, 0.58f, 1f);
                            _mathChalkSr.color = Color.white;
                        }

                        for (int i = 0; i < 6; i++)
                        {
                            float dp = Mathf.Repeat(writeT * 4.5f + i * 0.17f, 1f);
                            _mathDust[i].gameObject.SetActive(true);
                            _mathDust[i].localPosition = new Vector3(tipX - dp * 0.35f + Mathf.Sin(i * 3f) * 0.10f, tipY - dp * 0.28f + Mathf.Cos(i * 2f) * 0.08f, -0.08f);
                            float ds = Mathf.Lerp(0.18f, 0.05f, dp);
                            _mathDust[i].localScale = new Vector3(ds, ds, 1f);
                            _mathDustSrs[i].color = new Color(0.85f, 1f, 0.98f, (1f - dp) * 0.9f);
                        }
                    }
                    return;
                }

                float throwT = Mathf.Clamp01((f - startup) / (float)Mathf.Max(1, profile.Super.Active));
                float curBoardX = Mathf.Lerp(1.20f, 5.20f, throwT);
                float curBoardY = 1.32f + Mathf.Sin(throwT * Mathf.PI) * 0.48f;

                bool shouldShatter = state.AttackHitConnected != 0 || f >= activeEnd;
                if (shouldShatter && _mathBoardShatterFrame < 0)
                {
                    _mathBoardShatterFrame = f;
                    _mathBoardShatterX = curBoardX;
                    _mathBoardShatterY = curBoardY;
                }

                if (_mathBoardShatterFrame < 0)
                {
                    Sprite fullBoard = FighterSpriteLibrary.GetMathBoardVfx(3);
                    if (fullBoard != null)
                    {
                        _mathChalkboard.gameObject.SetActive(true);
                        _mathChalkboardSr.sprite = fullBoard;
                        _mathChalkboard.localPosition = new Vector3(curBoardX, curBoardY, -0.08f);
                        _mathChalkboard.localRotation = Quaternion.Euler(0f, 0f, -throwT * 540f);
                        _mathChalkboard.localScale = new Vector3(0.76f * facingSign, 0.76f, 1f);
                        _mathChalkboardSr.color = Color.white;
                    }

                    _mathBoardGlow.gameObject.SetActive(true);
                    _mathBoardGlow.localPosition = new Vector3(curBoardX, curBoardY, -0.06f);
                    _mathBoardGlow.localScale = new Vector3(2.35f, 2.05f, 1f);
                    _mathBoardGlowSr.color = new Color(0.02f, 0.86f, 1.00f, 0.48f);

                    for (int i = 0; i < _mathDust.Length; i++)
                    {
                        float trailOff = 0.35f + i * 0.24f;
                        float laneY = curBoardY + Mathf.Sin(i * 1.9f) * 0.55f;
                        _mathDust[i].gameObject.SetActive(true);
                        _mathDust[i].localPosition = new Vector3(Mathf.Max(0.8f, curBoardX - trailOff), laneY, -0.07f);
                        _mathDust[i].localScale = new Vector3(0.55f - i * 0.04f, 0.07f, 1f);
                        _mathDustSrs[i].color = (i % 2 == 0)
                            ? new Color(0.45f, 1.00f, 0.96f, 0.85f - i * 0.07f)
                            : new Color(1f, 1f, 1f, 0.78f - i * 0.06f);
                    }
                }
                else
                {
                    float dt = Mathf.Max(0f, (f - _mathBoardShatterFrame) / 60f);
                    float shatterProgress = Mathf.Clamp01((f - _mathBoardShatterFrame) / 22f);
                    float shardFade = 1f - shatterProgress * shatterProgress;

                    Color[] shardPalette =
                    {
                        new Color(0.996f, 0.800f, 0.498f, 1f),
                        new Color(0.141f, 0.612f, 0.565f, 1f),
                        new Color(0.722f, 1.000f, 0.965f, 1f),
                        Color.white
                    };

                    for (int i = 0; i < _mathBoardShards.Length; i++)
                    {
                        float ang = ((i / (float)_mathBoardShards.Length) * Mathf.PI * 2f) + ((i % 3) - 1) * 0.22f;
                        float speed = 2.4f + (i % 5) * 0.95f;
                        float vx = Mathf.Cos(ang) * speed + 1.4f;
                        float vy = Mathf.Sin(ang) * speed + 1.8f;

                        float sx = _mathBoardShatterX + vx * dt;
                        float sy = Mathf.Max(0.08f, _mathBoardShatterY + vy * dt - 6.8f * dt * dt);

                        _mathBoardShards[i].gameObject.SetActive(shardFade > 0.03f);
                        _mathBoardShards[i].localPosition = new Vector3(sx, sy, -0.09f);
                        _mathBoardShards[i].localRotation = Quaternion.Euler(0f, 0f, (i * 47f) + dt * (i % 2 == 0 ? 520f : -610f));
                        float sw = (i % 2 == 0 ? 0.26f : 0.18f) * (1f - shatterProgress * 0.35f);
                        float sh = (i % 3 == 0 ? 0.12f : 0.18f) * (1f - shatterProgress * 0.35f);
                        _mathBoardShards[i].localScale = new Vector3(sw, sh, 1f);
                        Color sc = shardPalette[i % shardPalette.Length];
                        sc.a = shardFade;
                        _mathBoardShardSrs[i].color = sc;
                    }

                    if (shatterProgress < 0.55f)
                    {
                        float flashA = 1f - shatterProgress / 0.55f;
                        _mathBoardGlow.gameObject.SetActive(true);
                        _mathBoardGlow.localPosition = new Vector3(_mathBoardShatterX, _mathBoardShatterY, -0.07f);
                        float gSz = Mathf.Lerp(1.6f, 3.6f, shatterProgress / 0.55f);
                        _mathBoardGlow.localScale = new Vector3(gSz, gSz, 1f);
                        _mathBoardGlowSr.color = new Color(0.45f, 1.00f, 0.95f, flashA * 0.72f);
                    }

                    ShowFormula(0, 0, _mathBoardShatterX, _mathBoardShatterY + 0.65f + shatterProgress * 0.65f, 0.95f, goldTint, shardFade);
                }
            }
        }

        private void UpdateFirstAidVfx(in FighterState state, in FighterProfile profile)
        {
            if (_firstAidAmbulance == null) return;

            _firstAidAmbulance.gameObject.SetActive(false);
            _firstAidSirenRed.gameObject.SetActive(false);
            _firstAidSirenBlue.gameObject.SetActive(false);
            _firstAidHealGlow.gameObject.SetActive(false);
            for (int i = 0; i < _firstAidJabStreaks.Length; i++) _firstAidJabStreaks[i].gameObject.SetActive(false);
            for (int i = 0; i < _firstAidHealCrosses.Length; i++) _firstAidHealCrosses[i].gameObject.SetActive(false);

            if (state.CharacterId != FightSimulation.FIRST_AID_ID) return;

            int f = Mathf.Max(0, state.ActionFrame);
            float tNow = Time.time;

            // 1. J — Tusuk Ganda: dual glowing cyan syringe thrust streaks!
            if (state.Action == FighterAction.AttackLight)
            {
                bool jab1 = f >= FightSimulation.FIRST_AID_JAB1_START && f <= FightSimulation.FIRST_AID_JAB1_END;
                bool jab2 = f >= FightSimulation.FIRST_AID_JAB2_START && f <= FightSimulation.FIRST_AID_JAB2_END;
                if (jab1 || jab2)
                {
                    float norm = jab1
                        ? (f - FightSimulation.FIRST_AID_JAB1_START) / (float)Mathf.Max(1, FightSimulation.FIRST_AID_JAB1_END - FightSimulation.FIRST_AID_JAB1_START)
                        : (f - FightSimulation.FIRST_AID_JAB2_START) / (float)Mathf.Max(1, FightSimulation.FIRST_AID_JAB2_END - FightSimulation.FIRST_AID_JAB2_START);
                    float yOff = jab1 ? 1.34f : 1.18f;
                    float reach = jab1 ? 1.05f : 1.25f;
                    float len = Mathf.Lerp(0.55f, 1.38f, Mathf.Sin(norm * Mathf.PI));
                    float alpha = Mathf.Clamp01(1.1f - norm * 0.65f);

                    _firstAidJabStreaks[0].gameObject.SetActive(true);
                    _firstAidJabStreaks[0].localPosition = new Vector3(reach + norm * 0.25f, yOff, -0.06f);
                    _firstAidJabStreaks[0].localRotation = Quaternion.Euler(0f, 0f, jab1 ? 4f : -5f);
                    _firstAidJabStreaks[0].localScale = new Vector3(len, 0.14f, 1f);
                    _firstAidJabStreakSrs[0].color = new Color(0.22f, 0.96f, 1.00f, alpha);

                    _firstAidJabStreaks[1].gameObject.SetActive(true);
                    _firstAidJabStreaks[1].localPosition = new Vector3(reach + norm * 0.30f, yOff, -0.07f);
                    _firstAidJabStreaks[1].localRotation = Quaternion.Euler(0f, 0f, jab1 ? 4f : -5f);
                    _firstAidJabStreaks[1].localScale = new Vector3(len * 0.78f, 0.06f, 1f);
                    _firstAidJabStreakSrs[1].color = new Color(0.92f, 1.00f, 1.00f, alpha);
                }
                return;
            }

            // 2. K (grounded when hurt) — Self Heal: glowing cyan-aqua & red medical crosses rising around First Aid!
            if (state.Action == FighterAction.SelfHeal)
            {
                float pulse = 1f + Mathf.Sin(tNow * 10f) * 0.09f;
                bool tickFlash = (f >= 23 && f <= 30) || (f >= 48 && f <= 55) || (f >= 70 && f <= 75);

                _firstAidHealGlow.gameObject.SetActive(true);
                _firstAidHealGlow.localPosition = new Vector3(0.05f, 1.28f, 0.04f);
                _firstAidHealGlow.localScale = new Vector3(2.15f * pulse, 2.50f * pulse, 1f);
                _firstAidHealGlowSr.color = tickFlash
                    ? new Color(0.42f, 1.00f, 0.96f, 0.45f)
                    : new Color(0.16f, 0.92f, 0.96f, 0.26f);

                for (int i = 0; i < _firstAidHealCrosses.Length; i++)
                {
                    float cycle = Mathf.Repeat(tNow * 1.15f + i * 0.125f, 1f);
                    float px = Mathf.Sin(i * 2.1f + tNow * 1.6f) * 0.72f;
                    float py = 0.24f + cycle * 2.35f;
                    float spAlpha = Mathf.Sin(cycle * Mathf.PI) * (tickFlash ? 1.0f : 0.88f);
                    float sc = (0.22f + (i % 3) * 0.06f) * (tickFlash ? 1.28f : 1f);

                    _firstAidHealCrosses[i].gameObject.SetActive(true);
                    _firstAidHealCrosses[i].localPosition = new Vector3(px, py, -0.06f);
                    _firstAidHealCrosses[i].localRotation = Quaternion.identity;
                    _firstAidHealCrosses[i].localScale = new Vector3(sc, sc, 1f);
                    _firstAidHealCrossSrs[i].color = (i % 2 == 0)
                        ? new Color(0.32f, 1.00f, 0.95f, spAlpha)
                        : new Color(1.00f, 0.34f, 0.42f, spAlpha);
                }
                return;
            }

            // 3. K+L — AMBULANCE RUSH Ultimate: flashing emergency sirens + speeding Indonesian Ambulance across stage!
            if (state.Action == FighterAction.AttackSuper)
            {
                int startup = profile.Super.Startup;
                int active = profile.Super.Active;
                bool redBeat = ((f / 4) % 2) == 0;

                if (f < startup)
                {
                    // Emergency siren beacon pulsing above First Aid as she calls the ambulance!
                    float charge = f / (float)Mathf.Max(1, startup);
                    float sSz = Mathf.Lerp(0.85f, 1.75f, charge);
                    _firstAidSirenRed.gameObject.SetActive(true);
                    _firstAidSirenRed.localPosition = new Vector3(-0.35f, 2.35f, -0.06f);
                    _firstAidSirenRed.localScale = new Vector3(sSz * (redBeat ? 1.35f : 0.65f), sSz * (redBeat ? 1.35f : 0.65f), 1f);
                    _firstAidSirenRedSr.color = new Color(1.00f, 0.14f, 0.18f, redBeat ? 0.82f : 0.25f);

                    _firstAidSirenBlue.gameObject.SetActive(true);
                    _firstAidSirenBlue.localPosition = new Vector3(0.35f, 2.35f, -0.06f);
                    _firstAidSirenBlue.localScale = new Vector3(sSz * (!redBeat ? 1.35f : 0.65f), sSz * (!redBeat ? 1.35f : 0.65f), 1f);
                    _firstAidSirenBlueSr.color = new Color(0.14f, 0.56f, 1.00f, !redBeat ? 0.82f : 0.25f);
                }
                else if (f < startup + active + 10)
                {
                    // Speeding emergency ambulance matching FightSimulation hitbox (-2.6u + t * 0.35u)
                    int t = f - startup;
                    float ambX = -2.60f + t * 0.35f;
                    float bounceY = 1.08f + Mathf.Abs(Mathf.Sin(t * 0.75f)) * 0.08f;
                    float fadeOut = f >= startup + active ? Mathf.Clamp01(1f - (f - (startup + active)) / 10f) : 1f;

                    Sprite ambSp = FighterSpriteLibrary.GetFirstAidAmbulanceVfx();
                    _firstAidAmbulance.gameObject.SetActive(true);
                    _firstAidAmbulanceSr.sprite = ambSp != null ? ambSp : GetWhiteSprite();
                    _firstAidAmbulance.localPosition = new Vector3(ambX, bounceY, -0.08f);
                    _firstAidAmbulance.localRotation = Quaternion.Euler(0f, 0f, -1.5f);
                    _firstAidAmbulance.localScale = ambSp != null
                        ? new Vector3(1.18f, 1.18f, 1f)
                        : new Vector3(3.10f, 1.70f, 1f);
                    _firstAidAmbulanceSr.color = ambSp != null
                        ? new Color(1f, 1f, 1f, fadeOut)
                        : new Color(0.96f, 0.96f, 0.98f, fadeOut);

                    // Flashing rooftop red & blue siren flares riding atop the rushing ambulance!
                    _firstAidSirenRed.gameObject.SetActive(true);
                    _firstAidSirenRed.localPosition = new Vector3(ambX + 0.15f, bounceY + 1.12f, -0.09f);
                    float rSz = redBeat ? 1.85f : 0.75f;
                    _firstAidSirenRed.localScale = new Vector3(rSz, rSz * 0.85f, 1f);
                    _firstAidSirenRedSr.color = new Color(1.00f, 0.14f, 0.18f, (redBeat ? 0.85f : 0.22f) * fadeOut);

                    _firstAidSirenBlue.gameObject.SetActive(true);
                    _firstAidSirenBlue.localPosition = new Vector3(ambX + 0.55f, bounceY + 1.12f, -0.09f);
                    float bSz = !redBeat ? 1.85f : 0.75f;
                    _firstAidSirenBlue.localScale = new Vector3(bSz, bSz * 0.85f, 1f);
                    _firstAidSirenBlueSr.color = new Color(0.14f, 0.56f, 1.00f, (!redBeat ? 0.85f : 0.22f) * fadeOut);

                    // Rear cyan/white speed streaks trailing behind the ambulance!
                    for (int i = 0; i < _firstAidJabStreaks.Length; i++)
                    {
                        _firstAidJabStreaks[i].gameObject.SetActive(true);
                        _firstAidJabStreaks[i].localPosition = new Vector3(ambX - 2.15f - i * 0.55f, 0.45f + i * 0.65f, -0.07f);
                        _firstAidJabStreaks[i].localRotation = Quaternion.identity;
                        _firstAidJabStreaks[i].localScale = new Vector3(1.85f + i * 0.4f, 0.11f, 1f);
                        _firstAidJabStreakSrs[i].color = i == 0
                            ? new Color(1.00f, 0.28f, 0.32f, 0.72f * fadeOut)
                            : new Color(0.24f, 0.86f, 1.00f, 0.72f * fadeOut);
                    }
                }
            }
        }

        private void UpdatePrincipalCrimsonVfx(in FighterState state, in FighterProfile profile)
        {
            if (_principalBookVfx == null) return;

            _principalBookVfx.gameObject.SetActive(false);
            for (int i = 0; i < _principalRings.Length; i++) _principalRings[i].gameObject.SetActive(false);
            for (int i = 0; i < _principalRays.Length; i++) _principalRays[i].gameObject.SetActive(false);

            if (state.CharacterId != FightSimulation.PRINCIPAL_ID) return;

            int f = Mathf.Max(0, state.ActionFrame);
            float facingSign = state.Facing >= 0 ? 1f : -1f;
            Color crimson = new Color(0.98f, 0.18f, 0.12f, 1f);
            Color fieryOrange = new Color(1.00f, 0.54f, 0.14f, 1f);
            Color goldHot = new Color(1.00f, 0.90f, 0.38f, 1f);

            // 1. HEAVY / DP UPPERCUT: Expanding fiery crimson shockwave ring + upward flame streaks!
            if (state.Action == FighterAction.AttackHeavy || state.Action == FighterAction.AttackUppercut)
            {
                AttackData data = state.Action == FighterAction.AttackUppercut ? profile.Uppercut : profile.Heavy;
                int start = data.Startup;
                int end = start + data.Active + 5;
                if (f >= start && f <= end)
                {
                    float t = Mathf.Clamp01((f - start) / (float)Mathf.Max(1, end - start));
                    float fade = 1f - t * 0.85f;
                    Vector3 apex = new Vector3(0.82f, Mathf.Lerp(1.15f, 2.15f, t), -0.07f);

                    _principalRings[0].gameObject.SetActive(true);
                    _principalRings[0].localPosition = apex;
                    _principalRings[0].localRotation = Quaternion.Euler(0f, 0f, f * 18f);
                    float sz = Mathf.Lerp(0.85f, 2.55f, t);
                    _principalRings[0].localScale = new Vector3(sz * 0.92f, sz * 1.12f, 1f);
                    _principalRingSrs[0].color = new Color(crimson.r, crimson.g, crimson.b, fade * 0.90f);

                    for (int i = 0; i < 5; i++)
                    {
                        float ang = 0.55f + i * 0.34f;
                        float dist = Mathf.Lerp(0.25f, 1.65f, t);
                        _principalRays[i].gameObject.SetActive(true);
                        _principalRays[i].localPosition = apex + new Vector3(Mathf.Cos(ang) * dist * 0.7f, Mathf.Sin(ang) * dist, 0.01f);
                        _principalRays[i].localRotation = Quaternion.Euler(0f, 0f, ang * Mathf.Rad2Deg);
                        _principalRays[i].localScale = new Vector3(Mathf.Lerp(0.90f, 0.35f, t), 0.065f, 1f);
                        Color rc = (i % 2 == 0) ? fieryOrange : goldHot;
                        rc.a = fade * 0.92f;
                        _principalRaySrs[i].color = rc;
                    }
                }
                return;
            }

            // 2. SPECIAL (L — Buku Tata Tertib Throw): Crimson burst flare on launch!
            if (state.Action == FighterAction.AttackSpecial && f >= profile.Fireball.Startup - 2 && f <= profile.Fireball.Startup + 6)
            {
                float t = Mathf.Clamp01((f - (profile.Fireball.Startup - 2)) / 8f);
                float fade = 1f - t;
                _principalRings[0].gameObject.SetActive(true);
                _principalRings[0].localPosition = new Vector3(0.95f, 1.32f, -0.06f);
                _principalRings[0].localRotation = Quaternion.Euler(0f, 0f, f * 24f);
                float sz = Mathf.Lerp(0.65f, 1.95f, t);
                _principalRings[0].localScale = new Vector3(sz, sz, 1f);
                _principalRingSrs[0].color = new Color(fieryOrange.r, fieryOrange.g, fieryOrange.b, fade * 0.88f);
                return;
            }

            // 3. ULTIMATE (K+L — TATA TERTIB):
            //    Phase A (0..Startup-4): Blazing Crimson Rulebook Proclamation — contracting crimson aura rings + floating glowing TATA TERTIB book!
            //    Phase B (Startup-3..ActiveEnd+10): Explosive Crimson Bull-Charge & Giant Fiery Uppercut Shockwaves + Radial Flame Rays!
            if (state.Action == FighterAction.AttackSuper)
            {
                int startup = profile.Super.Startup;
                int dashStart = Mathf.Max(1, startup - 3);
                int activeEnd = startup + profile.Super.Active;
                Sprite bookSp = FighterSpriteLibrary.GetPrincipalRulebookVfx();

                if (f < dashStart)
                {
                    float chT = Mathf.Clamp01(f / (float)Mathf.Max(1, dashStart));
                    Vector3 bookPos = new Vector3(0.32f, 2.28f + Mathf.Sin(f * 0.5f) * 0.05f, -0.08f);

                    if (bookSp != null)
                    {
                        float bScale = Mathf.Lerp(0.45f, 0.92f, chT) * (1f + Mathf.Sin(Time.time * 26f) * 0.06f);
                        _principalBookVfx.gameObject.SetActive(true);
                        _principalBookVfxSr.sprite = bookSp;
                        _principalBookVfx.localPosition = bookPos;
                        _principalBookVfx.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(f * 0.4f) * 8f);
                        _principalBookVfx.localScale = new Vector3(bScale * facingSign, bScale, 1f);
                        _principalBookVfxSr.color = Color.white;
                    }

                    for (int i = 0; i < 3; i++)
                    {
                        float rPhase = Mathf.Repeat(chT * 2.2f + i * 0.333f, 1f);
                        float rSz = Mathf.Lerp(2.85f, 0.65f, rPhase);
                        float rAlpha = Mathf.Sin(rPhase * Mathf.PI) * 0.90f;
                        _principalRings[i].gameObject.SetActive(true);
                        _principalRings[i].localPosition = new Vector3(0.10f, 1.35f, -0.05f);
                        _principalRings[i].localRotation = Quaternion.Euler(0f, 0f, Time.time * (i % 2 == 0 ? 200f : -240f));
                        _principalRings[i].localScale = new Vector3(rSz, rSz * 0.72f, 1f);
                        Color rc = i == 0 ? crimson : (i == 1 ? fieryOrange : goldHot);
                        rc.a = rAlpha;
                        _principalRingSrs[i].color = rc;
                    }

                    for (int i = 0; i < _principalRays.Length; i++)
                    {
                        float rayPhase = Mathf.Repeat(chT * 2.8f + i * 0.125f, 1f);
                        float ang = (i / (float)_principalRays.Length) * Mathf.PI * 2f + Time.time * 1.6f;
                        float dist = Mathf.Lerp(2.2f, 0.35f, rayPhase);
                        _principalRays[i].gameObject.SetActive(true);
                        _principalRays[i].localPosition = new Vector3(0.10f + Mathf.Cos(ang) * dist, 1.45f + Mathf.Sin(ang) * dist, -0.06f);
                        _principalRays[i].localRotation = Quaternion.Euler(0f, 0f, ang * Mathf.Rad2Deg);
                        _principalRays[i].localScale = new Vector3(Mathf.Lerp(0.95f, 0.30f, rayPhase), 0.055f, 1f);
                        Color rc = (i % 2 == 0) ? crimson : goldHot;
                        rc.a = Mathf.Sin(rayPhase * Mathf.PI) * 0.92f;
                        _principalRaySrs[i].color = rc;
                    }
                }
                else if (f <= activeEnd + 10)
                {
                    float relT = Mathf.Clamp01((f - dashStart) / (float)Mathf.Max(1, (activeEnd + 10) - dashStart));
                    float fade = relT > 0.65f ? Mathf.Clamp01((1f - relT) / 0.35f) : 1f;
                    Vector3 impactPos = f < startup
                        ? new Vector3(0.68f, 1.32f, -0.07f)
                        : new Vector3(1.22f, 1.68f, -0.07f);

                    for (int i = 0; i < 3; i++)
                    {
                        float pulse = Mathf.Repeat(relT * 2.0f + i * 0.333f, 1f);
                        float rSz = Mathf.Lerp(1.05f, 4.45f, pulse);
                        _principalRings[i].gameObject.SetActive(true);
                        _principalRings[i].localPosition = impactPos;
                        _principalRings[i].localRotation = Quaternion.Euler(0f, 0f, f * (i % 2 == 0 ? 16f : -22f));
                        _principalRings[i].localScale = new Vector3(rSz * 0.88f, rSz * 1.10f, 1f);
                        Color rc = i == 0 ? crimson : (i == 1 ? fieryOrange : goldHot);
                        rc.a = Mathf.Sin(pulse * Mathf.PI) * fade * 0.92f;
                        _principalRingSrs[i].color = rc;
                    }

                    for (int i = 0; i < _principalRays.Length; i++)
                    {
                        bool horizontalDash = i < 3;
                        _principalRays[i].gameObject.SetActive(true);
                        if (horizontalDash)
                        {
                            float laneY = 1.05f + i * 0.38f;
                            float streakX = Mathf.Lerp(-0.55f, 2.35f, relT) - i * 0.22f;
                            _principalRays[i].localPosition = new Vector3(streakX, laneY, -0.06f);
                            _principalRays[i].localRotation = Quaternion.identity;
                            _principalRays[i].localScale = new Vector3(2.35f * (1.1f - relT * 0.45f), 0.085f, 1f);
                            _principalRaySrs[i].color = new Color(1f, 0.45f, 0.14f, fade * 0.88f);
                        }
                        else
                        {
                            float ang = ((i - 3) / 5f) * Mathf.PI * 2f + 0.30f;
                            float dist = Mathf.Lerp(0.35f, 2.55f, relT);
                            _principalRays[i].localPosition = impactPos + new Vector3(Mathf.Cos(ang) * dist, Mathf.Sin(ang) * dist, -0.06f);
                            _principalRays[i].localRotation = Quaternion.Euler(0f, 0f, ang * Mathf.Rad2Deg);
                            _principalRays[i].localScale = new Vector3(1.25f * (1f - relT * 0.35f), 0.07f, 1f);
                            Color rc = (i % 2 == 0) ? crimson : goldHot;
                            rc.a = fade * 0.94f;
                            _principalRaySrs[i].color = rc;
                        }
                    }
                }
            }
        }

        private void UpdateDanceMachineVfx(in FighterState state, in FighterProfile profile)
        {
            if (_danceRings == null) return;

            for (int i = 0; i < _danceRings.Length; i++) _danceRings[i].gameObject.SetActive(false);
            for (int i = 0; i < _danceStreaks.Length; i++) _danceStreaks[i].gameObject.SetActive(false);
            for (int i = 0; i < _danceNotes.Length; i++) _danceNotes[i].gameObject.SetActive(false);
            if (_danceStarFlash != null) _danceStarFlash.gameObject.SetActive(false);

            if (state.CharacterId != FightSimulation.DANCE_MACHINE_ID) return;

            int f = Mathf.Max(0, state.ActionFrame);
            Color neonOrange = new Color(1.00f, 0.48f, 0.10f, 1f);
            Color neonCyan = new Color(0.14f, 0.94f, 1.00f, 1f);
            Color brazilGreen = new Color(0.08f, 0.92f, 0.36f, 1f);
            Color brazilGold = new Color(1.00f, 0.86f, 0.10f, 1f);

            // 1. DEFEND (Blockstun — Kaki Split Ke Atas): Vertical neon cyan/orange kinetic leg-split guard barrier!
            if (state.Action == FighterAction.Blockstun)
            {
                float pulse = 0.86f + Mathf.Sin(Time.time * 28f) * 0.14f;
                _danceStreaks[0].gameObject.SetActive(true);
                _danceStreaks[0].localPosition = new Vector3(0.42f, 1.28f, -0.06f);
                _danceStreaks[0].localRotation = Quaternion.identity;
                _danceStreaks[0].localScale = new Vector3(0.14f * pulse, 2.35f, 1f);
                _danceStreakSrs[0].color = new Color(neonCyan.r, neonCyan.g, neonCyan.b, 0.72f);

                _danceStreaks[1].gameObject.SetActive(true);
                _danceStreaks[1].localPosition = new Vector3(0.42f, 1.28f, -0.07f);
                _danceStreaks[1].localRotation = Quaternion.identity;
                _danceStreaks[1].localScale = new Vector3(0.06f, 2.15f, 1f);
                _danceStreakSrs[1].color = new Color(1f, 0.96f, 0.85f, 0.90f);

                _danceRings[0].gameObject.SetActive(true);
                _danceRings[0].localPosition = new Vector3(0.40f, 1.32f, -0.05f);
                _danceRings[0].localRotation = Quaternion.Euler(0f, 0f, f * 18f);
                _danceRings[0].localScale = new Vector3(0.75f * pulse, 1.65f * pulse, 1f);
                _danceRingSrs[0].color = new Color(neonOrange.r, neonOrange.g, neonOrange.b, 0.62f);
                return;
            }

            // 2. HEAVY ATTACK (K — Dance Tendang ala Michael Jackson): Golden MJ Star Flash + Spotlight Beat Ring + Floating Notes!
            if (state.Action == FighterAction.AttackHeavy)
            {
                int start = profile.Heavy.Startup;
                int end = start + profile.Heavy.Active + 6;
                if (f >= start - 2 && f <= end)
                {
                    float t = Mathf.Clamp01((f - (start - 2)) / (float)Mathf.Max(1, end - (start - 2)));
                    float fade = 1f - t * 0.85f;
                    Vector3 kickApex = new Vector3(1.12f, 1.52f, -0.07f);

                    _danceStarFlash.gameObject.SetActive(true);
                    _danceStarFlash.localPosition = kickApex;
                    _danceStarFlash.localRotation = Quaternion.Euler(0f, 0f, f * 22f);
                    float sSz = Mathf.Lerp(1.15f, 0.45f, t);
                    _danceStarFlash.localScale = new Vector3(sSz, sSz, 1f);
                    _danceStarFlashSr.color = new Color(brazilGold.r, brazilGold.g, brazilGold.b, fade * 0.95f);

                    _danceRings[0].gameObject.SetActive(true);
                    _danceRings[0].localPosition = kickApex;
                    _danceRings[0].localRotation = Quaternion.Euler(0f, 0f, -f * 20f);
                    float rSz = Mathf.Lerp(0.65f, 2.35f, t);
                    _danceRings[0].localScale = new Vector3(rSz, rSz * 0.85f, 1f);
                    _danceRingSrs[0].color = new Color(neonCyan.r, neonCyan.g, neonCyan.b, fade * 0.88f);

                    for (int i = 0; i < 3; i++)
                    {
                        float ang = 0.45f + i * 0.62f;
                        float dist = Mathf.Lerp(0.35f, 1.45f, t);
                        _danceNotes[i].gameObject.SetActive(true);
                        _danceNotes[i].localPosition = kickApex + new Vector3(Mathf.Cos(ang) * dist, Mathf.Sin(ang) * dist, -0.01f);
                        _danceNotes[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(f * 0.4f + i) * 18f);
                        _danceNotes[i].localScale = new Vector3(0.34f, 0.34f, 1f);
                        Color nc = i % 2 == 0 ? brazilGold : neonOrange;
                        nc.a = fade * 0.92f;
                        _danceNoteSrs[i].color = nc;
                    }
                }
                return;
            }

            // 3. RANGE ATTACK (L — Dance Berlari ke Musuh & Balik Lagi): Speed dash trails forward, impact burst, moonwalk sparkles back!
            if (state.Action == FighterAction.AttackSpecial)
            {
                int startup = profile.Fireball.Startup;
                int activeEnd = startup + profile.Fireball.Active;

                if (f < startup)
                {
                    // Forward dance-sprint speed streaks!
                    for (int i = 0; i < 4; i++)
                    {
                        float laneY = 0.55f + i * 0.36f;
                        float slide = Mathf.Repeat(f * 0.18f + i * 0.25f, 1f);
                        _danceStreaks[i].gameObject.SetActive(true);
                        _danceStreaks[i].localPosition = new Vector3(Mathf.Lerp(-0.25f, -1.65f, slide), laneY, -0.05f);
                        _danceStreaks[i].localRotation = Quaternion.identity;
                        _danceStreaks[i].localScale = new Vector3(Mathf.Lerp(1.25f, 0.45f, slide), 0.06f, 1f);
                        Color sc = i % 2 == 0 ? neonOrange : neonCyan;
                        sc.a = (1f - slide) * 0.85f;
                        _danceStreakSrs[i].color = sc;
                    }
                }
                else if (f < activeEnd + 3)
                {
                    // Explosive dashing slide-kick burst!
                    float t = Mathf.Clamp01((f - startup) / (float)Mathf.Max(1, profile.Fireball.Active + 3));
                    float fade = 1f - t * 0.75f;
                    _danceRings[0].gameObject.SetActive(true);
                    _danceRings[0].localPosition = new Vector3(0.95f, 1.15f, -0.06f);
                    _danceRings[0].localRotation = Quaternion.Euler(0f, 0f, f * 24f);
                    float sz = Mathf.Lerp(0.75f, 2.25f, t);
                    _danceRings[0].localScale = new Vector3(sz, sz, 1f);
                    _danceRingSrs[0].color = new Color(neonOrange.r, neonOrange.g, neonOrange.b, fade * 0.92f);

                    _danceStarFlash.gameObject.SetActive(true);
                    _danceStarFlash.localPosition = new Vector3(1.02f, 1.18f, -0.07f);
                    _danceStarFlash.localRotation = Quaternion.Euler(0f, 0f, -f * 20f);
                    _danceStarFlash.localScale = new Vector3(0.95f * fade, 0.95f * fade, 1f);
                    _danceStarFlashSr.color = new Color(neonCyan.r, neonCyan.g, neonCyan.b, fade * 0.94f);
                }
                else
                {
                    // Stylish moonwalk glide sparkles while dancing back to origin!
                    float retT = Mathf.Clamp01((f - activeEnd) / (float)Mathf.Max(1, profile.Fireball.Recovery));
                    float fade = 1f - retT * 0.85f;
                    for (int i = 0; i < 3; i++)
                    {
                        float phase = Mathf.Repeat(retT * 2.2f + i * 0.33f, 1f);
                        _danceNotes[i].gameObject.SetActive(true);
                        _danceNotes[i].localPosition = new Vector3(0.35f + phase * 1.15f, 0.35f + i * 0.32f + Mathf.Sin(phase * Mathf.PI) * 0.25f, -0.05f);
                        _danceNotes[i].localRotation = Quaternion.Euler(0f, 0f, phase * 35f);
                        _danceNotes[i].localScale = new Vector3(0.30f, 0.30f, 1f);
                        Color nc = i % 2 == 0 ? neonCyan : neonOrange;
                        nc.a = Mathf.Sin(phase * Mathf.PI) * fade * 0.90f;
                        _danceNoteSrs[i].color = nc;
                    }
                }
                return;
            }

            // 4. ULTIMATE (K+L — SAMBA FRENZY / Combo Dance Brazil):
            //    Vibrant Brazilian Carnival Green + Gold + Electric Cyan beat rings, swirling radial streaks & flying music notes synced to all 4 combo beats!
            if (state.Action == FighterAction.AttackSuper)
            {
                int startup = profile.Super.Startup;
                int activeEnd = startup + profile.Super.Active;
                float totalT = Mathf.Clamp01(f / (float)Mathf.Max(1, activeEnd + 8));
                float fade = f > activeEnd ? Mathf.Clamp01(1f - (f - activeEnd) / 10f) : 1f;
                int beat = Mathf.Max(0, f - startup);
                int beatIdx = beat / 9;
                float beatPhase = (beat % 9) / 9f;

                Vector3 center = new Vector3(0.55f, 1.15f, -0.06f);
                Color[] carnivalColors = { brazilGreen, brazilGold, neonCyan };

                for (int i = 0; i < 3; i++)
                {
                    float rPhase = Mathf.Repeat(totalT * 3.0f + i * 0.333f, 1f);
                    float rSz = Mathf.Lerp(0.85f, beatIdx >= 3 ? 4.25f : 3.15f, rPhase);
                    _danceRings[i].gameObject.SetActive(true);
                    _danceRings[i].localPosition = center;
                    _danceRings[i].localRotation = Quaternion.Euler(0f, 0f, f * (i % 2 == 0 ? 22f : -26f));
                    _danceRings[i].localScale = new Vector3(rSz, rSz * 0.78f, 1f);
                    Color rc = carnivalColors[(i + beatIdx) % 3];
                    rc.a = Mathf.Sin(rPhase * Mathf.PI) * fade * 0.92f;
                    _danceRingSrs[i].color = rc;
                }

                for (int i = 0; i < _danceStreaks.Length; i++)
                {
                    float ang = (i / (float)_danceStreaks.Length) * Mathf.PI * 2f + f * 0.24f;
                    float dist = Mathf.Lerp(0.35f, beatIdx >= 3 ? 2.45f : 1.75f, beatPhase);
                    _danceStreaks[i].gameObject.SetActive(true);
                    _danceStreaks[i].localPosition = center + new Vector3(Mathf.Cos(ang) * dist, Mathf.Sin(ang) * dist * 0.85f, -0.01f);
                    _danceStreaks[i].localRotation = Quaternion.Euler(0f, 0f, ang * Mathf.Rad2Deg);
                    _danceStreaks[i].localScale = new Vector3(Mathf.Lerp(1.15f, 0.45f, beatPhase), 0.065f, 1f);
                    Color sc = carnivalColors[i % 3];
                    sc.a = fade * 0.90f;
                    _danceStreakSrs[i].color = sc;
                }

                for (int i = 0; i < _danceNotes.Length; i++)
                {
                    float nPhase = Mathf.Repeat(totalT * 2.4f + i * 0.167f, 1f);
                    float ang = (i / (float)_danceNotes.Length) * Mathf.PI * 2f - f * 0.16f;
                    float rad = 0.75f + nPhase * 1.65f;
                    _danceNotes[i].gameObject.SetActive(true);
                    _danceNotes[i].localPosition = center + new Vector3(Mathf.Cos(ang) * rad, Mathf.Sin(ang) * rad * 0.75f + 0.25f, -0.02f);
                    _danceNotes[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(f * 0.35f + i) * 22f);
                    _danceNotes[i].localScale = new Vector3(0.38f, 0.38f, 1f);
                    Color nc = carnivalColors[i % 3];
                    nc.a = Mathf.Sin(nPhase * Mathf.PI) * fade * 0.95f;
                    _danceNoteSrs[i].color = nc;
                }

                if (f >= startup && beat % 9 < 4)
                {
                    float pop = 1f - (beat % 9) * 0.2f;
                    _danceStarFlash.gameObject.SetActive(true);
                    _danceStarFlash.localPosition = new Vector3(1.05f, beatIdx >= 3 ? 1.55f : 1.15f, -0.08f);
                    _danceStarFlash.localRotation = Quaternion.Euler(0f, 0f, f * 28f);
                    float sf = (beatIdx >= 3 ? 1.65f : 1.10f) * pop;
                    _danceStarFlash.localScale = new Vector3(sf, sf, 1f);
                    _danceStarFlashSr.color = new Color(brazilGold.r, brazilGold.g, brazilGold.b, 0.94f);
                }
            }
        }

        private static void PositionBox(Transform t, in FixBox box)
        {
            t.position = new Vector3(box.CenterX * INV_SCALE, box.CenterY * INV_SCALE, 0f);
            t.localScale = new Vector3(box.HalfW * 2f * INV_SCALE, box.HalfH * 2f * INV_SCALE, 1f);
        }

        private void OnDestroy()
        {
            if (_shadow != null) Destroy(_shadow.gameObject);
            if (_projectile != null) Destroy(_projectile.gameObject);
            if (_hurtboxVis != null) Destroy(_hurtboxVis.gameObject);
            if (_hitboxVis != null) Destroy(_hitboxVis.gameObject);
        }
    }
}
