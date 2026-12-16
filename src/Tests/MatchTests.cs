using FrogSmashers.Core;
using static FrogSmashers.Tests.MechanicsFixture;
using static FrogSmashers.Tests.TestAssert;

namespace FrogSmashers.Tests;

internal static class MatchTests
{
    public static void RandomMusicModes()
    {
        static MapData Arena(string id, params string[] music) =>
            new()
            {
                Id = id,
                Role = MapRole.Arena,
                Audio = music
                    .Select(path => new SceneAudioData { Path = path, Active = true, PlayOnAwake = true, Loop = true, Music = true })
                    .ToList(),
            };

        var maps = new List<MapData>
        {
            Arena("alpha", "Audio/Music/alpha-one.ogg", "Audio/Music/alpha-two.ogg"),
            Arena("beta", "Audio/Music/beta-one.ogg"),
        };
        var random = new Random(2024);
        var usedColors = new HashSet<int>();
        bool sawAlphaDefault = false;
        bool sawBetaDefault = false;
        for (int attempt = 0; attempt < 60; attempt++)
        {
            var result = RandomMatchGenerator.Generate(
                random,
                BotDifficulty.Medium,
                maps,
                usedColors,
                1,
                RandomMusicMode.Default
            );
            string arena = maps[result.Rules.MapOrder[0]].Id;
            Check(
                result.MusicPath != null && result.MusicPath.Contains(arena, StringComparison.OrdinalIgnoreCase),
                "default random music comes from the picked arena"
            );
            sawAlphaDefault |= arena == "alpha";
            sawBetaDefault |= arena == "beta";
        }
        Check(sawAlphaDefault && sawBetaDefault, "default random music covers more than one arena");

        bool crossArena = false;
        for (int attempt = 0; attempt < 60 && !crossArena; attempt++)
        {
            var result = RandomMatchGenerator.Generate(
                random,
                BotDifficulty.Medium,
                maps,
                usedColors,
                1,
                RandomMusicMode.Random
            );
            string arena = maps[result.Rules.MapOrder[0]].Id;
            crossArena =
                result.MusicPath != null
                && !result.MusicPath.Contains(arena, StringComparison.OrdinalIgnoreCase);
        }
        Check(crossArena, "random random music can come from another arena");

        bool invalidRejected = false;
        try
        {
            RandomMatchGenerator.Generate(random, BotDifficulty.Medium, maps, usedColors, 1, (RandomMusicMode)42);
        }
        catch (ArgumentException)
        {
            invalidRejected = true;
        }
        Check(invalidRejected, "random match rejects an unknown music mode");

        for (int attempt = 0; attempt < 25; attempt++)
        {
            var result = RandomMatchGenerator.Generate(
                random,
                BotDifficulty.Medium,
                maps,
                usedColors,
                1,
                RandomMusicMode.Default,
                RandomModifiersMode.Default
            );
            Check(
                result.Rules.Modifiers == GameModifiers.Default,
                "default random modifiers match the standard set"
            );
        }

        var seenModifiers = new HashSet<GameModifiers> { GameModifiers.Default };
        for (int attempt = 0; attempt < 60 && seenModifiers.Count < 2; attempt++)
        {
            var result = RandomMatchGenerator.Generate(
                random,
                BotDifficulty.Medium,
                maps,
                usedColors,
                1,
                RandomMusicMode.Default,
                RandomModifiersMode.Random
            );
            seenModifiers.Add(result.Rules.Modifiers);
        }
        Check(seenModifiers.Count > 1, "random random modifiers vary across matches");

        bool invalidModifiersRejected = false;
        try
        {
            RandomMatchGenerator.Generate(
                random,
                BotDifficulty.Medium,
                maps,
                usedColors,
                1,
                RandomMusicMode.Default,
                (RandomModifiersMode)42
            );
        }
        catch (ArgumentException)
        {
            invalidModifiersRejected = true;
        }
        Check(invalidModifiersRejected, "random match rejects an unknown modifiers mode");
    }

