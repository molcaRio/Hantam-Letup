using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    /// <summary>
    /// Interactive 6-Stage Story Journey Map ("PETA PERJALANAN MENUJU KEPALA SEKOLAH"):
    /// Displays all 5 randomized opponent stages leading to the glowing crimson Final Boss Stage 6 (Kepala Sekolah),
    /// with live progression indicators, hero marker, and stage briefing card.
    /// </summary>
    public class StoryMapUI
    {
        public bool UpdateInput(out bool backToHeroSelect)
        {
            backToHeroSelect = false;
            WebMenuInput.SampleOncePerFrame();
            MenuPlayerPulse web = WebMenuInput.Any;

            if (Input.GetKeyDown(KeyCode.Escape) || web.Cancel)
            {
                backToHeroSelect = true;
                return false;
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
                Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J) || web.Confirm)
            {
                return true;
            }

            return false;
        }

        public bool Draw(StoryRunState run, out bool backToHeroSelectClicked)
        {
            backToHeroSelectClicked = false;
            ArcadeStyleUI.EnsureInit();
            StoryAssetCache.EnsureLoaded();

            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);

            // 1. Backdrop artwork (Intro Gate for regular stages, Principal Office for Final Boss)
            ref readonly var current = ref run.CurrentStage;
            Texture2D bg = current.IsFinalBoss
                ? (StoryAssetCache.PrincipalOffice ?? StoryAssetCache.IntroSchoolGate)
                : StoryAssetCache.IntroSchoolGate;
            if (bg != null)
            {
                GUI.DrawTexture(new Rect(0, 0, w, h), bg, ScaleMode.ScaleAndCrop);
                ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), new Color(0.04f, 0.03f, 0.09f, 0.76f));
            }
            else
            {
                ArcadeStyleUI.DrawBlueprintGrid(w, h);
            }

            ArcadeStyleUI.DrawTopRightUtilities(w, scale);

            // 2. Top Comic Title
            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, 14f * scale, w, 58f * scale),
                "PERJALANAN MENUJU KEPALA SEKOLAH",
                Mathf.Clamp(Mathf.RoundToInt(40f * scale), 22, 52),
                -2f,
                ArcadeStyleUI.HotYellow,
                strokePx: 4f * scale,
                hotDropShadow: true);

            ref readonly var hero = ref FighterRoster.Get(run.SelectedHeroId);
            float ribW = Mathf.Clamp(340f * scale, 230f, 420f);
            float ribH = Mathf.Clamp(28f * scale, 22f, 34f);
            ArcadeStyleUI.DrawModeRibbon(
                new Rect((w - ribW) * 0.5f, 74f * scale, ribW, ribH),
                $"HERO: {hero.Name}  ·  STAGE {current.StageNumber} / {StoryRunState.TOTAL_STAGE_COUNT}",
                scale,
                -1.8f,
                current.IsFinalBoss ? ArcadeStyleUI.HpRed : ArcadeStyleUI.P1Cyan);

            // 3. 6-Stage Horizontal Route Map
            DrawStageNodesTrack(w, h, scale, run);

            // 4. Upcoming Stage Briefing Card
            DrawCurrentStageBriefing(w, h, scale, run);

            // 5. Enlarged Bottom Action Buttons
            float footY = h - Mathf.Clamp(82f * scale, 60f, 96f);
            float backW = Mathf.Clamp(248f * scale, 180f, 305f);
            float goW = Mathf.Clamp(370f * scale, 260f, 445f);
            float btnH = Mathf.Clamp(64f * scale, 46f, 76f);
            float gap = 20f * scale;
            float startX = (w - (backW + gap + goW)) * 0.5f;

            if (ArcadeStyleUI.DrawSkewedButton(new Rect(startX, footY, backW, btnH), "GANTI HERO", false, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(23f * scale), 15, 29)))
            {
                backToHeroSelectClicked = true;
            }

            string goLabel = current.IsFinalBoss
                ? "HADAPI KEPALA SEKOLAH!! ►"
                : $"MAJU KE STAGE {current.StageNumber} ►";
            if (ArcadeStyleUI.DrawSkewedButton(new Rect(startX + backW + gap, footY, goW, btnH), goLabel, true, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(23f * scale), 15, 29)))
            {
                return true;
            }

            return false;
        }

        private void DrawStageNodesTrack(float w, float h, float scale, StoryRunState run)
        {
            int count = StoryRunState.TOTAL_STAGE_COUNT;
            float nodeW = Mathf.Clamp(126f * scale, 82f, 152f);
            float nodeH = Mathf.Clamp(154f * scale, 102f, 182f);
            float gap = Mathf.Clamp(28f * scale, 14f, 38f);
            float totalW = count * nodeW + (count - 1) * gap;
            float startX = (w - totalW) * 0.5f;
            float nodeY = h * 0.21f;

            // Connecting route line behind nodes
            float lineY = nodeY + nodeH * 0.45f;
            ArcadeStyleUI.DrawRect(new Rect(startX + nodeW * 0.5f, lineY - 3f * scale, totalW - nodeW, 6f * scale),
                new Color(0.25f, 0.27f, 0.36f, 0.9f));

            // Glowing progress portion of route line
            if (run.CurrentStageIndex > 0)
            {
                float progW = run.CurrentStageIndex * (nodeW + gap);
                ArcadeStyleUI.DrawRect(new Rect(startX + nodeW * 0.5f, lineY - 3f * scale, progW, 6f * scale),
                    ArcadeStyleUI.HotYellow);
            }

            for (int i = 0; i < count; i++)
            {
                ref readonly var st = ref run.Stages[i];
                bool isCurrent = i == run.CurrentStageIndex;
                bool isCleared = st.Cleared;
                bool isFuture = i > run.CurrentStageIndex;

                float nx = startX + i * (nodeW + gap);
                float bob = isCurrent ? Mathf.Sin(Time.unscaledTime * 5.2f) * 4f * scale : 0f;
                Rect card = new Rect(nx, nodeY + bob, nodeW, nodeH);

                // Outer glow on active stage or Final Boss
                if (isCurrent)
                {
                    Color glow = st.IsFinalBoss ? ArcadeStyleUI.HpRed : ArcadeStyleUI.P1Cyan;
                    ArcadeStyleUI.DrawRect(new Rect(card.x - 4f, card.y - 4f, card.width + 8f, card.height + 8f),
                        new Color(glow.r, glow.g, glow.b, 0.65f));
                }
                else if (st.IsFinalBoss)
                {
                    ArcadeStyleUI.DrawRect(new Rect(card.x - 3f, card.y - 3f, card.width + 6f, card.height + 6f),
                        new Color(0.95f, 0.16f, 0.12f, 0.35f));
                }

                ArcadeStyleUI.DrawRect(card, ArcadeStyleUI.Hex(0x101222));

                // Portrait box inside stage node
                float pad = 6f * scale;
                float imgH = nodeH * 0.64f;
                Rect imgRect = new Rect(card.x + pad, card.y + pad, card.width - pad * 2f, imgH);

                Texture2D tex = (isFuture && !st.IsFinalBoss) || isCleared
                    ? StoryAssetCache.GetGrayscaleFighterCard(st.OpponentId)
                    : StoryAssetCache.GetFighterCard(st.OpponentId);
                if (tex != null)
                {
                    GUI.DrawTexture(imgRect, tex, ScaleMode.ScaleAndCrop);
                }

                if (isCleared)
                {
                    ArcadeStyleUI.DrawRect(imgRect, new Color(0.05f, 0.25f, 0.14f, 0.48f));
                    ArcadeStyleUI.DrawBodyText(imgRect, "SELESAI ✓", Mathf.Clamp(Mathf.RoundToInt(15f * scale), 10, 19),
                        ArcadeStyleUI.StaminaMint, TextAnchor.MiddleCenter, italic: true);
                }
                else if (isFuture && !st.IsFinalBoss)
                {
                    ArcadeStyleUI.DrawRect(imgRect, new Color(0.06f, 0.06f, 0.10f, 0.45f));
                }

                // Stage label & Opponent Name
                ref readonly var opp = ref FighterRoster.Get(st.OpponentId);
                Rect topLabel = new Rect(card.x + 4f, imgRect.yMax + 4f * scale, card.width - 8f, 18f * scale);
                string stageTag = st.IsFinalBoss ? "FINAL BOSS" : $"STAGE {st.StageNumber}";
                Color tagCol = st.IsFinalBoss ? ArcadeStyleUI.HpRed : (isCurrent ? ArcadeStyleUI.HotYellow : new Color(0.75f, 0.80f, 0.90f, 1f));
                ArcadeStyleUI.DrawBodyText(topLabel, stageTag, Mathf.Clamp(Mathf.RoundToInt(12f * scale), 8, 15), tagCol, TextAnchor.MiddleCenter, italic: true);

                Rect nameRect = new Rect(card.x + 4f, topLabel.yMax + 1f, card.width - 8f, 22f * scale);
                ArcadeStyleUI.DrawBodyText(nameRect, opp.Name, Mathf.Clamp(Mathf.RoundToInt(11.5f * scale), 8, 14), Color.white, TextAnchor.MiddleCenter);

                Color borderCol = isCurrent ? (st.IsFinalBoss ? ArcadeStyleUI.HpRed : ArcadeStyleUI.P1Cyan)
                                : isCleared ? ArcadeStyleUI.StaminaMint
                                : st.IsFinalBoss ? ArcadeStyleUI.P2Orange
                                : new Color(0.45f, 0.48f, 0.58f, 0.65f);
                ArcadeStyleUI.DrawBorder(card, borderCol, isCurrent ? 3f : 1.8f);

                // Floating "POSISI KAMU ▼" pill above active stage
                if (isCurrent)
                {
                    Rect pin = new Rect(card.x + 4f, card.y - 24f * scale, card.width - 8f, 20f * scale);
                    ArcadeStyleUI.DrawRect(pin, st.IsFinalBoss ? ArcadeStyleUI.HpRed : ArcadeStyleUI.P1Cyan);
                    ArcadeStyleUI.DrawBodyText(pin, "TARGET SAAT INI ▼", Mathf.Clamp(Mathf.RoundToInt(10f * scale), 7, 13),
                        ArcadeStyleUI.InkBlack, TextAnchor.MiddleCenter, italic: true);
                }
            }
        }

        private void DrawCurrentStageBriefing(float w, float h, float scale, StoryRunState run)
        {
            ref readonly var st = ref run.CurrentStage;
            ref readonly var opp = ref FighterRoster.Get(st.OpponentId);

            float cardW = Mathf.Min(w * 0.74f, 820f * scale);
            float cardH = Mathf.Clamp(168f * scale, 120f, 198f);
            Rect card = new Rect((w - cardW) * 0.5f, h * 0.535f, cardW, cardH);

            Color accent = st.IsFinalBoss ? ArcadeStyleUI.HpRed : ArcadeStyleUI.AccentOrange;
            ArcadeStyleUI.DrawAccentCard(card, scale, accent);

            // Left opponent portrait thumbnail
            float pSize = cardH - 24f * scale;
            Rect pRect = new Rect(card.x + 18f * scale, card.y + 12f * scale, pSize, pSize);
            Texture2D oppTex = StoryAssetCache.GetFighterCard(st.OpponentId);
            if (oppTex != null) GUI.DrawTexture(pRect, oppTex, ScaleMode.ScaleAndCrop);
            ArcadeStyleUI.DrawBorder(pRect, accent, 2.5f);

            float textX = pRect.xMax + 20f * scale;
            float textW = card.xMax - textX - 20f * scale;

            string diffLabel = st.Difficulty == AIDifficulty.Easy ? "MUDAH"
                             : st.Difficulty == AIDifficulty.Normal ? "NORMAL"
                             : "SULIT";

            ArcadeStyleUI.DrawBodyText(
                new Rect(textX, card.y + 12f * scale, textW, 24f * scale),
                $"{st.LocationName}   ·   {st.LocationSubtitle}",
                Mathf.Clamp(Mathf.RoundToInt(14.5f * scale), 10, 19),
                ArcadeStyleUI.HotYellow,
                TextAnchor.MiddleLeft,
                italic: true);

            ArcadeStyleUI.DrawComicHeading(
                new Rect(textX, card.y + 38f * scale, textW, 44f * scale),
                st.IsFinalBoss ? $"BOSS: {opp.Name}" : $"LAWAN: {opp.Name}",
                Mathf.Clamp(Mathf.RoundToInt(32f * scale), 18, 40),
                0f,
                Color.white,
                strokePx: 2.5f * scale,
                hotDropShadow: false,
                align: TextAnchor.MiddleLeft);

            ArcadeStyleUI.DrawBodyText(
                new Rect(textX, card.y + 84f * scale, textW, 24f * scale),
                $"GAYA BERTARUNG: {opp.Archetype.ToUpperInvariant()}   ·   HP: {opp.MaxHealth}   ·   AI: {diffLabel}",
                Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 18),
                ArcadeStyleUI.P1Cyan,
                TextAnchor.MiddleLeft);

            string bonusNote = run.PendingSuperMeterBonus > 0
                ? $"BONUS SEMANGAT AKTIF: +{Mathf.RoundToInt(run.PendingSuperMeterBonus / 10f)}% METER ULTIMATE DI AWAL RONDE!"
                : "TIP: Pilihan dialog sebelum bertarung dapat meningkatkan Moral & Meter Ultimate awalmu!";

            ArcadeStyleUI.DrawBodyText(
                new Rect(textX, card.y + 116f * scale, textW, 34f * scale),
                bonusNote,
                Mathf.Clamp(Mathf.RoundToInt(13.5f * scale), 9, 17),
                run.PendingSuperMeterBonus > 0 ? ArcadeStyleUI.StaminaMint : new Color(0.86f, 0.88f, 0.94f, 0.85f),
                TextAnchor.MiddleLeft);
        }
    }
}
