namespace TemTemSimulator.Core;

internal static class Explain
{
    public static string BelowThreshold(Creature target, decimal threshold) =>
        $"{target.Name} is at {target.HealthFraction:P0} health, under the {threshold:P0} capture threshold.";

    public static string SafeAttack(MoveOption option) => option.OtherDefender is { } other
        ? $"Weakens both: {option.Defender.Name} survives in {option.SurvivalChance:P0} of simulated cases "
            + $"and {other.Name} in {option.OtherSurvivalChance:P0}."
        : $"Weakens {option.Defender.Name}, which survives in {option.SurvivalChance:P0} of simulated cases.";

    public static string StatusFirst(Move move, double odds) =>
        $"Capture odds are only {odds:P0}, so inflict {move.PrimaryStatus} first.";
}
