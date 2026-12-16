using System.Collections.Immutable;

namespace FrogSmashers.Core;

// How the main-menu Random mode picks the stage music: the arena's own
// default tracks, or a random track from every arena.
public enum RandomMusicMode
{
    Default,
    Random,
}

// How the main-menu Random mode picks the gameplay modifiers: the standard
// modifier set, or a randomly drawn set.
public enum RandomModifiersMode
{
    Default,
    Random,
}

public sealed record RandomMatchResult(GameRules Rules, uint Seed, int[] Colors, string? MusicPath);

public static class RandomMatchGenerator
{
    private static readonly (int Teams, int PerTeam)[] TeamShapes =
    [
        (2, 1),
        (2, 2),
        (3, 1),
        (2, 3),
        (3, 2),
    ];

    public static RandomMatchResult Generate(
        Random random,
        BotDifficulty difficulty,
        IReadOnlyList<MapData> maps,
        HashSet<int> previousColors,
        int matchRounds = 1,
        RandomMusicMode musicMode = RandomMusicMode.Random,
        RandomModifiersMode modifiersMode = RandomModifiersMode.Random
    )
    {
        if (matchRounds < 1 || !Enum.IsDefined(musicMode) || !Enum.IsDefined(modifiersMode))
            throw new ArgumentException("Invalid match rounds, music mode or modifiers mode");
        // Random matches may land on the Showdown stage too; this pool is local
        // to the generator, so the regular arena rotation stays Arena-only.
        var available = Enumerable
            .Range(0, maps.Count)
            .Where(index => maps[index].Role is MapRole.Arena or MapRole.Showdown)
            .ToArray();
        if (available.Length == 0)
            throw new ArgumentException("No arena maps available");

        int map = available[random.Next(available.Length)];
        // Landing on the Showdown stage does not enable Showdown rules: that mode
        // is a single last-frog-standing round ending the match after round 1 and
        // hiding the score HUD, which would silently discard matchRounds. Random
        // matches always run their configured rounds on whichever stage is drawn.
        string? music =
            musicMode == RandomMusicMode.Default ? PickStageMusic(random, maps[map]) : PickStageMusic(random, maps);
        var (format, scoring, playerCount, teams) = PickShape(random, matchRounds);
        int[] colors = DrawColors(random, playerCount, previousColors);
        foreach (int color in colors)
            previousColors.Add(color);

        var cpu = new bool[8];
        for (int slot = 1; slot < playerCount; slot++)
            cpu[slot] = true;

        var rules = new GameRules(
            playerCount: playerCount,
            cpuPlayers: cpu.ToImmutableArray(),
            colors: Pad(colors, index => index),
            format: format,
            scoring: scoring,
            botDifficulty: difficulty,
            teams: Pad(teams, index => index % 2),
            // Points draws its round target from the same 1-30 range the match
            // settings UI cycles through (0/AUTO is never drawn).
            winScore: scoring == ScoringMode.Points ? random.Next(1, 31) : 0,
            matchRounds: matchRounds,
            startingStocks: scoring == ScoringMode.Stocks ? 3 : 5,
            // The 180-second budget is split across the match's rounds.
            roundTimeSeconds: scoring == ScoringMode.Timed ? 180 / matchRounds : 0,
            showdown: false,
            mapOrder: [map],
            modifiers: modifiersMode == RandomModifiersMode.Default ? null : PickModifiers(random)
        );
        uint seed = (uint)random.Next(1, int.MaxValue);
        return new RandomMatchResult(rules, seed, colors, music);
    }

