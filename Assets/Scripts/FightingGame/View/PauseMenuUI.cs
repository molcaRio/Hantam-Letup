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
        ReturnToMainMenu = 4
    }

    public enum PauseSubPage
    {
        Main = 0,
        CommandList = 1,
        ControllerSettings = 2,
        Configuration = 3
    }

    /// <summary>
    /// Classic arcade fighting-game Pause Menu styled in HANTAM LETUP's riveted-metal fiery orange/gold theme.
    /// Layout follows the classic top header banner + centered translucent ornamental box + bottom description strip.
    /// </summary>
    public class PauseMenuUI
    {
        private static readonly string[] MenuLabels =
        {
            "Command List",
            "Controller Settings",
            "Configuration",
            "Restart Match",
            "Character Select",
            "Return to the menu.",
            "Resume the game."
        };

        private static readonly string[] MenuDescriptions =
        {
            "View fighter moves, special motions, and combo cancel routes.",
            "View Player 1 & Player 2 controls and toggle hitbox overlay.",
            "Adjust master volume, CPU AI difficulty, and Ultimate destruction effects.",
            "Restart the current fight immediately from Round 1.",
            "Return to the Character & Mode Select screen.",
            "Leave the current match and return to the HANTAM LETUP Main Menu.",
            "Close the Pause Menu and resume the match."
        };

        public PauseSubPage CurrentPage { get; private set; } = PauseSubPage.Main;
        public int SelectedIndex { get; private set; } = 6; // Defaults to "Resume the game." on open

        private Texture2D _whiteTex;
        private Texture2D _headerGrad;
        private Texture2D _activeRowGrad;
        private Texture2D _steelBtnGrad;
        private Texture2D _goldBtnGrad;

        private GUIStyle _headerTitleStyle;
        private GUIStyle _legendTextStyle;
        private GUIStyle _legendBadgeStyle;
        private GUIStyle _itemStyle;
        private GUIStyle _itemSelectedStyle;
        private GUIStyle _descStyle;
        private GUIStyle _subTitleStyle;
        private GUIStyle _subHeaderStyle;
        private GUIStyle _subBodyStyle;
        private GUIStyle _subKeyStyle;
        private GUIStyle _btnStyle;
        private GUIStyle _onlineNoteStyle;

        private bool _assetsLoaded;
        private int _configFocusRow;

        public void Open(int defaultSelection = 6)
        {
            CurrentPage = PauseSubPage.Main;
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

        private void EnsureInitialized(float scale)
        {
            if (!_assetsLoaded)
            {
                _assetsLoaded = true;
                _whiteTex = MakeSolid(Color.white);
                _headerGrad = MakeHorizGrad(
                    new Color(0.32f, 0.09f, 0.05f, 0.96f),
                    new Color(0.58f, 0.20f, 0.06f, 0.96f),
                    new Color(0.16f, 0.06f, 0.07f, 0.96f));
                _activeRowGrad = MakeHorizGrad(
                    new Color(0.72f, 0.26f, 0.06f, 0.0f),
                    new Color(0.86f, 0.38f, 0.08f, 0.88f),
                    new Color(0.72f, 0.26f, 0.06f, 0.0f));
                _steelBtnGrad = MakeVertGrad(new Color(0.34f, 0.37f, 0.42f, 1f), new Color(0.17f, 0.19f, 0.24f, 1f));
                _goldBtnGrad = MakeVertGrad(new Color(0.88f, 0.44f, 0.12f, 1f), new Color(0.48f, 0.16f, 0.05f, 1f));
            }

            if (_headerTitleStyle == null)
            {
                _headerTitleStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, normal = { textColor = new Color(1.0f, 0.96f, 0.84f, 1f) } };
                _legendTextStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, normal = { textColor = new Color(0.96f, 0.92f, 0.82f, 1f) } };
                _legendBadgeStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
                _itemStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.95f, 0.94f, 0.96f, 1f) } };
                _itemSelectedStyle = new GUIStyle(_itemStyle) { normal = { textColor = new Color(1.0f, 0.92f, 0.20f, 1f) } };
                _descStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.98f, 0.94f, 0.80f, 1f) } };
                _subTitleStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1.0f, 0.86f, 0.34f, 1f) } };
                _subHeaderStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, normal = { textColor = new Color(1.0f, 0.78f, 0.28f, 1f) } };
                _subBodyStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleLeft, wordWrap = true, normal = { textColor = new Color(0.92f, 0.93f, 0.96f, 1f) } };
                _subKeyStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1.0f, 0.92f, 0.44f, 1f) } };
                _btnStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
                _onlineNoteStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1.0f, 0.64f, 0.32f, 0.95f) } };
            }

            _headerTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(27f * scale), 16, 36);
            _legendTextStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 19);
            _legendBadgeStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(11.5f * scale), 9, 15);
            _itemStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(21f * scale), 13, 28);
            _itemSelectedStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(22.5f * scale), 14, 30);
            _descStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(15.5f * scale), 11, 21);
            _subTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(21f * scale), 13, 28);
            _subHeaderStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(15f * scale), 11, 20);
            _subBodyStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(13.5f * scale), 10, 18);
            _subKeyStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(13f * scale), 10, 17);
            _btnStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(14.5f * scale), 10, 19);
            _onlineNoteStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(12f * scale), 9, 16);
        }

        public PauseMenuAction Draw(
            in FightGameState state,
            FightSessionMode mode,
            ref int cpuDiffIndex,
            ref bool showHitboxes,
            ref bool destructionEnabled)
        {
            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);
            EnsureInitialized(scale);

            PauseMenuAction action = HandleKeyboardNavigation(ref cpuDiffIndex, ref showHitboxes, ref destructionEnabled);

            // 1. Subtle dark arena vignette (keeps frozen fighters & courtyard clearly visible behind menu)
            DrawRect(new Rect(0, 0, w, h), new Color(0.04f, 0.03f, 0.05f, 0.36f));

            // 2. Top Arcade Header Banner (matches reference: "Pause Menu" left + Select/OK/Return badges right)
            DrawTopHeaderBanner(w, scale);

            // 3. Center Translucent Framed Panel (Main Pause Menu OR Sub-Page)
            if (CurrentPage == PauseSubPage.Main)
            {
                PauseMenuAction clickAct = DrawMainMenuBox(w, h, scale, mode == FightSessionMode.GGPOOnline);
                if (clickAct != PauseMenuAction.None) action = clickAct;
            }
            else if (CurrentPage == PauseSubPage.CommandList)
            {
                DrawCommandListSubPanel(w, h, scale, in state);
            }
            else if (CurrentPage == PauseSubPage.ControllerSettings)
            {
                DrawControllerSettingsSubPanel(w, h, scale, ref showHitboxes);
            }
            else if (CurrentPage == PauseSubPage.Configuration)
            {
                DrawConfigurationSubPanel(w, h, scale, ref cpuDiffIndex, ref showHitboxes, ref destructionEnabled);
            }

            // 4. Bottom Description Bar (matches reference bottom caption strip)
            DrawBottomDescriptionBar(w, h, scale);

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
                case 0: CurrentPage = PauseSubPage.CommandList; return PauseMenuAction.None;
                case 1: CurrentPage = PauseSubPage.ControllerSettings; return PauseMenuAction.None;
                case 2: CurrentPage = PauseSubPage.Configuration; _configFocusRow = 0; return PauseMenuAction.None;
                case 3: return PauseMenuAction.RestartMatch;
                case 4: return PauseMenuAction.CharacterSelect;
                case 5: return PauseMenuAction.ReturnToMainMenu;
                case 6: return PauseMenuAction.Resume;
                default: return PauseMenuAction.None;
            }
        }

        private void DrawTopHeaderBanner(float w, float scale)
        {
            float barH = 50f * scale;
            Rect barRect = new Rect(0, 0, w, barH);
            GUI.DrawTexture(barRect, _headerGrad);

            // Fiery top & gold bottom trim with metallic rivets
            DrawRect(new Rect(0, 0, w, 2f * scale), new Color(1.0f, 0.54f, 0.16f, 0.85f));
            DrawRect(new Rect(0, barH - 3f * scale, w, 3f * scale), new Color(0.95f, 0.72f, 0.24f, 0.96f));
            DrawRect(new Rect(18f * scale, 9f * scale, 6f * scale, barH - 20f * scale), new Color(1.0f, 0.62f, 0.14f, 1f));

            string title = CurrentPage == PauseSubPage.Main ? "Pause Menu"
                         : CurrentPage == PauseSubPage.CommandList ? "Pause Menu  —  Command List"
                         : CurrentPage == PauseSubPage.ControllerSettings ? "Pause Menu  —  Controller Settings"
                         : "Pause Menu  —  Configuration";

            // Shadowed bold header text
            DrawShadowLabel(new Rect(34f * scale, 0, 560f * scale, barH), title, _headerTitleStyle, 2f * scale);

            // Right-side classic arcade button legend: [↑↓] Select  [ENTER] OK  [ESC] Return/Resume
            float rx = w - 22f * scale;
            string backLabel = CurrentPage == PauseSubPage.Main ? "Resume" : "Back";
            rx = DrawLegendEntryRight(rx, barH, "ESC", new Color(0.78f, 0.16f, 0.14f, 1f), backLabel, scale);
            rx -= 16f * scale;
            if (CurrentPage == PauseSubPage.Main)
            {
                rx = DrawLegendEntryRight(rx, barH, "ENTER", new Color(0.16f, 0.62f, 0.26f, 1f), "OK", scale);
                rx -= 16f * scale;
                DrawLegendEntryRight(rx, barH, "W/S · ↑↓", new Color(0.28f, 0.32f, 0.40f, 1f), "Select", scale);
            }
            else if (CurrentPage == PauseSubPage.Configuration)
            {
                DrawLegendEntryRight(rx, barH, "←/→", new Color(0.76f, 0.42f, 0.12f, 1f), "Adjust", scale);
            }
        }

        private float DrawLegendEntryRight(float rightX, float barH, string keyText, Color badgeColor, string labelText, float scale)
        {
            float labelW = Mathf.Max(42f * scale, labelText.Length * 9.5f * scale);
            float badgeW = Mathf.Max(40f * scale, keyText.Length * 8.5f * scale + 12f * scale);
            float badgeH = 24f * scale;
            float labelX = rightX - labelW;
            float badgeX = labelX - badgeW - 6f * scale;

            Rect badgeRect = new Rect(badgeX, (barH - badgeH) * 0.5f, badgeW, badgeH);
            DrawRect(badgeRect, badgeColor);
            DrawBorder(badgeRect, new Color(1f, 0.88f, 0.56f, 0.85f), 1.5f);
            GUI.Label(badgeRect, keyText, _legendBadgeStyle);
            GUI.Label(new Rect(labelX, 0, labelW + 4f * scale, barH), labelText, _legendTextStyle);
            return badgeX;
        }

        private PauseMenuAction DrawMainMenuBox(float w, float h, float scale, bool isOnline)
        {
            float boxW = 390f * scale;
            float rowH = 44f * scale;
            float padV = 22f * scale;
            float extraOnline = isOnline ? 26f * scale : 0f;
            float boxH = padV * 2f + MenuLabels.Length * rowH + extraOnline;
            Rect box = new Rect((w - boxW) * 0.5f, (h - boxH) * 0.5f + 10f * scale, boxW, boxH);

            DrawOrnamentalPauseFrame(box, scale);

            PauseMenuAction clickedAction = PauseMenuAction.None;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f);
            float startY = box.y + padV;

            for (int i = 0; i < MenuLabels.Length; i++)
            {
                Rect rowRect = new Rect(box.x + 14f * scale, startY + i * rowH, box.width - 28f * scale, rowH - 2f * scale);

                // Hover updates selection smoothly when mouse moves over an item
                if (rowRect.Contains(Event.current.mousePosition) && Event.current.type == EventType.Repaint)
                {
                    if (SelectedIndex != i) SelectedIndex = i;
                }

                bool selected = SelectedIndex == i;
                if (selected)
                {
                    GUI.DrawTexture(rowRect, _activeRowGrad);
                    DrawRect(new Rect(rowRect.x + 16f * scale, rowRect.y, rowRect.width - 32f * scale, 1.5f), new Color(1.0f, 0.82f, 0.28f, 0.7f + 0.25f * pulse));
                    DrawRect(new Rect(rowRect.x + 16f * scale, rowRect.yMax - 1.5f, rowRect.width - 32f * scale, 1.5f), new Color(1.0f, 0.82f, 0.28f, 0.7f + 0.25f * pulse));

                    float arrowShift = 3f * scale * pulse;
                    GUI.Label(new Rect(rowRect.x + 18f * scale + arrowShift, rowRect.y, 24f * scale, rowRect.height), "▶", _itemSelectedStyle);
                    GUI.Label(new Rect(rowRect.xMax - 42f * scale - arrowShift, rowRect.y, 24f * scale, rowRect.height), "◀", _itemSelectedStyle);
                }

                // Draw shadowed menu label + clickable invisible button
                GUIStyle style = selected ? _itemSelectedStyle : _itemStyle;
                DrawShadowLabel(rowRect, MenuLabels[i], style, 2f * scale);
                if (GUI.Button(rowRect, GUIContent.none, GUIStyle.none))
                {
                    SelectedIndex = i;
                    clickedAction = ActivateMenuItem(i);
                }
            }

            if (isOnline)
            {
                GUI.Label(new Rect(box.x + 10f * scale, box.yMax - 28f * scale, box.width - 20f * scale, 22f * scale),
                    "ONLINE P2P: Match remains live while paused", _onlineNoteStyle);
            }

            return clickedAction;
        }

        private void DrawCommandListSubPanel(float w, float h, float scale, in FightGameState state)
        {
            float boxW = 820f * scale;
            float boxH = 448f * scale;
            Rect box = new Rect((w - boxW) * 0.5f, (h - boxH) * 0.5f + 12f * scale, boxW, boxH);
            DrawOrnamentalPauseFrame(box, scale);

            ref readonly var p1 = ref FighterRoster.Get(state.P1.CharacterId);
            ref readonly var p2 = ref FighterRoster.Get(state.P2.CharacterId);

            float pad = 22f * scale;
            float y = box.y + 14f * scale;
            GUI.Label(new Rect(box.x + pad, y, box.width - pad * 2f, 30f * scale),
                $"COMMAND LIST  —  {p1.Name}  VS  {p2.Name}", _subTitleStyle);
            y += 34f * scale;
            DrawRect(new Rect(box.x + pad, y, box.width - pad * 2f, 2f), new Color(0.92f, 0.64f, 0.22f, 0.8f));
            y += 12f * scale;

            string[,] rows =
            {
                { "Light Attack",          "J   (P2: Num1 / U)",                 "Fast 3–5f jab / opener; cancels into Heavy" },
                { "Heavy / High Kick",     "K   (P2: Num2 / I)",                 "High damage & heavy knockdown with ground impact" },
                { "Low Sweep Kick",        "S + K   (P2: ↓ + Num2 / I)",         "Crouching low sweep attack" },
                { "Jump Dive Heavy",       "Air + K   (P2: Air + Num2 / I)",     "Aerial downward heavy strike" },
                { "Special / Projectile",  "L   or   ↓ ↘ → + Atk",              "Long-range signature energy/weapon attack" },
                { "Invincible Uppercut",   "W + L   or   → ↓ ↘ + Atk",          "Anti-air rising special attack" },
                { "ULTIMATE SUPER ART",    "K + L   or   ↓ ↘ → ↓ ↘ → + Atk",   "Requires 100% Super Meter — triggers Stage Destruction!" },
                { "Guard / Block",         "Hold Back  (A/← or ↓+Back)",         "Blocks strikes & reduces chip damage" },
                { "Taunt (+Meter)",        "T   (P2: P)",                        "Signature fighter flourish that builds Super Meter" },
                { "Combo Cancel Chain",    "Light → Heavy → Special/Super",      "Cancel on hit or block during active/hitstop frames" }
            };

            float rowH = 31f * scale;
            float col1W = 190f * scale;
            float col2W = 248f * scale;
            float col3W = box.width - pad * 2f - col1W - col2W - 12f * scale;

            for (int i = 0; i < rows.GetLength(0); i++)
            {
                Rect r = new Rect(box.x + pad, y + i * rowH, box.width - pad * 2f, rowH - 3f * scale);
                DrawRect(r, i % 2 == 0 ? new Color(0.14f, 0.12f, 0.16f, 0.65f) : new Color(0.09f, 0.08f, 0.11f, 0.55f));
                GUI.Label(new Rect(r.x + 8f * scale, r.y, col1W, r.height), rows[i, 0], _subHeaderStyle);
                Rect keyBox = new Rect(r.x + col1W, r.y + 3f * scale, col2W - 8f * scale, r.height - 6f * scale);
                DrawRect(keyBox, new Color(0.24f, 0.15f, 0.08f, 0.85f));
                DrawBorder(keyBox, new Color(0.88f, 0.62f, 0.24f, 0.65f), 1f);
                GUI.Label(keyBox, rows[i, 1], _subKeyStyle);
                GUI.Label(new Rect(r.x + col1W + col2W + 4f * scale, r.y, col3W, r.height), rows[i, 2], _subBodyStyle);
            }

            DrawSubBackButton(box, scale);
        }

        private void DrawControllerSettingsSubPanel(float w, float h, float scale, ref bool showHitboxes)
        {
            float boxW = 680f * scale;
            float boxH = 405f * scale;
            Rect box = new Rect((w - boxW) * 0.5f, (h - boxH) * 0.5f + 12f * scale, boxW, boxH);
            DrawOrnamentalPauseFrame(box, scale);

            float pad = 22f * scale;
            float y = box.y + 14f * scale;
            GUI.Label(new Rect(box.x, y, box.width, 30f * scale), "CONTROLLER SETTINGS", _subTitleStyle);
            y += 34f * scale;
            DrawRect(new Rect(box.x + pad, y, box.width - pad * 2f, 2f), new Color(0.92f, 0.64f, 0.22f, 0.8f));
            y += 14f * scale;

            float colGap = 16f * scale;
            float colW = (box.width - pad * 2f - colGap) * 0.5f;
            float cardH = 236f * scale;

            DrawControlCard(new Rect(box.x + pad, y, colW, cardH), "PLAYER 1 (KEYBOARD)", new Color(0.88f, 0.58f, 0.18f, 0.9f), new[,]
            {
                { "Movement", "W / A / S / D" },
                { "Light / Heavy", "J  /  K" },
                { "Low Sweep", "S + K" },
                { "Special / Uppercut", "L  /  W + L" },
                { "Ultimate Super", "K + L (100%)" },
                { "Taunt / Pause", "T  /  ESC" }
            }, scale);

            DrawControlCard(new Rect(box.x + pad + colW + colGap, y, colW, cardH), "PLAYER 2 (LOCAL 2P)", new Color(0.84f, 0.26f, 0.22f, 0.9f), new[,]
            {
                { "Movement", "Arrow Keys" },
                { "Light / Heavy", "Num1 (U) / Num2 (I)" },
                { "Low Sweep", "↓ + Num2 (I)" },
                { "Special / Uppercut", "Num3 (O) / ↑+Num3" },
                { "Ultimate Super", "Num2+3  or  I+O" },
                { "Taunt / Pause", "P  /  ESC" }
            }, scale);

            // Live Hitbox / Hurtbox Training Toggle row
            float togY = y + cardH + 12f * scale;
            Rect togRect = new Rect(box.x + pad, togY, box.width - pad * 2f, 38f * scale);
            DrawRect(togRect, new Color(0.12f, 0.11f, 0.15f, 0.82f));
            DrawBorder(togRect, new Color(0.75f, 0.56f, 0.24f, 0.7f), 1.5f);
            GUI.Label(new Rect(togRect.x + 12f * scale, togRect.y, 360f * scale, togRect.height),
                "Training Hitbox / Hurtbox Overlay:", _subHeaderStyle);

            Rect btnRect = new Rect(togRect.xMax - 126f * scale, togRect.y + 5f * scale, 114f * scale, togRect.height - 10f * scale);
            if (DrawMiniRivetedButton(btnRect, showHitboxes ? "ON" : "OFF", showHitboxes, scale))
            {
                showHitboxes = !showHitboxes;
            }

            DrawSubBackButton(box, scale);
        }

        private void DrawControlCard(Rect rect, string title, Color borderCol, string[,] binds, float scale)
        {
            DrawRect(rect, new Color(0.08f, 0.08f, 0.11f, 0.85f));
            DrawBorder(rect, borderCol, 2f);
            DrawRect(new Rect(rect.x, rect.y, rect.width, 30f * scale), new Color(borderCol.r * 0.45f, borderCol.g * 0.45f, borderCol.b * 0.45f, 0.9f));
            GUI.Label(new Rect(rect.x + 10f * scale, rect.y, rect.width - 20f * scale, 30f * scale), title, _subHeaderStyle);

            float rowH = 31f * scale;
            float startY = rect.y + 36f * scale;
            for (int i = 0; i < binds.GetLength(0); i++)
            {
                float ry = startY + i * rowH;
                GUI.Label(new Rect(rect.x + 10f * scale, ry, rect.width * 0.48f, rowH), binds[i, 0], _subBodyStyle);
                Rect kRect = new Rect(rect.x + rect.width * 0.48f, ry + 3f * scale, rect.width * 0.48f, rowH - 6f * scale);
                DrawRect(kRect, new Color(0.18f, 0.15f, 0.12f, 0.88f));
                DrawBorder(kRect, new Color(0.76f, 0.56f, 0.24f, 0.55f), 1f);
                GUI.Label(kRect, binds[i, 1], _subKeyStyle);
            }
        }

        private void DrawConfigurationSubPanel(float w, float h, float scale, ref int cpuDiffIndex, ref bool showHitboxes, ref bool destructionEnabled)
        {
            float boxW = 620f * scale;
            float boxH = 355f * scale;
            Rect box = new Rect((w - boxW) * 0.5f, (h - boxH) * 0.5f + 12f * scale, boxW, boxH);
            DrawOrnamentalPauseFrame(box, scale);

            float pad = 24f * scale;
            float y = box.y + 14f * scale;
            GUI.Label(new Rect(box.x, y, box.width, 30f * scale), "CONFIGURATION", _subTitleStyle);
            y += 34f * scale;
            DrawRect(new Rect(box.x + pad, y, box.width - pad * 2f, 2f), new Color(0.92f, 0.64f, 0.22f, 0.8f));
            y += 16f * scale;

            float rowH = 52f * scale;
            float rowW = box.width - pad * 2f;

            // Row 0: Master Audio Volume
            Rect r0 = new Rect(box.x + pad, y, rowW, rowH - 6f * scale);
            DrawConfigRowBg(r0, _configFocusRow == 0);
            GUI.Label(new Rect(r0.x + 12f * scale, r0.y, 210f * scale, r0.height), "Master Volume", _subHeaderStyle);
            int volPct = Mathf.RoundToInt(AudioListener.volume * 100f);
            if (DrawMiniRivetedButton(new Rect(r0.xMax - 250f * scale, r0.y + 8f * scale, 34f * scale, r0.height - 16f * scale), "−", false, scale))
            {
                _configFocusRow = 0;
                AudioListener.volume = Mathf.Clamp01(Mathf.Round((AudioListener.volume - 0.1f) * 10f) / 10f);
            }
            Rect volTrack = new Rect(r0.xMax - 208f * scale, r0.y + 13f * scale, 152f * scale, r0.height - 26f * scale);
            DrawRect(volTrack, new Color(0.10f, 0.10f, 0.13f, 1f));
            DrawRect(new Rect(volTrack.x, volTrack.y, volTrack.width * AudioListener.volume, volTrack.height), new Color(0.96f, 0.56f, 0.16f, 1f));
            DrawBorder(volTrack, new Color(0.90f, 0.72f, 0.30f, 0.85f), 1.5f);
            GUI.Label(volTrack, $"{volPct}%", _subKeyStyle);
            if (DrawMiniRivetedButton(new Rect(r0.xMax - 48f * scale, r0.y + 8f * scale, 34f * scale, r0.height - 16f * scale), "+", false, scale))
            {
                _configFocusRow = 0;
                AudioListener.volume = Mathf.Clamp01(Mathf.Round((AudioListener.volume + 0.1f) * 10f) / 10f);
            }

            // Row 1: CPU AI Difficulty
            Rect r1 = new Rect(box.x + pad, y + rowH, rowW, rowH - 6f * scale);
            DrawConfigRowBg(r1, _configFocusRow == 1);
            GUI.Label(new Rect(r1.x + 12f * scale, r1.y, 210f * scale, r1.height), "CPU AI Difficulty", _subHeaderStyle);
            string[] diffs = { "Easy", "Normal", "Hard" };
            float dBtnW = 76f * scale;
            for (int d = 0; d < 3; d++)
            {
                Rect db = new Rect(r1.xMax - (3 - d) * (dBtnW + 6f * scale) - 6f * scale, r1.y + 8f * scale, dBtnW, r1.height - 16f * scale);
                if (DrawMiniRivetedButton(db, diffs[d], cpuDiffIndex == d, scale))
                {
                    _configFocusRow = 1;
                    cpuDiffIndex = d;
                }
            }

            // Row 2: Show Hitboxes / Hurtboxes
            Rect r2 = new Rect(box.x + pad, y + rowH * 2f, rowW, rowH - 6f * scale);
            DrawConfigRowBg(r2, _configFocusRow == 2);
            GUI.Label(new Rect(r2.x + 12f * scale, r2.y, 280f * scale, r2.height), "Show Hitboxes / Hurtboxes", _subHeaderStyle);
            if (DrawMiniRivetedButton(new Rect(r2.xMax - 126f * scale, r2.y + 8f * scale, 114f * scale, r2.height - 16f * scale),
                showHitboxes ? "ON" : "OFF", showHitboxes, scale))
            {
                _configFocusRow = 2;
                showHitboxes = !showHitboxes;
            }

            // Row 3: Ultimate Stage Destruction FX
            Rect r3 = new Rect(box.x + pad, y + rowH * 3f, rowW, rowH - 6f * scale);
            DrawConfigRowBg(r3, _configFocusRow == 3);
            GUI.Label(new Rect(r3.x + 12f * scale, r3.y, 310f * scale, r3.height), "Ultimate Stage Destruction FX", _subHeaderStyle);
            if (DrawMiniRivetedButton(new Rect(r3.xMax - 126f * scale, r3.y + 8f * scale, 114f * scale, r3.height - 16f * scale),
                destructionEnabled ? "ON" : "OFF", destructionEnabled, scale))
            {
                _configFocusRow = 3;
                destructionEnabled = !destructionEnabled;
            }

            DrawSubBackButton(box, scale);
        }

        private void DrawConfigRowBg(Rect r, bool focused)
        {
            DrawRect(r, focused ? new Color(0.24f, 0.14f, 0.08f, 0.85f) : new Color(0.11f, 0.10f, 0.14f, 0.72f));
            DrawBorder(r, focused ? new Color(1.0f, 0.76f, 0.26f, 0.95f) : new Color(0.55f, 0.50f, 0.45f, 0.45f), focused ? 2f : 1f);
        }

        private void DrawSubBackButton(Rect box, float scale)
        {
            float bw = 248f * scale;
            float bh = 36f * scale;
            Rect bRect = new Rect(box.center.x - bw * 0.5f, box.yMax - bh - 14f * scale, bw, bh);
            if (DrawMiniRivetedButton(bRect, "←  BACK TO PAUSE (ESC)", true, scale))
            {
                CurrentPage = PauseSubPage.Main;
            }
        }

        private void DrawBottomDescriptionBar(float w, float h, float scale)
        {
            float barH = 38f * scale;
            Rect bar = new Rect(0, h - barH, w, barH);
            DrawRect(bar, new Color(0.06f, 0.04f, 0.07f, 0.90f));
            DrawRect(new Rect(0, bar.y, w, 2f * scale), new Color(0.92f, 0.64f, 0.22f, 0.88f));

            string desc = CurrentPage == PauseSubPage.Main ? MenuDescriptions[SelectedIndex]
                        : CurrentPage == PauseSubPage.CommandList ? "Press ESC or click Back to return to the Pause Menu."
                        : CurrentPage == PauseSubPage.ControllerSettings ? "Review P1/P2 controls or toggle the Hitbox overlay."
                        : "Use Left/Right arrows or click buttons to adjust game settings.";

            DrawShadowLabel(bar, desc, _descStyle, 1.5f * scale);
        }

        private void DrawOrnamentalPauseFrame(Rect rect, float scale)
        {
            // Soft outer glow
            DrawRect(new Rect(rect.x - 4f * scale, rect.y - 4f * scale, rect.width + 8f * scale, rect.height + 8f * scale),
                new Color(0.95f, 0.52f, 0.14f, 0.18f));

            // Translucent dark forged-slate backdrop (arena fighters remain visible through it!)
            DrawRect(rect, new Color(0.08f, 0.06f, 0.10f, 0.84f));

            // Double riveted metallic gold border + ornamental corner brackets
            Color outerGold = new Color(0.86f, 0.58f, 0.22f, 0.96f);
            Color innerGold = new Color(1.0f, 0.84f, 0.42f, 0.78f);
            DrawBorder(rect, outerGold, 3f * scale);
            DrawBorder(new Rect(rect.x + 6f * scale, rect.y + 6f * scale, rect.width - 12f * scale, rect.height - 12f * scale),
                new Color(0.95f, 0.74f, 0.34f, 0.42f), 1.5f);

            // Ornamental corner L-brackets + metallic rivets
            float cLen = 18f * scale;
            float cT = 3f * scale;
            float inset = 5f * scale;
            // Top-left
            DrawRect(new Rect(rect.x + inset, rect.y + inset, cLen, cT), innerGold);
            DrawRect(new Rect(rect.x + inset, rect.y + inset, cT, cLen), innerGold);
            // Top-right
            DrawRect(new Rect(rect.xMax - inset - cLen, rect.y + inset, cLen, cT), innerGold);
            DrawRect(new Rect(rect.xMax - inset - cT, rect.y + inset, cT, cLen), innerGold);
            // Bottom-left
            DrawRect(new Rect(rect.x + inset, rect.yMax - inset - cT, cLen, cT), innerGold);
            DrawRect(new Rect(rect.x + inset, rect.yMax - inset - cLen, cT, cLen), innerGold);
            // Bottom-right
            DrawRect(new Rect(rect.xMax - inset - cLen, rect.yMax - inset - cT, cLen, cT), innerGold);
            DrawRect(new Rect(rect.xMax - inset - cT, rect.yMax - inset - cLen, cT, cLen), innerGold);
        }

        private bool DrawMiniRivetedButton(Rect rect, string label, bool active, float scale)
        {
            bool hovered = rect.Contains(Event.current.mousePosition);
            GUI.DrawTexture(rect, active ? _goldBtnGrad : _steelBtnGrad);
            DrawBorder(rect, (active || hovered) ? new Color(1.0f, 0.84f, 0.34f, 1f) : new Color(0.55f, 0.58f, 0.66f, 0.85f), active ? 2f : 1.5f);

            float rv = Mathf.Max(2f, 2.5f * scale);
            Color rivet = new Color(0.92f, 0.84f, 0.62f, 0.75f);
            DrawRect(new Rect(rect.x + 3f, rect.y + 3f, rv, rv), rivet);
            DrawRect(new Rect(rect.xMax - 3f - rv, rect.y + 3f, rv, rv), rivet);
            DrawRect(new Rect(rect.x + 3f, rect.yMax - 3f - rv, rv, rv), rivet);
            DrawRect(new Rect(rect.xMax - 3f - rv, rect.yMax - 3f - rv, rv, rv), rivet);

            return GUI.Button(rect, label, _btnStyle);
        }

        private void DrawShadowLabel(Rect rect, string text, GUIStyle style, float offset)
        {
            Color prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.85f);
            GUI.Label(new Rect(rect.x + offset, rect.y + offset, rect.width, rect.height), text, style);
            GUI.color = prev;
            GUI.Label(rect, text, style);
        }

        private void DrawRect(Rect rect, Color color)
        {
            Color prev = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, _whiteTex);
            GUI.color = prev;
        }

        private void DrawBorder(Rect r, Color col, float t)
        {
            DrawRect(new Rect(r.x, r.y, r.width, t), col);
            DrawRect(new Rect(r.x, r.yMax - t, r.width, t), col);
            DrawRect(new Rect(r.x, r.y, t, r.height), col);
            DrawRect(new Rect(r.xMax - t, r.y, t, r.height), col);
        }

        private static Texture2D MakeSolid(Color c)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, c);
            tex.Apply();
            return tex;
        }

        private static Texture2D MakeVertGrad(Color top, Color bot)
        {
            var tex = new Texture2D(2, 32);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < 32; y++)
            {
                Color c = Color.Lerp(bot, top, y / 31f);
                tex.SetPixel(0, y, c);
                tex.SetPixel(1, y, c);
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D MakeHorizGrad(Color left, Color mid, Color right)
        {
            var tex = new Texture2D(64, 2);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int x = 0; x < 64; x++)
            {
                float t = x / 63f;
                Color c = t < 0.5f ? Color.Lerp(left, mid, t * 2f) : Color.Lerp(mid, right, (t - 0.5f) * 2f);
                tex.SetPixel(x, 0, c);
                tex.SetPixel(x, 1, c);
            }
            tex.Apply();
            return tex;
        }
    }
}
