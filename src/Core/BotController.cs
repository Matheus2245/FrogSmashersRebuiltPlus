using static FrogSmashers.Core.CollisionQueries;
using static FrogSmashers.Core.Fixed;

namespace FrogSmashers.Core;

public static class BotController
{
    private const int MaxGraphBoxes = 32;

    private static readonly Fixed ZeroPointZeroFive = FromDecimal(.05m);
    private static readonly Fixed ZeroPointOne = FromDecimal(.1m);
    private static readonly Fixed ZeroPointOneFive = FromDecimal(.15m);
    private static readonly Fixed ZeroPointTwo = FromDecimal(.2m);
    private static readonly Fixed ZeroPointTwoFive = FromDecimal(.25m);
    private static readonly Fixed ZeroPointThreeFive = FromDecimal(.35m);
    private static readonly Fixed ZeroPointFour = FromDecimal(.4m);
    private static readonly Fixed ZeroPointFive = FromDecimal(.5m);
    private static readonly Fixed ZeroPointEight = FromDecimal(.8m);
    private static readonly Fixed ZeroPointNine = FromDecimal(.9m);
    private static readonly Fixed OnePointTwoFive = FromDecimal(1.25m);
    private static readonly Fixed OnePointFive = FromDecimal(1.5m);
    private static readonly Fixed OnePointSevenFive = FromDecimal(1.75m);
    private static readonly Fixed One = FromDecimal(1m);
    private static readonly Fixed Two = FromDecimal(2m);
    private static readonly Fixed Three = FromDecimal(3m);
    private static readonly Fixed Four = FromDecimal(4m);
    private static readonly Fixed Five = FromDecimal(5m);
    private static readonly Fixed Six = FromDecimal(6m);
    private static readonly Fixed TwoPointFive = FromDecimal(2.5m);
    private static readonly Fixed TongueRadius = FromDecimal(.5m);
    private static readonly Fixed FlyHitboxHalf = FromDecimal(.75m);

    private static readonly (sbyte X, sbyte Y)[] GroundDirections =
    [
        (1, 0),
        (-1, 0),
        (0, 1),
        (1, 1),
        (-1, 1),
    ];

    private static readonly (sbyte X, sbyte Y)[] AirDirections =
    [
        (1, 0),
        (-1, 0),
        (0, 1),
        (1, 1),
        (-1, 1),
        (0, -1),
        (1, -1),
        (-1, -1),
    ];

    private static readonly (sbyte X, sbyte Y)[] RecoveryTongueDirections =
    [
        (0, 1),
        (1, 1),
        (-1, 1),
        (1, 0),
        (-1, 0),
    ];

    private static readonly (sbyte X, sbyte Y)[] AscentTongueDirections =
    [
        (0, 1),
        (1, 1),
        (-1, 1),
        (1, 0),
        (-1, 0),
        (1, -1),
        (-1, -1),
        (0, -1),
    ];

    // Easy profile: Easy DOES forecast, but badly — every lead is clearly
    // shorter than Medium's (pursuit 6 vs 10, aim 4 vs 8, instant 1 vs 2,
    // air 4 vs 8, bat release 1 vs 3, and its tongue leads only ~60% of
    // the travel time capped at 8 ticks with a tighter 1.2u hitbox), it
    // reacts to tongues/bounces only at point-blank range, and it still
    // joins the anti-air trap, whiff punish, moving-charge approach and
    // offstage edge-guard with tighter windows than Medium+. It skips the
    // Hard-only rush punish and Hard spacing, and releases its bat at 0.75
    // charge (still a touch earlier than Medium's 0.8).
    //
    // VeryEasy profile: identical base behavior to Easy — same chases,
    // swings, tongue snipes, recovery and gap safety — but it NEVER
    // forecasts anything about the opponent (no pursuit, aim, instant,
    // air, bat, tongue or fly leads, no anti-air trap forecast, no
    // offstage edge-guard) and never panics (no tongue/bounce dodges, no
    // counter-spacing jump, no panic jump vs a charging foe). It also
    // never projects its own falls, drifts late (VY < -18) and stops
    // chasing sooner (2.5u tolerance). Same profile in every mode: FFA,
    // Teams, Crews, lobby/online and Training all flow through
    // World.EffectiveBotDifficulty.
    private static bool IsVeryEasy(World world) =>
        world.EffectiveBotDifficulty == BotDifficulty.VeryEasy;

    private static bool IsEasyOrBelow(World world) =>
        world.EffectiveBotDifficulty is BotDifficulty.VeryEasy or BotDifficulty.Easy;

    // Graduation gates: IsEasyOrBelow covers the Easy-base profile shared
    // by Easy and VeryEasy; Medium+ blocks are expressed as
    // !IsEasyOrBelow(world) (or the strict IsAtLeastEasy below for the few
    // Easy-only panic reactions). VeryEasy keeps the Easy base but with
    // every opponent forecast zeroed and panic reactions disabled, so its
    // only remaining differences are prediction (none) and the deliberately
    // weak pursuit tolerance / late drift.
    private static bool IsAtLeastEasy(World world) => !IsVeryEasy(world);

    public static InputFrame GetInput(World world, int slot)
    {
        var player = world.Players[slot];
        if (!player.Alive || world.Match.Players[slot].Participation != Participation.Active)
        {
            return default;
        }

        if (world.Match.Phase == MatchPhase.RoundFinished)
        {
            return default;
        }

        return player.Mode switch
        {
            CharacterMode.Bouncing => HandleBouncing(world, player),
            CharacterMode.Tongue => HandleTongue(world, player),
            CharacterMode.Attacking => HandleAttacking(world, player),
            _ => HandleNormal(world, player),
        };
    }

    public static InputFrame BeachBallInput(World world, int slot)
    {
        var player = world.Players[slot];
        if (!world.BeachBall.Active || !player.Alive)
        {
            return default;
        }

        var ball = world.BeachBall;
        var ballPos = ball.Position + new FixedVector(ball.VX, ball.VY) * ZeroPointOne;
        if (player.Mode == CharacterMode.Attacking)
        {
            if (player.AttackPhase == AttackPhase.Charging)
            {
                var nextCenter = player.Center + player.Velocity * World.TickDuration;
                var nextBall = ball.Position + new FixedVector(ball.VX, ball.VY) * World.TickDuration;
                if (
                    TryAimPointWithBat(
                        world,
                        player,
                        nextCenter,
                        nextBall,
                        BeachBallState.Radius,
                        out var ax,
                        out var ay
                    )
                )
                {
                    return new(ax, ay, InputButtons.None);
                }

                if (player.AttackCharge < ZeroPointThreeFive && (ball.Position - player.Center).LengthSquared < 64)
                {
                    sbyte aimX = ball.X > player.X ? (sbyte)1 : ball.X < player.X ? (sbyte)-1 : (sbyte)0;
                    sbyte aimY = ball.Y > player.Y + 2 ? (sbyte)1 : (sbyte)0;
                    return new(aimX, aimY, InputButtons.Attack);
                }
            }

            return default;
        }

        if (player.Mode == CharacterMode.Tongue)
        {
            return HandleTongue(world, player);
        }

        if (player.Mode == CharacterMode.Normal)
        {
            var futureCenter = player.Center + player.Velocity * (World.TickDuration * 2);
            var futureBall = ball.Position + new FixedVector(ball.VX, ball.VY) * (World.TickDuration * 2);
            if (
                TryAimPointWithBat(
                    world,
                    player,
                    futureCenter,
                    futureBall,
                    BeachBallState.Radius,
                    out var ax,
                    out var ay
                )
            )
            {
                return new(ax, ay, InputButtons.Attack);
            }

            if (
                !player.PreviousInput.Tongue
                && (ball.Position - player.TongueOrigin).LengthSquared > 16
                && TryAimTongueAtPoint(
                    world,
                    player,
                    ballPos,
                    BeachBallState.Radius + TongueRadius,
                    false,
                    out var tx,
                    out var ty,
                    out _
                )
            )
            {
                return new(tx, ty, InputButtons.Tongue);
            }
        }

        return NavigateTo(world, player, ballPos - new FixedVector(0, 1), null, false);
    }

    private static InputFrame HandleBouncing(World world, PlayerState player)
    {
        var map = world.Map;
        var killLeft = FromDecimal(map.KillBounds.Left);
        var killRight = FromDecimal(map.KillBounds.Right);

        bool hasSafe = FindNearestSafePlatformPoint(map, player.X, player.Y, player.VX, out var safeX, out var safeY);
        if (!hasSafe)
        {
            safeX = 0;
            safeY = 0;
        }

        var dxSafe = safeX - player.X;
        sbyte x =
            dxSafe > ZeroPointTwo ? (sbyte)1
            : dxSafe < -ZeroPointTwo ? (sbyte)-1
            : (sbyte)0;

        if (player.X < killLeft + 6)
        {
            x = 1;
        }
        else if (player.X > killRight - 6)
        {
            x = -1;
        }

        var threat = FindBestTarget(world, player, out var threatDistSq);

        SimulateBounceTrajectory(
            world,
            player.Position,
            player.Velocity,
            player.TimeSinceHit,
            player.BounceGravityRestore,
            player.WasHitDownwards,
            FromDecimal(.85m),
            x,
            player.CanBounceTongue,
            safeX,
            safeY,
            out bool hitsKillBound,
            out bool landsOnSafe,
            out bool arcCanTongue,
            out _
        );

        if (player.CanBounceDodge && !player.OnGround)
        {
            bool immediateThreat =
                threat != null
                && threatDistSq < 49
                && player.TimeSinceHit > ZeroPointOneFive
                && (
                    threat.Mode == CharacterMode.Attacking
                    || FixedVector.Dot(threat.Velocity, player.Center - threat.Center) > 0
                );

            bool emergency = (hitsKillBound && !landsOnSafe) || immediateThreat;
            if (emergency)
            {
                sbyte bestDodgeX = x;
                sbyte bestDodgeY = 1;
                Fixed bestScore = -1_000_000;
                bool foundDodge = false;

                foreach (var (dx, dy) in AirDirections)
                {
                    var dir = new FixedVector(dx, 1 + dy);
                    if (dir.LengthSquared == Fixed.Zero)
                    {
                        dir = new(0, 1);
                    }

                    var dodgeVel = dir.Normalized * world.Tuning.BounceDodgePower;
                    SimulateBounceTrajectory(
                        world,
                        player.Position,
                        dodgeVel,
                        player.TimeSinceHit,
                        Fixed.Zero,
                        false,
                        FromDecimal(.85m),
                        x,
                        player.CanBounceTongue,
                        safeX,
                        safeY,
                        out bool postKill,
                        out bool postLands,
                        out bool postCanTongue,
                        out var postEnd
                    );

                    Fixed score = 0;
                    if (!postKill && postLands)
                    {
                        score += 1000;
                    }
                    else if (!postKill && player.CanBounceTongue && postCanTongue)
                    {
                        score += 650;
                    }
                    else if (!postKill)
                    {
                        score += 200;
                    }
                    else
                    {
                        score -= 600;
                    }

                    score -= Abs(postEnd.X - safeX) * 2 + Abs(postEnd.Y - safeY);
                    if (HasCeilingAbove(map, player.X, player.Y, 3) && dy > 0)
                    {
                        score -= 180;
                    }

                    if (threat != null)
                    {
                        var awaySq = (postEnd - threat.Position).LengthSquared;
                        score += Fixed.Min(awaySq, 144) / 2;
                    }

                    if (!foundDodge || score > bestScore)
                    {
                        foundDodge = true;
                        bestScore = score;
                        bestDodgeX = dx;
                        bestDodgeY = dy;
                    }
                }

                return new(bestDodgeX, bestDodgeY, InputButtons.Jump);
            }
        }

        if (player.CanBounceTongue)
        {
            bool needTongue = hitsKillBound || !landsOnSafe || IsOverAbyss(map, player.X, player.Y);
            if (
                needTongue
                && (!player.CanBounceDodge || player.HasBounceDodged || !arcCanTongue)
                && TryFindRecoveryTongue(world, player, safeX, safeY, out var tx, out var ty)
            )
            {
                if (player.PreviousInput.Tongue)
                {
                    return new(x, 0, InputButtons.None);
                }

                return new(tx, ty, InputButtons.Tongue);
            }

            if (
                landsOnSafe
                && !hitsKillBound
                && world.Rules.Modifiers.FlyEnabled
                && world.Fly.Active
                && !world.Rules.Modifiers.FlyTumble
                && world.Fly.Owner < 0
                && !player.HasFly
                && TryFindFlyTongue(world, player, out var fx, out var fy, out _)
            )
            {
                if (player.PreviousInput.Tongue)
                {
                    return new(x, 0, InputButtons.None);
                }

                return new(fx, fy, InputButtons.Tongue);
            }
        }

        return new(x, 0, InputButtons.None);
    }