    private static (MatchFormat Format, ScoringMode Scoring, int Count, int[] Teams) PickShape(
        Random random,
        int matchRounds
    )
    {
        // Random never draws Crews: its crew-choice screen can trap a solo
        // player, so the third slot also falls through to a free-for-all.
        bool multiRound = matchRounds > 1;
        int pick = random.Next(multiRound ? 3 : 4);
        if (pick == 0)
        {
            int count = random.Next(2, 9);
            return (MatchFormat.Ffa, PickScoring(random, allowStocks: true), count, TeamsRoundRobin(count, 1));
        }
        if (pick == 1)
        {
            var (teamCount, perTeam) = TeamShapes[random.Next(TeamShapes.Length)];
            int count = teamCount * perTeam;
            return (
                MatchFormat.Teams,
                PickScoring(random, allowStocks: true),
                count,
                TeamsRoundRobin(count, teamCount)
            );
        }
        if (pick == 2 && !multiRound)
        {
            int count = random.Next(2, 9);
            return (MatchFormat.Ffa, ScoringMode.Points, count, TeamsRoundRobin(count, 1));
        }

        int flyCount = random.Next(2, 9);
        return (MatchFormat.Ffa, ScoringMode.Points, flyCount, TeamsRoundRobin(flyCount, 1));
    }

    private static ScoringMode PickScoring(Random random, bool allowStocks)
    {
        if (allowStocks && random.Next(3) == 0)
            return ScoringMode.Stocks;
        return random.Next(2) == 0 ? ScoringMode.Points : ScoringMode.Timed;
    }

    private static int[] TeamsRoundRobin(int count, int teamCount) =>
        Enumerable.Range(0, count).Select(index => index % teamCount).ToArray();

    private static ImmutableArray<int> Pad(int[] values, Func<int, int> fallback)
    {
        var result = new int[8];
        for (int index = 0; index < 8; index++)
            result[index] = index < values.Length ? values[index] : fallback(index);
        return result.ToImmutableArray();
    }

    private static int[] DrawColors(Random random, int count, HashSet<int> used)
    {
        var pool = Enumerable.Range(0, GameRules.MaxColors).Where(color => !used.Contains(color)).ToList();
        if (pool.Count < count)
        {
            used.Clear();
            pool = Enumerable.Range(0, GameRules.MaxColors).ToList();
        }

        var result = new int[count];
        for (int index = 0; index < count; index++)
        {
            int pick = random.Next(pool.Count);
            result[index] = pool[pick];
            pool.RemoveAt(pick);
        }

        return result;
    }

    private static GameModifiers PickModifiers(Random random)
    {
        bool flies = random.Next(2) == 0;
        bool tumble = flies && random.Next(2) == 0;
        bool explode = tumble && random.Next(2) == 0;
        int delay = random.Next(10, 61);
        return new GameModifiers
        {
            PhysicsFixes = random.Next(2) == 0,
            BodyBouncing = random.Next(2) == 0,
            BounceBeforeRecoveryOnly = random.Next(2) == 0,
            RedirectBounces = random.Next(2) == 0,
            TongueParry = random.Next(2) == 0,
            TongueJump = random.Next(2) == 0,
            ChargeTongues = random.Next(2) == 0,
            SuicidePenalty = random.Next(2) == 0,
            MatchScoring = random.Next(2) == 0 ? MatchScoring.RoundWins : MatchScoring.CumulativePoints,
            FlyEnabled = flies,
            FlyTumble = tumble,
            FlyExplode = explode,
            FlySpawnMinSeconds = delay,
            FlySpawnMaxSeconds = Math.Min(120, delay + random.Next(0, 31)),
        };
    }

    private static string? PickStageMusic(Random random, IReadOnlyList<MapData> maps) =>
        PickStageMusic(random, StageMusicPaths(maps));

    private static string? PickStageMusic(Random random, MapData map) =>
        PickStageMusic(random, StageMusicPaths([map]));

    private static string? PickStageMusic(Random random, string[] paths) =>
        paths.Length == 0 ? null : paths[random.Next(paths.Length)];

    // Looping stage music: the same tracks the audio layer plays from a map's
    // own sources (see Audio.Ambient), excluding intros and the fly loop.
    private static string[] StageMusicPaths(IReadOnlyList<MapData> maps) =>
        maps
            .Where(map => map.Role == MapRole.Arena && map.Id != "Showdown")
            .SelectMany(map => map.Audio)
            .Where(audio => audio.Active && audio.PlayOnAwake && audio.Loop && (audio.Music || audio.Path.Contains("/Music/")))
            .Select(audio => audio.Path)
            .Where(path =>
                !path.Contains("intro/", StringComparison.OrdinalIgnoreCase)
                && !path.Contains("FlyLoop", StringComparison.OrdinalIgnoreCase)
            )
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();
}
