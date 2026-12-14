using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public enum StoryEndingAction
    {
        None = 0,
        PlayAgain = 1,
        ChangeHero = 2,
        MainMenu = 3
    }

    public enum StoryDefeatAction
    {
        None = 0,
        RetryStage = 1,
        ViewMap = 2,
        ChangeHero = 3,
        MainMenu = 4
    }

    /// <summary>
    /// Renders Story Mode's Victory Ending Screen (after defeating Kepala Sekolah)
    /// and the Story Defeat / Continue Overlay (if defeated during any stage).
    /// </summary>
    public class StoryEndingUI
    {
        private int _selectedIndex;

        private static readonly string[] EndingButtons =
        {
            "MAIN STORY LAGI",
            "GANTI HERO STORY",
            "LAYAR UTAMA"
        };

        private static readonly string[] DefeatButtons =
        {
            "COBA LAGI STAGE INI",
            "LIHAT PETA STORY",
            "GANTI HERO STORY",
            "LAYAR UTAMA"
        };

        public void ResetSelection()
        {
            _selectedIndex = 0;
        }

        public StoryEndingAction DrawVictoryEnding(StoryRunState run)
        {
            ArcadeStyleUI.EnsureInit();
            StoryAssetCache.EnsureLoaded();

            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);

            // Keyboard / Web navigation
            WebMenuInput.SampleOncePerFrame();
            MenuPlayerPulse web = WebMenuInput.Any;
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || web.Up)
                _selectedIndex = (_selectedIndex - 1 + EndingButtons.Length) % EndingButtons.Length;
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) || web.Down)
                _selectedIndex = (_selectedIndex + 1) % EndingButtons.Length;
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J) || web.Confirm)
                return (StoryEndingAction)(_selectedIndex + 1);

            // 1. Golden Dawn Victory Artwork Backdrop
            if (StoryAssetCache.EndingVictory != null)
            {
                GUI.DrawTexture(new Rect(0, 0, w, h), StoryAssetCache.EndingVictory, ScaleMode.ScaleAndCrop);
                ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), new Color(0.05f, 0.03f, 0.09f, 0.56f));
            }
            else
            {
                ArcadeStyleUI.DrawBlueprintGrid(w, h);
            }

            // 2. Crown + Giant Comic Victory Heading
            float titleY = h * 0.11f;
            if (ArcadeStyleUI.IconWinnerCrown != null)
            {
                float cSz = Mathf.Clamp(82f * scale, 52f, 104f);
                float bob = Mathf.Sin(Time.unscaledTime * 4f) * 4f * scale;
                GUI.DrawTexture(new Rect((w - cSz) * 0.5f, titleY - cSz * 0.72f + bob, cSz, cSz), ArcadeStyleUI.IconWinnerCrown, ScaleMode.ScaleToFit);
            }

            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, titleY, w, 72f * scale),
                "STORY SELESAI! SEKOLAH BEBAS!",
                Mathf.Clamp(Mathf.RoundToInt(54f * scale), 28, 70),
                -2.5f,
                ArcadeStyleUI.HotYellow,
                strokePx: 4.5f * scale,
                hotDropShadow: true);

            // 3. Summary Card with Hero Portrait + Run Stats
            ref readonly var hero = ref FighterRoster.Get(run.SelectedHeroId);
            float cardW = Mathf.Min(w * 0.76f, 820f * scale);
            float cardH = Mathf.Clamp(210f * scale, 155f, 245f);
            Rect card = new Rect((w - cardW) * 0.5f, titleY + 86f * scale, cardW, cardH);
            ArcadeStyleUI.DrawAccentCard(card, scale, ArcadeStyleUI.HotYellow);

            float pSz = cardH - 28f * scale;
            Rect pRect = new Rect(card.x + 18f * scale, card.y + 14f * scale, pSz, pSz);
            Texture2D heroTex = StoryAssetCache.GetFighterCard(run.SelectedHeroId);
            if (heroTex != null) GUI.DrawTexture(pRect, heroTex, ScaleMode.ScaleAndCrop);
            ArcadeStyleUI.DrawBorder(pRect, ArcadeStyleUI.HotYellow, 3f);

            float tx = pRect.xMax + 22f * scale;
            float tw = card.xMax - tx - 20f * scale;

            ArcadeStyleUI.DrawBodyText(new Rect(tx, card.y + 14f * scale, tw, 28f * scale),
                $"GELAR: {run.GetEndingRankTitle()}",
                Mathf.Clamp(Mathf.RoundToInt(18f * scale), 12, 23),
                ArcadeStyleUI.HotYellow,
                TextAnchor.MiddleLeft,
                italic: true);

            ArcadeStyleUI.DrawBodyText(new Rect(tx, card.y + 48f * scale, tw, 24f * scale),
                $"HERO: {hero.Name} ({hero.Archetype})",
                Mathf.Clamp(Mathf.RoundToInt(16f * scale), 11, 20),
                Color.white,
                TextAnchor.MiddleLeft);

            ArcadeStyleUI.DrawBodyText(new Rect(tx, card.y + 78f * scale, tw, 24f * scale),
                "TAHAPAN: 5 STAGE ACAK + FINAL BOSS KEPALA SEKOLAH — SELESAI!",
                Mathf.Clamp(Mathf.RoundToInt(14.5f * scale), 10, 18),
                ArcadeStyleUI.StaminaMint,
                TextAnchor.MiddleLeft);

            ArcadeStyleUI.DrawBodyText(new Rect(tx, card.y + 108f * scale, tw, 24f * scale),
                $"SKOR MORAL: {run.MoraleScore}   ·   PILIHAN BERANI: {run.BoldChoices}   ·   PILIHAN BIJAK: {run.CalmChoices}   ·   ULANG: {run.TotalRetries}",
                Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 18),
                ArcadeStyleUI.P1Cyan,
                TextAnchor.MiddleLeft);

            ArcadeStyleUI.DrawBodyText(new Rect(tx, card.y + 144f * scale, tw, 46f * scale),
                "Dekrit Tata Tertib Besi resmi dicabut! Seluruh siswa kembali bersatu dan bebas berkarya.",
                Mathf.Clamp(Mathf.RoundToInt(14.5f * scale), 10, 18),
                new Color(0.95f, 0.94f, 0.90f, 0.95f),
                TextAnchor.MiddleLeft);

            // 4. Stacked Action Buttons
            float btnW = Mathf.Clamp(330f * scale, 220f, 400f);
            float btnH = Mathf.Clamp(50f * scale, 36f, 58f);
            float gap = 12f * scale;
            float startY = card.yMax + 24f * scale;
            float startX = (w - btnW) * 0.5f;

            for (int i = 0; i < EndingButtons.Length; i++)
            {
                Rect row = new Rect(startX, startY + i * (btnH + gap), btnW, btnH);
                if (row.Contains(Event.current.mousePosition) && Event.current.type == EventType.Repaint)
                {
                    _selectedIndex = i;
                }
                if (ArcadeStyleUI.DrawSkewedButton(row, EndingButtons[i], i == _selectedIndex, scale))
                {
                    return (StoryEndingAction)(i + 1);
                }
            }

            return StoryEndingAction.None;
        }

        public StoryDefeatAction DrawDefeatOverlay(StoryRunState run)
        {
            ArcadeStyleUI.EnsureInit();
            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);

            WebMenuInput.SampleOncePerFrame();
            MenuPlayerPulse web = WebMenuInput.Any;
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || web.Up)
                _selectedIndex = (_selectedIndex - 1 + DefeatButtons.Length) % DefeatButtons.Length;
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) || web.Down)
                _selectedIndex = (_selectedIndex + 1) % DefeatButtons.Length;
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J) || web.Confirm)
                return (StoryDefeatAction)(_selectedIndex + 1);

            ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), ArcadeStyleUI.OverlayDim);

            ref readonly var st = ref run.CurrentStage;
            ref readonly var opp = ref FighterRoster.Get(st.OpponentId);

            float titleY = h * 0.16f;
            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, titleY, w, 78f * scale),
                st.IsFinalBoss ? "KALAH DARI KEPALA SEKOLAH!" : $"TERHENTI DI STAGE {st.StageNumber}!",
                Mathf.Clamp(Mathf.RoundToInt(58f * scale), 30, 74),
                -3f,
                ArcadeStyleUI.HpRed,
                strokePx: 4.5f * scale,
                hotDropShadow: true);

            float cardW = Mathf.Clamp(560f * scale, 320f, 680f);
            float cardH = Mathf.Clamp(72f * scale, 52f, 86f);
            Rect card = new Rect((w - cardW) * 0.5f, titleY + 86f * scale, cardW, cardH);
            ArcadeStyleUI.DrawAccentCard(card, scale, ArcadeStyleUI.HpRed);
            ArcadeStyleUI.DrawBodyText(card,
                $"{opp.Name} masih bertahan di {st.LocationName}!\nBangkit lagi — progres Story kamu tetap tersimpan!",
                Mathf.Clamp(Mathf.RoundToInt(17f * scale), 12, 21),
                Color.white,
                TextAnchor.MiddleCenter);

            float btnW = Mathf.Clamp(330f * scale, 220f, 400f);
            float btnH = Mathf.Clamp(54f * scale, 38f, 64f);
            float gap = 12f * scale;
            float startY = card.yMax + 24f * scale;
            float startX = (w - btnW) * 0.5f;

            for (int i = 0; i < DefeatButtons.Length; i++)
            {
                Rect row = new Rect(startX, startY + i * (btnH + gap), btnW, btnH);
                if (row.Contains(Event.current.mousePosition) && Event.current.type == EventType.Repaint)
                {
                    _selectedIndex = i;
                }
                if (ArcadeStyleUI.DrawSpeechBubbleButton(row, DefeatButtons[i], i == _selectedIndex, scale))
                {
                    return (StoryDefeatAction)(i + 1);
                }
            }

            return StoryDefeatAction.None;
        }
    }
}
