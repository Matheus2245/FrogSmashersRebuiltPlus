using FrogSmashers.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FrogSmashers.Client.GraphicsTests;

// Manual probe for the reported Training bug: one frog dies, all frogs
// supposedly respawn/change color. Drives a real headless match, kills slot 1
// through the kill plane, and prints every player's state + the rendered
// frame before/after so the symptom can be seen, not guessed.
internal sealed class TrainingProbeGame : FrogGame
{
    private bool complete;
    public Exception? Failure { get; private set; }
    protected override bool LimitFrameRate => false;
    protected override bool SaveSettingsOnExit => false;

    public TrainingProbeGame(string contentDirectory)
        : base(OptionsForTest())
    {
        Content.RootDirectory = contentDirectory;
        FirewallCheck = Task.FromResult<bool?>(null);
        Controls.KeyboardSource = () => default;
        Controls.GamePadSource = _ => default;
        Controls.MouseSource = () => default;
    }

    private static LaunchOptions OptionsForTest()
    {
        var options = LaunchOptions.Parse(["--no-intro", "--no-audio"]);
        options.Offscreen = true;
        return options;
    }

    protected override void Update(GameTime gameTime) { }

    protected override void Draw(GameTime gameTime)
    {
        if (complete)
            return;
        complete = true;
        try
        {
            Probe(gameTime);
        }
        catch (Exception error)
        {
            Failure = error;
            Console.Error.WriteLine(error);
        }
        Exit();
    }

    private void Probe(GameTime gameTime)
    {
        var step = new GameTime(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(.02));
        Match.StartLocal(new(new GameRules(playerCount: 4, training: true), 1), [new(0, 0), new(-1, 1), new(-1, 2), new(-1, 3)]);
        Menus.ShowPlaying();
        var world = Match.World!;
        Console.WriteLine("map=" + world.Map.Id + " players=" + world.Players.Length);
        for (int i = 0; i < 120; i++)
            base.Update(step);
        base.Draw(gameTime);
        Describe("settled", world);
        SaveFrame("training-before.png");
        var before = Pixels();
        var beforeState = world.Players.Select(Snapshot).ToArray();
        int roundBefore = world.Match.RoundNumber;
        var positionsField = typeof(ScoreDisplay).GetField(
            "scorePositions",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
        )!;
        var positionsBefore = ((Vector2[])positionsField.GetValue(Renderer.Scores)!).ToArray();

        bool died = false;
        for (int i = 0; i < 240 && !died; i++)
        {
            var victim = world.Players[1];
            victim.Y = Fixed.FromDecimal(world.Map.KillBounds.Bottom - 5m);
            victim.X = default;
            victim.VX = default;
            victim.VY = default;
            base.Update(step);
            died = !world.Players[1].Alive
                || world.Events.Any(e => e.Kind == SimulationEventKind.Death && e.Player == 1);
        }
        Check(died, "probe victim died");
        base.Draw(gameTime);
        Describe("after-death", world);
        SaveFrame("training-after-death.png");
        Console.WriteLine("round before=" + roundBefore + " after=" + world.Match.RoundNumber);
        for (int slot = 0; slot < world.Players.Length; slot++)
        {
            var b = beforeState[slot];
            var a = Snapshot(world.Players[slot]);
            Console.WriteLine(
                $"slot {slot}: alive {b.Alive}->{a.Alive} color {b.Color}->{a.Color} " +
                $"pos ({b.X},{b.Y})->({a.X},{a.Y}) spawnTicks {b.SpawnTicks}->{a.SpawnTicks}"
            );
        }
        var after = Pixels();
        Console.WriteLine("pixels changed: " + before.Where((p, i) => p != after[i]).Count());
        for (int i = 0; i < 120; i++)
            base.Update(step);
        base.Draw(gameTime);
        Describe("settled-after", world);
        SaveFrame("training-settled.png");
        // Deterministic check of the reported symptom: a scoreless death must
        // not trigger a HUD re-sort (which slides every icon to a new color
        // slot) nor move any icon.
        var sortedField = typeof(ScoreDisplay).GetField(
            "hudSorted",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
        )!;
        Check(
            (bool)sortedField.GetValue(Renderer.Scores)! == false,
            "a scoreless training death must not trigger a HUD re-sort"
        );
        var positionsAfter = ((Vector2[])positionsField.GetValue(Renderer.Scores)!).ToArray();
        Check(
            positionsBefore.SequenceEqual(positionsAfter),
            "a scoreless training death must not move HUD icons"
        );
        Console.WriteLine("training probe passed: death respawns only the dead frog, HUD stays put");
        BotCountProbe();
    }

