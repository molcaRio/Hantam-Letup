using System.Collections.Generic;
using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    /// <summary>
    /// View-only destructive school courtyard environment system triggered by Ultimate Attacks (AttackSuper).
    /// Produces persistent court craters/cracks, shattered classroom windows, wall cracks, flying debris
    /// (asphalt chunks, terracotta tiles, glass shards, leaves, fluttering school notebook pages),
    /// shockwave rings, lingering smoke/embers, and directional camera shake without affecting GGPO determinism.
    /// </summary>
    public class StageDestructionController : MonoBehaviour
    {
        private const float INV_SCALE = 1f / FightGameState.FIXED_SCALE;
        public bool EffectsEnabled = true;

        private enum DebrisKind
        {
            AsphaltChunk,
            TerracottaTile,
            GlassShard,
            WoodSplinter,
            Leaf,
            NotebookPage,
            SmokePlume,
            Ember
        }

        private class DebrisPiece
        {
            public Transform Tf;
            public SpriteRenderer Sr;
            public DebrisKind Kind;
            public Vector3 Vel;
            public float AngularVel;
            public float Gravity;
            public float Drag;
            public float FloorY;
            public float Age;
            public float Lifetime;
            public float BaseAlpha;
            public float SwayPhase;
            public bool PersistentRubble;
            public bool Settled;
        }

        private class CoolingCrater
        {
            public SpriteRenderer GlowSr;
            public Color GlowColor;
            public float Age;
        }

        private class ShockwaveFX
        {
            public Transform Tf;
            public SpriteRenderer Sr;
            public Color BaseColor;
            public float Age;
            public float Duration;
            public Vector3 StartScale;
            public Vector3 EndScale;
        }

        public int DestructionLevel { get; private set; }

        private Transform _backdropTransform;
        private SpriteRenderer _backdropSr;
        private Transform _fxRoot;
        private Transform _persistentRoot;
        private SpriteRenderer _hazeOverlaySr;
        private SpriteRenderer _impactFlashSr;

        private readonly List<DebrisPiece> _debris = new List<DebrisPiece>(128);
        private readonly List<CoolingCrater> _coolingCraters = new List<CoolingCrater>(8);
        private readonly List<ShockwaveFX> _shockwaves = new List<ShockwaveFX>(8);
        private readonly List<Vector2> _craterSmokePoints = new List<Vector2>(8);
        private readonly HashSet<int> _shatteredWindowIndices = new HashSet<int>();
        private readonly HashSet<int> _crackedWallIndices = new HashSet<int>();

        private float _shakeIntensity;
        private float _shakeDuration;
        private float _flashAlpha;
        private Color _flashColor = Color.white;
        private float _ambientSmokeTimer;
        private float _ambientEmberTimer;

        // State tracking for deterministic View triggers
        private int _lastObservedFrame = -1;
        private int _lastRoundNumber = -1;
        private bool _lastSuperFlashActive;
        private bool _p1SuperImpacted;
        private bool _p2SuperImpacted;
        private int _rngState = 1337;

        // Cached procedural sprites
        private static Sprite _craterSprite;
        private static Sprite _craterGlowSprite;
        private static Sprite _brokenWindowSprite;
        private static Sprite _wallCrackSprite;
        private static Sprite _shockwaveSprite;
        private static Sprite _smokeSprite;
        private static Sprite _shardSprite;
        private static Sprite _paperSprite;

        // School courtyard window positions (aligned precisely to the dark classroom glass bays in SchoolCourtyard_BG!)
        private static readonly Vector3[] WindowSlots =
        {
            // 1st floor dark classroom windows (y ~ 2.25)
            new Vector3(-3.88f, 2.28f, 3.6f),
            new Vector3( 4.42f, 2.28f, 3.6f),
            new Vector3(-6.20f, 2.28f, 3.6f),
            new Vector3( 6.35f, 2.28f, 3.6f),
            // 2nd floor dark classroom windows (y ~ 5.08)
            new Vector3(-4.00f, 5.08f, 3.6f),
            new Vector3(-1.72f, 5.08f, 3.6f),
            new Vector3( 4.42f, 5.08f, 3.6f),
            new Vector3( 6.32f, 5.08f, 3.6f),
            new Vector3(-6.40f, 5.08f, 3.6f),
            new Vector3( 2.32f, 5.08f, 3.6f),
            // 3rd floor dark classroom windows (y ~ 7.60)
            new Vector3(-4.00f, 7.60f, 3.6f),
            new Vector3(-1.72f, 7.60f, 3.6f),
            new Vector3( 4.42f, 7.60f, 3.6f),
            new Vector3( 6.32f, 7.60f, 3.6f)
        };

        // Balcony facade crack positions (aligned to green concrete balcony parapets & pillars)
        private static readonly Vector3[] WallCrackSlots =
        {
            new Vector3(-4.65f, 3.92f, 3.5f),
            new Vector3(-2.35f, 3.92f, 3.5f),
            new Vector3( 2.55f, 3.92f, 3.5f),
            new Vector3( 4.85f, 3.92f, 3.5f),
            new Vector3(-3.10f, 6.50f, 3.5f),
            new Vector3( 0.00f, 6.50f, 3.5f),
            new Vector3( 3.20f, 6.50f, 3.5f)
        };

        public void Initialize(Transform backdropTransform, SpriteRenderer backdropSr)
        {
            _backdropTransform = backdropTransform;
            _backdropSr = backdropSr;
            EnsureSprites();

            if (_fxRoot == null)
            {
                var rootGo = new GameObject("StageDestructionFX");
                rootGo.transform.SetParent(transform, false);
                _fxRoot = rootGo.transform;

                var persGo = new GameObject("PersistentDamage");
                persGo.transform.SetParent(_fxRoot, false);
                _persistentRoot = persGo.transform;

                // Atmospheric dust haze overlay (intensifies with destruction level)
                var hazeGo = new GameObject("DestructionHaze");
                hazeGo.transform.SetParent(_fxRoot, false);
                hazeGo.transform.position = new Vector3(0f, 3.8f, 1.5f);
                hazeGo.transform.localScale = new Vector3(32f, 18f, 1f);
                _hazeOverlaySr = hazeGo.AddComponent<SpriteRenderer>();
                _hazeOverlaySr.sprite = FighterView.GetWhiteSprite();
                _hazeOverlaySr.color = new Color(0.75f, 0.52f, 0.30f, 0f);
                _hazeOverlaySr.sortingOrder = -2;

                // Brief radial impact flash
                var flashGo = new GameObject("UltimateImpactFlash");
                flashGo.transform.SetParent(_fxRoot, false);
                flashGo.transform.position = new Vector3(0f, 2.5f, -1f);
                flashGo.transform.localScale = new Vector3(36f, 22f, 1f);
                _impactFlashSr = flashGo.AddComponent<SpriteRenderer>();
                _impactFlashSr.sprite = FighterView.GetWhiteSprite();
                _impactFlashSr.color = new Color(1f, 0.95f, 0.8f, 0f);
                _impactFlashSr.sortingOrder = 28;
            }
        }

        public void ResetDestruction()
        {
            DestructionLevel = 0;
            _shakeIntensity = 0f;
            _shakeDuration = 0f;
            _flashAlpha = 0f;
            _lastSuperFlashActive = false;
            _p1SuperImpacted = false;
            _p2SuperImpacted = false;
            _shatteredWindowIndices.Clear();
            _crackedWallIndices.Clear();
            _craterSmokePoints.Clear();
            _coolingCraters.Clear();

            for (int i = 0; i < _debris.Count; i++)
            {
                if (_debris[i].Tf != null) Destroy(_debris[i].Tf.gameObject);
            }
            _debris.Clear();

            for (int i = 0; i < _shockwaves.Count; i++)
            {
                if (_shockwaves[i].Tf != null) Destroy(_shockwaves[i].Tf.gameObject);
            }
            _shockwaves.Clear();

            if (_persistentRoot != null)
            {
                for (int i = _persistentRoot.childCount - 1; i >= 0; i--)
                {
                    Destroy(_persistentRoot.GetChild(i).gameObject);
                }
            }

            if (_backdropSr != null) _backdropSr.color = Color.white;
            if (_hazeOverlaySr != null) _hazeOverlaySr.color = new Color(0.75f, 0.52f, 0.30f, 0f);
            if (_impactFlashSr != null) _impactFlashSr.color = new Color(1f, 0.95f, 0.8f, 0f);
        }

        public void ObserveState(in FightGameState state, float dt)
        {
            // Reset destruction cleanly at start of a fresh match (Round 1 start)
            if (state.RoundNumber == 1 && state.FrameNumber <= 2 && (_lastObservedFrame > 10 || _lastRoundNumber > 1))
            {
                ResetDestruction();
            }
            _lastObservedFrame = state.FrameNumber;
            _lastRoundNumber = state.RoundNumber;

            // 1. Detect Ultimate Activation (SuperFlash start) -> pre-impact tremor + wind gust!
            bool superFlashNow = state.SuperFlashFrames > 0;
            if (EffectsEnabled && superFlashNow && !_lastSuperFlashActive)
            {
                FighterState owner = state.SuperFlashOwner == 1 ? state.P2 : state.P1;
                ref readonly var prof = ref FighterRoster.Get(owner.CharacterId);
                TriggerUltimateActivationWind(owner.PosX * INV_SCALE, owner.PosY * INV_SCALE + 1.2f, prof.EnergyColor);
            }
            _lastSuperFlashActive = superFlashNow;

            // 2. Detect Peak Ultimate Impact for P1
            if (state.P1.Action == FighterAction.AttackSuper)
            {
                ref readonly var prof1 = ref FighterRoster.Get(state.P1.CharacterId);
                if (EffectsEnabled && !_p1SuperImpacted && state.P1.ActionFrame >= prof1.Super.Startup + 2)
                {
                    _p1SuperImpacted = true;
                    float ix = (state.P1.PosX + state.P1.Facing * prof1.Super.ReachX) * INV_SCALE;
                    ix = Mathf.Clamp(ix, -6.5f, 6.5f);
                    TriggerUltimateDestruction(ix, 0.1f, prof1.EnergyColor, state.P1.Facing);
                }
            }
            else
            {
                _p1SuperImpacted = false;
            }

            // 3. Detect Peak Ultimate Impact for P2
            if (state.P2.Action == FighterAction.AttackSuper)
            {
                ref readonly var prof2 = ref FighterRoster.Get(state.P2.CharacterId);
                if (EffectsEnabled && !_p2SuperImpacted && state.P2.ActionFrame >= prof2.Super.Startup + 2)
                {
                    _p2SuperImpacted = true;
                    float ix = (state.P2.PosX + state.P2.Facing * prof2.Super.ReachX) * INV_SCALE;
                    ix = Mathf.Clamp(ix, -6.5f, 6.5f);
                    TriggerUltimateDestruction(ix, 0.1f, prof2.EnergyColor, state.P2.Facing);
                }
            }
            else
            {
                _p2SuperImpacted = false;
            }

            StepFX(dt);
        }

        public Vector2 GetCameraShakeOffset()
        {
            if (_shakeDuration <= 0f || _shakeIntensity <= 0.001f) return Vector2.zero;
            float t = Time.unscaledTime * 68f;
            float sx = (Mathf.Sin(t) + Mathf.Sin(t * 2.13f) * 0.5f) * _shakeIntensity;
            float sy = (Mathf.Cos(t * 1.37f) + Mathf.Cos(t * 2.71f) * 0.45f) * _shakeIntensity * 0.85f;
            return new Vector2(sx, sy);
        }

        private void TriggerUltimateActivationWind(float originX, float originY, Color energyColor)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, 0.18f);
            _shakeDuration = Mathf.Max(_shakeDuration, 0.35f);
            _flashAlpha = Mathf.Max(_flashAlpha, 0.28f);
            _flashColor = Color.Lerp(energyColor, Color.white, 0.5f);

            SpawnShockwave(new Vector3(originX, originY, -0.2f), energyColor,
                new Vector3(0.8f, 0.8f, 1f), new Vector3(8.5f, 8.5f, 1f), 0.35f);

            // Gust of courtyard leaves & loose notebook pages swirling upward
            for (int i = 0; i < 8; i++)
            {
                float px = originX + NextRange(-5.5f, 5.5f);
                SpawnDebris(i % 2 == 0 ? DebrisKind.Leaf : DebrisKind.NotebookPage,
                    new Vector3(px, NextRange(0.2f, 2.0f), -0.1f),
                    new Vector3(NextRange(-2.5f, 2.5f), NextRange(2.8f, 5.4f), 0f));
            }
        }

        /// <summary>
        /// Triggers full destructive environment impact at the given world court coordinates!
        /// </summary>
        public void TriggerUltimateDestruction(float impactX, float impactY, Color energyColor, int facing)
        {
            EnsureSprites();
            DestructionLevel++;

            // 1. Massive camera shake & energy flash
            _shakeIntensity = Mathf.Min(0.55f, 0.36f + DestructionLevel * 0.06f);
            _shakeDuration = 0.72f;
            _flashAlpha = 0.62f;
            _flashColor = Color.Lerp(energyColor, new Color(1f, 0.96f, 0.82f, 1f), 0.45f);

            // 2. Persistent Court Floor Crater & Glowing Spiderweb Asphalt Cracks!
            SpawnPersistentCrater(impactX, energyColor);

            // 3. Expanding Energy Shockwave Ring + Ground Blast Wave
            SpawnShockwave(new Vector3(impactX, impactY + 0.9f, -0.3f), energyColor,
                new Vector3(1.2f, 1.2f, 1f), new Vector3(14.5f, 14.5f, 1f), 0.48f);
            SpawnShockwave(new Vector3(impactX, 0.05f, -0.25f), new Color(1f, 0.92f, 0.72f, 0.9f),
                new Vector3(1.8f, 0.45f, 1f), new Vector3(18.0f, 2.6f, 1f), 0.55f);

            // 4. Shatter nearest classroom windows + burst reflective glass shards!
            ShatterNearbyWindows(impactX, count: 5);

            // 5. Crack school balcony facade walls!
            CrackNearbyWalls(impactX, count: DestructionLevel >= 2 ? 3 : 2);

            // 6. Erupt asphalt chunks, concrete slabs, terracotta roof tiles, wooden splinters, leaves & fluttering notebook pages!
            float dirBias = facing >= 0 ? 1.4f : -1.4f;

            // Court asphalt & concrete chunks (some settle permanently as rubble on the court!)
            for (int i = 0; i < 18; i++)
            {
                bool settle = i < 7;
                var piece = SpawnDebris(DebrisKind.AsphaltChunk,
                    new Vector3(impactX + NextRange(-1.4f, 1.4f), NextRange(0.05f, 0.35f), -0.05f),
                    new Vector3(NextRange(-6.5f, 6.5f) + dirBias, NextRange(4.8f, 11.2f), 0f));
                piece.PersistentRubble = settle;
            }

            // Terracotta roof tiles raining from the orange school eaves (y ~ 3.4..6.5)
            for (int i = 0; i < 10; i++)
            {
                SpawnDebris(DebrisKind.TerracottaTile,
                    new Vector3(impactX + NextRange(-5.5f, 5.5f), NextRange(3.6f, 7.2f), 0.4f),
                    new Vector3(NextRange(-3.2f, 3.2f), NextRange(1.2f, 4.5f), 0f));
            }

            // Wooden desk splinters & fluttering Indonesian school notebook pages!
            for (int i = 0; i < 10; i++)
            {
                SpawnDebris(DebrisKind.NotebookPage,
                    new Vector3(impactX + NextRange(-4.5f, 4.5f), NextRange(0.8f, 4.5f), -0.15f),
                    new Vector3(NextRange(-4.5f, 4.5f) + dirBias * 0.5f, NextRange(3.5f, 8.0f), 0f));
            }
            for (int i = 0; i < 8; i++)
            {
                SpawnDebris(DebrisKind.WoodSplinter,
                    new Vector3(impactX + NextRange(-3.5f, 3.5f), NextRange(0.4f, 2.2f), 0.1f),
                    new Vector3(NextRange(-5.5f, 5.5f), NextRange(3.5f, 7.5f), 0f));
            }

            // Courtyard tree & planter leaves blasted across the screen
            for (int i = 0; i < 12; i++)
            {
                float lx = NextRange(0f, 1f) > 0.4f ? NextRange(5.2f, 8.2f) : NextRange(-8.0f, -4.5f);
                SpawnDebris(DebrisKind.Leaf,
                    new Vector3(lx, NextRange(0.9f, 3.4f), 0.2f),
                    new Vector3((lx > impactX ? 1f : -1f) * NextRange(2.0f, 6.0f), NextRange(2.2f, 6.2f), 0f));
            }

            // Thick court dust billows & glowing embers
            for (int i = 0; i < 14; i++)
            {
                SpawnDebris(DebrisKind.SmokePlume,
                    new Vector3(impactX + NextRange(-2.4f, 2.4f), NextRange(0.15f, 0.9f), -0.1f),
                    new Vector3(NextRange(-3.6f, 3.6f), NextRange(1.2f, 3.4f), 0f));
            }
            for (int i = 0; i < 14; i++)
            {
                var ember = SpawnDebris(DebrisKind.Ember,
                    new Vector3(impactX + NextRange(-2.0f, 2.0f), NextRange(0.1f, 1.5f), -0.2f),
                    new Vector3(NextRange(-4.5f, 4.5f), NextRange(2.5f, 7.5f), 0f));
                ember.Sr.color = Color.Lerp(energyColor, new Color(1f, 0.85f, 0.35f, 1f), 0.4f);
            }

            // 7. Escalate persistent battleground atmosphere (backdrop scorch tint + dust haze)
            UpdatePersistentAtmosphere();
        }

        private void SpawnPersistentCrater(float impactX, Color energyColor)
        {
            if (_persistentRoot == null) return;

            float scaleW = 4.6f + Mathf.Min(DestructionLevel, 3) * 0.65f;
            float scaleH = 1.65f + Mathf.Min(DestructionLevel, 3) * 0.18f;

            // Dark cracked court crater decal
            var craterGo = new GameObject($"CourtCrater_{DestructionLevel}");
            craterGo.transform.SetParent(_persistentRoot, false);
            craterGo.transform.position = new Vector3(impactX, -0.04f, 0.5f);
            craterGo.transform.localScale = new Vector3(scaleW, scaleH, 1f);
            var craterSr = craterGo.AddComponent<SpriteRenderer>();
            craterSr.sprite = _craterSprite;
            craterSr.color = new Color(1f, 1f, 1f, 0.94f);
            craterSr.sortingOrder = -4;

            // Glowing molten/energy fissure veins inside the crater that cool over time
            var glowGo = new GameObject($"CraterGlow_{DestructionLevel}");
            glowGo.transform.SetParent(craterGo.transform, false);
            glowGo.transform.localPosition = new Vector3(0f, 0f, -0.02f);
            glowGo.transform.localScale = Vector3.one;
            var glowSr = glowGo.AddComponent<SpriteRenderer>();
            glowSr.sprite = _craterGlowSprite;
            Color gc = Color.Lerp(energyColor, new Color(1f, 0.72f, 0.25f, 1f), 0.35f);
            glowSr.color = gc;
            glowSr.sortingOrder = -3;

            _coolingCraters.Add(new CoolingCrater { GlowSr = glowSr, GlowColor = gc, Age = 0f });
            _craterSmokePoints.Add(new Vector2(impactX, 0.06f));
        }

        private void ShatterNearbyWindows(float impactX, int count)
        {
            if (_persistentRoot == null) return;

            // Pick nearest intact classroom windows to the impact X
            var candidates = new List<int>();
            for (int i = 0; i < WindowSlots.Length; i++)
            {
                if (!_shatteredWindowIndices.Contains(i)) candidates.Add(i);
            }
            candidates.Sort((a, b) =>
                Mathf.Abs(WindowSlots[a].x - impactX).CompareTo(Mathf.Abs(WindowSlots[b].x - impactX)));

            int toBreak = Mathf.Min(count, candidates.Count);
            for (int k = 0; k < toBreak; k++)
            {
                int idx = candidates[k];
                _shatteredWindowIndices.Add(idx);
                Vector3 pos = WindowSlots[idx];

                // Persistent dark shattered classroom window overlay fitted cleanly inside window frame
                var winGo = new GameObject($"ShatteredWindow_{idx}");
                winGo.transform.SetParent(_persistentRoot, false);
                winGo.transform.position = pos;
                winGo.transform.localScale = new Vector3(1.22f, 0.88f, 1f);
                var sr = winGo.AddComponent<SpriteRenderer>();
                sr.sprite = _brokenWindowSprite;
                sr.color = new Color(1f, 1f, 1f, 0.92f);
                sr.sortingOrder = -8;

                // Explosive burst of sparkling glass shards from each shattered window!
                for (int g = 0; g < 6; g++)
                {
                    SpawnDebris(DebrisKind.GlassShard,
                        new Vector3(pos.x + NextRange(-0.55f, 0.55f), pos.y + NextRange(-0.35f, 0.35f), 0.3f),
                        new Vector3(NextRange(-3.5f, 3.5f), NextRange(1.0f, 4.8f), 0f));
                }
            }
        }

        private void CrackNearbyWalls(float impactX, int count)
        {
            if (_persistentRoot == null) return;

            var candidates = new List<int>();
            for (int i = 0; i < WallCrackSlots.Length; i++)
            {
                if (!_crackedWallIndices.Contains(i)) candidates.Add(i);
            }
            candidates.Sort((a, b) =>
                Mathf.Abs(WallCrackSlots[a].x - impactX).CompareTo(Mathf.Abs(WallCrackSlots[b].x - impactX)));

            int toCrack = Mathf.Min(count, candidates.Count);
            for (int k = 0; k < toCrack; k++)
            {
                int idx = candidates[k];
                _crackedWallIndices.Add(idx);
                Vector3 pos = WallCrackSlots[idx];

                var crackGo = new GameObject($"WallCrack_{idx}");
                crackGo.transform.SetParent(_persistentRoot, false);
                crackGo.transform.position = pos;
                crackGo.transform.localRotation = Quaternion.Euler(0f, 0f, NextRange(-18f, 18f));
                crackGo.transform.localScale = new Vector3(1.85f, 1.45f, 1f);
                var sr = crackGo.AddComponent<SpriteRenderer>();
                sr.sprite = _wallCrackSprite;
                sr.color = new Color(0.16f, 0.14f, 0.11f, 0.86f);
                sr.sortingOrder = -7;
            }
        }

        private void UpdatePersistentAtmosphere()
        {
            float dmgRatio = Mathf.Clamp01(DestructionLevel / 3f);
            if (_backdropSr != null)
            {
                // Subtle warm scorched battle tint as courtyard gets wrecked
                _backdropSr.color = Color.Lerp(Color.white, new Color(0.84f, 0.78f, 0.72f, 1f), dmgRatio);
            }
            if (_hazeOverlaySr != null)
            {
                _hazeOverlaySr.color = new Color(0.76f, 0.56f, 0.34f, dmgRatio * 0.16f);
            }
        }

        private ShockwaveFX SpawnShockwave(Vector3 pos, Color color, Vector3 startScale, Vector3 endScale, float duration)
        {
            var go = new GameObject("UltimateShockwave");
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = pos;
            go.transform.localScale = startScale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _shockwaveSprite;
            sr.color = color;
            sr.sortingOrder = 21;

            var sw = new ShockwaveFX
            {
                Tf = go.transform,
                Sr = sr,
                BaseColor = color,
                Age = 0f,
                Duration = duration,
                StartScale = startScale,
                EndScale = endScale
            };
            _shockwaves.Add(sw);
            return sw;
        }

        private DebrisPiece SpawnDebris(DebrisKind kind, Vector3 pos, Vector3 vel)
        {
            var go = new GameObject("Debris_" + kind);
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();

            var p = new DebrisPiece
            {
                Tf = go.transform,
                Sr = sr,
                Kind = kind,
                Vel = vel,
                FloorY = NextRange(-0.45f, 0.12f),
                SwayPhase = NextRange(0f, 6.28f),
                BaseAlpha = 1f
            };

            switch (kind)
            {
                case DebrisKind.AsphaltChunk:
                {
                    sr.sprite = _shardSprite;
                    bool greenPaint = NextRange(0f, 1f) < 0.35f;
                    sr.color = greenPaint
                        ? new Color(0.32f, 0.46f, 0.34f, 1f)
                        : new Color(NextRange(0.24f, 0.38f), NextRange(0.24f, 0.36f), NextRange(0.25f, 0.36f), 1f);
                    sr.sortingOrder = 16;
                    float s = NextRange(0.18f, 0.42f);
                    go.transform.localScale = new Vector3(s * NextRange(0.8f, 1.4f), s * NextRange(0.6f, 1.1f), 1f);
                    p.Gravity = 22f;
                    p.Drag = 0.25f;
                    p.AngularVel = NextRange(-520f, 520f);
                    p.Lifetime = 3.2f;
                    break;
                }
                case DebrisKind.TerracottaTile:
                {
                    sr.sprite = _shardSprite;
                    sr.color = new Color(NextRange(0.76f, 0.88f), NextRange(0.34f, 0.44f), NextRange(0.16f, 0.24f), 1f);
                    sr.sortingOrder = 15;
                    float s = NextRange(0.22f, 0.38f);
                    go.transform.localScale = new Vector3(s * 1.4f, s * 0.7f, 1f);
                    p.Gravity = 18f;
                    p.Drag = 0.2f;
                    p.AngularVel = NextRange(-420f, 420f);
                    p.Lifetime = 2.6f;
                    break;
                }
                case DebrisKind.GlassShard:
                {
                    sr.sprite = _shardSprite;
                    sr.color = new Color(0.84f, 0.94f, 1.0f, 0.85f);
                    sr.sortingOrder = 17;
                    float s = NextRange(0.12f, 0.28f);
                    go.transform.localScale = new Vector3(s * 1.5f, s * 0.55f, 1f);
                    p.Gravity = 17f;
                    p.Drag = 0.3f;
                    p.AngularVel = NextRange(-780f, 780f);
                    p.Lifetime = 2.1f;
                    p.BaseAlpha = 0.85f;
                    break;
                }
                case DebrisKind.WoodSplinter:
                {
                    sr.sprite = _shardSprite;
                    sr.color = new Color(0.62f, 0.40f, 0.20f, 1f);
                    sr.sortingOrder = 15;
                    go.transform.localScale = new Vector3(NextRange(0.32f, 0.56f), NextRange(0.08f, 0.14f), 1f);
                    p.Gravity = 19f;
                    p.Drag = 0.35f;
                    p.AngularVel = NextRange(-600f, 600f);
                    p.Lifetime = 2.3f;
                    break;
                }
                case DebrisKind.Leaf:
                {
                    sr.sprite = _shardSprite;
                    sr.color = new Color(NextRange(0.25f, 0.42f), NextRange(0.56f, 0.74f), NextRange(0.20f, 0.32f), 0.95f);
                    sr.sortingOrder = 18;
                    float s = NextRange(0.16f, 0.28f);
                    go.transform.localScale = new Vector3(s * 1.3f, s * 0.7f, 1f);
                    p.Gravity = 3.2f;
                    p.Drag = 1.8f;
                    p.AngularVel = NextRange(-260f, 260f);
                    p.Lifetime = 3.4f;
                    p.BaseAlpha = 0.95f;
                    break;
                }
                case DebrisKind.NotebookPage:
                {
                    sr.sprite = _paperSprite;
                    sr.color = new Color(0.98f, 0.97f, 0.93f, 0.96f);
                    sr.sortingOrder = 19;
                    float s = NextRange(0.26f, 0.38f);
                    go.transform.localScale = new Vector3(s, s * 1.25f, 1f);
                    p.Gravity = 2.4f;
                    p.Drag = 2.1f;
                    p.AngularVel = NextRange(-220f, 220f);
                    p.Lifetime = 3.8f;
                    p.BaseAlpha = 0.96f;
                    break;
                }
                case DebrisKind.SmokePlume:
                {
                    sr.sprite = _smokeSprite;
                    float g = NextRange(0.52f, 0.68f);
                    sr.color = new Color(g, g * 0.95f, g * 0.88f, 0.55f);
                    sr.sortingOrder = 12;
                    float s = NextRange(0.9f, 1.8f);
                    go.transform.localScale = new Vector3(s, s * 0.75f, 1f);
                    p.Gravity = -0.7f; // rises gently!
                    p.Drag = 1.6f;
                    p.AngularVel = NextRange(-35f, 35f);
                    p.Lifetime = NextRange(1.4f, 2.5f);
                    p.BaseAlpha = 0.55f;
                    break;
                }
                case DebrisKind.Ember:
                {
                    sr.sprite = FighterView.GetCircleSprite();
                    sr.color = new Color(1f, 0.78f, 0.25f, 0.95f);
                    sr.sortingOrder = 20;
                    float s = NextRange(0.08f, 0.16f);
                    go.transform.localScale = new Vector3(s, s, 1f);
                    p.Gravity = -0.9f;
                    p.Drag = 1.2f;
                    p.AngularVel = 0f;
                    p.Lifetime = NextRange(1.2f, 2.4f);
                    p.BaseAlpha = 0.95f;
                    break;
                }
            }

            _debris.Add(p);
            return p;
        }

        private void StepFX(float dt)
        {
            if (dt <= 0f) return;
            dt = Mathf.Min(dt, 0.05f);

            // Decay camera shake
            if (_shakeDuration > 0f)
            {
                _shakeDuration -= dt;
                _shakeIntensity = Mathf.Lerp(_shakeIntensity, 0f, dt * 4.5f);
            }

            // Decay impact flash
            if (_impactFlashSr != null)
            {
                if (_flashAlpha > 0.001f)
                {
                    _flashAlpha = Mathf.MoveTowards(_flashAlpha, 0f, dt * 2.4f);
                    _impactFlashSr.color = new Color(_flashColor.r, _flashColor.g, _flashColor.b, _flashAlpha);
                }
                else
                {
                    _impactFlashSr.color = new Color(1f, 1f, 1f, 0f);
                }
            }

            // Cool glowing crater fissures smoothly into smoldering embers
            for (int i = _coolingCraters.Count - 1; i >= 0; i--)
            {
                var c = _coolingCraters[i];
                c.Age += dt;
                if (c.GlowSr == null) { _coolingCraters.RemoveAt(i); continue; }
                float pulse = 0.85f + 0.15f * Mathf.Sin(Time.unscaledTime * 5.5f + i);
                float coolAlpha = Mathf.Lerp(0.95f, 0.28f, Mathf.Clamp01(c.Age / 3.2f)) * pulse;
                c.GlowSr.color = new Color(c.GlowColor.r, c.GlowColor.g, c.GlowColor.b, coolAlpha);
            }

            // Step shockwave rings
            for (int i = _shockwaves.Count - 1; i >= 0; i--)
            {
                var sw = _shockwaves[i];
                sw.Age += dt;
                if (sw.Tf == null || sw.Age >= sw.Duration)
                {
                    if (sw.Tf != null) Destroy(sw.Tf.gameObject);
                    _shockwaves.RemoveAt(i);
                    continue;
                }
                float t = sw.Age / sw.Duration;
                float easeOut = 1f - (1f - t) * (1f - t);
                sw.Tf.localScale = Vector3.Lerp(sw.StartScale, sw.EndScale, easeOut);
                sw.Sr.color = new Color(sw.BaseColor.r, sw.BaseColor.g, sw.BaseColor.b, (1f - t) * 0.88f);
            }

            // Step flying/bouncing debris
            for (int i = _debris.Count - 1; i >= 0; i--)
            {
                var d = _debris[i];
                if (d.Tf == null) { _debris.RemoveAt(i); continue; }

                d.Age += dt;

                if (d.Settled)
                {
                    // Persistent rubble stays on the court floor until ResetDestruction!
                    continue;
                }

                if (d.Age >= d.Lifetime)
                {
                    Destroy(d.Tf.gameObject);
                    _debris.RemoveAt(i);
                    continue;
                }

                // Physics step
                d.Vel.y -= d.Gravity * dt;
                float dragFactor = Mathf.Max(0f, 1f - d.Drag * dt);
                d.Vel.x *= dragFactor;
                if (d.Kind == DebrisKind.NotebookPage || d.Kind == DebrisKind.Leaf)
                {
                    // Gentle fluttering horizontal sway as school papers & leaves drift down!
                    float sway = Mathf.Sin(d.Age * 5.2f + d.SwayPhase) * 2.4f;
                    d.Tf.position += new Vector3((d.Vel.x + sway) * dt, d.Vel.y * dt, 0f);
                }
                else
                {
                    d.Tf.position += d.Vel * dt;
                }

                d.Tf.Rotate(0f, 0f, d.AngularVel * dt);

                if (d.Kind == DebrisKind.SmokePlume)
                {
                    d.Tf.localScale += Vector3.one * (dt * 0.9f);
                }

                // Floor bounce for solid debris
                if (d.Gravity > 0f && d.Tf.position.y <= d.FloorY && d.Vel.y < 0f)
                {
                    Vector3 p = d.Tf.position;
                    p.y = d.FloorY;
                    d.Tf.position = p;

                    if (d.PersistentRubble && Mathf.Abs(d.Vel.y) < 2.2f)
                    {
                        d.Settled = true;
                        d.Vel = Vector3.zero;
                        d.AngularVel = 0f;
                        d.Tf.SetParent(_persistentRoot, true);
                        d.Sr.sortingOrder = -3;
                        continue;
                    }

                    d.Vel.y = -d.Vel.y * 0.42f;
                    d.Vel.x *= 0.62f;
                    d.AngularVel *= 0.55f;
                }

                // Smooth fade out near end of lifetime
                if (!d.PersistentRubble)
                {
                    float remain = 1f - (d.Age / d.Lifetime);
                    float a = remain < 0.35f ? (remain / 0.35f) * d.BaseAlpha : d.BaseAlpha;
                    Color c = d.Sr.color;
                    d.Sr.color = new Color(c.r, c.g, c.b, a);
                }
            }

            // Ambient rising smoke & floating embers from craters once courtyard is damaged!
            if (DestructionLevel > 0 && _craterSmokePoints.Count > 0)
            {
                _ambientSmokeTimer += dt;
                float smokeInterval = DestructionLevel >= 2 ? 0.35f : 0.65f;
                if (_ambientSmokeTimer >= smokeInterval)
                {
                    _ambientSmokeTimer = 0f;
                    Vector2 pt = _craterSmokePoints[(_rngState & 0x7FFFFFFF) % _craterSmokePoints.Count];
                    var puff = SpawnDebris(DebrisKind.SmokePlume,
                        new Vector3(pt.x + NextRange(-1.2f, 1.2f), pt.y, 0.2f),
                        new Vector3(NextRange(-0.4f, 0.6f), NextRange(0.55f, 1.15f), 0f));
                    puff.BaseAlpha = 0.28f;
                    puff.Sr.color = new Color(0.58f, 0.55f, 0.50f, 0.28f);
                }

                _ambientEmberTimer += dt;
                float emberInterval = DestructionLevel >= 2 ? 0.22f : 0.45f;
                if (_ambientEmberTimer >= emberInterval)
                {
                    _ambientEmberTimer = 0f;
                    Vector2 pt = _craterSmokePoints[((_rngState + 1) & 0x7FFFFFFF) % _craterSmokePoints.Count];
                    SpawnDebris(DebrisKind.Ember,
                        new Vector3(pt.x + NextRange(-2.0f, 2.0f), NextRange(0.1f, 0.8f), -0.1f),
                        new Vector3(NextRange(-0.8f, 0.8f), NextRange(0.9f, 2.2f), 0f));
                }
            }
        }

        private float NextRange(float min, float max)
        {
            unchecked
            {
                _rngState = _rngState * 1664525 + 1013904223;
                float u = ((_rngState >> 8) & 0xFFFF) / 65535f;
                return min + (max - min) * u;
            }
        }

        private static void EnsureSprites()
        {
            if (_craterSprite != null) return;
            _craterSprite = BuildCraterSprite(false);
            _craterGlowSprite = BuildCraterSprite(true);
            _brokenWindowSprite = BuildBrokenWindowSprite();
            _wallCrackSprite = BuildWallCrackSprite();
            _shockwaveSprite = BuildShockwaveSprite();
            _smokeSprite = BuildSmokeSprite();
            _shardSprite = BuildShardSprite();
            _paperSprite = BuildPaperSprite();
        }

        private static Sprite BuildCraterSprite(bool glowOnly)
        {
            const int w = 256, h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color[w * h];
            float cx = w * 0.5f, cy = h * 0.5f;

            // Precompute 14 radial jagged crack rays
            const int rays = 14;
            float[] rayAngles = new float[rays];
            float[] rayLens = new float[rays];
            for (int r = 0; r < rays; r++)
            {
                rayAngles[r] = (r / (float)rays) * Mathf.PI * 2f + Mathf.Sin(r * 3.7f) * 0.18f;
                rayLens[r] = 0.62f + Mathf.Abs(Mathf.Sin(r * 2.3f)) * 0.36f;
            }

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = (x - cx) / (w * 0.5f);
                    float ny = (y - cy) / (h * 0.5f);
                    float dist = Mathf.Sqrt(nx * nx + ny * ny);
                    float ang = Mathf.Atan2(ny, nx);
                    if (ang < 0f) ang += Mathf.PI * 2f;

                    // Scorched crater pit center
                    float scorch = Mathf.Clamp01(1f - dist / 0.58f);
                    float rim = Mathf.Exp(-Mathf.Pow((dist - 0.44f) * 8.5f, 2f));

                    // Nearest radial jagged crack
                    float crack = 0f;
                    for (int r = 0; r < rays; r++)
                    {
                        float da = Mathf.DeltaAngle(ang * Mathf.Rad2Deg, rayAngles[r] * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                        float zig = Mathf.Sin(dist * 24f + r * 2.1f) * 0.055f;
                        float perp = Mathf.Abs(da + zig) * Mathf.Max(0.15f, dist);
                        float width = Mathf.Lerp(0.038f, 0.008f, dist);
                        if (dist < rayLens[r] && perp < width)
                        {
                            crack = Mathf.Max(crack, 1f - (perp / width));
                        }
                    }

                    // Concentric fracture ring
                    float ringDist = Mathf.Abs(dist - (0.36f + Mathf.Sin(ang * 5f) * 0.05f));
                    if (ringDist < 0.024f) crack = Mathf.Max(crack, (1f - ringDist / 0.024f) * 0.85f);

                    Color col;
                    if (glowOnly)
                    {
                        float gA = Mathf.Clamp01(crack * (1f - dist * 0.65f) * 1.15f + scorch * 0.35f);
                        col = new Color(1f, 1f, 1f, gA);
                    }
                    else
                    {
                        float darkA = Mathf.Clamp01(scorch * 0.78f + crack * 0.96f);
                        float shade = Mathf.Lerp(0.16f, 0.05f, crack) + rim * 0.14f;
                        col = new Color(shade, shade * 0.96f, shade * 0.92f, darkA);
                    }
                    pixels[y * w + x] = col;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildBrokenWindowSprite()
        {
            const int s = 128;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x / (float)(s - 1)) * 2f - 1f;
                    float ny = (y / (float)(s - 1)) * 2f - 1f;
                    float edge = Mathf.Max(Mathf.Abs(nx), Mathf.Abs(ny));
                    float ang = Mathf.Atan2(ny, nx);
                    // Sharp triangular glass teeth pointing inward from a rectangular classroom window frame
                    float tooth = Mathf.Abs(((ang * 2.86f) % 1f + 1f) % 1f - 0.5f) * 2f; // crisp sawtooth
                    float holeR = 0.56f + tooth * 0.24f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);

                    if (edge > 0.94f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                    else if (r < holeR)
                    {
                        // Deep shattered classroom interior darkness
                        tex.SetPixel(x, y, new Color(0.03f, 0.04f, 0.05f, 0.94f));
                    }
                    else if (r < holeR + 0.045f)
                    {
                        // Thin sharp bright broken-glass edge highlight
                        tex.SetPixel(x, y, new Color(0.88f, 0.96f, 1.0f, 0.78f));
                    }
                    else
                    {
                        // Subtle translucent glass pane with crisp spiderweb fracture spokes
                        float spoke = Mathf.Abs(Mathf.Sin(ang * 7f + 0.4f));
                        float crackA = spoke < 0.045f ? 0.52f : 0.08f;
                        tex.SetPixel(x, y, new Color(0.82f, 0.92f, 0.98f, crackA));
                    }
                }
            }
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildWallCrackSprite()
        {
            const int s = 128;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x / (float)(s - 1)) * 2f - 1f;
                    float ny = (y / (float)(s - 1)) * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float ang = Mathf.Atan2(ny, nx);

                    float a = 0f;
                    for (int k = 0; k < 6; k++)
                    {
                        float targetAng = -2.6f + k * 1.05f;
                        float da = Mathf.DeltaAngle(ang * Mathf.Rad2Deg, targetAng * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                        // Angular polygonal concrete fracture zig-zag (triangle wave)
                        float tri = Mathf.Abs(((r * 4.5f + k * 0.37f) % 1f) - 0.5f) * 2f - 0.5f;
                        float dist = Mathf.Abs(da + tri * 0.22f) * Mathf.Max(0.12f, r);
                        float width = Mathf.Lerp(0.026f, 0.008f, r);
                        if (r < 0.86f && dist < width)
                        {
                            a = Mathf.Max(a, (1f - dist / width) * (1f - r * 0.45f));
                        }
                    }
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildShockwaveSprite()
        {
            const int s = 128;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x / (float)(s - 1)) * 2f - 1f;
                    float ny = (y / (float)(s - 1)) * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float ring = Mathf.Exp(-Mathf.Pow((r - 0.78f) * 9.5f, 2f));
                    float inner = Mathf.Exp(-Mathf.Pow((r - 0.62f) * 14f, 2f)) * 0.45f;
                    float a = Mathf.Clamp01(ring + inner) * (r <= 1f ? 1f : 0f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildSmokeSprite()
        {
            const int s = 64;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x / (float)(s - 1)) * 2f - 1f;
                    float ny = (y / (float)(s - 1)) * 2f - 1f;
                    float d1 = Mathf.Sqrt(nx * nx + ny * ny);
                    float d2 = Mathf.Sqrt((nx - 0.28f) * (nx - 0.28f) + (ny + 0.12f) * (ny + 0.12f));
                    float d3 = Mathf.Sqrt((nx + 0.26f) * (nx + 0.26f) + (ny - 0.10f) * (ny - 0.10f));
                    float v = Mathf.Max(1f - d1, Mathf.Max(0.85f - d2, 0.85f - d3));
                    float a = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(v * 1.35f));
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 64f);
        }

        private static Sprite BuildShardSprite()
        {
            const int s = 32;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x / (float)(s - 1)) * 2f - 1f;
                    float ny = (y / (float)(s - 1)) * 2f - 1f;
                    // Faceted angular low-poly chunk
                    bool inside = Mathf.Abs(nx) * 0.85f + Mathf.Abs(ny) * 1.05f < 0.92f &&
                                  nx + ny * 0.4f < 0.82f &&
                                  -nx * 0.5f + ny < 0.78f;
                    float facet = inside ? (nx > 0f ? 1.0f : 0.78f) : 0f;
                    tex.SetPixel(x, y, inside ? new Color(facet, facet, facet, 1f) : Color.clear);
                }
            }
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 32f);
        }

        private static Sprite BuildPaperSprite()
        {
            const int w = 28, h = 36;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (x == 0 || x == w - 1 || y == 0 || y == h - 1)
                    {
                        tex.SetPixel(x, y, new Color(0.80f, 0.78f, 0.72f, 0.9f));
                    }
                    else if (x == 6)
                    {
                        // Classic school notebook red margin line
                        tex.SetPixel(x, y, new Color(0.88f, 0.42f, 0.42f, 1f));
                    }
                    else if (y % 5 == 0 && y > 4 && y < h - 4)
                    {
                        // Light blue horizontal ruled line
                        tex.SetPixel(x, y, new Color(0.68f, 0.80f, 0.95f, 1f));
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(0.98f, 0.97f, 0.93f, 1f));
                    }
                }
            }
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);
        }
    }
}
