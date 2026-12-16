using FrogSmashers.Core;

namespace FrogSmashers.Tests;

// Telemetry harness (not part of the gating suite): drives bots of each
// difficulty against a scripted opponent on varied layouts and reports
// deaths by cause, swing hit-rate, time to first contact and platform
// occupancy. Run with --bot-telemetry before/after AI changes.
internal static class BotTelemetryTests
{
    private static readonly List<string> fallLog = [];

    public static void Run(bool verbose)
    {
        var layouts = new (string Name, MapData Map)[]
        {
            ("flat", FlatMap()),
            ("gap5", GapMap(5)),
            ("gap8", GapMap(8)),
            ("gap14", GapMap(14)),
            ("multi", MultiMap()),
            ("oneway", OneWayMap()),
            ("walls", WallsMap()),
            ("stairs", StairsMap()),
        };

        foreach (var difficulty in new[] { BotDifficulty.Easy, BotDifficulty.Medium, BotDifficulty.Hard })
        {
            var falling = 0;
            var damaged = 0;
            var swings = 0;
            var hits = 0;
            var firstContactTotal = 0;
            var contactRuns = 0;
            var runs = 0;
            var ticksOffstage = 0;
            var ticksTotal = 0;
            var layoutFalling = new Dictionary<string, int>();
            var layoutDamaged = new Dictionary<string, int>();
            var layoutSwings = new Dictionary<string, int>();
            var layoutHits = new Dictionary<string, int>();

            foreach (var (name, map) in layouts)
            {
                for (int seed = 0; seed < 3; seed++)
                {
                    runs++;
                    var world = MakeWorld(map, difficulty, (uint)(1000 + seed * 77));
                    var bot = world.Players[0];
                    var foe = world.Players[1];
                    int firstContact = -1;
                    int runSwings = 0;
                    int runHits = 0;
                    int runFalling = 0;
                    int runDamaged = 0;
                    var history = new List<string>();

                    for (int tick = 0; tick < 3600; tick++)
                    {
                        var foeInput = ScriptedOpponent(world, foe, bot, tick);
                        AdvancePair(world, foeInput);
                        ticksTotal++;
                        if (!OnAnyPlatform(map, bot.X, bot.Y))
                            ticksOffstage++;

                        foreach (var e in world.Events)
                        {
                            if (e.Kind == SimulationEventKind.Swing && e.Player == 0)
                                runSwings++;
                            if (e.Kind == SimulationEventKind.Hit && e.Player == 0 && e.Other == 1)
                                runHits++;
                            if (e.Kind == SimulationEventKind.Death && e.Player == 0)
                            {
                                if (IsFallDeath(world, e))
                                {
                                    runFalling++;
                                    fallLog.Add(
                                        $"{difficulty} {name} seed={seed} tick={tick} death=({e.X},{e.Y}) hist={string.Join(" ", history.Skip(Math.Max(0, history.Count - 40)))}"
                                    );
                                }
                                else
                                    runDamaged++;
                            }
                        }

                        history.Add(
                            $"[t{tick} x={bot.X} y={bot.Y} vx={bot.VX} vy={bot.VY} gnd={(bot.OnGround ? 1 : 0)} mode={bot.Mode} ph={bot.AttackPhase} jg={bot.JumpGraceLeft} alive={(bot.Alive ? 1 : 0)} hitBy={bot.LastHitBy} foe=({foe.X},{foe.Y},{foe.Mode},{foe.AttackPhase}) inp=({bot.PreviousInput.X},{bot.PreviousInput.Y},{bot.PreviousInput.Buttons})]"
                        );
                        if (history.Count > 40)
                            history.RemoveAt(0);

                        if (firstContact < 0
                            && (bot.Center - foe.Center).LengthSquared < 36)
                        {
                            firstContact = tick;
                        }
                    }

                    swings += runSwings;
                    hits += runHits;
                    falling += runFalling;
                    damaged += runDamaged;
                    layoutFalling[name] = layoutFalling.GetValueOrDefault(name) + runFalling;
                    layoutDamaged[name] = layoutDamaged.GetValueOrDefault(name) + runDamaged;
                    layoutSwings[name] = layoutSwings.GetValueOrDefault(name) + runSwings;
                    layoutHits[name] = layoutHits.GetValueOrDefault(name) + runHits;
                    if (firstContact >= 0)
                    {
                        firstContactTotal += firstContact;
                        contactRuns++;
                    }

                    if (verbose)
                    {
                        Console.WriteLine(
                            $"  {difficulty,-6} {name,-8} seed={seed} swings={runSwings,3} hits={runHits,3} falling={runFalling} damaged={runDamaged} firstContact={(firstContact < 0 ? "-" : firstContact.ToString())}"
                        );
                    }
                }
            }

            double hitRate = swings == 0 ? 0 : (double)hits / swings;
            double avgFirst = contactRuns == 0 ? -1 : (double)firstContactTotal / contactRuns;
            Console.WriteLine(
                $"TELEMETRY {difficulty,-6} runs={runs} ticks={ticksTotal} offstagePct={(double)ticksOffstage / Math.Max(1, ticksTotal) * 100:F1}% "
                + $"swings={swings} hits={hits} hitRate={hitRate * 100:F1}% fallingDeaths={falling} damagedDeaths={damaged} "
                + $"avgFirstContactTicks={(avgFirst < 0 ? "-" : avgFirst.ToString("F0"))}"
            );
            foreach (var (layoutName, _) in layouts)
            {
                Console.WriteLine(
                    $"  BYLAYOUT {difficulty,-6} {layoutName,-8} falling={layoutFalling.GetValueOrDefault(layoutName)} damaged={layoutDamaged.GetValueOrDefault(layoutName)} swings={layoutSwings.GetValueOrDefault(layoutName)} hits={layoutHits.GetValueOrDefault(layoutName)}"
                );
            }
            if (verbose)
            {
                foreach (var line in fallLog)
                    Console.WriteLine("  FALL " + line);
                fallLog.Clear();
            }
        }
    }

