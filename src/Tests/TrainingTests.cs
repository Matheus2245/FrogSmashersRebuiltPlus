using FrogSmashers.Core;
using static FrogSmashers.Tests.TestAssert;
using static FrogSmashers.Tests.TestFixtures;

namespace FrogSmashers.Tests;

internal static class TrainingTests
{
    private static GameRules TrainingRules(int players = 2, ScoringMode scoring = ScoringMode.Points) =>
        new(
            playerCount: players,
            cpuPlayers: [false, true, true, true, true, true, true, true],
            scoring: scoring,
            training: true,
            mapOrder: [0]
        );

    private static MatchInput[] Inputs(World world, InputFrame playerFrame)
    {
        var inputs = new MatchInput[world.Players.Length];
        for (int slot = 0; slot < inputs.Length; slot++)
            inputs[slot] = new(slot == 0 ? playerFrame : default(InputFrame));
        return inputs;
    }

    public static void Run()
    {
        RejectsTrainingLobby();
        BotDifficultyBehavior();
        HitDoesNotAccumulateDamage();
        DeathKeepsStockAndParticipation();
        EveryBotSpawnsVisible();
        Console.WriteLine("Training checks passed");
    }

    // Regression: an arena with fewer spawn points than players (4 points,
    // 8 frogs) used to spawn the extra frogs exactly on top of an occupied
    // point. Idle training bots never moved, so only some bots were visible
    // until a difficulty was picked and they walked apart.
    private static void EveryBotSpawnsVisible()
    {
        var map = Map();
        map.Spawns = Enumerable
            .Range(0, 4)
            .Select(p => new PointData { X = -14 + p * 9, Y = 2 })
            .ToList();
        var world = new World(map, TrainingRules(players: 8), 3);
        for (int tick = 0; tick < 300; tick++)
            world.Advance(Inputs(world, default));

        Check(
            world.Players.All(p => p.Alive),
            "Every training frog must spawn alive in a crowded arena"
        );
        // A frog is 2 units wide, so two frogs resting at the same height
        // with centres closer than 2 units overlap and hide each other.
        for (int slot = 0; slot < world.Players.Length; slot++)
            for (int other = slot + 1; other < world.Players.Length; other++)
            {
                var a = world.Players[slot];
                var b = world.Players[other];
                bool overlapping =
                    Fixed.Abs(a.X - b.X) < Fixed.FromDecimal(2m)
                    && Fixed.Abs(a.Y - b.Y) < Fixed.FromDecimal(2m);
                Check(!overlapping, "No two frogs may come to rest overlapping each other");
            }
    }

    private static void RejectsTrainingLobby()
    {
        bool thrown = false;
        try
        {
            _ = new GameRules(playerCount: 4, lobby: true, training: true);
        }
        catch (ArgumentException)
        {
            thrown = true;
        }

        Check(thrown, "Training combined with a lobby must be rejected");
        Check(
            new GameRules(playerCount: 1, training: true).StartBlockedReason() == null,
            "Training with zero bots must be allowed to start"
        );
        Check(
            new GameRules(playerCount: 1).StartBlockedReason() != null,
            "A regular match with one player must still be blocked"
        );
    }

