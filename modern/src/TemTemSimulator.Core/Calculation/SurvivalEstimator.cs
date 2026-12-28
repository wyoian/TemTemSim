namespace TemTemSimulator.Core;

public static class SurvivalEstimator
{
    private const int SingleAttackHealthStep = 5;
    private const int CombinedAttackHealthStep = 10;

    public static decimal ChanceToSurvive(Creature defender, Creature attacker, Move move)
    {
        var damage = DamageCalculator.EstimateRange(attacker, move, defender);
        return ShareSurviving(defender, damage, SingleAttackHealthStep);
    }

    public static decimal ChanceToSurviveBoth(
        Creature defender, Creature attacker, Move move, Creature partner, Move partnerMove)
    {
        var first = DamageCalculator.EstimateRange(attacker, move, defender);
        var second = DamageCalculator.EstimateRange(partner, partnerMove, defender);

        // Moves of the same class hit the same hidden defense, so only matching entries can occur
        // together. Different classes depend on independent values, so every pairing is possible.
        var combined = move.Class == partnerMove.Class
            ? first.Zip(second, (a, b) => a + b)
            : first.SelectMany(_ => second, (a, b) => a + b);

        return ShareSurviving(defender, combined.ToList(), CombinedAttackHealthStep);
    }

    private static decimal ShareSurviving(Creature defender, IReadOnlyList<int> damage, int healthStep)
    {
        int survived = 0;
        int healthSamples = 0;
        for (int hidden = 0; hidden <= StatFormulas.MaxHiddenValue; hidden += healthStep)
        {
            int maximum = StatFormulas.MaxHealth(defender.Species, defender.Level, hidden);
            int current = (int)(defender.HealthFraction * maximum);
            survived += damage.Count(amount => amount < current);
            healthSamples++;
        }

        return (decimal)survived / (damage.Count * healthSamples);
    }
}
