using FrogSmashers.Client;
using FrogSmashers.Core;

internal static class RandomOptionsTests
{
    public static void Run(Action<bool, string> check)
    {
        var random = new Random(42);
        check(RandomOptions.ResolveRounds(RandomRoundsChoice.One, random) == 1, "one round choice resolves to one");
        check(RandomOptions.ResolveRounds(RandomRoundsChoice.Two, random) == 2, "two round choice resolves to two");
        check(
            RandomOptions.ResolveRounds(RandomRoundsChoice.Three, random) == 3,
            "three round choice resolves to three"
        );
        var seen = new HashSet<int>();
        for (int attempt = 0; attempt < 100; attempt++)
            seen.Add(RandomOptions.ResolveRounds(RandomRoundsChoice.Random, random));
        check(seen.SetEquals([1, 2, 3]), "random rounds choice draws every count from one to three");

        check(
            RandomOptions.ChangeRounds(RandomRoundsChoice.Random, 1) == RandomRoundsChoice.One,
            "rounds cycle right from random moves to one"
        );
        check(
            RandomOptions.ChangeRounds(RandomRoundsChoice.Three, 1) == RandomRoundsChoice.Random,
            "rounds cycle right from three wraps to random"
        );
        check(
            RandomOptions.ChangeRounds(RandomRoundsChoice.Random, -1) == RandomRoundsChoice.Three,
            "rounds cycle left from random wraps to three"
        );
        check(
            RandomOptions.ChangeRounds(RandomRoundsChoice.One, -1) == RandomRoundsChoice.Random,
            "rounds cycle left from one reaches random"
        );
        check(
            RandomOptions.RoundsLabel(RandomRoundsChoice.Random) == "RANDOM"
                && RandomOptions.RoundsLabel(RandomRoundsChoice.One) == "1"
                && RandomOptions.RoundsLabel(RandomRoundsChoice.Two) == "2"
                && RandomOptions.RoundsLabel(RandomRoundsChoice.Three) == "3",
            "random rounds labels match the menu cycle"
        );
        check(
            RandomOptions.ChangeSound(RandomSoundChoice.Default, 1) == RandomSoundChoice.Random
                && RandomOptions.ChangeSound(RandomSoundChoice.Random, 1) == RandomSoundChoice.Default
                && RandomOptions.ChangeSound(RandomSoundChoice.Default, -1) == RandomSoundChoice.Random,
            "sound choice toggles between default and random"
        );
        check(
            RandomOptions.SoundLabel(RandomSoundChoice.Default) == "DEFAULT"
                && RandomOptions.SoundLabel(RandomSoundChoice.Random) == "RANDOM",
            "random sound labels match the menu toggle"
        );
        check(
            RandomOptions.ResolveMusic(RandomSoundChoice.Default) == RandomMusicMode.Default
                && RandomOptions.ResolveMusic(RandomSoundChoice.Random) == RandomMusicMode.Random,
            "sound choices resolve to generator music modes"
        );
        check(
            RandomOptions.ChangeModifiers(RandomModifiersChoice.Default, 1) == RandomModifiersChoice.Random
                && RandomOptions.ChangeModifiers(RandomModifiersChoice.Random, 1) == RandomModifiersChoice.Default
                && RandomOptions.ChangeModifiers(RandomModifiersChoice.Default, -1) == RandomModifiersChoice.Random,
            "modifiers choice toggles between default and random"
        );
        check(
            RandomOptions.ModifiersLabel(RandomModifiersChoice.Default) == "DEFAULT"
                && RandomOptions.ModifiersLabel(RandomModifiersChoice.Random) == "RANDOM",
            "random modifiers labels match the menu toggle"
        );
        check(
            RandomOptions.ResolveModifiers(RandomModifiersChoice.Default) == RandomModifiersMode.Default
                && RandomOptions.ResolveModifiers(RandomModifiersChoice.Random) == RandomModifiersMode.Random,
            "modifiers choices resolve to generator modifiers modes"
        );

        Console.WriteLine("Random options passed");
    }
}