    public static void Scoring()
    {
        var score = CreateWorld(new(winScore: 2, matchRounds: 1, roundFinishTicks: 2, scoreScreenTicks: 0));
        score.Players[1].X = 51;
        score.Players[1].LastHitBy = 0;
        score.Players[1].HitsTaken = 2;
        Step(score);
        Check(
            score.Match.Players[0].Score == 2
                && score.Match.Winner == 0
                && score.Match.Phase == MatchPhase.RoundFinished,
            "knockout awards combo-sized points and wins the round"
        );
        Check(
            score.Events.Single(e => e.Kind == SimulationEventKind.Death).ScoreDelta > 0,
            "round-winning death retains its awarded-score flag after the phase changes"
        );
        var lateDeath = CreateWorld(new(winScore: 1, playerCount: 3));
        lateDeath.Players[1].X = 51;
        lateDeath.Players[1].LastHitBy = 0;
        lateDeath.Players[2].X = 51;
        lateDeath.Players[2].LastHitBy = 1;
        Step(lateDeath);
        var deaths = lateDeath.Events.Where(e => e.Kind == SimulationEventKind.Death).ToArray();
        Check(
            deaths.Length == 2
                && deaths[0].ScoreDelta > 0
                && deaths[1].ScoreDelta == 0
                && lateDeath.Match.Players[1].Score == 0,
            "death after victory in the same tick must not produce a score award or overwrite winner text"
        );
        var uncredited = CreateWorld();
        uncredited.Players[1].X = 51;
        Step(uncredited);
        Check(
            uncredited.Events.Single(e => e.Kind == SimulationEventKind.Death).ScoreDelta == 0,
            "uncredited death emits no score award"
        );
        Step(score, count: 2);
        Check(
            score.Match.Phase == MatchPhase.MatchFinished && score.Match.Players[0].RoundWins == 1,
            "final round advances to match victory"
        );
        var teams = CreateWorld(new(playerCount: 4, format: MatchFormat.Teams, teams: [0, 0, 1, 1], winScore: 2));
        teams.Players[2].X = 51;
        teams.Players[2].LastHitBy = 0;
        teams.Players[2].HitsTaken = 2;
        Step(teams);
        Check(
            teams.Match.Players[0].Score == 2
                && teams.Match.Players[1].Score == 2
                && teams.Match.Players[0].RoundWins == 1
                && teams.Match.Players[1].RoundWins == 1,
            "team score and round wins are credited to every teammate"
        );
        var showdown = CreateWorld(new(playerCount: 4, format: MatchFormat.Teams, teams: [0, 0, 1, 1], showdown: true));
        showdown.Players[2].X = 51;
        showdown.Players[3].X = 51;
        Step(showdown);
        Check(
            showdown.Match.Phase == MatchPhase.RoundFinished
                && showdown.Match.Winner == 0
                && (showdown.Match.Players[2].Participation != Participation.Active),
            "team showdown ends when only one team survives"
        );
        Check(
            showdown.Events.Where(e => e.Kind == SimulationEventKind.Death).All(e => e.ScoreDelta == 0),
            "showdown deaths emit no score awards"
        );
    }