    private static World MakeWorld(MapData map, BotDifficulty difficulty, uint seed)
    {
        var rules = new GameRules(
            playerCount: 2,
            cpuPlayers: [true, false, false, false, false, false, false, false],
            botDifficulty: difficulty,
            winScore: 99,
            matchRounds: 99,
            startingStocks: 99
        );
        var world = new World(map, rules, seed);
        var bot = world.Players[0];
        var foe = world.Players[1];
        Place(world, bot, map.Spawns[0]);
        Place(world, foe, map.Spawns[1]);
        return world;
    }

    private static void Place(World world, PlayerState player, PointData spawn)
    {
        player.Alive = true;
        player.OnGround = true;
        player.X = Fixed.FromDecimal(spawn.X);
        player.Y = Fixed.FromDecimal(spawn.Y);
        player.VX = default;
        player.VY = default;
        player.SpawnTicks = 9999;
        player.Mode = CharacterMode.Normal;
        player.AttackPhase = AttackPhase.Idle;
        player.TonguePhase = TonguePhase.Extending;
    }

    private static void AdvancePair(World world, InputFrame foeInput)
    {
        world.Advance([new MatchInput(default), new MatchInput(foeInput)]);
    }

    // Deterministic pseudo-human opponent: closes in, retreats when the bot
    // charges, swings in range, jumps randomly, recovers toward stage.
    private static InputFrame ScriptedOpponent(World world, PlayerState foe, PlayerState bot, int tick)
    {
        if (!foe.Alive || foe.Mode == CharacterMode.Bouncing)
            return default;

        var map = world.Map;
        sbyte x = 0;
        sbyte y = 0;
        var buttons = InputButtons.None;

        var dx = bot.X - foe.X;
        var dy = bot.Y - foe.Y;
        var distSq = (bot.Center - foe.Center).LengthSquared;

        bool botCharging =
            bot.Mode == CharacterMode.Attacking && bot.AttackPhase == AttackPhase.Charging;

        if (foe.Mode == CharacterMode.Attacking && foe.AttackPhase == AttackPhase.Charging)
        {
            if (distSq < 16)
                buttons &= ~InputButtons.Attack;
            return new(x, y, buttons);
        }

        if (botCharging && distSq < 49)
        {
            x = dx > default(Fixed) ? (sbyte)-1 : (sbyte)1;
        }
        else if (distSq > 9)
        {
            x = dx > default(Fixed) ? (sbyte)1 : dx < default(Fixed) ? (sbyte)-1 : (sbyte)0;
        }

        if (dy > Fixed.FromDecimal(2m) && foe.OnGround)
            y = 1;
        else if (dy < Fixed.FromDecimal(-2m) && !foe.OnGround)
            y = -1;

        if (tick % 83 == 0 && foe.OnGround)
            buttons |= InputButtons.Jump;
        if (dy > Fixed.FromDecimal(2m) && foe.OnGround && tick % 31 == 0)
            buttons |= InputButtons.Jump;

        if (distSq < 12 && tick % 47 < 12 && foe.Mode == CharacterMode.Normal)
            buttons |= InputButtons.Attack;

        if (!foe.OnGround && !IsOverPoint(map, foe.X, foe.Y))
        {
            x = foe.X < 0 ? (sbyte)1 : (sbyte)-1;
            if (foe.VY < Fixed.Zero && foe.JumpGraceLeft > default(Fixed) && tick % 7 == 0)
                buttons |= InputButtons.Jump;
        }

        if (foe.VY < Fixed.FromDecimal(-8m) && !foe.OnGround && tick % 53 == 0 && !foe.PreviousInput.Tongue)
            buttons |= InputButtons.Tongue;

        return new(x, y, buttons);
    }

