using static FrogSmashers.Core.Fixed;

namespace FrogSmashers.Core;

public sealed partial class World
{
    private void StartRound()
    {
        Match.StartRound(Rules);
        ResetArena();
    }

    private void ResetArena()
    {
        Fly = new FlyState { SpawnTicks = NextFlySpawnTicks() };
        ResetBeachBall();
        for (int i = 0; i < Players.Length; i++)
        {
            var prior = Players[i];
            Players[i] = new PlayerState
            {
                Slot = i,
                Team = Match.Team(Rules, i),
                ColorIndex = prior.ColorIndex,
                SpawnTicks = TicksFromSeconds(.5m + .2m * i),
            };
        }
    }

    private int ChooseMap(int round)
    {
        if (Match.IsShowdown)
        {
            for (int i = 0; i < maps.Count; i++)
            {
                if (maps[i].Role == MapRole.Showdown)
                {
                    return i;
                }
            }
        }

        if (Rules.MapOrder.Length > 0)
        {
            return Rules.MapOrder[round % Rules.MapOrder.Length];
        }

        var regular = ArenaRotation.Available(maps);
        return regular.Length == 0 ? 0 : regular[round % regular.Length];
    }

    private void Spawn(PlayerState player)
    {
        Fixed best = -1;
        PointData point = new();
        foreach (var candidate in Map.Spawns)
        {
            Fixed closest = 1_000_000;
            var position = new FixedVector(FromDecimal(candidate.X), FromDecimal(candidate.Y));
            foreach (var other in Players)
            {
                if (other.Alive)
                {
                    closest = Fixed.Min(closest, (other.Position - position).LengthSquared);
                }
            }

            if (closest > best || closest == best && RandomRange(0, 2) == 0)
            {
                best = closest;
                point = candidate;
            }
        }

        if (Rules.Lobby)
        {
            point = Map.Spawns[player.Slot];
        }

        // Arenas can define fewer spawn points than players (e.g. 4 points
        // for an 8-player match). Once every point is taken the "furthest
        // point" choice above degenerates, so extra frogs used to fall into
        // a column already occupied by a grounded frog and come to rest
        // exactly on top of it, invisible while idle. Checking only the
        // spawn point itself misses that frog because it has already fallen
        // to the ground below it, so reject any column whose footprint would
        // overlap a living frog at or below the spawn height and step
        // sideways by whole frog widths until the landing spot is free.
        var origin = new FixedVector(FromDecimal(point.X), FromDecimal(point.Y));
        const int maxNudgeSteps = 16;
        for (int steps = 0; steps <= maxNudgeSteps; steps++)
        {
            bool taken = false;
            foreach (var other in Players)
            {
                if (
                    other.Slot != player.Slot
                    && other.Alive
                    && Fixed.Abs(other.X - origin.X) < FromDecimal(2m)
                    && other.Y <= origin.Y
                )
                {
                    taken = true;
                    break;
                }
            }

            if (!taken)
                break;
            // Not a spacing loop: after maxNudgeSteps the shared point is
            // accepted (maps with barely enough room beside a pawn).
            origin += new FixedVector(FromDecimal(2m), default);
        }

        int slot = player.Slot;
        int team = player.Team;
        var fresh = new PlayerState
        {
            Slot = slot,
            Team = team,
            ColorIndex = player.ColorIndex,
            Alive = true,
            X = origin.X,
            Y = origin.Y,
            Facing = 1,
            SpawnTicks = TickRate,
            StateStartTick = TickNumber,
        };
        Players[slot] = fresh;
        Emit(SimulationEventKind.Spawn, fresh);
    }

    public void SetLobbySlot(int slot, bool active, int color)
    {
        if (!Rules.Lobby || slot < 0 || slot >= Players.Length || color is < 0 or >= GameRules.MaxColors)
        {
            throw new ArgumentException("Invalid lobby player");
        }

        var player = Players[slot];
        player.ColorIndex = color;
        if ((Match.Players[slot].Participation == Participation.Active) == active)
        {
            return;
        }

        Match.Players[slot] = new PlayerProgress
        {
            Stocks = Rules.StartingStocks,
            Participation = active ? Participation.Active : Participation.Inactive,
        };
        Players[slot] = new PlayerState
        {
            Slot = slot,
            Team = Rules.Teams[slot],
            ColorIndex = color,
            SpawnTicks = 0,
        };
    }

    private bool IsWinner(PlayerState player) => Match.IsWinner(Rules, player.Slot);

    private void Kill(PlayerState player)
    {
        player.Alive = false;
        player.SpawnTicks = player.Y > FromDecimal(Map.KillBounds.Top) ? 3 * TickRate : TickRate;
        if (Fly.Owner == player.Slot)
        {
            ReleaseFly();
        }

        if (Fly.IngestedBy == player.Slot)
        {
            Fly.IngestedBy = -1;
            Fly.Active = false;
            Fly.SpawnTicks = NextFlySpawnTicks();
        }

        player.HasFly = false;
        Emit(
            SimulationEventKind.Death,
            player,
            player.LastHitBy,
            player.HitsTaken,
            scoreDelta: Rules.Training ? 0
                : Rules.Scoring == ScoringMode.Stocks
                ? Math.Max(
                    -Match.Players[player.Slot].Stocks,
                    Match.DeathScore(Rules, player.LastHitBy, player.HitsTaken)
                )
                : Match.DeathScore(Rules, player.LastHitBy, player.HitsTaken)
        );
        int winner = Match.RecordDeath(Rules, player.Slot, player.LastHitBy, player.HitsTaken);
        if (winner >= 0)
        {
            Match.WinRound(Rules, winner);
            Emit(SimulationEventKind.RoundWin, Players[winner]);
        }
    }

    private void AdvanceRound()
    {
        if (!Match.AdvanceRound(Rules))
        {
            Emit(SimulationEventKind.MatchWin, Players[Match.Winner]);
            return;
        }
        Match.CurrentMapIndex = ChooseMap(Match.RoundNumber - 1);
        StartRound();
    }
}