    private static InputFrame HandleTongue(World world, PlayerState player)
    {
        if (player.TonguePhase == TonguePhase.Charging)
        {
            Fixed neededDist = world.Tuning.TongueRange;
            sbyte aimX =
                player.TongueX > ZeroPointTwo ? (sbyte)1
                : player.TongueX < -ZeroPointTwo ? (sbyte)-1
                : (sbyte)0;
            sbyte aimY =
                player.TongueY > ZeroPointTwo ? (sbyte)1
                : player.TongueY < -ZeroPointTwo ? (sbyte)-1
                : (sbyte)0;

            bool hasSafe = FindNearestSafePlatformPoint(
                world.Map,
                player.X,
                player.Y,
                player.VX,
                out var safeX,
                out var safeY
            );
            if (IsOverAbyss(world.Map, player.X, player.Y) && hasSafe)
            {
                if (TryFindRecoveryTongue(world, player, safeX, safeY, out var rx, out var ry, out var rDist))
                {
                    aimX = rx;
                    aimY = ry;
                    neededDist = rDist;
                }
            }
            else if (
                world.Rules.Modifiers.FlyEnabled
                && world.Fly.Active
                && !world.Rules.Modifiers.FlyTumble
                && world.Fly.Owner < 0
                && TryFindFlyTongue(world, player, out var fx, out var fy, out var fDist)
            )
            {
                aimX = fx;
                aimY = fy;
                neededDist = fDist;
            }
            else
            {
                var target = FindBestTarget(world, player, out _);
                if (target != null && TryFindEnemyTongue(world, player, target, out var ex, out var ey, out var eDist))
                {
                    aimX = ex;
                    aimY = ey;
                    neededDist = eDist;
                }
            }

            var currentMaxRange =
                world.Tuning.TongueRange * (1 + 2 * player.TongueChargeTicks / (World.TickRate / 2));
            var nearEnemy = FindBestTarget(world, player, out var nearDistSq);
            bool threatened = nearEnemy != null && nearDistSq < 25;
            if (
                currentMaxRange >= neededDist + OnePointFive
                || player.TongueChargeTicks >= World.TickRate / 2
                || threatened
            )
            {
                return new(aimX, aimY, InputButtons.None);
            }

            return new(aimX, aimY, InputButtons.Tongue);
        }

        if (player.TonguePhase == TonguePhase.AttachedToTerrain)
        {
            if (
                world.Rules.Modifiers.TongueJump
                && !player.WasBouncingBeforeTongue
                && !player.PreviousInput.Jump
                && !IsOverAbyss(world.Map, player.X, player.Y)
                && player.TongueDistance < 3
            )
            {
                return new(0, 0, InputButtons.Jump);
            }

            return default;
        }

        // While the tongue is extending/retracting (or otherwise in flight)
        // the frog is not helpless: drift toward the nearest safe ground,
        // the way a player would. Easy does this late and weakly, Medium
        // and Hard immediately. Without this the bot rode a missed tongue
        // straight into the pit.
        if (!player.WasBouncingBeforeTongue && player.TonguePhase is TonguePhase.Extending or TonguePhase.Retracting)
        {
            bool hasSafe = FindNearestSafePlatformPoint(
                world.Map,
                player.X,
                player.Y,
                player.VX,
                out var driftSafeX,
                out var driftSafeY
            );
            if (hasSafe && IsOverAbyss(world.Map, player.X, player.Y))
            {
                // VeryEasy drifts only once already falling fast (VY < -18):
                // late enough to look sloppy, sometimes too late to live.
                // Easy drifts as soon as it is falling at all (VY < 0).
                var delay = IsVeryEasy(world)
                    ? player.VY < -18
                    : world.EffectiveBotDifficulty == BotDifficulty.Easy
                        ? player.VY < 0
                        : true;
                if (delay)
                {
                    sbyte driftX =
                        driftSafeX > player.X + ZeroPointTwo ? (sbyte)1
                        : driftSafeX < player.X - ZeroPointTwo ? (sbyte)-1
                        : (sbyte)0;
                    if (driftX != 0)
                    {
                        return new(driftX, 0, InputButtons.None);
                    }
                }
            }
        }

        return default;
    }

    private static InputFrame HandleAttacking(World world, PlayerState player)
    {
        // Survival outranks offense. Several staged falls began while the bot
        // was still in Attacking (Charging/Swing/Recovering) after crossing
        // a rim, so it kept its outbound velocity until Normal recovery was
        // too late. Once over the void, drift/recover toward safe ground
        // immediately; releasing the held charge, when charging, also ends
        // the attack lock sooner than continuing to aim at the opponent.
        if (!player.OnGround && IsOverAbyss(world.Map, player.X, player.Y))
        {
            bool hasSafe = FindNearestSafePlatformPoint(
                world.Map,
                player.X,
                player.Y,
                player.VX,
                out var safeX,
                out var safeY
            );
            if (hasSafe)
            {
                if (player.JumpGraceLeft > Fixed.Zero && !player.PreviousInput.Jump)
                {
                    sbyte jumpX =
                        safeX > player.X ? (sbyte)1
                        : safeX < player.X ? (sbyte)-1
                        : (sbyte)0;
                    // While charging, releasing Attack (no Jump) spends the
                    // swing and exits the lock; Swing/Recovering can use the
                    // remaining jump grace directly.
                    return player.AttackPhase == AttackPhase.Charging
                        ? new(jumpX, 0, InputButtons.None)
                        : new(jumpX, 0, InputButtons.Jump);
                }

                if (player.AttackPhase == AttackPhase.Charging)
                {
                    sbyte releaseX =
                        safeX > player.X + ZeroPointTwo ? (sbyte)1
                        : safeX < player.X - ZeroPointTwo ? (sbyte)-1
                        : (sbyte)0;
                    return new(releaseX, 0, InputButtons.None);
                }

                sbyte driftX =
                    safeX > player.X + ZeroPointTwo ? (sbyte)1
                    : safeX < player.X - ZeroPointTwo ? (sbyte)-1
                    : (sbyte)0;
                return new(driftX, 0, InputButtons.None);
            }
        }

        var target = FindBestTarget(world, player, out var distSq);
        if (player.AttackPhase != AttackPhase.Charging)
        {
            if (target == null)
            {
                return default;
            }

            sbyte moveX = target.X > player.X ? (sbyte)1 : target.X < player.X ? (sbyte)-1 : (sbyte)0;
            moveX = ClampDirectionAtLedge(world, player, moveX);
            // Early jump vs a charging foe reads the opponent's charge: every
            // difficulty except VeryEasy keeps it, VeryEasy never jumps off a read.
            bool shouldJump =
                !IsVeryEasy(world)
                && player.OnGround
                && player.JumpCooldownLeft <= 0
                && !player.PreviousInput.Jump
                && target.Mode == CharacterMode.Attacking
                && target.AttackPhase == AttackPhase.Charging
                && distSq < 36
                && !HasCeilingAbove(world.Map, player.X, player.Y, Four)
                && (HasSafeLandingAhead(world.Map, player, moveX)
                    || CanHopInPlaceSafely(world.Map, player));
            return new(moveX, 0, shouldJump ? InputButtons.Jump : InputButtons.None);
        }

        var nextPos = PredictBallisticStep(world, player, 1);
        var nextCenter = nextPos + new FixedVector(0, 1);
        // VeryEasy never leads the target: swing check uses the CURRENT
        // positions only (lead target = own next center, so TryBestBatAim
        // evaluates the opponent where it stands right now). Easy predicts
        // only 1 tick — a real but clearly worse read than Medium's 3.
        int batPredictionTicks = world.EffectiveBotDifficulty switch
        {
            BotDifficulty.Insane => 6,
            BotDifficulty.Hard => 4,
            BotDifficulty.Medium => 3,
            BotDifficulty.Easy => 1,
            _ => 0,
        };
        bool hitNow = TryBestBatAim(
            world,
            player,
            target,
            nextCenter,
            batPredictionTicks,
            out var bestX,
            out var bestY,
            out _,
            out var hitsFly,
            out var parriedTongue
        );

        if (hitNow)
        {
            bool veryEasy = IsVeryEasy(world);
            // VeryEasy never releases off a read: no instant trade vs a
            // charging foe and no tongue-parry interrupt. It lets go on its
            // own charge timer (below) or when the swing already connects
            // with the target where it stands now.
            bool enemyCharging =
                !veryEasy
                && target != null
                && target.Mode == CharacterMode.Attacking
                && target.AttackPhase == AttackPhase.Charging;
            bool enemyHelpless = IsTargetHelpless(target, 6);

            // Release decision uses only the current aim: a 1-tick lead here
            // cannot "wait for the future to arrive". Longer leads live in
            // Normal mode's trap/charge decisions, where timing is realistic:
            // the bot starts the charge early and closes the distance itself.
            bool shouldRelease;
            if (hitsFly || (!veryEasy && parriedTongue) || player.HasFly || enemyCharging)
            {
                shouldRelease = true;
            }
            else if (enemyHelpless && IsAtLeastEasy(world))
            {
                // Milk full charge against stunned/recovering/comboed targets before they can escape or act!
                // Easy milks a little less (0.85) than Medium+ (0.9).
                shouldRelease = world.EffectiveBotDifficulty == BotDifficulty.Easy
                    ? player.ChargeRatio >= FromDecimal(.85m)
                    : player.ChargeRatio >= ZeroPointNine;
            }
            else
            {
                // Release only on a real charge. Releasing at a fixed small
                // charge threshold (the old 0.15s rule) whiffed constantly:
                // the bat only reached ~3.1u while the foe walked out of it.
                // While waiting for charge the bot keeps walking (moving
                // charge), so by release time it is actually in range.
                // Easy (and VeryEasy) let go at three-quarters charge:
                // releasing a touch earlier than Medium/Hard's 0.8. VeryEasy
                // shares Easy's timing — what makes it beatable is that it
                // swings at the opponent's CURRENT position, never a lead.
                bool chargeReady =
                    world.EffectiveBotDifficulty is BotDifficulty.Easy or BotDifficulty.VeryEasy
                        ? player.ChargeRatio >= FromDecimal(.75m)
                        : player.ChargeRatio >= ZeroPointEight;
                shouldRelease =
                    bestY < 0
                    || chargeReady
                    || (target != null && target.HitsTaken >= 2);
            }

            if (shouldRelease && player.PreviousInput.Attack)
            {
                return new(bestX, bestY, InputButtons.None);
            }

            return new(bestX, bestY, InputButtons.Attack);
        }

        if (target == null)
        {
            // No target to aim at: release immediately rather than walking
            // off while holding a charge.
            return new((sbyte)player.Facing, 0, InputButtons.None);
        }

        // Moving charge: while charging without a hit yet, keep walking
        // toward the target, but only over ground whose continuation is
        // verified. A charge started on flat ground must not drag the bot
        // over a stair lip, down a drop or into a gap: NavigateTo owns the
        // vertical routing, so an unverified level change cancels the
        // approach and lets normal navigation take over next tick (the
        // held Attack is released as soon as the bot is back in Normal).
        {
            sbyte chaseX =
                target.X > player.X + ZeroPointTwo ? (sbyte)1
                : target.X < player.X - ZeroPointTwo ? (sbyte)-1
                : (sbyte)0;
            if (chaseX != 0)
            {
                if (!player.OnGround)
                {
                    // Airborne charges only continue when the space below
                    // the drift is solid stage, never over the void.
                    if (IsOverAbyss(world.Map, player.X, player.Y))
                    {
                        return new((sbyte)0, 0, InputButtons.None);
                    }
                }
                else if (IsOverAbyssAhead(world, player, chaseX)
                    && !CanJumpAcrossGap(world.Map, player, chaseX, target.Position))
                {
                    // Uncrossable rim ahead: spend/release the held charge
                    // in place instead of being dragged off by momentum.
                    return new((sbyte)0, 0, InputButtons.None);
                }
                else if (
                    !HasLanding(world.Map, player.X + chaseX * Three, player.Y + One, out var aheadTop)
                    || aheadTop != player.Y
                )
                {
                    // Stair lip, raised ledge or drop ahead: do not charge
                    // through a level change handled by navigation.
                    return new((sbyte)0, 0, InputButtons.None);
                }

                sbyte chaseY =
                    target.Y > player.Y + Two ? (sbyte)1
                    : !player.OnGround && target.Y < player.Y - One ? (sbyte)-1
                    : (sbyte)0;
                return new(chaseX, chaseY, InputButtons.Attack);
            }
        }

        // Charge timeout: a target dancing at the edge of bat range kept
        // the bot standing still holding the bat indefinitely (no hitNow,
        // chase cancelled by a lip). Spend the swing at full charge so the
        // bot returns to Normal and navigates again. On unreachable ground
        // HandleAttacking also zeroes X, which stops the walk too.
        bool chargeTimedOut = player.ChargeRatio >= One && player.PreviousInput.Attack;
        if (chargeTimedOut)
        {
            return new((sbyte)player.Facing, 0, InputButtons.None);
        }

        // Anti-retreat: a foe sprinting away at our own speed never gets
        // caught by a held charge. Easy+ spend the swing once the charge
        // is decent (forcing a jump/block reaction) and go back to
        // Normal, where the tongue snipe can actually reach a fleeing foe.
        if (
            IsAtLeastEasy(world)
            && distSq > 36
            && FixedVector.Dot(target.Velocity, player.Center - target.Center) < -4
            && player.ChargeRatio >= ZeroPointFive
            && player.PreviousInput.Attack
        )
        {
            return new((sbyte)player.Facing, 0, InputButtons.None);
        }

        // Aim while charging uses only the target's CURRENT position plus a
        // short difficulty lead. The old 25-tick convergence forecast kept
        // the bot locked in Attacking while it waited for tracks to cross,
        // which both delayed the swing and bypassed ledge/stair navigation.
        if (player.AttackCharge < FromDecimal(.95m))
        {
            // VeryEasy aims at the target's current center — no lead at all.
            // Easy leads only 4 ticks (Medium reads 8): it forecasts, badly.
            int aimLeadTicks = world.EffectiveBotDifficulty switch
            {
                BotDifficulty.Insane => 24,
                BotDifficulty.Hard => 16,
                BotDifficulty.Medium => 8,
                BotDifficulty.Easy => 4,
                _ => 0,
            };
            var aimTargetCenter = aimLeadTicks > 0
                ? PredictBallisticStep(world, target, aimLeadTicks) + new FixedVector(0, 1)
                : target.Center;
            var toTarget = aimTargetCenter - player.Center;
            sbyte aimX =
                toTarget.X > ZeroPointTwo ? (sbyte)1
                : toTarget.X < -ZeroPointTwo ? (sbyte)-1
                : (sbyte)player.Facing;
            sbyte aimY =
                toTarget.Y > 2 ? (sbyte)1
                : !player.OnGround && toTarget.Y < -2 ? (sbyte)-1
                : (sbyte)0;

            InputButtons buttons = InputButtons.Attack;
            if (
                player.OnGround
                && player.JumpCooldownLeft <= 0
                && toTarget.Y > 2
                && aimY >= 0
                && !HasCeilingAbove(world.Map, player.X, player.Y, 4)
            )
            {
                buttons |= InputButtons.Jump;
            }

            return new(aimX, aimY, buttons);
        }

        if (player.PreviousInput.Attack)
        {
            return new((sbyte)player.Facing, 0, InputButtons.None);
        }

        return new((sbyte)player.Facing, 0, InputButtons.Attack);
    }

