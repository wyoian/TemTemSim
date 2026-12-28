namespace TemTemSimulator.Core;

public sealed record Species(
    string Name,
    ElementType PrimaryType,
    ElementType? SecondaryType,
    StatBlock BaseStats,
    decimal CatchRate = 100)
{
    public bool HasType(ElementType type) => PrimaryType == type || SecondaryType == type;
}
