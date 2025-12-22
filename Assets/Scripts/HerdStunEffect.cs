using UnityEngine;

public class HerdStunEffect : IHerdEffect
{
    public float Threshold { get; }
    public float AccumulatedDamage { get; private set; }
    public bool Activated { get; private set; }

    private readonly float duration;
    private float remainingTime;

    public HerdStunEffect(float threshold, float duration)
    {
        Threshold = threshold;
        this.duration = duration;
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

    public string EffectName => "Stun";
    public float Duration => duration;
    public float Remaining => remainingTime;
    public Color EffectColor => Color.cyan;

    // 👇 Implement the missing interface method
    public float GetSpeedMultiplier()
    {
        // If stunned, herd speed = 0
        return Activated ? 0f : 1f;
    }
}