    private static InputFrame HandleNormal(World world, PlayerState player)
    {
        var map = world.Map;
        bool hasSafe = FindNearestSafePlatformPoint(map, player.X, player.Y, player.VX, out var safeX, out var safeY);
        if (!hasSafe)
        {
            safeX = 0;
            safeY = 0;
        }

        var target = FindBestTarget(world, player, out var distSq);

        // 1. Emergency off-stage recovery.
        bool overAbyss = !player.OnGround && IsOverAbyss(map, player.X, player.Y);
        // VeryEasy never edge-guards: offstage it only recovers itself.
        bool executingEdgeGuard =
            !IsVeryEasy(world)
            && overAbyss
            && target != null
            && IsOverAbyss(map, target.X, target.Y)
            && player.Y >= safeY - 2
            && target.Y < player.Y + 1
            && (target.Position - player.Position).LengthSquared < 49
            && HasGuaranteedRecovery(world, player, safeX, safeY);

        if (overAbyss && !executingEdgeGuard)
        {
            if (player.WallSliding)
            {
                sbyte away = (sbyte)(-player.WallSlideSide);
                bool ceilingAbove = HasCeilingAbove(map, player.X, player.Y, 4);
                if (player.PreviousInput.Jump && player.JumpCooldownLeft > 0)
                {
                    return new(ceilingAbove ? away : (sbyte)player.WallSlideSide, 0, InputButtons.None);
                }

                return new(ceilingAbove ? away : (sbyte)0, 0, InputButtons.Jump);
            }

            if (player.JumpGraceLeft > 0 && !player.PreviousInput.Jump)
            {
                sbyte recX = safeX > player.X ? (sbyte)1 : safeX < player.X ? (sbyte)-1 : (sbyte)0;
                return new(recX, 0, InputButtons.Jump);
            }

            if (
                (player.VY < -3 || player.Y < safeY - 1 || (safeX - player.X) * player.VX < 0)
                && TryFindRecoveryTongue(world, player, safeX, safeY, out var tx, out var ty)
            )
            {
                if (player.PreviousInput.Tongue)
                {
                    sbyte recX = safeX > player.X ? (sbyte)1 : safeX < player.X ? (sbyte)-1 : (sbyte)0;
                    return new(recX, 0, InputButtons.None);
                }

                return new(tx, ty, InputButtons.Tongue);
            }

            sbyte toSafeX =
                safeX > player.X + ZeroPointTwo ? (sbyte)1
                : safeX < player.X - ZeroPointTwo ? (sbyte)-1
                : (sbyte)0;
            if (player.VY < 0 && player.Y < safeY && toSafeX != 0)
            {
                return new(toSafeX, 0, InputButtons.None);
            }
        }

        // 2. Instant bat strike, tongue parry, or exploding-fly hit.
        // VeryEasy never forecasts: current centers only, zero lead.
        // Easy leads by just 1 tick (Medium 2, Hard 4, Insane 6): it reads
        // the immediate next frame, badly.
        int instantLeadTicks = world.EffectiveBotDifficulty switch
        {
            BotDifficulty.Insane => 6,
            BotDifficulty.Hard => 4,
            BotDifficulty.Medium => 2,
            BotDifficulty.Easy => 1,
            _ => 0,
        };
        var futurePos = instantLeadTicks > 0
            ? PredictBallisticStep(world, player, instantLeadTicks)
            : player.Position;
        var futureCenter = futurePos + new FixedVector(0, 1);
        if (
            (!overAbyss || player.Y > safeY - 2)
            && TryBestBatAim(
                world,
                player,
                target,
                futureCenter,
                instantLeadTicks,
                out var batX,
                out var batY,
                out _,
                out _,
                out _
            )
        )
        {
            if (player.PreviousInput.Attack)
            {
                return new(batX, batY, InputButtons.None);
            }

            return new(batX, batY, InputButtons.Attack);
        }

        // 3. Reactive tongue dodge / parry avoidance. Easy now reacts, but
        // only to a tongue that is already close (its reaction helper uses
        // the same close-range gate for every difficulty; Easy dodges by
        // jumping, Medium+ also get the full reactive bail-out). The
        // helper's own geometry (open sky, safe landing) still applies.
        // VeryEasy never dodges: incoming tongues hit it standing.
        if (
            IsAtLeastEasy(world)
            && TryReactToIncomingTongue(world, player, out var dodgeTongueInput)
        )
        {
            return dodgeTongueInput;
        }

        // 4. Body-bouncing projectile dodge. Easy now reacts too, but only
        // to a projectile already point-blank (< ~5u and fast): the shared
        // loop below keeps its safe-landing checks for every difficulty.
        if (
            IsAtLeastEasy(world)
            && world.Rules.BodyBouncingEnabled
            && player.OnGround
        )
        {
            foreach (var other in world.Players)
            {
                if (
                    other == player
                    || !other.Alive
                    || (world.Rules.UsesTeams && other.Team == player.Team)
                    || other.Mode != CharacterMode.Bouncing
                    || other.HasBounceDodged
                    || (world.Rules.Modifiers.BounceBeforeRecoveryOnly && other.HasReachedApex)
                )
                {
                    continue;
                }

                var toMe = player.Center - other.Center;
                // Easy reacts only at near point-blank range (< 4u, fast);
                // Medium+ keep the original 8u / dot > 10 window.
                bool bounceDanger = world.EffectiveBotDifficulty == BotDifficulty.Easy
                    ? toMe.LengthSquared < 16 && FixedVector.Dot(other.Velocity, toMe) > 18
                    : toMe.LengthSquared < 64 && FixedVector.Dot(other.Velocity, toMe) > 10;
                if (bounceDanger)
                {
                    if (!HasCeilingAbove(map, player.X, player.Y, 4) && !player.PreviousInput.Jump)
                    {
                        sbyte dodgeX = player.X >= other.X ? (sbyte)1 : (sbyte)-1;
                        if (HasSafeLandingAhead(map, player, dodgeX) && !IsOverAbyss(map, player.X + dodgeX * Six, player.Y))
                        {
                            return new(dodgeX, 0, InputButtons.Jump);
                        }

                        if (CanHopInPlaceSafely(map, player))
                        {
                            return new((sbyte)0, 0, InputButtons.Jump);
                        }
                    }
                }
            }
        }

        // 5. Pre-charge punish or anti-air trap before target arrives in bat range.
        // Both are reads on the opponent (helpless/falling/rushing into us)
        // plus a 12-tick forecast: Easy now joins the anti-air trap at a
        // tighter window (its 12-tick forecast must be really close), and
        // VeryEasy still does neither — it never starts a charge from a read.
        if (!IsVeryEasy(world) && target != null && !player.PreviousInput.Attack && (!overAbyss || executingEdgeGuard))
        {
            bool punishSetup =
                IsTargetHelpless(target, 20)
                && distSq < 42
                && HasClearAttack(map, player.Center, target.Center);

            var enemyIn12 = PredictBallisticStep(world, target, 12);
            var myIn12 = PredictBallisticStep(world, player, 12);
            bool antiAirSetup =
                IsAtLeastEasy(world)
                && player.OnGround
                && !target.OnGround
                && target.VY < -5
                && (enemyIn12 - myIn12).LengthSquared < (world.EffectiveBotDifficulty == BotDifficulty.Easy ? 10 : 18)
                && distSq < 64;

            // Hard (and Insane) bots punish a target that is charging
            // straight into us: pre-charge before it enters instant bat
            // range instead of trading at best. Medium/Easy skip this trap.
            bool rushingPunish =
                world.EffectiveBotDifficulty is BotDifficulty.Hard or BotDifficulty.Insane
                && target.Mode == CharacterMode.Normal
                && distSq < 100
                && (enemyIn12 - myIn12).LengthSquared < 25
                && FixedVector.Dot(target.Velocity, player.Center - target.Center) > 4;

            if (punishSetup || antiAirSetup || rushingPunish)
            {
                sbyte preX =
                    enemyIn12.X > player.X + ZeroPointTwo ? (sbyte)1
                    : enemyIn12.X < player.X - ZeroPointTwo ? (sbyte)-1
                    : (sbyte)player.Facing;
                sbyte preY =
                    enemyIn12.Y > player.Y + 2 ? (sbyte)1
                    : !player.OnGround && enemyIn12.Y < player.Y - 1 ? (sbyte)-1
                    : (sbyte)0;
                return new(preX, preY, InputButtons.Attack);
            }
        }

        // 6. Defensive counter-spacing when enemy is charging a bat.
        // Medium only reacts once the foe is already in its face (< ~6.2u).
        // Hard (and Insane) backs off earlier and keeps ~4.5u of space
        // (outside the 3u + charge bat reach) while the foe holds a
        // charge, instead of waiting until the swing is unavoidable. Easy
        // reacts only at the last moment (< ~4.5u, charge already half)
        // by jumping away. VeryEasy never reads the enemy's charge at all:
        // it keeps walking in and trading into the swing.
        bool hardSpacing =
            world.EffectiveBotDifficulty is BotDifficulty.Hard or BotDifficulty.Insane
            && target is { Mode: CharacterMode.Attacking, AttackPhase: AttackPhase.Charging }
            && distSq < 64
            && distSq > 20
            && player.OnGround
            && !overAbyss;
        if (hardSpacing && target != null)
        {
            sbyte awayX = player.X >= target.X ? (sbyte)1 : (sbyte)-1;
            if (!IsOverAbyss(map, player.X + awayX * 2, player.Y))
            {
                return new(awayX, 0, InputButtons.Strafe);
            }
        }

        // Easy uses the same defensive block gated later (a third of a
        // charge, point blank) and without the Strafe backoff below: it
        // jumps away over a verified landing instead.
        bool easyLastSecond =
            world.EffectiveBotDifficulty == BotDifficulty.Easy
            && target != null
            && target.Mode == CharacterMode.Attacking
            && target.AttackPhase == AttackPhase.Charging
            && target.AttackCharge >= FromDecimal(.35m)
            && distSq < 28;

        if (
            (
                !IsEasyOrBelow(world)
                && target != null
                && target.Mode == CharacterMode.Attacking
                && target.AttackPhase == AttackPhase.Charging
                && target.AttackCharge >= FromDecimal(.12m)
                && distSq < 38
            ) || easyLastSecond
        )
        {
            if (
                player.OnGround
                && !player.PreviousInput.Jump
                && player.JumpCooldownLeft <= 0
                && !HasCeilingAbove(map, player.X, player.Y, Four)
                && target is { }
            )
            {
                sbyte overX = target.X >= player.X ? (sbyte)1 : (sbyte)-1;
                bool overSafe = HasSafeLandingAhead(map, player, overX)
                    && !IsOverAbyss(map, player.X + overX * Six, player.Y);
                if (!overSafe)
                {
                    overX = (sbyte)(-overX);
                    overSafe = HasSafeLandingAhead(map, player, overX)
                        && !IsOverAbyss(map, player.X + overX * Six, player.Y);
                }

                if (overSafe)
                {
                    return new(overX, 0, InputButtons.Jump);
                }
            }

            if (
                player.OnGround
                && !IsEasyOrBelow(world)
                && target is { }
            )
            {
                sbyte awayX = player.X >= target.X ? (sbyte)1 : (sbyte)-1;
                if (!IsOverAbyss(map, player.X + awayX * 2, player.Y))
                {
                    // Hold Strafe while backing up so facing stays locked on target.
                    return new(awayX, 0, InputButtons.Strafe);
                }
            }
        }

        // 7. Aerial drift charge approach. Easy pre-charges this way too,
        // with a short 4-tick lead (Medium reads 8). VeryEasy never
        // forecasts: it is gated out of this block entirely.
        if (
            IsAtLeastEasy(world)
            && !player.OnGround
            && (!overAbyss || executingEdgeGuard)
            && target != null
            && distSq < 49
            && !player.PreviousInput.Attack
            && FixedVector.Dot(player.Velocity, target.Center - player.Center) > 6
        )
        {
            int airLeadTicks = world.EffectiveBotDifficulty switch
            {
                BotDifficulty.Insane => 24,
                BotDifficulty.Hard => 16,
                BotDifficulty.Medium => 8,
                BotDifficulty.Easy => 4,
                _ => 0,
            };
            var futureEnemy = airLeadTicks > 0
                ? PredictBallisticStep(world, target, airLeadTicks)
                : target.Position;
            sbyte aimX = futureEnemy.X >= player.X ? (sbyte)1 : (sbyte)-1;
            sbyte aimY =
                futureEnemy.Y < player.Y - 1 ? (sbyte)-1
                : futureEnemy.Y > player.Y + 2 ? (sbyte)1
                : (sbyte)0;
            return new(aimX, aimY, InputButtons.Attack);
        }

        // 7.4 Whiff punish: a target that just swung and missed is inside
        // recovery for ~0.35s. Easy+ press the advantage and start
        // charging immediately at close range instead of trading swings.
        if (
            IsAtLeastEasy(world)
            && target != null
            && !player.PreviousInput.Attack
            && target.Mode == CharacterMode.Attacking
            && target.AttackPhase is AttackPhase.Swing or AttackPhase.Recovering
            && distSq < 49
            && HasClearAttack(map, player.Center, target.Center)
        )
        {
            sbyte punishX =
                target.X > player.X + ZeroPointTwo ? (sbyte)1
                : target.X < player.X - ZeroPointTwo ? (sbyte)-1
                : (sbyte)player.Facing;
            sbyte punishY =
                target.Y > player.Y + Two ? (sbyte)1
                : !player.OnGround && target.Y < player.Y - One ? (sbyte)-1
                : (sbyte)0;
            return new(punishX, punishY, InputButtons.Attack);
        }

        // 7.5 Moving charged strike: every difficulty starts charging while
        // still closing in, instead of stopping to charge. This is base
        // behavior, not a forecast, so even VeryEasy shares it — its charge
        // approach is identical, only the aim/release read is blind. The
        // approach is only taken on safe ground with a verified landing,
        // and never while airborne over the void, so the charge cannot
        // drag the bot off a ledge. HandleAttacking keeps the bot walking
        // while charging and releases as soon as a valid aim exists.
        // Pre-charge range is capped by real bat reach (3u + charge + body
        // radius): charging from 12u just whiffs against a retreating foe.
        if (
            target != null
            && player.OnGround
            && !overAbyss
            && !player.PreviousInput.Attack
            && distSq > 16
            && distSq < 81
            && FixedVector.Dot(target.Velocity, player.Center - target.Center) > -4
            && HasClearAttack(map, player.Center, target.Center)
        )
        {
            sbyte chargeX = target.X > player.X ? (sbyte)1 : target.X < player.X ? (sbyte)-1 : (sbyte)0;
            // Only start a moving charge on a verified straight run: same
            // landing height ahead, or a gap already proven crossable. If
            // the route needs stairs/descents, normal navigation owns it.
            bool routeStaysLevel =
                chargeX != 0
                && HasLanding(map, player.X + chargeX * Three, player.Y + One, out var aheadTop)
                && aheadTop == player.Y;
            bool routeJumpsGap =
                chargeX != 0
                && IsOverAbyssAhead(world, player, chargeX)
                && CanJumpAcrossGap(map, player, chargeX, target.Position)
                && DistanceToLedge(map, player.X, player.Y, chargeX) <= OnePointFive;
            if (routeStaysLevel || routeJumpsGap)
            {
                sbyte chargeY = target.Y > player.Y + Two ? (sbyte)1 : (sbyte)0;
                return new(chargeX, chargeY, InputButtons.Attack);
            }
        }

        // 8. Surgical tongue snipe on the Fly or an enemy outside bat range.
        if (
            world.Rules.Modifiers.FlyEnabled
            && world.Fly.Active
            && !world.Rules.Modifiers.FlyTumble
            && world.Fly.Owner < 0
            && !player.HasFly
            && (target == null || distSq > 25)
            && TryFindFlyTongue(world, player, out var fx, out var fy, out _)
        )
        {
            if (player.PreviousInput.Tongue)
            {
                return new(fx, fy, InputButtons.None);
            }

            return new(fx, fy, InputButtons.Tongue);
        }

        if (
            target != null
            && distSq > 22
            && distSq < 115
            && (!world.Rules.Modifiers.TongueParry || target.Mode != CharacterMode.Attacking)
            && TryFindEnemyTongue(world, player, target, out var ex, out var ey, out _)
        )
        {
            if (player.PreviousInput.Tongue)
            {
                return new(ex, ey, InputButtons.None);
            }

            return new(ex, ey, InputButtons.Tongue);
        }

        // 9. Objective selection (Fly vs Enemy vs Edge-Guard).
        if (target == null)
        {
            if (overAbyss)
            {
                return NavigateTo(world, player, new FixedVector(safeX, safeY), null, true);
            }

            if (world.Rules.Modifiers.FlyEnabled && world.Fly.Active && world.Fly.Owner < 0 && !player.HasFly)
            {
                return NavigateTo(world, player, world.Fly.Position - new FixedVector(0, 1), null, false);
            }

            return default;
        }

        // Pursuit lead by difficulty: Insane reads 30 ticks ahead, Hard 20,
        // Medium 10, Easy a short 6-tick nudge — it chases a moving foe but
        // trails well behind Medium's read. VeryEasy chases the CURRENT
        // position (lead 0): a foe that keeps moving simply walks out of
        // its path.
        int pursuitLeadTicks = world.EffectiveBotDifficulty switch
        {
            BotDifficulty.Insane => 30,
            BotDifficulty.Hard => 20,
            BotDifficulty.Medium => 10,
            BotDifficulty.Easy => 6,
            _ => 0,
        };
        var predictedTargetPos = pursuitLeadTicks > 0
            ? PredictBallisticStep(world, target, pursuitLeadTicks)
            : target.Position;
        FixedVector goal = predictedTargetPos;

        // Safe offstage meteor-spike setup when target is recovering off the ledge!
        bool allowOffstageEdgeGuard = false;
        if (
            IsAtLeastEasy(world)
            && IsOverAbyss(map, target.X, target.Y)
            && target.Y < player.Y + 3
            && target.Y > FromDecimal(map.KillBounds.Bottom) + 6
            && Abs(target.X - safeX) < 8
            && HasGuaranteedRecovery(world, player, safeX, safeY)
        )
        {
            goal = new FixedVector(predictedTargetPos.X, predictedTargetPos.Y + 3);
            allowOffstageEdgeGuard = true;
        }

        if (
            world.Rules.Modifiers.FlyEnabled
            && world.Fly.Active
            && world.Fly.Owner < 0
            && !player.HasFly
        )
        {
            var flyDistSq = (world.Fly.Position - player.Center).LengthSquared;
            if (world.Rules.Modifiers.FlyExplode || flyDistSq < distSq || distSq > 144)
            {
                goal = world.Fly.Position - new FixedVector(0, 1);
                allowOffstageEdgeGuard = false;
            }
        }

        if (overAbyss && !executingEdgeGuard)
        {
            goal = new FixedVector(safeX, safeY);
        }

        return NavigateTo(world, player, goal, target, overAbyss || allowOffstageEdgeGuard);
    }