    public static void RandomMatchRoundsChoice()
    {
        var maps = Enumerable
            .Range(0, 3)
            .Select(index => new MapData { Id = "arena-" + index, Role = MapRole.Arena })
            .ToArray();
        foreach (int rounds in new[] { 1, 2, 3 })
        {
            var random = new Random(1000 + rounds);
            var usedColors = new HashSet<int>();
            for (int attempt = 0; attempt < 40; attempt++)
            {
                var result = RandomMatchGenerator.Generate(
                    random,
                    BotDifficulty.Medium,
                    maps,
                    usedColors,
                    rounds
                );
                Check(
                    result.Rules.MatchRounds == rounds,
                    $"random match carries the requested {rounds}-round count"
                );
                Check(
                    rounds == 1 || result.Rules.Format != MatchFormat.Crews,
                    "multi-round random matches skip crews, which resolves through its own bouts"
                );
                if (result.Rules.Scoring == ScoringMode.Timed)
                {
                    Check(
                        result.Rules.RoundTimeSeconds == 180 / rounds,
                        "timed random rounds split the 180-second budget across the match rounds"
                    );
                }
                if (result.Rules.Scoring == ScoringMode.Points)
                {
                    Check(
                        result.Rules.WinScore is >= 1 and <= 30,
                        "points random matches draw their round target from 1 to 30"
                    );
                }
                else
                {
                    Check(
                        result.Rules.WinScore == 0,
                        "non-points random matches carry no drawn round target"
                    );
                }
            }
        }

        var singleRound = new Random(7);
        var singleUsedColors = new HashSet<int>();
        bool sawTimed = false;
        for (int attempt = 0; attempt < 80; attempt++)
        {
            var result = RandomMatchGenerator.Generate(
                singleRound,
                BotDifficulty.Medium,
                maps,
                singleUsedColors,
                1
            );
            Check(
                result.Rules.Format != MatchFormat.Crews,
                "random matches never draw crews (crew-choice screen trap)"
            );
            sawTimed |= result.Rules.Scoring == ScoringMode.Timed;
        }
        Check(sawTimed, "single-round random matches keep timed shapes");

        foreach (int rounds in new[] { 2, 3 })
        {
            var timedRandom = new Random(3000 + rounds);
            var timedUsedColors = new HashSet<int>();
            bool sawMultiTimed = false;
            for (int attempt = 0; attempt < 80 && !sawMultiTimed; attempt++)
            {
                var result = RandomMatchGenerator.Generate(
                    timedRandom,
                    BotDifficulty.Medium,
                    maps,
                    timedUsedColors,
                    rounds
                );
                sawMultiTimed = result.Rules.Scoring == ScoringMode.Timed;
                if (sawMultiTimed)
                {
                    Check(
                        result.Rules.RoundTimeSeconds == 180 / rounds,
                        $"a {rounds}-round timed random match splits the 180-second budget"
                    );
                }
            }
            Check(sawMultiTimed, $"timed scoring is drawn in {rounds}-round random matches");
        }

        var showdownMaps = maps
            .Append(new MapData { Id = "showdown-stage", Role = MapRole.Showdown })
            .ToList();
        var showdownRandom = new Random(4242);
        var showdownUsedColors = new HashSet<int>();
        bool sawShowdown = false;
        for (int attempt = 0; attempt < 80 && !sawShowdown; attempt++)
        {
            var result = RandomMatchGenerator.Generate(
                showdownRandom,
                BotDifficulty.Medium,
                showdownMaps,
                showdownUsedColors,
                2
            );
            int mapIndex = result.Rules.MapOrder[0];
            sawShowdown = showdownMaps[mapIndex].Role == MapRole.Showdown;
            if (sawShowdown)
            {
                Check(!result.Rules.Showdown, "a drawn showdown stage does not enable showdown rules");
                var worldOnShowdownStage = new World(
                    new GameContent { Maps = showdownMaps },
                    result.Rules,
                    result.Seed
                );
                Check(!worldOnShowdownStage.Match.IsShowdown, "a random match on the showdown stage runs normally");
                Check(
                    worldOnShowdownStage.Match.AdvanceRound(result.Rules)
                        && worldOnShowdownStage.Match.RoundNumber == 2
                        && worldOnShowdownStage.Match.Phase != MatchPhase.MatchFinished,
                    "a two-round random match on the showdown stage advances to round two"
                );
            }
        }
        Check(sawShowdown, "the showdown stage can be drawn as a random match arena");

        bool invalidRejected = false;
        try
        {
            RandomMatchGenerator.Generate(new Random(1), BotDifficulty.Medium, maps, new HashSet<int>(), 0);
        }
        catch (ArgumentException)
        {
            invalidRejected = true;
        }
        Check(invalidRejected, "random match rejects a zero round count");

        var world = new World(
            new GameContent { Maps = [TestFixtures.Map()] },
            new GameRules(winScore: 1, matchRounds: 2, roundFinishTicks: 1, scoreScreenTicks: 0),
            123
        );
        foreach (var player in world.Players)
        {
            player.Alive = true;
            player.X = 0;
            player.Y = 0;
        }
        world.Players[1].X = 51;
        world.Players[1].LastHitBy = 0;
        Step(world);
        Check(
            world.Match.RoundNumber == 2 && world.Match.Phase == MatchPhase.Playing && world.Match.Winner == -1,
            "a two-round match starts its second round instead of finishing"
        );

        var timedWorld = new World(
            TestFixtures.Map(),
            new GameRules(
                scoring: ScoringMode.Timed,
                roundTimeSeconds: 1,
                winScore: 0,
                matchRounds: 2,
                roundFinishTicks: 1,
                scoreScreenTicks: 0
            ),
            123
        );
        timedWorld.Match.Players[0].Score = 3;
        timedWorld.Match.Players[1].Score = 1;
        for (int tick = 0; tick < World.TickRate + 2; tick++)
            timedWorld.Advance(new MatchInput[timedWorld.Players.Length]);
        Check(
            timedWorld.Match.RoundNumber == 2
                && timedWorld.Match.Phase == MatchPhase.Playing
                && timedWorld.Match.Players[0].RoundWins == 1,
            "the first timed round advances to round two instead of ending the match"
        );
        timedWorld.Match.Players[0].Score = 4;
        timedWorld.Match.Players[1].Score = 0;
        for (int tick = 0; tick < World.TickRate + 2; tick++)
            timedWorld.Advance(new MatchInput[timedWorld.Players.Length]);
        for (int tick = 0; tick <= timedWorld.Rules.ScoreScreenTicks; tick++)
            timedWorld.Advance(new MatchInput[timedWorld.Players.Length]);
        Check(
            timedWorld.Match.Phase == MatchPhase.MatchFinished && timedWorld.Match.Winner == 0,
            "the final timed round resolves the match by total score"
        );
    }

