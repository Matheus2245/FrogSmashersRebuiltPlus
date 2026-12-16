using FrogSmashers.Core;

namespace FrogSmashers.Client;

// Main-menu Random setup, edited from the RANDOM page: ROUNDS cycles
// RANDOM (the default) -> 1 -> 2 -> 3; SOUND cycles DEFAULT (the picked
// arena's own music) -> RANDOM (any arena's music); MODIFIERS cycles
// DEFAULT (the standard modifier set) -> RANDOM (drawn modifiers).
internal enum RandomRoundsChoice
{
    Random,
    One,
    Two,
    Three,
}

internal enum RandomSoundChoice
{
    Default,
    Random,
}

internal enum RandomModifiersChoice
{
    Default,
    Random,
}

internal static class RandomOptions
{
    public static readonly RandomRoundsChoice[] RoundsCycle =
    [
        RandomRoundsChoice.Random,
        RandomRoundsChoice.One,
        RandomRoundsChoice.Two,
        RandomRoundsChoice.Three,
    ];

    public const string RandomRoundsSample = "RANDOM";
    public const string DefaultSoundSample = "DEFAULT";
    public const string DefaultModifiersSample = "DEFAULT";

    public static string RoundsLabel(RandomRoundsChoice choice) =>
        choice switch
        {
            RandomRoundsChoice.Random => "RANDOM",
            RandomRoundsChoice.One => "1",
            RandomRoundsChoice.Two => "2",
            RandomRoundsChoice.Three => "3",
            _ => throw new ArgumentOutOfRangeException(nameof(choice), choice, "Unknown random rounds choice"),
        };

    public static string SoundLabel(RandomSoundChoice choice) =>
        choice switch
        {
            RandomSoundChoice.Default => "DEFAULT",
            RandomSoundChoice.Random => "RANDOM",
            _ => throw new ArgumentOutOfRangeException(nameof(choice), choice, "Unknown random sound choice"),
        };

    public static string ModifiersLabel(RandomModifiersChoice choice) =>
        choice switch
        {
            RandomModifiersChoice.Default => "DEFAULT",
            RandomModifiersChoice.Random => "RANDOM",
            _ => throw new ArgumentOutOfRangeException(nameof(choice), choice, "Unknown random modifiers choice"),
        };

    public static RandomRoundsChoice ChangeRounds(RandomRoundsChoice choice, int amount)
    {
        int position = Array.IndexOf(RoundsCycle, choice);
        if (position < 0)
            position = 0;
        int count = RoundsCycle.Length;
        int wrapped = ((position + amount) % count + count) % count;
        return RoundsCycle[wrapped];
    }

    public static RandomSoundChoice ChangeSound(RandomSoundChoice choice, int amount) =>
        amount % 2 == 0 ? choice : choice == RandomSoundChoice.Default ? RandomSoundChoice.Random : RandomSoundChoice.Default;

    public static RandomModifiersChoice ChangeModifiers(RandomModifiersChoice choice, int amount) =>
        amount % 2 == 0
            ? choice
            : choice == RandomModifiersChoice.Default
                ? RandomModifiersChoice.Random
                : RandomModifiersChoice.Default;

    public static int ResolveRounds(RandomRoundsChoice choice, Random random) =>
        choice switch
        {
            RandomRoundsChoice.Random => random.Next(1, 4),
            RandomRoundsChoice.One => 1,
            RandomRoundsChoice.Two => 2,
            RandomRoundsChoice.Three => 3,
            _ => throw new ArgumentOutOfRangeException(nameof(choice), choice, "Unknown random rounds choice"),
        };

    public static RandomMusicMode ResolveMusic(RandomSoundChoice choice) =>
        choice switch
        {
            RandomSoundChoice.Default => RandomMusicMode.Default,
            RandomSoundChoice.Random => RandomMusicMode.Random,
            _ => throw new ArgumentOutOfRangeException(nameof(choice), choice, "Unknown random sound choice"),
        };

    public static RandomModifiersMode ResolveModifiers(RandomModifiersChoice choice) =>
        choice switch
        {
            RandomModifiersChoice.Default => RandomModifiersMode.Default,
            RandomModifiersChoice.Random => RandomModifiersMode.Random,
            _ => throw new ArgumentOutOfRangeException(nameof(choice), choice, "Unknown random modifiers choice"),
        };
}
