using UnityEngine;
using FightingGame.Netcode;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public enum PauseMenuAction
    {
        None = 0,
        Resume = 1,
        RestartMatch = 2,
        CharacterSelect = 3,
        ReturnToMainMenu = 4,
        ArenaSelect = 5
    }

    public enum PauseSubPage
    {
        Main = 0,
        CommandList = 1,
        ControllerSettings = 2,
        Configuration = 3,
        WebJoystick = 4
    }

    /// <summary>
    /// Fight-to-Conquer-style Pause Menu ("JEDA") with dim violet-black veil (#09061bcc),
    /// bold orange comic display heading, and stacked white/hot-gradient comic speech-bubble buttons.
    /// Also includes dark orange-accented sub-pages for Command List, Controls, and Configuration.
    /// </summary>
    public class PauseMenuUI
    {
        private static readonly string[] MenuLabels =
        {
            "LANJUT",
            "ULANG DUEL",
            "PILIH PETARUNG",
            "PILIH ARENA",
            "JOYSTICK HP (QR)",
            "CARA MAIN",
            "PENGATURAN",
            "LAYAR UTAMA"
        };

        public PauseSubPage CurrentPage { get; private set; } = PauseSubPage.Main;
        public int SelectedIndex { get; private set; } = 0; // Defaults to "LANJUT" matching reference

        private int _configFocusRow;
        private Vector2 _lastMousePos = new Vector2(-999f, -999f);

        public void Open(int defaultSelection = 0)
        {
            CurrentPage = PauseSubPage.Main;
            // Keep backwards compatibility if caller passes legacy 6 -> map to 0 ("LANJUT")
            if (defaultSelection == 6) defaultSelection = 0;
            SelectedIndex = Mathf.Clamp(defaultSelection, 0, MenuLabels.Length - 1);
            _configFocusRow = 0;
        }

        public void SetPage(PauseSubPage page)
        {
            CurrentPage = page;
        }

        public void SetSelectedIndex(int idx)
        {
            SelectedIndex = Mathf.Clamp(idx, 0, MenuLabels.Length - 1);
        }

        public PauseMenuAction UpdateWebInput(ref int cpuDiffIndex, ref bool showHitboxes, ref bool destructionEnabled)
        {
            WebMenuInput.SampleOncePerFrame();
            MenuPlayerPulse web = WebMenuInput.Any;

            if (CurrentPage == PauseSubPage.WebJoystick)
            {
                // Keep joystick/buttons free inside QR modal so players can test live input strip
                return PauseMenuAction.None;
            }

            if (CurrentPage == PauseSubPage.Main)
            {
                if (web.Up)
                {
                    SelectedIndex = (SelectedIndex - 1 + MenuLabels.Length) % MenuLabels.Length;
                }
                else if (web.Down)
                {
                    SelectedIndex = (SelectedIndex + 1) % MenuLabels.Length;
                }
                else if (web.Confirm)
                {
                    return ActivateMenuItem(SelectedIndex);
                }
                else if (web.Cancel)
                {
                    return PauseMenuAction.Resume;
                }
            }
            else if (CurrentPage == PauseSubPage.Configuration)
            {
                if (web.Up) _configFocusRow = (_configFocusRow + 3) % 4;
                else if (web.Down) _configFocusRow = (_configFocusRow + 1) % 4;
                else if (web.Left) ApplyConfigDelta(_configFocusRow, -1, ref cpuDiffIndex, ref showHitboxes, ref destructionEnabled);
                else if (web.Right) ApplyConfigDelta(_configFocusRow, 1, ref cpuDiffIndex, ref showHitboxes, ref destructionEnabled);
                else if (web.Cancel) CurrentPage = PauseSubPage.Main;
            }
            else
            {
                if (web.Confirm || web.Cancel)
                {
                    CurrentPage = PauseSubPage.Main;
                }
            }

            return PauseMenuAction.None;
        }

        public PauseMenuAction Draw(
            in FightGameState state,
            FightSessionMode mode,
            ref int cpuDiffIndex,
            ref bool showHitboxes,
            ref bool destructionEnabled)
        {
            ArcadeStyleUI.EnsureInit();
            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);

            PauseMenuAction action = HandleKeyboardNavigation(ref cpuDiffIndex, ref showHitboxes, ref destructionEnabled);

            // 1. Fullscreen dim overlay (#09061bcc) keeping the frozen arena & dimmed HUD visible behind
            ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), ArcadeStyleUI.OverlayDim);

            // Top-right yellow active Pause button (clicking resumes!)
            float pSz = Mathf.Clamp(44f * scale, 32f, 54f);
            if (ArcadeStyleUI.DrawChamferPauseButton(new Rect(w - pSz - 16f * scale, 12f * scale, pSz, pSz), isPaused: true))
            {
                return PauseMenuAction.Resume;
            }

            if (CurrentPage == PauseSubPage.Main)
            {
                PauseMenuAction clickAct = DrawMainPauseOverlay(w, h, scale, mode == FightSessionMode.GGPOOnline);
                if (clickAct != PauseMenuAction.None) action = clickAct;
            }
            else if (CurrentPage == PauseSubPage.CommandList || CurrentPage == PauseSubPage.ControllerSettings)
            {
                DrawCommandListSubPanel(w, h, scale, in state);
            }
            else if (CurrentPage == PauseSubPage.Configuration)
            {
                DrawConfigurationSubPanel(w, h, scale, ref cpuDiffIndex, ref showHitboxes, ref destructionEnabled);
            }
            else if (CurrentPage == PauseSubPage.WebJoystick)
            {
                if (WebJoystickOverlayUI.DrawModal(w, h, scale, useSpeechBubbleBack: true, drawDimBackdrop: false))
                {
                    CurrentPage = PauseSubPage.Main;
                }
            }

            return action;
        }

        private PauseMenuAction HandleKeyboardNavigation(ref int cpuDiffIndex, ref bool showHitboxes, ref bool destructionEnabled)
        {
            Event ev = Event.current;
            if (ev == null || ev.type != EventType.KeyDown) return PauseMenuAction.None;

            if (CurrentPage == PauseSubPage.Main)
            {
                if (ev.keyCode == KeyCode.UpArrow || ev.keyCode == KeyCode.W)
                {
                    SelectedIndex = (SelectedIndex - 1 + MenuLabels.Length) % MenuLabels.Length;
                    ev.Use();
                }
                else if (ev.keyCode == KeyCode.DownArrow || ev.keyCode == KeyCode.S)
                {
                    SelectedIndex = (SelectedIndex + 1) % MenuLabels.Length;
                    ev.Use();
                }
                else if (ev.keyCode == KeyCode.Return || ev.keyCode == KeyCode.KeypadEnter || ev.keyCode == KeyCode.Space)
                {
                    ev.Use();
                    return ActivateMenuItem(SelectedIndex);
                }
                else if (ev.keyCode == KeyCode.Escape || ev.keyCode == KeyCode.Backspace)
                {
                    ev.Use();
                    return PauseMenuAction.Resume;
                }
            }
            else
            {
                if (ev.keyCode == KeyCode.Escape || ev.keyCode == KeyCode.Backspace)
                {
                    CurrentPage = PauseSubPage.Main;
                    ev.Use();
                }
                else if (CurrentPage == PauseSubPage.Configuration)
                {
                    if (ev.keyCode == KeyCode.UpArrow || ev.keyCode == KeyCode.W)
                    {
                        _configFocusRow = (_configFocusRow + 3) % 4;
                        ev.Use();
                    }
                    else if (ev.keyCode == KeyCode.DownArrow || ev.keyCode == KeyCode.S)
                    {
                        _configFocusRow = (_configFocusRow + 1) % 4;
                        ev.Use();
                    }
                    else if (ev.keyCode == KeyCode.LeftArrow || ev.keyCode == KeyCode.A ||
                             ev.keyCode == KeyCode.RightArrow || ev.keyCode == KeyCode.D)
                    {
                        int dir = (ev.keyCode == KeyCode.RightArrow || ev.keyCode == KeyCode.D) ? 1 : -1;
                        ApplyConfigDelta(_configFocusRow, dir, ref cpuDiffIndex, ref showHitboxes, ref destructionEnabled);
                        ev.Use();
                    }
                }
            }

            return PauseMenuAction.None;
        }

        private void ApplyConfigDelta(int row, int dir, ref int cpuDiffIndex, ref bool showHitboxes, ref bool destructionEnabled)
        {
            if (row == 0)
            {
                AudioListener.volume = Mathf.Clamp01(Mathf.Round((AudioListener.volume + dir * 0.1f) * 10f) / 10f);
            }
            else if (row == 1)
            {
                cpuDiffIndex = (cpuDiffIndex + dir + 3) % 3;
            }
            else if (row == 2)
            {
                showHitboxes = !showHitboxes;
            }
            else if (row == 3)
            {
                destructionEnabled = !destructionEnabled;
            }
        }

        private PauseMenuAction ActivateMenuItem(int index)
        {
            switch (index)
            {
                case 0: return PauseMenuAction.Resume;
                case 1: return PauseMenuAction.RestartMatch;
                case 2: return PauseMenuAction.CharacterSelect;
                case 3: return PauseMenuAction.ArenaSelect;
                case 4: CurrentPage = PauseSubPage.WebJoystick; return PauseMenuAction.None;
                case 5: CurrentPage = PauseSubPage.CommandList; return PauseMenuAction.None;
                case 6: CurrentPage = PauseSubPage.Configuration; _configFocusRow = 0; return PauseMenuAction.None;
                case 7: return PauseMenuAction.ReturnToMainMenu;
                default: return PauseMenuAction.None;
            }
        }

        private PauseMenuAction DrawMainPauseOverlay(float w, float h, float scale, bool isOnline)
        {
            // Big orange comic "JEDA" heading matching step_26.png!
            float titleH = Mathf.Clamp(76f * scale, 48f, 94f);
            float btnW = Mathf.Clamp(340f * scale, 230f, 410f);
            float btnH = Mathf.Clamp(49f * scale, 34f, 58f);
            float gap = Mathf.Clamp(8f * scale, 5f, 12f);

            float stackH = MenuLabels.Length * btnH + (MenuLabels.Length - 1) * gap;
            float totalH = titleH + 10f * scale + stackH;
            float topY = Mathf.Max(h * 0.08f, (h - totalH) * 0.5f);

            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, topY, w, titleH),
                "JEDA",
                Mathf.Clamp(Mathf.RoundToInt(74f * scale), 44, 92),
                -4.5f,
                ArcadeStyleUI.ComicOrange,
                strokePx: 4.8f * scale,
                hotDropShadow: true);

            if (isOnline)
            {
                ArcadeStyleUI.DrawBodyText(
                    new Rect(0, topY + titleH - 4f * scale, w, 20f * scale),
                    "ONLINE P2P: PERTANDINGAN TETAP BERJALAN",
                    Mathf.Clamp(Mathf.RoundToInt(13f * scale), 10, 16),
                    ArcadeStyleUI.AccentYellow,
                    TextAnchor.MiddleCenter);
            }

            float startY = topY + titleH + (isOnline ? 20f : 12f) * scale;
            float startX = (w - btnW) * 0.5f;
            PauseMenuAction clicked = PauseMenuAction.None;

            Vector2 mousePos = Event.current.mousePosition;
            bool mouseMoved = (mousePos - _lastMousePos).sqrMagnitude > 1.5f;
            if (mouseMoved && Event.current.type == EventType.Repaint)
            {
                _lastMousePos = mousePos;
            }

            for (int i = 0; i < MenuLabels.Length; i++)
            {
                Rect row = new Rect(startX, startY + i * (btnH + gap), btnW, btnH);
                if (mouseMoved && row.Contains(mousePos) && Event.current.type == EventType.Repaint)
                {
                    SelectedIndex = i;
                }

                bool selected = i == SelectedIndex;
                if (ArcadeStyleUI.DrawSpeechBubbleButton(row, MenuLabels[i], selected, scale))
                {
                    SelectedIndex = i;
                    clicked = ActivateMenuItem(i);
                }
            }

            return clicked;
        }

        private void DrawCommandListSubPanel(float w, float h, float scale, in FightGameState state)
        {
            ref readonly var p1 = ref FighterRoster.Get(state.P1.CharacterId);
            ref readonly var p2 = ref FighterRoster.Get(state.P2.CharacterId);

            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, h * 0.09f, w, 68f * scale),
                "CARA MAIN",
                Mathf.Clamp(Mathf.RoundToInt(58f * scale), 34, 72),
                -3.5f,
                ArcadeStyleUI.ComicOrange,
                strokePx: 4.2f * scale);

            float cardW = Mathf.Min(820f * scale, w - 48f * scale);
            float cardH = Mathf.Min(400f * scale, h * 0.58f);
            Rect card = new Rect((w - cardW) * 0.5f, h * 0.22f, cardW, cardH);
            ArcadeStyleUI.DrawAccentCard(card, scale);

            float padX = 32f * scale;
            float y = card.y + 18f * scale;
            int hdrFs = Mathf.Clamp(Mathf.RoundToInt(17f * scale), 12, 22);
            int rowFs = Mathf.Clamp(Mathf.RoundToInt(16f * scale), 11, 20);

            ArcadeStyleUI.DrawBodyText(new Rect(card.x + padX, y, card.width - padX * 2f, 24f * scale),
                $"{p1.Name}  VS  {p2.Name}   ·   Cancel Chain: Light → Heavy → Special → Ultimate",
                hdrFs, Color.white, TextAnchor.MiddleCenter);
            y += 32f * scale;

            float p2W = 145f * scale;
            float p1W = 145f * scale;
            float p2X = card.xMax - padX - p2W;
            float p1X = p2X - p1W;
            float actW = p1X - (card.x + padX) - 10f * scale;

            ArcadeStyleUI.DrawBodyText(new Rect(p1X, y, p1W, 22f * scale), "P1", hdrFs, Color.white, TextAnchor.MiddleCenter);
            ArcadeStyleUI.DrawBodyText(new Rect(p2X, y, p2W, 22f * scale), "P2", hdrFs, Color.white, TextAnchor.MiddleCenter);
            y += 26f * scale;

            string[,] rows =
            {
                { "Gerak / Lompat / Jongkok", "W A S D", "Panah" },
                { "Serangan Cepat (Light)", "J", "Num1 / U" },
                { "Tendangan Berat / Sapu Bawah", "K  /  S + K", "Num2 / I" },
                { "Jurus Spesial / Uppercut", "L  /  W + L", "Num3 / O" },
                { "ULTIMATE SUPER ART (100%)", "K + L", "I + O" },
                { "Blok / Tahan Serangan", "Tahan Mundur", "Tahan Mundur" },
                { "Taunt (+40 ULT)", "T", "P" }
            };

            float rowH = Mathf.Clamp((cardH - 110f * scale) / rows.GetLength(0), 22f * scale, 34f * scale);
            for (int i = 0; i < rows.GetLength(0); i++)
            {
                float ry = y + i * rowH;
                ArcadeStyleUI.DrawBodyText(new Rect(card.x + padX, ry, actW, rowH), rows[i, 0], rowFs, ArcadeStyleUI.KeyYellow, TextAnchor.MiddleLeft);
                ArcadeStyleUI.DrawBodyText(new Rect(p1X, ry, p1W, rowH), rows[i, 1], rowFs, Color.white, TextAnchor.MiddleCenter);
                ArcadeStyleUI.DrawBodyText(new Rect(p2X, ry, p2W, rowH), rows[i, 2], rowFs, Color.white, TextAnchor.MiddleCenter);
            }

            float bw = Mathf.Clamp(260f * scale, 180f, 320f);
            float bh = Mathf.Clamp(54f * scale, 38f, 62f);
            if (ArcadeStyleUI.DrawSpeechBubbleButton(new Rect((w - bw) * 0.5f, card.yMax + 18f * scale, bw, bh), "KEMBALI (ESC)", true, scale))
            {
                CurrentPage = PauseSubPage.Main;
            }
        }

        private void DrawConfigurationSubPanel(float w, float h, float scale, ref int cpuDiffIndex, ref bool showHitboxes, ref bool destructionEnabled)
        {
            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, h * 0.09f, w, 68f * scale),
                "PENGATURAN",
                Mathf.Clamp(Mathf.RoundToInt(58f * scale), 34, 72),
                -3.5f,
                ArcadeStyleUI.ComicOrange,
                strokePx: 4.2f * scale);

            float cardW = Mathf.Min(680f * scale, w - 48f * scale);
            float cardH = Mathf.Min(310f * scale, h * 0.50f);
            Rect card = new Rect((w - cardW) * 0.5f, h * 0.23f, cardW, cardH);
            ArcadeStyleUI.DrawAccentCard(card, scale);

            float pad = 28f * scale;
            float rowH = (cardH - pad * 1.4f) / 4f;
            float rowW = cardW - pad * 2f;
            int lblFs = Mathf.Clamp(Mathf.RoundToInt(17f * scale), 12, 22);

            // Row 0: Master Volume
            Rect r0 = new Rect(card.x + pad, card.y + pad * 0.7f, rowW, rowH - 8f * scale);
            DrawConfigRow(r0, _configFocusRow == 0);
            ArcadeStyleUI.DrawBodyText(new Rect(r0.x + 12f * scale, r0.y, 210f * scale, r0.height), "Volume Master", lblFs, ArcadeStyleUI.KeyYellow, TextAnchor.MiddleLeft);
            int volPct = Mathf.RoundToInt(AudioListener.volume * 100f);
            if (ArcadeStyleUI.DrawSkewedButton(new Rect(r0.xMax - 244f * scale, r0.y + 8f * scale, 42f * scale, r0.height - 16f * scale), "-", false, scale, customFontSize: lblFs))
            {
                _configFocusRow = 0;
                AudioListener.volume = Mathf.Clamp01(Mathf.Round((AudioListener.volume - 0.1f) * 10f) / 10f);
            }
            Rect track = new Rect(r0.xMax - 194f * scale, r0.y + 13f * scale, 136f * scale, r0.height - 26f * scale);
            ArcadeStyleUI.DrawRect(track, ArcadeStyleUI.HpTrack);
            ArcadeStyleUI.DrawRect(new Rect(track.x, track.y, track.width * AudioListener.volume, track.height), ArcadeStyleUI.AccentOrange);
            ArcadeStyleUI.DrawBorder(track, ArcadeStyleUI.InkBlack, 1.5f);
            ArcadeStyleUI.DrawBodyText(track, $"{volPct}%", Mathf.Clamp(Mathf.RoundToInt(13f * scale), 10, 17), Color.white, TextAnchor.MiddleCenter);
            if (ArcadeStyleUI.DrawSkewedButton(new Rect(r0.xMax - 50f * scale, r0.y + 8f * scale, 42f * scale, r0.height - 16f * scale), "+", false, scale, customFontSize: lblFs))
            {
                _configFocusRow = 0;
                AudioListener.volume = Mathf.Clamp01(Mathf.Round((AudioListener.volume + 0.1f) * 10f) / 10f);
            }

            // Row 1: CPU AI Difficulty
            Rect r1 = new Rect(card.x + pad, card.y + pad * 0.7f + rowH, rowW, rowH - 8f * scale);
            DrawConfigRow(r1, _configFocusRow == 1);
            ArcadeStyleUI.DrawBodyText(new Rect(r1.x + 12f * scale, r1.y, 210f * scale, r1.height), "Level CPU AI", lblFs, ArcadeStyleUI.KeyYellow, TextAnchor.MiddleLeft);
            string[] diffs = { "MUDAH", "NORMAL", "SULIT" };
            float dW = 78f * scale;
            for (int d = 0; d < 3; d++)
            {
                Rect db = new Rect(r1.xMax - (3 - d) * (dW + 6f * scale) - 4f * scale, r1.y + 8f * scale, dW, r1.height - 16f * scale);
                if (ArcadeStyleUI.DrawSkewedButton(db, diffs[d], cpuDiffIndex == d, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(13f * scale), 10, 16)))
                {
                    _configFocusRow = 1;
                    cpuDiffIndex = d;
                }
            }

            // Row 2: Hitbox Overlay
            Rect r2 = new Rect(card.x + pad, card.y + pad * 0.7f + rowH * 2f, rowW, rowH - 8f * scale);
            DrawConfigRow(r2, _configFocusRow == 2);
            ArcadeStyleUI.DrawBodyText(new Rect(r2.x + 12f * scale, r2.y, 280f * scale, r2.height), "Tampilkan Hitbox / Hurtbox", lblFs, ArcadeStyleUI.KeyYellow, TextAnchor.MiddleLeft);
            if (ArcadeStyleUI.DrawSkewedButton(new Rect(r2.xMax - 122f * scale, r2.y + 8f * scale, 114f * scale, r2.height - 16f * scale), showHitboxes ? "AKTIF" : "MATI", showHitboxes, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 17)))
            {
                _configFocusRow = 2;
                showHitboxes = !showHitboxes;
            }

            // Row 3: Stage Destruction FX
            Rect r3 = new Rect(card.x + pad, card.y + pad * 0.7f + rowH * 3f, rowW, rowH - 8f * scale);
            DrawConfigRow(r3, _configFocusRow == 3);
            ArcadeStyleUI.DrawBodyText(new Rect(r3.x + 12f * scale, r3.y, 310f * scale, r3.height), "Efek Kehancuran Arena Ultimate", lblFs, ArcadeStyleUI.KeyYellow, TextAnchor.MiddleLeft);
            if (ArcadeStyleUI.DrawSkewedButton(new Rect(r3.xMax - 122f * scale, r3.y + 8f * scale, 114f * scale, r3.height - 16f * scale), destructionEnabled ? "AKTIF" : "MATI", destructionEnabled, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 17)))
            {
                _configFocusRow = 3;
                destructionEnabled = !destructionEnabled;
            }

            float bw = Mathf.Clamp(260f * scale, 180f, 320f);
            float bh = Mathf.Clamp(54f * scale, 38f, 62f);
            if (ArcadeStyleUI.DrawSpeechBubbleButton(new Rect((w - bw) * 0.5f, card.yMax + 20f * scale, bw, bh), "KEMBALI (ESC)", true, scale))
            {
                CurrentPage = PauseSubPage.Main;
            }
        }

        private static void DrawConfigRow(Rect r, bool focused)
        {
            ArcadeStyleUI.DrawRect(r, focused ? new Color(0.18f, 0.11f, 0.05f, 0.88f) : new Color(0.08f, 0.08f, 0.11f, 0.78f));
            ArcadeStyleUI.DrawBorder(r, focused ? ArcadeStyleUI.AccentYellow : new Color(1f, 1f, 1f, 0.12f), focused ? 2f : 1f);
        }
    }
}
