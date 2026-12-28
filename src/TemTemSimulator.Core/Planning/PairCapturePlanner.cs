namespace TemTemSimulator.Core;

internal sealed class PairCapturePlanner(PlannerSettings settings, SoloPlanner solo)
{
    private const string NoSafeAttack = "No attack is safe enough, so try to capture now.";

    public IReadOnlyList<TurnAction> PlanOne(AllyPair allies, Enemy enemy)
    {
        var target = enemy.Creature;
        if (IsWeakened(target))
        {
            return ThrowAtWeakened(allies, enemy);
        }

        var strongest = MoveSearch.Run(allies.Both, singleTargetOnly: false, target)
            .Where(option => option.IsSafe(settings.SurvivalLimit))
            .MaxBy(option => option.Damage);
        return strongest is null
            ? allies.ThrowAt(target, enemy.Device, NoSafeAttack)
            : allies.Attack(strongest, Explain.SafeAttack(strongest));
    }

    public IReadOnlyList<TurnAction> PlanOneOfTwo(AllyPair allies, Enemy enemy)
    {
        var target = enemy.Creature;
        if (IsWeakened(target))
        {
            return ThrowAtWeakened(allies, enemy);
        }

        var safest = MoveSearch.Run(allies.Both, singleTargetOnly: true, target)
            .Where(option => option.IsSafe(settings.SurvivalLimit))
            .OrderByDescending(option => option.SurvivalChance)
            .ThenByDescending(option => option.Damage)
            .ToList();
        return SingleOrCombined(allies, safest) ?? allies.ThrowAt(target, enemy.Device, NoSafeAttack);
    }

    public IReadOnlyList<TurnAction> PlanBoth(AllyPair allies, Enemy first, Enemy second)
    {
        Enemy[] enemies = [first, second];
        var device = enemies.Max(enemy => enemy.Device);
        if (enemies.Any(enemy => IsWeakened(enemy.Creature)))
        {
            var byHealth = enemies.OrderBy(enemy => enemy.Creature.HealthFraction).ToList();
            return CaptureWeaker(allies, byHealth[0].Creature, byHealth[1], device);
        }

        var byImportance = enemies
            .OrderByDescending(enemy => enemy.Device)
            .ThenBy(enemy => enemy.Creature.HealthFraction)
            .ToList();
        return WeakenBoth(allies, byImportance[0].Creature, byImportance[1].Creature, device);
    }

    private IReadOnlyList<TurnAction> WeakenBoth(
        AllyPair allies, Creature main, Creature other, CaptureDevice device)
    {
        var safe = MoveSearch.Run(allies.Both, singleTargetOnly: false, main, other)
            .Where(option => option.IsSafe(settings.SurvivalLimit))
            .ToList();
        var spread = safe
            .Where(option => option.OtherDefender is not null)
            .MaxBy(option => option.DamageFraction + option.OtherDamageFraction);
        if (spread is not null)
        {
            return allies.Attack(spread, Explain.SafeAttack(spread));
        }

        var strongestSingleFirst = safe
            .OrderBy(option => option.Partner is not null)
            .ThenByDescending(option => option.Partner is null ? option.Damage : 0)
            .ToList();
        return SingleOrCombined(allies, strongestSingleFirst) ?? allies.ThrowAt(main, device, NoSafeAttack);
    }

    // Uses the first single attack if it removes at least half of the target's health, otherwise the
    // first combined attack. Returns null when there is no single attack.
    private static IReadOnlyList<TurnAction>? SingleOrCombined(AllyPair allies, IReadOnlyList<MoveOption> options)
    {
        var single = options.FirstOrDefault(option => option.Partner is null);
        if (single is null)
        {
            return null;
        }

        bool singleIsEnough = single.Damage >= single.Defender.CurrentHealth / 2;
        var combined = options.FirstOrDefault(option => option.Partner is not null);
        var chosen = singleIsEnough || combined is null ? single : combined;
        return allies.Attack(chosen, Explain.SafeAttack(chosen));
    }

    private IReadOnlyList<TurnAction> CaptureWeaker(
        AllyPair allies, Creature weaker, Enemy healthier, CaptureDevice device)
    {
        double odds = CaptureCalculator.Chance(weaker, device);
        double otherOdds = CaptureCalculator.Chance(healthier.Creature, device);

        if (odds > settings.GoodOddsOnBoth && otherOdds > settings.GoodOddsOnBoth)
        {
            return allies.ThrowAt(weaker, device, $"Capture odds are good on both; start with {weaker.Name} ({odds:P0}).");
        }

        if (odds >= settings.NearCertainOdds)
        {
            return ThrowOnceAndWeakenOther(allies, weaker, healthier, device, odds);
        }

        return odds >= settings.DoubleThrowOdds
            ? allies.ThrowAt(weaker, device, $"One throw has {odds:P0} odds, so throw two.")
            : InflictStatuses(allies, weaker, healthier.Creature, device, odds);
    }

    private IReadOnlyList<TurnAction> ThrowOnceAndWeakenOther(
        AllyPair allies, Creature weaker, Enemy healthier, CaptureDevice device, double odds)
    {
        string throwReason = $"One throw is enough at {odds:P0} odds.";
        var attack = MoveSearch.Run(allies.Both, singleTargetOnly: true, healthier.Creature)
            .Where(option => option.Partner is null && option.IsSafe(settings.SurvivalLimit))
            .MaxBy(option => option.Damage);
        if (attack is null)
        {
            return
            [
                new ThrowDevice(allies.First, device, weaker, throwReason),
                solo.Plan(allies.Second, healthier),
            ];
        }

        return
        [
            new UseMove(attack.Attacker, attack.Move, attack.Defender, Explain.SafeAttack(attack)),
            new ThrowDevice(allies.PartnerOf(attack.Attacker), device, weaker, throwReason),
        ];
    }

    // The faster ally tries to inflict a status on the weaker enemy. The slower one adds another to the
    // same enemy, or moves on to the other enemy if the first move already inflicted two.
    private static IReadOnlyList<TurnAction> InflictStatuses(
        AllyPair allies, Creature weaker, Creature healthier, CaptureDevice device, double odds)
    {
        bool firstIsFaster = allies.First.RequireKnownStats().Speed > allies.Second.RequireKnownStats().Speed;
        var faster = firstIsFaster ? allies.First : allies.Second;
        var slower = allies.PartnerOf(faster);

        var opening = BestStatus(faster.GetUsableStatusMoves(weaker));
        bool slotsFilled = opening is not null && opening.SecondaryStatus != StatusEffect.None;
        var followUp = BestStatus(slower.GetUsableStatusMoves(slotsFilled ? healthier : null));

        return
        [
            StatusOrThrow(faster, opening, weaker),
            StatusOrThrow(slower, followUp, slotsFilled ? healthier : weaker),
        ];

        TurnAction StatusOrThrow(Creature ally, Move? move, Creature target) => move is null
            ? new ThrowDevice(ally, device, weaker, $"No useful status move is ready; capture odds are {odds:P0}.")
            : new UseMove(ally, move, target, Explain.StatusFirst(move, odds));
    }

    private static Move? BestStatus(IEnumerable<Move> moves) => moves.MaxBy(move => move.StatusCaptureMultiplier);

    private bool IsWeakened(Creature target) => target.HealthFraction < settings.CaptureHealthThreshold;

    private IReadOnlyList<TurnAction> ThrowAtWeakened(AllyPair allies, Enemy enemy) => allies.ThrowAt(
        enemy.Creature, enemy.Device, Explain.BelowThreshold(enemy.Creature, settings.CaptureHealthThreshold));
}