    private static InputFrame NavigateTo(
        World world,
        PlayerState player,
        FixedVector goal,
        PlayerState? target,
        bool allowOffstage
    )
    {
        var map = world.Map;

        // Multi-platform graph routing for complex maps when target isn't directly reachable.
        if (!allowOffstage && TryGetGraphWaypoint(map, player.Position, goal, out var graphWaypoint))
        {
            goal = graphWaypoint;
        }

        var dx = goal.X - player.X;
        var dy = goal.Y - player.Y;
        // Pursuit tolerance by difficulty: Insane presses a live target
        // closest, Hard closely, Medium keeps the original half-unit
        // tolerance, and Easy gives up ground a little earlier (0.8). VeryEasy stops
        // chasing sooner than Easy (2.5u): hostile in melee, but it loses
        // a fleeing foe instead of tailing it across the stage. Navigation
        // waypoints always keep 0.5 so routing does not jitter.
        var tolerance =
            target == null ? ZeroPointFive
            : world.EffectiveBotDifficulty == BotDifficulty.Insane ? ZeroPointOne
            : world.EffectiveBotDifficulty == BotDifficulty.Hard ? ZeroPointTwo
            : world.EffectiveBotDifficulty == BotDifficulty.Easy ? ZeroPointEight
            : IsVeryEasy(world) ? FromDecimal(2.5m)
            : ZeroPointFive;
        sbyte x =
            dx > tolerance ? (sbyte)1
            : dx < -tolerance ? (sbyte)-1
            : (sbyte)0;
        InputButtons buttons = 0;

        bool descending = TryGetDescent(
            map,
            player,
            goal,
            out var descentWaypoint,
            out bool dropThrough,
            out var landingLeft,
            out var landingRight,
            out var landingTop
        );
        if (descending)
        {
            if (dropThrough)
            {
                return new(x, -1, InputButtons.Jump);
            }

            if (!player.OnGround)
            {
                // Aim the fall into the landing band: project where the
                // ballistic fall crosses the landing top; if that touchdown
                // is short of the band, drift toward it, if it overshoots,
                // counter-drift so momentum stops inside the safe band
                // instead of sailing over a narrow platform (e.g.
                // DownSmash's mid/low platforms). The walk-off on the ground
                // stays fluent — this steering happens only in the air.
                // VeryEasy never projects its own fall: it just drifts
                // toward the waypoint and overshoots narrow platforms.
                Fixed projectedX = default;
                bool projectedOk = !IsVeryEasy(world) && ProjectedLandingX(world, player, landingTop, out projectedX);
                if (projectedOk && projectedX >= landingLeft && projectedX <= landingRight)
                {
                    x = (sbyte)0;
                }
                else if (projectedOk && projectedX < landingLeft)
                {
                    x = (sbyte)1;
                }
                else if (projectedOk && projectedX > landingRight)
                {
                    x = (sbyte)-1;
                }
                else
                {
                    var routeDx = descentWaypoint - player.X;
                    x =
                        routeDx > ZeroPointTwo ? (sbyte)1
                        : routeDx < -ZeroPointTwo ? (sbyte)-1
                        : (sbyte)0;
                }
            }
            else
            {
                var routeDx = descentWaypoint - player.X;
                x =
                    routeDx > ZeroPointTwo ? (sbyte)1
                    : routeDx < -ZeroPointTwo ? (sbyte)-1
                    : (sbyte)0;
            }
        }
        else if (TryGetAscentWaypoint(map, player, goal, out var ascentWaypoint))
        {
            var routeDx = ascentWaypoint - player.X - (player.OnGround ? Fixed.Zero : player.VX * ZeroPointOne);
            x =
                routeDx > ZeroPointTwo ? (sbyte)1
                : routeDx < -ZeroPointTwo ? (sbyte)-1
                : (sbyte)0;
        }

        // Proportional braking toward the goal: at full speed the bot used
        // to blow straight past the target/waypoint, flip direction next
        // tick (the motor zeroes VX on a turn) and sprint back — the rapid
        // side-to-side oscillation. Counter-push while still too fast to
        // stop inside the remaining distance; slow approaches are untouched
        // so the bot never stalls short of its goal.
        if (!descending && x != 0 && player.VX * x > Four && Abs(dx) <= BrakingDistance(world, player, x))
        {
            x = (sbyte)(-x);
        }

        // Ledge safety & gap jumps.
        // - A gap jump is only taken at a verified takeoff: the landing is
        //   confirmed inside real jump reach AND the bot is within ~1.5u of
        //   the rim, so it never jumps early and lands short in the gap.
        // - Otherwise the bot brakes proportionally to its speed BEFORE the
        //   rim: braking distance = v^2 / (2*175). At full speed that is
        //   ~1.15u plus a reaction margin, so momentum never carries it off.
        // Descents on narrow stairs take the same brake protection as flat
        // ledges: TryGetDescent already verifies its landing corridor, and
        // dropping that protection let momentum carry the bot off the far
        // rim after the waypoint changed.
        // A verified descent is the exception: its landing corridor has
        // already been checked by TryGetDescent, so braking in the middle
        // of it would only strand the bot on the lip. Gap jumps are not
        // taken from a descent either (the descent IS the crossing).
        if (player.OnGround && x != 0 && !descending)
        {
            var rimDist = DistanceToLedge(map, player.X, player.Y, x);
            var gapJumpable = CanJumpAcrossGap(map, player, x, goal);
            if (gapJumpable && rimDist <= OnePointFive)
            {
                if (!player.PreviousInput.Jump)
                {
                    buttons |= InputButtons.Jump;
                }
            }
            else if (IsOverAbyssAhead(world, player, x) && !gapJumpable)
            {
                // Brake early enough for the current speed; only actively
                // counter-push when momentum would overshoot the rim.
                var brake = BrakingDistance(world, player, x);
                if (rimDist <= brake + One || player.VX * x > Four)
                {
                    x = player.VX * x > Two ? (sbyte)(-x) : (sbyte)0;
                }
            }
        }

        bool ceilingBlocked = HasCeilingAbove(map, player.X, player.Y, FromDecimal(3.5m));
        Fixed wallTop = 0;
        bool wallAhead = x != 0 && HasWallAhead(map, player.X, player.Y, x, 3, out wallTop);
        bool wantHigh =
            !descending
            && !ceilingBlocked
            && (
                dy > TwoPointFive
                || (wallAhead && wallTop <= player.Y + 6)
                || (target != null && target.Y > player.Y + 2 && (target.Position - player.Position).LengthSquared < 64)
            );

        if (wantHigh)
        {
            if (player.OnGround || player.WallSliding || player.JumpGraceLeft > 0)
            {
                if (player.PreviousInput.Jump && player.JumpCooldownLeft > 0)
                {
                    buttons &= ~InputButtons.Jump;
                }
                else
                {
                    buttons |= InputButtons.Jump;
                }
            }
            else if (player.VY > 0 && player.GravityGraceLeft > 0)
            {
                buttons |= InputButtons.Jump;
            }
        }
        else if (
            !player.OnGround
            && player.VY > 0
            && player.GravityGraceLeft > 0
            && dy > ZeroPointFive
            && !ceilingBlocked
        )
        {
            buttons |= InputButtons.Jump;
        }

        if (
            !descending
            && dy > FromDecimal(5.5m)
            && !player.PreviousInput.Tongue
            && (player.OnGround || player.VY < 5)
            && TryFindAscentTongue(world, player, goal, out var ax, out var ay)
        )
        {
            return new(ax, ay, InputButtons.Tongue);
        }

        return new(x, 0, buttons);
    }

