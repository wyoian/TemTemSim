namespace TemTemSimulator.Core;

public enum CaptureDevice
{
    Basic,
    Improved,
    Reserve,
    Advanced,
}

public static class CaptureCalculator
{
    public const double DefaultLuckBonus = 1.1;
    public const int DefaultHiddenHealth = 15;

    private const double GuaranteedScore = 140;
    private const int ChecksToPass = 4;

    // The formula goes slightly over 1 just below the guaranteed score.
    public static double Chance(
        Creature target,
        CaptureDevice device,
        double assumedStatusMultiplier = 1,
        double luckBonus = DefaultLuckBonus,
        int hiddenHealth = DefaultHiddenHealth)
    {
        int maxHealth = StatFormulas.MaxHealth(target.Species, target.Level, hiddenHealth);
        decimal healthTerm = 4 * maxHealth - 3 * target.CurrentHealth;
        double score = (double)(healthTerm * target.Species.CatchRate * PowerOf(device))
            / (2 * maxHealth + 10 * target.Level);
        score *= StatusMultiplier(target, assumedStatusMultiplier) * luckBonus;

        if (score >= GuaranteedScore)
        {
            return 1;
        }

        double checkValue = 1_000_000 / Math.Pow(21_000_000 / score, 0.25);
        return Math.Pow(checkValue / 50_000, ChecksToPass);
    }

    private static double StatusMultiplier(Creature target, double assumed)
    {
        double first = target.FirstStatus == StatusEffect.None
            ? assumed
            : target.FirstStatus.CaptureMultiplier();
        return first * target.SecondStatus.CaptureMultiplier();
    }

    private static decimal PowerOf(CaptureDevice device) => device switch
    {
        CaptureDevice.Basic => 1m,
        CaptureDevice.Improved => 1.5m,
        CaptureDevice.Reserve => 2m,
        CaptureDevice.Advanced => 2.5m,
        _ => throw new ArgumentOutOfRangeException(nameof(device)),
    };
}
