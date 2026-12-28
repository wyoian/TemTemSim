using TemTemSimulator.Core;

namespace TemTemSimulator.Tests;

public class CreatureTests
{
    private static readonly Move Quick = Make.Attack("Quick", 40);
    private static readonly Move Slow = Make.Attack("Slow", 90) with { Cooldown = 1 };

    [Fact]
    public void Cooldown_moves_need_charging_before_and_after_use()
    {
        var ally = Make.Ally(50, Quick, Slow);
        Assert.False(ally.IsReady(Slow));

        ally.RecordMoveUsed(Quick);
        Assert.True(ally.IsReady(Slow));

        ally.RecordMoveUsed(Slow);
        Assert.False(ally.IsReady(Slow));
        Assert.True(ally.IsReady(Quick));
    }

    [Fact]
    public void Charged_creatures_start_one_turn_further_along()
    {
        var creature = new Creature(Make.Species(), Make.Level, [Slow], startsCharged: true);

        Assert.True(creature.IsReady(Slow));
    }

    [Fact]
    public void Copies_do_not_share_cooldowns()
    {
        var original = Make.Ally(50, Quick, Slow);
        var copy = original.Copy();

        copy.RecordMoveUsed(Quick);

        Assert.True(copy.IsReady(Slow));
        Assert.False(original.IsReady(Slow));
    }

    [Fact]
    public void Moves_can_overdraw_stamina_by_a_small_amount()
    {
        var ally = Make.Ally(50, Make.Attack("Costly", 80) with { StaminaCost = 20 });

        ally.Stamina = 15;
        Assert.Single(ally.GetUsableAttacks());

        ally.Stamina = 14;
        Assert.Empty(ally.GetUsableAttacks());
    }

    [Fact]
    public void Using_a_move_costs_stamina_and_ending_the_turn_recovers_some()
    {
        var ally = Make.Ally(50, Quick);

        ally.RecordMoveUsed(Quick);
        Assert.Equal(55, ally.Stamina);

        ally.EndTurn();
        Assert.Equal(59, ally.Stamina); // 2, plus 1 for each 20 maximum stamina above 20
    }

    [Fact]
    public void Exhausting_moves_force_a_rest()
    {
        var draining = Make.Attack("Draining", 90) with { ForcesRest = true };
        var ally = Make.Ally(50, Quick, draining);

        ally.RecordMoveUsed(draining);
        Assert.Empty(ally.GetUsableAttacks());

        ally.Rest();
        Assert.NotEmpty(ally.GetUsableAttacks());
    }

    [Fact]
    public void Second_chill_freezes()
    {
        var target = Make.Wild();

        target.ApplyStatus(StatusEffect.Chilled, 2);
        target.ApplyStatus(StatusEffect.Chilled, 2);

        Assert.Equal(StatusEffect.Frozen, target.FirstStatus);
        Assert.Equal(StatusEffect.None, target.SecondStatus);
    }

    [Fact]
    public void Third_status_replaces_the_one_closest_to_expiring()
    {
        var target = Make.Wild();

        target.ApplyStatus(StatusEffect.Poisoned, 4);
        target.ApplyStatus(StatusEffect.Burned, 1);
        target.ApplyStatus(StatusEffect.Trapped, 3);

        Assert.True(target.HasStatus(StatusEffect.Poisoned));
        Assert.True(target.HasStatus(StatusEffect.Trapped));
    }

    [Fact]
    public void Sleep_wears_off_into_alertness_which_blocks_sleep()
    {
        var creature = Make.Ally(50);

        creature.ApplyStatus(StatusEffect.Asleep, 1);
        creature.EndTurn();
        creature.ApplyStatus(StatusEffect.Asleep, 2);

        Assert.True(creature.HasStatus(StatusEffect.Alerted));
        Assert.False(creature.HasStatus(StatusEffect.Asleep));
    }

    [Fact]
    public void Alertness_only_rules_out_sleep_moves()
    {
        var sleep = Make.Status("Hum", StatusEffect.Asleep);
        var poison = Make.Status("Drip", StatusEffect.Poisoned);
        var ally = Make.Ally(50, sleep, poison);
        var alerted = Make.Wild();
        alerted.ApplyStatus(StatusEffect.Alerted, 2);

        Assert.Equal([poison], ally.GetUsableStatusMoves(alerted));
        Assert.Equal([sleep, poison], ally.GetUsableStatusMoves(Make.Wild()));
    }
}
