using FrogSmashers.Core;
using static FrogSmashers.Tests.TestAssert;

namespace FrogSmashers.Tests;

// Behavioral checks for the non-straight / gapped navigation fixes and the
// moving charged strike. Maps are built with two platforms separated by a
// gap over the kill bounds; the player slot is driven by a CPU opponent on
// the far side so the bot always has a reason to cross.
internal static class BotSafetyTests
{
    public static void Run()
    {
        ImpossibleGapIsNeverAttempted();
        ReachableGapIsCrossed();
        BotBrakesAtEdgeOfImpossibleGap();
        MovingChargeApproachesAndReleases();
        StairDescentStopsBeforeImpossibleGap();
        NarrowDescentLandingIsAimed();
        ImpossibleGapSurvivesLongRun();
        VeryEasyIsHostileUpClose();
        VeryEasyNeverPredictsOrReadsInput();
        VeryEasySurvivesImpossibleGap();
    }

    private static MapData GapMap(decimal gapWidth)
    {
        const decimal platformWidth = 16;
        const decimal platformTop = 0;
        var leftCenter = -gapWidth / 2 - platformWidth / 2;
        var rightCenter = gapWidth / 2 + platformWidth / 2;
        return new MapData
        {
            Id = "bot-safety",
            Name = "Bot safety test arena",
            KillBounds = new BoundsData { Left = -40, Right = 40, Bottom = -16, Top = 32 },
            Collision =
            [
                new BoxData { X = leftCenter, Y = platformTop - 1, Width = platformWidth, Height = 2 },
                new BoxData { X = rightCenter, Y = platformTop - 1, Width = platformWidth, Height = 2 },
            ],
            Spawns = [new() { X = leftCenter, Y = 2 }, new() { X = rightCenter, Y = 2 }],
            FlySpawn = new() { X = 0, Y = 8 },
        };
    }

    private static World GapWorld(decimal gapWidth, BotDifficulty difficulty)
    {
        var rules = new GameRules(
            playerCount: 2,
            cpuPlayers: [true, false, false, false, false, false, false, false],
            botDifficulty: difficulty
        );
        var world = new World(GapMap(gapWidth), rules, 4242);
        var bot = world.Players[0];
        var target = world.Players[1];
        bot.Alive = true;
        bot.OnGround = true;
        bot.X = Fixed.FromDecimal(-gapWidth / 2 - 4m);
        bot.Y = Fixed.Zero;
        bot.VX = default;
        bot.VY = default;
        bot.SpawnTicks = 9999;
        target.Alive = true;
        target.OnGround = true;
        target.X = Fixed.FromDecimal(gapWidth / 2 + 4m);
        target.Y = Fixed.Zero;
        target.VX = default;
        target.VY = default;
        target.SpawnTicks = 9999;
        return world;
    }

    private static void Advance(World world, int ticks = 1)
    {
        for (int i = 0; i < ticks; i++)
            world.Advance([new MatchInput(default), new MatchInput(default)]);
    }

    // The bot must neither jump nor walk into a gap it cannot cross, and it
    // must stay on its own platform for a sustained chase.
    private static void ImpossibleGapIsNeverAttempted()
    {
        var world = GapWorld(14, BotDifficulty.Hard);
        bool jumped = false;
        bool crossed = false;
        for (int tick = 0; tick < 600; tick++)
        {
            Advance(world);
            var bot = world.Players[0];
            jumped |= bot.PreviousInput.Jump;
            crossed |= bot.X > Fixed.Zero;
            Check(bot.X < Fixed.FromDecimal(-4m), "Bot entered an impossible gap");
        }

        Check(!jumped, "Bot jumped toward an impossible gap");
        Check(!crossed, "Bot crossed an impossible gap");
    }

    // A short gap inside real jump reach must still be crossed.
    private static void ReachableGapIsCrossed()
    {
        var world = GapWorld(5, BotDifficulty.Medium);
        bool crossed = false;
        for (int tick = 0; tick < 600 && !crossed; tick++)
        {
            Advance(world);
            crossed = world.Players[0].X > Fixed.Zero;
        }

        Check(crossed, "Bot failed to cross a reachable gap");
    }

    // At full run speed the bot must brake before the rim instead of
    // carrying momentum into the void.
    private static void BotBrakesAtEdgeOfImpossibleGap()
    {
        var world = GapWorld(14, BotDifficulty.Medium);
        var bot = world.Players[0];
        bot.X = Fixed.FromDecimal(-9m);
        bot.VX = Fixed.FromDecimal(20m);
        Advance(world, 30);
        Check(
            world.Players[0].X < Fixed.FromDecimal(-5m),
            "Bot sprinted off the edge instead of braking"
        );
    }

