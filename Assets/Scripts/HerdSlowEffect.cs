using UnityEngine;

public class HerdSlowEffect : IHerdEffect
{
    public float Threshold { get; } = 100f; // damage required to activate
    public float AccumulatedDamage { get; private set; }
    public bool Activated { get; private set; }

    private readonly float duration;
    private float remainingTime;
    private readonly float strength; // slow strength (0.3 = 30% slower)

    public HerdSlowEffect(float duration, float strength)
    {
        this.duration = duration;
        this.strength = strength;
        remainingTime = duration;
        AccumulatedDamage = 0f;
        Activated = false;
    }

    public void OnDamage(float amount)
    {
        if (!Activated)
        {
            AccumulatedDamage += amount;
            if (AccumulatedDamage >= Threshold)
                Activated = true;
        }
    }

    public void Update(float deltaTime)
    {
        if (Activated)
            remainingTime -= deltaTime;
    }

    public bool IsExpired => Activated && remainingTime <= 0f;

    public string EffectName => "Slow";
    public float Duration => duration;
    public float Remaining => remainingTime;
    public Color EffectColor => Color.blue;

    // 👇 Implement the missing interface method
    public float GetSpeedMultiplier()
    {
        // If not activated yet, no slowdown
        if (!Activated) return 1f;

        // Once activated, apply slowdown
        return 1f - strength;
    }
}