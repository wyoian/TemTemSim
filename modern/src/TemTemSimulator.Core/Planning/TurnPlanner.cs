namespace TemTemSimulator.Core;

// Chooses one action per ally for the current turn. It does not look further ahead and does not
// estimate what the enemies will do.
public sealed class TurnPlanner
{
    private readonly SoloPlanner _solo;
    private readonly PairKnockoutPlanner _knockout;
    private readonly PairCapturePlanner _capture;

    public TurnPlanner(PlannerSettings? settings = null)
    {
        settings ??= new PlannerSettings();
        _solo = new SoloPlanner(settings);
        _knockout = new PairKnockoutPlanner(settings, _solo);
        _capture = new PairCapturePlanner(settings, _solo);
    }

    public IReadOnlyList<TurnAction> Plan(BattleState state)
    {
        if (state.Allies.Count == 1)
        {
            return [_solo.Plan(state.Allies[0], MostImportant(state.Enemies))];
        }

        var allies = new AllyPair(state.Allies[0], state.Allies[1]);
        return state.Enemies.Count == 1
            ? PlanAgainstOne(allies, state.Enemies[0])
            : PlanAgainstTwo(allies, state.Enemies[0], state.Enemies[1]);
    }

    private IReadOnlyList<TurnAction> PlanAgainstOne(AllyPair allies, Enemy enemy) => enemy.Goal switch
    {
        Goal.Knockout => _knockout.PlanOne(allies, enemy.Creature),
        Goal.Capture => _capture.PlanOne(allies, enemy),
        _ => allies.Flee("There is nothing to gain from this battle."),
    };

    private IReadOnlyList<TurnAction> PlanAgainstTwo(AllyPair allies, Enemy first, Enemy second)
    {
        if (first.Goal == Goal.Flee || second.Goal == Goal.Flee)
        {
            return allies.Flee("One of the enemies should be avoided.");
        }

        var (main, other) = first.Goal >= second.Goal ? (first, second) : (second, first);
        return (main.Goal, other.Goal) switch
        {
            (Goal.Knockout, Goal.Knockout) => _knockout.PlanBoth(allies, main, other),
            (Goal.Knockout, _) => _knockout.PlanOneOfTwo(allies, main.Creature, other),
            (Goal.Capture, Goal.Capture) => _capture.PlanBoth(allies, main, other),
            (Goal.Capture, _) => _capture.PlanOneOfTwo(allies, main),
            _ => allies.Flee("There is nothing to gain from this battle."),
        };
    }

    private static Enemy MostImportant(IReadOnlyList<Enemy> enemies) =>
        enemies.OrderByDescending(enemy => enemy.Goal).ThenByDescending(enemy => enemy.Device).First();
}
