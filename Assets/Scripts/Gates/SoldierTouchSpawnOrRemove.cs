using UnityEngine;

public class SoldierTouchSpawnOrRemove : GateBehaviorBase, IGateHitUnitReaction, IGateMaxReachedReaction, IGateValueReaction
{
    private int currentValue;
    [SerializeField] private HitCounterBehavior counter;
    private SoldierHerdController herd;

    protected override void AfterInitialize()
    {
        herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
    }

    protected override void HandleInfo(InlineGateEffect info)
    {
        // For dynamic gates, ExpandingGateEffect may carry shield/growth info, but soldier count comes from counter
        if (info is ExpandingGateEffect expanding)
        {
            // You can use expanding.requiredHits, shieldAmount, etc. if needed
        }
    }

    public void OnGateHitUnit(CombatUnit unit)
    {
        if (herd == null || !enabled) return;
        if (currentValue == 0) return;

        if (currentValue > 0)
        {
            herd.SpawnSoldiers(currentValue,false);
            Debug.Log($"[Gate] Spawned {currentValue} soldiers.");
            Gate.DisableGate();
            enabled = false;
        }
        else
        {
            int removeCount = Mathf.Abs(currentValue);

            if (unit != null)
                unit.Die();
            else
                herd.RemoveBatchSoldiers(removeCount);

            Debug.Log($"[Gate] Removed {removeCount} soldiers.");
        }
    }

    public void OnGateMaxReached(int maxValue) => OnGateHitUnit(null);

    public void OnGateValueChanged(int value) => currentValue = value;
}