    public static void RoundProgression()
    {
        var campaign = new World(
            new GameContent
            {
                Maps =
                [
                    new() { Id = "first" },
                    new() { Id = "second" },
                    new() { Id = "Showdown", Role = MapRole.Showdown },
                ],
            },
            new(winScore: 1, matchRounds: 2, roundFinishTicks: 1, scoreScreenTicks: 0),
            123
        );
        foreach (var player in campaign.Players)
        {
            player.Alive = true;
            player.X = 0;
            player.Y = 0;
        }

        campaign.Players[1].X = 51;
        campaign.Players[1].LastHitBy = 0;
        Step(campaign);
        Check(
            campaign.Match.RoundNumber == 2 && campaign.Map.Id == "second" && campaign.Match.Players[0].RoundWins == 1,
            "campaign rotates arenas while retaining round wins"
        );
        foreach (var player in campaign.Players)
        {
            player.Alive = true;
            player.X = 0;
            player.Y = 0;
        }

        campaign.Players[0].X = 51;
        campaign.Players[0].LastHitBy = 1;
        Step(campaign);
        Check(
            campaign.Match.IsShowdown
                && campaign.Map.Id == "Showdown"
                && campaign.Match.Players.All(p => p.Participation == Participation.Active),
            "tied final standings route to the showdown arena"
        );
        var scoreboard = CreateWorld(new(winScore: 1, matchRounds: 1, roundFinishTicks: 1, scoreScreenTicks: 7));
        scoreboard.Players[1].X = 51;
        scoreboard.Players[1].LastHitBy = 0;
        Step(scoreboard);
        Check(
            scoreboard.Match.Phase == MatchPhase.RoundScores
                && scoreboard.Match.PhaseTicks == scoreboard.Rules.ScoreScreenTicks
                && scoreboard.Match.RoundNumber == 1
                && scoreboard.Match.Winner == 0,
            "winner celebration enters the configured standings screen before final victory"
        );
        var standingPosition = scoreboard.Players[0].Position;
        var standingAnimation = scoreboard.Players[0].AnimationTime;
        var standings = scoreboard.Capture();
        Step(scoreboard, new(1, 0, InputButtons.Jump | InputButtons.Attack), scoreboard.Rules.ScoreScreenTicks - 1);
        Check(
            scoreboard.Match.Phase == MatchPhase.RoundScores
                && scoreboard.Match.PhaseTicks == 1
                && scoreboard.Players[0].Position == standingPosition
                && scoreboard.Players[0].AnimationTime == standingAnimation,
            "standings advance network time while freezing actors and animation clocks"
        );
        var standingsHash = scoreboard.HashState();
        scoreboard.Restore(standings);
        Step(scoreboard, count: scoreboard.Rules.ScoreScreenTicks - 1);
        Check(
            scoreboard.HashState() == standingsHash,
            "standings countdown restores deterministically despite irrelevant player input"
        );
        Step(scoreboard);
        Check(
            scoreboard.Match.Phase == MatchPhase.MatchFinished,
            "final standings remain visible for their full duration before match victory"
        );
    }
}
