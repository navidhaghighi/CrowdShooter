using UnityEngine;

public class HitThrottler : MonoBehaviour, IGateBehavior
{
    [SerializeField] private float cooldownSeconds = 0.25f; // time between accepted hits

    private float lastHitTime = -999f;

    public void OnInitialize(Gate gate, InlineGateEffect info)
    {
        // Nothing special to initialize
    }

    public void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        float now = Time.time;
        if (now - lastHitTime < cooldownSeconds)
        {
            // Reject hit: too soon
            return;
        }

        lastHitTime = now;

        // Forward the hit to other behaviors
        foreach (var behavior in gate.GetComponents<IGateBehavior>())
        {
            if (behavior == this) continue; // skip self
            behavior.OnHit(gate, amount, hitPoint, hitNormal);
        }
    }

    public void OnDisabled(Gate gate)
    {
    }
}
