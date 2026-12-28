using TemTemSimulator.Core;

namespace TemTemSimulator.Tests;

internal static class Make
{
    public const int Level = 20;

    public static Species Species(
        ElementType type = ElementType.Neutral, ElementType? secondary = null, decimal catchRate = 100) =>
        new("Testling", type, secondary, new StatBlock(50, 50, 50, 50, 50, 50, 50), catchRate);

    public static Creature Wild(decimal health = 1, decimal catchRate = 100) =>
        new(Species(catchRate: catchRate), Level) { HealthFraction = health };

    public static Creature Ally(int speed, params Move[] moves)
    {
        var ally = new Creature(Species(ElementType.Fire), Level, moves, new StatBlock(80, 60, speed, 100, 50, 100, 50));
        ally.ResetForBattle();
        return ally;
    }

    public static Move Attack(string name, int power, MoveTarget target = MoveTarget.SingleOther) =>
        new(name, ElementType.Neutral, MoveClass.Physical, power, StaminaCost: 5) { Target = target };

    public static Move Status(string name, StatusEffect effect) =>
        new(name, ElementType.Neutral, MoveClass.Status, Power: 0, StaminaCost: 5) { PrimaryStatus = effect };
}
