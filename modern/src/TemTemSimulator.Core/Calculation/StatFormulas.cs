namespace TemTemSimulator.Core;

// Estimates final stats from public base stats and level, plus a hidden value (0 to 50, fixed per
// individual) and a training value. Truncation at each step is deliberate: the modeled game works in
// whole numbers.
public static class StatFormulas
{
    public const int MaxHiddenValue = 50;

    public static int MaxHealth(Species species, int level, int hidden = 0, int training = 0)
    {
        int health = species.BaseStats.Health;
        int scaled = (int)((1.5 * health + hidden + training / 5) * level) / 80;
        return scaled + hidden * health * level / 20000 + level + 15;
    }

    public static int Stamina(Species species, int level, int hidden = 0, int training = 0)
    {
        int stamina = species.BaseStats.Stamina;
        return (int)(stamina / 4
            + Math.Pow(level, 0.35) * 6
            + hidden * level * stamina / 20000
            + training * level * stamina / 30000);
    }

    public static int Standard(int baseStat, int level, int hidden = 0, int training = 0)
    {
        decimal scaled = (1.5m * baseStat + hidden + training / 5) * level / 100;
        return (int)(scaled + (decimal)hidden * baseStat * level / 25000 + 10);
    }

    public static StatBlock All(Species species, int level, int hidden, int training = 0)
    {
        var stats = species.BaseStats;
        return new StatBlock(
            MaxHealth(species, level, hidden, training),
            Stamina(species, level, hidden, training),
            Standard(stats.Speed, level, hidden, training),
            Standard(stats.Attack, level, hidden, training),
            Standard(stats.Defense, level, hidden, training),
            Standard(stats.SpecialAttack, level, hidden, training),
            Standard(stats.SpecialDefense, level, hidden, training));
    }
}
