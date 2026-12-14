using UnityEngine;

namespace FightingGame.View
{
    /// <summary>
    /// Procedural comic-book pop-art textures for the reworked Main Menu
    /// (inspired by hand-drawn graphic novel UI: Ben-Day halftone patch, comic smoke cloud edge,
    /// tapered speech-bubble menu banners with hard ink drop shadows, cartoon gloved pointing hand, and comic dice).
    /// </summary>
    public static class ComicPopArtMenuTextures
    {
        public static readonly Color ComicYellow = ArcadeStyleUI.Hex(0xF7CA44);
        public static readonly Color ComicYellowHot = ArcadeStyleUI.Hex(0xFFE566);
        public static readonly Color ComicCoralRed = ArcadeStyleUI.Hex(0xE84C54);
        public static readonly Color ComicCoralHot = ArcadeStyleUI.Hex(0xFF636B);
        public static readonly Color ComicCream = ArcadeStyleUI.Hex(0xFFFDF5);
        public static readonly Color ComicInk = ArcadeStyleUI.Hex(0x141414);
        public static readonly Color ComicPinkNote = ArcadeStyleUI.Hex(0xF4A9A8);
        public static readonly Color ComicTeal = ArcadeStyleUI.Hex(0x3B9AB2);
        public static readonly Color ComicKeySlate = ArcadeStyleUI.Hex(0x587A96);
        public static readonly Color ComicKeyCyan = ArcadeStyleUI.Hex(0x8FC4E8);

        private static bool _built;
        public static Texture2D HalftoneTeal { get; private set; }
        public static Texture2D BannerYellow { get; private set; }
        public static Texture2D BannerYellowHot { get; private set; }
        public static Texture2D BannerCoral { get; private set; }
        public static Texture2D BannerCoralHot { get; private set; }
        public static Texture2D GlovedHand { get; private set; }
        public static Texture2D ComicDie { get; private set; }
        public static Texture2D SmokeCloudPanel { get; private set; }
        public static bool HasNanoBananaLeftPanel { get; private set; }
        public static bool HasNanoBananaDiceCluster { get; private set; }

        public static void EnsureBuilt()
        {
            if (_built && BannerYellow != null) return;
            _built = true;

            Texture2D artLeft = Resources.Load<Texture2D>("UI/ComicMenu/ComicMenu_LeftPanel");
            Texture2D artDice = Resources.Load<Texture2D>("UI/ComicMenu/ComicMenu_DiceCluster");
            Texture2D artHand = Resources.Load<Texture2D>("UI/ComicMenu/ComicMenu_GlovedHand");

            HasNanoBananaLeftPanel = artLeft != null;
            HasNanoBananaDiceCluster = artDice != null;

            SmokeCloudPanel = artLeft ?? BuildSmokePanelTex(256, 384);
            HalftoneTeal = HasNanoBananaLeftPanel ? null : BuildHalftoneTex(160, 110, ComicTeal, new Color(0.06f, 0.14f, 0.22f, 0.75f));
            ComicDie = artDice ?? BuildComicDieTex(96);
            GlovedHand = artHand ?? BuildGlovedHandTex(96, 64);

            BannerYellow = BuildSpeechBannerTex(420, 96, ComicYellow, false);
            BannerYellowHot = BuildSpeechBannerTex(420, 96, ComicYellowHot, true);
            BannerCoral = BuildSpeechBannerTex(420, 96, ComicCoralRed, false);
            BannerCoralHot = BuildSpeechBannerTex(420, 96, ComicCoralHot, true);
        }

        private static Texture2D BuildHalftoneTex(int w, int h, Color bgCol, Color dotCol)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            const float spacing = 10f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = x / (float)w;
                    float ny = y / (float)h;
                    // Diagonal comic tear on right edge
                    float edge = 0.72f + (ny - 0.5f) * 0.28f + Mathf.Sin(ny * 22f) * 0.04f;
                    if (nx > edge)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }
                    if (nx > edge - 0.03f)
                    {
                        tex.SetPixel(x, y, ComicInk);
                        continue;
                    }

