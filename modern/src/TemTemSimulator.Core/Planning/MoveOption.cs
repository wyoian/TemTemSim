namespace TemTemSimulator.Core;

public sealed record PartnerAttack(Creature Attacker, Move Move);

public sealed record MoveOption
{
    public required Creature Attacker { get; init; }

    public required Move Move { get; init; }

    public PartnerAttack? Partner { get; init; }

    // The enemy that every single-target move in this option is aimed at.
    public required Creature Defender { get; init; }

    public required int Damage { get; init; }

    public required decimal SurvivalChance { get; init; }

    // The other enemy, when at least one of the moves also hits it.
    public Creature? OtherDefender { get; init; }

    public int OtherDamage { get; init; }

    public decimal? OtherSurvivalChance { get; init; }

    public required int StaminaCost { get; init; }

    public required MovePriority Priority { get; init; }

    public bool IsCertainKnockout => SurvivalChance == 0;

    public bool IsCertainDoubleKnockout => IsCertainKnockout && OtherSurvivalChance == 0;

    public int TotalDamage => Damage + OtherDamage;

    public int EffectiveSpeed => (int)(Move.SpeedMultiplier * Attacker.RequireKnownStats().Speed);

    public decimal DamageFraction => (decimal)Damage / Defender.CurrentHealth;

    public decimal OtherDamageFraction =>
        OtherDefender is null ? 0 : (decimal)OtherDamage / OtherDefender.CurrentHealth;

    // True when every enemy hit is more likely than the limit to survive.
    public bool IsSafe(decimal survivalLimit) =>
        SurvivalChance > survivalLimit && (OtherSurvivalChance is null || OtherSurvivalChance > survivalLimit);
}
