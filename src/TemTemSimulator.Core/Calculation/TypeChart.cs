using static TemTemSimulator.Core.ElementType;

namespace TemTemSimulator.Core;

public static class TypeChart
{
    private const decimal Strong = 2m;
    private const decimal Weak = 0.5m;

    private static readonly Dictionary<ElementType, Matchup> ByDefender = new()
    {
        [Crystal] = new(WeakTo: [Earth, Fire, Melee], Resists: [Electric, Mental, Toxic]),
        [Digital] = new(WeakTo: [Digital, Electric, Water], Resists: [Toxic]),
        [Earth] = new(WeakTo: [Melee, Nature, Water], Resists: [Crystal, Electric, Toxic, Fire]),
        [Electric] = new(WeakTo: [Crystal, Earth], Resists: [Electric, Wind]),
        [Fire] = new(WeakTo: [Earth, Water], Resists: [Crystal, Fire, Nature]),
        [Melee] = new(WeakTo: [Digital, Mental], Resists: [Melee]),
        [Mental] = new(WeakTo: [Crystal, Digital, Electric], Resists: [Melee, Neutral]),
        [Nature] = new(WeakTo: [Fire, Toxic], Resists: [Earth, Electric, Nature, Water]),
        [Neutral] = new(WeakTo: [Mental], Resists: []),
        [Toxic] = new(WeakTo: [Wind], Resists: [Nature, Toxic, Water]),
        [Water] = new(WeakTo: [Electric, Nature, Toxic], Resists: [Earth, Fire, Water]),
        [Wind] = new(WeakTo: [Electric], Resists: [Earth, Wind]),
    };

    public static decimal Effectiveness(ElementType attack, Species defender)
    {
        decimal primary = Effectiveness(attack, defender.PrimaryType);
        return defender.SecondaryType is { } secondary
            ? primary * Effectiveness(attack, secondary)
            : primary;
    }

    public static decimal Effectiveness(ElementType attack, ElementType defender)
    {
        var matchup = ByDefender[defender];
        if (matchup.WeakTo.Contains(attack))
        {
            return Strong;
        }

        return matchup.Resists.Contains(attack) ? Weak : 1m;
    }

    private sealed record Matchup(ElementType[] WeakTo, ElementType[] Resists);
}
