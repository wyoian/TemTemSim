namespace TemTemSimulator.Core;

internal sealed class PairKnockoutPlanner(PlannerSettings settings, SoloPlanner solo)
{
    private const string NoAttackReady = "No attack is ready.";

    public IReadOnlyList<TurnAction> PlanOne(AllyPair allies, Creature target)
    {
        var best = MoveSearch.Run(allies.Both, singleTargetOnly: false, target)
            .OrderBy(option => option.SurvivalChance)
            .ThenByDescending(option => option.Priority)
            .ThenBy(option => option.Damage)
            .FirstOrDefault();
        return best is null
            ? allies.Wait(NoAttackReady)
            : allies.Attack(best, LowestSurvival(best));
    }

    public IReadOnlyList<TurnAction> PlanBoth(AllyPair allies, Enemy first, Enemy second)
    {
        var options = MoveSearch.Run(allies.Both, singleTargetOnly: false, first.Creature, second.Creature)
            .OrderBy(option => option.Partner is null)
            .ThenByDescending(option => option.TotalDamage)
            .ToList();

        if (options.Find(option => option.IsCertainDoubleKnockout) is { } knockoutOfBoth)
        {
            return allies.Attack(knockoutOfBoth, "Certain to knock out both enemies.");
        }

        if (BestCertainSingle(options) is { } single)
        {
            var remaining = single.Defender == first.Creature ? second : first;
            return FreeTeammate(allies, single, remaining);
        }

        if (BestCertainCombination(options) is { } combined)
        {
            return allies.Attack(combined, $"Only a combined attack is certain to knock out {combined.Defender.Name}.");
        }

        return options.MaxBy(option => option.TotalDamage) is { } strongest
            ? allies.Attack(strongest, "No certain knockout, so deal the most total damage.")
            : allies.Wait(NoAttackReady);
    }

    // Only target should be knocked out; the other enemy has another goal.
    public IReadOnlyList<TurnAction> PlanOneOfTwo(AllyPair allies, Creature target, Enemy other)
    {
        var options = MoveSearch.Run(allies.Both, singleTargetOnly: true, target);
        if (!options.Any(option => option.SurvivalChance < settings.PossibleKnockoutLimit))
        {
            return DealChipDamage(allies, options);
        }

        var certain = options
            .Where(option => option.IsCertainKnockout && option.Partner is null)
            .OrderByDescending(option => option.EffectiveSpeed)
            .ThenByDescending(option => option.StaminaCost)
            .FirstOrDefault();
        return certain is not null
            ? FreeTeammate(allies, certain, other)
            : CombineWithoutHarming(allies, options, other);
    }

    private static MoveOption? BestCertainSingle(IEnumerable<MoveOption> options) => options
        .Where(option => option.IsCertainKnockout && option.Partner is null)
        .OrderByDescending(option => option.TotalDamage)
        .ThenByDescending(option => option.Priority)
        .ThenBy(option => option.StaminaCost)
        .FirstOrDefault();

    private static MoveOption? BestCertainCombination(IEnumerable<MoveOption> options) => options
        .Where(option => option.IsCertainKnockout)
        .OrderByDescending(option => option.Priority)
        .ThenBy(option => option.StaminaCost)
        .FirstOrDefault();

    private IReadOnlyList<TurnAction> FreeTeammate(AllyPair allies, MoveOption certain, Enemy remaining)
    {
        string reason = $"Certain to knock out {certain.Defender.Name} alone, which frees the teammate.";
        return
        [
            new UseMove(certain.Attacker, certain.Move, certain.Defender, reason),
            solo.Plan(allies.PartnerOf(certain.Attacker), remaining),
        ];
    }

    private IReadOnlyList<TurnAction> DealChipDamage(AllyPair allies, IEnumerable<MoveOption> options)
    {
        var best = options
            .Where(option => option.StaminaCost <= settings.ChipDamageStaminaLimit)
            .OrderBy(option => option.SurvivalChance)
            .ThenByDescending(option => option.Damage)
            .FirstOrDefault();
        return best is null
            ? allies.Wait("No affordable attack is ready.")
            : allies.Attack(best, "A knockout is unlikely this turn, so deal damage at a reasonable stamina cost.");
    }

    // Combines two attacks on one enemy. If the first attack might already knock it out, the second
    // could land on the other enemy instead, so it is only used when that enemy is sure to survive it.
    private IReadOnlyList<TurnAction> CombineWithoutHarming(
        AllyPair allies, IReadOnlyList<MoveOption> options, Enemy other)
    {
        var best = options
            .OrderBy(option => option.SurvivalChance)
            .ThenBy(option => option.Damage)
            .ThenByDescending(option => option.Priority)
            .ThenBy(option => option.StaminaCost)
            .First();
        if (best.Partner is not { } partner)
        {
            return allies.Attack(best, LowestSurvival(best));
        }

        var (faster, slower) = OrderBySpeed(allies, best, partner);
        bool fasterMightFinish = SurvivalEstimator.ChanceToSurvive(best.Defender, faster.Attacker, faster.Move) < 1;
        bool otherIsSafe = SurvivalEstimator.ChanceToSurvive(other.Creature, slower.Attacker, slower.Move) == 1;

        var opening = new UseMove(faster.Attacker, faster.Move, best.Defender, LowestSurvival(best));
        TurnAction followUp = fasterMightFinish && !otherIsSafe
            ? solo.Plan(slower.Attacker, other)
            : new UseMove(slower.Attacker, slower.Move, best.Defender, LowestSurvival(best));
        return [opening, followUp];
    }

    private static (PartnerAttack Faster, PartnerAttack Slower) OrderBySpeed(
        AllyPair allies, MoveOption option, PartnerAttack partner)
    {
        decimal firstSpeed = allies.First.RequireKnownStats().Speed * (int)option.Move.Priority;
        decimal secondSpeed = allies.Second.RequireKnownStats().Speed * (int)partner.Move.Priority;
        var fasterAlly = firstSpeed >= secondSpeed ? allies.First : allies.Second;

        var lead = new PartnerAttack(option.Attacker, option.Move);
        return lead.Attacker == fasterAlly ? (lead, partner) : (partner, lead);
    }

    private static string LowestSurvival(MoveOption option) => option.IsCertainKnockout
        ? $"Certain to knock out {option.Defender.Name}."
        : $"Leaves {option.Defender.Name} the lowest survival chance ({option.SurvivalChance:P0}).";
}
