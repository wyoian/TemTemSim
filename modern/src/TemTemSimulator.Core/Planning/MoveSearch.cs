namespace TemTemSimulator.Core;

public static class MoveSearch
{
    public static IReadOnlyList<MoveOption> Run(
        IReadOnlyList<Creature> attackers, bool singleTargetOnly, params IReadOnlyList<Creature> defenders)
    {
        var options = SingleAttacks(attackers, singleTargetOnly, defenders).ToList();
        if (attackers.Count > 1)
        {
            options.AddRange(CombinedAttacks(attackers[0], attackers[^1], singleTargetOnly, defenders));
        }

        return options;
    }

    private static IEnumerable<MoveOption> SingleAttacks(
        IReadOnlyList<Creature> attackers, bool singleTargetOnly, IReadOnlyList<Creature> defenders) =>
        from attacker in attackers
        from defender in defenders
        from move in attacker.GetUsableAttacks(singleTargetOnly)
        select Simulate(new PartnerAttack(attacker, move), null, defender, OtherThan(defender, defenders));

    private static IEnumerable<MoveOption> CombinedAttacks(
        Creature first, Creature second, bool singleTargetOnly, IReadOnlyList<Creature> defenders)
    {
        bool firstIsFaster = first.RequireKnownStats().Speed >= second.RequireKnownStats().Speed;
        var (faster, slower) = firstIsFaster ? (first, second) : (second, first);

        return from defender in defenders
               from move in faster.GetUsableAttacks(singleTargetOnly)
               from partnerMove in slower.GetUsableAttacks(singleTargetOnly)
               select Simulate(
                   new PartnerAttack(faster, move),
                   new PartnerAttack(slower, partnerMove),
                   defender,
                   OtherThan(defender, defenders));
    }

    private static MoveOption Simulate(
        PartnerAttack lead, PartnerAttack? partner, Creature defender, Creature? otherDefender)
    {
        PartnerAttack[] attacks = partner is null ? [lead] : [lead, partner];
        var option = new MoveOption
        {
            Attacker = lead.Attacker,
            Move = lead.Move,
            Partner = partner,
            Defender = defender,
            Damage = TotalDamage(attacks, defender),
            SurvivalChance = SurvivalChance(attacks, defender),
            StaminaCost = attacks.Sum(attack => attack.Move.StaminaCost),
            Priority = lead.Move.Priority,
        };

        var spreadAttacks = attacks.Where(attack => attack.Move.HitsBothEnemies).ToArray();
        if (otherDefender is null || spreadAttacks.Length == 0)
        {
            return option;
        }

        return option with
        {
            OtherDefender = otherDefender,
            OtherDamage = TotalDamage(spreadAttacks, otherDefender),
            OtherSurvivalChance = SurvivalChance(spreadAttacks, otherDefender),
            StaminaCost = SpreadStaminaCost(attacks, spreadAttacks),
            Priority = spreadAttacks.Length == 2
                ? spreadAttacks.Min(attack => attack.Move.Priority)
                : lead.Move.Priority,
        };
    }

    // Only used to break ties. When just one move of a pair hits both enemies, the lead move's cost
    // represents the pair.
    private static int SpreadStaminaCost(PartnerAttack[] attacks, PartnerAttack[] spreadAttacks) =>
        attacks.Length == spreadAttacks.Length
            ? attacks.Sum(attack => attack.Move.StaminaCost)
            : attacks[0].Move.StaminaCost;

    private static int TotalDamage(IEnumerable<PartnerAttack> attacks, Creature defender) =>
        attacks.Sum(attack => DamageCalculator.ConservativeEstimate(attack.Attacker, attack.Move, defender));

    private static decimal SurvivalChance(PartnerAttack[] attacks, Creature defender) => attacks switch
    {
        [var only] => SurvivalEstimator.ChanceToSurvive(defender, only.Attacker, only.Move),
        [var lead, var partner] => SurvivalEstimator.ChanceToSurviveBoth(
            defender, lead.Attacker, lead.Move, partner.Attacker, partner.Move),
        _ => throw new ArgumentException("Expected one or two attacks.", nameof(attacks)),
    };

    private static Creature? OtherThan(Creature defender, IReadOnlyList<Creature> defenders) =>
        defenders.FirstOrDefault(candidate => candidate != defender);
}
