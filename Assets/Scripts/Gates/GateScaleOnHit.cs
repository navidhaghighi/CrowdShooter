using UnityEngine;
using DG.Tweening;

public class GateScaleOnHit : GateBehaviorBase
{
    [SerializeField] private float punchScale = 0.25f;   // how much to punch
    [SerializeField] private float punchDuration = 0.15f; // how long the punch lasts

    private Tween activeTween;
    private Vector3 originalScale;

    protected override void HandleInfo(InlineGateEffect info) { }

    protected override void AfterInitialize()
    {
        if (Gate != null)
            originalScale = Gate.transform.localScale;
    }

    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (Gate == null||enabled == false) return;

        // ✅ Kill any active tween so we don't stack distortions
        activeTween?.Kill();

        // ✅ Reset to original scale before starting new punch
        Gate.transform.localScale = originalScale;

        // ✅ Scale up briefly, then back down
        activeTween = Gate.transform
            .DOScale(originalScale * (1f + punchScale), punchDuration * 0.5f)
            .OnComplete(() =>
            {
                Gate.transform.DOScale(originalScale, punchDuration * 0.5f);
            });
    }

    public override void OnDisabled(Gate gate)
    {
        base.OnDisabled(gate);
        enabled = false;
    }
}