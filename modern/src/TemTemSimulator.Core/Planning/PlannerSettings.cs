namespace TemTemSimulator.Core;

public sealed record PlannerSettings
{
    public decimal CaptureHealthThreshold { get; init; } = 0.4m;

    public decimal SurvivalLimit { get; init; } = 0.8m;

    // With no safe attack left, one ally throws a device when the odds are above this.
    public double SoloThrowOdds { get; init; } = 0.5;

    // With two targets, both allies throw when the odds on each target are above this.
    public double GoodOddsOnBoth { get; init; } = 0.7;

    // With two targets, one throw is considered enough at or above these odds.
    public double NearCertainOdds { get; init; } = 0.9;

    // With two targets, both allies throw at the same one at or above these odds. At 0.56, two throws
    // succeed about 80% of the time.
    public double DoubleThrowOdds { get; init; } = 0.56;

    // The device used when no safe attack is left and a single ally throws on good odds.
    public CaptureDevice FallbackDevice { get; init; } = CaptureDevice.Improved;

    public decimal PossibleKnockoutLimit { get; init; } = 0.9m;

    public int ChipDamageStaminaLimit { get; init; } = 32;
}