    // Narrow stair descent ending on a short ledge before an impossible gap:
    // momentum from above must not carry the bot off the lower rim.
    private static void StairDescentStopsBeforeImpossibleGap()
    {
        foreach (var difficulty in new[] { BotDifficulty.Easy, BotDifficulty.Medium, BotDifficulty.Hard })
        {
            var map = new MapData
            {
                Id = "bot-stair-safety",
                Name = "Bot stair safety test arena",
                KillBounds = new BoundsData { Left = -40, Right = 40, Bottom = -16, Top = 32 },
                Collision =
                [
                    // Upper platform, then a narrow step, then a short lower
                    // ledge; a 14u impossible gap follows it with the target
                    // waiting on the far side.
                    new BoxData { X = -20, Y = 3, Width = 16, Height = 2 },
                    new BoxData { X = -11, Y = 1, Width = 4, Height = 2 },
                    new BoxData { X = -4, Y = -1, Width = 6, Height = 2 },
                    new BoxData { X = 15, Y = -1, Width = 16, Height = 2 },
                ],
                Spawns = [new() { X = -20, Y = 6 }, new() { X = 15, Y = 2 }],
                FlySpawn = new() { X = 0, Y = 8 },
            };
            var world = new World(map, new GameRules(
                playerCount: 2,
                cpuPlayers: [true, false, false, false, false, false, false, false],
                botDifficulty: difficulty
            ), 5150);
            var bot = world.Players[0];
            var target = world.Players[1];
            bot.Alive = true;
            bot.OnGround = true;
            bot.X = Fixed.FromDecimal(-22m);
            bot.Y = Fixed.FromDecimal(4m);
            bot.SpawnTicks = 9999;
            target.Alive = true;
            target.OnGround = true;
            target.X = Fixed.FromDecimal(12m);
            target.Y = Fixed.Zero;
            target.SpawnTicks = 9999;

            for (int tick = 0; tick < 1200; tick++)
            {
                Advance(world);
                var current = world.Players[0];
                Check(current.Alive, $"Bot ({difficulty}) died descending stairs toward an impossible gap");
                Check(current.X < Fixed.FromDecimal(0m), $"Bot ({difficulty}) walked off the stair ledge into the gap");
            }
        }
    }

    private static void NarrowDescentLandingIsAimed()
    {
        var map = new MapData
        {
            Id = "bot-descent-aim",
            Name = "Bot descent aim test arena",
            KillBounds = new BoundsData { Left = -40, Right = 40, Bottom = -16, Top = 32 },
            Collision =
            [
                // High platform (top 6) the bot descends from, a NARROW low
                // platform (top 2, W10) and a continuation platform (top 2)
                // where the target stands, over a continuous lower floor
                // (top -4) like real stages. Without landing aim, full-speed
                // momentum sails over the narrow platform into the floor.
                new BoxData { X = -20, Y = 5, Width = 16, Height = 2 },
                new BoxData { X = -2, Y = 1, Width = 10, Height = 2 },
                new BoxData { X = 12, Y = 1, Width = 10, Height = 2 },
                new BoxData { X = 0, Y = -5, Width = 80, Height = 2 },
            ],
            Spawns = [new() { X = -20, Y = 6 }, new() { X = 15, Y = 2 }],
            FlySpawn = new() { X = 0, Y = 8 },
        };
        var world = new World(map, new GameRules(
            playerCount: 2,
            cpuPlayers: [true, false, false, false, false, false, false, false],
            botDifficulty: BotDifficulty.Hard
        ), 5151);
        var bot = world.Players[0];
        var target = world.Players[1];
        bot.Alive = true;
        bot.OnGround = true;
        bot.X = Fixed.FromDecimal(-22m);
        bot.Y = Fixed.FromDecimal(6m);
        bot.SpawnTicks = 9999;
        target.Alive = true;
        target.OnGround = true;
        target.X = Fixed.FromDecimal(12m);
        target.Y = Fixed.FromDecimal(2m);
        target.SpawnTicks = 9999;

        bool touchedLowPlatform = false;
        for (int tick = 0; tick < 600; tick++)
        {
            Advance(world);
            var current = world.Players[0];
            Check(current.Alive, "Bot died during narrow descent");

            // Narrow low platform top is Y=2 (Box Y=1, H=2 -> top = 2);
            // feet on it means OnGround at Y=2 within its X span [-7, 3].
            if (
                current.OnGround
                && current.Y == Fixed.FromDecimal(2m)
                && current.X >= Fixed.FromDecimal(-7m)
                && current.X <= Fixed.FromDecimal(3m)
            )
            {
                touchedLowPlatform = true;
            }

        }

        Check(touchedLowPlatform, "Bot never landed on the narrow low platform belt during descent");
    }

