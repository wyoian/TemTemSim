using TemTemSimulator.Core;

namespace TemTemSimulator.Tests;

public class CapturePlanTests
{
    private static readonly Move Gentle = Make.Attack("Gentle", 60);
    private static readonly Move Deadly = Make.Attack("Deadly", 400);
    private static readonly Move Sleep = Make.Status("Sleep", StatusEffect.Asleep);
    private static readonly Move Poison = Make.Status("Poison", StatusEffect.Poisoned);

    [Fact]
    public void Weakens_a_healthy_target_with_safe_moves_only()
    {
        var actions = Plan([Make.Ally(60, Gentle, Deadly), Make.Ally(50, Deadly)], Capture(Make.Wild()));

        var attack = Assert.Single(actions.OfType<UseMove>());
        Assert.Equal(Gentle, attack.Move);
        Assert.Single(actions.OfType<Wait>());
    }

    [Fact]
    public void Throws_once_the_target_is_under_the_health_threshold()
    {
        var actions = Plan([Make.Ally(60, Gentle), Make.Ally(50, Gentle)], Capture(Make.Wild(health: 0.39m)));

        Assert.All(actions, action => Assert.IsType<ThrowDevice>(action));
    }

    [Fact]
    public void Exactly_at_the_threshold_is_not_under_it()
    {
        var actions = Plan([Make.Ally(60, Make.Attack("Tap", 5))], Capture(Make.Wild(health: 0.4m)));

        Assert.IsType<UseMove>(Assert.Single(actions));
    }

    [Fact]
    public void Health_threshold_is_configurable()
    {
        var settings = new PlannerSettings { CaptureHealthThreshold = 0.9m };

        var actions = Plan([Make.Ally(60, Gentle)], settings, Capture(Make.Wild(health: 0.8m)));

        Assert.IsType<ThrowDevice>(Assert.Single(actions));
    }

    [Fact]
    public void Survival_limit_is_configurable()
    {
        var risky = Make.Attack("Risky", 140);
        var ally = Make.Ally(60, risky);
        decimal survival = SurvivalEstimator.ChanceToSurvive(Make.Wild(), ally, risky);
        Assert.InRange(survival, 0.01m, 0.99m);

        var bold = Plan([ally], new PlannerSettings { SurvivalLimit = survival - 0.001m }, Capture(Make.Wild()));
        var careful = Plan([ally], new PlannerSettings { SurvivalLimit = survival }, Capture(Make.Wild()));

        Assert.IsType<UseMove>(Assert.Single(bold));
        Assert.IsNotType<UseMove>(Assert.Single(careful));
    }

    [Fact]
    public void Uses_a_status_move_when_no_attack_is_safe_and_odds_are_low()
    {
        var action = Assert.Single(Plan([Make.Ally(60, Deadly, Poison, Sleep)], Capture(Make.Wild())));

        Assert.Equal(Sleep, Assert.IsType<UseMove>(action).Move);
    }

    [Fact]
    public void Two_targets_with_low_odds_get_a_complete_turn_of_status_moves()
    {
        var (fast, slow) = (Make.Ally(60, Sleep), Make.Ally(50, Poison));
        var (weaker, healthier) = (Make.Wild(health: 0.3m), Make.Wild());

        var actions = Plan([slow, fast], Capture(weaker), Capture(healthier));

        Assert.Equal([Sleep, Poison], actions.Cast<UseMove>().Select(use => use.Move));
        Assert.All(actions.Cast<UseMove>(), use => Assert.Same(weaker, use.Target));
    }

    [Fact]
    public void Status_move_is_followed_by_a_throw_when_the_partner_has_none()
    {
        var actions = Plan(
            [Make.Ally(60, Sleep), Make.Ally(50, Gentle)], Capture(Make.Wild(health: 0.3m)), Capture(Make.Wild()));

        Assert.IsType<UseMove>(actions[0]);
        Assert.IsType<ThrowDevice>(actions[1]);
    }

    [Fact]
    public void Middling_odds_on_one_of_two_targets_mean_two_throws()
    {
        var weaker = Make.Wild(health: 0.3m, catchRate: 130);

        var actions = Plan([Make.Ally(60, Gentle), Make.Ally(50, Gentle)], Capture(weaker), Capture(Make.Wild()));

        Assert.All(actions, action => Assert.Same(weaker, Assert.IsType<ThrowDevice>(action).Target));
    }

    [Fact]
    public void Near_certain_odds_need_one_throw_while_the_partner_weakens_the_other()
    {
        var (weaker, healthier) = (Make.Wild(health: 0.3m, catchRate: 200), Make.Wild());

        var actions = Plan([Make.Ally(60, Gentle), Make.Ally(50, Gentle)], Capture(weaker), Capture(healthier));

        Assert.Same(healthier, Assert.Single(actions.OfType<UseMove>()).Target);
        Assert.Same(weaker, Assert.Single(actions.OfType<ThrowDevice>()).Target);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Partner_of_a_spread_move_hits_the_enemy_it_was_simulated_on(bool leadIsSpread)
    {
        var spread = Make.Attack("Spread", 30, MoveTarget.SingleTeam);
        var lead = Make.Ally(60, leadIsSpread ? spread : Gentle);
        var partner = Make.Ally(50, leadIsSpread ? Gentle : spread);

        // The hurt enemy can survive the spread move but not both, so the single move must avoid it.
        var (hurt, healthy) = (Make.Wild(health: 0.45m), Make.Wild());
        var actions = Plan([lead, partner], Capture(hurt), Capture(healthy));

        Assert.Same(healthy, actions.Cast<UseMove>().Single(use => use.Move == Gentle).Target);
    }

    [Fact]
    public void Ignored_enemy_is_not_attacked_during_a_capture()
    {
        var (target, ignored) = (Make.Wild(), Make.Wild());

        var actions = Plan(
            [Make.Ally(60, Gentle), Make.Ally(50, Gentle)], new Enemy(ignored, Goal.Ignore), Capture(target));

        Assert.All(actions.OfType<UseMove>(), use => Assert.Same(target, use.Target));
    }

    private static Enemy Capture(Creature creature) => new(creature, Goal.Capture);

    private static IReadOnlyList<TurnAction> Plan(Creature[] allies, params Enemy[] enemies) =>
        Plan(allies, new PlannerSettings(), enemies);

    private static IReadOnlyList<TurnAction> Plan(Creature[] allies, PlannerSettings settings, params Enemy[] enemies) =>
        new TurnPlanner(settings).Plan(new BattleState(allies, enemies));
}
