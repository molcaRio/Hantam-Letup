using System;
using System.Collections.Generic;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public enum StoryFlowPhase
    {
        HeroSelect = 0,
        PrologueDialogue = 1,
        StageMap = 2,
        PreFightDialogue = 3,
        Fighting = 4,
        PostFightDialogue = 5,
        DefeatOverlay = 6,
        EndingScreen = 7
    }

    public struct StoryStageNode
    {
        public int StageNumber; // 1..6
        public string LocationName;
        public string LocationSubtitle;
        public int OpponentId;
        public int ArenaIndex; // 0..3 standard arenas; -1 = Ruang Kepala Sekolah custom backdrop
        public AIDifficulty Difficulty;
        public bool IsFinalBoss;
        public bool Cleared;
    }

    /// <summary>
    /// Tracks an active Story Mode run: 3 playable heroes (Patriot, Nerd Guy, Aisyah),
    /// 5 randomized opponent stages leading up to the Final Stage against Kepala Sekolah.
    /// </summary>
    public class StoryRunState
    {
        public const int PATRIOT_ID = 0;
        public const int KEPALA_SEKOLAH_ID = 1;
        public const int AISYAH_ID = 3;
        public const int NERD_GUY_ID = 5;

        public const int REGULAR_STAGE_COUNT = 5;
        public const int TOTAL_STAGE_COUNT = 6;

        public static readonly int[] PlayableHeroIds = { PATRIOT_ID, NERD_GUY_ID, AISYAH_ID };

        private static readonly string[] StageLocations =
        {
            "GERBANG SEKOLAH",
            "KORIDOR KELAS",
            "HALAMAN UPACARA",
            "ATAP GEDUNG SMA",
            "LORONG RUANG GURU",
            "RUANG KEPALA SEKOLAH"
        };

        private static readonly string[] StageSubtitles =
        {
            "Rintangan Pertama — Penerobosan Gerbang",
            "Rintangan Kedua — Blokade Lorong",
            "Rintangan Ketiga — Duel Lapangan Tengah",
            "Rintangan Keempat — Pertarungan Atap Senja",
            "Rintangan Kelima — Penjaga Terakhir",
            "FINAL STAGE — Sang Penguasa Tata Tertib"
        };

        private static readonly int[] RegularArenaCycle = { 3, 1, 2, 0, 3 };

        private static readonly AIDifficulty[] StageDifficulties =
        {
            AIDifficulty.Easy,
            AIDifficulty.Easy,
            AIDifficulty.Normal,
            AIDifficulty.Normal,
            AIDifficulty.Hard,
            AIDifficulty.Hard
        };

        public int SelectedHeroId = PATRIOT_ID;
        public int CurrentStageIndex; // 0..5
        public StoryStageNode[] Stages = new StoryStageNode[TOTAL_STAGE_COUNT];
        public StoryFlowPhase Phase = StoryFlowPhase.HeroSelect;

        // Interactive dialogue choice tracking & rewards
        public int MoraleScore;
        public int BoldChoices;
        public int CalmChoices;
        public int PendingSuperMeterBonus; // Applied at the start of the upcoming fight (0..300)
        public int TotalRetries;

        public static bool IsHeroUnlockedInStory(int charId)
        {
            return charId == PATRIOT_ID || charId == NERD_GUY_ID || charId == AISYAH_ID;
        }

        public static string GetHeroStoryTitle(int heroId)
        {
            switch (heroId)
            {
                case PATRIOT_ID: return "SANG PEMBELA KEADILAN SMA PATRIOT";
                case NERD_GUY_ID: return "STRATEGIS JENIUS PENAKLUK ATURAN";
                case AISYAH_ID: return "PENJAGA KETENANGAN & MARTABAT";
                default: return "PETARUNG STORY";
            }
        }

        public static string GetHeroStoryBio(int heroId)
        {
            switch (heroId)
            {
                case PATRIOT_ID:
                    return "Kepala Sekolah menerbitkan Dekrit Tata Tertib Besi yang membubarkan seluruh ekskul! Patriot maju paling depan untuk menuntut kebebasan siswa.";
                case NERD_GUY_ID:
                    return "Semua buku sains dan klub riset disita oleh aturan baru Kepala Sekolah. Dengan tas penuh alat tulis dan kalkulasi tajam, Nerd Guy menerobos maju!";
                case AISYAH_ID:
                    return "Ketertiban sejati lahir dari keadilan, bukan ketakutan. Aisyah melangkah mantap menembus 5 penjaga demi menyadarkan sang Kepala Sekolah.";
                default:
                    return "Melaju menuju Ruang Kepala Sekolah untuk membuktikan kebenaran.";
            }
        }

        public ref StoryStageNode CurrentStage => ref Stages[Math.Clamp(CurrentStageIndex, 0, TOTAL_STAGE_COUNT - 1)];

        public void ResetToHeroSelect()
        {
            SelectedHeroId = PATRIOT_ID;
            CurrentStageIndex = 0;
            Phase = StoryFlowPhase.HeroSelect;
            MoraleScore = 0;
            BoldChoices = 0;
            CalmChoices = 0;
            PendingSuperMeterBonus = 0;
            TotalRetries = 0;
        }

        public void StartNewRun(int heroId)
        {
            if (!IsHeroUnlockedInStory(heroId))
            {
                heroId = PATRIOT_ID;
            }

            SelectedHeroId = heroId;
            CurrentStageIndex = 0;
            MoraleScore = 0;
            BoldChoices = 0;
            CalmChoices = 0;
            PendingSuperMeterBonus = 0;
            TotalRetries = 0;

            BuildRandomizedStages(heroId);
            Phase = StoryFlowPhase.PrologueDialogue;
        }

        private void BuildRandomizedStages(int heroId)
        {
            // Pool of all non-boss heroes excluding the player's own hero (7 unique fighters -> pick 5)
            var candidates = new List<int>(FighterRoster.COUNT);
            for (int i = 0; i < FighterRoster.COUNT; i++)
            {
                if (i == KEPALA_SEKOLAH_ID || i == heroId) continue;
                candidates.Add(i);
            }

            // Fisher-Yates shuffle with fresh seed
            var rng = new Random(Guid.NewGuid().GetHashCode());
            for (int i = candidates.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                int tmp = candidates[i];
                candidates[i] = candidates[j];
                candidates[j] = tmp;
            }

            Stages = new StoryStageNode[TOTAL_STAGE_COUNT];
            for (int s = 0; s < REGULAR_STAGE_COUNT; s++)
            {
                int oppId = candidates[s % candidates.Count];
                Stages[s] = new StoryStageNode
                {
                    StageNumber = s + 1,
                    LocationName = StageLocations[s],
                    LocationSubtitle = StageSubtitles[s],
                    OpponentId = oppId,
                    ArenaIndex = RegularArenaCycle[s],
                    Difficulty = StageDifficulties[s],
                    IsFinalBoss = false,
                    Cleared = false
                };
            }

            // Stage 6 (Final Stage): Kepala Sekolah at Ruang Kepala Sekolah
            Stages[TOTAL_STAGE_COUNT - 1] = new StoryStageNode
            {
                StageNumber = TOTAL_STAGE_COUNT,
                LocationName = StageLocations[TOTAL_STAGE_COUNT - 1],
                LocationSubtitle = StageSubtitles[TOTAL_STAGE_COUNT - 1],
                OpponentId = KEPALA_SEKOLAH_ID,
                ArenaIndex = -1, // Special Boss Backdrop: Story_Stage_PrincipalOffice
                Difficulty = StageDifficulties[TOTAL_STAGE_COUNT - 1],
                IsFinalBoss = true,
                Cleared = false
            };
        }

        public string GetEndingRankTitle()
        {
            if (TotalRetries == 0 && MoraleScore >= 40) return "LEGENDA SEKOLAH TAK TERKALAHKAN";
            if (BoldChoices > CalmChoices) return "PENDOBRAK ATURAN BERAPI-API";
            if (CalmChoices > BoldChoices) return "PENJAGA BIJAKSANA & BERWIBAWA";
            return "PAHLAWAN KEBEBASAN SISWA";
        }
    }
}
