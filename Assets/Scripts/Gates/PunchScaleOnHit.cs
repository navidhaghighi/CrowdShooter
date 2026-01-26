using UnityEngine;
using System.Collections;

public class PunchScaleOnHit : GateBehaviorBase
{
    [SerializeField] private Transform[] targets;       // assign objects in inspector
    [SerializeField] private float punchAmount = 0.3f;  // how much to scale
    [SerializeField] private float punchDuration = 0.2f; // how long the punch lasts

    protected override void HandleInfo(InlineGateEffect info)
    {
        // not used here
    }

    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        base.OnHit(gate, amount, hitPoint, hitNormal);

        if (targets == null || targets.Length == 0) return;

        foreach (var t in targets)
        {
            if (t != null)
                StartCoroutine(PunchScale(t));
        }
    }

    private IEnumerator PunchScale(Transform target)
    {
        Vector3 originalScale = target.localScale;
        Vector3 punchedScale = originalScale * (1f + punchAmount);

        float elapsed = 0f;
        // scale up quickly
        while (elapsed < punchDuration)
        {
            target.localScale = Vector3.Lerp(originalScale, punchedScale, elapsed / punchDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        target.localScale = punchedScale;

        // scale back down
        elapsed = 0f;
        while (elapsed < punchDuration)
        {
            target.localScale = Vector3.Lerp(punchedScale, originalScale, elapsed / punchDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        target.localScale = originalScale;
    }
}