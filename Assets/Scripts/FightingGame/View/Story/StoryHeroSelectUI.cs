using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    /// <summary>
    /// Story Mode Hero Selection screen:
    /// - Shows the complete 9-character school roster (SMA Patriot & SMA Budi Pekerti)
    /// - ONLY 3 heroes are unlocked & selectable: PATRIOT (0), NERD GUY (5), AISYAH (3)
    /// - All other 6 heroes are LOCKED, rendered with true grayscale icons + padlock overlay
    /// - Displays the selected hero's full-body idle sprite, Story Motivation Bio, and Kepala Sekolah boss target banner
    /// </summary>
    public class StoryHeroSelectUI
    {
        private static readonly int[] PatriotStudents = { 0, 5, 3, 6 };
        private static readonly int[] PatriotTeachers = { 2 };
        private static readonly int[] BudiStudents = { 7, FighterRoster.DANCE_MACHINE_ID };
        private static readonly int[] BudiTeachers = { 4, 1 };

        private static readonly int[] UnlockedOrder = StoryRunState.PlayableHeroIds; // { 0, 5, 3 }

        private string _lockedToastText;
        private float _lockedToastTimer;

        public void Reset()
        {
            _lockedToastText = null;
            _lockedToastTimer = 0f;
        }

        /// <summary>
        /// Processes keyboard & Web Joystick input for Story Hero Select.
        /// Returns true when the player confirms starting Story Mode with selectedHeroId.
        /// </summary>
        public bool UpdateInput(ref int selectedHeroId, out bool backToMenu)
        {
            backToMenu = false;
            if (!StoryRunState.IsHeroUnlockedInStory(selectedHeroId))
            {
                selectedHeroId = StoryRunState.PATRIOT_ID;
            }

            if (_lockedToastTimer > 0f)
            {
                _lockedToastTimer -= Time.unscaledDeltaTime;
            }

            WebMenuInput.SampleOncePerFrame();
            MenuPlayerPulse web = WebMenuInput.Any;

            if (Input.GetKeyDown(KeyCode.Escape) || web.Cancel)
            {
                backToMenu = true;
                return false;
            }

            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || web.Left)
            {
                selectedHeroId = StepUnlocked(selectedHeroId, -1);
            }
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow) || web.Right)
            {
                selectedHeroId = StepUnlocked(selectedHeroId, 1);
            }
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
                     Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J) || web.Confirm)
            {
                return true;
            }

            return false;
        }

        private static int StepUnlocked(int currentId, int delta)
        {
            int idx = System.Array.IndexOf(UnlockedOrder, currentId);
            if (idx < 0) idx = 0;
            idx = (idx + delta + UnlockedOrder.Length) % UnlockedOrder.Length;
            return UnlockedOrder[idx];
        }

        public bool Draw(ref int selectedHeroId, out bool backToMenuClicked)
        {
            backToMenuClicked = false;
            if (!StoryRunState.IsHeroUnlockedInStory(selectedHeroId))
            {
                selectedHeroId = StoryRunState.PATRIOT_ID;
            }

            ArcadeStyleUI.EnsureInit();
            StoryAssetCache.EnsureLoaded();

            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);

            // 1. Dark Blueprint Grid Backdrop + Top-Right Utilities
            ArcadeStyleUI.DrawBlueprintGrid(w, h);
            ArcadeStyleUI.DrawTopRightUtilities(w, scale);

            // 2. Top Header Banner: STORY MODE — MENUJU KEPALA SEKOLAH
            DrawStoryFaceoffHeader(w, h, scale, selectedHeroId);

            // 3. Left Full-Body Animated Hero Showcase + Right Boss Target Preview
            DrawLeftHeroShowcase(w, h, scale, selectedHeroId);
            DrawRightBossTargetPanel(w, h, scale);

            // 4. Center Two-School Roster Grid (3 Unlocked in Full Color, 6 Locked in Grayscale + Padlock)
            DrawStoryRosterBoxes(w, h, scale, ref selectedHeroId);

            // 5. Center Hero Story Bio Card
            DrawHeroStoryBioCard(w, h, scale, selectedHeroId);

            // 6. Locked hero feedback toast (when user clicks a locked grayscale icon)
            if (_lockedToastTimer > 0f && !string.IsNullOrEmpty(_lockedToastText))
            {
                float tw = Mathf.Clamp(420f * scale, 260f, 520f);
                float th = Mathf.Clamp(34f * scale, 24f, 42f);
                Rect toastRect = new Rect((w - tw) * 0.5f, h * 0.39f, tw, th);
                ArcadeStyleUI.DrawRect(toastRect, new Color(0.55f, 0.08f, 0.08f, 0.94f));
                ArcadeStyleUI.DrawBorder(toastRect, ArcadeStyleUI.HotYellow, 2f);
                ArcadeStyleUI.DrawBodyText(toastRect, _lockedToastText, Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 18), Color.white, TextAnchor.MiddleCenter);
            }

            // 7. Enlarged Bottom Action Buttons & Controls Hint
            ArcadeStyleUI.DrawBodyText(
                new Rect(0, h - Mathf.Clamp(102f * scale, 78f, 120f), w, 20f * scale),
                "A / D · ← / →  PILIH HERO (PATRIOT / NERD GUY / AISYAH)    |    ENTER / J  MULAI STORY    |    ESC  KEMBALI",
                Mathf.Clamp(Mathf.RoundToInt(11.5f * scale), 8, 15),
                new Color(0.84f, 0.90f, 0.98f, 0.82f),
                TextAnchor.MiddleCenter);

            float footY = h - Mathf.Clamp(78f * scale, 58f, 94f);
            float backW = Mathf.Clamp(242f * scale, 175f, 300f);
            float startW = Mathf.Clamp(340f * scale, 240f, 415f);
            float btnH = Mathf.Clamp(64f * scale, 46f, 76f);
            float gap = 20f * scale;
            float rowX = (w - (backW + gap + startW)) * 0.5f;

            if (ArcadeStyleUI.DrawSkewedButton(new Rect(rowX, footY, backW, btnH), "KEMBALI", false, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(24f * scale), 16, 30)))
            {
                backToMenuClicked = true;
            }

            if (ArcadeStyleUI.DrawSkewedButton(new Rect(rowX + backW + gap, footY, startW, btnH), "MULAI STORY ►", true, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(24f * scale), 16, 30)))
            {
                return true;
            }

            return false;
        }

        private void DrawStoryFaceoffHeader(float w, float h, float scale, int heroId)
        {
            float bandW = Mathf.Min(w * 0.66f, 840f * scale);
            float bandH = h * 0.36f;
            float leftX = (w - bandW) * 0.5f;
            float halfW = bandW * 0.5f;

            ref readonly var hero = ref FighterRoster.Get(heroId);
            ref readonly var boss = ref FighterRoster.Get(StoryRunState.KEPALA_SEKOLAH_ID);

            DrawHeaderHalf(new Rect(leftX, 0f, halfW, bandH), heroId, hero.EnergyColor, ArcadeStyleUI.P1Cyan, flipX: false, isGrayscale: false, scale: scale);
            DrawHeaderHalf(new Rect(leftX + halfW, 0f, halfW, bandH), StoryRunState.KEPALA_SEKOLAH_ID, boss.EnergyColor, ArcadeStyleUI.HpRed, flipX: true, isGrayscale: false, scale: scale);

            ArcadeStyleUI.DrawRect(new Rect(leftX + halfW - 2f, 0f, 4f, bandH), ArcadeStyleUI.InkBlack);

            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, 6f * scale, w, 46f * scale),
                "STORY MODE — PILIH HERO",
                Mathf.Clamp(Mathf.RoundToInt(34f * scale), 20, 44),
                -2.2f,
                Color.white,
                strokePx: 3.2f * scale,
                hotDropShadow: true);

            float ribW = Mathf.Clamp(250f * scale, 180f, 310f);
            float ribH = Mathf.Clamp(28f * scale, 22f, 34f);
            ArcadeStyleUI.DrawModeRibbon(
                new Rect((w - ribW) * 0.5f, 54f * scale, ribW, ribH),
                "5 STAGE ACAK  →  FINAL BOSS",
                scale,
                -2.5f,
                ArcadeStyleUI.HotYellow);

            float vsSize = Mathf.Clamp(86f * scale, 54f, 108f);
            ArcadeStyleUI.DrawComicHeading(
                new Rect((w - 190f * scale) * 0.5f, bandH * 0.38f, 190f * scale, vsSize),
                "VS",
                Mathf.Clamp(Mathf.RoundToInt(74f * scale), 42, 96),
                -7f,
                ArcadeStyleUI.HotYellow,
                strokePx: 5f * scale,
                hotDropShadow: true);
        }

        private void DrawHeaderHalf(Rect r, int charId, Color energyCol, Color sideCol, bool flipX, bool isGrayscale, float scale)
        {
            Color bg = Color.Lerp(energyCol, new Color(0.06f, 0.05f, 0.12f, 1f), 0.52f);
            ArcadeStyleUI.DrawRect(r, bg);

            Texture2D card = isGrayscale ? StoryAssetCache.GetGrayscaleFighterCard(charId) : StoryAssetCache.GetFighterCard(charId);
            if (card != null)
            {
                GUI.BeginGroup(r);
                Rect inner = new Rect(0f, -r.height * 0.06f, r.width, r.height * 1.24f);
                if (flipX)
                {
                    Matrix4x4 prev = GUI.matrix;
                    GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), inner.center);
                    GUI.DrawTexture(inner, card, ScaleMode.ScaleAndCrop);
                    GUI.matrix = prev;
                }
                else
                {
                    GUI.DrawTexture(inner, card, ScaleMode.ScaleAndCrop);
                }
                GUI.DrawTextureWithTexCoords(new Rect(0, 0, r.width, r.height), ArcadeStyleUI.ScanlineTex,
                    new Rect(0, 0, 1f, r.height / 4f), true);
                GUI.EndGroup();
            }

            ArcadeStyleUI.DrawRect(new Rect(r.x, r.y, r.width, 54f * scale), new Color(0.04f, 0.03f, 0.08f, 0.48f));
            ArcadeStyleUI.DrawRect(new Rect(r.x, r.yMax - 4f * scale, r.width, 4f * scale), sideCol);
        }

        private void DrawLeftHeroShowcase(float w, float h, float scale, int heroId)
        {
            ref readonly var prof = ref FighterRoster.Get(heroId);
            float sideMargin = w * 0.025f;
            float areaW = w * 0.24f;
            float areaX = sideMargin;

            float pedW = Mathf.Min(areaW * 1.02f, 280f * scale);
            float pedH = Mathf.Clamp(64f * scale, 44f, 80f);
            float pedX = areaX + (areaW - pedW) * 0.5f;
            float pedY = h * 0.775f;
            Rect pedRect = new Rect(pedX, pedY, pedW, pedH);
            GUI.DrawTexture(pedRect, ArcadeStyleUI.PedestalP1, ScaleMode.StretchToFill);

            var spriteSet = FighterSpriteLibrary.GetSet(heroId);
            float spriteH = h * 0.50f;
            float spriteW = spriteH * 0.92f;
            float bob = Mathf.Sin(Time.unscaledTime * 3.0f) * 4f * scale;
            Rect spriteRect = new Rect(pedRect.center.x - spriteW * 0.5f, pedRect.center.y - spriteH * 0.89f + bob, spriteW, spriteH);

            if (spriteSet != null && spriteSet.IsValid && spriteSet.Idle.Length > 0)
            {
                int frameIdx = Mathf.FloorToInt(Time.unscaledTime * 12f) % spriteSet.Idle.Length;
                DrawSpriteInGUI(spriteRect, spriteSet.Idle[frameIdx], flipX: false);
            }
            else
            {
                Texture2D card = StoryAssetCache.GetFighterCard(heroId);
                if (card != null) GUI.DrawTexture(spriteRect, card, ScaleMode.ScaleToFit);
            }

            float nameY = pedRect.yMax + 2f * scale;
            Rect tagRect = new Rect(pedRect.x + 4f * scale, nameY + 8f * scale, 56f * scale, 24f * scale);
            ArcadeStyleUI.DrawRect(tagRect, ArcadeStyleUI.P1Cyan);
            ArcadeStyleUI.DrawBodyText(tagRect, "HERO", Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 18), ArcadeStyleUI.InkBlack, TextAnchor.MiddleCenter, italic: true);

            Rect nameRect = new Rect(tagRect.xMax + 8f * scale, nameY, areaW - 50f * scale, 42f * scale);
            int nameFs = Mathf.Clamp(Mathf.RoundToInt(32f * scale), 18, 42);
            ArcadeStyleUI.DrawOutlinedText(nameRect, prof.Name, nameFs, Color.white, true, TextAnchor.MiddleLeft, 2.2f, italic: true);
            ArcadeStyleUI.DrawBodyText(new Rect(tagRect.xMax + 8f * scale, nameY + 34f * scale, areaW, 20f * scale),
                $"{prof.Archetype.ToUpperInvariant()} · HP {prof.MaxHealth}",
                Mathf.Clamp(Mathf.RoundToInt(12f * scale), 9, 15),
                ArcadeStyleUI.P1Cyan,
                TextAnchor.MiddleLeft);
        }

        private void DrawRightBossTargetPanel(float w, float h, float scale)
        {
            ref readonly var boss = ref FighterRoster.Get(StoryRunState.KEPALA_SEKOLAH_ID);
            float sideMargin = w * 0.025f;
            float areaW = w * 0.24f;
            float areaX = w - sideMargin - areaW;

            float pedW = Mathf.Min(areaW * 1.02f, 280f * scale);
            float pedH = Mathf.Clamp(64f * scale, 44f, 80f);
            float pedX = areaX + (areaW - pedW) * 0.5f;
            float pedY = h * 0.775f;
            Rect pedRect = new Rect(pedX, pedY, pedW, pedH);
            GUI.DrawTexture(pedRect, ArcadeStyleUI.PedestalP2, ScaleMode.StretchToFill);

            var spriteSet = FighterSpriteLibrary.GetSet(StoryRunState.KEPALA_SEKOLAH_ID);
            float spriteH = h * 0.50f;
            float spriteW = spriteH * 0.92f;
            float bob = Mathf.Sin(Time.unscaledTime * 2.6f + 1.4f) * 3.5f * scale;
            Rect spriteRect = new Rect(pedRect.center.x - spriteW * 0.5f, pedRect.center.y - spriteH * 0.89f + bob, spriteW, spriteH);

            if (spriteSet != null && spriteSet.IsValid && spriteSet.Idle.Length > 0)
            {
                int frameIdx = Mathf.FloorToInt(Time.unscaledTime * 12f) % spriteSet.Idle.Length;
                DrawSpriteInGUI(spriteRect, spriteSet.Idle[frameIdx], flipX: true);
            }

            // Crimson FINAL BOSS ribbon above pedestal
            float rW = Mathf.Clamp(168f * scale, 118f, 204f);
            float rH = Mathf.Clamp(30f * scale, 22f, 36f);
            ArcadeStyleUI.DrawModeRibbon(
                new Rect(pedRect.center.x - rW * 0.5f, pedRect.y - rH * 0.75f, rW, rH),
                "FINAL BOSS · STAGE 6",
                scale,
                3f,
                ArcadeStyleUI.HpRed);

            float nameY = pedRect.yMax + 2f * scale;
            Rect nameRect = new Rect(areaX, nameY, areaW, 42f * scale);
            ArcadeStyleUI.DrawOutlinedText(nameRect, boss.Name, Mathf.Clamp(Mathf.RoundToInt(24f * scale), 15, 32), ArcadeStyleUI.HotYellow, true, TextAnchor.MiddleCenter, 2.2f, italic: true);
            ArcadeStyleUI.DrawBodyText(new Rect(areaX, nameY + 34f * scale, areaW, 20f * scale),
                $"CRIMSON PRINCIPAL · HP {boss.MaxHealth}",
                Mathf.Clamp(Mathf.RoundToInt(12f * scale), 9, 15),
                ArcadeStyleUI.P2Orange,
                TextAnchor.MiddleCenter);
        }

        private void DrawStoryRosterBoxes(float w, float h, float scale, ref int selectedHeroId)
        {
            float tileSize = Mathf.Clamp(62f * scale, 42f, 76f);
            float tileGap = 6f * scale;
            float groupGap = 12f * scale;
            float boxPad = 9f * scale;
            float tabH = 24f * scale;
            float subLblH = 20f * scale;

            float patriotStudW = PatriotStudents.Length * tileSize + (PatriotStudents.Length - 1) * tileGap;
            float patriotTeachW = PatriotTeachers.Length * tileSize;
            float patriotW = patriotStudW + groupGap + patriotTeachW + boxPad * 2f;

            float budiStudW = BudiStudents.Length * tileSize + (BudiStudents.Length - 1) * tileGap;
            float budiTeachW = BudiTeachers.Length * tileSize + (BudiTeachers.Length - 1) * tileGap;
            float budiW = budiStudW + groupGap + budiTeachW + boxPad * 2f;

            float boxesGap = 12f * scale;
            float totalW = patriotW + boxesGap + budiW;
            float startX = (w - totalW) * 0.5f;
            float boxY = h * 0.42f;
            float boxH = subLblH + tileSize + boxPad * 2f + 4f * scale;

            // --- BOX 1: SMA PATRIOT ---
            Rect pTab = new Rect(startX, boxY - tabH + 2f, Mathf.Min(195f * scale, patriotW * 0.72f), tabH);
            GUI.DrawTexture(pTab, ArcadeStyleUI.TabPatriot, ScaleMode.StretchToFill);
            ArcadeStyleUI.DrawBodyText(new Rect(pTab.x + 10f * scale, pTab.y, pTab.width - 14f * scale, pTab.height),
                "SMA PATRIOT (3 TERBUKA)", Mathf.Clamp(Mathf.RoundToInt(13f * scale), 9, 17), ArcadeStyleUI.Hex(0x0B0C1E), TextAnchor.MiddleLeft, italic: true);

            Rect pBox = new Rect(startX, boxY, patriotW, boxH);
            ArcadeStyleUI.DrawRect(pBox, new Color(0.043f, 0.047f, 0.118f, 0.96f));
            ArcadeStyleUI.DrawBorder(pBox, ArcadeStyleUI.PatriotBorder, 2f);

            ArcadeStyleUI.DrawBodyText(new Rect(pBox.x + boxPad, pBox.y + 4f * scale, patriotStudW, subLblH),
                "MURID", Mathf.Clamp(Mathf.RoundToInt(13f * scale), 9, 16), ArcadeStyleUI.PatriotSub, TextAnchor.MiddleCenter, italic: true);
            ArcadeStyleUI.DrawBodyText(new Rect(pBox.x + boxPad + patriotStudW + groupGap, pBox.y + 4f * scale, patriotTeachW, subLblH),
                "GURU", Mathf.Clamp(Mathf.RoundToInt(13f * scale), 9, 16), ArcadeStyleUI.PatriotSub, TextAnchor.MiddleCenter, italic: true);

            float tileY = pBox.y + subLblH + 6f * scale;
            for (int i = 0; i < PatriotStudents.Length; i++)
            {
                Rect tr = new Rect(pBox.x + boxPad + i * (tileSize + tileGap), tileY, tileSize, tileSize);
                DrawStoryRosterTile(tr, PatriotStudents[i], ref selectedHeroId, scale);
            }
            for (int i = 0; i < PatriotTeachers.Length; i++)
            {
                Rect tr = new Rect(pBox.x + boxPad + patriotStudW + groupGap + i * (tileSize + tileGap), tileY, tileSize, tileSize);
                DrawStoryRosterTile(tr, PatriotTeachers[i], ref selectedHeroId, scale);
            }

            // --- BOX 2: SMA BUDI PEKERTI (ALL LOCKED IN STORY) ---
            float budiX = pBox.xMax + boxesGap;
            Rect bTab = new Rect(budiX, boxY - tabH + 2f, Mathf.Min(210f * scale, budiW), tabH);
            GUI.DrawTexture(bTab, ArcadeStyleUI.TabBudi, ScaleMode.StretchToFill);
            ArcadeStyleUI.DrawBodyText(new Rect(bTab.x + 10f * scale, bTab.y, bTab.width - 14f * scale, bTab.height),
                "SMA BUDI PEKERTI (TERKUNCI)", Mathf.Clamp(Mathf.RoundToInt(12f * scale), 8, 16), ArcadeStyleUI.Hex(0x0B0C1E), TextAnchor.MiddleLeft, italic: true);

            Rect bBox = new Rect(budiX, boxY, budiW, boxH);
            ArcadeStyleUI.DrawRect(bBox, new Color(0.043f, 0.047f, 0.118f, 0.96f));
            ArcadeStyleUI.DrawBorder(bBox, new Color(0.45f, 0.48f, 0.55f, 0.8f), 2f);

            ArcadeStyleUI.DrawBodyText(new Rect(bBox.x + boxPad, bBox.y + 4f * scale, budiStudW, subLblH),
                "MURID", Mathf.Clamp(Mathf.RoundToInt(13f * scale), 9, 16), new Color(0.62f, 0.66f, 0.72f, 1f), TextAnchor.MiddleCenter, italic: true);
            ArcadeStyleUI.DrawBodyText(new Rect(bBox.x + boxPad + budiStudW + groupGap, bBox.y + 4f * scale, budiTeachW, subLblH),
                "GURU / BOSS", Mathf.Clamp(Mathf.RoundToInt(13f * scale), 9, 16), new Color(0.62f, 0.66f, 0.72f, 1f), TextAnchor.MiddleCenter, italic: true);

            for (int i = 0; i < BudiStudents.Length; i++)
            {
                Rect tr = new Rect(bBox.x + boxPad + i * (tileSize + tileGap), tileY, tileSize, tileSize);
                DrawStoryRosterTile(tr, BudiStudents[i], ref selectedHeroId, scale);
            }
            for (int i = 0; i < BudiTeachers.Length; i++)
            {
                Rect tr = new Rect(bBox.x + boxPad + budiStudW + groupGap + i * (tileSize + tileGap), tileY, tileSize, tileSize);
                DrawStoryRosterTile(tr, BudiTeachers[i], ref selectedHeroId, scale);
            }
        }

        private void DrawStoryRosterTile(Rect r, int charId, ref int selectedHeroId, float scale)
        {
            bool unlocked = StoryRunState.IsHeroUnlockedInStory(charId);
            bool isSelected = unlocked && selectedHeroId == charId;
            bool hov = r.Contains(Event.current.mousePosition);

            if (isSelected)
            {
                ArcadeStyleUI.DrawRect(new Rect(r.x - 3f, r.y - 3f, r.width + 6f, r.height + 6f),
                    new Color(ArcadeStyleUI.P1Cyan.r, ArcadeStyleUI.P1Cyan.g, ArcadeStyleUI.P1Cyan.b, 0.75f));
            }
            else if (unlocked && hov)
            {
                ArcadeStyleUI.DrawRect(new Rect(r.x - 3f, r.y - 3f, r.width + 6f, r.height + 6f),
                    new Color(ArcadeStyleUI.AccentYellow.r, ArcadeStyleUI.AccentYellow.g, ArcadeStyleUI.AccentYellow.b, 0.55f));
            }

            ArcadeStyleUI.DrawRect(r, ArcadeStyleUI.Hex(0x141628));

            // Unlocked -> vibrant color portrait; Locked -> true grayscale icon!
            Texture2D card = unlocked
                ? StoryAssetCache.GetFighterCard(charId)
                : StoryAssetCache.GetGrayscaleFighterCard(charId);

            if (card != null)
            {
                GUI.DrawTexture(r, card, ScaleMode.ScaleAndCrop);
            }

            if (!unlocked)
            {
                // Subtle dark grayscale veil + padlock icon in center
                ArcadeStyleUI.DrawRect(r, new Color(0.05f, 0.06f, 0.09f, 0.36f));
                if (StoryAssetCache.LockIcon != null)
                {
                    float lockSz = r.width * 0.44f;
                    GUI.DrawTexture(new Rect(r.center.x - lockSz * 0.5f, r.center.y - lockSz * 0.58f, lockSz, lockSz),
                        StoryAssetCache.LockIcon, ScaleMode.ScaleToFit);
                }

                // Bottom mini "TERKUNCI" / "BOSS" pill
                Rect lockTag = new Rect(r.x + 2f, r.yMax - 15f * scale, r.width - 4f, 13f * scale);
                ArcadeStyleUI.DrawRect(lockTag, charId == StoryRunState.KEPALA_SEKOLAH_ID
                    ? new Color(0.55f, 0.08f, 0.08f, 0.90f)
                    : new Color(0.12f, 0.13f, 0.17f, 0.88f));
                ArcadeStyleUI.DrawBodyText(lockTag,
                    charId == StoryRunState.KEPALA_SEKOLAH_ID ? "BOSS" : "TERKUNCI",
                    Mathf.Clamp(Mathf.RoundToInt(9f * scale), 7, 11),
                    new Color(0.82f, 0.84f, 0.88f, 1f),
                    TextAnchor.MiddleCenter);
            }
            else if (isSelected)
            {
                Rect p1Tag = new Rect(r.x + 2f, r.yMax - 17f * scale, 34f * scale, 15f * scale);
                ArcadeStyleUI.DrawRect(p1Tag, ArcadeStyleUI.P1Cyan);
                ArcadeStyleUI.DrawBodyText(p1Tag, "PILIH", Mathf.Clamp(Mathf.RoundToInt(10f * scale), 8, 12), ArcadeStyleUI.InkBlack, TextAnchor.MiddleCenter, italic: true);
            }

            Color borderCol = isSelected ? ArcadeStyleUI.Hex(0x00EFFF)
                            : !unlocked ? new Color(0.36f, 0.38f, 0.44f, 0.65f)
                            : (hov ? Color.white : ArcadeStyleUI.PatriotGold);
            ArcadeStyleUI.DrawBorder(r, borderCol, isSelected ? 2.8f : 1.5f);

            if (GUI.Button(r, GUIContent.none, GUIStyle.none))
            {
                if (unlocked)
                {
                    selectedHeroId = charId;
                }
                else
                {
                    ref readonly var lockedProf = ref FighterRoster.Get(charId);
                    _lockedToastText = $"{lockedProf.Name} TERKUNCI! Pilih Patriot, Nerd Guy, atau Aisyah.";
                    _lockedToastTimer = 2.2f;
                }
            }
        }

        private void DrawHeroStoryBioCard(float w, float h, float scale, int heroId)
        {
            float cardW = Mathf.Min(w * 0.46f, 590f * scale);
            float cardH = Mathf.Clamp(118f * scale, 88f, 140f);
            float cardX = (w - cardW) * 0.5f;
            float cardY = h * 0.628f;
            Rect card = new Rect(cardX, cardY, cardW, cardH);

            ArcadeStyleUI.DrawAccentCard(card, scale, ArcadeStyleUI.P1Cyan);

            float pad = 16f * scale;
            ArcadeStyleUI.DrawBodyText(
                new Rect(card.x + pad, card.y + 8f * scale, card.width - pad * 2f, 24f * scale),
                StoryRunState.GetHeroStoryTitle(heroId),
                Mathf.Clamp(Mathf.RoundToInt(15.5f * scale), 11, 20),
                ArcadeStyleUI.HotYellow,
                TextAnchor.MiddleLeft,
                italic: true);

            GUIStyle wrapStyle = new GUIStyle(GUI.skin.label)
            {
                font = ArcadeStyleUI.BodyFont,
                fontStyle = FontStyle.Bold,
                fontSize = Mathf.Clamp(Mathf.RoundToInt(14.5f * scale), 10, 18),
                wordWrap = true,
                alignment = TextAnchor.UpperLeft
            };
            wrapStyle.normal.textColor = new Color(0.94f, 0.96f, 1f, 0.96f);
            GUI.Label(new Rect(card.x + pad, card.y + 34f * scale, card.width - pad * 2f, card.height - 42f * scale),
                StoryRunState.GetHeroStoryBio(heroId), wrapStyle);
        }

        private static void DrawSpriteInGUI(Rect rect, Sprite sprite, bool flipX)
        {
            if (sprite == null || sprite.texture == null) return;
            Texture2D tex = sprite.texture;
            Rect tr = sprite.textureRect;
            Rect uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
            if (flipX)
            {
                uv.x += uv.width;
                uv.width = -uv.width;
            }
            float spAspect = tr.width / Mathf.Max(1f, tr.height);
            float rAspect = rect.width / Mathf.Max(1f, rect.height);
            Rect fit = rect;
            if (spAspect > rAspect)
            {
                float newH = rect.width / spAspect;
                fit.y += (rect.height - newH) * 0.5f;
                fit.height = newH;
            }
            else
            {
                float newW = rect.height * spAspect;
                fit.x += (rect.width - newW) * 0.5f;
                fit.width = newW;
            }
            GUI.DrawTextureWithTexCoords(fit, tex, uv, true);
        }
    }
}
