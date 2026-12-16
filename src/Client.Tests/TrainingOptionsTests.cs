using FrogSmashers.Client;
using FrogSmashers.Core;

internal static class TrainingOptionsTests
{
    private static MapData[] Maps() =>
    [
        new() { Id = "first", Name = "First", Role = MapRole.Arena },
        new() { Id = "trap", Name = "Trap", Role = MapRole.Presentation },
        new() { Id = "second", Name = "Second", Role = MapRole.Arena },
        new() { Id = "third", Name = "Third", Role = MapRole.Arena },
    ];

    public static void Run(Action<bool, string> check)
    {
        var options = new TrainingOptions();
        check(options.BotCount == 1, "training starts with one bot");
        check(options.ColorIndex == TrainingOptions.RandomColor, "training color starts random");
        check(options.ArenaIndex == TrainingOptions.RandomArena, "training arena starts random");

        options.ChangeBotCount(-1);
        check(options.BotCount == 0, "training can have zero bots");
        options.ChangeBotCount(-1);
        check(options.BotCount == 0, "training bot count clamps at zero");
        for (int i = 0; i < 10; i++)
            options.ChangeBotCount(1);
        check(options.BotCount == TrainingOptions.MaxBots, "training bot count clamps at the maximum");

        options.ColorIndex = 15;
        options.ChangeColor(1);
        check(options.ColorIndex == TrainingOptions.RandomColor, "color wraps from the last color to random");
        options.ChangeColor(1);
        check(options.ColorIndex == 0, "color wraps from random to the first color");
        options.ChangeColor(-1);
        check(options.ColorIndex == TrainingOptions.RandomColor, "color wraps back to random");
        options.ChangeColor(-1);
        check(options.ColorIndex == 15, "color wraps from random to the last color");

        var maps = Maps();
        options.ArenaIndex = 2;
        check(
            options.ResolveArena(maps, new Random(1)) == 2,
            "an explicitly chosen enabled arena is kept"
        );
        options.ArenaIndex = TrainingOptions.RandomArena;
        int resolved = options.ResolveArena(maps, new Random(42));
        check(
            ArenaRotation.Available(maps).Contains(resolved),
            "a random arena resolves to an enabled arena"
        );
        options.ArenaIndex = 1;
        int fallback = options.ResolveArena(maps, new Random(42));
        check(
            ArenaRotation.Available(maps).Contains(fallback),
            "a disabled arena falls back to a random enabled arena"
        );

        // Arena cycle (maps fixture: available = [0, 2, 3]). Right from RANDOM must
        // land on the first arena instead of snapping back to RANDOM.
        options.ArenaIndex = TrainingOptions.RandomArena;
        options.ChangeArena(maps, 1);
        check(options.ArenaIndex == 0, "arena cycles right from random to the first arena");
        options.ChangeArena(maps, 1);
        check(options.ArenaIndex == 2, "arena cycles right to the next enabled arena");
        options.ChangeArena(maps, 1);
        check(options.ArenaIndex == 3, "arena cycles right to the last arena");
        options.ChangeArena(maps, 1);
        check(options.ArenaIndex == TrainingOptions.RandomArena, "arena cycles right from last to random");
        options.ChangeArena(maps, -1);
        check(options.ArenaIndex == 3, "arena cycles left from random to the last arena");
        options.ChangeArena(maps, -1);
        check(options.ArenaIndex == 2, "arena cycles left to the previous arena");
        options.ChangeArena(maps, -1);
        check(options.ArenaIndex == 0, "arena cycles left to the first arena");
        options.ChangeArena(maps, -1);
        check(options.ArenaIndex == TrainingOptions.RandomArena, "arena cycles left from first to random");
        options.ArenaIndex = 1; // disabled presentation map in the fixture
        options.ChangeArena(maps, 1);
        check(options.ArenaIndex == 0, "arena cycles right from a disabled arena to the first arena");

        check(PlayerPalette.Name(TrainingOptions.RandomColor) == "RANDOM", "random color shows RANDOM");
        check(PlayerPalette.Name(0) == "OLIVE", "color 1 has a display name");
        check(PlayerPalette.Name(7) == "BLUE", "color 8 has a display name");
        check(PlayerPalette.Name(15) == "CYAN", "the last color has a display name");
        check(
            PlayerPalette.ColorNames.Length == PlayerPalette.Colors.Length,
            "every palette color has a display name"
        );

        var setup = new TrainingOptions { BotCount = 3, ColorIndex = 5, ArenaIndex = 3 };
        var rules = setup.CreateRules(maps, new Random(7));
        check(rules.Training, "training rules are marked as training");
        check(
            rules.TrainingBotDifficulty == TrainingBotDifficulty.None,
            "training bots start idle in the created rules"
        );
        check(rules.PlayerCount == 4, "training player count includes the player and the bots");
        check(rules.CpuPlayers[0] == false, "the training player is human");
        check(
            rules.CpuPlayers.Skip(1).Take(3).All(cpu => cpu),
            "every training bot seat is a CPU seat"
        );
        check(rules.Colors[0] == 5, "the chosen player color is applied");
        check(
            rules.Colors.Take(4).Distinct().Count() == 4,
            "training frogs never share a color"
        );
        check(
            rules.MapOrder.Length == 1 && rules.MapOrder[0] == 3,
            "the chosen arena is the only map"
        );
        check(rules.Format == MatchFormat.Ffa, "training uses free-for-all");
        check(rules.Scoring == ScoringMode.Points, "training uses points scoring");
        check(rules.MatchRounds == 1, "training is a single round");
        check(rules.StartBlockedReason() == null, "training rules can start");

        var solo = new TrainingOptions { BotCount = 0 };
        var soloRules = solo.CreateRules(maps, new Random(3));
        check(soloRules.PlayerCount == 1, "training supports practicing alone");
        check(soloRules.StartBlockedReason() == null, "solo training can start");
        check(
            !soloRules.CpuPlayers.Any(cpu => cpu),
            "solo training has no CPU seats"
        );

        Console.WriteLine("Training options passed");
    }
}
