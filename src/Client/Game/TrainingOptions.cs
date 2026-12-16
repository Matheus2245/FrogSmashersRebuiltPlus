using System.Collections.Immutable;
using FrogSmashers.Core;

namespace FrogSmashers.Client;

// Local-only training setup, edited from the TRAINING page on the main menu.
// Color/Arena use -1 for "random"; real colors are 0..15 (GameRules.MaxColors)
// and real arenas are indices into ArenaRotation.Available(maps).
internal sealed class TrainingOptions
{
    public const int RandomColor = -1;
    public const int RandomArena = -1;
    public const int MaxBots = 7;

    public int BotCount { get; set; } = 1;
    public int ColorIndex { get; set; } = RandomColor;
    public int ArenaIndex { get; set; } = RandomArena;

    public void ChangeBotCount(int amount) => BotCount = Math.Clamp(BotCount + amount, 0, MaxBots);

    public void ChangeColor(int amount) =>
        ColorIndex = WrapPastRandom(ColorIndex + amount, GameRules.MaxColors);

    public void ChangeArena(IReadOnlyList<MapData> maps, int amount)
    {
        var available = ArenaRotation.Available(maps);
        if (available.Length == 0)
            return;
        // Cycle positions: 0 = random, 1..N = available[0..N-1]. A disabled or
        // unknown map is not in `available`, so treat it as the random position:
        // right from here picks the first arena and never looks stuck.
        int position = Array.IndexOf(available, ArenaIndex) + 1;
        int count = available.Length + 1;
        int wrapped = ((position + amount) % count + count) % count;
        ArenaIndex = wrapped == 0 ? RandomArena : available[wrapped - 1];
    }

    public int ResolveArena(IReadOnlyList<MapData> maps, Random random)
    {
        var available = ArenaRotation.Available(maps);
        if (available.Length == 0)
            throw new ArgumentException("No arena maps available");
        return ArenaIndex >= 0 && Array.IndexOf(available, ArenaIndex) >= 0
            ? ArenaIndex
            : available[random.Next(available.Length)];
    }

    public int ResolvePlayerColor(Random random) =>
        ColorIndex >= 0 ? ColorIndex : random.Next(GameRules.MaxColors);

    public GameRules CreateRules(IReadOnlyList<MapData> maps, Random random)
    {
        int arena = ResolveArena(maps, random);
        int playerCount = 1 + BotCount;
        var colors = new int[8];
        colors[0] = ResolvePlayerColor(random);
        var used = new HashSet<int> { colors[0] };
        for (int slot = 1; slot < playerCount; slot++)
        {
            int color;
            do
            {
                color = random.Next(GameRules.MaxColors);
            } while (used.Count < GameRules.MaxColors && !used.Add(color));
            colors[slot] = color;
        }
        for (int slot = playerCount; slot < 8; slot++)
            colors[slot] = slot;

        var cpu = new bool[8];
        var teams = new int[8];
        for (int slot = 0; slot < 8; slot++)
        {
            cpu[slot] = slot >= 1 && slot < playerCount;
            teams[slot] = slot;
        }

        return new GameRules(
            playerCount: playerCount,
            cpuPlayers: cpu.ToImmutableArray(),
            colors: colors.ToImmutableArray(),
            format: MatchFormat.Ffa,
            scoring: ScoringMode.Points,
            botDifficulty: BotDifficulty.Medium,
            training: true,
            trainingBotDifficulty: TrainingBotDifficulty.None,
            teams: teams.ToImmutableArray(),
            winScore: int.MaxValue,
            matchRounds: 1,
            startingStocks: 5,
            mapOrder: [arena],
            modifiers: GameModifiers.Default
        );
    }

    private static int WrapPastRandom(int value, int colorCount)
    {
        int count = colorCount + 1; // random sentinel plus every real color
        int wrapped = (value % count + count) % count;
        return wrapped == colorCount ? RandomColor : wrapped;
    }
}