    private static void BotDifficultyBehavior()
    {
        var world = new World(Map(), TrainingRules(), 7);
        Check(world.Rules.Training, "Training world reports training rules");
        Check(world.TrainingDifficulty == TrainingBotDifficulty.None, "Training bots start idle");
        Check(world.EffectiveBotDifficulty == BotDifficulty.Easy, "Idle training falls back to Easy internally");

        for (int tick = 0; tick < 30; tick++)
        {
            world.Advance(Inputs(world, default));
            Check(world.Players[1].PreviousInput == default, "Idle training bot must not receive input");
        }

        world.SetTrainingDifficulty(TrainingBotDifficulty.Hard);
        Check(world.TrainingDifficulty == TrainingBotDifficulty.Hard, "Training difficulty can be raised");
        Check(world.EffectiveBotDifficulty == BotDifficulty.Hard, "Hard training maps to Hard bot difficulty");

        world.SetTrainingDifficulty(TrainingBotDifficulty.Insane);
        Check(world.TrainingDifficulty == TrainingBotDifficulty.Insane, "Training difficulty can reach Insane");
        Check(
            world.EffectiveBotDifficulty == BotDifficulty.Insane,
            "Insane training maps to Insane bot difficulty"
        );

        bool botActed = false;
        for (int tick = 0; tick < 240 && !botActed; tick++)
        {
            world.Advance(Inputs(world, default));
            botActed = world.Players[1].PreviousInput != default;
        }

        Check(botActed, "Active training bot must generate input");

        world.FreezeTrainingBots();
        Check(world.TrainingDifficulty == TrainingBotDifficulty.None, "Freezing training returns bots to idle");
        world.Advance(Inputs(world, default));
        Check(world.Players[1].PreviousInput == default, "Frozen training bot must not receive input");

        world.SetTrainingDifficulty(TrainingBotDifficulty.None);
        world.ChangeTrainingDifficulty(1);
        Check(world.TrainingDifficulty == TrainingBotDifficulty.VeryEasy, "Difficulty cycling advances None to VeryEasy");
        Check(world.EffectiveBotDifficulty == BotDifficulty.VeryEasy, "VeryEasy training maps to VeryEasy bot difficulty");
        world.ChangeTrainingDifficulty(1);
        Check(world.TrainingDifficulty == TrainingBotDifficulty.Easy, "Difficulty cycling advances VeryEasy to Easy");
        Check(world.EffectiveBotDifficulty == BotDifficulty.Easy, "Easy training maps to Easy bot difficulty");
        world.ChangeTrainingDifficulty(1);
        Check(world.TrainingDifficulty == TrainingBotDifficulty.Medium, "Difficulty cycling advances Easy to Medium");
        Check(
            world.EffectiveBotDifficulty == BotDifficulty.Medium,
            "Medium training maps to Medium bot difficulty"
        );
        world.ChangeTrainingDifficulty(1);
        Check(world.TrainingDifficulty == TrainingBotDifficulty.Hard, "Difficulty cycling advances Medium to Hard");
        world.ChangeTrainingDifficulty(1);
        Check(world.TrainingDifficulty == TrainingBotDifficulty.Insane, "Difficulty cycling advances Hard to Insane");
        Check(
            world.EffectiveBotDifficulty == BotDifficulty.Insane,
            "Cycled Insane training maps to Insane bot difficulty"
        );
        world.ChangeTrainingDifficulty(1);
        Check(world.TrainingDifficulty == TrainingBotDifficulty.None, "Difficulty cycling wraps back to None");
        world.ChangeTrainingDifficulty(-1);
        Check(
            world.TrainingDifficulty == TrainingBotDifficulty.Insane,
            "Difficulty cycling backwards from None wraps to Insane"
        );
    }

    private static void HitDoesNotAccumulateDamage()
    {
        var world = MechanicsFixture.CreateWorld(TrainingRules());
        var attacker = world.Players[0];
        var victim = world.Players[1];
        victim.X = attacker.X + Fixed.FromDecimal(4m);
        victim.Y = attacker.Y;
        victim.VX = default;
        victim.VY = default;
        victim.HitsTaken = 0;
        attacker.Facing = 1;

        bool hit = false;
        for (int tick = 0; tick < 90 && !hit; tick++)
        {
            var frame = tick < 3
                ? new InputFrame(0, 0, InputButtons.Attack)
                : default(InputFrame);
            world.Advance(Inputs(world, frame));
            hit = world.Events.Any(e => e.Kind == SimulationEventKind.Hit && e.Player == 1);
        }

        Check(hit, "Training attacks must still land");
        Check(victim.HitsTaken == 0, "Training hits must not accumulate damage");
        Check(victim.Mode == CharacterMode.Bouncing, "Training hits must keep knockback reactions");
        Check(victim.LastHitBy == 0, "Training hits must keep hit attribution");
        Check(world.Match.Players[0].Score == 0, "Training hits must not award points");
        Check(world.Match.Players[1].Score == 0, "Training hits must not change victim score");
    }

    private static void DeathKeepsStockAndParticipation()
    {
        var world = new World(Map(), TrainingRules(scoring: ScoringMode.Stocks), 13);
        world.Players[1].SpawnTicks = 0;
        var victim = world.Players[1];
        for (int tick = 0; tick < 5; tick++)
            world.Advance(Inputs(world, default));

        Check(world.Match.Phase == MatchPhase.Playing, "Training starts in the playing phase");
        int stocksBefore = world.Match.Players[1].Stocks;
        bool died = false;
        for (int tick = 0; tick < 600 && !died; tick++)
        {
            var current = world.Players[1];
            current.SpawnTicks = 0;
            current.Y = Fixed.FromDecimal(-30m);
            current.X = default;
            current.VX = default;
            current.VY = default;
            world.Advance(Inputs(world, default));
            died = world.Events.Any(e => e.Kind == SimulationEventKind.Death && e.Player == 1);
            if (died)
                break;
        }

        Check(died, "Training victim must die out of bounds");
        Check(
            world.Match.Players[1].Stocks == stocksBefore,
            "Training death must not consume a stock"
        );
        Check(
            world.Match.Players[1].Participation == Participation.Active,
            "Training death must not eliminate the player"
        );
        Check(world.Match.Players[0].Score == 0, "Training death must not award points");
    }
}
