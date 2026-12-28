namespace TemTemSimulator.Core;

public abstract record TurnAction(Creature Actor, string Reason);

public sealed record UseMove(Creature Actor, Move Move, Creature Target, string Reason) : TurnAction(Actor, Reason);

public sealed record ThrowDevice(Creature Actor, CaptureDevice Device, Creature Target, string Reason)
    : TurnAction(Actor, Reason);

public sealed record Wait(Creature Actor, string Reason) : TurnAction(Actor, Reason);

public sealed record Flee(Creature Actor, string Reason) : TurnAction(Actor, Reason);