    private static bool IsFallDeath(World world, SimulationEvent death)
    {
        var bot = world.Players[death.Player];
        // Death event carries position at kill; falling = died far from any
        // platform and not recently hit by the opponent.
        bool lastHitByFoe = bot.LastHitBy == 1;
        return !OnAnyPlatform(world.Map, death.X, death.Y) && !lastHitByFoe;
    }

    private static bool OnAnyPlatform(MapData map, Fixed x, Fixed y)
    {
        foreach (var box in map.Collision)
        {
            decimal left = box.X - box.Width / 2;
            decimal right = box.X + box.Width / 2;
            decimal top = box.Y + box.Height / 2;
            if (x >= Fixed.FromDecimal(left) && x <= Fixed.FromDecimal(right)
                && Fixed.Abs(y - Fixed.FromDecimal(top)) <= Fixed.FromDecimal(2m))
                return true;
        }

        return false;
    }

    private static bool IsOverPoint(MapData map, Fixed x, Fixed y)
    {
        foreach (var box in map.Collision)
        {
            decimal left = box.X - box.Width / 2;
            decimal right = box.X + box.Width / 2;
            decimal top = box.Y + box.Height / 2;
            if (x >= Fixed.FromDecimal(left) && x <= Fixed.FromDecimal(right)
                && y >= Fixed.FromDecimal(top) - 1 && y <= Fixed.FromDecimal(top) + 6)
                return true;
        }

        return false;
    }

    // ---- Layouts ----

    private static MapData Base(string id, decimal left, decimal right, decimal bottom, decimal top) =>
        new()
        {
            Id = id,
            Name = id,
            KillBounds = new BoundsData { Left = left, Right = right, Bottom = bottom, Top = top },
            Collision = [],
            Spawns = [new() { X = -6, Y = 2 }, new() { X = 6, Y = 2 }],
            FlySpawn = new() { X = 0, Y = 8 },
        };

    private static MapData FlatMap()
    {
        var m = Base("flat", -40, 40, -16, 32);
        m.Collision.Add(new BoxData { X = 0, Y = -1, Width = 48, Height = 2 });
        m.Spawns = [new() { X = -14, Y = 2 }, new() { X = 14, Y = 2 }];
        return m;
    }

