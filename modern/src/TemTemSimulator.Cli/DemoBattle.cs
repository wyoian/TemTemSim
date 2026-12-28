using TemTemSimulator.Core;

namespace TemTemSimulator.Cli;

// Plays out a planned battle against enemies that do not act. The planner only sees each enemy's
// species, level, health percentage and status; this class holds the actual stats it cannot see.
internal sealed class DemoBattle(IReadOnlyList<Creature> allies, IReadOnlyList<Enemy> enemies, int hiddenValue)
{
    private const int MaxTurns = 8;

    private readonly TurnPlanner _planner = new();
    private readonly Random _random = new(Seed: 7);
    private readonly List<Enemy> _active = [.. enemies];

    public void Run()
    {
        for (int turn = 1; turn <= MaxTurns && _active.Count > 0; turn++)
        {
            Console.WriteLine($"Turn {turn}: {string.Join(", ", _active.Select(Describe))}");
            var actions = _planner.Plan(new BattleState(allies, _active));
            foreach (var action in actions.OrderByDescending(SpeedOf))
            {
                Perform(action);
            }

            foreach (var ally in allies)
            {
                ally.EndTurn();
            }
        }

        Console.WriteLine(_active.Count == 0 ? "All goals met." : $"Stopped after {MaxTurns} turns.");
    }

    private static decimal SpeedOf(TurnAction action) => action switch
    {
        UseMove use => use.Move.SpeedMultiplier * use.Actor.RequireKnownStats().Speed,
        _ => decimal.MaxValue,
    };

    private void Perform(TurnAction action)
    {
        Console.WriteLine($"  {action.Actor.Name}: {Describe(action)}");
        Console.WriteLine($"    Why: {action.Reason}");
        switch (action)
        {
            case UseMove use:
                Use(use);
                break;
            case ThrowDevice toss:
                Throw(toss);
                break;
            default:
                action.Actor.Rest();
                break;
        }
    }

    private void Use(UseMove use)
    {
        use.Actor.RecordMoveUsed(use.Move);
        foreach (var target in TargetsOf(use))
        {
            if (use.Move.Power > 0)
            {
                Damage(use, target);
            }

            target.ApplyStatusesOf(use.Move);
            if (use.Move.PrimaryStatus != StatusEffect.None && target.HasStatus(use.Move.PrimaryStatus))
            {
                Console.WriteLine($"    Result: {target.Name} is {use.Move.PrimaryStatus}.");
            }
        }

        _active.RemoveAll(enemy => enemy.Creature.IsDefeated);
    }

    private List<Creature> TargetsOf(UseMove use)
    {
        var present = _active.Select(enemy => enemy.Creature).ToList();
        if (use.Move.HitsBothEnemies)
        {
            return present;
        }

        // An attack whose target is already gone lands on the remaining enemy.
        return present.Contains(use.Target) ? [use.Target] : present.Take(1).ToList();
    }

    private void Damage(UseMove use, Creature target)
    {
        var actual = StatFormulas.All(target.Species, target.Level, hiddenValue);
        int damage = DamageCalculator.Exact(use.Actor, use.Move, new Creature(target.Species, target.Level, [], actual));
        target.HealthFraction = Math.Max(0, target.HealthFraction - (decimal)damage / actual.Health);
        Console.WriteLine(target.IsDefeated
            ? $"    Result: {damage} damage, {target.Name} is knocked out."
            : $"    Result: {damage} damage, {target.Name} has {target.HealthFraction:P0} health left.");
    }

    private void Throw(ThrowDevice toss)
    {
        if (_active.All(enemy => enemy.Creature != toss.Target))
        {
            Console.WriteLine("    Result: not needed, the target is already gone.");
            return;
        }

        double chance = CaptureCalculator.Chance(toss.Target, toss.Device);
        bool captured = _random.NextDouble() < chance;
        Console.WriteLine($"    Result: {(captured ? "captured" : "it broke free")} (odds were {chance:P0}).");
        if (captured)
        {
            _active.RemoveAll(enemy => enemy.Creature == toss.Target);
        }
    }

    private static string Describe(TurnAction action) => action switch
    {
        UseMove { Move.HitsBothEnemies: true } use => $"{use.Move.Name} on all enemies",
        UseMove use => $"{use.Move.Name} on {use.Target.Name}",
        ThrowDevice toss => $"{toss.Device} device at {toss.Target.Name}",
        Wait => "waits",
        _ => "flees",
    };

    private static string Describe(Enemy enemy)
    {
        var creature = enemy.Creature;
        var statuses = new[] { creature.FirstStatus, creature.SecondStatus }.Where(status => status != StatusEffect.None);
        string suffix = string.Concat(statuses.Select(status => $", {status}"));
        return $"{creature.Name} L{creature.Level} ({enemy.Goal}, {creature.HealthFraction:P0} health{suffix})";
    }
}
