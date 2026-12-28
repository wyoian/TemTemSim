namespace TemTemSimulator.Core;

public enum MoveClass
{
    Physical,
    Special,
    Status,
}

public enum MoveTarget
{
    Single,
    SingleOther,
    SingleTeam,
    OtherTeamOrAlly,
    AllOthers,
    All,
    Self,
}

public enum MovePriority
{
    VeryLow = 0,
    Low = 1,
    Normal = 2,
    High = 3,
    VeryHigh = 4,
    Ultra = 5,
}

// An immutable move definition. Cooldown progress belongs to the Creature using it, so a definition can
// safely be shared.
public sealed record Move(
    string Name,
    ElementType Type,
    MoveClass Class,
    int Power,
    int StaminaCost)
{
    public MoveTarget Target { get; init; } = MoveTarget.SingleOther;

    public MovePriority Priority { get; init; } = MovePriority.Normal;

    // Turns the user must wait before the move is ready, both at the start and after each use.
    public int Cooldown { get; init; }

    public StatusEffect PrimaryStatus { get; init; }

    public int PrimaryStatusTurns { get; init; } = 2;

    public StatusEffect SecondaryStatus { get; init; }

    public int SecondaryStatusTurns { get; init; } = 2;

    // When true, the user must rest on the turn after using this move.
    public bool ForcesRest { get; init; }

    public bool HitsBothEnemies => Target is MoveTarget.OtherTeamOrAlly or MoveTarget.SingleTeam;

    public bool HitsOneTarget => Target is MoveTarget.Single or MoveTarget.SingleOther;

    public decimal SpeedMultiplier => Priority switch
    {
        MovePriority.VeryLow => 0.01m,
        MovePriority.Low => 0.5m,
        MovePriority.High => 1.5m,
        MovePriority.VeryHigh => 1.75m,
        MovePriority.Ultra => 100m,
        _ => 1m,
    };

    public double StatusCaptureMultiplier =>
        PrimaryStatus.CaptureMultiplier() * SecondaryStatus.CaptureMultiplier();
}
