using UnityEngine;
using FightingGame.Simulation;
using FightingGame.WebJoystick;

namespace FightingGame.View
{
    public enum SelectScreenPhase
    {
        CharacterSelect = 0,
        ArenaSelect = 1
    }

    /// <summary>
    /// Overhauled Fight-to-Conquer-style Character Select ("PILIH PETARUNG") and Arena Select ("PILIH ARENA").
    /// Features dark blueprint grid, split P1/P2 comic faceoff banners with glowing VS emblem,
    /// full-body animated fighter showcases standing on neon cyan/orange oval pedestals,
    /// SMA Patriot & SMA Budi Pekerti school roster boxes, random picker, slot toggle,
    /// plus a 4-stage comic Arena Selector (Rooftop Senja, Surabaya Neon, Gerbang Bali, Lapangan Sekolah).
    /// </summary>
    public class CharacterSelectUI
    {
        public static readonly string[] ArenaNames =
        {
            "ROOFTOP SENJA",
            "SURABAYA NEON",
            "GERBANG BALI",
            "LAPANGAN SEKOLAH"
        };

        public static readonly string[] ArenaResourcePaths =
        {
            "Stage/Stage_RooftopSenja_BG",
            "Stage/Stage_SurabayaNeon_BG",
            "Stage/Stage_GerbangBali_BG",
            "Stage/SchoolCourtyard_BG"
        };

        // Grouped school roster matching the reference's two-school layout:
        // SMA Patriot: 4 Murid (Patriot, Nerd Guy, Aisyah, Guitarist Bro) + 1 Guru (Kumiko)
        // SMA Budi Pekerti: 2 Murid (First Aid, Dance Machine) + 2 Guru (Math Teacher, Kepala Sekolah)
        private static readonly int[] PatriotStudents = { 0, 5, 3, 6 };
        private static readonly int[] PatriotTeachers = { 2 };
        private static readonly int[] BudiStudents = { 7, FighterRoster.DANCE_MACHINE_ID };
        private static readonly int[] BudiTeachers = { 4, 1 };

        // Left-to-right visual order across both school boxes for natural simultaneous P1/P2 cursor movement
        private static readonly int[] VisualRosterOrder = { 0, 5, 3, 6, 2, 7, FighterRoster.DANCE_MACHINE_ID, 4, 1 };

        public SelectScreenPhase Phase { get; private set; } = SelectScreenPhase.CharacterSelect;
        public bool P1Ready { get; private set; }
        public bool P2Ready { get; private set; }
        public bool IsQrOverlayOpen => _showingQrOverlay;

        private bool _pickingP2;
        private bool _showingQrOverlay;
        private float _autoAdvanceTimer = -1f;
        private bool _assetsLoaded;
        private Texture2D[] _fighterCards;
        private Texture2D[] _arenaTextures;
        private GUIStyle _textFieldStyle;

        public void ResetToCharacterSelect()
        {
            Phase = SelectScreenPhase.CharacterSelect;
            _pickingP2 = false;
            _showingQrOverlay = false;
            P1Ready = false;
            P2Ready = false;
            _autoAdvanceTimer = -1f;
        }

        public void OpenArenaSelectDirectly()
        {
            Phase = SelectScreenPhase.ArenaSelect;
            _showingQrOverlay = false;
            _autoAdvanceTimer = -1f;
        }

