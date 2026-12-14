using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    /// <summary>
    /// Shared asset loader & procedural generator for Story Mode:
    /// - Loads all 9 hero portrait cards and generates true GPU-safe grayscale copies for locked heroes
    /// - Loads generated Story Mode comic illustrations (Intro, Boss Confrontation, Principal's Office, Victory Ending)
    /// - Generates a crisp comic-ink padlock icon texture for locked heroes
    /// </summary>
    public static class StoryAssetCache
    {
        private static bool _loaded;
        private static Texture2D[] _fighterCards;
        private static Texture2D[] _grayscaleCards;

        public static Texture2D IntroSchoolGate { get; private set; }
        public static Texture2D BossConfrontation { get; private set; }
        public static Texture2D PrincipalOffice { get; private set; }
        public static Texture2D EndingVictory { get; private set; }
        public static Texture2D LockIcon { get; private set; }

        public static void EnsureLoaded()
        {
            if (_loaded && _fighterCards != null && LockIcon != null) return;
            _loaded = true;

            _fighterCards = new Texture2D[FighterRoster.COUNT];
            _fighterCards[0] = Resources.Load<Texture2D>("UI/CharSelect_Ryujin");
            _fighterCards[1] = Resources.Load<Texture2D>("UI/CharSelect_Kaze");
            _fighterCards[2] = Resources.Load<Texture2D>("UI/CharSelect_Kumiko");
            _fighterCards[3] = Resources.Load<Texture2D>("UI/CharSelect_Aisyah");
            _fighterCards[4] = Resources.Load<Texture2D>("UI/CharSelect_Sigma");
            _fighterCards[5] = Resources.Load<Texture2D>("UI/CharSelect_Gizmo");
            _fighterCards[6] = Resources.Load<Texture2D>("UI/CharSelect_GuitaristBro");
            _fighterCards[7] = Resources.Load<Texture2D>("UI/CharSelect_FirstAid");
            _fighterCards[FighterRoster.DANCE_MACHINE_ID] = Resources.Load<Texture2D>("UI/CharSelect_DanceMachine");

            _grayscaleCards = new Texture2D[FighterRoster.COUNT];
            for (int i = 0; i < FighterRoster.COUNT; i++)
            {
                if (_fighterCards[i] != null)
                {
                    _grayscaleCards[i] = CreateGrayscaleTexture(_fighterCards[i]);
                }
            }

            IntroSchoolGate = Resources.Load<Texture2D>("Story/Story_Intro_SchoolGate");
            BossConfrontation = Resources.Load<Texture2D>("Story/Story_Boss_Confrontation");
            PrincipalOffice = Resources.Load<Texture2D>("Story/Story_Stage_PrincipalOffice");
            EndingVictory = Resources.Load<Texture2D>("Story/Story_Ending_Victory");
            LockIcon = BuildLockIconTexture(64);
        }

        public static Texture2D GetFighterCard(int charId)
        {
            EnsureLoaded();
            if (charId < 0 || charId >= _fighterCards.Length) return null;
            return _fighterCards[charId];
        }

        public static Texture2D GetGrayscaleFighterCard(int charId)
        {
            EnsureLoaded();
            if (charId < 0 || charId >= _grayscaleCards.Length) return null;
            return _grayscaleCards[charId];
        }

        public static Texture2D GetBackdrop(DialogueBackdropKind kind, int arenaIndex)
        {
            EnsureLoaded();
            switch (kind)
            {
                case DialogueBackdropKind.IntroSchoolGate:
                    return IntroSchoolGate ?? Resources.Load<Texture2D>("Stage/Stage_RooftopSenja_BG");
                case DialogueBackdropKind.BossConfrontation:
                    return BossConfrontation ?? PrincipalOffice ?? Resources.Load<Texture2D>("Stage/Stage_RooftopSenja_BG");
                case DialogueBackdropKind.PrincipalOffice:
                    return PrincipalOffice ?? Resources.Load<Texture2D>("Stage/SchoolCourtyard_BG");
                case DialogueBackdropKind.EndingVictory:
                    return EndingVictory ?? Resources.Load<Texture2D>("Stage/SchoolCourtyard_BG");
                default:
                    if (arenaIndex < 0) return PrincipalOffice ?? Resources.Load<Texture2D>("Stage/SchoolCourtyard_BG");
                    int clamped = Mathf.Clamp(arenaIndex, 0, CharacterSelectUI.ArenaResourcePaths.Length - 1);
                    return Resources.Load<Texture2D>(CharacterSelectUI.ArenaResourcePaths[clamped]);
            }
        }

        /// <summary>
        /// Safely converts any Unity Texture2D (even non-CPU-readable compressed assets)
        /// into a crisp desaturated grayscale Texture2D using a temporary RenderTexture.
        /// </summary>
        private static Texture2D CreateGrayscaleTexture(Texture2D source)
        {
            if (source == null) return null;
            int w = Mathf.Min(source.width, 256);
            int h = Mathf.Min(source.height, 256);

            RenderTexture prev = RenderTexture.active;
            RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            try
            {
                Graphics.Blit(source, rt);
                RenderTexture.active = rt;
                var gray = new Texture2D(w, h, TextureFormat.RGBA32, false);
                gray.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                Color32[] pixels = gray.GetPixels32();
                for (int i = 0; i < pixels.Length; i++)
                {
                    Color32 p = pixels[i];
                    // Standard luminance with slightly muted dark-steel contrast for locked feel
                    int lum = Mathf.RoundToInt((p.r * 0.299f + p.g * 0.587f + p.b * 0.114f) * 0.72f);
                    byte b = (byte)Mathf.Clamp(lum, 0, 255);
                    pixels[i] = new Color32(b, b, b, p.a);
                }
                gray.SetPixels32(pixels);
                gray.wrapMode = TextureWrapMode.Clamp;
                gray.Apply();
                return gray;
            }
            finally
            {
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
            }
        }

        private static Texture2D BuildLockIconTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var clear = new Color(0f, 0f, 0f, 0f);
            Color ink = new Color(0.05f, 0.05f, 0.08f, 1f);
            Color steel = new Color(0.84f, 0.87f, 0.92f, 1f);
            Color bodyLight = new Color(0.96f, 0.76f, 0.20f, 1f);
            Color bodyDark = new Color(0.76f, 0.48f, 0.08f, 1f);

            float cx = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color col = clear;

                    // Upper U-shackle (y from 54%..88%)
                    float dx = x - cx;
                    float dy = y - size * 0.58f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    bool inShackleArc = y >= size * 0.56f && dist <= size * 0.24f && dist >= size * 0.12f;
                    bool inShackleLegs = y >= size * 0.44f && y < size * 0.58f &&
                                         ((Mathf.Abs(dx) <= size * 0.24f) && (Mathf.Abs(dx) >= size * 0.12f));
                    bool inShackleBorder = (y >= size * 0.56f && dist <= size * 0.275f && dist >= size * 0.085f) ||
                                           (y >= size * 0.44f && y < size * 0.58f && Mathf.Abs(dx) <= size * 0.275f && Mathf.Abs(dx) >= size * 0.085f);

                    if (inShackleBorder) col = ink;
                    if (inShackleArc || inShackleLegs) col = steel;

                    // Padlock rectangular body (y from 14%..50%, x from 20%..80%)
                    bool inBodyOuter = x >= size * 0.17f && x <= size * 0.83f && y >= size * 0.11f && y <= size * 0.52f;
                    bool inBodyInner = x >= size * 0.22f && x <= size * 0.78f && y >= size * 0.16f && y <= size * 0.47f;
                    if (inBodyOuter) col = ink;
                    if (inBodyInner)
                    {
                        float t = (y - size * 0.16f) / (size * 0.31f);
                        col = Color.Lerp(bodyDark, bodyLight, t);

                        // Keyhole in center of padlock body
                        float kdx = x - cx;
                        float kdy = y - size * 0.34f;
                        bool keyholeCircle = (kdx * kdx + kdy * kdy) <= (size * 0.065f) * (size * 0.065f);
                        bool keyholeSlot = Mathf.Abs(kdx) <= size * 0.032f && y >= size * 0.22f && y <= size * 0.34f;
                        if (keyholeCircle || keyholeSlot) col = ink;
                    }

                    tex.SetPixel(x, y, col);
                }
            }

            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply();
            return tex;
        }
    }
}
