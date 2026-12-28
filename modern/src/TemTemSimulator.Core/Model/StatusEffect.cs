namespace TemTemSimulator.Core;

public enum StatusEffect
{
    None,
    Chilled,
    Frozen,
    Asleep,
    Trapped,
    Doomed,
    Seized,
    Poisoned,
    Burned,
    Exhausted,
    Vigorized,
    Immune,
    Regenerated,
    Neutralized,
    Evading,
    Alerted,
    Invigorated,
}

public static class StatusEffectRules
{
    public static bool IsHarmful(this StatusEffect effect) => effect is
        StatusEffect.Chilled or StatusEffect.Frozen or StatusEffect.Asleep or
        StatusEffect.Trapped or StatusEffect.Doomed or StatusEffect.Seized or
        StatusEffect.Poisoned or StatusEffect.Burned or StatusEffect.Exhausted;

    public static double CaptureMultiplier(this StatusEffect effect) => effect switch
    {
        StatusEffect.Asleep or StatusEffect.Frozen => 1.5,
        StatusEffect.Burned or StatusEffect.Poisoned => 1.25,
        StatusEffect.Trapped or StatusEffect.Chilled => 1.2,
        StatusEffect.Exhausted or StatusEffect.Seized => 1.1,
        StatusEffect.Alerted or StatusEffect.Invigorated => 0.8,
        StatusEffect.Evading => 0.5,
        _ => 1,
    };
}
