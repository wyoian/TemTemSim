namespace TemTemSimulator.Core;

public static class DamageCalculator
{
    private const decimal SameTypeBonus = 1.5m;

    // Damage for every hidden defense value from 1 to 50, lowest damage (highest defense) first.
    public static IReadOnlyList<int> EstimateRange(Creature attacker, Move move, Creature defender)
    {
        int baseDefense = DefenseAgainst(move, defender.Species.BaseStats);
        return Enumerable.Range(1, StatFormulas.MaxHiddenValue)
            .Select(hidden => StatFormulas.Standard(baseDefense, defender.Level, hidden))
            .Select(defense => Calculate(attacker, move, defender.Species, defense))
            .Order()
            .ToList();
    }

    // A deliberately low estimate, used to compare moves: the second-lowest value in the range.
    public static int ConservativeEstimate(Creature attacker, Move move, Creature defender) =>
        EstimateRange(attacker, move, defender)[1];

    public static int Exact(Creature attacker, Move move, Creature defender) =>
        Calculate(attacker, move, defender.Species, DefenseAgainst(move, defender.RequireKnownStats()));

    private static int Calculate(Creature attacker, Move move, Species defender, int defense)
    {
        decimal multiplier = TypeChart.Effectiveness(move.Type, defender);
        if (attacker.Species.HasType(move.Type))
        {
            multiplier *= SameTypeBonus;
        }

        decimal attack = AttackWith(move, attacker.RequireKnownStats());
        return (int)((7 + attacker.Level / 200m * move.Power * attack / defense) * multiplier);
    }

    private static int AttackWith(Move move, StatBlock stats) => move.Class switch
    {
        MoveClass.Physical => stats.Attack,
        MoveClass.Special => stats.SpecialAttack,
        _ => throw NotAnAttack(move),
    };

    private static int DefenseAgainst(Move move, StatBlock stats) => move.Class switch
    {
        MoveClass.Physical => stats.Defense,
        MoveClass.Special => stats.SpecialDefense,
        _ => throw NotAnAttack(move),
    };

    private static ArgumentException NotAnAttack(Move move) =>
        new($"{move.Name} is a status move and deals no damage.", nameof(move));
}
