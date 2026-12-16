using FrogSmashers.Core;

namespace FrogSmashers.Client;

public sealed record MatchPreferences
{
    public MatchFormat Format { get; set; }
    public ScoringMode Scoring { get; set; }
    public BotDifficulty BotDifficulty { get; set; } = BotDifficulty.VeryEasy;
    public int WinScore { get; set; }
    public int StartingStocks { get; set; } = 5;
    public int MatchRounds { get; set; } = 6;
    public int FirstMap { get; set; }
    public bool ShuffleMaps { get; set; }
    public GameModifiers Modifiers { get; set; } = GameModifiers.Default;

    public void ChangeFormat(int amount)
    {
        Format = (MatchFormat)(((int)Format + amount + 3) % 3);
        if (Format == MatchFormat.Crews)
            Scoring = ScoringMode.Stocks;
    }

    // Difficulty never wraps: left at VeryEasy stays at VeryEasy and right
    // at Insane stays at Insane (requested instead of the old % 5 cycle that
    // jumped VeryEasy -> Insane on left). Confirmation for VeryEasy -> Easy
    // lives in the menu layer, not here: this stays a plain clamped step so
    // tests and callers that step directly keep working, and Training (which
    // uses World.ChangeTrainingDifficulty, not this) is unaffected by the modal.
    public void ChangeBotDifficulty(int amount) =>
        BotDifficulty = (BotDifficulty)Math.Clamp((int)BotDifficulty + amount, 0, 4);
}
