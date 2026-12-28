using TemTemSimulator.Core;

namespace TemTemSimulator.Tests;

public class CalculationTests
{
    [Theory]
    [InlineData(ElementType.Water, ElementType.Fire, null, 2)]
    [InlineData(ElementType.Fire, ElementType.Water, null, 0.5)]
    [InlineData(ElementType.Neutral, ElementType.Fire, null, 1)]
    [InlineData(ElementType.Water, ElementType.Fire, ElementType.Earth, 4)]
    [InlineData(ElementType.Electric, ElementType.Water, ElementType.Earth, 1)]
    [InlineData(ElementType.Toxic, ElementType.Crystal, ElementType.Toxic, 0.25)]
    public void Type_effectiveness_multiplies_both_types(
        ElementType attack, ElementType primary, ElementType? secondary, double expected)
    {
        Assert.Equal((decimal)expected, TypeChart.Effectiveness(attack, Make.Species(primary, secondary)));
    }

    [Theory]
    [InlineData(ElementType.Neutral, ElementType.Neutral, 27)] // 7 + 20/200 * 100 * 100/50
    [InlineData(ElementType.Mental, ElementType.Neutral, 54)] // doubled by type
    [InlineData(ElementType.Fire, ElementType.Neutral, 40)] // 1.5 same-type bonus, truncated
    [InlineData(ElementType.Fire, ElementType.Water, 20)] // bonus and resistance
    public void Exact_damage_follows_the_formula(ElementType moveType, ElementType defenderType, int expected)
    {
        var attacker = Make.Ally(50);
        var defender = new Creature(Make.Species(defenderType), Make.Level, [], new StatBlock(60, 50, 50, 50, 50, 50, 50));
        var move = Make.Attack("Hit", 100) with { Type = moveType };

        Assert.Equal(expected, DamageCalculator.Exact(attacker, move, defender));
    }

    [Fact]
    public void Damage_range_covers_every_hidden_defense_value_in_ascending_order()
    {
        var range = DamageCalculator.EstimateRange(Make.Ally(50), Make.Attack("Hit", 100), Make.Wild());

        Assert.Equal(50, range.Count);
        Assert.Equal(range.Order(), range);
        Assert.True(range[0] < range[^1]);
    }

    [Fact]
    public void Status_moves_have_no_damage()
    {
        var move = Make.Status("Hum", StatusEffect.Asleep);

        Assert.Throws<ArgumentException>(() => DamageCalculator.EstimateRange(Make.Ally(50), move, Make.Wild()));
    }

    [Theory]
    [InlineData(0, 53)]
    [InlineData(50, 68)]
    public void Hidden_health_raises_maximum_health(int hidden, int expected)
    {
        Assert.Equal(expected, StatFormulas.MaxHealth(Make.Species(), Make.Level, hidden));
    }

    [Theory]
    [InlineData(20, 1)]
    [InlineData(400, 0)]
    public void Survival_is_certain_for_weak_hits_and_impossible_for_huge_ones(int power, int expected)
    {
        Assert.Equal(expected, SurvivalEstimator.ChanceToSurvive(Make.Wild(), Make.Ally(50), Make.Attack("Hit", power)));
    }

    [Fact]
    public void Survival_is_partial_when_it_depends_on_hidden_stats()
    {
        decimal chance = SurvivalEstimator.ChanceToSurvive(Make.Wild(), Make.Ally(50), Make.Attack("Hit", 160));

        Assert.InRange(chance, 0.01m, 0.99m);
    }

    [Fact]
    public void Two_survivable_hits_can_be_a_certain_knockout_together()
    {
        var hit = Make.Attack("Hit", 110);
        var (first, second) = (Make.Ally(60, hit), Make.Ally(50, hit));

        Assert.Equal(1, SurvivalEstimator.ChanceToSurvive(Make.Wild(), first, hit));
        Assert.Equal(0, SurvivalEstimator.ChanceToSurviveBoth(Make.Wild(), first, hit, second, hit));
    }

    [Fact]
    public void Capture_odds_match_a_worked_example()
    {
        // Assumed health 57 (hidden 15) and current health 18 (30% of 61, hidden 25):
        // score = (4 * 57 - 3 * 18) * 100 / (2 * 57 + 200) * 1.1 = 60.96
        double score = 174 * 100 / 314.0 * 1.1;
        double expected = Math.Pow(1_000_000 / Math.Pow(21_000_000 / score, 0.25) / 50_000, 4);

        Assert.Equal(expected, CaptureCalculator.Chance(Make.Wild(health: 0.3m), CaptureDevice.Basic), precision: 10);
    }

    [Fact]
    public void Capture_odds_improve_with_lower_health_better_devices_and_sleep()
    {
        double baseline = CaptureCalculator.Chance(Make.Wild(), CaptureDevice.Basic);
        var asleep = Make.Wild();
        asleep.ApplyStatus(StatusEffect.Asleep, 2);

        Assert.True(CaptureCalculator.Chance(Make.Wild(health: 0.2m), CaptureDevice.Basic) > baseline);
        Assert.True(CaptureCalculator.Chance(Make.Wild(), CaptureDevice.Advanced) > baseline);
        Assert.True(CaptureCalculator.Chance(asleep, CaptureDevice.Basic) > baseline);
    }

    [Fact]
    public void Capture_is_guaranteed_above_the_score_limit()
    {
        Assert.Equal(1, CaptureCalculator.Chance(Make.Wild(health: 0.1m, catchRate: 300), CaptureDevice.Advanced));
    }

    [Fact]
    public void Analysis_tries_every_combination_and_reports_the_knockout_boundary()
    {
        var report = HiddenStatAnalysis.Run(
            Make.Ally(50), Make.Attack("Hit", 160), Make.Species(), Make.Level, Make.Level + 1);

        Assert.Equal(2 * 50 * 50, report.Combinations);
        Assert.InRange(report.Knockouts, 1, report.Combinations - 1);
        Assert.NotNull(report.AverageHealthLeft);
        // Defense only helps survival, so every hidden defense up to the boundary is also a knockout.
        Assert.Equal(report.Knockouts, report.Boundaries.Sum(boundary => boundary.HighestHiddenDefense));
    }

    [Fact]
    public void Analysis_reports_when_nothing_survives()
    {
        var report = HiddenStatAnalysis.Run(
            Make.Ally(50), Make.Attack("Hit", 1000), Make.Species(), Make.Level, Make.Level);

        Assert.Equal(1, report.KnockoutShare);
        Assert.Null(report.AverageHealthLeft);
        Assert.Empty(report.AverageCaptureChance);
    }
}