    private static bool TryReactToIncomingTongue(World world, PlayerState player, out InputFrame reaction)
    {
        reaction = default;
        var map = world.Map;
        var left = player.X - 1;
        var right = player.X + 1;
        var bottom = player.Y;
        var top = player.Y + 2;

        foreach (var other in world.Players)
        {
            if (
                other == player
                || !other.Alive
                || (world.Rules.UsesTeams && other.Team == player.Team)
                || other.Mode != CharacterMode.Tongue
                || other.TonguePhase is not (TonguePhase.Extending or TonguePhase.Charging)
            )
            {
                continue;
            }

            var dir = new FixedVector(other.TongueX, other.TongueY).Normalized;
            if (dir.LengthSquared == Fixed.Zero)
            {
                continue;
            }

            Fixed maxLength = world.Tuning.TongueRange;
            if (other.TonguePhase == TonguePhase.Charging)
            {
                maxLength *= 1 + 2 * other.TongueChargeTicks / (World.TickRate / 2);
            }
            else
            {
                maxLength *= other.TongueLengthMultiplier;
            }

            var start = other.TonguePhase == TonguePhase.Charging ? other.TongueOrigin : other.TongueTip;
            var end = other.TongueOrigin + dir * maxLength;
            if (
                !SegmentBox(
                    start,
                    end,
                    left - TongueRadius,
                    bottom - TongueRadius,
                    right + TongueRadius,
                    top + TongueRadius
                )
            )
            {
                continue;
            }

            // Reaction distance by difficulty: Easy only reacts once the
            // tongue tip is really close (3u, very late), Medium at 4u
            // (late, human-like), Hard/Insane to the full reach. VeryEasy
            // never reaches this helper.
            if (world.EffectiveBotDifficulty is BotDifficulty.Easy or BotDifficulty.Medium)
            {
                var tipDistSq = (other.TongueTip - player.Center).LengthSquared;
                var reactionRangeSq = world.EffectiveBotDifficulty == BotDifficulty.Easy ? (Fixed)9 : (Fixed)16;
                if (tipDistSq > reactionRangeSq)
                {
                    continue;
                }
            }

            if (
                player.OnGround
                && !player.PreviousInput.Jump
                && player.JumpCooldownLeft <= 0
                && Abs(dir.Y) <= ZeroPointFour
                && !HasCeilingAbove(map, player.X, player.Y, Four)
            )
            {
                sbyte jumpX = other.X >= player.X ? (sbyte)1 : (sbyte)-1;
                if (HasSafeLandingAhead(map, player, jumpX) && !IsOverAbyss(map, player.X + jumpX * Six, player.Y))
                {
                    reaction = new(jumpX, 0, InputButtons.Jump);
                    return true;
                }

                if (CanHopInPlaceSafely(map, player))
                {
                    reaction = new((sbyte)0, 0, InputButtons.Jump);
                    return true;
                }
            }

            if (player.OnGround && dir.Y > ZeroPointFour)
            {
                sbyte sidestep = player.X >= other.X ? (sbyte)1 : (sbyte)-1;
                if (IsOverAbyss(map, player.X + sidestep * 2, player.Y))
                {
                    sidestep = (sbyte)(-sidestep);
                }

                if (!IsOverAbyss(map, player.X + sidestep * 2, player.Y))
                {
                    reaction = new(sidestep, 0, InputButtons.Strafe);
                    return true;
                }
            }
        }

        return false;
    }

    // Landing spot clear of both platform edges on the side the bot jumps
    // toward. A landing that only touches the rim is rejected: at full run
    // speed the bot would slide straight back off.
    private static bool HasSafeLandingAhead(MapData map, PlayerState player, int dir)
    {
        if (dir == 0 || !player.OnGround)
        {
            return false;
        }

        var probeX = player.X + dir * Three;
        return HasLanding(map, probeX, player.Y + One, out _)
            && HasLanding(map, probeX + dir * TwoPointFive, player.Y + One, out _);
    }

    // A purely vertical hop is only safe when there is landing directly
    // below and no ceiling to bonk; used by reactionary dodges.
    private static bool CanHopInPlaceSafely(MapData map, PlayerState player)
    {
        return player.OnGround
            && !HasCeilingAbove(map, player.X, player.Y, Four)
            && HasLanding(map, player.X, player.Y + One, out _);
    }

    // Distance still needed to stop before an edge while running toward it.
    // v^2 / (2a): reaching zero velocity exactly at the platform rim.
    private static Fixed BrakingDistance(World world, PlayerState player, int dir)
    {
        var accel = player.OnGround ? world.Tuning.RunAccel : world.Tuning.AirAccel;
        if (accel <= Fixed.Zero)
        {
            return Fixed.Zero;
        }

        var speed = Abs(player.VX);
        // Reaction margin: one tick of travel plus a body-width buffer.
        return speed * speed / (Two * accel) + Abs(player.VX) * World.TickDuration + One;
    }

    // Rewrites a desired horizontal dir into one that will not carry the bot
    // off a ledge it cannot cross: holds position when slow enough, brakes
    // when fast. A real, jumpable gap is left untouched (NavigateTo owns
    // the jump itself).
    private static sbyte ClampDirectionAtLedge(World world, PlayerState player, sbyte dir)
    {
        if (dir == 0 || !player.OnGround)
        {
            return dir;
        }

        if (!IsOverAbyssAhead(world, player, dir))
        {
            return dir;
        }

        if (CanJumpAcrossGap(world.Map, player, dir, new FixedVector(player.X + dir * 10, player.Y)))
        {
            return dir;
        }

        // Hold position unless momentum truly needs counter-braking: with
        // the rim this close, any forward step would be re-clamped next
        // tick anyway, and simply standing still is what stops the creep.
        var rim = DistanceToLedge(world.Map, player.X, player.Y, dir);
        var brake = BrakingDistance(world, player, dir);
        if (rim <= brake + One || player.VX * dir > Two)
        {
            return player.VX * dir > Two ? (sbyte)(-dir) : (sbyte)0;
        }

        return dir;
    }

    // True when the braking point for the current speed already hangs over
    // the void, i.e. continuing to run would carry the bot off the edge.
    private static bool IsOverAbyssAhead(World world, PlayerState player, int dir) =>
        IsOverAbyss(world.Map, player.X + dir * BrakingDistance(world, player, dir), player.Y);

    // Horizontal distance from (x, y) to the platform rim in direction dir:
    // how far the bot can still travel before the ground ends. Returns a
    // large value when the platform continues far ahead. Used to decide
    // braking and gap takeoffs with the actual run distance left.
    private static Fixed DistanceToLedge(MapData map, Fixed x, Fixed y, int dir)
    {
        if (dir == 0 || !HasLanding(map, x, y + One, out _))
        {
            return Fixed.Zero;
        }

        var probe = x;
        for (int step = 0; step <= 40; step++)
        {
            var next = x + dir * step * ZeroPointFive;
            if (!HasLanding(map, next, y + One, out _))
            {
                return Abs(next - x) - ZeroPointFive;
            }

            probe = next;
        }

        return Abs(probe - x);
    }

    private static bool HasGuaranteedRecovery(World world, PlayerState player, Fixed safeX, Fixed safeY)
    {
        if (player.OnGround)
        {
            return true;
        }

        if (player.Y >= safeY - 1 && Abs(player.X - safeX) < 10 && player.VY > -12)
        {
            return true;
        }

        return TryFindRecoveryTongue(world, player, safeX, safeY, out _, out _);
    }

    private static bool IsTargetHelpless(PlayerState? target, int minTicksLeft)
    {
        if (target == null || !target.Alive)
        {
            return false;
        }

        if (target.Mode == CharacterMode.Tongue && target.TonguePhase is TonguePhase.Stunned or TonguePhase.Burping)
        {
            return target.TongueDelayLeft >= World.TickDuration * minTicksLeft;
        }

        if (target.Mode == CharacterMode.Attacking && target.AttackPhase == AttackPhase.Recovering)
        {
            return target.AttackRecoverTimeLeft >= World.TickDuration * minTicksLeft;
        }

        if (
            target.Mode == CharacterMode.Bouncing
            && !target.OnGround
            && !target.CanBounceDodge
            && !target.CanBounceTongue
        )
        {
            return true;
        }

        return false;
    }

    private static FixedVector PredictBallisticStep(World world, PlayerState entity, int ticks)
    {
        var pos = entity.Position;
        var vel = entity.Velocity;
        var tuning = world.Tuning;
        var terrain = world.CurrentCollisionMap;
        var dt = World.TickDuration;
        int hitstop = entity.HitstopTicks;
        Fixed hitstopScale = entity.HitstopScale;
        Fixed timeSinceHit = entity.TimeSinceHit;
        Fixed restore = entity.BounceGravityRestore;
        bool onGround = entity.OnGround;
        bool bouncing =
            entity.Mode == CharacterMode.Bouncing
            || (entity.Mode == CharacterMode.Tongue && entity.WasBouncingBeforeTongue);
        bool oneWay = !(entity.Mode == CharacterMode.Bouncing && entity.WasHitDownwards);

        for (int t = 0; t < ticks; t++)
        {
            var localDt = dt;
            if (hitstop > 0)
            {
                hitstop--;
                localDt *= hitstopScale;
            }
            else
            {
                hitstopScale = 1;
            }

            if (localDt == Fixed.Zero)
            {
                continue;
            }

            if (bouncing)
            {
                timeSinceHit += localDt;
                Fixed g;
                if (timeSinceHit <= tuning.BounceGravityRestoreDelay)
                {
                    g = tuning.BounceGravityMin;
                }
                else
                {
                    restore += localDt;
                    g = Lerp(
                        tuning.BounceGravityMin,
                        tuning.BounceGravityMax,
                        restore / tuning.BounceGravityRestoreTime
                    );
                }

                if (vel.Y > tuning.MaxFallSpeed)
                {
                    vel = new(vel.X, vel.Y - g * localDt);
                }
            }
            else if (!onGround)
            {
                vel = new(vel.X, Max(vel.Y - tuning.Gravity * localDt, tuning.MaxFallSpeed));
            }

            var delta = vel * localDt;
            if (terrain.SweepBody(pos, delta, oneWay, out var contact))
            {
                pos += delta * contact.Fraction;
                if (contact.Normal.Y != Fixed.Zero)
                {
                    pos = new(pos.X, contact.Surface);
                    if (contact.Normal.Y > 0)
                    {
                        onGround = true;
                        vel = bouncing ? new(vel.X, -vel.Y * ZeroPointFive) : new(vel.X, 0);
                    }
                    else
                    {
                        vel = bouncing ? new(vel.X, -vel.Y) : new(vel.X, 0);
                    }
                }
                else
                {
                    pos = new(contact.Surface, pos.Y);
                    vel = bouncing ? new(-vel.X, vel.Y) : new(0, vel.Y);
                }
            }
            else
            {
                pos += delta;
                onGround = false;
            }
        }

        return pos;
    }

    private static void SimulateBounceTrajectory(
        World world,
        FixedVector startPos,
        FixedVector startVel,
        Fixed startTimeSinceHit,
        Fixed startRestore,
        bool wasHitDownwards,
        Fixed horizon,
        sbyte holdX,
        bool checkTongue,
        Fixed safeX,
        Fixed safeY,
        out bool hitsKillBound,
        out bool landsOnSafeGround,
        out bool canLatchTongue,
        out FixedVector endPos
    )
    {
        hitsKillBound = false;
        landsOnSafeGround = false;
        canLatchTongue = false;

        var map = world.Map;
        var tuning = world.Tuning;
        var terrain = world.CurrentCollisionMap;
        var killLeft = FromDecimal(map.KillBounds.Left);
        var killRight = FromDecimal(map.KillBounds.Right);
        var killBottom = FromDecimal(map.KillBounds.Bottom);
        var killTop = FromDecimal(map.KillBounds.Top);

        var pos = startPos;
        var vel = startVel;
        var timeSinceHit = startTimeSinceHit;
        var restore = startRestore;
        bool reachedApex = vel.Y < 0;
        var stepDt = ZeroPointZeroFive;
        int steps = (int)(horizon.Raw / stepDt.Raw);

        for (int i = 0; i < steps; i++)
        {
            if (
                (holdX > 0 && vel.X < tuning.MaxRunSpeed / 2)
                || (holdX < 0 && vel.X > -tuning.MaxRunSpeed / 2)
            )
            {
                vel = new(vel.X + holdX * tuning.BounceAccel * stepDt, vel.Y);
            }

            timeSinceHit += stepDt;
            Fixed g;
            if (timeSinceHit <= tuning.BounceGravityRestoreDelay)
            {
                g = tuning.BounceGravityMin;
            }
            else
            {
                restore += stepDt;
                g = Lerp(tuning.BounceGravityMin, tuning.BounceGravityMax, restore / tuning.BounceGravityRestoreTime);
            }

            if (vel.Y >= 0 && vel.Y - g * stepDt < 0)
            {
                reachedApex = true;
            }

            if (vel.Y > tuning.MaxFallSpeed)
            {
                vel = new(vel.X, vel.Y - g * stepDt);
            }

            var delta = vel * stepDt;
            bool oneWay = !wasHitDownwards;
            if (terrain.SweepBody(pos, delta, oneWay, out var contact))
            {
                pos += delta * contact.Fraction;
                if (contact.Normal.Y > 0)
                {
                    pos = new(pos.X, contact.Surface);
                    if (
                        pos.X > killLeft + 2
                        && pos.X < killRight - 2
                        && pos.Y > killBottom + 2
                        && IsTopExposed(map, pos.X, pos.Y)
                    )
                    {
                        landsOnSafeGround = true;
                        break;
                    }

                    vel = new(vel.X, -vel.Y * ZeroPointFive);
                }
                else if (contact.Normal.Y < 0)
                {
                    pos = new(pos.X, contact.Surface);
                    vel = new(vel.X, -vel.Y);
                }
                else
                {
                    pos = new(contact.Surface, pos.Y);
                    vel = new(-vel.X, vel.Y);
                }
            }
            else
            {
                pos += delta;
            }

            if (pos.X < killLeft || pos.X > killRight || pos.Y < killBottom || pos.Y > killTop)
            {
                hitsKillBound = true;
                break;
            }

            if (checkTongue && !canLatchTongue && (reachedApex || timeSinceHit > 1))
            {
                if (TryFindRecoveryTongueFrom(world, pos, safeX, safeY, out _, out _, out _))
                {
                    canLatchTongue = true;
                }
            }
        }

        endPos = pos;
    }

