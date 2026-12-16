using System.Reflection;
using System.Runtime.CompilerServices;
using FrogSmashers.Client;
using FrogSmashers.Core;

internal static class DifficultyConfirmTests
{
    public static void Run(Action<bool, string> check)
    {
        // MenuController only reads game.Options.Lan in its ctor, but a real
        // FrogGame ctor would open a window. Build an uninitialized instance
        // and seed just the two properties the modal path touches
        // (Options for the ctor, Settings for the settings-entry sync).
        var game = (FrogGame)RuntimeHelpers.GetUninitializedObject(typeof(FrogGame));
        typeof(FrogGame)
            .GetField("<Options>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(game, new LaunchOptions());
        var settings = new ClientSettings();
        typeof(FrogGame)
            .GetField("<Settings>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(game, settings);
        var menus = new MenuController(game);
        menus.Screen = GameScreen.Settings;

        // --- Settings entry wiring (mirrors MenuController.Settings.cs):
        // step the preferences, then sync the saved settings. ---
        var prefs = new MatchPreferences();
        bool TrySettingsStep(int amount)
        {
            void ApplyStep()
            {
                prefs.ChangeBotDifficulty(amount);
                settings.BotDifficulty = prefs.BotDifficulty;
            }

            return menus.TryConfirmDifficultyStep(prefs.BotDifficulty, amount, ApplyStep);
        }

        check(
            TrySettingsStep(1) && menus.DifficultyConfirmOpen,
            "RIGHT on VeryEasy opens the confirmation instead of stepping (Settings)"
        );
        check(
            !menus.DifficultyConfirmSelectsYes,
            "confirmation defaults to NO"
        );
        check(
            prefs.BotDifficulty == BotDifficulty.VeryEasy
                && settings.BotDifficulty == BotDifficulty.VeryEasy,
            "opening the confirmation does not change the difficulty"
        );
        menus.UpdateDifficultyConfirm(new MenuInput(true, false, 0, 0));
        check(
            !menus.DifficultyConfirmOpen
                && prefs.BotDifficulty == BotDifficulty.VeryEasy
                && settings.BotDifficulty == BotDifficulty.VeryEasy,
            "Accept on the default NO keeps VeryEasy"
        );
        check(
            TrySettingsStep(1) && menus.DifficultyConfirmOpen && !menus.DifficultyConfirmSelectsYes,
            "every VeryEasy to Easy attempt asks again, still defaulting to NO"
        );
        menus.UpdateDifficultyConfirm(new MenuInput(false, false, 0, 1));
        check(menus.DifficultyConfirmSelectsYes, "horizontal input toggles NO to YES");
        menus.UpdateDifficultyConfirm(new MenuInput(true, false, 0, 0));
        check(
            !menus.DifficultyConfirmOpen
                && prefs.BotDifficulty == BotDifficulty.Easy
                && settings.BotDifficulty == BotDifficulty.Easy,
            "toggling to YES and accepting steps to Easy and syncs saved settings"
        );
        check(
            !TrySettingsStep(1) && !menus.DifficultyConfirmOpen,
            "Easy to Medium steps without confirmation (Settings)"
        );

        // --- Match Settings entry wiring (mirrors MenuController.Match.cs):
        // step only the pending copy; saved settings stay untouched. ---
        var matchPrefs = new MatchPreferences();
        settings.BotDifficulty = BotDifficulty.VeryEasy;
        bool TryMatchStep(int amount)
        {
            void ApplyStep() => matchPrefs.ChangeBotDifficulty(amount);

            return menus.TryConfirmDifficultyStep(matchPrefs.BotDifficulty, amount, ApplyStep);
        }

        check(
            TryMatchStep(1) && menus.DifficultyConfirmOpen && !menus.DifficultyConfirmSelectsYes,
            "RIGHT on VeryEasy opens the confirmation defaulting to NO (Match Settings)"
        );
        menus.UpdateDifficultyConfirm(new MenuInput(false, true, 0, 0));
        check(
            !menus.DifficultyConfirmOpen && matchPrefs.BotDifficulty == BotDifficulty.VeryEasy,
            "Back cancels as NO and keeps VeryEasy (Match Settings)"
        );
        check(
            TryMatchStep(1) && menus.DifficultyConfirmOpen,
            "Match Settings re-asks on every VeryEasy to Easy attempt"
        );
        menus.UpdateDifficultyConfirm(new MenuInput(false, false, 1, 0));
        check(menus.DifficultyConfirmSelectsYes, "vertical input also toggles the selection");
        menus.UpdateDifficultyConfirm(new MenuInput(true, false, 0, 0));
        check(
            !menus.DifficultyConfirmOpen
                && matchPrefs.BotDifficulty == BotDifficulty.Easy
                && settings.BotDifficulty == BotDifficulty.VeryEasy,
            "confirming in Match Settings edits only the pending copy"
        );

        // --- LEFT at VeryEasy: clamped, no modal, no wrap to Insane. ---
        matchPrefs.BotDifficulty = BotDifficulty.VeryEasy;
        bool leftIntercepted = TryMatchStep(-1);
        matchPrefs.ChangeBotDifficulty(-1);
        check(
            !leftIntercepted
                && !menus.DifficultyConfirmOpen
                && matchPrefs.BotDifficulty == BotDifficulty.VeryEasy,
            "LEFT at VeryEasy stays clamped with no modal and no wrap"
        );
        check(
            !menus.TryConfirmDifficultyStep(BotDifficulty.Insane, 1, () => { }),
            "RIGHT at Insane is not intercepted (clamped in MatchPreferences)"
        );

        // --- Training bypass: its own difficulty entry never opens it. ---
        menus.Screen = GameScreen.Training;
        bool applied = false;
        check(
            !menus.TryConfirmDifficultyStep(BotDifficulty.VeryEasy, 1, () => applied = true)
                && !applied
                && !menus.DifficultyConfirmOpen,
            "Training never opens the VeryEasy confirmation"
        );
        Console.WriteLine("VeryEasy difficulty confirmation passed");
    }
}
