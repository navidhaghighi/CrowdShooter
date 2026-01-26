using UnityEngine;

public class SpawnFixedSoldierGate : GateBehaviorBase, IGateHitUnitReaction
{
    private SoldierHerdController herd;
    private int positiveSoldiers;
    private int negativeSoldiers;
    [SerializeField]
    private bool isPositiveGate;

    protected override void AfterInitialize()
    {
        herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
    }

    protected override void HandleInfo(InlineGateEffect info)
    {
        if (info is ExpandingGateEffect expanding)
        {
            positiveSoldiers = expanding.positiveSoldiers;
            negativeSoldiers = expanding.negativeSoldiers;

        }
    }

    public void OnGateHitUnit(CombatUnit unit)
    {
        if (herd == null || !enabled) return;

        if (isPositiveGate)
        {
            herd.SpawnSoldiers(positiveSoldiers, false);
            SoundManager.Instance.PlaySound("gate_activate", transform.position);
            Debug.Log($"[Gate] Spawned {positiveSoldiers} soldiers.");
        }
        else
        {
            herd.RemoveBatchSoldiers(negativeSoldiers);
            SoundManager.Instance.PlaySound("negative_sfx", transform.position);
            Debug.Log($"[Gate] Removed {negativeSoldiers} soldiers.");
        }

        Gate.DisableGate();
        enabled = false;
    }
}