    // Medium/Hard bots charge while moving: the swing starts before contact
    // and fires during the approach, not after stopping.
    private static void MovingChargeApproachesAndReleases()
    {
        foreach (var difficulty in new[] { BotDifficulty.Medium, BotDifficulty.Hard })
        {
            var world = new World(GapMap(20), new GameRules(
                playerCount: 2,
                cpuPlayers: [true, false, false, false, false, false, false, false],
                botDifficulty: difficulty
            ), 77);
            var bot = world.Players[0];
            var target = world.Players[1];
            // Both frogs on the SAME (left) platform of GapMap(20), which
            // spans X -26..-10: the target must stand on solid ground 8u away,
            // inside the moving-charge window (4..9u), or it falls into the
            // gap and the bot correctly stops at the rim without charging.
            decimal startX = -20;
            bot.Alive = true;
            bot.OnGround = true;
            bot.X = Fixed.FromDecimal(startX);
            bot.Y = Fixed.Zero;
            bot.SpawnTicks = 9999;
            target.Alive = true;
            target.OnGround = true;
            target.X = Fixed.FromDecimal(startX + 8m);
            target.Y = Fixed.Zero;
            target.SpawnTicks = 9999;

            bool chargedWhileMoving = false;
            bool releasedWhileMoving = false;
            for (int tick = 0; tick < 240; tick++)
            {
                Advance(world);
                var current = world.Players[0];
                chargedWhileMoving |= current.AttackCharge > default(Fixed) && Fixed.Abs(current.VX) > OneUnit;
                releasedWhileMoving |= world.Events.Any(e =>
                    e.Kind == SimulationEventKind.Swing && e.Player == 0 && Fixed.Abs(current.VX) > OneUnit);
            }

            Check(chargedWhileMoving, $"Bot ({difficulty}) did not charge while moving");
            Check(releasedWhileMoving, $"Bot ({difficulty}) did not release while moving");
        }
    }

    private static readonly Fixed OneUnit = Fixed.FromDecimal(1m);

    // Long simulation on the impossible-gap map: the bot must never die by
    // falling into the gap it cannot cross.
    private static void ImpossibleGapSurvivesLongRun()
    {
        foreach (var difficulty in new[] { BotDifficulty.Easy, BotDifficulty.Medium, BotDifficulty.Hard })
        {
            var world = GapWorld(14, difficulty);
            int deaths = 0;
            for (int tick = 0; tick < 1800; tick++)
            {
                Advance(world);
                deaths += world.Events.Count(e => e.Kind == SimulationEventKind.Death && e.Player == 0);
                Check(world.Players[0].Alive, $"Bot ({difficulty}) died on an impossible gap");
            }

            Check(deaths == 0, $"Bot ({difficulty}) died {deaths} times on an impossible gap");
        }
    }

    // VeryEasy profile helpers: a long flat platform (X spans -30..30) with
    // the CPU bot on the left and a scripted human target on the right.
    private static (World World, PlayerState Bot, PlayerState Target) VeryEasyWorld(
        BotDifficulty difficulty,
        decimal botX,
        decimal targetX,
        int halfWidth = 30
    )
    {
        var map = new MapData
        {
            Id = "bot-veryeasy",
            Name = "Bot very easy test arena",
            KillBounds = new BoundsData { Left = -(halfWidth + 10), Right = halfWidth + 10, Bottom = -16, Top = 32 },
            Collision = [new BoxData { X = 0, Y = -1, Width = halfWidth * 2, Height = 2 }],
            Spawns = [new() { X = -14, Y = 2 }, new() { X = 14, Y = 2 }],
            FlySpawn = new() { X = 0, Y = 8 },
        };
        var world = new World(map, new GameRules(
            playerCount: 2,
            cpuPlayers: [true, false, false, false, false, false, false, false],
            botDifficulty: difficulty
        ), 9090);
        var bot = world.Players[0];
        var target = world.Players[1];
        bot.Alive = true;
        bot.OnGround = true;
        bot.X = Fixed.FromDecimal(botX);
        bot.Y = Fixed.Zero;
        bot.VX = default;
        bot.VY = default;
        bot.SpawnTicks = 9999;
        target.Alive = true;
        target.OnGround = true;
        target.X = Fixed.FromDecimal(targetX);
        target.Y = Fixed.Zero;
        target.VX = default;
        target.VY = default;
        target.SpawnTicks = 9999;
        return (world, bot, target);
    }

    private static void AdvanceWith(World world, InputFrame targetFrame)
    {
        world.Advance([new MatchInput(default), new MatchInput(targetFrame)]);
    }

