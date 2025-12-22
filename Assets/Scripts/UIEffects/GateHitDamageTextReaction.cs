using UnityEngine;

public class GateHitDamageTextReaction : GateBehaviorBase
{
    public Vector3 offset = new Vector3(0f, 5f, 0f);

    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        base.OnHit(gate, amount, hitPoint, hitNormal);
        Color dmgColor = Color.yellow; // vary by source if needed
        Vector3 spawnPos = gate.transform.position + offset;

        // ✅ Forward to centralized pool instead of instantiating
        DamageTextPool.Instance.Spawn(amount, spawnPos, dmgColor);
    }


    protected override void HandleInfo(InlineGateEffect info)
    {
    }
}