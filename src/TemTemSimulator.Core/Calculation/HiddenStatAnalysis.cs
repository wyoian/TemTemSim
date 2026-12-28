namespace TemTemSimulator.Core;

public sealed record KnockoutBoundary(int Level, int HiddenHealth, int HighestHiddenDefense);

public sealed record HiddenStatReport(
    int Combinations,
    int Knockouts,
    double AverageDamage,
    decimal? AverageHealthLeft,
    IReadOnlyDictionary<CaptureDevice, double> AverageCaptureChance,
    IReadOnlyList<KnockoutBoundary> Boundaries)
{
    public double KnockoutShare => (double)Knockouts / Combinations;
}

public static class HiddenStatAnalysis
{
    public static HiddenStatReport Run(
        Creature attacker,
        Move move,
        Species defender,
        int minLevel,
        int maxLevel,
        double assumedStatusMultiplier = 1)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minLevel, maxLevel);

        var outcomes = Enumerable.Range(minLevel, maxLevel - minLevel + 1)
            .SelectMany(level => OutcomesAtLevel(attacker, move, new Creature(defender, level)))
            .ToList();
        var survivors = outcomes.Where(outcome => !outcome.IsKnockout).ToList();

        return new HiddenStatReport(
            outcomes.Count,
            outcomes.Count - survivors.Count,
            outcomes.Average(outcome => outcome.Damage),
            survivors.Count == 0 ? null : survivors.Average(outcome => outcome.HealthLeft),
            AverageCaptureChances(defender, survivors, assumedStatusMultiplier),
            FindBoundaries(outcomes));
    }

    private static IEnumerable<Outcome> OutcomesAtLevel(Creature attacker, Move move, Creature defender)
    {
        var damageByDefense = DamageCalculator.EstimateRange(attacker, move, defender);
        for (int index = 0; index < damageByDefense.Count; index++)
        {
            // The range starts with the lowest damage, which belongs to the highest defense.
            int hiddenDefense = StatFormulas.MaxHiddenValue - index;
            for (int hiddenHealth = 1; hiddenHealth <= StatFormulas.MaxHiddenValue; hiddenHealth++)
            {
                int health = StatFormulas.MaxHealth(defender.Species, defender.Level, hiddenHealth);
                yield return new Outcome(
                    defender.Level, hiddenHealth, hiddenDefense, health, damageByDefense[index]);
            }
        }
    }

    private static Dictionary<CaptureDevice, double> AverageCaptureChances(
        Species defender, IReadOnlyList<Outcome> survivors, double assumedStatusMultiplier)
    {
        if (survivors.Count == 0)
        {
            return [];
        }

        return Enum.GetValues<CaptureDevice>().ToDictionary(
            device => device,
            device => survivors.Average(outcome => CaptureCalculator.Chance(
                new Creature(defender, outcome.Level) { HealthFraction = outcome.HealthLeft },
                device,
                assumedStatusMultiplier,
                hiddenHealth: outcome.HiddenHealth)));
    }

    private static List<KnockoutBoundary> FindBoundaries(IEnumerable<Outcome> outcomes) => outcomes
        .Where(outcome => outcome.IsKnockout)
        .GroupBy(outcome => (outcome.Level, outcome.HiddenHealth))
        .Select(group => new KnockoutBoundary(
            group.Key.Level, group.Key.HiddenHealth, group.Max(outcome => outcome.HiddenDefense)))
        .OrderBy(boundary => boundary.Level)
        .ThenBy(boundary => boundary.HiddenHealth)
        .ToList();

    private sealed record Outcome(int Level, int HiddenHealth, int HiddenDefense, int Health, int Damage)
    {
        public bool IsKnockout => Damage >= Health;

        public decimal HealthLeft => (Health - Damage) / (decimal)Health;
    }
}
