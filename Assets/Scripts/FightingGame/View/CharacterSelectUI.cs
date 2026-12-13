using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    /// <summary>
    /// Renders the HANTAM LETUP riveted-metal Character & Mode Select screen matching the classic arcade layout.
    /// </summary>
    public class CharacterSelectUI
    {
        private Texture2D _whiteTex;
        private Texture2D _bgTex;
        private Texture2D _logoTex;
        private Texture2D _ryujinCard;
        private Texture2D _kazeCard;
        private Texture2D _kumikoCard;
        private Texture2D _voltCard;
        private Texture2D _sigmaCard;
        private Texture2D _gizmoCard;
        private Texture2D _steelPlateGrad;
        private Texture2D _goldActiveGrad;
        private Texture2D _redActiveGrad;
        private Texture2D _fightBtnGrad;
        private Texture2D _p1HeaderGrad;
        private Texture2D _p2HeaderGrad;

        private GUIStyle _titleStyle;
        private GUIStyle _sectionLabelStyle;
        private GUIStyle _panelHeaderStyle;
        private GUIStyle _btnTextStyle;
        private GUIStyle _btnActiveTextStyle;
        private GUIStyle _badgeStyle;
        private GUIStyle _statNameP1Style;
        private GUIStyle _statNameP2Style;
        private GUIStyle _statBodyStyle;
        private GUIStyle _movesStyle;
        private GUIStyle _fightBtnStyle;
        private GUIStyle _promptStyle;
        private GUIStyle _archetypeCardTitle;
        private GUIStyle _archetypeCardSub;
        private GUIStyle _textFieldStyle;

        private bool _assetsLoaded;

        private void EnsureInitialized(float scale)
        {
            if (!_assetsLoaded)
            {
                _assetsLoaded = true;
                _whiteTex = MakeSolid(Color.white);
                _bgTex = Resources.Load<Texture2D>("UI/MainMenu_BG");
                _logoTex = Resources.Load<Texture2D>("UI/MainMenu_Logo");
                _ryujinCard = Resources.Load<Texture2D>("UI/CharSelect_Ryujin");
                _kazeCard = Resources.Load<Texture2D>("UI/CharSelect_Kaze");
                _kumikoCard = Resources.Load<Texture2D>("UI/CharSelect_Kumiko");
                _voltCard = Resources.Load<Texture2D>("UI/CharSelect_Volt");
                _sigmaCard = Resources.Load<Texture2D>("UI/CharSelect_Sigma");
                _gizmoCard = Resources.Load<Texture2D>("UI/CharSelect_Gizmo");

                _steelPlateGrad = MakeVertGrad(new Color(0.35f, 0.38f, 0.43f, 1f), new Color(0.18f, 0.20f, 0.24f, 1f));
                _goldActiveGrad = MakeVertGrad(new Color(0.84f, 0.40f, 0.14f, 1f), new Color(0.46f, 0.16f, 0.06f, 1f));
                _redActiveGrad = MakeVertGrad(new Color(0.76f, 0.16f, 0.14f, 1f), new Color(0.38f, 0.06f, 0.06f, 1f));
                _fightBtnGrad = MakeVertGrad(new Color(0.95f, 0.46f, 0.14f, 1f), new Color(0.56f, 0.16f, 0.05f, 1f));
                _p1HeaderGrad = MakeHorizGrad(new Color(0.52f, 0.36f, 0.12f, 0.96f), new Color(0.72f, 0.50f, 0.16f, 0.92f));
                _p2HeaderGrad = MakeHorizGrad(new Color(0.68f, 0.14f, 0.14f, 0.96f), new Color(0.42f, 0.08f, 0.09f, 0.92f));
            }

            if (_titleStyle == null)
            {
                _titleStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, normal = { textColor = new Color(1.0f, 0.85f, 0.36f, 1f) } };
                _sectionLabelStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, normal = { textColor = new Color(1.0f, 0.84f, 0.46f, 1f) } };
                _panelHeaderStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1.0f, 0.92f, 0.68f, 1f) } };
                _btnTextStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.92f, 0.93f, 0.96f, 1f) } };
                _btnActiveTextStyle = new GUIStyle(_btnTextStyle) { normal = { textColor = new Color(1.0f, 0.96f, 0.80f, 1f) } };
                _badgeStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
                _statNameP1Style = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, normal = { textColor = new Color(1.0f, 0.82f, 0.32f, 1f) } };
                _statNameP2Style = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, normal = { textColor = new Color(1.0f, 0.48f, 0.36f, 1f) } };
                _statBodyStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Normal, alignment = TextAnchor.UpperLeft, wordWrap = true, normal = { textColor = new Color(0.93f, 0.93f, 0.95f, 1f) } };
                _movesStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.96f, 0.88f, 0.62f, 1f) } };
                _fightBtnStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1.0f, 0.92f, 0.62f, 1f) } };
                _promptStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.98f, 0.82f, 0.42f, 0.95f) } };
                _archetypeCardTitle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
                _archetypeCardSub = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.9f, 0.95f, 1f, 0.9f) } };
                _textFieldStyle = new GUIStyle(GUI.skin.textField) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            }

            _titleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(26f * scale), 14, 34);
            _sectionLabelStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(17f * scale), 11, 22);
            _panelHeaderStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(17f * scale), 11, 22);
            _btnTextStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(16f * scale), 11, 21);
            _btnActiveTextStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(16f * scale), 11, 21);
            _badgeStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(11f * scale), 9, 15);
            _statNameP1Style.fontSize = Mathf.Clamp(Mathf.RoundToInt(15f * scale), 11, 20);
            _statNameP2Style.fontSize = Mathf.Clamp(Mathf.RoundToInt(15f * scale), 11, 20);
            _statBodyStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(13f * scale), 10, 17);
            _movesStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(12.5f * scale), 9, 16);
            _fightBtnStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(24f * scale), 14, 32);
            _promptStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(13f * scale), 9, 17);
            _archetypeCardTitle.fontSize = Mathf.Clamp(Mathf.RoundToInt(24f * scale), 14, 32);
            _archetypeCardSub.fontSize = Mathf.Clamp(Mathf.RoundToInt(12f * scale), 9, 16);
            _textFieldStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 18);
        }

        public bool Draw(
            ref int modeIndex,
            ref int cpuDiffIndex,
            ref int p1Pick,
            ref int p2Pick,
            ref int ggpoSlot,
            ref string localPortInput,
            ref string remoteIpInput,
            ref string remotePortInput,
            out bool backToMenuClicked)
        {
            backToMenuClicked = false;
            bool fightClicked = false;

            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);
            EnsureInitialized(scale);

            // Keyboard shortcuts: Enter -> FIGHT!, Esc -> Main Menu
            if (Event.current.type == EventType.KeyDown)
            {
                if (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter)
                {
                    fightClicked = true;
                    Event.current.Use();
                }
                else if (Event.current.keyCode == KeyCode.Escape)
                {
                    backToMenuClicked = true;
                    Event.current.Use();
                }
            }

            // 1. Sunset Schoolyard Backdrop (reusing Hantam Letup sunset courtyard)
            if (_bgTex != null)
            {
                GUI.DrawTexture(new Rect(0, 0, w, h), _bgTex, ScaleMode.ScaleAndCrop);
            }
            DrawRect(new Rect(0, 0, w, h), new Color(0.06f, 0.04f, 0.05f, 0.42f));

            // 2. Top Dark Metallic Header Bar + HANTAM LETUP Logo + "— CHARACTER & MODE SELECT —"
            float headerH = h * 0.145f;
            DrawRect(new Rect(0, 0, w, headerH), new Color(0.07f, 0.05f, 0.07f, 0.80f));
            DrawRect(new Rect(0, headerH - 2f, w, 2f), new Color(0.92f, 0.62f, 0.22f, 0.72f));

            float logoH = headerH * 1.15f;
            float logoW = logoH * 2.12f;
            float titleBlockW = logoW + 460f * scale;
            float titleStartX = Mathf.Max(20f * scale, (w - titleBlockW) * 0.5f);
            if (_logoTex != null)
            {
                GUI.DrawTexture(new Rect(titleStartX, 2f * scale, logoW, logoH), _logoTex, ScaleMode.ScaleToFit);
            }
            GUI.Label(new Rect(titleStartX + logoW + 10f * scale, 0, 520f * scale, headerH),
                "— CHARACTER & MODE SELECT —", _titleStyle);

            // 3. Mode Selection Row (4 Riveted Plates)
            float sidePad = w * 0.048f;
            float contentW = w - sidePad * 2f;
            float modeY = h * 0.195f;
            float modeH = h * 0.072f;
            float labelW = 78f * scale;

            GUI.Label(new Rect(sidePad, modeY, labelW, modeH), "Mode:", _sectionLabelStyle);

            string[] modeNames = { "1P vs CPU", "Local 2P", "Rollback SyncTest", "GGPO Online P2P" };
            float modeGap = 12f * scale;
            float modeBtnW = (contentW - labelW - modeGap * 3f) / 4f;
            for (int i = 0; i < 4; i++)
            {
                Rect r = new Rect(sidePad + labelW + i * (modeBtnW + modeGap), modeY, modeBtnW, modeH);
                bool active = modeIndex == i;
                if (DrawRivetedButton(r, modeNames[i], active, active ? _goldActiveGrad : _steelPlateGrad,
                    active ? new Color(1.0f, 0.62f, 0.22f, 1f) : new Color(0.55f, 0.58f, 0.65f, 0.9f), active, scale))
                {
                    modeIndex = i;
                }
                if (active)
                {
                    Rect selTag = new Rect(r.x + (r.width - 82f * scale) * 0.5f, r.y - 10f * scale, 82f * scale, 18f * scale);
                    DrawRect(selTag, new Color(0.68f, 0.16f, 0.08f, 0.96f));
                    DrawBorder(selTag, new Color(1.0f, 0.72f, 0.26f, 1f), 1.5f);
                    GUI.Label(selTag, "SELECTED", _badgeStyle);
                }
            }

            // 4. Sub-Row: CPU AI Difficulty OR GGPO Online P2P Inputs
            float subY = h * 0.285f;
            float subH = h * 0.056f;
            if (modeIndex == 0 || modeIndex == 2)
            {
                GUI.Label(new Rect(sidePad, subY, labelW, subH), "CPU AI:", _sectionLabelStyle);
                string[] diffs = { "Easy", "Normal", "Hard" };
                float dW = 108f * scale;
                float dGap = 10f * scale;
                for (int i = 0; i < 3; i++)
                {
                    Rect r = new Rect(sidePad + labelW + i * (dW + dGap), subY, dW, subH);
                    bool active = cpuDiffIndex == i;
                    if (DrawRivetedButton(r, diffs[i], active, active ? _goldActiveGrad : _steelPlateGrad,
                        active ? new Color(1.0f, 0.74f, 0.28f, 1f) : new Color(0.52f, 0.55f, 0.62f, 0.85f), active, scale))
                    {
                        cpuDiffIndex = i;
                    }
                }
            }
            else if (modeIndex == 3)
            {
                GUI.Label(new Rect(sidePad, subY, labelW, subH), "GGPO:", _sectionLabelStyle);
                float cx = sidePad + labelW;
                if (DrawRivetedButton(new Rect(cx, subY, 108f * scale, subH), "Host (P1)", ggpoSlot == 0,
                    ggpoSlot == 0 ? _goldActiveGrad : _steelPlateGrad,
                    ggpoSlot == 0 ? new Color(1f, 0.72f, 0.26f, 1f) : new Color(0.55f, 0.58f, 0.65f, 0.9f), ggpoSlot == 0, scale))
                    ggpoSlot = 0;
                cx += 116f * scale;

                if (DrawRivetedButton(new Rect(cx, subY, 108f * scale, subH), "Guest (P2)", ggpoSlot == 1,
                    ggpoSlot == 1 ? _redActiveGrad : _steelPlateGrad,
                    ggpoSlot == 1 ? new Color(1f, 0.42f, 0.34f, 1f) : new Color(0.55f, 0.58f, 0.65f, 0.9f), ggpoSlot == 1, scale))
                    ggpoSlot = 1;
                cx += 126f * scale;

                GUI.Label(new Rect(cx, subY, 82f * scale, subH), "Local Port:", _statBodyStyle);
                cx += 82f * scale;
                localPortInput = GUI.TextField(new Rect(cx, subY + 4f * scale, 64f * scale, subH - 8f * scale), localPortInput, _textFieldStyle);
                cx += 76f * scale;

                GUI.Label(new Rect(cx, subY, 82f * scale, subH), "Remote IP:", _statBodyStyle);
                cx += 82f * scale;
                remoteIpInput = GUI.TextField(new Rect(cx, subY + 4f * scale, 124f * scale, subH - 8f * scale), remoteIpInput, _textFieldStyle);
                cx += 136f * scale;

                GUI.Label(new Rect(cx, subY, 44f * scale, subH), "Port:", _statBodyStyle);
                cx += 44f * scale;
                remotePortInput = GUI.TextField(new Rect(cx, subY + 4f * scale, 64f * scale, subH - 8f * scale), remotePortInput, _textFieldStyle);
            }

            // 5. Two Large Side-by-Side Riveted Metal Fighter Panels (PLAYER 1 & CPU OPPONENT / PLAYER 2)
            float panelY = h * 0.365f;
            float panelH = h * 0.440f;
            float panelGap = 18f * scale;
            float panelW = (contentW - panelGap) * 0.5f;

            Rect p1Rect = new Rect(sidePad, panelY, panelW, panelH);
            Rect p2Rect = new Rect(sidePad + panelW + panelGap, panelY, panelW, panelH);

            DrawFighterPanel(p1Rect, "PLAYER 1", "1P", true, ref p1Pick, scale);
            string p2Title = (modeIndex == 0 || modeIndex == 2) ? "CPU OPPONENT (P2)" : "PLAYER 2";
            string p2Badge = (modeIndex == 0 || modeIndex == 2) ? "CPU" : "2P";
            DrawFighterPanel(p2Rect, p2Title, p2Badge, false, ref p2Pick, scale);

            // 6. Bottom Moves Cheatsheet Bar (Gold Riveted Metallic Strip)
            float movesY = h * 0.822f;
            float movesH = h * 0.058f;
            Rect movesRect = new Rect(sidePad, movesY, contentW, movesH);
            DrawRivetedFrame(movesRect, new Color(0.08f, 0.07f, 0.08f, 0.92f), new Color(0.84f, 0.56f, 0.22f, 0.95f), scale);
            GUI.Label(movesRect,
                "Moves:  J=Light  |  K=High Kick  |  S+K=Low Sweep  |  Jump+K=Dive Heavy  |  L=Fireball  |  W+L=Uppercut  |  K+L=ULTIMATE (100%)  |  T=Taunt (+Meter)",
                _movesStyle);

            // 7. Bottom Footer Row: clean dark gradient band + ← MAIN MENU + PRESS ENTER TO START + ★ FIGHT! ★
            DrawRect(new Rect(0, h * 0.884f, w, h * 0.116f), new Color(0.05f, 0.04f, 0.06f, 0.82f));
            float footY = h * 0.896f;
            float footH = h * 0.082f;
            float fightW = 240f * scale;
            Rect fightRect = new Rect((w - fightW) * 0.5f, footY, fightW, footH);

            // Glowing fiery aura behind ★ FIGHT! ★
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5.2f);
            DrawRect(new Rect(fightRect.x - 5f * scale, fightRect.y - 4f * scale, fightRect.width + 10f * scale, fightRect.height + 8f * scale),
                new Color(1.0f, 0.52f, 0.14f, 0.35f + pulse * 0.30f));

            if (DrawFightActionButton(fightRect, "★  FIGHT!  ★", scale))
            {
                fightClicked = true;
            }

            // Symmetrical blinking "PRESS ENTER TO START" flanking FIGHT!
            float promptAlpha = 0.65f + 0.35f * pulse;
            Color prevCol = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, promptAlpha);
            float promptW = 190f * scale;
            GUI.Label(new Rect(fightRect.x - promptW - 14f * scale, footY, promptW, footH), "PRESS ENTER TO START", _promptStyle);
            GUI.Label(new Rect(fightRect.xMax + 14f * scale, footY, promptW, footH), "PRESS ENTER TO START", _promptStyle);
            GUI.color = prevCol;

            // Sleek riveted ← MAIN MENU button on bottom-left
            Rect menuBtnRect = new Rect(sidePad, footY + 8f * scale, 136f * scale, footH - 16f * scale);
            if (DrawRivetedButton(menuBtnRect, "← MAIN MENU", false, _steelPlateGrad, new Color(0.65f, 0.62f, 0.56f, 0.9f), false, scale))
            {
                backToMenuClicked = true;
            }

            return fightClicked;
        }

        private void DrawFighterPanel(Rect panel, string headerTitle, string badgeText, bool isP1, ref int pickedId, float scale)
        {
            Color borderCol = isP1 ? new Color(0.56f, 0.60f, 0.66f, 0.95f) : new Color(0.76f, 0.24f, 0.24f, 0.95f);
            Color innerTint = isP1 ? new Color(0.08f, 0.07f, 0.06f, 0.90f) : new Color(0.10f, 0.05f, 0.06f, 0.90f);
            DrawRivetedFrame(panel, innerTint, borderCol, scale);

            // Header bar (Gold for P1, Crimson for P2)
            float headerH = 38f * scale;
            Rect headerRect = new Rect(panel.x + 4f * scale, panel.y + 4f * scale, panel.width - 8f * scale, headerH);
            GUI.DrawTexture(headerRect, isP1 ? _p1HeaderGrad : _p2HeaderGrad);
            GUI.Label(headerRect, headerTitle, _panelHeaderStyle);

            // Corner Role Badge ("1P" or "CPU"/"2P")
            float bW = 46f * scale;
            float bH = 24f * scale;
            Rect roleBadge = isP1
                ? new Rect(headerRect.xMax - bW - 10f * scale, headerRect.y + (headerH - bH) * 0.5f, bW, bH)
                : new Rect(headerRect.x + 10f * scale, headerRect.y + (headerH - bH) * 0.5f, bW, bH);
            DrawRect(roleBadge, isP1 ? new Color(0.76f, 0.52f, 0.14f, 0.95f) : new Color(0.78f, 0.16f, 0.16f, 0.95f));
            DrawBorder(roleBadge, new Color(1f, 0.88f, 0.56f, 0.85f), 1.5f);
            GUI.Label(roleBadge, badgeText, _badgeStyle);

            // Split panel interior: Portrait Side (42%) + Controls & Stats Side (58%)
            float pad = 12f * scale;
            float bodyY = headerRect.yMax + 8f * scale;
            float bodyH = panel.yMax - bodyY - pad;
            float innerW = panel.width - pad * 2f;
            float portraitW = innerW * 0.41f;
            float controlsW = innerW - portraitW - 10f * scale;

            Rect portraitRect = isP1
                ? new Rect(panel.x + pad, bodyY - 22f * scale, portraitW, bodyH + 22f * scale)
                : new Rect(panel.xMax - pad - portraitW, bodyY - 22f * scale, portraitW, bodyH + 22f * scale);

            Rect controlsRect = isP1
                ? new Rect(portraitRect.xMax + 10f * scale, bodyY, controlsW, bodyH)
                : new Rect(panel.x + pad, bodyY, controlsW, bodyH);

            // Draw Fighter Portrait
            DrawFighterPortrait(portraitRect, pickedId, isP1, scale);

            // 2-column Fighter Roster Buttons (scales cleanly for 4 or 6+ fighters!)
            int cols = 2;
            int rows = Mathf.CeilToInt(FighterRoster.COUNT / (float)cols);
            float btnGap = (rows > 2 ? 5f : 8f) * scale;
            float fBtnW = (controlsRect.width - btnGap * (cols - 1)) / cols;
            float fBtnH = (rows > 2 ? 32f : 44f) * scale;

            for (int i = 0; i < FighterRoster.COUNT; i++)
            {
                int col = i % cols;
                int row = i / cols;
                Rect br = new Rect(
                    controlsRect.x + col * (fBtnW + btnGap),
                    controlsRect.y + row * (fBtnH + btnGap),
                    fBtnW,
                    fBtnH);

                bool selected = pickedId == i;
                ref readonly var prof = ref FighterRoster.Get(i);
                Texture2D grad = selected ? (isP1 ? _goldActiveGrad : _redActiveGrad) : _steelPlateGrad;
                Color glowBorder = selected
                    ? (isP1 ? new Color(1.0f, 0.82f, 0.26f, 1f) : new Color(1.0f, 0.34f, 0.28f, 1f))
                    : new Color(0.55f, 0.58f, 0.65f, 0.9f);

                if (DrawRivetedButton(br, prof.Name, selected, grad, glowBorder, false, scale))
                {
                    pickedId = i;
                }

                if (selected)
                {
                    Rect tag = new Rect(br.x + 5f * scale, br.y + 3f * scale, 32f * scale, 15f * scale);
                    DrawRect(tag, isP1 ? new Color(0.85f, 0.58f, 0.14f, 0.96f) : new Color(0.82f, 0.16f, 0.16f, 0.96f));
                    GUI.Label(tag, badgeText, _badgeStyle);
                }
            }

            // Dark Beveled Stats Box below the roster buttons
            float statsY = controlsRect.y + rows * (fBtnH + btnGap) + 3f * scale;
            float statsH = Mathf.Max(60f * scale, controlsRect.yMax - statsY);
            Rect statsRect = new Rect(controlsRect.x, statsY, controlsRect.width, statsH);
            DrawRect(statsRect, new Color(0.05f, 0.05f, 0.06f, 0.86f));
            DrawBorder(statsRect, isP1 ? new Color(0.75f, 0.56f, 0.22f, 0.65f) : new Color(0.75f, 0.24f, 0.24f, 0.65f), 1.5f);

            ref readonly var p = ref FighterRoster.Get(pickedId);
            float sx = statsRect.x + 10f * scale;
            float sy = statsRect.y + 6f * scale;
            float sw = statsRect.width - 20f * scale;
            GUI.Label(new Rect(sx, sy, sw, 22f * scale), $"{p.Name} — {p.Archetype}", isP1 ? _statNameP1Style : _statNameP2Style);
            GUI.Label(new Rect(sx, sy + 23f * scale, sw, statsRect.height - 26f * scale),
                $"HP: {p.MaxHealth}   |   Speed: {p.WalkForwardSpeed}   |   Jump: {p.JumpVelY}\n" +
                $"Light: {p.Light.Damage}dmg ({p.Light.Startup}f)   |   Heavy: {p.Heavy.Damage}dmg ({p.Heavy.Startup}f)\n" +
                $"Fireball: {p.Fireball.Damage}dmg   |   Uppercut: {p.Uppercut.Damage}dmg\n" +
                $"Super: {p.Super.Damage}dmg",
                _statBodyStyle);
        }

        private void DrawFighterPortrait(Rect rect, int charId, bool isP1, float scale)
        {
            Texture2D card = null;
            if (charId == 0 && _ryujinCard != null) card = _ryujinCard;
            else if (charId == 1 && _kazeCard != null) card = _kazeCard;
            else if (charId == 2 && _kumikoCard != null) card = _kumikoCard;
            else if (charId == 3 && _voltCard != null) card = _voltCard;
            else if (charId == 4 && _sigmaCard != null) card = _sigmaCard;
            else if (charId == 5 && _gizmoCard != null) card = _gizmoCard;

            if (card != null)
            {
                GUI.DrawTexture(rect, card, ScaleMode.ScaleToFit);
                return;
            }

            // Styled arcade emblem portrait card for Kaze & Volt
            ref readonly var prof = ref FighterRoster.Get(charId);
            Rect cardRect = new Rect(rect.x + 6f * scale, rect.y + 24f * scale, rect.width - 12f * scale, rect.height - 30f * scale);
            DrawRect(cardRect, Color.Lerp(prof.SecondaryColor, Color.black, 0.35f));
            DrawRect(new Rect(cardRect.x + 6f * scale, cardRect.y + 6f * scale, cardRect.width - 12f * scale, cardRect.height - 12f * scale),
                new Color(prof.PrimaryColor.r, prof.PrimaryColor.g, prof.PrimaryColor.b, 0.28f));
            DrawBorder(cardRect, prof.EnergyColor, 2f);

            // Stylized glowing silhouette figure
            float cx = cardRect.center.x;
            float cy = cardRect.center.y;
            DrawRect(new Rect(cx - 24f * scale, cy - 68f * scale, 48f * scale, 48f * scale), prof.AccentColor);
            DrawRect(new Rect(cx - 38f * scale, cy - 16f * scale, 76f * scale, 72f * scale), prof.PrimaryColor);
            DrawRect(new Rect(cx - 34f * scale, cy + 56f * scale, 68f * scale, 18f * scale), prof.EnergyColor);

            GUI.Label(new Rect(cardRect.x, cardRect.yMax - 54f * scale, cardRect.width, 30f * scale), prof.Name, _archetypeCardTitle);
            GUI.Label(new Rect(cardRect.x, cardRect.yMax - 26f * scale, cardRect.width, 22f * scale), prof.Archetype.ToUpper(), _archetypeCardSub);
        }

        private bool DrawRivetedButton(Rect rect, string label, bool active, Texture2D grad, Color borderCol, bool showDot, float scale)
        {
            bool hovered = rect.Contains(Event.current.mousePosition);

            if (active || hovered)
            {
                DrawRect(new Rect(rect.x - 2f, rect.y - 2f, rect.width + 4f, rect.height + 4f),
                    new Color(borderCol.r, borderCol.g, borderCol.b, active ? 0.55f : 0.25f));
            }

            GUI.DrawTexture(rect, grad);
            DrawBorder(rect, borderCol, active ? 2.5f : 1.5f);

            // Corner metal rivets
            float rv = Mathf.Max(2f, 3f * scale);
            Color rivetCol = new Color(0.75f, 0.78f, 0.84f, 0.65f);
            DrawRect(new Rect(rect.x + 4f, rect.y + 4f, rv, rv), rivetCol);
            DrawRect(new Rect(rect.xMax - 4f - rv, rect.y + 4f, rv, rv), rivetCol);
            DrawRect(new Rect(rect.x + 4f, rect.yMax - 4f - rv, rv, rv), rivetCol);
            DrawRect(new Rect(rect.xMax - 4f - rv, rect.yMax - 4f - rv, rv, rv), rivetCol);

            if (showDot)
            {
                float d = Mathf.Max(6f, 8f * scale);
                DrawRect(new Rect(rect.x + 12f * scale, rect.center.y - d * 0.5f, d, d), new Color(1.0f, 0.90f, 0.45f, 1f));
            }

            return GUI.Button(rect, label, active ? _btnActiveTextStyle : _btnTextStyle);
        }

        private bool DrawFightActionButton(Rect rect, string label, float scale)
        {
            bool hovered = rect.Contains(Event.current.mousePosition);
            GUI.DrawTexture(rect, _fightBtnGrad);
            DrawBorder(rect, hovered ? Color.white : new Color(1.0f, 0.84f, 0.36f, 1f), 3f);

            float rv = 4f * scale;
            Color rivetCol = new Color(1f, 0.85f, 0.45f, 0.85f);
            DrawRect(new Rect(rect.x + 6f, rect.y + 6f, rv, rv), rivetCol);
            DrawRect(new Rect(rect.xMax - 6f - rv, rect.y + 6f, rv, rv), rivetCol);
            DrawRect(new Rect(rect.x + 6f, rect.yMax - 6f - rv, rv, rv), rivetCol);
            DrawRect(new Rect(rect.xMax - 6f - rv, rect.yMax - 6f - rv, rv, rv), rivetCol);

            return GUI.Button(rect, label, _fightBtnStyle);
        }

        private void DrawRivetedFrame(Rect rect, Color bgCol, Color borderCol, float scale)
        {
            DrawRect(rect, bgCol);
            DrawBorder(rect, borderCol, 3f);
            float rv = Mathf.Max(3f, 5f * scale);
            Color rivetCol = new Color(0.86f, 0.76f, 0.58f, 0.85f);
            DrawRect(new Rect(rect.x + 5f, rect.y + 5f, rv, rv), rivetCol);
            DrawRect(new Rect(rect.xMax - 5f - rv, rect.y + 5f, rv, rv), rivetCol);
            DrawRect(new Rect(rect.x + 5f, rect.yMax - 5f - rv, rv, rv), rivetCol);
            DrawRect(new Rect(rect.xMax - 5f - rv, rect.yMax - 5f - rv, rv, rv), rivetCol);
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

        private static Texture2D MakeHorizGrad(Color left, Color right)
        {
            var tex = new Texture2D(32, 2);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int x = 0; x < 32; x++)
            {
                Color c = Color.Lerp(left, right, x / 31f);
                tex.SetPixel(x, 0, c);
                tex.SetPixel(x, 1, c);
            }
            tex.Apply();
            return tex;
        }
    }
}
