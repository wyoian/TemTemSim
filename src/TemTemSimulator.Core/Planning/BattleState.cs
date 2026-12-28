namespace TemTemSimulator.Core;

public enum Goal
{
    Flee,
    Ignore,
    Capture,
    Knockout,
}

public sealed record Enemy(Creature Creature, Goal Goal, CaptureDevice Device = CaptureDevice.Basic);

// One or two allies facing one or two enemies. Defeated creatures are ignored.
public sealed record BattleState
{
    private const int MaxPerSide = 2;

    public BattleState(IEnumerable<Creature> allies, IEnumerable<Enemy> enemies)
    {
        Allies = allies.Where(ally => !ally.IsDefeated).ToList();
        Enemies = enemies.Where(enemy => !enemy.Creature.IsDefeated).ToList();
        RequireValidSide(Allies.Count, nameof(allies));
        RequireValidSide(Enemies.Count, nameof(enemies));
    }

    public IReadOnlyList<Creature> Allies { get; }

    public IReadOnlyList<Enemy> Enemies { get; }

    private static void RequireValidSide(int count, string side)
    {
        if (count is < 1 or > MaxPerSide)
        {
            throw new ArgumentException($"Expected one or two active creatures, but found {count}.", side);
        }
    }
}