    // Reported symptom: with more than 4 bots in Training only 3 bots appear
    // until a difficulty is picked. Start a 5+-bot training match, let every
    // frog spawn, and print each alive frog's position next to its nearest
    // neighbour so spawn stacking (bots born exactly on top of each other,
    // hidden until they finally move) is visible.
    private void BotCountProbe()
    {
        var step = new GameTime(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(.02));
        Match.StartLocal(
            new(new GameRules(playerCount: 7, training: true), 1),
            [
                new(0, 0),
                new(-1, 1),
                new(-1, 2),
                new(-1, 3),
                new(-1, 4),
                new(-1, 5),
                new(-1, 6),
            ]
        );
        Menus.ShowPlaying();
        var world = Match.World!;
        Console.WriteLine(
            "BOTCOUNT map=" + world.Map.Id + " spawns=" + world.Map.Spawns.Count + " players=" + world.Players.Length
        );
        for (int i = 0; i < 240; i++)
            base.Update(step);
        base.Draw(new GameTime(TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(.02)));
        int stacked = 0;
        for (int slot = 0; slot < world.Players.Length; slot++)
        {
            var p = world.Players[slot];
            float px = p.X.ToFloat();
            float py = p.Y.ToFloat();
            float nearest = float.MaxValue;
            for (int other = 0; other < world.Players.Length; other++)
            {
                if (other == slot || !world.Players[other].Alive)
                    continue;
                float dx = world.Players[other].X.ToFloat() - px;
                float dy = world.Players[other].Y.ToFloat() - py;
                nearest = Math.Min(nearest, MathF.Sqrt(dx * dx + dy * dy));
            }
            if (nearest < 1f)
                stacked++;
            Console.WriteLine(
                $"BOTCOUNT slot {slot}: alive={p.Alive} color={p.ColorIndex} pos=({px:F1},{py:F1}) nearest={nearest:F2}"
            );
        }
        Console.WriteLine("BOTCOUNT alive frogs stacked on a neighbour: " + stacked);
        Check(world.Players.All(p => p.Alive), "every bot must spawn alive");
        Check(stacked == 0, "no two frogs may spawn on the exact same spot");
        Console.WriteLine("BOTCOUNT probe passed: every bot spawns at its own visible spot");
        SaveFrame("training-botcount.png");
    }

    private readonly record struct SlotState(bool Alive, int Color, float X, float Y, int SpawnTicks);

    private static SlotState Snapshot(PlayerState p) =>
        new(p.Alive, p.ColorIndex, p.X.ToFloat(), p.Y.ToFloat(), p.SpawnTicks);

    private static void Describe(string label, World world)
    {
        Console.WriteLine(
            $"[{label}] phase={world.Match.Phase} round={world.Match.RoundNumber} winner={world.Match.Winner}"
        );
        for (int slot = 0; slot < world.Players.Length; slot++)
        {
            var p = world.Players[slot];
            Console.WriteLine(
                $"  slot {slot}: alive={p.Alive} color={p.ColorIndex} pos=({p.X.ToFloat():F1},{p.Y.ToFloat():F1})"
            );
        }
    }

    private Color[] Pixels()
    {
        GraphicsDevice.SetRenderTarget(null);
        var pixels = new Color[Renderer.Frame.Width * Renderer.Frame.Height];
        Renderer.Frame.GetData(pixels);
        return pixels;
    }

    private void SaveFrame(string name)
    {
        GraphicsDevice.SetRenderTarget(null);
        using var stream = File.Create(Path.Combine(AppContext.BaseDirectory, name));
        Renderer.Frame.SaveAsPng(stream, Renderer.Frame.Width, Renderer.Frame.Height);
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
