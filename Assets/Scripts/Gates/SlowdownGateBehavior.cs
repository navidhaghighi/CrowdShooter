using TMPro;
using UnityEngine;

public class SlowdownGateBehavior : GateBehaviorBase, IGateHitUnitReaction
{
    private SlowdownEffect slowdownInfo;
    private float currentSeconds;
    private bool hasActivatedOnUnit;

    [SerializeField]
    private TextMeshPro slowdownTimeLabel;

    // Update the gate label with current slowdown seconds
    private void UpdateGateLabel()
    {
        if (slowdownInfo == null || Gate == null) return;
        string text = $"{currentSeconds:0.#}s";
        slowdownTimeLabel.text = text; // Replace with your gate’s label update method if needed
    }

    protected override void HandleInfo(InlineGateEffect info)
    {
        if (info is SlowdownEffect slow)
        {
            slowdownInfo = slow;
            currentSeconds = Mathf.Clamp(slow.baseDuration, 0f, slow.maxDuration);
            UpdateGateLabel();
        }
    }

    // Shot-based hits to the gate: smoothly interpolate slowdown seconds toward maxDuration
    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (slowdownInfo == null) return;

        // Progress ratio: how close we are to max
        float progress = currentSeconds / slowdownInfo.maxDuration;

        // Non-linear increment: larger when far from max, smaller when close
        // (1 - progress) shrinks as we approach max, so increments diminish
        float increment = (1f - progress) * 0.5f; // tweak 0.5f for desired growth rate

        currentSeconds += increment;

        // Clamp so it never actually reaches maxDuration
        if (currentSeconds >= slowdownInfo.maxDuration)
            currentSeconds = slowdownInfo.maxDuration - 0.01f;

        UpdateGateLabel();
    }

    // Unit collision: activate slowdown for currentSeconds and disable this behavior
    public void OnGateHitUnit(CombatUnit unit)
    {
        if (hasActivatedOnUnit || slowdownInfo == null) return;

        hasActivatedOnUnit = true;

        // ✅ Activate slowdown effect via manager
        SlowdownEffectManager.Instance.ActivateSlowdown(currentSeconds, slowdownInfo.speed);

        // Optional: clear label after activation or keep it as “locked”
        // slowdownTimeLabel.text = "Slow active";

        Gate.DisableGate();
        enabled = false;
    }
}