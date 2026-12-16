using FrogSmashers.Client;
using FrogSmashers.Core;

internal static class SettingsSaveTests
{
    public static void Run(Action<bool, string> check)
    {
        // VeryEasy is the default difficulty and the step cycle is clamped
        // at both ends: it never wraps from VeryEasy up to Insane (requested
        // change) nor from Insane down to VeryEasy. The value round-trips
        // through settings.
        var prefs = new MatchPreferences();
        check(prefs.BotDifficulty == BotDifficulty.VeryEasy, "new match preferences default to VeryEasy");
        prefs.ChangeBotDifficulty(-1);
        check(prefs.BotDifficulty == BotDifficulty.VeryEasy, "bot difficulty clamps below VeryEasy (no wrap to Insane)");
        prefs.ChangeBotDifficulty(1);
        check(prefs.BotDifficulty == BotDifficulty.Easy, "bot difficulty steps up to Easy");
        prefs.ChangeBotDifficulty(1);
        check(prefs.BotDifficulty == BotDifficulty.Medium, "bot difficulty steps up to Medium");
        prefs.ChangeBotDifficulty(1);
        check(prefs.BotDifficulty == BotDifficulty.Hard, "bot difficulty steps up to Hard");
        prefs.ChangeBotDifficulty(1);
        check(prefs.BotDifficulty == BotDifficulty.Insane, "bot difficulty steps up to Insane");
        prefs.ChangeBotDifficulty(1);
        check(prefs.BotDifficulty == BotDifficulty.Insane, "bot difficulty clamps above Insane (no wrap to VeryEasy)");

        var parsed = ClientSettings.Parse("{\"BotDifficulty\":0}");
        check(parsed.BotDifficulty == BotDifficulty.VeryEasy, "VeryEasy parses from settings json");
        var badParsed = ClientSettings.Parse("{\"BotDifficulty\":99}");
        check(badParsed.BotDifficulty == BotDifficulty.VeryEasy, "invalid bot difficulty falls back to VeryEasy");
        var missingParsed = ClientSettings.Parse("{}");
        check(missingParsed.BotDifficulty == BotDifficulty.VeryEasy, "missing bot difficulty defaults to VeryEasy");

        int value = 0;
        var saved = new List<int>();
        var queue = new SettingsSaveQueue(() => saved.Add(value));
        for (int press = 0; press < 40; press++)
        {
            value++;
            queue.Request();
            queue.Update(.075);
        }
        check(saved.Count == 0, "holding an adjustment key does not write intermediate settings");
        queue.Update(.5);
        check(saved.SequenceEqual([40]), "quiet period saves the latest settings once");
        queue.Update(5);
        check(saved.Count == 1, "idle updates do not rewrite settings");
        value = 41;
        queue.Request();
        queue.Flush();
        check(saved.SequenceEqual([40, 41]), "leaving settings flushes a pending adjustment immediately");
        queue.Update(1);
        check(saved.Count == 2, "flushing cancels the delayed write");

        string directory = Path.Combine(Path.GetTempPath(), "fsr-settings-" + Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, "settings.json");
        try
        {
            var settings = new ClientSettings { Volume = .25f };
            settings.Save(path);
            settings.Volume = .75f;
            settings.Save(path);
            check(ClientSettings.Parse(File.ReadAllText(path)).Volume == .75f, "settings replace an existing save");
            settings.Volume = float.NaN;
            try
            {
                settings.Save(path);
                throw new Exception("Invalid settings unexpectedly serialized");
            }
            catch (ArgumentException) { }
            check(
                ClientSettings.Parse(File.ReadAllText(path)).Volume == .75f,
                "failed serialization preserves the last save"
            );
            check(Directory.GetFiles(directory).Length == 1, "temporary settings files are cleaned up");
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
