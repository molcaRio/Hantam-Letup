using System;
using System.Collections.Generic;
using UnityEngine;

namespace FightingGame.View
{
    /// <summary>
    /// Shared comic-book street-arcade UI design system modeled after the Fight to Conquer aesthetic:
    /// Bangers/Impact bold stroked display typography, Barlow Condensed/Arial Narrow bold UI labels,
    /// skewed parallelogram buttons, comic speech-bubble buttons, chamfered pause icon,
    /// circular ring timer, hexagonal action pads, neon pedestals, blueprint grid, and radial speedlines.
    /// </summary>
    public static class ArcadeStyleUI
    {
        // Exact Palette Tokens
        public static readonly Color BgDark = Hex(0x0C0914);
        public static readonly Color GridBg = Hex(0x080916);
        public static readonly Color GridLine = new Color(0.40f, 0.40f, 0.60f, 0.34f);
        public static readonly Color OverlayDim = new Color(0.035f, 0.024f, 0.106f, 0.80f); // #09061bcc

        public static readonly Color InkBlack = Hex(0x080809);
        public static readonly Color StrokeDark = Hex(0x100B16);
        public static readonly Color ButtonDark = Hex(0x111113);
        public static readonly Color HudDarkBox = Hex(0x0B0B16);
        public static readonly Color CardDark = new Color(0.035f, 0.035f, 0.040f, 0.96f);

        public static readonly Color HotYellow = Hex(0xFFDF00);
        public static readonly Color HotOrange = Hex(0xFF7300);
        public static readonly Color HotRedOrange = Hex(0xFF4611);
        public static readonly Color ComicOrange = Hex(0xFF8A00);
        public static readonly Color ComicDropOrange = Hex(0xFF4000);
        public static readonly Color AccentOrange = Hex(0xFF6800);
        public static readonly Color AccentYellow = Hex(0xFFCA04);
        public static readonly Color KeyYellow = Hex(0xFFCD21);

        public static readonly Color P1Cyan = Hex(0x00F5FA);
        public static readonly Color P2Orange = Hex(0xFF681C);
        public static readonly Color PatriotGold = Hex(0xFFCA18);
        public static readonly Color PatriotBorder = Hex(0xF6BF22);
        public static readonly Color PatriotSub = Hex(0xFFDC5B);
        public static readonly Color BudiCyan = Hex(0x54DFEC);
        public static readonly Color BudiSub = Hex(0x77F3FF);

        public static readonly Color HpTrack = Hex(0x373537);
        public static readonly Color HpYellow = Hex(0xFFE400);
        public static readonly Color HpOrange = Hex(0xFF8800);
        public static readonly Color HpRed = Hex(0xFF2E11);
        public static readonly Color StaminaMint = Hex(0x48FFAB);
        public static readonly Color StaminaBlockCyan = Hex(0x47DFFF);
        public static readonly Color UltCyan = Hex(0x39EAFF);
        public static readonly Color UltTrack = Hex(0x484758);
        public static readonly Color UltGold = Hex(0xFFBF00);
        public static readonly Color UltReadyText = Hex(0xFFDA4B);

        public static readonly Color HexMoveCyan = Hex(0x00CEF5);
        public static readonly Color HexJumpGreen = Hex(0x41DC19);
        public static readonly Color HexBlockPurple = Hex(0x8150FF);
        public static readonly Color HexLightPink = Hex(0xFF1760);
        public static readonly Color HexHeavyGold = Hex(0xFFAC00);
        public static readonly Color HexUltIdle = Hex(0x594974);
        public static readonly Color HexUltReady = Hex(0xFF4B00);

        private static bool _initialized;
        private static Font _displayFont;
        private static Font _bodyFont;

        private static Texture2D _whiteTex;
        private static Texture2D _skewBtnDark;
        private static Texture2D _skewBtnHot;
        private static Texture2D _skewBtnOrange;
        private static Texture2D _bubbleWhite;
        private static Texture2D _bubbleHot;
        private static Texture2D _chamferPauseDark;
        private static Texture2D _chamferPauseYellow;
        private static Texture2D _timerRing;
        private static Texture2D _hpBadgeLeft;
        private static Texture2D _hpBadgeRight;
        private static Texture2D _pedestalP1;
        private static Texture2D _pedestalP2;
        private static Texture2D _tabPatriot;
        private static Texture2D _tabBudi;
        private static Texture2D _hexShell;
        private static Texture2D _hexFillWhite;
        private static Texture2D _circleTex;
        private static Texture2D _diamondFilled;
        private static Texture2D _diamondHollow;
        private static Texture2D _speedLinesTex;
        private static Texture2D _scanlineTex;
        private static Texture2D _hpGradLeft;
        private static Texture2D _hpGradRight;

        // MisBits-style comic iconography pack (Assets/Resources/UI/Icons/*.png)
        private static Texture2D _iconMoveLeft;
        private static Texture2D _iconMoveRight;
        private static Texture2D _iconJump;
        private static Texture2D _iconLightAttack;
        private static Texture2D _iconHeavyAttack;
        private static Texture2D _iconSpecial;
        private static Texture2D _iconUltimate;
        private static Texture2D _iconKeycapBadge;
        private static Texture2D _iconPause;
        private static Texture2D _iconSoundOn;
        private static Texture2D _iconSoundOff;
        private static Texture2D _iconFullscreen;
        private static Texture2D _iconStopwatch;
        private static Texture2D _iconRoundWon;
        private static Texture2D _iconRoundEmpty;
        private static Texture2D _iconWinnerCrown;
        private static Texture2D _iconComboBurstP1;
        private static Texture2D _iconComboBurstP2;
        private static Texture2D _iconKOSkull;
        private static Texture2D _iconShieldGuard;
        private static Texture2D _iconRandomDice;
        private static Texture2D _iconSwap;
        private static Texture2D _iconAlertBurst;

        private static GUIStyle _displayStyle;
        private static GUIStyle _bodyStyle;
        private static GUIStyle _bodyBoldCenter;
        private static GUIStyle _bodyBoldLeft;
        private static GUIStyle _bodyBoldRight;

        public static Font DisplayFont { get { EnsureInit(); return _displayFont; } }
        public static Font BodyFont { get { EnsureInit(); return _bodyFont; } }
        public static Texture2D WhiteTex { get { EnsureInit(); return _whiteTex; } }
        public static Texture2D SpeedLinesTex { get { EnsureInit(); return _speedLinesTex; } }
        public static Texture2D ScanlineTex { get { EnsureInit(); return _scanlineTex; } }
        public static Texture2D PedestalP1 { get { EnsureInit(); return _pedestalP1; } }
        public static Texture2D PedestalP2 { get { EnsureInit(); return _pedestalP2; } }
        public static Texture2D TabPatriot { get { EnsureInit(); return _tabPatriot; } }
        public static Texture2D TabBudi { get { EnsureInit(); return _tabBudi; } }

        public static Texture2D IconStopwatch { get { EnsureInit(); return _iconStopwatch; } }
        public static Texture2D IconWinnerCrown { get { EnsureInit(); return _iconWinnerCrown; } }
        public static Texture2D IconComboBurstP1 { get { EnsureInit(); return _iconComboBurstP1; } }
        public static Texture2D IconComboBurstP2 { get { EnsureInit(); return _iconComboBurstP2; } }
        public static Texture2D IconKOSkull { get { EnsureInit(); return _iconKOSkull; } }
        public static Texture2D IconShieldGuard { get { EnsureInit(); return _iconShieldGuard; } }
        public static Texture2D IconRandomDice { get { EnsureInit(); return _iconRandomDice; } }
        public static Texture2D IconSwap { get { EnsureInit(); return _iconSwap; } }
        public static Texture2D IconAlertBurst { get { EnsureInit(); return _iconAlertBurst; } }
        public static Texture2D IconKeycapBadge { get { EnsureInit(); return _iconKeycapBadge; } }

        public static Color Hex(int rgb, float a = 1f)
        {
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, a);
        }