        /// <summary>
        /// Processes simultaneous P1 & P2 keyboard + Web Joystick navigation once per Unity frame.
        /// Returns true if Arena Select confirmed starting the fight.
        /// </summary>
        public bool UpdateInput(
            int modeIndex,
            ref int p1Pick,
            ref int p2Pick,
            ref int arenaIndex,
            out bool backToMenuRequested)
        {
            backToMenuRequested = false;
            WebMenuInput.SampleOncePerFrame();
            MenuPlayerPulse p1Web = WebMenuInput.P1;
            MenuPlayerPulse p2Web = WebMenuInput.P2;
            MenuPlayerPulse anyWeb = WebMenuInput.Any;
            bool webPause = FightInputReader.ConsumeWebPauseToggle();

            if (_showingQrOverlay)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace) || webPause)
                {
                    _showingQrOverlay = false;
                }
                return false;
            }

            if (Phase == SelectScreenPhase.ArenaSelect)
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A) || anyWeb.Left)
                {
                    arenaIndex = (arenaIndex - 1 + ArenaNames.Length) % ArenaNames.Length;
                }
                else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D) || anyWeb.Right)
                {
                    arenaIndex = (arenaIndex + 1) % ArenaNames.Length;
                }
                else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
                         Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J) ||
                         Input.GetKeyDown(KeyCode.Keypad1) || Input.GetKeyDown(KeyCode.U) || anyWeb.Confirm)
                {
                    return true;
                }
                else if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace) || anyWeb.Cancel)
                {
                    Phase = SelectScreenPhase.CharacterSelect;
                    P1Ready = false;
                    P2Ready = false;
                    _autoAdvanceTimer = -1f;
                }
                return false;
            }

            // ===== CHARACTER SELECT: SIMULTANEOUS 2-PLAYER SELECTION (NO TURNS!) =====
            bool p2WebConnected = WebJoystickServer.Instance != null && WebJoystickServer.Instance.IsSlotConnected(1);
            bool dualHuman = modeIndex == 1 || p2WebConnected;

            // Auto-advance timer once both players lock in
            if (_autoAdvanceTimer > 0f)
            {
                _autoAdvanceTimer -= Time.unscaledDeltaTime;
                if (_autoAdvanceTimer <= 0f)
                {
                    _autoAdvanceTimer = -1f;
                    Phase = SelectScreenPhase.ArenaSelect;
                    return false;
                }
            }

            // Global shortcuts
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                backToMenuRequested = true;
                return false;
            }
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                Phase = SelectScreenPhase.ArenaSelect;
                _autoAdvanceTimer = -1f;
                return false;
            }
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                _pickingP2 = !_pickingP2;
            }

            // --- PLAYER 1 SIMULTANEOUS CONTROLS (WASD + J/K/L OR Web Joystick P1) ---
            if (!P1Ready)
            {
                if (Input.GetKeyDown(KeyCode.A) || p1Web.Left)
                {
                    p1Pick = StepVisualRoster(p1Pick, -1);
                }
                else if (Input.GetKeyDown(KeyCode.D) || p1Web.Right)
                {
                    p1Pick = StepVisualRoster(p1Pick, 1);
                }
                else if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S) || p1Web.Up || p1Web.Down)
                {
                    p1Pick = ToggleSchoolPick(p1Pick);
                }

                if (Input.GetKeyDown(KeyCode.L) || p1Web.Special)
                {
                    p1Pick = UnityEngine.Random.Range(0, FighterRoster.COUNT);
                }
            }

            if (Input.GetKeyDown(KeyCode.J) || p1Web.Confirm)
            {
                if (!P1Ready)
                {
                    P1Ready = true;
                    if (!dualHuman)
                    {
                        Phase = SelectScreenPhase.ArenaSelect;
                        _autoAdvanceTimer = -1f;
                        return false;
                    }
                    else if (P2Ready)
                    {
                        _autoAdvanceTimer = 0.28f;
                    }
                }
                else if (P2Ready)
                {
                    Phase = SelectScreenPhase.ArenaSelect;
                    _autoAdvanceTimer = -1f;
                    return false;
                }
            }
            else if (Input.GetKeyDown(KeyCode.K) || p1Web.Cancel)
            {
                if (P1Ready)
                {
                    P1Ready = false;
                    _autoAdvanceTimer = -1f;
                }
            }

            // --- PLAYER 2 SIMULTANEOUS CONTROLS (Arrows + Num1/U, Num2/I, Num3/O OR Web Joystick P2) ---
            if (!P2Ready)
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow) || p2Web.Left)
                {
                    p2Pick = StepVisualRoster(p2Pick, -1);
                }
                else if (Input.GetKeyDown(KeyCode.RightArrow) || p2Web.Right)
                {
                    p2Pick = StepVisualRoster(p2Pick, 1);
                }
                else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) || p2Web.Up || p2Web.Down)
                {
                    p2Pick = ToggleSchoolPick(p2Pick);
                }

                if (Input.GetKeyDown(KeyCode.Keypad3) || Input.GetKeyDown(KeyCode.O) || p2Web.Special)
                {
                    p2Pick = UnityEngine.Random.Range(0, FighterRoster.COUNT);
                }
            }

            if (Input.GetKeyDown(KeyCode.Keypad1) || Input.GetKeyDown(KeyCode.U) || p2Web.Confirm)
            {
                if (!P2Ready)
                {
                    P2Ready = true;
                    if (dualHuman && P1Ready)
                    {
                        _autoAdvanceTimer = 0.28f;
                    }
                }
                else if (P1Ready)
                {
                    Phase = SelectScreenPhase.ArenaSelect;
                    _autoAdvanceTimer = -1f;
                    return false;
                }
            }
            else if (Input.GetKeyDown(KeyCode.Keypad2) || Input.GetKeyDown(KeyCode.I) || p2Web.Cancel)
            {
                if (P2Ready)
                {
                    P2Ready = false;
                    _autoAdvanceTimer = -1f;
                }
            }

            return false;
        }

        private static int StepVisualRoster(int currentCharId, int delta)
        {
            int idx = System.Array.IndexOf(VisualRosterOrder, currentCharId);
            if (idx < 0) idx = 0;
            idx = (idx + delta + VisualRosterOrder.Length) % VisualRosterOrder.Length;
            return VisualRosterOrder[idx];
        }

        private static int ToggleSchoolPick(int currentCharId)
        {
            int idx = System.Array.IndexOf(VisualRosterOrder, currentCharId);
            if (idx < 0) return VisualRosterOrder[0];
            // Patriot is indices 0..4 (5 slots), Budi Pekerti is indices 5..8 (4 slots)
            if (idx < 5)
            {
                int mapped = 5 + Mathf.Min(idx, 3);
                return VisualRosterOrder[mapped];
            }
            else
            {
                int mapped = Mathf.Min(idx - 5, 4);
                return VisualRosterOrder[mapped];
            }
        }

        private void EnsureInitialized(float scale)
        {
            ArcadeStyleUI.EnsureInit();

            if (!_assetsLoaded)
            {
                _assetsLoaded = true;
                _fighterCards = new Texture2D[FighterRoster.COUNT];
                _fighterCards[0] = Resources.Load<Texture2D>("UI/CharSelect_Ryujin");
                _fighterCards[1] = Resources.Load<Texture2D>("UI/CharSelect_Kaze");
                _fighterCards[2] = Resources.Load<Texture2D>("UI/CharSelect_Kumiko");
                _fighterCards[3] = Resources.Load<Texture2D>("UI/CharSelect_Aisyah");
                _fighterCards[4] = Resources.Load<Texture2D>("UI/CharSelect_Sigma");
                _fighterCards[5] = Resources.Load<Texture2D>("UI/CharSelect_Gizmo");
                _fighterCards[6] = Resources.Load<Texture2D>("UI/CharSelect_GuitaristBro");
                _fighterCards[FighterRoster.DANCE_MACHINE_ID] = Resources.Load<Texture2D>("UI/CharSelect_DanceMachine");
            _fighterCards[7] = Resources.Load<Texture2D>("UI/CharSelect_FirstAid");

                _arenaTextures = new Texture2D[ArenaResourcePaths.Length];
                for (int i = 0; i < ArenaResourcePaths.Length; i++)
                {
                    _arenaTextures[i] = Resources.Load<Texture2D>(ArenaResourcePaths[i]);
                }
            }

            if (_textFieldStyle == null)
            {
                _textFieldStyle = new GUIStyle(GUI.skin.textField)
                {
                    font = ArcadeStyleUI.BodyFont,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
            }
            _textFieldStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 18);
        }

        public bool Draw(
            ref int modeIndex,
            ref int cpuDiffIndex,
            ref int p1Pick,
            ref int p2Pick,
            ref int arenaIndex,
            ref int ggpoSlot,
            ref string localPortInput,
            ref string remoteIpInput,
            ref string remotePortInput,
            out bool backToMenuClicked)
        {
            backToMenuClicked = false;
            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);
            EnsureInitialized(scale);

            arenaIndex = Mathf.Clamp(arenaIndex, 0, ArenaNames.Length - 1);

            if (_showingQrOverlay)
            {
                ArcadeStyleUI.DrawBlueprintGrid(w, h);
                ArcadeStyleUI.DrawTopRightUtilities(w, scale);
                if (WebJoystickOverlayUI.DrawTopRightQrPill(w, scale))
                {
                    _showingQrOverlay = false;
                }
                if (WebJoystickOverlayUI.DrawModal(w, h, scale, useSpeechBubbleBack: false, drawDimBackdrop: true))
                {
                    _showingQrOverlay = false;
                }
                return false;
            }

            if (Phase == SelectScreenPhase.ArenaSelect)
            {
                return DrawArenaSelect(w, h, scale, p1Pick, p2Pick, ref arenaIndex);
            }

            return DrawCharacterSelect(
                w, h, scale,
                ref modeIndex, ref cpuDiffIndex,
                ref p1Pick, ref p2Pick,
                ref ggpoSlot, ref localPortInput, ref remoteIpInput, ref remotePortInput,
                out backToMenuClicked);
        }

        private bool DrawCharacterSelect(
            float w,
            float h,
            float scale,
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

            // 1. Dark Blueprint Grid Backdrop (#080916 + grid lines)
            ArcadeStyleUI.DrawBlueprintGrid(w, h);

            // 2. Top-Center Split Comic Faceoff Portraits + VS Emblem + PILIH PETARUNG + Mode Ribbon
            DrawSplitFaceoffHeader(w, h, scale, p1Pick, p2Pick, ref modeIndex);

            // 3. Top-Right Utility Buttons (Sound + Fullscreen + QR Joystick)
            ArcadeStyleUI.DrawTopRightUtilities(w, scale);
            if (WebJoystickOverlayUI.DrawTopRightQrPill(w, scale))
            {
                _showingQrOverlay = true;
            }

            // 4. Full-Body Fighter Showcases on Glowing Neon Pedestals (Left = P1, Right = P2/CPU)
            string p2RoleTag = (modeIndex == 0 || modeIndex == 2) ? "CPU" : "P2";
            DrawFighterShowcase(w, h, scale, p1Pick, isP1: true, roleTag: "P1", isReady: P1Ready);
            DrawFighterShowcase(w, h, scale, p2Pick, isP1: false, roleTag: p2RoleTag, isReady: P2Ready);

            // 5. Center Two-School Roster Cards (SMA PATRIOT & SMA BUDI PEKERTI)
            DrawSchoolRosterBoxes(w, h, scale, ref p1Pick, ref p2Pick, p2RoleTag);

            // 6. Center Random (?) MisBits Starburst Badge + GANTI CPU/P2 Toggle + Compact Mode/Difficulty/GGPO Strip
            float centerX = w * 0.5f;
            float randSize = Mathf.Clamp(72f * scale, 48f, 86f);
            float randY = h * 0.612f;
            Rect randRect = new Rect(centerX - randSize * 0.5f, randY, randSize, randSize);
            bool randHov = randRect.Contains(Event.current.mousePosition);
            if (ArcadeStyleUI.IconRandomDice != null)
            {
                float pop = randHov ? 1.12f : 1.0f;
                Rect dr = new Rect(
                    randRect.center.x - randRect.width * 0.5f * pop,
                    randRect.center.y - randRect.height * 0.5f * pop,
                    randRect.width * pop,
                    randRect.height * pop);
                GUI.DrawTexture(dr, ArcadeStyleUI.IconRandomDice, ScaleMode.ScaleToFit);
            }
            else
            {
                ArcadeStyleUI.DrawRect(new Rect(randRect.x + 3f, randRect.y + 4f, randRect.width, randRect.height), new Color(0f, 0f, 0f, 0.65f));
                ArcadeStyleUI.DrawRect(randRect, randHov ? Color.white : ArcadeStyleUI.Hex(0xA0BBFF));
                ArcadeStyleUI.DrawBorder(randRect, ArcadeStyleUI.InkBlack, 2.5f);
                ArcadeStyleUI.DrawBodyText(randRect, "?", Mathf.Clamp(Mathf.RoundToInt(38f * scale), 24, 46), ArcadeStyleUI.InkBlack, TextAnchor.MiddleCenter, italic: true);
            }
            if (GUI.Button(randRect, GUIContent.none, GUIStyle.none))
            {
                int pick = UnityEngine.Random.Range(0, FighterRoster.COUNT);
                if (_pickingP2) p2Pick = pick;
                else p1Pick = pick;
            }

            // GANTI CPU / GANTI P2 / PILIH P1 skewed orange toggle button + MisBits Swap Arrow Icon
            float togW = Mathf.Clamp(204f * scale, 146f, 248f);
            float togH = Mathf.Clamp(38f * scale, 28f, 46f);
            Rect togRect = new Rect(centerX - togW * 0.5f, randRect.yMax + 8f * scale, togW, togH);
            string togLabel = _pickingP2 ? "PILIH P1" : $"GANTI {p2RoleTag}";
            bool togClicked = ArcadeStyleUI.DrawSkewedButton(togRect, togLabel, _pickingP2, scale, orangeVariant: !_pickingP2, customFontSize: Mathf.Clamp(Mathf.RoundToInt(16f * scale), 11, 20));
            if (ArcadeStyleUI.IconSwap != null)
            {
                float swSz = togH * 0.64f;
                GUI.DrawTexture(new Rect(togRect.xMax - swSz - 16f * scale, togRect.center.y - swSz * 0.5f, swSz, swSz), ArcadeStyleUI.IconSwap, ScaleMode.ScaleToFit);
            }
            if (togClicked)
            {
                _pickingP2 = !_pickingP2;
            }

            // Compact inline AI Difficulty or GGPO P2P Config bar below toggle
            DrawModeSubConfigStrip(w, togRect.yMax + 8f * scale, scale, modeIndex, ref cpuDiffIndex, ref ggpoSlot, ref localPortInput, ref remoteIpInput, ref remotePortInput);

            // 7. Simultaneous 2P Control Hint + Enlarged Bottom Action Row
            ArcadeStyleUI.DrawBodyText(
                new Rect(0, h - Mathf.Clamp(102f * scale, 78f, 120f), w, 20f * scale),
                "P1: A/D · STICK P1 · J SIAP · L ACAK    |    P2: ←/→ · STICK P2 · U/J SIAP · O/L ACAK    |    KLIK KIRI P1 · KLIK KANAN P2",
                Mathf.Clamp(Mathf.RoundToInt(11.5f * scale), 8, 15),
                new Color(0.84f, 0.90f, 0.98f, 0.80f),
                TextAnchor.MiddleCenter);

            float footY = h - Mathf.Clamp(78f * scale, 58f, 94f);
            float backW = Mathf.Clamp(242f * scale, 175f, 300f);
            float nextW = Mathf.Clamp(330f * scale, 235f, 405f);
            float btnH = Mathf.Clamp(64f * scale, 46f, 76f);
            float gap = 20f * scale;
            float rowStartX = centerX - (backW + gap + nextW) * 0.5f;

            if (ArcadeStyleUI.DrawSkewedButton(new Rect(rowStartX, footY, backW, btnH), "KEMBALI", false, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(24f * scale), 16, 30)))
            {
                backToMenuClicked = true;
            }

            if (ArcadeStyleUI.DrawSkewedButton(new Rect(rowStartX + backW + gap, footY, nextW, btnH), "PILIH ARENA ►", true, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(24f * scale), 16, 30)))
            {
                Phase = SelectScreenPhase.ArenaSelect;
            }

            return false;
        }

        private void DrawSplitFaceoffHeader(float w, float h, float scale, int p1Pick, int p2Pick, ref int modeIndex)
        {
            float bandW = Mathf.Min(w * 0.66f, 840f * scale);
            float bandH = h * 0.435f;
            float leftX = (w - bandW) * 0.5f;
            float halfW = bandW * 0.5f;

            Rect p1FaceRect = new Rect(leftX, 0f, halfW, bandH);
            Rect p2FaceRect = new Rect(leftX + halfW, 0f, halfW, bandH);

            ref readonly var p1Prof = ref FighterRoster.Get(p1Pick);
            ref readonly var p2Prof = ref FighterRoster.Get(p2Pick);

            // Background tinted aura + dramatic zoomed portrait for P1 & P2
            DrawFaceoffHalf(p1FaceRect, p1Pick, p1Prof.EnergyColor, ArcadeStyleUI.P1Cyan, flipX: false, scale: scale);
            DrawFaceoffHalf(p2FaceRect, p2Pick, p2Prof.EnergyColor, ArcadeStyleUI.P2Orange, flipX: true, scale: scale);

            // Crisp dark ink center seam
            ArcadeStyleUI.DrawRect(new Rect(leftX + halfW - 2f, 0f, 4f, bandH), ArcadeStyleUI.InkBlack);

            // Top title: PILIH PETARUNG
            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, 6f * scale, w, 46f * scale),
                "PILIH PETARUNG",
                Mathf.Clamp(Mathf.RoundToInt(34f * scale), 20, 44),
                -2.5f,
                Color.white,
                strokePx: 3.2f * scale,
                hotDropShadow: true);

            // Rotated Yellow Mode Ribbon (clickable to cycle mode; SyncTest hidden from UI)
            string[] modeNames = { "LAWAN CPU", "DUEL LOKAL", "LAWAN CPU", "ONLINE GGPO" };
            string modeLabel = modeNames[Mathf.Clamp(modeIndex, 0, modeNames.Length - 1)];
            float ribW = Mathf.Clamp(152f * scale, 112f, 188f);
            float ribH = Mathf.Clamp(28f * scale, 22f, 34f);
            Rect ribRect = new Rect((w - ribW) * 0.5f, 54f * scale, ribW, ribH);
            ArcadeStyleUI.DrawModeRibbon(ribRect, modeLabel, scale, -3f);
            if (GUI.Button(ribRect, GUIContent.none, GUIStyle.none))
            {
                modeIndex = modeIndex == 0 ? 1 : (modeIndex == 1 ? 3 : 0);
            }

            // Center giant comic VS emblem
            float vsSize = Mathf.Clamp(102f * scale, 64f, 128f);
            Rect vsRect = new Rect((w - 190f * scale) * 0.5f, bandH * 0.34f, 190f * scale, vsSize);
            ArcadeStyleUI.DrawComicHeading(vsRect, "VS", Mathf.Clamp(Mathf.RoundToInt(84f * scale), 46, 108), -7f, ArcadeStyleUI.HotYellow, strokePx: 5.5f * scale, hotDropShadow: true);
        }

        private void DrawFaceoffHalf(Rect r, int charId, Color energyCol, Color sideCol, bool flipX, float scale)
        {
            // Vibrant saturated dark comic backing
            Color bg = Color.Lerp(energyCol, new Color(0.06f, 0.05f, 0.12f, 1f), 0.52f);
            ArcadeStyleUI.DrawRect(r, bg);

            Texture2D card = (charId >= 0 && charId < _fighterCards.Length) ? _fighterCards[charId] : null;
            if (card != null)
            {
                GUI.BeginGroup(r);
                Rect inner = new Rect(0f, -r.height * 0.04f, r.width, r.height * 1.18f);
                if (flipX)
                {
                    Matrix4x4 prevM = GUI.matrix;
                    GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), inner.center);
                    GUI.DrawTexture(inner, card, ScaleMode.ScaleAndCrop);
                    GUI.matrix = prevM;
                }
                else
                {
                    GUI.DrawTexture(inner, card, ScaleMode.ScaleAndCrop);
                }
                // Subtle horizontal CRT/comic scanline overlay
                GUI.DrawTextureWithTexCoords(new Rect(0, 0, r.width, r.height), ArcadeStyleUI.ScanlineTex,
                    new Rect(0, 0, 1f, r.height / 4f), true);
                GUI.EndGroup();
            }

            // Subtle dark vignette at top for readability of PILIH PETARUNG
            ArcadeStyleUI.DrawRect(new Rect(r.x, r.y, r.width, 56f * scale), new Color(0.04f, 0.03f, 0.08f, 0.45f));
            // Bold cyan/orange bottom accent rim (inset 0 -4px var(--p1/--p2))
            ArcadeStyleUI.DrawRect(new Rect(r.x, r.yMax - 4f * scale, r.width, 4f * scale), sideCol);
        }

        private void DrawFighterShowcase(float w, float h, float scale, int charId, bool isP1, string roleTag, bool isReady)
        {
            ref readonly var prof = ref FighterRoster.Get(charId);
            float sideMargin = w * 0.025f;
            float areaW = w * 0.25f;
            float areaX = isP1 ? sideMargin : (w - sideMargin - areaW);

            // Neon-rimmed oval pedestal near bottom-left / bottom-right
            float pedW = Mathf.Min(areaW * 1.02f, 290f * scale);
            float pedH = Mathf.Clamp(68f * scale, 46f, 84f);
            float pedX = areaX + (areaW - pedW) * 0.5f;
            float pedY = h * 0.775f;
            Rect pedRect = new Rect(pedX, pedY, pedW, pedH);
            GUI.DrawTexture(pedRect, isP1 ? ArcadeStyleUI.PedestalP1 : ArcadeStyleUI.PedestalP2, ScaleMode.StretchToFill);

            // Animated Full-Body Fighter Idle Sprite standing directly on the pedestal!
            var spriteSet = FighterSpriteLibrary.GetSet(charId);
            float spriteH = h * 0.54f;
            float spriteW = spriteH * 0.92f;
            float bob = Mathf.Sin(Time.unscaledTime * 3.0f + (isP1 ? 0f : 1.5f)) * 4f * scale;
            Rect spriteRect = new Rect(
                pedRect.center.x - spriteW * 0.5f,
                pedRect.center.y - spriteH * 0.89f + bob,
                spriteW,
                spriteH);

            if (spriteSet != null && spriteSet.IsValid && spriteSet.Idle.Length > 0)
            {
                // All 9 fighters now use 12-frame sprite sheets driven at true 12 FPS!
                const float idleFps = 12f;
                int frameIdx = Mathf.FloorToInt(Time.unscaledTime * idleFps) % spriteSet.Idle.Length;
                Sprite sp = spriteSet.Idle[frameIdx];
                DrawUnitySpriteInGUI(spriteRect, sp, flipX: !isP1);
            }
            else if (charId >= 0 && charId < _fighterCards.Length && _fighterCards[charId] != null)
            {
                GUI.DrawTexture(spriteRect, _fighterCards[charId], ScaleMode.ScaleToFit);
            }

            // Bold comic "SIAP! ✓" lock-in ribbon when player confirms their fighter!
            if (isReady)
            {
                float rW = Mathf.Clamp(160f * scale, 112f, 200f);
                float rH = Mathf.Clamp(34f * scale, 24f, 42f);
                Rect readyRect = new Rect(pedRect.center.x - rW * 0.5f, pedRect.y - rH * 1.15f, rW, rH);
                ArcadeStyleUI.DrawModeRibbon(readyRect, $"{roleTag} SIAP! ✓", scale, isP1 ? -4f : 4f, ArcadeStyleUI.StaminaMint);
            }

            // Bottom Fighter Nameplate: [P1] / [CPU] tag + Big Glowing Stroked Name
            float nameY = pedRect.yMax + 2f * scale;
            float nameH = 44f * scale;
            Color accent = isP1 ? ArcadeStyleUI.P1Cyan : ArcadeStyleUI.P2Orange;
            float nameScaleFactor = prof.Name.Length > 9 ? Mathf.Clamp(9.5f / prof.Name.Length, 0.68f, 1f) : 1f;
            int nameFs = Mathf.Clamp(Mathf.RoundToInt(38f * nameScaleFactor * scale), 18, 48);

            float badgeW = Mathf.Clamp((roleTag.Length * 11f + 16f) * scale, 36f * scale, 78f * scale);
            float badgeH = 26f * scale;

            if (isP1)
            {
                Rect bRect = new Rect(pedRect.x + 8f * scale, nameY + 8f * scale, badgeW, badgeH);
                ArcadeStyleUI.DrawRect(bRect, accent);
                ArcadeStyleUI.DrawBodyText(bRect, roleTag, Mathf.Clamp(Mathf.RoundToInt(16f * scale), 11, 21), ArcadeStyleUI.InkBlack, TextAnchor.MiddleCenter, italic: true);

                Rect nRect = new Rect(bRect.xMax + 8f * scale, nameY, areaW - badgeW, nameH);
                DrawNeonGlowName(nRect, prof.Name, nameFs, accent, TextAnchor.MiddleLeft);
                ArcadeStyleUI.DrawBodyText(new Rect(bRect.xMax + 10f * scale, nameY + 38f * scale, areaW, 20f * scale),
                    $"{prof.Archetype.ToUpperInvariant()}  ·  HP {prof.MaxHealth}",
                    Mathf.Clamp(Mathf.RoundToInt(12f * scale), 9, 15),
                    new Color(0.76f, 0.94f, 0.98f, 0.85f),
                    TextAnchor.MiddleLeft);
            }
            else
            {
                Rect bRect = new Rect(pedRect.x - 4f * scale, nameY + 8f * scale, badgeW, badgeH);
                ArcadeStyleUI.DrawRect(bRect, accent);
                ArcadeStyleUI.DrawBodyText(bRect, roleTag, Mathf.Clamp(Mathf.RoundToInt(16f * scale), 11, 21), ArcadeStyleUI.InkBlack, TextAnchor.MiddleCenter, italic: true);

                Rect nRect = new Rect(bRect.xMax + 8f * scale, nameY, areaW, nameH);
                DrawNeonGlowName(nRect, prof.Name, nameFs, accent, TextAnchor.MiddleLeft);
                ArcadeStyleUI.DrawBodyText(new Rect(bRect.xMax + 10f * scale, nameY + 38f * scale, areaW, 20f * scale),
                    $"{prof.Archetype.ToUpperInvariant()}  ·  HP {prof.MaxHealth}",
                    Mathf.Clamp(Mathf.RoundToInt(12f * scale), 9, 15),
                    new Color(1.0f, 0.84f, 0.72f, 0.85f),
                    TextAnchor.MiddleLeft);
            }
        }

        private static void DrawNeonGlowName(Rect r, string name, int fontSize, Color glowColor, TextAnchor align)
        {
            // Subtle colored halo behind white comic name (matches cyan/orange outlined GUITAR BOY / MATH TEACHER)
            ArcadeStyleUI.DrawOutlinedText(new Rect(r.x + 2f, r.y + 2f, r.width, r.height), name, fontSize, glowColor, true, align, 2.5f, italic: true);
            ArcadeStyleUI.DrawOutlinedText(r, name, fontSize, Color.white, true, align, 2.2f, italic: true);
        }

        private void DrawSchoolRosterBoxes(float w, float h, float scale, ref int p1Pick, ref int p2Pick, string p2RoleTag)
        {
            float tileSize = Mathf.Clamp(64f * scale, 44f, 80f);
            float tileGap = 6f * scale;
            float groupGap = 12f * scale;
            float boxPad = 9f * scale;
            float tabH = 24f * scale;
            float subLblH = 20f * scale;

            // SMA PATRIOT width: 3 Murid + gap + 1 Guru
            float patriotStudW = PatriotStudents.Length * tileSize + Mathf.Max(0, PatriotStudents.Length - 1) * tileGap;
            float patriotTeachW = PatriotTeachers.Length * tileSize + Mathf.Max(0, PatriotTeachers.Length - 1) * tileGap;
            float patriotInnerW = patriotStudW + groupGap + patriotTeachW;
            float patriotW = patriotInnerW + boxPad * 2f;

            // SMA BUDI PEKERTI width: 2 Murid + gap + 2 Guru
            float budiStudW = BudiStudents.Length * tileSize + Mathf.Max(0, BudiStudents.Length - 1) * tileGap;
            float budiTeachW = BudiTeachers.Length * tileSize + Mathf.Max(0, BudiTeachers.Length - 1) * tileGap;
            float budiInnerW = budiStudW + groupGap + budiTeachW;
            float budiW = budiInnerW + boxPad * 2f;

            float boxesGap = 12f * scale;
            float totalW = patriotW + boxesGap + budiW;
            float startX = (w - totalW) * 0.5f;
            float boxY = h * 0.442f;
            float boxH = subLblH + tileSize + boxPad * 2f + 4f * scale;

            // --- BOX 1: SMA PATRIOT (Gold #FFCA18 tab + #F6BF22 border) ---
            Rect pTab = new Rect(startX, boxY - tabH + 2f, Mathf.Min(175f * scale, patriotW * 0.65f), tabH);
            GUI.DrawTexture(pTab, ArcadeStyleUI.TabPatriot, ScaleMode.StretchToFill);
            ArcadeStyleUI.DrawBodyText(new Rect(pTab.x + 10f * scale, pTab.y, pTab.width - 16f * scale, pTab.height),
                "SMA PATRIOT", Mathf.Clamp(Mathf.RoundToInt(14.5f * scale), 10, 19), ArcadeStyleUI.Hex(0x0B0C1E), TextAnchor.MiddleLeft, italic: true);

            Rect pBox = new Rect(startX, boxY, patriotW, boxH);
            ArcadeStyleUI.DrawRect(pBox, new Color(0.043f, 0.047f, 0.118f, 0.96f));
            ArcadeStyleUI.DrawBorder(pBox, ArcadeStyleUI.PatriotBorder, 2f);

            ArcadeStyleUI.DrawBodyText(new Rect(pBox.x + boxPad, pBox.y + 4f * scale, patriotStudW, subLblH),
                "4 MURID", Mathf.Clamp(Mathf.RoundToInt(13.5f * scale), 9, 17), ArcadeStyleUI.PatriotSub, TextAnchor.MiddleCenter, italic: true);
            ArcadeStyleUI.DrawBodyText(new Rect(pBox.x + boxPad + patriotStudW + groupGap, pBox.y + 4f * scale, patriotTeachW, subLblH),
                "GURU", Mathf.Clamp(Mathf.RoundToInt(13.5f * scale), 9, 17), ArcadeStyleUI.PatriotSub, TextAnchor.MiddleCenter, italic: true);

            float tileY = pBox.y + subLblH + 6f * scale;
            for (int i = 0; i < PatriotStudents.Length; i++)
            {
                Rect tr = new Rect(pBox.x + boxPad + i * (tileSize + tileGap), tileY, tileSize, tileSize);
                DrawRosterTile(tr, PatriotStudents[i], ref p1Pick, ref p2Pick, p2RoleTag, scale);
            }
            for (int i = 0; i < PatriotTeachers.Length; i++)
            {
                Rect tr = new Rect(pBox.x + boxPad + patriotStudW + groupGap + i * (tileSize + tileGap), tileY, tileSize, tileSize);
                DrawRosterTile(tr, PatriotTeachers[i], ref p1Pick, ref p2Pick, p2RoleTag, scale);
            }

            // --- BOX 2: SMA BUDI PEKERTI (Cyan #54DFEC tab + border) ---
            float budiX = pBox.xMax + boxesGap;
            Rect bTab = new Rect(budiX, boxY - tabH + 2f, Mathf.Min(182f * scale, budiW), tabH);
            GUI.DrawTexture(bTab, ArcadeStyleUI.TabBudi, ScaleMode.StretchToFill);
            ArcadeStyleUI.DrawBodyText(new Rect(bTab.x + 10f * scale, bTab.y, bTab.width - 14f * scale, bTab.height),
                "SMA BUDI PEKERTI", Mathf.Clamp(Mathf.RoundToInt(13.5f * scale), 9, 18), ArcadeStyleUI.Hex(0x0B0C1E), TextAnchor.MiddleLeft, italic: true);

            Rect bBox = new Rect(budiX, boxY, budiW, boxH);
            ArcadeStyleUI.DrawRect(bBox, new Color(0.043f, 0.047f, 0.118f, 0.96f));
            ArcadeStyleUI.DrawBorder(bBox, ArcadeStyleUI.BudiCyan, 2f);

            ArcadeStyleUI.DrawBodyText(new Rect(bBox.x + boxPad, bBox.y + 4f * scale, budiStudW, subLblH),
                "2 MURID", Mathf.Clamp(Mathf.RoundToInt(13.5f * scale), 9, 17), ArcadeStyleUI.BudiSub, TextAnchor.MiddleCenter, italic: true);
            ArcadeStyleUI.DrawBodyText(new Rect(bBox.x + boxPad + budiStudW + groupGap, bBox.y + 4f * scale, budiTeachW, subLblH),
                "2 GURU", Mathf.Clamp(Mathf.RoundToInt(13.5f * scale), 9, 17), ArcadeStyleUI.BudiSub, TextAnchor.MiddleCenter, italic: true);

            for (int i = 0; i < BudiStudents.Length; i++)
            {
                Rect tr = new Rect(bBox.x + boxPad + i * (tileSize + tileGap), tileY, tileSize, tileSize);
                DrawRosterTile(tr, BudiStudents[i], ref p1Pick, ref p2Pick, p2RoleTag, scale);
            }
            for (int i = 0; i < BudiTeachers.Length; i++)
            {
                Rect tr = new Rect(bBox.x + boxPad + budiStudW + groupGap + i * (tileSize + tileGap), tileY, tileSize, tileSize);
                DrawRosterTile(tr, BudiTeachers[i], ref p1Pick, ref p2Pick, p2RoleTag, scale);
            }
        }

        private void DrawRosterTile(Rect r, int charId, ref int p1Pick, ref int p2Pick, string p2RoleTag, float scale)
        {
            bool isP1Sel = p1Pick == charId;
            bool isP2Sel = p2Pick == charId;
            bool hov = r.Contains(Event.current.mousePosition);

            // Outer cyan/orange neon glow when selected (split cyan + orange if BOTH P1 & P2 hover same tile!)
            if (isP1Sel && isP2Sel)
            {
                float hw = (r.width + 6f) * 0.5f;
                ArcadeStyleUI.DrawRect(new Rect(r.x - 3f, r.y - 3f, hw, r.height + 6f), new Color(ArcadeStyleUI.P1Cyan.r, ArcadeStyleUI.P1Cyan.g, ArcadeStyleUI.P1Cyan.b, 0.72f));
                ArcadeStyleUI.DrawRect(new Rect(r.x - 3f + hw, r.y - 3f, hw, r.height + 6f), new Color(ArcadeStyleUI.P2Orange.r, ArcadeStyleUI.P2Orange.g, ArcadeStyleUI.P2Orange.b, 0.72f));
            }
            else if (isP1Sel || isP2Sel || hov)
            {
                Color glowCol = isP1Sel ? ArcadeStyleUI.P1Cyan : (isP2Sel ? ArcadeStyleUI.P2Orange : ArcadeStyleUI.AccentYellow);
                ArcadeStyleUI.DrawRect(new Rect(r.x - 3f, r.y - 3f, r.width + 6f, r.height + 6f), new Color(glowCol.r, glowCol.g, glowCol.b, 0.55f));
            }

            ArcadeStyleUI.DrawRect(r, ArcadeStyleUI.Hex(0x141628));

            Texture2D card = (charId >= 0 && charId < _fighterCards.Length) ? _fighterCards[charId] : null;
            if (card != null)
            {
                GUI.DrawTexture(r, card, ScaleMode.ScaleAndCrop);
            }
            else
            {
                ref readonly var prof = ref FighterRoster.Get(charId);
                ArcadeStyleUI.DrawRect(r, prof.PrimaryColor);
                ArcadeStyleUI.DrawBodyText(r, prof.Name, Mathf.Clamp(Mathf.RoundToInt(12f * scale), 9, 15), Color.white, TextAnchor.MiddleCenter);
            }

            Color borderCol = isP1Sel ? ArcadeStyleUI.Hex(0x00EFFF)
                            : isP2Sel ? ArcadeStyleUI.P2Orange
                            : (hov ? Color.white : new Color(0.85f, 0.85f, 0.92f, 0.35f));
            ArcadeStyleUI.DrawBorder(r, borderCol, (isP1Sel || isP2Sel) ? 2.5f : 1.5f);

            // Corner selection tags (P1 bottom-left in cyan, CPU/P2 bottom-right in orange)
            int tagFs = Mathf.Clamp(Mathf.RoundToInt(11.5f * scale), 8, 14);
            if (isP1Sel)
            {
                Rect t1 = new Rect(r.x + 2f, r.yMax - 18f * scale, 26f * scale, 16f * scale);
                ArcadeStyleUI.DrawRect(t1, ArcadeStyleUI.P1Cyan);
                ArcadeStyleUI.DrawBodyText(t1, "P1", tagFs, ArcadeStyleUI.InkBlack, TextAnchor.MiddleCenter, italic: true);
            }
            if (isP2Sel)
            {
                float tw = Mathf.Max(28f * scale, p2RoleTag.Length * 9f * scale + 6f * scale);
                Rect t2 = new Rect(r.xMax - tw - 2f, r.yMax - 18f * scale, tw, 16f * scale);
                ArcadeStyleUI.DrawRect(t2, ArcadeStyleUI.P2Orange);
                ArcadeStyleUI.DrawBodyText(t2, p2RoleTag, tagFs, ArcadeStyleUI.InkBlack, TextAnchor.MiddleCenter, italic: true);
            }

            // Direct mouse selection: Right-Click ALWAYS picks P2 immediately (no turn-taking!), Left-Click picks P1 (or P2 if toggled)
            if (hov && Event.current.type == EventType.MouseDown && Event.current.button == 1)
            {
                p2Pick = charId;
                P2Ready = false;
                _autoAdvanceTimer = -1f;
                Event.current.Use();
            }
            else if (GUI.Button(r, GUIContent.none, GUIStyle.none))
            {
                if (_pickingP2)
                {
                    p2Pick = charId;
                    P2Ready = false;
                }
                else
                {
                    p1Pick = charId;
                    P1Ready = false;
                }
                _autoAdvanceTimer = -1f;
            }
        }

        private void DrawModeSubConfigStrip(
            float w,
            float y,
            float scale,
            int modeIndex,
            ref int cpuDiffIndex,
            ref int ggpoSlot,
            ref string localPortInput,
            ref string remoteIpInput,
            ref string remotePortInput)
        {
            float cx = w * 0.5f;
            float h = 28f * scale;
            int lblFs = Mathf.Clamp(Mathf.RoundToInt(13f * scale), 10, 16);

            if (modeIndex == 0 || modeIndex == 2)
            {
                // Compact CPU AI Difficulty selector: EASY | NORMAL | HARD
                string[] diffs = { "MUDAH", "NORMAL", "SULIT" };
                float bw = 72f * scale;
                float gap = 8f * scale;
                float totalW = 62f * scale + 3 * bw + 2 * gap;
                float x = cx - totalW * 0.5f;

                ArcadeStyleUI.DrawBodyText(new Rect(x, y, 58f * scale, h), "CPU AI:", lblFs, ArcadeStyleUI.PatriotSub, TextAnchor.MiddleRight);
                x += 62f * scale;
                for (int i = 0; i < 3; i++)
                {
                    Rect br = new Rect(x + i * (bw + gap), y, bw, h);
                    if (ArcadeStyleUI.DrawSkewedButton(br, diffs[i], cpuDiffIndex == i, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(12f * scale), 9, 15)))
                    {
                        cpuDiffIndex = i;
                    }
                }
            }
            else if (modeIndex == 3)
            {
                // Compact GGPO P2P Network Config Strip
                float barW = Mathf.Min(560f * scale, w * 0.52f);
                Rect bar = new Rect(cx - barW * 0.5f, y - 2f * scale, barW, h + 6f * scale);
                ArcadeStyleUI.DrawAccentCard(bar, scale * 0.7f, ArcadeStyleUI.P1Cyan);

                float x = bar.x + 12f * scale;
                float bh = h - 2f * scale;
                if (ArcadeStyleUI.DrawSkewedButton(new Rect(x, y, 70f * scale, bh), "HOST", ggpoSlot == 0, scale, customFontSize: lblFs - 1)) ggpoSlot = 0;
                x += 76f * scale;
                if (ArcadeStyleUI.DrawSkewedButton(new Rect(x, y, 70f * scale, bh), "GUEST", ggpoSlot == 1, scale, customFontSize: lblFs - 1)) ggpoSlot = 1;
                x += 80f * scale;

                ArcadeStyleUI.DrawBodyText(new Rect(x, y, 36f * scale, bh), "Port:", lblFs - 1, Color.white, TextAnchor.MiddleLeft);
                x += 36f * scale;
                localPortInput = GUI.TextField(new Rect(x, y + 2f, 52f * scale, bh - 4f), localPortInput, _textFieldStyle);
                x += 60f * scale;

                ArcadeStyleUI.DrawBodyText(new Rect(x, y, 22f * scale, bh), "IP:", lblFs - 1, Color.white, TextAnchor.MiddleLeft);
                x += 22f * scale;
                remoteIpInput = GUI.TextField(new Rect(x, y + 2f, 108f * scale, bh - 4f), remoteIpInput, _textFieldStyle);
                x += 116f * scale;

                ArcadeStyleUI.DrawBodyText(new Rect(x, y, 14f * scale, bh), ":", lblFs - 1, Color.white, TextAnchor.MiddleCenter);
                x += 14f * scale;
                remotePortInput = GUI.TextField(new Rect(x, y + 2f, 52f * scale, bh - 4f), remotePortInput, _textFieldStyle);
            }
        }

        private bool DrawArenaSelect(float w, float h, float scale, int p1Pick, int p2Pick, ref int arenaIndex)
        {
            bool startFight = false;

            // 1. Live Full-Bleed Preview of Selected Arena Backdrop + Dim Veil (matching step_20.png!)
            Texture2D activeBg = _arenaTextures[arenaIndex] ?? _arenaTextures[0];
            if (activeBg != null)
            {
                GUI.DrawTexture(new Rect(0, 0, w, h), activeBg, ScaleMode.ScaleAndCrop);
            }
            else
            {
                ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), ArcadeStyleUI.BgDark);
            }
            ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), new Color(0.031f, 0.024f, 0.063f, 0.72f));

            // 2. Top-Right Utility Icons + QR Joystick
            ArcadeStyleUI.DrawTopRightUtilities(w, scale);
            if (WebJoystickOverlayUI.DrawTopRightQrPill(w, scale))
            {
                _showingQrOverlay = true;
            }

            // 3. Matchup Yellow Ribbon ("RYUJIN VS KUMIKO") + Comic Heading ("PILIH ARENA")
            ref readonly var p1Prof = ref FighterRoster.Get(p1Pick);
            ref readonly var p2Prof = ref FighterRoster.Get(p2Pick);
            string matchup = $"{p1Prof.Name}  VS  {p2Prof.Name}";
            float ribW = Mathf.Clamp(300f * scale, 210f, 380f);
            float ribH = Mathf.Clamp(32f * scale, 24f, 38f);
            ArcadeStyleUI.DrawModeRibbon(new Rect((w - ribW) * 0.5f, h * 0.145f, ribW, ribH), matchup, scale, -2.5f);

            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, h * 0.21f, w, 74f * scale),
                "PILIH ARENA",
                Mathf.Clamp(Mathf.RoundToInt(64f * scale), 36, 82),
                -3.5f,
                Color.white,
                strokePx: 4.5f * scale,
                hotDropShadow: true);

            // 4. Horizontal Row of Skewed Arena Cards (matching step_20.png!)
            int count = ArenaNames.Length;
            float sidePad = w * 0.055f;
            float cardGap = 18f * scale;
            float cardW = (w - sidePad * 2f - cardGap * (count - 1)) / count;
            float cardH = Mathf.Min(h * 0.36f, cardW * 0.88f);
            float cardY = h * 0.385f;

            for (int i = 0; i < count; i++)
            {
                Rect baseRect = new Rect(sidePad + i * (cardW + cardGap), cardY, cardW, cardH);
                bool selected = arenaIndex == i;
                bool hovered = baseRect.Contains(Event.current.mousePosition);
                if (hovered && Event.current.type == EventType.MouseDown && Event.current.button == 0)
                {
                    if (selected) startFight = true;
                    arenaIndex = i;
                }

                float pop = selected ? 1.045f : (hovered ? 1.02f : 1.0f);
                Rect cr = new Rect(
                    baseRect.center.x - baseRect.width * 0.5f * pop,
                    baseRect.center.y - baseRect.height * 0.5f * pop,
                    baseRect.width * pop,
                    baseRect.height * pop);

                Matrix4x4 prev = GUI.matrix;
                ArcadeStyleUI.ApplyHorizontalSkew(cr.center, -4.5f);

                // Drop shadow + border (#FFE500 glowing yellow when active, #080809 dark otherwise)
                ArcadeStyleUI.DrawRect(new Rect(cr.x + 5f, cr.y + 6f, cr.width, cr.height), new Color(0f, 0f, 0f, 0.72f));
                Color frameCol = selected ? ArcadeStyleUI.Hex(0xFFE500) : (hovered ? Color.white : ArcadeStyleUI.InkBlack);
                float borderT = selected ? 4.5f : 3f;
                ArcadeStyleUI.DrawRect(new Rect(cr.x - borderT, cr.y - borderT, cr.width + borderT * 2f, cr.height + borderT * 2f), frameCol);

                // Stage image preview (top 78%) + dark name plate (bottom 22%)
                float imgH = cr.height * 0.77f;
                Rect imgRect = new Rect(cr.x, cr.y, cr.width, imgH);
                if (_arenaTextures[i] != null)
                {
                    GUI.DrawTexture(imgRect, _arenaTextures[i], ScaleMode.ScaleAndCrop);
                }
                else
                {
                    ArcadeStyleUI.DrawRect(imgRect, ArcadeStyleUI.Hex(0x191826));
                }

                Rect titleBar = new Rect(cr.x, imgRect.yMax, cr.width, cr.height - imgH);
                ArcadeStyleUI.DrawRect(titleBar, ArcadeStyleUI.Hex(0x0B0A10));
                ArcadeStyleUI.DrawOutlinedText(
                    titleBar,
                    ArenaNames[i],
                    Mathf.Clamp(Mathf.RoundToInt(22f * scale), 13, 28),
                    selected ? ArcadeStyleUI.Hex(0xFFE500) : Color.white,
                    useDisplayFont: true,
                    align: TextAnchor.MiddleCenter,
                    outlinePx: 1.8f,
                    italic: true);

                GUI.matrix = prev;

                if (GUI.Button(baseRect, GUIContent.none, GUIStyle.none))
                {
                    arenaIndex = i;
                }
            }

            // 5. Enlarged Bottom Centered Action Row: KEMBALI + BERTARUNG ►
            float footY = cardY + cardH + 26f * scale;
            float backW = Mathf.Clamp(242f * scale, 175f, 300f);
            float fightW = Mathf.Clamp(330f * scale, 235f, 405f);
            float btnH = Mathf.Clamp(64f * scale, 46f, 76f);
            float gap = 20f * scale;
            float startX = (w - (backW + gap + fightW)) * 0.5f;

            if (ArcadeStyleUI.DrawSkewedButton(new Rect(startX, footY, backW, btnH), "KEMBALI", false, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(24f * scale), 16, 30)))
            {
                Phase = SelectScreenPhase.CharacterSelect;
                P1Ready = false;
                P2Ready = false;
                _autoAdvanceTimer = -1f;
            }

            if (ArcadeStyleUI.DrawSkewedButton(new Rect(startX + backW + gap, footY, fightW, btnH), "BERTARUNG ►", true, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(24f * scale), 16, 30)))
            {
                startFight = true;
            }

            return startFight;
        }

        private static void DrawUnitySpriteInGUI(Rect dest, Sprite sprite, bool flipX)
        {
            if (sprite == null || sprite.texture == null) return;
            Texture2D tex = sprite.texture;
            Rect tr = sprite.textureRect;
            Vector2 offset = sprite.textureRectOffset;
            Vector2 pivot = sprite.pivot;
            float ppu = Mathf.Max(1f, sprite.pixelsPerUnit);

            // Use a constant world-unit scale (based on pixelsPerUnit) rather than stretching each
            // frame's tight textureRect to dest.height — prevents crouched/bouncing idle frames from
            // zooming up and keeps every hero at their exact proportional world size (matching Dance Machine!).
            const float REF_WORLD_HEIGHT = 2.15f;
            float scalePx = (dest.height / REF_WORLD_HEIGHT) / ppu;

            float drawW = tr.width * scalePx;
            float drawH = tr.height * scalePx;
            float leftPx = offset.x - pivot.x;
            float topPx = (offset.y - pivot.y) + tr.height;

            Rect fitted = new Rect(
                dest.center.x + leftPx * scalePx,
                dest.yMax - topPx * scalePx,
                drawW,
                drawH);

            float u0 = tr.x / tex.width;
            float v0 = tr.y / tex.height;
            float uw = tr.width / tex.width;
            float vh = tr.height / tex.height;
            Rect uv = new Rect(u0, v0, uw, vh);

            if (flipX)
            {
                Matrix4x4 prevM = GUI.matrix;
                GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), new Vector2(dest.center.x, fitted.center.y));
                GUI.DrawTextureWithTexCoords(fitted, tex, uv, true);
                GUI.matrix = prevM;
            }
            else
            {
                GUI.DrawTextureWithTexCoords(fitted, tex, uv, true);
            }
        }
    }
}
