using FrogSmashers.Core;
using FrogSmashers.Network;
using Microsoft.Xna.Framework;

namespace FrogSmashers.Client;

internal static class PlayerPalette
{
    public static readonly Color[] Colors =
    [
        new(170, 176, 88),
        new(133, 104, 132),
        new(242, 158, 158),
        new(206, 9, 19),
        new(89, 89, 89),
        new(183, 187, 177),
        new(255, 181, 77),
        new(64, 178, 216),       // 7: azul (mantida)
        new(153, 50, 150),      // 8: lilás (nova)
        new(128, 64, 128),      // 9: roxo (nova)
        new(42, 42, 165),        // 10: azul escuro (nova)
        new(255, 255, 255),      // 11: branco (nova)
        new(255, 215, 0),        // 12: amarelo (nova)
        new(165, 42, 42),        // 13: marrom (nova)
        new(210, 180, 140),      // 14: bege (nova)
        new(0, 255, 255),        // 15: ciano (nova)
    ];

    // Display labels matching Colors above (see PRD §5). The Your Color row in
    // Training shows these; the unseen slots still resolve to a random color.
    public static readonly string[] ColorNames =
    [
        "OLIVE",
        "GRAYISH PURPLE",
        "PINK",
        "RED",
        "GRAY",
        "LIGHT GRAY",
        "ORANGE",
        "BLUE",
        "LILAC",
        "PURPLE",
        "DARK BLUE",
        "WHITE",
        "YELLOW",
        "BROWN",
        "BEIGE",
        "CYAN",
    ];

    public static string Name(int colorIndex) =>
        colorIndex >= 0 && colorIndex < ColorNames.Length ? ColorNames[colorIndex] : "RANDOM";

    public static Color Team(int team) => Colors[team];

    public static Color For(World world, int slot)
    {
        var player = world.Players[slot];
        if (world.Rules.Format != MatchFormat.Teams)
            return Colors[player.ColorIndex];
        int shade = 0;
        foreach (var other in world.Players)
            if (other.Team == player.Team)
            {
                if (other.ColorIndex < player.ColorIndex)
                    shade++;
            }
        return TeamShade(player.Team, shade);
    }

    public static Color Lobby(IReadOnlyList<LobbyPlayer?> rooms, int room, bool teams)
    {
        if (rooms[room] is not { } player)
            return Colors[room];
        if (!teams)
            return Colors[player.Color];
        int shade = 0;
        foreach (var other in rooms)
            if (other?.Team == player.Team)
            {
                if (other.Color < player.Color)
                    shade++;
            }
        return TeamShade(player.Team, shade);
    }

    private static Color TeamShade(int team, int shade) =>
        shade switch
        {
            1 => Color.Lerp(Team(team), Color.Black, .28f),
            2 => Color.Lerp(Team(team), Color.White, .25f),
            3 => Color.Lerp(Team(team), Color.Black, .5f),
            4 => Color.Lerp(Team(team), Color.White, .45f),
            5 => Color.Lerp(Team(team), Color.Black, .65f),
            6 => Color.Lerp(Team(team), Color.White, .6f),
            7 => Color.Lerp(Team(team), Color.Black, .78f),
            _ => Team(team),
        };
}