        public static void EnsureInit()
        {
            if (_initialized && _whiteTex != null) return;
            _initialized = true;

            _displayFont = Resources.Load<Font>("Fonts/Bangers-Regular")
                        ?? TryLoadOSFont(new[] { "Bangers", "Impact", "Arial Black", "Bahnschrift", "Arial" }, 48);
            _bodyFont = Resources.Load<Font>("Fonts/ComicNeue-Bold")
                     ?? TryLoadOSFont(new[] { "Comic Neue", "Barlow Condensed", "Arial Narrow", "Bahnschrift", "Segoe UI", "Arial" }, 28);

            _whiteTex = MakeSolid(Color.white);
            _skewBtnDark = BuildSkewedButtonTex(280, 62, false, false);
            _skewBtnHot = BuildSkewedButtonTex(280, 62, true, false);
            _skewBtnOrange = BuildSkewedButtonTex(280, 62, false, true);
            _bubbleWhite = BuildSpeechBubbleTex(340, 76, false);
            _bubbleHot = BuildSpeechBubbleTex(340, 76, true);
            _chamferPauseDark = BuildChamferPauseTex(76, 76, false);
            _chamferPauseYellow = BuildChamferPauseTex(76, 76, true);
            _timerRing = BuildTimerRingTex(128);
            _hpBadgeLeft = BuildHpBadgeTex(112, 68, false);
            _hpBadgeRight = BuildHpBadgeTex(112, 68, true);
            _pedestalP1 = BuildPedestalTex(256, 76, P1Cyan);
            _pedestalP2 = BuildPedestalTex(256, 76, P2Orange);
            _tabPatriot = BuildDiagonalTabTex(240, 38, PatriotGold);
            _tabBudi = BuildDiagonalTabTex(240, 38, BudiCyan);
            BuildHexTextures(96, out _hexShell, out _hexFillWhite);
            _circleTex = BuildCircleTex(64);
            _diamondFilled = BuildDiamondTex(32, true, PatriotGold);
            _diamondHollow = BuildDiamondTex(32, false, PatriotGold);
            _speedLinesTex = BuildSpeedLinesTex(512);
            _scanlineTex = BuildScanlineTex();
            _hpGradLeft = BuildHorizontalGrad3(128, HpYellow, HpOrange, HpRed);
            _hpGradRight = BuildHorizontalGrad3(128, HpRed, HpOrange, HpYellow);

            LoadMisBitsIcons();

            _displayStyle = new GUIStyle(GUI.skin.label)
            {
                font = _displayFont,
                fontStyle = FontStyle.BoldAndItalic,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = false,
                clipping = TextClipping.Overflow
            };
            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                font = _bodyFont,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                wordWrap = false,
                clipping = TextClipping.Overflow
            };
            _bodyBoldCenter = new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleCenter };
            _bodyBoldLeft = new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleLeft };
            _bodyBoldRight = new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleRight };
        }

        private static void LoadMisBitsIcons()
        {
            _iconMoveLeft = Resources.Load<Texture2D>("UI/Icons/Icon_MoveLeft");
            _iconMoveRight = Resources.Load<Texture2D>("UI/Icons/Icon_MoveRight");
            _iconJump = Resources.Load<Texture2D>("UI/Icons/Icon_Jump");
            _iconLightAttack = Resources.Load<Texture2D>("UI/Icons/Icon_LightAttack");
            _iconHeavyAttack = Resources.Load<Texture2D>("UI/Icons/Icon_HeavyAttack");
            _iconSpecial = Resources.Load<Texture2D>("UI/Icons/Icon_Special");
            _iconUltimate = Resources.Load<Texture2D>("UI/Icons/Icon_Ultimate");
            _iconKeycapBadge = Resources.Load<Texture2D>("UI/Icons/Icon_KeycapBadge");
            _iconPause = Resources.Load<Texture2D>("UI/Icons/Icon_Pause");
            _iconSoundOn = Resources.Load<Texture2D>("UI/Icons/Icon_SoundOn");
            _iconSoundOff = Resources.Load<Texture2D>("UI/Icons/Icon_SoundOff");
            _iconFullscreen = Resources.Load<Texture2D>("UI/Icons/Icon_Fullscreen");
            _iconStopwatch = Resources.Load<Texture2D>("UI/Icons/Icon_Stopwatch");
            _iconRoundWon = Resources.Load<Texture2D>("UI/Icons/Icon_RoundWon");
            _iconRoundEmpty = Resources.Load<Texture2D>("UI/Icons/Icon_RoundEmpty");
            _iconWinnerCrown = Resources.Load<Texture2D>("UI/Icons/Icon_WinnerCrown");
            _iconComboBurstP1 = Resources.Load<Texture2D>("UI/Icons/Icon_ComboBurst_P1");
            _iconComboBurstP2 = Resources.Load<Texture2D>("UI/Icons/Icon_ComboBurst_P2");
            _iconKOSkull = Resources.Load<Texture2D>("UI/Icons/Icon_KO_Skull");
            _iconShieldGuard = Resources.Load<Texture2D>("UI/Icons/Icon_Shield_Guard");
            _iconRandomDice = Resources.Load<Texture2D>("UI/Icons/Icon_RandomDice");
            _iconSwap = Resources.Load<Texture2D>("UI/Icons/Icon_Swap");
            _iconAlertBurst = Resources.Load<Texture2D>("UI/Icons/Icon_AlertBurst");
        }

        private static Texture2D GetActionIcon(string keyLabel)
        {
            switch (keyLabel)
            {
                case "A": return _iconMoveLeft;
                case "D": return _iconMoveRight;
                case "W": return _iconJump;
                case "J": return _iconLightAttack;
                case "K": return _iconHeavyAttack;
                case "L": return _iconSpecial;
                case "K+L": return _iconUltimate;
                default: return null;
            }
        }

        private static Font TryLoadOSFont(string[] names, int size)
        {
            try
            {
                string[] installed = Font.GetOSInstalledFontNames();
                var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (installed != null)
                {
                    for (int i = 0; i < installed.Length; i++) set.Add(installed[i]);
                }

                for (int i = 0; i < names.Length; i++)
                {
                    if (set.Contains(names[i]))
                    {
                        Font f = Font.CreateDynamicFontFromOSFont(names[i], size);
                        if (f != null) return f;
                    }
                }
                return Font.CreateDynamicFontFromOSFont(names, size);
            }
            catch
            {
                return null;
            }
        }

        // =========================================================================
        // DRAWING PRIMITIVES
        // =========================================================================

        public static void DrawRect(Rect r, Color col)
        {
            EnsureInit();
            Color prev = GUI.color;
            GUI.color = col;
            GUI.DrawTexture(r, _whiteTex);
            GUI.color = prev;
        }

        public static void DrawBorder(Rect r, Color col, float t)
        {
            DrawRect(new Rect(r.x, r.y, r.width, t), col);
            DrawRect(new Rect(r.x, r.yMax - t, r.width, t), col);
            DrawRect(new Rect(r.x, r.y, t, r.height), col);
            DrawRect(new Rect(r.xMax - t, r.y, t, r.height), col);
        }

        /// <summary>
        /// Draws the dark blueprint grid backdrop (#080916 + #66669957 lines at ~7vmin spacing) from Character Select.
        /// </summary>
        public static void DrawBlueprintGrid(float w, float h)
        {
            EnsureInit();
            DrawRect(new Rect(0, 0, w, h), GridBg);
            float cell = Mathf.Max(32f, Mathf.Min(w, h) * 0.07f);
            for (float x = 0f; x < w; x += cell)
            {
                DrawRect(new Rect(x, 0f, 1f, h), GridLine);
            }
            for (float y = 0f; y < h; y += cell)
            {
                DrawRect(new Rect(0f, y, w, 1f), GridLine);
            }
        }

        /// <summary>
        /// Draws the dark near-black card (#090909f7) with iconic 6px orange (#ff6800) left accent bar.
        /// Used for Cara Main controls panel, Match End scoreboard bar, and Pause subpanels.
        /// </summary>
        public static void DrawAccentCard(Rect r, float scale, Color? accent = null)
        {
            EnsureInit();
            DrawRect(new Rect(r.x + 4f * scale, r.y + 5f * scale, r.width, r.height), new Color(0f, 0f, 0f, 0.55f));
            DrawRect(r, CardDark);
            DrawRect(new Rect(r.x, r.y, Mathf.Max(4f, 6f * scale), r.height), accent ?? AccentOrange);
        }

        private static void SetStyleTextColor(GUIStyle st, Color col)
        {
            st.normal.textColor = col;
            st.hover.textColor = col;
            st.active.textColor = col;
            st.focused.textColor = col;
        }

        /// <summary>
        /// Draws bold comic heading (like RONDE 1, FIGHT!, K.O.!, JEDA, PILIH PETARUNG, RYUJIN MENANG)
        /// with heavy dark ink outline + fiery orange drop shadow + optional comic rotation.
        /// </summary>
        public static void DrawComicHeading(Rect r, string text, int fontSize, float tiltDeg, Color fillColor, float strokePx = 3.5f, bool hotDropShadow = true, TextAnchor align = TextAnchor.MiddleCenter)
        {
            EnsureInit();
            Matrix4x4 prevMatrix = GUI.matrix;
            if (Mathf.Abs(tiltDeg) > 0.01f)
            {
                GUIUtility.RotateAroundPivot(tiltDeg, r.center);
            }

            _displayStyle.fontSize = fontSize;
            _displayStyle.alignment = align;

            // Fiery orange comic rim drop-shadow below
            if (hotDropShadow)
            {
                SetStyleTextColor(_displayStyle, ComicDropOrange);
                GUI.Label(new Rect(r.x + strokePx * 0.55f, r.y + strokePx * 1.45f, r.width, r.height), text, _displayStyle);
            }

            // Hard black drop shadow
            SetStyleTextColor(_displayStyle, StrokeDark);
            GUI.Label(new Rect(r.x + strokePx * 1.15f, r.y + strokePx * 1.25f, r.width, r.height), text, _displayStyle);

            // 8-direction thick comic ink outline
            float s = Mathf.Max(1.5f, strokePx);
            float d = s * 0.72f;
            GUI.Label(new Rect(r.x - s, r.y, r.width, r.height), text, _displayStyle);
            GUI.Label(new Rect(r.x + s, r.y, r.width, r.height), text, _displayStyle);
            GUI.Label(new Rect(r.x, r.y - s, r.width, r.height), text, _displayStyle);
            GUI.Label(new Rect(r.x, r.y + s, r.width, r.height), text, _displayStyle);
            GUI.Label(new Rect(r.x - d, r.y - d, r.width, r.height), text, _displayStyle);
            GUI.Label(new Rect(r.x + d, r.y - d, r.width, r.height), text, _displayStyle);
            GUI.Label(new Rect(r.x - d, r.y + d, r.width, r.height), text, _displayStyle);
            GUI.Label(new Rect(r.x + d, r.y + d, r.width, r.height), text, _displayStyle);

            // Main fill
            SetStyleTextColor(_displayStyle, fillColor);
            GUI.Label(r, text, _displayStyle);

            GUI.matrix = prevMatrix;
        }

        /// <summary>
        /// Draws bold display or UI text with a crisp comic ink outline and hard drop shadow.
        /// </summary>
        public static void DrawOutlinedText(Rect r, string text, int fontSize, Color fillColor, bool useDisplayFont, TextAnchor align = TextAnchor.MiddleCenter, float outlinePx = 2f, bool italic = false)
        {
            EnsureInit();
            GUIStyle st = useDisplayFont ? _displayStyle : _bodyStyle;
            FontStyle prevStyle = st.fontStyle;
            st.fontSize = fontSize;
            st.alignment = align;
            st.fontStyle = italic ? FontStyle.BoldAndItalic : FontStyle.Bold;

            float s = Mathf.Max(1f, outlinePx);
            SetStyleTextColor(st, InkBlack);
            GUI.Label(new Rect(r.x + s * 1.2f, r.y + s * 1.3f, r.width, r.height), text, st);
            GUI.Label(new Rect(r.x - s, r.y, r.width, r.height), text, st);
            GUI.Label(new Rect(r.x + s, r.y, r.width, r.height), text, st);
            GUI.Label(new Rect(r.x, r.y - s, r.width, r.height), text, st);
            GUI.Label(new Rect(r.x, r.y + s, r.width, r.height), text, st);

            SetStyleTextColor(st, fillColor);
            GUI.Label(r, text, st);
            st.fontStyle = prevStyle;
        }

        public static void DrawBodyText(Rect r, string text, int fontSize, Color color, TextAnchor align = TextAnchor.MiddleLeft, bool italic = false)
        {
            EnsureInit();
            GUIStyle st = align == TextAnchor.MiddleCenter ? _bodyBoldCenter : (align == TextAnchor.MiddleRight ? _bodyBoldRight : _bodyBoldLeft);
            st.fontSize = fontSize;
            st.fontStyle = italic ? FontStyle.BoldAndItalic : FontStyle.Bold;
            SetStyleTextColor(st, color);
            GUI.Label(r, text, st);
        }

        /// <summary>
        /// Draws the rotated yellow mode / matchup ribbon (.mode: #ffca04 background, #111 italic bold text, rotate -3deg).
        /// </summary>
        public static void DrawModeRibbon(Rect r, string text, float scale, float tiltDeg = -2.8f, Color? bgColor = null)
        {
            EnsureInit();
            Matrix4x4 prev = GUI.matrix;
            GUIUtility.RotateAroundPivot(tiltDeg, r.center);
            DrawRect(new Rect(r.x + 2f * scale, r.y + 3f * scale, r.width, r.height), new Color(0f, 0f, 0f, 0.55f));
            DrawRect(r, bgColor ?? AccentYellow);
            DrawBodyText(r, text.ToUpperInvariant(), Mathf.Clamp(Mathf.RoundToInt(17f * scale), 11, 24), InkBlack, TextAnchor.MiddleCenter, italic: true);
            GUI.matrix = prev;
        }

        /// <summary>
        /// Draws a skewed parallelogram arcade button matching Main Menu / Character Select / Arena Select.
        /// Hot/selected buttons pop out with yellow-to-orange gradient and black text; default buttons are dark #111113 with white text.
        /// </summary>
        public static bool DrawSkewedButton(Rect r, string label, bool hot, float scale, bool orangeVariant = false, int customFontSize = 0)
        {
            EnsureInit();
            bool hovered = r.Contains(Event.current.mousePosition);
            bool activeLook = hot || hovered;

            Rect drawRect = r;
            if (activeLook)
            {
                float growW = r.width * 0.035f;
                float growH = r.height * 0.05f;
                drawRect = new Rect(r.x - growW * 0.5f, r.y - growH * 0.5f, r.width + growW, r.height + growH);
            }

            Texture2D tex = orangeVariant ? (hovered ? _skewBtnHot : _skewBtnOrange) : (activeLook ? _skewBtnHot : _skewBtnDark);
            GUI.DrawTexture(drawRect, tex, ScaleMode.StretchToFill);

            int fSize = customFontSize > 0 ? customFontSize : Mathf.Clamp(Mathf.RoundToInt(r.height * 0.48f), 12, 26);
            Color textCol = (activeLook || orangeVariant) ? InkBlack : Color.white;
            DrawBodyText(new Rect(drawRect.x, drawRect.y - 1f * scale, drawRect.width, drawRect.height), label.ToUpperInvariant(), fSize, textCol, TextAnchor.MiddleCenter, italic: true);

            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>
        /// Draws a comic speech-bubble button with bottom-right tail and heavy black ink outline (Pause & Match End screens).
        /// </summary>
        public static bool DrawSpeechBubbleButton(Rect r, string label, bool hot, float scale)
        {
            EnsureInit();
            bool hovered = r.Contains(Event.current.mousePosition);
            bool activeLook = hot || hovered;

            Rect drawRect = r;
            if (activeLook)
            {
                float growW = r.width * 0.04f;
                float growH = r.height * 0.05f;
                drawRect = new Rect(r.x - growW * 0.5f, r.y - growH * 0.5f, r.width + growW, r.height + growH);
            }

            GUI.DrawTexture(drawRect, activeLook ? _bubbleHot : _bubbleWhite, ScaleMode.StretchToFill);

            int fSize = Mathf.Clamp(Mathf.RoundToInt(r.height * 0.42f), 13, 28);
            DrawBodyText(new Rect(drawRect.x, drawRect.y - r.height * 0.05f, drawRect.width, drawRect.height * 0.90f),
                label.ToUpperInvariant(), fSize, InkBlack, TextAnchor.MiddleCenter, italic: false);

            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>
        /// Draws the top-right Sound Mute & Fullscreen square icon buttons (matching Menu, Controls, CharSelect, ArenaSelect).
        /// </summary>
        public static void DrawTopRightUtilities(float w, float scale)
        {
            EnsureInit();
            float sz = Mathf.Clamp(40f * scale, 28f, 48f);
            float gap = 7f * scale;
            float top = 14f * scale;
            float right = w - 16f * scale;

            Rect fsRect = new Rect(right - sz, top, sz, sz);
            Rect sndRect = new Rect(fsRect.x - gap - sz, top, sz, sz);

            bool muted = AudioListener.volume <= 0.001f;
            if (DrawUtilitySquare(sndRect, muted ? "🔇" : "🔊", !muted, scale, drawSpeakerGlyph: true, muted: muted))
            {
                AudioListener.volume = muted ? 1f : 0f;
            }

            if (DrawUtilitySquare(fsRect, "⛶", Screen.fullScreen, scale, drawSpeakerGlyph: false, muted: false))
            {
                Screen.fullScreen = !Screen.fullScreen;
            }
        }

        private static bool DrawUtilitySquare(Rect r, string fallback, bool active, float scale, bool drawSpeakerGlyph, bool muted)
        {
            bool hov = r.Contains(Event.current.mousePosition);
            float pop = hov ? 1.09f : 1f;
            Rect dr = new Rect(
                r.center.x - r.width * 0.5f * pop,
                r.center.y - r.height * 0.5f * pop,
                r.width * pop,
                r.height * pop);

            if (_iconKeycapBadge != null)
            {
                Color prevBg = GUI.color;
                GUI.color = hov ? new Color(1f, 0.90f, 0.45f, 1f) : Color.white;
                GUI.DrawTexture(dr, _iconKeycapBadge, ScaleMode.ScaleToFit);
                GUI.color = prevBg;
            }
            else
            {
                DrawRect(new Rect(dr.x + 2f, dr.y + 3f, dr.width, dr.height), new Color(0f, 0f, 0f, 0.55f));
                DrawRect(dr, hov ? new Color(0.14f, 0.12f, 0.22f, 0.94f) : new Color(0.035f, 0.027f, 0.090f, 0.88f));
                DrawBorder(dr, hov ? AccentYellow : new Color(1f, 1f, 1f, 0.48f), 1.5f);
            }

            Texture2D glyphTex = drawSpeakerGlyph
                ? (muted ? _iconSoundOff : _iconSoundOn)
                : _iconFullscreen;

            if (glyphTex != null)
            {
                float pad = dr.width * 0.16f;
                Rect ir = new Rect(dr.x + pad, dr.y + pad, dr.width - pad * 2f, dr.height - pad * 2f);
                Color prev = GUI.color;
                GUI.color = (hov && !muted) ? AccentYellow : Color.white;
                GUI.DrawTexture(ir, glyphTex, ScaleMode.ScaleToFit);
                GUI.color = prev;
            }
            else
            {
                float cx = dr.center.x;
                float cy = dr.center.y;
                float u = dr.width * 0.045f;
                Color col = hov ? AccentYellow : Color.white;
                if (drawSpeakerGlyph)
                {
                    DrawRect(new Rect(cx - 5.5f * u, cy - 2.4f * u, 3.2f * u, 4.8f * u), col);
                    DrawRect(new Rect(cx - 2.6f * u, cy - 4.4f * u, 2.2f * u, 8.8f * u), col);
                    DrawRect(new Rect(cx - 0.6f * u, cy - 5.6f * u, 1.8f * u, 11.2f * u), col);
                }
            }

            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>
        /// Draws the top-right MisBits-style Pause (II) button. Pops bright gold when paused/hovered.
        /// </summary>
        public static bool DrawChamferPauseButton(Rect r, bool isPaused)
        {
            EnsureInit();
            bool hov = r.Contains(Event.current.mousePosition);
            float pop = (isPaused || hov) ? 1.10f : 1f;
            Rect dr = new Rect(
                r.center.x - r.width * 0.5f * pop,
                r.center.y - r.height * 0.5f * pop,
                r.width * pop,
                r.height * pop);

            if (_iconPause != null)
            {
                if (isPaused || hov)
                {
                    GUI.DrawTexture(dr, _chamferPauseYellow, ScaleMode.StretchToFill);
                    float pad = dr.width * 0.14f;
                    GUI.DrawTexture(new Rect(dr.x + pad, dr.y + pad, dr.width - pad * 2f, dr.height - pad * 2f), _iconPause, ScaleMode.ScaleToFit);
                }
                else
                {
                    if (_iconKeycapBadge != null)
                    {
                        GUI.DrawTexture(dr, _iconKeycapBadge, ScaleMode.ScaleToFit);
                    }
                    else
                    {
                        GUI.DrawTexture(dr, _chamferPauseDark, ScaleMode.StretchToFill);
                    }
                    float pad = dr.width * 0.13f;
                    GUI.DrawTexture(new Rect(dr.x + pad, dr.y + pad, dr.width - pad * 2f, dr.height - pad * 2f), _iconPause, ScaleMode.ScaleToFit);
                }
            }
            else
            {
                GUI.DrawTexture(dr, (isPaused || hov) ? _chamferPauseYellow : _chamferPauseDark, ScaleMode.StretchToFill);
                Color barCol = (isPaused || hov) ? InkBlack : PatriotGold;
                float bw = dr.width * 0.13f;
                float bh = dr.height * 0.42f;
                float gap = dr.width * 0.11f;
                DrawRect(new Rect(dr.center.x - gap * 0.5f - bw, dr.center.y - bh * 0.5f, bw, bh), barCol);
                DrawRect(new Rect(dr.center.x + gap * 0.5f, dr.center.y - bh * 0.5f, bw, bh), barCol);
            }

            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>
        /// Draws the centered circular glowing ring timer (#101010 core, #ff8b00 -> #ffcc00 ring, #090909 rim)
        /// accented with a MisBits comic stopwatch sticker badge.
        /// </summary>
        public static void DrawCircularTimer(Rect r, string timeText, float scale)
        {
            EnsureInit();
            GUI.DrawTexture(r, _timerRing, ScaleMode.ScaleToFit);
            int fSize = Mathf.Clamp(Mathf.RoundToInt(r.height * 0.46f), 16, 44);
            bool lowTime = int.TryParse(timeText, out int secs) && secs <= 15;
            Color txtCol = lowTime ? Color.Lerp(Color.white, HotRedOrange, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 10f)) : Color.white;
            DrawOutlinedText(new Rect(r.x, r.y + 1f * scale, r.width, r.height), timeText, fSize, txtCol, true, TextAnchor.MiddleCenter, 2f);

            if (_iconStopwatch != null)
            {
                float sw = r.width * 0.36f;
                Rect swRect = new Rect(r.xMax - sw * 0.72f, r.y - sw * 0.16f, sw, sw);
                GUI.DrawTexture(swRect, _iconStopwatch, ScaleMode.ScaleToFit);
            }
        }

        /// <summary>
        /// Draws a skewed fighter HP bar + overlapping tilted orange HP number badge + 5-segment guard bar
        /// + diamond round win indicators + skewed ULT meter (matching Fight to Conquer HUD).
        /// </summary>
        public static void DrawFighterHUD(
            bool isP1,
            float barX,
            float barY,
            float barW,
            float barH,
            string fighterName,
            string roleTag,
            int hpDisplayValue,
            float hpRatio,
            float trailRatio,
            float staminaRatio,
            bool isBlocking,
            int roundsWon,
            float ultRatio,
            bool ultReady,
            float scale)
        {
            EnsureInit();
            hpRatio = Mathf.Clamp01(hpRatio);
            trailRatio = Mathf.Clamp01(trailRatio);
            ultRatio = Mathf.Clamp01(ultRatio);

            float badgeW = Mathf.Clamp(72f * scale, 48f, 92f);
            float badgeH = barH * 1.95f;
            float nameY = barY - 26f * scale;
            float nameH = 26f * scale;
            int nameFont = Mathf.Clamp(Mathf.RoundToInt(26f * scale), 15, 34);

            // 1. Fighter Name + Role Badge (P1 / CPU / 2P)
            float tagW = Mathf.Clamp((roleTag.Length * 11f + 16f) * scale, 34f * scale, 84f * scale);
            float tagH = 22f * scale;
            if (isP1)
            {
                float nameStart = barX + badgeW * 0.72f;
                DrawOutlinedText(new Rect(nameStart, nameY, barW - badgeW * 0.72f - tagW - 8f * scale, nameH),
                    fighterName.ToUpperInvariant(), nameFont, Color.white, true, TextAnchor.MiddleLeft, 2.2f, italic: true);
                float estNameW = Mathf.Min(barW * 0.56f, fighterName.Length * nameFont * 0.58f + 16f * scale);
                Rect tagRect = new Rect(nameStart + estNameW, nameY + 2f * scale, tagW, tagH);
                DrawRect(tagRect, InkBlack);
                DrawBodyText(tagRect, roleTag, Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 19), AccentYellow, TextAnchor.MiddleCenter);
            }
            else
            {
                float nameEnd = barX + barW - badgeW * 0.72f;
                Rect tagRect = new Rect(nameEnd - tagW, nameY - 2f * scale, tagW, tagH);
                DrawRect(tagRect, InkBlack);
                DrawBodyText(tagRect, roleTag, Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 19), AccentYellow, TextAnchor.MiddleCenter);
                DrawOutlinedText(new Rect(barX, nameY + 1f * scale, nameEnd - barX - tagW - 10f * scale, nameH),
                    fighterName.ToUpperInvariant(), nameFont, Color.white, true, TextAnchor.MiddleRight, 2.2f, italic: true);
            }

            // 2. Main Skewed HP + 5-Segment Stamina Container (with thick black ink frame & hard bottom shadow)
            float trackX = isP1 ? barX + badgeW * 0.58f : barX;
            float trackW = barW - badgeW * 0.58f;
            float stamH = Mathf.Max(6f, 8.5f * scale);
            float totalFrameH = barH + stamH + 4f * scale;

            // Skewed outer black drop shadow + frame
            DrawSkewedRect(new Rect(trackX + (isP1 ? 3f : -3f) * scale, barY + 4f * scale, trackW, totalFrameH), isP1 ? -12f : 12f, new Color(0.03f, 0.03f, 0.04f, 0.92f));
            DrawSkewedRect(new Rect(trackX - 3f * scale, barY - 3f * scale, trackW + 6f * scale, totalFrameH + 6f * scale), isP1 ? -12f : 12f, InkBlack);

            // Inner HP track (#373537)
            DrawSkewedRect(new Rect(trackX, barY, trackW, barH), isP1 ? -12f : 12f, HpTrack);

            // Damage trail (bright pale yellow-white)
            if (trailRatio > hpRatio + 0.002f)
            {
                float tw = trackW * trailRatio;
                float tx = isP1 ? trackX : (trackX + trackW - tw);
                DrawSkewedRect(new Rect(tx, barY, tw, barH), isP1 ? -12f : 12f, new Color(1f, 0.94f, 0.62f, 0.95f));
            }

            // Active HP Fill (yellow -> orange -> red gradient, anchored away from center or toward badge)
            if (hpRatio > 0.001f)
            {
                float fw = trackW * hpRatio;
                float fx = isP1 ? trackX : (trackX + trackW - fw);
                DrawSkewedTexturedRect(new Rect(fx, barY, fw, barH), isP1 ? -12f : 12f, isP1 ? _hpGradLeft : _hpGradRight,
                    isP1 ? new Rect(0f, 0f, hpRatio, 1f) : new Rect(1f - hpRatio, 0f, hpRatio, 1f));
            }

            // 5-Segment Stamina / Guard bar directly under HP bar
            float stamY = barY + barH + 3f * scale;
            const int segCount = 5;
            float segGap = 3.5f * scale;
            float segW = (trackW - segGap * (segCount - 1)) / segCount;
            Color segCol = isBlocking ? StaminaBlockCyan : StaminaMint;
            for (int i = 0; i < segCount; i++)
            {
                int idx = isP1 ? i : (segCount - 1 - i);
                float sx = trackX + i * (segW + segGap);
                float segFill = Mathf.Clamp01(staminaRatio * segCount - idx);
                DrawSkewedRect(new Rect(sx, stamY, segW, stamH), isP1 ? -12f : 12f, new Color(0.10f, 0.11f, 0.14f, 0.92f));
                if (segFill > 0.05f)
                {
                    DrawSkewedRect(new Rect(sx, stamY, segW * segFill, stamH), isP1 ? -12f : 12f, segCol);
                }
            }

            // 3. Overlapping Tilted Orange Numeric HP Badge (left of P1 bar, right of P2 bar)
            Rect badgeRect = isP1
                ? new Rect(barX - 4f * scale, barY - badgeH * 0.24f, badgeW, badgeH)
                : new Rect(barX + barW - badgeW + 4f * scale, barY - badgeH * 0.24f, badgeW, badgeH);
            GUI.DrawTexture(badgeRect, isP1 ? _hpBadgeLeft : _hpBadgeRight, ScaleMode.StretchToFill);

            string hpStr = Mathf.Max(0, hpDisplayValue).ToString();
            int hpFontSize = Mathf.Clamp(Mathf.RoundToInt((hpStr.Length >= 4 ? 22f : 27f) * scale), 13, 36);
            Matrix4x4 prevM = GUI.matrix;
            GUIUtility.RotateAroundPivot(isP1 ? -6f : 6f, badgeRect.center);
            DrawOutlinedText(badgeRect, hpStr, hpFontSize, Color.white, true, TextAnchor.MiddleCenter, 2.2f, italic: true);
            GUI.matrix = prevM;

            // 4. Sub-row: MisBits Crown Round Win Indicators + Skewed ULT Energy Meter + Live Guard/ULT Badges
            float subY = stamY + stamH + 6f * scale;
            float subH = 24f * scale;
            float roundBoxW = 64f * scale;
            float ultBoxW = Mathf.Clamp(trackW * 0.44f, 112f * scale, 185f * scale);

            Rect roundRect = isP1
                ? new Rect(trackX - 2f * scale, subY, roundBoxW, subH)
                : new Rect(trackX + trackW - roundBoxW + 2f * scale, subY, roundBoxW, subH);
            Rect ultRect = isP1
                ? new Rect(roundRect.xMax + 8f * scale, subY + 3f * scale, ultBoxW, subH - 6f * scale)
                : new Rect(roundRect.x - 8f * scale - ultBoxW, subY + 3f * scale, ultBoxW, subH - 6f * scale);

            // Round crown starburst indicators box
            DrawRect(roundRect, HudDarkBox);
            DrawBorder(roundRect, InkBlack, 1.5f);
            bool useCrowns = _iconRoundWon != null && _iconRoundEmpty != null;
            float dSize = (useCrowns ? 22f : 13f) * scale;
            float dGap = (useCrowns ? 5f : 7f) * scale;
            float dStartX = roundRect.center.x - (dSize + dGap * 0.5f);
            for (int rIdx = 0; rIdx < 2; rIdx++)
            {
                bool won = isP1 ? (rIdx < roundsWon) : ((1 - rIdx) < roundsWon);
                float iconSz = (useCrowns && won) ? dSize * 1.18f : dSize;
                float cx = dStartX + rIdx * (dSize + dGap) + dSize * 0.5f;
                Rect dr = new Rect(cx - iconSz * 0.5f, roundRect.center.y - iconSz * 0.5f, iconSz, iconSz);
                Texture2D roundTex = useCrowns
                    ? (won ? _iconRoundWon : _iconRoundEmpty)
                    : (won ? _diamondFilled : _diamondHollow);
                GUI.DrawTexture(dr, roundTex, ScaleMode.ScaleToFit);
            }

            // Skewed ULT charge bar
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f);
            if (ultReady)
            {
                DrawSkewedRect(new Rect(ultRect.x - 3f, ultRect.y - 3f, ultRect.width + 6f, ultRect.height + 6f),
                    isP1 ? -8f : 8f, new Color(1f, 0.49f, 0f, 0.35f + 0.35f * pulse));
            }
            DrawSkewedRect(ultRect, isP1 ? -8f : 8f, HudDarkBox);

            float ultLabelW = 30f * scale;
            float ultTrackPad = 5f * scale;
            float ultBarX = isP1 ? ultRect.x + ultLabelW + 3f * scale : ultRect.x + ultTrackPad;
            float ultBarW = ultRect.width - ultLabelW - ultTrackPad - 5f * scale;
            float ultBarH = Mathf.Max(5f, ultRect.height * 0.42f);
            float ultBarY = ultRect.center.y - ultBarH * 0.5f;

            DrawSkewedRect(new Rect(ultBarX, ultBarY, ultBarW, ultBarH), isP1 ? -8f : 8f, UltTrack);
            if (ultRatio > 0.005f)
            {
                float uw = ultBarW * ultRatio;
                float ux = isP1 ? ultBarX : (ultBarX + ultBarW - uw);
                DrawSkewedRect(new Rect(ux, ultBarY, uw, ultBarH), isP1 ? -8f : 8f, ultReady ? UltGold : UltCyan);
            }

            Rect ultLblRect = isP1
                ? new Rect(ultRect.x + 3f * scale, ultRect.y, ultLabelW, ultRect.height)
                : new Rect(ultRect.xMax - ultLabelW - 3f * scale, ultRect.y, ultLabelW, ultRect.height);
            DrawBodyText(ultLblRect, "ULT", Mathf.Clamp(Mathf.RoundToInt(11.5f * scale), 9, 15),
                ultReady ? UltReadyText : new Color(0.76f, 0.84f, 0.94f, 0.95f), TextAnchor.MiddleCenter, italic: true);

            // Live MisBits HUD notification icon beside ULT meter (Shield when blocking, Alert/Burst when ULT Ready!)
            float notifSz = 30f * scale;
            float notifX = isP1 ? (ultRect.xMax + 6f * scale) : (ultRect.x - 6f * scale - notifSz);
            if (isBlocking && _iconShieldGuard != null)
            {
                Rect sr = new Rect(notifX, subY - 3f * scale, notifSz, notifSz);
                GUI.DrawTexture(sr, _iconShieldGuard, ScaleMode.ScaleToFit);
                notifX += isP1 ? (notifSz + 3f * scale) : -(notifSz + 3f * scale);
            }
            if (ultReady && _iconAlertBurst != null)
            {
                float uPop = 1f + 0.12f * pulse;
                float uSz = notifSz * uPop;
                Rect ur = new Rect(notifX + (notifSz - uSz) * 0.5f, subY - 3f * scale + (notifSz - uSz) * 0.5f, uSz, uSz);
                GUI.DrawTexture(ur, _iconAlertBurst, ScaleMode.ScaleToFit);
            }
        }

        /// <summary>
        /// Draws a hexagonal comic action button with MisBits comic sticker iconography and octagonal keycap badge.
        /// Highlights live when pressed or when Ultimate is ready.
        /// </summary>
        public static bool DrawHexActionButton(Rect r, string keyLabel, Color accentColor, bool pressed, bool glowPulse, float scale)
        {
            EnsureInit();
            bool hov = r.Contains(Event.current.mousePosition);
            float pop = (pressed || hov) ? 1.08f : 1f;
            if (glowPulse) pop += 0.05f * Mathf.Sin(Time.unscaledTime * 8f);

            Rect dr = new Rect(
                r.center.x - r.width * 0.5f * pop,
                r.center.y - r.height * 0.5f * pop,
                r.width * pop,
                r.height * pop);

            if (glowPulse)
            {
                Color prevGlow = GUI.color;
                GUI.color = new Color(1f, 0.80f, 0.13f, 0.45f + 0.3f * Mathf.Sin(Time.unscaledTime * 8f));
                GUI.DrawTexture(new Rect(dr.x - 5f * scale, dr.y - 5f * scale, dr.width + 10f * scale, dr.height + 10f * scale), _circleTex);
                GUI.color = prevGlow;
            }

            // Outer dark ink hex shell + tinted glossy hex interior
            GUI.DrawTexture(dr, _hexShell, ScaleMode.ScaleToFit);
            Color prev = GUI.color;
            GUI.color = pressed ? Color.Lerp(accentColor, Color.white, 0.35f) : accentColor;
            GUI.DrawTexture(dr, _hexFillWhite, ScaleMode.ScaleToFit);
            GUI.color = prev;

            Texture2D actionIcon = GetActionIcon(keyLabel);
            if (actionIcon != null)
            {
                bool isUlt = keyLabel == "K+L";
                float pad = dr.width * (isUlt ? 0.08f : 0.17f);
                Rect ir = new Rect(dr.x + pad, dr.y + pad - dr.height * 0.03f, dr.width - pad * 2f, dr.height - pad * 2f);
                GUI.DrawTexture(ir, actionIcon, ScaleMode.ScaleToFit);
            }
            else if (keyLabel == "K+L")
            {
                DrawOutlinedText(dr, "ULT", Mathf.RoundToInt(dr.width * .29f), Color.white, true, TextAnchor.MiddleCenter, 1.4f, italic: true);
            }
            else
            {
                GUI.DrawTexture(dr, PadIcon(keyLabel));
            }

            // MisBits-style octagonal dark keycap prompt badge
            float kbSz = dr.width * (keyLabel == "K+L" ? .46f : .39f);
            Rect kbRect = new Rect(dr.xMax - kbSz * 0.88f, dr.yMax - kbSz * 0.86f, kbSz, kbSz);
            if (_iconKeycapBadge != null)
            {
                GUI.DrawTexture(kbRect, _iconKeycapBadge, ScaleMode.ScaleToFit);
            }
            else
            {
                GUI.color = new Color(0.03f, 0.03f, 0.06f, 0.96f);
                GUI.DrawTexture(kbRect, _circleTex);
                GUI.color = prev;
            }
            DrawBodyText(kbRect, keyLabel, Mathf.RoundToInt(dr.width * (keyLabel == "K+L" ? .155f : .20f)),
                pressed ? AccentYellow : Color.white, TextAnchor.MiddleCenter, italic: true);

            return GUI.RepeatButton(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>
        /// Draws a skewed solid rectangle using GUI.matrix shear so bars have razor-sharp arcade slant edges!
        /// </summary>
        public static void DrawSkewedRect(Rect r, float skewDeg, Color col)
        {
            EnsureInit();
            Matrix4x4 prev = GUI.matrix;
            ApplyHorizontalSkew(r.center, skewDeg);
            DrawRect(r, col);
            GUI.matrix = prev;
        }

        public static void DrawSkewedTexturedRect(Rect r, float skewDeg, Texture2D tex, Rect texCoords)
        {
            EnsureInit();
            Matrix4x4 prev = GUI.matrix;
            ApplyHorizontalSkew(r.center, skewDeg);
            GUI.DrawTextureWithTexCoords(r, tex, texCoords, true);
            GUI.matrix = prev;
        }

        public static void ApplyHorizontalSkew(Vector2 pivot, float skewDeg)
        {
            float shX = Mathf.Tan(skewDeg * Mathf.Deg2Rad);
            Matrix4x4 toOrigin = Matrix4x4.Translate(new Vector3(-pivot.x, -pivot.y, 0f));
            Matrix4x4 shear = Matrix4x4.identity;
            shear.m01 = shX;
            Matrix4x4 fromOrigin = Matrix4x4.Translate(new Vector3(pivot.x, pivot.y, 0f));
            GUI.matrix = GUI.matrix * fromOrigin * shear * toOrigin;
        }

        // =========================================================================
        // PROCEDURAL ANTI-ALIASED TEXTURE GENERATORS
        // =========================================================================

        private static Texture2D MakeSolid(Color c)
        {
            var t = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }

        private static Texture2D BuildHorizontalGrad3(int w, Color c0, Color c1, Color c2)
        {
            var tex = new Texture2D(w, 2, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int x = 0; x < w; x++)
            {
                float t = x / (float)(w - 1);
                Color c = t < 0.55f ? Color.Lerp(c0, c1, t / 0.55f) : Color.Lerp(c1, c2, (t - 0.55f) / 0.45f);
                tex.SetPixel(x, 0, c);
                tex.SetPixel(x, 1, c);
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildSkewedButtonTex(int w, int h, bool hot, bool orangeVariant)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            // Skewed parallelogram with 4px drop shadow right/bottom and 3.5px ink border
            Vector2[] outerPoly =
            {
                new Vector2(0.055f * w, 0.94f * h),
                new Vector2(0.975f * w, 0.96f * h),
                new Vector2(0.935f * w, 0.14f * h),
                new Vector2(0.015f * w, 0.12f * h)
            };
            Vector2[] shadowPoly = OffsetPoly(outerPoly, 4.5f, -5.0f);
            Vector2[] innerPoly =
            {
                new Vector2(0.072f * w, 0.87f * h),
                new Vector2(0.955f * w, 0.89f * h),
                new Vector2(0.918f * w, 0.21f * h),
                new Vector2(0.035f * w, 0.19f * h)
            };

            Color[] pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float dShadow = SignedDistPoly(p, shadowPoly);
                    float dOuter = SignedDistPoly(p, outerPoly);
                    float dInner = SignedDistPoly(p, innerPoly);

                    Color col = Color.clear;
                    if (dShadow < 1.2f)
                    {
                        float a = Mathf.Clamp01(0.5f - dShadow * 0.7f);
                        col = new Color(0.02f, 0.02f, 0.025f, a * 0.92f);
                    }
                    if (dOuter < 1.2f)
                    {
                        float a = Mathf.Clamp01(0.5f - dOuter * 0.8f);
                        col = BlendOver(col, new Color(InkBlack.r, InkBlack.g, InkBlack.b, a));
                    }
                    if (dInner < 1.2f)
                    {
                        float a = Mathf.Clamp01(0.5f - dInner * 0.85f);
                        Color fill;
                        if (hot)
                        {
                            float g = Mathf.Clamp01((x / (float)w) * 0.92f + (1f - y / (float)h) * 0.18f);
                            fill = g < 0.65f ? Color.Lerp(HotYellow, HotOrange, g / 0.65f) : Color.Lerp(HotOrange, HotRedOrange, (g - 0.65f) / 0.35f);
                        }
                        else if (orangeVariant)
                        {
                            fill = Color.Lerp(P2Orange, AccentOrange, x / (float)w);
                        }
                        else
                        {
                            fill = ButtonDark;
                            // Subtle bottom inner rim highlight (#ffffff20)
                            if (dInner > -4.5f && y < h * 0.32f)
                            {
                                fill = Color.Lerp(fill, Color.white, 0.11f);
                            }
                        }
                        fill.a = a;
                        col = BlendOver(col, fill);
                    }
                    pixels[y * w + x] = col;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildSpeechBubbleTex(int w, int h, bool hot)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            // CSS polygon(0 6%, 95% 0, 100% 75%, 91% 83%, 86% 100%, 82% 85%, 2% 89%) -> flipped Y for Unity Texture2D (y=0 bottom)
            Vector2[] outer =
            {
                new Vector2(0.00f * w, 0.94f * h),
                new Vector2(0.95f * w, 1.00f * h),
                new Vector2(1.00f * w, 0.25f * h),
                new Vector2(0.91f * w, 0.17f * h),
                new Vector2(0.86f * w, 0.00f * h),
                new Vector2(0.82f * w, 0.15f * h),
                new Vector2(0.02f * w, 0.11f * h)
            };
            Vector2[] inner =
            {
                new Vector2(0.022f * w, 0.88f * h),
                new Vector2(0.932f * w, 0.94f * h),
                new Vector2(0.976f * w, 0.30f * h),
                new Vector2(0.892f * w, 0.23f * h),
                new Vector2(0.858f * w, 0.11f * h),
                new Vector2(0.832f * w, 0.22f * h),
                new Vector2(0.042f * w, 0.18f * h)
            };

            Color[] pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float dOut = SignedDistPoly(p, outer);
                    float dIn = SignedDistPoly(p, inner);
                    Color col = Color.clear;
                    if (dOut < 1.2f)
                    {
                        float a = Mathf.Clamp01(0.5f - dOut * 0.8f);
                        col = new Color(0.03f, 0.03f, 0.06f, a);
                    }
                    if (dIn < 1.2f)
                    {
                        float a = Mathf.Clamp01(0.5f - dIn * 0.85f);
                        Color fill;
                        if (hot)
                        {
                            float g = Mathf.Clamp01((x / (float)w) * 0.90f + (1f - y / (float)h) * 0.20f);
                            fill = g < 0.65f ? Color.Lerp(HotYellow, HotOrange, g / 0.65f) : Color.Lerp(HotOrange, HotRedOrange, (g - 0.65f) / 0.35f);
                        }
                        else
                        {
                            fill = Hex(0xFEFAFF);
                        }
                        fill.a = a;
                        col = BlendOver(col, fill);
                    }
                    pixels[y * w + x] = col;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildChamferPauseTex(int w, int h, bool yellow)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            // polygon(17% 0, 100% 0, 93% 83%, 78% 100%, 0 100%, 5% 17%)
            Vector2[] poly =
            {
                new Vector2(0.17f * w, 0.98f * h),
                new Vector2(0.98f * w, 0.98f * h),
                new Vector2(0.92f * w, 0.18f * h),
                new Vector2(0.77f * w, 0.02f * h),
                new Vector2(0.02f * w, 0.02f * h),
                new Vector2(0.06f * w, 0.82f * h)
            };

            Color[] pixels = new Color[w * h];
            Color baseCol = yellow ? PatriotGold : Hex(0x100F19);
            Color rimCol = yellow ? InkBlack : new Color(1f, 1f, 1f, 0.28f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float d = SignedDistPoly(new Vector2(x + 0.5f, y + 0.5f), poly);
                    if (d < 1.2f)
                    {
                        float a = Mathf.Clamp01(0.5f - d * 0.85f);
                        Color c = d > -3.5f ? Color.Lerp(baseCol, rimCol, 0.75f) : baseCol;
                        c.a = a;
                        pixels[y * w + x] = c;
                    }
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildTimerRingTex(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float half = (size - 1) * 0.5f;
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    Color col = Color.clear;
                    if (r <= 0.98f)
                    {
                        float edgeA = Mathf.Clamp01((0.98f - r) / 0.04f);
                        if (r < 0.72f)
                            col = Hex(0x101010);
                        else if (r < 0.77f)
                            col = Color.Lerp(Hex(0x101010), Hex(0xFF8B00), (r - 0.72f) / 0.05f);
                        else if (r < 0.88f)
                            col = Color.Lerp(Hex(0xFF8B00), Hex(0xFFCC00), (r - 0.77f) / 0.11f);
                        else
                            col = InkBlack;
                        col.a = edgeA;
                    }
                    pixels[y * size + x] = col;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildHpBadgeTex(int w, int h, bool mirrorRight)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;

            // Tilted comic trapezoid badge (-6deg for P1, +6deg for P2)
            Vector2[] outer = mirrorRight
                ? new[]
                {
                    new Vector2(0.04f * w, 0.96f * h),
                    new Vector2(0.92f * w, 0.86f * h),
                    new Vector2(0.98f * w, 0.06f * h),
                    new Vector2(0.10f * w, 0.16f * h)
                }
                : new[]
                {
                    new Vector2(0.08f * w, 0.86f * h),
                    new Vector2(0.96f * w, 0.96f * h),
                    new Vector2(0.90f * w, 0.16f * h),
                    new Vector2(0.02f * w, 0.06f * h)
                };

            Vector2[] inner = mirrorRight
                ? new[]
                {
                    new Vector2(0.10f * w, 0.88f * h),
                    new Vector2(0.87f * w, 0.79f * h),
                    new Vector2(0.92f * w, 0.14f * h),
                    new Vector2(0.15f * w, 0.23f * h)
                }
                : new[]
                {
                    new Vector2(0.13f * w, 0.79f * h),
                    new Vector2(0.90f * w, 0.88f * h),
                    new Vector2(0.85f * w, 0.23f * h),
                    new Vector2(0.08f * w, 0.14f * h)
                };

            Color[] pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float dOut = SignedDistPoly(p, outer);
                    float dIn = SignedDistPoly(p, inner);
                    Color col = Color.clear;
                    if (dOut < 1.2f)
                    {
                        col = new Color(InkBlack.r, InkBlack.g, InkBlack.b, Mathf.Clamp01(0.5f - dOut * 0.85f));
                    }
                    if (dIn < 1.2f)
                    {
                        float g = Mathf.Clamp01((x / (float)w) * 0.55f + (1f - y / (float)h) * 0.55f);
                        Color fill = Color.Lerp(Hex(0xFFAB00), Hex(0xFF4200), g);
                        fill.a = Mathf.Clamp01(0.5f - dIn * 0.85f);
                        col = BlendOver(col, fill);
                    }
                    pixels[y * w + x] = col;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildPedestalTex(int w, int h, Color rimColor)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float cx = (w - 1) * 0.5f;
            float cy = (h - 1) * 0.5f;
            Color core = Hex(0x12131C);
            Color[] pixels = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = (x - cx) / (cx * 0.94f);
                    float ny = (y - cy) / (cy * 0.88f);
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    Color col = Color.clear;
                    if (r < 1.06f)
                    {
                        if (r < 0.72f)
                        {
                            col = new Color(core.r, core.g, core.b, 0.94f);
                        }
                        else if (r < 0.86f)
                        {
                            float t = (r - 0.72f) / 0.14f;
                            col = Color.Lerp(core, rimColor, t);
                            col.a = 0.98f;
                        }
                        else if (r < 0.95f)
                        {
                            float t = (r - 0.86f) / 0.09f;
                            col = Color.Lerp(rimColor, Color.white, t * 0.88f);
                            col.a = 1f;
                        }
                        else
                        {
                            float glowA = Mathf.Clamp01((1.06f - r) / 0.11f);
                            col = new Color(rimColor.r, rimColor.g, rimColor.b, glowA * 0.65f);
                        }
                    }
                    pixels[y * w + x] = col;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildDiagonalTabTex(int w, int h, Color fillCol)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            // polygon(0 0, 89% 0, 100% 100%, 0 100%)
            Vector2[] poly =
            {
                new Vector2(0f, h),
                new Vector2(0.89f * w, h),
                new Vector2(w, 0f),
                new Vector2(0f, 0f)
            };
            Color[] pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float d = SignedDistPoly(new Vector2(x + 0.5f, y + 0.5f), poly);
                    if (d < 1.2f)
                    {
                        Color c = fillCol;
                        c.a = Mathf.Clamp01(0.5f - d * 0.85f);
                        pixels[y * w + x] = c;
                    }
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // Rasterize once per symbol. Texture coordinates have positive Y pointing up.
        private static readonly Dictionary<string, Texture2D> PadIcons = new Dictionary<string, Texture2D>();

        private static Texture2D PadIcon(string key)
        {
            if (PadIcons.TryGetValue(key, out var cached) && cached != null) return cached;
            const int size = 128;
            int count = key == "K" ? 10 : key == "J" ? 8 : key == "L" ? 4 : 3;
            float start = key == "A" ? Mathf.PI : key == "D" ? 0f : Mathf.PI / 2;
            var points = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                float angle = start + i * 2f * Mathf.PI / count;
                float radius = count > 4 && i % 2 == 1 ? .105f : .229f;
                points[i] = size * (new Vector2(.48f, .52f) + radius * new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
            }
            var pixels = new Color32[size * size];
            for (int y = 24; y < 104; y++)
            for (int x = 24; x < 104; x++)
            {
                float d = SignedDistPoly(new Vector2(x + .5f, y + .5f), points);
                float v = Mathf.Clamp01(.5f - d);
                pixels[y * size + x] = new Color(v, v, v, Mathf.Clamp01(4f - d));
            }
            var icon = new Texture2D(size, size, TextureFormat.RGBA32, true)
            {
                wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear,
                hideFlags = HideFlags.HideAndDontSave
            };
            icon.SetPixels32(pixels);
            icon.Apply(true, true);
            return PadIcons[key] = icon;
        }

        private static void BuildHexTextures(int size, out Texture2D shellTex, out Texture2D fillTex)
        {
            shellTex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            fillTex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            shellTex.wrapMode = TextureWrapMode.Clamp;
            fillTex.wrapMode = TextureWrapMode.Clamp;

            // polygon(8% 14%, 65% 0, 98% 28%, 90% 84%, 40% 100%, 0 70%) -> flipped Y
            Vector2[] outer =
            {
                new Vector2(0.08f * size, 0.86f * size),
                new Vector2(0.65f * size, 1.00f * size),
                new Vector2(0.98f * size, 0.72f * size),
                new Vector2(0.90f * size, 0.16f * size),
                new Vector2(0.40f * size, 0.00f * size),
                new Vector2(0.00f * size, 0.30f * size)
            };

            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            Vector2[] inner = new Vector2[outer.Length];
            for (int i = 0; i < outer.Length; i++)
            {
                inner[i] = Vector2.Lerp(center, outer[i], 0.82f);
            }

            Color[] sPix = new Color[size * size];
            Color[] fPix = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float dOut = SignedDistPoly(p, outer);
                    float dIn = SignedDistPoly(p, inner);
                    if (dOut < 1.2f)
                    {
                        sPix[y * size + x] = new Color(0.03f, 0.03f, 0.065f, Mathf.Clamp01(0.5f - dOut * 0.85f));
                    }
                    if (dIn < 1.2f)
                    {
                        float a = Mathf.Clamp01(0.5f - dIn * 0.85f);
                        // Glossy diagonal comic highlight
                        float sheen = Mathf.Clamp01(((size - x) * 0.45f + y * 0.65f) / size);
                        float v = sheen > 0.58f ? 1.15f : Mathf.Lerp(0.82f, 1.0f, sheen / 0.58f);
                        fPix[y * size + x] = new Color(Mathf.Min(1f, v), Mathf.Min(1f, v), Mathf.Min(1f, v), a);
                    }
                }
            }
            shellTex.SetPixels(sPix);
            shellTex.Apply();
            fillTex.SetPixels(fPix);
            fillTex.Apply();
        }

        private static Texture2D BuildCircleTex(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((1f - r) / 0.08f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildDiamondTex(int size, bool filled, Color col)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = (Mathf.Abs(x - half) + Mathf.Abs(y - half)) / half;
                    Color c = Color.clear;
                    if (d <= 0.92f)
                    {
                        float a = Mathf.Clamp01((0.92f - d) / 0.12f);
                        if (filled)
                        {
                            c = new Color(col.r, col.g, col.b, a);
                        }
                        else if (d >= 0.58f)
                        {
                            float innerA = Mathf.Clamp01((d - 0.58f) / 0.12f);
                            c = new Color(col.r, col.g, col.b, a * innerA);
                        }
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildSpeedLinesTex(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = (size - 1) * 0.5f;
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float spoke = Mathf.Abs(Mathf.Sin(ang * 24f));
                    float sharp = Mathf.Pow(spoke, 14f);
                    float radialMask = Mathf.SmoothStep(0.32f, 0.95f, r);
                    float a = sharp * radialMask * 0.72f;
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildScanlineTex()
        {
            var tex = new Texture2D(2, 4, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Point;
            for (int y = 0; y < 4; y++)
            {
                Color c = y == 0 ? new Color(0f, 0f, 0f, 0.24f) : Color.clear;
                tex.SetPixel(0, y, c);
                tex.SetPixel(1, y, c);
            }
            tex.Apply();
            return tex;
        }

        private static Vector2[] OffsetPoly(Vector2[] poly, float ox, float oy)
        {
            var res = new Vector2[poly.Length];
            for (int i = 0; i < poly.Length; i++) res[i] = new Vector2(poly[i].x + ox, poly[i].y + oy);
            return res;
        }

        private static float SignedDistPoly(Vector2 p, Vector2[] poly)
        {
            float minDistSq = float.MaxValue;
            bool inside = false;
            int n = poly.Length;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                Vector2 a = poly[j];
                Vector2 b = poly[i];
                if (((b.y > p.y) != (a.y > p.y)) &&
                    (p.x < (a.x - b.x) * (p.y - b.y) / ((a.y - b.y) + 1e-6f) + b.x))
                {
                    inside = !inside;
                }
                Vector2 e = b - a;
                Vector2 w = p - a;
                float t = Mathf.Clamp01(Vector2.Dot(w, e) / (Vector2.Dot(e, e) + 1e-6f));
                Vector2 proj = a + e * t;
                float dSq = (p - proj).sqrMagnitude;
                if (dSq < minDistSq) minDistSq = dSq;
            }
            float dist = Mathf.Sqrt(minDistSq);
            return inside ? -dist : dist;
        }

        private static Color BlendOver(Color dst, Color src)
        {
            float outA = src.a + dst.a * (1f - src.a);
            if (outA < 0.0001f) return Color.clear;
            return new Color(
                (src.r * src.a + dst.r * dst.a * (1f - src.a)) / outA,
                (src.g * src.a + dst.g * dst.a * (1f - src.a)) / outA,
                (src.b * src.a + dst.b * dst.a * (1f - src.a)) / outA,
                outA);
        }
    }
}
