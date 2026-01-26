using TMPro;
using UnityEngine;

public class ShieldGateBehavior : GateBehaviorBase,IGateHitUnitReaction
{
    private ShieldEffect shieldInfo;
    private float currentSeconds;
    private bool hasActivatedOnUnit;
    [SerializeField]
    private TextMeshPro shieldTimeLabel;

    // Optional: if your Gate supports runtime label updates, wire it here.
    // Replace with your actual API (e.g., Gate.SetLabel(string) or Gate.UpdateLabel(string)).
    private void UpdateGateLabel()
    {
        if (shieldInfo == null || Gate == null) return;
        string text = $"{currentSeconds:0.#}s";
        // Example API: adjust to your Gate runtime label method
        shieldTimeLabel.text =  text; // <-- replace with your gate's label update method
    }

    protected override void HandleInfo(InlineGateEffect info)
    {
        if (info is ShieldEffect shield)
        {
            shieldInfo = shield;
            currentSeconds = Mathf.Clamp(shield.baseDuration, 0f, shield.maxDuration);
            UpdateGateLabel();
        }
    }

    // Shot-based hits to the gate: increase shield seconds (clamped) and update label
    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (shieldInfo == null) return;

        // Non-linear interpolation toward maxDuration
        // The closer currentSeconds is to maxDuration, the smaller the increment
        float t = 0.05f; // interpolation factor (smaller = slower growth)
        currentSeconds = Mathf.Lerp(currentSeconds, shieldInfo.maxDuration, t);

        // Ensure we never actually hit maxDuration
        if (Mathf.Approximately(currentSeconds, shieldInfo.maxDuration))
            currentSeconds = shieldInfo.maxDuration - 0.01f;

        UpdateGateLabel();
    }

    // Unit collision: activate shield for currentSeconds and disable this behavior
    // Hook this from your gate’s unit collision event (e.g., IGateHitUnitReaction or your gate controller)
    public void OnGateHitUnit(CombatUnit unit)
    {
        if (hasActivatedOnUnit || shieldInfo == null) return;

        hasActivatedOnUnit = true;

        // Activate shield with the accumulated currentSeconds (clamped internally by the manager)
        ShieldEffectManager.Instance.ActivateShield(currentSeconds, shieldInfo.maxDuration);

        // Optional: clear label after activation or keep it as “locked”
        // Gate.SetLabel("Shield active"); // or leave as is
        Gate.DisableGate();
        // Disable further processing on this gate behavior (no more time increases post-activation)
        enabled = false;
    }
}