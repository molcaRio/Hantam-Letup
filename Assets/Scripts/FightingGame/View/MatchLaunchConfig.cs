using FightingGame.Netcode;
using FightingGame.Simulation;

namespace FightingGame.View
{
    /// <summary>
    /// Carries selected mode and defaults from MainMenuScene into FightScene.
    /// </summary>
    public static class MatchLaunchConfig
    {
        public static bool HasPendingSelection;
        public static FightSessionMode SelectedMode = FightSessionMode.VsCPU;
        public static AIDifficulty SelectedDifficulty = AIDifficulty.Normal;
        public static int P1CharacterId = 0;
        public static int P2CharacterId = 2;

        public static void SetSelection(FightSessionMode mode, AIDifficulty difficulty = AIDifficulty.Normal)
        {
            HasPendingSelection = true;
            SelectedMode = mode;
            SelectedDifficulty = difficulty;
        }
    }
}
