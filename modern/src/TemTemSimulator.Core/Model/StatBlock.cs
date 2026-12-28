namespace TemTemSimulator.Core;

public sealed record StatBlock(
    int Health,
    int Stamina,
    int Speed,
    int Attack,
    int Defense,
    int SpecialAttack,
    int SpecialDefense);
