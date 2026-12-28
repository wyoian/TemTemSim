using TemTemSimulator.Core;

namespace TemTemSimulator.Tests;

public class KnockoutPlanTests
{
    private static readonly Move Weak = Make.Attack("Weak", 20);
    private static readonly Move Half = Make.Attack("Half", 110);
    private static readonly Move Huge = Make.Attack("Huge", 400);
    private static readonly Move HugeSpread = Make.Attack("HugeSpread", 400, MoveTarget.SingleTeam);

    [Fact]
    public void Prefers_a_certain_knockout_of_both_enemies()
    {
        var allies = new[] { Make.Ally(60, Huge, HugeSpread), Make.Ally(50, Half) };

        var actions = Plan(allies, Knockout(Make.Wild()), Knockout(Make.Wild()));

        Assert.Contains(actions, action => action is UseMove use && use.Move == HugeSpread);
    }

    [Fact]
    public void Certain_single_knockout_frees_the_teammate_for_the_other_enemy()
    {
        var (strong, helper) = (Make.Ally(60, Huge), Make.Ally(50, Half));
        var (left, right) = (Make.Wild(), Make.Wild());

        var actions = Plan([strong, helper], Knockout(left), Knockout(right));

        var knockout = Assert.IsType<UseMove>(actions[0]);
        var followUp = Assert.IsType<UseMove>(actions[1]);
        Assert.Same(strong, knockout.Actor);
        Assert.Same(helper, followUp.Actor);
        Assert.NotSame(knockout.Target, followUp.Target);
    }

    [Fact]
    public void Single_knockout_is_aimed_at_the_enemy_it_was_simulated_on()
    {
        var (healthy, hurt) = (Make.Wild(), Make.Wild(health: 0.3m));

        var actions = Plan([Make.Ally(60, Half), Make.Ally(50, Weak)], Knockout(healthy), Knockout(hurt));

        Assert.Same(hurt, Assert.IsType<UseMove>(actions[0]).Target);
        Assert.Same(healthy, Assert.IsType<UseMove>(actions[1]).Target);
    }

    [Fact]
    public void Combines_attacks_when_only_together_they_are_certain()
    {
        var actions = Plan([Make.Ally(60, Half), Make.Ally(50, Half)], Knockout(Make.Wild()), Knockout(Make.Wild()));

        var moves = actions.Cast<UseMove>().ToList();
        Assert.Same(moves[0].Target, moves[1].Target);
        Assert.Contains("combined", moves[0].Reason);
    }

    [Fact]
    public void Falls_back_to_the_most_damage()
    {
        var medium = Make.Attack("Medium", 40);

        var actions = Plan([Make.Ally(60, Weak, medium), Make.Ally(50, Weak)], Knockout(Make.Wild()), Knockout(Make.Wild()));

        Assert.Equal([medium, Weak], actions.Cast<UseMove>().Select(use => use.Move));
    }

    [Fact]
    public void Does_not_risk_hitting_a_capture_target_with_a_dangerous_follow_up()
    {
        // The first attack might already finish the knockout target, and the second would then
        // hit the capture target, which is weak enough to be knocked out by it.
        var risky = Make.Attack("Risky", 160);
        var (target, precious) = (Make.Wild(), Make.Wild(health: 0.3m));

        var actions = Plan(
            [Make.Ally(60, risky), Make.Ally(50, risky)],
            Knockout(target),
            new Enemy(precious, Goal.Capture));

        Assert.Same(target, Assert.IsType<UseMove>(actions[0]).Target);
        Assert.Same(precious, Assert.IsType<ThrowDevice>(actions[1]).Target);
    }

    [Fact]
    public void One_ally_takes_the_strongest_certain_knockout()
    {
        var action = Assert.Single(Plan([Make.Ally(60, Weak, Huge)], Knockout(Make.Wild())));

        Assert.Equal(Huge, Assert.IsType<UseMove>(action).Move);
    }

    [Fact]
    public void Waits_when_no_attack_is_ready()
    {
        var charging = Huge with { Cooldown = 3 };

        var actions = Plan([Make.Ally(60, charging), Make.Ally(50, charging)], Knockout(Make.Wild()));

        Assert.All(actions, action => Assert.IsType<Wait>(action));
    }

    [Theory]
    [InlineData(Goal.Ignore, Goal.Ignore)]
    [InlineData(Goal.Knockout, Goal.Flee)]
    public void Flees_when_there_is_nothing_to_gain_or_an_enemy_to_avoid(Goal first, Goal second)
    {
        var actions = Plan(
            [Make.Ally(60, Huge), Make.Ally(50, Huge)], new Enemy(Make.Wild(), first), new Enemy(Make.Wild(), second));

        Assert.All(actions, action => Assert.IsType<Flee>(action));
    }

    [Fact]
    public void Defeated_creatures_are_left_out()
    {
        var defeated = Make.Ally(60, Huge);
        defeated.HealthFraction = 0;

        Assert.Single(Plan([defeated, Make.Ally(50, Huge)], Knockout(Make.Wild())));
    }

    private static Enemy Knockout(Creature creature) => new(creature, Goal.Knockout);

    private static IReadOnlyList<TurnAction> Plan(Creature[] allies, params Enemy[] enemies) =>
        new TurnPlanner().Plan(new BattleState(allies, enemies));
}
