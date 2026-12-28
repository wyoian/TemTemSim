namespace TemTemSimulator.Core;

internal sealed record AllyPair(Creature First, Creature Second)
{
    public IReadOnlyList<Creature> Both => [First, Second];

    public Creature PartnerOf(Creature ally) => ally == First ? Second : First;

    public IReadOnlyList<TurnAction> Attack(MoveOption option, string reason)
    {
        var lead = new UseMove(option.Attacker, option.Move, option.Defender, reason);
        TurnAction partner = option.Partner is { } other
            ? new UseMove(other.Attacker, other.Move, option.Defender, reason)
            : new Wait(PartnerOf(option.Attacker), $"The best option found this turn uses only {option.Attacker.Name}.");
        return [lead, partner];
    }

    public IReadOnlyList<TurnAction> ThrowAt(Creature target, CaptureDevice device, string reason) =>
        [new ThrowDevice(First, device, target, reason), new ThrowDevice(Second, device, target, reason)];

    public IReadOnlyList<TurnAction> Flee(string reason) => [new Flee(First, reason), new Flee(Second, reason)];

    public IReadOnlyList<TurnAction> Wait(string reason) => [new Wait(First, reason), new Wait(Second, reason)];
}