    private static bool TryGetGraphWaypoint(MapData map, FixedVector from, FixedVector goal, out FixedVector waypoint)
    {
        waypoint = goal;
        int count = Math.Min(map.Collision.Count, MaxGraphBoxes);
        if (count < 2)
        {
            return false;
        }

        Span<Fixed> left = stackalloc Fixed[count];
        Span<Fixed> right = stackalloc Fixed[count];
        Span<Fixed> top = stackalloc Fixed[count];
        Span<Fixed> bottom = stackalloc Fixed[count];
        Span<bool> oneWay = stackalloc bool[count];
        Span<bool> usable = stackalloc bool[count];

        var killLeft = FromDecimal(map.KillBounds.Left) + 2;
        var killRight = FromDecimal(map.KillBounds.Right) - 2;
        var killBottom = FromDecimal(map.KillBounds.Bottom) + 2;
        var killTop = FromDecimal(map.KillBounds.Top) - 2;

        for (int i = 0; i < count; i++)
        {
            var b = map.Collision[i];
            left[i] = Max(FromDecimal(b.X - b.Width / 2), killLeft);
            right[i] = Min(FromDecimal(b.X + b.Width / 2), killRight);
            top[i] = FromDecimal(b.Y + b.Height / 2);
            bottom[i] = FromDecimal(b.Y - b.Height / 2);
            oneWay[i] = b.OneWay;
            usable[i] =
                right[i] - left[i] >= 2
                && top[i] > killBottom
                && top[i] < killTop
                && (
                    IsTopExposed(map, (left[i] + right[i]) / 2, top[i])
                    || IsTopExposed(map, left[i] + 1, top[i])
                    || IsTopExposed(map, right[i] - 1, top[i])
                );
        }

        int startNode = FindNearestNode(from, count, left, right, top, usable);
        int goalNode = FindNearestNode(goal, count, left, right, top, usable);
        if (startNode < 0 || goalNode < 0 || startNode == goalNode)
        {
            return false;
        }

        // Direct unblocked line between nodes doesn't need graph redirection.
        if (
            Abs(goal.Y - from.Y) <= 5
            && !HasWallAhead(
                map,
                from.X,
                from.Y,
                goal.X >= from.X ? 1 : -1,
                Abs(goal.X - from.X),
                out _
            )
            && !IsOverAbyss(map, (from.X + goal.X) / 2, Min(from.Y, goal.Y))
        )
        {
            return false;
        }

        Span<Fixed> dist = stackalloc Fixed[count];
        Span<int> prev = stackalloc int[count];
        Span<bool> visited = stackalloc bool[count];
        for (int i = 0; i < count; i++)
        {
            dist[i] = 1_000_000;
            prev[i] = -1;
        }

        dist[startNode] = 0;
        for (int iter = 0; iter < count; iter++)
        {
            int u = -1;
            Fixed bestD = 1_000_000;
            for (int i = 0; i < count; i++)
            {
                if (!visited[i] && dist[i] < bestD)
                {
                    bestD = dist[i];
                    u = i;
                }
            }

            if (u < 0 || u == goalNode)
            {
                break;
            }

            visited[u] = true;
            for (int v = 0; v < count; v++)
            {
                if (u == v || !usable[v])
                {
                    continue;
                }

                Fixed hGap =
                    right[u] < left[v] ? left[v] - right[u]
                    : right[v] < left[u] ? left[u] - right[v]
                    : Fixed.Zero;
                Fixed dy = top[v] - top[u];

                // Physically reachable limits for a single jump (JumpVel 40,
                // Gravity 200, gravity grace 0.25s): ~11 units at full run
                // speed on flat ground, ~5.4 units of height. Anything past
                // these values is a fall, not a route.
                bool reachable =
                    (dy <= Four && hGap <= Six)
                    || (dy > Four && dy <= Five && hGap <= Three)
                    || (dy < -One && hGap <= Six + TwoPointFive + TwoPointFive);
                if (!reachable)
                {
                    continue;
                }

                // Takeoff and landing anchors stay clear of both rims so a
                // full-speed approach or landing cannot slide off the edge.
                var uAnchor = Clamp(from.X, left[u] + TwoPointFive, right[u] - TwoPointFive);
                var vAnchor = Clamp(uAnchor, left[v] + TwoPointFive, right[v] - TwoPointFive);
                Fixed edgeCost = Abs(vAnchor - uAnchor) + Abs(dy) + (dy > Five ? 8 : 0) + 2;
                if (dist[u] + edgeCost < dist[v])
                {
                    dist[v] = dist[u] + edgeCost;
                    prev[v] = u;
                }
            }
        }

        if (prev[goalNode] < 0)
        {
            return false;
        }

        int next = goalNode;
        while (prev[next] >= 0 && prev[next] != startNode)
        {
            next = prev[next];
        }

        Fixed targetX = Clamp(from.X, left[next] + TwoPointFive, right[next] - TwoPointFive);
        targetX = Clamp(targetX, left[startNode] - Four, right[startNode] + Four);
        waypoint = new FixedVector(targetX, top[next]);
        return true;
    }

    private static int FindNearestNode(
        FixedVector pos,
        int count,
        Span<Fixed> left,
        Span<Fixed> right,
        Span<Fixed> top,
        Span<bool> usable
    )
    {
        int best = -1;
        Fixed bestScore = 1_000_000;
        for (int i = 0; i < count; i++)
        {
            if (!usable[i])
            {
                continue;
            }

            var cx = Clamp(pos.X, left[i], right[i]);
            var score = Abs(cx - pos.X) + Abs(top[i] - pos.Y) * 2;
            if (pos.X >= left[i] && pos.X <= right[i] && Abs(pos.Y - top[i]) <= 1)
            {
                return i;
            }

            if (best < 0 || score < bestScore)
            {
                best = i;
                bestScore = score;
            }
        }

        return best;
    }

    private static PlayerState? FindBestTarget(World world, PlayerState player, out Fixed bestDistanceSquared)
    {
        PlayerState? best = null;
        bestDistanceSquared = 1_000_000;
        Fixed bestScore = -1_000_000;
        var slot = player.Slot;

        foreach (var other in world.Players)
        {
            if (
                other == player
                || !other.Alive
                || world.Match.Players[other.Slot].Participation != Participation.Active
                || (world.Rules.UsesTeams && other.Team == player.Team)
            )
            {
                continue;
            }

            var distSq = (other.Position - player.Position).LengthSquared;
            var dist = Fixed.Sqrt(distSq);
            Fixed score = -dist * 4;

            score += other.HitsTaken * 22;
            if (other.HasFly)
            {
                score += 35;
            }

            if (other.Mode == CharacterMode.Bouncing)
            {
                score += 28;
            }
            else if (other.Mode == CharacterMode.Attacking && other.AttackPhase == AttackPhase.Recovering)
            {
                score += 25;
            }
            else if (
                other.Mode == CharacterMode.Tongue
                && other.TonguePhase is TonguePhase.Stunned or TonguePhase.Burping
            )
            {
                score += 40;
            }

            if (IsOverAbyss(world.Map, other.X, other.Y))
            {
                score += 20;
            }

            uint tie = (uint)((world.TickNumber / 64 + slot * 31 + other.Slot * 17) & 7);
            score += (int)tie;

            if (best == null || score > bestScore)
            {
                best = other;
                bestScore = score;
                bestDistanceSquared = distSq;
            }
        }

        return best;
    }

    private static bool TryBestBatAim(
        World world,
        PlayerState player,
        PlayerState? primaryTarget,
        FixedVector myCenter,
        int predictionTicks,
        out sbyte bestX,
        out sbyte bestY,
        out int bestScore,
        out bool hitsFly,
        out bool parriedTongue
    )
    {
        bestX = (sbyte)player.Facing;
        bestY = 0;
        bestScore = 0;
        hitsFly = false;
        parriedTongue = false;

        // VeryEasy only ever sees the target where it stands right now, so
        // its aim tie-break must use the CURRENT centers — never a forecast.
        // Without this the generic knockback/height bonuses make an
        // equal-height point-blank target prefer diagonal-up swings, and the
        // first-encountered direction flips with facing: the bot locks into
        // a whiffing charge instead of swinging straight at the foe.
        bool veryEasy = IsVeryEasy(world);
        bool veryEasyAim = veryEasy && primaryTarget != null;
        Fixed bestVeryEasyDistSq = 1_000_000;

        var tuning = world.Tuning;
        var charge = Clamp(player.AttackCharge / tuning.AttackChargeTime, 0, 1);
        var range = tuning.AttackRange + (charge > ZeroPointFive ? charge : Fixed.Zero);
        var map = world.Map;
        var stageMid = (FromDecimal(map.KillBounds.Left) + FromDecimal(map.KillBounds.Right)) / 2;
        var directions = player.OnGround ? GroundDirections : AirDirections;
        var predictionTime = World.TickDuration * predictionTicks;

        foreach (var (ax, ay) in directions)
        {
            var dir = new FixedVector(ax, ay).Normalized;
            var radius = ay < 0 ? OnePointSevenFive : OnePointTwoFive;
            var end = myCenter + dir * range;
            int score = 0;
            bool hitFlyHere = false;
            bool parryHere = false;

            foreach (var other in world.Players)
            {
                if (
                    other == player
                    || !other.Alive
                    || world.Match.Players[other.Slot].Participation != Participation.Active
                    || (world.Rules.UsesTeams && other.Team == player.Team)
                )
                {
                    continue;
                }

                var otherPos = PredictBallisticStep(world, other, predictionTicks);
                var left = otherPos.X - 1;
                var right = otherPos.X + 1;
                var bottom = otherPos.Y;
                var top = otherPos.Y + 2;

                bool touchesBody = CapsuleTouchesBox(myCenter, end, radius, left, bottom, right, top);
                bool touchesTongue = false;
                if (
                    !touchesBody
                    && world.Rules.Modifiers.TongueParry
                    && other.Mode == CharacterMode.Tongue
                    && other.TonguePhase is not (TonguePhase.Stunned or TonguePhase.Burping or TonguePhase.Charging)
                    && other.TongueDistance > 0
                )
                {
                    var combined = radius + TongueRadius;
                    touchesTongue =
                        SegmentDistanceSquared(myCenter, end, other.TongueOrigin, other.TongueTip)
                        <= combined * combined;
                }

                if (!touchesBody && !touchesTongue)
                {
                    continue;
                }

                score += 100 + other.HitsTaken * 35;
                if (other == primaryTarget)
                {
                    score += 15;
                }

                if (other.HasFly)
                {
                    score += 80;
                }

                if (other.Mode == CharacterMode.Attacking && other.AttackPhase == AttackPhase.Charging)
                {
                    // VeryEasy only sees where the target stands now; it does
                    // not value interrupting a charge it never read.
                    score += IsVeryEasy(world) ? 0 : 55;
                }

                if (touchesTongue && !veryEasy)
                {
                    score += 150;
                    parryHere = true;
                }

                bool overAbyss = IsOverAbyss(map, otherPos.X, otherPos.Y);
                if (ay < 0 && (overAbyss || other.OnGround))
                {
                    score += overAbyss ? 110 : 35;
                }
                else if (ay < 0 && !overAbyss)
                {
                    score += 15;
                }

                if (ax != 0 && (otherPos.X >= stageMid ? ax > 0 : ax < 0))
                {
                    score += 45;
                }

                if (ay > 0 && !HasCeilingAbove(map, otherPos.X, otherPos.Y, 10))
                {
                    score += 25;
                }

                if (
                    ax != 0
                    && world.CurrentCollisionMap.Raycast(
                        otherPos + new FixedVector(0, 1),
                        true,
                        ax * 6,
                        false,
                        out _
                    )
                )
                {
                    score -= 20;
                }
            }

            if (
                !world.Rules.Lobby
                && world.Rules.Modifiers.FlyEnabled
                && world.Rules.Modifiers.FlyTumble
                && world.Fly.Active
                && world.Fly.Phase == FlyPhase.Flying
            )
            {
                var flyPos = world.Fly.Position + new FixedVector(world.Fly.VX, world.Fly.VY) * predictionTime;
                var flyRadius = radius + FlyState.Radius;
                if (PointSegmentDistanceSquared(flyPos, myCenter, end) <= flyRadius * flyRadius)
                {
                    score += world.Rules.Modifiers.FlyExplode ? 170 : 60;
                    hitFlyHere = true;
                }
            }

            if (veryEasyAim)
            {
                // Present-tense aim only: among swings that touch the foe
                // right now, pick the one whose capsule passes closest to
                // the primary target's CURRENT center. No lead, no bonus
                // chasing — an equal-height point-blank foe gets swung at
                // straight instead of diagonal-up.
                if (score > 0)
                {
                    var distSq = PointSegmentDistanceSquared(primaryTarget!.Center, myCenter, end);
                    if (distSq < bestVeryEasyDistSq)
                    {
                        bestVeryEasyDistSq = distSq;
                        bestScore = score;
                        bestX = ax;
                        bestY = ay;
                        hitsFly = hitFlyHere;
                        parriedTongue = parryHere;
                    }
                }
            }
            else if (score > bestScore)
            {
                bestScore = score;
                bestX = ax;
                bestY = ay;
                hitsFly = hitFlyHere;
                parriedTongue = parryHere;
            }
        }

        return bestScore > 0;
    }