    // Present-tense but hostile: on a flat arena the VeryEasy bot closes the
    // distance on a stationary target and keeps swinging at it.
    private static void VeryEasyIsHostileUpClose()
    {
        var (world, bot, target) = VeryEasyWorld(BotDifficulty.VeryEasy, -10, 6);
        bool gotClose = false;
        bool swung = false;
        bool hitTarget = false;
        for (int tick = 0; tick < 800; tick++)
        {
            AdvanceWith(world, default);
            if (Fixed.Abs(target.X - bot.X) < Fixed.FromDecimal(6m))
                gotClose = true;
            swung |= bot.PreviousInput.Attack;
            hitTarget |= world.Events.Any(e =>
                e.Kind == SimulationEventKind.Hit && e.Player == 1 && e.Other == 0);
            // The first Hit is usually the tongue at long range, and the
            // bot's first swing can come a few ticks after it drags the
            // target in; only stop once all three signals were observed.
            if (hitTarget && gotClose && swung)
                break;
        }

        Check(gotClose, "VeryEasy bot must close distance on a stationary target");
        Check(swung, "VeryEasy bot must swing at close range");
        Check(hitTarget, "VeryEasy bot must land hits on a stationary target");
    }

    // The defining VeryEasy contract: it never forecasts the opponent and
    // never reacts to what the opponent is doing.
    //  a) No pursuit/aim lead: a target walking straight gets out of range,
    //     so the bot rarely lands a hit and never tongues a moving target down.
    //  b) No input reads: it does not jump away from a charging foe, does not
    //     dodge an incoming tongue, and does not back off — it walks in.
    private static void VeryEasyNeverPredictsOrReadsInput()
    {
        // (a) Moving target: walk the human right at full speed on a long
        // runway (same run speed as the bot, so the gap never closes; a
        // tongue aimed at the CURRENT center always lands behind it).
        var (worldA, botA, targetA) = VeryEasyWorld(BotDifficulty.VeryEasy, -12, 0, halfWidth: 200);
        int hitsOnMoving = 0;
        for (int tick = 0; tick < 480; tick++)
        {
            AdvanceWith(worldA, new InputFrame(1, 0, InputButtons.None));
            hitsOnMoving += worldA.Events.Count(e =>
                e.Kind == SimulationEventKind.Hit && e.Player == 1 && e.Other == 0);
        }

        Check(targetA.X > Fixed.FromDecimal(60m), "Scripted target must actually flee the bot");

        Check(
            hitsOnMoving <= 2,
            $"VeryEasy landed {hitsOnMoving} hits on a walking-away target (expected at most 2)"
        );

        // (b) Charging foe point blank: VeryEasy must not jump away or
        // retreat — it keeps pressing forward into the swing.
        var (worldB, botB, targetB) = VeryEasyWorld(BotDifficulty.VeryEasy, -4, 0);
        botB.Facing = 1;
        bool jumpedAway = false;
        bool retreated = false;
        for (int tick = 0; tick < 120; tick++)
        {
            // Human holds a full charge aimed at the bot, staring it down.
            AdvanceWith(worldB, new InputFrame(1, 0, InputButtons.Attack));
            jumpedAway |= botB.PreviousInput.Jump;
            retreated |= botB.X < Fixed.FromDecimal(-6m);
        }

        Check(botB.Alive, "VeryEasy bot died vs a charging foe on flat ground");
        Check(!jumpedAway, "VeryEasy jumped away from a charging foe (input read)");
        Check(!retreated, "VeryEasy retreated from a charging foe (input read)");

        // (c) Same setup against Medium: the reference bot DOES react, so the
        // contrast proves the gate is difficulty-driven, not map-driven.
        var (worldC, botC, _) = VeryEasyWorld(BotDifficulty.Medium, -4, 0);
        botC.Facing = 1;
        bool mediumJumped = false;
        for (int tick = 0; tick < 120; tick++)
        {
            AdvanceWith(worldC, new InputFrame(1, 0, InputButtons.Attack));
            mediumJumped |= botC.PreviousInput.Jump;
        }

        Check(mediumJumped, "Medium reference bot must react to a charging foe");
    }

    // Even the blind bot respects verified ground: it must not walk off an
    // impossible gap while chasing across it.
    private static void VeryEasySurvivesImpossibleGap()
    {
        var world = GapWorld(14, BotDifficulty.VeryEasy);
        for (int tick = 0; tick < 1800; tick++)
        {
            Advance(world);
            Check(world.Players[0].Alive, "VeryEasy bot died on an impossible gap");
            Check(world.Players[0].X < Fixed.FromDecimal(0m), "VeryEasy bot entered an impossible gap");
        }
    }
}