                    float gx = (x % spacing) - spacing * 0.5f;
                    float gy = (y % spacing) - spacing * 0.5f;
                    float dist = Mathf.Sqrt(gx * gx + gy * gy);
                    float dotR = Mathf.Lerp(3.2f, 1.3f, nx);
                    tex.SetPixel(x, y, dist <= dotR ? dotCol : bgCol);
                }
            }
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildSpeechBannerTex(int w, int h, Color fillCol, bool highlight)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color clear = Color.clear;
            Color shadowCol = ComicInk;
            const float border = 6.2f;
            const float shadowDx = 9f;
            const float shadowDy = -9f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool inBody = IsInsideBannerShape(x, y, w, h, 0f);
                    bool inInner = IsInsideBannerShape(x, y, w, h, border);
                    bool inShadow = IsInsideBannerShape(x - shadowDx, y - shadowDy, w, h, 0f);

                    if (inInner)
                    {
                        tex.SetPixel(x, y, fillCol);
                    }
                    else if (inBody)
                    {
                        tex.SetPixel(x, y, ComicInk);
                    }
                    else if (inShadow)
                    {
                        tex.SetPixel(x, y, shadowCol);
                    }
                    else
                    {
                        tex.SetPixel(x, y, clear);
                    }
                }
            }

            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply();
            return tex;
        }

        private static bool IsInsideBannerShape(float x, float y, int w, int h, float inset)
        {
            // Main tapered polygon: left edge ~ 10% width (leaving room for pointed comic tail on lower-left)
            float leftX = w * 0.085f + inset;
            float topY = h - 8f - inset;
            float botY = 12f + inset;
            float ny = Mathf.Clamp01((y - botY) / Mathf.Max(1f, topY - botY));
            // Slightly wider at top-right than bottom-right for dynamic comic taper
            float rightX = w - 12f - (1f - ny) * 18f - inset;

            bool inMain = x >= leftX && x <= rightX && y >= botY && y <= topY;

            // Pointed speech-bubble tail jutting out to bottom-left (x: 2%..11%, y: 12..42)
            float tailTipX = 6f + inset * 1.4f;
            float tailTipY = 16f + inset * 0.6f;
            float tailBaseX = leftX + 6f;
            float tailTopY = h * 0.48f - inset * 0.5f;
            float tailBotY = botY + 2f;

            bool inTail = false;
            if (x >= tailTipX && x <= tailBaseX)
            {
                float t = (x - tailTipX) / Mathf.Max(1f, tailBaseX - tailTipX);
                float minY = Mathf.Lerp(tailTipY, tailBotY, t);
                float maxY = Mathf.Lerp(tailTipY + 4f, tailTopY, t);
                if (y >= minY && y <= maxY) inTail = true;
            }

            return inMain || inTail;
        }

        private static Texture2D BuildGlovedHandTex(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = x / (float)w;
                    float ny = y / (float)h;

                    // Cartoon gloved hand pointing right:
                    // Cuff on left (0.04..0.22), Palm (0.20..0.58), Index finger pointing right (0.52..0.95, y 0.54..0.74), curled fingers below
                    bool inCuff = nx >= 0.05f && nx <= 0.22f && ny >= 0.26f && ny <= 0.74f;
                    bool inPalm = DistEllipse(nx, ny, 0.40f, 0.48f, 0.22f, 0.26f) <= 1f;
                    bool inIndex = nx >= 0.48f && nx <= 0.90f && ny >= 0.54f && ny <= 0.72f;
                    bool inIndexTip = DistEllipse(nx, ny, 0.89f, 0.63f, 0.08f, 0.09f) <= 1f;
                    bool inThumb = DistEllipse(nx, ny, 0.46f, 0.74f, 0.14f, 0.11f) <= 1f;
                    bool inCurl1 = DistEllipse(nx, ny, 0.58f, 0.44f, 0.14f, 0.09f) <= 1f;
                    bool inCurl2 = DistEllipse(nx, ny, 0.54f, 0.30f, 0.13f, 0.085f) <= 1f;

                    bool inside = inCuff || inPalm || inIndex || inIndexTip || inThumb || inCurl1 || inCurl2;
                    if (!inside)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    // Check outline by sampling neighbors
                    bool edge = false;
                    float r = 0.042f;
                    for (int k = 0; k < 8; k++)
                    {
                        float ang = k * Mathf.PI * 0.25f;
                        float sx = nx + Mathf.Cos(ang) * r;
                        float sy = ny + Mathf.Sin(ang) * r * (w / (float)h);
                        bool sIn = (sx >= 0.05f && sx <= 0.22f && sy >= 0.26f && sy <= 0.74f) ||
                                   DistEllipse(sx, sy, 0.40f, 0.48f, 0.22f, 0.26f) <= 1f ||
                                   (sx >= 0.48f && sx <= 0.90f && sy >= 0.54f && sy <= 0.72f) ||
                                   DistEllipse(sx, sy, 0.89f, 0.63f, 0.08f, 0.09f) <= 1f ||
                                   DistEllipse(sx, sy, 0.46f, 0.74f, 0.14f, 0.11f) <= 1f ||
                                   DistEllipse(sx, sy, 0.58f, 0.44f, 0.14f, 0.09f) <= 1f ||
                                   DistEllipse(sx, sy, 0.54f, 0.30f, 0.13f, 0.085f) <= 1f;
                        if (!sIn) { edge = true; break; }
                    }

                    if (edge)
                    {
                        tex.SetPixel(x, y, ComicInk);
                    }
                    else
                    {
                        // Glove stitch lines on back of hand
                        bool stitch = nx >= 0.28f && nx <= 0.44f && (Mathf.Abs(ny - 0.52f) < 0.022f || Mathf.Abs(ny - 0.42f) < 0.022f);
                        bool cuffLine = Mathf.Abs(nx - 0.22f) < 0.025f;
                        Color fill = (ny < 0.34f) ? new Color(0.84f, 0.86f, 0.90f, 1f) : ComicCream;
                        tex.SetPixel(x, y, (stitch || cuffLine) ? ComicInk : fill);
                    }
                }
            }
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildComicDieTex(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Vector2[] pips =
            {
                new Vector2(0.28f, 0.72f),
                new Vector2(0.72f, 0.72f),
                new Vector2(0.50f, 0.50f),
                new Vector2(0.28f, 0.28f),
                new Vector2(0.72f, 0.28f)
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = x / (float)size;
                    float ny = y / (float)size;
                    float dx = Mathf.Max(0f, Mathf.Abs(nx - 0.5f) - 0.34f);
                    float dy = Mathf.Max(0f, Mathf.Abs(ny - 0.5f) - 0.34f);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > 0.13f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }
                    if (d > 0.085f)
                    {
                        tex.SetPixel(x, y, ComicInk);
                        continue;
                    }

                    bool isPip = false;
                    for (int i = 0; i < pips.Length; i++)
                    {
                        if (Vector2.Distance(new Vector2(nx, ny), pips[i]) <= 0.085f)
                        {
                            isPip = true;
                            break;
                        }
                    }

                    Color face = (ny < 0.24f || nx > 0.80f) ? new Color(0.86f, 0.86f, 0.88f, 1f) : ComicCream;
                    tex.SetPixel(x, y, isPip ? ComicInk : face);
                }
            }
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildSmokePanelTex(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            // Jagged/billowing comic cloud column covering the left menu side with crisp black ink border
            Vector3[] puffs =
            {
                new Vector3(0.76f, 0.88f, 0.20f),
                new Vector3(0.82f, 0.72f, 0.19f),
                new Vector3(0.74f, 0.55f, 0.21f),
                new Vector3(0.84f, 0.38f, 0.20f),
                new Vector3(0.78f, 0.20f, 0.22f),
                new Vector3(0.80f, 0.06f, 0.20f)
            };

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = x / (float)w;
                    float ny = y / (float)h;
                    bool inBody = nx < 0.72f;
                    bool inBorder = nx < 0.75f;

                    for (int i = 0; i < puffs.Length; i++)
                    {
                        float dx = (nx - puffs[i].x);
                        float dy = (ny - puffs[i].y) * (h / (float)w) * 0.72f;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        if (d <= puffs[i].z) inBody = true;
                        if (d <= puffs[i].z + 0.032f) inBorder = true;
                    }

                    if (inBody)
                    {
                        float shade = (nx > 0.56f && ny < 0.45f) ? 0.90f : 0.97f;
                        tex.SetPixel(x, y, new Color(shade, shade, shade + 0.01f, 0.96f));
                    }
                    else if (inBorder)
                    {
                        tex.SetPixel(x, y, ComicInk);
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply();
            return tex;
        }

        private static float DistEllipse(float x, float y, float cx, float cy, float rx, float ry)
        {
            float dx = (x - cx) / rx;
            float dy = (y - cy) / ry;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }
    }
}