    private static bool TryAimPointWithBat(
        World world,
        PlayerState player,
        FixedVector myCenter,
        FixedVector point,
        Fixed pointRadius,
        out sbyte bestX,
        out sbyte bestY
    )
    {
        bestX = (sbyte)player.Facing;
        bestY = 0;
        var charge = Clamp(player.AttackCharge / world.Tuning.AttackChargeTime, 0, 1);
        var range = world.Tuning.AttackRange + (charge > ZeroPointFive ? charge : Fixed.Zero);
        Fixed bestDistSq = 1_000_000;
        bool found = false;
        var directions = player.OnGround ? GroundDirections : AirDirections;

        foreach (var (ax, ay) in directions)
        {
            var radius = ay < 0 ? OnePointSevenFive : OnePointTwoFive;
            var combined = radius + pointRadius;
            var end = myCenter + new FixedVector(ax, ay).Normalized * range;
            var d2 = PointSegmentDistanceSquared(point, myCenter, end);
            if (d2 <= combined * combined && (!found || d2 < bestDistSq))
            {
                found = true;
                bestDistSq = d2;
                bestX = ax;
                bestY = ay;
            }
        }

        return found;
    }

    private static bool TryFindEnemyTongue(
        World world,
        PlayerState player,
        PlayerState target,
        out sbyte aimX,
        out sbyte aimY,
        out Fixed hitDist
    )
    {
        var dist = Fixed.Sqrt((target.Center - player.TongueOrigin).LengthSquared);
        var travelTime = world.Tuning.TongueDelay + dist / world.Tuning.TongueSpeed;
        int travelTicks = Math.Clamp((int)(travelTime.Raw / World.TickDuration.Raw), 1, 25);
        // VeryEasy aims at the target's current center instead of leading
        // it — a moving target simply walks out of the tongue. Easy DOES
        // lead, but badly: only ~60% of the travel time, capped at 8 ticks,
        // with a tighter 1.2u hitbox, so a strafing foe slips it far more
        // often than Medium's full-travel read (Medium+ use 1.4u).
        int leadTicks;
        Fixed hitRadius;
        if (IsVeryEasy(world))
        {
            leadTicks = 0;
            hitRadius = FromDecimal(1.2m);
        }
        else if (world.EffectiveBotDifficulty == BotDifficulty.Easy)
        {
            leadTicks = Math.Min(8, (int)(travelTicks * 0.6));
            hitRadius = FromDecimal(1.2m);
        }
        else
        {
            leadTicks = travelTicks;
            hitRadius = FromDecimal(1.4m);
        }

        var predCenter =
            leadTicks > 0
                ? PredictBallisticStep(world, target, leadTicks) + new FixedVector(0, 1)
                : target.Center;
        // Hard/Insane lead with all 8 directions even from the ground when
        // the target is airborne, hitting diagonals that the 5-direction
        // ground set cannot express.
        bool allowAllDirections =
            world.EffectiveBotDifficulty is BotDifficulty.Hard or BotDifficulty.Insane
            && !target.OnGround;
        return TryAimTongueAtPoint(
            world,
            player,
            predCenter,
            hitRadius,
            true,
            allowAllDirections,
            out aimX,
            out aimY,
            out hitDist
        );
    }

    private static bool TryFindFlyTongue(
        World world,
        PlayerState player,
        out sbyte aimX,
        out sbyte aimY,
        out Fixed hitDist
    )
    {
        var fly = world.Fly;
        var dist = Fixed.Sqrt((fly.Position - player.TongueOrigin).LengthSquared);
        var travelTime = world.Tuning.TongueDelay + dist / world.Tuning.TongueSpeed;
        // VeryEasy never leads the fly either: it snipes where the fly IS.
        // Easy leads a quarter of the travel time (badly), Medium+ up to 0.25s.
        Fixed leadTime = IsVeryEasy(world)
            ? Fixed.Zero
            : world.EffectiveBotDifficulty == BotDifficulty.Easy
                ? Fixed.Min(travelTime, ZeroPointTwoFive) * ZeroPointTwoFive
                : Fixed.Min(travelTime, ZeroPointTwoFive);
        var predPos = fly.Position + new FixedVector(fly.VX, fly.VY) * leadTime;
        return TryAimTongueAtPoint(
            world,
            player,
            predPos,
            FlyHitboxHalf + TongueRadius - ZeroPointOne,
            false,
            out aimX,
            out aimY,
            out hitDist
        );
    }

    private static bool TryAimTongueAtPoint(
        World world,
        PlayerState player,
        FixedVector point,
        Fixed hitRadius,
        bool enforceMinDist,
        out sbyte aimX,
        out sbyte aimY,
        out Fixed hitDist
    ) => TryAimTongueAtPoint(world, player, point, hitRadius, enforceMinDist, false, out aimX, out aimY, out hitDist);

    private static bool TryAimTongueAtPoint(
        World world,
        PlayerState player,
        FixedVector point,
        Fixed hitRadius,
        bool enforceMinDist,
        bool allowAllDirections,
        out sbyte aimX,
        out sbyte aimY,
        out Fixed hitDist
    )
    {
        aimX = 0;
        aimY = 0;
        hitDist = 0;
        var maxRange = world.Tuning.TongueRange * (world.Rules.Modifiers.ChargeTongues ? TwoPointFive : Fixed.One);
        var minDist = enforceMinDist ? world.Tuning.MinimumTongueDistance + ZeroPointTwo : Fixed.Zero;
        var origin = player.TongueOrigin;
        var r2 = hitRadius * hitRadius;
        Fixed bestPerpSq = r2 + 1;
        bool found = false;
        var directions = allowAllDirections || !player.OnGround ? AirDirections : GroundDirections;

        foreach (var (cx, cy) in directions)
        {
            var dir = new FixedVector(cx, cy).Normalized;
            var proj = FixedVector.Dot(point - origin, dir);
            if (proj <= minDist || proj > maxRange)
            {
                continue;
            }

            var end = origin + dir * proj;
            var perpSq = PointSegmentDistanceSquared(point, origin, end);
            if (perpSq > r2 || (found && perpSq >= bestPerpSq))
            {
                continue;
            }

            if (world.CurrentCollisionMap.SweepTongue(origin, end, cy < 0, out _))
            {
                continue;
            }

            found = true;
            bestPerpSq = perpSq;
            aimX = cx;
            aimY = cy;
            hitDist = proj;
        }

        return found;
    }

    private static bool TryFindRecoveryTongue(
        World world,
        PlayerState player,
        Fixed safeX,
        Fixed safeY,
        out sbyte aimX,
        out sbyte aimY
    ) => TryFindRecoveryTongueFrom(world, player.Position, safeX, safeY, out aimX, out aimY, out _);

    private static bool TryFindRecoveryTongue(
        World world,
        PlayerState player,
        Fixed safeX,
        Fixed safeY,
        out sbyte aimX,
        out sbyte aimY,
        out Fixed latchDist
    ) => TryFindRecoveryTongueFrom(world, player.Position, safeX, safeY, out aimX, out aimY, out latchDist);

    private static bool TryFindRecoveryTongueFrom(
        World world,
        FixedVector playerPos,
        Fixed safeX,
        Fixed safeY,
        out sbyte aimX,
        out sbyte aimY,
        out Fixed latchDist
    )
    {
        aimX = 0;
        aimY = 1;
        latchDist = 0;
        var maxRange = world.Tuning.TongueRange * (world.Rules.Modifiers.ChargeTongues ? 3 : 1);
        var minDist = world.Tuning.MinimumTongueDistance + ZeroPointTwo;
        var origin = new FixedVector(playerPos.X, playerPos.Y + OnePointFive);
        Fixed bestScore = -1_000_000;
        bool found = false;

        foreach (var (cx, cy) in RecoveryTongueDirections)
        {
            var dir = new FixedVector(cx, cy).Normalized;
            var end = origin + dir * maxRange;
            if (!world.CurrentCollisionMap.SweepTongue(origin, end, false, out var fraction))
            {
                continue;
            }

            var dist = maxRange * fraction;
            if (dist <= minDist)
            {
                continue;
            }

            var latch = origin + dir * dist;
            if (
                latch.X <= FromDecimal(world.Map.KillBounds.Left) + 1
                || latch.X >= FromDecimal(world.Map.KillBounds.Right) - 1
            )
            {
                continue;
            }

            // A recovery latch must actually lift the frog back toward the
            // safe point: at or above the safe platform height (minus 1u
            // tolerance) and strictly above the tongue origin. Latching the
            // side face of the ledge it just fell from drags the frog DOWN
            // during retract and kills it -- that was the gap death loop.
            if (latch.Y < safeY - One || latch.Y <= origin.Y + ZeroPointFive)
            {
                continue;
            }

            Fixed score = (latch.Y - playerPos.Y) * 4 - Abs(latch.X - safeX) * 2;
            if (latch.Y >= safeY - 2)
            {
                score += 20;
            }

            if (dist <= world.Tuning.TongueRange)
            {
                score += 15;
            }

            if (!found || score > bestScore)
            {
                found = true;
                bestScore = score;
                aimX = cx;
                aimY = cy;
                latchDist = dist;
            }
        }

        return found;
    }

    private static bool TryFindAscentTongue(
        World world,
        PlayerState player,
        FixedVector goal,
        out sbyte aimX,
        out sbyte aimY
    )
    {
        aimX = 0;
        aimY = 1;
        var maxRange = world.Tuning.TongueRange;
        var minDist = world.Tuning.MinimumTongueDistance + ZeroPointTwo;
        var origin = player.TongueOrigin;
        Fixed bestScore = -1_000_000;
        bool found = false;

        foreach (var (cx, cy) in AscentTongueDirections)
        {
            var dir = new FixedVector(cx, cy).Normalized;
            var end = origin + dir * maxRange;
            if (!world.CurrentCollisionMap.SweepTongue(origin, end, false, out var fraction))
            {
                continue;
            }

            var dist = maxRange * fraction;
            if (dist <= minDist)
            {
                continue;
            }

            var latch = origin + dir * dist;
            if (latch.Y <= player.Y + 3)
            {
                continue;
            }

            var score = (latch.Y - player.Y) * 2 - Abs(latch.X - goal.X);
            if (!found || score > bestScore)
            {
                found = true;
                bestScore = score;
                aimX = cx;
                aimY = cy;
            }
        }

        return found;
    }

    private static bool TryGetDescent(
        MapData map,
        PlayerState player,
        FixedVector target,
        out Fixed waypoint,
        out bool dropThrough,
        out Fixed landingLeft,
        out Fixed landingRight,
        out Fixed landingTop
    )
    {
        waypoint = player.X;
        dropThrough = false;
        landingLeft = player.X;
        landingRight = player.X;
        landingTop = player.Y;
        if (target.Y >= player.Y - 2)
        {
            return false;
        }

        bool found = false;
        Fixed highestTop = FromDecimal(map.KillBounds.Bottom);
        foreach (var box in map.Collision)
        {
            var left = FromDecimal(box.X - box.Width / 2);
            var right = FromDecimal(box.X + box.Width / 2);
            var bottom = FromDecimal(box.Y - box.Height / 2);
            var top = FromDecimal(box.Y + box.Height / 2);
            if (
                top <= highestTop
                || target.Y + 2 > top
                || player.Y + 2 < bottom
                || !SegmentBox(player.Center, target + new FixedVector(0, 1), left - 1, bottom - 1, right + 1, top)
            )
            {
                continue;
            }

            if (
                box.OneWay
                && player.Y >= bottom - ZeroPointOne
                && player.Y <= top + ZeroPointOne
                && HasLanding(map, player.X, bottom - ZeroPointFive, out _)
                && HasLanding(map, player.X + player.VX * ZeroPointOneFive, bottom - ZeroPointFive, out _)
            )
            {
                found = dropThrough = true;
                highestTop = top;
                waypoint = player.X;
                continue;
            }

            Fixed? bestEdge = null;
            Fixed bestCost = 0;
            for (int side = -1; side <= 1; side += 2)
            {
                var edge = side < 0 ? left - 2 : right + 2;
                if (!HasLanding(map, edge, bottom - ZeroPointFive, out _))
                {
                    continue;
                }

                var cost = Abs(player.X - edge) + Abs(target.X - edge);
                if (bestEdge == null || cost < bestCost)
                {
                    bestEdge = edge;
                    bestCost = cost;
                }
            }

            if (bestEdge is { } destination)
            {
                found = true;
                dropThrough = false;
                highestTop = top;
                waypoint = destination;
                // Landing aim: the safe band inside this platform (2u
                // margins). The walk-off edge above stays the entry point;
                // air drift is aimed into this band instead of the rim.
                var safeLeft = left + Two;
                var safeRight = right - Two;
                landingLeft = safeLeft <= safeRight ? safeLeft : (left + right) / Two;
                landingRight = safeLeft <= safeRight ? safeRight : landingLeft;
                landingTop = top;
            }
        }

        return found;
    }

