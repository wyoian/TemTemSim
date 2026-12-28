namespace TemTemSimulator.Core;

// One individual in a battle. KnownStats is set for creatures on our own team and null for wild ones,
// whose exact stats have to be estimated.
public sealed class Creature
{
    private const int OverexertionAllowance = 5;
    private const int AssumedHiddenHealth = 25;

    private readonly Dictionary<string, int> _turnsCharged = [];
    private ActiveStatus _firstStatus;
    private ActiveStatus _secondStatus;

    public Creature(
        Species species,
        int level,
        IEnumerable<Move>? moves = null,
        StatBlock? knownStats = null,
        bool startsCharged = false)
    {
        Species = species;
        Level = level;
        Moves = moves?.ToList() ?? [];
        KnownStats = knownStats;
        StartsCharged = startsCharged;
        ResetCooldowns();
    }

    public Species Species { get; }

    public string Name => Species.Name;

    public int Level { get; }

    public IReadOnlyList<Move> Moves { get; }

    public StatBlock? KnownStats { get; }

    // Remaining health from 0 to 1, which is all that is visible for a wild creature.
    public decimal HealthFraction { get; set; } = 1;

    public int Stamina { get; set; }

    public bool MustRest { get; private set; }

    // When true, cooldowns start one turn further along.
    public bool StartsCharged { get; }

    public StatusEffect FirstStatus => _firstStatus.Effect;

    public StatusEffect SecondStatus => _secondStatus.Effect;

    public bool IsDefeated => HealthFraction <= 0;

    public int CurrentHealth
    {
        get
        {
            int maximum = KnownStats?.Health
                ?? StatFormulas.MaxHealth(Species, Level, AssumedHiddenHealth);
            return (int)(maximum * HealthFraction);
        }
    }

    public StatBlock RequireKnownStats() => KnownStats
        ?? throw new InvalidOperationException($"{Name} has no known stats, so it cannot act in a simulation.");

    public bool HasStatus(StatusEffect effect) => FirstStatus == effect || SecondStatus == effect;

    // Creates an independent individual at full health with no status effects. Cooldown progress is
    // carried over but not shared.
    public Creature Copy()
    {
        var copy = new Creature(Species, Level, Moves, KnownStats, StartsCharged);
        foreach (var (move, turns) in _turnsCharged)
        {
            copy._turnsCharged[move] = turns;
        }

        return copy;
    }

    public void ResetForBattle()
    {
        Stamina = RequireKnownStats().Stamina;
        ResetCooldowns();
    }

    public bool IsReady(Move move) => _turnsCharged[move.Name] > move.Cooldown;

    public IReadOnlyList<Move> GetUsableAttacks(bool singleTargetOnly = false)
    {
        if (MustRest)
        {
            return [];
        }

        return Moves
            .Where(move => move.Power > 0 && move.StaminaCost <= Stamina + OverexertionAllowance)
            .Where(move => !singleTargetOnly || move.HitsOneTarget)
            .Where(IsReady)
            .ToList();
    }

    // Ready moves that deal no damage and inflict a harmful status. When a target is given, moves that
    // would have no effect on it are skipped.
    public IReadOnlyList<Move> GetUsableStatusMoves(Creature? target = null)
    {
        if (MustRest)
        {
            return [];
        }

        return Moves
            .Where(move => move.Power == 0 && move.PrimaryStatus.IsHarmful())
            .Where(move => target is null || target.CanReceive(move.PrimaryStatus))
            .Where(IsReady)
            .ToList();
    }

    public void RecordMoveUsed(Move move)
    {
        foreach (var known in Moves)
        {
            _turnsCharged[known.Name] = known.Name == move.Name ? 1 : _turnsCharged[known.Name] + 1;
        }

        MustRest = move.ForcesRest;
        Stamina -= move.StaminaCost;
    }

    public void Rest() => MustRest = false;

    public void ApplyStatusesOf(Move move)
    {
        ApplyStatus(move.PrimaryStatus, move.PrimaryStatusTurns);
        ApplyStatus(move.SecondaryStatus, move.SecondaryStatusTurns);
    }

    // Adds a status. A second chill freezes, an alerted creature cannot fall asleep, and when both
    // slots are taken the effect closest to expiring is replaced.
    public void ApplyStatus(StatusEffect effect, int turns)
    {
        bool isBlocked = effect == StatusEffect.Asleep && HasStatus(StatusEffect.Alerted);
        if (effect == StatusEffect.None || isBlocked || (effect == StatusEffect.Chilled && TryFreeze()))
        {
            return;
        }

        bool useFirstSlot = FirstStatus == StatusEffect.None
            || (SecondStatus != StatusEffect.None && _firstStatus.TurnsLeft <= _secondStatus.TurnsLeft);
        if (useFirstSlot)
        {
            _firstStatus = new ActiveStatus(effect, turns);
        }
        else
        {
            _secondStatus = new ActiveStatus(effect, turns);
        }
    }

    // Recovers stamina and counts down status effects. Does nothing for a creature whose stats are
    // unknown.
    public void EndTurn()
    {
        if (KnownStats is null)
        {
            return;
        }

        Stamina += 2 + (int)Math.Ceiling((KnownStats.Stamina - 20) / 20m);
        _firstStatus = _firstStatus.CountDown();
        _secondStatus = _secondStatus.CountDown();
    }

    private bool CanReceive(StatusEffect effect) =>
        !HasStatus(effect) && !(effect == StatusEffect.Asleep && HasStatus(StatusEffect.Alerted));

    private bool TryFreeze()
    {
        if (FirstStatus == StatusEffect.Chilled)
        {
            _firstStatus = _firstStatus with { Effect = StatusEffect.Frozen };
            return true;
        }

        if (SecondStatus == StatusEffect.Chilled)
        {
            _secondStatus = _secondStatus with { Effect = StatusEffect.Frozen };
            return true;
        }

        return false;
    }

    private void ResetCooldowns()
    {
        foreach (var move in Moves)
        {
            _turnsCharged[move.Name] = StartsCharged ? 2 : 1;
        }
    }

    private readonly record struct ActiveStatus(StatusEffect Effect, int TurnsLeft)
    {
        public ActiveStatus CountDown()
        {
            if (Effect == StatusEffect.None)
            {
                return this;
            }

            if (TurnsLeft != 1)
            {
                return this with { TurnsLeft = TurnsLeft - 1 };
            }

            return Effect == StatusEffect.Asleep ? new ActiveStatus(StatusEffect.Alerted, 0) : default;
        }
    }
}