    private static MapData GapMap(decimal gapWidth)
    {
        const decimal platformWidth = 16;
        var leftCenter = -gapWidth / 2 - platformWidth / 2;
        var rightCenter = gapWidth / 2 + platformWidth / 2;
        var m = Base("gap", -50, 50, -18, 36);
        m.Collision.Add(new BoxData { X = leftCenter, Y = -1, Width = platformWidth, Height = 2 });
        m.Collision.Add(new BoxData { X = rightCenter, Y = -1, Width = platformWidth, Height = 2 });
        m.Spawns = [new() { X = leftCenter, Y = 2 }, new() { X = rightCenter, Y = 2 }];
        return m;
    }

    private static MapData MultiMap()
    {
        var m = Base("multi", -45, 45, -16, 36);
        m.Collision.Add(new BoxData { X = 0, Y = -1, Width = 52, Height = 2 });          // ground y=0
        m.Collision.Add(new BoxData { X = -14, Y = 4, Width = 10, Height = 1 });          // top y=4.5
        m.Collision.Add(new BoxData { X = 10, Y = 7, Width = 10, Height = 1 });           // top y=7.5
        m.Collision.Add(new BoxData { X = 0, Y = 10, Width = 8, Height = 1 });            // top y=10.5
        m.Collision.Add(new BoxData { X = -22, Y = 2, Width = 6, Height = 1, OneWay = true }); // one-way
        m.Collision.Add(new BoxData { X = 22, Y = 13, Width = 6, Height = 1, OneWay = true });
        m.Spawns = [new() { X = -18, Y = 2 }, new() { X = 18, Y = 2 }];
        return m;
    }

    private static MapData OneWayMap()
    {
        var m = Base("oneway", -45, 45, -16, 36);
        m.Collision.Add(new BoxData { X = 0, Y = -1, Width = 52, Height = 2 });
        m.Collision.Add(new BoxData { X = -10, Y = 5, Width = 12, Height = 1, OneWay = true });
        m.Collision.Add(new BoxData { X = 8, Y = 9, Width = 12, Height = 1, OneWay = true });
        m.Collision.Add(new BoxData { X = -2, Y = 13, Width = 10, Height = 1, OneWay = true });
        m.Spawns = [new() { X = -16, Y = 2 }, new() { X = 16, Y = 2 }];
        return m;
    }

    private static MapData WallsMap()
    {
        // Scalable walls only (tops within jump+tongue reach from the floor):
        // the point is to exercise ascent routing, not impossible geometry.
        var m = Base("walls", -45, 45, -16, 36);
        m.Collision.Add(new BoxData { X = 0, Y = -1, Width = 60, Height = 2 });
        m.Collision.Add(new BoxData { X = -18, Y = 3, Width = 2, Height = 8 });  // wall left, top y=7
        m.Collision.Add(new BoxData { X = 14, Y = 2.5m, Width = 2, Height = 7 }); // wall right, top y=6
        m.Collision.Add(new BoxData { X = -6, Y = 6, Width = 8, Height = 1, OneWay = true });
        m.Collision.Add(new BoxData { X = 0, Y = 9, Width = 8, Height = 1 });
        m.Spawns = [new() { X = -24, Y = 2 }, new() { X = 22, Y = 2 }];
        return m;
    }

    private static MapData StairsMap()
    {
        var m = Base("stairs", -50, 50, -18, 40);
        m.Collision.Add(new BoxData { X = -20, Y = -1, Width = 16, Height = 2 });           // y=0
        m.Collision.Add(new BoxData { X = -8, Y = 2, Width = 10, Height = 2 });               // y=3
        m.Collision.Add(new BoxData { X = 4, Y = 5, Width = 10, Height = 2 });                // y=6
        m.Collision.Add(new BoxData { X = 16, Y = 2, Width = 10, Height = 2 });               // y=3
        m.Collision.Add(new BoxData { X = 28, Y = -1, Width = 16, Height = 2 });              // y=0
        m.Collision.Add(new BoxData { X = 0, Y = 10, Width = 10, Height = 1 });               // top y=10.5
        m.Collision.Add(new BoxData { X = -14, Y = -4, Width = 10, Height = 2 });             // below, y=-3
        m.Spawns = [new() { X = -24, Y = 2 }, new() { X = 24, Y = 2 }];
        return m;
    }
}
