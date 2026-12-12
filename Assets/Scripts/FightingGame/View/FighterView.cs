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

        private static Sprite _whiteSprite;
        private static Sprite _circleSprite;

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

            _superAura = CreatePart("SuperAura", _rigRoot, GetCircleSprite(), new Color(1f, 0.9f, 0.3f, 0.25f), 4, out _superAuraSr);

            // Sprite-sheet character renderer (used for characters with custom sprites, e.g., Ryujin)
            _spriteVisual = CreatePart("CharacterSprite", _rigRoot, GetWhiteSprite(), Color.white, 14, out _spriteSr);
            _spriteVisual.gameObject.SetActive(false);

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

            // Dynamic shadow on ground shrinks with jump height
            float shadowScale = Mathf.Clamp(1.35f - y * 0.14f, 0.55f, 1.35f) * wScale;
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
                _spriteVisual.localScale = new Vector3(1.12f, 1.12f, 1f);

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

            // Glowing Energy Projectile
            bool hasProj = state.Projectile.Active != 0;
            _projectile.gameObject.SetActive(hasProj);
            if (hasProj)
            {
                float pw = (state.Projectile.HalfW > 0 ? state.Projectile.HalfW : FightSimulation.PROJECTILE_HALF_W) * 2f * INV_SCALE;
                float ph = (state.Projectile.HalfH > 0 ? state.Projectile.HalfH : FightSimulation.PROJECTILE_HALF_H) * 2f * INV_SCALE;
                float pulse = 1f + Mathf.Sin(Time.time * 28f) * 0.12f;
                _projectile.position = new Vector3(state.Projectile.PosX * INV_SCALE, state.Projectile.PosY * INV_SCALE, 0f);
                _projectile.localScale = new Vector3(pw * 1.15f * pulse, ph * 1.15f * pulse, 1f);
                _projectileSr.color = profile.EnergyColor;
                _projectileCore.localScale = new Vector3(0.55f, 0.55f, 1f);
                _projectileCoreSr.color = Color.white;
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
