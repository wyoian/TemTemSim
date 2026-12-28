using TemTemSimulator.Core;

namespace TemTemSimulator.Tests;

public class MoveSearchTests
{
    private static readonly Move Single = Make.Attack("Single", 60);
    private static readonly Move Spread = Make.Attack("Spread", 40, MoveTarget.SingleTeam);

    [Fact]
    public void Finds_every_single_and_combined_attack()
    {
        var (first, second) = (Make.Ally(60, Single, Spread), Make.Ally(50, Single));

        var options = MoveSearch.Run([first, second], singleTargetOnly: false, Make.Wild(), Make.Wild());

        Assert.Equal(6, options.Count(option => option.Partner is null)); // 3 moves x 2 enemies
        Assert.Equal(4, options.Count(option => option.Partner is not null)); // 2 x 1 pairs x 2 enemies
    }

    [Fact]
    public void Single_target_search_skips_spread_moves()
    {
        var options = MoveSearch.Run([Make.Ally(60, Single, Spread)], singleTargetOnly: true, Make.Wild());

        Assert.Equal(Single, Assert.Single(options).Move);
    }

    [Fact]
    public void Faster_ally_leads_a_combined_attack()
    {
        var (slow, fast) = (Make.Ally(40, Single), Make.Ally(70, Single));

        var options = MoveSearch.Run([slow, fast], singleTargetOnly: false, Make.Wild());

        Assert.Same(fast, options.Single(option => option.Partner is not null).Attacker);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void One_spread_move_in_a_pair_reports_the_other_enemy_correctly(bool leadIsSpread)
    {
        var lead = Make.Ally(60, leadIsSpread ? Spread : Single);
        var partner = Make.Ally(50, leadIsSpread ? Single : Spread);
        var (left, right) = (Make.Wild(), Make.Wild());

        var option = MoveSearch.Run([lead, partner], singleTargetOnly: false, left, right)
            .Single(candidate => candidate.Partner is not null && candidate.Defender == left);

        Assert.Same(right, option.OtherDefender);
        Assert.Equal(DamageCalculator.ConservativeEstimate(lead, Spread, right), option.OtherDamage);
        Assert.True(option.Damage > option.OtherDamage);
    }

    [Theory]
    [InlineData(MovePriority.VeryLow, 0)]
    [InlineData(MovePriority.Low, 30)]
    [InlineData(MovePriority.Normal, 61)]
    [InlineData(MovePriority.High, 91)]
    [InlineData(MovePriority.VeryHigh, 106)]
    public void Effective_speed_keeps_fractional_priority(MovePriority priority, int expected)
    {
        var ally = Make.Ally(61, Single with { Priority = priority });

        Assert.Equal(expected, MoveSearch.Run([ally], singleTargetOnly: true, Make.Wild())[0].EffectiveSpeed);
    }

    [Fact]
    public void Damage_fractions_are_not_truncated()
    {
        var ally = Make.Ally(60, Spread);
        var healthy = Make.Wild();
        var hurt = Make.Wild(health: 0.5m);

        var option = MoveSearch.Run([ally], singleTargetOnly: false, healthy, hurt)[0];

        Assert.Equal((decimal)option.Damage / healthy.CurrentHealth, option.DamageFraction);
        Assert.Equal((decimal)option.OtherDamage / hurt.CurrentHealth, option.OtherDamageFraction);
        Assert.InRange(option.DamageFraction, 0.01m, 0.99m);
        Assert.InRange(option.OtherDamageFraction, 0.01m, 0.99m);
    }
}
