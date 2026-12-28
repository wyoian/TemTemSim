namespace TemTemSimulator.Core;

internal sealed class SoloPlanner(PlannerSettings settings)
{
    public TurnAction Plan(Creature ally, Enemy enemy) => enemy.Goal switch
    {
        Goal.Knockout => PlanKnockout(ally, enemy.Creature),
        Goal.Capture => PlanCapture(ally, enemy),
        Goal.Ignore => new Wait(ally, $"{enemy.Creature.Name} can be left alone."),
        _ => new Flee(ally, $"{enemy.Creature.Name} should be avoided."),
    };

    private static TurnAction PlanKnockout(Creature ally, Creature target)
    {
        var options = MoveSearch.Run([ally], singleTargetOnly: true, target);
        var certain = options.Where(option => option.IsCertainKnockout).MaxBy(option => option.Damage);
        if (certain is not null)
        {
            return Attack(certain, $"Certain to knock out {target.Name}.");
        }

        var strongest = options
            .OrderByDescending(option => option.Damage)
            .ThenByDescending(option => option.Priority)
            .ThenBy(option => option.StaminaCost)
            .FirstOrDefault();
        return strongest is null
            ? new Wait(ally, "No attack is ready.")
            : Attack(strongest, $"No certain knockout, so deal the most damage to {target.Name}.");
    }

    private TurnAction PlanCapture(Creature ally, Enemy enemy)
    {
        var target = enemy.Creature;
        if (target.HealthFraction < settings.CaptureHealthThreshold)
        {
            return new ThrowDevice(
                ally, enemy.Device, target, Explain.BelowThreshold(target, settings.CaptureHealthThreshold));
        }

        var strongestSafe = MoveSearch.Run([ally], singleTargetOnly: true, target)
            .Where(option => option.IsSafe(settings.SurvivalLimit))
            .MaxBy(option => option.Damage);
        return strongestSafe is not null
            ? Attack(strongestSafe, Explain.SafeAttack(strongestSafe))
            : PlanWithoutSafeAttack(ally, enemy);
    }

    private TurnAction PlanWithoutSafeAttack(Creature ally, Enemy enemy)
    {
        var target = enemy.Creature;
        double odds = CaptureCalculator.Chance(target, enemy.Device);
        if (odds > settings.SoloThrowOdds)
        {
            return new ThrowDevice(
                ally, settings.FallbackDevice, target, $"No attack is safe and capture odds are already {odds:P0}.");
        }

        var status = ally.GetUsableStatusMoves(target).MaxBy(move => move.StatusCaptureMultiplier);
        if (status is not null)
        {
            return new UseMove(ally, status, target, Explain.StatusFirst(status, odds));
        }

        return ally.Moves.Any(move => move.PrimaryStatus == StatusEffect.Asleep)
            ? new Wait(ally, "No attack is safe, so wait for a sleep move to be ready.")
            : new ThrowDevice(ally, enemy.Device, target, "No safe attack or useful status move is available.");
    }

    private static UseMove Attack(MoveOption option, string reason) =>
        new(option.Attacker, option.Move, option.Defender, reason);
}