    // Projects the current ballistic fall (no input) until the frog's feet
    // cross the given top height, returning the X at that crossing. Used by
    // the descent steering to aim the landing into the safe band of the
    // target platform instead of sailing over a narrow one. Returns false
    // if the fall does not reach that height within a generous horizon
    // (e.g. still rising toward a higher goal, or caught mid-bounce).
    private static bool ProjectedLandingX(
        World world,
        PlayerState player,
        Fixed landingTop,
        out Fixed projectedX
    )
    {
        projectedX = player.X;
        if (player.OnGround || player.VY > ZeroPointTwo)
        {
            return false;
        }

        var pos = player.Position;
        var vel = player.Velocity;
        var terrain = world.CurrentCollisionMap;
        var dt = World.TickDuration;
        int hitstop = player.HitstopTicks;
        Fixed hitstopScale = player.HitstopScale;
        Fixed timeSinceHit = player.TimeSinceHit;
        Fixed restore = player.BounceGravityRestore;
        bool bouncing =
            player.Mode == CharacterMode.Bouncing
            || (player.Mode == CharacterMode.Tongue && player.WasBouncingBeforeTongue);
        bool oneWay = !(player.Mode == CharacterMode.Bouncing && player.WasHitDownwards);
        var tuning = world.Tuning;
        var prevY = pos.Y;

        for (int t = 0; t < 120; t++)
        {
            var localDt = dt;
            if (hitstop > 0)
            {
                hitstop--;
                localDt *= hitstopScale;
            }
            else
            {
                hitstopScale = 1;
            }

            if (localDt == Fixed.Zero)
            {
                continue;
            }

            if (bouncing)
            {
                timeSinceHit += localDt;
                Fixed g;
                if (timeSinceHit <= tuning.BounceGravityRestoreDelay)
                {
                    g = tuning.BounceGravityMin;
                }
                else
                {
                    restore += localDt;
                    g = Lerp(
                        tuning.BounceGravityMin,
                        tuning.BounceGravityMax,
                        restore / tuning.BounceGravityRestoreTime
                    );
                }

                if (vel.Y > tuning.MaxFallSpeed)
                {
                    vel = new(vel.X, vel.Y - g * localDt);
                }
            }
            else
            {
                vel = new(vel.X, Max(vel.Y - tuning.Gravity * localDt, tuning.MaxFallSpeed));
            }

            var delta = vel * localDt;
            if (terrain.SweepBody(pos, delta, oneWay, out var contact))
            {
                pos += delta * contact.Fraction;
                if (contact.Normal.Y != Fixed.Zero)
                {
                    if (prevY > landingTop && pos.Y <= landingTop)
                    {
                        projectedX = pos.X;
                        return true;
                    }

                    if (contact.Normal.Y > 0)
                    {
                        vel = bouncing ? new(vel.X, -vel.Y * ZeroPointFive) : new(vel.X, 0);
                    }
                    else
                    {
                        vel = bouncing ? new(vel.X, -vel.Y) : new(vel.X, 0);
                    }
                }
                else
                {
                    pos = new(contact.Surface, pos.Y);
                    vel = bouncing ? new(-vel.X, vel.Y) : new(0, vel.Y);
                }
            }
            else
            {
                pos += delta;
            }

            if (prevY > landingTop && pos.Y <= landingTop)
            {
                projectedX = pos.X;
                return true;
            }

            prevY = pos.Y;
        }

        return false;
    }

    private static bool TryGetAscentWaypoint(MapData map, PlayerState player, FixedVector goal, out Fixed waypoint)
    {
        waypoint = player.X;
        if (goal.Y <= player.Y + OnePointFive)
        {
            return false;
        }

        bool found = false;
        Fixed lowestBlockingBottom = FromDecimal(map.KillBounds.Top);
        foreach (var box in map.Collision)
        {
            if (box.OneWay)
            {
                continue;
            }

            var left = FromDecimal(box.X - box.Width / 2);
            var right = FromDecimal(box.X + box.Width / 2);
            var bottom = FromDecimal(box.Y - box.Height / 2);
            var top = FromDecimal(box.Y + box.Height / 2);
            if (
                bottom >= lowestBlockingBottom
                || bottom < player.Y + OnePointFive
                || top > goal.Y + 2
                || !SegmentBox(player.Center, goal + new FixedVector(0, 1), left - 1, bottom - 1, right + 1, top)
            )
            {
                continue;
            }

            Fixed? bestEdge = null;
            Fixed bestCost = 0;
            for (int side = -1; side <= 1; side += 2)
            {
                var edge = side < 0 ? left - 2 : right + 2;
                if (
                    edge <= FromDecimal(map.KillBounds.Left) + 2
                    || edge >= FromDecimal(map.KillBounds.Right) - 2
                    || !HasLanding(map, edge, player.Y + 1, out _)
                )
                {
                    continue;
                }

                var cost = Abs(player.X - edge) + Abs(goal.X - edge);
                if (bestEdge == null || cost < bestCost)
                {
                    bestEdge = edge;
                    bestCost = cost;
                }
            }

            if (bestEdge is { } destination)
            {
                found = true;
                lowestBlockingBottom = bottom;
                waypoint = destination;
            }
        }

        return found;
    }

    // A gap jump is only trusted when a landing exists inside the real
    // single-jump reach (~9 units at full speed, lowered targets a bit
    // farther) AND both the near rim and the far landing have room: the
    // landing probe must sit at least ~2.5 units inside the far platform
    // so momentum does not carry the bot off the other side.
    private static bool CanJumpAcrossGap(MapData map, PlayerState player, int dir, FixedVector goal)
    {
        if (!player.OnGround || dir == 0 || (goal.X - player.X) * dir <= 0)
        {
            return false;
        }

        var killLeft = FromDecimal(map.KillBounds.Left);
        var killRight = FromDecimal(map.KillBounds.Right);
        var killBottom = FromDecimal(map.KillBounds.Bottom);

        for (int step = 3; step <= 9; step += 2)
        {
            var probeX = player.X + dir * step;
            if (probeX <= killLeft + 2 || probeX >= killRight - 2)
            {
                return false;
            }

            foreach (var box in map.Collision)
            {
                var left = FromDecimal(box.X - box.Width / 2);
                var right = FromDecimal(box.X + box.Width / 2);
                var top = FromDecimal(box.Y + box.Height / 2);
                var rise = top - player.Y;
                var reach = rise < -One ? Six + TwoPointFive + TwoPointFive : (Fixed)9;
                if (
                    dir * step > reach
                    || probeX < left + TwoPointFive
                    || probeX > right - TwoPointFive
                    || top <= killBottom + 2
                    || rise > Five
                    || rise < -(TwoPointFive + TwoPointFive + OnePointFive)
                    || !IsTopExposed(map, probeX, top)
                )
                {
                    continue;
                }

                // The landing must also be solid a little further along, or
                // the bot would land on the rim and slide off.
                if (HasLanding(map, probeX + dir * TwoPointFive, top + ZeroPointOne, out _))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool FindNearestSafePlatformPoint(
        MapData map,
        Fixed fromX,
        Fixed fromY,
        Fixed vx,
        out Fixed safeX,
        out Fixed safeY
    )
    {
        safeX = 0;
        safeY = 0;
        var killLeft = FromDecimal(map.KillBounds.Left) + 2;
        var killRight = FromDecimal(map.KillBounds.Right) - 2;
        var killBottom = FromDecimal(map.KillBounds.Bottom) + 2;
        var killTop = FromDecimal(map.KillBounds.Top) - 2;
        var projectedX = fromX + vx * ZeroPointTwo;
        Fixed bestScore = 1_000_000;
        bool found = false;

        foreach (var box in map.Collision)
        {
            var left = Max(FromDecimal(box.X - box.Width / 2) + 1, killLeft);
            var right = Min(FromDecimal(box.X + box.Width / 2) - 1, killRight);
            var top = FromDecimal(box.Y + box.Height / 2);
            if (right - left < 1 || top <= killBottom || top >= killTop)
            {
                continue;
            }

            var candX = Clamp(projectedX, left, right);
            if (!IsTopExposed(map, candX, top))
            {
                if (IsTopExposed(map, left, top))
                {
                    candX = left;
                }
                else if (IsTopExposed(map, right, top))
                {
                    candX = right;
                }
                else
                {
                    continue;
                }
            }

            var vertPenalty = top > fromY + 5 ? (top - fromY - 5) * 3 : ZeroPointZeroFive * Abs(top - fromY);
            var score = Abs(candX - fromX) + vertPenalty + (box.OneWay ? 2 : 0);
            if (!found || score < bestScore)
            {
                found = true;
                bestScore = score;
                safeX = candX;
                safeY = top;
            }
        }

        return found;
    }

    private static bool IsTopExposed(MapData map, Fixed x, Fixed top)
    {
        foreach (var box in map.Collision)
        {
            if (box.OneWay)
            {
                continue;
            }

            var left = FromDecimal(box.X - box.Width / 2);
            var right = FromDecimal(box.X + box.Width / 2);
            var bottom = FromDecimal(box.Y - box.Height / 2);
            var boxTop = FromDecimal(box.Y + box.Height / 2);
            if (x >= left && x <= right && bottom <= top + OnePointFive && boxTop > top + ZeroPointOne)
            {
                return false;
            }
        }

        return true;
    }

    private static bool HasCeilingAbove(MapData map, Fixed x, Fixed y, Fixed height)
    {
        foreach (var box in map.Collision)
        {
            if (box.OneWay)
            {
                continue;
            }

            var left = FromDecimal(box.X - box.Width / 2);
            var right = FromDecimal(box.X + box.Width / 2);
            var bottom = FromDecimal(box.Y - box.Height / 2);
            var top = FromDecimal(box.Y + box.Height / 2);
            if (x + ZeroPointEight >= left && x - ZeroPointEight <= right && bottom <= y + 2 + height && top > y + 2)
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasWallAhead(MapData map, Fixed x, Fixed y, int dir, Fixed lookDist, out Fixed wallTop)
    {
        wallTop = 0;
        bool hit = false;
        var minX = dir > 0 ? x : x - lookDist;
        var maxX = dir > 0 ? x + lookDist : x;
        foreach (var box in map.Collision)
        {
            if (box.OneWay)
            {
                continue;
            }

            var left = FromDecimal(box.X - box.Width / 2);
            var right = FromDecimal(box.X + box.Width / 2);
            var bottom = FromDecimal(box.Y - box.Height / 2);
            var top = FromDecimal(box.Y + box.Height / 2);
            if (right >= minX && left <= maxX && bottom <= y + OnePointFive && top > y + ZeroPointTwo)
            {
                if (!hit || top > wallTop)
                {
                    wallTop = top;
                    hit = true;
                }
            }
        }

        return hit;
    }

    private static bool IsOverAbyss(MapData map, Fixed x, Fixed y) => !HasLanding(map, x, y + ZeroPointOne, out _);

    private static bool HasLanding(MapData map, Fixed x, Fixed below, out Fixed landingTop)
    {
        landingTop = 0;
        if (x <= FromDecimal(map.KillBounds.Left) + 2 || x >= FromDecimal(map.KillBounds.Right) - 2)
        {
            return false;
        }

        bool found = false;
        foreach (var box in map.Collision)
        {
            var top = FromDecimal(box.Y + box.Height / 2);
            if (
                top <= below
                && top > FromDecimal(map.KillBounds.Bottom) + 2
                && x >= FromDecimal(box.X - box.Width / 2) + ZeroPointFive
                && x <= FromDecimal(box.X + box.Width / 2) - ZeroPointFive
                && IsTopExposed(map, x, top)
                && (!found || top > landingTop)
            )
            {
                landingTop = top;
                found = true;
            }
        }

        return found;
    }

    private static bool HasClearAttack(MapData map, FixedVector from, FixedVector to)
    {
        foreach (var box in map.Collision)
        {
            if (
                !box.OneWay
                && SegmentBox(
                    from,
                    to,
                    FromDecimal(box.X - box.Width / 2),
                    FromDecimal(box.Y - box.Height / 2),
                    FromDecimal(box.X + box.Width / 2),
                    FromDecimal(box.Y + box.Height / 2)
                )
            )
            {
                return false;
            }
        }

        return true;
    }

    private static bool CapsuleTouchesBox(
        FixedVector a,
        FixedVector b,
        Fixed radius,
        Fixed left,
        Fixed bottom,
        Fixed right,
        Fixed top
    )
    {
        if (
            SegmentBox(a, b, left, bottom, right, top)
            || CircleTouchesBox(a, radius, left, bottom, right, top)
            || CircleTouchesBox(b, radius, left, bottom, right, top)
        )
        {
            return true;
        }

        var r2 = radius * radius;
        return PointSegmentDistanceSquared(new(left, bottom), a, b) <= r2
            || PointSegmentDistanceSquared(new(left, top), a, b) <= r2
            || PointSegmentDistanceSquared(new(right, bottom), a, b) <= r2
            || PointSegmentDistanceSquared(new(right, top), a, b) <= r2;
    }
}
